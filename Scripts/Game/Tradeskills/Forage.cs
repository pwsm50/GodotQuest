using System.Text.Json;

namespace CampCheck.Game.Tradeskills;

public record FindRow(int Id,int Item,int Skill,int Weight,int Min,int Max,string Required,string Disabled);
public enum FindOutcome { Found, Empty, LostBait, Junk, BrokenPole }
public record FindResult(FindOutcome Outcome, int? Item = null);

public record Forage(Dictionary<string,FindRow[]> Plants, Dictionary<string,FindRow[]> Fish)
{
    public static Forage Load(string path="Scripts/Game/Content/Forage.json") =>
        Parse(File.ReadAllText(path));

    public static Forage Parse(string text) => JsonSerializer.Deserialize<Forage>(text) ?? throw new InvalidDataException("Forage.json");

    public IEnumerable<FindRow> Eligible(string zone,int skill,bool fishing,int expansion=0,IReadOnlySet<string>? flags=null)
        => (fishing ? Fish : Plants).GetValueOrDefault(zone.ToLowerInvariant(),[])
            .Where(r => r.Item > 0 && r.Skill <= skill && r.Min <= expansion && (r.Max < 0 || expansion <= r.Max)
                && (r.Required.Length == 0 || flags?.Contains(r.Required) == true)
                && (r.Disabled.Length == 0 || flags?.Contains(r.Disabled) != true));

    public FindResult Gather(string zone,int skill,Random random,int expansion=0,IReadOnlySet<string>? flags=null)
    {
        if (random.Next(200) >= skill) return new(FindOutcome.Empty);
        var pool = Eligible(zone,skill,false,expansion,flags).Where(x=>x.Weight>0).ToArray();
        int total = pool.Sum(x=>x.Weight);
        if (total == 0) return new(FindOutcome.Empty);
        int roll = random.Next(total);
        foreach (var r in pool)
            if ((roll -= r.Weight) < 0) return new(FindOutcome.Found,r.Item);
        throw new InvalidDataException("Invalid forage weights");
    }

    internal static readonly int[] Common = [13019,13076,7007,1038];

    public FindResult Cast(string zone,int skill,Random random,int expansion=0,IReadOnlySet<string>? flags=null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(skill);
        int factor = skill + random.Next(20,51);
        int roll = random.Next(1,261);
        if (roll <= factor)
        {
            // TAKP gives the four universal catches the same weight as each zone result.
            var choices = Common.Concat(Eligible(zone,skill,true,expansion,flags)
                .Select(r=>r.Item).Where(item=>!Common.Contains(item))).ToArray();
            return new(FindOutcome.Found,choices[random.Next(choices.Length)]);
        }
        if (roll <= 235)
            return new(roll > 225 || roll-factor > 200 ? FindOutcome.LostBait : FindOutcome.Empty);
        return random.Next(1,101) switch
        {
            >98 => new(FindOutcome.BrokenPole),
            >80 => new(FindOutcome.Junk,13076),
            >70 => new(FindOutcome.Junk,7007),
            >60 => new(FindOutcome.Junk,1038),
            _ => new(FindOutcome.Empty)
        };
    }
}
