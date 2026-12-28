using System.Collections.Concurrent;
using CampCheck.Shared;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// Every icon that this computer has, to pick one for a macro: EverQuest's sheets, the other pictures of its windows and the
/// game's own symbols. There are many thousands, so only the rows in view have pictures, and those are read on another thread.
/// </summary>
internal partial class MacroIconPicker : CanvasLayer
{
    internal const int WindowLayer=24;
    private const int Columns=13,Rows=10,Cells=Columns*Rows,Pitch=86,Side=80,Left=372,Top=194,KeptPictures=3000;

    /// <param name="Source">The file that holds the picture. Icons of one sheet share it.</param>
    private sealed record Entry(string Kind,string Label,string Source);
    private static readonly (string Id,string Title)[] Sorts=[("","Everything"),("spells","Spells"),("items","Items"),("creatures","Creatures"),
        ("people","Races and classes"),("places","Places"),("crests","Guild crests"),("symbols","Signs"),("drawn","Drawn symbols"),("gems","Small spell icons")];

    private readonly List<Entry> _all=[];
    private List<Entry> _shown=[];
    private readonly Button[] _sorts=new Button[Sorts.Length],_cells=new Button[Cells];
    private readonly TextureRect[] _images=new TextureRect[Cells];
    private readonly LineEdit _search;
    private readonly VScrollBar _bar;
    private readonly Label _badge,_none;
    private readonly Dictionary<string,Texture2D?> _pictures=new();
    private readonly ConcurrentQueue<List<(string Kind,Image? Image,Texture2D? Texture)>> _ready=new();
    private CancellationTokenSource _reading=new();
    private string _sort="",_root="";
    private string? _current;
    /// <summary>The player picked an icon, or null for the ordinary book.</summary>
    internal event Action<string?>? Picked;

    internal LineEdit SearchForTest=>_search;
    internal VScrollBar BarForTest=>_bar;
    internal Button CellForTest(int i)=>_cells[i];
    internal IReadOnlyList<string> KindsForTest=>_shown.Select(e=>e.Kind).ToList();
    internal bool ReadyForTest=>VisibleEntries().All(e=>_pictures.ContainsKey(e.Kind));
    internal int BlankForTest=>VisibleEntries().Count(e=>_pictures.GetValueOrDefault(e.Kind)==null);
    internal int KeptForTest=>_pictures.Count;
    internal void SortForTest(string id)=>SetSort(id);

    internal MacroIconPicker()
    {
        Name="MacroIconPicker";
        Layer=WindowLayer;
        var root=Root(this,"MacroIconsRoot");
        var p=Window(root,1560,1100,"MACRO ICON","","star",Close,out _badge,out _);
        _search=At(p,new LineEdit {ClearButtonEnabled=true,PlaceholderText="Search"},38,Top,310,72);
        Field(_search,24);
        _search.TextChanged+=_=>Filter();
        for(int i=0;i<Sorts.Length;i++)
        {
            string id=Sorts[i].Id;
            _sorts[i]=Btn(p,Sorts[i].Title,38,286+i*66,310,58,()=>SetSort(id),size:22);
        }
        Btn(p,"No icon",38,988,310,60,()=>Pick(null),size:22);
        // The wheel works over the icons and between them.
        var grid=At(p,new Control {MouseFilter=Control.MouseFilterEnum.Stop},Left,Top,Columns*Pitch,Rows*Pitch);
        grid.GuiInput+=Wheel;
        for(int i=0;i<Cells;i++)
        {
            int cell=i;
            var button=_cells[i]=Btn(grid,"",i%Columns*Pitch,i/Columns*Pitch,Side,Side,()=>{ if(EntryAt(cell) is {} e) Pick(e.Kind); });
            button.MouseFilter=Control.MouseFilterEnum.Pass;
            _images[i]=At(button,new TextureRect {ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=Control.MouseFilterEnum.Ignore,
                StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps},6,6,Side-12,Side-12);
        }
        _bar=At(p,new VScrollBar {Step=1,Page=Rows},Left+Columns*Pitch+8,Top,22,Rows*Pitch-6);
        _bar.AddThemeStyleboxOverride("grabber",Style("6a5a3c","6a5a3c",8));
        _bar.AddThemeStyleboxOverride("grabber_highlight",Style("977a43","977a43",8));
        _bar.AddThemeStyleboxOverride("grabber_pressed",Style("977a43","977a43",8));
        _bar.AddThemeStyleboxOverride("scroll",Style("0b0c11","26221c",8));
        _bar.ValueChanged+=_=>Paint();
        _none=Txt(p,"No icon has that name.",Left,Top+300,Columns*Pitch,60,26,Muted,align:Center);
        Hide();
    }

    /// <summary>Shows all icons with the current one marked and in view.</summary>
    internal void Open(string? current)
    {
        if(_root!=GameIcons.AssetsRoot || _all.Count==0) Collect();
        _current=current;
        Show();
        SetSort(_sort);
    }

    internal void Close()
    {
        _search.ReleaseFocus();
        _reading.Cancel();
        Hide();
    }

    public override void _ExitTree()=>_reading.Cancel();

    /// <summary>Another icon became the current one.</summary>
    internal void Mark(string? current)
    {
        _current=current;
        if(Visible) Paint();
    }

    // ------------------------------------------------------------------------------------------------ list

    private void Collect()
    {
        _root=GameIcons.AssetsRoot;
        _all.Clear();
        _pictures.Clear();
        var more=GameIcons.More;
        // What uses an icon is the only name that EverQuest's numbered icons have.
        void Sheets(IconSet set,IReadOnlyDictionary<string,IconEntry> table,Func<string,string?> name)
        {
            var same=more.Same.GetValueOrDefault(set.Name);
            var names=table.GroupBy(e=>same!=null && same.TryGetValue(e.Value.Icon,out int first) ? first : e.Value.Icon)
                .ToDictionary(g=>g.Key,g=>string.Join(", ",g.SelectMany(e=>new[]{name(e.Key),e.Value.Eq}).OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase)));
            IEnumerable<int> numbers=more.Cells.TryGetValue(set.Name,out var cells) ? cells : Enumerable.Range(set.First,GameIcons.SheetCount(set)*set.PerSheet);
            foreach(int icon in numbers) _all.Add(new($"{set.Name}/{icon}",names.GetValueOrDefault(icon,""),set.FileName(set.Locate(icon).Sheet)));
        }
        void Pictures(string group)
        {
            foreach(string name in more.Pictures.GetValueOrDefault(group,[])) _all.Add(new($"{group}/{name}",name.Replace('_',' ').Trim().Capitalize(),$"{group}/{name}"));
        }
        Sheets(IconSheets.Spells,GameIcons.SpellTable,id=>Game.Combat.AbilityDatabase.Get(id)?.Name);
        Sheets(IconSheets.Items,GameIcons.ItemTable,id=>Game.Items.ItemDatabase.Get(id)?.Name);
        foreach(string group in MoreIconSet.Groups) Pictures(group);
        foreach(string name in Drawings.Keys)
            for(int tone=0;tone<Tones;tone++) _all.Add(new($"{GameIcons.DrawnKind}{name}/{tone}",name.Replace('_',' ').Capitalize(),GameIcons.DrawnKind+name));
        Sheets(IconSheets.Gems,GameIcons.SpellTable,id=>Game.Combat.AbilityDatabase.Get(id)?.Name);
        for(int i=0;i<Sorts.Length;i++) _sorts[i].Disabled=i>0 && !_all.Any(e=>e.Kind.StartsWith(Sorts[i].Id+"/",StringComparison.Ordinal));
    }

    private void SetSort(string id)
    {
        _sort=id;
        for(int i=0;i<Sorts.Length;i++) Folio.Mark(_sorts[i],Sorts[i].Id==id);
        Filter();
        int at=_current==null ? -1 : _shown.FindIndex(e=>e.Kind==_current);
        if(at>=0) _bar.Value=Math.Max(0,at/Columns-Rows/2);
    }

    private void Filter()
    {
        var words=_search.Text.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        _shown=_all.Where(e=>(_sort=="" || e.Kind.StartsWith(_sort+"/",StringComparison.Ordinal)) && words.All(w=>e.Label.Contains(w,StringComparison.OrdinalIgnoreCase))).ToList();
        _badge.Text=_shown.Count==1 ? "1 icon" : $"{_shown.Count:N0} icons";
        _none.Visible=_shown.Count==0;
        int rows=(_shown.Count+Columns-1)/Columns;
        _bar.MaxValue=Math.Max(Rows,rows);
        _bar.Visible=rows>Rows;
        _bar.SetValueNoSignal(0);
        Paint();
    }

    private void Wheel(InputEvent e)
    {
        if(e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.WheelUp or MouseButton.WheelDown} wheel) return;
        _bar.Value+=wheel.ButtonIndex==MouseButton.WheelUp ? -2 : 2;
        GetViewport().SetInputAsHandled();
    }

    // ------------------------------------------------------------------------------------------------ pictures

    private Entry? EntryAt(int cell)=>(int)_bar.Value*Columns+cell is var i && i<_shown.Count ? _shown[i] : null;
    private IEnumerable<Entry> VisibleEntries()=>Enumerable.Range(0,Cells).Select(EntryAt).OfType<Entry>();

    private void Paint()
    {
        for(int i=0;i<Cells;i++)
        {
            var e=EntryAt(i);
            _cells[i].Visible=e!=null;
            if(e==null) continue;
            _images[i].Texture=_pictures.GetValueOrDefault(e.Kind);
            _cells[i].TooltipText=e.Label.Length>160 ? e.Label[..e.Label.LastIndexOf(',',160)]+" ..." : e.Label;
            _cells[i].AddThemeStyleboxOverride("normal",e.Kind==_current ? Chosen : Plain);
        }
        Read();
    }
    private static readonly StyleBoxFlat Chosen=Style("5a4318",Gold,13,5),Plain=Style("14151b","302b25",13);

    /// <summary>Asks for the pictures in view that are missing. What was asked for before and has scrolled away is dropped.</summary>
    private void Read()
    {
        _reading.Cancel();
        var missing=VisibleEntries().Where(e=>!_pictures.ContainsKey(e.Kind)).GroupBy(e=>e.Source).Select(g=>g.ToArray()).ToArray();
        if(missing.Length==0) return;
        var stop=(_reading=CancellationTokenSource.CreateLinkedTokenSource(EngineWork.Closing)).Token;
        _=EngineWork.Run(()=>{
            foreach(var entries in missing)
            {
                if(stop.IsCancellationRequested) return;
                _ready.Enqueue(Cut(entries));
            }
        });
    }

    private static List<(string,Image?,Texture2D?)> Cut(Entry[] entries)
    {
        var result=new List<(string,Image?,Texture2D?)>();
        Image? sheet=null;
        foreach(var e in entries)
        {
            var parts=e.Kind.Split('/');
            if(parts[0]=="drawn") { result.Add((e.Kind,null,Picture(parts[1],int.Parse(parts[2])))); continue; }
            Image? image;
            if(IconSheets.All.FirstOrDefault(s=>s.Name==parts[0]) is {} set)
            {
                var (number,x,y)=set.Locate(int.Parse(parts[1]));
                image=(sheet??=GameIcons.LoadSheet(set,number))?.GetRegion(new Rect2I(x,y,set.Cell,set.Cell));
            }
            else
            {
                image=GameIcons.LoadMore(parts[0],parts[1]);
                if(image?.GetWidth()>128) image.Resize(128,128,Image.Interpolation.Lanczos);
            }
            image?.GenerateMipmaps();
            result.Add((e.Kind,image,null));
        }
        return result;
    }

    public override void _Process(double delta)
    {
        if(_ready.IsEmpty) return;
        for(int n=0;n<24 && _ready.TryDequeue(out var pictures);n++)
            foreach(var (kind,image,texture) in pictures)
                if(!_pictures.ContainsKey(kind)) _pictures[kind]=texture ?? (image==null ? null : EngineWork.Texture(image));
        if(!Visible) return;
        for(int i=0;i<Cells;i++) if(EntryAt(i) is {} e) _images[i].Texture=_pictures.GetValueOrDefault(e.Kind);
        if(_pictures.Count<=KeptPictures) return;
        var seen=VisibleEntries().Select(e=>e.Kind).ToHashSet();
        foreach(string kind in _pictures.Keys.Where(k=>!seen.Contains(k)).ToArray()) _pictures.Remove(kind);
    }

    private void Pick(string? icon)
    {
        Mark(icon);
        Picked?.Invoke(icon);
    }
}
