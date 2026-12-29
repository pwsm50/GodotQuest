using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Windows that snap to each other, with real drags of the pointer. Part of the layout checks, or alone with
/// CAMP_CHECK_LAYOUT_ONLY=snap and CAMP_CHECK_ONLINE_ONLY=snap. They need a display.
/// </summary>
internal static class SnapChecks
{
    internal static async Task Run(WorldSession world,Action<bool,string> check,Func<string,Task> show)
    {
        // Only the pictures have to be drawn. Without a graphics card everything else would wait for that.
        async Task picture(string name)
        {
            RenderingServer.RenderLoopEnabled=true;
            await show(name);
            RenderingServer.RenderLoopEnabled=false;
        }
        RenderingServer.RenderLoopEnabled=false;
        try { await Try(world,check,picture); }
        finally { RenderingServer.RenderLoopEnabled=true; }
    }

    private static async Task Try(WorldSession world,Action<bool,string> check,Func<string,Task> picture)
    {
        var game=world.Gameplay!;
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
        async Task Move(Vector2 at,bool held,bool ctrl) { view.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at,ButtonMask=held?MouseButtonMask.Left:0,CtrlPressed=ctrl},true); await Frames(2); }
        async Task Button(Vector2 at,bool down,bool ctrl) { view.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=down,CtrlPressed=ctrl},true); await Frames(2); }
        async Task Haul(Vector2 from,Vector2 by,bool ctrl=false,Func<Task>? before=null)
        {
            await Move(from,false,ctrl); await Button(from,true,ctrl); await Move(from+by/2,true,ctrl); await Move(from+by,true,ctrl);
            if(before!=null) await before();
            await Button(from+by,false,ctrl);
            await Frames();
        }
        async Task Ctrl(bool down) { view.PushInput(new InputEventKey{Keycode=Key.Ctrl,PhysicalKeycode=Key.Ctrl,Pressed=down,CtrlPressed=down},true); await Frames(2); }
        Control Hud(string id)=>world.Hud.GetEditablePanels().Single(p=>p.Id==id).Control;
        Control Bar(int i)=>game.ActionBar.SlotButtonForTest(0,i).GetParent<Control>();
        Control Chat(int i)=>game.Chat.PanelsForTest[i];
        static Rect2 Area(Control c)=>c.GetGlobalRect();
        static bool Near(float a,float b)=>Math.Abs(a-b)<.1f;
        // Where the pointer takes hold: beside the title of a chat window, in the frame of a hotbar, in the middle of the rest.
        Vector2 Hold(Control c)=>game.Chat.PanelsForTest.Contains(c) ? Area(c).Position+new Vector2(150,14) : c==Bar(0) || c==Bar(1) ? Area(c).Position+new Vector2(40,40) : Area(c).GetCenter();
        // Drags a window until its upper left corner is there.
        Task Put(Control c,Vector2 at,bool ctrl=false,Func<Task>? before=null)=>Haul(Hold(c),at-Area(c).Position,ctrl,before);
        void Place(Control c,Vector2 at) { FloatingPanel.Of(c)!.MoveTo(c.GetParent<Control>().GetGlobalTransform().AffineInverse()*at); FloatingPanel.Of(c)!.Save(); }

        await Resize(new(1920,1080));
        var screen=view.GetVisibleRect().Size;
        // Away with everything that could be in the way.
        foreach(var (id,_,control) in world.Hud.GetEditablePanels())
            if(id is not ("hud_player" or "hud_target" or "hud_compass" or "hud_minimap" or "hud_experience")) game.UiEdit.SetHidden(id,true);
        game.ActionBar.Restore([new() { X=.95f,Y=.05f,Columns=6 },new() { X=.95f,Y=.35f,Columns=6 }],[]);
        game.Chat.NewWindow("Combat"); game.Chat.NewWindow("Talk");
        while(game.Chat.WindowCount<3) game.Chat.NewWindow();
        await Frames();
        Place(Hud("hud_player"),new(1000,1200)); Place(Hud("hud_target"),new(1600,1200));
        Place(Hud("hud_compass"),new(900,20)); Place(Hud("hud_minimap"),new(20,20)); Place(Hud("hud_experience"),new(900,1390));
        await Frames();
        await Put(Chat(0),new(300,900)); await Put(Chat(1),new(1000,500)); await Put(Chat(2),new(1700,500));
        // Another width, so that there is something to match.
        await Haul(new(Area(Chat(0)).End.X-2,Area(Chat(0)).GetCenter().Y),new(130,0));
        var (a,b,c)=(Chat(0),Chat(1),Chat(2));
        check(Area(a).Size.X!=Area(b).Size.X && !WindowSnap.Grouped(a) && !WindowSnap.Grouped(b),$"to begin with nothing is together  {Area(a)} {Area(b)} {Area(c)}");

        // Only Ctrl makes a window snap, and it counts at once, also while the mouse stands still.
        var near=new Vector2(Area(a).Position.X+30,Area(a).Position.Y-Area(b).Size.Y-12);
        await Put(b,near,before: async ()=>
        {
            check(WindowSnap.LandingForTest==null,"without Ctrl there is no outline");
            await Ctrl(true); check(WindowSnap.LandingForTest!=null,"Ctrl on the way shows it at once");
            await Ctrl(false); check(WindowSnap.LandingForTest==null,"and letting go of Ctrl takes it away");
        });
        check(!WindowSnap.Grouped(b) && Area(b).Position.DistanceTo(near)<5,$"without Ctrl it stays where it is dropped  {Area(b)} at {near}");
        // Above another one, with the outline on the way.
        await Put(b,near,true,async ()=>
        {
            check(WindowSnap.LandingForTest is {} there && Near(there.Size.X,Area(a).Size.X) && Near(there.End.Y,Area(a).Position.Y),"an outline shows where it goes  "+WindowSnap.LandingForTest);
            await picture("snap-outline");
        });
        void Above(string what)=>check(Near(Area(b).End.Y,Area(a).Position.Y) && Near(Area(b).Position.X,Area(a).Position.X) && Near(Area(b).Size.X,Area(a).Size.X) && WindowSnap.Together(a,b),$"{what}  {Area(b)} on {Area(a)}");
        Above("a window lies on top of the other and is as wide");
        await picture("snap-stack");

        var (was,other)=(Area(a).Position,Area(b).Position);
        await Haul(Hold(a),new(200,-100));
        check((Area(a).Position-was-new Vector2(200,-100)).Length()<5 && Near(Area(b).Position.X-other.X,Area(a).Position.X-was.X),"both move with the first");
        Above("and stay together");
        await Haul(Hold(b),new(-100,60));
        Above("they move with the second too");
        await Haul(Hold(a),new(0,2000));
        check(Area(a).End.Y<=screen.Y+.1f,"the group stops at the edge of the screen");
        await Haul(Hold(a),new(0,-2000));
        check(Area(b).Position.Y>=-.1f && Area(b).Position.Y<5,"also at the top, where the other one arrives first  "+Area(b));
        Above("still together");
        await Haul(Hold(a),new(0,400));

        // Pulling one side takes the neighbour along.
        await Haul(new(Area(a).End.X-2,Area(a).GetCenter().Y),new(80,0));
        Above("a wider window makes its neighbour wider");
        await Haul(new(Area(b).GetCenter().X+60,Area(b).Position.Y+2),new(0,40));
        Above("a lower one stays on the other");

        // A third one, beside, takes the height. Then all three.
        await Put(c,new(Area(a).End.X+11,Area(a).Position.Y+9),true);
        check(Near(Area(c).Position.X,Area(a).End.X) && Near(Area(c).Position.Y,Area(a).Position.Y) && Near(Area(c).Size.Y,Area(a).Size.Y),$"beside another one it takes the height  {Area(c)} at {Area(a)}");
        var all=new[] { a,b,c }.Select(w=>Area(w).Position).ToArray();
        await Haul(Hold(c),new(-150,50));
        check(new[] { a,b,c }.Select((w,i)=>Area(w).Position-all[i]).All(d=>(d-new Vector2(-150,50)).Length()<5),"three move as one");
        await picture("snap-three");

        // Ctrl takes one out, and it can snap somewhere else in the same pull.
        var stays=Area(a);
        await Put(b,Area(b).Position+new Vector2(0,-90),true);
        check(!WindowSnap.Grouped(b) && WindowSnap.Together(a,c) && Area(a)==stays && Area(b).End.Y<Area(a).Position.Y-50,"with Ctrl it leaves the group");
        await Put(b,new(Area(a).Position.X+30,Area(a).Position.Y-Area(b).Size.Y-12),true);
        await Put(b,new(Area(c).Position.X+12,Area(c).End.Y+8),true);
        check(WindowSnap.Together(b,c) && Near(Area(b).Position.Y,Area(c).End.Y) && Near(Area(b).Size.X,Area(c).Size.X) && Area(a)==stays,$"and goes from one edge to another  {Area(b)} under {Area(c)}");
        await Put(b,new(1000,300),true);
        check(!WindowSnap.Grouped(b) && WindowSnap.Together(a,c),"and out again");
        await Haul(Hold(a),new(50,50));
        check(Near(Area(c).Position.X,Area(a).End.X) && WindowSnap.Together(a,c),"the rest stays together");

        // Tabs still work, and the tab in front holds the group.
        await Put(b,Area(a).Position+new Vector2(-20,60));
        check(!b.Visible ^ !a.Visible && !WindowSnap.Grouped(a)^!WindowSnap.Grouped(b),"in the middle of another chat window it becomes a tab");
        var front=a.Visible ? a : b;
        await Haul(Area(front).Position+new Vector2(Area(front).Size.X-130,14),new(-60,30));
        check(Near(Area(c).Position.X,Area(front).End.X) && Near(Area(c).Size.Y,Area(front).Size.Y),"and the group goes on with the tab in front");

        // The layout comes back from the files.
        var before=new[] { front,c }.Select(Area).ToArray();
        FloatingPanel.ReadAll();
        await Frames();
        check(new[] { front,c }.Select(Area).SequenceEqual(before) && WindowSnap.Together(front,c),"the group is read again from the file");
        await Resize(new(1280,1024));
        check(Near(Area(c).Position.X,Area(front).End.X) && Near(Area(c).Position.Y,Area(front).Position.Y),"another screen keeps it together");
        await Resize(new(1920,1080));
        check(new[] { front,c }.Select(Area).Zip(before).All(p=>p.First.IsEqualApprox(p.Second)),"and back it is where it was");

        // Hotbars wrap to the size, windows of the HUD are scaled, also with another UI scale.
        var bar=Bar(0);
        await Put(bar,new(Area(c).Position.X+8,Area(c).Position.Y-Area(bar).Size.Y-10),true);
        check(Near(Area(bar).End.Y,Area(c).Position.Y) && Near(Area(bar).Size.X,Area(c).Size.X),$"a hotbar gets as wide as a chat window  {Area(bar)} on {Area(c)}");
        await Put(Bar(1),new(Area(bar).Position.X-7,Area(bar).Position.Y-Area(Bar(1)).Size.Y-6),true);
        check(Near(Area(Bar(1)).End.Y,Area(bar).Position.Y) && Area(Bar(1)).Size.IsEqualApprox(Area(bar).Size),"two hotbars get the same size");
        var saved=game.ActionBar.Snapshot();
        var bars=new[] { Bar(0),Bar(1) }.Select(Area).ToArray();
        game.ActionBar.Restore(saved,[]);
        await Frames();
        check(new[] { Bar(0),Bar(1) }.Select(Area).Zip(bars).All(p=>p.First.IsEqualApprox(p.Second)) && WindowSnap.Together(Bar(0),c),"hotbars come back into their group");
        await picture("snap-hotbars");

        var (player,target)=(Hud("hud_player"),Hud("hud_target"));
        game.SelectTarget(null,self:true);
        await Frames(10);
        world.Hud.SetUiScale(90);
        await Frames();
        await Put(target,new(Area(player).End.X+9,Area(player).Position.Y+14),true);
        check(Near(Area(target).Position.X,Area(player).End.X) && Near(Area(target).Position.Y,Area(player).Position.Y) && Near(Area(target).Size.Y,Area(player).Size.Y),$"the target frame gets as high as the player's, at a UI scale of 90%  {Area(target)} at {Area(player)}");
        await Haul(Hold(player),new(-83,-37));
        check(Near(Area(target).Position.X,Area(player).End.X) && Near(Area(target).Position.Y,Area(player).Position.Y),"and moves with it");
        var experience=Hud("hud_experience");
        await Put(experience,new(Area(player).Position.X+5,Area(player).End.Y+9),true);
        check(Near(Area(experience).Size.X,Area(player).Size.X) && Near(Area(experience).Position.Y,Area(player).End.Y),$"the experience bar gets as wide as the frame above it  {Area(experience)}");
        world.Hud.SetUiScale(100);
        await Frames();
        check(Near(Area(experience).Position.Y,Area(player).End.Y) && Near(Area(experience).Size.X,Area(player).Size.X) && Near(Area(target).Position.X,Area(player).End.X),"another UI scale keeps them together");
        await picture("snap-hud");

        // The compass only lies above or below.
        var (compass,map)=(Hud("hud_compass"),Hud("hud_minimap"));
        await Put(compass,new(Area(map).End.X+10,Area(map).Position.Y+30),true);
        check(!WindowSnap.Grouped(compass),"the compass does not snap to the side of a window");
        await Put(compass,new(Area(map).Position.X+6,Area(map).End.Y+10),true);
        check(WindowSnap.Together(compass,map) && Near(Area(compass).Position.Y,Area(map).End.Y) && Area(compass).Size.X>Area(compass).Size.Y*3,$"but below it  {Area(compass)} at {Area(map)}");

        // The interface editor moves groups too.
        game.UiEdit.EnterEditMode(); await Frames();
        var (one,two)=(Area(player).Position,Area(target).Position);
        await Haul(Area(player).GetCenter(),new(40,-60));
        check(Area(player).Position.DistanceTo(one)>50 && (Area(player).Position-one-Area(target).Position+two).Length()<.1f,$"the interface editor moves the group  {one} {two} to {Area(player)} {Area(target)}, {target.IsVisibleInTree()}");
        await Haul(Area(target).GetCenter(),new(150,-60),true);
        check(!WindowSnap.Grouped(target) && WindowSnap.Together(player,experience),"and takes one out with Ctrl");
        game.UiEdit.ExitEditMode(); await Frames();

        // The effects of a target hang outside of its frame, and what is snapped there leaves them room.
        await Put(target,new(1400,700));
        var frame=(PlayerFrame)target;
        var effects=(List<ActiveEffect>)game.Character.ActiveEffects;
        // The frame shows them a little later, and then the group moves for a moment.
        async Task Settle() { ulong end=Time.GetTicksMsec()+600; while(Time.GetTicksMsec()<end) await Frames(1); }
        async Task Show(int n)
        {
            effects.RemoveAll(e=>e.Name.StartsWith("Test "));
            effects.AddRange(Enumerable.Range(0,n).Select(i=>new ActiveEffect { Id="slow",Name="Test "+i,DurationSeconds=300,RemainingSeconds=300,IsDebuff=true }));
            await Settle();
        }
        foreach(bool over in new[] { false,true })
        {
            string where=over ? "above" : "below";
            await Show(0);
            frame.PlaceEffectsForTest(over); await Frames();
            await Put(player,new(Area(target).Position.X+6,over ? Area(target).Position.Y-Area(player).Size.Y-9 : Area(target).End.Y+9),true);
            float Free()=>over ? Area(target).Position.Y-Area(player).End.Y : Area(player).Position.Y-Area(target).End.Y;
            bool Seen()=>frame.EffectsForTest.Size.Y>10 && !frame.EffectsForTest.Intersects(Area(player));
            float row=Free();
            check(WindowSnap.Together(player,target) && row>25 && row<45,$"room for one row of effects is kept free {where}  {row}");
            await Show(2);
            check(Near(Free(),row) && Seen(),$"the first effects move nothing and are not covered {where}  {frame.EffectsForTest} {Area(player)}");
            await picture("snap-effects-"+where);
            await Show(25);
            check(Free()>row+20 && Seen(),$"further rows push the other window away {where}  {Free()}, {frame.EffectsForTest}");
            await Show(2);
            check(Free()>row+20,$"it does not come back while the target is the same {where}");
            game.SelectTarget(null); await Settle();
            game.SelectTarget(null,self:true); await Settle();
            check(Near(Free(),row) && Seen(),$"but with the next target {where}  {Free()}");
            await Put(player,new(100,1100),true);
            check(!WindowSnap.Grouped(player),$"and it comes off again {where}");
        }
        await Show(0); frame.PlaceEffectsForTest(false);

        // The sides of a frame change its width and nothing else, a corner its scale.
        var text=target.Scale;
        var size=Area(target);
        await Haul(new(size.End.X-4,size.GetCenter().Y),new(150,0));
        check(Near(Area(target).Size.X,size.Size.X+150) || Math.Abs(Area(target).Size.X-size.Size.X-150)<5,$"the right side makes the target frame wider  {size} to {Area(target)}");
        check(Math.Abs(target.Scale.Y-text.Y)<.001f && Math.Abs(target.Scale.X-text.X)<.02f && Near(Area(target).Size.Y,size.Size.Y) && Area(target).Position==size.Position,$"and leaves its text and height  {text} to {target.Scale}");
        size=Area(target);
        await Haul(new(size.Position.X+4,size.GetCenter().Y),new(40,0));
        check(Math.Abs(Area(target).End.X-size.End.X)<5 && Math.Abs(Area(target).Size.X-size.Size.X+40)<5,$"the left side leaves the right one where it is  {size} to {Area(target)}");
        size=Area(target);
        await Haul(size.End-new Vector2(4,4),new(60,20));
        check(Area(target).Size.Y>size.Size.Y+5 && target.Scale.Y>text.Y+.05f,$"a corner scales it  {size} to {Area(target)}");
        size=Area(target);
        FloatingPanel.ReadAll(); await Frames();
        check(Area(target).IsEqualApprox(size),$"the size comes back from the file  {Area(target)}");
        // Snapped below, another frame gets as wide without larger text.
        text=player.Scale;
        await Put(player,new(Area(target).Position.X+6,Area(target).End.Y+9),true);
        check(WindowSnap.Together(player,target) && Near(Area(player).Size.X,Area(target).Size.X) && Math.Abs(player.Scale.Y-text.Y)<.02f,$"a snapped frame gets as wide without larger text  {text} to {player.Scale}, {Area(player)} under {Area(target)}");
        size=Area(target);
        await Haul(new(size.End.X-4,size.GetCenter().Y),new(-90,0));
        check(Area(target).Size.X<size.Size.X-80 && Near(Area(player).Size.X,Area(target).Size.X) && Math.Abs(player.Scale.Y-text.Y)<.02f,$"and follows its width  {Area(player)} under {Area(target)}");
        await picture("snap-frames");
        await Put(player,new(100,1100),true);
        await Put(target,new(1400,700));

        // The list of targets: width and height by themselves.
        var list=new ExtendedTargets();
        target.GetParent().AddChild(list);
        list.Size=new(320,44);
        FloatingPanel.AttachHud(list,"extended_check",.88f,free:list.Free);
        var mobs=Enumerable.Range(1,7).Select(i=>new CombatMob { Name="An orc pawn "+i,DefId="orc"+i,Aggroed=true }).ToList();
        list.Sync(mobs.Take(2).ToList(),mobs[0]);
        Place(list,new(1800,300)); await Frames();
        size=Area(list);
        float RowText()=>list.FindChildren("*","Button",true,false).OfType<Button>().First().GetGlobalRect().Size.Y;
        float text2=RowText();
        await Haul(new(size.End.X-3,size.GetCenter().Y),new(200,0));
        check(Math.Abs(Area(list).Size.X-size.Size.X-200)<6 && Math.Abs(Area(list).Size.Y-size.Size.Y)<1 && Math.Abs(RowText()-text2)<1.5f,$"the side of the target list only makes it wider  {size} to {Area(list)}, rows {text2} to {RowText()}");
        size=Area(list);
        await Haul(new(size.GetCenter().X,size.End.Y-3),new(0,200));
        check(Math.Abs(Area(list).Size.Y-size.Size.Y-200)<6 && Math.Abs(Area(list).Size.X-size.Size.X)<1 && Math.Abs(RowText()-text2)<1.5f,$"its lower side only makes it higher  {size} to {Area(list)}");
        size=Area(list);
        await Haul(size.End-new Vector2(4,4),new(-120,60));
        check(Math.Abs(Area(list).Size.X-size.Size.X+120)<6 && Math.Abs(Area(list).Size.Y-size.Size.Y-60)<6 && Math.Abs(RowText()-text2)<1.5f,$"a corner changes both, not the text  {size} to {Area(list)}");
        size=Area(list);
        list.Sync(mobs,mobs[1]); await Frames();
        check(Area(list).IsEqualApprox(size),"more targets leave the size that was chosen");
        await picture("target-list");
        FloatingPanel.ReadAll(); await Frames();
        check(Area(list).IsEqualApprox(size),$"which comes back from the file  {Area(list)}");
        list.Hide();

        // A bag that is closed and opened again.
        var pouch=new InventoryItem { Id="field_pouch",Count=1 };
        if(ItemDatabase.Get(pouch.Id) is {} kind && kind.BagSlots>0)
        {
            pouch.Slots=new InventoryItem[kind.BagSlots];
            // Only bags that the character carries stay open.
            var root=game.Character.Inventory.Root;
            int slot=Array.IndexOf(root.Slots,null);
            root.Slots[slot]=pouch;
            game.Sheet.ToggleBag(pouch);
            await Frames();
            var bag=game.Sheet.BagWindows[0].FrameForTest;
            await Haul(Area(bag).Position+new Vector2(30,20),new Vector2(Area(target).Position.X+5,Area(target).Position.Y-Area(bag).Size.Y-8)-Area(bag).Position,true);
            check(WindowSnap.Together(bag,target) && Near(Area(bag).End.Y,Area(target).Position.Y),$"a bag snaps too  {Area(bag)} on {Area(target)}");
            game.Sheet.ToggleBag(pouch);
            await Frames();
            await Haul(Hold(target),new(-60,20));
            game.Sheet.ToggleBag(pouch);
            await Frames();
            bag=game.Sheet.BagWindows[0].FrameForTest;
            check(Near(Area(bag).End.Y,Area(target).Position.Y) && Near(Area(bag).Position.X,Area(target).Position.X),"and opens again where its group is now");
            game.Sheet.ToggleBag(pouch);

            // Slots keep their size. Beside a higher window as many as fit stand below each other.
            async Task<Control> Open() { game.Sheet.ToggleBag(pouch); await Frames(); return game.Sheet.BagWindows[0].FrameForTest; }
            float Slot() { var s=game.Sheet.BagWindows[0].CellForTest(0); return s.Size.X*s.Scale.X; }
            bag=await Open();
            check(Near(Slot(),65),$"its slots have the normal size  {Slot()}");
            Place(map,new(600,60)); await Frames();
            await Haul(Area(bag).Position+new Vector2(30,20),new Vector2(1500,700)-Area(bag).Position);
            await Haul(Area(bag).Position+new Vector2(30,20),new Vector2(Area(map).End.X+8,Area(map).Position.Y+6)-Area(bag).Position,true);
            check(WindowSnap.Together(bag,map) && Near(Slot(),65) && Near(Area(bag).Position.X,Area(map).End.X) && Near(Area(bag).Position.Y,Area(map).Position.Y) && Area(bag).Size.Y<=Area(map).Size.Y+.1f && Area(bag).Size.Y+70>Math.Min(Area(map).Size.Y,6*70+45),$"beside a window it stretches by whole slots  {Area(bag)} at {Area(map)}");
            await picture("snap-bag");
            var high=Area(map).Size;
            await Haul(new(Area(bag).End.X-2,Area(bag).GetCenter().Y),new(80,0));
            check(Area(map).Size.IsEqualApprox(high) && Near(Slot(),65) && WindowSnap.Together(bag,map),"pulling the bag leaves the window beside it as it is");
            // As it was saved while slots were scaled.
            game.Sheet.ToggleBag(pouch); await Frames();
            foreach(var p in pouch.Window!.Places!) (p.Scale,p.Exact,p.Columns)=(110,true,1);
            bag=await Open();
            check(Near(Slot(),65) && Near(Area(bag).Position.X,Area(map).End.X) && Area(bag).Size.Y<=Area(map).Size.Y+.1f,$"a bag with scaled slots goes back to normal  {Slot()} {Area(bag)}");
            game.Sheet.ToggleBag(pouch);
            root.Slots[slot]=null;
        }
        else check(false,"no bag to try");
        await Resize(first);
    }
}
