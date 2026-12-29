# Classes and leveling (v1)

Code: `dev.rpgmmo.progression` (server), `dev.rpgmmo.progression.client` (new-character screen),
`dev.rpgmmo.api.progression.PlayerLevel` (read-only API for other systems).

## Decided by Paul
- Single player. Original 14 EverQuest classes, bread-and-butter abilities only, no pets yet.
- New-world screen: class, one EQ racial ability (no races yet), XP pace, 20 stat points.
- Level cap 50. Pace defaults to WoW-like; a Classic (EQ grind) option is on the screen.
- Vanilla XP is replaced. Mobs still drop XP orbs; orbs give RPG XP. The vanilla XP bar shows RPG level and progress.
- Death: EQ2 XP debt (no XP loss; half of XP earned pays the debt) plus corpse runs.
- EQ stats (STR STA AGI DEX WIS INT CHA). WoW-style regen out of combat, no sitting.
- Abilities up to level 10 are automatic; above 10 they are bought from a librarian villager.
- Enchanting and anvils cost emeralds only: no XP levels, no lapis. Mending eating XP orbs is fine.
- Spells have classic EverQuest cast times (`progression/ability/CastTimes.java`, from the Project 1999 wiki).
  Melee skills, disciplines, Lay on Hands, Harm Touch and Feign Death stay instant. Bard songs take 3s and can be sung while moving.

## Selo's Accelerando and run speed (Paul confirmed)
- Selo's: bard level 5, 3s song you can sing while moving, 18s duration, no recast timer. +20% at level 5, +1% per level, +65% at 50.
- Selo's is a percussion song: only a drum multiplies it (EQ), capped at 2.55x total speed. A held vanilla note block is a x1.5 drum.
- Spirit of Wolf: +34% at level 9 rising evenly to +55% at 50. Run-speed buffs don't stack; the strongest applies. Sprint stacks on top. Works everywhere (no indoor rule).

## Bards (EverQuest classic rules; Paul asked 2026-12-18 for an exact match)
- Every song: 3s cast, sing while moving, no mana, no recast, no global cooldown. Taking damage doesn't interrupt a song. A stun does, and so does a creature's bash, or the kick of a warrior from level 55, that lands.
- A song lasts 18s (3 EQ ticks) after it lands. Keep singing it and it pulses every 6s. Start another song and the old one wears off 18s later.
- Twisting: pressing a new song mid-cast switches straight to it (EQ's /stopsong + cast macro in one press).
- Melody (Paul, 2026-12-26) has five slots in the bard's song row above the hotbar (moved there from the character sheet on 2026-12-28, `UI/SongRow.cs`). Bards always see it.
  Click a slot, then a song in the spell book, or drag a song there from the book or a hotbar. Drag between slots to change the order. Right-click clears a slot.
  Songs sung by hand that are in no slot stand beside the slots until they fade.
  Play, the Melody ability or /melody starts the filled slots in order from slot 1. Doing it again, or /stopsong, ends it. So does singing a song by hand.
  Songs without a target in range are skipped. A missed note retries the same song. Slots are in `CharacterSave.Melody`; the rotation itself stops on zoning.
- Songs are toggles (Paul, 2026-12-18): press a song to sing it (it keeps pulsing), press it again to stop. Pressing another song,
  or Melody, turns everything else off. The songs that are on sync to the client (`ProgressionAttachments.SINGING`) for the bar to light up.
- XP debt shows as a red segment on the XP bar (debt / XP for this level), with normal progress drawn over it.
- Song DoTs tick every 6s, first tick on landing; landing again renews without ticking faster; different songs stack.
  Swarm kiting: melody Selo's + Chords of Dissonance (L2, 9-block PBAE) + Denon's Disruptive Discord (L18, 10-block PBAE, -AC),
  later Selo's Chords of Cessation (L48, PBAE + slow). Mobs don't leash, so you run circles while they die.
- Instruments by song type (P99 wiki): percussion (drums), brass (horns), stringed (lutes), wind (flutes), singing (none).
  Vanilla stand-ins: note block = x1.5 drum, goat horn = x1.5 horn. Thornwick drops a drum, horn, lute and flute at x2.0;
  Hollow Choirmaster drops all four at x2.4. Instruments can't be placed.
- Song list: Melody 1, Chant of Battle 1, Chords 2, Selo's 5, Hymn of Restoration 6, Jonthan's Whistling Warsong 7, Anthem de Arms 10,
  Brusco's Boastful Bellow 12, Kelin's Lucid Lullaby 15 (PBAE mez, cap 25), Denon's 18, Largo's Melodic Binding 20,
  Selo's Consonant Chain 23, Crission's Pixie Strike 28 (mez, cap 45), Fufil's 30, Cantana of Soothing 34, Tuyen's Chant of Flame 38,
  McVaxius' Berserker Crescendo 42, Tuyen's Chant of Frost 46, Selo's Chords of Cessation 48, Verses of Victory 50.

## Gut calls made without Paul (2026-12-18 morning, for review)
- Song durations are EQ's 18s with no cooldown, not "about 15s with a short cooldown": the EQ numbers.
- Horns now boost brass songs (Denon's, McVaxius'), not Selo's. Only drums boost Selo's, as in EQ. Flavor text updated.
- Added a lute and a flute to each instrument boss (models: string and bamboo, placeholders).
- Dropped Song of Twilight (a level 53 song, after classic). Kelin's Lucid Lullaby moved from level 10 to 15 and is now PBAE, as in classic.
- Haste is a +% melee damage stand-in (no attack-speed stat yet). Haste songs add up.
- Song DoT damage per tick: Chords 1.0%, Denon's 1.2%, Cessation 1.4% of an even mob's HP, x instrument. With a lute and a horn,
  an even-con train dies in about 2 minutes (EQ's 25-mob swarms took 10-20 minutes).
- Song range: EQ's 30-35 units is about 9-10 blocks.
- Racials: Unshakable is now knockback-only; the new Stoic (Ogre) is immune to stuns from the front (the 180 degrees you face).
  Sure-Footed steps up full blocks like stairs. Nothing stuns players yet; bosses must use `PlayerStun.stun` to respect Stoic.
- XP curve: 8 + 0.8L + 0.105L^2 kills per level.

## Safe Fall (Paul asked 2026-12-18 to match classic EQ)
- Monk L3 max 200, Rogue L12 max 94, Bard L24 max 40 (EQ class skill tables, TAKP caps). Cap at level: 5 x (level+1).
- Skill-up on every fall that hurts: (23 x 0.99^skill + 2)% (EQEmu CheckIncreaseSkill defaults). Short falls count the same.
- GUESS: damage cut 90% x skill / 200 (EQ computes it client-side; no public formula). Stored in ProgressionAttachments.SKILLS.

## Guesses (all marked GUESS in code; tune in play)
- Stats: 75 base in each + EQ-style class bonus + 20 points + 1/level to the class's two main stats.
- Stat effects: STR melee damage, STA HP and HP regen, AGI avoidance, DEX hit and crit, WIS/INT mana pool
  and regen (by class), CHA mez duration and librarian prices. INT also boosts spell damage (combat thread's
  formula; EverQuest doesn't do this, easy to remove).
- HP = 20 + (level-1) x class HP/level + STA x level / 100 + (STA-80)/5. Mana = 20 + (level-1) x class mana/level
  + stat x level / 20 + (stat-80)/5. The (x-80)/5 part (2026-12-18) makes STA/WIS/INT matter from level 1.
- Melee: +8% per level, times a class multiplier (Warrior 1.0, Monk 1.1, casters 0.4).
- XP: even-level kill = 45 + 5 x mob level. Higher mobs +5%/level (cap +50%), lower mobs scale to 0 at the
  grey gap. Normal pace needs about 9 kills at level 1, 66 at 20, 126 at 30, 208 at 40 and 299 at 49
  (about 5,600 kills and 1.25M XP to 50). Steepened 2026-12-18 at Paul's request (hundreds of kills near the cap).
  Fast = half. Classic = 3x plus hell levels at 30/35/40/45.
- Debt: 10% of a level per death (15% Classic), capped at half a level.
- Abilities: damage is a fraction of an even-level mob's HP after AC, so spells stay relevant as mobs scale.
  Cast times marked `est` in CastTimes.java had no readable source page.
- Librarian: sneak + right-click a librarian for a clickable list in chat. Price = ability level / 2.5 emeralds.
- Enchanting/anvil price: 1 emerald per vanilla level of cost (enchanting 1-30, anvil 1-39).
- Corpse: a mannequin wearing your skin, lying where you died. Never decays. Only you can loot it.
- DoTs (2026-12-18, EverQuest rules from the P99 wiki): a debuff on the mob that hits on the mob's own 6s tick
  timer, so the first hit is 0-6s after landing. Spell DoTs are 3 ticks (18s), as before. Recasting refreshes.
  Different DoTs stack. Lines that overwrite (lower rank can't replace higher): Heat/Boil/Ignite Blood,
  Clinging/Engulfing Darkness, Choke/Gasping Embrace (gut call on which spells form lines). No cap on debuff
  slots on mobs (classic NPCs had 15; gut call to skip). The melee poison proc is a 1 tick DoT.
- Pets (2026-12-18, classic EQ per the P99 wiki Pet Guide): spell lists and pet level ranges are EQ's. Gut calls:
  pet HP/damage = an even mob of the pet's level x a kind multiplier (earth 1.45/0.9, water 1.25/1.0, air 1.15/1.3,
  fire 0.9/1.1, animation 0.9/1.1); models: necro/SK skeletons (wither skeletons for the Shadow/Death spells),
  enchanter invisible skeleton with a floating sword, water = drowned, earth = iron golem at 60% size, fire = blaze
  and air = breeze (Paul's picks), shaman = wolf. Pets don't auto-assist (classic): they attack on command and defend
  you. Pet follows and teleports to you past 24 blocks. Pet spell cast 6s (under L12) / 9s, mana 30% of a level's
  pool. Pets leave on logout or your death, give no loot/XP when they die, and your pet's kills count as yours.
  Skipped EQ's "pet did most of the damage = half XP" rule. No druid pet (first one is level 55).
- Combat skills (2026-12-18): caps 5x(level+1) up to the class max (P99 wiki for Offense, Parry, Dual Wield; the
  rest from classic class tables from memory, so check them). Gut calls: skill-up chance as Safe Fall; green/grey
  mobs teach nothing; weapon type by item (sword 1H slash, axe 2H slash, mace 1H blunt, spear/trident piercing,
  stick/staff/shovel/hoe 2H blunt, empty hand to hand); at your cap you hit as before, below it up to 30% more
  misses (weapon) and 20% less damage (Offense); Defense below cap: up to 15% more damage taken; riposte, block,
  parry (front only) and dodge each skill/25 %; Double Attack (skill+level)/500; Dual Wield (skill+level)/400 with a
  weapon in the vanilla off hand (monks: both hands empty); characters made before 0.32.0 start at their caps.
- Casting skills (2026-12-18), gut calls: school per spell in SpellSchools.java (from memory of classic spell
  data); caps 5x(level+1), casters/priests max 235 from level 1, hybrids 200 from level 9, Channeling 200; bard
  instruments Singing 1, Percussion 5, Stringed 8, Brass 11, Wind 14, max 235. Fizzle % = 10 - (skill - 5 x spell
  level)/4 - (prime stat - 75)/20, clamped 1..95, rolled when the cast starts; a fizzle burns half the mana; a bard
  "misses a note" (no cost). Channeling keeps a cast when hit: 0.6 x skill/200. Instrument bonus scaled by
  instrument skill vs cap (no longer, see [bard songs](class-spells.md#bard-songs)). Meditate skipped (no sitting; WoW-style regen). Pre-0.33 characters start at cap.
- Racial: Ultravision, Slam, Regeneration, Sneak, Forage, Unshakable (knockback), Aquatic, Sure-Footed, Stoic.

## Commands
`/rpg` sheet, `/rpg abilities`, `/rpg bar <slot> <ability|clear>`, `/rpg corpse`, `/rpg learn <id>`,
`/rpg admin level <n>`, `/rpg admin reset` (cheats), `/melody <slot> ...`, `/stopsong`.
