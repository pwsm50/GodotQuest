using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck;

/// <summary>
/// Everyone the create character screen may be asked for next, made ahead on other threads: first the other gender, then
/// the other races, faces and classes. Showing one of them then only takes a frame.
/// </summary>
internal sealed class StageLibrary
{
    private readonly record struct Look(RaceId Race, ClassId Class, GenderId Gender, int Face, DeityId Deity, Outfit Outfit, int Era);

    /// <summary>More than are ever wanted at once, so going back is quick too.</summary>
    private const int CastsKept = 72;
    /// <summary>On the create screen every spare core helps. At character select the picture must stay smooth and entering comes first.</summary>
    private static readonly int MostWorkers = Math.Clamp(System.Environment.ProcessorCount / 2, 2, 4);

    private static readonly int WorkersAside = System.Environment.ProcessorCount >= 8 ? 2 : 1;

    private readonly Node _host;
    private readonly CmdLineOptions _opts;
    private readonly string _cache;
    private readonly Dictionary<string, WorldSession.Starts> _sets = new();
    private readonly Dictionary<Look, Task<Cast?>> _casts = new();
    private readonly List<Look> _recent = new();
    private readonly HashSet<string> _converted = new();
    private List<Look> _order = new();
    private readonly List<Job> _jobs = new();
    private bool _closed, _paused, _aside;
    private int _awaited;

    /// <summary>Something that is made ahead. Its thread gives way to the game until somebody waits for it.</summary>
    private sealed class Job(Look look)
    {
        internal readonly Look Look = look;
        internal volatile Thread? Thread;
        internal volatile bool Wanted;
    }

    internal StageLibrary(Node host, CmdLineOptions opts)
    {
        (_host, _opts, _cache) = (host, opts, EqAssetsIndex.ResolveCacheRoot(opts.Cache));
        foreach (var zone in StartLocationResolver.Everywhere.GroupBy(s => EqAssetsIndex.CleanKey(s.ZoneCode)))
            _sets[zone.Key] = new(host, opts, zone.Key, zone.ToList());
    }

    internal int Waiting => _order.Count(l => !_casts.TryGetValue(l, out var made) || !made.IsCompleted);

    /// <summary>True while another race is still being made ahead, or could be.</summary>
    internal bool Busy => !_closed && !_paused && _jobs.Count > 0;

    /// <summary>Starts nothing new while this is true, because something else needs the computer.</summary>
    internal bool Paused
    {
        set
        {
            _paused = value;
            Fill();
        }
    }

    /// <summary>Another zone has been converted, so there may be more to do.</summary>
    internal void Continue() => Fill();

    internal bool Converted(CharacterDraft draft) => IsConverted(Zone(Of(draft, PreviewGear.Usual)));

    private bool IsConverted(string zone) => _converted.Contains(zone) || CacheLayout.IsCacheCurrent(_cache, zone) && _converted.Add(zone);

    /// <summary>The character if they are ready, or null.</summary>
    internal Cast? Ready(CharacterDraft draft, Outfit outfit) => _casts.TryGetValue(Of(draft, outfit), out var made) && made.IsCompletedSuccessfully ? made.Result : null;

    /// <summary>The character, made now if need be. Null when they cannot be shown on a set.</summary>
    internal Task<Cast?> Get(CharacterDraft draft, Outfit outfit)
    {
        var look = Of(draft, outfit);
        _recent.Remove(look);
        _recent.Add(look);
        if (!_casts.TryGetValue(look, out var made))
        {
            made = Make(look, null);
            _ = Awaited(made);
            return made;
        }
        // Whoever works on it, or keeps its zone busy, now does so at full speed.
        foreach (var job in _jobs)
            if (job.Look == look || Zone(job.Look) == Zone(look)) Hurry(job);
        return made;
    }

    /// <summary>Nothing new is made ahead while somebody waits for this one.</summary>
    private async Task Awaited(Task made)
    {
        _awaited++;
        try { await made; }
        finally { _awaited--; }
        Fill();
    }

    private static void Hurry(Job job)
    {
        job.Wanted = true;
        try { if (job.Thread is { IsAlive: true } thread) thread.Priority = ThreadPriority.Normal; }
        // It came to its end in this moment.
        catch (ThreadStateException) { }
    }

    /// <summary>Makes ready whatever is one click away from this choice.</summary>
    /// <param name="aside">Only the races, and with less effort, while another character is on screen.</param>
    internal void Focus(CharacterDraft draft, Outfit outfit, bool aside = false)
    {
        _aside = aside;
        var now = Of(draft, outfit);
        var other = now.Gender == GenderId.Male ? GenderId.Female : GenderId.Male;
        // The page keeps the deity as long as it can, see CharacterCreationPage.Sanitize.
        Look As(RaceId race, ClassId profession, GenderId gender, int face)
        {
            if (!CharacterCreationRules.GetAvailableClasses(race).Contains(profession)) profession = CharacterCreationRules.GetDefaultClass(race);
            var faces = CharacterCreationRules.GetFaces(race, gender);
            return Same(new Look(race, profession, gender, faces.Contains(face) ? face : faces[0], draft.Deity, now.Outfit, now.Era));
        }
        var order = new List<Look> { now, As(now.Race, now.Class, other, now.Face) };
        var races = CharacterCreationRules.GetAvailableRaces();
        order.AddRange(races.Select(race => As(race, now.Class, now.Gender, now.Face)));
        if (aside)
        {
            _order = order.Distinct().ToList();
            Fill();
            return;
        }
        order.AddRange(Enum.GetValues<Outfit>().Where(o => PreviewGear.WhyClosed(o) == null).Select(o => Of(draft, o)));
        order.AddRange(CharacterCreationRules.GetFaces(now.Race, now.Gender).Select(face => now with { Face = face }));
        order.AddRange(CharacterCreationRules.GetAvailableClasses(now.Race).Select(c => As(now.Race, c, now.Gender, now.Face)));
        order.AddRange(CharacterCreationRules.GetAvailableDeities(now.Race, now.Class).Select(god => Same(now with { Deity = god })));
        order.AddRange(races.Select(race => As(race, now.Class, other, now.Face)));
        _order = order.Distinct().ToList();
        Fill();
    }

    private void Fill()
    {
        while (_jobs.Count < (_aside ? WorkersAside : MostWorkers)) if (!Next()) break;
        WorldTextures.OnlySeen = Busy;
    }

    // The gear of a legend depends on the open expansions, which the host can change meanwhile.
    private static Look Of(CharacterDraft draft, Outfit outfit) => Same(new Look(draft.Race, draft.Class, draft.Gender, draft.FaceIndex, draft.Deity, outfit, outfit == Outfit.Legend ? Expansions.Open : 0));

    /// <summary>One look for all deities that start at the same spot. It names the first of them.</summary>
    private static Look Same(Look look)
    {
        var gods = CharacterCreationRules.GetAvailableDeities(look.Race, look.Class);
        string place = WorldSession.PlaceKey(Start(gods.Contains(look.Deity) ? look : look with { Deity = gods[0] }));
        return look with { Deity = gods.First(god => WorldSession.PlaceKey(Start(look with { Deity = god })) == place) };
    }

    private static StartLocationDef Start(Look look)
        => StartLocationResolver.Get(new CharacterDraft { Race = look.Race, Class = look.Class, Deity = look.Deity, DeityHome = true });

    private static string Zone(Look look) => EqAssetsIndex.CleanKey(Start(look).ZoneCode);

    private bool Next()
    {
        if (_closed || _paused || _awaited > 0 || EngineWork.Closing.IsCancellationRequested) return false;
        foreach (var look in _order)
        {
            if (_casts.ContainsKey(look) || !IsConverted(Zone(look))) continue;
            _ = Work(look);
            return true;
        }
        return false;
    }

    private async Task Work(Look look)
    {
        var job = new Job(look);
        _jobs.Add(job);
        try { await Make(look, job); }
        finally { _jobs.Remove(job); }
        Tidy();
        Fill();
    }

    private Task<Cast?> Make(Look look, Job? job)
    {
        var draft = new CharacterDraft { Name = "Newcomer", Race = look.Race, Class = look.Class, Gender = look.Gender, FaceIndex = look.Face, Deity = look.Deity, DeityHome = true };
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var start = Start(look);
        var sets = _sets[Zone(look)];
        // Together they take no more of a frame than one would.
        int share = _aside ? WorkersAside : 1;
        string assets = EqAssetsIndex.ResolveAssetsRoot(_opts.Assets);
        // Somebody waits: the place and the body at once.
        if (job == null)
            return _casts[look] = EngineWork.Run(() => Guarded(() =>
            {
                NearMobTemplate? body = null;
                WorldSession set = null!;
                Parallel.Invoke(() => set = sets.Get(start), () => body = WorldSession.MakeBody(draft, assets));
                return set.MakeCast(draft, look.Outfit, body);
            }));
        return _casts[look] = EngineWork.RunQuietly(() =>
        {
            job.Thread = Thread.CurrentThread;
            if (job.Wanted) Thread.CurrentThread.Priority = ThreadPriority.Normal;
            return Guarded(() => Pace.Gently(() => sets.Get(start).MakeCast(draft, look.Outfit), () => job.Wanted, share));
        });

        Cast? Guarded(Func<Cast?> make)
        {
            try { return make(); }
            catch (Exception) when (EngineWork.Closing.IsCancellationRequested) { return null; }
            catch (Exception ex)
            {
                GD.PushWarning($"EverQuest: no set for {look}: {ex.Message}");
                return null;
            }
        }
    }

    private void Tidy()
    {
        foreach (var look in _casts.Keys.Where(l => !_order.Contains(l) && !_recent.TakeLast(12).Contains(l)).ToList())
        {
            if (_casts.Count <= CastsKept) return;
            if (!_casts[look].IsCompletedSuccessfully || _casts[look].Result is { } cast && cast.World.Player == cast.Player) continue;
            _casts[look].Result?.Free();
            _casts.Remove(look);
        }
    }

    /// <summary>Frees everything but the character who enters the game, and their zone.</summary>
    internal void Close(WorldSession? keep)
    {
        if (_closed) return;
        _closed = true;
        WorldTextures.OnlySeen = false;
        _ = Free();

        async Task Free()
        {
            // Not in one go, since the game may be running already.
            foreach (var made in _casts.Values.ToList())
            {
                if (await made is not { } cast || keep != null && cast.Player == keep.Player) continue;
                if (cast.World.Player == cast.Player) cast.World.ClearSet();
                cast.Free();
                await Pause();
            }
            foreach (var zone in _sets.Values)
            {
                foreach (var set in zone.Made)
                {
                    if (set == keep) continue;
                    set.DropRest();
                    set.DisposeWorld();
                    await Pause();
                }
            }
        }

        async Task Pause()
        {
            if (GodotObject.IsInstanceValid(_host) && _host.IsInsideTree()) await _host.ToSignal(_host.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
    }
}
