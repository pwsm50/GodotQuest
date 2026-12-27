using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.UI;

namespace CampCheck.Diagnostics;

internal static class PartyChecks
{
    internal static void Run(GameplaySession game,List<string> errors)
    {
        void Check(bool ok,string name) { if(!ok) errors.Add("Roster "+name); }
        var ui=game.GetChildren().OfType<PartyWindows>().Single();
        var r=game.Parties;
        var me=game.Character;
        var bot=game.TestPlayers.ToArray();
        var a=bot[0].State;
        var b=bot[1].State;
        var c=bot[2].State;
        Check(GameplaySession.InChatRange(ChatKind.Say,30f) && !GameplaySession.InChatRange(ChatKind.Say,30.01f) &&
            GameplaySession.InChatRange(ChatKind.Combat,20f) && !GameplaySession.InChatRange(ChatKind.Combat,20.01f),"proximity");
        var probe=new CombatMob {X=game.Combat.PlayerX+20,Y=game.Combat.PlayerY,Z=game.Combat.PlayerZ};
        Check(game.Combat.InTextRange(probe),"20 m");
        probe.X+=.1f;
        Check(!game.Combat.InTextRange(probe) && !game.Combat.ShowsText(probe),"outside 20 m");
        probe.PlayerDamage=1;
        Check(game.Combat.ShowsText(probe),"own hits past 20 m");
        game.ChatInput("/target Kessa");
        game.ChatInput("/invite");
        Check(r.Own?.Members.Count==2 && game.Target==bot[0].Actor,"target invitation");
        game.ChatInput("/bot group Orlen Tavin");
        game.ChatInput("/raidinvite Tavin");
        Check(r.Groups[1].Leader==b && r.InRaid(c) && r.Raiders.Count()==4,"whole party invite");
        ui._Process(.2);
        Check(!r.Kick(a,me) && !r.Promote(a,c) && !r.Move(b,a,2) && !r.RaidKick(b,c) &&
            !r.SetLoot(c,RaidLoot.Random),"access checks");
        Check(r.Promote(me,c) && r.Kick(c,b) && r.InRaid(b) && r.Of(b)==null && r.Invite(c,b),"group leadership");
        Check(r.Move(me,b,2) && r.Groups[2].Leader==b && r.Move(me,b,1),"move");
        game.ChatInput("/raidloot leader");
        var loot=game.Loot;
        var originalRoll=loot.Roll;
        loot.Roll=_=>new(45,[new(){Id="bone_chip"}]);
        loot.Kill(bot[0].Actor);
        var corpse=loot.Pending.Last();
        loot.Take(corpse,null);
        Check(corpse.Copper==45 && loot.NeedsLeader(corpse),"assignment lock");
        int count=a.Inventory.AllIds().Count();
        loot.Award(corpse,a);
        Check(!loot.Pending.Contains(corpse) && a.Inventory.AllIds().Count()>count,"award");
        game.ChatInput("/raidloot free");
        int pending=loot.Pending.Count;
        loot.Kill(bot[0].Actor);
        loot.Roll=originalRoll;
        Check(loot.Pending.Count==pending+1,"free for all");
        loot.TickClaims(21);
        Check(loot.Pending.Count==pending,"bot claim");
        game.ChatInput("/raidloot random");
        Check(r.Raiders.Contains(r.Winner()),"random");
        game.ChatInput("/raidloot roundrobin");
        Check(r.Winner()==me && r.Winner()==a,"round robin");
        game.ChatInput("/raidloot roll 12");
        Check(r.Dice==12 && r.Raiders.Contains(r.Winner()),"roll");
        ui._Process(.2);
        game.ChatInput("/bot 20");
        foreach(var player in game.TestPlayers.Skip(3)) r.RaidInvite(me,player.State);
        Check(r.Raiders.Distinct().Count()==24 && r.Groups.All(g=>g.Members.Count==6),"full raid");
        Check(!r.Move(me,a,1) && r.Move(me,a,1,c) && r.Of(c)==r.Own,"full swap");
        ui._Process(.2);
        Check(r.RaidKick(me,a) && !r.InRaid(a),"raid removal");
        game.ChatInput("/raiddisband");
        game.ChatInput("/leave");
        ui._Process(.2);
        Check(r.Own==null && r.RaidLeader==null,"disband");
    }
}
