using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
internal class SetupPreview
{
    // Read the final embedded setup screen. Never call its entry point or an install command.
    [STAThread]static void Main(string[] args)
    {
        var app=new Application(){ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var a=Assembly.LoadFrom(Path.GetFullPath(args[0]));
        Type type=a.GetType("SetupWindow",true);
        var host=Activator.CreateInstance(a.GetType("WindowsHost",true),true);
        var setup=Activator.CreateInstance(type,BindingFlags.NonPublic|BindingFlags.Instance,null,new object[]{host,false,false},null);
        var w=(Window)type.GetField("Window",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(setup);
        var v=(FrameworkElement)w.Content;
        v.Measure(new Size(w.Width,w.Height));v.Arrange(new Rect(0,0,w.Width,w.Height));v.UpdateLayout();
        var b=new RenderTargetBitmap((int)w.Width,(int)w.Height,96,96,PixelFormats.Pbgra32);b.Render(v);
        var p=new PngBitmapEncoder();p.Frames.Add(BitmapFrame.Create(b));
        using(var output=File.Create(args[1]))p.Save(output);
        w.Close();app.Shutdown();
    }
}