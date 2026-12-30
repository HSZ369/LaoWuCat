#if TEST
using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;

namespace LaoWuCat
{
    partial class Checks
    {
        static int wildAssertions;
        static void WCheck(bool ok,string name){wildAssertions++;if(!ok)throw new Exception("癞子 "+name);}
        static List<CardLandlord.Declared> AsWild(string hand,bool single=false)
        {return CardLandlord.Resolved(LandCards(hand),4,single?-1:9);}
        static CardLandlord.Declared WildBomb(string hand)
        {return AsWild(hand).Single(d=>d.Form.Bomb);}
        static void WildShapes()
        {
            WCheck(AsWild("7").Single().Form.High==4&&AsWild("77").Single().Form.High==4,"单出按原点");
            WCheck(AsWild("7Q").Count==0&&AsWild("7x").Count==0&&AsWild("7Qx").Count==0,"不同癞子不独立凑对，不能变王");
            WCheck(AsWild("777x").Single().Form.Type==CardLandlord.Kind.ThreeOne,"原点带真王");
            WCheck(AsWild("4567Q").Count(x=>x.Form.Type==CardLandlord.Kind.Straight)==2,"顺子两端");
            WCheck(AsWild("TJQK2").All(d=>d.Form.Type!=CardLandlord.Kind.Straight),"2 不能接顺子");
            WCheck(AsWild("445567",true).Any(d=>d.Form.Type==CardLandlord.Kind.Pairs),"单癞连对");
            WCheck(AsWild("8887Q").Any(d=>d.Form.Type==CardLandlord.Kind.ThreeTwo)&&WildBomb("8887Q").Form.Size==5,"三带对和五张炸");
            WCheck(AsWild("88877",true).All(x=>!x.Form.Bomb),"单癞不允许五张炸");
            WCheck(AsWild("8887",true).Count==2,"三带一或四软炸");
            WCheck(AsWild("33344Q89").Any(d=>d.Form.Type==CardLandlord.Kind.Wings),"飞机带单");
            WCheck(AsWild("33344Q8897").Any(d=>d.Form.Type==CardLandlord.Kind.Twins),"飞机带两对");
            WCheck(AsWild("3337xy").Any(d=>d.Form.Type==CardLandlord.Kind.FourTwo),"四带双王");
            WCheck(AsWild("33378899").Any(d=>d.Form.Type==CardLandlord.Kind.FourPairs),"四带两对");
            WCheck(AsWild("33334444").All(d=>d.Form.Type!=CardLandlord.Kind.FourPairs),"带对必须不同");
            WCheck(AsWild("2233Q").Any(d=>d.Form.Type==CardLandlord.Kind.ThreeTwo&&d.Form.High==12),"可以补 2");
            WCheck(WildBomb("88887777QQQQ").Form.Size==12,"十二张软炸");
            WCheck(WildBomb("7777QQQQ").Form.Grade==3&&WildBomb("7777").Form.Grade==4,"混癞与纯癞");
            WCheck(AsWild("7777QQQQ").Count==1&&AsWild("777Q").Count==1,"全癞只有一种声明");
            WCheck(!WildBomb("777Q").Form.Beats(WildBomb("7QQQ").Form),"四混等价");
            WCheck(CardLandlord.Resolved(new[]{1,1},4,9).Count==0&&CardLandlord.Resolved(new[]{54},4,9).Count==0,"拒绝非法选择");
            var ranks=new[]{"3337","222Q","3333","2222","777Q","7777","QQQQ","33337","22227","777QQ","33337Q","7777QQQQ","88887777Q","88887777QQQQ","xy"}.Select(WildBomb).ToArray();
            for(int i=0;i<ranks.Length;i++)for(int j=0;j<ranks.Length;j++)
                WCheck(ranks[i].Form.Beats(ranks[j].Form)==(i>j),"炸弹大小 "+i+"/"+j);
            foreach(string x in new[]{"8887Q","5557","88887777QQQQ","33344Q8897","TJQK7","7QQQ","888777"})
                foreach(var d in AsWild(x)){
                    var hand=LandCards(x);
                    WCheck(hand.All(c=>d.Faces[c]>=0&&d.Faces[c]<13),"映射点数");
                    var rev=CardLandlord.Resolved(hand.Reverse().ToArray(),4,9).Single(y=>y.Form.Code==d.Form.Code);
                    WCheck(d.Mapping==rev.Mapping&&d.Pattern==rev.Pattern,"选择顺序无关");
                }
        }
        static void WildLimits()
        {
            for(int wild=0;wild<=2;wild++)foreach(bool open in new[]{false,true}){
                int code=CardRules.LandCode(wild,open);
                WCheck(CardRules.Wild(code)==wild&&CardRules.Uncapped(code)==open&&CardRules.Family(code)==0,"模式");
                foreach(int u in CardRules.Units){
                    long need=CardRules.Need(code,u,3),risk=CardRules.Budget(code,u,3,need,PetState.MaxTotal);
                    WCheck(CardRules.Fits(code,u,3,risk),"起步余额");
                    if(u!=0)WCheck(CardRules.Budget(code,u,3,need-1,PetState.MaxTotal)==0,"余额不足");
                }
            }
            const int unit=100000;
            long cap=CardRules.LandExposure(unit);
            foreach(int test in new[]{0,1,2,3}){
                bool open=test!=0;
                long expected=test==0?1200000L:test==1?2457600000L:test==2?700001L:600003L;
                var risk=Enumerable.Repeat(open?cap:24L*unit,3).ToArray();
                if(test==2)risk[0]=1400003;
                if(test==3)risk[2]=600003;
                var game=new CardLandlord(unit,risk,0,100,0,open);LandMove(game,"bid3");
                for(int i=0;i<3;i++)game.Hands[i].Clear();
                int pos=0;foreach(char r in "3456789TJQKA2")game.Hands[pos++%3].AddRange(LandCards(new string(r,4)));
                game.Hands[1].Add(52);game.Hands[2].Add(53);
                foreach(char r in "3456789TJQKA2")LandMove(game,"play",new string(r,4));
                WCheck(game.Over&&game.Multiplier==(open?24576:12)&&game.Delta.SequenceEqual(new[]{2*expected,-expected,-expected}),"十三炸大额结算 "+test);
                if(open){
                    var p=new PetState{Total=risk[0]+50000};
                    string id=Guid.NewGuid().ToString("N");
                    WCheck(p.RecordCards(id,2*expected,risk[0],50000,0,unit)&&p.CardCoins==risk[0]+2*expected,"大额入账");
                    WCheck(!p.RecordCards(id,2*expected,risk[0],50000,0,unit),"不重复收付");
                    WCheck(!p.RecordCards(Guid.NewGuid().ToString("N"),risk[0]+1,risk[0],50000,0,unit),"不允许超额");
                }
            }
            var spring=new CardLandlord(100,new long[]{9000,9000,9000},0,200,0,true);LandMove(spring,"bid3");
            spring.Hands[0].Clear();spring.Hands[0].AddRange(LandCards("333344445"));
            LandMove(spring,"play","3333");LandMove(spring,"pass");LandMove(spring,"pass");
            LandMove(spring,"play","4444");LandMove(spring,"pass");LandMove(spring,"pass");LandMove(spring,"play","5");
            WCheck(spring.Multiplier==24&&spring.Delta[0]==4800,"春天也不封倍");
        }
        static void WildDecisions()
        {
            CardLandlord g=null;
            for(int i=0;i<3000;i++){
                g=new CardLandlord(100,new long[]{2400,2400,2400},0,i,2);
                if(g.View(1).Land.Sky!=4)continue;
                LandMove(g,"bid3");if(g.View(1).Land.Earth==9)break;
            }
            WCheck(g.Landlord==0&&g.View(1).Land.Earth==9,"天地用例");
            g.Hands[0].Clear();g.Hands[0].AddRange(LandCards("8887Q"));
            var opt=CardLandlord.Choices(g.Hands[0].ToArray(),g.View(0));
            WCheck(opt.Count>=2&&opt.First().Form.Type==CardLandlord.Kind.ThreeTwo,"普通牌优先");
            WCheck(!g.Apply(0,new CardMove("play",0,g.Hands[0].ToArray())),"多解须声明");
            WCheck(!g.Apply(0,new CardMove("play",0,g.Hands[0].ToArray()){Declaration=9999}),"拒绝虚假声明");
            WCheck(g.Hands[0].Count==5&&g.Apply(0,new CardMove("play",0,g.Hands[0].ToArray()){Declaration=opt.Last().Form.Code}),"选择炸弹");
            WCheck(g.Over&&g.Multiplier==12&&CardLandlord.LeadOf(g.View(1)).Form.Size==5,"显示有效牌型");
        }
        internal static void WildTests()
        {
            WildShapes();WildLimits();WildDecisions();
            var watch=Stopwatch.StartNew();int turns=0,bombs=0,openBig=0;
            for(int seed=0;seed<1200;seed++){
                int code=6+seed%5,u=CardRules.Units[seed%CardRules.Units.Length];
                long budget=CardRules.Exposure(code,u,3);
                var g=(CardLandlord)CardRules.Create(code,u,Enumerable.Repeat(budget,3).ToArray(),seed%3,seed+870000);
                for(int step=0;step<185&&!g.Over;step++){
                    int seat=g.Turn;turns++;var view=g.View(seat);var w=view.Land;
                    WCheck(w!=null&&w.Mode==CardRules.Wild(code)&&w.Open==CardRules.Uncapped(code),"视图");
                    WCheck(!view.Seats.Where((p,i)=>i!=seat).Any(p=>p.Cards.Length!=0),"暗牌");
                    if(w.Mode==2)WCheck(w.Sky>=0&&w.Sky<13&&(g.Landlord==-1?w.Earth==-1:w.Earth!=w.Sky&&w.Earth>=0&&w.Earth<13),"天与地");
                    if(w.Mode==1)WCheck(g.Landlord==-1?w.Sky==-1:w.Sky>=0&&w.Sky<13,"单癞时机");
                    if(view.Hint.Length>0&&w.Mode>0)WCheck(CardLandlord.Choices(view.Hint,view).Any(d=>d.Form.Code==w.Hint),"提示合法 "+seed);
                    var move=g.Bot(seat);
                    if(view.LastSeat==-1&&g.Landlord!=-1)WCheck(move.Id=="play"&&view.Hint.Length>0,"领出");
                    WCheck(g.Apply(seat,move),"AI 出牌 "+seed+" step "+step+" id "+move.Id+" code "+move.Declaration);
                }
                WCheck(g.Over&&g.Delta.Sum()==0&&g.Delta.All(x=>Math.Abs(x)<=budget),"正常结算");
                bombs+=g.View(0).Land.Bombs;
                if(g.Multiplier>12){WCheck(CardRules.Uncapped(code),"封顶");openBig++;}
            }
            WCheck(bombs>300&&openBig>0,"炸弹与不封倍覆盖");
            Console.WriteLine("OK laizi: 1200 games, "+turns+" moves, "+bombs+" bombs, "+openBig+" above 12x, "+wildAssertions+" checks, "+watch.ElapsedMilliseconds+" ms");
        }
    }
}
#endif
