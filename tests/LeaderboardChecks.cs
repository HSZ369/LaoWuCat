using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace LaoWuCat
{
    partial class Checks
    {
        internal static void LeaderboardTests()
        {
            var json=new JavaScriptSerializer();
            var legacy=json.Deserialize<PetState>("{\"Total\":42000,\"DuelWins\":7,\"Draws\":5,\"Inventory\":{\"ink\":2}}");
            legacy.Validate();
            Check(legacy.Nickname==""&&!legacy.LanEnabled&&legacy.RankPopups&&legacy.LastRankSlot==""&&
                legacy.Total==42000&&legacy.DuelWins==7&&legacy.Draws==5&&legacy.Qty("ink")==2,"old profile preserved and private");
            Check(Leaderboard.CleanName("  吴 小-猫_9·M  ")=="吴 小-猫_9·M"&&Leaderboard.CleanName("猫")=="猫"&&
                Leaderboard.CleanName("ABCDEFGHIJ12")=="ABCDEFGHIJ12","valid names and limits");
            foreach(string raw in new[]{null,""," ","_ ·-","1234567890123","a\n","\r猫","a\tb","a\0b",
                "a\u202Eb","猫\u2066","x\u200B","\uFEFF猫","猫\u00a0咪","<b>猫</b>","&猫","a|b","{猫}","猫/猫","猫\ud800"})
                Check(Leaderboard.CleanName(raw)=="","invalid nickname rejected");
            legacy.Nickname="吴\u202e猫";legacy.LanEnabled=true;legacy.LastRankSlot="2025-02-29 12:00";
            legacy.Validate();
            Check(legacy.Nickname==""&&!legacy.LanEnabled&&legacy.LastRankSlot=="","invalid profile cannot share");

            var monday=new DateTime(2024,12,30);
            var sunday=monday.AddDays(6);
            var s=new PetState{Nickname="小吴",Skin="lihua",Total=4000,Day=PetState.Key(sunday),Today=70};
            for(int i=-1;i<=7;i++)s.Days[PetState.Key(monday.AddDays(i))]=i<0||i==7?900:10*(i+1);
            s.Days[s.Day]=3;
            var one=Leaderboard.Local(s,"local",660,true,sunday.AddHours(23));
            Check(one.Day=="2025-01-05"&&one.Today==70&&one.Week==280&&one.Total==4000&&one.Power==660&&one.Busy&&
                one.Skin=="lihua"&&one.Id=="local"&&one.Name=="小吴","Monday to Sunday across years and accurate live count");
            var next=Leaderboard.Local(s,"local",660,false,sunday.AddDays(1));
            Check(next.Today==900&&next.Week==900&&s.Day==one.Day&&s.Today==70&&s.Days[s.Day]==3,"Monday reset without mutating live state");
            next=Leaderboard.Local(s,"local",660,false,sunday.AddDays(2));
            Check(next.Today==0&&next.Week==900,"midnight before the first press");
            s.Days[PetState.Key(monday)]=long.MaxValue;s.Today=long.MaxValue;s.Total=long.MaxValue;
            next=Leaderboard.Local(s,"local",100,false,sunday);
            Check(next.Total==PetState.MaxTotal&&next.Today==next.Total&&next.Week==next.Total,"profile outliers do not overflow");
            s.Days=null;s.Today=-1;s.Skin="h1";
            next=Leaderboard.Local(s,"local",100,false,sunday);
            Check(next.Today==0&&next.Week==0&&next.Skin=="orange","missing history and invalid outfit");

            var a=new LanPlayer{Id="a",Name="同名",Day=one.Day,Today=70,Week=240,Total=4400};
            var b=new LanPlayer{Id="b",Name="同名",Day=one.Day,Today=70,Week=260,Total=4300};
            var c=new LanPlayer{Id="c",Name="Cat",Day=one.Day,Today=4,Week=350,Total=4100};
            var late=new LanPlayer{Id="d",Name="早一天",Day="2025-01-04",Today=800,Week=800,Total=4500};
            var early=new LanPlayer{Id="e",Name="晚一天",Day="2025-01-06",Today=900,Week=900,Total=4600};
            var invalid=new LanPlayer{Id="x",Name="坏值",Day=one.Day,Today=400,Week=300,Total=9999};
            var group=new[]{one,c,b,a,null,a,late,early,invalid};
            var rows=Leaderboard.Sort(group,0,sunday);
            Check(rows.Length==4&&rows[0].Player==a&&rows[1].Player==b&&rows[2].Player==one&&rows[3].Player==c&&
                rows.Select(r=>r.Place).SequenceEqual(new[]{1,1,1,4})&&rows[0].Count==70,"ties, duplicate ids and mismatched dates");
            Check(Leaderboard.Sort(group.Reverse(),0,sunday).Select(r=>r.Player).SequenceEqual(rows.Select(r=>r.Player)),"stable tie order");
            rows=Leaderboard.Sort(group,1,sunday);
            Check(rows.Length==4&&rows[0].Player==c&&rows[0].Count==350&&rows[1].Player==one&&rows[2].Player==b,"weekly order");
            rows=Leaderboard.Sort(group,2,sunday);
            Check(rows.Length==6&&rows[0].Player==early&&rows[1].Player==late&&rows[5].Count==4000,"lifetime independent of clock");
            Check(Leaderboard.Sort(new LanPlayer[0],0,sunday).Length==0,"empty lobby");

            var state=new PetState{Nickname="玩家"};
            var morning=monday.AddHours(9).AddMinutes(30);
            Check(!Leaderboard.ClaimReminder(state,morning)&&state.LastRankSlot=="","LAN off");
            state.LanEnabled=true;state.RankPopups=false;
            Check(!Leaderboard.ClaimReminder(state,morning)&&state.LastRankSlot=="","popups off");
            state.RankPopups=true;
            foreach(int start in new[]{570,720,1105}){
                var at=monday.AddMinutes(start);
                Check(!Leaderboard.ClaimReminder(state,at.AddTicks(-1))&&Leaderboard.ClaimReminder(state,at),"exact reminder time");
                state=json.Deserialize<PetState>(json.Serialize(state));state.Validate();
                Check(state.LanEnabled&&state.RankPopups&&state.Nickname=="玩家"&&!Leaderboard.ClaimReminder(state,at.AddMinutes(2)),
                    "restart does not repeat a slot");
                Check(Leaderboard.ClaimReminder(new PetState{LanEnabled=true},at.AddMinutes(5).AddTicks(-1))&&
                    !Leaderboard.ClaimReminder(new PetState{LanEnabled=true},at.AddMinutes(5)),"wake-up cutoff");
            }
            Check(!Leaderboard.ClaimReminder(state,morning)&&Leaderboard.ClaimReminder(state,morning.AddDays(1)),
                "clock rollback and next day");
            state=new PetState{LanEnabled=true};
            Check(!Leaderboard.ClaimReminder(state,monday.AddHours(17))&&!Leaderboard.ClaimReminder(state,monday.AddMinutes(1110))&&
                !Leaderboard.ClaimReminder(state,monday.AddHours(23))&&state.LastRankSlot=="","no backlog at 18:30 or later");
            int claims=0;
            Parallel.For(0,32,i=>{if(Leaderboard.ClaimReminder(state,morning))Interlocked.Increment(ref claims);});
            Check(claims==1,"only one timer wins the slot");
            Console.WriteLine("PASS nickname migration, aggregate LAN ranks, week rollover and local reminders");
        }
    }
}
