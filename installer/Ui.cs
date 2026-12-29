using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;

#if !HARNESS
internal static class Setup
{
    [STAThread]
    public static int Main()
    {
        try
        {
            var host = new WindowsHost();
#if REMOVE
            // A running image cannot remove itself. Use a verified, version-specific
            // copy in the current user's temporary folder. Both paths require the
            // same interactive confirmation and the same current registration.
            var old = Installation.Read(host);
            if (old == null) throw new IOException("未找到当前用户的安装记录。");
            string me = Assembly.GetExecutingAssembly().Location;
            string copy = Path.Combine(Path.GetTempPath(), "LaoWuCat-Remove-" + old.RemoveHash + ".exe");
            if (!Installation.OwnFile(me, old.RemoveHash) || old.AppHash != Package.AppHash || old.Comparison != 0)
                throw new IOException("卸载程序与当前版本不一致，请从系统的应用列表重新打开卸载程序。");
            if (Installation.Same(me, old.Remove))
            {
                if (!File.Exists(copy)) File.Copy(me, copy, false);
                if (!Installation.OwnFile(copy, old.RemoveHash)) throw new IOException("无法准备卸载文件，请清理临时目录后重试。");
                using (Process child = Process.Start(new ProcessStartInfo(copy)
                    { WorkingDirectory = Path.GetDirectoryName(copy), UseShellExecute = false })) {}
                return 0;
            }
            if (!Installation.Same(me, copy)) throw new IOException("请从系统的应用列表打开卸载程序。");
            bool remove = true;
#else
            bool remove = false;
#endif
            bool first;
            using (var mutex = new Mutex(true, @"Local\LaoWuCat8.Setup", out first))
            {
                if (!first) throw new IOException("已有一个安装或卸载窗口正在运行。");
                var app = new Application();
                var ui = new SetupWindow(host, remove, true);
                app.Run(ui.Window);
                mutex.ReleaseMutex();
                return ui.ExitCode;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(SetupWindow.Friendly(ex), Installation.Product, MessageBoxButton.OK, MessageBoxImage.Information);
            return 1;
        }
    }
}
#endif

internal sealed class SetupWindow
{
    internal readonly Window Window;
    readonly InstallHost host;
    readonly Installation prior;
    readonly bool remove;
    bool busy, complete, blocked;
    string launch;
    internal int ExitCode { get; private set; }
    internal bool AutoUpgrade { get { return !remove && prior != null && prior.Comparison > 0; } }
    internal bool IsBlocked { get { return blocked; } }
    internal string Destination { get { return Find<TextBox>("Location").Text; } }
    internal bool DesktopSelected { get { return Find<CheckBox>("Desktop").IsChecked == true; } }
    internal bool MenuSelected { get { return Find<CheckBox>("Menu").IsChecked == true; } }
    internal bool StartupSelected { get { return prior == null && Find<CheckBox>("Startup").IsChecked == true; } }

    T Find<T>(string name) where T : FrameworkElement { return (T)Window.FindName(name); }
    void Label(string name, string text) { Find<TextBlock>(name).Text = text; }
    void Show(string name, bool visible) { Find<FrameworkElement>(name).Visibility = visible ? Visibility.Visible : Visibility.Collapsed; }
    static Brush Color(string value) { return (Brush)new BrushConverter().ConvertFromString(value); }
    static Stream Asset(string name)
    {
        var package = Assembly.GetExecutingAssembly();
#if !REMOVE
        if (name == "Hero.png")
        {
            // A bounded slice of an existing manifest resource. No assembly
            // loading, PE parsing, extraction or execution is needed.
            using (var input = package.GetManifestResourceStream("Remove.exe"))
            {
                if (input == null || input.Length < Package.HeroOffset + (long)Package.HeroLength)
                    throw new InvalidDataException("安装插图资源不完整。");
                input.Position = Package.HeroOffset;
                using (var reader = new BinaryReader(input))
                {
                    byte[] data = reader.ReadBytes(Package.HeroLength);
                    if (data.Length != Package.HeroLength) throw new EndOfStreamException();
                    return new MemoryStream(data, false);
                }
            }
        }
#endif
        return package.GetManifestResourceStream(name);
    }

    internal SetupWindow(InstallHost platform, bool uninstall, bool interactive)
    {
        host = platform;
        prior = Installation.Read(host);
        remove = uninstall;
        if (remove && prior == null) throw new IOException("没有找到安装记录。");
        ExitCode = 2;
        using (Stream layout = Asset("Window.xaml")) Window = (Window)XamlReader.Load(layout);
        using (Stream image = Asset("Hero.png"))
        {
            var picture = new BitmapImage();
            picture.BeginInit();
            picture.CacheOption = BitmapCacheOption.OnLoad;
            picture.StreamSource = image;
            picture.EndInit();
            picture.Freeze();
            Find<Image>("Hero").Source = picture;
        }
        double scale = Math.Min(1, Math.Min(SystemParameters.WorkArea.Width / Window.Width,
            SystemParameters.WorkArea.Height / Window.Height));
        Window.Width *= scale;
        Window.Height *= scale;
        Window.Title = "老吴的猫 · " + (remove ? "卸载" : prior == null ? "安装" : "更新");
        Label("VersionText", "v" + Package.Version);
        Window.Closing += delegate(object sender, CancelEventArgs e) { if (busy) e.Cancel = true; };
        Window.PreviewKeyDown += delegate(object sender, KeyEventArgs e) {
            if (!busy && e.Key == Key.Escape) { Window.Close(); e.Handled = true; }
        };
        Find<Border>("DragArea").MouseLeftButtonDown += delegate {
            if (Mouse.LeftButton == MouseButtonState.Pressed) Window.DragMove();
        };
        Find<FrameworkElement>("HeroPanel").MouseLeftButtonDown += delegate {
            if (Mouse.LeftButton == MouseButtonState.Pressed) Window.DragMove();
        };
        Find<Button>("Close").Click += delegate { Window.Close(); };
        Find<Button>("Cancel").Click += delegate { Window.Close(); };
        Find<Button>("Minimize").Click += delegate { Window.WindowState = WindowState.Minimized; };
        Find<Button>("Browse").Click += delegate {
            try
            {
                string selected = FolderPicker.Choose(Window, Destination);
                if (selected == null) return;
                if (!Installation.Same(Path.GetFileName(selected.TrimEnd('\\')), "LaoWuCat"))
                    selected = Path.Combine(selected, "LaoWuCat");
                Find<TextBox>("Location").Text = selected;
                Find<TextBox>("Location").CaretIndex = selected.Length;
            }
            catch (Exception ex) { Warning(Friendly(ex)); }
        };
        Find<Button>("Primary").Click += delegate {
            if (busy) return;
            if (blocked || (complete && launch == null)) Window.Close();
            else if (complete) Launch();
            else Start();
        };
        Find<TextBox>("Location").TextChanged += delegate {
            Label("Notice", "");
            Find<TextBox>("Location").ToolTip = Destination;
            Capacity();
        };
        Find<TextBox>("Location").GotKeyboardFocus += delegate { Find<Border>("PathBorder").BorderBrush = Color("#428766"); };
        Find<TextBox>("Location").LostKeyboardFocus += delegate { Find<Border>("PathBorder").BorderBrush = Color("#D7E2DC"); };
        Find<TextBox>("Location").Text = prior == null ? host.DefaultFolder : prior.Folder;
        Initial();
        if (interactive && AutoUpgrade)
        {
            Window.ContentRendered += delegate {
                if (!busy && !complete && !blocked) Start();
            };
        }
    }

    void Initial()
    {
        Show("Progress", false);
        Show("Summary", false);
        Show("Options", true);
        Show("Actions", true);
        Show("Cancel", true);
        Show("Startup", prior == null);
        Show("Privacy", prior == null);
        Show("Subtitle", prior != null);
        Find<Button>("Close").IsEnabled = true;
        if (prior == null) return;
        Find<TextBox>("Location").IsReadOnly = true;
        Show("Browse", false);
        Find<CheckBox>("Desktop").IsChecked = Shortcuts.IsOurs(Shortcuts.Location(host.Desktop, prior.DesktopLink), prior.App);
        Find<CheckBox>("Menu").IsChecked = Shortcuts.IsOurs(Shortcuts.Location(host.Programs, prior.MenuLink), prior.App);
        if (remove)
        {
            Label("TitleText", "卸载老吴的猫？");
            Label("Subtitle", "将关闭桌宠，移除程序、快捷方式和开机自启项。");
            Show("Links", false);
            Label("Capacity", "本地存档保留，重新安装后可以继续使用。");
            Label("PrimaryLabel", "确认卸载");
            Find<Button>("Primary").Background = Color("#AC4C31");
            Label("Footnote", "你的猫咪、装饰和打字记录都会保留");
        }
        else if (prior.Comparison < 0)
        {
            blocked = true;
            ExitCode = 3;
            Label("TitleText", "你已安装更新的版本");
            Label("Subtitle", "当前版本 v" + prior.VersionText + "，本安装包为 v" + Package.Version + "。");
            Summary("已保护当前版本", "请使用与当前版本相同或更新的安装包。已安装的文件和存档都没有改变。");
            Show("Cancel", false);
            Show("Arrow", false);
            Label("PrimaryLabel", "知道了");
            Label("Footnote", "");
        }
        else if (AutoUpgrade)
        {
            Label("TitleText", "正在更新老吴的猫");
            Label("Subtitle", "v" + prior.VersionText + "   →   v" + Package.Version + "     ·     保留设置和存档");
            Show("Links", false);
            Show("Actions", false);
            Show("Options", false);
            Show("Progress", true);
            Report(0, "正在检查已安装的版本…");
            Label("ProgressPath", prior.Folder);
            Label("Footnote", "完成前请勿关闭电脑");
        }
        else
        {
            Label("TitleText", "已安装此版本");
            Label("Subtitle", "可以修复程序文件，或调整桌宠的快捷方式。");
            Label("PrimaryLabel", "修复安装");
            Label("Footnote", "修复时会先关闭桌宠，保留设置和存档");
        }
    }

    void Capacity()
    {
        if (remove) return;
        string total = "需要 " + Installation.MiB(InstallerEngine.Required).ToString("0.0") + " MB";
        try
        {
            string drive = Path.GetPathRoot(Destination);
            if (!String.IsNullOrEmpty(drive) && drive.Length == 3 && drive[1] == ':')
            {
                var info = new DriveInfo(drive);
                if (info.DriveType == DriveType.Fixed && info.IsReady)
                    total += "    ·    可用 " + (Installation.MiB(info.AvailableFreeSpace) / 1024).ToString("0.0") + " GB";
            }
        }
        catch (Exception) { /* Validation runs before any changes. */ }
        Label("Capacity", total);
    }

    internal static string Friendly(Exception ex)
    {
        if (ex is UnauthorizedAccessException) return "无法写入此位置，请选择有写入权限的文件夹。";
        if (ex is PathTooLongException) return "文件夹路径太长，请选择更短的路径。";
        if (ex is COMException) return "Windows 无法处理快捷方式或文件夹。请检查系统设置后重试。";
        if (ex is IOException && ((ex.HResult & 65535) == 32 || (ex.HResult & 65535) == 33))
            return "有文件仍被占用。请关闭桌宠和相关程序后重试。";
        return ex.Message;
    }

    void Warning(string text)
    {
        if (complete) Show("Privacy", false);
        Label("Notice", text.Length > 51 ? text.Substring(0, 50) + "…" : text);
        Find<TextBlock>("Notice").ToolTip = text;
    }

    void Summary(string title, string message)
    {
        Show("Options", false);
        Show("Summary", true);
        Label("SummaryTitle", title);
        Label("SummaryBody", message.Length > 105 ? message.Substring(0, 104) + "…" : message);
        Find<TextBlock>("SummaryBody").ToolTip = message;
    }

    internal void Report(int n, string text)
    {
        Label("Step", text);
        Label("Percent", n + "%");
        Find<Border>("Fill").Width = Math.Max(8, 388 * n / 100.0);
    }

    internal void Working()
    {
        busy = true;
        Find<Button>("Close").IsEnabled = false;
        Show("Actions", false);
        Show("Options", false);
        Show("Summary", false);
        Show("Privacy", false);
        Show("Subtitle", true);
        Show("Progress", true);
        Label("Notice", "");
        Label("TitleText", remove ? "正在卸载" : prior == null ? "正在安装老吴的猫" : AutoUpgrade ? "正在更新老吴的猫" : "正在修复安装");
        Label("Subtitle", AutoUpgrade ? "v" + prior.VersionText + "   →   v" + Package.Version + "     ·     保留设置和存档" :
            remove ? "正在移除程序，本地存档会保留。" : "请稍候，完成后就可以打开桌宠了。");
        Label("ProgressPath", Destination);
        Label("Footnote", "完成前请勿关闭电脑");
        Report(0, "正在准备…");
    }

    void Start()
    {
        string selected = Destination;
        bool desktop = DesktopSelected, menu = MenuSelected, startup = StartupSelected;
        Working();
        var worker = new Thread(delegate()
        {
            try
            {
                var engine = new InstallerEngine(host, delegate(int n, string text) {
                    Window.Dispatcher.BeginInvoke(new Action(delegate { Report(n, text); }));
                });
                string path = null;
                bool retained = false;
                if (remove) retained = engine.Uninstall(selected);
                else path = engine.Install(selected, desktop, menu, startup);
                Window.Dispatcher.BeginInvoke(new Action(delegate { Completed(path, retained); }));
            }
            catch (Exception ex)
            {
                Window.Dispatcher.BeginInvoke(new Action(delegate { Failed(Friendly(ex)); }));
            }
        });
        worker.SetApartmentState(ApartmentState.STA);
        worker.Start();
    }

    internal void Failed(string reason)
    {
        busy = false;
        ExitCode = 1;
        if (prior == null)
        {
            Initial();
            Label("TitleText", "暂时没装好");
            Label("PrimaryLabel", "重新安装");
            Label("Footnote", "仅为当前 Windows 账号安装");
            Warning(reason);
        }
        else
        {
            Find<Button>("Close").IsEnabled = true;
            Show("Progress", false);
            Show("Actions", true);
            Label("TitleText", remove ? "卸载尚未完成" : AutoUpgrade ? "更新尚未完成" : "修复尚未完成");
            Label("Subtitle", "你的设置和存档已保留。");
            Summary("请检查后重试", reason);
            Label("PrimaryLabel", "重试");
            Label("Footnote", "");
        }
    }

    internal void Completed(string path, bool retained)
    {
        busy = false;
        complete = true;
        launch = path;
        ExitCode = 0;
        Label("Notice", "");
        Find<Button>("Close").IsEnabled = true;
        Show("Progress", false);
        Show("Actions", true);
        Show("Cancel", !remove);
        Show("Arrow", !remove);
        Show("Subtitle", true);
        Show("Privacy", !remove);
        Find<Border>("Privacy").Margin = new Thickness(0, 278, 0, 0);
        Label("TitleText", remove ? "卸载完成" : prior == null ? "小猫到家了" : AutoUpgrade ? "更新完成" : "修复完成");
        Label("Subtitle", remove ? "老吴的猫已从本机移除。" : "老吴的猫 v" + Package.Version + " 已准备好。");
        Label("PrimaryLabel", remove ? "完成" : "打开老吴的猫");
        Find<Button>("Cancel").Content = "稍后再说";
        Find<Button>("Primary").Background = Color("#173F39");
        if (remove) Summary("本地存档已保留", retained ? "检测到文件已被修改，已原样保留。重新安装后可以继续使用存档。" :
            "再次安装后，你的打字记录、猫咪和装饰都还在。");
        else if (prior == null) Summary("随时打开小窗", "隐藏客户端后，单击系统托盘里的小猫图标，或双击桌宠就能重新打开。");
        else Summary("存档和偏好设置已保留", "已沿用你的安装目录。打字记录、猫咪和装饰都还在。");
        Label("Footnote", "");
    }

    void Launch()
    {
        try
        {
            if (!Installation.OwnFile(launch, Package.AppHash)) throw new IOException("程序文件已变化，请重新安装。");
            using (Process child = Process.Start(new ProcessStartInfo(launch)
                { WorkingDirectory = Path.GetDirectoryName(launch), UseShellExecute = false })) {}
            Window.Close();
        }
        catch (Exception ex) { Warning(Friendly(ex)); }
    }
}
