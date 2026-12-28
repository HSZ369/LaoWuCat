using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LaoWuCat
{
    partial class Checks
    {
        static Button[] WardrobeTiles(Desk desk)
        {
            desk.Frame.UpdateLayout();
            var list=Elements<ScrollViewer>(desk.body).Single();
            return ((Canvas)list.Content).Children.OfType<Button>().Where(b=>b.Content is Canvas).ToArray();
        }

        static void CheckTiles(Desk desk,IEnumerable<Item> expected,string label)
        {
            var names=WardrobeTiles(desk).Select(b=>AutomationProperties.GetName(b)).OrderBy(n=>n);
            Check(names.SequenceEqual(expected.Select(i=>i.Name).OrderBy(n=>n)),label);
        }

        static void PickTile(Desk desk,Item item)
        {
            var tile=WardrobeTiles(desk).Single(b=>AutomationProperties.GetName(b)==item.Name);
            tile.BringIntoView();Pump(20);
            Click(desk.Frame,item.Name);
            Check(desk.body.Children.OfType<TextBlock>().Any(t=>t.Text==item.Name),"preview title "+item.Id);
        }

        static void CheckTryOn(Desk desk,PetState state,Item locked)
        {
            string before=state.Get(locked.Group);
            PickTile(desk,locked);
            Check(!state.Owns(locked)&&state.Get(locked.Group)==before,"locked preview leaves outfit unchanged "+locked.Id);
            Check(desk.body.Children.OfType<TextBlock>().Any(t=>t.Text.Contains("试穿中"))&&
                desk.body.Children.OfType<Button>().Any(b=>b.IsEnabled&&AutomationProperties.GetName(b)=="去抽奖"),
                "locked item shows trial and draw action "+locked.Id);
        }

        // Compare the actual preview before and after trying on the clover.
        // Use head silhouette instead of window centre: the tail shifts the
        // sprite's bounding box. Capturing only CatVisual excludes the UI.
        static byte[] WardrobePixels(Desk desk)
        {
            var cat=desk.body.Children.OfType<CatVisual>().Single();
            var visual=new DrawingVisual();
            using(var d=visual.RenderOpen())
                d.DrawRectangle(new VisualBrush(cat){ViewboxUnits=BrushMappingMode.Absolute,
                    Viewbox=new Rect(0,0,cat.ActualWidth,cat.ActualHeight)},null,new Rect(0,0,200,200));
            var bitmap=new RenderTargetBitmap(200,200,96,96,PixelFormats.Pbgra32);
            bitmap.Render(visual);
            var pixels=new byte[200*200*4];bitmap.CopyPixels(pixels,800,0);
            return pixels;
        }

        static void CloverTrial(Host h)
        {
            var p=h.Panel;var s=h.S;
            var leopard=Catalog.Find("leopard");var clover=Catalog.Find("n8");
            s.Give(leopard);
            Click(p.Frame,"衣橱");PickTile(p,leopard);Click(p.Frame,"换上");
            Click(p.Frame,"领饰");
            Check(s.Skin=="leopard"&&s.Hat==""&&s.Neck==""&&!s.Owns(clover),"Bengal before clover trial");
            var plain=WardrobePixels(p);
            CheckTryOn(p,s,clover);p.DeskTestShot("wardrobe-clover");
            var trial=WardrobePixels(p);
            double face=0,leaf=0,height=0;int rows=0,green=0;
            for(int y=0;y<200;y++){
                int left=200,right=-1;
                for(int x=0;x<200;x++){
                    int k=(y*200+x)*4;
                    if(plain[k+3]>160){left=Math.Min(left,x);right=x;}
                    if(trial[k+3]<160||trial[k+1]<trial[k+2]+25||trial[k+1]<trial[k]+25)continue;
                    if(Math.Abs(trial[k+1]-plain[k+1])+Math.Abs(trial[k+2]-plain[k+2])<40)continue;
                    leaf+=x;height+=y;green++;
                }
                if(y>=50&&y<=68&&right>left){face+=(left+right)*.5;rows++;}
            }
            Check(rows>=15&&green>40,"visible Bengal face and green clover in preview");
            face/=rows;leaf/=green;height/=green;
            Console.WriteLine("Bengal preview face x={0:F1}, clover ({1:F1}, {2:F1}) on 200px grid",face,leaf,height);
            Check(Math.Abs(leaf-face)<=5&&height>78&&height<137,"clover centred below Bengal face");
        }

        static void GalleryTrials(Desk p,PetState s)
        {
            var frame=p.Frame;var worn=s.Copy();long tickets=s.Tickets;
            var owned=new Dictionary<string,int>(s.Inventory);
            Click(frame,"衣橱");Click(frame,"头饰");Click(frame,"本期上新");
            var last=Catalog.Sets.Last();
            CheckTryOn(p,s,last[0]);
            for(int g=1;g<4;g++){
                Click(frame,Item.Groups[g+1]);
                Check(p.body.Children.OfType<TextBlock>().Any(t=>t.Text==last[g].Name),
                      "new-items tab carries the matching piece "+last[g].Id);
                Check(Elements<ScrollViewer>(p.body).Single().VerticalOffset>0,"keeps selected piece on screen "+g);
            }
            Click(frame,"主题套装");
            Check(Elements<TextBlock>(p.mask).Any(t=>t.Text==Catalog.Themes.Last()&&t.FontSize>16),
                "gallery follows the selected accessory");
            Click(p.mask,"按系列");
            string[] families={"甜味","森林","海岛","城市","岁时","星际","经典"};
            for(int k=0;k<families.Length;k++){
                Click(p.mask,families[k]);
                var titles=Elements<Button>(p.mask).Select(AutomationProperties.GetName)
                    .Where(x=>x.StartsWith("整套试穿")).ToArray();
                int start=k==6?0:30+10*k;
                Check(titles.SequenceEqual(Catalog.Themes.Skip(start).Take(k==6?30:10).Select(t=>"整套试穿"+t)),
                    "series list "+families[k]);
                var viewer=Elements<ScrollViewer>(p.mask).Single();
                viewer.ScrollToBottom();Pump(35);
                double bottom=viewer.VerticalOffset;
                Check(bottom>0,"series content scrolls "+families[k]);
                Click(p.mask,titles.Last());
                Check(Math.Abs(Elements<ScrollViewer>(p.mask).Single().VerticalOffset-bottom)<1,"keeps series scroll");
                if(k==5)p.DeskTestShot("sets-astral");
            }
            Click(p.mask,"按等级");
            for(int tier=0;tier<Item.Tiers.Length;tier++){
                Click(p.mask,Item.Tiers[tier]);
                for(int n=0;n<Catalog.Sets.Length;n++){
                    var group=Catalog.Sets[n];if(group[0].Rank!=tier)continue;
                    Click(p.mask,"整套试穿"+Catalog.Themes[n]);
                    var labels=Elements<Button>(p.mask).Where(b=>b.IsEnabled).Select(b=>AutomationProperties.GetName(b)).ToArray();
                    Check(group.All(q=>labels.Contains("试穿"+q.Name))&&labels.Contains("去抽奖")&&!labels.Contains("换上整套"),
                        "locked set only allows trial and draw "+n);
                    Check(Elements<TextBlock>(p.mask).Any(t=>t.Text==Catalog.Themes[n]&&t.FontSize>16),
                        "gallery title "+n);
                }
            }
            Click(p.mask,"去抽奖");
            Check(p.mask==null&&Elements<Button>(p.Frame).Any(b=>AutomationProperties.GetName(b)=="抽 1 次"),
                "draw action opens lottery without spending");
            Click(frame,"衣橱");Click(frame,"主题套装");Click(p.mask,"普通");
            Click(p.mask,"整套试穿"+Catalog.Themes[1]);
            var target=Catalog.Sets[1][1];
            Click(p.mask,"试穿"+target.Name);
            Check(p.mask==null&&p.body.Children.OfType<TextBlock>().Any(t=>t.Text==target.Name)&&!s.Owns(target),
                "single piece from set opens a locked preview in the wardrobe");
            Check(owned.Count==s.Inventory.Count&&owned.All(x=>s.Qty(x.Key)==x.Value)&&s.Tickets==tickets&&
                Enumerable.Range(0,5).All(g=>s.Get(g)==worn.Get(g)),"90 set previews leave inventory, tickets and equipment intact");
        }

        static Desk.SkinMotion CurrentMotion(Desk p)
        {
            return Elements<CatVisual>(p.mask).Select(v=>v.Tag).OfType<Desk.SkinMotion>().Single();
        }

        static void SkinGalleryTrials(Host host)
        {
            var p=host.Panel;var s=host.S;var frame=p.Frame;
            var before=s.Copy();long tickets=s.Tickets;
            var oldInventory=new Dictionary<string,int>(s.Inventory);
            var marks=s.NewItems.ToArray();var history=s.Recent.ToArray();
            bool paused=s.Paused;
            try{
                Click(frame,"衣橱");p.DeskTestShot("skins-entrance");
                Click(frame,"新皮肤");
                var initial=CurrentMotion(p);
                Check(initial.Running&&initial.Frame==5,"default seated preview");
                Click(p.mask,"免费赠送");
                Check(Elements<TextBlock>(p.mask).Any(t=>t.Text=="圆头耄耋")&&
                    !Elements<Button>(p.mask).Any(b=>AutomationProperties.GetName(b)=="去抽奖"),"free skin has no lottery gate");
                p.DeskTestShot("round-free");
                foreach(string face in new[]{"歪头","眯眼","舔鼻","哈气"})Click(p.mask,"预览"+face);
                p.DeskTestShot("round-hiss");
                Click(p.mask,"坐下");
                for(int group=0;group<Desk.AllSeries.Length;group++){
                    Click(p.mask,Desk.AllSeries[group]);
                    foreach(var cat in Catalog.AddedCats.Skip(group*4).Take(4)){
                        Click(p.mask,"预览"+cat.Name);
                        Check(Elements<TextBlock>(p.mask).Any(t=>t.Text==cat.Name&&t.FontSize==19),"hero "+cat.Id);
                        var theme=Elements<Button>(p.mask).Single(b=>AutomationProperties.GetName(b).StartsWith("试搭"));
                        if(cat.Id=="apricot"||cat.Id=="matcha"||cat.Id=="qinghua"||cat.Id=="sun"||cat.Id=="melon"||cat.Id=="panda"||cat.Id=="frost")p.DeskTestShot("skins-"+cat.Id);
                        Click(p.mask,AutomationProperties.GetName(theme));
                        if(cat.Id=="matcha"||cat.Id=="sun"||cat.Id=="melon"||cat.Id=="panda"||cat.Id=="frost")p.DeskTestShot("skins-themed-"+cat.Id);
                        Click(p.mask,"查看原貌");
                    }
                }
                Check(!initial.Running,"removed preview stops");
                foreach(string action in Desk.Moves806){
                    var previous=CurrentMotion(p);
                    Click(p.mask,action);
                    Check(!previous.Running,"previous move stopped "+action);
                    var anim=CurrentMotion(p);
                    Check(anim.Running==(action!="睡觉"&&action!="站立"),"animation running state "+action);
                    if(action=="走动"||action=="拍爪"){
                        int start=anim.Frame;
                        for(int i=0;i<10&&anim.Frame==start;i++)Pump(45);
                        Check(anim.Frame!=start,"preview advances "+action);
                    }
                    p.DeskTestShot("skins-motion-"+Array.IndexOf(Desk.Moves806,action));
                }
                Click(p.mask,"走动");var motion=CurrentMotion(p);
                p.Hide();Pump(50);Check(!motion.Running,"hidden preview stops");
                p.Show();Pump(80);Check(motion.Running,"visible preview resumes");
                Click(p.mask,"关闭");Check(!motion.Running&&p.mask==null,"closed preview stops");
                Check(tickets==s.Tickets&&oldInventory.Count==s.Inventory.Count&&oldInventory.All(v=>s.Qty(v.Key)==v.Value)
                    &&s.NewItems.SequenceEqual(marks)&&s.Recent.SequenceEqual(history)
                    &&Enumerable.Range(0,5).All(g=>s.Get(g)==before.Get(g)),"36 previews preserve inventory and outfit");
                s.Paused=true;
                p.Hide();host.Pet.OpenFromTest("new-skins");Pump(90);
                Check(p.IsVisible&&p.mask!=null,"preview directly from desktop pet");
                Click(p.mask,"走动");
                Check(!CurrentMotion(p).Running,"no motion while paused");
                Click(p.mask,"东方绮梦");Click(p.mask,"预览金乌曜夜");Click(p.mask,"衣橱试穿");
                Check(p.mask==null&&p.body.Children.OfType<TextBlock>().Any(t=>t.Text=="金乌曜夜")
                    &&s.Skin==before.Skin&&!s.Owns(Catalog.Find("sun")),"locked preview in closet");
                s.Paused=paused;
                Click(frame,"新皮肤");Click(p.mask,"去抽奖");
                Click(frame,"猫咪奖池  ·  66 款  ›");
                for(int rank=0;rank<5;rank++){
                    Click(p.mask,Item.Tiers[rank]);
                    var ids=Elements<Button>(p.mask).Select(AutomationProperties.GetName).ToList();
                    Check(!ids.Contains("圆头耄耋")&&Catalog.DrawCats.Where(i=>i.Rank==rank).All(i=>ids.Contains(i.Name)),"pool completeness "+rank);
                    if(rank==3)p.DeskTestShot("skins-pool");
                }
                Click(p.mask,"金乌曜夜");
                Check(s.Tickets==tickets&&!s.Owns(Catalog.Find("sun")),"no automatic draw");
                s.Give(Catalog.Find("sun"));s.Give(Catalog.Find("sun"));s.Give(Catalog.Find("n8"));s.Neck="n8";
                Click(frame,"新皮肤");Click(p.mask,"试搭  ·  凤凰日出");Click(p.mask,"换上皮肤");
                var saved=host.Data.Load();
                Check(p.mask==null&&s.Skin=="sun"&&s.Neck=="n8"&&saved.Skin=="sun"&&saved.Neck=="n8"&&
                    saved.Qty("sun")==2&&saved.Tickets==tickets&&!saved.NewItems.Contains("sun"),"equipped real owned skin only");
                Click(frame,"新皮肤");
                Check(Elements<Button>(p.mask).Any(b=>!b.IsEnabled&&AutomationProperties.GetName(b)=="当前皮肤"),"active state");
                Click(p.mask,"关闭");
                Console.WriteLine("PASS gifted round skin and four expressions, 36 skin previews, 36 themed previews, 5 moves, pause/hide/close, 66 pool entries, locked/owned/saved outfits");
            }finally{
                s.Paused=paused;s.Assign(before);s.Inventory=oldInventory;s.NewItems=marks.ToList();s.Recent=history.ToList();
                host.Change();host.Save();
            }
        }

        static void WardrobeFlow(Host h)
        {
            // Run before the first random draw, when locked fixtures are
            // deterministic. Return the walkthrough's starter items intact.
            var s=h.S;var p=h.Panel;var frame=p.Frame;
            var outfit=s.Copy();var inventory=new Dictionary<string,int>(s.Inventory);
            var marks=new List<string>(s.NewItems);var recent=new List<string>(s.Recent);
            var looks=new List<Outfit>(s.Looks);
            try{
                CloverTrial(h);GalleryTrials(p,s);SkinGalleryTrials(h);
                string[] ids={"melon","h78","n72","e66","p92"};
                int[] counts={24,60,60,60,60};
                for(int g=0;g<ids.Length;g++){
                    var all=Catalog.All.Where(i=>i.Group==g).ToArray();
                    var added=all.Where(Season833.Latest).ToArray();
                    var target=Catalog.Find(ids[g]);
                    Check(added.Length==counts[g]&&added.Contains(target),"release catalog "+g);
                    Click(frame,"衣橱");if(g>0)Click(frame,Item.Groups[g]);
                    CheckTiles(p,all,"all items after navigation "+g);
                    Click(frame,"只看拥有");CheckTiles(p,all.Where(s.Owns),"owned filter "+g);
                    Click(frame,"全部等级   ⌄");Click(frame,"传说");
                    Click(frame,g==0?"近期猫咪":"本期上新");
                    CheckTiles(p,added,"release includes locked items and resets old filters "+g);
                    var first=AutomationProperties.GetName(WardrobeTiles(p).First());
                    Check(p.body.Children.OfType<TextBlock>().Any(t=>t.Text==first),"first release preview "+g);
                    p.DeskTestShot("wardrobe-new-"+g);
                    CheckTryOn(p,s,added.Last(i=>!s.Owns(i)));
                    Click(frame,"只看拥有");
                    CheckTiles(p,added.Where(s.Owns),"owned release items "+g);
                    Click(frame,"查看全部上新");
                    CheckTiles(p,added,"restore release items "+g);
                    Click(frame,g==0?"近期猫咪":"本期上新");CheckTiles(p,all,"leave release filter "+g);
                    Click(frame,g==0?"近期猫咪":"本期上新");
                    // Finish on the target tier so the ownership toggle below
                    // also verifies all three filters at the same time.
                    string current="全部等级";
                    foreach(var rank in Enumerable.Range(0,Item.Tiers.Length).OrderBy(r=>r==target.Rank)){
                        Click(frame,current+"   ⌄");current=Item.Tiers[rank];Click(frame,current);
                        CheckTiles(p,added.Where(i=>i.Rank==rank),"release tier "+g+"/"+rank);
                    }
                    s.Give(target);
                    Click(frame,"只看拥有");
                    var ownedAtRank=added.Where(i=>i.Rank==target.Rank&&s.Owns(i)).ToArray();
                    CheckTiles(p,ownedAtRank,"release with tier and ownership "+g);
                    Check(s.NewItems.Contains(target.Id),"opening filters keeps unread mark "+g);
                    PickTile(p,target);Check(!s.NewItems.Contains(target.Id),"tile clears unread only "+g);
                    CheckTiles(p,ownedAtRank,"read item is still a release item "+g);
                    Click(frame,"换上");Check(s.Get(g)==target.Id,"wear release item "+g);
                    if(g>0){
                        Click(frame,"取下");
                        Check(s.Get(g)==""&&p.body.Children.OfType<TextBlock>().Any(t=>t.Text=="选择下方"+Item.Groups[g]+"试穿"),
                            "removing item clears preview "+g);
                        PickTile(p,target);Click(frame,"换上");
                    }
                }
                Click(frame,"我的搭配");Click(frame,"保存当前搭配");
                Check(s.Looks.Count==1&&Enumerable.Range(0,5).All(g=>s.Looks[0].Get(g)==ids[g]),"save new outfit");
                p.DeskTestShot("wardrobe-outfit");
                Click(frame,"取下所有装饰");
                Check(s.Skin==ids[0]&&Enumerable.Range(1,4).All(g=>s.Get(g)==""),"remove new accessories together");
                long tickets=s.Tickets;
                Click(frame,"主题套装");Click(p.mask,"普通");Click(p.mask,"整套试穿"+Catalog.Themes[32]);
                p.DeskTestShot("wardrobe-complete804");
                Click(p.mask,"换上整套");
                var active=h.Data.Load();
                Check(p.mask==null&&tickets==s.Tickets&&Enumerable.Range(0,5).All(g=>s.Get(g)==ids[g]&&active.Get(g)==ids[g]),
                    "one click wears four pieces, keeps the cat and saves without spending");
                Click(frame,"主题套装");
                Check(Elements<Button>(p.mask).Any(b=>!b.IsEnabled&&AutomationProperties.GetName(b)=="整套已穿戴"),
                      "no duplicate wear action");
                Click(p.mask,"试穿"+Catalog.Sets[32][2].Name);
                Click(frame,"我的搭配");Click(frame,"取下所有装饰");
                Click(frame,"我的搭配");Click(frame,"换上搭配");
                var saved=h.Data.Load();
                Check(saved.Looks.Count==1&&Enumerable.Range(0,5).All(g=>s.Get(g)==ids[g]&&
                    saved.Get(g)==ids[g]&&saved.Looks[0].Get(g)==ids[g]),"restore and persist complete new outfit");
                Console.WriteLine("PASS wardrobe releases, five categories, locked clover trial and complete outfit");
            }finally{
                s.Assign(outfit);s.Inventory=inventory;s.NewItems=marks;s.Recent=recent;s.Looks=looks;
                h.Change();h.Save();
            }
        }
    }
}
