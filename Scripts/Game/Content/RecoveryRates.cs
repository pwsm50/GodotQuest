using System.Text.Json;
using Godot;

namespace CampCheck.Game.Content;

/// <summary>
/// How fast players and test players get health and mana back by themselves, in percent of EverQuest's pace, in a fight and out of it. The
/// host of a server decides for everyone there, and the player for the private world of this computer. Items, spells and songs that
/// restore something are not part of it. docs/reference/combat-movement.md.
/// </summary>
internal sealed record RecoveryRates(int Health = RecoveryRates.Least, int Mana = RecoveryRates.Least, int HealthFighting = RecoveryRates.Least, int ManaFighting = RecoveryRates.Least)
{
    internal const int Least = 100, Most = 10_000;

    private static volatile RecoveryRates _current = new();

    /// <summary>What counts in the world this program plays in or serves.</summary>
    internal static RecoveryRates Current => _current;
    internal static event Action? Changed;

    internal static bool IsRate(int percent) => percent is >= Least and <= Most;

    internal static void Set(RecoveryRates rates)
    {
        rates = rates.Clean();
        if (rates == _current) return;
        _current = rates;
        Changed?.Invoke();
    }

    internal RecoveryRates Clean() => new(Math.Clamp(Health, Least, Most), Math.Clamp(Mana, Least, Most), Math.Clamp(HealthFighting, Least, Most), Math.Clamp(ManaFighting, Least, Most));

    internal string Describe() => $"Out of combat: health regen {Health}%, mana regen {Mana}%. In combat: health regen {HealthFighting}%, mana regen {ManaFighting}%.";

    /// <summary>The names of the four, in the order of <see cref="At"/>.</summary>
    internal static readonly string[] Names = ["Health regen out of combat", "Mana regen out of combat", "Health regen in combat", "Mana regen in combat"];

    internal int At(int index) => index switch { 0 => Health, 1 => Mana, 2 => HealthFighting, _ => ManaFighting };

    internal RecoveryRates With(int index, int percent) => index switch
    {
        0 => this with { Health = percent }, 1 => this with { Mana = percent }, 2 => this with { HealthFighting = percent }, _ => this with { ManaFighting = percent },
    };

    internal void Write(BinaryWriter w)
    {
        for (int i = 0; i < Names.Length; i++) w.Write((ushort)At(i));
    }

    internal static RecoveryRates Read(BinaryReader r) => new RecoveryRates(r.ReadUInt16(), r.ReadUInt16(), r.ReadUInt16(), r.ReadUInt16()).Clean();

    // ------------------------------------------------------------------------------------------------ the private world

    private static string Folder => CharacterSave.TestFolder ?? UserFolder.Root;

    /// <summary>What the player chose for the private world of this computer.</summary>
    internal static RecoveryRates Private
    {
        get
        {
            string path = Path.Combine(Folder, "recovery.json");
            try { return File.Exists(path) ? JsonSerializer.Deserialize<RecoveryRates>(File.ReadAllText(path), Fields)?.Clean() ?? new() : new(); }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            {
                GD.PushWarning("The recovery rates could not be read: " + ex.Message);
                return new();
            }
        }
        set => WorldSave.Store(Folder, "recovery", JsonSerializer.Serialize(value.Clean(), Fields));
    }

    private static readonly JsonSerializerOptions Fields = new() { WriteIndented = true };
}
