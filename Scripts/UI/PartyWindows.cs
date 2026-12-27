using CampCheck.Game.Characters;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal partial class PartyWindows : CanvasLayer
{
    private readonly PartyRoster _roster;
    private readonly string? _assets;
    private readonly Action<CharacterState> _target;
    private readonly Panel _party,_raid;
    private readonly PopupMenu _menu=new();
    private readonly List<Action> _actions=[];
    private readonly List<Action> _refresh=[];
    private readonly Dictionary<string,CharacterState> _drag=[];
    private double _elapsed;
    private bool _dirty=true;
    private static readonly string[] Icons=["sword","cross","shield","bow","Face","leaf","Hands","note","sword","book","moon","star","Finger","eye"];

    internal PartyWindows(PartyRoster roster,string? assets,Action<CharacterState> target)
    {
        _roster=roster;
        _assets=assets;
        _target=target;
        Layer=9;
        var root=Root(this,"PartyWindows");
        _party=Box(root,0,0,520,200,"101219ce","78613b");
        _raid=Box(root,0,0,914,1100,"101219ed","78613b");
        _party.Hide();
        _raid.Hide();
        _=new FloatingPanel(root,_party,"GroupList",.68f,new(.03f,.35f),false);
        _=new FloatingPanel(root,_raid,"RaidList",.62f,new(.97f,.35f),false);
        AddChild(_menu);
        _menu.IdPressed+=i=>{if(i>=0 && i<_actions.Count) _actions[(int)i]();};
        roster.Changed+=()=>_dirty=true;
    }

    internal List<(string,Action)> MemberActions(CharacterState member)
    {
        var me=_roster.Local;
        List<(string,Action)> actions=[];
        if(_roster.RaidLeader==me && _roster.InRaid(member))
        {
            if(_roster.Of(member) is {} group && group.Leader!=member)
                actions.Add(("Make group leader",()=>_roster.Promote(me,member)));
            if(member!=me) actions.Add(("Remove from raid",()=>_roster.RaidKick(me,member)));
        }
        if(_roster.Own?.Leader==me && member!=me && _roster.Of(member)==_roster.Own)
            actions.Add(("Remove from group",()=>_roster.Kick(me,member)));
        return actions;
    }

    public override void _Process(double delta)
    {
        _elapsed+=delta;
        if(!_dirty && _elapsed<.15) return;
        _elapsed=0;
        if(_dirty) Build();
        foreach(var refresh in _refresh) refresh();
    }

    private void Build()
    {
        _dirty=false;
        _menu.Hide();
        _refresh.Clear();
        _drag.Clear();
        // Keep the floating panel gesture nodes while rebuilding the roster.
        foreach(var p in new[]{_party,_raid})
            foreach(var child in p.GetChildren().OfType<Control>().ToArray())
            {
                p.RemoveChild(child);
                child.QueueFree();
            }
        _party.Visible=_roster.Own!=null;
        _raid.Visible=_roster.RaidLeader!=null;
        if(_roster.Own is {} party)
        {
            Txt(_party,$"G R O U P    {party.Members.Count}/6",18,4,300,44,22,Gold,true);
            Btn(_party,"Leave",386,6,116,38,()=>_roster.Remove(_roster.Local),size:19);
            var frames=new List<PlayerFrame>();
            foreach(var member in party.Members)
            {
                var frame=At(_party,new PlayerFrame("party_"+frames.Count),12,50+frames.Count*156,496,112);
                frames.Add(frame);
                frame.Actions=()=>MemberActions(member);
                frame.GuiInput+=e=>{if(e is InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Left}) _target(member);};
                _refresh.Add(()=>frame.ShowUnit($"{(party.Leader==member?"★ ":"")}{member.Name}   ·   {member.Level} {member.ClassName}",
                    member.Hp,member.MaxHp,effects:member.ActiveEffects,player:member,assets:_assets));
            }
            _refresh.Add(()=>{
                float top=50;
                foreach(var frame in frames)
                {
                    top+=frame.SpaceAbove;
                    frame.Position=new(12,top);
                    top+=frame.Size.Y+frame.SpaceBelow+8;
                }
                _party.Size=new(520,top+6);
            });
        }
        if(!_raid.Visible) return;
        var me=_roster.Local;
        Txt(_raid,$"R A I D   {_roster.Raiders.Count()}/24",20,6,264,60,27,Gold,true);
        var mode=At(_raid,new OptionButton(),296,12,292,50);
        Field(mode,21);
        foreach(string label in new[]{"Free for all","Leader assigned","Round robin","Random","Best roll out of"}) mode.AddItem(label);
        mode.Select((int)_roster.Mode);
        mode.Disabled=me!=_roster.RaidLeader;
        var dice=At(_raid,new SpinBox{MinValue=2,MaxValue=1000000,Value=_roster.Dice,Editable=!mode.Disabled},598,12,142,50);
        dice.Visible=_roster.Mode==RaidLoot.Roll;
        mode.ItemSelected+=i=>_roster.SetLoot(me,(RaidLoot)i,_roster.Dice);
        dice.ValueChanged+=v=>{if(!mode.Disabled) _roster.SetDice(me,(int)v);};
        Btn(_raid,"Disband",756,12,138,50,()=>_roster.DisbandRaid(me),size:21).Disabled=mode.Disabled;
        for(int i=0;i<4;i++)
        {
            var g=_roster.Groups[i];
            var panel=Box(_raid,16+i%2*446,78+i/2*498,436,486);
            panel.MouseFilter=Control.MouseFilterEnum.Stop;
            Txt(panel,$"GROUP {i+1}     {g.Members.Count}/6",14,4,394,42,21,Gold,bold:true,space:2);
            Drag(panel,null,i);
            for(int j=0;j<g.Members.Count;j++) RaidRow(panel,g.Members[j],i,48+j*72);
        }
        int extra=_roster.Unassigned.Count;
        if(extra>0)
        {
            Txt(_raid,"UNGROUPED",22,1070,400,44,21,Gold,bold:true);
            Scroll(_raid,18,1114,876,Math.Min(216,extra*76),out var list);
            for(int j=0;j<extra;j++)
            {
                var holder=new Control{CustomMinimumSize=new(438,68)};
                list.AddChild(holder);
                RaidRow(holder,_roster.Unassigned[j],-1,0);
            }
        }
        _raid.Size=new(914,extra==0?1080:1138+Math.Min(216,extra*76));
    }

    private void RaidRow(Control panel,CharacterState member,int group,int y)
    {
        var row=Btn(panel,"",10,y,416,66,()=>_target(member));
        bool leader=_roster.Of(member)?.Leader==member;
        Icon(row,Icons[Array.IndexOf(Enum.GetValues<ClassId>(),member.Class)],6,6,54,leader?4:1);
        var name=Txt(row,"",72,0,334,32,22,leader?Gold:White,true);
        var hp=Box(row,74,34,330,10,"b84544","b84544",4);
        var mana=Box(row,74,49,330,10,"427ebf","427ebf",4);
        _refresh.Add(()=>{
            name.Text=$"{(_roster.RaidLeader==member?"◆ ":"")}{(leader?"★ ":"")}{member.Name}   ·   {member.Level}";
            hp.Size=new(330f*member.Hp/Math.Max(1,member.MaxHp),10);
            mana.Size=new(330f*member.Mana/Math.Max(1,member.MaxMana),10);
            row.TooltipText=$"{member.ClassName}   ·   HP {member.Hp}/{member.MaxHp}   ·   Mana {member.Mana}/{member.MaxMana}";
        });
        row.GuiInput+=e=>{
            if(e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right} click) return;
            _actions.Clear();
            _menu.Clear();
            foreach(var (label,action) in MemberActions(member))
            {
                _menu.AddItem(label,_actions.Count);
                _actions.Add(action);
            }
            if(_actions.Count>0) { _menu.ResetSize(); _menu.Popup(new Rect2I((Vector2I)click.GlobalPosition,Vector2I.Zero)); }
        };
        Drag(row,member,group);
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
