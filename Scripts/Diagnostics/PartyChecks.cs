using CampCheck.Game.Characters;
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
        loot.TakeAllCoins();
        loot.Take("bone_chip");
        loot.SetRule("bone_chip",LootRule.Destroy);
        loot.SetRule("bone_chip",LootRule.Manual);
        Check(corpse.Copper==45 && corpse.Drops.Count==1 && loot.NeedsLeader(corpse),"assignment lock");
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
        game.ChatInput("/raidloot dkp");
        Check(r.Mode==RaidLoot.Roll && game.Chat.Texts.Any(t=>t.Contains("who is in a guild")),"no points alone");
        ui._Process(.2);
        game.ChatInput($"/bot {GameplaySession.MostBots-3}");
        foreach(var player in game.TestPlayers.Skip(3)) r.RaidInvite(me,player.State);
        Check(r.Raiders.Distinct().Count()==24 && !r.RaidInvite(me,new CharacterState(me.Draft)) && r.Groups.All(g=>g.Members.Count==6),"full raid");
        Check(!r.Move(me,a,1) && r.Move(me,a,1,c) && r.Of(c)==r.Own,"full swap");
        ui._Process(.2);
        Check(r.RaidKick(me,a) && !r.InRaid(a),"raid removal");
        game.ChatInput("/raiddisband");
        game.ChatInput("/leave");
        ui._Process(.2);
        Check(r.Own==null && r.RaidLeader==null,"disband");
        Invites(game,ui,Check);
    }

    private static void Invites(GameplaySession game,PartyWindows ui,Action<bool,string> check)
    {
        var r=game.Parties;
        var me=game.Character;
        CharacterState Named(string name)=>game.TestPlayers.Single(b=>b.State.Name==name).State;
        void Press(Godot.Button button)=>button.EmitSignal(Godot.BaseButton.SignalName.Pressed);

        game.ChatInput("/bot clear");
        game.ChatInput("/leave");
        game.ChatInput("/summongroup");
        var leader=game.TestPlayers.First().State;
        check(game.TestPlayers.Count()==5 && r.Of(leader)?.Members.Count==5 && r.Own==null,"summoned group");
        game.ChatInput("/tell Orlen hello");
        check(!game.Invitation.Visible,"plain tell");
        game.ChatInput("/tell Orlen Invite please");
        check(game.Invitation.Visible && r.Own==null && game.Invitation.TitleForTest.Contains(leader.Name) &&
            game.Invitation.JoinForTest.Text=="Join Group","leader sends the invite, nothing joined yet");
        Press(game.Invitation.DenyForTest);
        check(!game.Invitation.Visible && r.Own==null,"deny");
        game.ChatInput("/target Orlen");
        game.ChatInput("/tell %t invite please");
        Press(game.Invitation.JoinForTest);
        check(r.Own?.Members.Count==6 && r.Own.Leader==leader && !game.Invitation.Visible,"join group");
        ui._Process(.2);
        var tops=ui.FramesForTest.Select(f=>f.Position.Y).ToArray();
        var member=r.Own!.Members[1];
        foreach(var e in member.ActiveEffects.ToArray()) member.RemoveEffect(e.Id);
        ui._Process(.2);
        check(tops.Distinct().Count()==6 && tops.SequenceEqual(ui.FramesForTest.Select(f=>f.Position.Y)),"no layout shift without effects");
        check(ui.MemberActions(me).Select(a=>a.Item1).SequenceEqual(["Leave group"]),"leave in the target menu");
        r.Leave(leader);
        check(r.Own.Leader==Named("Orlen") && r.Of(leader)==null,"next leader");
        game.ChatInput("/leave");
        check(r.Own==null && r.Of(Named("Orlen"))?.Members.Count==4,"leave group");

        game.ChatInput("/summonraid");
        check(game.TestPlayers.Count()==23 && r.RaidLeader==me && r.Raiders.Count()==24 && r.Own?.Leader==me && r.Groups.All(g=>g.Members.Count==6) && !game.Invitation.Visible,"summoned raid of the player");
        game.ChatInput("/summonraid small");
        check(game.TestPlayers.Count()==11 && r.RaidLeader==me && r.Raiders.Count()==12 && r.Groups.Select(g=>g.Members.Count).SequenceEqual([6,6,0,0]),"another, small one");
        game.ChatInput("/bot clear");
        game.ChatInput("/leave");
        check(r.Own==null && r.RaidLeader==null,"end of the player's raid");
        GameplaySession.BotsLeadForTest=true;
        game.ChatInput("/summonraid");
        check(game.TestPlayers.Count()==23 && r.Raiders.Count()==23 && !r.InRaid(me) &&
            r.Groups.Select(g=>g.Members.Count).SequenceEqual([6,6,6,5]) && r.Groups.All(g=>g.Leader!=null),"summoned raid");
        var open=r.Groups[3];
        game.ChatInput($"/tell {open.Members[1].Name} invite please");
        check(game.Invitation.JoinForTest.Text=="Join Group" && game.Invitation.TitleForTest.Contains(open.Leader!.Name),"group invite inside a raid");
        Press(game.Invitation.JoinForTest);
        check(r.Own==open && r.InRaid(me) && r.Raiders.Count()==24,"join raid group");
        game.ChatInput("/leave");
        check(r.Raiders.Count()==23,"leave raid");
        var raidLeader=r.RaidLeader!;
        game.ChatInput($"/tell {r.Groups[1].Members[2].Name} invite please");
        check(game.Invitation.JoinForTest.Text=="Join Raid" && game.Invitation.TitleForTest.Contains(raidLeader.Name),"raid invite for a full group");
        Press(game.Invitation.JoinForTest);
        check(r.InRaid(me) && r.Own==open,"join raid");
        ui._Process(.2);
        var next=r.Groups[0].Members[1];
        r.Leave(raidLeader);
        check(r.RaidLeader==next && r.Groups[0].Leader==next,"next raid leader");
        game.ChatInput("/leave");
        game.ChatInput($"/tell {next.Name} invite please");
        game.ChatInput("/bot clear");
        check(!game.Invitation.Visible && r.RaidLeader==null && r.Own==null,"lapsed invite");
        game.ChatInput("/summonraid small basic 20 bard");
        check(game.TestPlayers.Count()==11 && r.Raiders.Count()==11 && r.Groups.Select(g=>g.Members.Count).SequenceEqual([6,5,0,0]),"summoned small raid");
        game.ChatInput($"/tell {r.Groups[1].Members[1].Name} invite please");
        Press(game.Invitation.JoinForTest);
        check(r.Own==r.Groups[1] && r.Raiders.Count()==12,"join a small raid");
        game.ChatInput("/leave");
        game.ChatInput("/bot clear");
        GameplaySession.BotsLeadForTest=false;
    }
}
