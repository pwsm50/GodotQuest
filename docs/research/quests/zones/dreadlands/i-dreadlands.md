# The Dreadlands · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a drolvarg rager](#i01218) · [A Mystic Voice](#i01213) · [a petrifier cockatrice](#i01219) · [Baldric Slezaf](#i01214) · [Brother Balatin](#i01215) · [gem cutter skeleton](#i01220) · [Kunark Spires](#i01216) · [mage trap](#i01212) · [player](#i01221) · [Veltar](#i01217)

## I01218

**a drolvarg rager** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/a_drolvarg_rager.lua)

NPC candidates 86017, 86021, 86003, 86013, 86011

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5789) → math.random(100) \<= 20 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/a_drolvarg_rager.lua#L9) impression, pattern, perfect, search, bags · directions |

## I01213

**A Mystic Voice** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/A_Mystic_Voice.lua)

NPC candidates 86153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "dreadlands\_timer", 60 \* 1000 |
| event\_timer · 9>11 | e.timer == "dreadlands\_timer" → minute == 8 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/A_Mystic_Voice.lua#L12) Luclin, Spires, gathering, minutes, active, become, portal · directions |
| event\_timer · 9>13 | e.timer == "dreadlands\_timer" → minute == 10 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/A_Mystic_Voice.lua#L14) reminder, minutes, active, become, portal |
| event\_timer · 9>15 | e.timer == "dreadlands\_timer" → minute == 11 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/A_Mystic_Voice.lua#L16) Two, Spires, teleportation, prepared, minutes, circle, inside |
| event\_timer · 9>17 | e.timer == "dreadlands\_timer" → minute == 12 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/A_Mystic_Voice.lua#L18) Spires, teleportation, prepared, circle, inside, minute |
| event\_timer · 9>19 | e.timer == "dreadlands\_timer" → minute == 13 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/A_Mystic_Voice.lua#L24) Luclin, Spires, active, become, circle, inside, person • stop\_timer "dreadlands\_timer" • set\_timer "dreadlands\_opened", 20 \* 1000 • set\_timer "dreadlands\_closed", 30 \* 1000 |
| event\_timer · 26 | e.timer == "dreadlands\_opened" | stop\_timer "dreadlands\_opened" • SetGlobal "nexus\_dreadlands", "1", 3, "F" • signal Kunark\_Spires · 86051, 101 |
| event\_timer · 30 | e.timer == "dreadlands\_closed" | stop\_timer "dreadlands\_closed" • set\_timer "dreadlands\_timer", 60 \* 1000 • SetGlobal "nexus\_dreadlands", "0", 3, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01219

**a petrifier cockatrice** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/a_petrifier_cockatrice.lua)

NPC candidates 86087, 86007, 86008, 86061, 86085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5787) → math.random(100) \<= 20 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/a_petrifier_cockatrice.lua#L9) impression, pattern, perfect, search, bags · directions |

## I01214

**Baldric Slezaf** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Baldric_Slezaf.lua)

NPC candidates 86097

**Inputs** · hail / symphony / minor snags / missing two pages / lute / music / repay

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Baldric_Slezaf.lua#L8) Don't, wonderful, symphony, perform, place · greeting, question · variable |
| event\_say · 9 | e.message:findi("symphony") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Baldric_Slezaf.lua#L10) remembered, symphony, however, perform, dream |
| event\_say · 11 | e.message:findi("minor snags") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Baldric_Slezaf.lua#L12) Several, However, discovered, beautiful, traveling, merchant, sounding |
| event\_say · 13 | e.message:findi("missing two pages") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Baldric_Slezaf.lua#L14) 24, 25, Without, Forpar, Fizfla, crafted, missing, music, pages, lute |
| event\_say · 15 | e.message:findi("lute") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Baldric_Slezaf.lua#L16) Forpar, Fizfla, Anon, instruments, instrument, eccentric, enchanted, ak'anon |
| event\_say · 17 | e.message:findi("music") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Baldric_Slezaf.lua#L18) destroyed, missing, across, sheets, spread · request, directions |
| event\_say · 19 | e.message:findi("repay") | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Baldric_Slezaf.lua#L20) fantastic, scabbard, looking, pulls, sword • [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Baldric_Slezaf.lua#L21) wonderful, symphony, perform, willing, sword |
| event\_trade · 27 | Maestro's Symphony Page 24 Top #20376 + Maestro's Symphony Page 24 Bottom #20383 + Maestro's Symphony Page 25 #20377 + Mystical Lute #20538 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Baldric_Slezaf.lua#L28) mystical, shocked, looks, pages, hand • SummonItem Singing Short Sword #20542 • AddEXP 350000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01215

**Brother Balatin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Brother_Balatin.lua)

NPC candidates 86113, 86136, 86114, 86022

**Inputs** · hail / lost circle / true drape

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Brother_Balatin.lua#L10) materalizes, transparent, human, skull, turns • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Brother_Balatin.lua#L11) discipline, follow · question |
| event\_say · 12 | e.message:findi("lost circle") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Brother_Balatin.lua#L13) earned, drape, ready, garb, true · gratitude |
| event\_say · 14 | e.message:findi("true drape") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Brother_Balatin.lua#L15) Seek, brotherhood, dawning, broken, master, flute · directions |
| event\_trade · 21 | Metal Pipe #12979 + Metal Pipe #12980 + Robe of the Lost Circle #12256 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Brother_Balatin.lua#L22) materializes, holds, arms, eyes, fine • SummonItem Robe of the Whistling Fists #12970 • Faction Whistling Fist Brotherhood #264 10 • Faction Combine Empire #268 10 • Faction Swift Tails #444 -10 • AddEXP 1000 |
| event\_trade · 29 | wf.started(e) and not player:HasItem(7971) and not player:HasItem(8226) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(86155) and Ancient Thin Flute #12429 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Brother_Balatin.lua#L32) quickly, ribcage, stashes, inside, flute • AddToHateList player, 1 • unique\_spawn #Brother\_Balatin · 86155, 0, 0, x, y, z, h • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01220

**gem cutter skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/gem_cutter_skeleton.lua)

NPC candidates 86119, 86135, 86112

**Inputs** · hail / green gem / dufrenite

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/gem_cutter_skeleton.lua#L8) carelessly, fleshless, breaking, greeting, slipping • DoAnim 39 • set\_timer "distracted", 2000 |
| event\_say · 10 | e.message:findi("green gem") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/gem_cutter_skeleton.lua#L11) \[dufrenite\] · Jade, dufrenite, greenest, amongst, brittle, emerald · directions |
| event\_say · 12 | e.message:findi("dufrenite") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/gem_cutter_skeleton.lua#L13) dufrenite, replace, break, made · directions |
| event\_trade · 19 | Dufrenite #10073 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/gem_cutter_skeleton.lua#L20) sparkle, eyes, hand • [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/gem_cutter_skeleton.lua#L21) greenest, gems • [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/gem_cutter_skeleton.lua#L23) Worth, spectral, crushed, pestle, crush, dust · directions • SummonItem Dread Diamond #12946 • AddEXP 3000 • set\_timer "cutting", 4000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 31 | e.timer == "distracted" | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/gem_cutter_skeleton.lua#L33) \[green gem\] · Blast, Distracted, green • DoAnim 20 • stop\_timer "distracted" |
| event\_timer · 35 | e.timer == "cutting" | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/gem_cutter_skeleton.lua#L36) oblivious, presence, carries, cutting, gems • DoAnim 39 • stop\_timer "cutting" |

## I01216

**Kunark Spires** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Kunark_Spires.lua)

NPC candidates 86051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 120, x + 120, y - 120, y + 120 |
| event\_enter · - | — | SetGlobal "spire\_dreadlands", "1", 1, "F" |
| event\_exit · - | — | SetGlobal "spire\_dreadlands", "0", 1, "F" |
| event\_signal · 16 | e.signal == 101 | CastSpell 2935, 86051 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01212

**mage trap** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/%2523mage_trap.lua)

NPC candidates 86175

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 500, NPC.X + 500, NPC.Y - 500, NPC.Y + 500 |
| event\_enter · 8>10>11 | player:Class() == "Magician" → qglobals\["mage\_epic"\] == "10" and qglobals\["mage\_epic\_dl"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(86174) → NPC.Y==635 | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/%2523mage_trap.lua#L12) Chaos, manifestation, burning, appear • set\_global "mage\_epic\_dl", "1", 3, "H2" • set\_timer "mage\_epic\_depop", 30\*60\*1000 • spawn2 #Chaos\_Elemental · 86174, 0, 0, 8877, 363.5, 1158, 0 |
| event\_enter · 8>10>16 | player:Class() == "Magician" → qglobals\["mage\_epic"\] == "10" and qglobals\["mage\_epic\_dl"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(86174) → otherwise | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/%2523mage_trap.lua#L17) glows, staff |
| event\_timer · 24 | e.timer=="mage\_epic\_depop" | stop\_timer "mage\_epic\_depop" • depop\_all 86174 |

## I01221

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · - | — | set\_timer "spires", 10 \* 1000 |
| event\_enter\_zone · - | — | SetGlobal "nexus\_dreadlands", "0", 3, "F" |
| event\_enter\_zone · - | — | SetGlobal "spire\_dreadlands", "0", 1, "F" |
| event\_enter\_zone · 9 | qglobals.time\_terror == "1" | spawn2 Time\_Terror · 86172, 0, 0, 9699.00, 1107.00, 2332.00, 0 |
| event\_enter\_zone · 14 | qglobals\["mage\_epic"\] ~= nil and qglobals\["mage\_epic"\] == "10" | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/player.lua#L15) begins, staff, glow |
| event\_timer · 22 | e.timer == "spires" and qglobals.nexus\_dreadlands == "1" and qglobals.spire\_dreadlands == "1" and NPC:HasItem(19720) | NukeItem Spire Stone #19720 • SetGlobal "nexus\_dreadlands", "0", 3, "F" • SetGlobal "spire\_dreadlands", "0", 1, "F" • MovePC 152, 0.00, 0.00, -30.25, 360 |
| event\_timer · 29 | e.timer == "spires" and qglobals.nexus\_dreadlands == "1" and qglobals.spire\_dreadlands == "1" and not NPC:HasItem(19720) | [L30 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/player.lua#L30) Luclin, component, correct, travel · directions |
| event\_loot · 35>37>38 | NPC:Class() == "Magician" and e.item.ID == 19444 and e.corpse.NPCTypeID == 86174 → qglobals\["mage\_epic"\] ~= nil and qglobals\["mage\_epic"\] == "10" → qglobals\["mage\_chest\_dl"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "mage\_chest\_dl", "1", 5, "F" |

## I01217

**Veltar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Veltar.lua)

NPC candidates 86092

**Inputs** · hail / tynnonium shackle / three virtues / patience / agility / peace of mind

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Veltar.lua#L9) Leave, company, looking, beaten, bracer, though · standing |
| event\_say · 10 | e.message:findi("tynnonium shackle") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Veltar.lua#L11) \[three virtues\] · Tynn, Cazic, Thule's, accomplish, important, becoming, virtues, needed · directions |
| event\_say · 12 | e.message:findi("three virtues") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Veltar.lua#L13) \[patience / agility / peace of mind\] · Patience, Agility, Without, Peace, Grandmaster, concentrate, opportunity, important, returning, situation · conflict |
| event\_say · 14 | e.message:findi("patience") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Veltar.lua#L15) Patience, Seek, Master, Rinmark, greatest, tested, trial, whom · directions |
| event\_say · 16 | e.message:findi("agility") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Veltar.lua#L17) Grandmaster, Glox, Ask, agility, provide, tested, swift, trial |
| event\_say · 18 | e.message:findi("peace of mind") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Veltar.lua#L19) Kaesora, Show, decipher, clarity, library, solving, keeper · directions |
| event\_trade · 25 | Mark of Agility #7879 + Mark of Patience #7880 + Mark of Clarity #7881 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadlands/Veltar.lua#L26) Cazic, Thule, finally, receive, longer, final, fists • SummonItem Shackle of Tynnonium #4199 • AddEXP 60000 • Faction Swift Tails #444 100 • Faction Legion of Cabilis #441 25 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

