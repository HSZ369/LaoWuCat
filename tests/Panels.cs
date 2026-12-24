using System;
using System.IO;
using System.Windows;
using System.Linq;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Threading;

namespace LaoWuCat
{
    partial class Desk
    {
        internal void Snap(string name,int p,int tab){
            Navigate(p,tab);
            DeskTestShot(name);
        }
        internal void DeskTestShot(string name)
        {
            Frame.UpdateLayout();
            Checks.Capture(Frame,"work/"+name,(int)Frame.Width,(int)Frame.Height);
        }
        internal void Shots()
        {
            Snap("start",0,0);
            s.Total=39286;s.Today=1286;
            s.Love=42;s.Hat="h1";s.Neck="n0";s.Prop="p0";s.Effect="e0";
            foreach(string id in new[]{s.Hat,s.Neck,s.Prop,s.Effect,"cow","calico","rag","h4","h12","h26","h17","h2"})s.Give(Catalog.Find(id));
            s.Inventory["blue"]=4;s.Inventory["cow"]=2;
            s.Recent.Clear();s.Recent.AddRange(new[]{"blue","h12","n0","p0","e0","h1","rag"});
            s.NewItems.Clear();s.NewItems.Add("h17");
            s.Skin="blue";s.Draws=16;s.Pity=4;
            for(int i=0;i<7;i++)s.Days[PetState.Key(DateTime.Today.AddDays(-i))]=new long[]{1286,2166,1206,806,1585,1798,2439}[i];
            Snap("home",0,0);Snap("closet",1,0);Snap("hats",1,1);
            SetGallery(0);DeskTestShot("set0");SetGallery(16);DeskTestShot("set16");SetGallery(22);DeskTestShot("set22");SetGallery(26);DeskTestShot("set26");SetGallery(29);DeskTestShot("set29");Dismiss();
            Snap("draw",2,0);Snap("forge",2,1);
            slots.AddRange(host.Game.Fill(0,slots));Build();DeskTestShot("filled");
            Snap("album",3,0);Snap("stats",3,1);Snap("settings",4,0);Snap("news",4,1);
            s.Mini=true;Build();DeskTestShot("mini");s.Mini=false;
        }
    }

    partial class Checks
    {
        static void Panels()
        {
            var folder=Path.GetFullPath("work/test-"+Guid.NewGuid().ToString("N"));
            UpdateClient.DataDirectory=Path.Combine(folder,"Updates");
            var h=new Host(folder);h.Panel.Shots();h.Cleanup();
            Console.WriteLine("OK rendered all WPF pages");
        }
    }
}
