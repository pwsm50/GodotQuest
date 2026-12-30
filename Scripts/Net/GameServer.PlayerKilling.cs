using Godot;

namespace CampCheck.Net;

/// <summary>Whom players may attack without a duel. The host decides.</summary>
internal enum PlayerKilling : byte { Off, Choice, Everyone }

// Player killing: the server says who may attack whom, checks every blow, and hands over the coin of whoever falls.
// The rules and their sources: docs/reference/player-killing.md.
internal sealed partial class GameServer
{
    /// <summary>Where everybody can be attacked, beginners cannot.</summary>
    private const int LeastRivalLevel = 6;
    private const float BlowMeters = 120f;
    /// <summary>A poison may do the rest long after the last blow.</summary>
    private const double BlameSeconds = 180;
    internal static readonly string[] KillingWords = ["off", "choice", "everyone"];
    internal static readonly string[] KillingNames = ["Nobody can be attacked", "Only those who chose it", "Everyone from level 6"];
    private static readonly string[] KillingAbout =
    [
        "Players fight each other in duels only. There are no guild wars either.",
        "Whoever gives the Tome of Order and Discord to a Priest of Discord can attack, and be attacked by, others who did the same. Nothing changes for anybody else.",
        "Every player can attack others who are up to four levels above or below. Beginners are safe until level 6.",
    ];

    internal static readonly string[] TeamWords = ["off", "race", "deity"];
    private static readonly string[] TeamNames = ["No teams", "Teams by race", "Teams by deity"];
    private static readonly string[] TeamAbout =
    [
        "Everybody for themselves, up to four levels apart.",
        "Humans, Barbarians and Erudites; Dwarves, Halflings and Gnomes; elves, Half Elves and Vah Shir; Dark Elves, Trolls, Ogres and Iksar. Only members of different teams can attack each other, up to eight levels apart.",
        "Good, neutral and evil deities. Only members of different teams can attack each other, whatever their levels.",
    ];
    private static readonly string[] ItemNames = ["Coin only", "Coin and one item"];
    private static readonly string[] ItemAbout =
    [
        "Whoever kills a player takes the coin they carry.",
        "The killer also chooses one item. Never bags and what is in them, No Drop items, or what the victim held in the hands, bow and ammunition.",
    ];

    private readonly Dictionary<(ushort By, ushort On), double> _struck = new();
    /// <summary>Who may still take an item from which corpse.</summary>
    private readonly Dictionary<(ushort Killer, string Corpse), (string Victim, double Until, double Asked)> _spoils = new();

    private TeamRule Teams => (TeamRule)Math.Clamp(_store.Settings.KillingTeams, 0, 2);

    private PlayerKilling Killing => (PlayerKilling)Math.Clamp(_store.Settings.PlayerKilling, 0, 2);

    /// <summary>Only the breastplate of the Sleeper makes anybody prismatic, and there is one on a server.</summary>
    private static bool MayShine(PlayerLook look) => look.Prismatic && Game.Items.RaidGear.IsRelicWorn(new Player.WornGear(look.Gear, 0).At(Game.Items.EquipSlot.Chest));

    private bool IsRed(Guest guest) => IsRed(guest.Discord, guest.Look?.Level ?? 0);
    private bool IsRed(bool chosen, int level) => Killing switch { PlayerKilling.Everyone => level >= LeastRivalLevel, PlayerKilling.Choice => chosen, _ => false };

    /// <summary>Whether the two may attack each other here and now.</summary>
    private bool AreRivals(Guest a, Guest b)
        => a != b && a.Zone == b.Zone && a.Look is { Trades: false } one && b.Look is { Trades: false } other
            && (AtWar(a, b) || one.Red && other.Red && Math.Abs(one.Level - other.Level) <= PlayerTeams.Reach(Teams) && (Teams == TeamRule.None || PlayerTeams.AreApart(Teams, one, other)))
            && !(DuelOf(a.Id) is { } duel && duel.Other(a.Id) == b.Id)
            && !(_people.TryGetValue(a.Id, out var me) && _people.TryGetValue(b.Id, out var them) && With(me).Contains(them));

    private void HandleKilling(Guest guest, Msg kind, BinaryReader r)
    {
        if (guest.Look == null) return;
        switch (kind)
        {
            case Msg.RivalState:
                guest.Condition = r.ReadBytes(200_000);
                foreach (ushort id in guest.Rivals) if (GuestOf(id) is { } watching) SendCondition(watching, guest);
                break;
            case Msg.RivalBlow:
                ushort to = r.ReadUInt16();
                byte[] blow = r.ReadBytes(200_000);
                // One that comes after somebody has joined the group or left the zone is late, not wrong.
                if (GuestOf(to) is not { Move.Health: > 0 } struck || !AreRivals(guest, struck) || Apart(guest, struck) > BlowMeters) break;
                _struck[(guest.Id, to)] = Now + BlameSeconds;
                _fought[guest.Id] = _fought[to] = Now;
                if (struck.Body != null) { StrikeBody(struck, guest, blow); break; }
                Send(struck, Msg.RivalBlow, w => { w.Write(guest.Id); w.Write(blow); });
                break;
            case Msg.RivalFall:
                ushort by = r.ReadUInt16();
                int copper = r.ReadInt32();
                if (copper < 0) throw new InvalidDataException("Nobody has less than nothing.");
                string corpse = r.ReadShort();
                var goods = Enumerable.Range(0, r.ReadByte()).Select(_ => (Id: r.ReadShort(200), Count: r.ReadUInt16())).ToList();
                if (by == 0 && _store.Feuds.Slain.Remove(guest.Character, out var end))
                {
                    var winner = _guests.Values.FirstOrDefault(g => g is { Playing: true, Body: null } && g.Character == end.By);
                    if (winner != null) Reward(winner, guest.Look.Name, copper, guest, corpse, goods, late: true);
                    else _store.Feuds.Owed[end.By] = (int)Math.Min(int.MaxValue, (long)_store.Feuds.Owed.GetValueOrDefault(end.By) + copper);
                    _store.SaveFeuds();
                    break;
                }
                if (_struck.Remove((by, guest.Id), out double until) && until > Now && GuestOf(by) is { } killer && killer.Zone == guest.Zone)
                {
                    if (killer.Body == null) Reward(killer, guest.Look.Name, copper, guest, corpse, goods);
                    else
                    {
                        _store.Feuds.Owed[killer.Character] = (int)Math.Min(int.MaxValue, (long)_store.Feuds.Owed.GetValueOrDefault(killer.Character) + copper);
                        _store.SaveFeuds();
                    }
                    Tell(Near(guest).Append(guest), $"{guest.Look.Name} has been slain by {killer.Look!.Name}!");
                    Log($"{killer.Look.Name} has killed {guest.Look.Name} in {ZoneName(guest.Zone)}.");
                }
                else if (copper > 0) Owe(guest, Msg.Split, w => { w.Write(""); w.Write(copper); });
                break;
            case Msg.RivalTake: AskForItem(guest, r.ReadShort(), r.ReadShort(200)); break;
            case Msg.RivalGift: HandOver(guest, r.ReadUInt16(), r.ReadShort(), r.ReadText()); break;
            default: throw new InvalidDataException("Only the server says that.");
        }
    }

    /// <summary>Tells the killer what the victory brings.</summary>
    /// <param name="late">The victim had left, and died only now.</param>
    private void Reward(Guest killer, string name, int copper, Guest? victim = null, string corpse = "", List<(string Id, ushort Count)>? goods = null, bool late = true)
    {
        if (!_store.Settings.KillingItems || victim == null || goods == null) goods = [];
        if (goods.Count > 0) _spoils[(killer.Id, corpse)] = (victim!.Character, Now + BlameSeconds, 0);
        Owe(killer, Msg.RivalFall, w =>
        {
            w.Write(name); w.Write(copper); w.Write(late); w.Write(corpse); w.Write((byte)goods.Count);
            foreach (var (id, count) in goods) { w.Write(id); w.Write(count); }
        });
    }

    /// <summary>The killer has chosen. The victim's game has the corpse, so it takes the item from there.</summary>
    private void AskForItem(Guest killer, string corpse, string item)
    {
        if (!_spoils.TryGetValue((killer.Id, corpse), out var spoils) || spoils.Until < Now) { Tell([killer], "It is too late to take something."); return; }
        if (_guests.Values.FirstOrDefault(g => g is { Playing: true, Body: null } && g.Character == spoils.Victim) is not { } victim) { Tell([killer], "Their owner is no longer online."); return; }
        // A second click while the first is on its way.
        if (spoils.Asked > Now - 5) return;
        _spoils[(killer.Id, corpse)] = spoils with { Asked = Now };
        Send(victim, Msg.RivalTake, w => { w.Write(killer.Id); w.Write(corpse); w.Write(item); });
    }

    private void HandOver(Guest victim, ushort to, string corpse, string item)
    {
        bool open = _spoils.TryGetValue((to, corpse), out var spoils) && spoils.Victim == victim.Character;
        var killer = GuestOf(to) is { Body: null } here ? here : null;
        if (item == "")
        {
            if (open) _spoils[(to, corpse)] = spoils with { Asked = 0 };
            if (killer != null) Tell([killer], "That is no longer there.");
            return;
        }
        if (!open || killer == null) { Owe(victim, Msg.RivalGift, w => { w.Write(""); w.Write(corpse); w.WriteText(item); }); return; }
        _spoils.Remove((to, corpse));
        Owe(killer, Msg.RivalGift, w => { w.Write(victim.Look!.Name); w.Write(corpse); w.WriteText(item); });
    }

    private void SendCondition(Guest to, Guest of)
    {
        if (of.Condition is { } body) Send(to, Msg.RivalState, w => { w.Write(of.Id); w.Write(body); });
    }

    /// <summary>Tells everybody whom they may attack, whenever that changes.</summary>
    private void SweepRivals()
    {
        foreach (var late in _spoils.Where(s => s.Value.Until < Now).Select(s => s.Key).ToList()) _spoils.Remove(late);
        foreach (var old in _struck.Where(s => s.Value < Now).Select(s => s.Key).ToList()) _struck.Remove(old);
        var reds = _guests.Values.Where(g => g.Playing && (g.Look!.Red || IsAtWar(g))).ToList();
        foreach (var guest in _guests.Values.Where(g => g.Playing).ToList())
        {
            bool red = guest.Look!.Red;
            bool wars = IsAtWar(guest);
            ushort[] rivals = red || wars ? reds.Where(g => AreRivals(guest, g)).Select(g => g.Id).Order().ToArray() : [];
            if (guest.Body != null) { guest.Rivals = rivals; continue; }
            var now = (Killing, Teams, _store.Settings.KillingItems, red, wars ? WarsNow(guest.Look.Guild) : "");
            bool arrives = guest.KillingTold == null;
            if (guest.KillingTold == now && rivals.SequenceEqual(guest.Rivals)) continue;
            var fresh = rivals.Except(guest.Rivals).ToList();
            (guest.KillingTold, guest.Rivals) = (now, rivals);
            Send(guest, Msg.Rivals, w =>
            {
                w.Write((byte)Killing); w.Write((byte)Teams); w.Write(_store.Settings.KillingItems); w.Write(red); w.Write((ushort)rivals.Length);
                foreach (ushort id in rivals) w.Write(id);
                w.Write(now.Item5);
            });
            foreach (ushort id in fresh) if (GuestOf(id) is { } other) SendCondition(guest, other);
            if (arrives) Reckon(guest);
        }
    }

    private string WarsNow(string guild) => string.Join(", ", _wars.Where(w => w.Item1 == guild).Select(w => w.Item2).Order());

    /// <summary>Those who keep to Order cannot help those who left it, as in EverQuest. Otherwise somebody nobody can attack would decide the fight.</summary>
    private bool MayHelp(Guest helper, Guest helped)
        => helped.Keeper != null || helped.Look is not { Red: true } look || (helper.Keeper ?? helper).Look is { Red: true } own && !PlayerTeams.AreApart(Teams, own, look);

    private void SetKilling(string arg)
    {
        string[] words = arg.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        switch (words)
        {
            case ["teams", var by] when Array.IndexOf(TeamWords, by) is >= 0 and var teams: DivideTeams(teams); break;
            case ["items", "on" or "off"]: AllowTaking(words[1] == "on"); break;
            case [var word] when Array.IndexOf(KillingWords, word) is >= 0 and var chosen: AllowKilling(chosen); break;
            default: GD.Print("Use: killing off, killing choice or killing everyone; killing teams off, race or deity; killing items on or off"); break;
        }
        GD.Print($"{KillingNames[(int)Killing]}. {KillingAbout[(int)Killing]}");
        GD.Print($"{TeamNames[(int)Teams]}. {TeamAbout[(int)Teams]}");
        int items = _store.Settings.KillingItems ? 1 : 0;
        GD.Print($"{ItemNames[items]}. {ItemAbout[items]}");
    }

    private void DivideTeams(int chosen)
    {
        if (chosen == (int)Teams || chosen < 0 || chosen >= TeamWords.Length) return;
        _store.Settings.KillingTeams = chosen;
        _store.SaveSettings();
        SweepRivals();
        Log($"Player killing: {TeamNames[chosen]}.");
    }

    private void AllowTaking(bool allowed)
    {
        if (allowed == _store.Settings.KillingItems) return;
        _store.Settings.KillingItems = allowed;
        _store.SaveSettings();
        SweepRivals();
        Log($"Player killing: {ItemNames[allowed ? 1 : 0]}.");
    }

    private void AllowKilling(int chosen)
    {
        if (chosen == (int)Killing || chosen < 0 || chosen >= KillingWords.Length) return;
        _store.Settings.PlayerKilling = chosen;
        _store.SaveSettings();
        foreach (var guest in _guests.Values.Where(g => g.Playing).ToList())
        {
            var was = guest.Look!;
            guest.Look = was with { Red = IsRed(guest) };
            if (guest.Look != was) foreach (var other in Near(guest)) Show(other, guest);
        }
        SweepRivals();
        Log($"Player killing: {KillingNames[chosen]}.");
    }

    private object KillingState() => new { open = (int)Killing, choices = Choices(KillingNames, KillingAbout),
        teams = new { open = (int)Teams, choices = Choices(TeamNames, TeamAbout) }, items = new { open = _store.Settings.KillingItems ? 1 : 0, choices = Choices(ItemNames, ItemAbout) } };

    private static object Choices(string[] names, string[] about) => names.Select((n, i) => new { name = n, about = about[i] });
}
