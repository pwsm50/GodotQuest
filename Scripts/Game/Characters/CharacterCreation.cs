using System;
using System.Collections.Generic;
using System.Linq;

namespace CampCheck.Game.Characters;

/// <summary>
/// The choices made on the new-character screen. Classic EQ creation order: race, class, gender,
/// face, name, deity, then attribute bonus points. This game uses the user's 2 bonus points.
/// </summary>
public sealed class CharacterDraft
{
    public string Name { get; set; } = "";
    public RaceId Race { get; set; } = RaceId.WoodElf;
    public ClassId Class { get; set; } = ClassId.Warrior;
    public GenderId Gender { get; set; } = GenderId.Male;
    public int FaceIndex { get; set; }
    public DeityId Deity { get; set; } = DeityId.Tunare;
    public Dictionary<StatId, int> BonusPoints { get; set; } = new();

    public int TotalBonusPoints => BonusPoints.Values.Sum();
    public int BonusIn(StatId stat) => BonusPoints.TryGetValue(stat, out int value) ? value : 0;

    public void SetBonus(StatId stat, int amount)
    {
        if (amount <= 0) BonusPoints.Remove(stat);
        else BonusPoints[stat] = amount;
    }

    public CharacterDraft Clone()
    {
        return new CharacterDraft
        {
            Name = Name,
            Race = Race,
            Class = Class,
            Gender = Gender,
            FaceIndex = FaceIndex,
            Deity = Deity,
            BonusPoints = new Dictionary<StatId, int>(BonusPoints),
        };
    }
}

/// <summary>Character creation rules: validation, available options, starting stats, and name rules.</summary>
public static class CharacterCreationRules
{
    /// <summary>
    /// The user explicitly asked for 2 points to assign at creation. Classic EverQuest gave 20-30
    /// (per-class values are kept on ClassDef.ClassicBonusPoints); change this constant to use classic values.
    /// </summary>
    public const int BonusAttributePoints = 2;

    public const int MinNameLength = 2;
    public const int MaxNameLength = 15;

    public static IReadOnlyList<ClassId> GetAvailableClasses(RaceId race)
        => ClassicCharacterData.GetPlayableClasses(race);

    public static IReadOnlyList<DeityId> GetAvailableDeities(RaceId race, ClassId cls)
        => ClassicCharacterData.GetDeities(race, cls);

    public static IReadOnlyList<int> GetFaces(RaceId race)
        => ClassicCharacterData.GetFaces(race);

    public static IReadOnlyList<GenderId> GetGenders() => new[] { GenderId.Male, GenderId.Female };

    /// <summary>Race base attributes plus the class adjustments (before the creation bonus points).</summary>
    public static Dictionary<StatId, int> GetBaseStats(RaceId race, ClassId cls)
    {
        var result = new Dictionary<StatId, int>();
        RaceDef raceDef = ClassicCharacterData.GetRace(race);
        ClassDef classDef = ClassicCharacterData.GetClass(cls);
        foreach (StatId stat in StatIds.All)
        {
            int value = raceDef.BaseStats.TryGetValue(stat, out int b) ? b : 75;
            if (classDef.StatAdjustments.TryGetValue(stat, out int adj)) value += adj;
            result[stat] = value;
        }
        return result;
    }

    public static Dictionary<StatId, int> GetStartingStatsWithBonus(CharacterDraft draft)
    {
        Dictionary<StatId, int> stats = GetBaseStats(draft.Race, draft.Class);
        foreach (KeyValuePair<StatId, int> kv in draft.BonusPoints)
            stats[kv.Key] = stats.TryGetValue(kv.Key, out int current) ? current + kv.Value : kv.Value;
        return stats;
    }

    /// <summary>Returns an empty list when the draft can be accepted by the Enter World button.</summary>
    public static IReadOnlyList<string> Validate(CharacterDraft draft)
    {
        var errors = new List<string>();
        if (draft == null)
        {
            errors.Add("No character draft.");
            return errors;
        }

        string nameError = ValidateName(draft.Name);
        if (nameError.Length > 0) errors.Add(nameError);

        if (!ClassicCharacterData.IsValidCombo(draft.Race, draft.Class))
        {
            RaceDef race = ClassicCharacterData.GetRace(draft.Race);
            errors.Add($"{race.Name} cannot be a {ClassicCharacterData.GetClass(draft.Class).Name} in classic EverQuest.");
        }

        int faceCount = ClassicCharacterData.GetRace(draft.Race).FaceCount;
        if (draft.FaceIndex < 0 || draft.FaceIndex >= faceCount)
            errors.Add($"Face must be between 0 and {faceCount - 1}.");

        IReadOnlyList<DeityId> deities = GetAvailableDeities(draft.Race, draft.Class);
        if (!deities.Contains(draft.Deity))
            errors.Add($"{ClassicCharacterData.GetDeity(draft.Deity).Name} is not a valid deity for this race and class.");

        int total = 0;
        foreach (KeyValuePair<StatId, int> kv in draft.BonusPoints)
        {
            if (!Enum.IsDefined(typeof(StatId), kv.Key))
            {
                errors.Add("Unknown attribute in bonus points.");
                continue;
            }
            if (kv.Value < 0)
                errors.Add($"Bonus points for {StatIds.DisplayName(kv.Key)} cannot be negative.");
            else if (kv.Value > BonusAttributePoints)
                errors.Add($"You can put at most {BonusAttributePoints} point(s) into {StatIds.DisplayName(kv.Key)}.");
            total += kv.Value;
        }
        if (total != BonusAttributePoints)
            errors.Add($"Assign exactly {BonusAttributePoints} attribute points (currently {total}).");

        if (deities.Count == 0)
            errors.Add("This race and class has no deity choices.");
        return errors;
    }

    public static bool IsValid(CharacterDraft draft) => Validate(draft).Count == 0;

    public static void ValidateOrThrow(CharacterDraft draft)
    {
        IReadOnlyList<string> errors = Validate(draft);
        if (errors.Count > 0) throw new ArgumentException("Invalid character: " + string.Join(" ", errors));
    }

    /// <summary>Classic names: letters only, 2-15 characters, no spaces, dashes, or special characters.</summary>
    public static string ValidateName(string? name)
    {
        string trimmed = (name ?? "").Trim();
        if (trimmed.Length == 0) return "Enter a character name.";
        if (trimmed.Length < MinNameLength) return $"Name must be at least {MinNameLength} letters.";
        if (trimmed.Length > MaxNameLength) return $"Name must be at most {MaxNameLength} letters.";
        foreach (char c in trimmed)
            if (!char.IsLetter(c)) return "Names can use letters only (no spaces, dashes, or numbers).";
        return "";
    }

    public static CharacterDraft CreateDefault()
    {
        var draft = new CharacterDraft
        {
            Race = RaceId.WoodElf,
            Class = ClassId.Ranger,
            Deity = DeityId.Tunare,
            Gender = GenderId.Male,
            FaceIndex = 0,
            Name = "Leafrunner",
        };
        draft.SetBonus(StatId.Dexterity, 1);
        draft.SetBonus(StatId.Stamina, 1);
        return draft;
    }

    private static readonly Dictionary<RaceId, string[]> SuggestedNames = new()
    {
        [RaceId.Human] = new[] { "Aldric", "Maren", "Tobias", "Elise", "Corwin", "Lyssa" },
        [RaceId.Barbarian] = new[] { "Hrothgar", "Sigrun", "Branok", "Astrid", "Torvald", "Yrsa" },
        [RaceId.Erudite] = new[] { "Vaelor", "Seraphine", "Caelum", "Mirelle", "Orin", "Thessa" },
        [RaceId.WoodElf] = new[] { "Leafrunner", "Aelar", "Sylwen", "Faelan", "Lirael", "Thalion" },
        [RaceId.HighElf] = new[] { "Elarion", "Aurelia", "Celenor", "Ithriel", "Vaelis", "Loriel" },
        [RaceId.DarkElf] = new[] { "Drizzt", "Vierna", "Zarion", "Malyx", "Ilphara", "Kaelith" },
        [RaceId.HalfElf] = new[] { "Riven", "Ariana", "Dael", "Mira", "Talon", "Selene" },
        [RaceId.Dwarf] = new[] { "Brom", "Helga", "Thrain", "Dagmar", "Gimli", "Astrid" },
        [RaceId.Troll] = new[] { "Grokk", "Zulga", "Morg", "Ushka", "Krag", "Vexa" },
        [RaceId.Ogre] = new[] { "Brugg", "Ogga", "Thokk", "Morga", "Grok", "Ugra" },
        [RaceId.Halfling] = new[] { "Pippin", "Daisy", "Merric", "Rosie", "Tolman", "Bree" },
        [RaceId.Gnome] = new[] { "Zeb", "Tink", "Fizzle", "Gizmo", "Nyx", "Wrench" },
    };

    public static string SuggestName(RaceId race, GenderId gender, Random? random = null)
    {
        string[] names = SuggestedNames.TryGetValue(race, out string[]? list) ? list : new[] { "Norrath" };
        random ??= Random.Shared;
        return names[random.Next(names.Length)];
    }
}
