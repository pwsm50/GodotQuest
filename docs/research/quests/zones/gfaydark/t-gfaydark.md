# Greater Faydark · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a drunkard](#t01421) · [a giant wasp worker](#t01422) · [a pixie trickster](#t01423) · [Aliafya Mistrunner](#t01360) · [Bidl Frugrin](#t01361) · [Bilrio Surecut](#t01362) · [Captain Silverwind](#t01363) · [Devin Ashwood](#t01364) · [Dill Fireshine](#t01365) · [Expin](#t01366) · [Faelin Bloodbriar](#t01367) · [Gallin Woodwind](#t01368) · [Geeda](#t01369) · [Guard Briarstorm](#t01370) · [Guard Brookrock](#t01371) · [Guard Crystalwind](#t01372) · [Guard Dayblaze](#t01373) · [Guard Eaglesong](#t01374) · [Guard Fayfear](#t01375) · [Guard Fayfield](#t01376) · [Guard Fireblight](#t01377) · [Guard Frostfallen](#t01378) · [Guard Highmoon](#t01379) · [Guard Marshmoor](#t01380) · [Guard Moonwind](#t01381) · [Guard Nitegazer](#t01382) · [Guard Noonshadow](#t01383) · [Guard Oakwillow](#t01384) · [Guard Orcflayer](#t01385) · [Guard Pinebramble](#t01386) · [Guard Pineshade](#t01387) · [Guard Rainstrider](#t01388) · [Guard Starstrike](#t01389) · [Guard Streamtree](#t01390) · [Guard Sunblaze](#t01391) · [Guard Sunweaver](#t01392) · [Guard Tangleroot](#t01393) · [Guard Treestrider](#t01394) · [Guard Valewatcher](#t01395) · [Heartwood Master](#t01396) · [Idia](#t01397) · [Innkeep Anisyla](#t01398) · [Innkeep Larya](#t01399) · [Innkeep Linen](#t01400) · [Innkeep Wuleran](#t01401) · [Jakum Webdancer](#t01402) · [Josylyn Greenblade](#t01403) · [Laren](#t01404) · [Lieutenant Leafstalker](#t01405) · [Lily Ashwood](#t01406) · [Linadian](#t01407) · [Maesyn Trueshot](#t01408) · [Merchant Iludarae](#t01409) · [Merchant Nildar](#t01410) · [orc centurion](#t01424) · [Ran Sunfire](#t01411) · [Regren](#t01412) · [Salani Tunfar](#t01413) · [Samatansyn Flamecaller](#t01414) · [Sarialiyn Tranquilsong](#t01415) · [Sindl Talonstrike](#t01416) · [Soulbinder Oakstout](#t01417) · [Sylia Windlehands](#t01418) · [Tilania Shadowwalker](#t01419) · [Tylfon](#t01420)

## T01421

**a drunkard** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/a_drunkard.lua)

NPC candidates 54261

**Inputs** · tandan nybright / shocking / hunt / hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("tandan nybright") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/a_drunkard.lua#L3) \[shocking experience\] · Felwithe, Hic, Excuse, experience, condition, shocking · question |
| event\_say · 4 | e.message:findi("shocking") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/a_drunkard.lua#L5) \[hunt the Nybright Sisters\] · Antonica, Nybright, Sisters, daughters, disgraced, returned, traveler, bandits · hunt, directions, conflict, question |
| event\_say · 6 | e.message:findi("hunt") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/a_drunkard.lua#L7) Nybright, Personalized, Necklace, Tribunal, adventurers, thankful, sisters, matter, return · request, directions |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/a_drunkard.lua#L9) Hic, Eat, change, copper, silver, spare, drin · trade, question |
| event\_trade · 16 | Elven Wine #13035 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/a_drunkard.lua#L17) generosity, grateful, kind, most · gratitude • QuestReward none · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · 19 | Dull Pearl Necklace #13347 + Dull Pearl Necklace #13349 + Dull Pearl Necklace #13348 + Dull Pearl Necklace #13350 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/a_drunkard.lua#L20) Nybright, tarnished, uncared, warrior, friend, longer • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • Faction Anti-mage #5002 7 • QuestReward pool Bearskin Gloves #2314 \| Leather Belt #2007 \| Leather Shoulderpads #2005 \| Targ Shield #9003 · XP 44000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 31 | e.wp == 3 or e.wp == 9 or e.wp == 15 or e.wp == 24 or e.wp == 26 or e.wp == 33 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/a_drunkard.lua#L32) Hic, Anyone, coppers, spare · question |

## T01422

**a giant wasp worker** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/a_giant_wasp_worker.lua)

NPC candidates 54031

See the source for control flow or shared behavior.

## T01423

**a pixie trickster** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/a_pixie_trickster.lua)

NPC candidates 54022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/a_pixie_trickster.lua#L8) ground, picks |

## T01360

**Aliafya Mistrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua)

NPC candidates 54072

**Inputs** · hail / druid of Tunare / ready to begin / magical components / boot / bracer / cap / glove / legging / sleeve / tunic / ready to complete the test of loyalty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L5) \[druid of Tunare\] · Pleased, Aliafya, Mistrunner, Preserver, Nature, Tunare, resided, servant, druids, mentor, myself · variable |
| event\_say · 6 | e.message:findi("druid of Tunare") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L7) \[ready to begin your training\] · However, Leafrunners, Assembly, Kit, exercises, complete, training, valuable, amongst · variable |
| event\_say · 8 | e.message:findi("ready to begin") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L10) \[magical components\] · Leafrunners, Assembly, Kit, Leather, Armor, components, materials, crafting, together, correct · variable • SummonCursorItem Leafrunners Assembly Kit #17366 |
| event\_say · 11 | e.message:findi("magical components") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L12) \[want / Caps / Bracers / Sleeves / Boots / Leggings / Gloves / Tunics\] · Leafrunners, Caps, Bracers, Sleeves, Boots, Leggings, Gloves, Tunics, components, creatures, deadliest, merchants, creating · request, standing |
| event\_say · 13 | e.message:findi("boot") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L15) 3, Woven, Spider, Silks, 1, Burned, Lightstone, Water, Flask, Boots, Leafrunner, assembly, material, combine • SummonCursorItem An Enchanted Boots Pattern #22674 |
| event\_say · 16 | e.message:findi("bracer") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L18) 1, Woven, Spider, Silks, Wasp, Wing, Coyote, Skull, White, Wine, Bracer, Leafrunner, assembly, material • SummonCursorItem An Enchanted Bracer Pattern #22672 |
| event\_say · 19 | e.message:findi("cap") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L21) 2, Woven, Spider, Silks, 1, Spiderling, Legs, Fairy, Dust, Fishing, Bait, Cap, Leafrunner, assembly • SummonCursorItem An Enchanted Cap Pattern #22628 |
| event\_say · 22 | e.message:findi("glove") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L24) 3, Woven, Spider, Silks, 1, Orc, Tibia, Pelvis, Bone, Crushbone, Belt, Gloves, Leafrunner, assembly • SummonCursorItem An Enchanted Gloves Pattern #22633 |
| event\_say · 25 | e.message:findi("legging") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L27) 4, Woven, Spider, Silks, 1, Orc, Finger, Bones, Foot, Small, Lantern, Leggings, Leafrunner, assembly • SummonCursorItem An Enchanted Leggings Pattern #27570 |
| event\_say · 28 | e.message:findi("sleeve") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L30) 2, Woven, Spider, Silks, Pixie, Wings, 1, Torch, Sleeves, Leafrunner, assembly, material, combine, created • SummonCursorItem An Enchanted Sleeves Pattern #22631 |
| event\_say · 31 | e.message:findi("tunic") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L33) \[ready to complete the test of loyalty\] · 5, Woven, Spider, Silks, 1, Pristine, Forest, Drakeling, Scale, Golden, Bandit, Tooth, Orc, Ribcage · request • SummonCursorItem An Enchanted Tunic Pattern #22677 |
| event\_say · 34 | e.message:findi("ready to complete the test of loyalty") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L35) Clan, Crushbone, 2, Battle, Beads, full-scale, stronghold, bretheren, carrying, detailed · request, gratitude, standing, conflict |
| event\_trade · 42 | Crushbone Battle Beads #27537 + Crushbone Battle Beads #27537 + Crushbone Battle Plans #27538 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Aliafya_Mistrunner.lua#L43) Scimitar, Kiliak, Tunare, dedication, tacticians, important, counted, mission · request • Faction Soldiers of Tunare #310 5 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • QuestReward Scimitar of the Leafrunner #27531 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01361

**Bidl Frugrin** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Bidl_Frugrin.lua)

NPC candidates 54001

**Inputs** · hail / lens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Bidl_Frugrin.lua#L3) Greeting, Kelethin, sweet, women, wine · directions, question |
| event\_say · 4 | e.message:findi("lens") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Bidl_Frugrin.lua#L5) elsewhere, better, forgot • SummonCursorItem A Telescope Lens #13276 |

## T01362

**Bilrio Surecut** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Bilrio_Surecut.lua)

NPC candidates 54104

**Inputs** · hail / unusual weapons / brazen brass kilij / legend of husam / evil spell / craft the kilij

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Bilrio_Surecut.lua#L3) \[unusual weapons\] · Still, traveled, unusual, weapons, eluded, finest · directions, greeting |
| event\_say · 4 | e.message:findi("unusual weapons") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Bilrio_Surecut.lua#L5) \[brazen brass kilij\] · Unusual, weapons, brazen, sought, brass, kilij · question |
| event\_say · 6 | e.message:findi("brazen brass kilij") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Bilrio_Surecut.lua#L7) \[legend of Husam / craft the kilij\] · Husam, knowledge, legendary, ancients, designed, searched |
| event\_say · 8 | e.message:findi("legend of husam") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Bilrio_Surecut.lua#L9) \[evil spell\] · Legend, Dimetreas, Byzola, unstoppable, siblings, assault, paladin, forged · hunt |
| event\_say · 10 | e.message:findi("evil spell") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Bilrio_Surecut.lua#L11) Dimetreas, Plane, Man, Husam, enchantment, minstrels, shattered, defeated, warriors |
| event\_say · 12 | e.message:findi("craft the kilij") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Bilrio_Surecut.lua#L13) adventures, enchanted, enchanter, entirely, provide · trade |
| event\_trade · 20 | Kilij Plans #12206 + Enchanted Gold Bar #16506 + Enchanted Gold Bar #16506 + Enchanted Gold Bar #16506 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Bilrio_Surecut.lua#L21) Wield, succeeded, proudly, kilij, quest • Faction Kelethin Merchants #276 10 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • Faction Anti-mage #5002 2 • QuestReward Brazen Brass Kilij #5366 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01363

**Captain Silverwind** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Captain_Silverwind.lua)

NPC candidates 54110

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Captain_Silverwind.lua#L3) Royal, Order, Koada, Vie, Felwithe, defenders, koada'vie, protect, lands · greeting · variable |

## T01364

**Devin Ashwood** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Devin_Ashwood.lua)

NPC candidates 54085

**Inputs** · hail / Ganelorn Oast \| greatest / call upon the flames / want to learn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Devin_Ashwood.lua#L3) Devin, Ashwood, Pleased, acquaintance · variable |
| event\_say · 4 | e.message:findi("Ganelorn Oast") or e.message:findi("greatest") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Devin_Ashwood.lua#L5) \[call upon the flames\] · Ganelorn, Oast, single-handedly, apprentice, endangered, extinction, credited · request • signal Lily\_Ashwood · 54086, 2 |
| event\_say · 7>8 | e.message:findi("call upon the flames") → player.Level \>= 50 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Devin_Ashwood.lua#L9) Aye, Ganelorn, abilities, fireball, forester, powerful, ranger's |
| event\_say · 7>10 | e.message:findi("call upon the flames") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Devin_Ashwood.lua#L11) Someone, Run, dangerous, advanced, probably, fishing, slaying · hunt · variable |
| event\_say · 13>14 | e.message:findi("want to learn") → player.Level \>= 50 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Devin_Ashwood.lua#L15) Karanas, Even, Lily, Ashwood, individual, currently, believe, eastern, poacher · request, standing, question • signal Lily\_Ashwood · 54086, 3 |
| event\_say · 13>17 | e.message:findi("want to learn") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Devin_Ashwood.lua#L18) Someone, Run, dangerous, advanced, probably, fishing, slaying · hunt · variable |
| event\_signal · 24 | e.signal == 1 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Devin_Ashwood.lua#L25) Bah, Norrath, Between, protecting, forester, greatest, poachers, training · question • signal Lily\_Ashwood · 54086, 1 |

## T01365

**Dill Fireshine** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua)

NPC candidates 54109

**Inputs** · hail / blue meanies / orc saboteurs / hunt.\* orc pawn / crushbone allies \| crushbone ally / intercept.\* crushbone runner

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L5) \[blue meanies\] · Faydark's, Champions, Faydarks, Kelethin, treetops, yourself, meanies, rangers, skilled · greeting |
| event\_say · 6 | e.message:findi("blue meanies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L7) \[orc saboteurs\] · Crushbone, Emerald, Warriors, increased, saboteurs, against, appears, charged · directions |
| event\_say · 8>9 | e.message:findi("orc saboteurs") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L10) \[hunt the orc pawns\] · Kelethin, currently, efforts, rangers, support, talents · hunt, directions |
| event\_say · 8>11 | e.message:findi("orc saboteurs") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L12) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 8>13 | e.message:findi("orc saboteurs") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L14) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_say · 16>17 | e.message:findi("hunt.\* orc pawn") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L18) Within, hatchetmen, sometimes, hatchets, forest, return · request, directions, gratitude |
| event\_say · 16>19 | e.message:findi("hunt.\* orc pawn") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L20) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 16>21 | e.message:findi("hunt.\* orc pawn") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L22) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_say · 24>25 | e.message:findi("crushbone allies") or e.message:findi("crushbone ally") → player:GetFactionValue(NPC) \>= 100 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L26) \[intercept the Crushbone runners\] · Teir, Dal, Crushbone, themselves, intercept, presence, teir'dal, reports · directions |
| event\_say · 24>27 | e.message:findi("crushbone allies") or e.message:findi("crushbone ally") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L28) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 24>29 | e.message:findi("crushbone allies") or e.message:findi("crushbone ally") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L30) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_say · 32>33 | e.message:findi("intercept.\* crushbone runner") → player:GetFactionValue(NPC) \>= 100 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L34) Butcherblocks, returned, finding, greater, pouches, runners · directions, trade |
| event\_say · 32>35 | e.message:findi("intercept.\* crushbone runner") → player:GetFactionValue(NPC) \>= 0 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L36) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 32>37 | e.message:findi("intercept.\* crushbone runner") → otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L38) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · - | — | [L45 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L45) hatchets, receive, expect |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= 100 and Orc Hatchet #12108 + Orc Hatchet #12108 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L49) \[Crushbone allies\] · Fantastic, Fier, Dal, Crushbone, fier'dal, actions, respect, allies, bounty · request • Faction Faydarks Champions #246 10 • Faction King Tearis Thex #279 2 • Faction Clerics of Tunare #226 2 • Faction Soldiers of Tunare #310 2 • Faction Crushbone Orcs #234 -2 • QuestReward pool Tarnished Scimitar #5047 \| Tarnished Bastard Sword #5048 \| Cast-Iron Rapier #7032 \| Tarnished Battle Axe #5046 · XP 2500 · coin math.random(10)c 0s 0g 0p • SummonItem pool Tarnished Scimitar #5047 \| Tarnished Bastard Sword #5048 \| Cast-Iron Rapier #7032 \| Tarnished Battle Axe #5046 |
| event\_trade · 48>57 | player:GetFactionValue(NPC) \>= 100 and Orc Hatchet #12108 + Orc Hatchet #12108 → math.random() \< 0.5 | SummonItem pool Tarnished Scimitar #5047 \| Tarnished Bastard Sword #5048 \| Cast-Iron Rapier #7032 \| Tarnished Battle Axe #5046 |
| event\_trade · 61 | A Sealed Letter #18840 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L62) adventurers, experienced, strengthen, alliance, yourself · request, gratitude • Faction Faydarks Champions #246 30 • Faction King Tearis Thex #279 7 • Faction Clerics of Tunare #226 7 • Faction Soldiers of Tunare #310 7 • Faction Crushbone Orcs #234 -7 • QuestReward Longbow #8003 · XP 23400 · coin 0c math.random(1,9)s 1g 1p |
| event\_trade · 69 | player:GetFactionValue(NPC) \>= 100 and Runner Pouch #13226 | [L70 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L70) Remember, Neriak, Crushbone, correspondence, ambassador, between, notes, best · request, directions • Faction Faydarks Champions #246 20 • Faction King Tearis Thex #279 5 • Faction Clerics of Tunare #226 5 • Faction Soldiers of Tunare #310 5 • Faction Crushbone Orcs #234 -5 • QuestReward pool Leather Skullcap #2001 \| Leather Mask #2002 \| Leather Sleeves #2008 \| Leather Gloves #2010 \| Raw-hide Tunic #2140 \| Raw-hide Cloak #2142 \| Raw-hide Leggings #2147 \| Raw-hide Boots #2148 · XP 21800 · coin math.random(0,10)c math.random(0,10)s math.random(0,10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01366

**Expin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Expin.lua)

NPC candidates 54030

**Inputs** · hail / new scout of kelethin / dark assassin / not satisfied

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Expin.lua#L3) \[new scout of Kelethin\] · Kelethin, Most, Fier, Dal, fier'dal, recruits, choose, dearly, friend · question |
| event\_say · 4>5 | e.message:findi("new scout of kelethin") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Expin.lua#L6) troublesome, tricksters, important, combined, cleanse · request • SummonCursorItem Empty Pouch #17957 |
| event\_say · 4>8 | e.message:findi("new scout of kelethin") → player:GetFaction(NPC) == 5 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Expin.lua#L9) Scouts, Tunare, Crushbone, Orcs, quarrel, prove, speak, worth, less |
| event\_say · 4>10 | e.message:findi("new scout of kelethin") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Expin.lua#L11) Scouts, Tunare, Run, foolish, member, loyal, speak, truly · standing, question |
| event\_say · 13 | e.message:findi("dark assassin") | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Expin.lua#L14) Expin, approaching, protruding, clompipng, grapevine, stranger · question |
| event\_say · 15 | e.message:findi("not satisfied") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Expin.lua#L16) told |
| event\_trade · 23 | player:GetFactionValue(NPC) \>= 100 and Pouch of Pixie Dust #12109 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Expin.lua#L24) satisfied, certain, earned, reward, scout · gratitude • Faction Scouts of Tunare #316 15 • QuestReward pool Patchwork Tunic #2104 \| Patchwork Cloak #2106 \| Patchwork Sleeves #2108 \| Patchwork Pants #2111 \| Patchwork Boots #2112 · XP 800 · coin math.random(10)c math.random(20)s 0g 0p |
| event\_trade · 27 | Crumpled Piece of Paper #16390 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Expin.lua#L28) Ahhh, secure, found, copy, lose, spot • QuestReward Remiss Sketch #24098 · XP 50 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01367

**Faelin Bloodbriar** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Faelin_Bloodbriar.lua)

NPC candidates 54237

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 6 | e.timer == "depop" | stop\_timer "depop" • depop\_with\_timer |
| event\_trade · 15 | Worn Note #20472 | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Faelin_Bloodbriar.lua#L16) Bad, Innoruuk's, Giz, Tin, Kithicor, Don't, Telin, investigate, carefully, commonly, favorite, herself · request, directions, standing, question • QuestReward Faelin\`s Ring #20446 · XP 0 · coin 0c 0s 0g 0p • stop\_timer "depop" • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01368

**Gallin Woodwind** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Gallin_Woodwind.lua)

NPC candidates 54106

**Inputs** · hail / hunt for meat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Gallin_Woodwind.lua#L3) \[hunt for meat\] · Gallin, Woodwind, Emerald, Warriors, Fier, Dal, Kelethin's, nourished, citizens, fier'dal, requires, charge · hunt, greeting |
| event\_say · 4 | e.message:findi("hunt for meat") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Gallin_Woodwind.lua#L5) Fill, piercing, warriors, combine, hunting, reward · request, directions, gratitude • SummonCursorItem Pack for Shark #17953 |
| event\_trade · 13 | Pack of Meat #12121 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Gallin_Woodwind.lua#L14) Kelethin, appreciates, nourishing, strength, warriors, sharks • Faction Emerald Warriors #326 40 • Faction Indigo Brotherhood #270 -6 • Faction Merchants of Felwithe #325 4 • Faction Kelethin Merchants #276 4 • QuestReward pool Bronze Short Sword #5026 \| Bronze Long Sword #5027 \| Bronze Battle Axe #5028 \| Bronze Bastard Sword #5029 \| Bronze Two Handed Sword #5030 \| Bronze Halberd #5031 \| Bronze Axe #5032 \| Bronze Broad Sword #5033 \| Bronze Scimitar #5034 \| Bronze Scythe #5035 \| Bronze Claymore #5036 \| Bronze Two Handed Battle Axe #5037 \| |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01369

**Geeda** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Geeda.lua)

NPC candidates 54090

**Inputs** · hail / crushbone citadel / assist the scouts / contributed

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Geeda.lua#L3) \[Crushbone Citadel\] · Faydarks, Tunare, Crushbone, Citadel, unfortunate, blessed, chosen, invade, lovely · question |
| event\_say · 4 | e.message:findi("crushbone citadel") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Geeda.lua#L5) \[assist the scouts\] · Within, Greater, Faydarks, Crushbone, Citadel, High, Elder, Kelethin, Hmmm, instructed, increased, movements, entrance, assist · question |
| event\_say · 6>7 | e.message:findi("assist the scouts") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Geeda.lua#L8) \[contributed to the Scouts' cause\] · Scouts, Tunare, Easy, contributed, operation, standing, scouts', reward · gratitude, standing, question |
| event\_say · 6>9 | e.message:findi("assist the scouts") → player:GetFaction(NPC) == 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Geeda.lua#L10) Scouts, Tunare, Crushbone, Orcs, quarrel, prove, speak, worth, less |
| event\_say · 6>11 | e.message:findi("assist the scouts") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Geeda.lua#L12) Scouts, Tunare, Run, foolish, member, loyal, speak, truly · standing, question |
| event\_say · 14>15 | e.message:findi("contributed") → player:GetFactionValue(NPC) \>= 100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Geeda.lua#L16) Venture, Crushbone, Kelynn, information, opening, appear, posing, return · request, directions, trade • SummonCursorItem Useless Token #12184 |
| event\_say · 14>18 | e.message:findi("contributed") → player:GetFaction(NPC) == 5 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Geeda.lua#L19) Scouts, Tunare, Crushbone, Orcs, quarrel, prove, speak, worth, less |
| event\_say · 14>20 | e.message:findi("contributed") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Geeda.lua#L21) Scouts, Tunare, Run, foolish, member, loyal, speak, truly · standing, question |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= 100 and Crushbone Information #12183 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Geeda.lua#L30) Fine, Scout, Cape, Kelethin, grateful, serve, work · request • Faction Scouts of Tunare #316 20 • QuestReward Scouts Cape #2914 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01370

**Guard Briarstorm** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua)

NPC candidates 54115

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Briarstorm.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01371

**Guard Brookrock** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua)

NPC candidates 54124

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Brookrock.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01372

**Guard Crystalwind** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua)

NPC candidates 54094

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Crystalwind.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01373

**Guard Dayblaze** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua)

NPC candidates 54241

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Dayblaze.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01374

**Guard Eaglesong** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua)

NPC candidates 54244

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Eaglesong.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01375

**Guard Fayfear** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua)

NPC candidates 54096

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfear.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01376

**Guard Fayfield** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua)

NPC candidates 54268

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fayfield.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01377

**Guard Fireblight** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua)

NPC candidates 54099

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Fireblight.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01378

**Guard Frostfallen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua)

NPC candidates 54259

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Frostfallen.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01379

**Guard Highmoon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua)

NPC candidates 54095

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Highmoon.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01380

**Guard Marshmoor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua)

NPC candidates 54119

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Marshmoor.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01381

**Guard Moonwind** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua)

NPC candidates 54249

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Moonwind.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01382

**Guard Nitegazer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua)

NPC candidates 54247

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Nitegazer.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01383

**Guard Noonshadow** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua)

NPC candidates 54265

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Noonshadow.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01384

**Guard Oakwillow** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua)

NPC candidates 54245

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Oakwillow.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01385

**Guard Orcflayer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua)

NPC candidates 54242

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Orcflayer.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01386

**Guard Pinebramble** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua)

NPC candidates 54248

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pinebramble.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01387

**Guard Pineshade** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua)

NPC candidates 54118

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Pineshade.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01388

**Guard Rainstrider** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua)

NPC candidates 54098

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Rainstrider.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01389

**Guard Starstrike** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua)

NPC candidates 54240

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Starstrike.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01390

**Guard Streamtree** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua)

NPC candidates 54269

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Streamtree.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01391

**Guard Sunblaze** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua)

NPC candidates 54220

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunblaze.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01392

**Guard Sunweaver** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua)

NPC candidates 54260

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Sunweaver.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01393

**Guard Tangleroot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua)

NPC candidates 54246

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Tangleroot.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01394

**Guard Treestrider** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua)

NPC candidates 54263

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Treestrider.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01395

**Guard Valewatcher** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua)

NPC candidates 54243

**Inputs** · soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("soldiers") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L3) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L5) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L7) elevators, believe, public, forge, near |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L9) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L11) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 12 | e.message:findi("tavern") or e.message:findi("bar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L13) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 14 | e.message:findi("emerald warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L15) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 16 | e.message:findi("felwithe") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L17) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 18 | e.message:findi("healer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L19) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 20 | e.message:findi("akanon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L21) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 22 | e.message:findi("butcher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L23) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 24 | e.message:findi("kaladim") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L25) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 26 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L27) Kelethin, Mayor, ruled, city |
| event\_say · 28 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L29) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 30 | e.message:findi("armor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Guard_Valewatcher.lua#L31) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01396

**Heartwood Master** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Heartwood_Master.lua)

NPC candidates 54087

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Heartwood_Master.lua#L4) \[rusty short sword / rusty long sword / rusty broad sword / rusty bastard sword\] · Tunare, Mother, Prove, forbidden, bringing, devotion, scimitar, bastard · hunt, gratitude, greeting |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Heartwood_Master.lua#L6) dedication, discuss, matters, cause, prove |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Heartwood_Master.lua#L8) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Heartwood_Master.lua#L15) Tunare, requested, praised, rest · question |
| event\_trade · 17 | A tattered note #18786 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Heartwood_Master.lua#L18) Soldiers, Tunare, Faydark, protectors, joining, started, welcome, always · gratitude, greeting • Faction Soldiers of Tunare #310 100 • Faction King Tearis Thex #279 15 • Faction Faydarks Champions #246 15 • QuestReward Green and Tan Tunic\* #13537 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 23 | player:GetFactionValue(NPC) \>= 100 and Rusty Short Sword #5013 + Rusty Broad Sword #5016 + Rusty Long Sword #5019 + Rusty Bastard Sword #5022 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Heartwood_Master.lua#L24) Tunare, blessing, child, done · request • Faction Soldiers of Tunare #310 1 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • QuestReward pool Tarnished Scimitar #5047 \| Worn Great Staff #6012 · XP 250 · coin math.random(9)c math.random(9)s math.random(9)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01397

**Idia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Idia.lua)

NPC candidates 54180

**Inputs** · hail / interested / mail \| deliver \| freeport \| qeynos / agents / deliver \| Freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Idia.lua#L3) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 4 | e.message:findi("interested") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Idia.lua#L5) \[deliver / Freeport\] · Freeport, messages, deliver, needs, mail · request, directions, question |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("freeport") and not e.message:findi("qeynos") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Idia.lua#L7) \[agents / interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 8 | e.message:findi("agents") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Idia.lua#L9) Lyra, Lyrestringer, Tacar, Tissleplay, Kilam, Oresinger, Siltria, Marwind, Jakum, Webdancer, report |
| event\_say · 10 | e.message:findi("deliver") and e.message:findi("Freeport") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Idia.lua#L11) Felisity, Starbright, compensate, trouble, letter, guild, bard · request, directions • SummonCursorItem A Pouch of Mail (Freeport) #18166 |
| event\_trade · 19 | A Pouch of Mail (Kelethin) #18167 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Idia.lua#L20) interested, noteworthy, troubles, service, done · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward none · XP 1550 · coin 0c 0s eq.ChooseRandom(6,7,8,9,10,11,12,13,14,15)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01398

**Innkeep Anisyla** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Anisyla.lua)

NPC candidates 54145

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Anisyla.lua#L3) selection, welcome, browse, things, goods · greeting, question · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Anisyla.lua#L11) delicious, locally, payment, little, talent · gratitude • Faction Kelethin Merchants #276 2 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Anisyla.lua#L17) Excellent, business, promised, payment, safely, usual · gratitude • Faction Kelethin Merchants #276 4 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01399

**Innkeep Larya** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Larya.lua)

NPC candidates 54147

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Larya.lua#L3) selection, welcome, browse, things, goods · greeting, question · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Larya.lua#L11) delicious, locally, payment, little, talent · gratitude • Faction Kelethin Merchants #276 2 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Larya.lua#L17) Excellent, business, promised, payment, safely, usual · gratitude • Faction Kelethin Merchants #276 4 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01400

**Innkeep Linen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Linen.lua)

NPC candidates 54148

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Linen.lua#L3) selection, welcome, browse, things, goods · greeting, question · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Linen.lua#L11) delicious, locally, payment, little, talent · gratitude • Faction Kelethin Merchants #276 2 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Linen.lua#L17) Excellent, business, promised, payment, safely, usual · gratitude • Faction Kelethin Merchants #276 4 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01401

**Innkeep Wuleran** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Wuleran.lua)

NPC candidates 54146

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Wuleran.lua#L3) selection, welcome, browse, things, goods · greeting, question · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Wuleran.lua#L11) delicious, locally, payment, little, talent · gratitude • Faction Kelethin Merchants #276 2 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Innkeep_Wuleran.lua#L17) Excellent, business, promised, payment, safely, usual · gratitude • Faction Kelethin Merchants #276 4 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01402

**Jakum Webdancer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Jakum_Webdancer.lua)

NPC candidates 54181

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Jakum_Webdancer.lua#L3) League, Antonican, Bards, Idia, delivering, interested, helping, mail, talk · greeting · variable |
| Reward · - | — | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Jakum_Webdancer.lua#L8) Idia, interested, noteworthy, troubles, service, done · request, trade |
| Reward · - | — | Faction League of Antonican Bards #284 5 |
| Reward · - | — | Faction Knights of Truth #281 1 |
| Reward · - | — | Faction Guards of Qeynos #262 1 |
| Reward · - | — | Faction Ring of Scale #304 -1 |
| Reward · - | — | Faction Mayong Mistmoore #285 -1 |
| Reward · - | — | QuestReward none · XP experience · coin 0c 0s goldg 0p |
| event\_trade · 21 | A Bardic Letter (Kelethin) #18161 | Reward Reward e, 3, 750 |
| event\_trade · 24 | A Bardic Letter (Kelethin) #18160 | Reward Reward e, 6, 750 |
| event\_trade · 27 | A Bardic Letter (Kelethin) #18162 | Reward Reward e, 6, 750 |
| event\_trade · 30 | A Bardic Letter (Kelethin) #18163 | Reward Reward e, 9, 1500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01403

**Josylyn Greenblade** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua)

NPC candidates 54127

**Inputs** · hail / suit of armor / task / threats / arboreans / gauntlet / boot / bracer / helm / greave / vambrace / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L3) \[threats / suit of armor\] · Fier, Dal, Emerald, Warriors, Kelethin, physically, fighting, mentally, prepared, acquire · greeting · variable |
| event\_say · 4 | e.message:findi("suit of armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L5) \[task / Emerald Novice Gauntlets / Emerald Novice Boots / Emerald Novice Bracer / Emerald Novice Helm / Emerald Novice Greaves / Emerald Novice Vambraces / Emerald Novice Breastplate\] · Mail, Assembly, Kit, Emerald, Novice, Armor, Gauntlets, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate, depending · request, directions, question • SummonCursorItem Mail Assembly Kit #17124 |
| event\_say · 7 | e.message:findi("task") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L8) Although, Kelethin, Faydark, Crushbone, Orcs, Young, Emerald, Warriors, construction, protection, weaknesses, arsonists, stationed · request, hunt |
| event\_say · 9 | e.message:findi("threats") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L10) \[Arboreans\] · Tunares, Faydarks, Clan, Crushbone, Arboreans, mischievous, perpetually, centuries, territory, children · directions |
| event\_say · 11 | e.message:findi("arboreans") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L12) Arboreans, Old, Faydwere, Eldarr, Forest, Tunaria, Heartwood, Master, intelligence, multiplying, destroying, plant-folk, centuries |
| event\_say · 13 | e.message:findi("gauntlet") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L14) Water, Flask, Gauntlet, Mold, Crude, Bronze, Gauntlets, Ruined, Forest, Drakeling, Scales, Arborean, Sprout, Twigs • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 16 | e.message:findi("boot") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L17) Water, Flask, Boot, Mold, Crude, Bronze, Boots, Ruined, Forest, Drakeling, Scales, Arborean, Sprout, Roots • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 19 | e.message:findi("bracer") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L20) Water, Flask, Crude, Bracer, Mold, Bronze, Ruined, Forest, Drakeling, Scales, Arborean, Sprout, Bark, Mail • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 22 | e.message:findi("helm") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L23) Water, Flask, Crude, Helm, Mold, Bronze, Ruined, Forest, Drakeling, Scales, Arborean, Sapling, Bark, Mail • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 25 | e.message:findi("greave") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L26) Water, Flask, Crude, Greaves, Mold, Bronze, Forest, Drakeling, Scales, Arborean, Sapling, Barks, Mail, Assembly • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 28 | e.message:findi("vambrace") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L29) Water, Flask, Crude, Vambrace, Mold, Bronze, Vambraces, Forest, Drakeling, Scales, Arborean, Sapling, Barks, Mail • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 31 | e.message:findi("breastplate") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Josylyn_Greenblade.lua#L32) Water, Flask, Crude, Breastplate, Mold, Bronze, Pristine, Forest, Drakeling, Scales, Mature, Arborean, Barks, Mail • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_trade · 40 | Orcish Arsons Torch #20281 | QuestReward Dull Emerald Novice Sword #20294 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Sharp Emerald Novice Sword #20298 + Arborean Amber #20274 + Pristine Forest Drakeling Scales #20271 | QuestReward Emerald Novice Long Sword #20331 · XP 300 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01404

**Laren** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Laren.lua)

NPC candidates 54089

**Inputs** · hail / scouts blade / avenge the craftsman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Laren.lua#L3) Laren, Scouts, Tunare, welcome, friend, seek · directions, greeting, question |
| event\_say · 4>5 | e.message:findi("scouts blade") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Laren.lua#L6) \[avenge the craftsman\] · Kelethin, especially, craftsman, created, creator, avenge · hunt, standing, conflict |
| event\_say · 4>7 | e.message:findi("scouts blade") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Laren.lua#L8) Scouts, Tunare, Crushbone, Orcs, quarrel, prove, speak, worth, less |
| event\_say · 4>9 | e.message:findi("scouts blade") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Laren.lua#L10) Scouts, Tunare, Run, foolish, member, loyal, speak, truly · standing, question |
| event\_say · 12>13 | e.message:findi("avenge the craftsman") → player:GetFactionValue(NPC) \>= 400 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Laren.lua#L14) Antonica, Seek, Serpent's, Spine, Highkeep, Search, Fenn, Kaedrick, whereabouts, merchants, journey, called, castle · request, directions · variable • SummonCursorItem Useless Token #12185 |
| event\_say · 12>16 | e.message:findi("avenge the craftsman") → player:GetFaction(NPC) == 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Laren.lua#L17) Scouts, Tunare, Crushbone, Orcs, quarrel, prove, speak, worth, less |
| event\_say · 12>18 | e.message:findi("avenge the craftsman") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Laren.lua#L19) Scouts, Tunare, Run, foolish, member, loyal, speak, truly · standing, question |
| event\_trade · 27 | player:GetFactionValue(NPC) \>= 400 and Half Elf Head #12186 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Laren.lua#L28) \[scout silvermesh leggings\] · Scout, Tunare, Remember, Kelethin, Next, Master, Tylfon, silvermesh, leggings, yourself, defense, allies · directions, standing • Faction Scouts of Tunare #316 10 • QuestReward Scouts Blade #7321 · XP 20000 · coin 0c 0s math.random(30)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01405

**Lieutenant Leafstalker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lieutenant_Leafstalker.lua)

NPC candidates 54211

**Inputs** · hail / quiver of kithicor / all.\* arrows / wiltin windwalker

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lieutenant_Leafstalker.lua#L3) Respect, Kelethin, territory, fruitful, laws, life, live · greeting |
| event\_say · 4 | e.message:findi("quiver of kithicor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lieutenant_Leafstalker.lua#L5) \[all of the arrows / Wiltin Windwalker\] · Ummm, Wiltin, Windwalker, Kelethin, Whew, outcasts, brownie, arrows, forest, itself · directions |
| event\_say · 6 | e.message:findi("all.\* arrows") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lieutenant_Leafstalker.lua#L7) acknowledgment, recognition, fortitude, gallantry, defiance |
| event\_say · 8 | e.message:findi("wiltin windwalker") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lieutenant_Leafstalker.lua#L9) Wiltin, Windwalker, Traitor, Kelethin, Pirates, Gunthak, Royal, Navy, Anon, Ocean, Tears, ak'anon, another, gnomes |

## T01406

**Lily Ashwood** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lily_Ashwood.lua)

NPC candidates 54086

**Inputs** · hail / ranger / take him the letter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lily_Ashwood.lua#L3) wouldn't, chance, happen, ranger · greeting, question · variable |
| event\_say · 4 | e.message:findi("ranger") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lily_Ashwood.lua#L5) Especially, Ganelorn, Oast, handsome, dreamy, ranger, strong, marry • signal Devin\_Ashwood · 54085, 1 |
| event\_say · 7>8 | e.message:findi("take him the letter") → player.Level \>= 50 | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lily_Ashwood.lua#L9) sweetly, smiles, sooo · gratitude • SummonCursorItem A love letter (Sealed) #20876 |
| event\_say · 7>11 | e.message:findi("take him the letter") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lily_Ashwood.lua#L12) Someone, Run, dangerous, advanced, probably, fishing, slaying · hunt · variable |
| event\_signal · 18 | e.signal == 1 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lily_Ashwood.lua#L19) sulks |
| event\_signal · 20 | e.signal == 2 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lily_Ashwood.lua#L21) brother, dreams, laughs, little |
| event\_signal · 22 | e.signal == 3 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Lily_Ashwood.lua#L23) letter, ranger, since, trust · request, standing, question |

## T01407

**Linadian** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Linadian.lua)

NPC candidates 54050

**Inputs** · hail / banded orc vest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Linadian.lua#L3) \[banded orc vests\] · Tunare, practicing, merchants, tailoring, compete, finally · request, greeting |
| event\_say · 4>5 | e.message:findi("banded orc vest") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Linadian.lua#L6) Glad, Deathfist, Crushbone, Clan, legionnaire, interested, protection, materials, repelling · trade |
| event\_say · 4>7 | e.message:findi("banded orc vest") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Linadian.lua#L8) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · 16 | player:GetFactionValue(NPC) \>= 0 and Crushbone Shoulderpads #13319 + Crushbone Shoulderpads #13319 + Crushbone Belt #13318 + Silk Swatch #16482 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Linadian.lua#L17) Grand, Hold, merchants, business, stench, vests, nose · trade • Faction Kelethin Merchants #276 5 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • Faction Anti-mage #5002 1 • QuestReward Banded Orc Vest #12187 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 23 | player:GetFactionValue(NPC) \>= 0 and Deathfist Shoulderpads #13917 + Deathfist Shoulderpads #13917 + Deathfist Slashed Belt #13916 + gold 10 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Linadian.lua#L24) Grand, Hold, merchants, business, stench, vests, nose · trade • Faction Kelethin Merchants #276 5 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • Faction Anti-mage #5002 1 • QuestReward Banded Orc Vest #12187 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01408

**Maesyn Trueshot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Maesyn_Trueshot.lua)

NPC candidates 54088

**Inputs** · hail / trueshot longbows / correct component / next incarnation / gather material

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Maesyn_Trueshot.lua#L3) \[Trueshot longbows\] · Kelethin, Maesyn, Trueshot, Faydark's, Champions, Norrath, conditions, regardless, commander, distance, longbows · greeting · variable |
| event\_say · 4 | e.message:findi("trueshot longbows") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Maesyn_Trueshot.lua#L5) \[gather materials\] · Trueshot, Longbow, Eldin, materials, accurate, ranger's, recruits, created · request |
| event\_say · 6 | e.message:findi("correct component") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Maesyn_Trueshot.lua#L7) Treant, Bow, Staff, Planing, Tool, Micro, Servo, Dwarven, Wire, Fletching, Kit, Master, Fletcher, Luck |
| event\_say · 8 | e.message:findi("next incarnation") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Maesyn_Trueshot.lua#L9) \[where the enchanted bows\] · Trueshot, Longbow, Koada, Dal, enchanters, enchanted, koada'dal, answer, bows |
| event\_say · 10>11 | e.message:findi("gather material") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Maesyn_Trueshot.lua#L12) Kaladim, Trantor, Everhot, Freeport, Jyle, Windshot, Search, Steamfont, Combine, spiderlings, destroying, permission, spiderling, collect · request, directions • SummonCursorItem Material Pack #17951 |
| event\_say · 10>14 | e.message:findi("gather material") → player:GetFaction(NPC) == 5 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Maesyn_Trueshot.lua#L15) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 10>16 | e.message:findi("gather material") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Maesyn_Trueshot.lua#L17) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 100 and Pack of Materials #12112 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Maesyn_Trueshot.lua#L26) \[next incarnation / correct components\] · Trueshot, incarnation, unfortunate, components, fletching, materials · question • Faction Faydarks Champions #246 5 • Faction King Tearis Thex #279 1 • Faction Clerics of Tunare #226 1 • Faction Soldiers of Tunare #310 1 • Faction Crushbone Orcs #234 -1 • QuestReward Treant Bow Staff #8091 · XP 500 · coin 0c math.random(9)s 0g 0p |
| event\_trade · 33 | A tattered note #18785 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Maesyn_Trueshot.lua#L34) Maesyn, Trueshot, Faydark's, Champions, Let's, Train, elements, protect, started, welcome, bright · greeting · variable • Faction Faydarks Champions #246 100 • Faction King Tearis Thex #279 25 • Faction Clerics of Tunare #226 25 • Faction Soldiers of Tunare #310 25 • Faction Crushbone Orcs #234 -25 • QuestReward Dirty Green Tunic\* #13536 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01409

**Merchant Iludarae** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Merchant_Iludarae.lua)

NPC candidates 54159

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A Faded Wedding Cloth #18904 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Merchant_Iludarae.lua#L5) gratitude, captured, filthy, saving, sister · request • QuestReward pool Leather Boots #2012 \| Leather Tunic #2004 \| Leather Cloak #2006 \| Leather Shoulderpads #2005 \| Leather Leggings #2011 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01410

**Merchant Nildar** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Merchant_Nildar.lua)

NPC candidates 54166

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A Tattered Cloth Note #18903 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Merchant_Nildar.lua#L5) brother, deepest, thanks, lives, news · request, gratitude, question • QuestReward pool Leather Belt #2007 \| Leather Tunic #2004 \| Leather Cloak #2006 \| Leather Gloves #2010 \| Leather Leggings #2011 · XP 30000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01424

**orc centurion** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/orc_centurion.lua)

NPC candidates 54016, 54380, 54381

See the source for control flow or shared behavior.

## T01411

**Ran Sunfire** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Ran_Sunfire.lua)

NPC candidates 54108

**Inputs** · hail / pixie trickster / grynn / exterminate the pixie

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Ran_Sunfire.lua#L3) \[pixie tricksters\] · Kelethin, tricksters, predators, heights, afraid, beings · greeting, standing · variable |
| event\_say · 4 | e.message:findi("pixie trickster") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Ran_Sunfire.lua#L5) \[exterminate the pixies\] · exterminate, unfortunate, irritating, community, starting |
| event\_say · 6 | e.message:findi("grynn") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Ran_Sunfire.lua#L7) \[pixie tricksters\] · Grynn, Lately, tricksters, goings-on, mentioned, problem, follow |
| event\_say · 8>9 | e.message:findi("exterminate the pixie") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Ran_Sunfire.lua#L10) Careful, Search, combine, greatly, itself, strong, though · request, directions, warning, trade • SummonCursorItem Empty Pouch #17957 |
| event\_say · 8>12 | e.message:findi("exterminate the pixie") → player:GetFaction(NPC) == 5 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Ran_Sunfire.lua#L13) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 8>14 | e.message:findi("exterminate the pixie") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Ran_Sunfire.lua#L15) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · 23 | player:GetFactionValue(NPC) \>= 100 and (Pouch of Pixie Dust #12109) | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Ran_Sunfire.lua#L24) Nothing, equipment, forgotten, ranger, reward, useful · gratitude • Faction Faydarks Champions #246 20 • Faction King Tearis Thex #279 5 • Faction Clerics of Tunare #226 5 • Faction Soldiers of Tunare #310 5 • Faction Crushbone Orcs #234 -5 • QuestReward pool Patchwork Pants #2111 \| Patchwork Boots #2112 \| Patchwork Tunic #2104 \| Patchwork Sleeves #2108 \| Patchwork Cloak #2106 \| Raw-hide Belt #2143 \| Raw-hide Boots #2148 \| Raw-hide Cloak #2142 \| Raw-hide Gloves #2146 \| Raw-hide Gorget #2139 \| Raw-hide Leggings #2147 \| Raw-hide Mask #2138 \| Raw-hide Shoulderpads #2141 \| |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01412

**Regren** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Regren.lua)

NPC candidates 54093

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Regren.lua#L4) Show, Emerald, Warriors, Greater, Faydark, admiration, spiderling, succeed, warrior, welcome · request, gratitude, greeting |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFaction(NPC) == 5 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Regren.lua#L6) dedication, discuss, matters, cause, prove |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Regren.lua#L8) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Regren.lua#L15) Impressive, rest · question |
| event\_trade · 17 | Recruitment Letter #18782 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Regren.lua#L18) Emerald, Warriors, Hmmm, Here's, represent, training, started, welcome, guild · greeting, standing · variable • Faction Emerald Warriors #326 100 • Faction Indigo Brotherhood #270 -15 • Faction Merchants of Felwithe #325 10 • Faction Kelethin Merchants #276 10 • QuestReward Old Green Tunic\* #13533 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= 100 and Bone Chips #13073 + Ruined Wolf Pelt #13782 + Spiderling Eye #13253 + Bat Fur #13069 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Regren.lua#L25) Fine, combatant, adequate, becoming, work • Faction Emerald Warriors #326 10 • Faction Indigo Brotherhood #270 -1 • Faction Kelethin Merchants #276 1 • Faction Merchants of Felwithe #325 1 • QuestReward pool Rusty Short Sword #5013 \| Rusty Axe #5014 \| Rusty Scythe #5015 \| Rusty Broad Sword #5016 \| Rusty Long Sword #5019 \| Rusty Battle Axe #5020 \| Rusty Scimitar #5021 \| Rusty Bastard Sword #5022 \| Rusty Two Handed Sword #5023 \| Rusty Halberd #5024 \| Rusty Two Handed Battle Axe #5025 \| Tarnished Short Sword #5042 \| Tarn |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01413

**Salani Tunfar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua)

NPC candidates 54196

**Inputs** · hail / soldiers / warrior guild / forge / bank / inn \| rest \| sleep / tavern \| bar / emerald warrior / felwithe / healer / akanon / butcher / kaladim / leader \| king \| mayor / mayong \| mistmoore / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L3) Can't, adventurer, hitting, really, drink, elven · question |
| event\_say · 4 | e.message:findi("soldiers") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L5) Soldiers, Tunare, Faydarks, Koada, Dal, koada'dal, platforms, respected, highest, members · directions |
| event\_say · 6 | e.message:findi("warrior guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L7) Kelethin, Emerald, Warriors, platform, called, lifts, near |
| event\_say · 8 | e.message:findi("forge") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L9) elevators, believe, public, forge, near |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L11) Bank, Kelethin, belongings, believe, ranger, guild, place |
| event\_say · 12 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L13) Kelethin, Sleepy, Willow, Inn, Emerald, Warriors, recommend, inns, near |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L15) Kelethin, platform, tavern, every, trees · directions |
| event\_say · 16 | e.message:findi("emerald warrior") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L17) Emerald, Warriors, Kelethin, guards, among, guild, house, lifts |
| event\_say · 18 | e.message:findi("felwithe") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L19) Within, Greater, Faydarks, Koada, Dal, Felwithe, koada'dal, entrance, city, east, head · directions |
| event\_say · 20 | e.message:findi("healer") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L21) Soldiers, Tunare, Clerics, Felwithe, visiting, require, suggest, talents, healer · directions, question |
| event\_say · 22 | e.message:findi("akanon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L23) Lesser, Faydarks, Steamfont, Mountain, Range, Anon, ak'anon, venture |
| event\_say · 24 | e.message:findi("butcher") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L25) Greater, Faydark, Butcherblock, Mountains, follow, docks, floor, road · directions |
| event\_say · 26 | e.message:findi("kaladim") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L27) Venture, Butcherblock, Mountains, Kaladim, impossible, miss, road · directions |
| event\_say · 28 | e.message:findi("leader") or e.message:findi("king") or e.message:findi("mayor") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L29) Kelethin, Mayor, ruled, city |
| event\_say · 30 | e.message:findi("mayong") or e.message:findi("mistmoore") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L31) Mayong, Mistmoore, None, Castle, Butcherblock, Every, Kelethin, Felwithe, reclusive, servants, supplies, person, picked |
| event\_say · 32 | e.message:findi("armor") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Salani_Tunfar.lua#L33) Armor, Koada, Dal, Felwithe, koada'dal, merchants, visiting, amongst, suggest |

## T01414

**Samatansyn Flamecaller** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua)

NPC candidates 54071

**Inputs** · hail / training exercises / ranger of tunare / coif / bracer / sleeve / boot / legplates / gauntlet / tunic / favor / retrieve the master key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L3) \[training exercises\] · Samatansyn, Flamecaller, Warder, Tunare, Guildmaster, Faydarks, Champions, exercises, pleasure, recently, teaching, training · variable |
| event\_say · 4 | e.message:findi("training exercises") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L5) \[ranger of Tunare\] · Kelethin, Trueshot, Chainmail, Tunare, participate, gathering, including, suggested, training |
| event\_say · 6 | e.message:findi("ranger of tunare") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L7) \[want / Coifs / Bracers / Sleeves / Boots / Legplates / Gauntlets / Tunics\] · Excellent, Trueshot, Assembly, Kit, Faydark, Clan, Crushbone, Chainmail, Simply, Coifs, Bracers, Sleeves, Boots, Legplates · request · variable • SummonCursorItem Trueshot Assembly Kit #17367 |
| event\_say · 9 | e.message:findi("coif") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L10) 2, Bricks, Crude, Bronze, 1, Royal, Jelly, Spiderling, Eye, Ration, Trueshot, Coif, assembly, material • SummonCursorItem An Enchanted Coif Pattern #22671 |
| event\_say · 12 | e.message:findi("bracer") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L13) 1, Brick, Crude, Bronze, Skeleton, Tibia, Pixie, Wing, Gypsy, Wine, Trueshot, Chainmail, Bracer, assembly • SummonCursorItem An Enchanted Bracer Pattern #22672 |
| event\_say · 15 | e.message:findi("sleeve") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L16) 2, Bricks, Crude, Bronze, Giant, Wasp, Venom, Sacs, 1, Large, Widow, Abdomen, White, Wine • SummonCursorItem An Enchanted Sleeves Pattern #22673 |
| event\_say · 18 | e.message:findi("boot") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L19) 3, Bricks, Crude, Bronze, 1, Severed, Orc, Foot, 2, Spider, Legs, Trueshot, Chainmail, Boots • SummonCursorItem An Enchanted Boots Pattern #22674 |
| event\_say · 21 | e.message:findi("legplates") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L22) 4, Bricks, Crude, Bronze, 1, Orc, Fibula, Clavicle, Lightstone, Trueshot, Chainmail, Legplates, assembly, material • SummonCursorItem An Enchanted Legplates Pattern #22675 |
| event\_say · 24 | e.message:findi("gauntlet") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L25) 3, Bricks, Crude, Bronze, 1, Orc, Ulna, Tibia, 2, Finger, Bones, Trueshot, Chainmail, Gauntlets • SummonCursorItem An Enchanted Gauntlets Pattern #22676 |
| event\_say · 27 | e.message:findi("tunic") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L28) \[favor\] · 5, Bricks, Crude, Bronze, 1, Orc, Fibula, Golden, Bandit, Tooth, Pristine, Forest, Drakeling, Scale · request • SummonCursorItem An Enchanted Tunic Pattern #22677 |
| event\_say · 30 | e.message:findi("favor") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L31) \[retrieve the master key\] · Clan, Crushbone, Orc, conditions, distribute, possession, bretheren, believed · question |
| event\_say · 32 | e.message:findi("retrieve the master key") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L33) Excellent, 2, Orc, Eyes, someone, willing, afraid, master, worthy · request, directions, standing |
| event\_trade · 40 | Master Crushbone Cell Key #27539 + Orc Eye #13266 + Orc Eye #13266 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Samatansyn_Flamecaller.lua#L41) brothers, promised, sisters, weapon, done · request, hunt, gratitude · variable • QuestReward Faydark Champions Long Sword #27532 · XP 7000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01415

**Sarialiyn Tranquilsong** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua)

NPC candidates 54070

**Inputs** · hail / bard of kelethin / training exercise / begin the exercise / bracer / helm / armguard / boot / greave / gauntlet / breastplate / final exercise / retrieve the lute

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L3) \[young bard of Kelethin\] · Pleased, Sarialiyn, Tranquilsong, Virtuoso, Songweavers, Kelethin, Faydark, adventures, themselves, exercises, complete, division · standing · variable |
| event\_say · 4 | e.message:findi("bard of kelethin") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L5) \[training exercises\] · Songweavers, interested, exercises, training, created, members |
| event\_say · 6 | e.message:findi("training exercise") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L7) \[begin the exercises\] · development, abilities, exercises, gathering, important · question |
| event\_say · 8 | e.message:findi("begin the exercise") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L9) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates / want\] · Fantastic, Melodic, Assembly, Kit, Faydark, Clan, Crushbone, Kelethin, Tranquilsong, Helms, Bracers, Armguards, Boots, Greaves · request · variable • SummonCursorItem Melodic Assembly Kit #17368 |
| event\_say · 11 | e.message:findi("bracer") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L12) 1, Brick, Crude, Bronze, Giant, Wasp, Venom, Sac, Basilisk, Hatchling, Hide, Bandage, Bracer, Tranquilsong • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 14 | e.message:findi("helm") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L15) 2, Bricks, Crude, Bronze, 1, Faerie, Wing, Royal, Jelly, Mead, Helm, Tranquilsong, assembly, material • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 17 | e.message:findi("armguard") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L18) 2, Bricks, Crude, Bronze, Wasp, Wings, 1, Large, Widow, Abdomen, Medium, Quality, Wolf, Skin • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 20 | e.message:findi("boot") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L21) 3, Bricks, Crude, Bronze, 1, Severed, Orc, Foot, 2, Pixie, Wings, Brownie, Parts, Silk • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 23 | e.message:findi("greave") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L24) 4, Bricks, Crude, Bronze, 1, Orc, Skull, Scalp, Fibula, Greaves, Tranquilsong, assembly, material, combine • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 26 | e.message:findi("gauntlet") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L27) 3, Bricks, Crude, Bronze, 1, Spider, Legs, Orc, Sternum, Head, Humerus, Gauntlets, Tranquilsong, assembly • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 29 | e.message:findi("breastplate") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L30) 5, Bricks, Crude, Bronze, 1, Orc, Fibula, Pristine, Forest, Drakeling, Scale, Golden, Bandit, Tooth · request • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 32 | e.message:findi("final exercise") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L33) Clan, Crushbone, Freeport, Orc, Therefore, definitely, infiltrate, received, recently, retrieve · directions, question · variable |
| event\_say · 34 | e.message:findi("retrieve the lute") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L35) Fantastic, 2, Orc, Jawbones, against, return, united, found, prove · request · variable |
| event\_trade · 42 | Fractured Orc Jawbone #22694 + Fractured Orc Jawbone #22694 + Sarialiyn's Lute #27540 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sarialiyn_Tranquilsong.lua#L43) gratitude, battles, carried, sincere, victory · request, gratitude · variable • QuestReward Long Sword of the Tranquilsong #27533 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01416

**Sindl Talonstrike** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sindl_Talonstrike.lua)

NPC candidates 54107

**Inputs** · hail / soldiers of tunare / harvesters

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sindl_Talonstrike.lua#L3) \[Soldiers of Tunare / harvesters\] · Kelethin, Soldiers, Tunare, harvesters, vegetation, glorious, shelters, grounds · greeting, question |
| event\_say · 4 | e.message:findi("soldiers of tunare") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sindl_Talonstrike.lua#L5) Soldiers, Tunare, Fier, Dal, Koada, Imagine, comprised, koada'dal, fier'dal, genesis, nurture |
| event\_say · 6 | e.message:findi("harvesters") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sindl_Talonstrike.lua#L7) Kelethin, vegetation, employed, warriors, grounds, hunters |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01417

**Soulbinder Oakstout** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Soulbinder_Oakstout.lua)

NPC candidates 54179

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Soulbinder_Oakstout.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Soulbinder_Oakstout.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01418

**Sylia Windlehands** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sylia_Windlehands.lua)

NPC candidates 54092

**Inputs** · hail / spiderling silk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sylia_Windlehands.lua#L3) \[fetch spiderling silk\] · Salutations, Song, Weavers, Carry, spiderling, gratitude, addition, replace, strings · request, question |
| event\_say · 4>5 | e.message:findi("spiderling silk") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sylia_Windlehands.lua#L6) Gather, spiderling, spirited, hunting, friend, return · request |
| event\_say · 4>7 | e.message:findi("spiderling silk") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sylia_Windlehands.lua#L8) dedication, discuss, matters, cause, prove |
| event\_say · 4>9 | e.message:findi("spiderling silk") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sylia_Windlehands.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 18 | A tattered note #18783 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sylia_Windlehands.lua#L19) Sylia, Let's, training, started, friend, humble, guild · greeting, question • Faction Song Weavers #401 100 • QuestReward Faded Brown Tunic\* #13534 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 100 and Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Sylia_Windlehands.lua#L23) Splendid, bard, fine, keep, tune • Faction Song Weavers #401 5 • QuestReward Hand Drum #13000 · XP 100 · coin 0c 0s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01419

**Tilania Shadowwalker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua)

NPC candidates 54073

**Inputs** · hail / training / i am a rogue of tunare / magical armor materials / continue / coif / bracer / sleeve / boot / legplate / gauntlet / tunic / favor / specific item

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L3) \[training\] · Scouts, Tunare, unimaginable, adventures, abilities, training, wherever · greeting · variable |
| event\_say · 4 | e.message:findi("training") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L5) \[rogue of Tunare\] · Tunare, However, assassins, exercises, intended, training, another · directions |
| event\_say · 6 | e.message:findi("i am a rogue of tunare") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L7) \[magical armor materials\] · Excellent, Faydark, respectively, gathering, materials, fighting, required · request · variable |
| event\_say · 8 | e.message:findi("magical armor materials") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L9) \[continue\] · First, Assassins, Mail, Assembly, Kit, Inside, Tunarean, Scouts, Armor, applicable, quantities, completed, different, materials • SummonCursorItem Assassins Mail Assembly Kit #17365 |
| event\_say · 11 | e.message:findi("continue") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L12) \[want / Coifs / Bracers / Sleeves / Boots / Legplates / Gauntlets / Tunics\] · Simply, Coifs, Bracers, Sleeves, Boots, Legplates, Gauntlets, Tunics, material, patterns, provide, recipes, armor |
| event\_say · 13 | e.message:findi("coif") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L14) 2, Bricks, Crude, Bronze, 1, Pixie, Wing, Ruined, Wolf, Pelt, Bottle, Coif, Tunarean, Scout • SummonCursorItem An Enchanted Coif Pattern #22671 |
| event\_say · 16 | e.message:findi("bracer") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L17) 1, Brick, Crude, Bronze, 2, Wasp, Wings, Faerie, Wing, Cask, Bracer, Tunarean, Scout, assembly • SummonCursorItem An Enchanted Bracer Pattern #22672 |
| event\_say · 19 | e.message:findi("sleeve") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L20) 2, Bricks, Crude, Bronze, 1, Fairy, Dust, Royal, Jelly, Elven, Wine, Sleeves, Tunarean, Scout • SummonCursorItem An Enchanted Sleeves Pattern #22673 |
| event\_say · 22 | e.message:findi("boot") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L23) 3, Bricks, Crude, Bronze, 1, Basilisk, Hatchling, Hide, Orc, Hatchet, Bottle, Milk, Boots, Tunarean • SummonCursorItem An Enchanted Boots Pattern #22674 |
| event\_say · 25 | e.message:findi("legplate") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L26) 4, Bricks, Crude, Bronze, 2, Orc, Eyes, 1, Scalp, Raw, Bamboo, Legplates, Tunarean, Scout • SummonCursorItem An Enchanted Legplates Pattern #22675 |
| event\_say · 28 | e.message:findi("gauntlet") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L29) 3, Bricks, Crude, Bronze, 1, Orc, Head, Skull, 2, Bat, Wings, Gauntlets, Tunarean, Scout • SummonCursorItem An Enchanted Gauntlets Pattern #22676 |
| event\_say · 31 | e.message:findi("tunic") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L32) \[favor\] · 5, Bricks, Crude, Bronze, 1, Coyote, Skull, Orc, Ribcage, Pristine, Forest, Drakeling, Scale, Crushbone · request • SummonCursorItem An Enchanted Tunic Pattern #22677 |
| event\_say · 34 | e.message:findi("favor") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L35) \[specific items\] · weaponcrafting, completed, exercises, crafting, practice |
| event\_say · 36 | e.message:findi("specific item") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L37) 1, Preserved, Orc, Hide, 2, Rotting, Teeth, Faydark, Clan, Crushbone, training, daggers, inhabit, quality · request, directions, gratitude |
| event\_trade · 44 | Preserved Orc Hide #27535 + Rotting Orc Tooth #27536 + Rotting Orc Tooth #27536 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tilania_Shadowwalker.lua#L45) Excllent, Here's, reward · gratitude • QuestReward Tunarean Scouts Training Dagger #27530 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01420

**Tylfon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua)

NPC candidates 54091

**Inputs** · hail / silvermesh legging / earn the legging / gem of tunare / elmion hendrys

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L3) Scout, Tunare, daggers, rusty, takes, worth, gold · trade, question |
| event\_say · 4 | e.message:findi("silvermesh legging") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L5) \[willing to earn the leggings\] · Scout, Scouts, Tunare, Besides, protection, silvermesh, leggings, wearer's, against · standing, question |
| event\_say · 6>7 | e.message:findi("earn the legging") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L8) \[Gem of Tunare / Elmion Hendrys\] · Faldor, Hendrys, Gem, Tunare, Faydwer, Elmion, brother, former, stolen, unable, learn · question |
| event\_say · 6>9 | e.message:findi("earn the legging") → player:GetFaction(NPC) == 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L10) Scouts, Tunare, Crushbone, Orcs, quarrel, prove, speak, worth, less |
| event\_say · 6>11 | e.message:findi("earn the legging") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L12) Scouts, Tunare, Run, foolish, member, loyal, speak, truly · standing, question |
| event\_say · 14 | e.message:findi("gem of tunare") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L15) \[Elmion Hendrys\] · Gem, Tunare, Scouts, Tunare's, Kelethin, Alas, Faldor, Hendrys, Elmion, whereabouts, discovered, properties, represents, lightning |
| event\_say · 16 | e.message:findi("elmion hendrys") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L17) Seek, Fier, Dal, Elmion, adventuring, fier'dal, patrons, telling, estate · directions |
| event\_trade · 24 | A tattered note #18784 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L25) Hmm, Let's, improving, valuable, yourself, protect, started • Faction Scouts of Tunare #316 100 • QuestReward Old Worn Gray Tunic\* #13535 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 100 and Rusty Dagger #7007 + Rusty Dagger #7007 + gold 2 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L29) Here's, Remember, operation, surprised, tightest, richest, smaller • Faction Scouts of Tunare #316 1 • QuestReward Tarnished Dagger #7021 · XP 500 · coin 0c math.random(5)s 0g 0p |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 100 and Rusty Dagger #13346 + Rusty Dagger #13346 + gold 2 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L34) Here's, Remember, operation, surprised, tightest, richest, smaller • Faction Scouts of Tunare #316 1 • QuestReward Tarnished Dagger #7021 · XP 500 · coin 0c math.random(5)s 0g 0p |
| event\_trade · 38 | player:GetFactionValue(NPC) \>= 100 and Rusty Dagger #7007 + Rusty Dagger #13346 + gold 2 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L39) Here's, Remember, operation, surprised, tightest, richest, smaller • Faction Scouts of Tunare #316 1 • QuestReward Tarnished Dagger #7021 · XP 500 · coin 0c math.random(5)s 0g 0p |
| event\_trade · 43 | player:GetFactionValue(NPC) \>= 100 and Emerald Shard #13322 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Tylfon.lua#L44) Excellent, Tunare, trouble, rogue, turn · variable • QuestReward Silvermesh Leggings #3315 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

