using System.Text.Json;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// What players put on the ground, and what they throw away for good. In a zone that a server runs, the things lie on the
// server and the first to reach for one gets it. docs/reference/ground-items.md
public partial class GameplaySession
{
    private const float DropAhead = .9f, DropApart = .5f, DropReach = 3f, FallMeters = 200f, ServedReach = 15f;
    private static readonly JsonSerializerOptions DroppedFormat = new() { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull };

    /// <summary>What lies here, by number. In a shared zone a game knows only where, and not what.</summary>
    private readonly Dictionary<int, DroppedThing> _dropped = new();
    private readonly Dictionary<int, GroundThing> _droppedShown = new();
    private ConfirmPrompt _sure = null!;
    private int _droppedNumber;
    private double _droppedCheck;
    /// <summary>Where the bag lay that the player reached for last.</summary>
    private Vector3? _reachedFor;
    /// <summary>Nobody learns from a refusal what is in the bag.</summary>
    internal const string CannotCarry = "You cannot carry what is in that bag.";

    internal IReadOnlyDictionary<int, DroppedThing> Dropped => _dropped;
    internal Vector3 PlayerForTest => _world.Player!.GlobalPosition;
    internal int DroppedCountForTest => _dropped.Count + _droppedShown.Count;
    internal ConfirmPrompt SureForTest => _sure;
    internal GroundThing DroppedThingForTest(int number) => _droppedShown[number];

    private void WireDropping()
    {
        AddChild(_sure = new ConfirmPrompt(Settings));
        Sheet.PutDown += AskToDrop;
        Sheet.ThrownAway += AskToDelete;
        Sheet.CoinsDown += AskToDrop;
        Sheet.CoinsThrownAway += AskToDelete;
    }

    // ------------------------------------------------------------------------------------------------ the player's side

    private void AskToDrop(DraggedItem held, int count)
    {
        if (WhyNotDrop(held, count) is { } why) { ShowMessage(why); return; }
        _sure.Ask(Question.DropItem, $"Drop {DroppedThing.NameOf(held.Out!(count, false)!)}?", $"Anybody can pick it up. After {DroppedThing.Minutes} minutes it is gone.",
            "Drop", "Keep it", () => DropNow(held, count), () => Sheet.PutBack());
    }

    private string? WhyNotDrop(DraggedItem held, int count)
    {
        if (held.Out?.Invoke(count, false) is not { } what) return CharacterSheetUI.OutOfReach;
        if (Inventory.IsBound(what)) return what.Contents().Any() ? "Something in it is No Drop. Take that out first." : $"{DroppedThing.NameOf(what)} is No Drop. You can only destroy it, in the character window.";
        if (Inventory.HoldsFilled(what)) return $"The {DroppedThing.NameOf(what)} has a filled bag in it. Take that one out first.";
        return WhyNotHere();
    }

    private string? WhyNotHere()
    {
        if (!Character.IsAlive) return "The dead cannot do that.";
        if (Online != null && (!_zoneKnown || IsShared && !HasCreatures)) return "The zone is still waking up. Try again in a moment.";
        // The character is on the server and the ground would be on this computer, and the two do not always agree afterwards.
        if (Online != null && !IsShared) return "Nothing can be put down here, because the server does not run this zone.";
        if (_dropped.Count >= DroppedThing.Most) return "Too much lies on the ground here already.";
        return AboardNow != null ? "It would fall off the ship." : DropPlace() == null ? "There is no ground here to put it on." : null;
    }

    /// <summary>A step ahead of the player, or around them when something lies or stands there.</summary>
    private Vector3? DropPlace()
    {
        if (_world.Player is not { } player) return null;
        Vector3 feet = player.GlobalPosition, chest = feet + Vector3.Up;
        Vector3? taken = null;
        foreach (float away in (ReadOnlySpan<float>)[DropAhead, DropAhead * 1.7f])
            foreach (float turn in (ReadOnlySpan<float>)[0f, .7f, -.7f, 1.4f, -1.4f, 2.1f, -2.1f, MathF.PI])
            {
                Vector3 there = feet + new Vector3(MathF.Sin(player.FacingYaw + turn), 0f, MathF.Cos(player.FacingYaw + turn)) * away;
                if (Hits(chest, there + Vector3.Up) || Floor(there) is not { } spot) continue;
                if (!_dropped.Values.Any(d => d.At.DistanceTo(spot) < DropApart)) return spot;
                taken ??= spot;
            }
        if ((taken ?? Floor(feet)) is { } own) return own;
        // Swimmers and those who float let it sink.
        if (player.IsGrounded) return null;
        float floor = _world.HighestFloor(feet.X, feet.Z, feet.Y, FallMeters, .5f);
        return float.IsNaN(floor) ? null : feet with { Y = floor };

        Vector3? Floor(Vector3 at) => _world.ClosestFloor(at.X, at.Z, at.Y, DropReach, float.NaN) is var y && float.IsNaN(y) ? null : at with { Y = y };
        bool Hits(Vector3 from, Vector3 to)
        {
            using var query = PhysicsRayQueryParameters3D.Create(from, to, 1);
            return player.GetWorld3D().DirectSpaceState.IntersectRay(query).Count != 0;
        }
    }

    private void DropNow(DraggedItem held, int count)
    {
        // Something may have changed while the question was open.
        if (WhyNotDrop(held, count) is { } why) { Sheet.PutBack(); ShowMessage(why); return; }
        var at = DropPlace()!.Value;
        var what = held.Out!(count, true)!;
        Say(ChatKind.Loot, $"You drop {DroppedThing.NameOf(what)}.");
        if (!PutDown(what, 0, at)) { Character.Inventory.Receive(what); ShowMessage("The server is not listening. Try again in a moment."); }
        Sheet.Removed();
    }

    private void AskToDrop(int copper)
    {
        if (WhyNotHere() is { } why) { ShowMessage(why); return; }
        _sure.Ask(Question.DropItem, $"Drop {Coins.Of(copper)}?", $"Anybody can pick it up. After {DroppedThing.Minutes} minutes it is gone.", "Drop", "Keep it", () =>
        {
            string? not = WhyNotHere();
            if (not != null || !Combat.TrySpendCoins(copper)) { Sheet.PutBack(); if (not != null) ShowMessage(not); return; }
            Say(ChatKind.Loot, $"You drop {Currency.Format(copper)}.");
            if (!PutDown(null, copper, DropPlace()!.Value)) { Combat.AddCoins(copper); ShowMessage("The server is not listening. Try again in a moment."); }
            CoinsGone();
        }, () => Sheet.PutBack());
    }

    private void AskToDelete(int copper)
        => _sure.Ask(Question.DeleteItem, $"Destroy {Coins.Of(copper)}?", "You cannot get it back.", "Destroy", "Keep it", () =>
        {
            if (!Combat.TrySpendCoins(copper)) { Sheet.PutBack(); return; }
            Say(ChatKind.Loot, $"You destroy {Currency.Format(copper)}.");
            CoinsGone();
        }, () => Sheet.PutBack());

    private void CoinsGone()
    {
        Sheet.Removed();
        Weigh();
        WorldChanged?.Invoke();
    }

    internal void DropForTest(int slot)
    {
        var all = Character.Inventory.Root.Slots;
        if (all[slot] is { } item) DropNow(new DraggedItem(item.Id, (_, _, _) => false, Out: (_, take) => { if (take) all[slot] = null; return item; }), item.Count);
    }

    /// <summary>False when the server cannot take it now.</summary>
    private bool PutDown(InventoryItem? what, int copper, Vector3 at)
    {
        if (IsShared) TellPlace();
        if (IsShared) return GiveAway(Msg.LayDown, w => { WriteAt(w, at); WriteDropped(w, what, copper); }, what == null ? [] : [what], copper);
        Lay(DroppedThing.Fresh(what, copper, at));
        return true;
    }

    private void AskToDelete(DraggedItem held, int count)
    {
        if (held.Out?.Invoke(count, false) is not { } what) { ShowMessage(CharacterSheetUI.OutOfReach); return; }
        var inside = what.Contents().ToList();
        string also = inside.Count == 0 ? "" : inside.Count > 3 ? $"The {inside.Count} things in it go too.\n" : $"{string.Join(", ", inside.Select(DroppedThing.NameOf))} in it {(inside.Count == 1 && inside[0].Count == 1 ? "goes" : "go")} too.\n";
        _sure.Ask(Question.DeleteItem, $"Destroy {DroppedThing.NameOf(what)}?", also + "You cannot get it back.", "Destroy", "Keep it", () =>
        {
            if (held.Out!(count, true) is not { } gone) { Sheet.PutBack(); ShowMessage(CharacterSheetUI.OutOfReach); return; }
            Say(ChatKind.Loot, $"You destroy {DroppedThing.NameOf(gone)}.");
            Sheet.Removed();
        }, () => Sheet.PutBack());
    }

    /// <summary>The player reaches for something that another player, or they themselves, put down.</summary>
    private bool TakeDropped(GroundThing shown)
    {
        int number = _droppedShown.FirstOrDefault(s => s.Value == shown).Key;
        if (!_dropped.TryGetValue(number, out var thing)) return false;
        _reachedFor = thing.At;
        if (IsShared) { TellPlace(); Online?.Tell(Msg.TakeDropped, w => w.Write(number)); return true; }
        if (thing.Copper == 0 && HasTwinOf(thing.What)) { ShowMessage(CannotCarry); return true; }
        Unlay(number);
        if (thing.Copper > 0) Take(thing.Copper);
        else Take(thing.What);
        return true;
    }

    private bool HasTwinOf(InventoryItem what) => what.Contents().Prepend(what).Any(i => Character.Inventory.Refuses(i.Id));

    private void Take(InventoryItem what)
    {
        Say(ChatKind.Loot, $"You pick up {DroppedThing.NameOf(what)}.");
        LiftUp(what);
    }

    private void Take(int copper)
    {
        copper = Math.Min(copper, int.MaxValue - Combat.CoinsCopper);
        Say(ChatKind.Loot, $"You pick up {Currency.Format(copper)}.");
        Combat.AddCoins(copper);
        if (!Sheet.IsCarrying && copper > 0) Sheet.CarryCoins(copper);
        else Sheet.UpdateBag();
        Weigh();
        WorldChanged?.Invoke();
    }

    /// <summary>Something from the ground comes up on the pointer. When that has something already, it goes into the bags.</summary>
    private void LiftUp(InventoryItem what)
    {
        if (Sheet.IsCarrying || Keyring.IsKey(what.Id) || !Character.Inventory.Lift(what)) Character.Inventory.Receive(what);
        Sheet.UpdateBag();
        Journal.Refresh();
        WorldChanged?.Invoke();
    }

    // ------------------------------------------------------------------------------------------------ what lies here

    private int Lay(DroppedThing thing)
    {
        Show(++_droppedNumber, thing);
        Ear?.Dropped(_droppedNumber, thing);
        return _droppedNumber;
    }

    private void Show(int number, DroppedThing thing)
    {
        Changed = true;
        Hide(number);
        _dropped[number] = thing;
        if (IsServer) return;
        // The same bag for everything, and no word about what it holds.
        var shown = _droppedShown[number] = new GroundThing();
        _ground.Show(shown, "", thing.At, Actors?.HeldModel(DroppedItems.NoModel));
    }

    private void Hide(int number)
    {
        Changed |= _dropped.Remove(number);
        if (_droppedShown.Remove(number, out var shown)) { shown.Taken = true; _ground.Hide(shown); }
    }

    private void Unlay(int number)
    {
        Hide(number);
        Ear?.Undropped(number);
    }

    private void ForgetDropped()
    {
        foreach (int number in _dropped.Keys.ToList()) Hide(number);
    }

    private void TickDropped(float dt)
    {
        if (IsShared || (_droppedCheck -= dt) > 0) return;
        _droppedCheck = 1;
        long now = DroppedThing.Now;
        foreach (var (number, thing) in _dropped.ToList()) if (thing.UntilMs <= now) Unlay(number);
    }

    private List<DroppedThing>? CaptureDropped() => IsShared || Online != null || _dropped.Count == 0 ? null : _dropped.OrderBy(d => d.Key).Select(d => d.Value).ToList();

    private void RestoreDropped(List<DroppedThing>? saved)
    {
        foreach (var thing in saved ?? [])
            if (thing.UntilMs > DroppedThing.Now && float.IsFinite(thing.X + thing.Y + thing.Z) && (thing.Copper > 0 ? new() : Inventory.Sound(thing.What)) is { } what) { thing.What = what; Lay(thing); }
    }

    // ------------------------------------------------------------------------------------------------ over the server

    /// <summary>On the server: a player puts something down. What cannot lie here goes back to them.</summary>
    internal void LayServed(ushort id, Vector3 at, InventoryItem? what, int copper)
    {
        if (!_fighters.TryGetValue(id, out var fighter) || what == null && copper <= 0) return;
        if (_dropped.Count >= DroppedThing.Most || Inventory.HoldsFilled(what)) { Ear?.HandDropped(id, what, copper); return; }
        Vector3 off = at - fighter.At;
        // Only somebody who floats high up lets things fall far.
        bool near = new Vector2(off.X, off.Z).Length() <= ServedReach && off.Y is <= ServedReach and >= -FallMeters - ServedReach;
        Lay(DroppedThing.Fresh(what, copper, near ? at : fighter.At));
    }

    internal void TakeServed(ushort id, int number)
    {
        if (!_fighters.TryGetValue(id, out var fighter) || !_dropped.TryGetValue(number, out var thing) || fighter.At.DistanceTo(thing.At) > ServedReach) return;
        Unlay(number);
        Ear?.HandDropped(id, thing.What, thing.Copper);
    }

    /// <summary>An item, or else coins.</summary>
    /// <param name="bound">Only for what the server says that somebody has won in a raid: it may be No Drop. Nothing else may.</param>
    internal static (InventoryItem? What, int Copper) ReadDropped(BinaryReader r, bool bound = false)
    {
        int copper = Math.Max(0, r.ReadInt32());
        string text = r.ReadText(Wire.MaxThings);
        return copper > 0 ? (null, copper) : (ReadDropped(text, bound), 0);
    }

    internal static InventoryItem? ReadDropped(string text, bool bound = false)
    {
        try { return Inventory.Sound(JsonSerializer.Deserialize<InventoryItem>(text), bound: bound); }
        catch (JsonException) { return null; }
    }

    internal static void WriteDropped(BinaryWriter w, InventoryItem? what, int copper)
    {
        w.Write(copper);
        w.WriteText(copper > 0 ? "" : JsonSerializer.Serialize(what, DroppedFormat));
    }
    private static void WriteAt(BinaryWriter w, Vector3 at) { w.Write(at.X); w.Write(at.Y); w.Write(at.Z); }

    internal static void WriteDropped(BinaryWriter w, IReadOnlyCollection<KeyValuePair<int, DroppedThing>> things)
    {
        w.Write((ushort)things.Count);
        foreach (var (number, thing) in things) { w.Write(number); WriteAt(w, thing.At); }
    }

    private void HearDropped(BinaryReader r)
    {
        switch ((DropNews)r.ReadByte())
        {
            case DropNews.Lies:
                for (int n = r.ReadUInt16(); n > 0; n--)
                {
                    int number = r.ReadInt32();
                    Show(number, new DroppedThing { X = r.ReadFinite(), Y = r.ReadFinite(), Z = r.ReadFinite() });
                }
                break;
            case DropNews.Gone: Hide(r.ReadInt32()); break;
            case DropNews.Yours:
                var (yours, coins) = ReadDropped(r);
                if (coins > 0) Take(coins);
                if (yours is not { } mine) break;
                // Only now does this game know what it is. What the player cannot carry goes back to where it lay.
                var spot = _reachedFor is { } reached && reached.DistanceTo(_world.Player!.GlobalPosition) < ServedReach ? reached : DropPlace();
                if (HasTwinOf(mine) && spot is { } at && _dropped.Count < DroppedThing.Most && PutDown(mine, 0, at)) ShowMessage(CannotCarry);
                else Take(mine);
                break;
            case DropNews.Won:
                if (ReadDropped(r, bound: true).What is not { } won) break;
                // It is paid for. A second one of a kind that they can only have once lies before their feet. What is No Drop would be lost there.
                if (HasTwinOf(won) && ItemDatabase.Get(won.Id)?.IsNoDrop != true && DropPlace() is { } feet && _dropped.Count < DroppedThing.Most && PutDown(won, 0, feet)) { ShowMessage(CannotCarry); break; }
                Say(ChatKind.Loot, $"You receive {DroppedThing.NameOf(won)}.");
                Character.Inventory.Receive(won);
                Sheet.UpdateBag();
                Journal.Refresh();
                Weigh();
                WorldChanged?.Invoke();
                break;
        }
    }
}

/// <summary>What the server says about things that players put down.</summary>
internal enum DropNews : byte
{
    Lies, Gone, Yours,
    /// <summary>The player has won something in their raid. It goes into the bags, not to the pointer.</summary>
    Won,
}
