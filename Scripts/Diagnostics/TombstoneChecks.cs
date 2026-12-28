using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>The tombstone on the maps where the player died. CAMP_CHECK_FEEL_ONLY=maptombstone in a private world, CAMP_CHECK_ONLINE_ONLY=tombstone on a server.</summary>
internal static class TombstoneChecks
{
    internal static async Task World(GameplaySession game, WorldSession world, Action<bool, string> check, Func<string, Task> capture)
    {
        var (me, player, hud, stones) = (game.Character, world.Player!, world.Hud, game.Tombstones);
        async Task Frames(int n) { for (int i = 0; i < n; i++) await game.ToSignal(game.GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task<bool> Until(Func<bool> done, double seconds = 20)
        {
            for (var clock = System.Diagnostics.Stopwatch.StartNew(); !done(); await Frames(1)) if (clock.Elapsed.TotalSeconds > seconds) return false;
            return true;
        }
        bool Shown(ZoneMapView view) => view.TombstonesDrawn == stones.Places.Count && stones.Places.Count > 0;

        player.InputEnabled = false;
        // The check stands and falls by its own blows, not by a passing creature.
        me.DebugUnkillable = false;
        check(await Until(() => hud.WorldMap.View.HasMap && hud.Minimap.View.HasMap, 60), "the maps are drawn");
        DeathChecks.StandOnGround(world);
        await Frames(5);
        check(stones.Places.Count == 0, "no tombstone while nobody has died");
        me.Inventory.Grant("bone_chip");
        me.TakeDamage(me.MaxHp * 10);
        check(await Until(() => stones.Places.Count == 1), "a death puts up a tombstone");
        var corpse = game.Graves.All.Single();
        Vector3 Lies() => new(corpse.X, corpse.Y, corpse.Z);
        check(stones.Places[0] == Lies(), "where the corpse lies");
        check(await Until(() => me.IsAlive, 30), "alive again");
        if (!hud.WorldMapVisible) hud.ToggleWorldMap();
        check(await Until(() => Shown(hud.WorldMap.View)), "the full map draws it");
        // Beside the corpse, so that the arrow of the player does not cover it.
        void Beside(float off) => player.TeleportTo(new Vector3(corpse.X + off, world.ClosestFloor(corpse.X + off, corpse.Z, corpse.Y, 1e5f, corpse.Y) + .05f, corpse.Z));
        Beside(28);
        await Frames(20);
        await capture("tombstone-map");
        hud.ToggleWorldMap();
        check(await Until(() => Shown(hud.Minimap.View)), "the mini map draws it");
        await capture("tombstone-mini");

        var before = Lies();
        game.ChatInput("/corpse");
        check(await Until(() => stones.Places.Count == 1 && stones.Places[0] == Lies() && Lies().DistanceTo(before) > 5), "it moves with a corpse that is dragged");
        // Another death with nothing on the player.
        me.TakeDamage(me.MaxHp * 10);
        check(await Until(() => game.Graves.All.Count == 2) && await Until(() => me.IsAlive, 30), "a second death with nothing to lose");
        await Frames(5);
        check(stones.Places.Count == 1 && stones.Places[0] == Lies(), "puts up no second tombstone");

        // More than the player can carry.
        for (int i = 0; i < me.Inventory.Root.Slots.Length; i++) me.Inventory.Root.Slots[i] = new() { Id = "field_pouch" };
        Beside(1);
        await Frames(3);
        check(game.LootCorpse(corpse) && !corpse.IsEmpty, "looted in part");
        await Frames(5);
        check(stones.Places.Count == 1, "the tombstone stays while something is left");
        Array.Clear(me.Inventory.Root.Slots);
        check(game.LootCorpse(corpse) && corpse.IsEmpty && await Until(() => stones.Places.Count == 0), "and goes when the corpse is fully looted");
        await Frames(5);
        check(hud.Minimap.View.TombstonesDrawn == 0, "the mini map draws none");
        if (!hud.WorldMapVisible) hud.ToggleWorldMap();
        check(await Until(() => hud.WorldMap.View.TombstonesDrawn == 0), "nor does the full map");
        hud.ToggleWorldMap();
        foreach (var left in game.Graves.All.ToList()) game.Graves.Remove(left);
        me.RestoreAll();
        player.InputEnabled = true;
    }
}
