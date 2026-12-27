using System.Text.Json;

namespace CampCheck.Game.Tradeskills;

public record Recipe(int Id, string Name, int Trade, int Minimum, int Trivial, bool NoFail,
    bool Quest, bool Enabled, bool Replace, int From, int To, string Required, string Excluded,
    int[] Containers, Dictionary<int,int> Inputs, Dictionary<int,int> Success, Dictionary<int,int> Failure);
public record Station(string Zone, int Id, int Type, float X, float Y, float Z, int From, int To,
    string Required, string Excluded);
public record Artisan(int ClassId, int RaceId, int Level, int Skill, int Cap, int Strength,
    int Dexterity, int Wisdom, int Intelligence);
public record CombineResult(bool Success, bool SkillUp, bool ConsumeContainer, Dictionary<int,int> Returns);

public record RecipeBook(Recipe[] Recipes, Station[] Objects)
{
    public static RecipeBook Load(string path = "Scripts/Game/Content/Recipes.json") =>
        JsonSerializer.Deserialize<RecipeBook>(File.ReadAllText(path)) ?? throw new InvalidDataException(path);

    // Each entry represents one unit, including duplicates. Return all candidates for ambiguous mixes.
    public IEnumerable<Recipe> Match(int container, IEnumerable<int> items, int expansion,
        IReadOnlySet<string>? flags = null)
    {
        var counts = items.CountBy(id => id).ToDictionary();
        return Recipes.Where(r => r.Enabled && r.Containers.Contains(container)
            && expansion >= r.From && (r.To < 0 || expansion <= r.To)
            && (r.Required == "" || flags?.Contains(r.Required) == true)
            && flags?.Contains(r.Excluded) != true
            && counts.Count > 0 && counts.Count == r.Inputs.Count
            && r.Inputs.All(pair => counts.GetValueOrDefault(pair.Key) == pair.Value));
    }

    // Null rejects the request without consuming ingredients or drawing a roll.
    public CombineResult? Combine(int recipeId, int container, IEnumerable<int> items,
        Artisan actor, Random random, int expansion = 0, IReadOnlySet<string>? flags = null)
    {
        var r = Match(container, items, expansion, flags).SingleOrDefault(x => x.Id == recipeId);
        if (r == null || actor.Skill < Math.Max(0, r.Minimum)
            || (r.Trade == 56 && actor.ClassId != 9)
            || (r.Trade == 57 && r.Trivial > 0 && actor.RaceId != 12)
            || (r.Trade == 59 && (actor.ClassId != 10 || actor.Level < 25))) return null;

        double chance = actor.Skill + (r.Trivial > 68 ? 51.5 - .75 * r.Trivial : 66 - r.Trivial);
        bool won = r.NoFail || r.Trade == 75 || random.NextDouble() * 100 < Math.Clamp(chance, 5, 95);
        bool gain = actor.Skill < Math.Min(actor.Cap, r.Trivial) && Improves(actor, r.Trade, won, random);
        return new(won, gain, won && r.Replace, new(won ? r.Success : r.Failure));
    }

    private static bool Improves(Artisan a, int trade, bool won, Random random)
    {
        int mental = Math.Max(a.Wisdom, a.Intelligence);
        int stat = trade switch {
            56 or 64 => Math.Max(mental, a.Dexterity),
            63 => Math.Max(mental, a.Strength),
            _ => mental - 15
        };
        int difficulty = trade switch {
            55 => 8, 56 or 57 or 61 or 63 => 2, 58 => 1,
            59 or 64 or 69 => 4, 60 or 65 or 68 => 3, _ => 0
        };
        return difficulty > 0 && 1 + random.NextDouble() * 999 < stat * 10.0 / difficulty / (won ? 1 : 2)
            && (a.Skill <= 15 || random.Next(1, 201) > Math.Min(190, a.Skill));
    }
}
