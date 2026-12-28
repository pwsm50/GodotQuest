using CampCheck.Game.Characters;
using CampCheck.Game.Content;

namespace CampCheck.Game.Tracking;

internal enum ContactKind : byte { Beast, Undead, Foe, Folk }

/// <summary>A creature as the tracker last noticed it.</summary>
internal readonly record struct Contact(string Id, string Name, int Level, ContactKind Kind, float X, float Y, float Z, float Distance);

/// <summary>
/// What one character can track right now, and which creature they follow. It looks around a few times a second and keeps its
/// lists, so it costs next to nothing between looks. It knows nothing about windows, which only read it.
/// </summary>
internal sealed class Tracker
{
    internal const float LookSeconds = .25f;
    private sealed class ByDistance : IComparer<Contact>
    {
        public int Compare(Contact a, Contact b)
        {
            int order = a.Distance.CompareTo(b.Distance);
            return order != 0 ? order : string.CompareOrdinal(a.Id, b.Id);
        }
    }
    private static readonly ByDistance Nearest = new();
    private readonly List<Contact> _contacts = new(256);
    private float _wait;

    /// <summary>Everything in range, nearest first.</summary>
    internal IReadOnlyList<Contact> Contacts => _contacts;
    /// <summary>Living creatures in the zone, in range or not.</summary>
    internal int Living { get; private set; }
    /// <summary>Metres, or 0 for someone who cannot track or has turned it off.</summary>
    internal float Range { get; private set; }
    internal bool CanTrack => Range > 0;
    /// <summary>Whether this character has the skill, turned on or not.</summary>
    internal bool Able { get; private set; }
    /// <summary>The Tracking skill as it counts now.</summary>
    internal int Skill { get; private set; }
    /// <summary>Turned off by the player.</summary>
    internal bool Off { get; private set; }
    internal ContactFilter Filter { get; } = new();
    /// <summary>Goes up with every look, so that windows know when to draw again.</summary>
    internal int Version { get; private set; }
    internal string? FollowedId { get; private set; }
    internal Contact? Followed { get; private set; }
    /// <summary>The creature someone followed went out of range, died or left. Its name.</summary>
    internal event Action<string>? Lost;
    /// <summary>The player has come up to the creature they followed. Its name.</summary>
    internal event Action<string>? Found;
    /// <summary>The player turned tracking on or off.</summary>
    internal event Action<bool>? Turned;

    internal void Turn(bool on)
    {
        if (on != Off) return;
        Off = !on;
        FollowedId = null;
        Followed = null;
        LookSoon();
        Version++;
        Turned?.Invoke(on);
    }

    internal void Follow(string? id)
    {
        FollowedId = null;
        Followed = null;
        foreach (var c in _contacts)
            if (c.Id == id) { FollowedId = id; Followed = c; }
        Version++;
    }

    /// <summary>Looks around on the next tick, for a skill that has just changed.</summary>
    internal void LookSoon() => _wait = 0;

    internal void Tick(float seconds, CharacterState who, float x, float y, float z, IReadOnlyList<SpawnedNpc> npcs, Func<SpawnedNpc, bool> counts)
    {
        _wait -= seconds;
        if (_wait > 0) return;
        _wait = LookSeconds;
        float range = who.IsAlive ? TrackingRules.RangeMeters(who) : 0;
        Able = range > 0;
        Skill = TrackingRules.Skill(who);
        if (Off) range = 0;
        if (range <= 0 && Range <= 0) return;
        Range = range;
        _contacts.Clear();
        Living = 0;
        string? name = Followed?.Name;
        Followed = null;
        if (range > 0)
        {
            for (int i = 0; i < npcs.Count; i++)
            {
                var npc = npcs[i];
                if (!npc.IsAlive || !counts(npc)) continue;
                Living++;
                float dx = npc.WorldX - x, dz = npc.WorldZ - z, square = dx * dx + dz * dz;
                if (square > range * range) continue;
                var contact = new Contact(npc.Id, npc.Name, npc.Def.Level, KindOf(npc), npc.WorldX, npc.WorldY, npc.WorldZ, MathF.Sqrt(square));
                _contacts.Add(contact);
                if (npc.Id == FollowedId) Followed = contact;
            }
            _contacts.Sort(Nearest);
        }
        Version++;
        if (FollowedId == null) return;
        if (Followed is { } near)
        {
            // Height counts: under a tree house is not there yet.
            if (!IsFound(near, y)) return;
            FollowedId = null;
            Followed = null;
            Found?.Invoke(near.Name);
            return;
        }
        FollowedId = null;
        if (name != null) Lost?.Invoke(name);
    }

    internal static bool IsFound(Contact c, float y) => c.Distance * c.Distance + (c.Y - y) * (c.Y - y) <= TrackingRules.FoundMeters * TrackingRules.FoundMeters;

    private readonly Dictionary<string, (string Name, bool Attackable, ContactKind Kind)> _kinds = new();
    internal ContactKind KindOf(SpawnedNpc npc)
    {
        var def = npc.Def;
        // Reading a name word by word takes longer than all the rest, and it only changes with the occupant.
        if (_kinds.TryGetValue(npc.Id, out var known) && ReferenceEquals(known.Name, def.Name) && known.Attackable == def.IsAttackable) return known.Kind;
        var kind = def.IsUndead ? ContactKind.Undead
            : def.Kind != NpcKind.Mob || def.IsMerchant || def.IsBanker || !def.IsAttackable ? ContactKind.Folk
            : IsBeast(def) ? ContactKind.Beast : ContactKind.Foe;
        _kinds[npc.Id] = (def.Name, def.IsAttackable, kind);
        return kind;
    }

    private static readonly System.Text.RegularExpressions.Regex Beast = new(@"\b(wolf|wolves|bear|bat|rat|snake|lion|lioness|puma|alligator|crocodile|shark|piranha|spider|spiderling|widow|tarantula|wasp|hornet|bee|bixie|beetle|scarab|scorpion|tiger|panther|leopard|raptor|elephant|giraffe|zebra|gazelle|deer|crab|fish|caiman|cougar|badger|boar|hawk|eagle|vulture|ape|gorilla|mammoth|cub|pup|hatchling|drake|basilisk|cockatrice|griffon|griffin|griffawn|griffenne|frog|toad|worm|leech|gator|armadillo|locust|ant|drakeling|serpent|asp|cobra|viper|swordfish)s?\b",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private static bool IsBeast(NpcDef def) => Beast.IsMatch(def.Name);
}
