namespace CampCheck.Game.Characters;

/// <summary>
/// The languages of Norrath by EverQuest's numbers, who speaks them from birth, and how words sound to those who do not.
/// The rules are those of the TAKP server. docs/reference/languages.md has the sources and the choices.
/// </summary>
internal static class Languages
{
    internal const int Common = 0, Barbarian = 1, Erudian = 2, Elvish = 3, DarkElvish = 4, Dwarvish = 5, Troll = 6, Ogre = 7, Gnomish = 8, Halfling = 9,
        ThievesCant = 10, ElderElvish = 12, CombineTongue = 16, Lizardman = 18, DarkSpeech = 23, VahShir = 24;
    /// <summary>Whoever has this much speaks a language fully.</summary>
    internal const int Fluent = 100;

    private static readonly string[] Names =
    [
        "Common Tongue", "Barbarian", "Erudian", "Elvish", "Dark Elvish", "Dwarvish", "Troll", "Ogre", "Gnomish", "Halfling", "Thieves Cant", "Old Erudian",
        "Elder Elvish", "Froglok", "Goblin", "Gnoll", "Combine Tongue", "Elder Teir'Dal", "Lizardman", "Orcish", "Faerie", "Dragon", "Elder Dragon",
        "Dark Speech", "Vah Shir",
    ];
    internal static int Count => Names.Length;
    internal static bool Exists(int language) => language >= 0 && language < Names.Length;
    internal static string Name(int language) => Exists(language) ? Names[language] : "an unknown tongue";

    /// <summary>A language by its number or the beginning of its name, or null.</summary>
    internal static int? Find(string text)
    {
        text = Plain(text);
        if (text == "") return null;
        if (int.TryParse(text, out int number)) return Exists(number) ? number : null;
        int exact = Array.FindIndex(Names, n => Plain(n) == text);
        if (exact >= 0) return exact;
        int near = Array.FindIndex(Names, n => Plain(n).StartsWith(text, StringComparison.Ordinal));
        return near >= 0 ? near : null;
    }

    private static string Plain(string text) => string.Concat(text.Where(char.IsLetterOrDigit)).ToLowerInvariant();

    /// <summary>What a character speaks from birth.</summary>
    internal static Dictionary<int, int> Native(RaceId race, ClassId cls)
    {
        var known = new Dictionary<int, int> { [Common] = Fluent };
        (int Language, int Skill)[] own = race switch
        {
            RaceId.Barbarian => [(Barbarian, 100)],
            RaceId.Erudite => [(Erudian, 100)],
            RaceId.WoodElf or RaceId.HalfElf => [(Elvish, 100)],
            RaceId.HighElf => [(Elvish, 100), (DarkElvish, 25), (ElderElvish, 25)],
            RaceId.DarkElf => [(DarkElvish, 100), (DarkSpeech, 100), (ElderElvish, 100), (Elvish, 25)],
            RaceId.Dwarf => [(Dwarvish, 100), (Gnomish, 25)],
            RaceId.Troll => [(Troll, 100), (DarkSpeech, 100)],
            RaceId.Ogre => [(Ogre, 100), (DarkSpeech, 100)],
            RaceId.Halfling => [(Halfling, 100)],
            RaceId.Gnome => [(Gnomish, 100), (Dwarvish, 25)],
            RaceId.Iksar => [(Lizardman, 100), (DarkSpeech, 100)],
            RaceId.VahShir => [(CombineTongue, 100), (VahShir, 100), (Erudian, 32)],
            _ => [],
        };
        foreach (var (language, skill) in own) known[language] = skill;
        if (cls == ClassId.Rogue) known[ThievesCant] = Fluent;
        return known;
    }

    /// <summary>
    /// What a listener makes of the words. The less one of the two knows of the language, the more letters are wrong.
    /// </summary>
    internal static string Heard(string words, int speaker, int listener, Random? dice = null)
        => Garbled(Garbled(words, Fluent - speaker, dice ?? Random.Shared), Fluent - listener, dice ?? Random.Shared);

    private static string Garbled(string words, int missing, Random dice)
        => missing <= 0 ? words : string.Concat(words.Select(c => char.IsLetter(c) && dice.Next(116) <= missing ? Letters[dice.Next(Letters.Length)] : c));

    private const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

    /// <summary>The chance, from 0 to 1, to pick up a point from someone in the group who speaks at least as well.</summary>
    internal static double LearnChance(int own, int speaker)
        => own >= Fluent || speaker < own ? 0 : (5 + (Math.Min(speaker, Fluent) - own) / 10) * 70 / 100 / 100.0;
}
