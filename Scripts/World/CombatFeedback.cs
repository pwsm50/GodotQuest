using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.UI;
using Godot;
using System.Text;

namespace CampCheck.World;

// Adapted from the project's Minecraft SpellEffectData and SpellFxClient.
// Only resolve the spells that the player's abilities and the mobs' spell lists can actually use.
internal sealed class SpellEffects
{
    // The extracted sheets are stored bottom row first, so they are flipped on load. The effect data
    // gives each sheet's frame count, except that most users of this one only declare a single frame.
    internal static int SheetFrames(string texture, int declared) => texture == "electrica" ? 4 : declared;

    /// <summary>Columns and rows of a flipbook with square cells. Anything that does not divide evenly is one picture.</summary>
    internal static (int Columns, int Rows) Grid(int width, int height, int frames)
    {
        if (frames <= 1 || width <= 0 || height <= 0) return (1,1);
        int columns = (int)MathF.Round(MathF.Sqrt(frames*(float)width/height));
        return columns > 0 && frames % columns == 0 && Math.Abs(width/columns - height*columns/frames) <= 1
            ? (columns,frames/columns) : (1,1);
    }

    internal record Emitter(string Image, Color Start, Color End, float Size, float Life, int Anchor, int Frames);
    private readonly Dictionary<string,List<Emitter>[]> _byName = new(StringComparer.OrdinalIgnoreCase);
    public int Count => _byName.Count;

    public SpellEffects(string assets)
    {
        string dir = Path.Combine(assets,"spells");
        try
        {
            var names = AbilityDatabase.All.Select(a => a.Name).Concat(MobClassDatabase.Spells.Select(s => s.Name)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var effects = File.ReadAllBytes(Path.Combine(dir,"spellsnew.eff"));
            var data = File.ReadAllBytes(Path.Combine(dir,"spellsnew.edd"));
            // A few entries disagree with the rest about how a sheet is divided. Trust the majority.
            string Texture(int offset) => Path.GetFileNameWithoutExtension(Encoding.Latin1.GetString(data,offset+64,32).Split('\0')[0]).ToLowerInvariant();
            var sheets = Enumerable.Range(1,Math.Max(0,(data.Length-8)/416-1)).Select(i => 8+416*i)
                .GroupBy(Texture).ToDictionary(g => g.Key, g => SheetFrames(g.Key,
                    g.GroupBy(o => BitConverter.ToInt32(data,o+304)).OrderByDescending(v => v.Count()).First().Key));
            foreach (var row in File.ReadLines(Path.Combine(dir,"spells_us.txt"), Encoding.Latin1))
            {
                int first = row.IndexOf('^'), end = row.IndexOf('^', first+1);
                if (first < 0 || end < 0) continue;
                string name = row[(first+1)..end];
                if (!names.Contains(name)) continue;
                var fields = row.Split('^',79);
                if (fields.Length < 78 || !int.TryParse(fields[77],out int id) || id <= 0 || id >= effects.Length/268) continue;
                List<Emitter>[] stages = [new(),new(),new()];
                foreach (int stage in new[] {0,2})
                for (int k=0;k<4;k++)
                {
                    int slot = id*268+68+stage*68+k*16;
                    int index = BitConverter.ToInt32(effects,slot);
                    if (index <= 0 || index >= (data.Length-8)/416) continue;
                    int offset = 8+416*index;
                    int Int(int p) => BitConverter.ToInt32(data,offset+p);
                    float Real(int p) => float.IsFinite(BitConverter.ToSingle(data,offset+p)) ? BitConverter.ToSingle(data,offset+p) : 0;
                    float Channel(int p) => Math.Clamp(Int(p)/255f,0,1);
                    Color Read(int p) => new(Channel(p),Channel(p+4),Channel(p+8));
                    string file = Texture(offset);
                    string png = Path.Combine(dir,"textures",file+".png");
                    if (!File.Exists(png)) continue;
                    stages[stage].Add(new(png,Read(212),Read(224),Math.Clamp(Real(204)*.3f,.07f,.56f),
                        Math.Clamp(Real(124),.36f,1.35f),BitConverter.ToInt32(effects,slot+12),Math.Clamp(sheets[file],1,64)));
                }
                _byName[name] = stages;
                names.Remove(name);
            }
        }
        catch (Exception ex) { GD.PushWarning("Using fallback spell effects: " + ex.Message); }
    }
    public IEnumerable<Emitter> Get(AbilityDef a, bool cast)
    {
        if (_byName.TryGetValue(a.Name,out var stages) && stages[cast ? 0 : 2].Count > 0)
            return stages[cast ? 0 : 2];
        return [new("",Plain(a),Colors.White,.13f,.72f,2,1)];
    }

    private static Color Plain(AbilityDef a) => a.HealMax > 0 || a.HpPerTick > 0 ? new("61ffac") :
        a.IsSong ? new("c997ff") : a.Resist switch
        {
            ResistType.Fire => new("ff7639"), ResistType.Cold => new("64dcff"),
            ResistType.Poison or ResistType.Disease => new("adf361"), _ => new("ffe2a1")
        };

    /// <summary>One bright color for the spell: that of its own particles where they have one.</summary>
    internal Color Tint(AbilityDef a)
    {
        var own = Get(a, false).SelectMany(e => new[] { e.Start, e.End }).Where(c => c.V > .25f).OrderByDescending(c => c.S * c.V).FirstOrDefault();
        var color = own.S * own.V > .2f ? own : Plain(a);
        return Color.FromHsv(color.H, Math.Min(color.S, .8f), 1f);
    }
}

public partial class CombatFeedback : Node3D
{
    private readonly WorldSession _world;
    private readonly GameplaySession _game;
    private readonly CanvasLayer _layer = new() { Layer = 8 };
    private readonly Dictionary<string,Texture2D> _textures = new();
    private readonly Task<SpellEffects> _catalog;
    private readonly List<(Node2D Text, CombatMob? Target, SpawnedNpc? Pet, NumberMotion Motion)> _numbers = new();
    private int _bursts;
    /// <summary>On whom a spell lands, empty for the player, and which.</summary>
    internal Action<string, string>? LandedForTest;
    internal RangePulses Pulses { get; }
    private int _lane;
    private static Task<SpellEffects>? _shared;
    private static string? _root;
    public int Matches => _catalog.IsCompletedSuccessfully ? _catalog.Result.Count : 0;
    internal bool Loaded => _catalog.IsCompletedSuccessfully;
    /// <summary>Names of the multi-frame textures an ability's hit effect uses, with the frame count.</summary>
    internal string[] ImagesFor(AbilityDef ability) => _catalog.Result.Get(ability,false).Where(e => e.Frames > 1)
        .Select(e => Path.GetFileNameWithoutExtension(e.Image)+":"+e.Frames).Distinct().ToArray();
    public int ParticlesStarted { get; private set; }
    public int TextCount => _numbers.Count;
    /// <summary>Numbers that can be seen now, and the layer they are on.</summary>
    internal (int Count, int Layer) SeenForTest => (_layer.Visible ? _numbers.Count(n => n.Text.Visible) : 0,_layer.Layer);
    public CombatFeedback(WorldSession world, GameplaySession game)
    {
        _world = world;
        _game = game;
        string assets = world.AssetsRoot;
        if (_shared == null || _root != assets)
        {
            _root = assets;
            _shared = EngineWork.Run(() => new SpellEffects(assets));
        }
        _catalog = _shared;
        AddChild(_layer);
        AddChild(Pulses = new RangePulses(world));
        game.Combat.CombatText += Float;
        // Over the pet, not over its owner.
        game.Combat.PetText += (pet, kind, amount) => { if (game.BodyOf(pet) is { } body) Float(null, kind, amount, body); };
        // A spell on a friend shows on them, by AllyReached.
        game.Combat.VisualEffect += (spell, mob, cast) => { if (cast || mob != null || !game.Combat.HelpsAnother(spell)) Play(spell, mob, cast); };
        game.Combat.AreaStruck += (ability, meters, again) => ShowReach("", ability, Foot(null), meters, again);
        game.Character.PeriodicHealth += amount => Float(null,amount > 0 ? "HoT" : "DoT", amount);
    }

    // ------------------------------------------------------------------------------------------------ while casting

    /// <summary>A spell that somebody is casting, with what plays on them until it ends.</summary>
    private sealed class Cast(AbilityDef spell)
    {
        internal readonly AbilityDef Spell = spell;
        internal readonly List<(CpuParticles3D Stream, int Anchor)> Streams = new();
        internal float Age;
        internal bool Started, Seen;
    }

    private const int MostStreams = 48;
    private const float CastSightMeters = 100f, CastOverdueSeconds = 1.5f;
    private readonly Dictionary<string, Cast> _casts = new();
    private readonly List<(CpuParticles3D Stream, float Left)> _fading = new();
    private readonly List<string> _ended = new();
    private int _streams;
    /// <summary>Who shows casting effects right now, by id. The player's own is empty.</summary>
    internal IReadOnlyCollection<string> CastersShown => _casts.Where(c => c.Value.Started).Select(c => c.Key).ToArray();
    internal int StreamsOf(string id) => _casts.TryGetValue(id, out var cast) ? cast.Streams.Count(s => s.Stream.Emitting) : 0;

    /// <summary>Casting effects follow what each caster is doing now, so they end with the spell however it ends.</summary>
    private void ShowCasts(float dt)
    {
        for (int i = _fading.Count - 1; i >= 0; i--)
        {
            var (stream, left) = _fading[i];
            if ((left -= dt) > 0f) { _fading[i] = (stream, left); continue; }
            stream.QueueFree();
            _fading.RemoveAt(i);
        }
        foreach (var cast in _casts.Values) cast.Seen = false;
        if (_catalog.IsCompletedSuccessfully && GetViewport().GetCamera3D() is { } camera)
            foreach (var caster in _game.Casters())
            {
                if (caster.Id != "" && camera.GlobalPosition.DistanceTo(caster.Foot) > CastSightMeters) continue;
                if (_casts.TryGetValue(caster.Id, out var cast) && cast.Spell.Id != caster.Spell.Id) { EndCast(cast); cast = null; }
                if (cast == null) _casts[caster.Id] = cast = new Cast(caster.Spell);
                cast.Seen = true;
                cast.Age += dt;
                // The end of a creature's spell can get lost, when whoever fought it is gone.
                if (caster.IsCreature && cast.Age > cast.Spell.CastTimeSeconds + CastOverdueSeconds) { EndCast(cast); continue; }
                if (!cast.Started) StartCast(caster, cast);
                if (cast.Streams.Count == 0) continue;
                float height = caster.Id == "" ? Height(null) : _game.Actors.GetActorHeight(caster.Id);
                foreach (var (stream, anchor) in cast.Streams) stream.GlobalPosition = Center(caster.Foot, height, caster.Yaw, anchor, caster.Id == "");
            }
        _ended.Clear();
        foreach (var (id, cast) in _casts) if (!cast.Seen) _ended.Add(id);
        foreach (string id in _ended) { EndCast(_casts[id]); _casts.Remove(id); }
    }

    private void StartCast(Caster caster, Cast cast)
    {
        var emitters = _catalog.Result.Get(cast.Spell, true).ToList();
        // In a crowd some wait until others are done, but never the player.
        if (caster.Id != "" && _streams + emitters.Count > MostStreams) return;
        cast.Started = true;
        if (DisplayServer.GetName() == "headless") return;
        foreach (var emitter in emitters)
        {
            if (Particles(emitter, cast: true, steady: true) is not { } stream) continue;
            AddChild(stream);
            cast.Streams.Add((stream, emitter.Anchor));
            _streams++;
            ParticlesStarted++;
            stream.Emitting = true;
        }
    }

    /// <summary>Nothing new comes, and what is in the air fades.</summary>
    private void EndCast(Cast cast)
    {
        foreach (var (stream, _) in cast.Streams)
        {
            stream.Emitting = false;
            _fading.Add((stream, (float)stream.Lifetime));
            _streams--;
        }
        cast.Streams.Clear();
    }

    private float Height(CombatMob? mob) => mob == null ? _world.Player!.VisualHeightMeters : _game.Actors.GetActorHeight(mob.DefId);
    private Vector3 Foot(CombatMob? mob) => mob == null ? _world.Player!.VisualPosition : new(mob.X,mob.Y + _game.Actors.HoverOf(mob.DefId),mob.Z);
    public void Float(CombatMob? mob, string kind, int amount) => Float(mob,kind,amount,null);

    /// <summary>What a number says and its color. Without labels the color alone tells the kind. Words without a number always show.</summary>
    internal static (string Text, Color Color) Look(string kind, int amount, bool onCreature, bool labels)
    {
        if (amount == 0) return (kind.ToUpperInvariant(),new Color("f1eff8"));
        var color = new Color(kind switch
        {
            "DoT" => "d98cff", "Pet" => "6fa8ff", "Heal" => "5fee6c", "HoT" => "4fe9e0",
            _ => onCreature ? "ffdf8a" : "ff5f4d"
        });
        return (amount.ToString("+0;-0;0") + (labels && kind is ("DoT" or "HoT" or "Pet") ? "  " + kind.ToUpperInvariant() : ""),color);
    }

    private void Float(CombatMob? mob, string kind, int amount, SpawnedNpc? pet)
    {
        if (_numbers.Count >= 32 || mob!=null && !_game.Combat.ShowsText(mob)) return;
        var (says,color) = Look(kind,amount,mob != null,_game.Settings.CombatTextLabels);
        var label = UiKit.Label(says, 38, color);
        label.AddThemeConstantOverride("outline_size", 7);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        label.Size = new Vector2(300,64);
        label.Position = -label.Size/2;
        // Controls stop at whole pixels, which makes slow movement jerk. A Node2D carries the label smoothly.
        var text = new Node2D { Visible = false };
        text.AddChild(label);
        _layer.AddChild(text);
        int side = (_lane++ % 3) switch { 0 => 0, 1 => 1, _ => -1 };
        _numbers.Add((text,mob,pet,new NumberMotion(side,label.GetMinimumSize().X,amount == 0 ? .5f : 1,(float)GD.RandRange(-12.0,12.0))));
        NumberMotion.MakeRoom(_numbers.Where(n => n.Target == mob && n.Pet == pet).Select(n => n.Motion).ToList());
    }

    private Vector3 Above(CombatMob? mob, SpawnedNpc? pet) => Vector3.Up*.43f + (pet != null
        ? new Vector3(pet.WorldX,pet.WorldY+_game.Actors.GetActorHeight(pet.Id),pet.WorldZ) : Foot(mob) + Vector3.Up*Height(mob));

    /// <summary>The latest number: what it says, and where it is in the world.</summary>
    internal (string Text, Vector3 At)? LatestForTest => _numbers.Count == 0 ? null : (_numbers[^1].Text.GetChild<Label>(0).Text,Above(_numbers[^1].Target,_numbers[^1].Pet));

    public override void _Process(double delta)
    {
        ShowCasts((float)delta);
        var camera = GetViewport().GetCamera3D();
        if (camera == null) return;
        // Every window is on a higher layer and covers them. The Escape menu clears the screen of names and the HUD too.
        _layer.Visible = !_game.Escape.Visible;
        for (int i = _numbers.Count-1; i >= 0; i--)
        {
            var entry = _numbers[i];
            var motion = entry.Motion;
            motion.Step((float)delta);
            if (motion.Done) { entry.Text.QueueFree(); _numbers.RemoveAt(i); continue; }
            var p = Above(entry.Target,entry.Pet);
            // Nothing is above one's own head in first person, so those numbers rise from the lower part of the screen.
            bool own = entry.Target == null && entry.Pet == null && _world.CameraRig.FirstPerson;
            entry.Text.Visible = own || !camera.IsPositionBehind(p);
            if (!entry.Text.Visible) continue;
            var at = own ? GetViewport().GetVisibleRect().Size * new Vector2(.5f,.68f) : camera.UnprojectPosition(p);
            entry.Text.Position = at + new Vector2(0,-6) + motion.Offset;
            entry.Text.Scale = motion.Scale;
            entry.Text.Rotation = motion.Lean;
            entry.Text.Modulate = new Color(1,1,1,motion.Alpha);
        }
    }

    public void Play(AbilityDef ability, CombatMob? target, bool cast)
    {
        // What takes time to cast plays for as long as it does, see ShowCasts.
        if (cast && ability.CastTimeSeconds > 0f && ability.Kind != AbilityKind.Ability)
        {
            if (_casts.TryGetValue(target?.DefId ?? "", out var current) && current.Spell.Id == ability.Id)
            {
                if (current.Streams.Count == 0) current.Started = false;
                current.Age = 0f;
            }
            return;
        }
        if (!cast) LandedForTest?.Invoke(target?.DefId ?? "", ability.Id);
        if (DisplayServer.GetName() == "headless" || !_catalog.IsCompletedSuccessfully) return;
        foreach (var emitter in _catalog.Result.Get(ability,cast))
        {
            if (_bursts >= 36) return;
            if (Particles(emitter, cast, steady: false) is not { } burst) continue;
            AddChild(burst);
            burst.GlobalPosition = Center(Foot(target), Height(target), target?.Yaw ?? _world.Player!.FacingYaw, emitter.Anchor, target == null);
            _bursts++;
            ParticlesStarted++;
            burst.Finished += () => { _bursts--; burst.QueueFree(); };
            burst.Emitting = true;
        }
    }

    /// <summary>Shows how far something around its caster reaches.</summary>
    /// <param name="caster">The id of their body. The player's own is empty.</param>
    /// <param name="again">A song that goes on.</param>
    internal void ShowReach(string caster, AbilityDef ability, Vector3 foot, float meters, bool again)
        => Pulses.Show(caster, ability.Id, _catalog.IsCompletedSuccessfully ? _catalog.Result.Tint(ability) : Colors.White, foot, meters, again);

    private Vector3 Center(Vector3 foot, float height, float yaw, int anchor, bool own)
    {
        var center = foot + Vector3.Up * height * (anchor switch { 7 => .07f, 6 => .93f, _ => .52f });
        // In first person one's own effects would burst inside the eyes.
        if (own && _world.CameraRig.FirstPerson) center += _world.Player!.VisualForward * 1.2f + Vector3.Down * height * .2f;
        if (anchor is 4 or 5) center += new Vector3(Mathf.Cos(yaw),0,-Mathf.Sin(yaw)) * (anchor == 4 ? .31f : -.31f);
        return center;
    }

    private Texture2D? TextureOf(SpellEffects.Emitter emitter)
    {
        if (_textures.TryGetValue(emitter.Image,out var texture)) return texture;
        if (emitter.Image.Length == 0)
            texture = CourtTheme.Vector(64,64,"<circle cx='32' cy='32' r='32' fill='url(#glow)'/><circle cx='32' cy='32' r='10' fill='white'/>");
        else
        {
            var image = Image.LoadFromFile(emitter.Image);
            if (image == null || image.IsEmpty()) return null;
            image.FlipY();
            texture = EngineWork.Texture(image);
        }
        return _textures[emitter.Image] = texture;
    }

    /// <param name="steady">They keep coming evenly until told to stop, instead of in one burst. A burst is dense for a moment. These need more, and to start outside the body, to be seen at any time.</param>
    private CpuParticles3D? Particles(SpellEffects.Emitter emitter, bool cast, bool steady)
    {
        if (TextureOf(emitter) is not { } texture) return null;
        var (columns,rows) = SpellEffects.Grid(texture.GetWidth(),texture.GetHeight(),emitter.Frames);
        var mat = new StandardMaterial3D
        {
            AlbedoTexture = texture, VertexColorUseAsAlbedo = true,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
            TextureRepeat = false,
            ParticlesAnimHFrames = columns,
            ParticlesAnimVFrames = rows
        };
        var start = emitter.Start.V < .1f ? emitter.End : emitter.Start;
        if (start.V < .1f) start = Colors.White;
        return new CpuParticles3D
        {
            Mesh = new QuadMesh { Size = Vector2.One * emitter.Size, Material = mat },
            Amount = steady ? 20 : cast ? 7 : 10, Lifetime = emitter.Life, OneShot = !steady, Explosiveness = steady ? 0f : cast ? .36f : .84f,
            EmissionShape = CpuParticles3D.EmissionShapeEnum.Sphere, EmissionSphereRadius = steady ? .42f : cast ? .22f : .36f,
            Direction = Vector3.Up, Spread = cast ? 38f : 110f, Gravity = Vector3.Up*.27f,
            InitialVelocityMin = .34f, InitialVelocityMax = cast ? 1.25f : 1.9f,
            AnimSpeedMin = 1, AnimSpeedMax = 1,
            ColorRamp = new Gradient { Offsets = [0,.16f,.65f,1], Colors = [new Color(start,0),start,emitter.End,new Color(emitter.End,0)] },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Emitting = false
        };
    }
}
