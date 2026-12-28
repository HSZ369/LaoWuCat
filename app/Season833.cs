using System;
using System.Linq;

namespace LaoWuCat
{
    // Items are appended in each category. Art IDs and the order of the
    // underlying inventory stay stable even when the gallery is reordered.
    internal static class Season833
    {
        internal const int SetStart=30, SkinStart=43;
        internal static readonly string[] Collections={"甜味食堂","森林手帐","海岛漫游","城市日常","岁时雅集","星际奇旅"};
        internal static readonly string[] Series={"世界名猫","珍稀花色","森林奇遇","蔚蓝海岸","鲜果冰室","幻境来客"};

        internal sealed class Skin
        {
            internal readonly string Id,Name,Story;
            internal readonly int Rank,Match;
            internal Skin(string id,string name,int rank,int match,string story)
            {
                Id=id;Name=name;Rank=rank;Match=match;Story=story;
            }
        }
        internal static readonly Skin[] Skins={
            new Skin("somali","索马里猫",0,46,"红褐色披毛蓬松得像小狐狸，黑尾尖一路翘上天。"),
            new Skin("chart","沙特尔猫",0,62,"绒灰色的圆脸上，亮着两颗铜色小太阳。"),
            new Skin("khao","考曼尼猫",2,58,"一只眼收藏晴空，一只眼收藏蜂蜜。"),
            new Skin("orient","东方短毛猫",1,66,"两只超大耳朵转向你，长尾巴也跟着抬起来。"),
            new Skin("burm","缅甸猫",0,37,"深巧克力短毛像绸缎，转过身就泛起暖光。"),
            new Skin("toyger","虎皮猫",2,65,"一身又粗又弯的黑条纹，像一只迷你的老虎。"),
            new Skin("birman","伯曼猫",1,57,"海豹色的脸蛋，衬着四只洁白小手套。"),
            new Skin("laperm","拉波卷毛猫",1,41,"奶油色的小鬈毛，从耳边一直卷到尾尖。"),
            new Skin("panda","团团熊猫",1,43,"黑眼圈是天生的，熬夜可别怪它。"),
            new Skin("ginkgo","银杏秋实",0,44,"金色叶扇落在背上，尾巴也染成了蜜糖色。"),
            new Skin("fern","蕨野苔歌",2,45,"密密的蕨纹藏在深绿绒毛里，抬爪才露出白袜。"),
            new Skin("crane","丹顶云鹤",3,49,"雪绒额前一点朱红，墨黑长尾像鹤羽。"),
            new Skin("lagoon","海盐浅湾",1,51,"浅青海水漫过耳尖，还在爪腕上留下了白浪。"),
            new Skin("reef","珊瑚夕照",2,56,"暖橘珊瑚在侧腰分岔，像一座藏在海底的小花园。"),
            new Skin("whale","鲸落深蓝",3,57,"深海蓝的背上，几行银色圆点慢慢排成了星座。"),
            new Skin("nacre","月光珍珠",4,58,"轻轻偏头，珍珠色的长毛就从粉紫变成了水蓝。"),
            new Skin("melon","西瓜绵绵",0,32,"绿条纹包着红瓤色小脸，笑起来甜得冒泡。"),
            new Skin("yuzu","柚子蜜糖",0,33,"淡黄的软毛和小橘斑，像一勺刚舀起的柚子酱。"),
            new Skin("mintchip","薄荷巧脆",1,34,"冰凉的薄荷底色上，撒了大小不一的巧克力脆片。"),
            new Skin("pitaya","火龙果雪酪",2,38,"一圈玫红的绒毛，围住了黑芝麻点点的小脸。"),
            new Skin("ruby","赤焰琉璃",2,85,"酒红毛尖藏着一簇橘色火苗，睡着也亮眼。"),
            new Skin("frost","霜晶雪豹",3,86,"银蓝色的豹纹落在雪白绒毛上，尾巴像一条小雪围巾。"),
            new Skin("volta","紫电雷鸣",3,87,"紫罗兰色的眼尾，拉出一道柠黄色闪电。"),
            new Skin("circuit","银翼零号",4,88,"银灰绒毛间的青色细纹，像电路那样一段段接通。"),
        };

        internal sealed class Look
        {
            internal readonly string[] Title;
            internal readonly string Primary,Accent,Paper;
            internal readonly int Rank;
            internal Look(string names,int tier,string colors)
            {
                Title=names.Split(' ');
                string[] c=colors.Split(' ');
                Primary="#"+c[0];Accent="#"+c[1];Paper="#"+c[2];Rank=tier;
            }
        }
        internal static readonly Look[] Looks={
            // 甜味食堂
            new Look("蜂蜜早餐 黄油松饼帽 蜂巢小披肩 蜜滴方糖 蜂蜜松饼塔",0,"F9B733 AF5025 FFF0BC"),
            new Look("小笼早市 包子折边帽 竹编蒸笼扣 蒸汽包子 三鲜竹笼",0,"F3B15E AD5131 FFE1BE"),
            new Look("西瓜摊主 瓜皮遮阳帽 冰瓜三角巾 瓜籽飞片 刨冰西瓜船",0,"FA5368 228168 D3F5DD"),
            new Look("柚子果铺 青叶柚子帽 柚皮糖领巾 柚子花瓣 蜂蜜柚子罐",0,"FFC836 479658 FFF0AE"),
            new Look("薄荷苏打 薄荷双球筒 冰蓝奶油结 巧脆冰晶 薄荷高脚杯",1,"5BE2BB 603B36 C9F6E6"),
            new Look("莓果烘焙 奶油裱花帽 草莓夹心结 爱心莓果 树莓切角糕",1,"FD6783 A73747 FFD9E6"),
            new Look("深夜拉面 温泉蛋汤帽 旋纹鱼板扣 飞舞鸣门卷 豚骨面大碗",1,"FFB039 DE4D36 FFE6CA"),
            new Look("抹香咖啡 咖啡师小帽 咖啡豆领夹 流香豆子 手摇磨豆机",2,"CB794B 653847 F9DDC5"),
            new Look("果园派对 火龙果绒冠 果粒流苏领 龙果星粒 粉心水果盏",2,"F95299 5C9F43 FCD7EB"),
            new Look("甜梦城堡 糖霜高礼帽 彩糖华尔兹 彩色软糖 糖果城堡",3,"FC92C8 9264D2 FFDBF1"),
            // 森林手帐
            new Look("瓢虫菜圃 红点瓢虫帽 豆苗披巾 七星瓢虫 迷你红喷壶",0,"F65450 338B57 D7F2DC"),
            new Look("雏菊花田 雏菊花环 雏菊蝴蝶结 花瓣小雪 雏菊铁皮桶",0,"FFD245 448652 FEF0BB"),
            new Look("橡果山谷 橡果小贝帽 橡木叶结 橡果摇摆 松鼠树洞",0,"C68C4F 84402D F4DEC5"),
            new Look("竹林团子 黑耳熊猫帽 熊猫竹围脖 嫩竹笋尖 团子抱竹",1,"8CC961 334640 DBEDCD"),
            new Look("银杏书签 金扇发夹 银杏叶围领 扇叶清风 秋日标本册",1,"FFBA23 B66724 FFECBA"),
            new Look("苔藓秘境 蕨芽绒帽 露珠苔藓结 卷曲蕨芽 蕨叶生态瓶",1,"65CB85 196E65 D5F8DD"),
            new Look("小狐狸信差 狐耳邮差帽 狐狸尾巾 枫红狐火 赤狐邮筒",2,"F67E3B 893D37 FFE2C8"),
            new Look("睡莲蜗居 蜗壳小圆帽 卷壳水滴坠 螺旋水珠 背花蜗牛",2,"F99C6F 637DAD FCE0D4"),
            new Look("森林鹿鸣 苔花鹿角 鹿铃护颈 森野鹿铃 白斑小鹿",3,"CC8C4D 557043 E7EBC9"),
            new Look("鹤舞云端 丹顶羽冠 仙鹤羽披 双翼鹤影 松石丹顶鹤",4,"F05645 35556E FCE3DB"),
            // 海岛漫游
            new Look("漂流日记 纸船水手帽 蓝白漂流巾 漂流纸船 玻璃信瓶",0,"60BEE9 2D609B D7F0FF"),
            new Look("海盐灯塔 红白塔尖帽 海浪船锚扣 锚链星点 礁石灯塔",0,"F3634E 3975A3 D7EBFF"),
            new Look("寄居蟹家 小蟹钳帽 螃蟹绳结 小蟹横行 寄居蟹螺屋",0,"FF8950 B13448 FFE4D6"),
            new Look("海獭小憩 圆耳海獭帽 贝壳抱枕结 贝片浮光 海獭抱贝",1,"B77D5E 337C92 DBF3F2"),
            new Look("水母电台 流光水母伞 水母触须领 海月精灵 夜光水母灯",1,"AF89ED 347CCD E8DEFF"),
            new Look("雪原航线 企鹅绒绒帽 极地围脖 小企鹅滑行 浮冰企鹅",1,"57C0EB 233D65 D4F1FE"),
            new Look("珊瑚花园 绯红珊瑚簪 珊瑚花领 分枝珊瑚 海底珊瑚缸",2,"FF806E 388FAB FFE1DA"),
            new Look("鲸鱼邮轮 鲸尾船长帽 鲸尾领结 小鲸喷水 深蓝鲸船",2,"4584DC 273784 DCE6FF"),
            new Look("月光蚌壳 珠贝王冠 虹贝珠链 珠贝晕光 盛珠海蚌",3,"E79ADA 7667B9 F5E2FF"),
            new Look("深海巨章 深渊章鱼盔 触手小披风 八爪章鱼 章鱼藏宝箱",4,"AF62DD 443D9A EAD5FF"),
            // 城市日常
            new Look("雨巷邮局 绿檐邮帽 信封红蜡扣 飞笺传情 复古投信箱",0,"44B89A 29605F CDEFE7"),
            new Look("午睡时钟 双铃闹钟帽 时针圆领 小小闹铃 机械闹钟",0,"FF9F59 A4474D FFE8CE"),
            new Look("书房一角 翻页学士帽 纸页小领结 翻飞书签 猫爪书架",0,"669AE6 50468F DBE9FF"),
            new Look("相片冲印 镜头贝雷帽 胶片围巾 拍立得相纸 粉彩拍立得",1,"FF88A1 4364A0 FFE0E7"),
            new Look("像素游戏厅 摇杆游戏帽 十字按键结 像素小心心 双人街机",1,"835CEE 31346D E4DAFF"),
            new Look("棒球主场 球缝护耳帽 本垒勋章 红线棒球 手套与球棒",1,"ED595E 344976 FFDDDC"),
            new Look("乐团首席 小提琴礼帽 琴弦领花 金色高音谱 焦糖小提琴",2,"D08A44 7A344D FADBC5"),
            new Look("夜班列车 火车烟囱帽 怀表乘车牌 车轮滚滚 蒸汽火车头",2,"37B7AA 344866 D9F1EC"),
            new Look("霓虹机车 护目骑士盔 极速轮胎领 赛车旗影 薄荷小摩托",3,"35D9DA 8240A1 DAF3FF"),
            new Look("发条剧场 幕布绅士帽 天鹅绒幕结 舞会面具 发条小木马",4,"F65571 753A91 FFDFE5"),
            // 岁时雅集
            new Look("春风纸鸢 燕子风筝帽 纸鸢彩带结 燕子纸鸢 云纹风筝轮",0,"56C9C0 B64856 D6F2EA"),
            new Look("糯米端午 竹叶粽帽 红绳粽子坠 糯米小粽 竹篮咸蛋粽",0,"79B843 377344 DDF2CD"),
            new Look("金秋桂香 桂花团簪 桂花玉锁 丹桂飘香 金桂小陶瓮",0,"F4AC2B 75813B FFEFC5"),
            new Look("小雪围炉 毛球护耳 格子羊绒巾 暖炉火苗 红砖壁炉",1,"EA6657 723D45 FFE3D9"),
            new Look("元宵龙灯 流苏宫灯帽 灯穗如意结 走马灯火 花窗宫灯",1,"F1483F AE282E FFE3C5"),
            new Look("青瓷茶馆 青瓷盖碗帽 茶叶双鱼坠 茶杯清香 青瓷功夫茶",1,"56BCAB 2D737B D7F3EF"),
            new Look("墨香书院 白玉书生冠 墨玉书卷绳 墨滴飞白 毛笔小砚台",2,"8CAEB0 2E4359 DBE6E4"),
            new Look("锦鲤旗阵 风鲤小兜帽 鱼鳞绸领 锦色鱼旗 三色鲤鱼旗",2,"EB6648 30699C F8E7CF"),
            new Look("月宫捣药 桂枝明月冠 月牙玉兔坠 玉兔踏月 月兔药杵",3,"F8C553 6963BD F6E5C9"),
            new Look("祥云麒麟 麒麟独角冠 瑞兽金鳞甲 祥瑞云团 踏云小麒麟",4,"E2B343 1D887C FFF0C1"),
            // 星际奇旅
            new Look("云间气球 彩条飞行帽 缆绳小围领 迷你热气球 云海热气球",0,"FF855E 447DC1 FFE4CF"),
            new Look("奇妙磁场 磁铁发箍 双极磁力扣 磁极旋转 悬浮磁铁仪",0,"F05D6D 2766BF DCE4FF"),
            new Look("火星通信 卫星天线帽 太阳能领片 信号波纹 轨道小卫星",0,"8397E8 384984 DDE6FF"),
            new Look("云朵快递 飞翼护目帽 云朵邮票结 红色小飞机 双翼小飞机",1,"EC644F 53749D DAF0FF"),
            new Look("流星旅行 舷窗宇航盔 火箭推进领 星际小火箭 环月飞船",1,"56BFEF 3A418A D9E5FF"),
            new Look("熔岩熔炉 火山岩角盔 熔岩护心石 赤焰火种 岩浆小火山",1,"FF6935 97264F FFDBBA"),
            new Look("霜雪王庭 六芒冰晶冠 霜花披肩 冰晶棱花 冰雪王座",2,"8FE3FF 3E76CA D9F6FF"),
            new Look("雷霆法师 闪电魔法冠 雷电能量扣 紫电双闪 引雷水晶球",2,"AC78FF 5335B5 EBDAFF"),
            new Look("量子工厂 量子机械耳 电路芯片领 能量电池 零号机器人",3,"44E2D9 354E83 C8F7F4"),
            new Look("时空之门 沙漏星轨冠 时空宝石环 微型沙漏 星环时空门",4,"AE87FF 51369D EAE2FF"),
        };

        internal static string[] Merge(int group,string[] old)
        {
            if(old.Length!=SetStart)throw new InvalidOperationException("基础主题数量不符");
            return old.Concat(Looks.Select(x=>x.Title[group])).ToArray();
        }
        internal static bool Latest(Item item)
        {
            return item!=null&&(item.Group==0?item.Number>=SkinStart:item.Theme>=SetStart);
        }
    }
}
