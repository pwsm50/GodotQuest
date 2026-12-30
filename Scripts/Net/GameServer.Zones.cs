using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck.Net;

// The zones that live on the server. One wakes when a player enters it and goes back to sleep some time after the last has left.
internal sealed partial class GameServer
{
    private const double SleepSeconds = 120, SaveSeconds = 120;
    /// <summary>The folder with the zones' ground, made on the computer that has EverQuest and copied to the server's.</summary>
    internal const string WorldFolder = "world";

    private readonly CmdLineOptions _opts;
    private readonly string _cache, _assets;
    private readonly Dictionary<string, SharedZone> _zones = new(StringComparer.Ordinal);
    private readonly HashSet<string> _waking = new(StringComparer.Ordinal);

    /// <summary>A copied world folder goes first, then whatever this computer has converted for its own game.</summary>
    private static (string Cache, string Assets) ZoneFolders(string folder, CmdLineOptions opts)
    {
        string own = Path.Combine(folder, WorldFolder);
        bool copied = Directory.Exists(Path.Combine(own, "cache"));
        return (EqAssetsIndex.ResolveCacheRoot(opts.Cache ?? (copied ? Path.Combine(own, "cache") : null)), EqAssetsIndex.ResolveAssetsRoot(opts.Assets ?? (copied ? Path.Combine(own, "assets") : null)));
    }

    private void CountZones()
    {
        int count = CacheLayout.ListConvertedZones(_cache).Count;
        // Where this computer has the game's files, the start script has just made them again. Copied ones have to be copied again.
        int old = Directory.Exists(_cache) ? Directory.GetDirectories(_cache).Count(d => File.Exists(Path.Combine(d, CacheFormat.ZoneMetaFileName))) - count : 0;
        if (count > 0 || old == 0) Print(count > 0 ? $"{count} zones have shared creatures."
            : "No zones are here, so players do not share creatures yet. docs/reference/online.md says how to copy them.");
        if (old > 0) Print($"{old} zones are from an older version, so players do not share creatures there. Prepare them again with server-files.cmd on the computer that has the game's files, and copy the folder \"{WorldFolder}\" here once more.");
    }

    /// <summary>Lets the player have the zone's creatures, as soon as it is awake.</summary>
    private void ShareZone(Guest guest)
    {
        string zone = guest.Zone;
        bool shared = WorldSession.CanServe(_cache, ZoneCopy.CodeOf(zone));
        Send(guest, Msg.Zone, w => w.Write(shared));
        guest.OwnCreatures = !shared;
        if (!shared) { Log($"There are no files for {ZoneName(zone)}, so {guest.Look?.Name} gets creatures of their own there. Prepare the zones for the server again."); return; }
        if (_zones.TryGetValue(zone, out var awake)) awake.Join(guest.Id, guest.Look!, guest.Move!.Value);
        else if (_waking.Add(zone)) _ = WakeAsync(zone);
    }

    private async Task WakeAsync(string zone)
    {
        SharedZone? awake = null;
        try { awake = await SharedZone.OpenAsync(this, _opts, _cache, _assets, zone, Path.Combine(_store.Folder, "zones"), SendZone); }
        catch (Exception ex) { GD.PushError($"The zone {zone} cannot be shared: {ex}"); }
        _waking.Remove(zone);
        _woke = true;
        if (awake != null)
        {
            if (!IsProcessing()) { CloseZone(awake); return; }
            _zones[zone] = awake;
            OpenCopy(awake);
            awake.IsApart = id => GuestOf(id) is { } guest && IsApart(guest);
            awake.MayDebug = id => _guests.Values.Any(g => g.Id == id && g.Account?.Debug == true);
            (awake.Allies, awake.Looter, awake.Graves) = (AlliesOf, LooterOf, id => GravesFor(id, zone));
            (awake.Judge, awake.JudgeEffect) = (Judge, Judge);
            awake.Game.HasCompany = id => _people.TryGetValue(id, out var person) && (PartyOf(person) != null || InRaid(person));
            awake.Credit = (npc, shares, looter, extra, left) => Credit(npc, zone, shares, looter, extra, left);
            awake.Auction = (npc, shares, looter, left, mythical, fought) => Auction(zone, npc, shares, looter, left, mythical, fought);
            awake.Slain = (npc, fought, most, items, corpse) => Slain(npc, zone, fought, most, items, corpse);
            (awake.LetsGo, awake.WhyNotLoot, awake.Moved) = (LetsGo, WhyNotLoot, MovedMythical);
            awake.Bought = (id, item, count) => { if (GuestOf(id) is { } buyer) RecordOf(buyer).Earned.Item(Now, item, count); };
            awake.Stole = (id, copper, item) => { if (GuestOf(id) is { } thief) { RecordOf(thief).Earned.Coins(Now, copper); RecordOf(thief).Earned.Item(Now, item); } };
            if (!ZoneCopy.Is(zone)) awake.Orders = (other, condition, value) => _zones.GetValueOrDefault(other)?.Obey(condition, value);
            Log($"{ZoneName(zone)} is awake with {awake.Creatures} creatures.");
        }
        foreach (var guest in _guests.Values.Where(g => g.Playing && !g.Underway && g.Zone == zone).ToList())
            if (awake != null) awake.Join(guest.Id, guest.Look!, guest.Move!.Value);
            else { guest.OwnCreatures = true; Send(guest, Msg.Zone, w => w.Write(false)); }
    }

    private void SendZone(ushort to, byte[] data, bool steady)
    {
        foreach (var guest in _guests.Values)
        {
            if (guest.Id != to || !guest.Playing) continue;
            if (steady && Brings(data)) Owe(guest, data);
            else Send(guest, data, steady);
            return;
        }
    }

    private void TickZones(double delta)
    {
        CampCheck.World.ZonePaths.Awake = _zones.Count;
        foreach (var zone in _zones.Values.ToList())
        {
            try { zone.Tick(delta); }
            catch (Exception ex)
            {
                // The rest of the server goes on. Players in this zone get creatures of their own.
                GD.PushError($"{ZoneName(zone.Zone)} had to stop: {ex}");
                _zones.Remove(zone.Zone);
                zone.Drop();
                if (RestCopy(zone.Zone, broken: true)) continue;
                foreach (var guest in _guests.Values.Where(g => g.Playing && g.Zone == zone.Zone)) { guest.OwnCreatures = true; Send(guest, Msg.Zone, w => w.Write(false)); }
                continue;
            }
            if (ZoneCopy.Is(zone.Zone) ? zone.Empty < CopySeconds : zone.Empty < SleepSeconds && !IsOneTooMany(zone)) continue;
            _zones.Remove(zone.Zone);
            CloseZone(zone);
            ShortPauses.SweepSoon();
            if (RestCopy(zone.Zone)) continue;
            Log($"{ZoneName(zone.Zone)} sleeps.");
        }
        TickCopies();
        // What somebody has put down, taken or sold is on the disk before their game says so, or soon after.
        foreach (var zone in _zones.Values) zone.SaveChanged(delta);
        // One in each round, so that several zones do not hold up the server together.
        if (_zones.Values.MaxBy(z => z.Unsaved) is { } oldest && oldest.Unsaved >= SaveSeconds) oldest.Save();
    }

    private void CloseZone(SharedZone zone)
    {
        // The others are still saved.
        try { zone.Close(); }
        catch (Exception ex) { GD.PushError($"{ZoneName(zone.Zone)} could not be closed: {ex}"); }
    }

    private void CloseZones()
    {
        foreach (var zone in _zones.Values) CloseZone(zone);
        _zones.Clear();
    }

    private void ListZones()
    {
        if (_zones.Count == 0) Print("Every zone sleeps.");
        foreach (var zone in _zones.Values) Print($"  {ZoneName(zone.Zone)}: {zone.Creatures} creatures, {_guests.Values.Count(g => g.Playing && g.Zone == zone.Zone)} players");
    }
}
