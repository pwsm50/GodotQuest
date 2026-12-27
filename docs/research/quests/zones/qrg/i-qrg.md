# Surefall Glade · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Bren Treeclimber](#i05752) · [Corun Finisc](#i05753) · [Errin Pinewhisper](#i05754) · [Frenway Marthank](#i05755) · [Gerael Woodone](#i05756) · [Gillarian Naelev](#i05757) · [Gurrin Nitestorm](#i05758) · [Hager Sureshot](#i05759) · [Jhaya Wyndrunner](#i05760) · [Larsk Juton](#i05761) · [Lerian Wyndrunner](#i05762) · [Mammoth](#i05763) · [Merdan Fleetfoot](#i05764) · [Merona Castekin](#i05765) · [Narwkend Falgon](#i05766) · [Niera Farbreeze](#i05767) · [player](#i05773) · [Qaelin Hailstorm](#i05768) · [Salmekia Treherth](#i05769) · [Sivina Lutewhisper](#i05770) · [TeAnara](#i05771) · [Vesteri Nomanoi](#i05772)

## I05752

**Bren Treeclimber** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Bren_Treeclimber.lua)

NPC candidates 3027

**Inputs** · hail / poacher / millers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Bren_Treeclimber.lua#L3) \[Poachers\] · Bren, Treeclimber, Protector, Pine, Surefall, Glade, Poachers, protecting, animals, beware, lives, sworn · warning, greeting · variable |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Bren_Treeclimber.lua#L5) \[Millers\] · Heh, Poachers, Millers, constantly, valuable, friends, harming, anyone · hunt, conflict, question |
| event\_say · 6 | e.message:findi("millers") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Bren_Treeclimber.lua#L7) Millers, Baobob, butchers, shelter, caught, sister, trying · question |
| event\_waypoint\_arrive · 16 | e.wp == 258 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Bren_Treeclimber.lua#L18) poachers, clear, bear, keep, mean |

## I05753

**Corun Finisc** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua)

NPC candidates 3022

**Inputs** · hail / inhabitants / tunare / destroy / crook / Sabertooths / reward / sabertooths

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L4) \[inhabitants  /  destroy\] · Corun, Finisc, Jaggedpine, Treefolk, Surefall, Glade, responsibility, inhabitants, destroy, protect, divine · hunt, directions, greeting · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L4) inhabitants • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L4) destroy · hunt |
| event\_say · 5 | e.message:findi("inhabitants") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L6) \[Tunare\] · Surefall, Glade, Tunare, brothers, children, defense, gladly, bears · conflict · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L6) Tunare |
| event\_say · 7 | e.message:findi("tunare") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L8) Tunare, Mother, creatures, protect, though, land |
| event\_say · 9 | e.message:findi("destroy") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L10) \[gnolls /  Tunare  /  crook\] · Poachers, Tunare, unprovoked, strength, attack, gnolls, needed · request, conflict · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L10) Tunare • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L10) crook |
| event\_say · 11 | e.message:findi("crook") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L12) \[Sabertooths\] · Jaggedpine, Treefolk, Sabertooths, destroying, enchanted, pleasure, recover, broken · request, hunt, question · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L12) Sabertooths |
| event\_say · 13 | e.message:findi("Sabertooths") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L14) \[reward\] · Sabertooths, Blackburrow, Surefall, Glade, Qeynos, Hills, Sabertooth, Grizzly, Falls, constantly, skulking, patrols, vicious, attack · directions, gratitude, conflict · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L14) reward · gratitude |
| event\_say · 15 | e.message:findi("reward") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L16) Jaggedpine, Treefolk, offering, remember, skulking, slaying, bounty · request, gratitude |
| event\_say · 17 | e.message:findi("sabertooths") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L18) Blackburrow, Sabertooths, regular, called, gnolls, surely, basis |
| event\_trade · 25 | Gnoll Paw #13700 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L26) tracking, poacher, filthy, little, reward · request, gratitude • Faction Protectors of Pine #302 10 • Faction Jaggedpine Treefolk #272 10 • Faction Surefall Protected Animals #343 10 • Faction Unkempt Druids #324 -30 • Faction Guards of Qeynos #262 10 • AddEXP 1500 • GiveCash 8, 9, 2, 0 |
| event\_trade · 35 | Bottom of Broken Staff #13231 + Top of Broken Staff #13232 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L36) Excellent, Jaggedpine, Crook, Tunare's, Tunare, impervious, creatures, otherwise, physical, strength · directions, conflict • SummonItem Jaggedpine Crook #13230 • Faction Protectors of Pine #302 10 • Faction Jaggedpine Treefolk #272 10 • Faction Surefall Protected Animals #343 10 • Faction Unkempt Druids #324 -10 • Faction Guards of Qeynos #262 10 • AddEXP 1500 • GiveCash copper % 10, math.floor(copper / 10) % 10, math.floor(copper / 100) % 10, math.floor(copper / 1000) |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 54 | e.wp == 3 or e.wp == 18 or e.wp == 29 | [L55 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L55) Heed, Tunare, Surefall, Glade, undisturbed, wishes, bears, leave · standing |
| event\_waypoint\_arrive · 56 | e.wp == 11 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Corun_Finisc.lua#L57) Tunare, become, glade, serve |

## I05754

**Errin Pinewhisper** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua)

NPC candidates 3041

**Inputs** · hail / sturdy outfit / boots / bracer / cap / gloves / leggings / sleeves / tunic / silk thread / issue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L6) \[sturdy outfit\] · Surefall, Glade, Errin, Pinewhisper, Ranger, Karana, Storm, Lord, Tunare, worshipers, dangerous, instruct, prepared, residing · directions, greeting |
| event\_say · 7 | e.message:findi("sturdy outfit") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L8) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic / issue\] · Norrath, Pine, Scout, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, assistance, depending, materials, outfitted · question • SummonItem Curing Kit #17125 |
| event\_say · 10 | e.message:findi("boots") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L11) \[silk thread\] · Pine, Scout, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, whiskered, whiskers, combine • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 13 | e.message:findi("bracer") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L14) \[silk thread\] · Pine, Scout, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, necessary, whiskers, combine, require • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L17) \[silk thread\] · Pine, Scout, Cap, Curing, Kit, Tattered, Coif, Pattern, components, necessary, whiskered, combine, require • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 19 | e.message:findi("gloves") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L20) \[silk thread\] · Pine, Scout, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, whiskered, whiskers, combine • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 22 | e.message:findi("leggings") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L23) \[silk thread\] · Pine, Scout, Leggings, Curing, Kit, Tattered, Pant, Pattern, components, necessary, whiskered, combine, require • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 25 | e.message:findi("sleeves") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L26) \[silk thread\] · Pine, Scout, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, require • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 28 | e.message:findi("tunic") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L29) \[silk thread\] · Pine, Scout, Tunic, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, require • SummonItem Tattered Tunic Pattern #19556 |
| event\_say · 31 | e.message:findi("silk thread") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L32) Silk, spiderling, together, created, sewing, thread |
| event\_say · 33 | e.message:findi("issue") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L34) Surefall, Glade, Qeynos, Hills, Yollis, Jenkin, Western, Plains, Karana, Jaggedpine, Treefolk, retribution, discovered, identified · request, directions |
| event\_trade · 41 | Yollis Jenkins Head #19949 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L42) Jaggedpine, Treefolk, dedication, sharpening, unfamiliar, finishing, sharpened · request, gratitude, conflict • Faction Jaggedpine Treefolk #272 30 • Faction Protectors of Pine #302 30 • Faction Surefall Protected Animals #343 30 • Faction Unkempt Druids #324 -30 • Faction Guards of Qeynos #262 30 • AddEXP 5000 • SummonItem Rusty Pine Scout Sword #19950 |
| event\_trade · 51 | Sharpened Pine Scout Sword #20104 + Gnoll Fang #13915 + Large King Snake Skin #19945 | [L52 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L52) luminescent, attaches, fashions, polishes, polish • [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Errin_Pinewhisper.lua#L53) ranger, weapon, serve, young • Faction Jaggedpine Treefolk #272 30 • Faction Protectors of Pine #302 30 • Faction Surefall Protected Animals #343 30 • Faction Unkempt Druids #324 -30 • Faction Guards of Qeynos #262 30 • AddEXP 10000 • SummonItem Pine Scout Longsword #20263 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05755

**Frenway Marthank** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Frenway_Marthank.lua)

NPC candidates 3021

**Inputs** · hail / toe needs the bayle list / bayle list / antonius bayle / mammoth / bad news

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reward\_hide · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Frenway_Marthank.lua#L6) Mammoth's, satisfied, sight, feel, hide · gratitude · variable |
| reward\_hide · - | — | Faction Protectors of Pine #302 10 |
| reward\_hide · - | — | Faction Jaggedpine Treefolk #272 10 |
| reward\_hide · - | — | Faction Sabertooths of Blackburrow #306 -30 |
| reward\_hide · - | — | Faction Guards of Qeynos #262 10 |
| reward\_hide · - | — | AddEXP 500 |
| reward\_hide · - | — | GiveCash 0, 6, 6, 0 |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Frenway_Marthank.lua#L18) \[bad news\] · melancholy, stranger, brought, excuse, sorrow · greeting |
| event\_say · 19 | e.message:findi("toe needs the bayle list") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Frenway_Marthank.lua#L20) \[Mammoth\] · Bayle, List, Mammoth, inside, beast, belly, gone, lies |
| event\_say · 21 | e.message:findi("bayle list") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Frenway_Marthank.lua#L22) \[Antonius Bayle\] · Bayle, List, Antonius, property, betray, refuse, return, known · request, standing |
| event\_say · 23 | e.message:findi("antonius bayle") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Frenway_Marthank.lua#L24) Antonius, Bayle, childhood, entrusted, explained, gibberish, friends |
| event\_say · 25 | e.message:findi("mammoth") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Frenway_Marthank.lua#L26) Mammoth, Protector, Pine, Kill, approached, swallowed, inhabits, forbid, inside · request, hunt, directions |
| event\_say · 27 | e.message:findi("bad news") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Frenway_Marthank.lua#L28) unfortunate, protecting, territory, accident, devoured · standing, question |
| event\_trade · 35 | Bayle List II #18809 + Mammoth's Hide #13912 | reward\_hide reward\_hide e • SummonItem Bayle List II #18809 |
| event\_trade · 38 | Mammoth's Hide #13912 | reward\_hide reward\_hide e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05756

**Gerael Woodone** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gerael_Woodone.lua)

NPC candidates 3034

**Inputs** · hail / deliver a flask / Jale Phlintoes / Unkempt Druid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gerael_Woodone.lua#L4) \[deliver a flask\] · Plains, Karana, adventurer, adventure, testifies, yourself, deliver · request · variable |
| event\_say · 5 | e.message:findi("deliver a flask") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gerael_Woodone.lua#L6) Plains, Karana, Linaya, Sowlin, Highpass, Hold, Farewell, alongside, delivery, nitrates, splendid, stronger · request, directions, trade • SummonItem Flask of Nitrates #13945 |
| event\_say · 8 | e.message:findi("Jale Phlintoes") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gerael_Woodone.lua#L9) Jale, Phlintoes, Jaggedpine, Treefolk, Young, Unfortunate, activities, conflicts, somewhere, terrorist, orphaned · trade |
| event\_say · 10 | e.message:findi("Unkempt Druid") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gerael_Woodone.lua#L11) \[Jale Phlintoes\] · Unkempt, Druids, Jale, Phlintoes, Citizens, Tunare's, transgressions, coordinates, lumbermills, understand, contorted |
| event\_trade · 22 | Tattered Cloth Note #18911 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gerael_Woodone.lua#L24) \[they are trying to kill him\] · Qeynos, Ambassador, Gash, Captain, Tillin, Guard, danger, inform, trying, kill, note · hunt, directions, warning • SummonItem Tattered Cloth Note #18912 • Faction Protectors of Pine #302 10 • Faction Jaggedpine Treefolk #272 10 • Faction Surefall Protected Animals #343 10 • Faction Unkempt Druids #324 -30 • Faction Guards of Qeynos #262 10 • AddEXP 200 • GiveCash random\_copper, random\_silver, random\_gold, random\_planinum |
| event\_trade · 33 | Black Wood Chip #12141 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gerael_Woodone.lua#L34) Unkempt, Druids, Jaggedpine, watchful, bravery, defense, alive, keep · request • Faction Protectors of Pine #302 10 • Faction Jaggedpine Treefolk #272 10 • Faction Surefall Protected Animals #343 10 • Faction Unkempt Druids #324 -30 • Faction Guards of Qeynos #262 10 • AddEXP 200 • GiveCash random\_copper, random\_silver, random\_gold, random\_planinum |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05757

**Gillarian Naelev** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gillarian_Naelev.lua)

NPC candidates 3025

**Inputs** · hail / poaching / join the hunt / master poacher

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gillarian_Naelev.lua#L6) \[poaching\] · Surefall, Glade, poaching, welcome, friend, remind, hope · greeting |
| event\_say · 7 | e.message:findi("poaching") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gillarian_Naelev.lua#L8) \[join the hunt\] · Poaching, Protectors, Pine, inhabitants, includes, poachers, wildlife, hunting · hunt |
| event\_say · 9 | e.message:findi("join the hunt") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gillarian_Naelev.lua#L10) Surefall, Glade, Qeynos, Hills, Often, Blackburrow, Let's, especially, ourselves, poachers, lookout, mounted · request, directions |
| event\_say · 11 | e.message:findi("master poacher") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gillarian_Naelev.lua#L12) Talym, Shoontar, Hager, Sureshot, practicing, archery, collect, poacher, bounty · request, directions |
| event\_trade · 19 | Gnoll Head #13813 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gillarian_Naelev.lua#L20) Fantastic, Hager, destructive, fletchers, crafted, ourself, pleased · gratitude • SummonItem Rough Elm Recurve Bow #8803 • Faction Protectors of Pine #302 3 • Faction Jaggedpine Treefolk #272 3 • Faction Sabertooths of Blackburrow #306 -3 • Faction Guards of Qeynos #262 3 • AddEXP 6000 • GiveCash 0, 0, 7, 0 |
| event\_trade · 29 | Poacher's Head #13825 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gillarian_Naelev.lua#L30) \[master poacher\] · poachers, surfaced, cleanse, poacher, indeed • Faction Protectors of Pine #302 3 • Faction Jaggedpine Treefolk #272 3 • Faction Sabertooths of Blackburrow #306 -3 • Faction Guards of Qeynos #262 3 • AddEXP 6000 • GiveCash 0, 0, 4, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05758

**Gurrin Nitestorm** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gurrin_Nitestorm.lua)

NPC candidates 3014

**Inputs** · hail / duty / barricade / guide

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gurrin_Nitestorm.lua#L6) \[duty\] · Gurrin, Nitestorm, Rainkeeper, Jaggedpine, Tree, Folk, Aaaah, blacksmith, corruption, excitement, although, brethren · greeting |
| event\_say · 7 | e.message:findi("duty") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gurrin_Nitestorm.lua#L8) \[barricades\] · Beyond, Rainkeeper, Knights, Thunder, Rainkeeper's, Qeynos, Truly, circumstances, reunification, furthermore, opportunity, barricades · directions |
| event\_say · 9 | e.message:findi("barricade") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gurrin_Nitestorm.lua#L10) Antonious, Qeynos, Norrath, Jaggedpine, Rainkeeper's, Knowing, Tree, Folk, consideration, indefinitely, constructed, politically, boundaries |
| event\_say · 11 | e.message:findi("guide") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gurrin_Nitestorm.lua#L12) Indeed, Kaithys, intentions, overturned, fulfilled, properly, purified · request |
| event\_trade · 19 | Writ of Thunder #8908 + Silver Blade of Rot #8911 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Gurrin_Nitestorm.lua#L20) \[guide\] · Gurrin, Malvesti, Deathrot, Knight, However, incantation, corruption, carefully, although, examines • SummonItem Purified Silver Blade #8915 • Faction Residents of Jaggedpine #1597 20 • Faction Jaggedpine Treefolk #272 20 • Faction Protectors of Pine #302 20 • Faction Guards of Qeynos #262 20 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05759

**Hager Sureshot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Hager_Sureshot.lua)

NPC candidates 3032

**Inputs** · hail / abide by the laws / mammoth / tunare / talym shoontar / wish to collect the bounty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_spawn · - | — | set\_timer "repeat", 90000 |
| event\_enter · 10 | player:HasItem(18709) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Hager_Sureshot.lua#L11) Surefall, Glade, Hager, Sureshot, You're, Excuse, Read, peacefulness, addresses, inventory, training, yourself · question |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Hager_Sureshot.lua#L17) \[will abide by the laws\] · Feel, Surefall, Glade, punishment, hunting, whilst, abide, death · greeting, trade, standing, conflict, question · variable |
| event\_say · 18 | e.message:findi("abide by the laws") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Hager_Sureshot.lua#L19) \[Mammoth\] · Mammoth, Hunters, Instead, accuracy, infested, assured, flocked, heavily · directions |
| event\_say · 20 | e.message:findi("mammoth") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Hager_Sureshot.lua#L21) \[Tunare / Talym Shoontar\] · Mammoth, Tunare, Mammoth's, Jaggedpine, Even, Talym, Shoontar, profitable, infamous, presence, blessed, poacher · hunt |
| event\_say · 22 | e.message:findi("tunare") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Hager_Sureshot.lua#L23) Tunare, Mother, creatures, protect, land |
| event\_say · 24 | e.message:findi("talym shoontar") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Hager_Sureshot.lua#L25) \[wish to collect the bounty\] · Talym, Shoontar, Halas, Plains, Karana, organized, poachers, collect, parties, poacher · request, question |
| event\_say · 26 | e.message:findi("wish to collect the bounty") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Hager_Sureshot.lua#L27) That's, Spoken, Protector, Pine, Last, Talym, Shoontar, Plains, Karana, Qeynos, End, merchant, collect, hunting · request |
| event\_trade · 34 | Tattered Note #18709 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Hager_Sureshot.lua#L35) Protectors, Pine, Wear, Larsk, Juton, beautiful, welcome, defend, guild, power · directions, greeting • SummonItem Mud Stained Tunic\* #13509 • Faction Protectors of Pine #302 100 • Faction Jaggedpine Treefolk #272 25 • Faction Sabertooths of Blackburrow #306 -15 • Faction Guards of Qeynos #262 25 • AddEXP 100 |
| event\_trade · 43 | Barbarian Head #13913 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Hager_Sureshot.lua#L44) Protectors, Pine, hunting, suggest, ranger, reward, unable · gratitude, trade • SummonItem Tailored Quiver #17804 • Faction Protectors of Pine #302 10 • Faction Jaggedpine Treefolk #272 10 • Faction Sabertooths of Blackburrow #306 -30 • Faction Guards of Qeynos #262 10 • AddEXP 1000 • GiveCash 0, 11, 8, 4 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | DoAnim 9 |

## I05760

**Jhaya Wyndrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua)

NPC candidates 3015

**Inputs** · hail / jade studded / items / how to make / black rawhide tunic / Polished Jade Stones / stolen pouches / Greshvoule / cured panther hide / gifts of the forest / wisps of potameid hair / trying / shadowjade circlet / blackened mithril chain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L6) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing |
| event\_say · 7 | e.message:findi("jade studded") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L8) \[items\] · Nolan, Greenwood, Unfortunately, Glade, fulfilling, necessary, friend's, interest, properly · request |
| event\_say · 9 | e.message:findi("items") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L10) \[Pouch of Polished Jade Stones / Black Rawhide Tunic\] · Pouch, Polished, Jade, Stones, Black, Rawhide, Tunic, apologize, yourself, acquire, fulfill, natural |
| event\_say · 11 | e.message:findi("how to make") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L12) \[Cured Panther Hide / Wisps of Potameid Hair\] · Cured, Panther, Hide, Wisps, Potameid, Hair, Black, Rawhide, Tunic, Nolan, appropriate, successful, materials, tailoring |
| event\_say · 13 | e.message:findi("black rawhide tunic") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L14) \[how to make\] · Jaggedpine, Black, Rawhide, Tunic, resources, nature's, yourself, embrace, fullest |
| event\_say · 15 | e.message:findi("Polished Jade Stones") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L16) \[find / stolen pouches\] · Jaggedpine, Unfortunately, exclusively, themselves, craftsman, potential, artisans · directions |
| event\_say · 17 | e.message:findi("stolen pouches") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L18) \[Greshvoule\] · Blackburrow, Jaggedpine, Forest, Qeynos, Fort, Greshvoule, establishments, individuals, maliciously, passageway, barbarous · hunt |
| event\_say · 19 | e.message:findi("Greshvoule") | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L20) Greshvoule, Callisa, Permafrost, construction, subterranean, specialized, passageway, barbarian · hunt, directions |
| event\_say · 21 | e.message:findi("cured panther hide") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L22) \[gifts of the forest\] · Elishia, Blackguard, Likely, Flawless, Panther, Hide, Lerian, specialized', arrangement, carelessly, despicable, reputation · directions, standing |
| event\_say · 23 | e.message:findi("gifts of the forest") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L24) Dew, Hatchling, woodlands, constant, foraging, generous, harming · request, directions |
| event\_say · 25 | e.message:findi("wisps of potameid hair") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L26) \[trying\] · Jaggedpine, Potameides, Norrath's, Nolan, Hatchling, Norrath, civilizations, construction, interrupted, developing, extinction |
| event\_say · 27 | e.message:findi("trying") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L28) Potameides, Queen, Nhyalia, Hatchling, Unfortunately, Potameid, Maidens, understandable, destruction, discouraged, hostility, neighbors · request, hunt, directions |
| event\_say · 29 | e.message:findi("shadowjade circlet") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L30) \[Blackened Mithril Chain\] · Cheyloh, Qeynos, Jaggedpine, Shadowjade, Weave, Vines, Moss, Blackened, Mithril, Chain, inexperienced, attempting, components, destroyed · directions |
| event\_say · 31 | e.message:findi("blackened mithril chain") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L32) Qeynos, Unfortunately, Lavastorm, Blackened, Mithril, Norrath, Nyuae, Cruel, Teir, Dal, Ocean, Tears, Retrieve, Chain · request, directions, trade |
| event\_trade · 39 | Black Rawhide Tunic #8763 + Pouch of Polished Jade Stones #8762 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L40) Excellent, Nolan, Jade, Studded, Tunic, impressed, requested, avenging, departed, exactly · request, gratitude • SummonItem Jade Studded Rawhide Tunic #8761 • Faction Residents of Jaggedpine #1597 20 • Faction Jaggedpine Treefolk #272 20 • Faction Protectors of Pine #302 20 • Faction Guards of Qeynos #262 20 • AddEXP 2000 |
| event\_trade · 48 | Shadowjade Weave #8884 + Blackened Mithril Chain #8885 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Jhaya_Wyndrunner.lua#L49) Excellent, Cheyloh, impressed, circlet, exactly, success, awaits · gratitude • SummonItem Shadowjade Circlet #8883 • Faction Residents of Jaggedpine #1597 20 • Faction Jaggedpine Treefolk #272 20 • Faction Protectors of Pine #302 20 • Faction Guards of Qeynos #262 20 • AddEXP 2000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05761

**Larsk Juton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Larsk_Juton.lua)

NPC candidates 3024

**Inputs** · hai / Sabertooths / pact / halt this meeting / assist in the extermination of the gnoll brewers / Cloak of Jaggedpin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| jaggedpine\_factions · - | — | Faction Protectors of Pine #302 10 |
| jaggedpine\_factions · - | — | Faction Jaggedpine Treefolk #272 10 |
| jaggedpine\_factions · - | — | Faction Sabertooths of Blackburrow #306 -30 |
| jaggedpine\_factions · - | — | Faction Guards of Qeynos #262 10 |
| event\_say · 13 | e.message:findi("hai") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Larsk_Juton.lua#L14) \[Sabertooths\] · Adventurer, Surefall, Glade, Jaggedpine, Sabertooths, attacking, travelers, enjoying, careful, leaving · warning, greeting |
| event\_say · 15 | e.message:findi("Sabertooths") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Larsk_Juton.lua#L16) \[pact\] · Blackburrow, Sabertooths, Qeynos, merchants, between, regular, called, gnolls |
| event\_say · 17 | e.message:findi("pact") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Larsk_Juton.lua#L18) \[halt this meeting\] · Sources, Qeynos, Sabertooths, Hills, somewhere, merchant, between, forward, meeting · directions |
| event\_say · 19 | e.message:findi("halt this meeting") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Larsk_Juton.lua#L20) Qeynos, Hills, Furgoot, Furgy, evidence, merchant, evening, killing, meeting · hunt, directions |
| event\_say · 21 | e.message:findi("assist in the extermination of the gnoll brewers") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Larsk_Juton.lua#L22) \[Cloak of Jaggedpine\] · Within, Blackburrow, Stout, During, Cloak, Jaggedpine, recovered, reported, brewers, mission, bowels · request, hunt, directions |
| event\_say · 23 | e.message:findi("Cloak of Jaggedpin") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Larsk_Juton.lua#L24) Cloak, Jaggedpine, Sabertooths, enchantments, dexterity, enchanted, increase, awarded |
| event\_trade · 31 | Gnoll Head #13309 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Larsk_Juton.lua#L32) \[assist in the extermination of the gnoll brewers\] · extermination, alliance, services, between, brewers · gratitude, conflict • SummonItem Raw-hide Tunic #2140 • jaggedpine\_factions jaggedpine\_factions e • AddEXP 1000 • GiveCash math.random(10), math.random(10), math.random(10), 0 |
| event\_trade · 38 | Blackburrow Cask #17970 + Blackburrow Cask #17970 + Blackburrow Cask #17970 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Larsk_Juton.lua#L39) Excellent, Ridding, Cloak, Jaggedpine, enchantments, certainly, planning, whatever, beasts • SummonItem Cloak of Jaggedpine #2915 • jaggedpine\_factions jaggedpine\_factions e • AddEXP 1000 • GiveCash math.random(10), math.random(10), math.random(10), math.random(10) |
| event\_trade · 45 | Tattered Note #18811 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Larsk_Juton.lua#L46) Fine, Work, Hmmm, Captain, City, Guard, Qeynos, Tillin, Whoever, Watch, looking, attend, friend, killed · request · variable • SummonItem Tattered Note #18815 • jaggedpine\_factions jaggedpine\_factions e • AddEXP 200 • GiveCash math.random(10), math.random(10), math.random(10), 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05762

**Lerian Wyndrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua)

NPC candidates 3016

**Inputs** · hail / leggings / needed components / spool of moss thread / sharktooth sleeves / more must i do / mithril fern boots / bracer / braids of pine / forest woven gloves / blackened mithril netting

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L6) \[you have come to inquire about my presence here\] · Jaggedpine, recognize, presence, assured, forgive, grounds · greeting · variable |
| event\_say · 7 | e.message:findi("leggings") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L8) \[needed components\] · Aaaahh, Jaggedpine, Cheyloh, Moss, Threaded, Rawhide, Leggings, components, knowledge, disposal, services, ancient · standing |
| event\_say · 9 | e.message:findi("needed components") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L10) \[Spool of Moss Thread\] · Moss, Threaded, Rawhide, Leggings, Pine, Ruined, Spool, Thread, Shrine, Brell, Serilis, Jaggedpine, Rainkeeper, specelseific · request, directions, gratitude |
| event\_say · 11 | e.message:findi("spool of moss thread") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L13) Shadowjade, Moss, Threads, Hatchling, Jaggedpine, Potameid, Bewilders, River, Combine, Threaded, Leggings, Rainkeeper, attempting, carefully · request, directions |
| event\_say · 14 | e.message:findi("sharktooth sleeves") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L15) Jaggedpine, Reinforced, Rawhide, Sleeves, Shark, Rib, Kedge, Flayed, Panther, Hide, Yranik, Blackguard, components, possession · directions |
| event\_say · 16 | e.message:findi("more must i do") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L17) Kedge, Discarded, Shark, Teeth, Phinagel, Jaggedpine, accomplishments', armature's, attempting, reinforced, corrupted · request, directions |
| event\_say · 18 | e.message:findi("mithril fern boots") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L19) Cheyloh, Shadowjade, Fern, Seeds, Leaves, Jaggedpine, Panther, Hide, Fitorrin, Bladespur, Qeynos, Odus, Erudin, Toxxulia · request, directions, standing |
| event\_say · 20 | e.message:findi("bracer") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L21) \[Braids of Pine\] · Cheyloh, Black, Rawhide, Bracer, Braids, Pine, Jaggedpine, Treefolk, Ryleen, Bladespur, South, Karana, Norrath, Seek · directions, trade |
| event\_say · 22 | e.message:findi("braids of pine") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L23) Shadowjade, Moss, Jaggedpine, Needles, Potameid, Braids, Wildlings, Hatchling, River, destruction, carefully, forefront, materials, tailoring · standing |
| event\_say · 24 | e.message:findi("forest woven gloves") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L25) \[Blackened Mithril Netting\] · Forest, Woven, Gloves, Blackened, Mithril, Netted, Tattered, Panther, Hide, Theoris, Bladespur, Glade, South, Karana · request, directions |
| event\_say · 26 | e.message:findi("blackened mithril netting") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L27) Qeynos, Blackened, Mithril, Solusek's, Eye, Antonica, Netted, Gloves, Shadowjade, Moss, Fern, Leaves, Jaggedpine, successfully · request, directions |
| event\_trade · 34 | Jaggedpine Sap #8766 + Dew of the Hatchling #8767 + Flawless Panther Hide #8765 | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L35) Jaggedpine, Accepting, Lerian, Blackened, Mithril, Boots, Solusek's, Cheyloh, fingertips, nourishing, beautiful, carefully, knowledge · directions · variable • SummonItem Cured Panther Hide #8764 • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 10 • Faction Guards of Qeynos #262 10 • AddEXP 2000 |
| event\_trade · 43 | Flayed Panther Hide #8799 + Shark Rib #8797 | [L44 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L44) \[more that you must do\] · Satisfied, Lerian, Reinforced, Rawhide, Sleeves, imperfections, completing, components, cartilage, completes · variable • SummonItem Reinforced Rawhide Sleeves #8863 • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 10 • Faction Guards of Qeynos #262 10 • AddEXP 2000 |
| event\_trade · 52 | Jaggedpine Panther Hide #8879 + Shadowjade Fern Seeds #8873 + Shadowjade Fern Leaves #8878 + Shadowjade Fern Leaves #8878 | [L53 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L53) Jaggedpine, Accepting, Lerian, Blackened, Mithril, Boots, Solusek's, Cheyloh, fingertips, nourishing, beautiful, carefully, knowledge · directions · variable • SummonItem Shadowjade Hide #8881 • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 10 • Faction Guards of Qeynos #262 10 • AddEXP 2000 |
| event\_trade · 61 | Braids of Pine #8866 + Black Rawhide Bracer #8867 | [L62 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L62) Wrapping, Lerian, completely, blackened, syllables, volition, covered · variable • SummonItem Bracer of Braided Pine #8865 • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 10 • Faction Guards of Qeynos #262 10 • AddEXP 2000 |
| event\_trade · 70 | Blackened Mithril Netted Gloves #8872 + Shadowjade Moss #8792 + Shadowjade Fern Leaves #8878 | [L71 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Lerian_Wyndrunner.lua#L71) Satisfied, Lerian, Mithril, beautiful, carefully, sprinkles, stability, approval · variable • SummonItem Forest Woven Gloves #8871 • Faction Residents of Jaggedpine #1597 10 • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 10 • Faction Guards of Qeynos #262 10 • AddEXP 2000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05763

**Mammoth** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Mammoth.lua)

NPC candidates 3050

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Regurgitonic #12140 | SummonItem Bayle List II #18809 • Faction Surefall Protected Animals #343 10 • Faction Protectors of Pine #302 10 • Faction Jaggedpine Treefolk #272 10 • Faction Karana Bandits #366 -30 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05764

**Merdan Fleetfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Merdan_Fleetfoot.lua)

NPC candidates 3017

**Inputs** · hail / niera

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Merdan_Fleetfoot.lua#L4) Niera, Erm, mean · question |
| event\_say · 5 | e.message:findi("niera") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Merdan_Fleetfoot.lua#L6) adventuring, pretending, another, blushes, glimpse · request, directions, standing |
| event\_trade · 13 | Rose of Firiona #12774 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Merdan_Fleetfoot.lua#L14) Erm, painting, wouldn't, anyways, blossom, perfect · request, gratitude • SummonItem Wood Painting #20475 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05765

**Merona Castekin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Merona_Castekin.lua)

NPC candidates 3023

**Inputs** · hail / brother

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Merona_Castekin.lua#L7) \[brother\] · Surefall, Glade, Qeynos, planning, brother, finding, welcome, trip · greeting, question |
| event\_say · 8 | e.message:findi("brother") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Merona_Castekin.lua#L9) \[Ronn Castekin\] · Ronn, Qeynos, Sneed's, Glade, Sabertooths, Ask, Sneed, Castekin, happened, supplies, brother, several, attack · directions, standing, conflict, question |
| event\_trade · 16 | Torn Parchment #18014 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Merona_Castekin.lua#L17) Tunare, Bloodsabers, appreciation, information, brother's, valuable, threat · request, trade, conflict, question • Faction Protectors of Pine #302 10 • Faction Jaggedpine Treefolk #272 10 • Faction Sabertooths of Blackburrow #306 -30 • Faction Guards of Qeynos #262 10 • AddEXP 1000 • SummonItem pool Band of Tunare #13184 \| Ring of Pine #13185 \| Water Flask #13006 \| Bandages #13009 \| Mead #13008 \| Ration #13007 \| Loaf of Bread #13015 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05766

**Narwkend Falgon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua)

NPC candidates 3057

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Narwkend_Falgon.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05767

**Niera Farbreeze** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Niera_Farbreeze.lua)

NPC candidates 3018

**Inputs** · tune \| humming / always there / speckled flecked dust

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 20, xloc + 20, yloc - 20, yloc + 20 |
| event\_enter · - | — | set\_timer "hum", 30 |
| event\_timer · 13 | e.timer == "hum" | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Niera_Farbreeze.lua#L14) tickles, little, recall, softly, can't • stop\_timer "hum" |
| event\_say · 20 | e.message:findi("tune") or e.message:findi("humming") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Niera_Farbreeze.lua#L21) Ohh, sparkling, always, little, mother, speaks |
| event\_say · 22 | e.message:findi("always there") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Niera_Farbreeze.lua#L23) Aye, collected, believed, speckled, brought, flecked |
| event\_say · 24 | e.message:findi("speckled flecked dust") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Niera_Farbreeze.lua#L25) Even, reminder, balance, magical, special, giving |
| event\_trade · 31 | Silver Chained Locket #20476 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Niera_Farbreeze.lua#L32) mother's, believe, eternal, amulet, powder · request, gratitude • SummonItem Platinum Speckled Powder #20456 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05773

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/player.lua#L7) Narwkend, Falgon, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I05768

**Qaelin Hailstorm** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Qaelin_Hailstorm.lua)

NPC candidates 3042

**Inputs** · hail / need a mark

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Qaelin_Hailstorm.lua#L6) \[need a mark\] · Surefall, Glade, Marks, Karana, bestowing, fletching, follower, powerful, arrorws · request, greeting |
| event\_say · 7>8 | e.message:findi("need a mark") → deity == 207 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Qaelin_Hailstorm.lua#L9) another • SummonItem ? #66172 |
| event\_say · 7>11 | e.message:findi("need a mark") → otherwise | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Qaelin_Hailstorm.lua#L12) Rainbringer, follower, aren't, state, dare |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05769

**Salmekia Treherth** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua)

NPC candidates 3037

**Inputs** · hail / suit of clothing / glove / boot / bracer / cap / legging / sleeve / tunic / silk thread / task / bloodsabers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L6) \[suit of clothing\] · Surefall, Glade, Jaggedpine, Treefolk, Karana, Storm, Lord, Tunare, Mother, Gnolls, protection, worshipers, clothing, comfort · greeting · variable |
| event\_say · 7 | e.message:findi("suit of clothing") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L8) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic / task\] · Curing, Kit, Pine, Druid, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, construction, different, materials · question • SummonItem Curing Kit #17125 |
| event\_say · 10 | e.message:findi("glove") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L11) \[silk thread\] · Pine, Druid, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, whiskers, combine, leather • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 13 | e.message:findi("boot") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L14) \[silk thread\] · Pine, Druid, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, whiskered, whiskers, combine • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 16 | e.message:findi("bracer") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L17) \[silk thread\] · Pine, Druid, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, necessary, whiskers, combine, leather • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 19 | e.message:findi("cap") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L20) \[silk thread\] · Pine, Druid, Cap, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, leather • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 22 | e.message:findi("legging") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L23) \[silk thread\] · Pine, Druid, Leggings, Curing, Kit, Tattered, Pant, Pattern, components, necessary, whiskered, combine, leather • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 25 | e.message:findi("sleeve") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L26) \[silk thread\] · Pine, Druid, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, leather • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 28 | e.message:findi("tunic") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L29) \[silk thread\] · Pine, Druid, Tunic, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, leather • SummonItem Tattered Tunic Pattern #19556 |
| event\_say · 31 | e.message:findi("silk thread") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L32) Silk, spiderling, together, created, sewing, thread |
| event\_say · 33 | e.message:findi("task") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L34) \[Bloodsabers\] · Although, City, Qeynos, Karanas, Even, Jaggedpine, Treefolk, Bertoxxulous, Bloodsabers, individuals, constantly, despicable, needlessly, worshipers · directions |
| event\_say · 35 | e.message:findi("bloodsabers") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L36) Bloodsabers, Qeynos, Hills, Plains, Karana, Recently, Bloodsaber, Surefall, Glade, accordingly, responsible, atrocities, attempting, discovered · request, directions |
| event\_trade · 43 | Bloodsaber Defilers Head #20268 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Salmekia_Treherth.lua#L44) Rusty, Pine, Druid, Scimitar, Sharpened, Gnoll, Fang, Large, King, Snake, Skin, sharpening, unfamiliar, creatures · request, standing • SummonItem Rusty Pine Druid Scimitar #20258 • Faction Jaggedpine Treefolk #272 30 • Faction Protectors of Pine #302 30 • Faction Surefall Protected Animals #343 30 • Faction Guards of Qeynos #262 30 • Faction Unkempt Druids #324 -30 • AddEXP 5000 |
| event\_trade · 53 | Sharp Pine Druid Scimitar #20259 + Gnoll Fang #13915 + Large King Snake Skin #19945 | SummonItem Pine Druid Scimitar #20265 • Faction Jaggedpine Treefolk #272 30 • Faction Protectors of Pine #302 30 • Faction Surefall Protected Animals #343 30 • Faction Guards of Qeynos #262 30 • Faction Unkempt Druids #324 -30 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05770

**Sivina Lutewhisper** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Sivina_Lutewhisper.lua)

NPC candidates 3006

**Inputs** · hail / mail \| deliver \| interested \| qeynos / interested / deliver \| qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Sivina_Lutewhisper.lua#L4) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 5 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("qeynos") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Sivina_Lutewhisper.lua#L6) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 7 | e.message:findi("interested") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Sivina_Lutewhisper.lua#L8) \[deliver / Qeynos\] · Qeynos, messages, deliver, needs, mail · request, directions, question |
| event\_say · 9 | e.message:findi("deliver") or e.message:findi("qeynos") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Sivina_Lutewhisper.lua#L10) Tralyn, Marsinger, Qeynos, compensate, troubles, letter, guild, bard · request, directions • SummonItem Bardic Letter (Qeynos) #18150 |

## I05771

**TeAnara** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/TeAnara.lua)

NPC candidates 3035

**Inputs** · hail / laws of the jaggedpine / great bear / wrong with mammoth / special potion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18713) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/TeAnara.lua#L13) Surefall, Glade, Anara, Master, Woods, Read, Jaggedpine, Norrath, peacefulness, inventory, peaceful, preserve, te'anara |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/TeAnara.lua#L19) \[laws of the Jaggedpine\] · Surefall, Glade, While, Jaggedpine, enlighten, welcome, friend, abide, ease · greeting |
| event\_say · 20 | e.message:findi("laws of the jaggedpine") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/TeAnara.lua#L21) \[the great bear\] · campfires, bellyful, wildlife, foliage, litter |
| event\_say · 22 | e.message:findi("great bear") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/TeAnara.lua#L23) \[wrong with Mammoth\] · Mammoth, Tunare, Surefall, Glade, Corun, currently, presence, reported, blessed, century |
| event\_say · 24 | e.message:findi("wrong with mammoth") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/TeAnara.lua#L25) \[fetch a special potion\] · Mammoth, believe, require, special, eating, lodged · request |
| event\_say · 26 | e.message:findi("special potion") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/TeAnara.lua#L27) Anon, Faydwer, Kimble, Nogflop, Mammoth, continent, nitrates, whatever, ak'anon, special · request, directions • SummonItem Flask of Nitrates #13945 |
| jaggedpine\_factions · - | — | Faction Jaggedpine Treefolk #272 amount |
| jaggedpine\_factions · - | — | Faction Protectors of Pine #302 amount |
| jaggedpine\_factions · - | — | Faction Surefall Protected Animals #343 amount |
| jaggedpine\_factions · - | — | Faction Unkempt Druids #324 -amount |
| jaggedpine\_factions · - | — | Faction Guards of Qeynos #262 amount |
| event\_trade · 43 | Tattered Note #18713 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/TeAnara.lua#L44) Jaggedpine, Gerael, Woodone, Treefolk, Norrath, enlightenment, represent, actions, forests, depend · directions • SummonItem Dried Grass Tunic\* #13510 • Faction Jaggedpine Treefolk #272 100 • Faction Protectors of Pine #302 25 • Faction Surefall Protected Animals #343 15 • Faction Unkempt Druids #324 -25 • Faction Guards of Qeynos #262 15 • AddEXP 100 |
| event\_trade · 53 | Bayle List II #18809 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/TeAnara.lua#L54) Antonius, Bayle, Qeynos, Surefall, Glade, receives, rewards, service, belong, future • SummonItem Spell: Invigor #15222 • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 10 • Faction Surefall Protected Animals #343 10 • Faction Unkempt Druids #324 -15 • Faction Guards of Qeynos #262 10 • AddEXP 100 |
| event\_trade · 63 | Sealed Letter #18807 | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/TeAnara.lua#L64) Aye, Qeynos, lumberyard, messenger, limited, number, supply • jaggedpine\_factions jaggedpine\_factions e, 10 • AddEXP 16000 • GiveCash 0, 0, 2, 0 |
| event\_trade · 69 | Sealed Letter #18806 | [L70 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/TeAnara.lua#L70) Qeynos, Antonius, Bayle, Begone, friendship, messenger, neighbors, dreadful, nothing · standing • jaggedpine\_factions jaggedpine\_factions e, -10 • AddEXP 16000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05772

**Vesteri Nomanoi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Vesteri_Nomanoi.lua)

NPC candidates 3038

**Inputs** · hail / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Vesteri_Nomanoi.lua#L4) \[favor\] · Vesteri, Namanoi, Jaggedpine, Treefolk, training, provide, allies, favor, small · greeting · variable |
| event\_say · 5 | e.message:findi("favor") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Vesteri_Nomanoi.lua#L6) Qeynos, Nesiff, Talaherd, South, Tunare, Anara, woodcarver, anything, schedule, surprise, te'anara · request, directions • SummonItem Claim Check #18012 |
| event\_trade · 14 | Wooden Statue #13864 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qrg/Vesteri_Nomanoi.lua#L15) Anara, te'anara, reward · request, gratitude • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 10 • Faction Surefall Protected Animals #343 10 • Faction Unkempt Druids #324 -30 • Faction Guards of Qeynos #262 10 • AddEXP 250 • GiveCash 0, 1, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

