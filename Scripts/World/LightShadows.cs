using CampCheck.Player;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Gives the fires, lamps and carried lights nearest to the camera a shadow, and fades it in and out when that changes.
/// Each shadow draws all that its light reaches, so only a few have one, see <see cref="Most"/>. While nothing moves near a
/// fire, the graphics card keeps its shadow and draws nothing. docs/reference/fire.md.
/// </summary>
internal sealed partial class LightShadows : Node3D
{
    /// <summary>The zone, as it is drawn. The lights look at <see cref="WallLayer"/> instead.</summary>
    internal const uint ZoneLayer = 1u << 10;
    internal const uint WallLayer = 1u << 11;
    /// <summary>Whoever carries a light that has a shadow. They would stand in it themselves.</summary>
    internal const uint BearerLayer = 1u << 12;
    private const float Often = .15f, Fade = .5f, Stay = 5f, Reach = 38f;
    /// <summary>In daylight fires are too weak for a shadow that anybody would see.</summary>
    private const float Dim = .4f;

    /// <summary>How many lights have a shadow at once. A setting of the player.</summary>
    internal static int Most { get; set; } = UI.GameSettings.DefaultLightShadows;

    private sealed class Carried(OmniLight3D light, Node3D bearer, bool bodies)
    {
        internal readonly bool Bodies = bodies;
        internal readonly OmniLight3D Light = light;
        internal readonly Node3D Bearer = bearer;
    }
    private static readonly List<Carried> Bearers = new();

    /// <summary>All lights that are carried.</summary>
    internal static IEnumerable<OmniLight3D> Borne => Bearers.Select(b => b.Light);

    private sealed class Cast(OmniLight3D light, Node3D? bearer)
    {
        internal readonly OmniLight3D Light = light;
        internal readonly Node3D? Bearer = bearer;
        internal bool Wanted = true;
        internal float Shown;
    }

    private readonly ZoneWalls _walls;
    private readonly FireLights? _fires;
    private readonly List<Cast> _casts = new();
    private static readonly List<LightShadows> InWorld = new();
    /// <summary>The lights that may have a shadow now.</summary>
    internal static IEnumerable<OmniLight3D> Casting => InWorld.SelectMany(s => s._casts).Select(c => c.Light);
    private readonly Dictionary<OmniLight3D, bool> _held = new();
    private readonly bool[] _made;
    private readonly StandardMaterial3D _plain = new() { CullMode = BaseMaterial3D.CullModeEnum.Disabled };
    private Task<ArrayMesh?>? _making;
    private double _wait;

    internal int Shown => _casts.Count(c => c.Light.ShadowEnabled);
    internal int Pieces => GetChildCount();

    internal LightShadows(ZoneWalls walls, FireLights? fires)
    {
        Name = "Shadows";
        (_walls, _fires, _made) = (walls, fires, new bool[walls.Count]);
    }

    /// <summary>Room for the shadows on the graphics card: 32 MB, four large ones and the rest at half their detail.</summary>
    internal static void MakeRoom(Viewport view)
    {
        view.PositionalShadowAtlasSize = 4096;
        view.PositionalShadowAtlasQuad3 = Viewport.PositionalShadowAtlasQuadrantSubdiv.Subdiv16;
    }

    /// <summary>A light that moves with somebody. Undo with <see cref="PutAway"/> when it leaves the world.</summary>
    /// <param name="bodies">False when only walls are to throw shadows, for a light in whose middle somebody swims.</param>
    internal static void Carry(OmniLight3D light, Node3D bearer, bool bodies = true) => Bearers.Add(new Carried(light, bearer, bodies));
    internal static void PutAway(OmniLight3D light) => Bearers.RemoveAll(b => b.Light == light);

    /// <summary>The body that holds something: the player, or the creature below the renderer of them all.</summary>
    internal static Node3D BodyOf(Node3D part)
    {
        var body = part;
        while (body is not PlayerController && body.GetParent() is Node3D above and not ContentWorldRenderer) body = above;
        // Something that nobody holds would reach up to the whole world.
        return body is PlayerController || body.GetParent() is ContentWorldRenderer ? body : part;
    }

    public override void _EnterTree() => InWorld.Add(this);

    public override void _ExitTree()
    {
        InWorld.Remove(this);
        foreach (var cast in _casts) End(cast);
        _casts.Clear();
    }

    public override void _Process(double delta)
    {
        if (_making is { IsCompleted: true }) Place();
        if ((_wait -= delta) <= 0)
        {
            _wait = Often;
            Choose();
        }
        float step = (float)delta / Fade;
        for (int i = _casts.Count - 1; i >= 0; i--)
        {
            var cast = _casts[i];
            bool alive = IsInstanceValid(cast.Light) && cast.Light.IsInsideTree();
            if (alive && cast.Wanted && !cast.Light.ShadowEnabled)
            {
                // First what it falls on.
                if (!Ready(cast.Light)) continue;
                cast.Light.ShadowCasterMask = Bearers.Any(b => b.Light == cast.Light && !b.Bodies) ? WallLayer : 1u | WallLayer | WallCulling.HiddenLayer | (cast.Bearer == null ? BearerLayer : 0u);
                cast.Light.ShadowOpacity = 0f;
                cast.Light.ShadowEnabled = true;
            }
            float shown = Mathf.MoveToward(cast.Shown, cast.Wanted ? 1f : 0f, step);
            if (alive && shown != cast.Shown) cast.Light.ShadowOpacity = shown;
            cast.Shown = shown;
            if (alive && (cast.Wanted || shown > 0f)) continue;
            End(cast);
            _casts.RemoveAt(i);
        }
    }

    private static void End(Cast cast)
    {
        if (IsInstanceValid(cast.Light)) cast.Light.ShadowEnabled = false;
        if (cast.Bearer != null) Mark(cast.Bearer, false);
    }

    private static void Mark(Node3D bearer, bool bears)
    {
        if (!IsInstanceValid(bearer)) return;
        (uint from, uint to) = bears ? (1u, BearerLayer) : (BearerLayer, 1u);
        foreach (var part in NearMobTemplate.FindAll<GeometryInstance3D>(bearer)) if ((part.Layers & from) != 0) part.Layers = part.Layers & ~from | to;
    }

    private void Choose()
    {
        if (Most == 0 && _casts.Count == 0) return;
        var chosen = new List<(OmniLight3D Light, Node3D? Bearer, float Away)>();
        if (Most > 0 && IsVisibleInTree() && GetViewport()?.GetCamera3D() is { } camera && FireLights.StrengthAt(camera.GlobalPosition) > Dim)
        {
            var eye = camera.GlobalPosition;
            var world = GetWorld3D();
            void Add(OmniLight3D light, Node3D? bearer)
            {
                float away = light.GlobalPosition.DistanceTo(eye);
                if (away > Reach || !light.IsVisibleInTree()) return;
                // One that has a shadow keeps it until another is clearly nearer.
                if (_casts.Any(c => c.Wanted && c.Light == light)) away -= Stay;
                chosen.Add((light, bearer, away));
            }
            if (_fires != null) foreach (var light in _fires.Burning) Add(light, null);
            foreach (var b in Bearers) if (b.Light.IsInsideTree() && b.Light.GetWorld3D() == world) Add(b.Light, b.Bearer);
            chosen.Sort((a, b) => a.Away.CompareTo(b.Away));
            // Looked at only as far down the list as needed.
            var fit = new List<(OmniLight3D, Node3D?, float)>();
            foreach (var one in chosen)
            {
                if (fit.Count == Most) break;
                if (one.Bearer == null && Held(one.Light)) continue;
                fit.Add(one);
            }
            chosen = fit;
        }
        foreach (var cast in _casts) cast.Wanted = chosen.Any(c => c.Light == cast.Light);
        foreach (var (light, bearer, _) in chosen) if (!_casts.Any(c => c.Light == light)) _casts.Add(new Cast(light, bearer));
        // They change clothes, weapons and shapes.
        foreach (var cast in _casts) if (cast.Bearer != null) Mark(cast.Bearer, true);
        foreach (var cast in _casts) if (cast.Wanted && IsInstanceValid(cast.Light) && cast.Light.IsInsideTree()) Ready(cast.Light);
    }

    private bool Held(OmniLight3D light)
        => _held.TryGetValue(light, out bool held) ? held : _held[light] = _walls.Holds(ToLocal(light.GlobalPosition));

    /// <summary>Whether the walls around a light are there. Otherwise the next piece of them is begun.</summary>
    private bool Ready(OmniLight3D light)
    {
        var at = ToLocal(light.GlobalPosition);
        float reach = light.OmniRange;
        for (int i = 0; i < _made.Length; i++)
        {
            if (_made[i]) continue;
            var box = _walls.BoxOf(i);
            if (at.Clamp(box.Position, box.End).DistanceSquaredTo(at) > reach * reach) continue;
            if (_making != null) return false;
            _made[i] = true;
            int piece = i;
            _making = EngineWork.Run(() => _walls.Mesh(piece));
            return false;
        }
        return _making == null;
    }

    private void Place()
    {
        var mesh = _making!.IsCompletedSuccessfully ? _making.Result : null;
        if (_making.Exception is { } wrong) GD.PushWarning("EverQuest: a piece of the zone has no shadow: " + wrong.InnerException?.Message);
        _making = null;
        if (mesh == null) return;
        AddChild(new MeshInstance3D { Mesh = mesh, MaterialOverride = _plain, Layers = WallLayer, CastShadow = GeometryInstance3D.ShadowCastingSetting.ShadowsOnly });
    }
}
