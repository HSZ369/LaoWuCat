using System;
using System.Collections.Generic;

namespace LaoWuCat
{
    internal sealed partial class GardenGame
    {
        static readonly string[] themes={"晨露苗圃","橘香坡地","晴雨荷塘","风铃果园","葡萄长廊","月雪温室"};

        // Every map specifies exactly what the player will see. Lowercase
        // x and o are single crate/dew layers, uppercase X and O are double.
        // -, |, * and @ are preplaced line, burst and rainbow pieces.
        sealed class Plan
        {
            internal string Name,Layout;
            internal int Colors,Moves,Two,Three;
            internal GardenGoal[] Goals;
            internal Plan(string name,int colors,int moves,int two,int three,string layout,params int[] target)
            {
                Name=name;Colors=colors;Moves=moves;Two=two;Three=three;Layout=layout.Replace("/","");
                var goals=new List<GardenGoal>();
                int dew=0,box=0;
                foreach(char c in Layout){
                    if(c=='o'||c=='O')dew+=c=='O'?2:1;
                    if(c=='x'||c=='X')box+=c=='X'?2:1;
                }
                if(dew>0)goals.Add(new GardenGoal(6,dew));
                if(box>0)goals.Add(new GardenGoal(7,box));
                for(int i=0;i<target.Length;i+=2)goals.Add(new GardenGoal(target[i],target[i+1]));
                Goals=goals.ToArray();
            }
        }
        static readonly Plan[] plans={
            // 晨露苗圃
            new Plan("莓香初遇",4,15,1050,1800,"......../......../......../......../......../......../......../........",0,12),
            new Plan("露珠花窗",4,16,2450,3850,"......../......../..oooo../..oooo../..oooo../..oooo../......../........"),
            new Plan("橘子汽水",4,16,1950,2850,"......../......../......../......../......../......../......../........",1,16,2,14),
            new Plan("叶间花火",4,16,1300,1900,"......../......../......../......../......../......../......../........",8,4),
            new Plan("木箱小径",4,16,2000,3200,"......../......../......../.xx..xx./.xx..xx./......../......../........",3,14),
            new Plan("蓝色喷泉",4,17,2550,3900,"......../......../...oo.../..o||o../..oooo../...oo.../......../........",2,20),
            new Plan("缤纷葡园",5,18,1700,2350,"......../......../......../...|-.../......../......../......../........",4,16,0,13),
            new Plan("云中小桥",5,20,2400,3600,"......../.oo..oo./.oo..oo./..x..x../..x..x../.oo..oo./.oo..oo./........"),
            new Plan("草莓甜点",5,18,2100,2500,"......../......../...o..../..o*o.../...oo.../......../......../........",9,1600),
            new Plan("彩虹来客",5,18,1750,2450,"......../......../......../....@.../......../......../......../........",3,16,1,15),
            new Plan("一簇花蕊",5,20,2600,3550,"......../...oo.../..oxxo../.ox..xo./.ox..xo./..oxxo../...oo.../........",8,4),
            new Plan("苗圃午茶",5,20,2500,3500,"......../..oo..../..oo..../.xoooox./.xoooox./..oo..../..oo..../........",0,20),
            // 橘香坡地
            new Plan("橘色山风",5,18,2200,3350,"......../....oo../...oo.../..oo..../.oo...../..oo..../...oo.../........",1,16,3,15),
            new Plan("方糖露台",5,18,2300,3250,"......../......../.xx.oox./.xx.oox./.oo.xx../.oo.xx../......../........",2,18),
            new Plan("小猫信箱",5,19,2500,3400,"......../......../.x....x./..x..x../...xx.../.x....x./.xxxxxx./........",8,5,0,14),
            new Plan("气泡水塘",5,20,2600,3750,"......../..oo..../.o..o.../.o..o.../..oo.oo./....o..o/.....oo./........",2,19),
            new Plan("隔岸花开",5,19,2700,3850,"......../...oo.../.xxooxx./.oo..oo./.oo..oo./.xxooxx./...oo.../........",9,2200),
            new Plan("柠檬旋风",5,17,2550,3300,"......../......../..|...../...**.../.....|../......../......../........",1,21,4,19,8,6),
            new Plan("三叶风车",5,19,2950,4000,"......../...oo.../..oxxo../...xx.../.ooxxoo./.oo..oo./..oooo../........",8,6),
            new Plan("山坡集市",5,18,2600,3600,"......../......../xxxxxxxx/......../...--.../xxxxxxxx/......../........",3,20,4,18),
            new Plan("日落小巷",5,19,2950,4200,"......../.oo..oo./.oooooo./.ox..xo./.ox..xo./.ox..xo./.oo..oo./........",1,20),
            new Plan("蜂蜜薄冰",5,18,2800,3800,"......../......../..oOOo../..O..O../..O..O../..oOOo../......../........",0,17,8,5),
            new Plan("糖霜果塔",5,19,3150,4300,"......../...oo.../...OO.../..xOOx../..xOOx../.xxooxx./.oooooo./........",2,20),
            new Plan("余晖送信",5,19,3200,4400,"......../.o....o./..oo.o../..xOOx../.xOOOOx./.xooooo./..xxxx../........",9,2700),
            // 晴雨荷塘
            new Plan("厚木码头",5,18,2400,3300,"......../......../.x....x./.X.||.X./.x....x./.X....X./......../........",2,18),
            new Plan("初夏荷田",5,18,2900,4350,"......../.oo...../.Oo..oo./....oOO./.oo..oo./.OOo..../..oo..../........",3,20,8,5),
            new Plan("小鱼戏荷",5,18,2550,3750,"......../......../.x..x.../.XxxXxo./.XooXoo./.x..x.../......../........",4,21),
            new Plan("麦芽浮岛",5,17,2500,3600,"......../..oo..../.oXXo.../..oo.oo./....oXXo/.....oo./......../........",0,19),
            new Plan("雨中走廊",5,19,3100,4100,"......../.o.oo.o./.x.oo.x./.X.oo.X./.X.oo.X./.x.oo.x./.o.oo.o./........",9,2600),
            new Plan("荷风拂面",5,18,2750,3950,"......../..o..o../.oO..Oo./.oO..Oo./..o..o../..o..o../..oooo../........",3,21,1,16),
            new Plan("云落小池",5,19,3450,4450,"......../......../.xx..xx./.Xx**xX./..XooX../..XooX../..oooo../........",8,7),
            new Plan("鱼灯初上",5,17,2800,3550,"......../......../..|.X.../.x..X.x./.x.X..x./...X.|../......../........",0,22,9,2450),
            new Plan("莲瓣涟漪",5,18,3250,4650,"......../...oo.../..oOOo../.oOxxOo./.oOxxOo./..oOOo../...oo.../........",2,23),
            new Plan("紫气东来",5,19,3100,4400,"......../.o....o./.oX..Xo./.oX..Xo./.oX..Xo./.ox..xo./.oooooo./........",4,22),
            new Plan("桥头并蒂",5,20,3400,4500,"......../..o..o../.oOo.oo./.XoXXoX./.XoXXoX./.oo..oo./..o..o../........",8,6),
            new Plan("满池星河",5,19,3550,4700,"......../.oo..oo./..OXXO../..OXXO../.oOOOOo./..xOOx../..x..x../........",9,3000),
            // 风铃果园
            new Plan("金铃迎风",6,24,2100,2800,"......../......../......../...@..../......../......../......../........",5,18,8,4),
            new Plan("甜柚栅栏",6,24,2100,2900,"......../......../.x.x.x../..x.x.x./.x.x.x../..x.x.x./......../........",1,16,5,12),
            new Plan("葡萄挂架",6,23,2200,3100,"......../.oooooo./.o.oo.o./...OO.../...oo.../..o..o../......../........",4,18),
            new Plan("风铃花道",6,26,2500,3300,"......../..o..o../..o..o../.oo..oo./.XX..XX./..o..o../..o..o../........",8,4),
            new Plan("落日莓园",6,24,2300,3150,"......../..oo..../.oOOo.../..oo.oo./....oOO./.....oo./......../........",0,16,3,14),
            new Plan("晴窗小憩",6,25,2850,3350,"......../......../.xxXXxx./.x.**.x./.x....x./.xxXXxx./......../........",9,1950,8,5),
            new Plan("摇曳月影",6,25,2350,3350,"......../..oo..../.oOx..../.oX...../.oO...o./..ooooo./....xx../........",5,17),
            new Plan("拾光长椅",6,25,2450,3350,"......../......../.O....O./.o....o./.o....o./.xxXXxx./.x....x./........",3,19),
            new Plan("海风琴弦",6,24,2650,3350,"......../.o.oo.o./.X.oo.X./.x.oo.x./.X.oo.X./.x.oo.x./......../........",8,5),
            new Plan("星星秋千",6,25,2450,3300,"......../.o....o./.o....o./.o....o./.o....o./.oXXXXo./..oooo../........",9,2000),
            new Plan("风车转转",6,26,2600,3500,"......../.ooo..o./...X..o./.o.Xxxo./.oxxX.o./.o..X.../.o..ooo./........",5,18),
            new Plan("丰收庆典",6,27,3250,4150,"......../...oo.../..oXXo../.oXooXo./.oXooXo./..oXXo../...oo.../........",8,6),
            // 葡萄长廊
            new Plan("深秋回廊",6,25,2650,3500,"......../..oooo../.oO..Oo./.o....o./.o.oo.o./.o.OO.o./......../........",4,19,1,13),
            new Plan("紫藤垂落",6,25,2350,3350,"......../.oooooo./..x..x../.oXooXo./.ox..xo./..o..o../......../........",2,18),
            new Plan("双层木架",6,26,2700,3450,"......../......../.XX..XX./.X.oo.X./.x.OO.x./..oooo../......../........",8,5),
            new Plan("葡萄夜市",6,26,2750,3600,"......../......../xx.XX.xx/..oooo../..oooo../.xx..xx./.o.oo.o./........",4,20),
            new Plan("蝴蝶传信",6,26,2750,3650,"......../.oo..oo./.oO..Oo./..X..X../..X..X../.oO..Oo./.oo..oo./........",9,2100),
            new Plan("雨后初晴",6,26,2800,3650,"......../..o..o../..o..o../.oOooOo./.XoOOoX./.xxooxx./...oo.../........",3,18),
            new Plan("酥梨满篮",6,27,3000,3900,"......../...oo.../..ooOo../.ooooOo./.XXxxXX./.xoooox./..xxxx../........",1,19),
            new Plan("落叶信笺",6,26,3050,3900,"......../.o.oo.o./.o.oo.o./..xXXx../.o.Xx.o./.o.oo.o./.oooooo./........",8,6),
            new Plan("莓果茶会",6,26,2850,3700,"......../......../.X.oo.X./.X.oo.X./.o.XX.o./.o.XX.o./..oooo../........",0,19),
            new Plan("曲径画廊",6,27,2850,3700,"......../.oooooo./.oxxxxo./.ox..xo./.oXo.Xo./.o.o..o./.ooo..o./........",9,2300),
            new Plan("晚风双塔",6,27,3100,4050,"......../..o..o../.oXooXo./.oXooXo./..XooX../..xOOx../.oo..oo./........",4,20),
            new Plan("月光花宴",6,28,3700,4550,"......../.oo..oo./..X..X../.oXOOXo./.oXOOXo./..X..X../.oo..oo./........",8,7),
            // 月雪温室
            new Plan("冬日橘光",6,26,2750,3600,"......../.o..ooo./.o..X.o./.oXXx.o./.o.xXXo./.o.X..o./.ooo..o./........",1,19),
            new Plan("暖炉旁边",6,26,3000,3950,"......../...oo.../..oXXo../.oOooOo./.XXooXX./.oo..oo./.xxxxxx./........",0,20),
            new Plan("铃响雪松",6,25,3000,3800,"......../...oo.../..oOOo../.oOXXOo./..oOOo../.oOxxOo./...xx.../........",5,20),
            new Plan("冰花方庭",6,27,3250,4200,"......../.oo..oo./.oX..Xo./..xOOx../..xOOx../.oX..Xo./.oo..oo./........",8,6),
            new Plan("猫爪印记",6,26,3100,4250,"......../..o..o../.oOooOo./.o.XX.o./..XOOX../.xOOOOx./.oO..Oo./........",9,2350),
            new Plan("雪人的帽",6,27,3300,4350,"......../..oooo../..XooX../.xxXXxx./..oOOo../.oXooXo./.oOOOOo./........",3,21),
            new Plan("月下棋局",6,25,2800,3700,"......../.o.o.o../..X.o.X./.o.o.o../..X.o.X./.o.o.o../..X.o.X./........",2,23),
            new Plan("万花棱镜",6,26,3900,4750,"......../..oooo../.oX..Xo./.o.@@.o./.o.XX.o./.oX..Xo./..oooo../........",8,8),
            new Plan("北极光带",6,27,2950,3950,"......../.oo..oo./.oX..Xo./.oOxxOo./..oXXo../..oXXo../.oo..oo./........",4,22),
            new Plan("钟楼倒数",6,26,3050,3900,"......../..oooo../.X.oo.X./.X.o..X./.X.oo.X./.X....X./..oooo../........",5,23),
            new Plan("白夜千灯",6,27,3250,4250,"......../.o....o./.xOOOOx./.XoXXoX./.XoXXoX./.xOOOOx./.o....o./........",9,2500),
            new Plan("庭院重逢",6,28,4100,4950,"......../...oo.../.oOXXOo./.OXooXO./.OXooXO./.oOXXOo./...oo.../........",8,8),
        };
        internal static GardenStage Stage(int level)
        {
            if(level<1||level>Count)throw new ArgumentOutOfRangeException("level");
            int chapter=(level-1)/12;
            var plan=plans[level-1];
            return new GardenStage{
                Level=level,Chapter=chapter+1,Name=plan.Name,Theme=themes[chapter],Moves=plan.Moves,
                Colors=plan.Colors,TwoStars=plan.Two,ThreeStars=plan.Three,
                Goals=(GardenGoal[])plan.Goals.Clone(),Layout=plan.Layout
            };
        }
    }
}
