using Godot;

namespace CampCheck.Net;

/// <summary>Whom players may attack without a duel. The host decides.</summary>
internal enum PlayerKilling : byte { Off, Choice, Everyone }

// Player killing: the server says who may attack whom, checks every blow, and hands over the coin of whoever falls.
// The rules and their sources: docs/reference/player-killing.md.
internal sealed partial class GameServer
{
    /// <summary>EverQuest's reach of levels on its first server for player killing.</summary>
    private const int RivalLevels = 4;
    /// <summary>Where everybody can be attacked, beginners cannot.</summary>
    private const int LeastRivalLevel = 6;
    private const float BlowMeters = 120f;
    /// <summary>A poison may do the rest long after the last blow.</summary>
    private const double BlameSeconds = 180;
    internal static readonly string[] KillingWords = ["off", "choice", "everyone"];
    internal static readonly string[] KillingNames = ["Nobody can be attacked", "Only those who chose it", "Everyone from level 6"];
    private static readonly string[] KillingAbout =
    [
        "Players fight each other in duels only.",
        "Whoever gives the Tome of Order and Discord to a Priest of Discord can attack, and be attacked by, others who did the same. Nothing changes for anybody else.",
        "Every player can attack others who are up to four levels above or below. Beginners are safe until level 6.",
    ];

    private readonly Dictionary<(ushort By, ushort On), double> _struck = new();

    private PlayerKilling Killing => (PlayerKilling)Math.Clamp(_store.Settings.PlayerKilling, 0, 2);

    private bool IsRed(Guest guest) => IsRed(guest.Discord, guest.Look?.Level ?? 0);
    private bool IsRed(bool chosen, int level) => Killing switch { PlayerKilling.Everyone => level >= LeastRivalLevel, PlayerKilling.Choice => chosen, _ => false };

    /// <summary>Whether the two may attack each other here and now.</summary>
    private bool AreRivals(Guest a, Guest b)
        => a != b && a.Zone == b.Zone && a.Look is { Red: true, Trades: false } one && b.Look is { Red: true, Trades: false } other && Math.Abs(one.Level - other.Level) <= RivalLevels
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
                Send(struck, Msg.RivalBlow, w => { w.Write(guest.Id); w.Write(blow); });
                break;
            case Msg.RivalFall:
                ushort by = r.ReadUInt16();
                int copper = r.ReadInt32();
                if (copper < 0) throw new InvalidDataException("Nobody has less than nothing.");
                if (_struck.Remove((by, guest.Id), out double until) && until > Now && GuestOf(by) is { } killer && killer.Zone == guest.Zone)
                {
                    Send(killer, Msg.RivalFall, w => { w.Write(guest.Look.Name); w.Write(copper); });
                    Tell(Near(guest).Append(guest), $"{guest.Look.Name} has been slain by {killer.Look!.Name}!");
                    Log($"{killer.Look.Name} has killed {guest.Look.Name} in {ZoneName(guest.Zone)}.");
                }
                else if (copper > 0) Send(guest, Msg.Split, w => { w.Write(""); w.Write(copper); });
                break;
            default: throw new InvalidDataException("Only the server says that.");
        }
    }

    private void SendCondition(Guest to, Guest of)
    {
        if (of.Condition is { } body) Send(to, Msg.RivalState, w => { w.Write(of.Id); w.Write(body); });
    }

    /// <summary>Tells everybody whom they may attack, whenever that changes.</summary>
    private void SweepRivals()
    {
        foreach (var old in _struck.Where(s => s.Value < Now).Select(s => s.Key).ToList()) _struck.Remove(old);
        var reds = _guests.Values.Where(g => g.Playing && g.Look!.Red).ToList();
        foreach (var guest in _guests.Values.Where(g => g.Playing).ToList())
        {
            bool red = guest.Look!.Red;
            ushort[] rivals = red ? reds.Where(g => AreRivals(guest, g)).Select(g => g.Id).Order().ToArray() : [];
            var now = (Killing, red);
            if (guest.KillingTold == now && rivals.SequenceEqual(guest.Rivals)) continue;
            var fresh = rivals.Except(guest.Rivals).ToList();
            (guest.KillingTold, guest.Rivals) = (now, rivals);
            Send(guest, Msg.Rivals, w =>
            {
                w.Write((byte)Killing); w.Write(red); w.Write((ushort)rivals.Length);
                foreach (ushort id in rivals) w.Write(id);
            });
            foreach (ushort id in fresh) if (GuestOf(id) is { } other) SendCondition(guest, other);
        }
    }

    /// <summary>Those who keep to Order cannot help those who left it, as in EverQuest. Otherwise somebody nobody can attack would decide the fight.</summary>
    private static bool MayHelp(Guest helper, Guest helped)
        => helped.Keeper != null || helped.Look is not { Red: true } || (helper.Keeper ?? helper).Look is { Red: true };

    private void SetKilling(string arg)
    {
        int chosen = Array.IndexOf(KillingWords, arg.ToLowerInvariant());
        if (chosen >= 0) AllowKilling(chosen);
        else GD.Print("Use: killing off, killing choice or killing everyone");
        GD.Print($"{KillingNames[(int)Killing]}. {KillingAbout[(int)Killing]}");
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

    private object KillingState() => new { open = (int)Killing, choices = KillingNames.Select((n, i) => new { name = n, about = KillingAbout[i] }) };
}
