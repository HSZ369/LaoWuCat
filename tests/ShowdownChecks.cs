using System;
using System.Linq;

namespace LaoWuCat
{
    internal static class ShowdownChecks
    {
        static void Check(bool ok,string what)
        {
            if(!ok)throw new Exception("Showdown: "+what);
        }
        static int[] Cards(string s)
        {
            return s.Split(' ').Select(c=>4*"23456789TJQKA".IndexOf(c[0])+"cdhs".IndexOf(c[1])).ToArray();
        }
        static TexasShowdown Hand(string s)
        {
            var all=Cards(s);
            return TexasShowdown.Best(all.Take(2).ToArray(),all.Skip(2).ToArray());
        }
        static void Decides(string first,string second,string token)
        {
            var win=Hand(first);var me=Hand(second);
            string text=TexasShowdown.Compare(win,me);
            Check(win.Value>me.Value&&text.Contains(token)&&text.Length<=34,text);
        }
        static void RandomHands()
        {
            var random=new Random(85061);
            var deck=Enumerable.Range(0,52).ToArray();
            for(int n=0;n<12000;n++){
                int len=5+n%3;
                for(int i=0;i<len;i++){
                    int j=random.Next(i,52),tmp=deck[j];deck[j]=deck[i];deck[i]=tmp;
                }
                int[] holes=deck.Take(2).ToArray(),board=deck.Skip(2).Take(len-2).ToArray();
                var h=TexasShowdown.Best(holes,board);
                Check(h!=null&&h.Value==CardTexas.Evaluate(deck.Take(len).ToArray())&&h.Value==CardTexas.Evaluate(h.Five)&&
                    h.Title.Length<=10&&h.Five.All(c=>holes.Contains(c)||board.Contains(c)),"score, title and visible cards");
                // Independently enumerate five-card candidates and minimise hole use on ties.
                int best=0,minHoles=3;
                for(int mask=0;mask<1<<len;mask++){
                    int[] subset=new int[5];int count=0;
                    for(int i=0;i<len;i++)if((mask&(1<<i))!=0){if(count<5)subset[count]=deck[i];count++;}
                    if(count!=5)continue;
                    int value=CardTexas.Evaluate(subset),used=(mask&1)+((mask>>1)&1);
                    if(value>best||value==best&&used<minHoles){best=value;minHoles=used;}
                }
                Check(h.Value==best&&h.Five.Count(c=>holes.Contains(c))==minHoles,"board preference");
            }
        }
        static void SixSeats()
        {
            for(int n=0;n<240;n++){
                var game=new CardTexas(10,Enumerable.Repeat(400L,6).ToArray(),n%6,n);
                int turns=0;
                while(!game.Over){
                    int seat=game.Turn;var v=game.View(seat);
                    string action=v.Actions.Any(a=>a.Id=="check")?"check":"call";
                    Check(++turns<=24&&game.Apply(seat,new CardMove(action)),"six-way checkdown");
                }
                var view=game.View(0);
                var all=view.Seats.Select(s=>TexasShowdown.Best(s.Cards,view.Board)).ToArray();
                long max=all.Max(x=>x.Value);
                var top=all.First(x=>x.Value==max);
                for(int i=0;i<6;i++){
                    string text=TexasShowdown.Compare(top,all[i]);
                    bool tied=all[i].Value==max;
                    Check(tied==(view.Seats[i].Delta>=0)&&tied==text.Contains("平局")&&text.Length<=34,"six-seat pot "+text);
                }
            }
        }
        internal static void Run()
        {
            string[] hands={"Ah Kd Js 8c 4s","4h 4d Qs 6h 3h","4h 4d Qs Qc 3h","4h 4d 4s Qc 3h",
                "Ah 2s 3h 4d 5h","Kh Jh 7h 5h 4h","Ac Ad As 8c 8d 8h 6d","4h 4d 4s 4c Qh","Ac 2c 3c 4c 5c"};
            string[] expected={"AKJ84","44Q63","QQ443","444Q3","5432A","KJ754","AAA88","4444Q","5432A"};
            for(int i=0;i<hands.Length;i++){
                var h=Hand(hands[i]);
                Check(h.Value>>20==i&&new string(h.Five.Select(c=>"23456789TJQKA"[c/4]).ToArray())==expected[i],"five card order");
            }
            Check(Hand("Ac Kc Qc Jc Tc 9c 8c").Title=="皇家同花顺","royal");
            Check(Hand("5d Ac 5s 4h 3c 2s Ad").Five.SequenceEqual(Cards("5s 4h 3c 2s Ad")),"board wheel");
            Check(Hand("Ac Ad Kc Kd Jh Jc 4h").Five.SequenceEqual(Cards("Ac Ad Kc Kd Jh")),"third pair kicker");
            Check(TexasShowdown.Compare(Hand("Ac Kc Qc Jc Tc"),Hand("Ah Kh Qh Jh Th")).Contains("平局"),"suits never decide");
            Decides("Ac Ad 9s 8c 2d","Kc Kd 9s 8c 2d","对子 A");
            Decides("Ac Ad 9s 8c 7d","Ah As 9s 8c 6d","第 3 张踢脚 7");
            Decides("Ac Ad 9s 9c 7d","Ah As 8s 8c 7d","小对子 9");
            Decides("Ac Ad 9s 9c 7d","Ah As 9s 9c 6d","踢脚 7");
            Decides("Ac Ad As 9c 9d","Ah As Ac 8c 8d","对子 9");
            Decides("Ac Ad As Ah 9d","Ah As Ac Ad 8d","踢脚 9");
            Decides("Ac Kc Jc 9c 7c","Ah Kh Jh 9h 6h","第 5 张牌 7");
            Decides("6h 5s 4c 3d 2s","Ah 5s 4c 3d 2s","最高牌 6");
            Decides("Ac Ad As 9c 9d","Kh Ks Kc 8c 7d","葫芦");
            int[] two={0,1},three={2,3,4};
            Check(TexasShowdown.Best(null,three)==null&&TexasShowdown.Best(two,null)==null&&
                TexasShowdown.Best(new int[0],three)==null&&TexasShowdown.Best(two,new[]{2,3})==null&&
                TexasShowdown.Best(two,new[]{2,3,4,5,6,7})==null&&TexasShowdown.Best(two,new[]{2,3,0})==null&&
                TexasShowdown.Best(two,new[]{2,3,52})==null&&TexasShowdown.Best(new[]{-1,1},three)==null,"hidden or invalid cards");
            RandomHands();SixSeats();
            Console.WriteLine("PASS Texas showdown: nine categories, ties, 12000 visible hands, 240 six-way pots");
        }
    }
}
