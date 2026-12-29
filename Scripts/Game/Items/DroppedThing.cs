namespace CampCheck.Game.Items;

/// <summary>Something that a player put on the ground, with all that is in it. Or coins, and then it is no item. docs/reference/ground-items.md</summary>
internal sealed class DroppedThing
{
    /// <summary>How long it lies there before it is gone.</summary>
    internal const int Minutes = 30;
    /// <summary>One zone holds no more than this.</summary>
    internal const int Most = 300;

    public InventoryItem What { get; set; } = new();
    public int Copper { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
    /// <summary>When it goes, by the clock, so that it also goes while nobody is there.</summary>
    public long UntilMs { get; set; }

    internal static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    internal Godot.Vector3 At => new(X, Y, Z);

    internal static DroppedThing Fresh(InventoryItem? what, int copper, Godot.Vector3 at) => new() { What = what ?? new(), Copper = copper, X = at.X, Y = at.Y, Z = at.Z, UntilMs = Now + Minutes * 60_000L };
    internal static string NameOf(InventoryItem what) => (what.Count > 1 ? what.Count + " " : "") + (ItemDatabase.Get(what.Id)?.Name ?? what.Id);
}
