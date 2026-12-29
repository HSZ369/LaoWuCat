using System;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static class ReelWheel
    {
        internal const double Duration=1390;
        static readonly Brush TopShade=Art.Fade("#2F623A0D","#00623A0D"),BottomShade=Art.Fade("#00623A0D","#20623A0D");
        internal static readonly int[] Idle={15,1,99,6,0};
        internal static void Draw(DrawingContext d,ReelResult turn,int focus,double elapsed)
        {
            var stops=turn==null?Idle:turn.Stops;
            bool rolling=elapsed>=0&&elapsed<Duration;
            bool award=!rolling&&turn!=null&&turn.Added>0&&focus==0;
            int index=turn==null?-1:focus-(turn.Added>0?1:0);
            bool line=!rolling&&turn!=null&&index>=0&&index<turn.Wins.Count;
            var win=line?turn.Wins[index]:new ReelWin();
            string path=line?ReelMachine.Paths[win.Line]:null;
            string accent=award?"#9356DA":"#ED8A10";
            for(int x=0;x<5;x++){
                double left=x*72,span=865+127*x;
                double p=rolling?Math.Min(1,Math.Max(0,(elapsed-4*x)/span)):1;
                // Decelerate towards the exact stop, then let the reel settle.
                double offset=p>=1?0:p<.9?(11+x*1.5)*Math.Pow(1-p/.9,1.5):-.07*Math.Sin((p-.9)*Math.PI*10);
                int origin=stops[x]-(int)Math.Floor(offset);
                double slide=offset-Math.Floor(offset);
                d.PushClip(new RectangleGeometry(new Rect(left+1.5,0,69,162),8,8));
                for(int y=-1;y<3;y++){
                    double top=(y+slide)*54;
                    int symbol=ReelMachine.SymbolAt(x,origin+y);
                    bool active=award&&symbol==ReelMachine.Moon||line&&x<win.Count&&path[x]-'0'==y;
                    string bg=active?(award?"#F5ECFF":"#FFF0AF"):(y%2==0?"#FFFBED":"#FFFDF8");
                    Art.Box(d,left+1,top,70,54,0,bg);
                    ReelArt.Put(d,symbol,left+36,top+26,active?51:48);
                    if((award||line)&&!active)Art.Box(d,left+1,top,70,54,0,"#39203752");
                    if(active)Art.Box(d,left+3,top+1.7,66,50.6,7,null,accent,2.6);
                    if(y>=0&&y<2)Art.Box(d,left+9,top+53,54,1,0,"#2C9F8042");
                }
                d.DrawRectangle(TopShade,null,new Rect(left+1,0,70,15));
                d.DrawRectangle(BottomShade,null,new Rect(left+1,146,70,16));d.Pop();
            }
            if(line){
                for(int i=1;i<win.Count;i++){
                    var start=new Point(i*72-13,(path[i-1]-'0')*54+27);
                    var end=new Point(i*72+13,(path[i]-'0')*54+27);
                    d.DrawLine(Art.Pen("#FFF3C4",6.6),start,end);
                    d.DrawLine(Art.Pen(accent,3.7),start,end);
                    Art.Dot(d,start.X,start.Y,3.5,3.5,accent);
                    Art.Dot(d,end.X,end.Y,3.5,3.5,accent);
                }
            }
        }
        internal static void Map(DrawingContext d,int index,bool active)
        {
            string line=ReelMachine.Paths[index];
            string color=active?"#148260":"#94A8A1";
            for(int x=0;x<5;x++)for(int y=0;y<3;y++)Art.Box(d,x*11+1,y*11+1,9,9,2,line[x]-'0'==y?color:active?"#DCEEE6":"#E7EDE9");
            for(int x=1;x<5;x++)d.DrawLine(Art.Pen(color,2.4),new Point((x-1)*11+5.5,(line[x-1]-'0')*11+5.5),new Point(x*11+5.5,(line[x]-'0')*11+5.5));
        }
    }
}
