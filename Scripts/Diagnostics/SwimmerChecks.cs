using CampCheck.Game;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The creatures that live in the water of whichever zone is loaded: they swim with the swimming animation, come ashore after
/// a player if they can walk, and go back. With a display it takes pictures. CAMP_CHECK_FEEL_ONLY=swimmers.
/// </summary>
internal static class SwimmerChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        int failures = 0;
        void Check(bool ok, string text) { GD.Print($"SWIMMER {(ok ? "ok  " : "FAIL")} {world.ZoneCode} {text}"); if (!ok) failures++; }
        static Vector3 At(SpawnedNpc n) => new(n.WorldX, n.WorldY, n.WorldZ);
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
        bool Wet(Vector3 p) => world.Water?.Contains(p) == true;
        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        player.InputEnabled = false;
        player.SetTestInput(Vector2.Zero);
        var content = game.Content;
        var swimmers = content.Npcs.Where(n => n.IsAlive && n.Def.IsAttackable && n.Swimming).ToList();
        Check(swimmers.Count > 0, $"{swimmers.Count} of {content.Npcs.Count(n => n.IsAlive)} creatures swim");
        if (swimmers.Count == 0) return false;

        Camera3D? camera = null;
        if (capture != null)
        {
            foreach (var window in game.FindChildren("*", "CanvasLayer", true, false).OfType<CanvasLayer>()) window.Hide();
            world.Hud.Hide();
            camera = new Camera3D { Fov = 60, Far = 1800 };
            game.AddChild(camera);
            camera.MakeCurrent();
        }

        // ----- The three with the most company, one of each kind. Someone far off is not drawn, so the player goes along.
        var shown = swimmers.OrderByDescending(n => swimmers.Count(o => At(o).DistanceTo(At(n)) < 40f)).DistinctBy(n => n.Def.ModelCode).Take(3).ToList();
        foreach (var npc in shown)
        {
            game.Combat.Mobs.First(m => m.DefId == npc.Id).AttacksOnSight = false;
            player.SetDebugMovement(true, true);
            player.TeleportTo(At(npc) + new Vector3(0, 30, 30));
            var before = At(npc);
            for (int i = 0; i < 12; i++) { await Wait(.1); if (At(npc).DistanceTo(before) > .3f) break; }
            GD.Print($"SWIMMER      {npc.Name} ({npc.Def.ModelCode}) at {At(npc)}, moves {At(npc).DistanceTo(before):0.0} m, plays {game.Actors.StateOf(npc.Id)}");
            Check(npc.Swimming && Wet(At(npc) + Vector3.Up * .5f), $"{npc.Name} is in the water");
            if (!ContentRuntime.IsFish(npc)) Check(game.Actors.StateOf(npc.Id) == AvatarAnimState.Swim || !game.Actors.CanSwim(npc.Id), $"{npc.Name} {(game.Actors.CanSwim(npc.Id) ? "plays the swimming animation" : "has no swimming animation and walks")}");
            if (camera == null) continue;
            var way = new Vector3(MathF.Sin(npc.Yaw), 0, MathF.Cos(npc.Yaw)).Rotated(Vector3.Up, 1.2f);
            for (int side = 0; side < 8; side++, way = way.Rotated(Vector3.Up, Mathf.Pi / 4))
                if (Wet(At(npc) + way * 5 + Vector3.Up * .8f) && world.ClosestFloor(npc.WorldX + way.X * 5, npc.WorldZ + way.Z * 5, npc.WorldY, 1.2f, float.NaN) is float.NaN) break;
            camera.GlobalPosition = At(npc) + way * 5 + Vector3.Up * .8f;
            camera.LookAt(At(npc) + Vector3.Up * .8f);
            await capture!($"swimmer-{world.ZoneCode}-{npc.Def.ModelCode}", .1);
        }

        // ----- From above, as a player on the shore sees the lake.
        var centre = At(shown[0]);
        float top = centre.Y;
        while (top < centre.Y + 200 && Wet(new Vector3(centre.X, top, centre.Z))) top += .5f;
        bool open = world.ClosestFloor(centre.X, centre.Z, top + 20, 18, float.NaN) is float.NaN;
        if (camera != null && open)
        {
            camera.GlobalPosition = new Vector3(centre.X, top + 9, centre.Z + 60);
            camera.LookAt(new Vector3(centre.X, top + 2, centre.Z - 60));
            await capture!($"swimmer-{world.ZoneCode}-above", .4);
        }

        // ----- A chase onto land and the way back.
        Vector3? Shore(Vector3 from)
        {
            for (int r = 6; r <= 90; r += 4)
                for (int a = 0; a < 24; a++)
                {
                    var p = from + Vector3.Forward.Rotated(Vector3.Up, a * Mathf.Pi / 12) * r;
                    float y = world.ClosestFloor(p.X, p.Z, top + 1.5f, 1.4f, float.NaN);
                    if (float.IsNaN(y) || Wet(new Vector3(p.X, y + .05f, p.Z))) continue;
                    // Level enough to walk up from the water, and out of its reach from there.
                    var step = (new Vector3(from.X, 0, from.Z) - new Vector3(p.X, 0, p.Z)).Normalized();
                    bool gentle = true;
                    for (float d = 0, last = y; d < 16 && gentle; d++)
                    {
                        float next = world.ClosestFloor(p.X + step.X * d, p.Z + step.Z * d, last, 1f, float.NaN);
                        gentle = !float.IsNaN(next);
                        if (gentle && Wet(new Vector3(p.X, next + 1.5f, p.Z) + step * d)) { gentle = d >= 6; break; }
                        last = next;
                    }
                    if (gentle) return new Vector3(p.X, y, p.Z);
                }
            return null;
        }
        var pairs = swimmers.Where(n => !ContentRuntime.IsFish(n) && n.IsAlive).Select(n => (Npc: n, Land: Shore(At(n)))).Where(p => p.Land != null).OrderBy(p => At(p.Npc).DistanceTo(p.Land!.Value)).ToList();
        GD.Print($"SWIMMER      {pairs.Count} walkers swim near a shore");
        if (pairs.Count > 0)
        {
            var (npc, land) = pairs[0];
            var home = At(npc);
            player.SetDebugMovement(false, false);
            player.TeleportTo(land!.Value);
            var mob = game.Combat.Mobs.First(m => m.DefId == npc.Id);
            mob.DebugUnkillable = true;
            foreach (var other in game.Combat.Mobs) other.AttacksOnSight = false;
            mob.Aggroed = true;
            float reach = CombatEngine.MeleeRange(mob);
            bool air = false;
            float took = 0;
            for (; took < 40 && At(npc).DistanceTo(land.Value) > reach; took += .1f)
            {
                game.TickForTest(.1f, 3);
                air |= !Wet(At(npc) + Vector3.Up * .3f) && world.ClosestFloor(npc.WorldX, npc.WorldZ, npc.WorldY, 1.5f, float.NaN) is float.NaN;
            }
            Check(At(npc).DistanceTo(land.Value) <= reach + .1f && !npc.Swimming && !air, $"{npc.Name} came ashore in {took:0} s, {At(npc).DistanceTo(land.Value):0.0} m from the player, ever in the air: {air}");
            if (camera != null)
            {
                camera.GlobalPosition = land.Value + new Vector3(5, 3, 5);
                camera.LookAt((At(npc) + land.Value) * .5f + Vector3.Up);
                await capture!($"swimmer-{world.ZoneCode}-ashore", .2);
            }
            player.SetDebugMovement(true, true);
            player.TeleportTo(land.Value + Vector3.Up * 120);
            mob.Aggroed = false;
            for (took = 0; took < 60 && (npc.Busy || !npc.Swimming); took += .1f) { game.TickForTest(.1f, 3); if (mob.Aggroed) mob.Aggroed = false; }
            Check(npc.Swimming && !npc.Busy && Wet(At(npc) + Vector3.Up * .3f), $"{npc.Name} is back in the water after {took:0} s, {At(npc).DistanceTo(home):0.0} m from where it was");
        }

        // ----- A fish stays in, whoever stands on the shore.
        var fish = swimmers.Where(n => ContentRuntime.IsFish(n) && n.IsAlive).Select(n => (Npc: n, Land: Shore(At(n)))).FirstOrDefault(p => p.Land != null);
        if (fish.Npc is { } swimmer)
        {
            player.SetDebugMovement(false, false);
            player.TeleportTo(fish.Land!.Value);
            game.Combat.Mobs.First(m => m.DefId == swimmer.Id).Aggroed = true;
            bool beached = false;
            for (int i = 0; i < 200; i++) { game.TickForTest(.1f, 3); beached |= !Wet(At(swimmer) + Vector3.Up * .6f); }
            Check(!beached, $"{swimmer.Name} stays in the water, {At(swimmer).DistanceTo(fish.Land.Value):0.0} m from the player");
        }
        GD.Print($"SWIMMER finished {world.ZoneCode}: {failures} failures");
        return failures == 0;
    }
}
