# guildhall · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Healer](#i02626) · [player](#i02629) · [Porter](#i02627) · [Zeflmin Werlikanin](#i02628)

## I02626

**Healer** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Healer.lua)

NPC candidates 345006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - ProxDist, xloc + ProxDist, yloc - ProxDist, yloc + ProxDist, zloc - ProxDist, zloc + ProxDist |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02629

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_connect · - | — | event\_enter\_zone event\_enter\_zone e |
| event\_enter\_zone · 8 | NPC:IsInAGuild() == false | MovePC 344, 19, -55, 5, 0 |
| event\_enter\_zone · - | — | set\_timer "zone\_in", 3 \* 1000 |
| file · - | — | [L21 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L21) Plane, Hate |
| file · - | — | [L22 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L22) Plane, Sky |
| file · - | — | [L24 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L24) Northern, Plains, Karana |
| file · - | — | [L26 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L26) Lavastorm, Mountains |
| file · - | — | [L28 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L28) Greater, Faydark |
| file · - | — | [L30 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L30) Iceclad, Ocean |
| file · - | — | [L32 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L32) Twilight, Sea |
| file · - | — | [L34 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L34) Wall, Slaughter |
| file · - | — | [L35 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L35) Barindu, Hanging, Gardens |
| file · - | — | [L37 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L37) Arcstone, Isle, Spirits |
| file · - | — | [L39 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L39) banner, guild |
| file · - | — | [L41 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L41) Plane, Time |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 50 | portal\_zone\_item \> 0 and portals\[portal\_zone\_item\] ~= nil | [L51 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/player.lua#L51) Zeflmin, Welikanin, currently, teleport, aligned, stone, says · variable |
| event\_popup\_response · 56 | portals\[e.popup\_id\] ~= nil | MovePC portals\[e.popup\_id\]\[2\], portals\[e.popup\_id\]\[3\], portals\[e.popup\_id\]\[4\], portals\[e.popup\_id\]\[5\], 0 |

## I02627

**Porter** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua)

NPC candidates 345005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 10, xloc + 10, yloc - 10, yloc + 10 |
| file · - | — | [L8 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L8) Plane, Hate |
| file · - | — | [L9 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L9) Plane, Sky |
| file · - | — | [L11 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L11) Northern, Plains, Karana |
| file · - | — | [L13 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L13) Lavastorm, Mountains |
| file · - | — | [L15 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L15) Greater, Faydark |
| file · - | — | [L17 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L17) Iceclad, Ocean |
| file · - | — | [L19 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L19) Twilight, Sea |
| file · - | — | [L21 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L21) Wall, Slaughter |
| file · - | — | [L22 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L22) Barindu, Hanging, Gardens |
| file · - | — | [L24 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L24) Arcstone, Isle, Spirits |
| file · - | — | [L26 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L26) banner, guild |
| file · - | — | [L28 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L28) Plane, Time |
| event\_enter · 36 | portal\_zone\_item \> 0 and portals\[portal\_zone\_item\] ~= nil | [L37 popup](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/%2523Porter.lua#L37) Teleport · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02628

**Zeflmin Werlikanin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua)

NPC candidates 345004

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L3) Even, companions, crystals, location, crystal, bitter · request, directions, greeting, trade, question · variable |
| file · - | — | [L8 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L8) Plane, Hate |
| file · - | — | [L9 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L9) Plane, Sky |
| file · - | — | [L11 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L11) Northern, Plains, Karana |
| file · - | — | [L13 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L13) Lavastorm, Mountains |
| file · - | — | [L15 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L15) Greater, Faydark |
| file · - | — | [L17 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L17) Iceclad, Ocean |
| file · - | — | [L19 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L19) Twilight, Sea |
| file · - | — | [L21 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L21) Wall, Slaughter |
| file · - | — | [L22 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L22) Barindu, Hanging, Gardens |
| file · - | — | [L24 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L24) Arcstone, Isle, Spirits |
| file · - | — | [L26 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L26) banner, guild |
| file · - | — | [L28 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L28) Plane, Time |
| event\_trade · 34 | eq.is\_current\_expansion\_secrets\_of\_faydwer() and Fuligan Soulstone of Innoruuk #10092 | set\_portal set\_portal e, 10092 |
| event\_trade · 36 | eq.is\_current\_expansion\_secrets\_of\_faydwer() and Cloudy Stone of Veeshan #10094 | set\_portal set\_portal e, 10094 |
| event\_trade · 38 | ? #64191 | set\_portal set\_portal e, 64191 |
| event\_trade · 40 | ? #76000 | set\_portal set\_portal e, 76000 |
| event\_trade · 42 | ? #76001 | set\_portal set\_portal e, 76001 |
| event\_trade · 44 | ? #76002 | set\_portal set\_portal e, 76002 |
| event\_trade · 46 | ? #76003 | set\_portal set\_portal e, 76003 |
| event\_trade · 48 | ? #76004 | set\_portal set\_portal e, 76004 |
| event\_trade · 50 | ? #76005 | set\_portal set\_portal e, 76005 |
| event\_trade · 52 | ? #76006 | set\_portal set\_portal e, 76006 |
| event\_trade · 54 | ? #76007 | set\_portal set\_portal e, 76007 |
| event\_trade · 56 | ? #76008 | set\_portal set\_portal e, 76008 |
| event\_trade · 58 | ? #76009 | set\_portal set\_portal e, 76009 |
| event\_trade · 60 | ? #76010 | set\_portal set\_portal e, 76010 |
| event\_trade · 62 | ? #76011 | set\_portal set\_portal e, 76011 |
| event\_trade · 64 | ? #76012 | set\_portal set\_portal e, 76012 |
| event\_trade · 66 | ? #76070 | set\_portal set\_portal e, 76070 |
| event\_trade · 68 | ? #88735 | set\_portal set\_portal e, 88735 |
| event\_trade · 70 | ? #88736 | set\_portal set\_portal e, 88736 |
| event\_trade · 72 | ? #88737 | set\_portal set\_portal e, 88737 |
| event\_trade · 74 | ? #88738 | set\_portal set\_portal e, 88738 |
| event\_trade · 76 | ? #88739 | set\_portal set\_portal e, 88739 |
| event\_trade · 78 | ? #88740 | set\_portal set\_portal e, 88740 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| set\_portal · 87 | portals\[item\] ~= nil | [L89 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L89) destination, platform, sickness, crystal, mutters · standing • [L90 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildhall/Zeflmin_Werlikanin.lua#L90) Guildhall, Portal, aligned · variable • set\_data guild\_portal, tostring(item), tostring(eq.seconds("1d")) |

