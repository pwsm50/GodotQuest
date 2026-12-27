namespace CampCheck.Game.Items;

/// <summary>Finds items by name for debug mode. The second and later items of the same name show their id.</summary>
internal sealed class ItemSearch(IEnumerable<ItemDef> items) : NameSearch<ItemDef>(Sources(items),MaxCount,item=>item.ItemType)
{
    internal const int MaxCount=1000;
    /// <summary>Every item in the game.</summary>
    internal static ItemSearch Catalog=>All.Value;
    private static readonly Lazy<ItemSearch> All=new(()=>new(ItemDatabase.All));

    private static IEnumerable<Source> Sources(IEnumerable<ItemDef> items)
    {
        var names=new HashSet<string>();
        return items.Select(item=>new Source(item,item.Id,item.Name,names.Add(Fold(item.Name)) ? item.Name : $"{item.Name} [{item.Id}]"));
    }
}
