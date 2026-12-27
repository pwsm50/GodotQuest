# fangnash · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Fangnash cage guard](#i01699) · [a Fangnash cage guard](#i01711) · [a Fangnash iron guard](#i01698) · [a Fangnash iron guard](#i01712) · [a Fangnash marksman](#i01713) · [a Fangnash shock trooper](#i01714) · [Borin Ironhand](#i01701) · [Fangnash False Trail](#i01702) · [Fangnash Hound Handler](#i01703) · [Imperial Courier](#i01704) · [Old Scar](#i01697) · [Old Scar](#i01705) · [player](#i01715) · [Scout Lethar](#i01706) · [Scout Tillia](#i01707) · [Skarlak the Fey Hunter](#i01700) · [Surveyor Dannick](#i01708) · [Thrain Deepforge](#i01709) · [Veteran Durek](#i01710)

## I01699

**a Fangnash cage guard** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002112.lua)

NPC candidates 19002112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| intact · - | — | actor actor name |
| signal · - | — | actor actor name |
| signal · 27 | npc.valid and identities and npc.ID == identities\[name\] | Signal id |
| finish · - | — | set\_global "fort\_astray\_rank", "5", 5, "F" |
| finish · - | — | [L34 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002112.lua#L34) Old, Scar, Skarlak, Tillia's, Scout, Tillia, brother's, approach, entrance, handlers, straight · request |
| finish · - | — | signal "hunter", 414 |
| finish · - | — | signal "first", 414 • signal "second", 414 |
| finish · - | — | set\_timer "astray\_return", 5000 |
| event\_spawn · - | — | set\_timer "astray\_expire", party.lifetimeMs |
| event\_spawn · 49 | role == "hound" | set\_timer "astray\_begin", 1000 |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 55 | e.timer == "astray\_expire" or not current(e) | Depop |
| event\_timer · 56>60 | e.timer == "astray\_begin" and role == "hound" and phase == "idle" → not npc.valid | Depop |
| event\_timer · 56 | e.timer == "astray\_begin" and role == "hound" and phase == "idle" | [L64 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002112.lua#L64) feeding, kennels, muzzle, toward, lifts • actor actor name • MoveTo p.x, p.y, p.z, 0, true |
| event\_timer · 67>68 | e.timer == "astray\_lead" and role == "hound" and phase == "depart" → not intact() | Depop |
| event\_timer · 67 | e.timer == "astray\_lead" and role == "hound" and phase == "depart" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_timer · 72 | e.timer == "astray\_return" and phase == "return\_pause" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_timer · 76 | e.timer == "astray\_cleanup" | Depop |
| event\_signal · 83>85>87 | role == "hound" → phase == "assemble" and (e.signal == 421 or e.signal == 422) → first\_ready and second\_ready | [L90 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002112.lua#L90) handlers, hunters', along, armed, false • signal "first", 413 • signal "second", 413 • set\_timer "astray\_lead", 1000 |
| event\_signal · 83>95 | role == "hound" → phase == "lead" and (e.signal == 431 or e.signal == 432) | finish finish e |
| event\_signal · 99 | e.signal == 411 and phase == "idle" and role ~= "hunter" | MoveTo p.x, p.y, p.z, 0, true |
| event\_signal · 103 | e.signal == 413 and phase == "assembled" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_signal · 107>108 | e.signal == 414 → role == "hunter" | [L109 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002112.lua#L109) followed, bedroll, fools, trail · question • set\_timer "astray\_cleanup", 20000 |
| event\_signal · 107>111 | e.signal == 414 → phase == "arrived" | set\_timer "astray\_return", 5000 |
| event\_waypoint\_arrive · 120 | phase == "returning" | Depop |
| event\_waypoint\_arrive · 122>124 | role == "hound" → phase == "approach" | signal "first", 411 • signal "second", 411 |
| event\_waypoint\_arrive · 122>127 | role == "hound" → phase == "lead" | finish finish e |
| event\_waypoint\_arrive · 131 | phase == "assemble" | Signal role == "first" and 421 or 422 • actor actor "hound" |
| event\_waypoint\_arrive · 134 | phase == "lead" | Signal role == "first" and 431 or 432 • actor actor "hound" |

## I01711

**a Fangnash cage guard** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/a_Fangnash_cage_guard.lua)

NPC candidates 18101122, 18101123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 22 | e.signal == 411 | native\_home native\_home e • set\_global "fort\_astray\_run", run, 3, "M20" • follow hound, 10 • set\_timer "astray\_handler\_watch", 5000 |
| event\_signal · 33 | e.signal == 412 and following and (not g.fort\_astray\_run or run == g.fort\_astray\_run) | stop\_timer "astray\_handler\_watch" • set\_timer "astray\_handler\_return", 1000 |
| event\_timer · 42>44 | e.timer == "astray\_handler\_watch" and following → g.fort\_astray\_owner and (g.fort\_astray\_owner ~= tostring(player:CharacterID()) or g.fort\_astray\_run ~= run) | stop\_timer "astray\_handler\_watch" |
| event\_timer · 42>52>53 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor → g.fort\_astray\_run | set\_global "fort\_astray\_run", g.fort\_astray\_run, 3, "M20" |
| event\_timer · 42>52>54 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor → otherwise | delete\_global "fort\_astray\_run" |
| event\_timer · 42>52 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor | stop\_timer "astray\_handler\_watch" • set\_timer "astray\_handler\_return", 1000 |
| event\_timer · - | — | stop\_timer "astray\_handler\_return" |
| event\_timer · 66 | owner | set\_global "fort\_astray\_run", run, 3, "M20" |
| event\_timer · 67 | otherwise | delete\_global "fort\_astray\_run" |
| event\_timer · - | — | MoveTo home\[2\], home\[3\], home\[4\], 0, true |

## I01698

**a Fangnash iron guard** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002111.lua)

NPC candidates 19002111

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| intact · - | — | actor actor name |
| signal · - | — | actor actor name |
| signal · 27 | npc.valid and identities and npc.ID == identities\[name\] | Signal id |
| finish · - | — | set\_global "fort\_astray\_rank", "5", 5, "F" |
| finish · - | — | [L34 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002111.lua#L34) Old, Scar, Skarlak, Tillia's, Scout, Tillia, brother's, approach, entrance, handlers, straight · request |
| finish · - | — | signal "hunter", 414 |
| finish · - | — | signal "first", 414 • signal "second", 414 |
| finish · - | — | set\_timer "astray\_return", 5000 |
| event\_spawn · - | — | set\_timer "astray\_expire", party.lifetimeMs |
| event\_spawn · 49 | role == "hound" | set\_timer "astray\_begin", 1000 |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 55 | e.timer == "astray\_expire" or not current(e) | Depop |
| event\_timer · 56>60 | e.timer == "astray\_begin" and role == "hound" and phase == "idle" → not npc.valid | Depop |
| event\_timer · 56 | e.timer == "astray\_begin" and role == "hound" and phase == "idle" | [L64 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002111.lua#L64) feeding, kennels, muzzle, toward, lifts • actor actor name • MoveTo p.x, p.y, p.z, 0, true |
| event\_timer · 67>68 | e.timer == "astray\_lead" and role == "hound" and phase == "depart" → not intact() | Depop |
| event\_timer · 67 | e.timer == "astray\_lead" and role == "hound" and phase == "depart" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_timer · 72 | e.timer == "astray\_return" and phase == "return\_pause" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_timer · 76 | e.timer == "astray\_cleanup" | Depop |
| event\_signal · 83>85>87 | role == "hound" → phase == "assemble" and (e.signal == 421 or e.signal == 422) → first\_ready and second\_ready | [L90 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002111.lua#L90) handlers, hunters', along, armed, false • signal "first", 413 • signal "second", 413 • set\_timer "astray\_lead", 1000 |
| event\_signal · 83>95 | role == "hound" → phase == "lead" and (e.signal == 431 or e.signal == 432) | finish finish e |
| event\_signal · 99 | e.signal == 411 and phase == "idle" and role ~= "hunter" | MoveTo p.x, p.y, p.z, 0, true |
| event\_signal · 103 | e.signal == 413 and phase == "assembled" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_signal · 107>108 | e.signal == 414 → role == "hunter" | [L109 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002111.lua#L109) followed, bedroll, fools, trail · question • set\_timer "astray\_cleanup", 20000 |
| event\_signal · 107>111 | e.signal == 414 → phase == "arrived" | set\_timer "astray\_return", 5000 |
| event\_waypoint\_arrive · 120 | phase == "returning" | Depop |
| event\_waypoint\_arrive · 122>124 | role == "hound" → phase == "approach" | signal "first", 411 • signal "second", 411 |
| event\_waypoint\_arrive · 122>127 | role == "hound" → phase == "lead" | finish finish e |
| event\_waypoint\_arrive · 131 | phase == "assemble" | Signal role == "first" and 421 or 422 • actor actor "hound" |
| event\_waypoint\_arrive · 134 | phase == "lead" | Signal role == "first" and 431 or 432 • actor actor "hound" |

## I01712

**a Fangnash iron guard** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/a_Fangnash_iron_guard.lua)

NPC candidates 18101000, 9058036, 9058008, 9058026, 9058054, 18101001, 18101004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 22 | e.signal == 411 | native\_home native\_home e • set\_global "fort\_astray\_run", run, 3, "M20" • follow hound, 10 • set\_timer "astray\_handler\_watch", 5000 |
| event\_signal · 33 | e.signal == 412 and following and (not g.fort\_astray\_run or run == g.fort\_astray\_run) | stop\_timer "astray\_handler\_watch" • set\_timer "astray\_handler\_return", 1000 |
| event\_timer · 42>44 | e.timer == "astray\_handler\_watch" and following → g.fort\_astray\_owner and (g.fort\_astray\_owner ~= tostring(player:CharacterID()) or g.fort\_astray\_run ~= run) | stop\_timer "astray\_handler\_watch" |
| event\_timer · 42>52>53 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor → g.fort\_astray\_run | set\_global "fort\_astray\_run", g.fort\_astray\_run, 3, "M20" |
| event\_timer · 42>52>54 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor → otherwise | delete\_global "fort\_astray\_run" |
| event\_timer · 42>52 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor | stop\_timer "astray\_handler\_watch" • set\_timer "astray\_handler\_return", 1000 |
| event\_timer · - | — | stop\_timer "astray\_handler\_return" |
| event\_timer · 66 | owner | set\_global "fort\_astray\_run", run, 3, "M20" |
| event\_timer · 67 | otherwise | delete\_global "fort\_astray\_run" |
| event\_timer · - | — | MoveTo home\[2\], home\[3\], home\[4\], 0, true |

## I01713

**a Fangnash marksman** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/a_Fangnash_marksman.lua)

NPC candidates 18101071, 18101046, 18101052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 22 | e.signal == 411 | native\_home native\_home e • set\_global "fort\_astray\_run", run, 3, "M20" • follow hound, 10 • set\_timer "astray\_handler\_watch", 5000 |
| event\_signal · 33 | e.signal == 412 and following and (not g.fort\_astray\_run or run == g.fort\_astray\_run) | stop\_timer "astray\_handler\_watch" • set\_timer "astray\_handler\_return", 1000 |
| event\_timer · 42>44 | e.timer == "astray\_handler\_watch" and following → g.fort\_astray\_owner and (g.fort\_astray\_owner ~= tostring(player:CharacterID()) or g.fort\_astray\_run ~= run) | stop\_timer "astray\_handler\_watch" |
| event\_timer · 42>52>53 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor → g.fort\_astray\_run | set\_global "fort\_astray\_run", g.fort\_astray\_run, 3, "M20" |
| event\_timer · 42>52>54 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor → otherwise | delete\_global "fort\_astray\_run" |
| event\_timer · 42>52 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor | stop\_timer "astray\_handler\_watch" • set\_timer "astray\_handler\_return", 1000 |
| event\_timer · - | — | stop\_timer "astray\_handler\_return" |
| event\_timer · 66 | owner | set\_global "fort\_astray\_run", run, 3, "M20" |
| event\_timer · 67 | otherwise | delete\_global "fort\_astray\_run" |
| event\_timer · - | — | MoveTo home\[2\], home\[3\], home\[4\], 0, true |

## I01714

**a Fangnash shock trooper** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/a_Fangnash_shock_trooper.lua)

NPC candidates 18101116, 18101055, 18101029, 18101047, 18101103, 18101053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 22 | e.signal == 411 | native\_home native\_home e • set\_global "fort\_astray\_run", run, 3, "M20" • follow hound, 10 • set\_timer "astray\_handler\_watch", 5000 |
| event\_signal · 33 | e.signal == 412 and following and (not g.fort\_astray\_run or run == g.fort\_astray\_run) | stop\_timer "astray\_handler\_watch" • set\_timer "astray\_handler\_return", 1000 |
| event\_timer · 42>44 | e.timer == "astray\_handler\_watch" and following → g.fort\_astray\_owner and (g.fort\_astray\_owner ~= tostring(player:CharacterID()) or g.fort\_astray\_run ~= run) | stop\_timer "astray\_handler\_watch" |
| event\_timer · 42>52>53 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor → g.fort\_astray\_run | set\_global "fort\_astray\_run", g.fort\_astray\_run, 3, "M20" |
| event\_timer · 42>52>54 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor → otherwise | delete\_global "fort\_astray\_run" |
| event\_timer · 42>52 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor | stop\_timer "astray\_handler\_watch" • set\_timer "astray\_handler\_return", 1000 |
| event\_timer · - | — | stop\_timer "astray\_handler\_return" |
| event\_timer · 66 | owner | set\_global "fort\_astray\_run", run, 3, "M20" |
| event\_timer · 67 | otherwise | delete\_global "fort\_astray\_run" |
| event\_timer · - | — | MoveTo home\[2\], home\[3\], home\[4\], 0, true |

## I01701

**Borin Ironhand** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Borin_Ironhand.lua)

NPC candidates 19002021

**Inputs** · hail / missing third / wedge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | e.message:findi("hail") → rank == 0 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Borin_Ironhand.lua#L8) Thrain, knocking, answers, below, chute, heard · directions |
| event\_say · 6>9 | e.message:findi("hail") → rank \< 4 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Borin_Ironhand.lua#L10) \[missing third / wedge\] · Two, trapped-man's, answered, missing, knocks, signal · question |
| event\_say · 6>11 | e.message:findi("hail") → otherwise | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Borin_Ironhand.lua#L12) Surveyor, Dannick, cave-in, haulage, passage, release, returns · directions |
| event\_say · 14>15 | e.message:findi("missing third") and rank \>= 1 and rank \< 4 → rank == 1 | set\_global "fort\_knocks\_rank", "2", 5, "F" |
| event\_say · 14 | e.message:findi("missing third") and rank \>= 1 and rank \< 4 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Borin_Ironhand.lua#L16) Dannick, Grush's, Tempered, Iron, Blank, cave-in, chamber, missing, sealed, signal · request, directions |
| event\_say · 17>18 | e.message:findi("wedge") → rank == 3 and not player:HasItem(19001009) | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Borin_Ironhand.lua#L20) Grush's, replacement, cave-in, chamber, pattern, beside · request, question • SummonItem Tempered Haulage Wedge #19001009 |
| event\_say · 17>21 | e.message:findi("wedge") → rank \>= 2 and rank \< 4 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Borin_Ironhand.lua#L22) Grush's, Tempered, Iron, Blank, Haulage, Wedge, already, cave-in, chamber, lower, wall · request, directions |
| event\_say · 17>23 | e.message:findi("wedge") → otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Borin_Ironhand.lua#L24) Thrain's, another, missing, passage, knocks, listen |
| event\_trade · 31 | rank \>= 2 and rank \< 4 and not player:HasItem(19001009) and Grush's Tempered Iron Blank #19001010 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Borin_Ironhand.lua#L34) Beyond, Grush, Lever, Dannick, tempered, chamber, haulage, release, fallen · directions • set\_global "fort\_knocks\_rank", "3", 5, "F" • SummonItem Tempered Haulage Wedge #19001009 |
| event\_trade · 35 | otherwise | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Borin_Ironhand.lua#L36) Grush's, Tempered, Iron, Blank, understand, already, cave-in, signal, clear |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01702

**Fangnash False Trail** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Fangnash_False_Trail.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| intact · - | — | actor actor name |
| signal · - | — | actor actor name |
| signal · 27 | npc.valid and identities and npc.ID == identities\[name\] | Signal id |
| finish · - | — | set\_global "fort\_astray\_rank", "5", 5, "F" |
| finish · - | — | [L34 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Fangnash_False_Trail.lua#L34) Old, Scar, Skarlak, Tillia's, Scout, Tillia, brother's, approach, entrance, handlers, straight · request |
| finish · - | — | signal "hunter", 414 |
| finish · - | — | signal "first", 414 • signal "second", 414 |
| finish · - | — | set\_timer "astray\_return", 5000 |
| event\_spawn · - | — | set\_timer "astray\_expire", party.lifetimeMs |
| event\_spawn · 49 | role == "hound" | set\_timer "astray\_begin", 1000 |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 55 | e.timer == "astray\_expire" or not current(e) | Depop |
| event\_timer · 56>60 | e.timer == "astray\_begin" and role == "hound" and phase == "idle" → not npc.valid | Depop |
| event\_timer · 56 | e.timer == "astray\_begin" and role == "hound" and phase == "idle" | [L64 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Fangnash_False_Trail.lua#L64) feeding, kennels, muzzle, toward, lifts • actor actor name • MoveTo p.x, p.y, p.z, 0, true |
| event\_timer · 67>68 | e.timer == "astray\_lead" and role == "hound" and phase == "depart" → not intact() | Depop |
| event\_timer · 67 | e.timer == "astray\_lead" and role == "hound" and phase == "depart" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_timer · 72 | e.timer == "astray\_return" and phase == "return\_pause" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_timer · 76 | e.timer == "astray\_cleanup" | Depop |
| event\_signal · 83>85>87 | role == "hound" → phase == "assemble" and (e.signal == 421 or e.signal == 422) → first\_ready and second\_ready | [L90 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Fangnash_False_Trail.lua#L90) handlers, hunters', along, armed, false • signal "first", 413 • signal "second", 413 • set\_timer "astray\_lead", 1000 |
| event\_signal · 83>95 | role == "hound" → phase == "lead" and (e.signal == 431 or e.signal == 432) | finish finish e |
| event\_signal · 99 | e.signal == 411 and phase == "idle" and role ~= "hunter" | MoveTo p.x, p.y, p.z, 0, true |
| event\_signal · 103 | e.signal == 413 and phase == "assembled" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_signal · 107>108 | e.signal == 414 → role == "hunter" | [L109 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Fangnash_False_Trail.lua#L109) followed, bedroll, fools, trail · question • set\_timer "astray\_cleanup", 20000 |
| event\_signal · 107>111 | e.signal == 414 → phase == "arrived" | set\_timer "astray\_return", 5000 |
| event\_waypoint\_arrive · 120 | phase == "returning" | Depop |
| event\_waypoint\_arrive · 122>124 | role == "hound" → phase == "approach" | signal "first", 411 • signal "second", 411 |
| event\_waypoint\_arrive · 122>127 | role == "hound" → phase == "lead" | finish finish e |
| event\_waypoint\_arrive · 131 | phase == "assemble" | Signal role == "first" and 421 or 422 • actor actor "hound" |
| event\_waypoint\_arrive · 134 | phase == "lead" | Signal role == "first" and 431 or 432 • actor actor "hound" |

## I01703

**Fangnash Hound Handler** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Fangnash_Hound_Handler.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 25 | e.signal == 411 | native\_home native\_home e • set\_global "fort\_astray\_run", run, 3, "M20" • follow hound, 10 • set\_timer "astray\_handler\_watch", 5000 |
| event\_signal · 36 | e.signal == 412 and following and (not g.fort\_astray\_run or run == g.fort\_astray\_run) | stop\_timer "astray\_handler\_watch" • set\_timer "astray\_handler\_return", 1000 |
| event\_timer · 45>47 | e.timer == "astray\_handler\_watch" and following → g.fort\_astray\_owner and (g.fort\_astray\_owner ~= tostring(player:CharacterID()) or g.fort\_astray\_run ~= run) | stop\_timer "astray\_handler\_watch" |
| event\_timer · 45>55>56 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor → g.fort\_astray\_run | set\_global "fort\_astray\_run", g.fort\_astray\_run, 3, "M20" |
| event\_timer · 45>55>57 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor → otherwise | delete\_global "fort\_astray\_run" |
| event\_timer · 45>55 | e.timer == "astray\_handler\_watch" and following → not g.fort\_astray\_owner or not hound.valid or tostring(hound.ID) ~= g.fort\_astray\_actor | stop\_timer "astray\_handler\_watch" • set\_timer "astray\_handler\_return", 1000 |
| event\_timer · - | — | stop\_timer "astray\_handler\_return" |
| event\_timer · 69 | owner | set\_global "fort\_astray\_run", run, 3, "M20" |
| event\_timer · 70 | otherwise | delete\_global "fort\_astray\_run" |
| event\_timer · - | — | MoveTo home\[2\], home\[3\], home\[4\], 0, true |

## I01704

**Imperial Courier** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Imperial_Courier.lua)

NPC candidates 19002002

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Imperial_Courier.lua#L6) Prophet, Yazagg, Emperor, Garrunk, Lethar's, Vargash's, Vorga's, Khorga's, 150, Yazagg's, Garrunk's, Attack, Lethar, intercepted · request, trade, standing, conflict |
| event\_trade · 11 | (e.qglobals or {}).fort\_tribute\_state == "investigating" and Intercepted Tribute Manifest #19001003 + Quartermaster's Iron Tally #19001004 + Imperial Stamped Sword #19001006 + Khorga's Matching Die #19001007 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Imperial_Courier.lua#L20) Emperor, Garrunk, Yazagg's, Imperial, Seal, centurions, concealed, exactly, payment, weapons · standing • set\_global "fort\_tribute\_state", "courier", 5, "F" • SummonItem Yazagg's Imperial Seal #19001008 • GiveCash 0, 0, 0, 150 • Faction Fangnash Imperial Garrison #19000000 4000 • AddEXP 2000 |
| event\_trade · 21 | otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Imperial_Courier.lua#L22) Lethar, investigation, evidence, together, require, pieces · trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01697

**Old Scar** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002110.lua)

NPC candidates 19002110

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| intact · - | — | actor actor name |
| signal · - | — | actor actor name |
| signal · 27 | npc.valid and identities and npc.ID == identities\[name\] | Signal id |
| finish · - | — | set\_global "fort\_astray\_rank", "5", 5, "F" |
| finish · - | — | [L34 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002110.lua#L34) Old, Scar, Skarlak, Tillia's, Scout, Tillia, brother's, approach, entrance, handlers, straight · request |
| finish · - | — | signal "hunter", 414 |
| finish · - | — | signal "first", 414 • signal "second", 414 |
| finish · - | — | set\_timer "astray\_return", 5000 |
| event\_spawn · - | — | set\_timer "astray\_expire", party.lifetimeMs |
| event\_spawn · 49 | role == "hound" | set\_timer "astray\_begin", 1000 |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 55 | e.timer == "astray\_expire" or not current(e) | Depop |
| event\_timer · 56>60 | e.timer == "astray\_begin" and role == "hound" and phase == "idle" → not npc.valid | Depop |
| event\_timer · 56 | e.timer == "astray\_begin" and role == "hound" and phase == "idle" | [L64 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002110.lua#L64) feeding, kennels, muzzle, toward, lifts • actor actor name • MoveTo p.x, p.y, p.z, 0, true |
| event\_timer · 67>68 | e.timer == "astray\_lead" and role == "hound" and phase == "depart" → not intact() | Depop |
| event\_timer · 67 | e.timer == "astray\_lead" and role == "hound" and phase == "depart" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_timer · 72 | e.timer == "astray\_return" and phase == "return\_pause" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_timer · 76 | e.timer == "astray\_cleanup" | Depop |
| event\_signal · 83>85>87 | role == "hound" → phase == "assemble" and (e.signal == 421 or e.signal == 422) → first\_ready and second\_ready | [L90 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002110.lua#L90) handlers, hunters', along, armed, false • signal "first", 413 • signal "second", 413 • set\_timer "astray\_lead", 1000 |
| event\_signal · 83>95 | role == "hound" → phase == "lead" and (e.signal == 431 or e.signal == 432) | finish finish e |
| event\_signal · 99 | e.signal == 411 and phase == "idle" and role ~= "hunter" | MoveTo p.x, p.y, p.z, 0, true |
| event\_signal · 103 | e.signal == 413 and phase == "assembled" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_signal · 107>108 | e.signal == 414 → role == "hunter" | [L109 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002110.lua#L109) followed, bedroll, fools, trail · question • set\_timer "astray\_cleanup", 20000 |
| event\_signal · 107>111 | e.signal == 414 → phase == "arrived" | set\_timer "astray\_return", 5000 |
| event\_waypoint\_arrive · 120 | phase == "returning" | Depop |
| event\_waypoint\_arrive · 122>124 | role == "hound" → phase == "approach" | signal "first", 411 • signal "second", 411 |
| event\_waypoint\_arrive · 122>127 | role == "hound" → phase == "lead" | finish finish e |
| event\_waypoint\_arrive · 131 | phase == "assemble" | Signal role == "first" and 421 or 422 • actor actor "hound" |
| event\_waypoint\_arrive · 134 | phase == "lead" | Signal role == "first" and 431 or 432 • actor actor "hound" |

## I01705

**Old Scar** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Old_Scar.lua)

NPC candidates 18101111

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| owns · 20 | accepted | set\_global "fort\_astray\_run", g.fort\_astray\_run, 3, "M20" |
| fence\_cleanup · 38 | (e.qglobals or {}).fort\_astray\_run | set\_global "fort\_astray\_run", run, 3, "M20" |
| fence\_cleanup · 39 | otherwise | delete\_global "fort\_astray\_run" |
| return\_home · - | — | stop\_timer "astray\_assemble" • stop\_timer "astray\_arrival" |
| return\_home · 63 | guard.valid and ((guard.ID == first\_id and guard.SpawnEpoch == first\_epoch) or (guard.ID == second\_id and guard.SpawnEpoch == second\_epoch)) | Signal 412 |
| return\_home · - | — | set\_timer "astray\_return", 1000 |
| event\_signal · - | — | party party e |
| event\_signal · - | — | [L82 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Old_Scar.lua#L82) feeding, kennels, muzzle, toward, lifts |
| event\_signal · - | — | MoveTo 577.34375, 918, -225.76695251464844, 0, true |
| event\_waypoint\_arrive · 88 | not owns(e) | fence\_cleanup fence\_cleanup e |
| event\_waypoint\_arrive · 88>91 | not owns(e) → phase ~= "returning" | return\_home return\_home e |
| event\_waypoint\_arrive · 93 | phase == "approach" | party party e • Signal 411 • Signal 411 • set\_timer "astray\_assemble", 1000 |
| event\_waypoint\_arrive · 93>95 | phase == "approach" → not a | return\_home return\_home e |
| event\_waypoint\_arrive · 99 | phase == "lead" | set\_timer "astray\_arrival", 1000 |
| event\_waypoint\_arrive · 102 | phase == "returning" | delete\_global "fort\_astray\_owner" • delete\_global "fort\_astray\_actor" • delete\_global "fort\_astray\_run" |
| event\_timer · 110>111 | not owns(e) → not expired\_run(e) | stop\_timer e.timer |
| event\_timer · 110 | not owns(e) | fence\_cleanup fence\_cleanup e |
| event\_timer · 110>113>114 | not owns(e) → not (e.timer == "astray\_return" and phase == "return") → phase ~= "return" and phase ~= "returning" and phase ~= "idle" | return\_home return\_home e |
| event\_timer · 110>113 | not owns(e) → not (e.timer == "astray\_return" and phase == "return") | stop\_timer e.timer |
| event\_timer · 119 | e.timer == "astray\_return" and phase == "return" | stop\_timer "astray\_return" • MoveTo -1314.65625, 1502, -226.6750030517578, 0, true |
| event\_timer · 126 | (e.timer == "astray\_assemble" and phase == "assemble") or (e.timer == "astray\_arrival" and phase == "gather") | party party e |
| event\_timer · 126>128 | (e.timer == "astray\_assemble" and phase == "assemble") or (e.timer == "astray\_arrival" and phase == "gather") → not a | return\_home return\_home e |
| event\_timer · 126>130 | (e.timer == "astray\_assemble" and phase == "assemble") or (e.timer == "astray\_arrival" and phase == "gather") → phase == "assemble" | [L133 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Old_Scar.lua#L133) handlers, hunters', follow, armed, false • stop\_timer "astray\_assemble" • MoveTo h.X, h.Y, h.Z, h.Heading, true |
| event\_timer · 126>136 | (e.timer == "astray\_assemble" and phase == "assemble") or (e.timer == "astray\_arrival" and phase == "gather") → near(h,NPC) | stop\_timer "astray\_arrival" • return\_home return\_home e |
| event\_timer · 126>136>138 | (e.timer == "astray\_assemble" and phase == "assemble") or (e.timer == "astray\_arrival" and phase == "gather") → near(h,NPC) → (e.qglobals or {}).fort\_astray\_rank == "4" | [L140 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Old_Scar.lua#L140) Old, Scar, Skarlak, Tillia's, brother's, handlers, straight, brought, brownie · request • set\_global "fort\_astray\_rank", "5", 5, "F" |
| event\_death\_complete · 148 | (e.qglobals or {}).fort\_astray\_actor == tostring(NPC.ID) | stop\_timer "astray\_assemble" • stop\_timer "astray\_arrival" • stop\_timer "astray\_return" • delete\_global "fort\_astray\_owner" • delete\_global "fort\_astray\_actor" • delete\_global "fort\_astray\_run" |

## I01715

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 7>8 | id == 401 → rank \< 1 | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L9) Scout, Tillia, recognize, approach, entrance, hunters', brownie |
| event\_click\_door · 7>10 | id == 401 → rank \>= 4 | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L11) already, kennels, false, trail, laid |
| event\_click\_door · 7>12 | id == 401 → not player:HasItem(19001011) | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L15) Tillia's, Old, Scar, brother's, different, hunters', bedroll, recover · request • SummonItem Tillia's Brother's Scarf #19001011 • set\_global "fort\_astray\_rank", "2", 5, "F" |
| event\_click\_door · 7>16 | id == 401 → otherwise | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L17) already, carry, scarf |
| event\_click\_door · 20>21 | id == 402 → rank == 2 and player:HasItem(19001011) | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L23) Leave, thoroughly, hunters', kennels', against, bedroll · standing • set\_global "fort\_astray\_rank", "3", 5, "F" |
| event\_click\_door · 20>24 | id == 402 → rank \>= 3 | [L25 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L25) prepared, already, false, scent |
| event\_click\_door · 20>26 | id == 402 → otherwise | [L27 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L27) hunters', supply, chest, false, scarf |
| event\_click\_door · 30>31 | id == 403 → rank == 3 and player:HasItem(19001011) | [L36 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L36) Ring, Old, Scar, handlers, feeding, scented, false, leave · standing • set\_global "fort\_astray\_rank", "4", 5, "F" |
| event\_click\_door · 30>37 | id == 403 → rank \>= 4 | [L38 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L38) already, waiting, scarf, bowl |
| event\_click\_door · 30>39 | id == 403 → otherwise | [L40 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L40) Prepare, hunters', bedroll, leaving, scarf, bowl |
| event\_click\_door · 43>44 | id == 404 → rank ~= 4 | [L45 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L45) Prepare, feeding, ringing, false, trail, bell |
| event\_click\_door · 43>53 | id == 404 → entities:GetNPCByNPCTypeID(actor.id).valid | [L54 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L54) underway, already, hunting, finish, return · request, hunt |
| event\_click\_door · 43 | id == 404 | [L65 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L65) Watch, Old, Scar, Skarlak, handlers, feeding, follow, gather, false · request • set\_global "fort\_astray\_attempt", tostring(attempt), 5, "F" • set\_global "fort\_astray\_personal\_run", tostring(player:CharacterID()) .. ":" .. tostring(attempt), 5, "F" • unique\_spawn actor.id, 0, 0, p.x, p.y, p.z, p.heading |
| event\_click\_door · 68>71 | id == 301 → globals.fort\_knocks\_rank == "3" and player:HasItem(19001009) | [L75 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L75) Someone, crawlway, supports, tempered, beneath, beyond • set\_global "fort\_cavein\_open", "1", 5, "F" • set\_global "fort\_knocks\_rank", "4", 5, "F" |
| event\_click\_door · 68>76 | id == 301 → otherwise | [L77 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L77) Borin, Ironhand, understand, knocking, cave-in, signal, forge |
| event\_click\_door · 80>83 | id == 302 → otherwise | [L84 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L84) Someone, gallery, haulage, release, barred, inside |
| event\_click\_door · 89 | not player:HasItem(19001005) | [L90 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L90) Vorga, Lockhand, carries, weapons, locked, cage, keys |
| event\_click\_door · 94 | (e.qglobals or {}).fort\_tribute\_state == "investigating" and not player:HasItem(19001006) | [L96 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L96) Vorga's, Imperial, Stamped, Sword, Its, Khorga's, weapons, armory, match, cage, keys · conflict • SummonItem Imperial Stamped Sword #19001006 |
| event\_click\_door · 97 | otherwise | [L98 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/player.lua#L98) Vorga's, weapons, cage, keys, open |

## I01706

**Scout Lethar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Lethar.lua)

NPC candidates 19002001

**Inputs** · hail / investigate \| scout \| courier

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | e.message:findi("hail") → state == "scout" | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Lethar.lua#L8) Garrunk, Emperor, evidence, reports, armory, earned, scouts · gratitude |
| event\_say · 6>9 | e.message:findi("hail") → state == "courier" | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Lethar.lua#L10) Yazagg's, Emperor's, protection, evidence, courier, putting, papers |
| event\_say · 6>11 | e.message:findi("hail") → otherwise | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Lethar.lua#L12) \[investigate\] · Half, Garrunk's, intercepted, investigate, accounts, manifest, vanished · question |
| event\_say · 14>15 | e.message:findi("investigate") and state ~= "scout" and state ~= "courier" → not player:HasItem(19001003) | SummonItem Intercepted Tribute Manifest #19001003 |
| event\_say · 14 | e.message:findi("investigate") and state ~= "scout" and state ~= "courier" | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Lethar.lua#L17) Castellan, Vargash's, Below, Vorga, Lockhand, Khorga's, Yazagg's, Choose, entrance, manifest, matching, retrieve, together · request, directions, standing, conflict • set\_global "fort\_tribute\_state", "investigating", 5, "F" |
| event\_trade · 23 | state == "investigating" and Intercepted Tribute Manifest #19001003 + Quartermaster's Iron Tally #19001004 + Imperial Stamped Sword #19001006 + Khorga's Matching Die #19001007 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Lethar.lua#L28) Khorga's, Garrunk, Cloak, Shadows, accounts, building, manifest, scouts, proof · request, conflict • set\_global "fort\_tribute\_state", "scout", 5, "F" • SummonItem Cloak of Shadows #2408 • AddEXP 2000 |
| event\_trade · 29 | otherwise | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Lethar.lua#L30) Vargash's, Khorga's, investigation, intercepted, imperial, manifest, matching · request, gratitude, conflict |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01707

**Scout Tillia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Tillia.lua)

NPC candidates 19002030

**Inputs** · hail \| help \| scarf / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | rank == 5 and rewards\[choice\] | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Tillia.lua#L14) Old, Scar, abandoned, brother's, hunters', another, hunters · request, gratitude • set\_global "fort\_astray\_rank", "6", 5, "F" • SummonItem variable rewards\[choice\] • AddEXP 2000 |
| event\_say · 18 | rank \>= 6 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Tillia.lua#L19) against, already, brother, tracker, village · gratitude |
| event\_say · 20 | rank == 5 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Tillia.lua#L21) \[idol / book\] · Old, Scar, Skarlak, Choose, Idol, Thorned, Book, Obulus, spellcaster's, straight, arguing, patrol, scouts · request |
| event\_say · 22 | rank == 4 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Tillia.lua#L23) Ring, Old, Scar, Skarlak, kennel's, feeding, follows, patrol, return · request |
| event\_say · 24 | rank == 3 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Tillia.lua#L25) Leave, Squint, hunters', carries, feeding, kennels, tracker · request, standing |
| event\_say · 26 | rank == 2 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Tillia.lua#L27) Rub, Old, Scar, Skarlak, brother's, barracks, hunters', bedroll, brother · directions |
| event\_say · 28 | rank == 1 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Tillia.lua#L29) barracks, hunters', bedroll, search, supply |
| event\_say · 30 | e.message:findi("help") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Tillia.lua#L32) Skarlak's, Steal, Old, Scar, brother's, different, barracks, bedroll, hunters · request • set\_global "fort\_astray\_rank", "1", 5, "F" |
| event\_say · 33 | otherwise | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Scout_Tillia.lua#L34) \[help\] · Skarlak's, Squint, Old, Scar, brother's, hunters, village, follow, means · request, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01700

**Skarlak the Fey Hunter** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002113.lua)

NPC candidates 19002113

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| intact · - | — | actor actor name |
| signal · - | — | actor actor name |
| signal · 27 | npc.valid and identities and npc.ID == identities\[name\] | Signal id |
| finish · - | — | set\_global "fort\_astray\_rank", "5", 5, "F" |
| finish · - | — | [L34 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002113.lua#L34) Old, Scar, Skarlak, Tillia's, Scout, Tillia, brother's, approach, entrance, handlers, straight · request |
| finish · - | — | signal "hunter", 414 |
| finish · - | — | signal "first", 414 • signal "second", 414 |
| finish · - | — | set\_timer "astray\_return", 5000 |
| event\_spawn · - | — | set\_timer "astray\_expire", party.lifetimeMs |
| event\_spawn · 49 | role == "hound" | set\_timer "astray\_begin", 1000 |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 55 | e.timer == "astray\_expire" or not current(e) | Depop |
| event\_timer · 56>60 | e.timer == "astray\_begin" and role == "hound" and phase == "idle" → not npc.valid | Depop |
| event\_timer · 56 | e.timer == "astray\_begin" and role == "hound" and phase == "idle" | [L64 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002113.lua#L64) feeding, kennels, muzzle, toward, lifts • actor actor name • MoveTo p.x, p.y, p.z, 0, true |
| event\_timer · 67>68 | e.timer == "astray\_lead" and role == "hound" and phase == "depart" → not intact() | Depop |
| event\_timer · 67 | e.timer == "astray\_lead" and role == "hound" and phase == "depart" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_timer · 72 | e.timer == "astray\_return" and phase == "return\_pause" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_timer · 76 | e.timer == "astray\_cleanup" | Depop |
| event\_signal · 83>85>87 | role == "hound" → phase == "assemble" and (e.signal == 421 or e.signal == 422) → first\_ready and second\_ready | [L90 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002113.lua#L90) handlers, hunters', along, armed, false • signal "first", 413 • signal "second", 413 • set\_timer "astray\_lead", 1000 |
| event\_signal · 83>95 | role == "hound" → phase == "lead" and (e.signal == 431 or e.signal == 432) | finish finish e |
| event\_signal · 99 | e.signal == 411 and phase == "idle" and role ~= "hunter" | MoveTo p.x, p.y, p.z, 0, true |
| event\_signal · 103 | e.signal == 413 and phase == "assembled" | MoveTo p.x, p.y, p.z, p.heading, true |
| event\_signal · 107>108 | e.signal == 414 → role == "hunter" | [L109 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/19002113.lua#L109) followed, bedroll, fools, trail · question • set\_timer "astray\_cleanup", 20000 |
| event\_signal · 107>111 | e.signal == 414 → phase == "arrived" | set\_timer "astray\_return", 5000 |
| event\_waypoint\_arrive · 120 | phase == "returning" | Depop |
| event\_waypoint\_arrive · 122>124 | role == "hound" → phase == "approach" | signal "first", 411 • signal "second", 411 |
| event\_waypoint\_arrive · 122>127 | role == "hound" → phase == "lead" | finish finish e |
| event\_waypoint\_arrive · 131 | phase == "assemble" | Signal role == "first" and 421 or 422 • actor actor "hound" |
| event\_waypoint\_arrive · 134 | phase == "lead" | Signal role == "first" and 431 or 432 • actor actor "hound" |

## I01708

**Surveyor Dannick** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Surveyor_Dannick.lua)

NPC candidates 19002022

**Inputs** · hail / open haulage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | globals.fort\_cavein\_open ~= "1" → e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Surveyor_Dannick.lua#L5) Borin, behind, fallen, stones, clear, forge |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Surveyor_Dannick.lua#L9) \[open haulage\] · remembered, releasing, haulage, passage, reaches |
| event\_say · 10>11 | e.message:findi("open haulage") → globals.fort\_haulage\_open ~= "1" | set\_global "fort\_haulage\_open", "1", 5, "F" • set\_global "fort\_knocks\_rank", "5", 5, "F" • AddEXP 1500 |
| event\_say · 10 | e.message:findi("open haulage") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Surveyor_Dannick.lua#L18) directions, supports, haulage, passage, raised · request, standing, conflict |

## I01709

**Thrain Deepforge** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Thrain_Deepforge.lua)

NPC candidates 19002020

**Inputs** · hail / tap three

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | e.message:findi("hail") → rank \>= 5 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Thrain_Deepforge.lua#L6) Dannick, direction, another, haulage, passage, either |
| event\_say · 4>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Thrain_Deepforge.lua#L8) \[tap three\] · Someone, Three, Put, Borin, knocking, miners', signals, silence, strokes |
| event\_say · 10>11 | e.message:findi("tap three") and rank \< 5 → rank == 0 | set\_global "fort\_knocks\_rank", "1", 5, "F" |
| event\_say · 10 | e.message:findi("tap three") and rank \< 5 | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Thrain_Deepforge.lua#L12) Tap, Two, answer, knocks, below, comes, third • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Thrain_Deepforge.lua#L13) Two, Ask, Borin, Ironhand, Garrunk's, galleries, answered, haulage, missing, sealed |

## I01710

**Veteran Durek** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Veteran_Durek.lua)

NPC candidates 19002000

**Inputs** · hail \| belts

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>9 | e.message:findi("hail") or e.message:findi("belts") → rank == 0 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Veteran_Durek.lua#L10) Kaladim, Crushbone, Fangnash, Company, Plates, sergeants, commands, learned, leather, surface · request, trade |
| event\_say · 8>11 | e.message:findi("hail") or e.message:findi("belts") → rank == 1 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Veteran_Durek.lua#L12) Emperor's, Last, Shift, Filed, Mark, Watch, veterans, beneath, company, warseer, healer · request, standing |
| event\_say · 8>13 | e.message:findi("hail") or e.message:findi("belts") → rank == 2 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Veteran_Durek.lua#L14) Garrunk's, Emperor's, Khorga, Khorga's, Overstamped, Sword, Belt, Both, Kaladim, everything, armory, hidden, marks, needs · request |
| event\_say · 8>15 | e.message:findi("hail") or e.message:findi("belts") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Veteran_Durek.lua#L16) Kaladim, Fangnash, Runebranded, Girdle, brought, forging, private, earned, you've · gratitude |
| event\_trade · 23 | rank == 0 and Fangnash Company Plate #19001000 + Fangnash Company Plate #19001000 + Fangnash Company Plate #19001000 + Fangnash Company Plate #19001000 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Veteran_Durek.lua#L25) Four, Filed, Emperor's, Mark, Last, Shift, matching, beneath, company, plates, chute · request • set\_global "fort\_belt\_rank", "1", 5, "F" |
| event\_trade · 26 | rank == 1 and Filed Emperor's Mark #19001001 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Veteran_Durek.lua#L28) Garrunk's, Khorga's, hammered, imperial, ordered, ground, settle · request, standing • set\_global "fort\_belt\_rank", "2", 5, "F" |
| event\_trade · 29 | rank == 2 and Khorga's Overstamped Sword Belt #19001002 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Veteran_Durek.lua#L34) Both, Garrunk's, Runebranded, Girdle, Kaladim's, rebellion, thanks, marks, rumor · request, gratitude • set\_global "fort\_belt\_rank", "3", 5, "F" • SummonItem Runebranded Girdle #1620 • AddEXP 1000 |
| event\_trade · 35 | otherwise | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fangnash/Veteran_Durek.lua#L36) Khorga's, investigation, imperial, company, plates, reward · gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

