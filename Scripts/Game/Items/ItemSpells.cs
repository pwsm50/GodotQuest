using System.Text.Json;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;

namespace CampCheck.Game.Items;

/// <summary>A pet that an item calls.</summary>
public sealed record ItemPet(int Race, int Level, int Hp, int DamageMin, int DamageMax, int Delay);

/// <summary>The spells behind clicks, procs and worn effects, from ItemSpells.json (written by tools/import-loot.cjs) and Items.json (tools/import-items.cjs).</summary>
public static class ItemSpells
{
    private static readonly Lazy<(Dictionary<int, MobSpell> Spells, Dictionary<string, ItemPet> Pets)> Loaded = new(Load);

    public static IReadOnlyDictionary<int, MobSpell> All => Loaded.Value.Spells;
    public static MobSpell? Get(int id) => Loaded.Value.Spells.GetValueOrDefault(id);
    public static ItemPet? Pet(string type) => Loaded.Value.Pets.GetValueOrDefault(type);

    private static (Dictionary<int, MobSpell>, Dictionary<string, ItemPet>) Load()
    {
        var spells = new Dictionary<int, MobSpell>();
        var pets = new Dictionary<string, ItemPet>();
        foreach (string name in new[] { "ItemSpells.json", "RaidGear.json", "Items.json" })
        {
            using var stream = typeof(ItemSpells).Assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException(name + " is not embedded");
            using var json = JsonDocument.Parse(stream);
            foreach (JsonProperty row in json.RootElement.GetProperty("spells").EnumerateObject())
                spells.TryAdd(int.Parse(row.Name), MobClassDatabase.ReadSpell(int.Parse(row.Name), row.Value));
            foreach (JsonProperty row in json.RootElement.GetProperty("pets").EnumerateObject())
            {
                int[] n = row.Value.EnumerateArray().Select(v => v.GetInt32()).ToArray();
                pets.TryAdd(row.Name, new ItemPet(n[0], n[1], n[2], n[3], n[4], n[5]));
            }
        }
        return (spells, pets);
    }
}
