using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace CampCheck.Game.Content;

/// <summary>The moments at which a creature may have something to say, by EverQuest's numbers.</summary>
internal enum WordsWhen { CalmsDown = 0, Attacks = 1, Dies = 2, Fell = 3, Greeted = 4, SlaysPlayer = 5, SlaysCreature = 6, Arrives = 7, Leaves = 8, Slays = 9 }

/// <summary>What creatures say, shout or do when they come, fight, win and die, from CreatureWords.json (written by tools/import-words.cjs).</summary>
internal static class CreatureWords
{
    /// <summary>To everybody around, without the creature's name in front.</summary>
    internal const int Aside = 3;
    internal const int Emote = 1, Shout = 2;

    private static readonly Lazy<Dictionary<int, (WordsWhen When, int How, string Text)[]>> ByType = new(Load);

    private static Dictionary<int, (WordsWhen, int, string)[]> Load()
    {
        using var stream = typeof(CreatureWords).Assembly.GetManifestResourceStream("CreatureWords.json") ?? throw new InvalidOperationException("CreatureWords.json is not embedded");
        using var doc = JsonDocument.Parse(stream);
        var result = new Dictionary<int, (WordsWhen, int, string)[]>();
        foreach (var set in doc.RootElement.EnumerateArray())
        {
            var words = set[1].EnumerateArray().Select(w => ((WordsWhen)w[0].GetInt32(), w[1].GetInt32(), w[2].GetString()!)).ToArray();
            foreach (var type in set[0].EnumerateArray()) result[type.GetInt32()] = words;
        }
        return result;
    }

    private static readonly string[] Classes =
        ["", "Warrior", "Cleric", "Paladin", "Ranger", "Shadow Knight", "Druid", "Monk", "Bard", "Rogue", "Shaman", "Necromancer", "Wizard", "Magician", "Enchanter", "Beastlord"];
    private static readonly string[] Races =
        ["", "Human", "Barbarian", "Erudite", "Wood Elf", "High Elf", "Dark Elf", "Half Elf", "Dwarf", "Troll", "Ogre", "Halfling", "Gnome"];

    /// <summary>By EverQuest's numbers.</summary>
    internal static string ClassName(int number) => Classes.ElementAtOrDefault(number) ?? "";
    internal static string RaceName(int number) => number switch { 128 => "Iksar", 130 => "Vah Shir", _ => Races.ElementAtOrDefault(number) ?? "" };

    internal static IReadOnlyCollection<int> Types => ByType.Value.Keys;
    internal static bool Has(int type, WordsWhen when) => ByType.Value.TryGetValue(type, out var words) && words.Any(w => w.When == when);

    /// <summary>One of the lines for this moment, or null.</summary>
    internal static (int How, string Text)? Pick(int type, WordsWhen when)
    {
        if (!ByType.Value.TryGetValue(type, out var words)) return null;
        var fitting = words.Where(w => w.When == when).ToList();
        if (fitting.Count == 0) return null;
        var (_, how, text) = fitting[Random.Shared.Next(fitting.Count)];
        return (how, text);
    }

    /// <summary>Puts the names in. EverQuest's sign for them is a dollar.</summary>
    internal static string Fill(string text, string creature, string foe, string foeClass, string foeRace)
        => text.Replace("$mname", creature).Replace("$name", foe).Replace("$class", foeClass).Replace("$race", foeRace);
}
