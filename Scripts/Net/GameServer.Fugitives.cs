using CampCheck.Game.Characters;
using Godot;

namespace CampCheck.Net;

// Whoever leaves in the middle of a fight with another player stays behind as a body for a minute, and can be killed there.
// Their own game is gone, so the server counts the blows. The death itself waits until they come back. docs/reference/player-killing.md.
internal sealed partial class GameServer
{
    /// <summary>For how long somebody who has left can still be struck, how long ago the last blow was, and how long a dead body lies there.</summary>
    private const double StaySeconds = 60, FightSeconds = 20, LieSeconds = 10;
    private const double WoundSeconds = 300;

    /// <summary>The body of somebody whose game has gone.</summary>
    private sealed class Fugitive(int health, int most, int word, double until)
    {
        internal readonly int Most = Math.Max(1, most), Word = word;
        internal double Health = health, Lost, Until = until;
        internal bool Slain;
        internal readonly List<(ushort By, double PerSecond, double Until)> Poisons = [];
    }

    /// <summary>When somebody last struck a rival or was struck by one.</summary>
    private readonly Dictionary<ushort, double> _fought = new();
    private readonly Dictionary<string, (int Lost, double Until)> _wounds = new();

    /// <summary>Whether they stay behind. False when they were in no fight, and may simply go.</summary>
    private bool StaysBehind(Guest guest, int word)
    {
        if (guest is not { Look: { } look, Move: { Health: > 0 } at, Condition: { Length: >= 8 } body, Closing: false, Underway: false, Body: null } || _stopAt != null || !look.Red && !IsAtWar(guest)
            || !_fought.TryGetValue(guest.Id, out double last) || last < Now - FightSeconds) return false;
        guest.Body = new Fugitive(BitConverter.ToInt32(body, 0), BitConverter.ToInt32(body, 4), word, Now + StaySeconds);
        DismissBots(guest);
        LeaveTrade(guest);
        _stalls.Remove(guest.Id);
        LeaveDuel(guest);
        foreach (byte slot in guest.Pets.Keys.ToList()) ShowPet(guest, slot, PetLook.None);
        // Creatures leave the body alone.
        if (_zones.TryGetValue(guest.Zone, out var zone)) zone.Part(guest.Id);
        guest.Move = at with { State = (byte)World.AvatarAnimState.Idle, Spell = "" };
        guest.Moved = true;
        Tell(Near(guest), $"{guest.Look!.Name} has left in the middle of a fight. Their body stays behind for a minute.");
        Log($"{guest.Look.Name} has left in the middle of a fight.");
        return true;
    }

    /// <summary>A blow on somebody whose game is gone.</summary>
    private void StrikeBody(Guest body, Guest by, byte[] blow)
    {
        using var r = Wire.Open(blow);
        switch ((DuelBlow)r.ReadByte())
        {
            case DuelBlow.Hit:
                int amount = Math.Clamp(r.ReadInt32(), 0, 100_000);
                Hurt(body, by.Id, r.ReadBoolean() ? amount : amount * 2 / 3);
                break;
            case DuelBlow.Enchant when SharedZone.ReadEffect(r) is { HpPerTick: < 0 } poison:
                body.Body!.Poisons.Add((by.Id, -poison.HpPerTick * 2 / 3 / 6.0, Now + (poison.DurationSeconds > 0 ? poison.DurationSeconds : StaySeconds)));
                break;
        }
    }

    private void Hurt(Guest guest, ushort by, double amount)
    {
        if (guest.Body is not { Slain: false } body || amount <= 0) return;
        body.Health -= amount;
        body.Lost += amount;
        int left = (int)Math.Max(0, Math.Ceiling(body.Health));
        BitConverter.TryWriteBytes(guest.Condition.AsSpan(), left);
        foreach (ushort id in guest.Rivals) if (GuestOf(id) is { } watching) SendCondition(watching, guest);
        guest.Move = guest.Move!.Value with { Health = (byte)Math.Clamp(100 * left / body.Most, left > 0 ? 1 : 0, 100) };
        guest.Moved = true;
        if (left > 0) return;
        body.Slain = true;
        body.Until = Math.Min(body.Until, Now + LieSeconds);
        guest.Move = guest.Move.Value with { State = (byte)World.AvatarAnimState.Death };
        if (GuestOf(by) is not { } killer) return;
        _store.Feuds.Slain[guest.Character] = new(killer.Character, killer.Look!.Name);
        _store.SaveFeuds();
        Tell(Near(guest), $"{guest.Look!.Name} has been slain by {killer.Look.Name}!");
        Tell([killer], $"What {guest.Look.Name} owes you comes when they enter the world again.");
        Log($"{killer.Look.Name} has killed {guest.Look.Name}, who had left, in {ZoneName(guest.Zone)}.");
    }

    private void SweepBodies()
    {
        foreach (var guest in _guests.Values.Where(g => g.Body != null).ToList())
        {
            var body = guest.Body!;
            body.Poisons.RemoveAll(p => p.Until < Now);
            foreach (var (by, perSecond, _) in body.Poisons.ToList()) Hurt(guest, by, perSecond);
            if (body.Until < Now) TakeAway(guest);
        }
        foreach (ushort id in _fought.Where(f => f.Value < Now - FightSeconds).Select(f => f.Key).ToList()) _fought.Remove(id);
        foreach (string id in _wounds.Where(w => w.Value.Until < Now).Select(w => w.Key).ToList()) _wounds.Remove(id);
    }

    /// <summary>The body goes, because its time is over or because its owner is back.</summary>
    private void TakeAway(Guest guest)
    {
        var body = guest.Body!;
        guest.Body = null;
        if (!body.Slain && body.Lost >= 1) _wounds[guest.Character] = ((int)body.Lost, Now + WoundSeconds);
        foreach (var key in _guests.Where(g => g.Value == guest).Select(g => g.Key).ToList()) _guests.Remove(key);
        if (!HoldPlace(guest, body.Word)) Depart(guest);
    }

    private void TakeAwayBodies(Account account)
    {
        foreach (var guest in _guests.Values.Where(g => g.Body != null && g.Account == account).ToList()) TakeAway(guest);
    }

    /// <summary>What has become of the player's body, and what others owe them, as soon as they are in the world again.</summary>
    private void Reckon(Guest guest)
    {
        if (_store.Feuds.Slain.TryGetValue(guest.Character, out var end)) Send(guest, Msg.RivalAbsence, w => { w.Write(end.Name); w.Write(0); });
        else if (_wounds.Remove(guest.Character, out var wounds)) Send(guest, Msg.RivalAbsence, w => { w.Write(""); w.Write(wounds.Lost); });
        if (!_store.Feuds.Owed.Remove(guest.Character, out int copper)) return;
        _store.SaveFeuds();
        Reward(guest, "somebody who fell to you", copper);
    }
}
