# Mob classes and abilities

Every creature has an EverQuest class, stats, resists, mana, stamina, a spell list and special abilities, and uses them in combat.

## Where it comes from

| Source | Used for | Limits |
|---|---|---|
| TAKP database of 2026-11-18 (`takp`) | class, stats, resists, mana, spell lists, special abilities | A later reconstruction aimed at 2002. Rows marked for a later expansion are left out. |
| ProjectEQ export (`peq`) | class of creatures TAKP lacks | A modern database. Mana and spells follow from class and level. |
| Name of the creature (`Inferred`) | anything neither has, such as debug spawns | A guess. Most animals and monsters are warriors in every source. |

None of this is launch data. `MobProfile.Source` says which source a creature has, and `SpellsInferred` is true when no source names a spell list and the usual list of the class stands in. A target report (debug mode) shows both.

`tools/mob-classes/build.cjs` builds `Scripts/Game/Content/MobClasses.json` from the database dump and `docs/research/zone-populations`. Do not edit the JSON by hand.

A row in `types` holds: source id, zones, name, level, highest level, source, class number, spell list (negative when it is the class default), mana, `[STR STA DEX AGI INT WIS CHA]`, `[MR CR DR FR PR]`, `[AC, min hit, max hit, delay]`, special abilities as `number,value,settings` joined by `^`, and faction. The combat numbers are only a reference. The spawn data decides what the game uses.

A creature is found by `NpcDef.NpcTypeId` when the name agrees, then by zone and name with the nearest level, then from its name alone. Greater Faydark keeps ProjectEQ numbers, so names decide there.

## How they fight

The rules follow the TAKP server.

- **Casting.** Every 0.75 to 2 seconds a fighting mob looks at its list. Healing itself comes first, then a friend of its faction, then harm. Pure casters try harm one look in four, knights and rangers 3 in 100. Spells with priority 0 go off whenever they are ready. A mob stands still while it casts, and stuns, fear and bad luck under blows interrupt it.
- **At rest.** With the player within 60 m, casters put up their buffs, heal and call their pets. Only some casters in the source keep pets.
- **Mana.** The listed amount, or (INT or WIS / 2 + 1) x level. It returns slowly in a fight and fast at rest.
- **Stamina.** The player's endurance formula. Kicks, bashes, backstabs and monk strikes cost 10. EverQuest has no such pool for creatures, so this part is the game's own.
- **Class attacks.** Warriors bash and kick, paladins, shadowknights and clerics bash, rangers kick, rogues backstab from behind, and monks use their best strike. Bashes can stun for 2 seconds and interrupt spells. Ogres cannot be stunned from the front. A shadowknight uses Harm Touch once and a paladin Lay on Hands once per life.
- **Every class.** Creatures can attack twice from level 8, and dodge, parry, block or riposte by class.
- **Procs.** Some bites and weapons carry a spell, such as snake poison or ghoul root.
- **Special abilities.** Summoning the player once they have done more than 10% damage (June 1999 patch), enrage, rampage, flurry, triple attack, and immunity to stun, mez, charm, fear, snare, slow, pacify, magic or weapons. Some creatures, such as will-o-wisps, are only hurt by magic weapons, a monk's fists from level 30, or the fists of a monk or bard in magic gloves (`CombatEngine.WeaponIsMagical`). Spells hurt them as usual.
- **Resists.** The player's spells roll against the creature's resist and level. Creature spells roll against the player's resist, with the classic base of 25 (15 for poison and disease).

## Where the game differs

- A frightened player runs. A charmed one loses control and stands still instead of fighting.
- Rain spells land once. Strong knockback moves the player, weak knockback does not. Illusions, levitation and invisibility do nothing yet.
- Bards have no songs, because the source gives them none.
- Creatures do not gate. They only do from the first expansion on.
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

`CAMP_CHECK_MOBCLASS_ONLY=1` with `--self-test` checks the rules without any assets. A zone code in place of the 1 lists the classes of that zone and runs a casting fight in it.
