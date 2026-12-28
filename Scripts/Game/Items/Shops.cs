using CampCheck.Game.Content;

namespace CampCheck.Game.Items;

/// <summary>What sets one merchant apart from their list: what players sold them, and what is left of the goods they have few of.</summary>
public sealed class ShopShelf
{
    /// <summary>Oldest first. A stack that was used before keeps its spent charges.</summary>
    public List<InventoryItem> Bought { get; set; } = [];
    /// <summary>By item id. Null when everything is there.</summary>
    public Dictionary<string, int>? Left { get; set; }
    /// <summary>When the limited goods are back, in Unix seconds.</summary>
    public long RefillsAt { get; set; }

    internal bool IsPlain => Bought.Count == 0 && Left == null;
}

/// <summary>
/// The shelves of a zone's merchants. The private world has its own, and on a server everyone in the zone shares them.
/// docs/reference/merchants.md
/// </summary>
internal sealed class Shops
{
    /// <summary>A merchant with more than this gives up what lay there longest.</summary>
    internal const int MostKinds = 80;
    internal const int MostOfOne = 500;
    /// <summary>One day in Norrath.</summary>
    internal const int RefillSeconds = 72 * 60;

    private Dictionary<string, ShopShelf> _all = new();
    /// <summary>Unix seconds. Checks move it.</summary>
    internal Func<long> Now = () => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    internal Dictionary<string, ShopShelf>? Save()
    {
        foreach (string id in _all.Keys.ToList()) Of(id);
        var kept = _all.Where(s => !s.Value.IsPlain).ToDictionary(s => s.Key, s => s.Value);
        return kept.Count > 0 ? kept : null;
    }

    internal void Restore(Dictionary<string, ShopShelf>? saved)
    {
        _all = saved ?? new();
        foreach (ShopShelf shelf in _all.Values) Mend(shelf);
    }

    /// <summary>Only things that exist, in amounts that exist. Also for what a server sends.</summary>
    internal static ShopShelf Mend(ShopShelf shelf)
    {
        shelf.Bought = (shelf.Bought ?? []).Where(i => i != null && ItemDatabase.Get(i.Id) != null && i.Count > 0).TakeLast(MostKinds)
            .Select(i => new InventoryItem { Id = i.Id, Count = Math.Min(i.Count, MostOfOne), Used = Math.Max(0, i.Used) }).ToList();
        return shelf;
    }

    internal ShopShelf Of(string npc)
    {
        if (!_all.TryGetValue(npc, out var shelf)) _all[npc] = shelf = new();
        if (shelf.Left != null && Now() >= shelf.RefillsAt) shelf.Left = null;
        return shelf;
    }

    /// <summary>A player sold something. What the merchant sells without end is not worth a place on the shelf, and what does not last is thrown away.</summary>
    internal bool Give(string npc, string zone, NpcDef def, string id, int count, int used)
    {
        if (count < 1 || ItemDatabase.Get(id) is not { IsNoDrop: false, IsNoRent: false } item) return false;
        var shelf = Of(npc);
        var limits = MerchantStock.Limits(zone, def);
        // One with spent charges is not as good as new, so it stands beside the others.
        if (used <= 0 && limits.TryGetValue(item.Id, out int most))
        {
            if (shelf.Left == null || !shelf.Left.TryGetValue(item.Id, out int left)) return false;
            shelf.Left[item.Id] = Math.Min(most, left + Math.Min(count, most));
            return true;
        }
        if (!limits.ContainsKey(item.Id) && MerchantStock.For(zone, def).Any(o => o.Item == item)) return false;
        if (shelf.Bought.Find(i => i.Id == item.Id && i.Used == used) is { } stack) stack.Count = Math.Min(MostOfOne, stack.Count + Math.Min(count, MostOfOne));
        else shelf.Bought.Add(new InventoryItem { Id = item.Id, Count = Math.Min(count, MostOfOne), Used = Math.Max(0, used) });
        if (shelf.Bought.Count > MostKinds) shelf.Bought.RemoveAt(0);
        return true;
    }

    /// <summary>Takes something off the shelf for a buyer and returns how many there were.</summary>
    internal int Take(string npc, string zone, NpcDef def, string id, int count, int used)
    {
        if (count < 1) return 0;
        var shelf = Of(npc);
        if (shelf.Bought.Find(i => i.Id == id && i.Used == used) is { } stack)
        {
            count = Math.Min(count, stack.Count);
            if ((stack.Count -= count) <= 0) shelf.Bought.Remove(stack);
            return count;
        }
        if (!MerchantStock.Limits(zone, def).TryGetValue(id, out int most)) return 0;
        count = Math.Min(count, shelf.Left?.GetValueOrDefault(id, most) ?? most);
        if (count <= 0) return 0;
        if (shelf.Left == null) (shelf.Left, shelf.RefillsAt) = (new(), Now() + RefillSeconds);
        shelf.Left[id] = shelf.Left.GetValueOrDefault(id, most) - count;
        return count;
    }
}
