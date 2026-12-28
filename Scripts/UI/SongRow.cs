using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The bard's songs in playing order, with the time left on each and the name of the one being sung.</summary>
internal partial class SongRow : Control
{
    public const int MinWidth = 344, RowHeight = 112;
    private const int Cell = 60, Pitch = 68, IconTop = 34, BarTop = IconTop + Cell + 6;
    private const float FadingSeconds = 6f;
    private static readonly Color Fading = new("ff8d82"), Dim = new(.5f,.5f,.5f,.75f);

    private readonly record struct Slot(AbilityDef Song,Control Root,TextureRect Icon,Panel Outline,Label Timer,Panel Fill);
    private readonly List<Slot> _slots = new();
    private readonly Label _name;
    private readonly Control _items;
    private int _icons;

    internal CharacterState? Singer { get; set; }
    internal int CountForTest => _slots.Count;
    internal string NameForTest => _name.Text;

    public SongRow()
    {
        Name = "SongRow";
        _name = Txt(this,"",0,0,MinWidth,30,20,Gold,true,Center);
        _name.AddThemeConstantOverride("outline_size",5);
        _name.AddThemeColorOverride("font_outline_color",Colors.Black);
        _items = new Control { MouseFilter=MouseFilterEnum.Ignore };
        AddChild(_items);
        Hide();
    }

    public void Sync(IReadOnlyList<SongStatus> songs)
    {
        if (_icons != GameIcons.Version || !songs.Select(s=>s.Song).SequenceEqual(_slots.Select(s=>s.Song))) Rebuild(songs);
        Visible = songs.Count>0;
        string singing = "";
        for (int i=0; i<songs.Count; i++)
        {
            var (song,left,current) = songs[i];
            var slot = _slots[i];
            if (current) singing = song.Name;
            slot.Outline.Visible = current;
            slot.Icon.Modulate = left>0 || current ? Colors.White : Dim;
            slot.Timer.Text = left>0 ? ((int)Math.Ceiling(left)).ToString() : "";
            bool fading = left<=FadingSeconds && !current;
            slot.Timer.SelfModulate = fading ? Fading : Colors.White;
            float share = Math.Clamp(left/CombatEngine.SongDurationSeconds,0,1);
            slot.Fill.Visible = share>0;
            slot.Fill.Size = new Vector2(Math.Max(4,(Cell-2)*share),6);
            slot.Fill.SelfModulate = fading ? new Color("e0584c") : new Color("d3ac5c");
        }
        _name.Text = singing;
    }

    private void Rebuild(IReadOnlyList<SongStatus> songs)
    {
        _icons = GameIcons.Version;
        Clear(_items);
        _slots.Clear();
        int span = songs.Count*Pitch-(Pitch-Cell);
        int width = Math.Max(MinWidth,span+8);
        Size = new Vector2(width,RowHeight);
        _name.Size = new Vector2(width,30);
        int left = (width-span)/2;
        for (int i=0; i<songs.Count; i++)
        {
            var song = songs[i].Song;
            var (symbol,tone) = SpellBookUI.Symbol(song);
            var root = At(_items,new Control { MouseFilter=MouseFilterEnum.Pass },left+i*Pitch,IconTop,Cell,RowHeight-IconTop);
            HoverCard.Attach(root,()=>Singer is {} who ? AbilityCards.For(who,song) : []);
            var icon = Icon(root,symbol,0,0,Cell,tone);
            var outline = Box(root,-3,-3,Cell+6,Cell+6,"00000000",Gold,15);
            outline.AddThemeStyleboxOverride("panel",Style("00000000",Gold,15,4));
            Outlined(Txt(root,(i+1).ToString(),6,2,24,22,15,Gold,bold:true));
            var timer = Txt(root,"",4,Cell-25,Cell-9,24,17,White,align:Right,bold:true);
            Outlined(timer);
            int bar = BarTop-IconTop;
            Box(root,0,bar,Cell,8,"0a0c12","302a22",4).AddThemeStyleboxOverride("panel",Style("0a0c12","302a22",4,1));
            var fill = Box(root,1,bar+1,Cell-2,6);
            fill.AddThemeStyleboxOverride("panel",Style("ffffff","ffffff",3,0));
            _slots.Add(new Slot(song,root,icon,outline,timer,fill));
        }
    }

    private static void Outlined(Label label)
    {
        label.AddThemeConstantOverride("outline_size",5);
        label.AddThemeColorOverride("font_outline_color",Colors.Black);
    }
}
