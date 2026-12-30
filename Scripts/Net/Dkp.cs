using System.Text.Json;
using CampCheck.Game.Items;

namespace CampCheck.Net;

/// <summary>Why points went up or down. The numbers are in the files, so do not change them.</summary>
internal enum DkpKind : byte
{
    /// <summary>An award for being there: at the start of a raid, for a boss or for the time.</summary>
    Tick,
    /// <summary>Somebody got an item.</summary>
    Item,
    /// <summary>Given to or taken from one member by hand.</summary>
    Adjust,
    /// <summary>A part of what everybody has goes away.</summary>
    Decay,
}

/// <summary>Which loot of a raid is up for bids. The numbers are in the files.</summary>
internal enum DkpScope : byte
{
    /// <summary>What bosses drop, and of all others what is magic, Lore or No Drop. The rest lies free on the corpse.</summary>
    Worthy,
    Everything,
    /// <summary>The kills of anything but bosses are looted as without a rule.</summary>
    Bosses,
}

/// <summary>What a member wants of the points. It goes with <see cref="GuildAct.Dkp"/>, whose text belongs to it.</summary>
internal enum DkpAct : byte
{
    /// <summary>The DKP page is open, and shows the history of the member in the text. The byte says whether it is open.</summary>
    Watch,
    Rules, Bid, Start, Close, Give, Release, ReleaseUnwanted,
    /// <summary>The window for awards is open.</summary>
    Sheet,
    Award, EditTick, Adjust, Void, Price, Decay, Tracker,
    /// <summary>Which bosses of a zone count for awards, and what they are worth.</summary>
    Boss,
}

/// <summary>What a guild has settled about its points.</summary>
internal sealed record DkpRules
{
    internal const int MostSeconds = 3600, MostMinutes = 600, MostPoints = 1_000_000;
    /// <summary>Every member sees the points of all others.</summary>
    public bool Open { get; init; } = true;
    /// <summary>How long bidding on an item lasts.</summary>
    public int Seconds { get; init; } = 120;
    /// <summary>Bidding begins as soon as the loot drops.</summary>
    public bool Starts { get; init; } = true;
    public int LeastBid { get; init; } = 1;
    public DkpScope Scope { get; init; }
    /// <summary>After so many minutes without an award the ones who give it are reminded. 0 for never.</summary>
    public int RemindMinutes { get; init; }
    /// <summary>Whoever took part in the kill of a boss gets the points at once. Otherwise somebody has to confirm each.</summary>
    public bool Auto { get; init; }
    /// <summary>What a boss is worth that has no amount of its own, or 0.</summary>
    public int PerBoss { get; init; }

    internal DkpRules Sound => this with
    {
        Seconds = Math.Clamp(Seconds, 10, MostSeconds), LeastBid = Math.Clamp(LeastBid, 0, MostPoints), RemindMinutes = Math.Clamp(RemindMinutes, 0, MostMinutes), PerBoss = Math.Clamp(PerBoss, 0, MostPoints),
        Scope = Enum.IsDefined(Scope) ? Scope : DkpScope.Worthy,
    };
}

internal sealed class DkpRaid
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    /// <summary>When it began and when something last happened, in seconds since 1970.</summary>
    public long At { get; set; }
    public long Last { get; set; }
}

internal sealed class DkpEntry
{
    public int Id { get; set; }
    public DkpKind Kind { get; set; }
    public long At { get; set; }
    /// <summary>0 for one that belongs to no raid.</summary>
    public int Raid { get; set; }
    /// <summary>What it was for, or the name of the item.</summary>
    public string Title { get; set; } = "";
    public string Place { get; set; } = "";
    /// <summary>The name of whoever entered it.</summary>
    public string By { get; set; } = "";
    /// <summary>Taken back. It stays in the lists, but counts for nothing.</summary>
    public bool Void { get; set; }
    public string Item { get; set; } = "";
    public int Count { get; set; }
    /// <summary>The character who got the item. They need not be in the guild.</summary>
    public string Winner { get; set; } = "";
    /// <summary>What it changes, by character.</summary>
    public Dictionary<string, int> Shares { get; set; } = [];
}

internal sealed class DkpBid
{
    public int Amount { get; set; }
    public long AtMs { get; set; }
}

/// <summary>An item that waits for whoever gets it.</summary>
internal sealed class DkpLot
{
    public int Id { get; set; }
    public int Raid { get; set; }
    public string Item { get; set; } = "";
    public int Count { get; set; } = 1;
    /// <summary>What dropped it, and where.</summary>
    public string From { get; set; } = "";
    public string Zone { get; set; } = "";
    public long At { get; set; }
    /// <summary>When bidding ends, in milliseconds since 1970, or 0 before it has begun.</summary>
    public long EndsMs { get; set; }
    public bool Closed { get; set; }
    /// <summary>The body that it lay on, for when it is left to everybody.</summary>
    public Remains Body { get; set; } = new();
    /// <summary>The characters who may get it.</summary>
    public List<string> People { get; set; } = [];
    public Dictionary<string, DkpBid> Bids { get; set; } = [];
    /// <summary>It goes to this character with that number of their ledger. After a crash this tells whether it did.</summary>
    public string Sold { get; set; } = "";
    public int Due { get; set; }
}

/// <summary>What a guild has settled about one boss.</summary>
internal sealed class DkpBoss
{
    /// <summary>Killing it earns nothing.</summary>
    public bool Skips { get; set; }
    /// <summary>What it is worth, or 0 for as much as the others.</summary>
    public int Amount { get; set; }

    internal static string KeyOf(string zone, string name) => $"{zone}/{name}".ToLowerInvariant();
}

/// <summary>A boss that a raid of the guild has killed.</summary>
internal sealed class DkpKill
{
    public int Id { get; set; }
    public int Raid { get; set; }
    public string Name { get; set; } = "";
    public string Zone { get; set; } = "";
    public long At { get; set; }
    /// <summary>The zone that it belongs to. It may have been summoned elsewhere.</summary>
    public string Home { get; set; } = "";
    /// <summary>The raiders who took part, also if they died or lost the connection.</summary>
    public List<string> People { get; set; } = [];
    /// <summary>The award for it, or 0.</summary>
    public int Entry { get; set; }
}

/// <summary>The points of one guild. docs/reference/dkp.md.</summary>
internal sealed class DkpBook
{
    internal const int MostKills = 60, MostLots = 200, MostBosses = 3000;
    public DkpRules Rules { get; set; } = new();
    /// <summary>Members who keep the points although their rank may not.</summary>
    public HashSet<string> Trackers { get; set; } = [];
    /// <summary>What was last given for a boss or a zone, by its name.</summary>
    public Dictionary<string, int> Amounts { get; set; } = [];
    /// <summary>What was settled about bosses, by zone and name. All others count.</summary>
    public Dictionary<string, DkpBoss> Bosses { get; set; } = [];
    /// <summary>Every character who ever had to do with it. The names stay readable after somebody has gone.</summary>
    public Dictionary<string, string> Names { get; set; } = [];
    public List<DkpRaid> Raids { get; set; } = [];
    public List<DkpEntry> Entries { get; set; } = [];
    public List<DkpLot> Lots { get; set; } = [];
    public List<DkpKill> Kills { get; set; } = [];
    public int LastId { get; set; }

    internal int NewId => ++LastId;
    internal bool Counts(string zone, string boss) => Bosses.GetValueOrDefault(DkpBoss.KeyOf(zone, boss))?.Skips != true;
    /// <summary>What the guild settled for this boss, or else for all, or else what it last gave for it. 0 if there is nothing.</summary>
    internal int WorthOf(string zone, string boss) => Bosses.GetValueOrDefault(DkpBoss.KeyOf(zone, boss))?.Amount is > 0 and int own ? own : Rules.PerBoss > 0 ? Rules.PerBoss : Amounts.GetValueOrDefault(boss);
    internal string NameOf(string character) => Names.GetValueOrDefault(character, "somebody");
    internal IEnumerable<DkpEntry> Counting => Entries.Where(e => !e.Void);
    internal int BalanceOf(string character) => Clamped(Counting.Sum(e => (long)e.Shares.GetValueOrDefault(character)));
    internal static int Clamped(long points) => (int)Math.Clamp(points, -DkpRules.MostPoints * 1000L, DkpRules.MostPoints * 1000L);

    internal sealed class Sums { internal long Balance, Earned, Spent; }

    /// <summary>What everybody has, has earned and has paid for items.</summary>
    internal Dictionary<string, Sums> Totals()
    {
        var all = new Dictionary<string, Sums>();
        foreach (var e in Counting)
            foreach (var (character, points) in e.Shares)
            {
                if (!all.TryGetValue(character, out var sums)) all[character] = sums = new();
                sums.Balance += points;
                if (e.Kind == DkpKind.Item) sums.Spent -= points;
                else if (e.Kind != DkpKind.Decay) sums.Earned += points;
            }
        return all;
    }

    /// <summary>
    /// Which part of the last raids each was there for, in percent. As in OpenDKP every award of a raid is an equal part of it, whatever it was worth.
    /// </summary>
    internal Dictionary<string, int> Attendance(long since)
    {
        var parts = new Dictionary<string, double>();
        int raids = 0;
        var ticks = Counting.Where(e => e.Kind == DkpKind.Tick && e.Raid != 0).ToLookup(e => e.Raid);
        foreach (var raid in Raids.Where(r => r.At >= since && ticks.Contains(r.Id)))
        {
            raids++;
            int count = ticks[raid.Id].Count();
            foreach (string character in ticks[raid.Id].SelectMany(e => e.Shares.Keys)) parts[character] = parts.GetValueOrDefault(character) + 1.0 / count;
        }
        return parts.ToDictionary(p => p.Key, p => (int)Math.Round(100 * p.Value / raids));
    }
}

/// <summary>What the server owes of the DKP page to one member. Whatever they may not see is not in it.</summary>
/// <param name="Keeps">They enter awards, items and changes.</param>
/// <param name="Changes">They may change the rules.</param>
/// <param name="Who">Whose history it is.</param>
internal sealed record DkpView(DkpRules Rules, bool Keeps, bool Changes, List<DkpView.Person> People, List<DkpView.Raid> Raids, string Who, List<DkpView.Line> History, Dictionary<string, DkpBoss> Bosses)
{
    internal const int MostRaids = 60, MostLines = 600;

    internal sealed record Person(string Name, int Class, int Balance, int Earned, int Spent, int Lately, int Longer, bool Tracker);
    internal sealed record Raid(int Id, string Name, long At, List<Deed> Deeds);
    /// <param name="Amount">What was given or paid. Null when the player may not know.</param>
    /// <param name="Names">Who was there, for those who may know.</param>
    internal sealed record Deed(int Id, DkpKind Kind, long At, string Title, string Place, string Item, int Count, string Winner, int? Amount, int Present, List<string> Names, string By, bool Void);
    internal sealed record Line(int Id, DkpKind Kind, long At, string Title, string Raid, string Item, int Change, int Balance, bool Void);
}

/// <summary>The items that wait, as one player may see them.</summary>
internal sealed record DkpLots(string Guild, bool Keeps, int Balance, int LeastBid, int Seconds, List<DkpLots.Lot> All)
{
    /// <param name="LeftMs">How long bidding still lasts, 0 when it is over, or -1 before it begins.</param>
    /// <param name="Mine">What the player bids, or -1.</param>
    /// <param name="Bids">Only for those who decide. The highest comes first.</param>
    /// <param name="People">Who may get it. Only for those who decide.</param>
    internal sealed record Lot(int Id, string Item, int Count, string From, string Zone, int LeftMs, int Mine, bool MayBid, bool Raided, List<Bid> Bids, List<string> People);
    internal sealed record Bid(string Name, int Amount, int Balance);
}

/// <summary>Everything that can be awarded now: one part for the zone or the time, and one for each boss.</summary>
internal sealed record DkpSheet(string Raid, List<DkpSheet.Part> Parts)
{
    /// <param name="Kill">0 for the award without a boss.</param>
    /// <param name="Entry">The award that was given for it, or 0.</param>
    internal sealed record Part(int Kill, int Entry, string Title, string Place, long At, int Amount, List<Person> People);
    /// <param name="Where">The zone they are in now, or nothing.</param>
    /// <param name="Raids">In the raid, now or when the boss fell.</param>
    internal sealed record Person(string Name, int Class, string Where, bool Member, bool Raids);
}

/// <summary>These lists go as packed text. The server's own words are sound, so only their size is checked.</summary>
internal static class DkpText
{
    internal static void WriteAs<T>(this BinaryWriter w, T what) => w.WriteText(JsonSerializer.Serialize(what));
    internal static T? ReadAs<T>(this BinaryReader r, int most = Wire.MaxText) where T : class
    {
        try { return JsonSerializer.Deserialize<T>(r.ReadText(most)); }
        catch (JsonException ex) { throw new InvalidDataException("The points make no sense: " + ex.Message); }
    }
}

// The points of each guild have a file of their own, because they grow with every raid.
internal sealed partial class ServerStore
{
    private readonly Dictionary<Guild, DkpBook> _dkp = [];
    private static string DkpFile(Guild guild) => "dkp-" + guild.Name;

    internal DkpBook DkpOf(Guild guild) => _dkp.TryGetValue(guild, out var book) ? book : _dkp[guild] = Load<DkpBook>(DkpFile(guild)) ?? new();

    internal void SaveDkp(Guild guild) => WorldSave.Store(Folder, DkpFile(guild), JsonSerializer.Serialize(DkpOf(guild)), flush: true);

    private void DropDkp(Guild guild)
    {
        _dkp.Remove(guild);
        foreach (string end in new[] { ".json", ".json.bak" }) File.Delete(Path.Combine(Folder, DkpFile(guild) + end));
    }

    /// <summary>The number that the next thing for this character gets in their ledger.</summary>
    internal int NextDue(string character) => Math.Max(LedgerOf(character).Last, _characters.GetValueOrDefault(character)?.Settled ?? 0) + 1;

    /// <summary>Whether a character has such a thing, by the last save, or gets one that is on its way.</summary>
    internal bool HasOne(string character, string item, byte[] due)
    {
        if (LedgerOf(character).Dues.Any(d => d.Data.AsSpan().SequenceEqual(due))) return true;
        string path = Path.Combine(CharacterFolder, character + ".json");
        try { return File.Exists(path) && SaveAudit.Read(File.ReadAllText(path), character).Things.ContainsKey(item); }
        catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException) { Godot.GD.PushWarning($"{path} cannot be read: {ex.Message}"); return false; }
    }
}
