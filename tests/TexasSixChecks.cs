#if TEST
using System;
using System.Linq;

namespace LaoWuCat
{
    // Uses the actual host and client-side table verifier with memory-only wallets.
    internal static class TexasSixChecks
    {
        static int checks;
        static void Expect(bool ok,string label)
        {
            if(!ok)throw new Exception("Texas six: "+label);
            checks++;
        }
        static void Invalid(Action action)
        {
            try{action();}
            catch(ArgumentException){checks++;return;}
            throw new Exception("Texas six: invalid input accepted");
        }
        static void Limits()
        {
            Expect(CardRules.Max(0)==3&&CardRules.Max(1)==4&&CardRules.Max(2)==6&&CardRules.Max(3)==4,"only Texas expands");
            foreach(int count in new[]{1,7}){
                int n=count;
                Invalid(()=>CardRules.OpeningSeat(n));
                Invalid(()=>CardRules.Create(2,10,Enumerable.Repeat(400L,n).ToArray(),0));
                Invalid(()=>new CardTexas(10,Enumerable.Repeat(400L,n).ToArray(),0,755));
            }
            Invalid(()=>new CardBlackjack(10,Enumerable.Repeat(400L,5).ToArray(),0,755));
            Invalid(()=>new CardBull(10,Enumerable.Repeat(400L,5).ToArray(),0,755));
            Invalid(()=>CardTexas.Equity(new[]{1,1},new int[0],5,new Random(5),10));
            Invalid(()=>CardTexas.Equity(new[]{1,2},new int[0],6,new Random(5),10));
            double split=CardTexas.Equity(new[]{0,1},new[]{32,36,40,44,48},5,new Random(5),100);
            Expect(Math.Abs(split-1.0/6)<1e-10,"royal on board gives one sixth");
            var pots=CardTexas.Divide(new long[]{40,50,60,70,80,80},new bool[6],new[]{6,5,4,3,2,1},2);
            var expected=new long[]{240,50,40,30,20};
            Expect(pots.Count==5,"main and four side pots");
            for(int i=0;i<pots.Count;i++)Expect(pots[i][i]==expected[i]&&pots[i].Sum()==expected[i],"layer "+i);
            var dead=CardTexas.Divide(new long[]{41,44,60,70,80,80},new[]{false,true,false,false,false,false},
                new[]{100,999,80,70,80,80},2);
            Expect(dead.Count==4&&dead.Sum(p=>p.Sum())==375&&dead.All(p=>p[1]==0)&&dead[1][2]==26&&
                dead[1][4]==27&&dead[1][5]==26,"dead chips and left-of-dealer remainder");
        }
        static void MaxPot(int n)
        {
            const int unit=100000,fee=50000;
            long cap=4000000,net=cap*(n-1);
            var risk=Enumerable.Repeat(cap,n).ToArray();
            Expect(CardRules.Budget(2,unit,n,cap+fee,net-fee)==cap&&
                CardRules.Budget(2,unit,n,cap+fee,net-fee-1)==0,"preflight room for top prize");
            var rich=new PetState{Total=cap+fee,CardNet=PetState.MaxTotal-net+fee+1};
            using(var room=new CardRoom(rich,()=>{},true,2,unit,n))
                Expect(room.Stake==0&&!room.CanStart&&!room.Begin(),"capacity disables start");
            for(int seed=1;seed<=50;seed++){
                var g=CardRules.Create(2,unit,risk,seed%n,seed);
                while(!g.Over){
                    bool first=g.Bets.Sum()==unit+unit/2;
                    Expect(g.Apply(g.Turn,new CardMove(first?"allin":"call")),"max all-in");
                }
                if(g.Delta.Max()!=net)continue;
                var view=g.View(n-1);
                Expect(view.Pot==n*cap&&view.Seats.Max(x=>x.Stack)==n*cap&&g.Delta.Sum()==0,"full pot");
                Expect(g.Hands.SelectMany(x=>x).Concat(g.Board).Distinct().Count()==2*n+5,"full board uniqueness");
                var wallets=Enumerable.Range(0,n).Select(i=>new PetState{Total=cap+fee}).ToArray();
                string key=Guid.NewGuid().ToString("N");
                Expect(!wallets[0].RecordCards(key,net+1,cap,fee,n)&&!wallets[0].RecordCards(key,net,cap,fee,n-1)&&
                    !wallets[0].RecordCards(key,net,cap,fee,7)&&!wallets[0].RecordCards(key,net,cap,fee),"over-awards");
                for(int i=0;i<n;i++){
                    var w=wallets[i];
                    Expect(w.RecordCards(key,g.Delta[i],cap,fee,n)&&!w.RecordCards(key,g.Delta[i],cap,fee,n)&&
                        w.CardCoins==view.Seats[i].Stack&&w.CardFees==fee&&w.CardRounds==1,"single wallet receipt");
                }
                Expect(wallets.Sum(w=>w.CardCoins)==n*cap&&wallets.Sum(w=>w.CardNet)==-fee*n,"fees only");
                return;
            }
            throw new Exception("Missing maximum winner");
        }
        static void Views(int n)
        {
            for(int seed=1;seed<=55;seed++){
                var risk=Enumerable.Range(0,n).Select(i=>40L+(31*i+149*seed)%361).ToArray();
                var g=CardRules.Create(2,10,risk,seed%n,seed);
                var prior=new CardView[n];int actions=0;
                while(true){
                    for(int i=0;i<n;i++){
                        var v=g.View(i);
                        Expect(CardTexas.VerifyView(v,i,prior[i],risk,10),"valid projection n="+n+" seed="+seed+" step="+actions+" seat="+i);
                        if(actions==0){
                            var bad=g.View(i);
                            bad.Seats[(i+1)%n].Cards=g.Hands[(i+1)%n].ToArray();
                            Expect(!CardTexas.VerifyView(bad,i,null,risk,10),"opponent hole leak");
                        }
                        if(g.Over){
                            var bad=g.View(i);
                            bad.Seats[0].Delta++;bad.Seats[0].Stack++;
                            bad.Seats[1].Delta--;bad.Seats[1].Stack--;
                            Expect(!CardTexas.VerifyView(bad,i,prior[i],risk,10),"fabricated balanced transfer");
                        }
                        prior[i]=v;
                    }
                    if(g.Over)break;
                    var options=prior[g.Turn].Actions;
                    var m=seed%3==0?new CardMove(options.Any(x=>x.Id=="allin")?"allin":options.Any(x=>x.Id=="call")?"call":"check"):
                        seed%3==1?g.Bot(g.Turn):new CardMove("fold");
                    Expect(++actions<200&&g.Apply(g.Turn,m),"legal play");
                }
                Expect(g.Delta.Sum()==0&&g.View(0).Seats.Sum(s=>s.Stack)==risk.Sum(),"variable stack conservation");
            }
        }
        static void Rooms()
        {
            var fresh=new PetState{Total=90000000};
            int saves=0;
            using(var room=new CardRoom(fresh,()=>saves++,true,2,100000,2)){
                Expect(!room.CanResize(7)&&!room.Resize(1)&&room.CanResize(5)&&room.Resize(5)&&room.Resize(6),"resize");
                Expect(room.Humans==1&&room.People.Count(p=>p.AI)==5&&room.People.Select(x=>x.Name).Distinct().Count()==6,"AI seats");
                int next=-1;
                for(int i=1;i<=7;i++){
                    long before=fresh.CardCoins;
                    Expect(room.Begin()&&room.Playing&&!room.CanResize(5),"start seats locked");
                    var g=room.TestGame;
                    Expect(g.Button>=0&&g.Button<6&&(next<0||g.Button==next),"dealer rotation");
                    next=(g.Button+1)%6;
                    int moves=0;
                    while(room.Playing&&++moves<250)room.TestStep();
                    Expect(g.Over&&saves==i&&fresh.CardCoins==before+g.Delta[0]-50000&&fresh.CardRounds==i,"host settlement");
                    room.TestStep();room.Lobby();
                    Expect(saves==i&&fresh.CardFees==i*50000,"no duplicate debit");
                }
            }
            using(var free=new CardRoom(new PetState(),()=>{throw new Exception("practice save");},true,2,0,6)){
                Expect(free.Begin(),"free start");
                for(int i=0;free.Playing&&i<200;i++)free.TestTimeout();
                Expect(free.View.Over,"practice timeout");
            }
        }
        internal static void Run()
        {
            checks=0;
            Limits();MaxPot(5);MaxPot(6);
            for(int n=2;n<=6;n++)Views(n);
            Rooms();
            Console.WriteLine("PASS Texas 2–6 seats, public settlement checks, AI, side pots, wallet caps and rotation, "+checks+" assertions");
        }
    }
}
#endif
