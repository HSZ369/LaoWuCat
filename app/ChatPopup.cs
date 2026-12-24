using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace LaoWuCat
{
    internal sealed partial class LanPopups
    {
        internal string ChatPeerId {get;private set;}
        internal bool HasChat {get{return ChatPeerId!=null;}}
        internal void HideChat(){if(HasChat)Close(null);}

        // The inbox owns unread state. Closing, expiring or yielding to an
        // invitation must never be interpreted as reading the conversation.
        internal bool ShowChat(LanPlayer player,string text,int unread,bool preview,Action reply)
        {
            if(disposed||HasInvite||HasRank||HasRelease||player==null||
                string.IsNullOrWhiteSpace(player.Id)||reply==null||unread<=0)return false;
            if(HasChat){
                if(ChatPeerId!=player.Id)return false;
                card.Body.Children.Clear();
            }else{
                Close(null);
                card=new Card("好友消息",180);
                ChatPeerId=player.Id;
            }
            var view=card;
            var c=view.Body;
            Portrait(c,player,16,14,46,"#FFEAB8");
            FitLine(c,new TextBlock{Text=NameOf(player),FontFamily=view.FontFamily,FontSize=16,
                FontWeight=FontWeights.Bold,Foreground=Art.B(Ink)},74,24,218,25,false);
            Text(c,"局域网好友  ·  "+ShortId(player),74,39,222,12,Sub);

            // Do not put hidden content in the visual tree, tooltip or title.
            Box(c,16,70,308,54,13,"#ECF6EF");
            if(preview){
                string line=string.Join(" ",(text??"").Split((char[])null,StringSplitOptions.RemoveEmptyEntries));
                var body=Text(c,line.Length==0?"收到一条新消息":line,28,0,284,13);
                body.TextWrapping=TextWrapping.Wrap;
                body.LineStackingStrategy=LineStackingStrategy.BlockLineHeight;
                body.LineHeight=20;body.MaxHeight=40;body.ClipToBounds=true;
                body.Measure(new Size(284,40));
                Canvas.SetTop(body,97-body.DesiredSize.Height/2);
            }else{
                At(c,new Artwork(18,18,20,20,d=>{
                    Art.Shape(d,"M5 9 V6 A5 5 0 0 1 15 6 V9",null,Green,1.7);
                    Art.Box(d,3,8,14,11,3,Green);
                    Art.Shape(d,"M10 12 V15",null,White,1.75);
                }),29,88);
                Text(c,"已隐藏消息内容",55,87,248,13,Green);
            }

            At(c,new Artwork(18,18,20,20,d=>{
                Art.Shape(d,"M5 3 H15 Q19 3 19 7 V12 Q19 16 15 16 H9 L4 19 V16 Q1 15 1 12 V7 Q1 3 5 3Z",Green);
                for(int j=0;j<3;j++)Art.Dot(d,6+4*j,9.5,1.1,1.1,White);
            }),18,143);
            Text(c,unread.ToString("N0",CultureInfo.InvariantCulture)+" 条未读",43,142,164,13,Green,true);
            ButtonAt(c,216,135,108,33,"回复",()=>{Close(null);reply();});
            Present(view,9);
            return true;
        }
    }
}
