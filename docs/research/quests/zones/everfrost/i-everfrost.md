# Everfrost Peaks · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Adakos Dreidel Master](#i01674) · [Arnis McLish](#i01675) · [Bryndin McMill](#i01676) · [Granin O'Gill](#i01677) · [Iceberg](#i01678) · [Karg IceBear](#i01679) · [Kimber Whitefoot](#i01673) · [Kimber Whitefoot](#i01680) · [Kizpi Taelwx](#i01681) · [Lich of Miragul](#i01682) · [Mathii Fauris](#i01683) · [Megan OReilly](#i01684) · [player](#i01695) · [Qileour Bahiael](#i01685) · [Rombus](#i01686) · [Snowflake](#i01687) · [Soulbinder Garnog](#i01688) · [Sulgar](#i01689) · [tainted wooly mammoth](#i01696) · [Talin O-Donal](#i01690) · [Teria Grinntli](#i01691) · [Trankia](#i01692) · [Trelsa McKindle](#i01693) · [Tundra Jack](#i01694)

## I01674

**Adakos Dreidel Master** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Adakos_Dreidel_Master.lua)

NPC candidates 3045900

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Adakos_Dreidel_Master.lua#L5) Click, Coin, Pot, 10, 1, 000, platinum, table's, buy-in, friend, tables · trade |
| event\_say · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Adakos_Dreidel_Master.lua#L6) Two, everyone, dreidel, seconds, longer, twenty |
| event\_say · - | — | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Adakos_Dreidel_Master.lua#L7) Nun, Gimel, Hei, Shin, Had, Click, Coin, Pot, including, another, passes, coins, costs · trade, question |

## I01675

**Arnis McLish** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Arnis_McLish.lua)

**Inputs** · hail / megan

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Arnis_McLish.lua#L7) believe, running, cold, keep, warm |
| event\_say · 8>9 | e.message:findi("megan") → player:GetFaction(NPC) \< 5 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Arnis_McLish.lua#L10) Snowflake, Halas, somewhere, plains, heard, hear, lost |
| event\_say · 8>11 | e.message:findi("megan") → player:GetFaction(NPC) == 5 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Arnis_McLish.lua#L12) \[gnoll bounty\] · Wolves, North, Lysbith, inquire, bounty, gnoll, speak, trust · directions, standing |
| event\_say · 8>13 | e.message:findi("megan") → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Arnis_McLish.lua#L14) Run, Wolves, North, presence, tolerate · directions |
| event\_trade · 22 | One Half of Elixir #13243 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Arnis_McLish.lua#L23) \[Megan\] · Mmmm, Megan, Reilly, o'reilly, stranger, warmer, feel · directions, gratitude • SummonItem One Quarter of Elixir #13244 • Faction Merchants of Halas #328 1 • Faction Shamen of Justice #327 1 • Faction Steel Warriors #311 1 • Faction Wolves of the North #320 1 • AddEXP 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01676

**Bryndin McMill** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Bryndin_McMill.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Bryndin_McMill.lua#L7) c-c-campfire, c-cold, h-hai, light, h-ha · greeting |
| event\_trade · 14 | One Quarter of Elixir #13242 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Bryndin_McMill.lua#L15) Ahhh, Arnis, Last, Blackburrow, elixir, headed, mclish, thanks, toward · request, gratitude • SummonItem One Half of Elixir #13243 • Faction Merchants of Halas #328 1 • Faction Shamen of Justice #327 1 • Faction Steel Warriors #311 1 • Faction Wolves of the North #320 1 • AddEXP 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01677

**Granin O'Gill** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Granin_O'Gill.lua)

NPC candidates 30103

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Granin_O'Gill.lua#L8) Brrr, provisions, wasteland, another, rations, chance · question |
| event\_aggro · - | — | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Granin_O'Gill.lua#L13) Tribunal, smite |
| event\_trade · 18 | Iron Ration #13005 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Granin_O'Gill.lua#L19) Tribunal, person's, strength, wounds, bind · request • CastSpell 200, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01678

**Iceberg** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Iceberg.lua)

NPC candidates 30062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "follow", 5000 |
| event\_timer · 9>11 | e.timer == "follow" → leader.valid | follow leader, 10 • stop\_timer "follow" |
| event\_combat · 19 | e.joined | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Iceberg.lua#L20) Grrroarrr • signal Tundra\_Jack · 30061, 1 |
| event\_combat · 22 | otherwise | signal Tundra\_Jack · 30061, 3 |
| event\_trade · 30 | Lion Delight #12221 | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Iceberg.lua#L31) Iceberg, happiness, delight, collar, growls, sweaty • signal Tundra\_Jack · 30061, 2 • SummonItem Sweaty Shirt #12226 • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 5 • Faction Merchants of Halas #328 5 • Faction Steel Warriors #311 5 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01679

**Karg IceBear** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Karg_IceBear.lua)

NPC candidates 30100

**Inputs** · hail / yes / pel / werewolf / skin / claw

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · - | — | depop\_with\_timer |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Karg_IceBear.lua#L15) Karg, Clan, Icebear, Everfrost, Peaks, traveller, hunter, bears, polar, lone · greeting, question |
| event\_say · 16 | e.message:findi("yes") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Karg_IceBear.lua#L17) \[pelts\] · furnish, weather, cloaks, bears, pelts · hunt |
| event\_say · 18 | e.message:findi("pel") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Karg_IceBear.lua#L19) 5, platinum, furnish, cloaks, measly, pieces · trade, question |
| event\_say · 20 | e.message:findi("werewolf") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Karg_IceBear.lua#L21) \[skin / claws\] · Werewolf, collected, claws, slain, years, seen · question |
| event\_say · 22 | e.message:findi("skin") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Karg_IceBear.lua#L23) Amazing, 100, platinum, werewolf, managed, procure, hearty · trade, standing, question |
| event\_say · 24 | e.message:findi("claw") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Karg_IceBear.lua#L25) 75, excellent, gauntlets, platinum, werewolf, craft · request, trade, question |
| event\_trade · 32 | Polar Bear Skin #13761 + platinum 5 | SummonItem Polar Bear Cloak #2912 • depop\_with\_timer |
| event\_trade · 36 | Werewolf Pelt #13714 + platinum 100 | SummonItem Werewolf Skin Cloak #2401 • AddEXP 1000 • depop\_with\_timer |
| event\_trade · 41 | Werewolf Claws #13715 + platinum 75 | SummonItem Lupine Claw Gauntlets #2402 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01673

**Kimber Whitefoot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/%2523Kimber_Whitefoot.lua)

NPC candidates 30105

**Inputs** · hail \| warrior\_epic \| 4

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") and qglobals\["warrior\_epic"\] ~= nil and qglobals\["warrior\_epic"\] \>= "4" | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/%2523Kimber_Whitefoot.lua#L8) Quite, Scary, interesting, important, substance, anything, presence · question • SummonItem ? #60306 |
| event\_trade · 16 | qglobals\["warrior\_epic"\] ~= nil and qglobals\["warrior\_epic"\] \>= "3" and ? #60305 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/%2523Kimber_Whitefoot.lua#L17) Permafrost, mountain, evening, examine, frozen, i'll • depop\_with\_timer |
| event\_trade · 16>18 | qglobals\["warrior\_epic"\] ~= nil and qglobals\["warrior\_epic"\] \>= "3" and ? #60305 → qglobals\["warrior\_epic"\] \< "4" | set\_global "warrior\_epic", "4", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 27 | e.wp == 9 | depop\_with\_timer |

## I01680

**Kimber Whitefoot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Kimber_Whitefoot.lua)

NPC candidates 30104

**Inputs** · hail \| warrior\_epic \| 4

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") and qglobals\["warrior\_epic"\] ~= nil and qglobals\["warrior\_epic"\] \>= "4" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Kimber_Whitefoot.lua#L7) Quite, Scary, interesting, important, substance, anything, presence · question • SummonItem ? #60306 |
| event\_trade · 15 | qglobals\["warrior\_epic"\] ~= nil and qglobals\["warrior\_epic"\] \>= "3" and ? #60305 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Kimber_Whitefoot.lua#L16) Permafrost, mountain, evening, examine, frozen, i'll • depop\_with\_timer |
| event\_trade · 15>17 | qglobals\["warrior\_epic"\] ~= nil and qglobals\["warrior\_epic"\] \>= "3" and ? #60305 → qglobals\["warrior\_epic"\] \< "4" | set\_global "warrior\_epic", "4", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 26 | e.wp == 9 | depop\_with\_timer |

## I01681

**Kizpi Taelwx** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Kizpi_Taelwx.lua)

Empty file. No dialogue inferred.

## I01682

**Lich of Miragul** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Lich_of_Miragul.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Lich_of_Miragul.lua#L4) Areeeeewwwww |
| event\_trade · 11 | Miragul's Phylactery #19072 | spawn2 Miragul · 30094, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01683

**Mathii Fauris** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Mathii_Fauris.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Mathii_Fauris.lua#L2) Miragul's, Menagerie, Spider, Den |

## I01684

**Megan OReilly** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Megan_OReilly.lua)

NPC candidates 30097

**Inputs** · hail / ivan's remains / dive for the remains

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Megan_OReilly.lua#L8) Brrrr, j-joined, w-wolves, n-north, c-cold, sooo · directions |
| event\_say · 9 | e.message:findi("ivan's remains") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Megan_OReilly.lua#L10) \[dive for the remains\] · Halas, returning, scattered, freezing, retrieve, remains · question |
| event\_say · 11 | e.message:findi("dive for the remains") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Megan_OReilly.lua#L12) Tribunal, Fill, Renth, combine, surface, pieces, return, within · request, gratitude · variable • SummonItem Empty Box #17945 |
| event\_trade · 20 | One Quarter of Elixir #13244 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Megan_OReilly.lua#L21) Sorry, Dargon, bottle, refill, did't, empty, hope · gratitude • SummonItem Empty Bottle of Elixir #13245 • Faction Merchants of Halas #328 1 • Faction Shamen of Justice #327 1 • Faction Steel Warriors #311 1 • Faction Wolves of the North #320 1 • AddEXP 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01695

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/player.lua)

See the source for control flow or shared behavior.

## I01685

**Qileour Bahiael** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Qileour_Bahiael.lua)

**Inputs** · hail / problem / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Qileour_Bahiael.lua#L2) Miragul's, Menagerie, Frozen, Nightmare |
| event\_say · 10 | e.message:findi("hail") | [L11 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Qileour_Bahiael.lua#L11) \[problem\] · Qileour, Bahiael, However, pleasantries, building, oddities, strategy, friends · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Qileour_Bahiael.lua#L11) problem |
| event\_say · 12 | e.message:findi("problem") | [L13 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Qileour_Bahiael.lua#L13) \[interested\] · Qileour, Bahiael, Wayfarers, Miragul's, Menagerie, Frozen, Nightmare, experienced, exterminate, pandemonium, interested, dangerous · request, question · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Qileour_Bahiael.lua#L13) interested |
| event\_say · 14 | e.message:findi("interested") | [L15 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Qileour_Bahiael.lua#L15) Qileour, Bahiael, Miragul's, Frozen, Nightmare, oddities, members, nothing, strange, always |

## I01686

**Rombus** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Rombus.lua)

NPC candidates 30092

**Inputs** · hail / other pieces of this broken sword / Would you like the piece / four runes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9>10 | qglobals\["pre\_pal"\] == "2" → (e.message:findi("hail")) and player:HasItem(69903) and player:HasItem(69904) and player:HasItem(69905) | [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Rombus.lua#L11) broken, pieces, sword |
| event\_say · 9>12 | qglobals\["pre\_pal"\] == "2" → e.message:findi("other pieces of this broken sword") | [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Rombus.lua#L13) piece |
| event\_say · 9>14 | qglobals\["pre\_pal"\] == "2" → e.message:findi("Would you like the piece") | [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Rombus.lua#L15) runes, four |
| event\_say · 9>18 | qglobals\["pre\_pal"\] == "2" → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Rombus.lua#L19) spell, work |
| event\_timer · 25 | e.timer == "spell" | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Rombus.lua#L27) begins, spell, cast • [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Rombus.lua#L28) collapses, gate • stop\_timer "spell" • set\_timer "spell2", 1000 |
| event\_timer · 30 | e.timer == "spell2" | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Rombus.lua#L32) Argh, Stupid, Spell • [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Rombus.lua#L33) begins, spell, cast, gate • [L34 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Rombus.lua#L34) begins, spell, cast • [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Rombus.lua#L35) Gates • stop\_timer "spell2" • depop\_with\_timer |
| event\_trade · 44 | qglobals\["pre\_pal"\] == "2" and ? #69909 + ? #69908 + ? #69907 + ? #69910 | SummonItem ? #69906 • set\_global "pre\_pal", "3", 5, "F" • set\_timer "spell", 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01687

**Snowflake** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Snowflake.lua)

**Inputs** · hail / megan

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Snowflake.lua#L3) Grrrrrr |
| event\_say · 4>5 | e.message:findi("megan") → player:GetFaction(NPC) \< 5 and NPC.X == -1161 and NPC.Y == 2022 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Snowflake.lua#L6) Ruff, woof • start 195 |
| event\_say · 4>8 | e.message:findi("megan") → player:GetFaction(NPC) == 5 | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Snowflake.lua#L9) Wolves, North, apparently, responds, follows · directions |
| event\_say · 4>10 | e.message:findi("megan") → otherwise | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Snowflake.lua#L11) Wolves, North, growls, enemy, sense · directions |

## I01688

**Soulbinder Garnog** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Soulbinder_Garnog.lua)

See the source for control flow or shared behavior.

## I01689

**Sulgar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Sulgar.lua)

**Inputs** · hail / runes \| reward / case / wheel \| interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Sulgar.lua#L4) \[wheel of Tarton / runes\] · Tarton, searching, powerful, provide, assist, create · greeting |
| event\_say · 5 | e.message:findi("runes") or e.message:findi("reward") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Sulgar.lua#L6) Rune, Frost, Astral, Staff, Wheel, Star, Eyes, destruction, combined, exchange, powerful, heavens · request |
| event\_say · 7 | e.message:findi("case") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Sulgar.lua#L8) reassemble, combine, consume, infused, quickly • SummonItem Glowing Chest #17510 |
| event\_say · 10 | e.message:findi("wheel") or e.message:findi("interested") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Sulgar.lua#L11) \[case\] · reassembled, whereabouts, throughout, scattered, several · request • SummonItem Tome of the Wheel #18031 |
| event\_trade · 19 | Staff of the Wheel #14360 + Star of Eyes #14361 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Sulgar.lua#L20) Wonderful, Wheel, promised, brought, reward · gratitude • SummonItem Rune of Frost #11880 • SummonItem Rune of the Astral #11881 • AddEXP 100000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01696

**tainted wooly mammoth** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/tainted_wooly_mammoth.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_wooly\_mammoth · 30090, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I01690

**Talin O-Donal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Talin_O-Donal.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Talin_O-Donal.lua#L7) Brrrrrr, Grr, Grreetings, freezing |
| event\_trade · 14 | Full Bottle of Elixir #13241 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Talin_O-Donal.lua#L15) Mmmm, Bryndin, hanging, guards, mcmill, warmer, feel · directions, gratitude • SummonItem One Quarter of Elixir #13242 • Faction Merchants of Halas #328 1 • Faction Shamen of Justice #327 1 • Faction Steel Warriors #311 1 • Faction Wolves of the North #320 1 • AddEXP 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01691

**Teria Grinntli** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Teria_Grinntli.lua)

Empty file. No dialogue inferred.

## I01692

**Trankia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Trankia.lua)

**Inputs** · hail / avenge your brother \| avenge my brother

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Trankia.lua#L7) Hmmph |
| event\_say · 8 | e.message:findi("avenge your brother") or e.message:findi("avenge my brother") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Trankia.lua#L9) Caverns, Guk, Somewhere, Karg, Martar, adventured, dastardly, betrayed, brothers, brother · request, directions |
| event\_trade · 16 | Shadowed Ball #10528 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Trankia.lua#L17) \[avenge my brother\] · Vilissia, Tishan's, Kilt, others--you, another, brother, attain, avenge · hunt • SummonItem Tattered Note #18797 • AddEXP 500 |
| event\_trade · 21 | Barbarian Head #10556 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Trankia.lua#L22) Wulfthan, Martar, Warthread, Kilt, Tishan's, reminder, icebear, service, trusted, become · request, hunt · variable • SummonItem Tattered Note #18798 • AddEXP 500 |
| event\_trade · 26 | Warthread Kilt #1347 + Tattered Note #18797 + Tattered Note #18798 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Trankia.lua#L27) Wulfthan, services, avenged, reward, done, kilt · request, gratitude · variable • SummonItem Tishan's Kilt #2365 • AddEXP 1500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01693

**Trelsa McKindle** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Trelsa_McKindle.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Trelsa_McKindle.lua#L2) Miragul's, Menagerie, Folly, Ambition |

## I01694

**Tundra Jack** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua)

**Inputs** · hail / iceberg / permafrost / sweaty shirt / favorite meal / lion delight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L7) \[Iceberg\] · You're, Tundra, Jack, Trained, Kaladim, Iceberg, prospector, frostbite, searchin', fortune, supreme · question |
| event\_say · 8 | e.message:findi("iceberg") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L9) \[Permafrost\] · Iceberg, Halas, Permafrost, terrorized, watches, giants, stroll, beast |
| event\_say · 10 | e.message:findi("permafrost") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L11) Everfrost, Peaks, somewhere, entrance, swinging, already, inside |
| event\_say · 12 | e.message:findi("sweaty shirt") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L13) \[favorite meal\] · Looking, Iceberg's, Iceberg, favorite, blasted, washing, wrapped, collar · question |
| event\_say · 14 | e.message:findi("favorite meal") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L15) \[Lion Delight\] · Iceberg, Lion, Delight, favorite, goblins, prefers, eating, habits |
| event\_say · 16 | e.message:findi("lion delight") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L17) Lion, Delight, Teria, Danos, Halas, o'danos, usually |
| event\_combat · 22>23 | math.random(5) == 1 → e.joined | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L24) dwarves, mining, taught, picks, show |
| event\_combat · 22>25 | math.random(5) == 1 → otherwise | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L26) Fer, Halas, Wolves, North, victory · directions |
| event\_signal · 32 | e.signal == 1 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L33) Iceberg • follow follow\_mob • stop\_timer "follow" |
| event\_signal · 38 | e.signal == 2 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L39) Looks, Iceberg, Either, tasting, likes, he's |
| event\_waypoint\_arrive · 46 | e.wp == 14 or e.wp == 45 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L47) Iceberg, Time, little, mining |
| event\_waypoint\_arrive · 48 | e.wp == 16 or e.wp == 17 or e.wp == 18 or e.wp == 47 or e.wp == 48 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L49) Silver, Gold · trade |
| event\_waypoint\_arrive · 50 | e.wp == 19 or e.wp == 49 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/everfrost/Tundra_Jack.lua#L51) Nothin, nothin' |

