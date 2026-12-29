namespace CampCheck.Game;

/// <summary>What the chat needs from a list of names to complete a command.</summary>
internal interface INameSearch
{
    /// <summary>Labels that fit the text, best first. Empty once a full name is followed by a space or a count.</summary>
    IEnumerable<string> Suggest(string text,int most);
    bool CanResolve(string text);
    string HintFor(string label);
}

/// <summary>Finds things by name for debug mode. Names are prepared once, so a search stays quick with many thousands of them.</summary>
internal class NameSearch<T> : INameSearch where T : class
{
    /// <param name="Label">A text that belongs to this entry alone.</param>
    /// <param name="Text">Everything a search looks through.</param>
    internal sealed record Entry(T Item,string Label,string Key,string Name,string Text);
    /// <param name="Name">What the thing is called, which others may share.</param>
    /// <param name="Extra">More words that find it, such as where it lives.</param>
    protected readonly record struct Source(T Item,string Id,string Name,string Label,string Extra="");

    private readonly int _maxCount;
    private readonly Func<T,string> _hint;
    private readonly Entry[] _entries;
    private readonly Dictionary<string,Entry> _exact=new();
    private readonly ILookup<string,Entry> _names;
    internal int Count=>_entries.Length;
    /// <summary>These come first among equals, and decide which one a shared name means.</summary>
    internal Func<T,bool>? Prefer { get; set; }

    protected NameSearch(IEnumerable<Source> sources,int maxCount,Func<T,string> hint)
    {
        (_maxCount,_hint)=(maxCount,hint);
        var rows=sources.Select(s=>{
            string key=Fold(s.Label);
            return (s.Id,Entry:new Entry(s.Item,s.Label,key,Fold(s.Name),s.Extra.Length==0 ? key : key+" "+Fold(s.Extra)));
        }).OrderBy(r=>r.Entry.Label,StringComparer.OrdinalIgnoreCase).ToArray();
        _entries=rows.Select(r=>r.Entry).ToArray();
        foreach(var entry in _entries) _exact.TryAdd(entry.Key,entry);
        foreach(var (id,entry) in rows) _exact.TryAdd(Fold(id),entry);
        _names=_entries.ToLookup(e=>e.Name);
    }

    /// <summary>Case, apostrophes and extra spaces do not matter.</summary>
    protected static string Fold(string text)=>string.Join(' ',text.Replace("'","").Replace("`","").ToLowerInvariant()
        .Split(' ',StringSplitOptions.RemoveEmptyEntries));

    /// <summary>The entry with exactly this label, id or name. A name that several share needs a preferred one.</summary>
    internal Entry? Named(string text)
    {
        string key=Fold(text);
        if(_exact.TryGetValue(key,out var exact)) return exact;
        var same=_names[key];
        return Prefer==null ? null : same.FirstOrDefault(e=>Prefer(e.Item));
    }

    /// <summary>Best matches first: the exact name, then names that start with the text, words that do, and names that contain all of its words.</summary>
    /// <param name="only">Leaves out everything else.</param>
    internal List<Entry> Find(string text,int most,out int total,Func<T,bool>? only=null)
    {
        string key=Fold(text);
        var words=key.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        var ranks=new List<Entry>[8];
        for(int i=0;i<ranks.Length;i++) ranks[i]=[];
        foreach(var entry in _entries)
        {
            if(!Array.TrueForAll(words,w=>entry.Text.Contains(w,StringComparison.Ordinal))) continue;
            if(only?.Invoke(entry.Item)==false) continue;
            int rank=entry.Name==key || entry.Key==key ? 0 : entry.Key.StartsWith(key,StringComparison.Ordinal) ? 1 : entry.Key.Contains(" "+key,StringComparison.Ordinal) ? 2 : 3;
            ranks[rank*2+(Prefer?.Invoke(entry.Item)==false ? 1 : 0)].Add(entry);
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

    /// <summary>Like Exact, but part of a name will do when only one entry fits.</summary>
    internal (Entry Entry,int Count)? Resolve(string text)
    {
        if(string.IsNullOrWhiteSpace(text)) return null;
        if(Exact(text) is {} exact) return exact;
        if(Find(text,1,out int total) is [var only] && total==1) return (only,1);
        return SplitCount(text) is var (name,count) && Find(name,1,out total) is [var part] && total==1 ? (part,count) : null;
    }

    private (string Name,int Count)? SplitCount(string text)
    {
        text=text.Trim();
        int gap=text.LastIndexOf(' ');
        return gap>0 && int.TryParse(text.AsSpan(gap+1),out int count) && count>=1 && count<=_maxCount ? (text[..gap],count) : null;
    }

    public IEnumerable<string> Suggest(string text,int most)
    {
        bool complete=text.EndsWith(' ') ? Named(text)!=null : Named(text)==null && Exact(text)!=null;
        return complete ? [] : Find(text,most,out _).Select(e=>e.Label);
    }

    public bool CanResolve(string text)=>Resolve(text)!=null;
    public string HintFor(string label)=>Named(label) is {} entry ? _hint(entry.Item) : "";
}
