using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LaoWuCat
{
    // Only aggregate counts leave this computer. Day anchors both short periods.
    internal sealed class LanPlayer
    {
        internal string Id,Name,Skin,Day;
        internal long Today,Week,Total;
        internal int Power;
        internal bool Busy;
    }

    internal sealed class RankRow
    {
        internal LanPlayer Player;
        internal int Place;
        internal long Count;
    }

    internal static class Leaderboard
    {
        internal static string CleanName(string raw)
        {
            if(string.IsNullOrEmpty(raw))return "";
            // Trim only plain spaces. Tabs, line breaks and directional controls
            // must invalidate the entire name even at either edge.
            string name=raw.Trim(' ');
            if(name.Length==0||name.Length>12)return "";
            bool hasText=false;
            foreach(char c in name){
                if((c>='一'&&c<='\u9fff')||(c>='A'&&c<='Z')||
                    (c>='a'&&c<='z')||(c>='0'&&c<='9'))hasText=true;
                else if(c!=' '&&c!='-'&&c!='_'&&c!='·')return "";
            }
            return hasText?name:"";
        }

        internal static LanPlayer Local(PetState s,string id,int power,bool busy,DateTime now)
        {
            long total=Math.Max(0,Math.Min(PetState.MaxTotal,s.Total)),today=0,week=0;
            int elapsed=((int)now.DayOfWeek+6)%7;
            // A snapshot can run before the midnight timer. Read each actual
            // calendar day once without moving the profile's active counter.
            for(int i=0;i<=elapsed;i++){
                string key=PetState.Key(now.AddDays(-i));
                long count=0;
                if(key==s.Day)count=s.Today;
                else if(s.Days!=null)s.Days.TryGetValue(key,out count);
                count=Math.Max(0,Math.Min(total,count));
                if(i==0)today=count;
                week=Math.Min(total,week+count);
            }
            var cat=Catalog.Find(s.Skin);
            return new LanPlayer{
                Id=id,Name=CleanName(s.Nickname),Skin=cat!=null&&cat.Group==0?s.Skin:"orange",
                Day=PetState.Key(now),Today=today,Week=week,Total=total,Power=power,Busy=busy
            };
        }

        internal static RankRow[] Sort(IEnumerable<LanPlayer> players,int tab,DateTime now)
        {
            if(tab<0||tab>2)throw new ArgumentOutOfRangeException("tab");
            string day=PetState.Key(now);
            var unique=new Dictionary<string,LanPlayer>(StringComparer.Ordinal);
            foreach(var p in players){
                if(p==null||string.IsNullOrEmpty(p.Id)||string.IsNullOrEmpty(p.Name)||CleanName(p.Name)!=p.Name)continue;
                if(p.Today<0||p.Week<p.Today||p.Total<p.Week||p.Total>PetState.MaxTotal)continue;
                if(tab!=2&&p.Day!=day)continue;
                unique[p.Id]=p;
            }
            var rows=unique.Values.Select(p=>new RankRow{Player=p,Count=tab==0?p.Today:tab==1?p.Week:p.Total})
                .OrderByDescending(r=>r.Count).ThenBy(r=>r.Player.Name,StringComparer.Ordinal)
                .ThenBy(r=>r.Player.Id,StringComparer.Ordinal).ToArray();
            for(int i=0;i<rows.Length;i++)
                rows[i].Place=i>0&&rows[i].Count==rows[i-1].Count?rows[i-1].Place:i+1;
            return rows;
        }

        static readonly int[] Slots={9*60+30,12*60,18*60+25};
        const string SlotFormat="yyyy-MM-dd HH:mm";

        internal static string CleanSlot(string raw)
        {
            DateTime time;
            return DateTime.TryParseExact(raw,SlotFormat,CultureInfo.InvariantCulture,DateTimeStyles.None,out time)
                &&Array.IndexOf(Slots,time.Hour*60+time.Minute)>=0?raw:"";
        }

        internal static bool ClaimReminder(PetState s,DateTime now)
        {
            if(!s.LanEnabled||!s.RankPopups)return false;
            int minute=60*now.Hour+now.Minute;
            foreach(int start in Slots){
                if(minute<start||minute>=start+5)continue;
                string slot=now.Date.AddMinutes(start).ToString(SlotFormat,CultureInfo.InvariantCulture);
                // Fixed-width local timestamps also suppress duplicates after
                // a restart or a backward clock correction during the day.
                lock(s){
                    if(string.CompareOrdinal(s.LastRankSlot,slot)>=0)return false;
                    s.LastRankSlot=slot;
                    return true;
                }
            }
            return false;
        }
    }
}
