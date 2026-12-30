using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck.World;

/// <summary>
/// The great storms: blizzards, thunderstorms and dust storms. <see cref="Weather"/> says when one rages and
/// <see cref="Lightning"/> where a bolt strikes. This draws both. docs/reference/storms.md
/// </summary>
internal sealed partial class ZoneSky
{
    private const int UsualCards = 5200;
    /// <summary>Both begin anew after a way in which every pattern fits a whole number of times.</summary>
    private const float GustRound = 16000f;
    private const double BoltSeconds = 1.3;
    private const float BoltReach = 1000f, Speed = 340f;

    private WeatherNow _shown;
    private int _cards = UsualCards;
    private StormDetail _dropsFor;
    private Vector3 _box = new(30f, 18f, 30f), _fall = new(0f, -19f, 0f), _drift;
    private float _blown, _shelter;
    private MeshInstance3D? _gusts;
    private ShaderMaterial? _gust;
    private DirectionalLight3D? _glare;
    private readonly List<(MeshInstance3D Bolt, ShaderMaterial Look, float Meters)> _bolts = new();
    private int _struck, _warming;
    private MeshInstance3D? _boltSample;
    private bool _lit;

    /// <summary>How much of the storm the player's roof keeps off, from 0 to 1.</summary>
    internal float ShelterForTest => _shelter;
    internal int BoltsForTest => _bolts.Count;
    internal float FlashForTest => _lit ? _flare : 0f;
    internal bool GustsForTest => _gusts is { Visible: true };

    /// <summary>What the player wants to see of it. The wind, the waves and the sounds stay as they are.</summary>
    private static WeatherNow Tamed(WeatherNow falls)
    {
        float much = 1f - WorldEffects.Now.StormsLess / 100f;
        return falls with { Rage = falls.Rage * much, Strength = falls.Kind == Falling.Dust ? falls.Strength * much : falls.Strength };
    }

    /// <summary>The air is clearer for whoever stands under a roof, or a house would be full of the storm.</summary>
    private float Thickness(SkyLook look) => Mathf.Lerp(look.FogDensity, look.ClearDensity, _shelter);

    private void Rage(float delta)
    {
        if (Mood.Indoors) return;
        // Long frames would make the drops jump.
        float step = Mathf.Min(delta, .1f);
        _drift += _fall * step;
        for (int i = 0; i < 3; i++) _drift[i] %= _box[i] * 20f;
        if (_drops is { Visible: true }) ((ShaderMaterial)_drops.Mesh.SurfaceGetMaterial(0)).SetShaderParameter("drift", _drift);
        var eye = GetViewport()?.GetCamera3D();
        float rage = _shown.Rage;
        if (!_aside) RenderingServer.GlobalShaderParameterSet("storm_rage", _murk == null ? rage * (1f - _shelter) : 0f);
        Shelter(eye, step);
        Gusts(rage, step);
        Strike(eye);
    }

    /// <summary>How much of the weather gets to a place of the zone on screen, from 0 to 1. weather_in.gdshaderinc says the same.</summary>
    internal static float Reach(Vector3 at) => Mathf.SmoothStep(.15f, .65f, Daylight.At(at));

    private void Shelter(Camera3D? eye, float step)
    {
        float goal = _aside || Falls.Strength <= 0f || eye == null ? 0f : 1f - Reach(eye.GlobalPosition);
        if (Mathf.IsEqualApprox(goal, _shelter)) return;
        // Places blend into each other by themselves. This is for doors and teleports.
        _shelter = Mathf.MoveToward(_shelter, goal, step / .5f);
        if (_murk == null) Air(Look);
    }

    // Drawn a few times without being seen, so that the graphics driver prepares both while the zone loads and not as a storm begins.
    private void Prepare()
    {
        if (_areas.All(a => a.Mood.Storm == StormKind.None) || _pinned || _warming > 0) return;
        _warming = 4;
        if (!Has(StormKind.Thunder) || _boltSample != null) return;
        var look = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/lightning.gdshader") };
        look.SetShaderParameter("strength", 0f);
        AddChild(_boltSample = Everywhere(new MeshInstance3D { Name = "BoltSample", Mesh = Bolt(1), MaterialOverride = look }));
    }

    private static NoiseTexture3D? _roomNoise;
    private static NoiseTexture3D RoomNoise => _roomNoise ??= new NoiseTexture3D
    {
        Width = 64, Height = 64, Depth = 64, Seamless = true,
        Noise = new FastNoiseLite { Seed = 23, Frequency = .065f, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth, FractalOctaves = 3 },
    };

    private void Gusts(float rage, float step)
    {
        var detail = WorldEffects.Now.StormDetail;
        bool blows = rage > .01f && detail != StormDetail.Low, shown = _murk == null && (blows || _shelter > .01f && Falls.Strength > 0f) || _warming > 0;
        if (_gusts != null) _gusts.Visible = shown;
        if (_warming > 0 && --_warming == 0) { _boltSample?.QueueFree(); _boltSample = null; }
        if (!shown) return;
        if (_gusts == null)
        {
            _gust = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/storm_air.gdshader"), RenderPriority = (int)Material.RenderPriorityMin };
            _gust.SetShaderParameter("room_noise", RoomNoise);
            var (x, z) = Wind.Way(_zone);
            _gust.SetShaderParameter("way", new Vector2(x, z));
            AddChild(_gusts = Everywhere(new MeshInstance3D { Name = "Gusts", Mesh = new QuadMesh { Size = Vector2.One, Material = _gust } }));
        }
        var (speed, thickness, trails) = _shown.Kind switch { Falling.Snow => (17f, .015f, 11f), Falling.Dust => (19f, .032f, 7f), _ => (12f, .007f, 0f) };
        _blown = (_blown + speed * step) % GustRound;
        var air = _env.FogLightColor.SrgbToLinear() * _env.FogLightEnergy;
        _gust!.SetShaderParameter("air_color", new Vector3(air.R, air.G, air.B));
        _gust.SetShaderParameter("drift", _blown);
        _gust.SetShaderParameter("rage", rage);
        _gust.SetShaderParameter("here", _aside ? 0f : 1f);
        // Whoever stands in a tunnel still sees the storm at its end.
        _gust.SetShaderParameter("outside", Look.FogDensity - Thickness(Look));
        _gust.SetShaderParameter("thickness", detail == StormDetail.Low ? 0f : thickness);
        _gust.SetShaderParameter("shade", _shown.Kind == Falling.Dust ? .56f : .86f);
        _gust.SetShaderParameter("ground_drift", detail == StormDetail.Low ? 0f : trails);
        _gust.SetShaderParameter("steps", detail == StormDetail.High ? 12 : 7);
    }

    // One soft flash for each bolt, up fast and down slowly. Never two in quick turn, see Lightning.
    private static float Glow(double age) => age > BoltSeconds ? 0f : Mathf.SmoothStep(0f, .07f, (float)age) * Mathf.Exp(-(float)age * 3.4f) * Mathf.SmoothStep((float)BoltSeconds, .8f, (float)age);

    private void Strike(Camera3D? eye)
    {
        var strike = _pinned || eye == null ? null : Lightning.Last(WeatherArea, BoltSeconds);
        if (strike is not { } now)
        {
            if (_lit) Calm();
            return;
        }
        if (now.Seed != _struck)
        {
            Clear();
            _struck = now.Seed;
            float near = now.Far ? 900f : Bolts(now, eye!);
            // A bolt that began before this player came is only seen, not heard.
            if (now.Age < .5 && !_aside) Thunder(near / Speed, Mathf.Lerp(0f, -13f, Mathf.Clamp(near / 900f, 0f, 1f)));
        }
        float glow = Glow(now.Age), less = WorldEffects.Now.FlashesLess / 100f;
        // Without flashes a bolt comes slowly and faintly.
        float bolt = Mathf.Lerp(glow, .22f * Mathf.SmoothStep(0f, .4f, (float)now.Age) * Mathf.SmoothStep((float)BoltSeconds, .5f, (float)now.Age), less);
        foreach (var (_, look, _) in _bolts)
        {
            look.SetShaderParameter("age", now.Age);
            look.SetShaderParameter("strength", bolt * (1f - .6f * (Crowns()?.Share ?? 0f)));
        }
        float close = _bolts.Count > 0 ? _bolts.Min(b => b.Meters) : 900f;
        Flash(glow * (1f - less) * (now.Far ? .5f : Mathf.Lerp(1f, .45f, Mathf.Clamp(close / 900f, 0f, 1f))), eye!);
    }

    private void Flash(float bright, Camera3D eye)
    {
        _lit = true;
        _flare = bright * .55f;
        _dome?.SetShaderParameter("flash", _flare);
        if (_murk != null || _aside) return;
        if (_dome != null) Share(Look);
        // Little of it comes into a house.
        float open = bright * (1f - .95f * _shelter);
        _env.AmbientLightEnergy = Look.AmbientEnergy + open * .35f;
        _env.FogLightColor = Look.Fog.Lerp(new Color(.70f, .76f, .92f), open * .32f);
        if (_bolts.Count == 0) return;
        if (_glare == null) AddChild(_glare = new DirectionalLight3D { Name = "Glare", SkyMode = DirectionalLight3D.SkyModeEnum.LightOnly, LightColor = new Color(.78f, .85f, 1f), LightVolumetricFogEnergy = 0f });
        var from = _bolts.MinBy(b => b.Meters).Bolt.GlobalPosition + Vector3.Up * 180f - eye.GlobalPosition;
        _glare.Basis = Basis.LookingAt(-from.Normalized(), Mathf.Abs(from.Normalized().Y) > .99f ? Vector3.Forward : Vector3.Up);
        _glare.LightEnergy = open * 1.5f;
        _glare.Visible = open > .01f;
    }

    private void Calm()
    {
        (_lit, _flare) = (false, 0f);
        Clear();
        if (_glare != null) _glare.Visible = false;
        _dome?.SetShaderParameter("flash", 0f);
        if (_dome != null && !_aside) Share(Look);
        _env.AmbientLightEnergy = Look.AmbientEnergy;
        Air(Look);
    }

    private void Clear()
    {
        foreach (var (bolt, _, _) in _bolts) bolt.QueueFree();
        _bolts.Clear();
    }

    /// <summary>Puts up every copy of it that is near enough to be seen, and says how far the nearest one is.</summary>
    private float Bolts(Lightning.Strike strike, Camera3D eye)
    {
        float reach = Mathf.Min(BoltReach, eye.Far * .85f), nearest = 900f;
        var here = eye.GlobalPosition;
        float First(float at, float from) => at + Mathf.Ceil((from - reach - at) / Lightning.Square) * Lightning.Square;
        for (float x = First(strike.X, here.X); x < here.X + reach; x += Lightning.Square)
            for (float z = First(strike.Z, here.Z); z < here.Z + reach; z += Lightning.Square)
            {
                float meters = new Vector2(x - here.X, z - here.Z).Length();
                if (meters > reach) continue;
                float ground = _cover?.At(x, z) ?? -1e9f;
                if (ground < -1e5f) ground = here.Y - 15f;
                var look = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/lightning.gdshader") };
                look.SetShaderParameter("strength", 0f);
                look.SetShaderParameter("reveal", WorldEffects.Now.FlashesLess >= 100 ? 1e4f : 14f);
                var bolt = Everywhere(new MeshInstance3D { Name = "Bolt", Mesh = Bolt(strike.Seed), MaterialOverride = look });
                AddChild(bolt);
                bolt.GlobalPosition = new Vector3(x, ground, z);
                bolt.Visible = _murk == null;
                _bolts.Add((bolt, look, meters));
                nearest = Mathf.Min(nearest, meters);
            }
        return nearest;
    }

    /// <summary>A jagged way from the clouds to the ground, with branches that die out in the air. The same seed gives the same bolt.</summary>
    internal static ArrayMesh Bolt(int seed)
    {
        var dice = new Random(seed);
        var (points, ways, sides, looks) = (new List<Vector3>(), new List<Vector3>(), new List<Vector2>(), new List<Vector2>());
        var order = new List<int>();
        const float Top = 430f;
        float Swing() => dice.NextSingle() * 2f - 1f;
        Vector3[] Jag(Vector3 from, Vector3 to, int turns, float wild)
        {
            var way = new List<Vector3> { from, to };
            float off = from.DistanceTo(to) * wild;
            for (int i = 0; i < turns; i++, off *= .52f)
                for (int k = way.Count - 1; k > 0; k--) way.Insert(k, (way[k] + way[k - 1]) * .5f + new Vector3(Swing(), Swing() * .35f, Swing()) * off);
            return way.ToArray();
        }
        void Ribbon(Vector3[] way, float wide, float bright, bool ends)
        {
            int first = points.Count;
            for (int i = 0; i < way.Length; i++)
            {
                var along = (way[Math.Min(i + 1, way.Length - 1)] - way[Math.Max(i - 1, 0)]).Normalized();
                float left = ends ? 1f - i / (way.Length - 1f) : 1f;
                for (int side = -1; side <= 1; side += 2)
                {
                    points.Add(way[i]);
                    ways.Add(along);
                    sides.Add(new Vector2(side, Mathf.Clamp(1f - way[i].Y / Top, 0f, 1f)));
                    looks.Add(new Vector2(wide * (.45f + .55f * left), bright * left));
                }
                if (i > 0) order.AddRange([first + i * 2 - 2, first + i * 2 - 1, first + i * 2, first + i * 2, first + i * 2 - 1, first + i * 2 + 1]);
            }
        }
        void Fork(Vector3[] from, int count, float length, float wide, float bright, int depth)
        {
            for (int i = 0; i < count; i++)
            {
                int at = (int)(from.Length * (.12f + .68f * dice.NextSingle()));
                var start = from[at];
                float turn = dice.NextSingle() * Mathf.Tau, far = length * (.5f + dice.NextSingle());
                var end = start + new Vector3(Mathf.Cos(turn) * .8f, -.35f - .6f * dice.NextSingle(), Mathf.Sin(turn) * .8f) * far;
                end.Y = Mathf.Max(end.Y, 12f);
                var way = Jag(start, end, 5, .13f);
                Ribbon(way, wide, bright, true);
                if (depth > 0) Fork(way, 2, length * .45f, wide * .7f, bright * .7f, depth - 1);
            }
        }
        var trunk = Jag(new Vector3(Swing() * 130f, Top, Swing() * 130f), Vector3.Zero, 7, .11f);
        Ribbon(trunk, 1f, 1f, false);
        Fork(trunk, 6 + dice.Next(4), 120f, .55f, .55f, 1);
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = points.ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = ways.ToArray();
        arrays[(int)Mesh.ArrayType.TexUV] = sides.ToArray();
        arrays[(int)Mesh.ArrayType.TexUV2] = looks.ToArray();
        arrays[(int)Mesh.ArrayType.Index] = order.ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }

    private async void Thunder(double later, float volume)
    {
        await ToSignal(GetTree().CreateTimer(later), SceneTreeTimer.SignalName.Timeout);
        if (IsInstanceValid(this) && IsInsideTree() && ClassicSounds.Shared?.Get(ClassicSounds.Shared.Has("thunder2") && Random.Shared.Next(2) == 0 ? "thunder2" : "thunder1") is { } sound) Sound(sound, volume - 2f, true);
    }
}
