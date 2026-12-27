# Eastern Plains of Karana · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a crag spider](#i01350) · [Althele](#i01311) · [Brettaru Tyco](#i01312) · [Broon](#i01313) · [Dark Elf Corruptor](#i01314) · [Dark Elf Reaver](#i01315) · [Droon](#i01316) · [Felodius Sworddancer](#i01317) · [Ganelorn Oast](#i01318) · [Guard Alonso](#i01319) · [Guard Angus](#i01320) · [Guard Beatrice](#i01321) · [Guard Boyet](#i01322) · [Guard Calin](#i01323) · [Guard Celia](#i01324) · [Guard Cloten](#i01325) · [Guard Diana](#i01326) · [Guard Elias](#i01309) · [Guard Gonlo](#i01327) · [Guard Iris](#i01328) · [Guard Juno](#i01329) · [Guard Mercyl](#i01330) · [Guard Miranda](#i01331) · [Guard Peter](#i01332) · [Guard Philip](#i01333) · [Guard Sara](#i01334) · [Guard Sebastian](#i01335) · [Guard Silvia](#i01336) · [Guard Titan](#i01337) · [Guard Tubal](#i01338) · [Guard Viola](#i01339) · [Milea Clothspinner](#i01340) · [Nella Taraiss](#i01341) · [Nuien](#i01342) · [player](#i01351) · [Proon](#i01343) · [Sionae](#i01344) · [Sir Gregon Sulltor](#i01310) · [Sir Morgan](#i01345) · [Teloa](#i01346) · [Tenal Redblade](#i01347) · [Tholris](#i01348) · [Vance Bearstalker](#i01349)

## I01350

**a crag spider** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/a_crag_spider.lua)

NPC candidates 15004, 15095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5786) → math.random(100) \<= 20 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/a_crag_spider.lua#L9) impression, pattern, perfect, search, bags · directions |
| event\_killed\_merit · 12>13>16 | player:IsTaskActive(5784) → math.random(100) \<= 20 → otherwise | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/a_crag_spider.lua#L17) impression, pattern, perfect, search, bags · directions |

## I01311

**Althele** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Althele.lua)

NPC candidates 15044

**Inputs** · hail / out of balance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Althele.lua#L8) Beautiful, normally, balance, friend, lately, sense · greeting |
| event\_say · 9 | e.message:findi("out of balance") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Althele.lua#L10) suspicious, anything, across · request |
| event\_signal · 16 | e.signal == 15178 or e.signal == 15167 | signal e.signal, 1 |
| event\_signal · 18 | e.signal == 1 | set\_timer "prep", 90000 • set\_timer "attack", 120000 • set\_timer "depop", 600000 • signal Teloa · 15170, 1 |
| event\_timer · 27 | e.timer == "prep" | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Althele.lua#L29) Tunare, Karana, Innoruuk, Heed, sacrifice, protect, schemes, duties, failed · request • stop\_timer "prep" • signal Sionae · 15178, 99, 3000 • signal Nuien · 15167, 99, 6000 • signal Teloa · 15170, 99, 9000 • signal Tholris · 15043, 99, 12000 |
| event\_timer · 34 | e.timer == "attack" | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Althele.lua#L36) Innoruuk's, destroy, towards, hatred, brood, point · hunt, directions • stop\_timer "attack" • spawn2 Dark\_Elf\_Corruptor · 15153, 0, 0, -996, -1529, 354, 260 • spawn2 Dark\_Elf\_Reaver · 15150, 0, 0, -1090, -1529, 355.4, 260 • spawn2 Dark\_Elf\_Reaver · 15150, 0, 0, -1063, -1490, 367.5, 260 |
| event\_timer · 42 | e.timer == "depop" | stop\_timer "depop" • depop id |
| event\_trade · 50 | Worn Dark Metal Coin #20448 | [L51 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Althele.lua#L51) gravely, looks, coin, nods · trade • [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Althele.lua#L52) Sionae, amulet, nearby · request, directions • SummonItem Braided Grass Amulet #20450 • spawn2 Sionae · 15178, 0, 0, -1595, -2595, 3.2, 254 |
| event\_trade · 55 | Fleshbound Tome #20452 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Althele.lua#L56) Dire, instructions, follow, indeed, news, read · request • AddEXP 100000 • SummonItem Earth Stained Note #18959 • depop id • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01312

**Brettaru Tyco** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Brettaru_Tyco.lua)

NPC candidates 15191

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → eq.is\_task\_activity\_active(811,2) | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Brettaru_Tyco.lua#L7) greeting · variable • [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Brettaru_Tyco.lua#L8) Wasn't, Truely, experience, satisfying, rewarding, horizons, stranger · gratitude, question • update\_task\_activity 811, 2, 1 |
| event\_say · 5>10 | e.message:findi("hail") → eq.is\_task\_activity\_active(500143,2) | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Brettaru_Tyco.lua#L11) greeting · variable • [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Brettaru_Tyco.lua#L12) Wasn't, Truely, experience, satisfying, rewarding, horizons, stranger · gratitude, question • update\_task\_activity 500143, 2, 1 |
| event\_say · 15 | otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Brettaru_Tyco.lua#L16) greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01313

**Broon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Broon.lua)

NPC candidates 15051

See the source for control flow or shared behavior.

## I01314

**Dark Elf Corruptor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Dark_Elf_Corruptor.lua)

NPC candidates 15153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 300000 |
| event\_timer · - | — | stop\_timer "despawn" |
| event\_timer · - | — | depop |
| event\_combat · 14 | e.joined | stop\_timer "despawn" |
| event\_combat · 16 | otherwise | set\_timer "despawn", 300000 |
| event\_death\_complete · - | — | stop\_timer "despawn" |

## I01315

**Dark Elf Reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Dark_Elf_Reaver.lua)

NPC candidates 15150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 600000 |
| event\_timer · - | — | stop\_timer "despawn" |
| event\_timer · - | — | depop |
| event\_death\_complete · - | — | stop\_timer "despawn" |

## I01316

**Droon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Droon.lua)

NPC candidates 15138

Source text matches [T00650](../../zones/eastkarana/t-eastkarana.md#t00650). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01317

**Felodius Sworddancer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua)

NPC candidates 15059

**Inputs** · hai / story / gnome / forest / ogre legend / excitement / gods / wel / shimmered / battle / encampment / winds / thought / blades / tested / scabbard / entrance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hai") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L3) \[story\] · Felodious, Sworddancer, storyteller, travelling, historian, story, care · greeting, question · variable |
| event\_say · 4 | e.message:findi("story") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L5) \[ogre / gnome\] · kobold, legend, cried, gnome, story · question |
| event\_say · 6 | e.message:findi("gnome") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L7) \[forest\] · Anon, Faydark, clockworks, ak'anon, decided, kobolds, outside |
| event\_say · 8 | e.message:findi("forest") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L9) \[excitement\] · Kobolds, Anon, excitement, direction, theforest, dragging, laughing · hunt |
| event\_say · 10 | e.message:findi("ogre legend") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L11) \[gods\] · Suteng, Rallos, Zek, champion, children, creation, against, laughed |
| event\_say · 12 | e.message:findi("excitement") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L13) \[entrance\] · Angered, Anon, attacking, entrance, stations, ak'anon, another |
| event\_say · 14 | e.message:findi("gods") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L15) \[well\] · Suteng, Rallos, Zek, displeased, combatant, confident, respected, warrior's |
| event\_say · 16 | e.message:findi("wel") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L17) \[shimmered\] · Sparkling, sapphires, shimmered, diamonds, ornately, covered |
| event\_say · 18 | e.message:findi("shimmered") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L19) \[battle\] · Suteng, Lord, Rallos, Zek, trulyworthy, reverence, gathered, powerful, warriors · hunt, directions, warning |
| event\_say · 20 | e.message:findi("battle") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L21) \[encampment\] · Finally, Suteng, hillsideinto, encampment, suitable, traveled, charged |
| event\_say · 22 | e.message:findi("encampment") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L23) \[winds\] · Suteng, Ignoring, bloodlust, scattered, powerful, spurring, ancient · hunt, conflict |
| event\_say · 24 | e.message:findi("winds") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L25) \[thought\] · Suteng, blood-soaked, companions, contempt, downfall, powerful · conflict |
| event\_say · 26 | e.message:findi("thought") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L27) \[blades\] · Without, Suteng, slaughtering, companions, enchanted, valiantly, whirlwind · conflict |
| event\_say · 28 | e.message:findi("blades") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L29) \[tested\] · Rallos, Zek, Suteng, battlefield, explaining, remaining, appeared, laughter |
| event\_say · 30 | e.message:findi("tested") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L31) \[scabbard\] · Norrath, scabbard, suitable, warrior, weapons, across · directions |
| event\_say · 32 | e.message:findi("scabbard") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L33) scabbard, smallest, warrior, charge, family |
| event\_say · 34 | e.message:findi("entrance") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Felodius_Sworddancer.lua#L35) Kobolds, clockwork, following, screamed, vicious, fixing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01318

**Ganelorn Oast** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Ganelorn_Oast.lua)

NPC candidates 15056

**Inputs** · hail / call of flame

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Ganelorn_Oast.lua#L4) notorious, tracking, poacher, quiet |
| event\_say · 5 | e.message:findi("call of flame") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Ganelorn_Oast.lua#L6) dedicated, consider, forester, teaching, suppose · question |
| event\_trade · 13 | Love Letter (Sealed) #20876 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Ganelorn_Oast.lua#L14) Hmm, Scented, Lily, Kithicor, rattlesnakes, fragrance, delicacy, familiar, griffins · request, question • SummonItem Albino Rattlesnake Eggs #20877 • Faction Faydarks Champions #246 50 • Faction King Tearis Thex #279 50 • Faction Clerics of Tunare #226 50 • Faction Soldiers of Tunare #310 50 • Faction Crushbone Orcs #234 -50 • AddEXP 1000 |
| event\_trade · 23 | Symbol of Achievement #20878 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Ganelorn_Oast.lua#L24) Kithicor, Lily's, Devin, Aanina, Rockfinder, Lily, adamantine, smoldering, equipment, following, purchased · request • SummonItem Note of Credit #20879 • AddEXP 1000 |
| event\_trade · 28 | Burnt Sash #20881 + Gift #20880 + Adamantite Band #10151 + Electrum-Bladed Wakizashi #5408 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Ganelorn_Oast.lua#L29) distance, destroy, hunting, final, sense · hunt • spawn2 Vance\_Bearstalker · 15183, 0, 0, -800, -2712, 15.6, 276 • Faction Faydarks Champions #246 50 • Faction King Tearis Thex #279 50 • Faction Clerics of Tunare #226 50 • Faction Soldiers of Tunare #310 50 • Faction Crushbone Orcs #234 -50 • AddEXP 1000 |
| event\_trade · 38 | Poacher's Head #20882 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Ganelorn_Oast.lua#L39) Norrath, forester, present, brings, finest, flames · standing · variable • SummonItem Spell: Call of Flame #15691 • Faction Faydarks Champions #246 50 • Faction King Tearis Thex #279 50 • Faction Clerics of Tunare #226 50 • Faction Soldiers of Tunare #310 50 • Faction Crushbone Orcs #234 -50 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01319

**Guard Alonso** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Alonso.lua)

NPC candidates 15076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Alonso.lua#L3) Time · conflict · variable |

## I01320

**Guard Angus** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Angus.lua)

NPC candidates 15157

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Angus.lua#L3) Time · conflict · variable |

## I01321

**Guard Beatrice** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Beatrice.lua)

NPC candidates 15123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Beatrice.lua#L3) Time · conflict · variable |

## I01322

**Guard Boyet** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Boyet.lua)

NPC candidates 15179

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Boyet.lua#L3) Time · conflict · variable |

## I01323

**Guard Calin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Calin.lua)

NPC candidates 15155

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Calin.lua#L3) Time · conflict · variable |

## I01324

**Guard Celia** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Celia.lua)

NPC candidates 15124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Celia.lua#L3) Time · conflict · variable |

## I01325

**Guard Cloten** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Cloten.lua)

NPC candidates 15047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Cloten.lua#L3) Time · conflict · variable |

## I01326

**Guard Diana** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Diana.lua)

NPC candidates 15175

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Diana.lua#L3) Time · conflict · variable |

## I01309

**Guard Elias** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/%2523Guard_Elias.lua)

NPC candidates 15193

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 2 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/%2523Guard_Elias.lua#L3) Milea, Soon, Nerissa, unfortunate, afterlife, friends, words, join · greeting, question • signal Milea\_Clothspinner · 15055, 1, 4000 |
| event\_signal · 9 | e.signal == 1 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/%2523Guard_Elias.lua#L10) See source |

## I01327

**Guard Gonlo** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Gonlo.lua)

NPC candidates 15152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Gonlo.lua#L3) Time · conflict · variable |

## I01328

**Guard Iris** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Iris.lua)

NPC candidates 15127

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Iris.lua#L3) Time · conflict · variable |

## I01329

**Guard Juno** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Juno.lua)

NPC candidates 15113

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Juno.lua#L3) Time · conflict · variable |

## I01330

**Guard Mercyl** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Mercyl.lua)

NPC candidates 15181

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Mercyl.lua#L3) Time · conflict · variable |

## I01331

**Guard Miranda** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Miranda.lua)

NPC candidates 15146

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Miranda.lua#L3) Time · conflict · variable |

## I01332

**Guard Peter** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Peter.lua)

NPC candidates 15060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Peter.lua#L3) Time · conflict · variable |

## I01333

**Guard Philip** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Philip.lua)

NPC candidates 15058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Philip.lua#L3) Time · conflict · variable |

## I01334

**Guard Sara** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Sara.lua)

NPC candidates 15141

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Sara.lua#L3) Time · conflict · variable |

## I01335

**Guard Sebastian** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Sebastian.lua)

NPC candidates 15173

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Sebastian.lua#L3) Time · conflict · variable |

## I01336

**Guard Silvia** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Silvia.lua)

NPC candidates 15046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Silvia.lua#L3) Time · conflict · variable |

## I01337

**Guard Titan** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Titan.lua)

NPC candidates 15057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Titan.lua#L3) Time · conflict · variable |

## I01338

**Guard Tubal** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Tubal.lua)

NPC candidates 15163

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Tubal.lua#L3) Time · conflict · variable |

## I01339

**Guard Viola** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Viola.lua)

NPC candidates 15128

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Guard_Viola.lua#L3) Time · conflict · variable |

## I01340

**Milea Clothspinner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Milea_Clothspinner.lua)

NPC candidates 15055, 15118

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Milea_Clothspinner.lua#L7) Qeynos, adventurer, fellow · greeting, question |
| event\_trade · 14 | Tattered Note #18801 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Milea_Clothspinner.lua#L15) Nerissa, Kane, handkerchief, suspicions, contacted, thankful, danger · gratitude, warning • SummonItem Monogrammed Cloth #13302 • Faction Steel Warriors #311 10 • Faction Guards of Qeynos #262 10 • Faction Corrupt Qeynos Guards #230 -10 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 10 • AddEXP 2000 • unique\_spawn #Guard\_Elias · 15193, 135, 0, -5521, -1870, 3, 452 • GiveCash 0, 0, 0, 0 |
| event\_trade · 26 | Sealed Note #18934 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Milea_Clothspinner.lua#L27) Plagus, Steel, Warriors, Plague, Freeport, journey, thought, called, ground, little · directions • SummonItem pool Blackened Iron Coif #3040 \| Black Wolf Crown #5231 \| Fur Lined Shoes #1037 \| Backpack #17005 \| Small Lantern #13003 \| Gold Ring #10008 \| Cloth Shawl #1005 \| Ruined Rawhide Leggings #8791 \| Damask Cape #1336 \| Grizzly Hide Cloak #2910 • Faction Steel Warriors #311 10 • Faction Guards of Qeynos #262 10 • Faction Corrupt Qeynos Guards #230 -10 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 10 • AddEXP 2000 • GiveCash 0, 0, 2, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 42 | e.signal == 1 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Milea_Clothspinner.lua#L43) Okay, traitorous, dealt, guard, let's • signal #Guard\_Elias · 15193, 1, 5000 |

## I01341

**Nella Taraiss** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Nella_Taraiss.lua)

NPC candidates 15190

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → eq.is\_task\_activity\_active(825,2) | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Nella_Taraiss.lua#L7) information, contacting, matter, thanks, useful · gratitude • [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Nella_Taraiss.lua#L8) Morticalidon, experience, explorers, rewarding, searching, creature · directions |
| event\_say · 10 | otherwise | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Nella_Taraiss.lua#L11) greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01342

**Nuien** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Nuien.lua)

NPC candidates 15167

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Frayed Braided Grass Amulet #20451 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Nuien.lua#L9) Teloa, done, last, next · directions • SummonItem Frayed Braided Grass Amulet #20451 • spawn2 Teloa · 15170, 0, 0, -2854, -3840, 126.5, 123.6 • signal Althele · 15044, 15167 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 18 | e.signal == 99 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Nuien.lua#L19) growls, earth, power, seeps |
| event\_signal · 20 | otherwise | MoveTo -1590, -3671, -18 |

## I01351

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 5 | e.item.ID == 11430 and NPC:HasItem(26896) and NPC:HasItem(14344) and NPC:HasItem(22892) | [L6 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/player.lua#L6) Natimbi, destroy, paladin, breath, staff, fled · hunt |

## I01343

**Proon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Proon.lua)

NPC candidates 15160

Source text matches [T00655](../../zones/eastkarana/t-eastkarana.md#t00655). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01344

**Sionae** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Sionae.lua)

NPC candidates 15178

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Braided Grass Amulet #20450 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Sionae.lua#L9) Nuien, amulet, third · request • SummonItem Frayed Braided Grass Amulet #20451 • spawn2 Nuien · 15167, 0, 0, 300, -3657, 3, 366 • signal Althele · 15044, 15178 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 18 | e.signal == 99 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Sionae.lua#L19) gathering, shivers, above, flows, power |
| event\_signal · 20 | otherwise | MoveTo -1584, -3669, -18 |

## I01310

**Sir Gregon Sulltor** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/%2523Sir_Gregon_Sulltor.lua)

NPC candidates 15192

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/%2523Sir_Gregon_Sulltor.lua#L3) attacked, fool · conflict |
| event\_death\_complete · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/%2523Sir_Gregon_Sulltor.lua#L8) Evil, triumph |

## I01345

**Sir Morgan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Sir_Morgan.lua)

NPC candidates 15045

**Inputs** · hail / an escort / travel alone

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 8 | e.wp == 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Sir_Morgan.lua#L9) Wimbley, chap · greeting |
| event\_waypoint\_arrive · 10 | e.wp == 8 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Sir_Morgan.lua#L11) Almost |
| event\_waypoint\_arrive · 12 | e.wp == 9 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Sir_Morgan.lua#L13) remember, ahead, jaunt, short, high |
| event\_say · 21 | e.message:findi("hail") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Sir_Morgan.lua#L22) \[wish an escort / travel alone\] · Highpass, experienced, traveler, warrior, assure, beasts · directions, greeting, question |
| event\_say · 23 | e.message:findi("an escort") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Sir_Morgan.lua#L24) Highpass, grateful, honored, rusting, donate, escort · trade |
| event\_say · 25 | e.message:findi("travel alone") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Sir_Morgan.lua#L26) afterlife, protect, faith, grand, guide |
| event\_trade · 33 | gold 5 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Sir_Morgan.lua#L34) Highpass, Hold, donation, lifeless, highway, warrior, corpse • SummonItem pool Patchwork Cloak #2106 \| Patchwork Boots #2112 \| Mountain Lion Cape #2041 \| Highkeep Flask #13944 \| Snakeskin Mask #2307 \| Sonic Wolf Claw Earring #3829 \| Damask Cap #1331 \| Belt Pouch #17002 \| Bronze Dagger #7012 \| Halfling Knife #8306 \| Silver Earring #10006 \| Bloodstone #10019 \| Rusty Short Sword #5013 \| Rusty L |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01346

**Teloa** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Teloa.lua)

NPC candidates 15170

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Frayed Braided Grass Amulet #20451 | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Teloa.lua#L9) Follow, gathering, walking, begins, friend, toward • signal Althele · 15044, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 16 | e.signal == 99 | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Teloa.lua#L17) breathes, tendrils, emanate, ground, slowly |
| event\_signal · 18 | otherwise | MoveTo -1597, -3670, -18 |

## I01347

**Tenal Redblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Tenal_Redblade.lua)

NPC candidates 15077

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Tenal_Redblade.lua#L19) Rallos, Zek, knowledge, brings, home, seek, wars · directions, question · variable |
| event\_trade · 26 | Redblade's Legacy #18083 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Tenal_Redblade.lua#L27) Kargek, Rallos, Zek, Yet, Travel, Rathe, forgotten, children, fortress, scabbard, believe · request, directions • SummonItem Totem of the Freezing War #20680 • AddEXP 100000 |
| event\_trade · 31 | Totem of the Freezing War #20680 + Heart of Frost #10549 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Tenal_Redblade.lua#L32) Rallos, Zek, Tenal's, Veeshan, Tenal, children, movement, silenced, suddenly, ancient · request • SummonItem Totem of Fiery War #20681 • AddEXP 100000 |
| event\_trade · 36 | Totem of Fiery War #20681 + Red Dragon Scales #11622 + Green Dragon Scales #11582 | [L37 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Tenal_Redblade.lua#L37) Travel, Plane, Hatred, Tenal, rewarded, ancient, warlord, ground, mortal · request, hunt, directions, standing, question • SummonItem Mark of the Sword #20683 • AddEXP 100000 |
| event\_trade · 41 | Mark of the Sword #20683 + Hand of the Maestro #20676 | [L42 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Tenal_Redblade.lua#L42) Maestro, Rancor, Tenal, Kargek, completed, horrified, wingblade, receives, scabbard · request, directions • SummonItem Tenal's note to Kargek #20684 • AddEXP 100000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01348

**Tholris** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Tholris.lua)

NPC candidates 15043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 99 | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Tholris.lua#L5) breathes, channels, quickly, spirit, sweats |

## I01349

**Vance Bearstalker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/eastkarana/Vance_Bearstalker.lua)

NPC candidates 15183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · - | — | depop |

