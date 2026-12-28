using System.Diagnostics;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Debug mode's item giver, in the window and in chat, driven through real input events. CAMP_CHECK_GIVE_ONLY=1.</summary>
internal static class GiveItemChecks
{
    internal static async Task Run(GameplaySession game,Func<string,Task> capture)
    {
        void Check(bool ok,string message)
        {
            if(!ok) throw new InvalidOperationException(message);
            GD.Print("GIVE ok: "+message);
        }
        async Task Frames() { for(int i=0;i<3;i++) await game.ToSignal(game.GetTree(),SceneTree.SignalName.ProcessFrame); }
        async Task Click(Control c)
        {
            var at=c.GetGlobalRect().GetCenter();
            game.GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);
            foreach(bool down in new[]{true,false})
                game.GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=down},true);
            await Frames();
        }
        async Task Press(Key key,char letter='\0')
        {
            foreach(bool down in new[]{true,false})
                game.GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Unicode=down?letter:0,Pressed=down},true);
            await Frames();
        }
        async Task Type(string text) { foreach(char c in text) await Press(Key.None,c); }

        var catalog=ItemSearch.Catalog;
        Check(catalog.Count==ItemDatabase.All.Count,$"all {catalog.Count} items can be found");
        var unreachable=ItemDatabase.All.Where(i=>catalog.Named(i.Id)?.Item!=i).Select(i=>i.Id).ToArray();
        Check(unreachable.Length==0,"every id leads to its own item: "+string.Join(", ",unreachable.Take(10)));
        var labels=catalog.Find("",int.MaxValue,out _);
        Check(labels.All(e=>catalog.Named(e.Label)==e),"every name in the list leads to its own item");
        Check(catalog.Find("bone chips",5,out _)[0].Item.Name=="Bone Chips","the exact name comes first");
        Check(catalog.Resolve("BONE CHIPS 7") is ({Item.Id:"bone_chip"},7),"a count can follow the name");
        Check(catalog.Resolve("bone")==null && catalog.Resolve("no such thing")==null && catalog.Resolve("")==null,"unclear names give nothing");
        var numbered=ItemDatabase.All.First(i=>char.IsDigit(i.Name[^1]) && i.Name.Contains(' '));
        Check(catalog.Resolve(numbered.Name) is (var page,1) && page.Item.Name==numbered.Name,$"the number in {numbered.Name} is no count");

        var many=new ItemSearch(Enumerable.Range(0,30000).Select(i=>new ItemDef{Id="test_"+i,Name=ItemDatabase.All[i%ItemDatabase.All.Count].Name+" "+i}));
        string[] terms=["s","sword","of the","fine steel","zzz"];
        // The first rounds only warm up the compiler.
        for(int i=0;i<20;i++) foreach(string term in terms) many.Find(term,200,out _);
        var clock=Stopwatch.StartNew();
        foreach(string term in terms) many.Find(term,200,out _);
        double each=clock.Elapsed.TotalMilliseconds/terms.Length;
        Check(each<30,$"a search through {many.Count} items takes {each:F1} ms");

        var bag=game.Character.Inventory;
        int Held(string id)=>bag.AllIds().Count(i=>i==id);
        int before=Held("bone_chip");
        game.Escape.SetDebugEnabled(false);
        game.ChatInput("/give Bone Chips");
        Check(Held("bone_chip")==before,"/give needs debug mode");
        game.Escape.SetDebugEnabled(true);
        await Frames();

        var tools=game.DebugTools!;
        var ui=tools.ItemsForTest;
        Check(!ui.Search.IsVisibleInTree(),"the window starts with Teleport");
        await Click(ui.Tab);
        Check(ui.Search.IsVisibleInTree() && ui.List.ItemCount==200,"the Give items tab lists the first 200");
        await Click(ui.Search);
        clock.Restart();
        await Type("bone chips");
        GD.Print($"GIVE typed ten characters in {clock.Elapsed.TotalMilliseconds:F0} ms, 30 frames");
        Check(ui.List.GetItemText(0)=="Bone Chips" && ui.List.IsSelected(0),"typing finds the item");
        ui.Amount.GetLineEdit().Text="25";
        await Click(ui.Give);
        Check(Held("bone_chip")==before+25 && bag.Root.Slots.Count(s=>s?.Id=="bone_chip")==2,"25 arrive in two stacks");
        await capture("give-window");
        await Click(ui.Search);
        ui.Search.SelectAll();
        await Type("field pouch");
        ui.Amount.GetLineEdit().Text="500";
        await Click(ui.Give);
        Check(bag.Root.Slots.All(s=>s!=null) && bag.Overflow.Count==0,"a full inventory takes no more, and nothing waits outside it");
        tools.Hide();
        Array.Clear(bag.Root.Slots);

        // The chat: type a part, take the second suggestion, add a count.
        game.Chat.Begin("/");
        await Type("give jade");
        Check(game.Chat.SuggestionCount>1,"typing suggests items");
        await capture("give-chat");
        await Press(Key.Down);
        var second=catalog.Find("jade",2,out _)[1];
        await Press(Key.Enter);
        var input=(LineEdit)game.GetViewport().GuiGetFocusOwner();
        Check(input.Text==$"/give {second.Label} " && Held(second.Item.Id)==0,"Enter fills in the highlighted item first");
        Check(game.Chat.SuggestionCount==0,"a full name needs no more suggestions");
        await Type("2");
        await Press(Key.Enter);
        Check(Held(second.Item.Id)==(second.Item.IsLore ? 1 : 2),"Enter then gives it, with the count");
        game.Chat.Begin("/give rubicite br");
        await Press(Key.Tab);
        input=(LineEdit)game.GetViewport().GuiGetFocusOwner();
        var bracer=catalog.Named(input.Text[6..])?.Item;
        Check(bracer!=null,"Tab completes: "+input.Text);
        await Press(Key.Enter);
        Check(Held(bracer!.Id)==1,"and Enter gives it");
        Array.Clear(bag.Root.Slots);
        game.Sheet.UpdateBag();
        GD.Print("GIVE passed");
    }
}
