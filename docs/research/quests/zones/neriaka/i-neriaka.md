# Neriak - Foreign Quarter · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Teir-Dal correspondent](#i04097) · [Andara C-Luzz](#i04080) · [Bregna](#i04081) · [Bull Crusher](#i04082) · [Dran -slug- Rembor](#i04083) · [Gardunk](#i04079) · [Guard Lumpin](#i04084) · [Javen TaVos](#i04085) · [Pungla](#i04086) · [Rolynn B-Div](#i04087) · [Sal Drana](#i04088) · [Smaka](#i04089) · [Soulbinder Nola Z-Ret](#i04090) · [Soulbinder Novalu](#i04091) · [The Gobbler](#i04092) · [Uglan](#i04093) · [X-Ta Tempi](#i04094) · [X-Ta Timpi](#i04095) · [X-Ta Tompi](#i04096)

## I04097

**a Teir-Dal correspondent** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/a_Teir-Dal_correspondent.lua)

Empty file. No dialogue inferred.

## I04080

**Andara C-Luzz** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Andara_C-Luzz.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Black Mamba Skin #16166 + Leatherfoot Short Bow #19582 + Lock of Zombie Hair #19583 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Andara_C-Luzz.lua#L12) Here's, Use, rogue, young • AddEXP 150 • SummonItem Ebon Short Bow #19611 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04081

**Bregna** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Bregna.lua)

NPC candidates 40012

**Inputs** · hail / shaman darkone

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Bregna.lua#L10) Darkone, trainer, shaman, says · question |
| event\_say · 11 | e.message:findi("shaman darkone") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Bregna.lua#L12) Kaglari, remember, choose, shaman, berry, best |
| event\_trade · 18 | Swirling Banshee Essence #26662 + Arachnae Fangs #29921 + Wrulon Claw #26640 + Blood Raven Tailfeather #26632 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Bregna.lua#L19) Dank, waitin, doze · variable • SummonItem Troll Receipt #28740 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04082

**Bull Crusher** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Bull_Crusher.lua)

NPC candidates 40049

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Bull_Crusher.lua#L6) Huh, Youse, sumthin · trade, question · variable |

## I04083

**Dran -slug- Rembor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Dran_-slug-_Rembor.lua)

NPC candidates 40061

**Inputs** · ithvol

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("ithvol") and player:HasItem(1370) | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Dran_-slug-_Rembor.lua#L7) Let's, Anyhow, Both, successful, important, bonings, boning, errand · request, question |
| event\_trade · 21 | Steel Boning #12073 + Steel Boning #12073 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Dran_-slug-_Rembor.lua#L22) Here's, Dragoon, Szorn, Lesser, Faydark, immediately, provisions, crate · request • SummonItem Crate of Teir\`Dal Provisions #19030 |
| event\_trade · 24 | offered\_item(e.trade, 12073) | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Dran_-slug-_Rembor.lua#L25) Gee, straight, thanks, can't, we're, whole · gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04079

**Gardunk** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/%2523Gardunk.lua)

Empty file. No dialogue inferred.

## I04084

**Guard Lumpin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Guard_Lumpin.lua)

NPC candidates 40067

**Inputs** · hail / happy love bracers / ratraz

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Guard_Lumpin.lua#L5) Die, fool · conflict |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Guard_Lumpin.lua#L10) Hullo, citizen, wepuns, guard, puts · standing |
| event\_say · 11 | e.message:findi("happy love bracers") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Guard_Lumpin.lua#L12) \[Ratraz\] · Hmm, Ratraz, bracers, green, named, troll, seen |
| event\_say · 13 | e.message:findi("ratraz") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Guard_Lumpin.lua#L14) Ratraz, Him, Tink, everyting, stewpid, trolls, elves, raise |
| event\_death\_complete · - | — | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Guard_Lumpin.lua#L19) comrades, avenge, death · hunt, conflict |

## I04085

**Javen TaVos** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Javen_TaVos.lua)

Empty file. No dialogue inferred.

## I04086

**Pungla** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Pungla.lua)

NPC candidates 40051, 40083

**Inputs** · hail / flaming pungla

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Pungla.lua#L7) \[Flaming Pungla\] · Drink, Flaming, Pungla, suggest, welcome, drinks, finest, lands · greeting |
| event\_say · 8 | e.message:findi("flaming pungla") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Pungla.lua#L9) Greatest, Plunga's, Buy, Dey, creation, charge, drink, golds, t'ree · trade |
| event\_trade · 15 | gold 3 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Pungla.lua#L16) Bottoms • SummonItem Flaming Pungla #13382 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04087

**Rolynn B-Div** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Rolynn_B-Div.lua)

NPC candidates 40003

**Inputs** · narex

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("narex") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Rolynn_B-Div.lua#L6) Talk, Head, Master, Narex, Indigo, Brotherhood |
| event\_waypoint\_arrive · 11 | e.wp == 3 or e.wp == 8 or e.wp == 18 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Rolynn_B-Div.lua#L12) Hear, Master, Narex, Indigo, Brotherhood, Leatherfoot, Raider, offering, skullcap, every, piece, gold · trade |

## I04088

**Sal Drana** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Sal_Drana.lua)

NPC candidates 40066

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Sal_Drana.lua#L6) pleased, stocked, report, fully, goods · greeting |
| event\_trade · 13 | Full Muffin Crate #1839 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Sal_Drana.lua#L14) Neriak, conducting, business, suitable, talented, forward • GiveCash 0, 0, 7, 0 • Faction Dark Bargainers #236 2 • Faction Dreadguard Outer #334 1 • Faction Dreadguard Inner #370 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04089

**Smaka** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Smaka.lua)

NPC candidates 40034

**Inputs** · hail / cough elixir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Smaka.lua#L7) looks, mebby, stuff, cure · question |
| event\_say · 8 | e.message:findi("cough elixir") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Smaka.lua#L9) 1000, platinum, bedder, secret, feels, money · trade, question |
| event\_trade · 15 | platinum 1000 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Smaka.lua#L16) Okay, drink, enjoy • Faction Dark Bargainers #236 3 • Faction Dreadguard Outer #334 1 • Faction Dreadguard Inner #370 1 • SummonItem Cough Elixir #14365 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04090

**Soulbinder Nola Z-Ret** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Soulbinder_Nola_Z-Ret.lua)

NPC candidates 40007

See the source for control flow or shared behavior.

## I04091

**Soulbinder Novalu** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Soulbinder_Novalu.lua)

**Inputs** · hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Soulbinder_Novalu.lua#L6) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 7 | e.message:findi("bind my soul") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Soulbinder_Novalu.lua#L8) return, spot · request, conflict |

## I04092

**The Gobbler** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/The_Gobbler.lua)

NPC candidates 40040

**Inputs** · hail / HEHE meat / froggy legs \| froglok legs \| pick up froglok legs / chef dooga / pick up froglok legs / nerbilik / deliver grub locker

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/The_Gobbler.lua#L7) \[HEHE meat / froggy legs\] · Meat, High, froggy, dwarf, human, gots, hehe |
| event\_say · 8 | e.message:findi("HEHE meat") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/The_Gobbler.lua#L9) Erudite, Mmmm, together, mashed, human, tasty, hehe · question |
| event\_say · 10 | (e.message:findi("froggy legs") or e.message:findi("froglok legs")) and not e.message:findi("pick up froglok legs") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/The_Gobbler.lua#L11) \[Chef Dooga / Nerbilik\] · Froggy, Chef, Dooga, Trolls, Eat, Nerbilik, Neriak, friend, leave, tasty, glad, legs · standing |
| event\_say · 12 | e.message:findi("chef dooga") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/The_Gobbler.lua#L13) \[froglok legs / pick up froglok legs\] · Friend, Oggok, Chef, Dooga, Used, Neriak, Gobbler, Fat, beautiful, froglok, supply, trolls, legs |
| event\_say · 14 | e.message:findi("pick up froglok legs") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/The_Gobbler.lua#L15) Oggok, Chef, Dooga, froglok, maybe, speak, coin, legs · request, directions, trade, standing |
| event\_say · 16 | e.message:findi("nerbilik") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/The_Gobbler.lua#L17) \[deliver grub locker\] · Big, Nerbilik, Gobbler, promised, deliver, locker, person, tearsy · request, standing |
| event\_say · 18 | e.message:findi("deliver grub locker") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/The_Gobbler.lua#L19) Hmm, Locks, Nerbilik, wrapping, opening, pickles, special, locker · trade • SummonItem Grub Locker #12203 |
| reward · - | — | Faction Neriak Ogre #353 5 |
| reward · - | — | AddEXP 150 |
| reward · - | — | GiveCash 0, 0, eq.ChooseRandom(1, 2, 3, 4, 5), 0 |
| event\_trade · 33 | Preserved Leg #13384 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/The_Gobbler.lua#L34) Uggh, Froglok, smelly, trolls, hate, legs • reward reward e |
| event\_trade · 33>36 | Preserved Leg #13384 → random\_chance == 20 | SummonItem Ogre Butcher Gloves #13386 |
| event\_trade · 33>38 | Preserved Leg #13384 → random\_chance \>= 16 | SummonItem Ogre Meat Cleaver #13385 |
| event\_trade · 33>40 | Preserved Leg #13384 → otherwise | SummonItem Star Rose Quartz #10021 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04093

**Uglan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Uglan.lua)

NPC candidates 40030

**Inputs** · hail / like dark elves / mean

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Uglan.lua#L7) \[like dark elves / mean\] · Uglan, Mighty, Member, Crakneks, crush, elves, dark, mean, ogre · question |
| event\_say · 8 | e.message:findi("like dark elves") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Uglan.lua#L9) Dark, Elves, friends, love |
| event\_say · 10 | e.message:findi("mean") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Uglan.lua#L11) Dark, Elves, Ogres, Neriak, friendly, anymore, person, smart |
| event\_trade · 17 | Cracked Stein #13357 |  |
| event\_trade · 17>18 | Cracked Stein #13357 → player.Race == 10 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Uglan.lua#L19) Oggok, Nektulos, Forest, Lork, Ogres, deliver, message, runners, waiting, elves · request, hunt, directions • Faction The Dead #239 5 • Faction Queen Cristanos Thex #303 1 • Faction King Naythox Thex #278 -1 • Faction Keepers of the Art #275 -1 • Faction Eldritch Collective #245 -1 • Faction Primordial Malice #1522 -10 • AddEXP 500 |
| event\_trade · 17>28 | Cracked Stein #13357 → otherwise | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/Uglan.lua#L29) Wat, Lork, Dat, Crushbone, Someting, Ogres, mountains, between, darkies, letters, speshul · request, question • Faction Clurg #228 10 • Faction Craknek Warriors #232 10 • Faction Green Blood Knights #261 -10 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04094

**X-Ta Tempi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua)

NPC candidates 40044

**Inputs** · hail / sisters dark / lore of death / the dead / necromancy / hid \| words \| word / components / tasks \| reward / possession / haunting / collection / words of \| possession \| detachment \| allure \| haunting \| rupturing \| dark paths \| suffering \| collection \| obligation \| requisition \| acquisition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| necro\_word\_reward · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L6) Accept, quested, reward, thanks, spell, sword · gratitude |
| necro\_word\_reward · - | — | SummonItem variable item\_id |
| necro\_word\_reward · - | — | Faction The Dead #239 10 |
| necro\_word\_reward · - | — | Faction Queen Cristanos Thex #303 10 |
| necro\_word\_reward · - | — | Faction King Naythox Thex #278 -10 |
| necro\_word\_reward · - | — | Faction Keepers of the Art #275 -10 |
| necro\_word\_reward · - | — | Faction Eldritch Collective #245 -10 |
| necro\_word\_reward · - | — | Faction Primordial Malice #1522 -10 |
| necro\_word\_reward · - | — | AddEXP 62000 |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L19) \[Sisters Dark / Necromancy\] · Sisters, Dark, Necromancy, Art, Bonded, faithful, heart, serve, three, beat |
| event\_say · 20 | e.message:findi("sisters dark") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L21) \[Lore of Death / the Dead\] · Sisters, Dark, Keepers, Dread, Lore, Death, Join, Dead, research, shadowed, serve, three · conflict |
| event\_say · 22 | e.message:findi("lore of death") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L23) \[words / hid\] · Lore, Death, Its, Through, Old, parchment, research, marked, shadow, bound · conflict |
| event\_say · 24 | e.message:findi("the dead") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L25) Dead, Neriak, Queen, Cristanos, shadowknights, necromancers, herself, formed |
| event\_say · 26 | e.message:findi("necromancy") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L27) \[Lore of Death\] · Necromancy, Art, Dead, Binding, Lore, Death, Ancient, research, spells, bones, power, serve · conflict |
| event\_say · 28 | e.message:findi("hid") or e.message:lower() == "words" or e.message:lower() == "word" | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L29) \[Components\] · Words, Though, Components, yielded, search, tomes, worth, both · directions, trade |
| event\_say · 30 | e.message:findi("components") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L31) \[tasks / reward\] · Words, components, research, perform, return, reward · request, directions, gratitude |
| event\_say · 32 | e.message:findi("tasks") or e.message:findi("reward") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L33) \[Word / Possession / Detachment / Allure / Haunting / Rupturing / Dark Paths / Suffering / Collection / Obligation / Requisition / Acquisition\] · Word, Possession, Detachment, Allure, Haunting, Rupturing, Dark, Paths, Suffering, Collection, Obligation, Requisition, Acquisition, components · request |
| event\_say · 34 | e.message:findi("possession") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L35) Estate, Unrest, Castle, Mistmoore, Words, Possession, merchant, charred, barbed, dagger, reward · request, gratitude, conflict |
| event\_say · 36 | e.message:findi("haunting") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L37) Estate, Unrest, Castle, Mistmoore, Words, Haunting, merchant, dagger, jasper, chips, given · request |
| event\_say · 38 | e.message:findi("collection") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L39) Two, Words, Collection, Beza, Eye, Kor, Caza, Guk, darkness, possess, obtain, amber, globe · request |
| event\_say · 40 | e.message:findi("words of") or e.message:findi("possession") or e.message:findi("detachment") or e.message:findi("allure") or e.message:findi("haunting") or e.message:findi("rupturing") or e.message:findi("dark paths") or e.message:findi("suffering") or e.message:findi("collection") or e.message:findi("obligation") or | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tempi.lua#L41) Ask, question, another, answer, sister, held |
| event\_trade · 47 | Charred Dagger #7036 + Bloodstone #10019 + Barbed Bone Chips #10516 + Barbed Bone Chips #10516 | necro\_word\_reward necro\_word\_reward e, 11815 |
| event\_trade · 49 | Ebon Dagger #7037 + Jasper #10020 + Dark Bone Chips #10518 + Dark Bone Chips #10518 | necro\_word\_reward necro\_word\_reward e, 11836 |
| event\_trade · 51 | Sphere of Unrest #10520 + Eye of Kor #10524 + Amber #10022 | necro\_word\_reward necro\_word\_reward e, 11858 |
| event\_trade · 53 | Globe of Fear #10521 + Eye of Guk #10526 + Jade #10023 | necro\_word\_reward necro\_word\_reward e, 11864 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04095

**X-Ta Timpi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua)

NPC candidates 40001

**Inputs** · hail / sisters dark / lore of death \| hid \| words \| word / components / tasks \| reward / detachment / rupturing / requisition / suffering / words of \| possession \| detachment \| allure \| haunting \| rupturing \| dark paths \| suffering \| collection \| obligation \| requisition \| acquisition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| necro\_word\_reward · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua#L6) Accept, quested, reward, thanks, spell, sword · gratitude |
| necro\_word\_reward · - | — | SummonItem variable item\_id |
| necro\_word\_reward · - | — | Faction The Dead #239 10 |
| necro\_word\_reward · - | — | Faction Queen Cristanos Thex #303 10 |
| necro\_word\_reward · - | — | Faction King Naythox Thex #278 -10 |
| necro\_word\_reward · - | — | Faction Keepers of the Art #275 -10 |
| necro\_word\_reward · - | — | Faction Eldritch Collective #245 -10 |
| necro\_word\_reward · - | — | Faction Primordial Malice #1522 -10 |
| necro\_word\_reward · - | — | AddEXP 62000 |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua#L19) \[Sisters Dark / Necromancy\] · Sisters, Dark, Necromancy, Art, Bonded, faithful, heart, serve, three, beat |
| event\_say · 20 | e.message:findi("sisters dark") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua#L21) \[Lore of Death / the Dead\] · Sisters, Dark, Keepers, Dread, Lore, Death, Join, Dead, research, shadowed, serve, three · conflict |
| event\_say · 22 | e.message:findi("lore of death") or e.message:findi("hid") or e.message:lower() == "words" or e.message:lower() == "word" | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua#L23) \[components\] · Words, components, research, tomes |
| event\_say · 24 | e.message:findi("components") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua#L25) \[tasks / reward\] · Words, components, research, perform, return, reward · request, gratitude |
| event\_say · 26 | e.message:findi("tasks") or e.message:findi("reward") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua#L27) \[Word / Possession / Detachment / Allure / Haunting / Rupturing / Dark Paths / Suffering / Collection / Obligation / Requisition / Acquisition\] · Word, Possession, Detachment, Allure, Haunting, Rupturing, Dark, Paths, Suffering, Collection, Obligation, Requisition, Acquisition, components · request |
| event\_say · 28 | e.message:findi("detachment") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua#L29) Estate, Unrest, Castle, Mistmoore, Words, Detachment, merchant, charred, dagger, reward, blood · request, gratitude, conflict |
| event\_say · 30 | e.message:findi("rupturing") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua#L31) Estate, Unrest, Castle, Mistmoore, Words, Rupturing, festering, merchant, jasper, cloak, given · request |
| event\_say · 32 | e.message:findi("requisition") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua#L33) Plane, Fear, Eye, Fright, Stone, Wraith, Words, Requisition, merchant, given, pearl · request |
| event\_say · 34 | e.message:findi("suffering") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua#L35) Befallen, Iced, Bone, Chips, Globe, Fear, Star, Rose, Quartz, Words, Suffering, merchant, spectres, given · request |
| event\_say · 36 | e.message:findi("words of") or e.message:findi("possession") or e.message:findi("detachment") or e.message:findi("allure") or e.message:findi("haunting") or e.message:findi("rupturing") or e.message:findi("dark paths") or e.message:findi("suffering") or e.message:findi("collection") or e.message:findi("obligation") or | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Timpi.lua#L37) Ask, question, another, answer, sister, held |
| event\_trade · 43 | Charred Dagger #7036 + Bloodstone #10019 + Dull Bone Chips #10517 + Dull Bone Chips #10517 | necro\_word\_reward necro\_word\_reward e, 11835 |
| event\_trade · 45 | Festering Cloak #1343 + Jasper #10020 + Ebon Wand #10515 + Ebon Wand #10515 | necro\_word\_reward necro\_word\_reward e, 11837 |
| event\_trade · 47 | Eye of Fright #13151 + Wraithstone #10298 + Pearl #10024 | necro\_word\_reward necro\_word\_reward e, 11865 |
| event\_trade · 49 | Globe of Fear #10521 + Star Rose Quartz #10021 + Iced Bone Chips #10519 + Iced Bone Chips #10519 | necro\_word\_reward necro\_word\_reward e, 11851 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04096

**X-Ta Tompi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua)

NPC candidates 40002

**Inputs** · hail / sisters dark / lore of death \| hid \| words \| word / components / tasks \| reward / allure / dark paths / acquisition / obligation / words of \| possession \| detachment \| allure \| haunting \| rupturing \| dark paths \| suffering \| collection \| obligation \| requisition \| acquisition

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| necro\_word\_reward · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua#L6) Accept, quested, reward, thanks, spell, sword · gratitude |
| necro\_word\_reward · - | — | SummonItem variable item\_id |
| necro\_word\_reward · - | — | Faction The Dead #239 10 |
| necro\_word\_reward · - | — | Faction Queen Cristanos Thex #303 10 |
| necro\_word\_reward · - | — | Faction King Naythox Thex #278 -10 |
| necro\_word\_reward · - | — | Faction Keepers of the Art #275 -10 |
| necro\_word\_reward · - | — | Faction Eldritch Collective #245 -10 |
| necro\_word\_reward · - | — | Faction Primordial Malice #1522 -10 |
| necro\_word\_reward · - | — | AddEXP 62000 |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua#L19) \[Sisters Dark / Necromancy\] · Sisters, Dark, Necromancy, Art, Bonded, faithful, heart, serve, three, beat |
| event\_say · 20 | e.message:findi("sisters dark") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua#L21) \[Lore of Death / the Dead\] · Sisters, Dark, Keepers, Dread, Lore, Death, Join, Dead, research, shadowed, serve, three · conflict |
| event\_say · 22 | e.message:findi("lore of death") or e.message:findi("hid") or e.message:lower() == "words" or e.message:lower() == "word" | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua#L23) \[components\] · Words, components, research, tomes |
| event\_say · 24 | e.message:findi("components") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua#L25) \[tasks / reward\] · Words, components, research, perform, return, reward · request, gratitude |
| event\_say · 26 | e.message:findi("tasks") or e.message:findi("reward") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua#L27) \[Word / Possession / Detachment / Allure / Haunting / Rupturing / Dark Paths / Suffering / Collection / Obligation / Requisition / Acquisition\] · Word, Possession, Detachment, Allure, Haunting, Rupturing, Dark, Paths, Suffering, Collection, Obligation, Requisition, Acquisition, components · request |
| event\_say · 28 | e.message:findi("allure") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua#L29) Estate, Unrest, Charred, Pearl, Castle, Mistmoore, Words, Allure, merchant, reward, blood, stone, ruby · request, gratitude, conflict |
| event\_say · 30 | e.message:findi("dark paths") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua#L31) Estate, Unrest, Guk, Eye, Urd, Star, Rose, Quartz, Words, Dark, Paths, darkness, merchant, given · request |
| event\_say · 32 | e.message:findi("acquisition") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua#L33) Plane, Fear, Fetid, Skin, Scare, Straw, Turmoil, Wart, Words, Acquisition, merchant, given, pearl · request |
| event\_say · 34 | e.message:findi("obligation") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua#L35) Guk, Eye, Jin, Globe, Fear, Words, Obligation, merchant, spectres, given, stone, jade · request |
| event\_say · 36 | e.message:findi("words of") or e.message:findi("possession") or e.message:findi("detachment") or e.message:findi("allure") or e.message:findi("haunting") or e.message:findi("rupturing") or e.message:findi("dark paths") or e.message:findi("suffering") or e.message:findi("collection") or e.message:findi("obligation") or | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriaka/X-Ta_Tompi.lua#L37) Ask, question, another, answer, sister, held |
| event\_trade · 43 | Charred Pearl #10083 + Ruby #10035 + Wand #14160 + Bloodstone #10019 | necro\_word\_reward necro\_word\_reward e, 11829 |
| event\_trade · 45 | Sphere of Unrest #10520 + Eye of Urd #10523 + Star Rose Quartz #10021 | necro\_word\_reward necro\_word\_reward e, 11850 |
| event\_trade · 47 | Fetid Skin #13150 + Scare Straw #13152 + Turmoil Warts #8331 + Pearl #10024 | necro\_word\_reward necro\_word\_reward e, 11866 |
| event\_trade · 49 | Globe of Fear #10521 + Eye of Jin #10525 + Jade #10023 | necro\_word\_reward necro\_word\_reward e, 11863 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

