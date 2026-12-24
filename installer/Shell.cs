using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Microsoft.Win32;

// The engine is shared by the deployed installer, the remover and the isolated
// test executables. No command-line switch in a deployed build changes the host.
internal abstract class InstallHost
{
    internal readonly string Desktop, Programs, DefaultFolder, AppMutex, ExitEvent;
    protected InstallHost(string desktop, string programs, string folder, string mutex)
    {
        Desktop = desktop;
        Programs = programs;
        DefaultFolder = folder;
        AppMutex = mutex;
        ExitEvent = mutex + ".Exit";
    }

    internal abstract Dictionary<string, object> Read();
    internal abstract void Write(Dictionary<string, object> values);
    internal abstract string ReadStartup();
    internal abstract void ChangeStartup(string expected, string replacement);

    internal static string StartupCommand(string exe) { return "\"" + exe + "\" --startup"; }

    internal static bool MatchesStartup(string value, string exe)
    {
        string command = (value ?? "").Trim();
        return command.Equals(StartupCommand(exe), StringComparison.OrdinalIgnoreCase)
            || command.Equals("\"" + exe + "\"", StringComparison.OrdinalIgnoreCase)
            || command.Equals(exe + " --startup", StringComparison.OrdinalIgnoreCase)
            || command.Equals(exe, StringComparison.OrdinalIgnoreCase);
    }
}

#if !HARNESS
internal sealed class WindowsHost : InstallHost
{
    const string Registration = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\LaoWuCat";
    const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
    static readonly string[] Fields = { "DisplayName", "DisplayVersion", "InstallLocation", "DisplayIcon",
        "Publisher", "InstallDate", "EstimatedSize", "UninstallString", "NoModify", "NoRepair",
        "OwnerId", "AppHash", "RemoverHash", "DesktopLink", "MenuLink", "CreatedFolder" };

    internal WindowsHost() : base(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
        Environment.GetFolderPath(Environment.SpecialFolder.Programs),
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "LaoWuCat"),
        @"Local\LaoWuCat8") {}

    internal override Dictionary<string, object> Read()
    {
        using (RegistryKey key = Registry.CurrentUser.OpenSubKey(Registration))
        {
            if (key == null) return null;
            var result = new Dictionary<string, object>();
            foreach (string name in Fields)
            {
                object value = key.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
                if (value != null) result[name] = value;
            }
            return result;
        }
    }

    internal override void Write(Dictionary<string, object> values)
    {
        bool remove = false;
        using (RegistryKey key = values == null ? Registry.CurrentUser.OpenSubKey(Registration, true) :
            Registry.CurrentUser.CreateSubKey(Registration))
        {
            if (key == null)
            {
                if (values == null) return;
                throw new IOException("无法保存应用登记信息。");
            }
            foreach (string name in Fields)
            {
                object value;
                if (values != null && values.TryGetValue(name, out value)) key.SetValue(name, value);
                else key.DeleteValue(name, false);
            }
            remove = values == null && key.SubKeyCount == 0 && key.ValueCount == 0;
        }
        if (remove) Registry.CurrentUser.DeleteSubKey(Registration, false);
    }

    // A value of another registry type is foreign. Treat it like an unknown
    // command rather than expanding it or converting it to a normal string.
    static string ReadCommand(RegistryKey key)
    {
        if (key == null) return null;
        object raw = key.GetValue("LaoWuCat", null, RegistryValueOptions.DoNotExpandEnvironmentNames);
        if (raw == null) return null;
        return raw is string && key.GetValueKind("LaoWuCat") == RegistryValueKind.String ? (string)raw : "";
    }

    internal override string ReadStartup()
    {
        using (RegistryKey key = Registry.CurrentUser.OpenSubKey(Run)) return ReadCommand(key);
    }

    internal override void ChangeStartup(string expected, string replacement)
    {
        using (RegistryKey key = replacement == null ? Registry.CurrentUser.OpenSubKey(Run, true)
            : Registry.CurrentUser.CreateSubKey(Run))
        {
            if (key == null || ReadCommand(key) != expected)
                throw new IOException("启动项已发生变化，请检查后重试。");
            if (replacement == null) key.DeleteValue("LaoWuCat", false);
            else key.SetValue("LaoWuCat", replacement, RegistryValueKind.String);
            if (ReadCommand(key) != replacement) throw new IOException("Windows 未保存开机启动设置。");
        }
    }
}
#endif

internal static class Shortcuts
{
    const string Caption = "老吴的猫";
    const string Description = "打开老吴的猫桌面伙伴";
    internal static string Location(string directory, string filename)
    {
        if (String.IsNullOrEmpty(directory) || String.IsNullOrEmpty(filename)) return null;
        // Never take the directory portion of a link path from a registration.
        for (int n = 1; n <= 99; n++)
        {
            string name = n == 1 ? Caption + ".lnk" : Caption + " (" + n + ").lnk";
            if (filename == name) return Path.Combine(directory, name);
        }
        return null;
    }

    internal static string FreeLocation(string directory)
    {
        if (String.IsNullOrEmpty(directory) || !Directory.Exists(directory))
            throw new IOException("找不到快捷方式目录，请取消勾选对应选项后重试。");
        for (int n = 1; n <= 99; n++)
        {
            string name = n == 1 ? Caption + ".lnk" : Caption + " (" + n + ").lnk";
            string path = Path.Combine(directory, name);
            if (!File.Exists(path) && !Directory.Exists(path)) return path;
        }
        throw new IOException("同名快捷方式太多，无法创建新的快捷方式。");
    }

    internal static void Create(string path, string exe)
    {
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
        dynamic link = null;
        try
        {
            link = shell.CreateShortcut(path);
            link.TargetPath = exe;
            link.Arguments = "";
            link.Description = Description;
            link.WorkingDirectory = Path.GetDirectoryName(exe);
            link.IconLocation = exe + ",0";
            link.Save();
        }
        finally
        {
            if (link != null) Marshal.FinalReleaseComObject(link);
            Marshal.FinalReleaseComObject(shell);
        }
        if (!File.Exists(path)) throw new IOException("无法保存快捷方式，请检查文件夹权限。");
    }

    internal static bool IsOurs(string path, string exe)
    {
        if (path == null || !File.Exists(path) || (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            return false;
        dynamic shell = null, link = null;
        try
        {
            shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
            link = shell.CreateShortcut(path);
            return String.Equals((string)link.TargetPath, exe, StringComparison.OrdinalIgnoreCase)
                && String.IsNullOrEmpty((string)link.Arguments) && (string)link.Description == Description;
        }
        catch (COMException) { return false; }
        finally
        {
            if (link != null) Marshal.FinalReleaseComObject(link);
            if (shell != null) Marshal.FinalReleaseComObject(shell);
        }
    }
}

// IFileOpenDialog provides the native Windows address bar and "new folder".
internal static class FolderPicker
{
    [ComImport, Guid("d57c7288-d4ad-4768-be02-9d969532d960"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IFileOpenDialog
    {
        [PreserveSig] int Show(IntPtr owner);
        void SetFileTypes(uint count, IntPtr filters);
        void SetFileTypeIndex(uint index);
        void GetFileTypeIndex(out uint index);
        void Advise(IntPtr sink, out uint cookie);
        void Unadvise(uint cookie);
        void SetOptions(uint options);
        void GetOptions(out uint options);
        void SetDefaultFolder(IShellItem folder);
        void SetFolder(IShellItem folder);
        void GetFolder(out IShellItem folder);
        void GetCurrentSelection(out IShellItem item);
        void SetFileName([MarshalAs(UnmanagedType.LPWStr)] string name);
        void GetFileName([MarshalAs(UnmanagedType.LPWStr)] out string name);
        void SetTitle([MarshalAs(UnmanagedType.LPWStr)] string title);
        void SetOkButtonLabel([MarshalAs(UnmanagedType.LPWStr)] string label);
        void SetFileNameLabel([MarshalAs(UnmanagedType.LPWStr)] string label);
        void GetResult(out IShellItem item);
    }
    [ComImport, Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IShellItem
    {
        void BindToHandler(IntPtr ctx, ref Guid handler, ref Guid iid, out IntPtr result);
        void GetParent(out IShellItem parent);
        void GetDisplayName(uint displayType, [MarshalAs(UnmanagedType.LPWStr)] out string result);
        void GetAttributes(uint mask, out uint value);
        void Compare(IShellItem other, uint hint, out int order);
    }
    [DllImport("shell32.dll", CharSet=CharSet.Unicode, PreserveSig=true)]
    static extern int SHCreateItemFromParsingName(string path, IntPtr binding, ref Guid iid,
        [MarshalAs(UnmanagedType.Interface)] out IShellItem result);

    internal static string Choose(Window owner, string current)
    {
        var dlg = (IFileOpenDialog)Activator.CreateInstance(Type.GetTypeFromCLSID(
            new Guid("dc1c5a9c-e88a-4dde-a5a1-60f82a20aef7")));
        IShellItem first = null, chosen = null;
        try
        {
            uint opt;
            dlg.GetOptions(out opt);
            dlg.SetOptions(opt | 0x20u | 0x40u | 0x800u | 0x2000000u);
            dlg.SetTitle("选择安装文件夹");
            dlg.SetOkButtonLabel("选择此文件夹");
            string initial = current;
            while (!String.IsNullOrEmpty(initial) && !Directory.Exists(initial))
                initial = Path.GetDirectoryName(initial);
            Guid iid = typeof(IShellItem).GUID;
            if (!String.IsNullOrEmpty(initial) && SHCreateItemFromParsingName(initial, IntPtr.Zero, ref iid, out first) == 0)
                dlg.SetFolder(first);
            int hr = dlg.Show(new WindowInteropHelper(owner).Handle);
            if (hr == unchecked((int)0x800704c7)) return null;
            Marshal.ThrowExceptionForHR(hr);
            dlg.GetResult(out chosen);
            string name;
            chosen.GetDisplayName(0x80058000u, out name);
            return name;
        }
        finally
        {
            if (first != null) Marshal.FinalReleaseComObject(first);
            if (chosen != null) Marshal.FinalReleaseComObject(chosen);
            Marshal.FinalReleaseComObject(dlg);
        }
    }
}
