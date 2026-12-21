# Classic EverQuest combat, spells, skills and leveling (research)

Scope: original EverQuest (1999-2001, level cap 50) and Project 1999 as the main public rule reference. Existing mod docs (`docs/reference/classes-leveling.md`, `docs/reference/eq-test-space.md`, `docs/reference/target-highlight.md`) already contain some port decisions (Selo's, bard twisting, song list, auto-target, mob difficulty); this file fills in the classic rules and flags guesses.

## 1. Auto-attack and melee rounds

- Melee is timer-based, not button-mashing. Each weapon has **damage** and **delay**; delay is in tenths of a second (a 28-delay weapon swings about every 2.8 s). Main hand and off-hand (dual wield) run independent timers. Haste reduces the delay; slow increases it.
- **Damage caps by level and archetype** (classic, on listed weapon damage):

| Level | Caster | Priest | Melee/Tank |
|---|---:|---:|---:|
| 1-9 | 6 | 9 | 10 |
| 10-19 | 10 | 12 | 14 |
| 20-29 | 12 | 20 | 30 |
| 30-39 | 18 | 26 | 60 |
| 40+ | 20 | 40 | 100 |

- **Main-hand damage bonus** starts at level 28. For one-handers the common P99 formula is `floor((level - 25) / 3)` (level 28 = +1, level 50 = +8). Classic-era two-handers use the same bonus (the Velious table that boosts 2H bonus is later); cite uncertainty for exact 2H values.
- **Off-hand** gets no damage bonus, rolls its own timer, and only swings when the dual-wield check succeeds. P99 lists chance ≈ `(level + DualWieldSkill) / 400` (classes and caps vary; Bard/Monk/Ranger/Rogue ~65-76% at 50, Warrior ~55%). Off-hand double attack requires Double Attack skill 150+.
- **Double attack** gives a second swing on the same timer; **triple attack** is later. Monks get innate double attack; Warriors/Rangers/Rogues/Paladins/SKs at class levels; check per-class skill tables.
- **Hit/damage roll (P99 "Advanced Max Damage")**: a weighted d20 is produced from attacker Wrath and defender mitigation:
  - `Wrath = WeaponSkill + StatModifier + wornATK + spellATK`
  - `StatModifier = ((2 * STR) - 150) / 3` (0 if STR <= 75; DEX for archery)
  - `InputMitigation = wornAC + spellAC + DefenseSkill/5 + AGI/20 + 5`
  - Weighted d20 = clamp(`floor((((rand*Wrath - rand*Mitigation) + ((Wrath+Mitigation)/2)/2) * 20) / ((Wrath+Mitigation)/2))`, 0, 19); damage = `WeaponDamage * (d20/10) * ExtraPercent/100`, plus crit/bonus and main-hand damage bonus. `ExtraPercent` is 100 below Wrath 115 and otherwise varies between 100% and a class cap (about 210% in classic) based on Wrath.
  - Simpler rule of thumb: max hit ≈ capped weapon damage × multiplier (roughly 2× at low level, up to ~3.8-4.2× for melee at 50) + damage bonus.
- **NPC max hit** rough classic formula: `2 * level + 2` (giants/spectres +20); level 40+ NPCs can hit for 100 + 4/level. Use as a guideline, not exact.
- **Criticals** exist for Warriors (small chance; DEX helps), Rogues (backstab/opening strikes), Rangers (archery); Monk specials (Flying Kick, Dragon Punch, Eagle Strike, Round Kick, Tiger Claw) are on timers and share cooldowns. **Bash/Kick/Slam** share a cooldown; Bash/Slam can stun and interrupt casting (Slam is a Barbarian/Ogre/Troll racial and needs no shield).
- **Backstab** (Rogue) requires a piercing weapon and position behind/flanking; damage scales with Backstab skill and weapon damage.
- **Archery** uses DEX, bows/arrows, and a 2× damage modifier (reduced for stationary targets under later rules); **Throwing** uses STR and thrown weapons.
- **Weapon procs** (magic weapons) roughly `(DEX / 170) + 0.5` procs per minute main hand; off-hand half rate.
- **NPC attack/spell behavior**: mobs use class-like AI: melee, special abilities, spells, aggro on faction/sight/proximity, social assist (nearby same-faction mobs join), fleeing at low HP (humanoids), root/fear/mez behavior, and zone-wide assist rules vary by zone.

Sources: https://wiki.project1999.com/Game_Mechanics (damage caps, dual wield, max damage, weighted d20, proc rates, backstab, NPC max hit) and https://wiki.project1999.com/Statistics (damage bonus, weapon ratio, ATK/AC).

## 2. Skills: weapon, defense, magic schools, instruments

Skill list in classic P99: https://wiki.project1999.com/Skills . Every class has its own skill table and caps (class pages list "Combat Skills", "Casting Skills", "Miscellaneous Skills").

Categories:
- **Weapon skills**: 1H Slash, 1H Blunt, 2H Slash, 2H Blunt, Piercing, Hand to Hand, Archery, Throwing. (2H Piercing is later added in Luclin/Velious era; skip for classic or mark as non-classic.)
- **Defensive/melee skills**: Defense (raises AC), Offense (raises ATK/damage), Dodge, Parry, Riposte, Block (Monk), Dual Wield, Double Attack, Bash, Kick, Slam, Taunt, Disarm, Backstab (Rogue), Monk specials (Flying Kick, Dragon Punch, Eagle Strike, Round Kick, Tiger Claw, Mend, Feign Death, Safe Fall).
- **Magic schools**: Abjuration (protective/buffs, e.g. resist buffs, shields), Alteration (heals, buffs, roots, most utility/charm? charm is Alteration on P99: Charm lists Alteration), Conjuration (summoning pets/items, some damage/DoTs), Divination (detection, invisibility, see-invis, some utility), Evocation (direct damage: fire/cold/magic nukes); plus **Channeling** (keeping casts through hits), **Meditate** (mana regen while sitting, learned at level 4+ for casters/priests), **Specialization** (school focus, level 20+), **Research** (spell crafting, level 16+ wizards etc.).
- **Bard skills**: Singing, Percussion, Stringed, Brass, Wind — each bard song is tied to one; using the matching instrument boosts the song and using that skill determines missed notes/fizzles. Dexterity affects missed-note rate.
- **Other**: Safe Fall (Monk 3, Rogue 12, Bard 24; max caps 200/94/40; mod uses `(23 * 0.99^skill + 2)%` skill-up formula from EQEmu), Swimming, Sense Heading, Hide/Sneak, Forage, Tracking, Pick Lock, Pick Pocket, Apply Poison, Bind Wound, Alcohol Tolerance, Begging, Fishing.

Caps and progression:
- General rule: level-capped skills rise about `5 * (level + 1)` (or `5 * level` then +5) until the class cap; final caps vary a lot. Examples: Wizard Offense 140, 1H Blunt 110, Defense 145, Casting schools 235, Channeling 200, Meditate 235/252; Warrior Defense 252, Monk 230/252, Rogue 252, Paladin/SK 230/252, Bard 200 (later 252), Ranger 200 (later 220), Cleric/Shaman/Druid 200, Enchanter/Magician/Necromancer/Wizard 145. Weapon caps: melee/tank ~200+, priests ~175-200, casters ~110-140; priests advance weapon skills around `4 * level + 4` up to their cap rather than 5/level.
- **Skill-ups are use-based**: you must attempt the skill on level-eligible content. Green (no-XP) mobs give no weapon/combat skill-ups; dark green very little; blue some; white/yellow the sweet spot; red many but dangerous. WIS/INT (whichever is higher) improves casting/general skill-up rate; DEX improves weapon/rogue skill-ups; class/level determines caps; primary stats also affect some skill checks. Use a skill-up chance model (for example `(base + stat factor) * level/conFactor`) and label it an approximation; the mod's Safe Fall formula is the only EQEmu default documented in the reference docs.
- Class trainers in starting guilds can train skills for money; classic lets you train a skill only after putting at least one point into some untrained skills; in this port a simple trainer/skill auto-learn at level-up is acceptable for playability.

Sources: https://wiki.project1999.com/Skills , https://wiki.project1999.com/Skill_Defense , https://wiki.project1999.com/Skill_Channeling , https://wiki.project1999.com/Skill_Alteration , https://wiki.project1999.com/Wizard , https://p99.funcamp.net/Skill_Defense , P99 forum on skill caps per level https://www.project1999.com/forums/showthread.php?t=139304 and priest caps https://www.project1999.com/forums/showthread.php?t=340357 , Safe Fall in `docs/reference/classes-leveling.md`.

## 3. Casting: mana, cast time, fizzle, interrupt, recovery

- Spells cost mana, have a **casting time**, a **recovery/recast time** (typically 2.5 s for instant spells; longer recast for some), and a spell bar/gem cooldown. A spell takes effect when the cast completes; moving during a normal cast interrupts it (Bards are the exception for songs).
- **Fizzle** = failed cast from insufficient skill relative to the spell's level; costs part of the mana (classic fizzle consumes some mana, exact fraction varies by client/era) and a short fizzle recovery. Rule of thumb: the cast skill must be near the spell's required level; a level-14 spell needs about 70+ in its school, and each school's level-based cap is commonly `5 * (level + 1)` (some skills 5/level, casters may advance 3/level after certain points). P99 does not publish an exact fizzle formula; a practical model is `fizzleChance = clamp((minSkillForSpell - schoolSkill) / scale + base, 0, 0.9)` where `minSkillForSpell ~ 5 * spellLevel`. Mark as approximation.
- **Channeling** reduces interruption when hit during a cast. P99's described chance = `ChannelingSkill + PlayerLevel + bonus-for-casting-below-level`, capped at 370 (max chance); a hit rolls against that; 5% per attack reduction is mentioned in the P99 mechanics notes. Implement: on damage during cast, roll channeling to avoid interruption; otherwise lose the cast (mana already spent at start or partial).
- **Resists**: five resist types: Magic, Fire, Cold, Poison, Disease. Rough P99/EQEmu numbers: every ~6 resist points ≈ 1% more full-resist chance; level difference matters strongly (~12% for 7 levels, ~20% for 10 levels); PvE caps around 5%/95% unless immune/unresistable. Spells have resist type and modifier (e.g. -50 fire). Use resist = caster level vs target level + target resist; partial resist for damage spells is possible (classic has partial resists; keep simple: full resist / full hit / partial 25-75%).
- **Buff/debuff durations** use 6-second ticks (classic "tick"). Most buffs last many ticks/minutes; DoTs tick every 6 s on landing and each tick; HoT/regeneration similarly; mana regen ticks. Buff slots are limited (classic ~15-25 slots by level/class; modern ports can simplify). Same-line buffs overwrite (stronger/higher level wins in general); buffs and debuffs stack by line; dispel removes magic effects.
- **Crowd control**: Mesmerize (single-target, breaks on damage; Bard PBAE lullaby/mez, Enchanter), Root (holds target in place; breaks on damage chance, PvP break chance 20% of damage per P99 note), Fear (target flees; breaks on damage), Charm (Enchanter/Bard; target fights for caster; breaks on damage/resist checks; limited max target level), Slow/Haste (percentage melee speed modifiers; slow caps exist), Stun (interrupts casting; Ogre frontal stun immunity), Silence. Mez/root/fear/charm should set flags in `ActiveEffect` and block AI actions accordingly.
- **Illusion/utility**: invisibility, see-invisible, levitate, water breathing, bind/gate, teleports (Druid/Wizard), Spirit of Wolf (run speed), damage shields, symbols (HP buffs), clarity (mana regen), haste.

Sources: https://wiki.project1999.com/Game_Mechanics , https://wiki.project1999.com/Statistics , https://wiki.project1999.com/Skill_Channeling , P99 channeling fix thread https://project1999.com/forums/showthread.php?t=395675 , https://wiki.project1999.com/Spells (category).

## 4. Pet classes

- **Magician**: four elemental pet lines — Earth (tanky, roots, bash/kick), Air (stuns, high avoidance), Water (water-breathing, direct-damage strikes), Fire (offensive, damage shield, nukes). First pets at level 4 (Elementalkin: Earth/Air/Water/Fire), upgrades at 8, 12, 16, 20, 24, 29, ... (see P99 Pet Guide). Pet level range and HP vary by element and spell tier; higher-level pets gain double attack and (with weapons) dual wield.
- **Necromancer**: undead skeleton line starting at level 4 (Cavorting Bones? classic pet line), upgrades through 50; pet is a Warrior-type with bash/kick at higher tiers, can be given weapons, and undead-only utility. Necromancer also gets fear, DoTs, lifetaps, and later a spectral pet.
- **Shadow Knight**: undead servant line: Leering Corpse (L9, pet level 3-5, 70-90 HP), Bone Walk (L15), Convoke Shadow (L22), Restless Bones (L30), Animate Dead (L39); lower pet power than Necromancer.
- **Enchanter**: no permanent classic elemental pet; the signature is **Charm** (level 12, up to level 25 target; higher tiers/Animate? verify before adding an animation pet). Charmed pets keep their own attacks/abilities and can be given items; charm breaks are dangerous. Enchanter also has mez, haste, clarity, illusions.
- **Bard**: can charm (single-target charm songs, e.g. Kelin's Lugubrious Lament is lull; charm songs come later; verify exact classic list) and mez; not a permanent pet class.
- **Druid/Shaman/Ranger/Paladin/Cleric/Wizard/Warrior/Rogue/Monk**: no pets in classic (Shaman gets Spirit of the Wolf, not a pet; Druid gets nothing; later expansions add beastlord etc.).
- **Pet commands**: `/pet attack <target>`, `/pet follow me` (`/pet guard me`), `/pet guard here`, `/pet sit down`, `/pet back off`, `/pet taunt on|off`, `/pet get lost` (kills pet), `/pet health`, `/pet target`, `/pet hold` (later command; classic P99 has hold). Pets auto-attack when the owner is attacked (guard mode) unless `/pet hold`.
- **Pet XP**: classic EQ penalizes XP if the pet does too much of the kill. P99's Pet Guide notes pet XP rules; a common classic rule is if pet outdamages the owner the owner gets reduced (or no) XP. Confirm exact percentage on P99 before hard-coding; the port can use "pet must do less than 50% of damage for full XP" as a documented approximation.

Sources: https://wiki.project1999.com/Pet_Guide (elemental tables, Shadow Knight pet table, commands) and class spell pages (Charm: https://wiki.project1999.com/Charm ).

## 5. Bard songs and instruments (classic)

- Every classic bard song has a **3-second cast**, **no mana cost** (tiny exceptions exist in later eras), **no recast timer**, no global cooldown, and can be sung **while moving at full speed**. Taking damage does not interrupt a song; stuns do.
- Most songs last **18 seconds (3 ticks)** after landing and pulse every 6 s while maintained. Songs can be twisted: cast song A, then B, then C, then restart A before A expires. Three songs are very reliable; four are standard; five drop songs often. `/melody <gems>` automates twisting (P99/mod implementation). Singing a new song does not instantly cancel old songs; they expire after their duration. The mod's implementation in `docs/reference/classes-leveling.md` adds "song toggles / press another song" as a port convenience.
- **Instruments** multiply matching song effects. Types: Percussion (drums), Stringed (lutes/mandolins), Brass (horns), Wind (flutes/piccolos), Singing (voice, no instrument). P99 instrument mods (table values are ×10, so 18 = 1.8×, 26 = 2.6×):
  - Percussion: Hand Drum 1.8×, Mistmoore Battle Drums 2.1×, Nostrolo Tambourine 2.2×, Sharkskin Drum 2.2×, Selo's Drums of the March 2.4×, Drums of the Beast 2.6×.
  - Stringed: Lute/Mandolin 2.0×, Gypsy Lute 2.1×, Lute of the Howler 2.2×, Lyran's Mystical Lute 2.5×.
  - Brass: Alluring Horn 1.8×, Horn 2.0×, Conch Shell Horn 2.1×, Denon's Horn of Disaster 2.4×, Immaculate Shell Horn 2.4×.
  - Wind: Wooden Flute 1.8×, Minotaur Horn 2.0×, Faun Flute 2.1×, Unicorn Horn 2.2×, Flute of the Sacred Glade 2.5×.
  - Many songs work without an instrument; matching instrument only boosts; some utility songs have no boost. Instruments are held in primary/secondary slots (some are secondary-only). Singing Short Sword (epic, later) acts as 1.8× for all.
- **Skill check**: each song is tied to Singing/Percussion/Stringed/Brass/Wind; missed notes (song fizzle) depend on the skill and DEX; using the instrument trains its skill. Song strength scales with bard level and instrument mod; charm/mez durations are fixed tick counts and CHAR/level affects resist/break, not duration.
- **Classic song list up to 50** (from P99/mod notes; classic-era entries):
  1 Chant of Battle (Percussion, group AC/STR/DEX), 2 Chords of Dissonance (Stringed, PBAE DoT), 3 Jaxan's Jig o' Vigor (Percussion, stamina regen), 4 Lyssa's Locating Lyric (Singing, locate corpse), 5 Selo's Accelerando (Percussion, run speed), 6 Hymn of Restoration (Stringed, group HP regen), 7 Jonthan's Whistling Warsong (Percussion, self haste/STR?), 10 Anthem de Arms (Stringed? group haste/STR), 12 Brusco's Boastful Bellow (Singing, DD + stamina drain), 15 Kelin's Lucid Lullaby (Stringed? PBAE mez, cap 25), 18 Denon's Disruptive Discord (Brass, PBAE DoT + AC debuff), 20 Largo's Melodic Binding (Stringed? slow/root? verify), 23 Selo's Consonant Chain (Percussion? slow/root), 28 Crission's Pixie Strike (Wind? mez, cap 45), 30 Fufil's? (verify exact name/effect), 34 Cantana of Soothing (Stringed? group heal), 38 Tuyen's Chant of Flame (Brass? DoT), 42 McVaxius' Berserker Crescendo (Brass, group haste/STR), 46 Tuyen's Chant of Frost (Brass? DoT), 48 Selo's Chords of Cessation (Stringed? PBAE DoT + slow), 50 Verses of Victory (Stringed? group stat/AC). Names/levels from P99 Bard songs table; effects marked verify where uncertain.
  - Selo's Accelerando: +20% at level 5 rising +1%/level to +65% at 50 (mod's confirmed rule); only drums multiply it; total speed cap 2.55× in the mod.
  - Mod song rules (confirmed in `docs/reference/classes-leveling.md`): 18 s duration, 6 s pulse, twist/toggle behavior, instruments boost matching song, drums for Selo's, horns for brass songs, lutes for stringed, flutes for wind; song DoTs tick every 6 s.

Sources: https://wiki.project1999.com/Bard/Songs , https://wiki.project1999.com/Bard_Instruments , https://wiki.project1999.com/Astuce_Bard_Guide , https://wiki.project1999.com/Thrasos%27_Bard_Guide , https://wiki.project1999.com/BRD , and `docs/reference/classes-leveling.md`.

## 6. Buffs, debuffs, DoTs, HoTs, CC, resists

- Buff lines are class-specific: Cleric (symbols, Valor, resist buffs, divine aura), Druid (Skin like Wood/Stone, Strength of Nature, regen, damage shield, SoW), Shaman (Talisman HP, stat buffs, regen, haste, slow, poison/disease debuffs, malo line later? classic malo is Mage? verify), Enchanter (Clarity mana regen, haste, stat buffs, mezzes, charm, tash/slow), Magician (damage shield, pet buffs, burnout? later), Necromancer (lifetap, darkness/DoTs, fear, undead slow), Wizard (damage shield? actually Magician; Wizard has Shield? skin? Wizard has barriers, root, nukes, ports), Paladin (symbol-like? lay hands, buffs), Ranger (Skin like Nature? damage shield, SoW, stat buffs), Shadow Knight (lifetap/DoT, fear, buffs).
- **DoT/HoT tick**: 6 s; land tick happens immediately on application for most classic DoTs/HoTs? Classic EQ DoTs often tick on landing then each 6 s; mark tick schedule and total duration.
- **Debuffs**: resist debuffs (Tashani lowers magic resist; Malo lowers all? later), slow (Shaman slow line), AC/attack debuffs, stat debuffs. Keep sources in `ActiveEffect.Source` so the character sheet tooltip can show "Tashani: +X" etc.
- **Crowd control**: mez (single/PBAE; breaks on any damage; undead/animal restrictions on some), root (breaks chance), fear (breaks on damage, target flees), charm (level cap, break chance, pet bar), stun (Ogre immunity from front), silence. Each should apply flags on the target; player mez/fear/root must be respected by input/AI.

## 7. Tab targeting: classic rules and good modern handling

Classic/P99 targeting:
- **Mouse click** selects an NPC.
- **F8** targets the nearest NPC in view; **F7** nearest PC; **Tab** swaps between self and last target; `/assist` targets your target's target; `/target <name>` targets by partial name; F1-F6 select self/pet/group.
- P99 **removed cycle targeting** (Tab cycling NPCs 1-10) and the target ring as unclassic; comments note cycling made crowd control too easy. Classic trilogy era had some target cycling in other clients; P99's page is the clearest statement of the 1999-style restrictions.
- Sources: https://wiki.project1999.com/Targeting and https://wiki.project1999.com/User_Interface_Guide (H = hail, Q = attack on some clients).

For a modern port, "feels good and smart" tab targeting usually means (synthesis of EQ-likes/WoW-style practices; cite WoW's TargetNearestEnemy/Shift-Tab reverse as the common model: https://onlyfarms.gg/wiki/general/tab-targeting-in-games and https://forums.everquest2.com/index.php?threads%2Ftargetting.3295%2F):
- Tab selects the best **hostile/attackable** target near the screen center/front cone, not a random mob behind the camera; ignore dead, friendly NPCs, merchants, quest NPCs and unattackable critters unless no hostile exists (or use Shift+Tab to include neutral NPCs).
- Score candidates by distance and angle to camera forward (`score = dist + anglePenalty * |angle|`), require a max range (e.g. 60 m), line of sight, and skip the current target on the next press.
- On the first press with no valid target, pick the nearest; on repeated presses, cycle outward/angularly through candidates in stable order without repeats; if the current target dies, fall back to the nearest live candidate (or auto-target the mob that hit you, as the mod does).
- Shift+Tab cycles backward; clicking a mob selects it directly; Tab should not fight mouse aim. Keep a small "sticky" hysteresis so the target does not flicker between two equidistant mobs.
- Show target ring/outline (mod's `target-highlight.md` uses gold ring/outline and Esc clears target first) and make Esc clear target before opening the escape menu.

## 8. Leveling curve (classic 1-50)

- Cumulative XP to complete level L = `L^3 * C * R * H`, where C/R are class/race modifiers (normally normalized to 1.0 for a baseline Human Cleric) and H is the hell-level multiplier. Classic 1-50 multipliers: levels 1-29 = 1.0; 30-34 = 1.1; 35-39 = 1.2; 40-44 = 1.3; 45-50 = 1.4. Hell levels (where total jumps extra) are 30, 35, 40, 45. Example XP needed to complete a level from P99 table: L1 1,000; L2 7,000; L3 19,000; ... L20 1,141,000; L21 1,261,000 ... L29 2,437,000; L30 5,311,000; L35 8,215,600; L40 12,017,200; L45 16,835,800; L50 10,291,400. Cumulative at 50 = 175,000,000 for baseline.
- **Race XP modifiers (requirement multiplier)**: Halfling 0.95 (+5%), Barbarian 1.05 (-5%), Ogre 1.15 (-15%), Troll 1.20 (-20%), Iksar 1.20 (-20%; not classic 12), all others 1.00. **Class modifiers (original era requirements)**: Paladin/SK/Ranger/Bard 1.40, Monk 1.20, Wizard/Magician/Enchanter/Necromancer 1.10, Rogue 0.91 (bonus), Warrior 0.90 (bonus), Cleric/Druid/Shaman 1.00. Multipliers multiply (Troll SK = 1.2 × 1.4 = 1.68). P99 Blue/Green later removed class *penalties* but kept bonuses (Warrior/Rogue) and racial modifiers; the P99 Sortable Race Class Matrix lists combined post-removal values (e.g. Human Warrior 0.90, Halfling Warrior 0.855, Troll SK 1.2, Ogre SK 1.15). For a classic-feeling single-player port, use the original era table (including penalties) or expose the P99 post-removal values as a config; document which.
- **XP from kills**: solo blue/higher mob = `L^2 * ZEM` where ZEM uses base 75 (most outdoors 75, dungeons 80, newbie zones 100; GFaydark ZEM 0.75). Green/light-blue give reduced XP (25%/50%) or zero; P99 caps a single kill at 11% of a level. Group XP splits with bonus and XP-total weighting (not needed for solo, but implement if party).
- **Death**: level 5+ loses XP on death; can de-level; corpse run; classic has no XP debt (mod uses debt; port can keep simpler rule).
- **Quest XP**: classic quests often reward items/coin and some XP, not a uniform XP faucet. User requirement: quests should give XP. Use `xpReward = level-based budget` (for example mob-level^2 * ZEM * kills-equivalent, scaled to quest length) and show it in the journal; mark as project rule.
- **Level cap 50** for classic; level 20 threshold (user rule): spells/songs/abilities are auto-granted through level 20; levels 21-50 spells/songs are purchased as scrolls from class guild merchants (classic actually had vendors selling spells from low levels; the port moves the cutoff to 20 per user request).

Sources: https://wiki.project1999.com/Experience , https://wiki.project1999.com/Experience_table , https://wiki.project1999.com/Sortable_Race_Class_Matrix , https://quarm.guide/2024/06/11/Treatise , P99 XP table forum https://www.project1999.com/forums/showthread.php?t=62213 .

## 9. Spells, songs and abilities: auto-grant and vendors

- Auto-grant through level 20 per class (port rule): every spell/song/ability with `Level <= 20` and class match is learned on level-up ("auto" source). From 21 to 50, the class guild spell merchant sells scrolls; buying teaches the spell (source "vendor"), using researched prices (classic vendor prices scale with spell level; a simple formula `5 * level^2` copper-ish is a placeholder, mark it).
- Some classic spells are quest-only or drop-only (e.g. certain high-level spells); keep them in data flagged `Source = Quest/Drop` so vendors do not sell everything blindly.
- Each class needs at minimum its classic 1-20 kit: Cleric heals/buffs/symbols/root/lull/DD undead; Druid heals/buffs/SoW/root/nukes/dots; Shaman buffs/slows/dots/heals; Wizard nukes/root/shield/evac; Magician pets/damage shield/nukes; Enchanter mez/charm/haste/clarity/illusions; Necromancer pets/dots/lifetaps/fear; Paladin heals/buffs/undead nukes; Ranger buffs/SoW/nukes/animal fear; SK lifetaps/dots/pet/fear; Bard songs (above); pure melee get disciplines/abilities later (classic disciplines start at level 20+: e.g. Warrior disciplines? Classic disciplines were added around level 20+; verify exact list before adding).

## 10. Combat hotkeys / UI (classic reference)

- Melee auto-attack toggle (Q on many clients; rebindable), spell gems 1-8, sit/stand (Ctrl+S or X depending client), consider (C), hail (H; user wants H to open dialog with target), inventory (I), map (M in port), quest journal (J in port), character sheet (C in classic? C is consider; the port uses C for character sheet and should document the remap).
- Spell bar, buff window, target bar, pet window, combat messages in chat ("You hit X for Y damage", "X hits YOU for Y"), con colors (green/light blue/blue/white/yellow/red) from the mod's shared API.

## Key corrections / things the code should use

1. Melee is timer-based (delay in 0.1 s), with level/archetype damage caps and a main-hand damage bonus from level 28; use the weighted-d20 model for hit/damage, not a flat random roll.
2. Dual wield, double attack, riposte/parry/dodge, bash/kick/slam and weapon skills each have class/level caps; implement caps per class and use-based skill-ups on eligible (blue+) mobs.
3. Spell schools: Abjuration, Alteration, Conjuration, Divination, Evocation; Channeling, Meditate, Specialization, Research. Fizzle model is approximate; expose it clearly. Instruments: Percussion, Stringed, Brass, Wind, Singing.
4. Classic XP formula `L^3 * C * R * H` with hell levels 30/35/40/45; XP per mob `L^2 * ZEM`; use original-era class penalties or P99 post-removal values as a config. Level cap 50.
5. Bard songs: 3 s cast, cast while moving, no mana, 18 s duration, 6 s pulses, instrument multipliers, twisting/melody. Selo's +20% at 5 to +65% at 50, drums only.
6. Pet classes: Magician (4 elements), Necromancer (skeletons), Shadow Knight (undead line), Enchanter (charm); implement pet commands and approximate pet XP share. Confirm Enchanter animation pets and a few song names before shipping content.
7. Tab targeting: click + smart frontal-cone cycle (Shift+Tab reverse), F8 nearest hostile, `/target`/`/assist`; classic P99 removed NPC cycle and target ring; modern port should use click + smart cycle as requested by the user.
8. Auto-grant abilities through 20, sell 21-50 scrolls at class guild merchants; prices approximate and marked.
