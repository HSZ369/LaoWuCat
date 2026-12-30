using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Win32;
using System.Globalization;

namespace LaoWuCat
{
    public class Outfit
    {
        public string Skin="orange", Hat="", Neck="", Effect="", Prop="";
        public string Get(int group){return group==0?Skin:group==1?Hat:group==2?Neck:group==3?Effect:Prop;}
        public void Set(int group,string id)
        {
            if(group==0) Skin=id;else if(group==1) Hat=id;else if(group==2) Neck=id;else if(group==3) Effect=id;else Prop=id;
        }
        public void Assign(Outfit other)
        {
            Skin=other.Skin;Hat=other.Hat;Neck=other.Neck;Effect=other.Effect;Prop=other.Prop;
        }
        public Outfit Copy(){var o=new Outfit();o.Assign(this);return o;}
        public void ValidateOutfit(PetState owner)
        {
            for(int i=0;i<5;i++){
                var it=Catalog.Find(Get(i));
                if(it==null || it.Group!=i || !owner.Owns(it)) Set(i,i==0?"orange":"");
            }
        }
    }
    // CardNet remains the single, backwards-compatible wallet balance offset.
    // These subtotals classify activity only. They are never added a second time.
    public sealed class PlayReceipt
    {
        public string Id,Note;
        public int Kind,Cost;
        public long Returned,When;
    }
    public sealed class PlayBook
    {
        internal const int MaxStake=5000000;
        internal const long MaxReturn=2000L*MaxStake;
        public long Reels,Races;
        public string ReelsState="",RacesState="";
        public List<PlayReceipt> Recent=new List<PlayReceipt>();
        public string Orchard="",EndlessBoard="";
        public long EndlessDone,EndlessScore;
        public int EndlessChain;
        public int[] Stars=new int[72],Scores=new int[72];
        public string DailyDate="",DailyBoard="",LastBloom="";
        public int DailyStars,DailyScore,Streak;
        public bool FastDrops,Sound;
        static int[] Sized(int[] src,int max)
        {
            if(src==null)src=new int[72];
            if(src.Length!=72)Array.Resize(ref src,72);
            for(int i=0;i<72;i++)src[i]=Math.Max(0,Math.Min(max,src[i]));
            return src;
        }
        static string Clean(string value,int limit){return value!=null&&value.Length<=limit?value:"";}
        internal void Validate()
        {
            Reels=Math.Max(-40*PetState.MaxTotal,Math.Min(40*PetState.MaxTotal,Reels));
            Races=Math.Max(-40*PetState.MaxTotal,Math.Min(40*PetState.MaxTotal,Races));
            if(Recent==null)Recent=new List<PlayReceipt>();
            Recent=Recent.Where(r=>r!=null&&r.Kind>=0&&r.Kind<=1&&r.Cost>=0&&r.Cost<=MaxStake&&
                r.Returned>=0&&r.Returned<=MaxReturn&&r.Note!=null&&r.Note.Length<=60&&
                r.Id!=null&&r.Id.Length==32&&r.When>0&&r.When<DateTime.MaxValue.Ticks).Take(24).ToList();
            ReelsState=Clean(ReelsState,16384);RacesState=Clean(RacesState,16384);
            Orchard=Clean(Orchard,65536);DailyBoard=Clean(DailyBoard,65536);
            Stars=Sized(Stars,3);Scores=Sized(Scores,99999999);
            EndlessBoard=Clean(EndlessBoard,65536);
            EndlessDone=Math.Max(0,EndlessDone);EndlessScore=Math.Max(0,EndlessScore);
            EndlessChain=Math.Max(0,Math.Min(48,EndlessChain));
            DailyDate=Clean(DailyDate,10);LastBloom=Clean(LastBloom,10);
            DailyScore=Math.Max(0,Math.Min(99999999,DailyScore));DailyStars=Math.Max(0,Math.Min(3,DailyStars));
            Streak=Math.Min(99999,Math.Max(0,Streak));
        }
        internal PlayBook Copy()
        {
            var next=(PlayBook)MemberwiseClone();
            next.Stars=(int[])Stars.Clone();next.Scores=(int[])Scores.Clone();
            next.Recent=new List<PlayReceipt>(Recent);
            return next;
        }
        internal bool UnlockedEndless {get{return Stars.Length==72&&Stars.All(v=>v>0);}}
        internal int Available {get{
            int k=0;while(k<Stars.Length&&Stars[k]>0)k++;
            return Math.Min(Stars.Length,k+1);
        }}
    }
    public sealed class PetState:Outfit
    {
        public int Love,Gifts,Gift,Size=180;
        [ScriptIgnore]public double X=double.NaN,Y=double.NaN;
        public double? Left,Top,PanelX,PanelY;
        public bool Muted,Stay,Paused,ShowCounter=true,OnTop=true,Hidden,Mini;
        public long Total,Today;
        // CardAdjustment classifies historical adjustments already included
        // in CardNet. Each update credit is accounted for once, separately.
        public long CardNet,CardFees;
        public long CardAdjustment;
        public PlayBook Play=new PlayBook();
        public const long CardGift842Amount=5000000,CardGift851Amount=3000000;
        public const int CardCoinsPerKey=20;
        // Historical keys are already worth one coin. Accrue the extra
        // nineteen only for new presses, without touching the total counter.
        public long CardTypingBonus;
        internal long CardKeyIncome {get{return Total+CardTypingBonus;}}
        public bool CardGift842,CardGift842Seen;
        bool? cardGift842Processed;
        // A new state serializes as ineligible, even if saved before startup
        // completes. Only a successful profile load can recognize an old save.
        public bool CardGift842Processed {
            get{return cardGift842Processed??true;}
            set{cardGift842Processed=value;}
        }
        internal void RestoreCardGift842Status()
        {
            CardGift842Processed=CardGift842||cardGift842Processed==true;
        }
        internal long CardGift842Value {get{return CardGift842?CardGift842Amount:0;}}
        public bool CardGift851,CardGift851Seen;
        bool? cardGift851Processed;
        // Only an existing, successfully loaded JSON profile can qualify.
        // The missing field is different from the ineligible default stored by
        // a clean 8.5.1 install, including a first save made before Host.Start.
        public bool CardGift851Processed {
            get{return cardGift851Processed??true;}
            set{cardGift851Processed=value;}
        }
        internal void RestoreCardGift851Status()
        {
            CardGift851Processed=CardGift851||cardGift851Processed==true;
        }
        internal long CardGift851Value {get{return CardGift851?CardGift851Amount:0;}}
        internal long CardGiftValue {get{return CardGift842Value+CardGift851Value;}}
        public int CardRounds,CardWins;
        public string LastCardRound="";
        [ScriptIgnore] public long CardCoins {get{return Math.Max(0,CardKeyIncome+CardNet+CardGiftValue);}}
        internal bool RecordCards(string id,long change,long risk,int fee=0,int texasSeats=0,int openUnit=0)
        {
            bool open=openUnit!=0;
            if(open&&(!CardRules.Fits(8,openUnit,3,risk)||fee!=CardRules.Fee(openUnit)||texasSeats!=0||change>risk))return false;
            Guid g;
            if(!Guid.TryParseExact(id,"N",out g)||id==LastCardRound||risk<1||!open&&risk>CardRules.MaxStake||
               fee<0||fee>CardRules.TopUnit/2||change< -risk||
               texasSeats!=0&&(texasSeats<CardRules.Min(2)||texasSeats>CardRules.Max(2))||
               !open&&change>(texasSeats==0?3L*CardRules.MaxStake:(texasSeats-1)*risk)||
               CardCoins<risk+fee||CardNet+change-fee>MaxTotal)return false;
            LastCardRound=id;CardNet+=change-fee;
            CardFees=Math.Min(10*MaxTotal,CardFees+fee);
            if(CardRounds<Int32.MaxValue)CardRounds++;
            if(change>0&&CardWins<CardRounds)CardWins++;
            return true;
        }
        public bool AutoCheck=true,NewsAlert=true,UnlockAlert=true;
        public string Day="",LastNotice="",LastRelease="";
        public string Nickname="",LastRankSlot="";
        public bool LanEnabled,RankPopups=true;
        public bool ChatPopups=true,ChatPreview;
        [ScriptIgnore]internal int UnreadChatCount;
        public Dictionary<string,long> Days=new Dictionary<string,long>();
        public List<Outfit> Looks=new List<Outfit>();
        public List<string> NewItems=new List<string>{"lihua","round"};
        // The receipt survives wardrobe badge dismissal and consumption of duplicates.
        public string[] Compensation832Ids;
        public bool Compensation832Seen;
        public string AnnouncedNotice="",AnnouncedRelease="";
        public long NextUpdateReminderUtc;
        public Dictionary<string,int> Inventory=new Dictionary<string,int>{{"orange",1},{"blue",1},{"lihua",1},{"round",1}};
        public List<string> Recent=new List<string>();
        public int Draws,Pity;
        // Only completed LAN matches count. Never persist a peer, address or invite.
        public int DuelWins,DuelLosses;
        public int RpsWins,RpsLosses,RpsDraws;
        internal void RecordRps(int outcome)
        {
            if(outcome>0){if(RpsWins<int.MaxValue)RpsWins++;}
            else if(outcome<0){if(RpsLosses<int.MaxValue)RpsLosses++;}
            else if(RpsDraws<int.MaxValue)RpsDraws++;
        }
        internal void RecordDuel(bool won)
        {
            if(won){if(DuelWins<Int32.MaxValue)DuelWins++;}
            else if(DuelLosses<Int32.MaxValue)DuelLosses++;
        }
        public const int TicketCost=100,StartingTickets=3;
        const int PriorTicketCost=1000;
        internal const long MaxTotal=999999999999L;
        // 8.0.2 through 8.2.0 counted one ticket per thousand. They
        // recorded a credit for tickets earned before that rule existed.
        long? ticketCredit,priorTicketGap;
        public long LegacyTicketCredit {
            get {return ticketCredit??0;}
            set {ticketCredit=Math.Max(0,Math.Min(value,MaxTotal/TicketCost));}
        }
        // Missing only on old saves. New profiles always serialize zero.
        public long PriorTicketGap {
            get {return priorTicketGap??0;}
            set {priorTicketGap=Math.Max(0,Math.Min(value,MaxTotal/TicketCost));}
        }
        internal void PreserveOldTickets()
        {
            if(priorTicketGap.HasValue)return;
            // Freeze the difference for completed thousands only. The partial
            // thousand earns one ticket per hundred, excluding any hundreds
            // already rewarded under 8.0.1. Direct 8.0.1 saves need no change.
            long gap=Total/PriorTicketCost*(PriorTicketCost/TicketCost-1);
            PriorTicketGap=ticketCredit.HasValue?gap-LegacyTicketCredit:0;
        }
        internal long TicketProgress {get{return Total%TicketCost;}}
        internal long UntilTicket {get{return TicketCost-TicketProgress;}}
        // Draws counts tickets spent from the original typing balance.
        // A grant is a separate unspent balance, never part of LAN or key totals.
        public int BonusTickets;
        [ScriptIgnore] public long Tickets {
            get{return Math.Max(0,StartingTickets+Total/TicketCost-PriorTicketGap-Draws)+Math.Max(0,BonusTickets);}
        }
        internal void SpendTicket()
        {
            if(BonusTickets>0)BonusTickets--;
            else Draws++;
        }
        public int Qty(string id){int n;return id!=null && Inventory.TryGetValue(id,out n)?Math.Max(0,n):0;}
        public bool HasGift(int n){return n>=0&&n<Catalog.Gifts.Length&&((n<4&&(Gifts&(1<<n))!=0)||Total>=Catalog.Gifts[n].At);}
        public int GiftCount(){return Catalog.Gifts.Count(g=>HasGift(g.Number));}
        internal bool Owns(Item i){return i!=null&&(i.Group==5?HasGift(i.Number):Qty(i.Id)>0);}
        internal void Give(Item i)
        {
            if(!Owns(i)) NewItems.Add(i.Id);
            Inventory[i.Id]=Qty(i.Id)+1;
            Recent.Insert(0,i.Id);if(Recent.Count>30)Recent.RemoveRange(30,Recent.Count-30);
        }

        public static string Key(DateTime day){return day.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);}
        public bool RollDay(DateTime now)
        {
            string key=Key(now);
            if(key==Day)return false;
            if(!string.IsNullOrEmpty(Day)) Days[Day]=Today;
            long val;
            Day=key;Today=Days.TryGetValue(Day,out val)?Math.Max(0,val):0;
            Days[Day]=Today;
            return true;
        }
        internal Item Press(DateTime now)
        {
            RollDay(now);
            if(Total>=MaxTotal)return null;
            Today++;Total++; Days[Day]=Today;
            CardTypingBonus+=CardCoinsPerKey-1;
            Item item;
            if(!Catalog.At.TryGetValue(Total,out item))return null;
            if(item.Number<4&&(Gifts&(1<<item.Number))!=0)return null;
            NewItems.Add(item.Id);
            return item;
        }
        public void Validate()
        {
            Nickname=Leaderboard.CleanName(Nickname);
            if(Nickname.Length==0)LanEnabled=false;
            LastRankSlot=Leaderboard.CleanSlot(LastRankSlot);
            DuelWins=Math.Max(0,DuelWins);DuelLosses=Math.Max(0,DuelLosses);
            RpsWins=Math.Max(0,RpsWins);RpsLosses=Math.Max(0,RpsLosses);RpsDraws=Math.Max(0,RpsDraws);
            Size=Math.Max(72,Math.Min(480,Size));Love=Math.Max(0,Math.Min(100,Love));Gifts &=15;Gift=Math.Max(0,Math.Min(35,Gift));
            Total=Math.Max(0,Math.Min(MaxTotal,Total));
            CardTypingBonus=Math.Max(0,Math.Min((CardCoinsPerKey-1)*Total,CardTypingBonus));
            CardNet=Math.Max(-CardKeyIncome-CardGiftValue,Math.Min(MaxTotal,CardNet));
            CardAdjustment=Math.Max(-MaxTotal,Math.Min(MaxTotal,CardAdjustment));
            if(Play==null)Play=new PlayBook();
            Play.Validate();
            CardFees=Math.Max(0,Math.Min(10*MaxTotal,CardFees));
            CardRounds=Math.Max(0,CardRounds);CardWins=Math.Max(0,Math.Min(CardRounds,CardWins));
            if(LastCardRound==null||LastCardRound.Length!=32)LastCardRound="";
            Today=Math.Max(0,Math.Min(Total,Today));
            X=Left??double.NaN;Y=Top??double.NaN;
            if(Days==null) Days=new Dictionary<string,long>();
            if(NewItems==null) NewItems=new List<string>();
            if(Looks==null) Looks=new List<Outfit>();
            Looks=Looks.Where(x=>x!=null).Take(6).ToList();
            if(Inventory==null)Inventory=new Dictionary<string,int>();
            Inventory["orange"]=Math.Max(1,Qty("orange"));Inventory["blue"]=Math.Max(1,Qty("blue"));
            // Every profile gets one Li Hua. Preserve all duplicate copies and do
            // not add a draw, change the pity counter or switch the equipped pet.
            if(Qty("lihua")==0){
                Inventory["lihua"]=1;
                if(!NewItems.Contains("lihua"))NewItems.Add("lihua");
            }
            if(Qty("round")==0){
                Inventory["round"]=1;
                if(!NewItems.Contains("round"))NewItems.Add("round");
            }
            if(Recent==null)Recent=new List<string>();
            Recent.RemoveAll(id=>Catalog.Find(id)==null);
            Pity=Math.Max(0,Math.Min(Pity,9));Draws=Math.Max(Draws,0);
            BonusTickets=Math.Max(0,BonusTickets);
            foreach(var outfit in Looks) outfit.ValidateOutfit(this);
            ValidateOutfit(this);RollDay(DateTime.Today);
        }
    }

    internal class Item
    {
        public readonly int Group,Number;
        public readonly string Id,Name;
        public readonly bool IsNewCat,IsNew;
        public readonly int Theme;
        readonly int fixedTier;
        public long At;
        public int Rank
        {
            get{
                if(Group==0||Theme>=0) return fixedTier;
                if(Group==5)return Number<10?0:Number<19?1:Number<26?2:Number<32?3:4;
                int x=(Number*11+Group*3)%29;
                return x<10?0:x<18?1:x<24?2:x<27?3:4;
            }
        }
        public bool IsFreeSkin {get{return Group==0&&Id=="round";}}
        public string Tier {get{return Tiers[Rank];}}
        public static readonly string[] Tiers={"普通","优良","稀有","史诗","传说"};
        public static readonly string[] Inks={"#536761","#197156","#2264AC","#794BB1","#AB550F"};
        public static readonly string[] Wash={"#EDF2EE","#DBF5E5","#E1F0FE","#F2E6FF","#FFF0CB"};
        public Item(int group,int n,string id,string name,long at,int tier=0,bool added=false,int theme=-1){
            Group=group;Number=n;Id=id;Name=name;At=at;fixedTier=tier;Theme=theme;IsNew=theme>=0;IsNewCat=group==0&&added;
        }
        public static readonly string[] Groups={"猫咪","头饰","领饰","特效","摆件","礼物"};
    }
    internal static class Catalog
    {
        public static readonly Item[] Gifts,Pool,Cats,DrawCats,AddedCats,RecentCats;
        public static readonly string[] Themes=Season833.Merge(0,"抹茶茶会 侦探事务所 橘子汽水 雨天漫步 江南荷塘 沙滩假期 小小画家 糖炒栗子 地铁旅行 水蜜桃园 松林露营 玫瑰花店 红枫剑客 珊瑚潜航 芋泥奶茶 小小消防员 月兔灯会 黑胶舞曲 雪山滑雪 熊猫麻将 蓝莓魔药 银翼骑士 敦煌飞天 蒸汽工坊 云端天使 红绸花轿 水晶棋局 星云观测 龙宫夜宴 凤凰日出".Split(' '));
        public static readonly Item[][] Sets=Themes.Select(t=>new Item[4]).ToArray();
        public static readonly List<Item> All=new List<Item>();
        public static readonly Dictionary<long,Item> At=new Dictionary<long,Item>();
        public static readonly Dictionary<string,Item> Map=new Dictionary<string,Item>();
        static void Add(int group,string prefix,string names,string[] themed=null)
        {
            int n=0;
            foreach(var name in names.Split(' ')) {
                var it=new Item(group,n,prefix+n,name,0);All.Add(it);Map.Add(it.Id,it);n++;
            }
            if(themed==null)return;
            themed=Season833.Merge(group,themed);
            if(themed.Length!=Themes.Length)throw new InvalidOperationException("套装数量不一致");
            // Append per category so an 8.0.3 save always resolves the same IDs.
            // All four pieces of a set share a tier but are collected individually.
            for(int t=0;t<themed.Length;t++,n++){
                int tier=t>=Season833.SetStart?Season833.Looks[t-Season833.SetStart].Rank:
                    t<10?0:t<18?1:t<24?2:t<28?3:4;
                var it=new Item(group,n,prefix+n,themed[t],0,tier,false,t);
                All.Add(it);Map.Add(it.Id,it);Sets[t][group-1]=it;
            }
        }
        static void AddCat(string id,string name,int tier,bool added=false)
        {
            var it=new Item(0,All.Count,id,name,0,tier,added);
            All.Add(it);Map.Add(id,it);
        }
        static Catalog()
        {
            // IDs, ordering and tiers of the original collection are stable.
            AddCat("orange","经典橘猫",0);
            AddCat("blue","英短蓝猫",0);
            AddCat("cow","奶牛猫",0);
            AddCat("rag","布偶猫",0);
            AddCat("calico","三花猫",0);
            AddCat("siam","暹罗猫",1);
            AddCat("black","孟买黑猫",1);
            AddCat("snow","雪白安哥拉",1);
            AddCat("silver","美短银虎斑",1);
            AddCat("gold","金渐层",2);
            AddCat("forest","缅因猫",2);
            AddCat("cream","奶油矮脚",2);
            AddCat("leopard","孟加拉豹猫",3);
            AddCat("cocoa","玳瑁波斯",3);
            AddCat("elf","斯芬克斯",3);
            AddCat("smoke","挪威森林",4);
            AddCat("red","阿比西尼亚",4);
            AddCat("lihua","中华狸花",0);
            AddCat("havana","哈瓦那棕猫",0);
            AddCat("van","土耳其梵猫",1);
            AddCat("snowshoe","雪鞋猫",1);
            AddCat("devon","德文卷毛猫",2);
            AddCat("mau","埃及猫",2);
            AddCat("exotic","异国短毛猫",2);
            AddCat("bobtail","日本短尾猫",3);
            AddCat("chinchilla","银白金吉拉",3);
            AddCat("sakura","樱花奶芙",3);
            AddCat("aurora","极光雪狐",4);
            AddCat("koi","锦鲤招财猫",4);
            AddCat("galaxy","星河夜梦",4);
            // These three series are appended so all 8.0.5 IDs and copies survive.
            AddCat("apricot","蜜杏橘白",0,true);
            AddCat("tux","乌云踏雪",0,true);
            AddCat("curl","美国卷耳猫",1,true);
            AddCat("selkirk","塞尔凯克",1,true);
            AddCat("matcha","抹茶白玉",2,true);
            AddCat("taro","香芋奶盖",2,true);
            AddCat("berry","蓝莓冻芝",3,true);
            AddCat("pudding","焦糖布丁",2,true);
            AddCat("qinghua","青花瓷韵",3,true);
            AddCat("maple","丹枫流火",3,true);
            AddCat("ink","水墨山岚",4,true);
            AddCat("sun","金乌曜夜",4,true);
            // Gifted to every profile. No lottery probability or fusion cost.
            AddCat("round","圆头耄耋",0);
            if(All.Count!=Season833.SkinStart)throw new InvalidOperationException("基础猫咪数量不符");
            foreach(var skin in Season833.Skins)AddCat(skin.Id,skin.Name,skin.Rank,true);
            Add(1,"h","小豆芽 小王冠 奶油吐司 小黄鸭 草莓贝雷 小熊耳朵 魔法帽 红丝绒结 日式布丁 独角兽 派对帽 海盗船长 粉兔耳 三色团子 荷包蛋 绅士礼帽 圣诞帽 小青蛙 不倒橘子 棒球帽 红蘑菇 天使光圈 竹蜻蜓 恶魔角 睡眠帽 小飞碟 樱花发簪 牛仔帽 "+
                "竹编斗笠 云朵厨师帽 飞行护目镜 珊瑚鹿角 醒狮帽 奶酪鼠帽 深海水母 果冻章鱼 蜜蜂触角 冰晶皇冠 向日葵草帽 糖果风车 摇滚耳机 云端飞艇 福气锦鲤 泡泡浴帽 白鸽信使 月桂花环",Art.HatDrop804.Names);
            Add(2,"n","樱桃领结 金铃铛 蓝色方巾 海军领 薄荷蝴蝶结 小领带 珍珠项链 三角饭团 幸运四叶草 围巾 星星吊坠 红心吊牌 小鱼干 南瓜铃 彩虹结 柠檬片 可颂面包 蓝宝石 小相机 雪人吊坠 熊猫徽章 太阳花 "+
                "樱桃双果 月牙宝石 彩釉风铃 奶酪徽章 翡翠平安扣 珍珠贝壳 珐琅蝴蝶 蜜蜂胸针 柿柿如意 小熊饼干 猫爪奖牌 学院领结 星际领巾 草莓围兜 冰雪毛领 黑白琴键 猫眼怀表 如意盘扣",Art.CollarDrop804.Names);
            Add(3,"e","碎金星光 粉色心动 轻盈泡泡 春日樱花 音乐精灵 踏雪寻梅 萤火虫 小脚印 幸运草 童话彩虹 纸飞机 月夜星辰 枫叶纷飞 汽水柠檬 派对彩纸 熔岩火苗 漂浮水滴 围绕行星 雨后云朵 金币雨 萝卜花园 蝴蝶来信 "+
                "彗星长尾 海盐浪花 锦鲤游光 风中羽毛 紫晶棱镜 银杏落叶 烟花绽放 夏日风铃 极光丝带 草莓旋糖 闪电脉冲 浮空水母",Art.EffectDrop804.Names);
            Add(4,"p",String.Join(" ",Art.PropNames),Art.PropDrop804.Names);
            Cats=All.Where(x=>x.Group==0).ToArray();
            AddedCats=Cats.Where(x=>x.IsNewCat).ToArray();
            DrawCats=Cats.Where(x=>!x.IsFreeSkin).ToArray();
            RecentCats=AddedCats.Concat(Cats.Where(x=>x.IsFreeSkin)).ToArray();
            Pool=All.Where(x=>!x.IsFreeSkin).ToArray();
            Add(5,"g",String.Join(" ",Art.GiftNames));
            Gifts=All.Where(x=>x.Group==5).ToArray();
            long[] gate={10,40,90,150,220,300,400,550,750,1000,1250,1500,1800,2100,2500,3000,3600,4200,5000,6000,7000,8500,10000,12000,14500,17000,20000,24000,28000,33000,39000,46000,54000,63000,73000,85000};
            for(int i=0;i<Gifts.Length;i++){Gifts[i].At=gate[i];At.Add(gate[i],Gifts[i]);}
        }
        public static Item Find(string id){Item it;return id!=null&&Map.TryGetValue(id,out it)?it:null;}
        public static Item Next(long total){return All.Where(i=>i.At>total).OrderBy(i=>i.At).FirstOrDefault();}
        public static string NameOf(string id){var v=Find(id);return v==null?"无":v.Name;}
    }

    internal class Profile
    {
        readonly string dir,file;
        bool loadedBackup;
        PetState gift842Candidate,gift851Candidate;
        public bool Failed;
        public string DirectoryPath {get{return dir;}}
        public Profile(string root)
        {
            dir=root; file=Path.Combine(dir,"home-v8.json");
        }
        public PetState Load()
        {
            loadedBackup=false;
            gift842Candidate=gift851Candidate=null;
            foreach(string candidate in new[]{file,file+".bak"}){
                try{
                    if(!File.Exists(candidate))continue;
                    var data=new JavaScriptSerializer().Deserialize<PetState>(File.ReadAllText(candidate,Encoding.UTF8));
                    data.Validate();
                    data.PreserveOldTickets();
                    data.RestoreCardGift842Status();
                    if(!data.CardGift842Processed)gift842Candidate=data;
                    data.RestoreCardGift851Status();
                    if(!data.CardGift851Processed)gift851Candidate=data;
                    loadedBackup=candidate!=file;
                    return data;
                }catch(Exception){}
            }
            var s=new PetState();
            try{
                var old=Path.Combine(dir,"friend.txt");
                if(File.Exists(old)){
                    var lines=File.ReadAllLines(old);
                    if(lines.Length>0) int.TryParse(lines[0],out s.Love);
                    if(lines.Length>1) int.TryParse(lines[1],out s.Gifts);
                }
            }catch(IOException){}catch(UnauthorizedAccessException){}
            s.Validate();return s;
        }
        internal bool ApplyCardGift842(PetState state)
        {
            if(state==null||state!=gift842Candidate||state.CardGift842Processed||state.CardGift842)return false;
            bool seen=state.CardGift842Seen;
            state.CardGift842=state.CardGift842Processed=true;
            state.CardGift842Seen=false;
            if(!Save(state)){
                state.CardGift842=state.CardGift842Processed=false;
                state.CardGift842Seen=seen;
                return false;
            }
            gift842Candidate=null;
            // The first atomic replacement is the commit. Rotate its receipt
            // into the recovery copy too. A failed mirror cannot undo the commit.
            Save(state);
            return true;
        }
        internal bool ApplyCardGift851(PetState state)
        {
            if(state==null||state!=gift851Candidate||state.CardGift851Processed||state.CardGift851)return false;
            bool seen=state.CardGift851Seen;
            state.CardGift851=state.CardGift851Processed=true;
            state.CardGift851Seen=false;
            if(!Save(state)){
                state.CardGift851=state.CardGift851Processed=false;
                state.CardGift851Seen=seen;
                return false;
            }
            gift851Candidate=null;
            // A committed credit and its receipt are the same atomic save.
            // Rotate both together so recovering a profile preserves the grant.
            Save(state);
            return true;
        }
        public bool Save(PetState s)
        {
            try{
                s.Left=double.IsNaN(s.X)?(double?)null:s.X;
                s.Top=double.IsNaN(s.Y)?(double?)null:s.Y;
                Directory.CreateDirectory(dir);
                var json=new JavaScriptSerializer().Serialize(s);
                string staging=file+".new";
                File.WriteAllText(staging,json,new UTF8Encoding(false));
                // The unread receipt may exist only in the recovery copy. Never
                // rotate a corrupt main file over that copy on the first repair.
                if(File.Exists(file)) File.Replace(staging,file,loadedBackup?null:file+".bak",true); else File.Move(staging,file);
                loadedBackup=false;Failed=false;return true;
            }catch(Exception){Failed=true;return false;}
        }
    }

    internal static class Logon
    {
        const string Key=@"Software\Microsoft\Windows\CurrentVersion\Run";
        public const string Name="LaoWuCat";
        public static string Command {get{return "\""+System.Reflection.Assembly.GetExecutingAssembly().Location+"\" --startup";}}
        public static bool Enabled
        {
            get {try{ using(var reg=Registry.CurrentUser.OpenSubKey(Key))return reg!=null&&string.Equals(Convert.ToString(reg.GetValue(Name)),Command,StringComparison.OrdinalIgnoreCase); }catch(Exception){return false;}}
        }
        public static void Toggle(bool on)
        {
            using(var reg=Registry.CurrentUser.CreateSubKey(Key)){
                if(on) reg.SetValue(Name,Command,RegistryValueKind.String);
                else if(Enabled) reg.DeleteValue(Name,false);
            }
            if(Enabled!=on) throw new IOException("系统未保存自启动设置，请检查启动应用权限。");
        }
    }
}
