using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    partial class Desk
    {
        // The same scene is used for an offline spar and a network match.
        // The host stays on the left of both screens. Only the labels change.
        internal sealed partial class FightScene:Canvas
        {
            const int Floor=FightMotion.Floor,Size=FightMotion.Size,Middle=FightMotion.Width/2;
            const string Jade="#70F4BD",Apricot="#FFB272",Glow="#FFDC73",Night="#173F39";
            const string PanelInk="#F31A3939";
            internal readonly FightMotion Motion;
            readonly DuelPlayer left,right;
            readonly bool mineLeft,practice;
            readonly CatVisual lcat,rcat;
            readonly MatrixTransform lt=new MatrixTransform(),rt=new MatrixTransform();
            readonly Artwork ground,particles;
            readonly Canvas caption,damage;
            readonly TextBlock action,points;
            readonly Meter[] meters=new Meter[2];
            readonly string[] verbs={"挥爪","飞扑","冲刺","佯攻"};
            sealed class Meter
            {
                internal TextBlock Hp;
                internal Border Fill,Trail;
                internal int Last=-1;
                internal bool Right;
                internal void Value(int hp,double trail)
                {
                    if(hp!=Last){
                        Last=hp;Hp.Text=hp.ToString();
                        Fill.Width=hp*2.42;
                        if(Right)SetLeft(Fill,242-Fill.Width);
                        Fill.Background=Art.B(hp<=20?"#FF736C":Right?Apricot:Jade);
                    }
                    Trail.Width=trail*2.42;
                    if(Right)SetLeft(Trail,242-Trail.Width);
                }
            }
            internal FightScene(AutoFight fight,DuelPlayer a,DuelPlayer b,bool owner,bool solo)
            {
                Width=FightMotion.Width;Height=FightMotion.Height;IsHitTestVisible=false;ClipToBounds=true;
                TextOptions.SetTextFormattingMode(this,TextFormattingMode.Ideal);
                Motion=new FightMotion(fight);left=a;right=b;mineLeft=owner;practice=solo;
                A(this,new Artwork(Width,Height,Width,Height,Props),0,0);
                ground=A(this,new Artwork(Width,Height,Width,Height,Ground),0,0);
                lcat=A(this,new CatVisual{Width=Size,Height=Size,RenderTransform=lt},0,0);
                rcat=A(this,new CatVisual{Width=Size,Height=Size,RenderTransform=rt},0,0);
                particles=A(this,new Artwork(Width,Height,Width,Height,Effects),0,0);
                Panel.SetZIndex(particles,4);
                var hub=A(this,C(Width,Height),0,0);Panel.SetZIndex(hub,5);
                Hud(hub);
                caption=A(hub,C(224,39),Middle-112,87);
                action=L(caption,"",0,5,18,White,true,224,true);
                damage=A(hub,C(92,40),0,0);
                points=L(damage,"",0,0,23,White,true,92,true);
                Seek(0);
            }
            void Hud(Canvas hub)
            {
                for(int j=0;j<2;j++){
                    bool l=j==0,mine=l==mineLeft;
                    var who=l?left:right;
                    string accent=l?Jade:Apricot;
                    var card=A(hub,C(276,66),l?138:486,9);
                    Box(card,0,3,276,66,"#34233936",20);
                    Box(card,0,0,276,66,PanelInk,20,"#65D7E8E3");
                    Chip(card,l?16:214,11,46,mine?"我方":practice?"陪练":"好友",accent,Night);
                    var name=L(card,who.Name,l?70:93,10,who.Name.Length>8?13:15,White,true,113);
                    var power=L(card,"战力 "+who.Power,l?173:17,12,12.5,"#DFEEED",false,86);
                    if(!l)name.TextAlignment=TextAlignment.Right;else power.TextAlignment=TextAlignment.Right;
                    var line=A(card,C(242,15),17,40);
                    Box(line,0,0,242,15,"#0D282B",8);
                    var m=meters[j]=new Meter{Right=!l};
                    m.Trail=Box(line,0,0,242,15,"#FFF5CC",8);
                    m.Fill=Box(line,0,0,242,15,accent,8);
                    for(int i=1;i<10;i++)Box(line,24.2*i,0,1,15,"#431B3B37",0);
                }
                A(hub,new Artwork(92,86,92,86,dc=>{
                    Art.Dot(dc,46,45,36,36,"#3724413D");
                    Art.Dot(dc,46,42,36,36,"#173D39","#B1EDFFF0",1.5);
                    Art.Shape(dc,"M54 8 L24 46 H42 L35 76 69 34 H50Z",Glow);
                    Art.Shape(dc,"M54 8 L24 46 H31 L49 25Z","#FFFAE5");
                    TinyStar(dc,19,20,6,White);TinyStar(dc,71,61,5,Jade);
                }),Middle-46,0);
                for(int j=0;j<2;j++){
                    int x=j==0?77:766;
                    Box(hub,x,26,57,34,PanelInk,17,"#68C1D3CA");
                    var t=Num(hub,"",x,30,18,j==0?Jade:Apricot);
                    t.Width=57;t.TextAlignment=TextAlignment.Center;
                    meters[j].Hp=t;
                }
            }
            internal void Stop(){lcat.StopMotion(true);rcat.StopMotion(true);}
            static void PlaceCat(CatVisual visual,MatrixTransform transform,FightMotion.Actor body,Outfit look,bool faceRight)
            {
                visual.Pose(look.Skin,body.Pose,faceRight,look.Hat,look.Neck,look.Effect);
                var m=Matrix.Identity;
                m.RotateAt(body.Lean,Size*.5,Size*.81);
                m.Translate(body.X-Size*.5,Floor-body.Height-Size*.94);
                transform.Matrix=m;
            }
            internal void Seek(int ms)
            {
                Motion.Seek(ms);Opacity=Motion.Opacity;
                meters[0].Value(Motion.LeftHP,Motion.LeftTrail);
                meters[1].Value(Motion.RightHP,Motion.RightTrail);
                PlaceCat(lcat,lt,Motion.Left,left.Look,true);
                PlaceCat(rcat,rt,Motion.Right,right.Look,false);
                Panel.SetZIndex(lcat,Motion.LeftOnTop?3:2);
                Panel.SetZIndex(rcat,Motion.LeftOnTop?2:3);
                ground.InvalidateVisual();particles.InvalidateVisual();Labels();
            }
            static void Label(Canvas c,TextBlock label,string value,double width,double height,string fill,string color)
            {
                if(label.Text==value)return;
                label.Text=value;label.Foreground=Art.B(color);
                if(c.Children.Count==1){
                    var tag=Box(c,0,0,width,height,fill,height/2,"#54FFFFFF");Panel.SetZIndex(tag,-1);
                }
                var box=(Border)c.Children[1];
                box.Width=width;box.Background=Art.B(fill);SetLeft(box,(c.Width-width)*.5);
            }
            void Labels()
            {
                var m=Motion;
                damage.Opacity=0;
                if(m.Opening||m.Finale){
                    caption.Opacity=1;
                    string end=m.Fight.LeftWon==mineLeft?"我方获胜！":practice?"陪练获胜":"好友获胜";
                    Label(caption,action,m.Finale?end:m.Progress<.65?"准备就绪":"开打！",146,39,Glow,Night);
                    SetTop(caption,88+6*(1-FightMotion.Unit(m.Progress,0,.13)));
                    return;
                }
                var b=m.Current;
                bool response=b.Defense!=FightDefense.Hit&&m.ImpactAge>=-55;
                string move=response?(b.Defense==FightDefense.Guard?"格挡":b.Defense==FightDefense.Dodge?"闪避":"反击"):verbs[(int)b.Move];
                bool leftActs=b.LeftAttacks!=response;
                string label=(leftActs==mineLeft?"我方":practice?"陪练":"好友")+" · "+move;
                Label(caption,action,label,144,39,PanelInk,leftActs?Jade:Apricot);
                SetTop(caption,85);
                caption.Opacity=Math.Min(FightMotion.Unit(m.Progress,0,.064),FightMotion.Unit(1-m.Progress,0,.15));
                double age=m.Reversal?m.ReturnAge:m.ImpactAge;
                double f=FightMotion.Unit(age,0,505);
                if(f>0&&f<1){
                    bool miss=b.Defense==FightDefense.Dodge;
                    Label(damage,points,miss?"闪避":"−"+m.Damage,miss?86:70,35,miss?Night:"#B6452D",White);
                    damage.Opacity=Math.Min(f*9,1-FightMotion.Unit(f,.64,1));
                    double x=m.HurtLeft?m.Left.X-17:m.Right.X+17;
                    SetLeft(damage,Math.Max(0,Math.Min(Width-damage.Width,x-46)));
                    SetTop(damage,Floor-198-45*FightMotion.Ease(f));
                }
            }
        }
    }
}
