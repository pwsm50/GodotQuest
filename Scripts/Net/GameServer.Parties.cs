using CampCheck.Game.Characters;

namespace CampCheck.Net;

/// <summary>What somebody wants of their group or raid.</summary>
internal enum PartyAct : byte { CreateGroup, Invite, Kick, Leave, Promote, CreateRaid, RaidInvite, RaidKick, Move, Loot, Dice, Disband }

/// <summary>Help from one player to another. The game of whoever gets it works it out.</summary>
internal enum AidKind : byte { Heal, Effect, Spell, PetSpell, PortOpened, PortClosed, PortTaken, Sacrificed, Shield, Unshield, ShieldRefused, ShieldBlow, Cocoon, Tie, Untie, SilkShare }

// Groups and raids of real people, over all zones. The rules are those of PartyRoster, which the games use for test players too.
internal sealed partial class GameServer
{
    private const double OfferSeconds = 60;

    /// <summary>The groups that are in no raid. Each raid has a roster of its own.</summary>
    private readonly PartyRoster _loose = new(GameplaySession.Nobody());
    private readonly List<PartyRoster> _raids = [];
    private readonly Dictionary<ushort, CharacterState> _people = new();
    private readonly Dictionary<ushort, (ushort From, bool Raid, double Until)> _offers = new();
    private readonly Dictionary<ushort, byte[]> _partyTold = new();
    private readonly List<string> _partyNews = [];

    private void OpenParties() => _loose.Notice += _partyNews.Add;

    private PartyRoster RosterOf(CharacterState person) => _raids.Find(r => r.InRaid(person)) ?? _loose;
    private bool InRaid(CharacterState person) => _raids.Any(r => r.InRaid(person));
    private Party? PartyOf(CharacterState person) => RosterOf(person).Of(person);

    /// <summary>After every change: a new raid gets its own roster, and the groups of one that ended come back.</summary>
    private void SortRaids()
    {
        if (_loose.RaidLeader != null)
        {
            var raid = _loose.SplitRaid();
            raid.Notice += _partyNews.Add;
            _raids.Add(raid);
        }
        foreach (var raid in _raids) _loose.TakeLoose(raid);
        _raids.RemoveAll(r => r.RaidLeader == null);
    }

    private Guest? GuestOf(ushort id) => _guests.Values.FirstOrDefault(g => g.Playing && g.Id == id);
    private ushort IdOf(CharacterState? person) => person == null ? (ushort)0 : _people.FirstOrDefault(p => p.Value == person).Key;
    private HashSet<CharacterState> With(CharacterState me)
        => InRaid(me) ? RosterOf(me).Raiders.ToHashSet() : _loose.Of(me)?.Members.ToHashSet() ?? [];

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
        if (others.Count > 0 || PartyOf(gone) != null) RosterOf(gone).Leave(gone);
        SortRaids();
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
        var parties = RosterOf(me);
        if (target == null && act is PartyAct.Kick or PartyAct.Promote or PartyAct.RaidKick or PartyAct.Move) { Tell([guest], $"{name} is not online."); return; }
        var parting = act is PartyAct.Kick or PartyAct.RaidKick ? target : act == PartyAct.Leave ? me : null;
        var fellows = parting == null ? [] : With(parting);
        if (act == PartyAct.Loot && second == nameof(RaidLoot.Dkp) && !(parties.MayDkp = _store.GuildOf(guest.Character) != null)) { Tell([guest], "Only the leader of a raid who is in a guild can set DKP."); return; }
        bool done = act switch
        {
            PartyAct.CreateGroup => parties.CreateGroup(me),
            PartyAct.Kick => parties.Kick(me, target!),
            PartyAct.Leave => parties.Leave(me),
            PartyAct.Promote => parties.Promote(me, target!),
            PartyAct.CreateRaid => parties.CreateRaid(me),
            PartyAct.RaidKick => parties.RaidKick(me, target!),
            PartyAct.Move => parties.Move(me, target!, number, Find(second)),
            PartyAct.Loot => Enum.TryParse<RaidLoot>(second, out var mode) && Enum.IsDefined(mode) && parties.SetLoot(me, mode, number),
            PartyAct.Dice => Dice(me, number),
            PartyAct.Disband => parties.DisbandRaid(me),
            _ => throw new InvalidDataException("That is nothing a group can do."),
        };
        SortRaids();
        if (done && act == PartyAct.Loot) BeginDkp(guest, parties);
        if (done && parting != null)
        {
            fellows.ExceptWith(With(parting));
            fellows.Remove(parting);
            if (fellows.Count > 0) LeavePartyCopies(parting, fellows, kicked: act != PartyAct.Leave);
        }
        if (!done) Tell([guest], _partyNews);
        else News(before.Union(With(me)).Append(me).Distinct());
        TellParties();
    }

    private bool Dice(CharacterState me, int number) { RosterOf(me).SetDice(me, number); return true; }

    // ------------------------------------------------------------------------------------------------ invitations

    private void Ask(Guest guest, CharacterState me, CharacterState? target, string name, bool raid)
    {
        var parties = RosterOf(me);
        var own = parties.Of(me);
        var theirs = target == null ? null : PartyOf(target);
        // A raid takes whole groups, and their leader answers for them.
        if (raid && theirs?.Leader is { } leader && theirs != own) target = GuestOf(IdOf(leader)) != null ? leader : theirs.Members.Find(m => GuestOf(IdOf(m)) != null) ?? leader;
        string? problem =
            target == null || GuestOf(IdOf(target)) is { } unseen && !Sees(guest.Keeper ?? guest, unseen) ? $"{name} is not online."
            : SomeoneOf(IdOf(target)) == null ? $"{target.Name} has lost the connection."
            : target == me ? "You cannot invite yourself."
            : (guest.Keeper ?? guest).Look is { } asks && GuestOf(IdOf(target))?.Look is { } asked && PlayerTeams.AreApart(Teams, asks, asked) ? $"{target.Name} belongs to another team."
            : raid && parties.RaidLeader != null && parties.RaidLeader != me ? "Only the raid leader can invite to the raid."
            : InRaid(target) && (raid || !InRaid(me) || RosterOf(target) != parties) ? $"{target.Name} is already in a raid."
            : !raid && theirs != null ? $"{target.Name} is already in a group."
            : !raid && own != null && own.Leader != me ? "Only your group leader can invite."
            : !raid && own?.Members.Count >= 6 ? "Your group is full."
            : raid && parties.Raiders.Count() >= PartyRoster.MostRaiders ? "The raid is full."
            : _offers.TryGetValue(IdOf(target), out var pending) && pending.Until > Now && pending.From != guest.Id ? $"{target.Name} is thinking about another invitation." : null;
        if (problem != null) { Tell([guest], problem); return; }
        // Whoever is in the group already need not be asked.
        if (raid && theirs != null && theirs == own) { parties.RaidInvite(me, target!); SortRaids(); News(With(me)); TellParties(); return; }
        ushort to = IdOf(target);
        if (GuestOf(to) == null)
        {
            // Test players always say yes.
            if (raid && parties != _loose) parties.Take(_loose, target!);
            bool done = raid ? parties.RaidInvite(me, target!) : parties.Invite(me, target!);
            SortRaids();
            if (done) News(With(me));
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
        string detail = raid ? $"{Math.Max(1, RosterOf(leader).Raiders.Count())} of {PartyRoster.MostRaiders} raid spots taken" : $"{PartyOf(leader)?.Members.Count ?? 1} of 6 group spots taken";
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
        var parties = RosterOf(from);
        // Raids changed while they were thinking.
        if (InRaid(me)) { Tell([guest], "You are already in a raid."); return; }
        if (parties != _loose && offer.Raid) parties.Take(_loose, me);
        else if (parties != _loose && _loose.Of(me) != null) { Tell([guest], "You are already in a group."); return; }
        bool done = offer.Raid ? parties.RaidInvite(from, me) : parties.Invite(from, me);
        SortRaids();
        News(done ? With(me) : [me, from]);
        TellParties();
    }

    private void SweepOffers()
    {
        foreach (ushort to in _offers.Where(o => o.Value.Until < Now).Select(o => o.Key).ToList()) Withdraw(to);
    }

    // ------------------------------------------------------------------------------------------------ telling

    private bool _partiesChanged;

    /// <summary>
    /// Everyone hears of it at the end of this round. A raid of 24 comes about in 23 steps, and its whole list after each of them
    /// would be more than a game can take in at once.
    /// </summary>
    private void TellParties() => _partiesChanged = true;

    /// <summary>Sends everyone their group and raid, if it is different from what they know.</summary>
    private void SendParties()
    {
        if (!_partiesChanged) return;
        _partiesChanged = false;
        foreach (var guest in _guests.Values.Where(g => g.Playing).ToList())
        {
            if (!_people.TryGetValue(guest.Id, out var me)) continue;
            byte[] data = Wire.Pack(Msg.Party, w => WriteParty(w, me, BotsOf(guest).Select(b => _people[b.Id]).ToList()));
            if (_partyTold.TryGetValue(guest.Id, out var known) ? known.AsSpan().SequenceEqual(data) : PartyOf(me) == null && !InRaid(me) && !BotsOf(guest).Any(b => PartyOf(_people[b.Id]) != null || InRaid(_people[b.Id]))) continue;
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
        // The raid of the player, or else the one that their test players are in.
        var parties = InRaid(me) ? RosterOf(me) : bots.Where(InRaid).Select(RosterOf).FirstOrDefault();
        bool raid = parties != null;
        w.Write(raid);
        People(InRaid(me) ? [] : _loose.Of(me)?.Members ?? []);
        var others = bots.Where(b => !raid || RosterOf(b) != parties).Select(PartyOf).OfType<Party>().Distinct().Where(g => g != PartyOf(me)).ToList();
        w.Write((byte)others.Count);
        foreach (var group in others) People(group.Members);
        if (parties == null) return;
        foreach (var group in parties.Groups) People(group.Members);
        People(parties.Unassigned);
        w.Write(IdOf(parties.RaidLeader));
        w.Write((byte)parties.Mode);
        w.Write(parties.Dice);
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
        if (most == 0 || !_people.TryGetValue(most, out var person) || !InRaid(person) || RosterOf(person) is not { } parties || parties.Mode is RaidLoot.Free or RaidLoot.Dkp) return most;
        _partyNews.Clear();
        var winner = parties.Mode == RaidLoot.Leader ? parties.RaidLeader : parties.Winner();
        News(parties.Raiders);
        ushort won = IdOf(winner);
        if (_bots.ContainsKey(won)) won = Keeper(won);
        return here.Contains(won) ? won : most;
    }
}
