using CampCheck.Game.Items;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

// The list beside an item: which corpses it lies on. It opens under the mouse and stays while the mouse is on the item or on
// the list, so that a name in it can be clicked.
internal partial class LootWindow
{
    private const string PileMeta="loot_pile";
    private const int SourcesWidth=420,SourceRow=54,MostSources=8;
    /// <summary>On the way to the list the mouse may cross other items.</summary>
    private const double SwitchAfter=.18,LeaveAfter=.35;

    private Panel _sources=null!;
    private Label _sourceTitle=null!,_sourceAbout=null!;
    private ScrollContainer _sourceScroll=null!;
    private VBoxContainer _sourceList=null!;
    private readonly List<(Button Button,Remains Corpse,Label Away)> _sourceRows=[];
    private string? _shown,_next;
    private string _sourceKey="";
    private double _waited,_measured;

    /// <summary>How far away a corpse lies, in meters.</summary>
    internal Func<Remains,float>? Away;
    internal Func<string?>? MarkedBody;
    /// <summary>Makes a corpse stand out in the world. Null ends that.</summary>
    internal Action<string?>? MarkBody;
    internal Control SourcesForTest=>_sources;
    internal IReadOnlyList<Button> SourceButtonsForTest=>_sourceRows.Select(r=>r.Button).ToList();
    internal Control? RowForTest(string id)=>_built.Values.FirstOrDefault(r=>r.HasMeta(PileMeta) && r.GetMeta(PileMeta).AsString()==id);

    private void MakeSources(Control root)
    {
        _sources=Box(root,0,0,SourcesWidth,300,"101219","76603c",18);
        _sources.MouseFilter=Control.MouseFilterEnum.Stop;
        _sourceTitle=Txt(_sources,"",20,10,SourcesWidth-40,40,25,Gold,true);
        _sourceAbout=Txt(_sources,"",20,50,SourcesWidth-40,84,19,Muted);
        _sourceAbout.VerticalAlignment=VerticalAlignment.Top;
        Rule(_sources,16,138,SourcesWidth-32);
        Txt(_sources,"Dropped by  ·  click to highlight",20,144,SourcesWidth-40,36,19,Muted);
        _sourceScroll=Scroll(_sources,14,184,SourcesWidth-28,100,out _sourceList,6);
        _sources.Hide();
    }

    private void HideSources()
    {
        _sources.Hide();
        (_shown,_next,_sourceKey)=(null,null,"");
    }

    public override void _Process(double delta)
    {
        if(!Visible || _rules) return;
        string? over=null;
        bool onList=false;
        for(Node? at=GetViewport().GuiGetHoveredControl();at!=null && at!=this;at=at.GetParent())
        {
            if(at==_sources) { onList=true; break; }
            if(at.HasMeta(PileMeta)) { over=at.GetMeta(PileMeta).AsString(); break; }
        }
        if(onList || over==_shown) _waited=0;
        else
        {
            if(over!=_next) (_next,_waited)=(over,0);
            _waited+=delta;
            if(_shown==null || _waited>=(over==null ? LeaveAfter : SwitchAfter)) ShowSources(over);
        }
        if(_shown==null || (_measured+=delta)<.25) return;
        _measured=0;
        foreach(var (button,corpse,away) in _sourceRows)
        {
            if(Away!=null) away.Text=$"{Away(corpse):0} m";
            Mark(button,MarkedBody?.Invoke()==corpse.Id);
        }
    }

    private void ShowSources(string? id)
    {
        HideSources();
        if(id==null || RowForTest(id) is not {} row) return;
        _shown=id;
        _waited=0;
        RefreshSources(_loot.Piles());
        if(_shown==null) return;
        // Beside the window, on the side with room, level with the item.
        var window=_panel.GetGlobalRect();
        var screen=_sources.GetParent<Control>().Size;
        _sources.Scale=_panel.Scale;
        var size=_sources.Size*_sources.Scale;
        float x=window.End.X+size.X<=screen.X ? window.End.X : window.Position.X-size.X;
        _sources.GlobalPosition=new Vector2(x,row.GetGlobalRect().Position.Y).Clamp(Vector2.Zero,(screen-size).Max(Vector2.Zero));
        _sources.Show();
    }

    private void RefreshSources(List<LootPile> piles)
    {
        if(_shown==null) return;
        if(piles.Find(p=>p.Id==_shown) is not {} pile || ItemDatabase.Get(pile.Id) is not {} item) { HideSources(); return; }
        var free=_loot.Free.ToHashSet();
        string key=pile.Id+string.Concat(pile.Bodies.Select(b=>$"|{b.Corpse.Id} {b.Count} {free.Contains(b.Corpse)} {_loot.NeedsLeader(b.Corpse)}"));
        if(key==_sourceKey) return;
        _sourceKey=key;
        _sourceTitle.Text=item.Name;
        _sourceAbout.Text=About(item);
        foreach(var (button,_,_) in _sourceRows) { _sourceList.RemoveChild(button); button.QueueFree(); }
        _sourceRows.Clear();
        foreach(var (corpse,count) in pile.Bodies.OrderBy(b=>Away?.Invoke(b.Corpse)??0))
        {
            string name=corpse.Name+(count>1 ? $"  ×{count}" : "")+(free.Contains(corpse) ? "  ·  free for all" : _loot.NeedsLeader(corpse) ? "  ·  to assign" : "");
            var button=Btn(_sourceList,"",0,0,SourcesWidth-50,SourceRow-6,()=>{
                MarkBody?.Invoke(MarkedBody?.Invoke()==corpse.Id ? null : corpse.Id);
                foreach(var row in _sourceRows) Mark(row.Button,MarkedBody?.Invoke()==row.Corpse.Id);
            },MarkedBody?.Invoke()==corpse.Id);
            button.CustomMinimumSize=new Vector2(0,SourceRow-6);
            button.TooltipText=corpse.Name;
            Txt(button,name,14,0,SourcesWidth-142,SourceRow-6,21,"d6cebf");
            var away=Txt(button,Away!=null ? $"{Away(corpse):0} m" : "",SourcesWidth-126,0,70,SourceRow-6,19,Muted,align:Right);
            _sourceRows.Add((button,corpse,away));
        }
        int high=Math.Min(MostSources,_sourceRows.Count)*SourceRow;
        _sourceScroll.Size=new Vector2(SourcesWidth-28,high);
        _sources.Size=new Vector2(SourcesWidth,196+high);
    }
}
