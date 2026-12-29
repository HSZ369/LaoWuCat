#if TEST
using System;
using System.IO;
using System.Windows;

namespace LaoWuCat
{
    partial class Desk
    {
        internal void Gift851Proof()
        {
            cardWindow.UpdateLayout();
            Checks.Capture(cardFrame,"work/v851/proof/wallet",452,524);
        }
        internal void Gift851Spend()
        {
            // Only remaining credit is the new grant. Both single-player
            // games must be able to spend it down to zero and no lower.
            s.CardNet=-s.CardKeyIncome-s.CardGift842Value;
            Checks.Check(s.CardCoins==3000000,"only 851 funds available");
            int old=arcade;arcade=0;
            Checks.Check(ArcadeSettle(Guid.NewGuid().ToString("N"),1000000,0,"test",null),"reels spend new credit");
            arcade=1;
            Checks.Check(ArcadeSettle(Guid.NewGuid().ToString("N"),2000000,0,"test",null),"race spend new credit");
            Checks.Check(!ArcadeSettle(Guid.NewGuid().ToString("N"),100,0,"test",null)&&s.CardCoins==0,"no overdraft");
            arcade=old;
        }
    }
    partial class Checks
    {
        static void Gift851Window()
        {
            string dir=Path.GetFullPath("work/v851/proof/test-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            var old=UpdateClient.DataDirectory;
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            File.WriteAllText(Path.Combine(dir,"home-v8.json"),"{\"CardGift842\":true,\"CardGift842Processed\":true,\"CardGift842Seen\":false,\"CardAdjustment\":350,\"CardFees\":50,\"CardNet\":400}");
            var h=ArenaSeat(dir,true);var p=h.Panel;var s=h.S;
            try{
                long before=s.CardCoins;
                Check(h.Data.ApplyCardGift851(s)&&s.CardCoins==before+3000000,"upgrade on existing 842 grant");
                p.Hide();p.ShowCompensation();Check(!s.CardGift851Seen,"quiet during tray startup");
                s.Mini=true;p.Reveal();p.ShowCompensation();Check(!s.CardGift851Seen,"quiet in mini");
                s.Mini=false;p.Navigate(0);p.Reveal();p.ShowCompensation();Pump(60);
                Check(TextOn(p,"+3,000,000")&&TextOn(p,"8.5.1")&&s.CardGift842Seen&&new Profile(dir).Load().CardGift851Seen,"reward receipt shown and saved");
                p.DeskTestShot("v851/proof/gift");Click(p,"查看棋牌钱包");p.StaticTable();
                var w=p.TestCardWindow;
                Check(TextOn(w,"8.5.1 更新奖励")&&TextOn(w,"3,000,000")&&TextOn(w,"5,000,000")&&TextOn(w,"8.4.2 更新奖励")&&TextOn(w,"+350")&&TextOn(w,"+100"),"wallet contains both gifts, legacy adjustment and net");
                p.Gift851Proof();Click(w,"知道了");p.ShowCompensation();
                Check(!TextOn(p,"+3,000,000"),"receipt shown once");
                p.Gift851Spend();
                var profile=new Profile(dir);var reopened=profile.Load();
                Check(reopened.CardCoins==0&&reopened.CardGift851Seen&&!profile.ApplyCardGift851(reopened)&&reopened.Play.Reels==-1000000&&reopened.Play.Races==-2000000,"no balance resurrection");
                Console.WriteLine("PASS gift 851 home and tray, one receipt, both upgrades, adjustment, earnings, paid reels and race, reload at zero");
            }finally{h.Cleanup();UpdateClient.DataDirectory=old;}
        }
    }
}
#endif
