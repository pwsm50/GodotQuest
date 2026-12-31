namespace CampCheck.Game.Items;

public static class Currency
{
    /// <summary>"1p  2g  3s  4c", without what is zero unless it is a wallet.</summary>
    public static string Format(int copper, bool wallet=false)
    {
        int n=Math.Max(0,copper);
        string[] units=["p","g","s","c"];
        int[] values=[n/1000,n/100%10,n/10%10,n%10];
        return string.Join("  ",values.Select((v,i)=>wallet || v>0 || (n==0 && i==3) ? $"{v:N0}{units[i]}" : "").Where(s=>s.Length>0));
    }

    /// <summary>Reads coins as people type them: "12p 5s", or "12" for platinum. Null when it is no amount.</summary>
    internal static int? Read(string text)
    {
        long sum=0,number=-1;
        foreach(char c in text.Trim().ToLowerInvariant()+" ")
        {
            if(char.IsAsciiDigit(c)) { number=Math.Max(0,number)*10+(c-'0'); if(number>int.MaxValue) return null; continue; }
            if(c is ' ' or ',') continue;
            int worth=c switch { 'p'=>1000,'g'=>100,'s'=>10,'c'=>1,_=>0 };
            if(worth==0 || number<0) return null;
            sum+=number*worth;
            number=-1;
        }
        if(number>=0) sum+=number*1000;
        return sum<=int.MaxValue ? (int)sum : null;
    }
}

/// <summary>Where a container's own window sits. Travels with the container and its save record.</summary>
public sealed class BagWindowSave
{
    public float X {get;set;}
    public float Y {get;set;}
    public int Columns {get;set;}=3;
    public int Cell {get;set;}=65;
    public bool Locked {get;set;}
    /// <summary>For the windows that are snapped to it.</summary>
    public string Id {get;set;}="";
    /// <summary>For each shape of screen, with the cell as its scale. X, Y, Columns and Cell are from before there were several.</summary>
    public List<ScreenPlace>? Places {get;set;}
}

public sealed class InventoryItem
{
    public string Id {get;set;}="";
    public int Count {get;set;}=1;
    /// <summary>Charges already spent. A new item has all of them.</summary>
    public int Used {get;set;}
    public InventoryItem?[] Slots {get;set;}=[];
    public BagWindowSave? Window {get;set;}

    internal IEnumerable<InventoryItem> Contents()
    {
        foreach(var item in Slots)
        {
            if(item==null) continue;
            yield return item;
            foreach(var child in item.Contents()) yield return child;
        }
    }
}

public sealed partial class Inventory
{
    public InventoryItem Root {get;set;}=new(){Slots=new InventoryItem?[12]};
    // Legacy saves and guaranteed quest rewards may exceed the available space.
    public List<string> Overflow {get;set;}=[];
    /// <summary>The same for things with spent charges, which would come back full from <see cref="Overflow"/>. Null without any.</summary>
    public List<InventoryItem>? Worn {get;set;}
    /// <summary>One place for what was just picked up and has no other yet. The pointer carries it. Null without any.</summary>
    public InventoryItem? Hand {get;set;}
    /// <summary>What lies in the window of a trade with another player. Null without one. A save keeps it, and loading gives it back.</summary>
    public InventoryItem? Offer {get;set;}
    public int OfferCopper {get;set;}
    /// <summary>What lies in the window for giving things to a creature. Null without one. A save keeps it, and loading gives it back.</summary>
    public InventoryItem? Handing {get;set;}
    /// <summary>The player has accepted the trade, so nothing goes in or out.</summary>
    internal bool Sealed;
    /// <summary>The bank while its window is open. Null otherwise, so nothing reaches in from elsewhere.</summary>
    internal Vault? Vault;
    /// <summary>What the owner has besides this, which counts for Lore items: worn and in the bank.</summary>
    internal Func<IEnumerable<string>>? Elsewhere;
    internal IEnumerable<string> AllIds()=>Contents().SelectMany(x=>Enumerable.Repeat(x.Id,x.Count)).Concat(Overflow).Concat(Worn?.Select(x=>x.Id)??[]);
    internal int Waiting=>Overflow.Count+(Worn?.Count??0);

    internal int CountOf(string id)=>Contents().Where(x=>x.Id==id).Sum(x=>x.Count);
    private IEnumerable<InventoryItem> Contents()=>Stock.Concat(Hand?.Contents()??[]);

    internal bool InHand(InventoryItem? container)=>container!=null && container==Hand;
    /// <summary>What came up from the ground and is still on the pointer.</summary>
    internal InventoryItem? Lifted=>Hand?.Slots.ElementAtOrDefault(0);
    /// <summary>Takes something up. False when there is something in hand already.</summary>
    internal bool Lift(InventoryItem item)
    {
        if(Lifted!=null) return false;
        Hand=new(){Slots=[item]};
        return true;
    }

    /// <summary>Takes so many of a stack in hand, on top of the same that are there. False when that cannot be.</summary>
    internal bool LiftFrom(InventoryItem from,int index,int count)
    {
        if(from.Slots.ElementAtOrDefault(index) is not {} stack || InHand(from) || ItemDatabase.Get(stack.Id) is not {StackLimit:>1}) return false;
        if(Lifted is {} held && (held.Id!=stack.Id || held.Used!=stack.Used)) return false;
        Hand??=new(){Slots=[null]};
        bool taken=count<stack.Count ? Split(from,index,Hand,0,count) : Move(from,index,Hand,0);
        if(Lifted==null) Hand=null;
        return taken;
    }

    /// <summary>Puts one of what is in hand in a slot that is empty or has the same.</summary>
    internal bool PutOne(InventoryItem to,int dest)
    {
        if(Lifted is not {} held || to.Slots.ElementAtOrDefault(dest) is {} there && (there.Id!=held.Id || there.Used!=held.Used)) return false;
        if(!(held.Count>1 ? Split(Hand!,0,to,dest,1) : Move(Hand!,0,to,dest))) return false;
        if(Lifted==null) Hand=null;
        return true;
    }

    /// <summary>Puts what is in hand with the rest, first where it came from. False when it stays, or some of it, because there is no room.</summary>
    internal bool PutAway(InventoryItem? home=null,int index=0)
    {
        if(home!=null && Holds(home)) while(PutOne(home,index)) { }
        if(Lifted is not {} item) return true;
        if(!item.Contents().Any())
        {
            if((item.Count=Store(item.Id,item.Count,item.Used))>0) return false;
            Hand=null;
            return true;
        }
        if(!StoreWhole(item)) return false;
        Hand=null;
        return true;
    }

    /// <summary>Like <see cref="PutAway"/>, but without room it waits for some.</summary>
    internal void EmptyHand()
    {
        if(Lifted is not {} item) return;
        Hand=null;
        Receive(item);
    }

    internal void OpenOffer(int places) => (Offer,OfferCopper,Sealed)=(new(){Slots=new InventoryItem?[places]},0,false);
    internal void CloseOffer() => (Offer,OfferCopper,Sealed)=(null,0,false);
    internal bool InOffer(InventoryItem container)=>Offer!=null && Depth(Offer,container)>=0;
    internal bool InHanding(InventoryItem container)=>Handing!=null && Depth(Handing,container)>=0;
    /// <summary>In one of the two windows from which things leave the player. They are neither worn, used nor thrown away from there.</summary>
    internal bool OnTable(InventoryItem container)=>InOffer(container) || InHanding(container);
    internal bool InVault(InventoryItem container)=>Vault!=null && (Depth(Vault.Own,container)>=0 || InSharedVault(container));
    internal bool InSharedVault(InventoryItem container)=>Vault!=null && Depth(Vault.Shared,container)>=0;
    /// <summary>Whoever gets the things in there may be somebody else, so No Drop items stay out.</summary>
    internal bool LeavesOwner(InventoryItem container)=>InOffer(container) || InSharedVault(container);

    /// <summary>Takes back what was offered. The result is the coins, which are not kept here.</summary>
    internal int ReturnOffer()
    {
        var (offer,copper)=(Offer,OfferCopper);
        CloseOffer();
        foreach(var item in offer?.Slots.OfType<InventoryItem>()??[]) Receive(item);
        return copper;
    }

    /// <summary>Takes back what was meant for a creature. False when there was nothing.</summary>
    internal bool ReturnHanding()
    {
        var things=Handing?.Slots.OfType<InventoryItem>().ToList()??[];
        Handing=null;
        foreach(var item in things) Receive(item);
        return things.Count>0;
    }

    /// <summary>An item as another game or a save describes it. Only things that exist and may change hands, in amounts that exist.</summary>
    /// <param name="bound">The server gives it to its first owner, so it may be No Drop.</param>
    internal static InventoryItem? Sound(InventoryItem? item,int depth=0,bool bound=false)
    {
        if(item==null || depth>9 || ItemDatabase.Get(item.Id) is not {} def || def.IsNoDrop && !bound) return null;
        return new()
        {
            Id=item.Id, Count=Math.Clamp(item.Count,1,Math.Max(1,def.StackLimit)), Used=Math.Max(0,item.Used), Window=item.Window,
            Slots=Enumerable.Range(0,def.BagSlots).Select(i=>Sound(item.Slots?.ElementAtOrDefault(i),depth+1)).ToArray(),
        };
    }

    /// <summary>Whether a bag takes something of that size. Slots that belong to no bag take everything. What lies in a bag that is too small stays there.</summary>
    internal static bool Takes(InventoryItem container,string id)=>container.Id==Keyring.RingId ? Keyring.IsKey(id) :
        ItemDatabase.Get(container.Id) is not {} bag || ItemDatabase.Get(id) is not {} item || item.Size<=bag.BagFits;

    /// <summary>Lies inside another bag, so it stays closed and nothing goes in. Older saves may still have things in one, which come out with the bag.</summary>
    internal bool IsInner(InventoryItem container)=>container.Id!="" && Level(container)>1;
    /// <summary>Only an empty bag goes into a bag, and nothing goes into one that is inside another.</summary>
    internal bool Nests(InventoryItem to,InventoryItem item)=>to.Id=="" || !IsInner(to) && !item.Contents().Any();
    /// <summary>A bag that holds a filled one, from before there was that rule. It does not change hands like this.</summary>
    internal static bool HoldsFilled(InventoryItem? item)=>item?.Slots?.Any(s=>s?.Slots?.Any(x=>x!=null)==true)==true;
    /// <summary>Where new things can go: the slots of the inventory and of the bags in them.</summary>
    private IEnumerable<InventoryItem> Open=>Root.Slots.OfType<InventoryItem>().Where(b=>b.Slots.Length>0).Prepend(Root);

    /// <summary>Whether so many of one item, each in a slot of its own, find a free place.</summary>
    internal bool HasRoom(string id,int places=1)=>HasRoom(Enumerable.Repeat(id,places));
    internal bool HasRoom(IEnumerable<string> ids)=>HasRoom(ids,0);
    /// <summary>The same for things that may have others in them. A filled bag needs one of the inventory's own slots.</summary>
    internal bool HasRoom(IReadOnlyCollection<InventoryItem> items)=>HasRoom(items.Where(i=>!i.Contents().Any()).Select(i=>i.Id),items.Count(i=>i.Contents().Any()));
    private bool HasRoom(IEnumerable<string> ids,int filled)
    {
        ids=ids.Where(id=>!Keyring.IsKey(id));
        int own=Root.Slots.Count(s=>s==null);
        if(filled>own) return false;
        // The largest goes where the largest fits, and so on down.
        var free=Enumerable.Repeat(ItemSize.Giant,own-filled).Concat(Open.Skip(1).SelectMany(bag=>Enumerable.Repeat(ItemDatabase.Get(bag.Id)?.BagFits??ItemSize.Giant,bag.Slots.Count(s=>s==null)))).OrderDescending().ToArray();
        var need=ids.Select(id=>ItemDatabase.Get(id)?.Size??0).OrderDescending().ToArray();
        return need.Length<=free.Length && need.Zip(free).All(p=>p.First<=p.Second);
    }

    /// <summary>What to tell the player when something found no place.</summary>
    internal string NoRoomFor(string id)=>Open.Any(bag=>bag.Slots.Contains(null)) && ItemDatabase.Get(id) is {} item && !HasRoom(id)
        ? $"{item.Name} is too large for your bags with free space." : "Your inventory is full.";

    /// <summary>Stores an item with everything in it. Without a free slot it waits for one.</summary>
    internal void Receive(InventoryItem item)
    {
        if(!item.Contents().Any())
        {
            Await(item.Id,Store(item.Id,item.Count,item.Used),item.Used);
            return;
        }
        if(StoreWhole(item)) return;
        foreach(var x in item.Contents().Append(item).ToList()) Await(x.Id,x.Count,x.Used);
    }

    /// <summary>Finds a slot of the inventory itself for a bag with everything in it.</summary>
    private bool StoreWhole(InventoryItem item)
    {
        if(Array.IndexOf(Root.Slots,null) is not (>=0 and var free) || Height(item)>10) return false;
        Root.Slots[free]=item;
        return true;
    }

    /// <summary>Things without a free slot wait for one.</summary>
    private void Await(string id,int count,int used)
    {
        if(used<=0) Overflow.AddRange(Enumerable.Repeat(id,count));
        else for(;count>0;count--) (Worn??=[]).Add(new(){Id=id,Used=used});
    }

    /// <summary>No Drop items stay with their owner, also inside a bag.</summary>
    internal static bool IsBound(InventoryItem item)=>item.Contents().Append(item).Any(x=>ItemDatabase.Get(x.Id)?.IsNoDrop==true);

    private int Level(InventoryItem container)
    {
        foreach(var place in new[]{Hand,Ring,Offer,Handing,Vault?.Own,Vault?.Shared})
            if(place!=null && Depth(place,container) is >=0 and var d) return d;
        return Depth(Root,container);
    }

    /// <summary>A Lore item that the owner has already, so that no other one can come in.</summary>
    internal bool Refuses(string id)=>ItemDatabase.Get(id) is {IsLore:true} item && Owns(item);
    /// <summary>Whether the owner has it anywhere: worn, carried, in the bank or in the window of a trade.</summary>
    internal bool Has(string? id)=>ItemDatabase.Get(id??"") is {} item && Owns(item);
    private bool Owns(ItemDef item)=>AllIds().Concat(Offer?.Contents().Select(x=>x.Id)??[]).Concat(Handing?.Contents().Select(x=>x.Id)??[]).Concat(Elsewhere?.Invoke()??[])
        .Any(id=>ItemDatabase.Get(id) is {} held && held.IsSameAs(item));
    /// <summary>Of a Lore item only one can come in, and none when the owner has it already.</summary>
    private int Allowed(string id,int quantity)=>ItemDatabase.Get(id) is not {IsLore:true} item ? quantity : Owns(item) ? 0 : Math.Min(1,quantity);

    /// <summary>Stores new items and returns how many did not come in. <see cref="Store"/> is for things that the owner had before.</summary>
    internal int Gain(string id,int quantity=1,int used=0)
    {
        int allowed=Allowed(id,quantity);
        return allowed<=0 ? quantity : quantity-allowed+Store(id,allowed,used);
    }

    /// <summary>Like <see cref="Gain"/>, into one chosen slot.</summary>
    internal int GainAt(InventoryItem to,int dest,string id,int quantity=1,int used=0)
    {
        int allowed=Allowed(id,quantity);
        return allowed<=0 ? quantity : quantity-allowed+(Keyring.IsKey(id) && Depth(Root,to)>=0 ? Store(id,allowed,used) : StoreAt(to,dest,id,allowed,used));
    }

    /// <summary>Clears out what does not last. What was in a bag of that kind stays.</summary>
    internal void Expire()
    {
        var left=new List<InventoryItem>();
        Clear(Root,left);
        if(Hand!=null) Clear(Hand,left);
        if(Ring!=null) Clear(Ring,left);
        foreach(var item in left) Receive(item);
        Overflow.RemoveAll(IsFleeting);
        Worn?.RemoveAll(x=>IsFleeting(x.Id));
    }

    internal static bool IsFleeting(string id)=>ItemDatabase.Get(id)?.IsNoRent==true;
    internal static void Clear(InventoryItem container,List<InventoryItem> left)
    {
        for(int i=0;i<container.Slots.Length;i++)
        {
            if(container.Slots[i] is not {} item) continue;
            Clear(item,left);
            if(!IsFleeting(item.Id)) continue;
            left.AddRange(item.Slots.OfType<InventoryItem>());
            container.Slots[i]=null;
        }
    }

    internal int Store(string id,int quantity=1,int used=0)
    {
        if(Keyring.IsKey(id))
        {
            for(;quantity>0;quantity--) Hang(Create(id,1,used));
            return 0;
        }
        var def=ItemDatabase.Get(id);
        int limit=Math.Max(1,def?.StackLimit??1);
        if(limit>1)
            foreach(var stack in Open.SelectMany(b=>b.Slots).OfType<InventoryItem>().Where(x=>x.Id==id && x.Count<limit))
            {
                int add=Math.Min(quantity,limit-stack.Count);
                stack.Count+=add;
                if((quantity-=add)==0) return 0;
            }
        foreach(var bag in Open.Where(b=>Takes(b,id)).ToList())
            for(int i=0;i<bag.Slots.Length;i++)
            {
                if(bag.Slots[i]!=null) continue;
                int add=Math.Min(quantity,limit);
                bag.Slots[i]=Create(id,add,used);
                if((quantity-=add)==0) return 0;
            }
        return quantity;
    }

    internal static InventoryItem Create(string id,int count=1,int used=0)=>
        new(){Id=id,Count=count,Used=used,Slots=new InventoryItem?[ItemDatabase.Get(id)?.BagSlots??0]};

    /// <summary>Puts new items in one chosen slot and returns how many did not fit.</summary>
    internal int StoreAt(InventoryItem to,int dest,string id,int quantity=1,int used=0)=>
        to.Slots[dest]==null && !Takes(to,id) ? quantity : Put(to,dest,id,quantity,used);

    private int Put(InventoryItem to,int dest,string id,int quantity,int used)
    {
        // A creature gets one piece from each of its places, as its scripts count them.
        int limit=to==Handing ? 1 : Math.Max(1,ItemDatabase.Get(id)?.StackLimit??1), depth=Level(to);
        if(depth is <0 or >=10 || IsInner(to) || InOffer(to) && Sealed || LeavesOwner(to) && ItemDatabase.Get(id)?.IsNoDrop==true) return quantity;
        var held=to.Slots[dest];
        if(held!=null && held.Id!=id) return quantity;
        int add=Math.Min(quantity,limit-(held?.Count??0));
        if(add<=0) return quantity;
        if(held==null) to.Slots[dest]=Create(id,add,used);
        else held.Count+=add;
        return quantity-add;
    }

    /// <summary>Moves part of a stack into an empty slot, or onto a stack of the same item.</summary>
    internal bool Split(InventoryItem from,int index,InventoryItem to,int dest,int count)
    {
        if(from.Slots[index] is not {} stack || count<1 || count>=stack.Count || to.Slots[dest]==stack || Sealed && InOffer(from) || IsLocked(from,index) || IsLocked(to,dest)) return false;
        // Within one bag nothing has to fit anew.
        int moved=count-(from==to ? Put(to,dest,stack.Id,count,stack.Used) : StoreAt(to,dest,stack.Id,count,stack.Used));
        stack.Count-=moved;
        return moved>0;
    }

    internal bool Holds(InventoryItem container)=>Level(container)>=0;

    internal static IEnumerable<InventoryItem> Containers(InventoryItem parent,int depth)
    {
        yield return parent;
        if(depth>=9) yield break;
        foreach(var bag in parent.Slots)
            if(bag!=null && bag.Slots.Length>0)
                foreach(var nested in Containers(bag,depth+1)) yield return nested;
    }

    /// <summary>Removes one of these, wherever it is. False when there is none.</summary>
    internal bool Take(string id)=>Take(id,out _);
    /// <param name="used">The charges that it had spent.</param>
    internal bool Take(string id,out int used)
    {
        used=0;
        // A bag goes empty if there is one, so that nothing is lost with it.
        foreach(bool full in (ReadOnlySpan<bool>)[false,true])
            foreach(var bag in Hand==null ? Places : Places.Concat(Containers(Hand,0)))
                for(int i=0;i<bag.Slots.Length;i++)
                {
                    if(bag.Slots[i] is not {} stack || stack.Id!=id || IsLocked(bag,i) || stack.Contents().Any()!=full) continue;
                    used=stack.Used;
                    if(--stack.Count<=0) bag.Slots[i]=null;
                    if(full) foreach(var item in stack.Slots.OfType<InventoryItem>()) Receive(item);
                    return true;
                }
        if(Overflow.Remove(id)) return true;
        if(Worn?.Find(x=>x.Id==id) is not {} waiting) return false;
        used=waiting.Used;
        return Worn.Remove(waiting);
    }

    /// <summary>A new item, which waits for a free slot when there is none. False when it is a Lore item that the owner has.</summary>
    internal bool Grant(string id,int used=0)
    {
        if(Refuses(id)) return false;
        Keep(id,used);
        return true;
    }
    /// <summary>Gives back something that the owner had before.</summary>
    internal void Keep(string id,int used=0)=>Await(id,Store(id,1,used),used);
    internal void Recover()
    {
        GatherKeys();
        Overflow.RemoveAll(id=>Store(id)==0);
        Worn?.RemoveAll(x=>Store(x.Id,1,x.Used)==0);
        if(Worn?.Count==0) Worn=null;
    }

    private static int Height(InventoryItem item)=>1+item.Slots.OfType<InventoryItem>().Select(Height).DefaultIfEmpty().Max();
    private static int Depth(InventoryItem root,InventoryItem target)
    {
        if(root==target) return 0;
        foreach(var child in root.Slots.OfType<InventoryItem>())
            if(Depth(child,target) is int d && d>=0) return d+1;
        return -1;
    }

    internal bool Move(InventoryItem from,int index,InventoryItem to,int dest)
    {
        var a=from.Slots[index];
        var b=to.Slots[dest];
        if(a==null || a==b || a==to || a.Contents().Contains(to) ||
            b!=null && (b==from || b.Contents().Contains(from))) return false;
        if(Sealed && (InOffer(from) || InOffer(to)) || LeavesOwner(to) && IsBound(a) || b!=null && LeavesOwner(from) && IsBound(b)) return false;
        if(IsLocked(from,index) || IsLocked(to,dest)) return false;
        if(to==Handing && a.Count>1) return b==null && Split(from,index,to,dest,1);
        if(to==Handing && b?.Id==a.Id || from==Handing && b?.Count>1 && b.Id!=a.Id) return false;
        if(Level(from)<0 || Level(to)<0) return false;
        if(Level(to)+Height(a)>10 || b!=null && Level(from)+Height(b)>10) return false;
        if(from!=to && !Nests(to,a) || InOffer(to) && HoldsFilled(a) || InOffer(from) && HoldsFilled(b)) return false;
        if(b?.Id==a.Id && ItemDatabase.Get(a.Id) is {StackLimit:>1} def)
        {
            int add=Math.Min(a.Count,def.StackLimit-b.Count);
            b.Count+=add;
            if((a.Count-=add)==0) from.Slots[index]=null;
            return add>0;
        }
        if(from!=to && (!Takes(to,a.Id) || b!=null && (!Takes(from,b.Id) || !Nests(from,b)))) return false;
        (from.Slots[index],to.Slots[dest])=(b,a);
        return true;
    }
}
