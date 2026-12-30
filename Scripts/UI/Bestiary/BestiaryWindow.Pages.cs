using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Game.Quests;
using Godot;
using static CampCheck.UI.Folio;
using Book = CampCheck.Game.Content.Bestiary;

namespace CampCheck.UI;

// What stands on the pages of one creature.
internal sealed partial class BestiaryWindow
{
    private const int BodyWide = PageWide - BarWide, Most = 200;

    // ------------------------------------------------------------------------------------------------ parts

    private void Head(string title)
    {
        var row = new Control { CustomMinimumSize = new(0, 48), MouseFilter = Control.MouseFilterEnum.Ignore };
        _body.AddChild(row);
        Section(row, title, 4, 10, BodyWide - 10);
    }

    private static int HighOf(string text, int wide, int size)
        => (int)MathF.Ceiling(Skin.Face(false).GetMultilineStringSize(Coins.In(text), HorizontalAlignment.Left, wide, size).Y);

    private void Line(string text, string color = "d6cebf")
    {
        int high = HighOf(text, BodyWide - 24, 21) + 6;
        var row = new Control { CustomMinimumSize = new(0, high), MouseFilter = Control.MouseFilterEnum.Ignore };
        _body.AddChild(row);
        Txt(row, text, 10, 0, BodyWide - 24, high, 21, color, wrap: true);
    }

    private static void Fact(VBoxContainer list, int wide, string name, string value, string color = White)
    {
        if (value == "") return;
        int at = 176, high = Math.Max(30, HighOf(value, wide - at - 8, 20) + 4);
        var row = new Control { CustomMinimumSize = new(0, high), MouseFilter = Control.MouseFilterEnum.Ignore };
        list.AddChild(row);
        Txt(row, name, 4, 0, at - 8, 28, 20, Muted);
        Txt(row, value, at, 0, wide - at - 4, high, 20, color, wrap: true);
    }

    private Control ItemRow(ItemDef item, string right, string below = "", params string?[] notes)
    {
        var row = new Panel { CustomMinimumSize = new(0, 46), MouseFilter = Control.MouseFilterEnum.Pass };
        row.AddThemeStyleboxOverride("panel", Style("ffffff06", "ffffff00", 8, 0));
        row.SetMeta("item", item.Id);
        _body.AddChild(row);
        var (symbol, tone) = CharacterSheetUI.ItemSymbol(item);
        Icon(row, symbol, 8, 4, 38, tone);
        Txt(row, item.Name, 58, 0, 620, 46, 21);
        if (below != "") Txt(row, below, 660, 0, 250, 46, 19, Muted, align: Right);
        Txt(row, right, BodyWide - 230, 0, 214, 46, 21, Gold, align: Right);
        HoverCard.Attach(row, () => ItemCards.For(_game.Who, item, notes: notes));
        return row;
    }

    private static string Range(double low, double high, string format = "0") => low.ToString(format) is var a && high.ToString(format) is var b && a != b ? $"{a}–{b}" : b;

    // ------------------------------------------------------------------------------------------------ facts beside the model

    private void FillFacts()
    {
        Clear(_facts);
        var (mob, low, high, profile) = (_open!.Mob, _open.Low, _open.High, _open.Profile);
        void Add(string name, string value, string color = White) => Fact(_facts, MidWide - BarWide, name, value, color);
        Add("Kind", string.Join(", ", KindsOf(_open)));
        Add("Race", RaceOf(low, profile));
        Add("Health", Range(low.MaxHp, high.MaxHp, "n0"));
        if (profile.MaxMana(high.Level) > 0) Add("Mana", Range(profile.MaxMana(low.Level), profile.MaxMana(high.Level), "n0"));
        Add("Hits for", $"{low.DamageMin}–{high.DamageMax}{(profile.Has(MobSpecial.NeverAttacks) ? " (never attacks)" : "")}");
        Add("Attack delay", $"{low.AttackDelaySeconds:0.0} s");
        Add("Armor", Range(CombatEngine.MobMitigation(low.Level), CombatEngine.MobMitigation(high.Level)));
        if (_open.Places > 0) Add("Places", _open.Places.ToString());
        if (_open.Sets.Where(s => s.Soonest > 0 && s.Event == null).ToList() is { Count: > 0 } timed) Add("Respawn", Between(timed.Min(s => s.Soonest * s.Percent().Own / 100), timed.Max(s => s.Latest * s.Percent().Own / 100)));
        Add("Regards you", Regard(low), RegardTone(low));
        if (low.IsAttackable)
        {
            var con = Experience.Con(_game.Who.Level, low.Level);
            int least = Experience.ForKill(_game.Who, low.Level, Experience.ZoneModifier(mob.Zone), 1), most = Experience.ForKill(_game.Who, high.Level, Experience.ZoneModifier(mob.Zone), 1);
            Add("For you", most == 0 ? "No experience" : $"{100.0 * least / Math.Max(1, _game.Who.ExperienceSpanForLevel):0.##}%{(most != least ? $" to {100.0 * most / Math.Max(1, _game.Who.ExperienceSpanForLevel):0.##}%" : "")} of a level",
                con switch { ConColor.Gray => "9a9a9a", ConColor.Green => Green, ConColor.LightBlue => "8fd6ff", ConColor.Blue => "6f9dff", ConColor.Yellow => "f1d454", ConColor.Red => "ff7060", _ => White });
        }
        if (low.AggroRangeMeters > 0 && low.IsAttackable) Add("Notices from", $"{low.AggroRangeMeters:0} m");
        Add("Sees", string.Join(", ", new[] { profile.SeesInvisible ? "the invisible" : "", profile.SeesHiddenFromUndead ? "those hidden from undead" : "" }.Where(s => s != "")));
        if (mob.Type is { Pace: > 0 } type) Add("Walks", $"{type.Pace:0.0} m a second");
        Add("Size", $"{EqHeight(low):0.#} m high");
        if (ZoneExits.Era(mob.Zone) is var era && !Expansions.Has(era)) Add("Opens with", Expansions.Names[era], "eb9a80");
    }

    private static float EqHeight(NpcDef def) => World.EqModelSizes.Height(def.ModelCode, def.HeightFeet);

    private static IEnumerable<string> KindsOf(BestiaryPage page)
    {
        var (def, traits) = (page.Low, Book.Of(page.Mob));
        yield return page.Mob.Kind switch { NpcKind.Mob => traits.IsRaid ? "Raid boss" : traits.IsNamed ? "Named" : "Creature", NpcKind.Guard => "Guard", _ when def.IsGuildMaster || def.IsMerchant || def.IsBanker => "", _ => "Townsfolk" } is { Length: > 0 } kind ? kind : "Townsfolk";
        if (traits.IsRare) yield return "rare";
        if (def.IsGuildMaster) yield return $"trains {ClassicZoneContentDatabase.ClassDisplayName(def.GuildClass)}s";
        if (def.IsMerchant) yield return "merchant";
        if (def.IsBanker) yield return "banker";
        if (page.Mob.Type?.Flies == true) yield return "flies";
        if (page.Mob.Type?.Swims == true || def.IsAquatic) yield return "swims";
    }

    private static string RaceOf(NpcDef def, MobProfile profile)
    {
        var (race, gender) = def.Kin;
        string name = CreatureWords.RaceName(race);
        if (name == "") name = DebugModelNames.Names.GetValueOrDefault(World.EqModelSizes.CodeOf(def.ModelCode), "").Split(" — ")[0];
        string body = profile.BodyType switch
        {
            2 => "lycanthrope", 3 => "undead", 4 => "giant", 5 => "construct", 6 => "from another plane", 7 => "magical", 8 => "summoned undead", 9 => "giant", 12 => "vampire", 21 => "animal", 22 => "insect",
            23 => "monster", 24 or 27 or 28 => "summoned", 25 => "plant", 26 or 29 or 30 or 32 => "dragon", _ => "",
        };
        if (name.Contains(body, StringComparison.OrdinalIgnoreCase)) body = "";
        return string.Join(", ", new[] { name, name != "" && race is >= 1 and <= 12 or 128 or 130 ? gender switch { 0 => "male", 1 => "female", _ => "" } : "", body }.Where(s => s != ""));
    }

    private FactionCon RegardOf(NpcDef def) => def.FactionGroup == 0 ? FactionCon.Indifferent : _game.Factions.Regard(def);
    private string Regard(NpcDef def) => (def.Ambushes ? "Attacks on sight" : RegardOf(def) switch
    {
        FactionCon.Ally => "As an ally", FactionCon.Scowls => def.IsMerchant ? "Scowls, does not trade" : "Attacks on sight", FactionCon.Threatening => "Threateningly, may attack", var con => con.ToString(),
    });
    private string RegardTone(NpcDef def) => def.Ambushes || RegardOf(def) >= FactionCon.Threatening ? "ff7060" : RegardOf(def) <= FactionCon.Amiable ? Green : White;

    // ------------------------------------------------------------------------------------------------ where and when

    private static string Between(float soon, float late) => Book.Time(soon) is var a && Book.Time(late) is var b && a != b ? $"{a} to {b}" : b;

    private void FillSpawns()
    {
        if (_open!.Sets.Count == 0) Line(_open.Unplaced);
        int first = 0;
        foreach (var set in _open.Sets)
        {
            Head(set.Spots.Count switch { 0 => "No fixed place", 1 => set.Scripted ? "One place, not always taken" : "One place", var n => set.Scripted ? $"{n} places, not always taken" : $"{n} places" });
            if (set.Self is { } self && set.Event == null && !set.Scripted)
                Line($"Respawn {Between(set.Soonest * set.Percent().Own / 100, set.Latest * set.Percent().Own / 100)}" + (self.High >= 99.95 && self.Low >= 99.95 ? "" : self.High <= 0 ? "" : $"  ·  {Book.Percent(self.Low, self.High)} chance each time"), Gold);
            if (set.OtherLatest > 0) Line($"After one of the others has died there: {Between(set.OtherSoonest * set.Percent().Others / 100, set.OtherLatest * set.Percent().Others / 100)}.");
            foreach (string rule in set.Rules) Line(rule);
            if (set.Event == null && set.Occupants.Count > 1)
            {
                Txt(Row(34), set.Placeholders.Any(o => o.Mob != null) ? "Placeholders" : "Otherwise", 10, 0, 400, 34, 20, Muted);
                foreach (var one in set.Placeholders) Occupant(one);
            }
            if (set.Spots.Count > 0)
            {
                Txt(Row(34), set.Spots.All(s => s.Known) ? "Y, X, Z" : "Y, X, Z, some of them estimated", 10, 0, 600, 34, 20, Muted);
                var grid = new PlaceGrid(set.Spots.Select(s => s.Known ? s.Loc : "Estimated").ToList(), first, spot => Choose(spot));
                _body.AddChild(grid);
                _grids.Add(grid);
                first += set.Spots.Count;
            }
            var wanders = set.Spots.Where(s => s.Route != null).Select(s => s.Route!.Id).Distinct().Count();
            bool box = set.Spots.Any(s => s.Def.Point?.Group.Box != null);
            if (wanders > 0 || box) Line(wanders > 0 ? "Wanders along the blue line." : "Roams inside the blue frame.");
        }
        foreach (string next in _open.Follows) { if (next == _open.Follows[0]) Head("What follows"); Line(next); }
        PlaceMarks();
    }

    private Control Row(int high)
    {
        var row = new Control { CustomMinimumSize = new(0, high), MouseFilter = Control.MouseFilterEnum.Ignore };
        _body.AddChild(row);
        return row;
    }

    private void Occupant(Occupant one)
    {
        string name = one.Mob?.Name ?? (one.Name == "" ? "Nothing" : one.Name);
        string more = one.Opens > 0 ? $"with {Expansions.Names[one.Opens]}" : one.Hours;
        Control row;
        if (one.Mob is { } mob)
        {
            var button = Btn(_body, "", 0, 0, 0, 40, () => Visit(mob));
            button.CustomMinimumSize = new(0, 40);
            button.AddThemeStyleboxOverride("normal", Style("ffffff06", "ffffff00", 8, 0));
            Txt(button, mob.Levels, 520, 0, 90, 40, 20, Muted);
            row = button;
        }
        else row = Row(40);
        row.SetMeta("occupant", name);
        Txt(row, name, 18, 0, 490, 40, 21, one.Mob == null ? Muted : White);
        Txt(row, more, 620, 0, 320, 40, 19, Muted);
        Txt(row, one.High > 0 ? Book.Percent(one.Low, one.High) : "", BodyWide - 230, 0, 214, 40, 21, Gold, align: Right);
    }

    // ------------------------------------------------------------------------------------------------ loot and goods

    private void FillLoot()
    {
        var (min, max, average) = _open!.Coins;
        if (max > 0)
        {
            Head("Coins");
            Line(Coins.Of(min) is var a && Coins.Of(max) is var b && a != b ? $"{(min == 0 ? "None" : a)} to {b}, on average {Coins.Of(average)}" : b);
        }
        Head("Items");
        if (_open.Drops.Count == 0) Line("Nothing.");
        Fill(_open.Drops.Where(d => DroppedItems.FindId(d.Item) != null).Select(d => (Action)(() =>
        {
            var item = ItemDatabase.Get(DroppedItems.IdOf(d.Item));
            if (item != null) ItemRow(item, Book.Percent(d.Chance, d.Chance), d.Count > 1 ? $"up to {d.Count}" : "");
        })).ToList());
    }

    /// <summary>Some tables hold hundreds of items. The rest comes when it is asked for.</summary>
    private void Fill(List<Action> rows, int from = 0)
    {
        foreach (var row in rows.Skip(from).Take(Most)) row();
        int next = from + Most;
        if (next >= rows.Count) return;
        Button more = null!;
        more = Btn(_body, $"Show {rows.Count - next} more", 0, 0, 0, 48, () => { Discard(more); Fill(rows, next); }, size: 21);
        more.CustomMinimumSize = new(0, 48);
    }

    private void FillGoods()
    {
        var limits = MerchantStock.Limits(_open!.Mob.Zone, _open.Low);
        double markup = MerchantStock.Markup(_game.Who.GetStat(StatId.Charisma), MerchantStock.Greed(_open.Mob.Zone, _open.Low), RegardOf(_open.Low));
        Head("Sells, at your price");
        Fill(_open.Sells.Select(o => (Action)(() => ItemRow(o.Item, Coins.Of(MerchantStock.Asking(o.Price, markup)), limits.TryGetValue(o.Item.Id, out int few) ? $"only {few}" : ""))).ToList());
    }

    // ------------------------------------------------------------------------------------------------ abilities

    private static string? Special(MobProfile of, MobSpecial special) => special switch
    {
        MobSpecial.Summon => $"Summons whoever fights it, below {of.Setting(special, 1, 97)}% health", MobSpecial.Enrage => $"Enrages at {of.Setting(special, 0, 10)}% health",
        MobSpecial.Rampage => "Rampages: also strikes another one of its enemies", MobSpecial.AreaRampage => "Wild rampage: strikes everybody near it", MobSpecial.Flurry => "Flurries: several more blows at once",
        MobSpecial.TripleAttack => "Triple attack", MobSpecial.DualWield => "Fights with two weapons", MobSpecial.MagicalAttack => "Its blows count as magic",
        MobSpecial.SlowImmune => "Cannot be slowed", MobSpecial.MezImmune => "Cannot be mesmerized", MobSpecial.CharmImmune => "Cannot be charmed", MobSpecial.StunImmune => "Cannot be stunned",
        MobSpecial.SnareImmune => "Cannot be snared or rooted", MobSpecial.FearImmune => "Cannot be frightened", MobSpecial.DispelImmune => "Its magic cannot be dispelled", MobSpecial.MeleeImmune => "Weapons do nothing to it",
        MobSpecial.MagicImmune => "Spells do nothing to it", MobSpecial.NeverFlees => "Never runs away", MobSpecial.BaneOnly => "Only weapons made against its kind hurt it", MobSpecial.MagicWeaponOnly => "Only magic weapons hurt it",
        MobSpecial.NeverAttacks => "Never attacks", MobSpecial.PacifyImmune => "Cannot be calmed", MobSpecial.PlayerImmune => "Players cannot hurt it", MobSpecial.NoSpellsFromAfar => "Spells reach it only from close by",
        MobSpecial.TauntImmune => "Cannot be taunted", MobSpecial.AlwaysFlees => "When badly hurt it runs, even while its friends fight on", MobSpecial.FleesAt => $"Runs away at {of.Setting(special, 0, 20)}% health", MobSpecial.TurnsToNearest => "Attacks whoever is nearest",
        MobSpecial.WarriorSkills => "Parries and ripostes", MobSpecial.SlowQuickens => "Slowing it makes it faster", _ => null,
    };

    private void FillAbilities()
    {
        var (mob, low, high, profile) = (_open!.Mob, _open.Low, _open.High, _open.Profile);
        var specials = profile.Specials.Keys.Order()
            .Where(s => s is not (MobSpecial.FleesAt or MobSpecial.AlwaysFlees) || !profile.Has(MobSpecial.NeverFlees))
            .Where(s => s != MobSpecial.AlwaysFlees || low.RunsWhenHurt || profile.Has(MobSpecial.FleesAt))
            // Creatures of these levels don't summon, whatever their data says.
            .Where(s => s != MobSpecial.Summon || _open.Raid != null || high.Level > 50 || low.Level < 48).Select(s => Special(profile, s)).OfType<string>().ToList();
        if (_open.Raid is { DeathTouchSeconds: > 0 and var touch }) specials.Insert(0, $"Death touch: kills one enemy every {touch:0} seconds");
        if (_open.Raid is { ForgetsSeconds: > 0 and var forgets }) specials.Add($"Every {forgets:0} seconds it forgets whom it hates");
        if (_open.Raid is { StunnableSeconds: > 0 and var reels }) specials.Add($"Can be stunned only in the first {reels:0} seconds of a fight");
        if (_open.Raid?.IgnoresTauntsOf is { } deafTo) specials.Add($"Ignores the taunts of {deafTo}s");
        if (_open.Raid is { CallsZone.Length: > 0 }) specials.Insert(0, "Calls every creature of the zone to its side");
        if (low.IsAttackable && !low.RunsWhenHurt && !profile.Has(MobSpecial.NeverFlees) && !profile.Has(MobSpecial.FleesAt)) specials.Add("Fights to the end");
        Head("Special abilities");
        if (specials.Count == 0) Line("None known.");
        foreach (string one in specials) Line(one);

        var spells = profile.Spells.Entries.Where(e => e.MinLevel <= high.Level && e.MaxLevel >= low.Level).ToList();
        if (spells.Count > 0 || profile.Spells.Proc != null)
        {
            Head(profile.SpellsInferred ? "Spells, the usual ones of its class" : "Spells");
            if (profile.Spells.Proc is { } strike) SpellRow(strike, $"with its blows{(profile.Spells.ProcChance > 0 ? $", {profile.Spells.ProcChance}%" : "")}", low.Level, high.Level);
            foreach (var same in spells.GroupBy(e => e.Spell.Id))
            {
                int from = Math.Max(low.Level, same.Min(e => e.MinLevel)), to = Math.Min(high.Level, same.Max(e => e.MaxLevel));
                string levels = from > low.Level || to < high.Level ? from == to ? $", level {from}" : $", level {from}–{to}" : "";
                SpellRow(same.First().Spell, Use(same.Aggregate((MobSpellUse)0, (use, e) => use | e.Use)) + levels, from, to);
            }
        }
        var stats = profile.Stats.Where(s => s.Value > 0).ToList();
        if (stats.Count > 0) { Head("Attributes"); Numbers(stats.Select(s => (s.Key.ToString(), s.Value.ToString())).ToList()); }
        Head("Resistances");
        if (profile.Resists.Count > 0) Numbers(profile.Resists.Select(r => (r.Key.ToString(), r.Value.ToString())).ToList());
        else Line("Not known. The usual ones of its level count.");
        if (profile.Source == MobClassSource.Inferred) Line("No source names its class. It follows from its name.", Muted);
    }

    private void Numbers(List<(string Name, string Value)> all)
    {
        const int across = 4;
        int wide = BodyWide / across;
        var row = Row((all.Count + across - 1) / across * 36);
        for (int i = 0; i < all.Count; i++)
        {
            Txt(row, all[i].Name, 10 + i % across * wide, i / across * 36, wide - 90, 36, 20, Muted);
            Txt(row, all[i].Value, i % across * wide + wide - 84, i / across * 36, 60, 36, 21);
        }
    }

    private static string Use(MobSpellUse use) => use switch
    {
        _ when use.HasFlag(MobSpellUse.Pet) => "calls a servant", _ when use.HasFlag(MobSpellUse.Escape) => "to get away", _ when use.HasFlag(MobSpellUse.Heal) => "to heal",
        _ when use.HasFlag(MobSpellUse.CombatBuff) => "for itself in a fight", _ when use.HasFlag(MobSpellUse.Buff) => "for itself and its friends", _ => "at its enemies",
    };

    private void SpellRow(MobSpell spell, string use, int from, int to)
    {
        var row = new Panel { CustomMinimumSize = new(0, 44), MouseFilter = Control.MouseFilterEnum.Pass };
        row.AddThemeStyleboxOverride("panel", Style("ffffff06", "ffffff00", 8, 0));
        _body.AddChild(row);
        Txt(row, spell.Name, 18, 0, 560, 44, 21);
        Txt(row, use, 590, 0, BodyWide - 606, 44, 19, Muted, align: Right);
        HoverCard.Attach(row, () =>
        {
            var facts = new List<(string, string)> { ("Cast", spell.CastSeconds <= 0 ? "Instant" : $"{spell.CastSeconds:0.#} s") };
            if (spell.ReachMeters > 0) facts.Add(("Range", $"{spell.ReachMeters:0} m"));
            if (!spell.IsBeneficial) facts.Add(("Resist", spell.Resist == ResistType.None ? "Cannot be resisted" : spell.Resist.ToString()));
            if (spell.Duration(to) is > 0 and var lasts) facts.Add(("Lasts", Book.Time(lasts)));
            return [new Card("", 0, spell.Name, "").Facts(facts).Text(ClassSpells.Describe(spell, from, to))];
        });
    }

    // ------------------------------------------------------------------------------------------------ faction and quests

    private void FillPeople()
    {
        var (mob, low) = (_open!.Mob, _open.Low);
        int primary = FactionTable.Primary(low.FactionGroup);
        Head("Faction");
        Line(primary == 0 ? "None. It judges nobody." : FactionTable.Name(primary));
        Line($"It regards you: {Regard(low).ToLowerInvariant()}.", RegardTone(low));
        if (low.SocialGroup != null) Line("Helps its own kind nearby.");
        if (low.Quarrels) Line("Attacks creatures whose faction it hates.");
        var hits = FactionTable.Hits(low.FactionGroup);
        if (hits.Count > 0)
        {
            Head("When you kill it");
            foreach (var (faction, amount) in hits.OrderByDescending(h => h.Value))
            {
                var row = Row(36);
                Txt(row, FactionTable.Name(faction), 10, 0, 760, 36, 21);
                Txt(row, amount > 0 ? $"+{amount}" : $"−{-amount}", BodyWide - 230, 0, 214, 36, 21, amount > 0 ? Green : Card.Bad, align: Right);
            }
        }
        var own = ClassicZoneContentDatabase.GetZone(mob.Zone)?.Quests.Where(q => low.QuestIds.Contains(q.Id) || q.GiverNpcId == mob.Character?.Id).DistinctBy(q => q.Id).ToList() ?? [];
        var trades = _game.Trades(mob).DistinctBy(QuestRecord.List).ToList();
        var told = trades.SelectMany(t => t.Wants).ToHashSet();
        var others = _open.Script == null ? [] : QuestScripts.WantedBy(_open.Script).Where(i => !told.Contains(i) && DroppedItems.FindId(i) != null).ToList();
        if (own.Count + trades.Count + others.Count == 0) return;
        if (own.Count > 0) Head("Quests");
        foreach (var quest in own) { Line(quest.Title, Gold); Line(quest.Summary); }
        if (trades.Count > 0) Head("Trades with you");
        foreach (var trade in trades)
        {
            Line("Takes " + QuestRecord.List(trade), Gold);
            foreach (int item in trade.Wants.Distinct()) if (DroppedItems.FindId(item) is { } id && ItemDatabase.Get(id) is { } def) ItemRow(def, "");
            if (!trade.Rewards) continue;
            var more = new List<string>();
            if (trade.GivesCopper > 0) more.Add(Coins.Of(trade.GivesCopper));
            if (trade.GivesExperience > 0) more.Add("experience");
            Line("Gives" + (more.Count > 0 ? " " + string.Join(" and ", more) : ""), Green);
            foreach (var gift in trade.Gives)
                foreach (int item in gift) if (DroppedItems.FindId(item) is { } id && ItemDatabase.Get(id) is { } def) ItemRow(def, gift.Length > 1 ? "one of these" : "");
        }
        if (others.Count > 0)
        {
            Head("Takes from others, or later");
            foreach (int item in others) ItemRow(ItemDatabase.Get(DroppedItems.FindId(item)!)!, "");
        }
    }
}
