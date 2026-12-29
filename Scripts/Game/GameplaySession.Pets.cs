using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck;

// The bodies of the pets that this game runs: those of the player and of test players, with the creatures they hold by a
// charm and the servants that come for a while. CombatEngine.Pets.cs decides whom a pet fights, this decides where it
// goes. docs/reference/pets.md
public partial class GameplaySession
{
    private const float PetSideMeters = 2f, PetLostMeters = 45f, PetHurryMeters = 8f, PetHurry = 1.7f;
    /// <summary>How far its owner gets before a pet comes along, and how near to its post a waiting one stays.</summary>
    private const float PetHeelMeters = 4f, PetPostMeters = 1.5f;
    private const string OwnPetPrefix = "mypet_";
    private const byte MainPet = 0;

    /// <summary>A pet and its body.</summary>
    private sealed class PetActor(PetState pet, CombatEngine owner, SpawnedNpc npc, byte slot)
    {
        internal readonly PetState Pet = pet;
        internal readonly CombatEngine Owner = owner;
        internal readonly SpawnedNpc Npc = npc;
        /// <summary>Which of its owner's pets it is, for the others on a server.</summary>
        internal readonly byte Slot = slot;
        internal readonly Pursuit Steering = new() { CheckedAt = At(npc) };
        /// <summary>Counts its blows, so that others can show each of them once.</summary>
        internal byte Swings;
        internal Vector3? Post;
        internal float Lies = PetCorpseSeconds;
        internal bool Killed;
        internal PetLook? Told;
        /// <summary>The test player who has it, as the server knows them, or 0.</summary>
        internal ushort Bot;
        internal PetMove Sent;
    }

    internal UI.PetInventoryWindow PetItems { get; private set; } = null!;
    private readonly List<PetActor> _pets = new();
    private int _petsMade;

    /// <summary>The bodies of the player's own pets.</summary>
    internal IEnumerable<SpawnedNpc> OwnPets => _pets.Where(p => p.Owner == Combat && !p.Killed).Select(p => p.Npc);
    /// <summary>The body that pet has here, or null.</summary>
    internal SpawnedNpc? BodyOf(PetState pet) => _pets.FirstOrDefault(p => p.Pet == pet)?.Npc;
    /// <summary>The pet that this is the body of, and whose it is.</summary>
    internal (PetState Pet, CombatEngine Owner)? PetAt(SpawnedNpc? npc) => npc != null && _pets.FirstOrDefault(p => p.Npc == npc && !p.Killed) is { } known ? (known.Pet, known.Owner) : null;

    /// <summary>The body for the names that <see cref="PetState.ModelCode"/> has.</summary>
    internal static (string Model, byte Skin) PetBody(string code) => code switch
    {
        "skeleton" => ("ske", 0),
        "elemental_earth" => ("ele", 0), "elemental_fire" => ("ele", 1), "elemental_water" => ("ele", 2), "elemental_air" => ("ele", 3),
        "wolf" => ("wol", 0), "animation" => ("ana", 0), "" => ("ele", 0), _ => (code, 0),
    };

    private void WirePets(CombatEngine engine)
    {
        engine.PetSwung += (pet, _) =>
        {
            if (_pets.FirstOrDefault(p => p.Pet == pet) is not { } body) return;
            body.Swings++;
            Actors.PlayOneShot(body.Npc.Id, AvatarAnimState.Attack);
        };
        engine.PetHurt += pet => { if (BodyOf(pet) is { } npc) Actors.PlayOneShot(npc.Id, AvatarAnimState.Damage); };
        engine.PetKilled += pet =>
        {
            if (_pets.FirstOrDefault(p => p.Pet == pet) is not { } body) return;
            body.Killed = true;
            body.Npc.CurrentHp = 0;
            // Nobody stays behind on a ladder.
            if (body.Steering.Climb is { } climb) { Place(body.Npc, climb.Nearest(At(body.Npc))); body.Steering.Climb = null; }
            body.Npc.Pose = AvatarAnimState.Death;
            if (Target == body.Npc) SelectTarget(null);
        };
        engine.PetCalled += pet =>
        {
            if (_pets.FirstOrDefault(p => p.Pet == pet) is not { } body) return;
            Place(body.Npc, OnGround(PetPost(engine, body.Slot)));
            Stand(pet, body.Npc);
            body.Post = null;
            (body.Steering.Holding, body.Steering.Falling, body.Steering.Crumb) = (false, false, -1);
        };
        engine.PetResized += ResizePet;
        engine.PetSummoned += (mob, pet) => { if (BodyOf(pet) is { } npc) { Place(npc, new Vector3(mob.X, mob.Y, mob.Z)); Stand(pet, npc); } };
    }

    private void TickPets(float dt)
    {
        if (Actors == null) return;
        Keep(Combat);
        foreach (var bot in _bots) Keep(bot.Engine);
        for (int i = _pets.Count - 1; i >= 0; i--)
        {
            var body = _pets[i];
            if (body.Killed ? (body.Lies -= dt) > 0f : body.Owner.Pet == body.Pet || body.Owner.Familiar == body.Pet || body.Owner.Servants.Contains(body.Pet)) continue;
            _pets.RemoveAt(i);
            Dismiss(body);
        }
        foreach (var body in _pets) if (!body.Killed) MovePet(body, dt);
    }

    /// <summary>Gives a body to each pet of a character that has none yet.</summary>
    private void Keep(CombatEngine owner)
    {
        if (!owner.Player.IsAlive) return;
        if (owner.Pet is { IsAlive: true } main && BodyOf(main) == null) Embody(main, owner, MainPet);
        foreach (var servant in owner.Familiar is { } familiar ? owner.Servants.Append(familiar) : owner.Servants)
            if (BodyOf(servant) == null) Embody(servant, owner, (byte)Enumerable.Range(1, 254).First(n => _pets.All(p => p.Owner != owner || p.Slot != n)));
    }

    private void Embody(PetState pet, CombatEngine owner, byte slot)
    {
        if (pet.Creature is { } creature)
        {
            if (Content.FindNpc(creature.DefId) is { } charmed) _pets.Add(new PetActor(pet, owner, charmed, slot));
            return;
        }
        var (model, skin) = PetBody(pet.ModelCode);
        var npc = MakePetBody(OwnPetPrefix + ++_petsMade, pet.Name, model, skin, pet.Level, pet.MaxHp, UsualSize(pet) * pet.Resized, owner.Player.Name);
        npc.CurrentHp = pet.Hp;
        pet.BodyRadius = BodyRadius(npc.Def);
        Place(npc, OnGround(PetPost(owner, slot)));
        Stand(pet, npc);
        _pets.Add(new PetActor(pet, owner, npc, slot));
        Actors.SpawnActor(npc);
    }

    /// <summary>The level of the strongest pets, which are as tall as a high elf.</summary>
    private const int TallestPetLevel = 60;

    /// <summary>
    /// The higher its level, the bigger: a pet of the first level stands as high as a gnome and the strongest as high as
    /// a high elf, whatever their model. A long body, such as a wolf or an alligator, counts as half as high as it is long.
    /// </summary>
    internal static float UsualSize(PetState pet)
    {
        if (pet.Height > 0f) return pet.Height;
        static float Tall(RaceId race) => EqModelSizes.Height(ClassicCharacterData.GetRace(race).ModelCode(GenderId.Male), ClassicHeights.GetHeightFeet(race));
        float tall = Mathf.Lerp(Tall(RaceId.Gnome), Tall(RaceId.HighElf), Math.Clamp((pet.Level - 1f) / (TallestPetLevel - 1f), 0f, 1f));
        string model = PetBody(pet.ModelCode).Model;
        return tall / Math.Max(EqModelSizes.Height(model, 1f), EqModelSizes.Length(model, 1f) / 2f);
    }

    private static SpawnedNpc MakePetBody(string id, string name, string model, byte skin, int level, int health, float height, string owner) => new()
    {
        Def = new NpcDef
        {
            Id = id, Name = name, Kind = NpcKind.Npc, ModelCode = model, Level = level, MaxHp = health,
            HeightFeet = height > 0f ? height : EqRaceHeights.HeightMetersForRace(model, name) / EqRaceHeights.CharacterMetersPerFoot, Look = (skin, 0),
        },
        CurrentHp = health, IsPlayer = true, Title = $"{owner}'s pet",
    };

    private void Dismiss(PetActor body)
    {
        TellPetGone(body);
        _decks.Remove(body.Npc);
        // A charmed creature stays where it is and goes its own way again.
        if (body.Pet.Creature != null) return;
        if (Target == body.Npc) SelectTarget(null);
        Actors.RemoveTestPlayer(body.Npc.Id);
    }

    /// <summary>Twice smaller or bigger than usual at most, as EverQuest had it.</summary>
    private void ResizePet(PetState pet, int percent)
    {
        if (pet.Creature != null || BodyOf(pet) is not { } npc) { ShowMessage("Your spell did not take hold."); return; }
        float part = percent / 100f, last = part * part;
        float next = part < 1f ? Math.Max(pet.Resized * part, last) : Math.Min(pet.Resized * part, last);
        if (Math.Abs(next - pet.Resized) < .01f) { ShowMessage($"{pet.Name} cannot get any {(part < 1f ? "smaller" : "bigger")}."); return; }
        pet.Resized = next;
        npc.Def.HeightFeet = UsualSize(pet) * next;
        pet.BodyRadius = BodyRadius(npc.Def);
        Actors.ReplaceActor(npc);
    }

    private static void Stand(PetState pet, SpawnedNpc npc) => pet.Stand(npc.WorldX, npc.WorldY, npc.WorldZ);

    /// <summary>Behind its owner, each to its own side.</summary>
    private static Vector3 PetPost(Vector3 at, float yaw, byte slot) => at - new Vector3(0, 0, PetSideMeters).Rotated(Vector3.Up, yaw + .6f + slot * 1.1f);

    private Vector3 PetPost(CombatEngine owner, byte slot) => PetPost(PlaceOf(owner), YawOf(owner), slot);
    private static Vector3 PlaceOf(CombatEngine owner) => new(owner.PlayerX, owner.PlayerY, owner.PlayerZ);
    private float YawOf(CombatEngine owner) => owner == Combat ? _world.Player?.FacingYaw ?? 0f : _bots.FirstOrDefault(b => b.Engine == owner)?.Actor.Yaw ?? 0f;
    private Vector3 OnGround(Vector3 at) => at with { Y = _world.ClosestFloor(at.X, at.Z, at.Y, 6f, at.Y) };

    private void MovePet(PetActor body, float dt)
    {
        var (pet, npc, steering) = (body.Pet, body.Npc, body.Steering);
        bool charmed = pet.Creature != null;
        if (!charmed) npc.CurrentHp = pet.Hp;
        if (npc.Def.MaxHp != pet.MaxHp && !charmed) npc.Def.MaxHp = pet.MaxHp;
        bool fights = pet.Target is { IsAlive: true };
        npc.Pose = !fights && pet.Order == PetOrder.Sit ? AvatarAnimState.Sit : null;
        if (pet.Order == PetOrder.Follow) body.Post = null;
        else body.Post ??= At(npc);
        var owner = PlaceOf(body.Owner);
        if (fights)
        {
            var mob = pet.Target!;
            var prey = new Vector3(mob.X, mob.Y, mob.Z);
            if (pet.IsHelpless) steering.Holding = false;
            else if (pet.IsHeld || pet.Casting != null) Face(npc, prey);
            else Chase(npc, steering, prey, CombatEngine.MeleeRange(mob), PetSpeed(pet), dt, followTrail: false);
        }
        // On a ship its owner's side is the only place that stays under its feet.
        else if (IsAboard(body.Owner) && KeepAboard(npc, 6 + body.Slot)) body.Post = null;
        else if (!pet.IsHeld)
        {
            var goal = body.Post ?? owner;
            float away = At(npc).DistanceTo(goal);
            if (away > PetLostMeters)
            {
                Place(npc, OnGround(body.Post ?? PetPost(body.Owner, body.Slot)));
                (steering.Holding, steering.Falling, steering.Crumb, steering.Climb) = (false, false, -1, null);
            }
            // It keeps up with an owner who runs faster than any creature.
            else Chase(npc, steering, goal, body.Post == null ? PetHeelMeters : PetPostMeters, PetSpeed(pet) * (away > PetHurryMeters ? PetHurry : 1f), dt,
                followTrail: body.Post == null && FollowWalk(steering, body.Owner));
        }
        Stand(pet, npc);
    }

    private static float PetSpeed(PetState pet) => ChaseSpeed * (1f - pet.SnarePercent / 100f);

    /// <summary>Whether this game moves the creature, because somebody here holds it by a charm.</summary>
    private bool ServesHere(SpawnedNpc npc) => _pets.Count > 0 && _pets.Any(p => p.Npc == npc);

    /// <summary>The pet that speaks for the player, because Voice Graft lends it their voice.</summary>
    private PetState? VoicePet => Combat.Pet is { IsAlive: true } pet && pet.Shown.Any(e => e.LendsVoice) ? pet : null;
    private string SpeakerName => VoicePet?.Name ?? Character.Name;

    // ------------------------------------------------------------------------------------------------ orders

    private const string PetHelp = "Use /pet attack, kill <name>, back off, follow, guard, sit, taunt [on|off], hold [on|off], feign, health, target, leader or get lost.";

    /// <summary>Whose pet this is, for the spells that friends cast on it.</summary>
    private CombatEngine? MasterOf(SpawnedNpc? npc)
        => PetAt(npc) is { } known ? known.Owner.Pet == known.Pet ? known.Owner : null : OwnerOfFar(npc) is var far and not 0 && _peers.TryGetValue(far, out var peer) ? FriendOf(far, peer) : null;

    /// <summary>Hands what is under the pointer to the player's own pet.</summary>
    internal bool GiveToPet(SpawnedNpc npc)
    {
        if (Sheet.CarriedCoins > 0 && Combat.Pet != null && PetAt(npc)?.Pet == Combat.Pet) { ShowMessage($"{npc.Name} has no use for coins."); return true; }
        if (Sheet.CarriedId is not { } carried || PetAt(npc) is not { } known || known.Pet != Combat.Pet) return false;
        GiveToPet(carried);
        return true;
    }

    /// <summary>Hands one of the player's items to their pet.</summary>
    private void GiveToPet(string id)
    {
        if (ItemDatabase.Get(id) is not { } item) return;
        if (Combat.WhyNotGive(item) is { } why) { ShowMessage(why); return; }
        if (BodyOf(Combat.Pet!) is not { } body || !InTalkRange(body)) { ShowMessage($"Move closer to {Combat.Pet!.Name} first."); return; }
        Sheet.PutBack();
        if (!Character.Inventory.Take(id, out int used)) { ShowMessage($"Put {item.Name} in your inventory first."); return; }
        // The server has the creature, and says whether it was still charmed.
        if (Combat.Pet!.Creature is { IsRemote: true })
        {
            _petGiftUsed = used;
            if (!GiveAway(Msg.PetGift, w => { w.Write(body.Number); w.Write(id); }, [new InventoryItem { Id = id, Used = used }])) Character.Inventory.Keep(id, used);
        }
        else Combat.GivePet(item);
        Sheet.UpdateBag();
        WorldChanged?.Invoke();
    }

    /// <summary>The charges that the last gift had spent.</summary>
    private int _petGiftUsed;

    /// <summary>A creature of the server has got something, or could not take it any more.</summary>
    private void HearGift(BinaryReader r)
    {
        ushort number = r.ReadUInt16(), by = r.ReadUInt16();
        var item = ItemDatabase.Get(r.ReadShort(100));
        var all = new List<string>();
        for (int n = r.ReadByte(); n > 0; n--) all.Add(r.ReadShort(100));
        bool mine = by != 0 && by == Online?.Id && item != null;
        if (number == 0)
        {
            if (!mine) return;
            Character.Inventory.Grant(item!.Id, _petGiftUsed);
            ShowMessage($"It is too late for that. You keep {item.Name}.");
            Sheet.UpdateBag();
            WorldChanged?.Invoke();
        }
        else if (_tracks.GetValueOrDefault(number)?.Npc is { } npc)
        {
            npc.Gifts.Clear();
            npc.Gifts.AddRange(all);
            if (mine) ShowMessage($"You give {item!.Name} to {npc.Name}.");
        }
    }

    private void PetOrders(string text)
    {
        string said = text.Trim().ToLowerInvariant();
        bool? on = said.EndsWith(" on", StringComparison.Ordinal) ? true : said.EndsWith(" off", StringComparison.Ordinal) && !said.StartsWith("back", StringComparison.Ordinal) ? false : null;
        if (on != null) said = said[..said.LastIndexOf(' ')];
        if (said.StartsWith("kill ", StringComparison.Ordinal) || said.StartsWith("attack ", StringComparison.Ordinal))
        {
            string name = said[(said.IndexOf(' ') + 1)..];
            var at = _world.Player?.GlobalPosition ?? Vector3.Zero;
            var named = Content.Npcs.Where(n => n.IsAlive && MobAt(n) != null && n.Name.Replace('_', ' ').Contains(name, StringComparison.OrdinalIgnoreCase)).MinBy(n => At(n).DistanceSquaredTo(at));
            if (named == null) Say(UI.ChatKind.System, $"There is no {name} here.");
            else Combat.OrderPet(PetCommand.Attack, MobAt(named));
            return;
        }
        PetCommand? order = said switch
        {
            "attack" or "kill" => PetCommand.Attack,
            "back off" or "back" or "backoff" => PetCommand.BackOff,
            "follow" or "follow me" or "guard me" or "as you were" or "stand" or "stand up" => PetCommand.Follow,
            "guard" or "guard here" => PetCommand.Guard,
            "sit" or "sit down" => PetCommand.Sit,
            "taunt" => PetCommand.Taunt,
            "hold" => PetCommand.Hold,
            "feign" or "feign death" => PetCommand.Feign,
            "health" or "report health" => PetCommand.Health,
            "target" or "who target" => PetCommand.Target,
            "leader" or "who leader" => PetCommand.Leader,
            "get lost" or "getlost" => PetCommand.GetLost,
            _ => null,
        };
        if (order is { } given) Combat.OrderPet(given, on: on);
        else Say(UI.ChatKind.System, PetHelp);
    }

    // ------------------------------------------------------------------------------------------------ for the others on a server

    private PetLook LookOf(PetActor body)
    {
        var (pet, npc) = (body.Pet, body.Npc);
        if (pet.Creature != null) return new PetLook(pet.Name, "", 0, (byte)Math.Clamp(pet.Level, 1, 255), 100, 0f, false, npc.Number);
        return new PetLook(pet.Name, npc.Def.ModelCode, (byte)(npc.Def.Look?.Skin ?? 0), (byte)Math.Clamp(pet.Level, 1, 255),
            (byte)(body.Killed ? 0 : Math.Clamp(100 * pet.Hp / Math.Max(1, pet.MaxHp), 1, 100)), npc.Def.HeightFeet, npc.Pose == AvatarAnimState.Sit, 0);
    }

    /// <summary>Tells the server of the pets of the player and of their test players: what they are when that changes, and where they are while they move.</summary>
    private void TellPets(OnlineClient net)
    {
        foreach (var kept in _pets.GroupBy(p => p.Owner))
        {
            ushort bot = BotIdOf(kept.Key);
            if (bot == 0 && kept.Key != Combat) continue;
            var moves = new List<PetMove>();
            foreach (var body in kept)
            {
                body.Bot = bot;
                var look = LookOf(body);
                if (look != body.Told) TellFor(bot, Msg.Pet, w => { w.Write(body.Slot); look.Write(w); });
                body.Told = look;
                var at = At(body.Npc);
                var move = new PetMove(body.Slot, at.X, at.Y, at.Z, body.Npc.Yaw, body.Npc.Swimming, body.Swings, body.Killed ? "" : body.Pet.Casting?.Look.Id ?? "");
                // One that stands still is only heard from once a second.
                if (move == body.Sent && _sinceMove > 0) continue;
                body.Sent = move;
                moves.Add(move);
            }
            if (moves.Count > 0) TellFor(bot, Msg.PetMoves, w => PetMove.WriteAll(w, Clock, moves), steady: false);
        }
    }

    private void TellPetGone(PetActor body)
    {
        if (body.Told != null) TellFor(body.Bot, Msg.Pet, w => { w.Write(body.Slot); PetLook.None.Write(w); });
    }
}
