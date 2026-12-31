using System.Text.Json;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Tradeskills;

namespace CampCheck.Net;

/// <summary>What the server knows that a character has honestly come by since its last save. Main thread only.</summary>
internal sealed class Earnings
{
    /// <summary>A corpse can wait a while for its owner. What nobody has fetched by then does not excuse anything later.</summary>
    private const double KeepSeconds = 1800;
    private readonly List<(double At, string Item, int Count)> _items = [];
    private readonly List<(double At, long Amount)> _coins = [], _xp = [];

    internal void Item(double now, string? id, int count = 1) { if (id != null && count > 0) _items.Add((now, id, count)); }
    internal void Things(double now, InventoryItem? thing)
    {
        if (thing == null) return;
        Item(now, thing.Id, thing.Count);
        foreach (var inside in thing.Contents()) Item(now, inside.Id, inside.Count);
    }
    internal void Coins(double now, long copper) { if (copper > 0) _coins.Add((now, copper)); }
    internal void Xp(double now, long xp) { if (xp > 0) _xp.Add((now, xp)); }

    /// <summary>Takes that many of an item off the account. Returns how many of them nothing explains.</summary>
    internal int UseItem(string id, int count)
    {
        for (int i = 0; i < _items.Count && count > 0; i++)
        {
            if (_items[i].Item != id) continue;
            int used = Math.Min(count, _items[i].Count);
            count -= used;
            if (used == _items[i].Count) _items.RemoveAt(i--);
            else _items[i] = _items[i] with { Count = _items[i].Count - used };
        }
        return count;
    }

    internal long UseCoins(long copper) => Use(_coins, copper);
    internal long UseXp(long xp) => Use(_xp, xp);

    private static long Use(List<(double At, long Amount)> from, long amount)
    {
        while (amount > 0 && from.Count > 0)
        {
            long used = Math.Min(amount, from[0].Amount);
            amount -= used;
            if (used == from[0].Amount) from.RemoveAt(0);
            else from[0] = from[0] with { Amount = from[0].Amount - used };
        }
        return amount;
    }

    internal void Forget(double now)
    {
        _items.RemoveAll(i => now - i.At > KeepSeconds);
        _coins.RemoveAll(i => now - i.At > KeepSeconds);
        _xp.RemoveAll(i => now - i.At > KeepSeconds);
    }

    /// <summary>Everything that the server gives a player goes through here, as the message that brings it.</summary>
    /// <param name="who">For rewards that depend on the level.</param>
    internal void Hear(double now, byte[] data, CharacterState? who)
    {
        using var r = Wire.Open(data);
        switch ((Msg)r.ReadByte())
        {
            case Msg.Granted:
                var body = SharedBody.Read(r).What;
                foreach (var drop in body.Drops.Where(d => !Relic.Is(d.Id))) Things(now, drop);
                Coins(now, body.Copper);
                break;
            case Msg.Dropped:
                var news = (DropNews)r.ReadByte();
                if (news is not (DropNews.Yours or DropNews.Won)) break;
                var dropped = GameplaySession.ReadDropped(r, bound: news == DropNews.Won);
                Things(now, dropped.What);
                Coins(now, dropped.Copper);
                break;
            case Msg.PetGift:
                r.ReadUInt16(); r.ReadUInt16();
                Item(now, r.ReadString());
                break;
            case Msg.Deeds: foreach (byte[] part in Wire.Parts(data)) Hear(now, part, who); break;
            case Msg.Deed:
                switch ((Deed)r.ReadByte())
                {
                    case Deed.Give: Item(now, DroppedItems.FindId(r.ReadInt32()), Math.Max(1, r.ReadInt32())); break;
                    case Deed.Found: Item(now, DroppedItems.FindId(r.ReadInt32())); break;
                    case Deed.Copper: Coins(now, r.ReadInt32()); break;
                    case Deed.Experience: Xp(now, Experience.Paced(who?.Level ?? 1, r.ReadInt32(), RecoveryRates.ExperienceLately)); break;
                    case Deed.ExperiencePercent:
                        int percent = r.ReadInt32(), level = r.ReadInt32();
                        if (who != null) Xp(now, Experience.Paced(who.Level, ClassicLeveling.XpForLevel(who.Race, who.Class, Math.Clamp(level, 1, who.Level + 1)) * percent / 100, RecoveryRates.ExperienceLately));
                        break;
                }
                break;
            case Msg.TradeEnd:
                r.ReadInt32(); r.ReadString();
                Coins(now, r.ReadInt32());
                foreach (var thing in GameplaySession.ReadGoods(r.ReadText())) Things(now, thing);
                break;
            case Msg.StallSold:
                r.ReadString();
                var sold = StallRow.Read(r);
                Coins(now, (long)sold.Count * sold.Price);
                break;
            case Msg.StallBought:
                r.ReadString(); r.ReadString();
                var bought = StallRow.Read(r);
                Item(now, bought.Id, bought.Count);
                break;
            case Msg.Split:
                r.ReadString();
                Coins(now, r.ReadInt32());
                break;
            case Msg.RivalFall:
                r.ReadString();
                Coins(now, r.ReadInt32());
                break;
            case Msg.RivalGift:
                r.ReadString(); r.ReadString();
                Things(now, GameplaySession.ReadDropped(r.ReadText()));
                break;
        }
    }
}

/// <summary>Compares two saves of a character. docs/reference/anti-cheat.md.</summary>
internal static class SaveAudit
{
    /// <summary>What a save says the character has, and how fast it runs with that.</summary>
    /// <param name="Learned">All experience, with that in alternate advancement points.</param>
    /// <param name="Blow">The hardest blow with the weapons they have, see <see cref="FightLimits.Melee"/>.</param>
    internal sealed record Reading(CharacterSave Save, string Text, CharacterState? Who, Dictionary<string, int> Things, long Coins, long Learned, float Speed, int Blow, int Magic, List<string> Wrong);
    /// <summary>For the first save of a character. Everybody begins with nothing but what <see cref="Common"/> has.</summary>
    internal static Reading Nothing(CharacterDraft draft)
    {
        // Some begin with more of a skill than the first level lets them learn.
        var who = new CharacterState(draft);
        return new(new CharacterSave { Draft = draft, Level = 1, Skills = who.OwnSkills() }, "", who, [], 0, 0, CharacterState.BaseRunSpeedMetersPerSecond, 0, 0, []);
    }
    internal readonly record struct Finding(CheatKind Kind, CheatGrade Grade, string Text);

    private const long SlackCopper = 20_000, SlackCopperPerLevel = 5_000;
    /// <summary>Coins that somebody may have had for an item, against its value.</summary>
    private const double MostForItems = 1.3;
    /// <summary>The part of a level that may stay unexplained in an hour.</summary>
    private const double SlackLevel = .1;

    /// <summary>Any thread: works out everything about a save that takes a while.</summary>
    internal static Reading Read(string text, string id)
    {
        // Its own copy, because a character that is brought to life takes the bags of its save.
        var save = CharacterSave.Parse(text, id);
        var things = new Dictionary<string, int>();
        long coins = save.Copper;
        void Add(string? item, int count) { if (!string.IsNullOrEmpty(item) && count > 0) things[item] = things.GetValueOrDefault(item) + count; }
        void Put(InventoryItem? item)
        {
            if (item == null) return;
            Add(item.Id, item.Count);
            foreach (var inside in item.Contents()) Add(inside.Id, inside.Count);
        }
        void Pack(Inventory? pack)
        {
            if (pack == null) return;
            foreach (string one in pack.AllIds()) Add(one, 1);
            foreach (var one in (pack.Offer?.Contents() ?? []).Concat(pack.Handing?.Contents() ?? [])) Add(one.Id, one.Count);
            coins += (long)Math.Max(0, pack.OfferCopper) + Math.Max(0, pack.Pledge);
        }
        foreach (var (slot, item) in save.Gear) Add(item, Math.Max(1, save.GearCounts?.GetValueOrDefault(slot) ?? 1));
        if (save.Pack != null) Pack(save.Pack);
        else foreach (string item in save.Bag) Add(item, 1);
        if (save.Bank is { } bank) { foreach (var item in bank.Own?.Contents() ?? []) Add(item.Id, item.Count); coins += Math.Max(0, bank.Copper); }
        foreach (var body in save.ZoneLoot?.Values.SelectMany(b => b ?? []) ?? [])
        {
            coins += Math.Max(0, body.Copper);
            // The one breastplate is nobody's until the server says so.
            foreach (var drop in (body.Drops ?? []).Where(d => !Relic.Is(d.Id))) Put(drop);
        }
        foreach (var corpse in save.Corpses ?? [])
        {
            coins += Math.Max(0, corpse.Copper);
            foreach (var item in corpse.Gear?.Values ?? Enumerable.Empty<InventoryItem>()) Put(item);
            Pack(corpse.Pack);
        }
        foreach (var given in save.Given ?? [])
        {
            coins += Math.Max(0, given.Copper);
            foreach (var item in given.Items ?? []) Put(item);
        }
        foreach (var other in save.ClassLoadouts?.Values ?? Enumerable.Empty<CharacterSave.ClassLoadout>())
        {
            foreach (string item in other.Gear?.Values ?? Enumerable.Empty<string>()) Add(item, 1);
            Pack(other.Pack);
        }
        long learned = save.Xp + (save.Alternate is { } more ? more.Xp + ((long)more.Unspent + more.Ranks.Sum(r => (long)(AlternateAbilities.Get(r.Key)?.CostUpTo(r.Value) ?? 0))) * AlternateAdvancement.XpPerPoint : 0);

        var who = new CharacterState(save.Draft);
        who.RestoreSave(CharacterSave.Parse(text, id));
        var wrong = new List<string>();
        if (save.Xp < ClassicLeveling.XpAtStartOfLevel(who.Race, who.Class, save.Level)) wrong.Add($"level {save.Level} with only {save.Xp:N0} experience, where {ClassicLeveling.XpAtStartOfLevel(who.Race, who.Class, save.Level):N0} is the least");
        foreach (var (skill, value) in save.Skills)
            if (value > 0 && SkillDatabase.Get(skill) is { } known && value > SkillDatabase.MostOf(who, skill)) wrong.Add($"{known.Name} at {value}, where {SkillDatabase.MostOf(who, skill)} is the most");
        if (save.Alternate is { Unspent: > AlternateAdvancement.MostUnspent }) wrong.Add($"{save.Alternate.Unspent} unspent advancement points, where {AlternateAdvancement.MostUnspent} is the most");
        return new(save, text, who, things, coins, learned, Fastest(who, things.Keys), FightLimits.Melee(who, things.Keys), FightLimits.Magic(save.Level, things.Keys), wrong);
    }

    /// <summary>How fast they can run at best. What slows them down is left out, because it may have ended since.</summary>
    private static float Fastest(CharacterState who, IEnumerable<string> things)
    {
        float best = who.Alternate.Value(AaEffect.RunSpeed);
        foreach (string id in things) best = Math.Max(best, ItemDatabase.Get(id)?.RunSpeedPct ?? 0);
        foreach (var effect in who.ActiveEffects) best = Math.Max(best, effect.RunSpeedPct);
        if (who.Mount is { } mount) best = Math.Max(best, mount.SpeedPercent);
        return CharacterState.BaseRunSpeedMetersPerSecond * (1 + best / 100);
    }

    /// <summary>Whether two saves can be the same person. Without debug tools nobody changes that.</summary>
    internal static string? Changed(CharacterDraft a, CharacterDraft b)
        => a.Race != b.Race ? $"was a {a.Race} and is now a {b.Race}" : a.Class != b.Class ? $"was a {a.Class} and is now a {b.Class}" : a.Deity != b.Deity ? $"followed {a.Deity} and now follows {b.Deity}"
            : !a.BonusPoints.OrderBy(s => s.Key).SequenceEqual(b.BonusPoints.OrderBy(s => s.Key)) ? "has other attributes than at the beginning" : null;

    /// <summary>Main thread. What the new save has that nothing explains.</summary>
    /// <param name="unexplained">Coins and experience of the last hour that nothing explained, but that were too little to say something.</param>
    /// <param name="shared">The places in the bank that the characters of the account share, before and after.</param>
    /// <param name="taken">For a game master, who may have been to the merchants of Sunset Home: gets the names of what comes from there.</param>
    /// <param name="rewards">What a local quest that has just been completed brings.</param>
    internal static List<Finding> Compare(Reading before, Reading after, Earnings earned, List<(double At, long Coins, double Level)> unexplained, double now, (Vault? Before, Vault? After) shared, Func<string, QuestDef?> rewards, List<string>? taken = null)
    {
        var found = new List<Finding>();
        var (old, save) = (before.Save, after.Save);
        foreach (string id in save.Completed.Except(old.Completed))
            if (rewards(id) is { } quest)
            {
                earned.Xp(now, Experience.Paced(old.Level, quest.XpReward, RecoveryRates.ExperienceLately));
                earned.Coins(now, quest.CoinRewardCopper);
                foreach (string item in quest.ItemRewards) earned.Item(now, item);
            }

        // The shared places are in the save of every character of the account, so they are counted by themselves.
        int Shared(Vault? vault, string id) => vault?.Shared?.Contents().Where(i => i.Id == id).Sum(i => i.Count) ?? 0;
        var ids = before.Things.Keys.Union(after.Things.Keys).Union(shared.Before?.Shared?.Contents().Select(i => i.Id) ?? []).Union(shared.After?.Shared?.Contents().Select(i => i.Id) ?? []);
        var strange = new List<(ItemDef? Item, string Id, int Count)>();
        double sold = 0;
        foreach (string id in ids.ToList())
        {
            int change = after.Things.GetValueOrDefault(id) + Shared(shared.After, id) - before.Things.GetValueOrDefault(id) - Shared(shared.Before, id);
            var item = ItemDatabase.Get(id);
            if (change < 0) { sold += (double)-change * Math.Max(0, item?.ValueCopper ?? 0) * MostForItems; continue; }
            if (change == 0 || (change = earned.UseItem(id, change)) == 0 || Common.Value.Contains(id)) continue;
            if (taken != null && item?.EqNumber is > 0 and var number && StaffShops.Has(number)) { taken.Add(change == 1 ? item.Name : $"{change} {item.Name}"); continue; }
            strange.Add((item, id, change));
        }
        if (strange.Count > 0)
            found.Add(new(CheatKind.Items, CheatGrade.Likely, "New without a source: " + string.Join(", ", strange.Take(12).Select(s => $"{(s.Count > 1 ? s.Count + " x " : "")}{s.Item?.Name ?? "an unknown item"} ({s.Id})")) + (strange.Count > 12 ? $" and {strange.Count - 12} more" : "")));

        unexplained.RemoveAll(u => now - u.At > 3600);
        long coins = after.Coins - before.Coins, learned = after.Learned - before.Learned;
        // What a merchant paid counts first. Kills and trades may still have to explain what comes later.
        long odd = coins <= 0 ? 0 : earned.UseCoins(Math.Max(0, coins - (long)sold));
        long level = Math.Max(1, ClassicLeveling.XpForLevel(save.Draft.Race, save.Draft.Class, save.Level));
        double part = learned <= 0 ? 0 : (double)earned.UseXp(learned) / level;
        if (odd > 0 || part > 0) unexplained.Add((now, odd, part));
        long oddSum = unexplained.Sum(u => u.Coins);
        if (odd > 0 && oddSum > SlackCopper + SlackCopperPerLevel * save.Level)
        {
            found.Add(new(CheatKind.Coins, CheatGrade.Likely, $"{Plain(coins)} more than {Seconds(old, save)}, of which nothing explains {Plain(odd)}. In the last hour that makes {Plain(oddSum)}. The character now has {Plain(after.Coins)} in all."));
            unexplained.RemoveAll(u => u.Level == 0);
            for (int i = 0; i < unexplained.Count; i++) unexplained[i] = unexplained[i] with { Coins = 0 };
        }
        double partSum = unexplained.Sum(u => u.Level);
        if (part > 0 && partSum > SlackLevel)
        {
            found.Add(new(CheatKind.Experience, CheatGrade.Likely, $"{learned:N0} experience more than in the save before, of which nothing explains {part * 100:0.#}% of a level. In the last hour that makes {partSum * 100:0.#}%. The character went from level {old.Level} to {save.Level}."));
            for (int i = 0; i < unexplained.Count; i++) unexplained[i] = unexplained[i] with { Level = 0 };
        }

        // Only what is new, because rules change and an old character may be left with something that was fine once.
        var wrong = after.Wrong.Except(before.Wrong).ToList();
        if (old.Level == save.Level) wrong.RemoveAll(w => w.StartsWith("level "));
        wrong.RemoveAll(w => !w.StartsWith("level ") && !Rose(old, save, w));
        if (wrong.Count > 0) found.Add(new(CheatKind.Character, wrong.Any(w => w.StartsWith("level ")) ? CheatGrade.Certain : CheatGrade.Likely, "This does not go together: " + string.Join("; ", wrong.Take(8)) + "."));
        return found;
    }

    /// <summary>Whether the skill of that sentence has gone up, and not only its limit down.</summary>
    private static bool Rose(CharacterSave old, CharacterSave save, string sentence)
        => save.Skills.Any(s => s.Value > old.Skills.GetValueOrDefault(s.Key) && SkillDatabase.Get(s.Key) is { } known && sentence.StartsWith(known.Name + " at ")) || sentence.Contains("advancement") && (save.Alternate?.Unspent ?? 0) > (old.Alternate?.Unspent ?? 0);

    private static string Seconds(CharacterSave old, CharacterSave save) => old.Zone == save.Zone ? "in the save before" : $"in the save before, in {UI.ZoneNames.Of(old.Zone)}";
    private static string Plain(long copper) => Currency.Format((int)Math.Clamp(copper, 0, int.MaxValue)).Replace("  ", " ");

    /// <summary>What everybody can come by without the server: goods of merchants, things that are made, conjured, foraged or caught, and what a new character carries.
    /// Of all expansions, because one may close while somebody has its things.</summary>
    internal static readonly Lazy<HashSet<string>> Common = new(() =>
    {
        var numbers = new HashSet<int>(Forage.Common);
        var stock = MerchantStock.Source;
        numbers.UnionWith(stock.Prices.Keys);
        foreach (int[] list in stock.Stock.Values) numbers.UnionWith(list);
        foreach (var more in stock.Additions.Values) foreach (var list in more.Values) numbers.UnionWith(list);
        foreach (var recipe in Workshop.Shared.Value.Book.Recipes)
        {
            numbers.UnionWith(recipe.Success.Keys);
            numbers.UnionWith(recipe.Failure.Keys);
        }
        var wild = Forage.Parse(Workshop.Table("Forage.json"));
        foreach (var rows in wild.Plants.Values.Concat(wild.Fish.Values)) numbers.UnionWith(rows.Select(r => r.Item));
        var spells = AbilityDatabase.All.Select(a => a.Spell).Concat(ItemDatabase.All.SelectMany(i => new[] { i.Click?.SpellId ?? 0, i.Proc?.SpellId ?? 0 }).Where(s => s > 0).Distinct().Select(CombatEngine.ProcSpell));
        foreach (var spell in spells.OfType<MobSpell>()) numbers.UnionWith(spell.Effects.Where(e => e.Kind == 32).Select(e => e.Base));
        foreach (var cls in Enum.GetValues<ClassId>()) numbers.UnionWith(Training.StartingScrolls(cls));
        numbers.UnionWith(GameplaySession.StartingNotes);
        numbers.Add(GameplaySession.EssenceEmerald);
        numbers.UnionWith(CreatureTalk.Lines.SelectMany(l => l.Options).Where(o => o.Gives > 0).Select(o => o.Gives));
        var ids = numbers.Select(DroppedItems.FindId).OfType<string>().ToHashSet();
        ids.UnionWith(GameplaySession.StartingFood);
        foreach (var race in Enum.GetValues<RaceId>())
            foreach (var cls in Enum.GetValues<ClassId>())
            {
                try
                {
                    var one = new CharacterState(GameplaySession.Sketch("Nobody", race, cls, GenderId.Male));
                    StartingGear.Dress(one);
                    ids.UnionWith(one.EquippedItemIds.Values);
                    ids.UnionWith(one.Inventory.AllIds());
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or IndexOutOfRangeException) { } // Not every race has every class.
            }
        return ids;
    });

    /// <summary>On another thread, before the first save needs it.</summary>
    internal static void Warm() { _ = Common.Value; FightLimits.Warm(); }
}
