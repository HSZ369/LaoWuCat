using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        internal sealed partial class FightScene
        {
            static void Toy(DrawingContext d,int x,Outfit o)
            {
                if(String.IsNullOrEmpty(o.Prop))return;
                Art.Dot(d,x,Floor+14,34,5,"#380F322F");
                Art.Wear(d,Catalog.Find(o.Prop),x,Floor-11,62);
            }
            void Props(DrawingContext d)
            {
                Toy(d,61,left.Look);Toy(d,839,right.Look);
            }
            static void ShadowAndDust(DrawingContext d,FightMotion.Actor body,int dir,string tint,int time)
            {
                double x=body.X,alt=body.Height,strength=1-alt/139;
                d.PushOpacity(strength);
                Art.Dot(d,x,Floor+5,84*strength,8,"#22173435");
                Art.Dot(d,x,Floor+4,59*strength,5,"#40193434");
                Art.Dot(d,x,Floor+3,47*strength,2.4,"#75203937");
                d.Pop();
                double speed=Math.Abs(body.Speed);
                if(speed<.1)return;
                int rear=body.Speed>0?-dir:dir;
                d.PushOpacity(FightMotion.Sat(speed));
                for(int j=0;j<3;j++){
                    double q=(time%321/321.0+j/3.0)%1;
                    double px=x+rear*(45+101*q);
                    d.PushOpacity(1-q);
                    Point a=new Point(px,Floor-35-18*j-alt),b=new Point(px+rear*(66-10*j)*speed,Floor-35-18*j-alt-6);
                    d.DrawLine(Art.Pen("#57254C45",6.2),a,b);
                    d.DrawLine(Art.Pen(j==1?tint:White,3),a,b);
                    if(alt<28)Art.Dot(d,px,Floor-18*q,4+11*q,3+6*q,"#D2FFF4D6","#6A614D3C",1.2);
                    d.Pop();
                }
                d.Pop();
            }
            void Ground(DrawingContext d)
            {
                var m=Motion;
                ShadowAndDust(d,m.Left,1,Jade,m.Elapsed);
                ShadowAndDust(d,m.Right,-1,Apricot,m.Elapsed);
                if(m.Current==null)return;
                double q=FightMotion.Unit(m.Reversal?m.ReturnAge:m.ImpactAge,0,395);
                if(q>0&&q<1){
                    d.PushOpacity(1-q);
                    double r=27+100*q;
                    Art.Dot(d,m.ContactX,Floor+3,r,r*.107,null,"#842B513B",5);
                    Art.Dot(d,m.ContactX,Floor+3,r,r*.107,null,White,2.5);
                    d.Pop();
                }
            }
            static void Arc(DrawingContext d,double x,double y,bool fromLeft,double age,string tint,bool landed)
            {
                double t=FightMotion.Unit(age+95,0,320);
                if(t<=0||t>=1)return;
                var matrix=Matrix.Identity;
                matrix.Scale(fromLeft?1:-1,1);matrix.Rotate((fromLeft?1:-1)*(t-.31)*39);
                matrix.Translate(x,y);
                d.PushTransform(new MatrixTransform(matrix));
                d.PushOpacity(Math.Min(FightMotion.Unit(t,0,.3),FightMotion.Unit(1-t,0,.54)));
                for(int j=0;j<3;j++){
                    Art.Place(d,-6+8*j,-10+10*j,.44+t*.47-j*.042,-12+4*j);
                    Art.Shape(d,"M-76 -29 Q-17 -31 47 31 Q-25 -12 -76 -29Z",tint,"#89244540",1.65);
                    Art.Shape(d,"M-59 -25 Q-10 -24 41 26 Q-12 -16 -59 -25Z",White);
                    d.Pop();
                }
                d.Pop();d.Pop();
                if(!landed||age<=0)return;
                double q=FightMotion.Unit(age,0,220);
                d.PushOpacity(1-q);
                Art.Place(d,x,y,.34+q*.50,17*q);
                Art.Shape(d,"M-10 -20 L-43 -57 -25 -11 -63 -5 -19 6 -44 38 -6 21 9 56 16 17 53 23 26 -4 60 -34 12 -20 3 -61Z",Glow,"#D07F4C2D",2.1);
                Art.Shape(d,"M-8 -9 L-18 -23 -12 -4 -30 -2 -7 3 -15 17 -2 10 5 25 7 6 24 11 10 -2 21 -15 4 -8 1 -26Z",White);
                d.Pop();d.Pop();
            }
            static void Shield(DrawingContext d,double x,double y,double age,string accent)
            {
                double u=FightMotion.Unit(age+130,0,465);
                if(u<=0||u>=1)return;
                d.PushOpacity(Math.Min(1,Math.Min(4*u,3*(1-u))));
                Art.Place(d,x,y,.42+.15*Math.Sin(Math.PI*u));
                Art.Shape(d,"M0 -54 Q20 -41 43 -40 L39 -2 Q38 31 0 55 Q-39 29 -40 -2 L-43 -40 Q-21 -41 0 -54Z","#AA154E4A",White,4);
                Art.Shape(d,"M0 -45 Q17 -34 35 -33 L31 -2 Q29 25 0 45 Q-29 25 -31 -2 L-35 -33 Q-17 -34 0 -45Z",null,accent,5);
                Art.Shape(d,"M-15 -2 L-3 10 18 -14",null,White,6);
                d.Pop();d.Pop();
            }
            void Effects(DrawingContext d)
            {
                var m=Motion;
                if(m.Finale){
                    bool winner=m.Fight.LeftWon;
                    var actor=winner?m.Left:m.Right;
                    double t=m.Progress,x=actor.X,y=Floor-Size-actor.Height;
                    double badge=x+(winner?-1:1)*68;
                    Art.Place(d,badge,Math.Max(149,y+16)+4*Math.Sin(t*Math.PI*6),.84,Math.Sin(t*9)*8);
                    Art.Shape(d,"M0 -24 L7 -8 25 -6 12 6 15 23 0 14 -15 23 -12 6 -25 -6 -7 -8Z",Glow,"#8C5628",2.8);
                    Art.Shape(d,"M-11 4 L0 -22 0 13 -13 21Z","#FFF2AD");
                    Art.Shape(d,"M0 13 L12 5 14 20Z","#F19B38");
                    TinyStar(d,21,-18,7,White);TinyStar(d,-26,8,5,Glow);
                    d.Pop();
                    for(int i=0;i<16;i++){
                        double q=(i*.19+t*1.4)%1,a=2*Math.PI*i/16;
                        double dx=110+q*107;
                        d.PushOpacity(Math.Sin(q*Math.PI));
                        TinyStar(d,x+dx*Math.Cos(a),Floor-122+(68+q*60)*Math.Sin(a),5+7*q,i%3==0?White:i%3==1?Glow:Jade);
                        d.Pop();
                    }
                    return;
                }
                if(m.Opening)return;
                var b=m.Current;
                bool attack=b.LeftAttacks,guard=b.Defense==FightDefense.Guard,dodge=b.Defense==FightDefense.Dodge;
                double px=m.ContactX,py=m.ContactY;
                Arc(d,px,py,attack,m.ImpactAge,attack?Jade:Apricot,!guard&&!dodge&&!m.Reversal);
                if(guard)Shield(d,px,py,m.ImpactAge,attack?Apricot:Jade);
                if(m.Reversal&&m.ImpactAge>=.2*b.DurationMs-95)
                    Arc(d,px,py,!attack,m.ReturnAge,attack?Apricot:Jade,true);
                double age=m.Reversal?m.ReturnAge:m.ImpactAge;
                if(age<=0||age>=380)return;
                double u=age/380;
                d.PushOpacity(1-u);
                for(int i=0;i<11;i++){
                    double theta=i*2.399+(attack?.4:0);
                    double r=31+(45+17*(i%4))*(1-(1-u)*(1-u));
                    double x=px+r*Math.Cos(theta),y=py+r*Math.Sin(theta)+46*u*u;
                    string c=i%3==0?White:dodge?Jade:Glow;
                    if(i%2==0)TinyStar(d,x,y,8-u*4,c);
                    else Art.Dot(d,x,y,3.8-u*2,3.8-u*2,c,"#C4384743",1.3);
                }
                d.Pop();
            }
        }
    }
}
