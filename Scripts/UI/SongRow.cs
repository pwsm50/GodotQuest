using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// The bard's songs: five Melody slots with the time left on each, the name of the one being sung, and Play.
/// Click a slot to pick its song, drop one from the spell book on it, drag it to another slot, or right-click to clear it.
/// Songs sung by hand that are in no slot stand beside the slots until they fade.
/// </summary>
internal partial class SongRow : Control
{
    public const int MinWidth = 420, RowHeight = 112;
    private const int Cell = 60, Pitch = 68, Margin = 6, IconTop = 34, BarTop = Cell + 6;
    private const int PlayLeft = Margin + CombatEngine.MelodySlotCount * Pitch, Beside = MinWidth + 8;
    private const float FadingSeconds = 6f;
    private const string Moved = "melody:";
    private static readonly Color Fading = new("ff8d82"), Dim = new(.5f,.5f,.5f,.75f);

    /// <summary>A song with everything that changes while it plays.</summary>
    private sealed record Shown(AbilityDef Song,TextureRect Icon,Panel Outline,Label Timer,Panel Fill);
    private readonly Button[] _slots = new Button[CombatEngine.MelodySlotCount];
    private readonly Shown?[] _inSlots = new Shown?[CombatEngine.MelodySlotCount];
    private readonly List<Shown> _others = new();
    private readonly Label _name;
    private readonly Control _melody, _beside;
    private readonly Button _play;
    private int _icons;
    private CombatEngine? _engine;
    private CharacterState? _singer;
    private SpellBookUI? _book;

    /// <summary>The player changed the songs of the Melody.</summary>
    internal event Action? Changed;
    internal int CountForTest => _inSlots.Count(s=>s!=null)+_others.Count;
    internal int OthersForTest => _others.Count;
    internal string NameForTest => _name.Text;
    internal Button SlotForTest(int i) => _slots[i];
    internal Button PlayForTest => _play;

    public SongRow()
    {
        Name = "SongRow";
        _name = Txt(this,"",0,0,MinWidth,30,20,Gold,true,Center);
        Outlined(_name);
        _melody = At(this,new Control { MouseFilter=MouseFilterEnum.Ignore },0,0,MinWidth,RowHeight);
        _beside = At(this,new Control { MouseFilter=MouseFilterEnum.Ignore },Beside,0,0,RowHeight);
        for (int i=0; i<_slots.Length; i++)
        {
            int slot = i;
            var button = _slots[i] = Btn(_melody,"",Margin+i*Pitch,IconTop,Cell,Cell,()=>_book?.PickSong($"Pick a song for Melody slot {slot+1}",id=>Assign(slot,id)));
            HoverCard.Attach(button,()=>_singer is {} who && _inSlots[slot]?.Song is {} song
                ? AbilityCards.For(who,song,"","Click to change  ·  Drag to move  ·  Right-click to remove") : []);
            button.GuiInput += e =>
            {
                if (e is not InputEventMouseButton { Pressed:true,ButtonIndex:MouseButton.Right }) return;
                button.AcceptEvent();
                if (_inSlots[slot]!=null) Assign(slot,null);
            };
            button.SetDragForwarding(Callable.From<Vector2,Variant>(_=>Lift(slot)),
                Callable.From<Vector2,Variant,bool>((_,data)=>Read(data)!=null),
                Callable.From<Vector2,Variant>((_,data)=>Drop(slot,data)));
        }
        _play = Btn(_melody,"Play",PlayLeft,IconTop,MinWidth-Margin-PlayLeft,Cell,()=>{ _engine?.ToggleMelody(); Refresh(); },size:20);
        _play.TooltipText = "Plays the songs in order until you stop it or start another song yourself.\nThe Melody ability and /melody do the same.";
        Hide();
    }

    internal void Bind(CharacterState singer,CombatEngine engine,SpellBookUI book) => (_singer,_engine,_book) = (singer,engine,book);

    private void Assign(int slot,string? id)
    {
        _engine?.SetMelodySlot(slot,id);
        Refresh();
        Changed?.Invoke();
    }

    private Variant Lift(int slot)
    {
        if (_inSlots[slot]?.Song is not {} song) return default;
        HoverCard.Hide(this);
        var preview = new Control { MouseFilter=MouseFilterEnum.Ignore };
        var (symbol,tone) = SpellBookUI.Symbol(song);
        Icon(preview,symbol,-32,-32,64,tone);
        _slots[slot].SetDragPreview(preview);
        return Moved+slot;
    }

    /// <summary>What was dropped, if it is a song from the book or hotbar, or from another slot.</summary>
    private string? Read(Variant data)
    {
        if (data.VariantType!=Variant.Type.String) return null;
        string value = data.AsString();
        if (value.StartsWith(Moved,StringComparison.Ordinal)) return value;
        return value.StartsWith("spell:",StringComparison.Ordinal) && AbilityDatabase.Get(value[6..]) is { IsSong:true } song && _singer?.CanUse(song)==true ? value : null;
    }

    private void Drop(int slot,Variant data)
    {
        if (_engine==null || Read(data) is not {} value) return;
        if (!value.StartsWith(Moved,StringComparison.Ordinal)) { Assign(slot,value[6..]); return; }
        int from = int.Parse(value[Moved.Length..]);
        string own = _engine.MelodySlots[slot], other = _engine.MelodySlots[from];
        if (from==slot) return;
        _engine.SetMelodySlot(slot,other);
        Assign(from,own);
    }

    private void Refresh() { if (_engine!=null) Sync(_engine.GetSongRow()); }

    /// <param name="songs">The Melody slots, then the other songs still going.</param>
    public void Sync(IReadOnlyList<SongStatus> songs)
    {
        bool bard = _singer?.Class==ClassId.Bard, redraw = _icons!=GameIcons.Version;
        _icons = GameIcons.Version;
        int slots = _slots.Length;
        for (int i=0; i<slots; i++)
        {
            if (!redraw && _inSlots[i]?.Song==songs[i].Song) continue;
            Clear(_slots[i]);
            _inSlots[i] = songs[i].Song is {} song ? DrawSong(_slots[i],song) : null;
            _slots[i].TooltipText = songs[i].Song==null ? "Empty Melody slot\nClick to pick a song, or drop one here from the spell book" : "";
            Number(_slots[i],i+1);
        }
        var others = songs.Skip(slots).ToList();
        if (redraw || !others.Select(s=>s.Song).SequenceEqual(_others.Select(s=>s.Song))) DrawOthers(others);
        PlaceOthers(bard);

        Visible = bard || others.Count>0;
        _melody.Visible = bard;
        string singing = "";
        for (int i=0; i<songs.Count; i++)
        {
            if ((i<slots ? _inSlots[i] : _others[i-slots]) is not {} shown) continue;
            Update(shown,songs[i]);
            if (songs[i].Singing) singing = shown.Song.Name;
        }
        _name.Text = singing.Length>0 || !bard ? singing : "Melody";
        _name.SelfModulate = singing.Length>0 ? Colors.White : new Color(1,1,1,.6f);
        _play.Text = _engine?.IsMelodyEnabled==true ? "Stop" : "Play";
        _play.Disabled = _inSlots.All(s=>s==null);
    }

    private static void Update(Shown shown,SongStatus status)
    {
        var (_,left,current) = status;
        shown.Outline.Visible = current;
        shown.Icon.Modulate = left>0 || current ? Colors.White : Dim;
        shown.Timer.Text = left>0 ? ((int)Math.Ceiling(left)).ToString() : "";
        bool fading = left<=FadingSeconds && !current;
        shown.Timer.SelfModulate = fading ? Fading : Colors.White;
        float share = Math.Clamp(left/CombatEngine.SongDurationSeconds,0,1);
        shown.Fill.Visible = share>0;
        shown.Fill.Size = new Vector2(Math.Max(4,(Cell-2)*share),6);
        shown.Fill.SelfModulate = fading ? new Color("e0584c") : new Color("d3ac5c");
    }

    private void DrawOthers(List<SongStatus> songs)
    {
        Clear(_beside);
        _others.Clear();
        foreach (var status in songs)
        {
            if (status.Song is not {} song) continue;
            var root = At(_beside,new Control { MouseFilter=MouseFilterEnum.Pass },_others.Count*Pitch,IconTop,Cell,RowHeight-IconTop);
            HoverCard.Attach(root,()=>_singer is {} who ? AbilityCards.For(who,song) : []);
            _others.Add(DrawSong(root,song));
        }
    }

    // Outside the window's own size, so that the slots stay put while songs come and go.
    private void PlaceOthers(bool bard)
    {
        int span = _others.Count*Pitch;
        float room = GetParentControl()?.Size.X ?? float.MaxValue;
        bool right = Position.X+(Beside+span)*Scale.X<=room;
        _beside.Position = new Vector2(!bard ? (MinWidth-span)/2 : right ? Beside : -span,0);
    }

    private static Shown DrawSong(Control root,AbilityDef song)
    {
        var (symbol,tone) = SpellBookUI.Symbol(song);
        var icon = Icon(root,symbol,0,0,Cell,tone);
        var outline = Box(root,-3,-3,Cell+6,Cell+6,"00000000",Gold,15);
        outline.AddThemeStyleboxOverride("panel",Style("00000000",Gold,15,4));
        outline.MouseFilter = MouseFilterEnum.Ignore;
        var timer = Txt(root,"",4,Cell-25,Cell-9,24,17,White,align:Right,bold:true);
        Outlined(timer);
        var track = Box(root,0,BarTop,Cell,8,"0a0c12","302a22",4);
        track.AddThemeStyleboxOverride("panel",Style("0a0c12","302a22",4,1));
        track.MouseFilter = MouseFilterEnum.Ignore;
        var fill = Box(root,1,BarTop+1,Cell-2,6);
        fill.AddThemeStyleboxOverride("panel",Style("ffffff","ffffff",3,0));
        fill.MouseFilter = MouseFilterEnum.Ignore;
        return new Shown(song,icon,outline,timer,fill);
    }

    private static void Number(Control slot,int number) => Outlined(Txt(slot,number.ToString(),6,2,24,22,15,Gold,bold:true));

    private static void Outlined(Label label)
    {
        label.AddThemeConstantOverride("outline_size",5);
        label.AddThemeColorOverride("font_outline_color",Colors.Black);
    }
}
