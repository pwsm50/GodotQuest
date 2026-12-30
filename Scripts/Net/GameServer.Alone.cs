using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;

namespace CampCheck.Net;

/// <summary>Somebody in a private world: the player or one of the test players.</summary>
/// <param name="Gets">For a test player, who has no letters to read: takes what they win.</param>
/// <param name="Has">Whether they have an item of this kind.</param>
internal sealed record LocalSeat(CharacterState Person, PlayerLook Look, Action<byte[]>? Gets, Func<string, bool> Has);

// A private world has guilds and points too. The player's own game runs this part of the server for itself: the same code with the same files, but
// without a port, zones or accounts. The session hands over who is there, and reads what would have come over the network. docs/reference/dkp.md.
internal sealed partial class GameServer
{
    /// <summary>What the ids of test players in a guild begin with. A character's id has only letters and digits.</summary>
    private const string TestMark = "test-";
    private const int TestPoints = 500;

    private readonly bool _alone;
    private Guest? _me;
    private readonly Dictionary<CharacterState, Guest> _seats = [];
    /// <summary>Items that the test players have thought about, and the bids that they are about to make.</summary>
    private readonly HashSet<int> _considered = [];
    private readonly List<(double At, int Lot, string Character, int Amount)> _plans = [];
    private double _nextAlone;

    /// <summary>A free corpse in the zone of the player.</summary>
    internal Action<Remains, List<InventoryItem>>? LaysAlone;

    private GameServer(string folder)
    {
        Name = "PrivateGuilds";
        _alone = true;
        _store = new ServerStore(folder);
        _store.Settings.Cheating = 0;
        (_opts, _cache, _assets) = (null!, "", "");
        OpenParties();
        OpenDkp();
    }

    /// <summary>For a private world. Whoever opens it frees it.</summary>
    internal static GameServer Alone(string folder) => new(folder);

    /// <summary>The player comes in.</summary>
    /// <param name="character">The id of their character.</param>
    /// <param name="arrives">Into the world, and not only into another zone.</param>
    /// <param name="settled">The number of the last thing from here that their save has.</param>
    internal void Come(string character, LocalSeat seat, string zone, bool arrives, int settled)
    {
        _store.LedgerOf(character).Last = Math.Max(_store.LedgerOf(character).Last, settled);
        _me = Sit(seat, character, zone);
        _me.Post = new();
        SendDues(_me);
        JoinGuild(_me, arrives);
    }

    private Guest Sit(LocalSeat seat, string character, string zone)
    {
        // Never the same number again, so that whoever has gone can still be told apart.
        var guest = new Guest(null!, "", Now) { Id = ++_lastId, Character = character, Zone = zone, Gets = seat.Gets, Has = seat.Has };
        guest.Look = Titled(character, seat.Look);
        _seats[seat.Person] = _guests[guest.Id] = guest;
        _people[guest.Id] = seat.Person;
        return guest;
    }

    private string IdOfTest(string name) => MyGuild?.Members.Find(m => IsTest(m.Character) && m.Name == name)?.Character ?? TestMark + name;
    private static bool IsTest(string character) => character.StartsWith(TestMark, StringComparison.Ordinal);
    private Guild? MyGuild => _me == null ? null : _store.GuildOf(_me.Character);

    /// <summary>Who is here now. A test player who was dismissed is like a player who has lost the connection.</summary>
    internal void Attend(PlayerLook mine, IReadOnlyList<LocalSeat> others, PartyRoster parties)
    {
        if (_me == null) return;
        // One change of the guild, and so one file to write, however many come or go.
        var news = new HashSet<Guild>();
        void Seen(Guest guest)
        {
            if (_store.GuildOf(guest.Character) is not { } guild) return;
            var member = guild.Members.Find(m => m.Character == guest.Character)!;
            (member.Name, member.Level, member.Class, member.Seen) = (guest.Look!.Name, guest.Look.Level, guest.Look.Class, Today);
            news.Add(guild);
        }
        foreach (var gone in _seats.Where(s => s.Value != _me && !others.Any(o => o.Person == s.Key && IdOfTest(o.Look.Name) == s.Value.Character)).ToList())
        {
            _seats.Remove(gone.Key);
            _guests.Remove(gone.Value.Id);
            _people.Remove(gone.Value.Id);
            Seen(gone.Value);
        }
        foreach (var other in others.Where(o => !_seats.ContainsKey(o.Person)))
            Seen(Sit(other, IdOfTest(other.Look.Name), _me.Zone));
        foreach (var (guest, look) in others.Select(o => (_seats[o.Person], o.Look)).Append((_me, mine)))
        {
            if (guest.Look!.Level == look.Level) continue;
            guest.Look = guest.Look with { Level = look.Level };
            Seen(guest);
        }
        foreach (var guild in news) GuildChanged(guild);
        _raids.Clear();
        if (parties.RaidLeader != null) _raids.Add(parties);
    }

    /// <summary>What the player's game would have sent to a server.</summary>
    internal void Hear(Msg kind, Action<BinaryWriter> body)
    {
        if (_me == null) return;
        using var r = Wire.Open(Wire.Pack(kind, body));
        r.ReadByte();
        HandleGuild(_me, kind, r);
    }

    /// <summary>The next thing for the player to read, or null.</summary>
    internal byte[]? NextLetter() => _me?.Post!.TryDequeue(out var data) == true ? data : null;

    /// <summary>The character is saved with everything up to this number.</summary>
    internal void Settled(int number) => _store.SettleAlone(_me!.Character, number);

    internal void Tick()
    {
        double now = Now;
        SendGuildNews(now);
        SendDkpNews(now);
        if (now < _nextAlone) return;
        _nextAlone = now + .5;
        SweepGuilds();
        SweepDkp();
        ThinkOfBids(now);
    }

    /// <summary>The raid loot rule is new.</summary>
    internal void Begin(PartyRoster parties) { if (_me != null) BeginDkp(_me, parties); }

    /// <param name="fought">Whoever took part, also those who have died or are gone.</param>
    /// <returns>What of the loot is not up for bids, or null when the points have nothing to do with it.</returns>
    internal List<InventoryItem>? KilledAlone(SpawnedNpc npc, LootRoll left, IEnumerable<ushort> fought)
        => _me == null ? null : Auction(_me.Zone, npc, [], _me.Id, left, [], fought.ToList());

    /// <summary>The number of somebody who is here, or 0.</summary>
    internal ushort NumberOf(CharacterState person) => _seats.TryGetValue(person, out var guest) ? guest.Id : (ushort)0;

    // ------------------------------------------------------------------------------------------------ the test guild

    /// <summary>The test players who belong to the player's guild.</summary>
    internal IReadOnlyList<(string Name, ClassId Class)> TestMembers => MyGuild?.Members.Where(m => IsTest(m.Character)).Select(m => (m.Name, (ClassId)m.Class)).ToList() ?? [];

    /// <summary>Gives the player a guild if they have none, and test players for it. Returns what to tell them.</summary>
    internal string FillGuild(string name, IReadOnlyList<ClassId> classes, IReadOnlyList<string> names)
    {
        var me = _me!;
        if (MyGuild == null)
        {
            if (_store.Found(name, Member(me)) is { } wrong) return wrong;
            Retitle([me.Character]);
        }
        var guild = MyGuild!;
        var missing = classes.ToList();
        foreach (var test in guild.Members.Where(m => IsTest(m.Character))) if (!missing.Remove((ClassId)test.Class) && missing.Count > 0) missing.RemoveAt(missing.Count - 1);
        if (missing.Count == 0) return $"{guild.Name} has {classes.Count} test players already. /summonraid brings them.";
        var free = new Queue<string>(names.Where(n => guild.Named(n) == null));
        var book = _store.DkpOf(guild);
        var shares = new Dictionary<string, int>();
        foreach (var cls in missing)
        {
            // Another character of the player may have a guild with the same names.
            var member = new GuildMember { Character = $"{TestMark}{Guid.NewGuid():N}", Name = free.Dequeue(), Class = (int)cls, Level = me.Look!.Level, Rank = Math.Min(3, guild.Lowest), Joined = Today, Seen = Today };
            guild.Members.Add(member);
            book.Names[member.Character] = member.Name;
            shares[member.Character] = Random.Shared.Next(10, 91) * 10;
        }
        if (!book.Names.ContainsKey(me.Character)) shares[me.Character] = TestPoints;
        book.Names[me.Character] = me.Look!.Name;
        guild.Note($"{missing.Count} test players joined.");
        Enter(guild, book, me.Look.Name, new DkpEntry { Kind = DkpKind.Adjust, Title = "Points to test with", Shares = shares });
        GuildChanged(guild);
        return $"{guild.Name} has {classes.Count} test players now, all with DKP. /summonraid brings them, and you lead the raid.";
    }

    /// <summary>Some of those who can use an item bid for it, so that there is something to decide.</summary>
    private void ThinkOfBids(double now)
    {
        if (MyGuild is not { } guild) return;
        var book = _store.DkpOf(guild);
        foreach (var lot in book.Lots)
        {
            if (lot.Closed || lot.EndsMs == 0) { _considered.Remove(lot.Id); continue; }
            if (!_considered.Add(lot.Id) || ItemDatabase.Get(lot.Item) is not { } item) continue;
            double left = Math.Max(1, (lot.EndsMs - NowMs) / 1000.0);
            var able = _seats.Values.Where(g => g != _me && IsIn(guild, g.Character) && lot.People.Contains(g.Character) && item.AllowsClass(((ClassId)g.Look!.Class).ToString()) && !(item.IsLore && g.Has!(lot.Item))).ToArray();
            Random.Shared.Shuffle(able);
            foreach (var guest in able.Take(Random.Shared.Next(1, 5)))
            {
                int least = Math.Max(1, book.Rules.LeastBid), has = book.BalanceOf(guest.Character);
                if (has >= least) _plans.Add((now + Math.Min(left * .8, 2 + Random.Shared.NextDouble() * 25), lot.Id, guest.Character, Random.Shared.Next(least, Math.Max(least, has / 2) + 1)));
            }
        }
        foreach (var plan in _plans.Where(p => p.At <= now).ToList())
        {
            _plans.Remove(plan);
            if (GuestPlaying(plan.Character) is { } guest) Bid(guest, guild, book, plan.Lot, plan.Amount);
        }
    }
}

internal sealed partial class ServerStore
{
    internal void SettleAlone(string character, int number) => Settle(character, number);
}
