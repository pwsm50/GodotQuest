using CampCheck.Game.Content;
using CampCheck.Game.Characters;
using Godot;

namespace CampCheck.Net;

// Private copies of dungeons and raids. The server opens them, knows who belongs to each, and keeps how long everyone waits after a victory.
// docs/reference/raid-copies.md.
internal sealed partial class GameServer
{
    /// <summary>Whoever may enter has this long to load the zone.</summary>
    private const double CopyOpenSeconds = 180;
    /// <summary>Somebody who leaves the raid or group by themselves has this long to join it again.</summary>
    private const double PartingSeconds = 60;
    /// <summary>How often a game that is still there is told to leave.</summary>
    private const double SendOutSeconds = 5;

    private sealed class Copy(SavedCopy saved, RaidGate gate)
    {
        internal readonly SavedCopy Saved = saved;
        internal readonly RaidGate Gate = gate;
        internal string Place => Saved.Place;
        internal HashSet<string> Members => Saved.Members;
        /// <summary>Who was there while a boss fought.</summary>
        internal readonly Dictionary<int, HashSet<string>> Fought = [];
        /// <summary>Who has left the raid or group, and when they have to go.</summary>
        internal readonly Dictionary<string, double> Parting = [];
        internal readonly Dictionary<string, double> SentOut = [];
        /// <summary>Who still loads the zone, or has lost the connection in there, and how long their place waits for them.</summary>
        internal readonly Dictionary<string, double> Coming = [];
        internal double EnterBy;
        /// <summary>Their time in it is over, although they may still be inside. Once they leave it is no longer theirs.</summary>
        internal bool IsOver(string character) => Saved.Locked.ContainsKey(character) && !IsLocked(character);

        internal bool Has(string character) => !Saved.Out.Contains(character) && (Members.Contains(character) || IsLocked(character));
        internal bool IsLocked(string character) => Saved.Locked.GetValueOrDefault(character) > DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        /// <summary>Somebody is locked to it, so it stays.</summary>
        internal bool Kept => Saved.Locked.Keys.Any(IsLocked);
        internal bool Beaten => Gate.Bosses.Length > 0 && Gate.Bosses.All(Saved.Fallen.Contains);
    }

    private readonly Dictionary<string, Copy> _copies = new(StringComparer.Ordinal);
    private double _copyRound;

    /// <summary>An empty copy closes after this, or sleeps if somebody is locked to it. The checks do not wait that long.</summary>
    private static double CopySeconds => double.TryParse(OS.GetEnvironment("CAMPCHECK_COPY_SECONDS"), out double short_) ? short_ : RaidCopies.KeptSeconds;
    /// <summary>For a check that cannot wait until the lockout for coming in is over.</summary>
    private static double? VisitSeconds => double.TryParse(OS.GetEnvironment("CAMPCHECK_VISIT_SECONDS"), out double short_) ? short_ : null;
    private string ZoneSaves => Path.Combine(_store.Folder, "zones");

    /// <summary>The copies that players are locked to are there again after a start of the server.</summary>
    private void LoadCopies()
    {
        foreach (var saved in _store.RaidCopies)
        {
            if (ZoneCopy.GateOf(saved.Place) is not { } gate || new Copy(saved, gate) is not { Kept: true } copy) continue;
            // Of several lairs that have become one zone only one copy goes on, and whoever was beaten in the others stays dead there too.
            foreach (string character in saved.Locked.Keys.Where(copy.IsLocked)) saved.Fallen.UnionWith(gate.Bosses.Where(b => _store.RaidWaits.GetValueOrDefault(character)?.ContainsKey(b) == true));
            _copies[saved.Place] = copy;
        }
        SaveCopies();
        if (!Directory.Exists(ZoneSaves)) return;
        foreach (string place in Directory.GetFiles(ZoneSaves, "*~*.json*").Select(f => Path.GetFileName(f).Split('.')[0]).Distinct().Where(p => !_copies.ContainsKey(p)).ToList()) DropCopyFiles(place);
    }

    private void SaveCopies()
    {
        var kept = _copies.Values.Where(c => c.Kept).Select(c => c.Saved).ToList();
        if (kept.Count == 0 && _store.RaidCopies.Count == 0) return;
        _store.RaidCopies.Clear();
        _store.RaidCopies.AddRange(kept);
        _store.SaveRaidCopies();
    }

    private void DropCopyFiles(string place)
    {
        if (!Directory.Exists(ZoneSaves)) return;
        foreach (string file in Directory.GetFiles(ZoneSaves, place + ".json*"))
            try { File.Delete(file); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning($"{file} could not be deleted: {ex.Message}"); }
    }

    // ------------------------------------------------------------------------------------------------ whose copy it is

    private IReadOnlyDictionary<int, long>? WaitsOf(Guest guest, string character) => guest.Account?.Debug == true ? null : _store.RaidWaits.GetValueOrDefault(character);

    /// <summary>The copy where a character has beaten somebody of this raid. Until the lockout ends they fight the raid only there.</summary>
    private Copy? LockedTo(string character, RaidGate gate) => _copies.Values.Where(c => c.Gate == gate && c.IsLocked(character)).MaxBy(c => c.Saved.Locked[character]);

    /// <summary>The characters of the raid or group who are online, with the player.</summary>
    private HashSet<string> PartyFor(Guest guest) => AlliesOf(guest.Id).Select(id => GuestOf(id)?.Character).OfType<string>().Append(guest.Character).ToHashSet();

    private IEnumerable<string> PresentIn(Copy copy) => _guests.Values.Where(g => g.Playing && g.Zone == copy.Place && !Visits(g.Character, copy.Place)).Select(g => g.Character);

    /// <summary>The places in a copy that are taken, by players and test players who are there and by those on the way.</summary>
    private int TakenIn(Copy copy, string but = "")
        => PresentIn(copy).Concat(copy.Coming.Where(c => c.Value > Now).Select(c => c.Key)).Distinct().Count(c => c != but) + _bots.Values.Count(b => b.Playing && b.Zone == copy.Place);
    private bool IsFullFor(Copy copy, string character) => TakenIn(copy, character) >= copy.Gate.Most;

    /// <summary>
    /// The copy that belongs to this raid, group or single player. One where a boss has fallen is theirs only if at least half of them belong
    /// to it, so that a single guest from another raid does not lead everyone there.
    /// </summary>
    private Copy? PartyCopy(RaidGate gate, HashSet<string> party)
    {
        bool Theirs(Copy copy, int own)
        {
            if (own == 0) return false;
            // Nothing is left to do there, and nobody has to go back.
            if (copy.Beaten && !_zones.ContainsKey(copy.Place) && !party.Any(c => copy.IsLocked(c) && GuestPlaying(c)?.Account?.Debug != true)) return false;
            if (party.Count == 1) return true;
            if (copy.Saved.Fallen.Count > 0) return own * 2 >= party.Count;
            return copy.Members.Count(c => !party.Contains(c) && GuestPlaying(c) != null) <= own;
        }
        // All of them get the same answer, whoever asks.
        return _copies.Values.Where(c => c.Gate == gate && c.Saved.Guild == "").Select(c => (Copy: c, Own: party.Count(c.Has))).Where(c => Theirs(c.Copy, c.Own))
            .OrderByDescending(c => c.Own).ThenByDescending(c => PresentIn(c.Copy).Count(party.Contains)).ThenBy(c => c.Copy.Place, StringComparer.Ordinal).Select(c => c.Copy).FirstOrDefault();
    }

    /// <summary>The newest copy of a guild, unless everybody in it is dead.</summary>
    private Copy? GuildCopy(RaidGate gate, Guild? guild)
        => guild == null ? null : _copies.Values.Where(c => c.Gate == gate && c.Saved.Guild == guild.Name).MaxBy(c => c.Place, StringComparer.Ordinal) is { Beaten: false } copy ? copy : null;

    /// <summary>What somebody at an entrance can choose from, the guild's first, or why there is nothing.</summary>
    private (List<(CopyChoice Choice, Copy? Copy)> All, string Why) ChoicesFor(Guest guest, RaidGate gate)
    {
        var party = PartyFor(guest);
        var kind = party.Count == 1 ? CopyKind.Alone : _people.TryGetValue(guest.Id, out var me) && InRaid(me) ? CopyKind.Raid : CopyKind.Group;
        var guild = _store.GuildOf(guest.Character);
        var (shared, own) = (GuildCopy(gate, guild), PartyCopy(gate, party));
        (CopyChoice, Copy?) Make(CopyPick pick, CopyKind whose, Copy? copy) => (new CopyChoice(pick, whose, copy != null, copy == null ? 0 : PresentIn(copy).Count(), gate.Most), copy);
        long until = RaidCopies.LockedUntil(gate, WaitsOf(guest, guest.Character));
        if (until > 0)
        {
            if (LockedTo(guest.Character, gate) is not { } there) return ([], RaidCopies.Wait(gate, until));
            bool guilds = there.Saved.Guild != "" && there.Saved.Guild == guild?.Name;
            if (there.Saved.Out.Contains(guest.Character) && there != own && !guilds) return ([], RaidCopies.Parted + " " + RaidCopies.Wait(gate, until));
            return ([Make(CopyPick.Own, guilds ? CopyKind.Guild : there == own ? kind : CopyKind.Alone, there)], "");
        }
        List<(CopyChoice, Copy?)> all = [];
        bool opens = guild != null && MayOf(guild, guest.Character).HasFlag(GuildMay.Raids);
        if (shared != null) all.Add(Make(CopyPick.Guild, CopyKind.Guild, shared));
        // A guild with more people than fit in one copy fills another with its raids.
        if (own != null || shared == null || IsFullFor(shared, guest.Character)) all.Add(Make(CopyPick.Party, kind, own));
        if (opens && shared == null) all.Add(Make(CopyPick.Guild, CopyKind.Guild, null));
        if (opens && shared != null && (gate.Locks || shared.Saved.Fallen.Count > 0) && !PresentIn(shared).Any()) all.Add((new CopyChoice(CopyPick.NewGuild, CopyKind.Guild, false, 0, gate.Most), null));
        return (all, "");
    }

    private void AskForCopy(Guest guest, string key, bool able, CopyPick pick)
    {
        if (guest.Look == null) return;
        string place = "";
        string? problem = null;
        List<(CopyChoice Choice, Copy? Copy)> all = [];
        if (RaidGates.Of(key) is not { } gate || !gate.Whole && guest.Zone != gate.Out.Zone) problem = "You are not at that entrance.";
        else if (WhyClosed(guest, guest.Zone, gate.Zone) is { } closed) problem = closed;
        else if (gate.Whole && guest.Account?.Debug != true && PlaneAccess.TooLow(gate.Zone, guest.Look.Level) is { } low) problem = low;
        else if (!WorldSession.CanServe(_cache, gate.Zone)) problem = "The server has no files for this zone, so nobody can enter it in private.";
        else
        {
            (all, string why) = ChoicesFor(guest, gate);
            if (why != "") problem = why;
            else if (pick != CopyPick.Look)
            {
                int at = pick == CopyPick.Any ? Math.Max(0, all.FindIndex(c => c.Copy == null || !IsFullFor(c.Copy, guest.Character))) : all.FindIndex(c => c.Choice.Pick == pick);
                if (at < 0) problem = "That private raid is no longer there.";
                else if (all[at].Copy is { } full && IsFullFor(full, guest.Character)) problem = RaidCopies.NoRoom(gate);
                else if (all[at].Copy is { } there) place = LetIn(guest, there);
                else if (!able) problem = RaidCopies.Lacks(gate);
                else if (WhyNotOpen(guest) is { } often) problem = often;
                else if (_store.Settings.MostCopies > 0 && _copies.Values.Count(IsBusy) >= _store.Settings.MostCopies) problem = "The host allows no more private raids at the moment.";
                else
                {
                    var guild = all[at].Choice.Kind == CopyKind.Guild ? _store.GuildOf(guest.Character) : null;
                    var copy = new Copy(new SavedCopy { Place = ZoneCopy.Make(gate), Guild = guild?.Name ?? "" }, gate);
                    _copies[copy.Place] = copy;
                    Log($"{guest.Look.Name} opens {gate.Name} in private{(guild == null ? "" : $" for {guild.Name}")}.");
                    if (guild != null)
                    {
                        string line = $"{guest.Look.Name} has opened {gate.Name} for the guild.";
                        Tell(Present(guild), line);
                        guild.Note(line);
                        GuildChanged(guild);
                    }
                    place = LetIn(guest, copy);
                }
            }
        }
        if (pick == CopyPick.Look) Send(guest, Msg.CopyList, w =>
        {
            w.Write(key); w.Write(problem ?? ""); w.Write((byte)all.Count);
            foreach (var (choice, _) in all) { w.Write((byte)choice.Pick); w.Write((byte)choice.Kind); w.Write(choice.Open); w.Write((ushort)choice.Inside); }
            w.Write((ushort)RaidCopies.Real(_store.Settings.VisitHours));
        });
        else Send(guest, Msg.CopyOpen, w => { w.Write(place); w.Write(problem ?? ""); });
    }

    /// <summary>One that sleeps costs nothing.</summary>
    private bool IsBusy(Copy copy) => _zones.ContainsKey(copy.Place) || _waking.Contains(copy.Place) || copy.EnterBy > Now;

    private string LetIn(Guest guest, Copy copy)
    {
        string who = guest.Character;
        // Everybody belongs to one copy of a raid, and to one of their guild.
        foreach (var other in _copies.Values.Where(c => c != copy && c.Gate == copy.Gate && c.Saved.Guild == copy.Saved.Guild)) other.Members.Remove(who);
        copy.Members.Add(who);
        copy.Saved.Out.Remove(who);
        copy.Parting.Remove(who);
        copy.Coming[who] = copy.EnterBy = Now + CopyOpenSeconds;
        if (copy.Kept) SaveCopies();
        // It wakes while the player is still loading.
        if (!_zones.ContainsKey(copy.Place) && _waking.Add(copy.Place)) _ = WakeAsync(copy.Place);
        return copy.Place;
    }

    /// <summary>Why a character may not be in this private copy, or null.</summary>
    private string? WhyNotCopy(Guest guest, string character, string place)
    {
        if (!ZoneCopy.Is(place)) return null;
        if (!_copies.TryGetValue(place, out var copy)) return RaidCopies.Gone;
        if (Visits(character, place)) return null;
        if (copy.Saved.Out.Contains(character)) return RaidCopies.Parted;
        if (RaidCopies.LockedUntil(copy.Gate, WaitsOf(guest, character)) is > 0 and var until) return LockedTo(character, copy.Gate) == copy ? null : RaidCopies.Wait(copy.Gate, until);
        return copy.Members.Contains(character) && (copy.Saved.Guild == "" || _store.GuildOf(character)?.Name == copy.Saved.Guild) ? null : RaidCopies.Parted;
    }

    /// <summary>Somebody has left a raid or group, or was removed from it. The copies that the others belong to are no longer theirs.</summary>
    private void LeavePartyCopies(CharacterState who, IEnumerable<CharacterState> others, bool kicked)
    {
        string? IdFor(CharacterState person) => GuestOf(IdOf(person))?.Character ?? _store.CharacterNamed(person.Name);
        if (IdFor(who) is not { } character) return;
        var left = others.Select(IdFor).OfType<string>().ToHashSet();
        foreach (var copy in _copies.Values.Where(c => c.Saved.Guild == "" && c.Has(character) && left.Any(c.Has)).ToList())
        {
            if (kicked) Expel(copy, character);
            else if (copy.Members.Contains(character) && !copy.IsLocked(character))
            {
                copy.Parting[character] = Now + PartingSeconds;
                if (GuestPlaying(character) is { } guest && guest.Zone == copy.Place) Tell([guest], $"You have to leave this private raid in {PartingSeconds:0} seconds, unless you join the others again.");
            }
        }
    }

    private void LeaveGuildCopies(Guild guild, string character, bool kicked)
    {
        foreach (var copy in _copies.Values.Where(c => c.Saved.Guild == guild.Name && c.Has(character)).ToList())
            if (kicked) Expel(copy, character);
            else copy.Members.Remove(character);
    }

    /// <summary>The guild has ended. Whoever belongs to its copies keeps them.</summary>
    private void FreeGuildCopies(Guild guild)
    {
        foreach (var copy in _copies.Values.Where(c => c.Saved.Guild == guild.Name)) copy.Saved.Guild = "";
        SaveCopies();
    }

    private void Expel(Copy copy, string character)
    {
        copy.Members.Remove(character);
        copy.Parting.Remove(character);
        copy.Coming.Remove(character);
        copy.Saved.Out.Add(character);
        if (copy.Kept) SaveCopies();
    }

    private void SayGone(Guest guest, string place, string why) => Send(guest, Msg.CopyGone, w => { w.Write(place); w.Write(why); });

    // ------------------------------------------------------------------------------------------------ the copy itself

    /// <summary>A copy has just woken up.</summary>
    private void OpenCopy(SharedZone zone)
    {
        if (!_copies.TryGetValue(zone.Zone, out var copy)) return;
        zone.Kept = copy.Kept;
        zone.Game.KnowFallen(copy.Saved.Fallen);
        zone.Game.Content.NpcKilled += (npc, _) => BossFell(copy, npc.Def.NpcTypeId);
        zone.Game.FallenForgotten += () => { copy.Saved.Fallen.Clear(); SaveCopies(); };
        zone.Game.CopyWon += boss => BossFell(copy, boss);
    }

    private void TickCopies()
    {
        if (_copyRound > Now) return;
        _copyRound = Now + 1;
        foreach (var copy in _copies.Values.ToList())
        {
            foreach (var (character, at) in copy.Parting.ToList())
            {
                if (at > Now) continue;
                copy.Parting.Remove(character);
                if (GuestPlaying(character) is { } back && PartyFor(back).Any(c => c != character && copy.Has(c))) continue;
                copy.Members.Remove(character);
            }
            if (copy.Gate.Locks) LockVisitors(copy);
            if (!_zones.TryGetValue(copy.Place, out var zone))
            {
                // It sleeps, or it could not be opened.
                if (!_waking.Contains(copy.Place) && copy.EnterBy < Now && !copy.Kept) EndCopy(copy.Place);
                continue;
            }
            foreach (var guest in _guests.Values.Where(g => g.Playing && !g.Underway && g.Zone == copy.Place).ToList())
            {
                if (WhyNotCopy(guest, guest.Character, copy.Place) is not { } why) { copy.SentOut.Remove(guest.Character); continue; }
                if (copy.SentOut.GetValueOrDefault(guest.Character) > Now) continue;
                copy.SentOut[guest.Character] = Now + SendOutSeconds;
                SayGone(guest, copy.Place, why);
            }
            foreach (int boss in copy.Gate.Bosses)
            {
                if (!zone.Game.FightsHere(boss)) copy.Fought.Remove(boss);
                else if (copy.Fought.TryGetValue(boss, out var there)) there.UnionWith(PresentIn(copy));
                else copy.Fought[boss] = PresentIn(copy).ToHashSet();
            }
        }
    }

    /// <summary>
    /// Whoever comes in is locked to this copy from then on. That time runs once, however often they come back. When it is over and they are
    /// outside, the copy is no longer theirs, and they may open the next.
    /// </summary>
    private void LockVisitors(Copy copy)
    {
        var there = _guests.Values.Where(g => g.Playing && !g.Underway && g.Zone == copy.Place).ToList();
        bool changed = false;
        foreach (string character in copy.Saved.Locked.Keys.Where(copy.IsOver).ToList())
        {
            if (copy.Coming.GetValueOrDefault(character) > Now || there.Any(g => g.Character == character)) continue;
            copy.Saved.Locked.Remove(character);
            copy.Members.Remove(character);
            changed = true;
        }
        int hours = _store.Settings.VisitHours;
        if (hours > 0) foreach (var guest in there)
        {
            // The staff only looks after the players there.
            if (copy.Saved.Locked.ContainsKey(guest.Character) || !copy.Has(guest.Character) && Visits(guest.Character, copy.Place) || WhyNotCopy(guest, guest.Character, copy.Place) != null) continue;
            long until = VisitSeconds is { } s ? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + (long)(s * 1000) : RaidCopies.Until(hours);
            if (!_store.RaidWaits.TryGetValue(guest.Character, out var waits)) _store.RaidWaits[guest.Character] = waits = [];
            foreach (int old in waits.Where(w => w.Value < DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()).Select(w => w.Key).ToList()) waits.Remove(old);
            waits[copy.Gate.Visit] = copy.Saved.Locked[guest.Character] = until;
            _store.SaveRaidWaits();
            TellWaits(guest);
            changed = true;
        }
        if (!changed) return;
        SaveCopies();
        if (_zones.TryGetValue(copy.Place, out var zone) && copy.Kept && !zone.Kept) (zone.Kept, zone.Game.Changed) = (true, true);
    }

    private void BossFell(Copy copy, int boss)
    {
        if (!copy.Gate.Bosses.Contains(boss)) return;
        copy.Saved.Fallen.Add(boss);
        var all = PresentIn(copy).ToHashSet();
        if (copy.Fought.Remove(boss, out var fought)) all.UnionWith(fought);
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), until = RaidCopies.Until(_store.Settings.RaidWaitHours);
        foreach (string character in all)
        {
            if (!_store.RaidWaits.TryGetValue(character, out var waits)) _store.RaidWaits[character] = waits = [];
            waits[boss] = until;
            copy.Saved.Locked[character] = Math.Max(until, copy.Saved.Locked.GetValueOrDefault(character));
        }
        foreach (var (character, waits) in _store.RaidWaits.ToList())
        {
            foreach (int old in waits.Where(w => w.Value < now).Select(w => w.Key).ToList()) waits.Remove(old);
            if (waits.Count == 0) _store.RaidWaits.Remove(character);
        }
        _store.SaveRaidWaits();
        SaveCopies();
        // From now on it is worth keeping.
        if (_zones.TryGetValue(copy.Place, out var zone)) (zone.Kept, zone.Game.Changed) = (copy.Kept, true);
        foreach (var guest in _guests.Values.Where(g => g.Playing && all.Contains(g.Character))) TellWaits(guest);
        Log($"A raid boss has fallen in {ZoneName(copy.Place)}. {all.Count} players took part.");
    }

    private void TellWaits(Guest guest)
    {
        var waits = _store.RaidWaits.GetValueOrDefault(guest.Character) ?? [];
        Send(guest, Msg.RaidWaits, w => { w.Write(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()); w.Write((ushort)waits.Count); foreach (var (boss, until) in waits) { w.Write(boss); w.Write(until); } });
    }

    /// <summary>The zone of a copy is no longer awake. The copy ends, unless somebody is locked to it. False when this is no copy.</summary>
    /// <param name="broken">Players are still in there, because something went wrong.</param>
    private bool RestCopy(string place, bool broken = false)
    {
        if (!ZoneCopy.Is(place)) return false;
        if (_copies.TryGetValue(place, out var copy) && copy.Kept)
        {
            if (broken) foreach (var guest in _guests.Values.Where(g => g.Playing && g.Zone == place)) SayGone(guest, place, RaidCopies.Gone);
            Log($"{ZoneName(place)} sleeps. {copy.Saved.Locked.Keys.Count(copy.IsLocked)} players are locked to it.");
        }
        else EndCopy(place);
        return true;
    }

    /// <summary>A copy is gone for good. Every game moves the corpses out that lay in it.</summary>
    private void EndCopy(string place)
    {
        _copies.Remove(place);
        DropCopyFiles(place);
        if (_store.RaidCopies.Exists(c => c.Place == place)) SaveCopies();
        foreach (var guest in _guests.Values.Where(g => g.Playing)) SayGone(guest, place, RaidCopies.Gone);
        Log($"{ZoneName(place)} has closed.");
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
            foreach (var copy in _copies.Values) copy.Saved.Locked.Clear();
            SaveCopies();
            foreach (var guest in _guests.Values.Where(g => g.Playing)) TellWaits(guest);
            GD.Print("Nobody has to wait any more.");
        }
        GD.Print($"Whoever beats a raid boss in private is locked out for {_store.Settings.RaidWaitHours} hours{(RaidCopies.Real(_store.Settings.RaidWaitHours) is var real && real < _store.Settings.RaidWaitHours ? $", which ends {RaidCopies.EarlyHours} hours early, after {real}, so that raids can keep to the same time of day" : "")}. Use: raidwait <hours>, or raidwait clear");
    }

    private void SetVisitHours(string arg)
    {
        if (int.TryParse(arg, out int hours) && hours is >= 0 and <= RaidCopies.MostWaitHours)
        {
            _store.Settings.VisitHours = hours;
            _store.SaveSettings();
        }
        GD.Print($"Whoever enters a private copy is locked to it for {RaidCopies.Real(_store.Settings.VisitHours)} hours. Use: copywait <hours>");
    }

    private void SetMostCopies(string arg)
    {
        if (arg == "off" || int.TryParse(arg, out _))
        {
            _store.Settings.MostCopies = int.TryParse(arg, out int most) ? Math.Clamp(most, 0, 1000) : 0;
            _store.SaveSettings();
        }
        GD.Print($"{_copies.Values.Count(IsBusy)} private raids are open, and {_copies.Values.Count(c => !IsBusy(c))} sleep. {(_store.Settings.MostCopies == 0 ? "There is no limit." : $"There may be {_store.Settings.MostCopies}.")} Use: copies <number>, or copies off");
    }
}
