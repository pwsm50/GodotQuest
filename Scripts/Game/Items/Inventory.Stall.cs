namespace CampCheck.Game.Items;

// What a player trader sells in the Bazaar lies in their trader's satchels. docs/reference/bazaar.md.
public sealed partial class Inventory
{
    /// <summary>EverQuest's number of the Trader's Satchel.</summary>
    internal const int SatchelNumber=17899;

    /// <summary>What the player asks for one of each item, in copper. Null without any.</summary>
    public Dictionary<string,int>? Prices {get;set;}
    /// <summary>Copper for something that the server has not yet confirmed as bought. A save keeps it, and loading gives it back.</summary>
    public int Pledge {get;set;}
    /// <summary>The player trades, so what is in the satchels stays there until the server says that it is sold.</summary>
    internal bool OnSale;

    internal int ReturnPledge()
    {
        int copper=Pledge;
        Pledge=0;
        return copper;
    }

    internal IEnumerable<InventoryItem> Satchels=>DroppedItems.FindId(SatchelNumber) is {} id ? Root.Slots.OfType<InventoryItem>().Where(i=>i.Id==id) : [];
    internal bool IsLocked(InventoryItem container)=>OnSale && Satchels.Any(s=>s==container || Depth(s,container)>=0);
    internal bool IsLocked(InventoryItem container,int index)=>OnSale && (IsLocked(container) || container.Slots[index] is {} item && Satchels.Contains(item));

    /// <summary>What can be sold from the satchels, with equal things counted together.</summary>
    internal List<(ItemDef Item,int Used,int Count)> Goods()=>Satchels.SelectMany(s=>s.Slots).OfType<InventoryItem>()
        .Where(i=>!i.Contents().Any() && ItemDatabase.Get(i.Id) is {IsNoDrop:false})
        .GroupBy(i=>(i.Id,i.Used)).Select(g=>(ItemDatabase.Get(g.Key.Id)!,g.Key.Used,g.Sum(i=>i.Count))).ToList();

    /// <summary>Takes sold goods out of the satchels.</summary>
    internal void Sell(string id,int used,int count)
    {
        foreach(var bag in Satchels)
            for(int i=0;i<bag.Slots.Length && count>0;i++)
            {
                if(bag.Slots[i] is not {} stack || stack.Id!=id || stack.Used!=used || stack.Contents().Any()) continue;
                int part=Math.Min(count,stack.Count);
                count-=part;
                if((stack.Count-=part)<=0) bag.Slots[i]=null;
            }
    }

    /// <summary>Free places that so many of an item need at most.</summary>
    internal static int PlacesFor(string id,int count)=>(count+Math.Max(1,ItemDatabase.Get(id)?.StackLimit??1)-1)/Math.Max(1,ItemDatabase.Get(id)?.StackLimit??1);
}
