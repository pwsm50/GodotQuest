using static CampCheck.UI.Folio;
using CampCheck.Net;
using Godot;

namespace CampCheck.UI;

/// <summary>The window in front of the menu where the player picks a server and logs in.</summary>
internal sealed partial class OnlinePage : Control
{
    private const int W = 980, H = 970, Shown = 3;
    private readonly LineEdit _address, _account, _password, _join;
    private readonly Label _status;
    private readonly Label _joinName;
    private readonly Button _login, _create, _back;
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
        Txt(box, "Choose a Server", 60, 36, 500, 72, 48, Gold, true);
        Btn(box, "Anti-Cheat Measures", W - 400, 40, 340, 60, ShowMeasures, size: 25).Name = "AntiCheat";
        Rule(box, 60, 116, W - 120);

        var known = KnownServer.Read();
        int y = 140;
        Label Entry(string name, string about, bool here, Action press)
        {
            var row = Btn(box, "", 60, y, W - 120, 56, press);
            Txt(row, name, 24, 0, 420, 56, 25, here ? Gold : White, bold: true);
            var says = Txt(row, here ? about + "   ·   here now" : about, 380, 0, 456, 56, 21, Muted, align: Right);
            y += 64;
            return says;
        }
        Entry("This computer", "Your private world", current == null, () => PrivateChosen?.Invoke());
        var handed = HandedServer.Read();
        if (handed != null && known.Any(s => s.Where.Equals(handed.Where, StringComparison.OrdinalIgnoreCase))) handed = null;
        if (handed != null) Entry(handed.Name, "New", false, () => Take(handed));
        foreach (var server in known.Take(handed != null ? Shown - 1 : Shown))
        {
            bool here = current != null && server.Where == current.Where;
            var says = Entry(server.Name, $"{server.Account}   ·   …", here, () => Fill(server));
            Ready += () => _ = CountAsync(server, says, here ? "   ·   here now" : "");
        }
        y += 14;
        Label title;
        LineEdit Field(string name, string hint, bool secret = false)
        {
            title = Txt(box, name, 60, y, 260, 58, 25, "d8d0c0");
            var edit = At(box, new LineEdit { PlaceholderText = hint, Secret = secret, MaxLength = 100 }, 320, y, W - 380, 58);
            Folio.Field(edit, 25);
            edit.TextSubmitted += _ => Submit(false);
            y += 72;
            return edit;
        }
        _address = Field("Server address", "Name or number of the server");
        _account = Field("Account name", "3 to 20 letters and digits");
        _password = Field("Password", "At least 8 characters", secret: true);
        _address.TextChanged += _ => Doubt(false);
        _join = Field("Server password", "From the host, only for a new account");
        _joinName = title;
        AskJoinPassword(false);
        _status = Txt(box, notice, 60, y + 2, W - 120, 84, 23, "e8cf97", align: Center, wrap: true);
        _login = Btn(box, "Log In", 60, H - 116, 330, 72, () => Submit(false), true, 28);
        _create = Btn(box, "Create Account", 410, H - 116, 300, 72, () => Submit(true), size: 25);
        _back = Btn(box, "Back", W - 250, H - 116, 190, 72, () => Closed?.Invoke(), size: 25);
        void Arrange()
        {
            box.Scale = Vector2.One * Math.Min(1.3f, Math.Min((Size.X - 40) / W, (Size.Y - 40) / H));
            box.Position = (Size - box.Size * box.Scale) / 2;
        }
        Resized += Arrange;
        if (handed != null)
        {
            Take(handed);
            if (notice == "") Report("Welcome! Choose an account name and a password, then press Create Account.");
        }
        else if (known.Count > 0) Fill(known[0]);
    }

    /// <summary>Everything that is checked and kept, for everybody to read before they log in.</summary>
    private void ShowMeasures()
    {
        var page = new AntiCheatPage();
        page.Closed += page.QueueFree;
        AddChild(page);
    }

    /// <summary>What the row of a known server says: how many play there, or that nobody answers.</summary>
    private async Task CountAsync(KnownServer server, Label says, string more)
    {
        string state;
        try
        {
            var (players, room) = await OnlineClient.AskAsync(this, server);
            state = $"{players} of {room} playing";
        }
        catch (OnlineException ex) { state = ex.Final ? "Another version" : "Offline"; }
        if (IsInstanceValid(says)) says.Text = $"{server.Account}   ·   {state}{more}";
    }

    /// <summary>The server that came with the game.</summary>
    private void Take(HandedServer server)
    {
        (_address.Text, _account.Text, _password.Text, _join.Text) = (server.Where, "", "", server.JoinPassword);
        AskJoinPassword(server.JoinPassword != "");
        Doubt(false);
        if (IsInsideTree()) _account.GrabFocus();
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        (_address.Text == "" ? _address : _account.Text == "" ? _account : _password).GrabFocus();
    }

    private void Fill(KnownServer server)
    {
        (_address.Text, _account.Text, _password.Text, _join.Text) = (server.Where, server.Account, "", "");
        AskJoinPassword(false);
        Doubt(false);
        if (IsInsideTree()) _password.GrabFocus();
    }

    internal void Use(string address, string account, string password, string joinPassword)
    {
        (_address.Text, _account.Text, _password.Text, _join.Text) = (address, account, password, joinPassword);
        Doubt(false);
    }

    internal bool AsksJoinPassword => _join.Visible;

    private void AskJoinPassword(bool ask) => _join.Visible = _joinName.Visible = ask;

    private void Doubt(bool another)
    {
        _another = another;
        (_login.Text, _create.Text) = another ? ("Log In Anyway", "Create Anyway") : ("Log In", "Create Account");
    }

    internal string Status => _status.Text;

    internal void Submit(bool create)
    {
        if (_login.Disabled) return;
        if (KnownServer.Split(_address.Text) is not { } where) { Report("Enter the server's address, such as 192.168.1.20."); return; }
        string account = _account.Text.Trim();
        if (create && ServerStore.WhyNotAccount(account, _password.Text) is { } problem) { Report(problem); return; }
        if (account == "" || _password.Text == "") { Report("Enter your account name and password."); return; }
        Busy(true);
        Report("Connecting…");
        Submitted?.Invoke(new LoginForm(where.Address, where.Port, account, _password.Text, _join.Text.Trim(), create, _another));
    }

    private void Busy(bool busy) => _login.Disabled = _create.Disabled = _back.Disabled = busy;

    /// <summary>Says what went wrong and lets the player try again.</summary>
    /// <param name="another">Another server than before answers at the address.</param>
    /// <param name="asksPassword">The host lets nobody make an account without the server's password.</param>
    internal void Fail(string why, bool another = false, bool asksPassword = false)
    {
        Busy(false);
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
