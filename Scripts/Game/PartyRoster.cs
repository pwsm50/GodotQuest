using CampCheck.Game.Characters;
using CampCheck.Net;

namespace CampCheck;

internal enum RaidLoot { Free, Leader, RoundRobin, Random, Roll, Dkp }

internal sealed class Party
{
    internal readonly List<CharacterState> Members=[];
    internal CharacterState? Leader=>Members.FirstOrDefault();
}

// Membership uses character identity, never a display name or the order of UI rows.
internal sealed class PartyRoster(CharacterState local)
{
    private readonly List<Party> _parties=[];
    internal const int GroupSize=6,RaidGroups=4;
    /// <summary>Four full groups. Every raid boss is tuned for that many players at most.</summary>
    internal const int MostRaiders=RaidGroups*GroupSize;
    internal readonly Party[] Groups=Enumerable.Range(0,RaidGroups).Select(_=>new Party()).ToArray();
    internal CharacterState? RaidLeader {get;private set;}
    internal CharacterState Local=>local;
    internal Party? Own=>Of(local);
    internal Party? Of(CharacterState member)=>_parties.FirstOrDefault(g=>g.Members.Contains(member));
    internal readonly List<CharacterState> Unassigned=[];
    internal bool InRaid(CharacterState member)=>RaidLeader!=null && (Unassigned.Contains(member) || Of(member) is {} g && Groups.Contains(g));
    internal bool Allied(CharacterState member)=>Own!=null && Of(member)==Own || InRaid(local) && InRaid(member);
    internal IEnumerable<CharacterState> Raiders=>Groups.SelectMany(g=>g.Members).Concat(Unassigned);
    internal RaidLoot Mode {get;private set;}
    internal int Dice {get;private set;}=100;
    private int _next;
    internal event Action? Changed;
    internal event Action<string>? Notice;
    /// <summary>On a server: asks it instead, for whoever wants it. The answer comes through <see cref="Mirror"/>.</summary>
    internal Func<PartyAct,CharacterState,CharacterState?,string,int,bool>? Far;

    /// <summary>Takes over what the server says about the player's own group and raid, and the groups of their test players.</summary>
    internal void Mirror(List<CharacterState> own,List<List<CharacterState>> others,List<List<CharacterState>>? raid,List<CharacterState> loose,CharacterState? leader,RaidLoot mode,int dice)
    {
        _parties.Clear();
        Unassigned.Clear();
        Party Make(List<CharacterState> members)
        {
            var g=new Party();
            g.Members.AddRange(members);
            if(members.Count>0) _parties.Add(g);
            return g;
        }
        Make(own);
        foreach(var group in others) Make(group);
        for(int i=0;i<Groups.Length;i++) Groups[i]=raid==null ? new() : Make(raid[i]);
        Unassigned.AddRange(loose);
        (RaidLeader,Mode,Dice)=(raid==null ? null : leader,mode,dice);
        Changed?.Invoke();
    }

    /// <summary>For a server with several raids: the raid and its groups leave this roster for one of their own.</summary>
    internal PartyRoster SplitRaid()
    {
        var raid=new PartyRoster(local) { RaidLeader=RaidLeader,Mode=Mode,Dice=Dice,_next=_next };
        for(int i=0;i<Groups.Length;i++) (raid.Groups[i],Groups[i])=(Groups[i],new());
        raid.Unassigned.AddRange(Unassigned);
        raid._parties.AddRange(_parties.Where(raid.Groups.Contains));
        _parties.RemoveAll(raid.Groups.Contains);
        Unassigned.Clear();
        (RaidLeader,Mode)=(null,RaidLoot.Free);
        return raid;
    }

    /// <summary>Takes the group of this member over from another roster.</summary>
    internal void Take(PartyRoster from,CharacterState member)
    {
        if(from.Of(member) is not {} group || !from._parties.Remove(group)) return;
        _parties.Add(group);
    }

    /// <summary>Takes over every group that is in no raid there.</summary>
    internal void TakeLoose(PartyRoster from)
    {
        var loose=from._parties.Where(g=>from.RaidLeader==null || !from.Groups.Contains(g)).ToList();
        from._parties.RemoveAll(loose.Contains);
        _parties.AddRange(loose);
    }

    /// <summary>Holds back the notices while a whole group or raid is put together or dismissed.</summary>
    internal bool Quiet;
    private void Tell(string message) { if(!Quiet) Notice?.Invoke(message); }
    private bool Fail(string reason) { Notice?.Invoke(reason); return false; }
    private bool Done(string message) { Tell(message); Changed?.Invoke(); return true; }

    private Party Start(CharacterState leader)
    {
        var g=new Party();
        g.Members.Add(leader);
        _parties.Add(g);
        return g;
    }

    internal bool CreateGroup(CharacterState leader)
    {
        if(Far!=null) return Far(PartyAct.CreateGroup,leader,null,"",0);
        if(Of(leader)!=null || InRaid(leader)) return Fail("Already grouped.");
        Start(leader);
        return Done($"{leader.Name} formed a group.");
    }

    internal bool Invite(CharacterState sender,CharacterState member)
    {
        if(Far!=null) return Far(PartyAct.Invite,sender,member,"",0);
        if(sender==member || Of(member)!=null) return Fail("That player is already grouped or is you.");
        if(Unassigned.Contains(sender) || InRaid(member) && !InRaid(sender)) return Fail("Cannot invite across raids.");
        if(InRaid(sender) && !InRaid(member))
        {
            if(Raiders.Count()>=MostRaiders) return Fail("The raid is full.");
        }
        var group=Of(sender)??Start(sender);
        if(group.Leader!=sender) return Fail("Only your group leader can invite.");
        if(group.Members.Count>=6) return Fail("Your group is full.");
        Unassigned.Remove(member);
        group.Members.Add(member);
        return Done($"{member.Name} accepted {sender.Name}'s group invitation.");
    }

    internal bool Kick(CharacterState sender,CharacterState member)
    {
        if(Far!=null) return Far(PartyAct.Kick,sender,member,"",0);
        var group=Of(sender);
        if(group==null || group.Leader!=sender || Of(member)!=group || member==sender)
            return Fail("Only a group leader can remove another member of their own group.");
        if(InRaid(member))
        {
            group.Members.Remove(member);
            Unassigned.Add(member);
            return Done($"{member.Name} left the group and remains in the raid.");
        }
        return Leave(member);
    }

    internal bool CreateRaid(CharacterState sender)
    {
        if(Far!=null) return Far(PartyAct.CreateRaid,sender,null,"",0);
        if(RaidLeader!=null) return Fail("A raid already exists.");
        var group=Of(sender)??Start(sender);
        RaidLeader=sender;
        Groups[0]=group;
        Mode=RaidLoot.Free;
        _next=0;
        return Done($"{sender.Name} formed a raid.");
    }

    internal bool RaidInvite(CharacterState sender,CharacterState member)
    {
        if(Far!=null) return Far(PartyAct.RaidInvite,sender,member,"",0);
        if(sender==member || InRaid(member)) return Fail("That player is already in the raid or is you.");
        if(RaidLeader==null && Of(sender)!=null && Of(sender)==Of(member)) return CreateRaid(sender);
        if(RaidLeader==null) CreateRaid(sender);
        if(sender!=RaidLeader) return Fail("Only the raid leader can invite to the raid.");
        var party=Of(member);
        if(Raiders.Count()+(party?.Members.Count??1)>MostRaiders) return Fail($"The raid cannot exceed {MostRaiders} members.");
        int i=party==null ? Array.FindIndex(Groups,g=>g.Members.Count<6) :
            Array.FindIndex(Groups,g=>g.Members.Count==0);
        if(i<0 && party!=null) i=Array.FindIndex(Groups,g=>g.Members.Count+party.Members.Count<=6);
        if(i<0) return Fail("No group has room for that invitation.");
        var dest=Groups[i];
        var receiver=party?.Leader??member;
        if(party!=null && dest.Members.Count==0) Groups[i]=party;
        else
        {
            if(dest.Members.Count==0) _parties.Add(dest);
            if(party==null) dest.Members.Add(member);
            else { dest.Members.AddRange(party.Members); _parties.Remove(party); }
        }
        return Done($"{receiver.Name} accepted the raid invitation for {party?.Members.Count??1} player(s). Group {i+1}.");
    }

    internal bool Promote(CharacterState sender,CharacterState member)
    {
        if(Far!=null) return Far(PartyAct.Promote,sender,member,"",0);
        if(sender!=RaidLeader || !InRaid(member) || Of(member)==null) return Fail("Select a grouped raider as raid leader.");
        var group=Of(member)!;
        group.Members.Remove(member);
        group.Members.Insert(0,member);
        return Done($"{member.Name} is now group leader.");
    }

    internal bool Move(CharacterState sender,CharacterState member,int index,CharacterState? swap=null)
    {
        if(Far!=null) return Far(PartyAct.Move,sender,member,swap?.Name??"",index);
        if(sender!=RaidLeader || !InRaid(member) || index is <0 or >=RaidGroups) return Fail("Invalid raid move.");
        var src=Of(member);
        var dest=Groups[index];
        if(src==dest) return false;
        if(dest.Members.Count>=6)
        {
            if(swap==null || !dest.Members.Contains(swap)) return Fail("Drop onto a member to swap with a full group.");
            dest.Members.Remove(swap);
            if(src==null) Unassigned.Add(swap); else src.Members.Add(swap);
        }
        if(dest.Members.Count==0) _parties.Add(dest);
        if(src==null) Unassigned.Remove(member); else src.Members.Remove(member);
        dest.Members.Add(member);
        if(src?.Members.Count==0) _parties.Remove(src);
        return Done($"{member.Name} moved to group {index+1}.");
    }

    internal bool RaidKick(CharacterState sender,CharacterState member)
    {
        if(Far!=null) return Far(PartyAct.RaidKick,sender,member,"",0);
        if(sender!=RaidLeader || member==sender || !InRaid(member)) return Fail("Only the raid leader can remove another raider.");
        return Leave(member);
    }

    /// <summary>
    /// Leaves the group, and the raid with it. The next member in line takes over a lead that falls free.
    /// A group or raid of one ends.
    /// </summary>
    internal bool Leave(CharacterState member)
    {
        if(Far!=null) return Far(PartyAct.Leave,member,null,"",0);
        var group=Of(member);
        bool raid=InRaid(member),led=group?.Leader==member;
        if(group==null && !raid) return Fail($"{member.Name} is not in a group.");
        group?.Members.Remove(member);
        Unassigned.Remove(member);
        if(group?.Members.Count==0) _parties.Remove(group);
        Tell($"{member.Name} left the {(raid?"raid":"group")}.");
        if(raid && Raiders.Count()<=1) EndRaid("The raid has ended.");
        else if(raid && RaidLeader==member)
        {
            RaidLeader=group?.Leader??Raiders.First();
            Tell($"{RaidLeader.Name} is now the raid leader.");
        }
        if(group?.Members.Count==1 && !Groups.Contains(group))
        {
            group.Members.Clear();
            _parties.Remove(group);
            Tell("The group has ended.");
        }
        else if(led && group?.Leader is {} next) Tell($"{next.Name} is now the group leader.");
        Changed?.Invoke();
        return true;
    }

    internal bool DisbandRaid(CharacterState sender)
    {
        if(Far!=null) return Far(PartyAct.Disband,sender,null,"",0);
        if(sender!=RaidLeader) return Fail("Only the raid leader can disband.");
        EndRaid("Raid disbanded. Groups stay together.");
        Changed?.Invoke();
        return true;
    }

    private void EndRaid(string message)
    {
        RaidLeader=null;
        Unassigned.Clear();
        for(int i=0;i<Groups.Length;i++) Groups[i]=new();
        Mode=RaidLoot.Free;
        Tell(message);
    }

    /// <summary>Points need a guild and a server that keeps them. Only the server says yes, for a leader who has a guild.</summary>
    internal bool MayDkp;

    internal bool SetLoot(CharacterState sender,RaidLoot mode,int dice=100)
    {
        if(Far!=null) return Far(PartyAct.Loot,sender,null,mode.ToString(),dice);
        if(sender!=RaidLeader) return Fail("Only the raid leader can set loot.");
        if(mode==RaidLoot.Dkp && !MayDkp) return Fail("DKP needs a guild on a server. You are playing on your own.");
        if(dice is <2 or >1000000) return Fail("Choose a roll maximum from 2 to 1000000.");
        Mode=mode;
        Dice=dice;
        _next=0;
        return Done($"Raid loot updated to {(mode==RaidLoot.Dkp ? "DKP bidding" : mode)}"+(mode==RaidLoot.Roll?$" (1–{dice}).":"."));
    }

    internal void SetDice(CharacterState sender,int value)
    {
        if(Far!=null) { Far(PartyAct.Dice,sender,null,"",value); return; }
        if(sender==RaidLeader && value is >=2 and <=1000000) Dice=value;
    }

    internal CharacterState? Winner()
    {
        var members=Raiders.ToArray();
        if(members.Length==0) return null;
        if(Mode==RaidLoot.RoundRobin) return members[_next++%members.Length];
        if(Mode==RaidLoot.Random) return members[Random.Shared.Next(members.Length)];
        if(Mode!=RaidLoot.Roll) return null;
        var rolls=members.Select(m=>(Member:m,Value:Random.Shared.Next(1,Dice+1))).ToArray();
        var best=rolls.Max(r=>r.Value);
        var tied=rolls.Where(r=>r.Value==best).ToArray();
        var winner=tied[Random.Shared.Next(tied.Length)].Member;
        Notice?.Invoke(string.Join(", ",rolls.Select(r=>$"{r.Member.Name} {r.Value}"))+$" — {winner.Name} wins.");
        return winner;
    }
}
