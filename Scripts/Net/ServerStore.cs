using CampCheck.Game.Content;
using System.Security.Cryptography;
using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Items;

namespace CampCheck.Net;

/// <summary>What the host may change by hand, in server.json. The server reads it when it starts.</summary>
internal sealed class ServerSettings
{
    public string Name { get; set; } = "EverQuest";
    /// <summary>What everybody reads who comes online, or empty.</summary>
    public string Greeting { get; set; } = "";
    /// <summary>Tells this world from all others. Its characters carry it and are worth nothing elsewhere.</summary>
    public string World { get; set; } = "";
    public int Port { get; set; } = Wire.DefaultPort;
    /// <summary>Whether the server asks the router to let players in from the internet. The host's command "internet on".</summary>
    public bool Internet { get; set; }
    /// <summary>The last expansion that is open: 0 classic, 1 Kunark, 2 Velious, 3 Luclin, 4 Planes of Power. The host changes it on the page.</summary>
    public int Expansions { get; set; }
    /// <summary>How fast players get health and mana back by themselves, in percent.</summary>
    public int HealthRecovery { get; set; } = 100;
    public int ManaRecovery { get; set; } = 100;
    public int HealthRecoveryInCombat { get; set; } = 100;
    public int ManaRecoveryInCombat { get; set; } = 100;
    /// <summary>How much experience everything gives, in percent of the usual.</summary>
    public int Experience { get; set; } = 100;
    /// <summary>How long ordinary and named creatures take to come back, in percent of the usual.</summary>
    public int Respawn { get; set; } = 100;
    public int RespawnNamed { get; set; } = 100;
    /// <summary>Whom players may attack without a duel: 0 nobody, 1 those who chose it, 2 everyone.</summary>
    public int PlayerKilling { get; set; } = 1;
    /// <summary>Teams for player killing: 0 none, 1 by race, 2 by deity.</summary>
    public int KillingTeams { get; set; }
    /// <summary>Whoever kills a player may take one item.</summary>
    public bool KillingItems { get; set; }
    /// <summary>What the server does about cheating: 0 nothing, 1 report it, 2 also refuse what is impossible.</summary>
    public int Cheating { get; set; } = 2;
    /// <summary>Accounts that hear of reports about cheating in the game and can decide about them.</summary>
    public List<string> Watchers { get; set; } = [];
    /// <summary>The public key of a common login, see <see cref="Ticket"/>. With it this server has no passwords of its own. The host's command "loginkey".</summary>
    public string LoginKey { get; set; } = "";
    /// <summary>Internet addresses that get no answer at all. The host's command "block".</summary>
    public List<string> Blocked { get; set; } = [];
    /// <summary>A name of duckdns.org that follows the address of this home, and the password for it.</summary>
    public string DuckName { get; set; } = "";
    public string DuckToken { get; set; } = "";
    /// <summary>Scrambles what the server remembers of the players' computers. With another key it would recognize nobody.</summary>
    public string TraceKey { get; set; } = "";
    /// <summary>What a new player has to know to make an account. Empty, as it is unless the host sets one: anybody can.</summary>
    public string JoinPassword { get; set; } = "";
    /// <summary>Hours until somebody who has beaten a raid boss may fight it in a private copy again.</summary>
    public int RaidWaitHours { get; set; } = Game.Content.RaidCopies.WaitHours;
    /// <summary>Hours for which whoever enters a private copy is locked to it.</summary>
    public int VisitHours { get; set; } = Game.Content.RaidCopies.VisitHours;
    /// <summary>How many private copies there may be at once, or 0 for as many as players open.</summary>
    public int MostCopies { get; set; }
}

/// <summary>Deaths and coin that wait for somebody to come back, by character.</summary>
internal sealed class Feuds
{
    /// <summary>The character who killed them, and that one's name.</summary>
    public sealed record End(string By, string Name);

    /// <summary>Killed after they had left. They die as soon as they are back.</summary>
    public Dictionary<string, End> Slain { get; set; } = new();
    /// <summary>Copper that a victim has given up while its winner was away.</summary>
    public Dictionary<string, int> Owed { get; set; } = new();
}

/// <summary>A private copy of a raid, and whose it is. docs/reference/raid-copies.md.</summary>
internal sealed class SavedCopy
{
    /// <summary>Its name, such as soldungb~nagafen~6b3337600007.</summary>
    public string Place { get; set; } = "";
    /// <summary>The guild that it belongs to. Empty for one of a raid, a group or a single player.</summary>
    public string Guild { get; set; } = "";
    /// <summary>The characters who have been let in and still belong to it.</summary>
    public HashSet<string> Members { get; set; } = [];
    /// <summary>Removed from its raid, group or guild. They stay outside, even if they are locked to it, until they belong to it again.</summary>
    public HashSet<string> Out { get; set; } = [];
    /// <summary>Until when each character may fight this raid nowhere else, in milliseconds since 1970.</summary>
    public Dictionary<string, long> Locked { get; set; } = [];
    public HashSet<int> Fallen { get; set; } = [];
}

internal sealed class Account
{
    public string Name { get; set; } = "";
    /// <summary>What the common login calls this account, which outlives a name. Empty for an account that belongs to this server alone.</summary>
    public string Central { get; set; } = "";
    public string Salt { get; set; } = "";
    public string Hash { get; set; } = "";
    public int Rounds { get; set; }
    /// <summary>The digest of the key that lets the game of the last login come back after a lost connection.</summary>
    public string Session { get; set; } = "";
    public bool Banned { get; set; }
    public string BanReason { get; set; } = "";
    /// <summary>Until when they may not talk, and until when they may not log in. In UTC, both by the staff.</summary>
    public DateTime MutedUntil { get; set; }
    public DateTime SuspendedUntil { get; set; }
    public string SuspendReason { get; set; } = "";
    /// <summary>What the staff wrote to them while they were away.</summary>
    public List<string> Notices { get; set; } = [];
    /// <summary>The host lets them use the debug tools, which give anything and open every zone.</summary>
    public bool Debug { get; set; }
    /// <summary>The host lets them change the world's settings from their game: expansions and recovery.</summary>
    public bool WorldSettings { get; set; }
    /// <summary>Ids of the characters who gave themselves abilities or skills with those tools. They keep them.</summary>
    public HashSet<string> Gifted { get; set; } = [];
    /// <summary>Where the last login came from. Whoever is banned makes no new account from there.</summary>
    public string Address { get; set; } = "";
    /// <summary>Ids of their characters.</summary>
    public List<string> Characters { get; set; } = [];
}

/// <summary>Everything the server keeps on its disk: settings, accounts and characters.</summary>
internal sealed partial class ServerStore
{
    private const int Rounds = 210_000;
    private const int CharactersEach = 12;
    /// <summary>Letters of a save. docs/reference/server-attacks.md says how long real ones are.</summary>
    internal const int MostCharacter = 1024 * 1024;
    /// <summary>The disk is nearly full.</summary>
    internal Func<bool>? LacksRoom;
    private static readonly JsonSerializerOptions Readable = new() { WriteIndented = true };
    private readonly Dictionary<string, Account> _accounts = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, CharacterSave> _characters = new();

    internal string Folder { get; }
    internal ServerSettings Settings { get; }
    internal IReadOnlyCollection<Account> Accounts => _accounts.Values;
    internal string CharacterFolder => Path.Combine(Folder, "characters");

    internal ServerStore(string folder)
    {
        Folder = folder;
        Directory.CreateDirectory(folder);
        Settings = Load<ServerSettings>("server") ?? new ServerSettings();
        if (Settings.World == "") Settings.World = Guid.NewGuid().ToString("N");
        if (Settings.TraceKey == "") Settings.TraceKey = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        Put("server", Settings);
        foreach (var account in Load<List<Account>>("accounts") ?? []) _accounts[account.Name] = account;
        _guilds = Load<List<Guild>>("guilds") ?? [];
        foreach (var guild in _guilds) guild.Complete();
        Feuds = Load<Feuds>("feuds") ?? new();
        RaidWaits = Load<Dictionary<string, Dictionary<int, long>>>("raidwaits") ?? [];
        RaidCopies = Load<List<SavedCopy>>("raidcopies") ?? [];
        _traces = Load<Dictionary<string, Trace>>("traces") ?? [];
        ForgetTraces();
        LoadStaff();
        foreach (var save in CharacterSave.Read(CharacterFolder).Where(s => s.World == Settings.World)) _characters[save.Id] = save;
    }

    internal void SaveSettings() => Put("server", Settings);
    internal Feuds Feuds { get; }
    internal void SaveFeuds() => Put("feuds", Feuds);
    /// <summary>By character and creature type: until when somebody waits before fighting a boss in a private copy again.</summary>
    internal Dictionary<string, Dictionary<int, long>> RaidWaits { get; }
    internal void SaveRaidWaits() => Put("raidwaits", RaidWaits);
    /// <summary>Private copies that somebody is locked to. They are kept while nobody is there, and when the server stops.</summary>
    internal List<SavedCopy> RaidCopies { get; }
    internal void SaveRaidCopies() => Put("raidcopies", RaidCopies);
    /// <summary>The id of a character, whether they are online or not.</summary>
    internal string? CharacterNamed(string name) => _characters.Values.FirstOrDefault(c => c.Draft.Name.Equals(name, StringComparison.OrdinalIgnoreCase))?.Id;

    // ------------------------------------------------------------------------------------------------ whom a computer reminds of

    /// <summary>The page at the login promises this ("about", because old ones go with the daily backup). Of a banned account everything stays as long as the ban does.</summary>
    internal const int TraceDays = 90;
    private readonly Dictionary<string, Trace> _traces;

    internal string Scramble(string value) => Traits.Scramble(Settings.TraceKey, value);
    internal Trace? FindTrace(Account account) => _traces.GetValueOrDefault(account.Name);
    internal Trace TraceOf(Account account) => _traces.TryGetValue(account.Name, out var trace) ? trace : _traces[account.Name] = new() { Seen = DateTime.UtcNow };
    internal void SaveTraces() => Put("traces", _traces);

    internal void ForgetTraces()
    {
        var old = _traces.Where(t => DateTime.UtcNow - t.Value.Seen > TimeSpan.FromDays(TraceDays) && Find(t.Key) is not { Banned: true }).Select(t => t.Key).ToList();
        foreach (string name in old) _traces.Remove(name);
        if (old.Count > 0) SaveTraces();
    }

    internal static string? WhyNotJoinPassword(string password) => password.Length is > 0 and < 4 or > 40 ? "A server password has 4 to 40 characters." : null;

    /// <summary>Whether somebody with this server password may make an account.</summary>
    internal bool Admits(string password)
        => Settings.JoinPassword == "" || CryptographicOperations.FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(password.Trim()), System.Text.Encoding.UTF8.GetBytes(Settings.JoinPassword));

    // A damaged accounts file must stop the server. Starting without it would write an empty one over it.
    private T? Load<T>(string name) where T : class => LoadFrom<T>(Folder, name);

    internal static T? LoadFrom<T>(string folder, string name) where T : class
    {
        string path = Path.Combine(folder, name + ".json");
        // The computer went off between two steps of replacing the file.
        if (!File.Exists(path) && File.Exists(path + ".bak"))
        {
            Godot.GD.PushWarning($"{path} is missing, so the copy before it is used. The very last change to it may be lost.");
            path += ".bak";
        }
        if (!File.Exists(path)) return null;
        try { return JsonSerializer.Deserialize<T>(File.ReadAllText(path)); }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"{path} is damaged ({ex.Message}). The copy before it is {name}.json.bak.");
        }
    }

    private void Put<T>(string name, T value) => WorldSave.Store(Folder, name, JsonSerializer.Serialize(value, Readable), flush: true);

    // ------------------------------------------------------------------------------------------------ accounts

    private static byte[] HashOf(string password, byte[] salt, int rounds) => Rfc2898DeriveBytes.Pbkdf2(password, salt, rounds, HashAlgorithmName.SHA256, 32);

    /// <summary>Takes a moment on purpose. Any thread may do this.</summary>
    internal static bool Matches(Account? account, string password)
    {
        // An unknown name takes as long as a wrong password, so the time does not tell them apart.
        byte[] salt = account != null ? Convert.FromBase64String(account.Salt) : new byte[16];
        byte[] hash = HashOf(password, salt, account?.Rounds ?? Rounds);
        return account != null && CryptographicOperations.FixedTimeEquals(hash, Convert.FromBase64String(account.Hash));
    }

    internal static Account Make(string name, string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        return new Account { Name = name, Salt = Convert.ToBase64String(salt), Hash = Convert.ToBase64String(HashOf(password, salt, Rounds)), Rounds = Rounds };
    }

    internal Account? Find(string name) => _accounts.GetValueOrDefault(name);

    internal static string? WhyNotAccount(string name, string password)
    {
        if (name.Length is < 3 or > 20 || !name.All(char.IsAsciiLetterOrDigit)) return "An account name has 3 to 20 letters and digits.";
        return WhyNotPassword(password, name);
    }

    /// <summary>The first that anybody tries.</summary>
    private static readonly string[] Worst = ["password", "passwort", "12345678", "87654321", "qwertyui", "qwertzui", "asdfghjk", "iloveyou", "sunshine", "princess", "football", "baseball", "superman", "trustno1", "letmein", "abc12345", "abcd1234", "1q2w3e4r", "1qaz2wsx", "everquest", "norrath", "welcome"];

    internal static string? WhyNotPassword(string password, string name = "")
    {
        if (password.Length is < 8 or > 100) return "A password has at least 8 characters.";
        string plain = password.ToLowerInvariant();
        if (plain.Distinct().Count() < 4 || name.Length > 0 && plain.Trim('0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '!', '.', ' ') == name.ToLowerInvariant()
            || Worst.Any(w => plain.StartsWith(w) && plain.Length - w.Length < 5)) return "That password is too easy to guess.";
        return null;
    }

    /// <summary>An account from before the server believed a common login. The first of that name there takes it on.</summary>
    internal void Tie(Account account, string central)
    {
        account.Central = central;
        PutAccounts();
    }

    internal bool Add(Account account)
    {
        if (!_accounts.TryAdd(account.Name, account)) return false;
        PutAccounts();
        return true;
    }

    internal void ChangePassword(Account account, string password) => ChangePassword(account, Make(account.Name, password));

    internal void ChangePassword(Account account, Account fresh)
    {
        (account.Salt, account.Hash, account.Rounds, account.Session) = (fresh.Salt, fresh.Hash, fresh.Rounds, "");
        PutAccounts();
    }

    private static string DigestOf(string key) => Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(key)));

    /// <summary>A login. Returns the key with which the same game may come back without the password, until somebody logs in again.</summary>
    internal string Begin(Account account, string address)
    {
        string key = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        (account.Session, account.Address) = (DigestOf(key), address);
        PutAccounts();
        return key;
    }

    internal Account? ByKey(string key)
    {
        string digest = DigestOf(key);
        return _accounts.Values.FirstOrDefault(a => a.Session.Length > 0 && CryptographicOperations.FixedTimeEquals(System.Text.Encoding.ASCII.GetBytes(a.Session), System.Text.Encoding.ASCII.GetBytes(digest)));
    }

    internal void Ban(Account account, bool banned, string reason = "")
    {
        (account.Banned, account.BanReason, account.Session) = (banned, reason, "");
        PutAccounts();
    }

    internal void LetSettings(Account account, bool may)
    {
        account.WorldSettings = may;
        PutAccounts();
    }

    internal void LetDebug(Account account, bool may)
    {
        account.Debug = may;
        PutAccounts();
    }

    internal void MarkGifted(Account account, string character, bool gifted)
    {
        if (gifted ? account.Gifted.Add(character) : account.Gifted.Remove(character)) PutAccounts();
    }

    /// <summary>A home network looks like one address, and so does everybody behind a provider that shares them.</summary>
    internal bool IsBanned(string address) => !FrontDoor.IsShared(address) && _accounts.Values.Any(a => a.Banned && Gate.NetworkOf(a.Address) == Gate.NetworkOf(address));

    /// <summary>The account of that name, or of the character of that name.</summary>
    internal Account? Owner(string name) => Find(name) ?? _accounts.Values.FirstOrDefault(a => Of(a).Any(c => c.Draft.Name.Equals(name, StringComparison.OrdinalIgnoreCase)));

    private void PutAccounts() => Put("accounts", _accounts.Values.ToList());

    // ------------------------------------------------------------------------------------------------ characters

    internal IEnumerable<CharacterSave> Of(Account account) => account.Characters.Select(id => _characters.GetValueOrDefault(id)).OfType<CharacterSave>();
    internal IEnumerable<string> Names => _characters.Values.Select(c => c.Draft.Name);

    /// <summary>Why this account may not play or keep a character of that id and name, or null.</summary>
    internal string? WhyNotCharacter(Account account, string id, string name)
    {
        if (account.Characters.Contains(id))
            return _characters.TryGetValue(id, out var own) && !own.Draft.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && NameTaken(name, id)
                ? "That name is already in use on this server." : null;
        if (!Guid.TryParseExact(id, "N", out _) || _characters.ContainsKey(id)) return "That character belongs to somebody else.";
        if (account.Characters.Count >= CharactersEach) return $"An account has room for {CharactersEach} characters.";
        return NameTaken(name, id) ? "That name is already in use on this server." : null;
    }

    private bool NameTaken(string name, string id) => _characters.Values.Any(c => c.Id != id && c.Draft.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    /// <summary>Deletes a character for good and frees its name. Returns why not, or null.</summary>
    internal string? Delete(Account account, string id)
    {
        if (!account.Characters.Contains(id)) return "That character is not yours.";
        try
        {
            if (_characters.TryGetValue(id, out var gone) && Vault.HandOver(gone, Of(account)) is { } heir) heir.Write(CharacterFolder);
            CharacterSave.Delete(CharacterFolder, id);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return "The server could not delete the character: " + ex.Message; }
        account.Characters.Remove(id);
        _characters.Remove(id);
        DropLedger(id);
        LeaveGuild(id);
        Appoint(id, StaffRank.None);
        PutAccounts();
        return null;
    }

    /// <summary>Reads the lists of items and classes that the first save of a player needs. Later the whole server would wait for that.</summary>
    internal static void Warm()
    {
        var draft = GameplaySession.Sketch("Nobody", RaceId.Human, ClassId.Warrior, GenderId.Male);
        string id = Guid.NewGuid().ToString("N");
        CharacterCreationRules.WhyClosed(draft.Race, draft.Class);
        string text = JsonSerializer.Serialize(new CharacterSave { Id = id, Draft = draft, Level = 1 });
        IsNew(CharacterSave.Parse(text, id), text);
    }

    /// <summary>Everyone begins at level 1 with nothing earned and only the starting gear, on them and in their bags.</summary>
    private static bool IsNew(CharacterSave save, string text)
    {
        if (save.Level != 1 || save.Xp != 0 || save.Copper != 0 || save.Completed.Length > 0 || save.ClassLoadouts is not { Count: 0 } || save.Bank is { IsEmpty: false }) return false;
        var fresh = new CharacterState(save.Draft);
        StartingGear.Dress(fresh);
        return save.Gear.All(g => fresh.EquippedItemIds.GetValueOrDefault(g.Key) == g.Value) && StartingGear.IsAll(SaveAudit.Read(text, save.Id));
    }

    /// <summary>Puts an older state of a character in the place of the present one. Returns why not, or null.</summary>
    internal string? Restore(Account account, string id, string text)
    {
        if (!account.Characters.Contains(id)) return "That character is gone.";
        try
        {
            var save = CharacterSave.Parse(text, id);
            WorldSave.Store(CharacterFolder, id, text);
            _characters[id] = save;
            return null;
        }
        catch (Exception ex) when (ex is JsonException or InvalidDataException or IOException or UnauthorizedAccessException) { return "The character could not be put back: " + ex.Message; }
    }

    /// <summary>Keeps a character as their game sent it. Returns what is wrong with it, or null.</summary>
    /// <param name="whyNotThere">Why they cannot be in the zone that it says, or null.</param>
    /// <param name="whyOther">Why it cannot be the same character as before, or null.</param>
    internal string? Keep(Account account, string id, string text, Func<string, string?> whyNotThere, Func<CharacterDraft, string?>? whyOther = null)
    {
        CharacterSave save;
        try
        {
            save = CharacterSave.Parse(text, id);
            if (WhyNotCharacter(account, id, save.Draft.Name) is { } problem) return problem;
            if (whyNotThere(save.Zone) is { } closedZone) return closedZone;
            if (save.World != Settings.World) return "It was made on another server.";
            // Another race or class would be another character. The rest is only reported.
            if (whyOther?.Invoke(save.Draft) != null && Settings.Cheating == 2 && _characters.TryGetValue(id, out var was) && (was.Draft.Race != save.Draft.Race || was.Draft.Class != save.Draft.Class)) return "It is another character than before.";
            if (!account.Characters.Contains(id))
            {
                if (LacksRoom?.Invoke() == true) return "This server has no room for new characters right now. Tell the host.";
                CharacterCreationRules.ValidateOrThrow(save.Draft);
                if (CharacterCreationRules.WhyClosed(save.Draft.Race, save.Draft.Class) is { } closed) return closed;
                if (!IsNew(save, text)) return "A character has to begin on this server.";
            }
        }
        catch (Exception ex) when (ex is JsonException or InvalidDataException or ArgumentException or InvalidOperationException)
        {
            return "The server cannot read this character: " + ex.Message;
        }
        try { WorldSave.Store(CharacterFolder, id, text); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return "The server could not write your character to its disk: " + ex.Message; }
        _characters[id] = save;
        Settle(id, save.Settled);
        if (account.Characters.Contains(id)) return null;
        account.Characters.Add(id);
        PutAccounts();
        return null;
    }
}
