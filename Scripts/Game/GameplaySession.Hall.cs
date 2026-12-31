using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;
using Godot;

namespace CampCheck;

// Guilds and points in a private world. The game runs that part of the server for itself, see GameServer.Alone.cs, and here the two talk.
// docs/reference/dkp.md.
public partial class GameplaySession
{
    private const float HallSeconds = .25f, FightReach = 200f, FightCalm = 30f;
    private static readonly HashSet<int> SeenAlone = [];
    /// <summary>The character who was last greeted by their guild. Another zone is no reason to do it again.</summary>
    private static string _greeted = "";

    private GameServer? _hall;
    private bool _hallClosed, _dkpLoot;
    private float _hallTime;
    /// <summary>By creature: which raiders have taken part in the fight against a boss, and when that was last seen.</summary>
    private readonly Dictionary<string, (HashSet<ushort> Who, double Last)> _bossFights = [];

    private bool HasGuilds => Online != null || _hall != null;

    private PlayerLook LookAlone(CharacterState who) => new(who.Name, (byte)who.Draft.Race, (byte)who.Draft.Class, (byte)who.Draft.Gender, (byte)who.Draft.FaceIndex, (byte)who.Level);
    private LocalSeat SeatOf(TestPlayer bot) => new(bot.State, LookAlone(bot.State), data => Receive(bot, data), item => Owns(bot.State, item));
    private static bool Owns(CharacterState who, string item) => who.Inventory.AllIds().Contains(item) || who.EquippedItemIds.Values.Contains(item);

    private void OpenHall()
    {
        if (_hallClosed || IsServer || Online != null || WorldSave.OnlineFolder != null || Entering || CharacterId() is not { Length: > 0 } id || _opts.SelfTest && CharacterSave.TestFolder == null) return;
        try { _hall = GameServer.Alone(Path.Combine(WorldSave.DirectoryPath, "guilds")); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _hallClosed = true;
            GD.PushError("The guilds of the private world cannot be read: " + ex.Message);
            return;
        }
        TreeExiting += LeaveHall;
        _hall.LaysAlone = Loot.LayFree;
        Loot.Auction = AuctionAlone;
        ShareGuilds();
        _hall.Come(id, new(Character, LookAlone(Character), null, item => Owns(Character, item)), _world.Place, _greeted != id, Till.Settled);
        _greeted = id;
    }

    private void LeaveHall()
    {
        _hallClosed = true;
        _hall?.Free();
        _hall = null;
    }

    private void TickHall(float dt)
    {
        if (_hall == null) OpenHall();
        if (_hall == null) return;
        if ((_hallTime -= dt) <= 0f)
        {
            _hallTime = HallSeconds;
            Attend();
            WatchBosses();
            bool dkp = Parties.InRaid(Character) && Parties.Mode == RaidLoot.Dkp;
            if (dkp && !_dkpLoot) _hall.Begin(Parties);
            _dkpLoot = dkp;
        }
        _hall.Tick();
        while (_hall?.NextLetter() is { } letter) ReadLetter(letter);
    }

    private void Attend() => _hall!.Attend(LookAlone(Character), _bots.Select(SeatOf).ToList(), Parties);

    private void ReadLetter(byte[] letter)
    {
        using var r = Wire.Open(letter);
        var kind = (Msg)r.ReadByte();
        switch (kind)
        {
            case Msg.Due:
                int number = r.ReadInt32();
                byte[] due = r.ReadBlock();
                if (number > Till.Settled)
                {
                    Till.Settled = number;
                    ReadLetter(due);
                }
                if (KeepNow?.Invoke() != false) _hall?.Settled(number);
                break;
            case Msg.Dropped: HearDropped(r); break;
            case Msg.Split: HearSocial(kind, r); break;
            case Msg.Chat:
                var channel = (ChatKind)r.ReadByte();
                r.ReadString();
                Say(channel, r.ReadString());
                break;
            case >= Msg.GuildAsk and <= Msg.DkpKill:
                HearGuild(kind, r);
                Parties.MayDkp = GuildName != "";
                break;
        }
    }

    /// <summary>A test player keeps what they win until they are dismissed.</summary>
    private static void Receive(TestPlayer bot, byte[] data)
    {
        using var r = Wire.Open(data);
        var kind = (Msg)r.ReadByte();
        if (kind == Msg.Split) { r.ReadString(); bot.Engine.AddCoins(r.ReadInt32()); }
        else if (kind == Msg.Dropped && (DropNews)r.ReadByte() == DropNews.Won && ReadDropped(r, bound: true).What is { } won) bot.State.Inventory.Gain(won.Id, won.Count);
    }

    // ------------------------------------------------------------------------------------------------ who took part

    /// <summary>Whoever a boss is after takes part, and so does every raider nearby. Those who die later or leave stay counted until the fight is over.</summary>
    private void WatchBosses()
    {
        double now = Godot.Time.GetTicksMsec() / 1000.0;
        foreach (var npc in Content.Npcs)
        {
            if (!npc.IsAlive || !npc.Def.IsRaidBoss || !_combatMobs.TryGetValue(npc.Id, out var mob) || !Fights(mob).Any()) continue;
            var who = _bossFights.GetValueOrDefault(npc.Id).Who ?? [];
            who.UnionWith(TakingPart(npc, mob));
            _bossFights[npc.Id] = (who, now);
        }
        foreach (string over in _bossFights.Where(f => now - f.Value.Last > FightCalm).Select(f => f.Key).ToList()) _bossFights.Remove(over);
    }

    private IEnumerable<CharacterState> Fights(CombatMob mob)
        => _bots.Select(b => (b.State, b.Engine)).Append((Character, Combat)).Where(p => mob.Threat.ContainsKey(p.Item2) || mob.PetThreat.ContainsKey(p.Item2)).Select(p => p.Item1);

    private IEnumerable<ushort> TakingPart(SpawnedNpc npc, CombatMob? mob)
    {
        var at = At(npc);
        var near = Parties.Raiders.Where(m => (m == Character ? _world.Player?.GlobalPosition : BotOf(m) is { } bot ? At(bot.Actor) : null) is { } spot && spot.DistanceTo(at) <= FightReach);
        return near.Concat(mob == null ? [] : Fights(mob)).Select(_hall!.NumberOf).Where(n => n != 0);
    }

    private List<InventoryItem>? AuctionAlone(SpawnedNpc npc, LootRoll left)
    {
        if (_hall == null) return null;
        Attend();
        HashSet<ushort> took = npc.Def.IsRaidBoss ? [.. TakingPart(npc, _combatMobs.GetValueOrDefault(npc.Id))] : [];
        if (_bossFights.Remove(npc.Id, out var fight)) took.UnionWith(fight.Who);
        return _hall.KilledAlone(npc, left, took);
    }

    // ------------------------------------------------------------------------------------------------ the test guild

    /// <summary>For trying out guilds and points without other people: a guild with as many test players as a raid takes.</summary>
    private void FillGuild(string name)
    {
        if (Online != null) { Say(ChatKind.System, "A server has no test guilds. Use /testguild in a private world."); return; }
        if (_hall == null) OpenHall();
        if (_hall == null) { Say(ChatKind.System, "The guilds of this world could not be read."); return; }
        Say(ChatKind.System, _hall.FillGuild(name == "" ? "Test Guild" : name, RaidMix, BotNames));
    }

    /// <summary>Who comes for these classes. Members of the player's test guild are always the same ones, everybody else is a stranger.</summary>
    /// <param name="guild">Whoever is missing comes from the guild too, whatever their class.</param>
    private List<(string Name, ClassId Class)> ChooseBots(IReadOnlyList<ClassId> classes, bool guild)
    {
        var members = _hall?.TestMembers ?? [];
        var free = members.Where(m => _bots.All(b => b.State.Name != m.Name)).ToList();
        var chosen = new (string Name, ClassId Class)?[classes.Count];
        for (int i = 0; i < chosen.Length; i++)
            if (free.FindIndex(m => m.Class == classes[i]) is >= 0 and int at) { chosen[i] = free[at]; free.RemoveAt(at); }
        var strangers = new Queue<string>(BotNames.Where(n => _bots.All(b => b.State.Name != n) && members.All(m => m.Name != n)));
        for (int i = 0; i < chosen.Length; i++)
        {
            if (chosen[i] != null) continue;
            if (guild && free.Count > 0) { chosen[i] = free[0]; free.RemoveAt(0); }
            else chosen[i] = (strangers.Dequeue(), classes[i]);
        }
        return chosen.Select(c => c!.Value).ToList();
    }
}
