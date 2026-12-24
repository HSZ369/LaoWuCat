using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace LaoWuCat
{
    partial class Desk
    {
        internal void TestInstallFile(string file){RunUpdate(file);}
    }

    partial class Checks
    {
        static void RefuseImport(UpdateInfo info,string filename,string what)
        {
            bool rejected=false;
            try{UpdateClient.ImportUpdateAsync(info,filename,null,CancellationToken.None).GetAwaiter().GetResult();}
            catch(InvalidDataException){rejected=true;}
            catch(InvalidOperationException){rejected=true;}
            catch(IOException ex){if(!(ex.InnerException is InvalidDataException))throw;rejected=true;}
            Check(rejected,what);
        }
        static void OfflineChecks(string folder)
        {
            string path=Path.GetFullPath(folder);
            var root=Path.GetFullPath("work/offline-test-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            UpdateClient.DataDirectory=Path.Combine(root,"Updates");
            Directory.CreateDirectory(UpdateClient.DataDirectory);
            var origin=UpdateClient.SourceUrl;
            Check(origin==Protocol.PublicFeed,"built-in public subscription");
            var cache=Path.Combine(UpdateClient.DataDirectory,Protocol.HashText(origin).Substring(0,24)+".json");
            File.Copy(Path.Combine(path,"feed.json"),cache);
            var info=UpdateClient.ReadCached();
            Check(info!=null&&info.HasUpdate&&info.DeltaSize>0,"genuine signed later version");
            string full=Path.Combine(path,info.FileName),delta=Path.Combine(path,Protocol.DeltaName);
            string invalid=Path.Combine(root,"bad.exe"),corrupt=Path.Combine(root,"bad.lwdelta");
            string dest=UpdateClient.VerifiedPath(info);
            File.WriteAllText(invalid,"This file is not an approved package.");
            var host=new Host(Path.Combine(root,"profile"));var panel=host.Panel;
            try{
                host.S.Nickname="晴天";panel.ShowActivated=false;panel.Opacity=0;panel.ShowInTaskbar=false;panel.LoopbackArena=true;
                panel.Navigate(4,1);panel.Show();Pump(70);
                Check(TextOn(panel,"从文件更新")&&TextOn(panel,"立即更新"),"online and local commands");
                panel.DeskTestShot("import-ready");
                Click(panel,"对战");Click(panel,"创建房间");Click(panel,"在此建房 127.0.0.1");
                Click(panel,"版本与公告");Click(panel,"从文件更新");
                Check(TextOn(panel,"房间仍在使用")&&panel.CurrentRoom.Active,"update cannot interrupt live duel");
                panel.CloseArena();
                // Enter via a WPF event, matching the picker in a running Application.
                panel.Dispatcher.BeginInvoke(new Action(()=>panel.TestInstallFile(invalid)));
                AwaitDuel(()=>TextOn(panel,"文件大小不符"),"failed import in UI");
                panel.DeskTestShot("import-failed");
                Check(!File.Exists(dest)&&!host.Closed,"bad file never starts replacement");
                RefuseImport(info,cache,"reject unrecognized extension");
                using(var file=File.Create(invalid))file.SetLength(info.SizeBytes);
                RefuseImport(info,invalid,"reject same-size false installer");
                File.Copy(delta,corrupt);
                using(var file=File.Open(corrupt,FileMode.Open,FileAccess.ReadWrite)){
                    file.Position=17;int b=file.ReadByte();file.Position=17;file.WriteByte((byte)(b^1));
                }
                RefuseImport(info,corrupt,"reject same-size false delta");
                var stop=new CancellationTokenSource();stop.Cancel();bool cancelled=false;
                try{UpdateClient.ImportUpdateAsync(info,full,null,stop.Token).GetAwaiter().GetResult();}
                catch(OperationCanceledException){cancelled=true;}
                Check(cancelled&&!File.Exists(dest),"cancel without partial file");
                foreach(var item in new[]{delta,full}){
                    var installed=UpdateClient.ImportUpdateAsync(info,item,null,CancellationToken.None).GetAwaiter().GetResult();
                    Check(installed==dest&&Path.GetExtension(dest)==".lwupdate","data only, do not launch selected file");
                    using(var f=File.OpenRead(dest))UpdateClient.VerifyPackage(f,info);
                    using(var f=File.OpenRead(full))UpdateClient.VerifyPackage(f,info);
                    Check(!Directory.GetFiles(root,"*.partial",SearchOption.AllDirectories).Any(),"no temporary leftovers");
                }
                RefuseImport(info,corrupt,"failed import leaves verified cache intact");
                using(var f=File.OpenRead(dest))UpdateClient.VerifyPackage(f,info);
                File.WriteAllText(cache,"{}");
                RefuseImport(info,full,"never trust an unverified current manifest");
                Console.WriteLine("PASS local update "+info.Version+" from full file and delta, integrity, cancellation, stale cache, live match guard and retry UI");
            }finally{
                host.Cleanup();
                // All large fixture files are local to this disposable profile.
                foreach(string f in new[]{invalid,corrupt,dest})if(File.Exists(f))File.Delete(f);
            }
        }
    }
}
