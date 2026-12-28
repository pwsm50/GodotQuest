using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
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

        async Task Drag(Control from,Control to)
        {
            Vector2 a=from.GetGlobalRect().GetCenter(),b=to.GetGlobalRect().GetCenter();
            void Move(Vector2 at,MouseButtonMask held)=>view.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at,Relative=new(20,0),ButtonMask=held},true);
            void Press(Vector2 at,bool down)=>view.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=down,ButtonMask=down ? MouseButtonMask.Left : 0},true);
            Move(a,0);
            Press(a,true);
            foreach(var at in new[]{a+new Vector2(20,0),a.Lerp(b,.5f),b,b}) { Move(at,MouseButtonMask.Left); await Frames(); }
            if(!view.GuiIsDragging()) GD.Print($"MELODY no drag from {a}, over {view.GuiGetHoveredControl()?.GetPath()}");
            Press(b,false);
            await Frames();
        }

        var row=world.Hud.Songs;
        var book=game.SpellBook;
        var slots=game.Combat.MelodySlots;
        game.Character.SetLevel(10);
        SkillDatabase.SetAllSkillsToCap(game.Character);
        ProgressionHelper.LearnAutoAbilities(game.Character);
        await HudRefresh();
        Check(row.IsVisibleInTree() && slots.All(id=>id=="") && row.PlayForTest.Disabled,"the song row shows five empty slots before any song");
        await capture("songs-empty");

        async Task Assign(int slot,string id)
        {
            await Click(row.SlotForTest(slot));
            Check(book.IsOpen && book.FilteredAbilities.All(a=>a.IsSong),"slot opens the songs in the spell book");
            int entry=book.FilteredAbilities.ToList().FindIndex(a=>a.Id==id);
            await Click(book.EntryForTest(entry));
            Check(slots[slot]==id && !book.IsOpen,"clicked song goes in slot "+(slot+1));
        }
        await Click(row.SlotForTest(0));
        await capture("melody-pick");
        int locked=book.FilteredAbilities.ToList().FindIndex(a=>a.Level>10);
        book.SetLevelRangeForTest(11,50);
        await Click(book.EntryForTest(0));
        Check(locked>=0 && book.IsOpen && slots[0]=="","a locked song cannot be picked");
        book.Close();
        int open=Expansions.Open;
        Expansions.Set(Expansions.PlanesOfPower);
        book.Open();
        book.ResetFiltersForTest();
        Check(book.FilteredCount==AbilityDatabase.For(game.Character).Count && book.FilteredAbilities.Any(a=>a.Level>50),"without a filter the book shows every level");
        Expansions.Set(open);
        book.Close();
        await Assign(0,"bard_chant_of_battle");
        await Assign(1,"bard_chords_of_dissonance");
        await Assign(3,"bard_selos_accelerando");
        await Click(row.SlotForTest(1),MouseButton.Right);
        Check(slots[1]=="" && !book.IsOpen,"right-click clears a slot");
        await Assign(1,"bard_jaxans_jig");
        await Assign(3,"bard_hymn_of_restoration");
        book.Open();
        await Frames();
        Check(book.FilteredAbilities.Any(a=>!a.IsSong),"the book shows everything again afterwards");
        await Click(book.EntryForTest(0));
        Check(book.IsOpen && slots[0]=="bard_chant_of_battle","clicks in the book do nothing outside picking");
        Check(Enumerable.Range(0,5).All(i=>!book.WindowForTest.Intersects(row.SlotForTest(i).GetGlobalRect())),"the open book leaves the slots free");
        book.SetNameFilterForTest("Chords of Dissonance");
        await Frames();
        await Drag(book.EntryForTest(0),row.SlotForTest(4));
        Check(slots[4]=="bard_chords_of_dissonance","a song dragged from the book lands in its slot");
        book.SetNameFilterForTest("");
        Rect2 place=row.GetGlobalRect();
        await Drag(row.SlotForTest(4),row.SlotForTest(0));
        Check(slots[0]=="bard_chords_of_dissonance" && slots[4]=="bard_chant_of_battle" && row.GetGlobalRect()==place,"a song dragged to another slot changes places with the one there");
        await Drag(row.SlotForTest(0),row.SlotForTest(4));
        await Drag(row.SlotForTest(4),row.SlotForTest(2));
        Check(slots[2]=="bard_chords_of_dissonance" && slots[4]=="","or moves to an empty one");
        await Click(row.SlotForTest(2),MouseButton.Right);
        book.Close();
        await Click(row.PlayForTest);
        Check(game.Combat.IsMelodyEnabled && row.PlayForTest.Text=="Stop","Play starts the rotation");
        for(int i=0;i<300 && game.Combat.ActiveSong==null;i++) game.Combat.Tick(.1f);
        await capture("melody-start");
        await HudRefresh();
        Check(row.Visible && row.CountForTest==3,"the song row shows the three filled slots");
        for(int i=0;i<300 && game.Combat.GetSongRow().Count(s=>s.Remaining>0)<3;i++) game.Combat.Tick(.1f);
        await HudRefresh();
        Check(row.NameForTest==(game.Combat.ActiveCast??game.Combat.ActiveSong)?.Name,"the row names the song being sung");
        await capture("songs-melody");
        // What is heard of it.
        var sounds=game.Sounds;
        async Task<int> Aloud(int songs)
        {
            int before=sounds.SongCues,sung=0;
            void Count(AbilityDef ability) { if(ability.IsSong) sung++; }
            game.Combat.AbilityCast+=Count;
            for(int i=0;i<2000 && sung<songs;i++) { game.Character.RestoreAll(); game.Combat.Tick(.1f); }
            game.Combat.AbilityCast-=Count;
            await Frames();
            if(sung<songs) throw new InvalidOperationException($"only {sung} of {songs} songs were sung");
            return sounds.SongCues-before;
        }
        async Task Again() { game.Combat.StopSong(); game.Combat.ToggleMelody(); await Frames(); }
        Check(game.Settings.MelodyHeardOnce,"each song is heard once unless the player changes it");
        await Again();
        int first=await Aloud(3),later=await Aloud(9);
        Check(first==3 && later==0,$"the first round is heard and the next three are silent: {first}, {later}");
        await Again();
        Check(await Aloud(6)==3,"stopped and started, each is heard once more");
        game.Escape.MelodyOnceForTest.ButtonPressed=false;
        Check(!game.Settings.MelodyHeardOnce && await Aloud(6)==6,"with the setting off every song is heard");
        game.Escape.OpenOptions();
        game.Escape.SelectTab("audio");
        await capture("melody-audio");
        game.Escape.MelodyOnceForTest.ButtonPressed=true;
        game.Escape.Close();
        Check(await Aloud(3)==0,"and on again, the rest is silent");
        game.Combat.StopSong();
        game.Combat.Tick(10);
        int own=sounds.SongCues;
        for(int n=0;n<2;n++)
        {
            for(int i=0;i<100 && !game.Combat.TryUseAbility("bard_chant_of_battle");i++) game.Combat.Tick(.2f);
            for(int i=0;i<100 && game.Combat.IsCasting;i++) game.Combat.Tick(.1f);
        }
        Check(sounds.SongCues-own==2,"a song by hand is heard every time");
        await Again();
        await Frames();
        await Click(row.PlayForTest);
        Check(!game.Combat.IsMelodyEnabled && !game.Combat.IsCasting,"Stop ends it");
        game.ChatInput("/melody");
        Check(game.Combat.IsMelodyEnabled,"/melody starts it");
        game.ChatInput("/stopsong");
        Check(!game.Combat.IsMelodyEnabled,"/stopsong ends it");
        for(int i=0;i<3;i++) game.Combat.Tick(10);
        await HudRefresh();
        Check(row.Visible && row.CountForTest==3 && row.NameForTest=="Melody","the slots stay once the songs fade");
        Rect2 rect=row.SlotForTest(0).GetGlobalRect();
        for(int i=0;i<100 && !game.Combat.TryUseAbility("bard_chords_of_dissonance");i++) game.Combat.Tick(.2f);
        await HudRefresh();
        Check(row.OthersForTest==1 && row.NameForTest==AbilityDatabase.Get("bard_chords_of_dissonance")!.Name && row.SlotForTest(0).GetGlobalRect()==rect,"a song outside the Melody stands beside the slots, which stay put");
        await capture("songs-beside");
        game.Combat.StopSong();
        game.Sheet.Toggle();
        await HudRefresh();
        await capture("bard-sheet");
        game.Sheet.Toggle();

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
