using CampCheck.Game.Characters;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

internal partial class PartyWindows : CanvasLayer, ILook
{
    private readonly PartyRoster _roster;
    private readonly string? _assets;
    private readonly Action<CharacterState> _target;
    private readonly Panel _party,_raid;
    private readonly List<Action> _refresh=[];
    private readonly List<PlayerFrame> _frames=[];
    private const int FramePitch=112+PlayerFrame.EffectRoom;
    private readonly Dictionary<string,CharacterState> _drag=[];
    /// <summary>The zone of somebody who is in another one. It takes the place of their level and class.</summary>
    internal Func<CharacterState,string?> Whereabouts=_=>null;
    private double _elapsed;
    private bool _dirty=true;

    internal PartyWindows(PartyRoster roster,string? assets,Action<CharacterState> target)
    {
        _roster=roster;
        _assets=assets;
        _target=target;
        Layer=9;
        var root=Root(this,"PartyWindows");
        _party=Box(root,0,0,520,200,"101219ce","78613b");
        _raid=Box(root,0,0,425,465,"101219ed","78613b",12);
        _party.Hide();
        _raid.Hide();
        _=new FloatingPanel(root,_party,"GroupList",.68f,new(.03f,.35f),false,hit=>{
            int i=_frames.FindIndex(f=>f==hit || f.IsAncestorOf(hit));
            if(i>=0 && i<_roster.Own?.Members.Count) _target(_roster.Own.Members[i]);
        });
        InitializeRaid(root);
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
        if(member==me && (_roster.Own!=null || _roster.InRaid(me)))
            actions.Add((_roster.InRaid(me)?"Leave raid":"Leave group",()=>_roster.Leave(me)));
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
        _dismiss.Hide();
        _frames.Clear();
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
        _raid.Visible=_roster.InRaid(_roster.Local);
        if(_roster.Own is {} party)
        {
            foreach(var member in party.Members)
            {
                var frame=At(_party,new PlayerFrame("party_"+_frames.Count),8,0,504,112);
                _frames.Add(frame);
                frame.Actions=()=>MemberActions(member);
                _refresh.Add(()=>frame.ShowUnit($"{(party.Leader==member?"★ ":"")}{member.Name}   ·   {Whereabouts(member)??$"{member.Level} {member.ClassName}"}",
                    member.Hp,member.MaxHp,effects:member.ActiveEffects,player:member,assets:_assets));
            }
            _refresh.Add(()=>{
                // Every member keeps the same height, with or without effects.
                for(int i=0;i<_frames.Count;i++) _frames[i].Position=new(8,4+i*FramePitch+_frames[i].SpaceAbove);
            });
            _party.Size=new(520,8+party.Members.Count*FramePitch);
        }
        if(_raid.Visible) BuildRaid();
    }
}
