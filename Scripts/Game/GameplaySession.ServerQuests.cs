using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Quests;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;
using Godot;

namespace CampCheck;

// Quests on a server. The scripts of a zone run once, for all players in it. What a script asks about a player comes with the
// player's words, and what it does to them goes back to their game as deeds. docs/online-play.md.
public partial class GameplaySession
{
    private ServedQuestWorld Served => (ServedQuestWorld)_questWorld;
    private const float ListensSeconds = 8f;
    /// <summary>Whether a player is in a group or raid now. What their game told may be from before they joined.</summary>
    internal Func<ushort, bool> HasCompany { get; set; } = _ => false;

    internal void QuestEnter(ushort id, QuestVisitor visitor)
    {
        if (Quests == null) return;
        Served.Met(id, visitor);
        Quests.Later(() => Served.With(id, null, () => Quests.FirePlayer("enter_zone")));
    }

    internal void QuestSay(ushort id, SpawnedNpc? npc, string words, QuestVisitor visitor)
    {
        if (Quests != null && npc is { IsAlive: true })
        {
            Served.Met(id, visitor);
            npc.WaitTimer = MathF.Max(npc.WaitTimer, ListensSeconds);
            Served.With(id, npc, () => Quests.Say(npc, words));
        }
        Ear?.Do(id, Deed.Done, w => w.Write(true));
    }

    internal void QuestTrade(ushort id, SpawnedNpc? npc, List<int> items, int copper, QuestVisitor visitor, List<(int Item, int Used)>? handed = null)
    {
        bool taken = false;
        _handed.Clear();
        if (handed != null) _handed.AddRange(handed);
        if (Quests != null && npc is { IsAlive: true })
        {
            Served.Met(id, visitor);
            Served.With(id, npc, () => taken = Quests.Trade(npc, items, copper, IsWhole(npc, items, copper)));
        }
        else
        {
            foreach (int item in items) Ear?.Do(id, Deed.Give, w => { w.Write(item); w.Write(1); w.Write(SpentOf(item)); });
            if (copper > 0) Ear?.Do(id, Deed.Copper, w => w.Write(copper));
        }
        Ear?.Do(id, Deed.Done, w => w.Write(taken));
    }

    internal void QuestDoor(ushort id, int door, QuestVisitor visitor) => QuestPass(id, visitor, () => FireDoor(door));
    internal void QuestLeave(ushort id, int zone, QuestVisitor visitor) => QuestPass(id, visitor, () => FireLeave(zone));

    private void QuestPass(ushort id, QuestVisitor visitor, Action fire)
    {
        if (Quests != null)
        {
            Served.Met(id, visitor);
            Served.With(id, null, fire);
        }
        Ear?.Do(id, Deed.Done, w => w.Write(true));
    }

    internal void QuestHear(ushort id, string words, QuestVisitor visitor)
    {
        if (Quests == null) return;
        Served.Met(id, visitor);
        Served.With(id, null, () => Quests.Overhear(words));
    }

    internal void QuestSlain(ushort id, SpawnedNpc? npc, QuestVisitor visitor)
    {
        if (Quests == null || npc == null) return;
        Served.Met(id, visitor);
        Served.With(id, npc, () => Quests.Slay(npc));
    }

    internal void PickThing(ushort id, int number)
    {
        if (Quests == null || Served.ThingOf(number) is not { Taken: false } thing) return;
        if (!_fighters.TryGetValue(id, out var fighter) || Things.First(t => t.Number == number).At.DistanceTo(fighter.At) > ServedReach) return;
        Served.Lift(thing);
        Ear?.Do(id, Deed.Found, w => w.Write(thing.Item));
    }

    /// <summary>What scripts put on a creature beside its usual loot.</summary>
    internal IReadOnlyList<int> QuestLootOf(SpawnedNpc npc) => Quests == null ? [] : _questWorld.LootOf(npc);
    internal IReadOnlyList<(int Number, int Item, Vector3 At)> Things => Quests == null ? [] : Served.Shown;

    private sealed class ServedQuestWorld(GameplaySession game) : SessionQuestWorld(game)
    {
        private readonly Dictionary<ushort, QuestVisitor> _visitors = new();
        private readonly Dictionary<ushort, string> _memories = new();
        /// <summary>Whom a creature had to do with last. Its timers mean them.</summary>
        private readonly Dictionary<SpawnedNpc, ushort> _partners = new();
        private ushort _who;
        private bool _held;
        private SpawnedNpc? _spokenTo;

        private QuestVisitor? Visitor => _visitors.GetValueOrDefault(_who);
        private Fighter? Body => _game._fighters.GetValueOrDefault(_who);

        internal void Met(ushort id, QuestVisitor visitor)
        {
            _visitors[id] = visitor;
            _memories[id] = Noted(visitor.Memory);
        }

        internal void Left(ushort id)
        {
            _visitors.Remove(id);
            _memories.Remove(id);
            foreach (var npc in _partners.Where(p => p.Value == id).Select(p => p.Key).ToList()) _partners.Remove(npc);
        }

        /// <summary>Does something that one player caused.</summary>
        internal void With(ushort id, SpawnedNpc? npc, Action act)
        {
            (ushort who, bool held, var spokenTo) = (_who, _held, _spokenTo);
            (_who, _held, _spokenTo) = (id, true, npc);
            if (npc != null) _partners[npc] = id;
            try { act(); }
            finally { (_who, _held, _spokenTo) = (who, held, spokenTo); }
            TellMemories();
        }

        private float _tellIn;

        /// <summary>Timers and arrivals change what a player is remembered for too.</summary>
        internal override void Clear(float dt)
        {
            base.Clear(dt);
            if ((_tellIn -= dt) > 0f) return;
            _tellIn = .5f;
            TellMemories();
        }

        private static string Noted(QuestMemory memory) => JsonSerializer.Serialize(memory);

        internal void TellMemories()
        {
            foreach (var (id, visitor) in _visitors)
            {
                string now = Noted(visitor.Memory);
                if (now == _memories[id]) continue;
                _memories[id] = now;
                _game.Ear?.Do(id, Deed.Memory, w => w.Write(now));
            }
        }

        public override void Attend(SpawnedNpc npc, bool nearest)
        {
            if (_held) return;
            if (!nearest && _partners.TryGetValue(npc, out _who) && _visitors.ContainsKey(_who)) return;
            if (!nearest && Mob(npc) is { Aggroed: true, Holder: { } foe } && _game._fighters.Values.FirstOrDefault(f => f.Engine == foe) is { } fighter) { _who = fighter.Id; return; }
            _who = _game._fighters.Values.Where(f => _visitors.ContainsKey(f.Id)).MinBy(f => f.At.DistanceSquaredTo(At(npc)))?.Id ?? 0;
        }

        public override void Devote(SpawnedNpc npc) => _partners[npc] = _who;

        internal override void Fell(SpawnedNpc npc)
        {
            ushort by = _game._slayer;
            var slayer = _game._striker;
            _game.Quests!.Falls(npc);
            _game.Quests.Later(() =>
            {
                With(by, null, () => Tell(npc, by != 0, slayer));
                _partners.Remove(npc);
            });
        }

        // ---- speech

        private void Do(Deed deed, Action<BinaryWriter> body)
        {
            if (_visitors.ContainsKey(_who)) _game.Ear?.Do(_who, deed, body);
        }

        public override void Speak(SpawnedNpc npc, string words, Speech how)
        {
            words = words.Trim();
            if (words.Length == 0) return;
            string line = how == Speech.Emote ? $"{npc.Name} {words}" : words;
            if (npc == _spokenTo) Do(Deed.Heard, w => w.Write(line));
            var (kind, text) = how switch
            {
                Speech.Emote => (ChatKind.Emote, line),
                Speech.Say => (ChatKind.Say, $"{npc.Name} says, “{words}”"),
                _ => (ChatKind.Shout, $"{npc.Name} shouts, “{words}”"),
            };
            _game.Ear?.Told(At(npc), kind, text);
        }

        public override void Notice(SpawnedNpc npc, string text) => _game.Ear?.Told(At(npc), ChatKind.Emote, text);
        public override void Tell(string text) { if (!string.IsNullOrWhiteSpace(text)) Do(Deed.Tell, w => w.Write(text)); }
        public override void Announce(string text) { foreach (ushort id in _visitors.Keys) _game.Ear?.Do(id, Deed.Announce, w => w.Write(text)); }

        // ---- fights

        public override void Attack(SpawnedNpc npc)
        {
            if (!npc.IsAlive || _unseen.Contains(npc) || Body is not { } body || !body.Engine.CanFight) return;
            _game.Provoke(npc);
            if (Mob(npc) is { IsAlive: true } mob) body.Engine.Anger(mob);
        }

        public override void Calm(SpawnedNpc npc)
        {
            if (Mob(npc) is { } mob)
            {
                foreach (var f in _game._fighters.Values) f.Engine.Forget(mob);
                mob.Aggroed = mob.AggroPet = false;
            }
            _game.EndQuarrel(npc);
        }

        public override void Cast(SpawnedNpc npc, int spell, SpawnedNpc? target)
        {
            if (target != null || MobClassDatabase.Spell(spell) is null) { base.Cast(npc, spell, target); return; }
            _game.Act(npc.Id, AvatarAnimState.Cast);
            Do(Deed.Cast, w => { w.Write(spell); w.Write(npc.Number); w.Write(npc.Name); w.Write(Math.Max(1, npc.Def.Level)); });
        }

        // ---- the player

        private static readonly QuestVisitor Nobody = new() { Hp = 0 };
        private QuestVisitor Asked => Visitor ?? Nobody;
        private int Count(int item) => Asked.Held.GetValueOrDefault(item);

        public override IReadOnlyList<int> Players => _visitors.Keys.Where(_game._fighters.ContainsKey).Select(id => (int)id).ToList();
        public override bool IsShared => true;
        public override int Who => _who;
        public override IEnumerable<int> AngryAt(SpawnedNpc npc) => Mob(npc) is { IsAlive: true, Aggroed: true } mob
            ? _game._fighters.Values.Where(f => _visitors.ContainsKey(f.Id) && (mob.Holder == f.Engine || mob.Threat.ContainsKey(f.Engine) || mob.PetThreat.ContainsKey(f.Engine))).Select(f => (int)f.Id).ToList() : [];
        public override T As<T>(int player, Func<T> act)
        {
            (ushort who, bool held) = (_who, _held);
            (_who, _held) = ((ushort)player, true);
            try { return act(); }
            finally { (_who, _held) = (who, held); }
        }
        public override int PlayerNumber => 2 + (int)(PlayerName.Aggregate(2166136261u, (sum, letter) => (sum ^ char.ToLowerInvariant(letter)) * 16777619u) >> 2);
        public override string PlayerName => Body?.Name ?? "";
        /// <summary>What a player told on arriving may be out of date.</summary>
        public override int Level => Math.Max(Asked.Level, Body?.Engine.Player.Level ?? 0);
        public override int Race => Asked.Race;
        public override int Class => Asked.Class;
        public override int Deity => Asked.Deity;
        public override int Gender => Asked.Gender;
        public override bool InDebugMode => Asked.Debug;
        public override bool PlayerAlive => Body is { Engine.CanFight: true } && Visitor != null;
        public override int PlayerHp => Asked.Hp;
        public override int PlayerMaxHp => Asked.MaxHp;
        public override int Companions => Asked.Companions;
        public override bool InParty => IsCopy || Companions > 0 || Asked.InRaid || _game.HasCompany(_who);
        public override EqPlace PlayerPlace => Body is { } b ? ToEq(b.At, 0) : new EqPlace(1e6f, 1e6f, 1e6f, 0);
        public override int Tongue => Asked.Tongue;
        public override int Speaks(int language) => Asked.Languages.GetValueOrDefault(language);
        public override int SkillOf(int eqSkill) => Asked.Skills.GetValueOrDefault(eqSkill);
        public override bool Has(int item) => Count(item) > 0;

        public override void Give(int item, int count)
        {
            if (count <= 0 || Visitor == null) return;
            Asked.Held[item] = Count(item) + count;
            int used = _game.SpentOf(item);
            Do(Deed.Give, w => { w.Write(item); w.Write(count); w.Write(used); });
        }

        public override bool Take(int item)
        {
            if (Count(item) <= 0) return false;
            Asked.Held[item] = Count(item) - 1;
            Do(Deed.Take, w => w.Write(item));
            return true;
        }

        public override void AddCopper(int copper)
        {
            if (Visitor != null) Asked.Held[0] = Count(0) + copper;
            Do(Deed.Copper, w => w.Write(copper));
        }

        public override void AddExperience(int xp) => Do(Deed.Experience, w => w.Write(xp));
        public override void AddExperiencePercent(int percent, int level) => Do(Deed.ExperiencePercent, w => { w.Write(percent); w.Write(level); });
        public override void HurtPlayer(int damage) => Do(Deed.Hurt, w => w.Write(damage));
        public override void FollowDiscord(bool follows) => Do(Deed.FollowDiscord, w => w.Write(follows));
        public override void SetPlayerHp(int hp) => Do(Deed.SetHp, w => w.Write(hp));
        public override void CastOnPlayer(int spell) => Do(Deed.Spell, w => w.Write(spell));
        public override void Move(int zone, EqPlace to)
        {
            // What the player takes along has to be there first.
            TellMemories();
            Do(Deed.Move, w => WritePlace(w, zone, to));
        }
        public override void BindHere(int zone, EqPlace to) => Do(Deed.Bind, w => WritePlace(w, zone, to));
        public override void Rewarded(QuestGift gift) { }
        public override void Keep(SpawnedNpc npc, int[] items) => Do(Deed.Keep, w => { w.Write((byte)items.Length); foreach (int item in items) w.Write(item); });
        public override void HoldingChanged(SpawnedNpc npc)
        {
            // What a player gave has left their character, so the zone is kept in the same moment.
            _game.Changed = true;
            _game.Ear?.Holds(npc);
        }

        private static void WritePlace(BinaryWriter w, int zone, EqPlace to) { w.Write(zone); w.Write(to.X); w.Write(to.Y); w.Write(to.Z); w.Write(to.Heading); }

        public override int Standing(int faction) => Asked.Standings.GetValueOrDefault(faction);
        public override int StandingWith(SpawnedNpc npc) => Standing(FactionTable.Primary(npc.Def.FactionGroup));

        public override void ChangeStanding(int faction, int amount)
        {
            if (Visitor != null) Asked.Standings[faction] = Standing(faction) + amount;
            Do(Deed.Standing, w => { w.Write(faction); w.Write(amount); });
        }

        public override QuestMemory Memory => Asked.Memory;

        // ---- things

        private readonly Dictionary<int, (GroundThing Thing, Vector3 At)> _shown = new();
        private int _things;

        internal GroundThing? ThingOf(int number) => _shown.TryGetValue(number, out var found) ? found.Thing : null;
        internal IReadOnlyList<(int Number, int Item, Vector3 At)> Shown => _shown.Select(s => (s.Key, s.Value.Thing.Item, s.Value.At)).ToList();

        protected override void Show(GroundThing thing, Vector3 at)
        {
            _shown[++_things] = (thing, at);
            _game.Ear?.Laid(_things, thing.Item, at);
        }

        protected override void Hide(GroundThing thing)
        {
            foreach (int number in _shown.Where(s => s.Value.Thing == thing).Select(s => s.Key).ToList())
            {
                _shown.Remove(number);
                _game.Ear?.Lifted(number);
            }
        }

        public override void UseDoor(int door, bool open) => _game.Ear?.UseDoor(door, open);
    }
}
