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
            Check(CardRules.Units.SequenceEqual(new[]{0,10,50,100,500,1000,2000,5000,10000,20000,50000,100000})&&
                CardRules.MaxStake==4000000,"all original and manual-only stakes");
            foreach(int bad in new[]{-1,1,9999,10001,30000,99999,100001,Int32.MaxValue})
                Check(!CardRules.Valid(2,bad)&&!CardRules.Fits(2,bad,4,4000000),"reject unlisted stake "+bad);
            var full=new PetState{Total=4050000};
            string round=Guid.NewGuid().ToString("N");
            Check(!full.RecordCards(round,12000001,4000000,50000)&&!full.RecordCards(round,0,4000001,0)&&
                !full.RecordCards(round,0,4000000,50001)&&!full.RecordCards(round,-4000001,4000000,50000)&&
                full.CardCoins==4050000&&full.CardRounds==0,"reject excess profit, risk, fee and loss");
            Check(full.RecordCards(round,12000000,4000000,50000)&&full.CardCoins==16000000&&
                full.CardRounds==1&&full.CardFees==50000,"collect maximum four-way pot");
            var loss=new PetState{Total=4050000};
            Check(loss.RecordCards(round,-4000000,4000000,50000)&&loss.CardCoins==0,"maximum loss plus fee");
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
                long upside=(k==2?count-1:1)*(long)cap-fee;
                Check(CardRules.Budget(k,u,count,min,upside)>0&&
                    (u==0||CardRules.Budget(k,u,count,min,upside-1)==0),"bound maximum win before dealing");
                Check(CardRules.Fee(u)==fee&&CardRules.Bring(k,u,count,min)>0&&
                    (u==0||CardRules.Bring(k,u,count,min-1)==0)&&CardRules.Bring(k,u,count,cap+fee)==cap,"ready threshold");
                Check(CardRules.Fits(k,u,count,cap)&&!CardRules.Fits(k,u,count,cap+1)&&
                    !CardRules.Fits(k,u,count,long.MaxValue),"bound remote budget before adding fee");
                Check(CardRules.Recommend(k,count,0)==0&&CardRules.Recommend(k,count,long.MaxValue)==5000,"safe defaults");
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
                var abort=new PetState{Total=cap+fee};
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
