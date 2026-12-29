# Mob classes and abilities

Every creature has an EverQuest class, stats, resists, mana, stamina, a spell list and special abilities, and uses them in combat.

## Where it comes from

| Source | Used for | Limits |
|---|---|---|
| TAKP database of 2026-11-18 (`takp`) | class, stats, resists, mana, spell lists, special abilities | A later reconstruction aimed at 2002. Rows marked for a later expansion are left out. |
| ProjectEQ export (`peq`) | class of creatures TAKP lacks | A modern database. Mana and spells follow from class and level. |
| Client spell file of 14 March 2000 | which spells exist, mana, casting time, range | From the days just before the first expansion. |
| Zone captures of November 1999 to January 2000 | which creatures call pets, and so that they are magicians, necromancers, enchanters or shamans | Only creatures seen with a pet. |
| Name of the creature (`Inferred`) | anything neither has, such as debug spawns | A guess. Most animals and monsters are warriors in every source. |

The classes themselves are from the later databases. The captures name no classes, but every pet seen fits the class its owner has here. Two had to change: Cynthia (Rathe Mountains) is an enchanter and the loathling lich a necromancer.

The game shows the state of March 2000, so:

- Spells that no class could learn by level 50 are out. Creatures above that level keep the best earlier ones.
- Spells that only creatures cast stay, even the few that the March 2000 file does not have. Those belong to later versions of raid creatures and Cazic-Thule.
- Rampage and flurry are out. The patch of 8 December 2000 brought them. The engine knows them, the data does not use them.
- 27 creatures call the pet they were seen with, which the later database lacks.
- The [later zones](later-zones.md) keep the higher levels, rampage and flurry of their time.
- Beastlords came with Luclin. The 30 of them have the spells of that time, also those who stand in older cities such as Halas and Grobb.

`docs/research/zone-populations/npc-levels-2000-01.json` has the levels and hit points from the same captures.

`MobProfile.Source` says which source a creature has, and `SpellsInferred` is true when no source names a spell list and the usual list of the class stands in. A target report (debug mode) shows both.

All creatures of the zone files are covered up to Planes of Power, and so are those that events, quests and spells bring. `CAMP_CHECK_MOBCLASS_ONLY=1` lists the ones whose class is a guess. On 29 December 2026 these were 39 of 15,351: 10 unseen, nameless helpers of events, and 29 hand-written creatures, 7 in Greater Faydark and 22 animals, skeletons and clockworks in the starting cities. They count as warriors, as such creatures do in the source.

In the later zones 76 creatures have a name that suggests another class, such as a grimling high priest, but the source makes them warriors. Project Quarm's database says the same. They stay as they are.

`tools/mob-classes/build.cjs` (with `spells-2000-03-14.json` and `pet-owners-2000-01.json` beside it) builds `Scripts/Game/Content/MobClasses.json` from the database dump and `docs/research/zone-populations`. Do not edit the JSON by hand.

The beastlords were put in without the dump, by `tools/mob-classes/beastlords.cjs`, from what the repository holds of it. Two things are inferred until `build.cjs` runs again: their default spell list is the listed one for beastlords with a pet, without the pets, and the stats and resists of warders are those of the summoned pet nearest in level.

A row in `types` holds: source id, zones, name, level, highest level, source, class number, spell list (negative when it is the class default), mana, `[STR STA DEX AGI INT WIS CHA]`, `[MR CR DR FR PR]`, `[AC, min hit, max hit, delay]`, special abilities as `number,value,settings` joined by `^`, and faction. The combat numbers are only a reference. The spawn data decides what the game uses.

A creature is found by `NpcDef.NpcTypeId` when the name agrees, then by zone and name with the nearest level, then from its name alone. Greater Faydark keeps ProjectEQ numbers, so names decide there.

## How they fight

The rules follow the TAKP server.

- **Casting.** Every 0.75 to 2 seconds a fighting mob looks at its list. Healing itself comes first, then a friend of its faction, then harm. Pure casters try harm one look in four, knights, rangers and beastlords 3 in 100. Spells with priority 0 go off whenever they are ready. A mob stands still while it casts, and stuns, fear and bad luck under blows interrupt it.
- **At rest.** With the player within 60 m, casters put up their buffs, heal and call their pets. Only some casters in the source keep pets.
- **Healing.** A creature that fights nobody gets 5% of its health back every 6 seconds, so it is whole again after two minutes, also while you are in another zone. The [wiki of Project 1999](https://wiki.project1999.com/NPC) says that creatures recover much faster out of a fight, but no source gives the speed, so the 5% are an estimate. Once whole, it has forgotten who hurt it: earlier damage gives no right to the kill.
- **Gating.** Once the host has opened Kunark, a caster that knows Gate casts it at 20% of its health, even while it runs. It takes 5 seconds and can be interrupted. The creature then stands at its post with [25% more health](https://wiki.project1999.com/Mechanics), still hates you, and comes back with friends who are near. It does not gate within 30 m of its post. EverQuest had such a distance, but 30 m is a guess, and so is that it keeps its hate. Bosses and pets do not gate.
- **Invisibility.** Creatures that have the spell, such as some air elementals, spies and vampires, vanish while they rest. Only who sees the invisible can see, click or target them. They appear with their first blow, their first harmful spell, or a wound. Tracking still finds them.
- **Area spells** hit every player, test player and pet in reach, not only the one the creature fights. A wall protects against them, except for the few spells that EverQuest lets through walls (`ignoresWalls`). Being hit does not make a player part of the fight, but test players join it.
- **Rains.** Thirty spells, such as Rain of Lava, Avalanche and Tears of Saryrn, strike the spot where the target stood three times, 2.5 seconds apart. Whoever walks away escapes the rest, and the rain ends with its caster.
- **Mana.** The listed amount, or (INT or WIS / 2 + 1) x level. It returns slowly in a fight and fast at rest.
- **Stamina.** The player's endurance formula. Kicks, bashes, backstabs and monk strikes cost 10. EverQuest has no such pool for creatures, so this part is the game's own.
- **Class attacks.** Warriors bash and kick, paladins, shadowknights and clerics bash, rangers and beastlords kick, rogues backstab from behind, and monks use their best strike. Bashes can stun for 2 seconds and interrupt spells. Ogres cannot be stunned from the front. A shadowknight uses Harm Touch once and a paladin Lay on Hands once per life.
- **Beastlords** strike with both fists from level 17, block from 25 and riposte from 40, the levels at which players learn it. Three of them call a warder, because only their spell lists have one: Rontar O`Karn, Gesha Mraal and Captain Alim. It is a tiger for the Vah Shir, an alligator for trolls, a bear for ogres and a wolf for the rest.
- **Every class.** Creatures can attack twice from level 8, and dodge, parry, block or riposte by class.
- **Procs.** Some bites and weapons carry a spell, such as snake poison or ghoul root.
- **Bane only.** Emperor Ssraeshza, Lord Inquisitor Seru, Valdanov Zevfeer and a few more feel only a weapon in the hand that strikes, or a bow, that is [made against their kind](item-catalog.md#rules). Other blows, kicks and fists have no effect. A pet needs such a weapon in its hand too. Spells work as on anyone else.
- **Special abilities.** Summoning the player once they have done more than 10% damage (June 1999 patch), enrage, triple attack, and immunity to stun, mez, charm, fear, snare, slow, pacify, magic or weapons. Some creatures, such as will-o-wisps, are only hurt by magic weapons, a monk's fists from level 30, or the fists of a monk or bard in magic gloves (`CombatEngine.WeaponIsMagical`). Spells hurt them as usual.
- **More special abilities**, mostly on bosses of the later zones: no spell lands from farther than the creature's own reach, taunt does nothing, slowing quickens it, it fights with a warrior's skills, it always runs or runs at a set share of its health, or it turns to whoever stands nearest.
- **Words.** 6,968 creatures have lines for their arrival, a fight, its end, their death, a slain player or a hail (`CreatureWords.json`, from the emulator's `npc_emotes`). On a server everyone nearby reads them.
- **Resists.** The player's spells roll against the creature's resist and level. Creature spells roll against the player's resist, with the classic base of 25 (15 for poison and disease).

## Where the game differs

- A frightened player runs. A charmed one loses control and stands still instead of fighting.
- Strong knockback moves the player, weak knockback does not. Creatures do not use illusions or levitation, because no spell list in the source has them.
- Bards have no songs, as in EverQuest: its bard creatures [never sang](https://wiki.project1999.com/NPC) and fought like weak warriors. The source has none for them in any expansion.
- Seven creatures should see through Feign Death, and two should shoot from afar. They do not.
- Free spells without a pause of their own wait at least 6 seconds.

## For scripted fights

```csharp
MobSpell roar = MobClassDatabase.Spell("Dragon Roar")!;
engine.MobBeginCast(mob, roar);   // casting time, mana, interruption
engine.MobCastNow(mob, roar);     // at once
engine.ApplyToMob(mob, buff, mob.Level);
mob.CastsFromList = false;        // the script picks every spell
mob.Profile = mob.Profile with { Specials = ... };
```

Events: `MobCastStarted`, `MobCastFinished` (with whether it landed), `MobCastInterrupted`, `PlayerSummoned`, `MobPetSummoned`, `MobSpecialAttack`.

Raid bosses have their own rules on top: see [raid bosses](raid-bosses.md).

## Checks

`CAMP_CHECK_MOBCLASS_ONLY=1` with `--self-test` checks the rules without any assets. A zone code in place of the 1 lists the classes of that zone and runs a casting fight in it. `CAMP_CHECK_ONLINE_ONLY=rest` has a creature hide, gate, call a warder and heal on a server.
