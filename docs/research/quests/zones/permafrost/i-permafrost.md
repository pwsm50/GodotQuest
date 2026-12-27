# Permafrost Caverns · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Lady Vox](#i04470) · [player](#i04473) · [Scout Janomin](#i04471) · [The Icebound Spirit](#i04472)

## I04470

**Lady Vox** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/permafrost/Lady_Vox.lua)

NPC candidates 73057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reset\_encounter · - | — | SetHP NPC.MaxHP |
| reset\_encounter · - | — | MoveTo spawn\_x, spawn\_y, spawn\_z, spawn\_h, true |
| reset\_encounter · - | — | stop\_timer "leash" |
| reset\_encounter · - | — | set\_next\_hp\_event 96 |
| event\_spawn · - | — | set\_proximity spawn\_x - range\_x, spawn\_x + range\_x, spawn\_y - range\_y, spawn\_y + range\_x |
| event\_spawn · - | — | set\_next\_hp\_event 96 |
| event\_hp · - | — | stop\_timer "leash" |
| event\_hp · - | — | event\_aggro event\_aggro e |
| event\_hp · - | — | set\_next\_hp\_event math.max(1, math.floor(NPC.HPRatio) - 9) |
| event\_aggro · - | — | set\_timer "leash", 1000 |
| event\_timer · 42 | NPC.X \< -431 or NPC.X \> -85 or NPC.Y \< 770 or NPC.Y \> 1090 or NPC.Z \< -50 | reset\_encounter reset\_encounter e |

## I04473

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/permafrost/player.lua)

Empty file. No dialogue inferred.

## I04471

**Scout Janomin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/permafrost/Scout_Janomin.lua)

NPC candidates 73083

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/permafrost/Scout_Janomin.lua#L9) fondness, climate, comfort, release, resides · variable |
| event\_trade · 15 | Official Seal of the Khati Sha #9031 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/permafrost/Scout_Janomin.lua#L16) Shar, Vahl, relatively, residence, chambers, fortune, journey · request, directions • [L17 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/permafrost/Scout_Janomin.lua#L17) creature, growls, within, large, deep • unique\_spawn The\_Icebound\_Spirit · 73107, 0, 0, -275, 700, -38, 0 • SummonItem Official Seal of the Khati Sha #9031 |
| event\_trade · 20 | Totem of the Ice Bear #9036 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/permafrost/Scout_Janomin.lua#L21) Perfect, Elders, Shar, Vahl, exploration, sending, wrapped, choice, during · request, gratitude · variable • SummonItem Wrapped Ice Bear Totem #9037 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04472

**The Icebound Spirit** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/permafrost/The_Icebound_Spirit.lua)

NPC candidates 73107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/permafrost/The_Icebound_Spirit.lua#L7) Zehkes, Storm, appears, strange, bear's, begins, ground · standing |

