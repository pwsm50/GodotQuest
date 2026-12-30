using static CampCheck.UI.Folio;
using CampCheck.Net;
using Godot;

namespace CampCheck.UI;

/// <summary>
/// The window in front of the menu where the player logs in and picks a server. With a common login (LoginPlace) they log in first and then only click
/// a server. Without one they pick a server and log in there.
/// </summary>
internal sealed partial class OnlinePage : Control
{
    private const int W = 980, H = 970, FieldsAt = 482;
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
    /// <summary>The common login, or once logged in its list, where a click is enough.</summary>
    private const string Common = "*";
    private readonly Button _login, _create, _back, _out;
    private readonly Label _title;
    private readonly bool _common = LoginPlace.Read() != null;
    private static LoginSession? Session => LoginSession.Current;
    /// <summary>Another server than before answers at the address, and the player has been told.</summary>
    private bool _another;

    internal event Action<LoginForm>? Submitted;
    internal event Action? Closed;
    /// <summary>The world on this computer, which needs no login.</summary>
    internal event Action? PrivateChosen;

    internal OnlinePage(string notice = "", KnownServer? current = null)
    {
        Name = "OnlinePage";
        MouseFilter = MouseFilterEnum.Stop;
        var dim = new ColorRect { Color = new Color(.012f, .016f, .026f, .72f), MouseFilter = MouseFilterEnum.Ignore };
        AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var box = Box(this, 0, 0, W, H, "101219", "433a2c", 16);
        Corners(box, W, H);
        _title = Txt(box, "Choose a Server", 60, 36, 500, 72, 48, Gold, true);
        Btn(box, "Anti-Cheat Measures", W - 400, 40, 340, 60, ShowMeasures, size: 25).Name = "AntiCheat";
        Rule(box, 60, 116, W - 120);

        _current = current;
        Scroll(box, 60, 140, W - 120, 5 * RowHeight + 4 * 8, out _rows).Name = "Servers";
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
        _status = Txt(box, notice, 60, H - 204, W - 120, 80, 23, "e8cf97", align: Center, wrap: true);
        _login = Btn(box, "Log In", 60, H - 116, 330, 72, () => Submit(false), true, 28);
        _create = Btn(box, "Create Account", 410, H - 116, 300, 72, () => Submit(true), size: 25);
        _out = Btn(box, "Log Out", 60, H - 116, 300, 72, LogOutOfAll, size: 25);
        _out.Name = "LogOutOfAll";
        _back = Btn(box, "Back", W - 250, H - 116, 190, 72, () => Closed?.Invoke(), size: 25);
        AskJoinPassword(false);
        void Arrange()
        {
            box.Scale = Vector2.One * Math.Min(1.3f, Math.Min((Size.X - 40) / W, (Size.Y - 40) / H));
            box.Position = (Size - box.Size * box.Scale) / 2;
        }
        Resized += Arrange;
        if (_common)
        {
            Choose(Common);
            return;
        }
        var known = KnownServer.Read();
        var handed = HandedServer.Read();
        if (handed != null && known.Any(s => s.Where.Equals(handed.Where, StringComparison.OrdinalIgnoreCase))) handed = null;
        if (handed != null) Choose(handed.Where, handed.JoinPassword);
        else Choose(known.FirstOrDefault()?.Where ?? ServerList.Read().FirstOrDefault() ?? "");
        if (known.Count == 0 && _chosen != "" && notice == "") Report("Welcome! Choose an account name and a password, then press Create Account.");
    }

    private const int RowHeight = 56;

    /// <summary>The list: this computer, the servers of the game, those that the player has added, and a way to add one.</summary>
    private void ShowServers()
    {
        Clear(_rows);
        _title.Text = _common && Session == null ? "Log In" : "Choose a Server";
        void Entry(string name, string about, bool chosen, Action press)
        {
            var row = Btn(_rows, "", 0, 0, W - 120, RowHeight, press);
            row.CustomMinimumSize = new Vector2(W - 120, RowHeight);
            Mark(row, chosen);
            Txt(row, name, 24, 0, 420, RowHeight, 25, chosen ? Gold : White, bold: true);
            Txt(row, about, 444, 0, 392, RowHeight, 21, Muted, align: Right);
        }
        Entry("This computer", "Your private world" + (_current == null ? "   ·   here now" : ""), false, () => PrivateChosen?.Invoke());
        if (_common && Session == null) Entry("EverQuest Servers", "", _chosen == Common, () => Choose(Common));
        var known = Own();
        var offered = ServerList.Read();
        var all = offered.Concat(known.Select(s => s.Where)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        foreach (string where in all)
        {
            string name = ServerList.NameOf(where);
            // Two of the same name can only be told apart by where they are.
            if (all.Any(w => w != where && ServerList.NameOf(w) == name)) name += $" ({where})";
            var (state, account) = _answers.GetValueOrDefault(where, ("…", ""));
            if (Account(where) is { Length: > 0 } own) account = own;
            string about = string.Join("   ·   ", new[] { account, state, _current?.Where == where ? "here now" : "" }.Where(t => t != ""));
            Entry(name, about, where.Equals(_chosen, StringComparison.OrdinalIgnoreCase), () => { if (Listed(where) != null) Enter(where); else Choose(where); });
        }
        Entry("Another Server", "", _chosen == "", () => Choose(""));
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
        string state, account = "";
        try
        {
            var (players, certificate) = await OnlineClient.LookAsync(this, server);
            state = $"{players} playing";
            // The same server as before at another address: the player still has an account there.
            if (Listed(where) == null) account = known.Find(s => s.Certificate == certificate && !s.Common)?.Account ?? "";
        }
        catch (OnlineException ex) { state = ex.Final ? "Another version" : "Offline"; }
        if (!IsInstanceValid(this) || !IsInsideTree()) return;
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

    private void FirstEmpty() => (_address.Text == "" ? _address : _account.Text == "" ? _account : _password).GrabFocus();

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
            if (ex.LogInAgain) Choose(Common);
            Report(ex.Message);
            return;
        }
        if (IsInstanceValid(this) && IsInsideTree()) ShowList();
    }

    private void ShowList()
    {
        ShowServers();
        AskServers();
        if (_chosen == Common && Session is { Servers.Count: 0 }) Report("No server is open to your account right now.");
    }

    private async Task SignInAsync(string account, string password, bool create)
    {
        try { await LoginClient.SignInAsync(this, account, password, create); }
        catch (OnlineException ex)
        {
            if (IsInstanceValid(this) && IsInsideTree()) Fail(ex.Message);
            return;
        }
        if (!IsInstanceValid(this) || !IsInsideTree()) return;
        Busy(false);
        Report("");
        Choose(Common);
        ShowList();
    }

    /// <summary>To a server of the list. The player is logged in already.</summary>
    private void Enter(string where)
    {
        if (_login.Disabled || Listed(where) is not { } server || KnownServer.Split(server.Where) is not { } place) return;
        string joinPassword = _chosen == where ? _join.Text.Trim() : "";
        if (_chosen != where) Choose(where);
        Busy(true);
        Report("Connecting…");
        Submitted?.Invoke(new LoginForm(place.Address, place.Port, Session!.Account, "", joinPassword, false, false, server.Fingerprint));
    }

    /// <summary>Whoever plays on a server stays there. Only the list is gone.</summary>
    private void LogOutOfAll()
    {
        LoginSession.Current = null;
        Report("");
        Choose(Common);
    }

    internal void Use(string address, string account, string password, string joinPassword)
    {
        bool asks = AsksJoinPassword;
        Choose(address == Common || ServerList.Has(address) || Own().Any(s => s.Where == address) ? address : "");
        (_address.Text, _account.Text, _password.Text, _join.Text) = (address, account, password, joinPassword);
        AskJoinPassword(asks);
    }

    internal bool AsksJoinPassword => _join.Visible;

    private void AskJoinPassword(bool ask)
    {
        bool listed = Session != null && (_chosen == Common || Listed(_chosen) != null);
        _join.Visible = ask;
        _address.Visible = _chosen == "";
        // An address may belong to the common login too, and then nothing else is needed.
        _account.Visible = _password.Visible = !listed;
        _out.Visible = listed && !ask;
        _login.Visible = !listed || ask;
        _create.Visible = !listed;
        int y = FieldsAt;
        foreach (var (name, edit) in _fields)
        {
            name.Visible = edit.Visible;
            if (!edit.Visible) continue;
            (name.Position, edit.Position) = (new(name.Position.X, y), new(edit.Position.X, y));
            y += 68;
        }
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
        if (Session != null && Listed(_chosen) != null) { Enter(_chosen); return; }
        if (KnownServer.Split(_address.Text) is not { } where) { Report("Enter the server's address, such as 192.168.1.20."); return; }
        string account = _account.Text.Trim();
        // The server says whether it takes the common login.
        bool perhaps = _common && Session != null && _chosen == "" && account == "" && _password.Text == "";
        if (create && ServerStore.WhyNotAccount(account, _password.Text) is { } problem) { Report(problem); return; }
        if (!perhaps && (account == "" || _password.Text == "")) { Report("Enter your account name and password."); return; }
        Busy(true);
        Report("Connecting…");
        if (_chosen == Common) { _ = SignInAsync(account, _password.Text, create); return; }
        Submitted?.Invoke(new LoginForm(where.Address, where.Port, account, _password.Text, _join.Text.Trim(), create, _another));
    }

    private void Busy(bool busy) => _login.Disabled = _create.Disabled = _back.Disabled = _out.Disabled = busy;

    /// <summary>Says what went wrong and lets the player try again.</summary>
    /// <param name="another">Another server than before answers at the address.</param>
    /// <param name="asksPassword">The host lets nobody make an account without the server's password.</param>
    /// <param name="logInAgain">Nobody is logged in at the common login any more.</param>
    internal void Fail(string why, bool another = false, bool asksPassword = false, bool logInAgain = false)
    {
        Busy(false);
        if (logInAgain && _common) Choose(Common);
        // A server of the list is chosen by a click, so nothing stays chosen after a click that led nowhere.
        else if (!asksPassword && Listed(_chosen) != null) Choose(Common);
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
        if (GetNodeOrNull("AntiCheatPage") is null && @event is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape } && !_back.Disabled) Closed?.Invoke();
        GetViewport().SetInputAsHandled();
    }
}
