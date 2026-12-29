using System.Text.RegularExpressions;
using CampCheck.Game.Content;
using MoonSharp.Interpreter;

namespace CampCheck.Game.Quests;

/// <summary>A trade a creature accepts now: what it wants, and what it gives for that.</summary>
internal sealed class Exchange
{
    /// <summary>EverQuest item numbers, one entry for each piece.</summary>
    public int[] Wants { get; init; } = [];
    /// <summary>True when any mix of the wanted kinds will do, Pieces in all.</summary>
    public bool AnyOf { get; init; }
    public int Pieces { get; init; }
    public int Copper { get; init; }
    /// <summary>The creature keeps the pieces that it has, so that several players can bring a set together.</summary>
    public bool Pools { get; init; }
    /// <summary>What comes back. A list within the list is a random pick.</summary>
    public List<int[]> Gives { get; } = [];
    public int GivesCopper { get; set; }
    public int GivesExperience { get; set; }
    public string Reply { get; set; } = "";
    /// <summary>What is still missing for a creature that holds these. For a mix it is every kind that will do.</summary>
    internal List<int> Missing(IReadOnlyList<int> holding)
    {
        var left = Wants.ToList();
        if (Pools && !AnyOf) foreach (int item in holding) left.Remove(item);
        return left;
    }
    /// <summary>How many pieces are still missing.</summary>
    internal int Short(IReadOnlyList<int> holding) => AnyOf ? Pieces - (Pools ? Math.Min(Pieces - 1, holding.Count(Wants.Contains)) : 0) : Missing(holding).Count;
    /// <summary>Whether these make it complete, with what the creature holds.</summary>
    internal bool Fits(IReadOnlyList<int> items, int copper, IReadOnlyList<int> holding)
        => copper >= Copper && (AnyOf ? items.Count(Wants.Contains) >= Short(holding) : Missing(holding).GroupBy(i => i).All(g => items.Count(i => i == g.Key) >= g.Count()))
            && (Wants.Length == 0 || Copper > 0 || items.Any(Wants.Contains));

    public string Key => $"{string.Join(",", Wants.Order())}{(AnyOf ? "*" + Pieces : "")}+{Copper}";
    public bool Rewards => Gives.Count > 0 || GivesCopper > 0 || GivesExperience > 0;
}

// Trying a script out to learn what a creature would say, without saying it.
internal sealed partial class QuestEngine
{
    private readonly List<string> _patterns = [];
    private readonly Dictionary<int, int[]> _picks = new();
    private readonly List<Exchange> _asked = [];
    private Exchange? _granted;
    private bool _grantedOnce;
    /// <summary>During a rehearsal: the script tried to do something in the world.</summary>
    internal bool WouldAct { get; set; }

    private void WatchTalk()
    {
        // Every phrase a script listens for goes past here.
        var strings = _lua.Globals.Get("string").Table;
        var find = strings.Get("findi");
        strings["findi"] = Command((context, a) =>
        {
            _patterns.Add(a.Text(1));
            return context.Call(find, Rest(a));
        });
        _eq["ChooseRandom"] = Command((_, a) =>
        {
            int[] all = Enumerable.Range(0, a.Count).Select(i => a.Int(i)).ToArray();
            if (a.Count > 0) _picks[all[0]] = all.Distinct().ToArray();
            return a[0];
        });
    }

    private DynValue Rehearsed(string check, LuaArgs a)
    {
        Exchange wanted;
        if (check == "check_turn_in")
        {
            if (a.Table(2) is not { } list) return DynValue.False;
            int[] items = Enumerable.Range(1, 4).Select(i => (int)(list.Get("item" + i).CastToNumber() ?? 0)).Where(i => i > 0).ToArray();
            wanted = new Exchange { Wants = items, Pieces = items.Length, Copper = Coins(list), Pools = a.Int(3, 1) != 0 };
        }
        else
        {
            int[] kinds = a.Table(2)?.Values.Select(v => (int)(v.CastToNumber() ?? 0)).Where(i => i > 0).Distinct().ToArray() ?? [];
            int pieces = Math.Clamp(a.Int(3, 1), 1, 4);
            wanted = new Exchange { Wants = kinds, Pieces = pieces, AnyOf = true, Pools = pieces > 1 };
        }
        if (wanted.Wants.Length + wanted.Copper > 0 && _granted == null && _asked.All(e => e.Key != wanted.Key)) _asked.Add(wanted);
        bool yes = !_grantedOnce && _granted?.Key == wanted.Key;
        if (yes) _grantedOnce = true;
        return check == "check_turn_in" ? DynValue.NewBoolean(yes) : DynValue.NewNumber(yes ? 1 : 0);
    }

    /// <summary>What it would trade for right now. Standing, level, race and class decide, as in the script.</summary>
    internal List<Exchange> Exchanges(SpawnedNpc npc, RehearsalWorld stage)
    {
        LifeOf(npc);
        _asked.Clear();
        _granted = null;
        stage.Clear();
        void Offer(Table e) => e["trade"] = TradeTable([], 0);
        if (!Fire(npc, "trade", Offer)) return [];
        var all = _asked.ToList();
        foreach (var one in all)
        {
            stage.Clear();
            _picks.Clear();
            (_granted, _grantedOnce) = (one, false);
            Fire(npc, "trade", Offer);
            _granted = null;
            one.Gives.Clear();
            foreach (int item in stage.Items) one.Gives.Add(_picks.GetValueOrDefault(item) ?? [item]);
            (one.GivesCopper, one.GivesExperience, one.Reply) = (stage.Copper, stage.Experience, stage.Heard);
        }
        return all;
    }

    /// <summary>What it would answer to these words. Empty when it would say nothing.</summary>
    internal string Answer(SpawnedNpc npc, string words, RehearsalWorld stage)
    {
        LifeOf(npc);
        stage.Clear();
        _patterns.Clear();
        WouldAct = false;
        Say(npc, words);
        return stage.Heard;
    }

    /// <summary>For checks: words for everything that the last answer listened for.</summary>
    internal List<string> Cues => _patterns.Distinct().Select(Spoken).Where(p => p.Length > 0).ToList();

    [GeneratedRegex(@"\[+([^\[\]]{2,90})\]+")]
    private static partial Regex Bracketed();
    [GeneratedRegex(@"%[a-zA-Z]|[\^$*+?()\[\]]|\.(?=[*+-])|(?<=\.)-")]
    private static partial Regex PatternSigns();
    [GeneratedRegex(@"[a-z']{3,}", RegexOptions.IgnoreCase)]
    private static partial Regex Word();

    /// <summary>The phrases in brackets that it reacts to, each with words that work.</summary>
    internal List<(string Shown, string Words)> Topics(SpawnedNpc npc, string line, RehearsalWorld stage)
    {
        var found = new List<(string, string)>();
        foreach (string shown in Bracketed().Matches(line).Select(m => m.Groups[1].Value.Trim().TrimEnd('.', ',', '!')).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (Answer(npc, shown, stage) is { Length: > 0 } || stage.Acted || WouldAct) { found.Add((shown, shown)); continue; }
            // The script waits for other words than its own hint. Take the phrase that shares most with the hint.
            var hint = Word().Matches(shown).Select(m => Stem(m.Value)).ToHashSet();
            var best = _patterns.Distinct().Select(p => (Text: Spoken(p), Shared: Word().Matches(Spoken(p)).Count(m => hint.Contains(Stem(m.Value)))))
                .Where(p => p.Shared > 0).OrderByDescending(p => p.Shared).ToList();
            foreach (var (text, _) in best)
                if (Answer(npc, text, stage) is { Length: > 0 } || stage.Acted || WouldAct) { found.Add((shown, text)); break; }
        }
        return found;
    }

    private static string Stem(string word)
    {
        word = word.ToLowerInvariant();
        return word.EndsWith('s') && word.Length > 4 ? word[..^1] : word;
    }

    /// <summary>A Lua pattern as words that it matches.</summary>
    private static string Spoken(string pattern) => Regex.Replace(PatternSigns().Replace(pattern.Replace("%s", " ").Replace(".*", " ").Replace(".+", " "), ""), @"[. ]+", " ").Trim();
}

/// <summary>The stage for a rehearsal: everything looks real, nothing moves, and it notes what was said and given.</summary>
internal sealed class RehearsalWorld(QuestWorld real) : QuestWorld
{
    private readonly List<string> _heard = [];
    private QuestMemory _memory = real.Memory.Copy();

    public List<int> Items { get; } = [];
    public int Copper { get; private set; }
    public int Experience { get; private set; }
    /// <summary>It did something besides talking.</summary>
    public bool Acted => Items.Count > 0 || Copper > 0 || Experience > 0;
    public string Heard => string.Join("\n", _heard);

    internal void Clear()
    {
        _heard.Clear();
        Items.Clear();
        Copper = Experience = 0;
        _memory = real.Memory.Copy();
    }

    public override string Zone => real.Zone;
    public override int ZoneId => real.ZoneId;
    public override int NumberOf(string zone) => real.NumberOf(zone);
    public override ZonePopulation? Scripted => real.Scripted;
    public override IEnumerable<SpawnedNpc> Living => real.Living;
    public override int TypeOf(SpawnedNpc npc) => real.TypeOf(npc);
    public override int Hour => real.Hour;
    public override int Minute => real.Minute;
    public override double Now => real.Now;
    public override long Date => real.Date;
    public override EqPlace PlaceOf(SpawnedNpc npc) => real.PlaceOf(npc);
    public override EqPlace HomeOf(SpawnedNpc npc) => real.HomeOf(npc);
    public override SpawnedNpc? AtPoint(int spawnPoint) => real.AtPoint(spawnPoint);
    public override string PlayerName => real.PlayerName;
    public override int Level => real.Level;
    public override int Race => real.Race;
    public override int Class => real.Class;
    public override int Deity => real.Deity;
    public override int Gender => real.Gender;
    public override int PlayerHp => real.PlayerHp;
    public override int PlayerMaxHp => real.PlayerMaxHp;
    public override EqPlace PlayerPlace => real.PlayerPlace;
    public override int SkillOf(int eqSkill) => real.SkillOf(eqSkill);
    public override int Tongue => real.Tongue;
    public override int Speaks(int language) => real.Speaks(language);
    public override bool Has(int item) => real.Has(item);
    public override int Standing(int faction) => real.Standing(faction);
    public override int StandingWith(SpawnedNpc npc) => real.StandingWith(npc);
    public override QuestMemory Memory => _memory;
    public override IEnumerable<GroundThing> Ground => real.Ground;

    public override void Speak(SpawnedNpc npc, string words, Speech how) => _heard.Add(how == Speech.Emote ? $"{npc.Name} {words}" : words);
    public override void Tell(string text) => _heard.Add(text);
    public override void Announce(string text) => _heard.Add(text);
    public override void Give(int item, int count) => Items.AddRange(Enumerable.Repeat(item, Math.Max(1, count)));
    public override void AddCopper(int copper) => Copper += copper;
    public override void AddExperience(int xp) => Experience += xp;
}
