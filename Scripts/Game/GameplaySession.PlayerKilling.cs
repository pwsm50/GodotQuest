using CampCheck.Game.Combat;
using CampCheck.Game.Items;
using CampCheck.Net;
using CampCheck.UI;

namespace CampCheck;

// Fights with other players outside of duels. The server says whom the player may attack. docs/reference/player-killing.md.
public partial class GameplaySession
{
    private readonly HashSet<ushort> _rivalIds = [];
    private readonly Dictionary<ushort, CombatMob> _rivals = new();
    private (PlayerKilling Rule, bool Red)? _killing;
    private string _conditionTold = "";
    private float _conditionIn;
    private double _refusedAt;

    /// <summary>Others can attack the player.</summary>
    internal bool IsRed => _killing is { Red: true };
    internal IEnumerable<CombatMob> Rivals => _rivals.Values;

    private void ShareKilling(OnlineClient net)
    {
        net.Quarrelled += HearKilling;
        TreeExiting += () => net.Quarrelled -= HearKilling;
    }

    private bool IsHostile(ushort id) => Combat.Foe?.DefId == PeerPrefix + id || _rivals.ContainsKey(id);

    private void HearKilling(Msg kind, BinaryReader r)
    {
        if (!IsInstanceValid(Chat)) return;
        switch (kind)
        {
            case Msg.Rivals:
                var now = ((PlayerKilling)r.ReadByte(), r.ReadBoolean());
                _rivalIds.Clear();
                for (int n = r.ReadUInt16(); n > 0; n--) _rivalIds.Add(r.ReadUInt16());
                Announce(_killing, _killing = now);
                _conditionTold = "";
                _conditionIn = 0f;
                MatchRivals();
                break;
            case Msg.RivalState when _rivals.TryGetValue(r.ReadUInt16(), out var rival):
                ReadCondition(rival, r);
                break;
            case Msg.RivalBlow when _rivals.TryGetValue(r.ReadUInt16(), out var striker): ReceiveBlow(striker, r); break;
            case Msg.RivalFall:
                string name = r.ReadString();
                int copper = Math.Clamp(r.ReadInt32(), 0, int.MaxValue - Combat.CoinsCopper);
                Combat.AddCoins(copper);
                Say(ChatKind.Combat, $"You have slain {name}!");
                if (copper > 0) Say(ChatKind.Loot, $"You take {Currency.Format(copper)} from {name}.");
                WorldChanged?.Invoke();
                break;
        }
    }

    private void Announce((PlayerKilling Rule, bool Red)? was, (PlayerKilling Rule, bool Red)? now)
    {
        if (was == now || now is not { } rule) return;
        if (rule.Red) Say(ChatKind.System, rule.Rule == PlayerKilling.Everyone
            ? "On this server players can attack each other, up to four levels apart. Type /pvp for the rules."
            : "You follow Discord. Others who do can attack you, up to four levels apart. Type /pvp for the rules.");
        else if (was is { Red: true }) Say(ChatKind.System, "Other players can no longer attack you.");
    }

    private void TellKillingRules()
    {
        if (_killing is not { } now)
        {
            Say(ChatKind.System, Character.FollowsDiscord ? "You follow Discord. That counts on a server that allows it." : "You keep to Order. Nobody can attack you outside of a duel.");
            return;
        }
        Say(ChatKind.System, now.Rule switch
        {
            PlayerKilling.Off => "On this server players fight each other in duels only.",
            PlayerKilling.Everyone => "On this server players from level 6 can attack each other, up to four levels apart.",
            _ => "On this server only those who follow Discord can attack each other, up to four levels apart. Give the Tome of Order and Discord to a Priest of Discord to join them. Ask the priest to read the tome to go back.",
        });
        Say(ChatKind.System, now.Red ? "You can be attacked. Whoever kills you takes the coin you carry. Your belongings stay on your corpse and you lose no experience." : "Nobody can attack you outside of a duel.");
    }

    /// <summary>The Priest of Discord takes the player in or lets them go.</summary>
    private void FollowDiscord(bool follows)
    {
        if (Character.FollowsDiscord == follows) return;
        Character.FollowsDiscord = follows;
        if (Online == null || _killing is { Rule: PlayerKilling.Off })
            Say(ChatKind.System, follows ? "You follow Discord now. Players fight each other only on a server that allows it, so nothing else changes here." : "You keep to Order again.");
        WorldChanged?.Invoke();
    }

    /// <summary>The server may speak of somebody before they appear, and the other way around.</summary>
    private void MatchRivals()
    {
        foreach (var (id, rival) in _rivals.ToList())
        {
            if (_rivalIds.Contains(id) && _peers.TryGetValue(id, out var still) && still.Look.Level == rival.Level) continue;
            _rivals.Remove(id);
            Combat.RemoveRival(rival);
            if (_peers.TryGetValue(id, out var peer)) MarkFoe(peer.Actor, IsHostile(id));
            if (Target?.Id == rival.DefId) UpdateTargetFrame();
        }
        foreach (ushort id in _rivalIds)
        {
            if (_rivals.ContainsKey(id) || !_peers.TryGetValue(id, out var peer)) continue;
            var rival = _rivals[id] = CombatEngine.MakeFoe(_nextMobId++, peer.Actor.Id, PersonOf(id, peer.Look), rival: true);
            Combat.AddMob(rival);
            MarkFoe(peer.Actor, true);
            if (Target?.Id == rival.DefId) UpdateTargetFrame();
        }
        PlaceRivals();
    }

    private void PlaceRivals()
    {
        foreach (var (id, rival) in _rivals)
            if (_peers.TryGetValue(id, out var peer)) (rival.X, rival.Y, rival.Z, rival.Yaw) = (peer.Actor.WorldX, peer.Actor.WorldY, peer.Actor.WorldZ, peer.Actor.Yaw);
    }

    private void TickRivals(float dt)
    {
        if (_rivals.Count == 0 && _rivalIds.Count == 0) return;
        MatchRivals();
        foreach (var rival in _rivals.Values) CombatEngine.FadeEffects(rival, dt);
        if (_rivals.Count == 0 || (_conditionIn -= dt) > 0f) return;
        _conditionIn = DuelStateSeconds;
        TellCondition(Msg.RivalState, ref _conditionTold);
    }

    /// <summary>Sends a blow to a rival. False when it is meant for somebody else.</summary>
    private bool TellRival(CombatMob mob, DuelBlow kind, Action<BinaryWriter> body)
    {
        if (!mob.IsRival) return false;
        if (_rivals.FirstOrDefault(r => r.Value == mob) is not { Value: not null, Key: var id }) return true;
        Combat.EngageRival(mob);
        Online?.Tell(Msg.RivalBlow, w => { w.Write(id); w.Write((byte)kind); body(w); });
        return true;
    }

    /// <summary>Whether another player struck the last blow. Their game gets the coin, which leaves this one.</summary>
    private bool FellToRival()
    {
        if (!Combat.SlainByRival(out var slayer)) return false;
        foreach (var rival in _rivals.Values) rival.EngagedUntil = 0;
        if (slayer == null || _rivals.FirstOrDefault(r => r.Value == slayer) is not { Value: not null, Key: var id }) return true;
        int copper = Combat.CoinsCopper;
        if (copper > 0) Combat.TrySpendCoins(copper);
        Online?.Tell(Msg.RivalFall, w => { w.Write(id); w.Write(copper); });
        return true;
    }

    /// <summary>Those who keep to Order cannot help those who follow Discord. The server would not pass it on.</summary>
    private bool MayHelp(ushort id)
    {
        if (IsRed || !_peers.TryGetValue(id, out var peer) || !peer.Look.Red) return true;
        double now = Godot.Time.GetTicksMsec() / 1000.0;
        if (now > _refusedAt + 5) Say(ChatKind.System, $"Your spells cannot help {peer.Look.Name}, who follows Discord.");
        _refusedAt = now;
        return false;
    }
}
