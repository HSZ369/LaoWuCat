using System;
using System.Collections.Generic;
using System.Linq;

namespace LaoWuCat
{
    static partial class Checks
    {
        static void CardHouseTests()
        {
            int checks=0;
            Action<bool,string> test=(ok,msg)=>{if(!ok)throw new Exception("牌桌 / "+msg);checks++;};
            test(CardBlackjack.Points(new[]{48,49,36})==12,"AA10");
            test(CardBlackjack.Points(new[]{50,20})==18&&CardBlackjack.Soft(new[]{50,20}),"A7");
            test(CardBlackjack.Pay(21,21,true,false,10)==15,"天生 3:2");
            test(CardBlackjack.Pay(21,20,true,false,10L*CardRules.TopUnit)==1500000,"十万底注天生 3:2");
            test(CardBlackjack.Pay(21,21,false,true,10)==-10,"庄家天生");
            test(CardBlackjack.Pay(21,21,true,true,10)==0,"两方天生和局");
            test(CardBlackjack.Pay(26,24,false,false,10)==-10,"先爆先输");
            test(CardBlackjack.Pay(18,18,false,false,20)==0,"平分");
            test(CardBull.Evaluate(new[]{48,49,0,1,2})/256==13,"五小");
            test(CardBull.Evaluate(new[]{20,21,22,23,10})/256==12,"四条");
            test(CardBull.Evaluate(new[]{40,41,44,46,47})/256==11,"五花");
            test(CardBull.Evaluate(new[]{0,4,12,36,44})/256==10,"牛牛");
            test(CardBull.Evaluate(new[]{0,4,12,36,20})/256==7,"牛7");
            test(CardBull.Evaluate(new[]{0,1,2,4,5})/256==0,"无牛");
            test(CardBull.Evaluate(new[]{0,4,12,36,43})>CardBull.Evaluate(new[]{0,4,12,36,42}),"花色顺序");
            int natural=0,split=0,doubled=0,multi=0,huge=0;
            for(int seed=0;seed<6000;seed++){
                int kind=seed%2==0?1:3,size=(seed/2/CardRules.Units.Length)%3+2,unit=CardRules.Units[(seed/2)%CardRules.Units.Length];
                long limit=CardRules.Limit(kind,unit,size);
                var budget=Enumerable.Range(0,size).Select(i=>kind==1&&unit>0&&seed%7==0&&i==1?unit:limit).ToArray();
                CardGame g=CardRules.Create(kind,unit,budget,(seed/5)%size,seed);
                test(!g.Apply((g.Turn+1)%g.N,new CardMove("bet1")),"拒绝越位");
                for(int t=0;!g.Over&&t<90;t++){
                    int i=g.Turn;var view=g.View(i);
                    test(view.Actions.Count>0&&g.View((i+1)%size).Actions.Count==0,"只允许轮到的人出牌");
                    test(!g.Apply(i,new CardMove("bogus"))&&!g.Apply(i,new CardMove("show",0,new[]{3,3,3})),"拒绝非法动作");
                    if(kind==1){
                        test(view.Board.Length<2,"庄家暗牌");
                        test(Enumerable.Range(0,size).All(j=>j==i||view.Seats[j].Cards.Length==0),"不泄露其他人的手牌");
                    }
                    var m=g.Bot(i);
                    test(view.Actions.Any(a=>a.Id==m.Id),"AI 合法动作");
                    if(m.Id=="split")split++;if(m.Id=="double")doubled++;
                    if(view.Second)multi++;
                    test(g.Apply(i,m),"推进 "+kind+"/"+seed+" "+m.Id);
                    test(g.Bets.Zip(g.Risk,(b,r)=>b<=r).All(y=>y),"下注受限");
                }
                test(g.Over&&g.Turn==-1,"一定结束");
                if(kind==1){
                    if(g.Labels.Contains("天生 21 点"))natural++;
                    var visible=g.Hands.SelectMany(x=>x).Concat(g.Board).Concat(Enumerable.Range(0,size).SelectMany(i=>g.View(i).Extra)).ToArray();
                    test(visible.Distinct().Count()==visible.Length&&g.Board.Length>=2,"单副牌");
                }else{
                    if(g.Delta.Any(x=>Math.Abs(x)>CardRules.Base(unit)*3))huge++;
                    test(g.Delta.Sum()==0&&g.View(0).Seats.All(p=>p.Cards.Length==5),"斗牛守恒与亮牌");
                }
                test(g.Delta.Zip(g.Risk,(d,r)=>d>=-r).All(y=>y)&&g.View(0).Actions.Count==0,"亏损上限");
                test(!g.Apply(-1,new CardMove("bet1")),"拒绝局后动作");
            }
            test(natural>50&&split>15&&doubled>100&&multi>12&&huge>200,"分支覆盖");
            Console.WriteLine("PASS 6000 blackjack & bull hands, "+checks+" checks, splits "+split+", doubles "+doubled+", naturals "+natural);
        }
    }
}
