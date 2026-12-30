using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

/// <summary>
/// Draws the hour, the weather and the mood of a zone: sky, sun and moon, fog, clouds, rain and snow. It only reads
/// <see cref="GameClock"/>, <see cref="Weather"/> and <see cref="ZoneMood"/>, and changes none of them.
/// </summary>
internal sealed partial class ZoneSky : Node3D
{
    private const float Often = .25f;
    /// <summary>Relighting the zone from a new sky costs the most, so it waits until the change could be seen.</summary>
    private const float SkyStep = .006f;

    // For measuring what heavy rain costs.
    private static readonly WeatherNow Measured = OS.GetEnvironment("CAMP_CHECK_SKY_RAIN") == "1" ? new(Falling.Rain, 3, 1f) : default;

    private static NoiseTexture2D? _noise;
    private static ImageTexture? _moon;
    private readonly string _zone;
    private readonly Godot.Environment _env;
    private readonly DirectionalLight3D _sun;
    private readonly bool _pinned;
    private ShaderMaterial? _gradient;
    private readonly ShaderMaterial? _dome;
    private readonly DirectionalLight3D? _fill;
    private MeshInstance3D? _drops, _sample, _sheet;
    private bool _alive;
    private float _flare;
    private bool _sheetOnly;
    private WetGround? _ground;
    private Daylight? _day;
    internal Daylight? DayForTest => _day;
    private Vector3[]? _faces;
    private Vector3[] _pools = [];
    private MapFileData? _seen;
    private Task<RoofMap?>? _roof;
    private RoofMap? _cover;
    private AudioStreamPlayer? _patter;
    private SkyLook _drawn;
    private bool _first = true;
    private double _wait;
    private (Color Color, float Density)? _murk;

    /// <summary>Another zone is on screen, and the colors that all shaders share are its own.</summary>
    internal bool Aside { get => _aside; set => (_aside, _first, _wait) = (value, true, 0); }
    private bool _aside;

    internal SkyLook Look { get; private set; }
    internal WeatherNow Falls { get; private set; }
    /// <summary>How much rain lies on the ground.</summary>
    internal float Wet { get; private set; }
    internal DirectionalLight3D Sun => _sun;
    /// <summary>In percent, from the settings.</summary>
    internal int Brightness { set => _env.TonemapExposure = EnvironmentBuilder.Exposure(value); }
    internal float ExposureForTest => _env.TonemapExposure;
    /// <summary>The roofs, once rain or snow has needed them.</summary>
    internal RoofMap? Cover => _cover;
    /// <summary>How often the zone was relit from a changed sky, for the checks.</summary>
    internal int Relit { get; private set; }

    /// <summary>A sky that <see cref="Follow"/> can go on with.</summary>
    internal bool IsOpen => _env.Sky != null;

    /// <summary>
    /// Goes on with the sky of the zone that is being left, in this zone's colors. The first picture of a new sky takes long,
    /// because all its reflections are worked out at once. Those of a sky that only changes follow over several frames.
    /// </summary>
    internal void Follow(ZoneSky before)
    {
        if (!IsOpen || before._env.Sky is not { } sky || before._gradient is not { } gradient) return;
        gradient.SetShaderParameter("noise_tex", Noise);
        gradient.SetShaderParameter("moon_tex", _moon ??= Picture("moon.png"));
        gradient.SetShaderParameter("stretch", Clouds == 4 ? new Vector2(.35f, 1.5f) : Vector2.One);
        gradient.SetShaderParameter("alive", 0f);
        (_gradient, _env.Sky, _alive, _first) = (gradient, sky, false, true);
    }

    /// <param name="pinned">Always early afternoon and dry, so that measurements compare.</param>
    internal ZoneSky(string zone, Godot.Environment env, DirectionalLight3D sun, bool pinned)
    {
        (Name, _zone, _env, _sun, _pinned, _areas) = ("ZoneSky", zone, env, sun, pinned, AreasOf(zone));
        _shares = new float[_areas.Length];
        _seaFog = JoinedZones.Find(zone)?.SeaFog;
        _shares[0] = 1f;
        if (Mood.Indoors)
        {
            env.BackgroundMode = Godot.Environment.BGMode.Color;
            env.AmbientLightSource = Godot.Environment.AmbientSource.Color;
            env.ReflectedLightSource = Godot.Environment.ReflectionSource.Disabled;
            sun.Visible = false;
            // Without some direction to the light, walls and floors would run together. No shadows, so it is nearly free.
            AddChild(_fill = new DirectionalLight3D { Name = "Fill", SkyMode = DirectionalLight3D.SkyModeEnum.LightOnly });
        }
        else
        {
            _gradient = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/zone_sky.gdshader") };
            env.BackgroundMode = Godot.Environment.BGMode.Sky;
            env.Sky = new Godot.Sky { SkyMaterial = _gradient, ProcessMode = Godot.Sky.ProcessModeEnum.Incremental };
            env.AmbientLightSource = Godot.Environment.AmbientSource.Sky;
            env.ReflectedLightSource = Godot.Environment.ReflectionSource.Sky;
            if (Clouds != 0) AddChild(_sheet = Dome(_dome = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/sky_dome.gdshader"), RenderPriority = (int)Material.RenderPriorityMin }));
        }
    }

    private static NoiseTexture2D Noise => _noise ??= new NoiseTexture2D
    {
        Width = 512, Height = 512, Seamless = true, GenerateMipmaps = true,
        Noise = new FastNoiseLite { Seed = 71, Frequency = .008f, NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth, FractalOctaves = 4 },
    };

    private MeshInstance3D Dome(ShaderMaterial look)
    {
        foreach (var one in new[] { look, _gradient! })
        {
            one.SetShaderParameter("noise_tex", Noise);
            one.SetShaderParameter("moon_tex", _moon ??= Picture("moon.png"));
            if (Clouds == 4) one.SetShaderParameter("stretch", new Vector2(.35f, 1.5f));
        }
        return Everywhere(new MeshInstance3D { Name = "Dome", Mesh = new QuadMesh { Size = Vector2.One, Material = look } });
    }

    /// <summary>Built into the game's code, because Textures is hidden from Godot's importer.</summary>
    private static ImageTexture? Picture(string name)
    {
        using var stream = typeof(ZoneSky).Assembly.GetManifestResourceStream(name);
        if (stream == null) return null;
        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        var image = new Image();
        if (image.LoadPngFromBuffer(bytes) != Error.Ok || image.IsEmpty()) return null;
        image.GenerateMipmaps();
        return ImageTexture.CreateFromImage(image);
    }

    /// <summary>Something laid over the whole picture, other than the sky itself.</summary>
    internal static bool IsSheet(Node node) => node.GetParent() is ZoneSky sky && (node == sky._crownSheet || node == sky._bankSheet || node == sky._raySheet);

    private static MeshInstance3D Everywhere(MeshInstance3D node)
    {
        node.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        node.CustomAabb = new Aabb(Vector3.One * -1e5f, Vector3.One * 2e5f);
        return node;
    }

    /// <summary>The zone's solid surfaces, which keep rain out of houses and caves, and the map of what can be seen of it.</summary>
    internal void Under(Vector3[] faces, MapFileData? seen, ZoneRenderer? zone)
    {
        (_faces, _seen, _roof, _cover, _pools) = (faces, seen, null, null, zone?.Pools ?? []);
        Crown(zone);
        Gather(zone);
        _day?.QueueFree();
        _day = zone == null || Mood.Indoors ? null : new Daylight(zone.Walls, () => _aside);
        if (_day != null) AddChild(_day);
        _ground?.QueueFree();
        _ground = zone == null || Mood.Indoors ? null : new WetGround(zone, Mood.RainColor);
        if (_ground != null) AddChild(_ground);
        Prepare();
        // One card that is never seen. It makes the graphics driver prepare the drops while the zone loads, not as it starts to rain.
        if (_ground == null || _pinned || _drops != null || _sample != null) return;
        AddChild(_sample = Everywhere(new MeshInstance3D { Name = "DropSample", Mesh = Cards(1) }));
        _sample.Mesh.SurfaceSetMaterial(0, new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/falling.gdshader") });
    }

    /// <summary>What the eye is in instead of air, or null once it is out again.</summary>
    internal void Dive(Color color, float density) { _murk = (color, density); Air(Look); Shine(); }
    internal void Surface() { _murk = null; Air(Look); Shine(); }

    /// <summary>How well the player sees in the dark.</summary>
    internal NightSight Eyes
    {
        get => _eyes;
        set { if (_eyes != value) (_eyes, _wait) = (value, 0); }
    }
    private NightSight _eyes;
    /// <summary>Other eyes than the character's, which the game sets anew in every frame.</summary>
    internal NightSight? EyesForTest { get => _borrowed; set => (_borrowed, _wait) = (value, 0); }
    private NightSight? _borrowed;
    /// <summary>What the zone is drawn for right now, for the checks.</summary>
    internal float ShownLightForTest => _env.AmbientLightEnergy;

    public override void _EnterTree() => (_first, _wait) = (true, 0);

    public override void _Process(double delta)
    {
        RenderingServer.GlobalShaderParameterSet("sky_time", Time.GetTicksMsec() / 1000f);
        if (!_aside) SwayingTrees.Blow(_zone, Mood.Indoors ? 0f : Wind.Of(Falls));
        Rage((float)delta);
        Dress();
        Shade();
        Inside();
        _wait -= delta;
        Locate();
        if (_wait > 0) return;
        _wait = Often;
        Falls = _pinned ? Measured : WhatFalls();
        _shown = Tamed(Falls);
        var look = Looks();
        // Fires go by the hour, not by who looks at them.
        if (!_aside) FireLights.Follow(look.Light);
        Show(_pinned ? look : look.For(_borrowed ?? Eyes));
        Wet = Mood.Indoors ? 0f : _pinned ? Measured.Strength : Sum(a => Weather.Wet(a.Code));
        if (Falls.Strength > 0f || Wet > 0f) FindCover();
        Drops();
        _ground?.Show(_cover, Noise, Look, Wet, Falls.Kind == Falling.Rain ? Falls.Strength * Falls.Force / 3f : 0f);
    }

    private static float Apart(Color a, Color b) => Mathf.Max(Mathf.Abs(a.R - b.R), Mathf.Max(Mathf.Abs(a.G - b.G), Mathf.Abs(a.B - b.B)));

    private void Show(SkyLook look)
    {
        bool same = !_first && look == Look;
        Look = look;
        if (same) return;
        Air(look);
        _env.AmbientLightColor = look.Ambient;
        _env.AmbientLightEnergy = look.AmbientEnergy;
        if (_fill != null)
        {
            _env.BackgroundColor = look.Horizon;
            Aim(_fill, look);
        }
        else
        {
            _env.AmbientLightSkyContribution = look.AmbientSky;
            // Without light there are no shadows to draw either.
            _sun.Visible = look.ShineEnergy > .004f;
            Aim(_sun, look);
            if (_first || Mathf.Max(Apart(look.Top, _drawn.Top), Mathf.Max(Apart(look.Horizon, _drawn.Horizon), Apart(look.GroundHorizon, _drawn.GroundHorizon))) > SkyStep)
            {
                _drawn = look;
                Relit++;
                _gradient!.SetShaderParameter("top", look.Top);
                _gradient.SetShaderParameter("horizon", look.Horizon);
                _gradient.SetShaderParameter("ground", look.Ground);
                _gradient.SetShaderParameter("ground_horizon", look.GroundHorizon);
            }
        }
        if (_dome != null)
        {
            // The sheet has values of its own. The sky takes those that all shaders share, which are the ones of the zone on screen.
            _sheet!.Visible = _aside || _sheetOnly;
            if (_alive == _aside) _gradient!.SetShaderParameter("alive", (_alive = !_aside) ? 1f : 0f);
            _dome.SetShaderParameter("sun_dir", look.ToSun);
            _dome.SetShaderParameter("sun_color", look.SunColor);
            _dome.SetShaderParameter("sun_amount", look.SunDisc);
            _dome.SetShaderParameter("moon_dir", look.ToMoon);
            _dome.SetShaderParameter("moon_amount", look.MoonDisc);
            _dome.SetShaderParameter("stars", look.Stars);
            _dome.SetShaderParameter("cloud_lit", look.CloudLit);
            _dome.SetShaderParameter("cloud_shade", look.CloudShade);
            _dome.SetShaderParameter("cover", look.Cover);
            if (!_aside) Share(look);
        }
        var light = look.Light.SrgbToLinear();
        if (!_aside) RenderingServer.GlobalShaderParameterSet("zone_light", new Vector3(light.R, light.G, light.B));
        _first = false;
        Shine();
    }

    private void Share(SkyLook look)
    {
        static Vector4 Plain(Color color, float more) { var c = color.SrgbToLinear(); return new(c.R, c.G, c.B, more); }
        static Vector4 Way(Vector3 to, float amount) => new(to.X, to.Y, to.Z, amount);
        RenderingServer.GlobalShaderParameterSet("sky_sun", Way(look.ToSun, look.SunDisc));
        RenderingServer.GlobalShaderParameterSet("sky_sun_color", Plain(look.SunColor, _flare));
        RenderingServer.GlobalShaderParameterSet("sky_moon", Way(look.ToMoon, look.MoonDisc));
        RenderingServer.GlobalShaderParameterSet("sky_cloud_lit", Plain(look.CloudLit, look.Cover));
        RenderingServer.GlobalShaderParameterSet("sky_cloud_shade", Plain(look.CloudShade, look.Stars));
    }

    /// <summary>Clouds, sun, moon and stars, for the checks.</summary>
    internal bool HeavensForTest { set { if (_dome != null) _gradient!.SetShaderParameter("alive", value ? 1f : 0f); } }

    /// <summary>The same as the sheet that a zone seen through a wormhole has.</summary>
    internal void SheetForTest(bool on) { HeavensForTest = !(_sheetOnly = on); if (_sheet != null) _sheet.Visible = on; }

    private static void Aim(DirectionalLight3D light, SkyLook look)
    {
        light.LightColor = look.ShineColor;
        light.LightEnergy = look.ShineEnergy;
        light.Basis = Basis.LookingAt(look.Shine, Mathf.Abs(look.Shine.Y) > .99f ? Vector3.Forward : Vector3.Up);
    }

    private void Air(SkyLook look)
    {
        _env.FogLightColor = _murk?.Color ?? look.Fog;
        _env.FogDensity = _murk?.Density ?? Thickness(look);
        _env.FogSkyAffect = _murk != null ? 1f : look.FogSky;
        Darken(look);
        Thicken(look);
        if (_aside) return;
        var haze = look.Fog.SrgbToLinear() * _env.FogLightEnergy;
        RenderingServer.GlobalShaderParameterSet("zone_fog", new Vector3(haze.R, haze.G, haze.B));
        RenderingServer.GlobalShaderParameterSet("zone_haze", Thickness(look));
    }

    private AudioStreamPlayer Sound(AudioStream stream, float volume, bool once)
    {
        var player = new AudioStreamPlayer { Stream = stream, VolumeDb = volume, Bus = UI.GameSettings.EnvironmentBus };
        AddChild(player);
        if (once) player.Finished += player.QueueFree;
        player.Play();
        return player;
    }

    private void FindCover()
    {
        if (_faces is { } faces && _seen is var seen) _roof ??= EngineWork.Run(() => RoofMap.Of(faces, seen, _pools));
        if (_cover == null && _roof is { IsCompletedSuccessfully: true, Result: { } known }) _cover = known;
    }

    private void Drops()
    {
        bool falls = Falls.Strength > 0f && _murk == null;
        if (_drops != null) _drops.Visible = falls && _cover != null;
        Patter(falls && Falls.Kind == Falling.Rain ? Falls.Strength : 0f);
        if (!falls || _cover == null) return;
        if (_drops != null && _dropsFor != WorldEffects.Now.StormDetail) { _drops.QueueFree(); _drops = null; }
        if (_drops == null)
        {
            _dropsFor = WorldEffects.Now.StormDetail;
            _cards = WorldEffects.Now.StormDetail switch { StormDetail.High => 10000, StormDetail.Medium => 7500, _ => UsualCards };
            AddChild(_drops = Everywhere(new MeshInstance3D { Name = "Drops", Mesh = Cards(_cards) }));
            var drops = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/falling.gdshader"), RenderPriority = 3 };
            if (Mood.RainColor is { } own) drops.SetShaderParameter("rain_color", new Vector3(own.R, own.G, own.B) * 3.4f);
            _drops.Mesh.SurfaceSetMaterial(0, drops);
            _sample?.QueueFree();
            _sample = null;
        }
        var look = (ShaderMaterial)_drops.Mesh.SurfaceGetMaterial(0);
        bool snow = Falls.Kind == Falling.Snow, dust = Falls.Kind == Falling.Dust;
        float rage = _shown.Rage;
        look.SetShaderParameter("roof_tex", _cover.Texture);
        look.SetShaderParameter("roof_from", _cover.From);
        look.SetShaderParameter("roof_size", _cover.Size);
        look.SetShaderParameter("water_tex", _cover.Waters);
        look.SetShaderParameter("here", _aside ? 0f : 1f);
        look.SetShaderParameter("snow", snow ? 1f : 0f);
        look.SetShaderParameter("dust", dust ? 1f : 0f);
        look.SetShaderParameter("rage", rage);
        look.SetShaderParameter("air", new Vector3(Look.Fog.R, Look.Fog.G, Look.Fog.B));
        look.SetShaderParameter("box", _box = snow || dust ? new Vector3(22f, 14f, 22f) : new Vector3(30f, 18f, 30f));
        var (x, z) = Wind.Way(_zone);
        var usual = snow ? new Vector3(.5f, -1.5f, .3f) * (.8f + .2f * Falls.Force) : new Vector3(.9f * Falls.Force, -19f, .5f * Falls.Force);
        var stormy = snow ? new Vector3(x * 13f, -2.6f, z * 13f) : dust ? new Vector3(x * 17f, -.7f, z * 17f) : new Vector3(x * 7f, -21f, z * 7f);
        look.SetShaderParameter("fall", _fall = dust ? stormy : usual.Lerp(stormy, rage));
        // The more cards there are, the smaller the share that ordinary rain takes.
        look.SetShaderParameter("amount", Mathf.Lerp(dust ? 0f : Falls.Strength * Falls.Force / 3f * UsualCards / _cards, 1f, rage));
    }

    // Quieter inside.
    private void Patter(float strength)
    {
        if (strength <= 0f)
        {
            _patter?.QueueFree();
            _patter = null;
            return;
        }
        if (_patter == null)
        {
            if (DisplayServer.GetName() == "headless" || ClassicSounds.Shared?.Get("rainloop") is not { } sound) return;
            _patter = Sound(sound, -60f, false);
            _patter.Finished += () => _patter?.Play();
        }
        _patter.VolumeDb = Mathf.LinearToDb(Mathf.Max(.001f, strength * (.12f + .1f * Falls.Force) * (1f - .75f * _shelter)));
    }

    /// <summary>The number of each drop is where it starts in the box. The second coordinate says from which strength on it is shown.</summary>
    private static ArrayMesh Cards(int count)
    {
        var dice = new Random(3);
        var points = new Vector3[count * 4];
        var (corners, shares) = (new Vector2[count * 4], new Vector2[count * 4]);
        var order = new int[count * 6];
        for (int i = 0; i < count; i++)
        {
            var seed = new Vector3(dice.NextSingle(), dice.NextSingle(), dice.NextSingle());
            for (int k = 0; k < 4; k++)
            {
                points[i * 4 + k] = seed;
                corners[i * 4 + k] = new Vector2(k & 1, k >> 1);
                shares[i * 4 + k] = new Vector2((i + .5f) / count, 0f);
            }
            int[] card = [0, 1, 2, 2, 1, 3];
            for (int k = 0; k < 6; k++) order[i * 6 + k] = i * 4 + card[k];
        }
        using var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = points;
        arrays[(int)Mesh.ArrayType.TexUV] = corners;
        arrays[(int)Mesh.ArrayType.TexUV2] = shares;
        arrays[(int)Mesh.ArrayType.Index] = order;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }
}

/// <summary>
/// The highest solid surface over every spot of a zone, seen from above. Many open zones have an invisible ceiling that only
/// stops climbers and flyers. It is far above anything visible, which is how it is told from a roof.
/// </summary>
internal sealed class RoofMap
{
    private const int Finest = 1024;
    private const float Unseen = 3f;
    private readonly float[] _heights;
    private readonly int _wide, _deep;
    internal Vector2 From { get; }
    internal Vector2 Size { get; }
    internal ImageTexture Texture { get; }
    /// <summary>The highest surface of water alone.</summary>
    internal ImageTexture Waters { get; }

    private RoofMap(Vector3[] faces, MapFileData? seen, Vector3[] pools)
    {
        Vector3 low = faces[0], high = faces[0];
        foreach (var p in faces) (low, high) = (low.Min(p), high.Max(p));
        (From, Size) = (new Vector2(low.X, low.Z), new Vector2(Mathf.Max(1f, high.X - low.X), Mathf.Max(1f, high.Z - low.Z)));
        float cell = Mathf.Max(.5f, Mathf.Max(Size.X, Size.Y) / Finest);
        (_wide, _deep) = (Mathf.Max(1, Mathf.CeilToInt(Size.X / cell)), Mathf.Max(1, Mathf.CeilToInt(Size.Y / cell)));
        _heights = new float[_wide * _deep];
        Array.Fill(_heights, -1e9f);
        var highest = seen is { Heights.Length: > 0 } ? Highest(seen) : null;
        Raise(_heights, faces, highest);
        Texture = Picture(_heights);
        var waters = new float[_heights.Length];
        Array.Fill(waters, -1e9f);
        Raise(waters, pools, null);
        Waters = Picture(waters);
    }

    /// <summary>The same with the surfaces of water, for the ground, which gets no puddles below them.</summary>
    internal ImageTexture With(Vector3[] pools)
    {
        var heights = (float[])_heights.Clone();
        Raise(heights, pools, null);
        return Picture(heights);
    }

    private void Raise(float[] heights, Vector3[] faces, float[]? highest)
    {
        float sx = _wide / Size.X, sz = _deep / Size.Y;
        for (int i = 0; i + 2 < faces.Length; i += 3)
        {
            Vector3 a = faces[i], b = faces[i + 1], c = faces[i + 2];
            float ax = (a.X - From.X) * sx, az = (a.Z - From.Y) * sz, bx = (b.X - From.X) * sx, bz = (b.Z - From.Y) * sz, cx = (c.X - From.X) * sx, cz = (c.Z - From.Y) * sz;
            float area = (bx - ax) * (cz - az) - (cx - ax) * (bz - az);
            if (Mathf.Abs(area) < 1e-6f) continue; // a wall
            int x0 = Math.Max(0, (int)Math.Min(ax, Math.Min(bx, cx))), z0 = Math.Max(0, (int)Math.Min(az, Math.Min(bz, cz)));
            int x1 = Math.Min(_wide - 1, (int)Math.Max(ax, Math.Max(bx, cx))), z1 = Math.Min(_deep - 1, (int)Math.Max(az, Math.Max(bz, cz)));
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + .5f, pz = z + .5f;
                    float u = ((bx - px) * (cz - pz) - (cx - px) * (bz - pz)) / area, v = ((cx - px) * (az - pz) - (ax - px) * (cz - pz)) / area, w = 1f - u - v;
                    if (u < 0f || v < 0f || w < 0f) continue;
                    ref float top = ref heights[z * _wide + x];
                    float y = u * a.Y + v * b.Y + w * c.Y;
                    if (y > top && (highest == null || y < highest[z * _wide + x] + Unseen)) top = y;
                }
        }
    }

    private ImageTexture Picture(float[] heights)
    {
        var bytes = System.Runtime.InteropServices.MemoryMarshal.AsBytes(heights.AsSpan()).ToArray();
        return ImageTexture.CreateFromImage(Image.CreateFromData(_wide, _deep, false, Image.Format.Rf, bytes));
    }

    /// <summary>The highest visible point in and around each spot.</summary>
    private float[] Highest(MapFileData seen)
    {
        var result = new float[_wide * _deep];
        Array.Fill(result, -1e9f);
        float px = seen.Width / (seen.MaxX - seen.MinX), pz = seen.Height / (seen.MaxZ - seen.MinZ);
        for (int z = 0; z < _deep; z++)
            for (int x = 0; x < _wide; x++)
            {
                // One more point on each side, because the two maps have different grids.
                int x0 = (int)MathF.Floor((From.X + x * Size.X / _wide - seen.MinX) * px) - 1, x1 = (int)MathF.Floor((From.X + (x + 1) * Size.X / _wide - seen.MinX) * px) + 1;
                int z0 = (int)MathF.Floor((From.Y + z * Size.Y / _deep - seen.MinZ) * pz) - 1, z1 = (int)MathF.Floor((From.Y + (z + 1) * Size.Y / _deep - seen.MinZ) * pz) + 1;
                float most = -1e9f;
                for (int v = Math.Max(0, z0); v <= Math.Min(seen.Height - 1, z1); v++)
                    for (int u = Math.Max(0, x0); u <= Math.Min(seen.Width - 1, x1); u++)
                        if (seen.Heights[v * seen.Width + u] is var y && y > most) most = y; // never true for the holes, which are NaN
                result[z * _wide + x] = most;
            }
        return result;
    }

    internal static RoofMap? Of(Vector3[] faces, MapFileData? seen = null, Vector3[]? pools = null) => faces.Length < 3 ? null : new RoofMap(faces, seen, pools ?? []);

    internal float At(float x, float z)
    {
        int cx = (int)MathF.Floor((x - From.X) / Size.X * _wide), cz = (int)MathF.Floor((z - From.Y) / Size.Y * _deep);
        return cx < 0 || cz < 0 || cx >= _wide || cz >= _deep ? -1e9f : _heights[cz * _wide + cx];
    }
}
