using CampCheck.Net;

namespace CampCheck.Game.Content;

/// <summary>Where a small boat is, in the world's metres, and who steers it.</summary>
/// <param name="Boat">Its place in the zone's list, <see cref="Sailings.SmallBoats"/>.</param>
/// <param name="Rower">The player who steers it, or 0.</param>
/// <param name="Home">It lies where it belongs. Every game works out that place itself.</param>
internal readonly record struct RowedBoat(byte Boat, ushort Rower, bool Home, float X = 0, float Z = 0, float Yaw = 0, float Speed = 0);

internal enum RowDeed : byte { Take, Drive, LetGo }

/// <summary>
/// The small boats of a zone and who steers them. The server keeps one for each shared zone, and a private world has its own.
/// The game of whoever steers says where the boat is. docs/reference/boats.md.
/// </summary>
internal sealed class RowBook
{
    /// <summary>A boat that nobody has been in for so long goes back to its place.</summary>
    internal const float HomeSeconds = 600;

    private sealed class Entry
    {
        internal RowedBoat Now;
        internal float Left;
    }

    private readonly Dictionary<byte, Entry> _boats = new();

    /// <summary>A boat has moved or has another rower. With the player who knows it already, or 0.</summary>
    internal event Action<byte, ushort>? Changed;

    internal RowedBoat At(byte boat) => _boats.TryGetValue(boat, out var entry) ? entry.Now : new RowedBoat(boat, 0, true);
    internal IEnumerable<RowedBoat> Away => _boats.Values.Select(b => b.Now);

    /// <summary>False when somebody else steers that boat.</summary>
    /// <param name="to">Where the boat is in the game of that player.</param>
    internal bool Do(ushort who, RowDeed what, RowedBoat to)
    {
        var known = _boats.GetValueOrDefault(to.Boat);
        ushort rower = known?.Now.Rower ?? 0;
        if (what == RowDeed.Take)
        {
            if (rower != 0 && rower != who) return false;
            if (_boats.Values.Any(b => b.Now.Rower == who && b != known)) LetGo(who);
            if (known == null) _boats[to.Boat] = known = new Entry { Now = to with { Home = false, Speed = 0 } };
            known.Now = known.Now with { Rower = who };
            Changed?.Invoke(to.Boat, 0);
            return true;
        }
        if (known == null || rower != who) return false;
        known.Left = 0;
        known.Now = to with { Home = false, Rower = what == RowDeed.LetGo ? (ushort)0 : who, Speed = what == RowDeed.LetGo ? 0 : to.Speed };
        Changed?.Invoke(to.Boat, who);
        return true;
    }

    /// <summary>They are gone. The boat stays where it was last.</summary>
    internal void LetGo(ushort who)
    {
        foreach (var boat in _boats.Values.Where(b => b.Now.Rower == who).ToList())
        {
            boat.Now = boat.Now with { Rower = 0, Speed = 0 };
            boat.Left = 0;
            Changed?.Invoke(boat.Now.Boat, who);
        }
    }

    /// <param name="manned">Whether anybody is in that boat.</param>
    internal void Tick(float dt, Func<byte, bool> manned)
    {
        List<byte>? home = null;
        foreach (var (number, boat) in _boats)
        {
            if (boat.Now.Rower != 0 || manned(number)) { boat.Left = 0; continue; }
            boat.Left += dt;
            if (boat.Left >= HomeSeconds) (home ??= []).Add(number);
        }
        if (home == null) return;
        foreach (byte number in home)
        {
            _boats.Remove(number);
            Changed?.Invoke(number, 0);
        }
    }

    // ------------------------------------------------------------------------------------------------ messages

    /// <param name="all">Boats that are not among them are at home.</param>
    internal static void Write(BinaryWriter w, bool all, IReadOnlyCollection<RowedBoat> boats)
    {
        w.Write(all);
        w.Write((byte)boats.Count);
        foreach (var b in boats) Write(w, b);
    }

    internal static (bool All, RowedBoat[] Boats) Read(BinaryReader r)
    {
        bool all = r.ReadBoolean();
        var boats = new RowedBoat[r.ReadByte()];
        for (int i = 0; i < boats.Length; i++) boats[i] = ReadOne(r);
        return (all, boats);
    }

    internal static void WriteDeed(BinaryWriter w, RowDeed what, RowedBoat boat) { w.Write((byte)what); Write(w, boat); }
    internal static (RowDeed What, RowedBoat Boat) ReadDeed(BinaryReader r) => ((RowDeed)r.ReadByte(), ReadOne(r));

    private static void Write(BinaryWriter w, RowedBoat b)
    {
        w.Write(b.Boat); w.Write(b.Rower); w.Write(b.Home);
        if (b.Home) return;
        w.Write(b.X); w.Write(b.Z); w.Write(b.Yaw); w.Write(b.Speed);
    }

    private static RowedBoat ReadOne(BinaryReader r)
    {
        var b = new RowedBoat(r.ReadByte(), r.ReadUInt16(), r.ReadBoolean());
        return b.Home ? b : b with { X = r.ReadFinite(), Z = r.ReadFinite(), Yaw = r.ReadFinite(), Speed = r.ReadFinite() };
    }
}
