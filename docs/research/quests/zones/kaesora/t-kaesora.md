# Kaesora · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a freed soul](#t02006) · [a tome keeper](#t02007) · [enraged spectral librarian](#t02008) · [failed crypt raider](#t02009) · [spectral librarian](#t02010) · [tortured librarian](#t02011)

## T02006

**a freed soul** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/a_freed_soul.lua)

NPC candidates 88093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_death · 9 | math.random(100) \< 75 | CastSpell 1017, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## T02007

**a tome keeper** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/a_tome_keeper.lua)

NPC candidates 88047

**Inputs** · hail / peace of mind

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/a_tome_keeper.lua#L4) completely, awareness, ignores, shows |
| event\_say · 5 | e.message:findi("peace of mind") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/a_tome_keeper.lua#L6) First, Shackle, Steel, movement, pouring, realize, begins, rotted · directions |
| event\_trade · 12 | Shackle of Steel #4196 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/a_tome_keeper.lua#L13) tattered, nothing, things, among, drops • QuestReward pool Dark Black Tome #18359 \| Solid Black Tome #18462 \| Light Black Tome #18463 \| Dark Grey Tome #18464 \| Greyed Tome #18465 \| Light Grey Tome #18466 \| Dim White Tome #18467 \| Pale White Tome #18468 \| Faded White Tome #18469 \| Pure White Tome #18470 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02008

**enraged spectral librarian** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua)

NPC candidates 88087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_death\_complete · 10 | free\_spawn \< 3 | AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading |
| event\_death\_complete · 13 | free\_spawn == 3 | AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_death\_complete · 17 | free\_spawn == 4 | AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 22 | free\_spawn == 5 | AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 28 | free\_spawn \> 5 | AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 a\_freed\_soul · 88093, 0, 0, NPC.X, NPC.Y+5, NPC.Z, NPC.Heading |
| event\_combat · 39 | e.joined | stop\_timer "depop" |
| event\_combat · 41 | otherwise | set\_timer "depop", 300000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## T02009

**failed crypt raider** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/failed_crypt_raider.lua)

NPC candidates 88092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/failed_crypt_raider.lua#L3) feel, mist |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02010

**spectral librarian** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/spectral_librarian.lua)

NPC candidates 88000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Dull Diamond #10631 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/spectral_librarian.lua#L6) precious, trapped, little, leave, place · standing • QuestReward Enchanted Diamond #10618 · XP 0 · coin 0c 0s 0g 0p • AddToHateList player, 1 • spawn2 enraged\_spectral\_librarian · 88087, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02011

**tortured librarian** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/tortured_librarian.lua)

NPC candidates 88001

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/tortured_librarian.lua#L3) taken · request |
| event\_trade · - | — | [L9 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/tortured_librarian.lua#L9) returned |
| event\_trade · 11 | Venril the Chief #18069 + Before Green #18068 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/tortured_librarian.lua#L12) Something, existence, appeared, smells, death, fades · conflict • depop\_with\_timer • QuestReward Large Tassel Bookmark #12889 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

