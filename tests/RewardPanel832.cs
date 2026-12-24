using System;
using System.IO;
using System.Linq;

namespace LaoWuCat
{
    partial class Checks
    {
        internal static void RewardPanel832()
        {
            var dir=Path.GetFullPath("work/gift832-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(dir,"Updates");
            var h=ArenaSeat(dir,true);var p=h.Panel;
            try{
                h.S.LanEnabled=true;
                var ports=PresencePorts();
                p.TestLocalPort=ports[0];p.TestRemotePort=ports[1];
                p.StartSocial();
                p.Hide();
                var before=h.S.Tickets;var hat=h.S.Hat;var skin=h.S.Skin;
                var grant=Compensation832.Apply(h.Data,h.S);
                Check(grant.Length==2&&grant[0]!=grant[1]&&grant.All(id=>h.S.Qty(id)>=1),"two distinct cats now in wardrobe");
                p.QueueCompensation(grant);p.ShowCompensation();
                Check(!p.IsVisible&&!h.S.Compensation832Seen,"hidden startup stays hidden");
                p.Reveal();Pump(80);
                Check(h.S.Skin==skin&&h.S.Tickets==before&&h.Data.Load().Compensation832Seen,"visible panel, no automatic equip");
                Check(TextOn(p,"联机修复补偿")&&grant.All(id=>TextOn(p,Catalog.NameOf(id))),"two skins on reward panel");
                p.DeskTestShot("gift832");
                Click(p,"换上"+Catalog.NameOf(grant[1]));
                Check(h.S.Skin==grant[1]&&h.S.Hat==hat&&h.Data.Load().Skin==grant[1],"equip second cat preserving decorations");
                p.Hide();p.Reveal();Pump(30);
                Check(!TextOn(p,"联机修复补偿")&&Compensation832.Apply(h.Data,h.Data.Load()).Length==0,"no duplicate reward after restart");
                Click(p,"对战");Click(p,"看不到好友？");Pump(40);
                Check(TextOn(p,"127.0.0.1")&&TextOn(p,"UDP "+ports[0]),"local endpoint shown on demand");
                p.DeskTestShot("help832");Click(p,"知道了");
                Console.WriteLine("PASS sealed rewards, quiet tray startup, visible receipt, equip, persist, no duplicate, LAN help");
            }finally{h.Cleanup();}
        }
    }
}
