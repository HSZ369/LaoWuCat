using System;
using System.IO;
using System.Linq;

namespace LaoWuCat
{
    partial class Checks
    {
        static void CardEconomyTests()
        {
            int start=Assertions,hands=0;
            var root=Path.GetFullPath("work/economy-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            var profile=new Profile(root);
            File.WriteAllText(Path.Combine(root,"home-v8.json"),"{\"Total\":850500,\"Today\":33,\"Draws\":31,\"BonusTickets\":19}");
            var s=profile.Load();long tickets=s.Tickets;
            Check(s.CardCoins==850500&&s.CardNet==0&&s.CardFees==0,"existing total credited once");
            Check(profile.Save(s)&&profile.Load().CardCoins==850500,"reload no duplicate income");
            string draw=Guid.NewGuid().ToString("N");
            Check(s.RecordCards(draw,0,5000,2500)&&s.CardCoins==848000&&s.CardFees==2500&&s.CardWins==0,"tie still pays half stake");
            Check(profile.Save(s),"save tie");s=profile.Load();
            Check(!s.RecordCards(draw,0,5000,2500)&&s.CardFees==2500&&s.Tickets==tickets,"durable receipt and ticket independence");
            Check(s.RecordCards(Guid.NewGuid().ToString("N"),600000,200000,2500)&&s.CardNet==595000&&s.CardFees==5000&&s.CardWins==1,"winner credits and fees");
            Check(s.RecordCards(Guid.NewGuid().ToString("N"),-200000,200000,2500)&&s.CardNet==392500&&s.CardFees==7500,"loser pays same fee");
            Check(profile.Save(s)&&profile.Load().CardCoins==1243000&&profile.Load().CardFees==7500,"reopen consistent balance");
            var tiny=new PetState{Total=14};
            Check(!tiny.RecordCards(Guid.NewGuid().ToString("N"),-10,10,5),"reserve fee in addition to the bet");
            tiny.Total=15;
            Check(tiny.RecordCards(Guid.NewGuid().ToString("N"),-10,10,5)&&tiny.CardCoins==0,"exact minimum");
            foreach(int k in Enumerable.Range(0,4))foreach(int count in Enumerable.Range(CardRules.Min(k),CardRules.Max(k)-CardRules.Min(k)+1))
            foreach(int u in CardRules.Units){
                int min=CardRules.Need(k,u,count),fee=u/2,cap=CardRules.Limit(k,u,count);
                Check(CardRules.Fee(u)==fee&&CardRules.Bring(k,u,count,min)>0&&
                    (u==0||CardRules.Bring(k,u,count,min-1)==0)&&CardRules.Bring(k,u,count,cap+fee)==cap,"ready threshold");
                Check(CardRules.Recommend(k,count,0)==0&&CardRules.Recommend(k,count,9999999)==5000,"safe defaults");
                int saved=0;var state=new PetState{Total=min};
                using(var t=new CardRoom(state,()=>saved++,true,k,u,count)){
                    Check(t.Begin()&&t.Stake>0,"can play a single minimum buy-in");
                    long funds=state.CardCoins;
                    int guard=250;
                    while(t.Playing&&--guard>0)t.TestTimeout();
                    Check(guard>0&&t.View.Over,"progress on timeout");
                    long earnings=u==0?0:t.View.Seats[0].Delta-fee;
                    Check(state.CardCoins==funds+earnings&&state.CardFees==fee&&state.CardCoins>=0,"fees and bounds "+u+" / "+k);
                    int paid=u==0?0:1;
                    Check(saved==paid&&state.CardRounds==paid&&state.Total==min,"one settlement, no phantom typing");
                    t.TestTimeout();t.TestStep();t.Lobby();
                    Check(saved==paid&&state.CardCoins==funds+earnings,"no double debit on lobby");
                }
                var abort=new PetState{Total=500000};
                using(var t=new CardRoom(abort,()=>{throw new Exception("incomplete game wrote a result");},true,k,u,count)){
                    Check(t.Begin(),"open high stakes");if(k!=2||count>2)t.TestStep();
                }
                Check(abort.CardNet==0&&abort.CardFees==0&&abort.CardRounds==0,"no fee for abandoned table");
                hands++;
            }
            Console.WriteLine("PASS "+hands+" risk boundaries and timeout games, paid wins / draws / losses / cancellation, "+(Assertions-start)+" assertions");
        }
    }
}
