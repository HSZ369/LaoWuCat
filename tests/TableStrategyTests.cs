#if TEST
using System;
using System.Linq;
using System.Collections.Generic;

namespace LaoWuCat
{
    partial class Checks
    {
        static void TableStrategy()
        {
            int checks=0;
            Action<bool,string> test=(ok,label)=>{checks++;if(!ok)throw new Exception("strategy "+label);};
            Action<string,string,string> blackjack=(cards,up,expected)=>{
                var hand=TexasCards(cards);
                string move=BlackjackPolicy.Choose(hand,new int[0],TexasCards(up)[0],true,
                    CardGame.Rank(hand[0])==CardGame.Rank(hand[1]),4).Id;
                test(move==expected,cards+"/"+up+" expected "+expected+" chose "+move);
            };
            blackjack("Ac Ad","Ts","split");
            blackjack("Tc Td","6s","stand");
            blackjack("5s 6h","Tc","double");
            blackjack("As 2c","6h","double");
            blackjack("9s 7d","6c","stand");
            blackjack("As 7d","9c","hit");
            blackjack("8c 8s","9d","split");
            test(BlackjackPolicy.Choose(TexasCards("4s 7c"),new int[0],TexasCards("6s")[0],false,false,0).Id=="hit","short blackjack hand");
            int wins,losses;
            var board=TexasCards("As Ks Qs Js Ts");
            test(CardTexas.River(TexasCards("2d 3h"),board,out wins,out losses)==.5&&wins==0&&losses==0,"locked tie");
            test(CardTexas.River(TexasCards("As Ks"),TexasCards("Qs Js Ts 4c 2d"),out wins,out losses)==1&&wins==990,"990 nuts");
            var risk=Enumerable.Repeat(400L,2).ToArray();
            var tx=new CardTexas(10,risk,0,111);
            TexasPlay(tx,"call");for(int i=0;i<5;i++)TexasPlay(tx,"check");
            tx.Board=board;tx.Hands[0]=TexasCards("2d 3d").ToList();tx.Hands[1]=TexasCards("4h 5h").ToList();
            for(int i=0;i<20;i++)test(tx.Bot(tx.Turn).Id=="check","never force a royal-board bet");
            tx.Board=TexasCards("Qs Js 9s 8h 6h");TexasPlay(tx,"allin");
            test(tx.Bot(tx.Turn).Id=="fold","low high-card versus river all-in");
            var finish=LandScript(2,"33xy","45","67");
            test(CardLandlord.Combination(finish.Bot(0).Cards)=="王炸","unbeatable two-step lead");
            var funds=Enumerable.Repeat(240L,3).ToArray();
            var rng=new Random(870);
            int tested=0;
            for(int seed=50;seed<150;seed++){
                int mode=seed%2+1;
                var g=new CardLandlord(10,funds,0,seed,mode);
                LandMove(g,"bid3");
                for(int k=0;!g.Over&&k<150;k++){
                    int i=g.Turn;var h=g.Hands[i];
                    var move=g.Bot(i);
                    if(h.Count<=9){
                        int j=(i+1)%3,l=(i+2)%3;
                        int first=rng.Next(g.Hands[j].Count),second=rng.Next(g.Hands[l].Count);
                        int card=g.Hands[j][first];
                        g.Hands[j][first]=g.Hands[l][second];g.Hands[l][second]=card;
                        var again=g.Bot(i);
                        g.Hands[l][second]=g.Hands[j][first];g.Hands[j][first]=card;
                        test(move.Id==again.Id&&move.Declaration==again.Declaration&&move.Cards.SequenceEqual(again.Cards),"private opponent cards cannot influence planner");
                        var v=g.View(i);
                        if(v.Trick.Length>0&&tested<70){
                            bool found=false;
                            for(int mask=1;!found&&mask<(1<<h.Count);mask++){
                                var ids=h.Where((c,index)=>(mask&(1<<index))!=0).ToArray();
                                found=CardLandlord.Choices(ids,v).Count!=0;
                            }
                            test(found==(v.Hint.Length>0),"all wildcard replies covered");tested++;
                        }
                    }
                    test(g.Apply(i,move),"endgame move");
                }
                test(g.Over,"endgame completes");
            }
            test(tested==70,"oracle coverage");
            for(int seed=1;seed<=50;seed++){
                var g=new CardBull(10,Enumerable.Repeat(360L,4).ToArray(),0,seed);
                int grabs=0;
                while(!g.Over){
                    int i=g.Turn;var move=g.Bot(i);
                    if(g.Stage=="抢庄"&&move.Id=="grab")grabs++;
                    if(g.Stage=="下注"){
                        int mult=int.Parse(move.Id.Substring(3));
                        test(4L*mult*10<=g.Risk[i]/2,"bull reserve");
                    }
                    test(g.Apply(i,move),"bull action");
                }
                test(grabs<=2&&g.Delta.Sum()==0,"no third risky grab");
            }
            foreach(bool red in new[]{false,true})for(int seed=10;seed<30;seed++){
                var g=new CardMahjong(10,Enumerable.Repeat(400L,4).ToArray(),seed%4,seed,red);
                int moves=0;
                while(!g.Over&&++moves<350){
                    int i=g.Turn;var m=g.Bot(i);
                    int a=(i+1)%4,b=(i+2)%4;
                    var x=g.Hands[a];g.Hands[a]=g.Hands[b];g.Hands[b]=x;
                    var again=g.Bot(i);
                    g.Hands[b]=g.Hands[a];g.Hands[a]=x;
                    test(m.Id==again.Id&&m.Amount==again.Amount,"mahjong opponent blindness");
                    test(g.Apply(i,m),"mahjong action");
                }
                test(g.Over,"mahjong settles");
            }
            Console.WriteLine("PASS table AI, six games, hidden-hand isolation, odds, reserves, endgame hints. "+checks+" checks");
        }
    }
}
#endif
