using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;

namespace CampCheck.Game.Quests;

/// <summary>A trade the player has learned about, for the journal. It holds all it shows, so any zone can show it.</summary>
public sealed class QuestNote
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Npc { get; set; } = "";
    public string ZoneName { get; set; } = "";
    public string Said { get; set; } = "";
    /// <summary>EverQuest item numbers, one for each piece.</summary>
    public int[] Wants { get; set; } = [];
    /// <summary>Any mix of the wanted kinds counts, Pieces in all.</summary>
    public bool AnyOf { get; set; }
    public int Pieces { get; set; }
    public int Copper { get; set; }
    /// <summary>Several numbers in one entry are alternatives, picked at random.</summary>
    public List<int[]> Gives { get; set; } = [];
    public int GivesCopper { get; set; }
    public int GivesExperience { get; set; }
    /// <summary>An item to bring to someone else.</summary>
    public bool Errand { get; set; }
    public bool Done { get; set; }
}

/// <summary>What a character's quests have come to. Saved with the character.</summary>
public sealed class QuestRecord
{
    public QuestMemory Memory { get; set; } = new();
    public List<QuestNote> Notes { get; set; } = [];
    /// <summary>The quests in the tracker, hand-written ones included.</summary>
    public List<string> Tracked { get; set; } = [];
    /// <summary>Where Gate leads once a soulbinder has moved it away from home.</summary>
    public SpellDestination? Bind { get; set; }

    internal static string NameOf(int item) => DroppedItems.FindId(item) is { } id && ItemDatabase.Get(id) is { } def ? def.Name : "Item " + item;

    internal static string List(Exchange e) => List(e, []);
    /// <summary>What it takes, without what the creature holds already.</summary>
    internal static string List(Exchange e, IReadOnlyList<int> holding)
    {
        var parts = e.AnyOf ? [string.Join(" or ", e.Wants.Select(NameOf).Distinct())]
            : e.Missing(holding).GroupBy(NameOf).Select(g => g.Count() > 1 ? $"{g.Count()} {g.Key}" : g.Key).ToList();
        if (e.Copper > 0) parts.Add(Currency.Format(e.Copper));
        return string.Join(", ", parts);
    }

    /// <summary>EverQuest has several items of one name, and creatures often take any of them. Those trades share a note.</summary>
    internal static string IdOf(int type, string zone, Exchange e)
    {
        string list = List(e);
        // Saved notes have their coins from copper to platinum, as amounts were once written.
        if (e.Copper > 0 && Currency.Format(e.Copper) is var coins) list = list[..^coins.Length] + string.Join("  ", coins.Split("  ").Reverse());
        return $"{zone}|{type}|{list}";
    }

    internal QuestNote? Find(string id) => Notes.Find(n => n.Id == id);

    /// <summary>Notes a trade, or opens it again when it was done before. Null when it is open already.</summary>
    internal QuestNote? Learn(SpawnedNpc npc, int type, string zone, string zoneName, Exchange e, string said)
    {
        string id = IdOf(type, zone, e);
        if (Find(id) is { } known)
        {
            if (!known.Done) return null;
            known.Done = false;
            return known;
        }
        var prize = e.Gives.FirstOrDefault(g => g.Length == 1) ?? e.Gives.FirstOrDefault();
        var note = new QuestNote
        {
            Id = id, Title = prize is { Length: 1 } ? NameOf(prize[0]) : $"{(e.Wants.Length > 0 ? NameOf(e.Wants[0]) : "Coins")} for {npc.Name}",
            Npc = npc.Name, ZoneName = zoneName, Said = said, Wants = e.Wants, AnyOf = e.AnyOf, Pieces = e.Pieces, Copper = e.Copper,
            Gives = [.. e.Gives], GivesCopper = e.GivesCopper, GivesExperience = e.GivesExperience,
        };
        Notes.Add(note);
        return note;
    }

    /// <summary>Someone gave the player a thing that someone else waits for.</summary>
    internal QuestNote? Carry(SpawnedNpc npc, string zoneName, int item, string said)
    {
        string id = "errand|" + item;
        if (Find(id) is { } known)
        {
            if (!known.Done) return null;
            known.Done = false;
            return known;
        }
        var note = new QuestNote { Id = id, Title = "Deliver " + NameOf(item), Npc = npc.Name, ZoneName = zoneName, Said = said, Wants = [item], Pieces = 1, Errand = true };
        Notes.Add(note);
        return note;
    }

    internal QuestEntry Entry(QuestNote note, Func<int, int> held)
    {
        var def = new QuestDef
        {
            Id = note.Id, Title = note.Title, GiverNpcId = note.Npc, MinLevel = 0, XpReward = note.GivesExperience, CoinRewardCopper = note.GivesCopper,
            Summary = note.Said + (note.Gives.Any(g => g.Length > 1) ? "\n\nOnly one of the listed rewards is given, at random." : ""),
            ItemRewards = note.Gives.SelectMany(g => g).Distinct().Select(i => DroppedItems.FindId(i)).OfType<string>().ToList(),
        };
        var entry = new QuestEntry { Def = def };
        void Step(string text, int need, int have)
        {
            var step = new QuestStepDef { Kind = QuestStepKind.CollectItem, Count = need, Description = text };
            def.Steps.Add(step);
            entry.Steps.Add(new QuestStepState { Def = step, Current = Math.Min(need, have) });
        }
        if (note.AnyOf) Step(string.Join(" or ", note.Wants.Select(NameOf)), note.Pieces, note.Wants.Sum(held));
        else foreach (var g in note.Wants.GroupBy(NameOf)) Step((note.Errand ? "Bring " : "") + g.Key, g.Count(), held(g.First()));
        if (note.Copper > 0) Step(Currency.Format(note.Copper), 1, held(0) >= note.Copper ? 1 : 0);
        return entry;
    }
}
