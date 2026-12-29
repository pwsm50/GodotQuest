using CampCheck.Game.Combat;
using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck;

// What mob classes and spells do to the world: who a mob is, casting poses, summoned pets, being summoned and being blind.
public partial class GameplaySession
{
    private const string PetPrefix = "pet_";
    private const float PetFollowMeters = 3f;
    private const float PetCorpseSeconds = 5f;
    /// <summary>Closer to its post than this, a creature does not gate. EverQuest had such a distance, but its size is a guess.</summary>
    private const float GateMeters = 30f;
    private float _mendWait;

    private readonly Dictionary<string, float> _petCorpses = new();
    private readonly List<string> _petsGone = new();
    private readonly Dictionary<string, string> _petTypes = new();
    private ColorRect? _blindness;

    private void WireMobAbilities()
    {
        WireMobActions(Combat);
        WirePets(Combat);
        Combat.PlayerSummoned += SummonPlayer;
        Combat.MobKilled += mob => { if (mob.Owner != null) _petCorpses[mob.DefId] = PetCorpseSeconds; };
    }

    /// <summary>What mobs do in a fight, whoever they fight.</summary>
    private void WireMobActions(CombatEngine engine)
    {
        engine.CanSeePlayer = mob => Content.FindNpc(mob.DefId) is not { } npc
            || HasLineOfSight(npc, mob.AggroPet && engine.Pet is { Stands: true } pet ? new Vector3(pet.X, pet.Y, pet.Z) : new Vector3(engine.PlayerX, engine.PlayerY, engine.PlayerZ));
        engine.HasClearPath = (x, y, z, mob) => HasClearPath(new Vector3(x, y, z), mob);
        engine.IsOpen = (from, to) => HasClearPath(new Vector3(from.X, from.Y, from.Z), new Vector3(to.X, to.Y, to.Z), PersonMeters);
        engine.MobCastStarted += (mob, spell, target) =>
        {
            Act(mob.DefId, AvatarAnimState.Cast);
            // A patrolling mob stops to finish its spell.
            if (Content.FindNpc(mob.DefId) is { Busy: false, Route: not null } npc) npc.WaitTimer = MathF.Max(npc.WaitTimer, spell.CastSeconds);
        };
        engine.MobSpecialAttack += (mob, _) => Act(mob.DefId, AvatarAnimState.Attack);
        engine.MobSwung += mob => Act(mob.DefId, AvatarAnimState.Attack);
        engine.MobPetSummoned += (mob, pet) => { if (mob.IsRemote) ReportPet(mob, pet); else SpawnMobPet(mob, pet); };
        engine.MobCastStarted += (mob, spell, _) => ReportCast(engine, mob, spell, CastPhase.Begun);
        engine.MobCastStarted += (mob, spell, _) => Warn(mob, spell);
        engine.MobCastFinished += (mob, spell, _, _) => ReportCast(engine, mob, spell, CastPhase.Done);
        engine.MobCastFinished += (mob, spell, _, _) => ShowMobReach(mob, spell);
        engine.MobCastInterrupted += (mob, spell) => ReportCast(engine, mob, spell, CastPhase.Broken);
        engine.VisualEffect += (spell, mob, cast) => { if (IsServer && !cast && mob != null && Content.FindNpc(mob.DefId) is { } npc) Ear?.Landed(npc, spell.Id); };
        engine.MobSpecialAttack += (mob, _) => ReportSwing(mob);
        engine.MobSwung += ReportSwing;
        engine.MobCastFinished += (mob, spell, _, _) => { if (spell.Has(CombatEngine.GateEffect)) GateHome(mob); };
    }

    private (string Id, int Spell, ulong At) _warned;
    private const float WarnMeters = 130f;
    internal int WarningsForTest;

    /// <summary>The chat line and the words on the screen that come with some spells. Every game shows them by itself.</summary>
    private void Warn(CombatMob mob, MobSpell spell)
    {
        if (spell.Warning == "" && spell.Noise == "" || IsServer || _warned.Id == mob.DefId && _warned.Spell == spell.Id && Time.GetTicksMsec() - _warned.At < 2000) return;
        if (new Vector3(mob.X, mob.Y, mob.Z).DistanceTo(new(Combat.PlayerX, Combat.PlayerY, Combat.PlayerZ)) > WarnMeters) return;
        _warned = (mob.DefId, spell.Id, Time.GetTicksMsec());
        if (spell.Noise != "") Say(UI.ChatKind.Emote, $"{mob.Name} {spell.Noise}");
        if (spell.Warning == "") return;
        WarningsForTest++;
        ShowMessage($"{mob.Name} {spell.Warning}", spell.CastSeconds);
    }

    /// <summary>How far a creature's blast reaches. On a server every game shows it by itself.</summary>
    private void ShowMobReach(CombatMob mob, MobSpell spell)
    {
        if (!IsServer && spell is { IsAroundCaster: true, IsBeneficial: false }) Feedback.ShowReach(mob.DefId, spell.Look, new(mob.X, mob.Y, mob.Z), spell.AreaMeters, false);
    }

    private void SetMobClass(CombatMob mob, NpcDef def)
    {
        mob.Profile = MobClassDatabase.Find(def.NpcTypeId, DataZone(def), def.Name, mob.Level, def.GuildClass);
        mob.IsGuard = def.Kind == NpcKind.Guard;
        (mob.IsSpider, mob.IsBoss) = (def.IsSpider, def.IsRaidBoss);
        mob.OfLatePlanes = ZoneExits.Era(DataZone(def)) >= Expansions.PlanesOfPower;
        if (GuardBook.Find(def.NpcTypeId)?.At(def.Level) is { } guard) mob.Profile = guard.Adjust(mob.Profile);
        mob.SetRaid(RaidMobs.Find(def.NpcTypeId));
        mob.IsTuned = !ArenaFight.Flies(def.Id) && RaidTuning.Find(def.NpcTypeId) != null;
        if (mob.IsTuned && RaidTuning.Find(def.NpcTypeId) is { } boss)
        {
            mob.SpellPower = boss.Spells;
            // One who reels at the start of a fight has a rule of his own for that.
            if (mob.Raid is not { StunnableSeconds: > 0f }) mob.Profile = RaidTuning.Steady(mob.Profile, boss);
        }
        else mob.SpellPower = RaidTuning.InCopy(_world.Gate?.Key, def.NpcTypeId)?.Blows ?? 1f;
        if (ArenaFight.Flies(def.Id)) mob.Profile = ArenaFight.Bare(mob.Profile);
    }

    /// <summary>
    /// A creature that gates stands at its post again, a little stronger, and whatever it hated still counts. So it comes back,
    /// with those of its friends who are near its post.
    /// </summary>
    private void GateHome(CombatMob mob)
    {
        if (!mob.Astray || Content.FindNpc(mob.DefId) is not { IsAlive: true, IsRemote: false } npc || !_pursuits.TryGetValue(npc.Id, out Pursuit? p)) return;
        npc.Yaw = p.HomeYaw;
        npc.Swimming = false;
        Place(npc, p.Home);
        // Nothing of the way it was on is of use there.
        _pursuits[npc.Id] = new Pursuit { Home = p.Home, HomeYaw = p.HomeYaw, CheckedAt = p.Home };
        CombatEngine.Healed(mob, mob.MaxHp * CombatEngine.GateHealPercent / 100);
        mob.Fleeing = mob.Cornered = mob.Astray = false;
    }

    /// <summary>What a creature's spells and its rest depend on, but only the world knows.</summary>
    private void NoteBearings(SpawnedNpc npc, CombatMob mob)
    {
        npc.Unseen = !IsServer && mob.IsInvisible && !Character.SeesInvisible;
        if (npc.Unseen && Target == npc) SelectTarget(null);
        if (npc.IsRemote) return;
        Pursuit? p = npc.Busy ? _pursuits.GetValueOrDefault(npc.Id) : null;
        mob.IsQuarreling = p?.Foe != null;
        mob.Astray = mob.Aggroed && p != null && At(npc).DistanceTo(p.Home) > GateMeters;
    }

    /// <summary>Townspeople at peace with the player have no place in combat, so they get over their wounds here.</summary>
    private void MendTownspeople(float dt)
    {
        if ((_mendWait -= dt) > 0f) return;
        _mendWait = CombatEngine.EffectTickSeconds;
        foreach (SpawnedNpc npc in Content.Npcs)
            if (npc.CurrentHp < npc.MaxHp && npc.IsAlive && !npc.IsRemote && !_combatMobs.ContainsKey(npc.Id) && _pursuits.GetValueOrDefault(npc.Id)?.Foe == null)
                npc.CurrentHp = Math.Min(npc.MaxHp, npc.CurrentHp + Math.Max(1, npc.MaxHp * CombatEngine.RestPercent / 100));
    }

    private void SummonPlayer(CombatMob mob)
    {
        if (_world.Player is not { } player) return;
        player.TeleportTo(new Vector3(mob.X, mob.Y + .05f, mob.Z));
        Combat.SetPlayerPosition(mob.X, mob.Y, mob.Z);
        _trail.Clear();
    }

    private void SpawnMobPet(CombatMob owner, MobPetTemplate pet)
    {
        if (Content.FindNpc(owner.DefId) is not { IsAlive: true } master) return;
        // One step to the side, on ground the owner can also stand on.
        Vector3 side = new Vector3(MathF.Cos(master.Yaw), 0f, -MathF.Sin(master.Yaw)) * 1.5f;
        Vector3 at = At(master);
        float floor = _world.ClosestFloor(at.X + side.X, at.Z + side.Z, at.Y, StepMeters, float.NaN);
        if (!float.IsNaN(floor)) at = new Vector3(at.X + side.X, floor, at.Z + side.Z);
        MakeMobPet(PetPrefix + Guid.NewGuid().ToString("N"), owner, pet, at);
        if (owner.Aggroed) (owner.Holder ?? Combat).Anger(owner.Pet!);
    }

    private SpawnedNpc MakeMobPet(string id, CombatMob owner, MobPetTemplate pet, Vector3 at)
    {
        MobProfile kind = pet.Profile;
        bool warder = pet.Type.StartsWith("BLpet", StringComparison.Ordinal);
        string people = Content.FindNpc(owner.DefId)?.Def.ModelCode ?? "";
        SpawnedNpc npc = Content.AddDebugMob(new NpcDef
        {
            Id = id, Name = owner.Name + (warder ? "'s warder" : "'s pet"), Kind = NpcKind.Mob, IsAttackable = true, ModelCode = warder ? WarderModel(people) : PetModel(pet),
            Level = kind.Level, HeightFeet = pet.Size, MaxHp = pet.Hp, DamageMin = Math.Max(1, kind.ListedMinHit), DamageMax = Math.Max(1, kind.ListedMaxHit),
            AttackDelaySeconds = 3f, RespawnSeconds = float.PositiveInfinity,
            OffsetX = at.X - Content.OriginX, OffsetZ = at.Z - Content.OriginZ, GroundHintY = at.Y,
        });
        PlaceCreated(npc);
        CombatMob mob = _combatMobs[npc.Id];
        mob.Profile = kind;
        mob.AttacksOnSight = false;
        mob.Owner = owner;
        owner.Pet = mob;
        _petTypes[id] = pet.Type;
        return npc;
    }

    /// <summary>The companion of a beastlord depends on their people, as it does for players.</summary>
    internal static string WarderModel(string people) => (people.Length > 1 ? people[..2].ToLowerInvariant() : "") switch
    {
        "ke" => "tig", "tr" => "all", "og" => "bea", _ => "wol",
    };

    private static string PetModel(MobPetTemplate pet) => pet.Race switch
    {
        60 => "ske", 75 => "ele", 120 => "wol", 127 => "ana", _ => "ele",
    };

    /// <summary>A pet fights whoever its owner fights and otherwise stays at its owner's side. True when it needs nothing more this tick.</summary>
    private bool FollowOwner(SpawnedNpc npc, CombatMob mob, float dt)
    {
        CombatMob owner = mob.Owner!;
        if (!owner.IsAlive || Content.FindNpc(owner.DefId) is not { IsAlive: true } master) { Combat.DismissMob(mob); return true; }
        if (owner.Aggroed || mob.Aggroed)
        {
            // They share whoever one of them is after.
            CombatMob busy = owner.Aggroed ? owner : mob, idle = busy == owner ? mob : owner;
            if (!idle.Aggroed) (busy.Holder ?? Combat).Anger(idle);
            return false;
        }
        if (!mob.CanMove || mob.Casting != null) return true;
        Pursuit p = Engage(npc);
        p.Home = At(master);
        if (At(npc).DistanceTo(p.Home) > PetFollowMeters) Chase(npc, p, p.Home, PetFollowMeters, ChaseSpeed, dt, followTrail: false);
        return true;
    }

    private void TickMobPets(float dt)
    {
        foreach (string id in _petCorpses.Keys.ToList())
        {
            if ((_petCorpses[id] -= dt) > 0f) continue;
            _petCorpses.Remove(id);
            _petsGone.Add(id);
        }
        foreach (string id in _petsGone)
        {
            if (Content.FindNpc(id) is not { } npc) continue;
            TakeOut(npc);
            Content.RemoveCreated(npc);
        }
        _petsGone.Clear();
    }

    /// <summary>Clears a creature that was made while playing out of targeting, combat and sight.</summary>
    private void TakeOut(SpawnedNpc npc)
    {
        if (Target == npc) SelectTarget(null);
        if (_combatMobs.Remove(npc.Id, out CombatMob? mob)) Combat.RemoveMob(mob.Id);
        if (_npcToCandidateId.Remove(npc.Id, out int candidate)) _candidateToNpc.Remove(candidate);
        _pursuits.Remove(npc.Id);
        _petTypes.Remove(npc.Id);
        _wounds.Remove(npc.Id);
        Ear?.Removed(npc);
        if (npc.IsAlive && ArenaFight.Flies(npc.Id)) Actors?.FlyAway(npc, struck: false);
        Actors?.RemoveActor(npc.Id);
    }

    internal bool SeesNothingForTest => _blindness is { Visible: true };
    /// <summary>Blindness hides the world and leaves the windows.</summary>
    private void ShowBlindness()
    {
        bool blind = Character.IsBlind && Character.IsAlive;
        if (_blindness == null)
        {
            if (!blind) return;
            var layer = new CanvasLayer { Name = "Blindness", Layer = 1 };
            _blindness = new ColorRect { Color = new Color(0f, 0f, 0f, .97f), MouseFilter = Control.MouseFilterEnum.Ignore };
            _blindness.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            layer.AddChild(_blindness);
            AddChild(layer);
        }
        _blindness.Visible = blind;
    }
}
