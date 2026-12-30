using CampCheck.Shared;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using System.Text.Json;

namespace CampCheck.Game.Tradeskills;

internal sealed record Bench(string Key, string Name, int Type, int BagId = 0);
internal sealed record CraftReport(bool Rolled, string Message);

// Shared reference data only. Each request receives its actor and the authoritative nearby stations.
internal sealed class Workshop
{
    private sealed record Data(Recipe[] Recipes, Station[] Objects, Dictionary<int,int> Bags);
    /// <summary>A table built into the game. The game that players install has no project folder to read it from.</summary>
    internal static string Table(string name)
    {
        using var stream = typeof(Workshop).Assembly.GetManifestResourceStream(name) ?? throw new FileNotFoundException(name);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    internal static readonly Lazy<Workshop> Shared = new(() => new Workshop());
    internal readonly RecipeBook Book;
    private readonly Dictionary<int,int> _bags;
    private Dictionary<int,Recipe[]> _known = [];
    private int _era = -1;
    private static int Era => Content.Expansions.Open;

    private Workshop()
    {
        var data = JsonSerializer.Deserialize<Data>(Table("Recipes.json"))!;
        Book = new(data.Recipes,data.Objects);
        _bags = data.Bags;
    }

    /// <summary>The recipes of the open expansions, by the tool that they are made in.</summary>
    private Dictionary<int,Recipe[]> ByTool
    {
        get
        {
            int era = Era;
            if (_era == era) return _known;
            _known = Book.Recipes.Where(r=>r.Enabled && r.From<=era && (r.To<0 || era<=r.To)
                    && r.Required=="" && r.Inputs.Count>0)
                .SelectMany(r=>r.Containers.Select(id=>(id,r))).GroupBy(x=>x.id)
                .ToDictionary(g=>g.Key,g=>g.Select(x=>x.r).OrderBy(r=>r.Name).ToArray());
            _era = era;
            return _known;
        }
    }

    /// <summary>The different recipes that the open expansions allow.</summary>
    internal IEnumerable<Recipe> Open => ByTool.Values.SelectMany(r=>r).Distinct();
    internal int Count => Open.Count();
    /// <summary>The kind of tool each container is, by item number.</summary>
    internal IReadOnlyDictionary<int,int> BagTypes => _bags;

    internal IEnumerable<Station> Stations(string zone) => JoinedZones.Find(zone) is { } joined
        ? joined.Parts.SelectMany(p => Stations(p.Code).Select(s=>s with { Zone=zone, X=s.X+p.ShiftX, Y=s.Y+p.ShiftY, Z=s.Z+p.ShiftZ }).Where(s=>joined.At(s.X,s.Y)==p)) : Book.Objects.Where(s=>s.Zone==zone &&
        ByTool.ContainsKey(s.Type) && s.From<=Era && (s.To<0 || s.To>=Era) && s.Required=="");

    internal static string StationName(int type) => type switch
    {
        15=>"Oven",16=>"Loom",17=>"Forge",19=>"Brew barrel",21=>"Pottery wheel",22=>"Kiln",
        30=>"Mixing station",_=>"Cultural forge"
    };

    internal static string Trade(int trade) => trade switch
    {
        55=>"Fishing",56=>"Make Poison",57=>"Tinkering",58=>"Research",59=>"Alchemy",
        60=>"Baking",61=>"Tailoring",63=>"Blacksmithing",64=>"Fletching",65=>"Brewing",
        68=>"Jewelcraft",69=>"Pottery",_=>"Assembly"
    };

    internal static int Cap(CharacterState actor,string skill) => SkillDatabase.GetCap(actor,skill);

    internal static string Name(int number) => ItemDatabase.Get(DroppedItems.FindId(number) ?? "")?.Name ?? "Unavailable item";
    internal IEnumerable<Bench> Tools(CharacterState actor,IEnumerable<Station> nearby)
    {
        foreach(var s in nearby) yield return new($"station/{s.Zone}/{s.Id}",StationName(s.Type),s.Type);
        foreach(var id in actor.Inventory.Root.Contents().Select(i=>i.Id).Distinct())
        {
            if(DroppedItems.NumberOf(id) is not int eq) continue;
            int type=_bags.GetValueOrDefault(eq);
            if(ByTool.ContainsKey(eq) || ByTool.ContainsKey(type))
                yield return new($"kit/{eq}",Name(eq),type,eq);
        }
    }

    internal IEnumerable<Recipe> Choices(Bench bench) =>
        ByTool.GetValueOrDefault(bench.Type,[]).Concat(ByTool.GetValueOrDefault(bench.BagId,[]))
            .DistinctBy(r=>r.Id);

    internal static Dictionary<string,int> Counts(CharacterState actor) =>
        actor.Inventory.Stock.Where(i=>!i.Contents().Any()).GroupBy(i=>i.Id)
            .ToDictionary(g=>g.Key,g=>g.Sum(i=>i.Count));

    internal static bool Ready(Recipe r,Dictionary<string,int> have) =>
        r.Inputs.All(p=>DroppedItems.FindId(p.Key) is {} id && have.GetValueOrDefault(id)>=p.Value);

    private static int Charges(int number) => ItemDatabase.Get(DroppedItems.FindId(number)??"") is {StackLimit:<=1,Click.Charges:>1 and var charges} ? charges : 0;

    /// <summary>
    /// How many things a combine makes. For something with charges the source gives those as the number: a "10 Dose" potion is one
    /// bottle with ten doses, not ten bottles.
    /// </summary>
    internal static int Pieces(int number,int count) => count>1 && Charges(number)>0 ? 1 : count;

    internal CraftReport Attempt(CharacterState actor,IEnumerable<Station> nearby,string tool,int recipe,Random rng)
    {
        if(!actor.IsAlive) return new(false,"You must be alive to combine items.");
        var bench=Tools(actor,nearby).FirstOrDefault(b=>b.Key==tool);
        if(bench==null) return new(false,"Move closer to the station or retrieve your kit.");
        var r=Choices(bench).FirstOrDefault(r=>r.Id==recipe);
        if(r==null) return new(false,"This recipe cannot be made here.");
        if(r.Success.Keys.Concat(r.Failure.Keys).Any(i=>DroppedItems.FindId(i)==null))
            return new(false,"A result is unavailable. Your materials are safe.");

        // What the recipe takes and gives back may be the character's own.
        if(r.Success.Keys.FirstOrDefault(i=>!r.Inputs.ContainsKey(i) && actor.Inventory.Refuses(DroppedItems.IdOf(i))) is >0 and var twin)
            return new(false,ItemDatabase.Get(DroppedItems.IdOf(twin))!.AlreadyOwned);

        // Reserve actual slots without mutating them. Never consume a bag containing other items.
        var pack=actor.Inventory;
        var needs=new Dictionary<string,int>();
        foreach(var (number,count) in r.Inputs)
        {
            if(DroppedItems.FindId(number) is not {} id) return new(false,"Ingredient unavailable.");
            needs[id]=needs.GetValueOrDefault(id)+count;
        }
        var picks=new List<(InventoryItem Bag,int Slot,int Count)>();
        var bags=pack.Root.Contents().Where(i=>i.Slots.Length>0).Prepend(pack.Root).Append(pack.KeyRing).ToArray();
        string? kit=bench.BagId>0 ? DroppedItems.FindId(bench.BagId) : null;
        var holder=bags.FirstOrDefault(i=>i.Id==kit && (!r.Replace || !i.Contents().Any()));
        if(kit!=null && holder==null) return new(false,"Empty the consumed kit first.");
        foreach(var bag in bags)
        for(int i=0;i<bag.Slots.Length;i++)
        {
            if(bag.Slots[i] is not {} stack || stack==holder || stack.Contents().Any() || pack.IsLocked(bag,i)) continue;
            int n=Math.Min(stack.Count,needs.GetValueOrDefault(stack.Id));
            if(n<=0) continue;
            picks.Add((bag,i,n));
            needs[stack.Id]-=n;
        }
        if(needs.Values.Any(n=>n>0)) return new(false,"Missing ingredients. Check quantities and empty any required bags.");
        string skill=Trade(r.Trade);
        if(Training.Untaught(actor,skill) is {} untaught && Cap(actor,skill)>0) return new(false,untaught);
        int value=actor.GetSkill(skill);
        var artisan=new Artisan((int)actor.Class+1,(int)actor.Race+1,actor.Level,value,Cap(actor,skill),
            actor.GetStat(StatId.Strength),actor.GetStat(StatId.Dexterity),actor.GetStat(StatId.Wisdom),actor.GetStat(StatId.Intelligence));
        var result=Book.Combine(recipe,r.Containers.Contains(bench.BagId)?bench.BagId:bench.Type,
            r.Inputs.SelectMany(p=>Enumerable.Repeat(p.Key,p.Value)),artisan,rng,Era);
        if(result==null) return new(false,"Your skill, class, race or level does not meet this recipe’s requirements.");
        // What came in with spent charges and comes back untouched stays spent.
        var spent=picks.Where(p=>p.Bag.Slots[p.Slot]!.Used>0).Select(p=>(p.Bag.Slots[p.Slot]!.Id,p.Bag.Slots[p.Slot]!.Used)).ToList();
        foreach(var (bag,i,n) in picks)
            if((bag.Slots[i]!.Count-=n)==0) bag.Slots[i]=null;
        if(result.ConsumeContainer && holder!=null)
            foreach(var bag in bags)
                if(Array.IndexOf(bag.Slots,holder) is >=0 and var index) bag.Slots[index]=null;
        foreach(var (number,count) in result.Returns)
        {
            string id=DroppedItems.IdOf(number);
            int pieces=Pieces(number,count);
            int at=pieces==count && !r.Name.Contains("recharge",StringComparison.OrdinalIgnoreCase) ? spent.FindIndex(s=>s.Id==id) : -1;
            int used=pieces<count ? Math.Max(0,Charges(number)-count) : at>=0 ? spent[at].Used : 0;
            for(int n=0;n<pieces;n++) pack.Grant(id,used);
        }
        if(result.SkillUp) actor.SetSkill(skill,value+1);
        string products=string.Join(", ",result.Returns.Select(p=>$"{Name(p.Key)} ×{Pieces(p.Key,p.Value)}"));
        return new(true,(result.Success?"Success":"Failed")+(products==""?"":" · "+products)
            +(result.SkillUp?$" · {skill} increased to {value+1}":""));
    }
}
