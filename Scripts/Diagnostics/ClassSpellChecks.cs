using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using Godot;
using static CampCheck.Diagnostics.MobClassChecks;

namespace CampCheck.Diagnostics;

/// <summary>The class spells up to level 65. CAMP_CHECK_SPELLS_ONLY=1 checks them without a world.</summary>
internal static class ClassSpellChecks
{
    private static int _failures;

    private static void Check(bool ok, string text)
    {
        GD.Print($"SPELLS {(ok ? "ok  " : "FAIL")} {text}");
        if (!ok) _failures++;
    }

    private static AbilityDef Of(string id) => AbilityDatabase.Get(id) ?? throw new InvalidOperationException("no ability " + id);

    internal static bool RunRules()
    {
        _failures = 0;
        int before = Expansions.Open;
        Expansions.Set(Expansions.PlanesOfPower);
        Catalog();
        Scrolls();
        Expansions.Set(before);
        Healing();
        ExactWords();
        Harming();
        Stacking();
        Places();
        Range();
        Breaking();
        Walls();
        Strong();
        Pets();
        Expansions.Set(Expansions.PlanesOfPower);
        LesserEffects();
        Everything();
        Expansions.Set(before);
        var rain = Enumerable.Range(1000, 20).SelectMany(c => Weather.Of("qeynos", c)).First(s => s.To - s.From > 200);
        double middle = (rain.From + rain.To) / 2;
        bool wet = Weather.At("qeynos", middle).Strength > 0;
        Weather.End("qeynos", middle);
        Check(wet && Weather.At("qeynos", middle + 10).Strength == 0 && Weather.At("qeynos", middle - 10).Strength > 0, "Wake of Karana ends the rain and nothing before it");
        GD.Print($"SPELLS rules: {_failures} failures");
        return _failures == 0;
    }

    private static void Catalog()
    {
        foreach (var group in AbilityDatabase.All.Where(a => a.Kind is AbilityKind.Spell or AbilityKind.Song).GroupBy(a => a.ClassName).OrderBy(g => g.Key))
            Check(group.Any(a => a.Level is >= 60 and <= 65), $"{group.Key}: {group.Count()} spells, {group.Count(a => a.Level > 20)} of them above level 20, the last at level {group.Max(a => a.Level)}");
        var lost = ClassSpells.All.SelectMany(r => r.Classes.Select(c => (r, c))).Where(p => !AbilityDatabase.ForClass(p.c.Key).Any(a => ClassSpells.Plain(a.Name) == ClassSpells.Plain(p.r.Spell.Name))).ToList();
        Check(lost.Count == 0, $"no spell of the file is missing: [{string.Join(", ", lost.Select(p => p.r.Spell.Name))}]");
        Check(AbilityDatabase.All.Select(a => a.Id).Distinct().Count() == AbilityDatabase.All.Count, "every ability has its own id");
        var mute = AbilityDatabase.All.Where(a => a.Spell != null && a.Description == "").Select(a => a.Id).ToList();
        Check(mute.Count == 0, $"every spell says what it does: [{string.Join(", ", mute)}]");
        AbilityDef complete = Of("cleric_complete_healing"), comet = Of("wizard_ice_comet");
        Check(complete is { Level: 39, ManaCost: 400f, CastTimeSeconds: 10f }, "Complete Healing: level 39, 400 mana, 10 seconds");
        Check(comet is { Level: 49, ManaCost: 400f } && comet.DamageAt(50) == 1120, $"Ice Comet: level 49, 400 mana, {comet.DamageAt(50)} damage");
    }

    private static void Scrolls()
    {
        var sold = Enum.GetNames<ClassId>().Sum(c => AbilityDatabase.GetVendorSpells(c, 20, 50).Count);
        CharacterState cleric = MobClassChecks.Player(ClassId.Cleric, 39);
        var listed = MerchantStock.AllScrolls().ToList();
        var known = AbilityDatabase.All.Select(a => MerchantStock.Plain(a.Name)).ToHashSet();
        var blank = listed.Where(n => !known.Contains(MerchantStock.Plain(n))).OrderBy(n => n).ToList();
        Check(blank.Count * 10 < listed.Count, $"merchants sell {listed.Count} different scrolls, and {listed.Count - blank.Count} have their spell. Not: {string.Join(", ", blank)}");
        int fromMerchants = AbilityDatabase.All.Count(a => a.Level is > 20 and <= 50 && MerchantStock.ScrollPrice(a) != null);
        GD.Print($"SPELLS info {fromMerchants} of the scrolls above level 20 are on a merchant's own list");
        Check(sold > 500, $"{sold} scrolls above level 20 for guild merchants");
        Check(MerchantSpellCatalog.TryBuyScroll(cleric, "cleric_complete_healing", out int price) && price > 0 && cleric.Inventory.AllIds().Contains(Game.Items.Scrolls.For(AbilityDatabase.Get("cleric_complete_healing")!).Id), $"Complete Healing can be bought at level 39 for {price} copper");
    }

    /// <summary>The description has one number for each effect, the one that the cast then gives, at every level and with an instrument.</summary>
    private static void ExactWords()
    {
        var ranges = new List<string>();
        foreach (var kind in AbilityDatabase.All.Where(a => a.Spell != null).GroupBy(a => a.ClassName))
        {
            // Sacrifice names the levels of its victims, which is no strength.
            foreach (int level in new[] { 1, 23, 50 })
            {
                var (who, _) = Caster(Enum.TryParse(kind.Key, true, out ClassId cls) ? cls : ClassId.Warrior, level);
                ranges.AddRange(kind.Where(a => !a.Spell!.Effects.Any(e => e.IsRolled || e.Kind == CombatEngine.Sacrifice) && System.Text.RegularExpressions.Regex.IsMatch(UI.AbilityCards.Does(who, a), @"\d%? to \d")).Select(a => $"{a.Name}: {UI.AbilityCards.Does(who, a)}"));
            }
        }
        Check(ranges.Count == 0, $"no spell gives the player a range: [{string.Join(" | ", ranges.Take(5))}]");
        AbilityDef song = AbilityDatabase.All.First(a => a.IsSong && a.Spell?.Id == 700);
        foreach (int level in new[] { 1, 10, 50 })
            foreach (string? tool in new[] { null, "Drum" })
            {
                var (bard, engine) = Caster(ClassId.Bard, level);
                foreach (EquipSlot slot in Enum.GetValues<EquipSlot>()) bard.Unequip(slot);
                if (tool != null) bard.Equip(ItemDatabase.All.First(i => i.Name.Contains(tool) && i.Tune is { Tenths: 20, Kind: 26 }).Id);
                string words = UI.AbilityCards.Does(bard, song);
                Cast(engine, song.Id);
                var got = bard.ActiveEffects.FirstOrDefault(e => e.Id == "song:" + song.Id);
                string real = got == null ? "nothing" : $"+{got.AcModifier} armor, +{got.StatModifiers[StatId.Strength]} strength, +{got.StatModifiers[StatId.Dexterity]} dexterity.";
                Check(words == real, $"{song.Name} at level {level} with {tool ?? "the voice alone"} says \"{words}\" and gives \"{real}\"");
            }
    }

    /// <summary>A caster who knows everything of the class and never runs dry or fizzles.</summary>
    /// <summary>What the songs of a level 50 bard take from a creature every six seconds, by voice alone and with instruments.</summary>
    private static void SongsWound()
    {
        foreach (var (song, voice, tool, played) in new[]
        {
            ("bard_chords_of_dissonance", 14, "Lute", 28), ("bard_chords_of_dissonance", 14, "Kelin's Seven Stringed Lute", 33), ("bard_selos_cessation", 27, "Mandolin", 54),
            ("bard_denons_discord", 16, "Horn", 32), ("bard_denons_discord", 16, "McVaxius' Horn of War", 36), ("bard_tuyens_flame", 26, "Mistmoore Battle Drums", 54),
            ("bard_chords_of_dissonance", 14, "Singing Short Sword", 25), ("bard_denons_discord", 16, "Singing Short Sword", 28), ("bard_selos_cessation", 27, "Singing Short Sword", 48),
            ("bard_tuyens_frost", 26, "Singing Short Sword", 46), ("bard_denons_discord", 16, "Lute", 16),
        })
        {
            ItemDef item = ItemDatabase.All.First(i => i.Name == tool && i.Tune.Tenths > 0);
            int Tick(bool play, int skill, EquipSlot? hand = null)
            {
                var (bard, engine) = Caster(ClassId.Bard);
                foreach (ItemDef worn in bard.EquippedItems().ToList()) foreach (EquipSlot slot in Enum.GetValues<EquipSlot>()) if (bard.GetEquippedItem(slot) == worn) bard.Unequip(slot);
                bard.SetSkill(SkillDatabase.CastingSkillFor(AbilityDatabase.Get(song)!), skill);
                if (play) Check(hand is { } h ? bard.Equip(item.Id, h) : bard.Equip(item.Id), "the bard takes the " + tool);
                CombatMob orc = Custom(engine, ClassId.Warrior, 10);
                for (int i = 0; i < 20 && !orc.Effects.Any(e => e.HpPerTick < 0); i++) Cast(engine, song, orc);
                return -orc.Effects.Where(e => e.HpPerTick < 0).Select(e => e.HpPerTick).FirstOrDefault();
            }
            int sung = Tick(false, 235), strung = Tick(true, 235), rough = Tick(true, 1), unlearned = Tick(true, 0);
            Check(sung == voice && strung == played && rough == played && unlearned == voice,
                $"{AbilityDatabase.Get(song)!.Name} takes {sung} by voice ({voice}), {strung} with {tool} ({played}), {rough} with little practice, {unlearned} without any");
            // A weapon that strengthens songs does so in either hand.
            if (item.WeaponDamage <= 0) continue;
            int right = Tick(true, 235, EquipSlot.MainHand), left = Tick(true, 235, EquipSlot.OffHand);
            Check(right == played && left == played, $"and with {tool} {right} in the main hand, {left} in the off hand");
        }
    }

    /// <summary>What an instrument makes of the songs that wound nobody, on the bard, on a friend and on creatures. The numbers follow from EverQuest's spell data.</summary>
    private static void InstrumentsReachEverySong()
    {
        AbilityDef Song(int spell) => AbilityDatabase.All.First(a => a.IsSong && a.Spell?.Id == spell);
        ItemDef Tool(string name) => ItemDatabase.All.First(i => i.Name == name && i.Tune.Tenths > 0);
        (CharacterState, CombatEngine) Singer(string? tool)
        {
            var (bard, engine) = Caster(ClassId.Bard);
            foreach (EquipSlot slot in Enum.GetValues<EquipSlot>()) if (bard.GetEquippedItem(slot) != null) bard.Unequip(slot);
            foreach (string skill in new[] { SkillDatabase.Singing, SkillDatabase.Percussion, SkillDatabase.Stringed, SkillDatabase.Brass, SkillDatabase.Wind }) bard.SetSkill(skill, 200);
            if (tool != null) bard.Equip(Tool(tool).Id);
            return (bard, engine);
        }
        const string Epic = "Singing Short Sword";
        foreach (var (spell, tool, what, plain, played, read) in new (int, string, string, float, float, Func<ActiveEffect, float>)[]
        {
            (717, "Drum", "running", 65, 130, e => e.RunSpeedPct), (717, Epic, "running", 65, 117, e => e.RunSpeedPct), (717, "Lute", "running", 65, 65, e => e.RunSpeedPct),
            (700, "Drum", "strength", 17, 34, e => e.StatModifiers[StatId.Strength]), (700, "Drum", "armor", 5, 11, e => e.AcModifier),
            (710, "Drum", "fire resistance", 30, 60, e => e.ResistModifiers["SV_FIRE"]), (7, "Lute", "health", 9, 18, e => e.HpPerTick),
            (1450, "Lute", "rune", 20, 40, e => e.Rune), (1450, "Lute", "spell rune", 20, 40, e => e.SpellRune), (722, "Drum", "endurance", 22, 44, e => e.EndurancePerTick),
            (701, Epic, "strength", 30, 54, e => e.StatModifiers[StatId.Strength]), (701, Epic, "haste", 10, 10, e => e.HastePct), (712, Epic, "damage shield", 9, 16, e => e.DamageShield),
            (747, Epic, "haste", 30, 30, e => e.HastePct), (749, Epic, "attack", 14, 25, e => e.AttackModifier),
        })
        {
            float[] Get(string? held)
            {
                var (bard, engine) = Singer(held);
                var (friend, near) = Caster(ClassId.Warrior);
                engine.Group = () => [near];
                AbilityDef song = Song(spell);
                Cast(engine, song.Id);
                float On(CharacterState who) => who.ActiveEffects.FirstOrDefault(e => e.Id == "song:" + song.Id) is { } e ? read(e) : -1;
                return song.TargetType == AbilityTarget.Group ? [On(bard), On(friend)] : [On(bard)];
            }
            float[] voice = Get(null), with = Get(tool);
            Check(voice.All(v => v == plain) && with.All(v => v == played), $"{Song(spell).Name}, {what}: {string.Join(" and ", voice)} by voice ({plain}), {string.Join(" and ", with)} with {tool} ({played}), on the bard and a friend");
        }
        // On creatures: chants that weaken, slow and snare.
        foreach (var (spell, what, plain, played, read) in new (int, string, float, float, Func<ActiveEffect, float>)[]
        {
            (705, "armor", -10, -18, e => e.AcModifier), (705, "slowed hands", 30, 30, e => e.SlowPct), (738, "slowed feet", 80, 85, e => e.FeetSlowPct), (738, "slowed hands", 30, 30, e => e.SlowPct),
        })
        {
            float On(string? held)
            {
                var (_, engine) = Singer(held);
                CombatMob orc = Custom(engine, ClassId.Warrior, 10);
                AbilityDef song = Song(spell);
                for (int i = 0; i < 20 && !orc.Effects.Any(e => e.Id == "song:" + song.Id); i++) Cast(engine, song.Id, orc);
                return orc.Effects.FirstOrDefault(e => e.Id == "song:" + song.Id) is { } e ? read(e) : -1;
            }
            float voice = On(null), with = On(Epic);
            Check(voice == plain && with == played, $"{Song(spell).Name} on a creature, {what}: {voice} by voice ({plain}), {with} with {Epic} ({played})");
        }
        var plainSongs = AbilityDatabase.All.Where(a => a.IsSong && a.Spell == null && (a.HastePct != 0f || a.SlowPct != 0f || a.RunSpeedPct != 0f || a.HpPerTick != 0 || a.AcModifier != 0 || a.StatModifiers.Count > 0 || a.ResistModifiers.Count > 0)).Select(a => a.Name).ToList();
        Check(plainSongs.Count == 0, "every song that strengthens, weakens or wounds follows EverQuest's own spell. Not: " + string.Join(", ", plainSongs));
        // Nobody outruns what the server takes for possible.
        var (runner, own) = Singer("Selo's Drums of the March");
        var (follower, behind) = Caster(ClassId.Warrior);
        own.Group = () => [behind];
        Cast(own, Song(717).Id);
        Check(Math.Abs(runner.RunSpeedPercent - 156) < .1 && Math.Abs(follower.RunSpeedPercent - 128) < .1, $"with the best drum for level 50 the bard runs {runner.RunSpeedPercent:0}% faster and a friend {follower.RunSpeedPercent:0}%");
        float top = CharacterState.BaseRunSpeedMetersPerSecond * (1 + (157 + 15) / 100f);
        Check(top <= Net.GameServer.TopSpeed, $"the fastest bard runs {top:0.0} m/s, and the server allows {Net.GameServer.TopSpeed:0.0}");
        foreach (int still in new[] { 723, 1287 }) Check(SkillDatabase.SongPower(Song(still), Singer(Epic).Item1) == 1f, $"{Song(still).Name} is the same with any instrument");
    }

    /// <summary>Area songs pass over guards who do not fight the singer's side. Other spells, and songs aimed at one, do not.</summary>
    private static void SongsSpareGuards()
    {
        AbilityDef[] songs = AbilityDatabase.All.Where(a => a is { IsSong: true, TargetsEnemy: true, Spell: not null } && (a.TargetType == AbilityTarget.PBAE || a.Spell.TargetType == CombatEngine.AreaAroundTarget)).ToArray();
        Check(songs.Length >= 12, $"{songs.Length} songs strike an area");
        foreach (AbilityDef song in songs)
        {
            var (_, engine) = Caster(ClassId.Bard, 65);
            CombatMob orc = Custom(engine, ClassId.Warrior, 20), guard = Custom(engine, ClassId.Warrior, 20);
            guard.IsGuard = true;
            orc.Hp = orc.MaxHp = guard.Hp = guard.MaxHp = 100000;
            bool Touched(CombatMob mob) => mob.Effects.Count > 0 || mob.Hp < mob.MaxHp;
            for (int i = 0; i < 20 && !Touched(orc); i++) { Cast(engine, song.Id, orc); engine.Tick(1f); }
            Check(Touched(orc) && !Touched(guard) && !guard.Aggroed && !guard.Threat.ContainsKey(engine), $"{song.Name} reaches an orc and leaves the guard beside it alone");
            engine.Anger(guard);
            for (int i = 0; i < 20 && !Touched(guard); i++) { Cast(engine, song.Id, orc); engine.Tick(1f); }
            Check(Touched(guard), $"{song.Name} reaches a guard who fights the bard");
        }

        // Whose fight it is.
        var (_, bard) = Caster(ClassId.Bard, 65);
        CombatEngine friend = new(MobClassChecks.Player(ClassId.Warrior, 50), bard), stranger = new(MobClassChecks.Player(ClassId.Warrior, 50), bard);
        bard.IsAlly = who => who == friend;
        CombatMob post = Custom(bard, ClassId.Warrior, 20);
        post.IsGuard = true;
        post.Hp = post.MaxHp = 100000;
        bool Sung(string song = "bard_chords_of_dissonance", CombatMob? at = null)
        {
            post.Effects.Clear();
            for (int i = 0; i < 20 && post.Effects.Count == 0 && post.Hp == post.MaxHp; i++) { Cast(bard, song, at); bard.Tick(1f); }
            bool hit = post.Effects.Count > 0 || post.Hp < post.MaxHp;
            post.Hp = post.MaxHp;
            post.Effects.Clear();
            return hit;
        }
        stranger.Anger(post);
        Check(post.Aggroed && !Sung(), "an area song spares a guard who fights a stranger");
        post.Aggroed = false;
        friend.Anger(post);
        Check(Sung(), "but not one who fights a friend");
        post.Aggroed = false;
        post.Aggroed = true;
        (post.Holder, post.AggroPet) = (friend, true);
        post.PetThreat[friend] = 1f;
        Check(Sung(), "nor one who fights a friend's pet");
        post.Aggroed = false;
        Check(!Sung(), "once the fight is over it is spared again");
        Check(Sung("bard_denons_desperate_dirge", post), "Denon's Desperate Dirge aimed at a peaceful guard hits it");
        var (_, wizard) = Caster(ClassId.Wizard);
        CombatMob watch = Custom(wizard, ClassId.Warrior, 30);
        watch.IsGuard = true;
        AbilityDef blast = AbilityDatabase.All.First(a => a.ClassName == "WIZARD" && a.TargetType == AbilityTarget.PBAE && a.Level <= 50 && a.DamageMax > 0);
        for (int i = 0; i < 5 && watch.Hp == watch.MaxHp; i++) { Cast(wizard, blast.Id); wizard.Tick(60f); }
        Check(watch.Hp < watch.MaxHp, $"{blast.Name} of a wizard still hits a peaceful guard");
    }

    /// <summary>Selo's Song of Travel keeps its speed, floating and hiding while Melody goes round.</summary>
    private static void SongOfTravelHolds()
    {
        string Of(int spell) => AbilityDatabase.All.First(a => a.IsSong && a.Spell?.Id == spell).Id;
        string travel = Of(1750), run = Of(717), hymn = Of(7), chords = Of(703);
        foreach (bool debug in new[] { true, false })
        foreach (var (what, set, hides) in new[]
        {
            ("alone", new[] { travel }, true), ("with Selo's Accelerando", new[] { travel, run }, true), ("with Selo's Accelerando before it", new[] { run, travel }, true),
            ("among songs that help", new[] { hymn, travel, Of(700), run }, true), ("with a song that wounds", new[] { travel, chords }, false),
        })
        {
            CharacterState bard = MobClassChecks.Player(ClassId.Bard, 60);
            SkillDatabase.SetAllSkillsToCap(bard);
            bard.SetAllAbilities(debug);
            if (!debug) foreach (string id in set) bard.LearnAbility(id);
            CombatEngine engine = Engine(bard);
            for (int i = 0; i < set.Length; i++) engine.SetMelodySlot(i, set[i]);
            engine.ToggleMelody();
            for (int i = 0; i < 600 && !bard.IsLevitating; i++) engine.Tick(.1f);
            int slow = 0, sinks = 0, seen = 0;
            for (int i = 0; i < 900; i++)
            {
                engine.Tick(.1f);
                if (bard.RunSpeedPercent < 65) slow++;
                if (!bard.IsLevitating) sinks++;
                if (!bard.IsInvisible) seen++;
            }
            Check(engine.IsMelodyEnabled && slow == 0 && sinks == 0 && seen == 0 == hides, $"the Song of Travel in Melody {what}{(debug ? " in debug mode" : "")}: within 90 seconds {slow / 10f:0.0} s slow, {sinks / 10f:0.0} s on the ground, {seen / 10f:0.0} s visible");
        }
    }

    /// <summary>A wounding song hurts as it lands and every six seconds from then on, and singing it again gives nothing extra.</summary>
    private static void SongsBiteAtOnce()
    {
        foreach (var (song, wound) in new[] { ("bard_chords_of_dissonance", 14), ("bard_denons_discord", 16), ("bard_tuyens_flame", 26) })
        {
            // How often the creature is hurt, and when, over the given seconds. The song is begun again every so many seconds, or never.
            List<double> Bites(double seconds, double again, float shared = 0f)
            {
                var (bard, engine) = Caster(ClassId.Bard);
                foreach (EquipSlot slot in Enum.GetValues<EquipSlot>()) if (bard.GetEquippedItem(slot) != null) bard.Unequip(slot);
                CombatMob orc = Custom(engine, ClassId.Warrior, 10);
                orc.MaxHp = orc.Hp = 30000;
                orc.EffectTickAccum = shared;
                for (int i = 0; i < 20 && !orc.Effects.Any(e => e.HpPerTick < 0); i++)
                {
                    orc.Hp = orc.MaxHp;
                    engine.TryUseAbility(song, orc);
                    while (engine.IsCasting) engine.Tick(.1f);
                }
                engine.StopSong();
                var when = new List<double>();
                int hp = orc.MaxHp;
                for (int step = 0; step * .1 < seconds; step++)
                {
                    if (orc.Hp < hp) { when.Add(Math.Round(step * .1, 1)); Check(hp - orc.Hp == wound, $"a bite takes {hp - orc.Hp} of {wound}"); }
                    hp = orc.Hp;
                    if (again > 0 && step > 0 && step % (int)(again * 10) == 0)
                    {
                        ActiveEffect fresh = orc.Effects.First(e => e.HpPerTick < 0).Clone();
                        fresh.RemainingSeconds = fresh.DurationSeconds;
                        engine.Enchanted(orc, fresh, own: false);
                    }
                    engine.Tick(.1f);
                }
                return when;
            }
            string Told(List<double> when) => string.Join(", ", when);
            var once = Bites(30, 0);
            Check(once.Count == 3 && once[0] <= .1 && Math.Abs(once[1] - once[0] - 6) < .15 && Math.Abs(once[2] - once[0] - 12) < .15, $"{song} sung once wounds at once and then every six seconds, three times: {Told(once)}");
            var late = Bites(10, 0, 5.5f);
            Check(late.Count == 2 && late[0] <= .1 && Math.Abs(late[1] - late[0] - 6) < .15, $"whatever the creature's own six seconds are at: {Told(late)}");
            var often = Bites(29.5, 1);
            Check(often.Count == 5 && often[0] <= .1, $"landing anew every second gives no more bites: {Told(often)}");
        }
        CharacterState victim = MobClassChecks.Player(ClassId.Warrior, 50);
        int full = victim.Hp;
        ActiveEffect Song() => new() { Id = "song:bard_chords_of_dissonance", Name = "Chords of Dissonance", IsDebuff = true, HpPerTick = -10, DurationSeconds = 18, RemainingSeconds = 18 };
        victim.AddEffect(Song());
        victim.TickEffects(.1f);
        int first = full - victim.Hp;
        victim.AddEffect(Song());
        victim.TickEffects(.1f);
        int second = full - victim.Hp;
        for (int i = 0; i < 60; i++) victim.TickEffects(.1f);
        Check(first == 10 && second == 10 && full - victim.Hp == 20, $"on another player it is the same: {first} at once, {second} when sung again, {full - victim.Hp} after six seconds");
        ActiveEffect poison = Song();
        poison.Id = "shaman_sicken";
        int before = victim.Hp;
        victim.RemoveEffect("song:bard_chords_of_dissonance");
        victim.AddEffect(poison);
        victim.TickEffects(.1f);
        Check(victim.Hp == before && poison.BiteIn == null, "other spells over time still wait for the next six seconds");
    }

    private static (CharacterState, CombatEngine) Caster(ClassId cls, int level = 50)
    {
        // The tester is human, and there are no human shamans.
        if (cls == ClassId.Shaman) cls = ClassId.Druid;
        CharacterState player = MobClassChecks.Player(cls, level);
        player.SetAllAbilities(true);
        return (player, Engine(player));
    }

    private static bool Cast(CombatEngine engine, string id, CombatMob? target = null)
    {
        bool began = engine.TryUseAbility(id, target);
        for (int i = 0; i < 600 && engine.IsCasting; i++) engine.Tick(.1f);
        engine.StopSong();
        return began;
    }

    private static void Healing()
    {
        var (cleric, engine) = Caster(ClassId.Cleric);
        cleric.SetHp(1);
        int start = cleric.Hp;
        Cast(engine, "cleric_complete_healing");
        Check(cleric.Hp == cleric.MaxHp, $"Complete Healing fills {start} to {cleric.Hp} of {cleric.MaxHp}");
        int before = cleric.MaxHp;
        Cast(engine, "cleric_symbol_of_naltron");
        Check(cleric.MaxHp > before && cleric.Hp == cleric.MaxHp, $"Symbol of Naltron raises health from {before} to {cleric.MaxHp} and fills it");
        var (shaman, dance) = Caster(ClassId.Shaman);
        shaman.SetHp(20);
        Check(!Cast(dance, "shaman_cannibalize") && shaman.Hp >= 20, "nobody dies of Cannibalize");
        var (enchanter, clear) = Caster(ClassId.Enchanter);
        Cast(clear, "enchanter_clarity");
        Check(enchanter.ActiveEffects.Any(e => e.Name == "Clarity" && e.ManaPerTick > 0 && e.DurationSeconds >= 1200), "Clarity brings back mana");
    }

    private static void Harming()
    {
        var (_, engine) = Caster(ClassId.Wizard);
        CombatMob mob = Custom(engine, ClassId.Warrior, 45);
        Cast(engine, "wizard_ice_comet", mob);
        Check(mob.MaxHp - mob.Hp == 1120, $"Ice Comet does {mob.MaxHp - mob.Hp}");
        mob.Hp = mob.MaxHp;
        Cast(engine, "wizard_lava_storm", mob);
        int first = mob.MaxHp - mob.Hp;
        engine.Tick(9f);
        Check(first == 128 && mob.MaxHp - mob.Hp == 384, $"Lava Storm falls in three waves: {first}, then {mob.MaxHp - mob.Hp} in all");
        var (_, dark) = Caster(ClassId.Necromancer);
        CombatMob beast = Custom(dark, ClassId.Warrior, 45);
        Check(!Cast(dark, "necromancer_expel_undead", beast), "Expel Undead only works on the undead");
        CharacterState necro = MobClassChecks.Player(ClassId.Necromancer, 50);
        necro.SetAllAbilities(true);
        CombatEngine drain = Engine(necro);
        CombatMob prey = Custom(drain, ClassId.Warrior, 45);
        prey.Z = 25f;
        necro.SetHp(100);
        Cast(drain, "necromancer_bond_of_death", prey);
        drain.Tick(9f);
        Check(prey.Hp < prey.MaxHp && necro.Hp >= 180, $"Bond of Death takes {prey.MaxHp - prey.Hp} and leaves its caster at {necro.Hp}: {string.Join(", ", necro.ActiveEffects.Select(e => $"{e.Name} {e.HpPerTick}"))}");
    }

    private static void Stacking()
    {
        var (enchanter, engine) = Caster(ClassId.Enchanter);
        Cast(engine, "enchanter_swift_like_the_wind");
        float fast = enchanter.HastePct;
        Cast(engine, "enchanter_alacrity");
        Check(enchanter.HastePct == fast && !enchanter.ActiveEffects.Any(e => e.Name == "Alacrity"), $"Alacrity does not take hold over {fast}% haste");
        enchanter.ClearEffects();
        engine.Tick(3);
        Cast(engine, "enchanter_alacrity");
        float slow = enchanter.HastePct;
        Cast(engine, "enchanter_swift_like_the_wind");
        Check(slow > 0 && enchanter.HastePct == fast && enchanter.ActiveEffects.Count(e => e.HastePct > 0) == 1, $"and gives way to it, {slow}% to {enchanter.HastePct}%");
        var (_, shaman) = Caster(ClassId.Shaman);
        CombatMob mob = Custom(shaman, ClassId.Warrior, 45);
        Cast(shaman, "shaman_togors_insects", mob);
        float held = mob.SlowPercent;
        Cast(shaman, "shaman_tagars_insects", mob);
        Check(held > 20 && mob.SlowPercent == held && mob.SnarePercent == 0, $"slows do not add up ({held}%) and leave the feet alone");
    }

    /// <summary>A player has fifteen places for spells and songs, good or bad.</summary>
    private static void Places()
    {
        CharacterState player = MobClassChecks.Player(ClassId.Warrior, 50);
        CombatEngine engine = Engine(player);
        var said = new List<string>();
        engine.Message += said.Add;
        ActiveEffect Buff(string name, bool harmful = false, string source = "Spell") => new() { Id = name, Name = name, Source = source, IsDebuff = harmful, DurationSeconds = 600 };
        int Count() => player.ActiveEffects.Count;
        for (int i = 1; i <= CharacterState.MaxBuffs; i++) player.AddEffect(Buff("Buff " + i));
        Check(Count() == 15 && player.BuffsFull && !player.AddEffect(Buff("Buff 16")) && Count() == 15, "fifteen buffs take hold, the sixteenth does not");
        Check(player.AddEffect(Buff("Buff 3")) && Count() == 15, "one that is there can be renewed");
        Check(player.AddEffect(Buff("Sneaking", source: "Skill")) && player.AddEffect(Buff("Defensive", source: "Discipline")) && Count() == 17, "skills and disciplines need no place");
        Check(player.AddEffect(Buff("Curse 1", true)) && Count() == 17 && !player.HasEffect("Buff 1") && said.Contains("Buff 1 fades."), "a harmful spell pushes out the first helpful one, and the player is told");
        player.ClearEffects();
        for (int i = 1; i <= CharacterState.MaxBuffs; i++) player.AddEffect(Buff("Curse " + i, true));
        Check(!player.AddEffect(Buff("Curse 16", true)) && !player.AddEffect(Buff("Buff 1")) && Count() == 15, "fifteen harmful ones leave room for nothing");
        var (enchanter, magic) = Caster(ClassId.Enchanter);
        magic.Message += said.Add;
        for (int i = 1; i <= CharacterState.MaxBuffs; i++) enchanter.AddEffect(Buff("Buff " + i));
        said.Clear();
        Cast(magic, "enchanter_clarity");
        Check(said.Contains("Your spell did not take hold.") && !enchanter.ActiveEffects.Any(e => e.Name == "Clarity"), "a sixteenth spell that is cast did not take hold: " + string.Join(" ", said));
        enchanter.RemoveEffect("Buff 9");
        magic.Tick(5);
        Cast(magic, "enchanter_clarity");
        Check(enchanter.ActiveEffects.Any(e => e.Name == "Clarity"), "and does once there is a place");
    }

    /// <summary>Focus items that let a spell reach further.</summary>
    private static void Range()
    {
        const int longerRange = 129;
        var (wizard, engine) = Caster(ClassId.Wizard);
        AbilityDef shock = Of("wizard_shock_of_frost");
        CombatMob mob = Custom(engine, ClassId.Warrior, 45);
        float reach = CombatEngine.ReachOf(shock) + mob.BodyRadius;
        ItemDef item = ItemDatabase.All.Where(i => i.FocusSpell != 0 && i.Slots.Any() && i.AllowsClass("WIZARD") && !i.IsTwoHanded && ItemSpells.Get(i.FocusSpell) is { } f && f.Has(longerRange) && CombatEngine.Allows(f, shock)).First();
        int percent = ItemSpells.Get(item.FocusSpell)!.Effects.First(e => e.Kind == longerRange).Base;
        bool At(float meters) { engine.Tick(5); wizard.RestoreAll(); (mob.X, mob.Y, mob.Z) = (0, 0, meters); return Cast(engine, shock.Id, mob); }
        foreach (EquipSlot slot in Enum.GetValues<EquipSlot>()) wizard.Unequip(slot);
        bool near = At(reach - .2f), far = At(reach + 1f);
        wizard.Equip(item.Id);
        Check(near && !far && At(reach + 1f) && !At((reach - mob.BodyRadius) * (1f + percent / 100f) + mob.BodyRadius + .3f), $"{item.Name} lets {shock.Name} reach {percent}% further than {CombatEngine.ReachOf(shock):0} m");
    }

    /// <summary>Sleep ends with any damage, roots with some of the spells that hurt or by themselves.</summary>
    /// <summary>Spells from above level 50 are too strong for low friends.</summary>
    private static void Strong()
    {
        int before = Expansions.Open;
        Expansions.Set(Expansions.PlanesOfPower);
        var (_, engine) = Caster(ClassId.Cleric, 65);
        var said = new List<string>();
        engine.Message += said.Add;
        bool Takes(string id, int level)
        {
            CharacterState friend = MobClassChecks.Player(ClassId.Warrior, level);
            CombatEngine other = Engine(friend);
            engine.RestoreCompanionAndCooldowns(null, []);
            engine.TryCast(id, other);
            for (int i = 0; i < 600 && engine.IsCasting; i++) engine.Tick(.1f);
            return friend.ActiveEffects.Any(e => e.Id == id);
        }
        Check(!Takes("cleric_aegolism", 44) && said.Contains("Your spell is too powerful for your intended target.") && Takes("cleric_aegolism", 45), "Aegolism, a spell of level 60, needs a friend of level 45");
        Check(Takes("cleric_symbol_of_naltron", 1), "spells up to level 50 take hold of everyone");
        AbilityDef group = Of("cleric_blessing_of_aegolism");
        Check(!CombatEngine.Overpowers(group, 1), $"so does {group.Name}, for a whole group");
        engine.Player.ClearEffects();
        Check(Cast(engine, "cleric_aegolism") && engine.Player.ActiveEffects.Count > 0, "the caster takes their own");
        Expansions.Set(before);
    }

    private static void Breaking()
    {
        const int tries = 2000;
        var (enchanter, engine) = Caster(ClassId.Enchanter);
        CombatMob mob = Custom(engine, ClassId.Warrior, 45);
        ActiveEffect Lasting(string id) => SpellEffects.Build(Of(id).Spell!, 50, mob.Level, onPlayer: false, new Random(1))!;
        bool Wakes(Action hurt) { mob.Hp = mob.MaxHp; mob.Effects.Clear(); mob.Effects.Add(Lasting("enchanter_dazzle")); bool slept = mob.IsMezzed; hurt(); return slept && !mob.IsMezzed; }
        Check(Wakes(() => engine.DamageMob(mob, 1, "melee", melee: true)) && Wakes(() => engine.DamageMob(mob, 1, "poison", "DoT")) && Wakes(() => engine.GuardStrikeForTest(mob, 1)), "a blow, a poison and another creature wake a sleeper");
        Check(!Wakes(() => engine.Tick(7f)), "nothing else does");

        float Breaks(int hold, bool jolts, int level = 50)
        {
            int free = 0;
            mob.Level = level;
            for (int i = 0; i < tries; i++)
            {
                mob.Hp = mob.MaxHp;
                mob.Effects.Clear();
                ActiveEffect root = Lasting("enchanter_paralyzing_earth");
                root.RootHold = hold;
                mob.Effects.Add(root);
                engine.DamageMob(mob, 1, "test", jolts: jolts);
                if (!mob.IsRooted) free++;
            }
            mob.Level = 45;
            return 100f * free / tries;
        }
        float plain = Breaks(0, true), held = Breaks(62, true), low = Breaks(0, true, 20), blows = Breaks(0, false);
        Check(MathF.Abs(plain - 55) < 4 && MathF.Abs(held - 21) < 4 && MathF.Abs(low - 25) < 4 && blows == 0,
            $"a spell that hurts tears roots {plain:0}% of the time, {held:0}% with both abilities for it, {low:0}% on a creature 30 levels below, and a blow {blows:0}%");
        enchanter.Alternate.BuyAll();
        Check(SpellEffects.Build(Of("enchanter_root").Spell!, 50, 45, false, new Random(1)) is { RootLevel: 50, RootResist: ResistType.Magic }, "roots know who cast them");

        (int Free, int Ticks) Escape(int resist)
        {
            mob.Profile = mob.Profile with { Resists = new Dictionary<ResistType, int> { [ResistType.Magic] = resist } };
            int free = 0, ticks = 0;
            for (int i = 0; i < 300; i++)
            {
                mob.Hp = mob.MaxHp;
                mob.Effects.Clear();
                mob.Effects.Add(Lasting("enchanter_paralyzing_earth"));
                for (int n = 0; n < 25 && mob.IsRooted; n++) { engine.TickEffectsForTest(mob, 6f); ticks++; }
                if (!mob.IsRooted) free++;
            }
            return (free, ticks);
        }
        var weak = Escape(0);
        var strong = Escape(120);
        Check(strong.Ticks < weak.Ticks / 4 && strong.Free > 290, $"creatures also get free by themselves, sooner with resistance: {6f * weak.Ticks / 300:0} s on average with none and {6f * strong.Ticks / 300:0} s with 120");

        var (_, world) = Caster(ClassId.Warrior);
        CombatMob angry = Custom(world, ClassId.Warrior, 50);
        var helper = new CombatEngine(MobClassChecks.Player(ClassId.Warrior, 50), world);
        helper.AddMob(angry);
        world.SetPlayerPosition(0, 0, 10);
        helper.SetPlayerPosition(0, 0, 2);
        (angry.X, angry.Y, angry.Z) = (0, 0, 0);
        world.Anger(angry, 5000);
        helper.Anger(angry, 1);
        bool far = angry.Holder == null;
        angry.Effects.Add(Lasting("enchanter_paralyzing_earth"));
        world.Tick(.1f);
        Check(far && angry.Holder == helper, "a rooted creature turns to whoever stands closest");
    }

    private static void Walls()
    {
        var (_, engine) = Caster(ClassId.Enchanter);
        CombatMob mob = Custom(engine, ClassId.Warrior, 30);
        bool open = false;
        engine.HasClearPath = (_, _, _, _) => open;
        string said = "";
        engine.Message += text => said = text;
        bool charm = engine.TryUseAbility("enchanter_dazzle", mob);
        Check(!charm && said == "You cannot see your target.", "no spell goes through a wall");
        Check(engine.TryUseAbility("enchanter_calm", mob), "calming spells do");
        engine.Tick(20f);
        open = true;
        Check(engine.TryUseAbility("enchanter_dazzle", mob), "in the open it works");
        var (_, wizard) = Caster(ClassId.Wizard);
        CombatMob near = Custom(wizard, ClassId.Warrior, 30), hidden = Custom(wizard, ClassId.Warrior, 30);
        wizard.HasClearPath = (_, _, _, m) => m == near;
        AbilityDef blast = AbilityDatabase.All.First(a => a.ClassName == "WIZARD" && a.TargetType == AbilityTarget.PBAE && a.Level <= 50 && a.DamageMax > 0);
        for (int i = 0; i < 5 && near.Hp == near.MaxHp; i++) { Cast(wizard, blast.Id); wizard.Tick(60f); }
        Check(near.Hp < near.MaxHp && hidden.Hp == hidden.MaxHp, $"{blast.Name} spares who stands behind a wall");
        ItemDef burst = ItemDatabase.All.First(i => i.InWorld && i.Click is { Rule: ItemClickRule.Anywhere } click && ItemSpells.Get(click.SpellId) is { IsBeneficial: false, IsAroundCaster: true, IsDirectDamage: true, OnlyKind: 0 });
        near.Hp = near.MaxHp;
        for (int i = 0; i < 10 && near.Hp == near.MaxHp; i++) { wizard.TryUseItem(new ItemUse(burst, false, () => 5, () => { })); wizard.Tick(20f); }
        Check(near.Hp < near.MaxHp && hidden.Hp == hidden.MaxHp, $"so does the spell in {burst.Name}");
    }

    private static void Pets()
    {
        var (_, engine) = Caster(ClassId.Magician);
        Cast(engine, "magician_greater_conjuration_earth");
        PetState pet = engine.Pet!;
        Check(pet is { Level: 41, MaxHp: 3075, ModelCode: "elemental_earth" }, $"Greater Conjuration: Earth calls a level {pet.Level} {pet.Name} with {pet.MaxHp} health");
        Cast(engine, "magician_burnout_iii");
        Check(pet.HastePct >= 50 && pet.Strength == 50, $"Burnout III: {pet.HastePct}% haste, {pet.Strength} strength");
        pet.Hp = 100;
        Cast(engine, "magician_renew_summoning");
        Check(pet.Hp > 200, $"Renew Summoning heals it to {pet.Hp}");
        Check(!engine.TryUseAbility("necromancer_renew_bones"), "Renew Bones only mends the undead");
        var (_, dark) = Caster(ClassId.Necromancer);
        Cast(dark, "necromancer_invoke_death");
        Check(dark.Pet is { Level: 41, IsUndead: true }, "Invoke Death calls a level 41 skeleton");
    }

    /// <summary>What spells do beyond damage, healing and numbers: destroying, curses, threat, focus and the rest.</summary>
    private static void LesserEffects()
    {
        var (_, wizard) = Caster(ClassId.Wizard, 65);
        CombatMob low = Custom(wizard, ClassId.Warrior, 50), high = Custom(wizard, ClassId.Warrior, 55);
        Cast(wizard, "wizard_disintegrate", low);
        wizard.Tick(130f);
        Cast(wizard, "wizard_disintegrate", high);
        Check(!low.IsAlive && !low.KillCredited && high.IsAlive, "Disintegrate ends a creature of level 50 without a reward and leaves one of level 55 alone");

        var (cleric, mend) = Caster(ClassId.Cleric, 65);
        ActiveEffect curse = new() { Id = "curse", Name = "Curse", IsDebuff = true, DurationSeconds = 600, RemainingSeconds = 600, CurseCounters = 9, HpPerTick = -1 };
        cleric.AddEffect(curse);
        Cast(mend, "cleric_remove_curse");
        int left = curse.CurseCounters;
        Cast(mend, "cleric_remove_greater_curse");
        Check(left == 1 && !cleric.ActiveEffects.Contains(curse), $"Remove Curse leaves {left} of 9 counters and Remove Greater Curse none");
        cleric.ClearEffects();
        Cast(mend, "cleric_blessing_of_reverence");
        float slow = Of("cleric_superior_healing").CastTimeSeconds;
        mend.TryUseAbility("cleric_superior_healing");
        Check(mend.CastTotal < slow, $"Blessing of Reverence: Superior Healing takes {mend.CastTotal:0.##} seconds instead of {slow}");

        var (druid, calm) = Caster(ClassId.Druid, 65);
        CombatMob plant = Custom(calm, ClassId.Warrior, 20);
        bool any = Cast(calm, "necromancer_defoliate", plant);
        plant.Profile = plant.Profile with { BodyType = 25 };
        Check(!any && Cast(calm, "necromancer_defoliate", plant) && plant.Hp < plant.MaxHp, "Defoliate only works on plants");
        CombatMob animal = Custom(calm, ClassId.Warrior, 20);
        animal.Profile = animal.Profile with { BodyType = 21 };
        Cast(calm, "druid_invisibility_versus_animals");
        Check(animal.Overlooks(druid) && !plant.Overlooks(druid), "Invisibility versus Animals hides from animals only");

        var (dark, voice) = Caster(ClassId.ShadowKnight, 65);
        CombatMob foe = Custom(voice, ClassId.Warrior, 60);
        voice.Anger(foe, 100f);
        float plain = foe.Threat[voice];
        Cast(voice, "shadowknight_voice_of_thule");
        voice.Anger(foe, 100f);
        Check(Math.Abs(foe.Threat[voice] - plain - 112f) < .01f, $"Voice of Thule: 100 threat counts as {foe.Threat[voice] - plain:0}");
        var (_, quiet) = Caster(ClassId.Wizard, 65);
        CombatMob angry = Custom(quiet, ClassId.Warrior, 60);
        quiet.Anger(angry, 1000f);
        // The creature strikes back meanwhile, and a blow can break the spell.
        for (int i = 0; i < 5 && angry.Threat[quiet] >= 1000f; i++) { Cast(quiet, "wizard_concussion", angry); quiet.Tick(5f); }
        Check(angry.Threat[quiet] is >= 1f and < 1000f, $"Concussion lowers a threat of 1000 to {angry.Threat[quiet]:0}");

        var (bard, song) = Caster(ClassId.Bard, 65);
        float voiceless = SkillDatabase.SongPowerMultiplier(BardInstrument.Singing, bard);
        song.TryUseAbility("bard_amplification");
        for (int i = 0; i < 100 && bard.SingingSkill == 0; i++) song.Tick(.1f);
        Check(SkillDatabase.SongPowerMultiplier(BardInstrument.Singing, bard) > voiceless, $"Amplification: singing goes from {voiceless:0.#} to {SkillDatabase.SongPowerMultiplier(BardInstrument.Singing, bard):0.#}");

        SongsWound();
        SongsSpareGuards();
        SongsBiteAtOnce();
        InstrumentsReachEverySong();
        SongOfTravelHolds();

        var (_, necro) = Caster(ClassId.Necromancer, 65);
        CombatMob victim = Custom(necro, ClassId.Warrior, 40);
        victim.MaxHp = victim.Hp = 50000;
        Cast(necro, "necromancer_splurt", victim);
        int was = victim.Hp;
        necro.Tick(6f);
        int one = was - victim.Hp;
        was = victim.Hp;
        necro.Tick(6f);
        Check(one > 0 && was - victim.Hp == one + 12, $"Splurt does {one}, then {was - victim.Hp}");
    }

    /// <summary>Every spell is cast once on something it works on and has to leave a mark.</summary>
    private static void Everything()
    {
        var idle = new List<string>();
        var caster = MobClassChecks.Player(ClassId.Cleric, 65);
        caster.SetAllAbilities(true);
        caster.DebugUnkillable = true;
        foreach (AbilityDef ability in AbilityDatabase.All.Where(a => a.Spell != null))
        {
            MobSpell spell = ability.Spell!;
            caster.ClearEffects();
            Array.Clear(caster.Inventory.Root.Slots);
            CombatEngine engine = Engine(caster);
            bool marked = false;
            CombatMob mob = Custom(engine, ClassId.Warrior, 20);
            mob.Hp = mob.MaxHp - 1;
            string kind = spell.TargetType switch { 9 => "an animal", 10 => "undead", 11 => "summoned", 16 => "a plant", 17 => "a giant", 18 => "a dragon", _ => "" };
            if (kind != "") mob.Profile = mob.Profile with { BodyType = spell.TargetType switch { 9 => 21, 10 => 3, 16 => 25, 17 => 4, 18 => 30, _ => 28 } };
            if (ability.TargetType == AbilityTarget.Pet || spell.Has(CombatEngine.CallCompanion)) { engine.TryUseAbility("necromancer_cavorting_bones"); engine.Tick(9f); if (engine.Pet is { } own) own.Hp = 1; }
            caster.SetHp(caster.MaxHp / 2);
            caster.SpendMana(caster.Mana / 2);
            engine.PlayerShadowStepped += () => marked = true;
            engine.CorpseSought += () => marked = true;
            engine.PetCalled += _ => marked = true;
            engine.PetResized += (_, _) => marked = true;
            engine.WorldTouched += _ => marked = true;
            if (CombatEngine.NeedsSomebodyElse(ability)) (engine.AllyTarget = Engine(MobClassChecks.Player(ClassId.Cleric, 50))).WorldTouched += _ => marked = true;
            engine.ItemSummoned += _ => marked = true;
            engine.CombatText += (_, _, _) => marked = true;
            engine.Message += text => marked |= text.Contains("returns to where") || text.Contains("feigns") || text.Contains("forgets") || text.Contains("resisted") || text.Contains("answers your call");
            string said = "";
            engine.Message += text => said = text;
            int mana = caster.Mana, petHp = engine.Pet?.Hp ?? 0;
            bool began = engine.TryUseAbility(ability.Id, mob);
            for (int i = 0; i < 400 && engine.IsCasting; i++) engine.Tick(.1f);
            marked |= caster.ActiveEffects.Any() || mob.Effects.Count > 0 || caster.Mana > mana || !mob.IsAlive || engine.Pet?.Effects.Count > 0 || engine.Pet?.Hp > petHp;
            // Nothing here is poisoned, sick, blind, enchanted or tired.
            marked |= spell.Effects.All(e => e.Kind is 20 or 24 or 27 or 35 or 36 or 116 or 10);
            if (!began || !marked) idle.Add($"{ability.Id} ({said})");
        }
        Check(idle.Count == 0, $"each of {AbilityDatabase.All.Count(a => a.Spell != null)} spells does something: [{string.Join(", ", idle)}]");
    }
}
