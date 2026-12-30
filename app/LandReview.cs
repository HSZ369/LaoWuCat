using System;
using System.Linq;

namespace LaoWuCat
{
    // Replay the public transitions on each guest. No opponent cards or
    // private hint are needed to check a declaration, multiplier or payout.
    internal sealed class LandReview
    {
        readonly bool[] outOfPlay=new bool[54];
        readonly int[] played=new int[3];
        long[] risk;
        int open,bids,best=-1,passes,bombs;
        int step=1;
        static bool Equal(int[] a,int[] b){return a.Length==b.Length&&a.All(b.Contains);}
        static bool Same(CardView v,CardView prev)
        {
            return v.Turn==prev.Turn&&v.LastSeat==prev.LastSeat&&v.Land.Deal==prev.Land.Deal&&
                v.Land.Landlord==prev.Land.Landlord&&v.Land.Score==prev.Land.Score&&v.Land.Lead==prev.Land.Lead&&
                v.Trick.SequenceEqual(prev.Trick)&&v.Board.SequenceEqual(prev.Board)&&
                !v.Seats.Where((s,i)=>s.Count!=prev.Seats[i].Count||!s.Cards.SequenceEqual(prev.Seats[i].Cards)).Any();
        }
        internal static bool Paid(CardView v,CardView prev)
        {
            // A rematch readiness packet may update the roster, but the old
            // result, revealed cards and chosen declaration cannot change.
            return prev!=null&&prev.Over&&prev.Land!=null&&v.Over&&Same(v,prev)&&
                v.Land.Mode==prev.Land.Mode&&v.Land.Open==prev.Land.Open&&v.Land.Earth==prev.Land.Earth&&
                v.Land.Sky==prev.Land.Sky&&v.Land.Multiplier==prev.Land.Multiplier&&
                v.Land.Spring==prev.Land.Spring&&v.Land.Bombs==prev.Land.Bombs&&v.Land.Hint==0&&
                v.Pot==prev.Pot&&v.Hint.Length==0&&v.Extra.Length==0&&v.Stage==prev.Stage&&
                !v.Seats.Where((s,i)=>s.Bet!=prev.Seats[i].Bet||s.Stack!=prev.Seats[i].Stack||
                    s.Delta!=prev.Seats[i].Delta||s.Role!=prev.Seats[i].Role).Any();
        }
        internal bool Verify(CardPacket p,CardView old)
        {
            var v=p.View;var l=v.Land;
            int me=p.Me,owner=l.Landlord;
            if(p.Size!=3||v.Seats.Length!=3||l.Mode!=CardRules.Wild(p.Kind)||l.Open!=CardRules.Uncapped(p.Kind)||
               l.Sky< -1||l.Sky>12||l.Earth< -1||l.Earth>12||owner< -1||owner>2||v.Extra.Length!=0||
               l.Score<0||l.Score>3||l.Deal<1||l.Deal>3||l.Spring==null||
               (l.Sky>=0)!=(l.Mode==2||l.Mode==1&&owner!=-1)||(l.Earth>=0)!=(l.Mode==2&&owner!=-1)||
               l.Earth>=0&&l.Sky==l.Earth||v.Board.Length!=(owner<0?0:3)||
               v.Stage!=(owner<0?"叫分":v.Over?"结算":"出牌")||
               v.Seats.Where((s,i)=>s.Cards.Length!=(i==me||v.Over?s.Count:0)||s.Count>20).Any())return false;
            if(old==null){
                if(owner!=-1||l.Deal!=1||l.Score!=0||v.Over)return false;
                risk=p.People.Select(x=>x.Budget).ToArray();
                if(risk.Any(r=>!CardRules.Fits(p.Kind,p.Unit,3,r)))return false;
                open=v.Turn;
            }
            if(risk==null||!v.Over&&p.People.Where((x,i)=>x.Budget!=risk[i]||!x.Ready).Any())return false;
            if(old!=null){
                if(old.Over||old.Land==null||old.Land.Deal==l.Deal&&old.Land.Sky>=0&&old.Land.Sky!=l.Sky||
                   old.Land.Earth>=0&&old.Land.Earth!=l.Earth)return false;
                if(!Same(v,old)){
                    if(old.Land.Landlord<0){
                        if(!Auction(old,v,me))return false;
                    }else if(!Action(old,v,me))return false;
                }
            }
            if(owner==-1){
                if(v.Over||v.Trick.Length!=0||v.LastSeat!=-1||v.Seats.Any(s=>s.Count!=17)||l.Lead!=0||l.Multiplier!=0||
                   l.Bombs!=0||l.Spring!=""||v.Pot!=0||v.Hint.Length!=0||l.Hint!=0)return false;
                return !v.Seats.Where((s,i)=>s.Bet!=0||s.Stack!=risk[i]).Any();
            }
            if(l.Mode!=0){
                if(v.Hint.Length==0?l.Hint!=0:v.Turn!=me||!CardLandlord.Choices(v.Hint,v).Any(d=>d.Form.Code==l.Hint))return false;
            }else if(l.Hint!=0||v.Hint.Length!=0&&!CardLandlord.CanBeat(v.Hint,v.Trick))return false;
            if(l.Bombs!=bombs||l.Score==0||l.Landlord!=best||v.Over!=(v.Seats.Any(s=>s.Count==0)))return false;
            string spring="";
            bool solo=v.LastSeat==owner;
            if(v.Over){
                if(v.LastSeat<0||v.Seats[v.LastSeat].Count!=0)return false;
                if(solo&&played[(owner+1)%3]+played[(owner+2)%3]==0)spring="春天";
                if(!solo&&played[owner]==1)spring="反春天";
            }
            if(l.Spring!=spring||bombs>14)return false;
            int multiplier=l.Score*(1<<(bombs+(spring==""?0:1)));
            if(!l.Open)multiplier=Math.Min(12,multiplier);
            long share=(long)CardRules.Base(p.Unit)*multiplier;
            if(l.Open)share=CardRules.LandShare(owner,risk,share);
            if(l.Multiplier!=multiplier||v.Pot!=2*share)return false;
            for(int i=0;i<3;i++){
                var seat=v.Seats[i];long amount=(i==owner?2:1)*share;
                if(seat.Role!=(i==owner?"地主":"农民")||seat.Bet!=amount||seat.Stack!=risk[i]-amount||
                   seat.Delta!=(v.Over?((i==owner)==solo?amount:-amount):0))return false;
                if(seat.Cards.Any(c=>outOfPlay[c]||i!=owner&&v.Board.Contains(c)))return false;
            }
            if(v.Over){
                var known=v.Seats.SelectMany(x=>x.Cards).ToArray();
                if(known.Distinct().Count()!=known.Length||known.Length+outOfPlay.Count(x=>x)!=54)return false;
            }
            return true;
        }
        bool Auction(CardView old,CardView v,int me)
        {
            int bidder=old.Turn,score=v.Land.Score,owner=v.Land.Landlord;
            if(v.Over||v.LastSeat!=-1||v.Land.Lead!=0||v.Trick.Length!=0||score<old.Land.Score)return false;
            bids++;
            if(v.Land.Deal!=step){
                if(bids!=3||old.Land.Score!=0||score!=0||v.Land.Deal!=step+1||owner!=-1)return false;
                step++;bids=0;best=-1;open=(open+1)%3;return v.Turn==open;
            }
            if(score>old.Land.Score)best=bidder;
            if(score!=3&&bids<3){
                return owner==-1&&v.Turn==(bidder+1)%3&&Equal(old.Seats[me].Cards,v.Seats[me].Cards);
            }
            if(owner<0||owner!=best&&!(step==3&&bids==3&&old.Land.Score==0&&score==1&&owner==open)||
               v.Turn!=owner||v.Seats.Where((s,i)=>s.Count!=(i==owner?20:17)).Any()||
               v.Board.Any(old.Seats[me].Cards.Contains))return false;
            best=owner;
            return Equal(v.Seats[me].Cards,me==owner?old.Seats[me].Cards.Concat(v.Board).ToArray():old.Seats[me].Cards);
        }
        bool Action(CardView old,CardView v,int me)
        {
            int actor=old.Turn,next=(actor+1)%3,owner=v.Land.Landlord;
            if(owner!=old.Land.Landlord||v.Land.Deal!=step||v.Land.Score!=old.Land.Score||!v.Board.SequenceEqual(old.Board))return false;
            int count=old.Seats[actor].Count-v.Seats[actor].Count;
            if(count<0||v.Seats.Where((s,i)=>i!=actor&&s.Count!=old.Seats[i].Count).Any())return false;
            if(count==0){
                if(v.Over||old.LastSeat<0||!Equal(v.Seats[me].Cards,old.Seats[me].Cards))return false;
                if(++passes==2){
                    passes=0;
                    return v.LastSeat==-1&&v.Trick.Length==0&&v.Land.Lead==0&&v.Turn==old.LastSeat;
                }
                return v.LastSeat==old.LastSeat&&v.Trick.SequenceEqual(old.Trick)&&v.Land.Lead==old.Land.Lead&&v.Turn==next;
            }
            if(count!=v.Trick.Length||v.LastSeat!=actor||!v.Over&&v.Turn!=next||
               v.Trick.Any(c=>outOfPlay[c]||actor!=owner&&v.Board.Contains(c)||old.Seats[me].Cards.Contains(c)!=(actor==me)))return false;
            if(!Equal(v.Seats[me].Cards,old.Seats[me].Cards.Except(v.Trick).ToArray()))return false;
            bool exploded;
            if(v.Land.Mode==0){
                if(!CardLandlord.CanBeat(v.Trick,old.Trick)||!CardLandlord.ValidPlain(v.Trick,v.Land.Lead,out exploded))return false;
            }else{
                var match=CardLandlord.Choices(v.Trick,old).FirstOrDefault(d=>d.Form.Code==v.Land.Lead);
                if(match==null)return false;
                exploded=match.Form.Bomb;
            }
            if(exploded)bombs++;
            played[actor]++;passes=0;
            foreach(int c in v.Trick)outOfPlay[c]=true;
            return true;
        }
    }
}
