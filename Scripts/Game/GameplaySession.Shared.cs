using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// The creatures of a zone that a server runs, in a player's game. The server moves them and keeps their health. This game
// decides who attacks its own player, and runs the blows and spells of whatever is after them. docs/online-play.md.
public partial class GameplaySession
{
    /// <summary>Creatures are shown this much late, like the other players.</summary>
    private const double CreatureDelay = .2;
    private const float CreatureJumpMeters = 12f;
    private const double AskAgainSeconds = 1;

    private readonly record struct Spot(uint Time, Vector3 At, float Yaw, bool Swims);

    private sealed class Track(SpawnedNpc npc)
    {
        internal readonly SpawnedNpc Npc = npc;
        internal readonly List<Spot> Spots = [];
        internal double AskedAt = double.MinValue;
    }

    private readonly Dictionary<ushort, Track> _tracks = new();
    /// <summary>This computer's clock minus the server's, by the quickest message so far.</summary>
    private double _serverAhead = double.MaxValue;
    private bool? _standing;
    private CombatEngine? _stranger;

    /// <summary>A server runs the creatures here.</summary>
    internal bool IsShared => Content is { IsShared: true };
    /// <summary>The server's creatures have come. Until then everything stands still.</summary>
    internal bool HasCreatures { get; private set; }

    // ------------------------------------------------------------------------------------------------ from the server

    internal void HearZone(Msg kind, BinaryReader r)
    {
        // The windows of a zone the player is leaving go before the zone does.
        if (!IsInstanceValid(Chat)) return;
        if (kind == Msg.Zone) { ShareCreatures(r.ReadBoolean()); return; }
        // Anything else before that is still about the zone the player has just left, but not what the server owes.
        if (!IsShared && Online?.Owed != true) return;
        if (kind == Msg.Creatures)
        {
            bool all = r.ReadBoolean();
            for (int n = r.ReadUInt16(); n > 0; n--) Receive(CreatureState.Read(r));
            if (!all) return;
            HasCreatures = true;
            _standing = null;
            BringBodies();
            TellQuests(Msg.QuestEnter);
            return;
        }
        if (kind == Msg.Motions)
        {
            uint time = r.ReadUInt32();
            double ahead = Clock - (double)time;
            // The clocks drift apart, so an old best is slowly given up.
            _serverAhead = _serverAhead == double.MaxValue ? ahead : Math.Min(ahead, _serverAhead + .05);
            for (int n = r.ReadByte(); n > 0; n--)
            {
                ushort number = r.ReadUInt16();
                var spot = new Spot(time, new Vector3(r.ReadFinite(), r.ReadFinite(), r.ReadFinite()), (float)r.ReadHalf(), r.ReadBoolean());
                if (_tracks.TryGetValue(number, out var track)) AddSpot(track, spot);
            }
            return;
        }
        if (kind == Msg.Told)
        {
            var channel = (ChatKind)r.ReadByte();
            string text = r.ReadString();
            if (Enum.IsDefined(channel)) Say(channel, text);
            return;
        }
        if (kind == Msg.Bodies)
        {
            for (int n = r.ReadUInt16(); n > 0; n--) ReceiveBody(SharedBody.Read(r));
            return;
        }
        if (kind == Msg.Bereft) { LoseBody(r.ReadShort()); return; }
        if (kind == Msg.Granted) { ReceiveGrant(SharedBody.Read(r).What); return; }
        if (kind == Msg.Doors)
        {
            for (int n = r.ReadUInt16(); n > 0; n--) Doors?.Show(r.ReadInt32(), r.ReadBoolean(), Math.Max(0f, r.ReadFinite()));
            return;
        }
        if (kind == Msg.Rowed) { HearRowed(r); return; }
        if (kind == Msg.Deed)
        {
            if ((Deed)r.ReadByte() is var deed && Enum.IsDefined(deed)) Receive(deed, r);
            return;
        }
        if (kind == Msg.Stolen) { HearTheft(r); return; }
        if (kind == Msg.PetGift) { HearGift(r); return; }
        if (kind == Msg.Egg) { HearFight(r); return; }
        if (kind == Msg.Gear) { HearGear(r); return; }
        if (kind == Msg.DragonMoves)
        {
            var deed = new DragonDeed(r.ReadByte(), (DragonMove)r.ReadByte(), r.ReadBoolean(), r.ReadFinite(), r.ReadFinite(), r.ReadFinite(), r.ReadFinite(), Math.Clamp(r.ReadFinite(), 0f, 100f));
            if (deed.Who < ArenaFight.Both.Length && Enum.IsDefined(deed.Move)) ShowMove(deed);
            return;
        }
        if (kind == Msg.Holding) { HearHolding(r); return; }
        if (kind == Msg.Dropped) { HearDropped(r); return; }
        if (kind == Msg.Things) { ReceiveThings(r); return; }
        if (kind == Msg.ThingGone) { LoseThing(r.ReadInt32()); return; }
        if (kind == Msg.Vitals)
        {
            for (int n = r.ReadUInt16(); n > 0; n--)
            {
                var about = _tracks.GetValueOrDefault(r.ReadUInt16());
                var vitals = CreatureVitals.Read(r);
                if (about != null && about.Npc.IsAlive) Apply(about.Npc, vitals);
            }
            return;
        }
        if (!_tracks.TryGetValue(r.ReadUInt16(), out var known)) return;
        var npc = known.Npc;
        _combatMobs.TryGetValue(npc.Id, out var mob);
        switch (kind)
        {
            case Msg.Effects:
                if (mob != null) ReceiveEffects(mob, r);
                break;
            case Msg.Acted:
                if ((AvatarAnimState)r.ReadByte() is var state && Enum.IsDefined(state) && npc.IsAlive) Actors.PlayOneShot(npc.Id, state);
                break;
            case Msg.Struck:
                if (mob is { IsAlive: true }) ShowStrike(npc, mob, r.ReadUInt16(), r.ReadInt32(), r.ReadSource());
                break;
            case Msg.Cast:
                if (npc.IsAlive && mob != null) ShowCast(npc, mob, r.ReadInt32(), (CastPhase)r.ReadByte(), AreaCast.Read(r));
                break;
            case Msg.Died:
                var (sharers, credited, loot) = (r.ReadByte(), r.ReadBoolean(), r.ReadBoolean());
                for (int n = r.ReadByte(); n > 0; n--)
                {
                    int item = r.ReadInt32();
                    if (Quests != null) _questWorld.AddLoot(npc, item);
                }
                Die(npc, mob, sharers, credited, loot);
                break;
            case Msg.Removed:
                _tracks.Remove(npc.Number);
                TakeOut(npc);
                Content.RemoveScripted(npc);
                break;
        }
    }

    /// <summary>Hands the zone's own creatures to the server, or takes them back when it cannot run them.</summary>
    private void ShareCreatures(bool shared)
    {
        _zoneKnown = true;
        if (!shared) Say(ChatKind.System, "The server cannot share this zone, so its creatures and quests are yours alone. The host can fix that by preparing the zones for the server again.");
        if (Content.IsShared == shared) return;
        if (shared) EndQuests();
        else
        {
            DropTalk();
            ForgetThings();
            DropQuestCreatures();
        }
        ForgetDropped();
        ForgetOars();
        Content.IsShared = shared;
        HasCreatures = false;
        _tracks.Clear();
        _pursuits.Clear();
        ClearBots();
        ForgetBodies();
        Doors?.Share(shared ? (id, creature) => Online?.Tell(Msg.UseDoor, w => { w.Write(id); w.Write(creature); }) : null);
        foreach (var npc in Content.Npcs)
        {
            // What debug tools made here stays here.
            if (npc.Id.StartsWith("debug_", StringComparison.Ordinal) || npc.Id.StartsWith(PetPrefix, StringComparison.Ordinal)) continue;
            npc.IsRemote = shared;
            npc.Busy = false;
            if (!_combatMobs.TryGetValue(npc.Id, out var mob)) continue;
            mob.IsRemote = shared;
            mob.Aggroed = mob.AggroPet = false;
            mob.PlayerDamage = 0;
            mob.Effects.Clear();
        }
    }

    internal void ReceiveForTest(CreatureState state) => Receive(state);

    private void Receive(CreatureState state)
    {
        var npc = Content.FindNpc(state.Id);
        if (npc == null && ArenaFight.Of(state.Id) is { } dragon)
        {
            if (!state.Alive || DragonDef(dragon) is not { } def) return;
            var at = new Vector3(state.X, state.Y, state.Z);
            npc = PlaceDragon(def, state.Id, at, at + new Vector3(MathF.Sin(state.Yaw), 0f, MathF.Cos(state.Yaw)));
        }
        if (npc == null && state.Id.StartsWith(ContentRuntime.QuestPrefix, StringComparison.Ordinal))
        {
            if (!state.Alive || Content.Zone.Scripted is not { } zone || (zone.Types.GetValueOrDefault(state.Type) ?? Awakening.Visitor(zone.ZoneCode, state.Type)) is not { Unseen: false } kind) return;
            npc = Content.AddScripted(zone, kind, new(state.X, state.Y, state.Z), state.Yaw, null, state.Id, state.Level);
            PlaceCreated(npc);
        }
        if (npc == null)
        {
            if (state.Pet == "" || !state.Alive || MobClassDatabase.Pet(state.Pet) is not { } pet
                || _tracks.GetValueOrDefault(state.Owner)?.Npc is not { } master || !_combatMobs.TryGetValue(master.Id, out var owner)) return;
            npc = MakeMobPet(state.Id, owner, pet, new Vector3(state.X, state.Y, state.Z));
            // The server lets it go when its owner dies.
            _combatMobs[npc.Id].Owner = owner.Pet = null;
        }
        npc.IsRemote = true;
        npc.Number = state.Number;
        if (!_tracks.TryGetValue(state.Number, out var track) || track.Npc != npc) _tracks[state.Number] = track = new Track(npc);
        if (!state.Alive)
        {
            if (npc.IsAlive) Content.Vanish(npc);
            return;
        }
        bool returns = !npc.IsAlive;
        // A pet is what it was made as. Everything else follows from its type.
        if (state.Pet == "" && (returns || npc.Def.OccupantType != state.Type || npc.Def.Level != state.Level && (npc.Def.Point != null || npc.Def.Kind == NpcKind.Guard))
            && !Content.Impose(npc, state.Type, state.Level))
        {
            if (npc.IsAlive) Content.Vanish(npc);
            return;
        }
        // A quest on the server can change the level of a creature that is already there.
        if (state.Pet == "" && Math.Max(1, npc.Def.Level) != state.Level)
        {
            npc.Def = npc.Def.Copy();
            npc.Def.Level = state.Level;
            if (_combatMobs.TryGetValue(npc.Id, out var changed)) (changed.Level, changed.Ac) = (state.Level, CombatEngine.MobMitigation(state.Level));
        }
        npc.IsAlive = true;
        npc.LootSeed = state.LootSeed;
        npc.LootIsOthers = false;
        npc.KillCredited = true;
        if (state.Side >= 0) ChangeSides(npc, state.Side);
        if (state.Provoked) Provoke(npc);
        npc.Rest = state.Rest;
        bool grown = state.Height > 0f && MathF.Abs(state.Height - npc.Def.HeightFeet) > .01f, turned = state.Shape != npc.Def.Shape;
        if (grown) npc.Def.Resize(state.Height);
        if (turned) npc.Def.Reshape(state.Shape);
        if (grown || turned) ShowShape(npc);
        track.Spots.Clear();
        Place(npc, new Vector3(state.X, state.Y, state.Z));
        npc.Yaw = state.Yaw;
        npc.HomeY = state.Y;
        if (_combatMobs.TryGetValue(npc.Id, out var mob))
        {
            mob.IsRemote = true;
            if (returns)
            {
                mob.Effects.Clear();
                mob.PlayerDamage = 0;
                mob.ResetAbilities();
            }
            mob.Hp = Math.Max(1, state.Vitals.Hp);
            Combat.AddMob(mob);
        }
        Apply(npc, state.Vitals);
        if (mob is { Aggroed: true }) mob.FightSeconds = MathF.Max(mob.FightSeconds, state.Fought);
        if (returns) Content.Announce(npc);
    }

    private void Apply(SpawnedNpc npc, CreatureVitals v)
    {
        npc.CurrentHp = v.Hp;
        // Whoever fights somebody else may still look peaceful from here.
        if (v.Holder != 0) Provoke(npc);
        if (!_combatMobs.TryGetValue(npc.Id, out var mob)) return;
        mob.IsRemote = true;
        (mob.Hp, mob.MaxHp, mob.Mana) = (Math.Max(1, v.Hp), Math.Max(1, v.MaxHp), v.Mana);
        (mob.Fleeing, mob.Cornered, mob.Shield, mob.Astray) = (v.Flees, v.Cornered, v.Shielded, v.Astray);
        if (v.Holder == 0 && v.Hp >= v.MaxHp) mob.PlayerDamage = 0;
        bool own = v.Holder != 0 && v.Holder == Online?.Id, before = mob.Aggroed && mob.Holder == null;
        CombatEngine.Follow(mob, v.Holder == 0 ? null : own ? Combat : EngineOf(v.Holder), own, v.OnPet);
        // Whoever it is after moves its timers.
        if (BotOf(v.Holder) is { } bot && !bot.Engine.Mobs.Contains(mob)) bot.Engine.AddMob(mob);
        if (own && !v.OnPet && !before && mob.LocalDamage <= 0) ShowMessage($"{npc.Name} attacks you!", 4.0);
        if (Target == npc) UpdateTargetFrame();
    }

    /// <summary>Stands for another player in combat, so that their fights are not taken for the own player's.</summary>
    private CombatEngine EngineOf(ushort id)
    {
        if (BotOf(id) is { } bot) return bot.Engine;
        if (_peers.TryGetValue(id, out var peer))
        {
            return FriendOf(id, peer);
        }
        return _stranger ??= new CombatEngine(new CharacterState(_draft), Combat);
    }

    private void ReceiveEffects(CombatMob mob, BinaryReader r)
    {
        var old = mob.Effects.ToList();
        mob.Effects.Clear();
        for (int n = r.ReadByte(); n > 0; n--)
        {
            ushort by = r.ReadUInt16();
            var effect = SharedZone.ReadEffect(r);
            effect.Caster = by == 0 ? null : by == Online?.Id ? Combat : EngineOf(by);
            mob.Effects.Add(effect);
        }
        if (old.Count != mob.Effects.Count && Target?.Id == mob.DefId) UpdateTargetFrame();
    }

    private void ShowStrike(SpawnedNpc npc, CombatMob mob, ushort by, int amount, string source)
    {
        mob.HitsWhileCasting++;
        if (by == Online?.Id)
        {
            // The own player's spell, at work on the server.
            mob.PlayerDamage += amount;
            Feedback.Float(mob, "DoT", -amount);
            Say(ChatKind.Combat, CombatEngine.DamageLine(source == "" ? "Your spell" : source, amount, npc.Name));
            return;
        }
        if (BotOf(by) is { } bot)
        {
            mob.PlayerDamage += amount;
            mob.OthersDamage += amount;
            ShowOtherHit(bot.Engine, mob, amount, source);
            return;
        }
        Actors.PlayOneShot(npc.Id, AvatarAnimState.Damage);
        if (!_peers.TryGetValue(by, out var peer) || !Combat.InTextRange(mob) && Target != npc) return;
        Feedback.Float(mob, "Damage", -amount);
        Say(ChatKind.Combat, CombatEngine.DamageLine(CombatEngine.Of(peer.Look.Name, source), amount, npc.Name));
    }

    private void ShowCast(SpawnedNpc npc, CombatMob mob, int number, CastPhase phase, AreaCast? area)
    {
        if (phase == CastPhase.Begun && MobClassDatabase.Spell(number) is { } coming)
        {
            CombatEngine.NoteTimer(mob, coming);
            Warn(mob, coming);
        }
        if (area is { } strikes && phase == CastPhase.Done && MobClassDatabase.Spell(number) is { } blast) Combat.Overwhelm(mob, blast, (strikes.X, strikes.Y, strikes.Z), strikes.ResistAdjust);
        // It has turned to the own player since.
        if (mob.Aggroed && mob.Holder == null || MobClassDatabase.Spell(number) is not { } spell) return;
        mob.Casting = phase == CastPhase.Begun && spell.CastSeconds > 0f ? spell : null;
        if (phase == CastPhase.Broken) return;
        // Where it lands comes in a message of its own, Msg.Landed.
        if (phase == CastPhase.Begun) Feedback.Play(spell.Look, mob, true);
        if (phase == CastPhase.Done) ShowMobReach(mob, spell);
        if (phase == CastPhase.Begun && mob.Holder != null) Nearby(npc, ChatKind.Combat, $"{npc.Name} begins to cast a spell.");
    }

    private void Die(SpawnedNpc npc, CombatMob? mob, int sharers, bool credited, bool loot)
    {
        if (!npc.IsAlive) return;
        npc.LootIsOthers = credited && !loot;
        if (mob == null) { Content.Vanish(npc); return; }
        mob.KillSharers = Math.Max(1, sharers);
        Combat.DieFar(mob, npc.Name, credited);
        // Someone who only looks peaceful from here falls without a kill.
        if (npc.IsAlive) Content.Vanish(npc);
    }

    // ------------------------------------------------------------------------------------------------ every frame

    private static void AddSpot(Track track, Spot spot)
    {
        if (track.Spots.Count > 0 && spot.Time <= track.Spots[^1].Time) return;
        track.Spots.Add(spot);
        if (track.Spots.Count > 20) track.Spots.RemoveAt(0);
    }

    private void TickShared(float dt)
    {
        if (!IsShared || Online is not { } net || !HasCreatures) return;
        double then = Clock - _serverAhead - CreatureDelay * 1000;
        foreach (var track in _tracks.Values) if (track.Npc.IsAlive && !ServesHere(track.Npc)) Follow(track, then);
        TickBodies(dt);
        bool standing = Combat.CanFight && _reviveTimer <= 0f;
        if (standing == _standing) return;
        _standing = standing;
        net.Tell(Msg.Standing, w => w.Write(standing));
    }

    private void Follow(Track track, double then)
    {
        var spots = track.Spots;
        while (spots.Count > 1 && spots[1].Time <= then) spots.RemoveAt(0);
        if (spots.Count == 0) return;
        var npc = track.Npc;
        var a = spots[0];
        if (a.Time > then)
        {
            // The first word of it since it came up. It walks there from where it stands.
            var from = At(npc);
            float left = (float)(a.Time - then) / 1000f;
            if (from.DistanceTo(a.At) < CreatureJumpMeters) Show(npc, from.Lerp(a.At, Math.Clamp((float)GetProcessDeltaTime() / Math.Max(left, .001f), 0f, 1f)), a.Yaw, a.Swims);
            else Show(npc, a.At, a.Yaw, a.Swims);
            return;
        }
        if (spots.Count == 1) { Show(npc, a.At, a.Yaw, a.Swims); return; }
        var b = spots[1];
        // After standing still the last word is old. It set off about when the next one was sent.
        double start = Math.Max(a.Time, b.Time - 200.0);
        float part = a.At.DistanceTo(b.At) > CreatureJumpMeters ? 0f : (float)Math.Clamp((then - start) / Math.Max(1, b.Time - start), 0, 1);
        Show(npc, a.At.Lerp(b.At, part), Mathf.LerpAngle(a.Yaw, b.Yaw, part), b.Swims);
    }

    private void Show(SpawnedNpc npc, Vector3 at, float yaw, bool swims)
    {
        npc.Yaw = yaw;
        npc.Swimming = swims;
        Place(npc, at);
    }

    /// <summary>What a creature of the server still needs from this game: to notice the player.</summary>
    private void TickRemote(SpawnedNpc npc, CombatMob mob, float dt)
    {
        CombatEngine.FadeEffects(mob, dt);
        Combat.PassFightTime(mob, dt);
        if (!HasCreatures || !npc.IsAlive || !mob.IsAlive || mob.Aggroed && !(mob.Holder != null && mob.Profile.Has(MobSpecial.TurnsToNearest)) || !mob.AttacksOnSight && !mob.Wary) return;
        if (Combat.CanFight && _reviveTimer <= 0f) TryAggro(npc, mob, At(npc), new Vector3(Combat.PlayerX, Combat.PlayerY, Combat.PlayerZ));
        if (!mob.Aggroed && mob.AttacksOnSight && _bots.Count > 0) NoticeBots(npc, mob, At(npc));
    }

    /// <summary>A creature wants to attack the player or one of their test players. The server lets it, unless it has just turned to somebody else.</summary>
    private void AskForFight(CombatMob mob, CombatEngine foe)
    {
        if (Content.FindNpc(mob.DefId) is not { } npc || !_tracks.TryGetValue(npc.Number, out var track)) return;
        double now = Time.GetTicksMsec() / 1000.0;
        if (now < track.AskedAt + AskAgainSeconds) return;
        track.AskedAt = now;
        foe.Far?.Anger(mob, 1f);
    }

    // ------------------------------------------------------------------------------------------------ to the server

    /// <param name="bot">The test player who does it, or 0 for the player.</param>
    private void Tell(Msg kind, CombatMob mob, Action<BinaryWriter>? body = null, ushort bot = 0)
    {
        if (!HasCreatures || Content.FindNpc(mob.DefId) is not { Number: not 0 } npc) return;
        TellFor(bot, kind, w => { w.Write(npc.Number); body?.Invoke(w); });
    }

    /// <summary>What the player or one of their test players does to creatures and foes.</summary>
    private sealed class FarFights(GameplaySession game, ushort bot) : IFarFights
    {
        private void Tell(Msg kind, CombatMob mob, Action<BinaryWriter>? body = null) => game.Tell(kind, mob, body, bot);
        private bool TellFoe(CombatMob mob, DuelBlow blow, Action<BinaryWriter> body) => bot == 0 && game.TellFoe(mob, blow, body);

        void IFarFights.Hit(CombatMob mob, int amount, bool melee, bool pet, bool jolts, string source)
        {
            if (!TellFoe(mob, DuelBlow.Hit, w => { w.Write(amount); w.Write(melee); w.Write(jolts); w.WriteSource(pet ? $"pet {source}" : source); })) Tell(Msg.Hit, mob, w => { w.Write(amount); w.Write(melee); w.Write(pet); w.Write(jolts); w.WriteSource(source); });
        }
        void IFarFights.Anger(CombatMob mob, float threat, bool pet) => Tell(Msg.Anger, mob, w => { w.Write(threat); w.Write(pet); });
        void IFarFights.Taunt(CombatMob mob, bool pet) => Tell(Msg.Taunt, mob, w => w.Write(pet));
        void IFarFights.Evade(CombatMob mob, float less) => Tell(Msg.Evade, mob, w => w.Write(less));
        void IFarFights.Forget(CombatMob mob, bool pet) => Tell(Msg.Forget, mob, w => w.Write(pet));
        void IFarFights.Wound(CombatMob mob, int amount) => Tell(Msg.Wound, mob, w => w.Write(amount));
        void IFarFights.Uncharm(CombatMob mob) => Tell(Msg.Uncharm, mob);
        void IFarFights.Drain(CombatMob mob, int amount) => Tell(Msg.Drain, mob, w => w.Write(amount));
        void IFarFights.Banish(CombatMob mob) => Tell(Msg.Banish, mob);
        void IFarFights.Drag(CombatMob mob) => Tell(Msg.Drag, mob);
        void IFarFights.Push(CombatMob mob) => Tell(Msg.Push, mob);
        void IFarFights.Enchant(CombatMob mob, ActiveEffect effect, bool own)
        {
            if (!TellFoe(mob, DuelBlow.Enchant, w => SharedZone.WriteEffect(w, effect))) Tell(Msg.Enchant, mob, w => { w.Write(own); SharedZone.WriteEffect(w, effect); });
        }
        void IFarFights.Dispel(CombatMob mob, ActiveEffect effect)
        {
            if (!TellFoe(mob, DuelBlow.Dispel, w => w.Write(effect.Id))) Tell(Msg.Dispel, mob, w => w.Write(effect.Id));
        }
        void IFarFights.Heal(CombatMob mob, int amount)
        {
            if (!TellFoe(mob, DuelBlow.Heal, w => w.Write(amount))) Tell(Msg.Heal, mob, w => w.Write(amount));
        }
    }

    private void ReportSwing(CombatMob mob) { if (mob.IsRemote) Tell(Msg.Swing, mob, bot: BotIdOf(mob.Holder)); }
    private void ReportPet(CombatMob mob, MobPetTemplate pet) => Tell(Msg.CallPet, mob, w => w.Write(pet.Type), BotIdOf(mob.Holder));

    private void ReportCast(CombatEngine engine, CombatMob mob, MobSpell spell, CastPhase phase)
    {
        if (IsServer) { if (Content.FindNpc(mob.DefId) is { } npc) Ear?.Cast(npc, spell.Id, phase); }
        else if (mob.IsRemote) Tell(Msg.CastPhase, mob, w => { w.Write(spell.Id); w.Write((byte)phase); AreaCast.Write(w, phase == CastPhase.Done && mob.CastSpot is { } at ? new(at.X, at.Y, at.Z, mob.CastResistAdjust) : null); }, BotIdOf(engine));
    }
}
