using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LaoWuCat
{
    // Exercise the actual shipped WPF window and the background check handler
    // without calling Host.Start, registering input, showing a tray or installing.
    internal static class HostedWindow
    {
        static void Check(bool ok,string name)
        {
            if(!ok)throw new InvalidDataException(name);
            Console.WriteLine("PASS "+name);
        }
        static IEnumerable<T> Children<T>(DependencyObject root) where T:DependencyObject
        {
            if(root is T)yield return (T)root;
            for(int i=0;i<VisualTreeHelper.GetChildrenCount(root);i++)
                foreach(var node in Children<T>(VisualTreeHelper.GetChild(root,i)))yield return node;
        }
        static void Picture(Window panel,string path)
        {
            panel.UpdateLayout();
            var element=(FrameworkElement)panel.Content;
            var image=new RenderTargetBitmap((int)element.ActualWidth,(int)element.ActualHeight,96,96,PixelFormats.Pbgra32);
            image.Render(element);
            var png=new PngBitmapEncoder();
            png.Frames.Add(BitmapFrame.Create(image));
            using(var f=File.Create(path))png.Save(f);
        }
        internal static void Run(Assembly binary,Type client,string temp,string output,UpdateInfo info)
        {
            Directory.CreateDirectory(output);
            bool offered=new Version((string)client.GetProperty("CurrentVersion").GetValue(null,null))<new Version(info.Version);
            string prefix=offered?"live-offer-":"live-";
            string profile=Path.Combine(temp,"isolated-ui");
            client.GetField("DataDirectory",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,Path.Combine(profile,"Updates"));
            var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
            var hostType=binary.GetType("LaoWuCat.Host",true);
            var host=Activator.CreateInstance(hostType,new object[]{profile});
            var state=hostType.GetField("S").GetValue(host);
            state.GetType().GetField("Hidden").SetValue(state,true);
            var panel=(Window)hostType.GetField("Panel").GetValue(host);
            panel.ShowInTaskbar=false;panel.ShowActivated=false;panel.Opacity=0;
            var type=panel.GetType();
            Func<string,object> saved=name=>state.GetType().GetField(name).GetValue(state);
            Func<bool> unread=()=>(bool)type.GetProperty("Unread",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(panel,null);
            var reading=type.GetField("checking",BindingFlags.NonPublic|BindingFlags.Instance);
            Exception failure=null;
            app.Startup+=async delegate {
                try {
                    Check((bool)saved("AutoCheck") && (bool)saved("NewsAlert") && !unread(),"fresh profile checks automatically, notifications enabled");
                    Check((int)state.GetType().GetField("TicketCost").GetRawConstantValue()==1000,"embedded client awards one ticket per 1000");
                    Check((int)hostType.GetField("CheckMinutes",BindingFlags.NonPublic|BindingFlags.Static).GetRawConstantValue()==15,"15 minute update interval");
                    Func<Task> fetch=async delegate {
                        type.GetMethod("CheckNews").Invoke(panel,new object[]{false});
                        for(int i=0;i<950&&(bool)reading.GetValue(panel);i++)await Task.Delay(50);
                        Check(!(bool)reading.GetValue(panel),"background check finished");
                    };
                    await fetch();
                    Check(unread() && (string)saved("AnnouncedNotice")==info.NoticeId && !panel.IsVisible,"signed notice queued while hidden");
                    type.GetMethod("Navigate").Invoke(panel,new object[]{0,0});
                    panel.Show();panel.UpdateLayout();
                    Picture(panel,Path.Combine(output,prefix+"unread.png"));
                    var button=Children<Button>(panel).Single(b=>AutomationProperties.GetName(b)=="版本与公告");
                    button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));panel.UpdateLayout();
                    var labels=Children<TextBlock>(panel).Select(t=>t.Text).ToList();
                    Check(!unread() && (string)saved("LastNotice")==info.NoticeId,"bell opens notice and marks it read");
                    Check(labels.Contains(info.NoticeTitle) && labels.Contains(info.NoticeBody),"public notice displayed verbatim");
                    if(offered){
                        Check((string)saved("LastRelease")==info.ReleaseId && (string)saved("AnnouncedRelease")==info.ReleaseId,
                            "bell acknowledges the offered release");
                        Check(labels.Contains(info.Notes)&&labels.Any(t=>t.Contains("新版本")&&t.Contains(info.Version)),
                            "old client renders the offered version and release notes");
                        Check(Children<Button>(panel).Count(b=>b.IsEnabled&&(AutomationProperties.GetName(b)??"").StartsWith("立即更新"))==1,
                            "one enabled in-app update button on the previous release");
                    }else Check(!labels.Any(t=>t.StartsWith("立即更新")),"no self-update button on the current version");
                    Picture(panel,Path.Combine(output,prefix+"notice.png"));
                    panel.Hide();
                    await fetch();
                    Check(!unread() && (string)saved("LastNotice")==info.NoticeId,"same notice stays read after another hidden check");
                }catch(Exception ex){failure=ex;}
                finally{hostType.GetMethod("Cleanup").Invoke(host,null);app.Shutdown();}
            };
            app.Run();
            if(failure!=null)throw failure;
        }
    }
}
