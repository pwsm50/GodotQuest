using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CampCheck.Game;

namespace CampCheck.Net;

/// <summary>What games and the login server say to each other. Older games go on using it, so nothing here changes its meaning: new things get a new number or come last.</summary>
internal enum LoginMsg : byte { Hello = 1, Welcome, SignIn, Return, SignedIn, Refused, Ticket, TicketGiven, Password, PasswordSet }

/// <summary>A game server that the login server offers.</summary>
internal sealed class OfferedServer
{
    /// <summary>What the host's tools call it, such as main or beta. Players never see it.</summary>
    public string Id { get; set; } = "";
    /// <summary>Shown until the server itself has said what it is called.</summary>
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    /// <summary>See <see cref="Ticket.Fingerprint"/>.</summary>
    public string Fingerprint { get; set; } = "";
    /// <summary>Only the accounts in <see cref="SeenBy"/> see it and get in.</summary>
    public bool Hidden { get; set; }
    public List<string> SeenBy { get; set; } = [];

    internal bool IsFor(string account) => !Hidden || SeenBy.Contains(account, StringComparer.OrdinalIgnoreCase);
}

internal sealed class LoginSettings
{
    public int Port { get; set; } = LoginServer.DefaultPort;
    public List<OfferedServer> Servers { get; set; } = [];
    public List<string> Blocked { get; set; } = [];
    /// <summary>Where the login server is now. While this is set, it only sends games there.</summary>
    public string MovedTo { get; set; } = "";
}

/// <summary>What the login server keeps on its disk: accounts, who is logged in, and the list of servers.</summary>
internal sealed class LoginStore
{
    internal sealed class Session
    {
        public string Digest { get; set; } = "";
        public string Account { get; set; } = "";
        public DateTime Until { get; set; }
        /// <summary>The player wants this computer to remember them. It starts anew with every use.</summary>
        public bool Kept { get; set; }
    }

    private const int SessionsEach = 5, SessionDays = 2, KeptDays = 90, BackupsKept = 72;
    private const string ImportFile = "import.json", BackupFolder = "backups";
    private static readonly JsonSerializerOptions Readable = new() { WriteIndented = true };
    private readonly Dictionary<string, Account> _accounts = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<Session> _sessions;

    internal string Folder { get; }
    internal LoginSettings Settings { get; }
    internal IReadOnlyCollection<Account> Accounts => _accounts.Values;

    internal LoginStore(string folder)
    {
        Folder = folder;
        Directory.CreateDirectory(folder);
        Settings = Load<LoginSettings>("login") ?? new();
        SaveSettings();
        foreach (var account in Load<List<Account>>("accounts") ?? []) _accounts[account.Name] = account;
        _sessions = Load<List<Session>>("sessions") ?? [];
    }

    /// <summary>Takes over the accounts of a game server from before there was a common login, with their passwords. Returns how many.</summary>
    internal int Import()
    {
        string path = Path.Combine(Folder, ImportFile);
        if (!File.Exists(path)) return 0;
        int count = 0;
        foreach (var old in JsonSerializer.Deserialize<List<Account>>(File.ReadAllText(path)) ?? [])
            if (old.Hash != "" && _accounts.TryAdd(old.Name, new Account { Name = old.Name, Central = NewId(), Salt = old.Salt, Hash = old.Hash, Rounds = old.Rounds, Address = old.Address })) count++;
        SaveAccounts();
        File.Delete(path);
        return count;
    }

    private static string NewId() => Guid.NewGuid().ToString("N");
    internal Account? Find(string name) => _accounts.GetValueOrDefault(name);
    internal void SaveSettings() => Put("login", Settings);
    private void SaveAccounts() => Put("accounts", _accounts.Values.ToList());

    internal bool Add(Account account)
    {
        account.Central = NewId();
        if (!_accounts.TryAdd(account.Name, account)) return false;
        SaveAccounts();
        return true;
    }

    internal void ChangePassword(Account account, Account fresh)
    {
        (account.Salt, account.Hash, account.Rounds) = (fresh.Salt, fresh.Hash, fresh.Rounds);
        EndSessions(account);
        SaveAccounts();
    }

    internal void Ban(Account account, bool banned, string reason = "")
    {
        (account.Banned, account.BanReason) = (banned, reason);
        EndSessions(account);
        SaveAccounts();
    }

    internal bool IsBanned(string address) => !FrontDoor.IsShared(address) && _accounts.Values.Any(a => a.Banned && Gate.NetworkOf(a.Address) == Gate.NetworkOf(address));

    // ------------------------------------------------------------------------------------------------ who is logged in

    private static string DigestOf(string key) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));

    /// <summary>The key with which a game asks for tickets. It only lives in the memory of that game, unless the player wants to be remembered. Somebody may be logged in on a few computers.</summary>
    internal string Begin(Account account, string address, bool kept = false)
    {
        string key = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        account.Address = address;
        SaveAccounts();
        _sessions.RemoveAll(s => s.Until < DateTime.UtcNow);
        var own = _sessions.Where(s => s.Account.Equals(account.Name, StringComparison.OrdinalIgnoreCase)).OrderBy(s => s.Until).ToList();
        foreach (var old in own.SkipLast(SessionsEach - 1)) _sessions.Remove(old);
        _sessions.Add(new() { Digest = DigestOf(key), Account = account.Name, Until = DateTime.UtcNow.AddDays(kept ? KeptDays : SessionDays), Kept = kept });
        Put("sessions", _sessions);
        return key;
    }

    /// <summary>The keys are 256 random bits, and only their digests are compared, so the time it takes tells nothing.</summary>
    internal Account? ByKey(string key)
    {
        string digest = DigestOf(key);
        return _sessions.Find(s => s.Digest == digest && s.Until > DateTime.UtcNow) is { } session && Find(session.Account) is { Banned: false } account ? account : null;
    }

    internal bool IsKept(string key)
    {
        string digest = DigestOf(key);
        if (_sessions.Find(s => s.Digest == digest) is not { Kept: true } session) return false;
        if (session.Until < DateTime.UtcNow.AddDays(KeptDays - 1)) { session.Until = DateTime.UtcNow.AddDays(KeptDays); Put("sessions", _sessions); }
        return true;
    }

    private void EndSessions(Account account)
    {
        if (_sessions.RemoveAll(s => s.Account.Equals(account.Name, StringComparison.OrdinalIgnoreCase)) > 0) Put("sessions", _sessions);
    }

    // ------------------------------------------------------------------------------------------------ files

    /// <summary>The key that signs tickets. Whoever has it can pass for anybody, so it never leaves this folder and its backups.</summary>
    internal ECDsa SigningKey()
    {
        string path = Path.Combine(Folder, "ticket.key");
        var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        if (File.Exists(path)) { key.ImportFromPem(File.ReadAllText(path)); return key; }
        File.WriteAllText(path, key.ExportPkcs8PrivateKeyPem());
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        return key;
    }

    /// <summary>All of it is small, so it is read at once and never half changed.</summary>
    internal string Backup()
    {
        string into = Path.Combine(Folder, BackupFolder), file = Path.Combine(into, $"login-{DateTime.UtcNow:yyyy-MM-dd-HHmmss}.zip"), draft = file + ".tmp";
        Directory.CreateDirectory(into);
        using (var zip = ZipFile.Open(draft, ZipArchiveMode.Create))
            foreach (string path in Directory.GetFiles(Folder).Where(f => Path.GetExtension(f) is ".json" or ".key" or ".crt")) zip.CreateEntryFromFile(path, Path.GetFileName(path));
        File.Move(draft, file, true);
        foreach (string old in Directory.GetFiles(into, "login-*.zip").Order().SkipLast(BackupsKept)) File.Delete(old);
        return file;
    }

    private T? Load<T>(string name) where T : class => ServerStore.LoadFrom<T>(Folder, name);
    private void Put<T>(string name, T value) => WorldSave.Store(Folder, name, JsonSerializer.Serialize(value, Readable), flush: true);
}
