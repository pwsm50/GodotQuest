# Greater Faydark · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a drunkard](#q01549) · [a giant wasp worker](#q01550) · [a pixie trickster](#q01551) · [Aliafya Mistrunner](#q01485) · [Bidl Frugrin](#q01486) · [Bilrio Surecut](#q01487) · [Captain Silverwind](#q01488) · [Devin Ashwood](#q01489) · [Dill Fireshine](#q01490) · [Expin](#q01491) · [Faelin Bloodbriar](#q01492) · [Gallin Woodwind](#q01493) · [Geeda](#q01494) · [Guard Briarstorm](#q01495) · [Guard Brookrock](#q01496) · [Guard Crystalwind](#q01497) · [Guard Dayblaze](#q01498) · [Guard Eaglesong](#q01499) · [Guard Fayfear](#q01500) · [Guard Fayfield](#q01501) · [Guard Fireblight](#q01502) · [Guard Frostfallen](#q01503) · [Guard Highmoon](#q01504) · [Guard Marshmoor](#q01505) · [Guard Moonwind](#q01506) · [Guard Nitegazer](#q01507) · [Guard Noonshadow](#q01508) · [Guard Oakwillow](#q01509) · [Guard Orcflayer](#q01510) · [Guard Pinebramble](#q01511) · [Guard Pineshade](#q01512) · [Guard Rainstrider](#q01513) · [Guard Starstrike](#q01514) · [Guard Streamtree](#q01515) · [Guard Sunblaze](#q01516) · [Guard Sunweaver](#q01517) · [Guard Tangleroot](#q01518) · [Guard Treestrider](#q01519) · [Guard Valewatcher](#q01520) · [Gwelian Wyn](#q01521) · [Heartwood Master](#q01522) · [Idia](#q01523) · [Innkeep Anisyla](#q01524) · [Innkeep Larya](#q01525) · [Innkeep Linen](#q01526) · [Innkeep Wuleran](#q01527) · [Jakum Webdancer](#q01528) · [Josylyn Greenblade](#q01529) · [Laren](#q01530) · [Lieutenant Leafstalker](#q01531) · [Lily Ashwood](#q01532) · [Linadian](#q01533) · [Lorisyn Oakwynd](#q01534) · [Maesyn Trueshot](#q01535) · [Merchant Iludarae](#q01536) · [Merchant Kweili](#q01537) · [Merchant Nildar](#q01538) · [orc centurion](#q01552) · [Ran Sunfire](#q01539) · [Regren](#q01540) · [Salani Tunfar](#q01541) · [Samatansyn Flamecaller](#q01542) · [Sarialiyn Tranquilsong](#q01543) · [Sindl Talonstrike](#q01544) · [Soulbinder Oakstout](#q01545) · [Sylia Windlehands](#q01546) · [Tilania Shadowwalker](#q01547) · [Tylfon](#q01548)

## Q01549

**a drunkard** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/a_drunkard.lua)

NPC candidates 54261

**Inputs** · tandan nybright / shocking / hunt / hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("tandan nybright") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/a_drunkard.lua#L3) \[shocking experience\] · Felwithe, Hic, Excuse, experience, condition, shocking · question |
| event\_say · 4 | e.message:findi("shocking") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/a_drunkard.lua#L5) \[hunt the Nybright Sisters\] · Antonica, Nybright, Sisters, daughters, disgraced, returned, traveler, bandits · hunt, directions, conflict, question |
| event\_say · 6 | e.message:findi("hunt") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/a_drunkard.lua#L7) Nybright, Personalized, Necklace, Tribunal, adventurers, thankful, sisters, matter, return · request, directions |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/a_drunkard.lua#L9) Hic, Eat, change, copper, silver, spare, drin · trade, question |
| event\_trade · 16 | Elven Wine #13035 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/a_drunkard.lua#L17) generosity, grateful, kind, most · gratitude • QuestReward none · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · 19 | Dull Pearl Necklace #13347 + Dull Pearl Necklace #13349 + Dull Pearl Necklace #13348 + Dull Pearl Necklace #13350 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/a_drunkard.lua#L20) Nybright, tarnished, uncared, warrior, friend, longer • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • Faction Anti-mage #5002 7 • QuestReward pool Bearskin Gloves #2314 \| Leather Belt #2007 \| Leather Shoulderpads #2005 \| Targ Shield #9003 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 31 | e.wp == 3 or e.wp == 9 or e.wp == 15 or e.wp == 24 or e.wp == 26 or e.wp == 33 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/a_drunkard.lua#L32) Hic, Anyone, coppers, spare · question |

## Q01550

**a giant wasp worker** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/a_giant_wasp_worker.lua)

NPC candidates 54031

Source text matches [T01422](../../zones/gfaydark/t-gfaydark.md#t01422). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01551

**a pixie trickster** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/a_pixie_trickster.lua)

NPC candidates 54022

Source text matches [T01423](../../zones/gfaydark/t-gfaydark.md#t01423). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01485

**Aliafya Mistrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua)

NPC candidates 54072

**Inputs** · hail / druid of Tunare / ready to begin / magical components / boot / bracer / cap / glove / legging / sleeve / tunic / ready to complete the test of loyalty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L6) \[druid of Tunare\] · Pleased, Aliafya, Mistrunner, Preserver, Nature, Tunare, resided, servant, druids, mentor, myself · variable |
| event\_say · 4>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("druid of Tunare") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L8) \[ready to begin your training\] · However, Leafrunners, Assembly, Kit, exercises, complete, training, valuable, amongst · variable |
| event\_say · 4>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready to begin") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L11) \[magical components\] · Leafrunners, Assembly, Kit, Leather, Armor, components, materials, crafting, together, correct · variable • SummonCursorItem Leafrunners Assembly Kit #17366 |
| event\_say · 4>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("magical components") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L13) \[want / Caps / Bracers / Sleeves / Boots / Leggings / Gloves / Tunics\] · Leafrunners, Caps, Bracers, Sleeves, Boots, Leggings, Gloves, Tunics, components, creatures, deadliest, merchants, creating · request, standing |
| event\_say · 4>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L16) 3, Woven, Spider, Silks, 1, Burned, Lightstone, Water, Flask, Boots, Leafrunner, assembly, material, combine • SummonCursorItem An Enchanted Boots Pattern #22674 |
| event\_say · 4>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L19) 1, Woven, Spider, Silks, Wasp, Wing, Coyote, Skull, White, Wine, Bracer, Leafrunner, assembly, material • SummonCursorItem An Enchanted Bracer Pattern #22672 |
| event\_say · 4>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L22) 2, Woven, Spider, Silks, 1, Spiderling, Legs, Fairy, Dust, Fishing, Bait, Cap, Leafrunner, assembly • SummonCursorItem An Enchanted Cap Pattern #22628 |
| event\_say · 4>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L25) 3, Woven, Spider, Silks, 1, Orc, Tibia, Pelvis, Bone, Crushbone, Belt, Gloves, Leafrunner, assembly • SummonCursorItem An Enchanted Gloves Pattern #22633 |
| event\_say · 4>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("legging") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L28) 4, Woven, Spider, Silks, 1, Orc, Finger, Bones, Foot, Small, Lantern, Leggings, Leafrunner, assembly • SummonCursorItem An Enchanted Leggings Pattern #27570 |
| event\_say · 4>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L31) 2, Woven, Spider, Silks, Pixie, Wings, 1, Torch, Sleeves, Leafrunner, assembly, material, combine, created • SummonCursorItem An Enchanted Sleeves Pattern #22631 |
| event\_say · 4>32 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunic") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L34) \[ready to complete the test of loyalty\] · 5, Woven, Spider, Silks, 1, Pristine, Forest, Drakeling, Scale, Golden, Bandit, Tooth, Orc, Ribcage · request • SummonCursorItem An Enchanted Tunic Pattern #22677 |
| event\_say · 4>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready to complete the test of loyalty") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L36) Clan, Crushbone, 2, Battle, Beads, full-scale, stronghold, bretheren, carrying, detailed · request, gratitude, standing, conflict |
| event\_trade · 44 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Crushbone Battle Beads #27537 + Crushbone Battle Beads #27537 + Crushbone Battle Plans #27538 | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Aliafya_Mistrunner.lua#L45) Scimitar, Kiliak, Tunare, dedication, tacticians, important, counted, mission · request • Faction Soldiers of Tunare #310 5 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • QuestReward Scimitar of the Leafrunner #27531 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01486

**Bidl Frugrin** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Bidl_Frugrin.lua)

NPC candidates 54001

**Inputs** · hail / lens

Source text matches [T01361](../../zones/gfaydark/t-gfaydark.md#t01361). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01487

**Bilrio Surecut** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Bilrio_Surecut.lua)

NPC candidates 54104

**Inputs** · hail / unusual weapons / brazen brass kilij / legend of husam / evil spell / craft the kilij

Source text matches [T01362](../../zones/gfaydark/t-gfaydark.md#t01362). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01488

**Captain Silverwind** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Captain_Silverwind.lua)

NPC candidates 54110

**Inputs** · hail

Source text matches [T01363](../../zones/gfaydark/t-gfaydark.md#t01363). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01489

**Devin Ashwood** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Devin_Ashwood.lua)

NPC candidates 54085

**Inputs** · hail / Ganelorn Oast \| greatest / call upon the flames / want to learn

Source text matches [T01364](../../zones/gfaydark/t-gfaydark.md#t01364). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01490

**Dill Fireshine** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua)

NPC candidates 54109

**Inputs** · hail / blue meanies / orc saboteurs / hunt.\* orc pawn / crushbone allies \| crushbone ally / intercept.\* crushbone runner

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L5) \[blue meanies\] · Faydark's, Champions, Faydarks, Kelethin, treetops, yourself, meanies, rangers, skilled · greeting |
| event\_say · 6 | e.message:findi("blue meanies") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L7) \[orc saboteurs\] · Crushbone, Emerald, Warriors, increased, saboteurs, against, appears, charged · directions |
| event\_say · 8>9 | e.message:findi("orc saboteurs") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L10) \[hunt the orc pawns\] · Kelethin, currently, efforts, rangers, support, talents · hunt, directions |
| event\_say · 8>11 | e.message:findi("orc saboteurs") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L12) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 8>13 | e.message:findi("orc saboteurs") → otherwise | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L14) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_say · 16>17 | e.message:findi("hunt.\* orc pawn") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L18) Within, hatchetmen, sometimes, hatchets, forest, return · request, directions, gratitude |
| event\_say · 16>19 | e.message:findi("hunt.\* orc pawn") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L20) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 16>21 | e.message:findi("hunt.\* orc pawn") → otherwise | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L22) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_say · 24>25 | e.message:findi("crushbone allies") or e.message:findi("crushbone ally") → player:GetFactionValue(NPC) \>= 100 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L26) \[intercept the Crushbone runners\] · Teir, Dal, Crushbone, themselves, intercept, presence, teir'dal, reports · directions |
| event\_say · 24>27 | e.message:findi("crushbone allies") or e.message:findi("crushbone ally") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L28) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 24>29 | e.message:findi("crushbone allies") or e.message:findi("crushbone ally") → otherwise | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L30) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_say · 32>33 | e.message:findi("intercept.\* crushbone runner") → player:GetFactionValue(NPC) \>= 100 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L34) Butcherblocks, returned, finding, greater, pouches, runners · directions, trade |
| event\_say · 32>35 | e.message:findi("intercept.\* crushbone runner") → player:GetFactionValue(NPC) \>= 0 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L36) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 32>37 | e.message:findi("intercept.\* crushbone runner") → otherwise | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L38) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · - | — | [L45 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L45) hatchets, receive, expect |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= 100 and Orc Hatchet #12108 + Orc Hatchet #12108 | [L49 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L49) \[Crushbone allies\] · Fantastic, Fier, Dal, Crushbone, fier'dal, actions, respect, allies, bounty · request • Faction Faydarks Champions #246 10 • Faction King Tearis Thex #279 2 • Faction Clerics of Tunare #226 2 • Faction Soldiers of Tunare #310 2 • Faction Crushbone Orcs #234 -2 • QuestReward pool Tarnished Scimitar #5047 \| Tarnished Bastard Sword #5048 \| Cast-Iron Rapier #7032 \| Tarnished Battle Axe #5046 · XP 2500 · coin math.random(10)c 0s 0g 0p • SummonItem pool Tarnished Scimitar #5047 \| Tarnished Bastard Sword #5048 \| Cast-Iron Rapier #7032 \| Tarnished Battle Axe #5046 |
| event\_trade · 48>57 | player:GetFactionValue(NPC) \>= 100 and Orc Hatchet #12108 + Orc Hatchet #12108 → math.random() \< 0.5 | SummonItem pool Tarnished Scimitar #5047 \| Tarnished Bastard Sword #5048 \| Cast-Iron Rapier #7032 \| Tarnished Battle Axe #5046 |
| event\_trade · 60 | A Sealed Letter #18840 | [L61 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L61) adventurers, experienced, strengthen, alliance, yourself · request, gratitude • Faction Faydarks Champions #246 30 • Faction King Tearis Thex #279 7 • Faction Clerics of Tunare #226 7 • Faction Soldiers of Tunare #310 7 • Faction Crushbone Orcs #234 -7 • QuestReward Longbow #8003 · XP 23400 · coin 0c math.random(1,9)s 1g 1p |
| event\_trade · 68 | player:GetFactionValue(NPC) \>= 100 and Runner Pouch #13226 | [L69 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Dill_Fireshine.lua#L69) Remember, Neriak, Crushbone, correspondence, ambassador, between, notes, best · request, directions • Faction Faydarks Champions #246 20 • Faction King Tearis Thex #279 5 • Faction Clerics of Tunare #226 5 • Faction Soldiers of Tunare #310 5 • Faction Crushbone Orcs #234 -5 • QuestReward pool Leather Skullcap #2001 \| Leather Mask #2002 \| Leather Sleeves #2008 \| Leather Gloves #2010 \| Raw-hide Tunic #2140 \| Raw-hide Cloak #2142 \| Raw-hide Leggings #2147 \| Raw-hide Boots #2148 · XP 21800 · coin math.random(0,10)c math.random(0,10)s math.random(0,10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01491

**Expin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Expin.lua)

NPC candidates 54030

**Inputs** · hail / new scout of kelethin / dark assassin / not satisfied

Source text matches [T01366](../../zones/gfaydark/t-gfaydark.md#t01366). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01492

**Faelin Bloodbriar** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Faelin_Bloodbriar.lua)

NPC candidates 54237

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Worn Note #20472 | [L5 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Faelin_Bloodbriar.lua#L5) Bad, Innoruuk's, Giz, Tin, Kithicor, Don't, Telin, investigate, carefully, commonly, favorite, herself · request, directions, standing, question • QuestReward Faelin\`s Ring #20446 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01493

**Gallin Woodwind** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Gallin_Woodwind.lua)

NPC candidates 54106

**Inputs** · hail / hunt for meat

Source text matches [T01368](../../zones/gfaydark/t-gfaydark.md#t01368). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01494

**Geeda** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Geeda.lua)

NPC candidates 54090

**Inputs** · hail / crushbone citadel / assist the scouts / contributed

Source text matches [T01369](../../zones/gfaydark/t-gfaydark.md#t01369). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01495

**Guard Briarstorm** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Briarstorm.lua)

NPC candidates 54115

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01370](../../zones/gfaydark/t-gfaydark.md#t01370). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01496

**Guard Brookrock** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Brookrock.lua)

NPC candidates 54124

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01371](../../zones/gfaydark/t-gfaydark.md#t01371). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01497

**Guard Crystalwind** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Crystalwind.lua)

NPC candidates 54094

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01372](../../zones/gfaydark/t-gfaydark.md#t01372). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01498

**Guard Dayblaze** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Dayblaze.lua)

NPC candidates 54241

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01373](../../zones/gfaydark/t-gfaydark.md#t01373). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01499

**Guard Eaglesong** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Eaglesong.lua)

NPC candidates 54244

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01374](../../zones/gfaydark/t-gfaydark.md#t01374). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01500

**Guard Fayfear** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Fayfear.lua)

NPC candidates 54096

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01375](../../zones/gfaydark/t-gfaydark.md#t01375). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01501

**Guard Fayfield** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Fayfield.lua)

NPC candidates 54268

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01376](../../zones/gfaydark/t-gfaydark.md#t01376). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01502

**Guard Fireblight** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Fireblight.lua)

NPC candidates 54099

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01377](../../zones/gfaydark/t-gfaydark.md#t01377). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01503

**Guard Frostfallen** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Frostfallen.lua)

NPC candidates 54259

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01378](../../zones/gfaydark/t-gfaydark.md#t01378). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01504

**Guard Highmoon** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Highmoon.lua)

NPC candidates 54095

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01379](../../zones/gfaydark/t-gfaydark.md#t01379). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01505

**Guard Marshmoor** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Marshmoor.lua)

NPC candidates 54119

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01380](../../zones/gfaydark/t-gfaydark.md#t01380). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01506

**Guard Moonwind** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Moonwind.lua)

NPC candidates 54249

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01381](../../zones/gfaydark/t-gfaydark.md#t01381). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01507

**Guard Nitegazer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Nitegazer.lua)

NPC candidates 54247

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01382](../../zones/gfaydark/t-gfaydark.md#t01382). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01508

**Guard Noonshadow** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Noonshadow.lua)

NPC candidates 54265

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01383](../../zones/gfaydark/t-gfaydark.md#t01383). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01509

**Guard Oakwillow** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Oakwillow.lua)

NPC candidates 54245

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01384](../../zones/gfaydark/t-gfaydark.md#t01384). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01510

**Guard Orcflayer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Orcflayer.lua)

NPC candidates 54242

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01385](../../zones/gfaydark/t-gfaydark.md#t01385). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01511

**Guard Pinebramble** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Pinebramble.lua)

NPC candidates 54248

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01386](../../zones/gfaydark/t-gfaydark.md#t01386). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01512

**Guard Pineshade** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Pineshade.lua)

NPC candidates 54118

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01387](../../zones/gfaydark/t-gfaydark.md#t01387). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01513

**Guard Rainstrider** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Rainstrider.lua)

NPC candidates 54098

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01388](../../zones/gfaydark/t-gfaydark.md#t01388). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01514

**Guard Starstrike** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Starstrike.lua)

NPC candidates 54240

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01389](../../zones/gfaydark/t-gfaydark.md#t01389). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01515

**Guard Streamtree** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Streamtree.lua)

NPC candidates 54269

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01390](../../zones/gfaydark/t-gfaydark.md#t01390). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01516

**Guard Sunblaze** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Sunblaze.lua)

NPC candidates 54220

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01391](../../zones/gfaydark/t-gfaydark.md#t01391). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01517

**Guard Sunweaver** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Sunweaver.lua)

NPC candidates 54260

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01392](../../zones/gfaydark/t-gfaydark.md#t01392). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01518

**Guard Tangleroot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Tangleroot.lua)

NPC candidates 54246

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01393](../../zones/gfaydark/t-gfaydark.md#t01393). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01519

**Guard Treestrider** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Treestrider.lua)

NPC candidates 54263

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01394](../../zones/gfaydark/t-gfaydark.md#t01394). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01520

**Guard Valewatcher** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Guard_Valewatcher.lua)

NPC candidates 54243

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01395](../../zones/gfaydark/t-gfaydark.md#t01395). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01521

**Gwelian Wyn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Gwelian_Wyn.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Gwelian_Wyn.lua#L3) Gwelian, Wyn, Wild, Spirit, Faydark, Felwithe, She's, daughter, brewing, haven't, magical, reports · greeting, question |
| event\_trade · 9 | Soul Fragment of a Wood Elf Beastlord #505 | [L10 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Gwelian_Wyn.lua#L10) Gwelian, consumed, mentally, visions, animal, causes • [L11 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Gwelian_Wyn.lua#L11) Khati's, Sahteb, Mahlni, Norrath, Khati, Sha, Animist, Vah, Shir, Norrathians, Druzzil, manifestation, animalistic, corrupted · gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01522

**Heartwood Master** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Heartwood_Master.lua)

NPC candidates 54087

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Heartwood_Master.lua#L6) \[rusty short sword / rusty long sword / rusty broad sword / rusty bastard sword\] · Tunare, Mother, Prove, forbidden, bringing, devotion, scimitar, bastard · hunt, gratitude, greeting |
| event\_say · 4>8 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Heartwood_Master.lua#L9) dedication, discuss, matters, cause, prove |
| event\_say · 4>10 | e.message:findi("hail") → otherwise | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Heartwood_Master.lua#L11) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L19 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Heartwood_Master.lua#L19) Tunare, requested, praised, rest · question |
| event\_trade · 23 | A tattered note #18786 | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Heartwood_Master.lua#L24) Soldiers, Tunare, Faydark, protectors, joining, started, welcome, always · gratitude, greeting • Faction Soldiers of Tunare #310 100 • Faction King Tearis Thex #279 15 • Faction Faydarks Champions #246 15 • QuestReward Green and Tan Tunic\* #13537 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= 100 and Rusty Short Sword #5013 + Rusty Broad Sword #5016 + Rusty Long Sword #5019 + Rusty Bastard Sword #5022 | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Heartwood_Master.lua#L30) Tunare, blessing, child, done · request • Faction Soldiers of Tunare #310 1 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • QuestReward pool Tarnished Scimitar #5047 \| Worn Great Staff #6012 · XP 250 · coin math.random(9)c math.random(9)s math.random(9)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01523

**Idia** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Idia.lua)

NPC candidates 54180

**Inputs** · hail / interested / mail \| deliver \| freeport \| qeynos / agents / deliver \| Freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Idia.lua#L3) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 4 | e.message:findi("interested") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Idia.lua#L5) \[deliver / Freeport\] · Freeport, messages, deliver, needs, mail · request, directions, question |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("freeport") and not e.message:findi("qeynos") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Idia.lua#L7) \[agents / interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 8 | e.message:findi("agents") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Idia.lua#L9) Lyra, Lyrestringer, Tacar, Tissleplay, Kilam, Oresinger, Siltria, Marwind, Jakum, Webdancer, report |
| event\_say · 10 | e.message:findi("deliver") and e.message:findi("Freeport") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Idia.lua#L11) Felisity, Starbright, compensate, trouble, letter, guild, bard · request, directions • SummonCursorItem A Pouch of Mail (Freeport) #18166 |
| event\_trade · 19 | A Pouch of Mail (Kelethin) #18167 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Idia.lua#L20) interested, noteworthy, troubles, service, done · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward none · XP 300 · coin 0c 0s math.random(1,6)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01524

**Innkeep Anisyla** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Innkeep_Anisyla.lua)

NPC candidates 54145

**Inputs** · hail

Source text matches [T01398](../../zones/gfaydark/t-gfaydark.md#t01398). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01525

**Innkeep Larya** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Innkeep_Larya.lua)

NPC candidates 54147

**Inputs** · hail

Source text matches [T01399](../../zones/gfaydark/t-gfaydark.md#t01399). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01526

**Innkeep Linen** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Innkeep_Linen.lua)

NPC candidates 54148

**Inputs** · hail

Source text matches [T01400](../../zones/gfaydark/t-gfaydark.md#t01400). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01527

**Innkeep Wuleran** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Innkeep_Wuleran.lua)

NPC candidates 54146

**Inputs** · hail

Source text matches [T01401](../../zones/gfaydark/t-gfaydark.md#t01401). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01528

**Jakum Webdancer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Jakum_Webdancer.lua)

NPC candidates 54181

**Inputs** · hail

Source text matches [T01402](../../zones/gfaydark/t-gfaydark.md#t01402). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01529

**Josylyn Greenblade** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua)

NPC candidates 54127

**Inputs** · hail / suit of armor / task / threats / arboreans / gauntlet / boot / bracer / helm / greave / vambrace / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L4) \[threats / suit of armor\] · Fier, Dal, Emerald, Warriors, Kelethin, physically, fighting, mentally, prepared, acquire · greeting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("suit of armor") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L6) \[task / Emerald Novice Gauntlets / Emerald Novice Boots / Emerald Novice Bracer / Emerald Novice Helm / Emerald Novice Greaves / Emerald Novice Vambraces / Emerald Novice Breastplate\] · Mail, Assembly, Kit, Emerald, Novice, Armor, Gauntlets, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate, depending · request, directions, question • SummonCursorItem Mail Assembly Kit #17124 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("task") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L9) Although, Kelethin, Faydark, Crushbone, Orcs, Young, Emerald, Warriors, construction, protection, weaknesses, arsonists, stationed · request, hunt |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("threats") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L11) \[Arboreans\] · Tunares, Faydarks, Clan, Crushbone, Arboreans, mischievous, perpetually, centuries, territory, children · directions |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("arboreans") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L13) Arboreans, Old, Faydwere, Eldarr, Forest, Tunaria, Heartwood, Master, intelligence, multiplying, destroying, plant-folk, centuries |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L15) Water, Flask, Gauntlet, Mold, Crude, Bronze, Gauntlets, Ruined, Forest, Drakeling, Scales, Arborean, Sprout, Twigs • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L18) Water, Flask, Boot, Mold, Crude, Bronze, Boots, Ruined, Forest, Drakeling, Scales, Arborean, Sprout, Roots • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L21) Water, Flask, Crude, Bracer, Mold, Bronze, Ruined, Forest, Drakeling, Scales, Arborean, Sprout, Bark, Mail • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L24) Water, Flask, Crude, Helm, Mold, Bronze, Ruined, Forest, Drakeling, Scales, Arborean, Sapling, Bark, Mail • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L27) Water, Flask, Crude, Greaves, Mold, Bronze, Forest, Drakeling, Scales, Arborean, Sapling, Barks, Mail, Assembly • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("vambrace") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L30) Water, Flask, Crude, Vambrace, Mold, Bronze, Vambraces, Forest, Drakeling, Scales, Arborean, Sapling, Barks, Mail • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 2>32 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Josylyn_Greenblade.lua#L33) Water, Flask, Crude, Breastplate, Mold, Bronze, Pristine, Forest, Drakeling, Scales, Mature, Arborean, Barks, Mail • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_trade · 41 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Orcish Arsons Torch #20281 | QuestReward Dull Emerald Novice Sword #20294 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 43 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Sharp Emerald Novice Sword #20298 + Arborean Amber #20274 + Pristine Forest Drakeling Scales #20271 | QuestReward Emerald Novice Long Sword #20331 · XP 300 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01530

**Laren** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Laren.lua)

NPC candidates 54089

**Inputs** · hail / scouts blade / avenge the craftsman

Source text matches [T01404](../../zones/gfaydark/t-gfaydark.md#t01404). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01531

**Lieutenant Leafstalker** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lieutenant_Leafstalker.lua)

NPC candidates 54211

**Inputs** · hail / quiver of kithicor / all.\* arrows / wiltin windwalker

Source text matches [T01405](../../zones/gfaydark/t-gfaydark.md#t01405). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01532

**Lily Ashwood** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lily_Ashwood.lua)

NPC candidates 54086

**Inputs** · hail / ranger / take him the letter

Source text matches [T01406](../../zones/gfaydark/t-gfaydark.md#t01406). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01533

**Linadian** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Linadian.lua)

NPC candidates 54050

**Inputs** · hail / banded orc vest

Source text matches [T01407](../../zones/gfaydark/t-gfaydark.md#t01407). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01534

**Lorisyn Oakwynd** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua)

**Inputs** · hail / beast / report / poison / escape / planar disturbance / bloodsabers / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ww", 3600000 |
| event\_timer · - | — | unique\_spawn 54388, 0, 0, -2188, 2351, 30, 82 |
| event\_timer · - | — | [L7 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua#L7) everything, distance, eerily, silent, heard |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua#L12) \[beasts / planar disturbance\] · Beware, flame-orange, lycanthropes, disturbance, quantities, increased · warning |
| event\_say · 13 | e.message:findi("beast") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua#L14) \[reports\] · anything, werewolf, reports, almost, attack · conflict |
| event\_say · 15 | e.message:findi("report") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua#L16) \[poison\] · Fangbreakers, werewolves, contains, renowned, severely, werewolf |
| event\_say · 17 | e.message:findi("poison") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua#L18) \[escaped\] · Because, poison-tipped, fearsome, escaped, tracked, afraid · hunt |
| event\_say · 19 | e.message:findi("escape") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua#L20) \[reward\] · concoction, lumbering, approach, consider, already · request, gratitude, conflict |
| event\_say · 21 | e.message:findi("planar disturbance") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua#L22) \[Bloodsabers\] · Bloodsabers, Qeynos, Rumor, Strong, investigating, extraplanar, activities, werewolves, creatures · gratitude, conflict |
| event\_say · 23 | e.message:findi("bloodsabers") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua#L24) Normally, However, God, Disease, Magic, Druzzil, necromancers, erratically, worshippers, worshipping, strangely |
| event\_say · 25 | e.message:findi("reward") and player:GetFactionValue(NPC) \>= 1900 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua#L26) Praise, Tunare, Plaguebringer, Paladin, Marnek, Something, Planar, excursion, strangely, suffering, chanting, directly • SummonCursorItem Ghostly Bridle #31492 |
| event\_say · 28 | e.message:findi("reward") and player:GetFactionValue(NPC) \< 1900 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua#L29) While, contribute, consider, research, efforts, someone |
| event\_trade · 36 | ? #2662 | [L37 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Lorisyn_Oakwynd.lua#L37) lycanthropes, creatures, effective, against, applies · gratitude, conflict • QuestReward Darkwood Staff #6048 · XP 5000 · coin 0c 0s 0g 0p • Faction The Oakwynd Twins #20000 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01535

**Maesyn Trueshot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Maesyn_Trueshot.lua)

NPC candidates 54088

**Inputs** · hail / trueshot longbows / correct component / next incarnation / gather material

Source text matches [T01408](../../zones/gfaydark/t-gfaydark.md#t01408). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01536

**Merchant Iludarae** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Merchant_Iludarae.lua)

NPC candidates 54159

Source text matches [T01409](../../zones/gfaydark/t-gfaydark.md#t01409). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01537

**Merchant Kweili** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Merchant_Kweili.lua)

NPC candidates 54131

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() == 1 → e.message:findi("Hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Merchant_Kweili.lua#L4) Kinool, Goldsinger, Keepers, Art, Felwithe, enchantments, enchanter, confines, mystical, arrival · trade |

## Q01538

**Merchant Nildar** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Merchant_Nildar.lua)

NPC candidates 54166

Source text matches [T01410](../../zones/gfaydark/t-gfaydark.md#t01410). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01552

**orc centurion** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/orc_centurion.lua)

NPC candidates 54016, 54380, 54381

Source text matches [T01424](../../zones/gfaydark/t-gfaydark.md#t01424). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01539

**Ran Sunfire** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Ran_Sunfire.lua)

NPC candidates 54108

**Inputs** · hail / pixie trickster / grynn / exterminate the pixie

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Ran_Sunfire.lua#L3) \[pixie tricksters\] · Kelethin, tricksters, predators, heights, afraid, beings · greeting, standing · variable |
| event\_say · 4 | e.message:findi("pixie trickster") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Ran_Sunfire.lua#L5) \[exterminate the pixies\] · exterminate, unfortunate, irritating, community, starting |
| event\_say · 6 | e.message:findi("grynn") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Ran_Sunfire.lua#L7) \[pixie tricksters\] · Grynn, Lately, tricksters, goings-on, mentioned, problem, follow |
| event\_say · 8>9 | e.message:findi("exterminate the pixie") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Ran_Sunfire.lua#L10) Careful, Search, combine, greatly, itself, strong, though · request, directions, warning, trade • SummonCursorItem Empty Pouch #17957 |
| event\_say · 8>12 | e.message:findi("exterminate the pixie") → player:GetFaction(NPC) == 5 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Ran_Sunfire.lua#L13) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 8>14 | e.message:findi("exterminate the pixie") → otherwise | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Ran_Sunfire.lua#L15) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · 23 | player:GetFactionValue(NPC) \>= 100 and (Pouch of Pixie Dust #12109) | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Ran_Sunfire.lua#L24) Nothing, equipment, forgotten, ranger, reward, useful · gratitude • Faction Faydarks Champions #246 20 • Faction King Tearis Thex #279 5 • Faction Clerics of Tunare #226 5 • Faction Soldiers of Tunare #310 5 • Faction Crushbone Orcs #234 -5 • QuestReward pool Patchwork Pants #2111 \| Patchwork Boots #2112 \| Patchwork Tunic #2104 \| Patchwork Sleeves #2108 \| Patchwork Cloak #2106 \| Raw-hide Belt #2143 \| Raw-hide Boots #2148 \| Raw-hide Cloak #2142 \| Raw-hide Gloves #2146 \| Raw-hide Gorget #2139 \| Raw-hide Leggings #2147 \| Raw-hide Mask #2138 \| Raw-hide Shoulderpads #2141 \| |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01540

**Regren** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Regren.lua)

NPC candidates 54093

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Regren.lua#L4) Show, Emerald, Warriors, Greater, Faydark, admiration, spiderling, succeed, warrior, welcome · request, gratitude, greeting |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFaction(NPC) == 5 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Regren.lua#L6) dedication, discuss, matters, cause, prove |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Regren.lua#L8) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L15 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Regren.lua#L15) Impressive, rest · question |
| event\_trade · 17 | Recruitment Letter #18782 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Regren.lua#L18) Emerald, Warriors, Hmmm, Here's, represent, training, started, welcome, guild · greeting, standing · variable • Faction Emerald Warriors #326 100 • Faction Indigo Brotherhood #270 -15 • Faction Merchants of Felwithe #325 10 • Faction Kelethin Merchants #276 10 • QuestReward Old Green Tunic\* #13533 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= 100 and Bone Chips #13073 + Ruined Wolf Pelt #13782 + Spiderling Eye #13253 + Bat Fur #13069 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Regren.lua#L25) Fine, combatant, adequate, becoming, work • Faction Emerald Warriors #326 10 • Faction Indigo Brotherhood #270 -1 • Faction Kelethin Merchants #276 1 • Faction Merchants of Felwithe #325 1 • QuestReward pool Rusty Short Sword #5013 \| Rusty Axe #5014 \| Rusty Scythe #5015 \| Rusty Broad Sword #5016 \| Rusty Long Sword #5019 \| Rusty Battle Axe #5020 \| Rusty Scimitar #5021 \| Rusty Bastard Sword #5022 \| Rusty Two Handed Sword #5023 \| Rusty Halberd #5024 \| Rusty Two Handed Battle Axe #5025 \| Tarnished Short Sword #5042 \| Tarn |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01541

**Salani Tunfar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Salani_Tunfar.lua)

NPC candidates 54196

**Inputs** · hail / soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

Source text matches [T01413](../../zones/gfaydark/t-gfaydark.md#t01413). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01542

**Samatansyn Flamecaller** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua)

NPC candidates 54071

**Inputs** · hail / training exercises / ranger of tunare / coif / bracer / sleeve / boot / legplates / gauntlet / tunic / favor / retrieve the master key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L4) \[training exercises\] · Samatansyn, Flamecaller, Warder, Tunare, Guildmaster, Faydarks, Champions, exercises, pleasure, recently, teaching, training · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("training exercises") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L6) \[ranger of Tunare\] · Kelethin, Trueshot, Chainmail, Tunare, participate, gathering, including, suggested, training |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ranger of tunare") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L8) \[want / Coifs / Bracers / Sleeves / Boots / Legplates / Gauntlets / Tunics\] · Excellent, Trueshot, Assembly, Kit, Faydark, Clan, Crushbone, Chainmail, Simply, Coifs, Bracers, Sleeves, Boots, Legplates · request · variable • SummonCursorItem Trueshot Assembly Kit #17367 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("coif") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L11) 2, Bricks, Crude, Bronze, 1, Royal, Jelly, Spiderling, Eye, Ration, Trueshot, Coif, assembly, material • SummonCursorItem An Enchanted Coif Pattern #22671 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L14) 1, Brick, Crude, Bronze, Skeleton, Tibia, Pixie, Wing, Gypsy, Wine, Trueshot, Chainmail, Bracer, assembly • SummonCursorItem An Enchanted Bracer Pattern #22672 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L17) 2, Bricks, Crude, Bronze, Giant, Wasp, Venom, Sacs, 1, Large, Widow, Abdomen, White, Wine • SummonCursorItem An Enchanted Sleeves Pattern #22673 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L20) 3, Bricks, Crude, Bronze, 1, Severed, Orc, Foot, 2, Spider, Legs, Trueshot, Chainmail, Boots • SummonCursorItem An Enchanted Boots Pattern #22674 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("legplates") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L23) 4, Bricks, Crude, Bronze, 1, Orc, Fibula, Clavicle, Lightstone, Trueshot, Chainmail, Legplates, assembly, material • SummonCursorItem An Enchanted Legplates Pattern #22675 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L26) 3, Bricks, Crude, Bronze, 1, Orc, Ulna, Tibia, 2, Finger, Bones, Trueshot, Chainmail, Gauntlets • SummonCursorItem An Enchanted Gauntlets Pattern #22676 |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunic") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L29) \[favor\] · 5, Bricks, Crude, Bronze, 1, Orc, Fibula, Golden, Bandit, Tooth, Pristine, Forest, Drakeling, Scale · request • SummonCursorItem An Enchanted Tunic Pattern #22677 |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("favor") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L32) \[retrieve the master key\] · Clan, Crushbone, Orc, conditions, distribute, possession, bretheren, believed · question |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("retrieve the master key") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L34) Excellent, 2, Orc, Eyes, someone, willing, afraid, master, worthy · request, directions, standing |
| event\_trade · 42 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Master Crushbone Cell Key #27539 + Orc Eye #13266 + Orc Eye #13266 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Samatansyn_Flamecaller.lua#L43) brothers, promised, sisters, weapon, done · request, hunt, gratitude · variable • QuestReward Faydark Champions Long Sword #27532 · XP 7000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01543

**Sarialiyn Tranquilsong** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua)

NPC candidates 54070

**Inputs** · hail / bard of kelethin / training exercise / begin the exercise / bracer / helm / armguard / boot / greave / gauntlet / breastplate / final exercise / retrieve the lute

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L4) \[young bard of Kelethin\] · Pleased, Sarialiyn, Tranquilsong, Virtuoso, Songweavers, Kelethin, Faydark, adventures, themselves, exercises, complete, division · standing · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bard of kelethin") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L6) \[training exercises\] · Songweavers, interested, exercises, training, created, members |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("training exercise") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L8) \[begin the exercises\] · development, abilities, exercises, gathering, important · question |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("begin the exercise") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L10) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates / want\] · Fantastic, Melodic, Assembly, Kit, Faydark, Clan, Crushbone, Kelethin, Tranquilsong, Helms, Bracers, Armguards, Boots, Greaves · request · variable • SummonCursorItem Melodic Assembly Kit #17368 |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L13) 1, Brick, Crude, Bronze, Giant, Wasp, Venom, Sac, Basilisk, Hatchling, Hide, Bandage, Bracer, Tranquilsong • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L16) 2, Bricks, Crude, Bronze, 1, Faerie, Wing, Royal, Jelly, Mead, Helm, Tranquilsong, assembly, material • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L19) 2, Bricks, Crude, Bronze, Wasp, Wings, 1, Large, Widow, Abdomen, Medium, Quality, Wolf, Skin • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L22) 3, Bricks, Crude, Bronze, 1, Severed, Orc, Foot, 2, Pixie, Wings, Brownie, Parts, Silk • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L25) 4, Bricks, Crude, Bronze, 1, Orc, Skull, Scalp, Fibula, Greaves, Tranquilsong, assembly, material, combine • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L28) 3, Bricks, Crude, Bronze, 1, Spider, Legs, Orc, Sternum, Head, Humerus, Gauntlets, Tranquilsong, assembly • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L31) 5, Bricks, Crude, Bronze, 1, Orc, Fibula, Pristine, Forest, Drakeling, Scale, Golden, Bandit, Tooth · request • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final exercise") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L34) Clan, Crushbone, Freeport, Orc, Therefore, definitely, infiltrate, received, recently, retrieve · directions, question · variable |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("retrieve the lute") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L36) Fantastic, 2, Orc, Jawbones, against, return, united, found, prove · request · variable |
| event\_trade · 44 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Fractured Orc Jawbone #22694 + Fractured Orc Jawbone #22694 + Sarialiyns Lute #27540 | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sarialiyn_Tranquilsong.lua#L45) gratitude, battles, carried, sincere, victory · request, gratitude · variable • QuestReward Long Sword of the Tranquilsong #27533 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01544

**Sindl Talonstrike** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sindl_Talonstrike.lua)

NPC candidates 54107

**Inputs** · hail / soldiers of tunare / harvesters

Source text matches [T01416](../../zones/gfaydark/t-gfaydark.md#t01416). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01545

**Soulbinder Oakstout** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Soulbinder_Oakstout.lua)

NPC candidates 54179

**Inputs** · Hail / bind my soul

Source text matches [T01417](../../zones/gfaydark/t-gfaydark.md#t01417). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01546

**Sylia Windlehands** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sylia_Windlehands.lua)

NPC candidates 54092

**Inputs** · hail / spiderling silk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sylia_Windlehands.lua#L3) \[fetch spiderling silk\] · Salutations, Song, Weavers, Carry, spiderling, gratitude, addition, replace, strings · request, question |
| event\_say · 4>5 | e.message:findi("spiderling silk") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sylia_Windlehands.lua#L6) Gather, spiderling, spirited, hunting, friend, return · request |
| event\_say · 4>7 | e.message:findi("spiderling silk") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sylia_Windlehands.lua#L8) dedication, discuss, matters, cause, prove |
| event\_say · 4>9 | e.message:findi("spiderling silk") → otherwise | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sylia_Windlehands.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 18 | A tattered note #18783 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sylia_Windlehands.lua#L19) Sylia, Let's, training, started, friend, humble, guild · greeting, question • Faction Song Weavers #401 100 • QuestReward Faded Brown Tunic\* #13534 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 100 and Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Sylia_Windlehands.lua#L23) Splendid, bard, fine, keep, tune • Faction Song Weavers #401 5 • QuestReward Hand Drum #13000 · XP 1000 · coin 0c 0s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01547

**Tilania Shadowwalker** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua)

NPC candidates 54073

**Inputs** · hail / training / i am a rogue of tunare / magical armor materials / continue / coif / bracer / sleeve / boot / legplate / gauntlet / tunic / favor / specific item

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L4) \[training\] · Scouts, Tunare, unimaginable, adventures, abilities, training, wherever · greeting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("training") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L6) \[rogue of Tunare\] · Tunare, However, assassins, exercises, intended, training, another · directions |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("i am a rogue of tunare") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L8) \[magical armor materials\] · Excellent, Faydark, respectively, gathering, materials, fighting, required · request · variable |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("magical armor materials") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L10) \[continue\] · First, Assassins, Mail, Assembly, Kit, Inside, Tunarean, Scouts, Armor, applicable, quantities, completed, different, materials • SummonCursorItem Assassins Mail Assembly Kit #17365 |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("continue") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L13) \[want / Coifs / Bracers / Sleeves / Boots / Legplates / Gauntlets / Tunics\] · Simply, Coifs, Bracers, Sleeves, Boots, Legplates, Gauntlets, Tunics, material, patterns, provide, recipes, armor |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("coif") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L15) 2, Bricks, Crude, Bronze, 1, Pixie, Wing, Ruined, Wolf, Pelt, Bottle, Coif, Tunarean, Scout • SummonCursorItem An Enchanted Coif Pattern #22671 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L18) 1, Brick, Crude, Bronze, 2, Wasp, Wings, Faerie, Wing, Cask, Bracer, Tunarean, Scout, assembly • SummonCursorItem An Enchanted Bracer Pattern #22672 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L21) 2, Bricks, Crude, Bronze, 1, Fairy, Dust, Royal, Jelly, Elven, Wine, Sleeves, Tunarean, Scout • SummonCursorItem An Enchanted Sleeves Pattern #22673 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L24) 3, Bricks, Crude, Bronze, 1, Basilisk, Hatchling, Hide, Orc, Hatchet, Bottle, Milk, Boots, Tunarean • SummonCursorItem An Enchanted Boots Pattern #22674 |
| event\_say · 2>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("legplate") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L27) 4, Bricks, Crude, Bronze, 2, Orc, Eyes, 1, Scalp, Raw, Bamboo, Legplates, Tunarean, Scout • SummonCursorItem An Enchanted Legplates Pattern #22675 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L30) 3, Bricks, Crude, Bronze, 1, Orc, Head, Skull, 2, Bat, Wings, Gauntlets, Tunarean, Scout • SummonCursorItem An Enchanted Gauntlets Pattern #22676 |
| event\_say · 2>32 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunic") | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L33) \[favor\] · 5, Bricks, Crude, Bronze, 1, Coyote, Skull, Orc, Ribcage, Pristine, Forest, Drakeling, Scale, Crushbone · request • SummonCursorItem An Enchanted Tunic Pattern #22677 |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("favor") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L36) \[specific items\] · weaponcrafting, completed, exercises, crafting, practice |
| event\_say · 2>37 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("specific item") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L38) 1, Preserved, Orc, Hide, 2, Rotting, Teeth, Faydark, Clan, Crushbone, training, daggers, inhabit, quality · request, directions, gratitude |
| event\_trade · 46 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Preserved Orc Hide #27535 + Rotting Orc Tooth #27536 + Rotting Orc Tooth #27536 | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tilania_Shadowwalker.lua#L47) Excllent, Here's, reward · gratitude • QuestReward Tunarean Scouts Training Dagger #27530 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01548

**Tylfon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/gfaydark/Tylfon.lua)

NPC candidates 54091

**Inputs** · hail / silvermesh legging / earn the legging / gem of tunare / elmion hendrys

Source text matches [T01420](../../zones/gfaydark/t-gfaydark.md#t01420). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

