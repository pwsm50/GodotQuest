using CampCheck.Game.Content;
using CampCheck.Game.Characters;
using Godot;

namespace CampCheck.Net;

// Test players that a player has summoned. Their keeper's game plays them. To everybody else they are players in the zone,
// with an id of their own. docs/reference/online.md.
internal sealed partial class GameServer
{
    /// <summary>On the whole server: six full raids.</summary>
    private const int MostBots = 6 * GameplaySession.MostBots;
    /// <summary>How long a group waits for the test players of somebody who changes zones.</summary>
    private const double FellowSeconds = 120;

    /// <summary>They share the connection of their keeper, and are nobody's guests.</summary>
    private readonly Dictionary<ushort, Guest> _bots = new();

    private IEnumerable<Guest> BotsOf(Guest keeper) => _bots.Values.Where(b => b.Keeper == keeper && b.Playing);
    /// <summary>A player or a test player.</summary>
    private Guest? SomeoneOf(ushort id) => GuestOf(id) ?? (_bots.TryGetValue(id, out var bot) && bot.Playing ? bot : null);

    private void HandleBots(Guest guest, Msg kind, BinaryReader r)
    {
        if (guest.Look == null) return;
        switch (kind)
        {
            case Msg.BotAsk: GrantBots(guest, r.ReadUInt16(), r.ReadByte(), Enumerable.Range(0, r.ReadByte()).Select(_ => r.ReadShort()).ToList()); break;
            case Msg.BotCome:
                for (int n = r.ReadByte(); n > 0; n--)
                {
                    ushort id = r.ReadUInt16();
                    var look = PlayerLook.Read(r) with { Staff = 0 };
                    var move = PlayerMove.Read(r);
                    if (OwnBot(guest, id) is { Look: null } bot) BringBot(bot, look, move);
                }
                TellParties();
                break;
            case Msg.BotMoves:
                for (int n = r.ReadByte(); n > 0; n--)
                {
                    ushort id = r.ReadUInt16();
                    var move = PlayerMove.Read(r);
                    if (OwnBot(guest, id) is not { Look: not null } bot) continue;
                    (bot.Move, bot.Moved) = (move, true);
                    if (_zones.TryGetValue(bot.Zone, out var there)) there.Move(id, move);
                }
                break;
            case Msg.BotAct:
                // One that has just been dismissed may still have been busy.
                if (OwnBot(guest, r.ReadUInt16()) is { Look: not null } busy) Act(busy, (Msg)r.ReadByte(), r);
                break;
            case Msg.BotClear:
                DismissBots(guest);
                break;
            default: throw new InvalidDataException("Only the server says that.");
        }
    }

    private Guest? OwnBot(Guest keeper, ushort id) => _bots.TryGetValue(id, out var bot) && bot.Keeper == keeper ? bot : null;

    /// <summary>Everything a test player can do. The rest is for people.</summary>
    private void Act(Guest bot, Msg kind, BinaryReader r)
    {
        switch (kind)
        {
            case Msg.Hit or Msg.Anger or Msg.Taunt or Msg.Forget or Msg.Enchant or Msg.Dispel or Msg.Heal or Msg.Standing or Msg.Swing or Msg.CastPhase or Msg.CallPet or Msg.Banish or Msg.Evade or Msg.Wound or Msg.Uncharm or Msg.Push or Msg.Drag or Msg.Drain:
                if (_zones.TryGetValue(bot.Zone, out var zone)) zone.Handle(bot.Id, kind, r);
                break;
            case Msg.PartyAsk or Msg.PartyVitals or Msg.Aid: HandleParty(bot, kind, r); break;
            case Msg.Gesture: ShowGesture(bot, r.ReadByte()); break;
            case Msg.Reach: ShowReach(bot, r); break;
            case Msg.Gear: ShowGear(bot, r); break;
            case Msg.Landed: ShowLanding(bot, r); break;
            case Msg.Pet: ShowPet(bot, r.ReadByte(), PetLook.Read(r)); break;
            case Msg.PetMoves: MovePets(bot, r); break;
            default: throw new InvalidDataException($"A test player cannot do {(byte)kind}.");
        }
    }

    /// <param name="wanted">The names of those who come from another zone.</param>
    private void GrantBots(Guest guest, ushort request, int count, List<string> wanted)
    {
        var free = GameplaySession.BotNames.Except(_bots.Values.Select(b => b.Called)).Except(_store.Names, StringComparer.OrdinalIgnoreCase).ToList();
        // Each keeps the place in the row that its game asked for.
        var kept = wanted.Take(count).Distinct().Where(free.Contains).ToHashSet();
        var others = new Queue<string>(free.Except(kept));
        var row = wanted.Take(count).Select(n => kept.Remove(n) ? n : null).Concat(Enumerable.Repeat<string?>(null, count)).Take(count).ToList();
        free = row.Select(n => n ?? (others.TryDequeue(out string? next) ? next : null)).OfType<string>().ToList();
        string? problem = count == 0 || _bots.Values.Count(b => b.Keeper == guest) + count > GameplaySession.MostBots ? $"You can have up to {GameplaySession.MostBots} test players."
            : _bots.Count + count > MostBots || free.Count < count ? "There are too many test players on this server already."
            : _copies.TryGetValue(guest.Zone, out var copy) && TakenIn(copy) + count > copy.Gate.Most ? RaidCopies.NoRoom(copy.Gate) : null;
        if (problem != null) { Tell([guest], problem); free.Clear(); }
        var made = new List<Guest>();
        foreach (string name in free)
        {
            var bot = new Guest(guest.Peer, guest.Address, Now) { Id = NextId(), Keeper = guest, Called = name };
            made.Add(_bots[bot.Id] = bot);
        }
        Send(guest, Msg.BotGrant, w =>
        {
            w.Write(request);
            w.Write((byte)made.Count);
            foreach (var bot in made) { w.Write(bot.Id); w.Write(bot.Called); }
        });
    }

    private void BringBot(Guest bot, PlayerLook look, PlayerMove move)
    {
        if (!Enum.IsDefined((RaceId)look.Race) || !Enum.IsDefined((ClassId)look.Class) || !Enum.IsDefined((GenderId)look.Gender)) throw new InvalidDataException("There is no such test player.");
        var keeper = bot.Keeper!;
        bot.Look = look with { Name = bot.Called, Guild = "", Rank = 0, Red = false, Keeper = keeper.Look!.Name };
        (bot.Zone, bot.Move, bot.Moved) = (keeper.Zone, move, true);
        _people[bot.Id] = GameplaySession.StandIn(bot.Look);
        foreach (var other in Near(bot)) Show(other, bot);
        if (_zones.TryGetValue(bot.Zone, out var zone)) zone.JoinBot(bot.Id, keeper.Id, bot.Look, move);
        if (keeper.Fellows is { } old && old.Until > Now && old.Names.Remove(bot.Called)) Rejoin(keeper, _people[bot.Id]);
    }

    /// <summary>They were in their keeper's group before the two changed zones.</summary>
    private void Rejoin(Guest keeper, CharacterState bot)
    {
        if (!_people.TryGetValue(keeper.Id, out var me)) return;
        _partyNews.Clear();
        RosterOf(me).Invite(PartyOf(me)?.Leader ?? me, bot);
        _partyNews.Clear();
    }

    /// <summary>They go when their keeper says so, leaves the zone or logs out.</summary>
    /// <param name="moving">The keeper changes zones, and may bring some of them along.</param>
    private void DismissBots(Guest keeper, bool moving = false)
    {
        var gone = _bots.Values.Where(b => b.Keeper == keeper).ToList();
        if (gone.Count == 0) return;
        keeper.Fellows = moving && _people.TryGetValue(keeper.Id, out var me) && PartyOf(me) is { } party
            ? (gone.Where(b => b.Look != null && party.Members.Contains(_people[b.Id])).Select(b => b.Called).ToHashSet(), Now + FellowSeconds) : null;
        foreach (var bot in gone)
        {
            _bots.Remove(bot.Id);
            if (bot.Look == null) continue;
            foreach (var other in Near(bot)) Send(other, Msg.Gone, w => w.Write(bot.Id));
            if (_zones.TryGetValue(bot.Zone, out var zone)) zone.Part(bot.Id);
            LeaveParties(bot.Id, quietly: true);
        }
        TellParties();
    }
}
