# Ssraeshza Temple · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a glyph covered serpent](#i06869) · [a rune covered serpent](#i06870) · [A Shissar Ghost](#i06882) · [A shissar phantom](#i06883) · [A shissar wraith](#i06884) · [A Soriz Imitator](#i06857) · [Blood of Ssraeshza](#i06858) · [cursed controller](#i06871) · [cursed eight](#i06872) · [cursed five](#i06873) · [cursed four](#i06874) · [cursed nine](#i06875) · [cursed one](#i06876) · [cursed seven](#i06877) · [cursed six](#i06878) · [cursed ten](#i06879) · [cursed three](#i06880) · [cursed two](#i06881) · [Elder Glanoxx](#i06885) · [EmpCycle](#i06859) · [Emperor Ssraeshza](#i06860) · [keycheck](#i06897) · [Rhag-Mozdezh](#i06861) · [Rhag-Zhezum](#i06862) · [Rhozth Ssrakezh](#i06863) · [Rhozth Ssravizh](#i06864) · [Shissar broodlings](#i06886) · [Ssraeshzian Blood Golem](#i06865) · [Ssraezsha](#i06887) · [Taskmaster Kavamezh](#i06888) · [Taskmaster Keuzozh](#i06889) · [Taskmaster Mikazha](#i06890) · [Taskmaster Revan-Kezh](#i06891) · [Taskmaster Vezhkah](#i06892) · [Taskmaster Zerumaz](#i06893) · [Taskmaster Zhe-Vozh](#i06894) · [Vyzh-dra the Banished](#i06866) · [Vyzh-dra the Cursed](#i06867) · [Vyzh-dra the Exiled](#i06868) · [Warden Mekuzh](#i06895) · [Xerkizh The Creator](#i06896)

## I06869

**a glyph covered serpent** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523a_glyph_covered_serpent.lua)

NPC candidates 162261

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523a_glyph_covered_serpent.lua#L2) burning, temple, decay, fills, halls |
| event\_spawn · - | — | set\_timer "depop", 30 \* 60 \* 1000 |
| event\_timer · 18 | e.timer == "depop" | depop |
| event\_death\_complete · - | — | signal #cursed\_controller · 162255, 1 |
| event\_death\_complete · - | — | set\_global "glyphed\_dead", "1", 3, "D3" |

## I06870

**a rune covered serpent** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523a_rune_covered_serpent.lua)

Empty file. No dialogue inferred.

## I06882

**A Shissar Ghost** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/A_Shissar_Ghost.lua)

NPC candidates 162259

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell 2904, NPC.Target.ID • depop\_with\_timer |

## I06883

**A shissar phantom** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/A_shissar_phantom.lua)

NPC candidates 162221

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell 2903, NPC.Target.ID • depop\_with\_timer |

## I06884

**A shissar wraith** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/A_shissar_wraith.lua)

NPC candidates 162210

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 1800 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I06857

**A Soriz Imitator** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523A_Soriz_Imitator.lua)

NPC candidates 162185

**Inputs** · are you aida \| EnchPre \| 1 / bloodgill mimic \| EnchPre \| 1 / what tome \| EnchPre \| 1 / where \| EnchPre \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:Class() == "Enchanter" → e.message:findi("are you aida") and qglobals\["EnchPre"\] == "1" | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523A_Soriz_Imitator.lua#L6) question |
| event\_say · 4>7 | player:Class() == "Enchanter" → e.message:findi("bloodgill mimic") and qglobals\["EnchPre"\] == "1" | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523A_Soriz_Imitator.lua#L8) closely, guarded, learned, better, things |
| event\_say · 4>9 | player:Class() == "Enchanter" → e.message:findi("what tome") and qglobals\["EnchPre"\] == "1" | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523A_Soriz_Imitator.lua#L10) knowledge, contains, juncture, believe, failed |
| event\_say · 4>11 | player:Class() == "Enchanter" → e.message:findi("where") and qglobals\["EnchPre"\] == "1" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523A_Soriz_Imitator.lua#L12) Shissar, retrieve, believe, wanders, temple, order |
| event\_trade · 20 | qglobals\["EnchPre"\] == "1" and ? #54313 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523A_Soriz_Imitator.lua#L21) Unfortunately, Rilgor, translating, remarkable, anything, decipher, language · directions • SummonItem ? #52947 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06858

**Blood of Ssraeshza** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Blood_of_Ssraeshza.lua)

NPC candidates 162189

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 Ssraezsha · 162280, 0, 0, 625, -356, 403, 0 • spawn2 Ssraezsha · 162280, 0, 0, 689, -356, 403, 0 • spawn2 Ssraezsha · 162280, 0, 0, 689, -293, 403, 0 • spawn2 Ssraezsha · 162280, 0, 0, 625, -293, 403, 0 |
| event\_death\_complete · - | — | signal #EmpCycle · 162260, 1 |

## I06871

**cursed controller** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523cursed_controller.lua)

Empty file. No dialogue inferred.

## I06872

**cursed eight** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523cursed_eight.lua)

Empty file. No dialogue inferred.

## I06873

**cursed five** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523cursed_five.lua)

Empty file. No dialogue inferred.

## I06874

**cursed four** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523cursed_four.lua)

Empty file. No dialogue inferred.

## I06875

**cursed nine** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523cursed_nine.lua)

Empty file. No dialogue inferred.

## I06876

**cursed one** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523cursed_one.lua)

Empty file. No dialogue inferred.

## I06877

**cursed seven** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523cursed_seven.lua)

Empty file. No dialogue inferred.

## I06878

**cursed six** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523cursed_six.lua)

Empty file. No dialogue inferred.

## I06879

**cursed ten** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523cursed_ten.lua)

Empty file. No dialogue inferred.

## I06880

**cursed three** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523cursed_three.lua)

Empty file. No dialogue inferred.

## I06881

**cursed two** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523cursed_two.lua)

Empty file. No dialogue inferred.

## I06885

**Elder Glanoxx** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Elder_Glanoxx.lua)

Empty file. No dialogue inferred.

## I06859

**EmpCycle** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523EmpCycle.lua)

Empty file. No dialogue inferred.

## I06860

**Emperor Ssraeshza** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Emperor_Ssraeshza_.lua)

Empty file. No dialogue inferred.

## I06897

**keycheck** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/keycheck.lua)

Empty file. No dialogue inferred.

## I06861

**Rhag-Mozdezh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Rhag-Mozdezh.lua)

Empty file. No dialogue inferred.

## I06862

**Rhag-Zhezum** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Rhag-Zhezum.lua)

Empty file. No dialogue inferred.

## I06863

**Rhozth Ssrakezh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Rhozth_Ssrakezh.lua)

Empty file. No dialogue inferred.

## I06864

**Rhozth Ssravizh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Rhozth_Ssravizh.lua)

Empty file. No dialogue inferred.

## I06886

**Shissar broodlings** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Shissar_broodlings.lua)

NPC candidates 162199

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell 2902, NPC.Target.ID • depop\_with\_timer |

## I06865

**Ssraeshzian Blood Golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Ssraeshzian_Blood_Golem.lua)

NPC candidates 162064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 Ssraezsha · 162280, 0, 0, 625, -356, 403, 0 • spawn2 Ssraezsha · 162280, 0, 0, 689, -356, 403, 0 • spawn2 Ssraezsha · 162280, 0, 0, 689, -293, 403, 0 • spawn2 Ssraezsha · 162280, 0, 0, 625, -293, 403, 0 |
| event\_death\_complete · - | — | signal #EmpCycle · 162260, 1 |

## I06887

**Ssraezsha** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Ssraezsha.lua)

NPC candidates 162280

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 60, NPC.X + 60, NPC.Y - 60, NPC.Y + 60, NPC.Z - 20, NPC.Z + 40 |
| event\_spawn · - | — | set\_timer 'depop', 3600 \* 1000 |
| event\_enter · - | — | CastSpell 2076, player.ID, 0, 1 |
| event\_timer · 11 | e.timer == 'depop' | depop |

## I06888

**Taskmaster Kavamezh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Taskmaster_Kavamezh.lua)

Empty file. No dialogue inferred.

## I06889

**Taskmaster Keuzozh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Taskmaster_Keuzozh.lua)

Empty file. No dialogue inferred.

## I06890

**Taskmaster Mikazha** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Taskmaster_Mikazha.lua)

Empty file. No dialogue inferred.

## I06891

**Taskmaster Revan-Kezh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Taskmaster_Revan-Kezh.lua)

Empty file. No dialogue inferred.

## I06892

**Taskmaster Vezhkah** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Taskmaster_Vezhkah.lua)

Empty file. No dialogue inferred.

## I06893

**Taskmaster Zerumaz** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Taskmaster_Zerumaz.lua)

Empty file. No dialogue inferred.

## I06894

**Taskmaster Zhe-Vozh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Taskmaster_Zhe-Vozh.lua)

Empty file. No dialogue inferred.

## I06866

**Vyzh-dra the Banished** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Vyzh-dra_the_Banished.lua)

Empty file. No dialogue inferred.

## I06867

**Vyzh-dra the Cursed** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Vyzh-dra_the_Cursed.lua)

NPC candidates 162206

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 1800 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |
| event\_slay · - | — | [L23 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Vyzh-dra_the_Cursed.lua#L23) Vyzh-dra, Cursed, coming, shouts, gods, next |
| event\_death\_complete · - | — | [L27 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Vyzh-dra_the_Cursed.lua#L27) Vyzh-dra, Cursed, shouts, true · conflict |
| event\_death\_complete · - | — | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Vyzh-dra_the_Cursed.lua#L28) horrific, vanishes, crashes, quickly, ground |
| event\_death\_complete · - | — | signal #cursed\_controller · 162255, 3 |

## I06868

**Vyzh-dra the Exiled** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/%2523Vyzh-dra_the_Exiled.lua)

NPC candidates 162232

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 30 \* 60 \* 1000 |
| event\_timer · 17 | e.timer == "depop" | depop |
| event\_death\_complete · - | — | signal #cursed\_controller · 162255, 2 |
| event\_death\_complete · - | — | set\_global "exiled\_dead", "1", 3, "D3" |

## I06895

**Warden Mekuzh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Warden_Mekuzh.lua)

Empty file. No dialogue inferred.

## I06896

**Xerkizh The Creator** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ssratemple/Xerkizh_The_Creator.lua)

Empty file. No dialogue inferred.

