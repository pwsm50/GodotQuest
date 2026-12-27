# Oggok · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Ambassador K-Ryn](#t02632) · [Bonlarg](#t02633) · [Bordag](#t02631) · [Bouncer Bak](#t02634) · [Bouncer Druk](#t02635) · [Bouncer Gronk](#t02636) · [Bouncer Haraan](#t02637) · [Bouncer Krik](#t02638) · [Bouncer Mrang](#t02639) · [Bouncer Praag](#t02640) · [Bouncer Raan](#t02641) · [Bouncer Scaar](#t02642) · [Bouncer Skon](#t02643) · [Bouncer Skuk](#t02644) · [Bouncer Tazak](#t02645) · [Bouncer Thrang](#t02646) · [Bouncer Wrok](#t02647) · [Bouncer Xak](#t02648) · [Bozlum Blossom](#t02649) · [Bozlum Blossom pet](#t02650) · [Brokk Boxtripper](#t02651) · [Bubbgrib](#t02652) · [Chef Dooga](#t02653) · [Clurg](#t02654) · [Crunga](#t02655) · [Emissary Glib](#t02656) · [Erung](#t02657) · [Grapok](#t02658) · [Grevak](#t02659) · [Guntrik](#t02660) · [Horgus](#t02661) · [Kizrak the Tyrant](#t02662) · [Kogna](#t02663) · [Lork](#t02664) · [Marda](#t02665) · [Ruksa](#t02666) · [Soonog](#t02667) · [Soulbinder Trurg](#t02668) · [Varrok Neckchopper](#t02669) · [Zarg Knightbane](#t02670) · [Zulort](#t02671)

## T02632

**Ambassador K-Ryn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Ambassador_K-Ryn.lua)

NPC candidates 49092

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Ambassador_K-Ryn.lua#L3) intelligence, wretched, glimmer, rolling, stench · standing, question |
| event\_trade · 9 | A Sealed Letter #18842 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Ambassador_K-Ryn.lua#L10) Another, Mistress, Seloxia, Froglok, Gukk, warrior, called, report, twelve, clear · request • QuestReward a sealed letter #18843 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02633

**Bonlarg** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bonlarg.lua)

NPC candidates 49036

**Inputs** · Hail / want black shadow tunic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bonlarg.lua#L3) \[want black shadow tunic\] · Shadowknight, Greenblood, master, shadow, worthy, black, prove · request, standing, question · variable |
| event\_say · 4>5 | e.message:findi("want black shadow tunic") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bonlarg.lua#L6) Them, Greenbloods, Bonlarg, Soonog, sometimes, lizards, special, stained, lizard · request, hunt, standing |
| event\_say · 4>7 | e.message:findi("want black shadow tunic") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bonlarg.lua#L8) Greenbloods, Grevak, Den, lizard, maybe, tails, trust · request, standing |
| event\_say · 4>9 | e.message:findi("want black shadow tunic") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bonlarg.lua#L10) Foe, Greenbloods, Best |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bonlarg.lua#L17) Fool, Bonlarg, lizardman, stained, fifes, green, scout · conflict |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 100 and Lizardman Scout Fife #12198 + Lizardman Scout Fife #12198 + Lizardman Scout Fife #12198 + Green Stained Skin Tunic\* #13527 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bonlarg.lua#L20) Took, Bonlarg, Greenblood, Maybe, shadowknight, smarter, shadow, black, green • Faction Green Blood Knights #261 5 • Faction Clurg #228 2 • Faction Storm Guard #312 -1 • Faction Shadowknights of Night Keep #308 -1 • QuestReward Black Shadow Tunic #12199 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02631

**Bordag** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/%23Bordag.lua)

NPC candidates 49052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A tattered note #18846 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/%23Bordag.lua#L5) Feerrott, Talk, Grapok, beastlord, strong, bear, mean, wear • Faction Shamen of War #394 15 • QuestReward Bear Fur Tunic\* #13575 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02634

**Bouncer Bak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua)

NPC candidates 49122

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Bak.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02635

**Bouncer Druk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua)

NPC candidates 49124

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Druk.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02636

**Bouncer Gronk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua)

NPC candidates 49000

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Gronk.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02637

**Bouncer Haraan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua)

NPC candidates 49119

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Haraan.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02638

**Bouncer Krik** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua)

NPC candidates 49050

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Krik.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02639

**Bouncer Mrang** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua)

NPC candidates 49012

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Mrang.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02640

**Bouncer Praag** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua)

NPC candidates 49105

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Praag.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02641

**Bouncer Raan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua)

NPC candidates 49014

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Raan.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02642

**Bouncer Scaar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua)

NPC candidates 49003

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Scaar.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02643

**Bouncer Skon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua)

NPC candidates 49110

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skon.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02644

**Bouncer Skuk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua)

NPC candidates 49123

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Skuk.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02645

**Bouncer Tazak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua)

NPC candidates 49120

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Tazak.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02646

**Bouncer Thrang** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua)

NPC candidates 49099

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Thrang.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02647

**Bouncer Wrok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua)

NPC candidates 49116

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Wrok.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02648

**Bouncer Xak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua)

NPC candidates 49094

**Inputs** · healer / warrior guild / supplies / bank / armor / bouncers / craknek / leader \| king / inn \| rest \| sleep / weapon / chef \| dooga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("healer") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua#L3) Greenblood, Shaman, caves, ooch, show, sick · question |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua#L5) Crakneks, Through, warrior, caves, train, young · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua#L7) Erung, Cronga, Angrog, caves, holes, stone, stuff · directions, question |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua#L9) Crakneks, Ungral, stuff, keep · request, directions |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua#L11) Armer, Hmmm, Oggok, Metl, Lether, Huh, Them, Huhu, Dumb, start, cave · directions, question |
| event\_say · 12 | e.message:findi("bouncers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua#L13) Bouncer, Bouncers, Oggok, Clurg, smasher, smash, best, boss |
| event\_say · 14 | e.message:findi("craknek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua#L15) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 16 | e.message:findi("leader") or e.message:findi("king") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua#L17) Zulort, Him, strongest, shaman |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua#L19) Huh, Rest, sleep, cave · question |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua#L21) Cikoona, Rora, smashies, wepuns, smash, cave, shop · directions |
| event\_say · 22 | e.message:findi("chef") or e.message:findi("dooga") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bouncer_Xak.lua#L23) Chef, Dooga, Clurg's, Crakneks, cooker, coin, cook, hehe, meat · request, trade |

## T02649

**Bozlum Blossom** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bozlum_Blossom.lua)

NPC candidates 49023

**Inputs** · hail / wrong / garden

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bozlum_Blossom.lua#L3) heaves, sigh |
| event\_say · 4 | e.message:findi("wrong") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bozlum_Blossom.lua#L5) \[garden\] · Boz, flowers, garden, perty, grow |
| event\_say · 6 | e.message:findi("garden") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bozlum_Blossom.lua#L7) Boz, Right, footprints, biggins, garden, happen, feets · question • signal Bozlum\_Blossom\_pet · 49022, 1 |
| event\_trade · 14 | Large Muddy Sandals #10628 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bozlum_Blossom.lua#L15) Brokk, parchment, smushing, garden, writes, piece • QuestReward Scribbled Parchment #10629 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Gift to Bozlum #10630 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bozlum_Blossom.lua#L18) Brokk, Bozlum, Flowers, cause, perty, silly, smell, sent • QuestReward Snow Blossoms #10609 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02650

**Bozlum Blossom pet** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bozlum_Blossom_pet.lua)

NPC candidates 49022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bozlum_Blossom_pet.lua#L3) tail, wags |

## T02651

**Brokk Boxtripper** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Brokk_Boxtripper.lua)

NPC candidates 49061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Scribbled Parchment #10629 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Brokk_Boxtripper.lua#L5) Brokk, Bozlum's, Boz, Umm, Dem, Bozlum, flowers, purpose, better, garden, maybe · request • QuestReward Gift to Bozlum #10630 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02652

**Bubbgrib** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bubbgrib.lua)

NPC candidates 49054

**Inputs** · Hail / armor / plate / chain / sheet / temper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bubbgrib.lua#L3) \[armor\] · Yooz, Mez, Bubbgrib, blood-red, really, within, armor, heavy · conflict |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bubbgrib.lua#L5) \[plate / chain\] · Mez, Which, armorz, chain, plate, weak, yooz · question |
| event\_say · 6 | e.message:findi("plate") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bubbgrib.lua#L7) \[sheets of metal\] · Yooz, Don't, Amber, Gud, shinystone, enchanted, adamanty, jointing, leather · conflict |
| event\_say · 8 | e.message:findi("chain") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bubbgrib.lua#L9) \[sheets of metal\] · Yooz, Bubbgrib, Mez, shinystone, chainmail, scratches, backside, unfolded · conflict |
| event\_say · 10 | e.message:findi("sheet") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bubbgrib.lua#L11) \[special temper\] · Wiv, Darky, Elf, Yooz, adamanty, unfolded, special, folded, hammer |
| event\_say · 12 | e.message:findi("temper") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Bubbgrib.lua#L13) Dis, Mez, Darky-robe, Bubbgrib's, Yooz, Oggie, Forge, Sellesty, Temper, adamanty, someting, friend, hammer, sheet |

## T02653

**Chef Dooga** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua)

NPC candidates 49062

**Inputs** · hail / hehe meat / gobbler / recipe / apron / froglok legs

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua#L3) \[HEHE meat\] · Eat, Chef, Dooga, Try, goodies, welcome, bones, hehe, meat · greeting |
| event\_say · 4 | e.message:findi("hehe meat") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua#L5) \[the Gobbler\] · Erudite, Flesh, Mmmm, Dooga, Gobbler, ground, secret, swamps, human, meats · request, directions, trade |
| event\_say · 6 | e.message:findi("gobbler") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua#L7) \[deliver froglok legs\] · Gobbler, Him, Dooga, butcher, deliver, froglok, someone, supply · request |
| event\_say · 8 | e.message:findi("recipe") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua#L9) \[the Gobbler\] · Recipe, Chef, Dooga's, Gobbler, recipes, secrets, share, hehe, meat · request |
| event\_say · 10 | e.message:findi("apron") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua#L11) Apron, Dooga, portions, butcher, froglok, pickled, aprons · request, trade, question |
| event\_say · 12>13 | e.message:findi("froglok legs") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua#L14) Gobbler, Maybe, Deliver, happy, thing, meat · request • SummonCursorItem Preserved Leg #13384 |
| event\_say · 12>16 | e.message:findi("froglok legs") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua#L17) Bouncer, closer, smash, head |
| event\_trade · - | — | [L24 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua#L24) Chef, Dooga, frogloks, butcher, pickled, pieces, apron · trade |
| event\_trade · 26 | Human Flesh #13364 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua#L27) Human, mmmmmmm, little, coins, meat, pies • Faction Clurg #228 2 • Faction Kazon Stormhammer #274 -2 • Faction Craknek Warriors #232 2 • Faction Green Blood Knights #261 2 • Faction Oggok Guards #337 2 • QuestReward none · XP 10000 · coin math.random(10)c math.random(10)s 0g 0p |
| event\_trade · 35 | High Elf Flesh #13365 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua#L36) High, Goes, Ogre, Swill, meat • Faction Clurg #228 2 • Faction Kazon Stormhammer #274 -2 • Faction Craknek Warriors #232 2 • Faction Green Blood Knights #261 2 • Faction Oggok Guards #337 2 • QuestReward none · XP 10000 · coin math.random(10)c math.random(10)s 0g 0p |
| event\_trade · 44 | Pickled Froglok #13452 + Pickled Froglok #13452 + Pickled Froglok #13452 + platinum 1 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Chef_Dooga.lua#L45) Gos, butcher, apron, cook, ogre • Faction Clurg #228 5 • Faction Kazon Stormhammer #274 -5 • Faction Craknek Warriors #232 5 • Faction Green Blood Knights #261 5 • Faction Oggok Guards #337 5 • QuestReward Ogre Butcher Apron #12217 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02654

**Clurg** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua)

NPC candidates 49049

**Inputs** · hail / bouncers / flaming clurg / imposter drink / rival guilds / unique drinks / barkeeps in freeport / special book / blood temper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L3) \[unique drinks / Bouncers\] · Try, Bouncers, remember, drinks, friend, unique, crush · greeting |
| event\_say · 4 | e.message:findi("bouncers") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L5) \[Flaming Clurg / rival guilds\] · Bouncers, Flaming, Clurg, Oggok, encountered, enforcers, greatness, organized, creation |
| event\_say · 6 | e.message:findi("flaming clurg") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L7) \[imposter drink\] · Flaming, Clurg, Oggok, Unfortunately, creation, greatest, imposter, brought, respect |
| event\_say · 8>9 | e.message:findi("imposter drink") → player:GetFactionValue(NPC) \>= 50 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L10) Neriak's, Foreign, Quarter, Anyone, rewarded, barkeep, greatly, returns, similar · trade |
| event\_say · 8>11 | e.message:findi("imposter drink") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L12) Oggok, conversation, ways · directions |
| event\_say · 8>13 | e.message:findi("imposter drink") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L14) Oggok, Leave, brave, enemy · standing |
| event\_say · 16 | e.message:findi("rival guilds") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L17) Oggok, Greenblood, Craknek, Greenbloods, Few, Clurg, battleground, intellect, remember, superior, warriors |
| event\_say · 18 | e.message:findi("unique drinks") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L19) \[barkeeps in Freeport / Flaming Clurg\] · Norrath, Freeport, Flaming, Clurg, Ogre, Swill, barkeeps, creator, served, both |
| event\_say · 20 | e.message:findi("barkeeps in freeport") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L21) \[special book\] · Freeport, journeyed, acquired, compiled, recipes, special |
| event\_say · 22>23 | e.message:findi("special book") → player:GetFactionValue(NPC) \>= 50 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L24) Freeport, Barkeep, Compendium, experimenting, compiled, dearly, drinks, return · request, trade |
| event\_say · 22>25 | e.message:findi("special book") → player:GetFactionValue(NPC) \>= 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L26) Oggok, conversation, ways · directions |
| event\_say · 22>27 | e.message:findi("special book") → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L28) Oggok, Leave, brave, enemy · standing |
| event\_say · 30 | e.message:findi("blood temper") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L31) Ogre, Swill, designing, strongest, bouncers, invented, weapons · hunt, conflict |
| event\_trade · 38 | player:GetFactionValue(NPC) \>= 50 and Barkeep Compendium #13379 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L39) Ahhh, Barkeep, Compendium, Obtaining, returned, payment, service, simple, man's • Faction Clurg #228 50 • Faction Kazon Stormhammer #274 -50 • Faction Green Blood Knights #261 50 • Faction Craknek Warriors #232 50 • Faction Oggok Guards #337 50 • QuestReward Stein of Moggok #13380 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 47 | player:GetFactionValue(NPC) \>= 50 and Ogre Head #13378 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L48) Haha, Flaming, Pungla's, Consider, Clurg, yourself, rotting, tonight, friend, drink · request • Faction Clurg #228 15 • Faction Kazon Stormhammer #274 -15 • Faction Green Blood Knights #261 15 • Faction Craknek Warriors #232 15 • Faction Oggok Guards #337 15 • QuestReward pool Large Ringmail Sleeves #3132 \| Large Ringmail Coat #3128 \| Large Ringmail Gloves #3134 \| Large Ringmail Pants #3135 \| Large Ringmail Boots #3136 \| Star Rose Quartz #10021 \| Pearl #10024 \| Ogre War Maul #6302 \| A Crude Stein #13355 \| Warhammer #6006 · XP 500 · coin 0c 0s 1g 5p |
| event\_trade · 56 | otherwise | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Clurg.lua#L57) handed, dumb, gift, ogre |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02655

**Crunga** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Crunga.lua)

NPC candidates 49063

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Crunga.lua#L3) Hullo, Buy, stuff · trade |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Crunga.lua#L11) Nice, Weeze, muffins, stinky, check, later, money • Faction Merchants of Oggok #338 2 • Faction Clurg #228 1 • Faction Oggok Guards #337 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Crunga.lua#L17) Weeze, getting, loaves, bread, check, happy • Faction Merchants of Oggok #338 4 • Faction Clurg #228 3 • Faction Oggok Guards #337 3 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02656

**Emissary Glib** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Emissary_Glib.lua)

NPC candidates 49127

**Inputs** · hail / marda

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Emissary_Glib.lua#L7) Gloop, sent · question |
| event\_say · 8 | e.message:findi("marda") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Emissary_Glib.lua#L9) Gloop, Guk, Marda, captain's, capturing, community, important, necklaces · request, hunt, directions, trade, standing |
| event\_trade · 15 | Frog Eye Necklace #13369 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Emissary_Glib.lua#L16) captain, stopped, people, search, slayer • Faction Oggok Citizen #143 1 • QuestReward none · XP 500 · coin 0c 0s 7g 5p |
| event\_trade · 19 | Frog Eye Necklace #13370 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Emissary_Glib.lua#L20) Oooh, During, Guk, Marda's, Grobb, Groak, Glib, appreciation, information, dispatched, provisions, reorganize · request • Faction Oggok Citizen #143 2 • QuestReward pool Forager Bag #17928 \| Hopper Spear #13371 · XP 500 · coin 0c 0s 1g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T02657

**Erung** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Erung.lua)

NPC candidates 49064

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Erung.lua#L3) Huh, Youse, sumthin · trade, question · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Erung.lua#L11) Deez, Here's, Tanks, muffins, stocked, mmmmm, money, meez • Faction Merchants of Oggok #338 2 • Faction Clurg #228 1 • Faction Oggok Guards #337 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Erung.lua#L17) Weeze, getting, loaves, bread, check, happy • Faction Merchants of Oggok #338 4 • Faction Clurg #228 3 • Faction Oggok Guards #337 3 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02658

**Grapok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grapok.lua)

NPC candidates 49047

**Inputs** · hail / bordag sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grapok.lua#L3) \[Bordag send you\] · Bordag, send · question · variable |
| event\_say · 4 | e.message:findi("bordag sent me") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grapok.lua#L5) Best, Biggest, Fight, practice, against, lizard, crush, enemy · request, question |
| event\_trade · 12 | Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grapok.lua#L13) Hmm, against, lizard, thread, four, head · request • QuestReward Ruthless Bracer #7375 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · 15 | Silk Thread #16486 + Silk Thread #16486 + Silk Thread #16486 + Silk Thread #16486 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grapok.lua#L16) lizards, cover, fight, pants, doll · request • QuestReward Ruthless Cap #7376 · XP 400 · coin 0c 0s 0g 0p |
| event\_trade · 18 | Mystic Doll #13367 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grapok.lua#L19) wepun, wings, bats, doll, play · request • QuestReward Ruthless Leggings #7377 · XP 600 · coin 0c 0s 0g 0p |
| event\_trade · 21 | Giant Bat Fur #13061 + Giant Bat Fur #13061 + Giant Bat Wing #13062 + Giant Bat Wing #13062 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grapok.lua#L22) Last, lizards, tails, four, keep, kill · request, hunt • QuestReward Ruthless Claw #7378 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grapok.lua#L25) armur, quick, done, jobs, last · directions • QuestReward Ruthless Leather #7379 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02659

**Grevak** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grevak.lua)

NPC candidates 49037

**Inputs** · Hail / new peon / i am an outsider

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grevak.lua#L3) \[new peon / outsider\] · Powerful, Grevak, Still, Speak, Fool, outsider, members, needed, peons, peon · conflict, question |
| event\_say · 4>5 | e.message:findi("new peon") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grevak.lua#L6) Grevak, Touch, Greenblood, Peon, Peons, shadowknight, lizardman, lizardmen, greater, return · request, hunt, directions, gratitude |
| event\_say · 4>7 | e.message:findi("new peon") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grevak.lua#L8) Foe, Greenbloods, Best |
| event\_say · 10 | e.message:findi("i am an outsider") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grevak.lua#L11) pain, soon · directions, standing |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grevak.lua#L17) Two, Grevak, spoke |
| event\_trade · 19 | Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grevak.lua#L20) Healing, Continue, shamans, create, lizard, spells, tails · hunt • Faction Green Blood Knights #261 10 • Faction Clurg #228 5 • Faction Storm Guard #312 -1 • Faction Shadowknights of Night Keep #308 -1 • QuestReward pool Large Tattered Skullcap #2125 \| Large Tattered Mask #2126 \| Large Tattered Gorget #2127 \| Large Tattered Shoulderpads #2129 \| Large Tattered Wristbands #2133 \| Large Tattered Gloves #2134 \| Large Buckler #9016 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 100 and Mystic Doll #13367 + Mystic Doll #13367 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Grevak.lua#L27) Greenbloods, continue, become, knight, shaman, fight · request, greeting • Faction Green Blood Knights #261 10 • Faction Clurg #228 5 • Faction Storm Guard #312 -1 • Faction Shadowknights of Night Keep #308 -1 • QuestReward pool Pickled Lizard #13453 \| Rusty Short Sword #5013 \| Rusty Axe #5014 \| Rusty Two Handed Battle Axe #5025 \| Rusty Broad Sword #5016 \| Rusty Long Sword #5019 \| Rusty Battle Axe #5020 \| Rusty Two Handed Sword #5023 \| Spell: Siphon Strength #15343 \| Spell: Invisibility vs Undead #15235 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02660

**Guntrik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Guntrik.lua)

NPC candidates 49046

**Inputs** · hail / what crakneks / bash / help crakneks

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Guntrik.lua#L3) \[help Crakneks / want Guntrik bash your face\] · Mmmph, Craknek, Crakneks, Guntrik, promising, supposed, things, swamp, bash · question · variable |
| event\_say · 4 | e.message:findi("what crakneks") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Guntrik.lua#L5) Crakneks, Through, Greenbloods, Bouncers, warriors, bashing, caves, smash, thems |
| event\_say · 6 | e.message:findi("bash") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Guntrik.lua#L7) bash, hurt • attack player.Name |
| event\_say · 9>10 | e.message:findi("help crakneks") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Guntrik.lua#L11) Clurg's, founded, hunters, special, crests, humans · request, directions |
| event\_say · 9>12 | e.message:findi("help crakneks") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Guntrik.lua#L13) Craknek, blood, enemy, smell · conflict |
| event\_trade · 20 | A tattered note #18787 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Guntrik.lua#L21) Craknek, Bash, Remember, Greenbloods, Crakneks, mushrooms, froggies, stronger, lizards • Faction Craknek Warriors #232 100 • Faction Clurg #228 15 • Faction Green Blood Knights #261 -15 • QuestReward Mud Stained Skin Tunic\* #13525 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 100 and A Nobles Crest #13361 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Guntrik.lua#L27) Hunhuh, Remember, Guntrik, special, trouble, things, junk, keep · request, standing • Faction Craknek Warriors #232 15 • Faction Clurg #228 2 • Faction Green Blood Knights #261 -2 • QuestReward pool Bronze Two Handed Sword #5030 \| Bronze Two Handed Battle Axe #5037 \| Bronze Two Handed Hammer #6021 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 32 | player:GetFactionValue(NPC) \>= 100 and Tattered Parchment #18883 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Guntrik.lua#L33) Ooh, Rathe, Mountains, Drinn's, Inn, Kill, Say, Guntrik, warriors, command, hunters, owners', scalps · request, hunt, directions • Faction Craknek Warriors #232 2 • Faction Clurg #228 1 • Faction Green Blood Knights #261 -1 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02661

**Horgus** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Horgus.lua)

NPC candidates 49045

**Inputs** · hail / craknek / pest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Horgus.lua#L3) \[Craknek / pest\] · Craknek, pest · question |
| event\_say · 4 | e.message:findi("craknek") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Horgus.lua#L5) Horgus, Crakneks, Greenbloods, Taste, lizards, lizard, armur, gives, smash · request |
| event\_say · 6 | e.message:findi("pest") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Horgus.lua#L7) Bah, Greenbloods, join, weak |
| event\_trade · 14 | Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Horgus.lua#L15) lizards, promise, armur, smash • Faction Craknek Warriors #232 10 • Faction Clurg #228 1 • Faction Green Blood Knights #261 -1 • QuestReward pool Large Patchwork Boots #2136 \| Large Patchwork Pants #2135 \| Large Patchwork Sleeves #2132 \| Large Patchwork Tunic #2128 \| Large Patchwork Cloak #2130 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02662

**Kizrak the Tyrant** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kizrak_the_Tyrant.lua)

NPC candidates 49074

**Inputs** · Hail / purpose / kizrak / fools / heroes / Warlord

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kizrak_the_Tyrant.lua#L3) \[purpose\] · pointless, potential, unsheath, destroy, purpose · request, hunt, question |
| event\_say · 4 | e.message:findi("purpose") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kizrak_the_Tyrant.lua#L5) \[Kizrak the Tyrant\] · Kizrak, Tyrant, apparently, domination, victories, glorious, nothing · question |
| event\_say · 6 | e.message:findi("kizrak") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kizrak_the_Tyrant.lua#L7) \[they are all sniveling fools\] · Kizrak, Tyrant, Zek, Warlord, Ogre, destruction, impatience, sniveling, backside, champion · directions |
| event\_say · 8 | e.message:findi("fools") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kizrak_the_Tyrant.lua#L9) \[Realm of Heroes\] · Zek, Ogres, Norrath, Realm, Heroes, creations, monstrous, strongest, stupidity, ascended |
| event\_say · 10 | e.message:findi("heroes") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kizrak_the_Tyrant.lua#L11) \[Warlord\] · Warlord, Realm, Heroes, Teir, Dal, strengthening, recognized, slobbering, witnessing, creatures · request, directions |
| event\_say · 12 | e.message:findi("Warlord") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kizrak_the_Tyrant.lua#L13) Warlord's, intelligence, creature, yourself, command, deliver · request, directions, trade, standing, conflict |

## T02663

**Kogna** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kogna.lua)

NPC candidates 49044

**Inputs** · Hail / real tuff craknek / meats

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kogna.lua#L3) \[real tuff Craknek\] · Craknek, tinking, real, tuff · question |
| event\_say · 4>5 | e.message:findi("real tuff craknek") → player:GetFactionValue(NPC) \>= 50 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kogna.lua#L6) \[meats\] · Craknek, bestest, bringed, tinking, liddle, lizard |
| event\_say · 4>7 | e.message:findi("real tuff craknek") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kogna.lua#L8) dedication, discuss, matters, cause, prove |
| event\_say · 4>9 | e.message:findi("real tuff craknek") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kogna.lua#L10) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 12 | e.message:findi("meats") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kogna.lua#L13) Yup, sumting, brings, gives, meats, four |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 50 and Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Kogna.lua#L20) Bah, Craknek, Maybe, Greenbloods, learned, lizards, teaches, tuffest, finded · question • Faction Craknek Warriors #232 5 • Faction Clurg #228 1 • Faction Green Blood Knights #261 -1 • QuestReward pool Rusty Two Handed Battle Axe #5025 \| Rusty Two Handed Sword #5023 · XP 25 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02664

**Lork** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua)

NPC candidates 49043

**Inputs** · hail / help crakneks / help self / uglan

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L3) \[help Crakneks / help self\] · Crakneks, hear, self · question · variable |
| event\_say · 4>5 | e.message:findi("help crakneks") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L6) Crakneks, Innoth, Innotu, Innooth, Arghh, Oggok, Lork, Nork, adventurer, alligator, brother, outside, strong · request, directions, question |
| event\_say · 4>7 | e.message:findi("help crakneks") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L8) Crakneks, Helps, Horgus, Den, trusts |
| event\_say · 4>9 | e.message:findi("help crakneks") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L10) Craknek, blood, enemy, smell · conflict |
| event\_say · 12 | e.message:findi("help self") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L13) Oggok, cowards, leave, bash, self · standing |
| event\_say · 14>15 | e.message:findi("uglan") → player:GetFactionValue(NPC) \>= 100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L16) Uglan, Oggok, Neriak, Work, Crakneks, warrior, brave, elves, dark |
| event\_say · 14>17 | e.message:findi("uglan") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L18) Crakneks, Helps, Horgus, Den, trusts |
| event\_say · 14>19 | e.message:findi("uglan") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L20) Craknek, blood, enemy, smell · conflict |
| event\_say · 22 | e.message:findi("help self") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L23) Oggok, cowards, leave, bash, self · standing |
| event\_trade · - | — | [L29 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L29) Lork, Crushbone, Oggok, heart, dead · question |
| event\_trade · 31 | Intricate Toothed Ring #20523 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L32) Uglan, danks • QuestReward A Stein #16547 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 100 and Ogre Arm #13356 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L35) \[Uglan\] · Ahhh, Boohoohoo, Nork, Crakneks, Uglan, Poor, killing, trouble, warrior, begins, broken · request, directions, gratitude • Faction Craknek Warriors #232 10 • Faction Clurg #228 1 • Faction Green Blood Knights #261 -1 • QuestReward A Cracked Stein #13357 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 40 | player:GetFactionValue(NPC) \>= 100 and A Sealed Letter #18840 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L41) Replace, Dumb, Zulort, Oggok, Crushbone, Lork, ambassador, friend, hearts, elves, guess · request, hunt • Faction Craknek Warriors #232 10 • Faction Clurg #228 1 • Faction Green Blood Knights #261 -1 • QuestReward pool Bronze Two Handed Sword #5030 \| Bronze Two Handed Hammer #6021 · XP 500 · coin 0c 0s 7g 0p |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= 100 and Black Heart #13358 + Black Heart #13227 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Lork.lua#L47) Craknek, Hero, Smash, strongest, reward, elves, best, blue · request, hunt, gratitude • Faction Craknek Warriors #232 25 • Faction Clurg #228 3 • Faction Green Blood Knights #261 -3 • QuestReward pool Gatorsmash Maul #13359 \| A Crude Stein #13355 \| Large Patchwork Boots #2136 \| Large Patchwork Cloak #2130 \| Large Patchwork Pants #2135 \| Large Patchwork Sleeves #2132 \| Large Patchwork Tunic #2128 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02665

**Marda** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua)

NPC candidates 49041

**Inputs** · hail / smart ogre / syllable / secret mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua#L3) intelligence, syllables, glimmer, shamans, welcome · greeting, question · variable |
| event\_say · 4>5 | e.message:findi("smart ogre") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua#L6) First, Grevak, Greenblood, Knights, 5, intelligence, performed, advanced, mission, service · request |
| event\_say · 4>7 | e.message:findi("smart ogre") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua#L8) Knights, Greenbloods, deal |
| event\_say · 10 | e.message:findi("syllable") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua#L11) Crakneks, speaking, thought, better, fare |
| event\_say · 12>13 | e.message:findi("secret mission") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua#L14) Oggok, Bouncer's, Glib, Greenblood, advancements, protection, addition, business, delicate · directions • unique\_spawn Emissary\_Glib · 49127, 0, 0, 383, -205.3, 66.1, 0 |
| event\_say · 12>16 | e.message:findi("secret mission") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua#L17) Greenbloods, loyalty, cause, prove |
| event\_say · 12>18 | e.message:findi("secret mission") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua#L19) Knights, Greenbloods, deal |
| event\_trade · 27 | Tattered Note #18884 or A Sealed Letter #18886 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua#L28) Hmmm, Zimbittle, Kill, decided, finally, hoppers, lizards, mystics · request, hunt, directions, question • Faction Shamen of War #394 10 • QuestReward pool Spell: Drowsy #15270 \| Spell: Endure Disease #15226 \| Spell: Spirit of Bear #15279 \| Spell: Summon Drink #15211 · exp 50 |
| event\_trade · 31 | A Sealed Letter #18886 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua#L32) Hmmm, Zimbittle, Kill, decided, finally, called, return, proof · request, hunt, directions, question |
| event\_trade · 33 | A Tattered Cloth Note #18885 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua#L34) Dynn, Dark, Elf, North, information, quickly, b'dynn, larger, making · directions, question • Faction Shamen of War #394 20 • QuestReward pool Spell: Drowsy #15270 \| Spell: Endure Disease #15226 \| Spell: Spirit of Bear #15279 \| Spell: Summon Drink #15211 · exp 100 |
| event\_trade · 37 | Zimbittle's Pouch #17929 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Marda.lua#L38) Ahhh, Learn, bright, master, glory, spell, work · request • Faction Shamen of War #394 25 • QuestReward pool Spell: Drowsy #15270 \| Spell: Endure Disease #15226 \| Spell: Spirit of Bear #15279 \| Spell: Summon Drink #15211 · exp 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02666

**Ruksa** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Ruksa.lua)

NPC candidates 49035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02667

**Soonog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Soonog.lua)

NPC candidates 49038

**Inputs** · hail / greenblood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Soonog.lua#L3) \[Greenblood\] · Greenblood · question |
| event\_say · 4>5 | e.message:findi("greenblood") → player:GetFactionValue(NPC) \>= 50 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Soonog.lua#L6) Norrath, Craknek, Greenblood, wannabees, scariest, warriors, bestest, lizards · request |
| event\_say · 4>7 | e.message:findi("greenblood") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Soonog.lua#L8) dedication, discuss, matters, cause, prove |
| event\_say · 4>9 | e.message:findi("greenblood") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Soonog.lua#L10) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · 17 | A tattered note #18789 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Soonog.lua#L18) Soonog, strong, fight, army, rule • Faction Green Blood Knights #261 100 • Faction Clurg #228 50 • Faction Storm Guard #312 -15 • Faction Shadowknights of Night Keep #308 -15 • QuestReward Green Stained Skin Tunic\* #13527 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Soonog.lua#L25) Small, Greenblood, eberyting, learning, knights, tuffest, scared · hunt • Faction Green Blood Knights #261 5 • Faction Clurg #228 2 • Faction Storm Guard #312 -1 • Faction Shadowknights of Night Keep #308 -1 • QuestReward Rusty Two Handed Sword #5023 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02668

**Soulbinder Trurg** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Soulbinder_Trurg.lua)

NPC candidates 49082

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Soulbinder_Trurg.lua#L3) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 4 | e.message:findi("bind my soul") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Soulbinder_Trurg.lua#L5) Binding, return, soul · request, conflict • CastSpell 2049, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02669

**Varrok Neckchopper** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Varrok_Neckchopper.lua)

NPC candidates 49055

**Inputs** · Hail / war mace / war hammer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("Hail") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Varrok_Neckchopper.lua#L4) \[war mace / war hammer\] · Yoo, Varrok, toughest, weapons, hammer, weapon, lands · trade, question |
| event\_say · 2>5 | e.message:findi("Hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Varrok_Neckchopper.lua#L6) toughest, weapons, lands |
| event\_say · 8>9 | e.message:findi("war mace") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Varrok_Neckchopper.lua#L10) Yoo, Den, Oggok, Ogre, Swill, adamantite, powerful, stronger, instead, special · request, directions, conflict, question |
| event\_say · 12>13 | e.message:findi("war hammer") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Varrok_Neckchopper.lua#L14) Yoo, Den, Oggok, Ogre, Swill, Powerful, adamantite, stronger, instead, special, hammer · conflict, question |

## T02670

**Zarg Knightbane** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zarg_Knightbane.lua)

NPC candidates 49066

**Inputs** · Hail / plate / bouncer shield / blood temper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("Hail") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zarg_Knightbane.lua#L4) \[war plate / bouncer shield\] · Yoo, bouncer, shield, armor, plate, teach · trade, question |
| event\_say · 2>5 | e.message:findi("Hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zarg_Knightbane.lua#L6) Yoo, armor · trade, question |
| event\_say · 8>9 | e.message:findi("plate") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zarg_Knightbane.lua#L10) First, Dat, Nary, Neera, Oggok, Den, Different, adamantite, jointing, amounts, leather, padding · conflict, question |
| event\_say · 12>13 | e.message:findi("bouncer shield") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zarg_Knightbane.lua#L14) Ebbery, Oggok, Yoo, adamantite, bouncer, shields, special, hammer · conflict |
| event\_say · 16>17 | e.message:findi("blood temper") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zarg_Knightbane.lua#L18) Yoo, Clurg, mighty, temper, blood, knows, plate · conflict, question |

## T02671

**Zulort** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua)

NPC candidates 49042

**Inputs** · hail / help / bedder shaman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua#L4) \[gonna help\] · Shaman, War, Warlord, doggies, stoopid, boddie, fights, learns · question |
| event\_say · 2>5>6 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("help") → player:GetFactionValue(NPC) \>= 50 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua#L7) Warlord, Shamans, War, Him, Gets, Helping, Greenbloods, Crakneks, munchings, fleshies, watching, friends, froglok · hunt |
| event\_say · 2>5>8 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("help") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua#L9) dedication, discuss, matters, cause, prove |
| event\_say · 2>5>10 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("help") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua#L11) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 2>13>14 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("bedder shaman") → player:GetFactionValue(NPC) \>= 50 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua#L15) Yoo, Them, Feerrott, Kill, lizards, bodder, majiks, shaman, bedda · request, hunt, question |
| event\_say · 2>13>16 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("bedder shaman") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua#L17) dedication, discuss, matters, cause, prove |
| event\_say · 2>13>18 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("bedder shaman") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua#L19) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 22>23 | otherwise → e.message:findi("hail") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua#L24) Shaman, War, Warlord, fights, learns, spells, gotta, likes · question |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 50 and eq.is\_the\_ruins\_of\_kunark\_enabled() and Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua#L32) \[bedder shaman\] · Warlord, Berry, Gimme, learning, watching, teaches, bedder, shaman · question • Faction Shamen of War #394 5 • QuestReward Spell: Burst of Flame #15093 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 50 and eq.is\_the\_ruins\_of\_kunark\_enabled() and Allize Volew Medicine Bag #14199 + Mystic Doll #13367 + Mystic Doll #13367 + Mystic Doll #13367 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua#L36) Dis, Warlord, Wear, strong, symbol, happy, majik, stuff • Faction Shamen of War #394 5 • QuestReward Initiate Symbol of Rallos Zek #1444 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 39 | A tattered note #18788 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oggok/Zulort.lua#L40) Shaman, War, Zulort, majik • Faction Shamen of War #394 100 • QuestReward Dirty Patched Fur Tunic\* #13526 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

