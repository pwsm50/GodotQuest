# Class spells

All twelve classes that cast have their spells and songs up to level 65, each with [the expansion](expansions.md) it came with. Warriors, monks and rogues had none.

## Source

- The spells come from the game client's own spell file of 14 March 2000, from the Kunark disc ([eq-archives](https://github.com/dbsanfte/eq-archives)). It gives names, levels, mana, cast times, durations and strengths as they were just before Kunark.
- **Later source:** a TAKP database dump of 2026-11-18 fills what the client file leaves to the server: how well a spell cuts through resistance, some upper limits, icon numbers, the level, health and damage of pets, and whether four spells are helpful. Every spell of the client file has the same number and name there.
- What a class got from Kunark on comes from the TAKP dump as a whole. The client's spell files of 2000 and 2001 say when: `tools/spell-eras.cjs`.
- `tools/import-class-spells.cjs` writes `Scripts/Game/Content/ClassSpells.json`. Change the tool, not the file. Its first lines say how to run it.

| Class | Spells | Class | Spells |
| --- | --- | --- | --- |
| Bard | 111 | Necromancer | 207 |
| Beastlord | 126 | Paladin | 104 |
| Cleric | 207 | Ranger | 110 |
| Druid | 217 | Shadow Knight | 116 |
| Enchanter | 262 | Shaman | 230 |
| Magician | 243 | Wizard | 192 |

Gate, rings, circles and portals are not in these numbers. They come from the [zone lines](zone-lines.md#travel-spells).

## What became of the older spells

- All spells and songs with invented numbers are gone, also those up to level 20. EverQuest's own took their place, at their real levels, or nothing where the class had no such spell, such as the druid's Superior Healing.
- Only the spells that raise a faction's favor are still written by hand, in `Abilities.cs`.
- A character who learned a spell that moved to a later level keeps it, and can cast it again at its real level. Hotbars skip spells that no longer exist.

## Rules

- Spells up to level 20 come with the level, later ones from scrolls. See [spells and scrolls](skill-training.md#spells-and-scrolls).
- Damage and healing grow with the caster's level by the spell's own formula, up to its limit. The spell window shows the range from the level where the spell is learned to the highest level of its expansion.
- **Stacking** goes slot by slot, as in EverQuest. If two helpful spells change the same thing in the same slot, the stronger one stays, and a weaker one "did not take hold". The same holds for slows and lost resistance on a mob. Harmful spells that wound over time all work side by side. Of all haste from spells and songs only the best counts, plus the best worn haste. Songs such as Warsong of the Vah Shir add to it. Slows no longer add up, and a snare slows only the feet.
- **Fifteen places.** A player can be under fifteen spells at once, as in EverQuest. Songs and harmful spells count too, and so do mounts and the exhaustion after a resurrection. Worn items, disciplines, sneaking, hiding, drink and short stuns do not. When all places are taken, a helpful spell "did not take hold", and a harmful one pushes out the first helpful one. If all fifteen are harmful, nothing more lands. Renewing a spell, or a stronger one in place of a weaker, needs no new place. The rule is that of the TAKP server. Creatures and pets have no limit here (30 on that server).
- Rains fall three times, 2.5 seconds apart, on up to four enemies. Other spells aimed at an area also hit up to four, and those around the caster hit everyone in reach. Bard songs pass over [guards](guards.md#fighting-one) who are not in a fight with the bard's side.
- **Sleep** ends with any damage: a blow, a poison, a damage shield, a pet or another creature.
- **Roots** end early in two ways, as on the TAKP server. A spell that hurts at once breaks them 55% of the time, less if the target is below the caster's level, but at least 10%. Blows, poisons and damage shields do not. Every six seconds the one held also has three chances in four to try to resist the roots again. Players and pets get free in the same way. Enhanced Root and Viscid Roots make damage break the caster's roots less often. A rooted creature hits whoever stands closest, however much it hates somebody else.
- **Walls.** A harmful spell on one target needs a clear path from the caster to some part of the target's body when the cast begins, and so do songs each time they sound. Area spells spare whoever is behind a wall from their center. Closed doors do not count, as with bows. Calming spells on one target work through walls, as in EverQuest.
- Spells for animals, the undead or summoned creatures refuse anything else.
- Lifetaps give the caster what they take, at once or over time. Shadow Knights and necromancers can also give their own health or strength away.
- Pets have the level, health and damage of their TAKP counterparts. Haste, strength, armor and healing spells work on them. The spells made for [pets](pets.md#spells-for-pets) are in `PetSpells.json`, written by hand from the Project 1999 wiki and Allakhazam.
- **Instruments** multiply a song's damage, healing, armor, attributes and resistances, but not haste, slows or mana. See [bard songs](#bard-songs).
- Buffs learned after level 50 are too powerful for low friends: whoever they are cast on needs half the level of the spell plus 15, so 45 for Aegolism (60). Songs, spells for a whole group, pets and your own buffs on yourself have no such limit. The rule is that of the TAKP server.
- Illusions end when you change zones or log out, unless you have [Permanent Illusion](alternate-advancement.md#rare-and-special-ones).
- A shadow knight's weapon blessings, such as Shroud of Death, cast the spell after the one that the data names, as on the TAKP server.
- Every spell has its own range, usually 200 EverQuest units (61 m) for harm and 100 (30 m) for help. Group spells reach as far as their area. What spells use up is in [item rules](item-rules.md#reagents).
- Sleep, charm, fear and stuns do nothing above the level limit of the spell. Without one of its own, a stun works up to level 55. Nothing above level 52 can be frightened.

## Bard songs

What each song takes every six seconds from everyone it reaches, for a level 50 bard:

| Song | Kind | Voice alone | Singing Short Sword (×1.8) | Common instrument (×2) | Best for level 50 |
| --- | --- | --- | --- | --- | --- |
| Chords of Dissonance | String | 14 | 25 | 28 | 33 (Kelin's Seven Stringed Lute, ×2.4) |
| Denon's Disruptive Discord | Brass | 16 | 28 | 32 | 36 (McVaxius' Horn of War, ×2.3) |
| Selo's Chords of Cessation | String | 27 | 48 | 54 | 64 (Kelin's Seven Stringed Lute) |
| Tuyen's Chants, one target | Drum | 26 | 46 | 52 | 62 (Selo's Drums of the March, ×2.4) |

- The multiplier is EverQuest's own number of the item (`bardtype` and `bardvalue` in the TAKP database, `tune` in `Items.json`). The best worn thing counts, in any slot. The Singing Short Sword makes every song 1.8 times as strong, in either hand. All 95 items with such a number in the TAKP database count, 12 weapons with damage among them, such as the Rapier of Curses (string ×2).
- The bard has to know how to play the instrument, but the height of the skill does not matter. So it is in `GetInstrumentMod` of the TAKP server, and players measured the same: [7 June 1999](https://github.com/dbsanfte/eq-archives/blob/master/mailing-lists/eqbards/html/1586.html), level 24 with a brass skill of 76, Denon's 9 by voice and 19 with a horn. [March 2000](https://github.com/dbsanfte/eq-archives/blob/master/mailing-lists/eqbards/html/15824.html), level 48: Chords 32, Denon's 33 and Cessation 50 with instruments.
- An instrument strengthens the same effects of a song as in EverQuest (`IsInstrumentModdableSpellEffect` of the TAKP server): health, armor, attack, running, attributes, endurance, resistances, runes, damage shields and mana that is drained at once. Haste, slowed hands, mana over time, sleep, charm and fear stay the same, and so do Cinda's Charismatic Carillon, Cassindra's Chant of Clarity and Chorus of Clarity. The bard, the group and creatures all get the strengthened song, on a server as well: the singer's game sends the strength along.
- Running: Selo's Accelerando makes a level 50 bard 65% faster by voice, 117% with the Singing Short Sword, 130% with a common drum. Running songs get at most 2.8 times as strong, and nobody runs faster than EverQuest allows: 157% extra for bards, 128% for others, plus up to 15% with Fleet of Foot. That stays below the server's own limit against cheats (200% extra).
- Songs that slow both hands and feet, such as Selo's Consonant Chain, keep the two apart. The feet slow by 85% at most.
- Instrument Mastery and Singing Mastery add to it. All together stop at 3.6, and Ayonae's Tutelage raises that to 3.9.
- A wounding song hurts as it lands, if it isn't resisted, and every six seconds from that moment (Paul's choice, 2026-12-28). Sung again while it is still on the target it only lasts longer and keeps its time, so singing faster does not wound faster. Sung once, it hurts three times. The same goes for songs with one target and in duels. Other classes' damage over time waits for the creature's next six seconds, as before. The server keeps the time for its creatures (`ActiveEffect.BiteIn`).
- **Selo's Song of Travel** keeps its speed, levitation and invisibility while Melody plays songs that help. A harmful song or an attack ends only the invisibility, until the Song of Travel is sung again. Selo's Accelerando does not replace it while it is at least as fast. In EverQuest any other song makes the bard visible, and that [ends the whole song](https://wiki.project1999.com/Selo%27s_Song_of_Travel).
- The song and Melody [go on in the next zone](player-sounds.md#melody).
- With debug movement on, the speed set in the debug window counts and running songs change nothing.
- A song lasts 18 seconds. One that wounds for longer in EverQuest, such as Angstlich's Assonance with a minute, does so here too.
- Checks: `CAMP_CHECK_SPELLS_ONLY=1`, and `CAMP_CHECK_ONLINE_ONLY=songs` on a server.
- Not as in EverQuest: Denon's Desperate Dirge costs no mana (800 there), because [bards have none here](balance.md).

## Spells that move or change someone in the world

- **Call of the Hero** brings a member of the group, in the same zone, to the caster.
- **Evacuate, Succor** and their kind take the group near the caster to a safe place in the same zone, or to the zone they name. The safe places are EverQuest's own, in `ZoneLines.json`.
- **Translocate** and **Sacrifice** ask the other player first. A sacrifice must be level 46 to 60 and costs experience like any death. The caster gets an Essence Emerald. Test players cannot be sent away.
- **Summon Corpse** brings the caster's nearest corpse, or that of a targeted group member, to the caster's feet. Lesser Summon Corpse works for players up to level 35, the others up to 65.
- **Shrink, Grow** and the like change a player's height step by step, never below a gnome's or above an ogre's. It lasts until the player leaves the game. The camera and what others see follow.
- **Bind Sight** looks out of the target's eyes and turns with it. The mouse looks around. **Eye of Zomm** is flown with the movement keys, and a jump brings it back. A step by the caster ends both. Others do not see the eye.
- **Sentinel** tells the caster once when a creature comes near the place. The three senses turn the caster to the nearest undead, summoned creature or animal. True North turns them north.
- **Wake of Karana** ends rain and snow in the zone for everyone.

## Not in the game

- Summon Warder: the beastlord's own line of pets replaced it.
- Identify and Lyssa's Cataloging Libretto: every item already shows all it does.
- Disciplines are not spells.

Bind Affinity, Locate Corpse, Revive, Resuscitate and Resurrection are described in [experience and death](experience-and-death.md).

Gravity Flux hurts but does not throw anyone up.

## Code and checks

Casting effects come from `GameplaySession.Casters()`: everyone who is casting now, whether this game or another one plays them. `CombatFeedback.ShowCasts` keeps their effects going from that, up to 100 m away. Other games send the spell with every movement (`PlayerMove.Spell`, `PetMove.Spell`), creatures through `Msg.Cast`. Where a spell lands goes to the others as `Msg.Landed`, from the game that plays the caster or from the server for its own creatures. The game of a player who is helped shows it from the help itself. `CAMP_CHECK_CASTFX_ONLY=1` with `--self-test` watches each kind of caster, `CAMP_CHECK_ONLINE_ONLY=casts` does it with two players.

Whatever strikes everything around its caster sends out a pulse of light when it lands (`RangePulses.cs`, `range_pulse.gdshader`): spells, item effects, Area Taunt, and the blasts of creatures. It fades out exactly where the reach ends, in a straight line and over the ground, and takes the color of the spell. A target's own size adds a little to that reach. A song shows it in full once and then faintly each time it takes hold again. Each pulse is one mesh of 1,430 pieces that the graphics card moves, and at most 12 run at once. `CombatEngine.AreaStruck` tells of the player and test players, `Msg.Reach` takes it to other games, and for creatures each game works it out from `Msg.Cast`. Rampage has none, because it strikes at weapon length. The two checks above cover it.

`ClassSpells.cs` reads the file, turns each spell into an ability and holds the stacking rule. `CombatEngine.ClassSpells.cs` casts them. What a spell does to its target is shared with [item effects](item-effects.md). `CAMP_CHECK_SPELLS_ONLY=1` with `--self-test` checks the catalog and the rules, and casts every spell once. With a zone code instead of 1 it casts the spells above in that zone, and `CAMP_CHECK_ONLINE_ONLY=spells` sends them between two players. The spells above are in `GameplaySession.WorldSpells.cs`.
