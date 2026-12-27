# Permafrost Caverns · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Lady Vox](#t02829) · [Scout Janomin](#t02827) · [Scout Janomin](#t02830) · [The Icebound Spirit](#t02828) · [Zehkes the Great Storm](#t02831)

## T02829

**Lady Vox** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/Lady_Vox.lua)

NPC candidates 73057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity SpawnX - range, SpawnX + range, SpawnY - range2, SpawnY + range, SpawnZ - 20, SpawnZ + 50 |
| event\_enter · 16 | eq.is\_the\_scars\_of\_velious\_enabled() and player.Level \> 52 and player:Admin() \< 80 | [L17 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/Lady_Vox.lua#L17) banish, fight • MovePC 30, -7024, 2020, -60.7, 0 |
| event\_combat · 23 | e.joined | set\_timer "1", 1000 |
| event\_combat · 26 | otherwise | stop\_timer "1" |
| callback 38 · 33>36>39 | e.timer == "1" → eq.is\_the\_scars\_of\_velious\_enabled() and NPC:CountHateList() \> 0 → ent:IsClient() | [L40 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/Lady_Vox.lua#L40) banish, fight • MovePC 30, -7024, 2020, -60.7, 0 |
| callback 38 · 33>36>39>41 | e.timer == "1" → eq.is\_the\_scars\_of\_velious\_enabled() and NPC:CountHateList() \> 0 → ent:IsClient() → ent:CastToClient().BindZoneID == 73 | SetBindPoint 30, -7024, 2020, -60 |
| event\_signal · 65 | e.signal == 1 | [L66 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/Lady_Vox.lua#L66) Sleeper, Norrath, glorious, begin, exile, stirs |

## T02827

**Scout Janomin** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/%23Scout_Janomin.lua)

NPC candidates 73083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |
| event\_trade · 14 | Totem of the Ice Bear #9036 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/%23Scout_Janomin.lua#L15) Perfect, Elders, Shar, Vahl, exploration, sending, wrapped, choice, during · request, gratitude · variable • QuestReward Wrapped Ice Bear Totem #9037 + Official Seal of the Khati Sha #9031 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02830

**Scout Janomin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/Scout_Janomin.lua)

NPC candidates 73083

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/Scout_Janomin.lua#L3) Shar, Vahl, Official, Seal, Khati, Sha, business, pleasure, waiting, assist, person · standing |
| event\_trade · 9 | Official Seal of the Khati Sha #9031 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/Scout_Janomin.lua#L10) fondness, climate, comfort, release, resides · variable • spawn2 #The\_Icebound\_Spirit · 73107, 0, 0, -135, 973, -105, 0 • unique\_spawn #Scout\_Janomin · 73005, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02828

**The Icebound Spirit** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/%23The_Icebound_Spirit.lua)

NPC candidates 73107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roar", 1000 |
| event\_timer · 6 | e.timer == "roar" | [L9 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/%23The_Icebound_Spirit.lua#L9) creature, growls, within, large, deep • stop\_timer "roar" • set\_timer "depop", 1800000 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_death\_complete · - | — | unique\_spawn Zehkes\_the\_Great\_Storm · 73007, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T02831

**Zehkes the Great Storm** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/permafrost/Zehkes_the_Great_Storm.lua)

NPC candidates 73007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 20000 |
| event\_timer · 6 | e.timer == "depop" | depop |

