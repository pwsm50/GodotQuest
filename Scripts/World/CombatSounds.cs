using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.UI;
using Godot;

namespace CampCheck.World;

/// <summary>Swings, impacts, grunts and splashes, placed where they happen.</summary>
internal sealed partial class CombatSounds : Node3D
{
    private readonly WorldSession _world;
    private readonly GameplaySession _game;
    private readonly AudioStreamPlayer _underwater = new() { VolumeDb = -12f, Bus = GameSettings.EnvironmentBus };
    /// <summary>Null in zones without water or lava.</summary>
    internal WaterSplashes? Splashes { get; }
    /// <summary>Null without a screen.</summary>
    internal ZoneAmbience? Ambience { get; }
    private bool _wasSwimming, _wasSubmerged;
    private float _hurtPause;
    private int _playing;

    internal CombatSounds(WorldSession world, GameplaySession game)
    {
        Name = "CombatSounds";
        _world = world;
        _game = game;
        ClassicSounds.Open(world.AssetsRoot);
        AddChild(_underwater);
        AddChild(new ZoneMusic(world.AssetsRoot, () => world.OldZoneAt(world.Player?.GlobalPosition)));
        if (DisplayServer.GetName() != "headless") AddChild(Ambience = new ZoneAmbience(world));
        if (world.Water is { } wet)
        {
            AddChild(Splashes = new WaterSplashes(world, game, wet, (name, at, volume, vary) => Play(name, at, volume, GameSettings.EnvironmentBus, vary, Thickness(wet, at + Vector3.Down * .1f))));
            if (wet.HasSludge) AddChild(new SludgeLife(world, wet, Splashes));
        }
        CombatEngine combat = game.Combat;
        combat.PlayerSwung += _ => AtPlayer("swing", -4f);
        combat.PlayerStruck += (mob, skill, hit) => { if (hit) AtMob(mob, WeaponSound(skill)); };
        combat.AbilityCast += ability =>
        {
            if (ability.IsShot) AtPlayer(ClassicSounds.Shared?.Get("bowdraw") != null && game.Character.GetEquippedItem(Game.Items.EquipSlot.Range)?.WeaponSkill == SkillDatabase.Archery ? "bowdraw" : "swing", -4f);
            else if (ability.IsAttack && ability.Name != "Intimidation")
                AtPlayer(ability.Name.Contains("Kick") ? "kickhit" : ability.Name is "Bash" or "Slam" ? "bashshld" : ability.Name.Contains("stab") ? "stab" : "punchhit");
        };
        combat.CombatText += (mob, kind, value) =>
        {
            if (kind != "Damage" || value >= 0) return;
            // Voices overlap badly when several attackers land together.
            if (mob == null) { if (_hurtPause <= 0f) { _hurtPause = .5f; AtPlayer(Voice("gethit" + Random.Shared.Next(1, 5))); } }
            else if (mob.IsAlive) AtMob(mob, MobSound(mob, "hit"), -3f);
        };
        combat.PetText += (pet, kind, _) =>
        {
            if (kind == "Damage" && game.BodyOf(pet) is { } body) Play("flshhit" + Random.Shared.Next(1, 3), new Vector3(body.WorldX, body.WorldY + 1f, body.WorldZ), -4f);
        };
        combat.MobSwung += mob => AtMob(mob, MobSound(mob, "att"), -3f);
        combat.DamageReceived += (_, _) => AtPlayer("flshhit" + Random.Shared.Next(1, 3), -4f);
        combat.MobKilled += mob => AtMob(mob, MobSound(mob, "die"));
        combat.PlayerDied += () => AtPlayer(Voice("death_"));
    }

    internal static string WeaponSound(string skill)
        => skill == SkillDatabase.HandToHand ? "punchhit"
            : skill is SkillDatabase.OneHandBlunt or SkillDatabase.TwoHandBlunt ? "club"
            : skill == SkillDatabase.OneHandPiercing ? "stab" : "flshhit" + Random.Shared.Next(1, 3);

    /// <summary>The player's own voice: sex, then b for the big races and l for the little ones.</summary>
    private string Voice(string stem)
        => stem + (_game.Character.Gender == GenderId.Female ? "f" : "m") + _game.Character.Race switch
        {
            RaceId.Barbarian or RaceId.Ogre or RaceId.Troll or RaceId.VahShir => "b",
            RaceId.Dwarf or RaceId.Gnome or RaceId.Halfling => "l",
            _ => "",
        };

    /// <summary>Classic files are named after the creature, some with an underscore and some without.</summary>
    internal static string[] MobSounds(string model, string act)
    {
        string code = model.ToLowerInvariant();
        code = code.Length > 3 ? code[..3] : code;
        string? voice = code switch
        {
            "orc" => "orc_", "wol" or "woe" => "wolf_", "ske" => "skel_", "spi" => "spid_", "bat" => "bat_", "was" or "bee" => "wasp_",
            "gob" => "gob_", "gnn" => "gnoll", "brm" or "brf" => "brown", "pif" => "pixie", "faf" or "fam" => "fairy", "drk" or "fdr" or "dri" => "drake",
            "all" => "gator", "sna" => "snake", "gho" => "ghost", "ghu" => "ghoul", "bas" => "basil", "bet" => "beetl", "gor" => "goril",
            "lim" or "lif" => "lizas", "sha" => "shark", "ked" => "kedge", "gia" => "giant", "wer" => "werew", "fro" => "frogg", _ => null,
        };
        if (voice == "skel_" && act == "att") return ["skelatt1", "skelatt2"];
        if (voice != null) return [voice + act];
        bool person = code is "hum" or "huf" or "him" or "hif" or "elm" or "elf" or "ham" or "haf" or "erm" or "erf" or "dam" or "daf";
        string sex = code.EndsWith('f') ? "f" : "m";
        return !person || act == "att" ? [] : act == "die" ? ["death_" + sex] : ["gethit1" + sex, "gethit2" + sex, "gethit3" + sex];
    }

    private string MobSound(CombatMob mob, string act)
    {
        string[] choices = _game.Content.FindNpc(mob.DefId) is { } npc ? MobSounds(npc.Def.ModelCode, act) : [];
        return choices.Length == 0 ? "" : choices[Random.Shared.Next(choices.Length)];
    }

    private void AtPlayer(string name, float volume = 0f) { if (_world.Player is { } player) Play(name, player.GlobalPosition + Vector3.Up, volume); }
    private void AtMob(CombatMob mob, string name, float volume = 0f) => Play(name, new Vector3(mob.X, mob.Y + 1f, mob.Z), volume);

    /// <summary>The sound of a door or lift, once or again until it stands still.</summary>
    internal void AtDoor(string name, ZoneDoors.Placed door, bool repeat)
    {
        if (Play(name, door.Bounds.GetCenter(), 0f, GameSettings.EnvironmentBus) is not { } player || !repeat) return;
        player.Finished += () => { if (IsInsideTree() && door.IsMoving) AtDoor(name, door, true); };
    }

    /// <summary>EverQuest has no sounds for lava or sludge, so they borrow those of water, deeper and slower.</summary>
    private static float Thickness(ZoneRegions liquid, Vector3 at) => liquid.IsSludge(at) ? .7f : liquid.IsLava(at) ? .62f : 1f;

    private AudioStreamPlayer3D? Play(string name, Vector3 at, float volume, string bus = GameSettings.CombatBus, float vary = .04f, float pitch = 1f)
    {
        if (name.Length == 0 || _playing >= 16 || DisplayServer.GetName() == "headless" || ClassicSounds.Shared is not { } sounds) return null;
        if (sounds.Get(name) is not { } sound) return null;
        var player = new AudioStreamPlayer3D { Stream = sound, Bus = bus, VolumeDb = volume, UnitSize = 9f, MaxDistance = 60f, PitchScale = pitch * (1f - vary + Random.Shared.NextSingle() * vary * 2f) };
        AddChild(player);
        player.GlobalPosition = at;
        _playing++;
        player.Finished += () => { _playing--; player.QueueFree(); };
        player.Play();
        return player;
    }

    public override void _Process(double delta)
    {
        Footsteps(delta);
        _hurtPause -= (float)delta;
        if (_world.Player is not { } body || _world.Water is not { } water) return;
        if (body.IsSwimming != _wasSwimming)
        {
            _wasSwimming = body.IsSwimming;
            // Falling in already made its own splash.
            if (!_wasSwimming || Splashes == null || Splashes.PlayerFellAt + 1500 < Time.GetTicksMsec())
                Play(_wasSwimming ? "waterin" : "waterout", body.GlobalPosition + Vector3.Up, -4f, GameSettings.EnvironmentBus, pitch: Thickness(water, body.GlobalPosition));
        }
        bool submerged = _world.LooksUnderWater(_world.CameraRig.Camera.GlobalPosition);
        if (submerged == _wasSubmerged) return;
        _wasSubmerged = submerged;
        if (!submerged) { _underwater.Stop(); return; }
        if (DisplayServer.GetName() == "headless" || ClassicSounds.Shared?.Get("watundlp") is not { } loop) return;
        loop.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
        loop.LoopEnd = (int)(loop.GetLength() * loop.MixRate);
        _underwater.PitchScale = Thickness(water, _world.CameraRig.Camera.GlobalPosition);
        _underwater.Stream = loop;
        _underwater.Play();
    }
}
