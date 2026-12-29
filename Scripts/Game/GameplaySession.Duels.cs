using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Net;
using CampCheck.UI;

namespace CampCheck;

// Duels with other players. The other one is a creature to this game's combat, whose own game says how they are.
// docs/reference/online.md.
public partial class GameplaySession
{
    private const float DuelStateSeconds = .25f;
    internal InvitePrompt DuelPrompt { get; } = new(.7f);
    private ushort _foeId;
    private float _duelTellIn;
    private string _duelTold = "";

    private void ShareDuels(OnlineClient net)
    {
        AddChild(DuelPrompt);
        DuelPrompt.Answered += AnswerDuel;
        net.Dueled += HearDuel;
        Combat.DuelLost += YieldDuel;
        WentOffline += () => net.Dueled -= HearDuel;
    }

    /// <summary>The fighter behind a target: a creature, the foe of a duel, or a rival.</summary>
    private CombatMob? MobAt(SpawnedNpc? npc)
        => npc == null ? null : _combatMobs.GetValueOrDefault(npc.Id) ?? (Combat.Foe is { } foe && foe.DefId == npc.Id ? foe : _rivals.Values.Concat(_rivalPets.Values).FirstOrDefault(r => r.DefId == npc.Id));

    private void DuelWith(SpawnedNpc? actor)
    {
        if (Online is not { } net) { ShowMessage("You need another player for a duel."); return; }
        if (_peers.FirstOrDefault(p => p.Value.Actor == actor) is not { Value: not null, Key: var id }) { ShowMessage("Target another player to duel them."); return; }
        DuelPrompt.Hide();
        net.Tell(Msg.DuelAsk, w => w.Write(id));
    }

    private void AnswerDuel(bool fights)
    {
        DuelPrompt.Hide();
        Online?.Tell(Msg.DuelAnswer, w => w.Write(fights));
    }

    private void YieldDuel() => Online?.Tell(Msg.DuelYield, _ => { });

    private void HearDuel(Msg kind, BinaryReader r)
    {
        if (!IsInstanceValid(DuelPrompt)) return;
        switch (kind)
        {
            case Msg.DuelOffer:
                string from = r.ReadString();
                if (from == "") DuelPrompt.Hide();
                else if (Social.Ignores(from)) AnswerDuel(false);
                else DuelPrompt.Ask($"{from} challenges you to a duel", "Nobody dies or loses anything", "Fight", "Decline");
                break;
            case Msg.DuelBegun: BeginDuel(r.ReadUInt16()); break;
            case Msg.DuelEnd: EndDuel(); break;
            case Msg.DuelState when Combat.Foe is { } foe:
                ReadCondition(foe, r);
                break;
            case Msg.DuelBlow when Combat.Foe is { } striker: ReceiveBlow(striker, r); break;
        }
    }

    private void ReadCondition(CombatMob foe, BinaryReader r)
    {
        int hp = r.ReadInt32(), maxHp = r.ReadInt32(), armor = r.ReadInt32();
        int[] resists = Enumerable.Range(0, CombatEngine.Resists).Select(_ => r.ReadInt32()).ToArray();
        CombatEngine.Learn(foe, hp, maxHp, armor, resists);
        foe.Effects.Clear();
        for (int n = r.ReadByte(); n > 0; n--) foe.Effects.Add(SharedZone.ReadEffect(r));
        if (Target?.Id == foe.DefId) UpdateTargetFrame();
    }

    private void ReceiveBlow(CombatMob from, BinaryReader r)
    {
        var kind = (DuelBlow)r.ReadByte();
        switch (kind)
        {
            case DuelBlow.OnPet | DuelBlow.Hit: Combat.PetStruckBy(from, Math.Clamp(r.ReadInt32(), 0, 100_000), r.ReadBoolean(), r.ReadBoolean(), r.ReadSource()); break;
            case DuelBlow.OnPet | DuelBlow.Enchant: Combat.PetEnchantedBy(from, SharedZone.ReadEffect(r)); break;
            case DuelBlow.OnPet | DuelBlow.Dispel: Combat.PetDispelledBy(from, r.ReadShort(200)); break;
            case DuelBlow.Hit: Combat.StruckBy(from, Math.Clamp(r.ReadInt32(), 0, 100_000), r.ReadBoolean(), r.ReadBoolean(), r.ReadSource()); break;
            case DuelBlow.Enchant: Combat.EnchantedBy(from, SharedZone.ReadEffect(r)); break;
            case DuelBlow.Dispel: Combat.DispelledBy(from, r.ReadShort(200)); break;
            case DuelBlow.Heal: Character.Heal(Math.Clamp(r.ReadInt32(), 0, 100_000)); break;
        }
        _hudTimer = 1f;
    }

    private void BeginDuel(ushort id)
    {
        DuelPrompt.Hide();
        if (!_peers.TryGetValue(id, out var peer)) { YieldDuel(); return; }
        _foeId = id;
        _duelTold = "";
        _duelTellIn = 0f;
        Combat.BeginDuel(CombatEngine.MakeFoe(_nextMobId++, peer.Actor.Id, PersonOf(id, peer.Look)));
        PlaceFoe();
        MarkFoe(peer.Actor, true);
        SelectTarget(null);
        SelectTarget(peer.Actor);
    }

    private void EndDuel()
    {
        if (Combat.Foe is not { } foe) return;
        Combat.EndDuel();
        _world.Player?.SetCombat(Combat.IsAutoAttacking);
        if (_peers.TryGetValue(_foeId, out var peer)) MarkFoe(peer.Actor, IsHostile(_foeId));
        if (Target?.Id == foe.DefId) UpdateTargetFrame();
        _hudTimer = 1f;
    }

    private void MarkFoe(SpawnedNpc actor, bool hostile)
    {
        actor.Def.IsAttackable = hostile;
        Actors.RefreshLabel(actor);
    }

    private void PlaceFoe()
    {
        if (Combat.Foe is not { } foe || !_peers.TryGetValue(_foeId, out var peer)) return;
        (foe.X, foe.Y, foe.Z, foe.Yaw) = (peer.Actor.WorldX, peer.Actor.WorldY, peer.Actor.WorldZ, peer.Actor.Yaw);
    }

    /// <summary>Tells the foe's game how the player is, whenever that changes.</summary>
    private void TickDuel(float dt)
    {
        if (Combat.Foe is not { } foe) return;
        PlaceFoe();
        CombatEngine.FadeEffects(foe, dt);
        if ((_duelTellIn -= dt) > 0f) return;
        _duelTellIn = DuelStateSeconds;
        TellCondition(Msg.DuelState, ref _duelTold);
    }

    /// <summary>What another player's game has to know to roll against this one, when it has changed.</summary>
    private void TellCondition(Msg kind, ref string told)
    {
        var (armor, resists) = Combat.Defenses();
        var on = Character.ActiveEffects.Where(e => !e.IsWorn).Take(MostShown).ToList();
        string now = $"{Character.Hp} {Character.MaxHp} {armor} {string.Join(',', resists)} {string.Join('|', on.Select(e => $"{e.Id} {e.Rune} {(e.DurationSeconds > 0f ? (int)((Clock / 1000.0 + e.RemainingSeconds) / 6) : 0)}"))}";
        if (now == told) return;
        told = now;
        Online?.Tell(kind, w =>
        {
            w.Write(Character.Hp); w.Write(Character.MaxHp); w.Write(armor);
            foreach (int resist in resists) w.Write(resist);
            w.Write((byte)on.Count);
            foreach (var effect in on) SharedZone.WriteEffect(w, effect);
        });
    }

    /// <summary>Sends a blow to the foe. False when it is meant for a creature.</summary>
    private bool TellFoe(CombatMob mob, DuelBlow kind, Action<BinaryWriter> body)
    {
        if (TellRival(mob, kind, body)) return true;
        if (!mob.IsDuelist) return false;
        if (mob == Combat.Foe) Online?.Tell(Msg.DuelBlow, w => { w.Write((byte)kind); body(w); });
        return true;
    }
}
