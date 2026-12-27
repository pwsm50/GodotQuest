# The Dreadlands · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Baldric Slezaf](#t00633) · [Brother Balatin](#t00634) · [gem cutter skeleton](#t00636) · [Veltar](#t00635)

## T00633

**Baldric Slezaf** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Baldric_Slezaf.lua)

NPC candidates 86097

**Inputs** · Hail / symphony / snags / pages / lute \| forpar / music / repay

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Baldric_Slezaf.lua#L4) Don't, wonderful, symphony, perform, place · greeting, question · variable |
| event\_say · 5 | e.message:findi("symphony") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Baldric_Slezaf.lua#L6) remembered, symphony, however, perform, dream |
| event\_say · 7 | e.message:findi("snags") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Baldric_Slezaf.lua#L8) Several, Maestro, However, discovered, beautiful, traveling, feelings, maestro' |
| event\_say · 9 | e.message:findi("pages") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Baldric_Slezaf.lua#L10) 24, 25, Without, Forpar, Fizfla, instrument, searching, symphony, crafted, finally |
| event\_say · 11 | e.message:findi("lute") or e.message:findi("forpar") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Baldric_Slezaf.lua#L12) Forpar, Fizfla, Anon, instruments, instrument, eccentric, enchanted, concerts · directions |
| event\_say · 13 | e.message:findi("music") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Baldric_Slezaf.lua#L14) destroyed, missing, across, sheets, spread · request, directions |
| event\_say · 15 | e.message:findi("repay") | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Baldric_Slezaf.lua#L16) Baldric, recognition, fantastic, wonderful, haunting, scabbard |
| event\_trade · 23 | Maestro's Symphony Page 24 Top #20376 + Maestro's Symphony Page 24 Bottom #20383 + Maestro's Symphony Page 25 #20377 + Mystical Lute #20538 | [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Baldric_Slezaf.lua#L24) gratitude, mystical, symphony, shocked, likes · request, gratitude · variable • QuestReward Singing Short Sword #20542 · XP 350000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00634

**Brother Balatin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Brother_Balatin.lua)

NPC candidates 86136

**Inputs** · hail / lost circle / true drape

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Brother_Balatin.lua#L4) \[follow\] · materializes, transparent, discipline, corpses, follow · question |
| event\_say · 5 | e.message:findi("lost circle") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Brother_Balatin.lua#L6) \[true drape\] · Tunaria, brothers, arrival, decades, rebirth, circle · directions, gratitude |
| event\_say · 7 | e.message:findi("true drape") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Brother_Balatin.lua#L8) Seek, Taken, Iksar, Vistrei, brotherhood, dawning, broken, master, flute · directions |
| event\_trade · - | — | [L14 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Brother_Balatin.lua#L14) correct, forever, items, lost |
| event\_trade · 16 | A Metal Pipe #12979 + A Metal Pipe #12980 + Robe of the Lost Circle #12256 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Brother_Balatin.lua#L17) materializes, existence, skeleton, holds, arms • QuestReward Robe of the Whistling Fists #12970 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 19 | Ancient Thin Flute #12429 | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Brother_Balatin.lua#L20) Flute, Zan, another, quickly, ribcage, stashes, inside • spawn2 #Brother\_Balatin · 86004, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00636

**gem cutter skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/gem_cutter_skeleton.lua)

NPC candidates 86119

**Inputs** · Hail / green gem / dufrenite

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/gem_cutter_skeleton.lua#L8) carelessly, fleshless, breaking, greeting, slipping • DoAnim 39 • set\_timer "distracted", 2000 |
| event\_say · 10 | e.message:findi("green gem") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/gem_cutter_skeleton.lua#L11) \[dufrenite\] · Jade, dufrenite, greenest, amongst, brittle, emerald · directions |
| event\_say · 12 | e.message:findi("dufrenite") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/gem_cutter_skeleton.lua#L13) dufrenite, replace, break, made · directions |
| event\_trade · 19 | Dufrenite #10073 | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/gem_cutter_skeleton.lua#L20) sparkle, eyes, hand • [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/gem_cutter_skeleton.lua#L21) greenest, gems • [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/gem_cutter_skeleton.lua#L23) Worth, spectral, crushed, pestle, crush, dust · directions • QuestReward Dread Diamond #12946 · XP 3000 · coin 0c 0s 0g 0p • set\_timer "cutting", 4000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 30 | e.timer == "distracted" | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/gem_cutter_skeleton.lua#L32) \[green gem\] · Blast, Distracted, green • DoAnim 20 • stop\_timer "distracted" |
| event\_timer · 35 | e.timer == "cutting" | [L36 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/gem_cutter_skeleton.lua#L36) oblivious, presence, carries, cutting, gems • DoAnim 39 • stop\_timer "cutting" |

## T00635

**Veltar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Veltar.lua)

NPC candidates 86092

**Inputs** · hail / tynnonium shackle / three virtues / patience / agility / peace of mind

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Veltar.lua#L5) Leave, company, looking, beaten, bracer, though · standing |
| event\_say · 6 | e.message:findi("tynnonium shackle") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Veltar.lua#L7) \[three virtues\] · Tynn, Cazic, Thule's, accomplish, important, becoming, virtues, needed · directions |
| event\_say · 8 | e.message:findi("three virtues") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Veltar.lua#L9) \[patience / agility / peace of mind\] · Patience, Agility, Without, Peace, Grandmaster, concentrate, opportunity, important, returning, situation · conflict |
| event\_say · 10 | e.message:findi("patience") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Veltar.lua#L11) Patience, Seek, Master, Rinmark, greatest, tested, trial, whom · directions |
| event\_say · 12 | e.message:findi("agility") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Veltar.lua#L13) Grandmaster, Glox, Ask, agility, provide, tested, swift, trial |
| event\_say · 14 | e.message:findi("peace of mind") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Veltar.lua#L15) Kaesora, Show, decipher, clarity, library, solving, keeper · directions |
| event\_trade · 21 | Mark of Agility #7879 + Mark of Patience #7880 + Mark of Clarity #7881 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Veltar.lua#L22) Cazic, Thule, finally, receive, longer, final, fists • QuestReward Shackle of Tynnonium #4199 · XP 60000 · coin 0c 0s 0g 0p • Faction Swift Tails #444 100 • Faction Legion of Cabilis #441 25 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

