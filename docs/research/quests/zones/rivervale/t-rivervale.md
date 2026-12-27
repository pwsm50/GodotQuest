# Rivervale · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Ace Slighthand](#t03834) · [Bartle Barnick](#t03835) · [Beek Guinders](#t03836) · [Bipdo Hargin](#t03837) · [Blinza Toepopal](#t03838) · [Bodbin Gimple](#t03839) · [Charlotte Diggs](#t03840) · [Daleen Leafsway](#t03841) · [Dalorio Blistbobble](#t03842) · [Deputy Alltin](#t03843) · [Deputy Antana](#t03844) · [Deputy Banto](#t03845) · [Deputy Beedo](#t03846) · [Deputy Cheel](#t03847) · [Deputy Chopo](#t03848) · [Deputy Deego](#t03849) · [Deputy Dopkin](#t03850) · [Deputy Finlip](#t03851) · [Deputy Fozon](#t03852) · [Deputy Goltin](#t03853) · [Deputy Gozan](#t03854) · [Deputy Heepo](#t03855) · [Deputy Higley](#t03856) · [Deputy Higrin](#t03857) · [Deputy Hiltop](#t03858) · [Deputy Jeggin](#t03859) · [Deputy Kapop](#t03860) · [Deputy Leeot](#t03861) · [Deputy Lowmot](#t03862) · [Deputy Millin](#t03863) · [Deputy Niepo](#t03864) · [Deputy Olo](#t03865) · [Deputy Percin](#t03866) · [Deputy Pigon](#t03867) · [Deputy Pittin](#t03868) · [Deputy Quillto](#t03869) · [Deputy Raynin](#t03870) · [Deputy Regno](#t03871) · [Deputy Rollin](#t03872) · [Deputy Sertlin](#t03873) · [Deputy Shelmy](#t03874) · [Deputy Tilo](#t03875) · [Deputy Tizzin](#t03876) · [Deputy Tocat](#t03877) · [Deputy Tonlo](#t03878) · [Deputy Zopo](#t03879) · [Fiddy Bobick](#t03880) · [Flyndia Deeppockets](#t03881) · [Gaffin Deeppockets](#t03882) · [Gapeers Johhanis](#t03883) · [Hendi Mrubble](#t03884) · [Hibbs Rootenpaw](#t03885) · [Ilscent Tagglefoot](#t03886) · [Jimji Bottletoe](#t03887) · [Kaya Cloudfoot](#t03888) · [Kevlin Diggs](#t03889) · [Kizzie Mintopp](#t03890) · [Lendel Deeppockets](#t03891) · [Mac Deeppockets](#t03892) · [Mangler](#t03893) · [Marshal Anrey](#t03894) · [Marshal Ghobber](#t03895) · [Marshal Lanena](#t03896) · [Mayor Gubbin](#t03897) · [Meeka Diggs](#t03898) · [Megosh Thistlethorn](#t03899) · [Nillipuss](#t03900) · [Reebo Leafsway](#t03901) · [Rellix](#t03902) · [Rueppy Kutpurse](#t03903) · [Shakey Scarecrow](#t03904) · [Sheriff Roglio](#t03905) · [Silna Songsmith](#t03906) · [Soulbinder Hoggle Grubbytoe](#t03907) · [Teelie Meegles](#t03908) · [Thekela Meepup](#t03909) · [Toelia Snuckery](#t03910) · [Twippie Diggs](#t03911) · [Uner Gnarltrunk](#t03912)

## T03834

**Ace Slighthand** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ace_Slighthand.lua)

NPC candidates 19090

**Inputs** · Hail / kevlin / gold

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ace_Slighthand.lua#L8) \[Kevlin / task\] · Fool's, Gold, Don't, Kevlin, interested, looking, welcome, afford, drink · greeting, trade, conflict |
| event\_say · 9>10 | e.message:findi("kevlin") → player:GetFactionValue(NPC) \>= 100 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ace_Slighthand.lua#L11) \[gold\] · Kevlin, Diggs, Rivervale, Deeppockets, Mayor, Gubbin, collect, someone, across, family, friend · request, trade |
| event\_say · 9>12 | e.message:findi("kevlin") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ace_Slighthand.lua#L13) dedication, discuss, matters, cause, prove |
| event\_say · 9>14 | e.message:findi("kevlin") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ace_Slighthand.lua#L15) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 17>18 | e.message:findi("gold") → player:GetFactionValue(NPC) \>= 100 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ace_Slighthand.lua#L19) Mangler, cutpurse, mangled, leaves, keeps, money · request |
| event\_say · 17>20 | e.message:findi("gold") → player:GetFactionValue(NPC) \>= 0 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ace_Slighthand.lua#L21) dedication, discuss, matters, cause, prove |
| event\_say · 17>22 | e.message:findi("gold") → otherwise | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ace_Slighthand.lua#L23) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 100 and Kevlin's Debt #13182 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ace_Slighthand.lua#L32) Heh, career, ahead, work • QuestReward none · XP 30 · coin math.random(0,10)c math.random(0,5)s 0g 0p |
| event\_trade · 34 | otherwise | return\_items NPC, player, e.trade |

## T03835

**Bartle Barnick** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua)

NPC candidates 19043

**Inputs** · hail / moss toe cap / moss toe bracer / moss toe gloves / moss toe boots / moss toe sleeves / moss toe leggings / moss toe tunic / silk thread / sewing kit / loom

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L3) Druid, Storm, Reapers, Hibbs, Rivervale, Reebo, necessities, outfitted, traveling, clothing, promised · request |
| event\_say · 4 | e.message:findi("moss toe cap") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L5) \[silk thread\] · Moss, Toe, Cap, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, assemble, combine, require • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 8 | e.message:findi("moss toe bracer") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L9) \[silk thread\] · Moss, Toe, Bracer, Mail, Assembly, Kit, Tattered, Wristband, Pattern, components, necessary, assemble, combine, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 12 | e.message:findi("moss toe gloves") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L13) \[silk thread\] · Moss, Toe, Gloves, Mail, Assembly, Kit, Tattered, Glove, Pattern, components, necessary, assemble, combine, require • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 16 | e.message:findi("moss toe boots") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L17) \[silk thread\] · Moss, Toe, Boots, Mail, Assembly, Kit, Tattered, Boot, Pattern, components, necessary, assemble, combine, require • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 20 | e.message:findi("moss toe sleeves") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L21) \[silk thread\] · Moss, Toe, Sleeves, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, assemble, combine, patella • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 24 | e.message:findi("moss toe leggings") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L25) \[silk thread\] · Moss, Toe, Leggings, Mail, Assembly, Kit, Tattered, Pants, Pattern, components, necessary, assemble, combine, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 28 | e.message:findi("moss toe tunic") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L29) \[silk thread\] · Moss, Toe, Tunic, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, undamaged, assemble, combine • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 32 | e.message:findi("silk thread") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L33) \[sewing kit / loom\] · Silk, Thread, Two, spiderling, community, combined, create, sewing |
| event\_say · 34 | e.message:findi("sewing kit") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L35) Meeka, Diggs, Rivervale, Fools, Gold, Tavern, peddles, provide, behind, center, sewing · trade |
| event\_say · 36 | e.message:findi("loom") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L37) Meeka, Diggs, Rivervale, Fools, Gold, Tavern, peddles, provide, behind, center, sewing · trade |
| event\_trade · 47 | Letter to Bartle Barnick #19629 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bartle_Barnick.lua#L48) \[moss toe cap / moss toe bracer / moss toe gloves / moss toe boots / moss toe sleeves / moss toe leggings / moss toe tunic\] · Karana, Storm, Reapers, Moss, Toe, Leather, comfortable, components, protective, according, assembled · question • QuestReward Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03836

**Beek Guinders** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Beek_Guinders.lua)

NPC candidates 19016, 19112

**Inputs** · hail / help / heal / gather some thing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Beek_Guinders.lua#L3) \[help\] · Hay, enthusiastically, moment, trying, waves, young · directions · variable |
| event\_say · 4 | e.message:findi("help") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Beek_Guinders.lua#L5) \[gather some things\] · Seems, experimenting, supplies, hurting, methods, running · request, directions |
| event\_say · 6 | e.message:findi("heal") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Beek_Guinders.lua#L7) Hendi, Mrubble, responsibility, speak, stuck, duty |
| event\_say · 8 | e.message:findi("gather some thing") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Beek_Guinders.lua#L9) Ahhh, Okay, Thicket, Hurry, completely, excellent, berries, handful, perfect · directions |
| event\_trade · 17 | A tattered note #18731 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Beek_Guinders.lua#L18) Aye, Beek, Guinders, Chapel, Mischief, Wear, guildmaster, fur-footed, welcome, friend, apart · greeting • Faction Priests of Mischief #300 100 • Faction Mayor Gubbin #286 15 • Faction Guardians of the Vale #263 15 • QuestReward Faded Gold Felt Tunic\* #13538 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 23 | Berries #13045 + Ruined Wolf Pelt #13782 + Ruined Wolf Pelt #13782 + Black Wolf Skin #13758 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Beek_Guinders.lua#L24) Here's, materials, troubles, friend, little, found · directions, standing • Faction Priests of Mischief #300 3 • Faction Mayor Gubbin #286 1 • Faction Guardians of the Vale #263 1 • QuestReward pool Spell: Strike #15014 \| Spell: Flash of Light #15201 \| Spell: Divine Aura #15207 \| Spell: Lull #15208 \| Spell: Gate #16303 · XP 5000 · coin math.random(10)c math.random(10)s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03837

**Bipdo Hargin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bipdo_Hargin.lua)

NPC candidates 19041

**Inputs** · hail / thorn mail coif / thorn mail bracer / thorn mail gloves / thorn mail boots / thorn mail sleeves / thorn mail leggings / thorn mail tunic / silk thread

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bipdo_Hargin.lua#L3) alone, leave, busy · standing |
| event\_say · 4 | e.message:findi("thorn mail coif") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bipdo_Hargin.lua#L5) \[silk thread\] · Thorn, Mail, Coif, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, assemble, combine • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 7 | e.message:findi("thorn mail bracer") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bipdo_Hargin.lua#L8) \[silk thread\] · Thorn, Mail, Bracer, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, assemble, combine • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 10 | e.message:findi("thorn mail gloves") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bipdo_Hargin.lua#L11) \[silk thread\] · Thorn, Mail, Gloves, Assembly, Kit, Tattered, Glove, Pattern, components, drakeling, necessary, assemble, combine • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 13 | e.message:findi("thorn mail boots") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bipdo_Hargin.lua#L14) \[silk thread\] · Thorn, Mail, Boots, Assembly, Kit, Tattered, Boot, Pattern, components, drakeling, necessary, assemble, combine • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 16 | e.message:findi("thorn mail sleeves") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bipdo_Hargin.lua#L17) \[silk thread\] · Thorn, Mail, Sleeves, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, assemble, combine • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 19 | e.message:findi("thorn mail leggings") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bipdo_Hargin.lua#L20) \[silk thread\] · Thorn, Mail, Leggings, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, assemble, combine • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 22 | e.message:findi("thorn mail tunic") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bipdo_Hargin.lua#L23) \[silk thread\] · Thorn, Mail, Tunic, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, assemble, pristine • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 25 | e.message:findi("silk thread") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bipdo_Hargin.lua#L26) 2, spiderling, together, combine, sewing, thread |
| event\_trade · 33 | Letter to Bipdo Hargin #19627 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bipdo_Hargin.lua#L34) \[thorn mail coif / thorn mail bracer / thorn mail gloves / thorn mail boots / thorn mail sleeves / thorn mail leggings / thorn mail tunic\] · Pleased, Megosh's, Megosh, Rivervales, Thorn, Mail, assembling, components, according, assembled, construct · variable • QuestReward Mail Assembly Kit #17124 |
| event\_trade · 36 | otherwise | return\_items NPC, player, e.trade |

## T03838

**Blinza Toepopal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Blinza_Toepopal.lua)

NPC candidates 19088

**Inputs** · hail / jillin / stew

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "jillin", 550000 |
| event\_timer · 6 | e.timer == "jillin" | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Blinza_Toepopal.lua#L7) \[Jillin\] · Jillin, Hrumph · question |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Blinza_Toepopal.lua#L13) Fool's, Gold, Cards, upstairs, welcome, drinks, down · greeting, trade, conflict · variable |
| event\_say · 14 | e.message:findi("jillin") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Blinza_Toepopal.lua#L15) \[stew\] · Jillin, Deputy, Lowmot, Guardian, Stronghold, Mayor, Gubbin, supposed, courier, hates, ready, cold · request |
| event\_say · 16 | e.message:findi("stew") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Blinza_Toepopal.lua#L17) Lowmot, Deputy, Jillin, Hurry, already, getting, usually, quite, cold • SummonCursorItem Carrot Stew #13959 |
| event\_trade · 25 | Crate of Carrots #13958 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Blinza_Toepopal.lua#L26) \[Jillin\] · Jillin, freshest, carrots, mayor, money, upset · question • Faction Deeppockets #241 1 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward none · XP 10 · coin 1c 0s 0g 0p |
| event\_trade · 33 | Crate of Fine Carrots #13957 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Blinza_Toepopal.lua#L34) \[Jillin\] · Reebo, Excuse, Hmm, Jillin, excellent, preparing, carrots, payment, perfect · question • Faction Deeppockets #241 5 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward none · XP 20 · coin math.random(5)c math.random(2)s 0g 0p |
| event\_trade · 41 | Crate of Rotten Carrots #13971 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Blinza_Toepopal.lua#L42) Reebo, carrots, rotten, trying, mayor, sense · request, question • Faction Deeppockets #241 -5 • Faction Circle of Unseen Hands #223 -1 • Faction Merchants of Rivervale #292 1 • Faction Coalition of Tradefolk Underground #336 -1 • Faction Carson McCabe #329 -1 • QuestReward Crate of Rotten Carrots #13972 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03839

**Bodbin Gimple** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bodbin_Gimple.lua)

NPC candidates 19074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Sharpened Storm Reaper Machete #19661 + Ruined Thorn Drakeling Scales #19612 | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bodbin_Gimple.lua#L4) Yer, Megosh's, Ranger, Storm, Reapers, drakeling, fashions, polishes, trainees, another • Faction Merchants of Rivervale #292 5 • Faction Deeppockets #241 1 • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Coalition of Tradefolk Underground #336 -1 • QuestReward Storm Reaper Thorn Machete #19687 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · 11 | Sharpened Storm Reaper Scimitar #19663 + Large Fruit Bat Wing #19616 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bodbin_Gimple.lua#L12) Yer, Hibbs, Druid, Storm, Reapers, fashions, polishes, scimitar, trainees, another • Faction Merchants of Rivervale #292 5 • Faction Deeppockets #241 1 • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Coalition of Tradefolk Underground #336 -1 • QuestReward Storm Reaper Initiate Scimitar #19686 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · 19 | Sharpened Bravefoot Short Sword #19662 + Large Snake Skin #13060 | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Bodbin_Gimple.lua#L20) Yer, Kayas, Paladin, Storm, Reapers, fashions, polishes, trainees, another, suppose • Faction Merchants of Rivervale #292 5 • Faction Deeppockets #241 1 • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Coalition of Tradefolk Underground #336 -1 • QuestReward Bravefoot Short Sword #19685 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · 27 | otherwise | return\_items NPC, player, e.trade |

## T03840

**Charlotte Diggs** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Charlotte_Diggs.lua)

NPC candidates 19106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 100000 |
| event\_timer · 6 | e.timer == "pick\_up" and NPC:CheckGround() | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Charlotte_Diggs.lua#L7) ground, picks • set\_timer "pick\_up", math.random(3, 150)\*1000 |

## T03841

**Daleen Leafsway** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Daleen_Leafsway.lua)

NPC candidates 19079

**Inputs** · hail / starving / turnips

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "blurt", 600000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Daleen_Leafsway.lua#L8) Tagglefoot's, Farm, Karana, vegetables, mystical, blessed, harvest, nothing · greeting · variable |
| event\_say · 9>10 | e.message:findi("starving") → player:GetFactionValue(NPC) \>= 100 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Daleen_Leafsway.lua#L11) \[turnips\] · Deputy, Eigon, supposed, someone, turnips, forgot, nicely · request |
| event\_say · 9>12 | e.message:findi("starving") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Daleen_Leafsway.lua#L13) dedication, discuss, matters, cause, prove |
| event\_say · 9>14 | e.message:findi("starving") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Daleen_Leafsway.lua#L15) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 17>18 | e.message:findi("turnips") → player:GetFactionValue(NPC) \>= 100 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Daleen_Leafsway.lua#L19) payment, gives, sorry, keep · gratitude • SummonCursorItem Sack of Turnips #16165 |
| event\_say · 17>21 | e.message:findi("turnips") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Daleen_Leafsway.lua#L22) dedication, discuss, matters, cause, prove |
| event\_say · 17>23 | e.message:findi("turnips") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Daleen_Leafsway.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_timer · 30 | e.timer == "blurt" | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Daleen_Leafsway.lua#L31) \[starving\] · Dear, starving, believe, forgot, can't |

## T03842

**Dalorio Blistbobble** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua)

NPC candidates 19018

**Inputs** · hail / trade / special recipes / collect the necessary item / ready to get started / helm / bracer / armguard / boot / greave / gauntlet / breastplate / small assignments / seek retribution

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L3) \[trade\] · Zonkers, Guardians, Vale, Dalorio, nonetheless, meanwhile, guidance, training, working · variable |
| event\_say · 4 | e.message:findi("trade") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L5) \[special recipes\] · Blacksmithing, blacksmith, collecting, everything, interested, different · variable |
| event\_say · 6 | e.message:findi("special recipes") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L7) \[collect the necessary items\] · Proudfoot, Platemail, apprentice, necessary, perfected, recently, smithing · request · variable |
| event\_say · 8 | e.message:findi("collect the necessary item") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L9) \[ready to get started\] · Warrior, Vale, Proudfoot, Platemail, dangerous, fashioned, necessary, assembly, business · request, question · variable |
| event\_say · 10 | e.message:findi("ready to get started") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L11) \[want / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Platemail, Inside, Rivervale, Vale, Proudfoot, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, Breastplate, surroundings · variable • SummonCursorItem Dalorio\`s Assembly Kit #17248 |
| event\_say · 13 | e.message:findi("helm") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L14) 2, Bricks, Crude, Iron, Ore, 1, Large, Yellowjacket, Tarsus, Ruined, Wolf, Pelt, Jumjum, Juice · request · variable • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 16 | e.message:findi("bracer") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L17) Alrighty, 2, Bricks, Crude, Iron, Ore, 1, Thorn, Drakeling, Scale, Fire, Beetle, Eyes, Lettuce · request · variable • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 19 | e.message:findi("armguard") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L20) Been, Halflings, Round, 3, Bricks, Crude, Iron, Ore, 2, Rat, Whiskers, Mossy, Pelts, 1 · question · variable • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 22 | e.message:findi("boot") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L23) Fantastic, Proudfoot, Boot, Material, Platemail, Boots, 2, Bricks, Crude, Iron, Ore, Bat, Wings, Water · request • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 25 | e.message:findi("greave") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L26) Greaves, Halfling, Warriors, 4, Bricks, Crude, Iron, Ore, 2, Ruined, Mossy, Rat, Pelts, Thick · request • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 28 | e.message:findi("gauntlet") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L29) 3, Bricks, Crude, Iron, Ore, 1, Thorn, Drakeling, Scale, Large, Fruit, Bat, Fur, Rat · request • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 31 | e.message:findi("breastplate") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L32) \[small assignments\] · Proudfoot, Breastplate, Material, 5, Bricks, Crude, Iron, Ore, 1, Giant, Fruit, Bat, Wing, Rib · request, question • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 34 | e.message:findi("small assignments") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L35) \[seek retribution\] · Runnyeye, However, retribution, halfling, homeland, attacks, goblins · directions, conflict · variable |
| event\_say · 36 | e.message:findi("seek retribution") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L37) Runnyeye, Lord, Pickclaw, Rivervale, 4, bloodthirsty, documents, alliance, monsters, obtained · request, directions, gratitude, conflict · variable |
| event\_trade · 43 | War Documents pg1 #22940 + War Documents pg2 #22941 + War Documents pg3 #22942 + War Documents pg4 #22943 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Dalorio_Blistbobble.lua#L44) Rivervale, Hall, Heroes, Warhumago, Vale, documents, prepared, whatever, loyalty, decide · request, gratitude • Faction Guardians of the Vale #263 10 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 1 • QuestReward Edge of the Proudfoot #22945 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03843

**Deputy Alltin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Alltin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03844

**Deputy Antana** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua)

NPC candidates 19010

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Antana.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03845

**Deputy Banto** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua)

NPC candidates 19008

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Banto.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03846

**Deputy Beedo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Beedo.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03847

**Deputy Cheel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Cheel.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03848

**Deputy Chopo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua)

NPC candidates 19004

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Chopo.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03849

**Deputy Deego** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Deego.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03850

**Deputy Dopkin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua)

NPC candidates 19073

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Dopkin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03851

**Deputy Finlip** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Finlip.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03852

**Deputy Fozon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Fozon.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03853

**Deputy Goltin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua)

NPC candidates 19014

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Goltin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03854

**Deputy Gozan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Gozan.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03855

**Deputy Heepo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Heepo.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03856

**Deputy Higley** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua)

NPC candidates 19108

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higley.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03857

**Deputy Higrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua)

NPC candidates 19013

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Higrin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03858

**Deputy Hiltop** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Hiltop.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03859

**Deputy Jeggin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Jeggin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03860

**Deputy Kapop** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua)

NPC candidates 19003

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Kapop.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03861

**Deputy Leeot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua)

NPC candidates 19006

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Leeot.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03862

**Deputy Lowmot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua)

NPC candidates 19111

**Inputs** · hail / nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L3) Deputy, Lowmot, Guardian, Stronghold, organizing, addition, charge, duties, meals · greeting · variable |
| event\_say · 4 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L5) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 6 | e.message:findi("farm") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L7) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 8 | e.message:findi("kithicor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L9) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L11) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 12 | e.message:findi("mischief") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L13) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 14 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L15) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 16 | e.message:findi("cleric guild") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L17) Priests, Mischief, Chapel, services, hold |
| event\_say · 18 | e.message:findi("gubbin") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L19) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 20 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L21) Rivervale, Mayor, Gubbin, governed |
| event\_say · 22 | e.message:findi("misty") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L23) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 24 | e.message:findi("weapon") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L25) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 26 | e.message:findi("kevlin") or e.message:findi("armor") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L27) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 28 | e.message:findi("loom") or e.message:findi("sewing") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L29) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 30 | e.message:findi("forge") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L31) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · 38 | Carrot Stew #13959 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Lowmot.lua#L39) Jillin, Helping, Blinza, Quite, Mayor, Gubbin, pleased, indeed, thanks, sorry, woman · gratitude, question • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • QuestReward none · XP 10 · coin math.random(5)c math.random(2)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03863

**Deputy Millin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua)

NPC candidates 19107

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Millin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03864

**Deputy Niepo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Niepo.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03865

**Deputy Olo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Olo.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03866

**Deputy Percin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua)

NPC candidates 19012

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Percin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03867

**Deputy Pigon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pigon.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03868

**Deputy Pittin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Pittin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03869

**Deputy Quillto** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua)

NPC candidates 19005

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Quillto.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03870

**Deputy Raynin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua)

NPC candidates 19002

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Raynin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03871

**Deputy Regno** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua)

NPC candidates 19009

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Regno.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03872

**Deputy Rollin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua)

NPC candidates 19007

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Rollin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03873

**Deputy Sertlin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua)

NPC candidates 19011

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Sertlin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03874

**Deputy Shelmy** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua)

NPC candidates 19109

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Shelmy.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03875

**Deputy Tilo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tilo.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03876

**Deputy Tizzin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tizzin.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03877

**Deputy Tocat** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tocat.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03878

**Deputy Tonlo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua)

NPC candidates 19110

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Tonlo.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03879

**Deputy Zopo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L3) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 4 | e.message:findi("farm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L5) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 6 | e.message:findi("kithicor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L7) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L9) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 10 | e.message:findi("mischief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L11) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 12 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L13) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 14 | e.message:findi("cleric guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L15) Priests, Mischief, Chapel, services, hold |
| event\_say · 16 | e.message:findi("gubbin") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L17) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 18 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L19) Rivervale, Mayor, Gubbin, governed |
| event\_say · 20 | e.message:findi("misty") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L21) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 22 | e.message:findi("weapon") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L23) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 24 | e.message:findi("kevlin") or e.message:findi("armor") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L25) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 26 | e.message:findi("loom") or e.message:findi("sewing") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L27) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 28 | e.message:findi("forge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Deputy_Zopo.lua#L29) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03880

**Fiddy Bobick** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Fiddy_Bobick.lua)

NPC candidates 19083

**Inputs** · Hail / sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 8 | e.wp == 6 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Fiddy_Bobick.lua#L9) Wickystick, send · question |
| event\_say · 14 | e.message:findi("Hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Fiddy_Bobick.lua#L15) Ahoy, Fiddy, Bobick, Norrath, North, South, East, West, Prexus, Obviously, greatest, halfling, returned, survived · directions, gratitude, question |
| event\_say · 16 | e.message:findi("sent me") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Fiddy_Bobick.lua#L17) Wickystick, That's, Piranha, They're, Fiddy, Deputy, chomping, infested, blasted, buggers, finally · request, hunt, question · variable |
| event\_trade · 24 | Piranha Tooth #13929 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Fiddy_Bobick.lua#L25) Whew, They're, Fishslayers, Let's, village, saving, statue, erect, gonna • Faction Merchants of Rivervale #292 1 • Faction Deeppockets #241 1 • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Coalition of Tradefolk Underground #336 -1 • QuestReward pool Water Flask #13006 \| Ration #13007 \| Bottle of Kalish #13016 \| Short Ale #13018 \| Wrist Pouch #17001 · XP 200 · coin 0c math.random(8)s math.random(0,3)g 0p |
| event\_trade · 32 | otherwise | return\_items NPC, player, e.trade |

## T03881

**Flyndia Deeppockets** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Flyndia_Deeppockets.lua)

NPC candidates 19089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Flyndia_Deeppockets.lua#L8) ground, picks |

## T03882

**Gaffin Deeppockets** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gaffin_Deeppockets.lua)

NPC candidates 19070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "lenny", 950000 |
| event\_timer · 6 | e.timer == "lenny" | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gaffin_Deeppockets.lua#L7) Lenny, Stanos, Circle, Whatcha, business, calling, markers, problem, reckon · question • signal Lendel\_Deeppockets · 19062, 1 |

## T03883

**Gapeers Johhanis** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua)

NPC candidates 19030, 19065

**Inputs** · Hail / what specimens / owe / special sample / do.\* for you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9>10 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("Hail") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L11) \[specimens\] · Gapeers, unfortunate, obviously, specimens, chambers, entering · warning |
| event\_say · 9>12>13 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("what specimens") → player:GetFactionValue(NPC) \>= 50 | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L14) \[owe\] · Gapeers's, accidentally, specimens, beakers, explain, ruining · question |
| event\_say · 9>12>15 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("what specimens") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L16) dedication, discuss, matters, cause, prove |
| event\_say · 9>12>17 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("what specimens") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 9>20>21 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("owe") → player:GetFactionValue(NPC) \>= 50 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L22) \[special samples\] · Products, unfortunates, horrendous, drowned, refused, remains · directions · variable |
| event\_say · 9>20>23 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("owe") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L24) dedication, discuss, matters, cause, prove |
| event\_say · 9>20>25 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("owe") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L26) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 9>28>29 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("special sample") → player:GetFactionValue(NPC) \>= 50 | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L30) \[do this for me\] · Wonderful, You'll, Freeport, desperation, creatures, different, actually, climates · directions, question |
| event\_say · 9>28>31 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("special sample") → player:GetFactionValue(NPC) \>= 0 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L32) dedication, discuss, matters, cause, prove |
| event\_say · 9>28>33 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("special sample") → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L34) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 9>36>37 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("do.\* for you") → player:GetFactionValue(NPC) \>= 50 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L39) Although, unfortunate, profession, specimens, goodness, ancient · request, gratitude · variable • DoAnim 50 |
| event\_say · 9>36>40 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("do.\* for you") → player:GetFactionValue(NPC) \>= 0 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L41) dedication, discuss, matters, cause, prove |
| event\_say · 9>36>42 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("do.\* for you") → otherwise | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L43) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L51 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L51) waterlogged, covered, swollen, reward, algae · gratitude |
| event\_trade · 53 | player:GetFactionValue(NPC) \>= 0 and Algae Covered Flesh #1736 + Swollen Flesh #1737 + Waterlogged Flesh #1735 | [L54 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Gapeers_Johhanis.lua#L54) Excellent, functional, beautiful, halflings, acolytes, samples · gratitude · variable • Faction Priests of Mischief #300 5 • Faction Mayor Gubbin #286 1 • Faction Guardians of the Vale #263 1 • QuestReward Acolyte's Anklet #1731 · XP 100 · coin math.random(0,15)c math.random(0,15)s math.random(0,7)g 0p |
| event\_trade · 59 | otherwise | return\_items NPC, player, e.trade |

## T03884

**Hendi Mrubble** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hendi_Mrubble.lua)

NPC candidates 19019, 19063

**Inputs** · Hail / healing / cure disease / cure poison

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hendi_Mrubble.lua#L3) \[need of healing / cure poison / cure disease\] · Church, Mischief, Hendi, Mrubble, resident, disease, healing, welcome, healer · greeting |
| event\_say · 4 | e.message:findi("healing") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hendi_Mrubble.lua#L5) Hmmm, Guardians, Rivervale, donation, piranha, charge, temple, asked |
| event\_say · 6 | e.message:findi("cure disease") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hendi_Mrubble.lua#L7) Eeww, Careful, Hendi, 10, Let's, disinfect, donation, disease, figured, service · warning, trade |
| event\_say · 8 | e.message:findi("cure poison") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hendi_Mrubble.lua#L9) Cure, stingers, poison, bixie, fetch, three · request, question |
| event\_trade · 16 | gold 10 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hendi_Mrubble.lua#L17) Fizzlethorpe, Bristlebane, silent, spirit, frail, smile, swift |
| event\_trade · 19 | Bixie Stinger #14029 + Bixie Stinger #14029 + Bixie Stinger #14029 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hendi_Mrubble.lua#L20) Fizzlethorpe, Bristlebane, silent, spirit, frail, smile, swift |
| event\_trade · 22 | Piranha Tooth #13929 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hendi_Mrubble.lua#L23) Fizzlethorpe, Bristlebane, silent, spirit, frail, smile, swift |
| event\_trade · 25 | Squad Ring #13936 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hendi_Mrubble.lua#L26) Fizzlethorpe, Bristlebane, silent, spirit, frail, smile, swift • QuestReward Squad Ring #13936 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03885

**Hibbs Rootenpaw** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hibbs_Rootenpaw.lua)

NPC candidates 19054, 19086

**Inputs** · hail / dangers / further instruction / investigation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hibbs_Rootenpaw.lua#L4) \[dangers\] · Hibbs, Rootenpaw, Master, Druid, Storm, Reapers, Rivervale, hesitate, ventured, dangers, beings, beware · warning, greeting |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dangers") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hibbs_Rootenpaw.lua#L6) \[further instruction\] · Teir, Dal, Dark, Elves, Storm, Reapers, Nektulos, Forest, Dals, Plains, Karana, Gnolls, Closer, Death · request, directions, conflict • SummonCursorItem Letter to Bartle Barnick #19629 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further instruction") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hibbs_Rootenpaw.lua#L9) \[investigation\] · Misty, Thicket, Cetelt, Storm, Reapers, Gods, Scarecrow, Old, Gourdhead, Recently, responsibility, investigation, constructed, surrounded |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("investigation") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hibbs_Rootenpaw.lua#L11) Storm, Reapers, Karana, Rivervale, occasionally, interrupted, responsible, individual, bloodshed · request, hunt |
| event\_say · 13>14 | otherwise → e.message:findi("hail") | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hibbs_Rootenpaw.lua#L15) Hibbs, Rootenpaw, Master, Druid, Storm, Reapers · greeting |
| event\_trade · 23 | A tattered note #18734 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hibbs_Rootenpaw.lua#L24) Hibbs, Rootenpaw, Storm, Reapers, Tagglefoot, Rivervale, Karana's, Here's, Reebo, Karana, bountiful, together, harvest, produce · directions, greeting • Faction Storm Reapers #355 100 • Faction Mayor Gubbin #286 10 • Faction Merchants of Rivervale #292 15 • Faction Unkempt Druids #324 -15 • QuestReward Jumjum Sack Tunic\* #13541 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Rusbek's Head #19689 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Hibbs_Rootenpaw.lua#L31) Excellent, Storm, Reaper, Rivervale, Tagglefoots, Farm, Bodbin, Gimple, Druid, Reapers, practically, sharpening, unfamiliar, finishing · request • Faction Storm Reapers #355 10 • Faction Mayor Gubbin #286 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • QuestReward Dull Storm Reaper Scimitar #19626 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03886

**Ilscent Tagglefoot** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ilscent_Tagglefoot.lua)

NPC candidates 19102

**Inputs** · hail / bind / jumjum juice

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ilscent_Tagglefoot.lua#L3) \[bind\] · Ilscent, bind, glad · greeting · variable |
| event\_say · 4>5 | e.message:findi("bind") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ilscent_Tagglefoot.lua#L6) \[jumjum juice\] · Jumjum, promised, planned, chores, myself, taking · question |
| event\_say · 4>7 | e.message:findi("bind") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ilscent_Tagglefoot.lua#L8) dedication, discuss, matters, cause, prove |
| event\_say · 4>9 | e.message:findi("bind") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ilscent_Tagglefoot.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 12>13 | e.message:findi("jumjum juice") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ilscent_Tagglefoot.lua#L14) Xanuusus, Plains, Karana, messengers, foothills, actually, grateful, normally · gratitude • SummonCursorItem Case of Jumjum Juice #13411 |
| event\_say · 12>16 | e.message:findi("jumjum juice") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ilscent_Tagglefoot.lua#L17) dedication, discuss, matters, cause, prove |
| event\_say · 12>18 | e.message:findi("jumjum juice") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Ilscent_Tagglefoot.lua#L19) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T03887

**Jimji Bottletoe** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Jimji_Bottletoe.lua)

NPC candidates 19042

**Inputs** · bravefoot helm / forge / bravefoot mail bracer / bravefoot gauntlets / bravefoot vambraces / bravefoot greaves / bravefoot breastplate / bravefoot mail boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("bravefoot helm") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Jimji_Bottletoe.lua#L3) \[forge\] · Bravefoot, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Wolf, Pelt, Large, Yellowjacket, Tergite, Mail • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 5 | e.message:findi("forge") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Jimji_Bottletoe.lua#L6) Tagglefoots, Farm, vegetable, forge, house, stand, main |
| event\_say · 7 | e.message:findi("bravefoot mail bracer") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Jimji_Bottletoe.lua#L8) \[forge\] · Bravefoot, Mail, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Wolf, Pelt, Large, Yellowjacket, Sternite • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 10 | e.message:findi("bravefoot gauntlets") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Jimji_Bottletoe.lua#L11) \[forge\] · Bravefoot, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Wolf, Pelt, Large, Yellowjacket, Tarsi • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 13 | e.message:findi("bravefoot vambraces") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Jimji_Bottletoe.lua#L14) \[forge\] · Bravefoot, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Wolf, Pelt, Giant, Yellowjacket • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 16 | e.message:findi("bravefoot greaves") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Jimji_Bottletoe.lua#L17) \[forge\] · Bravefoot, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Wolf, Pelts, Giant, Yellowjacket, Sternites • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 19 | e.message:findi("bravefoot breastplate") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Jimji_Bottletoe.lua#L20) \[forge\] · Bravefoot, Breastplate, Water, Flask, Crude, Mold, Iron, Medium, Quality, Wolf, Pelt, Giant, Yellowjacket, Thorax • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 22 | e.message:findi("bravefoot mail boots") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Jimji_Bottletoe.lua#L23) \[forge\] · Bravefoot, Mail, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Wolf, Pelts, Giant, Yellowjacket • SummonCursorItem Crude Boot Mold #19634 |
| event\_trade · 31 | Letter to Jimji Bottletoe #19628 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Jimji_Bottletoe.lua#L32) \[bravefoot helm / bravefoot mail bracer / bravefoot gauntlets / bravefoot mail boots / bravefoot vambraces / bravefoot greaves / bravefoot breastplate\] · Pleased, Kayas, Kaya, Rivervales, Bravefoot, Mail, breastplate, assembling, components, according, assembled · variable • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03888

**Kaya Cloudfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kaya_Cloudfoot.lua)

NPC candidates 19044

**Inputs** · hail / evil forces / commoners / next task / curse of bloody kithicor / face the teir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kaya_Cloudfoot.lua#L3) \[evil forces\] · Kaya, Cloudfoot, Paladin, Storm, Reapers, Qeynos, Knights, Thunder, Karana, Lord, Rivervale, Knight, Karanas, acquaintance · directions · variable |
| event\_say · 4 | e.message:findi("evil forces") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kaya_Cloudfoot.lua#L5) \[defend the commoners\] · Karanas, Norrath, Rivervale, Teir, Dal, Death, Fist, Orcs, Goblins, Clan, Runnyeye, Pickclaw, Knight, Storm · conflict, question |
| event\_say · 6 | e.message:findi("commoners") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kaya_Cloudfoot.lua#L7) \[next task\] · First, Seek, Jimji, Bottletoe, Rivervale, Knight, Storm, Reapers, Bravefoot, Armor, acquiring, honorable, outfitted, decision · request, directions, standing · variable • SummonCursorItem Letter to Jimji Bottletoe #19628 |
| event\_say · 9 | e.message:findi("next task") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kaya_Cloudfoot.lua#L10) \[Curse of Bloody Kithicor / face the Teir'Dal\] · Teir, Dal, Dark, Elves, Neriak, Commonlands, Storm, Reapers, Druids, Nektulos, Forest, Dals, God, Innorruuk · directions, question |
| event\_say · 11 | e.message:findi("curse of bloody kithicor") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kaya_Cloudfoot.lua#L12) Teir, Dal, Felwithe, Qeynos, Freeport, Kaladim, Kithicor, Woods, Daughter, Innoruuk, Lanys, Vyl, Tunare, Firiona · hunt, conflict |
| event\_say · 13 | e.message:findi("face the teir") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kaya_Cloudfoot.lua#L14) Storm, Reapers, Botim, Bonker, Kithicor, Forest, Tagglefoots, Farm, Rivervale, Teir, Dal, Search, Woods, intelligence · request, standing, conflict |
| event\_trade · 21 | Halfling Paladin Note #18431 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kaya_Cloudfoot.lua#L22) Karana, Karana's, Bertoxxulous, Teir, Dal, Hate, Deathfist, Clan, Orcs, encroaching, wilderness, destoying, children, faithful · request, directions · variable • Faction Storm Reapers #355 100 • Faction Mayor Gubbin #286 10 • Faction Merchants of Rivervale #292 15 • Faction Unkempt Druids #324 -15 • QuestReward Jumjum Sack Tunic\* #13541 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Severed TeirDal Hands #19688 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kaya_Cloudfoot.lua#L29) Dull, Bravefoot, Short, Sword, Tagglefoots, Bodbin, Gimple, sharpening, unfamiliar, finishing, attempts, present · request • Faction Storm Reapers #355 10 • Faction Mayor Gubbin #286 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • QuestReward Dull Bravefoot Short Sword #19625 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03889

**Kevlin Diggs** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kevlin_Diggs.lua)

NPC candidates 19049

**Inputs** · hail / mangler / meeka / twippie / lashinda / sonsa

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kevlin_Diggs.lua#L3) Diggses, Rivervale, Kevlin's, Gear, Sonsa, Fromp, halflings, travelers, purchase, supplied, welcome · greeting · variable |
| event\_say · 4 | e.message:findi("mangler") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kevlin_Diggs.lua#L5) Mangler, strangers, shopping, doesn't, hurting, guard · hunt, standing, question |
| event\_say · 6 | e.message:findi("meeka") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kevlin_Diggs.lua#L7) Meeka, Diggs, business, younger, family, sister, armor |
| event\_say · 8 | e.message:findi("twippie") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kevlin_Diggs.lua#L9) Twippie, Diggs, youngest, handles, leather, sibling, armor |
| event\_say · 10 | e.message:findi("lashinda") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kevlin_Diggs.lua#L11) Lashinda, Fool's, Gold, works, love · trade, conflict |
| event\_say · 12 | e.message:findi("sonsa") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kevlin_Diggs.lua#L13) Sonsa, Fromp, Diggs, customers, cheating, riddance, charge, double |
| event\_signal · - | — | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kevlin_Diggs.lua#L18) \[Mangler\] · Settle, Mangler, table, down, stay, told |

## T03890

**Kizzie Mintopp** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kizzie_Mintopp.lua)

NPC candidates 19066

**Inputs** · hail / temple of life / problem / honeycombs / make / honey jum

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kizzie_Mintopp.lua#L11) chatterbox, friends, living, gotta, herbs · trade |
| event\_say · 12 | e.message:findi("temple of life") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kizzie_Mintopp.lua#L13) \[honey jum / problem\] · Kizzie's, problem, always, honey, next, sent |
| event\_say · 14 | e.message:findi("problem") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kizzie_Mintopp.lua#L15) \[Honeycombs\] · Joogl, Honeybugger, Honeycombs, Honey, Jum, Rivervale, collects, outside, usually, burrow, knows |
| event\_say · 16 | e.message:findi("honeycombs") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kizzie_Mintopp.lua#L17) Kizzie, Joogl, Honeybugger, Misty, Thicket, hire, knew, talk |
| event\_say · 18 | e.message:findi("make") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kizzie_Mintopp.lua#L19) Kizzie, Honey, honeycombs, valuable, raised, thirty, coins · request, trade |
| event\_say · 20 | e.message:findi("honey jum") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kizzie_Mintopp.lua#L21) \[make honey jum\] · Kizzie, honeycombs, component, crunchies, batwing, combine · question |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kizzie_Mintopp.lua#L27) Kizzie, Oooh, honeycombs, listen, thirty, coins, three · trade |
| event\_trade · 29 | Honeycomb #13953 + Honeycomb #13953 + Honeycomb #13953 + gold 30 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Kizzie_Mintopp.lua#L30) Bye, waiting, buster, batch, bixie, honey • Faction Merchants of Rivervale #292 1 • Faction Deeppockets #241 1 • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Coalition of Tradefolk Underground #336 -1 • QuestReward Honey Jum #13952 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03891

**Lendel Deeppockets** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua)

NPC candidates 19062, 19100

**Inputs** · hail / stanos / want.\* job / training / enchanted armor / coifs / bracers / sleeves / boots / legplates / gauntlets / tunic / job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L4) \[training\] · Allow, Lendel, Deeppockets, Assassin, Rivervale, personally, introduce, missions, recruits, specific · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("stanos") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L6) Stanos, Other, Yer, fellers, looking, message, anyone, choice · trade, question |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("want.\* job") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L8) You're, Karanas, spotted, lately, spunky, check, gots · directions · variable |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("training") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L10) \[enchanted armor\] · experience, enchanted, important, learning, training |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("enchanted armor") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L12) \[want / Coifs / Bracers / Sleeves / Boots / Legplates / Gauntlets / Tunics\] · First, Dusty, Mail, Assembly, Slickfinger, Chainmail, Coifs, Bracers, Sleeves, Boots, Legplates, Gauntlets, Tunics, Kit · request · variable • SummonCursorItem Dusty Mail Assembly Kit #17247 |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("coifs") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L15) Protecting, 2, Bricks, Crude, Iron, Ore, Ruined, Thorn, Drakeling, Scales, 1, Carrot, Slickfinger, Chainmail · variable • SummonCursorItem An Enchanted Coif Pattern #22671 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracers") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L18) 1, Brick, Crude, Iron, Ore, Shattered, Warbead, Large, Yellowjacket, Sternite, Milk, Slickfinger, Chainmail, Bracer · directions • SummonCursorItem An Enchanted Bracer Pattern #22672 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeves") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L21) 3, Bricks, Crude, Iron, Ore, Honeycombs, 2, Thorn, Drakeling, Scales, Grapes, Sleeves, Slickfinger, necessary · request • SummonCursorItem An Enchanted Sleeves Pattern #22673 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L24) Boots, 2, Bricks, Crude, Iron, Ore, Fire, Beetle, Eyes, Giant, Thicket, Rat, Skulls, Slickfinger · question · variable • SummonCursorItem An Enchanted Boots Pattern #22674 |
| event\_say · 2>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("legplates") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L27) 4, Bricks, Crude, Iron, Ore, 2, Spiderling, Eyes, Large, Wood, Spider, Tarsus, 1, Bottle · request · variable • SummonCursorItem An Enchanted Legplates Pattern #22675 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlets") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L30) 3, Bricks, Crude, Iron, Ore, 2, Bixie, Wings, 1, Large, Snake, Skin, Red, Wine · request • SummonCursorItem An Enchanted Gauntlets Pattern #22676 |
| event\_say · 2>32 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunic") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L33) \[job\] · 5, Bricks, Crude, Iron, Ore, 1, Giant, Wood, Spider, Femurs, Embalming, Dusts, Dark, Elf · request · variable • SummonCursorItem An Enchanted Tunic Pattern #22677 |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("job") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L36) Orcs, Plain, 1, homewreckers, fractured, fragments, continue, jawbones · directions · variable |
| event\_say · 38>39 | otherwise → e.message:findi("hail") | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L40) Allow, Lendel, Deeppockets, Assassin, Rivervale, introduce, master, myself, it's, meet · variable |
| event\_say · 38>41 | otherwise → e.message:findi("stanos") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L42) Stanos, Other, Yer, fellers, looking, message, anyone, choice · trade, question |
| event\_say · 38>43 | otherwise → e.message:findi("want.\* job") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L44) You're, Karanas, spotted, lately, spunky, check, gots · directions · variable |
| event\_trade · 52 | A tattered note #18732 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L53) \[new dishwasher\] · Denry, Hrrmf, Maybe, Toelia, Yeah, professional, diddlepicks, dishwasher, crotchety, remember · directions, conflict, question • Faction Deeppockets #241 100 • Faction Circle of Unseen Hands #223 5 • Faction Merchants of Rivervale #292 -5 • Faction Coalition of Tradefolk Underground #336 5 • Faction Carson McCabe #329 5 • QuestReward Old Brown Vest\* #13539 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 60 | Orc Bone Fragments #22693 + Fractured Orc Jawbone #22694 | Faction Deeppockets #241 10 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward Dirk of the Slickfinger #22695 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L72 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Lendel_Deeppockets.lua#L72) Hanns, Stanos, shoulder, somebody, looking, making, dance · directions |

## T03892

**Mac Deeppockets** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Mac_Deeppockets.lua)

NPC candidates 19087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Mac_Deeppockets.lua#L8) ground, picks |

## T03893

**Mangler** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Mangler.lua)

NPC candidates 19115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "mangler", 720000 |
| event\_timer · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Mangler.lua#L6) Bark, Hoooooowwwwwwl |
| event\_timer · - | — | signal Kevlin\_Diggs · 19049, 1 |

## T03894

**Marshal Anrey** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua)

NPC candidates 19055, 19119

**Inputs** · hail / visitor / leatherfoot raider / petitioning / from rivervale / from qeynos \| from freeport \| from akanon \| from kaladim \| from felwithe \| from halas \| from erudin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L5) \[petitioning / visitor\] · Stand, petitioning, toe-wrestle, attention, grandma, visitor · question |
| event\_say · 6 | e.message:findi("visitor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L7) \[Leatherfoot Raiders\] · Forgive, Allow, Marshal, Anrey, Leadladle, Leatherfoot, Raiders, commander, hollering, introduce, didn't, myself · question |
| event\_say · 8 | e.message:findi("leatherfoot raider") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L9) Leatherfoot, Raiders, Guardians, Vale, outsider, command, visitor, elite, force |
| event\_say · 10>11 | e.message:findi("petitioning") → player:GetFactionValue(NPC) \>= 200 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L12) \[Leatherfoot Raider / from\] · Leatherfoot, Raider, You're, joke, kind, mess · question |
| event\_say · 10>13 | e.message:findi("petitioning") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L14) Guardians, Vale, Continue, standing, speak, work |
| event\_say · 10>15 | e.message:findi("petitioning") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L16) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 18>19 | e.message:findi("from rivervale") → player:GetFactionValue(NPC) \>= 200 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L20) Rivervale, Leatherfoot, Raider, alligator, anything, halfling, grizzly, return · request, directions, question |
| event\_say · 18>21 | e.message:findi("from rivervale") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L22) Guardians, Vale, Continue, standing, speak, work |
| event\_say · 18>23 | e.message:findi("from rivervale") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L24) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 26 | e.message:findi("from qeynos") or e.message:findi("from freeport") or e.message:findi("from akanon") or e.message:findi("from kaladim") or e.message:findi("from felwithe") or e.message:findi("from halas") or e.message:findi("from erudin") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L27) Which, toothbrush, cleaning, latrine, gnolls, things · question |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 200 and Polar Bear Skin #13761 + Thick Grizzly Bear Skin #13756 + Shark Skin #13075 + Alligator Skin #13749 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L35) Leatherfoot, Raiders, Neriak, petitioner's, challenge, skullcap, dragoon, receive · request • Faction Guardians of the Vale #263 25 • Faction Mayor Gubbin #286 3 • Faction Storm Reapers #355 2 • Faction Merchants of Rivervale #292 2 • Faction Dreadguard Outer #334 -3 • QuestReward Leatherfoot Skullcap #13941 · XP 1000 · coin 0c 0s math.random(10)g 1p |
| event\_trade · 43 | player:GetFactionValue(NPC) \>= 200 and Leatherfoot Skullcap #13941 + Dragoon Dirk #13942 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Anrey.lua#L44) Congratulations, Leatherfoot, Raiders, Wear, Remember, brotherhood, prevail', skullcap, welcome, deputy · gratitude, greeting • Faction Guardians of the Vale #263 50 • Faction Mayor Gubbin #286 7 • Faction Storm Reapers #355 5 • Faction Merchants of Rivervale #292 5 • Faction Dreadguard Outer #334 -7 • QuestReward Leatherfoot Raider Skullcap #12259 · XP 5000 · coin 0c 0s 0g 1p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03895

**Marshal Ghobber** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Ghobber.lua)

NPC candidates 19056, 19114

**Inputs** · hail / new to the squad / one with the wall / new threat / freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Ghobber.lua#L4) \[new to the squad\] · Allow, Marshal, Ghobber, Truppack, Wall, Patrol, introduce, myself, squad · greeting, question |
| event\_say · 5>6 | e.message:findi("new to the squad") → player:GetFactionValue(NPC) \>= 100 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Ghobber.lua#L7) \[new threat\] · Wall, Patrol, United, Report, Deputy, Budo, Serilis, Misty, Thicket, reporting, suffering, deputies, strength, require · directions, greeting |
| event\_say · 5>8 | e.message:findi("new to the squad") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Ghobber.lua#L9) Guardians, Vale, Continue, standing, speak, work |
| event\_say · 5>10 | e.message:findi("new to the squad") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Ghobber.lua#L11) Guardian, Stronghold, Consider, Vale, information, sharpness, deputies, yourself, command · request, question |
| event\_say · 13>14 | e.message:findi("one with the wall") → player:GetFactionValue(NPC) \>= 1200 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Ghobber.lua#L16) Deputy, Wall, Division, Wear, Hendi, Mrubble, Clerics, Mischief, healing, welcome, member, elite, pride · greeting · variable • Faction Guardians of the Vale #263 -1000 • SummonCursorItem Squad Ring #13936 |
| event\_say · 13>18 | e.message:findi("one with the wall") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Ghobber.lua#L19) Guardians, Vale, Continue, standing, speak, work |
| event\_say · 13>20 | e.message:findi("one with the wall") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Ghobber.lua#L21) Guardian, Stronghold, Consider, Vale, information, sharpness, deputies, yourself, command · request, question |
| event\_say · 23 | e.message:findi("new threat") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Ghobber.lua#L24) Wall, Serilis, Clan, Runnyeye, immediately, inspection, themselves, attempted, community · request, directions |
| event\_say · 25 | e.message:findi("freeport") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Ghobber.lua#L26) Freeport, Kithicor, Forest, Commonlands, beyond, side · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03896

**Marshal Lanena** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua)

NPC candidates 19057, 19117

**Inputs** · hail / new deputy / outsider / small problem / rantho rapier

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L12) \[new deputy / outsider\] · Lanena, Wickystick, Vale, Guardians, concerns, outsider, troubles, brewing, concern · greeting, question · variable |
| event\_say · 13>14 | e.message:findi("new deputy") → player:GetFactionValue(NPC) \>= 100 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L15) \[small problem\] · Guardians, Being, obligated, presently, problem, battle, hollow |
| event\_say · 13>16 | e.message:findi("new deputy") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L17) Guardians, Vale, Continue, standing, speak, work |
| event\_say · 13>18 | e.message:findi("new deputy") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L19) Guardian, Stronghold, Consider, Vale, information, sharpness, deputies, yourself, command · request, question |
| event\_say · 21 | e.message:findi("outsider") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L22) restricted, outsiders, leave, place · gratitude, standing |
| event\_say · 23>24 | e.message:findi("small problem") → player:GetFactionValue(NPC) \>= 100 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L25) Fiddy, Bobick, Bobick's, assistance, petitioned, addition, deputies, marshals · request |
| event\_say · 23>26 | e.message:findi("small problem") → player:GetFactionValue(NPC) \>= 0 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L27) Guardians, Vale, Continue, standing, speak, work |
| event\_say · 23>28 | e.message:findi("small problem") → otherwise | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L29) Guardian, Stronghold, Consider, Vale, information, sharpness, deputies, yourself, command · request, question |
| event\_say · 31 | e.message:findi("rantho rapier") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L32) \[new deputy\] · Rantho, Rapier, Goobler, blacksmith, formidable, deputies, designed, two-hand |
| event\_trade · 39 | player:GetFactionValue(NPC) \>= 100 and Piranha Tooth #13929 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L40) \[Rantho Rapier\] · Piranha, Collect, Don't, Rantho, Rapier, downstream, thinking, examine, problem, beasts · request, gratitude, question • Faction Guardians of the Vale #263 2 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • QuestReward Piranha Bag #17968 · XP 200 · coin 0c math.random(5)s 0g 0p |
| event\_trade · 47 | player:GetFactionValue(NPC) \>= 100 and Bag of Piranha Teeth #12155 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L48) Fine, determine, continue, source, study, seek · directions • Faction Guardians of the Vale #263 10 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • QuestReward Rantho Rapier #5423 · XP 200 · coin 0c math.random(5)s 0g 0p |
| event\_trade · 55 | player:GetFactionValue(NPC) \>= 0 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L56) Guardians, Vale, Continue, standing, speak, work |
| event\_trade · 57 | otherwise | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Marshal_Lanena.lua#L58) Guardian, Stronghold, Consider, Vale, information, sharpness, deputies, yourself, command · request, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03897

**Mayor Gubbin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Mayor_Gubbin.lua)

NPC candidates 19104

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Mayor_Gubbin.lua#L3) Rivervale, prosperity, talents, welcome, assist, hollow · greeting · variable |

## T03898

**Meeka Diggs** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Meeka_Diggs.lua)

NPC candidates 19051

**Inputs** · hail / bagmaking / wolf fur / thread / temper / twippie / kevlin / lashinda / sonsa

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Meeka_Diggs.lua#L3) \[bagmaking\] · Maybe, traditional, bagmaking, halfling, twinkle, little · greeting, question · variable |
| event\_say · 4 | e.message:findi("bagmaking") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Meeka_Diggs.lua#L5) \[wolf fur / thread\] · Halflings, Halfling, Sewing, Kit, water-tight, reknowned, travelers, pipeweed, together |
| event\_say · 6 | e.message:findi("wolf fur") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Meeka_Diggs.lua#L7) Halfling, Sewing, Kit, embroidering, bagmaking, together, traveler, patches |
| event\_say · 8 | e.message:findi("thread") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Meeka_Diggs.lua#L9) \[temper\] · Halfling, Forge, Whatever, non-existent, platinum, becomes, special, almost · trade |
| event\_say · 10 | e.message:findi("temper") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Meeka_Diggs.lua#L11) Meeka, You'd, Twippie, husband, mystery, towards, whisper, worried |
| event\_say · 12 | e.message:findi("twippie") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Meeka_Diggs.lua#L13) Twippie, Diggs, specialty, brother, leather, younger, armor |
| event\_say · 14 | e.message:findi("kevlin") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Meeka_Diggs.lua#L15) Kevlin, business, brother, family, armor, years |
| event\_say · 16 | e.message:findi("lashinda") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Meeka_Diggs.lua#L17) Kevlin's, Fool's, Gold, Guardian, Stronghold, cleaning, brother, profit, taking, bride · trade, conflict |
| event\_say · 18 | e.message:findi("sonsa") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Meeka_Diggs.lua#L19) Kevlin, brother, mention, better, tailor, older |

## T03899

**Megosh Thistlethorn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Megosh_Thistlethorn.lua)

NPC candidates 19045

**Inputs** · hail / evil forces / stop the desecration / next task / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Megosh_Thistlethorn.lua#L3) \[evil forces\] · Megosh, Thistlethorn, Ranger, Storm, Reapers, Rivervale, Surefall, Glade, Karana, Lord, Norrath, half-elven, interested, destroyed · directions, greeting · variable |
| event\_say · 4 | e.message:findi("evil forces") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Megosh_Thistlethorn.lua#L5) \[stop the desecration\] · Currently, Death, Fist, Clan, Orcs, Misty, Thicket, Storm, Reapers, bloodthirsty, slaughtering, commonlands, desecration, stockpiling · conflict |
| event\_say · 6 | e.message:findi("stop the desecration") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Megosh_Thistlethorn.lua#L7) \[next task\] · First, Death, Fists, Seek, Bipdo, Hargin, Rivervale, Thorn, Mail, Armor, outfitted, instruct, yourself, further · request, directions, conflict • SummonCursorItem Letter to Bipdo Hargin #19627 |
| event\_say · 9 | e.message:findi("next task") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Megosh_Thistlethorn.lua#L10) Orcs, Clan, Death, Fist, Misty, Thicket, Wall, Cetelt, Hunt, Orc, Lumberjack, Axes, Machetes, protection · request, hunt, directions, conflict |
| event\_say · 11 | e.message:findi("forge") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Megosh_Thistlethorn.lua#L12) Didn't, Smithy, Bodbin, sharpening, usually, stones, supply, check · question · variable |
| event\_trade · 19 | Halfling Ranger Note #18432 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Megosh_Thistlethorn.lua#L20) Storm, Reapers, Rivervale, Gods, Bertoxxulous, Innoruuk, Norrath, Orcs, Clan, Deathfist, Karanas, corrupting, destroying, dangerous · directions, greeting · variable • Faction Storm Reapers #355 100 • Faction Mayor Gubbin #286 10 • Faction Merchants of Rivervale #292 15 • Faction Unkempt Druids #324 -15 • QuestReward Jumjum Sack Tunic\* #13541 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 26 | Orc Lumberjack Axe #19622 + Orc Lumberjack Axe #19622 + Orc Lumberjack Machete #19623 + Orc Lumberjack Machete #19623 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Megosh_Thistlethorn.lua#L27) \[forge\] · Excellent, Storm, Reaper, Dull, Machete, Bodbin, Gimple, sharpening, unfamiliar, drakeling, finishing, sharpened · request · variable • Faction Storm Reapers #355 5 • Faction Mayor Gubbin #286 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • QuestReward Dull Storm Reaper Machete #19624 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03900

**Nillipuss** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Nillipuss.lua)

NPC candidates 19015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 8 | e.timer == "pick\_up" | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Nillipuss.lua#L10) found, i've, used · directions |
| event\_waypoint\_arrive · 17 | count \> 10 and math.random(100) == 1 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Nillipuss.lua#L19) Nillipuss, Stealing, Think, Let's, always, faster, jumjum, shouts, catch · question • signal Reebo\_Leafsway · 19052, 1 |

## T03901

**Reebo Leafsway** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua)

NPC candidates 19052, 19075

**Inputs** · hail / shakey / stuffing / cazic / feerrott / trail.\* wisdom / karana / crops / head / research / nillipuss / lesson

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L3) \[Karana / trail to Karana's wisdom / crops\] · Reebo, Leafsway, Druid, Karana, Karana's, salutations, helping, started, tending, charge · greeting · variable |
| event\_say · 4 | e.message:findi("shakey") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L5) \[stuffing / head\] · Shakey, Losing, protector, stuffing, cracked, getting, friend |
| event\_say · 6>7 | e.message:findi("stuffing") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L8) \[Cazic-Thule\] · Plains, Karana, Faceless, Cazic, Thule, Finally, Oil, Life, Stormreapers, Remember, Shakey, cazic-thule, accomplish, armorer's · request, gratitude |
| event\_say · 6>9 | e.message:findi("stuffing") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 12>13 | e.message:findi("cazic") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L14) \[Feerrott\] · Cazic, Thule, Feerrott, cazic-thule, dedicated, worshiped, believed, priests |
| event\_say · 12>15 | e.message:findi("cazic") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L16) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 18 | e.message:findi("feerrott") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L19) Feerrott, Antonica, southwestern, lizardman, forest, tribes, home |
| event\_say · 20>21 | e.message:findi("trail.\* wisdom") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L22) First, Karana's, Karana, Common, Time, Blinza, Toepopal, Fool's, Gold, Mayor, Gubbin's, Rainkeeper, provides, carrots · request, trade, conflict • SummonCursorItem Crate of Rotten Carrots #13971 |
| event\_say · 20>24 | e.message:findi("trail.\* wisdom") → otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L25) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 27 | e.message:findi("karana") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L28) \[crops\] · Karana, Rainkeeper, followers, children, protects, calling, healthy |
| event\_say · 29 | e.message:findi("crops") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L30) Norrath, Jumjum, Stalk, mystical, carrots, lettuce, support, mostly |
| event\_say · 31 | e.message:findi("head") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L32) \[research\] · Shakey, difficult, scarecrow, attempts, research, replace · request, question |
| event\_say · 33 | e.message:findi("research") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L34) Shakey's, Erudites, Start, Erudin, necromancer, scarecrow's, instilling, scarecrows, detailing |
| event\_say · 35 | e.message:findi("nillipuss") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L36) \[lesson\] · Nillipuss, certainly, stealing, brownie, painful, someone · question |
| event\_say · 37>38 | e.message:findi("lesson") → player:GetFactionValue(NPC) \>= 0 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L39) appreciate, jumjum, return, taught, needs · request, directions, gratitude |
| event\_say · 37>40 | e.message:findi("lesson") → otherwise | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L41) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L48 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L48) Nillipuss, another, jumjum, lesson, stolen, taught · question |
| event\_trade · 50 | Crate of Rotten Carrots #13971 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L51) Karana, Trust, Blinza, Hurry, expecting, instincts, obedience, donation, deities · request, standing • QuestReward Crate of Fine Carrots #13957 · XP 5 · coin 0c 0s 0g 0p |
| event\_trade · 53 | Crate of Rotten Carrots #13972 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L54) Because, Use, Karana, Learn, Blinza, adventure, apologize, donation, benefit, blessed · standing, conflict, question • QuestReward Crate of Carrots #13958 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 56 | player:GetFactionValue(NPC) \>= 0 and Jumjum Stalk #13974 + Jumjum Stalk #13974 + Jumjum Stalk #13974 + Jumjum Stalk #13974 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L57) Excellent, Nillipuss, Stormreapers, Rivervale, appreciation, gratitude, accept, taught, learn • Faction Storm Reapers #355 10 • Faction Mayor Gubbin #286 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • QuestReward pool Anti-Poison Amulet #10308 \| Arrow of Contagion #8303 \| Arrow of Frost #8304 \| Earring of Disease Reflection #10302 \| Earring of Fire Reflection #10303 \| Earring of Frost Reflection #10304 \| Earring of Magic Reflection #10305 \| Earring of Poison Reflection #10306 \| Eye of Disvan #10309 \| Pierce's Pouch of Storing # |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 68 | e.wp == 12 or e.wp == 33 or e.wp == 51 or e.wp == 73 or e.wp == 96 or e.wp == 120 | [L69 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L69) whistles, hafling, happy, tune |
| event\_signal · 74 | e.signal == 0 | [L75 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L75) \[Shakey\] · Poor, Shakey, shakes, isn't, sadly, head, used |
| event\_signal · 76>78 | e.signal == 1 → NPC:CalculateDistance(nillipuss.X, nillipuss.Y, nillipuss.Z) \< 150 | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Reebo_Leafsway.lua#L79) \[Nillipuss\] · Blast, Nillipuss, Leave, jumjum, alone · standing |

## T03902

**Rellix** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rellix.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rellix.lua#L7) stinking, dishes, dirty, place |
| event\_trade · 14 | ? #55523 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rellix.lua#L15) Chef, Chowderly, Hope, Rellix, haven't, dishes, happen, heard, reads · question • QuestReward ? #55524 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03903

**Rueppy Kutpurse** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rueppy_Kutpurse.lua)

NPC candidates 19060, 19096

**Inputs** · hail / drink / blackburrow stout / smuggle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rueppy_Kutpurse.lua#L3) \[drink\] · Rueppy's, drink, talk · greeting, trade, question · variable |
| event\_say · 4 | e.message:findi("drink") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rueppy_Kutpurse.lua#L5) sounds, short, beer · question |
| event\_say · 6 | e.message:findi("blackburrow stout") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rueppy_Kutpurse.lua#L7) \[smuggle\] · However, smuggle, always, can't |
| event\_say · 8>9 | e.message:findi("smuggle") → player:GetFactionValue(NPC) \>= 300 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rueppy_Kutpurse.lua#L10) Wall, Gunrich, Payment, Dark, Meet, interested, anything, bringing, business, skittish · directions, standing, question |
| event\_say · 8>11 | e.message:findi("smuggle") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rueppy_Kutpurse.lua#L12) dedication, discuss, matters, cause, prove |
| event\_say · 8>13 | e.message:findi("smuggle") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rueppy_Kutpurse.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 22 | Short Beer #13032 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rueppy_Kutpurse.lua#L23) \[Blackburrow stout\] · Blackburrow, stout · gratitude, question • QuestReward none · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 300 and Case of Blackburrow Stout #13131 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Rueppy_Kutpurse.lua#L26) Heh, deputies, yourself, thought, drink, mean · trade • Faction Deeppockets #241 10 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward none · XP 3000 · coin math.random(10,40)c 2s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03904

**Shakey Scarecrow** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Shakey_Scarecrow.lua)

NPC candidates 19046

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Shakey_Scarecrow.lua#L3) acknowledgment, rustles, looks • signal Reebo\_Leafsway · 19052, 0 |
| event\_trade · 11 | Sack of Writhing Hay #14321 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Shakey_Scarecrow.lua#L12) shakes, beams, smile, head • Faction Storm Reapers #355 25 • Faction Mayor Gubbin #286 2 • Faction Merchants of Rivervale #292 3 • Faction Unkempt Druids #324 -3 • QuestReward pool Wee Harvester #13980 \| Wee Harvester #13980 \| Belt of the River #14031 · XP 500 · coin 0c 0s math.random(0,5)g 0p |
| event\_trade · 18 | Jack-O-Lantern #11139 | [L19 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Shakey_Scarecrow.lua#L19) Shakey's, dilapidated, haunting, pumpkin, replace, remove • [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Shakey_Scarecrow.lua#L20) Allow, Ever, intertwined, responsible, bloodbath, fragment, horrible · directions, question • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03905

**Sheriff Roglio** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Sheriff_Roglio.lua)

NPC candidates 19058, 19120

**Inputs** · hail / danger

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 200 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Sheriff_Roglio.lua#L4) \[danger\] · Stand, Sheriff, Rivervale, Guardians, Vale, speaking, warriors, whenever, command, protect · warning, greeting, standing · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Sheriff_Roglio.lua#L6) yourself, proven, task |
| event\_say · 8>9 | e.message:findi("danger") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Sheriff_Roglio.lua#L10) Clan, Runnyeye, exterminating, community, necklaces, goblins, scaling · request, gratitude, warning, question |
| event\_say · 8>11 | e.message:findi("danger") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Sheriff_Roglio.lua#L12) Guardians, Vale, Continue, standing, speak, work |
| event\_say · 8>13 | e.message:findi("danger") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Sheriff_Roglio.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 22 | Recruitment Summons #18733 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Sheriff_Roglio.lua#L23) Guardians, Vale, Roglio, Bruth, Here's, Start, Speak, marshals, training, welcome, hearty, little · greeting, standing • Faction Guardians of the Vale #263 100 • Faction Mayor Gubbin #286 15 • Faction Storm Reapers #355 10 • Faction Merchants of Rivervale #292 15 • Faction Dreadguard Outer #334 -15 • QuestReward Old Tan Tunic\* #13540 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 30 | RunnyEye Warbeads #13931 + RunnyEye Warbeads #13931 + RunnyEye Warbeads #13931 + RunnyEye Warbeads #13931 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Sheriff_Roglio.lua#L31) Deputy, Eat, countryside, tonight, goblin, threat, wages · variable • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • QuestReward silver math.random(10) · Tagglefoot Tingle Drink #13024 + Bixie Berry Buns #13023 · exp 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03906

**Silna Songsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Silna_Songsmith.lua)

NPC candidates 19113

**Inputs** · hail / mail / interested / deliver \| freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Silna_Songsmith.lua#L11) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 12 | e.message:findi("mail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Silna_Songsmith.lua#L13) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 14 | e.message:findi("interested") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Silna_Songsmith.lua#L15) \[deliver / Freeport\] · Freeport, messages, deliver, needs, mail · request, directions, question |
| event\_say · 16 | e.message:findi("deliver") or e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Silna_Songsmith.lua#L17) Felisity, Starbright, compensate, trouble, letter, guild, bard · request, directions • SummonCursorItem A Bardic Letter (Freeport) #18155 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03907

**Soulbinder Hoggle Grubbytoe** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Soulbinder_Hoggle_Grubbytoe.lua)

NPC candidates 19032

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Soulbinder_Hoggle_Grubbytoe.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Soulbinder_Hoggle_Grubbytoe.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03908

**Teelie Meegles** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Teelie_Meegles.lua)

NPC candidates 19031

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Teelie_Meegles.lua#L3) Rivervale, Voice, newspaper, halfling, local, needs, it's · greeting, trade · variable |

## T03909

**Thekela Meepup** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua)

NPC candidates 19064, 19092

**Inputs** · hail / cleric / begin.\* training / mail assembly kit / helm / bracer / boot / armguard / greave / gauntlet / breastplate / task / research / seek.\* annal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L4) \[Cleric\] · Thekela, Meepup, Clerics, Rivervale, Bristlebane, Cleric, furryfooted, complete, pleasure, training, highest · request · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cleric") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L6) \[begin your training\] · Templar, referred, training, suppose, though, ahead · question · variable |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("begin.\* training") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L8) \[ready to receive your Magical Mail Assembly Kit\] · Excellent, Vale, Magical, Mail, Assembly, Kit, instructions, surrounding, collecting, adventure, necessary · request, question |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("mail assembly kit") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L10) \[want / Helms / Bracers / Boots / Armguards / Greaves / Gauntlets / Breastplates\] · Platemail, Stoutdeacon, Different, Crude, Iron, Ore, Helms, Bracers, Boots, Armguards, Greaves, Gauntlets, Breastplates, combinations · request · variable • SummonCursorItem Magical Mail Assembly Kit #17249 |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L13) Helm, Stoutdeacon, 2, Bricks, Crude, Iron, Ore, 1, Low, Quality, Wolf, Skin, Chunk, Meat · request • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L16) Misty, Thicket, 2, Bricks, Crude, Iron, Ore, 1, Bixie, Stinger, Runnyeye, Warbeads, Turnip, Bracer · request • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L19) Bristlebane, However, 2, Bricks, Crude, Iron, Ore, Dark, Elf, Skins, Bixie, Wings, 1, Rat · variable • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L22) Armguards, 3, Bricks, Crude, Iron, Ore, 1, Giant, Wood, Spider, Hairs, 2, Thorn, Drakeling · request · variable • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L25) Although, 4, Bricks, Crude, Iron, Ore, 2, Large, Yellowjacket, Tergites, Deathfist, Slashed, Belt, 1 · request · variable • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L28) 3, Bricks, Crude, Iron, Ore, 1, Dark, Elf, Skin, 2, Bone, Chips, Vegetables, Kit · request • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L31) \[special task\] · Seek, 5, Bricks, Crude, Iron, Ore, 1, Deathfist, Slashed, Belt, Giant, Yellowjacket, Sternites, 2 · directions · variable • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("task") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L34) \[research annals\] · Bristlebane, Going, Muddite, Gorge, King, Xorbb, completed, necessary, research, yourself, forward · request, standing |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("research") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L36) \[seek out my annals\] · King, Tearis, Thex, Felwithe, contained, entrusted, important, knowledge, presented · directions, question |
| event\_say · 2>37 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("seek.\* annal") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L38) Beholder, Gorge, King, Xorbb, Muddite, Recordkeeper, 3, Pristine, Stingers, otherwise, received, remember, collect, special · request, hunt, directions · variable |
| event\_trade · 46 | Damaged Annals #22668 + Pristine Stinger #22696 + Pristine Stinger #22696 + Pristine Stinger #22696 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Thekela_Meepup.lua#L47) Mace, Bristlebane, training, yourself, blessed, trained, fallen · request, gratitude · variable • Faction Priests of Mischief #300 10 • Faction Mayor Gubbin #286 1 • Faction Guardians of the Vale #263 1 • QuestReward Mace of the Stoutdeacon #22697 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03910

**Toelia Snuckery** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Toelia_Snuckery.lua)

NPC candidates 19059, 19099

**Inputs** · hail / dishwasher / chomper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Toelia_Snuckery.lua#L3) friendly-friendly, listen, really, move · question · variable |
| event\_say · 4>5 | e.message:findi("dishwasher") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Toelia_Snuckery.lua#L6) \[Chomper\] · Dishwasher, Deputy, Chomper, merchandise, employees, currents, purchase, ditched · request, conflict, question |
| event\_say · 4>7 | e.message:findi("dishwasher") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Toelia_Snuckery.lua#L8) dedication, discuss, matters, cause, prove |
| event\_say · 4>9 | e.message:findi("dishwasher") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Toelia_Snuckery.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 12>13 | e.message:findi("chomper") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Toelia_Snuckery.lua#L14) Chomper, bigger, little, normal, looks, fish |
| event\_say · 12>15 | e.message:findi("chomper") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Toelia_Snuckery.lua#L16) dedication, discuss, matters, cause, prove |
| event\_say · 12>17 | e.message:findi("chomper") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Toelia_Snuckery.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 100 and Torn Old Pouch #13785 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Toelia_Snuckery.lua#L27) \[Chomper\] · Ruby, Chomper, swallowed, empty, pouch, mean · request, question • Faction Deeppockets #241 5 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward none · XP 100 · coin math.random(5)c 0s 0g 0p |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 100 and Large Ruby #13786 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Toelia_Snuckery.lua#L36) Heh, Poor, Chomper, priceless, worthless, brought, proved, found • Faction Deeppockets #241 10 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward none · XP 1000 · coin math.random(5)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03911

**Twippie Diggs** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Twippie_Diggs.lua)

NPC candidates 19050

**Inputs** · hail / learning / armor / special material / temper / meeka / kevlin / lashinda / sonsa

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Twippie_Diggs.lua#L3) \[learning\] · Twippie, sunburned, learning, leather, little, lovely · question · variable |
| event\_say · 4 | e.message:findi("learning") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Twippie_Diggs.lua#L5) \[armor\] · Twippie, Stormreapers, Vale, employing, chuckles, approve, defend, armor |
| event\_say · 6 | e.message:findi("armor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Twippie_Diggs.lua#L7) \[special material\] · Three, Halfling, Sewing, Kit, embroidering, depending, material, pattern, quality |
| event\_say · 8 | e.message:findi("special material") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Twippie_Diggs.lua#L9) \[temper\] · Finally, chainweave, questions, woven-in, instead, leather |
| event\_say · 10 | e.message:findi("temper") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Twippie_Diggs.lua#L11) Twippie's, Isn't, struggles, recently, remember, distant, someone · directions, question |
| event\_say · 12 | e.message:findi("meeka") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Twippie_Diggs.lua#L13) Meeka, Diggs, primarily, sister, armor, cloth, deals |
| event\_say · 14 | e.message:findi("kevlin") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Twippie_Diggs.lua#L15) Kevlin, Together, Meeka, Kevlin's, Gear, Rivervale, Sonsa, Fromp, Beautiful, counting, armorer, brother, dealers, number |
| event\_say · 16 | e.message:findi("lashinda") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Twippie_Diggs.lua#L17) Lashinda, Hoggletop, Kevlin, Fool's, Gold, Lindo, frequents, traveling, cheating, merchant, brother · trade, conflict, question |
| event\_say · 18 | e.message:findi("sonsa") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Twippie_Diggs.lua#L19) Sonsa, Fromp, Kevlin, Diggs, Lashinda, Hoggletop, accidentally, overcharged, beautiful, customer, brother · standing |

## T03912

**Uner Gnarltrunk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Uner_Gnarltrunk.lua)

NPC candidates 19053, 19071

**Inputs** · hail / deputy tagil

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Uner_Gnarltrunk.lua#L3) \[Deputy Tagil\] · Nothing, Deputy, Tagil, frustrating, careless, stepping, reminds, stomped · greeting · variable |
| event\_say · 4>5 | e.message:findi("deputy tagil") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Uner_Gnarltrunk.lua#L6) Deputy, Tagil, Nillipuss, Jumjum, friendly, halfling, promised, reminder, trampled · request • SummonCursorItem A Note #18013 |
| event\_say · 4>8 | e.message:findi("deputy tagil") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Uner_Gnarltrunk.lua#L9) dedication, discuss, matters, cause, prove |
| event\_say · 4>10 | e.message:findi("deputy tagil") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Uner_Gnarltrunk.lua#L11) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 100 and Deputy Tagil's Payment #13240 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rivervale/Uner_Gnarltrunk.lua#L20) Deputy, Tagil, forgotten, halfling, payment, really, simply · request • Faction Storm Reapers #355 5 • Faction Mayor Gubbin #286 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • QuestReward pool Carrot #13977 \| Fishing Pole #13100 \| Potion of Wisdom #14014 \| Pine Needles #13083 · XP 100 · coin math.random(10)c math.random(3)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

