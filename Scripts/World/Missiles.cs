using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.UI;
using Godot;

namespace CampCheck.World;

/// <summary>Arrows and thrown weapons on their way to the target. Only a picture: the combat engine decides what they do.</summary>
internal sealed partial class Missiles : Node3D
{
    private const float ArrowLength = .75f, SpinsPerSecond = 3f;

    private sealed record Flight(Node3D Body, CombatMob Mob, Vector3 From, float Seconds, bool Spins) { public float Age; }

    private readonly WorldSession _world;
    private readonly GameplaySession _game;
    private readonly List<Flight> _flying = new();
    internal int Count => _flying.Count;

    internal Missiles(WorldSession world, GameplaySession game)
    {
        Name = "Missiles";
        _world = world;
        _game = game;
        game.Combat.PlayerShot += Launch;
    }

    private void Launch(CombatMob mob, ItemDef missile, float seconds)
    {
        if (_world.Player is not { } player) return;
        bool arrow = missile.IsArrow;
        Node3D body = (arrow ? null : _game.Actors.HeldModel(missile.WeaponVisual?.EqModelCode ?? "")) ?? Arrow();
        AddChild(body);
        Vector3 from = player.VisualPosition + Vector3.Up * player.VisualHeightMeters * .75f;
        body.GlobalPosition = from;
        _flying.Add(new Flight(body, mob, from, Math.Max(.05f, seconds), !arrow));
    }

    /// <summary>A plain shaft with a head and feathers, pointing along -Z.</summary>
    private static Node3D Arrow()
    {
        var root = new Node3D();
        void Part(PrimitiveMesh mesh, float at, string color)
        {
            mesh.Material = new StandardMaterial3D { AlbedoColor = new Color(color), Roughness = .8f };
            root.AddChild(new MeshInstance3D { Mesh = mesh, Position = new Vector3(0, 0, at), RotationDegrees = new Vector3(-90, 0, 0) });
        }
        Part(new CylinderMesh { TopRadius = .008f, BottomRadius = .008f, Height = ArrowLength, RadialSegments = 6 }, 0, "8a6a42");
        Part(new CylinderMesh { TopRadius = 0f, BottomRadius = .018f, Height = .06f, RadialSegments = 6 }, -ArrowLength / 2 - .03f, "9a9da3");
        Part(new CylinderMesh { TopRadius = .008f, BottomRadius = .028f, Height = .12f, RadialSegments = 4 }, ArrowLength / 2 - .08f, "d8d2c4");
        return root;
    }

    public override void _Process(double delta)
    {
        for (int i = _flying.Count - 1; i >= 0; i--)
        {
            Flight flight = _flying[i];
            flight.Age += (float)delta;
            float share = flight.Age / flight.Seconds;
            if (share >= 1f) { flight.Body.QueueFree(); _flying.RemoveAt(i); continue; }
            Vector3 to = new Vector3(flight.Mob.X, flight.Mob.Y, flight.Mob.Z) + Vector3.Up * _game.Actors.GetActorHeight(flight.Mob.DefId) * .55f;
            // A shallow arc, higher for a longer way.
            float lift = flight.From.DistanceTo(to) * .03f;
            Vector3 At(float s) => flight.From.Lerp(to, s) + Vector3.Up * lift * 4f * s * (1f - s);
            Vector3 here = At(share), ahead = At(Math.Min(1f, share + .02f)) - here;
            flight.Body.GlobalPosition = here;
            if (ahead.LengthSquared() < 1e-6f || Math.Abs(ahead.Normalized().Y) > .99f) continue;
            flight.Body.LookAt(here + ahead, Vector3.Up);
            if (flight.Spins) flight.Body.RotateObjectLocal(Vector3.Right, -flight.Age * SpinsPerSecond * Mathf.Tau);
        }
    }
}
