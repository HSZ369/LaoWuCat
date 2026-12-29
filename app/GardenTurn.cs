using System;
using System.Collections.Generic;
using System.Linq;

namespace LaoWuCat
{
    internal sealed partial class GardenGame
    {
        void Frame(List<GardenFrame> frames,int kind,int chain,int[] from=null,Blast w=null,int points=0)
        {
            if(!recording)return;
            frames.Add(new GardenFrame{
                Kind=kind,Chain=chain,Points=points,
                Board=(GardenTile[])Board.Clone(),Goals=(GardenGoal[])Goals.Clone(),
                Hit=w==null?none:w.Hit.ToArray(),Fired=w==null?none:w.Fired.ToArray(),
                From=from??(int[])identity.Clone()
            });
        }

        GardenTurn Play(int a,int b)
        {
            var frames=new List<GardenFrame>();
            int before=Score,chain=0;
            Blast w=null;
            string message="";
            bool shuffled=false;
            if(a<64){
                if(!Endless)Moves--;
                Exchange(a,b);
                int[] from=(int[])identity.Clone();from[a]=b;from[b]=a;
                Frame(frames,0,0,from);
                if(Pair(a,b)){
                    w=Combine(a,b);
                    message="特效合奏";
                }else w=Matches(a,b);
            }else{
                int tool=a-64;
                Tools[tool]--;
                if(tool==1){
                    Frame(frames,3,0,Mix());
                    shuffled=true;message="重新排列";
                }else{
                    w=new Blast();
                    if(tool==0)w.Add(b);else w.Cross(b,0);
                }
            }
            int lastBurst=-1;
            while(w!=null){
                chain++;
                int points=Clear(w,chain);
                Frame(frames,1,chain,null,w,points);
                lastBurst=frames.Count-1;
                Frame(frames,2,chain,Fall());
                w=Matches();
                // Safety valve for a corrupted random stream. A normal
                // cascade is far shorter than this bound.
                if(w!=null&&chain>=48){
                    Deal(true);Frame(frames,3,chain);shuffled=true;break;
                }
            }
            BestChain=Math.Max(BestChain,chain);
            Won=Goals.All(g=>g.Left==0);
            if(Won){
                int bonus=Endless?0:Moves*50;
                Score+=bonus;
                if(lastBurst>=0)frames[lastBurst].Points+=bonus;
                message=Endless?"本轮完成":"庭院盛放";
            }else if(!Endless&&Moves==0)message="步数用完";
            else if(!HasMove()){
                Frame(frames,3,chain,Mix());
                shuffled=true;message="没有可走的组合，已免费重排";
            }else if(chain>=2)message=chain+" 连锁";
            if(!Endless)actions.Add(a*64+b);
            return new GardenTurn{
                Valid=true,Frames=frames.ToArray(),Message=message,
                Shuffled=shuffled,Chain=chain,Points=Score-before
            };
        }
    }
}
