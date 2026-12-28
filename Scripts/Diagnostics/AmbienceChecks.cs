using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// The sounds of a zone. CAMP_CHECK_FEEL_ONLY=ambience with --zone. The reading and the playing are checked with made-up lists
/// and sounds, so that part needs no EverQuest. With an installation it also says what every zone has, and whether the zone's
/// fire sounds lie at its fires, which shows that places are read the right way around.
/// </summary>
internal static class AmbienceChecks
{
    internal static async Task<bool> Run(GameplaySession game, WorldSession world)
    {
        bool ok = true;
        void Check(bool good, string text) { GD.Print($"AMBIENCE {(good ? "ok  " : "FAIL")} {text}"); ok &= good; }
        async Task Wait(double seconds) => await game.ToSignal(game.GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

        // One bird by day with a cricket by night, one brook, one tune and one without a name.
        var bytes = new MemoryStream();
        using (var w = new BinaryWriter(bytes))
        {
            void Row(float x, float y, float z, float reach, int pause, int nightPause, int random, int day, int night, byte type, int volume)
            {
                w.Write(new byte[16]);
                foreach (float f in new[] { y, x, z, reach }) w.Write(f);
                foreach (int i in new[] { pause, nightPause, random, 0, day, night }) w.Write(i);
                w.Write(type); w.Write(new byte[3]);
                foreach (int i in new[] { volume, volume, 0, 0, 0, 0 }) w.Write(i);
            }
            Row(100, 200, 5, 80, 4000, 9000, 1000, 2, 1, 0, 0);
            Row(-10, 20, 0, 50, 0, 0, 0, 163, 0, 2, 600);
            Row(0, 0, 0, 500, 0, 0, 0, 1, 1, 1, 0);
            Row(0, 0, 0, 500, 0, 0, 0, 9, 0, 2, 0);
        }
        var old = ZoneEmitters.Classic(bytes.ToArray(), ["EMIT", "Cricket", "bird1.wav", "", "LOOP", "wind_lp1", "Brook"]);
        Check(old.Count == 2 && old[0] is { Day: "bird1", Night: "cricket", DayPause: 4, NightPause: 9, RandomPause: 1, Placed: false, Reach: 80, At: { X: 100, Y: 200 } }, "an old list: a bird by day, a cricket by night, no music");
        Check(old[1] is { Day: "brook", DayPause: 0, Placed: true } && Math.Abs(old[1].DayVolume - .501f) < .01f, "a brook that loops at half loudness");
        var late = ZoneEmitters.Later([";?,SoundFile", "2,Frogs.wav,0,2,0.5,500,500,1,10,20,30,5,60,0,70,3000,8000,0,0,0", "2,zone.mp3,0,0,1,0,0,0,0,0,0,5,60,0,70,0,0,0,0,0"]);
        Check(late is [{ Day: "", Night: "frogs", NightPause: 3, RandomPause: 5, Reach: 70, NightVolume: .5f }], "a new list: frogs by night");

        // Heard in the world.
        if (world.Player is not { } player || game.Sounds.Ambience == null) { Check(DisplayServer.GetName() == "headless", "without a screen nothing is loaded"); return ok; }
        var test = new ZoneAmbience(world) { Sounds = _ => new AudioStreamWav { Data = new byte[22050], Format = AudioStreamWav.FormatEnum.Format8Bits, MixRate = 22050 } };
        game.AddChild(test);
        var here = world.CameraRig.Camera.GlobalPosition;
        test.Place([new(default, 100, 10, true, "brook", 1, 0, "brook", 1, 0, 0), new(new(500, 0, 0), 100, 10, true, "far", 1, 0, "far", 1, 0, 0),
            new(default, 100, 100, false, "bird", 1, .1f, "cricket", 1, .1f, 0), new(default, 100, 100, false, "crowd", 1, 0, "owl", 1, .1f, 0), .. Enumerable.Repeat(new Emitter(new(60, 0, 0), 100, 10, true, "many", 1, 0, "many", 1, 0, 0), 30)],
            (x, y, z) => here + new Vector3(x, z, y) * .3f);
        GameClock.SkipTo(12);
        await Wait(2);
        var names = test.Heard.Select(h => h.Sound).ToList();
        Check(names.Contains("brook") && !names.Contains("far"), "what is near is heard, what is far is not");
        var brook = test.Heard.First(h => h.Sound == "brook");
        Check(brook.Gain is > .1f and <= 1f, $"and fades in, {brook.Gain:0.00} loud from {brook.Meters:0.0} m");
        Check(names.Count(n => n == "many") is > 0 and <= 10, $"{names.Count(n => n == "many")} of 30 loops in one spot play");
        async Task<bool> Hears(string name) { for (int i = 0; i < 40; i++) { if (test.Heard.Any(h => h.Sound == name)) return true; await Wait(.05); } return false; }
        Check(await Hears("bird"), "a bird sings by day");
        Check(await Hears("crowd"), "a crowd murmurs without a pause by day");
        GameClock.SkipTo(23);
        Check(await Hears("cricket"), "a cricket by night");
        Check(await Hears("owl") && test.Heard.All(h => h.Sound != "crowd"), "an owl now and then instead of the crowd");
        Check(world.Fire.Flames.Count == 0 || world.Fire.Flames.All(f => f.Base.DistanceTo(here) > 14) == (test.FiresHeard == 0), $"{test.FiresHeard} fires crackle near by");
        Check(world.Sky.Mood.Indoors || test.Wind > 0, $"the wind blows outdoors ({test.Wind:0.00})");
        test.QueueFree();

        var folders = EqObjectModels.SoundFolders(world.AssetsRoot);
        for (int i = 0; i < 100 && ClassicSounds.Shared == null; i++) await Wait(.1);
        if (ClassicSounds.Shared is not { Count: > 0 } sounds) { GD.Print("AMBIENCE no EverQuest here, the rest is skipped"); return ok; }
        var index = CampCheck.Shared.EqAssetsIndex.Load(world.AssetsRoot);
        int silent = 0;
        var missing = new SortedSet<string>();
        foreach (string code in index.Zones.Keys.Order())
        {
            var (all, from) = ZoneEmitters.Read(folders, code);
            var absent = all.SelectMany(e => new[] { e.Day, e.Night }).Where(n => n != "" && !sounds.Has(n)).ToHashSet();
            missing.UnionWith(absent);
            if (all.Count == 0) silent++;
            GD.Print($"AMBIENCE zone {code}: {all.Count} sounds, {all.Count(e => e.DayPause == 0)} loops, reach {(all.Count > 0 ? all.Min(e => e.Reach) : 0):0} to {(all.Count > 0 ? all.Max(e => e.Reach) : 0):0}, {absent.Count} names without a file, {Path.GetFileName(from)}");
            // Sounds of fire belong at fires. Only the zone that is loaded knows where its fires are.
            if (code != world.ZoneCode || world.Fire.Flames.Count == 0 || EqZoneMapper.TryLoad(world.AssetsRoot, code, world.Meta.UnitScale) is not { } map) continue;
            var fires = all.Where(e => e.Day.Contains("fire") || e.Day.Contains("torch")).ToList();
            if (fires.Count == 0) continue;
            foreach (var (way, turn) in new (string, Func<Emitter, Vector3>)[] { ("x y", e => map.ToWorld(e.At.X, e.At.Y, e.At.Z)), ("y x", e => map.ToWorld(e.At.Y, e.At.X, e.At.Z)),
                ("-x y", e => map.ToWorld(-e.At.X, e.At.Y, e.At.Z)), ("x -y", e => map.ToWorld(e.At.X, -e.At.Y, e.At.Z)), ("-x -y", e => map.ToWorld(-e.At.X, -e.At.Y, e.At.Z)), ("-y -x", e => map.ToWorld(-e.At.Y, -e.At.X, e.At.Z)) })
            {
                var off = fires.Select(e => world.Fire.Flames.Min(f => f.Base.DistanceTo(turn(e)))).Order().ToList();
                GD.Print($"AMBIENCE read as {way}: {fires.Count} fire sounds lie {off[off.Count / 2]:0.0} m from a flame at the median");
            }
        }
        GD.Print($"AMBIENCE {index.Zones.Count} zones, {silent} without sounds. No file for: {string.Join(" ", missing)}");
        return ok;
    }
}
