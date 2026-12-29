using System;
using System.IO;
using System.Media;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

namespace LaoWuCat
{
    // Short, non-musical game Foley. Generated locally only after opt-in.
    // One game toggle is shared by the three activities and honours master mute.
    internal static class PlayEffects
    {
        internal const int Tap=0,Bubble=1,Whirr=2,Hooves=3,Latch=4,Splash=5;
        internal static byte[] Make(int kind)
        {
            const int rate=22050;
            int[] lengths={71,142,1374,768,183,245};
            int count=rate*lengths[kind]/1000;
            var rnd=new Random(8713+kind);
            using(var ms=new MemoryStream())
            using(var bw=new BinaryWriter(ms)){
                bw.Write(0x46464952);bw.Write(36+2*count);bw.Write(0x45564157);
                bw.Write(0x20746d66);bw.Write(16);bw.Write((short)1);bw.Write((short)1);
                bw.Write(rate);bw.Write(rate*2);bw.Write((short)2);bw.Write((short)16);
                bw.Write(0x61746164);bw.Write(count*2);
                double previous=0,next=0,time=0,freq=0,decay=0,gain=0,air=0;
                int pulse=0;
                for(int n=0;n<count;n++){
                    double t=n/(double)rate;
                    if(t>=next){
                        time=t;gain=1;next=50;
                        switch(kind){
                            case Tap:freq=490;decay=74;break;
                            case Bubble:freq=445;decay=30;break;
                            case Latch:freq=pulse==0?730:412;decay=53;next=pulse==0?.057:50;break;
                            case Whirr:
                                freq=520+rnd.Next(190);decay=82;gain=.38;
                                next=t+.021+.059*t*t;break;
                            case Hooves:
                                freq=96+rnd.Next(45);decay=43;gain=.84;
                                next=t+new[]{.065,.115,.052,.148}[pulse%4];break;
                            default:freq=520+rnd.Next(480);decay=48;gain=.62;next=t+.025+rnd.NextDouble()*.035;break;
                        }
                        pulse++;
                    }
                    double age=t-time;
                    double v=age*freq*(kind==Bubble?1+age*3:1);
                    double noise=rnd.NextDouble()*2-1;
                    air=.62*air+.38*noise;
                    double texture=kind==Whirr?.8:kind==Hooves?.53:kind==Bubble?.09:.34;
                    double body=.76*Math.Sin(v*2*Math.PI)+.24*Math.Sin(v*5.26*Math.PI);
                    double s=(body*(1-texture)+air*texture)*Math.Exp(-age*decay)*Math.Min(1,age*1530);
                    previous=.26*previous+.74*s*gain;
                    bw.Write((short)(Math.Min(1,(count-n)/145.0)*previous*7350));
                }
                bw.Flush();return ms.ToArray();
            }
        }
    }

    partial class Desk
    {
        readonly SoundPlayer[] gameSounds=new SoundPlayer[6];
        void Cue(int kind)
        {
            if(!s.Play.Sound||s.Muted||host.Closed)return;
            try{
                if(gameSounds[kind]==null){
                    var player=new SoundPlayer(new MemoryStream(PlayEffects.Make(kind),false));
                    player.Load();gameSounds[kind]=player;
                }
                gameSounds[kind].Play();
            }catch(Exception){ /* Sound availability cannot affect play. */ }
        }
        internal void ClearGameAudio()
        {
            foreach(var sound in gameSounds)if(sound!=null){sound.Dispose();}
        }
        void SoundSwitch(Canvas c,double x,double y)
        {
            Button sound=null;
            Action paint=delegate{
                bool on=s.Play.Sound&&!s.Muted;
                string title=s.Muted?"已在设置中静音":on?"关闭游戏音效":"开启游戏音效";
                sound.ToolTip=title;AutomationProperties.SetName(sound,title);
                sound.Content=new Artwork(19,19,24,24,d=>{
                    Art.Shape(d,"M3 9 H7 L13 4 V20 L7 15 H3Z",on?Green:Sub);
                    Art.Shape(d,on?"M16 8 Q20 12 16 16 M19 5 Q25 12 19 19":"M17 9 L22 15 M22 9 L17 15",null,on?Green:Sub,2);
                });
            };
            sound=B(c,x,y,31,31,"游戏音效",delegate{
                if(s.Muted){sound.ToolTip="请先在设置中关闭静音";return;}
                s.Play.Sound=!s.Play.Sound;
                if(s.Play.Sound)Cue(PlayEffects.Bubble);
                else {foreach(var item in gameSounds)if(item!=null){item.Stop();break;}}
                host.Save();paint();
            },Soft,Green,15);
            paint();
        }
    }
}
