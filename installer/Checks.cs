// This file and the sandbox host are compiled exclusively with -TestBuild.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

internal sealed class SandboxHost : InstallHost
{
    readonly string registry;
    internal readonly string DataFile, RunValue, InstallFolder, OtherFile, ExistingLink;
    internal bool FailAfterWrite, FailAfterStartup;
    internal int StartupWrites;
    internal SandboxHost(string root) : base(Path.Combine(root, "Desktop"), Path.Combine(root, "Programs"),
        Path.Combine(root, "Default", "LaoWuCat"), @"Local\LaoWuCatSetupTest-" + Path.GetFileName(root))
    {
        registry = Path.Combine(root, "mock-registry.txt");
        DataFile = Path.Combine(root, "user-data.txt");
        RunValue = Path.Combine(root, "mock-run.txt");
        InstallFolder = Path.Combine(root, "自选安装目录 中文测试", "小猫之家");
        OtherFile = Path.Combine(InstallFolder, "朋友的笔记.txt");
        ExistingLink = Path.Combine(Desktop, "老吴的猫.lnk");
        Directory.CreateDirectory(Desktop);
        Directory.CreateDirectory(Programs);
    }

    internal override Dictionary<string, object> Read()
    {
        if (!File.Exists(registry)) return null;
        var values = new Dictionary<string, object>();
        foreach (string line in File.ReadAllLines(registry, Encoding.UTF8))
        {
            int split = line.IndexOf('=');
            values.Add(line.Substring(0, split), line.Substring(split + 1));
        }
        return values;
    }
    internal override void Write(Dictionary<string, object> values)
    {
        if (values == null) File.Delete(registry);
        else
        {
            var lines = new List<string>();
            foreach (var item in values) lines.Add(item.Key + "=" + item.Value);
            File.WriteAllLines(registry, lines.ToArray(), Encoding.UTF8);
        }
        if (FailAfterWrite) { FailAfterWrite = false; throw new IOException("模拟登记中断"); }
    }
    internal override string ReadStartup()
    {
        return File.Exists(RunValue) ? File.ReadAllText(RunValue) : null;
    }
    internal override void ChangeStartup(string expected, string replacement)
    {
        if (ReadStartup() != expected) throw new IOException("模拟并发更改");
        if (replacement == null) File.Delete(RunValue); else File.WriteAllText(RunValue, replacement);
        StartupWrites++;
        if (FailAfterStartup) { FailAfterStartup = false; throw new IOException("模拟启动项写入中断"); }
    }
}

internal static class PackageChecks
{
    static SandboxHost host;
    static InstallerEngine engine;
    static string root;
    const string Saved = "keys=180376;outfit=cat-7;love=100;start=true";
    const string External = "keep me";
    static void Check(bool ok, string what)
    {
        if (!ok) throw new Exception("FAIL: " + what);
        Console.WriteLine("PASS  " + what);
    }
    static void Denied(Action act, string what)
    {
        try { act(); }
        catch (IOException) { Check(true, what); return; }
        throw new Exception("FAIL: " + what);
    }
    static void Picture(SetupWindow ui, string label)
    {
        var visual = (Viewbox)ui.Window.Content;
        var size = new Size(752, 508);
        visual.Measure(size);
        visual.Arrange(new Rect(size));
        visual.UpdateLayout();
        if (label == "new" || label == "startup" || label == "no-startup" || label == "conflict")
        {
            var startup = (CheckBox)ui.Window.FindName("Startup");
            var privacy = (Border)ui.Window.FindName("Privacy");
            var info = (TextBlock)ui.Window.FindName("CountInfo");
            var policy = (TextBlock)ui.Window.FindName("PrivacyInfo");
            var options = (StackPanel)ui.Window.FindName("Options");
            var links = (StackPanel)ui.Window.FindName("Links");
            var notice = (TextBlock)ui.Window.FindName("Notice");
            Check(startup.Visibility == Visibility.Visible && startup.TranslatePoint(new Point(startup.ActualWidth, 0), links).X <= links.ActualWidth + 1 &&
                startup.ActualWidth >= 98 && startup.ActualHeight > 20, "full startup option fits: " + label);
            Check(privacy.Visibility == Visibility.Visible && info.ActualHeight <= 22 && policy.ActualHeight <= 22 &&
                info.Text.Contains("自动累计按键次数") && info.Text.Contains("不保存按键内容") &&
                policy.Text.Contains("选择上线") && policy.Text.Contains("局域网共享敲键次数"), "local counter and LAN sharing disclosure: " + label);
            Check(privacy.TranslatePoint(new Point(0, privacy.ActualHeight), options).Y < 0 &&
                links.TranslatePoint(new Point(0, links.ActualHeight), notice).Y <= 0, "options separated from privacy and errors: " + label);
        }
        var bmp = new RenderTargetBitmap(752, 508, 96, 96, PixelFormats.Pbgra32);
        bmp.Render(visual);
        var png = new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(bmp));
        using (var output = File.Create(Path.Combine(root, label + ".png"))) png.Save(output);
    }
    static void Stable(Installation old)
    {
        var now = Installation.Read(host);
        Check(now.VersionText == old.VersionText && now.AppHash == old.AppHash &&
              now.RemoveHash == old.RemoveHash && now.Folder == old.Folder, "registration retained");
        Check(Installation.Hash(now.App) == old.AppHash && Installation.Hash(now.Remove) == old.RemoveHash,
            "both original EXEs intact");
        Check(Directory.GetFiles(old.Folder, ".lw-*").Length == 0, "staged files cleaned");
        Check(File.ReadAllText(host.DataFile) == Saved && File.ReadAllText(host.OtherFile) == External &&
            File.ReadAllText(host.ExistingLink) == External, "save, unrelated file and third-party link intact");
        Check(File.ReadAllText(host.RunValue) == "\"" + old.App + "\" --startup", "startup preserved");
    }
    static void FirstInstall()
    {
        foreach (string bad in new [] { @"C:\", @"..\folder", @"X:\..\evil", @"C:\temp\no:stream", @"\\server\share", @"C:\Windows", @"C:\NUL" })
            Denied(delegate { Installation.ValidatePath(bad); }, "path rejected " + bad);
        var ui = new SetupWindow(host, false, false);
        Check(!ui.AutoUpgrade && !ui.IsBlocked && ui.Destination == host.DefaultFolder, "fresh install offers editable directory");
        Picture(ui, "new");
        ui.Working();
        ui.Failed("指定位置已有同名文件，请选择其他文件夹。");
        Picture(ui, "conflict");
        string conflict = Path.Combine(root, "occupied");
        Directory.CreateDirectory(conflict);
        string file = Path.Combine(conflict, Installation.AppName);
        File.WriteAllText(file, External);
        Denied(delegate { engine.Install(conflict, true, true); }, "foreign file cannot be replaced");
        Check(File.ReadAllText(file) == External, "foreign file untouched");
        File.WriteAllText(host.ExistingLink, External);
        host.FailAfterWrite = true;
        Denied(delegate { engine.Install(host.InstallFolder, true, true); }, "fresh-install rollback on write failure");
        Check(host.Read() == null && !Directory.Exists(host.InstallFolder) && Directory.GetFiles(host.Programs).Length == 0,
            "rolled back files, folder, registration, and links");
        Check(ui.StartupSelected, "fresh install defaults to checked startup after retry");
        host.FailAfterStartup = true;
        Denied(delegate { engine.Install(host.InstallFolder, true, true, true); }, "rollback after startup write");
        Check(host.Read() == null && host.ReadStartup() == null && !Directory.Exists(host.InstallFolder) &&
            Directory.GetFiles(host.Programs).Length == 0, "failed startup write restored all prior state");
        string exe = engine.Install(host.InstallFolder, true, false, ui.StartupSelected);
        var old = Installation.Read(host);
        Check(old.Folder == host.InstallFolder && exe == old.App && old.VersionText == Package.Version &&
              Installation.Hash(exe) == Package.AppHash, "fresh install in selected non-ASCII path");
        Check(old.DesktopLink != Path.GetFileName(host.ExistingLink) && old.MenuLink == "" &&
            Shortcuts.IsOurs(Shortcuts.Location(host.Desktop, old.DesktopLink), exe), "shortcut collision preserved, opt-out honored");
        File.WriteAllText(host.DataFile, Saved);
        File.WriteAllText(host.OtherFile, External);
        Check(host.ReadStartup() == "\"" + old.App + "\" --startup", "quoted app path and actual startup switch");
        var off = new SandboxHost(Path.Combine(root, "disabled"));
        new InstallerEngine(off, delegate {}).Install(off.InstallFolder, false, false, false);
        Check(off.ReadStartup() == null && off.StartupWrites == 0, "unchecked startup creates no Run value");
        ui.Completed(exe, false);
        Check(((TextBlock)ui.Window.FindName("Notice")).Text == "", "successful retry clears previous warning");
        Picture(ui, "success");
        Stable(old);
        Console.WriteLine("v" + Package.Version + " SHA256 " + old.AppHash);
    }
    static void AutomaticUpdate()
    {
        var old = Installation.Read(host);
        Check(old != null && old.Comparison > 0, "newer version detected");
        Stable(old);
        Denied(delegate { engine.Install(host.DefaultFolder, true, false); }, "upgrade cannot silently change location");
        using (File.Open(old.Remove, FileMode.Open, FileAccess.Read, FileShare.Read))
            Denied(delegate { engine.Install(old.Folder, true, false); }, "locked second executable rolls back first swap");
        Stable(old);
        host.FailAfterWrite = true;
        Denied(delegate { engine.Install(old.Folder, false, true); }, "late registration failure rolls back changed links and EXEs");
        Stable(old);
        Check(Directory.GetFiles(host.Programs).Length == 0 && Shortcuts.IsOurs(Shortcuts.Location(host.Desktop, old.DesktopLink), old.App),
            "original shortcut choices restored");
        var ui = new SetupWindow(host, false, true);
        Check(ui.AutoUpgrade && ui.DesktopSelected && !ui.MenuSelected && ui.Destination == old.Folder,
            "new package preselects prior location and shortcut choices");
        Check(!ui.StartupSelected && ((CheckBox)ui.Window.FindName("Startup")).Visibility == Visibility.Collapsed,
            "automatic upgrade never asks to reset startup");
        var progress = new SetupWindow(host, false, false);
        progress.Working();
        progress.Report(61, "正在放入新版本…");
        Picture(progress, "upgrade");
        progress.Failed("有文件仍被占用。请关闭桌宠和相关程序后重试。");
        Picture(progress, "retry");

        // The normal Loaded -> ContentRendered -> Start route is used. No button
        // clicks or method calls to Start/Install drive the upgrade.
        var ready = new ManualResetEvent(false);
        bool saved = false;
        var companion = new Thread(delegate() {
            using (var singleton = new Mutex(false, host.AppMutex))
            using (var quit = new EventWaitHandle(false, EventResetMode.AutoReset, host.ExitEvent))
            {
                ready.Set();
                saved = quit.WaitOne(15000);
            }
        });
        companion.Start();
        ready.WaitOne();
        var window = ui.Window;
        window.ShowInTaskbar = false;
        window.ShowActivated = false;
        window.Opacity = 0;
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Left = -25000;
        window.Top = -25000;
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer();
        var clock = Stopwatch.StartNew();
        timer.Interval = TimeSpan.FromMilliseconds(60);
        timer.Tick += delegate { if (ui.ExitCode != 2 || clock.ElapsedMilliseconds > 20000) frame.Continue = false; };
        timer.Start();
        window.Show();
        Dispatcher.PushFrame(frame);
        timer.Stop();
        companion.Join();
        Check(saved, "running companion received exit event and released mutex");
        Check(ui.ExitCode == 0, "automatic update completed without user clicks");
        Picture(ui, "updated");
        window.Close();
        var now = Installation.Read(host);
        Check(now.Folder == old.Folder && now.VersionText == Package.Version && now.AppHash == Package.AppHash &&
              Installation.Hash(now.App) == Package.AppHash && old.AppHash != now.AppHash,
              "new bits installed in original location");
        Check(now.RemoveHash == Package.RemoveHash && now.RemoveHash != old.RemoveHash, "uninstaller updated");
        Check(now.DesktopLink == old.DesktopLink && now.MenuLink == "" &&
              Shortcuts.IsOurs(Shortcuts.Location(host.Desktop, now.DesktopLink), now.App),
              "existing link retained without duplicates or new menu entry");
        Stable(now);
        Check(host.StartupWrites == 0, "enabled startup not rewritten by automatic upgrade");
        var off = new SandboxHost(Path.Combine(root, "disabled"));
        var upgrades = new InstallerEngine(off, delegate {});
        Check(Installation.Read(off).Comparison > 0, "second prior version has startup disabled");
        upgrades.Install(off.InstallFolder, false, false, true);
        Check(Installation.Read(off).VersionText == Package.Version && off.ReadStartup() == null &&
            off.StartupWrites == 0, "upgrade preserves disabled startup even with affirmative flag");
        upgrades.Install(off.InstallFolder, true, true, true);
        Check(off.ReadStartup() == null && off.StartupWrites == 0, "repair keeps startup disabled");
        upgrades.Uninstall(off.InstallFolder);
        Console.WriteLine("v" + Package.Version + " SHA256 " + now.AppHash);
    }
    static void PreventDowngrade()
    {
        var now = Installation.Read(host);
        var ui = new SetupWindow(host, false, false);
        Check(ui.IsBlocked && !ui.AutoUpgrade, "older package blocked");
        Picture(ui, "downgrade");
        Denied(delegate { engine.Install(now.Folder, true, true); }, "older engine cannot overwrite a newer installation");
        Denied(delegate { engine.Uninstall(now.Folder); }, "older remover cannot remove updated application");
        Stable(now);
    }
    static void Repair()
    {
        var current = Installation.Read(host);
        var ui = new SetupWindow(host, false, false);
        Check(!ui.IsBlocked && !ui.AutoUpgrade && ui.Destination == current.Folder, "same version prompts for repair");
        Check(!ui.StartupSelected && ((CheckBox)ui.Window.FindName("Startup")).Visibility == Visibility.Collapsed,
            "repair avoids resetting startup");
        Picture(ui, "repair");
        File.WriteAllText(current.App, External);
        Denied(delegate { engine.Install(current.Folder, true, true); }, "modified application protected");
        Check(File.ReadAllText(current.App) == External, "modified file intact");
        File.Delete(current.App);
        string restored = engine.Install(current.Folder, false, true);
        var after = Installation.Read(host);
        Check(Installation.Hash(restored) == Package.AppHash && after.DesktopLink == "" &&
              Shortcuts.IsOurs(Shortcuts.Location(host.Programs, after.MenuLink), after.App), "repairs missing file and reapplies shortcut preferences");
        Stable(after);
        Check(host.StartupWrites == 0, "repair does not touch existing startup");
    }
    static void Remove()
    {
        var current = Installation.Read(host);
        var ui = new SetupWindow(host, true, false);
        Picture(ui, "remove");
        host.FailAfterWrite = true;
        Denied(delegate { engine.Uninstall(current.Folder); }, "removal rollback on registry failure");
        Stable(current);
        host.FailAfterStartup = true;
        Denied(delegate { engine.Uninstall(current.Folder); }, "failed startup removal restored app and startup");
        Stable(current);
        Check(!engine.Uninstall(current.Folder), "remove complete");
        Check(!File.Exists(current.App) && !File.Exists(current.Remove) && host.Read() == null &&
            !File.Exists(host.RunValue) && !File.Exists(Shortcuts.Location(host.Programs, current.MenuLink)), "only owned app, uninstaller, link and startup entry removed");
        Check(File.ReadAllText(host.DataFile) == Saved && File.ReadAllText(host.OtherFile) == External &&
            File.ReadAllText(host.ExistingLink) == External, "unrelated data and user save retained on removal");
        ui.Completed(null, false);
        Picture(ui, "removed");
    }
    static void StartupOptions()
    {
        foreach (bool selected in new [] { true, false })
        {
            var platform = new SandboxHost(Path.Combine(root, selected ? "startup-on" : "startup-off"));
            var ui = new SetupWindow(platform, false, false);
            var check = (CheckBox)ui.Window.FindName("Startup");
            Check(check.IsChecked == true && ui.StartupSelected, "startup checked by default in fresh UI");
            check.IsChecked = selected;
            Check(ui.StartupSelected == selected, "startup preference follows checkbox");
            ((TextBox)ui.Window.FindName("Location")).Text = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "LaoWuCat");
            Picture(ui, selected ? "startup" : "no-startup");
            // Restore the isolated destination before raising any command.
            ((TextBox)ui.Window.FindName("Location")).Text = platform.InstallFolder;
            Check(ui.Destination == platform.InstallFolder, "UI exercise confined to session folder");
            var frame = new DispatcherFrame();
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
            var clock = Stopwatch.StartNew();
            timer.Tick += delegate { if (ui.ExitCode != 2 || clock.ElapsedMilliseconds > 20000) frame.Continue = false; };
            timer.Start();
            ((Button)ui.Window.FindName("Primary")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.PushFrame(frame);
            timer.Stop();
            Check(ui.ExitCode == 0, "primary action installs isolated fixture");
            if (selected) Picture(ui, "startup-success");
            var now = Installation.Read(platform);
            Check(now.Folder == platform.InstallFolder && platform.ReadStartup() == (selected ? "\"" + now.App + "\" --startup" : null),
                "UI choice applied to simulated Run setting: " + selected);
            new InstallerEngine(platform, delegate {}).Uninstall(now.Folder);
            Check(platform.ReadStartup() == null, "startup cleared after uninstall");
        }
        var alternate = new SandboxHost(Path.Combine(root, "foreign"));
        const string foreign = "\"D:\\other\\LaoWuCat.exe\" --startup";
        File.WriteAllText(alternate.RunValue, foreign);
        var safe = new InstallerEngine(alternate, delegate {});
        Denied(delegate { safe.Install(alternate.InstallFolder, true, true, true); }, "foreign startup not overwritten");
        Check(alternate.ReadStartup() == foreign && alternate.Read() == null && !Directory.Exists(alternate.InstallFolder),
            "startup conflict leaves other program and files intact");
        safe.Install(alternate.InstallFolder, false, false, false);
        safe.Uninstall(alternate.InstallFolder);
        Check(alternate.ReadStartup() == foreign && alternate.StartupWrites == 0, "opt-out and removal preserve foreign startup");
    }
    static void Modified()
    {
        string path = Path.Combine(root, "temporary");
        string target = engine.Install(path, false, false);
        File.WriteAllText(target, External);
        File.WriteAllText(host.RunValue, "\"D:\\other\\LaoWuCat.exe\" --startup");
        Check(engine.Uninstall(path), "modified file reported");
        Check(File.ReadAllText(target) == External && File.Exists(host.RunValue), "foreign startup and changed file retained");
        path = Path.Combine(root, "empty");
        engine.Install(path, false, false);
        engine.Uninstall(path);
        Check(!Directory.Exists(path), "empty installer-created leaf directory removed");
    }
    [STAThread]
    public static int Main(string[] args)
    {
        try
        {
            root = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            Guid session;
            if (!Guid.TryParseExact(Path.GetFileName(root), "N", out session) ||
                Path.GetFileName(Path.GetDirectoryName(root)) != ".tests" || !File.Exists(Path.Combine(root, "TEST-ONLY")))
                throw new IOException("Test build must run from a temporary installer/.tests session.");
            host = new SandboxHost(root);
            engine = new InstallerEngine(host, delegate {});
            switch (args[0])
            {
                case "first": FirstInstall(); break;
                case "upgrade": AutomaticUpdate(); break;
                case "downgrade": PreventDowngrade(); break;
                case "repair": Repair(); break;
                case "remove": Remove(); break;
                case "modified": Modified(); break;
                case "startup": StartupOptions(); break;
                default: throw new ArgumentException("Unknown test.");
            }
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
