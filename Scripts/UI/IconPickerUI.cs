using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.Shared;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>Debug window that lists everything with an icon and lets the player pick one from the EverQuest sheets.</summary>
internal partial class IconPickerUI : CanvasLayer, ILook
{
    internal const int WindowLayer=24;
    private const int Columns=12,Rows=12,PerPage=Columns*Rows,Pitch=92,Side=84;

    /// <summary>Everything of one name and sort shares an icon: a skill of several classes, or the left and right copy of a ring.</summary>
    private sealed record Entry(bool IsItem,string Name,string Sort,string Detail,string[] Ids)
    {
        private string Id=>Ids[0];
        internal IconEntry? Listed=>(IsItem ? GameIcons.ItemTable : GameIcons.SpellTable).GetValueOrDefault(Id);
        internal IconChoice? Choice=>(IsItem ? GameIcons.Choices.Items : GameIcons.Choices.Spells).GetValueOrDefault(Id);
        internal string? Icon=>IsItem ? GameIcons.Item(Id) : GameIcons.Spell(Id);
        internal (string,int) Symbol=>IsItem ? CharacterSheetUI.ItemSymbol(ItemDatabase.Get(Id)!) : SpellBookUI.Symbol(AbilityDatabase.Get(Id)!);
        internal string Before=>Listed is {} e ? $"{(IsItem ? IconSheets.Items : IconSheets.Spells).Name}/{e.Icon} ({e.Match}: {e.Eq})" : "none";
    }

    private static readonly string[] States=["Missing","Borrowed","Picked","All"];
    private static readonly string[] Sorts=["Everything","Spells","Songs","Abilities","Armor","Weapons","Jewelry","Other items"];
    private readonly List<Entry> _entries;
    private readonly List<Entry> _shown=[];
    private readonly Button[] _states=new Button[4],_sets=new Button[2];
    private readonly Button[] _cells=new Button[PerPage];
    private readonly TextureRect[] _images=new TextureRect[PerPage];
    private readonly OptionButton _sort;
    private readonly LineEdit _search;
    private readonly ItemList _list;
    private readonly Control _current;
    private readonly Label _badge,_status;
    private readonly SpinBox _page;
    private readonly Button _undo;
    private readonly Label _pages;
    private readonly Dictionary<(IconSet,int),(Texture2D? Texture,bool[] Empty)> _sheets=new();
    private readonly Dictionary<string,string> _names=new();
    private int _state;
    private IconSet _set=IconSheets.Spells;
    private bool _sync;
    private readonly KeptChoices _kept;
    internal event Action? Changed;

    internal ItemList ListForTest=>_list;
    internal Button CellForTest(int i)=>_cells[i];
    internal Button UndoForTest=>_undo;
    internal string StatusForTest=>_status.Text;
    internal void ShowForTest(int state,string sort,string search)
    {
        _sort.Select(Array.IndexOf(Sorts,sort));
        _search.Text=search;
        SetState(state);
    }

    internal IconPickerUI()
    {
        Name="IconPicker";
        Layer=WindowLayer;
        var root=Root(this,"IconPickerRoot");
        var p=Window(root,1760,1600,"ICONS","Pick an EverQuest icon for anything in the game","star",Close,out _badge,out _,
            "Picks are saved at once and stay on when debug mode is off","Escape   ·   Close");
        for(int i=0;i<States.Length;i++)
        {
            int state=i;
            _states[i]=Btn(p,States[i],38+i*131,190,125,58,()=>SetState(state),size:21);
        }
        _sort=At(p,new Dropdown {FitToLongestItem=false},38,260,518,58);
        Field(_sort,22);
        foreach(string sort in Sorts) _sort.AddItem(sort);
        _sort.ItemSelected+=_=>Filter();
        _search=At(p,new LineEdit {ClearButtonEnabled=true,PlaceholderText="Search by name or class"},38,330,518,64);
        Field(_search,22);
        _search.TextChanged+=_=>Filter();
        _list=At(p,new ItemList {AllowSearch=false,FocusMode=Control.FocusModeEnum.None,FixedIconSize=new Vector2I(48,48)},38,408,518,846);
        _list.AddThemeStyleboxOverride("panel",Style("090b10","2e2a22"));
        _list.AddThemeStyleboxOverride("selected",Highlight());
        _list.AddThemeColorOverride("font_color",new Color(White));
        _list.AddThemeColorOverride("font_selected_color",new Color(Gold));
        _list.AddThemeFontSizeOverride("font_size",22);
        _list.AddThemeConstantOverride("v_separation",10);
        _list.ItemSelected+=_=>ShowEntry(true);
        var box=Box(p,38,1270,518,232);
        _current=At(box,new Control {MouseFilter=Control.MouseFilterEnum.Ignore},0,0,518,150);
        _undo=Btn(box,"Undo my pick",20,158,478,58,()=>Assign(null),size:22);

        for(int i=0;i<2;i++)
        {
            var set=i==0 ? IconSheets.Spells : IconSheets.Items;
            _sets[i]=Btn(p,i==0 ? "Spell icons" : "Item icons",592+i*206,190,198,58,()=>{ _set=set; GoTo(0); },size:22);
        }
        Btn(p,"‹",1230,190,58,58,()=>GoTo(Page-1));
        _page=At(p,new SpinBox {MinValue=1,Step=1},1296,190,150,58);
        Field(_page.GetLineEdit(),22);
        _page.ValueChanged+=v=>{ if(!_sync) GoTo((int)v-1); };
        _pages=Txt(p,"",1456,190,126,58,22,Muted);
        Btn(p,"›",1590,190,58,58,()=>GoTo(Page+1));
        for(int i=0;i<PerPage;i++)
        {
            int cell=i;
            var button=_cells[i]=Btn(p,"",592+i%Columns*Pitch,264+i/Columns*Pitch,Side,Side,()=>Assign(cell));
            _images[i]=At(button,new TextureRect {ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=Control.MouseFilterEnum.Ignore,
                TextureFilter=CanvasItem.TextureFilterEnum.Linear},6,6,Side-12,Side-12);
        }
        _status=Txt(p,"",592,1384,1104,118,22,Gold,wrap:true);

        _entries=AbilityDatabase.All
            .GroupBy(a=>(a.Name,Sort:a.Kind switch { AbilityKind.Spell=>"Spells",AbilityKind.Song=>"Songs",_=>"Abilities" }))
            .Select(g=>new Entry(false,g.Key.Name,g.Key.Sort,string.Join(", ",g.Select(a=>a.ClassName.ToLowerInvariant().Capitalize()).Distinct()),g.Select(a=>a.Id).ToArray()))
            .Concat(ItemDatabase.All.Where(i=>i.InWorld).GroupBy(i=>(i.Name,Sort:i.Kind switch { ItemKind.Weapon=>"Weapons",ItemKind.Jewelry=>"Jewelry",ItemKind.Other=>"Other items",_=>"Armor" }))
            .Select(g=>new Entry(true,g.Key.Name,g.Key.Sort,g.First().Kind==ItemKind.Other ? g.First().ItemType : ItemDatabase.SlotDisplayName(g.First().Slot),g.Select(i=>i.Id).ToArray())))
            .OrderBy(e=>e.Name,StringComparer.OrdinalIgnoreCase).ToList();
        // Known names help to find a relative on the sheets.
        foreach(var (set,table) in new[]{(IconSheets.Spells,GameIcons.SpellTable),(IconSheets.Items,GameIcons.ItemTable)})
            foreach(var group in table.Values.GroupBy(e=>e.Icon))
                _names[$"{set.Name}/{group.Key}"]=string.Join(", ",group.Select(e=>e.Eq).Distinct().Take(6));
        Hide();
        _kept=new KeptChoices("icons",()=>{ if(Visible) SetState(_state); }).Number("state",()=>_state,v=>_state=(int)v,0,States.Length-1).List("sort",_sort);
        _kept.Read();
    }

    internal void Open()
    {
        Show();
        _kept.Back();
        if(_entries.Any(e=>In(e,_state))) SetState(_state);
        else _kept.Meanwhile(()=>SetState(3));
        GoTo(Page);
        if(Sheet(_set,1).Texture==null) _status.Text=EqTools.Packaged ? "The EverQuest icons were not found in your installation." : "The EverQuest icons are not on this computer yet. Start the game with play.cmd to copy them.";
    }

    internal void Close()
    {
        _search.ReleaseFocus();
        _page.GetLineEdit().ReleaseFocus();
        Hide();
    }

    private static bool In(Entry e,int state)=>state switch {
        0=>e.Listed==null && e.Choice==null,
        1=>e.Listed?.Match==IconMatch.Similar && e.Choice==null,
        2=>e.Choice!=null,
        _=>true };

    private void SetState(int state)
    {
        _state=state;
        for(int i=0;i<4;i++) Mark(_states[i],i==state);
        Filter();
    }

    private Entry? Selected=>_list.GetSelectedItems() is [var i] && i<_shown.Count ? _shown[i] : null;

    public void ReadLook()=>_kept.Read();

    private void Filter()
    {
        Fill(0);
        _kept.Keep();
    }

    private void Fill(int select)
    {
        string term=_search.Text.Trim(),sort=Sorts[_sort.Selected];
        _shown.Clear();
        _shown.AddRange(_entries.Where(e=>In(e,_state) && (_sort.Selected==0 || e.Sort==sort)
            && (e.Name.Contains(term,StringComparison.OrdinalIgnoreCase) || e.Detail.Contains(term,StringComparison.OrdinalIgnoreCase))));
        _list.Clear();
        foreach(var e in _shown) _list.AddItem(e.Name,e.Icon is {} icon ? Cell(icon) : null);
        _badge.Text=$"{_entries.Count(e=>In(e,0))} missing   •   {_entries.Count(e=>In(e,1))} borrowed   •   {_entries.Count(e=>In(e,2))} picked";
        if(_shown.Count>0)
        {
            select=Math.Clamp(select,0,_shown.Count-1);
            _list.Select(select);
            _list.EnsureCurrentIsVisible();
        }
        ShowEntry(true);
    }

    private void ShowEntry(bool find)
    {
        Clear(_current);
        var e=Selected;
        _undo.Disabled=e?.Choice==null;
        if(e==null)
        {
            Txt(_current,_state==0 ? "Nothing is missing an icon here." : "Nothing to show here.",24,20,470,110,23,Muted,wrap:true);
            MarkCells();
            return;
        }
        var (symbol,tone)=e.Symbol;
        Icon(_current,symbol,22,24,108,tone);
        Txt(_current,e.Name,148,16,356,60,25,Gold,true,wrap:true);
        string source=e.Choice!=null ? "Picked by you" : e.Listed switch {
            null=>"No EverQuest icon yet",
            {Match:IconMatch.Similar} l=>$"Borrowed from {l.Eq}",
            var l=>$"Icon of {l.Eq}" };
        Txt(_current,$"{e.Sort}   ·   {e.Detail}",148,76,356,34,19,Muted);
        Txt(_current,source,148,110,356,34,20,White);
        if(find && e.Icon is {} icon)
        {
            var parts=icon.Split('/');
            _set=IconSheets.All.First(s=>s.Name==parts[0]);
            GoTo((int.Parse(parts[1])-_set.First)/PerPage);
        }
        else MarkCells();
    }

    // ------------------------------------------------------------------------------------------------ sheets

    private int Page { get; set; }
    private string KindAt(int cell)=>$"{_set.Name}/{_set.First+Page*PerPage+cell}";

    private (Texture2D? Texture,bool[] Empty) Sheet(IconSet set,int number)
    {
        if(_sheets.TryGetValue((set,number),out var sheet)) return sheet;
        using var image=GameIcons.Sheet(set,number)?.Duplicate() as Image;
        var empty=new bool[set.PerSheet];
        if(image!=null)
        {
            image.Convert(Image.Format.Rgba8);
            for(int i=0;i<empty.Length;i++)
            {
                var (_,x,y)=set.Locate(set.First+i);
                using var cut=image.GetRegion(new Rect2I(x,y,set.Cell,set.Cell));
                empty[i]=cut.IsInvisible();
            }
        }
        return _sheets[(set,number)]=(image==null ? null : ImageTexture.CreateFromImage(image),empty);
    }

    private Texture2D? Cell(string kind)
    {
        var parts=kind.Split('/');
        var set=IconSheets.All.First(s=>s.Name==parts[0]);
        int icon=int.Parse(parts[1]);
        var (number,x,y)=set.Locate(icon);
        var (texture,empty)=Sheet(set,number);
        return texture==null || empty[(icon-set.First)%set.PerSheet] ? null : new AtlasTexture {Atlas=texture,Region=new Rect2(x,y,set.Cell,set.Cell)};
    }

    private readonly Dictionary<IconSet,int> _counts=new();
    private int SheetCount(IconSet set)
    {
        if(_counts.TryGetValue(set,out int count)) return count;
        while(File.Exists(Path.Combine(GameIcons.AssetsRoot,IconSheets.Folder,set.FileName(count+1)))) count++;
        return _counts[set]=count;
    }

    private void GoTo(int page)
    {
        int pages=Math.Max(1,(SheetCount(_set)*_set.PerSheet+PerPage-1)/PerPage);
        Page=Math.Clamp(page,0,pages-1);
        _sync=true;
        _page.MaxValue=pages;
        _page.Value=Page+1;
        _sync=false;
        _pages.Text=$"of {pages}";
        for(int i=0;i<2;i++) Mark(_sets[i],_set==(i==0 ? IconSheets.Spells : IconSheets.Items));
        for(int i=0;i<PerPage;i++)
        {
            string kind=KindAt(i);
            var texture=Cell(kind);
            _images[i].Texture=texture;
            _cells[i].Disabled=texture==null;
            _cells[i].TooltipText=texture==null ? "" : _names.GetValueOrDefault(kind) is {} names ? $"{kind}\n{names}" : kind;
        }
        MarkCells();
    }

    private void MarkCells()
    {
        string? icon=Selected?.Icon;
        for(int i=0;i<PerPage;i++)
        {
            bool on=icon!=null && KindAt(i)==icon;
            _cells[i].AddThemeStyleboxOverride("normal",on ? Style("5a4318",Gold,13,5) : Style("14151b","302b25",13));
        }
    }

    private void Assign(int cell)=>Assign(KindAt(cell));

    private void Assign(string? icon)
    {
        if(Selected is not {} e || icon==null && e.Choice==null) return;
        int at=_list.GetSelectedItems()[0];
        if(GameIcons.Choices.Set(e.IsItem,e.Ids,e.Name,icon,e.Before) is {} error)
        {
            _status.Text=$"{e.Name} was not saved. {error}";
            return;
        }
        GameIcons.Repaint();
        Changed?.Invoke();
        // While working through a list, the next entry moves up into the place of this one.
        if(In(e,_state))
        {
            _list.SetItemIcon(at,e.Icon is {} now ? Cell(now) : null);
            ShowEntry(icon==null);
            _badge.Text=$"{_entries.Count(x=>In(x,0))} missing   •   {_entries.Count(x=>In(x,1))} borrowed   •   {_entries.Count(x=>In(x,2))} picked";
        }
        else Fill(at);
        _status.Text=(icon==null ? $"{e.Name} is back to how it was." : $"{e.Name} now uses {icon}.")+$"   ·   Saved in {GameIcons.Choices.FilePath}";
    }
}
