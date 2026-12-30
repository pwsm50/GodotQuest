using System.Numerics;
using CampCheck.Game.Content;

namespace CampCheck.Game.Quests;

/// <summary>A place in EverQuest's server coordinates. The heading runs to 256, as the quest scripts count it.</summary>
internal readonly record struct EqPlace(float X, float Y, float Z, float Heading);

internal enum Speech { Say, Shout, Emote }

/// <summary>Something a script brought to the ground or found there.</summary>
internal sealed class GroundThing
{
    public int Item { get; init; }
    public EqPlace At { get; init; }
    public bool Taken { get; set; }
}

/// <summary>
/// Everything a quest script can see or change. The game answers for the running zone. A rehearsal answers
/// without changing anything, to learn what a character would say or take.
/// What a world leaves out does nothing.
/// </summary>
internal abstract class QuestWorld
{
    // ---- the zone
    public abstract string Zone { get; }
    public abstract int ZoneId { get; }
    /// <summary>EverQuest's number of a zone, or 0.</summary>
    public abstract int NumberOf(string zone);
    /// <summary>A private copy of a zone. What is noted there for everybody, such as the next stage of a fight, must not reach the open world.</summary>
    public virtual bool IsCopy => false;
    /// <summary>What tells this private copy from all others, or nothing.</summary>
    public virtual string CopyName => "";
    /// <summary>Something has changed that must survive a crash.</summary>
    public virtual void Remember() { }
    public abstract ZonePopulation? Scripted { get; }
    /// <summary>Everyone in the zone who is alive, with the unseen ones.</summary>
    public abstract IEnumerable<SpawnedNpc> Living { get; }
    /// <summary>The creature's number in the TAKP data, which the scripts use.</summary>
    public virtual int TypeOf(SpawnedNpc npc) => npc.Def.NpcTypeId;
    public virtual int Hour => 12;
    public virtual int Minute => 0;
    /// <summary>Seconds on a clock that never goes back.</summary>
    public virtual double Now => 0;
    /// <summary>Seconds since 1970, for flags that run out after days.</summary>
    public virtual long Date => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    /// <summary>Something happens to a creature. Where there are several players, this decides whom its script means.</summary>
    /// <param name="nearest">It looks who is close, whomever it had to do with before.</param>
    public virtual void Attend(SpawnedNpc npc, bool nearest) { }

    /// <summary>From now on this creature has to do with whoever caused what is happening.</summary>
    public virtual void Devote(SpawnedNpc npc) { }

    // ---- speech
    public virtual void Speak(SpawnedNpc npc, string words, Speech how) { }
    /// <summary>Those around a creature are told what happens to it.</summary>
    public virtual void Notice(SpawnedNpc npc, string text) { }
    public virtual void Tell(string text) { }
    public virtual void Announce(string text) { }

    // ---- creatures
    public virtual EqPlace PlaceOf(SpawnedNpc npc) => default;
    public virtual EqPlace HomeOf(SpawnedNpc npc) => default;
    public virtual SpawnedNpc? Spawn(int type, int grid, EqPlace at) => null;
    /// <summary>Takes a creature away. With a timer its point fills again later.</summary>
    public virtual void Remove(SpawnedNpc npc, bool timer) { }
    /// <summary>Everything in the zone goes back to its beginning.</summary>
    public virtual void Repop() { }
    public virtual SpawnedNpc? AtPoint(int spawnPoint) => null;
    public virtual void SetPointTimer(int spawnPoint, float seconds) { }
    public virtual void FillPoint(int spawnPoint) { }
    /// <summary>A point that is off stays empty.</summary>
    public virtual void SwitchPoint(int spawnPoint, bool on) { }
    public virtual void SetCondition(int id, int value) { }
    /// <summary>The same in another zone, whether anybody is there or not.</summary>
    public virtual void SetConditionIn(string zone, int id, int value) { }
    public virtual void MoveTo(SpawnedNpc npc, EqPlace to, bool facing, bool stays) { }
    public virtual void Put(SpawnedNpc npc, EqPlace to) { }
    public virtual void SetHome(SpawnedNpc npc, EqPlace to) { }
    /// <summary>A stop on the way that a script lays out for a creature.</summary>
    public virtual PathPointDef StopAt(SpawnedNpc npc, EqPlace at, float pause) => new() { EqWaypoint = [at.X, at.Y, at.Z, at.Heading < 0 ? -1 : at.Heading * 2, pause], WaitSeconds = pause };
    public virtual void Walk(SpawnedNpc npc, int grid) { }
    public virtual void Face(SpawnedNpc npc, EqPlace to) { }
    public virtual void Play(SpawnedNpc npc, int animation) { }
    public virtual void Resize(SpawnedNpc npc, float feet) { }
    /// <summary>Another race, gender or color, until it comes up again.</summary>
    public virtual void TurnInto(SpawnedNpc npc, CreatureShape shape) { }
    public virtual int TextureOf(SpawnedNpc npc) => npc.Def.Shape.Skin >= 0 ? npc.Def.Shape.Skin : npc.Def.Creature?.Texture ?? 0;
    /// <summary>Lets it stand, sit, crouch, lie or kneel, by EverQuest's numbers.</summary>
    public virtual void Pose(SpawnedNpc npc, int pose) => npc.Rest = pose;
    public virtual void AddLoot(SpawnedNpc npc, int item) { }
    /// <summary>What it holds for a quest is not what it was.</summary>
    public virtual void HoldingChanged(SpawnedNpc npc) { }
    /// <summary>It keeps this until somebody brings the rest.</summary>
    public virtual void Keep(SpawnedNpc npc, int[] items) { }
    /// <summary>It leaves nothing.</summary>
    public virtual void Strip(SpawnedNpc npc) { }

    // ---- fights
    public virtual bool Fighting(SpawnedNpc npc) => false;
    /// <summary>The creature it is fighting, while it is not fighting the player.</summary>
    public virtual SpawnedNpc? FoeOf(SpawnedNpc npc) => null;
    public virtual void Attack(SpawnedNpc npc) { }
    public virtual void AttackCreature(SpawnedNpc npc, SpawnedNpc foe) { }
    public virtual void Calm(SpawnedNpc npc) { }
    public virtual int Hp(SpawnedNpc npc) => npc.CurrentHp;
    public virtual int MaxHp(SpawnedNpc npc) => npc.MaxHp;
    public virtual void SetHp(SpawnedNpc npc, int hp) { }
    public virtual void SetStat(SpawnedNpc npc, string stat, string value) { }
    /// <summary>Whether it can be attacked at all.</summary>
    public virtual void SetSafe(SpawnedNpc npc, bool safe) { }
    /// <summary>A null target is the player.</summary>
    public virtual void Cast(SpawnedNpc npc, int spell, SpawnedNpc? target) { }

    // ---- the player
    /// <summary>Everybody in the zone, where a server has several.</summary>
    public virtual IReadOnlyList<int> Players => [];
    /// <summary>Several players share this world, and <see cref="Players"/> names them.</summary>
    public virtual bool IsShared => false;
    /// <summary>The player whom the script has to do with right now, or 0 in a private world.</summary>
    public virtual int Who => 0;
    /// <summary>The players a creature is angry at. In a private world that is player 0.</summary>
    public virtual IEnumerable<int> AngryAt(SpawnedNpc npc) => Fighting(npc) && FoeOf(npc) == null ? [0] : [];
    /// <summary>Asks or does something for one of them, whomever the script is busy with.</summary>
    public virtual T As<T>(int player, Func<T> act) => act();
    /// <summary>A number that a character keeps.</summary>
    public virtual int PlayerNumber => 1;
    public abstract string PlayerName { get; }
    public abstract int Level { get; }
    /// <summary>EverQuest's race, class and deity numbers.</summary>
    public abstract int Race { get; }
    public abstract int Class { get; }
    public abstract int Deity { get; }
    public abstract int Gender { get; }
    public virtual bool InDebugMode => false;
    public virtual bool PlayerAlive => true;
    public virtual int PlayerHp => 100;
    public virtual int PlayerMaxHp => 100;
    public virtual int Companions => 0;
    /// <summary>
    /// Whether the scripts see the player in a group. They give flags to the killer's group or raid. In a private copy everybody who is there
    /// belongs to it, and in the open world a raid counts, also for those who are in none of its groups.
    /// </summary>
    public virtual bool InParty => IsCopy || Companions > 0;
    public virtual EqPlace PlayerPlace => default;
    public virtual int SkillOf(int eqSkill) => 0;
    /// <summary>The language that the player is talking in, by EverQuest's numbers.</summary>
    public virtual int Tongue => 0;
    /// <summary>How well the player speaks a language, up to 100.</summary>
    public virtual int Speaks(int language) => 100;
    public virtual bool Has(int item) => false;
    public virtual void Give(int item, int count) { }
    public virtual bool Take(int item) => false;
    public virtual void AddCopper(int copper) { }
    public virtual void AddExperience(int xp) { }
    /// <summary>Part of the experience one level takes.</summary>
    public virtual void AddExperiencePercent(int percent, int level) { }
    public virtual void HurtPlayer(int damage) { }
    public virtual void SetPlayerHp(int hp) { }
    public virtual void CastOnPlayer(int spell) { }
    /// <summary>They turn to Discord, or back to Order.</summary>
    public virtual void FollowDiscord(bool follows) { }
    public virtual void Move(int zone, EqPlace to) { }
    public virtual void BindHere(int zone, EqPlace to) { }
    public virtual void Rewarded(QuestGift gift) { }

    // ---- factions
    /// <summary>Points with a faction, with race, class and deity counted in.</summary>
    public virtual int Standing(int faction) => 0;
    public virtual int StandingWith(SpawnedNpc npc) => 0;
    public virtual void ChangeStanding(int faction, int amount) { }
    /// <summary>Moves a creature to another faction group. Zero is none.</summary>
    public virtual void ChangeSides(SpawnedNpc npc, int group) { }

    // ---- what the character's quests remember
    public abstract QuestMemory Memory { get; }

    // ---- things
    public virtual IEnumerable<GroundThing> Ground => [];
    public virtual void Drop(int item, EqPlace at, float seconds) { }
    public virtual void Lift(GroundThing thing) { }
    public virtual void UseDoor(int door, bool open) { }

    public virtual void Log(string text) { }
}

/// <summary>What one reward call hands over.</summary>
internal sealed record QuestGift(IReadOnlyList<int> Items, int Copper, int Experience);

/// <summary>Marks that quest scripts set on a character. Saved with it.</summary>
public sealed class QuestMemory
{
    public sealed record Mark(string Value, long Ends);

    /// <summary>By name, creature type and zone. Zero stands for any.</summary>
    public Dictionary<string, Mark> Marks { get; set; } = new();
    /// <summary>EverQuest numbers of zones the character may enter.</summary>
    public HashSet<int> Zones { get; set; } = [];
    public HashSet<int> Keys { get; set; } = [];

    private static string Key(string name, int npc, int zone) => $"{name}|{npc}|{zone}";

    internal void Set(string name, string value, int npc, int zone, long ends)
    {
        Forget(name, npc, zone);
        Marks[Key(name, npc, zone)] = new(value, ends);
    }

    internal void Forget(string name, int npc, int zone)
    {
        foreach (string key in Marks.Keys.Where(k => Fits(k, npc, zone) && k.StartsWith(name + "|", StringComparison.Ordinal)).ToList()) Marks.Remove(key);
    }

    private static bool Fits(string key, int npc, int zone)
    {
        string[] parts = key.Split('|');
        return (parts[^2] == "0" || parts[^2] == npc.ToString()) && (parts[^1] == "0" || parts[^1] == zone.ToString());
    }

    internal IEnumerable<(string Name, string Value)> For(int npc, int zone, long now)
    {
        foreach (string key in Marks.Where(m => m.Value.Ends > 0 && m.Value.Ends <= now).Select(m => m.Key).ToList()) Marks.Remove(key);
        return Marks.Where(m => Fits(m.Key, npc, zone)).Select(m => (m.Key[..m.Key.IndexOf('|')], m.Value.Value));
    }

    internal QuestMemory Copy() => new() { Marks = new(Marks), Zones = [.. Zones], Keys = [.. Keys] };
}
