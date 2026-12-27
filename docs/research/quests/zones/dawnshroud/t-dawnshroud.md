# The Dawnshroud Peaks · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a blood starved wolf](#t00630) · [a fungi shroom](#t00595) · [a ravenous beast](#t00596) · [A Tribal Prowler](#t00599) · [A wolf](#t00598) · [an enraged beast](#t00597) · [Anario Dirkog](#t00600) · [Antoni McCorley](#t00601) · [Artah Medrino](#t00602) · [Atruelin Nobilis](#t00603) · [Bryce McFadden](#t00604) · [Caelin Shayle](#t00605) · [Carre Harger](#t00594) · [Centurion Peran](#t00606) · [Denns Rootenpaw](#t00607) · [Dragen Faux](#t00608) · [Faulen Hein](#t00609) · [Fungi Trap](#t00610) · [Gaines Benry](#t00611) · [Glenda Melonfus](#t00612) · [Holrik Falyn](#t00613) · [Jon Otton](#t00614) · [Kanthek Ogrebane](#t00615) · [Kenta Renlas](#t00616) · [Kirthor Faldyr](#t00617) · [Lendal Roble](#t00618) · [Lieutenant Broansas](#t00619) · [Mikhal Young](#t00620) · [Reiker Rikes](#t00621) · [RockGarn](#t00631) · [Ryann Desgrey](#t00622) · [Ryklo Rikes](#t00623) · [script init](#t00632) · [Sedona Raines](#t00624) · [Thariza Spiritis](#t00625) · [The ground](#t00626) · [Tribal Shaman](#t00627) · [Wils Otton](#t00628) · [Yharrv Valorus](#t00629)

## T00630

**a blood starved wolf** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/a_blood_starved_wolf.lua)

NPC candidates 174116

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 95000 |
| event\_timer · - | — | depop |

## T00595

**a fungi shroom** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/%23a_fungi_shroom.lua)

NPC candidates 174039, 174053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 95000 |
| event\_timer · - | — | depop |

## T00596

**a ravenous beast** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/%23a_ravenous_beast.lua)

NPC candidates 174034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | AddToHateList player, 1 • unique\_spawn #a\_bloodthirsty\_wolf · 174036, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T00599

**A Tribal Prowler** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/A_Tribal_Prowler.lua)

NPC candidates 174151

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn #Carre\_Harger · 174033, 0, 0, 1180, 1502, 98, 13 |

## T00598

**A wolf** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/174042.lua)

NPC candidates 174042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 a\_blood\_starved\_wolf · 174116, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T00597

**an enraged beast** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/%23an_enraged_beast.lua)

NPC candidates 174035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | AddToHateList player, 1 • unique\_spawn #a\_rabid\_beast · 174037, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T00600

**Anario Dirkog** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Anario_Dirkog.lua)

NPC candidates 174082

**Inputs** · hail / delivery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Anario_Dirkog.lua#L3) \[delivery\] · interested, delivery, helping · greeting, question · variable |
| event\_say · 4 | e.message:findi("delivery") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Anario_Dirkog.lua#L5) Ryann, Desgrey, Caelin's, Fungus, Mushroom, deliver, feeling, haven't, meaning, across · request |

## T00601

**Antoni McCorley** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Antoni_McCorley.lua)

NPC candidates 174071

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Antoni_McCorley.lua#L3) greeting · variable |

## T00602

**Artah Medrino** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Artah_Medrino.lua)

NPC candidates 174076

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Artah_Medrino.lua#L3) Don't, strange, acting, lately, little, gnome |

## T00603

**Atruelin Nobilis** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Atruelin_Nobilis.lua)

NPC candidates 174086

**Inputs** · hail / dawnshroud

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Atruelin_Nobilis.lua#L3) \[Dawnshroud\] · Dawnshroud, brings · greeting, question · variable |
| event\_say · 4 | e.message:findi("dawnshroud") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Atruelin_Nobilis.lua#L5) Dawnshroud, dangerous, suggest, travel, crazy, group · directions |

## T00604

**Bryce McFadden** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Bryce_McFadden.lua)

NPC candidates 174069

**Inputs** · hail / gant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Bryce_McFadden.lua#L3) \[Gant's Remains\] · Can't, Gant's, Remains, trying, we're, easy, it's, rest · directions, question |
| event\_say · 4 | e.message:findi("gant") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Bryce_McFadden.lua#L5) Gant's, Remains, Though, Maybe, dawnhoppers, somewhere, handsome, getting, looking · request, directions, gratitude |
| event\_trade · 12 | Gant's Remains #30173 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Bryce_McFadden.lua#L13) You're, Gant's, Remains, Gant, finally, recover, telling, peace, rest · request, question • QuestReward Tribal Warblade #29897 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00605

**Caelin Shayle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Caelin_Shayle.lua)

NPC candidates 174083

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Caelin_Shayle.lua#L3) feeling, groans, can't, sorry, talk |

## T00594

**Carre Harger** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/%23Carre_Harger.lua)

NPC candidates 174033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Note to Carre #31781 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/%23Carre_Harger.lua#L5) There's, bloodthristy, ravaging, enraged, haven't, forest · request • AddToHateList player, 1 • unique\_spawn #a\_ravenous\_beast · 174034, 0, 0, 1097, 1598, 93, 0 • AddToHateList player, 1 • unique\_spawn #an\_enraged\_beast · 174035, 0, 0, 1287, 1531, 93, 0 |
| event\_trade · 8 | A Ravenous Wolfs Pelt #31783 + A Bloodthirsty Wolfs Pelt #31784 + A Rabid Wolfs Pelt #31785 + An Enraged Wolfs Pelt #31786 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/%23Carre_Harger.lua#L9) Wils, believe, finally, wolves, can't, pesky · request • QuestReward Note to Wils #31782 · XP 5000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00606

**Centurion Peran** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Centurion_Peran.lua)

NPC candidates 174060

**Inputs** · hail / mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Centurion_Peran.lua#L3) swim · question |
| event\_say · 4 | e.message:findi("mission") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Centurion_Peran.lua#L5) Maiden's, Eye, Vampyres, Centurion, Four, inquisitive, investigate, sufficient, existence, continue · request, directions, question |
| event\_trade · 12 | Vampyre Ashes #2692 + Vampyre Ashes #2692 + Vampyre Ashes #2692 + Vampyre Ashes #2692 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Centurion_Peran.lua#L13) Hah, Hand, evidence, helping, battle, better, weapon · request • Faction Seru #1483 5 • QuestReward pool Combine Long Sword #5303 \| Combine Two Handed Sword #5304 \| Combine Short Sword #5305 \| Combine Scimitar #5313 \| Combine Warhammer #6303 \| Combine Morning Star #6311 \| Combine Great Staff #6312 \| Combine Dagger #7300 \| Combine Spear #7301 \| Combine Rapier #7311 \| Combine Gladius #7499 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Peran's Orders #6514 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Centurion_Peran.lua#L18) \[mission\] · Bah, threatening, conditions, patrolling, fortune, mission · warning, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00607

**Denns Rootenpaw** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Denns_Rootenpaw.lua)

NPC candidates 174079

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Denns_Rootenpaw.lua#L3) Can't, busy · question |

## T00608

**Dragen Faux** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Dragen_Faux.lua)

NPC candidates 174068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Dragen_Faux.lua#L3) Wolf, Slayer, scrawny, suggest, little, though, prove · request |
| event\_trade · 10 | Hunter's Pike #32170 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Dragen_Faux.lua#L11) Since, Centerstone, Wolf, Slayer, combine, doubted, forgive, reward, unable · request, directions, gratitude • QuestReward Dragen's Box #17073 + Hunter's Pike #32170 · exp 10000 |
| event\_trade · 13 | Gem-Inlaid Spear #32300 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Dragen_Faux.lua#L14) troubles, someone, really, happy, you'd · request • QuestReward Dragen's Runed War Spear #32189 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00609

**Faulen Hein** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Faulen_Hein.lua)

NPC candidates 174317

**Inputs** · hail / pond

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Faulen_Hein.lua#L3) \[ponds\] · Most, courageous, venturing, animals, afraid, always · standing |
| event\_say · 4 | e.message:findi("pond") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Faulen_Hein.lua#L5) Ponds, Influence, swimming, animals, carries, special, always |

## T00610

**Fungi Trap** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Fungi_Trap.lua)

NPC candidates 174203

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 #a\_fungi\_shroom · 174117, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T00611

**Gaines Benry** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Gaines_Benry.lua)

NPC candidates 174067

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Gaines_Benry.lua#L3) Leave, trying, rest · standing |

## T00612

**Glenda Melonfus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Glenda_Melonfus.lua)

NPC candidates 174078

**Inputs** · hail / yes / dawnhopper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Glenda_Melonfus.lua#L3) Kanthek, send · greeting, question · variable |
| event\_say · 4 | e.message:findi("yes") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Glenda_Melonfus.lua#L5) \[Dawnhoppers\] · Galorians, Dawnhoppers, Sambata, Tribe, interested, changed, numbers, behind, caves · question |
| event\_say · 6 | e.message:findi("dawnhopper") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Glenda_Melonfus.lua#L7) Dawnhoppers, Dawnshroud, encountered, rockhoppers, inhabited, galorian, hoppers · hunt |

## T00613

**Holrik Falyn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Holrik_Falyn.lua)

NPC candidates 174085

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Holrik_Falyn.lua#L3) Whadda, Can't, Valtron's, Pale, Ale, Leave, trying, drink, keep, warm · standing, question |

## T00614

**Jon Otton** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Jon_Otton.lua)

NPC candidates 174074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Jon_Otton.lua#L3) \[forest ravagers\] · Don't, Wils, Ask, interested, ravagers, brother, decided, passing · greeting · variable • signal Wils\_Otton · 174073, 1 |

## T00615

**Kanthek Ogrebane** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua)

NPC candidates 174089

**Inputs** · hail / predator / galorian / lightcrawler / zelniak / rockhopper / armor / breastplate / greave / helm / bracer / arm

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L3) \[predators\] · continuing, predators, yourself, journey, suggest · directions, greeting · variable |
| event\_say · 4 | e.message:findi("predator") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L5) \[galorians / lightcrawlers / zelniaks / rockhoppers\] · There's, lightcrawlers, rockhoppers, everywhere, galorians, zelniaks · hunt |
| event\_say · 6 | e.message:findi("galorian") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L7) Tribal, Council, Glenda, Melonfus, unexpectedly, she'll, known, since, i've · directions |
| event\_say · 8 | e.message:findi("lightcrawler") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L9) \[armor\] · Lightcrawlers, interested, biggest, getting, bigger, myself |
| event\_say · 10 | e.message:findi("zelniak") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L11) Zelniaks, provoked, others, unless, likes, mess |
| event\_say · 12 | e.message:findi("rockhopper") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L13) Rockhoppers, Maiden's, Eye, galorians, lizards, suggest, scared, system |
| event\_say · 14 | e.message:findi("armor") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L15) \[breastplate / greaves / helm / bracers / arms\] · breastplate, material, bracers, exactly, greaves · question |
| event\_say · 16 | e.message:findi("breastplate") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L17) Faber, Rugon, Pristine, Lightcrawler, Shells, breastplate, require, it'll, fine |
| event\_say · 18 | e.message:findi("greave") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L19) Faber, Rugon, Lightcrawler, Legs, Shimmering, Shells, sets · request |
| event\_say · 20 | e.message:findi("helm") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L21) Interested, Faber, Rugon, Ardent, Lightcrawler, Shells, he'll, helm · request, question |
| event\_say · 22 | e.message:findi("bracer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L23) Faber, Rugon, Stripped, Lightcrawler, Shells, bracer · request |
| event\_say · 24 | e.message:findi("arm") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kanthek_Ogrebane.lua#L25) Faber, Rugon, Spotted, Lightcrawler, Shell, fashion, cousin, he'll, arms, fine · request |

## T00616

**Kenta Renlas** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kenta_Renlas.lua)

NPC candidates 174070

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kenta_Renlas.lua#L3) Careful, dawnhoppers, blindness, cause, heard, venom · warning |

## T00617

**Kirthor Faldyr** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kirthor_Faldyr.lua)

NPC candidates 174084

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Kirthor_Faldyr.lua#L3) pleasant, backing, breathe, smell, it's · standing |

## T00618

**Lendal Roble** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Lendal_Roble.lua)

NPC candidates 174075

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Lendal_Roble.lua#L3) Can't, Lendal, Robles, grins, happy, face, flag |

## T00619

**Lieutenant Broansas** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Lieutenant_Broansas.lua)

NPC candidates 174065

**Inputs** · hail / case

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Lieutenant_Broansas.lua#L3) \[case\] · investigating, stranger, focused, afraid, case · greeting, question |
| event\_say · 4 | e.message:findi("case") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Lieutenant_Broansas.lua#L5) monitoring, smugglers, distance, possible, shipment · directions · variable |
| event\_trade · 12 | A Notorized Letter #4760 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Lieutenant_Broansas.lua#L13) Lady, Mistala, documents, reports, course, return, needs · request, gratitude, standing, question • Faction House of Fordel #1510 5 • Faction Haven Defenders #1509 5 • Faction Traders of the Haven #1508 1 • QuestReward Journal of Broansas #4761 · XP 2500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00620

**Mikhal Young** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Mikhal_Young.lua)

NPC candidates 174081

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Mikhal_Young.lua#L3) greeting · variable |

## T00621

**Reiker Rikes** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Reiker_Rikes.lua)

NPC candidates 174055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Reiker_Rikes.lua#L6) Reiker, Rikes, fastest, gnome, woods |
| event\_trade · 14 | mushroom \> 0 | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Reiker_Rikes.lua#L16) nicely, grins, stew • QuestReward exp 15000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00631

**RockGarn** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/encounters/RockGarn.lua)

NPC candidates 174266, 174027, 174032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| RockGarnSpawn · - | — | set\_timer "SetGarn", 5000 |
| RockGarnTimer · 6 | e.timer == "SetGarn" | stop\_timer "SetGarn" • spawn\_condition "dawnshroud", 2, 0 • spawn\_condition "dawnshroud", 2, 1 • spawn\_condition "dawnshroud", 1, 0 |
| RockGarnTimer · 11 | e.timer == "Sambata" | stop\_timer "Sambata" • spawn\_condition "dawnshroud", 1, 1 |
| RockGarnTimer · 14 | e.timer == "Rock" | stop\_timer "Rock" • spawn\_condition "dawnshroud", 2, 1 |
| RockGarnSignal · 21 | e.signal == 1 | set\_timer "Sambata", 300000 • spawn\_condition "dawnshroud", 2, 0 |
| RockGarnSignal · 24 | e.signal == 2 | set\_timer "Rock", 300000 • spawn\_condition "dawnshroud", 1, 0 |
| RockDeath · - | — | signal #Rock\_Worker · 174266, 1 |
| SambataDeath · - | — | signal #Rock\_Worker · 174266, 2 |
| event\_encounter\_load · - | — | register\_npc\_event "RockGarn" Event.spawn 174266 RockGarnSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "RockGarn" Event.timer 174266 RockGarnTimer |
| event\_encounter\_load · - | — | register\_npc\_event "RockGarn" Event.signal 174266 RockGarnSignal |
| event\_encounter\_load · - | — | register\_npc\_event "RockGarn" Event.death 174027 RockDeath |
| event\_encounter\_load · - | — | register\_npc\_event "RockGarn" Event.death 174032 SambataDeath |

## T00622

**Ryann Desgrey** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Ryann_Desgrey.lua)

NPC candidates 174175

**Inputs** · hail / anario

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Ryann_Desgrey.lua#L3) \[Anario\] · Anario, outpost, brings, chance · question · variable |
| event\_say · 4 | e.message:findi("anario") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Ryann_Desgrey.lua#L5) Anario, delivery, supposed, hasn't, shown |

## T00623

**Ryklo Rikes** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Ryklo_Rikes.lua)

NPC candidates 174123

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Ryklo_Rikes.lua#L3) outta, it's, tent · question |

## T00632

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "RockGarn" |

## T00624

**Sedona Raines** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Sedona_Raines.lua)

NPC candidates 174066

**Inputs** · hail / mushroom

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Sedona_Raines.lua#L6) \[mushrooms\] · Don't, mushrooms, bothered, little, crazy, gnome |
| event\_say · 7 | e.message:findi("mushroom") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Sedona_Raines.lua#L8) Reiker, brother, covered, looking, shrooms, always |

## T00625

**Thariza Spiritis** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Thariza_Spiritis.lua)

NPC candidates 174088

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Thariza_Spiritis.lua#L3) Kanthek, armor, speak · directions, greeting · variable |

## T00626

**The ground** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/The_ground.lua)

NPC candidates 174318

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 #a\_fungi\_shroom · 174117, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T00627

**Tribal Shaman** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Tribal_Shaman.lua)

NPC candidates 174150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A Tribal Prowler's Pelt #31475 | QuestReward Sambata Tribal Warbeads #29900 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00628

**Wils Otton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Wils_Otton.lua)

NPC candidates 174073

**Inputs** · forest ravager

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("forest ravager") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Wils_Otton.lua#L3) Jon, Carre, Harger, mentioned, ravagers, believe, started, forest · request, hunt, directions • SummonCursorItem Note to Carre #31781 |
| event\_trade · 11 | Note to Wils #31782 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Wils_Otton.lua#L12) Hunter's, Pike, hunting, killed, wolves, we've, glad · request • QuestReward Hunter's Pike #32170 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Wils_Otton.lua#L19) Quiet, yourself, brother, little |

## T00629

**Yharrv Valorus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Yharrv_Valorus.lua)

NPC candidates 174087

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dawnshroud/Yharrv_Valorus.lua#L3) Dawnshroud, welcome · greeting · variable |

