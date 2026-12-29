using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Net;
using CampCheck.UI;
using CampCheck.World;

namespace CampCheck;

// Groups and raids with real people, and help between them. The server keeps who is with whom, over all zones.
// This game shows it and asks for changes. docs/online-play.md.
public partial class GameplaySession
{
    private const float VitalsSeconds = .5f;
    private const int MostShown = 40;

    /// <summary>Stand for the other players in the windows of the group and raid, and as friends in fights.</summary>
    private readonly Dictionary<ushort, CharacterState> _persons = new();
    /// <summary>Where those are who are in another zone.</summary>
    private readonly Dictionary<CharacterState, string> _elsewhere = new();
    /// <summary>How somebody is, as the others in their group know it.</summary>
    private sealed class Vitals
    {
        private (int, int, int, int, int, int) _sent;
        private string _effects = "-";

        internal void Forget() => (_sent, _effects) = (default, "-");

        internal void Tell(CharacterState who, Action<Action<BinaryWriter>> send)
        {
            var now = (Hp: who.TrueHp, who.MaxHp, who.Mana, who.MaxMana, who.Endurance, who.MaxEndurance);
            var on = who.ActiveEffects.Where(e => !e.IsWorn).Take(MostShown).ToList();
            // Renewing an effect moves its end, and waiting does not.
            string effects = string.Join('|', on.Select(e => $"{e.Id} {(e.DurationSeconds > 0f ? (int)((Clock / 1000.0 + e.RemainingSeconds) / 6) : 0)}"));
            if (now == _sent && effects == _effects) return;
            bool changed = effects != _effects;
            (_sent, _effects) = (now, effects);
            send(w =>
            {
                w.Write(now.Hp); w.Write(now.MaxHp); w.Write(now.Mana); w.Write(now.MaxMana); w.Write(now.Endurance); w.Write(now.MaxEndurance);
                w.Write((sbyte)(changed ? on.Count : -1));
                if (changed) foreach (var e in on) SharedZone.WriteEffect(w, new ActiveEffect { Id = e.Id, Name = e.Name, IsDebuff = e.IsDebuff, DurationSeconds = e.DurationSeconds, RemainingSeconds = e.RemainingSeconds, IconGlyph = e.IconGlyph });
            });
        }
    }

    private readonly Vitals _vitals = new();
    private float _vitalsIn;
    private bool _farOffer;

    internal CharacterState? PersonForTest(string name) => _peers.Where(p => p.Value.Look.Name == name).Select(p => PersonOf(p.Key, p.Value.Look)).FirstOrDefault();
    internal string? WhereForTest(string name) => _elsewhere.FirstOrDefault(e => e.Key.Name == name).Value;

    private void ShareParties(OnlineClient net)
    {
        Parties.Far = (act, who, member, second, number) =>
        {
            AskParty(act, member?.Name ?? "", second, number, BotOf(who)?.Id ?? 0);
            return false;
        };
        // The server decides whose loot it is, and who shares the experience.
        Loot.Roster = null;
        Combat.Sharers = null;
        net.Partied += HearParty;
        WentOffline += () => net.Partied -= HearParty;
        _partyUi.Whereabouts = member => _elsewhere.TryGetValue(member, out string? zone) ? zone == "" ? "Disconnected" : ZoneNames.Of(zone) : null;
    }

    private void AskParty(PartyAct act, string name = "", string second = "", int number = 0, ushort bot = 0)
        => TellFor(bot, Msg.PartyAsk, w => { w.Write((byte)act); w.Write(name); w.Write(second); w.Write(number); });

    /// <summary>The one object that stands for a player here, whatever names them.</summary>
    private CharacterState PersonOf(ushort id, PlayerLook look)
    {
        if (id == Online?.Id) return Character;
        if (BotOf(id) is { } bot) return bot.State;
        if (_persons.TryGetValue(id, out var known) && known.Name == look.Name)
        {
            if (known.Level != look.Level) known.SetLevel(Math.Clamp((int)look.Level, 1, ClassicLeveling.LastLevel));
            return known;
        }
        return _persons[id] = StandIn(look);
    }

    private Peer? PeerOf(CharacterState person)
    {
        foreach (var (id, peer) in _peers) if (_persons.GetValueOrDefault(id) == person) return peer;
        return null;
    }

    private CharacterState? PersonAt(Game.Content.SpawnedNpc? actor)
    {
        if (actor == null) return null;
        foreach (var (id, peer) in _peers) if (peer.Actor == actor) return PersonOf(id, peer.Look);
        return null;
    }

    private CombatEngine FriendOf(ushort id, Peer peer)
    {
        if (peer.Engine is { } known) return known;
        var engine = peer.Engine = new CombatEngine(PersonOf(id, peer.Look), Combat);
        engine.SetPlayerPosition(peer.Actor.WorldX, peer.Actor.WorldY, peer.Actor.WorldZ);
        engine.Aid = new FarAid(this, id);
        return engine;
    }

    private void HearParty(Msg kind, BinaryReader r)
    {
        if (!IsInstanceValid(Chat)) return;
        switch (kind)
        {
            case Msg.Party: ReceiveParty(r); break;
            case Msg.PartyVitals:
                ushort whose = r.ReadUInt16();
                int hp = r.ReadInt32(), maxHp = r.ReadInt32(), mana = r.ReadInt32(), maxMana = r.ReadInt32();
                int stamina = r.ReadInt32(), maxStamina = r.ReadInt32(), count = r.ReadSByte();
                var on = count < 0 ? null : Enumerable.Range(0, count).Select(_ => SharedZone.ReadEffect(r)).ToList();
                if (!_persons.TryGetValue(whose, out var person)) break;
                person.Mirror(hp, maxHp, mana, maxMana);
                person.MirrorStamina(stamina, maxStamina);
                if (on != null) person.MirrorEffects(on);
                break;
            case Msg.PartyOffer:
                string from = r.ReadString();
                bool raid = r.ReadBoolean();
                string detail = r.ReadString();
                if (from == "")
                {
                    if (_farOffer) Say(ChatKind.System, "That invitation is no longer open.");
                    _farOffer = false;
                    Invitation.Hide();
                    break;
                }
                _farOffer = true;
                if (Social.Ignores(from)) { AnswerFar(false); break; }
                Invitation.Ask(from, raid, detail);
                break;
            case Msg.Aid: ReceiveAid(r); break;
        }
    }

    private bool AnswerFar(bool join)
    {
        if (!_farOffer) return false;
        _farOffer = false;
        Invitation.Hide();
        Online?.Tell(Msg.PartyAnswer, w => w.Write(join));
        return true;
    }

    private void ReceiveParty(BinaryReader r)
    {
        _elsewhere.Clear();
        List<CharacterState> People()
        {
            var all = new List<CharacterState>();
            for (int n = r.ReadByte(); n > 0; n--)
            {
                ushort id = r.ReadUInt16();
                var person = PersonOf(id, PlayerLook.Read(r));
                string zone = r.ReadString();
                if (zone != _world.Place && person != Character) _elsewhere[person] = zone;
                all.Add(person);
            }
            return all;
        }
        bool raid = r.ReadBoolean();
        var own = People();
        var others = Enumerable.Range(0, r.ReadByte()).Select(_ => People()).ToList();
        if (!raid) Parties.Mirror(own, others, null, [], null, RaidLoot.Free, 100);
        else
        {
            var groups = Enumerable.Range(0, PartyRoster.RaidGroups).Select(_ => People()).ToList();
            var loose = People();
            ushort leader = r.ReadUInt16();
            Parties.Mirror(own, others, groups, loose, leader == Online?.Id ? Character : BotOf(leader)?.State ?? _persons.GetValueOrDefault(leader), (RaidLoot)r.ReadByte(), r.ReadInt32());
        }
        // The newcomers do not know how the player is.
        _vitals.Forget();
        foreach (var bot in _bots) bot.Told.Forget();
    }

    private void TickFarParties(float dt)
    {
        foreach (var (id, peer) in _peers)
        {
            var person = PersonOf(id, peer.Look);
            foreach (var effect in person.ActiveEffects) if (effect.DurationSeconds > 0f) effect.RemainingSeconds = Math.Max(.1f, effect.RemainingSeconds - dt);
            // Those who are not in the group are known only by how much of their health is left.
            if (!Parties.Allied(person)) person.Mirror(peer.Actor.CurrentHp <= 0 ? int.MinValue : peer.Actor.CurrentHp * person.MaxHp / 100, person.MaxHp, person.Mana, person.MaxMana);
            else if (peer.Actor.CurrentHp <= 0 && person.IsAlive) person.Mirror(int.MinValue, person.MaxHp, 0, person.MaxMana);
        }
        if ((_vitalsIn -= dt) > 0f) return;
        _vitalsIn = VitalsSeconds;
        if (Parties.Own != null || Parties.InRaid(Character)) _vitals.Tell(Character, body => Online?.Tell(Msg.PartyVitals, body));
        // This game already knows how its own test players are.
        foreach (var bot in _bots)
            if (bot.Band != null && bot.Band.Guests.Any(g => g != Character)) bot.Told.Tell(bot.State, body => TellFor(bot.Id, Msg.PartyVitals, body));
    }

    // ------------------------------------------------------------------------------------------------ help

    /// <summary>Sends a player's help to the game of whoever gets it.</summary>
    private sealed class FarAid(GameplaySession game, ushort to) : IFarAid
    {
        private void Send(CombatEngine by, AidKind kind, AbilityDef ability, Action<BinaryWriter> body)
        {
            if (game.MayHelp(to)) game.TellFor(game.BotIdOf(by), Msg.Aid, w => { w.Write(to); w.Write((byte)kind); w.Write(ability.Id); body(w); });
        }

        void IFarAid.Heal(CombatEngine by, AbilityDef ability, int amount) => Send(by, AidKind.Heal, ability, w => { w.Write(amount); w.Write(by.HasDistaff); });
        void IFarAid.Strengthen(CombatEngine by, AbilityDef ability, ActiveEffect effect) => Send(by, AidKind.Effect, ability, w => SharedZone.WriteEffect(w, effect));
        void IFarAid.Land(CombatEngine by, AbilityDef ability, float power, bool pulse, int healing, int longer, bool pet, int again)
            => Send(by, pet ? AidKind.PetSpell : AidKind.Spell, ability, w => { w.Write(power); w.Write(pulse); w.Write(healing); w.Write(longer); w.Write(again); w.Write(by.HasDistaff); });

        void IFarAid.Shield(CombatEngine by, bool begins) => Cover(by, begins ? AidKind.Shield : AidKind.Unshield);
        void IFarAid.ShieldBlow(CombatEngine from, CombatMob mob, int share)
            => Cover(from, AidKind.ShieldBlow, w => { w.Write((ushort)(game.Content.FindNpc(mob.DefId)?.Number ?? 0)); w.Write(mob.Name); w.Write(mob.Level); w.Write(share); });

        void IFarAid.Silk(CombatEngine by, SilkHelp what, int amount)
            => Cover(by, what switch { SilkHelp.Cocoon => AidKind.Cocoon, SilkHelp.Tie => AidKind.Tie, SilkHelp.Untie => AidKind.Untie, _ => AidKind.SilkShare }, w => w.Write(amount));

        internal void Cover(CombatEngine by, AidKind kind, Action<BinaryWriter>? body = null)
        {
            if (kind is not (AidKind.Shield or AidKind.Cocoon or AidKind.Tie) || game.MayHelp(to)) game.TellFor(game.BotIdOf(by), Msg.Aid, w => { w.Write(to); w.Write((byte)kind); body?.Invoke(w); });
        }

        internal bool IsPerson => game._peers.TryGetValue(to, out var peer) && peer.Look.Keeper == "";

        /// <summary>A teleport that takes them along, see GameplaySession.Wormhole.cs.</summary>
        internal void Port(AidKind kind, AbilityDef ability, float seconds) => Send(game.Combat, kind, ability, w => w.Write(seconds));
    }

    /// <summary>A warrior on another computer protects one of this game, or the other way round.</summary>
    private void ReceiveCover(CombatEngine other, CombatEngine own, AidKind kind, BinaryReader r)
    {
        switch (kind)
        {
            case AidKind.Shield:
                if ((own != Combat || _reviveTimer <= 0f) && own.TakeCover(other)) break;
                (other.Aid as FarAid)?.Cover(own, AidKind.ShieldRefused);
                break;
            case AidKind.Unshield: own.LoseCover(other); break;
            case AidKind.Cocoon: if (own != Combat || _reviveTimer <= 0f) own.WrapIn(other); break;
            case AidKind.Tie: own.TieTo(other); break;
            case AidKind.Untie: own.Untie(other, false); break;
            case AidKind.SilkShare: own.TakeShare(other, Math.Clamp(r.ReadInt32(), 0, 100_000)); break;
            case AidKind.ShieldRefused: own.ShieldRefused(other); break;
            case AidKind.ShieldBlow:
                var (number, name, level, share) = (r.ReadUInt16(), r.ReadShort(100), Math.Clamp(r.ReadInt32(), 1, 255), Math.Clamp(r.ReadInt32(), 0, 100_000));
                // Only those whom the warrior protects can pass their blows on. The last one may arrive just after the end.
                if (own.Shields != other) break;
                var npc = _tracks.GetValueOrDefault(number)?.Npc;
                own.TakeShieldBlow((npc != null ? _combatMobs.GetValueOrDefault(npc.Id) : null) ?? new CombatMob { Id = -1, Name = name, Level = level, IsAttackable = false }, share);
                break;
        }
    }

    private void ReceiveAid(BinaryReader r)
    {
        ushort from = r.ReadUInt16();
        var bot = BotOf(r.ReadUInt16());
        var helped = bot?.Engine ?? Combat;
        var kind = (AidKind)r.ReadByte();
        if (kind is >= AidKind.Shield and <= AidKind.SilkShare)
        {
            if (_peers.TryGetValue(from, out var other)) ReceiveCover(FriendOf(from, other), helped, kind, r);
            return;
        }
        if (AbilityDatabase.Get(r.ReadShort(100)) is not { TargetsSelfOrGroup: true } ability || !_peers.TryGetValue(from, out var peer) || !helped.Player.IsAlive || bot == null && _reviveTimer > 0f) return;
        if (kind >= AidKind.PortOpened)
        {
            // A test player only goes where its owner goes, and has no life to give.
            if (bot != null)
            {
                if (kind == AidKind.PortTaken && ability is { TargetType: AbilityTarget.Group, Destination: { } place } && ability.HasFlag("travel") && Parties.Of(bot.State)?.Members.Contains(PersonOf(from, peer.Look)) == true) SendAway(bot, place);
                return;
            }
            if (kind == AidKind.Sacrificed) TakeSacrifice(from, peer); else ReceivePort(from, peer, kind, ability, r.ReadFinite());
            return;
        }
        var friend = FriendOf(from, peer);
        bool pulse = false;
        switch (kind)
        {
            case AidKind.Heal:
                int healed = Math.Clamp(r.ReadInt32(), -100_000, 100_000);
                friend.SpinsFrom(r.ReadBoolean());
                helped.HealedBy(friend, ability, healed);
                break;
            case AidKind.Effect: friend.StrengthenFriend(helped, ability, SharedZone.ReadEffect(r)); break;
            case AidKind.PetSpell:
            case AidKind.Spell:
                float power = Math.Clamp(r.ReadFinite(), 0f, 10f);
                pulse = r.ReadBoolean();
                var (healing, longer) = (Math.Clamp(r.ReadInt32(), 0, 400), Math.Clamp(r.ReadInt32(), 0, 200));
                if (kind == AidKind.PetSpell)
                {
                    helped.LandOnPetFrom(friend, ability, power, healing, longer);
                    return;
                }
                int again = Math.Clamp(r.ReadInt32(), 0, 100);
                friend.SpinsFrom(r.ReadBoolean());
                helped.LandFrom(friend, ability, power, pulse, healing, longer, again);
                break;
        }
        if (!pulse) ShowAlly(ability, helped);
    }
}
