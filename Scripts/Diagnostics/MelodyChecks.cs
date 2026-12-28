using CampCheck.Game;
using CampCheck.Game.Combat;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Bard Melody slots, driven through real pointer events.</summary>
internal static class MelodyChecks
{
    internal static async Task Run(GameplaySession game,WorldSession world,Func<string,Task> capture)
    {
        void Check(bool ok,string message)
        {
            if(!ok) throw new InvalidOperationException(message);
            GD.Print("MELODY ok: "+message);
        }
        async Task Frames() { for(int i=0;i<3;i++) await game.ToSignal(game.GetTree(),SceneTree.SignalName.ProcessFrame); }
        // The HUD refreshes on a timer, not every frame.
        async Task HudRefresh() => await game.ToSignal(game.GetTree().CreateTimer(.4),SceneTreeTimer.SignalName.Timeout);
        var view=game.GetViewport();
        async Task Click(Control c,MouseButton button=MouseButton.Left)
        {
            var at=c.GetGlobalRect().GetCenter();
            view.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);
            foreach(bool down in new[]{true,false})
                view.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=button,Pressed=down},true);
            await Frames();
        }

        var sheet=game.Sheet;
        var book=game.SpellBook;
        var slots=game.Combat.MelodySlots;
        game.Character.SetLevel(10);
        SkillDatabase.SetAllSkillsToCap(game.Character);
        ProgressionHelper.LearnAutoAbilities(game.Character);
        sheet.Open();
        await Frames();
        Check(slots.All(id=>id=="") && sheet.MelodyPlayForTest.Disabled,"five empty slots");
        Check(sheet.MelodyClearForTest,"the slots cover none of the numbers");

        async Task Assign(int slot,string id)
        {
            await Click(sheet.MelodySlotForTest(slot));
            Check(book.IsOpen && book.FilteredAbilities.All(a=>a.IsSong),"slot opens the songs in the spell book");
            int row=book.FilteredAbilities.ToList().FindIndex(a=>a.Id==id);
            await Click(book.EntryForTest(row));
            Check(slots[slot]==id && !book.IsOpen,"clicked song goes in slot "+(slot+1));
        }
        await Click(sheet.MelodySlotForTest(0));
        await capture("melody-pick");
        int locked=book.FilteredAbilities.ToList().FindIndex(a=>a.Level>10);
        book.SetLevelRangeForTest(11,50);
        await Click(book.EntryForTest(0));
        Check(locked>=0 && book.IsOpen && slots[0]=="","a locked song cannot be picked");
        book.SetLevelRangeForTest(1,50);
        book.Close();
        await Assign(0,"bard_chant_of_battle");
        await Assign(1,"bard_chords_of_dissonance");
        await Assign(3,"bard_selos_accelerando");
        await Click(sheet.MelodySlotForTest(1),MouseButton.Right);
        Check(slots[1]=="" && !book.IsOpen,"right-click clears a slot");
        await Assign(1,"bard_jaxans_jig");
        await Assign(3,"bard_hymn_of_restoration");
        book.Open();
        await Frames();
        Check(book.FilteredAbilities.Any(a=>!a.IsSong),"the book shows everything again afterwards");
        await Click(book.EntryForTest(0));
        Check(book.IsOpen && slots[0]=="bard_chant_of_battle","clicks in the book do nothing outside picking");
        book.Close();
        await Click(sheet.MelodyPlayForTest);
        Check(game.Combat.IsMelodyEnabled && sheet.MelodyPlayForTest.Text=="Stop","Play starts the rotation");
        for(int i=0;i<300 && game.Combat.ActiveSong==null;i++) game.Combat.Tick(.1f);
        await capture("melody-sheet");
        var row=world.Hud.Songs;
        await HudRefresh();
        Check(row.Visible && row.CountForTest==3,"the song row shows the three filled slots");
        for(int i=0;i<300 && game.Combat.GetSongRow().Count(s=>s.Remaining>0)<3;i++) game.Combat.Tick(.1f);
        sheet.Close();
        await HudRefresh();
        Check(row.NameForTest==(game.Combat.ActiveCast??game.Combat.ActiveSong)?.Name,"the row names the song being sung");
        await capture("songs-melody");
        sheet.Open();
        await Frames();
        await Click(sheet.MelodyPlayForTest);
        Check(!game.Combat.IsMelodyEnabled && !game.Combat.IsCasting,"Stop ends it");
        game.ChatInput("/melody");
        Check(game.Combat.IsMelodyEnabled,"/melody starts it");
        game.ChatInput("/stopsong");
        Check(!game.Combat.IsMelodyEnabled,"/stopsong ends it");
        for(int i=0;i<3;i++) game.Combat.Tick(10);
        await HudRefresh();
        Check(!row.Visible,"the song row hides once the songs fade");

        var save=new CharacterSave();
        save.Capture(world);
        save=System.Text.Json.JsonSerializer.Deserialize<CharacterSave>(System.Text.Json.JsonSerializer.Serialize(save))!;
        string[] before=slots.ToArray();
        for(int i=0;i<5;i++) game.Combat.SetMelodySlot(i,null);
        save.Restore(world);
        Check(slots.SequenceEqual(before),"slots are saved with the character");
        GD.Print("MELODY passed");
    }
}
