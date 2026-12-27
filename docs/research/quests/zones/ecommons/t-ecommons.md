# East Commonlands · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Altunic Jartin](#t00772) · [Bubar](#t00773) · [Guard Reskin](#t00774) · [Guard Tolus](#t00775) · [Jimble Woodentoe](#t00776) · [Pardor the Blessed](#t00777) · [Sergeant Slate](#t00778)

## T00772

**Altunic Jartin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Altunic_Jartin.lua)

NPC candidates 22069

**Inputs** · hail / Where is your house

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Altunic_Jartin.lua#L11) Commonlands, battlegrounds, provisions, traveler, wares, sell · directions, greeting, trade, question |
| event\_say · 12>13 | e.message:findi("Where is your house") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Altunic_Jartin.lua#L14) Follow • move\_to 4791.06, -83.55, -51.47 • unique\_spawn Squire\_Narl · 22196, 0, 0, 4707.63, -105.49, -51.47 |
| event\_say · 12>17 | e.message:findi("Where is your house") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Altunic_Jartin.lua#L18) Work, Truthbringer, righteous, discuss, things, valor, path |
| event\_say · 12>19 | e.message:findi("Where is your house") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Altunic_Jartin.lua#L20) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_trade · 28 | A note #18896 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Altunic_Jartin.lua#L29) \[house\] · Commonlands, Lately, Narl, terrorized, grounds, appear, gather, prices · request, trade, question |
| event\_trade · 30 | A Human Head #13867 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Altunic_Jartin.lua#L31) countryside, protection, creatures, performed, service · request, conflict • Faction Knights of Truth #281 5 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • QuestReward none · XP 500 · coin math.random(10)c 0s 0g 0p |
| event\_trade · 38 | Cloth Shirt #1004 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Altunic_Jartin.lua#L39) \[earned the Token of Generosity\] · Hall, Truth, Merko, Token, Generosity, becoming, valuable, earned, squire, asset · request, gratitude • Faction Knights of Truth #281 5 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Priests of Marr #362 1 • Faction Steel Warriors #311 1 • QuestReward Token of Generosity #13865 · XP 500 · coin 0c 0s 0g 0p |

## T00773

**Bubar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Bubar.lua)

NPC candidates 22033

**Inputs** · hail / gem case

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Bubar.lua#L3) Bubar, merchant, burning, thirsty, friend, hungry · greeting |
| event\_say · 4 | e.message:findi("gem case") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Bubar.lua#L5) Talking, Provisions, Most, Hand, containers, profitable, three-lock, specialty, yourself · request, question |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Bubar.lua#L11) least, case, keys |
| event\_trade · 13 | A Tiny Key #12351 + A Tiny Key #12352 + Gem Case #12350 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Bubar.lua#L14) Mmmph, Pop, Ouch, inside, thumb • QuestReward A Sparkling Sapphire #12349 · XP 15000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00774

**Guard Reskin** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Guard_Reskin.lua)

NPC candidates 22066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 and NPC.X == 159 and NPC.Y == 143 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Guard_Reskin.lua#L3) Sergeant, quiet |

## T00775

**Guard Tolus** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Guard_Tolus.lua)

NPC candidates 22035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 and NPC.X == 3016 and NPC.Y == -289 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Guard_Tolus.lua#L3) Sergeant, quiet |

## T00776

**Jimble Woodentoe** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Jimble_Woodentoe.lua)

NPC candidates 22014

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Jimble_Woodentoe.lua#L3) Freeport, appointment, interested, fletcher, superior, running · greeting |

## T00777

**Pardor the Blessed** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Pardor_the_Blessed.lua)

NPC candidates 22074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Pardor_the_Blessed.lua#L3) Edwardian, Militia, soldiers, worst, fear, sent |

## T00778

**Sergeant Slate** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Sergeant_Slate.lua)

NPC candidates 22067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp==2 or e.wp==4 or e.wp==6 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Sergeant_Slate.lua#L3) Condition, soldier, report • signal Guard\_Reskin · 22066, 1 |
| event\_waypoint\_arrive · 5 | e.wp==3 or e.wp==7 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ecommons/Sergeant_Slate.lua#L6) Condition, soldier, report • signal Guard\_Tolus · 22035, 1 |

