# East Commonlands · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Altunic Jartin](#i01439) · [Barstre Songweaver](#i01440) · [Bubar](#i01441) · [Guard Reskin](#i01442) · [Guard Tolus](#i01443) · [Kayci Strahtin](#i01444) · [Khaite Ranna](#i01445) · [Loric Weaver](#i01446) · [Luarnn Gibbizt](#i01447) · [Merra Clayfinger](#i01448) · [Sergeant Ragus](#i01449) · [Sergeant Slate](#i01450) · [Soulbinder Jubbl](#i01451) · [Uzmanya Zsiksta](#i01452)

## I01439

**Altunic Jartin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Altunic_Jartin.lua)

NPC candidates 22069

**Inputs** · hail / Where is your house

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Altunic_Jartin.lua#L17) Commonlands, battlegrounds, provisions, traveler, wares, sell · directions, greeting, trade, question |
| event\_say · 18 | e.message:findi("Where is your house") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Altunic_Jartin.lua#L19) Follow • MoveTo 4791.06, -83.55, -51.47 • spawn2 Squire\_Narl · 22196, 0, 0, 4707.63, -105.49, -51.47, 0 |
| event\_trade · 29 | Note #18896 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Altunic_Jartin.lua#L30) \[house\] · Commonlands, Lately, Narl, terrorized, grounds, appear, gather, prices · request, trade, question |
| event\_trade · 31 | Human Head #13867 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Altunic_Jartin.lua#L32) countryside, protection, creatures, performed, service · request, conflict • GiveCash 7, 0, 0, 0 • Faction The Freeport Militia #330 -1 • Faction Steel Warriors #311 1 • Faction Knights of Truth #281 1 |
| event\_trade · 37 | Cloth Shirt #1004 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Altunic_Jartin.lua#L38) \[earned the Token of Generosity\] · Hall, Truth, Merko, Token, Generosity, becoming, valuable, earned, squire, asset · request, gratitude • SummonItem Token of Generosity #13865 • Faction The Freeport Militia #330 -1 • Faction Steel Warriors #311 1 • Faction Knights of Truth #281 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01440

**Barstre Songweaver** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Barstre_Songweaver.lua)

Empty file. No dialogue inferred.

## I01441

**Bubar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Bubar.lua)

NPC candidates 22033

**Inputs** · hail / gem case

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Bubar.lua#L7) Bubar, merchant, burning, thirsty, friend, hungry · greeting |
| event\_say · 8 | e.message:findi("gem case") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Bubar.lua#L9) Talking, Provisions, Most, Hand, containers, profitable, three-lock, specialty, yourself · request, question |
| event\_trade · 15 | Tiny Key #12351 + Tiny Key #12352 + Gem Case #12350 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Bubar.lua#L16) Mmmph, Pop, Ouch, inside, thumb • SummonItem Sparkling Sapphire #12349 • AddEXP 15000 |
| event\_trade · 20 | otherwise | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Bubar.lua#L21) least, case, keys |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01442

**Guard Reskin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Guard_Reskin.lua)

NPC candidates 22066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 and NPC.X == 159 and NPC.Y == -143 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Guard_Reskin.lua#L6) Sergeant, quiet |

## I01443

**Guard Tolus** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Guard_Tolus.lua)

NPC candidates 22035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 and NPC.X == 3016 and NPC.Y == -289 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Guard_Tolus.lua#L6) Sergeant, quiet |

## I01444

**Kayci Strahtin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Kayci_Strahtin.lua)

Empty file. No dialogue inferred.

## I01445

**Khaite Ranna** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Khaite_Ranna.lua)

Empty file. No dialogue inferred.

## I01446

**Loric Weaver** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Loric_Weaver.lua)

Empty file. No dialogue inferred.

## I01447

**Luarnn Gibbizt** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Luarnn_Gibbizt.lua)

NPC candidates 22111

**Inputs** · hail / problem / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Luarnn_Gibbizt.lua#L2) Rujarkian, Hills, Prison, Break |
| event\_say · 12 | e.message:findi("hail") | [L13 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Luarnn_Gibbizt.lua#L13) \[problem\] · Luarnn, Gibbizt, Thinking, Rujarkian, Hills, Coincidentally, interesting, venturing, friends, looking, problem · warning, question · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Luarnn_Gibbizt.lua#L13) problem |
| event\_say · 14 | e.message:findi("problem") | [L15 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Luarnn_Gibbizt.lua#L15) \[interested\] · Luarnn, Gibbizt, Rujarkian, Hills, Warden, adventurers, experienced, interested, prisoners, standards · request, directions, question · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Luarnn_Gibbizt.lua#L15) interested |
| event\_say · 16 | e.message:findi("interested") | [L17 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Luarnn_Gibbizt.lua#L17) Luarnn, Gibbizt, people, alive, says · request · variable |

## I01448

**Merra Clayfinger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Merra_Clayfinger.lua)

Empty file. No dialogue inferred.

## I01449

**Sergeant Ragus** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Sergeant_Ragus.lua)

Empty file. No dialogue inferred.

## I01450

**Sergeant Slate** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Sergeant_Slate.lua)

NPC candidates 22067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 5 | e.wp == 2 or e.wp == 4 or e.wp == 6 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Sergeant_Slate.lua#L6) condition, soldier, report • signal Guard\_Reskin · 22066, 1 |
| event\_waypoint\_arrive · 8 | e.wp == 3 or e.wp == 7 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Sergeant_Slate.lua#L9) condition, soldier, report • signal Guard\_Tolus · 22035, 1 |

## I01451

**Soulbinder Jubbl** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Soulbinder_Jubbl.lua)

NPC candidates 22117

See the source for control flow or shared behavior.

## I01452

**Uzmanya Zsiksta** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Uzmanya_Zsiksta.lua)

NPC candidates 22112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ecommons/Uzmanya_Zsiksta.lua#L2) Rujarkian, Hills, War, March, Imal, Ojun |

