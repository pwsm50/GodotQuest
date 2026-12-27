using CampCheck.Game;
using CampCheck.Game.Characters;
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
    private readonly record struct Look(RaceId Race, ClassId Class, GenderId Gender, int Face);

    /// <summary>More than are ever wanted at once, so going back is quick too.</summary>
    private const int CastsKept = 72;
    private const int Workers = 2;

    private readonly Node _host;
    private readonly CmdLineOptions _opts;
    private readonly string _cache;
    private readonly Dictionary<string, Lazy<Dictionary<string, WorldSession>>> _sets = new();
    private readonly Dictionary<Look, Task<Cast?>> _casts = new();
    private readonly List<Look> _recent = new();
    private readonly HashSet<string> _converted = new();
    private List<Look> _order = new();
    private int _working;
    private bool _closed;

    internal StageLibrary(Node host, CmdLineOptions opts)
    {
        (_host, _opts, _cache) = (host, opts, EqAssetsIndex.ResolveCacheRoot(opts.Cache));
        foreach (var zone in StartLocationResolver.All.Values.GroupBy(s => EqAssetsIndex.CleanKey(s.ZoneCode)))
        {
            var starts = zone.ToList();
            _sets[zone.Key] = new(() => WorldSession.MakeSets(host, opts, starts));
        }
    }

    internal int Waiting => _order.Count(l => !_casts.TryGetValue(l, out var made) || !made.IsCompleted);

    internal bool Converted(CharacterDraft draft) => IsConverted(Zone(Of(draft)));

    private bool IsConverted(string zone) => _converted.Contains(zone) || CacheLayout.IsCacheCurrent(_cache, zone) && _converted.Add(zone);

    /// <summary>The character if they are ready, or null.</summary>
    internal Cast? Ready(CharacterDraft draft) => _casts.TryGetValue(Of(draft), out var made) && made.IsCompletedSuccessfully ? made.Result : null;

    /// <summary>The character, made now if need be. Null when they cannot be shown on a set.</summary>
    internal Task<Cast?> Get(CharacterDraft draft)
    {
        var look = Of(draft);
        _recent.Remove(look);
        _recent.Add(look);
        return _casts.TryGetValue(look, out var made) ? made : Make(look, EngineWork.Run);
    }

    /// <summary>Makes ready whatever is one click away from this choice.</summary>
    internal void Focus(CharacterDraft draft)
    {
        var now = Of(draft);
        var other = now.Gender == GenderId.Male ? GenderId.Female : GenderId.Male;
        var order = new List<Look> { now, Fit(now with { Gender = other }) };
        var races = Enum.GetValues<RaceId>().Select(race => Fit(now with { Race = race })).ToList();
        order.AddRange(races);
        order.AddRange(CharacterCreationRules.GetFaces(now.Race, now.Gender).Select(face => now with { Face = face }));
        order.AddRange(CharacterCreationRules.GetAvailableClasses(now.Race).Select(c => now with { Class = c }));
        order.AddRange(races.Select(look => Fit(look with { Gender = other })));
        _order = order.Distinct().ToList();
        while (_working < Workers) if (!Next()) break;
    }

    /// <summary>What the creation screen makes of a choice, see CharacterCreationPage.Pick.</summary>
    private static Look Fit(Look look)
    {
        if (!CharacterCreationRules.GetAvailableClasses(look.Race).Contains(look.Class)) look = look with { Class = CharacterCreationRules.GetDefaultClass(look.Race) };
        var faces = CharacterCreationRules.GetFaces(look.Race, look.Gender);
        return faces.Contains(look.Face) ? look : look with { Face = faces[0] };
    }

    private static Look Of(CharacterDraft draft) => new(draft.Race, draft.Class, draft.Gender, draft.FaceIndex);
    private static string Zone(Look look) => EqAssetsIndex.CleanKey(StartLocationResolver.Get(look.Race, look.Class).ZoneCode);

    private bool Next()
    {
        if (_closed || EngineWork.Closing.IsCancellationRequested) return false;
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
        _working++;
        try { await Make(look, EngineWork.RunQuietly); }
        finally { _working--; }
        Tidy();
        Next();
    }

    private Task<Cast?> Make(Look look, Func<Func<Cast?>, Task<Cast?>> run)
    {
        var draft = new CharacterDraft { Name = "Newcomer", Race = look.Race, Class = look.Class, Gender = look.Gender, FaceIndex = look.Face };
        draft.Deity = CharacterCreationRules.GetAvailableDeities(look.Race, look.Class)[0];
        draft.SetBonus(StatId.Stamina, CharacterCreationRules.BonusAttributePoints);
        var start = StartLocationResolver.Get(look.Race, look.Class);
        var sets = _sets[Zone(look)];
        return _casts[look] = run(() =>
        {
            try { return sets.Value[WorldSession.PlaceKey(start)].MakeCast(draft); }
            catch (Exception ex)
            {
                GD.PushWarning($"EverQuest: no set for {look}: {ex.Message}");
                return null;
            }
        });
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
                if (!zone.IsValueCreated) continue;
                foreach (var set in zone.Value.Values)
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
