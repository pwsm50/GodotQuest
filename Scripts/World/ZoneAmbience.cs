using CampCheck.Game.Content;
using CampCheck.UI;
using Godot;

namespace CampCheck.World;

/// <summary>
/// What a zone sounds like: its own birds, insects, brooks, crowds and caves by EverQuest's lists, wind outdoors, and
/// fires that crackle close by. It follows the hour and the weather. Everything is read from the player's own files.
/// docs/reference/ambience.md.
/// </summary>
internal sealed partial class ZoneAmbience : Node3D
{
    private const float Often = .2f, Fade = 1.2f, FireReach = 14f, Overall = .55f;
    private const int MostLoops = 10, MostFires = 3;

    private sealed class Voice
    {
        internal required Emitter Emitter { get; init; }
        internal required Vector3 At { get; init; }
        internal required float Reach { get; init; }
        internal required float FullReach { get; init; }
        internal double Next = -1;
        internal string Playing = "";
        internal Node? Player;
        internal float Gain, Goal;
        /// <summary>It plays until it fades out, not once.</summary>
        internal bool Loops;
    }

    private readonly WorldSession _world;
    private readonly Task<(List<Emitter> All, string From)> _reading;
    private readonly List<Voice> _voices = new();
    private readonly List<(AudioStreamPlayer3D Player, Vector3 At)> _fires = new();
    private readonly Dictionary<string, AudioStreamWav?> _loops = new();
    private Vector3[]? _flames;
    private AudioStreamPlayer? _wind;
    private Node3D? _draft;
    private double _wait, _time;
    private float _hush = 1f;

    private static AudioStreamWav? Installed(string name) => ClassicSounds.Shared?.Get(name);
    /// <summary>Where sounds come from. The checks have their own, for computers without EverQuest.</summary>
    internal Func<string, AudioStreamWav?> Sounds { get; set; } = Installed;

    internal int Count => _voices.Count;
    /// <summary>The file the sounds were read from, for the checks.</summary>
    internal string From { get; private set; } = "";
    internal bool Loaded { get; private set; }
    /// <summary>What can be heard now, with how loud it is.</summary>
    internal IEnumerable<(string Sound, float Gain, float Meters)> Heard
        => _voices.Where(v => v.Player != null).Select(v => (v.Playing, v.Gain, Ear is { } ear ? ear.DistanceTo(v.At) : 0f));
    internal int FiresHeard => _fires.Count;
    internal float Wind { get; private set; }
    internal IEnumerable<(Emitter Emitter, Vector3 At)> Places => _voices.Select(v => (v.Emitter, v.At));

    internal ZoneAmbience(WorldSession world)
    {
        Name = "ZoneAmbience";
        _world = world;
        string assets = world.AssetsRoot, zone = world.ZoneCode;
        _reading = Task.Run(() => ZoneEmitters.Read(EqObjectModels.SoundFolders(assets), zone));
    }

    private Vector3? Ear => GetViewport()?.GetCamera3D()?.GlobalPosition;

    private void Settle()
    {
        Loaded = true;
        if (!_reading.IsCompletedSuccessfully) { GD.PushWarning("The sounds of this zone cannot be read. " + _reading.Exception?.GetBaseException().Message); return; }
        (var all, From) = _reading.Result;
        if (all.Count > 0 && _world.Places is { } map) Place(all, map.ToWorld);
    }

    internal void Place(IEnumerable<Emitter> all, Func<float, float, float, Vector3> toWorld)
    {
        // How many meters one of EverQuest's units is.
        float unit = toWorld(1f, 0f, 0f).DistanceTo(toWorld(0f, 0f, 0f));
        foreach (var e in all) _voices.Add(new Voice { Emitter = e, At = toWorld(e.At.X, e.At.Y, e.At.Z), Reach = e.Reach * unit, FullReach = e.FullReach * unit });
    }

    public override void _Process(double delta)
    {
        _time += delta;
        foreach (var voice in _voices) if (voice.Player != null) Blend(voice, (float)delta);
        if ((_wait -= delta) > 0) return;
        _wait = Often;
        if (!Loaded) { if (!_reading.IsCompleted) return; Settle(); }
        if (Ear is not { } ear) return;
        bool under = _world.LooksUnderWater(ear);
        // Under water little of the world comes through.
        _hush = under ? .12f : 1f;
        bool day = GameClock.Hour is >= 6 and < 20;
        var near = _voices.Where(v => v.Emitter.Now(day).Sound != "" && ear.DistanceSquaredTo(v.At) < v.Reach * v.Reach).ToHashSet();
        // A zone can have dozens of loops in one spot. The farthest are the faintest.
        foreach (var extra in near.Where(v => v.Emitter.Now(day).Pause <= 0f).OrderBy(v => ear.DistanceTo(v.At) / v.Reach).Skip(MostLoops).ToList()) near.Remove(extra);
        foreach (var voice in _voices)
        {
            var (sound, volume, pause) = voice.Emitter.Now(day);
            bool here = near.Contains(voice);
            float loud = here ? volume * Closeness(voice, ear.DistanceTo(voice.At)) * _hush * Calm(sound) : 0f;
            // One that repeats without end by day may sound only now and then at night.
            if (pause > 0f && voice.Loops) voice.Goal = 0f;
            if (pause > 0f) { PlaySometimes(voice, sound, loud, pause, here); continue; }
            if (here && voice.Player == null) Start(voice, sound);
            // The hour may have another sound. The old one fades out first.
            voice.Goal = voice.Playing == sound ? loud : 0f;
        }
        Blow(ear, under);
        Crackle(ear, under);
    }

    private static float Closeness(Voice voice, float meters)
        => voice.Emitter.Placed ? Mathf.Clamp((voice.Reach - meters) / Math.Max(.1f, voice.Reach - voice.FullReach), 0f, 1f) is var c ? c * c : 0f : 1f;

    /// <summary>Birds and insects keep quiet in the rain.</summary>
    private float Calm(string sound)
        => (_world.Sky.Falls is { Kind: Falling.Rain, Strength: var rain } || (rain = _world.Sky.Falls.Rage) > 0f) && (sound.Contains("bird") || sound.Contains("crick") || sound.Contains("cicad") || sound.Contains("insect")) ? 1f - .8f * rain : 1f;

    private void PlaySometimes(Voice voice, string sound, float loud, float pause, bool here)
    {
        if (!here) { voice.Next = -1; return; }
        double Later() => _time + pause + Random.Shared.NextDouble() * voice.Emitter.RandomPause;
        // Not all at once when the player comes near.
        if (voice.Next < 0) { voice.Next = _time + Random.Shared.NextDouble() * (pause + voice.Emitter.RandomPause); return; }
        if (_time < voice.Next || voice.Player != null) return;
        voice.Next = Later();
        if (loud > .01f && Sounds(sound) is { } stream) Play(voice, sound, stream, loud, once: true);
    }

    private void Start(Voice voice, string sound)
    {
        if (Loop(sound) is { } stream) Play(voice, sound, stream, 0f, once: false);
    }

    private void Play(Voice voice, string sound, AudioStream stream, float gain, bool once)
    {
        Node node;
        if (voice.Emitter.Placed)
        {
            // Its loudness comes from EverQuest's distances, not from Godot's curve.
            var player = new AudioStreamPlayer3D { Stream = stream, Bus = GameSettings.EnvironmentBus, AttenuationModel = AudioStreamPlayer3D.AttenuationModelEnum.Disabled, AttenuationFilterCutoffHz = 20500f };
            AddChild(node = player);
            player.GlobalPosition = voice.At;
            if (once) player.Finished += Ended;
            player.VolumeDb = Decibels(gain);
            player.Play(once ? 0f : Random.Shared.NextSingle() * (float)stream.GetLength());
        }
        else
        {
            var player = new AudioStreamPlayer { Stream = stream, Bus = GameSettings.EnvironmentBus, VolumeDb = Decibels(gain) };
            AddChild(node = player);
            if (once) player.Finished += Ended;
            player.Play(once ? 0f : Random.Shared.NextSingle() * (float)stream.GetLength());
        }
        (voice.Player, voice.Playing, voice.Gain, voice.Goal, voice.Loops) = (node, sound, gain, gain, !once);
        void Ended() { node.QueueFree(); if (voice.Player == node) voice.Player = null; }
    }

    private void Blend(Voice voice, float delta)
    {
        if (!voice.Loops) return;
        voice.Gain = Mathf.MoveToward(voice.Gain, voice.Goal, delta / Fade);
        if (voice.Gain <= 0f && voice.Goal <= 0f) { voice.Player!.QueueFree(); voice.Player = null; return; }
        if (voice.Player is AudioStreamPlayer3D placed) placed.VolumeDb = Decibels(voice.Gain);
        else if (voice.Player is AudioStreamPlayer even) even.VolumeDb = Decibels(voice.Gain);
    }

    private static float Decibels(float gain) => Mathf.LinearToDb(Math.Max(.0001f, gain * Overall));

    /// <summary>A copy that repeats without end. The original also serves sounds that play once.</summary>
    private AudioStreamWav? Loop(string name)
    {
        if (_loops.TryGetValue(name, out var known)) return known;
        if (Sounds == Installed && ClassicSounds.Shared == null) return null;
        var loop = Sounds(name)?.Duplicate() as AudioStreamWav;
        if (loop != null) (loop.LoopMode, loop.LoopEnd) = (AudioStreamWav.LoopModeEnum.Forward, (int)(loop.GetLength() * loop.MixRate));
        return _loops[name] = loop;
    }

    /// <summary>A quiet wind outdoors, which rises with the weather and at night.</summary>
    private void Blow(Vector3 ear, bool under)
    {
        if (_world.Sky.Mood.Indoors) return;
        var falls = _world.Sky.Falls;
        float slow = .5f + .5f * Mathf.Sin((float)_time * .11f) * Mathf.Sin((float)_time * .047f + 1f);
        Wind = under ? 0f : .05f + .06f * slow + (falls.Strength * falls.Force / 3f * .3f + falls.Rage * (falls.Kind == Falling.Rain ? .15f : .5f)) * (.3f + .7f * ZoneSky.Reach(ear));
        // The wind that leads up to the Plane of Sky.
        _draft ??= _world.Zone.GetNodeOrNull<Node3D>(SkyDraft.Name);
        if (!under && _draft is { } draft) Wind += .15f * Mathf.SmoothStep(70f, 12f, new Vector2(ear.X - draft.GlobalPosition.X, ear.Z - draft.GlobalPosition.Z).Length());
        if (_wind == null)
        {
            if (Loop("wind_lp1") is not { } stream) return;
            AddChild(_wind = new AudioStreamPlayer { Stream = stream, Bus = GameSettings.EnvironmentBus, VolumeDb = -80f });
            _wind.Play();
        }
        _wind.VolumeDb = Mathf.LinearToDb(Math.Max(.0001f, Mathf.Lerp(Mathf.DbToLinear(_wind.VolumeDb), Wind, .15f)));
    }

    /// <summary>The nearest few fires crackle, where the zone has not placed a sound of its own.</summary>
    private void Crackle(Vector3 ear, bool under)
    {
        _flames ??= FireLights.Gather(_world.Fire.Flames).Select(f => f.At)
            .Where(at => !_voices.Any(v => (v.Emitter.Day.Contains("fire") || v.Emitter.Day.Contains("torch")) && v.At.DistanceTo(at) < 6f)).ToArray();
        if (_flames.Length == 0) return;
        var near = _flames.Where(at => at.DistanceSquaredTo(ear) < FireReach * FireReach).OrderBy(at => at.DistanceSquaredTo(ear)).Take(MostFires).ToList();
        foreach (var gone in _fires.Where(f => under || !near.Contains(f.At)).ToList()) { gone.Player.QueueFree(); _fires.Remove(gone); }
        if (under) return;
        foreach (var at in near.Where(n => !_fires.Any(f => f.At == n)))
        {
            if (Loop("torch_lp") is not { } stream) return;
            var player = new AudioStreamPlayer3D { Stream = stream, Bus = GameSettings.EnvironmentBus, AttenuationModel = AudioStreamPlayer3D.AttenuationModelEnum.Disabled };
            AddChild(player);
            player.GlobalPosition = at;
            player.VolumeDb = -80f;
            player.Play(Random.Shared.NextSingle() * (float)stream.GetLength());
            _fires.Add((player, at));
        }
        foreach (var (player, at) in _fires)
            player.VolumeDb = Mathf.LinearToDb(Math.Max(.0001f, .35f * Mathf.Pow(Mathf.Clamp(1f - ear.DistanceTo(at) / FireReach, 0f, 1f), 2f)));
    }
}
