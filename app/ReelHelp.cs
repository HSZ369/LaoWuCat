using System;
using System.Windows.Controls;

namespace LaoWuCat
{
    partial class Desk
    {
        void ReelRules(Canvas c)
        {
            ++reelEpoch;
            c.Children.Clear();
            Segments(c,new[]{"图案倍率","线路图","免费转与结算"},reelRuleTab,
                i=>{reelRuleTab=i;ReelRules(c);},0,400);
            if(reelRuleTab==0){
                Box(c,0,49,400,276,White,15,Faint);
                string[] labels={"图案","占比","3 连","4 连","5 连"};
                for(int i=0;i<labels.Length;i++)
                    L(c,labels[i],i==0?20:131+(i-1)*65,57,12,Sub,true,i==0?78:63,true);
                for(int i=0;i<7;i++){
                    int icon=i;int y=80+34*i;
                    if(i%2==0)Box(c,7,y,386,33,Soft,8);
                    A(c,new Artwork(32,32,100,100,d=>ReelArt.Put(d,icon,50,50,99)),12,y);
                    L(c,ReelMachine.Names[i],50,y+6,13,Ink,true,80);
                    L(c,ReelMachine.Weights[i]+"%",131,y+6,13,Sub,false,63,true);
                    for(int k=0;k<3;k++)L(c,"×"+ReelMachine.Pays[i,k],196+k*65,y+6,13,k==2?Green:Ink,true,63,true);
                }
                for(int j=0;j<2;j++){
                    int icon=j+7;
                    A(c,new Artwork(31,31,100,100,d=>ReelArt.Put(d,icon,50,50,98)),3,331+j*33);
                    L(c,j==0?"百搭爪 5%    替代任意普通图案，不能替代月亮":"月亮 4%       任意位置集齐 3 枚起，获得免费转",
                        42,337+j*33,12.4,Ink,true,357);
                }
                L(c,"倍率乘以每线金额。占比指每一列单格的出现概率。",0,410,12,Sub,false,400,true);return;
            }
            if(reelRuleTab==1){
                var book=ReelBook.Load(ReelRaw);
                int count=book!=null&&book.Latest!=null&&book.Latest.Left>0?book.Latest.Lines:reelLines;
                L(c,"当前启用前 "+count+" 条线",4,53,15,Green,true);
                L(c,"从左往右 · 首列起连",194,56,12,Sub,false,201).TextAlignment=System.Windows.TextAlignment.Right;
                for(int i=0;i<20;i++){
                    int path=i,x=i%4*101,y=i/4*52+85;
                    Box(c,x,y,96,47,White,10,i<count?"#ACDCC7":Faint);
                    L(c,(i+1).ToString("00"),x+6,y+14,12,i<count?Green:Sub,true,24,true);
                    A(c,new Artwork(55,33,55,33,d=>ReelWheel.Map(d,path,path<count)),x+33,y+7);
                }
                Paragraph(c,"沿已启用的线，从第 1 列开始连续匹配 3、4 或 5 个图案。每条线只取最高奖励，多条线可叠加。举例，100 币选 5 线，每线 20 币，单线樱桃 3 连返还 80 币。",4,352,392,12.5,Ink);return;
            }
            string[] titles={"月亮送转","免费转可续一次","每次只转一局","独立练习与复盘"};
            string[] bodies={
                "普通转出现 3、4、5 枚月亮，分别送 6、9、12 次免费转。保留原线数和总额，所有连线奖励翻倍。",
                "免费转出现至少 3 枚月亮，本组额外送 3 转，最多续一次。计币场可关窗续玩，切去练习不会消耗次数。",
                "14 档总额从 100 到 500 万币，均分到每条线。1 万币起每次确认。免费转投入为 0。净变化为总返还减本次投入。",
                "练习只记分，关闭客户端后清空。复盘可查看各自最近 12 局，不重扣、不重发。虚拟币不支持充值或提现。"
            };
            for(int i=0;i<titles.Length;i++){
                int y=51+i*81;
                Box(c,0,y,400,76,i%2==0?White:Soft,13,Faint);
                L(c,titles[i],12,y+6,13,Green,true);
                Paragraph(c,bodies[i],12,y+28,377,12,Ink);
            }
            L(c,"每轮有 100 个等概率停点，普通转获免费转的概率约 1.43%。",0,383,11.6,Sub,false,400,true);
            L(c,"含免费转的理论长期返还约 95.07%，单次结果随机。",0,407,11.6,Sub,false,400,true);
        }
    }
}
