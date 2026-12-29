using CampCheck.Game.Content;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using Godot;

namespace CampCheck.Net;

/// <summary>The corpse of a player, as the server knows it. What is on it stays with its owner.</summary>
internal sealed record Grave(string Id, string Zone, string Name, string Model, float Height, Vector3 At, float Yaw, bool CanRaise, string Gear = "", byte Face = 0)
{
    internal void Write(BinaryWriter w)
    {
        w.Write(Id); w.Write(Zone); w.Write(Name); w.Write(Model); w.Write(Height); w.Write(At.X); w.Write(At.Y); w.Write(At.Z); w.Write(Yaw); w.Write(CanRaise); w.Write(Gear); w.Write(Face);
    }

    internal static Grave Read(BinaryReader r)
        => new(r.ReadShort(), r.ReadShort(), r.ReadShort(), r.ReadShort(), r.ReadFinite(), new Vector3(r.ReadFinite(), r.ReadFinite(), r.ReadFinite()), r.ReadFinite(), r.ReadBoolean(),
            r.ReadShort(Player.WornGear.MostLetters), r.ReadByte());

    internal SharedBody Body => new() { Named = true, What = new Remains { Id = Id, Name = Name, Model = Model, Height = Height, X = At.X, Y = At.Y, Z = At.Z, Yaw = Yaw, Worn = Gear, Face = Face } };
}

// Corpses of players in every zone. They stay when their owner goes, until the server stops. Others can call the owner back
// to one, or drag it with the owner's leave. docs/reference/online.md.
internal sealed partial class GameServer
{
    private const float RaiseMeters = 45f, DragMeters = 35f;
    private const int MostGraves = 100;

    private readonly Dictionary<string, List<Grave>> _graves = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Who may drag somebody's corpses. It lasts until they log out.</summary>
    private readonly Dictionary<ushort, HashSet<string>> _leave = new();
    private readonly Dictionary<ushort, (string By, ushort Caster, string Corpse, string Spell, double Until)> _calls = new();

    private (string Owner, Grave Grave)? FindGrave(string id)
    {
        foreach (var (owner, all) in _graves) if (all.Find(g => g.Id == id) is { } grave) return (owner, grave);
        return null;
    }

    private Guest? Named(string name) => _guests.Values.FirstOrDefault(g => g.Playing && g.Look!.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    /// <summary>The corpses of others that lie in a zone.</summary>
    private List<SharedBody> GravesFor(ushort id, string zone)
        => _graves.Where(o => !o.Key.Equals(GuestOf(id)?.Look?.Name, StringComparison.OrdinalIgnoreCase)).SelectMany(o => o.Value).Where(g => g.Zone == zone).Select(g => g.Body).ToList();

    private void ShowGrave(string owner, string zone, Grave? now, string id)
    {
        foreach (var guest in _guests.Values.Where(g => g.Playing && g.Zone == zone && !g.Look!.Name.Equals(owner, StringComparison.OrdinalIgnoreCase)))
        {
            Send(guest, Msg.Bereft, w => w.Write(id));
            if (now != null) Send(guest, Msg.Bodies, w => { w.Write((ushort)1); now.Body.Write(w); });
        }
    }

    private void HandleGrave(Guest guest, Msg kind, BinaryReader r)
    {
        if (guest.Look == null) return;
        switch (kind)
        {
            case Msg.Graves:
                int count = r.ReadByte();
                if (count > MostGraves) throw new InvalidDataException("Nobody has died that often.");
                var now = Enumerable.Range(0, count).Select(_ => Grave.Read(r)).Select(g => g with { Name = guest.Look.Name + "'s corpse" }).ToList();
                var before = _graves.GetValueOrDefault(guest.Look.Name) ?? [];
                _graves[guest.Look.Name] = now;
                foreach (string gone in now.Select(g => g.Zone).Where(z => ZoneCopy.Is(z) && WhyNotCopy(guest, guest.Character, z) != null).Distinct()) SayGone(guest, gone, "");
                foreach (var old in before) if (now.Find(g => g.Id == old.Id) is not { } same || same.Zone != old.Zone) ShowGrave(guest.Look.Name, old.Zone, null, old.Id);
                foreach (var grave in now)
                    if (before.Find(g => g.Id == grave.Id) is not { } known || known with { CanRaise = grave.CanRaise } != grave) ShowGrave(guest.Look.Name, grave.Zone, grave, grave.Id);
                break;
            case Msg.RaiseAsk: Call(guest, r.ReadShort(), r.ReadShort(100)); break;
            case Msg.RaiseAnswer:
                bool comes = r.ReadBoolean();
                if (!_calls.Remove(guest.Id, out var call)) break;
                if (GuestOf(call.Caster) is { } caster) Tell([caster], comes ? $"{guest.Look.Name} returns to their corpse." : $"{guest.Look.Name} does not want to be resurrected.");
                break;
            case Msg.DragGrave: Drag(guest, r.ReadShort(), r.ReadBoolean()); break;
            case Msg.Consent:
                string name = r.ReadShort();
                if (Named(name) is not { } friend || friend == guest) { Tell([guest], $"{name} is not online."); break; }
                if (!_leave.TryGetValue(guest.Id, out var may)) _leave[guest.Id] = may = new(StringComparer.OrdinalIgnoreCase);
                may.Add(friend.Look!.Name);
                Tell([guest], $"{friend.Look.Name} may drag your corpses.");
                Tell([friend], $"You may drag {guest.Look.Name}'s corpses. Stand near one and type /corpse.");
                break;
            default: throw new InvalidDataException("That is nothing one can do with a corpse.");
        }
    }

    private static float Off(Guest guest, Grave grave) => guest.Zone == grave.Zone && guest.Move is { } p ? new Vector3(p.X, p.Y, p.Z).DistanceTo(grave.At) : float.MaxValue;

    private void Call(Guest guest, string corpse, string spell)
    {
        if (FindGrave(corpse) is not { } found || Off(guest, found.Grave) > RaiseMeters || RaiseSpells.Get(spell) == null) return;
        string? problem = Named(found.Owner) is not { } dead ? $"{found.Owner} is not online."
            : !found.Grave.CanRaise ? "That corpse can no longer be resurrected."
            : _calls.ContainsKey(dead.Id) ? $"{found.Owner} is already being called back." : null;
        if (problem != null) { Tell([guest], problem); return; }
        var owner = Named(found.Owner)!;
        _calls[owner.Id] = (guest.Look!.Name, guest.Id, corpse, spell, Now + OfferSeconds);
        Tell([guest], $"You call {found.Owner} back to their corpse.");
        OfferRaise(owner);
    }

    private void OfferRaise(Guest to)
    {
        if (_calls.TryGetValue(to.Id, out var call)) Send(to, Msg.RaiseOffer, w => { w.Write(call.By); w.Write(call.Corpse); w.Write(call.Spell); });
    }

    private void SweepCalls()
    {
        foreach (ushort id in _calls.Where(c => c.Value.Until < Now).Select(c => c.Key).ToList())
        {
            _calls.Remove(id);
            if (GuestOf(id) is { } guest) Send(guest, Msg.RaiseOffer, w => { w.Write(""); w.Write(""); w.Write(""); });
        }
    }

    /// <param name="summon">By a spell, from anywhere in the zone.</param>
    private void Drag(Guest guest, string corpse, bool summon)
    {
        if (FindGrave(corpse) is not { } found || guest.Move is not { } at || Off(guest, found.Grave) > (summon ? 1e6f : DragMeters)) return;
        if (Named(found.Owner) is not { } owner) { Tell([guest], $"{found.Owner} is not online."); return; }
        if (!AlliesOf(owner.Id).Contains(guest.Id) && _leave.GetValueOrDefault(owner.Id)?.Contains(guest.Look!.Name) != true)
        {
            Tell([guest], $"{found.Owner} has to be in your group or type /consent {guest.Look!.Name} first.");
            return;
        }
        // Their game keeps the corpse, and tells everybody where it is now.
        Send(owner, Msg.GraveMoved, w => { w.Write(corpse); w.Write(at.X); w.Write(at.Y); w.Write(at.Z); });
        Tell([owner], $"{guest.Look!.Name} {(summon ? "summons" : "drags")} your corpse.");
        Tell([guest], $"You {(summon ? "summon" : "drag")} {found.Owner}'s corpse to your feet.");
    }

    /// <summary>Whoever takes the name next has nothing to do with these corpses.</summary>
    private void ForgetGraves(string owner)
    {
        if (!_graves.Remove(owner, out var all)) return;
        foreach (var grave in all) ShowGrave(owner, grave.Zone, null, grave.Id);
    }

    private void ForgetCalls(ushort id)
    {
        _leave.Remove(id);
        _calls.Remove(id);
    }
}
