using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LaoWuCat
{
    partial class Desk
    {
        int landEntry,landHelpTab;
        long landMaximum,landAmount;
        CardView landPickView;
        int[] landPicked;
        void LandSetup(Canvas page)
        {
            for(int j=0;j<3;j++){
                int mode=j;bool on=mode==landMode;
                var b=B(page,j*135,92,130,30,new[]{"经典","单癞子","天地癞子"}[j],
                    ()=>{landMode=mode;CardBuild();},on?Ink:White,on?White:Green,10,13);
                b.ToolTip=new[]{"保留原来的叫分和出牌规则","定地主后揭晓一种癞子","叫分前亮天癞，定地主后亮地癞，支持长炸"}[j];
            }
            B(page,0,128,197,29,"普通场 · 12 倍封顶",()=>{landOpen=false;CardBuild();},
                landOpen?White:Mint,landOpen?Sub:Ink,10,12);
            B(page,203,128,197,29,"不封倍场",()=>{landOpen=true;CardBuild();},
                landOpen?"#9A441D":"#FFF0D5",landOpen?White:"#99481D",10,12).ToolTip="保留原底注，每次炸弹和春天继续翻倍。最多输掉你确认的带入额和本局入场费。";
        }
        void BeginConfirmed(CardRoom room)
        {
            if(room.OpenLand&&room.Unit>0){LandStakeAsk(1);return;}
            if(!room.Begin())CardToast("请等所有人准备好");
        }
        // A new keyboard credit, reconnection or repaint must never increase
        // an amount after it has been displayed for confirmation.
        void LandStakeAsk(int entry)
        {
            landEntry=entry;
            landMaximum=entry==0?CardRules.Budget(SelectedGame,cardUnit,3,s.CardCoins,PetState.MaxTotal-s.CardNet):table.Stake;
            if(landMaximum<=0){CardToast("带入不足，请选更低底注或友谊局");return;}
            landAmount=Math.Min(landMaximum,100L*cardUnit);
            CardShow("land-stake");
        }
        void LandStakeSheet(Canvas c)
        {
            long fee=CardRules.Fee(cardUnit);
            Box(c,16,54,336,96,"#153F37",14);
            L(c,CardRules.LandName(SelectedGame)+"斗地主   ·   底注 "+F(cardUnit)+" 币",31,65,13,Sea,true,308);
            L(c,"本局带入",31,98,14,White,true);
            L(c,F(landAmount)+" 币",110,91,20,Gold,true,224).TextAlignment=TextAlignment.Right;
            L(c,"未带入的余额和局中新赚的币不会参与结算",31,124,11.8,Sea,false,308);
            var amounts=new[]{24L*cardUnit,100L*cardUnit,landMaximum}.Where(n=>n<=landMaximum).Distinct().ToArray();
            double step=342.0/amounts.Length;
            for(int i=0;i<amounts.Length;i++){
                long amount=amounts[i];string title=amount==landMaximum?"最高可带":amount/cardUnit+" 倍底注";
                B(c,16+step*i,160,step-6,34,title,()=>{landAmount=amount;CardBuild();},landAmount==amount?Ink:Mint,landAmount==amount?White:Ink,10,12);
            }
            Box(c,16,204,336,68,"#FFF0D5",13);
            L(c,"每人入场费 "+F(fee)+" 币 · 未结算不收费",28,212,12,"#834F20",true,309);
            L(c,"最多支出 "+F(landAmount+fee)+" 币（含费）",28,235,14,Alert,true,313);
            Paragraph(c,"炸弹、春天与反春天继续翻倍。每份最多取地主带入的一半（向下取整）和两位农民各自带入额中的最小值。带入额对同桌公开，余额不发送。",21,282,327,12.4,Ink);
            B(c,16,374,98,41,"取消",()=>CardShow(""),Soft,Ink);
            B(c,122,374,230,41,landEntry==2?"确认带入并准备":"确认带入并开局",delegate{
                int entry=landEntry;long amount=landAmount;cardSheet="";
                bool ok=entry!=0||OpenTable(true);
                ok=ok&&CardSeated&&table.GameCode==SelectedGame&&table.OpenLand&&table.Unit==cardUnit&&
                    (entry==2?table.ToggleReady(amount):table.Begin(amount));
                if(!ok){
                    if(entry==0&&CardSeated&&!table.Playing)LeaveCards();
                    CardBuild();CardToast("牌桌或余额已变化，请重新确认");
                }
            },Ink,White,12,14);
        }
        string LandSelection(CardView v,int[] cards,bool mine)
        {
            var l=v.Land;
            if(v.Board.Length==0)return l.Mode==2?"天癞 "+CardLandlord.FaceOf(l.Sky)+" 已亮 · 定地主后再亮地癞":
                l.Mode==1?"定地主后随机揭晓一种癞子":"不封倍场 · 每次炸弹及春天继续翻倍";
            if(cards.Length==0){
                if(l.Open){
                    bool limited=(long)CardRules.Base(table.Unit)*l.Multiplier>v.Pot/2;
                    return "不封倍 · 实际每份 "+F(v.Pot/2)+StakeSuffix(table.Unit)+(limited?" · 已达可付额":mine?" · 请选择手牌":"");
                }
                return CardLandlord.WildLabel(l.Mode,l.Sky,l.Earth)+(mine?"　有多种出法时可自行选择":"　可提前选择手牌");
            }
            if(l.Mode==0)return CardLandlord.Combination(cards)==""?"无法组成有效牌型":
                CardLandlord.CanBeat(cards,v.Trick)?CardLandlord.Combination(cards)+" · 不封倍场":"需要压过上一手牌";
            var choices=mine?CardLandlord.Choices(cards,v):CardLandlord.Resolved(cards,l.Sky,l.Earth);
            if(choices.Count==0)return CardLandlord.Resolved(cards,l.Sky,l.Earth).Count==0?"不能组成牌型 · 单出癞子只算本点":"牌型有效，但压不过上一手";
            if(choices.Count>1)return "可选 "+choices.Count+" 种出法 · "+CardLandlord.Describe(choices.First().Form)+" 等，点出牌选择";
            var play=choices[0];return CardLandlord.Describe(play.Form)+(play.Mapping!=""?"  ·  "+play.Mapping:"")+(play.Form.Bomb?"  ·  出牌时确认":"");
        }
        void LandChoose(CardView v,int[] ids)
        {
            if(ids.Length==0){CardToast("请先选牌，或点提示");return;}
            var choices=CardLandlord.Choices(ids,v);
            if(choices.Count==0){CardToast(LandSelection(v,ids,true));return;}
            landPicked=ids;landPickView=v;
            if(choices.Count==1&&!choices[0].Form.Bomb){LandSend(choices[0]);return;}
            CardShow("land-play");
        }
        void LandSend(CardLandlord.Declared choice)
        {
            if(!CardsPlaying||table.Pending||table.View!=landPickView||table.View.Turn!=table.Me||
                landPicked.Length!=cardSelected.Count||!landPicked.All(cardSelected.Contains)){
                CardShow("");CardToast("牌局已变化，请重新选择");return;
            }
            cardSheet="";var ids=landPicked;cardSelected.Clear();
            if(!table.Act(new CardMove("play",0,ids){Declaration=landPickView.Land.Mode==0?0:choice.Form.Code})){
                MarkCards(ids);CardBuild();CardToast("未能出牌，请重试");
            }
        }
        void LandPickSheet(Canvas c)
        {
            var v=landPickView;var w=v.Land;
            var choices=CardLandlord.Choices(landPicked,v);
            Box(c,16,53,336,95,Felt,13);
            L(c,CardLandlord.WildLabel(w.Mode,w.Sky,w.Earth)+"     ·     已选 "+landPicked.Length+" 张",20,59,12,Sea,true,328,true);
            ReadableCards(c,landPicked.OrderByDescending(x=>CardGame.Rank(x)).ToArray(),184,80,320,landPicked.Length>10?21:43,10,2,w);
            L(c,choices.Count+" 种出法  ·  点选后立即打出",19,157,13,Ink,true,231);
            cardClock=L(c,CardCountdown(),238,157,11.8,Alert,true,111,true);
            var sc=A(c,new ScrollViewer{Height=179,Width=342,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Template=scrollTemplate},15,182);
            var list=C(324,choices.Count*82);sc.Content=list;
            int row=0;
            foreach(var d in choices){
                var option=d;bool bomb=d.Form.Bomb;
                int mult=w.Multiplier*(bomb?2:1);if(!w.Open)mult=Math.Min(12,mult);
                string name=CardLandlord.Describe(d.Form);
                var tile=C(322,75);
                L(tile,name,12,6,14,bomb?"#8D431A":Ink,true,177);
                L(tile,"出牌后 "+mult+" 倍  ›",178,7,12,bomb?Alert:Green,true,131).TextAlignment=TextAlignment.Right;
                L(tile,d.Pattern,12,28,13.4,Ink,true,299);
                L(tile,d.Mapping==""?"按原牌面":d.Mapping,12,49,11.5,Sub,false,299);
                var button=Tile(list,0,row++*82,tile,"打出"+name,()=>LandSend(option),bomb?"#FFF0D3":"#E0F4E9",12,bomb?"#E7B873":"#A9D4BD");
                button.ToolTip=name+"  "+d.Pattern+"  "+d.Mapping;
            }
            B(c,16,374,336,41,"返回选牌",()=>CardShow(""),Soft,Ink);
        }

        void LandRulesSheet(Canvas c)
        {
            string[] tabs={"基础","癞子","炸弹","算分"};
            for(int j=0;j<tabs.Length;j++){
                int at=j;bool on=landHelpTab==at;
                B(c,16+85*j,54,80,32,tabs[j],()=>{landHelpTab=at;CardBuild();},on?Ink:Mint,on?White:Ink,10,12);
            }
            string[] titles={"轮流叫分 · 地主先出","金色天癞 · 绿色地癞","先看长度，再比种类","每份从底注 × 叫分起算"};
            string[] text={
                "每人 17 张，余 3 张底牌。叫 1、2、3 分或不叫，最高者当地主，拿底牌后先出。两位农民合作，一位先走就算两人赢。\n\n跟牌必须同型、等长且主体更大，炸弹可压普通牌。顺子至少 5 张，连对至少 3 对，飞机至少两组连续三张。连续牌不含 2 和王。两人不出，上一手重新领出。\n\n每步 30 秒。未结算断线作废。",
                "单癞子在定地主后揭晓一个点数。天地场先亮天癞，定地主后再抽不同的地癞。3 至 2 均可成为癞子，大小王除外。\n\n搭配普通牌时可变成任意非王牌。只出 1 至 3 张癞子按原点，单配真王也不变。出牌区大字为变后点数，色签保留原点。\n\n例如 7 是癞子，8887 可出三带一或软炸。选牌后点「出牌」确认打法。",
                "王炸最大。天地场可组 5 至 12 张长炸，张数多的更大，同长度全癞炸压软炸。软炸用同点普通牌搭配癞子。\n\n四张炸从大到小为同点纯癞、两种混癞、普通硬炸、软炸。同类比点数，混癞同级不能互压。单癞场没有混癞和长炸。\n\n四带二不是炸弹。带对时每对点数要不同，带牌不能与主体同点。",
                "每次打出炸弹、王炸或出现春天、反春天，倍数翻倍。地主收付两份，农民各一份。普通场每份最高 12 倍。\n\n不封倍场继续翻倍。每份实际结算取理论值、地主带入的一半向下取整、两名农民各自带入额的最小值。最多扣本人带入加半个底注入场费。\n\n友谊局只计分，不收游戏币。"
            };
            L(c,titles[landHelpTab],20,99,15,Green,true,324);
            Paragraph(c,text[landHelpTab],20,129,327,12.7,Ink);
            B(c,16,374,336,41,"知道了",()=>CardShow(""));
        }
    }
}
