using System.Text.Json;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;

namespace CampCheck.Game;

/// <summary>How someone regards the player, numbered as EverQuest does. Lower is friendlier.</summary>
public enum FactionCon { Ally = 1, Warmly, Kindly, Amiable, Indifferent, Apprehensive, Dubious, Threatening, Scowls }

/// <summary>
/// EverQuest's factions through Planes of Power, from Factions.json (written by tools/build-factions.cjs).
/// A creature belongs to a group. The group's primary faction judges the player, and its death moves several factions.
/// </summary>
internal static class FactionTable
{
    private sealed record FactionRow(string N, int B, int Lo, int Hi, bool Sees, Dictionary<string, int>? Mods);
    private sealed record GroupRow(int P, bool Alone, Dictionary<int, int>? Hits, int[]? Friends, int[]? Foes);
    private sealed record Data(Dictionary<int, FactionRow> Factions, Dictionary<int, GroupRow> Groups, Dictionary<int, int[]> Npcs,
        Dictionary<int, int> Faydark, Dictionary<int, Dictionary<int, int>> Gear, HashSet<int> Quarrels, HashSet<int> FaydarkQuarrels, HashSet<int> Bold,
        Dictionary<int, int[]> Hears, int Mark, Dictionary<int, HashSet<int>> Keeps);

    private const int Elemental = 75, MinorIllusion = 142, Tree = 143;
    private static readonly Data Table = Read();
    private static readonly Dictionary<int, int> GroupByNpc = Table.Npcs.SelectMany(g => g.Value.Select(npc => (npc, g.Key))).ToDictionary(p => p.npc, p => p.Key);
    private static readonly Dictionary<int, float> Hearing = Table.Hears.SelectMany(h => h.Value.Select(npc => (npc, h.Key * MobClassDatabase.MetersPerUnit))).ToDictionary(h => h.npc, h => h.Item2);
    private static readonly Dictionary<int, int> None = new();

    private static Data Read()
    {
        using var stream = typeof(FactionTable).Assembly.GetManifestResourceStream("Factions.json")
            ?? throw new InvalidOperationException("Factions.json is not embedded");
        return JsonSerializer.Deserialize<Data>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }

    internal static IEnumerable<int> Ids => Table.Factions.Keys;
    internal static string Name(int faction) => Table.Factions.TryGetValue(faction, out var f) ? f.N : "Faction" + faction;
    /// <summary>Whether players know it by its name. The others are helpers of the data, such as "KOS_animal" or "Beta Neutral".</summary>
    internal static bool IsNamed(int faction) => Exists(faction) && Name(faction) is var name && char.IsUpper(name[0]) && name != "Indifferent" && !name.Contains('_') && !name.Contains("KOS") && !name.StartsWith("Beta ");
    internal static bool Exists(int faction) => Table.Factions.ContainsKey(faction);
    /// <summary>The faction that judges the player for this group, or 0.</summary>
    internal static int Primary(int group) => Table.Groups.TryGetValue(group, out var g) ? Math.Max(0, g.P) : 0;
    /// <summary>What killing a member changes.</summary>
    internal static IReadOnlyDictionary<int, int> Hits(int group) => Table.Groups.GetValueOrDefault(group)?.Hits ?? None;
    /// <summary>The group of a TAKP creature number, also for creatures of zones that are not in the game yet.</summary>
    internal static int GroupOf(int npcType) => GroupByNpc.GetValueOrDefault(npcType);
    /// <summary>The group of a creature in Greater Faydark, which uses ProjectEQ's numbers.</summary>
    internal static int FaydarkGroup(int npcType) => Table.Faydark.GetValueOrDefault(npcType);
    internal static IReadOnlyDictionary<int, Dictionary<int, int>> Gear => Table.Gear;
    /// <summary>Whether this creature attacks others whose faction its own group hates.</summary>
    internal static bool Quarrels(int npcType) => Table.Quarrels.Contains(npcType);
    internal static bool FaydarkQuarrels(int npcType) => Table.FaydarkQuarrels.Contains(npcType);
    /// <summary>Attacks players however far they are above its level.</summary>
    internal static bool IsBold(int npcType) => Table.Bold.Contains(npcType);
    /// <summary>How far away it hears a call for help, or 0 when that is no different from how far it watches.</summary>
    internal static float HearingMeters(int npcType) => Hearing.GetValueOrDefault(npcType);
    internal static float FarthestHearingMeters { get; } = Hearing.Values.Max();
    /// <summary>What a merchant only sells to those whose own standing is at least Mark.</summary>
    internal static IReadOnlySet<int>? KeptBack(int npcType) => Table.Keeps.GetValueOrDefault(npcType);
    internal static int Mark => Table.Mark;

    private static bool IsSocial(GroupRow g) => g.P > 0 && !g.Alone && g.Friends?.Contains(g.P) == true;
    /// <summary>The faction whose members stand by this creature, or null for loners.</summary>
    internal static string? Clan(int group) => Table.Groups.TryGetValue(group, out var g) && IsSocial(g) ? "faction " + g.P : null;
    /// <summary>Whether a member of one group comes to the aid of a member of another.</summary>
    internal static bool Helps(int helper, int victim) => Primary(victim) is > 0 and var friend && Table.Groups.TryGetValue(helper, out var g)
        && (g.P == friend ? IsSocial(g) : g.Friends?.Contains(friend) == true);
    internal static bool Fights(int group, int other) => Primary(other) is > 0 and var foe && Table.Groups.GetValueOrDefault(group)?.Foes?.Contains(foe) == true;

    internal static (int Low, int High) Bounds(int faction) => Table.Factions.TryGetValue(faction, out var f) ? (f.Lo, f.Hi) : (0, 0);

    internal static int DeityNumber(DeityId deity) => deity switch
    {
        DeityId.Bertoxxulous => 201, DeityId.BrellSerilis => 202, DeityId.CazicThule => 203, DeityId.ErollisiMarr => 204,
        DeityId.Bristlebane => 205, DeityId.Innoruuk => 206, DeityId.Karana => 207, DeityId.MithanielMarr => 208,
        DeityId.Prexus => 209, DeityId.Quellious => 210, DeityId.RallosZek => 211, DeityId.RodcetNife => 212,
        DeityId.SolusekRo => 213, DeityId.TheTribunal => 214, DeityId.Tunare => 215, DeityId.Veeshan => 216, _ => 140,
    };

    /// <summary>The bit that stands for the followers of a god in item data.</summary>
    internal static int DeityBit(DeityId deity) => DeityNumber(deity) is var n and > 200 ? 1 << (n - 200) : 1;
    internal static string DeityNames(int bits) => string.Join(", ", Enum.GetValues<DeityId>().Where(d => (bits & DeityBit(d)) != 0).Select(d => ClassicCharacterData.GetDeity(d).Name).Distinct());

    /// <summary>What a faction thinks of a race, class and deity before any deeds.</summary>
    /// <param name="race">The race it sees, as EverQuest numbers races.</param>
    /// <param name="trueRace">The race below any illusion. Some factions see through the shapes nobody is born with.</param>
    internal static (int Race, int Class, int Deity) Opinion(int faction, int race, int trueRace, ClassId cls, DeityId deity)
    {
        if (!Table.Factions.TryGetValue(faction, out var f)) return default;
        bool playable = race is >= 1 and <= 12 or 128 or 130;
        if (!playable && f.Sees) race = trueRace;
        else if (race is MinorIllusion or Tree) race = 0;
        int Mod(string key) => f.Mods?.GetValueOrDefault(key) ?? 0;
        // The game's class list runs in EverQuest's own order.
        // Earth elementals have an entry of their own, and they are the only elementals a player can become.
        int kind = race == Elemental && f.Mods?.ContainsKey("r75m0") == true ? Mod("r75m0") : Mod("r" + race);
        return (race == 0 ? 0 : f.B + kind, Mod("c" + ((int)cls + 1)), Mod("d" + DeityNumber(deity)));
    }

    internal static FactionCon ConOf(int standing) => standing switch
    {
        >= 1100 => FactionCon.Ally, >= 750 => FactionCon.Warmly, >= 500 => FactionCon.Kindly, >= 100 => FactionCon.Amiable,
        >= 0 => FactionCon.Indifferent, >= -100 => FactionCon.Apprehensive, >= -500 => FactionCon.Dubious,
        >= -750 => FactionCon.Threatening, _ => FactionCon.Scowls,
    };
}

/// <summary>The last time that a standing moved, or that it could not move any further, which is 0 points.</summary>
/// <param name="When">Milliseconds since 1970.</param>
public sealed record StandingChange(int Points, long When);

/// <summary>One character's standing with every faction. Only what was earned is stored; race, class and deity are added when asked.</summary>
public sealed class FactionBook
{
    private readonly CharacterState _character;
    private readonly Func<CharacterDraft> _draft;
    private readonly Func<int> _seenRace;
    private readonly Dictionary<int, int> _earned = new();
    private readonly Dictionary<int, StandingChange> _changes = new();
    private (int Faction, int Points) _friendship;

    /// <summary>A line for the chat, such as "Your faction standing with Guards of Qeynos got better."</summary>
    public event Action<string>? Message;
    public event Action? Changed;
    /// <summary>Whether this creature cannot see the player, and whether it is fighting them.</summary>
    internal Func<SpawnedNpc, bool> Overlooks { get; set; } = _ => false;
    internal Func<SpawnedNpc, bool> IsFighting { get; set; } = _ => false;
    /// <summary>Whether it is the player's own pet or charmed creature.</summary>
    internal Func<SpawnedNpc, bool> Serves { get; set; } = _ => false;

    internal FactionBook(CharacterState character, Func<CharacterDraft> draft, Func<int> seenRace)
        => (_character, _draft, _seenRace) = (character, draft, seenRace);

    internal static int NumberOf(RaceId race) => race switch { RaceId.Iksar => 128, RaceId.VahShir => 130, _ => (int)race + 1 };
    /// <summary>The playable race behind one of EverQuest's numbers, or null.</summary>
    internal static RaceId? RaceOf(int number) => number switch { 128 => RaceId.Iksar, 130 => RaceId.VahShir, >= 1 and <= 12 => (RaceId)(number - 1), _ => null };

    /// <summary>Points from kills and quests alone.</summary>
    public int Earned(int factionId) => _earned.GetValueOrDefault(factionId);
    internal IReadOnlyDictionary<int, int> AllEarned => _earned;
    /// <summary>The last change of each standing.</summary>
    internal IReadOnlyDictionary<int, StandingChange> Changes => _changes;

    internal (int Race, int Class, int Deity) Opinion(int factionId)
    {
        var d = _draft();
        return FactionTable.Opinion(factionId, _seenRace(), NumberOf(d.Race), d.Class, d.Deity);
    }

    /// <summary>What the character's own deeds, race, class and deity are worth, without spells or worn items.</summary>
    internal int OwnValue(int factionId)
    {
        var (race, cls, deity) = Opinion(factionId);
        return Earned(factionId) + race + cls + deity;
    }

    /// <summary>
    /// A spell such as Alliance. It lifts the standing with one faction until the character casts it on another or leaves the zone.
    /// A weaker one does not replace a stronger one with the same faction.
    /// </summary>
    internal void Befriend(int factionId, int points)
    {
        points = Math.Min(points, points == GuideAlliance ? GuideAlliance : AllianceLimit);
        if (_friendship.Faction == factionId && _friendship.Points >= points) return;
        _friendship = (factionId, points);
        Changed?.Invoke();
    }
    private const int AllianceLimit = 300, GuideAlliance = 2200;

    /// <summary>The whole standing: earned points, race or illusion, class, deity, worn items and Alliance spells.</summary>
    public int Value(int factionId)
    {
        if (!FactionTable.Exists(factionId)) return 0;
        int extra = _friendship.Faction == factionId ? _friendship.Points : 0;
        foreach (var (item, effects) in FactionTable.Gear)
            if (effects.TryGetValue(factionId, out int amount) && DroppedItems.FindId(item) is { } id
                && _character.EquippedItemIds.Values.Contains(id, StringComparer.OrdinalIgnoreCase)) extra += amount;
        return OwnValue(factionId) + extra;
    }

    public FactionCon ConOf(int factionId) => FactionTable.Exists(factionId) ? FactionTable.ConOf(Value(factionId)) : FactionCon.Indifferent;

    /// <summary>What this kind of creature thinks of the player, wherever it is and whatever it is doing.</summary>
    internal FactionCon Regard(NpcDef def) => ConOf(FactionTable.Primary(def.FactionGroup));

    /// <summary>What this creature thinks of the player right now.</summary>
    public FactionCon Con(SpawnedNpc npc)
    {
        if (Serves(npc)) return FactionCon.Amiable;
        if (Overlooks(npc)) return FactionCon.Indifferent;
        FactionCon con = Regard(npc.Def);
        // Merchants turn people away, but do not attack them.
        if (npc.Def.IsMerchant && con > FactionCon.Dubious) con = FactionCon.Dubious;
        return IsFighting(npc) && con < FactionCon.Threatening ? FactionCon.Threatening : con;
    }

    /// <summary>Changes the earned points, within the faction's limits, and tells the player.</summary>
    public void Add(int factionId, int amount)
    {
        if (amount == 0 || !FactionTable.Exists(factionId)) return;
        var (low, high) = FactionTable.Bounds(factionId);
        int before = Earned(factionId);
        // A character from before a limit changed keeps what they have.
        int after = amount > 0 ? Math.Max(before, (int)Math.Min(high, (long)before + amount)) : Math.Min(before, (int)Math.Max(low, (long)before + amount));
        string how = amount > 0 ? after == before ? "could not possibly get any better" : "got better"
            : after == before ? "could not possibly get any worse" : "got worse";
        Message?.Invoke($"Your faction standing with {FactionTable.Name(factionId)} {how}.");
        _changes[factionId] = new(after - before, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        if (after == before) { Changed?.Invoke(); return; }
        if (after == 0) _earned.Remove(factionId);
        else _earned[factionId] = after;
        Changed?.Invoke();
    }

    /// <summary>The player has killed a member of this group.</summary>
    internal void Kill(int group)
    {
        foreach (var (faction, amount) in FactionTable.Hits(group)) Add(faction, amount);
    }

    internal Dictionary<int, int> Snapshot() => new(_earned);

    internal void Restore(IReadOnlyDictionary<int, int>? saved, IReadOnlyDictionary<int, StandingChange>? changes = null)
    {
        _earned.Clear();
        _changes.Clear();
        foreach (var (faction, change) in changes ?? new Dictionary<int, StandingChange>()) if (FactionTable.Exists(faction)) _changes[faction] = change;
        foreach (var (faction, points) in saved ?? new Dictionary<int, int>()) if (points != 0) _earned[faction] = points;
        Changed?.Invoke();
    }
}
