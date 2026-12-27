# North Freeport · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a greater spirit](#i02192) · [a greater spirit](#i02193) · [a minnow](#i02194) · [Arem Ulosia](#i02150) · [Bondl Felligan](#i02151) · [Caskin Marsheart](#i02152) · [Celsar Vestagon](#i02153) · [Edwardian Holyblade](#i02154) · [Eestyana Naestra](#i02155) · [Elder Spirit of Might](#i02144) · [Elder Spirit of Patience](#i02145) · [Elder Spirit of Perseverance](#i02146) · [Elder Spirit of Understanding](#i02147) · [Elder Spirit of Wisdom](#i02148) · [Falia Frikniller](#i02156) · [Felisity Starbright](#i02157) · [Genniau Noghce](#i02158) · [Gern Tassel](#i02159) · [Ghonic Erharn](#i02160) · [Groflah Steadirt](#i02161) · [Guard Willia](#i02162) · [Gubbly Gippledo](#i02149) · [Gygus Remnara](#i02163) · [Jemoz Lerkarson](#i02164) · [Kalatrina Plossen](#i02165) · [Lanis Herion](#i02166) · [Marus Kemson](#i02167) · [Merko Quetalis](#i02168) · [Nashia Lanseb](#i02169) · [Onytir Seavin](#i02170) · [Palious Jarten](#i02171) · [player](#i02195) · [Plur Etinu](#i02172) · [Rashinda Elore](#i02173) · [Salinsa Delfdosan](#i02174) · [Sentry Andlin](#i02175) · [Sentry Boris](#i02176) · [Sentry Gallius](#i02177) · [Sentry Janeal](#i02178) · [Sentry Meighan](#i02179) · [Sentry Theo](#i02180) · [Sentry Warren](#i02181) · [Serna Tasknon](#i02182) · [Sir Artanis](#i02183) · [Sir Willam](#i02184) · [Sten Harnak](#i02185) · [Svinal Wyspin](#i02186) · [Theron Rolius](#i02187) · [Tholius Quey](#i02188) · [Thurion Desius](#i02189) · [Ton Twostring](#i02190) · [Valeron Dushire](#i02191)

## I02192

**a greater spirit** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua)

NPC candidates 8117

**Inputs** · hail / i follow justice / i follow fear / i follow war / i follow hate / i follow honor / trust / true spirits / very few / wisps of consciousness / i will walk the path \| path of the heyokah / heyokah

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L6) \[Justice / War / Honor / Fear / Hate\] · Justice, War, Honor, Fear, Hate, follow, shaman · greeting, question |
| event\_say · 7 | e.message:findi("i follow justice") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L8) Tribunal, North, Farewell, follower, speaking, brother, served, best · directions |
| event\_say · 9 | e.message:findi("i follow fear") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L10) speaking, brother, served, best, next · variable |
| event\_say · 11 | e.message:findi("i follow war") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L12) speaking, brother, served, best, next · variable |
| event\_say · 13 | e.message:findi("i follow hate") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L14) speaking, brother, served, best, next · variable |
| event\_say · 15 | e.message:findi("i follow honor") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L16) \[Trust / true spirits / Heyokah\] · Trust, Rather, Individuals, Heyokah, important, reverence, together, achieve, balance · standing |
| event\_say · 17 | e.message:findi("trust") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L18) Trust, dissatisfied, effectively, maintaining, confidence, themselves · standing |
| event\_say · 19 | e.message:findi("true spirits") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L20) \[very few / wisps of consciousness\] · However, Everfrost, consciousness, difficult, emptiness, powerful, universe · trade |
| event\_say · 21 | e.message:findi("very few") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L22) \[Heyokah\] · Heyokah, Bondl, Whether, reluctantly, existence, important, patience, personal · directions, standing |
| event\_say · 23 | e.message:findi("wisps of consciousness") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L24) personification, understanding, difficult, endurance, consumed · hunt |
| event\_say · 25 | e.message:findi("i will walk the path") or e.message:findi("path of the heyokah") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L26) Heyokah, First, Erud's, Crossing, Kerrans, Ooglyn, pilgrimage, patience, remember, contact, learned · request, standing • signal a\_greater\_spirit\_ · 8118, 0 • AddEXP 1000 • depop |
| event\_say · 30 | e.message:findi("heyokah") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit.lua#L31) \[path of the Heyokah\] · Heyokah, counterparts, individuals, accomplish, grudgingly, contracts · directions, standing, question • SummonItem Opaque Gem #1666 |
| event\_signal · 37 | e.signal == 0 | depop |

## I02193

**a greater spirit** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua)

NPC candidates 8117

**Inputs** · hail / i follow justice / i follow fear / i follow war / i follow hate / i follow honor / trust / true spirits / very few / wisps of consciousness / i will walk the path \| path of the heyokah / heyokah

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L6) \[true spirits / trust / Heyokah\] · Bondl's, Heyokah, intentions, regardless, understand, brother, spirits · standing |
| event\_say · 7 | e.message:findi("i follow justice") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L8) \[Trust / true spirits / Heyokah\] · Trust, Rather, Individuals, Heyokah, important, reverence, together, achieve, balance · standing |
| event\_say · 9 | e.message:findi("i follow fear") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L10) speaking, brother, served, best, next · variable |
| event\_say · 11 | e.message:findi("i follow war") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L12) speaking, brother, served, best, next · variable |
| event\_say · 13 | e.message:findi("i follow hate") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L14) speaking, brother, served, best, next · variable |
| event\_say · 15 | e.message:findi("i follow honor") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L16) \[Trust / true spirits / Heyokah\] · Trust, Rather, Individuals, Heyokah, important, reverence, together, achieve, balance · standing |
| event\_say · 17 | e.message:findi("trust") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L18) Trust, dissatisfied, effectively, maintaining, confidence, themselves · standing |
| event\_say · 19 | e.message:findi("true spirits") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L20) \[very few / wisps of consciousness\] · However, Everfrost, consciousness, difficult, emptiness, powerful, universe · trade |
| event\_say · 21 | e.message:findi("very few") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L22) \[Heyokah\] · Heyokah, Bondl, Whether, reluctantly, existence, important, patience, personal · directions, standing |
| event\_say · 23 | e.message:findi("wisps of consciousness") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L24) personification, understanding, difficult, endurance, consumed · hunt |
| event\_say · 25 | e.message:findi("i will walk the path") or e.message:findi("path of the heyokah") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L26) Heyokah, First, Erud's, Crossing, Kerrans, Ooglyn, pilgrimage, patience, remember, contact, learned · request, standing • signal a\_greater\_spirit · 8117, 0 • AddEXP 1000 • depop |
| event\_say · 30 | e.message:findi("heyokah") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_greater_spirit_.lua#L31) \[path of the Heyokah\] · Heyokah, counterparts, individuals, accomplish, grudgingly, contracts · directions, standing, question • SummonItem Opaque Gem #1666 |
| event\_signal · 37 | e.signal == 0 | depop |

## I02194

**a minnow** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_minnow.lua)

NPC candidates 8000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Jar of Liquid #13861 | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/a_minnow.lua#L6) Knights, Truth, attempting, tolerate, darted, people, catch • SummonItem pool Jar of Liquid #13861 \| Fish in a Jar #13862 • Faction Knights of Truth #281 -2 • Faction Dismal Rage #271 1 • Faction The Freeport Militia #330 1 • Faction Priests of Marr #362 -2 • Faction Steel Warriors #311 -2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02150

**Arem Ulosia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Arem_Ulosia.lua)

NPC candidates 8034

**Inputs** · hail / camlend / yes / gem / others

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:HasItem(69960) → e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Arem_Ulosia.lua#L5) interesting, beads, looks, hand · question · variable |
| event\_say · 3>6 | player:HasItem(69960) → e.message:findi("camlend") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Arem_Ulosia.lua#L7) Camlend, Qeynos · question |
| event\_say · 3>8 | player:HasItem(69960) → e.message:findi("yes") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Arem_Ulosia.lua#L9) \[special gems\] · Freeport, seeking, special, brings, beads, gems · question · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Arem_Ulosia.lua#L9) special, gems |
| event\_say · 3>10 | player:HasItem(69960) → e.message:findi("gem") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Arem_Ulosia.lua#L11) \[looking for others\] · You're, looking, sockets, watches, welcome, inside · greeting, question · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Arem_Ulosia.lua#L11) looking, others |
| event\_say · 3>13 | player:HasItem(69960) → e.message:findi("others") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Arem_Ulosia.lua#L14) jewels, cause, heard, city, head · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02151

**Bondl Felligan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Bondl_Felligan.lua)

NPC candidates 8003

**Inputs** · hail / you can buy booze

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Bondl_Felligan.lua#L6) Bah, Leave, certainly, nothin', loudly, burps, face · standing, conflict |
| event\_say · 7 | e.message:findi("you can buy booze") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Bondl_Felligan.lua#L8) completely, suddenly, becomes, shaman, sober • [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Bondl_Felligan.lua#L10) Meet, Jade, Tiger, Den, 66, 62, location, upstairs, greater, spirits, waiting |
| event\_trade · 17 | Tiny Gem #1665 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Bondl_Felligan.lua#L18) merchants, fortune, sellin', thanks, drink · gratitude, conflict • [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Bondl_Felligan.lua#L23) conditional, kindness, approve, buyin', drinks · trade, question • Faction Truespirit #404 100 • AddEXP 1000 • spawn2 a\_greater\_spirit · 8117, 0, 0, 62, 66, 32.1, 508 • spawn2 a\_greater\_spirit\_ · 8118, 0, 0, 67, 103, 32.1, 508 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02152

**Caskin Marsheart** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Caskin_Marsheart.lua)

NPC candidates 8068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18747) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Caskin_Marsheart.lua#L11) Marsheart's, Chords, Caskin, Marsheart, beautiful, inventory, surrounds, bearings, training · greeting |
| event\_trade · 21 | Tattered Note #18747 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Caskin_Marsheart.lua#L22) welcome, guild, let's, tunic, work · greeting • SummonItem Colorfully Patched Tunic\* #13571 • Faction League of Antonican Bards #284 100 • Faction Knights of Truth #281 15 • Faction Guards of Qeynos #262 15 • Faction Ring of Scale #304 -5 • Faction Mayong Mistmoore #285 -5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02153

**Celsar Vestagon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Celsar_Vestagon.lua)

NPC candidates 8042

**Inputs** · hail / minnows of marr / piranha

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Celsar_Vestagon.lua#L4) \[minnows of marr\] · Truthbringer, Celsar, Vestagon, Mithaniel, Marr, upholder, minnows, cleric, faith, guide · question |
| event\_say · 5 | e.message:findi("minnows of marr") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Celsar_Vestagon.lua#L6) \[eradicate the piranha\] · Marr, Minnow, Hall, Truth, Unfortunately, Due, assistance, beautiful, eradicate, concerns, recently |
| event\_say · 7 | e.message:findi("piranha") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Celsar_Vestagon.lua#L8) Marr, Hall, Truth, Fill, You'd, surrounding, combine, piranha, waters, fewer · directions • SummonItem Empty Fish Sack #17936 |
| event\_trade · 16 | Sack of Piranha #13872 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Celsar_Vestagon.lua#L17) Marr, Minnow, flourishing, greater, chance, reward, done · request, gratitude • Faction Knights of Truth #281 20 • Faction Priests of Marr #362 4 • Faction The Freeport Militia #330 -3 • Faction Dismal Rage #271 -3 • Faction Steel Warriors #311 2 • AddEXP 200 • GiveCash 23, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02154

**Edwardian Holyblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Edwardian_Holyblade.lua)

NPC candidates 8015

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Edwardian_Holyblade.lua#L6) Edwardian, Holyblade, Marr, Mithaniel, devoted, paladin, blade, glory, noble · greeting · variable |
| event\_trade · 11 | Tattered Note #18737 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Edwardian_Holyblade.lua#L12) thanks · gratitude • SummonItem Faded Purple Tunic\* #13554 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02155

**Eestyana Naestra** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Eestyana_Naestra.lua)

NPC candidates 8050

**Inputs** · hail / militia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Eestyana_Naestra.lua#L9) Hall, Truth, Mithaniel, Marr, interest, knights, priests, welcome, faith · directions, greeting |
| event\_say · 10 | e.message:findi("militia") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Eestyana_Naestra.lua#L11) Freeport, Militia, Sir, Lucan, Lere, Hall, Truth, Knights, self-proclaimed, mercenaries, commanded, honorable, convicts |
| hall\_of\_truth\_faction · - | — | Faction Knights of Truth #281 10 |
| hall\_of\_truth\_faction · - | — | Faction Dismal Rage #271 -15 |
| hall\_of\_truth\_faction · - | — | Faction The Freeport Militia #330 -15 |
| hall\_of\_truth\_faction · - | — | Faction Priests of Marr #362 10 |
| hall\_of\_truth\_faction · - | — | Faction Steel Warriors #311 10 |
| event\_trade · 26 | Note #18822 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Eestyana_Naestra.lua#L27) Hall, Truth, Theron, interference, avoided, service, member, reward · request, gratitude • SummonItem Spell: Courage\* #9985 • hall\_of\_truth\_faction hall\_of\_truth\_faction e • AddEXP 500 • GiveCash 9, 0, 0, 0 |
| event\_trade · 33 | Note to Eestyana #6537 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Eestyana_Naestra.lua#L34) \[Militia\] · Karana, Bertoxxulous, Militia, Stay, Freeport, immediately, infiltrated, information, followers, journey's · directions, gratitude, trade • SummonItem pool Rusty Morning Star #6016 \| Prayer Beads #13296 \| Small Lantern #13003 • hall\_of\_truth\_faction hall\_of\_truth\_faction e • AddEXP 1000 • GiveCash 0, 0, 0, 1 |
| event\_trade · 40 | Tattered Note #18735 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Eestyana_Naestra.lua#L41) Truthbringer, Marr, Wear, welcomes, yourself, conduct, pride, tunic • SummonItem Faded Purple Tunic\* #13554 • Faction Knights of Truth #281 100 • Faction Dismal Rage #271 -15 • Faction The Freeport Militia #330 -15 • Faction Priests of Marr #362 20 • Faction Steel Warriors #311 10 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02144

**Elder Spirit of Might** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Elder_Spirit_of_Might.lua)

NPC candidates 8124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal==1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Elder_Spirit_of_Might.lua#L5) remember, forgive, risked, saving, shaman · question |
| event\_spawn · - | — | set\_timer "setapp", 1000 |
| event\_timer · - | — | SetAppearance 3 |

## I02145

**Elder Spirit of Patience** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Elder_Spirit_of_Patience.lua)

NPC candidates 8126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "setapp", 1000 |
| event\_timer · - | — | SetAppearance 3 |

## I02146

**Elder Spirit of Perseverance** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Elder_Spirit_of_Perseverance.lua)

NPC candidates 8119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal==1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Elder_Spirit_of_Perseverance.lua#L5) Turn, greatness, steadfast, heyokah, spirits, wasichu · request |

## I02147

**Elder Spirit of Understanding** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Elder_Spirit_of_Understanding.lua)

NPC candidates 8120

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Elder_Spirit_of_Understanding.lua#L3) Spirit, Patience, Discord, collective, influences, strength, failing, dismal · request |

## I02148

**Elder Spirit of Wisdom** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Elder_Spirit_of_Wisdom.lua)

NPC candidates 8125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal==1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Elder_Spirit_of_Wisdom.lua#L5) understand, blessings, thousand, heyokah, respect · gratitude |
| event\_spawn · - | — | set\_timer "setapp", 1000 |
| event\_timer · - | — | SetAppearance 3 |

## I02156

**Falia Frikniller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Falia_Frikniller.lua)

NPC candidates 8103

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Falia_Frikniller.lua#L4) Aye, Anyway, Freeport, Wow, Rivervale, That's, Falia's, Foot, Combs, Footwear, Safe, beautiful, anything, business · greeting, trade, question |
| event\_trade · 11 | Letter to Falia #18925 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Falia_Frikniller.lua#L12) Heh, Bah, Knowing, Grenny, grandfather's, delivering, necklace, probably, already · request, gratitude, conflict, question • SummonItem Broken Heirloom Necklace #13159 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02157

**Felisity Starbright** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Felisity_Starbright.lua)

NPC candidates 8102

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Felisity_Starbright.lua#L4) League, Antonican, Bards, Ton, Twostring, delivering, interested, helping, mail, talk · greeting · variable |
| event\_trade · 11 | Bardic Letter (Freeport) #18158 or Bardic Letter (Freeport) #18157 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Felisity_Starbright.lua#L12) Incoming, troubles, gold, mail · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 1550 • GiveCash 0, 0, eq.ChooseRandom(6,7,8,9), 0 |
| event\_trade · 21 | Bardic Letter (Freeport) #18159 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Felisity_Starbright.lua#L22) Incoming, troubles, gold, mail · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 1550 • GiveCash 0, 0, eq.ChooseRandom(8,9,10,11,12), 0 |
| event\_trade · 31 | Bardic Letter (Freeport) #18155 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Felisity_Starbright.lua#L32) Incoming, troubles, gold, mail · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 1550 • GiveCash 0, 0, eq.ChooseRandom(11,12,13,14,15), 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02158

**Genniau Noghce** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua)

NPC candidates 8104

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Genniau_Noghce.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02159

**Gern Tassel** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Gern_Tassel.lua)

NPC candidates 8014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Full Muffin Crate #1839 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Gern_Tassel.lua#L7) obviously, business, promised, muffins, payment • GiveCash 0, 0, 6, 0 • Faction Coalition of Tradefolk #229 2 • Faction Knights of Truth #281 2 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02160

**Ghonic Erharn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Ghonic_Erharn.lua)

NPC candidates 8039

**Inputs** · hail / healing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Ghonic_Erharn.lua#L3) Erollisi, Marr, Temple, Mithaniel, healing, passion, require, curing, strong |
| event\_say · 4 | e.message:findi("healing") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Ghonic_Erharn.lua#L5) Plur, Etinu, somewhere, wounded, duty, seek · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02161

**Groflah Steadirt** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Groflah_Steadirt.lua)

NPC candidates 8001

**Inputs** · hail / ariska zimel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Groflah_Steadirt.lua#L7) Certainly, Groflah's, Forge, adventurer, deserves, hardened, yourself, prowess · greeting |
| event\_say · 8 | e.message:findi("ariska zimel") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Groflah_Steadirt.lua#L9) Zimel, busy, mean, talk · standing |
| event\_trade · 16 | Sealed Letter #18820 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Groflah_Steadirt.lua#L17) Steel, Warrior, Rivervale, Commonlands, Larn, Brugal, possession, craftsmen, engraved, believe, workers · request, directions • AddEXP 100 |
| event\_trade · 20 | Reward Raw Short Sword #13919 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Groflah_Steadirt.lua#L21) sharpen, better, blade, heard, fray • SummonItem Groflah's Stoutbite #5418 • Faction Coalition of Tradefolk #229 10 • Faction Knights of Truth #281 10 • Faction Merchants of Qeynos #291 10 • Faction Coalition of Tradefolk Underground #336 10 • AddEXP 500 |
| event\_trade · 29 | Tattered Flier #18818 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Groflah_Steadirt.lua#L30) Zimel's, Blades, Hmmm, Meet, Seafarer's, sequence, hanging, entire, gutted, inside · request, directions, trade, question • SummonItem Tattered Flier #18818 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02162

**Guard Willia** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Guard_Willia.lua)

NPC candidates 383270, 8110

**Inputs** · hail / freeport militia / why are you here / merko to forgive

Source text matches [T01178](../../zones/freportn/t-freportn.md#t01178). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02149

**Gubbly Gippledo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Gubbly_Gippledo.lua)

NPC candidates 8017, 8111

**Inputs** · hail / trouble / story / went terribly wrong / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Gubbly_Gippledo.lua#L4) \[trouble\] · trouble, afraid, friend, mood, talk · greeting |
| event\_say · 5 | e.message:findi("trouble") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Gubbly_Gippledo.lua#L6) \[story\] · nothing, afraid, really, story |
| event\_say · 7 | e.message:findi("story") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Gubbly_Gippledo.lua#L8) \[went terribly wrong\] · Shin, Master, Grubbus, Gukta, Freeport, Paladins, Marr, Frogloks, South, friendship, accepted, generous, selected, terribly · directions |
| event\_say · 9 | e.message:findi("went terribly wrong") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Gubbly_Gippledo.lua#L10) \[help\] · Soon, God, necromancer, completely, dispatched, surrounded, attempted |
| event\_say · 11 | e.message:findi("help") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Gubbly_Gippledo.lua#L12) However, South, Gukta's, Truthbringer, Oasis, disrespect, specially, addition, identify, intended · directions |
| event\_trade · 19 | ? #55030 + ? #55029 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/%2523Gubbly_Gippledo.lua#L20) Magnificent, Paladin, Marr, Marr's, Gukta, Bibsy, Gakdoo, Shin, Knights, Farewell, compensated, components, dedication, individual · request, gratitude · variable • SummonItem ? #55032 • SummonItem ? #55031 • Faction Citizens of Gukta #1719 2 • Faction Guktan Elders #1718 2 • Faction High Council of Gukta #1716 2 • Faction Lorekeepers of Gukta #1717 2 • Faction Protectors of Gukta #1709 2 • AddEXP 4000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02163

**Gygus Remnara** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Gygus_Remnara.lua)

NPC candidates 8037

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Gygus_Remnara.lua#L6) Temple, Marr, Gygus, Remnara, High, Sentinel, Sentries, Passion, Priests, paladins, welcomes, protect, charge, within |
| event\_trade · 13 | Tattered Note #18738 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Gygus_Remnara.lua#L14) Sentries, Passion, Temple, Marr, Wear, Mithaniel, Erollisi, protectors, remember, deities, priests, welcome · directions, greeting • SummonItem Faded Purple Tunic\* #13554 • Faction Priests of Marr #362 100 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02164

**Jemoz Lerkarson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Jemoz_Lerkarson.lua)

NPC candidates 8049

**Inputs** · hail / fallen knight / true organizer / devoted to truth / crush the freeport militia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Jemoz_Lerkarson.lua#L7) \[devoted to truth\] · Bless, Hall, Truth, Truthbringer, blessings, righteous, assemble, converts, deities · greeting |
| event\_say · 8 | e.message:findi("fallen knight") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Jemoz_Lerkarson.lua#L9) \[crush the Freeport Militia\] · Sir, Lucan, Lere, Freeport, Militia, Truth, organizer, beside, d'lere, fallen, knight |
| event\_say · 10 | e.message:findi("true organizer") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Jemoz_Lerkarson.lua#L11) Captain, Hazran, Freeport, Militia, Lucan, relegating, commander, collapse, together, brutes · request, directions, gratitude |
| event\_say · 12>13 | e.message:findi("devoted to truth") → fac \< 5 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Jemoz_Lerkarson.lua#L14) \[fallen knight / crush the Freeport Militia\] · Marr, Freeport, Truthbringer, Militia, followed, welcome, begins, fallen, knight · greeting • CastSpell 11, player.ID |
| event\_say · 12>16 | e.message:findi("devoted to truth") → otherwise | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Jemoz_Lerkarson.lua#L17) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 19>20 | e.message:findi("crush the freeport militia") → fac \< 5 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Jemoz_Lerkarson.lua#L21) Marr, Slay, Thieves, depravity, murderers, darkness, deserve, militia · request, hunt, gratitude, greeting, conflict |
| event\_say · 19>22 | e.message:findi("crush the freeport militia") → otherwise | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Jemoz_Lerkarson.lua#L23) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_trade · 31 | Damaged Militia Helm #13921 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Jemoz_Lerkarson.lua#L32) \[true organizer\] · Excellent, Truthbringer, followers, organizer, confront, devotion, fervent • SummonItem pool Spell: Furor #15560 \| Spell: Root #15230 \| Spell: Center #15219 \| Spell: Fear #15229 \| Spell: Invigor #15222 \| Spell: Healing #15012 • CastSpell 200, player.ID • Faction Knights of Truth #281 3 • Faction Priests of Marr #362 3 • Faction Dismal Rage #271 -10 • Faction The Freeport Militia #330 -10 • Faction Steel Warriors #311 10 • AddEXP 5000 |
| event\_trade · 42 | Human Head #12142 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Jemoz_Lerkarson.lua#L43) Lucan, Alas, Beware, Freeport, Militia, Marr, Valeron, Dushire, Knights, Truth, attempted, assault, lookout, paladin · hunt, gratitude, warning • SummonItem pool Spell: Abundant Food #15053 \| Spell: Atone #15480 \| Spell: Word of Health #15135 • Faction Knights of Truth #281 3 • Faction Priests of Marr #362 3 • Faction Dismal Rage #271 -10 • Faction The Freeport Militia #330 -10 • Faction Steel Warriors #311 10 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02165

**Kalatrina Plossen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Kalatrina_Plossen.lua)

NPC candidates 8076

**Inputs** · hail / what serve the will of the truthbringer / i serve the will of the truthbringer \| will serve the will of the truthbringer / zimel's blades

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Kalatrina_Plossen.lua#L6) \[serve the will of the Truthbringer\] · Hall, Truth, Knights, Lucan, Truthbringer, loosening, militia, welcome, d'lere, knight · directions, greeting |
| event\_say · 7 | e.message:findi("what serve the will of the truthbringer") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Kalatrina_Plossen.lua#L8) Shame, Hall, Truth, Still, Mithaniel, Marr, Truthbringer, Him, crushing, suppress, beliefs, living, built |
| event\_say · 9>10 | e.message:findi("i serve the will of the truthbringer") or e.message:findi("will serve the will of the truthbringer") → fac \< 5 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Kalatrina_Plossen.lua#L11) Stand, Say, Truth, infiltrate, prisoners, services, careful, militia · directions, warning • SummonItem Sealed Letter #18817 |
| event\_say · 9>13 | e.message:findi("i serve the will of the truthbringer") or e.message:findi("will serve the will of the truthbringer") → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Kalatrina_Plossen.lua#L14) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 16>17 | e.message:findi("zimel's blades") → fac \< 5 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Kalatrina_Plossen.lua#L18) Lucan, Soulfire, Seek, condemned, searching, building, visited, rumors · directions, question |
| event\_say · 16>19 | e.message:findi("zimel's blades") → otherwise | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Kalatrina_Plossen.lua#L20) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_trade · 28 | Tattered Flier #18818 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Kalatrina_Plossen.lua#L29) \[Zimel's Blades\] · Zimel's, Blades, Hmmmmm, Office, People, Rashinda, Freeport, remainder, happened, doesn't, existed, writing · question • Faction The Freeport Militia #330 -1 • Faction Steel Warriors #311 1 • Faction Knights of Truth #281 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02166

**Lanis Herion** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Lanis_Herion.lua)

NPC candidates 8035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02167

**Marus Kemson** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Marus_Kemson.lua)

NPC candidates 8066

Source text matches [T01186](../../zones/freportn/t-freportn.md#t01186). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02168

**Merko Quetalis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Merko_Quetalis.lua)

NPC candidates 8044

**Inputs** · hail / summoned to the hall of truth / squire / small task / token of generosity / test of truth / Who is willia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Merko_Quetalis.lua#L4) \[summoned to the Hall of Truth\] · Hall, Truth, Freeport, Militia, oppression, citizens, summoned, citizen, dealing · directions, greeting, question |
| event\_say · 5 | e.message:findi("summoned to the hall of truth") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Merko_Quetalis.lua#L6) \[squire / Test of Truth\] · Hall, Test, Truth, nobility, summoned, squires, squire, pass · question |
| event\_say · 7 | e.message:findi("squire") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Merko_Quetalis.lua#L8) \[small task\] · Squire, Being, Hall, Truth, Remember, perfectly, becoming, protect, welcome, always · greeting |
| event\_say · 9 | e.message:findi("small task") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Merko_Quetalis.lua#L10) Venture, Commonlands, Altunic, Jartin, Hand, friend, lives, noble, works, home · directions • SummonItem Note #18896 |
| event\_say · 12 | e.message:findi("token of generosity") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Merko_Quetalis.lua#L13) North, Seek, Stand, tarantulas, creature, deserts, dreaded, require · request, directions |
| event\_say · 14 | e.message:findi("test of truth") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Merko_Quetalis.lua#L15) Knights, Truth, Testimony, generosity, respected, survives, bravery, become |
| event\_say · 16 | e.message:findi("Who is willia") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Merko_Quetalis.lua#L17) Lucan, Freeport, Militia, nobility, belongs, ordered, member, niece · hunt, conflict |
| event\_trade · 24 | Spider Venom Sac #14018 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Merko_Quetalis.lua#L25) Test, Truth, tarantula, powerful, yourself, bravery, chance · request, hunt, gratitude • SummonItem Token of Bravery #12144 • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • AddEXP 100 |
| event\_trade · 34 | Token of Bravery #12144 + Token of Generosity #13865 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Merko_Quetalis.lua#L35) Inside, Victory, Remember, Send, Marr, afterlife, judgement, opponent, thoughts, across · request, directions • unique\_spawn Guard\_Willia · 8110, 0, 0, -257, 132, -17, 240 • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • AddEXP 100 |
| event\_trade · 44 | Token of Truth #13866 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Merko_Quetalis.lua#L45) Freeport, Militia, Knights, Truth, Beware, Marr, allegiance, followers, performed, despise, surely · warning • SummonItem Testimony #18828 • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • AddEXP 100 • GiveCash 0, 0, 6, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02169

**Nashia Lanseb** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Nashia_Lanseb.lua)

NPC candidates 8032

Source text matches [T01188](../../zones/freportn/t-freportn.md#t01188). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02170

**Onytir Seavin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Onytir_Seavin.lua)

NPC candidates 8109

**Inputs** · hail / riddles / story / common goal / participants

Source text matches [T01189](../../zones/freportn/t-freportn.md#t01189). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02171

**Palious Jarten** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Palious_Jarten.lua)

NPC candidates 8043

**Inputs** · hail / cure disease

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Palious_Jarten.lua#L3) \[cure disease\] · Mithaniel, Marr, Him, clerics, disease, mention, require, tribute · trade · variable |
| event\_say · 4 | e.message:findi("cure disease") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Palious_Jarten.lua#L5) 10, disease, require, coins, cost, cure · trade |
| event\_trade · 12 | gold 10 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Palious_Jarten.lua#L13) Mithaniel, Marr, brightly, valor, burn, soul • CastSpell 213, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02195

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/player.lua#L7) Genniau, Noghce, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I02172

**Plur Etinu** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Plur_Etinu.lua)

NPC candidates 8040

**Inputs** · hail / cure poison / cure disease / healing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Plur_Etinu.lua#L4) \[cure poison / cure disease / need healing\] · Queen, Love, Erollisi, Marr, Freeport, Militia, control, desires, disease, healing, welcome · greeting |
| event\_say · 5 | e.message:findi("cure poison") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Plur_Etinu.lua#L6) Queen, Passion, 3, stingers, perform, require, system, bixie |
| event\_say · 7 | e.message:findi("cure disease") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Plur_Etinu.lua#L8) affliction, portions, perform, purged, zombie |
| event\_say · 9 | e.message:findi("healing") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Plur_Etinu.lua#L10) 10, passion, require, tribute, wounds, power · trade |
| event\_trade · 17 | Zombie Skin #13074 + Zombie Skin #13074 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Plur_Etinu.lua#L18) Power, Passion, disease, purge • CastSpell 213, player.ID |
| event\_trade · 21 | Bixie Stinger #14029 + Bixie Stinger #14029 + Bixie Stinger #14029 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Plur_Etinu.lua#L22) Power, Passion, forced, poison, free • CastSpell 203, player.ID |
| event\_trade · 25 | gold 10 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Plur_Etinu.lua#L26) Erollisi, Marr, unbridled, passion, body, flow • CastSpell 17, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02173

**Rashinda Elore** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Rashinda_Elore.lua)

NPC candidates 8002

**Inputs** · hail / blades / ariska zimel / groflah steadirt / condemned

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Rashinda_Elore.lua#L3) Rashinda, Elore, Landholder, Manager, downstairs, business, discuss, clerks, direct · greeting |
| event\_say · 4 | e.message:findi("blades") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Rashinda_Elore.lua#L5) \[Ariska Zimel / condemned\] · Zimel's, Blades, Ariska, Zimel, East, Freeport, available, condemned, overnight, potential, happened · directions, question |
| event\_say · 6 | e.message:findi("ariska zimel") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Rashinda_Elore.lua#L7) Ariska, Zimel, Zimel's, Blades, Groflah, Steadirt, Mostly, disappointed, disappeared, merchandise, blacksmith, charred |
| event\_say · 8 | e.message:findi("groflah steadirt") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Rashinda_Elore.lua#L9) Groflah, Steadirt, Groflah's, Forge, Ariska, Zimel's, Freeport, Zimel, apparently, travelers, settling, dwarven, travels |
| event\_say · 10 | e.message:findi("condemned") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Rashinda_Elore.lua#L11) Ariska, Zimel's, Loud, disappearance, exploding, structure, building, rumbling |

## I02174

**Salinsa Delfdosan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua)

NPC candidates 8016

**Inputs** · hail / recruits / young cleric of house marr / recipe components / helm / bracer / armguard / boot / greave / gauntlet / breastplate / final mission / deisnak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L6) \[recruits\] · Pleasure, Lady, Salinsa, Deifdosan, House, Marr, battlefield, glorious, recruits, training, however · variable |
| event\_say · 7 | e.message:findi("recruits") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L8) \[young cleric of House Marr\] · House, Marr, assignments, adventurer, themselves, developed, gathering · gratitude, question |
| event\_say · 9 | e.message:findi("young cleric of house marr") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L10) \[recipe components\] · components, explaining, quantities, fashioned, materials · request • SummonItem Gem Encrusted Mail Kit #17259 |
| event\_say · 12 | e.message:findi("recipe components") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L13) \[want / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Freeport, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, surrounding, components, different, necessary, material · request |
| event\_say · 14 | e.message:findi("helm") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L15) 2, Bricks, Crude, Iron, Ore, 1, Leaf, Scarab, Carapace, Armadillo, Tooth, Fish, Scales, Helm · conflict • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 17 | e.message:findi("bracer") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L18) Bracers, 1, Bricks, Crude, Iron, Ore, Young, Puma, Skin, Snake, Egg, Malachite, Bracer, Ordained · directions • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 20 | e.message:findi("armguard") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L21) Armguards, Being, 2, Bricks, Crude, Iron, Ore, Giant, Fire, Beetle, Brains, 1, Lion, Mane • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 23 | e.message:findi("boot") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L24) Boots, 3, Bricks, Crude, Iron, Ore, 1, Large, Leaf, Scarab, Leg, 2, Spiderling, Eyes • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 26 | e.message:findi("greave") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L27) Pants, 4, Bricks, Crude, Iron, Ore, 1, Deathfist, Orc, Skull, Zombie, Skin, Bottle, Lion • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 29 | e.message:findi("gauntlet") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L30) Gauntlets, 3, Bricks, Crude, Iron, Ore, 1, Black, Bear, Paw, Giant, Scarab, Brain, 2 · directions • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 32 | e.message:findi("breastplate") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L33) \[final mission\] · Breastplate, Ordained, 5, Bricks, Crude, Iron, Ore, 1, Preserved, Snake, Eye, Young, Kodiak, Paw · request • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 35 | e.message:findi("final mission") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L36) \[Deisnak\] · Freeport, Militia, Things, Deisnak, delivering, newsletter, harassing, abducted, actually |
| event\_say · 37 | e.message:findi("deisnak") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L38) Deisnak, Freeport, Militia, Qeynos, Pristine, Scarab, Eyes, untouchable, newsletter, important, necessary, messages · request, gratitude |
| event\_trade · 45 | Torn Qeynos Newsletter #9931 + Pristine Scarab Eye #9932 + Pristine Scarab Eye #9932 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Salinsa_Delfdosan.lua#L46) Qeynos, messages, efforts, finally, reward, read · request, gratitude • SummonItem Mace of the Ordained #9937 • Faction Knights of Truth #281 1 • Faction Priests of Marr #362 1 • Faction Coalition of Tradefolk Underground #336 -2 • Faction The Freeport Militia #330 -2 • Faction Steel Warriors #311 1 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02175

**Sentry Andlin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Andlin.lua)

NPC candidates 8058

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Andlin.lua#L4) converse, standing, cansee, watch, love · greeting |
| event\_trade · 11 | Full Potion of Marr #12127 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Andlin.lua#L12) strength, bottle, sentry, thanks, feel · gratitude • SummonItem Part of Potion of Marr #12128 • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02176

**Sentry Boris** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Boris.lua)

NPC candidates 8057

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Boris.lua#L4) Sentry, Passion, guidance, clerics, protect, temple, within · directions |
| event\_trade · 11 | Part of Potion of Marr #12128 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Boris.lua#L12) Ahhh, energy, sentry, given, lost, next · request, gratitude • SummonItem Part of Potion of Marr #12129 • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02177

**Sentry Gallius** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Gallius.lua)

NPC candidates 8055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Gallius.lua#L4) Temple, Marr, Erollisi, Mithaniel, guidance, clerics, deities, welcome, home · directions, greeting |
| event\_trade · 11 | Part of Potion of Marr #12129 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Gallius.lua#L12) Excellent, refreshed, sentry, quite, feel, next · request • SummonItem Part of Potion of Marr #12130 • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02178

**Sentry Janeal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Janeal.lua)

NPC candidates 8056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Janeal.lua#L4) Marr, Freeport, Militia, clerics, tyranny, welcome, friend, words · directions, greeting |
| event\_trade · 11 | Part of Potion of Marr #12130 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Janeal.lua#L12) sentry, alert, quite, feel, next · request, gratitude • SummonItem Half of Potion of Marr #12131 • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02179

**Sentry Meighan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Meighan.lua)

NPC candidates 8054

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Meighan.lua#L4) Marr, defender, clerics, further, masters, nothing |
| event\_trade · 11 | Half of Potion of Marr #12131 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Meighan.lua#L12) Nothing, awaits, sentry, alert, feel, next • SummonItem Part of Potion of Marr #12132 • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02180

**Sentry Theo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Theo.lua)

NPC candidates 8053

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Theo.lua#L4) converse, masters, speak, watch |
| event\_trade · 11 | Part of Potion of Marr #12132 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Theo.lua#L12) sentry, gives, life, next • SummonItem Part of Potion of Marr #12133 • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02181

**Sentry Warren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Warren.lua)

NPC candidates 8052

**Inputs** · hail / sisterhood of erollisi

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Warren.lua#L4) Marr, knowledge, masters, passed, temple, words · directions |
| event\_say · 5 | e.message:findi("sisterhood of erollisi") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Warren.lua#L6) Sisterhood, Erollisi, Kelethin, Ocean, Tears, founders, warriors, female, island, check · greeting |
| event\_trade · 13 | Part of Potion of Marr #12133 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sentry_Warren.lua#L14) \[Sisterhood of Erollisi\] · Sentry, Xyrin, Sisterhood, Erollisi, Styria, believe, temple, speak, left, seek · directions, gratitude • SummonItem Last of Potion of Marr #12134 • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02182

**Serna Tasknon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Serna_Tasknon.lua)

NPC candidates 8038

**Inputs** · hail / join the fight / assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Serna_Tasknon.lua#L8) \[Join the fight against the Freeport Militia\] · Freeport, Militia, Join, strength, visiting, warriors, against, fooled |
| event\_say · 9 | e.message:findi("join the fight") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Serna_Tasknon.lua#L10) \[assist the Temple of Marr\] · Theron, Hall, Truth, North, Freeport, Clerics, Temple, Marr, concetrate, healthy, keeping, knights, paladin · directions, question |
| event\_say · 11>12 | e.message:findi("assist") → fac \< 5 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Serna_Tasknon.lua#L13) Potion, Marr, Sentries, Passion, Start, Sentry, Andlin, Xyrin, alphabetical, protectors, alphabet, temple, eight · request • SummonItem Full Potion of Marr #12127 |
| event\_say · 11>15 | e.message:findi("assist") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Serna_Tasknon.lua#L16) correct, further, travel, worry, path · directions |
| priests\_of\_marr\_faction · - | — | Faction Priests of Marr #362 5 |
| priests\_of\_marr\_faction · - | — | Faction The Freeport Militia #330 -10 |
| priests\_of\_marr\_faction · - | — | Faction Knights of Truth #281 5 |
| event\_trade · 30 | Shark Bones #12126 + Shark Bones #12126 + Shark Bones #12126 + gold 10 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Serna_Tasknon.lua#L31) imposed, militia, oxygen, powder, weekly · gratitude, trade • SummonItem Shark Powder #12125 • priests\_of\_marr\_faction priests\_of\_marr\_faction e • AddEXP 100 |
| event\_trade · 36 | Inert Potion #13983 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Serna_Tasknon.lua#L37) Tonmerk, Unfortunately, Freeport, payment, require, agreed, desire, fierce · trade • priests\_of\_marr\_faction priests\_of\_marr\_faction e • AddEXP 100 |
| event\_trade · 41 | Empty Potion of Marr #12135 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Serna_Tasknon.lua#L42) Sentries, Passion, Ocean, Tears, Sentry, Xyrin, exceptional, performed, informed, deities, journey · request, directions • SummonItem Spell: Divine Aura #15207 • priests\_of\_marr\_faction priests\_of\_marr\_faction e • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02183

**Sir Artanis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sir_Artanis.lua)

NPC candidates 8074

**Inputs** · befallen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("befallen") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sir_Artanis.lua#L8) Valeron, Dushire, Norrath, Knights, Truth, directly, monster, putting, someday, swiftly · request, directions |
| event\_trade · 15 | Ghostly Bridle #31492 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sir_Artanis.lua#L16) valiant, beyond, horses, master, grave • SummonItem Bridle of Sir Ariam #31496 • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • AddEXP 6400 |
| event\_trade · 25 | Scroll of the Burning Dead #18474 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sir_Artanis.lua#L26) Marr, Burning, Dead, Marnek, stopped, blade · directions, question • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • AddEXP 6400 • GiveCash 10, 6, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02184

**Sir Willam** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sir_Willam.lua)

NPC candidates 8008

Source text matches [T01222](../../zones/freportn/t-freportn.md#t01222). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02185

**Sten Harnak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua)

NPC candidates 8067

**Inputs** · hail / what work / what specific test / what recipe / armguard / bracer / gauntlet / boot / helm / greave / breastplate / important task / collect some warbead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L6) \[work\] · Sten, Harnak, Virtuoso, Freeport, performance, songweaving, training, concert, studied · greeting · variable |
| event\_say · 7 | e.message:findi("what work") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L8) \[specific tests\] · determination, songweaver, completed, complete, concerts · standing |
| event\_say · 9 | e.message:findi("what specific test") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L10) \[recipes\] · Freeport, First, Songweavers, Assembly, Kit, appropriate, magically, materials, musicians, respected • SummonItem Songweavers Assembly Kit #17257 |
| event\_say · 12 | e.message:findi("what recipe") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L13) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates / want / I want to craft a helm\] · Songweavers, Platemail, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, breastplate, components, available, difficult, necessary · request |
| event\_say · 14 | e.message:findi("armguard") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L15) Armguards, 2, Bricks, Crude, Iron, Ore, 1, Preserved, Snake, Eye, Burned, Lightstone, Mead, Songweavers • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 17 | e.message:findi("bracer") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L18) 1, Brick, Crude, Iron, Ore, 2, Chunks, Meat, Black, Wolf, Skin, Cats, Eye, Agate • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 20 | e.message:findi("gauntlet") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L21) Keeping, 3, Bricks, Crude, Iron, Ore, 1, Fire, Beetle, Eye, Orc, Pawn, Pick, 2 · directions • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 23 | e.message:findi("boot") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L24) Boots, 3, Bricks, Crude, Iron, Ore, 1, Ruined, Bear, Pelt, Severed, Orc, Foot, Songweavers • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 26 | e.message:findi("helm") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L27) 2, Bricks, Crude, Iron, Ore, 1, Ruined, Wolf, Pelt, Deathfist, Pawn, Scalp, Barley, Songweavers · standing, conflict · variable • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 29 | e.message:findi("greave") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L30) Greaves, 4, Bricks, Crude, Iron, Ore, 2, Spiderling, Eyes, 1, Lion, Tail, Bottle, Grizzly · request • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 32 | e.message:findi("breastplate") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L33) \[important task\] · 5, Bricks, Crude, Iron, Ore, 1, Coyote, Skull, Snake, Bile, Enlarged, Fire, Beetle, Leg · request • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 35 | e.message:findi("important task") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L36) \[collect some warbeads\] · Orcs, Commonlands, Regardless, Obtaining, stockpiling, surrounding, increased, actually, numerous · request, question |
| event\_say · 37 | e.message:findi("collect some warbead") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L38) Orc, Chieftans, Chief, Fosloas, Diedridan, Kelleru, battlefield, companions, specific, warbeads, forward · request |
| event\_trade · 45 | Chief Fosloas Warbeads #9924 + Chief Diedridans Warbeads #9925 + Chief Kellerus Warbeads #9926 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Sten_Harnak.lua#L46) work · variable • SummonItem Etched Songweavers Longsword #9935 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02186

**Svinal Wyspin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Svinal_Wyspin.lua)

NPC candidates 8095

**Inputs** · hail / boat beacon

Source text matches [T01225](../../zones/freportn/t-freportn.md#t01225). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02187

**Theron Rolius** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Theron_Rolius.lua)

NPC candidates 8075

**Inputs** · hail / join the crusade / assist in other areas / retrieve the message / fishing duties / hunt / reef shark

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Theron_Rolius.lua#L10) \[join the crusade\] · Truthbringer, Knights, Truth, Freeport, Militia, proclaim, clerics, crusade, greater, grounds · directions, greeting · variable |
| event\_say · 11 | e.message:findi("join the crusade") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Theron_Rolius.lua#L12) \[assist in other areas\] · Freeport, Militia, Sir, Lucan, prepared, against, members, assist, bashed · gratitude |
| event\_say · 13 | e.message:findi("assist in other areas") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Theron_Rolius.lua#L14) \[retrieve the message / fishing duties\] · awaiting, delegate, retrieve, acolyte, fishing |
| event\_say · 15 | e.message:findi("retrieve the message") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Theron_Rolius.lua#L16) Venture, Commonlands, Qeynos, Hall, Truth, Eestyana, Naestra, courier, deliver, message, city, lake · request, gratitude · variable |
| event\_say · 17 | e.message:findi("fishing duties") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Theron_Rolius.lua#L18) \[reef shark / reef sharks\] · Right, Unfortunately, dangerous, sharkskin, creating, crusade, knights · hunt, question |
| event\_say · 19 | e.message:findi("hunt") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Theron_Rolius.lua#L20) Travel, Ocean, Tears, shoulders, combined, numerous, returned, require · request, directions, gratitude • SummonItem Empty Shark Sack #17937 |
| event\_say · 22 | e.message:findi("reef shark") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Theron_Rolius.lua#L23) \[hunt\] · Reef, Even, Ocean, Tears, smallest, acolyte, require, docile, sharks · hunt |
| event\_trade · 30 | Damaged Militia Helm #13921 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Theron_Rolius.lua#L31) Fantastic, appreciation, sharkskin, paladins, testing, knight • Faction Knights of Truth #281 10 • Faction Priests of Marr #362 10 • Faction Steel Warriors #311 10 • Faction Dismal Rage #271 -30 • Faction The Freeport Militia #330 -30 • AddEXP 1000 • GiveCash 0, 0, 0, eq.ChooseRandom(1,2,3) |
| event\_trade · 39 | Sack of Sharkskins #13873 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Theron_Rolius.lua#L40) Fantastic, appreciate, sharkskin, knight, shield, token · gratitude • SummonItem Sharkskin Shield #13868 • Faction Knights of Truth #281 10 • Faction Priests of Marr #362 10 • Faction Steel Warriors #311 10 • Faction Dismal Rage #271 -30 • Faction The Freeport Militia #330 -30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02188

**Tholius Quey** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Tholius_Quey.lua)

NPC candidates 8051

**Inputs** · hail / knight / crusade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Tholius_Quey.lua#L6) \[fallen knight\] · Temple, Marr, Become, another, passion, welcome, caused, defeat · hunt, greeting · variable |
| event\_say · 7 | e.message:findi("knight") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Tholius_Quey.lua#L8) \[Crusade of Tears\] · Sir, Lucan, Lere, Knight, Truth, Crusade, Tears, proclaimed, d'lere, fallen, united, ruler |
| event\_say · 9 | e.message:findi("crusade") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Tholius_Quey.lua#L10) Knights, Truth, Erollisi, Mithaniel, Marr, Ocean, Tears, Faydwer, Freeport, Sir, Lucan, Lere, unfortunate, instructed |
| event\_trade · 17 | Tattered Note #18736 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Tholius_Quey.lua#L18) Priests, Marr, Erollisi, Queen, Love, Wear, powerful, passion, welcome, taught, truly · greeting • SummonItem White and Blue Tunic\* #13556 • Faction Priests of Marr #362 100 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02189

**Thurion Desius** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Thurion_Desius.lua)

NPC candidates 8036

Source text matches [T01228](../../zones/freportn/t-freportn.md#t01228). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02190

**Ton Twostring** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Ton_Twostring.lua)

NPC candidates 8101

**Inputs** · Hail / mail \| deliver \| interested \| kelethin \| highpass \| qeynos / interested \| deliver \| kelethin \| highpass \| qeynos / kelethin / highpass / qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Ton_Twostring.lua#L6) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 7 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("kelethin") and not e.message:findi("highpass") and not e.message:findi("qeynos") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Ton_Twostring.lua#L8) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 9 | e.message:findi("interested") or (e.message:findi("deliver") and not e.message:findi("kelethin") and not e.message:findi("highpass") and not e.message:findi("qeynos")) | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Ton_Twostring.lua#L10) \[deliver / Kelethin / Highpass / Qeynos\] · Highpass, Kelethin, Qeynos, messages, deliver, mail · request, directions, question |
| event\_say · 11 | e.message:findi("kelethin") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Ton_Twostring.lua#L12) Idia, Kelethin, compensate, troubles, guild, pouch, bard · request, directions • SummonItem Pouch of Mail (Kelethin) #18167 |
| event\_say · 14 | e.message:findi("highpass") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Ton_Twostring.lua#L15) Lislia, Goldtune, Highpass, compensate, entrance, highkeep, troubles, pouch · request, directions • SummonItem Pouch of Mail (Highpass) #18156 |
| event\_say · 17 | e.message:findi("qeynos") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Ton_Twostring.lua#L18) Eve, Marsinger, Qeynos, compensate, troubles, guild, pouch, bard · request, directions • SummonItem Pouch of Mail (Qeynos) #18165 |
| reward\_delivery · - | — | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Ton_Twostring.lua#L24) interested, noteworthy, troubles, service, done · request, trade |
| reward\_delivery · - | — | Faction League of Antonican Bards #284 5 |
| reward\_delivery · - | — | Faction Knights of Truth #281 1 |
| reward\_delivery · - | — | Faction Guards of Qeynos #262 1 |
| reward\_delivery · - | — | Faction Ring of Scale #304 -1 |
| reward\_delivery · - | — | Faction Mayong Mistmoore #285 -1 |
| reward\_delivery · - | — | AddEXP 100 |
| reward\_delivery · - | — | GiveCash 0, 0, eq.ChooseRandom(8,9,10,11,12), 0 |
| event\_trade · 37 | Pouch of Mail (Freeport) #18164 | reward\_delivery reward\_delivery e |
| event\_trade · 40 | Pouch of Mail (Freeport) #18166 | reward\_delivery reward\_delivery e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02191

**Valeron Dushire** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua)

NPC candidates 8077

**Inputs** · hail / freeport militia / stop sir lucan / sir lucan / went awry / diggs duggun / hero / i accept / have all the bones

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L6) \[Freeport Militia\] · Sir, Valeron, Dushire, Knights, Truth, Mithaniel, Marr, Soon, Freeport, Militia, strength, tyranny, behind, leader |
| event\_say · 7 | e.message:findi("freeport militia") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L8) \[Sir Lucan\] · Freeport, Militia, Sir, Lucan, Lere, Jemoz, Theron, Truthbringer, against, control, nothing, respect, tyranny · standing |
| event\_say · 9 | e.message:findi("stop sir lucan") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L10) Sir, Lucan, Every, Hall, Truth, impossible, testimony, carries, destroy, militia · request, hunt |
| event\_say · 11 | e.message:findi("sir lucan") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L12) \[went awry\] · Lucan, Sir, Temple, Marr, Priests, Knights, Truth, Gygus, formidable, requested, trainers, nothing, trained |
| event\_say · 13 | e.message:findi("went awry") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L14) \[stop Sir Lucan\] · During, Norrath, Sir, Lucan, Freeport, Militia, Sentry, Dillius, Priests, Marr, Someone, mercenaries, playground, overtaken |
| event\_say · 15 | e.message:findi("diggs duggun") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L16) \[Hero\] · According, Paladin, Hero, recovered, bones, crest, tunic, lost |
| event\_say · 17 | e.message:findi("hero") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L18) \[accept\] · Kithicor, Dead, Tier, Dal, Holy, Quest, Hero's, experimented, necromantic, perverting, surrounded, attempted · request, question |
| event\_say · 19 | e.message:findi("i accept") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L20) \[have all the bones\] · Neriak, Norrath, throughout, remaining, retrieved, scattered, already · request, directions |
| event\_say · 21 | e.message:findi("have all the bones") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L22) Excellent, Holy, Knight, Ping, Fuzzlecutter, Ask, Simon, Aldicott, Marr, Commonlands, outside, western, coffin, indeed · request, standing |
| event\_trade · 29 | Tattered Note #18737 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L30) Guild, welcome, tunic · greeting • SummonItem Faded Purple Tunic\* #13554 • Faction Knights of Truth #281 100 • Faction Dismal Rage #271 -15 • Faction The Freeport Militia #330 -15 • Faction Priests of Marr #362 20 • Faction Steel Warriors #311 10 • AddEXP 100 |
| event\_trade · 39 | Dusty Old Leg Bone #6701 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L40) \[Hero\] · According, Paladin, Hero, recovered, bones, crest, tunic, lost • SummonItem Dusty Old Leg Bone #6701 |
| event\_trade · 43 | Testimony of Truth #18827 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportn/Valeron_Dushire.lua#L44) Praise, Marr, Sir, Lucan, Tribunal, Hall, Truth, Sword, Faith, Beware, righteousness, impossible, remainder, redeemed · request, gratitude, warning • SummonItem Brilliant Sword of Faith #13947 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

