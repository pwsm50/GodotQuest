using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;

namespace CampCheck.Net;

// Points for raids (DKP): what each member of a guild has earned and paid, and the auctions for what a raid wins with them. The books, the items
// that wait and every bid are the server's. A game hears only what its player may know. docs/reference/dkp.md.
internal sealed partial class GameServer
{
    private const double DkpNewsSeconds = .25;
    /// <summary>A raid that forms again within this time goes on with the same page of the book.</summary>
    private const long SameRaidSeconds = 3 * 3600;

    /// <summary>The raids that play for points, with their guild and the page in its book.</summary>
    private readonly Dictionary<PartyRoster, (Guild Guild, int Raid)> _dkpRaids = new();
    /// <summary>When the ones who keep the points were last reminded, by raid.</summary>
    private readonly Dictionary<int, long> _reminded = new();
    /// <summary>Guilds whose points or items look different now.</summary>
    private readonly HashSet<Guild> _dkpNews = [], _lotNews = [];
    private double _nextDkpNews;
    /// <summary>Everybody who has been in each raid since it began, with their names, and by the number of their connection. Whoever has lost it is still in here.</summary>
    private readonly Dictionary<PartyRoster, Dictionary<string, string>> _raidedWith = [];
    private readonly Dictionary<ushort, string> _knownAs = [];

    private static long NowMs => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    private bool KeepsDkp(Guild guild, string character) => MayOf(guild, character).HasFlag(GuildMay.Dkp) || _store.DkpOf(guild).Trackers.Contains(character) && IsIn(guild, character);
    private static bool IsIn(Guild guild, string character) => guild.Members.Exists(m => m.Character == character);
    private IEnumerable<Guest> Keepers(Guild guild) => Present(guild).Where(g => KeepsDkp(guild, g.Character));
    private static string Points(int amount) => $"{amount} DKP";

    /// <summary>The server may have stopped between writing down who gets an item and sending it.</summary>
    private void OpenDkp()
    {
        foreach (var guild in _store.Guilds)
            // Mythical items have a note of their own, see OpenRelic.
            foreach (var lot in _store.DkpOf(guild).Lots.Where(l => l.Sold != "" || Relic.Is(l.Item) && _relic.Taken(Relic.NumberOf(l.Item))).ToList())
            {
                if (lot.Sold != "" && !IsTest(lot.Sold) && _store.NextDue(lot.Sold) <= lot.Due) _store.Owe(lot.Sold, Won(lot));
                _store.DkpOf(guild).Lots.Remove(lot);
                _store.SaveDkp(guild);
            }
    }

    private static byte[] Won(DkpLot lot) => Wire.Pack(Msg.Dropped, w => { w.Write((byte)DropNews.Won); GameplaySession.WriteDropped(w, new InventoryItem { Id = lot.Item, Count = lot.Count }, 0); });

    /// <summary>Saves the book and soon shows it to those who are looking.</summary>
    private bool DkpChanged(Guild guild)
    {
        _dkpNews.Add(guild);
        // A balance is beside each bid.
        return LotsChanged(guild);
    }

    /// <summary>A full disk must not stop the zone in which something has just died, so this only says that it went wrong.</summary>
    private bool LotsChanged(Guild guild)
    {
        _lotNews.Add(guild);
        try { _store.SaveDkp(guild); return true; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Log($"The DKP of {guild.Name} could not be written to the disk: {ex.Message}"); return false; }
    }

    private void SendDkpNews(double now)
    {
        if (now < _nextDkpNews || _dkpNews.Count + _lotNews.Count == 0) return;
        _nextDkpNews = now + DkpNewsSeconds;
        foreach (var guild in _dkpNews.Where(_store.Guilds.Contains))
            foreach (var guest in Present(guild))
            {
                if (guest.WatchesDkp != null) ShowDkp(guest, guild);
                if (guest.WatchesAwards) ShowSheet(guest, guild);
            }
        if (_lotNews.Count > 0) foreach (var guest in _guests.Values.Where(g => g.Playing).ToList()) TellLots(guest);
        _dkpNews.Clear();
        _lotNews.Clear();
    }

    // ------------------------------------------------------------------------------------------------ raids and kills

    private List<Guest> RaidersOf(PartyRoster parties) => parties.Raiders.Select(p => GuestOf(IdOf(p))).OfType<Guest>().Where(g => g.Character != "").ToList();
    private PartyRoster? RaidWith(Guest guest) => _people.TryGetValue(guest.Id, out var person) && InRaid(person) ? RosterOf(person) : null;

    /// <summary>The leader has chosen how loot goes. With points, the raid gets its page in the book of their guild.</summary>
    private void BeginDkp(Guest leader, PartyRoster parties)
    {
        if (parties.Mode != RaidLoot.Dkp || _store.GuildOf(leader.Character) is not { } guild) return;
        PageOf(guild, parties, leader.Zone);
        DkpChanged(guild);
        if (!Keepers(guild).Any(RaidersOf(parties).Contains)) Tell([leader], "Nobody in this raid keeps the guild's DKP. The guild leader can give a rank or a member that permission.");
    }

    private DkpRaid PageOf(Guild guild, PartyRoster? parties, string zone)
    {
        var book = _store.DkpOf(guild);
        if (parties != null && _dkpRaids.TryGetValue(parties, out var known) && known.Guild == guild && book.Raids.Find(r => r.Id == known.Raid) is { } own) { own.Last = Today; return own; }
        var page = book.Raids.LastOrDefault(r => r.Last > Today - SameRaidSeconds && (parties == null || !_dkpRaids.Any(d => d.Value == (guild, r.Id) && _raids.Contains(d.Key))));
        if (page == null) book.Raids.Add(page = new DkpRaid { Id = book.NewId, Name = ZoneName(ZoneCopy.CodeOf(zone)), At = Today });
        page.Last = Today;
        if (parties != null) _dkpRaids[parties] = (guild, page.Id);
        return page;
    }

    /// <summary>Which guild a raid plays for: the one it was set to, or else its leader's.</summary>
    private Guild? GuildOfRaid(PartyRoster parties)
        => _dkpRaids.TryGetValue(parties, out var known) && _store.Guilds.Contains(known.Guild) ? known.Guild : GuestOf(IdOf(parties.RaidLeader)) is { } leader ? _store.GuildOf(leader.Character) : null;

    private static string Note(DkpBook book, Guest guest) { book.Names[guest.Character] = guest.Look!.Name; return guest.Character; }

    /// <summary>See <see cref="SharedZone.Auction"/>.</summary>
    private List<InventoryItem>? Auction(string zone, SpawnedNpc npc, IReadOnlyCollection<ushort> shares, ushort looter, LootRoll left, IReadOnlyList<int> mythical, IReadOnlyCollection<ushort> fought)
    {
        if (!_people.TryGetValue(looter, out var person) || !InRaid(person) || RosterOf(person) is not { } parties || GuildOfRaid(parties) is not { } guild) return null;
        var book = _store.DkpOf(guild);
        bool bids = parties.Mode == RaidLoot.Dkp, boss = npc.Def.IsRaidBoss;
        // A guild that has never touched its points hears nothing of them.
        if (!bids && (!boss || book.Entries.Count == 0 && book.Rules == new DkpRules() && book.Bosses.Count == 0)) return null;
        var raiders = RaidersOf(parties);
        var all = raiders.Select(g => Note(book, g)).ToList();
        if (boss)
        {
            var took = TookPart(parties, book, fought.Concat(shares));
            // Whoever has died or lost the connection may have the loot too.
            all = all.Union(took).ToList();
            CountKill(guild, book, parties, npc, zone, raiders, took);
        }
        if (!bids || !boss && book.Rules.Scope == DkpScope.Bosses) return null;
        // Nobody would ever see the oldest ones again.
        if (book.Lots.Count >= DkpBook.MostLots) return null;
        bool Worthy(InventoryItem i) => boss || book.Rules.Scope == DkpScope.Everything || ItemDatabase.Get(i.Id) is { } item && (item.IsMagic || item.IsLore || item.IsNoDrop);
        var things = left.Drops.Where(d => !Relic.Is(d.Id)).ToList();
        var sold = things.Where(Worthy).ToList();
        if (sold.Count == 0 && mythical.All(_relic.Taken)) return null;
        // Only those who took part in the fight can have what is mythical. The staff can add somebody, see CountIn.
        var worthy = all;
        if (Slain(npc, zone, fought, 0, mythical, "").Items is { Count: > 0 } rare && _relic.Kills[^1].Fought is { Count: > 0 } them)
        {
            worthy = all.Where(them.ContainsKey).ToList();
            if (worthy.Count == 0) { foreach (var (character, name) in them) book.Names[character] = name; worthy = [.. them.Keys]; }
            sold.AddRange(rare.Select(DroppedItems.FindId).OfType<string>().Select(i => new InventoryItem { Id = i, Count = 1 }));
        }
        if (sold.Count == 0) return null;

        var body = Remains.Of(ZoneCopy.CodeOf(zone), npc);
        var page = PageOf(guild, parties, zone);
        foreach (var thing in sold)
            book.Lots.Add(new DkpLot
            {
                Id = book.NewId, Raid = page.Id, Item = thing.Id, Count = Math.Max(1, thing.Count), From = npc.Name, Zone = zone, At = Today, Body = body,
                People = Relic.Is(thing.Id) ? [.. worthy] : [.. all],
                EndsMs = book.Rules.Starts ? NowMs + book.Rules.Seconds * 1000L : 0,
            });
        DkpChanged(guild);
        string names = string.Join(", ", sold.Select(s => ItemDatabase.Get(s.Id) is { } item ? ItemLinks.To(item) + (s.Count > 1 ? $" x{s.Count}" : "") : s.Id));
        Tell(raiders, book.Rules.Starts ? $"Bidding is open for {Spell(book.Rules.Seconds)}: {names}" : $"{npc.Name} leaves {names}. Bidding has not begun yet.");
        // Coins need no bids.
        var here = raiders.Where(g => g.Zone == zone).ToList();
        if (left.Copper > 0 && here.Count > 0)
            for (int i = 0; i < here.Count; i++)
                if (left.Copper / here.Count + (i < left.Copper % here.Count ? 1 : 0) is > 0 and var share) Owe(here[i], Msg.Split, w => { w.Write(npc.Name); w.Write(share); });
        return things.Except(sold).ToList();
    }

    /// <summary>Once a second, and when a boss dies: who is in which raid.</summary>
    private void NoteRaiders()
    {
        foreach (var gone in _raidedWith.Keys.Except(_raids).ToList()) _raidedWith.Remove(gone);
        foreach (var raid in _raids)
        {
            if (!_raidedWith.TryGetValue(raid, out var with)) _raidedWith[raid] = with = [];
            foreach (var guest in RaidersOf(raid)) with[_knownAs[guest.Id] = guest.Character] = guest.Look!.Name;
        }
    }

    /// <summary>The raiders among those who fought, wherever they are now.</summary>
    private List<string> TookPart(PartyRoster parties, DkpBook book, IEnumerable<ushort> fought)
    {
        NoteRaiders();
        var with = _raidedWith.GetValueOrDefault(parties) ?? [];
        var took = fought.Select(id => _knownAs.GetValueOrDefault(id, "")).Where(with.ContainsKey).Distinct().ToList();
        foreach (string character in took) book.Names[character] = with[character];
        return took;
    }

    /// <summary>A boss that counts has died. The points go out at once, or whoever keeps them is asked.</summary>
    private void CountKill(Guild guild, DkpBook book, PartyRoster parties, SpawnedNpc npc, string zone, List<Guest> raiders, List<string> took)
    {
        string here = ZoneCopy.CodeOf(zone), home = npc.Def.HomeZone ?? here;
        if (!book.Counts(home, npc.Name)) return;
        var kill = new DkpKill { Id = book.NewId, Raid = PageOf(guild, parties, zone).Id, Name = npc.Name, Zone = here, Home = home, At = Today, People = took };
        book.Kills.Add(kill);
        if (book.Kills.Count > DkpBook.MostKills) book.Kills.RemoveAt(0);
        int worth = book.WorthOf(home, npc.Name);
        var gets = took.Where(c => IsIn(guild, c)).ToList();
        if (book.Rules.Auto && worth > 0 && gets.Count > 0)
        {
            var entry = new DkpEntry { Kind = DkpKind.Tick, Raid = kill.Raid, Title = kill.Name, Place = kill.Zone, Shares = gets.ToDictionary(c => c, _ => worth) };
            Enter(guild, book, "", entry);
            kill.Entry = entry.Id;
            TellEarned(book, gets, worth, kill.Name);
            Tell(Keepers(guild).Where(raiders.Contains), $"{Points(worth)} each for {gets.Count}, for {kill.Name}.");
        }
        else foreach (var keeper in Keepers(guild).Where(raiders.Contains).ToList())
        {
            Tell([keeper], $"You can award DKP for {npc.Name}: /dkp award");
            Send(keeper, Msg.DkpKill, w => w.Write(kill.Id));
        }
        DkpChanged(guild);
    }

    private void TellEarned(DkpBook book, List<string> gets, int amount, string title)
    {
        foreach (string character in gets) if (GuestPlaying(character) is { } them) Tell([them], $"You earn {Points(amount)} for {title}. You have {book.BalanceOf(character)} now.");
    }

    private static string Spell(int seconds) => seconds % 60 == 0 ? $"{seconds / 60} {(seconds == 60 ? "minute" : "minutes")}" : seconds < 60 ? $"{seconds} seconds" : $"{seconds / 60}:{seconds % 60:00} minutes";

    /// <summary>Once a second: bidding that is over, raids that are gone, and reminders.</summary>
    private void SweepDkp()
    {
        foreach (var gone in _dkpRaids.Where(d => !_raids.Contains(d.Key) || !_store.Guilds.Contains(d.Value.Guild)).Select(d => d.Key).ToList()) _dkpRaids.Remove(gone);
        NoteRaiders();
        long now = NowMs;
        foreach (var guild in _store.Guilds)
        {
            var over = _store.DkpOf(guild).Lots.Where(l => !l.Closed && l.EndsMs > 0 && l.EndsMs <= now).ToList();
            if (over.Count > 0) CloseLots(guild, over);
        }
        foreach (var (parties, (guild, id)) in _dkpRaids)
        {
            var book = _store.DkpOf(guild);
            if (parties.Mode != RaidLoot.Dkp || book.Rules.RemindMinutes == 0 || book.Raids.Find(r => r.Id == id) is not { } page) continue;
            long last = Math.Max(Math.Max(page.At, _reminded.GetValueOrDefault(id)), book.Counting.Where(e => e.Kind == DkpKind.Tick && e.Raid == id).Select(e => e.At).DefaultIfEmpty().Max());
            if (Today - last < book.Rules.RemindMinutes * 60L) continue;
            _reminded[id] = Today;
            Tell(Keepers(guild).Where(RaidersOf(parties).Contains), $"The last DKP award was {book.Rules.RemindMinutes} minutes ago: /dkp award");
        }
    }

    private void CloseLots(Guild guild, List<DkpLot> lots)
    {
        foreach (var lot in lots) (lot.Closed, lot.EndsMs) = (true, Math.Min(lot.EndsMs == 0 ? NowMs : lot.EndsMs, NowMs));
        DkpChanged(guild);
        var book = _store.DkpOf(guild);
        foreach (var lot in lots)
            Tell(Keepers(guild), $"Bidding on {LinkTo(lot)} is over. " + (Ranked(book, lot).FirstOrDefault() is { Value: { } best } top ? $"{book.NameOf(top.Key)} bids the most: {Points(best.Amount)}. It is yours to confirm." : "Nobody wants it."));
    }

    private static string LinkTo(DkpLot lot) => ItemDatabase.Get(lot.Item) is { } item ? ItemLinks.To(item) : lot.Item;

    /// <summary>The highest bid first. Of the same amount, the one that came first.</summary>
    private static IEnumerable<KeyValuePair<string, DkpBid>> Ranked(DkpBook book, DkpLot lot) => lot.Bids.OrderByDescending(b => b.Value.Amount).ThenBy(b => b.Value.AtMs);

    // ------------------------------------------------------------------------------------------------ telling

    /// <summary>The items that wait, of every guild whose raids this player belongs to.</summary>
    private void TellLots(Guest guest)
    {
        var own = _store.GuildOf(guest.Character);
        bool keeps = own != null && KeepsDkp(own, guest.Character);
        var all = new List<DkpLots>();
        foreach (var guild in _store.Guilds)
        {
            var book = _store.DkpOf(guild);
            bool decides = guild == own && keeps;
            var lots = book.Lots.Where(l => l.Sold == "" && (decides || l.People.Contains(guest.Character))).ToList();
            if (lots.Count == 0) continue;
            var totals = decides ? book.Totals() : null;
            int Has(string character) => DkpBook.Clamped(totals!.GetValueOrDefault(character)?.Balance ?? 0);
            all.Add(new(guild.Name, decides, guild == own ? book.BalanceOf(guest.Character) : 0, book.Rules.LeastBid, book.Rules.Seconds, lots.Select(l => new DkpLots.Lot(l.Id, l.Item, l.Count, l.From, ZoneCopy.CodeOf(l.Zone),
                l.Closed ? 0 : l.EndsMs == 0 ? -1 : (int)Math.Clamp(l.EndsMs - NowMs, 1, int.MaxValue), l.Bids.GetValueOrDefault(guest.Character)?.Amount ?? -1, guild == own && l.People.Contains(guest.Character), l.People.Contains(guest.Character),
                !decides ? [] : Ranked(book, l).Select(b => new DkpLots.Bid(book.NameOf(b.Key), b.Value.Amount, Has(b.Key))).ToList(),
                !decides ? [] : l.People.Select(book.NameOf).Order().ToList())).ToList()));
        }
        if (all.Count == 0 && !guest.KnowsLots) return;
        guest.KnowsLots = all.Count > 0;
        Send(guest, Msg.DkpLoot, w => w.WriteAs(all));
    }

    private void ShowDkp(Guest guest, Guild guild)
    {
        var book = _store.DkpOf(guild);
        string me = guest.Character;
        bool keeps = KeepsDkp(guild, me), all = keeps || book.Rules.Open;
        string who = all && guild.Named(guest.WatchesDkp ?? "") is { } asked ? asked.Character : me;
        var totals = book.Totals();
        var (lately, longer) = (book.Attendance(Today - 30 * 86400L), book.Attendance(Today - 90 * 86400L));
        var people = guild.Members.Where(m => all || m.Character == me).Select(m =>
        {
            var sums = totals.GetValueOrDefault(m.Character) ?? new();
            return new DkpView.Person(m.Name, m.Class, DkpBook.Clamped(sums.Balance), DkpBook.Clamped(sums.Earned), DkpBook.Clamped(sums.Spent), lately.GetValueOrDefault(m.Character), longer.GetValueOrDefault(m.Character), book.Trackers.Contains(m.Character));
        }).ToList();
        string Name(string character) => guild.Members.Find(m => m.Character == character)?.Name ?? book.NameOf(character);
        DkpView.Deed Deed(DkpEntry e)
        {
            // Without the right to see others, only what concerned the player says how much.
            int? amount = !all && !e.Shares.ContainsKey(me) ? null : e.Kind switch
            {
                DkpKind.Item => -e.Shares.Values.FirstOrDefault(), DkpKind.Tick => e.Shares.Values.FirstOrDefault(), _ => all ? e.Shares.Values.Sum() : e.Shares[me],
            };
            return new(e.Id, e.Kind, e.At, e.Title, e.Place, e.Item, e.Count, e.Winner == "" ? "" : Name(e.Winner), amount, e.Shares.Count, all ? e.Shares.Keys.Select(Name).Order().ToList() : [], e.By, e.Void);
        }
        var deeds = book.Entries.ToLookup(e => e.Raid);
        var raids = book.Raids.Where(r => deeds.Contains(r.Id)).TakeLast(DkpView.MostRaids).Reverse()
            .Select(r => new DkpView.Raid(r.Id, r.Name, r.At, deeds[r.Id].OrderBy(e => e.At).ThenBy(e => e.Id).Select(Deed).ToList())).ToList();
        var pages = book.Raids.ToDictionary(r => r.Id, r => r.Name);
        long balance = 0;
        var history = new List<DkpView.Line>();
        foreach (var e in book.Entries.Where(e => e.Shares.ContainsKey(who)))
        {
            if (!e.Void) balance += e.Shares[who];
            history.Add(new(e.Id, e.Kind, e.At, e.Title, pages.GetValueOrDefault(e.Raid, ""), e.Item, e.Shares[who], DkpBook.Clamped(balance), e.Void));
        }
        history.Reverse();
        var view = new DkpView(book.Rules, keeps, MayOf(guild, me).HasFlag(GuildMay.DkpRules), people, raids, Name(who), history.Take(DkpView.MostLines).ToList(), book.Bosses);
        Send(guest, Msg.DkpPage, w => w.WriteAs(view));
    }

    /// <summary>Everybody who can get an award now, and for each boss those who were there.</summary>
    private void ShowSheet(Guest guest, Guild guild)
    {
        if (!KeepsDkp(guild, guest.Character)) return;
        var book = _store.DkpOf(guild);
        var parties = RaidWith(guest);
        // A raid of others is none of this guild's.
        if (parties != null && GuildOfRaid(parties) != guild && !RaidersOf(parties).Any(g => g != guest && IsIn(guild, g.Character))) parties = null;
        var raiders = parties == null ? [] : RaidersOf(parties);
        var page = parties != null && _dkpRaids.TryGetValue(parties, out var known) ? known.Raid : parties == null ? book.Raids.LastOrDefault(r => r.Last > Today - SameRaidSeconds)?.Id ?? 0 : 0;
        DkpSheet.Person Person(string character, bool raids)
        {
            var member = guild.Members.Find(m => m.Character == character);
            var there = GuestPlaying(character);
            return new(member?.Name ?? there?.Look?.Name ?? book.NameOf(character), member?.Class ?? there?.Look?.Class ?? 0, there is { } g && Sees(guest, g) ? ZoneCopy.CodeOf(g.Zone) : "", member != null, raids);
        }
        // Whoever waits at home can be ticked too.
        List<DkpSheet.Person> With(List<string> raid) => [.. raid.Select(c => Person(c, true)).OrderBy(p => p.Name), .. Present(guild).Where(g => !raid.Contains(g.Character) && Sees(guest, g)).Select(g => Person(g.Character, false)).OrderBy(p => p.Name)];
        string zone = ZoneCopy.CodeOf(guest.Zone), place = ZoneName(zone);
        List<DkpSheet.Part> parts = [new(0, 0, place, zone, Today, book.Amounts.TryGetValue(place, out int usual) ? usual : book.Amounts.GetValueOrDefault("*"), With(raiders.Select(g => g.Character).ToList()))];
        foreach (var kill in book.Kills.Where(k => k.Raid == page).Reverse())
        {
            var given = book.Entries.Find(e => e.Id == kill.Entry && !e.Void);
            parts.Add(new(kill.Id, given?.Id ?? 0, kill.Name, kill.Zone, kill.At, given?.Shares.Values.FirstOrDefault() ?? (book.WorthOf(kill.Home, kill.Name) is > 0 and int worth ? worth : book.Amounts.GetValueOrDefault("*boss")),
                given == null ? With(kill.People) : [.. given.Shares.Keys.Select(c => Person(c, true)).OrderBy(p => p.Name), .. With(kill.People).Where(p => !given.Shares.Keys.Any(c => Person(c, true).Name == p.Name)).Select(p => p with { Raids = false })]));
        }
        Send(guest, Msg.DkpPeople, w => w.WriteAs(new DkpSheet(parties == null ? "" : book.Raids.Find(r => r.Id == page)?.Name ?? place, parts)));
    }

    // ------------------------------------------------------------------------------------------------ what members want

    /// <summary>Does what a member wants with the points, or says why not.</summary>
    private string? ActOnDkp(Guest guest, Guild guild, GuildMember me, string text, BinaryReader r)
    {
        var act = (DkpAct)r.ReadByte();
        var book = _store.DkpOf(guild);
        switch (act)
        {
            case DkpAct.Watch:
                guest.WatchesDkp = r.ReadBoolean() ? text : null;
                if (guest.WatchesDkp != null) ShowDkp(guest, guild);
                return null;
            case DkpAct.Bid: return Bid(guest, guild, book, r.ReadInt32(), r.ReadInt32());
            case DkpAct.Rules or DkpAct.Tracker or DkpAct.Decay or DkpAct.Boss:
                return MayOf(guild, me.Character).HasFlag(GuildMay.DkpRules) ? ChangeDkpRules(guild, book, me, act, text, r) : "Your rank may not change the rules for DKP.";
        }
        if (!KeepsDkp(guild, me.Character)) return "You may not keep the guild's DKP.";
        switch (act)
        {
            case DkpAct.Sheet:
                guest.WatchesAwards = r.ReadBoolean();
                if (guest.WatchesAwards) ShowSheet(guest, guild);
                return null;
            case DkpAct.Start or DkpAct.Close or DkpAct.Give or DkpAct.Release or DkpAct.ReleaseUnwanted: return ActOnLot(guild, book, me, act, text, r);
            case DkpAct.Award or DkpAct.EditTick: return Award(guest, guild, book, me, act, text, r);
            case DkpAct.Adjust:
                int change = r.ReadInt32();
                string why = Short(r.ReadShort(Wire.MaxChat), Guild.MostNote);
                if (guild.Named(text) is not { } member) return $"{text} is not in your guild.";
                if (change is 0 or > DkpRules.MostPoints or < -DkpRules.MostPoints) return "That is no amount of DKP.";
                if (why == "") return "Say what it is for.";
                book.Names[member.Character] = member.Name;
                Enter(guild, book, me, new DkpEntry { Kind = DkpKind.Adjust, Title = why, Shares = { [member.Character] = change } });
                if (GuestPlaying(member.Character) is { } them) Tell([them], $"{me.Name} {(change > 0 ? "gives you" : "takes")} {Points(Math.Abs(change))}{(change > 0 ? "" : " from you")}: {why}");
                return null;
        }
        int id = r.ReadInt32();
        if (book.Entries.Find(e => e.Id == id) is not { } entry) return "That entry does not exist any more.";
        switch (act)
        {
            case DkpAct.Void:
                entry.Void = !entry.Void;
                guild.Note($"{me.Name} {(entry.Void ? "took back" : "put back")} the DKP for {entry.Title}.");
                break;
            case DkpAct.Price:
                int price = r.ReadInt32();
                if (entry.Kind != DkpKind.Item || !IsAmount(price)) return "That is no price.";
                if (entry.Shares.Count == 0) return $"{book.NameOf(entry.Winner)} was not in the guild and paid nothing.";
                int was = -entry.Shares[entry.Winner];
                if (was == price) return null;
                if (!entry.Void && price - was > Math.Max(0, book.BalanceOf(entry.Winner))) return $"{book.NameOf(entry.Winner)} has only {Points(book.BalanceOf(entry.Winner))} left.";
                entry.Shares[entry.Winner] = -price;
                guild.Note($"{me.Name} changed the price of {entry.Title} for {book.NameOf(entry.Winner)} from {was} to {price} DKP.");
                break;
            default: throw new InvalidDataException("That is nothing to do with points.");
        }
        DkpChanged(guild);
        GuildChanged(guild);
        return null;
    }

    private static bool IsAmount(int points) => points is >= 0 and <= DkpRules.MostPoints;

    /// <summary>False when it is not on the disk.</summary>
    private bool Enter(Guild guild, DkpBook book, GuildMember by, DkpEntry entry) => Enter(guild, book, by.Name, entry);
    private bool Enter(Guild guild, DkpBook book, string by, DkpEntry entry)
    {
        (entry.Id, entry.At, entry.By) = (book.NewId, Today, by);
        book.Entries.Add(entry);
        if (book.Raids.Find(p => p.Id == entry.Raid) is { } page) page.Last = Today;
        return DkpChanged(guild);
    }

    private string? ChangeDkpRules(Guild guild, DkpBook book, GuildMember me, DkpAct act, string text, BinaryReader r)
    {
        switch (act)
        {
            case DkpAct.Rules:
                if (r.ReadAs<DkpRules>(Wire.MaxThings) is not { } wanted) return null;
                var was = book.Rules;
                book.Rules = wanted.Sound;
                if (book.Rules == was) return null;
                if (was.Open != book.Rules.Open) Tell(Present(guild), book.Rules.Open ? $"{me.Name} lets every member see everybody's DKP." : $"{me.Name} hides the DKP of others from the members.");
                guild.Note($"{me.Name} changed the rules for DKP.");
                break;
            case DkpAct.Boss:
                bool counts = r.ReadBoolean();
                // Less than nothing leaves the amounts as they are.
                int points = r.ReadInt32(), many = r.ReadUInt16();
                if (many > 200 || points > DkpRules.MostPoints) throw new InvalidDataException("That is nothing to settle about bosses.");
                for (; many > 0; many--)
                {
                    string key = DkpBoss.KeyOf(Short(text, 60), Short(r.ReadShort(Wire.MaxChat), 60));
                    var known = book.Bosses.GetValueOrDefault(key) ?? new();
                    (known.Skips, known.Amount) = (!counts, points < 0 ? known.Amount : points);
                    if (counts && known.Amount == 0) book.Bosses.Remove(key);
                    else if (book.Bosses.Count < DkpBook.MostBosses) book.Bosses[key] = known;
                }
                string line = $"{me.Name} changed which bosses count in {ZoneName(text)}, or for how much.";
                if (guild.Deeds.LastOrDefault()?.Text != line) guild.Note(line);
                break;
            case DkpAct.Tracker:
                if (guild.Named(text) is not { } member) return $"{text} is not in your guild.";
                if (!book.Trackers.Remove(member.Character)) book.Trackers.Add(member.Character);
                bool now = book.Trackers.Contains(member.Character);
                Tell(Present(guild), now ? $"{member.Name} now keeps the guild's DKP." : $"{member.Name} no longer keeps the guild's DKP.");
                guild.Note($"{me.Name} made {member.Name} {(now ? "" : "no longer ")}a DKP tracker.");
                DkpChanged(guild);
                GuildChanged(guild);
                Retitle([member.Character]);
                return null;
            default:
                int percent = r.ReadInt32();
                if (percent is < 1 or > 100) return "Choose 1 to 100 percent.";
                var shares = guild.Members.Select(m => (m, Loses: (int)((long)Math.Max(0, book.BalanceOf(m.Character)) * percent / 100))).Where(s => s.Loses > 0).ToList();
                if (shares.Count == 0) return "Nobody has enough DKP for that.";
                foreach (var (m, _) in shares) book.Names[m.Character] = m.Name;
                Enter(guild, book, me, new DkpEntry { Kind = DkpKind.Decay, Title = $"{percent}% decay", Shares = shares.ToDictionary(s => s.m.Character, s => -s.Loses) });
                Tell(Present(guild), $"{me.Name} takes {percent}% of everybody's DKP away.");
                guild.Note($"{me.Name} took {percent}% of everybody's DKP away.");
                break;
        }
        DkpChanged(guild);
        GuildChanged(guild);
        return null;
    }

    /// <summary>Gives points to everybody who is ticked, or changes who got them and how many.</summary>
    private string? Award(Guest guest, Guild guild, DkpBook book, GuildMember me, DkpAct act, string title, BinaryReader r)
    {
        int id = r.ReadInt32(), amount = r.ReadInt32(), count = r.ReadUInt16();
        if (count > Guild.MostMembers) throw new InvalidDataException("Those are too many names.");
        var names = Enumerable.Range(0, count).Select(_ => r.ReadShort()).ToList();
        title = Short(title, Guild.MostTitle);
        if (!IsAmount(amount) || amount == 0) return "Set how much DKP each of them gets.";
        if (title == "") return "Say what it is for.";
        var entry = act == DkpAct.EditTick ? book.Entries.Find(e => e.Id == id && e.Kind == DkpKind.Tick) : null;
        if (act == DkpAct.EditTick && entry == null) return "That award does not exist any more.";
        // Somebody who was there may have left the guild since.
        var gets = names.Select(n => guild.Named(n)?.Character ?? entry?.Shares.Keys.FirstOrDefault(c => book.NameOf(c).Equals(n, StringComparison.OrdinalIgnoreCase))).OfType<string>().Distinct().ToList();
        if (gets.Count == 0) return "Choose who gets it.";
        foreach (string character in gets) if (guild.Members.Find(m => m.Character == character) is { } m) book.Names[character] = m.Name;
        var shares = gets.ToDictionary(c => c, _ => amount);
        var kill = act == DkpAct.Award && id != 0 ? book.Kills.Find(k => k.Id == id) : null;
        if (entry != null)
        {
            (entry.Title, entry.Shares) = (title, shares);
            guild.Note($"{me.Name} changed the award for {title}: {Points(amount)} for {gets.Count}.");
            DkpChanged(guild);
            GuildChanged(guild);
            return $"Changed: {Points(amount)} each for {gets.Count}, for {title}.";
        }
        if (act == DkpAct.Award && id != 0 && kill == null) return "That kill is no longer in the list.";
        // Two who press the button at once must not pay twice.
        if (kill != null && book.Entries.Exists(e => e.Id == kill.Entry && !e.Void)) return $"There is an award for {kill.Name} already.";
        var parties = RaidWith(guest);
        if (parties != null && GuildOfRaid(parties) is { } theirs && theirs != guild) parties = null;
        var made = new DkpEntry { Kind = DkpKind.Tick, Raid = kill?.Raid ?? PageOf(guild, parties, guest.Zone).Id, Title = title, Place = kill?.Zone ?? ZoneCopy.CodeOf(guest.Zone), Shares = shares };
        Enter(guild, book, me, made);
        if (kill != null) (kill.Entry, book.Amounts["*boss"]) = (made.Id, amount);
        else book.Amounts["*"] = amount;
        book.Amounts[kill?.Name ?? ZoneName(ZoneCopy.CodeOf(guest.Zone))] = amount;
        DkpChanged(guild);
        TellEarned(book, gets, amount, title);
        return $"{Points(amount)} each for {gets.Count}, for {title}.";
    }

    private string? Bid(Guest guest, Guild guild, DkpBook book, int id, int amount)
    {
        if (book.Lots.Find(l => l.Id == id && l.Sold == "") is not { } lot) return "That item is gone.";
        if (!lot.People.Contains(guest.Character)) return "You were not there for it.";
        if (lot.EndsMs == 0) return "Bidding has not begun yet.";
        if (lot.Closed || lot.EndsMs <= NowMs) return "Bidding on that is over.";
        if (amount < 0) { if (lot.Bids.Remove(guest.Character)) LotsChanged(guild); return null; }
        int has = book.BalanceOf(guest.Character);
        if (amount < book.Rules.LeastBid) return $"The lowest bid is {Points(book.Rules.LeastBid)}.";
        if (amount > has) return $"You have only {Points(Math.Max(0, has))}.";
        // The same bid again keeps its place in the line.
        if (lot.Bids.GetValueOrDefault(guest.Character)?.Amount == amount) return null;
        Note(book, guest);
        lot.Bids[guest.Character] = new DkpBid { Amount = amount, AtMs = NowMs };
        LotsChanged(guild);
        return null;
    }

    private string? ActOnLot(Guild guild, DkpBook book, GuildMember me, DkpAct act, string text, BinaryReader r)
    {
        int id = r.ReadInt32(), number = r.ReadInt32();
        if (act == DkpAct.ReleaseUnwanted) return Release(guild, book, book.Lots.Where(l => l.Closed && l.Sold == "" && l.Bids.Count == 0 && !Relic.Is(l.Item)).ToList());
        if (book.Lots.Find(l => l.Id == id && l.Sold == "") is not { } lot) return "That item is gone.";
        switch (act)
        {
            case DkpAct.Start:
                // Also for more time, and once more after the end.
                int seconds = Math.Clamp(number, 10, DkpRules.MostSeconds);
                bool more = !lot.Closed && lot.EndsMs > 0;
                (lot.Closed, lot.EndsMs) = (false, (more ? lot.EndsMs : NowMs) + seconds * 1000L);
                DkpChanged(guild);
                Tell(lot.People.Select(GuestPlaying).OfType<Guest>(), more ? $"Bidding on {LinkTo(lot)} lasts {Spell(seconds)} longer." : $"Bidding is open for {Spell(seconds)}: {LinkTo(lot)}");
                return null;
            case DkpAct.Close:
                if (!lot.Closed) CloseLots(guild, [lot]);
                return null;
            case DkpAct.Release:
                if (Relic.Is(lot.Item)) return "Only somebody who fought for it can have that. Choose one of them.";
                return Release(guild, book, [lot]);
        }
        // Whoever decides says who gets it, whatever the bids were.
        if (!lot.Closed) return "Bidding is not over yet.";
        if (!IsAmount(number)) return "That is no price.";
        if (lot.People.Find(c => book.NameOf(c).Equals(text, StringComparison.OrdinalIgnoreCase)) is not { } winner) return $"{text} was not there for it.";
        bool member = IsIn(guild, winner);
        string name = guild.Members.Find(m => m.Character == winner)?.Name ?? book.NameOf(winner);
        if (!member && number > 0) return $"{name} is not in the guild and has no DKP. Set the price to 0.";
        if (number > 0 && number > book.BalanceOf(winner)) return $"{name} has only {Points(Math.Max(0, book.BalanceOf(winner)))}.";
        if (!_alone && !_store.Knows(winner)) return $"{name} no longer exists.";
        var item = ItemDatabase.Get(lot.Item);
        if (item?.IsLore == true && (_alone ? GuestPlaying(winner)?.Has?.Invoke(lot.Item) == true : _store.HasOne(winner, lot.Item, Won(lot)))) return $"{name} has one already, and can only have one.";
        // That one is written down by itself, and on its way when this comes back. Then the price follows.
        bool relic = Relic.Is(lot.Item);
        if (relic && !LootMythical(winner, name, Relic.NumberOf(lot.Item))) return "The server could not write that down. Nothing was given. Tell the host.";
        // On the disk before anything is given, so that it is neither lost nor there twice.
        if (!relic) (lot.Sold, lot.Due) = (winner, _store.NextDue(winner));
        var entry = new DkpEntry { Kind = DkpKind.Item, Raid = lot.Raid, Title = item?.Name ?? lot.Item, Place = lot.From, Item = lot.Item, Count = lot.Count, Winner = winner, Shares = member ? new() { [winner] = -number } : [] };
        if (!Enter(guild, book, me, entry) && !relic)
        {
            book.Entries.Remove(entry);
            (lot.Sold, lot.Due) = ("", 0);
            return "The server could not write that down. Nothing was given. Tell the host.";
        }
        if (!relic) Deliver(winner, Won(lot));
        book.Lots.Remove(lot);
        DkpChanged(guild);
        var hears = lot.People.Select(GuestPlaying).OfType<Guest>().Union(Present(guild)).ToList();
        string news = $"{name} gets {LinkTo(lot)}";
        Tell(hears.Where(g => book.Rules.Open || g.Character == winner || KeepsDkp(guild, g.Character)), $"{news} for {Points(number)}.");
        if (!book.Rules.Open) Tell(hears.Where(g => g.Character != winner && !KeepsDkp(guild, g.Character)), news + ".");
        return null;
    }

    /// <summary>Somebody has it, so nobody can bid for it any more.</summary>
    private void DropLots(int mythical)
    {
        foreach (var guild in _store.Guilds)
            if (_store.DkpOf(guild).Lots.RemoveAll(l => Relic.Is(l.Item) && Relic.NumberOf(l.Item) == mythical) > 0) DkpChanged(guild);
    }

    /// <summary>The staff say that they took part, so they may have what of that kill is up for bids. False if nothing is.</summary>
    private bool AddToLots(Relic.Kill kill, string character, string name)
    {
        bool any = false;
        foreach (var guild in _store.Guilds)
        {
            var book = _store.DkpOf(guild);
            var lots = book.Lots.Where(l => l.Sold == "" && Relic.Is(l.Item) && kill.Items.Contains(Relic.NumberOf(l.Item))).ToList();
            if (lots.Count == 0) continue;
            foreach (var lot in lots.Where(l => !l.People.Contains(character))) lot.People.Add(character);
            book.Names[character] = name;
            DkpChanged(guild);
            any = true;
        }
        return any;
    }

    /// <summary>What the server owes somebody, whether they are here or not.</summary>
    private void Deliver(string character, byte[] data)
    {
        if (GuestPlaying(character) is { } here) { Owe(here, data); return; }
        // Nobody keeps what test players have.
        if (IsTest(character)) return;
        _store.Owe(character, data);
        // The watch begins anew with them and then knows of what is on its way.
        _records.Remove(character);
    }

    /// <summary>Leaves items where they fell, for whoever takes them first.</summary>
    private string? Release(Guild guild, DkpBook book, List<DkpLot> lots)
    {
        var can = lots.Where(l => _alone ? l.Zone == _me?.Zone : _zones.ContainsKey(l.Zone)).ToList();
        if (can.Count == 0) return lots.Count == 0 ? "There is nothing without a bid." : $"Nobody is in {ZoneName(ZoneCopy.CodeOf(lots[0].Zone))} any more. Give it to somebody instead.";
        foreach (var lot in can) book.Lots.Remove(lot);
        // First the book, because a thing must not be there twice.
        DkpChanged(guild);
        foreach (var body in can.GroupBy(l => (l.Zone, l.From, l.At)))
        {
            var things = body.Select(l => new InventoryItem { Id = l.Item, Count = l.Count }).ToList();
            if (_alone) LaysAlone?.Invoke(body.First().Body, things);
            else _zones[body.Key.Zone].LayFree(body.First().Body, things);
        }
        Tell(can.SelectMany(l => l.People).Distinct().Select(GuestPlaying).OfType<Guest>(), $"Free for everybody, on the corpse: {string.Join(", ", can.Select(LinkTo))}");
        return null;
    }
}
