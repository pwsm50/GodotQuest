using CampCheck.Game.Content;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace CampCheck.Net;

/// <summary>What the game and the server say to each other. docs/reference/online.md.</summary>
internal enum Msg : byte
{
    // Both ways, or the opening.
    Hello = 1, Welcome, Login, LoggedIn, Refused, Resume,
    /// <summary>To a server that belongs to a common login, in place of <see cref="Login"/>: what the login server gave the player, see <see cref="CampCheck.Net.Ticket"/>.</summary>
    Ticket,
    // Characters.
    Enter = 10, Entered, Leave, Save, Saved, Kicked, Delete, Deleted, Password, PasswordSet,
    // Other players.
    // The last says that a player is behind the loading screen, on the way to another zone.
    Move = 20, Moves, Appeared, Gone, Gesture, Reach, Landed, Underway,
    /// <summary>A player reaches for the one breastplate that a server ever has, and from the server when somebody first took it, or 0, and their name. See Items.Relic.</summary>
    Relic = 28,
    /// <summary>From the server: something great is about to happen in the world, see Awakening.Omens. When that began, and which omen it is.</summary>
    Omen = 29,
    // Talk.
    Chat = 30, Who,
    // Support and moderation: a command to the server, and from it the player's own rank and what is done to them; the petitions for their window;
    // a journey that the staff sends somebody on; and health and mana from the staff. docs/reference/game-masters.md.
    // Then the private tells that a player lets the staff read, and word to a game that a tell has arrived.
    Staff = 32, Petitions, StaffMove, StaffHeal, ShareTells, TellSent,
    // Creatures, from the server.
    Zone = 40, Creatures, Motions, Vitals, Effects, Acted, Struck, Died, Told, Cast, Removed, Doors, Bodies, Bereft, Granted, Deed, Things, ThingGone, Stolen, Dropped,
    // Creatures, from a game.
    Hit = 60, Anger, Taunt, Forget, Enchant, Dispel, Heal, Standing, Swing, CastPhase, CallPet, UseDoor, Body, BodyGone, ClaimBody, QuestEnter, QuestSay, QuestTrade, QuestDoor, QuestLeave, QuestSlain, QuestHear, PickThing, Banish, Evade, Steal, Wound, Uncharm, LayDown, TakeDropped,
    // Groups, raids and help between players.
    Party = 90, PartyAsk, PartyOffer, PartyAnswer, PartyVitals, Aid,
    // Trades between players.
    TradeAsk = 100, TradeOffer, TradeAccept, TradeState, TradeEnd,
    // Corpses of players.
    Graves = 110, RaiseAsk, RaiseOffer, RaiseAnswer, DragGrave, GraveMoved, Consent,
    // The host opens or closes expansions.
    Unlocked = 120,
    // A spell has ended the rain of a zone.
    RainEnds,
    // The host gives an account the debug tools, or takes them away.
    Debugging,
    /// <summary>From the server: whether the host lets this account change the world's settings. To it: one change, which setting (0 the expansions, then the recovery rates) and its value.</summary>
    WorldSettings = 142,
    // The host changes how fast health and mana come back.
    Recovery = 123,
    // Private copies of raids: a game asks to go into one, and from the server which one or why not, that one has closed, and how long
    // the player has to wait for each boss. docs/reference/raid-copies.md.
    CopyAsk, CopyOpen, CopyList, CopyGone, RaidWaits,
    // The shared places in the bank, both ways.
    Bank = 149,
    // Guilds.
    GuildAsk = 130, GuildOffer, GuildAnswer, Guild, GuildList, GuildSoon, GuildWord,
    // From the server: the points for raids, the items that raiders bid for, and whom an award can go to. docs/reference/dkp.md.
    // And that a boss has died whose award somebody has to confirm.
    DkpPage, DkpLoot, DkpPeople, DkpKill,
    // Duels.
    DuelAsk = 150, DuelOffer, DuelAnswer, DuelBegun, DuelBlow, DuelState, DuelYield, DuelEnd,
    // The pets of a player, both ways.
    // The gift is for a creature that somebody holds by a charm.
    // The last tells everyone what a creature holds for a quest.
    Pet = 160, PetMoves, PetGift, Holding,
    // A player knocks a creature back.
    Push = 165,
    /// <summary>A player's silk drags a creature to them.</summary>
    Drag = 166,
    // Test players of a player.
    BotAsk = 170, BotGrant, BotCome, BotMoves, BotAct, BotClear,
    // The stalls of player traders in the Bazaar.
    StallOpen = 180, StallClose, StallAsk, StallGoods, StallBuy, StallBought, StallSold,
    // Coin shared in a group, looks at equipment.
    Split = 190, Inspect, Inspected,
    // The shelves of merchants. The last two come from the server.
    ShopOpen = 200, ShopClose, ShopTake, ShopGive, ShopShelf, ShopTaken,
    // Player killing: whom the player may attack, how a rival is, what one does to another, the end of one, what became of a body
    // whose player had left, and an item for whoever has won.
    Rivals = 210, RivalState, RivalBlow, RivalFall, RivalAbsence, RivalTake, RivalGift,
    // The small boats that players steer: what a player does with one, and from the server where they are.
    Row = 220, Rowed,
    // Chat channels that players name themselves.
    RoomJoin = 230, RoomLeave, RoomSay, RoomList, RoomRule, RoomInvite,
    // Something for the player that is sent until their character has been saved with it, something that they give away, whether the server took
    // it, how far the server has got with those, and several deeds of a quest at once.
    Due = 240, Give, Heard, Ledger, Deeds,
    // Against cheating: which copy of the game this is, what it noticed about itself, that something of the game moved the player at once,
    // from the server where to stand instead, and a question about the reports from somebody whom the host lets see them. docs/reference/anti-cheat.md.
    Vouch, Tampered, Jumped, PutBack, Reports,
    // The egg that calls the dragons into the Arena: a player touches it, and from the server how the fight stands.
    Egg = 250,
    /// <summary>From the server: a dragon of the Arena gathers for a move, or the move lands.</summary>
    DragonMoves = 251,
    /// <summary>To the server: whether the player in the Arena has beaten both dragons in their lairs, or may do without in debug mode.</summary>
    Proven = 252,
    /// <summary>To the server: a creature loses mana, by its own spell or by one that drains it.</summary>
    Drain = 253,
    /// <summary>Both ways: a picture that a player's raid gear leaves in the world, see GearSight.</summary>
    Gear = 255,
    /// <summary>To the server: bring back every dead creature of the zone. Only for those with the debug tools.</summary>
    Repop = 254,
}

internal static class Wire
{
    /// <summary>Raise this whenever a message changes. Game and server have to agree on it.</summary>
    internal const int Protocol = 109;
    internal const int DefaultPort = 27960;
    internal const uint Magic = 0x43435145;
    /// <summary>The certificate carries this name, whatever the address of the server.</summary>
    internal const string CertificateName = "camp-check-server";

    internal const int Steady = 0, Quick = 1, Channels = 2;
    /// <summary>As many as the network library can hold. It is no limit on players of the game's own: how many a server carries depends on its computer.</summary>
    internal const int MostConnections = 4095;
    internal const int MaxBeforeLogin = 1024;
    internal const int MaxMessage = 2 * 1024 * 1024;
    /// <summary>The largest character, unpacked.</summary>
    internal const int MaxText = 16 * 1024 * 1024;
    /// <summary>Things in a trade, on the ground and in other messages from a game, unpacked.</summary>
    internal const int MaxThings = 512 * 1024;
    internal const int MaxChat = 400;
    /// <summary>No spell around its caster goes farther.</summary>
    internal const float MaxReach = 200f;
    /// <summary>Goes with the end of a connection that the player wanted. Without it the server waits for them to come back.</summary>
    internal const int Goodbye = 1;
    /// <summary>In place of a name: the player says it through their pet.</summary>
    internal const string FromPet = "*pet";

    internal static byte[] Pack(Msg kind, Action<BinaryWriter>? body = null)
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write((byte)kind);
            body?.Invoke(writer);
        }
        return stream.ToArray();
    }

    internal static BinaryReader Open(byte[] data) => new(new MemoryStream(data, writable: false), Encoding.UTF8);

    /// <summary>A long text, packed.</summary>
    internal static void WriteText(this BinaryWriter writer, string text) => writer.WriteBlock(Squeeze(text));

    internal static byte[] Squeeze(string text)
    {
        using var packed = new MemoryStream();
        using (var zip = new DeflateStream(packed, CompressionLevel.Fastest, leaveOpen: true)) zip.Write(Encoding.UTF8.GetBytes(text));
        return packed.ToArray();
    }

    internal static void WriteBlock(this BinaryWriter writer, byte[] block)
    {
        writer.Write(block.Length);
        writer.Write(block);
    }

    internal static byte[] ReadBlock(this BinaryReader reader)
    {
        int length = reader.ReadInt32();
        if (length < 0 || length > reader.BaseStream.Length - reader.BaseStream.Position) throw new InvalidDataException("A message is cut short.");
        return reader.ReadBytes(length);
    }

    /// <summary>Several messages in one.</summary>
    internal static byte[] Bundle(Msg kind, IReadOnlyCollection<byte[]> parts) => Pack(kind, w =>
    {
        w.Write((ushort)parts.Count);
        foreach (byte[] part in parts) w.WriteBlock(part);
    });

    internal static List<byte[]> Parts(byte[] bundle)
    {
        using var r = Open(bundle);
        r.ReadByte();
        var parts = new List<byte[]>();
        for (int n = r.ReadUInt16(); n > 0; n--) if (r.ReadBlock() is { Length: > 1 } part) parts.Add(part);
        return parts;
    }

    /// <param name="most">Letters and bytes. What comes from a game should name a limit, or a few KB become 16 MB on the server.</param>
    internal static string ReadText(this BinaryReader reader, int most = MaxText) => Unpack(reader.ReadBlock(), most);

    /// <summary>Stops at the limit, so that a small message cannot fill the memory.</summary>
    internal static string Unpack(byte[] block, int most = MaxText)
    {
        using var zip = new DeflateStream(new MemoryStream(block), CompressionMode.Decompress);
        using var text = new MemoryStream();
        var part = new byte[16384];
        for (int n; (n = zip.Read(part)) > 0;)
        {
            if (text.Length + n > most) throw new InvalidDataException("A message is too long.");
            text.Write(part, 0, n);
        }
        return Encoding.UTF8.GetString(text.GetBuffer(), 0, (int)text.Length);
    }

    /// <summary>A short text such as a name. Longer ones are refused.</summary>
    internal static string ReadShort(this BinaryReader reader, int most = 64)
    {
        string text = reader.ReadString();
        return text.Length <= most ? text : throw new InvalidDataException("A name is too long.");
    }

    private const int MostSource = 100;

    /// <summary>What a blow was, for the chat. It always comes last in a message.</summary>
    internal static void WriteSource(this BinaryWriter writer, string source) => writer.Write(source.Length <= MostSource ? source : source[..MostSource]);

    /// <summary>Others read it, so nothing in it can pass for an item link or a second line. Empty when the message ends before it.</summary>
    internal static string ReadSource(this BinaryReader reader)
        => reader.BaseStream.Position >= reader.BaseStream.Length ? "" : string.Concat(reader.ReadShort(MostSource).Where(c => !char.IsControl(c) && c is not ('[' or ']')));

    internal static float ReadFinite(this BinaryReader reader)
    {
        float value = reader.ReadSingle();
        return float.IsFinite(value) && MathF.Abs(value) < 1e6f ? value : throw new InvalidDataException("A number is out of range.");
    }

}

/// <summary>What others need to draw a player.</summary>
/// <param name="Gear">What they wear and hold, see <see cref="Player.WornGear"/>.</param>
/// <param name="Illusion">The race that a spell lets them look like, or 0.</param>
/// <param name="Trades">They have a stall in the Bazaar. Only the server fills this in too.</param>
/// <param name="Red">From a game: they follow Discord. From the server: others may attack them.</param>
/// <param name="Light">The strongest light they wear or carry, see <see cref="Game.Items.ItemLight"/>.</param>
/// <param name="Guild">Only the server fills this in, and <paramref name="Rank"/>, which counts from the leader down.</param>
/// <param name="Marks">What they say about themselves, such as being away.</param>
/// <param name="Keeper">For a test player, whoever summoned them. Only the server fills this in too.</param>
/// <param name="Prismatic">The Sleeper's breastplate shines over all of them. The server lets it pass only while they wear it.</param>
/// <param name="Staff">Their rank among the game masters, see <see cref="Net.Staff"/>. Only the server fills this in too.</param>
internal sealed record PlayerLook(string Name, byte Race, byte Class, byte Gender, byte Face, byte Level, string Gear = "", int Illusion = 0, string Guild = "", byte Rank = 0, float Size = 0f, int Mount = 0, string Keeper = "", bool Trades = false, bool Red = false, Game.Social.PlayerMarks Marks = 0, string Surname = "", byte Light = 0, byte Deity = 0, byte Staff = 0, bool Prismatic = false)
{
    internal void Write(BinaryWriter w)
    {
        w.Write(Name); w.Write(Race); w.Write(Class); w.Write(Gender); w.Write(Face); w.Write(Level); w.Write(Gear); w.Write(Illusion); w.Write(Guild); w.Write(Rank); w.Write(Size); w.Write(Mount); w.Write(Keeper); w.Write(Trades); w.Write(Red); w.Write((byte)Marks); w.Write(Surname); w.Write(Light); w.Write(Deity); w.Write(Staff); w.Write(Prismatic);
    }

    /// <summary>For lists, where nobody sees their clothes.</summary>
    internal PlayerLook Plain => this with { Gear = "" };

    internal bool Hides => (Marks & (Game.Social.PlayerMarks.Anonymous | Game.Social.PlayerMarks.Roleplaying)) != 0;

    /// <summary>For /who. Whoever hides comes without level, race and class, and an anonymous player without the guild too.</summary>
    internal PlayerLook Listed => !Hides ? Plain
        : new(Name, 0, 0, 0, 0, 0, Guild: Marks.HasFlag(Game.Social.PlayerMarks.Anonymous) ? "" : Guild, Marks: Marks, Surname: Surname, Staff: Staff);

    internal static PlayerLook Read(BinaryReader r)
        => new(r.ReadShort(), r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadShort(Player.WornGear.MostLetters), r.ReadInt32(), r.ReadShort(), r.ReadByte(), Math.Clamp(r.ReadFinite(), 0f, 12f), r.ReadInt32(), r.ReadShort(), r.ReadBoolean(), r.ReadBoolean(), (Game.Social.PlayerMarks)r.ReadByte(), r.ReadShort(), r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadBoolean());
}

/// <summary>The pet of a player as others see it. Without a name there is none.</summary>
/// <param name="Health">In percent. A dead one lies there for a moment.</param>
/// <param name="Height">In feet.</param>
/// <param name="Creature">The number of the zone's creature that the player holds by a charm, or 0.</param>
internal sealed record PetLook(string Name, string Model, byte Skin, byte Level, byte Health, float Height, bool Sits, ushort Creature)
{
    internal static readonly PetLook None = new("", "", 0, 0, 0, 0f, false, 0);

    internal void Write(BinaryWriter w)
    {
        w.Write(Name); w.Write(Model); w.Write(Skin); w.Write(Level); w.Write(Health); w.Write(Height); w.Write(Sits); w.Write(Creature);
    }

    internal static PetLook Read(BinaryReader r) => new(r.ReadShort(), r.ReadShort(20), r.ReadByte(), r.ReadByte(), r.ReadByte(), Math.Clamp(r.ReadFinite(), 0f, 60f), r.ReadBoolean(), r.ReadUInt16());
}

/// <summary>Where a pet is, several times a second.</summary>
/// <param name="Slot">Which of its owner's pets it is.</param>
/// <param name="Swings">Goes up with every blow it strikes at.</param>
/// <param name="Spell">What it is casting, or nothing.</param>
internal readonly record struct PetMove(byte Slot, float X, float Y, float Z, float Yaw, bool Swims, byte Swings, string Spell = "")
{
    /// <summary>Who can have more at once does not get them shown.</summary>
    internal const int Most = 32;

    internal static void WriteAll(BinaryWriter w, uint time, IReadOnlyList<PetMove> all)
    {
        int count = Math.Min(Most, all.Count);
        w.Write(time);
        w.Write((byte)count);
        for (int i = 0; i < count; i++)
        {
            var m = all[i];
            w.Write(m.Slot); w.Write(m.X); w.Write(m.Y); w.Write(m.Z); w.Write(m.Yaw); w.Write(m.Swims); w.Write(m.Swings); w.Write(m.Spell);
        }
    }

    internal static (uint Time, List<PetMove> All) ReadAll(BinaryReader r)
    {
        uint time = r.ReadUInt32();
        int count = r.ReadByte();
        if (count > Most) throw new InvalidDataException("That is too many pets.");
        var all = new List<PetMove>(count);
        for (; count > 0; count--) all.Add(new(r.ReadByte(), r.ReadFinite(), r.ReadFinite(), r.ReadFinite(), r.ReadFinite(), r.ReadBoolean(), r.ReadByte(), r.ReadShort()));
        return (time, all);
    }
}

/// <summary>Where a player is and what they are doing, several times a second.</summary>
/// <param name="Boat">Counts from 1 in the list of ships, or 0 for someone on land. The place on its deck follows from Aboard.</param>
/// <param name="Spell">The id of the spell or song they are casting, or nothing.</param>
/// <param name="Veiled">Invisible or hidden. Each game decides whether its own player sees them.</param>
/// <param name="Ghostly">Under any invisibility, also one that fools only the undead or animals. Whoever sees them sees a ghost.</param>
/// <param name="Hover">How far above the place where they stand levitation holds them, in centimeters.</param>
internal readonly record struct PlayerMove(uint Time, float X, float Y, float Z, float Yaw, byte State, byte Health, byte Boat = 0, float DeckX = 0, float DeckY = 0, float DeckZ = 0, float DeckYaw = 0, string Spell = "", bool Veiled = false, byte Hover = 0, bool Ghostly = false)
{
    /// <summary>Hover in meters.</summary>
    internal float HoverMeters => Hover / 100f;
    internal static byte HoverFrom(float meters) => (byte)Math.Clamp(meters * 100f, 0f, 255f);

    internal void Write(BinaryWriter w)
    {
        w.Write(Time); w.Write(X); w.Write(Y); w.Write(Z); w.Write(Yaw); w.Write(State); w.Write(Health); w.Write(Spell); w.Write(Veiled); w.Write(Hover); w.Write(Ghostly); w.Write(Boat);
        if (Boat == 0) return;
        w.Write(DeckX); w.Write(DeckY); w.Write(DeckZ); w.Write(DeckYaw);
    }

    internal static PlayerMove Read(BinaryReader r)
    {
        var move = new PlayerMove(r.ReadUInt32(), r.ReadFinite(), r.ReadFinite(), r.ReadFinite(), r.ReadFinite(), r.ReadByte(), r.ReadByte(), Spell: r.ReadShort(), Veiled: r.ReadBoolean(), Hover: r.ReadByte(), Ghostly: r.ReadBoolean()) with { Boat = r.ReadByte() };
        return move.Boat == 0 ? move : move with { DeckX = r.ReadFinite(), DeckY = r.ReadFinite(), DeckZ = r.ReadFinite(), DeckYaw = r.ReadFinite() };
    }
}

internal enum CastPhase : byte { Begun, Done, Broken }

/// <summary>Where a creature's area spell strikes. The game of everybody near works out what it does to them.</summary>
internal readonly record struct AreaCast(float X, float Y, float Z, int ResistAdjust)
{
    internal static void Write(BinaryWriter w, AreaCast? area)
    {
        w.Write(area != null);
        if (area is not { } a) return;
        w.Write(a.X); w.Write(a.Y); w.Write(a.Z); w.Write((short)a.ResistAdjust);
    }

    internal static AreaCast? Read(BinaryReader r) => r.ReadBoolean() ? new(r.ReadFinite(), r.ReadFinite(), r.ReadFinite(), r.ReadInt16()) : null;
}

/// <summary>On whom a spell takes hold. The number that goes with it is a creature's or a player's.</summary>
/// <remarks>Whoever is helped learns of it with the help itself, so their game shows a friend's spell without this.</remarks>
internal enum LandsOn : byte { Caster, Creature, Friend, Foe }

/// <summary>A creature as the server has it. Offsets and names follow from the zone's own data, which both sides have.</summary>
/// <param name="Id">Its name in the zone's data. The number stands for it afterwards.</param>
/// <param name="Type">Who stands at that point now.</param>
/// <param name="Provoked">A peaceful one that somebody has attacked.</param>
/// <param name="Pet">What kind of pet it is, for one that a creature has called.</param>
/// <param name="Height">In feet. Quest scripts change it.</param>
/// <param name="Side">The faction group that a quest script moved it to, or -1.</param>
/// <param name="LootSeed">Decides what it carries, so that everyone sees the same in its hands.</param>
/// <param name="Shape">What a quest script made of its looks.</param>
/// <param name="Rest">Whether it sits, kneels or lies.</param>
/// <param name="Fought">Seconds that it has been fighting. Attacks at fixed times count from there, also for whoever comes later.</param>
internal sealed record CreatureState(ushort Number, string Id, int Type, byte Level, bool Alive, bool Provoked, CreatureVitals Vitals, float X, float Y, float Z, float Yaw, string Pet, ushort Owner, float Height, int Side, int LootSeed, CreatureShape Shape, byte Rest, float Fought = 0f)
{
    internal void Write(BinaryWriter w)
    {
        w.Write(Number); w.Write(Id); w.Write(Type); w.Write(Level); w.Write(Alive); w.Write(Provoked);
        Vitals.Write(w);
        w.Write(X); w.Write(Y); w.Write(Z); w.Write(Yaw); w.Write(Pet); w.Write(Owner); w.Write(Height); w.Write(Side); w.Write(LootSeed); Shape.Write(w); w.Write(Rest); w.Write(Fought);
    }

    internal static CreatureState Read(BinaryReader r)
        => new(r.ReadUInt16(), r.ReadShort(200), r.ReadInt32(), r.ReadByte(), r.ReadBoolean(), r.ReadBoolean(), CreatureVitals.Read(r),
            r.ReadFinite(), r.ReadFinite(), r.ReadFinite(), r.ReadFinite(), r.ReadShort(), r.ReadUInt16(), r.ReadFinite(), r.ReadInt32(), r.ReadInt32(), CreatureShape.Read(r), r.ReadByte(), r.ReadFinite());
}

/// <param name="Holder">The player it is after, or 0.</param>
/// <param name="Shielded">Players cannot hurt it, which quest scripts change.</param>
/// <param name="Mana">Its game casts with it, and anybody's spells can drain it.</param>
/// <param name="OnPet">It is after that player's pet.</param>
internal readonly record struct CreatureVitals(int Hp, int MaxHp, ushort Holder, bool Flees, bool Cornered, bool Shielded, bool OnPet = false, bool Astray = false, int Mana = 0)
{
    internal void Write(BinaryWriter w)
    {
        w.Write(Hp); w.Write(MaxHp); w.Write(Holder); w.Write((byte)((Flees ? 1 : 0) | (Cornered ? 2 : 0) | (Shielded ? 4 : 0) | (OnPet ? 8 : 0) | (Astray ? 16 : 0))); w.Write(Mana);
    }

    internal static CreatureVitals Read(BinaryReader r)
    {
        var (hp, most, holder, flags) = (r.ReadInt32(), r.ReadInt32(), r.ReadUInt16(), r.ReadByte());
        return new(hp, most, holder, (flags & 1) != 0, (flags & 2) != 0, (flags & 4) != 0, (flags & 8) != 0, (flags & 16) != 0, r.ReadInt32());
    }
}
