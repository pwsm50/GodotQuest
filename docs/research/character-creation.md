# Classic EverQuest character creation (research)

Scope: original EverQuest (1999-2001, pre-Kunark/Luclin races and classes), with Project 1999 (P99) as the main public reference because it documents classic-era rules. Existing mod notes in `docs/reference/start-zones.md`, `docs/reference/start_zones.json` and `docs/reference/race-heights.md` already cover canonical starter spots and heights; this file focuses on the creation flow, combos, deities, stats and UI.

## 1. Original creation flow (1999 manual)

The manual lists seven steps, in this order:

1. Pick a race.
2. Pick an occupation (class).
3. Allocate ability points.
4. Pick a facial appearance.
5. Pick a name.
6. Choose a deity (religion).
7. Pick a starting city (where the game allows a choice; later clients pick this automatically from race/class/deity).

Then click **Enter World**. Characters are created from a character-select screen with eight character slots; the creation screen shows the 3D model and the options for the steps, and the finished character returns to the slot list before entering the world.

Sources:
- EverQuest manual (character creation steps, PDF): https://projectreturnhome.americommerce.com/books/eq_manual.pdf
- EverQuest Trilogy manual (same steps): https://www.mocagh.org/miscgame/everquesttrilogy-manual.pdf
- Allakhazam character creation overview: https://everquest.allakhazam.com/Creation.htm

P99/classic-era clients add gender before/with race and show face options in the creation screen (one player report places face choices in the top-left under Set Name): https://www.project1999.com/forums/showthread.php?t=171888

## 2. Screen layout and look

User requirement for this port: **3D doll on the left, all option selectors on the right**.

Classic references:
- 4gamer's Japanese EQ guide has a screenshot of the character creation screen showing a race/class picker and model: https://www.4gamer.net/specials/eq1guide/01/index2.shtml (image: https://www.4gamer.net/specials/eq1guide/01/eqgame17-40-23-90.jpg)
- P99 race page example with classic model and stat table (Human): https://wiki.project1999.com/Human and image https://wiki.project1999.com/File:NakedHUM.jpg
- EverQuest Wiki classic Wood Elf model image: https://static.wikia.nocookie.net/everquest/images/8/89/1243776-race_woodelf2_super.jpg
- EverQuest Wiki character creation overview: https://everquest.fandom.com/wiki/Character_Creation

Classic UI look for the port: dark stone/parchment panels, thin gold or brass borders, small serif/condensed capitals, gold headings, pale cream body text, colored stat numbers (green for increases, red for decreases), and a slowly rotating 3D model lit on a neutral backdrop. Original creation had no body sliders: only race, gender, face texture, class, deity, name and stat points. Eight face textures per gender is the common classic count (see section 9).

Suggested right-side order for the port: Name -> Gender -> Race -> Class (filtered by race) -> Face -> Deity (filtered by race/class) -> Attributes (20 points for this project) -> starting city / guild hall preview -> Create Character. Left side: rotating 3D preview + starting city and guild hall label.

## 3. The 12 classic playable races

Iksar (Kunark) is intentionally excluded from the classic 12. Base stats are from P99's race table (all seven stats start from these values before class adjustments and bonus points). Height uses the mod's approved character rule: **0.36 m per EQ foot** (`docs/reference/race-heights.md`).

| Race | Key | STR | STA | AGI | DEX | WIS | INT | CHA | XP modifier | Height (ft / m) | Starting city (zone) | Notes |
|---|---|---:|---:|---:|---:|---:|---:|---:|---|---|---|---|
| Human | HUM | 75 | 75 | 75 | 75 | 75 | 75 | 75 | 0% | 6.0 / 2.16 | Freeport, Qeynos | Most class choices, no racials |
| Barbarian | BAR | 103 | 95 | 82 | 70 | 70 | 60 | 55 | -5% | 7.0 / 2.52 | Halas (`halas`) | Slam, +10 cold resist, large |
| Erudite | ERU | 60 | 70 | 70 | 70 | 83 | 107 | 70 | 0% | 6.0 / 2.16 | Erudin (`erudnext` / `erudnint`), Paineel (`paineel`) | +5 magic, -5 disease resist |
| Wood Elf | ELF (extractor model `elm`/`elf`) | 65 | 65 | 95 | 80 | 80 | 75 | 75 | 0% | 5.0 / 1.80 | Kelethin, Greater Faydark (`gfaydark`) | Hide, forage, infravision |
| High Elf | HIE | 55 | 65 | 85 | 70 | 95 | 92 | 80 | 0% | 6.0 / 2.16 | Felwithe (`felwithea` / `felwitheb`) | Infravision |
| Dark Elf | DEF | 60 | 65 | 90 | 75 | 83 | 99 | 60 | 0% | 5.0 / 1.80 | Neriak (`neriakb` / `neriakc`) | Hide, ultravision |
| Half-Elf | HEF | 70 | 70 | 90 | 85 | 60 | 75 | 75 | 0% | 5.5 / 1.98 | Freeport, Qeynos, Surefall Glade (`qrg`), Kelethin, Felwithe | Infravision |
| Dwarf | DWF | 90 | 90 | 70 | 90 | 83 | 60 | 45 | 0% | 4.0 / 1.44 | Kaladim (`kaladima` / `kaladimb`) | Barrel roll, infravision, +5 magic/+5 poison |
| Troll | TRL | 108 | 109 | 83 | 75 | 60 | 52 | 40 | -20% | 8.0 / 2.88 | Grobb (`grobb`) | Slam, HP regen, infravision, -20 fire |
| Ogre | OGR | 130 | 122 | 70 | 70 | 67 | 60 | 37 | -15% | 9.0 / 3.24 | Oggok (`oggok`) | Slam, frontal stun immunity, infravision |
| Halfling | HFL | 70 | 75 | 95 | 90 | 80 | 67 | 50 | +5% | 3.5 / 1.26 | Rivervale (`rivervale`) | Hide, sneak, infravision, +5 disease/+5 poison |
| Gnome | GNM | 60 | 70 | 85 | 85 | 67 | 98 | 60 | 0% | 3.0 / 1.08 | Ak'Anon (`akanon`) | Tinkering, infravision |

Sources: P99 Character Races (base stats, racials, XP modifiers, starting cities): https://wiki.project1999.com/Character_Races ; P99 Choosing a Race (XP table, armor sizes, religion): https://wiki.project1999.com/Choosing_a_Race ; start-zone mapping from `docs/reference/start-zones.md` (PEQ public `start_zones` dump).

Armor sizes (classic): small = Dwarf, Gnome, Halfling; small/medium = High Elf, Wood Elf; medium = Erudite, Human; medium/large = Barbarian; large = Ogre, Troll. Barbarian, Dwarf, Half-Elf, Ogre, Troll, Wood Elf and Halfling cannot wear robes in classic.

## 4. The 14 classic classes

Class starting stats = racial base stats + class adjustments (the "Starting Stats" tables on each P99 race page). The "Bonus" column on those tables is **not** a class stat adjustment: it is the number of bonus points that class can spend at creation.

| Class | Role | Armor | Mana stat | Classic creation bonus points | Typical weapons / notes |
|---|---|---|---|---:|---|
| Warrior | Tank / melee | Plate (large/small races vary) | none | 25 | All melee weapons, taunt, kick, bash/slam; no spells |
| Cleric | Priest | Plate | WIS | 30 | 1H/2H blunt; heals, buffs, symbol, resurrect at 20+ |
| Paladin | Hybrid tank | Plate | WIS | 20 | 1H/2H slash/blunt; heals + holy magic; Lay on Hands |
| Ranger | Hybrid melee | Chain | WIS | 20 | Slash/blunt, bows; nature magic, tracking, dual wield |
| Shadow Knight | Hybrid tank | Plate | INT | 20 | Slash/blunt; necro-style spells, Harm Touch, pet at 9 |
| Druid | Priest | Leather | WIS | 30 | Scimitar/blunt; heals, damage, Spirit of Wolf, ports |
| Monk | Melee | Leather (no weapons needed) | none | 20 | Hand to Hand, dual wield, feign death, mend, safe fall |
| Bard | Melee / songs | Plate / chain (e.g. Imbrued Platemail) | INT (mana pool) | 25 | All weapon types; songs, instruments, charm, mez |
| Rogue | Melee | Chain/leather | none | 30 | Piercing, backstab, pick lock, sneak/hide, poisons |
| Shaman | Priest | Leather / chain (e.g. Vermiculated) | WIS | 30 | Blunt; buffs, slows, poison/disease, cannibalize, pet later (not classic) |
| Necromancer | Caster | Cloth | INT | 30 | Dagger/staff; DoTs, lifetaps, fear, undead pet |
| Wizard | Caster | Cloth | INT | 30 | Staff/dagger; direct damage, root, ports, evac |
| Magician | Caster | Cloth | INT | 30 | Staff/dagger; summoned elemental pets, damage shields |
| Enchanter | Caster | Cloth | INT | 30 | Staff/dagger; mez, charm, haste, clarity, illusions |

Sources: P99 class pages (for example Wizard starting stats and casting/combat skill tables: https://wiki.project1999.com/Wizard , Shadow Knight: https://wiki.project1999.com/Shadow_Knight ); class tables on P99 race pages (for example https://wiki.project1999.com/Ogre , https://wiki.project1999.com/Troll , https://wiki.project1999.com/Halfling ). Bonus points confirmed by P99 race/class starting-stat tables: 30 for pure classes, 25 for Bard/Warrior, 20 for Paladin/Ranger/Shadow Knight/Monk.

## 5. Valid classic race/class combos

P99 deliberately excludes later combos (their project page calls out halfling rangers/paladins and gnome shadow knights/paladins as non-classic). Use this table:

| Race | Playable classes |
|---|---|
| Human | Bard, Cleric, Druid, Enchanter, Magician, Monk, Necromancer, Paladin, Ranger, Rogue, Shadow Knight, Warrior, Wizard (all except Shaman) |
| Barbarian | Rogue, Shaman, Warrior |
| Erudite | Cleric, Enchanter, Magician, Necromancer, Paladin, Shadow Knight, Wizard |
| Wood Elf | Bard, Druid, Ranger, Rogue, Warrior |
| High Elf | Cleric, Enchanter, Magician, Paladin, Wizard |
| Dark Elf | Cleric, Enchanter, Magician, Necromancer, Rogue, Shadow Knight, Warrior, Wizard |
| Half-Elf | Bard, Druid, Paladin, Ranger, Rogue, Warrior |
| Dwarf | Cleric, Paladin, Rogue, Warrior |
| Troll | Shadow Knight, Shaman, Warrior |
| Ogre | Shadow Knight, Shaman, Warrior |
| Halfling | Cleric, Druid, Rogue, Warrior |
| Gnome | Cleric, Enchanter, Magician, Necromancer, Rogue, Warrior, Wizard |

Sources: https://wiki.project1999.com/Character_Races and https://wiki.project1999.com/Project_1999 (classic combo note).

## 6. Deities (religion)

Every character picks a deity from the list allowed for their race/class; some classes have only one option (Barbarian Shaman = The Tribunal; High Elf Cleric/Paladin = Tunare; Dark Elf Cleric/SK/Necromancer = Innoruuk; Dwarf Cleric/Paladin = Brell; Halfling Cleric = Bristlebane; Gnome Necromancer = Bertoxxulous; Erudite Necromancer/SK = Cazic-Thule; Ogre Shaman = Rallos Zek). Agnostic is common for neutral classes. Deity affects faction and some quests/items; it does not change base stats.

Per-race/class options from the P99 Sortable Race Class Matrix (snapshot; verify against the live page before final data lock):

| Race | Class -> allowed deities (summary) |
|---|---|
| Human | Cleric: Bertoxxulous, Erollisi Marr, Innoruuk, Karana, Mithaniel Marr, Rodcet Nife. Paladin: Erollisi Marr, Karana, Mithaniel Marr, Rodcet Nife. Ranger/Druid: Karana, Tunare. Necromancer/Shadow Knight: Bertoxxulous, Innoruuk. Monk: Agnostic, Quellious. Bard/Rogue/Warrior/Wizard/Enchanter/Magician: broad list incl. Agnostic (Bard also Veeshan; Wizard also Solusek Ro) |
| Barbarian | Rogue: Agnostic, Bristlebane, The Tribunal. Shaman: The Tribunal only. Warrior: Agnostic, Rallos Zek, The Tribunal |
| Erudite | Cleric: Cazic-Thule, Prexus, Quellious. Paladin: Prexus, Quellious. Necromancer/SK: Cazic-Thule. Enchanter/Magician: Agnostic, Prexus, Quellious. Wizard: Agnostic, Prexus, Quellious, Solusek Ro |
| Wood Elf | Bard: broad list incl. Agnostic, Tunare, Veeshan. Druid/Ranger: Tunare only. Rogue: Agnostic, Bristlebane, Karana, Tunare. Warrior: Agnostic, Karana, Rallos Zek, Tunare |
| High Elf | Cleric/Paladin: Tunare only. Enchanter/Magician: Agnostic, Erollisi Marr, Karana, Mithaniel Marr, Tunare. Wizard: same + Solusek Ro |
| Dark Elf | Cleric/Necromancer/SK: Innoruuk only. Rogue: Agnostic, Bristlebane, Innoruuk. Warrior: Agnostic, Innoruuk, Rallos Zek. Enchanter/Magician: Agnostic, Innoruuk. Wizard: Agnostic, Innoruuk, Solusek Ro |
| Half-Elf | Bard: very broad incl. Agnostic, Veeshan. Druid/Ranger: Karana, Tunare. Paladin: Erollisi Marr, Karana, Mithaniel Marr, Rodcet Nife, Tunare. Rogue/Warrior: broad good/neutral + Agnostic |
| Dwarf | Cleric/Paladin: Brell Serilis only. Rogue: Agnostic, Brell Serilis, Bristlebane. Warrior: Agnostic, Brell Serilis |
| Troll | SK/Shaman: Cazic-Thule, Innoruuk. Warrior: Agnostic, Cazic-Thule, Innoruuk, Rallos Zek |
| Ogre | SK: Cazic-Thule, Rallos Zek. Shaman: Rallos Zek only. Warrior: Agnostic, Cazic-Thule, Rallos Zek |
| Halfling | Cleric: Bristlebane only. Druid: Karana only. Rogue: Agnostic, Brell Serilis, Bristlebane. Warrior: Agnostic, Brell, Rallos Zek |
| Gnome | Cleric: Bertoxxulous, Brell, Bristlebane. Enchanter/Magician: Agnostic, Bertoxxulous, Brell. Necromancer: Bertoxxulous only. Rogue: Agnostic, Bertoxxulous, Brell, Bristlebane. Warrior: Agnostic, Bertoxxulous, Brell, Rallos Zek. Wizard: Agnostic, Bertoxxulous, Brell, Solusek Ro |

Source: https://wiki.project1999.com/Sortable_Race_Class_Matrix and https://wiki.project1999.com/Deities . Deity tables are easy to get slightly wrong; the matrix is the best single public snapshot found. Note: P99's own matrix may contain small errors or omit some classic options.

## 7. Attributes and what they do

| Stat | Code | Effects in classic EQ |
|---|---|---|
| Strength | STR | Attack power / melee and bow damage, carry weight, endurance; hard cap 255 |
| Stamina | STA | Hit points (scales with class and level; biggest for tanks), endurance, breath; hard cap 255 |
| Agility | AGI | Avoidance AC and defense/parry/dodge skill-up; below 75 gives a large AC penalty and run speed can drop; hard cap 255 |
| Dexterity | DEX | Weapon skill-up rate, procs, rogue skills, bow crits; bard missed-note rate; hard cap 255 |
| Wisdom | WIS | Mana and spell-skill learning for Cleric, Paladin, Druid, Shaman, Ranger; soft cap 200, hard cap 255 |
| Intelligence | INT | Mana and spell-skill learning for Wizard, Magician, Enchanter, Necromancer, Shadow Knight, Bard; soft cap 200, hard cap 255 |
| Charisma | CHA | Charm success (Enchanter/Bard), merchant prices, lull/blur checks; soft cap 200, hard cap 255 |

Sources: https://wiki.project1999.com/Statistics and https://wiki.project1999.com/Game_Mechanics .

Class adjustments (from P99 race pages; add these to the racial base):
- Pure melee/tank classes get STR/STA/AGI/DEX boosts; for example Human Warrior = 85 STR, 85 STA, 80 AGI, 75 DEX (+10/+10/+5). Ogre Warrior = 140/132/75/70 (STR +10, STA +10, AGI +5).
- Priests get +WIS and some STA; for example Human Cleric = 80/80/75/75/85/75/75 (STR +5, STA +5, WIS +10) and Ogre Shaman = 130/127/70/70/77/60/42 (STA +5, WIS +10, CHA +5).
- Arcane casters get +INT, often +STA or +CHA; for example Human Wizard = 75/85/75/75/75/85/75 (STA +10, INT +10); Dark Elf Wizard = 60/75/90/75/83/109/60 (STA +10, INT +10); Ogre Shadow Knight = 140/127/70/70/67/70/42 (STR +10, STA +5, INT +10, CHA +5).
- Hybrids (Paladin, Ranger, Shadow Knight, Bard) get broad small bonuses, which is why classic gives them only 20 (or 25 for Bard) creation points.
- Rogue: Human 75/75/85/85/75/75/75 (+10 AGI, +10 DEX); Monk: Human 80/80/85/85/75/75/75 (+5 STR, +5 STA, +10 AGI, +10 DEX).

Implementation note: the lead's `ClassicCharacterData` has per-race base stats and per-class adjustments. Check the full P99 starting stat tables on each race page if exact values matter for a given combo; do not assume 75 base for non-humans.

## 8. Derived stats (classic-style formulas)

- **Mana**: WIS classes = Cleric, Druid, Shaman, Paladin, Ranger; INT classes = Wizard, Magician, Enchanter, Necromancer, Shadow Knight, Bard. P99 Statistics gives a per-point formula (`((80 * LEVEL) / 425) * stat` at/below 200, half rate above 200); a common simpler approximation is `((stat / 5) + 2) * level`. Both are approximations and rounding differs. Pure melee (Warrior, Rogue, Monk) have no mana pool.
- **HP**: base class/level HP plus STA conversion. P99 level-50 conversion: Warrior 4.5 HP/STA; Paladin/SK 3.8; Ranger 3.3; Bard/Monk/Rogue 3.0; Cleric/Druid/Shaman 2.5; Enchanter/Magician/Necromancer/Wizard 2.0. Conversions scale with level (level-60 values are roughly 33% higher). There is no single clean public classic formula; use class base + level curve + STA scaling and document it as an approximation. Troll/Iksar regenerate faster (Troll 2 HP standing / 4 sitting per tick at levels 1-19, 2/6 at 20-49, 2/8 at 50; normal races 1/2, 1/3, 1/4).
- **Endurance**: comes from STR/STA/level and is used for jumping and disciplines; no simple public classic formula. Treat as a derived bar; note approximation.
- **AC**: split into mitigation AC (worn AC + Defense skill + buffs) and avoidance AC (Defense + AGI). Soft cap raw/worn AC ≈ `level * 6 + 25` for levels up to 50. AGI below 75 causes a large AC penalty.
- **ATK**: weapon skills determine hit chance; Offense increases damage multiplier; STR adds to ATK (`((2 * STR) - 150) / 3`, ignored at or below 75 STR); worn/spell +ATK adds directly.
- **Run speed**: base run speed in this port is 5.6 m/s (project design). In classic EQ, run speed is slowed by weight over STR and by low AGI, and boosted by Selo's/Spirit of Wolf/JBoots with strongest-wins stacking for run buffs. No exact classic m/s conversion is public; keep the port's 5.6 m/s and apply percentage modifiers.

Sources: https://wiki.project1999.com/Statistics , https://wiki.project1999.com/Game_Mechanics , https://wiki.project1999.com/Character_Races (Troll regen table), P99 forums mana formula discussion: https://www.project1999.com/forums/showthread.php?t=337445 .

## 9. Bonus attribute points, faces, names, gender

- **Classic bonus points**: 30 for Cleric, Druid, Enchanter, Magician, Necromancer, Rogue, Shaman, Wizard; 25 for Bard and Warrior; 20 for Paladin, Ranger, Shadow Knight, Monk. A common rule is at most +25 in one stat. Sources: P99 race pages starting-stat "Bonus" column; https://talking-time.net/index.php?threads/absolutely-your-grandfathers-mmo-lets-play-classic-everquest.928/ (30 points, 25 max in one stat example).
- **User's requested 20 points**: the user explicitly asked for "2 skill points into attributes". That is a project decision, not classic EQ. Implement it as a configurable constant (2 in the UI) and keep the classic per-class values in data so it can be switched later. Validation: exact total spent, non-negative, integer, no stat above base+bonus.
- **Gender**: male/female only in classic; no body sliders or height/weight choice.
- **Faces**: classic-era models use face texture choices; 8 faces per gender is the common count (Shendare's client inventory lists Faces 00-07; a player account says "one of 8 faces per gender"). Some later/updated model options list 6; use 8 and note the uncertainty. Head/hair/beard textures existed in the client files, but creation UI mainly exposed face selection. Source: http://www.shendare.com/EQ/Emu/EQRI/RoF2_EQZones.htm and the talking-time account above.
- **Names**: letters only, no spaces; classic server rules commonly required roughly 4-15 characters, first letter capital, unique, and not offensive. Validate length 4-15, ASCII letters, starts with a letter. Name uniqueness cannot be checked offline in single-player; reject reserved/generic NPC names if desired.
- **Stat hard caps**: all primary stats cap at 255; WIS/INT/CHA soft cap around 200. Bonus points could push a stat above 100 at creation.

## 10. Starting city and guild hall

`docs/reference/start-zones.md` and `start_zones.json` contain canonical ProjectEQ starts for all race/class pairs, including legacy generic fallbacks for non-classic combos. For this port only the valid combos in section 5 should be offered, so every combo has a real classic start.

Examples:
- Wood Elf any class -> Greater Faydark (`gfaydark`), Kelethin. Kelethin has five class guilds: Bards' Guild (Songweavers), Druid Guild (Soldiers of Tunare), Ranger Guild (Faydark's Champions), Rogue Guild (Scouts of Tunare), Warrior guild (Emerald Warriors; exact location/guildmaster not verified yet). Public location notes for the first four: Bard entrance around `-210, 222, 77`; Druid `-595, 224, 77`; Ranger `-377, 445, 117`; Rogue `-476, -236, 161` (EQ loc order X, Y, Z). Guildmasters named on that page include Sylia Windlehands (Bard), Heartwood Master (Druid), Maesyn Trueshot (Ranger), Tylfon (Rogue); spell vendors include Beleth Streamfoot, Horth Evergreen, Cerila Windrider. Source: https://fvproject.com/index.php?mobileaction=toggle_view_desktop&title=The_Greater_Faydark and https://wiki.project1999.com/Kelethin
- Human Cleric/Paladin -> North Freeport (Hall of Truth); Human Warrior/Bard -> West/North Freeport; Human Shadow Knight/Rogue/Necromancer -> East Freeport; Human Wizard/Magician/Enchanter -> West Freeport; Human Monk -> North Qeynos; Human Ranger/Druid -> Surefall Glade (`qrg`).
- High Elf Cleric/Paladin -> Felwithe (`felwithea`); High Elf casters -> Felwithe (`felwitheb`).
- Dark Elf -> Neriak (`neriakb` for Warrior/Wizard/Magician/Enchanter; `neriakc` for Cleric/SK/Rogue/Necromancer).
- Dwarf -> Kaladim (`kaladima` Warrior; `kaladimb` Cleric/Paladin/Rogue).
- Troll/Ogre -> Grobb/Oggok; Halfling -> Rivervale; Gnome -> Ak'Anon; Barbarian -> Halas; Erudite good/neutral -> Erudin (`erudnext`/`erudnint`), evil -> Paineel (`paineel`).

The mod's start data uses EQ `/loc` coordinates (X, Y, Z; heading in 512-per-turn units). The Godot port's zone glTF world has its own origin, so raw EQ loc must be mapped through the zone's region transform (or placeholder offsets near the zone focus until that mapping exists). The research notes in `eq-test-space.md` say the mod's `eqToWorld` uses `_regions.json` `toScene` matrix.

## Key corrections / things the code should use

1. Restrict race/class to the classic table above; do NOT use the generic all-pairs fallback from `start-zones.md` for unsupported combos.
2. Base stats are racial (not 75 for everyone); add class adjustments from P99 race pages. Human is the only 75-across race.
3. Classic bonus points are 20/25/30 by class, not 2. The user asked for 20 points; use `BonusAttributePoints = 20` as the requested project override (none pre-spent) and store the classic values separately.
4. Deities are race/class filtered; some combos have exactly one choice (Shaman, Dwarven Cleric/Paladin, High Elf Cleric/Paladin, etc.).
5. Starting zone and guild hall should be resolved from race+class (valid combos only), with Kelethin's five guilds shown for Wood Elves. Raw EQ loc needs world mapping before spawning at exact guild doors.
6. Creation layout: rotating 3D doll left, scrollable option column right, classic dark/gold styling, 10 face choices, 2 gender choices, validated name and stat spend, then create -> enter world.
