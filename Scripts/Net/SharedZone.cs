using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck.Net;

/// <summary>
/// One zone that lives on the server. It runs the creatures and tells every player in the zone what changes, ten times a
/// second. docs/online-play.md.
/// </summary>
internal sealed partial class SharedZone : IZoneEar
{
    private const double TellSeconds = .1;
    private const float HearMeters = 60f;
    /// <summary>After it stops, a creature's place is sent a few more times, because those messages may get lost.</summary>
    private const int Repeats = 3;
    private const int MotionsInOne = 45;

    private sealed class Known
    {
        internal SpawnedNpc Npc = null!;
        internal (int Type, int Level, bool Alive, bool Provoked, float Height, int? Side, bool Bare, CreatureShape Shape, byte Resting) Look;
        internal CreatureVitals Vitals;
        internal long Effects;
        internal Vector3 At;
        internal float Yaw;
        internal int Repeat;
    }

    private readonly Action<ushort, byte[], bool> _send;
    private readonly SubViewport _space;
    private readonly WorldSession _world;
    private readonly GameplaySession _game;
    private readonly List<Known> _known = [];
    private readonly HashSet<ushort> _here = [];
    /// <summary>The test players here, and whose they are.</summary>
    private readonly Dictionary<ushort, ushort> _bots = new();
    private double _tellIn;
    private int _round;
    private bool _striking;
    private readonly DoorBook _doors;
    private readonly RowBook _rowed = new();
    /// <summary>The ship or boat that each player is on.</summary>
    private readonly Dictionary<ushort, byte> _aboard = new();
    private const int MostBodies = 300;
    private readonly Dictionary<string, (ushort Owner, SharedBody Body)> _bodies = new();

    /// <summary>The zone's code, or the name of the private copy.</summary>
    internal string Zone => _world.Place;
    internal int Creatures => _game.Content.Npcs.Count(n => n.IsAlive);
    /// <summary>What there is of everything, to see whether something piles up.</summary>
    internal string Tally => $"{_here.Count} players, {Creatures} of {_game.Content.Npcs.Count} creatures alive, {_known.Count} numbers given, {_bodies.Count + _game.FreeCorpses.Count} corpses, {_game.Dropped.Count} things dropped; {_game.Tally}";
    /// <summary>Everyone a player is grouped with, and the player.</summary>
    internal Func<ushort, IReadOnlyCollection<ushort>> Allies = id => [id];
    /// <summary>Who of those present gets the loot, by what each did.</summary>
    internal Func<IReadOnlyDictionary<ushort, int>, IReadOnlyCollection<ushort>, ushort> Looter = (damage, here) => damage.Where(d => here.Contains(d.Key)).OrderByDescending(d => d.Value).Select(d => d.Key).FirstOrDefault();
    /// <summary>Tells another zone that is awake what a script here did to it.</summary>
    internal Action<string, int, int> Orders = (_, _, _) => { };
    public void Order(string zone, int condition, int value) => Orders(zone, condition, value);
    internal void Obey(int condition, int value) => _game.Obey(condition, value);
    /// <summary>Seconds since the last player left.</summary>
    internal double Empty { get; private set; }
    /// <summary>The corpses of other players that lie here.</summary>
    internal Func<ushort, IReadOnlyCollection<SharedBody>> Graves { get; set; } = _ => [];

    private SharedZone(SubViewport space, WorldSession world, GameplaySession game, Action<ushort, byte[], bool> send)
    {
        (_space, _world, _game, _send) = (space, world, game, send);
        game.Ear = this;
        game.Foretold += (stir, omen) => All(Msg.Omen, w => { w.Write(stir); w.Write((byte)omen); });
        _doors = new DoorBook(ZoneDoorData.Load(world.ZoneCode));
        _doors.Changed += (id, open) => All(Msg.Doors, w => WriteDoors(w, [(id, open, 0f)]));
        _rowed.Changed += (boat, but) => All(Msg.Rowed, w => RowBook.Write(w, false, [_rowed.At(boat)]), but: but);
    }

    /// <summary>Loads a zone. Main thread, though most of the work happens on others.</summary>
    internal static async Task<SharedZone> OpenAsync(Node host, CmdLineOptions opts, string cacheRoot, string assetsRoot, string zone, string folder, Action<ushort, byte[], bool> send)
    {
        var world = await WorldSession.BuildShellAsync(cacheRoot, assetsRoot, zone, Path.Combine(Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(folder))!, "routes"));
        var game = await EngineWork.Run(() => GameplaySession.Serve(host, world, opts, folder));
        // Every zone has a physics space of its own, and none of them is ever drawn.
        var space = new SubViewport { Name = "Zone_" + zone, OwnWorld3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled, Size = new Vector2I(2, 2) };
        host.AddChild(space);
        space.AddChild(world.WorldRoot);
        game.SetProcess(false);
        world.WorldRoot.AddChild(game);
        game.Wake();
        return new SharedZone(space, world, game, send);
    }

    /// <summary>For the checks.</summary>
    internal GameplaySession Game => _game;

    /// <summary>How much of a blow counts, by who struck which creature, what it has left, from where, how hard, with a weapon, and whether it was a pet. docs/reference/anti-cheat.md.</summary>
    internal Func<ushort, SpawnedNpc, int, Vector3, int, bool, bool, int> Judge = (_, _, _, _, amount, _, _) => amount;
    internal Action<ushort, SpawnedNpc, ActiveEffect> JudgeEffect = (_, _, _) => { };
    /// <summary>Somebody has honestly come by something: a creature's experience and loot, goods of a merchant, a stolen purse.</summary>
    internal Action<SpawnedNpc, IReadOnlyCollection<ushort>, ushort, IReadOnlyList<int>, LootRoll> Credit = (_, _, _, _, _) => { };
    /// <summary>
    /// A raid that bids for its loot: takes what a creature leaves and returns what of it lies there for everybody. Null when the loot is somebody's as usual.
    /// Gets who shares the kill, whose loot it would be, all of it, what is mythical by number, and who took part in the fight. docs/reference/dkp.md.
    /// </summary>
    internal Func<SpawnedNpc, IReadOnlyCollection<ushort>, ushort, LootRoll, IReadOnlyList<int>, IReadOnlyCollection<ushort>, List<InventoryItem>?> Auction = (_, _, _, _, _, _) => null;
    internal Action<ushort, string, int> Bought = (_, _, _) => { };
    internal Action<ushort, int, string> Stole = (_, _, _) => { };

    /// <summary>Whether the host lets a player use the debug tools.</summary>
    internal Func<ushort, bool> MayDebug = _ => false;

    /// <summary>Whether the staff keeps a player apart: hidden or frozen. Creatures leave them alone.</summary>
    internal Func<ushort, bool> IsApart = _ => false;

    /// <summary>A player has died here, by the word of their game.</summary>
    internal void Fell(ushort id) { if (_game.Fighters.TryGetValue(id, out var fighter)) fighter.Engine.FeedBosses(); }

    internal void StandApart(ushort id)
    {
        if (_game.Fighters.TryGetValue(id, out var fighter)) fighter.Engine.GoAway(fighter.Lies || IsApart(id));
    }

    /// <summary>A game master ends a creature. Nobody gets anything for it. Returns its name, or nothing, and what to say.</summary>
    internal (string Name, string Answer) Slay(ushort number)
    {
        if (number > _known.Count || _known[number - 1].Npc is not { IsAlive: true } npc || _game.Content.FindNpc(npc.Id) != npc || _game.MobOf(npc) is not { IsAlive: true } mob) return ("", "That creature is gone.");
        if (!npc.Def.IsAttackable) return ("", $"{npc.Name} is no creature to fight.");
        // Everybody there would be locked out of the raid, and nobody would have the loot.
        if (npc.Def.IsRaidBoss) return ("", $"{npc.Name} is a raid boss, which nobody ends this way.");
        _game.Combat.DismissMob(mob);
        return (npc.Name, $"{npc.Name} is dead. There is no loot and no experience for it.");
    }

    private QuestVisitor Visitor(ushort id, BinaryReader r)
    {
        var visitor = QuestVisitor.Read(r);
        visitor.Debug &= MayDebug(id);
        return visitor;
    }

    /// <summary>A private copy that players are locked to and will come back to.</summary>
    internal bool Kept { get; set; }

    /// <summary>Seconds since the zone was last put on the disk.</summary>
    internal double Unsaved { get; private set; }

    /// <summary>Puts the zone on the disk. If that fails, it is tried again soon, because a full disk must not end the zone.</summary>
    internal void Save()
    {
        Unsaved = 0;
        // A private copy in which no boss has fallen ends with the server.
        if (_world.Copy != null && !Kept) { _game.Changed = false; return; }
        try { _game.WriteServed(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            GD.PushError($"{Zone} could not be saved: {ex.Message}");
            _game.Changed = false;
            _shelfIn = RetrySeconds;
        }
    }

    private const double RetrySeconds = 10;

    private const double ShelfSeconds = 1;
    private double _shelfIn;

    /// <summary>After something here has gone from hand to hand. Merchants and deaths can wait a moment, because they often come in a row.</summary>
    internal void SaveChanged(double dt)
    {
        Unsaved += dt;
        if (_shelfIn > 0 && (_shelfIn -= dt) <= 0) _game.Changed = true;
        if (_game.Changed) Save();
    }

    internal void Close()
    {
        Save();
        _space.QueueFree();
    }

    /// <summary>Ends it without saving, because something went wrong in it.</summary>
    internal void Drop() => _space.QueueFree();

    // ------------------------------------------------------------------------------------------------ players

    /// <summary>Somebody here has a new level.</summary>
    internal void Grown(ushort id, int level)
    {
        if (_game.Fighters.GetValueOrDefault(id)?.Engine.Player is { } body && body.Level != level) body.SetLevel(Math.Clamp(level, 1, ClassicLeveling.LastLevel));
    }

    internal void Join(ushort id, PlayerLook look, PlayerMove at)
    {
        Empty = 0;
        _game.AddFighter(id, look, new Vector3(at.X, at.Y, at.Z));
        StandApart(id);
        Notice();
        _here.Add(id);
        Send(id, Msg.Creatures, w =>
        {
            w.Write(true);
            var all = _known.Where(k => k.Npc.Number != 0).ToList();
            w.Write((ushort)all.Count);
            foreach (var k in all) StateOf(k).Write(w);
        });
        var bodies = Graves(id).Concat(_bodies.Values.Select(b => b.Body)).Concat(_game.FreeCorpses.Values.Select(FreeBody)).ToList();
        if (bodies.Count > 0) Send(id, Msg.Bodies, w => WriteBodies(w, bodies));
        if (_doors.Moved.ToArray() is { Length: > 0 } moved) Send(id, Msg.Doors, w => WriteDoors(w, moved));
        Send(id, Msg.Rowed, w => RowBook.Write(w, true, _rowed.Away.ToArray()));
        if (_game.DragonFight != null) Send(id, Msg.Egg, _game.WriteFight);
        if (_game.Things is { Count: > 0 } things) Send(id, Msg.Things, w => WriteThings(w, things));
        if (_game.Dropped.Count > 0) TellDropped(w => Send(id, Msg.Dropped, w), _game.Dropped);
        foreach (var npc in _known.Select(k => k.Npc).Where(n => n.Number != 0 && n.IsAlive))
        {
            var (copper, items) = npc.Stolen;
            if (copper > 0) Send(id, Msg.Stolen, w => WriteTheft(w, npc, 0, copper, ""));
            foreach (string item in items) Send(id, Msg.Stolen, w => WriteTheft(w, npc, 0, 0, item));
            if (npc.Gifts.Count > 0) Send(id, Msg.PetGift, w => WriteGift(w, npc.Number, 0, "", npc.Gifts));
            if (npc.Holding.Count > 0) Send(id, Msg.Holding, w => WriteHolding(w, npc));
        }
        foreach (var k in _known.Where(k => k.Effects != 0)) Send(id, Msg.Effects, w => WriteEffects(w, k));
    }

    /// <summary>A test player is a fighter like everyone, but their keeper's game already knows the zone.</summary>
    internal void JoinBot(ushort id, ushort keeper, PlayerLook look, PlayerMove at)
    {
        _bots[id] = keeper;
        _game.AddFighter(id, look, new Vector3(at.X, at.Y, at.Z));
    }

    internal void Part(ushort id)
    {
        _here.Remove(id);
        _shoppers.Remove(id);
        _bots.Remove(id);
        _aboard.Remove(id);
        _rowed.LetGo(id);
        _game.RemoveFighter(id);
        // What was on them goes with their owner.
        foreach (string body in _bodies.Where(b => b.Value.Owner == id).Select(b => b.Key).ToList()) Bury(body);
    }

    internal void Move(ushort id, PlayerMove at)
    {
        _aboard[id] = at.Boat;
        if (!_game.Fighters.TryGetValue(id, out var fighter)) return;
        fighter.Engine.PlayerSitting = at.State == (byte)AvatarAnimState.Sit;
        _game.MoveFighter(fighter, new Vector3(at.X, at.Y, at.Z));
    }

    /// <summary>Their pet, so that creatures can go for it. Servants only strike, and nothing strikes back at them.</summary>
    internal void ShowPet(ushort id, byte slot, PetLook look)
    {
        if (slot != 0 || !_game.Fighters.TryGetValue(id, out var fighter)) return;
        _game.ShowFighterPet(fighter, look);
    }

    internal (string Name, Vector3 At)? VoiceOf(ushort id) => _game.Fighters.TryGetValue(id, out var fighter) ? GameplaySession.VoiceOf(fighter) : null;

    internal void MovePets(ushort id, IReadOnlyList<PetMove> moves)
    {
        if (!_game.Fighters.TryGetValue(id, out var fighter)) return;
        foreach (var move in moves) if (move.Slot == 0) _game.MoveFighterPet(fighter, move);
    }

    internal void Handle(ushort id, Msg kind, BinaryReader r)
    {
        if (!_game.Fighters.TryGetValue(id, out var fighter)) return;
        var engine = fighter.Engine;
        if (kind == Msg.Standing) { fighter.Lies = !r.ReadBoolean(); StandApart(id); return; }
        if (kind is Msg.Body or Msg.BodyGone or Msg.ClaimBody) { HandleBody(id, kind, r); return; }
        if (kind is >= Msg.QuestEnter and <= Msg.PickThing) { HandleQuest(id, kind, r); return; }
        if (kind == Msg.UseDoor)
        {
            int door = r.ReadInt32();
            if (r.ReadBoolean()) _doors.OpenFor(door);
            else _doors.Use(door);
            return;
        }
        if (kind == Msg.Row)
        {
            var (what, boat) = RowBook.ReadDeed(r);
            if (boat.Boat >= Sailings.SmallBoats(Zone).Length) return;
            // Whoever is refused hears who has the boat.
            if (!_rowed.Do(id, what, boat)) Send(id, Msg.Rowed, w => RowBook.Write(w, false, [_rowed.At(boat.Boat)]));
            return;
        }
        if (kind == Msg.Egg)
        {
            var beaten = ArenaFight.Both.Select(_ => r.ReadBoolean()).ToArray();
            if (_game.EggTouched(id, beaten, r.ReadBoolean() && MayDebug(id)) is { } no) Send(id, Msg.Told, w => { w.Write((byte)ChatKind.System); w.Write(no); });
            return;
        }
        if (kind == Msg.Proven) { _game.HearProven(id, r.ReadBoolean()); return; }
        if (kind == Msg.Repop)
        {
            string answer = MayDebug(id) ? _game.Repopulate() : "The host has not given you the debug tools.";
            Send(id, Msg.Told, w => { w.Write((byte)ChatKind.System); w.Write(answer); });
            return;
        }
        if (kind == Msg.LayDown) { var at = new Vector3(r.ReadFinite(), r.ReadFinite(), r.ReadFinite()); var (what, copper) = GameplaySession.ReadDropped(r); _game.LayServed(id, at, what, copper); return; }
        if (kind == Msg.TakeDropped) { _game.TakeServed(id, r.ReadInt32()); return; }
        ushort number = r.ReadUInt16();
        if (number == 0 || number > _known.Count) return;
        var npc = _known[number - 1].Npc;
        if (kind is >= Msg.ShopOpen and <= Msg.ShopGive) { HandleShop(id, npc, fighter.At, kind, r); return; }
        if (kind == Msg.PetGift)
        {
            // The charm may have ended on the way here.
            string gift = r.ReadShort(100);
            if (ItemDatabase.Get(gift) is not { } item) return;
            if (_game.MobOf(npc) is not { } servant || !engine.HasCharmed(servant) || engine.WhyNotGive(item) != null) { Send(id, Msg.PetGift, w => WriteGift(w, 0, id, gift, [])); return; }
            npc.Gifts.Add(gift);
            All(Msg.PetGift, w => WriteGift(w, number, id, gift, npc.Gifts));
            return;
        }
        if (kind == Msg.Steal)
        {
            // Taking a purse is no attack, so it does not make a peaceful person fight.
            if (_game.Content.FindNpc(npc.Id) != npc || !npc.IsAlive) return;
            var (copper, item) = npc.Rob(_game.LeftOn(npc), r.ReadInt32(), r.ReadShort(100));
            Stole(id, copper, item);
            All(Msg.Stolen, w => WriteTheft(w, npc, id, copper, item));
            return;
        }
        if (_game.Content.FindNpc(npc.Id) != npc || _game.Challenge(npc) is not { } mob) return;
        bool holds = mob.Holder == engine;
        switch (kind)
        {
            case Msg.Hit:
                int amount = Math.Clamp(r.ReadInt32(), 0, 1_000_000);
                bool melee = r.ReadBoolean(), pet = r.ReadBoolean(), jolts = r.ReadBoolean();
                string source = r.ReadSource();
                if (amount > 0 && (amount = Judge(id, npc, mob.Hp, fighter.At, amount, melee, pet)) == 0) break;
                TakesPart(id, npc);
                _striking = true;
                engine.Struck(mob, amount, melee, pet, jolts, source);
                _striking = false;
                break;
            case Msg.Anger: TakesPart(id, npc); engine.Angered(mob, Math.Clamp(r.ReadFinite(), -100_000, 100_000), r.ReadBoolean()); break;
            case Msg.Taunt: engine.Taunted(mob, r.ReadBoolean()); break;
            case Msg.Evade: engine.Evaded(mob, Math.Clamp(r.ReadFinite(), 0, 100_000)); break;
            case Msg.Forget:
                if (r.ReadBoolean()) engine.LosePetHate(mob);
                else engine.Forget(mob);
                break;
            case Msg.Wound: engine.Wounded(mob, r.ReadInt32()); break;
            case Msg.Uncharm:
                if (engine.HasCharmed(mob)) engine.Uncharm(mob);
                break;
            case Msg.Enchant:
                bool own = r.ReadBoolean();
                if (own && !holds) break;
                var effect = ReadEffect(r);
                JudgeEffect(id, npc, effect);
                engine.Enchanted(mob, effect, own);
                break;
            case Msg.Dispel: CombatEngine.Dispelled(mob, r.ReadShort(200)); break;
            case Msg.Heal: CombatEngine.Healed(mob, r.ReadInt32()); break;
            case Msg.Drain: CombatEngine.Drained(mob, r.ReadInt32()); break;
            case Msg.Banish: engine.Banish(mob); break;
            case Msg.Drag: engine.Drag(mob); break;
            case Msg.Push: _game.PushBack(mob, engine); break;
            case Msg.Swing:
                if (!holds) break;
                engine.Reveal(mob);
                All(Msg.Acted, w => { w.Write(number); w.Write((byte)AvatarAnimState.Attack); }, but: id);
                break;
            case Msg.CastPhase:
                int spell = r.ReadInt32();
                var phase = (CastPhase)r.ReadByte();
                var area = AreaCast.Read(r);
                if (!holds || !Enum.IsDefined(phase)) break;
                _game.ServeCast(npc, mob, spell, phase);
                All(Msg.Cast, w => { w.Write(number); w.Write(spell); w.Write((byte)phase); AreaCast.Write(w, area); }, but: id);
                break;
            case Msg.CallPet:
                if (holds) _game.ServePet(mob, r.ReadShort());
                break;
        }
    }

    /// <param name="number">The creature that has it now, or 0 when it goes back to the giver.</param>
    /// <param name="by">Who gave it, or 0 for somebody earlier.</param>
    /// <param name="all">Everything the creature was given.</param>
    private static void WriteGift(BinaryWriter w, ushort number, ushort by, string item, List<string> all)
    {
        w.Write(number); w.Write(by); w.Write(item); w.Write((byte)all.Count);
        foreach (string one in all) w.Write(one);
    }

    private static void WriteTheft(BinaryWriter w, SpawnedNpc npc, ushort by, int copper, string item)
    {
        w.Write(npc.Number); w.Write(by); w.Write(copper); w.Write(item);
    }

    internal static readonly JsonSerializerOptions EffectFormat = new() { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault, IgnoreReadOnlyProperties = true };

    internal static ActiveEffect ReadEffect(BinaryReader r)
    {
        try { return Sound(JsonSerializer.Deserialize<ActiveEffect>(r.ReadShort(4000), EffectFormat) ?? throw new InvalidDataException("An effect is empty.")); }
        catch (JsonException ex) { throw new InvalidDataException("An effect makes no sense: " + ex.Message); }
    }

    private static readonly System.Reflection.PropertyInfo[] EffectNumbers = [.. typeof(ActiveEffect).GetProperties().Where(p => p.CanWrite && (p.PropertyType == typeof(int) || p.PropertyType == typeof(float)))];

    /// <summary>A changed game may send nothing where the rules expect something, and numbers whose opposite does not exist.</summary>
    private static ActiveEffect Sound(ActiveEffect effect)
    {
        const int most = 10_000_000;
        (effect.Id, effect.Name, effect.Source, effect.IconGlyph) = (effect.Id ?? "", effect.Name ?? "", effect.Source ?? "", effect.IconGlyph ?? "");
        (effect.StatModifiers, effect.ResistModifiers) = (effect.StatModifiers ?? new(), effect.ResistModifiers ?? new(StringComparer.OrdinalIgnoreCase));
        foreach (var number in EffectNumbers)
            switch (number.GetValue(effect))
            {
                case int whole and (> most or < -most): number.SetValue(effect, Math.Clamp(whole, -most, most)); break;
                case float part when !(MathF.Abs(part) <= most): number.SetValue(effect, float.IsNaN(part) ? 0f : Math.Clamp(part, -most, most)); break;
            }
        foreach (var stat in effect.StatModifiers.Where(s => Math.Abs((long)s.Value) > most).ToList()) effect.StatModifiers[stat.Key] = 0;
        foreach (var resist in effect.ResistModifiers.Where(s => Math.Abs((long)s.Value) > most).ToList()) effect.ResistModifiers[resist.Key] = 0;
        if (effect.BiteIn is { } bite && !(bite is >= 0 and <= most)) effect.BiteIn = 0;
        return effect;
    }

    internal static void WriteEffect(BinaryWriter w, ActiveEffect effect) => w.Write(JsonSerializer.Serialize(effect, EffectFormat));

    // ------------------------------------------------------------------------------------------------ time

    internal void Tick(double delta)
    {
        if (_here.Count == 0) Empty += delta;
        float dt = (float)Math.Min(delta, .25);
        if (dt <= 0f) return;
        _game.TickServer(dt);
        _doors.Tick(dt);
        _rowed.Tick(dt, boat => _aboard.ContainsValue(GameplaySession.NumberOfSmall(boat)));
        _age += delta;
        if ((_watchIn -= delta) <= 0) { _watchIn = 1; WatchFights(); }
        _tellIn -= delta;
        if (_tellIn > 0) return;
        _tellIn = TellSeconds;
        Notice();
    }

    /// <summary>Looks at every creature and tells the players what is different from last time.</summary>
    private void Notice()
    {
        foreach (var npc in _game.Content.Npcs)
        {
            if (npc.Number != 0) continue;
            // Nothing is known of it yet, so it counts as changed below.
            var known = new Known { Npc = npc, Look = (-1, 0, false, false, 0, null, false, default, 0) };
            if (_spare.TryPeek(out var spare) && spare.From <= _age)
            {
                _spare.Dequeue();
                npc.Number = spare.Number;
                _known[spare.Number - 1] = known;
                continue;
            }
            if (_known.Count >= ushort.MaxValue - 1) break;
            npc.Number = (ushort)(_known.Count + 1);
            _known.Add(known);
        }
        var fresh = new List<Known>();
        var vital = new List<Known>();
        var moved = new List<Known>();
        _round++;
        for (int i = 0; i < _known.Count; i++)
        {
            var k = _known[i];
            var npc = k.Npc;
            if (npc.Number == 0) continue;
            var look = (npc.Def.OccupantType, npc.Def.Level, npc.IsAlive, npc.Def.Provoked, npc.Def.HeightFeet, npc.Def.Allegiance, npc.LootSeed == SpawnedNpc.NoLoot, npc.Def.Shape, RestOf(npc));
            var vitals = VitalsOf(npc);
            var at = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
            if (look != k.Look)
            {
                (k.Look, k.Vitals, k.At, k.Yaw, k.Repeat) = (look, vitals, at, npc.Yaw, 0);
                fresh.Add(k);
                Enchantments(k);
                continue;
            }
            if (!npc.IsAlive) continue;
            if (vitals != k.Vitals) { k.Vitals = vitals; vital.Add(k); }
            Enchantments(k);
            if (at.DistanceSquaredTo(k.At) > .0004f || MathF.Abs(Mathf.AngleDifference(npc.Yaw, k.Yaw)) > .03f) (k.At, k.Yaw, k.Repeat) = (at, npc.Yaw, Repeats);
            // Everyone who stands still is mentioned every few seconds, in case something was lost.
            else if (k.Repeat > 0) k.Repeat--;
            else if ((_round + i) % 50 != 0) continue;
            moved.Add(k);
        }
        if (_here.Count == 0) return;
        if (fresh.Count > 0) All(Msg.Creatures, w =>
        {
            w.Write(false);
            w.Write((ushort)fresh.Count);
            foreach (var k in fresh) StateOf(k).Write(w);
        });
        if (vital.Count > 0) All(Msg.Vitals, w =>
        {
            w.Write((ushort)vital.Count);
            foreach (var k in vital) { w.Write(k.Npc.Number); k.Vitals.Write(w); }
        });
        // Small enough for one packet each, so that a lost one costs little.
        foreach (var part in moved.Chunk(MotionsInOne)) All(Msg.Motions, w =>
        {
            w.Write((uint)Time.GetTicksMsec());
            w.Write((byte)part.Length);
            foreach (var k in part)
            {
                w.Write(k.Npc.Number);
                w.Write(k.At.X); w.Write(k.At.Y); w.Write(k.At.Z);
                w.Write((Half)k.Yaw);
                w.Write(k.Npc.Swimming);
            }
        }, steady: false);
    }

    private CreatureVitals VitalsOf(SpawnedNpc npc)
    {
        if (!npc.IsAlive) return default;
        if (_game.MobOf(npc) is not { } mob) return new(npc.CurrentHp, npc.MaxHp, 0, false, false, false);
        return new(Math.Max(1, mob.Hp), mob.MaxHp, mob.Aggroed ? IdOf(mob.Holder) : (ushort)0, mob.Fleeing, mob.Cornered, mob.IsShielded, mob.Aggroed && mob.AggroPet, mob.Astray, mob.Mana);
    }

    private ushort IdOf(CombatEngine? engine)
    {
        foreach (var f in _game.Fighters.Values) if (f.Engine == engine) return f.Id;
        return 0;
    }

    private static byte RestOf(SpawnedNpc npc) => npc.Busy ? (byte)0 : (byte)npc.Rest;

    private CreatureState StateOf(Known k)
    {
        var npc = k.Npc;
        ushort owner = _game.MobOf(npc)?.Owner is { } master && _game.Content.FindNpc(master.DefId) is { } found ? found.Number : (ushort)0;
        return new(npc.Number, npc.Id, npc.Def.OccupantType, (byte)Math.Clamp(npc.Def.Level, 1, 255), npc.IsAlive && npc.Number != 0, npc.Def.Provoked, VitalsOf(npc),
            npc.WorldX, npc.WorldY, npc.WorldZ, npc.Yaw, _game.PetTypeOf(npc), owner, npc.Def.HeightFeet, npc.Def.Allegiance ?? -1, npc.LootSeed, npc.Def.Shape, RestOf(npc), _game.MobOf(npc) is { Aggroed: true } mob ? mob.FightSeconds : 0f);
    }

    /// <summary>Tells everyone about a creature's effects when others came, went or were renewed.</summary>
    private void Enchantments(Known k)
    {
        long sum = 0;
        if (k.Npc.IsAlive && _game.MobOf(k.Npc) is { Effects.Count: > 0 } mob)
            foreach (var e in mob.Effects)
                // When it will end stays the same while it runs, and changes when it is cast again.
                sum = sum * 31 + HashCode.Combine(e.Id, e.Caster, e.Rune) + (e.DurationSeconds > 0 ? (long)Math.Round((Time.GetTicksMsec() / 1000.0 + e.RemainingSeconds) / 3) : 1);
        if (sum == k.Effects) return;
        k.Effects = sum;
        if (_here.Count > 0) All(Msg.Effects, w => WriteEffects(w, k));
    }

    private void WriteEffects(BinaryWriter w, Known k)
    {
        w.Write(k.Npc.Number);
        var effects = k.Npc.IsAlive && _game.MobOf(k.Npc) is { } mob ? mob.Effects.Take(255).ToList() : [];
        w.Write((byte)effects.Count);
        foreach (var e in effects)
        {
            w.Write(IdOf(e.Caster));
            WriteEffect(w, e);
        }
    }

    // ------------------------------------------------------------------------------------------------ corpses

    private static SharedBody FreeBody(Remains what) => new() { What = what, Free = true };

    private static void WriteBodies(BinaryWriter w, IReadOnlyCollection<SharedBody> bodies)
    {
        w.Write((ushort)bodies.Count);
        foreach (var body in bodies) body.Write(w);
    }

    private void HandleBody(ushort id, Msg kind, BinaryReader r)
    {
        if (kind == Msg.Body)
        {
            var body = SharedBody.Read(r);
            string name = body.What.Id;
            if (_game.FreeCorpses.ContainsKey(name) || _bodies.TryGetValue(name, out var known) && known.Owner != id) return;
            if (body.Free)
            {
                if (Relic.LiesOn(body.What)) Relic.Strip(body.What, item => !LetsGo(id, item, name));
                _bodies.Remove(name);
                _game.FreeCorpses[name] = body.What;
                _game.Changed = true;
                // The oldest rot away.
                if (_game.FreeCorpses.Count > MostBodies && _game.FreeCorpses.FirstOrDefault(c => !Relic.LiesOn(c.Value)).Key is { } oldest) Bury(oldest);
                All(Msg.Bodies, w => WriteBodies(w, [body]));
                return;
            }
            if (_bodies.Count >= MostBodies) return;
            body.What.Drops = [];
            body.What.Copper = 0;
            _bodies[name] = (id, body);
            All(Msg.Bodies, w => WriteBodies(w, [body]), but: id);
            return;
        }
        string wanted = r.ReadShort();
        if (kind == Msg.BodyGone)
        {
            if (_bodies.TryGetValue(wanted, out var own) && own.Owner == id) Bury(wanted);
        }
        else if (_game.FreeCorpses.Remove(wanted, out var what))
        {
            _game.Changed = true;
            if (Relic.LiesOn(what) && WhyNotLoot(id, wanted) is { } no)
            {
                // The rest is theirs. What they may not have stays behind for the others.
                Send(id, Msg.Told, w => { w.Write((byte)ChatKind.System); w.Write(no); });
                var mythical = what.Drops.Where(d => Relic.Is(d.Id)).ToList();
                what.Drops.RemoveAll(mythical.Contains);
                var kept = what.Bare();
                (kept.Id, kept.Drops) = (what.Drops.Count == 0 && what.Copper == 0 ? wanted : Guid.NewGuid().ToString("N"), mythical);
                _game.FreeCorpses[kept.Id] = kept;
                if (kept.Id == wanted) return;
                Moved(wanted, kept.Id);
                All(Msg.Bodies, w => WriteBodies(w, [FreeBody(kept)]));
            }
            Send(id, Msg.Granted, FreeBody(what).Write);
            var shown = new SharedBody { What = what.Bare() };
            _bodies[wanted] = (id, shown);
            All(Msg.Bodies, w => WriteBodies(w, [shown]), but: id);
        }
    }

    private void Bury(string id)
    {
        if (_bodies.Remove(id) | _game.FreeCorpses.Remove(id)) All(Msg.Bereft, w => w.Write(id));
    }

    private static void WriteDoors(BinaryWriter w, (int Id, bool Open, float Since)[] doors)
    {
        w.Write((ushort)doors.Length);
        foreach (var (id, open, since) in doors) { w.Write(id); w.Write(open); w.Write(since); }
    }

    // ------------------------------------------------------------------------------------------------ quests

    private const int MostHanded = 8;

    private void HandleQuest(ushort id, Msg kind, BinaryReader r)
    {
        SpawnedNpc? Npc() => r.ReadUInt16() is > 0 and var n && n <= _known.Count && _known[n - 1].Npc is var npc && _game.Content.FindNpc(npc.Id) == npc ? npc : null;
        // The whole answer goes out as one, so that nobody has the reward and the thing they gave for it.
        _answers = id;
        try { HearQuest(id, kind, r, Npc); }
        finally
        {
            _answers = 0;
            if (_answer.Count > 0) _send(id, Wire.Bundle(Msg.Deeds, _answer), true);
            _answer.Clear();
        }
    }

    private ushort _answers;
    private readonly List<byte[]> _answer = [];

    private void HearQuest(ushort id, Msg kind, BinaryReader r, Func<SpawnedNpc?> Npc)
    {
        switch (kind)
        {
            case Msg.QuestEnter: _game.QuestEnter(id, Visitor(id, r)); break;
            case Msg.QuestSay: _game.QuestSay(id, Npc(), r.ReadShort(Wire.MaxChat), Visitor(id, r)); break;
            case Msg.QuestTrade:
                var to = Npc();
                int count = r.ReadByte();
                if (count > MostHanded) throw new InvalidDataException("That is too much for one trade.");
                var items = Enumerable.Range(0, count).Select(_ => (Item: r.ReadInt32(), Used: r.ReadInt32())).ToList();
                _game.QuestTrade(id, to, items.Select(i => i.Item).ToList(), Math.Max(0, r.ReadInt32()), Visitor(id, r), items);
                break;
            case Msg.QuestDoor: _game.QuestDoor(id, r.ReadInt32(), Visitor(id, r)); break;
            case Msg.QuestLeave: _game.QuestLeave(id, r.ReadInt32(), Visitor(id, r)); break;
            case Msg.QuestSlain: _game.QuestSlain(id, Npc(), Visitor(id, r)); break;
            case Msg.QuestHear: _game.QuestHear(id, r.ReadShort(Wire.MaxChat), Visitor(id, r)); break;
            case Msg.PickThing: _game.PickThing(id, r.ReadInt32()); break;
        }
    }

    private static void WriteThings(BinaryWriter w, IReadOnlyList<(int Number, int Item, Vector3 At)> things)
    {
        w.Write((ushort)things.Count);
        foreach (var (number, item, at) in things) { w.Write(number); w.Write(item); w.Write(at.X); w.Write(at.Y); w.Write(at.Z); }
    }

    public void Do(ushort to, Deed deed, Action<BinaryWriter> body)
    {
        if (!_here.Contains(to)) return;
        byte[] data = Wire.Pack(Msg.Deed, w => { w.Write((byte)deed); body(w); });
        if (_answers == to) _answer.Add(data);
        else _send(to, data, true);
    }

    private static void TellDropped(Action<Action<BinaryWriter>> tell, IReadOnlyCollection<KeyValuePair<int, DroppedThing>> things)
        => tell(w => { w.Write((byte)DropNews.Lies); GameplaySession.WriteDropped(w, things); });
    public void Dropped(int number, DroppedThing thing) => TellDropped(w => All(Msg.Dropped, w), [new(number, thing)]);
    public void Undropped(int number) => All(Msg.Dropped, w => { w.Write((byte)DropNews.Gone); w.Write(number); });
    public void HandDropped(ushort to, InventoryItem? what, int copper) => Send(to, Msg.Dropped, w => { w.Write((byte)DropNews.Yours); GameplaySession.WriteDropped(w, what, copper); });

    public void Holds(SpawnedNpc npc) { if (npc.Number != 0) All(Msg.Holding, w => WriteHolding(w, npc)); }
    private static void WriteHolding(BinaryWriter w, SpawnedNpc npc)
    {
        var items = npc.Holding.Take(byte.MaxValue).ToList();
        w.Write(npc.Number);
        w.Write((byte)items.Count);
        foreach (int item in items) w.Write(item);
    }

    public void DragonMoved(DragonDeed deed) => All(Msg.DragonMoves, deed.Write);
    public void FightTurned() => All(Msg.Egg, _game.WriteFight);
    public void Laid(int number, int item, Vector3 at) => All(Msg.Things, w => WriteThings(w, [(number, item, at)]));
    public void Lifted(int number) => All(Msg.ThingGone, w => w.Write(number));

    public void UseDoor(int id, bool open)
    {
        _doors.Force(id, open);
    }

    public (float Height, bool Moves)? LiftAt(int id) => _doors.LiftAt(id);

    // ------------------------------------------------------------------------------------------------ what the creatures do

    private void Send(ushort to, Msg kind, Action<BinaryWriter> body) => _send(to, Wire.Pack(kind, body), true);

    private void All(Msg kind, Action<BinaryWriter> body, bool steady = true, ushort but = 0)
    {
        if (_here.Count == 0) return;
        // What a test player did, their keeper's game has shown.
        but = _bots.GetValueOrDefault(but, but);
        byte[] data = Wire.Pack(kind, body);
        foreach (ushort id in _here) if (id != but) _send(id, data, steady);
    }

    public void Acted(SpawnedNpc npc, AvatarAnimState state)
    {
        if (npc.Number != 0) All(Msg.Acted, w => { w.Write(npc.Number); w.Write((byte)state); }, steady: false);
    }

    public void Told(Vector3 at, ChatKind kind, string text, float within = 0f)
    {
        float reach = within > 0f ? within : kind == ChatKind.Shout ? float.MaxValue : HearMeters;
        foreach (var f in _game.Fighters.Values)
            if (_here.Contains(f.Id) && f.At.DistanceTo(at) <= reach) Send(f.Id, Msg.Told, w => { w.Write((byte)kind); w.Write(text); });
    }

    public void Struck(SpawnedNpc npc, ushort by, int amount, string source)
    {
        // They have seen their own blow already, but not what their spells do over time.
        if (npc.Number != 0) All(Msg.Struck, w => { w.Write(npc.Number); w.Write(by); w.Write(amount); w.WriteSource(source); }, but: _striking && _game.Fighters.GetValueOrDefault(by)?.Engine.Carries != true ? by : (ushort)0);
    }

    public void Cast(SpawnedNpc npc, int spell, CastPhase phase)
    {
        if (npc.Number != 0) All(Msg.Cast, w => { w.Write(npc.Number); w.Write(spell); w.Write((byte)phase); AreaCast.Write(w, null); });
    }

    public void Landed(SpawnedNpc npc, string spell)
    {
        if (npc.Number != 0) All(Msg.Landed, w => { w.Write((ushort)0); w.Write(spell); w.Write((byte)LandsOn.Creature); w.Write(npc.Number); }, steady: false);
    }

    public void Died(SpawnedNpc npc, IReadOnlyDictionary<ushort, int> damage)
    {
        // A server that crashes must not bring it back with its loot. Several often die in a row, so this waits a moment.
        if (_shelfIn <= 0) _shelfIn = ShelfSeconds;
        if (npc.Number == 0) return;
        // Friends of whoever hurt it share the experience if they are near, or did something themselves.
        var at = new Vector3(npc.WorldX, npc.WorldY, npc.WorldZ);
        var shares = damage.Keys.Where(id => _here.Contains(id) || _bots.ContainsKey(id)).ToHashSet();
        foreach (ushort id in shares.ToList())
            foreach (ushort friend in Allies(id))
                if ((_here.Contains(friend) || _bots.ContainsKey(friend)) && _game.Fighters.TryGetValue(friend, out var f) && f.At.DistanceTo(at) <= CombatEngine.KillShareMeters) shares.Add(friend);
        // Test players learn nothing, but in somebody's group they count.
        shares.RemoveWhere(id => _bots.ContainsKey(id) && !Allies(id).Any(a => _here.Contains(a) && shares.Contains(a)));
        ushort most = Looter(damage, _here);
        var extra = _game.QuestLootOf(npc);
        var left = _game.LeftOn(npc);
        var mythical = _game.MythicalOf(npc);
        ushort[] fought = [.. _fought.GetValueOrDefault(npc.Id)?.Who ?? [], .. damage.Keys];
        var free = most == 0 ? null : Auction(npc, shares, most, new(left.Copper, [.. left.Drops, .. extra.Select(DroppedItems.FindId).OfType<string>().Select(i => new InventoryItem { Id = i })]), mythical, fought);
        if (free != null) (most, extra, mythical) = (0, [], []);
        Credit(npc, shares, most, extra, left);
        if (mythical.Count > 0)
        {
            var remains = Remains.Of(Zone, npc);
            var (items, holds) = Slain(npc, fought, most, mythical, remains.Id);
            if (holds) extra = [.. extra, .. items];
            else if (items.Count > 0)
            {
                // Whoever gets the rest had no part in the fight, or nobody is left here. So these lie there for those who had.
                remains.Drops = items.Select(DroppedItems.FindId).OfType<string>().Select(i => new InventoryItem { Id = i }).ToList();
                _game.FreeCorpses[remains.Id] = remains;
                _game.Changed = true;
                All(Msg.Bodies, w => WriteBodies(w, [FreeBody(remains)]));
            }
        }
        _fought.Remove(npc.Id);
        foreach (ushort id in _here)
            Send(id, Msg.Died, w =>
            {
                w.Write(npc.Number); w.Write((byte)Math.Min(255, shares.Count)); w.Write(shares.Contains(id)); w.Write(id == most);
                var own = id == most ? extra : [];
                w.Write((byte)Math.Min(255, own.Count));
                foreach (int item in own.Take(255)) w.Write(item);
            });
        if (free is { Count: > 0 }) LayFree(Remains.Of(Zone, npc), free, npc.Id);
    }

    /// <summary>Leaves things on a body for whoever takes them first.</summary>
    /// <param name="source">The creature, if it has fallen just now.</param>
    internal void LayFree(Remains body, List<InventoryItem> things, string source = "")
    {
        var what = body.Bare();
        (what.Id, what.Drops) = (Guid.NewGuid().ToString("N"), things);
        _game.FreeCorpses[what.Id] = what;
        _game.Changed = true;
        if (_game.FreeCorpses.Count > MostBodies) Bury(_game.FreeCorpses.Keys.First());
        All(Msg.Bodies, w => WriteBodies(w, [new SharedBody { What = what, Free = true, Source = source }]));
    }

    public void Removed(SpawnedNpc npc)
    {
        if (npc.Number == 0) return;
        All(Msg.Removed, w => w.Write(npc.Number));
        _spare.Enqueue((npc.Number, _age + SpareSeconds));
        npc.Number = 0;
    }

    /// <summary>Numbers of creatures that are gone. They wait, because late messages may still speak of the old one.</summary>
    private readonly Queue<(ushort Number, double From)> _spare = new();
    private const double SpareSeconds = 30;
    private double _age;
}
