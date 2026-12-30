using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The ways into the later expansions in the real zones: boats, spires and books. CAMP_CHECK_PASSAGES=oasis,butcher opens
/// everything, looks at each passage of those zones and at everyone's arrival there. With a display it takes pictures too.
/// </summary>
internal static class PassageChecks
{
    /// <summary>Somebody of the people who begin in the zone, so that they are looked at as well.</summary>
    internal static CharacterDraft Traveler(string zone)
    {
        var (race, cls) = zone switch
        {
            "sharvahl" => (RaceId.VahShir, ClassId.Beastlord), "cabeast" => (RaceId.Iksar, ClassId.Warrior), "cabwest" => (RaceId.Iksar, ClassId.Necromancer),
            "grobb" => (RaceId.Troll, ClassId.Warrior), "oggok" => (RaceId.Ogre, ClassId.Warrior), "neriaka" or "neriakb" or "neriakc" => (RaceId.DarkElf, ClassId.Warrior),
            _ => (RaceId.WoodElf, ClassId.Warrior),
        };
        var draft = new CharacterDraft { Name = "Camper", Race = race, Class = cls, Deity = CharacterCreationRules.GetAvailableDeities(race, cls)[0], FaceIndex = race == RaceId.VahShir ? 3 : 0 };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        return draft;
    }

    internal static async Task<int> RunZone(GameplaySession game, WorldSession world, Func<string, double, Task>? capture)
    {
        string zone = world.ZoneCode;
        int failures = 0;
        void Check(bool ok, string text)
        {
            GD.Print($"PASSAGES {zone} {(ok ? "ok  " : "FAIL")} {text}");
            if (!ok) failures++;
        }
        var player = world.Player!;
        var tree = world.WorldRoot.GetTree();
        Vector3 home = player.GlobalPosition;
        // What there is to see: the thing itself, how far to stand from it, and its size.
        var sights = new List<(string Name, Vector3 At, Vector3? Stand, float Away)>();
        foreach (var boat in game.Ferries?.All ?? []) sights.Add((boat.Def.Name, boat.Place.Origin + Vector3.Up * 4f, null, 55f));
        if (EqZoneMapper.TryLoad(world.AssetsRoot, zone, world.Meta.UnitScale) is { } mapper)
            foreach (var portal in ZoneExits.Portals.Where(p => p.Zone == zone))
            {
                Vector3 at = mapper.ToWorld(portal.At[0], portal.At[1], portal.At[2]);
                float floor = world.ClosestFloor(at.X, at.Z, at.Y, 3f, float.NaN);
                Check(!float.IsNaN(floor), $"the circle to {portal.Name} has a floor");
                sights.Add(("circle to " + portal.Name, at, null, 22f));
            }
        // The lights in the circles: only while the way is open, and brighter for whoever waits. A second is enough, ten would lead away.
        if (PortalCircles.In(zone).ToArray() is { Length: > 0 } circles && world.Places is { } places)
        {
            var nodes = world.Zone.GetNodeOrNull<Node3D>(PortalCircles.Name);
            Check(nodes?.GetChildCount() == circles.Length, $"{nodes?.GetChildCount() ?? 0} of {circles.Length} circles have their lights");
            for (int i = 0; i < circles.Length && nodes != null; i++)
            {
                var node = nodes.GetChild<Node3D>(i);
                float Glow() => node.GetChild<OmniLight3D>(2).LightEnergy;
                player.TeleportTo(node.GlobalPosition + Vector3.Right * 40f + Vector3.Up * 30f);
                await tree.ToSignal(tree.CreateTimer(.6), SceneTreeTimer.SignalName.Timeout);
                bool open = node.Visible;
                float calm = Glow();
                Expansions.Set(0);
                await tree.ToSignal(tree.CreateTimer(.4), SceneTreeTimer.SignalName.Timeout);
                bool closed = !node.Visible || Math.Max(ZoneExits.Era(zone), 0) >= ZoneExits.Era(circles[i].To.To);
                Expansions.Set(Expansions.PlanesOfPower);
                player.TeleportTo(node.GlobalPosition + Vector3.Up * .3f);
                await tree.ToSignal(tree.CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
                Check(open && closed && Glow() > calm, $"the circle to {circles[i].Name}: shown {open}, gone while its expansion is closed {closed}, light {calm:0.00}, {Glow():0.00} after a second in it");
                player.TeleportTo(node.GlobalPosition + Vector3.Right * 40f + Vector3.Up * 30f);
                await tree.ToSignal(tree.CreateTimer(.2), SceneTreeTimer.SignalName.Timeout);
            }
            player.TeleportTo(home);
        }
        var missing = game.Doors?.Missing.ToList() ?? [];
        Check(missing.Count == 0, $"{game.Doors?.All.Count ?? 0} objects have their model{string.Concat(missing.Select(m => ", not " + m))}");
        foreach (var door in game.Doors?.All.Where(d => d.Def.Kind == DoorKind.Teleporter && d.Def.From > 0) ?? [])
            sights.Add(($"{door.Def.Model} {door.Def.Id} to {door.Def.To!.Zone}", door.Bounds.GetCenter(), null, 5f));
        if (zone is "sharvahl" or "cabeast" or "cabwest") sights.Add((world.Player.Name + " at home", home + Vector3.Up * 1.2f, home, 4.5f));

        var camera = new Camera3D { Fov = 60, Far = 2500 };
        if (capture != null)
        {
            game.ActionBar.Hide();
            game.Chat.Hide();
            world.Hud.Hide();
            world.WorldRoot.AddChild(camera);
            camera.MakeCurrent();
        }
        var space = world.WorldRoot.GetWorld3D().DirectSpaceState;
        int number = 0;
        foreach (var (name, at, stand, away) in sights)
        {
            // A place on the ground from which it can be seen.
            Vector3? spot = stand;
            for (int i = 0; i < 32 && spot == null; i++)
            {
                float turn = i * MathF.Tau / 16, far = i < 16 ? 3f : 6f;
                Vector3 there = at + new Vector3(MathF.Sin(turn) * far, 0f, MathF.Cos(turn) * far);
                float ground = world.ClosestFloor(there.X, there.Z, at.Y, 4f, float.NaN);
                if (!float.IsNaN(ground) && space.IntersectRay(PhysicsRayQueryParameters3D.Create(new Vector3(there.X, ground + 1.7f, there.Z), at, 1)) is var wall
                    && (wall.Count == 0 || wall["position"].AsVector3().DistanceTo(at) < 1.5f)) spot = new Vector3(there.X, ground, there.Z);
            }
            Check(spot != null, $"{name} can be walked up to");
            if (spot is not { } place) continue;
            player.TeleportTo(place + Vector3.Up * .1f);
            if (capture == null) continue;
            player.InputEnabled = false;
            Vector3 eye = at, best = at + Vector3.Up * 3f;
            float room = -1f;
            for (int i = 0; i < 16; i++)
            {
                float turn = i * MathF.Tau / 16;
                Vector3 wanted = at + new Vector3(MathF.Sin(turn) * away, away * .3f, MathF.Cos(turn) * away);
                var wall = space.IntersectRay(PhysicsRayQueryParameters3D.Create(eye + Vector3.Up * 1.5f, wanted, 1));
                float clear = wall.Count == 0 ? away : wall["position"].AsVector3().DistanceTo(eye) * .85f;
                // The side where the player stands shows both.
                clear += new Vector2(wanted.X - at.X, wanted.Z - at.Z).Normalized().Dot(new Vector2(place.X - at.X, place.Z - at.Z).Normalized()) * away * .3f;
                if (clear > room) (room, best) = (clear, wall.Count == 0 ? wanted : eye.Lerp(wall["position"].AsVector3(), .85f));
            }
            camera.GlobalPosition = best;
            camera.LookAt(eye);
            await capture($"passage-{zone}-{++number}", 3);
        }
        camera.QueueFree();
        player.InputEnabled = true;
        if (sights.Count > 0 || ZoneExits.Era(zone) > 0) failures += await ZoneLineChecks.RunZone(game, world) ? 0 : 1;
        GD.Print($"PASSAGES {zone}: {failures} failures");
        return failures;
    }
}
