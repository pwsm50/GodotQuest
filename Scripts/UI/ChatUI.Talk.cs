using Godot;

namespace CampCheck.UI;

/// <summary>Every zone has chat windows of its own. What was said goes from one to the next, until the player logs out.</summary>
internal partial class ChatUI
{
    /// <summary>All lines and what the player typed.</summary>
    internal sealed class Talk
    {
        internal readonly Queue<Line> Lines=new();
        internal readonly List<string> History=new();
        internal long Seq;
        /// <summary>The chat windows that show it now.</summary>
        internal ChatUI? Owner;
        /// <summary>How the windows were left.</summary>
        internal List<View> Views=[];
        internal int Active;
    }

    /// <param name="Top">The line at the upper edge, if the player had scrolled up, and how far it is cut off.</param>
    internal sealed record View(long Cleared,ChatKind? News,string Typed,long? Top,float Cut);

    private Talk _talk=new();
    internal Talk Spoken => _talk;
    /// <summary>Scrolling back has to wait until the windows have their size.</summary>
    private readonly Dictionary<Pane,View> _scrollBack=new();
    private int _scrollFrames;

    public override void _EnterTree() => _talk.Owner=this;

    public override void _ExitTree()
    {
        if (_talk.Owner!=this) return;
        Remember();
        _talk.Owner=null;
    }

    private void Remember()
    {
        _talk.Active=_panes.IndexOf(_active);
        _talk.Views=_panes.Select(p=>
        {
            var (top,cut)=_scrollBack.TryGetValue(p,out var waiting) ? (waiting.Top,waiting.Cut) : Upper(p);
            return new View(p.Cleared,p.News,p.Input.Text,top,cut);
        }).ToList();
    }

    /// <summary>The line at the upper edge, or nothing while the window follows the newest one.</summary>
    private static (long? Top,float Cut) Upper(Pane p)
    {
        var bar=p.Feed.GetVScrollBar();
        if (p.Shown.Count==0 || bar.Value>=bar.MaxValue-bar.Page-2) return (null,0);
        int i=p.Shown.Count-1;
        while (i>0 && p.Feed.GetParagraphOffset(i)>bar.Value) i--;
        return (p.Shown[i].Line.Seq,(float)bar.Value-p.Feed.GetParagraphOffset(i));
    }

    /// <summary>Goes on with what was said in the zone before. The windows have been read already.</summary>
    internal void Continue(Talk before)
    {
        if (before==_talk) return;
        if (before.Owner is { } owner && IsInstanceValid(owner)) owner.Remember();
        // Lines that came up while the zone was being built.
        foreach (var line in _talk.Lines) before.Lines.Enqueue(line with { Seq=++before.Seq });
        _talk=before;
        _talk.Owner=this;
        _scrollBack.Clear();
        for (int i=0;i<_panes.Count;i++)
        {
            var p=_panes[i];
            if (i<before.Views.Count)
            {
                var view=before.Views[i];
                (p.Cleared,p.News,p.Input.Text)=(view.Cleared,p.Data.Back ? view.News : null,view.Typed);
                if (view.Top!=null) _scrollBack[p]=view;
            }
            Replay(p);
        }
        if (before.Active>=0 && before.Active<_panes.Count && !_panes[before.Active].Data.Back) _active=_panes[before.Active];
        foreach (var p in _panes) Strip(p);
        _scrollFrames=0;
    }

    public override void _Process(double delta)
    {
        if (_scrollBack.Count==0 || !Visible) return;
        // The first frames still arrange the windows and their text.
        _scrollFrames++;
        foreach (var (p,view) in _scrollBack)
        {
            int i=p.Shown.FindIndex(s=>s.Line.Seq>=view.Top);
            if (i>=0 && IsInstanceValid(p.Feed)) p.Feed.GetVScrollBar().Value=p.Feed.GetParagraphOffset(i)+view.Cut;
        }
        if (_scrollFrames>=5) _scrollBack.Clear();
    }
}
