using System.Diagnostics;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Debug mode's buffs and debuffs, driven through real input events. CAMP_CHECK_EFFECTS_ONLY=1 alone, CAMP_CHECK_ONLINE_ONLY=effects on a server with somebody else.</summary>
internal static class EffectGiverChecks
{
    internal static async Task Run(GameplaySession game,Func<string,Task> capture)
    {
        void Check(bool ok,string message)
        {
            if(!ok) throw new InvalidOperationException(message);
            GD.Print("EFFECTS ok: "+message);
        }
        async Task Frames() { for(int i=0;i<3;i++) await game.ToSignal(game.GetTree(),SceneTree.SignalName.ProcessFrame); }
        async Task ClickAt(Vector2 at,bool twice=false)
        {
            game.GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);
            foreach(bool down in new[]{true,false})
                game.GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=down,DoubleClick=twice && down},true);
            await Frames();
        }
        Task Click(Control c)=>ClickAt(c.GetGlobalRect().GetCenter());
        async Task Type(string text)
        {
            foreach(char c in text)
                foreach(bool down in new[]{true,false})
                    game.GetViewport().PushInput(new InputEventKey{Unicode=down?c:0,Pressed=down},true);
            await Frames();
        }

        // ----- the list
        var clock=Stopwatch.StartNew();
        var catalog=EffectSearch.Catalog;
        GD.Print($"EFFECTS {catalog.Count} effects in {clock.ElapsedMilliseconds} ms");
        var all=catalog.Find("",int.MaxValue,out int total).Select(e=>e.Item).ToArray();
        Check(all.Any(e=>e.IsDebuff) && all.Any(e=>!e.IsDebuff) && all.Length==total,$"{all.Count(e=>!e.IsDebuff)} buffs and {all.Count(e=>e.IsDebuff)} debuffs");
        Check(catalog.Find("",int.MaxValue,out _).All(e=>catalog.Named(e.Label)==e),"every name in the list leads to its own effect");
        foreach(var sort in Enum.GetValues<EffectSort>()) GD.Print($"EFFECTS   {sort}: {all.Count(e=>(e.Sorts & sort)!=0)}, such as {string.Join(", ",all.Where(e=>(e.Sorts & sort)!=0).Take(4).Select(e=>e.Name))}");
        Check(catalog.Find("invisible",50,out _).Any(e=>e.Item.Name=="Invisibility versus Undead" || e.Item.Name=="Camouflage"),"what an effect does finds it too");
        Check(catalog.Find("blinds",int.MaxValue,out _).Any(e=>e.Item.Name=="Itraer Vius Touch"),"so does the blindness of the Itraer Vius");

        // ----- each of them on the player
        var who=game.Character;
        game.Escape.SetDebugEnabled(true);
        who.SetLevel(50);
        who.RestoreAll();
        who.DebugUnkillable=true;
        var failed=new List<string>();
        foreach(var def in all)
        {
            who.ClearEffects();
            if(game.Combat.Endow(def) is {} problem) failed.Add($"{def.Name} [{def.Id}]: {problem}");
            else if(!who.ActiveEffects.Any(e=>e.Name==def.Name && e.IsDebuff==def.IsDebuff)) failed.Add($"{def.Name} [{def.Id}]: not there");
            else foreach(var e in who.ActiveEffects) if(e.DurationSeconds>0 && e.RemainingSeconds<=0) failed.Add(def.Name+": no time left");
        }
        who.ClearEffects();
        Check(failed.Count==0,$"all {all.Length} take hold of the player"+(failed.Count==0 ? "" : $", but {failed.Count} do not: "+string.Join("; ",failed.Take(12))));

        // ----- the window
        who.SetLevel(10);
        await Frames();
        var tools=game.DebugTools!;
        var ui=tools.EffectsForTest;
        Check(!ui.Search.IsVisibleInTree(),"the window starts with Teleport");
        await Click(ui.Tab);
        Check(ui.Search.IsVisibleInTree() && ui.List.ItemCount==200,"the Effects tab lists the first 200");
        await Click(ui.Search);
        clock.Restart();
        await Type("spirit of wolf");
        GD.Print($"EFFECTS typed fourteen letters in {clock.ElapsedMilliseconds} ms");
        Check(ui.List.GetItemText(0).StartsWith("Spirit of Wolf") && ui.List.IsSelected(0),"typing finds the effect");
        await Click(ui.Give);
        Check(who.ActiveEffects.Any(e=>e is {Name:"Spirit of Wolf",IsDebuff:false,RunSpeedPct:>0}) ,"Give effect puts it on the player");
        ui.Search.Text="";
        ui.Search.EmitSignal(LineEdit.SignalName.TextChanged,"");
        await Click(ui.Kinds[2]);
        int slowing=Enumerable.Range(0,ui.Sort.ItemCount).First(i=>ui.Sort.GetItemText(i)=="Control");
        ui.Sort.Select(slowing);
        ui.Sort.EmitSignal(OptionButton.SignalName.ItemSelected,slowing);
        int druid=Enumerable.Range(0,ui.Source.ItemCount).First(i=>ui.Source.GetItemText(i)=="Druid");
        ui.Source.Select(druid);
        ui.Source.EmitSignal(OptionButton.SignalName.ItemSelected,druid);
        await Frames();
        var rows=Enumerable.Range(0,ui.List.ItemCount).Select(ui.List.GetItemText).ToArray();
        GD.Print("EFFECTS druid control debuffs: "+string.Join(", ",rows));
        Check(rows.Any(r=>r.StartsWith("Grasping Roots")) && !rows.Any(r=>r.StartsWith("Spirit of Wolf") || r.StartsWith("Mesmerize")),"the three filters work together");
        int roots=Array.FindIndex(rows,r=>r.StartsWith("Grasping Roots"));
        ui.List.Select(roots);
        ui.List.EnsureCurrentIsVisible();
        await Frames();
        var rect=ui.List.GetItemRect(roots);
        await ClickAt(ui.List.GetGlobalTransformWithCanvas()*(rect.GetCenter()-new Vector2(0,(float)ui.List.GetVScrollBar().Value)),true);
        Check(who.IsRooted && who.HasEffect("druid_grasping_roots"),"a double click gives a debuff");
        await capture("effects-window");
        await Click(ui.End);
        Check(!who.IsRooted && who.ActiveEffects.All(e=>e.IsWorn),"Remove all ends both");

        // ----- fifteen at most, as in a fight
        foreach(var def in all.Where(e=>!e.IsDebuff && e.Spell!=null && e.Classes.Count>0)) if(who.ActiveEffects.Count(e=>!e.IsWorn)<40) game.Combat.Endow(def);
        int held=SpellStacking.Taken(who.ActiveEffects);
        Check(held==CharacterState.MaxBuffs,$"no more than {CharacterState.MaxBuffs} take hold");
        game.RemoveEffects();
        game.Escape.SetDebugEnabled(false);
        game.GiveEffect(catalog.Named("Spirit of Wolf")!.Item);
        Check(who.ActiveEffects.All(e=>e.IsWorn),"without debug mode nothing happens");
        who.DebugUnkillable=false;
        GD.Print("EFFECTS passed");
    }

    /// <summary>On a server: only with the host's word, and the others see what there is to see.</summary>
    internal static async Task Online(CampCheckApp app,OnlineClient friend,Action<string> server,Action<bool,string> Check,Func<Func<bool>,string,double,Task> Until)
    {
        var game=app.World!.Gameplay!;
        await Until(()=>game.HasCreatures && game.OtherPlayers.Any(),"the server's zone and the second player",60);
        EffectDef Named(string name)=>EffectSearch.Catalog.Named(name)!.Item;
        PlayerMove? seen=null;
        PlayerLook? look=null;
        ushort me=app.Online!.Id;
        friend.Moved+=(id,move)=>{ if(id==me) seen=move; };
        friend.Appeared+=(id,now,_)=>{ if(id==me) look=now; };
        game.Escape.SetDebugEnabled(true);
        game.GiveEffect(Named("Invisibility"));
        Check(!game.Character.IsInvisible,"nobody gives themselves effects on a server without the host's word");
        server("debug Paula");
        await Until(()=>app.Online!.MayDebug,"word of the debug tools",5);
        game.Escape.SetDebugEnabled(true);
        game.GiveEffect(Named("Invisibility"));
        Check(game.Character.IsInvisible,"with it they work");
        await Until(()=>seen is {Veiled:true},"the second player to hear of it",5);
        Check(true,"and the second player hears that the first is invisible");
        game.GiveEffect(Named("Illusion: Dark Elf"));
        await Until(()=>look is {Illusion:6},"the second player to see the illusion",5);
        Check(true,"and sees an illusion");
        game.RemoveEffects();
        await Until(()=>look is {Illusion:0} && seen is {Veiled:false},"both to end",5);
        Check(true,"Remove all ends both for the others too");
        game.GiveEffect(Named("Grasping Roots"));
        Check(game.Character.IsRooted,"a debuff works on a server as well");
        game.RemoveEffects();
        game.GiveEffect(EffectSearch.Catalog.Find("blinds",int.MaxValue,out _).First(e=>e.Item.Name=="Itraer Vius Touch").Item);
        Check(game.Character.IsBlind && game.Character.ActiveEffects.Any(e=>e.IsBlind && CharacterSheetUI.EffectEffectParts(e).Contains("Blinded")),"what blinds a player says so");
        game.RemoveEffects();
        server("debug Paula");
        await Until(()=>!game.Escape.DebugEnabled,"the end of the debug tools",5);
    }
}
