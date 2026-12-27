namespace CampCheck.Game.Items;

/// <summary>Finds items by name for debug mode. Names are prepared once, so a search stays quick with many thousands of items.</summary>
internal sealed class ItemSearch
{
    internal const int MaxCount=1000;
    /// <summary>Every item in the game.</summary>
    internal static ItemSearch Catalog=>All.Value;
    private static readonly Lazy<ItemSearch> All=new(()=>new(ItemDatabase.All));

    /// <param name="Label">The name, followed by the id for the second and later items of the same name.</param>
    internal sealed record Entry(ItemDef Item,string Label,string Key);
    private readonly Entry[] _entries;
    private readonly Dictionary<string,Entry> _exact=new();
    internal int Count=>_entries.Length;

    internal ItemSearch(IEnumerable<ItemDef> items)
    {
        var names=new HashSet<string>();
        _entries=items.Select(item=>{
            string label=names.Add(Fold(item.Name)) ? item.Name : $"{item.Name} [{item.Id}]";
            return new Entry(item,label,Fold(label));
        }).OrderBy(e=>e.Label,StringComparer.OrdinalIgnoreCase).ToArray();
        foreach(var entry in _entries) _exact.TryAdd(entry.Key,entry);
        foreach(var entry in _entries) _exact.TryAdd(Fold(entry.Item.Id),entry);
    }

    /// <summary>Case, apostrophes and extra spaces do not matter.</summary>
    private static string Fold(string text)=>string.Join(' ',text.Replace("'","").Replace("`","").ToLowerInvariant()
        .Split(' ',StringSplitOptions.RemoveEmptyEntries));

    /// <summary>The item with exactly this name, label or id.</summary>
    internal Entry? Named(string text)=>_exact.GetValueOrDefault(Fold(text));

    /// <summary>Best matches first: the exact name, then names that start with the text, words that do, and names that contain all of its words.</summary>
    internal List<Entry> Find(string text,int most,out int total)
    {
        string key=Fold(text);
        var words=key.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        var ranks=new List<Entry>[4];
        for(int i=0;i<ranks.Length;i++) ranks[i]=[];
        foreach(var entry in _entries)
        {
            if(!Array.TrueForAll(words,w=>entry.Key.Contains(w,StringComparison.Ordinal))) continue;
            int rank=entry.Key==key ? 0 : entry.Key.StartsWith(key,StringComparison.Ordinal) ? 1 : entry.Key.Contains(" "+key,StringComparison.Ordinal) ? 2 : 3;
            ranks[rank].Add(entry);
        }
        total=ranks.Sum(r=>r.Count);
        return ranks.SelectMany(r=>r).Take(most).ToList();
    }

    /// <summary>Reads "name" or "name count". Some names end in a number, so the whole text is tried as a name first.</summary>
    internal (Entry Entry,int Count)? Exact(string text)
    {
        if(Named(text) is {} whole) return (whole,1);
        return SplitCount(text) is var (name,count) && Named(name) is {} entry ? (entry,count) : null;
    }

    /// <summary>Like Exact, but part of a name will do when only one item fits.</summary>
    internal (Entry Entry,int Count)? Resolve(string text)
    {
        if(string.IsNullOrWhiteSpace(text)) return null;
        if(Exact(text) is {} exact) return exact;
        if(Find(text,1,out int total) is [var only] && total==1) return (only,1);
        return SplitCount(text) is var (name,count) && Find(name,1,out total) is [var part] && total==1 ? (part,count) : null;
    }

    private static (string Name,int Count)? SplitCount(string text)
    {
        text=text.Trim();
        int gap=text.LastIndexOf(' ');
        return gap>0 && int.TryParse(text.AsSpan(gap+1),out int count) && count is >=1 and <=MaxCount ? (text[..gap],count) : null;
    }
}
