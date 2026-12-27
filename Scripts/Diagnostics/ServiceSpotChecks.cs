using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Guild masters and merchants stand on their own researched spots, whoever the player is.</summary>
internal static class ServiceSpotChecks
{
    internal static int Run(GameplaySession game, WorldSession world)
    {
        var errors = new List<string>();
        var services = game.Content.Npcs.Where(n => (n.Def.IsGuildMaster || n.Def.IsMerchant) && n.IsAlive).ToArray(); // Some keep hours.
        var player = world.Player!.GlobalPosition;
        foreach (var npc in services)
        {
            var d = npc.Def;
            if (!d.HasEqCoords || d.GroundHintY is not float hint) { errors.Add("No known spot: " + d.Name); continue; }
            // Server X and Y become scene Z and minus X, in meters.
            float off = new Vector2(npc.WorldX + d.EqY * .3048f, npc.WorldZ - d.EqX * .3048f).Length();
            if (off > .1f && npc.Route == null) errors.Add($"{d.Name} is {off:0.0} m from the spot");
            if (Math.Abs(npc.WorldY - hint) > 1.3f) errors.Add($"{d.Name} floor {npc.WorldY:0.0}, expected {hint:0.0}");
            if (!Path.GetFileNameWithoutExtension(game.Actors.PortraitModel(npc.Id)?.SourcePath ?? "").StartsWith(d.ModelCode))
                errors.Add($"{d.Name} has no {d.ModelCode} model");
        }
        var left = game.Content.Zone.Npcs.Where(d => (d.IsGuildMaster || d.IsMerchant) && game.Content.FindNpc(d.Id) == null);
        GD.Print($"SERVICES {world.ZoneCode} {services.Length} placed, {errors.Count} issues, player {player}, not in the world: {string.Join(", ", left.Select(d => d.Name))}");
        foreach (string error in errors) GD.Print($"SERVICES {world.ZoneCode} {error}");
        if (world.ZoneCode == "butcher" && !game.Actors.BodyTextures(game.Content.Npcs.First(n => n.Def.ModelCode == "orc").Id).Contains("orcch0101.png"))
        {
            GD.Print("SERVICES butcher orc skin");
            return errors.Count + 1;
        }
        return errors.Count;
    }
}
