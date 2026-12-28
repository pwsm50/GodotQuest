using System.Text.Json;
using CampCheck.Game;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Takes one layout, made on a wide monitor and saved the old way, to other screens and back: CAMP_CHECK_LAYOUT_ONLY=1 with
/// --self-test, or CAMP_CHECK_ONLINE_ONLY=layout on a server. It needs a display, because it resizes the game's window.
/// </summary>
internal static class ScreenLayoutChecks
{
    private static readonly Vector2I Wide=new(3435,1367),Laptop=new(1905,995);

    /// <summary>Before the world is made, so that its windows read this layout and not the player's.</summary>
    internal static void Prepare()
    {
        string folder=Directory.CreateTempSubdirectory("eq-layout-").FullName;
        FloatingPanel.TestFolder=folder;
        File.WriteAllText(Path.Combine(folder,"floating-panels.cfg"),"""
            [player]
            scale=0.88
            anchor=Vector2(0.3888158, 0.77462685)
            [target]
            scale=0.88
            anchor=Vector2(0.5200658, 0.75854546)
            [debuffs]
            scale=0.88
            anchor=Vector2(0.7675079, 0.17224199)
            [LootRoot]
            scale=0.6
            anchor=Vector2(0.6954322, 0.39987305)
            [RaidList]
            anchor=Vector2(0.00038535646, 0)
            layout=Vector2i(4, 1)
            [Experience]
            anchor=Vector2(0.5, 0.87)
            size=Vector2(800, 40)
            [minimap]
            scale=0.9899886
            anchor=Vector2(0.9689713, 0.0375)
            """);
        // What the interface editor once did to the layer of the hotbars.
        File.WriteAllText(Path.Combine(folder,"ui_layout.cfg"),"[actionbar]\nx=0.0\ny=0.0\nw=3440.0\nh=1440.0\ncustomized=true\nlocked=false\nhidden=false\n");
        File.WriteAllText(Path.Combine(folder,"chat.json"),"""
            [{"Title":"General","X":0,"Y":1105,"W":620,"H":335,"Mask":2047},{"Title":"Chat 2","X":620,"Y":1225,"W":490,"H":215,"Mask":16383},{"Title":"Chat 3","X":0,"Y":885,"W":440,"H":220,"Mask":16383}]
            """);
    }

    internal static async Task Run(WorldSession world,Action<bool,string> check,Func<string,Task> picture)
    {
        var game=world.Gameplay!;
        string folder=FloatingPanel.TestFolder!;
        var window=game.GetWindow();
        var view=game.GetViewport();
        var tree=game.GetTree();
        var first=window.Size;
        async Task Frames(int n=4) { for(int i=0;i<n;i++) await game.ToSignal(tree,SceneTree.SignalName.ProcessFrame); }
        async Task Resize(Vector2I size)
        {
            window.Size=size;
            for(int i=0;i<60 && window.Size!=size;i++) await Frames(1);
            await Frames(6);
        }
        Vector2 Screen()=>view.GetVisibleRect().Size;
        Control Hud(string id)=>world.Hud.GetEditablePanels().Single(p=>p.Id==id).Control;
        Control Bar(int i)=>game.ActionBar.SlotButtonForTest(0,i).GetParent<Control>();
        Dictionary<string,Rect2> Rects()
        {
            var all=new Dictionary<string,Rect2>();
            for(int i=0;i<game.ActionBar.PageCount;i++) all["bar "+i]=Bar(i).GetGlobalRect();
            int chat=0;
            foreach(var panel in game.Chat.PanelsForTest) all["chat "+chat++]=panel.GetGlobalRect();
            // The text about a new level is as high as what it says, so only its place counts.
            foreach(var (id,_,control) in world.Hud.GetEditablePanels()) if(id!="hud_info") all[id]=id=="hud_levelup" ? new(control.GlobalPosition,new(control.Size.X,0)) : control.GetGlobalRect();
            var parties=game.GetChildren().OfType<PartyWindows>().Single();
            all["group"]=parties.PartyForTest.GetGlobalRect();
            all["raid"]=parties.RaidForTest.GetGlobalRect();
            all["loot"]=((Control)game.LootPanel.FindChild("LootRoot",true,false)).GetChild<Control>(0).GetGlobalRect();
            all["sheet"]=game.Sheet.GetNode<Control>("CharacterSheetRoot").GetChild<Control>(0).GetGlobalRect();
            return all;
        }
        void Same(Dictionary<string,Rect2> a,Dictionary<string,Rect2> b,string what,params string[] except)
        {
            var moved=a.Keys.Except(except).Where(k=>!b.TryGetValue(k,out var r) || !r.IsEqualApprox(a[k])).ToList();
            check(moved.Count==0 && b.Count==a.Count,what+string.Concat(moved.Select(k=>$"  [{k}: {a[k]} / {b.GetValueOrDefault(k)}]")));
        }
        async Task Haul(Vector2 from,Vector2 by)
        {
            async Task Move(Vector2 at,bool held) { view.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at,ButtonMask=held?MouseButtonMask.Left:0},true); await Frames(2); }
            async Task Button(Vector2 at,bool down) { view.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=down},true); await Frames(2); }
            await Move(from,false); await Button(from,true); await Move(from+by/2,true); await Move(from+by,true); await Button(from+by,false);
        }

        await Resize(Wide);
        game.ActionBar.Restore(JsonSerializer.Deserialize<HotbarSave[]>("""
            [{"X":0.50357145,"Y":1.0012375,"Scale":0.81978536},{"X":0.5027322,"Y":0.95797104,"Scale":0.8210252},{"X":0.50313073,"Y":0.90909094,"Scale":0.84615386}]
            """),[]);
        game.Chat.LoadLayout(Path.Combine(folder,"chat.json"));
        await Frames();
        await picture("layout-wide");
        var wide=Rects();
        foreach(var (name,r) in wide) GD.Print($"LAYOUT      {name,-22} {r}");
        var screen=Screen();
        check(Math.Abs(screen.X-3619)<2 && screen.Y==1440,"the wide screen is "+screen);
        check(wide["bar 0"].End.Y==1440 && Math.Abs(wide["bar 0"].Position.X-1365)<=10,"an old hotbar is where it was on the wide screen");
        check(wide["chat 0"]==new Rect2(0,1105,620,335) && wide["chat 1"]==new Rect2(620,1225,490,215) && wide["chat 2"]==new Rect2(0,885,440,220),"old chat windows are where they were");
        check((wide["hud_player"].Position-(new Vector2(screen.X,1440)-wide["hud_player"].Size)*new Vector2(.3888158f,.77462685f)).Length()<5,"an old player frame is where it was");

        string[] bottom=["bar 0","bar 1","bar 2","hud_player","hud_target","hud_experience"],chats=["chat 0","chat 1","chat 2"];
        foreach(var size in new Vector2I[]{Laptop,new(1920,1080),new(1280,1024),new(1280,720),new(2560,1080),new(5120,1440),new(3440,1440)})
        {
            await Resize(size);
            var now=Rects();
            screen=Screen();
            var full=new Rect2(Vector2.Zero,screen);
            var outside=now.Where(r=>!full.Grow(.1f).Encloses(r.Value)).Select(r=>r.Key).ToList();
            check(outside.Count==0,$"{size}: everything is on the screen of {screen}  {string.Join(", ",outside)}");
            foreach(var together in new[]{bottom,chats})
            {
                var by=together.Select(k=>now[k].Position-wide[k].Position).ToArray();
                check(by.All(b=>(b-by[0]).Abs() is {X:<=5,Y:<=5}),$"{size}: {string.Join(", ",together)} keep their places to each other");
            }
            check(now["chat 0"].Position.X==0 && screen.Y-now["chat 0"].End.Y<5 && screen.Y-now["bar 0"].End.Y<5,$"{size}: chat and hotbars stay at the edge");
            check(Math.Abs(screen.X-now["hud_minimap"].End.X-(3619-wide["hud_minimap"].End.X))<=6 && Math.Abs(now["hud_minimap"].Position.Y-wide["hud_minimap"].Position.Y)<=5,$"{size}: the mini map stays in its corner");
            var names=bottom.Concat(chats).Concat(["hud_minimap","hud_perf","hud_compass","hud_debuffs","hud_options"]).ToArray();
            var over=(from a in names from b in names where string.CompareOrdinal(a,b)<0 && !wide[a].Grow(-3).Intersects(wide[b].Grow(-3)) && now[a].Grow(-3).Intersects(now[b].Grow(-3)) select a+" on "+b).ToList();
            check(over.Count==0,$"{size}: nothing new overlaps  {string.Join(", ",over)}");
            await picture($"layout-{size.X}x{size.Y}");
            await Resize(Wide);
            Same(wide,Rects(),$"back from {size}, the wide layout is the same");
        }

        // The interface editor must not pin anything to the size of the screen.
        game.UiEdit.EnterEditMode(); await Frames();
        game.UiEdit.ExitEditMode(); await Frames();
        Same(wide,Rects(),"opening and closing the interface editor moves nothing");
        await Resize(Laptop);
        var small=Rects();
        game.UiEdit.EnterEditMode(); await Frames();
        game.UiEdit.ExitEditMode(); await Frames();
        Same(small,Rects(),"nor on the smaller screen");

        // Changes on the small screen, with the pointer.
        await Haul(Bar(2).GetGlobalRect().Position+new Vector2(40,2)+new Vector2(0,20),new(-300,-200));
        await Haul(game.Chat.PanelsForTest[2].GetGlobalRect().Position+new Vector2(60,14),new(500,-300));
        var frame=Hud("hud_minimap");
        FloatingPanel.Of(frame)!.MoveTo(new(900,400));
        FloatingPanel.Of(frame)!.Save();
        var bar=Hud("hud_experience").GetGlobalRect();
        check(bar.Size==new Vector2(800,40),"the experience bar keeps its old size  "+bar.Size);
        await Haul(new(bar.End.X-2,bar.GetCenter().Y),new(-300,0));
        check(Hud("hud_experience").GetGlobalRect()==new Rect2(bar.Position,new(500,40)),"and is stretched on the small screen");
        await Haul(bar.Position+new Vector2(100,20),new(0,-500));
        game.UiEdit.EnterEditMode(); await Frames();
        var before=Hud("hud_player").GetGlobalRect();
        await Haul(before.GetCenter(),new(-200,-100));
        game.UiEdit.ExitEditMode(); await Frames();
        var changed=Rects();
        string[] touched=["bar 2","chat 2","hud_minimap","hud_player","hud_experience"];
        check(touched.All(k=>changed[k].Position.DistanceTo(small[k].Position)>50),"windows can be moved on the small screen  "+string.Join(", ",touched.Where(k=>changed[k].Position.DistanceTo(small[k].Position)<=50)));
        check((changed["hud_player"].Position-before.Position-new Vector2(-200,-100)).Length()<8 && (changed["hud_player"].Size-before.Size).Length()<6,"the interface editor moves a window without changing its size");
        Same(small,changed,"the others stay",touched);
        await picture("layout-changed");
        await Resize(Wide);
        Same(wide,Rects(),"moving windows on the small screen leaves the wide layout alone");
        await Resize(new(1920,1080));
        var alike=Rects();
        check(Math.Abs(alike["chat 2"].Position.X-changed["chat 2"].Position.X)<=5,"a screen of a similar shape shares the changes");
        await Resize(Laptop);
        Same(changed,Rects(),"the small screen keeps its changes");

        // Saved and read again.
        var bars=JsonSerializer.Deserialize<HotbarSave[]>(JsonSerializer.Serialize(game.ActionBar.Snapshot()));
        game.ActionBar.Restore(bars,[]);
        game.Chat.LoadLayout(Path.Combine(folder,"chat.json"));
        await Frames();
        Same(changed,Rects(),"hotbars and chat come back from their files");
        await Resize(Wide);
        Same(wide,Rects(),"also on the wide screen");
        var config=new ConfigFile();
        config.Load(FloatingPanel.FileName);
        check(ScreenPlaces.Read(config,"minimap")?.Count==2 && ScreenPlaces.Read(config,"player")?.Count==2 && ScreenPlaces.Read(config,"target")==null,"only what was moved is written, once for each shape");

        // A change on the wide screen does not reach a small layout of its own, and reaches what follows.
        FloatingPanel.Of(Hud("hud_target"))!.MoveTo(new(1500,900));
        await Resize(Laptop);
        var last=Rects();
        check(last["hud_target"].Position!=changed["hud_target"].Position && last["hud_minimap"]==changed["hud_minimap"],"a window that was never moved here follows the wide layout");
        await Resize(first);
    }
}
