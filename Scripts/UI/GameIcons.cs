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
        var set=parts.Length==2 ? IconSheets.All.FirstOrDefault(s=>s.Name==parts[0]) : null;
        bool shown=set!=null && int.TryParse(parts[1],out int icon) && icon>=set.First && Sheet(set,set.Locate(icon).Sheet)!=null;
        return Kinds[kind]=shown ? kind : null;
    }

    /// <summary>A whole sheet for the icon picker, or null past the last one.</summary>
    internal static Image? Sheet(IconSet set,int number)
    {
        string file=set.FileName(number);
        if(Sheets.TryGetValue(file,out var sheet)) return sheet;
        string path=Path.Combine(AssetsRoot,IconSheets.Folder,file);
        sheet=File.Exists(path) ? Image.LoadFromFile(path) : null;
        return Sheets[file]=sheet==null || sheet.IsEmpty() ? null : sheet;
    }

    /// <summary>The bare icon at its original size.</summary>
    internal static Image Cut(string kind)
    {
        var parts=kind.Split('/');
        var set=kind.StartsWith(SlotKind) ? IconSheets.Items : IconSheets.All.First(s=>s.Name==parts[0]);
        var (number,x,y)=set.Locate(int.Parse(parts[1]));
        return Sheet(set,number)!.GetRegion(new Rect2I(x,y,set.Cell,set.Cell));
    }

    /// <summary>A spell fills its rounded tile. An item is a cut-out and lies on a dark one.</summary>
    internal static Texture2D Texture(string kind)
    {
        bool empty=kind.StartsWith(SlotKind), item=empty || kind.StartsWith(IconSheets.Items.Name+"/");
        var icon=Cut(kind);
        icon.Convert(Image.Format.Rgba8);
        if(empty) Grey(icon);
        int scale=Side*2, inset=item ? 14 : 0;
        // Bilinear keeps the drop from 40 pixels up soft. Sharper filters ring around the cut-outs.
        icon.Resize(scale-inset*2,scale-inset*2,Image.Interpolation.Bilinear);
        var tile=Shape($"""<rect x="1" y="1" width="106" height="106" rx="21" fill="{(empty ? "#1f252c" : "url(#back)")}"/>""");
        if(item) tile.BlendRect(icon,new Rect2I(0,0,icon.GetWidth(),icon.GetHeight()),new Vector2I(inset,inset));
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
