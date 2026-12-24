using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;

internal sealed class Installation
{
    internal const string Product = "老吴的猫";
    internal const string AppName = "LaoWuCat.exe";
    internal const string RemoveName = "LaoWuCatUninstall.exe";
    internal const string Owner = "LaoWuCat.Setup.2634017E-868E-4957-A3D6-363191A68B1D";
    internal readonly Dictionary<string, object> Snapshot;
    internal readonly string Folder, VersionText, AppHash, RemoveHash, DesktopLink, MenuLink;
    internal readonly bool Created;
    internal readonly int Comparison;
    internal string App { get { return Path.Combine(Folder, AppName); } }
    internal string Remove { get { return Path.Combine(Folder, RemoveName); } }

    internal static string Hash(string path)
    {
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        using (var sha = SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
    }

    static Version Number(string text)
    {
        Version n;
        if (!Version.TryParse(text, out n)) throw new IOException("无法识别已安装版本，请检查安装记录。");
        return new Version(n.Major, n.Minor, Math.Max(0, n.Build), Math.Max(0, n.Revision));
    }

    static string Field(Dictionary<string, object> source, string key)
    {
        object val;
        return source.TryGetValue(key, out val) ? Convert.ToString(val) : "";
    }

    Installation(Dictionary<string, object> fields)
    {
        Snapshot = fields;
        if (Field(fields, "OwnerId") != Owner || Field(fields, "DisplayName") != Product)
            throw new IOException("发现其他程序的同名安装记录，已停止操作。");
        Folder = ValidatePath(Field(fields, "InstallLocation"));
        AppHash = Field(fields, "AppHash");
        RemoveHash = Field(fields, "RemoverHash");
        if (!Regex.IsMatch(AppHash, "^[A-F0-9]{64}$") || !Regex.IsMatch(RemoveHash, "^[A-F0-9]{64}$")
            || !String.Equals(Field(fields, "UninstallString"), "\"" + Remove + "\"", StringComparison.OrdinalIgnoreCase))
            throw new IOException("安装记录不完整，请检查原安装目录。");
        VersionText = Field(fields, "DisplayVersion");
        Comparison = Number(Package.Version).CompareTo(Number(VersionText));
        DesktopLink = Field(fields, "DesktopLink");
        MenuLink = Field(fields, "MenuLink");
        Created = Field(fields, "CreatedFolder") == "1";
    }

    internal static Installation Read(InstallHost host)
    {
        var fields = host.Read();
        return fields == null ? null : new Installation(fields);
    }

    internal static bool Same(string first, string second)
    {
        return String.Equals(first, second, StringComparison.OrdinalIgnoreCase);
    }

    internal static string ValidatePath(string raw)
    {
        string input = (raw ?? "").Trim().Replace('/', '\\');
        if (!Regex.IsMatch(input, @"^[a-zA-Z]:\\") || input.IndexOf(':', 2) >= 0)
            throw new IOException(@"请选择本机磁盘上的完整文件夹路径，例如 D:\LaoWuCat。");
        if (input.TrimEnd('\\').Length <= 2)
            throw new IOException("请在磁盘下新建一个文件夹，不要直接安装到磁盘根目录。");
        foreach (string part in input.Substring(3).TrimEnd('\\').Split('\\'))
        {
            if (String.IsNullOrWhiteSpace(part) || part == "." || part == ".." || part.EndsWith(".")
                || part.EndsWith(" ") || part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                Regex.IsMatch(part, @"^(?:CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])(?:\.|$)", RegexOptions.IgnoreCase))
                throw new IOException("路径里含有无效的文件夹名称，请重新选择。");
        }
        string path = Path.GetFullPath(input).TrimEnd('\\');
        if (path.Length > 208) throw new IOException("安装路径太长，请选择更短的文件夹路径。");
        var drive = new DriveInfo(Path.GetPathRoot(path));
        if (!drive.IsReady || (drive.DriveType != DriveType.Fixed && drive.DriveType != DriveType.Removable && drive.DriveType != DriveType.Ram))
            throw new IOException("请选择当前可用的本机磁盘。");
        string win = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        if (Same(path, win) || path.StartsWith(win + "\\", StringComparison.OrdinalIgnoreCase))
            throw new IOException("请选择 Windows 系统目录以外的文件夹。");
        for (DirectoryInfo dir = new DirectoryInfo(path); dir != null; dir = dir.Parent)
        {
            if (File.Exists(dir.FullName)) throw new IOException("指定位置已有同名文件，请选择其他文件夹。");
            if (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException("请选择普通文件夹，安装路径不能经过重定向链接。");
        }
        return path;
    }

    internal static bool OwnFile(string file, string expected)
    {
        return File.Exists(file) && (File.GetAttributes(file) & FileAttributes.ReparsePoint) == 0 &&
            expected != null && Hash(file) == expected;
    }

    internal static void RejectConflict(string file, string expected)
    {
        if (Directory.Exists(file) || (File.Exists(file) && !OwnFile(file, expected)))
            throw new IOException(Path.GetFileName(file) + " 已存在且无法确认归属，未覆盖。请保留该文件并改名，或选择其他路径。");
    }

    internal static double MiB(long bytes) { return bytes / 1048576.0; }
}

// Stage beside the destination to keep renames on the same volume. Only exact
// names that the installer created or verified are eligible for rollback.
internal sealed class FileBatch : IDisposable
{
    readonly List<Action> reverse = new List<Action>();
    readonly List<string> temporary = new List<string>();
    readonly List<string> oldCopies = new List<string>();
    bool done;

    internal static string Scratch(string dir, string extension)
    {
        return Path.Combine(dir, ".lw-" + Guid.NewGuid().ToString("N") + extension);
    }

    internal void Track(string file) { temporary.Add(file); }

    internal void Remove(string existing)
    {
        string backup = Scratch(Path.GetDirectoryName(existing), ".bak");
        File.Move(existing, backup);
        oldCopies.Add(backup);
        reverse.Add(delegate { File.Move(backup, existing); });
    }

    internal void Place(string staged, string target)
    {
        File.Move(staged, target);
        temporary.Remove(staged);
        reverse.Add(delegate { File.Move(target, staged); temporary.Add(staged); });
    }

    internal void Commit() { done = true; }

    internal static void TryDelete(string file)
    {
        try { File.Delete(file); }
        catch (IOException) {}
        catch (UnauthorizedAccessException) {}
    }

    internal static void IfEmpty(string dir)
    {
        // Never delete recursively, even for directories we created.
        try { Directory.Delete(dir, false); }
        catch (IOException) {}
        catch (UnauthorizedAccessException) {}
    }

    public void Dispose()
    {
        Exception problem = null;
        if (!done)
        {
            for (int i = reverse.Count - 1; i >= 0; --i)
            {
                try { reverse[i](); }
                catch (Exception ex) { problem = ex; }
            }
        }
        else foreach (string file in oldCopies) TryDelete(file);
        foreach (string file in temporary) TryDelete(file);
        if (problem != null) throw new IOException("无法恢复全部文件。原文件的 .bak 备份仍在安装目录中。", problem);
    }
}

internal sealed class InstallerEngine
{
    readonly InstallHost host;
    readonly Action<int, string> report;
    internal InstallerEngine(InstallHost platform, Action<int, string> progress)
    {
        host = platform;
        report = progress;
    }

    static Stream Resource(string name)
    {
        Stream result = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
        if (result == null) throw new IOException("安装包资源不完整，请重新获取安装包。");
        return result;
    }

    internal static long Required
    {
        get
        {
            using (Stream app = Resource("App.exe"))
            using (Stream remove = Resource("Remove.exe"))
                return app.Length + remove.Length;
        }
    }

    void StopApp()
    {
        Mutex instance;
        if (!Mutex.TryOpenExisting(host.AppMutex, out instance)) return;
        instance.Dispose();
        report(52, "正在等待桌宠保存进度…");
        bool signaled = false;
        Stopwatch timer = Stopwatch.StartNew();
        while (timer.ElapsedMilliseconds < 12000)
        {
            if (!Mutex.TryOpenExisting(host.AppMutex, out instance)) return;
            instance.Dispose();
            EventWaitHandle quit;
            if (!signaled && EventWaitHandle.TryOpenExisting(host.ExitEvent, out quit))
            {
                using (quit) quit.Set();
                signaled = true;
            }
            Thread.Sleep(90);
        }
        throw new IOException("桌宠仍在运行。请从系统托盘退出桌宠后重试。");
    }

    string Extract(FileBatch batch, string dir, string resource, string hash, int from, int to)
    {
        string staged = FileBatch.Scratch(dir, ".tmp");
        using (Stream input = Resource(resource))
        using (var output = new FileStream(staged, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            batch.Track(staged);
            byte[] buffer = new byte[131072];
            int count, previous = -1;
            while ((count = input.Read(buffer, 0, buffer.Length)) != 0)
            {
                output.Write(buffer, 0, count);
                int position = from + (int)((to - from) * output.Position / input.Length);
                if (position != previous) { report(position, "正在准备程序文件…"); previous = position; }
            }
            output.Flush(true);
        }
        if (Installation.Hash(staged) != hash) throw new IOException("程序文件校验失败，请重新下载安装包。");
        return staged;
    }

    static string Link(FileBatch batch, string directory, string oldName, string target, bool want)
    {
        string previous = Shortcuts.Location(directory, oldName);
        if (Shortcuts.IsOurs(previous, target))
        {
            if (want) return oldName;
            batch.Remove(previous);
        }
        if (!want) return "";
        string desired = Shortcuts.FreeLocation(directory);
        string staged = FileBatch.Scratch(directory, ".lnk");
        batch.Track(staged);
        Shortcuts.Create(staged, target);
        if (!Shortcuts.IsOurs(staged, target)) throw new IOException("快捷方式校验失败，未完成安装。");
        batch.Place(staged, desired);
        return Path.GetFileName(desired);
    }

    void Register(Installation old, Dictionary<string, object> values, string app, bool startup)
    {
        // Updates and repairs keep the exact existing Run entry, including the
        // user's choice to have no entry at all. Only installs and removals may
        // change it, and only for this executable in this directory.
        string before = null, after = null;
        if (old == null || values == null)
        {
            before = host.ReadStartup();
            if (before != null && !InstallHost.MatchesStartup(before, app))
            {
                if (startup) throw new IOException("已有同名启动项指向其他位置。请取消勾选“开机自动启动”后重试。");
                after = before;
            }
            else if (startup) after = InstallHost.StartupCommand(app);
        }
        bool attempted = false;
        try
        {
            host.Write(values);
            if (before != after)
            {
                attempted = true;
                try { host.ChangeStartup(before, after); }
                catch (UnauthorizedAccessException ex)
                {
                    throw new IOException(startup ? "系统拒绝修改启动项，请取消勾选“开机自动启动”后重试。" :
                        "系统拒绝修改启动项，请检查启动应用权限。", ex);
                }
            }
        }
        catch
        {
            try
            {
                // A failed post-write check may occur after Windows saved the
                // new value. A concurrent foreign change must not be reverted.
                if (attempted && host.ReadStartup() == after) host.ChangeStartup(after, before);
            }
            finally { host.Write(old == null ? null : old.Snapshot); }
            throw;
        }
    }

    internal string Install(string selected, bool desktop, bool menu, bool startup = false)
    {
        report(1, "正在检查安装位置…");
        Installation old = Installation.Read(host);
        if (old != null && old.Comparison < 0)
            throw new IOException("已安装更高版本 " + old.VersionText + "，不会覆盖为旧版本。");
        string dir = Installation.ValidatePath(selected);
        if (old != null && !Installation.Same(old.Folder, dir))
            throw new IOException("安装目录已变化，请重新打开安装包。");
        string app = Path.Combine(dir, Installation.AppName);
        string remove = Path.Combine(dir, Installation.RemoveName);
        string oldApp = old == null ? null : old.AppHash;
        string oldRemove = old == null ? null : old.RemoveHash;
        bool created = !Directory.Exists(dir);
        Installation.RejectConflict(app, oldApp);
        Installation.RejectConflict(remove, oldRemove);
        if (new DriveInfo(Path.GetPathRoot(dir)).AvailableFreeSpace < Required + 1024 * 1024)
            throw new IOException("磁盘空间不足，至少需要 " + Math.Ceiling(Installation.MiB(Required) + 1) + " MB 可用空间。");
        Directory.CreateDirectory(dir);
        try
        {
            using (var batch = new FileBatch())
            {
                string stagedApp = Extract(batch, dir, "App.exe", Package.AppHash, 4, 42);
                string stagedRemove = Extract(batch, dir, "Remove.exe", Package.RemoveHash, 43, 48);
                report(50, "正在核对安装文件…");
                if (old != null) StopApp();
                report(60, "正在放入新版本…");
                Installation.ValidatePath(dir);
                Installation.RejectConflict(app, oldApp);
                Installation.RejectConflict(remove, oldRemove);
                if (File.Exists(app)) batch.Remove(app);
                if (File.Exists(remove)) batch.Remove(remove);
                batch.Place(stagedApp, app);
                batch.Place(stagedRemove, remove);
                report(73, "正在整理快捷方式…");
                string desktopName = Link(batch, host.Desktop, old == null ? null : old.DesktopLink, app, desktop);
                string menuName = Link(batch, host.Programs, old == null ? null : old.MenuLink, app, menu);
                report(89, "正在保存安装信息…");
                var metadata = new Dictionary<string, object> {
                    {"OwnerId", Installation.Owner}, {"DisplayName", Installation.Product},
                    {"DisplayVersion", Package.Version}, {"InstallLocation", dir},
                    {"DisplayIcon", "\"" + app + "\",0"}, {"UninstallString", "\"" + remove + "\""},
                    {"Publisher", "老吴"}, {"InstallDate", DateTime.Now.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture)},
                    {"EstimatedSize", (int)((Required + 1023) / 1024)}, {"NoModify", 1}, {"NoRepair", 1},
                    {"AppHash", Package.AppHash}, {"RemoverHash", Package.RemoveHash},
                    {"DesktopLink", desktopName}, {"MenuLink", menuName},
                    {"CreatedFolder", created || (old != null && old.Created) ? 1 : 0}
                };
                Register(old, metadata, app, startup);
                batch.Commit();
            }
        }
        catch
        {
            if (created) FileBatch.IfEmpty(dir);
            throw;
        }
        report(100, "安装完成");
        return app;
    }

    internal bool Uninstall(string expectedFolder)
    {
        Installation old = Installation.Read(host);
        if (old == null || !Installation.Same(old.Folder, expectedFolder) ||
            old.Comparison != 0 || old.AppHash != Package.AppHash)
            throw new IOException("安装信息已变化，请从系统的应用列表重新卸载。");
        report(8, "正在检查安装文件…");
        bool kept = false;
        StopApp();
        using (var batch = new FileBatch())
        {
            report(60, "正在移除快捷方式…");
            Link(batch, host.Desktop, old.DesktopLink, old.App, false);
            Link(batch, host.Programs, old.MenuLink, old.App, false);
            report(75, "正在移除已安装的程序文件…");
            if (Installation.OwnFile(old.App, old.AppHash)) batch.Remove(old.App);
            else if (File.Exists(old.App)) kept = true;
            if (Installation.OwnFile(old.Remove, old.RemoveHash)) batch.Remove(old.Remove);
            else if (File.Exists(old.Remove)) kept = true;
            report(90, "正在清理安装登记…");
            Register(old, null, old.App, false);
            batch.Commit();
        }
        if (old.Created) FileBatch.IfEmpty(old.Folder);
        report(100, "卸载完成");
        return kept;
    }
}
