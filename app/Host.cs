using System;
using System.IO;
using System.Collections.Generic;
using System.Windows;
using System.Linq;
using System.Threading;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Reflection;
using Forms=System.Windows.Forms;

namespace LaoWuCat
{
    internal static class Launch
    {
#if SANDBOX
        const string Instance=@"Local\LaoWuCat8.Sandbox";
#else
        const string Instance=@"Local\LaoWuCat8";
#endif
        [STAThread]public static int Main(string[] args)
        {
            bool fresh;
            using(var mutex=new Mutex(true,Instance,out fresh))
            using(var activate=new EventWaitHandle(false,EventResetMode.AutoReset,Instance+".Show"))
            using(var exit=new EventWaitHandle(false,EventResetMode.AutoReset,Instance+".Exit")){
                bool startup=args.Contains("--startup");
                if(!fresh){if(!startup)activate.Set();return 0;}
                string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"LaoWuCat");
#if SANDBOX
                root=Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),"isolated-profile");
                UpdateClient.DataDirectory=Path.Combine(root,"Updates");
#endif
                try{
                    var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
                    var host=new Host(root);
                    var showReg=ThreadPool.RegisterWaitForSingleObject(activate,(v,t)=>app.Dispatcher.BeginInvoke(new Action(host.ShowPanel)),null,-1,false);
                    var exitReg=ThreadPool.RegisterWaitForSingleObject(exit,(v,t)=>app.Dispatcher.BeginInvoke(new Action(host.Quit)),null,-1,false);
                    app.SessionEnding+=delegate{host.Cleanup();};
                    app.Exit+=delegate{host.Cleanup();};
                    host.Start(startup);
                    InAppUpdate.ReportRestart(args, host.Panel.Toast);
                    try{return app.Run();}finally{showReg.Unregister(null);exitReg.Unregister(null);host.Cleanup();}
                }catch(Exception ex){
                    try{Directory.CreateDirectory(root);File.WriteAllText(Path.Combine(root,"startup-error.log"),ex.ToString());}catch{}
                    if(!startup)MessageBox.Show("小猫启动出错。"+Environment.NewLine+ex.Message,"老吴的猫",MessageBoxButton.OK,MessageBoxImage.Error);
                    return 1;
                }finally{mutex.ReleaseMutex();}
            }
        }
    }

    internal sealed class Host
    {
        internal const int CheckMinutes = 15;
        public readonly PetState S;
        public readonly Profile Data;
        public readonly Rewards Game;
        public readonly PetWindow Pet;
        public readonly Desk Panel;
        public readonly PressCounter Counter=new PressCounter();
        readonly DispatcherTimer pulse=new DispatcherTimer(DispatcherPriority.Background);
        readonly DispatcherTimer network=new DispatcherTimer(DispatcherPriority.Background);
        Forms.NotifyIcon tray;
        System.Drawing.Icon ico;
        bool dirty,closed,savingFailed;
        int ticks;
        public bool Closed {get{return closed;}}
        public bool CounterUnavailable {get;private set;}
        public Host(string folder)
        {
            Data=new Profile(folder);
            S=Data.Load();
            Game=new Rewards(S,new Random());
            Pet=new PetWindow(S);
            Panel=new Desk(this);
            Pet.OpenPanel+=ShowPanel;
            Pet.OpenAlbum+=delegate{Open(3,0);};
            Pet.OpenCloset+=delegate(int g){Open(1,g);};
            Pet.OpenSkinGallery+=OpenSkinGallery;
            Pet.OpenGames+=delegate(int g){Open(2,g);};
            Pet.OpenArena+=delegate{Open(5,0);};
            Pet.OpenRanks+=delegate{Panel.OpenRanks(0);};
            Pet.OpenChats+=Panel.OpenChats;
            Pet.OpenPractice+=Panel.StartPractice;
            Pet.OpenCards+=Panel.OpenCards;
            Pet.Changed+=delegate{dirty=true;Panel.FromPet();};
            Pet.Quit+=Quit;
            Counter.Released+=OnKey;
        }
        public void Start(bool startup)
        {
            Tray();
            // Counting is scoped to this client session, independent of old
            // profile preferences, panel visibility and pet animation state.
            try{Counter.Start();}
            catch(Exception){CounterUnavailable=true;Counter.Dispose();}
            // The older campaign is closed. Keep previously credited funds
            // intact and commit the current upgrade reward before any play.
            S.CardGift842Processed=true;
            Data.ApplyCardGift851(S);
            Panel.QueueCompensation(Compensation832.Apply(Data,S));
            RefreshTray();
            if(!Panel.SyncRequired(!startup)){
                if(!S.Hidden)Pet.Show();
                Panel.StartSocial();
                if(!startup) ShowPanel();
            }
            long shown=S.Today;
            pulse.Interval=TimeSpan.FromMilliseconds(1000);
            pulse.Tick+=delegate{
                ticks++;
                if(S.RollDay(DateTime.Today)){dirty=true;Pet.RefreshPet();Panel.FromPet();}
                if(!Panel.RequiredLocked){
                    Panel.SocialPulse(DateTime.Now);
                    Panel.ShowCompensation();
                }
                Panel.RemindUpdate(DateTime.UtcNow);
                if(!S.CardGift851Processed&&ticks%15==0&&!closed)
                    Data.ApplyCardGift851(S);
                if(ticks%5==0&&dirty) Save();
                if(shown!=S.Today){shown=S.Today;RefreshTray();}
            };
            pulse.Start();
            network.Interval=TimeSpan.FromSeconds(7);
            network.Tick+=delegate{
                network.Interval=TimeSpan.FromMinutes(CheckMinutes);
                if(S.AutoCheck&&UpdateClient.IsConfigured)Panel.CheckNews(false);
            };
            network.Start();
        }
        void RefreshTray()
        {
            if(tray==null)return;
            tray.Text=CounterUnavailable?"老吴的猫  ·  计数不可用，请退出后重新启动":
                "老吴的猫  ·  今日 "+S.Today.ToString("N0")+" 次\n"+Desk.CountNotice;
        }
        void Tray()
        {
            using(var str=Atlas.Read("app.ico"))ico=new System.Drawing.Icon(str,32,32);
            tray=new Forms.NotifyIcon{Icon=ico,Text="老吴的猫",Visible=true};
            var menu=new PetMenu(S,TrayCommand);
            var popup=menu.Menu;
            tray.MouseClick+=delegate(object o,Forms.MouseEventArgs e){
                if(Panel.RequiredLocked||e.Button==Forms.MouseButtons.Left)ShowPanel();
                else if(e.Button==Forms.MouseButtons.Right){
                    popup.Placement=System.Windows.Controls.Primitives.PlacementMode.MousePoint;
                    menu.Tray(new PetDesktop().Current());
                    popup.IsOpen=true;
                    var source=System.Windows.PresentationSource.FromVisual(popup) as System.Windows.Interop.HwndSource;
                    if(source!=null)SetForegroundWindow(source.Handle);
                }
            };
            tray.BalloonTipClicked+=delegate{Open(4,1);};
        }
        [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr hwnd);
        internal void TrayCommand(string action)
        {
            if(Panel.RequiredLocked){if(action=="quit")Panel.QuitRequired();else ShowPanel();return;}
            switch(action){
                case "panel":ShowPanel();break;
                case "skins":Open(1,0);break;
                case "new-skins":OpenSkinGallery();break;
                case "closet":Open(1,1);break;
                case "cards":Panel.OpenCards();break;
                case "practice":Panel.StartPractice();break;
                case "duel":Open(5,0);break;
                case "rank":Panel.OpenRanks(0);break;
                case "chat":Panel.OpenChats();break;
                case "draw":Open(2,0);break;
                case "furnace":Open(2,1);break;
                case "album":Open(3,0);break;
                case "journal":Open(3,1);break;
                case "toggle":TogglePet();break;
                case "home":Home();break;
                case "settings":Open(4,0);break;
                case "quit":Quit();break;
            }
        }
        public void Alert(string title,string body)
        {
            if(tray!=null)tray.ShowBalloonTip(5000,title,body.Length>130?body.Substring(0,130)+"…":body,Forms.ToolTipIcon.Info);
        }
        public void TogglePet()
        {
            if(Panel.OnBattlefield){Open(5,0);return;}
            S.Hidden=!S.Hidden;
            if(S.Hidden) Pet.Hide();else{Pet.Show();Pet.RefreshPet();}
            dirty=true;Panel.FromPet();
        }
        public void Home(){if(Panel.OnBattlefield){Open(5,0);return;}if(S.Hidden)TogglePet();Pet.BringHome();}
        public void Action(string action)
        {
            if(Panel.OnBattlefield){Open(5,0);return;}
            if(S.Hidden)TogglePet();Pet.Act(action);
        }
        public void Change(){dirty=true;Pet.RefreshPet();}
        public void Save()
        {
            if(Data.Save(S)){dirty=false;savingFailed=false;}
            else if(!savingFailed){savingFailed=true;Panel.Toast("未能写入存档，请检查磁盘空间或权限");}
        }
        public bool SaveForUpdate()
        {
            if(closed)return false;
            Save();
            return !savingFailed;
        }
        internal void OnKey()
        {
            if(closed||CounterUnavailable)return;
            var gift=S.Press(DateTime.Today);
            dirty=true;
            bool ticket=S.Total%PetState.TicketCost==0;
            if(!S.Hidden&&!Panel.RequiredLocked&&!Panel.OnBattlefield){
                Pet.Hit();
                if(S.UnlockAlert&&(ticket||gift!=null))
                    Pet.Say(gift!=null?"收到「"+gift.Name+"」"+(ticket?"  抽奖券 +1":""):"抽奖券 +1  ·  共 "+S.Tickets+" 张");
            }
            Panel.OnCount(ticket,gift);
            if(ticket||gift!=null) Save();
        }
        void OpenSkinGallery()
        {
            if(closed||Panel.RequiredLocked)return;
            Open(1,0);Panel.OpenSkinGallery(Catalog.Find(S.Skin));
        }
        public void Open(int page,int sub)
        {
            if(closed)return;
            if(Panel.RequiredLocked){ShowPanel();return;}
            S.Mini=false;Panel.Navigate(page,sub);ShowPanel();
        }
        public void ShowPanel(){if(closed)return;Panel.Reveal();}
        public void Quit(){if(closed)return;Cleanup();Application.Current.Shutdown();}
        public void Cleanup()
        {
            if(closed)return;closed=true;
            pulse.Stop();network.Stop();Counter.Dispose();
            Panel.StopOrchard();Panel.StopCards();Panel.ClearGameAudio();Panel.StopSocial();Panel.CloseArena();Panel.StopChecks();
            Save();Pet.Close();Panel.Close();
            if(tray!=null){tray.Visible=false;tray.Dispose();tray=null;}
            if(ico!=null)ico.Dispose();
        }
    }
}
