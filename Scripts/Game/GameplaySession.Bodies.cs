using CampCheck.Game.Items;
using CampCheck.Net;
using Godot;

namespace CampCheck;

// Corpses that all players of a server's zone see. What is on one belongs to the game of whoever may take it. When it is left
// lying, that game hands it to the server, and then the first to reach for it gets it. docs/online-play.md.
public partial class GameplaySession
{
    /// <summary>How long a kill is only its owner's, while others are in the zone. EverQuest's own time is not known for certain.</summary>
    private const double FreeSeconds = 180;

    /// <summary>The corpses of others, and those that are free.</summary>
    private readonly Dictionary<string, SharedBody> _bodies = new();
    private readonly Dictionary<Remains, double> _lyingSince = new();
    private double _bodyCheck;

    internal IReadOnlyCollection<SharedBody> Bodies => _bodies.Values;
    /// <summary>Seconds until a kill is free for all. Checks shorten it.</summary>
    internal double FreeAfter { get; set; } = FreeSeconds;

    private void WireBodies()
    {
        Loot.Changed += NoteBodies;
        Loot.Collected += id => { if (_lyingSince.Keys.FirstOrDefault(c => c.Id == id) is { } gone) { _lyingSince.Remove(gone); TellBodyGone(id); } };
        Loot.Reached += corpse => Online?.Tell(Msg.ClaimBody, w => w.Write(corpse.Id));
        Graves.Appeared += (corpse, _) => ShowOwnCorpse(corpse);
        Graves.Vanished += corpse => TellBodyGone(corpse.Id);
    }

    private void TellBody(SharedBody body)
    {
        if (HasCreatures && IsShared) Online?.Tell(Msg.Body, body.Write);
    }

    private void TellBodyGone(string id)
    {
        if (HasCreatures && IsShared) Online?.Tell(Msg.BodyGone, w => w.Write(id));
    }

    private static Remains Bare(Remains c) => new() { Id = c.Id, Name = c.Name, Model = c.Model, Height = c.Height, X = c.X, Y = c.Y, Z = c.Z, Yaw = c.Yaw, Held = c.Held };

    private void ShowOwnCorpse(PlayerCorpse c)
    {
        if (IsHere(c)) TellBody(new SharedBody { Named = true, What = new Remains { Id = c.Id, Name = c.Name, Model = c.Model, Height = c.Height, X = c.X, Y = c.Y, Z = c.Z, Yaw = c.Yaw } });
    }

    /// <summary>Tells the others about kills with something left on them.</summary>
    private void NoteBodies()
    {
        if (!HasCreatures || !IsShared) return;
        foreach (var corpse in Loot.Pending)
            if (_lyingSince.TryAdd(corpse, Clock / 1000.0)) TellBody(new SharedBody { What = Bare(corpse), Source = corpse.Source });
    }

    /// <summary>The player has just come, or the server has just begun to run this zone.</summary>
    private void BringBodies()
    {
        _lyingSince.Clear();
        NoteBodies();
        foreach (var corpse in Graves.All) ShowOwnCorpse(corpse);
    }

    private void ForgetBodies()
    {
        foreach (string id in _bodies.Keys) Actors.RemoveCorpse(id);
        _bodies.Clear();
        _lyingSince.Clear();
        Loot.SetFree([]);
    }

    /// <summary>What nobody takes becomes free, unless the player is alone.</summary>
    private void TickBodies(double dt)
    {
        if ((_bodyCheck -= dt) > 0) return;
        _bodyCheck = 1;
        if (_peers.Count == 0) return;
        double now = Clock / 1000.0;
        var left = _lyingSince.Where(c => now - c.Value >= FreeAfter).Select(c => c.Key).ToList();
        if (left.Count == 0) return;
        foreach (var corpse in left)
        {
            _lyingSince.Remove(corpse);
            TellBody(new SharedBody { What = corpse, Free = true });
            Loot.LetGo(corpse);
        }
        WorldChanged?.Invoke();
    }

    private void ReceiveBody(SharedBody body)
    {
        string id = body.What.Id;
        // One's own news coming back.
        if (!body.Free && Loot.Pending.Any(c => c.Id == id)) return;
        if (!_bodies.ContainsKey(id)) Actors.ShowBody(body.What, body.Named, body.Source);
        _bodies[id] = body;
        ListFree();
    }

    private void LoseBody(string id)
    {
        if (!_bodies.Remove(id)) return;
        Actors.RemoveCorpse(id);
        ListFree();
    }

    private void ListFree()
    {
        var free = _bodies.Values.Where(b => b.Free).Select(b => b.What).ToList();
        if (free.Count > 0 || Loot.Free.Count > 0) Loot.SetFree(free);
    }

    /// <summary>The server gives the player what they reached for.</summary>
    private void ReceiveGrant(Remains corpse)
    {
        _bodies.Remove(corpse.Id);
        ListFree();
        _lyingSince[corpse] = Clock / 1000.0;
        Loot.Adopt(corpse);
        WorldChanged?.Invoke();
    }
}
