using CampCheck.Game.Characters;

namespace CampCheck.Net;

/// <summary>What somebody wants of their group or raid.</summary>
internal enum PartyAct : byte { CreateGroup, Invite, Kick, Leave, Promote, CreateRaid, RaidInvite, RaidKick, Move, Loot, Dice, Disband }

/// <summary>Help from one player to another. The game of whoever gets it works it out.</summary>
internal enum AidKind : byte { Heal, Effect, Spell, PetSpell, PortOpened, PortClosed, PortTaken, Sacrificed }

// Groups and one raid of real people, over all zones. The rules are those of PartyRoster, which the games use for test players too.
internal sealed partial class GameServer
{
    private const double OfferSeconds = 60;

    private readonly PartyRoster _parties = new(GameplaySession.Nobody());
    private readonly Dictionary<ushort, CharacterState> _people = new();
    private readonly Dictionary<ushort, (ushort From, bool Raid, double Until)> _offers = new();
    private readonly Dictionary<ushort, byte[]> _partyTold = new();
    private readonly List<string> _partyNews = [];

    private void OpenParties() => _parties.Notice += _partyNews.Add;

    private Guest? GuestOf(ushort id) => _guests.Values.FirstOrDefault(g => g.Playing && g.Id == id);
    private ushort IdOf(CharacterState? person) => person == null ? (ushort)0 : _people.FirstOrDefault(p => p.Value == person).Key;
    private HashSet<CharacterState> With(CharacterState me)
        => _parties.InRaid(me) ? _parties.Raiders.ToHashSet() : _parties.Of(me)?.Members.ToHashSet() ?? [];

    /// <summary>The ones that a player is grouped or raids with, and the player.</summary>
    private IReadOnlyCollection<ushort> AlliesOf(ushort id) => _people.TryGetValue(id, out var me) ? With(me).Select(IdOf).Append(id).ToHashSet() : [id];

    private void JoinParties(Guest guest)
    {
        if (!_people.TryGetValue(guest.Id, out var known) || known.Name != guest.Look!.Name)
        {
            LeaveParties(guest.Id);
            _people[guest.Id] = GameplaySession.StandIn(guest.Look!);
        }
        // A new zone has new windows, which know nothing yet.
        _partyTold.Remove(guest.Id);
        TellParties();
        if (_offers.TryGetValue(guest.Id, out var offer)) Offer(guest, offer.From, offer.Raid);
    }

    /// <param name="quietly">Many leave at once. Whoever calls this tells the others.</param>
    private void LeaveParties(ushort id, bool quietly = false)
    {
        if (!_people.TryGetValue(id, out var gone)) return;
        var others = With(gone);
        others.Remove(gone);
        _partyNews.Clear();
        if (others.Count > 0) _parties.Leave(gone);
        else if (_parties.Of(gone) != null) _parties.Leave(gone);
        _people.Remove(id);
        _partyTold.Remove(id);
        _offers.Remove(id);
        foreach (ushort to in _offers.Where(o => o.Value.From == id).Select(o => o.Key).ToList()) Withdraw(to);
        if (quietly) { _partyNews.Clear(); return; }
        News(others);
        TellParties();
    }

    private void News(IEnumerable<CharacterState> to) => Tell(to.Select(p => GuestOf(IdOf(p))).OfType<Guest>().ToList(), _partyNews);

    private void Tell(List<Guest> all, List<string> news)
    {
        foreach (string text in news) Tell(all, text);
        news.Clear();
    }

    private void HandleParty(Guest guest, Msg kind, BinaryReader r)
    {
        if (guest.Look == null || !_people.TryGetValue(guest.Id, out var me)) return;
        if (kind == Msg.PartyVitals)
        {
            byte[] state = r.ReadBytes(16_000);
            // The game of a test player hears of everyone it may have to heal, but only once.
            var own = guest.Keeper ?? guest;
            foreach (var g in With(me).Select(p => SomeoneOf(IdOf(p))).OfType<Guest>().Select(g => g.Keeper ?? g).Where(g => g != own).Distinct())
                    Send(g, Msg.PartyVitals, w => { w.Write(guest.Id); w.Write(state); });
            return;
        }
        if (kind == Msg.Aid)
        {
            ushort to = r.ReadUInt16();
            byte[] rest = r.ReadBytes(8000);
            if (SomeoneOf(to) is { } helped && helped.Zone == guest.Zone && MayHelp(guest, helped)) Send(helped, Msg.Aid, w => { w.Write(guest.Id); w.Write(to); w.Write(rest); });
            return;
        }
        if (kind == Msg.PartyAnswer) { Answer(guest, me, r.ReadBoolean()); return; }
        var act = (PartyAct)r.ReadByte();
        string name = r.ReadShort(), second = r.ReadShort();
        int number = r.ReadInt32();
        CharacterState? Find(string who) => _people.Values.FirstOrDefault(p => p.Name.Equals(who, StringComparison.OrdinalIgnoreCase));
        var before = With(me);
        _partyNews.Clear();
        if (act is PartyAct.Invite or PartyAct.RaidInvite) { Ask(guest, me, Find(name), name, act == PartyAct.RaidInvite); return; }
        var target = Find(name);
        if (target == null && act is PartyAct.Kick or PartyAct.Promote or PartyAct.RaidKick or PartyAct.Move) { Tell([guest], $"{name} is not online."); return; }
        bool done = act switch
        {
            PartyAct.CreateGroup => _parties.CreateGroup(me),
            PartyAct.Kick => _parties.Kick(me, target!),
            PartyAct.Leave => _parties.Leave(me),
            PartyAct.Promote => _parties.Promote(me, target!),
            PartyAct.CreateRaid => _parties.CreateRaid(me),
            PartyAct.RaidKick => _parties.RaidKick(me, target!),
            PartyAct.Move => _parties.Move(me, target!, number, Find(second)),
            PartyAct.Loot => Enum.TryParse<RaidLoot>(second, out var mode) && Enum.IsDefined(mode) && _parties.SetLoot(me, mode, number),
            PartyAct.Dice => Dice(me, number),
            PartyAct.Disband => _parties.DisbandRaid(me),
            _ => throw new InvalidDataException("That is nothing a group can do."),
        };
        if (!done) Tell([guest], _partyNews);
        else News(before.Union(With(me)).Append(me).Distinct());
        TellParties();
    }

    private bool Dice(CharacterState me, int number) { _parties.SetDice(me, number); return true; }

    // ------------------------------------------------------------------------------------------------ invitations

    private void Ask(Guest guest, CharacterState me, CharacterState? target, string name, bool raid)
    {
        var own = _parties.Of(me);
        var theirs = target == null ? null : _parties.Of(target);
        // A raid takes whole groups, and their leader answers for them.
        if (raid && theirs?.Leader is { } leader && theirs != own) target = GuestOf(IdOf(leader)) != null ? leader : theirs.Members.Find(m => GuestOf(IdOf(m)) != null) ?? leader;
        string? problem =
            target == null ? $"{name} is not online."
            : target == me ? "You cannot invite yourself."
            : raid && _parties.RaidLeader != null && _parties.RaidLeader != me ? "Only the raid leader can invite to the raid."
            : _parties.InRaid(target) && (raid || !_parties.InRaid(me)) ? $"{target.Name} is already in a raid."
            : !raid && theirs != null ? $"{target.Name} is already in a group."
            : !raid && own != null && own.Leader != me ? "Only your group leader can invite."
            : !raid && own?.Members.Count >= 6 ? "Your group is full."
            : raid && _parties.Raiders.Count() >= 24 ? "The raid is full."
            : _offers.TryGetValue(IdOf(target), out var pending) && pending.Until > Now && pending.From != guest.Id ? $"{target.Name} is thinking about another invitation." : null;
        if (problem != null) { Tell([guest], problem); return; }
        // Whoever is in the group already need not be asked.
        if (raid && theirs != null && theirs == own) { _parties.RaidInvite(me, target!); News(With(me)); TellParties(); return; }
        ushort to = IdOf(target);
        if (GuestOf(to) == null)
        {
            // Test players always say yes.
            if (raid ? _parties.RaidInvite(me, target!) : _parties.Invite(me, target!)) News(With(me));
            else Tell([guest], _partyNews);
            TellParties();
            return;
        }
        _offers[to] = (guest.Id, raid, Now + OfferSeconds);
        if (guest.Keeper == null) Tell([guest], $"You invite {target!.Name} to your {(raid ? "raid" : "group")}.");
        Offer(GuestOf(to)!, guest.Id, raid);
    }

    private void Offer(Guest to, ushort from, bool raid)
    {
        if (!_people.TryGetValue(from, out var leader)) return;
        string detail = raid ? $"{Math.Max(1, _parties.Raiders.Count())} of 24 raid spots taken" : $"{_parties.Of(leader)?.Members.Count ?? 1} of 6 group spots taken";
        Send(to, Msg.PartyOffer, w => { w.Write(leader.Name); w.Write(raid); w.Write(detail); });
    }

    private void Withdraw(ushort to)
    {
        if (_offers.Remove(to) && GuestOf(to) is { } guest) Send(guest, Msg.PartyOffer, w => { w.Write(""); w.Write(false); w.Write(""); });
    }

    private void Answer(Guest guest, CharacterState me, bool joins)
    {
        if (!_offers.Remove(guest.Id, out var offer) || offer.Until < Now || !_people.TryGetValue(offer.From, out var from)) { Tell([guest], "That invitation is no longer open."); return; }
        if (!joins)
        {
            Tell([guest], $"You declined {from.Name}'s invitation.");
            if (GuestOf(offer.From) is { } asked) Tell([asked], $"{me.Name} declined your invitation.");
            return;
        }
        _partyNews.Clear();
        bool done = offer.Raid ? _parties.RaidInvite(from, me) : _parties.Invite(from, me);
        News(done ? With(me) : [me, from]);
        TellParties();
    }

    private void SweepOffers()
    {
        foreach (ushort to in _offers.Where(o => o.Value.Until < Now).Select(o => o.Key).ToList()) Withdraw(to);
    }

    // ------------------------------------------------------------------------------------------------ telling

    /// <summary>Sends everyone their group and raid, if it is different from what they know.</summary>
    private void TellParties()
    {
        foreach (var guest in _guests.Values.Where(g => g.Playing).ToList())
        {
            if (!_people.TryGetValue(guest.Id, out var me)) continue;
            byte[] data = Wire.Pack(Msg.Party, w => WriteParty(w, me, BotsOf(guest).Select(b => _people[b.Id]).ToList()));
            if (_partyTold.TryGetValue(guest.Id, out var known) ? known.AsSpan().SequenceEqual(data) : _parties.Of(me) == null && !_parties.InRaid(me) && !BotsOf(guest).Any(b => _parties.Of(_people[b.Id]) != null)) continue;
            _partyTold[guest.Id] = data;
            Send(guest, data);
        }
    }

    /// <param name="bots">Their own test players, whose groups their game has to know too.</param>
    private void WriteParty(BinaryWriter w, CharacterState me, List<CharacterState> bots)
    {
        void People(IReadOnlyCollection<CharacterState> all)
        {
            w.Write((byte)all.Count);
            foreach (var person in all)
            {
                ushort id = IdOf(person);
                var guest = SomeoneOf(id);
                w.Write(id);
                (guest?.Look?.Plain ?? new PlayerLook(person.Name, 0, 0, 0, 0, (byte)person.Level)).Write(w);
                w.Write(guest?.Zone ?? "");
            }
        }
        bool raid = _parties.InRaid(me) || bots.Any(_parties.InRaid);
        w.Write(raid);
        People(_parties.InRaid(me) ? [] : _parties.Of(me)?.Members ?? []);
        var others = bots.Where(b => !_parties.InRaid(b)).Select(_parties.Of).OfType<Party>().Distinct().Where(g => g != _parties.Of(me)).ToList();
        w.Write((byte)others.Count);
        foreach (var group in others) People(group.Members);
        if (!raid) return;
        foreach (var group in _parties.Groups) People(group.Members);
        People(_parties.Unassigned);
        w.Write(IdOf(_parties.RaidLeader));
        w.Write((byte)_parties.Mode);
        w.Write(_parties.Dice);
    }

    // ------------------------------------------------------------------------------------------------ loot

    /// <summary>Whose the loot of a kill is: the group that did most to it, and in it whoever the raid's rule names, or did the most.</summary>
    private ushort LooterOf(IReadOnlyDictionary<ushort, int> damage, IReadOnlyCollection<ushort> here)
    {
        if (damage.Count == 0) return 0;
        // Test players among themselves want nothing.
        if (damage.Keys.Select(AlliesOf).Where(a => a.Any(here.Contains)).MaxBy(a => a.Sum(id => damage.GetValueOrDefault(id))) is not { } best) return 0;
        ushort Keeper(ushort id) => _bots.TryGetValue(id, out var bot) && best.Contains(bot.Keeper!.Id) && here.Contains(bot.Keeper.Id) ? bot.Keeper.Id : (ushort)0;
        ushort most = best.Where(here.Contains).Where(damage.ContainsKey).DefaultIfEmpty().MaxBy(id => damage.GetValueOrDefault(id));
        // Where only test players fought, their keeper gets it, or else a friend.
        if (most == 0) most = best.Where(damage.ContainsKey).Select(Keeper).FirstOrDefault(id => id != 0);
        if (most == 0) most = best.First(here.Contains);
        if (most == 0 || !_people.TryGetValue(most, out var person) || !_parties.InRaid(person) || _parties.Mode == RaidLoot.Free) return most;
        _partyNews.Clear();
        var winner = _parties.Mode == RaidLoot.Leader ? _parties.RaidLeader : _parties.Winner();
        News(_parties.Raiders);
        ushort won = IdOf(winner);
        if (_bots.ContainsKey(won)) won = Keeper(won);
        return here.Contains(won) ? won : most;
    }
}
