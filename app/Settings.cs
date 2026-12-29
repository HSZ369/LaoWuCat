using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Threading;

namespace LaoWuCat
{
    partial class Desk
    {
        const string SliderTemplate=@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Slider'>
        <Grid Background='Transparent'><Border Height='7' Background='#E4EDE6' CornerRadius='4' Margin='8,0'/>
        <Track x:Name='PART_Track'><Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge'><RepeatButton.Template>
        <ControlTemplate TargetType='RepeatButton'><Border Height='7' Background='#2F9D71' CornerRadius='4'/></ControlTemplate>
        </RepeatButton.Template></RepeatButton></Track.DecreaseRepeatButton>
        <Track.Thumb><Thumb Width='21' Height='21'><Thumb.Template><ControlTemplate TargetType='Thumb'>
        <Border Width='21' Height='21' CornerRadius='11' Background='#FFFFFF' BorderBrush='#247E5E' BorderThickness='4'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
        <Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Opacity='0'/></Track.IncreaseRepeatButton></Track></Grid></ControlTemplate>";
        void Setting(Canvas c,int y,string name,bool value,Action action,string note=null)
        {
            var tile=C(396,note==null?48:66);
            L(tile,name,15,note==null?14:10,14,Ink,true);
            if(note!=null)L(tile,note,15,35,11.5,Sub,false,303);
            double ty=tile.Height/2-12;
            Box(tile,335,ty,45,24,value?Green:"#C9D3CC",12);Box(tile,value?358:338,ty+3,18,18,White,9);
            Tile(c,0,y,tile,name+(value?" 已开启":" 已关闭"),delegate{action();host.Change();host.Save();Build(true);},White,13);
        }
        void Settings()
        {
            L(body,"桌宠设置",1,6,20,Ink,true);
            B(body,254,1,149,38,"版本与公告  ›",()=>Navigate(4,1),Mint,Ink,13,13);
            var list=Scroll(body,52,455,1195);
            Box(list,0,0,396,156,White,17);
            L(list,"桌宠大小",15,13,14,Ink,true);
            var caption=L(list,s.Size+" px",103,14,13,Green,true);
            B(list,292,9,86,31,"恢复默认",delegate{s.Size=180;host.Change();host.Save();Build(true);},Soft,Green,10,12);
            var sizeSlider=new Slider{Minimum=72,Maximum=480,SmallChange=1,LargeChange=20,IsMoveToPointEnabled=true,IsSnapToTickEnabled=true,TickFrequency=1,Value=s.Size,Width=363,Height=29,Template=(ControlTemplate)XamlReader.Parse(SliderTemplate)};
            sizeSlider.ValueChanged+=delegate{s.Size=(int)Math.Round(sizeSlider.Value);host.Change();caption.Text=s.Size+" px";};A(list,sizeSlider,16,45);
            int[] sizes={72,120,180,280,480};
            for(int i=0;i<5;i++){int k=sizes[i];B(list,16+74*i,81,67,32,k+"",delegate{s.Size=k;host.Change();host.Save();Build(true);},Faint,Ink,9,12);}
            L(list,"也可以把鼠标移到猫身上，按住 Ctrl 滚动滚轮",16,124,12,Sub);
            Setting(list,166,"显示桌宠",!s.Hidden,host.TogglePet);
            Setting(list,221,"开机自启动",Logon.Enabled,delegate{
#if TEST || SANDBOX
                Toast("测试版不会修改启动设置");
#else
                try{Logon.Toggle(!Logon.Enabled);}catch(Exception ex){Toast(ex.Message);}
#endif
            },"登录 Windows 后启动，控制小窗收进托盘");
            Setting(list,294,"显示今日计数牌",s.ShowCounter,()=>s.ShowCounter=!s.ShowCounter,"仅控制数字显示。隐藏桌宠或暂停动作时仍会计数");
            Setting(list,367,"原地待着",s.Stay,()=>s.Stay=!s.Stay,"保持位置，仍会随机站立、坐下或睡觉");
            Setting(list,440,"始终置顶",s.OnTop,()=>s.OnTop=!s.OnTop);
            Setting(list,495,"暂停猫咪动作",s.Paused,()=>s.Paused=!s.Paused);
            Setting(list,550,"静音",s.Muted,()=>s.Muted=!s.Muted);
            Setting(list,605,"获得礼物和抽奖券时提醒",s.UnlockAlert,()=>s.UnlockAlert=!s.UnlockAlert);
            Setting(list,660,"自动检查更新",s.AutoCheck,delegate{
                s.AutoCheck=!s.AutoCheck;
                if(!s.AutoCheck)popups.HideRelease();
                if(s.AutoCheck&&UpdateClient.IsConfigured)CheckNews(false);
            },UpdateClient.IsConfigured?"启动时检查，运行期间每 "+Host.CheckMinutes+" 分钟检查一次":"配置作者订阅后可自动接收新消息");
            Setting(list,733,"公告和版本通知",s.NewsAlert,delegate{s.NewsAlert=!s.NewsAlert;if(!s.NewsAlert)popups.HideRelease();},"常规通知可关闭，已核验的必需更新仍会提示");
            Setting(list,807,"局域网榜单提醒",s.RankPopups,ToggleRankReminders,"上线后每天 09:30、12:00、18:25 弹出敲键榜");
            Setting(list,880,"好友消息弹窗",s.ChatPopups,ToggleChatAlerts,"关闭后继续收消息，小窗顶部仍显示未读数");
            Setting(list,953,"弹窗显示消息内容",s.ChatPreview,ToggleChatPreview,"默认只显示好友昵称和未读数，点击回复查看内容");
            B(list,0,1032,193,45,"找回猫咪",delegate{host.Home();Toast("猫咪已回到屏幕右下方");},Mint,Ink);
            B(list,202,1032,194,45,"退出桌宠",host.Quit,"#FDE8E0",Alert);
            Paragraph(list,"隐藏小窗后，单击系统托盘图标或双击猫咪即可重新打开。存档保留在本机，卸载和覆盖更新都会保留。",6,1093,380,12);
            L(list,"不保存按键内容。局域网上线时会共享日、周和累计次数。",6,1136,12,Sub);
            L(list,"老吴的猫  v"+UpdateClient.CurrentVersion,4,1164,11,Sub,false,390,true);
        }

        UpdateInfo news;
        enum UpdateStep { Idle, Downloading, Cancelling, Verifying, Restarting }
        UpdateStep updateStep;
        bool Updating {get{return updateStep!=UpdateStep.Idle;}}
        bool PreparingRestart {get{return updateStep==UpdateStep.Verifying||updateStep==UpdateStep.Restarting;}}
        bool checking,localTransfer,choosingUpdate;
        string netMessage="";
        string updateMessage="";
        bool updateFailed;
        int downloadPercent;
        string downloadRoute="";
        string TransferText(){return (String.IsNullOrEmpty(downloadRoute)?"正在下载":downloadRoute)+"  "+downloadPercent+"%";}
        TextBlock progressLabel;
        Border progressBar;
        CancellationTokenSource transfer;
        readonly CancellationTokenSource stop=new CancellationTokenSource();
        internal void StopChecks(){stop.Cancel();}
        bool Unread {get{return news!=null&&((news.HasNotice&&s.LastNotice!=news.NoticeId)||(news.HasUpdate&&s.LastRelease!=news.ReleaseId));}}
        void MarkRead()
        {
            popups.HideRelease();
            if(news==null)return;
            if(!news.HasUpdate)s.NextUpdateReminderUtc=0;
            else if(s.AnnouncedRelease!=news.ReleaseId||s.NextUpdateReminderUtc<=DateTime.UtcNow.Ticks)
                s.NextUpdateReminderUtc=NextReminder(DateTime.UtcNow);
            if(!RequiredLocked)s.LastNotice=s.AnnouncedNotice=news.NoticeId;
            s.LastRelease=s.AnnouncedRelease=news.ReleaseId;host.Save();
        }
        bool SeeingNews {get{return RequiredLocked||page==4&&sub==1&&!s.Mini&&IsVisible&&WindowState!=WindowState.Minimized;}}
        void NewsPage()
        {
            IconButton(body,0,0,38,"back","返回设置",()=>Navigate(4),White);
            L(body,"版本与公告",50,5,20,Ink,true);Chip(body,311,9,92,"v"+UpdateClient.CurrentVersion,Soft,Green);
            var content=Scroll(body,52,456,456);
            progressLabel=null;progressBar=null;
            // Keep the action above long release notes and source settings.
            double y=news!=null&&news.HasUpdate?UpdateCard(content):0;
            bool linked=UpdateClient.IsConfigured;
            bool imported=linked&&UpdateClient.HasImportedSource;
            var list=A(content,C(396,linked?(imported?174:157):206),0,y);
            Box(list,0,0,396,list.Height,"#E0F3E8",17);
            L(list,linked?"已订阅作者更新":"更新订阅尚未启用",17,15,16,Ink,true);
            if(linked){
                string sourceUrl=UpdateClient.SourceUrl;
                var t=L(list,sourceUrl==Protocol.PublicFeed?"老吴的猫  ·  更新线路自动切换":sourceUrl,17,47,12,Green,false,360);
                t.IsHitTestVisible=true;t.ToolTip=sourceUrl;
                B(list,16,79,172,38,checking?"正在检查…":"检查更新",()=>CheckNews(true),Ink,White).IsEnabled=!checking&&!Updating;
                B(list,198,79,177,38,"更换订阅文件",ImportSource,White,Ink).IsEnabled=!checking&&!Updating;
                if(imported)B(list,14,128,168,33,"恢复默认订阅",delegate{
                    Ask("恢复默认订阅","这会移除手动导入的订阅。若安装包没有内置订阅，软件将停止联网检查。","恢复默认",delegate{
                        if(GamesBlocked||checking||Updating||choosingUpdate||host.Closed)return;
                        try{UpdateClient.RestoreDefaultSource();RefreshFeed();}catch(Exception ex){Toast(ex.Message);}
                    });
                },White,Green,11,12).IsEnabled=!checking&&!Updating;
                L(list,s.AutoCheck?"启动时及每 "+Host.CheckMinutes+" 分钟自动检查":"仅手动检查",imported?198:17,imported?136:128,12,Green);
            }else{
                Paragraph(list,"收到作者发送的 .lwsource 订阅文件后，可以在这里导入。启用前完全离线，打字、扭蛋和熔炉都可用。",17,52,356,13);
                B(list,16,145,363,43,"导入作者订阅文件",ImportSource).IsEnabled=!checking&&!Updating;
            }
            y+=list.Height+12;
            if(netMessage.Length>0){var t=Paragraph(content,netMessage,7,y,381,12,Sub);t.Measure(new Size(381,double.PositiveInfinity));y+=t.DesiredSize.Height+13;}
            if(news!=null&&news.HasNotice)y=NewsCard(content,y,news.NoticeTitle,news.NoticeBody);
            if(news==null||(!news.HasUpdate&&!news.HasNotice)){
                if(linked)
                    y=NewsCard(content,y,"版本提醒",s.AutoCheck?"有新版本时，在这里点击「立即更新」即可升级。桌宠会自动保存进度，保留已有收藏和打字记录。":"点击上方「检查更新」即可获取最新来信和版本。");
                else y=NewsCard(content,y,"离线升级","拿到作者发布的新版安装包后，双击运行即可原位升级。安装器会保留打字次数、皮肤、搭配和礼物图鉴。");
            }
            content.Height=Math.Max(456,y+8);
        }
        double UpdateCard(Canvas list)
        {
            var card=C(396,0);
            Box(card,16,15,34,34,Mint,11);
            I(card,"redo",23,22,20,Green);
            L(card,"新版本  v"+news.Version,60,20,16,Ink,true,235);
            Chip(card,298,22,82,Updating?"正在更新":updateFailed?"可重试":"可更新",updateFailed?Peach:Soft,updateFailed?Alert:Green);
            bool compact=news.AtlasSize>0;
            string small=((news.DeltaSize>0?news.DeltaSize:news.ChangeBytes)/1048576.0).ToString("0.0",System.Globalization.CultureInfo.InvariantCulture);
            string summary=compact?"优先下载约 "+small+" MB，必要时自动下载完整包。\n校验后自动保存进度，只重启桌宠。":
                "下载并校验更新后，会自动保存进度，只重启桌宠。\n原有存档、收藏和打字记录都会保留。";
            Paragraph(card,summary,17,58,362,12.5);
            double y=110;
            if(!Updating){
                string size=(news.SizeBytes/1048576.0).ToString("0.0",System.Globalization.CultureInfo.InvariantCulture);
                B(card,16,y,228,41,"立即更新 · "+(compact?"优先增量":size+" MB"),Download,Ink,White,12,14).IsEnabled=!checking&&!choosingUpdate;
                B(card,254,y,126,41,"从文件更新",PickUpdate,Soft,Green,12,13).IsEnabled=!checking&&!choosingUpdate;
            }else{
                bool canCancel=updateStep==UpdateStep.Downloading;
                string status=canCancel?TransferText():
                    updateStep==UpdateStep.Cancelling?"正在取消…":
                    updateStep==UpdateStep.Verifying?"正在校验更新…":"校验通过，正在保存进度并重启桌宠…";
                progressLabel=L(card,status,17,y,13,Green,true,canCancel?245:360);
                progressBar=Bar(card,17,y+29,canCancel?246:362,7,downloadPercent/100.0,Green,Faint);
                if(canCancel)B(card,279,y,101,40,localTransfer?"取消导入":"取消下载",CancelDownload,Soft,Green,11,12);
            }
            y+=42;
            if(!Updating&&!updateFailed){
                L(card,"已有作者发布的同版本安装包？可直接选文件升级。",17,y+9,12,Sub,false,364);
                y+=28;
            }
            if(updateMessage.Length>0){
                var message=Paragraph(card,updateMessage,17,y+9,362,12,updateFailed?Alert:Sub);
                message.Measure(new Size(362,double.PositiveInfinity));
                y+=message.DesiredSize.Height+9;
            }
            if(!String.IsNullOrWhiteSpace(news.Notes)){
                Box(card,17,y+14,362,1,Faint,0);
                L(card,"更新内容",17,y+25,13,Ink,true);
                var notes=Paragraph(card,news.Notes,17,y+48,362,12.5);
                notes.Measure(new Size(362,double.PositiveInfinity));
                y+=notes.DesiredSize.Height+48;
            }
            card.Height=y+16;
            Box(list,0,0,396,card.Height,White,17,Faint);
            A(list,card,0,0);
            return card.Height+12;
        }
        double NewsCard(Canvas list,double y,string title,string text)
        {
            var card=C(396,0);
            var header=Paragraph(card,title,17,15,361,16,Ink);header.FontWeight=FontWeights.Bold;header.Measure(new Size(361,500));
            var note=Paragraph(card,text,17,23+header.DesiredSize.Height,361,13);
            note.Measure(new Size(361,double.PositiveInfinity));
            double after=header.DesiredSize.Height+note.DesiredSize.Height+36;
            card.Height=after+6;Box(list,0,y,396,card.Height,White,16);A(list,card,0,y);
            return y+card.Height+12;
        }
        void ImportSource()
        {
            if(GamesBlocked||checking||Updating||choosingUpdate||host.Closed)return;
            string selected=null;
            choosingUpdate=true;
            try{
                var pick=new Microsoft.Win32.OpenFileDialog{Title="选择作者签名的订阅文件",Filter="老吴的猫作者订阅|*.lwsource",CheckFileExists=true};
                if(pick.ShowDialog(this)==true)selected=pick.FileName;
            }catch(Exception){Toast("无法打开订阅文件，请重试。");}
            finally{choosingUpdate=false;SyncRequired();}
            if(selected==null||GamesBlocked||host.Closed)return;
            try{UpdateClient.ImportSource(selected);RefreshFeed();}catch(Exception ex){netMessage=ex.Message;Build();}
        }
        void RefreshFeed(){
            popups.HideRelease();checkedSubscription=false;
            news=UpdateClient.ReadCached();updateMessage="";updateFailed=false;netMessage="";
            if(!SyncRequired())Build();
            // Subscription changes use the normal two-route refresh. Only
            // an explicit check requests an extra copy from the repository.
            if(UpdateClient.IsConfigured)CheckNews(false);
        }
        public async void CheckNews(bool manual)
        {
            if(checking||Updating||choosingUpdate||!UpdateClient.IsConfigured||stop.IsCancellationRequested||(!manual&&popups.HasRelease))return;
            checking=true;netMessage="正在检查…";if(SeeingNews)Build(true);
            try{
                var next=await UpdateClient.CheckAsync(stop.Token,manual);
                if(stop.IsCancellationRequested)return;
                if(news==null||news.ReleaseId!=next.ReleaseId||news.IsRequired!=next.IsRequired){popups.HideRelease();updateMessage="";updateFailed=false;}
                news=next;checkedSubscription=true;
                string status=news.HasUpdate?"有新版本可用":"当前已是最新版本";
                if(manual&&!news.HasUpdate&&news.FeedUrl==Protocol.PublicFeed){
                    status=news.Version.Length==0?"暂未发现新版本":
                        news.Version==UpdateClient.CurrentVersion?"已核验 v"+news.Version+"，暂未发现更高版本。":
                        "更新源返回的 v"+news.Version+" 早于当前版本，请稍后再查。";
                }
                netMessage=DateTime.Now.ToString("HH:mm")+"  "+status;
                if(SeeingNews)MarkRead();
                else if(!news.HasUpdate&&s.NewsAlert&&news.HasNotice&&s.AnnouncedNotice!=news.NoticeId){
                    host.Alert(news.NoticeTitle,news.NoticeBody);
                    if(!s.Hidden)host.Pet.Say("收到新消息，打开小窗看看吧");
                    s.AnnouncedNotice=news.NoticeId;host.Save();
                }
            }catch(OperationCanceledException){netMessage="检查超时，稍后可以重试。";}
            catch(Exception ex){netMessage="检查未完成。"+UpdateClient.DescribeFailure(ex);
                if(news==null||!news.HasUpdate)netMessage+=" 若一直无法联网，也可以使用作者提供的新版安装包覆盖升级，保留本机存档。";}
            finally{
                checking=false;
                if(!host.Closed){
                    RemindUpdate(DateTime.UtcNow);
                    if(SeeingNews)Build(true);else if(Unread&&IsVisible)FromPet();
                }
            }
        }
        void CancelDownload()
        {
            if(updateStep!=UpdateStep.Downloading||transfer==null)return;
            updateStep=UpdateStep.Cancelling;
            transfer.Cancel();
            if(!host.Closed&&SeeingNews)Build(true);
        }
        bool MayUpdate()
        {
            if(news==null||!news.HasUpdate||Updating||checking||choosingUpdate||host.Closed||stop.IsCancellationRequested)return false;
            return GameAllowsUpdate();
        }
        bool GameAllowsUpdate()
        {
            string reason=ArcadeBusy?"请等当前游戏结束后再更新。":CardSeated?"牌桌仍在使用，请先离开牌桌再更新。":
                HasInvitation?"请先处理对战邀请，再更新桌宠。":
                ArenaLive?"房间仍在使用，请先到「对战」离开房间再更新。":null;
            if(reason==null)return true;
            if(Updating)updateMessage=reason;
            Toast(reason);
            return false;
        }
        void PickUpdate()
        {
            if(!MayUpdate())return;
            string selected=null;
            choosingUpdate=true;
            try{
                var pick=new Microsoft.Win32.OpenFileDialog{
                    Title="选择作者发布的 v"+news.Version+" 更新文件",
                    Filter=news.DeltaSize>0?"完整安装包或增量文件|*.exe;*.lwdelta":"完整安装包|*.exe",
                    CheckFileExists=true,Multiselect=false,DereferenceLinks=false,RestoreDirectory=true
                };
                if(pick.ShowDialog(this)==true)selected=pick.FileName;
            }catch(Exception){Toast("无法打开文件选择窗口，请重试。");}
            finally{choosingUpdate=false;}
            if(selected!=null)RunUpdate(selected);
        }
        void Download(){RunUpdate(null);}
        async void RunUpdate(string selected)
        {
            if(!MayUpdate())return;
            popups.HideRelease();
            localTransfer=selected!=null;
            bool retry=updateFailed&&!localTransfer;
            // Cancel just this transfer. Cancelling must leave future checks and
            // retries available, whereas exiting the app must stop both.
            using(var request=CancellationTokenSource.CreateLinkedTokenSource(stop.Token)){
                transfer=request;
                updateStep=UpdateStep.Downloading;
                downloadPercent=0;downloadRoute=localTransfer?"正在导入本机文件":retry?"正在确认最新版本":"";updateMessage="";updateFailed=false;
                try{
                    if(SeeingNews)Build();
                    var progress=new Progress<int>(p=>{
                        if(transfer!=request||updateStep!=UpdateStep.Downloading||request.IsCancellationRequested)return;
                        downloadPercent=Math.Max(0,Math.Min(100,p));
                        if(SeeingNews&&progressLabel!=null&&progressBar!=null){
                            progressLabel.Text=TransferText();
                            progressBar.Width=246*downloadPercent/100.0;
                        }
                    });
                    var route=new Progress<string>(label=>{
                        if(transfer!=request||updateStep!=UpdateStep.Downloading||request.IsCancellationRequested)return;
                        downloadRoute=label;downloadPercent=0;
                        if(SeeingNews&&progressLabel!=null&&progressBar!=null){
                            progressLabel.Text=label+"…";progressBar.Width=0;
                        }
                    });
                    if(retry){
                        var latest=await UpdateClient.RefreshRetryAsync(news,request.Token);
                        request.Token.ThrowIfCancellationRequested();
                        if(host.Closed)return;
                        bool newer=latest.ReleaseId!=news.ReleaseId||latest.IsRequired!=news.IsRequired;
                        news=latest;
                        if(RequiredLocked!=RequiredPending)return;
                        if(newer){
                            updateMessage="发现更新的版本，请确认后点击「立即更新」。";
                            netMessage="已刷新到 v"+news.Version+"。";
                            if(SeeingNews)MarkRead();else host.Alert("老吴的猫 · 版本已刷新",netMessage);
                            return;
                        }
                        downloadRoute="";
                    }
                    string downloaded=localTransfer?await UpdateClient.ImportUpdateAsync(news,selected,progress,request.Token):
                        await UpdateClient.DownloadWithStatusAsync(news,progress,request.Token,route);
                    request.Token.ThrowIfCancellationRequested();
                    if(host.Closed||stop.IsCancellationRequested||!GameAllowsUpdate())return;
                    // PrepareAsync already starts the worker. Close discovery before
                    // it can inherit the socket, leaving the user's opt-in intact.
                    updateStep=UpdateStep.Verifying;downloadPercent=100;
                    if(presence!=null)DisconnectLobby();
                    if(SeeingNews)Build(true);
                    using(var handoff=await LaoWuCat.InAppUpdate.PrepareAsync(news,downloaded,request.Token)){
                        Dispatcher.VerifyAccess();
                        if(host.Closed||stop.IsCancellationRequested)return;
                        updateStep=UpdateStep.Restarting;
                        if(SeeingNews){
                            Build(true);
                            // Paint the status before leaving the app, without
                            // making progress conditional on panel visibility.
                            await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.Background);
                        }
                        if(host.Closed||stop.IsCancellationRequested||request.IsCancellationRequested||!GameAllowsUpdate())return;
                        if(!host.SaveForUpdate())throw new IOException("未能保存进度，已暂停更新。");
                        handoff.Commit();
                        host.Quit();
                    }
                }catch(Exception ex){
                    if(host.Closed||stop.IsCancellationRequested)return;
                    if(request.IsCancellationRequested){
                        updateMessage=localTransfer?"已取消导入，仍在使用当前版本。":"已取消下载，仍在使用当前版本。";
                    }else{
                        updateFailed=true;
                        string reason=ex is OperationCanceledException?"连接超时，请重试。":UpdateClient.DescribeFailure(ex);
                        updateMessage="更新未完成。"+reason+(localTransfer?" 请重新选择文件或在线更新。":
                            updateStep==UpdateStep.Downloading?" 重试时会刷新版本。也可选「从文件更新」导入同版本安装包。":"");
                        if(!SeeingNews){
                            if(IsVisible)Toast("更新未完成，可到「版本与公告」重试。");
                            else host.Alert("老吴的猫 · 更新未完成","点击打开「版本与公告」即可重试。");
                        }
                    }
                }finally{
                    bool resumeLobby=PreparingRestart;
                    transfer=null;localTransfer=false;updateStep=UpdateStep.Idle;
                    progressLabel=null;progressBar=null;
                    if(!host.Closed&&!stop.IsCancellationRequested){
                        // Recheck the current preference in case the user signed
                        // out while the worker was preparing the update.
                        SyncRequired();
                        if(resumeLobby&&!RequiredLocked)ConnectLobby();
                        if(SeeingNews)Build(true);
                    }
                }
            }
        }
    }
}
