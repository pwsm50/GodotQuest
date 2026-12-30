using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Shared;
using Godot;

namespace CampCheck.Net;

/// <summary>
/// Where the common login is, from login.json beside an installed game or in eq-files of the project. Without that file servers have accounts of
/// their own. The certificate comes with it, so nobody else can pose as the login, not even at the first visit.
/// </summary>
internal sealed class LoginPlace
{
    public string Address { get; set; } = "";
    public string Certificate { get; set; } = "";

    private const string MovedFile = "login-moved.json";

    internal static LoginPlace? Read()
    {
        string path = System.Environment.GetEnvironmentVariable("CAMP_CHECK_LOGIN_FILE")
            ?? (EqTools.Packaged ? Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath())!, "login.json")
            // A check must not greet the real one.
            : UserFolder.Test == null && EqPlace.Project is { } project ? Path.Combine(project, EqPlace.FolderName, "login.json") : "");
        if (From(path) is not { } place || !ServerList.Fits(place.Address) || place.Certificate == "") return null;
        // Kept with the address that sent the game there, so that a newer game's own file counts again.
        if (From(Path.Combine(KnownServer.Folder, MovedFile)) is { } moved && moved.Certificate == place.Address && ServerList.Fits(moved.Address)) place.Address = moved.Address;
        return place;
    }

    private static LoginPlace? From(string path)
    {
        try { return File.Exists(path) ? JsonSerializer.Deserialize<LoginPlace>(File.ReadAllText(path)) : null; }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { GD.PushWarning($"{path} could not be read: {ex.Message}"); return null; }
    }

    /// <summary>The login server itself, which has proved who it is, says that it is somewhere else now.</summary>
    internal void MoveTo(string address)
    {
        string first = From(Path.Combine(KnownServer.Folder, MovedFile)) is { } before && before.Address == Address ? before.Certificate : Address;
        Address = address;
        try { WorldSave.Store(KnownServer.Folder, Path.GetFileNameWithoutExtension(MovedFile), JsonSerializer.Serialize(new LoginPlace { Address = address, Certificate = first })); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { GD.PushWarning("The login's new address could not be kept: " + ex.Message); }
    }
}

/// <summary>A server that the login offers to this player.</summary>
internal sealed record ListedServer(string Name, string Where, string Fingerprint);

/// <summary>Somebody who is logged in. It lives in memory only, so the next start asks for the password again.</summary>
/// <param name="Mark">See <see cref="Ticket.MarkOf"/>.</param>
internal sealed record LoginSession(string Account, string Key, string Mark, IReadOnlyList<ListedServer> Servers)
{
    internal static LoginSession? Current { get; set; }
}

/// <summary>One question to the login server: connects, asks, and hangs up. Failure is an exception whose message is for the player. Main thread only.</summary>
internal sealed partial class LoginClient : Node
{
    private const double AnswerSeconds = 12;
    private const string Silent = "The login server does not answer. Try again in a few minutes.";
    private readonly ENetConnection _host = new();
    private ENetPacketPeer? _peer;
    private TaskCompletionSource<byte[]>? _waiting;
    private LoginMsg _wanted;
    private bool _closed;

    internal static Task SignInAsync(Node parent, string account, string password, bool create, bool keep = false) => AskAsync(parent, async login =>
    {
        login.TakeSession(await login.Ask(LoginMsg.SignedIn, LoginMsg.SignIn, w => { w.Write(account); w.Write(password); w.Write(create); w.Write(keep); }));
        if (keep) KeptLogin.Write(LoginSession.Current!.Account, LoginSession.Current.Key);
        else KeptLogin.Forget();
        return true;
    });

    /// <summary>As whoever this computer remembers.</summary>
    internal static Task ReturnAsync(Node parent, KeptLogin kept) => AskAsync(parent, async login =>
    {
        try { login.TakeSession(await login.Ask(LoginMsg.SignedIn, LoginMsg.Return, w => w.Write(kept.Key))); }
        catch (OnlineException ex) when (ex.LogInAgain)
        {
            KeptLogin.Forget();
            throw new OnlineException("Enter your password again.", final: true) { LogInAgain = true };
        }
        return true;
    });

    /// <summary>For the host: whether the login of login.json can be reached from here. Leaves nothing behind but one wrong try.</summary>
    internal static async Task<string> ProbeAsync(Node parent)
    {
        try { await SignInAsync(parent, "NobodyAtAll", Guid.NewGuid().ToString("N"), false); }
        catch (OnlineException ex) { return ex.Message.Contains("not right") ? "The login answers, and knows its business." : ex.Message; }
        return "That name should not exist.";
    }

    /// <summary>Asks for the list of servers again.</summary>
    internal static Task RefreshAsync(Node parent) => AskAsync(parent, async login => { await login.Return(); return true; });

    /// <summary>A ticket for the server with this certificate and no other.</summary>
    internal static Task<string> TicketAsync(Node parent, string certificate) => AskAsync(parent, async login =>
    {
        await login.Return();
        using var r = Wire.Open(await login.Ask(LoginMsg.TicketGiven, LoginMsg.Ticket, w => w.Write(Ticket.Fingerprint(certificate))));
        r.ReadByte();
        return r.ReadShort(Ticket.MostLetters);
    });

    /// <summary>For all servers. Returns why not, or null.</summary>
    internal static async Task<string?> ChangePasswordAsync(Node parent, string old, string wanted)
    {
        try
        {
            return await AskAsync(parent, async login =>
            {
                await login.Return();
                using var r = Wire.Open(await login.Ask(LoginMsg.PasswordSet, LoginMsg.Password, w => { w.Write(old); w.Write(wanted); }));
                r.ReadByte();
                string problem = r.ReadShort(300), key = r.ReadShort(100);
                if (problem != "") return problem;
                LoginSession.Current = LoginSession.Current! with { Key = key };
                if (KeptLogin.Read()?.Account == LoginSession.Current.Account) KeptLogin.Write(LoginSession.Current.Account, key);
                return null;
            });
        }
        catch (OnlineException ex) { return ex.Message; }
    }

    private static async Task<T> AskAsync<T>(Node parent, Func<LoginClient, Task<T>> ask)
    {
        var place = LoginPlace.Read() ?? throw new OnlineException("This game does not know a login server.", final: true);
        for (int moves = 0; ; moves++)
        {
            var login = new LoginClient { Name = "LoginClient" };
            parent.AddChild(login);
            try
            {
                if (await login.GreetAsync(place) is not { Length: > 0 } elsewhere) return await ask(login);
                if (moves == 2 || !ServerList.Fits(elsewhere)) throw new OnlineException(Silent);
                place.MoveTo(elsewhere);
            }
            catch (Exception ex) when (ex is EndOfStreamException or InvalidDataException or FormatException) { throw new OnlineException("The login server's answer made no sense. This game may be too old."); }
            finally { login.Close(); }
        }
    }

    /// <summary>Where the login server has moved to, or nothing.</summary>
    private async Task<string> GreetAsync(LoginPlace place)
    {
        var (name, port) = KnownServer.Split(place.Address)!.Value;
        if (!place.Address.Contains(':')) port = LoginServer.DefaultPort;
        string address = await Task.Run(() => OnlineClient.Resolve(name, ask: true)) ?? throw new OnlineException(Silent);
        if (!IsInsideTree()) throw new OnlineException(Silent);
        var certificate = new X509Certificate();
        if (certificate.LoadFromString(place.Certificate) != Error.Ok) throw new OnlineException("The game's login.json is damaged.", final: true);
        if (_host.CreateHost(1, Wire.Channels) != Error.Ok || _host.DtlsClientSetup(Wire.CertificateName, TlsOptions.Client(certificate, Wire.CertificateName)) != Error.Ok) throw new OnlineException("No connection could be opened.");
        _peer = _host.ConnectToHost(address, port, Wire.Channels);
        if (_peer == null) throw new OnlineException(Silent);
        using var r = Wire.Open(await Wait(LoginMsg.Welcome));
        r.ReadByte();
        r.ReadInt32();
        return r.ReadShort(ServerList.LongestAddress);
    }

    private async Task Return()
    {
        if (LoginSession.Current is not { } session) throw new OnlineException("Log in first.", final: true) { LogInAgain = true };
        TakeSession(await Ask(LoginMsg.SignedIn, LoginMsg.Return, w => w.Write(session.Key)));
    }

    private void TakeSession(byte[] data)
    {
        using var r = Wire.Open(data);
        r.ReadByte();
        string account = r.ReadShort(), key = r.ReadShort(100), mark = r.ReadShort();
        var servers = Enumerable.Range(0, r.ReadByte()).Select(_ => new ListedServer(r.ReadShort(), r.ReadShort(ServerList.LongestAddress), r.ReadShort())).Where(o => ServerList.Fits(o.Where)).ToList();
        LoginSession.Current = new(account, key, mark, servers);
    }

    private Task<byte[]> Ask(LoginMsg answer, LoginMsg kind, Action<BinaryWriter> body)
    {
        var waiting = Wait(answer);
        Send(kind, body);
        return waiting;
    }

    private Task<byte[]> Wait(LoginMsg kind)
    {
        var answer = _waiting = new();
        _wanted = kind;
        if (_closed) answer.TrySetException(new OnlineException(Silent));
        else GetTree().CreateTimer(AnswerSeconds).Timeout += () => answer.TrySetException(new OnlineException(Silent));
        return answer.Task;
    }

    private void Send(LoginMsg kind, Action<BinaryWriter> body)
    {
        if (!_closed && _peer?.GetState() == ENetPacketPeer.PeerState.Connected) _peer.Send(Wire.Steady, Wire.Pack((Msg)(byte)kind, body), (int)ENetPacketPeer.FlagReliable);
    }

    public override void _Process(double delta)
    {
        for (int i = 0; i < 100 && !_closed && _peer != null; i++)
        {
            var got = _host.Service();
            switch ((ENetConnection.EventType)(int)got[0])
            {
                case ENetConnection.EventType.None: return;
                case ENetConnection.EventType.Connect: Send(LoginMsg.Hello, w => { w.Write(Wire.Magic); w.Write(LoginServer.Version); }); break;
                case ENetConnection.EventType.Receive:
                    byte[] data = _peer.GetPacket();
                    if (data.Length == 0) break;
                    if ((LoginMsg)data[0] == _wanted) { _waiting?.TrySetResult(data); break; }
                    if ((LoginMsg)data[0] != LoginMsg.Refused) break;
                    using (var r = Wire.Open(data))
                    {
                        r.ReadByte();
                        string why = r.ReadString();
                        bool again = r.ReadBoolean();
                        if (again) LoginSession.Current = null;
                        _waiting?.TrySetException(new OnlineException(why, final: true) { LogInAgain = again });
                    }
                    break;
                default: End(); return;
            }
        }
    }

    // The page behind it was closed, or the game ends.
    public override void _ExitTree() => End();

    private void End()
    {
        if (_closed) return;
        _closed = true;
        _waiting?.TrySetException(new OnlineException(Silent));
        if (_peer != null) _host.Destroy();
    }

    private void Close()
    {
        if (!_closed && _peer?.GetState() == ENetPacketPeer.PeerState.Connected)
        {
            _peer.PeerDisconnectNow(Wire.Goodbye);
            _host.Flush();
        }
        End();
        if (IsInstanceValid(this)) QueueFree();
    }
}
