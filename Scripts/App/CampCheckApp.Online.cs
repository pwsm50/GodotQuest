using CampCheck.Net;
using CampCheck.UI;
using CampCheck.Game.Content;
using Godot;

namespace CampCheck;

// Logging in to a server, and what changes for the rest of the app while the player is there: characters come from the
// server and go back to it, and nothing of theirs is written to the single player folders.
public abstract partial class CampCheckApp
{
    private OnlineClient? _online;
    private string? _lost;
    private OnlinePage? _loginPage;
    /// <summary>Ends the wait for a choice in character select, to show the characters of another place.</summary>
    private Action? _reselect;

    internal OnlineClient? Online => _online;
    internal string CacheForTest => CampCheck.Shared.EqAssetsIndex.ResolveCacheRoot(_opts?.Cache);
    internal string AssetsForTest => CampCheck.Shared.EqAssetsIndex.ResolveAssetsRoot(_opts?.Assets);
    internal OnlinePage? LoginPage => _loginPage;

    internal void OpenLogin(string notice = "")
    {
        CanvasLayer? under = _front ?? _menu;
        if (under == null || _loginPage != null) return;
        var page = _loginPage = new OnlinePage(notice, _online?.Server, front: _front != null);
        page.Closed += CloseLogin;
        page.Quit += () => _frontChoice?.TrySetResult(false);
        page.LoggedOut += LogOutOfAll;
        page.PrivateChosen += () =>
        {
            CloseLogin();
            _private = true;
            if (_frontChoice != null) _frontChoice.TrySetResult(true);
            else LogOut();
        };
        page.Submitted += form => _ = LogInAsync(page, form);
        under.AddChild(page);
    }

    /// <summary>The player wants the private world of this computer, which needs no login.</summary>
    private bool _private;
    private CanvasLayer? _front;
    private TaskCompletionSource<bool>? _frontChoice;
    internal bool AtFront => _front != null;

    /// <summary>The first page of a game that has a common login: log in and choose a server, before any character is seen.</summary>
    /// <returns>False when the player wants to quit.</returns>
    private async Task<bool> WelcomeAsync(string? notice)
    {
        if (DisplayServer.GetName() != "headless") GameSettings.Mine.Apply();
        var choice = _frontChoice = new();
        _front = new CanvasLayer { Name = "Front", Layer = 60 };
        AddChild(_front);
        var dark = new ColorRect { Color = new Color(.018f, .025f, .040f) };
        _front.AddChild(dark);
        dark.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _reselect = () => choice.TrySetResult(true);
        OpenLogin(notice ?? "");
        bool goes = await choice.Task;
        _reselect = null;
        CloseLogin();
        _front.QueueFree();
        (_front, _frontChoice) = (null, null);
        return goes;
    }

    /// <summary>Whoever was on a server of the common login goes back to the first page.</summary>
    private void LogOutOfAll()
    {
        if (_online?.Server.Common != true || _reselect == null) return;
        CloseLogin();
        ForgetServer();
        _reselect();
    }

    private void CloseLogin()
    {
        _loginPage?.QueueFree();
        _loginPage = null;
    }

    private void OpenExpansions()
    {
        if (_menu == null || _menu.FindChild("ExpansionsPage", true, false) != null) return;
        var page = new ExpansionsPage(_online?.Server.Name, _online is { MaySetWorld: true } net ? net.SetWorld : null);
        page.Closed += page.QueueFree;
        _menu.AddChild(page);
    }

    private async Task LogInAsync(OnlinePage page, LoginForm form)
    {
        OnlineClient client;
        try { client = await OnlineClient.LogInAsync(this, form); }
        catch (OnlineException ex)
        {
            if (page == _loginPage) page.Fail(ex.Message, ex.Another, ex.AsksPassword, ex.LogInAgain);
            return;
        }
        catch (Exception ex)
        {
            GD.PushError("Logging in failed: " + ex);
            if (page == _loginPage) page.Fail("Something went wrong. See the game log for details.");
            return;
        }
        if (page != _loginPage || _reselect == null) { client.Close(); return; }
        CloseLogin();
        ForgetServer();
        _online = client;
        _private = false;
        client.SettingsChanged += ShowSettings;
        WorldSave.OnlineFolder = client.ZoneFolder;
        GameClock.Ahead = client.ClockAhead;
        Expansions.Set(client.Expansion);
        client.Unlocked += Expansions.Set;
        RecoveryRates.Set(client.Recovery);
        client.RecoveryChanged += RecoveryRates.Set;
        client.Till = null;
        client.Lost += why => _lost = why;
        client.Ending += _ => { if (_session?.Gameplay != null && !_changingZone && !Entering) SaveNow(); };
        GD.Print($"EverQuest: online on {client.Server.Name} as {client.Server.Account}");
        _reselect();
    }

    /// <summary>The host has just let the player change the world's settings, or no longer.</summary>
    private void ShowSettings()
    {
        if (_menu == null) return;
        _menu.OffersSettings = _online is not { MaySetWorld: false };
        // A page that is open shows the other kind now.
        if (_menu.FindChild("ExpansionsPage", true, false) is not { } open) return;
        Folio.Discard(open);
        if (_menu.OffersSettings) OpenExpansions();
    }

    /// <summary>Back to the private world of this computer.</summary>
    internal void LogOut()
    {
        _private = true;
        if (_online == null || _reselect == null) return;
        ForgetServer();
        _reselect();
    }

    private void ForgetServer()
    {
        _online?.Close();
        _online = null;
        _lost = null;
        WorldSave.OnlineFolder = null;
        GameClock.Ahead = 0;
        Weather.Forget();
        Expansions.Set(Expansions.Private);
        RecoveryRates.Set(RecoveryRates.Private);
    }

    /// <summary>Tells the server that the character is in this zone now. The world is complete by then.</summary>
    /// <param name="canReturn">The player has a zone to go back to when the server does not let them in here.</param>
    /// <returns>Why they have to go back there, or null.</returns>
    private async Task<string?> JoinAsync(bool canReturn = false)
    {
        if (_online is not { } net || _save == null || _session is not { Gameplay: { } game, Player: not null } world) return null;
        if (await net.EnterAsync(_save.Id, world.Place, game.LookNow(), game.MoveNow()) is { } problem)
        {
            if (canReturn && net.Connected) return problem;
            // Outside of a private copy that has closed the world goes on.
            if (world.Copy != null && net.Connected) (_closedCopy, _closedWhy) = (world, problem);
            else _lost ??= problem;
        }
        else if (IsInstanceValid(game)) game.ReturnToRooms();
        return null;
    }

    /// <summary>The private copy that the server did not let the player into.</summary>
    private WorldSession? _closedCopy;
    private string _closedWhy = "";

    private void LeaveClosedCopy()
    {
        if (_closedCopy is not { } world || _changingZone || Passing || Entering || _reconnect != null) return;
        _closedCopy = null;
        if (world != _session || world.Gate is not { } gate) return;
        world.Gameplay?.ShowMessage(_closedWhy, 5.0);
        _ = ChangeZoneAsync(gate.Out.Zone, ZoneNames.Of(gate.Out.Zone), arrival: gate.Out);
    }

    /// <summary>After the connection has ended. A change of zone or character finishes first.</summary>
    private void LeaveLostServer()
    {
        if (_lost is not { } why || _reconnect != null || Entering || _changingZone || _staging is { IsCompleted: false } || _online == null || _opts == null) return;
        if (_session?.Gameplay != null && _save != null && _online.CanResume) { _ = ReconnectAsync(_online, why); return; }
        GD.Print("EverQuest: offline. " + why);
        ForgetServer();
        _save = null;
        if (_session != null)
        {
            _session.DisposeWorld();
            _session = null;
            _ = SelectCharacterAsync(_opts, notice: why);
        }
        else if (_reselect != null)
        {
            _notice = why;
            _reselect();
        }
    }

    private string? _notice;
}
