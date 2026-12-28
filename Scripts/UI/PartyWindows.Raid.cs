using CampCheck.Game.Characters;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>
/// The raid window. Dragging an edge or corner rearranges its groups and the rows inside them,
/// the way a hotbar or bag wraps its slots. Nothing in it is ever scaled.
/// </summary>
internal partial class PartyWindows
{
    private const int CellW=190,CellH=35,Pad=5,Gap=5,Margin=15;
    private const string LayoutKey="RaidList";
    private static readonly string[] Icons=["sword","cross","shield","bow","Face","leaf","Hands","note","sword","book","moon","star","Finger","eye","paw"];
    private static readonly string[] LootNames=["Free for all","Leader assigned","Round robin","Random","Best roll out of"];
    // Groups side by side, and members side by side within a group.
    private static readonly (int Across,int Inner)[] Layouts=
        (from across in new[]{1,2,3,4,6} from inner in new[]{1,2,3,6} select (across,inner)).ToArray();

    private readonly Panel[] _groups=new Panel[PartyRoster.RaidGroups];
    /// <summary>The usual groups are always there. More appear as the raid grows, and its leader sees an empty one to drag members to.</summary>
    private const int UsualGroups=4;
    private int _shown=UsualGroups;
    private readonly List<Control>[] _rows=Enumerable.Range(0,Loose+1).Select(_=>new List<Control>()).ToArray();
    /// <summary>The rows of those without a group come after those of the groups.</summary>
    private const int Loose=PartyRoster.RaidGroups;
    private Panel? _loose;
    private Control _root=null!,_dismiss=null!;
    private Panel _menu=null!;
    private (int Across,int Inner) _layout=(2,1);
    private Vector2 _corner,_direction;
    private ScreenPlaces _raidPlaces=null!;

    private static bool InTest=>FloatingPanel.InTest;
    internal Panel RaidForTest=>_raid;
    internal Panel PartyForTest=>_party;
    internal Panel MenuForTest=>_menu;
    internal IReadOnlyList<PlayerFrame> FramesForTest=>_frames;
    internal (int Across,int Inner) RaidLayout=>_layout;

    private void InitializeRaid(Control root)
    {
        _root=root;
        _raidPlaces=new(root,_raid,ReadRaid(),()=>_raid.Size,true);
        _raid.MouseFilter=Control.MouseFilterEnum.Stop;
        _raid.GuiInput+=e=>RaidContext(e,null);
        new WindowGesture
        {
            Reflow=(corner,direction,start,delta)=>ResizeRaid(corner,direction,start+delta),
            Changed=(pos,_)=>PlaceRaid(pos),
            // The raid leader drags members between groups, so only the space around them moves the window.
            EmptySlot=_=>_roster.RaidLeader!=_roster.Local,
            Clicked=hit=>{
                for(int g=0;g<_rows.Length;g++)
                    for(int i=0;i<_rows[g].Count;i++)
                        if(_rows[g][i]==hit) { _target(g<Loose ? _roster.Groups[g].Members[i] : _roster.Unassigned[i]); return; }
            },
            Finished=()=>{
                if(_direction!=Vector2.Zero)
                {
                    var direction=_direction;
                    _direction=Vector2.Zero;
                    ArrangeRaid();
                    PlaceRaid(_corner-_raid.Size*(-direction).Max(Vector2.Zero));
                }
                SaveRaid();
            }
        }.Bind(_raid);
        root.Resized+=()=>ArrangeRaid();

        var overlay=new CanvasLayer{Layer=28};
        AddChild(overlay);
        _dismiss=new Control{Visible=false,MouseFilter=Control.MouseFilterEnum.Stop};
        overlay.AddChild(_dismiss);
        _dismiss.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _dismiss.GuiInput+=e=>{ if(e is InputEventMouseButton {Pressed:true}) _dismiss.Hide(); };
        _menu=Box(_dismiss,0,0,300,300,"101219","77603a");
        _menu.MouseFilter=Control.MouseFilterEnum.Stop;
        VisibilityChanged+=()=>{ if(!Visible) _dismiss.Hide(); };
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if(!_dismiss.Visible || input is not InputEventKey {Pressed:true,Keycode:Key.Escape}) return;
        _dismiss.Hide();
        GetViewport().SetInputAsHandled();
    }

    private static List<Game.ScreenPlace> ReadRaid()
    {
        var config=new ConfigFile();
        if(!InTest) config.Load(FloatingPanel.FileName);
        // The second is from before screens were noted.
        var at=config.GetValue(LayoutKey,"anchor",new Vector2(.97f,.54f)).AsVector2();
        var saved=config.GetValue(LayoutKey,"layout",new Vector2I(2,1)).AsVector2I();
        return ScreenPlaces.Read(config,LayoutKey) ?? [new() { X=at.X,Y=at.Y,Columns=saved.X,Rows=saved.Y }];
    }

    public void ReadLook()
    {
        _raidPlaces.Replace(ReadRaid());
        ArrangeRaid();
    }

    private void SaveRaid()
    {
        _raidPlaces.Save(LayoutKey);
    }

    private static Vector2 BlockSize(int inner)=>new(inner*CellW+2*Pad,6/inner*CellH+2*Pad);
    private int LooseColumns((int Across,int Inner) l)=>Math.Max(1,(int)(GroupsSize(l).X-2*Pad)/CellW);
    private Vector2 GroupsSize((int Across,int Inner) l)
    {
        int across=Math.Min(l.Across,_shown),down=(_shown+across-1)/across;
        return BlockSize(l.Inner)*new Vector2(across,down)+new Vector2(across-1,down-1)*Gap;
    }

    private Vector2 RaidSize((int Across,int Inner) l)
    {
        var size=GroupsSize(l)+Vector2.One*2*Margin;
        int loose=_roster.Unassigned.Count,columns=LooseColumns(l);
        if(loose>0) size.Y+=Gap+2*Pad+(loose+columns-1)/columns*CellH;
        return size;
    }

    private IEnumerable<(int Across,int Inner)> Fitting()
    {
        var fit=Layouts.Where(l=>l.Across<=_shown && RaidSize(l) is var s && s.X<=_root.Size.X && s.Y<=_root.Size.Y).ToArray();
        return fit.Length>0 ? fit : Layouts;
    }

    private void ArrangeRaid(Vector2 preview=default)
    {
        if(_root.Size.X<1 || _root.Size.Y<1 || _groups[0]==null || !_raid.Visible) return;
        // From the player's choice each time, so that a small screen or a full raid changes it only for as long as it lasts.
        var chosen=(_raidPlaces.Current.Columns,_raidPlaces.Current.Rows);
        _layout=Layouts.Contains(chosen) ? chosen : (2,1);
        if(!Fitting().Contains(_layout)) _layout=Fitting().MinBy(l=>Math.Abs(RaidSize(l).X-RaidSize(_layout).X));
        var (across,inner)=_layout;
        var block=BlockSize(inner);
        for(int g=0;g<_shown;g++)
        {
            _groups[g].Position=new Vector2(Margin,Margin)+(block+Vector2.One*Gap)*new Vector2(g%across,g/across);
            _groups[g].Size=block;
            PlaceRows(_rows[g],inner);
        }
        if(_loose!=null)
        {
            var size=GroupsSize(_layout);
            int columns=LooseColumns(_layout);
            _loose.Position=new(Margin,Margin+size.Y+Gap);
            _loose.Size=new(size.X,2*Pad+(_rows[Loose].Count+columns-1)/columns*CellH);
            PlaceRows(_rows[Loose],columns);
        }
        _raid.Size=WindowGesture.GridSize(_root,RaidSize(_layout).Max(preview));
        _raid.Position=WindowGesture.GridPosition(_root,_raid.Size,_raidPlaces.Position(_raid.Size));
    }

    private static void PlaceRows(List<Control> rows,int columns)
    {
        for(int i=0;i<rows.Count;i++) rows[i].Position=new(Pad+i%columns*CellW+1,Pad+i/columns*CellH+1);
    }

    private void PlaceRaid(Vector2 pos)
    {
        _raidPlaces.MoveTo(pos,_raid.Size);
        ArrangeRaid();
    }

    private void ResizeRaid(Vector2 corner,Vector2 direction,Vector2 desired)
    {
        var step=UiEditController.GridStep;
        var room=new Vector2(direction.X<0 ? corner.X : _root.Size.X-corner.X,direction.Y<0 ? corner.Y : _root.Size.Y-corner.Y);
        var size=WindowGesture.GridSize(_root,desired.Min((room/step).Floor()*step).Max(BlockSize(1)));
        (_corner,_direction)=(corner,direction);
        // The nearest arrangement along the dragged sides. One that sticks out past the pointer counts as farther off.
        float Miss(float wanted,float actual)=>actual>wanted ? (actual-wanted)*3 : wanted-actual;
        _layout=Fitting().OrderBy(l=>{
            var s=RaidSize(l);
            return (direction.X==0 ? 0 : Miss(size.X,s.X))+(direction.Y==0 ? 0 : Miss(size.Y,s.Y));
        }).ThenBy(l=>RaidSize(l).X*RaidSize(l).Y).First();
        var place=_raidPlaces.Edit();
        (place.Columns,place.Rows)=_layout;
        // Only the live preview may extend beyond the groups.
        ArrangeRaid(new Vector2(direction.X==0 ? 0 : size.X,direction.Y==0 ? 0 : size.Y));
        _raid.Position=WindowGesture.GridPosition(_root,_raid.Size,corner-_raid.Size*(-direction).Max(Vector2.Zero));
        _raidPlaces.MoveTo(_raid.Position,_raid.Size);
    }

    private void BuildRaid()
    {
        foreach(var rows in _rows) rows.Clear();
        int used=Array.FindLastIndex(_roster.Groups,g=>g.Members.Count>0)+1;
        if(_roster.RaidLeader==_roster.Local && _roster.Groups.Take(used).All(g=>g.Members.Count>0)) used++;
        _shown=Math.Clamp(used,UsualGroups,_groups.Length);
        for(int g=0;g<_shown;g++)
        {
            int index=g;
            var panel=_groups[g]=Box(_raid,0,0,CellW,CellH,"0a0c12","2f291f",8);
            panel.MouseFilter=Control.MouseFilterEnum.Stop;
            panel.GuiInput+=e=>RaidContext(e,null);
            Drag(panel,null,index);
            foreach(var member in _roster.Groups[g].Members) _rows[g].Add(RaidRow(panel,member,index));
        }
        _loose=null;
        if(_roster.Unassigned.Count>0)
        {
            _loose=Box(_raid,0,0,CellW,CellH,"00000000","6b3f33",8);
            _loose.MouseFilter=Control.MouseFilterEnum.Stop;
            _loose.TooltipText="Not in a group";
            _loose.GuiInput+=e=>RaidContext(e,null);
            foreach(var member in _roster.Unassigned) _rows[Loose].Add(RaidRow(_loose,member,-1));
        }
        ArrangeRaid();
    }

    private Control RaidRow(Control panel,CharacterState member,int group)
    {
        const int left=28,width=CellW-2-left-7;
        var row=Btn(panel,"",0,0,CellW-2,CellH-2,()=>_target(member));
        row.AddThemeStyleboxOverride("normal",Style("14151b","302b25",6,1));
        row.AddThemeStyleboxOverride("hover",Style("272421","977a43",6,1));
        bool leader=_roster.Of(member)?.Leader==member;
        Icon(row,Icons[Array.IndexOf(Enum.GetValues<ClassId>(),member.Class)],5,7,18,leader?4:1);
        var name=Txt(row,"",left,0,width,20,14,leader?Gold:White,bold:true);
        var hp=Box(row,left,21,width,5,"b84544","b84544",2);
        var mana=Box(row,left,28,width,3,"427ebf","427ebf",1);
        _refresh.Add(()=>{
            name.Text=$"{(_roster.RaidLeader==member?"◆ ":"")}{(leader?"★ ":"")}{member.Name}  ·  {member.Level}";
            hp.Size=new((float)width*Math.Clamp(member.Hp,0,member.MaxHp)/Math.Max(1,member.MaxHp),5);
            mana.Size=new((float)width*Math.Clamp(member.Mana,0,member.MaxMana)/Math.Max(1,member.MaxMana),3);
            hp.Visible=hp.Size.X>=1;
            mana.Visible=mana.Size.X>=1;
            row.TooltipText=$"{member.Name}   ·   {member.Level} {member.ClassName}\nHP {member.Hp}/{member.MaxHp}   ·   Mana {member.Mana}/{member.MaxMana}";
        });
        row.GuiInput+=e=>RaidContext(e,member);
        Drag(row,member,group);
        return row;
    }

    private void RaidContext(InputEvent e,CharacterState? member)
    {
        if(e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right} click) return;
        OpenRaidMenu(click.GlobalPosition,member);
        GetViewport().SetInputAsHandled();
    }

    private void OpenRaidMenu(Vector2 at,CharacterState? member)
    {
        Clear(_menu);
        var me=_roster.Local;
        bool leads=_roster.RaidLeader==me;
        int y=10;
        void Add(string label,Action action,bool marked=false)
        {
            Btn(_menu,label,12,y,276,42,()=>{ _dismiss.Hide(); action(); },marked,19);
            y+=47;
        }
        void Title(string text) { Section(_menu,text,16,y,268); y+=40; }
        if(member!=null && member!=me && MemberActions(member) is {Count:>0} actions)
        {
            Title(member.Name);
            foreach(var (label,action) in actions) Add(label,action);
            y+=4;
        }
        Title($"Raid  {_roster.Raiders.Count()}/{PartyRoster.MostRaiders}");
        if(leads)
        {
            Txt(_menu,"Loot rule",18,y,264,30,18,Muted);
            y+=33;
            for(int i=0;i<LootNames.Length;i++)
            {
                var mode=(RaidLoot)i;
                Add(LootNames[i]+(mode==RaidLoot.Roll?$" {_roster.Dice}":""),()=>{
                    _roster.SetLoot(me,mode,_roster.Dice);
                    // Reopen once the window is rebuilt, to set the highest roll.
                    if(mode==RaidLoot.Roll) Callable.From(()=>{ if(_dirty) Build(); if(_raid.Visible) OpenRaidMenu(at,member); }).CallDeferred();
                },_roster.Mode==mode);
            }
            if(_roster.Mode==RaidLoot.Roll)
            {
                Txt(_menu,"Highest roll",18,y,120,42,18,Muted);
                var dice=At(_menu,new SpinBox{MinValue=2,MaxValue=1000000,Value=_roster.Dice},142,y,146,42);
                dice.ValueChanged+=v=>_roster.SetDice(me,(int)v);
                y+=47;
            }
            y+=4;
        }
        else
        {
            Txt(_menu,"Loot rule: "+LootNames[(int)_roster.Mode]+(_roster.Mode==RaidLoot.Roll?$" {_roster.Dice}":""),18,y,264,30,18,Muted);
            y+=36;
        }
        Add("Leave raid",()=>_roster.Leave(me));
        if(leads) Add("Disband raid",()=>_roster.DisbandRaid(me));
        _menu.Size=new(300,y+7);
        _menu.Position=at.Clamp(Vector2.Zero,(_dismiss.Size-_menu.Size).Max(Vector2.Zero));
        _dismiss.Show();
    }

    private void Drag(Control row,CharacterState? member,int group)
    {
        if(_roster.RaidLeader!=_roster.Local) return;
        string key="raid:"+Guid.NewGuid().ToString("N");
        if(member!=null) _drag[key]=member;
        row.SetDragForwarding(Callable.From<Vector2,Variant>(_=>{
            if(member==null) return default;
            row.SetDragPreview(new Label{Text=member.Name});
            return key;
        }),Callable.From<Vector2,Variant,bool>((_,v)=>group>=0 && v.VariantType==Variant.Type.String && _drag.ContainsKey(v.AsString())),
        Callable.From<Vector2,Variant>((_,v)=>{
            if(_drag.TryGetValue(v.AsString(),out var source)) _roster.Move(_roster.Local,source,group,member);
        }));
    }
}
