using CampCheck.Game.Content;
using CampCheck.Shared;
using CampCheck.World;
using Godot;
using Book = CampCheck.Game.Content.Bestiary;

namespace CampCheck.UI;

// The map with the creature's places.
internal sealed partial class BestiaryWindow
{
    private const int MostMaps = 3;
    /// <summary>What the map of a zone needs. Without terrain the places still stand where the server's coordinates put them.</summary>
    private sealed record Sheet(string Zone, ZoneMap? Map, EqZoneMapper? Places, Vector3 Focus);
    private readonly List<Sheet> _sheets = [];
    private Task<Sheet>? _drawing;
    private Sheet? _sheet;
    private int _spot = -1;
    /// <summary>The way of each place, or null where it stands still.</summary>
    private readonly List<SpawnMapView.Trail?> _ways = [];

    /// <summary>The zone on the map. In a joined zone the creatures of its old zones are shown on the whole of it.</summary>
    private string MapZone => _open!.Mob.Zone is var zone && JoinedZones.Holds(_game.Zone(), zone) ? _game.Zone() : zone;

    private void AskForMap()
    {
        string zone = MapZone;
        _sheet = _sheets.Find(s => s.Zone == zone);
        if (_sheet != null || _drawing != null) return;
        var (cache, assets, here) = _game.Maps();
        bool own = zone == _game.Zone();
        _drawing = EngineWork.Run(() => Draw(zone, cache, assets, own ? here : null));
    }

    private static Sheet Draw(string zone, string cache, string assets, Task<ZoneMap>? here)
    {
        try
        {
            if (!CacheLayout.IsCacheCurrent(cache, zone)) return new(zone, null, null, Vector3.Zero);
            var meta = ZoneCacheReader.LoadMeta(cache, zone);
            var places = EqZoneMapper.TryLoad(assets, zone, meta.UnitScale);
            // Without the way from the server's coordinates to ours, nothing could be put on the terrain.
            if (places == null) return new(zone, null, null, Vector3.Zero);
            string dir = ZoneCacheReader.ZoneDir(cache, zone);
            var map = here is { IsCompletedSuccessfully: true } ? here.Result
                : ZoneMap.Build(ZoneCacheReader.ReadCellFiles(dir, meta), meta, dir, assets, ZoneRegions.TryLoad(assets, zone, meta.UnitScale));
            return new(zone, map, places, new(meta.Focus.X, meta.Focus.Y, meta.Focus.Z));
        }
        catch (Exception ex)
        {
            GD.PushWarning($"EverQuest: no map of {zone} for the bestiary ({ex.Message}).");
            return new(zone, null, null, Vector3.Zero);
        }
    }

    private void MapDrawn()
    {
        var sheet = _drawing!.Result;
        _drawing = null;
        _sheets.Insert(0, sheet);
        while (_sheets.Count > MostMaps) _sheets.RemoveAt(_sheets.Count - 1);
        if (_open == null) return;
        if (sheet.Zone != MapZone) { AskForMap(); if (_sheet == null) return; }
        else _sheet = sheet;
        if (_page == Page.Spawns) PlaceMarks();
    }

    private Vector3 WorldOf(float x, float y, float z, string? from = null)
    {
        if (_open != null && JoinedZones.Find(MapZone)?.Part(from ?? _open.Mob.Zone) is { } part) (x, y) = (x + part.ShiftX, y + part.ShiftY);
        return _sheet?.Places is { } places ? places.ToWorld(x, y, z) : new Vector3(-y, z, x) * .3048f;
    }

    private Vector3? WorldOf(NpcDef def)
        => def.HasEqCoords ? WorldOf(def.EqX, def.EqY, def.EqZ) : _sheet?.Map != null ? _sheet.Focus + new Vector3(def.OffsetX, def.GroundHintY is { } y ? y - _sheet.Focus.Y : 0, def.OffsetZ) : null;

    private static Vector2 Flat(Vector3 at) => ZoneMap.Flat(at.X, at.Z);

    private void PlaceMarks()
    {
        _spot = -1;
        _guide.Hide();
        if (_open == null || _open.Places == 0) return;
        string zone = MapZone;
        var exits = _sheet?.Map?.Exits.Select(e => (Flat(e.At), "To " + ZoneExits.NameOf(e.To))).ToArray() ?? [];
        _map.SetZone(_sheet?.Map, ZoneMood.Of(zone).Indoors, (JoinedZones.Find(zone)?.Parts.Select(p => p.Code) ?? [zone]).SelectMany(z => Book.Everyone(z).Select(n => Flat(WorldOf(n.EqX, n.EqY, n.EqZ, z)))).ToArray(), exits);
        var marks = new List<SpawnMapView.Mark>();
        var known = new Dictionary<string, SpawnMapView.Trail>();
        _ways.Clear();
        for (int i = 0; i < _open.Sets.Count; i++)
            foreach (var spot in _open.Sets[i].Spots)
            {
                var at = WorldOf(spot.Def) ?? Vector3.Zero;
                marks.Add(new(Flat(at), at.Y, spot.Known ? spot.Loc : "Estimated", i));
                if (spot.Route is { Points.Count: > 1 } route && !known.ContainsKey(route.Id))
                {
                    var stops = route.Points.Where(p => p.EqWaypoint != null).Select(p => Flat(WorldOf(p.EqWaypoint![0], p.EqWaypoint[1], p.EqWaypoint[2]))).ToArray();
                    if (stops.Length > 1) known[route.Id] = new(stops, false);
                }
                else if (spot.Route == null && spot.Def.Point?.Group.Box is { } box && !known.ContainsKey(string.Join(',', box)))
                    known[string.Join(',', box)] = new([.. new[] { (box[0], box[2]), (box[1], box[2]), (box[1], box[3]), (box[0], box[3]) }.Select(c => Flat(WorldOf(c.Item1, c.Item2, spot.Def.EqZ)))], true);
                _ways.Add(known.GetValueOrDefault(spot.Route?.Id ?? (spot.Def.Point?.Group.Box is { } frame ? string.Join(',', frame) : "")));
            }
        _map.SetSpots([.. marks], AllWays());
        _map.SetYou(_you = null);
        FollowPlayer();
    }

    private List<SpawnMapView.Trail> AllWays() => _ways.OfType<SpawnMapView.Trail>().Distinct().ToList();

    private (Vector2, float)? _you;

    private void FollowPlayer()
    {
        // Their own place helps to find the way. No creature is shown.
        var now = _open != null && MapZone == _game.Zone() && _sheet?.Map != null && _game.Stands() is var (feet, yaw) ? (Flat(feet), yaw) : ((Vector2, float)?)null;
        if (now is { } a && _you is { } b && a.Item1.DistanceSquaredTo(b.Item1) < .04f && MathF.Abs(a.Item2 - b.Item2) < .02f || now == null && _you == null) return;
        _map.SetYou(_you = now);
    }

    private void Choose(int spot, bool fromMap = false)
    {
        _spot = spot;
        if (!fromMap) { if (spot < 0) { _map.Choose(-1); _map.Whole(); } else _map.Choose(spot); }
        // Many ways across each other say little, so a chosen place shows only its own.
        _map.SetTrails(spot < 0 ? AllWays() : _ways[spot] is { } own ? [own] : []);
        foreach (var grid in _grids) grid.Choose(spot);
        if (fromMap && _grids.Find(g => spot >= g.First && spot < g.First + g.Count) is { } at)
            _bodyScroll.ScrollVertical = (int)(at.Position.Y + at.SpotOf(spot).Y - _bodyScroll.Size.Y / 2);
        _guide.Visible = spot >= 0 && _sheet?.Map != null && MapZone == _game.Zone();
    }

    private void Guide()
    {
        if (_spot < 0 || _open == null) return;
        if (WorldOf(_open.Sets.SelectMany(s => s.Spots).ElementAt(_spot).Def) is { } at) _game.Guide(at);
    }
}
