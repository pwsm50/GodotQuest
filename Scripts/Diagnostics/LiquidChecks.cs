using CampCheck.Game;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Drops the player into the water, slime or lava of whichever zone is loaded, at several places. CAMP_CHECK_FEEL_ONLY=liquid.</summary>
internal static class LiquidChecks
{
    /// <summary>Asks the volumes of every zone about the places tools/build-water-gaps.cjs wrote, without loading a world. CAMP_CHECK_LIQUIDS=file.</summary>
    internal static bool RunAll(string file, string assetsRoot)
    {
        const float Scale = 3.048f;
        int places = 0, dry = 0;
        var zones = File.ReadLines(file).Select(l => l.Split('\t')).GroupBy(c => c[0]).ToList();
        foreach (var zone in zones)
        {
            var water = ZoneRegions.TryLoad(assetsRoot, zone.Key, Scale) is { HasWater: true } r ? r : null;
            float N(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
            var wrong = zone.Where(c => water?.Contains(new Vector3(N(c[1]), N(c[2]), N(c[3])) * Scale) != true).ToList();
            places += zone.Count();
            dry += wrong.Count;
            if (wrong.Count > 0) GD.Print($"LIQUID FAIL {zone.Key}: {wrong.Count} of {zone.Count()} places are dry, such as {string.Join(' ', wrong[0])}");
        }
        GD.Print($"LIQUID finished: {zones.Count} zones, {places} places, {dry} dry");
        return places > 0 && dry == 0;
    }

    internal static async Task<bool> Run(GameplaySession game, WorldSession world)
    {
        var spots = LavaChecks.Spots(world, world.Water is { } w ? w.Contains : null).Where(s => s.Top - s.Bed.Y > 2.5f).ToList();
        if (spots.Count == 0) { GD.Print($"LIQUID ok   {world.ZoneCode}: nothing deep enough to swim in, any liquid at all: {world.Water != null}"); return true; }
        var player = world.Player!;
        game.Character.DebugUnkillable = true;
        player.SetTestInput(Vector2.Zero);
        // Places far apart from each other, so that every pool gets its turn before the big ones get a second.
        var tried = new List<(Vector3 Bed, float Top)> { spots[0] };
        while (tried.Count < Math.Min(8, spots.Count)) tried.Add(spots.MaxBy(s => tried.Min(t => t.Bed.DistanceTo(s.Bed))));
        int held = 0;
        foreach (var (bed, top) in tried)
        {
            player.TeleportTo(new Vector3(bed.X, top - 1.6f, bed.Z));
            await game.ToSignal(game.GetTree().CreateTimer(1.2), SceneTreeTimer.SignalName.Timeout);
            float sank = top - player.GlobalPosition.Y;
            bool good = player.IsSwimming && sank < 4f;
            if (good) held++;
            GD.Print($"LIQUID {(good ? "ok  " : "FAIL")} {world.ZoneCode} at {bed}, {top - bed.Y:F1} m deep: swimming {player.IsSwimming}, {sank:F1} m under the surface after 1.2 s");
        }
        GD.Print($"LIQUID finished {world.ZoneCode}: {held} of {tried.Count} places hold");
        return held == tried.Count;
    }
}
