# Mines of Droga · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a goblin traitor](#t00641) · [an angry goblin](#t00642) · [an enslaved iksar](#t00643) · [an Iksar slave](#t00637) · [an Iksar slave](#t00638) · [Jeren Manri](#t00639) · [Warlord Skargus](#t00640)

## T00641

**a goblin traitor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/a_goblin_traitor.lua)

NPC candidates 81117

**Inputs** · hail / plan / evidence

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | player:GetFaction(NPC) \< 3 → e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/a_goblin_traitor.lua#L8) Serve, Sarnak, Humm, believe, token, ring, send, show · question |
| event\_say · 6>9 | player:GetFaction(NPC) \< 3 → e.message:findi("plan") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/a_goblin_traitor.lua#L10) \[evidence\] · Alrighty, Skargus, Gragbar, treachery, evidence, position, rankin', trouble · hunt |
| event\_say · 6>11 | player:GetFaction(NPC) \< 3 → e.message:findi("evidence") and player:HasItem(5728) | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/a_goblin_traitor.lua#L12) Gragbar, Iksar, Cabilis, Skargus, Sarnak, Frontier, Off, continuing, mountains, evidence, terrible, sellin' · request, hunt, directions • QuestReward Traitor's note #6472 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 20>21 | player:GetFaction(NPC) \< 3 → Di'zok Signet of Service #5728 | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/a_goblin_traitor.lua#L22) \[plan\] · Itbe, Skargus, relieved, respect, service, signet, though · question • QuestReward Di'zok Signet of Service #5728 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00642

**an angry goblin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_angry_goblin.lua)

NPC candidates 81464

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>8 | player:HasItem(5728) → e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_angry_goblin.lua#L9) miserable, evidence, promised, closely, fading · request, standing, question |
| event\_trade · 17 | Report to Skargus #6474 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_angry_goblin.lua#L19) Skargus, Follow, Skargus's, chamber, triumph, needed, report, chief · request, conflict • start 99 • QuestReward exp 50000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 27 | e.wp == 11 | [L28 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_angry_goblin.lua#L28) Skargus, Even, slave-trading, traitor, report, taking, chief • unique\_spawn Warlord\_Skargus · 81006, 0, 0, NPC.X, NPC.Y, NPC.Z, 125 • depop\_with\_timer |

## T00643

**an enslaved iksar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_enslaved_iksar.lua)

NPC candidates 81008

**Inputs** · hail / Vok Na Zov / kaesora library / stupendous contraption / contraption needle / pen keys

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_enslaved_iksar.lua#L5) beating, broken, severe, spirit, looks |
| event\_say · 6 | e.message:findi("Vok Na Zov") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_enslaved_iksar.lua#L7) \[Kaesora Library / Stupendous Contraption\] · Forget, Kaesora, Library, Stupendous, Contraption, Cabilis, Arch, Duke, decipher, explorer, readable, believe, machine · request |
| event\_say · 8 | e.message:findi("kaesora library") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_enslaved_iksar.lua#L9) \[Vok Na Zov\] · Kaesora, Vok, Zov, discovered, dangerous, actually, location, ancient · question |
| event\_say · 10 | e.message:findi("stupendous contraption") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_enslaved_iksar.lua#L11) \[Scrolls of Vok Na Zov / contraption needle\] · Droga, Scrolls, Vok, Zov, Luckily, contraption, legendary, decipher, journies, leearned |
| event\_say · 12 | e.message:findi("contraption needle") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_enslaved_iksar.lua#L13) \[Stupendous Contraption / pen keys\] · Stupendous, Contraption, machine, operate, needle, piece, won't · request |
| event\_say · 14 | e.message:findi("pen keys") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_enslaved_iksar.lua#L15) \[contraption needle\] · Pen, 1, contraption, needle, number, gates, both · request, directions |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_enslaved_iksar.lua#L21) bargain, gates, cell, keys, main · request |
| event\_trade · 23 | A Stone Key #12708 + A Bone Key #12712 + A Bone Necklace #12713 | [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_enslaved_iksar.lua#L24) contraption, escapes, freedom, needle, speaks · request, gratitude • QuestReward A Coarse Iron Needle #12714 · XP 2000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00637

**an Iksar slave** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81003.lua)

NPC candidates 81003

**Inputs** · hail / veltar / rinmark sent me / coppernickel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81003.lua#L4) definitely, unfamiliar, different, shackles, design |
| event\_say · 2>5 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("veltar") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81003.lua#L6) \[sent\] · shines, soiled, glint, face, hope · directions, question |
| event\_say · 2>7 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("rinmark sent me") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81003.lua#L8) \[coppernickel key\] · coppernickel, required, shackles, release, shackle · request, directions, gratitude |
| event\_say · 2>9 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("coppernickel") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81003.lua#L10) Part, chattering, recognized, overheard, remainder, combined |
| event\_say · 12>13 | otherwise → e.message:findi("hail") | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81003.lua#L14) definitely, unfamiliar, different, shackles, design |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81003.lua#L21) coppernickel, shackles, deliver, shackle, bronze · request, gratitude, trade |
| event\_trade · 23 | A Coppernickel Key #12839 + Shackle of Bronze #4195 + Shackle of Copper #4194 | [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81003.lua#L24) coppernickel, darkness, shackles, removes, shackle • QuestReward Shackle of Steel #4196 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00638

**an Iksar slave** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81469.lua)

NPC candidates 81469

**Inputs** · hail / name / veltar

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81469.lua#L3) thoughts, covered, goblin, shakes, grime |
| event\_say · 4 | e.message:findi("name") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81469.lua#L5) Digalis |
| event\_say · 6 | e.message:findi("veltar") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/81469.lua#L7) Digalis, Cabilis, mystic, asked, since |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00639

**Jeren Manri** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/Jeren_Manri.lua)

NPC candidates 81116

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/Jeren_Manri.lua#L3) Shhh, goblins, quiet, hear |
| event\_trade · 9 | Goblins and Their Religions #15959 | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/Jeren_Manri.lua#L10) Thiran, incorrect, thinking, assume, return, check · request, gratitude, question • QuestReward The Reflecting Pools of Tanaan #15960 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00640

**Warlord Skargus** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/Warlord_Skargus.lua)

NPC candidates 81006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 11 | e.timer == "depop" | depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

