namespace CampCheck.Net;

// Coin shared among a group, and looks at somebody's equipment. The server only passes these on. docs/reference/social.md.
internal sealed partial class GameServer
{
    private void HandleSocial(Guest guest, Msg kind, BinaryReader r)
    {
        if (guest.Look == null) return;
        switch (kind)
        {
            case Msg.Split:
                int share = r.ReadInt32(), paid = r.ReadByte();
                if (share <= 0) throw new InvalidDataException("That is no share.");
                // Somebody may have left since. Their share goes back.
                var getting = _people.TryGetValue(guest.Id, out var me) && _parties.Of(me) is { } group
                    ? group.Members.Where(m => m != me).Select(m => GuestOf(IdOf(m))).OfType<Guest>().Where(g => g.Zone == guest.Zone).Take(paid).ToList() : [];
                foreach (var g in getting) Send(g, Msg.Split, w => { w.Write(guest.Look.Name); w.Write(share); });
                long back = (long)share * (paid - getting.Count);
                if (back is > 0 and <= int.MaxValue) Send(guest, Msg.Split, w => { w.Write(""); w.Write((int)back); });
                break;
            case Msg.Inspect:
                // A test player's keeper answers for them.
                if (SomeoneOf(r.ReadUInt16()) is { } seen && seen != guest && seen.Zone == guest.Zone) Send(seen, Msg.Inspect, w => { w.Write(guest.Id); w.Write(seen.Id); });
                break;
            case Msg.Inspected:
                var to = GuestOf(r.ReadUInt16());
                ushort of = r.ReadUInt16();
                if (of != guest.Id && OwnBot(guest, of) == null) break;
                bool shows = r.ReadBoolean();
                string worn = r.ReadShort(UI.InspectWindow.MostLetters);
                if (to != null && to.Zone == guest.Zone) Send(to, Msg.Inspected, w => { w.Write(of); w.Write(shows); w.Write(worn); });
                break;
        }
    }
}
