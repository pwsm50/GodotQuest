# Surefall Glade · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a poacher](#q04054) · [Arrivae Valleren](#q04022) · [Bren Treeclimber](#q04023) · [Corun Finisc](#q04024) · [Durvinna Barkkis](#q04025) · [Errin Pinewhisper](#q04026) · [Frannie](#q04027) · [Frenway Marthank](#q04028) · [Gerael Woodone](#q04029) · [Gillarian Naelev](#q04030) · [Grathin Nilm](#q04031) · [Gurrin Nitestorm](#q04032) · [Hager Sureshot](#q04033) · [Jarse Kedison](#q04034) · [Jhaya Wyndrunner](#q04035) · [Krystal Aspen](#q04036) · [Larsk Juton](#q04037) · [Lerian Wyndrunner](#q04038) · [Mammoth](#q04039) · [Merdan Fleetfoot](#q04040) · [Merona Castekin](#q04041) · [Niera Farbreeze](#q04042) · [Poacher](#q04043) · [Qomber Roblen](#q04044) · [Raken](#q04045) · [Ran Walker](#q04046) · [Sallah](#q04047) · [Salmekia Treherth](#q04048) · [Sequea Erthinon](#q04049) · [Sivina Lutewhisper](#q04050) · [Talym Shoontar](#q04051) · [Te-Anara](#q04052) · [Vesteri Nomanoi](#q04053)

## Q04054

**a poacher** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/a_poacher.lua)

NPC candidates 3044

**Inputs** · hail

Source text matches [T03806](../../zones/qrg/t-qrg.md#t03806). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04022

**Arrivae Valleren** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Arrivae_Valleren.lua)

NPC candidates 3009

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03774](../../zones/qrg/t-qrg.md#t03774). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04023

**Bren Treeclimber** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Bren_Treeclimber.lua)

NPC candidates 3027

**Inputs** · hail / poacher / millers / mammoth / talym

Source text matches [T03775](../../zones/qrg/t-qrg.md#t03775). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04024

**Corun Finisc** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Corun_Finisc.lua)

NPC candidates 3022

**Inputs** · hail / inhabitants / tunare / destroy / crook / gnolls / reward / sabertooths / leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03776](../../zones/qrg/t-qrg.md#t03776). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04025

**Durvinna Barkkis** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Durvinna_Barkkis.lua)

NPC candidates 3007

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03777](../../zones/qrg/t-qrg.md#t03777). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04026

**Errin Pinewhisper** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua)

NPC candidates 3041

**Inputs** · hail / sturdy outfit / boots / bracer / cap / gloves / leggings / sleeves / tunic / silk thread / issue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L4) \[sturdy outfit\] · Surefall, Glade, Errin, Pinewhisper, Ranger, Karana, Storm, Lord, Tunare, worshipers, dangerous, instruct, prepared, residing · directions, greeting |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sturdy outfit") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L6) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic / issue\] · Norrath, Pine, Scout, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, assistance, depending, materials, outfitted · question • SummonCursorItem Curing Kit #17125 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L9) \[silk thread\] · Pine, Scout, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, whiskered, whiskers, combine • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L12) \[silk thread\] · Pine, Scout, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, necessary, whiskers, combine, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L15) \[silk thread\] · Pine, Scout, Cap, Curing, Kit, Tattered, Coif, Pattern, components, necessary, whiskered, combine, require • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gloves") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L18) \[silk thread\] · Pine, Scout, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, whiskered, whiskers, combine • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("leggings") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L21) \[silk thread\] · Pine, Scout, Leggings, Curing, Kit, Tattered, Pant, Pattern, components, necessary, whiskered, combine, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeves") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L24) \[silk thread\] · Pine, Scout, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, require • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 2>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunic") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L27) \[silk thread\] · Pine, Scout, Tunic, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, require • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("silk thread") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L30) Silk, spiderling, together, created, sewing, thread |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("issue") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L32) Surefall, Glade, Qeynos, Hills, Yollis, Jenkin, Western, Plains, Karana, Jaggedpine, Treefolk, retribution, discovered, identified · request, directions |
| event\_trade · 40 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Yollis Jenkin's Head #19949 | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L41) Jaggedpine, Treefolk, dedication, sharpening, unfamiliar, finishing, sharpened · request, gratitude, conflict • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 2 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -2 • Faction Guards of Qeynos #262 1 • QuestReward Rusty Pine Scout Sword #19950 · exp 1000 |
| event\_trade · 49 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Sharpened Pine Scout Sword #20104 + Gnoll Fang #13915 + Large King Snake Skin #19945 | [L50 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Errin_Pinewhisper.lua#L50) luminescent, attaches, fashions, polishes, polish • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 1 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -1 • Faction Guards of Qeynos #262 1 • QuestReward Pine Scout Longsword #20263 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04027

**Frannie** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frannie.lua)

NPC candidates 3020

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03779](../../zones/qrg/t-qrg.md#t03779). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04028

**Frenway Marthank** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua)

NPC candidates 3021

**Inputs** · hail / bayle list / toe.\* bayle list / mammoth / bad news / antonius / leader / poacher / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L3) \[bad news\] · melancholy, stranger, brought, excuse, sorrow · greeting |
| event\_say · 4 | e.message:findi("bayle list") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L5) \[Antonius Bayle\] · Bayle, List, Antonius, property, betray, refuse, return, known · request, standing |
| event\_say · 6 | e.message:findi("toe.\* bayle list") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L7) \[Bayle List / Mammoth\] · Bayle, List, Mammoth, inside, beast, belly, gone, lies |
| event\_say · 8 | e.message:findi("mammoth") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L9) Mammoth, Protector, Pine, Kill, approached, swallowed, inhabits, forbid, inside · request, hunt, directions |
| event\_say · 10 | e.message:findi("bad news") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L11) unfortunate, protecting, territory, accident, devoured · standing, question |
| event\_say · 12 | e.message:findi("antonius") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L13) Antonius, Bayle, childhood, entrusted, explained, gibberish, friends |
| event\_say · 14 | e.message:findi("leader") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L15) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 16 | e.message:findi("poacher") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L17) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 18 | e.message:findi("druid guild") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L19) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 20 | e.message:findi("forge") or e.message:findi("oven") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L21) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 22 | e.message:findi("armor") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L23) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 24 | e.message:findi("qeynos") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L25) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 26 | e.message:findi("bank") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L27) Qeynos, Hold, people, among, vault |
| event\_say · 28 | e.message:findi("talym") or e.message:findi("shoontar") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L29) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 30 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L31) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 32 | e.message:findi("tunarbos") | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L33) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |
| event\_trade · 40 | Bayle List II #18809 + Mammoths Hide #13912 | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Frenway_Marthank.lua#L41) Mammoth's, satisfied, sight, feel, hide · gratitude · variable • Faction Protectors of Pine #302 5 • Faction Jaggedpine Treefolk #272 1 • Faction Sabertooths of Blackburrow #306 -1 • Faction Guards of Qeynos #262 1 • QuestReward Bayle List II #18809 · XP 500 · coin 0c 6s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04029

**Gerael Woodone** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua)

NPC candidates 3034

**Inputs** · hail / deliver a flask / Jale Phlintoes / Unkempt Druid / leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L3) \[deliver a flask\] · Plains, Karana, adventurer, adventure, testifies, yourself, deliver · request · variable |
| event\_say · 4>5 | e.message:findi("deliver a flask") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L6) Plains, Karana, Linaya, Sowlin, Highpass, Hold, Farewell, alongside, delivery, nitrates, splendid, stronger · request, directions, trade • SummonCursorItem Flask of Nitrates #13945 |
| event\_say · 4>8 | e.message:findi("deliver a flask") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L9) Jaggedpine, Treefolk, appreciate, important, allowing, matters, handle · gratitude, standing |
| event\_say · 4>10 | e.message:findi("deliver a flask") → otherwise | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L11) Jaggedpine, Treefolk, Begone, residents, measures, drastic, forced, forest · standing |
| event\_say · 13 | e.message:findi("Jale Phlintoes") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L14) Jale, Phlintoes, Jaggedpine, Treefolk, Young, Unfortunate, activities, conflicts, somewhere, terrorist, orphaned · trade |
| event\_say · 15 | e.message:findi("Unkempt Druid") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L16) \[Jale Phlintoes\] · Unkempt, Druids, Jale, Phlintoes, Citizens, Tunare's, transgressions, coordinates, lumbermills, understand, contorted |
| event\_say · 17 | e.message:findi("leader") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L18) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 19 | e.message:findi("poacher") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L20) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 21 | e.message:findi("mammoth") or e.message:findi("cave") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L22) information, secret, best, kept |
| event\_say · 23 | e.message:findi("druid guild") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L24) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 25 | e.message:findi("forge") or e.message:findi("oven") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L26) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 27 | e.message:findi("armor") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L28) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 29 | e.message:findi("qeynos") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L30) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 31 | e.message:findi("bank") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L32) Qeynos, Hold, people, among, vault |
| event\_say · 33 | e.message:findi("talym") or e.message:findi("shoontar") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L34) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 35 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L36) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 37 | e.message:findi("tunarbos") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L38) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |
| event\_trade · 45 | player:GetFactionValue(NPC) \>= -500 and A Tattered Cloth Note #18911 | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L46) \[they are trying to kill him\] · Qeynos, Ambassador, Gash, Captain, Tillin, Guard, danger, inform, trying, kill, note · hunt, directions, warning • Faction Jaggedpine Treefolk #272 15 • Faction Protectors of Pine #302 3 • Faction QRG Protected Animals #343 2 • Faction Unkempt Druids #324 -3 • Faction Guards of Qeynos #262 2 • QuestReward A Tattered Cloth Note #18912 · XP 10 · coin 0c math.random(10)s math.random(10)g 0p |
| event\_trade · 54 | player:GetFactionValue(NPC) \>= -500 and Black Wood Chip #12141 | [L55 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gerael_Woodone.lua#L55) Unkempt, Druids, Jaggedpine, watchful, bravery, defense, alive, keep · request • Faction Protectors of Pine #302 20 • Faction Jaggedpine Treefolk #272 5 • Faction QRG Protected Animals #343 3 • Faction Unkempt Druids #324 -5 • Faction Guards of Qeynos #262 3 • QuestReward pool Rusty Short Sword #5013 \| Rusty Axe #5014 \| Rusty Scythe #5015 \| Rusty Broad Sword #5016 \| Minotaur Battle Axe #5017 \| Pick #5018 \| Rusty Long Sword #5019 \| Rusty Battle Axe #5020 \| Rusty Scimitar #5021 \| Rusty Bastard Sword #5022 \| Rusty Two Handed Sword #5023 \| Rusty Halberd #5024 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04030

**Gillarian Naelev** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gillarian_Naelev.lua)

NPC candidates 3025

**Inputs** · hail / poaching / join the hunt / master poacher / leader / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / chanda \| baobob \| miller / tunarbos

Source text matches [T03782](../../zones/qrg/t-qrg.md#t03782). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04031

**Grathin Nilm** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Grathin_Nilm.lua)

NPC candidates 3036

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03783](../../zones/qrg/t-qrg.md#t03783). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04032

**Gurrin Nitestorm** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Gurrin_Nitestorm.lua)

NPC candidates 3014

**Inputs** · hail / duty / barricade / guide

Source text matches [T03784](../../zones/qrg/t-qrg.md#t03784). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04033

**Hager Sureshot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Hager_Sureshot.lua)

NPC candidates 3032

**Inputs** · hail / abide by the laws / mammoth / tunare / talym shoontar / wish to collect.\* bounty / brothers to the east / leader / poacher / druid guild / forge \| oven / armor / qeynos / bank / chanda \| baobob \| miller / tunarbos

Source text matches [T03785](../../zones/qrg/t-qrg.md#t03785). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04034

**Jarse Kedison** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Jarse_Kedison.lua)

NPC candidates 3043

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03786](../../zones/qrg/t-qrg.md#t03786). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04035

**Jhaya Wyndrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Jhaya_Wyndrunner.lua)

NPC candidates 3015

**Inputs** · hail / time.\* precious / jade studded / items / how to make / black rawhide tunic / Polished Jade Stones / stolen pouches / Greshvoule / cured panther hide / gifts of the forest / wisps of potameid hair / trying / shadowjade circlet / blackened mithril chain

Source text matches [T03787](../../zones/qrg/t-qrg.md#t03787). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04036

**Krystal Aspen** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Krystal_Aspen.lua)

NPC candidates 3026

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03788](../../zones/qrg/t-qrg.md#t03788). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04037

**Larsk Juton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Larsk_Juton.lua)

NPC candidates 3024

**Inputs** · hail / sabertooth / pact / halt.\* meeting / assist.\* extermination of.\* gnoll brewer / blackburrow stout / Cloak of Jaggedpine / leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03789](../../zones/qrg/t-qrg.md#t03789). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04038

**Lerian Wyndrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Lerian_Wyndrunner.lua)

NPC candidates 3016

**Inputs** · hail / leggings / needed components / spool of moss thread / sharktooth sleeves / more must i do / mithril fern boots / bracer / braids of pine / forest woven gloves / blackened mithril netting

Source text matches [T03790](../../zones/qrg/t-qrg.md#t03790). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04039

**Mammoth** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Mammoth.lua)

NPC candidates 3050

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Regurgitonic #12139 | Faction QRG Protected Animals #343 1 • Faction Protectors of Pine #302 1 • Faction Jaggedpine Treefolk #272 1 • Faction Karana Bandits #366 -1 • QuestReward Bayle List II #18809 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04040

**Merdan Fleetfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Merdan_Fleetfoot.lua)

NPC candidates 3017

**Inputs** · hail / niera

Source text matches [T03792](../../zones/qrg/t-qrg.md#t03792). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04041

**Merona Castekin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Merona_Castekin.lua)

NPC candidates 3023

**Inputs** · hail / brother / leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03793](../../zones/qrg/t-qrg.md#t03793). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04042

**Niera Farbreeze** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Niera_Farbreeze.lua)

NPC candidates 3018

**Inputs** · tune \| humming / always there / speckled flecked dust / giving it up

Source text matches [T03794](../../zones/qrg/t-qrg.md#t03794). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04043

**Poacher** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Poacher.lua)

NPC candidates 3045

**Inputs** · hail

Source text matches [T03795](../../zones/qrg/t-qrg.md#t03795). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04044

**Qomber Roblen** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Qomber_Roblen.lua)

NPC candidates 3011

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03796](../../zones/qrg/t-qrg.md#t03796). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04045

**Raken** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Raken.lua)

NPC candidates 3008

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03797](../../zones/qrg/t-qrg.md#t03797). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04046

**Ran Walker** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Ran_Walker.lua)

NPC candidates 3005

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03798](../../zones/qrg/t-qrg.md#t03798). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04047

**Sallah** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Sallah.lua)

NPC candidates 3010

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03799](../../zones/qrg/t-qrg.md#t03799). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04048

**Salmekia Treherth** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua)

NPC candidates 3037

**Inputs** · hail / suit of clothing / glove / boot / bracer / cap / legging / sleeve / tunic / silk thread / task / bloodsabers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L4) \[suit of clothing\] · Surefall, Glade, Jaggedpine, Treefolk, Karana, Storm, Lord, Tunare, Mother, Gnolls, protection, worshipers, clothing, comfort · greeting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("suit of clothing") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L6) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic / task\] · Curing, Kit, Pine, Druid, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, construction, different, materials · question • SummonCursorItem Curing Kit #17125 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L9) \[silk thread\] · Pine, Druid, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, whiskers, combine, leather • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L12) \[silk thread\] · Pine, Druid, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, whiskered, whiskers, combine • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L15) \[silk thread\] · Pine, Druid, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, necessary, whiskers, combine, leather • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L18) \[silk thread\] · Pine, Druid, Cap, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, leather • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("legging") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L21) \[silk thread\] · Pine, Druid, Leggings, Curing, Kit, Tattered, Pant, Pattern, components, necessary, whiskered, combine, leather • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L24) \[silk thread\] · Pine, Druid, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, leather • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 2>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunic") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L27) \[silk thread\] · Pine, Druid, Tunic, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, leather • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("silk thread") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L30) Silk, spiderling, together, created, sewing, thread |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("task") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L32) \[Bloodsabers\] · Although, City, Qeynos, Karanas, Even, Jaggedpine, Treefolk, Bertoxxulous, Bloodsabers, individuals, constantly, despicable, needlessly, worshipers · directions |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bloodsabers") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L34) Bloodsabers, Qeynos, Hills, Plains, Karana, Recently, Bloodsaber, Surefall, Glade, accordingly, responsible, atrocities, attempting, discovered · request, directions |
| event\_say · 36>37 | otherwise → e.message:findi("hail") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L38) Surefall, Glade, Jaggedpine, Treefolk, Karana, Storm, Lord, Tunare, Mother, worshipers, welcome, druids, living, people · greeting · variable |
| event\_trade · 46 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Bloodsaber Defilers Head #20268 | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L47) Rusty, Pine, Druid, Scimitar, Sharpened, Gnoll, Fang, Large, King, Snake, Skin, sharpening, unfamiliar, creatures · request, standing • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 2 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -2 • Faction Guards of Qeynos #262 1 • QuestReward Rusty Pine Druid Scimitar #20258 · exp 1000 |
| event\_trade · 55 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Sharp Pine Druid Scimitar #20259 + Gnoll Fang #13915 + Large King Snake Skin #19945 | [L56 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Salmekia_Treherth.lua#L56) luminescent, attaches, fashions, polishes, polish • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 1 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -1 • Faction Guards of Qeynos #262 1 • QuestReward Pine Druid Scimitar #20265 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04049

**Sequea Erthinon** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Sequea_Erthinon.lua)

NPC candidates 3033

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03801](../../zones/qrg/t-qrg.md#t03801). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04050

**Sivina Lutewhisper** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Sivina_Lutewhisper.lua)

NPC candidates 3006

**Inputs** · hail / mail \| deliver \| Qeynos / interested / deliver \| Qeynos

Source text matches [T03802](../../zones/qrg/t-qrg.md#t03802). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04051

**Talym Shoontar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Talym_Shoontar.lua)

NPC candidates 3047

**Inputs** · hail / hager

Source text matches [T03803](../../zones/qrg/t-qrg.md#t03803). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04052

**Te-Anara** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Te-Anara.lua)

NPC candidates 3049

**Inputs** · hail / jaggedpine / great bear / wrong with mammoth / special potion / ralem / antonius / leader / poacher / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

Source text matches [T03804](../../zones/qrg/t-qrg.md#t03804). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04053

**Vesteri Nomanoi** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qrg/Vesteri_Nomanoi.lua)

NPC candidates 3038

**Inputs** · hail / favor

Source text matches [T03805](../../zones/qrg/t-qrg.md#t03805). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

