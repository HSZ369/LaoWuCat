using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace LaoWuCat
{
    // Only UpdateClient creates news from the verified channel or its signed cache.
    // A mandatory offer replaces this app's panel. It never blocks the desktop.
    partial class Desk
    {
        internal bool RequiredPending {get{return news!=null&&news.HasUpdate&&news.IsRequired;}}
        internal bool RequiredLocked {get;private set;}
        bool deferNotice,restorePanel,restoreMinimized;
        double priorLeft,priorTop;
        string displayedOffer="";
        const double RequiredW=398,RequiredH=420;
        internal bool SyncRequired(bool requested=false)
        {
            if(host.Closed||stop.IsCancellationRequested)return false;
            if(!RequiredPending){
                deferNotice=false;
                if(RequiredLocked&&!Updating&&!choosingUpdate){
                    RequiredLocked=false;
                    displayedOffer="";Title="老吴的猫";
                    progressLabel=null;progressBar=null;Topmost=false;
                    if(!double.IsNaN(priorLeft)&&!double.IsNaN(priorTop)){Left=priorLeft;Top=priorTop;}
                    page=sub=0;Build();
                    if(!restorePanel)Hide();
                    else if(restoreMinimized)WindowState=WindowState.Minimized;
                    if(!s.Hidden&&!host.Pet.IsVisible){host.Pet.Show();host.Pet.RefreshPet();}
                    StartSocial();
                    if(IsVisible){PromptNickname();ShowCompensation();}
                }
                return RequiredLocked;
            }
            if(RequiredLocked){
                if(displayedOffer!=news.ReleaseId)Build();
                return true;
            }
            popups.HideRelease();
            if(Updating||choosingUpdate||checking)return true;
            if(RequiredMatchActive){
                if(!deferNotice){
                    deferNotice=true;
                    if(CardsPlaying||ArcadeBusy)CardToast("本局结束后需要更新桌宠");
                    else if(IsVisible)Toast("本局结束后需要更新桌宠");
                }
                return true;
            }
            RequiredLocked=true;
            restorePanel=requested||IsVisible;
            restoreMinimized=!requested&&IsVisible&&WindowState==WindowState.Minimized;
            priorLeft=Left;priorTop=Top;
            HoldChat();
            FinishBeforeRequired();
            popups.HideAll();
            host.Save();
            if(host.Pet.IsVisible)host.Pet.Hide();
            messageTimer.Stop();message=null;pawTimer.Stop();
            modal=false;mask=null;scroller=null;offset=0;
            Title="老吴的猫 · 需要更新";
            Build();
            var area=SystemParameters.WorkArea;
            Left=area.Left+(area.Width-Width)/2;Top=area.Top+(area.Height-Height)/2;
            BringRequired(false);
            return true;
        }
        void BringRequired(bool requested)
        {
            if(host.Closed)return;
            bool active=ShowActivated;
            try{
                if(!requested)ShowActivated=false;
                if(!IsVisible)Show();
                if(WindowState==WindowState.Minimized)WindowState=WindowState.Normal;
                if(requested){
                    restorePanel=true;restoreMinimized=false;
                    var area=SafeArea();
                    Left=Math.Max(area.Left-8,Math.Min(area.Right-Width+8,Left));
                    Top=Math.Max(area.Top-8,Math.Min(area.Bottom-Height+8,Top));
                }
                if(requested&&active)Activate();
                else if(active){
                    Topmost=true;
                    Dispatcher.BeginInvoke(new Action(delegate{
                        if(RequiredLocked&&!host.Closed)Topmost=false;
                    }),DispatcherPriority.ApplicationIdle);
                }
            }finally{ShowActivated=active;}
        }
        internal void QuitRequired()
        {
            if(!RequiredLocked||host.Closed||PreparingRestart)return;
            host.Quit();
        }
        void RequiredPage()
        {
            displayedOffer=news.ReleaseId;
            progressLabel=null;progressBar=null;
            var bounds=SystemParameters.WorkArea;
            double k=Math.Min(1,Math.Min((bounds.Width-4)/(RequiredW+24),(bounds.Height-4)/(RequiredH+24)));
            Frame.Width=RequiredW+24;Frame.Height=RequiredH+24;
            Frame.LayoutTransform=new ScaleTransform(k,k);
            Width=Frame.Width*k;Height=Frame.Height*k;
            Box(Frame,12,12,RequiredW,RequiredH,Paper,23,"#D7E4DB").Effect=Shadow(16,2,.18);
            var c=root=A(Frame,C(RequiredW,RequiredH),12,12);body=c;
            var title=Box(c,6,3,386,48,"#01000000",20);
            title.MouseLeftButtonDown+=delegate(object o,MouseButtonEventArgs e){
                if(e.LeftButton==MouseButtonState.Pressed)try{DragMove();}catch(InvalidOperationException){}
            };
            A(c,new Artwork(30,30,100,100,Art.Logo){IsHitTestVisible=false},18,11);
            L(c,"老吴的猫",56,15,16,Ink,true);
            Chip(c,273,16,104,"当前  v"+UpdateClient.CurrentVersion,Soft,Green);
            var hero=Box(c,17,53,364,106,Felt,18);
            hero.Background=Art.Fade("#103F36","#248363",15);
            Box(c,283,63,86,86,"#42D7FFDF",43);
            Box(c,290,70,72,72,"#FFECC0",36);
            var cat=new CatVisual{Width=88,Height=88,Still=true,IsHitTestVisible=false};
            cat.Pose(s.Skin,5,false,"","","");A(c,cat,282,63);
            L(c,"必须更新才能继续",35,69,21,White,true);
            L(c,"新版本  v"+news.Version,36,102,15,Gold,true,227);
            long size=news.DeltaSize>0?news.DeltaSize:news.SizeBytes;
            L(c,(news.DeltaSize>0?"优先增量  ":"完整安装包  ")+(size/1048576.0).ToString("0.0",CultureInfo.InvariantCulture)+" MB",36,128,12,"#DDF7EB");
            string note=String.IsNullOrWhiteSpace(news.Notes)?"此版本为必需更新。安装后会恢复桌宠并保留原来的存档。":news.Notes;
            var copy=Paragraph(c,note.Replace('\r',' ').Replace('\n',' ').Trim(),23,173,352,13,Ink);
            copy.LineHeight=20;copy.MaxHeight=61;copy.ToolTip=note;copy.IsHitTestVisible=true;
            Box(c,17,241,364,54,updateFailed?Peach:Soft,12);
            string status=updateFailed?updateMessage:checking?"正在重新核对版本…":
                netMessage.StartsWith("检查未完成")||netMessage.StartsWith("检查超时")?"暂时无法检查更新。请重试或使用官方安装包。":
                "将自动保存存档，保留敲键次数、收藏和游戏币。";
            if(Updating){
                status=updateStep==UpdateStep.Downloading?TransferText():
                    updateStep==UpdateStep.Cancelling?"正在停止下载…":
                    updateStep==UpdateStep.Verifying?"正在校验更新…":"正在保存进度并重启桌宠…";
                progressLabel=L(c,status,30,248,12,Green,true,332);
                progressBar=Bar(c,30,276,246,6,downloadPercent/100.0,Green,"#D4E7DB");
            }else{
                var t=Paragraph(c,status,30,248,337,12,updateFailed?Alert:Green);
                t.LineHeight=19;t.MaxHeight=39;t.IsHitTestVisible=true;t.ToolTip=status;
                if(!updateFailed&&status.Length<=26)Canvas.SetTop(t,258);
            }
            bool can=!Updating&&!choosingUpdate&&!checking;
            string button=Updating?(updateStep==UpdateStep.Downloading?"取消下载":"更新中…"):updateFailed?"重试更新":"立即更新";
            B(c,17,308,229,46,button,delegate{if(Updating)CancelDownload();else Download();},Ink,White,14,15)
                .IsEnabled=can||updateStep==UpdateStep.Downloading;
            B(c,255,308,126,46,"退出桌宠",QuitRequired,"#F6EADF","#824428",14,14).IsEnabled=!PreparingRestart;
            B(c,20,364,172,39,"从文件更新",PickUpdate,White,Green,12,13).IsEnabled=can;
            B(c,205,364,172,39,"重新检查",delegate{restorePanel=true;restoreMinimized=false;CheckNews(true);},White,Green,12,13).IsEnabled=can;
        }
    }
}
