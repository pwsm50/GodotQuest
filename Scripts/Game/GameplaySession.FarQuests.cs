using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// Quests in a player's game while a server runs the zone: it asks, and does to its own character what the scripts decide.
public partial class GameplaySession
{
    /// <summary>What the player said or gave to a creature, until the server has answered.</summary>
    private sealed record Talk(SpawnedNpc Npc, List<Exchange> Offers, bool Hail, Action? Otherwise)
    {
        public List<int>? Items { get; init; }
        public int Copper { get; init; }
        public Exchange? Known { get; init; }
    }

    private static readonly int[] AskedSkills = [56, 60, 61, 63, 64, 65, 68];
    private Talk? _talk;
    /// <summary>The server has said whether it runs this zone.</summary>
    private bool _zoneKnown;
    private readonly Dictionary<int, GroundThing> _farThings = new();

    /// <summary>For checks: the things on the ground that the server told of.</summary>
    internal IReadOnlyDictionary<int, GroundThing> FarThings => _farThings;

    private QuestVisitor Myself()
    {
        var visitor = new QuestVisitor
        {
            Level = _questWorld.Level, Race = _questWorld.Race, Class = _questWorld.Class, Deity = _questWorld.Deity, Gender = _questWorld.Gender,
            Hp = Character.Hp, MaxHp = Character.MaxHp, Companions = _questWorld.Companions, InRaid = Parties.InRaid(Character), Debug = _questWorld.InDebugMode, Memory = QuestRecord.Memory,
            Tongue = Character.Tongue, Languages = new(Character.Tongues),
        };
        foreach (int skill in AskedSkills) visitor.Skills[skill] = _questWorld.SkillOf(skill);
        foreach (string id in Character.Inventory.AllIds())
            if (DroppedItems.NumberOf(id) is { } item) visitor.Held[item] = visitor.Held.GetValueOrDefault(item) + 1;
        visitor.Held[0] = Combat.CoinsCopper;
        foreach (int faction in FactionTable.Ids) visitor.Standings[faction] = Factions.Value(faction);
        return visitor;
    }

    private void TellQuests(Msg kind, Action<BinaryWriter>? body = null)
    {
        if (Quests != null && HasCreatures) Online?.Tell(kind, w => { body?.Invoke(w); Myself().Write(w); });
    }

    private void AskServer(Talk talk, Msg kind, Action<BinaryWriter> body)
    {
        // One answer at a time. The first is on its way.
        if (_talk != null || _afterDoor != null) return;
        _talk = talk;
        Listen(talk.Npc);
        TellQuests(kind, w => { w.Write(talk.Npc.Number); body(w); });
    }

    /// <summary>What was handed over did not arrive.</summary>
    private void EndTalkUnheard()
    {
        if (_talk?.Items != null) DropTalk();
    }

    /// <summary>The server no longer answers. What was handed over and has not arrived comes back with <see cref="Reckon"/>.</summary>
    private void DropTalk()
    {
        _talk = null;
        _listening = null;
        _afterDoor = null;
    }

    private void ForgetThings()
    {
        foreach (var thing in _farThings.Values) _ground.Hide(thing);
        _farThings.Clear();
    }

    private void ReceiveThings(BinaryReader r)
    {
        for (int n = r.ReadUInt16(); n > 0; n--)
        {
            int number = r.ReadInt32();
            var thing = new GroundThing { Item = r.ReadInt32() };
            var at = new Vector3(r.ReadFinite(), r.ReadFinite(), r.ReadFinite());
            if (_farThings.Remove(number, out var old)) _ground.Hide(old);
            _farThings[number] = thing;
            ShowOnGround(thing, at);
        }
    }

    private void LoseThing(int number)
    {
        if (!_farThings.Remove(number, out var thing)) return;
        thing.Taken = true;
        _ground.Hide(thing);
    }

    private void ReachFor(GroundThing thing)
    {
        foreach (var (number, known) in _farThings) if (known == thing) { Online?.Tell(Msg.PickThing, w => w.Write(number)); return; }
    }

    /// <summary>Something that a script on the server does to this player.</summary>
    private void Receive(Deed deed, BinaryReader r)
    {
        if (Quests == null)
        {
            // Something from a zone before this one, which has no quests of its own.
            if (Online?.Owed != true) return;
            _questWorld ??= new SessionQuestWorld(this);
        }
        var world = _questWorld;
        switch (deed)
        {
            case Deed.Heard: if (_listening != null) _heard.Add(r.ReadString()); break;
            case Deed.Tell: world.Tell(r.ReadString()); break;
            case Deed.Announce: world.Announce(r.ReadString()); break;
            case Deed.Give:
                var (gift, many, spent) = (r.ReadInt32(), r.ReadInt32(), r.ReadInt32());
                _handed.Clear();
                if (spent > 0) _handed.Add((gift, spent));
                world.Give(gift, many);
                WorldChanged?.Invoke();
                break;
            case Deed.Take: world.Take(r.ReadInt32()); Sheet.UpdateBag(); break;
            case Deed.Copper: world.AddCopper(r.ReadInt32()); break;
            case Deed.Experience: world.AddExperience(r.ReadInt32()); break;
            case Deed.ExperiencePercent: world.AddExperiencePercent(r.ReadInt32(), r.ReadInt32()); break;
            case Deed.Hurt: world.HurtPlayer(r.ReadInt32()); break;
            case Deed.SetHp: world.SetPlayerHp(r.ReadInt32()); break;
            case Deed.FollowDiscord: world.FollowDiscord(r.ReadBoolean()); break;
            case Deed.Spell: world.CastOnPlayer(r.ReadInt32()); break;
            case Deed.Cast: ReceiveCast(r.ReadInt32(), r.ReadUInt16(), r.ReadString(), r.ReadInt32()); break;
            case Deed.Move: world.Move(r.ReadInt32(), ReadPlace(r)); break;
            case Deed.Bind: world.BindHere(r.ReadInt32(), ReadPlace(r)); break;
            case Deed.Standing: world.ChangeStanding(r.ReadInt32(), r.ReadInt32()); break;
            case Deed.Memory: if (JsonSerializer.Deserialize<QuestMemory>(r.ReadString()) is { } memory) TakeMemory(memory); break;
            case Deed.Found:
                int item = r.ReadInt32();
                if (Character.Inventory.Refuses(ItemId(item))) { Say(ChatKind.Loot, ItemDatabase.Get(ItemId(item))!.AlreadyOwned); WorldChanged?.Invoke(); break; }
                Say(ChatKind.Loot, $"You pick up {QuestRecord.NameOf(item)}.");
                LiftUp(Inventory.Create(ItemId(item)));
                break;
            case Deed.Keep:
                for (int n = r.ReadByte(); n > 0; n--) _kept.Add(r.ReadInt32());
                break;
            case Deed.Done: EndTalk(r.ReadBoolean()); break;
        }
    }

    /// <summary>The dragons that the player has beaten are noted here and not on the server, whose copy may be older.</summary>
    private void TakeMemory(QuestMemory memory)
    {
        foreach (var dragon in ArenaFight.Both) if (ArenaFight.HasBeaten(QuestRecord.Memory, dragon)) ArenaFight.Note(memory, dragon.Type);
        QuestRecord.Memory = memory;
    }

    private static EqPlace ReadPlace(BinaryReader r) => new(r.ReadFinite(), r.ReadFinite(), r.ReadFinite(), r.ReadFinite());

    private void ReceiveCast(int spell, ushort number, string name, int level)
    {
        if (MobClassDatabase.Spell(spell) is not { } magic) return;
        if (magic.Destination is { } place) { Travel(place); return; }
        var npc = _tracks.GetValueOrDefault(number)?.Npc;
        var caster = npc != null ? _combatMobs.GetValueOrDefault(npc.Id) : null;
        Combat.MobCastNow(caster ?? new CombatMob { Id = -1, Name = name, Level = level, X = Combat.PlayerX, Y = Combat.PlayerY, Z = Combat.PlayerZ, IsNpc = true, IsAttackable = false }, magic, alone: true);
    }

    private void EndTalk(bool taken)
    {
        if (_afterDoor is { } then)
        {
            _afterDoor = null;
            then();
            return;
        }
        _listening = null;
        if (_talk is not { } talk) return;
        _talk = null;
        if (talk.Items != null) EndTrade(talk.Npc, talk.Items, talk.Known, taken);
        else if (!HearAnswer(talk.Npc, talk.Offers, talk.Hail)) talk.Otherwise?.Invoke();
    }
}
