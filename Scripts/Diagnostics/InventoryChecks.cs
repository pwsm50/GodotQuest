using CampCheck.Game;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Bag windows and item moves, driven through real pointer events.</summary>
internal static class InventoryChecks
{
    internal static async Task Run(GameplaySession game,Func<string,Task> capture)
    {
        void Check(bool ok,string message)
        {
            if(!ok) throw new InvalidOperationException(message);
            GD.Print("INV ok: "+message);
        }
        if(OS.GetEnvironment("CAMP_CHECK_INVENTORY_ONLY")=="hoverall") { await HoverChecks.Every(game,Check,1); return; }
        if(OS.GetEnvironment("CAMP_CHECK_INVENTORY_ONLY")=="hotbars") { await HotbarKeyChecks.Run(game,Check,capture); GD.Print("INV passed"); return; }
        if(OS.GetEnvironment("CAMP_CHECK_INVENTORY_ONLY")=="hover") { await HoverChecks.Run(game,Check,capture); return; }
        if(OS.GetEnvironment("CAMP_CHECK_INVENTORY_ONLY")=="keys") { await KeyringChecks.Run(game,Check,capture); GD.Print("INV passed"); return; }
        await SlotPictureChecks.Run(game,Check,capture);
        if(OS.GetEnvironment("CAMP_CHECK_INVENTORY_ONLY")=="slots") { GD.Print("INV passed"); return; }
        await CoinChecks.Run(game,Check,capture);
        if(OS.GetEnvironment("CAMP_CHECK_INVENTORY_ONLY")=="coins") { GD.Print("INV passed"); return; }
        GearSlotChecks.Run(Check);
        ItemRuleChecks.Run(Check);
        DupeChecks.Ways(game,Check);
        async Task Frames() { for(int i=0;i<3;i++) await game.ToSignal(game.GetTree(),SceneTree.SignalName.ProcessFrame); }
        // New characters have too little on for this.
        game.Character.SetEquipmentSet(GearTier.Starter);
        var view=game.GetViewport();
        Vector2 at=default;
        void Motion(Vector2 to,MouseButtonMask held=0)
        {
            view.PushInput(new InputEventMouseMotion{Position=to,GlobalPosition=to,Relative=to-at,ButtonMask=held},true);
            at=to;
        }
        void Press(bool down,MouseButton button=MouseButton.Left)=>view.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,
            ButtonIndex=button,Pressed=down,ButtonMask=down ? button==MouseButton.Left ? MouseButtonMask.Left : MouseButtonMask.Right : 0},true);
        void Click(Control c,MouseButton button=MouseButton.Left) { Motion(Center(c)); Press(true,button); Press(false,button); }
        static Vector2 Center(Control c)=>c.GetGlobalRect().GetCenter();
        void Drag(Vector2 from,Vector2 to,Action? before=null)
        {
            Motion(from);
            Press(true);
            Motion(from.MoveToward(to,20),MouseButtonMask.Left);
            Motion(to,MouseButtonMask.Left);
            before?.Invoke();
            Press(false);
        }

        if(OS.GetEnvironment("CAMP_CHECK_INVENTORY_ONLY")=="windows") { await ItemWindowChecks.Run(game,Check,capture); return; }
        Task Helmets()=>HelmetChecks.Local(game,Check,Click,(from,to)=>Drag(Center(from),Center(to)),Frames,capture);
        if(OS.GetEnvironment("CAMP_CHECK_INVENTORY_ONLY")=="helmet") { await Helmets(); GD.Print("INV passed"); return; }
        var sheet=game.Sheet;
        var inv=game.Character.Inventory;
        var root=inv.Root;
        Array.Clear(root.Slots);
        inv.Overflow.Clear();
        if(OS.GetEnvironment("CAMP_CHECK_INVENTORY_ONLY")=="carry")
        {
            sheet.Open();
            await Frames();
            var ground=DropChecks.Ground(game,to=>Motion(to));
            await CoinChecks.Carry(game,Check,Click,()=>{ Motion(ground); Press(true); Press(false); },to=>Motion(to),Frames,capture);
            GD.Print("INV passed");
            return;
        }
        inv.Store("bone_chip",5);
        inv.Store("field_pouch",2);
        sheet.Open();
        await Frames();

        void With(Key key,Action action)
        {
            Input.ParseInputEvent(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true});
            Input.FlushBufferedEvents();
            action();
            Input.ParseInputEvent(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false});
            Input.FlushBufferedEvents();
        }
        void Escape()=>game._UnhandledInput(new InputEventKey{Keycode=Key.Escape,PhysicalKeycode=Key.Escape,Pressed=true});
        void Answer(string text)
        {
            var field=sheet.PromptForTest.FieldForTest;
            field.Text=text;
            field.EmitSignal(LineEdit.SignalName.TextSubmitted,text);
        }

        // The window of an item uses it where it lies.
        void PressUse(Control c) { Click(c,MouseButton.Right); var window=game.ItemPanels.All[^1]; Click(window.UseForTest); window.Close(); }
        game.Character.Unequip(EquipSlot.Neck);
        inv.StoreAt(root,9,"prayer_beads");
        sheet.UpdateBag();
        game.Character.TakeDamage(game.Character.Hp/2);
        int hurt=game.Character.Hp;
        PressUse(sheet.CellForTest(9));
        Check(!sheet.IsCarrying && game.Character.Hp>hurt && root.Slots[9]?.Used==1,"the window of an item in the bag uses an item and one of its charges");
        for(int i=0;i<4;i++) game.Combat.Tick(.1f);
        await capture("item-charges");
        With(Key.Shift,()=>Click(sheet.CellForTest(9)));
        Check(game.Character.EquippedUsed(EquipSlot.Neck)==1 && root.Slots[9]==null,"Shift-click wears it with its charges");
        PressUse(sheet.EquipmentButton(EquipSlot.Neck));
        Check(game.Character.EquippedUsed(EquipSlot.Neck)==2,"that of worn gear uses it too");
        With(Key.Shift,()=>Click(sheet.EquipmentButton(EquipSlot.Neck)));
        Check(root.Contents().Any(x=>x.Id=="prayer_beads" && x.Used==2),"and it goes back into the bag empty");
        root.Slots[Array.FindIndex(root.Slots,x=>x?.Id=="prayer_beads")]=null;
        sheet.UpdateBag();
        await Frames();

        Click(sheet.CellForTest(0));
        Check(sheet.IsCarrying && root.Slots[0]?.Count==5,"click picks an item up");
        Escape();
        Check(!sheet.IsCarrying && sheet.IsOpen && root.Slots[0]?.Count==5,"Escape puts it back and closes nothing");
        Click(sheet.CellForTest(0));
        Click(sheet.CellForTest(5));
        Check(!sheet.IsCarrying && root.Slots[0]==null && root.Slots[5]?.Count==5,"second click drops it");
        var emptied=root.Slots[7];
        var first=root.Slots[7]=new(){Id="silk_thread",Count=2};
        sheet.UpdateBag();
        Click(sheet.CellForTest(5));
        Click(sheet.CellForTest(7));
        Check(root.Slots[5]==first && root.Slots[7]?.Count==5 && !sheet.IsCarrying,"dropping on another item swaps them");
        Click(sheet.CellForTest(7));
        Click(sheet.CellForTest(5));
        Check(root.Slots[7]==first && root.Slots[5]?.Count==5,"and swaps back");
        With(Key.Ctrl,()=>Click(sheet.CellForTest(5)));
        Check(sheet.PromptForTest.Visible && !sheet.IsCarrying,"Ctrl-click asks how many");
        Answer("");
        Check(sheet.PromptForTest.Visible,"an empty amount is not accepted");
        await capture("item-amount");
        Answer("2");
        Click(sheet.CellForTest(8));
        Check(root.Slots[5]?.Count==3 && root.Slots[8]?.Count==2,"the chosen number is dropped");
        With(Key.Ctrl,()=>Click(sheet.CellForTest(8)));
        Answer("1");
        await capture("item-carried");
        Click(sheet.CellForTest(7));
        Check(sheet.IsCarrying && root.Slots[7]==first && root.Slots[8]?.Count==2,"part of a stack cannot swap");
        Click(sheet.CellForTest(5));
        Check(root.Slots[5]?.Count==4 && root.Slots[8]?.Count==1,"part of a stack joins another");
        Click(sheet.CellForTest(8));
        Click(sheet.CellForTest(5));
        Check(root.Slots[5]?.Count==5 && root.Slots[8]==null,"equal stacks join");
        void Wheel(Control c,MouseButton way,bool shift=true)
        {
            Motion(Center(c));
            foreach(bool down in new[]{true,false}) view.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=way,Pressed=down,ShiftPressed=shift},true);
        }
        int InHand()=>inv.Lifted?.Count??0;
        Wheel(sheet.CellForTest(5),MouseButton.WheelDown,false);
        Check(!sheet.IsCarrying && root.Slots[5]?.Count==5,"the wheel alone moves nothing");
        float near=game.GetViewport().GetCamera3D().GlobalPosition.DistanceTo(game.PlayerForTest);
        for(int i=0;i<3;i++) Wheel(sheet.CellForTest(5),MouseButton.WheelDown);
        Check(sheet.CarriedId==root.Slots[5]?.Id && InHand()==3 && root.Slots[5]?.Count==2,"Shift and the wheel down take one after another from a stack");
        await capture("item-wheel");
        Wheel(sheet.CellForTest(5),MouseButton.WheelUp);
        Check(InHand()==2 && root.Slots[5]?.Count==3,"and up puts one back");
        Wheel(sheet.CellForTest(8),MouseButton.WheelUp);
        Check(InHand()==1 && root.Slots[8]?.Count==1 && root.Slots[5]?.Count==3,"or into an empty place");
        Wheel(sheet.CellForTest(7),MouseButton.WheelUp);
        Wheel(sheet.CellForTest(7),MouseButton.WheelDown);
        Check(InHand()==1 && root.Slots[7]==first && first.Count==2,"another item is left alone");
        Wheel(sheet.CellForTest(8),MouseButton.WheelRight);
        Check(InHand()==2 && root.Slots[8]==null,"one more comes from another stack, also when Shift turns the wheel sideways");
        Escape();
        Check(!sheet.IsCarrying && InHand()==0 && root.Slots[5]?.Count==5,"Escape puts them all back");
        for(int i=0;i<7;i++) Wheel(sheet.CellForTest(5),MouseButton.WheelDown);
        Check(InHand()==5 && root.Slots[5]==null,"more than there are cannot come");
        for(int i=0;i<7;i++) Wheel(sheet.CellForTest(5),MouseButton.WheelUp);
        Check(!sheet.IsCarrying && root.Slots[5]?.Count==5,"and all of them go back one by one");
        Click(sheet.CellForTest(5));
        Wheel(sheet.CellForTest(5),MouseButton.WheelUp);
        Check(InHand()==4 && root.Slots[5]?.Count==1,"a stack that was clicked can be counted back too");
        Click(sheet.CellForTest(8));
        Check(!sheet.IsCarrying && root.Slots[8]?.Count==4,"a click puts down the rest");
        Click(sheet.CellForTest(8));
        Click(sheet.CellForTest(5));
        Check(root.Slots[5]?.Count==5 && root.Slots[8]==null,"and everything is there");
        Check(Math.Abs(game.GetViewport().GetCamera3D().GlobalPosition.DistanceTo(game.PlayerForTest)-near)<.3f,"the camera has not zoomed");
        root.Slots[7]=emptied;
        sheet.UpdateBag();
        Click(sheet.CellForTest(5));
        Click(sheet.CellForTest(0));
        var blade=game.Character.GetEquippedItem(EquipSlot.MainHand)!;
        var hand=sheet.EquipmentButton(EquipSlot.MainHand);
        ItemDef? Hand()=>game.Character.GetEquippedItem(EquipSlot.MainHand);
        With(Key.Shift,()=>Click(hand));
        Check(Hand()==null && root.Slots[3]?.Id==blade.Id,"Shift-click unequips into an empty slot");
        With(Key.Shift,()=>Click(sheet.CellForTest(3)));
        Check(Hand()==blade && root.Slots[3]==null,"Shift-click equips");
        inv.Store(blade.Id);
        With(Key.Shift,()=>Click(sheet.CellForTest(3)));
        Check(Hand()==blade && root.Slots[3]?.Id==blade.Id && !sheet.IsCarrying,"Shift-click leaves a filled gear slot alone");
        root.Slots[3]=null;
        Click(hand);
        Click(sheet.CellForTest(4));
        Check(Hand()==null && root.Slots[4]?.Id==blade.Id,"click carries gear off");
        Click(sheet.CellForTest(4));
        Click(sheet.EquipmentButton(EquipSlot.Head));
        Check(sheet.IsCarrying && Hand()==null,"carried gear only fits its own slot");
        Click(hand);
        Check(Hand()==blade && root.Slots[4]==null,"click puts gear on");
        Drag(Center(sheet.CellForTest(0)),Center(sheet.CellForTest(5)));
        Check(root.Slots[0]==null && root.Slots[5]?.Count==5,"drag moves an item");

        // The slots below the doll. The stack in slot 5 stays out of the way.
        string Id(string name)=>ItemDatabase.All.First(i=>i.Name==name).Id;
        var gear=game.Character;
        root.Slots[6]=new(){Id=Id("Cloth Cape")};
        root.Slots[7]=new(){Id=Id("Arrow"),Count=12};
        root.Slots[8]=new(){Id=Id("Buckler")};
        root.Slots[9]=new(){Id=Id("Cloth Shawl")};
        root.Slots[10]=new(){Id=Id("Longbow")};
        gear.Inventory.Overflow.Clear();
        sheet.Refresh();
        With(Key.Shift,()=>Click(sheet.CellForTest(6)));
        Drag(Center(sheet.CellForTest(9)),Center(sheet.EquipmentButton(EquipSlot.Shoulders)));
        Check(gear.GetEquippedItem(EquipSlot.Back)?.Name=="Cloth Cape" && gear.GetEquippedItem(EquipSlot.Shoulders)?.Name=="Cloth Shawl"
            && root.Slots[6]==null && root.Slots[9]==null,"cape and shawl go on");
        Click(sheet.CellForTest(8));
        Click(sheet.EquipmentButton(EquipSlot.Shoulders));
        Check(sheet.IsCarrying,"a shield does not fit on the shoulders");
        Click(sheet.EquipmentButton(EquipSlot.OffHand));
        Check(!sheet.IsCarrying && gear.GetEquippedItem(EquipSlot.OffHand)?.Name=="Buckler","but in the off hand");
        With(Key.Ctrl,()=>Click(sheet.CellForTest(7)));
        Answer("5");
        Click(sheet.EquipmentButton(EquipSlot.Ammo));
        Check(gear.EquippedCount(EquipSlot.Ammo)==5 && root.Slots[7]?.Count==7,"part of a stack of arrows goes on");
        Drag(Center(sheet.CellForTest(7)),Center(sheet.EquipmentButton(EquipSlot.Ammo)));
        Check(gear.EquippedCount(EquipSlot.Ammo)==12 && root.Slots[7]==null,"the rest joins it");
        if(gear.CannotEquip(ItemDatabase.Get(Id("Longbow"))!,EquipSlot.Range)==null) With(Key.Shift,()=>Click(sheet.CellForTest(10)));
        await Frames();
        await capture("gear-slots");
        With(Key.Shift,()=>Click(sheet.EquipmentButton(EquipSlot.Ammo)));
        Check(gear.EquippedCount(EquipSlot.Ammo)==0 && root.Slots.Any(s=>s is {Count:12} && s.Id==Id("Arrow")),"Shift-click takes all arrows off");
        Click(sheet.EquipmentButton(EquipSlot.Ear1));
        Click(sheet.EquipmentButton(EquipSlot.Ear2));
        Check(!sheet.IsCarrying && gear.GetEquippedItem(EquipSlot.Ear1)?.Id=="bone_earring_2" && gear.GetEquippedItem(EquipSlot.Ear2)?.Id=="bone_earring","paired gear trades places");
        foreach(var slot in new[]{EquipSlot.Shoulders,EquipSlot.Back,EquipSlot.OffHand,EquipSlot.Range}) gear.Unequip(slot);
        for(int i=0;i<root.Slots.Length;i++) if(i is not (1 or 2 or 5)) root.Slots[i]=null;
        sheet.Refresh();

        (root.Slots[1]!.Window,root.Slots[2]!.Window)=(new(){X=.5f,Y=.35f},new(){X=.6f,Y=.35f});
        Click(sheet.CellForTest(1),MouseButton.Right);
        Click(sheet.CellForTest(2),MouseButton.Right);
        await Frames();
        Check(sheet.BagWindows.Count==2 && sheet.BagWindows[0].FrameForTest!=sheet.BagWindows[1].FrameForTest,"each bag has its own window");
        var bag=sheet.BagWindows[0];
        var pouch=bag.Container;
        // The second pouch covers part of the sheet, so keep it clear of the slots used below.
        Drag(Center(sheet.CellForTest(5)),Center(bag.CellForTest(4)));
        Check(root.Slots[5]==null && pouch.Slots[4]?.Count==5,"drag from the inventory into a bag");
        var still=bag.FrameForTest.Position;
        Click(bag.CellForTest(4));
        Click(bag.CellForTest(1));
        Check(pouch.Slots[1]?.Count==5 && bag.FrameForTest.Position==still,"click drops into an empty bag slot");
        Click(bag.CellForTest(1));
        Click(bag.CellForTest(4));
        With(Key.Shift,()=>Drag(Center(bag.CellForTest(4)),Center(bag.CellForTest(0))));
        Check(pouch.Slots[4]?.Count==4 && pouch.Slots[0]?.Count==1,"shift-drop splits one");
        Drag(Center(sheet.CellForTest(1)),Center(bag.CellForTest(1)));
        Check(root.Slots[1]==pouch && pouch.Slots[1]==null,"a bag cannot go inside itself");
        Drag(Center(bag.CellForTest(4)),new Vector2(3,view.GetVisibleRect().Size.Y/2));
        Check(game.SureForTest.Visible,"a drop outside every window asks whether it should lie on the ground");
        Click(game.SureForTest.NoForTest);
        Check(pouch.Slots[4]?.Count==4,"and changes nothing without a yes");

        var frame=bag.FrameForTest;
        var place=frame.Position;
        Drag(frame.GlobalPosition+new Vector2(60,20),frame.GlobalPosition+new Vector2(160,-80));
        Check(frame.Position==place+new Vector2(100,-100),"title drag moves the window");
        place=frame.Position;
        Drag(Center(bag.CellForTest(5)),Center(bag.CellForTest(5))+new Vector2(0,50));
        Check(frame.Position==place+new Vector2(0,50),"empty slot drag moves the window");
        var size=frame.Size;
        var edge=new Vector2(frame.GetGlobalRect().End.X-2,frame.GetGlobalRect().End.Y-30);
        Drag(edge,edge+new Vector2(215,0));
        Check(frame.Size.X>size.X && frame.Size.Y<size.Y && pouch.Window!.Columns==6,"edge drag rewraps the slots");
        Check(bag.CellForTest(5).Position.Y==bag.CellForTest(0).Position.Y,"six slots in one row");

        var weapon=game.Character.GetEquippedItem(EquipSlot.MainHand)!;
        Click(sheet.EquipmentButton(EquipSlot.MainHand),MouseButton.Right);
        Check(game.Character.GetEquippedItem(EquipSlot.MainHand)==weapon,"right-click leaves gear on");
        foreach(var open in game.ItemPanels.All) open.Close();
        Drag(Center(sheet.EquipmentButton(EquipSlot.MainHand)),Center(bag.CellForTest(2)));
        Check(game.Character.GetEquippedItem(EquipSlot.MainHand)==null && pouch.Slots[2]?.Id==weapon.Id,"drag gear off into a bag");
        Drag(Center(bag.CellForTest(2)),Center(sheet.EquipmentButton(EquipSlot.Head)));
        Check(pouch.Slots[2]?.Id==weapon.Id,"gear only fits its own slot");
        await capture("bags");
        Motion(Center(bag.CellForTest(2)));
        Press(true);
        Motion(at+new Vector2(20,0),MouseButtonMask.Left);
        Motion(Center(sheet.EquipmentButton(EquipSlot.MainHand)),MouseButtonMask.Left);
        await capture("bag-drag");
        Press(false);
        Check(game.Character.GetEquippedItem(EquipSlot.MainHand)==weapon && pouch.Slots[2]==null,"drag gear on");

        game.Loot.Restore([new Remains{Name="a test skeleton",Model="ske",Height=6,Copper=0,Drops=[new(){Id="silk_thread",Count=3}]}],new());
        game.LootPanel.Open();
        await Frames();
        var row=game.LootPanel.RowForTest("silk_thread")!.GetChild<Button>(0);
        // Bring the bag above the loot window first, as a player would.
        Drag(frame.GlobalPosition+new Vector2(60,20),new Vector2(300,60));
        Drag(Center(row),Center(bag.CellForTest(3)));
        Check(pouch.Slots[3] is {Id:"silk_thread",Count:3} && game.Loot.Pending.Count==0,"drag loot into a bag");
        game.Loot.Restore([new Remains{Name="a test skeleton",Model="ske",Height=6,Copper=0,Drops=[new(){Id="silk_thread",Count=3}]}],new());
        game.LootPanel.Open();
        await Frames();
        Drag(Center(game.LootPanel.RowForTest("silk_thread")!.GetChild<Button>(0)),Center(sheet.CellForTest(1)));
        Check(root.Slots[1]==pouch && pouch.Slots[3]?.Count==6 && game.Loot.Pending.Count==0,"and onto the bag's icon");
        game.LootPanel.Close();

        Click(bag.CellForTest(3));
        Check(sheet.IsCarrying && !sheet.FindChildren("*","Button",true,false).OfType<Button>().Any(b=>b.Text.StartsWith("Sell")),"only merchants buy");
        Click(bag.CellForTest(3));
        pouch.Slots[3]=null;
        sheet.UpdateBag();

        Click(bag.CellForTest(4));
        sheet.Close();
        Check(sheet.IsCarrying,"a carried item stays on the cursor while a bag is open");
        Escape();
        Check(sheet.BagWindows.Count==2 && bag.Visible,"bags stay open without the character sheet");
        Drag(Center(bag.CellForTest(4)),Center(bag.CellForTest(1)));
        Check(pouch.Slots[1]?.Count==4,"bags work without the character sheet");
        for(int left=1;left>=0;left--)
        {
            Escape();
            Check(sheet.BagWindows.Count==left && !game.Escape.IsOpen,"Escape closes the top bag");
        }
        sheet.ToggleBag(pouch);
        await Frames();
        Check(sheet.BagWindows[0].FrameForTest.Size.X>size.X && pouch.Window!.Columns==6,"a reopened bag keeps its layout");
        root.Slots[1]=null;
        sheet.UpdateBag();
        Check(sheet.BagWindows.Count==0,"a bag that is gone closes its window");
        await Helmets();
        await HotbarItemChecks.Run(game,Check,Click,(from,to)=>Drag(Center(from),Center(to)),Frames);
        await BookChecks.Run(game,Check,Click,(from,to)=>Drag(Center(from),Center(to)),Frames,capture);
        await HotbarKeyChecks.Run(game,Check,capture);
        await HotbarWaitChecks.Run(game,Check,capture);
        await SizeChecks.Run(game,Check,Click,(from,to)=>Drag(Center(from),Center(to)),Frames,capture);
        await BadgeChecks.Run(game,Check,Click,(from,to)=>Drag(Center(from),Center(to)),Frames,capture);
        await DropChecks.Local(game,Check,Click,(from,to)=>Drag(Center(from),to),to=>Motion(to),down=>Press(down),Frames,capture);
        await HoverChecks.Run(game,Check,capture);
        await ItemWindowChecks.Run(game,Check,capture);
        GD.Print("INV passed");
    }
}
