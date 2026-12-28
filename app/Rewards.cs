using System;
using System.Linq;
using System.Collections.Generic;
namespace LaoWuCat
{
    internal sealed class Rewards
    {
        internal readonly PetState State;
        readonly Random random;
        public Rewards(PetState state,Random rng){State=state;random=rng;}
        public int[] Chances(){return State.Pity==9?new[]{0,0,15,8,2}:new[]{50,25,15,8,2};}
        public Item[] Draw(int count)
        {
            if((count!=1&&count!=10)||State.Tickets<count)return new Item[0];
            Item[] list=new Item[count];
            for(int i=0;i<count;i++){
                var weights=Chances();int roll=random.Next(weights.Sum()),rank=0;
                while(roll>=weights[rank])roll-=weights[rank++];
                Item[] items=Catalog.Pool.Where(x=>x.Group>0&&x.Rank==rank&&!State.Owns(x)).ToArray();
                if(items.Length==0||random.Next(100)<40)
                    items=Catalog.DrawCats.Where(x=>x.Rank==rank).ToArray();
                Item win=items[random.Next(items.Length)];
                State.SpendTicket();State.Pity=rank>=2?0:State.Pity+1;
                State.Give(win);list[i]=win;
            }
            return list;
        }
        public int Available(int rank)
        {
            return rank>=4||rank<0?0:Catalog.DrawCats.Where(c=>c.Rank==rank).Sum(c=>Math.Max(0,State.Qty(c.Id)-1));
        }
        public List<Item> Fill(int rank,IEnumerable<Item> existing)
        {
            var slots=new List<Item>();
            if(rank>=4||rank<0)return slots;
            foreach(Item item in existing){
                if(item!=null&&item.Group==0&&Catalog.DrawCats.Contains(item)&&item.Rank==rank&&slots.Count<3&&State.Qty(item.Id)>1+slots.Count(i=>i==item))slots.Add(item);
            }
            while(slots.Count<3){
                Item cat=Catalog.DrawCats.Where(c=>c.Rank==rank&&State.Qty(c.Id)>1+slots.Count(i=>i==c))
                    .OrderByDescending(c=>State.Qty(c.Id)-slots.Count(i=>i==c)).FirstOrDefault();
                if(cat==null)break;
                slots.Add(cat);
            }
            return slots;
        }
        public Item Fuse(IList<Item> slots)
        {
            if(slots==null||slots.Count!=3||slots.Any(i=>i==null||i.Group!=0||i.Rank==4||i.Rank!=slots[0].Rank||!Catalog.DrawCats.Contains(i)))return null;
            foreach(var g in slots.GroupBy(i=>i.Id))if(State.Qty(g.Key)<=g.Count())return null;
            var options=Catalog.DrawCats.Where(c=>c.Rank==slots[0].Rank+1).ToArray();
            Item result=options[random.Next(options.Length)];
            foreach(Item item in slots)State.Inventory[item.Id]--;
            State.Give(result);return result;
        }
    }
}
