using System;
using System.IO;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    partial class Checks
    {
        internal static void CardGiftTests()
        {
            string root=Path.GetFullPath("work/card-gift842-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            try{
                string file=Path.Combine(root,"home-v8.json");
                var p=new Profile(root);
                var s=p.Load();
                Check(s.CardGift842Processed&&!s.CardGift842&&!p.ApplyCardGift842(s),"fresh profile skips gift");
                Check(p.Save(s),"fresh early save");
                s=p.Load();
                Check(!p.ApplyCardGift842(s)&&s.CardCoins==0&&s.CardGift842Processed,"fresh restart stays ineligible");
                Check(p.Save(new PetState{Total=7}),"new state saved before startup");
                s=p.Load();
                Check(!p.ApplyCardGift842(s)&&s.CardCoins==7,"early unrelated save does not qualify");
                File.WriteAllText(file,"{");
                File.WriteAllText(file+".bak","null");
                File.WriteAllText(Path.Combine(root,"friend.txt"),"25\n0");
                s=p.Load();
                Check(s.Love==25&&s.CardGift842Processed&&!p.ApplyCardGift842(s),"no qualifying JSON in either copy");

                string id=Guid.NewGuid().ToString("N");
                string old="{\"Total\":27140,\"Day\":\""+PetState.Key(DateTime.Today)+"\",\"Today\":40,"+
                    "\"Pity\":6,\"Draws\":21,\"CardNet\":210,\"CardFees\":110,\"CardAdjustment\":300,"+
                    "\"CardRounds\":5,\"CardWins\":2,\"LastCardRound\":\""+id+"\",\"DuelWins\":9}";
                File.WriteAllText(file,old);
                s=p.Load();
                long tickets=s.Tickets;
                Check(!s.CardGift842Processed&&!s.CardGift842&&s.CardCoins==27350,"inspection alone never mints");
                Check(!new Profile(root).ApplyCardGift842(s)&&p.Save(s),"only loading profile may award");
                s=p.Load();
                Check(p.ApplyCardGift842(s)&&s.CardGift842&&s.CardGift842Processed&&!s.CardGift842Seen&&
                    s.CardCoins==5027350,"one upgrade grant even after an early save");
                Check(s.Total==27140&&s.Today==40&&s.Tickets==tickets&&s.Pity==6&&s.DuelWins==9&&
                    s.CardRounds==5&&s.CardWins==2&&s.CardFees==110&&s.CardNet==210&&
                    s.CardAdjustment==300&&s.CardNet+s.CardFees-s.CardAdjustment==20&&s.LastCardRound==id,
                    "typing, lottery, adjustments, fees and play history untouched");
                Check(!p.ApplyCardGift842(s)&&s.CardCoins==5027350,"repeated apply ignored");
                p=new Profile(root);
                s=p.Load();
                Check(!p.ApplyCardGift842(s)&&s.CardCoins==5027350&&!s.CardGift842Seen,"unread gift cannot reissue");
                s.CardGift842Seen=true;
                Check(s.RecordCards(Guid.NewGuid().ToString("N"),-3000000,3000000,50000)&&s.CardCoins==1977350,"spend one large hand");
                long risk=s.CardCoins-5;
                string lost=Guid.NewGuid().ToString("N");
                Check(s.RecordCards(lost,-risk,risk,5)&&s.CardCoins==0&&p.Save(s),"spend entire grant including fee");
                s=p.Load();
                Check(s.CardGift842Seen&&!p.ApplyCardGift842(s)&&s.CardCoins==0&&s.CardNet==-5027140&&
                    !s.RecordCards(lost,-risk,risk,5),"restart preserves spent amount and last round");
                s.Press(DateTime.Now);
                Check(s.CardCoins==20&&s.Total==27141&&s.CardTypingBonus==19&&p.Save(s),"first new key adds twenty coins");
                Check(p.Load().CardCoins==20,"new credit survives a restart");
                var clean=new PetState();long initialTickets=clean.Tickets;
                for(int j=0;j<100;j++)clean.Press(DateTime.Today);
                Check(clean.Total==100&&clean.Tickets==initialTickets+1&&clean.CardCoins==2000&&clean.CardKeyIncome==2000,"100 keys, one draw, two thousand coins");
                File.WriteAllText(file,"{");
                s=p.Load();
                Check(s.CardCoins==0&&s.CardGift842Seen&&!p.ApplyCardGift842(s),"backup retains spent grant");

                File.WriteAllText(file+".bak","{\"Total\":0}");
                s=p.Load();
                Check(!s.CardGift842Processed&&p.ApplyCardGift842(s)&&s.CardCoins==5000000,"legacy backup alone qualifies");
                File.WriteAllText(file,"{");
                s=p.Load();
                Check(!p.ApplyCardGift842(s)&&s.CardCoins==5000000,"new receipt mirrored into backup");
                s.CardNet=Int64.MinValue;
                s.Validate();
                Check(s.CardNet==-5000000&&s.CardCoins==0,"invalid debt clamped at funded floor");

                File.WriteAllText(file,old);
                s=p.Load();
                string before=new JavaScriptSerializer().Serialize(s);
                Directory.CreateDirectory(file+".new");
                Check(!p.ApplyCardGift842(s)&&p.Failed&&before==new JavaScriptSerializer().Serialize(s)&&
                    File.ReadAllText(file)==old,"blocked commit leaves state, receipt and previous file intact");
                Directory.Delete(file+".new");
                Check(p.ApplyCardGift842(s)&&!p.Failed&&s.CardCoins==5027350,"retry commits exactly once");
                s=p.Load();
                Check(!p.ApplyCardGift842(s)&&s.CardCoins==5027350,"retry durable across restart");
                Console.WriteLine("PASS 8.4.2 one-time card gift, clean install, backup, retry, spend and accounting");
            }
            finally { Directory.Delete(root,true); }
        }
    }
}
