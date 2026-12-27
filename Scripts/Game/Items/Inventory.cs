namespace CampCheck.Game.Items;

public static class Currency
{
    public static string Format(int copper, bool wallet=false)
    {
        int n=Math.Max(0,copper);
        string[] units=["c","s","g","p"];
        int[] values=[n%10,n/10%10,n/100%10,n/1000];
        return string.Join("  ",values.Select((v,i)=>wallet || v>0 || (n==0 && i==0) ? $"{v:N0}{units[i]}" : "").Where(s=>s.Length>0));
    }
}

public sealed class InventoryItem
{
    public string Id {get;set;}="";
    public int Count {get;set;}=1;
    public InventoryItem?[] Slots {get;set;}=[];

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

public sealed class Inventory
{
    public InventoryItem Root {get;set;}=new(){Slots=new InventoryItem?[12]};
    // Legacy saves and guaranteed quest rewards may exceed the available space.
    public List<string> Overflow {get;set;}=[];
    internal IEnumerable<string> AllIds()=>Root.Contents().SelectMany(x=>Enumerable.Repeat(x.Id,x.Count)).Concat(Overflow);

    internal int Store(string id,int quantity=1)
    {
        var def=ItemDatabase.Get(id);
        int limit=Math.Max(1,def?.StackLimit??1);
        if(limit>1)
            foreach(var stack in Root.Contents().Where(x=>x.Id==id && x.Count<limit))
            {
                int add=Math.Min(quantity,limit-stack.Count);
                stack.Count+=add;
                if((quantity-=add)==0) return 0;
            }
        foreach(var bag in Containers(Root,0))
            for(int i=0;i<bag.Slots.Length;i++)
            {
                if(bag.Slots[i]!=null) continue;
                int add=Math.Min(quantity,limit);
                bag.Slots[i]=new(){Id=id,Count=add,Slots=new InventoryItem?[def?.BagSlots??0]};
                if((quantity-=add)==0) return 0;
            }
        return quantity;
    }

    private static IEnumerable<InventoryItem> Containers(InventoryItem parent,int depth)
    {
        yield return parent;
        if(depth>=9) yield break;
        foreach(var bag in parent.Slots)
            if(bag!=null && bag.Slots.Length>0)
                foreach(var nested in Containers(bag,depth+1)) yield return nested;
    }

    internal void Grant(string id) { if(Store(id)>0) Overflow.Add(id); }
    internal void Recover() => Overflow.RemoveAll(id=>Store(id)==0);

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
        if(Depth(Root,to)+Height(a)>10 || b!=null && Depth(Root,from)+Height(b)>10) return false;
        if(b?.Id==a.Id && ItemDatabase.Get(a.Id) is {StackLimit:>1} def)
        {
            int add=Math.Min(a.Count,def.StackLimit-b.Count);
            b.Count+=add;
            if((a.Count-=add)==0) from.Slots[index]=null;
            return add>0;
        }
        (from.Slots[index],to.Slots[dest])=(b,a);
        return true;
    }
}
