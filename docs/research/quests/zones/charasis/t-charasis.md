# The Howling Stones · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Swirling Bone Mass](#t00462) · [An Iksar Apparition](#t00463) · [Gandan Tailfist](#t00464) · [the spirit of Rile](#t00467) · [Vauris Sathir](#t00465) · [Venril Sathir](#t00461) · [Venril Sathir](#t00466)

## T00462

**A Swirling Bone Mass** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/A_Swirling_Bone_Mass.lua)

NPC candidates 105018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 150000 |
| event\_timer · 6 | e.timer == "depop" | unique\_spawn Venril\_Sathir · 105021, 0, 0, -5, -670, 8, 64 • unique\_spawn Rile\_Sathir · 105004, 0, 0, 5, -670, 8, 192 • depop |

## T00463

**An Iksar Apparition** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/An_Iksar_Apparition.lua)

NPC candidates 105112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Iksar Relics #30994 | unique\_spawn Vauris\_Sathir · 105007, 82, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn an\_Arisen\_Disciple · 105186, 0, 0, -13, -658, 8, 100 • unique\_spawn an\_Arisen\_Priest · 105183, 0, 0, 13, -658, 8, 160 • unique\_spawn an\_Arisen\_Necromancer · 105184, 0, 0, 13, -690, 8, 228 • unique\_spawn an\_Arisen\_Acolyte · 105185, 0, 0, -13, -690, 8, 34 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00464

**Gandan Tailfist** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/Gandan_Tailfist.lua)

NPC candidates 105154

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/Gandan_Tailfist.lua#L5) Cazic, Thule, Shackle, Tynnonium, smelling, another, rotting, places, search · request • SummonCursorItem Flayed Skin Tome #18899 |
| event\_trade · 12 | Shackle of Tynnonium #4199 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/Gandan_Tailfist.lua#L13) Cazic, Thule, ugnnnnnhnnn, completely, audience, lifeless, searched · directions • QuestReward Satchel of Flayed Skin #17364 + Shackle of Tynnonium #4199 · exp 20000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00467

**the spirit of Rile** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/the_spirit_of_Rile.lua)

NPC candidates 105187

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | The Skull of Rile #30995 + SkyIron Cudgel of the Arisen #5148 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/the_spirit_of_Rile.lua#L7) Abani, Faintly, Cudgel, incantations, unfamiliar, disappear, ethereal, rightful · variable • QuestReward Skyiron Cudgel of the Ancients #5149 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00465

**Vauris Sathir** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/Vauris_Sathir.lua)

NPC candidates 105007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 4 | unique\_spawn A\_Swirling\_Bone\_Mass · 105018, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00461

**Venril Sathir** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/%23Venril_Sathir.lua)

NPC candidates 102021, 105182

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn the\_spirit\_of\_Rile · 105187, 0, 0, 0, -673, 8, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00466

**Venril Sathir** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/Venril_Sathir.lua)

NPC candidates 105021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "combat", 20000 |
| event\_timer · 14 | counting == 3 | unique\_spawn #Venril\_Sathir · 105182, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #an\_Arisen\_Disciple · 105022, 0, 0, -13, -658, 8, 100 • unique\_spawn #an\_Arisen\_Priest · 105023, 0, 0, 13, -658, 8, 160 • unique\_spawn #an\_Arisen\_Necromancer · 105024, 0, 0, 13, -690, 8, 228 • unique\_spawn #an\_Arisen\_Acolyte · 105025, 0, 0, -13, -690, 8, 34 • depop 105004 • depop 105186 • depop 105183 • depop 105184 • depop 105185 • depop |

