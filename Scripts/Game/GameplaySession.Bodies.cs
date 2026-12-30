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
    }

    private void TellBody(SharedBody body)
    {
        if (HasCreatures && IsShared) Online?.Tell(Msg.Body, body.Write);
    }

    private void TellBodyGone(string id)
    {
        if (HasCreatures && IsShared) Online?.Tell(Msg.BodyGone, w => w.Write(id));
    }

    /// <summary>Tells the others about kills with something left on them.</summary>
    private void NoteBodies()
    {
        if (!HasCreatures || !IsShared) return;
        foreach (var corpse in Loot.Pending)
            if (_lyingSince.TryAdd(corpse, Clock / 1000.0)) TellBody(new SharedBody { What = corpse.Bare(), Source = corpse.Source });
    }

    /// <summary>The player has just come, or the server has just begun to run this zone.</summary>
    private void BringBodies()
    {
        _lyingSince.Clear();
        NoteBodies();
        _gravesChanged = true;
    }

    private void ForgetBodies()
    {
        foreach (string id in _bodies.Keys) Actors.RemoveCorpse(id);
        _bodies.Clear();
        _awaitsFall.Clear();
        _seenGraves.Clear();
        _lyingSince.Clear();
        Loot.SetFree([]);
    }

    /// <summary>What nobody takes becomes free, unless the player is alone.</summary>
    private void TickBodies(double dt)
    {
        if ((_bodyCheck -= dt) > 0) return;
        _bodyCheck = 1;
        if (_peers.Count == 0 || !_reckoned) return;
        double now = Clock / 1000.0;
        var left = _lyingSince.Where(c => now - c.Value >= FreeAfter).Select(c => c.Key).ToList();
        if (left.Count == 0) return;
        foreach (var corpse in left)
        {
            _lyingSince.Remove(corpse);
            Loot.LetGo(corpse);
        }
        // First the character without them, so that nobody has them twice.
        if (SaveFirst?.Invoke() != true) { foreach (var corpse in left) Loot.Adopt(corpse); return; }
        foreach (var corpse in left) TellBody(new SharedBody { What = corpse, Free = true });
        WorldChanged?.Invoke();
    }

    private void ReceiveBody(SharedBody body)
    {
        string id = body.What.Id;
        // One's own news coming back.
        if (!body.Free && Loot.Pending.Any(c => c.Id == id)) return;
        if (!_bodies.ContainsKey(id) && !AwaitsFall(body)) Actors.ShowBody(body.What, body.Named, body.Source);
        _bodies[id] = body;
        ListFree();
    }

    // ------------------------------------------------------------------------------------------------ other players' deaths

    /// <summary>The news of a corpse comes a moment before its owner is seen dying, because others are shown where they were a little ago.</summary>
    private const double FallWaitSeconds = 1;
    private readonly Dictionary<string, (ushort Owner, double Until)> _awaitsFall = new();
    private readonly HashSet<string> _seenGraves = [];

    private static Vector3 At(Remains body) => new(body.X, body.Y, body.Z);

    /// <summary>Whether this is the corpse of somebody who is just dying here. It then shows as soon as they fall.</summary>
    private bool AwaitsFall(SharedBody body)
    {
        // A corpse that was only moved has been seen before.
        if (!body.Named || !_seenGraves.Add(body.What.Id)) return false;
        foreach (var (id, peer) in _peers)
        {
            if (body.What.Name != peer.Look.Name + "'s corpse" || !IsSamePlace(At(peer.Actor), At(body.What))) continue;
            peer.Corpse = body.What.Id;
            _awaitsFall[body.What.Id] = (id, Clock / 1000.0 + FallWaitSeconds);
            return true;
        }
        return false;
    }

    private void LayOut()
    {
        foreach (var (corpse, (owner, until)) in _awaitsFall.ToArray())
        {
            bool died = _peers.TryGetValue(owner, out var peer) && peer.Actor.CurrentHp == 0;
            if (!died && Clock / 1000.0 < until) continue;
            _awaitsFall.Remove(corpse);
            var body = _bodies[corpse];
            Actors.ShowBody(body.What, body.Named, body.Source, died ? Actors.PoseOf(peer!.Actor.Id) : null);
            if (died) Bury(peer!);
        }
    }

    /// <summary>Shows a dead player's corpse or their body, never both.</summary>
    private void Bury(Peer peer)
    {
        bool dead = peer.Actor.CurrentHp == 0;
        if (!dead && peer.WasDead) peer.Corpse = null;
        // They were dead before the player came.
        if (dead && peer.Corpse == null)
            peer.Corpse = _bodies.Values.FirstOrDefault(b => b.Named && b.What.Name == peer.Look.Name + "'s corpse" && IsSamePlace(At(peer.Actor), At(b.What)))?.What.Id;
        peer.WasDead = dead;
        peer.Actor.LeftBody = dead && peer.Corpse is { } id && _bodies.TryGetValue(id, out var body) && !_awaitsFall.ContainsKey(id) && IsCorpseShown(id, body.What.Name);
    }

    private void LoseBody(string id)
    {
        if (!_bodies.Remove(id)) return;
        _awaitsFall.Remove(id);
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
