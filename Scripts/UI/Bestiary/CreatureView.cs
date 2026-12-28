using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// A creature on a stage of its own, with what it wears and holds. Models are read on another thread, and only the creature
/// that was asked for last is shown.
/// </summary>
internal sealed partial class CreatureView : SubViewportContainer
{
    private const int MostModels = 10;
    private const float Lens = 30f, Turning = .35f;
    private static readonly (AvatarAnimState State, string Name)[] Moves =
        [(AvatarAnimState.Idle, "Stand"), (AvatarAnimState.Walk, "Walk"), (AvatarAnimState.Run, "Run"), (AvatarAnimState.Attack, "Attack"), (AvatarAnimState.Cast, "Cast"), (AvatarAnimState.Death, "Die")];

    private readonly Func<(MobMeta Mob, string Assets)> _source;
    private readonly SubViewport _stage = new() { OwnWorld3D = true, TransparentBg = true, RenderTargetUpdateMode = SubViewport.UpdateMode.WhenVisible, GuiDisableInput = true };
    private readonly Node3D _pivot = new();
    private readonly Camera3D _camera = new() { Fov = Lens, Current = true };
    private readonly List<(AnimationPlayer Player, Dictionary<AvatarAnimState, string> Clips)> _players = [];
    private sealed record Library(ActorModels Models, NearMobTemplate Fallback, HashSet<string> Seen);
    private Library? _library;
    private Task<(Library Library, NearMobTemplate Template)>? _reading;
    private NpcDef? _wanted, _read;
    private bool _dragging, _turns = true;
    private float _away = 5, _closer = 1, _middle;

    /// <summary>The model is there, or is not. The window then knows what it can do.</summary>
    internal event Action? Ready_;
    internal IReadOnlyList<(AvatarAnimState State, string Name)> Can { get; private set; } = [];
    internal AvatarAnimState Doing { get; private set; }
    internal NpcDef? Shown { get; private set; }
    internal string Failure { get; private set; } = "";
    internal bool IsBusy => _reading != null || _wanted != null;
    internal int PartsForTest => _pivot.GetChildCount() == 0 ? 0 : NearMobTemplate.FindAll<MeshInstance3D>(_pivot).Count;

    internal CreatureView(Func<(MobMeta, string)> source)
    {
        _source = source;
        Stretch = true;
        MouseFilter = MouseFilterEnum.Stop;
        AddChild(_stage);
        _stage.AddChild(new WorldEnvironment
        {
            Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color(0, 0, 0, 0),
                AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = new Color(.83f, .89f, 1), AmbientLightEnergy = 1.05f,
                TonemapMode = Godot.Environment.ToneMapper.Filmic, TonemapExposure = 1.08f, ReflectedLightSource = Godot.Environment.ReflectionSource.Disabled,
            },
        });
        _stage.AddChild(new DirectionalLight3D { LightColor = new Color(1, .94f, .84f), LightEnergy = 1.32f, RotationDegrees = new Vector3(-32, -30, 0) });
        _stage.AddChild(new DirectionalLight3D { LightColor = new Color(.55f, .68f, .95f), LightEnergy = .65f, RotationDegrees = new Vector3(-12, 145, 0) });
        _stage.AddChild(_pivot);
        _stage.AddChild(_camera);
    }

    internal void Show(NpcDef def)
    {
        _wanted = def;
        Pump();
    }

    private void Pump()
    {
        if (_reading != null || _wanted is not { } def) return;
        (_read, _wanted) = (def, null);
        var (mob, assets) = _source();
        // Whoever leafs through hundreds of creatures should not keep them all.
        if (_library is { Seen.Count: >= MostModels } full)
        {
            Free(full);
            _library = null;
        }
        var library = _library;
        _reading = EngineWork.Run(() =>
        {
            if (library == null)
            {
                var plain = NearMobTemplate.Load(mob, assets, _ => { });
                library = new(new ActorModels(def.HomeZone ?? "", plain, assets), plain, []);
            }
            library.Seen.Add($"{def.ModelCode} {def.NpcTypeId}");
            var template = library.Models.Get(def);
            template.FitStandingPose(null!, _ => { });
            // Read now, so that the copy for the hands is quick.
            foreach (string held in Hands(def) ?? []) if (held != "") library.Models.Held(held)?.Free();
            return (library, template);
        });
    }

    /// <summary>What it always holds. Weapons that it only sometimes carries are in its loot.</summary>
    private static string[]? Hands(NpcDef def) => LootTables.InHands(def.HomeZone ?? "", new SpawnedNpc { Def = def, LootSeed = SpawnedNpc.NoLoot });

    public override void _Process(double delta)
    {
        if (_reading is { IsCompleted: true } done)
        {
            _reading = null;
            Clear();
            if (done.IsCompletedSuccessfully)
            {
                _library = done.Result.Library;
                Failure = "";
                if (_wanted == null) Build(_read!, done.Result.Template);
            }
            else
            {
                Failure = "This creature's model could not be read.";
                GD.PushWarning("EverQuest: the bestiary could not read a model: " + done.Exception?.GetBaseException().Message);
            }
            if (_wanted == null) Ready_?.Invoke();
        }
        Pump();
        if (!IsVisibleInTree()) return;
        if (_turns && !_dragging) _pivot.RotateY(Turning * (float)delta);
        // What happens once comes to rest and begins again after a moment.
        foreach (var (player, clips) in _players)
            if (!player.IsPlaying() && clips.TryGetValue(Doing, out string? clip) && (_rest += (float)delta) > 1.2f) { _rest = 0; player.Stop(); player.Play(clip); }
    }

    private float _rest;

    private void Clear()
    {
        foreach (var old in _pivot.GetChildren()) { _pivot.RemoveChild(old); old.QueueFree(); }
        _players.Clear();
        Can = [];
        Shown = null;
    }

    private void Build(NpcDef def, NearMobTemplate template)
    {
        string model = Path.GetFileNameWithoutExtension(template.SourcePath).ToLowerInvariant();
        float scale = EqModelSizes.Scale(model, def.HeightFeet);
        // Models look along X. The camera stands at Z.
        var body = new Node3D { Scale = Vector3.One * scale, Rotation = new Vector3(0, -MathF.PI / 2, 0) };
        var copy = template.Copy();
        body.AddChild(copy);
        _pivot.AddChild(body);
        foreach (var player in NearMobTemplate.FindAll<AnimationPlayer>(copy))
        {
            player.Deterministic = true;
            var clips = new Dictionary<AvatarAnimState, string>();
            foreach (var (state, _) in Moves)
                if (NearMobTemplate.PickClip(player, state, out _) is { } clip && (state == AvatarAnimState.Idle || !clips.ContainsValue(clip))) clips[state] = clip;
            if (!clips.ContainsKey(AvatarAnimState.Idle) && NearMobTemplate.PickAnimationForPlayer(player, template.AnimationName, out _) is { } any) clips[AvatarAnimState.Idle] = any;
            _players.Add((player, clips));
        }
        string[]? hands = Hands(def);
        for (int hand = 0; hand < hands?.Length; hand++)
        {
            if (hands[hand] == "") continue;
            string bone = hand == 0 ? EqWeaponModels.MainHandBone : EqWeaponModels.IsShield(hands[hand]) ? EqWeaponModels.ShieldBone : EqWeaponModels.OffHandBone;
            if (!ContentWorldRenderer.HasBone(copy, bone)) bone = hand == 0 ? bone : EqWeaponModels.OffHandBone;
            if (!ContentWorldRenderer.HasBone(copy, bone) || _library!.Models.Held(hands[hand]) is not { } item) continue;
            if (EqWeaponModels.AttachToBone(body, item, bone) == null) item.Free();
        }
        Can = Moves.Where(m => _players.Any(p => p.Clips.ContainsKey(m.State))).ToList();
        Do(AvatarAnimState.Idle);
        var box = template.IdleBounds ?? template.RestBounds;
        float high = MathF.Max(.05f, box.Size.Y * scale), wide = MathF.Max(box.Size.X, box.Size.Z) * scale;
        _middle = (box.Position.Y + box.Size.Y / 2) * scale;
        // Turning brings its longest side into view, so there must be room for that.
        float aspect = Size.Y > 0 ? Size.X / Size.Y : 1, half = MathF.Tan(Mathf.DegToRad(Lens / 2));
        _away = MathF.Max(high / 2, wide / 2 / aspect) / half * 1.12f + wide / 2;
        _pivot.Position = Vector3.Down * _middle;
        _pivot.Rotation = new Vector3(0, .45f, 0);
        (_closer, _turns) = (1, true);
        Aim();
        Shown = def;
    }

    private void Aim()
    {
        float away = _away / _closer;
        _camera.Position = new Vector3(0, _away * .06f / _closer, away);
        _camera.LookAtFromPosition(_camera.Position, Vector3.Zero);
        _camera.Near = MathF.Max(.01f, away * .01f);
        _camera.Far = _away * 6 + 10;
    }

    internal void Do(AvatarAnimState state)
    {
        Doing = state;
        _rest = 0;
        foreach (var (player, clips) in _players)
        {
            if (!clips.TryGetValue(state, out string? clip) && !clips.TryGetValue(AvatarAnimState.Idle, out clip)) continue;
            NearMobTemplate.ConfigureClip(player, clip, loop: !NearMobTemplate.IsOneShotState(state) && state != AvatarAnimState.Death);
            player.Stop();
            player.Play(clip);
        }
    }

    public override void _GuiInput(InputEvent input)
    {
        switch (input)
        {
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown } wheel:
                _closer = Math.Clamp(_closer * (wheel.ButtonIndex == MouseButton.WheelUp ? 1.15f : 1 / 1.15f), .6f, 5);
                Aim();
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left } button:
                _dragging = button.Pressed;
                // Somebody who has turned it wants to look at that side.
                if (button.Pressed) _turns = false;
                break;
            case InputEventMouseMotion motion when _dragging:
                _pivot.RotateY(motion.Relative.X * .012f);
                break;
            default: return;
        }
        AcceptEvent();
    }

    private static void Free(Library library)
    {
        library.Models.Free();
        if (IsInstanceValid(library.Fallback.Template)) library.Fallback.Template.Free();
    }

    public override void _ExitTree()
    {
        Clear();
        var (reading, library) = (_reading, _library);
        (_reading, _library, _wanted) = (null, null, null);
        if (reading == null) { if (library != null) Free(library); return; }
        // Nothing may be deleted that the other thread still reads.
        reading.ContinueWith(done => Callable.From(() =>
        {
            if (done.IsCompletedSuccessfully) Free(done.Result.Library);
            else if (library != null) Free(library);
        }).CallDeferred());
    }
}
