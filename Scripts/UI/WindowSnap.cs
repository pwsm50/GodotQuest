using System.Runtime.CompilerServices;
using System.Text.Json;
using CampCheck.Game;
using Godot;

namespace CampCheck.UI;

/// <summary>What the snapping has to know about one window. Lengths and positions here are in the units of its root.</summary>
internal sealed class SnapWindow
{
    /// <summary>The same each time the game starts, because the links are saved with it.</summary>
    internal required string Key {get;init;}
    internal required Control Root {get;init;}
    internal required Control Panel {get;init;}
    internal required ScreenPlaces Places {get;init;}
    /// <summary>It only makes sense lying down, such as the compass, so it goes above or below another window and never beside one.</summary>
    internal bool Flat {get;init;}
    /// <summary>A part of the screen that is always there, though it may be hidden for now. Others are opened and closed.</summary>
    internal bool Hud {get;init;}
    /// <summary>It fits only whole slots, so it may end before the edge that it was made as long as.</summary>
    internal bool Steps {get;init;}
    internal Func<bool>? Locked {get;init;}
    /// <summary>The size it would have with this width (true) or height, or null if it can't have that.</summary>
    internal required Func<bool,float,Vector2?> Fitted {get;init;}
    internal required Action<bool,float> Fit {get;init;}
    /// <summary>Writes its place down for good.</summary>
    internal required Action Save {get;init;}
    /// <summary>The window that this one would go into if it were dropped now, such as a chat window that becomes a tab.</summary>
    internal Func<(Control Window,Vector2 Pointer)?>? Into {get;init;}

    internal bool Alive=>GodotObject.IsInstanceValid(Panel) && !Panel.IsQueuedForDeletion() && Panel.IsInsideTree() && GodotObject.IsInstanceValid(Root) && !Root.IsQueuedForDeletion();
    internal bool Shown=>Panel.IsVisibleInTree();
    internal Vector2 Size=>Panel.Size*Panel.Scale;
    internal float Factor=>Root.GetGlobalTransform().Scale.X;
    internal Rect2 Area=>Panel.GetGlobalRect();
    /// <summary>What lies above and below the window but belongs to it: the effects of a target.</summary>
    internal (float Above,float Below) Outside
    {
        get
        {
            if(Panel is not PlayerFrame frame) return (0,0);
            var (above,below)=frame.Outside;
            float scale=Panel.GetGlobalTransform().Scale.Y;
            return (above*scale,below*scale);
        }
    }
    internal Vector2 ToScreen(Vector2 at)=>Root.GetGlobalTransform()*at;
    internal Vector2 FromScreen(Vector2 at)=>Root.GetGlobalTransform().AffineInverse()*at;
    /// <summary>The size on the screen it would have with this width or height on the screen.</summary>
    internal Vector2? FittedOnScreen(bool wide,float length)=>Flat && !wide ? null : Fitted(wide,length/Factor)*Factor;
}

/// <summary>
/// Windows that hold on to each other. A window dropped near an edge of another one with Ctrl held lies against it and takes the width
/// or height of that edge. From then on all that hang together move as one. A pull with Ctrl takes a window out of its group.
/// Only the links are kept here, for each shape of screen. Where a group is comes from the place of one of its windows, the anchor,
/// and the others are put around it whenever something changes. docs/reference/window-layout.md
/// </summary>
internal static class WindowSnap
{
    /// <summary>How close two edges have to come, in units of the screen, which is 1440 high.</summary>
    internal const float Near=20;
    /// <summary>A pull with Ctrl this long takes a window out of its group.</summary>
    internal const float Pull=5;
    private const string Section="snapped",Entry="sets";

    /// <summary>Where the second window lies, seen from the first.</summary>
    internal enum Side { Right, Left, Below, Above }

    internal sealed class Link
    {
        public string A {get;set;}="";
        public string B {get;set;}="";
        public Side Side {get;set;}
        /// <summary>Both are as long as each other where they touch.</summary>
        public bool Matched {get;set;}
        /// <summary>How far along the edge the second one begins.</summary>
        public float Offset {get;set;}
        internal string Other(string key)=>A==key ? B : A;
        internal bool Has(string key)=>A==key || B==key;
    }

    private sealed class Set
    {
        public float Wide {get;set;}
        public float High {get;set;}
        public List<Link> Links {get;set;}=[];
        internal Vector2 Screen=>new(Wide,High);
    }

    private sealed record Landing(SnapWindow Mover,SnapWindow Target,Side Side,bool Matched,float Offset,Rect2 Area,float Score);

    private static readonly Dictionary<string,SnapWindow> All=[];
    private static readonly ConditionalWeakTable<Control,SnapWindow> ByPanel=new();
    private static List<Set> _sets=[];
    private static string? _file;
    private static bool _busy,_waiting,_resizing;
    private static readonly HashSet<string> Dirty=[];
    private static SnapWindow? _held;
    private static Landing? _landing;
    private static CanvasLayer? _ghost;

    private static bool Across(Side side)=>side is Side.Above or Side.Below;
    private static Side Opposite(Side side)=>side switch { Side.Right=>Side.Left, Side.Left=>Side.Right, Side.Below=>Side.Above, _=>Side.Below };

    /// <summary>A window that is still being made, maybe on another thread, takes the place of the one on screen when it enters the scene.</summary>
    internal static void Add(SnapWindow window)
    {
        ByPanel.AddOrUpdate(window.Panel,window);
        window.Panel.VisibilityChanged+=()=>Touch(window.Panel);
        if(window.Panel.IsInsideTree()) Enter(window);
        else window.Panel.TreeEntered+=()=>Enter(window);
    }

    private static void Enter(SnapWindow window)
    {
        foreach(string gone in All.Where(w=>!GodotObject.IsInstanceValid(w.Value.Panel)).Select(w=>w.Key).ToList()) All.Remove(gone);
        All[window.Key]=window;
        Touch(window.Panel);
    }

    private static SnapWindow? Of(Control panel)=>ByPanel.TryGetValue(panel,out var found) && found.Alive && All.GetValueOrDefault(found.Key)==found ? found : null;
    private static SnapWindow? Live(string key)=>All.GetValueOrDefault(key) is { Alive: true } found ? found : null;

    // ---- What hangs together ----

    /// <summary>The links of the character who plays, read when they are first needed.</summary>
    private static List<Set> Sets
    {
        get { if(_file!=FloatingPanel.FileName) Read(); return _sets; }
    }

    private static void Read()
    {
        _file=FloatingPanel.FileName;
        _sets=[];
        if(FloatingPanel.InTest) return;
        var config=new ConfigFile();
        config.Load(_file);
        try { _sets=JsonSerializer.Deserialize<List<Set>>(config.GetValue(Section,Entry,"[]").AsString()) ?? []; }
        catch(JsonException) { }
        _sets.RemoveAll(s=>s is not { Wide:>0, High:>0, Links: not null });
        foreach(var set in _sets) set.Links.RemoveAll(l=>l==null || l.A==l.B);
    }

    /// <summary>The files have changed under the windows.</summary>
    internal static void Reread()
    {
        Read();
        foreach(var one in All.Values.Where(w=>w.Alive).ToList()) Touch(one.Panel);
    }

    private static void Write()
    {
        if(FloatingPanel.InTest) return;
        var config=new ConfigFile();
        config.Load(FloatingPanel.FileName);
        config.SetValue(Section,Entry,JsonSerializer.Serialize(_sets));
        if(config.SaveSafely(FloatingPanel.FileName)!=Error.Ok) GD.PushWarning("Could not save which windows are snapped together.");
    }

    private static Vector2 Screen(SnapWindow window)=>window.Panel.GetViewport().GetVisibleRect().Size;
    private static List<Link> Links(Vector2 screen)=>Sets.MinBy(s=>ScreenPlaces.Differ(s.Screen,screen))?.Links ?? [];

    /// <summary>The links for screens of this shape, to change. Those for other shapes stay as they are.</summary>
    private static List<Link> Edit(Vector2 screen)
    {
        if(Sets.Find(s=>ScreenPlaces.SameShape(s.Screen,screen)) is {} own) return own.Links;
        // The usual screen must not take over what was first done on another one.
        if(Sets.Count==0 && !ScreenPlaces.SameShape(ScreenPlaces.Usual,screen)) Sets.Add(new() { Wide=ScreenPlaces.Usual.X,High=ScreenPlaces.Usual.Y });
        var set=new Set { Wide=screen.X,High=screen.Y,Links=Links(screen).Select(l=>new Link { A=l.A,B=l.B,Side=l.Side,Matched=l.Matched,Offset=l.Offset }).ToList() };
        Sets.Add(set);
        return set.Links;
    }

    private static HashSet<string> Keys(string key,List<Link> links)
    {
        var found=new HashSet<string> { key };
        for(bool more=true;more;)
        {
            more=false;
            foreach(var link in links) if(found.Contains(link.A)!=found.Contains(link.B)) { found.Add(link.A); found.Add(link.B); more=true; }
        }
        return found;
    }

    /// <summary>The window and all that move with it, also those that are hidden for now.</summary>
    private static List<SnapWindow> Group(SnapWindow window)
        =>Keys(window.Key,Links(Screen(window))).Select(Live).OfType<SnapWindow>().ToList();

    internal static bool Grouped(Control panel)=>Of(panel) is {} window && Links(Screen(window)).Exists(l=>l.Has(window.Key));
    internal static bool Together(Control a,Control b)=>Of(a) is {} first && Of(b) is {} second && Group(first).Contains(second);
    /// <summary>The window in the player's hand would snap to another one now.</summary>
    internal static bool WouldSnap=>_landing!=null;
    internal static Rect2? LandingForTest=>_landing?.Area;

    /// <summary>Takes a window out of its group. Its neighbours stay together where they touch each other.</summary>
    private static void Detach(SnapWindow window)
    {
        var links=Edit(Screen(window));
        var near=links.Where(l=>l.Has(window.Key)).Select(l=>l.Other(window.Key)).Select(Live).OfType<SnapWindow>().ToList();
        if(links.RemoveAll(l=>l.Has(window.Key))==0) return;
        foreach(var a in near)
            foreach(var b in near)
                if(a!=b && !Keys(a.Key,links).Contains(b.Key) && Touching(a,b) is {} link) links.Add(link);
        Write();
    }

    private static Link? Touching(SnapWindow a,SnapWindow b)
    {
        var (one,two)=(a.Area,b.Area);
        foreach(var side in new[] { Side.Right,Side.Below })
        {
            var (from,to)=(Along(one,side),Along(two,side));
            if(Math.Abs(Gap(one,two,side)-Free(a,b,side))<1 && Math.Min(from.End,to.End)-Math.Max(from.Start,to.Start)>1)
                return new() { A=a.Key,B=b.Key,Side=side,Matched=Math.Abs(from.Length-to.Length)<1 && Math.Abs(from.Start-to.Start)<1,Offset=to.Start-from.Start };
        }
        return null;
    }

    /// <summary>The window is gone for good, or goes back to where it was in the beginning.</summary>
    internal static void Forget(Control panel)
    {
        if(Of(panel) is {} window && Grouped(panel)) Detach(window);
    }

    /// <summary>Another window lies there from now on, such as the next tab of a chat window.</summary>
    internal static void Replace(Control old,Control by)
    {
        if(Of(old) is not {} from || Of(by) is not {} to) return;
        bool any=false;
        foreach(var link in Sets.SelectMany(s=>s.Links))
        {
            if(link.A==from.Key) (link.A,any)=(to.Key,true);
            if(link.B==from.Key) (link.B,any)=(to.Key,true);
        }
        if(any) Write();
    }

    // ---- Where everything goes ----

    private readonly record struct Span(float Start,float End) { internal float Length=>End-Start; }
    /// <summary>The part of the edge on which windows on this side touch.</summary>
    private static Span Along(Rect2 area,Side side)=>Across(side) ? new(area.Position.X,area.End.X) : new(area.Position.Y,area.End.Y);
    /// <summary>The room between a window and another one on this side of it. Negative where they overlap.</summary>
    private static float Gap(Rect2 of,Rect2 other,Side side)=>side switch
    {
        Side.Right=>other.Position.X-of.End.X, Side.Left=>of.Position.X-other.End.X,
        Side.Below=>other.Position.Y-of.End.Y, _=>of.Position.Y-other.End.Y
    };
    /// <summary>What has to stay free between the two for what hangs outside of them.</summary>
    private static float Free(SnapWindow of,SnapWindow other,Side side)=>side switch
    {
        Side.Below=>of.Outside.Below+other.Outside.Above, Side.Above=>of.Outside.Above+other.Outside.Below, _=>0
    };
    private static Rect2 Whole(SnapWindow window,Rect2 area)=>area.GrowIndividual(0,window.Outside.Above,0,window.Outside.Below);
    private static Rect2 Beside(Rect2 of,Vector2 size,Side side,float offset,float free)=>new(side switch
    {
        Side.Right=>new(of.End.X,of.Position.Y+offset), Side.Left=>new(of.Position.X-size.X,of.Position.Y+offset),
        Side.Below=>new(of.Position.X+offset,of.End.Y+free), _=>new Vector2(of.Position.X+offset,of.Position.Y-size.Y-free)
    },size);

    /// <summary>Puts a group around one of its windows.</summary>
    /// <param name="refit">Windows that were made as long as their neighbour follow its size.</param>
    /// <param name="note">The player did this, so it counts from now on.</param>
    private static void Arrange(SnapWindow start,Rect2 from,bool refit,bool note,bool inside)
    {
        var links=Links(Screen(start));
        var areas=new Dictionary<SnapWindow,Rect2> { [start]=from };
        var next=new Queue<SnapWindow>([start]);
        // How long the edges are that windows of whole slots were given, for those that lie on beside them.
        var given=new Dictionary<SnapWindow,(bool Across,float Length)>();
        bool before=_busy;
        _busy=true;
        try
        {
            while(next.TryDequeue(out var one))
                foreach(var link in links.Where(l=>l.Has(one.Key)))
                {
                    if(Live(link.Other(one.Key)) is not {} other || areas.ContainsKey(other)) continue;
                    bool first=link.A==one.Key;
                    var side=first ? link.Side : Opposite(link.Side);
                    float length=given.TryGetValue(one,out var edge) && edge.Across==Across(side) ? edge.Length : Along(areas[one],side).Length;
                    // Nothing shrinks to a bag only because that ends before the edge it was put against.
                    bool leads=first || !one.Steps;
                    if(refit && link.Matched && leads && other.Steps) given[other]=(Across(side),length);
                    if(refit && link.Matched && leads && Math.Abs(Along(other.Area,side).Length-length)>.1f && other.Locked?.Invoke()!=true && other.FittedOnScreen(Across(side),length)!=null)
                        other.Fit(Across(side),length/other.Factor);
                    areas[other]=Beside(areas[one],other.Area.Size,side,link.Matched ? 0 : first ? link.Offset : -link.Offset,Free(one,other,side));
                    next.Enqueue(other);
                }
            var shift=inside ? Inside(areas.Where(a=>a.Key.Hud || a.Key.Shown).Select(a=>a.Value),Screen(start)) : Vector2.Zero;
            foreach(var (window,area) in areas)
            {
                var at=window.FromScreen(area.Position+shift);
                window.Panel.Position=at;
                if(note) window.Places.MoveTo(at,window.Size);
            }
        }
        finally { _busy=before; }
    }

    /// <summary>Makes a window as long again as the one it was put against, if that is there.</summary>
    internal static void FitAgain(Control panel)
    {
        if(Of(panel) is not {} window) return;
        foreach(var link in Links(Screen(window)).Where(l=>l.Matched && l.B==window.Key))
            if(Live(link.A) is {} other) window.Fit(Across(link.Side),Along(other.Area,link.Side).Length/window.Factor);
        Touch(panel);
    }

    /// <summary>How far these have to move together to be on the screen.</summary>
    private static Vector2 Inside(IEnumerable<Rect2> areas,Vector2 screen)
    {
        var all=areas.ToList();
        if(all.Count==0) return Vector2.Zero;
        var bounds=all.Aggregate((a,b)=>a.Merge(b));
        return (screen-bounds.End).Min(Vector2.Zero).Max(-bounds.Position);
    }

    /// <summary>The window has a new size or place, or shows again. Its group is put in order before the next picture.</summary>
    internal static void Touch(Control panel)
    {
        if(_busy || Of(panel) is not {} window || !Grouped(panel)) return;
        Dirty.Add(window.Key);
        if(_waiting) return;
        _waiting=true;
        Callable.From(Flush).CallDeferred();
    }

    private static void Flush()
    {
        _waiting=false;
        var left=Dirty.Select(Live).OfType<SnapWindow>().ToHashSet();
        Dirty.Clear();
        while(left.Count>0)
        {
            var group=Group(left.First());
            left.ExceptWith(group);
            if(_held is { Alive: true } held && group.Contains(held)) Arrange(held,held.Area,_resizing,_resizing,false);
            else if(Anchor(group) is {} anchor) Arrange(anchor,PlaceOf(anchor),false,false,true);
        }
    }

    /// <summary>Always the same one of a group, and one that is there all the time if possible.</summary>
    private static SnapWindow? Anchor(List<SnapWindow> group)=>group.OrderByDescending(w=>w.Hud).ThenBy(w=>w.Key,StringComparer.Ordinal).FirstOrDefault();
    private static Rect2 PlaceOf(SnapWindow window)=>new(window.ToScreen(window.Places.Position(window.Size)),window.Area.Size);

    /// <summary>The windows of the HUD have another size now, but the others do not.</summary>
    internal static void Refit()
    {
        var left=All.Values.Where(w=>w.Alive && Grouped(w.Panel)).ToHashSet();
        while(left.Count>0)
        {
            var group=Group(left.First());
            left.ExceptWith(group);
            var anchor=Anchor(group)!;
            Arrange(anchor,PlaceOf(anchor),true,true,true);
            foreach(var one in group) one.Save();
        }
    }

    // ---- The player's hand ----

    /// <summary>The player is moving the window there, in units of the screen. Tells where it can go. Only with Ctrl it lets go of its group and looks for an edge.</summary>
    /// <param name="pulled">How far the pointer has come since the button went down.</param>
    internal static Vector2 Carry(Control panel,Vector2 at,bool ctrl,float pulled)
    {
        if(Of(panel) is not {} window) return at;
        (_held,_resizing)=(window,false);
        if(ctrl && pulled>=Pull && Grouped(panel)) Detach(window);
        var group=Group(window);
        var area=window.Area;
        if(group.Exists(w=>w!=window && w.Locked?.Invoke()==true)) { Show(null); return area.Position; }
        var by=at-area.Position;
        var moved=group.Where(w=>w.Hud || w.Shown).Select(w=>new Rect2(w.Area.Position+by,w.Area.Size)).ToList();
        if(group.Count>1) by+=Inside(moved,Screen(window));
        Show(ctrl && group.Count==1 ? Find(window,by) : null);
        return area.Position+by;
    }

    /// <summary>The window is where Carry said, and its group follows.</summary>
    internal static void Carried(Control panel)
    {
        if(Of(panel) is {} window && Grouped(panel)) Arrange(window,window.Area,false,true,false);
    }

    /// <summary>The player is pulling the window to another size.</summary>
    internal static void Resizing(Control panel)
    {
        if(Of(panel) is not {} window) return;
        (_held,_resizing)=(window,true);
        Touch(panel);
    }

    /// <summary>It stays where it is dropped, because Ctrl is not held any more.</summary>
    internal static void Loose()=>Show(null);

    /// <summary>The player has let go of it.</summary>
    internal static void Drop(Control panel)
    {
        var (landing,resized)=(_landing,_resizing);
        Cancel();
        if(Of(panel) is not {} window) return;
        if(landing is { Mover.Alive: true, Target.Alive: true })
        {
            var (mover,target)=(landing.Mover,landing.Target);
            bool wide=Across(landing.Side);
            _busy=true;
            try { if(landing.Matched) mover.Fit(wide,Along(target.Area,landing.Side).Length/mover.Factor); }
            finally { _busy=false; }
            Edit(Screen(target)).Add(new() { A=target.Key,B=mover.Key,Side=landing.Side,Matched=landing.Matched,Offset=landing.Offset });
            Write();
            Arrange(target,target.Area,false,true,true);
        }
        else if(!Grouped(panel)) return;
        else Arrange(window,window.Area,resized,true,true);
        foreach(var one in Group(window)) one.Save();
    }

    /// <summary>The window has a new size or place at once, without a hand on it.</summary>
    internal static void Changed(Control panel)
    {
        if(Of(panel) is not {} window || !Grouped(panel)) return;
        Arrange(window,window.Area,true,true,true);
        foreach(var one in Group(window)) one.Save();
    }

    internal static void Cancel()
    {
        (_held,_resizing)=(null,false);
        Show(null);
    }

    // ---- Which edge ----

    private static Landing? Find(SnapWindow window,Vector2 by)
    {
        var screen=new Rect2(Vector2.Zero,Screen(window)).Grow(.5f);
        var into=window.Into?.Invoke();
        if(into is {} deep && deep.Window.GetGlobalRect().Grow(-Near).HasPoint(deep.Pointer)) return null;
        var shown=All.Values.Where(w=>w.Alive && w.Shown && w.Panel.GetViewport()==window.Panel.GetViewport()).ToList();
        var area=new Rect2(window.Area.Position+by,window.Area.Size);
        Landing? best=null;
        foreach(var target in shown)
        {
            if(target==window || into is {} only && target.Panel!=only.Window) continue;
            var edge=target.Area;
            var others=Group(target).Where(w=>w!=target && w.Shown).Select(w=>Whole(w,w.Area).Grow(-2)).ToList();
            foreach(var side in Enum.GetValues<Side>())
            {
                if(window.Flat && !Across(side)) continue;
                // Anywhere in the room for the effects is as good as right at its end.
                float free=Free(target,window,side),gap=Gap(edge,area,side);
                gap=gap<0 ? -gap : Math.Max(0,gap-free);
                if(gap>Near) continue;
                var (own,its)=(Along(area,side),Along(edge,side));
                float common=Math.Min(own.End,its.End)-Math.Max(own.Start,its.Start),shorter=Math.Min(own.Length,its.Length);
                if(common<Math.Min(Near,shorter/2)) continue;
                // Of two that are as near, the one it is in line with.
                float score=gap-Near*common/shorter+Math.Min(Near,Math.Abs(own.Start-its.Start)/100);
                if(score>=best?.Score) continue;
                foreach(var (matched,offset,size) in Ways(window,side,own,its,area.Size))
                {
                    var there=Beside(edge,size,side,offset,free);
                    if(!screen.Encloses(there) || others.Exists(o=>o.Intersects(Whole(window,there))) || Covered(target,Middle(edge,there,side),shown,window)) continue;
                    best=new(window,target,side,matched,offset,there,score);
                    break;
                }
            }
        }
        return best;
    }

    /// <summary>As long as the edge if the window can be, or else as it is, in line with one end if it is near.</summary>
    private static IEnumerable<(bool Matched,float Offset,Vector2 Size)> Ways(SnapWindow mover,Side side,Span own,Span its,Vector2 size)
    {
        if(Math.Abs(own.Length-its.Length)<.5f) yield return (true,0,size);
        else if(mover.FittedOnScreen(Across(side),its.Length) is {} fitted) yield return (true,0,fitted);
        float first=own.Start-its.Start,last=own.End-its.End;
        yield return (false,Math.Abs(first)<=Near ? 0 : Math.Abs(last)<=Near ? its.Length-own.Length : first,size);
    }

    private static Vector2 Middle(Rect2 edge,Rect2 there,Side side)
    {
        var (a,b)=(Along(edge,side),Along(there,side));
        float middle=(Math.Max(a.Start,b.Start)+Math.Min(a.End,b.End))/2;
        return side switch { Side.Right=>new(edge.End.X,middle), Side.Left=>new(edge.Position.X,middle), Side.Below=>new(middle,edge.End.Y), _=>new(middle,edge.Position.Y) };
    }

    /// <summary>Another window lies over the edge, so the player can't see it.</summary>
    private static bool Covered(SnapWindow target,Vector2 at,List<SnapWindow> shown,SnapWindow window)
    {
        int layer=target.Panel.GetCanvasLayerNode()?.Layer ?? 0;
        return shown.Exists(w=>w!=target && w!=window && (w.Panel.GetCanvasLayerNode()?.Layer ?? 0)>layer && w.Area.Grow(-2).HasPoint(at));
    }

    /// <summary>An outline where the window would go.</summary>
    private static void Show(Landing? landing)
    {
        _landing=landing;
        if(landing==null)
        {
            if(GodotObject.IsInstanceValid(_ghost)) _ghost!.QueueFree();
            _ghost=null;
            return;
        }
        if(!GodotObject.IsInstanceValid(_ghost))
        {
            _ghost=new CanvasLayer { Name="SnapOutline",Layer=39 };
            var frame=new Panel { MouseFilter=Control.MouseFilterEnum.Ignore };
            var look=Folio.Style("d6b36a26",Folio.Gold,6,3);
            frame.AddThemeStyleboxOverride("panel",look);
            _ghost.AddChild(frame);
            landing.Mover.Panel.GetTree().Root.AddChild(_ghost);
        }
        var outline=_ghost!.GetChild<Panel>(0);
        (outline.Position,outline.Size)=(landing.Area.Position,landing.Area.Size);
    }
}
