namespace CampCheck.Net;

/// <summary>What one player in a duel does to the other. The game of whoever gets it works it out.</summary>
internal enum DuelBlow : byte { Hit, Enchant, Dispel, Heal, /* Added to one of them: on the pet of a rival. */ OnPet = 128 }

// Duels: the server pairs two players, passes on what they do to each other and says when it is over. docs/reference/online.md.
internal sealed partial class GameServer
{
    private const float DuelMeters = 30f, DuelEndMeters = 100f, DuelHearMeters = 60f;

    private sealed record Duel(ushort A, ushort B)
    {
        internal ushort Other(ushort id) => id == A ? B : A;
    }

    private readonly List<Duel> _duels = [];
    private readonly Dictionary<ushort, (ushort From, double Until)> _challenges = new();

    private Duel? DuelOf(ushort id) => _duels.Find(d => d.A == id || d.B == id);

    private void HandleDuel(Guest guest, Msg kind, BinaryReader r)
    {
        if (guest.Look == null) return;
        switch (kind)
        {
            case Msg.DuelAsk:
                ushort to = r.ReadUInt16();
                // Whoever challenges their challenger has accepted.
                if (_challenges.TryGetValue(guest.Id, out var open) && open.From == to) AnswerDuel(guest, true);
                else AskDuel(guest, GuestOf(to));
                break;
            case Msg.DuelAnswer: AnswerDuel(guest, r.ReadBoolean()); break;
            // A blow after the end is late, not wrong.
            case Msg.DuelBlow or Msg.DuelState:
                byte[] body = r.ReadBytes(200_000);
                if (DuelOf(guest.Id) is { } fight && GuestOf(fight.Other(guest.Id)) is { } foe) Send(foe, kind, w => w.Write(body));
                break;
            case Msg.DuelYield:
                if (DuelOf(guest.Id) is { } lost) EndDuel(lost, loser: guest.Id);
                break;
            default: throw new InvalidDataException("That is nothing a duel can do.");
        }
    }

    private string? WhyNoDuel(Guest guest, Guest? other)
        => other == null || other == guest || other.Zone != guest.Zone ? "They are not here."
            : DuelOf(guest.Id) != null ? "You are already in a duel."
            : DuelOf(other.Id) != null ? $"{other.Look!.Name} is already in a duel."
            : Apart(guest, other) > DuelMeters ? $"Move closer to {other.Look!.Name} first."
            : guest.Move is not { Health: > 0 } || other.Move is not { Health: > 0 } ? "The dead cannot duel." : null;

    private void AskDuel(Guest guest, Guest? other)
    {
        string? problem = WhyNoDuel(guest, other)
            ?? (_challenges.TryGetValue(other!.Id, out var open) && open.From != guest.Id ? $"{other.Look!.Name} is thinking about another challenge." : null);
        if (problem != null) { Tell([guest], problem); return; }
        _challenges[other!.Id] = (guest.Id, Now + OfferSeconds);
        Tell([guest], $"You challenge {other.Look!.Name} to a duel.");
        Send(other, Msg.DuelOffer, w => w.Write(guest.Look!.Name));
    }

    private void AnswerDuel(Guest guest, bool fights)
    {
        if (!_challenges.Remove(guest.Id, out var open) || GuestOf(open.From) is not { } other) { Tell([guest], "That challenge is no longer open."); return; }
        if (!fights) { Tell([other], $"{guest.Look!.Name} declines your challenge."); return; }
        if (WhyNoDuel(guest, other) is { } problem) { Tell([guest], problem); return; }
        // Neither can wait for somebody else's answer while they fight.
        foreach (ushort to in _challenges.Where(c => c.Value.From == guest.Id || c.Value.From == other.Id || c.Key == other.Id).Select(c => c.Key).ToList()) WithdrawDuel(to);
        _duels.Add(new Duel(other.Id, guest.Id));
        Send(guest, Msg.DuelBegun, w => w.Write(other.Id));
        Send(other, Msg.DuelBegun, w => w.Write(guest.Id));
        Tell(Watching(guest), $"{other.Look!.Name} and {guest.Look!.Name} begin a duel!");
    }

    private IEnumerable<Guest> Watching(Guest guest) => Near(guest).Where(g => Apart(g, guest) <= DuelHearMeters).Append(guest).ToList();

    private void WithdrawDuel(ushort to)
    {
        if (_challenges.Remove(to) && GuestOf(to) is { } guest) Send(guest, Msg.DuelOffer, w => w.Write(""));
    }

    /// <param name="loser">0 when nobody has won.</param>
    private void EndDuel(Duel duel, ushort loser = 0)
    {
        _duels.Remove(duel);
        var (a, b) = (GuestOf(duel.A), GuestOf(duel.B));
        foreach (var guest in new[] { a, b }.OfType<Guest>()) Send(guest, Msg.DuelEnd);
        if (a == null || b == null) return;
        if (loser == 0) { Tell([a, b], "The duel is over. You are too far apart."); return; }
        var (won, lost) = loser == a.Id ? (b, a) : (a, b);
        Tell(Watching(lost).Append(won).Distinct(), $"{won.Look!.Name} has defeated {lost.Look!.Name} in a duel!");
    }

    /// <summary>They go to another zone or log out.</summary>
    private void LeaveDuel(Guest guest)
    {
        WithdrawDuel(guest.Id);
        foreach (ushort to in _challenges.Where(c => c.Value.From == guest.Id).Select(c => c.Key).ToList()) WithdrawDuel(to);
        if (DuelOf(guest.Id) is not { } duel) return;
        if (GuestOf(duel.Other(guest.Id)) is { } other) Tell([other], $"{guest.Look!.Name} has left. The duel is over.");
        _duels.Remove(duel);
        foreach (var g in new[] { guest, GuestOf(duel.Other(guest.Id)) }.OfType<Guest>()) Send(g, Msg.DuelEnd);
    }

    private void SweepDuels()
    {
        foreach (ushort to in _challenges.Where(c => c.Value.Until < Now).Select(c => c.Key).ToList()) WithdrawDuel(to);
        foreach (var duel in _duels.ToList())
        {
            if (GuestOf(duel.A) is not { } a || GuestOf(duel.B) is not { } b) { EndDuel(duel); continue; }
            // Something else may kill one of them.
            if (a.Move is { Health: 0 }) EndDuel(duel, a.Id);
            else if (b.Move is { Health: 0 }) EndDuel(duel, b.Id);
            else if (Apart(a, b) > DuelEndMeters) EndDuel(duel);
        }
    }
}
