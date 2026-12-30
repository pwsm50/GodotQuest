using System;
using System.Collections.Generic;
using System.Numerics;

namespace CampCheck.Game.Content;

/// <summary>Broad role of a spawn in a zone. Only Mob spawns are attackable by default.</summary>
public enum NpcKind
{
    Mob,
    Npc,
    GuildMaster,
    Merchant,
    Guard,
    QuestNpc,
    Trainer,
}

/// <summary>What a dialog option does when selected.</summary>
public enum DialogAction
{
    None,
    AcceptQuest,
    CompleteQuest,
    OpenVendor,
    End,
    /// <summary>The speaker attacks.</summary>
    Fight,
    /// <summary>The speaker brings what the zone's spawn rules tie to its words.</summary>
    Call,
    /// <summary>The player hands over one item and gets another. Shown only to a player who has the first and lacks the second.</summary>
    Trade,
    /// <summary>The player says the option's words to someone with a quest script.</summary>
    Ask,
    /// <summary>The player hands over everything an exchange asks for.</summary>
    Hand,
    /// <summary>A guild master opens the list of lessons.</summary>
    Train,
}

public enum QuestStepKind
{
    KillMob,
    TalkTo,
    CollectItem,
}

public enum RoamLoopMode
{
    Loop,
    PingPong,
}

/// <summary>One NPC type at a shared point. Weight is relative to eligible siblings.</summary>
internal sealed record SpawnChoice(int Type, int Weight, string Name, string Model, int Level,
    float Size, int Hp, int Min, int Max, float Delay)
{
    internal string? Credit { get; set; }
    internal string? VariantRoute { get; set; }
}

/// <summary>A static or roaming spawn. Offsets are metres from the zone focus anchor.</summary>
public sealed class NpcDef
{
    internal SpawnChoice[]? Choices { get; set; }
    internal int LegacyType { get; set; }
    internal int? SourcePoint { get; set; }
    internal int? SourceType { get; set; }
    internal int OccupantType { get; private set; }
    /// <summary>The researched spawn point behind this spawn, with its timers, weights and rules.</summary>
    internal SpawnPoint? Point { get; set; }
    internal CreatureType? Creature { get; private set; }
    /// <summary>The face that a player has chosen.</summary>
    internal int Face { get; init; }
    /// <summary>The body texture and head of a corpse, which has no research data of its own. Null to work them out.</summary>
    internal (int Skin, int Head)? Look { get; init; }
    /// <summary>The kind of creature that a corpse was. Null to take it from this character itself.</summary>
    internal int? GearType { get; init; }
    /// <summary>Whether this creature attacks the current character on sight, once its faction has been weighed.</summary>
    internal bool? Hostile { get; set; }
    /// <summary>It regards the player threateningly: near them it may attack at any moment, but need not.</summary>
    internal bool Wary { get; set; }
    /// <summary>A peaceful character the player has attacked, or who came to help one. Lasts until it comes up again.</summary>
    internal bool Provoked { get; set; }
    private bool _attackable;
    /// <summary>The creature's faction group in the research, or 0. Its primary faction judges the player, and its death moves several.</summary>
    internal int FactionGroup => Allegiance ?? Creature?.Faction ?? FactionTable.FaydarkGroup(NpcTypeId);
    /// <summary>The group a quest script moved it to. Zero means none. Lasts until it comes up again.</summary>
    internal int? Allegiance { get; set; }
    /// <summary>Attacks other creatures whose faction its group hates. Those who offer a service never leave their spot for it.</summary>
    internal bool Quarrels => !IsMerchant && !IsGuildMaster && !IsBanker && !IsRaidBoss && (Creature != null ? FactionTable.Quarrels(NpcTypeId) : FactionTable.FaydarkQuarrels(NpcTypeId));
    internal bool IsBold => Creature != null && FactionTable.IsBold(NpcTypeId);
    /// <summary>EverQuest's rule: a creature below level 18 does not attack somebody it is gray to. The undead, raid bosses and bold townspeople attack anybody, and so does every creature once a player sits.</summary>
    internal bool LeavesAlone(int level) => Level < 18 && !IsUndead && !IsRaidBoss && !IsBold && Combat.Experience.Con(level, Level) == Combat.ConColor.Gray;
    internal float HearingMeters => Creature != null ? FactionTable.HearingMeters(NpcTypeId) : 0f;
    internal NpcDef Copy() => (NpcDef)MemberwiseClone();
    /// <summary>Guild masters and quest givers keep their name and role whatever the point rolls.</summary>
    private bool _keepsRole;
    internal bool KeepsRole => _keepsRole;
    /// <summary>For a creature brought up by name: its entry in the MobCatalog, "zone/number". It lives in saves.</summary>
    public string? SummonedAs { get; set; }
    /// <summary>The zone whose data describes this creature, when it is not the one it stands in.</summary>
    internal string? HomeZone => SummonedAs?[..SummonedAs.IndexOf('/')];
    /// <summary>In a joined zone, the part whose own list this creature is from. Only Greater Faydark has one.</summary>
    internal string? OldZone { get; set; }
    /// <summary>Greater Faydark's creatures have the numbers of another database, so tables find them by name.</summary>
    internal bool IsOfFaydark(string zone) => (HomeZone ?? OldZone ?? zone).Equals("gfaydark", StringComparison.OrdinalIgnoreCase);
    /// <summary>Attacks on sight whatever its faction thinks.</summary>
    internal bool Ambushes { get; set; }

    /// <summary>What a quest script made of its looks.</summary>
    internal CreatureShape Shape { get; private set; } = CreatureShape.None;
    private string? _ownModel;
    private float _ownHeight;
    /// <summary>A script changed its looks or its size, so whoever comes next needs a body of their own.</summary>
    internal bool IsReshaped => Shape != CreatureShape.None || _ownHeight > 0f && _ownHeight != HeightFeet;
    /// <summary>EverQuest's race and gender, as it looks now.</summary>
    internal (int Race, int Gender) Kin => Shape.Race > 0 ? (Shape.Race, Shape.Gender >= 0 ? Shape.Gender : CreatureLooks.Of(ModelCode).Gender) : CreatureLooks.Of(ModelCode);

    /// <summary>Takes on another look. The size stays, because scripts set that by itself.</summary>
    internal void Reshape(CreatureShape shape)
    {
        _ownModel ??= ModelCode;
        Shape = shape;
        if (shape.Race < 0 && shape.Gender < 0) { ModelCode = _ownModel; return; }
        var own = CreatureLooks.Of(_ownModel);
        int race = shape.Race > 0 ? shape.Race : own.Race;
        ModelCode = CreatureLooks.ModelOf(race, shape.Gender >= 0 ? shape.Gender : own.Gender) ?? _ownModel;
    }

    internal void Resize(float feet)
    {
        if (_ownHeight <= 0f) _ownHeight = HeightFeet;
        HeightFeet = feet;
    }

    /// <summary>It no longer wears and holds what its own kind does.</summary>
    internal bool IsDisguised => _ownModel != null && !_ownModel.Equals(ModelCode, StringComparison.OrdinalIgnoreCase);

    private void Unshape()
    {
        (Shape, _ownModel, _ownHeight) = (CreatureShape.None, null, 0f);
    }

    /// <summary>Forgets the spawn point, its route and what its last occupant felt.</summary>
    internal void Detach()
    {
        Point = null;
        Choices = null;
        SourcePoint = null;
        RoamPathId = null;
        HasEqCoords = false;
        GroundHintY = null;
        Hostile = null;
        Wary = Provoked = false;
        Allegiance = null;
    }

    /// <summary>Already as strong as it is in this private copy, see RaidTuning.InCopy.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal bool Grown { get; set; }

    /// <summary>The same point occupied by another creature.</summary>
    internal NpcDef As(CreatureType type, int level)
    {
        var result = (NpcDef)MemberwiseClone();
        float growth = (float)Math.Max(1, level) / Math.Max(1, type.Level);
        result.Unshape();
        result.Grown = false;
        result.Creature = type;
        result.OccupantType = type.Id;
        result.SourceType = type.Id;
        result.ModelCode = type.Model;
        result.HeightFeet = type.Size;
        result.Level = Math.Max(1, level);
        result.MaxHp = Math.Max(1, (int)(type.Hp * growth));
        result.DamageMin = Math.Max(1, type.DamageMin);
        result.DamageMax = Math.Max(1, (int)(type.DamageMax * growth));
        result.AttackDelaySeconds = type.AttackDelay;
        if (GuardBook.Find(type.Id)?.At(level) is { } guard) result.Fit(guard);
        result.AggroRangeMeters = type.AggroMeters;
        result.IsRaidBoss = type.Raid;
        result.Hostile = false;
        result.Wary = result.Provoked = false;
        result.Allegiance = null;
        if (_keepsRole) return result;
        result.Name = type.Name;
        result.Kind = type.Kind;
        result.DialogId = CreatureTalk.Greeting(type.Id);
        result.IsAttackable = type.Kind == NpcKind.Mob;
        result.KillCreditId = Point?.Zone.Credits.GetValueOrDefault(type.Id);
        return result;
    }

    /// <summary>Takes a guard's numbers at the level it has.</summary>
    private void Fit(GuardVersion guard)
    {
        float growth = (float)Level / guard.Level;
        MaxHp = Math.Max(1, (int)(guard.Hp * growth));
        DamageMin = Math.Max(1, guard.DamageMin);
        DamageMax = Math.Max(1, (int)(guard.DamageMax * growth));
        AttackDelaySeconds = guard.AttackDelay;
    }

    /// <summary>A guard of Greater Faydark at a level it can have today, or at the one the server says.</summary>
    private NpcDef AsGuard(Random rng, int? level)
    {
        if (Point != null || GuardBook.Find(NpcTypeId) is not { } book || (level is { } known ? book.At(known) : book.Now) is not { } guard) return this;
        var result = Copy();
        result.Level = level ?? guard.Roll(rng);
        result.Fit(guard);
        return result;
    }

    /// <summary>This character, with its dialogs and services, standing in for a researched spawn.</summary>
    internal NpcDef TakePlaceOf(NpcDef point)
    {
        var result = (NpcDef)MemberwiseClone();
        result._keepsRole = true;
        result.Point = point.Point;
        result.SourcePoint = point.SourcePoint;
        result.HasEqCoords = true;
        (result.EqX, result.EqY, result.EqZ, result.SpawnYaw) = (point.EqX, point.EqY, point.EqZ, point.SpawnYaw);
        result.RespawnSeconds = point.RespawnSeconds;
        // Those who offer a service stay on their spot.
        result.RoamPathId = IsGuildMaster || IsMerchant || point.IsBanker ? null : point.RoamPathId;
        return result.As(point.Creature!, point.Level);
    }
    /// <summary>
    /// The creature's npc_types number in the research data, or 0 when it has none. The numbers are TAKP's,
    /// except in Greater Faydark, which keeps ProjectEQ's because saves depend on them.
    /// </summary>
    internal int NpcTypeId => OccupantType != 0 ? OccupantType : SourceType ?? 0;

    // Copy only scalar occupant fields. Placement, services and route belong to the point.
    internal NpcDef SelectOccupant(Random rng, int? savedType, bool epic, int? level = null)
    {
        if (Choices == null) return AsGuard(rng, level);
        SpawnChoice? pick = null;
        if (savedType.HasValue)
        {
            pick = Array.Find(Choices, c => c.Type == savedType && c.Weight > 0)
                ?? Array.Find(Choices, c => c.Type == LegacyType);
        }
        if (pick == null)
        {
            int Weight(SpawnChoice c) => c.Type == 54237 && !epic ? 0 : c.Weight;
            int total = 0;
            foreach (var c in Choices) total += Weight(c);
            if (total <= 0) throw new InvalidOperationException($"No eligible occupants for {Id}");
            int roll = rng.Next(total);
            foreach (var c in Choices)
                if ((roll -= Weight(c)) < 0) { pick = c; break; }
        }
        if (pick == null) throw new InvalidOperationException($"Invalid spawn group {Id}");
        var result = (NpcDef)MemberwiseClone();
        result.Unshape();
        result.OccupantType = pick.Type;
        result.Name = pick.Name;
        result.ModelCode = pick.Model;
        result.Level = pick.Level;
        result.HeightFeet = pick.Size;
        result.MaxHp = pick.Hp;
        result.DamageMin = pick.Min;
        result.DamageMax = pick.Max;
        result.AttackDelaySeconds = pick.Delay * .1f;
        result.KillCreditId = pick.Credit;
        if (Choices.Any(c=>c.VariantRoute!=null)) result.RoamPathId=pick.VariantRoute;
        return result.AsGuard(rng, level);
    }
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public NpcKind Kind { get; set; } = NpcKind.Npc;
    public int Level { get; set; } = 1;
    public int MaxHp { get; set; } = 20;
    public int DamageMin { get; set; } = 1;
    public int DamageMax { get; set; } = 3;
    public float AttackDelaySeconds { get; set; } = 2.0f;
    /// <summary>EQ model/race code used for looking up a local model, e.g. hum, elf, gfm, orc, wolf.</summary>
    public string ModelCode { get; set; } = "hum";
    public float HeightFeet { get; set; } = 5.0f;
    /// <summary>Guards can always be fought, merchants never, other townspeople only while they hate the player or have been attacked.</summary>
    public bool IsAttackable
    {
        get => !IsMerchant && (_attackable || Provoked || Kind == NpcKind.Guard && FactionGroup != 0 || Kind != NpcKind.Mob && (Hostile == true || Wary));
        set => _attackable = value;
    }
    /// <summary>A guard who has nothing against the player and whom nobody has attacked.</summary>
    internal bool IsPeacefulGuard => Kind == NpcKind.Guard && !_attackable && !Provoked && Hostile != true && !Wary;
    public float AggroRangeMeters { get; set; }
    /// <summary>Raid bosses are the only mobs that give up a chase. They go home and heal.</summary>
    public bool IsRaidBoss { get; set; }
    /// <summary>Not used. Experience follows from the level and the zone, see <see cref="Combat.Experience"/>.</summary>
    public int XpReward { get; set; }
    public int CoinRewardCopper { get; set; }
    public string? RoamPathId { get; set; }
    public string? KillCreditId { get; set; }
    public float SpawnYaw { get; set; }
    public string? DialogId { get; set; }
    public List<string> QuestIds { get; set; } = new();
    /// <summary>If non-empty, this merchant sells spell/song scrolls for this class name (e.g. WIZARD).</summary>
    public string SellsSpells { get; set; } = "";
    public List<string> SellsItems { get; set; } = new();
    public bool IsGuildMaster { get; set; }
    /// <summary>Class name this guild master trains, e.g. RANGER. Empty for non-guild NPCs.</summary>
    public string GuildClass { get; set; } = "";
    public float RespawnSeconds { get; set; } = 45f;
    public float OffsetX { get; set; }
    public float OffsetZ { get; set; }
    /// <summary>EQ zone coordinates (x, y, z in EQ order) when researched; resolved through the zone regions map.</summary>
    public bool HasEqCoords { get; set; }
    public float EqX { get; set; }
    public float EqY { get; set; }
    public float EqZ { get; set; }
    /// <summary>Ground height hint in world meters (from EQ z) used to snap the spawn onto the right platform.</summary>
    public float? GroundHintY { get; set; }
    public string Notes { get; set; } = "";

    public bool IsMerchant => Kind == NpcKind.Merchant || SellsItems.Count > 0 || !string.IsNullOrEmpty(SellsSpells);
    internal bool IsBanker => Bankers.Has(NpcTypeId);
    /// <summary>Everything except orcs leaves strangers alone here, as in classic Greater Faydark.</summary>
    public bool OnlyOrcsAttack { get; set; }

    private bool Named(params string[] words) => HasWord(Name, words);
    internal static bool HasWord(string name, params string[] words) => words.Any(w => System.Text.RegularExpressions.Regex.IsMatch(name, @"\b" + w, System.Text.RegularExpressions.RegexOptions.IgnoreCase));

    /// <summary>One of the spiders, big and small.</summary>
    internal bool IsSpider => ModelCode.StartsWith("spi", StringComparison.OrdinalIgnoreCase) || HasWord(Name, "spider", "tarantula", "arachn", "widow\\b");
    public bool IsUndead => SoundsUndead(Name);
    internal static bool SoundsUndead(string name) => HasWord(name, "skeleton", "zombie", "ghoul", "ghost", "spectre", "spectral", "wraith", "mummy", "undead", "lich", "revenant");

    /// <summary>Creatures of one group help each other. Null for animals and loners.</summary>
    public string? SocialGroup => Kind != NpcKind.Mob ? null
        : Creature != null ? FactionTable.Clan(FactionGroup)
        : Named("orc") ? "orc" : Named("goblin") ? "goblin" : Named("gnoll") ? "gnoll" : Named("kobold") ? "kobold"
        : Named("bandit", "brigand") ? "bandit" : Named("faerie", "pixie") ? "faerie" : Named("brownie") ? "brownie"
        : Named("lizard") ? "lizardman" : Named("minotaur") ? "minotaur" : null;

    /// <summary>
    /// Hostile races and the undead attack on sight, wildlife does not.
    /// See docs/reference/combat-movement.md for the source.
    /// </summary>
    public bool AttacksOnSight => Kind != NpcKind.Mob ? Hostile == true : IsAttackable
        && (Hostile ?? SocialGroup == "orc" || !OnlyOrcsAttack && (IsUndead || SocialGroup is "goblin" or "gnoll" or "kobold" or "bandit" or "lizardman" or "minotaur"));

    /// <summary>The undead and raid bosses fight to the end.</summary>
    public bool RunsWhenHurt => !IsUndead && !IsRaidBoss && !Named("golem", "elemental", "willowisp");

    /// <summary>Fish and the like never leave the water. Everything else can swim but prefers land.</summary>
    public bool IsAquatic
    {
        get
        {
            string code = ModelCode.Trim().ToLowerInvariant();
            int dot = code.IndexOf('.');
            return (dot > 0 ? code[..dot] : code) is "fis" or "bac" or "sha" or "swo" or "pir" or "sea" or "ked" or "mer";
        }
    }

    public bool IsMob => Kind == NpcKind.Mob || IsAttackable;
}

public sealed class DialogOptionDef
{
    public string Text { get; set; } = "";
    public string NextNodeId { get; set; } = "";
    public DialogAction Action { get; set; } = DialogAction.None;
    public string QuestId { get; set; } = "";
    /// <summary>EverQuest item numbers for a trade: what the speaker takes, and what the player gets for it.</summary>
    internal int Takes { get; init; }
    internal int Gives { get; init; }
    internal string Words { get; init; } = "";
    internal Quests.Exchange? Offer { get; init; }
}

public sealed class DialogNodeDef
{
    public string Id { get; set; } = "";
    public string NpcText { get; set; } = "";
    /// <summary>The researched creature type that says this, or 0 for a character with its own dialog.</summary>
    internal int Speaker { get; init; }
    /// <summary>Words that bring this answer when the player says them to the speaker.</summary>
    internal string[] Hears { get; init; } = [];
    /// <summary>What the speaker does once it has said this.</summary>
    internal DialogAction Then { get; init; }
    /// <summary>The lines were already heard as they were spoken.</summary>
    internal bool Heard { get; init; }
    public List<DialogOptionDef> Options { get; set; } = new();
}

public sealed class QuestStepDef
{
    public QuestStepKind Kind { get; set; }
    public string TargetId { get; set; } = "";
    public int Count { get; set; } = 1;
    public string Description { get; set; } = "";
}

public sealed class QuestDef
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string GiverNpcId { get; set; } = "";
    public string Summary { get; set; } = "";
    public List<QuestStepDef> Steps { get; set; } = new();
    public int XpReward { get; set; } = 100;
    public int CoinRewardCopper { get; set; }
    public List<string> ItemRewards { get; set; } = new();
    public bool Repeatable { get; set; }
    public int MinLevel { get; set; } = 1;
}

public sealed class PathPointDef
{
    public float[]? EqWaypoint { get; set; }
    public float? FloorHint { get; set; }
    public bool LiftTransfer { get; set; }
    public float OffsetX { get; set; }
    public float OffsetZ { get; set; }
    public float WaitSeconds { get; set; }
    internal bool IsCenter { get; set; }
}

public sealed class RoamPathDef
{
    public string Id { get; set; } = "";
    public List<PathPointDef> Points { get; set; } = new();
    public float SpeedMetersPerSecond { get; set; } = 1.6f;
    public RoamLoopMode LoopMode { get; set; } = RoamLoopMode.Loop;
    /// <summary>How a researched route picks its next waypoint and how long it pauses there.</summary>
    internal WanderKind Wander { get; set; }
    internal PauseKind Pause { get; set; }
    /// <summary>EQ zone anchor for the roam area (resolved via the regions map); points stay relative to it.</summary>
    public bool HasEqCoords { get; set; }
    public float EqX { get; set; }
    public float EqY { get; set; }
    public float EqZ { get; set; }
}

public sealed class GuildHallDef
{
    public string ZoneCode { get; set; } = "";
    public string CityName { get; set; } = "";
    public string RaceName { get; set; } = "";
    public string ClassName { get; set; } = "";
    public string GuildHallName { get; set; } = "";
    public string GuildMasterNpcId { get; set; } = "";
    public float OffsetX { get; set; }
    public float OffsetZ { get; set; }
    public bool HasEqCoords { get; set; }
    public float EqX { get; set; }
    public float EqY { get; set; }
    public float EqZ { get; set; }
    public float? GroundHintY { get; set; }
}

public sealed class ZoneContentDef
{
    public string ZoneCode { get; set; } = "";
    public string ZoneName { get; set; } = "";
    public string LevelRange { get; set; } = "";
    public string CoverageNote { get; set; } = "";
    public List<NpcDef> Npcs { get; set; } = new();
    public List<DialogNodeDef> Dialogs { get; set; } = new();
    public List<QuestDef> Quests { get; set; } = new();
    public List<RoamPathDef> RoamPaths { get; set; } = new();
    public List<GuildHallDef> GuildHalls { get; set; } = new();
    /// <summary>Creatures, routes and items that the zone's quest scripts use.</summary>
    internal ZonePopulation? Scripted { get; set; }

    public NpcDef? FindNpc(string id)
    {
        foreach (NpcDef n in Npcs)
            if (string.Equals(n.Id, id, StringComparison.OrdinalIgnoreCase)) return n;
        return null;
    }

    public DialogNodeDef? FindDialogNode(string id)
    {
        foreach (DialogNodeDef d in Dialogs)
            if (string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase)) return d;
        return null;
    }

    public QuestDef? FindQuest(string id)
    {
        foreach (QuestDef q in Quests)
            if (string.Equals(q.Id, id, StringComparison.OrdinalIgnoreCase)) return q;
        return null;
    }

    public RoamPathDef? FindRoamPath(string id)
    {
        foreach (RoamPathDef p in RoamPaths)
            if (string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase)) return p;
        return null;
    }
}

public sealed class QuestReward
{
    public int Xp { get; set; }
    public int CoinCopper { get; set; }
    public List<string> ItemIds { get; set; } = new();
}

public sealed class QuestStepState
{
    public QuestStepDef Def { get; set; } = new();
    public int Current { get; set; }
    public bool Done => Current >= Math.Max(1, Def.Count);
}

/// <summary>One active quest in the journal. Always snapshot-friendly for UI binding.</summary>
public sealed class QuestEntry
{
    public QuestDef Def { get; set; } = new();
    public List<QuestStepState> Steps { get; set; } = new();
    public bool ReadyToTurnIn
    {
        get
        {
            foreach (QuestStepState s in Steps) if (!s.Done) return false;
            return Steps.Count > 0;
        }
    }
}

public sealed class DialogOptionView
{
    public string Text { get; set; } = "";
    public DialogAction Action { get; set; }
    public string QuestId { get; set; } = "";
    /// <summary>Index to pass back to DialogRuntime.Choose.</summary>
    public int Index { get; set; }
}

public sealed class NpcKilledEvent
{
    public string NpcDefId { get; set; } = "";
    public string Killer { get; set; } = "";
    public int XpReward { get; set; }
}
