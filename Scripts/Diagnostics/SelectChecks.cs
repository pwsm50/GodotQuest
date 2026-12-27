using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;
using CampCheck.Shared;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// Plays through character select with made-up characters in a temporary folder: switching, entering, leaving and coming back.
/// It also saves pictures when CAMP_CHECK_SELECT_PICTURES is 1. Those slow the swing down, so take the times without them.
/// </summary>
internal static class SelectChecks
{
    internal static async Task<bool> RunAsync(CampCheckApp app, Func<Task> select, Func<string, double, Task> capture)
    {
        var folder = Directory.CreateTempSubdirectory("eq-select-");
        CharacterSave.TestFolder = folder.FullName;
        int failures = 0;
        bool pictures = OS.GetEnvironment("CAMP_CHECK_SELECT_PICTURES") == "1";
        void Check(bool ok, string text)
        {
            GD.Print($"SELECT {(ok ? "ok  " : "FAIL")} {text}");
            if (!ok) failures++;
        }
        async Task Wait(double seconds) => await app.ToSignal(app.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        async Task Until(Func<bool> done, string what)
        {
            for (ulong start = Time.GetTicksMsec(); !done();)
            {
                if (Time.GetTicksMsec() - start > 90000) throw new TimeoutException(what);
                await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
        async Task Picture(string name, double delay = 0) { if (pictures) await capture("select-" + name, delay); }
        void Press(string name) => app.Menu!.FindChild(name, true, false).EmitSignal(BaseButton.SignalName.Pressed);

        try
        {
            if (OS.GetEnvironment("CAMP_CHECK_SELECT_ONLY") == "new")
            {
                await NewCharacter();
                return failures == 0;
            }
            string cache = EqAssetsIndex.ResolveCacheRoot(null);
            string other = new[] { "rathemtn", "southkarana", "butcher", "qey2hh1" }.FirstOrDefault(z => CacheLayout.IsCacheCurrent(cache, z)) ?? "gfaydark";
            var made = new[]
            {
                Make("Thessaly", RaceId.WoodElf, ClassId.Ranger, GenderId.Female, 24, "gfaydark"),
                Make("Aldric", RaceId.WoodElf, ClassId.Bard, GenderId.Male, 50, "gfaydark"),
                Make("Borin", RaceId.Dwarf, ClassId.Paladin, GenderId.Male, 38, other),
            };
            // The last written comes first.
            foreach (var save in made.Reverse())
            {
                save.Write(CharacterSave.DirectoryPath);
                File.SetLastWriteTimeUtc(Path.Combine(CharacterSave.DirectoryPath, save.Id + ".json"), DateTime.UtcNow.AddMinutes(-Array.IndexOf(made, save) - 1));
            }
            string Files() => string.Join("|", Directory.GetFiles(folder.FullName, "*", SearchOption.AllDirectories).Order().Select(f => f + File.GetLastWriteTimeUtc(f).Ticks));
            string before = Files();

            _ = select();
            await Until(() => app.SelectReady, "the first character");
            await Wait(1.6);
            Check(app.Menu!.Select!.Index == 0 && app.Stage!.Player!.GlobalPosition.IsFinite(), "the last played character is shown first");
            Check(app.World == null && app.Stage!.Gameplay == null && app.Stage.Mobs == null, "nothing lives in the zone");
            var spot = app.Stage!.Player!.GlobalPosition;
            await Picture("1-first");
            Press("Character1");
            await Until(() => app.SelectReady, "a character of the same zone");
            Check(app.Stage!.Draft!.Name == "Aldric" && app.Stages.Count == 1, "the second stands in the same zone");
            await Picture("2-same-zone", .9);
            Press("Character2");
            await Until(() => app.SelectReady, "another zone");
            Check(app.Stage!.ZoneCode == other && app.Stage.Draft!.Name == "Borin", $"the third stands in {other}");
            await Picture("3-other-zone", .9);
            Press("Character1");
            Press("Character2");
            Press("Character0");
            await Until(() => app.SelectReady, "quick changes");
            await Wait(.6);
            Check(app.Stage!.Draft!.Name == "Thessaly" && app.Stage.Player!.GlobalPosition.DistanceTo(spot) < .1f, "quick changes end on the last choice, in the same spot");
            Check(Files() == before, "choosing characters writes no file");

            for (int round = 0; round < 2; round++)
            {
                spot = app.Stage!.Player!.GlobalPosition;
                var stage = app.Stage;
                var zone = stage.Zone;
                Press("EnterWorld");
                await Until(() => app.World?.Gameplay != null && app.Entering, "the game");
                Check(app.World == stage && stage.Zone == zone, "the game starts in the zone on screen");
                if (pictures) for (int i = 0; i < 5; i++) await Picture($"4-swing-{round}-{i}", .3);
                await Until(() => !app.Entering, "the swing");
                var world = app.World!;
                Check(world.Player!.GlobalPosition.DistanceTo(spot) < .3f, $"the character moved {world.Player.GlobalPosition.DistanceTo(spot):F2} m");
                Check(world.CameraRig.Camera.Current, "the game camera is on");
                Check(app.Stages.Count == 0, "the other zones are gone");
                Check(world.Gameplay!.ActionBar.GetChildren().OfType<CanvasItem>().All(c => c.Modulate.A > .99f), "the panels are fully there");
                await Wait(.3);
                Check(world.Player.InputEnabled, "the character can move");
                await Picture($"5-playing-{round}", .5);
                if (round == 1) break;
                world.Player.SetTestInput(new Vector2(0, 1));
                await Wait(1.2);
                world.Player.SetTestInput(Vector2.Zero);
                await Wait(.5);
                var left = world.Player.GlobalPosition;
                Check(left.DistanceTo(spot) > 1f, $"walked {left.DistanceTo(spot):F1} m");
                world.Gameplay.Escape.Open();
                world.Gameplay.Escape.CampToRoster();
                await Picture("6-back-swing", 1.1);
                await Until(() => app.SelectReady, "character select again");
                await Wait(1);
                Check(app.World == null && app.Stage!.Gameplay == null && app.Stage.WorldRoot.FindChild("ContentWorldRenderer", true, false) == null, "leaving empties the zone");
                Check(app.Stage!.Player!.GlobalPosition.DistanceTo(left) < .3f, $"the character stands {app.Stage.Player.GlobalPosition.DistanceTo(left):F2} m from where they left");
                await Picture("7-back", .3);
            }
        }
        catch (Exception ex) { Check(false, ex.ToString()); }
        finally
        {
            foreach (string time in app.SelectTimes) GD.Print("SELECT time " + time);
            GD.Print($"SELECT {failures} failures");
            app.StopSaving();
            CharacterSave.TestFolder = null;
            folder.Delete(true);
        }
        return failures == 0;

        // No characters yet, then a new one, a death, and a way back.
        async Task NewCharacter()
        {
            _ = select();
            await Until(() => app.Menu != null, "the welcome page");
            Check(app.Menu!.Select == null && app.Stage == null, "without characters there is only the welcome page");
            app.Menu.ShowCreation();
            var draft = Make("Newcomer", RaceId.WoodElf, ClassId.Druid, GenderId.Female, 1, "gfaydark").Draft;
            app.Menu.SetDraft(draft);
            Check(app.Menu.ConfirmDraftForTest(), "a new character is accepted");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "the new character's game");
            await Wait(.3);
            var world = app.World!;
            Check(world.Gameplay!.Character.Name == "Newcomer" && world.CameraRig.Camera.Current && world.Player!.InputEnabled, "the new character can play");
            Check(CharacterSave.Read(CharacterSave.DirectoryPath) is [{ Zone: "gfaydark", Draft.Name: "Newcomer" }], "the new character is saved");
            await Picture("8-new");
            world.Gameplay.Character.TakeDamage(world.Gameplay.Character.MaxHp + 100);
            await Wait(.2);
            world.Gameplay.Escape.CampToRoster();
            await Until(() => app.SelectReady, "character select after a death");
            await Wait(.8);
            Check(app.Stage!.Player is { IsDead: false } && app.Stage.Player.GlobalPosition.DistanceTo(app.Stage.HomeSpawn ?? app.Stage.PlayerSpawn) < 2f, "after a death the character stands at home");
            await Picture("9-after-death", .3);
            app.Menu!.ShowCreation();
            await Picture("10-create", .5);
            app.Menu.ShowTitle();
            Press("EnterWorld");
            await Until(() => app.World?.Gameplay != null && !app.Entering, "entering again");
            Check(app.World!.Gameplay!.Character.IsAlive, "and lives again");
        }
    }

    private static CharacterSave Make(string name, RaceId race, ClassId profession, GenderId gender, int level, string zone)
    {
        var draft = new CharacterDraft { Name = name, Race = race, Class = profession, Gender = gender, Deity = CharacterCreationRules.GetAvailableDeities(race, profession)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var state = new CharacterState(draft);
        state.SetEquipmentSet(GearTier.Starter);
        return new CharacterSave { Draft = draft, Level = level, Zone = zone, Gear = new(state.EquippedItemIds) };
    }
}
