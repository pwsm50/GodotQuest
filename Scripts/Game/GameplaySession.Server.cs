using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>What happens in a zone on the server and has to be told to the players in it.</summary>
internal interface IZoneEar
{
    void Acted(SpawnedNpc npc, AvatarAnimState state);
    void Told(Vector3 at, ChatKind kind, string text, float within = 0f);
    void Struck(SpawnedNpc npc, ushort by, int amount, string source);
    void Cast(SpawnedNpc npc, int spell, CastPhase phase);
    /// <summary>A creature's spell takes hold of this one.</summary>
    void Landed(SpawnedNpc npc, string spell);
    /// <param name="damage">What each player did to it. Empty when the kill is worth nothing.</param>
    void Died(SpawnedNpc npc, IReadOnlyDictionary<ushort, int> damage);
    void Removed(SpawnedNpc npc);
    /// <summary>A quest script does something to a player.</summary>
    void Do(ushort to, Deed deed, Action<BinaryWriter> body);
    void Laid(int number, int item, Vector3 at);
    void Lifted(int number);
    /// <summary>A creature holds something else for its quests than before.</summary>
    void Holds(SpawnedNpc npc) { }
    /// <summary>The fight in the Arena has come to its next part.</summary>
    void FightTurned() { }
    void DragonMoved(DragonDeed deed) { }
    void UseDoor(int id, bool open);
    void Dropped(int number, DroppedThing thing);
    void Undropped(int number);
    void HandDropped(ushort to, InventoryItem? what, int copper);
    /// <summary>A quest script changes a spawn condition of another zone.</summary>
    void Order(string zone, int condition, int value) { }
    /// <summary>How high a lift is, from 0 to 1, and whether it moves.</summary>
    (float Height, bool Moves)? LiftAt(int id);
}

// The same creatures as in a player's own game, on a server: no player, no pictures and no windows. Each player in the
// zone is a fighter with an engine of their own, like a test player. docs/online-play.md.
public partial class GameplaySession
{
    /// <summary>A player on the server.</summary>
    internal sealed class Fighter(ushort id, string name, CombatEngine engine)
    {
        internal readonly ushort Id = id;
        internal readonly string Name = name;
        internal readonly CombatEngine Engine = engine;
        internal Vector3 At;
        internal Vector3? LastGround;
        internal readonly object Walk = new Walk();
        internal byte? PetSwings;
        /// <summary>Dead, feigning death or not there yet, by the word of their game.</summary>
        internal bool Lies;
    }

    private readonly Dictionary<ushort, Fighter> _fighters = new();
    private readonly Dictionary<string, Dictionary<ushort, int>> _wounds = new();
    private string? _serverFolder;
    private float _restless;
    /// <summary>Who did most to the creature that is dying right now, or 0.</summary>
    private ushort _slayer;
    private int _turn;

    internal bool IsServer => _serverFolder != null;
    internal IZoneEar? Ear { get; set; }
    internal IReadOnlyDictionary<ushort, Fighter> Fighters => _fighters;
    /// <summary>For the host's command "load": what would show a leak.</summary>
    internal string Tally => $"{_combatMobs.Count} in combat, {_pursuits.Count} pursuits, {_wounds.Count} wounded, {_combatMobs.Values.Sum(m => m.Effects.Count)} effects, "
        + $"{_combatMobs.Values.Sum(m => m.Threat.Keys.Concat(m.PetThreat.Keys).Count(e => e != Combat && _fighters.Values.All(f => f.Engine != e)))} grudges against people who left";

    /// <summary>A zone on the server. Not on the main thread.</summary>
    /// <param name="folder">Where the zone is kept while nobody is there.</param>
    internal static GameplaySession Serve(Node host, WorldSession world, CmdLineOptions opts, string folder)
    {
        var nobody = Sketch("Nobody", RaceId.Human, ClassId.Warrior, GenderId.Male);
        var game = new GameplaySession(host, world, opts, nobody, StartLocationResolver.Get(nobody), false, "") { _serverFolder = folder };
        game._initialized = true;
        game.Character = new CharacterState(nobody);
        game.PopulateZone(new CombatEngine(game.Character, Random.Shared.Next()) { Serves = true });
        game.Combat.Overheard = (mob, text) => game.Ear?.Told(new Vector3(mob.X, mob.Y, mob.Z), ChatKind.Combat, text);
        game.Combat.RaidNoise += (mob, line) => game.Ear?.Told(new Vector3(mob.X, mob.Y, mob.Z), ChatKind.Emote, line, WarnMeters);
        game.Combat.RaidShout += (mob, text) => game.Ear?.Told(new Vector3(mob.X, mob.Y, mob.Z), ChatKind.Shout, $"{mob.Name} shouts, '{text}'");
        game.Combat.OtherHit += game.NoteWound;
        game.Combat.MobKilled += game.OnMobKilledServed;
        game.WireMobActions(game.Combat);
        game.LoadQuests();
        game.LoadDragons();
        if (game.Quests != null) game.FollowQuestCreatures();
        // The first zone save needs all of this. Reading it now, on this thread, keeps the server from standing still then.
        foreach (var npc in game.Content.Npcs) LootTables.InHands(world.ZoneCode, npc);
        new WorldSave { Zone = world.Place, Actors = { ["warm"] = new() } }.Writer(folder);
        return game;
    }

    /// <summary>Brings back the zone as it was left. Its node has to be in the scene.</summary>
    internal void Wake() => RestoreWorld(_serverFolder!, "");
    /// <summary>Corpses that anybody may loot.</summary>
    internal Dictionary<string, Remains> FreeCorpses { get; } = new();

    /// <summary>Something here has gone from hand to hand and is not on the disk yet.</summary>
    internal bool Changed;

    internal void WriteServed()
    {
        Changed = false;
        if (WorldSaveBlocked) return;
        var save = CaptureWorld("");
        save.Free = FreeCorpses.Count > 0 ? FreeCorpses.Values.ToList() : null;
        save.SleptMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        save.Write(_serverFolder!);
        if (_world.Routes is { } routes) _ = Task.Run(routes.Save);
    }

    internal Fighter AddFighter(ushort id, PlayerLook look, Vector3 at)
    {
        var fighter = _fighters[id] = new Fighter(id, look.Name, new CombatEngine(StandIn(look), Combat));
        fighter.Engine.MobDragged += PullTo;
        MoveFighter(fighter, at);
        return fighter;
    }

    /// <summary>Enough of a character to stand for somebody whose own game has the rest.</summary>
    internal static CharacterState StandIn(PlayerLook look)
    {
        var state = new CharacterState(Sketch(look.Name, (RaceId)look.Race, (ClassId)look.Class, (GenderId)look.Gender));
        state.SetLevel(Math.Clamp((int)look.Level, 1, ClassicLeveling.LastLevel));
        return state;
    }

    internal static CharacterState Nobody() => new(Sketch("Nobody", RaceId.Human, ClassId.Warrior, GenderId.Male));

    internal static CharacterDraft Sketch(string name, RaceId race, ClassId cls, GenderId gender)
    {
        var draft = new CharacterDraft { Name = name, Race = race, Class = cls, Gender = gender, Deity = CharacterCreationRules.GetAvailableDeities(race, cls)[0] };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        return draft;
    }

    internal void RemoveFighter(ushort id)
    {
        if (_fighters.Remove(id, out var gone)) gone.Engine.Retire();
        if (Quests != null) Served.Left(id);
    }

    internal void MoveFighter(Fighter fighter, Vector3 at)
    {
        fighter.At = at;
        fighter.Engine.SetPlayerPosition(at.X, at.Y, at.Z);
        // Creatures that cannot go straight walk where the player walked.
        if (fighter.LastGround is { } last && last.DistanceTo(at) < TrailSpacing) return;
        fighter.LastGround = at;
        float floor = _world.ClosestFloor(at.X, at.Z, at.Y, .5f, float.NaN);
        if (float.IsNaN(floor)) return;
        var before = _walk;
        _walk = (Walk)fighter.Walk;
        DropCrumb(at);
        _walk = before;
    }

    /// <summary>The pet of a player, as their game describes it.</summary>
    internal void ShowFighterPet(Fighter fighter, PetLook look)
    {
        var engine = fighter.Engine;
        if (look.Creature != 0) return; // The charm itself has told already.
        if (look.Name == "" || look.Health == 0) { engine.ShowPet(null); return; }
        if (engine.Pet is not { Creature: null } pet || pet.Name != look.Name || pet.Level != look.Level)
        {
            engine.ShowPet(pet = new PetState { Name = look.Name, Level = look.Level, MaxHp = 100 });
            pet.Stand(fighter.At.X, fighter.At.Y, fighter.At.Z);
        }
        pet.Hp = look.Health;
    }

    /// <summary>The name and place of a character's pet, for what is said through it.</summary>
    internal static (string Name, Vector3 At)? VoiceOf(Fighter fighter) => fighter.Engine.Pet is { IsAlive: true } pet ? (pet.Name, new Vector3(pet.X, pet.Y, pet.Z)) : null;

    internal void MoveFighterPet(Fighter fighter, PetMove move)
    {
        if (fighter.Engine.Pet is not { } pet) return;
        pet.Stand(move.X, move.Y, move.Z);
        bool struck = fighter.PetSwings is { } before && before != move.Swings;
        fighter.PetSwings = move.Swings;
        // Everybody sees a charmed creature through the server, so it goes where its master's game has it.
        if (pet.Creature is not { } creature || Content.FindNpc(creature.DefId) is not { IsAlive: true } npc) return;
        npc.Yaw = move.Yaw;
        npc.Swimming = move.Swims;
        Place(npc, new Vector3(move.X, move.Y, move.Z));
        if (struck) Act(npc.Id, AvatarAnimState.Attack);
    }

    /// <summary>Whether a creature can follow its foe's steps. If so they are the trail from here on.</summary>
    private bool FollowWalk(Pursuit p, CombatEngine foe)
    {
        if (!IsServer) return foe == Combat;
        if (_fighters.Values.FirstOrDefault(f => f.Engine == foe) is not { } fighter) return false;
        _walk = (Walk)fighter.Walk;
        if (p.Walk != _walk) (p.Walk, p.Crumb) = (_walk, -1);
        return true;
    }

    private bool SomeoneNear(Vector3 at, float meters)
    {
        bool Near(float x, float z) => MathF.Abs(at.X - x) <= meters && MathF.Abs(at.Z - z) <= meters;
        return IsServer ? _fighters.Values.Any(f => Near(f.At.X, f.At.Z)) : Near(Combat.PlayerX, Combat.PlayerZ);
    }

    internal void TickServer(float dt)
    {
        SettleFactions();
        Content.Viewers = _fighters.Values.Select(f => new System.Numerics.Vector3(f.At.X, f.At.Y, f.At.Z)).ToList();
        Content.Tick(dt);
        // Creatures at rest cast their buffs when somebody is around, so nobody's stand-in goes from player to player.
        if ((_restless -= dt) <= 0f && _fighters.Count > 0)
        {
            _restless = 2f;
            var at = _fighters.Values.ElementAt(_turn++ % _fighters.Count).At;
            Combat.SetPlayerPosition(at.X, at.Y, at.Z);
        }
        SyncMobs(dt);
        TickGuards(dt);
        CarryRiders();
        LandBlows();
        TickMobPets(dt);
        Combat.Tick(dt);
        Combat.TickHeld(dt);
        foreach (var fighter in _fighters.Values) fighter.Engine.WatchCharm();
        TickQuests(dt);
        TickDropped(dt);
        TickFight(dt);
    }

    private void Act(string id, AvatarAnimState state)
    {
        if (!IsServer) Actors.PlayOneShot(id, state);
        else if (Content.FindNpc(id) is { } npc) Ear?.Acted(npc, state);
    }

    // ------------------------------------------------------------------------------------------------ wounds and deaths

    private void NoteWound(CombatEngine engine, CombatMob mob, int amount, string source)
    {
        if (_fighters.Values.FirstOrDefault(f => f.Engine == engine) is not { } fighter || Content.FindNpc(mob.DefId) is not { } npc) return;
        // Nothing counts from before it got away and healed.
        if (mob.PlayerDamage <= amount || !_wounds.TryGetValue(mob.DefId, out var all)) _wounds[mob.DefId] = all = new();
        all[fighter.Id] = all.GetValueOrDefault(fighter.Id) + amount;
        Ear?.Struck(npc, fighter.Id, amount, source);
    }

    private void OnMobKilledServed(CombatMob mob)
    {
        if (Content.FindNpc(mob.DefId) is not { } npc) return;
        _wounds.Remove(mob.DefId, out var damage);
        // Guards and other creatures leave the players nothing of a kill they did not mostly do themselves.
        if (mob.Unearned) damage = null;
        mob.Unearned = false;
        Ear?.Died(npc, damage != null && mob.Owner == null ? damage : new Dictionary<ushort, int>());
        _slayer = mob.Owner == null && damage is { Count: > 0 } ? damage.MaxBy(d => d.Value).Key : (ushort)0;
        Content.NotifyNpcKilled(npc.Id, credited: false);
        _slayer = 0;
        if (mob.Owner != null) _petCorpses[mob.DefId] = PetCorpseSeconds;
    }

    // ------------------------------------------------------------------------------------------------ what the players do

    /// <summary>The creature in combat, which a peaceful one enters when somebody attacks it.</summary>
    internal CombatMob? Challenge(SpawnedNpc npc)
    {
        if (!npc.IsAlive) return null;
        if (!npc.Def.IsAttackable && npc.Def.FactionGroup != 0) Provoke(npc);
        return _combatMobs.GetValueOrDefault(npc.Id) is { IsAlive: true } mob ? mob : null;
    }

    internal CombatMob? MobOf(SpawnedNpc npc) => _combatMobs.GetValueOrDefault(npc.Id);
    internal string PetTypeOf(SpawnedNpc npc) => _petTypes.GetValueOrDefault(npc.Id, "");

    internal void ServeCast(SpawnedNpc npc, CombatMob mob, int number, CastPhase phase)
    {
        if (MobClassDatabase.Spell(number) is not { } spell) return;
        bool gates = phase == CastPhase.Done && mob.Casting == spell && spell.Has(CombatEngine.GateEffect);
        mob.Casting = phase == CastPhase.Begun ? spell : null;
        mob.CastRemaining = spell.CastSeconds;
        if (phase == CastPhase.Begun) Act(npc.Id, AvatarAnimState.Cast);
        if (phase == CastPhase.Begun && !spell.IsBeneficial && !spell.IsSelfOnly) Combat.Reveal(mob);
        if (gates) GateHome(mob);
    }

    internal void ServePet(CombatMob owner, string type)
    {
        if (owner.Pet is not { IsAlive: true } && owner.Owner == null && MobClassDatabase.Pet(type) is { } pet) SpawnMobPet(owner, pet);
    }
}
