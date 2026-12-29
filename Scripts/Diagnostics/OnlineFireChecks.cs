using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The ring of fire in the Plane of Fear on a server: players and the server's creatures swim in it. CAMP_CHECK_ONLINE_ONLY=fire runs
/// this in the open zone, and CAMP_CHECK_ONLINE_ONLY=copies with CAMP_CHECK_COPIES=fear also in a private copy. Needs the real zone
/// with its fearplane_regions.json.
/// </summary>
internal static class OnlineFireChecks
{
    internal static async Task Run(CampCheckApp app, OnlineClient friend, string character, PlayerLook look, Action<string> tell, List<PlayerMove> seen, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        tell("expansions planes");
        await Wait(.5);
        await app.TravelAsync(app.World!, "fearplane", null);
        await Until(() => app.World is { ZoneCode: "fearplane", Gameplay: { IsShared: true, HasCreatures: true } } && !app.Entering, "the Plane of Fear", 90);
        app.World!.Gameplay!.Character.DebugUnkillable = true;
        Check(await friend.EnterAsync(character, "fearplane", look, app.World.Gameplay.MoveNow()) == null, "the friend comes along");
        await InFire(app, friend, seen, Check, Until, Wait);
    }

    /// <param name="seen">What the friend hears of the player's movement.</param>
    internal static async Task InFire(CampCheckApp app, OnlineClient friend, List<PlayerMove> seen, Action<bool, string> Check, Func<Func<bool>, string, double, Task> Until, Func<double, Task> Wait)
    {
        var world = app.World!;
        var game = world.Gameplay!;
        var player = world.Player!;
        static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
        await Until(() => game.OtherPlayers.Any(), "the two to see each other", 10);
        game.Character.SetLevel(60);
        game.Character.DebugUnkillable = true;
        var spots = LavaChecks.Spots(world, world.Regions!.Burns).Where(s => s.Top - s.Bed.Y > 12).ToArray();
        // Creatures that can be fought, and the piece of the ring nearest to one of them.
        var (hunter, spot) = game.Content.Npcs.Where(n => n is { IsAlive: true } && !n.Def.IsRaidBoss && game.MobOf(n) != null)
            .SelectMany(n => spots.Select(s => (Npc: n, s.Bed))).MinBy(x => At(x.Npc).DistanceTo(x.Bed));
        int burns = 0;
        void Hurt(Game.Combat.CombatMob? mob, string kind, int value) { if (mob == null && kind == "Damage" && player.IsBurning) burns++; }
        game.Combat.CombatText += Hurt;
        player.SetDebugMovement(true, false);
        player.SetTestInput(Vector2.Zero);
        seen.Clear();
        player.TeleportTo(spot + Vector3.Up * 6f);
        await Until(() => player.IsSwimming, "the player to swim in the fire", 5);
        await Wait(1);
        GD.Print($"ONLINE      swimming in state {player.CurrentState}, the friend hears {seen.Count} moves, the last {(AvatarAnimState)seen.LastOrDefault().State} at {seen.LastOrDefault().Y - spot.Y:F1} m, the player is at {player.GlobalPosition.Y - spot.Y:F1}");
        await Until(() => player.IsSwimming && seen.LastOrDefault() is { State: (byte)AvatarAnimState.Swim or (byte)AvatarAnimState.SwimIdle } last && MathF.Abs(last.Y - player.GlobalPosition.Y) < .5f, "the friend to see the player swim in the fire", 10);
        Check(player.GlobalPosition.Y > spot.Y + 5f, $"the friend sees the player swim {player.GlobalPosition.Y - spot.Y:F1} m up in the fire");
        await Until(() => burns >= 2, "the burns", 8);
        Check(!player.IsUnderWater, "the fire burns, and nobody drowns in it");

        var mob = game.MobOf(hunter)!;
        game.Combat.DamageMob(mob, 1, "a check");
        float from = At(hunter).DistanceTo(player.GlobalPosition), near = from;
        await Until(() => (near = At(hunter).DistanceTo(player.GlobalPosition)) < 6f && hunter.Swimming, $"{hunter.Name}, {from:F0} m away, to swim up", 60);
        int health = mob.Hp;
        await Wait(5);
        Check(hunter.IsAlive && mob.Hp >= health, $"{hunter.Name} came from {from:F0} m away and swims {At(hunter).Y - spot.Y:F1} m up, {near:F1} m from the player, and the fire does not hurt it");

        friend.Move(new PlayerMove((uint)Time.GetTicksMsec(), spot.X, spot.Y + 4f, spot.Z, 0, (byte)AvatarAnimState.Swim, 100));
        await Until(() => game.OtherPlayers.Single().Swimming, "the friend's swimming", 10);
        Check(true, "the player sees the friend swim there too");
        game.Combat.CombatText -= Hurt;
    }
}
