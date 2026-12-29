using CampCheck.Game.Content;
using Godot;

namespace CampCheck.Net;

// Private copies of raids. The server opens them, knows who belongs to each, and keeps how long everyone waits after a victory.
// docs/reference/raid-copies.md.
internal sealed partial class GameServer
{
    /// <summary>Whoever may enter has this long to load the zone.</summary>
    private const double CopyOpenSeconds = 180;

    private sealed class Copy(string place, RaidGate gate)
    {
        internal readonly string Place = place;
        internal readonly RaidGate Gate = gate;
        /// <summary>The characters who may be in it.</summary>
        internal readonly HashSet<string> Members = [];
        /// <summary>Bosses that whoever opened it has to wait for.</summary>
        internal int[] Absent = [];
        /// <summary>Who was there while a boss fought.</summary>
        internal readonly Dictionary<int, HashSet<string>> Fought = [];
        internal readonly HashSet<int> Fallen = [];
        internal double EnterBy;
        internal bool Opened;
    }

    private readonly Dictionary<string, Copy> _copies = new(StringComparer.Ordinal);
    private double _copyRound;

    /// <summary>An empty copy closes after this. The checks do not wait that long.</summary>
    private static double CopySeconds => double.TryParse(OS.GetEnvironment("CAMPCHECK_COPY_SECONDS"), out double short_) ? short_ : RaidCopies.KeptSeconds;

    private IReadOnlyDictionary<int, long>? WaitsOf(Guest guest) => guest.Account?.Debug == true ? null : _store.RaidWaits.GetValueOrDefault(guest.Character);

    private void AskForCopy(Guest guest, string key, bool able)
    {
        if (guest.Look == null) return;
        string place = "";
        string? problem = null;
        if (RaidGates.Of(key) is not { } gate || !gate.Whole && guest.Zone != gate.Out.Zone) problem = "You are not at that entrance.";
        else if (WhyClosed(guest, guest.Zone, gate.Zone) is { } closed) problem = closed;
        else if (gate.Whole && guest.Account?.Debug != true && PlaneAccess.TooLow(gate.Zone, guest.Look.Level) is { } low) problem = low;
        else if (!WorldSession.CanServe(_cache, gate.Zone)) problem = "The server has no files for this zone, so nobody can enter it in private.";
        else
        {
            var friends = AlliesOf(guest.Id).Where(id => id != guest.Id).Select(id => GuestOf(id)?.Character).OfType<string>().ToHashSet();
            // Where friends are right now, then the one that they and the player know, then any of the friends', and at last the player's own.
            var copy = _copies.Values.Where(c => c.Gate == gate && (c.Members.Contains(guest.Character) || c.Members.Overlaps(friends)))
                .OrderByDescending(c => PresentIn(c).Count(friends.Contains)).ThenByDescending(c => c.Members.Count(friends.Contains))
                .ThenByDescending(c => c.Members.Contains(guest.Character)).ThenByDescending(c => ZoneCopy.MadeAt(c.Place)).FirstOrDefault();
            var waits = RaidCopies.Waits(gate, WaitsOf(guest));
            if (copy != null)
            {
                bool Lives(int boss) => gate.Later.Any(s => s.Boss == boss) ? !copy.Fallen.Contains(boss) : _zones.TryGetValue(copy.Place, out var zone) ? zone.Game.IsAliveHere(boss) : !copy.Absent.Contains(boss);
                // Somebody may help with what they need not wait for, and look at what is already beaten.
                var alive = gate.Bosses.Where(Lives).ToList();
                if (alive.Count > 0 && waits.Where(w => alive.Contains(w.Boss)).ToList() is var still && still.Count == alive.Count) problem = RaidCopies.Wait(gate, still);
            }
            else if (RaidCopies.WhyNotOpen(gate, WaitsOf(guest)) is { } no) problem = no;
            else if (!able) problem = RaidCopies.Lacks(gate);
            else if (_store.Settings.MostCopies > 0 && _copies.Count >= _store.Settings.MostCopies) problem = "The host allows no more private raids at the moment.";
            else
            {
                copy = new Copy(ZoneCopy.Make(gate), gate) { Absent = [.. waits.Select(w => w.Boss)] };
                _copies[copy.Place] = copy;
                Log($"{guest.Look.Name} opens {gate.Name} in private.");
            }
            if (problem == null)
            {
                copy!.Members.Add(guest.Character);
                copy.EnterBy = Now + CopyOpenSeconds;
                place = copy.Place;
                // It wakes while the player is still loading.
                if (!_zones.ContainsKey(place) && _waking.Add(place)) _ = WakeAsync(place);
            }
        }
        Send(guest, Msg.CopyOpen, w => { w.Write(place); w.Write(problem ?? ""); });
    }

    /// <summary>Why a character may not be in this private copy, or null.</summary>
    private string? WhyNotCopy(string character, string place)
        => !ZoneCopy.Is(place) || _copies.TryGetValue(place, out var copy) && copy.Members.Contains(character) ? null : RaidCopies.Gone;

    /// <summary>A copy has just woken up.</summary>
    private void OpenCopy(SharedZone zone)
    {
        if (!_copies.TryGetValue(zone.Zone, out var copy)) return;
        copy.Opened = true;
        zone.Game.RemoveBosses(copy.Absent);
        zone.Game.Content.NpcKilled += (npc, _) => BossFell(copy, npc.Def.NpcTypeId);
        zone.Game.CopyWon += boss => BossFell(copy, boss);
    }

    private IEnumerable<string> PresentIn(Copy copy) => _guests.Values.Where(g => g.Playing && g.Zone == copy.Place).Select(g => g.Character);

    private void TickCopies()
    {
        if (_copyRound > Now) return;
        _copyRound = Now + 1;
        foreach (var copy in _copies.Values.ToList())
        {
            if (!_zones.TryGetValue(copy.Place, out var zone))
            {
                // It could not be opened.
                if (!_waking.Contains(copy.Place) && copy.EnterBy < Now) EndCopy(copy.Place);
                continue;
            }
            foreach (int boss in copy.Gate.Bosses)
            {
                if (!zone.Game.FightsHere(boss)) copy.Fought.Remove(boss);
                else if (copy.Fought.TryGetValue(boss, out var there)) there.UnionWith(PresentIn(copy));
                else copy.Fought[boss] = PresentIn(copy).ToHashSet();
            }
        }
    }

    private void BossFell(Copy copy, int boss)
    {
        if (!copy.Gate.Bosses.Contains(boss)) return;
        copy.Fallen.Add(boss);
        var all = PresentIn(copy).ToHashSet();
        if (copy.Fought.Remove(boss, out var fought)) all.UnionWith(fought);
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), until = RaidCopies.Until(_store.Settings.RaidWaitHours);
        foreach (string character in all)
        {
            if (!_store.RaidWaits.TryGetValue(character, out var waits)) _store.RaidWaits[character] = waits = [];
            waits[boss] = until;
        }
        foreach (var (character, waits) in _store.RaidWaits.ToList())
        {
            foreach (int old in waits.Where(w => w.Value < now).Select(w => w.Key).ToList()) waits.Remove(old);
            if (waits.Count == 0) _store.RaidWaits.Remove(character);
        }
        _store.SaveRaidWaits();
        foreach (var guest in _guests.Values.Where(g => g.Playing && all.Contains(g.Character))) TellWaits(guest);
        Log($"A raid boss has fallen in {ZoneName(copy.Place)}. {all.Count} players took part.");
    }

    private void TellWaits(Guest guest)
    {
        var waits = _store.RaidWaits.GetValueOrDefault(guest.Character) ?? [];
        Send(guest, Msg.RaidWaits, w => { w.Write(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()); w.Write((ushort)waits.Count); foreach (var (boss, until) in waits) { w.Write(boss); w.Write(until); } });
    }

    /// <summary>A copy is gone. Every game moves the corpses out that lay in it. False when this is no copy.</summary>
    private bool EndCopy(string place)
    {
        if (!ZoneCopy.Is(place)) return false;
        _copies.Remove(place);
        foreach (var guest in _guests.Values.Where(g => g.Playing)) Send(guest, Msg.CopyGone, w => w.Write(place));
        Log($"{ZoneName(place)} has closed.");
        return true;
    }

    private void SetRaidWait(string arg)
    {
        if (int.TryParse(arg, out int hours) && hours is >= 0 and <= RaidCopies.MostWaitHours)
        {
            _store.Settings.RaidWaitHours = hours;
            _store.SaveSettings();
        }
        else if (arg == "clear")
        {
            _store.RaidWaits.Clear();
            _store.SaveRaidWaits();
            foreach (var guest in _guests.Values.Where(g => g.Playing)) TellWaits(guest);
            GD.Print("Nobody has to wait any more.");
        }
        GD.Print($"Whoever beats a raid boss in private is locked out for {_store.Settings.RaidWaitHours} hours{(RaidCopies.Real(_store.Settings.RaidWaitHours) is var real && real < _store.Settings.RaidWaitHours ? $", which ends {RaidCopies.EarlyHours} hours early, after {real}, so that raids can keep to the same time of day" : "")}. Use: raidwait <hours>, or raidwait clear");
    }

    private void SetMostCopies(string arg)
    {
        if (arg == "off" || int.TryParse(arg, out _))
        {
            _store.Settings.MostCopies = int.TryParse(arg, out int most) ? Math.Clamp(most, 0, 1000) : 0;
            _store.SaveSettings();
        }
        GD.Print($"{_copies.Count} private raids are open. {(_store.Settings.MostCopies == 0 ? "There is no limit." : $"There may be {_store.Settings.MostCopies}.")} Use: copies <number>, or copies off");
    }
}
