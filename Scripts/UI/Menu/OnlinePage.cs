using static CampCheck.UI.Folio;
using CampCheck.Net;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The window where the player logs in and picks a server. With a common login (LoginPlace) it is the first page of the game: they log in, choose a
/// server of the one list, and press Play. This computer and servers of other people are small buttons there. Without a common login they pick a
/// server and log in there.
/// </summary>
internal sealed partial class OnlinePage : Control
{
    private enum View { LogIn, List, Other }

    private const int W = 980, Tallest = 1010, FieldsAt = 482;
    /// <summary>How large the window is on a screen of 1440 lines.</summary>
    private const float Small = .74f;
    private int H = Tallest;
    private View _view = View.Other;
    private readonly Panel _box;
    private readonly Control _name, _notice;
    private readonly bool _painted;
    /// <summary>Offers the private world and servers by address beside the common login: play.cmd -Private, never in the game that players get.</summary>
    internal static bool SideDoors { get; set; }
    private readonly ScrollContainer _list;
    private readonly CheckBox _remember;
    private readonly ColorRect _line;
    private readonly Button _play, _here, _elsewhere;
    /// <summary>Stands in the password field for a login that this computer remembers.</summary>
    private const string Dots = "••••••••••";
    private KeptLogin? _kept;
    private readonly LineEdit _address, _account, _password, _join;
    private readonly Label _status;
    /// <summary>The names of the fields and the fields, from top to bottom. The hidden ones leave no gap.</summary>
    private readonly List<(Label Name, LineEdit Edit)> _fields = [];
    private readonly VBoxContainer _rows;
    private readonly KnownServer? _current;
    /// <summary>What each server has answered while the page was open.</summary>
    private readonly Dictionary<string, (string State, string Account)> _answers = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _asked = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>The chosen server, empty while the player types an address, or <see cref="Common"/>.</summary>
    private string _chosen = "";
    /// <summary>The common login.</summary>
    private const string Common = "*";
    private readonly Button _login, _create, _back, _out;
    private readonly LinkButton _measures;
    private readonly Label _title;
    private readonly bool _common = LoginPlace.Read() != null || !ProjectCopy.Is;
    private static LoginSession? Session => LoginSession.Current;
    /// <summary>Another server than before answers at the address, and the player has been told.</summary>
    private bool _another;

    internal event Action<LoginForm>? Submitted;
    internal event Action? Closed;
    /// <summary>The world on this computer, which needs no login.</summary>
    internal event Action? PrivateChosen;
    internal event Action? LoggedOut;
    internal event Action? Quit;

    /// <param name="front">It is the first page of the game, with nothing behind it to go back to.</param>
    internal OnlinePage(string notice = "", KnownServer? current = null, bool front = false)
    {
        Name = "OnlinePage";
        MouseFilter = MouseFilterEnum.Stop;
        var dark = Skin.Alone(new ColorRect { Color = new Color("05070b"), MouseFilter = MouseFilterEnum.Ignore });
        AddChild(dark);
        dark.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _painted = TitleArt.Paint(this, .7f);
        if (!_painted) TitleArt.Night(this);
        _name = TitleArt.Name(this);
        _notice = TitleArt.Warn(this);
        var box = _box = Box(this, 0, 0, W, H, "101219", "433a2c", 16);
        _title = Txt(box, "Choose a Server", 60, 36, 500, 72, 48, Gold, true);
        // There to be found, but quieter than the buttons.
        _measures = At(box, new LinkButton { Name = "AntiCheat", Text = "Anti-Cheat Measures", FocusMode = FocusModeEnum.None, Underline = LinkButton.UnderlineMode.Always }, 0, 0, 0, 0);
        _measures.AddThemeFontSizeOverride("font_size", 23);
        _measures.AddThemeColorOverride("font_color", new Color(TitleLook.Skin.Tones.Section));
        _measures.AddThemeColorOverride("font_hover_color", new Color(TitleLook.Skin.Tones.Title));
        _measures.AddThemeColorOverride("font_pressed_color", new Color(TitleLook.Skin.Tones.Title));
        _measures.Pressed += ShowMeasures;
        _measures.MinimumSizeChanged += PlaceMeasures;
        Ready += PlaceMeasures;
        Rule(box, 60, 116, W - 120);

        _current = current;
        _list = Scroll(box, 60, 140, W - 120, 5 * RowHeight + 4 * 8, out _rows);
        _list.Name = "Servers";
        LineEdit Field(string name, string hint, bool secret = false)
        {
            var title = Txt(box, name, 60, FieldsAt, 260, 58, 25, "d8d0c0");
            var edit = At(box, new LineEdit { PlaceholderText = hint, Secret = secret, MaxLength = 100 }, 320, FieldsAt, W - 380, 58);
            Folio.Field(edit, 25);
            edit.TextSubmitted += _ => Submit(false);
            _fields.Add((title, edit));
            return edit;
        }
        _address = Field("Server address", "Name or number of the server");
        _account = Field("Account name", "3 to 20 letters and digits");
        _password = Field("Password", "At least 8 characters", secret: true);
        _address.TextChanged += _ => Doubt(false);
        _join = Field("Server password", "From the host, only for a new account");
        _account.TextChanged += _ => { if (_kept != null) { _kept = null; _password.Text = ""; } };
        _password.TextChanged += _ => _kept = null;
        // Whoever types over the dots means a new password.
        _password.FocusEntered += () => { if (_kept != null) _password.CallDeferred(LineEdit.MethodName.SelectAll); };
        _remember = At(box, new CheckBox { Name = "RememberMe", Text = "Remember Me", FocusMode = FocusModeEnum.None, MouseDefaultCursorShape = CursorShape.PointingHand }, 320, 0, 300, 44);
        _remember.AddThemeFontSizeOverride("font_size", 23);
        _status = Txt(box, notice, 60, H - 204, W - 120, 80, 23, "e8cf97", align: Center, wrap: true);
        _login = Btn(box, "Log In", 60, H - 116, 330, 72, () => Submit(false), true, 28);
        _create = Btn(box, "Create Account", 410, H - 116, 300, 72, () => Submit(true), size: 25);
        _out = Btn(box, "Log Out", 60, H - 116, 300, 72, LogOutOfAll, size: 25);
        _out.Name = "LogOutOfAll";
        _back = Btn(box, "Back", W - 250, 40, 190, 60, GoBack, size: 25);
        _play = Btn(box, "Play", 60, H - 116, 330, 72, () => Enter(_chosen), true, 28);
        _play.Name = "Play";
        _line = At(box, new ColorRect { Color = new Color("2a251f"), MouseFilter = MouseFilterEnum.Ignore }, 60, 0, W - 120, 2);
        _here = Btn(box, "This Computer", 60, 0, 270, 56, () => { if (ProjectCopy.Is) PrivateChosen?.Invoke(); }, size: 22);
        _here.Name = "ThisComputer";
        _elsewhere = Btn(box, "Another Server", 345, 0, 270, 56, () => { if (!ProjectCopy.Is) return; Report(""); Turn(View.Other); Choose(""); AskServers(); }, size: 22);
        _elsewhere.Name = "AnotherServer";
        _front = front;
        TitleLook.Wear(_box);
        Resized += Arrange;
        if (_common)
        {
            _remember.ButtonPressed = KeptLogin.Read() != null;
            Home();
            return;
        }
        Turn(View.Other);
        var known = KnownServer.Read();
        var handed = HandedServer.Read();
        if (handed != null && known.Any(s => s.Where.Equals(handed.Where, StringComparison.OrdinalIgnoreCase))) handed = null;
        if (handed != null) Choose(handed.Where, handed.JoinPassword);
        else Choose(known.FirstOrDefault()?.Where ?? ServerList.Read().FirstOrDefault() ?? "");
        if (known.Count == 0 && _chosen != "" && notice == "") Report("Welcome! Choose an account name and a password, then press Create Account.");
    }

    private readonly bool _front;

    private void Arrange()
    {
        float unit = TitleArt.Scale(Size), wide = TitleArt.NameWide * unit, middle = TitleArt.Middle(Size, _painted, wide);
        _name.Scale = Vector2.One * unit;
        _name.Position = new Vector2(middle - wide / 2, 44 * unit);
        // Between the name and the notice, low enough for the star on the lady's staff where there is room.
        float top = _name.Position.Y + (TitleArt.NameHigh + 24) * unit, end = Size.Y - _notice.Size.Y - 30 * unit;
        float scale = Math.Min(Small * unit, Math.Min((Size.X - 40) / W, (end - top) / H));
        _box.Scale = Vector2.One * scale;
        _box.Position = new Vector2(middle - W * scale / 2, Math.Min(top + (_painted ? 330 : 150) * unit, Math.Max(top, end - H * scale)));
    }

    /// <summary>The login, or the list for whoever is logged in.</summary>
    private void Home()
    {
        Turn(Session == null ? View.LogIn : View.List);
        Choose(Session == null ? Common : First());
    }

    /// <summary>The server where the player was last, or the first of the list.</summary>
    private static string First()
    {
        var offered = ServerList.Read();
        return KnownServer.Read().Where(s => s.Common && Listed(s.Where) != null).Select(s => s.Where).FirstOrDefault() ?? offered.FirstOrDefault(w => Listed(w) != null) ?? "";
    }

    private void Turn(View view)
    {
        _view = view;
        Fit();
    }

    /// <summary>Puts everything of this view in its place, and nothing else is seen.</summary>
    private void Fit()
    {
        bool small = _common && _view != View.Other, list = _view == View.List;
        int own = _view == View.Other && _common ? Math.Min(3, Own().Count + 1) : list ? Math.Clamp(Session?.Servers.Count ?? 0, 2, 5) : 5;
        // Nothing to choose from: only the address is asked for.
        if (_view == View.Other && _common && own == 1) own = 0;
        int rows = own == 0 ? 0 : own * RowHeight + (own - 1) * 8, fields = _view switch { View.LogIn => 160, View.List => 140 + rows + 12, _ => _common ? 140 + rows + 24 : FieldsAt };
        foreach (var (name, edit) in _fields)
        {
            name.Visible = edit.Visible;
            if (!edit.Visible) continue;
            (name.Position, edit.Position) = (new(name.Position.X, fields), new(edit.Position.X, fields));
            fields += 68;
        }
        _list.Visible = own > 0 && _view != View.LogIn;
        _list.Size = new Vector2(_list.Size.X, rows);
        _remember.Visible = _view == View.LogIn;
        _remember.Position = new Vector2(320, fields);
        if (_view == View.LogIn) fields += 48;
        // Without a common login the page keeps its size, whatever is asked.
        int height = !_common ? Tallest : fields + 276, buttons = height - 198;
        _status.Position = new Vector2(60, buttons - 86);
        _play.Visible = list;
        _out.Visible = list;
        _login.Visible = _view == View.LogIn || _view == View.Other;
        _create.Visible = _login.Visible;
        _here.Visible = _elsewhere.Visible = small && SideDoors && ProjectCopy.Is;
        _line.Position = new Vector2(60, height - 110);
        foreach (var button in new[] { _here, _elsewhere }) button.Position = new Vector2(button.Position.X, height - 82);
        _back.Text = _front && small ? "Quit" : "Back";
        // The two buttons that are there stand in the middle.
        foreach (var (first, second) in new[] { (_login, _create), (_play, _out) })
        {
            first.Position = new Vector2((W - first.Size.X - 20 - second.Size.X) / 2, buttons);
            second.Position = new Vector2(first.Position.X + first.Size.X + 20, buttons);
        }
        if (H != height || _box.Size.Y != height)
        {
            H = height;
            _box.Size = new Vector2(W, H);
        }
        PlaceMeasures();
        Arrange();
    }

    /// <summary>In the corner at the bottom right. How wide the text is, is only known once the page is shown.</summary>
    private void PlaceMeasures()
    {
        _measures.Size = _measures.GetCombinedMinimumSize();
        _measures.Position = new Vector2(W - 60 - _measures.Size.X, H - 54 - _measures.Size.Y / 2);
    }

    private void GoBack()
    {
        if (_common && _view == View.Other) { Report(""); Home(); }
        else if (_front) Quit?.Invoke();
        else Closed?.Invoke();
    }

    private const int RowHeight = 56;

    /// <summary>The list: this computer, the servers of the game, those that the player has added, and a way to add one.</summary>
    private void ShowServers()
    {
        Clear(_rows);
        _title.Text = _view switch { View.LogIn => "Log In", View.Other when _common => "Another Server", _ => "Choose a Server" };
        if (_view == View.LogIn) return;
        void Entry(string name, string about, bool chosen, Action press, Action? twice = null)
        {
            var row = Btn(_rows, "", 0, 0, W - 120, RowHeight, press);
            row.CustomMinimumSize = new Vector2(W - 120, RowHeight);
            Mark(row, chosen);
            if (twice != null) row.GuiInput += input => { if (input is InputEventMouseButton { DoubleClick: true, Pressed: true, ButtonIndex: MouseButton.Left }) Callable.From(twice).CallDeferred(); };
            Txt(row, name, 24, 0, 420, RowHeight, 25, chosen ? Gold : White, bold: true);
            Txt(row, about, 444, 0, 392, RowHeight, 21, Muted, align: Right);
        }
        if (!_common) Entry("This computer", "Your private world" + (_current == null ? "   ·   here now" : ""), false, () => PrivateChosen?.Invoke());
        bool list = _view == View.List;
        var known = list ? [] : Own();
        var offered = _common && !list ? [] : ServerList.Read().Where(w => !list || Listed(w) != null).ToList();
        var all = offered.Concat(known.Select(s => s.Where)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        foreach (string where in all)
        {
            string name = ServerList.NameOf(where);
            // Two of the same name can only be told apart by where they are.
            if (all.Any(w => w != where && ServerList.NameOf(w) == name)) name += $" ({where})";
            var (state, account) = _answers.GetValueOrDefault(where, ("…", ""));
            if (Account(where) is { Length: > 0 } own) account = own;
            string about = string.Join("   ·   ", new[] { account, state, _current?.Where == where ? "here now" : "" }.Where(t => t != ""));
            Entry(name, about, where.Equals(_chosen, StringComparison.OrdinalIgnoreCase), () => Choose(where), list ? () => Enter(where) : null);
        }
        if (!list) Entry(_common ? "New Address" : "Another Server", "", _chosen == "", () => Choose(""));
        TitleLook.Wear(_rows);
        _play.Disabled = _login.Disabled || Listed(_chosen) == null;
    }

    /// <summary>Those that the player has added, and without a common login all that they know. One of a common login is only offered by that.</summary>
    private static List<KnownServer> Own() => KnownServer.Read().Where(s => !s.Common).ToList();

    private static ListedServer? Listed(string where) => LoginPlace.Read() == null ? null : Session?.Servers.FirstOrDefault(s => KnownServer.Split(s.Where) is { } a && KnownServer.Split(where) == a);

    private static string Account(string where) => LoginSession.Current != null && Listed(where) != null ? "" : KnownServer.Read().Find(s => s.Where.Equals(where, StringComparison.OrdinalIgnoreCase))?.Account ?? "";

    /// <summary>Asks every server in the list once who plays there.</summary>
    private void AskServers()
    {
        foreach (string where in ServerList.Read().Concat(Own().Select(s => s.Where)))
            if (_asked.Add(where)) _ = AskAsync(where);
    }

    /// <summary>Everything that is checked and kept, for everybody to read before they log in.</summary>
    private void ShowMeasures()
    {
        var page = new AntiCheatPage();
        page.Closed += page.QueueFree;
        AddChild(page);
    }

    private async Task AskAsync(string where)
    {
        if (KnownServer.Split(where) is not { } place) return;
        var known = KnownServer.Read();
        var server = known.Find(s => s.Where.Equals(where, StringComparison.OrdinalIgnoreCase)) ?? new KnownServer { Address = place.Address, Port = place.Port };
        string state, account = "", news = "";
        try
        {
            var (players, certificate) = await OnlineClient.LookAsync(this, server);
            state = $"{players} playing";
            // The same server as before at another address: the player still has an account there.
            if (Listed(where) == null) account = known.Find(s => s.Certificate == certificate && !s.Common)?.Account ?? "";
        }
        catch (OnlineException ex) { (state, news) = (ex.Outdated ? "Update needed" : ex.Final ? "Another version" : "Offline", ex.Outdated ? ex.Message : ""); }
        if (!IsInstanceValid(this) || !IsInsideTree()) return;
        // Said before anybody presses Play in vain.
        if (news != "" && _view != View.LogIn && _status.Text == "") Report(news);
        _answers[where] = (state, account);
        if (_chosen == where && _account.Text == "") _account.Text = account;
        ShowServers();
    }

    /// <param name="where">The server, or empty for one whose address the player types.</param>
    private void Choose(string where, string joinPassword = "")
    {
        _chosen = where;
        string account = where == Common ? KnownServer.Read().Find(s => s.Common)?.Account ?? "" : where == "" ? "" : Account(where) is { Length: > 0 } own ? own : _answers.GetValueOrDefault(where, ("", "")).Item2;
        (_address.Text, _account.Text, _password.Text, _join.Text) = (where, account, "", joinPassword);
        if (where == Common)
        {
            _kept = KeptLogin.Read();
            if (_kept != null) (_account.Text, _password.Text) = (_kept.Account, Dots);
        }
        AskJoinPassword(joinPassword != "");
        Doubt(false);
        ShowServers();
        if (IsInsideTree()) Begin();
    }

    /// <summary>The first field that is still empty.</summary>
    private void Begin()
    {
        if (_account.Visible) FirstEmpty();
    }

    private void FirstEmpty()
    {
        if (_kept == null) Empty();
    }

    private void Empty() => (_address.Text == "" ? _address : _account.Text == "" ? _account : _password).GrabFocus();

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Begin();
        AskServers();
        if (_common && Session != null) _ = RefreshAsync();
    }

    /// <summary>A server may have come or gone since the player logged in.</summary>
    private async Task RefreshAsync()
    {
        try { await LoginClient.RefreshAsync(this); }
        catch (OnlineException ex)
        {
            if (!IsInstanceValid(this) || !IsInsideTree()) return;
            if (ex.LogInAgain && _view == View.List) Home();
            Report(ex.Message);
            return;
        }
        if (!IsInstanceValid(this) || !IsInsideTree() || _view != View.List) return;
        // The chosen one may be gone.
        if (Listed(_chosen) == null) _chosen = First();
        ShowList();
    }

    private void ShowList()
    {
        // The list may have become longer or shorter.
        Fit();
        ShowServers();
        AskServers();
        if (_view == View.List && Session is { Servers.Count: 0 }) Report("No server is open to your account right now.");
    }

    private async Task SignInAsync(string account, string password, bool create)
    {
        bool remember = _remember.ButtonPressed;
        try
        {
            if (_kept is { } kept) { await LoginClient.ReturnAsync(this, kept); if (!remember) KeptLogin.Forget(); }
            else await LoginClient.SignInAsync(this, account, password, create, remember);
        }
        catch (OnlineException ex)
        {
            if (!IsInstanceValid(this) || !IsInsideTree()) return;
            Fail(ex.Message);
            if (ex.LogInAgain) { (_kept, _password.Text, _account.Text) = (null, "", account); _password.GrabFocus(); }
            return;
        }
        if (!IsInstanceValid(this) || !IsInsideTree()) return;
        Busy(false);
        Report("");
        Home();
        ShowList();
    }

    /// <summary>Play, on a server of the list. The player is logged in already.</summary>
    private void Enter(string where)
    {
        if (_login.Disabled || Listed(where) is not { } server || KnownServer.Split(server.Where) is not { } place) return;
        string joinPassword = _chosen == where ? _join.Text.Trim() : "";
        if (_chosen != where) Choose(where);
        Busy(true);
        Report("Connecting…");
        Submitted?.Invoke(new LoginForm(place.Address, place.Port, Session!.Account, "", joinPassword, false, false, server.Fingerprint));
    }

    private void LogOutOfAll()
    {
        LoginSession.Current = null;
        Report("");
        Home();
        // Whoever was on one of the servers has left it too.
        LoggedOut?.Invoke();
    }

    internal void Use(string address, string account, string password, string joinPassword)
    {
        bool asks = AsksJoinPassword;
        if (_common && (address == Common) != (_view == View.LogIn)) Turn(address == Common ? View.LogIn : View.Other);
        Choose(address == Common || ServerList.Has(address) || Own().Any(s => s.Where == address) ? address : "");
        (_address.Text, _account.Text, _password.Text, _join.Text) = (address, account, password, joinPassword);
        _kept = null;
        AskJoinPassword(asks);
    }

    internal bool AsksJoinPassword => _join.Visible;

    private void AskJoinPassword(bool ask)
    {
        _join.Visible = ask;
        _address.Visible = _view == View.Other && _chosen == "";
        // An address may belong to the common login too, and then nothing else is needed.
        _account.Visible = _password.Visible = _view != View.List;
        Fit();
    }

    private void Doubt(bool another)
    {
        _another = another;
        (_login.Text, _create.Text) = another ? ("Log In Anyway", "Create Anyway") : ("Log In", "Create Account");
    }

    internal string Status => _status.Text;

    internal void Submit(bool create)
    {
        if (_login.Disabled) return;
        if (_view == View.List) { Enter(_chosen); return; }
        if (KnownServer.Split(_address.Text) is not { } where) { Report("Enter the server's address, such as 192.168.1.20."); return; }
        string account = _account.Text.Trim();
        // The server says whether it takes the common login.
        bool perhaps = _common && Session != null && _chosen == "" && account == "" && _password.Text == "";
        if (create && _kept != null) { (_kept, _password.Text) = (null, ""); Report("Choose an account name and a password."); _account.GrabFocus(); return; }
        if (create && ServerStore.WhyNotAccount(account, _password.Text) is { } problem) { Report(problem); return; }
        if (!perhaps && (account == "" || _password.Text == "")) { Report("Enter your account name and password."); return; }
        Busy(true);
        Report("Connecting…");
        if (_chosen == Common) { _ = SignInAsync(account, _password.Text, create); return; }
        Submitted?.Invoke(new LoginForm(where.Address, where.Port, account, _password.Text, _join.Text.Trim(), create, _another));
    }

    private void Busy(bool busy) => _login.Disabled = _create.Disabled = _back.Disabled = _out.Disabled = _here.Disabled = _elsewhere.Disabled = _play.Disabled = busy;

    /// <summary>Says what went wrong and lets the player try again.</summary>
    /// <param name="another">Another server than before answers at the address.</param>
    /// <param name="asksPassword">The host lets nobody make an account without the server's password.</param>
    /// <param name="logInAgain">Nobody is logged in at the common login any more.</param>
    internal void Fail(string why, bool another = false, bool asksPassword = false, bool logInAgain = false)
    {
        Busy(false);
        if (logInAgain && _common) Home();
        Report(why);
        Doubt(another);
        if (!asksPassword) return;
        AskJoinPassword(true);
        _join.GrabFocus();
    }

    private void Report(string text) => _status.Text = text;

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        // The pages behind must not react to keys meant for this window.
        if (GetNodeOrNull("AntiCheatPage") is null && @event is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape or Key.Enter or Key.KpEnter } key && !_back.Disabled)
        {
            if (key.Keycode != Key.Escape) { if (_view == View.List) Enter(_chosen); else if (_kept != null) Submit(false); }
            // Nobody should leave the game by accident.
            else if (!_front || _view == View.Other && _common) GoBack();
        }
        GetViewport().SetInputAsHandled();
    }
}
