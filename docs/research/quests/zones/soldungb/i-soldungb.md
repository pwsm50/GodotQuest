# Nagafen's Lair · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Lord Nagafen](#i06631) · [player](#i06635) · [Targin the Rock](#i06632) · [Zordak Ragefire](#i06633) · [Zordakalicus Ragefire](#i06634)

## I06631

**Lord Nagafen** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungb/Lord_Nagafen.lua)

NPC candidates 32040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reset\_encounter · - | — | SetHP NPC.MaxHP |
| reset\_encounter · - | — | MoveTo spawn\_x, spawn\_y, spawn\_z, spawn\_h, true |
| reset\_encounter · - | — | stop\_timer "leash" |
| reset\_encounter · - | — | set\_next\_hp\_event 96 |
| event\_spawn · - | — | set\_proximity spawn\_x - range, spawn\_x + range, spawn\_y - range, spawn\_y + range |
| event\_spawn · - | — | set\_next\_hp\_event 96 |
| event\_hp · - | — | stop\_timer "leash" |
| event\_hp · - | — | event\_aggro event\_aggro e |
| event\_hp · - | — | set\_next\_hp\_event math.max(1, math.floor(NPC.HPRatio) - 9) |
| event\_aggro · - | — | set\_timer "leash", 1000 |
| event\_timer · 41 | NPC.X \< -1000 or NPC.X \> -650 or NPC.Y \< -1500 or NPC.Y \> -1290 | reset\_encounter reset\_encounter e |

## I06635

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungb/player.lua)

Empty file. No dialogue inferred.

## I06632

**Targin the Rock** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungb/Targin_the_Rock.lua)

NPC candidates 32067

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L4 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungb/Targin_the_Rock.lua#L4) personal, actions, affront, history, learn |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungb/Targin_the_Rock.lua#L8) variable |
| event\_attack · - | — | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungb/Targin_the_Rock.lua#L13) variable |

## I06633

**Zordak Ragefire** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungb/Zordak_Ragefire.lua)

NPC candidates 32038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 5 | NPC.NPCTypeID == 91096 | attack player.Name |
| event\_say · 11 | e.message:findi("hail") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungb/Zordak_Ragefire.lua#L12) Zordak's, Plasmatic, Priesthood, Lord, Nagafen's, unblinking, creature, fortress, powerful, untimely · greeting, conflict |
| event\_trade · 19 | Shimmering Pearl #28054 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungb/Zordak_Ragefire.lua#L20) Triumvirate's, Triumvirate, enchantment, expression, shimmering, disguise, engulfed · request, standing • spawn2 Zordak\_Ragefire · 91096, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · 29 | NPC.NPCTypeID == 91096 | spawn2 Zordakalicus\_Ragefire · 91090, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I06634

**Zordakalicus Ragefire** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldungb/Zordakalicus_Ragefire.lua)

NPC candidates 91090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |

