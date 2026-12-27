# Nagafen's Lair · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#t04570) · [Lord Nagafen](#t04571) · [Targin the Rock](#t04572) · [Zordak Ragefire](#t04568) · [Zordak Ragefire](#t04569) · [Zordak Ragefire](#t04573)

## T04570

**** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/32005.lua)

NPC candidates 32005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | set\_timer "Zordak", math.random(1000,86400000) |
| event\_timer · 8 | e.timer == "Zordak" | unique\_spawn #Zordak\_Ragefire · 32003, 0, 0, -825, -1448, 89, 0 • stop\_timer "Zordak" |

## T04571

**Lord Nagafen** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/Lord_Nagafen.lua)

NPC candidates 32040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity SpawnX - range, SpawnX + range, SpawnY - range, SpawnY + range |
| event\_spawn · 11 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(32003) | depop\_with\_timer 32003 |
| event\_enter · 18 | eq.is\_the\_scars\_of\_velious\_enabled() and player.Level \> 52 and player:Admin() \< 80 | [L19 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/Lord_Nagafen.lua#L19) banish, fight • MovePC 27, 534, 913, 55, 0 |
| event\_combat · 25 | e.joined | set\_timer "1", 1000 |
| event\_combat · 28 | otherwise | stop\_timer "1" |
| callback 40 · 35>38>41 | e.timer == "1" → eq.is\_the\_scars\_of\_velious\_enabled() and NPC:CountHateList() \> 0 → ent:IsClient() | [L42 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/Lord_Nagafen.lua#L42) banish, fight • MovePC 27, 534, 913, 55, 0 |
| callback 40 · 35>38>41>43 | e.timer == "1" → eq.is\_the\_scars\_of\_velious\_enabled() and NPC:CountHateList() \> 0 → ent:IsClient() → ent:CastToClient().BindZoneID == 32 | SetBindPoint 27, 534, 913, 55 |
| event\_signal · 67 | e.signal == 1 | [L68 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/Lord_Nagafen.lua#L68) Ring, Claws, Sleeper, Lady, Vox, awakened, glorious, nuptials, delayed, proceed |
| event\_death\_complete · 73 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(32005) | signal \_\_ · 32005, 1 |

## T04572

**Targin the Rock** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/Targin_the_Rock.lua)

NPC candidates 32067

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/Targin_the_Rock.lua#L3) personal, actions, affront, history, learn |
| event\_attack · - | — | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/Targin_the_Rock.lua#L8) personal, actions, affront, history, learn |

## T04568

**Zordak Ragefire** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/%23%23Zordak_Ragefire.lua)

NPC candidates 32038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Zordakalicus\_Ragefire · 32001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T04569

**Zordak Ragefire** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/%23Zordak_Ragefire.lua)

NPC candidates 32038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 3 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(32040) | depop\_with\_timer |
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/%23Zordak_Ragefire.lua#L10) Zordak's, Plasmatic, Priesthood, Lord, Nagafen's, unblinking, creature, fortress, powerful, untimely · greeting, conflict |
| event\_trade · 17 | Shimmering Pearl #28054 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/%23Zordak_Ragefire.lua#L18) Triumvirate, Omak, missionaries, maniacally, strength, crushes, inhuman • AddToHateList player, 1 • spawn2 ##Zordak\_Ragefire · 32004, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04573

**Zordak Ragefire** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/Zordak_Ragefire.lua)

NPC candidates 32038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/Zordak_Ragefire.lua#L3) Zordak's, Plasmatic, Priesthood, Lord, Nagafen's, unblinking, creature, fortress, powerful, untimely · greeting, conflict |
| event\_trade · 10 | Shimmering Pearl #28054 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldungb/Zordak_Ragefire.lua#L11) Triumvirate, Skyfire, Missionaries, expression, shimmering, succeeded, engulfed, homeland · request, hunt • QuestReward Swirling Pearl #28059 + Zordak's Box of Bindings #17175 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

