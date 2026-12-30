using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Shared;
using CampCheck.World;
using Godot;

namespace CampCheck.Net;

// The game masters: characters whom the host has appointed to help and to keep order. Whatever a game asks for, the server looks up the rank
// itself, and writes down what was done. The host has the same commands in the console and on the page. docs/reference/game-masters.md.
internal sealed partial class GameServer
{
    private const double FreezeSeconds = 1800, JourneySeconds = 180;
    private const float StillMeters = 2f;
    private const int MostGiven = 100;
    private static readonly TimeSpan GuideMute = TimeSpan.FromDays(1), SeniorSuspend = TimeSpan.FromDays(7), Longest = TimeSpan.FromDays(365);

    /// <summary>By account: until when somebody has to stand still, and where.</summary>
    private readonly Dictionary<string, (double Until, string By, Vector3? At, string Zone, double Again)> _frozen = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>By character: where the staff sends them. The exact place follows once they are in the zone.</summary>
    private readonly Dictionary<string, (string Place, Vector3? At, double Until)> _journeys = new();
    /// <summary>Private copies that somebody of the staff has gone into to look after the players there.</summary>
    private readonly HashSet<(string Character, string Place)> _visits = [];
    /// <summary>Hidden staff can be answered by those they have written to.</summary>
    private readonly HashSet<(string Hidden, string Other)> _answerable = [];

    /// <summary>Somebody whom a command is about, online or not.</summary>
    private sealed record Person(Account Account, string Character, string Name, Guest? Here);

    // ------------------------------------------------------------------------------------------------ who is who

    private StaffRank RankOf(Guest guest) => guest.Character == "" ? StaffRank.None : _store.RankOf(guest.Character);
    private StaffRank RankOf(Guest? by, bool host) => by == null ? host ? StaffRank.Host : StaffRank.None : RankOf(by);
    private bool IsHidden(string character) => character != "" && _store.StaffOf(character) is { Hidden: true };
    /// <summary>Hidden staff are there only for the rest of the staff.</summary>
    private bool Sees(Guest to, Guest who) => to == who || !IsHidden(who.Character) || RankOf(to) != StaffRank.None;
    private IEnumerable<Guest> StaffHere => _guests.Values.Where(g => g is { Playing: true, Body: null } && RankOf(g) != StaffRank.None);

    /// <summary>Everybody, or only the staff when the news is about somebody who is hidden.</summary>
    private IEnumerable<Guest> MayHearOf(string character) => IsHidden(character) ? StaffHere : _guests.Values.Where(g => g.Playing);

    /// <summary>The mark in somebody's look, which decides what stands before their name.</summary>
    private byte StaffMark(string character)
        => _store.StaffOf(character) is not { } member ? (byte)0 : member.Hidden ? (byte)((byte)member.Rank | Staff.Hidden) : member.Tagged ? (byte)member.Rank : (byte)0;

    private bool IsFrozen(Guest guest) => guest.Account != null && _frozen.TryGetValue(guest.Account.Name, out var ice) && ice.Until > Now;
    /// <summary>Creatures leave them alone, nothing hurts them, and they cannot do anything to others.</summary>
    private bool IsApart(Guest guest) => IsHidden(guest.Character) || IsFrozen(guest);
    private static bool IsMuted(Account account) => account.MutedUntil > DateTime.UtcNow;

    private static string? MuteText(Guest guest) => guest.Account is { } account && IsMuted(account) ? $"You may not talk for another {Staff.Say(account.MutedUntil - DateTime.UtcNow)}. You can still use /petition." : null;
    private static string? SuspendText(Account account)
        => account.SuspendedUntil > DateTime.UtcNow ? $"You are suspended from this server for another {Staff.Say(account.SuspendedUntil - DateTime.UtcNow)}.{Sentence(account.SuspendReason)}" : null;

    private Person? PersonOf(string name, bool accounts)
    {
        if (name == "") return null;
        if (Named(name) is { Account: { } own } here) return new(own, here.Character, here.Look!.Name, here.Body == null ? here : null);
        if (_store.CharacterNamed(name) is { } id && _store.AccountWith(id) is { } account) return new(account, id, _store.NameOf(id), null);
        if (!accounts || _store.Find(name) is not { } found) return null;
        var playing = _guests.Values.FirstOrDefault(g => g.Account == found && g is { Playing: true, Body: null });
        return new(found, playing?.Character ?? found.Characters.FirstOrDefault() ?? "", playing?.Look!.Name ?? found.Name, playing);
    }

    private bool Visits(string character, string place) => _visits.Contains((character, place)) && _store.RankOf(character) != StaffRank.None;

    // ------------------------------------------------------------------------------------------------ the host appoints

    /// <summary>gm name [rank]. Without a rank it is the highest.</summary>
    private void Appoint(string arg, Action<string> say)
    {
        string[] words = arg.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (words.Length == 0) { ListStaff(say); return; }
        if (Staff.Parse(words.ElementAtOrDefault(1) ?? "") is not { } rank) { say("Use: gm <character> [guide, senior, gm or off]"); return; }
        string? id = Named(words[0])?.Character ?? _store.CharacterNamed(words[0]);
        if (id == null) { say($"There is no character called {words[0]}. Accounts cannot be game masters, only characters."); return; }
        string name = Named(words[0])?.Look!.Name ?? _store.NameOf(id);
        var was = _store.RankOf(id);
        if (was == rank) { say(rank == StaffRank.None ? $"{name} is no game master." : $"{name} is already a {Staff.Name(rank)}."); return; }
        if (GuestPlaying(id) is { } hidden && IsHidden(id) && rank == StaffRank.None) SetHidden(hidden, false);
        _store.Appoint(id, rank);
        string news = rank == StaffRank.None ? "The host has taken back your duties as a game master." : $"The host has made {name} a {Staff.Name(rank)}. Type /help to read what you can do.";
        if (GuestPlaying(id) is { } guest)
        {
            Tell([guest], news);
            TellStaffState(guest);
            Remark(guest);
        }
        else if (_store.AccountWith(id) is { } account) _store.Leave(account, news);
        _staffNews = true;
        NoteDeed(null, rank == StaffRank.None ? "dismisses" : "appoints", null, name, rank == StaffRank.None ? $"was {Staff.Name(was)}" : Staff.Name(rank));
        say(rank == StaffRank.None ? $"{name} is no longer a game master." : $"{name} is now a {Staff.Name(rank)}, whenever they play that character.");
    }

    private void ListStaff(Action<string> say)
    {
        foreach (var s in _store.StaffMembers.OrderByDescending(s => s.Rank)) say($"  {_store.NameOf(s.Character)}, {Staff.Name(s.Rank)}{(s.Hidden ? ", hidden" : "")}{(GuestPlaying(s.Character) != null ? ", online" : "")}");
        if (_store.StaffMembers.Count == 0) say("There are no game masters.");
        say("Use: gm <character> [guide, senior, gm or off]. Without a rank it is gm, which may do the most.");
    }

    /// <summary>The name of somebody has another mark now.</summary>
    private void Remark(Guest guest)
    {
        if (guest.Look == null) return;
        guest.Look = guest.Look with { Staff = StaffMark(guest.Character) };
        foreach (var other in Near(guest)) Show(other, guest);
    }

    private void TellStaffState(Guest guest)
    {
        var member = _store.StaffOf(guest.Character);
        Send(guest, Msg.Staff, w => { w.Write((byte)(member?.Rank ?? StaffRank.None)); w.Write(member?.Tagged == true); w.Write(member?.Hidden == true); w.Write(IsFrozen(guest)); });
        if (_zones.TryGetValue(guest.Zone, out var zone)) zone.StandApart(guest.Id);
    }

    /// <summary>Somebody has come into a zone.</summary>
    private void WelcomeStaff(Guest guest, bool arrives)
    {
        if (_journeys.Remove(guest.Character, out var journey) && journey.Until > Now && journey.Place == guest.Zone && journey.At is { } at) SendTo(guest, guest.Zone, at);
        if (_frozen.TryGetValue(guest.Account!.Name, out var ice))
        {
            if (!arrives && ice.Zone != guest.Zone) TellStaff($"{guest.Look!.Name} is frozen, but has come to {ZoneName(guest.Zone)}.");
            _frozen[guest.Account.Name] = ice with { At = null, Zone = guest.Zone };
        }
        TellStaffState(guest);
        if (!arrives) return;
        foreach (string notice in _store.TakeNotices(guest.Account!)) Tell([guest], notice);
        var rank = RankOf(guest);
        if (rank == StaffRank.None) return;
        int open = SeenBy(guest).Count(p => p.IsOpen);
        Tell([guest], $"You are a {Staff.Name(rank)}{(IsHidden(guest.Character) ? " and hidden" : "")}. {(open == 0 ? "No petitions are waiting." : $"{open} {(open == 1 ? "petition is" : "petitions are")} waiting. Type /petitions.")}");
    }

    private void TellStaff(string text, StaffRank from = StaffRank.Guide, Guest? but = null) => Tell(StaffHere.Where(g => g != but && RankOf(g) >= from).ToList(), text);

    // ------------------------------------------------------------------------------------------------ writing down

    /// <summary>Everything that the staff does is in the log, and what they do to a player also with that player's account.</summary>
    private void NoteDeed(Guest? by, string what, Account? to, string name, string text)
    {
        string who = by == null ? "The host" : $"{by.Look?.Name} ({Staff.Name(RankOf(by))}, account {by.Account?.Name})";
        text = Plainly(text);
        string line = $"{who} {what}{(name == "" ? "" : " " + name)}{(to == null ? "" : $" (account {to.Name})")}{(text == "" ? "" : ": " + text)}";
        _store.LogStaff(line);
        Log(line);
        if (to != null) _store.NoteConduct(to, new(DateTime.UtcNow, what, by?.Look?.Name ?? "the host", name, text));
        _staffNews = true;
    }

    // ------------------------------------------------------------------------------------------------ commands

    private void HandleStaff(Guest guest, BinaryReader r)
    {
        string verb = r.ReadShort(), arg = Plainly(r.ReadShort(Staff.MostArg)).Trim();
        ushort creature = r.ReadUInt16();
        if (guest.Look == null || guest.Body != null) return;
        void Say(string text) { foreach (string line in text.Split('\n').Take(80)) Tell([guest], line); }
        switch (verb)
        {
            case "petition": AskStaff(guest, arg, Say); break;
            case "report": ReportSomebody(guest, arg, Say); break;
            case "watch": (guest.WatchesPetitions, guest.PetitionsShown) = (arg == "on", ""); if (guest.WatchesPetitions) ShowPetitions(guest); break;
            default: StaffCommand(guest, verb, arg, creature, Say); break;
        }
    }

    /// <param name="by">Somebody of the staff, or null for the host.</param>
    /// <param name="creature">The number of the creature that they have targeted, or 0.</param>
    private void StaffCommand(Guest? by, string verb, string arg, ushort creature, Action<string> say)
    {
        var rank = by == null ? StaffRank.Host : RankOf(by);
        if (!Staff.Needs.TryGetValue(verb, out var needs)) { say("There is no such command for game masters."); return; }
        if (rank == StaffRank.None) { say("Only the game masters of this server can do that. If you need one, type /petition and what happened."); return; }
        if (rank < needs) { say($"Only a {Staff.Name(needs)} can do that."); return; }
        string[] words = arg.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string name = words.ElementAtOrDefault(0) ?? "", rest = words.ElementAtOrDefault(1) ?? "";

        // What needs nobody.
        switch (verb)
        {
            case "petitions": RunPetitions(by, arg, say); return;
            case "players": foreach (string line in WhereIsWho(by)) say(line); return;
            case "log":
                var lines = _store.ReadStaffLog(int.TryParse(arg, out int most) ? Math.Clamp(most, 1, 60) : 20);
                say(lines.Count == 0 ? "The game masters have not done anything yet." : string.Join('\n', lines));
                return;
            case "announce":
                if (arg == "") { say("Use: broadcast <text>"); return; }
                Tell(_guests.Values.Where(g => g.Playing), $"{(by == null ? "The host" : $"{by.Look!.Name}, {Staff.Name(rank)},")} announces, “{arg}”");
                NoteDeed(by, "announces", null, "", arg);
                return;
        }
        if (by == null && verb is "goto" or "summon" or "hide" or "tag" or "slay" or "travel" or "corpse" or "repop") { say("That needs somebody in the game. Appoint a character with gm <character>."); return; }
        switch (verb)
        {
            case "tag":
                var own = _store.StaffOf(by!.Character)!;
                if (arg is "on" or "off") { own.Tagged = arg == "on"; _store.SaveStaff(); Remark(by); TellStaffState(by); }
                say($"You are a {Staff.Name(rank)}. Others {(own.Hidden ? "cannot see you" : own.Tagged ? "see that at your name" : "do not see that at your name")}. /gm on or /gm off changes the name, /hideme hides you.");
                return;
            case "hide":
                bool hide = arg switch { "on" => true, "off" => false, _ => !IsHidden(by!.Character) };
                if (hide != IsHidden(by!.Character)) { SetHidden(by, hide); NoteDeed(by, hide ? "hides" : "shows themselves", null, "", ""); }
                say(hide ? "You are hidden. Players do not see you or find you in /who, creatures ignore you, and you cannot fight." : "Everybody can see you again.");
                return;
            case "slay": Slay(by!, creature, say); return;
            case "travel":
                string? zone = arg == "" ? null : UI.ZoneNames.Codes.FirstOrDefault(c => c.Equals(arg, StringComparison.OrdinalIgnoreCase)) ?? UI.ZoneNames.Codes.FirstOrDefault(c => ZoneName(c).Equals(arg, StringComparison.OrdinalIgnoreCase))
                    ?? UI.ZoneNames.Codes.FirstOrDefault(c => ZoneName(c).Contains(arg, StringComparison.OrdinalIgnoreCase));
                if (zone == null) { say("Use: /gmzone and the name of a zone."); return; }
                if (by!.Zone == zone) { say($"You are in {ZoneName(zone)} already."); return; }
                say(Bring(by, zone, null) ?? $"On the way to {ZoneName(zone)}.");
                NoteDeed(by, "goes to", null, ZoneName(zone), "");
                return;
            case "repop":
                if (!_zones.TryGetValue(by!.Zone, out var awake)) { say("The server does not run the creatures of this zone."); return; }
                say(awake.Game.Repopulate());
                NoteDeed(by, "brings back every creature of", null, ZoneName(by.Zone), "");
                return;
        }

        // Without a name some of them are about the game master.
        if (name == "" && by != null && verb == "heal") name = by.Look!.Name;
        var person = PersonOf(name, accounts: rank >= StaffRank.GameMaster);
        if (person == null) { say(name == "" ? "Say whom you mean, by name or by targeting them." : $"There is nobody called {name}."); return; }
        bool punishes = verb is "warn" or "mute" or "unmute" or "freeze" or "unfreeze" or "remove" or "suspend" or "unsuspend" or "ban" or "unban" or "note" or "summon" or "corpse";
        if (by != null && punishes)
        {
            if (person.Account == by.Account && verb is not ("summon" or "corpse")) { say("You cannot do that to your own account."); return; }
            if (person.Account != by.Account && _store.HighestOf(person.Account) >= rank) { say($"{person.Name} is a game master of your rank or above."); return; }
        }
        var here = person.Here;
        if (here == null && verb is "goto" or "summon" or "remove" or "corpse" or "revive" or "heal") { say($"{person.Name} is not online."); return; }
        var time = Staff.Span(rest.Split(' ')[0]);
        string reason = time == null ? rest : string.Join(' ', rest.Split(' ').Skip(1));
        switch (verb)
        {
            case "find": say(WhereIs(person)); break;
            case "goto":
                if (here == by) { say("You are there."); break; }
                if (here!.Move is not { } target || here.Underway) { say($"{person.Name} is between two zones. Try again in a moment."); break; }
                say(Bring(by!, here.Zone, At(target), visits: true) ?? $"You go to {person.Name}.");
                NoteDeed(by, "goes to", null, person.Name, $"in {ZoneName(here.Zone)}");
                break;
            case "summon":
                if (here == by) { say("You are here."); break; }
                if (by!.Move is not { } mine) break;
                if (Bring(here!, by.Zone, At(mine)) is { } no) { say(no); break; }
                Tell([here!], $"{by.Look!.Name}, {Staff.Name(rank)}, summons you.");
                say($"You summon {person.Name}.");
                NoteDeed(by, "summons", person.Account, person.Name, $"to {ZoneName(by.Zone)}");
                break;
            case "warn":
                if (rest == "") { say("Use: warn <name> <what for>"); break; }
                Inform(person, $"Warning from {(by == null ? "the host" : $"{by.Look!.Name}, {Staff.Name(rank)}")}: {rest}");
                Punish("warns", rest, here != null ? "They have read it." : "They read it when they come back.");
                break;
            case "mute":
                var quiet = Within(time ?? TimeSpan.FromMinutes(30), rank == StaffRank.Guide ? GuideMute : Longest);
                _store.Mute(person.Account, DateTime.UtcNow + quiet);
                Inform(person, $"{Signed(by)} has muted you for {Staff.Say(quiet)}.{Sentence(reason)} You can still use /petition.");
                Punish("mutes", $"for {Staff.Say(quiet)}{(reason == "" ? "" : ", " + reason)}");
                break;
            case "unmute":
                if (!IsMuted(person.Account)) { say($"{person.Name} is not muted."); break; }
                _store.Mute(person.Account, default);
                Inform(person, "You may talk again.");
                Punish("lets talk again", rest);
                break;
            case "freeze":
                if (here == null) { say($"{person.Name} is not online."); break; }
                _frozen[person.Account.Name] = (Now + FreezeSeconds, by?.Look?.Name ?? "", here.Move is { } spot && !here.Underway ? At(spot) : null, here.Zone, 0);
                LeaveTrade(here);
                LeaveDuel(here);
                TellStaffState(here);
                Tell([here], $"{Signed(by)} has frozen you. You cannot move until they let you go, and nothing can hurt you meanwhile. You can still talk.");
                Punish("freezes", rest, $"It ends by itself after {FreezeSeconds / 60:0} minutes.");
                break;
            case "unfreeze":
                if (!Thaw(person.Account)) { say($"{person.Name} is not frozen."); break; }
                Punish("unfreezes", rest);
                break;
            case "remove":
                Punish("sends away", rest, "They can log in again.");
                Close(here!, $"{Signed(by)} has sent you away.{Sentence(rest)}");
                break;
            case "suspend":
                if (time == null) { say("Use: suspend <name> <time, such as 12h or 3d> [reason]"); break; }
                var away = Within(time.Value, rank == StaffRank.Senior ? SeniorSuspend : Longest);
                _store.Suspend(person.Account, DateTime.UtcNow + away, reason);
                Expel(person.Account, SuspendText(person.Account)!);
                Punish("suspends", $"for {Staff.Say(away)}{(reason == "" ? "" : ", " + reason)}");
                break;
            case "unsuspend":
                if (SuspendText(person.Account) == null) { say($"{person.Name} is not suspended."); break; }
                _store.Suspend(person.Account, default, "");
                Punish("lets back in", rest);
                break;
            case "ban":
                _store.Ban(person.Account, true, rest.Length > 200 ? rest[..200] : rest);
                Expel(person.Account, BanText(person.Account));
                ShowAlike(person.Account);
                Punish("bans", rest);
                break;
            case "unban":
                if (!person.Account.Banned) { say($"{person.Name} is not banned."); break; }
                _store.Ban(person.Account, false);
                Punish("unbans", rest);
                break;
            case "note":
                if (rest == "") { say("Use: note <name> <text>. Players do not see it."); break; }
                NoteDeed(by, "notes about", person.Account, person.Name, rest);
                say("It stands in their history.");
                break;
            case "history": History(person, say); break;
            case "heal":
                if (IsDead(here!)) { say($"{person.Name} is dead."); break; }
                Send(here!, Msg.StaffHeal);
                if (here != by) Tell([here!], $"{Signed(by)} restores you.");
                say(here == by ? "You are restored." : $"{person.Name} is restored.");
                NoteDeed(by, "restores", null, person.Name, "");
                break;
            case "revive": Revive(by, person, say); break;
            case "corpse": SummonCorpses(by!, person, say); break;
            case "restore": GiveBack(by, person, rest, say); break;
            case "fought": CountIn(by, person, say); break;
        }

        void Punish(string what, string text, string more = "")
        {
            NoteDeed(by, what, person.Account, person.Name, text);
            string line = $"{(by == null ? "The host" : by.Look!.Name)} {what} {person.Name}{(text == "" ? "" : ": " + text)}.".Replace("..", ".");
            TellStaff(line, but: by);
            say($"{line}{(more == "" ? "" : " " + more)}");
        }
        static TimeSpan Within(TimeSpan wanted, TimeSpan most) => wanted > most ? most : wanted;
    }

    private static string Sentence(string text) => text == "" ? "" : " " + char.ToUpper(text[0]) + text[1..] + (char.IsPunctuation(text[^1]) ? "" : ".");
    private string Signed(Guest? by) => by == null ? "The host" : $"{by.Look!.Name}, {Staff.Name(RankOf(by))},";

    /// <summary>In the chat, or for when they come back.</summary>
    private void Inform(Person person, string text)
    {
        if (person.Here is { } here) Tell([here], text);
        else _store.Leave(person.Account, $"{DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC. {text}");
    }

    private void Expel(Account account, string why)
    {
        foreach (var g in _guests.Values.Where(g => g.Account == account).ToList()) Close(g, why);
        if (_held.TryGetValue(account.Name, out var place)) _held[account.Name] = place with { Until = 0 };
    }

    private static bool IsDead(Guest guest) => guest.Move is { } move && (move.Health == 0 || move.State == (byte)AvatarAnimState.Death && move.Health == 0);

    // ------------------------------------------------------------------------------------------------ where people are

    private string WhereIs(Person person)
    {
        var account = person.Account;
        string more = (IsMuted(account) ? $" Muted for another {Staff.Say(account.MutedUntil - DateTime.UtcNow)}." : "") + (SuspendText(account) != null ? $" Suspended for another {Staff.Say(account.SuspendedUntil - DateTime.UtcNow)}." : "") + (account.Banned ? " Banned." : "");
        if (person.Here is not { } here)
            return $"{person.Name} is not online{(_store.Of(account).FirstOrDefault(c => c.Id == person.Character) is { } save ? $", level {save.Level}, last in {ZoneName(save.Zone)}" : "")}.{more}";
        return $"{person.Name}, level {here.Look!.Level} {(Game.Characters.ClassId)here.Look.Class}, {(here.Underway ? "on the way from" : "in")} {ZoneName(here.Zone)}{(here.Move is { } m && !here.Underway ? $" at {Spot(At(m))}, {m.Health}% health" : "")}.{(IsFrozen(here) ? " Frozen." : "")}{more}";
    }

    private List<string> WhereIsWho(Guest? by)
    {
        var all = _guests.Values.Where(g => g is { Playing: true, Body: null }).OrderBy(g => g.Look!.Name).Select(g => $"  {Staff.Tag(g.Look!.Staff)}{WhereIs(new(g.Account!, g.Character, g.Look.Name, g))}").ToList();
        all.Insert(0, $"{all.Count} online.");
        return all;
    }

    /// <summary>Sends somebody to a place. Returns why not, or null.</summary>
    /// <param name="at">Null for where the zone is usually entered.</param>
    /// <param name="visits">They go there as staff, so a private copy lets them in.</param>
    private string? Bring(Guest who, string place, Vector3? at, bool visits = false)
    {
        string name = who.Look!.Name;
        if (who.Underway) return $"{name} is between two zones. Try again in a moment.";
        if (IsDead(who)) return $"{name} is dead.";
        if (who.Zone == place)
        {
            if (at is not { } spot) return $"{name} is there already.";
            LeaveTrade(who);
            if (IsFrozen(who)) _frozen[who.Account!.Name] = _frozen[who.Account.Name] with { At = null };
            SendTo(who, place, spot);
            return null;
        }
        if (WhyClosed(who, who.Zone, place) is { } closed) return closed;
        if (visits && ZoneCopy.Is(place)) _visits.Add((who.Character, place));
        if (WhyNotCopy(who, who.Character, place) is { } apart) return ZoneCopy.Is(place) ? $"{name} does not belong to this private raid." : apart;
        _journeys[who.Character] = (place, at, Now + JourneySeconds);
        Send(who, Msg.StaffMove, w => { w.Write(place); w.Write(false); });
        return null;
    }

    private void SendTo(Guest who, string place, Vector3 at) => Send(who, Msg.StaffMove, w => { w.Write(place); w.Write(true); w.Write(at.X); w.Write(at.Y); w.Write(at.Z); });

    private void SetHidden(Guest guest, bool hide)
    {
        if (_store.StaffOf(guest.Character) is not { } member) return;
        // Those who may not see them any more hear it before, and those who may see them again after the change.
        var others = _guests.Values.Where(g => g != guest && g.Playing && !g.Underway && g.Zone == guest.Zone && RankOf(g) == StaffRank.None).ToList();
        if (hide)
        {
            LeaveTrade(guest);
            LeaveDuel(guest);
            _stalls.Remove(guest.Id);
            if (!guest.Underway) foreach (var other in others) Send(other, Msg.Gone, w => w.Write(guest.Id));
        }
        member.Hidden = hide;
        _store.SaveStaff();
        _answerable.RemoveWhere(a => a.Hidden == guest.Character);
        guest.Look = guest.Look! with { Staff = StaffMark(guest.Character), Trades = _stalls.ContainsKey(guest.Id) };
        if (!guest.Underway) foreach (var other in Near(guest)) Show(other, guest);
        TellStaffState(guest);
    }

    // ------------------------------------------------------------------------------------------------ standing still

    private bool Thaw(Account account)
    {
        if (!_frozen.Remove(account.Name)) return false;
        foreach (var guest in _guests.Values.Where(g => g.Account == account && g.Playing).ToList())
        {
            TellStaffState(guest);
            Tell([guest], "You can move again.");
        }
        return true;
    }

    /// <summary>Whether a frozen player is somewhere else than they were. They are sent back, and nobody sees them move.</summary>
    private bool Strays(Guest guest, PlayerMove move)
    {
        if (guest.Account == null || !_frozen.TryGetValue(guest.Account.Name, out var ice)) return false;
        // Falling to the ground and riding a ship on are not their doing.
        if (ice.At is not { } at || ice.Zone != guest.Zone || move.Boat != 0) { _frozen[guest.Account.Name] = ice with { At = At(move), Zone = guest.Zone }; return false; }
        if (Flat(at, At(move)) <= StillMeters) return false;
        if (Now >= ice.Again)
        {
            _frozen[guest.Account.Name] = ice with { Again = Now + 1 };
            SendTo(guest, guest.Zone, at);
        }
        return true;
    }

    private void SweepStaff()
    {
        foreach (string account in _frozen.Where(f => f.Value.Until < Now).Select(f => f.Key).ToList()) if (_store.Find(account) is { } found) Thaw(found); else _frozen.Remove(account);
        foreach (string character in _journeys.Where(j => j.Value.Until < Now).Select(j => j.Key).ToList()) _journeys.Remove(character);
        _visits.RemoveWhere(v => !_copies.ContainsKey(v.Place));
        ShowPetitionNews();
    }

    /// <summary>What hidden and frozen players may not do: anything to a creature or another player. The rest of the game goes on for them.</summary>
    private bool Refuses(Guest guest, Msg kind)
    {
        if (kind is not (Msg.Hit or Msg.Anger or Msg.Taunt or Msg.Enchant or Msg.Dispel or Msg.Steal or Msg.Drain or Msg.Push or Msg.Drag or Msg.Banish or Msg.Wound or Msg.TradeAsk or Msg.DuelAsk or Msg.RivalBlow or Msg.ClaimBody or Msg.TakeDropped or Msg.QuestTrade)
            || !IsApart(guest)) return false;
        if (Now >= guest.Refused) { guest.Refused = Now + 10; Tell([guest], IsFrozen(guest) ? "You are frozen." : "You cannot do that while you are hidden. /hideme shows you again."); }
        return true;
    }

    // ------------------------------------------------------------------------------------------------ help

    private void Slay(Guest by, ushort creature, Action<string> say)
    {
        if (creature == 0 || !_zones.TryGetValue(by.Zone, out var zone)) { say("Target a creature first."); return; }
        var (done, answer) = zone.Slay(creature);
        say(answer);
        if (done != "") NoteDeed(by, "kills", null, done, $"in {ZoneName(by.Zone)}");
    }

    private void Revive(Guest? by, Person person, Action<string> say)
    {
        var graves = _graves.GetValueOrDefault(person.Name) ?? [];
        // The newest comes first.
        if (graves.Find(g => g.CanRaise) is not { } grave) { say(graves.Count == 0 ? $"{person.Name} has no corpse." : $"{person.Name}'s corpse can no longer be resurrected. /summoncorpse brings their belongings."); return; }
        _calls[person.Here!.Id] = (by?.Look!.Name ?? "The host", by?.Id ?? 0, grave.Id, RaiseSpells.GameMaster, Now + OfferSeconds);
        OfferRaise(person.Here);
        say($"You call {person.Name} back to their corpse in {ZoneName(grave.Zone)}. They have to agree.");
        NoteDeed(by, "calls back to life", null, person.Name, $"in {ZoneName(grave.Zone)}");
    }

    private void SummonCorpses(Guest by, Person person, Action<string> say)
    {
        if (by.Move is not { } mine || by.Underway) return;
        var graves = _graves.GetValueOrDefault(person.Name) ?? [];
        if (graves.Count == 0) { say($"{person.Name} has no corpse."); return; }
        if (WhyClosed(person.Here!, person.Here!.Zone, by.Zone) is { } closed) { say(closed); return; }
        if (WhyNotCopy(person.Here, person.Character, by.Zone) != null) { say($"{person.Name} does not belong to this private raid, so their corpse would be lost here."); return; }
        var at = At(mine);
        foreach (var grave in graves) MoveGrave(person.Here, grave.Id, by.Zone, at);
        if (person.Here != by) Tell([person.Here], $"{by.Look!.Name}, {Staff.Name(RankOf(by))}, has brought your {(graves.Count == 1 ? "corpse" : "corpses")} to {ZoneName(by.Zone)}.");
        say($"{(graves.Count == 1 ? $"{person.Name}'s corpse lies" : $"{graves.Count} corpses of {person.Name} lie")} at your feet.");
        NoteDeed(by, "moves the corpse of", person.Account, person.Name, $"to {ZoneName(by.Zone)}");
    }

    private void MoveGrave(Guest owner, string corpse, string zone, Vector3 at)
        => Send(owner, Msg.GraveMoved, w => { w.Write(corpse); w.Write(zone); w.Write(at.X); w.Write(at.Y); w.Write(at.Z); });

    /// <summary>An item that a player has lost. It goes the way of every other thing that the server owes somebody.</summary>
    private void GiveBack(Guest? by, Person person, string what, Action<string> say)
    {
        if (person.Account == by?.Account) { say("You cannot give anything to your own account."); return; }
        if (what == "" || person.Character == "") { say("Use: gmgive <character> <item> [how many]"); return; }
        if (ItemSearch.Catalog.Resolve(what) is not { } found) { say($"There is no single item called {what}."); return; }
        var item = found.Entry.Item;
        if (DroppedItems.NumberOf(item.Id) is not { } number) { say($"{item.Name} cannot be given."); return; }
        if (Relic.Is(item.Id)) { GiveMythical(by, person, item, say); return; }
        if (item.IsStaffOnly && !IsStaff(person.Account, person.Character)) { say($"{item.Name} is for game masters only, and {person.Name} is none."); return; }
        int count = Math.Clamp(found.Count, 1, MostGiven);
        byte[] deed = Wire.Pack(Msg.Deed, w => { w.Write((byte)Deed.Give); w.Write(number); w.Write(count); w.Write(0); });
        if (person.Here is { } here) Owe(here, deed);
        else _store.Owe(person.Character, deed);
        string thing = count == 1 ? item.Name : $"{count} {item.Name}";
        Inform(person, $"{Signed(by)} gives you {thing}.");
        NoteDeed(by, "gives to", person.Account, person.Name, thing);
        say($"{person.Name} gets {thing}{(person.Here == null ? " when they come back" : "")}.");
    }

    private void History(Person person, Action<string> say)
    {
        say(WhereIs(person));
        var others = _store.Of(person.Account).Where(c => c.Id != person.Character).Select(c => c.Draft.Name).ToList();
        if (others.Count > 0) say($"Other characters: {string.Join(", ", others)}.");
        var all = _store.ConductOf(person.Account);
        if (all.Count == 0) say("Nothing is written down about them.");
        foreach (var entry in all.TakeLast(30)) say($"  {entry.At:yyyy-MM-dd HH:mm} UTC  {entry.By} {entry.What} {entry.Character}{(entry.Text == "" ? "" : ": " + entry.Text)}");
    }
}
