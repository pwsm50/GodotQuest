using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.Player;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>What other players see of this gear. Only pictures, so that a lost one does no harm.</summary>
internal enum GearSight : byte { Web, Husk, Cocoon }

// What the loot of this game's own raid bosses does in the world. The rules are in CombatEngine.RaidGear.cs. docs/reference/raid-gear.md.
public partial class GameplaySession
{
    private const float TrailLaySeconds = 8f, TrailStaySeconds = 10f, TrailStepMeters = .9f, TrailReachMeters = 1.1f;
    private const float DragStopMeters = 1.2f, DragMostMeters = 32f;
    private const float RippleMeters = 30f, RippleEvery = .45f, SwatEvery = 1.4f;
    private const string HuskPrefix = "husk_";

    private readonly SilkMarks _silk = new();
    private readonly List<(Vector3 At, double Until)> _webs = new();
    private readonly List<(string Id, double Until)> _husks = new();
    private readonly Dictionary<string, Vector3> _lastSeen = new();
    private readonly Dictionary<string, double> _swats = new();
    private double _layUntil;
    private float _snagIn, _rippleIn;
    private int _husksMade;

    internal SilkMarks SilkForTest => _silk;
    internal bool HasSpiderForTest => IllusionLook(38) != null;
    internal int HusksForTest => _husks.Count;
    internal int TrailForTest => _webs.Count;

    private void WireRaidGear()
    {
        AddChild(_silk);
        Combat.MobDragged += PullTo;
        Combat.TrailBegun += () => _layUntil = Seconds + TrailLaySeconds;
        Combat.Wrapped += () => { if (_world.Player is { } player) Show(GearSight.Cocoon, 0, player.GlobalPosition); };
        Combat.SkinShed += LeaveSkin;
    }

    private void HearGear(BinaryReader r)
    {
        var (who, sight, at) = (r.ReadUInt16(), (GearSight)r.ReadByte(), new Vector3(r.ReadFinite(), r.ReadFinite(), r.ReadFinite()));
        if (Enum.IsDefined(sight)) Picture(sight, who, at);
    }

    private void WireBotGear(TestPlayer bot)
    {
        bot.Engine.MobDragged += PullTo;
        bot.Engine.Wrapped += () => Show(GearSight.Cocoon, bot.Id, At(bot.Actor), bot);
        bot.Engine.SkinShed += () =>
        {
            Show(GearSight.Husk, bot.Id, At(bot.Actor), bot);
            if (AsideFrom(At(bot.Actor)) is { } spot) Place(bot.Actor, spot);
        };
    }

    /// <summary>Shows it here and in the games of everyone near.</summary>
    /// <param name="who">The test player it is about, or 0 for the player.</param>
    private void Show(GearSight sight, ushort who, Vector3 at, TestPlayer? bot = null)
    {
        Picture(sight, who == 0 ? Online?.Id ?? 0 : who, at, bot);
        if (Online != null && (bot == null || who != 0)) TellFor(who, Msg.Gear, w => { w.Write((byte)sight); w.Write(at.X); w.Write(at.Y); w.Write(at.Z); }, steady: sight != GearSight.Web);
    }

    private void Picture(GearSight sight, ushort who, Vector3 at, TestPlayer? bot = null)
    {
        if (IsServer) return;
        bot ??= BotOf(who);
        var peer = bot == null && _peers.TryGetValue(who, out var known) ? known : null;
        var body = bot?.Actor ?? peer?.Actor;
        switch (sight)
        {
            case GearSight.Web: _silk.Web(at, TrailStaySeconds); break;
            case GearSight.Cocoon: _silk.Cocoon(at, body != null ? body.Def.HeightFeet * EqRaceHeights.CharacterMetersPerFoot : _world.Player?.VisualHeightMeters ?? 1.8f, CombatEngine.CocoonSeconds); break;
            case GearSight.Husk: SetSkin(at, bot?.Actor ?? peer?.Actor); break;
        }
    }

    /// <summary>The skin looks like whoever left it.</summary>
    private void SetSkin(Vector3 at, SpawnedNpc? of)
    {
        var look = LookNow();
        var race = ClassicCharacterData.GetRace((RaceId)look.Race);
        var (model, size) = IllusionBody(look.Illusion, (GenderId)look.Gender) ?? (race.ModelCode((GenderId)look.Gender), ClassicHeights.GetHeightFeet((RaceId)look.Race));
        var skin = new SpawnedNpc
        {
            Def = new NpcDef
            {
                Id = HuskPrefix + ++_husksMade, Name = "An empty skin", Kind = NpcKind.Npc, Level = 1, MaxHp = 1, IsAttackable = false,
                ModelCode = of?.Def.ModelCode ?? model, HeightFeet = of?.Def.HeightFeet ?? (look.Size > 0f ? look.Size : size), Face = of?.Def.Face ?? look.Face,
            },
            CurrentHp = 1, IsPlayer = true, Ghostly = true, Gear = of != null ? of.Gear : new(look.Gear, look.Face), Yaw = of?.Yaw ?? _world.Player?.FacingYaw ?? 0f,
        };
        Place(skin, at);
        Actors.SpawnActor(skin);
        _husks.Add((skin.Id, Seconds + CombatEngine.SkinBusy));
    }

    private void LeaveSkin()
    {
        if (_world.Player is not { } player) return;
        var at = player.GlobalPosition;
        Show(GearSight.Husk, 0, at);
        if (AsideFrom(at) is { } spot) MovePlayer(spot);
    }

    /// <summary>A place a few steps away, over ground that one could have walked, or null.</summary>
    private Vector3? AsideFrom(Vector3 from)
    {
        float turn = GD.Randf() * MathF.Tau;
        for (int tries = 0; tries < 16; tries++)
        {
            float angle = turn + tries * 2.4f, far = CombatEngine.SkinMeters * (tries < 12 ? 1f : .5f), x = from.X + MathF.Cos(angle) * far, z = from.Z + MathF.Sin(angle) * far;
            float floor = _world.ClosestFloor(x, z, from.Y, 2.5f, float.NaN);
            if (float.IsNaN(floor) || !ClearPath(from, new Vector3(x, floor, z))) continue;
            return new Vector3(x, floor + .05f, z);
        }
        return null;
    }

    /// <summary>Silk drags a creature to somebody's feet. On a server that happens there.</summary>
    internal void PullTo(CombatMob mob, CombatEngine by)
    {
        if (mob.IsRemote || !mob.IsAlive || Content.FindNpc(mob.DefId) is not { IsAlive: true } npc) return;
        Vector3 at = At(npc), to = new(by.PlayerX, by.PlayerY, by.PlayerZ), away = new(at.X - to.X, 0f, at.Z - to.Z);
        float stop = DragStopMeters + mob.BodyRadius;
        if (at.DistanceTo(to) > DragMostMeters + mob.BodyRadius || away.Length() <= stop) return;
        var spot = to + away.Normalized() * stop;
        float floor = _world.ClosestFloor(spot.X, spot.Z, to.Y, 2.5f, float.NaN);
        if (float.IsNaN(floor) || !ClearPath(to, spot)) (spot, floor) = (to, to.Y);
        Place(npc, spot with { Y = floor });
        (mob.X, mob.Y, mob.Z) = (npc.WorldX, npc.WorldY, npc.WorldZ);
        if (_pursuits.TryGetValue(npc.Id, out var p)) { p.Climb = null; p.Ride = null; p.Holding = false; p.Crumb = -1; p.Forget(); }
        // Its friends saw where it went.
        foreach (var (friend, other) in Friends(npc, at, CallMeters, called: true).ToList())
        {
            if (other.Aggroed || other.IsControlled || other.IsLulled) continue;
            by.Anger(other);
            other.AttackTimer = MathF.Max(other.AttackTimer, 1f);
            Announce(friend, mob, $"{friend.Name} comes to the aid of {npc.Name}!");
        }
    }

    private void TickRaidGear(float dt)
    {
        double now = Seconds;
        for (int i = _husks.Count - 1; i >= 0; i--) if (_husks[i].Until <= now) { Actors.RemoveTestPlayer(_husks[i].Id); _husks.RemoveAt(i); }
        _webs.RemoveAll(w => w.Until <= now);
        if (_world.Player is { } player)
        {
            var at = player.GlobalPosition;
            if (now < _layUntil && Character.IsAlive && player.IsGrounded && (_webs.Count == 0 || _webs[^1].At.DistanceTo(at) >= TrailStepMeters))
            {
                _webs.Add((at, now + TrailStaySeconds));
                Show(GearSight.Web, 0, at);
            }
        }
        if ((_snagIn -= dt) <= 0f)
        {
            _snagIn = .15f;
            foreach (var mob in _combatMobs.Values)
            {
                if (!mob.IsAlive || !mob.Aggroed) continue;
                if (_webs.Count > 0 && _webs.Any(w => MathF.Abs(w.At.Y - mob.Y) < 1.5f && new Vector2(w.At.X - mob.X, w.At.Z - mob.Z).Length() <= TrailReachMeters + mob.BodyRadius)) Combat.Snag(mob);
                // It swings at the skin, in every game.
                if (mob.IsBusy && now >= _swats.GetValueOrDefault(mob.DefId)) { _swats[mob.DefId] = now + SwatEvery; Actors.PlayOneShot(mob.DefId, AvatarAnimState.Attack); }
            }
            if (_swats.Count > 50) _swats.Clear();
        }
        if ((_rippleIn -= dt) > 0f) return;
        _rippleIn = RippleEvery;
        if (_world.Player is not { } seer || !Character.IsAlive || !Combat.Wears(EquipSlot.Head, RaidGear.Visor)) { _lastSeen.Clear(); return; }
        var eyes = seer.GlobalPosition;
        foreach (var body in Content.Npcs.Concat(_peers.Values.Select(p => p.Actor)).Concat(_bots.Select(b => b.Actor)))
        {
            if (!body.IsAlive) { _lastSeen.Remove(body.Id); continue; }
            var spot = At(body);
            if (spot.DistanceTo(eyes) > RippleMeters) { _lastSeen.Remove(body.Id); continue; }
            if (_lastSeen.TryGetValue(body.Id, out var before) && before.DistanceTo(spot) > .15f) _silk.Ripple(spot);
            _lastSeen[body.Id] = spot;
        }
    }
}
