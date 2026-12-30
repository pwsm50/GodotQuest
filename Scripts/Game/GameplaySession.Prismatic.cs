using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Whoever used the Sleeper's breastplate is prismatic, here and in the games of the others. Only that they are goes over the server, with
// their look; every game draws the rest by itself. docs/reference/sleepers-breastplate.md
public partial class GameplaySession
{
    private readonly Dictionary<string, PrismaticLook> _prismatic = new();

    /// <summary>The player's own look, or that of another player by the id of their body.</summary>
    internal PrismaticLook? PrismaticForTest(string id = "") => _prismatic.GetValueOrDefault(id);

    private void TickPrismatic(float dt)
    {
        if (IsServer) return;
        if (_world.Player is { } player)
        {
            Character.KeepLight();
            bool swims = player.IsSwimming || player.Water?.Contains(player.GlobalPosition + Vector3.Up * .1f) == true, floats = player.HoverMeters > 0f;
            var floor = player.FloorPosition;
            Show("", player, Character.IsPrismatic && !player.IsDead, Combat.IsGhostly,
                new(player.VisualPosition, swims ? null : player.IsGrounded ? floor.Y : Under(floor), player.VisualHeightMeters,
                    player.IsGrounded && !floats && !swims && Character.Mount == null, player.IsBodyHidden));
        }
        foreach (var peer in _peers.Values)
        {
            var actor = peer.Actor;
            bool known = _prismatic.ContainsKey(actor.Id);
            if (!actor.Prismatic && !known) continue;
            var body = Actors.HolderOf(actor.Id);
            var at = body?.GlobalPosition ?? At(actor);
            bool airborne = actor.Hover > 0f || actor.Pose is AvatarAnimState.Jump or AvatarAnimState.Fall or AvatarAnimState.Climb;
            bool wet = actor.Swimming || _world.Water?.Contains(at + Vector3.Up * .1f) == true;
            Show(actor.Id, body, actor.Prismatic && actor.CurrentHp > 0 && actor.Pose != AvatarAnimState.Death, actor.Ghostly || actor.Unseen,
                new(at, wet ? null : airborne ? Under(At(actor)) : at.Y, actor.Def.HeightFeet * EqRaceHeights.CharacterMetersPerFoot, !airborne && !wet && actor.Mount == null, false));
        }
        foreach (string gone in _prismatic.Keys.Where(id => id != "" && _peers.Values.All(p => p.Actor.Id != id)).ToList()) Forget(gone);

        float? Under(Vector3 at) => _world.ClosestFloor(at.X, at.Z, at.Y - 1.5f, 3.5f, float.NaN) is var y && float.IsNaN(y) ? null : y;

        void Show(string id, Node3D? body, bool on, bool hidden, PrismaticLook.Spot spot)
        {
            if (!_prismatic.TryGetValue(id, out var look))
            {
                if (!on || hidden || body == null) return;
                AddChild(_prismatic[id] = look = new PrismaticLook(_world.AssetsRoot));
            }
            look.Step(body, on, hidden, spot, _world.Sky.Look, (x, z, near) => _world.ClosestFloor(x, z, near, 1f, float.NaN), dt);
            if (look.IsOver && !on) Forget(id);
        }

        void Forget(string id)
        {
            if (_prismatic.Remove(id, out var look)) look.QueueFree();
        }
    }
}
