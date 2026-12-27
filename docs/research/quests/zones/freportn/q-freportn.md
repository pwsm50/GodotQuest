# North Freeport · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a greater spirit](#q01379) · [a greater spirit](#q01380) · [a minnow](#q01381) · [Amber](#q01333) · [Arem Ulosia](#q01334) · [Bondl Felligan](#q01335) · [Caskin Marsheart](#q01336) · [Celsar Vestagon](#q01337) · [Edwardian Holyblade](#q01338) · [Eestyana Naestra](#q01339) · [Falia Frikniller](#q01340) · [Felisity Starbright](#q01341) · [Gern Tassel](#q01342) · [Ghonic Erharn](#q01343) · [Groflah Steadirt](#q01344) · [Guard Willia](#q01345) · [Gygus Remnara](#q01346) · [Innkeep Evelona](#q01347) · [Innkeep Palola](#q01348) · [Innkeep Rille](#q01349) · [Jemoz Lerkarson](#q01350) · [Kalatrina Plossen](#q01351) · [Lanis Herion](#q01352) · [Marus Kemson](#q01353) · [Merko Quetalis](#q01354) · [Nashia Lanseb](#q01355) · [Onytir Seavin](#q01356) · [Palious Jarten](#q01357) · [Plur Etinu](#q01358) · [Rashinda Elore](#q01359) · [Salinsa Delfdosan](#q01360) · [Sentry Andlin](#q01361) · [Sentry Boris](#q01362) · [Sentry Gallius](#q01363) · [Sentry Janeal](#q01364) · [Sentry Meighan](#q01365) · [Sentry Theo](#q01366) · [Sentry Warren](#q01367) · [Serna Tasknon](#q01368) · [Sir Artanis](#q01369) · [Sir Willam](#q01370) · [Sten Harnak](#q01371) · [Svinal Wyspin](#q01372) · [Theron Rolius](#q01373) · [Tholius Quey](#q01374) · [Thurion Desius](#q01375) · [Ton Twostring](#q01376) · [Valeron Dushire](#q01377) · [Zigg Flinn](#q01378)

## Q01379

**a greater spirit** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/a_greater_spirit.lua)

NPC candidates 98052, 8117

**Inputs** · hail / i follow justice / i follow fear / i follow war / i follow hate / i follow honor / trust / true spirits / very few / wisps of consciousness / heyokah / i will walk the path

Source text matches [T01232](../../zones/freportn/t-freportn.md#t01232). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01380

**a greater spirit** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/a_greater_spirit_.lua)

NPC candidates 8118

**Inputs** · hail / trust / true spirits / very few / wisps of consciousness / heyokah / i will walk the path

Source text matches [T01233](../../zones/freportn/t-freportn.md#t01233). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01381

**a minnow** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/a_minnow.lua)

NPC candidates 8000

Source text matches [T01234](../../zones/freportn/t-freportn.md#t01234). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01333

**Amber** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Amber.lua)

NPC candidates 8064

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() == 1 → e.message:findi("Hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Amber.lua#L4) Glyssa, Sonshaw, Academy, Arcane, Science, enchantments, enchanter, arrival, essence, outside · trade |

## Q01334

**Arem Ulosia** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Arem_Ulosia.lua)

NPC candidates 8034

**Inputs** · hail / healing

Source text matches [T01167](../../zones/freportn/t-freportn.md#t01167). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01335

**Bondl Felligan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Bondl_Felligan.lua)

NPC candidates 8003

**Inputs** · hail / you can buy booze \| shamanbondl

Source text matches [T01168](../../zones/freportn/t-freportn.md#t01168). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01336

**Caskin Marsheart** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Caskin_Marsheart.lua)

NPC candidates 8068

Source text matches [T01169](../../zones/freportn/t-freportn.md#t01169). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01337

**Celsar Vestagon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Celsar_Vestagon.lua)

NPC candidates 8042

**Inputs** · hail / minnows of marr / piranha / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Celsar_Vestagon.lua#L3) \[minnows of marr\] · Truthbringer, Celsar, Vestagon, Mithaniel, Marr, upholder, minnows, cleric, faith, guide · question |
| event\_say · 4 | e.message:findi("minnows of marr") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Celsar_Vestagon.lua#L5) \[eradicate the piranha\] · Marr, Minnow, Hall, Truth, Unfortunately, Due, assistance, beautiful, eradicate, concerns, recently |
| event\_say · 6 | e.message:findi("piranha") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Celsar_Vestagon.lua#L7) Marr, Hall, Truth, Fill, You'd, surrounding, combine, piranha, waters, fewer · directions • SummonCursorItem Empty Fish Sack #17936 |
| event\_say · 9 | e.message:findi("heal") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Celsar_Vestagon.lua#L10) Palious, Jartan, binding, require, temple, wounds, speak |
| event\_trade · 17 | Sack of Piranha #13872 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Celsar_Vestagon.lua#L18) Marr, Minnow, flourishing, greater, chance, reward, done · request, gratitude • Faction Knights of Truth #281 20 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 4 • Faction Steel Warriors #311 2 • QuestReward none · XP 200 · coin 23c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01338

**Edwardian Holyblade** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua)

NPC candidates 8015

**Inputs** · hail / training / ready to begin your tests / recipe / helm / gauntlet / greave / armguard / bracer / breastplate / boot / final test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L4) \[training\] · Edwardian, Holyblade, Marr, Mithaniel, necessary, paladins, training, devoted, paladin · greeting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("training") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L6) \[ready to begin my tests\] · Paladins, Marr, enlightenment, navigating, abilities, developed, important |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready to begin your tests") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L8) \[recipes\] · Freeport, North, Commonlands, appropriate, components, magically, materials, assembly · request, directions · variable • SummonCursorItem Lightbringers Assembly Kit #17266 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("recipe") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L11) \[Helm / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplate / want\] · Truthbringers, Helm, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplate, appropriate, collecting, components, mentioned, material · request |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L13) 2, Bricks, Crude, Iron, Ore, 1, Young, Kodiak, Paw, Ruined, Cat, Pelt, Hops, Truthbringers · warning • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L16) Sooner, Being, 3, Bricks, Crude, Iron, Ore, 1, Giant, Spider, Egg, Sack, Ruined, Bear • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L19) 4, Bricks, Crude, Iron, Ore, 1, Coyote, Pelt, Shadow, Wolf, Tibia, Bottle, Raw, Bamboo · variable • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L22) 2, Bricks, Crude, Iron, Ore, Black, Bear, Paws, 1, Short, Beer, Truthbringers, Armguards, impossible • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L25) 1, Brick, Crude, Iron, Ore, Orc, Prayer, Beads, Red, Wine, Truthbringers, Bracer, protection, assembly • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L28) \[final test\] · Truthbringer, Breastplate, 5, Bricks, Crude, Iron, Ore, 1, Young, Plains, Cat, Scalp, Puma, Skin • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L31) Boots, 3, Bricks, Crude, Iron, Ore, 1, Lion, Mane, 2, Wolf, Meats, Truthbringers, protected • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final test") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L34) Freeport, Militia, Marr, Soldiers, Pardor, commonlands, shopkeeper, dangerous, dastardly, demanding · hunt, directions, trade, question |
| event\_trade · 42 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Fefslans Bracer #9927 + Gnoosals Bracer #9928 + Walorinags Bracer #9929 + Eridals Bracer #9930 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Edwardian_Holyblade.lua#L43) Temple, Marr, unquestioned, adventures, dedication, wherever, fortune · request · variable • Faction Knights of Truth #281 25 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 5 • Faction Steel Warriors #311 2 • QuestReward Longsword of Marr #9936 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01339

**Eestyana Naestra** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Eestyana_Naestra.lua)

NPC candidates 8050

**Inputs** · hail / militia / heal

Source text matches [T01172](../../zones/freportn/t-freportn.md#t01172). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01340

**Falia Frikniller** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Falia_Frikniller.lua)

NPC candidates 8103

**Inputs** · hail

Source text matches [T01173](../../zones/freportn/t-freportn.md#t01173). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01341

**Felisity Starbright** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua)

NPC candidates 8102

**Inputs** · hail / mail / agent / silna songsmith / travis.\* tone / drizda tunesinger / dark deathsinger / marsinger / lislia goldtune / jakum webdancer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua#L3) League, Antonican, Bards, Ton, Twostring, delivering, interested, helping, mail, talk · greeting · variable |
| event\_say · 4 | e.message:findi("mail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua#L5) \[agents / interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 6 | e.message:findi("agent") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua#L7) Silna, Songsmith, Travis, Two, Tone, Drizda, Tunesinger, Dark, Deathsinger, two-tone, report |
| event\_say · 8 | e.message:findi("silna songsmith") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua#L9) Silna, Songsmith, Rivervale, lives, small, city, folk |
| event\_say · 10 | e.message:findi("travis.\* tone") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua#L11) Travis, Two, Tone, Nektulos, Neriak, two-tone, forest, scouts, city, dark |
| event\_say · 12 | e.message:findi("drizda tunesinger") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua#L13) Drizda, Tunesinger, Feerrott, Oggok, scouts, city, near, ogre |
| event\_say · 14 | e.message:findi("dark deathsinger") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua#L15) Dark, Deathsinger, Innothule, Swamp, Grobb, scouts, troll, city, near |
| event\_say · 16 | e.message:findi("marsinger") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua#L17) Postmaster, Tralyn, Marsinger, Qeynos, lives, city |
| event\_say · 18 | e.message:findi("lislia goldtune") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua#L19) Postmistress, Lislia, Goldtune, High, fortress, lives, keep |
| event\_say · 20 | e.message:findi("jakum webdancer") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua#L21) Postmaster, Jakum, Webdancer, Kelethin, lives, city |
| event\_trade · 27 | A Bardic Letter (Freeport) #18158 or A Bardic Letter (Freeport) #18155 or Bardic Letter (Freeport) #18157 or A Bardic Letter (Freeport) #18159 or A Pouch of Mail (Freeport) #18166 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Felisity_Starbright.lua#L28) Mail, Ton, Twostring, interested, troubles, front, gold, work · request, gratitude, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward none · XP 300 · coin 0c 0s math.random(1,6)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01342

**Gern Tassel** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Gern_Tassel.lua)

NPC candidates 8014

Source text matches [T01175](../../zones/freportn/t-freportn.md#t01175). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01343

**Ghonic Erharn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Ghonic_Erharn.lua)

NPC candidates 8039

**Inputs** · hail / healing

Source text matches [T01176](../../zones/freportn/t-freportn.md#t01176). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01344

**Groflah Steadirt** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Groflah_Steadirt.lua)

NPC candidates 8001

**Inputs** · hail / ariska zimel

Source text matches [T01177](../../zones/freportn/t-freportn.md#t01177). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01345

**Guard Willia** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Guard_Willia.lua)

NPC candidates 8110

**Inputs** · hail / freeport militia / why are you here / merko to forgive

Source text matches [T01178](../../zones/freportn/t-freportn.md#t01178). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01346

**Gygus Remnara** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Gygus_Remnara.lua)

NPC candidates 8037

**Inputs** · hail / heal / honored member

Source text matches [T01179](../../zones/freportn/t-freportn.md#t01179). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01347

**Innkeep Evelona** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Innkeep_Evelona.lua)

NPC candidates 8100

Source text matches [T01180](../../zones/freportn/t-freportn.md#t01180). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01348

**Innkeep Palola** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Innkeep_Palola.lua)

NPC candidates 8086

Source text matches [T01181](../../zones/freportn/t-freportn.md#t01181). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01349

**Innkeep Rille** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Innkeep_Rille.lua)

NPC candidates 8099

Source text matches [T01182](../../zones/freportn/t-freportn.md#t01182). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01350

**Jemoz Lerkarson** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua)

NPC candidates 8049

**Inputs** · hail / fallen knight / true organizer / devoted to truth / crush the freeport militia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua#L5) \[devoted to truth\] · Bless, Hall, Truth, Truthbringer, blessings, righteous, assemble, converts, deities · greeting |
| event\_say · 6 | e.message:findi("fallen knight") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua#L7) \[crush the Freeport Militia\] · Sir, Lucan, Lere, Freeport, Militia, Truth, organizer, beside, d'lere, fallen, knight |
| event\_say · 8 | e.message:findi("true organizer") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua#L9) Captain, Hazran, Freeport, Militia, Lucan, relegating, commander, collapse, together, brutes · request, directions, gratitude |
| event\_say · 10>11 | e.message:findi("devoted to truth") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua#L12) \[fallen knight / crush the Freeport Militia\] · Marr, Freeport, Truthbringer, Militia, followed, welcome, begins, fallen, knight · greeting • CastSpell 11, player.ID |
| event\_say · 10>14 | e.message:findi("devoted to truth") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua#L15) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 10>16 | e.message:findi("devoted to truth") → otherwise | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua#L17) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 19>20 | e.message:findi("crush the freeport militia") → player:GetFactionValue(NPC) \>= 100 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua#L21) Marr, Slay, Thieves, depravity, murderers, darkness, deserve, militia · request, hunt, gratitude, greeting, conflict |
| event\_say · 19>22 | e.message:findi("crush the freeport militia") → player:GetFactionValue(NPC) \>= 0 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua#L23) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 19>24 | e.message:findi("crush the freeport militia") → otherwise | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua#L25) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 0 and Damaged Militia Helm #13921 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua#L34) \[true organizer\] · Bless, Marr, Militia, Soon, organizer, continue, grateful, strength, crusade · request, hunt, gratitude • CastSpell 17, player.ID • Faction Knights of Truth #281 10 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 2 • Faction Steel Warriors #311 1 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | player:GetFactionValue(NPC) \>= 100 and Human Head #12142 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Jemoz_Lerkarson.lua#L43) Lucan, Alas, Beware, Freeport, Militia, Marr, Valeron, Dushire, Knights, Truth, attempted, assault, lookout, paladin · hunt, gratitude, warning • Faction Knights of Truth #281 20 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 4 • Faction Steel Warriors #311 2 • QuestReward pool Spell: Furor #15560 \| Spell: Root #15230 \| Spell: Center #15219 \| Spell: Fear #15229 \| Spell: Invigor #15222 \| Spell: Healing #15012 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01351

**Kalatrina Plossen** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Kalatrina_Plossen.lua)

NPC candidates 8076

**Inputs** · hail / what.\* truthbringer \| who.\* truthbringer / who.\* lucan / serve.\* truthbringer / zimel.\* blades

Source text matches [T01184](../../zones/freportn/t-freportn.md#t01184). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01352

**Lanis Herion** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Lanis_Herion.lua)

NPC candidates 8035

**Inputs** · hail / heal

Source text matches [T01185](../../zones/freportn/t-freportn.md#t01185). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01353

**Marus Kemson** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Marus_Kemson.lua)

NPC candidates 8066

Source text matches [T01186](../../zones/freportn/t-freportn.md#t01186). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01354

**Merko Quetalis** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Merko_Quetalis.lua)

NPC candidates 8044

**Inputs** · hail / summoned.\* hall.\* truth / squire / small task / token of generosity / test of truth / willia / heal

Source text matches [T01187](../../zones/freportn/t-freportn.md#t01187). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01355

**Nashia Lanseb** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Nashia_Lanseb.lua)

NPC candidates 8032

Source text matches [T01188](../../zones/freportn/t-freportn.md#t01188). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01356

**Onytir Seavin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Onytir_Seavin.lua)

NPC candidates 8109

**Inputs** · hail / riddles / story / common goal / participants

Source text matches [T01189](../../zones/freportn/t-freportn.md#t01189). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01357

**Palious Jarten** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Palious_Jarten.lua)

NPC candidates 8043

**Inputs** · hail / cure disease

Source text matches [T01190](../../zones/freportn/t-freportn.md#t01190). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01358

**Plur Etinu** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Plur_Etinu.lua)

NPC candidates 8040

**Inputs** · hail / cure poison / cure disease / healing

Source text matches [T01191](../../zones/freportn/t-freportn.md#t01191). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01359

**Rashinda Elore** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Rashinda_Elore.lua)

NPC candidates 8002

**Inputs** · hail / blades / ariska zimel / groflah steadirt / condemned

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Rashinda_Elore.lua#L3) Rashinda, Elore, Landholder, Manager, downstairs, business, discuss, clerks, direct · greeting |
| event\_say · 4 | e.message:findi("blades") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Rashinda_Elore.lua#L5) \[Ariska Zimel / condemned\] · Zimel's, Blades, Ariska, Zimel, East, Freeport, available, condemned, overnight, potential, happened · directions, question |
| event\_say · 6 | e.message:findi("ariska zimel") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Rashinda_Elore.lua#L7) Ariska, Zimel, Zimel's, Blades, Groflah, Steadirt, Mostly, disappointed, disappeared, merchandise, blacksmith, charred |
| event\_say · 8 | e.message:findi("groflah steadirt") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Rashinda_Elore.lua#L9) Groflah, Steadirt, Groflah's, Forge, Ariska, Zimel's, Freeport, Zimel, apparently, travelers, settling, dwarven, travels |
| event\_say · 10 | e.message:findi("condemned") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Rashinda_Elore.lua#L11) Ariska, Zimel's, Loud, disappearance, exploding, structure, building, rumbling |

## Q01360

**Salinsa Delfdosan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua)

NPC candidates 8016

**Inputs** · hail / recruits / young cleric of house marr / recipe components / helm / bracer / armguard / boot / greave / gauntlet / breastplate / final mission / deisnak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L6) \[recruits\] · Pleasure, Lady, Salinsa, Deifdosan, House, Marr, battlefield, glorious, recruits, training, however · variable |
| event\_say · 4>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("recruits") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L8) \[young cleric of House Marr\] · House, Marr, assignments, adventurer, themselves, developed, gathering · gratitude, question |
| event\_say · 4>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("young cleric of house marr") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L10) \[recipe components\] · components, explaining, quantities, fashioned, materials · request • SummonCursorItem Gem Encrusted Mail Kit #17259 |
| event\_say · 4>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("recipe components") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L13) \[want / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Freeport, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, surrounding, components, different, necessary, material · request |
| event\_say · 4>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L15) 2, Bricks, Crude, Iron, Ore, 1, Leaf, Scarab, Carapace, Armadillo, Tooth, Fish, Scales, Helm · conflict • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 4>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L18) Bracers, 1, Bricks, Crude, Iron, Ore, Young, Puma, Skin, Snake, Egg, Malachite, Bracer, Ordained · directions • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 4>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L21) Armguards, Being, 2, Bricks, Crude, Iron, Ore, Giant, Fire, Beetle, Brains, 1, Lion, Mane • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 4>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L24) Boots, 3, Bricks, Crude, Iron, Ore, 1, Large, Leaf, Scarab, Leg, 2, Spiderling, Eyes • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 4>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L27) Pants, 4, Bricks, Crude, Iron, Ore, 1, Deathfist, Orc, Skull, Zombie, Skin, Bottle, Lion • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 4>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L30) Gauntlets, 3, Bricks, Crude, Iron, Ore, 1, Black, Bear, Paw, Giant, Scarab, Brain, 2 · directions • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 4>32 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L33) \[final mission\] · Breastplate, Ordained, 5, Bricks, Crude, Iron, Ore, 1, Preserved, Snake, Eye, Young, Kodiak, Paw · request • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 4>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final mission") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L36) \[Deisnak\] · Freeport, Militia, Things, Deisnak, delivering, newsletter, harassing, abducted, actually |
| event\_say · 4>37 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("deisnak") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L38) Deisnak, Freeport, Militia, Qeynos, Pristine, Scarab, Eyes, untouchable, newsletter, important, necessary, messages · request, gratitude |
| event\_trade · 45 | eq.is\_the\_shadows\_of\_luclin\_enabled() and A Torn Qeynos Newsletter #9931 + Pristine Scarab Eye #9932 + Pristine Scarab Eye #9932 | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Salinsa_Delfdosan.lua#L46) Deisnak, House, Knobinshu, information, devotion, tireless, brought, carried · gratitude • Faction Knights of Truth #281 25 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 5 • Faction Steel Warriors #311 2 • QuestReward Mace of the Ordained #9937 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01361

**Sentry Andlin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sentry_Andlin.lua)

NPC candidates 8058

**Inputs** · hail

Source text matches [T01194](../../zones/freportn/t-freportn.md#t01194). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01362

**Sentry Boris** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sentry_Boris.lua)

NPC candidates 8057

**Inputs** · hail

Source text matches [T01195](../../zones/freportn/t-freportn.md#t01195). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01363

**Sentry Gallius** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sentry_Gallius.lua)

NPC candidates 8055

**Inputs** · hail

Source text matches [T01196](../../zones/freportn/t-freportn.md#t01196). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01364

**Sentry Janeal** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sentry_Janeal.lua)

NPC candidates 8056

**Inputs** · hail

Source text matches [T01197](../../zones/freportn/t-freportn.md#t01197). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01365

**Sentry Meighan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sentry_Meighan.lua)

NPC candidates 8054

**Inputs** · hail

Source text matches [T01198](../../zones/freportn/t-freportn.md#t01198). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01366

**Sentry Theo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sentry_Theo.lua)

NPC candidates 8053

**Inputs** · hail

Source text matches [T01199](../../zones/freportn/t-freportn.md#t01199). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01367

**Sentry Warren** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sentry_Warren.lua)

NPC candidates 8052

**Inputs** · hail / sisterhood of erollisi

Source text matches [T01200](../../zones/freportn/t-freportn.md#t01200). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01368

**Serna Tasknon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Serna_Tasknon.lua)

NPC candidates 8038

**Inputs** · hail / join the fight / assist / heal

Source text matches [T01201](../../zones/freportn/t-freportn.md#t01201). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01369

**Sir Artanis** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sir_Artanis.lua)

NPC candidates 8074

**Inputs** · befallen

Source text matches [T01204](../../zones/freportn/t-freportn.md#t01204). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01370

**Sir Willam** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sir_Willam.lua)

NPC candidates 8008

Source text matches [T01222](../../zones/freportn/t-freportn.md#t01222). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01371

**Sten Harnak** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua)

NPC candidates 8067

**Inputs** · hail / what work / what specific test / what recipe / armguard / bracer / gauntlet / boot / helm / greave / breastplate / important task / collect some warbead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L4) \[work\] · Sten, Harnak, Virtuoso, Freeport, performance, songweaving, training, concert, studied · greeting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("what work") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L6) \[specific tests\] · determination, songweaver, completed, complete, concerts · standing |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("what specific test") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L8) \[recipes\] · Freeport, First, Songweavers, Assembly, Kit, appropriate, magically, materials, musicians, respected • SummonCursorItem Songweavers Assembly Kit #17257 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("what recipe") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L11) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates / want / I want to craft a helm\] · Songweavers, Platemail, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, breastplate, components, available, difficult, necessary · request |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L13) Armguards, 2, Bricks, Crude, Iron, Ore, 1, Preserved, Snake, Eye, Burned, Lightstone, Mead, Songweavers • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L16) 1, Brick, Crude, Iron, Ore, 2, Chunks, Meat, Black, Wolf, Skin, Cats, Eye, Agate • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L19) Keeping, 3, Bricks, Crude, Iron, Ore, 1, Fire, Beetle, Eye, Orc, Pawn, Pick, 2 · directions • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L22) Boots, 3, Bricks, Crude, Iron, Ore, 1, Ruined, Bear, Pelt, Severed, Orc, Foot, Songweavers • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L25) 2, Bricks, Crude, Iron, Ore, 1, Ruined, Wolf, Pelt, Deathfist, Pawn, Scalp, Barley, Songweavers · standing, conflict · variable • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L28) Greaves, 4, Bricks, Crude, Iron, Ore, 2, Spiderling, Eyes, 1, Lion, Tail, Bottle, Grizzly · request • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L31) \[important task\] · 5, Bricks, Crude, Iron, Ore, 1, Coyote, Skull, Snake, Bile, Enlarged, Fire, Beetle, Leg · request • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("important task") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L34) \[collect some warbeads\] · Orcs, Commonlands, Regardless, Obtaining, stockpiling, surrounding, increased, actually, numerous · request, question |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("collect some warbead") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L36) Orc, Chieftans, Chief, Fosloas, Diedridan, Kelleru, battlefield, companions, specific, warbeads, forward · request |
| event\_say · 38>39 | otherwise → e.message:findi("hail") | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L40) Sten, Harnak, Virtuoso, Freeport, songweaving, concert, studied, always, eager · greeting · variable |
| event\_trade · 48 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Chief Fosloas Warbeads #9924 + Chief Diedridans Warbeads #9925 + Chief Kellerus Warbeads #9926 | [L49 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Sten_Harnak.lua#L49) Choir, Lore, dedication, definitely, creatures, constant, journeys · hunt · variable • Faction League of Antonican Bards #284 25 • Faction Knights of Truth #281 3 • Faction Guards of Qeynos #262 3 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward Etched Songweavers Longsword #9935 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01372

**Svinal Wyspin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Svinal_Wyspin.lua)

NPC candidates 8095

**Inputs** · hail / boat beacon

Source text matches [T01225](../../zones/freportn/t-freportn.md#t01225). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01373

**Theron Rolius** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Theron_Rolius.lua)

NPC candidates 8075

**Inputs** · hail / join the crusade / assist in other areas / retrieve the message / fishing duties / reef shark / hunt / heal

Source text matches [T01226](../../zones/freportn/t-freportn.md#t01226). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01374

**Tholius Quey** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Tholius_Quey.lua)

NPC candidates 8051

**Inputs** · hail / knight / crusade

Source text matches [T01227](../../zones/freportn/t-freportn.md#t01227). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01375

**Thurion Desius** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Thurion_Desius.lua)

NPC candidates 8036

Source text matches [T01228](../../zones/freportn/t-freportn.md#t01228). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01376

**Ton Twostring** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Ton_Twostring.lua)

NPC candidates 8101

**Inputs** · Hail / mail \| deliver \| kelethin \| highpass / interested / deliver \| kelethin / deliver \| highpass / silna songsmith / travis.\* tone / drizda tunesinger / dark deathsinger

Source text matches [T01229](../../zones/freportn/t-freportn.md#t01229). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01377

**Valeron Dushire** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua)

NPC candidates 8077

**Inputs** · hail / freeport militia / stop.\* lucan / sir lucan / went awry / hero / accept / have all the bones / who is \| him \| diggs / honored member / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L3) \[Freeport Militia\] · Sir, Valeron, Dushire, Knights, Truth, Mithaniel, Marr, Soon, Freeport, Militia, strength, tyranny, behind, leader |
| event\_say · 4 | e.message:findi("freeport militia") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L5) \[Sir Lucan\] · Freeport, Militia, Sir, Lucan, Lere, Jemoz, Theron, Truthbringer, against, control, nothing, respect, tyranny · standing |
| event\_say · 6>7 | e.message:findi("stop.\* lucan") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L8) Sir, Lucan, Every, Hall, Truth, impossible, testimony, carries, destroy, militia · request, hunt |
| event\_say · 6>9 | e.message:findi("stop.\* lucan") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L10) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 6>11 | e.message:findi("stop.\* lucan") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L12) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 14 | e.message:findi("sir lucan") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L15) \[went awry\] · Lucan, Sir, Temple, Marr, Priests, Knights, Truth, Gygus, formidable, requested, trainers, nothing, trained |
| event\_say · 16 | e.message:findi("went awry") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L17) \[stop Sir Lucan\] · During, Norrath, Sir, Lucan, Freeport, Militia, Sentry, Dillius, Priests, Marr, Someone, mercenaries, playground, overtaken |
| event\_say · 18 | e.message:findi("hero") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L19) \[accept\] · Kithicor, Dead, Tier, Dal, Holy, Quest, Hero's, experimented, necromantic, perverting, surrounded, attempted · request, question |
| event\_say · 20 | e.message:findi("accept") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L21) \[have all the bones\] · Neriak, Norrath, throughout, remaining, retrieved, scattered, already · request, directions |
| event\_say · 22 | e.message:findi("have all the bones") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L23) Excellent, Holy, Knight, Ping, Fuzzlecutter, Ask, Simon, Aldicott, Marr, Commonlands, outside, western, coffin, indeed · request, standing |
| event\_say · 24 | e.message:findi("who is") or e.message:findi("him") or e.message:findi("diggs") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L25) \[Hero\] · According, Paladin, Hero, recovered, bones, crest, tunic, lost |
| event\_say · 26>27 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 50 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L28) righteousness, shines, within, light |
| event\_say · 26>29 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 0 | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L30) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 26>31 | e.message:findi("honored member") → otherwise | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L32) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_say · 34 | e.message:findi("heal") | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L35) Palious, Jartan, binding, require, temple, wounds, speak |
| event\_trade · 42 | A tattered note #18737 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L43) Guild, welcome, let's, tunic, work · greeting • Faction Knights of Truth #281 100 • Faction Dismal Rage #271 -15 • Faction The Freeport Militia #330 -15 • Faction Priests of Marr #362 20 • Faction Steel Warriors #311 10 • QuestReward Faded Purple Tunic\* #13554 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 50 | A Dusty Old Leg Bone #6701 | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L51) \[him\] · adventurer, thought, mind · directions, greeting, question • QuestReward A Dusty Old Leg Bone #6701 · XP 1 · coin 0c 0s 0g 0p |
| event\_trade · 53 | player:GetFactionValue(NPC) \>= 100 and A Testimony of Truth #18827 | [L54 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Valeron_Dushire.lua#L54) Praise, Marr, Sir, Lucan, Tribunal, Hall, Truth, Sword, Faith, Beware, righteousness, impossible, remainder, redeemed · request, gratitude, warning • Faction Knights of Truth #281 100 • Faction Dismal Rage #271 -15 • Faction The Freeport Militia #330 -15 • Faction Priests of Marr #362 20 • Faction Steel Warriors #311 10 • QuestReward Brilliant Sword of Faith #13947 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01378

**Zigg Flinn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportn/Zigg_Flinn.lua)

**Inputs** · hail

Source text matches [T01231](../../zones/freportn/t-freportn.md#t01231). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

