using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Items;

namespace CampCheck.Net;

/// <summary>
/// The most that anybody can do to a creature, by level. The limits are far above what good players reach, because a wrong suspicion is worse
/// than a small cheat that goes unseen. They come from the spells and items themselves, so a new spell raises them by itself.
/// </summary>
internal static class FightLimits
{
    /// <summary>From here on warriors, rogues and rangers can end a weaker creature with a single blow.</summary>
    private const int DeadlyFrom = 55, DeadlyLevel = 58, DeadlyDamage = 32000;
    /// <summary>Mana Burn and Lifeburn, which need a long time to come back.</summary>
    internal const int BurnFrom = 59, BurnDamage = 12_000;
    internal const float BurnSeconds = 45f;
    internal const int Most = ClassicLeveling.LastLevel;

    private sealed record Table(int[] Spell, int[] Tick);

    private static readonly Lazy<Table> Tables = new(() =>
    {
        var (spell, tick) = (new int[Most + 1], new int[Most + 1]);
        var items = SpellsOf(ItemDatabase.All).ToList();
        for (int level = 1; level <= Most; level++)
        {
            foreach (var ability in AbilityDatabase.All)
            {
                if (ability.Level > level) continue;
                spell[level] = Math.Max(spell[level], (int)ability.DamageAt(level));
                tick[level] = Math.Max(tick[level], ability.Spell is { IsBeneficial: false } harm ? Tick(harm, level) : ability.IsDebuff ? -ability.HpPerTick : 0);
            }
            // Anybody can use an item, whatever its spell would ask of a caster.
            foreach (var one in items) tick[level] = Math.Max(tick[level], Tick(one, level));
        }
        return new(spell, tick);

        static int Tick(MobSpell spell, int level) => -(SpellEffects.Build(spell, level, level, onPlayer: false, new Random(1))?.HpPerTick ?? 0);
    });

    private static IEnumerable<MobSpell> SpellsOf(IEnumerable<ItemDef> items)
        => items.SelectMany(i => new[] { i.Click?.SpellId ?? 0, i.Proc?.SpellId ?? 0 }).Where(s => s > 0).Distinct().Select(CombatEngine.ProcSpell).OfType<MobSpell>();

    /// <summary>The hardest spell in the things that a character has.</summary>
    internal static int Magic(int level, IEnumerable<string> things)
        => 3 * SpellsOf(things.Distinct().Select(ItemDatabase.Get).OfType<ItemDef>()).Select(s => ClassSpells.Direct(s, At(level)).Damage).DefaultIfEmpty(0).Max();

    private static readonly Lazy<int> StrongestItem = new(() => Magic(Most, ItemDatabase.All.Select(i => i.Id)));
    /// <summary>The same for somebody whose things the server does not know yet.</summary>
    internal static int AnyItem => StrongestItem.Value;

    /// <summary>On another thread, before the first player fights.</summary>
    internal static void Warm() { _ = Tables.Value; _ = AnyItem; }

    private static int At(int level) => Math.Clamp(level, 1, Most);

    /// <summary>One blow, spell or shot, with every bonus and luck there is. Spells that sit in an item come on top, see <see cref="Magic"/>.</summary>
    internal static int Blow(int level)
    {
        level = At(level);
        int melee = 200 + 40 * level + Math.Max(0, level - 50) * 220;
        // Focus items, critical blasts and a bard's instrument multiply.
        return Math.Max(melee, Tables.Value.Spell[level] * 3);
    }

    /// <summary>All blows of one player, their pets and their charmed creature against one creature, for each second of a longer time.</summary>
    internal static int PerSecond(int level)
    {
        level = At(level);
        return 40 + 9 * level + Math.Max(0, level - 50) * 90;
    }

    /// <summary>What a spell does every six seconds.</summary>
    internal static int Tick(int level) => 60 + Tables.Value.Tick[At(level)] * 3;

    internal static bool MayKillAtOnce(int level, int foe, int amount) => level >= DeadlyFrom && foe <= DeadlyLevel && amount <= DeadlyDamage;

    /// <summary>The hardest blow with the weapons that a character has. Much closer than <see cref="Blow"/>, but only a save tells it.</summary>
    internal static int Melee(CharacterState who, IEnumerable<string> things)
    {
        var weapons = things.Distinct().Select(ItemDatabase.Get).OfType<ItemDef>().Select(i => i.WeaponDamage + i.Element.Amount + i.Bane.Amount).OrderDescending().Take(2).ToList();
        // A bow and its arrow count together. Fists and kicks grow with the level.
        int strength = Math.Max(weapons.Sum(), 12 + who.Level) + 10;
        // A stab in the back takes the dagger several times over.
        if (who.Class == ClassId.Rogue) strength = (int)(strength * (2f + 252 * .02f));
        // Twice for luck, three times for practice from level 51, then a crippling blow, a discipline and a holy one.
        double most = strength * 2.0 * (who.Level > 50 ? 3 : 2.1) * (who.Level >= 12 ? 2.9 : 1) * (who.Level > 50 ? 2.2 : 1.2) + 60 + who.Level * 3;
        return (int)most;
    }
}
