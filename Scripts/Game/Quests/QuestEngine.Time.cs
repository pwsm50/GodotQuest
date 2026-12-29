using CampCheck.Game.Content;
using MoonSharp.Interpreter;

namespace CampCheck.Game.Quests;

// The Plane of Time. EverQuest ran its two halves at once: a keeper in the first (219053) counts who goes through the dials, and one in
// the second (223077) leads the raid through six phases. They talk to each other all the time. Here only the half with players in it
// runs, so the first keeper works in the second half too. A dial puts the player there, and their request follows them.
internal sealed partial class QuestEngine
{
    internal const int DialKeeper = 219053, PhaseKeeper = 223077;
    private const string FirstHalf = "potimea", SecondHalf = "potimeb", Request = "time_request", Kills = "time_kills_";
    private const int SecondHalfId = 223, StepsThrough = 3, Orders = 9;
    /// <summary>Everyone counts as one raid, whoever leads it.</summary>
    private const int Raid = 1;
    /// <summary>The graveyard, where the scripts let anybody stand.</summary>
    private static readonly EqPlace Graveyard = new(851, -141, 396, 0);

    private readonly SpawnedNpc? _keeper;
    private bool _timeBegun;

    private static SpawnedNpc? MakeKeeper()
        => ZonePopulation.LoadQuests(FirstHalf)?.Types.GetValueOrDefault(DialKeeper) is { } kind ? new SpawnedNpc { Def = new NpcDef { Id = "time_dials" }.As(kind, kind.Level) } : null;

    /// <summary>Someone clicked a dial. True when that is dealt with.</summary>
    private bool AtTheDials(int type, int signal, string request)
    {
        if (World.Zone != FirstHalf || type != DialKeeper || signal != StepsThrough) return false;
        World.Memory.Set(Request, request, 0, 0, 0);
        World.Move(SecondHalfId, Graveyard);
        return true;
    }

    // ---- the five trials
    private const int TrialWon = 5;
    private readonly HashSet<int> _won = [];
    /// <summary>The numbers of the walls that shut the five trials: earth, air, the undead, water and fire.</summary>
    private static readonly int[] Walls = [42, 46, 29, 25, 5];

    private void HearTrial(int type, int signal, string what)
    {
        if (_keeper != null && type == PhaseKeeper && signal == TrialWon && int.TryParse(what, out int trial)) _won.Add(trial);
    }

    /// <summary>
    /// EverQuest sent five teams into the trials at once, and whoever had won waited for the others. A smaller party can go on to the
    /// next one through the wall of a trial that is won.
    /// </summary>
    private bool NextTrial(int door)
    {
        int here = Array.FindIndex(Walls, first => door >= first && door < first + 4) + 1;
        if (_keeper == null || here == 0 || !_won.Contains(here) || _won.Count >= Walls.Length) return false;
        int next = Enumerable.Range(1, Walls.Length).First(t => !_won.Contains(t));
        World.Devote(_keeper);
        Signal(_keeper, DynValue.NewNumber(StepsThrough), DynValue.NewString($"{World.PlayerNumber};{next};{Raid};{Recall("time_instance") ?? "0"}"));
        return true;
    }

    /// <summary>A player who used a dial has arrived.</summary>
    private void ComeThroughDial()
    {
        if (_keeper == null || Recall(Request) is not { } request) return;
        World.Memory.Forget(Request, 0, 0);
        string[] parts = request.Split(';');
        if (parts.Length < 4) return;
        // The dial outside knows nothing of what this copy has noted.
        string instance = World.CopyName != "" ? Recall("time_instance") ?? "0" : parts[3];
        World.Devote(_keeper);
        Signal(_keeper, DynValue.NewNumber(StepsThrough), DynValue.NewString($"{parts[0]};{parts[1]};{Raid};{instance}"));
        if (_timeBegun) return;
        _timeBegun = true;
        // Whoever has won the five trials in the last hours goes on where they stopped, even if nobody stayed behind.
        _later.Add((World.Now + 5, () =>
        {
            if (Recall(Kills + instance, PhaseKeeper)?.StartsWith("11111", StringComparison.Ordinal) != true) return;
            foreach (var keeper in OfType(PhaseKeeper).ToList()) Signal(keeper, DynValue.NewNumber(Orders), DynValue.NewString("4"));
        }));
    }

    private const char CopyMark = '@';
    /// <summary>
    /// What the plane notes about who is dead, for up to 6.5 days. Each private copy has notes of its own. Otherwise the next copy would
    /// begin with the dead of the last one.
    /// </summary>
    private string Named(string name) => World.CopyName != "" && (name == "time_instance" || name.StartsWith(Kills, StringComparison.Ordinal) || name.StartsWith("time_timers_", StringComparison.Ordinal)) ? name + CopyMark + World.CopyName : name;
    private IEnumerable<(string Name, string Value)> Marks(int type)
        => World.Memory.For(type, World.ZoneId, World.Date).Where(m => m.Name.Contains(CopyMark) ? m.Name.EndsWith(CopyMark + World.CopyName, StringComparison.Ordinal) && World.CopyName != "" : Named(m.Name) == m.Name)
            .Select(m => (m.Name.Split(CopyMark)[0], m.Value));

    private string? Recall(string name, int type = 0)
        => Marks(type).Where(m => m.Name == name).Select(m => m.Value).FirstOrDefault();
}
