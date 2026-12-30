using System.Text.Json;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Shared;
using Godot;

namespace CampCheck.Net;

// Which expansions are open on this server. The host decides on the settings page or with a command. docs/reference/expansions.md.
internal sealed partial class GameServer
{
    private HostPage? _page;

    /// <summary>The page with the checkboxes, on the port after the game's.</summary>
    internal void OpenPage()
    {
        bool IsCase(int n) => _cases.Any(c => c.Number == n);
        const string NoCase = "Somebody has already decided about that report.";
        var choices = new Dictionary<string, (Func<int, bool>, string, Action<int>)>
        {
            ["/open"] = (n => n == Expansions.Clean(n), "There is no such expansion.", open => _due.Enqueue(() => Unlock(open))),
            ["/killing"] = (n => n >= 0 && n < KillingWords.Length, "There is no such rule.", rule => _due.Enqueue(() => AllowKilling(rule))),
            ["/teams"] = (n => n >= 0 && n < TeamWords.Length, "There are no such teams.", rule => _due.Enqueue(() => DivideTeams(rule))),
            ["/cheating"] = (n => n >= 0 && n < WatchWords.Length, "There is no such choice.", mode => _due.Enqueue(() => SetWatch(mode))),
            ["/dismiss"] = (IsCase, NoCase, Decides("dismiss")), ["/warn"] = (IsCase, NoCase, Decides("warn")), ["/kick"] = (IsCase, NoCase, Decides("kick")),
            ["/undo"] = (n => _cases.Any(c => c.Number == n && c.CanUndo), NoCase, Decides("undo")), ["/ban"] = (IsCase, NoCase, Decides("ban")),
            ["/items"] = (n => n is 0 or 1, "That is neither yes nor no.", yes => _due.Enqueue(() => AllowTaking(yes == 1))),
        };
        for (int i = 0; i < RecoveryRates.Names.Length; i++)
        {
            int which = i;
            choices["/recovery" + i] = (percent => RecoveryRates.IsRate(which, percent), $"Enter a whole number from {RecoveryRates.LeastOf(which)} to {RecoveryRates.MostOf(which)}.", percent => _due.Enqueue(() => ChangeRecovery(RecoveryRates.Current.With(which, percent))));
        }
        var page = new HostPage(PageState, choices, new()
        {
            ["/password"] = (ServerStore.WhyNotJoinPassword, password => _due.Enqueue(() => AskNewPlayers(password))),
            ["/staff"] = (words => words.Length is 0 or > 80 ? "Enter the name of a character." : null, FromPage(Appoint)),
            ["/petition"] = (words => words.Length > Staff.MostArg ? "That is too long." : null, FromPage((words, say) => StaffCommand(null, "petitions", Plainly(words), 0, say))),
        }, ReportText, PanelState, RunForPanel);
        if (!page.Start(_store.Settings.Port + 1)) { Print("The settings page could not be opened, because its ports are taken."); return; }
        _page = page;
        Print($"Settings page, on this computer only: {page.Address}");
    }

    internal string? PageAddress => _page?.Address;

    /// <summary>The page asks from another thread, and right after a choice that the server has yet to carry out.</summary>
    private string PageState()
    {
        if (!_due.IsEmpty)
        {
            // It may be set after nobody waits any more, so it is not disposed here.
            var done = new ManualResetEventSlim();
            _due.Enqueue(done.Set);
            done.Wait(2000);
        }
        object? staff = null;
        var asked = new ManualResetEventSlim();
        _due.Enqueue(() => { try { staff = StaffPage(); } finally { asked.Set(); } });
        asked.Wait(2000);
        int open = Expansions.Open;
        return JsonSerializer.Serialize(new { name = _store.Settings.Name, password = _store.Settings.JoinPassword, open, says = Expansions.Describe(open), expansions = Expansions.Names.Select((n, i) => new { name = n, about = Expansions.Brings[i] }), killing = KillingState(), cheating = CheatState(), staff,
            recovery = RecoveryRates.Names.Select((n, i) => new { name = n, percent = RecoveryRates.Current.At(i), least = RecoveryRates.LeastOf(i), most = RecoveryRates.MostOf(i) }) });
    }

    private void SetExpansion(string arg)
    {
        if (arg != "")
        {
            int chosen = int.TryParse(arg, out int number) ? number - 1 : Array.FindIndex(Expansions.Names, n => n.Contains(arg, StringComparison.OrdinalIgnoreCase));
            if (chosen < 0 || chosen != Expansions.Clean(chosen)) { Print("There is no such expansion."); arg = ""; }
            else Unlock(chosen);
        }
        for (int i = 0; i < Expansions.Names.Length; i++) Print($"  {i + 1}  {(Expansions.Has(i) ? "[x]" : "[ ]")} {Expansions.Names[i]}");
        if (arg == "") Print("Use: expansions <number or name>. It opens that expansion and all before it, and closes the later ones.");
    }

    /// <summary>Why somebody cannot be in a zone, or null. Each game asks this before it sets out. The server asks again, because it only has the game's word for it.</summary>
    /// <param name="character">Whom they are about to play, when that is not the one they play now.</param>
    /// <param name="from">Where they were last. Whoever is behind a closed way can stay and move around there.</param>
    private string? WhyClosed(Guest guest, string from, string to, string? character = null)
        => EqAssetsIndex.CleanKey(ZoneCopy.CodeOf(to)) == StaffShops.Zone && EqAssetsIndex.CleanKey(ZoneCopy.CodeOf(from)) != StaffShops.Zone && !IsStaff(guest.Account, character ?? guest.Character) ? StaffShops.Closed
            : guest.Account?.Debug == true || ZoneExits.IsOpen(EqAssetsIndex.CleanKey(ZoneCopy.CodeOf(from)), EqAssetsIndex.CleanKey(to = ZoneCopy.CodeOf(to))) ? null : $"The host has not opened {Expansions.Names[Math.Clamp(ZoneExits.Era(EqAssetsIndex.CleanKey(to)), 0, Expansions.Names.Length - 1)]} yet.";

    /// <summary>Who may enter Sunset Home and use the gear from there: a character of the highest rank, and whoever has the host's debug tools.</summary>
    private bool IsStaff(Account? account, string character) => account?.Debug == true || character != "" && _store.RankOf(character) >= StaffRank.GameMaster;

    /// <summary>Gives a player the debug tools or takes them away.</summary>
    private void LetDebug(string name)
    {
        // With "on" or "off" a second click on an old page changes nothing.
        bool? wish = null;
        if (name.Split(' ', StringSplitOptions.RemoveEmptyEntries) is [var who, var how] && how.ToLowerInvariant() is "on" or "off") (name, wish) = (who, how.Equals("on", StringComparison.OrdinalIgnoreCase));
        if (name == "")
        {
            foreach (var a in _store.Accounts.Where(a => a.Debug)) Print($"  {a.Name}");
            Print("Use: debug <account or character> [on or off]. It gives them the debug tools, or takes them away again.");
            return;
        }
        var account = _guests.Values.FirstOrDefault(g => g.Look?.Name.Equals(name, StringComparison.OrdinalIgnoreCase) == true)?.Account ?? _store.Owner(name);
        if (account == null) { Print("There is nobody of that name."); return; }
        if (wish == account.Debug) { Print($"{account.Name} {(account.Debug ? "already has" : "does not have")} the debug tools."); return; }
        // Their last save may be older than what they have just given themselves.
        if (account.Debug) foreach (var guest in _guests.Values.Where(g => g.Account == account && g.Playing)) _store.MarkGifted(account, guest.Character, true);
        _store.LetDebug(account, !account.Debug);
        foreach (var guest in _guests.Values.Where(g => g.Account == account)) Send(guest, Msg.Debugging, w => w.Write(account.Debug));
        Log($"{account.Name} {(account.Debug ? "now has" : "no longer has")} the debug tools.");
    }

    /// <summary>Lets an account change the world's settings from the game, or no longer.</summary>
    private void LetSettings(string name)
    {
        if (name == "")
        {
            foreach (var a in _store.Accounts.Where(a => a.WorldSettings)) Print($"  {a.Name}");
            Print("Use: worldsettings <account or character> on|off. On lets them change the expansions, the experience rate, the respawn times and the regeneration rates from their game.");
            return;
        }
        string[] words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        bool? wanted = words.Length < 2 ? null : words[^1].ToLowerInvariant() switch { "on" => true, "off" => false, _ => null };
        if (wanted != null) name = string.Join(' ', words[..^1]);
        var account = _guests.Values.FirstOrDefault(g => g.Look?.Name.Equals(name, StringComparison.OrdinalIgnoreCase) == true)?.Account ?? _store.Owner(name);
        if (account == null) { Print($"{name} has never been on this server. They have to log in to it once first."); return; }
        _store.LetSettings(account, wanted ?? !account.WorldSettings);
        foreach (var guest in _guests.Values.Where(g => g.Account == account)) TellSettings(guest);
        Log($"{account.Name} {(account.WorldSettings ? "may now" : "may no longer")} change the world settings.");
    }

    private void TellSettings(Guest guest) => Send(guest, Msg.WorldSettings, w => w.Write(guest.Account!.WorldSettings));

    /// <summary>A change from a game. Only the server knows who may, so a game that asks without the right gets nothing but the answer that it has none.</summary>
    private void ChangeSettings(Guest guest, int which, int value)
    {
        if (guest.Account!.WorldSettings != true) { TellSettings(guest); return; }
        if (which == 0 && value == Expansions.Clean(value)) Unlock(value);
        else if (which >= 1 && which <= RecoveryRates.Names.Length && RecoveryRates.IsRate(which - 1, value)) ChangeRecovery(RecoveryRates.Current.With(which - 1, value));
        else throw new InvalidDataException("There is no such setting.");
        LogOften($"{guest.Account.Name} has changed the world settings from their game.");
    }

    private void Unlock(int open)
    {
        open = Expansions.Clean(open);
        if (open == Expansions.Open) return;
        bool more = open > Expansions.Open;
        string what = Expansions.Names[more ? open : open + 1];
        _store.Settings.Expansions = open;
        _store.SaveSettings();
        Expansions.Set(open);
        foreach (var guest in _guests.Values.Where(g => g.Account != null)) Send(guest, Msg.Unlocked, w => w.Write((byte)open));
        Tell(_guests.Values.Where(g => g.Playing), more ? $"The host has opened {what}." : $"The host has closed {what}. Those who are there can still leave.");
        Log($"The server now has {Expansions.Describe(open)}.");
    }
}
