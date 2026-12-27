using System.Text.Json;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;

namespace CampCheck.Game.Items;

/// <summary>A pet that an item calls.</summary>
public sealed record ItemPet(int Race, int Level, int Hp, int DamageMin, int DamageMax, int Delay);

/// <summary>The spells behind clicks, procs and worn effects, from ItemSpells.json (written by tools/import-loot.cjs).</summary>
public static class ItemSpells
{
    private static readonly Lazy<(Dictionary<int, MobSpell> Spells, Dictionary<string, ItemPet> Pets)> Loaded = new(Load);

    public static IReadOnlyDictionary<int, MobSpell> All => Loaded.Value.Spells;
    public static MobSpell? Get(int id) => Loaded.Value.Spells.GetValueOrDefault(id);
    public static ItemPet? Pet(string type) => Loaded.Value.Pets.GetValueOrDefault(type);

    private static (Dictionary<int, MobSpell>, Dictionary<string, ItemPet>) Load()
    {
        using var stream = typeof(ItemSpells).Assembly.GetManifestResourceStream("ItemSpells.json")
            ?? throw new InvalidOperationException("ItemSpells.json is not embedded");
        using var json = JsonDocument.Parse(stream);
        var spells = json.RootElement.GetProperty("spells").EnumerateObject()
            .ToDictionary(row => int.Parse(row.Name), row => MobClassDatabase.ReadSpell(int.Parse(row.Name), row.Value));
        var pets = json.RootElement.GetProperty("pets").EnumerateObject().ToDictionary(row => row.Name, row =>
        {
            int[] n = row.Value.EnumerateArray().Select(v => v.GetInt32()).ToArray();
            return new ItemPet(n[0], n[1], n[2], n[3], n[4], n[5]);
        });
        return (spells, pets);
    }
}
