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
        async Task Frames() { for(int i=0;i<3;i++) await game.ToSignal(game.GetTree(),SceneTree.SignalName.ProcessFrame); }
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

        var sheet=game.Sheet;
        var inv=game.Character.Inventory;
        var root=inv.Root;
        Array.Clear(root.Slots);
        inv.Overflow.Clear();
        inv.Store("bone_chip",5);
        inv.Store("field_pouch",2);
        sheet.Open();
        await Frames();

        Click(sheet.CellForTest(0));
        Click(sheet.CellForTest(5));
        Check(root.Slots[0]?.Count==5 && root.Slots[5]==null,"click then click moves nothing");
        Drag(Center(sheet.CellForTest(0)),Center(sheet.CellForTest(5)));
        Check(root.Slots[0]==null && root.Slots[5]?.Count==5,"drag moves an item");

        Click(sheet.CellForTest(1),MouseButton.Right);
        Click(sheet.CellForTest(2),MouseButton.Right);
        await Frames();
        Check(sheet.BagWindows.Count==2 && sheet.BagWindows[0].FrameForTest!=sheet.BagWindows[1].FrameForTest,"each bag has its own window");
        var bag=sheet.BagWindows[0];
        var pouch=bag.Container;
        // The second pouch covers part of the sheet, so keep it clear of the slots used below.
        Drag(Center(sheet.CellForTest(5)),Center(bag.CellForTest(4)));
        Check(root.Slots[5]==null && pouch.Slots[4]?.Count==5,"drag from the inventory into a bag");
        Input.ParseInputEvent(new InputEventKey{Keycode=Key.Shift,PhysicalKeycode=Key.Shift,Pressed=true});
        Input.FlushBufferedEvents();
        Drag(Center(bag.CellForTest(4)),Center(bag.CellForTest(0)));
        Input.ParseInputEvent(new InputEventKey{Keycode=Key.Shift,PhysicalKeycode=Key.Shift,Pressed=false});
        Input.FlushBufferedEvents();
        Check(pouch.Slots[4]?.Count==4 && pouch.Slots[0]?.Count==1,"shift-drop splits one");
        Drag(Center(sheet.CellForTest(1)),Center(bag.CellForTest(1)));
        Check(root.Slots[1]==pouch && pouch.Slots[1]==null,"a bag cannot go inside itself");
        Drag(Center(bag.CellForTest(4)),new Vector2(3,view.GetVisibleRect().Size.Y/2));
        Check(pouch.Slots[4]?.Count==4,"a drop outside every window changes nothing");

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
        var row=game.LootPanel.FindChildren("*","Button",true,false).OfType<Button>().First(b=>b.TooltipText.StartsWith("Silk Thread"));
        // Bring the bag above the loot window first, as a player would.
        Drag(frame.GlobalPosition+new Vector2(60,20),new Vector2(300,60));
        Drag(Center(row),Center(bag.CellForTest(3)));
        Check(pouch.Slots[3] is {Id:"silk_thread",Count:3} && game.Loot.Pending.Count==0,"drag loot into a bag");
        game.LootPanel.Close();

        int coins=game.Combat.CoinsCopper;
        Click(bag.CellForTest(3));
        var sell=sheet.FindChildren("*","Button",true,false).OfType<Button>().Single(b=>b.Text.StartsWith("Sell "));
        Click(sell);
        Click(sell);
        Check(pouch.Slots[3]==null && game.Combat.CoinsCopper==coins+18,"click still sells");

        sheet.Close();
        Check(sheet.BagWindows.Count==2 && bag.Visible,"bags stay open without the character sheet");
        Drag(Center(bag.CellForTest(4)),Center(bag.CellForTest(1)));
        Check(pouch.Slots[1]?.Count==4,"bags work without the character sheet");
        for(int left=1;left>=0;left--)
        {
            game._UnhandledInput(new InputEventKey{Keycode=Key.Escape,PhysicalKeycode=Key.Escape,Pressed=true});
            Check(sheet.BagWindows.Count==left && !game.Escape.IsOpen,"Escape closes the top bag");
        }
        sheet.ToggleBag(pouch);
        await Frames();
        Check(sheet.BagWindows[0].FrameForTest.Size.X>size.X && pouch.Window!.Columns==6,"a reopened bag keeps its layout");
        root.Slots[1]=null;
        sheet.UpdateBag();
        Check(sheet.BagWindows.Count==0,"a bag that is gone closes its window");
        GD.Print("INV passed");
    }
}
