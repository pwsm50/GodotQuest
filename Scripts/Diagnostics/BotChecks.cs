using CampCheck.Game.Content;

namespace CampCheck.Diagnostics;

internal static class BotChecks
{
    internal static void Run(GameplaySession game,List<string> errors)
    {
        int actors=game.Actors.ActorCount;
        long xp=game.Character.Experience;
        int pending=game.Loot.Pending.Count;
        var folder=Directory.CreateTempSubdirectory("CampCheck-bots-");
        try
        {
            game.BindChat("bots",folder.FullName);
            game.ChatInput("/bot 1 basic 6 cleric");
            if(!game.TestPlayers.Any()) { errors.Add("Could not summon bot"); return; }
            var (actor,state)=game.TestPlayers.Single();
            var victim=game.SpawnForTest(new NpcDef {Id="test_bot_opponent",Name="Practice opponent",Kind=NpcKind.Mob,
                ModelCode="ske",IsAttackable=true,MaxHp=60,Level=1,DamageMin=1,DamageMax=1,
                OffsetX=actor.OffsetX+.7f,OffsetZ=actor.OffsetZ,GroundHintY=actor.WorldY});
            for(int i=0;i<60 && victim.IsAlive;i++) game.TickForTest(1f,10);
            if(victim.IsAlive || victim.KillCredited || game.Character.Experience!=xp || game.Loot.Pending.Count!=pending)
                errors.Add("Bot kill or credit failed");
            if(state.ActiveEffects.Count==0) errors.Add("Missing test player buff");
            game.ChatInput("/bot 2");
            game.ChatInput("/bot list");
            if(game.TestPlayers.Count()!=3) errors.Add("Bot count");
            var log=File.ReadAllText(new ChatLog(folder.FullName).CharacterFile("bots"));
            if(!log.Contains("[Bot] says") ) errors.Add("Bot chat");
            PartyChecks.Run(game,errors);
            game.ChatInput("/bot clear");
            if(game.TestPlayers.Any() || game.Actors.ActorCount!=actors+1) errors.Add("Bot removal");
            Godot.GD.Print($"GFAY bot checks: buffs={state.ActiveEffects.Count}, killed={!victim.IsAlive}");
        }
        finally {folder.Delete(true);}
    }
}
