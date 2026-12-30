using CampCheck.Game.Content;
using CampCheck.World;

namespace CampCheck.Diagnostics;

internal static class FaydarkSpawnChecks
{
    internal static void Run(GameplaySession game, List<string> errors)
    {
        var zone = game.Content.Zone;
        var actors=game.Actors;
        var npcs=game.Content.Npcs;
        foreach (var npc in npcs)
        {
            var d=npc.Def;
            if (d.ModelCode is "gfm" or "gff" && d.Kind!=NpcKind.Guard)
                errors.Add("Civilian guard model: "+d.Name);
            if (d.SourcePoint is 9469 or 9404 or 9498 or 9406 || d.Name=="Banker Willaen")
                if (Path.GetFileName(actors.PortraitModel(npc.Id)?.SourcePath) is not ("elm.gltf" or "elf.gltf"))
                    errors.Add("Wood Elf model missing: "+npc.Name);
            if (d.ModelCode=="bat" && npc.Route==null) errors.Add("Stationary bat "+npc.Id);
        }
        if (ActorModels.RegionalSkin("crushbone","orc","orc pawn")!=1 ||
            ActorModels.RegionalSkin("butcher","orc","orc pawn")!=1 ||
            ActorModels.RegionalSkin("freporte","orc","orc pawn")!=0) errors.Add("Orc zone variant");
        foreach (string code in new[]{"orc","spi"})
        {
            var sample=npcs.First(a=>a.Def.ModelCode==code);
            var textures=actors.BodyTextures(sample.Id);
            if (!textures.Contains(code+"ch0101.png") || textures.Any(f=>f.StartsWith(code) && f.Substring(5,2)!="01"))
                errors.Add(code+" textures: "+string.Join(",",textures));
        }
        var shared=npcs.Single(n=>n.Def.SourcePoint==9516);
        var choices=shared.Def.Choices!;
        game.Content.RestoreOccupant(shared,choices.First(c=>c.Model=="was").Type);
        if (shared.Route!=null) errors.Add("Wasp inherited bat loop");
        game.Content.RestoreOccupant(shared,choices.Single(c=>c.Model=="bat").Type);
        var bats=npcs.Where(n=>n.Def.SourcePoint is 9171 or 9178 or 9186 or 9516).ToDictionary(n=>n,n=>n.WorldPosition);
        actors.Sync(.25f,null);
        game.Content.Tick(.25f);
        actors.Sync(.25f,null);
        foreach (var (bat,origin) in bats)
            if (bat.WorldPosition==origin || !actors.MovingClipPlaying(bat.Id)) errors.Add("No bat motion "+bat.Id);
        var widow=npcs.Single(n=>n.Def.SourcePoint==9251);
        if (!actors.MovingClipPlaying(widow.Id)) errors.Add("Missing widow locomotion clip");
        // Second batch of mob reports.
        foreach (var npc in npcs.Where(n=>n.Def.SourcePoint is 9381 or 9225 or 9530 or 9531 or 9533 or 9536))
            if (npc.Route==null) errors.Add("Reported spawn has no route "+npc.Id);
        foreach (var npc in npcs.Where(n=>n.Def.Name=="a basilisk hatchling"))
            if (Path.GetFileName(actors.PortraitModel(npc.Id)?.SourcePath)!="all.gltf") errors.Add("Basilisk model "+npc.Id);
        foreach (var bat in bats.Keys)
            if (actors.LowestPoint(bat.Id) is not > .05f) errors.Add($"Bat touches the ground {bat.Id}: {actors.LowestPoint(bat.Id)}");
        var priest=npcs.Single(n=>n.Def.SourcePoint==9367);
        var worn=actors.BodyTextures(priest.Id);
        if (!worn.Contains("humhe0041.png") || !worn.Contains("clk0501.png") || worn.Any(f=>f.StartsWith("humch") || f.StartsWith("clk04")))
            errors.Add("Priest of Discord textures: "+string.Join(",",worn));
        if (!actors.HoldsItem(priest.Id,"it29")) errors.Add("Priest of Discord has no staff");
        var rng = new Random(1234);
        var camp = zone.Npcs.Single(d => d.Choices?.Any(c => c.Type == 54194) == true && d.Id == "mob_gfay_orc_shaman");
        var pawn = zone.Npcs.Single(d => d.Choices?.Any(c => c.Type == 54237) == true);
        var tavern = zone.FindNpc("gfay_spawn_9152")!;
        int shamans = 0, named = 0, kindl = 0;
        for (int i=0; i<10000; i++)
        {
            var orc = camp.SelectOccupant(rng, null, false);
            if (orc.Name == "orc shaman") shamans++;
            if (orc.KillCreditId != "mob_gfay_"+orc.Name.Replace(' ','_'))
                throw new InvalidDataException("Stale quest credit");
            if (pawn.SelectOccupant(rng, null, true).OccupantType == 54237) named++;
            if (tavern.SelectOccupant(rng, null, false).Name == "Kindl Lunsight") kindl++;
        }
        if (Math.Abs(shamans-2500)>200 || Math.Abs(named-3000)>200 || Math.Abs(kindl-2500)>200)
            errors.Add("Weighted distributions out of range");
        foreach (var point in zone.Npcs.Where(d => d.Choices != null))
        {
            if (point.SelectOccupant(rng, 0, false).OccupantType != point.LegacyType)
                errors.Add("Legacy type mismatch "+point.Id);
            for (int i=0;i<50;i++)
            {
                var chosen = point.SelectOccupant(rng, null, false);
                if (chosen.OccupantType == 54237 || !point.Choices!.Any(c => c.Type == chosen.OccupantType && c.Weight > 0))
                    errors.Add("Ineligible occupant "+point.Id);
            }
        }

        var folder = Directory.CreateTempSubdirectory("CampCheck-spawns-");
        try
        {
            var actor = game.Content.FindNpc(camp.Id)!;
            var combat = game.Combat.Mobs.Single(m => m.DefId == actor.Id);
            game.Content.RestoreOccupant(actor, 54008);
            combat.Hp = actor.CurrentHp = 2;
            game.CaptureWorld("test").Write(folder.FullName);
            game.Content.RestoreOccupant(actor, 54194);
            game.RestoreWorld(folder.FullName, "test");
            if (actor.Def.OccupantType != 54008 || actor.CurrentHp != 2 || combat.Name != actor.Name ||
                combat.MaxHp != actor.MaxHp || combat.Hp != 2) errors.Add("Live variant was not restored");
            game.Content.NotifyNpcKilled(actor.Id);
            combat.Hp = 0;
            actor.RespawnTimer = 5f;
            game.CaptureWorld("test").Write(folder.FullName);
            game.Content.Respawn(actor);
            game.RestoreWorld(folder.FullName, "test");
            game.Tick(.25);
            if (actor.IsAlive || actor.Def.OccupantType != 54008 || actor.RespawnTimer is not (> 0f and <= 4.75f))
                errors.Add("Dead point rolled before expiry");
            for (int i = 0; i < 20; i++) game.Tick(.25);
            if (!actor.IsAlive || actor.CurrentHp != actor.MaxHp || combat.Hp != actor.MaxHp || combat.Name != actor.Name)
                errors.Add("Respawn failed to synchronize");
            Godot.GD.Print($"GFAY rolls per 10000: shaman {shamans}, epic Faelin {named}, Kindl {kindl}");
        }
        finally { folder.Delete(true); }
    }
}
