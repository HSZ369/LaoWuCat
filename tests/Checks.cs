using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace LaoWuCat
{
    static partial class Checks
    {
        internal static void Capture(UIElement e,string file,int w,int h)
        {
            e.Measure(new Size(w,h));e.Arrange(new Rect(0,0,w,h));e.UpdateLayout();
            var b=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);b.Render(e);
            var p=new PngBitmapEncoder();p.Frames.Add(BitmapFrame.Create(b));
            using(var s=File.Create(file+".png"))p.Save(s);
        }
        static void ReviewSprites()
        {
            var all=new System.Windows.Controls.Primitives.UniformGrid{Columns=10,Rows=Catalog.Cats.Length,Background=Art.B("#E3F2E7")};
            int j=0;
            foreach(Item cat in Catalog.Cats){
                foreach(int f in new[]{5,4,6,8,16,26,27,17,22,104}){
                    var v=new CatVisual();v.Pose(cat.Id,f,false,"h"+(j%46),"n"+(j%40),"");
                    if(f==6)v.SetProp("p"+(j%60));
                    all.Children.Add(v);
                }
                j++;
            }
            Capture(all,"work/cats",1100,110*Catalog.Cats.Length);
            var sets=new System.Windows.Controls.Primitives.UniformGrid{Columns=6,Rows=(Catalog.Sets.Length+5)/6,Background=Art.B(Art.Paper)};
            for(int i=0;i<Catalog.Sets.Length;i++){
                var look=new Outfit{Skin=Catalog.Cats[i%Catalog.Cats.Length].Id};
                foreach(var part in Catalog.Sets[i])look.Set(part.Group,part.Id);
                var cat=new CatVisual{Still=true};cat.Dress(look);sets.Children.Add(cat);
            }
            Capture(sets,"work/themes804",1080,180*sets.Rows);
            ReviewMotions();
            int rows=(Catalog.Pool.Length-Catalog.DrawCats.Length+11)/12;
            var acc=new System.Windows.Controls.Primitives.UniformGrid{Columns=12,Rows=rows,Background=Art.B(Art.Paper)};
            foreach(var item in Catalog.Pool.Where(i=>i.Group!=0)){
                var art=new Artwork(68,68,100,100,d=>Art.Decoration(d,item));acc.Children.Add(art);
            }
            Capture(acc,"work/accessories",960,rows*80);
            Console.WriteLine("OK rendered "+all.Children.Count+" poses, "+acc.Children.Count+" decorations");
        }
        static void ReviewMotions()
        {
            int frames=0;
            foreach(var item in Catalog.Pool.Where(it=>it.IsNew&&it.Group==3)){
                var seen=new System.Collections.Generic.HashSet<int>();
                for(int f=0;f<24;f++){
                    var v=new DrawingVisual();
                    using(var dc=v.RenderOpen()){
                        dc.PushTransform(new ScaleTransform(1.8,1.8));
                        Art.EffectDrop804.Animate(dc,item,Math.PI*f/12);dc.Pop();
                    }
                    var b=new RenderTargetBitmap(180,180,96,96,PixelFormats.Pbgra32);b.Render(v);
                    var pixels=new byte[180*180*4];b.CopyPixels(pixels,720,0);
                    int ink=0,hash=17;
                    for(int x=0;x<180;x++)for(int y=0;y<180;y++){
                        var a=pixels[(y*180+x)*4+3];hash=unchecked(hash*31+a);
                        if(a<=12)continue;
                        ink++;
                        if(x==0||x==179||y==0||y==179||(x>=77&&x<=103&&y>=32&&y<68))
                            throw new Exception(item.Id+" clipped or covering eyes at "+x+","+y);
                    }
                    if(ink<15)throw new Exception(item.Id+" invisible");
                    seen.Add(hash);frames++;
                }
                if(seen.Count<20)throw new Exception(item.Id+" has too little motion");
            }
            Console.WriteLine("PASS "+frames+" animated samples, visible, clear of eye centre and edges");
        }
        [STAThread]static void Main(string[] args)
        {
            try{new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};if(args.Contains("demo"))Demo(args.Contains("live-notice"));if(args.Contains("flow"))Walkthrough();if(args.Contains("art"))ReviewSprites();if(args.Contains("native"))NativeInput();if(args.Contains("logic"))Functional();if(args.Contains("ui")||args.Length==0)Panels();
                if(args.Contains("collection"))Desk.Collection804();
                if(args.Contains("collection806"))Desk.Collection806();
                if(args.Contains("collection833"))Desk.Collection833();
                if(args.Contains("fit"))ReviewFit(false);
                if(args.Contains("grid"))ReviewFit(true);
                if(args.Contains("skins"))VerifySkins();
                if(args.Contains("table-chat"))CardRoomChatTests.Run();
                if(args.Contains("table-chat-ui"))TableChatWindows();
                if(args.Contains("mj-scenes"))MahjongVisual();
                if(args.Contains("mj-ui"))MahjongWindows();
                if(args.Contains("mj-peer"))MahjongNetworkTests.Run(args);
                if(args.Contains("mj-journal"))MahjongJournalTests.Run();
                if(args.Contains("mj-game"))MahjongGameTests.Run();
                if(args.Contains("mj-solver"))MahjongSolverTests.Run();
                if(args.Contains("v850-reels")){ReelChecks.Run();ReelChecks.OnDesk();}
                if(args.Contains("v850-derby")){DerbyChecks.Run();DerbyChecks.OnDesk();}
                if(args.Contains("v850-garden"))GardenChecks.Run();
                if(args.Contains("v850-ui"))OrchardUITests();
                if(args.Contains("v850-six")){TexasSixChecks.Run();ShowdownChecks.Run();TexasWindowTests();}
                if(args.Contains("v850-manual"))FeedFreshnessTests.Run();
                if(args.Contains("card-ui"))CardUiTests();
                if(args.Contains("card-gift"))CardGiftTests();
                if(args.Contains("gift851-ui"))Gift851Window();
                if(args.Contains("gift851"))Gift851.Run();
                if(args.Contains("required-games"))RequiredGameTests();
                if(args.Contains("required"))RequiredUpdateTests();
                if(args.Contains("card-process"))CardPeerProcess(args);
                if(args.Contains("card-invite"))CardInviteTests();
                if(args.Contains("card-house"))CardHouseTests();
                if(args.Contains("card-economy"))CardEconomyTests();
                if(args.Contains("card-landlord"))CardLandlordTests();
                if(args.Contains("table-ai"))TableStrategy();
                if(args.Contains("laizi"))WildTests();
                if(args.Contains("laizi-net"))WildRooms();
                if(args.Contains("laizi-ui"))WildWindows();
                if(args.Contains("laizi-invite"))WildInvites();
                if(args.Contains("card-texas"))CardTexasTests();
                if(args.Contains("card-net"))CardNetworkTests();
                if(args.Contains("card-rooms"))CardRoomTests();
                if(args.Contains("card-reminder"))CardReminderTests();
                if(args.Contains("battle"))BattleRuleTests();
                if(args.Contains("auto"))AutoFightTests();
                if(args.Contains("transport"))LanTransportTests();
                if(args.Contains("duel"))DuelTests();
                if(args.Contains("arena"))ArenaFlow();
                if(args.Contains("leaderboard"))LeaderboardTests();
                if(args.Contains("popups"))PopupTests();
                if(args.Contains("presence"))PresenceTests();
                if(args.Contains("rps"))RpsMatchTests();
                if(args.Contains("rps-flow"))RpsUiTests();
                if(args.Contains("social"))SocialFlow();
                if(args.Contains("chat-transport"))ChatTransportTests();
                if(args.Contains("chat-popup"))ChatPopupTests();
                if(args.Contains("chat-flow"))ChatFlowTests();
                if(args.Contains("chat-seat"))ChatSeat(args);
                if(args.Contains("chat-details"))ChatDetails();
                if(args.Contains("release-ui"))ReleaseWindowTests();
                if(args.Contains("release-card"))CaptureRelease(args[1]);
                if(args.Contains("social-seat"))LiveSeat(args);
                if(args.Contains("ports832"))PresencePortTests();
                if(args.Contains("gifts832")){CompensationTests();RewardPanel832();}
                if(args.Contains("motion"))MotionTests();
                if(args.Contains("frames")||args.Contains("film"))FightFrames(args.Contains("film"));
                if(args.Contains("offline"))OfflineChecks(args[Array.IndexOf(args,"offline")+1]);
            }
            catch(Exception e){Console.Error.WriteLine(e);Environment.ExitCode=1;}
        }
    }
}
