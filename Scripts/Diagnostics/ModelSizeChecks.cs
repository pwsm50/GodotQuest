using CampCheck.Game.Characters;
using CampCheck.Game.Content;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>Creature and player sizes. CAMP_CHECK_SIZES=zone,zone also takes pictures when a display is present.</summary>
internal static class ModelSizeChecks
{
    // Every zone model drawn from the player's race folder or the creature list. "ivm" is the invisible man, "ana" a pet with no model.
    private static readonly HashSet<string> NoShape = new() { "ivm", "ana", "" };

    internal static List<string> Rules()
    {
        var errors = new List<string>();
        void Near(string what, float value, float want) { if (MathF.Abs(value - want) > want * .02f) errors.Add($"{what} is {value:0.00} m, not {want:0.00} m"); }
        Near("Human", EqModelSizes.Height("hum", 6), 2.45f);
        Near("Wood Elf", EqModelSizes.Height("elm", 5), 2.05f);
        Near("Lord Nagafen", EqModelSizes.Height("dra", 6), 11.03f);
        Near("Lord Nagafen's length", EqModelSizes.Length("dra", 6), 24.3f);
        Near("Hill giant", EqModelSizes.Height("gia", 24), 9.88f);
        if (EqModelSizes.Height("dra", 6) != EqModelSizes.Height("dra", 30)) errors.Add("A dragon's listed size changes its model.");
        if (EqModelSizes.Length("rat", 2) is < .5f or > 1f) errors.Add("Rat length " + EqModelSizes.Length("rat", 2));
        foreach (string code in new[] { "woe", "wof", "wol" })
            if (EqModelSizes.HoverOrigin(code, EqModelSizes.Lowest(code)) != null) errors.Add($"The wolf {code} floats above the ground.");
        foreach (string code in new[] { "bat", "wil", "gar", "faf" })
            if (EqModelSizes.HoverOrigin(code, EqModelSizes.Lowest(code)) == null) errors.Add($"The flyer {code} stands on the ground.");
        foreach (RaceId race in Enum.GetValues<RaceId>())
        {
            RaceDef def = ClassicCharacterData.GetRace(race);
            foreach (GenderId gender in new[] { GenderId.Male, GenderId.Female })
            {
                string code = def.ModelCode(gender);
                float tall = EqModelSizes.Height(code, def.HeightFeet) / def.HeightMeters;
                if (!EqModelSizes.IsMeasured(code) || tall is < .8f or > 1.1f) errors.Add($"{def.Name} {gender} stands at {tall:P0} of the race's height");
            }
        }
        foreach (var group in ClassicZoneContentDatabase.Zones.Values.SelectMany(z => z.Npcs)
                     .SelectMany(n => n.Choices?.Select(c => c.Model) ?? [n.ModelCode]).GroupBy(c => c))
            if (!NoShape.Contains(group.Key) && !EqModelSizes.IsMeasured(group.Key)) errors.Add($"No measured shape for {group.Key} ({group.Count()} creatures)");
        return errors;
    }

    /// <summary>Every body in the zone against the size table, and against the ground it stands on.</summary>
    internal static List<string> Zone(GameplaySession game)
    {
        var errors = new List<string>();
        foreach (var kind in game.Content.Npcs.GroupBy(n => (n.Def.ModelCode, n.Def.HeightFeet)))
        {
            var npc = kind.First();
            if (game.Actors.PortraitModel(npc.Id) is not { } body || NoShape.Contains(kind.Key.ModelCode)) continue;
            string code = Path.GetFileNameWithoutExtension(body.SourcePath).ToLowerInvariant();
            float drawn = (body.IdleBounds ?? body.RestBounds).Size.Y * EqModelSizes.Scale(code, kind.Key.HeightFeet);
            float want = EqModelSizes.Height(kind.Key.ModelCode, kind.Key.HeightFeet);
            // The table holds the first idle frame of the same model, so the two agree. Another head may be taller.
            if (MathF.Abs(drawn - want) > want * (code.Contains('_') ? .15f : .06f) + .02f) errors.Add($"{npc.Name} ({kind.Key.ModelCode}) is drawn {drawn:0.00} m tall, not {want:0.00} m");
            float top = game.Actors.GetActorHeight(npc.Id), low = top - drawn;
            float slack = .1f * EqModelSizes.Scale(code, kind.Key.HeightFeet) + .02f;
            if (low < -.06f || low > slack && EqModelSizes.HoverOrigin(code, (body.IdleBounds ?? body.RestBounds).Position.Y) == null)
                errors.Add($"{npc.Name} ({kind.Key.ModelCode}) stands {low:0.00} m off the ground");
        }
        return errors;
    }
}
