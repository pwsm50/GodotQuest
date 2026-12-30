using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Shared;

namespace CampCheck.Game;

public sealed partial class CharacterSave
{
    /// <summary>
    /// A character from before two zones were joined (JoinedZones) stands at the same spot of the joined one, and so does all that
    /// belongs to them. What the old zones had saved of their creatures is not taken over.
    /// </summary>
    private void LeaveOldZones()
    {
        const float unit = .3048f;
        if (JoinedZones.Around(Zone) is { } here)
        {
            if (Location.Length == 4) (Location[0], Location[1], Location[2]) = (Location[0] - here.Part.ShiftY * unit, Location[1] + here.Part.ShiftZ * unit, Location[2] + here.Part.ShiftX * unit);
            Zone = here.Zone.Code;
        }
        if (QuestRecord?.Bind is { } bind) QuestRecord.Bind = bind.Now();
        foreach (var corpse in Corpses ?? [])
            if (JoinedZones.Around(corpse.Zone) is { } grave)
                (corpse.Zone, corpse.X, corpse.Y, corpse.Z) = (grave.Zone.Code, corpse.X - grave.Part.ShiftY * unit, corpse.Y + grave.Part.ShiftZ * unit, corpse.Z + grave.Part.ShiftX * unit);
        foreach (string old in ZoneLoot?.Keys.Where(z => JoinedZones.Around(z) != null).ToList() ?? [])
        {
            var (zone, part) = JoinedZones.Around(old)!.Value;
            ZoneLoot!.Remove(old, out var left);
            foreach (var body in left ?? []) (body.X, body.Y, body.Z) = (body.X - part.ShiftY * unit, body.Y + part.ShiftZ * unit, body.Z + part.ShiftX * unit);
            ZoneLoot[zone.Code] = [.. ZoneLoot.GetValueOrDefault(zone.Code) ?? [], .. left ?? []];
        }
        foreach (var note in QuestRecord?.Notes ?? [])
            if (note.Id.IndexOf('|') is > 0 and var end && JoinedZones.Around(note.Id[..end]) is { } from)
                (note.Id, note.ZoneName) = (from.Zone.Code + note.Id[end..], from.Zone.Name);
        if (QuestRecord != null)
            for (int i = 0; i < QuestRecord.Tracked.Count; i++)
                if (QuestRecord.Tracked[i].IndexOf('|') is > 0 and var at && JoinedZones.Around(QuestRecord.Tracked[i][..at]) is { } to) QuestRecord.Tracked[i] = to.Zone.Code + QuestRecord.Tracked[i][at..];
    }
}
