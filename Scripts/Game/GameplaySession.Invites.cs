using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.UI;

namespace CampCheck;

// Asking test players for an invitation, and summoning a group or raid that has room for the player.
public partial class GameplaySession
{
    /// <summary>Finds who a tell is for. Names may hold spaces, or underscores in their place.</summary>
    private static bool Addressed(string message,string name,out string text)
    {
        text="";
        if(message.Length<=name.Length || message[name.Length]!=' ' ||
            !message[..name.Length].Replace('_',' ').Equals(name.Replace('_',' '),StringComparison.OrdinalIgnoreCase)) return false;
        text=message[name.Length..].Trim();
        return true;
    }

    private static bool AsksToJoin(string text)=>
        text.Split([' ',',','.','!','?'],StringSplitOptions.RemoveEmptyEntries)
            .Any(w=>w.Equals("invite",StringComparison.OrdinalIgnoreCase) || w.Equals("inv",StringComparison.OrdinalIgnoreCase));

    private void AnswerTell(string message)
    {
        string text="";
        // The full name first, because "Kessa" is also the start of "Kessa [Bot]".
        var bot=_bots.FirstOrDefault(b=>Addressed(message,b.Actor.Name,out text))??
            _bots.FirstOrDefault(b=>Addressed(message,b.State.Name,out text));
        if(bot!=null)
        {
            if(AsksToJoin(text)) RequestInvitation(bot.State);
            return;
        }
        if(Content.Npcs.FirstOrDefault(n=>n.IsAlive && Addressed(message,n.Name,out text)) is {} npc && AsksToJoin(text))
            Say(ChatKind.System,$"{npc.Name} is not in a group.");
    }

    private void RequestInvitation(CharacterState asked)
    {
        void Reply(CharacterState from,string text)=>Say(ChatKind.Tell,$"{from.Name} tells you, “{text}”");
        if(Parties.Own!=null || Parties.InRaid(Character))
        {
            Say(ChatKind.System,Parties.Allied(asked) ? $"{asked.Name} is already with you." : "Leave your group with /leave before you join another.");
            return;
        }
        var group=Parties.Of(asked);
        bool full=group?.Members.Count>=6,inRaid=Parties.InRaid(asked);
        if(inRaid && Parties.Raiders.Count()>=PartyRoster.MostRaiders) { Reply(asked,"Sorry, our raid is full."); return; }
        if(!inRaid && full) { Reply(asked,"Sorry, our group is full."); return; }
        bool raid=inRaid && (full || group==null);
        var from=raid ? Parties.RaidLeader! : group?.Leader??asked;
        Reply(asked,from==asked ? "Sure, here is an invite." : $"Sure, {from.Name} will invite you.");
        if(Online!=null)
        {
            // The server passes the invitation on.
            if(raid) Parties.RaidInvite(from,Character); else Parties.Invite(from,Character);
            return;
        }
        _offer=(from,raid);
        Invitation.Ask(from.Name,raid,raid ? $"{Parties.Raiders.Count()} of {PartyRoster.MostRaiders} raid spots taken" :
            $"{group?.Members.Count??1} of 6 group spots taken{(inRaid?"  ·  in a raid":"")}");
    }

    private bool OfferStands()
    {
        if(_offer is not {} offer || _bots.All(b=>b.State!=offer.From) || Parties.Own!=null || Parties.InRaid(Character)) return false;
        bool room=!Parties.InRaid(offer.From) || Parties.Raiders.Count()<PartyRoster.MostRaiders;
        if(offer.Raid) return room && Parties.RaidLeader==offer.From;
        var group=Parties.Of(offer.From);
        return room && (group==null ? !Parties.InRaid(offer.From) : group.Leader==offer.From && group.Members.Count<6);
    }

    private void CheckInvitation()
    {
        if(_offer==null || OfferStands()) return;
        _offer=null;
        Invitation.Hide();
        Say(ChatKind.System,"That invitation is no longer open.");
    }

    private void AnswerInvitation(bool join)
    {
        if(AnswerFar(join)) return;
        CheckInvitation();
        if(_offer is not {} offer) return;
        _offer=null;
        Invitation.Hide();
        if(!join) Say(ChatKind.System,$"You declined {offer.From.Name}'s invitation.");
        else if(offer.Raid) Parties.RaidInvite(offer.From,Character);
        else Parties.Invite(offer.From,Character);
    }

    /// <summary>A tank, a healer, someone for crowd control or songs, and two who deal damage.</summary>
    private ClassId[] GroupMix()=>[Any(ClassId.Warrior,ClassId.Paladin,ClassId.ShadowKnight),Any(ClassId.Cleric,ClassId.Druid,ClassId.Shaman),
        Any(ClassId.Enchanter,ClassId.Bard),Any(ClassId.Rogue,ClassId.Monk,ClassId.Ranger),Any(ClassId.Wizard,ClassId.Magician,ClassId.Necromancer)];

    /// <summary>All fourteen classes of the old world in four groups. The last group has the free spot.</summary>
    private static readonly ClassId[] RaidMix=[
        ClassId.Warrior,ClassId.Cleric,ClassId.Shaman,ClassId.Bard,ClassId.Rogue,ClassId.Monk,
        ClassId.Paladin,ClassId.Cleric,ClassId.Druid,ClassId.Enchanter,ClassId.Ranger,ClassId.Rogue,
        ClassId.ShadowKnight,ClassId.Cleric,ClassId.Bard,ClassId.Enchanter,ClassId.Necromancer,ClassId.Magician,
        ClassId.Warrior,ClassId.Cleric,ClassId.Wizard,ClassId.Wizard,ClassId.Magician];

    /// <summary>One more group for a larger raid. Beastlords come with Luclin.</summary>
    private static ClassId[] MoreRaiders(int group)=>(group%4) switch
    {
        0=>[ClassId.Warrior,ClassId.Cleric,ClassId.Shaman,ClassId.Bard,ClassId.Rogue,Expansions.Has(ClassicCharacterData.Era(ClassId.Beastlord)) ? ClassId.Beastlord : ClassId.Monk],
        1=>[ClassId.Paladin,ClassId.Cleric,ClassId.Druid,ClassId.Enchanter,ClassId.Ranger,ClassId.Monk],
        2=>[ClassId.ShadowKnight,ClassId.Cleric,ClassId.Bard,ClassId.Necromancer,ClassId.Magician,ClassId.Wizard],
        _=>[ClassId.Warrior,ClassId.Cleric,ClassId.Druid,ClassId.Enchanter,ClassId.Rogue,ClassId.Wizard]
    };

    /// <summary>Two groups for the smaller bosses.</summary>
    private static readonly ClassId[] SmallRaidMix=[
        ClassId.Warrior,ClassId.Cleric,ClassId.Shaman,ClassId.Bard,ClassId.Rogue,ClassId.Monk,
        ClassId.Paladin,ClassId.Cleric,ClassId.Druid,ClassId.Enchanter,ClassId.Wizard];

    /// <summary>Two groups, the usual four, eight or all twelve, each time with a free spot in the last one.</summary>
    private static ClassId[] RaidOf(int groups)=>groups==2 ? SmallRaidMix : [..Enumerable.Range(4,groups-4).SelectMany(MoreRaiders),..RaidMix];

    /// <summary>For the raid checks: a raid without a free spot, because one more test player takes it.</summary>
    internal void SummonWholeRaidForTest(bool small,string order,ClassId last)
    {
        SummonParty(true,(small ? "small " : "")+order);
        var leader=_bots[^5].State;
        BotCommand($"1 {order} {last}");
        Parties.Quiet=true;
        Parties.Invite(leader,_bots[^1].State);
        Parties.Quiet=false;
        _bandsChanged=true;
    }

    private void SummonParty(bool raid,string arg)
    {
        void Info(string text)=>Say(ChatKind.System,text);
        string command=raid ? "/summonraid" : "/summongroup";
        int groups=4;
        if(raid)
        {
            var words=arg.Split(' ',StringSplitOptions.RemoveEmptyEntries).ToList();
            if(words.RemoveAll(w=>w.Equals("small",StringComparison.OrdinalIgnoreCase))>0) groups=2;
            if(words.RemoveAll(w=>w.Equals("large",StringComparison.OrdinalIgnoreCase))>0) groups=8;
            if(words.RemoveAll(w=>w.Equals("full",StringComparison.OrdinalIgnoreCase))>0) groups=PartyRoster.RaidGroups;
            arg=string.Join(' ',words);
        }
        int need=raid ? groups*PartyRoster.GroupSize-1 : 5;
        if(ReadOrder(arg,counted:false) is not {} order || order.Classes.Length>need)
        { Info($"Use {command} [{(raid ? "small, large or full · " : "")}{SummonHelp}], such as {command} best 50."); return; }
        if(raid && (Parties.Own!=null || Parties.InRaid(Character)))
        { Info("Leave your group with /leave before you summon a raid."); return; }
        if(raid) ClearBots();
        else if(MostBots-_bots.Count<need) { Info("Too many test players are here already. Use /bot clear first."); return; }

        // Classes that were asked for take the places of the least important ones.
        var mix=raid ? RaidOf(groups).ToList() : GroupMix().ToList();
        foreach(var cls in order.Classes) if(!mix.Remove(cls)) mix.RemoveAt(mix.Count-1);
        SummonBots(order,order.Classes.Concat(mix).ToArray(),()=>GatherParty(raid,order,need));
    }

    private void GatherParty(bool raid,SummonOrder order,int need)
    {
        void Info(string text)=>Say(ChatKind.System,text);
        var members=_bots.TakeLast(need).Select(b=>b.State).ToArray();
        Parties.Quiet=true;
        try
        {
            foreach(var party in members.Chunk(6))
            {
                Parties.CreateGroup(party[0]);
                foreach(var member in party.Skip(1)) Parties.Invite(party[0],member);
                if(!raid) continue;
                if(party[0]==members[0]) Parties.CreateRaid(party[0]);
                else Parties.RaidInvite(members[0],party[0]);
            }
        }
        finally { Parties.Quiet=false; }
        string kind=$"level {order.Level} with {GearName(order.Gear)}";
        if(raid) Info($"{members[0].Name} leads a raid of {need}, {kind}. The group of {members[need-5].Name} has a free spot. " +
            $"/tell {members[need-5].Name} invite please asks for a group invite, /tell {members[1].Name} invite please for a raid invite.");
        else Info($"{members[0].Name} leads a group of five, {kind}: {string.Join(", ",members.Select(m=>$"{m.Name} ({m.ClassName})"))}. /tell {members[1].Name} invite please asks to join.");
    }
}
