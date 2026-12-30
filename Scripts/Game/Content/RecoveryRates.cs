using System.Text.Json;
using Godot;

namespace CampCheck.Game.Content;

/// <summary>
/// How fast players and test players get health and mana back by themselves, in percent of EverQuest's pace, in a fight and out of it, and
/// how much experience everything gives, in percent of <see cref="Combat.Experience"/>, and how long the dead take to come back. The
/// host of a server decides for everyone there, and the player for the private world of this computer. Items, spells and songs that
/// restore something are not part of it. docs/reference/combat-movement.md.
/// </summary>
internal sealed record RecoveryRates(int Health = RecoveryRates.Least, int Mana = RecoveryRates.Least, int HealthFighting = RecoveryRates.Least, int ManaFighting = RecoveryRates.Least, int Experience = 100,
    int Respawn = 100, int RespawnNamed = 100)
{
    internal const int Least = 100, Most = 10_000, LeastExperience = 10, LeastRespawn = 5, MostRespawn = 1000;

    private static volatile RecoveryRates _current = new();

    /// <summary>What counts in the world this program plays in or serves.</summary>
    internal static RecoveryRates Current => _current;
    internal static event Action? Changed;

    internal static bool IsRate(int index, int percent) => percent >= LeastOf(index) && percent <= MostOf(index);
    internal static int LeastOf(int index) => index switch { ExperienceIndex => LeastExperience, > ExperienceIndex => LeastRespawn, _ => Least };
    internal static int MostOf(int index) => index > ExperienceIndex ? MostRespawn : Most;

    // A save or a quest from just before a change still counts by the rate of then.
    private const long LatelyMs = 10 * 60_000;
    private static int _experienceBefore;
    private static long _changedAt;
    /// <summary>The higher of the present rate and the one until a few minutes ago. For the server's count of what a player can have learned.</summary>
    internal static int ExperienceLately => _changedAt != 0 && System.Environment.TickCount64 - _changedAt < LatelyMs ? Math.Max(_experienceBefore, _current.Experience) : _current.Experience;

    internal static void Set(RecoveryRates rates)
    {
        rates = rates.Clean();
        if (rates == _current) return;
        if (rates.Experience != _current.Experience) (_experienceBefore, _changedAt) = (ExperienceLately, System.Environment.TickCount64);
        _current = rates;
        Changed?.Invoke();
    }

    internal RecoveryRates Clean() => new(Math.Clamp(Health, Least, Most), Math.Clamp(Mana, Least, Most), Math.Clamp(HealthFighting, Least, Most), Math.Clamp(ManaFighting, Least, Most),
        Math.Clamp(Experience, LeastExperience, Most), Math.Clamp(Respawn, LeastRespawn, MostRespawn), Math.Clamp(RespawnNamed, LeastRespawn, MostRespawn));

    internal string DescribeRespawn() => $"Normal creatures take {Respawn}% of the usual time, named creatures {RespawnNamed}%.";
    internal string Describe() => $"Out of combat: health regen {Health}%, mana regen {Mana}%. In combat: health regen {HealthFighting}%, mana regen {ManaFighting}%.";

    internal const int ExperienceIndex = 4, RespawnIndex = 5;
    /// <summary>The names of all, in the order of <see cref="At"/>.</summary>
    internal static readonly string[] Names = ["Health regen out of combat", "Mana regen out of combat", "Health regen in combat", "Mana regen in combat", "Experience", "Normal creatures", "Named creatures"];

    internal int At(int index) => index switch { 0 => Health, 1 => Mana, 2 => HealthFighting, 3 => ManaFighting, 4 => Experience, 5 => Respawn, _ => RespawnNamed };

    internal RecoveryRates With(int index, int percent) => index switch
    {
        0 => this with { Health = percent }, 1 => this with { Mana = percent }, 2 => this with { HealthFighting = percent }, 3 => this with { ManaFighting = percent },
        4 => this with { Experience = percent }, 5 => this with { Respawn = percent }, _ => this with { RespawnNamed = percent },
    };

    internal void Write(BinaryWriter w)
    {
        for (int i = 0; i < Names.Length; i++) w.Write((ushort)At(i));
    }

    internal static RecoveryRates Read(BinaryReader r) => new RecoveryRates(r.ReadUInt16(), r.ReadUInt16(), r.ReadUInt16(), r.ReadUInt16(), r.ReadUInt16(), r.ReadUInt16(), r.ReadUInt16()).Clean();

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
