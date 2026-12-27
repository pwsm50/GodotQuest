# freeportwest · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a minnow](#i02073) · [Arem Ulosia](#i02006) · [Arinna Trueblade](#i02007) · [Bondl Felligan](#i02008) · [Celsar Vestagon](#i02009) · [Dooly Jonkers](#i02010) · [Edwardian Holyblade](#i02011) · [Eestyana Naestra](#i02012) · [Elder  Spirit of Wisdom](#i02003) · [Elder Spirit of Enlightenment](#i01997) · [Elder Spirit of Might](#i01998) · [Elder Spirit of Patience](#i01999) · [Elder Spirit of Perseverance](#i02000) · [Elder Spirit of Understanding](#i02001) · [Elder Spirit of Wisdom](#i02002) · [Falia Frikniller](#i02013) · [Genniau Noghce](#i02014) · [Gern Tassel](#i02015) · [Ginehl Wiquar](#i02016) · [Glyssa Sonshaw](#i02017) · [Groflah Steadirt](#i02018) · [Guard Willia](#i02019) · [Gubbly Gippledo](#i02004) · [Gygus Remnara](#i02020) · [Hemia Skemner](#i02021) · [Hollish Tnoops](#i02022) · [Hyrill Pon](#i02023) · [Janam Rekish](#i02024) · [Jemoz Lerkarson](#i02025) · [Jyle Windshot](#i02026) · [Kalatrina Plossen](#i02027) · [Klom Jysun](#i02028) · [Krazen Loosh](#i02029) · [Lady Shae](#i02030) · [Lanis Herion](#i02031) · [Lorme Tredore](#i02032) · [Merko Quetalis](#i02033) · [Nusk Treton](#i02034) · [Onytir Seavin](#i02035) · [Opal Darkbriar](#i02036) · [Orc Centurion](#i02005) · [Palious Jarten](#i02037) · [Palon Deskeb](#i02038) · [Pandos Flintside](#i02039) · [Pincia Brownloe](#i02040) · [Ping Fuzzlecutter](#i02041) · [player](#i02074) · [Plur Etinu](#i02042) · [Puab Closk](#i02043) · [Raenna Griff](#i02044) · [Ran-un](#i02045) · [Rashinda Elore](#i02046) · [Rebby Willend](#i02047) · [Reyia Beslin](#i02048) · [Rigg Nostra](#i02049) · [Romiak Jusathorn](#i02050) · [Salinsa Delfdosan](#i02051) · [Sentry Boris](#i02052) · [Sentry Gallius](#i02053) · [Sentry Janeal](#i02054) · [Sentry Meighan](#i02055) · [Serna Tasknon](#i02056) · [Shana Liskia](#i02057) · [Shintl Lowbrew](#i02058) · [Sir Artanis](#i02059) · [Svinal Wyspin](#i02060) · [Swin Blackeye](#i02061) · [Tara Neklene](#i02062) · [Tarsa Yovar](#i02063) · [Taxonomist Darwin Grisk](#i02064) · [Thena Lonnes](#i02065) · [Theron Rolius](#i02066) · [Tholius Quey](#i02067) · [Thurion Desius](#i02068) · [Ulia Yovar](#i02069) · [Valeron Dushire](#i02070) · [Velan Torresk](#i02071) · [Yovik Splegle](#i02072)

## I02073

**a minnow** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/a_minnow.lua)

NPC candidates 383231

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Jar of Liquid #13861 | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/a_minnow.lua#L6) Knights, Truth, attempting, tolerate, darted, people, catch • SummonItem pool Jar of Liquid #13861 \| Fish in a Jar #13862 • Faction Knights of Truth #281 -2 • Faction Dismal Rage #271 1 • Faction The Freeport Militia #330 1 • Faction Priests of Marr #362 -2 • Faction Steel Warriors #311 -2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02006

**Arem Ulosia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arem_Ulosia.lua)

NPC candidates 383188

**Inputs** · hail / camlend / yes / gem / others

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:HasItem(69960) → e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arem_Ulosia.lua#L5) interesting, beads, looks, hand · question · variable |
| event\_say · 3>6 | player:HasItem(69960) → e.message:findi("camlend") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arem_Ulosia.lua#L7) Camlend, Qeynos · question |
| event\_say · 3>8 | player:HasItem(69960) → e.message:findi("yes") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arem_Ulosia.lua#L9) \[special gems\] · Freeport, seeking, special, brings, beads, gems · question · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arem_Ulosia.lua#L9) special, gems |
| event\_say · 3>10 | player:HasItem(69960) → e.message:findi("gem") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arem_Ulosia.lua#L11) \[looking for others\] · You're, looking, sockets, watches, welcome, inside · greeting, question · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arem_Ulosia.lua#L11) looking, others |
| event\_say · 3>13 | player:HasItem(69960) → e.message:findi("others") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arem_Ulosia.lua#L14) jewels, cause, heard, city, head · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02007

**Arinna Trueblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua)

NPC candidates 383033

**Inputs** · hail / warrior / ready to begin / helm / bracer / armguards / boots / greaves / gauntlets / breastplate / final task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L4) \[warrior\] · Arianna, Trueblade, Warlord, Steel, Warriors, Freeport, Champion, foundation, personally, teaching, training, knowing · variable |
| event\_say · 5>6 | player:Class() == "Warrior" → e.message:findi("warrior") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L7) \[ready to begin your testing\] · Freeports, Rest, exercises, rewarded, assured, brought, process · question |
| event\_say · 5>8 | player:Class() == "Warrior" → e.message:findi("ready to begin") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L9) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Steel, Warriors, Mail, Kit, Freeport, Warrior, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, combinations · request · variable • SummonItem Steel Warriors Mail Kit #17262 |
| event\_say · 5>11 | player:Class() == "Warrior" → e.message:findi("helm") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L12) Steel, Warrior, Bricks, Crude, Iron, Ore, Rat, Ear, Meat, Pie, Barley, Warriors, Helm, importance • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 5>14 | player:Class() == "Warrior" → e.message:findi("bracer") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L15) Bracers, Brick, Crude, Iron, Ore, Rotting, Zombie, Skull, Snake, Bile, Tiny, Dagger, Steel, Warriors · directions • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 5>17 | player:Class() == "Warrior" → e.message:findi("armguards") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L18) Wearing, Bricks, Crude, Iron, Ore, Young, Kodiak, Paws, Plains, Cat, Scalp, Freeport, Stout, Steel • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 5>20 | player:Class() == "Warrior" → e.message:findi("boots") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L21) Boots, Being, Bricks, Crude, Iron, Ore, Shadow, Wolf, Tibia, Spiderling, Eyes, Steel, Warriors, especially • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 5>23 | player:Class() == "Warrior" → e.message:findi("greaves") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L24) While, Bricks, Crude, Iron, Ore, Giant, Fire, Beetle, Brain, Lion, Tail, Bottle, Young, Puma • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 5>26 | player:Class() == "Warrior" → e.message:findi("gauntlets") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L27) Keeping, Suffering, Bricks, Crude, Iron, Ore, Armadillo, Tail, Severed, Orc, Foot, Spider, Legs, Steel · conflict • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 5>29 | player:Class() == "Warrior" → e.message:findi("breastplate") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L30) \[final task\] · Steel, Warriors, Breastplate, Bricks, Crude, Iron, Ore, Deathfist, Orc, Skull, Woven, Spider, Silk, Armadillo · request · variable • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 5>32 | player:Class() == "Warrior" → e.message:findi("final task") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L33) However, Pristine, Giant, Scarab, Leg, Lion, Paw, Vial, Smoke, assistance, presenting, graduates, retrieve, training |
| event\_trade · 41>42 | player:Class() == "Warrior" → Pristine Giant Scarab Leg #9919 + Greater Cat Paw #9918 + Vial of Smoke #9923 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Arinna_Trueblade.lua#L43) Steel, Warriors, creatures, couldn't, magical, normal, proven · hunt · variable • SummonItem Jagged Blade of the Steel Warrior #9940 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02008

**Bondl Felligan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Bondl_Felligan.lua)

NPC candidates 383005

**Inputs** · hail / you can buy booze

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Bondl_Felligan.lua#L4) Bah, Leave, certainly, nothin', loudly, burps, face · standing, conflict |
| event\_say · 5 | e.message:findi("you can buy booze") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Bondl_Felligan.lua#L6) completely, suddenly, becomes, shaman, sober • start 13 |
| event\_trade · 14 | Tiny Gem #1665 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Bondl_Felligan.lua#L15) merchants, fortune, sellin', thanks, drink · gratitude, conflict • [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Bondl_Felligan.lua#L20) conditional, kindness, approve, buyin', drinks · trade, question • Faction Truespirit #404 100 • AddEXP 1000 • spawn2 a\_greater\_spirit · 8117, 0, 0, 62, 66, 32.1, 508 • spawn2 a\_greater\_spirit\_ · 8118, 0, 0, 67, 103, 32.1, 508 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02009

**Celsar Vestagon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Celsar_Vestagon.lua)

NPC candidates 383235

**Inputs** · hail / minnows of marr / piranha

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Celsar_Vestagon.lua#L4) \[minnows of marr\] · Truthbringer, Celsar, Vestagon, Mithaniel, Marr, upholder, minnows, cleric, faith, guide · question |
| event\_say · 5 | e.message:findi("minnows of marr") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Celsar_Vestagon.lua#L6) \[eradicate the piranha\] · Marr, Minnow, Hall, Truth, Unfortunately, Due, assistance, beautiful, eradicate, concerns, recently |
| event\_say · 7 | e.message:findi("piranha") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Celsar_Vestagon.lua#L8) Marr, Hall, Truth, Fill, You'd, surrounding, combine, piranha, waters, fewer · directions • SummonItem Empty Fish Sack #17936 |
| event\_trade · 16 | Sack of Piranha #13872 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Celsar_Vestagon.lua#L17) Marr, Minnow, flourishing, greater, chance, reward, done · request, gratitude • Faction Knights of Truth #281 20 • Faction Priests of Marr #362 4 • Faction The Freeport Militia #330 -3 • Faction Dismal Rage #271 -3 • Faction Steel Warriors #311 2 • AddEXP 200 • GiveCash 23, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02010

**Dooly Jonkers** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Dooly_Jonkers.lua)

NPC candidates 383159

**Inputs** · hail / retlon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Dooly_Jonkers.lua#L3) Academy, Arcane, Science, Nowhere, Norrath, learning, greater, welcome, center · directions, greeting · variable |
| event\_say · 4 | e.message:findi("retlon") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Dooly_Jonkers.lua#L5) Retlon, Crushbone, kidnapped, haven't, report, since, sorry |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02011

**Edwardian Holyblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua)

NPC candidates 383029

**Inputs** · hail / training / ready to begin your tests / recipe / helm / gauntlet / greave / armguard / bracer / breastplate / boot / final test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L4) \[training\] · Edwardian, Holyblade, Marr, Mithaniel, necessary, paladins, training, devoted, paladin · greeting · variable |
| event\_say · 5 | e.message:findi("training") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L6) \[ready to begin my tests\] · Paladins, Marr, enlightenment, navigating, abilities, developed, important |
| event\_say · 7 | e.message:findi("ready to begin your tests") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L8) \[recipes\] · Freeport, North, Commonlands, appropriate, components, magically, materials, assembly · request, directions · variable • SummonItem Lightbringers Assembly Kit #17266 |
| event\_say · 10 | e.message:findi("recipe") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L11) \[Helm / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplate / want\] · Truthbringers, Helm, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplate, appropriate, collecting, components, mentioned, material · request |
| event\_say · 12 | e.message:findi("helm") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L13) 2, Bricks, Crude, Iron, Ore, 1, Young, Kodiak, Paw, Ruined, Cat, Pelt, Hops, Truthbringers · warning • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 15 | e.message:findi("gauntlet") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L16) Sooner, Being, 3, Bricks, Crude, Iron, Ore, 1, Giant, Spider, Egg, Sack, Ruined, Bear • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 18 | e.message:findi("greave") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L19) 4, Bricks, Crude, Iron, Ore, 1, Coyote, Pelt, Shadow, Wolf, Tibia, Bottle, Raw, Bamboo · variable • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 21 | e.message:findi("armguard") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L22) 2, Bricks, Crude, Iron, Ore, Black, Bear, Paws, 1, Short, Beer, Truthbringers, Armguards, impossible • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 24 | e.message:findi("bracer") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L25) 1, Brick, Crude, Iron, Ore, Orc, Prayer, Beads, Red, Wine, Truthbringers, Bracer, protection, assembly • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 27 | e.message:findi("breastplate") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L28) \[final test\] · Truthbringer, Breastplate, 5, Bricks, Crude, Iron, Ore, 1, Young, Plains, Cat, Scalp, Puma, Skin • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 30 | e.message:findi("boot") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L31) Boots, 3, Bricks, Crude, Iron, Ore, 1, Lion, Mane, 2, Wolf, Meats, Truthbringers, protected • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 33 | e.message:findi("final test") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L34) Freeport, Militia, Marr, Soldiers, Pardor, commonlands, shopkeeper, dangerous, dastardly, demanding · hunt, directions, trade, question |
| event\_trade · 41 | Fefslans Bracer #9927 + Gnoosals Bracer #9928 + Walorinags Bracer #9929 + Eridals Bracer #9930 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L42) Excellent, work • SummonItem Longsword of Marr #9936 |
| event\_trade · 45 | Tattered Note #18737 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Edwardian_Holyblade.lua#L46) thanks · gratitude • SummonItem Faded Purple Tunic\* #13554 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02012

**Eestyana Naestra** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Eestyana_Naestra.lua)

NPC candidates 383052

**Inputs** · hail / militia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 14 | player:HasItem(18735) | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Eestyana_Naestra.lua#L15) Temple, Marr, Eastyana, Naestra, Read, individual, important, inventory, training, looking · greeting |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Eestyana_Naestra.lua#L21) Hall, Truth, Mithaniel, Marr, interest, knights, priests, welcome, faith · directions, greeting |
| event\_say · 22 | e.message:findi("militia") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Eestyana_Naestra.lua#L23) Freeport, Militia, Sir, Lucan, Lere, Hall, Truth, Knights, self-proclaimed, mercenaries, commanded, honorable, convicts |
| hall\_of\_truth\_faction · - | — | Faction Knights of Truth #281 10 |
| hall\_of\_truth\_faction · - | — | Faction Dismal Rage #271 -15 |
| hall\_of\_truth\_faction · - | — | Faction The Freeport Militia #330 -15 |
| hall\_of\_truth\_faction · - | — | Faction Priests of Marr #362 10 |
| hall\_of\_truth\_faction · - | — | Faction Steel Warriors #311 10 |
| event\_trade · 38 | Note #18822 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Eestyana_Naestra.lua#L39) Hall, Truth, Theron, interference, avoided, service, member, reward · request, gratitude • SummonItem Spell: Courage\* #9985 • hall\_of\_truth\_faction hall\_of\_truth\_faction e • AddEXP 500 • GiveCash 9, 0, 0, 0 |
| event\_trade · 45 | Note to Eestyana #6537 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Eestyana_Naestra.lua#L46) \[Militia\] · Karana, Bertoxxulous, Militia, Stay, Freeport, immediately, infiltrated, information, followers, journey's · directions, gratitude, trade • SummonItem pool Rusty Morning Star #6016 \| Prayer Beads #13296 \| Small Lantern #13003 • hall\_of\_truth\_faction hall\_of\_truth\_faction e • AddEXP 1000 • GiveCash 0, 0, 0, 1 |
| event\_trade · 52 | Tattered Note #18735 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Eestyana_Naestra.lua#L53) Truthbringer, Marr, Wear, welcomes, yourself, conduct, pride, tunic • SummonItem Faded Purple Tunic\* #13554 • Faction Knights of Truth #281 100 • Faction Dismal Rage #271 -15 • Faction The Freeport Militia #330 -15 • Faction Priests of Marr #362 20 • Faction Steel Warriors #311 10 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02003

**Elder  Spirit of Wisdom** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder__Spirit_of_Wisdom.lua)

NPC candidates 8125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder__Spirit_of_Wisdom.lua#L5) understand, blessings, thousand, heyokah, respect · gratitude |

## I01997

**Elder Spirit of Enlightenment** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua)

NPC candidates 383145

**Inputs** · hail / shaman / it is so \| shaman\_epic \| 1 / blow away \| shaman\_epic \| 1 / streams of the spirit world \| shaman\_epic \| 1 / find the will \| shaman\_epic \| 1 / wasichu \| shaman\_epic \| 2 / dark creatures \| shaman\_epic \| 2 / ritual \| shaman\_epic \| 2 / great heyokah \| shaman\_epic \| 2 / wise \| shaman\_epic \| 2 / watched \| shaman\_epic \| 2 / rare gift \| shaman\_epic \| 2 / still more \| shaman\_epic \| 2 / trials of justice \| shaman\_epic \| 2 / veshtaq \| shaman\_epic \| 2 / succeeded \| shaman\_epic \| 2 / troubled \| shaman\_epic \| 2 / meaningful way \| shaman\_epic \| 2 / stolen \| shaman\_epic \| 3 / business with Wunshi is finished \| shaman\_epic \| 4 / take part \| shaman\_epic \| 6 / acknowledge \| shaman\_epic \| 6 / prepared to carry on / discord \| shaman\_epic \| 11 / seek \| shaman\_epic \| 11 / spiritcaller \| shaman\_epic \| 12 / survive \| shaman\_epic \| 12 / prepared for the ceremony \| shaman\_epic \| 14 / faithful heyokah \| shaman\_epic \| 14

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10>11>12 | player:Class() == "Shaman" → player:HasItem(10651) or player:HasItem(36223) or qglobals\["shaman\_pre"\] == "3" → e.message:findi("hail") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L13) ageless, wisdom, eyes • [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L14) brightly, shines, spirit · question |
| event\_say · 10>11>15 | player:Class() == "Shaman" → player:HasItem(10651) or player:HasItem(36223) or qglobals\["shaman\_pre"\] == "3" → e.message:findi("shaman") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L16) \[it is so\] · consciousness, immortals, including, problems, essence · variable • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L16) See source |
| event\_say · 10>11>15>17 | player:Class() == "Shaman" → player:HasItem(10651) or player:HasItem(36223) or qglobals\["shaman\_pre"\] == "3" → e.message:findi("shaman") → qglobals\["shaman\_epic"\] == nil | set\_global "shaman\_epic", "1", 5, "F" |
| event\_say · 10>21 | player:Class() == "Shaman" → e.message:findi("hail") and player:HasItem(57400) | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L22) \[prepared to carry on\] · continue, prepared, journey, spirits, choose · directions · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L22) prepared, carry |
| event\_say · 10>23>24 | player:Class() == "Shaman" → otherwise → e.message:findi("hail") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L25) knowledge, appears, greater, prepare, require · directions |
| event\_say · 10>23>24>26 | player:Class() == "Shaman" → otherwise → e.message:findi("hail") → qglobals\["shaman\_pre"\] == nil | set\_global "shaman\_pre", "1", 5, "F" |
| event\_say · 10>31 | player:Class() == "Shaman" → e.message:findi("it is so") and qglobals\["shaman\_epic"\] == "1" | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L32) \[blow away\] · Without, believing, existence, darkness, helpless, troubled · request, standing · variable • [L32 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L32) blow · standing |
| event\_say · 10>33 | player:Class() == "Shaman" → e.message:findi("blow away") and qglobals\["shaman\_epic"\] == "1" | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L34) \[streams of the spirit world\] · Taelosia, Discord, overshadowed, influence, touchable, darkness, another · variable • [L34 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L34) streams, spirit, world |
| event\_say · 10>35 | player:Class() == "Shaman" → e.message:findi("streams of the spirit world") and qglobals\["shaman\_epic"\] == "1" | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L36) \[find the will\] · advantage, familiar, happened, strength, potions · directions · variable • [L36 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L36) directions |
| event\_say · 10>37 | player:Class() == "Shaman" → e.message:findi("find the will") and qglobals\["shaman\_epic"\] == "1" | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L38) creatures, denseness, labyrinth, megalodon, audience · request, hunt, directions |
| event\_say · 10>39 | player:Class() == "Shaman" → e.message:findi("wasichu") and qglobals\["shaman\_epic"\] == "2" | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L40) \[dark creatures\] · Wisdom, Patience, Spirit, Discord, altogether, creatures, influence, darkness, weakened · variable • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L40) creatures, dark |
| event\_say · 10>41 | player:Class() == "Shaman" → e.message:findi("dark creatures") and qglobals\["shaman\_epic"\] == "2" | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L42) \[ritual\] · Spirit, preparation, performed, endeavor, humility, prepared · request · variable • [L42 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L42) ritual |
| event\_say · 10>43 | player:Class() == "Shaman" → e.message:findi("ritual") and qglobals\["shaman\_epic"\] == "2" | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L44) \[great heyokah\] · Ruchu, preparation, talismans, bestowed, planning, powerful · variable • [L44 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L44) heyokah |
| event\_say · 10>45 | player:Class() == "Shaman" → e.message:findi("great heyokah") and qglobals\["shaman\_epic"\] == "2" | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L46) \[wise\] · Even, Juktopp, Gantroc, Though, incredibly, knowledge, gathered, alchemy, consume · variable • [L46 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L46) wise |
| event\_say · 10>47 | player:Class() == "Shaman" → e.message:findi("wise") and qglobals\["shaman\_epic"\] == "2" | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L48) \[watched\] · Over, everywhere, knowledge, ourselves, together, applied · variable • [L48 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L48) watched |
| event\_say · 10>49 | player:Class() == "Shaman" → e.message:findi("watched") and qglobals\["shaman\_epic"\] == "2" | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L50) \[rare gift\] · Upon, Several, everlasting, knowledge, accepted, attempts, confines · conflict · variable • [L50 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L50) gift, rare |
| event\_say · 10>51 | player:Class() == "Shaman" → e.message:findi("rare gift") and qglobals\["shaman\_epic"\] == "2" | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L52) \[still more\] · Spirit, Wisdom, Juktopp, Needless, Ruchu, overwhelmed, overjoyed, retrieve, talisman, blessed · request, directions · variable • [L52 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L52) See source • SummonItem ? #57081 |
| event\_say · 10>54 | player:Class() == "Shaman" → e.message:findi("still more") and qglobals\["shaman\_epic"\] == "2" | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L55) \[trials of justice\] · Tribunal, Tribunal's, Thus, Norrathians, imagination, approached, infallible, ethereal, required · variable • [L55 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L55) justice, trials |
| event\_say · 10>56 | player:Class() == "Shaman" → e.message:findi("trials of justice") and qglobals\["shaman\_epic"\] == "2" | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L57) \[Veshtaq\] · Halas, Tribunal, Veshtaq, macdunahon, according, followed, strength, created · variable • [L57 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L57) Veshtaq |
| event\_say · 10>58 | player:Class() == "Shaman" → e.message:findi("veshtaq") and qglobals\["shaman\_epic"\] == "2" | [L59 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L59) \[succeeded\] · Veshtaq's, Tribunal, Norrathians, Veshtaq, eventually, adherence, attention, greatness, succeeded · gratitude · variable • [L59 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L59) succeeded |
| event\_say · 10>60 | player:Class() == "Shaman" → e.message:findi("succeeded") and qglobals\["shaman\_epic"\] == "2" | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L61) \[troubled\] · Veshtaq, realized, suddenly, troubled, weakened, greatly · variable • [L61 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L61) troubled |
| event\_say · 10>62 | player:Class() == "Shaman" → e.message:findi("troubled") and qglobals\["shaman\_epic"\] == "2" | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L63) \[meaningful way\] · Somehow, Tribunal, Veshtaq's, Ceshtaq, Patience, meaningful, contacted, becoming, concerns, immortal · variable • [L63 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L63) meaningful |
| event\_say · 10>64 | player:Class() == "Shaman" → e.message:findi("meaningful way") and qglobals\["shaman\_epic"\] == "2" | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L65) Spirit, Patience, Veshtaq, Tribunal, blessing, commands, complete, continue, rejoined · hunt · variable |
| event\_say · 10>66 | player:Class() == "Shaman" → e.message:findi("stolen") and qglobals\["shaman\_epic"\] == "3" | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L67) Wunshi, information, business, continue, finished, return · request |
| event\_say · 10>68 | player:Class() == "Shaman" → e.message:findi("business with Wunshi is finished") and qglobals\["shaman\_epic"\] == "4" | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L69) Kimm, Show, mcshannel, grateful, anxious, created, fearful · request, question • SummonItem ? #57088 |
| event\_say · 10>71 | player:Class() == "Shaman" → e.message:findi("take part") and qglobals\["shaman\_epic"\] == "6" | [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L72) \[acknowledge\] · acknowledge, respect, spirits, earned, shaman · gratitude · variable • [L72 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L72) acknowledge |
| event\_say · 10>73 | player:Class() == "Shaman" → e.message:findi("acknowledge") and qglobals\["shaman\_epic"\] == "6" | [L74 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L74) \[prepared to carry on\] · Guard, continue, prepared, sampling, forward, heyokah · directions · variable • [L74 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L74) prepared, carry • [L78 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L78) 5, ability, gained, points • SummonItem ? #57400 • AddEXP 25000 • set\_global "shaman\_epic", "7", 5, "F" |
| event\_say · 10>81 | player:Class() == "Shaman" → e.message:findi("prepared to carry on") and player:HasItem(57400) | [L82 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L82) Ruchu, Soon, Discord, Lupot, Nukla, essential, elements, barrier, drawing, gather · request · variable |
| event\_say · 10>81>83 | player:Class() == "Shaman" → e.message:findi("prepared to carry on") and player:HasItem(57400) → qglobals\["shaman\_epic"\] == nil or tonumber(qglobals\["shaman\_epic"\]) \<=7 | set\_global "shaman\_epic", "8", 5, "F" |
| event\_say · 10>86 | player:Class() == "Shaman" → e.message:findi("discord") and qglobals\["shaman\_epic"\] == "11" | [L87 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L87) \[seek\] · Spirit, Norrath, Discord, Yet, proportions, corrupting, beginning, commanded, creature · directions · variable • [L87 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L87) seek · directions |
| event\_say · 10>88 | player:Class() == "Shaman" → e.message:findi("seek") and qglobals\["shaman\_epic"\] == "11" | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L89) Another, everything, carefully, scurrying, creature, together · request, directions • SummonItem ? #57710 |
| event\_say · 10>91 | player:Class() == "Shaman" → e.message:findi("spiritcaller") and qglobals\["shaman\_epic"\] == "12" | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L92) \[survive\] · Discord, Without, Patience, Wisdom, consuming, ourselves, remaining, siphoning, strength · variable • [L92 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L92) survive |
| event\_say · 10>93 | player:Class() == "Shaman" → e.message:findi("survive") and qglobals\["shaman\_epic"\] == "12" | [L94 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L94) Kuua, unpredictable, investigate, influence, suffering, spirits · conflict |
| event\_say · 10>95 | player:Class() == "Shaman" → e.message:findi("prepared for the ceremony") and qglobals\["shaman\_epic"\] == "14" and char\_id == 0 | [L96 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L96) Follow, Patience, Wisdom, Ruchu, Spirit, Perseverance, Understanding, Fortitude, Sense, ethereal, closely, spirits, gather, namely · request • set\_timer "start\_event", 5000 |
| event\_say · 10>100 | player:Class() == "Shaman" → e.message:findi("faithful heyokah") and qglobals\["shaman\_epic"\] == "14" | [L101 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L101) Crafted, Talisman, Fates, heyokah, lost · request |
| event\_trade · 109 | qglobals\["shaman\_epic"\] == "1" and ? #52921 | [L110 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L110) Its, brighter, shudders, strength, essence, hastily • [L111 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L111) \[wasichu\] · Discord, Norrath, conversing, creatures, becoming, darkness, pursuits · variable • [L111 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L111) wasichu • set\_global "shaman\_epic", "2", 5, "F" |
| event\_trade · 114 | qglobals\["shaman\_epic"\] == "2" and ? #57083 + ? #57084 | [L115 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L115) \[stolen\] · While, talismans, willingly, presence, strength, certain · question · variable • [L115 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L115) stolen • set\_global "shaman\_epic", "3", 5, "F" |
| event\_trade · 118 | qglobals\["shaman\_epic"\] == "5" and ? #57614 | [L119 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L119) \[take part\] · Ruchu, understand, abilities, difficult, messenger, ceremony · directions · variable • [L119 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L119) part • set\_global "shaman\_epic", "6", 5, "F" |
| event\_trade · 122 | qglobals\["shaman\_epic"\] == "10" and ? #57551 | [L123 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L123) \[Discord\] · Discord, surprise, advance, pleased, smiling, spirits · question · variable • [L123 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L123) Discord • set\_global "shaman\_epic", "11", 5, "F" |
| event\_trade · 126 | qglobals\["shaman\_epic"\] == "11" and ? #57987 | [L127 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L127) \[spiritcaller\] · Discord, spiritcaller, remaining, fiercest, precious, strength · request · variable • [L127 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L127) spiritcaller • set\_global "shaman\_epic", "12", 5, "F" |
| event\_trade · 130 | qglobals\["shaman\_epic"\] == "12" and ? #57404 | [L131 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L131) Mata, Muram, Ruchu, spiritcaller, attracted, absorbed, becoming, strength · request, hunt, directions • set\_global "shaman\_epic", "13", 5, "F" |
| event\_trade · 134 | qglobals\["shaman\_epic"\] == "13" and Globe of Discordant Energy #47100 | [L135 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L135) \[prepared for the ceremony\] · Ruchu, nothingness, disappear, gratitude, privilege, ceremony · variable • [L135 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L135) ceremony, prepared • set\_global "shaman\_epic", "14", 5, "F" |
| event\_trade · 138 | qglobals\["shaman\_epic"\] == "14" and ? #57400 | [L139 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L139) Norrath's, Walk, companions, strengthen, blessings, bestowed, faithful · gratitude • [L142 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L142) 10, ability, gained, points • QuestReward ? #57405 · exp 50000 • set\_global "shaman\_epic", "15", 5, "F" • depop\_all 8119 • depop\_all 8120 • depop\_all 8121 • depop\_all 8122 • depop\_all 8123 • depop\_all 8124 • depop\_all 8125 • depop\_all 8126 • stop\_timer "event" |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 161 | e.timer=="start\_event" | [L167 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L167) Ruchu, Collect, strength, begin · request • spawn2 #Elder\_Spirit\_of\_Perseverance · 8119, 0, 0, 41, 73, 17.13, 180 • spawn2 #Elder\_Spirit\_of\_Understanding · 8120, 0, 0, 50.65, 72.66, 17.13, 260 • spawn2 #Elder\_Spirit\_of\_Fortitude · 8121, 0, 0, 57.8, 67.3, 17.13, 384 • spawn2 #Elder\_Spirit\_of\_Will · 8122, 0, 0, 56.7, 59.5, 17.13, 420 • spawn2 #Elder\_Spirit\_of\_Sense · 8123, 0, 0, 46.3, 55, 17.13, 0 • set\_timer "event", 10000 • stop\_timer "start\_event" |
| event\_timer · 170>173 | e.timer=="event" → not client.valid | stop\_timer "event" • depop\_all 8119 • depop\_all 8120 • depop\_all 8121 • depop\_all 8122 • depop\_all 8123 • depop\_all 8124 • depop\_all 8125 • depop\_all 8126 |
| event\_timer · 170>188 | e.timer=="event" → count == 0 | [L189 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L189) recognize, retrieved, necklace, crafted, spirits |
| event\_timer · 170>190 | e.timer=="event" → count == 1 | [L191 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L191) resonance, creating, spirits, ground, shakes |
| event\_timer · 170>193 | e.timer=="event" → count == 2 | signal #Elder\_Spirit\_of\_Perseverance · 8119, 1 |
| event\_timer · 170>195 | e.timer=="event" → count == 3 | [L196 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L196) Spirit, Wisdom, Hear, consciousness, offerings, overcome, presence, strength · request |
| event\_timer · 170>197 | e.timer=="event" → count == 4 | signal #Elder\_Spirit\_of\_Understanding · 8120, 1 |
| event\_timer · 170>199 | e.timer=="event" → count == 5 | [L200 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L200) Norrathian, Ruchu, understands, language, spirits, immana, kiratu |
| event\_timer · 170>201 | e.timer=="event" → count == 6 | [L202 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L202) Spirit, Wisdom, confused, circle, inside, dazed, fades • spawn2 #Elder\_Spirit\_of\_Wisdom · 8125, 0, 0, 45.15, 61.72, 17.13, 74 |
| event\_timer · 170>204 | e.timer=="event" → count == 7 | [L205 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L205) continue, spirits, chant |
| event\_timer · 170>206 | e.timer=="event" → count == 9 | [L207 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L207) Spirit, Patience, bright-eyed, appears, looking, ether, tired • spawn2 #Elder\_Spirit\_of\_Patience · 8126, 0, 0, 45.1, 67.5, 17.13, 192 |
| event\_timer · 170>209 | e.timer=="event" → count == 10 | signal #Elder\_Spirit\_of\_Wisdom · 8125, 1 |
| event\_timer · 170>211 | e.timer=="event" → count == 11 | [L212 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L212) Spirit, Discord, chanting, furrowed, shadows, spirits, louder |
| event\_timer · 170>213 | e.timer=="event" → count == 12 | [L214 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L214) Magic, revealing, chanting, nothing, echoes, sparks |
| event\_timer · 170>215 | e.timer=="event" → count == 13 | [L216 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L216) Spirit, disappears, appears, unable, realm, grip |
| event\_timer · 170>217 | e.timer=="event" → count == 14 | [L218 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L218) chanting, rattling, talisman, respond, spirits |
| event\_timer · 170>219 | e.timer=="event" → count == 16 | [L220 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L220) Finally, Spirit, existence, appears, essence, barely, faded • spawn2 #Elder\_Spirit\_of\_Might · 8124, 0, 0, 50.25, 64, 17.13, 380 |
| event\_timer · 170>222 | e.timer=="event" → count == 17 | [L223 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L223) chanting, silence, spirits, slow |
| event\_timer · 170>224 | e.timer=="event" → count == 18 | signal #Elder\_Spirit\_of\_Might · 8124, 1 |
| event\_timer · 170>226 | e.timer=="event" → count == 19 | [L227 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L227) Discord, Norrath, strengthen, deafening, existence, becoming, ethereal · gratitude |
| event\_timer · 170>228 | e.timer=="event" → count == 20 | [L229 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L229) \[faithful heyokah\] · faithful, heyokah, indeed, shaman, state · variable • [L229 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Enlightenment.lua#L229) faithful, heyokah • stop\_timer "event" • set\_timer "depop\_spirits", 10\*1000 |
| event\_timer · 236 | e.timer=="depop\_spirits" | stop\_timer "depop\_spirits" • depop\_all 8119 • depop\_all 8120 • depop\_all 8121 • depop\_all 8122 • depop\_all 8123 • depop\_all 8124 • depop\_all 8125 • depop\_all 8126 |

## I01998

**Elder Spirit of Might** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Might.lua)

NPC candidates 8124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Might.lua#L3) remember, forgive, risked, saving, shaman · question |
| event\_spawn · - | — | set\_timer "setapp", 1000 |
| event\_timer · - | — | SetAppearance 3 |

## I01999

**Elder Spirit of Patience** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Patience.lua)

NPC candidates 8126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "setapp", 1000 |
| event\_timer · - | — | SetAppearance 3 |

## I02000

**Elder Spirit of Perseverance** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Perseverance.lua)

NPC candidates 8119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Perseverance.lua#L3) Turn, greatness, steadfast, heyokah, spirits, wasichu · request |

## I02001

**Elder Spirit of Understanding** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Understanding.lua)

NPC candidates 8120

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Understanding.lua#L3) Spirit, Patience, Discord, collective, influences, strength, failing, dismal · request |

## I02002

**Elder Spirit of Wisdom** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Wisdom.lua)

NPC candidates 8125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Elder_Spirit_of_Wisdom.lua#L3) understand, blessings, thousand, heyokah, respect · gratitude |
| event\_spawn · - | — | set\_timer "setapp", 1000 |
| event\_timer · - | — | SetAppearance 3 |

## I02013

**Falia Frikniller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Falia_Frikniller.lua)

NPC candidates 383070

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Falia_Frikniller.lua#L4) Aye, Anyway, Freeport, Wow, Rivervale, That's, Falia's, Foot, Combs, Footwear, Safe, beautiful, anything, business · greeting, trade, question |
| event\_trade · 11 | Letter to Falia #18925 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Falia_Frikniller.lua#L12) Heh, Bah, Knowing, Grenny, grandfather's, delivering, necklace, probably, already · request, gratitude, conflict, question • SummonItem Broken Heirloom Necklace #13159 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02014

**Genniau Noghce** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua)

NPC candidates 383112

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Genniau_Noghce.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02015

**Gern Tassel** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Gern_Tassel.lua)

NPC candidates 383129

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Full Muffin Crate #1839 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Gern_Tassel.lua#L7) obviously, business, promised, muffins, payment • GiveCash 0, 0, 6, 0 • Faction Coalition of Tradefolk #229 2 • Faction Knights of Truth #281 2 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02016

**Ginehl Wiquar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ginehl_Wiquar.lua)

Empty file. No dialogue inferred.

## I02017

**Glyssa Sonshaw** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Glyssa_Sonshaw.lua)

NPC candidates 383182

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Sealed Parchment #1772 + Odd Cold Iron Necklace #14585 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Glyssa_Sonshaw.lua#L8) Brell, Serilis, Deliver, information, construct, enlighten, reluctant, follower · request • SummonItem Odd Cold Iron Necklace #14585 • SummonItem Sealed Parchment #1779 • Faction Arcane Scientists #220 10 • Faction Knights of Truth #281 2 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02018

**Groflah Steadirt** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Groflah_Steadirt.lua)

NPC candidates 383200

**Inputs** · hail / ariska zimel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Groflah_Steadirt.lua#L7) Certainly, Groflah's, Forge, adventurer, deserves, hardened, yourself, prowess · greeting |
| event\_say · 8 | e.message:findi("ariska zimel") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Groflah_Steadirt.lua#L9) Zimel, busy, mean, talk · standing |
| event\_trade · 16 | Sealed Letter #18820 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Groflah_Steadirt.lua#L17) Steel, Warrior, Rivervale, Commonlands, Larn, Brugal, possession, craftsmen, engraved, believe, workers · request, directions • AddEXP 100 |
| event\_trade · 20 | Reward Raw Short Sword #13919 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Groflah_Steadirt.lua#L21) sharpen, better, blade, heard, fray • SummonItem Groflah's Stoutbite #5418 • Faction Coalition of Tradefolk #229 10 • Faction Knights of Truth #281 10 • Faction Merchants of Qeynos #291 10 • Faction Coalition of Tradefolk Underground #336 10 • AddEXP 500 |
| event\_trade · 29 | Tattered Flier #18818 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Groflah_Steadirt.lua#L30) Zimel's, Blades, Hmmm, Meet, Seafarer's, sequence, hanging, entire, gutted, inside · request, directions, trade, question • SummonItem Tattered Flier #18818 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02019

**Guard Willia** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Guard_Willia.lua)

NPC candidates 383270, 8110

**Inputs** · hail / freeport militia / why are you here / merko to forgive

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2400000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Guard_Willia.lua#L7) \[Freeport Militia\] · Freeport, Militia, group, leave, vile · standing • set\_timer "cry", 30000 |
| event\_say · 9 | e.message:findi("freeport militia") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Guard_Willia.lua#L10) \[here\] · Little, forgiveness, militia, nothing, thought, local |
| event\_say · 11 | e.message:findi("why are you here") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Guard_Willia.lua#L12) \[Merko to forgive\] · Merko, forgive, militia, escape, came |
| event\_say · 13 | e.message:findi("merko to forgive") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Guard_Willia.lua#L14) \[Willia\] · Merko, Willia, altercation, encounter, forgive, somehow, answer |
| event\_timer · 19 | e.timer == "depop" | depop |
| event\_timer · 21 | e.timer == "cry" | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Guard_Willia.lua#L22) \[Freeport Militia\] · Freeport, Militia, Marr, Merko, Uncle, underneath, nobody, people, wanted, mercy · request, question • stop\_timer "cry" |

## I02004

**Gubbly Gippledo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Gubbly_Gippledo.lua)

NPC candidates 383233

**Inputs** · hail / trouble / story / went terribly wrong / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Gubbly_Gippledo.lua#L4) \[trouble\] · trouble, afraid, friend, mood, talk · greeting |
| event\_say · 5 | e.message:findi("trouble") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Gubbly_Gippledo.lua#L6) \[story\] · nothing, afraid, really, story |
| event\_say · 7 | e.message:findi("story") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Gubbly_Gippledo.lua#L8) \[went terribly wrong\] · Shin, Master, Grubbus, Gukta, Freeport, Paladins, Marr, Frogloks, South, friendship, accepted, generous, selected, terribly · directions |
| event\_say · 9 | e.message:findi("went terribly wrong") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Gubbly_Gippledo.lua#L10) \[help\] · Soon, God, necromancer, completely, dispatched, surrounded, attempted |
| event\_say · 11 | e.message:findi("help") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Gubbly_Gippledo.lua#L12) However, South, Gukta's, Truthbringer, Oasis, disrespect, specially, addition, identify, intended · directions |
| event\_trade · 19 | ? #55030 + ? #55029 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/%2523Gubbly_Gippledo.lua#L20) Magnificent, Paladin, Marr, Marr's, Gukta, Bibsy, Gakdoo, Shin, Knights, Farewell, compensated, components, dedication, individual · request, gratitude · variable • SummonItem ? #55032 • SummonItem ? #55031 • Faction Citizens of Gukta #1719 2 • Faction Guktan Elders #1718 2 • Faction High Council of Gukta #1716 2 • Faction Lorekeepers of Gukta #1717 2 • Faction Protectors of Gukta #1709 2 • AddEXP 4000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02020

**Gygus Remnara** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Gygus_Remnara.lua)

NPC candidates 383208

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18738) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Gygus_Remnara.lua#L12) Temple, Marr, Gygus, Remnara, Read, individual, important, inventory, training, looking · greeting, standing |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Gygus_Remnara.lua#L18) Temple, Marr, Gygus, Remnara, High, Sentinel, Sentries, Passion, Priests, paladins, welcomes, protect, charge, within |
| event\_trade · 25 | Tattered Note #18738 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Gygus_Remnara.lua#L26) Sentries, Passion, Temple, Marr, Wear, Mithaniel, Erollisi, protectors, remember, deities, priests, welcome · directions, greeting • SummonItem Faded Purple Tunic\* #13554 • Faction Priests of Marr #362 100 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02021

**Hemia Skemner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hemia_Skemner.lua)

NPC candidates 383109

**Inputs** · hail / fellow scientist / lydl mastat / teach lydl a lesson

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hemia_Skemner.lua#L11) \[fellow scientist\] · Academy, Arcane, Science, knowledge, scientist, whatever, visitor, welcome · directions, greeting, question |
| event\_say · 12 | e.message:findi("fellow scientist") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hemia_Skemner.lua#L13) \[Lydl Mastat\] · Lydl, Mastat, conducting, knowledge, research, science, arcane |
| event\_say · 14 | e.message:findi("lydl mastat") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hemia_Skemner.lua#L15) \[teach Lydl a lesson\] · Lydl, Mastat, Freeport, Someone, apprentice, breathing, outskirts, boasting, formula |
| event\_say · 16>17 | e.message:findi("teach lydl a lesson") → faction\_allows\_quest(e) | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hemia_Skemner.lua#L18) Freeport, Nothing, Slay, experimental, spellbook, powerful, appears, locked · request, hunt |
| event\_say · 16>19 | e.message:findi("teach lydl a lesson") → otherwise | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hemia_Skemner.lua#L20) Academy, Arcane, Science, matters, trust · standing |
| event\_trade · 28 | Locked Book #13863 |  |
| event\_trade · 28>29 | Locked Book #13863 → faction\_allows\_quest(e) | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hemia_Skemner.lua#L30) justice, magic, world, done · variable • Faction Arcane Scientists #220 10 • Faction Knights of Truth #281 2 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • AddEXP 500 • GiveCash 9, 9, 5, 0 |
| event\_trade · 28>38 | Locked Book #13863 → otherwise | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hemia_Skemner.lua#L39) Academy, Arcane, Science, matters, trust · standing • SummonItem Locked Book #13863 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02022

**Hollish Tnoops** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hollish_Tnoops.lua)

NPC candidates 383271

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200 |
| event\_timer · 6 | e.timer == "depop" | depop |

## I02023

**Hyrill Pon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hyrill_Pon.lua)

NPC candidates 383113

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hyrill_Pon.lua#L4) Leave, Can't, sorrows, drown, peace · standing, question |
| event\_trade · 11>12 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Necromancer" or player:Class() == "Wizard" → Torn Parchment #18010 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Hyrill_Pon.lua#L13) Peh, Wun, Toque, Yiz, Hmm, Lynuga, Yeah, Foreign, Quarter, Neria, Highpass, Hold, Grobb, intelligence • Faction Commons Residents #346 3 • Faction The Freeport Militia #330 3 • Faction Knights of Truth #281 3 • Faction Priests of Marr #362 3 • Faction NoFaction #0 0 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02024

**Janam Rekish** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Janam_Rekish.lua)

NPC candidates 383108

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Janam_Rekish.lua#L4) Rebby, Though, Them's, donations, merchants, nothin', regular, suppose · greeting, trade |
| event\_trade · 11 | Note to Janam #18015 | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Janam_Rekish.lua#L12) Harkin, scribbles, heads, both, gets, lose · standing • SummonItem Note to Harkin #18016 • AddEXP 375 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02025

**Jemoz Lerkarson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jemoz_Lerkarson.lua)

NPC candidates 383243

**Inputs** · hail / fallen knight / true organizer / devoted to truth / crush the freeport militia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jemoz_Lerkarson.lua#L6) \[devoted to truth\] · Bless, Hall, Truth, Truthbringer, blessings, righteous, assemble, converts, deities · greeting |
| event\_say · 7 | e.message:findi("fallen knight") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jemoz_Lerkarson.lua#L8) \[crush the Freeport Militia\] · Sir, Lucan, Lere, Freeport, Militia, Truth, organizer, beside, d'lere, fallen, knight |
| event\_say · 9 | e.message:findi("true organizer") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jemoz_Lerkarson.lua#L10) Captain, Hazran, Freeport, Militia, Lucan, relegating, commander, collapse, together, brutes · request, directions, gratitude |
| event\_say · 11>12 | e.message:findi("devoted to truth") → fac \< 5 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jemoz_Lerkarson.lua#L13) \[fallen knight / crush the Freeport Militia\] · Marr, Freeport, Truthbringer, Militia, followed, welcome, begins, fallen, knight · greeting • CastSpell 11, player.ID |
| event\_say · 11>15 | e.message:findi("devoted to truth") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jemoz_Lerkarson.lua#L16) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 18>19 | e.message:findi("crush the freeport militia") → fac \< 5 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jemoz_Lerkarson.lua#L20) Marr, Slay, Thieves, depravity, murderers, darkness, deserve, militia · request, hunt, gratitude, greeting, conflict |
| event\_say · 18>21 | e.message:findi("crush the freeport militia") → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jemoz_Lerkarson.lua#L22) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_trade · 30 | Damaged Militia Helm #13921 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jemoz_Lerkarson.lua#L31) \[true organizer\] · Bless, Marr, Militia, Soon, organizer, continue, grateful, strength, crusade · request, hunt, gratitude • SummonItem pool Spell: Furor #15560 \| Spell: Root #15230 \| Spell: Center #15219 \| Spell: Fear #15229 \| Spell: Invigor #15222 \| Spell: Healing #15012 • CastSpell 200, player.ID • Faction Knights of Truth #281 3 • Faction Priests of Marr #362 3 • Faction Dismal Rage #271 -10 • Faction The Freeport Militia #330 -10 • Faction Steel Warriors #311 10 • AddEXP 5000 |
| event\_trade · 41 | Human Head #12142 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jemoz_Lerkarson.lua#L42) Lucan, Alas, Beware, Freeport, Militia, Marr, Valeron, Dushire, Knights, Truth, attempted, assault, lookout, paladin · hunt, gratitude, warning • SummonItem pool Spell: Abundant Food #15053 \| Spell: Atone #15480 \| Spell: Word of Health #15135 • Faction Knights of Truth #281 3 • Faction Priests of Marr #362 3 • Faction Dismal Rage #271 -10 • Faction The Freeport Militia #330 -10 • Faction Steel Warriors #311 10 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02026

**Jyle Windshot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jyle_Windshot.lua)

NPC candidates 383079

**Inputs** · hail / treant wood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jyle_Windshot.lua#L6) looking · greeting, question |
| event\_say · 7>8 | e.message:findi("treant wood") → fac \< 6 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jyle_Windshot.lua#L9) Faydarks, Freeport, Small, Lantern, Treant, Wood, dangerous, courier, require, closer, filled |
| event\_say · 7>10 | e.message:findi("treant wood") → otherwise | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jyle_Windshot.lua#L11) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · 19 | Small Lantern #13003 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Jyle_Windshot.lua#L20) Mostly, Highkeep, lantern, friend, thanks, night, card · gratitude • SummonItem pool Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Heart #12334 • Faction Faydarks Champions #246 1 • Faction King Tearis Thex #279 1 • Faction Clerics of Tunare #226 1 • Faction Soldiers of Tunare #310 1 • Faction Crushbone Orcs #234 -1 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02027

**Kalatrina Plossen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Kalatrina_Plossen.lua)

NPC candidates 383002

**Inputs** · hail / what serve the will of the truthbringer / i serve the will of the truthbringer \| will serve the will of the truthbringer / zimel's blades

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Kalatrina_Plossen.lua#L6) \[serve the will of the Truthbringer\] · Hall, Truth, Knights, Lucan, Truthbringer, loosening, militia, welcome, d'lere, knight · directions, greeting |
| event\_say · 7 | e.message:findi("what serve the will of the truthbringer") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Kalatrina_Plossen.lua#L8) Shame, Hall, Truth, Still, Mithaniel, Marr, Truthbringer, Him, crushing, suppress, beliefs, living, built |
| event\_say · 9>10 | e.message:findi("i serve the will of the truthbringer") or e.message:findi("will serve the will of the truthbringer") → fac \< 5 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Kalatrina_Plossen.lua#L11) Stand, Say, Truth, infiltrate, prisoners, services, careful, militia · directions, warning • SummonItem Sealed Letter #18817 |
| event\_say · 9>13 | e.message:findi("i serve the will of the truthbringer") or e.message:findi("will serve the will of the truthbringer") → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Kalatrina_Plossen.lua#L14) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 16>17 | e.message:findi("zimel's blades") → fac \< 5 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Kalatrina_Plossen.lua#L18) Lucan, Soulfire, Seek, condemned, searching, building, visited, rumors · directions, question |
| event\_say · 16>19 | e.message:findi("zimel's blades") → otherwise | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Kalatrina_Plossen.lua#L20) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_trade · 28 | Tattered Flier #18818 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Kalatrina_Plossen.lua#L29) \[Zimel's Blades\] · Zimel's, Blades, Hmmmmm, Office, People, Rashinda, Freeport, remainder, happened, doesn't, existed, writing · question • Faction The Freeport Militia #330 -1 • Faction Steel Warriors #311 1 • Faction Knights of Truth #281 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02028

**Klom Jysun** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua)

NPC candidates 383253

**Inputs** · hail / monk / interested / various components / cap / bracer / sleeve / sandal / trouser / glove / robe / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L4) \[monk\] · Pleasure, Klom, Jysun, Grandmaster, Ashen, Order, Freeport, Nowadays, Fist, sometime, training, members, watched, change · question · variable |
| event\_say · 5>6 | player:Class() == "Monk" → e.message:findi("monk") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L7) \[interested\] · navigational, interested, gathering, crafting, disciple |
| event\_say · 5>8 | player:Class() == "Monk" → e.message:findi("interested") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L9) \[various components / want\] · Ashen, Order, First, Fistfighters, Sewing, Kit, Inside, Loom, appropriate, components, component, materials, crafting • SummonItem Fistfighters Sewing Kit #17261 |
| event\_say · 5>11 | player:Class() == "Monk" → e.message:findi("various components") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L12) \[Cap / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes / want to craft\] · Freeport, Stonehand, Cap, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes, challenge, component, crafting, monsters, patterns · request |
| event\_say · 5>13 | player:Class() == "Monk" → e.message:findi("cap") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L14) 2, Matted, Lion, Pelts, 1, Malachite, Snake, Scales, Cloth, Cap, Loom, Stonehand, certainly, important • SummonItem Enchanted Cap Pattern #22583 |
| event\_say · 5>16 | player:Class() == "Monk" → e.message:findi("bracer") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L17) 1, Matted, Lion, Pelt, 2, Rat, Ears, Coyote, Cloth, Wristband, Loom, Bracer, Stonehand, seriously • SummonItem Enchanted Bracer Pattern #22584 |
| event\_say · 5>19 | player:Class() == "Monk" → e.message:findi("sleeve") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L20) 2, Matted, Lion, Pelts, Tails, Cloth, Sleeves, Loom, Stonehand, representation, especially, assembly, material, bruises • SummonItem Enchanted Sleeves Pattern #22586 |
| event\_say · 5>22 | player:Class() == "Monk" → e.message:findi("sandal") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L23) Lightweight, Sandals, Stoenhand, 3, Matted, Lion, Pelts, 1, Giant, Spider, Egg, Sack, 2, Severed · request • SummonItem Enchanted Sandals Pattern #22585 |
| event\_say · 5>25 | player:Class() == "Monk" → e.message:findi("trouser") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L26) Trousers, Initiate, Ashen, Fist, 4, Matted, Lion, Pelts, 1, Cutthroat, Insignia, Ring, Spider, Venom • SummonItem Enchanted Trousers Pattern #22587 |
| event\_say · 5>28 | player:Class() == "Monk" → e.message:findi("glove") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L29) 3, Matted, Lion, Pelts, 1, Giant, Scarab, Eye, Rat, Whisker, Ale, Armadillo, Carapace, Loom • SummonItem Enchanted Gloves Pattern #22588 |
| event\_say · 5>31 | player:Class() == "Monk" → e.message:findi("robe") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L32) \[favor\] · 5, Matted, Lion, Pelts, 1, High, Quality, Cat, Pelt, Mane, Leaf, Scarab, Carapace, Giant • SummonItem Enchanted Robe Pattern #22589 |
| event\_say · 5>34 | player:Class() == "Monk" → e.message:findi("favor") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L35) Grandmaster, Hall, Truth, Firansad, Orc, Toes, presented, becoming, headband, insisted, intended · request, directions, gratitude |
| event\_trade · 43>44 | player:Class() == "Monk" → Kloms Blessed Headband #9934 + Orc Toes #9920 + Orc Toes #9920 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Klom_Jysun.lua#L45) knuckles, work · variable • SummonItem Kloms Brass Knuckles #9939 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02029

**Krazen Loosh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Krazen_Loosh.lua)

Empty file. No dialogue inferred.

## I02030

**Lady Shae** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lady_Shae.lua)

NPC candidates 383073

**Inputs** · hail / no house / steel warriors sent me / shintl / house of pancakes / house of style / dyllin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lady_Shae.lua#L4) \[house\] · Lady, Shae, House, Dumas, someone, always, meet · greeting, question |
| event\_say · 5 | e.message:findi("no house") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lady_Shae.lua#L6) evening, snobs, care, hang, kind · trade, question |
| event\_say · 7 | e.message:findi("steel warriors sent me") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lady_Shae.lua#L8) \[Shintl\] · Militia, Shintl, Lowbrew, checking, appears, ignored, leaving, coming · gratitude, trade |
| event\_say · 9 | e.message:findi("shintl") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lady_Shae.lua#L10) Teir, Dal, Mail, Let's, delivered, innkeeper, nightmare, teir'dal, mention |
| event\_say · 11 | e.message:findi("house of pancakes") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lady_Shae.lua#L12) pancakes, house |
| event\_say · 13 | e.message:findi("house of style") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lady_Shae.lua#L14) guessed |
| event\_say · 15 | e.message:findi("dyllin") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lady_Shae.lua#L16) Dyllin, Qeynos, Antonius, Highpass, Hold, yesterday, holding, guard, heard, sweet |
| event\_trade · 25 | White Wine #13031 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lady_Shae.lua#L26) \[need the mail for room two\] · Pandos, Pardon, Anyway, 2, Dark, Elf, Innkeeper, receiving, forever, getting, telling, usually · gratitude • Faction Faydarks Champions #246 2 • AddEXP 150 |
| event\_trade · 30 | Red Wine #13030 + Red Wine #13030 + Red Wine #13030 + Red Wine #13030 |  |
| event\_trade · 33 | Red Wine #13030 + Red Wine #13030 + Red Wine #13030 |  |
| event\_trade · 35 | Red Wine #13030 + Red Wine #13030 |  |
| event\_trade · 37 | Red Wine #13030 |  |
| event\_trade · 41 | wine \> 0 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lady_Shae.lua#L43) spilling, secrets · gratitude |
| event\_trade · 48 | morewine == 1 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lady_Shae.lua#L49) \[Dyllin\] · Antonius, Bayle, Mister, Dyllin, Oooooh, relationship, committed, riddance, another, someone · directions, standing • Faction Fel Guard #156 2 • AddEXP 165 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02031

**Lanis Herion** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lanis_Herion.lua)

NPC candidates 383226

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02032

**Lorme Tredore** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lorme_Tredore.lua)

NPC candidates 383220

**Inputs** · trades / second book

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18740) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lorme_Tredore.lua#L13) Lorme, Tredore, Magician, Guild, Master, inventory, training, figure, friend, begin · greeting |
| event\_say · 18 | e.message:findi("trades") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lorme_Tredore.lua#L19) \[second book\] · Inside, interested, different, ourselves, typically, advanced · request, directions, question • SummonItem ? #51121 |
| event\_say · 21 | e.message:findi("second book") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lorme_Tredore.lua#L22) requested, second, volume, serve, book • SummonItem ? #51122 |
| arcane\_newbie\_note · - | — | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lorme_Tredore.lua#L28) \[trades\] · Academy, Arcane, Sciences, Lorme, Tredore, Master, Magician, Shana, Liskia, experienced, developing, available, gathering, represent · request, greeting · variable |
| arcane\_newbie\_note · - | — | SummonItem Used Violet Robe\* #13559 |
| arcane\_newbie\_note · - | — | Faction Arcane Scientists #220 100 |
| arcane\_newbie\_note · - | — | Faction Knights of Truth #281 25 |
| arcane\_newbie\_note · - | — | Faction Opal Darkbriar #296 -15 |
| arcane\_newbie\_note · - | — | Faction The Freeport Militia #330 -15 |
| arcane\_newbie\_note · - | — | AddEXP 100 |
| fleshy\_orb\_reward · - | — | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Lorme_Tredore.lua#L39) Guard, Jenkins, appreciation, yesterday, bringing, training, require · request, gratitude |
| fleshy\_orb\_reward · - | — | SummonItem Fine Steel Scimitar #5353 |
| fleshy\_orb\_reward · - | — | Faction Priests of Life #341 5 |
| fleshy\_orb\_reward · - | — | Faction Knights of Thunder #280 1 |
| fleshy\_orb\_reward · - | — | Faction Guards of Qeynos #262 2 |
| fleshy\_orb\_reward · - | — | Faction Antonius Bayle #219 1 |
| fleshy\_orb\_reward · - | — | GiveCash 0, 12, 5, 0 |
| fleshy\_orb\_reward · - | — | AddEXP 100 |
| event\_trade · 53 | Tattered Note #18740 | arcane\_newbie\_note arcane\_newbie\_note e |
| event\_trade · 55 | Fleshy Orb #13951 |  |
| event\_trade · 55>56 | Fleshy Orb #13951 → player:GetFaction(NPC) \< 5 | fleshy\_orb\_reward fleshy\_orb\_reward e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02033

**Merko Quetalis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Merko_Quetalis.lua)

NPC candidates 383009

**Inputs** · hail / summoned to the hall of truth / squire / small task / token of generosity / test of truth / Who is willia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Merko_Quetalis.lua#L4) \[summoned to the Hall of Truth\] · Hall, Truth, Freeport, Militia, oppression, citizens, summoned, citizen, dealing · directions, greeting, question |
| event\_say · 5 | e.message:findi("summoned to the hall of truth") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Merko_Quetalis.lua#L6) \[squire / Test of Truth\] · Hall, Test, Truth, nobility, summoned, squires, squire, pass · question |
| event\_say · 7 | e.message:findi("squire") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Merko_Quetalis.lua#L8) \[small task\] · Squire, Being, Hall, Truth, Remember, perfectly, becoming, protect, welcome, always · greeting |
| event\_say · 9 | e.message:findi("small task") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Merko_Quetalis.lua#L10) Venture, Commonlands, Altunic, Jartin, Hand, friend, lives, noble, works, home · directions • SummonItem Note #18896 |
| event\_say · 12 | e.message:findi("token of generosity") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Merko_Quetalis.lua#L13) North, Seek, Stand, tarantulas, creature, deserts, dreaded, require · request, directions |
| event\_say · 14 | e.message:findi("test of truth") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Merko_Quetalis.lua#L15) Knights, Truth, Testimony, generosity, respected, survives, bravery, become |
| event\_say · 16 | e.message:findi("Who is willia") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Merko_Quetalis.lua#L17) Lucan, Freeport, Militia, nobility, belongs, ordered, member, niece · hunt, conflict |
| event\_trade · 24 | Spider Venom Sac #14018 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Merko_Quetalis.lua#L25) Test, Truth, tarantula, powerful, yourself, bravery, chance · request, hunt, gratitude • SummonItem Token of Bravery #12144 • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • AddEXP 100 |
| event\_trade · 34 | Token of Bravery #12144 + Token of Generosity #13865 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Merko_Quetalis.lua#L35) Inside, Victory, Remember, Send, Marr, afterlife, judgement, opponent, thoughts, across · request, directions • unique\_spawn Guard\_Willia · 383270, 0, 0, -214, 850, -214, 128 • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • AddEXP 100 |
| event\_trade · 44 | Token of Truth #13866 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Merko_Quetalis.lua#L45) Freeport, Militia, Knights, Truth, Beware, Marr, allegiance, followers, performed, despise, surely · warning • SummonItem Testimony #18828 • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • AddEXP 100 • GiveCash 0, 0, 6, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02034

**Nusk Treton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Nusk_Treton.lua)

NPC candidates 383190

**Inputs** · hail / arcane scientist / locked journal / seek out Lenka / arcane scientist \| locked journal \| seek out Lenka

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Nusk_Treton.lua#L6) \[arcane scientist\] · Freeport, Norrath, scientist, wondrous, arcane, place, trade · question |
| event\_say · 7>8 | fac \< 5 → e.message:findi("arcane scientist") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Nusk_Treton.lua#L9) \[locked journal\] · Grand, Freeport, Alas, awaiting, compiled, remember, research, academy · request |
| event\_say · 7>10 | fac \< 5 → e.message:findi("locked journal") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Nusk_Treton.lua#L11) \[seek out Lenka\] · Anon, Lenka, Stoutheart, colleague, counting, ak'anon, already, private · request, directions |
| event\_say · 7>12 | fac \< 5 → e.message:findi("seek out Lenka") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Nusk_Treton.lua#L13) Lenka, Stoutheart, Freeport, appreciative, strongbox, forward, inquire, journal · request, directions |
| event\_say · 15>16 | fac == 5 → e.message:findi("arcane scientist") or e.message:findi("locked journal") or e.message:findi("seek out Lenka") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Nusk_Treton.lua#L17) Academy, Arcane, Science, Perform, Tara, Neklene, mouth, prove, tasks, worth, word |
| event\_say · 19>20 | fac \> 5 → e.message:findi("arcane scientist") or e.message:findi("locked journal") or e.message:findi("seek out Lenka") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Nusk_Treton.lua#L21) Academy, Arcane, Science, faithful, member, leave, sight, ally · standing |
| event\_trade · 30>31 | fac \< 5 → Strongbox #13860 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Nusk_Treton.lua#L32) Grand, Most, fantastic, complete, research, little, money · gratitude • Faction Arcane Scientists #220 3 • Faction Arcane Scientists #220 1 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -5 • Faction The Freeport Militia #330 -5 • AddEXP 100 • GiveCash 2, 10, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02035

**Onytir Seavin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Onytir_Seavin.lua)

NPC candidates 383119

**Inputs** · hail / riddles / story / common goal / participants

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Onytir_Seavin.lua#L3) \[riddles\] · riddles · greeting, question · variable |
| event\_say · 4 | e.message:findi("riddles") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Onytir_Seavin.lua#L5) \[story\] · However, adventures, riddles, solving, adept, story |
| event\_say · 6 | e.message:findi("story") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Onytir_Seavin.lua#L7) \[common goal\] · adventurers, together, traveled, friends, rag-tag |
| event\_say · 8 | e.message:findi("common goal") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Onytir_Seavin.lua#L9) \[participants\] · accumulation, participants, scarecrows, adventure, anything · trade, question |
| event\_say · 10 | e.message:findi("participants") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Onytir_Seavin.lua#L11) Livius, Maximus, Moonglumm, Riptear, Rhuigha, Spirithealer, Littlun, Bigheart, Jaras, Loupgeist, Balshazzar, Synapse, Ironking, Riverraine |

## I02036

**Opal Darkbriar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Opal_Darkbriar.lua)

NPC candidates 383198

**Inputs** · trades / second book

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 9 | player:HasItem(18739) | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Opal_Darkbriar.lua#L10) Opal, Darkbriar, Wizard, Guild, Master, inventory, training, figure, friend, begin · greeting |
| event\_say · 15 | e.message:findi("trades") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Opal_Darkbriar.lua#L16) \[second book\] · Inside, interested, different, ourselves, typically, advanced · request, directions, question • SummonItem ? #51121 |
| event\_say · 18 | e.message:findi("second book") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Opal_Darkbriar.lua#L19) requested, second, volume, serve, book • SummonItem ? #51122 |
| event\_trade · 27 | Tattered Note #18739 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Opal_Darkbriar.lua#L28) \[trades\] · Academy, Arcane, Sciences, Here's, Shana, Liskia, experienced, developing, available, gathering, instruct · request, greeting • SummonItem Patched Violet Robe\* #13558 • Faction Arcane Scientists #220 100 • Faction Knights of Truth #281 25 • Faction Opal Darkbriar #296 -15 • Faction The Freeport Militia #330 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02005

**Orc Centurion** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/383269.lua)

NPC candidates 383269

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Large Crate of Mining Supplies #19930 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/383269.lua#L8) Arg • SummonItem Rough Blue Gem #19918 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02037

**Palious Jarten** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Palious_Jarten.lua)

NPC candidates 383219

**Inputs** · hail / cure disease

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Palious_Jarten.lua#L3) \[cure disease\] · Mithaniel, Marr, Him, clerics, disease, mention, require, tribute · trade · variable |
| event\_say · 4 | e.message:findi("cure disease") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Palious_Jarten.lua#L5) 10, disease, require, coins, cost, cure · trade |
| event\_trade · 12 | gold 10 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Palious_Jarten.lua#L13) Mithaniel, Marr, brightly, valor, burn, soul • CastSpell 213, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02038

**Palon Deskeb** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Palon_Deskeb.lua)

NPC candidates 383169

**Inputs** · hail / marr minnow / get the minnow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Palon_Deskeb.lua#L11) \[Marr Minnows\] · Pleased, Academy, Marr, Minnows, underneath, flourish, clear, shame, sorts · question · variable |
| event\_say · 12 | e.message:findi("marr minnow") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Palon_Deskeb.lua#L13) \[get the minnow\] · Marr, Minnow, Temple, someone, swims, dead, live, near |
| event\_say · 14>15 | e.message:findi("get the minnow") → academy\_trusts\_player(e) | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Palon_Deskeb.lua#L16) Offer, Maybe, minnows, swim · request • SummonItem Jar of Liquid #13861 |
| event\_say · 14>18 | e.message:findi("get the minnow") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Palon_Deskeb.lua#L19) Academy, Arcane, Science, Perform, Tara, Neklene, proven, return, tasks, trust, worth · request, standing |
| event\_trade · 27 | Fish in a Jar #13862 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Palon_Deskeb.lua#L28) Marr, Minnow, Academy, Arcane, Science, beautiful, aquarium, friend, reward, grand · gratitude • SummonItem pool Torch #13002 \| Ration #13007 • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • AddEXP 100 • GiveCash 6, 10, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02039

**Pandos Flintside** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Pandos_Flintside.lua)

NPC candidates 383082

**Inputs** · hail / brownloe bakery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | Bakery == 0 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Pandos_Flintside.lua#L7) strangers, converse, course, muffin, unless · greeting, question |
| event\_say · 5>8 | Bakery == 0 → e.message:findi("brownloe bakery") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Pandos_Flintside.lua#L9) Lady, Shae, friend, minute, thanks, close, fine · gratitude • start 77 • set\_timer "Pandos", 5000 |
| event\_trade · 21 | Muffin #13014 + Muffin #13014 + Muffin #13014 + Muffin #13014 |  |
| event\_trade · 23 | Muffin #13014 + Muffin #13014 + Muffin #13014 |  |
| event\_trade · 25 | Muffin #13014 + Muffin #13014 |  |
| event\_trade · 27 | Muffin #13014 |  |
| event\_trade · 31 | muffin \> 0 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Pandos_Flintside.lua#L33) Mmmm, Don't, Lady, Shae, delicious, bakery, myself, smells, sense · question • Faction Clerics of Tunare #226 1 • Faction Faydarks Champions #246 1 • Faction King Tearis Thex #279 1 • Faction Soldiers of Tunare #310 1 • Faction Crushbone Orcs #234 -1 • AddEXP 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 51 | xloc == -1192 and yloc == -235 and Bakery == 1 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Pandos_Flintside.lua#L54) muffins, famous • signal Pincia\_Brownloe · 383189, 1, 10000 |
| event\_timer · 56 | xloc == -613 and yloc == 100 and Bakery == 2 | stop\_timer "Pandos" |
| event\_signal · 64 | e.signal == 1 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Pandos_Flintside.lua#L65) delicious, tomorrow, duty, i'll · gratitude • signal Pincia\_Brownloe · 383189, 2, 10000 |

## I02040

**Pincia Brownloe** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Pincia_Brownloe.lua)

NPC candidates 383189

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Pincia_Brownloe.lua#L3) Brownloe, Bakery, Nothing, Muffin, compares, muffins, welcome, taste, yearn · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 13 | e.signal == 1 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Pincia_Brownloe.lua#L14) batch, fresh, came, luck, oven • signal Pandos\_Flintside · 383082, 1, 10000 |
| event\_signal · 16 | e.signal == 2 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Pincia_Brownloe.lua#L17) Farewell, tomorrow, ready • signal Pandos\_Flintside · 383082, 2, 10000 |

## I02041

**Ping Fuzzlecutter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ping_Fuzzlecutter.lua)

NPC candidates 383114

**Inputs** · coffin / components / special fire emerald / repair the toupee / mane attraction \| make the mane attraction / make the mane attraction / certain mermaid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("coffin") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ping_Fuzzlecutter.lua#L4) \[components\] · You're, Ping, Fizzlecutter, Freeport, Valeron, components, craftsman, discussed, traipsing, details · question |
| event\_say · 5 | e.message:findi("components") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ping_Fuzzlecutter.lua#L6) \[special fire emerald\] · enchanted, platinum, sapphire, combine, diamond · request, trade • SummonItem Empty Gem Bag #17512 |
| event\_say · 9 | e.message:findi("special fire emerald") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ping_Fuzzlecutter.lua#L10) Last, emeralds, jewelers, traveled, emerald, jeweler |
| event\_say · 11 | e.message:findi("repair the toupee") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ping_Fuzzlecutter.lua#L12) \[Mane Attraction / make the Mane Attraction\] · Mane, Attraction, Seeing, 100, 5, warranty, created, seasons, suppose, always |
| event\_say · 13 | e.message:findi("mane attraction") and not e.message:findi("make the mane attraction") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ping_Fuzzlecutter.lua#L14) Mane, Attraction, Gnome, Charismatic, Unfortunately, attention, catching, warranty, another, created |
| event\_say · 15 | e.message:findi("make the mane attraction") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ping_Fuzzlecutter.lua#L16) \[certain mermaid\] · Hulking, Gorilla, original, tattered, certain, mermaid, require · request |
| event\_say · 17 | e.message:findi("certain mermaid") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ping_Fuzzlecutter.lua#L18) Mane, Attraction, Faydwer, encountered, particular, beautiful, mermaid, tresses |
| event\_trade · 25 | Full Gem Bag #6710 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ping_Fuzzlecutter.lua#L26) Bout, promised, broadly, coffin, rifles, smiles • SummonItem Gem Encrusted Casket #17080 |
| event\_trade · 30 | Clump of Gorilla Hair #12335 + Clump of Gorilla Hair #12335 + Lock of Hair #12338 + Tattered Toupee #12337 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ping_Fuzzlecutter.lua#L31) Mane, Attraction, Guaranteed, Err, 1000, charismatic, warranty, forever, genuine, helper • SummonItem Mane Attraction #12254 • Faction Coalition of Tradefolk #229 3 • Faction Knights of Truth #281 3 • Faction Merchants of Qeynos #291 3 • Faction Coalition of TradeFolk III #5015 3 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02074

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/player.lua#L7) Genniau, Noghce, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I02042

**Plur Etinu** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Plur_Etinu.lua)

NPC candidates 383224

**Inputs** · hail / cure poison / cure disease / healing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Plur_Etinu.lua#L4) \[cure poison / cure disease / need healing\] · Queen, Love, Erollisi, Marr, Freeport, Militia, control, desires, disease, healing, welcome · greeting |
| event\_say · 5 | e.message:findi("cure poison") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Plur_Etinu.lua#L6) Queen, Passion, 3, stingers, perform, require, system, bixie |
| event\_say · 7 | e.message:findi("cure disease") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Plur_Etinu.lua#L8) affliction, portions, perform, purged, zombie |
| event\_say · 9 | e.message:findi("healing") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Plur_Etinu.lua#L10) 10, passion, require, tribute, wounds, power · trade |
| event\_trade · 17 | Zombie Skin #13074 + Zombie Skin #13074 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Plur_Etinu.lua#L18) Power, Passion, disease, purge • CastSpell 213, player.ID |
| event\_trade · 21 | Bixie Stinger #14029 + Bixie Stinger #14029 + Bixie Stinger #14029 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Plur_Etinu.lua#L22) Power, Passion, forced, poison, free • CastSpell 203, player.ID |
| event\_trade · 25 | gold 10 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Plur_Etinu.lua#L26) Erollisi, Marr, unbridled, passion, body, flow • CastSpell 17, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02043

**Puab Closk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Puab_Closk.lua)

NPC candidates 383259

**Inputs** · hail / treant fist / who is clawfist / where is clawfist / skilled monk of the Ashen House \| monk of great skill

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 9 | player:HasItem(18746) | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Puab_Closk.lua#L10) Puab, Closk, Ashen, Order, incredible, inventory, traveller, bearings, training · greeting |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Puab_Closk.lua#L18) \[treant fist\] · Puab, Closk, Master, Ashen, Order, Feel, Learn, Cough, cough-, friend, strike, treant, cobra · greeting |
| event\_say · 19>20 | fac \< 4 → e.message:findi("treant fist") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Puab_Closk.lua#L21) \[skilled monk of the Ashen House\] · Ashen, House, skilled, desire, treant, fists, offer · question |
| event\_say · 19>22 | fac \< 4 → e.message:findi("who is clawfist") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Puab_Closk.lua#L23) Clawfist, Kerran, Norrath, Ashen, Order, knowledge, disiples, dangers, learned, braved |
| event\_say · 19>24 | fac \< 4 → e.message:findi("where is clawfist") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Puab_Closk.lua#L25) Clawfist, Kerrans, Odus, banished, unsure, sent |
| event\_say · 19>26 | fac \< 4 → e.message:findi("skilled monk of the Ashen House") or e.message:findi("monk of great skill") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Puab_Closk.lua#L27) \[Clawfist\] · Clawfist, expecting, banished, family, former, origin · directions • SummonItem Puab's Token #12369 |
| event\_trade · 36 | Tattered Note #18746 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Puab_Closk.lua#L37) Ashen, Order, Brother, Torresk, potential, physical, refining, training, devoted · greeting · variable • SummonItem Torn Cloth Tunic\* #13507 • Faction Ashen Order #361 100 • Faction Knights of Truth #281 15 • Faction Silent Fist Clan #309 5 • AddEXP 100 |
| event\_trade · 44 | Tattered Parchment #28055 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Puab_Closk.lua#L45) performed, brightly, brother, loyalty, service • SummonItem Treant Fists #12344 • Faction Ashen Order #361 10 • Faction Knights of Truth #281 5 • Faction Silent Fist Clan #309 5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02044

**Raenna Griff** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Raenna_Griff.lua)

NPC candidates 383062

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Raenna_Griff.lua#L3) Qeynos, Sentries, Passion, Knights, Truth, Marr, Dismal, Rage, corrupting, suggest, refuge, along, faith · directions, greeting · variable |

## I02045

**Ran-un** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ran-un.lua)

NPC candidates 383240

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spar1", 5000 |
| event\_timer · 6 | e.timer == "spar1" | DoAnim eq.ChooseRandom(1,5,6,7,11,30,45,46,47) |

## I02046

**Rashinda Elore** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rashinda_Elore.lua)

NPC candidates 383088

**Inputs** · hail / blades / ariska zimel / groflah steadirt / condemned

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rashinda_Elore.lua#L3) Rashinda, Elore, Landholder, Manager, downstairs, business, discuss, clerks, direct · greeting |
| event\_say · 4 | e.message:findi("blades") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rashinda_Elore.lua#L5) \[Ariska Zimel / condemned\] · Zimel's, Blades, Ariska, Zimel, East, Freeport, available, condemned, overnight, potential, happened · directions, question |
| event\_say · 6 | e.message:findi("ariska zimel") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rashinda_Elore.lua#L7) Ariska, Zimel, Zimel's, Blades, Groflah, Steadirt, Mostly, disappointed, disappeared, merchandise, blacksmith, charred |
| event\_say · 8 | e.message:findi("groflah steadirt") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rashinda_Elore.lua#L9) Groflah, Steadirt, Groflah's, Forge, Ariska, Zimel's, Freeport, Zimel, apparently, travelers, settling, dwarven, travels |
| event\_say · 10 | e.message:findi("condemned") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rashinda_Elore.lua#L11) Ariska, Zimel's, Loud, disappearance, exploding, structure, building, rumbling |

## I02047

**Rebby Willend** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rebby_Willend.lua)

NPC candidates 383115

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rebby_Willend.lua#L4) Bet, friend, wallet, fulla, money, quick · question |
| event\_trade · 11 | Message to Rebby #18923 | SummonItem Rebby's Rat Whiskers #13158 • AddEXP 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02048

**Reyia Beslin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua)

NPC candidates 383236

**Inputs** · hail / orange sash / red sash / Marnek Jaull \| Marnek Jauli / task / tell me the legend \| tell you the legend / tell me about Kenox \| tell you about Kenox / what happened to Toran / Marnek's wand / Sapphire of Souls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| say\_low\_faction · - | — | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L10) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L15) \[orange sash / red sash\] · Reyia, Beslin, Ashen, Order, Sashes, handing, members, charge, orange, maybe · greeting, question · variable |
| event\_say · 16>17 | e.message:findi("orange sash") → has\_sash\_faction(e) | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L18) Sash, Order, legionnaire's, lightstone, cutthroat, following, insignia · request, standing · variable |
| event\_say · 16>19 | e.message:findi("orange sash") → otherwise | say\_low\_faction say\_low\_faction e |
| event\_say · 22>23 | e.message:findi("red sash") → has\_sash\_faction(e) | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L24) \[task / Marnek Jaull\] · Sash, Order, Norrath, Freeport, Told, Marnek, Jaull, challenge, travelers, children, frighten, toughest · question · variable |
| event\_say · 22>25 | e.message:findi("red sash") → otherwise | say\_low\_faction say\_low\_faction e |
| event\_say · 28 | e.message:findi("Marnek Jaull") or e.message:findi("Marnek Jauli") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L29) Marnek, Jaull, Burning, Prince, Solusek, Dead, Antonica, Over, Prexus, Oceanlord, Though, Legends, Marnek's, necromancers · request, hunt, standing |
| event\_say · 30 | e.message:findi("task") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L31) \[tell you the legend / Marnek's wand / Sapphire of Souls\] · Marnek, Burning, Dead, Marnek's, Sapphire, Souls, Ashen, Order, assembled, receiving, creation, differed, energies · request, standing |
| event\_say · 32 | e.message:findi("tell me the legend") or e.message:findi("tell you the legend") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L33) \[tell you about Kenox\] · Burning, Dead, Marnek, Prexus, Solusek, Sapphire, Souls, Prince's, Antonica, Years, Kenox, Sensing, Marnek's, Odus · hunt, question |
| event\_say · 34 | e.message:findi("tell me about Kenox") or e.message:findi("tell you about Kenox") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L35) \[tell you what happened to Toran\] · Kenox, Marnek, Erud's, Crossing, Sir, Toran, Neshal, Solusek, Imagine, Kenox's, 25, Erudin, immediately, considered · question |
| event\_say · 36 | e.message:findi("what happened to Toran") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L37) Below, Toran, Kenox, Marnek, Solusek, Marnek's, Burning, Prince, Sir, Prexus, Years, Dead, incinerating, questioned · hunt |
| event\_say · 38 | e.message:findi("Marnek's wand") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L39) Marnek's, Wand, Befallen, Burning, Dead, Probably, Marnek, Antonica, throughout, believing, currently, destroyed, followers · standing |
| event\_say · 40 | e.message:findi("Sapphire of Souls") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L41) Sapphire, Souls, Najena, Befallen, Apparently, Sadly, currently, obtained, bargain, believe, holding · conflict |
| event\_trade · 48 | not has\_sash\_faction(e) | say\_low\_faction say\_low\_faction e • return\_items NPC, player, e.trade |
| event\_trade · 54 | Greater Lightstone #10400 + Cutthroat Insignia Ring #1903 + Legionnaire's Bracer #2299 + Yellow Sash of Order #10131 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L56) Sash, Order, yourself, honored, present, warrior, mighty · variable • SummonItem Orange Sash of Order #10132 • Faction Ashen Order #361 3 • Faction Knights of Truth #281 3 • Faction Silent Fist Clan #309 3 • AddEXP 300 |
| event\_trade · 62 | Blackened Wand #13237 + Blackened Sapphire #13238 + Orange Sash of Order #10132 | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Reyia_Beslin.lua#L64) Congratulations, Burning, Dead, Norrath, Master, Closk, Ashen, Order, Quellious, destruction, present, always, anyone, behalf · request · variable • SummonItem Red Sash of Order #10133 • Faction Ashen Order #361 4 • Faction Knights of Truth #281 4 • Faction Silent Fist Clan #309 4 • AddEXP 400 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02049

**Rigg Nostra** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rigg_Nostra.lua)

NPC candidates 383123

**Inputs** · crate of pickhead / bundle of hardwood shafts

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("crate of pickhead") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rigg_Nostra.lua#L4) Grendig, Coalition, Tradefolk, Freeport, Inn, South, Gate, Kaladim, registered, convince', peddling, recently, arrived · directions |
| event\_say · 5 | e.message:findi("bundle of hardwood shafts") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rigg_Nostra.lua#L6) Jimble, Woodentoe, Freeport, Commonlands, Rivervale, Coalition, Tradefolk, occasionally, woodcrafts, convince', direction, traveling · directions |
| event\_trade · 13 | Bent Playing Card #13903 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rigg_Nostra.lua#L14) \[crate of pick heads / bundle of hardwood shafts\] · Excellent, Coalition, assistance, associate, collected, delivery, hardwood · request |
| event\_trade · 15 | Bundle of Hardwood Staves #19931 + Crate of Pick Axe Heads #19929 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Rigg_Nostra.lua#L16) behind, fellow, thanks, crate, hand · gratitude · variable • SummonItem Large Crate of Mining Supplies #19930 • spawn2 Orc\_Centurion · 383269, 0, 0, 229, -153, -39, 350 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02050

**Romiak Jusathorn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Romiak_Jusathorn.lua)

NPC candidates 383164

**Inputs** · hail / chest / find / trades / second book

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 9 | player:HasItem(18741) | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Romiak_Jusathorn.lua#L10) Aviak, Enchanter, Soon, inventory, illusion, training, welcome, assume · greeting |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Romiak_Jusathorn.lua#L16) \[chest\] · believe, within, can't, chest, fools |
| event\_say · 17 | e.message:findi("chest") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Romiak_Jusathorn.lua#L18) \[find\] · They've, incorrectly, artifacts, couldn't, possibly, powerful · directions |
| event\_say · 19 | e.message:findi("find") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Romiak_Jusathorn.lua#L20) Vial, Desolution, Anon, Use, Most, contents, ak'anon, novelty, potions, prudent · request, directions, question |
| event\_say · 21 | e.message:findi("trades") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Romiak_Jusathorn.lua#L22) \[second book\] · Inside, interested, different, ourselves, typically, advanced · request, directions, question • SummonItem ? #51121 |
| event\_say · 24 | e.message:findi("second book") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Romiak_Jusathorn.lua#L25) requested, second, volume, serve, book • SummonItem ? #51122 |
| event\_trade · 33 | Tattered Note #18741 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Romiak_Jusathorn.lua#L34) \[trades\] · Romiak, Jusathorn, Master, Enchanter, Academy, Shana, Liskia, environment, experienced, developing, available, gathering · request, greeting • SummonItem Old Violet Robe\* #13560 • Faction Arcane Scientists #220 100 • Faction Knights of Truth #281 25 • Faction Opal Darkbriar #296 -15 • Faction The Freeport Militia #330 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02051

**Salinsa Delfdosan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua)

NPC candidates 383213

**Inputs** · hail / recruits / young cleric of house marr / recipe components / helm / bracer / armguard / boot / greave / gauntlet / breastplate / final mission / deisnak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L6) \[recruits\] · Pleasure, Lady, Salinsa, Deifdosan, House, Marr, battlefield, glorious, recruits, training, however · variable |
| event\_say · 7 | e.message:findi("recruits") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L8) \[young cleric of House Marr\] · House, Marr, assignments, adventurer, themselves, developed, gathering · gratitude, question |
| event\_say · 9 | e.message:findi("young cleric of house marr") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L10) \[recipe components\] · components, explaining, quantities, fashioned, materials · request • SummonItem Gem Encrusted Mail Kit #17259 |
| event\_say · 12 | e.message:findi("recipe components") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L13) \[want / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Freeport, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, surrounding, components, different, necessary, material · request |
| event\_say · 14 | e.message:findi("helm") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L15) 2, Bricks, Crude, Iron, Ore, 1, Leaf, Scarab, Carapace, Armadillo, Tooth, Fish, Scales, Helm · conflict • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 17 | e.message:findi("bracer") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L18) Bracers, 1, Bricks, Crude, Iron, Ore, Young, Puma, Skin, Snake, Egg, Malachite, Bracer, Ordained · directions • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 20 | e.message:findi("armguard") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L21) Armguards, Being, 2, Bricks, Crude, Iron, Ore, Giant, Fire, Beetle, Brains, 1, Lion, Mane • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 23 | e.message:findi("boot") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L24) Boots, 3, Bricks, Crude, Iron, Ore, 1, Large, Leaf, Scarab, Leg, 2, Spiderling, Eyes • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 26 | e.message:findi("greave") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L27) Pants, 4, Bricks, Crude, Iron, Ore, 1, Deathfist, Orc, Skull, Zombie, Skin, Bottle, Lion • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 29 | e.message:findi("gauntlet") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L30) Gauntlets, 3, Bricks, Crude, Iron, Ore, 1, Black, Bear, Paw, Giant, Scarab, Brain, 2 · directions • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 32 | e.message:findi("breastplate") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L33) \[final mission\] · Breastplate, Ordained, 5, Bricks, Crude, Iron, Ore, 1, Preserved, Snake, Eye, Young, Kodiak, Paw · request • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 35 | e.message:findi("final mission") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L36) \[Deisnak\] · Freeport, Militia, Things, Deisnak, delivering, newsletter, harassing, abducted, actually |
| event\_say · 37 | e.message:findi("deisnak") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L38) Deisnak, Freeport, Militia, Qeynos, Pristine, Scarab, Eyes, untouchable, newsletter, important, necessary, messages · request, gratitude |
| event\_trade · 45 | Torn Qeynos Newsletter #9931 + Pristine Scarab Eye #9932 + Pristine Scarab Eye #9932 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Salinsa_Delfdosan.lua#L46) Qeynos, messages, efforts, finally, reward, read · request, gratitude • SummonItem Mace of the Ordained #9937 • Faction Knights of Truth #281 1 • Faction Priests of Marr #362 1 • Faction Coalition of Tradefolk Underground #336 -2 • Faction The Freeport Militia #330 -2 • Faction Steel Warriors #311 1 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02052

**Sentry Boris** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Boris.lua)

NPC candidates 383215

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Boris.lua#L4) Sentry, Passion, guidance, clerics, protect, temple, within · directions |
| event\_trade · 11 | Part of Potion of Marr #12128 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Boris.lua#L12) Ahhh, energy, sentry, given, lost, next · request, gratitude • SummonItem Part of Potion of Marr #12129 • Faction Priests of Marr #362 5 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02053

**Sentry Gallius** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Gallius.lua)

NPC candidates 383209

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Gallius.lua#L4) Temple, Marr, Erollisi, Mithaniel, guidance, clerics, deities, welcome, home · directions, greeting |
| event\_trade · 11 | Part of Potion of Marr #12129 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Gallius.lua#L12) Excellent, refreshed, sentry, quite, feel, next · request • SummonItem Part of Potion of Marr #12130 • Faction Priests of Marr #362 5 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02054

**Sentry Janeal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Janeal.lua)

NPC candidates 383232

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Janeal.lua#L4) Marr, Freeport, Militia, clerics, tyranny, welcome, friend, words · directions, greeting |
| event\_trade · 11 | Part of Potion of Marr #12130 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Janeal.lua#L12) sentry, alert, quite, feel, next · request, gratitude • SummonItem Half of Potion of Marr #12131 • Faction Priests of Marr #362 5 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02055

**Sentry Meighan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Meighan.lua)

NPC candidates 383197

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Meighan.lua#L4) Marr, defender, clerics, further, masters, nothing |
| event\_trade · 11 | Half of Potion of Marr #12131 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sentry_Meighan.lua#L12) Nothing, awaits, sentry, alert, feel, next • SummonItem Part of Potion of Marr #12132 • Faction Priests of Marr #362 5 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02056

**Serna Tasknon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Serna_Tasknon.lua)

NPC candidates 383242

**Inputs** · hail / join the fight / assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Serna_Tasknon.lua#L8) \[Join the fight against the Freeport Militia\] · Freeport, Militia, Join, strength, visiting, warriors, against, fooled |
| event\_say · 9 | e.message:findi("join the fight") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Serna_Tasknon.lua#L10) \[assist the Temple of Marr\] · Theron, Hall, Truth, North, Freeport, Clerics, Temple, Marr, concetrate, healthy, keeping, knights, paladin · directions, question |
| event\_say · 11>12 | e.message:findi("assist") → fac \< 5 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Serna_Tasknon.lua#L13) Potion, Marr, Sentries, Passion, Start, Sentry, Andlin, Xyrin, alphabetical, protectors, alphabet, temple, eight · request • SummonItem Full Potion of Marr #12127 |
| event\_say · 11>15 | e.message:findi("assist") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Serna_Tasknon.lua#L16) correct, further, travel, worry, path · directions |
| priests\_of\_marr\_faction · - | — | Faction Priests of Marr #362 5 |
| priests\_of\_marr\_faction · - | — | Faction The Freeport Militia #330 -10 |
| priests\_of\_marr\_faction · - | — | Faction Knights of Truth #281 5 |
| event\_trade · 30 | Shark Bones #12126 + Shark Bones #12126 + Shark Bones #12126 + gold 10 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Serna_Tasknon.lua#L31) imposed, militia, oxygen, powder, weekly · gratitude, trade • SummonItem Shark Powder #12125 • priests\_of\_marr\_faction priests\_of\_marr\_faction e • AddEXP 100 |
| event\_trade · 36 | Inert Potion #13983 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Serna_Tasknon.lua#L37) Tonmerk, Unfortunately, Freeport, payment, require, agreed, desire, fierce · trade • priests\_of\_marr\_faction priests\_of\_marr\_faction e • AddEXP 100 |
| event\_trade · 41 | Empty Potion of Marr #12135 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Serna_Tasknon.lua#L42) Sentries, Passion, Ocean, Tears, Sentry, Xyrin, exceptional, performed, informed, deities, journey · request, directions • SummonItem Spell: Divine Aura #15207 • priests\_of\_marr\_faction priests\_of\_marr\_faction e • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02057

**Shana Liskia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua)

NPC candidates 383158

**Inputs** · hail / magician \| enchanter \| wizard / diseases of the mind / special sewing kit / ready to begin / sleeve / bracer / cap / glove / sandal / trouser / robe / final assignment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L4) \[Magician  /  Enchanter  /  Wizard\] · Shana, Liskia, Enchantress, Freeport, Beguiling, Magician, Enchanter, Wizard, delighted, knowledge, newcomers, specialty, wonderful · greeting, question · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L4) Magician • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L4) Enchanter • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L4) Wizard |
| event\_say · 5 | e.message:findi("magician") or e.message:findi("enchanter") or e.message:findi("wizard") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L6) \[special sewing kit\] · Wonderful, willingness, enchanter, gathering, initiates, training · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L6) special, sewing |
| event\_say · 7 | e.message:findi("diseases of the mind") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L8) Unless, conversations, research, specific, discuss, random |
| event\_say · 9>10 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("special sewing kit") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L11) \[ready to begin\] · Arcane, Scientists, Armor, Freeport, Enchanted, Sewing, Kit, components, collected, different, magically, materials |
| event\_say · 9>12 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("ready to begin") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L13) \[want / I want to craft a cap / Caps / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes\] · Arcane, Scientists, Caps, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes, collecting, components, component, difficult, mentioned · variable • SummonItem Enchanted Sewing Kit #17260 |
| event\_say · 9>15 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("sleeve") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L16) Sleeves, 2, Woven, Spider, Silks, Bone, Chips, 1, Legs, Cloth, Arcane, Scientists, necessary, addition • SummonItem Enchanted Sleeves Pattern #22586 |
| event\_say · 9>18 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("bracer") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L19) 1, Woven, Spider, Silk, Desert, Tarantula, Chitin, Armadillo, Tooth, Cloth, Arcane, Scientists, Bracer, channeling • SummonItem Enchanted Bracer Pattern #22584 |
| event\_say · 9>21 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("cap") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L22) 2, Woven, Spider, Silks, 1, Snake, Fang, Chunk, Meat, Cloth, Cap, Arcane, Scientists, attackers • SummonItem Enchanted Cap Pattern #22583 |
| event\_say · 9>24 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("glove") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L25) Gloves, Isola, While, 3, Woven, Spider, Silks, 1, Giant, Scarab, Brain, High, Quality, Cat • SummonItem Enchanted Gloves Pattern #22588 |
| event\_say · 9>27 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("sandal") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L28) Sandals, 3, Woven, Spider, Silks, 1, Coyote, Pelt, 2, Black, Bear, Paws, Urticating, Hairs • SummonItem Enchanted Sandals Pattern #22585 |
| event\_say · 9>30 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("trouser") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L31) 4, Woven, Spider, Silks, 1, Embalming, Dust, Rotting, Zombie, Skull, Armadillo, Tail, Arcane, Scientists • SummonItem Enchanted Trousers Pattern #22587 |
| event\_say · 9>33 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("robe") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L34) \[final assignment\] · 5, Woven, Spider, Silks, 1, Snake, Bile, Cutthroat, Golden, Tooth, Shadow, Wolf, Tibia, Orc • SummonItem Enchanted Robe Pattern #22589 |
| event\_say · 9>36 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("final assignment") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L37) Recently, Fearing, Teridsan, 2, Lion, Teeth, confiscated, permission, anything, appeared, necklace · request, hunt, directions |
| event\_say · 9>38 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → otherwise | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L39) Academy, casters, rewards, earn |
| event\_trade · 47>48 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → Greater Cat Tooth #9917 + Greater Cat Tooth #9917 + Shanas Necklace #9933 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L49) Dagger, Academy, possesion, bringing, yourself, proven, valued · gratitude, standing • SummonItem Dagger of the Academy #9938 • AddEXP 100 |
| event\_trade · 54 | ? #62617 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L55) Gather, Aslo, Corun, interesting, properties, unpleasant, certainly, creatures · request, directions • [L56 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L56) Corun's, Notes, scribbles, margins, hands, hasty, makes • SummonItem ? #62654 • set\_global "ranger\_epic", "2", 5, "F" |
| event\_trade · 59 | Thick Spinal Fluid #40420 + ? #62654 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L60) Perfect, Shana, Corun's, violet-tinted, ingredients, coloration, container, creatures · request • SummonItem ? #62846 |
| event\_trade · 62 | ? #62618 + ? #62619 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shana_Liskia.lua#L63) Mind, Crystal, Shana, Corun, investigating, experience, otherwise, parchment, crystals · request, directions • SummonItem ? #62655 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02058

**Shintl Lowbrew** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shintl_Lowbrew.lua)

NPC candidates 383076

**Inputs** · hail / hollish / opal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shintl_Lowbrew.lua#L3) nothing, slaying, beasts, mighty, city · directions, greeting, question |
| event\_say · 4 | e.message:findi("hollish") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shintl_Lowbrew.lua#L5) Hollish, character, confusing, someone, heard, speak |
| event\_say · 6 | e.message:findi("opal") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shintl_Lowbrew.lua#L7) Opal, Freeport, Academy, Arcane, Science, friend, works |
| event\_waypoint\_arrive · 14 | e.wp == 7 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Shintl_Lowbrew.lua#L15) number, mail, room · question • signal Swin\_Blackeye · 383084, 1 |
| event\_death\_complete · - | — | spawn2 Hollish\_Tnoops · 383271, 0, 0, -592, 118, -87, 98 |

## I02059

**Sir Artanis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sir_Artanis.lua)

NPC candidates 383022

**Inputs** · received your summons / befallen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("received your summons") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sir_Artanis.lua#L4) Knights, Marr, Teir, Dal, First, Solusek, Burning, Dead, Marnek, Secondly, Freeport, Dismal, Rage, Oracle · hunt, directions, gratitude · variable • SummonItem ? #55274 |
| event\_say · 6 | e.message:findi("befallen") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sir_Artanis.lua#L7) Valeron, Dushire, Norrath, Knights, Truth, directly, monster, putting, someday, swiftly · request, directions |
| event\_trade · 14 | Ghostly Bridle #31492 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sir_Artanis.lua#L15) valiant, beyond, horses, master, grave • SummonItem Bridle of Sir Ariam #31496 • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • AddEXP 6400 |
| event\_trade · 24 | Scroll of the Burning Dead #18474 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Sir_Artanis.lua#L25) Marr, Burning, Dead, Marnek, stopped, blade · directions, question • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • AddEXP 6400 • GiveCash 10, 6, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02060

**Svinal Wyspin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Svinal_Wyspin.lua)

NPC candidates 383135

**Inputs** · hail / boat beacon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Svinal_Wyspin.lua#L3) Emporium, welcome · greeting |
| event\_say · 4 | e.message:findi("boat beacon") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Svinal_Wyspin.lua#L5) Looking, Anon, lightstone, ak'anon, combine, getting, greater · directions, trade, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02061

**Swin Blackeye** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Swin_Blackeye.lua)

NPC candidates 383084

**Inputs** · hail / mail for room two

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Swin_Blackeye.lua#L4) Hog, Caller's, Inn, Don't, Freeport, establishment, usually, welcome, finest, friend · greeting, standing, conflict |
| event\_say · 5 | e.message:findi("mail for room two") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Swin_Blackeye.lua#L6) Hmmph, mail, room, show |
| event\_trade · 13 | Hog Key # 2 #12147 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Swin_Blackeye.lua#L14) See source • SummonItem Sealed Letter #18814 • Faction Coalition of Tradefolk #229 1 • Faction Knights of Truth #281 1 • Faction Merchants of Qeynos #291 1 • Faction Coalition of TradeFolk III #5015 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Swin_Blackeye.lua#L27) Hmmph, mail, room, show |

## I02062

**Tara Neklene** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tara_Neklene.lua)

NPC candidates 383154

**Inputs** · hail / deathfist orcs / assist with the research / test the might of the orc oracles

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tara_Neklene.lua#L9) \[Deathfist orcs\] · Deathfist, territory, pleasure, academy, always, travel · directions |
| event\_say · 10 | e.message:findi("deathfist orcs") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tara_Neklene.lua#L11) \[assist with the research\] · Deathfist, powerful, research, services, circles, limited · trade, question |
| event\_say · 12 | e.message:findi("assist with the research") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tara_Neklene.lua#L13) Freeport, Deathfist, apprentices, encounter, surround, yourself, cantrip · request, trade |
| event\_say · 14>15 | e.message:findi("test the might of the orc oracles") → fac \<= 3 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tara_Neklene.lua#L16) Deathfish, appropriate, elementals, heightened, challenge, knowledge · request |
| event\_say · 14>17 | e.message:findi("test the might of the orc oracles") → otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tara_Neklene.lua#L18) Academy, Arcane, Science, Perform, Tara, Neklene, mouth, prove, tasks, worth, word |
| event\_trade · 27 | Illegible Cantrip #13845 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tara_Neklene.lua#L28) \[test the might of the orc oracles\] · Bah, Continue, Soon, understanding, apprentice, decipher, frequent, advance • Faction Arcane Scientists #220 1 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • AddEXP 25 • GiveCash 3, 12, 0, 0 • SummonItem pool Ration #13007 \| Iron Ration #13005 \| Torch #13002 \| Cracked Staff #6018 |
| event\_trade · 37 | fac \<= 3 and Illegible Scroll #13225 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tara_Neklene.lua#L38) Wonderful, experiments, continue, survived, teaching, oracle • Faction Arcane Scientists #220 1 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • AddEXP 100 • SummonItem pool Spell: Elementalkin: Air #15317 \| Spell: Elementalkin: Earth #15058 \| Spell: Elementalkin: Fire #15316 \| Spell: Elementalkin: Water #15315 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02063

**Tarsa Yovar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tarsa_Yovar.lua)

NPC candidates 383060

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tarsa_Yovar.lua#L3) Dismal, Rage, Freeport, Militia, Militias, corner, friend, placed, unless, wanted · conflict |

## I02064

**Taxonomist Darwin Grisk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Taxonomist_Darwin_Grisk.lua)

NPC candidates 383227

**Inputs** · hail / help / willing / aid / hail \| grisk \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Taxonomist_Darwin_Grisk.lua#L6) \[help\] · wasted, gone · question |
| event\_say · 7 | e.message:findi("help") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Taxonomist_Darwin_Grisk.lua#L8) \[willing\] · Recently, Luggalds, appearance, involved, surfaced, dangers, suspect · directions, question |
| event\_say · 9 | e.message:findi("willing") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Taxonomist_Darwin_Grisk.lua#L10) Academy, Warded, Satchel, Luggald, Flesh, existence, definite, examples, retrieve, believe · request • SummonItem Warded Satchel #17590 |
| event\_say · 12 | e.message:findi("aid") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Taxonomist_Darwin_Grisk.lua#L13) Travel, Crypt, Nadox, Luggalds, Combine, Warded, Chest, information, examples, compare, efforts, samples · request, hunt, directions • SummonItem Warded Chest #17591 |
| event\_say · 15 | e.message:findi("hail") and qglobals\["grisk"\] == "1" | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Taxonomist_Darwin_Grisk.lua#L16) informational, anything, returned, battle, chance · directions, gratitude, question • delete\_global "grisk" |
| event\_trade · 24 | ? #63009 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Taxonomist_Darwin_Grisk.lua#L25) \[aid\] · However, Deep, Crypt, Nadox, Luggalds, consensus, uncovered, convince, further, nothing |
| event\_trade · 26 | ? #63010 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Taxonomist_Darwin_Grisk.lua#L27) Alas, Luggalds, Toxxulia, Forest, Talk, attempting, performing, expecting, received, becomes · directions |
| event\_trade · 28 | ? #63015 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Taxonomist_Darwin_Grisk.lua#L29) continue, personal, averted, benefit, imagine · request, gratitude |
| event\_trade · 28>30 | ? #63015 → (player:Class() == "bard") or (player:Class() == "beastlord") or (player:Class() == "paladin") or (player:Class() == "ranger") or (player:Class() == "rogue") or (player:Class() == "shadowknight") or (player:Class() == "warrior") | SummonItem ? #63050 • AddEXP 5000 |
| event\_trade · 28>34 | ? #63015 → otherwise | SummonItem ? #63051 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02065

**Thena Lonnes** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Thena_Lonnes.lua)

NPC candidates 383238

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spar2", 3000 |
| event\_timer · 6 | e.timer == "spar2" | DoAnim eq.ChooseRandom(1,5,6,7,11,30,45,46,47) |

## I02066

**Theron Rolius** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Theron_Rolius.lua)

NPC candidates 383024

**Inputs** · hail / join the crusade / assist in other areas / retrieve the message / fishing duties / hunt / reef shark

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Theron_Rolius.lua#L10) \[join the crusade\] · Truthbringer, Knights, Truth, Freeport, Militia, proclaim, clerics, crusade, greater, grounds · directions, greeting · variable |
| event\_say · 11 | e.message:findi("join the crusade") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Theron_Rolius.lua#L12) \[assist in other areas\] · Freeport, Militia, Sir, Lucan, prepared, against, members, assist, bashed · gratitude |
| event\_say · 13 | e.message:findi("assist in other areas") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Theron_Rolius.lua#L14) \[retrieve the message / fishing duties\] · awaiting, delegate, retrieve, acolyte, fishing |
| event\_say · 15 | e.message:findi("retrieve the message") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Theron_Rolius.lua#L16) Venture, Commonlands, Qeynos, Hall, Truth, Eestyana, Naestra, courier, deliver, message, city, lake · request, gratitude · variable |
| event\_say · 17 | e.message:findi("fishing duties") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Theron_Rolius.lua#L18) \[reef shark / reef sharks\] · Right, Unfortunately, dangerous, sharkskin, creating, crusade, knights · hunt, question |
| event\_say · 19 | e.message:findi("hunt") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Theron_Rolius.lua#L20) Travel, Ocean, Tears, shoulders, combined, numerous, returned, require · request, directions, gratitude • SummonItem Empty Shark Sack #17937 |
| event\_say · 22 | e.message:findi("reef shark") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Theron_Rolius.lua#L23) \[hunt\] · Reef, Even, Ocean, Tears, smallest, acolyte, require, docile, sharks · hunt |
| event\_trade · 30 | Damaged Militia Helm #13921 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Theron_Rolius.lua#L31) Fantastic, appreciation, sharkskin, paladins, testing, knight • Faction Knights of Truth #281 10 • Faction Priests of Marr #362 10 • Faction Steel Warriors #311 10 • Faction Dismal Rage #271 -30 • Faction The Freeport Militia #330 -30 • AddEXP 1000 • GiveCash 0, 0, 0, 3 |
| event\_trade · 39 | Sack of Sharkskins #13873 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Theron_Rolius.lua#L40) Fantastic, appreciate, sharkskin, knight, shield, token · gratitude • SummonItem Sharkskin Shield #13868 • Faction Knights of Truth #281 10 • Faction Priests of Marr #362 10 • Faction Steel Warriors #311 10 • Faction Dismal Rage #271 -30 • Faction The Freeport Militia #330 -30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02067

**Tholius Quey** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tholius_Quey.lua)

NPC candidates 383237

**Inputs** · hail / knight / crusade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18736) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tholius_Quey.lua#L12) Temple, Marr, Tholius, Quey, Read, individual, important, inventory, training, looking · greeting, standing |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tholius_Quey.lua#L18) \[fallen knight\] · Temple, Marr, Become, another, passion, welcome, caused, defeat · hunt, greeting · variable |
| event\_say · 19 | e.message:findi("knight") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tholius_Quey.lua#L20) \[Crusade of Tears\] · Sir, Lucan, Lere, Knight, Truth, Crusade, Tears, proclaimed, d'lere, fallen, united, ruler |
| event\_say · 21 | e.message:findi("crusade") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tholius_Quey.lua#L22) Knights, Truth, Erollisi, Mithaniel, Marr, Ocean, Tears, Faydwer, Freeport, Sir, Lucan, Lere, unfortunate, instructed |
| event\_trade · 29 | Tattered Note #18736 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Tholius_Quey.lua#L30) Priests, Marr, Erollisi, Queen, Love, Wear, powerful, passion, welcome, taught, truly · greeting • SummonItem White and Blue Tunic\* #13556 • Faction Priests of Marr #362 100 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02068

**Thurion Desius** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Thurion_Desius.lua)

NPC candidates 383234

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02069

**Ulia Yovar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ulia_Yovar.lua)

NPC candidates 383066

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Ulia_Yovar.lua#L3) Temple, Marr, Hall, Honor, North, Freeport, Erollisi, Dismal, Rage, corruption, spreading, kindness, cleanse, growing · directions, greeting · variable |

## I02070

**Valeron Dushire** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua)

NPC candidates 383027

**Inputs** · hail / freeport militia / stop sir lucan / sir lucan / went awry / diggs duggun / hero / i accept / have all the bones

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18737) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L12) Temple, Marr, Valeron, Dushire, Read, individual, important, inventory, training, looking · greeting, standing |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L18) \[Freeport Militia\] · Sir, Valeron, Dushire, Knights, Truth, Mithaniel, Marr, Soon, Freeport, Militia, strength, tyranny, behind, leader |
| event\_say · 19 | e.message:findi("freeport militia") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L20) \[Sir Lucan\] · Freeport, Militia, Sir, Lucan, Lere, Jemoz, Theron, Truthbringer, against, control, nothing, respect, tyranny · standing |
| event\_say · 21 | e.message:findi("stop sir lucan") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L22) Sir, Lucan, Every, Hall, Truth, impossible, testimony, carries, destroy, militia · request, hunt |
| event\_say · 23 | e.message:findi("sir lucan") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L24) \[went awry\] · Lucan, Sir, Temple, Marr, Priests, Knights, Truth, Gygus, formidable, requested, trainers, nothing, trained |
| event\_say · 25 | e.message:findi("went awry") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L26) \[stop Sir Lucan\] · During, Norrath, Sir, Lucan, Freeport, Militia, Sentry, Dillius, Priests, Marr, Someone, mercenaries, playground, overtaken |
| event\_say · 27 | e.message:findi("diggs duggun") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L28) \[Hero\] · According, Paladin, Hero, recovered, bones, crest, tunic, lost |
| event\_say · 29 | e.message:findi("hero") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L30) \[accept\] · Kithicor, Dead, Tier, Dal, Holy, Quest, Hero's, experimented, necromantic, perverting, surrounded, attempted · request, question |
| event\_say · 31 | e.message:findi("i accept") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L32) \[have all the bones\] · Neriak, Norrath, throughout, remaining, retrieved, scattered, already · request, directions |
| event\_say · 33 | e.message:findi("have all the bones") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L34) Excellent, Holy, Knight, Ping, Fuzzlecutter, Ask, Simon, Aldicott, Marr, Commonlands, outside, western, coffin, indeed · request, standing |
| event\_trade · 41 | Tattered Note #18737 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L42) Guild, welcome, tunic · greeting • SummonItem Faded Purple Tunic\* #13554 • Faction Knights of Truth #281 100 • Faction Dismal Rage #271 -15 • Faction The Freeport Militia #330 -15 • Faction Priests of Marr #362 20 • Faction Steel Warriors #311 10 • AddEXP 100 |
| event\_trade · 51 | Dusty Old Leg Bone #6701 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L52) \[Hero\] · According, Paladin, Hero, recovered, bones, crest, tunic, lost • SummonItem Dusty Old Leg Bone #6701 |
| event\_trade · 55 | Testimony of Truth #18827 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Valeron_Dushire.lua#L56) Praise, Marr, Sir, Lucan, Tribunal, Hall, Truth, Sword, Faith, Beware, righteousness, impossible, remainder, redeemed · request, gratitude, warning • SummonItem Brilliant Sword of Faith #13947 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02071

**Velan Torresk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Velan_Torresk.lua)

**Inputs** · hail / orcs / white training sash / yellow sash of order / sash

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Velan_Torresk.lua#L6) \[sash\] · Velan, Torresk, Ashen, Order, training, advance, awarded, certain, helping · greeting · variable |
| event\_say · 7 | e.message:findi("orcs") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Velan_Torresk.lua#L8) Deathfist, Orcs, Freeport, constantly, citizens, parties, raiding, sending · conflict |
| event\_say · 9>10 | e.message:findi("white training sash") → fac \< 4 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Velan_Torresk.lua#L11) \[orcs / Deathfist orcs\] · Ashen, Order, Freeport, Militia, Deathfist, completing, relatively, represent, citizens, constant · request, conflict · variable |
| event\_say · 9>12 | e.message:findi("white training sash") → otherwise | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Velan_Torresk.lua#L13) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 15>16 | e.message:findi("yellow sash of order") → fac \< 4 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Velan_Torresk.lua#L17) Freeport, Deathfist, Sash, Order, eliminating, surrounding, practicing, creatures, dangerous · request, directions, gratitude · variable |
| event\_say · 15>18 | e.message:findi("yellow sash of order") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Velan_Torresk.lua#L19) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 21 | e.message:findi("sash") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Velan_Torresk.lua#L22) \[white training sash / yellow Sash of Order / Reyia / orange and red sashes\] · Sashes, Order, Sash, Reyia, trainers, training, various, charge, orange · request |
| event\_trade · 31>32 | fac \< 4 → Deathfist Pawn Scalp #13794 + Deathfist Pawn Scalp #13794 + Snake Fang #13067 + Bone Chips #13073 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Velan_Torresk.lua#L33) Ashen, Order, Here's, addition, valuable, yourself, proven, worked · variable • SummonItem White Training Sash #10130 • Faction Ashen Order #361 2 • Faction Knights of Truth #281 2 • Faction Silent Fist Clan #309 2 • AddEXP 500 |
| event\_trade · 31>41 | fac \< 4 → White Training Sash #10130 + Giant Snake Rattle #13058 + Deathfist Slashed Belt #13916 + Desert Tarantula Chitin #20901 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Velan_Torresk.lua#L42) Ashen, Order, Master, Closk, Quellious, Sash, skillful, watchful, fighter, present, behalf · gratitude · variable • SummonItem Yellow Sash of Order #10131 • Faction Ashen Order #361 5 • Faction Knights of Truth #281 5 • Faction Silent Fist Clan #309 5 • AddEXP 750 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02072

**Yovik Splegle** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Yovik_Splegle.lua)

NPC candidates 383064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeportwest/Yovik_Splegle.lua#L3) Beware, Freeport, Even, Arcane, Scientists, Dismal, Rage, Opal, Darkbriar, apprentices, corruption, darkening, infected, hands · warning, greeting · variable |

