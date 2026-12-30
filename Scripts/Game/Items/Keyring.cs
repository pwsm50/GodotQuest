using System.Text.RegularExpressions;
using CampCheck.Game.Content;

namespace CampCheck.Game.Items;

/// <summary>Which items hang on the keyring instead of lying in the bags. docs/reference/keyring.md.</summary>
internal static class Keyring
{
    /// <summary>The id of the container, so that the rules for bags can tell it from the others.</summary>
    internal const string RingId="keyring";
    internal const int Row=6, Least=3*Row;

    /// <summary>Lets its owner into the trials of the Plane of Justice, which only a script knows.</summary>
    private const int MarkOfJustice=31599;
    /// <summary>EverQuest calls these keys, or they have the word in their name, but they are letters, trinkets and parts of something.</summary>
    private static readonly HashSet<int> NoKeys=
    [
        12270, // A Sealed Letter
        15934, // Encryption Key
        19716,19718, // Zazuzh's Idol and Ssraeshzian Insignia, two parts of the Ring of the Shissar
        21945,21948, // Polished Key Ring, Sterling Key Chain
        28637, // An Earth-Infused Crystal
        30057, // Golden Broken Key
    ];

    private static readonly Lazy<HashSet<string>> Ids=new(()=>
    {
        var numbers=ZoneDoorData.Zones.SelectMany(ZoneDoorData.Load).SelectMany(d=>d.Keys ?? []).Append(MarkOfJustice).ToHashSet();
        var ids=numbers.Select(DroppedItems.FindId).OfType<string>().ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach(var item in ItemDatabase.All)
            if(item.BagSlots==0 && !NoKeys.Contains(item.EqNumber) && (item.IsKeyInSource || item.Kind==ItemKind.Other && Regex.IsMatch(item.Name,@"\bkey\b",RegexOptions.IgnoreCase)))
                ids.Add(item.Id);
        return ids;
    });

    internal static IReadOnlyCollection<string> All=>Ids.Value;
    internal static bool IsKey(string id)=>Ids.Value.Contains(id);
}

// Keys have a place of their own, so they take none in the bags. The rest of the inventory's rules go for them as well.
public sealed partial class Inventory
{
    /// <summary>The keyring. Null in saves from before there was one, and in the packs that never had a key.</summary>
    public InventoryItem? Ring {get;set;}
    /// <summary>What has come on the ring since the player was last told.</summary>
    internal List<string> NewKeys {get;}=[];

    internal InventoryItem KeyRing=>Ring??=new(){Id=Keyring.RingId,Slots=new InventoryItem?[Keyring.Least]};
    /// <summary>Everything in the bags and on the keyring.</summary>
    internal IEnumerable<InventoryItem> Stock=>Ring==null ? Root.Contents() : Root.Contents().Concat(Ring.Contents());
    /// <summary>The same as containers, each with the slots that things lie in.</summary>
    internal IEnumerable<InventoryItem> Places=>Ring==null ? Containers(Root,0) : Containers(Root,0).Append(Ring);

    private void Hang(InventoryItem key)
    {
        var ring=KeyRing;
        int free=Array.IndexOf(ring.Slots,null);
        if(free<0)
        {
            free=ring.Slots.Length;
            ring.Slots=[..ring.Slots,..new InventoryItem?[Keyring.Row]];
        }
        ring.Slots[free]=key;
        NewKeys.Add(key.Id);
    }

    /// <summary>Hangs every key from the bags on the ring. What a trader offers in a satchel stays there.</summary>
    internal void GatherKeys()
    {
        var satchels=Satchels.ToHashSet();
        foreach(var bag in Containers(Root,0).Where(b=>!satchels.Contains(b)).ToList()) GatherKeys(bag);
    }

    internal void GatherKeys(InventoryItem from)
    {
        for(int i=0;i<from.Slots.Length;i++)
        {
            if(from.Slots[i] is not {} item || !Keyring.IsKey(item.Id)) continue;
            from.Slots[i]=null;
            Hang(item);
        }
    }
}
