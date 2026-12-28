using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck;

public partial class GameplaySession
{
    internal PartyRoster Parties {get;private set;}=null!;
    private PartyWindows _partyUi=null!;
    internal InvitePrompt Invitation {get;}=new();
    internal PlayerFrame TargetFrameForTest=>(PlayerFrame)_world.Hud.TargetPanel;
    private (CharacterState From,bool Raid)? _offer;

    internal static bool InChatRange(ChatKind channel,float meters)=>meters<=(channel==ChatKind.Say?30f:20f);
    private void Nearby(SpawnedNpc source,ChatKind channel,string message)
    {
        if(IsServer) { Ear?.Told(At(source),channel,message); return; }
        var here=_world.Player?.GlobalPosition??new Vector3(Combat.PlayerX,Combat.PlayerY,Combat.PlayerZ);
        if(InChatRange(channel,At(source).DistanceTo(here))) Say(channel,message);
    }

    private void InitializeParties()
    {
        Parties=new PartyRoster(Character);
        Loot.Roster=Parties;
        Combat.IsAlly=engine=>Parties.Allied(engine.Player);
        Combat.Sharers=()=>Parties.InRaid(Character) ? Parties.Raiders.Count() : Parties.Own?.Members.Count??1;
        Combat.Group=()=>GroupOf(Character);
        Combat.Everyone=()=>_bots.Select(b=>b.Engine).Concat(_peers.Values.Select(p=>p.Engine));
        Combat.OtherHit+=ShowOtherHit;
        Combat.AllyReached+=ShowAlly;
        Combat.AllyReached+=NoteSacrifice;
        Loot.Wallet=c=>_bots.FirstOrDefault(b=>b.State==c)?.Engine;
        Parties.Notice+=s=>Say(ChatKind.System,s);
        _partyUi=new PartyWindows(Parties,_world.AssetsRoot,member=>{
            if(member==Character) SelectTarget(null,self:true);
            else if(_bots.FirstOrDefault(b=>b.State==member) is {} bot) SelectTarget(bot.Actor);
            else if(PeerOf(member) is {} peer) SelectTarget(peer.Actor);
        });
        AddChild(_partyUi);
        AddChild(Invitation);
        Invitation.Answered+=AnswerInvitation;
        Parties.Changed+=()=>{
            _bandsChanged=true;
            if(!Parties.InRaid(Character)) Loot.EndRaid();
            CheckInvitation();
            if(LootPanel is {Visible:true}) LootPanel.RefreshList();
        };
        if(_world.Hud.TargetPanel is PlayerFrame frame)
            frame.Actions=()=>ActionsFor(TargetingSelf ? Character : _bots.FirstOrDefault(b=>b.Actor==Target)?.State??PersonAt(Target));
        Escape.VisibilityChanged+=()=>_partyUi.Visible=!Escape.Visible;
    }

    private List<(string,Action)> ActionsFor(CharacterState? member)
    {
        List<(string,Action)> rows=[];
        if(member==null) return rows;
        if(member==Character) return _partyUi.MemberActions(member);
        if(PeerOf(member) is {Look.Keeper:""} peer) { if(peer.Actor.Trades) rows.Add(("See their goods",()=>Browse(peer.Actor))); rows.Add(("Trade",()=>TradeWith(peer.Actor))); rows.Add(("Duel",()=>DuelWith(peer.Actor))); rows.AddRange(GuildActions(peer)); }
        rows.AddRange(SocialActions(member));
        if(Parties.Of(member)==null && (Parties.Own==null || Parties.Own.Leader==Character) &&
            (!Parties.InRaid(member) || Parties.InRaid(Character)))
            rows.Add(("Invite to group",()=>Parties.Invite(Character,member)));
        if(!Parties.InRaid(member) && (Parties.RaidLeader==null || Parties.RaidLeader==Character))
            rows.Add(("Invite to raid",()=>Parties.RaidInvite(Character,member)));
        rows.AddRange(_partyUi.MemberActions(member));
        return rows;
    }

    private CharacterState? Member(string name)
    {
        if(name.Length==0) return _bots.FirstOrDefault(b=>b.Actor==Target)?.State??PersonAt(Target);
        if(name.Equals("self",StringComparison.OrdinalIgnoreCase)) return Character;
        return _bots.FirstOrDefault(b=>b.State.Name.Equals(name,StringComparison.OrdinalIgnoreCase) ||
            b.Actor.Name.Equals(name,StringComparison.OrdinalIgnoreCase))?.State??
            _persons.Values.FirstOrDefault(p=>p.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
    }

    private void FormBotGroup(string arg)
    {
        var names=arg.Split([' ',','],StringSplitOptions.RemoveEmptyEntries);
        var members=names.Select(Member).OfType<CharacterState>().Distinct().ToArray();
        if(members.Length!=names.Length || members.Length is <1 or >6 ||
            members.Any(c=>c==Character || Parties.Of(c)!=null || Parties.InRaid(c)))
        { Say(ChatKind.System,"Use /bot group Kessa Orlen with up to six different ungrouped bots."); return; }
        Parties.CreateGroup(members[0]);
        foreach(var m in members.Skip(1)) Parties.Invite(members[0],m);
    }

    private void PartyCommand(string cmd,string arg)
    {
        switch(cmd)
        {
            case "/groupcreate": Parties.CreateGroup(Character); return;
            case "/raidcreate": Parties.CreateRaid(Character); return;
            case "/raiddisband": Parties.DisbandRaid(Character); return;
            case "/leave": Parties.Leave(Character); return;
            case "/raidloot":
                var fields=arg.Split(' ',StringSplitOptions.RemoveEmptyEntries);
                if(fields.Length>0 && Enum.TryParse<RaidLoot>(fields[0],true,out var mode) && Enum.IsDefined(mode)
                    && fields.Length<=2 && (fields.Length==1 || int.TryParse(fields[1],out _)))
                    Parties.SetLoot(Character,mode,fields.Length==1?100:int.Parse(fields[1]));
                else Say(ChatKind.System,"/raidloot free | leader | roundrobin | random | roll 100");
                return;
        }
        if(Online!=null && arg.Length>0 && !arg.Equals("self",StringComparison.OrdinalIgnoreCase))
        {
            // They may be in any zone, so the server looks for them.
            AskParty(cmd switch {"/invite"=>PartyAct.Invite,"/kick"=>PartyAct.Kick,"/raidinvite"=>PartyAct.RaidInvite,"/raidkick"=>PartyAct.RaidKick,_=>PartyAct.Promote},arg);
            return;
        }
        if(Member(arg) is not {} m) { Say(ChatKind.System,"Target a player or give their name."); return; }
        switch(cmd)
        {
            case "/invite": Parties.Invite(Character,m); break;
            case "/kick": Parties.Kick(Character,m); break;
            case "/raidinvite": Parties.RaidInvite(Character,m); break;
            case "/raidkick": Parties.RaidKick(Character,m); break;
            case "/groupleader": Parties.Promote(Character,m); break;
        }
    }
}
