using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Player;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Lava in whichever zone is loaded: swimming, burning, the view, and the creatures in it. CAMP_CHECK_FEEL_ONLY=lava.</summary>
internal static class LavaChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task> capture)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"LAVA {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        string zone = world.ZoneCode;
        int most = CombatEngine.LavaDamageMost(zone);

        // What players measured: 21 at 88 fire resistance and 10 at 125, and in Veeshan's Peak 184 at 50 and 154 at 140.
        Check(CombatEngine.LavaDamage(50, 88) == 21 && CombatEngine.LavaDamage(50, 125) == 10 && CombatEngine.LavaDamage(200, 50) == 184
            && CombatEngine.LavaDamage(200, 140) == 154, "damage matches what players measured");

        var liquid = world.Regions;
        bool wall = world.Water == null || zone == "freportn"; // a wall of fire and no lava
        var spots = Spots(world);
        Check(liquid != null && spots.Count > 0, $"{zone}: {spots.Count} places in lava");
        if (spots.Count == 0) return false;
        foreach (var ring in world.Fire.Rings) GD.Print($"LAVA fire ring {ring}");
        foreach (var level in spots.GroupBy(s => MathF.Round(s.Top)).OrderByDescending(g => g.Count()).Take(8))
            GD.Print($"LAVA surface near {level.Key} m, {level.Count()} places, deepest {level.Max(s => s.Top - s.Bed.Y):F1} m, at {level.First().Bed}");
        GD.Print("LAVA materials: " + string.Join(' ', world.Meta.Materials.Select(m => m.Name).Where(n => n.Contains("lav", StringComparison.OrdinalIgnoreCase) || n.Contains("mag", StringComparison.OrdinalIgnoreCase))));

        // Creatures that live here go about their business unharmed.
        var natives = game.Content.Npcs.Where(n => n.IsAlive && liquid!.Burns(At(n) + Vector3.Up * .3f)).ToArray();
        var health = game.Content.Npcs.Where(n => n.IsAlive).ToDictionary(n => n, n => n.CurrentHp);
        var bathed = new HashSet<SpawnedNpc>(natives);
        world.Player!.TeleportTo(world.PlayerSpawn);
        for (int i = 0; i < 1200; i++)
        {
            game.Content.Tick(.1f);
            foreach (var n in game.Content.Npcs) if (n.IsAlive && liquid!.Burns(At(n) + Vector3.Up * .3f)) bathed.Add(n);
        }
        Check(bathed.All(n => n.IsAlive && (!health.TryGetValue(n, out int hp) || n.CurrentHp >= hp)),
            $"{natives.Length} creatures start in lava and {bathed.Count} go through it within two minutes, all unharmed: {string.Join(", ", bathed.GroupBy(n => n.Def.Name).Select(g => $"{g.Key} x{g.Count()}"))}");

        var player = world.Player!;
        var me = game.Character;
        me.SetLevel(50);
        me.Heal(100000);
        // Room to swim and to place a camera, so not one of the narrow lava falls.
        bool Open(Vector3 bed, float top) => Enumerable.Range(0, 8).All(a => liquid!.Burns(new Vector3(bed.X, top - .6f, bed.Z) + Vector3.Forward.Rotated(Vector3.Up, a * Mathf.Pi / 4) * 5f));
        var deep = spots.OrderByDescending(s => Open(s.Bed, s.Top)).ThenByDescending(s => MathF.Min(s.Top - s.Bed.Y, 12f)).First();
        float depth = deep.Top - deep.Bed.Y;
        var hits = new List<(double At, int Damage)>();
        game.Combat.CombatText += (mob, kind, value) => { if (mob == null && kind == "Damage" && player.IsBurning) hits.Add((Time.GetTicksMsec() / 1000.0, -value)); };
        Clear(deep.Bed);
        player.SetTestInput(Vector2.Zero);
        player.TeleportTo(new Vector3(deep.Bed.X, MathF.Max(deep.Bed.Y + .1f, wall ? deep.Bed.Y : deep.Top - 2.2f), deep.Bed.Z));
        await Wait(5);
        int expect = CombatEngine.LavaDamage(most, 25 + me.GetResist("SV_FIRE"));
        Check(player.IsBurning && (wall ? !player.IsSwimming : depth < 1.6f || player.IsSwimming), $"stands or swims in lava {depth:F1} m deep, swimming {player.IsSwimming}");
        Check(hits.Count == 3 && hits.All(h => h.Damage == expect), $"5 s in lava: {string.Join(' ', hits.Select(h => h.Damage))}, expected {expect} three times");
        if (player.IsSwimming)
        {
            player.SetTestInput(new Vector2(0, 1));
            await Wait(.3);
            var from = player.GlobalPosition;
            await Wait(1);
            float speed = from.DistanceTo(player.GlobalPosition);
            GD.Print($"LAVA swims {speed:F1} m/s of {me.RunSpeedMetersPerSecond:F1}");
            player.SetTestInput(Vector2.Zero);
        }

        // A creature in the lava reaches a player in the lava.
        me.Heal(100000);
        me.DebugUnkillable = true;
        player.TeleportTo(new Vector3(deep.Bed.X, MathF.Max(deep.Bed.Y + .1f, wall ? deep.Bed.Y : deep.Top - 1.4f), deep.Bed.Z));
        var near = spots.Where(s => Mathf.Abs(s.Top - deep.Top) < .5f && Flat(s.Bed, deep.Bed) is > 5 and < 25).OrderBy(s => Flat(s.Bed, deep.Bed)).FirstOrDefault();
        if (near != default && !wall)
        {
            var hunter = CombatFeelChecks.Spawn(game, near.Bed + Vector3.Up * .1f, "ele", 60, hp: 5000);
            game.Combat.Mobs.Single(m => m.DefId == hunter.Id).Aggroed = true;
            float gap = At(hunter).DistanceTo(player.GlobalPosition), closest = gap;
            for (int i = 0; i < 200; i++) { game.TickForTest(.1f, 2); closest = MathF.Min(closest, At(hunter).DistanceTo(player.GlobalPosition)); }
            Check(closest < 5 && hunter.IsAlive && hunter.CurrentHp >= 5000, $"a creature {gap:F0} m off in the lava came within {closest:F1} m, from {near.Bed} to {At(hunter)} after {player.GlobalPosition}, and is unharmed, at {hunter.CurrentHp}");
            game.Content.NotifyNpcKilled(hunter.Id);
        }

        var view = world.WorldRoot.GetNodeOrNull<UnderwaterView>("UnderwaterView");
        if (!DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase))
        {
            game.ActionBar.Hide();
            game.Chat.Hide();
            world.Hud.Hide();
            foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
            player.SetTestInput(Vector2.Zero, true);
            await Wait(3);
            player.SetTestInput(Vector2.Zero);
            await capture($"lava-{zone}-swim", .3);
            var camera = new Camera3D { Fov = 68, Far = 1800 };
            game.AddChild(camera);
            camera.MakeCurrent();
            var body = player.GlobalPosition;
            camera.GlobalPosition = new Vector3(body.X + 3.5f, deep.Top + 2.2f, body.Z + 3.5f);
            camera.LookAt(new Vector3(body.X, deep.Top, body.Z));
            await capture($"lava-{zone}-surface", .3);
            camera.GlobalPosition = new Vector3(body.X + 1.2f, MathF.Max(deep.Bed.Y + .2f, deep.Top - 1f), body.Z + 1.2f);
            camera.LookAt(body + Vector3.Up * .9f);
            await capture($"lava-{zone}-below", .3);
            Check((view is { Submerged: true, InLava: true }) != wall, wall ? "the view stays clear in fire" : "the view is under lava");
            player.TeleportTo(new Vector3(deep.Bed.X, deep.Top + 2.5f, deep.Bed.Z));
            camera.GlobalPosition = new Vector3(deep.Bed.X + 4, deep.Top + 1.8f, deep.Bed.Z + 4);
            camera.LookAt(new Vector3(deep.Bed.X, deep.Top + .4f, deep.Bed.Z));
            await capture($"lava-{zone}-splash", .75);
            Check(view?.InLava != true, "the view clears above it");
        }

        // Out of the lava nothing burns, and in it a weak character dies.
        me.DebugUnkillable = false;
        player.TeleportTo(world.PlayerSpawn);
        await Wait(.5);
        hits.Clear();
        await Wait(2.5);
        Check(hits.Count == 0 && !player.IsBurning, "nothing burns on dry land");
        me.SetLevel(1);
        player.TeleportTo(new Vector3(deep.Bed.X, MathF.Max(deep.Bed.Y + .1f, wall ? deep.Bed.Y : deep.Top - 1.6f), deep.Bed.Z));
        bool died = false;
        for (int i = 0; i < 40 && !died; i++) { await Wait(.2); died = !me.IsAlive; }
        Check(died, "a new character burns to death");
        await Wait(5);
        Check(me.IsAlive && !player.IsBurning, "and comes back outside the lava");
        GD.Print($"LAVA finished {zone}: {(ok ? "ok" : "problems")}");
        return ok;

        // Nobody from the zone joins in, so every hit is the lava's.
        void Clear(Vector3 around)
        {
            foreach (var n in game.Content.Npcs.Where(n => n.IsAlive && Flat(At(n), around) < 90).ToArray()) game.Content.NotifyNpcKilled(n.Id);
        }
    }

    private static Vector3 At(SpawnedNpc npc) => new(npc.WorldX, npc.WorldY, npc.WorldZ);
    private static float Flat(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();

    /// <summary>Places on a solid bed with lava over it, and the height of the surface.</summary>
    private static List<(Vector3 Bed, float Top)> Spots(WorldSession world)
    {
        var found = new List<(Vector3, float)>();
        if (world.Regions is not { } liquid) return found;
        var b = world.Meta.Bounds;
        var rng = new Random(5);
        for (int i = 0; i < 400000 && found.Count < 1500; i++)
        {
            var p = new Vector3(Mathf.Lerp(b.MinX, b.MaxX, rng.NextSingle()), Mathf.Lerp(b.MinY, b.MaxY, rng.NextSingle()), Mathf.Lerp(b.MinZ, b.MaxZ, rng.NextSingle()));
            if (!liquid.Burns(p)) continue;
            float top = p.Y;
            while (top < p.Y + 80 && liquid.Burns(new(p.X, top + .1f, p.Z))) top += .1f;
            float bed = world.SampleFloorNear(p.X, p.Z, top, 80, .1f, float.NaN);
            if (float.IsNaN(bed) || top - bed < .3f || !liquid.Burns(new(p.X, bed + .1f, p.Z))) continue;
            found.Add((new(p.X, bed, p.Z), top));
        }
        return found;
    }
}
