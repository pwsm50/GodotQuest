using CampCheck.Game.Combat;
using CampCheck.UI;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Works the group and raid windows with real pointer events, and captures them when there is a display.</summary>
internal static class PartyWindowChecks
{
    internal static async Task<bool> Run(GameplaySession game,Func<string,Task> capture)
    {
        int wrong=0;
        void Check(bool ok,string name) { GD.Print($"PARTY {(ok?"ok":"ISSUE")} {name}"); if(!ok) wrong++; }
        var ui=game.GetChildren().OfType<PartyWindows>().Single();
        var view=game.GetViewport();
        var tree=game.GetTree();
        async Task Frames(int n=3) { for(int i=0;i<n;i++) await game.ToSignal(tree,SceneTree.SignalName.ProcessFrame); }
        async Task Move(Vector2 at,bool held=false)
        {
            view.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at,ButtonMask=held?MouseButtonMask.Left:0},true);
            await Frames();
        }
        async Task Button(Vector2 at,MouseButton button,bool down)
        {
            view.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=button,Pressed=down},true);
            await Frames();
        }
        async Task Click(Vector2 at,MouseButton button=MouseButton.Left)
        {
            await Move(at);
            await Button(at,button,true);
            await Button(at,button,false);
        }
        async Task Haul(Vector2 from,Vector2 to)
        {
            await Move(from);
            await Button(from,MouseButton.Left,true);
            await Move((from+to)/2,true);
            await Move(to,true);
            await Button(to,MouseButton.Left,false);
        }
        IEnumerable<string> Menu()=>ui.MenuForTest.GetChildren().OfType<Button>().Select(b=>b.Text);

        game.ChatInput("/bot 3");
        var errors=new List<string>();
        PartyChecks.Run(game,errors);
        foreach(string error in errors) Check(false,error);
        Check(errors.Count==0,"rules");

        game.ChatInput("/summongroup");
        game.ChatInput("/tell Kessa invite please");
        await Frames();
        await capture("party-invite");
        await Click(game.Invitation.JoinForTest.GetGlobalRect().GetCenter());
        Check(game.Parties.Own?.Members.Count==6,"click Join Group");
        for(int i=0;i<30;i++) { game.TickBots(.2f); }
        // One member without effects between others that have them.
        var bare=game.Parties.Own!.Members[2];
        foreach(var e in bare.ActiveEffects.ToArray()) bare.RemoveEffect(e.Id);
        await Frames(20);
        await capture("party-group");
        var party=ui.PartyForTest;
        await Click(ui.FramesForTest[1].GetGlobalRect().GetCenter());
        Check(game.Target?.Name.StartsWith(game.Parties.Own.Members[1].Name)==true,"click a member to target it");
        var start=party.Position;
        var grip=ui.FramesForTest[1].GetGlobalRect().GetCenter();
        await Haul(grip,grip+new Vector2(200,60));
        Check(party.Position.DistanceTo(start+new Vector2(200,60))<8,"drag the group window by a member");
        await Click(ui.FramesForTest[5].GetGlobalRect().GetCenter());
        Check(game.TargetingSelf,"click own frame");
        var target=game.TargetFrameForTest;
        await Click(target.GetGlobalRect().GetCenter(),MouseButton.Right);
        await capture("party-target-menu");
        var leave=target.FindChildren("*","Button",true,false).OfType<Button>().FirstOrDefault(b=>b.Text=="Leave group");
        Check(leave!=null,"Leave group in the target menu");
        if(leave!=null) await Click(leave.GetGlobalRect().GetCenter());
        Check(game.Parties.Own==null && !party.Visible,"leave by the target menu");

        var level=game.Character.Level;
        game.Character.SetLevel(10);
        var seen=new HashSet<ConColor>();
        CampCheck.Game.Content.SpawnedNpc? last=null;
        Color? usual=null;
        foreach(var npc in game.Content.Npcs.Where(n=>n.IsAlive).DistinctBy(n=>n.Def.Level).ToArray())
        {
            var plain=game.Actors.NameColorForTest(npc.Id);
            game.SelectTarget(npc);
            (last,usual)=(npc,plain);
            var con=Experience.Con(10,npc.Def.Level);
            if(target.LevelText!=$"Level {npc.Def.Level}" || target.LevelColor!=CampCheck.World.ContentWorldRenderer.ColorOf(con)) Check(false,$"level of {npc.Name}: {target.LevelText}");
            var tint=CampCheck.World.ContentWorldRenderer.ColorOf(con);
            if(target.NameColor!=tint || plain!=null && (plain!=tint || game.Actors.NameColorForTest(npc.Id)!=tint)) Check(false,$"name color of {npc.Name}");
            if(seen.Add(con)) { await Frames(); await capture("target-level-"+con); }
        }
        Check(seen.Count>=3,"levels in the target window, colored "+string.Join(", ",seen));
        Check(usual!=null && last!=null,"names over heads were compared");
        // Close enough to read the name over its head.
        var foe=game.Content.Npcs.First(n=>n.IsAlive && n.Def.IsAttackable && Experience.Con(10,n.Def.Level)==ConColor.Blue);
        game.World.Player!.TeleportTo(new Vector3(foe.WorldX+3,foe.WorldY+.1f,foe.WorldZ));
        game.World.Player.SetFacingYaw(-MathF.PI/2);
        await Frames(30);
        await capture("target-name-before");
        game.SelectTarget(foe);
        await Frames();
        await capture("target-name");
        game.SelectTarget(last);
        game.Character.SetLevel(60);
        await Frames(20);
        var now=CampCheck.World.ContentWorldRenderer.ColorOf(Experience.Con(60,last!.Def.Level));
        Check(target.NameColor==now && game.Actors.NameColorForTest(last.Id)==now,"both names follow the player's own level");
        Check(game.Content.Npcs.Where(n=>n.IsAlive).All(n=>game.Actors.NameColorForTest(n.Id) is not {} ink || ink==CampCheck.World.ContentWorldRenderer.ColorOf(Experience.Con(60,n.Def.Level))),"the names of creatures that are not targeted do too");
        game.Character.SetLevel(10);
        game.SelectTarget(null,self:true);
        await Frames(20);
        Check(game.Actors.NameColorForTest(last.Id)==usual && target.NameColor==new Color(Folio.Gold),$"both names go back: {game.Actors.NameColorForTest(last.Id)} for {usual}, {target.NameColor}");
        Check(target.LevelText=="Level 10","own level in the target window");
        game.SelectTarget(game.Content.Npcs.Where(n=>n.IsAlive).MaxBy(n=>n.Name.Length));
        await Frames();
        await capture("target-level-long");
        game.Character.SetLevel(level);
        game.SelectTarget(null);

        game.ChatInput("/summonraid");
        game.ChatInput($"/tell {game.Parties.Groups[0].Members[1].Name} invite please");
        await Frames();
        await capture("party-raid-invite");
        await Click(game.Invitation.JoinForTest.GetGlobalRect().GetCenter());
        await Frames(20);
        var raid=ui.RaidForTest;
        Check(raid.Visible && game.Parties.Raiders.Count()==24,"click Join Raid");
        await capture("party-raid-default");
        await Haul(raid.GetGlobalRect().GetCenter()+new Vector2(60,10),raid.GetGlobalRect().GetCenter()+new Vector2(-740,-90));
        var row=raid.GetChildren().OfType<Panel>().First().GetChildren().OfType<Button>().Skip(2).First();
        var before=row.Size;
        foreach(var (name,by,corner) in new[]{("wide",new Vector2(430,0),new Vector2(1,.5f)),("tall",new Vector2(-800,480),Vector2.One),("flat",new Vector2(640,-500),Vector2.One)})
        {
            var rect=raid.GetGlobalRect();
            var from=rect.Position+rect.Size*corner-new Vector2(2,corner.Y==1?2:0);
            await Haul(from,from+by);
            await capture("party-raid-"+name);
            GD.Print($"PARTY {name}: {rect.Size} -> {raid.Size}, {ui.RaidLayout}");
            Check(raid.Size!=rect.Size && raid.Scale==Vector2.One && row.Size==before && row.Scale==Vector2.One,"resize "+name+" keeps the rows' size");
            Check(raid.GetGlobalRect().Position.DistanceTo(rect.Position)<1,"resize "+name+" keeps the far corner");
            var box=raid.GetGlobalRect();
            var rows=raid.GetChildren().OfType<Panel>().SelectMany(p=>p.GetChildren().OfType<Button>()).Select(b=>b.GetGlobalRect()).ToArray();
            Check(rows.Length==24 && rows.All(box.Encloses) && !rows.Where((a,i)=>rows.Skip(i+1).Any(b=>a.Intersects(b))).Any(),"rows of "+name);
        }
        await Click(row.GetGlobalRect().GetCenter());
        Check(game.Target?.Name.StartsWith(game.Parties.Groups[0].Members[2].Name)==true,"click a raider to target it");
        await Click(row.GetGlobalRect().GetCenter(),MouseButton.Right);
        Check(Menu().SequenceEqual(["Leave raid"]),"menu of a raid member");
        await Click(raid.GetGlobalRect().Position+new Vector2(-40,-40));
        game.ChatInput("/leave");
        game.ChatInput("/summonraid full");
        game.ChatInput($"/tell {game.Parties.Groups[11].Members[1].Name} invite please");
        await Frames();
        await Click(game.Invitation.JoinForTest.GetGlobalRect().GetCenter());
        await Frames(20);
        await capture("party-raid-full");
        var everyone=raid.GetChildren().OfType<Panel>().SelectMany(p=>p.GetChildren().OfType<Button>()).Select(b=>b.GetGlobalRect()).ToArray();
        Check(everyone.Length==72 && everyone.All(raid.GetGlobalRect().Encloses) && view.GetVisibleRect().Encloses(raid.GetGlobalRect()) &&
            !everyone.Where((a,i)=>everyone.Skip(i+1).Any(b=>a.Intersects(b))).Any(),$"all 72 of a full raid are on the screen, {ui.RaidLayout}");
        game.ChatInput("/leave");
        game.ChatInput("/bot clear");
        game.ChatInput("/bot 8");
        foreach(var bot in game.TestPlayers) game.Parties.RaidInvite(game.Character,bot.State);
        game.Parties.Kick(game.Character,game.Parties.Own!.Members[4]);
        await Frames();
        row=raid.GetChildren().OfType<Panel>().First().GetChildren().OfType<Button>().Skip(1).First();
        await Click(row.GetGlobalRect().GetCenter(),MouseButton.Right);
        await capture("party-raid-menu");
        Check(new[]{"Make group leader","Remove from raid","Free for all","Leave raid","Disband raid"}.All(Menu().Contains),"menu of the raid leader");
        await Click(ui.MenuForTest.GetChildren().OfType<Button>().First(b=>b.Text.StartsWith("Best roll")).GetGlobalRect().GetCenter());
        await Frames();
        Check(game.Parties.Mode==RaidLoot.Roll && ui.MenuForTest.IsVisibleInTree() && ui.MenuForTest.GetChildren().OfType<SpinBox>().Any(),"set the loot rule");
        await capture("party-raid-roll");
        await Click(ui.MenuForTest.GetChildren().OfType<Button>().First(b=>b.Text=="Disband raid").GetGlobalRect().GetCenter());
        Check(game.Parties.RaidLeader==null && !raid.Visible && game.Parties.Own!=null,"disband from the menu");
        game.ChatInput("/bot clear");
        await Frames();
        // Godot aborts at exit when many unused C# objects of the rebuilt windows are left.
        GC.Collect();
        GC.WaitForPendingFinalizers();
        await Frames();
        GD.Print($"PARTY finished, {wrong} issues");
        return wrong==0;
    }
}
