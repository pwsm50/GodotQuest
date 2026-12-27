# Everfrost Peaks · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Arnis McLish](#t00888) · [Bryndin McMill](#t00889) · [Eichvul](#t00890) · [goblin lackey](#t00900) · [Iceberg](#t00891) · [Karg IceBear](#t00892) · [Lich of Miragul](#t00893) · [Megan OReilly](#t00894) · [Snowflake](#t00895) · [Sulgar](#t00896) · [tainted wooly mammoth](#t00901) · [Talin ODonal](#t00897) · [Trankia](#t00898) · [Tundra Jack](#t00899)

## T00888

**Arnis McLish** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Arnis_McLish.lua)

NPC candidates 30060

**Inputs** · hail / megan

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Arnis_McLish.lua#L3) believe, running, cold, keep, warm |
| event\_say · 4>5 | e.message:findi("megan") → player:GetFaction(NPC) \< 5 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Arnis_McLish.lua#L6) Snowflake, Halas, somewhere, plains, heard, hear, lost |
| event\_say · 4>7 | e.message:findi("megan") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Arnis_McLish.lua#L8) \[gnoll bounty\] · Wolves, North, Lysbith, inquire, bounty, gnoll, speak, trust · directions, standing |
| event\_say · 4>9 | e.message:findi("megan") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Arnis_McLish.lua#L10) Run, Wolves, North, presence, tolerate · directions |
| event\_trade · 18 | player:GetFaction(NPC) \< 5 and One Half of Elixir #13243 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Arnis_McLish.lua#L19) \[Megan\] · Mmmm, Megan, Reilly, o'reilly, stranger, warmer, feel · directions, gratitude • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Steel Warriors #311 1 • QuestReward One Quarter of Elixir #13244 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00889

**Bryndin McMill** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Bryndin_McMill.lua)

NPC candidates 30059

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Bryndin_McMill.lua#L3) c-c-campfire, c-cold, h-hai, light, h-ha · greeting |
| event\_trade · 10 | player:GetFaction(NPC) \< 5 and One Quarter of Elixir #13242 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Bryndin_McMill.lua#L11) Ahhh, Arnis, Last, Blackburrow, elixir, headed, mclish, thanks, toward · request, gratitude • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Steel Warriors #311 1 • QuestReward One Half of Elixir #13243 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00890

**Eichvul** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Eichvul.lua)

NPC candidates 30064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | unique\_spawn goblin\_lackey · 30004, 0, 0, -6302, 2842, -53, 92 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00900

**goblin lackey** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/goblin_lackey.lua)

NPC candidates 30004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |

## T00891

**Iceberg** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Iceberg.lua)

NPC candidates 30062

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Iceberg.lua#L3) Rrrroarrrrr |
| event\_spawn · - | — | set\_timer "follow", 1000 |
| event\_timer · 12>15 | e.timer == "follow" → mobtypeID | follow follow\_mob • stop\_timer "follow" |
| event\_combat · 24 | e.joined == true | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Iceberg.lua#L25) Grrroarrr • signal Tundra\_Jack · 30061, 1 |
| event\_combat · 27 | otherwise | signal Tundra\_Jack · 30061, 3 |
| event\_trade · 35 | Lion Delight #12221 | [L36 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Iceberg.lua#L36) Iceberg, happiness, delight, collar, growls, sweaty • signal Tundra\_Jack · 30061, 2 • Faction Wolves of the North #320 2 • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Steel Warriors #311 1 • QuestReward Sweaty Shirt #12226 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00892

**Karg IceBear** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Karg_IceBear.lua)

NPC candidates 30100

**Inputs** · hail / yes / pelt / werewolf / skin / claw

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Karg_IceBear.lua#L3) Karg, Clan, Icebear, Everfrost, Peaks, traveller, hunter, bears, polar, lone · greeting, question |
| event\_say · 4 | e.message:findi("yes") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Karg_IceBear.lua#L5) \[pelts\] · furnish, weather, cloaks, bears, pelts · hunt |
| event\_say · 6 | e.message:findi("pelt") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Karg_IceBear.lua#L7) 5, platinum, furnish, cloaks, measly, pieces · trade, question |
| event\_say · 8 | e.message:findi("werewolf") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Karg_IceBear.lua#L9) \[skin / claws\] · Werewolf, collected, claws, slain, years, seen · question |
| event\_say · 10 | e.message:findi("skin") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Karg_IceBear.lua#L11) Amazing, 100, platinum, werewolf, managed, procure, hearty · trade, standing, question |
| event\_say · 12 | e.message:findi("claw") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Karg_IceBear.lua#L13) 75, excellent, gauntlets, platinum, werewolf, craft · request, trade, question |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Karg_IceBear.lua#L19) rest · question |
| event\_trade · 21 | Polar Bear Skin #13761 + platinum 5 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Karg_IceBear.lua#L22) Farewell, conditions, coldest, friend, cloak, polar • QuestReward Polar Bear Cloak #2912 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Werewolf Pelt #13714 + platinum 100 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Karg_IceBear.lua#L25) Farewell, werewolves, journeys, crafted, friend, items • QuestReward Werewolf Skin Cloak #2401 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · 28 | Werewolf Claws #13715 + platinum 75 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Karg_IceBear.lua#L29) Farewell, werewolves, journeys, crafted, friend, items • QuestReward Lupine Claw Gauntlets #2402 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00893

**Lich of Miragul** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Lich_of_Miragul.lua)

NPC candidates 30093

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Lich_of_Miragul.lua#L3) Areeeeewwwww |
| event\_trade · 10 | Miragul's Phylactery #19072 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Lich_of_Miragul.lua#L11) Ahhh, vanishes, whispers, finally • spawn2 Miragul · 30094, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00894

**Megan OReilly** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Megan_OReilly.lua)

NPC candidates 30097

**Inputs** · hail / ivan's remains / dive for the remains

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Megan_OReilly.lua#L3) Brrrr, j-joined, w-wolves, n-north, c-cold, sooo · directions |
| event\_say · 4>5 | e.message:findi("ivan's remains") → player:GetFaction(NPC) \< 5 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Megan_OReilly.lua#L6) \[dive for the remains\] · Halas, returning, scattered, freezing, retrieve, remains · question |
| event\_say · 4>7 | e.message:findi("ivan's remains") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Megan_OReilly.lua#L8) \[gnoll bounty\] · Wolves, North, Lysbith, inquire, bounty, gnoll, speak, trust · directions, standing |
| event\_say · 4>9 | e.message:findi("ivan's remains") → player:GetFaction(NPC) \> 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Megan_OReilly.lua#L10) Run, Wolves, North, presence, tolerate · directions |
| event\_say · 12>13 | e.message:findi("dive for the remains") → player:GetFaction(NPC) \< 5 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Megan_OReilly.lua#L14) Tribunal, Fill, Renth, combine, surface, pieces, return, within · request, gratitude · variable • SummonCursorItem Empty Box #17945 |
| event\_say · 12>16 | e.message:findi("dive for the remains") → player:GetFaction(NPC) == 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Megan_OReilly.lua#L17) \[gnoll bounty\] · Wolves, North, Lysbith, inquire, bounty, gnoll, speak, trust · directions, standing |
| event\_say · 12>18 | e.message:findi("dive for the remains") → player:GetFaction(NPC) \> 5 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Megan_OReilly.lua#L19) Run, Wolves, North, presence, tolerate · directions |
| event\_trade · 27 | player:GetFaction(NPC) \< 5 and One Quarter of Elixir #13244 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Megan_OReilly.lua#L28) Sorry, Dargon, bottle, refill, did't, empty, hope · gratitude • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Steel Warriors #311 1 • QuestReward Empty Bottle of Elixir #13245 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00895

**Snowflake** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Snowflake.lua)

NPC candidates 30049

**Inputs** · hail / megan

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Snowflake.lua#L3) Grrrrrr |
| event\_say · 4>5 | e.message:findi("megan") → player:GetFaction(NPC) \< 5 and NPC.X == -1160 and NPC.Y == 2022 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Snowflake.lua#L6) Ruff, Woof • start 195 |
| event\_say · 4>8 | e.message:findi("megan") → player:GetFaction(NPC) == 5 | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Snowflake.lua#L9) Wolves, North, apparently, responds, follows · directions |
| event\_say · 4>10 | e.message:findi("megan") → otherwise | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Snowflake.lua#L11) Wolves, North, growls, enemy, sense · directions |

## T00896

**Sulgar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Sulgar.lua)

NPC candidates 30065

**Inputs** · hail / runes / case / wheel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Sulgar.lua#L3) \[wheel of Tarton / runes\] · Tarton, searching, powerful, provide, assist, create · greeting |
| event\_say · 4 | e.message:findi("runes") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Sulgar.lua#L5) Rune, Frost, Astral, Staff, Wheel, Star, Eyes, destruction, combined, exchange, powerful, heavens · request |
| event\_say · 6 | e.message:findi("case") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Sulgar.lua#L7) reassemble, combine, consume, infused, quickly • SummonCursorItem A glowing chest #17510 |
| event\_say · 9 | e.message:findi("wheel") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Sulgar.lua#L10) \[case\] · reassembled, whereabouts, throughout, scattered, several · request • SummonCursorItem Tome of the Wheel #18031 |
| event\_trade · 18 | Staff of the Wheel #14360 + Star of Eyes #14361 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Sulgar.lua#L19) Wonderful, Wheel, promised, brought, reward · gratitude • QuestReward Rune of the Astral #11881 + Rune of Frost #11880 · exp 100000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00901

**tainted wooly mammoth** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/tainted_wooly_mammoth.lua)

NPC candidates 30002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_wooly\_mammoth · 30090, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T00897

**Talin ODonal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Talin_ODonal.lua)

NPC candidates 30108

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Talin_ODonal.lua#L3) Brrrrrr, Grr, Grreetings, freezing |
| event\_trade · 10 | player:GetFaction(NPC) \< 5 and Full Bottle of Elixir #13241 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Talin_ODonal.lua#L11) Mmmm, Bryndin, hanging, guards, mcmill, warmer, feel · directions, gratitude • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Steel Warriors #311 1 • QuestReward One Quarter of Elixir #13242 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00898

**Trankia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Trankia.lua)

NPC candidates 30068

**Inputs** · hail / avenge.\* brother

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Trankia.lua#L5) Hmmph |
| event\_say · 6 | e.message:findi("avenge.\* brother") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Trankia.lua#L7) Caverns, Guk, Somewhere, Karg, Martar, adventured, dastardly, betrayed, brothers, brother · request, directions |
| event\_trade · 15 | Shadowed Ball #10528 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Trankia.lua#L16) \[avenge / brother\] · Vilissia, Tishan's, Kilt, others--you, another, brother, attain, avenge · hunt • QuestReward A tattered note #18797 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 18 | A Barbarian Head #10556 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Trankia.lua#L19) Wulfthan, Martar, Warthread, Kilt, Tishan's, reminder, icebear, service, trusted, become · request, hunt · variable • QuestReward A tattered note #18798 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 21 | Warthread Kilt #1347 + A tattered note #18797 + A tattered note #18798 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Trankia.lua#L22) Wulfthan, services, avenged, reward, done, kilt · request, gratitude · variable • QuestReward Tishan's Kilt #2365 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00899

**Tundra Jack** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua)

NPC candidates 30061

**Inputs** · hail / iceberg / permafrost / sweaty shirt / favorite meal / lion delight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua#L7) \[Iceberg\] · You're, Tundra, Jack, Trained, Kaladim, Iceberg, prospector, frostbite, searchin', fortune, supreme · question |
| event\_say · 8 | e.message:findi("iceberg") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua#L9) \[Permafrost\] · Iceberg, Halas, Permafrost, terrorized, watches, giants, stroll, beast |
| event\_say · 10 | e.message:findi("permafrost") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua#L11) Everfrost, Peaks, somewhere, entrance, swinging, already, inside |
| event\_say · 12 | e.message:findi("sweaty shirt") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua#L13) \[favorite meal\] · Looking, Iceberg's, Iceberg, favorite, blasted, washing, wrapped, collar · question |
| event\_say · 14 | e.message:findi("favorite meal") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua#L15) \[Lion Delight\] · Iceberg, Lion, Delight, favorite, goblins, prefers, eating, habits |
| event\_say · 16 | e.message:findi("lion delight") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua#L17) Lion, Delight, Teria, Danos, Halas, o'danos, usually |
| event\_signal · 22 | e.signal == 1 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua#L23) Iceberg |
| event\_signal · 22>26 | e.signal == 1 → mobtypeID | follow follow\_mob • stop\_timer "follow" |
| event\_signal · 31 | e.signal == 2 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua#L32) Looks, Iceberg, Either, tasting, likes, he's |
| event\_waypoint\_arrive · 39 | e.wp == 14 or e.wp == 45 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua#L40) Iceberg, Time, little, mining |
| event\_waypoint\_arrive · 41 | e.wp == 16 or e.wp == 17 or e.wp == 18 or e.wp == 47 or e.wp == 48 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua#L42) Silver, Gold · trade |
| event\_waypoint\_arrive · 43 | e.wp == 19 or e.wp == 49 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/everfrost/Tundra_Jack.lua#L44) Nothin, nothin' |

