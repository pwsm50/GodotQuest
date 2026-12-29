using System.Collections.Concurrent;
using System.Text.Json;
using CampCheck.Shared;
using Godot;

namespace CampCheck.UI;

/// <summary>How sure the match between something in this game and an EverQuest icon is.</summary>
internal enum IconMatch
{
    /// <summary>EverQuest has a spell or item with this name.</summary>
    Exact,
    /// <summary>EverQuest has it under a slightly different name.</summary>
    Renamed,
    /// <summary>EverQuest has nothing by this name, so it borrows the icon of the closest real one.</summary>
    Similar,
}

internal sealed record IconEntry(int Icon,IconMatch Match,string Eq);

/// <summary>
/// The original EverQuest icons, cut from the sheets that the converter copied out of the local install.
/// Icons.json holds only icon numbers. Without the local sheets every lookup is null and the drawn symbols stay.
/// </summary>
internal static class GameIcons
{
    private const int Side=108;
    private static string? _root;
    private static readonly ConcurrentDictionary<string,Image?> Sheets=new();
    private static readonly ConcurrentDictionary<string,string?> Kinds=new();
    private static readonly Lazy<Dictionary<string,Dictionary<string,IconEntry>>> Table=new(()=>{
        using var stream=typeof(GameIcons).Assembly.GetManifestResourceStream("Icons.json") ?? throw new InvalidOperationException("Icons.json is not embedded");
        var options=new JsonSerializerOptions{PropertyNameCaseInsensitive=true,Converters={new System.Text.Json.Serialization.JsonStringEnumConverter()}};
        return JsonSerializer.Deserialize<Dictionary<string,Dictionary<string,IconEntry>>>(stream,options)!;
    });

    internal static IReadOnlyDictionary<string,IconEntry> SpellTable=>Spells.Value;
    /// <summary>Icons.json first, then the number that EverQuest's own spell brings along.</summary>
    private static readonly Lazy<Dictionary<string,IconEntry>> Spells=new(()=>{
        var spells=new Dictionary<string,IconEntry>(Table.Value["spells"]);
        // One class's skill looks like the same skill of another.
        var skills=Game.Combat.AbilityDatabase.All.Where(a=>a.Kind==Game.Combat.AbilityKind.Ability).ToArray();
        foreach(var same in skills.GroupBy(a=>a.Name))
            if(same.Select(a=>spells.GetValueOrDefault(a.Id)).FirstOrDefault(e=>e!=null) is {} shared)
                foreach(var a in same) spells.TryAdd(a.Id,shared);
        foreach(var row in Game.Combat.AbilityDatabase.All)
            if(row.Spell is {} spell && Game.Combat.ClassSpells.Get(spell.Id) is {} own) spells.TryAdd(row.Id,new(own.Icon,IconMatch.Exact,row.Name));
        foreach(var a in Game.Characters.AlternateAbilities.All)
            foreach(int spell in a.Use?.Spells ?? [])
                if(Game.Characters.AlternateAbilities.IconOf(spell) is var icon and >0)
                {
                    string id=Game.Characters.AlternateAbilities.Prefix+a.Id;
                    spells.TryAdd(id,new(icon,IconMatch.Exact,a.Name));
                    spells.TryAdd($"{id}_{spell}",new(icon,IconMatch.Exact,a.Name));
                }
        return spells;
    });
    internal static IReadOnlyDictionary<string,IconEntry> ItemTable=>Items.Value;
    /// <summary>Icons.json first, then the number that a dropped item brings along.</summary>
    private static readonly Lazy<Dictionary<string,IconEntry>> Items=new(()=>{
        var items=new Dictionary<string,IconEntry>(Table.Value["items"]);
        foreach(var item in Game.Items.ItemDatabase.All)
            if(item.EqIcon>0) items.TryAdd(item.Id,new(item.EqIcon,IconMatch.Exact,item.Name));
        return items;
    });

    internal static string AssetsRoot=>_root??=EqAssetsIndex.ResolveAssetsRoot();
    internal static void UseAssets(string assetsRoot)
    {
        if(_root==assetsRoot) return;
        _root=assetsRoot;
        Sheets.Clear();
        Kinds.Clear();
        _more=null;
    }

    private static MoreIconSet? _more;
    /// <summary>The pictures beside the sheets and which cells of the sheets are worth showing. Empty when they were not extracted yet.</summary>
    internal static MoreIconSet More
    {
        get
        {
            if(_more!=null) return _more;
            try { _more=JsonSerializer.Deserialize<MoreIconSet>(File.ReadAllText(Path.Combine(MoreRoot,MoreIconSet.IndexFile))); }
            catch(Exception e) when(e is IOException or JsonException or UnauthorizedAccessException) { }
            return _more??=new();
        }
    }
    private static string MoreRoot=>Path.Combine(AssetsRoot,IconSheets.Folder,MoreIconSet.Folder);
    private static bool IsMore(string group)=>Array.IndexOf(MoreIconSet.Groups,group)>=0;

    internal const string DrawnKind="drawn/";
    /// <summary>
    /// What Folio.Icon needs for an icon that a player picked: "spells/12", "items/590", "creatures/emperor_crush", or
    /// "drawn/flame/2" with its color. Null when there is none, or when this computer doesn't have the picture.
    /// </summary>
    internal static (string Symbol,int Tone)? Picked(string? icon)
    {
        if(string.IsNullOrEmpty(icon)) return null;
        if(!icon.StartsWith(DrawnKind,StringComparison.Ordinal)) return Known(icon) is {} kind ? (kind,0) : null;
        var parts=icon.Split('/');
        return parts.Length==3 && Folio.Drawings.ContainsKey(parts[1]) && int.TryParse(parts[2],out int tone) && tone is >=0 and <Folio.Tones ? (parts[1],tone) : null;
    }

    /// <summary>Icons picked by hand in debug mode. They win over the table.</summary>
    internal static IconChoices Choices { get; private set; }=new(IconChoices.DefaultPath);
    /// <summary>Goes up when a pick changes what something looks like, so that open windows know to draw it again.</summary>
    internal static int Version { get; private set; }=1;
    internal static void Repaint()=>Version++;
    internal static void UseChoices(string path)
    {
        Choices=new IconChoices(path);
        Repaint();
    }

    /// <summary>A symbol name for Folio.Icon, or null when there is no EverQuest icon to show.</summary>
    internal static string? Spell(string abilityId)=>Find(IconSheets.Spells,SpellTable,Choices.Spells,abilityId);
    internal static string? Item(string itemId)=>Find(IconSheets.Items,ItemTable,Choices.Items,itemId);

    /// <summary>What EverQuest shows for a spell of its own number, for the spells of creatures and items that no class learns.</summary>
    private static readonly Lazy<Dictionary<int,int>> Numbers=new(()=>{
        using var stream=typeof(GameIcons).Assembly.GetManifestResourceStream("SpellIcons.json") ?? throw new InvalidOperationException("SpellIcons.json is not embedded");
        using var json=JsonDocument.Parse(stream);
        var icons=new Dictionary<int,int>();
        foreach(var row in json.RootElement.GetProperty("spells").EnumerateObject())
            foreach(var spell in row.Value.EnumerateArray()) icons[spell.GetInt32()]=int.Parse(row.Name);
        return icons;
    });
    /// <summary>The players' own spell of each EverQuest number, so that it looks the same whoever casts it.</summary>
    private static readonly Lazy<Dictionary<int,string>> Learned=new(()=>{
        var ids=new Dictionary<int,string>();
        foreach(var a in Game.Combat.AbilityDatabase.All)
            if(a.Spell is {} spell) ids.TryAdd(spell.Id,a.Id);
        return ids;
    });
    /// <summary>The skills behind effects that are not spells.</summary>
    private static readonly Dictionary<string,string> SkillEffects=new()
    {
        ["bash"]="warrior_bash",["mob:bash"]="warrior_bash",["pet:bash"]="warrior_bash",
        [Game.Combat.ClassSkills.DisarmEffect]="warrior_disarm",[Game.Combat.ClassSkills.SneakEffect]="rogue_sneak",[Game.Combat.ClassSkills.HideEffect]="rogue_hide",
    };
    private const int AfterResurrection=756;

    /// <summary>The icon of whatever put a lasting effect on somebody: a spell or skill of a player, creature, pet or item. Null when it has none.</summary>
    internal static string? Effect(string effectId)
    {
        if(Game.Combat.AbilityDatabase.ForEffect(effectId) is {} ability) return Spell(ability.Id);
        if(SkillEffects.TryGetValue(effectId,out var skill)) return Spell(skill);
        int number=effectId==Game.Combat.Experience.ExhaustionEffect ? AfterResurrection
            : effectId.StartsWith("mob:",StringComparison.Ordinal) && int.TryParse(effectId.AsSpan(4),out int own) ? own : 0;
        if(number==0) return null;
        if(Learned.Value.TryGetValue(number,out var same) && Spell(same) is {} known) return known;
        return Numbers.Value.TryGetValue(number,out int icon) ? Known($"{IconSheets.Spells.Name}/{icon}") : null;
    }

    private const string SlotKind="slots/";
    /// <summary>The ordinary item that stands for each empty equipment slot: the cloth set, plain jewelry and simple weapons.</summary>
    private static readonly Dictionary<string,int> SlotIcons=new()
    {
        ["Head"]=639,["Face"]=677,["Neck"]=500,["Ear"]=534,["Shoulders"]=665,["Back"]=656,["Chest"]=678,["Arms"]=670,["Wrist"]=638,
        ["Hands"]=517,["Finger"]=615,["Waist"]=572,["Legs"]=631,["Feet"]=666,["MainHand"]=590,["OffHand"]=758,["Range"]=597,["Ammo"]=598,
    };
    /// <summary>The grey picture of an empty equipment slot by its name without a number, or null without the extracted icons.</summary>
    internal static string? Slot(string name)=>SlotIcons.TryGetValue(name,out int icon) && Known($"{IconSheets.Items.Name}/{icon}")!=null ? SlotKind+icon : null;

    private static string? Find(IconSet set,IReadOnlyDictionary<string,IconEntry> table,IReadOnlyDictionary<string,IconChoice> choices,string id)
    {
        if(choices.TryGetValue(id,out var choice) && Known(choice.Icon) is {} chosen) return chosen;
        return table.TryGetValue(id,out var entry) ? Known($"{set.Name}/{entry.Icon}") : null;
    }

    private static string? Known(string kind)
    {
        if(Kinds.TryGetValue(kind,out var found)) return found;
        var parts=kind.Split('/');
        if(parts.Length==2 && IsMore(parts[0]))
            return Kinds[kind]=parts[1].Length>0 && parts[1].All(c=>char.IsAsciiLetterOrDigit(c) || c=='_') && File.Exists(Path.Combine(MoreRoot,parts[0],parts[1]+".png")) ? kind : null;
        var set=parts.Length==2 ? IconSheets.All.FirstOrDefault(s=>s.Name==parts[0]) : null;
        bool shown=set!=null && int.TryParse(parts[1],out int icon) && icon>=set.First && Sheet(set,set.Locate(icon).Sheet)!=null;
        return Kinds[kind]=shown ? kind : null;
    }

    /// <summary>A whole sheet for the icon picker, or null past the last one.</summary>
    internal static Image? Sheet(IconSet set,int number)
    {
        string file=set.FileName(number);
        if(Sheets.TryGetValue(file,out var sheet)) return sheet;
        return Sheets[file]=Load(Path.Combine(AssetsRoot,IconSheets.Folder,file));
    }

    /// <summary>How many sheets of a family were extracted.</summary>
    internal static int SheetCount(IconSet set)
    {
        int count=0;
        while(File.Exists(Path.Combine(AssetsRoot,IconSheets.Folder,set.FileName(count+1)))) count++;
        return count;
    }

    private static Image? Load(string path)
    {
        var image=File.Exists(path) ? Image.LoadFromFile(path) : null;
        return image==null || image.IsEmpty() ? null : image;
    }
    /// <summary>The same without keeping it, for looking through all of them. Any thread may call this.</summary>
    internal static Image? LoadSheet(IconSet set,int number)=>Load(Path.Combine(AssetsRoot,IconSheets.Folder,set.FileName(number)));
    internal static Image? LoadMore(string group,string name)=>Load(Path.Combine(MoreRoot,group,name+".png"));

    /// <summary>The bare icon at its original size.</summary>
    internal static Image Cut(string kind)
    {
        var parts=kind.Split('/');
        if(IsMore(parts[0])) return LoadMore(parts[0],parts[1]) ?? Image.CreateEmpty(8,8,false,Image.Format.Rgba8);
        var set=kind.StartsWith(SlotKind) ? IconSheets.Items : IconSheets.All.First(s=>s.Name==parts[0]);
        var (number,x,y)=set.Locate(int.Parse(parts[1]));
        return Sheet(set,number)!.GetRegion(new Rect2I(x,y,set.Cell,set.Cell));
    }

    /// <summary>A spell fills its rounded tile. An item is a cut-out and lies on a dark one.</summary>
    internal static Texture2D Texture(string kind)
    {
        bool empty=kind.StartsWith(SlotKind), item=empty || kind.StartsWith(IconSheets.Items.Name+"/") || kind.StartsWith("crests/") || kind.StartsWith("symbols/");
        var icon=Cut(kind);
        icon.Convert(Image.Format.Rgba8);
        if(empty) Grey(icon);
        int scale=Side*2, inset=item ? 14 : 0;
        // Bilinear keeps the drop from 40 pixels up soft. Sharper filters ring around the cut-outs.
        icon.Resize(scale-inset*2,scale-inset*2,Image.Interpolation.Bilinear);
        var tile=Shape($"""<rect x="1" y="1" width="106" height="106" rx="21" fill="{(empty ? "#1f252c" : "url(#back)")}"/>""");
        if(item) tile.BlendRect(icon,new Rect2I(0,0,icon.GetWidth(),icon.GetHeight()),new Vector2I(inset,inset));
        else if(IsMore(kind.Split('/')[0]))
        {
            // Its corners may be see-through, and the tile shows there.
            using var full=Image.CreateEmpty(scale,scale,false,Image.Format.Rgba8);
            full.Fill(new Color("0c0d13"));
            full.BlendRect(icon,new Rect2I(0,0,scale,scale),Vector2I.Zero);
            tile.BlitRectMask(full,tile,new Rect2I(0,0,scale,scale),Vector2I.Zero);
        }
        else tile.BlitRectMask(icon,tile,new Rect2I(0,0,scale,scale),Vector2I.Zero);
        var edge=Shape($"""<rect x="1.5" y="1.5" width="105" height="105" rx="20.5" fill="none" stroke="#{(empty ? "3a434d" : item ? "6d6047" : "3a2f1f")}" stroke-width="3"/>""");
        tile.BlendRect(edge,new Rect2I(0,0,scale,scale),Vector2I.Zero);
        // Slots show these at a third of the size and less.
        tile.GenerateMipmaps();
        return ImageTexture.CreateFromImage(tile);
    }

    /// <summary>The same muted greys from its darkest to its brightest part, so that a black cape shows as well as white gloves.</summary>
    private static void Grey(Image icon)
    {
        float low=1, high=0;
        void Each(Action<int,int,Color> todo)
        {
            for(int y=0;y<icon.GetHeight();y++)
                for(int x=0;x<icon.GetWidth();x++)
                    if(icon.GetPixel(x,y) is {A:>0} pixel) todo(x,y,pixel);
        }
        Each((_,_,p)=>{ if(p.A>.5f) (low,high)=(Math.Min(low,p.Luminance),Math.Max(high,p.Luminance)); });
        Each((x,y,p)=>{
            float light=.23f+.24f*Math.Clamp((p.Luminance-low)/Math.Max(.01f,high-low),0,1);
            icon.SetPixel(x,y,new Color(light*.98f,light,light*1.03f,p.A));
        });
    }

    private static Image Shape(string shape)
    {
        var image=CourtTheme.Drawing(Side,Side,
            """<radialGradient id="back" cx=".3" cy=".2" r="1"><stop stop-color="#3b3a44"/><stop offset="1" stop-color="#0c0d13"/></radialGradient>"""+shape);
        image.Convert(Image.Format.Rgba8);
        return image;
    }
}
