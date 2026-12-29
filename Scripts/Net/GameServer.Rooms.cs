using CampCheck.Game.Social;

namespace CampCheck.Net;

// Chat channels that players open themselves. One exists as long as somebody is in it. Each game remembers its own player's
// channels and joins them again, so nothing is kept here. docs/reference/social.md.
internal sealed partial class GameServer
{
    /// <summary>How long somebody who changes zones or loses the connection stays in, so that they remain the owner.</summary>
    private const double RoomSeconds = 240;

    private sealed class Room(string name)
    {
        internal readonly string Name = name;
        internal string Password = "";
        /// <summary>By character, in the order in which they came. The first one is the owner.</summary>
        internal readonly List<Seat> Seats = [];
        internal Seat? Of(string character) => Seats.Find(s => s.Character == character);
    }

    private sealed class Seat(string character, string name) { internal readonly string Character = character, Name = name; internal double Gone; }

    private readonly Dictionary<string, Room> _rooms = new(StringComparer.OrdinalIgnoreCase);

    private Guest? Sitting(Seat seat) => _guests.Values.FirstOrDefault(g => g.Playing && g.Body == null && g.Character == seat.Character);

    private void HandleRoom(Guest guest, Msg kind, BinaryReader r)
    {
        if (guest.Look == null) return;
        string name = r.ReadShort();
        var room = _rooms.GetValueOrDefault(name);
        var seat = room?.Of(guest.Character);
        if (kind == Msg.RoomJoin)
        {
            JoinRoom(guest, name, r.ReadShort(), r.ReadBoolean());
            return;
        }
        if (room == null || seat == null) { Send(guest, Msg.RoomLeave, w => w.Write(name)); return; }
        switch (kind)
        {
            case Msg.RoomLeave:
                LeaveRoom(room, seat);
                break;
            case Msg.RoomSay:
                string text = Plainly(r.ReadShort(Wire.MaxChat));
                if (string.IsNullOrWhiteSpace(text) || !MayTalk(guest)) break;
                Overhear(guest, $"[{room.Name}] {guest.Look.Name}: {text}");
                foreach (var g in room.Seats.Where(s => s != seat).Select(Sitting).OfType<Guest>().ToList())
                {
                    Overhear(g, $"[{room.Name}] {guest.Look.Name}: {text}");
                    Send(g, Msg.RoomSay, w => { w.Write(room.Name); w.Write(guest.Look.Name); w.Write(text); });
                }
                break;
            case Msg.RoomList:
                var here = room.Seats.Where(s => Sitting(s) != null).Select(s => s == room.Seats[0] ? s.Name + " (owner)" : s.Name).ToList();
                Tell([guest], $"In {room.Name}: {string.Join(", ", here)}.");
                break;
            case Msg.RoomRule:
                RuleRoom(guest, room, seat, (RoomRule)r.ReadByte(), r.ReadShort());
                break;
        }
    }

    private void JoinRoom(Guest guest, string name, string password, bool back)
    {
        string? problem = null;
        var room = _rooms.GetValueOrDefault(name);
        if (!ChatRooms.IsName(name) || !ChatRooms.IsPassword(password)) problem = ChatRooms.NameRule;
        else if (room?.Of(guest.Character) is { } known) known.Gone = 0;
        else if (_rooms.Values.Count(r => r.Of(guest.Character) != null) >= ChatRooms.Most) problem = $"You can be in {ChatRooms.Most} channels at most.";
        else if (room != null && room.Password != "" && room.Password != password) problem = $"The channel {room.Name} needs another password: /join {room.Name}:password.";
        else
        {
            if (room == null) _rooms[name] = room = new Room(name) { Password = password };
            room.Seats.Add(new Seat(guest.Character, guest.Look!.Name));
        }
        Send(guest, Msg.RoomJoin, w => { w.Write(room?.Name ?? name); w.Write(problem ?? ""); w.Write(problem == null ? room!.Password : ""); w.Write(back); });
    }

    private void LeaveRoom(Room room, Seat seat)
    {
        bool owned = room.Seats[0] == seat;
        room.Seats.Remove(seat);
        if (room.Seats.Count == 0) _rooms.Remove(room.Name);
        else if (owned && Sitting(room.Seats[0]) is { } heir) Tell([heir], $"The channel {room.Name} is yours now.");
    }

    private void RuleRoom(Guest guest, Room room, Seat seat, RoomRule rule, string about)
    {
        void Say(string text) => Tell([guest], text);
        if (rule == RoomRule.Invite)
        {
            if (_guests.Values.FirstOrDefault(g => g.Playing && g.Body == null && g.Look!.Name.Equals(about, StringComparison.OrdinalIgnoreCase)) is not { } wanted || !Sees(guest, wanted)) Say($"{about} is not online.");
            else if (!MayTalk(guest)) return;
            else
            {
                Send(wanted, Msg.RoomInvite, w => { w.Write(room.Name); w.Write(guest.Look!.Name); w.Write(room.Password); });
                Say($"You invite {wanted.Look!.Name} to {room.Name}.");
            }
            return;
        }
        if (room.Seats[0] != seat) { Say($"Only its owner, {room.Seats[0].Name}, may do that in {room.Name}."); return; }
        if (rule == RoomRule.Password)
        {
            if (!ChatRooms.IsPassword(about)) { Say(ChatRooms.NameRule); return; }
            room.Password = about;
            foreach (var g in room.Seats.Select(Sitting).OfType<Guest>().ToList())
            {
                // Their games have to remember the new one, or they could not come back.
                Send(g, Msg.RoomJoin, w => { w.Write(room.Name); w.Write(""); w.Write(about); w.Write(true); });
                Tell([g], about == "" ? $"{room.Name} needs no password any more." : $"{room.Name} has a new password.");
            }
            return;
        }
        if (room.Seats.Find(s => s.Name.Equals(about, StringComparison.OrdinalIgnoreCase)) is not { } other || other == seat) { Say($"{about} is not in {room.Name}."); return; }
        if (rule == RoomRule.Owner)
        {
            room.Seats.Remove(other);
            room.Seats.Insert(0, other);
            foreach (var g in room.Seats.Select(Sitting).OfType<Guest>().ToList()) Tell([g], $"{room.Name} belongs to {other.Name} now.");
        }
        else if (rule == RoomRule.Kick)
        {
            LeaveRoom(room, other);
            Say($"{other.Name} is no longer in {room.Name}.");
            if (Sitting(other) is not { } gone) return;
            Send(gone, Msg.RoomLeave, w => w.Write(room.Name));
            Tell([gone], $"{guest.Look!.Name} has taken you out of {room.Name}.");
        }
    }

    /// <summary>Whoever stays away gives up their seat.</summary>
    private void SweepRooms()
    {
        foreach (var room in _rooms.Values.ToList())
            foreach (var seat in room.Seats.ToList())
                if (Sitting(seat) != null) seat.Gone = 0;
                else if (seat.Gone == 0) seat.Gone = Now;
                else if (Now - seat.Gone > RoomSeconds) LeaveRoom(room, seat);
    }
}
