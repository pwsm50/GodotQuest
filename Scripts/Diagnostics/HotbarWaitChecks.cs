using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>What a hotbar shows of abilities that have to wait: CAMP_CHECK_INVENTORY_ONLY=1 alone, CAMP_CHECK_ONLINE_ONLY=waits on a server.</summary>
internal static class HotbarWaitChecks
{
    /// <summary>It waits almost five minutes, on a timer of its own.</summary>
    internal const string Slow = "monk_mend";

    internal static async Task Run(GameplaySession game, Action<bool, string> check, Func<string, Task> capture)
    {
        var (bar, combat, character) = (game.ActionBar, game.Combat, game.Character);
        async Task Frames() { for (int i = 0; i < 3; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        CooldownShade On(int slot) => bar.WaitForTest(slot)!;
        check(CooldownShade.Clock(.2f) == "0:01" && CooldownShade.Clock(59.5f) == "1:00" && CooldownShade.Clock(61) == "1:01" && CooldownShade.Clock(8640) == "144:00", "the time is told in minutes and seconds");

        character.SetLevel(60);
        ProgressionHelper.LearnAutoAbilities(character);
        combat.RestoreCompanionAndCooldowns(combat.Pet, []);
        // Learned by hand, because a new world has their expansion closed, and Mend is for monks.
        string[] disciplines = ["disc_warrior_evasive", "disc_warrior_resistant"];
        foreach (string id in disciplines.Append(Slow)) character.LearnAbility(id);
        var bars = bar.Snapshot();
        Array.Fill(bars[0].Slots, "");
        (bars[0].Slots[0], bars[0].Slots[1], bars[0].Slots[2], bars[0].Slots[3]) = (Slow, disciplines[0], disciplines[1], "warrior_taunt");
        bar.Restore(bars, []);
        await Frames();
        float side = ((Control)On(0).GetParent()).Size.Y;
        check(Enumerable.Range(0, 4).All(i => On(i) is { Time: "", ShadeHeight: 0 }), "what is ready has no shade and no time");

        character.RestoreAll();
        bar.SlotButtonForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
        await Frames();
        check(On(0).Time is "4:50" or "4:49" && On(0).ShadeHeight > side * .95f, $"a used ability is covered whole and tells its time ({On(0).Time})");
        check(On(3).Time == "", "the others stay ready");
        List<string> said = [];
        combat.Message += said.Add;
        bar.SlotButtonForTest(0).EmitSignal(BaseButton.SignalName.Pressed);
        await Frames();
        check(said.Count == 0 && !combat.TryUseAbility(Slow), "using it too early does nothing and says nothing" + string.Concat(said.Select(s => ": " + s)));
        combat.TryUseAbility("wizard_frost_bolt");
        check(said.Count == 1, "other reasons are still told: " + string.Join(" ", said));
        combat.Message -= said.Add;
        bar.SlotButtonForTest(1).EmitSignal(BaseButton.SignalName.Pressed);
        await Frames();
        check(On(1).Time != "" && On(1).Time == On(2).Time && On(2).ShadeHeight == On(1).ShadeHeight, $"disciplines wait together ({On(2).Time})");

        void Pass(float seconds) { for (float t = 0; t < seconds; t += .1f) combat.Tick(.1f); }
        Pass(116);
        await Frames();
        float share = combat.GetCooldownRemaining(Slow) / 290;
        check(share is > .4f and < .65f && Math.Abs(On(0).ShadeHeight - side * share) < 1.5f, $"the shade has drawn back to {On(0).ShadeHeight / side:P0} with {On(0).Time} left");
        await capture("hotbar_waits");

        // The same after a save, and in one from before the lengths were noted.
        combat.RestoreCompanionAndCooldowns(combat.Pet, combat.SnapshotCooldowns(), combat.SnapshotCooldownLengths());
        check(Math.Abs(combat.GetCooldownShare(Slow) - share) < .05f, "a saved wait goes on where it was");
        combat.RestoreCompanionAndCooldowns(combat.Pet, combat.SnapshotCooldowns());
        check(combat.GetCooldownShare(Slow) > .99f, "one from an older save begins whole");
        Pass(360);
        await Frames();
        check(On(0) is { Time: "", ShadeHeight: 0 } && combat.GetCooldownShare(Slow) == 0, "when the wait is over the picture is clear");

        // A character from before the invented abilities were taken out.
        string[] retired = ["warrior_defensive_stance", "rogue_poison_blade"];
        var save = new CharacterSave();
        save.Capture(game.World);
        foreach (string id in retired) save.Abilities[id] = "auto";
        (save.Hotbars[0].Slots[1], save.Hotbars[0].Slots[2]) = (retired[0], retired[1]);
        save.Cooldowns[retired[0]] = 30;
        save = System.Text.Json.JsonSerializer.Deserialize<CharacterSave>(System.Text.Json.JsonSerializer.Serialize(save))!;
        save.Restore(game.World);
        await Frames();
        check(!retired.Any(character.KnownAbilityIds.Contains) && character.HasLearned(Slow), "an older character loses the invented abilities and keeps the others");
        check(bar.Snapshot()[0].Slots is [Slow, "", "", "warrior_taunt", ..], "their places on the hotbar are free");
    }
}
