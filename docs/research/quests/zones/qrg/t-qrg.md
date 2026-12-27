# Surefall Glade · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a poacher](#t03806) · [Arrivae Valleren](#t03774) · [Bren Treeclimber](#t03775) · [Corun Finisc](#t03776) · [Durvinna Barkkis](#t03777) · [Errin Pinewhisper](#t03778) · [Frannie](#t03779) · [Frenway Marthank](#t03780) · [Gerael Woodone](#t03781) · [Gillarian Naelev](#t03782) · [Grathin Nilm](#t03783) · [Gurrin Nitestorm](#t03784) · [Hager Sureshot](#t03785) · [Jarse Kedison](#t03786) · [Jhaya Wyndrunner](#t03787) · [Krystal Aspen](#t03788) · [Larsk Juton](#t03789) · [Lerian Wyndrunner](#t03790) · [Mammoth](#t03791) · [Merdan Fleetfoot](#t03792) · [Merona Castekin](#t03793) · [Niera Farbreeze](#t03794) · [Poacher](#t03795) · [Qomber Roblen](#t03796) · [Raken](#t03797) · [Ran Walker](#t03798) · [Sallah](#t03799) · [Salmekia Treherth](#t03800) · [Sequea Erthinon](#t03801) · [Sivina Lutewhisper](#t03802) · [Talym Shoontar](#t03803) · [Te-Anara](#t03804) · [Vesteri Nomanoi](#t03805)

## T03806

**a poacher** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/a_poacher.lua)

NPC candidates 3044

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/a_poacher.lua#L3) Norrath, Hunting, adventurer, killing, myself, profit, surely · greeting |

## T03774

**Arrivae Valleren** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua)

NPC candidates 3009

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("leader") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua#L3) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua#L5) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 6 | e.message:findi("mammoth") or e.message:findi("cave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua#L7) information, secret, best, kept |
| event\_say · 8 | e.message:findi("druid guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua#L9) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 10 | e.message:findi("forge") or e.message:findi("oven") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua#L11) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 12 | e.message:findi("armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua#L13) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 14 | e.message:findi("qeynos") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua#L15) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 16 | e.message:findi("bank") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua#L17) Qeynos, Hold, people, among, vault |
| event\_say · 18 | e.message:findi("talym") or e.message:findi("shoontar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua#L19) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 20 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua#L21) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 22 | e.message:findi("tunarbos") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Arrivae_Valleren.lua#L23) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |

## T03775

**Bren Treeclimber** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Bren_Treeclimber.lua)

NPC candidates 3027

**Inputs** · hail / poacher / millers / mammoth / talym

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Bren_Treeclimber.lua#L3) \[Poachers\] · Bren, Treeclimber, Protector, Pine, Surefall, Glade, Poachers, protecting, animals, beware, lives, sworn · warning, greeting · variable |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Bren_Treeclimber.lua#L5) \[Millers\] · Heh, Poachers, Millers, constantly, valuable, friends, harming, anyone · hunt, conflict, question |
| event\_say · 6 | e.message:findi("millers") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Bren_Treeclimber.lua#L7) Millers, Baobob, butchers, shelter, caught, sister, trying · question |
| event\_say · 8 | e.message:findi("mammoth") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Bren_Treeclimber.lua#L9) Mammoth, poachers, oldest, blade, caves, fates |
| event\_say · 10 | e.message:findi("talym") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Bren_Treeclimber.lua#L11) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_waypoint\_arrive · 20 | e.wp == 258 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Bren_Treeclimber.lua#L22) poachers, clear, bear, keep, mean |

## T03776

**Corun Finisc** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua)

NPC candidates 3022

**Inputs** · hail / inhabitants / tunare / destroy / crook / gnolls / reward / sabertooths / leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L3) \[inhabitants / destroy\] · Corun, Finisc, Jaggedpine, Treefolk, Surefall, Glade, responsibility, inhabitants, destroy, protect, divine · hunt, directions, greeting |
| event\_say · 4 | e.message:findi("inhabitants") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L5) \[Tunare\] · Surefall, Glade, Tunare, brothers, children, defense, gladly, bears · conflict |
| event\_say · 6 | e.message:findi("tunare") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L7) Tunare, Mother, creatures, protect, though, land |
| event\_say · 8 | e.message:findi("destroy") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L9) \[gnolls / Tunare / crook\] · Poachers, Tunare, unprovoked, strength, attack, gnolls, needed · request, conflict |
| event\_say · 10>11 | e.message:findi("crook") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L12) \[Sabertooths\] · Jaggedpine, Treefolk, Sabertooths, destroying, enchanted, pleasure, recover, broken · request, hunt, question |
| event\_say · 10>13 | e.message:findi("crook") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L14) dedication, discuss, matters, cause, prove |
| event\_say · 10>15 | e.message:findi("crook") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L16) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 18 | e.message:findi("gnolls") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L19) \[reward\] · Sabertooths, Blackburrow, Surefall, Glade, Qeynos, Hills, Sabertooth, Grizzly, Falls, constantly, skulking, patrols, vicious, attack · directions, gratitude, conflict |
| event\_say · 20>21 | e.message:findi("reward") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L22) Jaggedpine, Treefolk, offering, remember, skulking, slaying, bounty · request, gratitude |
| event\_say · 20>23 | e.message:findi("reward") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L24) dedication, discuss, matters, cause, prove |
| event\_say · 20>25 | e.message:findi("reward") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L26) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 28 | e.message:findi("sabertooths") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L29) Blackburrow, Sabertooths, regular, called, gnolls, surely, basis |
| event\_say · 30 | e.message:findi("leader") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L31) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 32 | e.message:findi("poacher") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L33) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 34 | e.message:findi("mammoth") or e.message:findi("cave") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L35) information, secret, best, kept |
| event\_say · 36 | e.message:findi("druid guild") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L37) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 38 | e.message:findi("forge") or e.message:findi("oven") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L39) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 40 | e.message:findi("armor") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L41) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 42 | e.message:findi("qeynos") | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L43) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 44 | e.message:findi("bank") | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L45) Qeynos, Hold, people, among, vault |
| event\_say · 46 | e.message:findi("talym") or e.message:findi("shoontar") | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L47) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 48 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L49) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 50 | e.message:findi("tunarbos") | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L51) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |
| event\_trade · - | — | [L57 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L57) Treefolk, recovered, broken, gnolls, repair, tragic · trade |
| event\_trade · 59 | player:GetFactionValue(NPC) \>= 100 and Gnoll Paw #13700 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L60) tracking, poacher, filthy, little, reward · request, gratitude • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 2 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -2 • Faction Guards of Qeynos #262 1 • QuestReward none · XP 1500 · coin math.random(10)c math.random(10)s math.random(0,8)g math.random(0,2)p |
| event\_trade · 67 | player:GetFactionValue(NPC) \>= 100 and Bottom of Broken Staff #13231 + Top of Broken Staff #13232 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L68) Excellent, Jaggedpine, Crook, Tunare's, Tunare, impervious, creatures, otherwise, physical, strength · directions, conflict • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 2 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -2 • Faction Guards of Qeynos #262 1 • QuestReward Jaggedpine Crook #13230 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 80 | e.wp == 3 or e.wp == 18 or e.wp == 29 | [L81 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L81) Heed, Tunare, Surefall, Glade, undisturbed, wishes, bears, leave · standing |
| event\_waypoint\_arrive · 82 | e.wp == 11 | [L83 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Corun_Finisc.lua#L83) Tunare, become, glade, serve |

## T03777

**Durvinna Barkkis** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua)

NPC candidates 3007

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("leader") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua#L3) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua#L5) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 6 | e.message:findi("mammoth") or e.message:findi("cave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua#L7) information, secret, best, kept |
| event\_say · 8 | e.message:findi("druid guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua#L9) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 10 | e.message:findi("forge") or e.message:findi("oven") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua#L11) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 12 | e.message:findi("armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua#L13) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 14 | e.message:findi("qeynos") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua#L15) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 16 | e.message:findi("bank") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua#L17) Qeynos, Hold, people, among, vault |
| event\_say · 18 | e.message:findi("talym") or e.message:findi("shoontar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua#L19) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 20 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua#L21) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 22 | e.message:findi("tunarbos") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Durvinna_Barkkis.lua#L23) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |

## T03778

**Errin Pinewhisper** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua)

NPC candidates 3041

**Inputs** · hail / sturdy outfit / boots / bracer / cap / gloves / leggings / sleeves / tunic / silk thread / issue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L3) \[sturdy outfit\] · Surefall, Glade, Errin, Pinewhisper, Ranger, Karana, Storm, Lord, Tunare, worshipers, dangerous, instruct, prepared, residing · directions, greeting |
| event\_say · 4 | e.message:findi("sturdy outfit") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L5) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic / issue\] · Norrath, Pine, Scout, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, assistance, depending, materials, outfitted · question • SummonCursorItem Curing Kit #17125 |
| event\_say · 7 | e.message:findi("boots") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L8) \[silk thread\] · Pine, Scout, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, whiskered, whiskers, combine • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 10 | e.message:findi("bracer") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L11) \[silk thread\] · Pine, Scout, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, necessary, whiskers, combine, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 13 | e.message:findi("cap") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L14) \[silk thread\] · Pine, Scout, Cap, Curing, Kit, Tattered, Coif, Pattern, components, necessary, whiskered, combine, require • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 16 | e.message:findi("gloves") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L17) \[silk thread\] · Pine, Scout, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, whiskered, whiskers, combine • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 19 | e.message:findi("leggings") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L20) \[silk thread\] · Pine, Scout, Leggings, Curing, Kit, Tattered, Pant, Pattern, components, necessary, whiskered, combine, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L23) \[silk thread\] · Pine, Scout, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, require • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 25 | e.message:findi("tunic") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L26) \[silk thread\] · Pine, Scout, Tunic, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, require • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 28 | e.message:findi("silk thread") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L29) Silk, spiderling, together, created, sewing, thread |
| event\_say · 30 | e.message:findi("issue") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L31) Surefall, Glade, Qeynos, Hills, Yollis, Jenkin, Western, Plains, Karana, Jaggedpine, Treefolk, retribution, discovered, identified · request, directions |
| event\_trade · 38 | Yollis Jenkin's Head #19949 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L39) Jaggedpine, Treefolk, dedication, sharpening, unfamiliar, finishing, sharpened · request, gratitude, conflict • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 2 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -2 • Faction Guards of Qeynos #262 1 • QuestReward Rusty Pine Scout Sword #19950 · exp 1000 |
| event\_trade · 47 | Sharpened Pine Scout Sword #20104 + Gnoll Fang #13915 + Large King Snake Skin #19945 | [L48 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Errin_Pinewhisper.lua#L48) luminescent, attaches, fashions, polishes, polish • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 1 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -1 • Faction Guards of Qeynos #262 1 • QuestReward Pine Scout Longsword #20263 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03779

**Frannie** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua)

NPC candidates 3020

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("leader") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua#L3) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua#L5) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 6 | e.message:findi("mammoth") or e.message:findi("cave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua#L7) information, secret, best, kept |
| event\_say · 8 | e.message:findi("druid guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua#L9) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 10 | e.message:findi("forge") or e.message:findi("oven") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua#L11) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 12 | e.message:findi("armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua#L13) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 14 | e.message:findi("qeynos") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua#L15) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 16 | e.message:findi("bank") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua#L17) Qeynos, Hold, people, among, vault |
| event\_say · 18 | e.message:findi("talym") or e.message:findi("shoontar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua#L19) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 20 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua#L21) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 22 | e.message:findi("tunarbos") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frannie.lua#L23) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |

## T03780

**Frenway Marthank** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua)

NPC candidates 3021

**Inputs** · hail / bayle list / toe.\* bayle list / mammoth / bad news / antonius / leader / poacher / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L3) \[bad news\] · melancholy, stranger, brought, excuse, sorrow · greeting |
| event\_say · 4 | e.message:findi("bayle list") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L5) \[Antonius Bayle\] · Bayle, List, Antonius, property, betray, refuse, return, known · request, standing |
| event\_say · 6 | e.message:findi("toe.\* bayle list") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L7) \[Bayle List / Mammoth\] · Bayle, List, Mammoth, inside, beast, belly, gone, lies |
| event\_say · 8 | e.message:findi("mammoth") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L9) Mammoth, Protector, Pine, Kill, approached, swallowed, inhabits, forbid, inside · request, hunt, directions |
| event\_say · 10 | e.message:findi("bad news") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L11) unfortunate, protecting, territory, accident, devoured · standing, question |
| event\_say · 12 | e.message:findi("antonius") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L13) Antonius, Bayle, childhood, entrusted, explained, gibberish, friends |
| event\_say · 14 | e.message:findi("leader") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L15) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 16 | e.message:findi("poacher") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L17) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 18 | e.message:findi("druid guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L19) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 20 | e.message:findi("forge") or e.message:findi("oven") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L21) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 22 | e.message:findi("armor") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L23) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 24 | e.message:findi("qeynos") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L25) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 26 | e.message:findi("bank") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L27) Qeynos, Hold, people, among, vault |
| event\_say · 28 | e.message:findi("talym") or e.message:findi("shoontar") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L29) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 30 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L31) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 32 | e.message:findi("tunarbos") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L33) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |
| event\_trade · 40 | Bayle List II #18809 + Mammoth's Hide #13912 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Frenway_Marthank.lua#L41) Mammoth's, satisfied, sight, feel, hide · gratitude · variable • Faction Protectors of Pine #302 5 • Faction Jaggedpine Treefolk #272 1 • Faction Sabertooths of Blackburrow #306 -1 • Faction Guards of Qeynos #262 1 • QuestReward Bayle List II #18809 · XP 500 · coin 0c 6s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03781

**Gerael Woodone** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua)

NPC candidates 3034

**Inputs** · hail / deliver a flask / Jale Phlintoes / unkempt druid / linaya / leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L3) \[deliver a flask\] · Plains, Karana, adventurer, adventure, testifies, yourself, deliver · request · variable |
| event\_say · 4>5 | e.message:findi("deliver a flask") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L6) Plains, Karana, Linaya, Sowlin, Highpass, Hold, Farewell, alongside, delivery, nitrates, splendid, stronger · request, directions, trade • SummonCursorItem Flask of Nitrates #13945 |
| event\_say · 4>8 | e.message:findi("deliver a flask") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L9) Jaggedpine, Treefolk, appreciate, important, allowing, matters, handle · gratitude, standing |
| event\_say · 4>10 | e.message:findi("deliver a flask") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L11) Jaggedpine, Treefolk, Begone, residents, measures, drastic, forced, forest · standing |
| event\_say · 13 | e.message:findi("Jale Phlintoes") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L14) Jale, Phlintoes, Jaggedpine, Treefolk, Young, Unfortunate, activities, conflicts, somewhere, terrorist, orphaned · trade |
| event\_say · 15 | e.message:findi("unkempt druid") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L16) \[Jale Phlintoes\] · Unkempt, Druids, Jale, Phlintoes, Citizens, Tunare's, transgressions, coordinates, lumbermills, understand, contorted |
| event\_say · 17 | e.message:findi("linaya") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L18) Linaya, Sowlin, Plains, Karana, Jaggedpine, farmhouse, inherited, student, choose, estate · standing, question |
| event\_say · 19 | e.message:findi("leader") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L20) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 21 | e.message:findi("poacher") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L22) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 23 | e.message:findi("mammoth") or e.message:findi("cave") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L24) information, secret, best, kept |
| event\_say · 25 | e.message:findi("druid guild") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L26) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 27 | e.message:findi("forge") or e.message:findi("oven") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L28) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 29 | e.message:findi("armor") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L30) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 31 | e.message:findi("qeynos") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L32) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 33 | e.message:findi("bank") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L34) Qeynos, Hold, people, among, vault |
| event\_say · 35 | e.message:findi("talym") or e.message:findi("shoontar") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L36) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 37 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L38) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 39 | e.message:findi("tunarbos") | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L40) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |
| event\_trade · 47 | player:GetFactionValue(NPC) \>= -500 and A Tattered Cloth Note #18911 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L48) \[they are trying to kill him\] · Qeynos, Ambassador, Gash, Captain, Tillin, Guard, danger, inform, trying, kill, note · hunt, directions, warning • Faction Jaggedpine Treefolk #272 15 • Faction Protectors of Pine #302 3 • Faction QRG Protected Animals #343 2 • Faction Unkempt Druids #324 -3 • Faction Guards of Qeynos #262 2 • QuestReward A Tattered Cloth Note #18912 · XP 1000 · coin 0c math.random(10)s math.random(10)g 0p |
| event\_trade · 56 | player:GetFactionValue(NPC) \>= -500 and Black Wood Chip #12141 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gerael_Woodone.lua#L57) Unkempt, Druids, Jaggedpine, watchful, bravery, defense, alive, keep · request • Faction Protectors of Pine #302 20 • Faction Jaggedpine Treefolk #272 5 • Faction QRG Protected Animals #343 3 • Faction Unkempt Druids #324 -5 • Faction Guards of Qeynos #262 3 • QuestReward pool Cracked Staff #6018 \| Spell: Lull Animal #15240 \| Wooden Shield #9006 \| Raw-hide Leggings #2147 \| Spell: Flame Lick #15239 \| Spell: Cure Disease #15213 \| Spell: Dance of the Fireflies #15237 \| Leather Cloak #2006 \| Spell: Invoke Lightning #15252 \| Spell: Ward Summoned #15248 \| Round Shield #9002 \| Large Raw-hide L |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03782

**Gillarian Naelev** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua)

NPC candidates 3025

**Inputs** · hail / poaching / join the hunt / master poacher / leader / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L3) \[poaching\] · Surefall, Glade, poaching, welcome, friend, remind, hope · greeting |
| event\_say · 4 | e.message:findi("poaching") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L5) \[join the hunt\] · Poaching, Protectors, Pine, inhabitants, includes, poachers, wildlife, hunting · hunt |
| event\_say · 6>7 | e.message:findi("join the hunt") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L8) Surefall, Glade, Qeynos, Hills, Often, Blackburrow, Let's, especially, ourselves, poachers, lookout, mounted · request, directions |
| event\_say · 6>9 | e.message:findi("join the hunt") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L10) Protectors, Jaggedpine, Begone, reputation, forest, enemy, dare, face · standing, question |
| event\_say · 12 | e.message:findi("master poacher") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L13) Talym, Shoontar, Hager, Sureshot, practicing, archery, collect, poacher, bounty · request, directions |
| event\_say · 14 | e.message:findi("leader") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L15) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 16 | e.message:findi("mammoth") or e.message:findi("cave") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L17) information, secret, best, kept |
| event\_say · 18 | e.message:findi("druid guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L19) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 20 | e.message:findi("forge") or e.message:findi("oven") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L21) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 22 | e.message:findi("armor") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L23) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 24 | e.message:findi("qeynos") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L25) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 26 | e.message:findi("bank") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L27) Qeynos, Hold, people, among, vault |
| event\_say · 28 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L29) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 30 | e.message:findi("tunarbos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L31) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |
| event\_trade · 38 | Gnoll Head #13813 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L39) Fantastic, Hager, destructive, fletchers, crafted, ourself, pleased · gratitude • Faction Protectors of Pine #302 25 • Faction Jaggedpine Treefolk #272 6 • Faction Sabertooths of Blackburrow #306 -3 • Faction Guards of Qeynos #262 6 • QuestReward Rough Elm Recurve Bow #8803 · XP 6000 · coin 0c 2s 0g 0p |
| event\_trade · 45 | Poacher's Head #13825 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gillarian_Naelev.lua#L46) \[master poacher\] · poachers, surfaced, cleanse, poacher, indeed • Faction Protectors of Pine #302 15 • Faction Jaggedpine Treefolk #272 3 • Faction Sabertooths of Blackburrow #306 -2 • Faction Guards of Qeynos #262 3 • QuestReward none · XP 6000 · coin 0c 2s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03783

**Grathin Nilm** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua)

NPC candidates 3036

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("leader") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua#L3) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua#L5) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 6 | e.message:findi("mammoth") or e.message:findi("cave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua#L7) information, secret, best, kept |
| event\_say · 8 | e.message:findi("druid guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua#L9) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 10 | e.message:findi("forge") or e.message:findi("oven") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua#L11) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 12 | e.message:findi("armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua#L13) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 14 | e.message:findi("qeynos") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua#L15) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 16 | e.message:findi("bank") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua#L17) Qeynos, Hold, people, among, vault |
| event\_say · 18 | e.message:findi("talym") or e.message:findi("shoontar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua#L19) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 20 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua#L21) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 22 | e.message:findi("tunarbos") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Grathin_Nilm.lua#L23) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |

## T03784

**Gurrin Nitestorm** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gurrin_Nitestorm.lua)

NPC candidates 3014

**Inputs** · hail / duty / barricade / guide

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gurrin_Nitestorm.lua#L3) \[duty\] · Gurrin, Nitestorm, Rainkeeper, Jaggedpine, Tree, Folk, Aaaah, blacksmith, corruption, excitement, although, brethren · greeting |
| event\_say · 4 | e.message:findi("duty") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gurrin_Nitestorm.lua#L5) \[barricades\] · Beyond, Rainkeeper, Knights, Thunder, Rainkeeper's, Qeynos, Truly, circumstances, reunification, furthermore, opportunity, barricades · directions |
| event\_say · 6 | e.message:findi("barricade") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gurrin_Nitestorm.lua#L7) Antonious, Qeynos, Norrath, Jaggedpine, Rainkeeper's, Knowing, Tree, Folk, consideration, indefinitely, constructed, politically, boundaries |
| event\_say · 8 | e.message:findi("guide") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gurrin_Nitestorm.lua#L9) Indeed, Kaithys, intentions, overturned, fulfilled, properly, purified · request |
| event\_trade · 16 | player:GetFaction(NPC) \< 2 and Writ of Thunder #8908 + Silver Blade of Rot #8911 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Gurrin_Nitestorm.lua#L17) \[guide\] · Gurrin, Malvesti, Deathrot, Knight, However, incantation, corruption, carefully, although, examines • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Purified Silver Blade #8915 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03785

**Hager Sureshot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua)

NPC candidates 3032

**Inputs** · hail / abide by the laws / mammoth / tunare / talym shoontar / wish to collect.\* bounty / brothers to the east / leader / poacher / druid guild / forge \| oven / armor / qeynos / bank / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "repeat", 90000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L7) \[will abide by the laws\] · Feel, Surefall, Glade, punishment, hunting, whilst, abide, death · greeting, trade, standing, conflict, question · variable |
| event\_say · 8 | e.message:findi("abide by the laws") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L9) \[Mammoth\] · Mammoth, Hunters, Instead, accuracy, infested, assured, flocked, heavily · directions |
| event\_say · 10 | e.message:findi("mammoth") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L11) \[Tunare / Talym Shoontar\] · Mammoth, Tunare, Mammoth's, Jaggedpine, Even, Talym, Shoontar, profitable, infamous, presence, blessed, poacher · hunt |
| event\_say · 12 | e.message:findi("tunare") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L13) \[brothers to the east\] · Mother, Creator, throughout, creations, brothers, denizens, swearing · directions, question |
| event\_say · 14 | e.message:findi("talym shoontar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L15) \[wish to collect the bounty\] · Talym, Shoontar, Halas, Plains, Karana, organized, poachers, collect, parties, poacher · request, question |
| event\_say · 16 | e.message:findi("wish to collect.\* bounty") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L17) That's, Spoken, Protector, Pine, Last, Talym, Shoontar, Plains, Karana, Qeynos, End, merchant, collect, hunting · request |
| event\_say · 18 | e.message:findi("brothers to the east") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L19) Faydarks, Faydwer, Both, Tunare's, communities, continent, brothers, harmony, respect |
| event\_say · 20 | e.message:findi("leader") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L21) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 22 | e.message:findi("poacher") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L23) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 24 | e.message:findi("druid guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L25) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 26 | e.message:findi("forge") or e.message:findi("oven") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L27) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 28 | e.message:findi("armor") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L29) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 30 | e.message:findi("qeynos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L31) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 32 | e.message:findi("bank") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L33) Qeynos, Hold, people, among, vault |
| event\_say · 34 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L35) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 36 | e.message:findi("tunarbos") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L37) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |
| event\_trade · 44 | A tattered note #18709 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L45) Protectors, Pine, Wear, Larsk, Juton, beautiful, welcome, defend, guild, power · directions, greeting • Faction Protectors of Pine #302 100 • Faction Jaggedpine Treefolk #272 25 • Faction Sabertooths of Blackburrow #306 -15 • Faction Guards of Qeynos #262 25 • QuestReward Mud Stained Tunic\* #13509 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 51 | Barbarian Head #13913 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Hager_Sureshot.lua#L52) Protectors, Pine, hunting, suggest, ranger, reward, unable · gratitude, trade • Faction Protectors of Pine #302 20 • Faction Jaggedpine Treefolk #272 5 • Faction Sabertooths of Blackburrow #306 -3 • Faction Guards of Qeynos #262 5 • QuestReward pool Tailored Quiver #17804 \| Wooden Shield #9006 \| Buckler #9001 \| Hunting Bow #8011 · XP 1000 · coin 0c math.random(15)s math.random(10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | DoAnim 9 |

## T03786

**Jarse Kedison** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua)

NPC candidates 3043

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("leader") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua#L3) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua#L5) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 6 | e.message:findi("mammoth") or e.message:findi("cave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua#L7) information, secret, best, kept |
| event\_say · 8 | e.message:findi("druid guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua#L9) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 10 | e.message:findi("forge") or e.message:findi("oven") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua#L11) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 12 | e.message:findi("armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua#L13) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 14 | e.message:findi("qeynos") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua#L15) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 16 | e.message:findi("bank") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua#L17) Qeynos, Hold, people, among, vault |
| event\_say · 18 | e.message:findi("talym") or e.message:findi("shoontar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua#L19) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 20 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua#L21) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 22 | e.message:findi("tunarbos") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jarse_Kedison.lua#L23) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |

## T03787

**Jhaya Wyndrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua)

NPC candidates 3015

**Inputs** · hail / time.\* precious / jade studded / items / how to make / black rawhide tunic / Polished Jade Stones / stolen pouches / Greshvoule / cured panther hide / gifts of the forest / wisps of potameid hair / trying / shadowjade circlet / blackened mithril chain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 750 | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L4) \[troubles / time is so precious\] · acquaintance, precious', pleasure, precious, troubles · request, greeting, standing · variable |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L6) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L8) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 10>11 | e.message:findi("time.\* precious") → player:GetFactionValue(NPC) \>= 750 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L12) Jaggedpine, Glade, separation, comrades, changed, corrupt, excited · directions, warning |
| event\_say · 10>13 | e.message:findi("time.\* precious") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L14) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 10>15 | e.message:findi("time.\* precious") → otherwise | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L16) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 18>19 | e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 750 | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L20) \[items\] · Nolan, Greenwood, Unfortunately, Glade, fulfilling, necessary, friend's, interest, properly · request |
| event\_say · 18>21 | e.message:findi("jade studded") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L22) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 18>23 | e.message:findi("jade studded") → otherwise | [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L24) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 26>27 | e.message:findi("items") → player:GetFactionValue(NPC) \>= 750 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L28) \[Pouch of Polished Jade Stones / Black Rawhide Tunic\] · Pouch, Polished, Jade, Stones, Black, Rawhide, Tunic, apologize, yourself, acquire, fulfill, natural |
| event\_say · 26>29 | e.message:findi("items") → player:GetFactionValue(NPC) \>= 0 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L30) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 26>31 | e.message:findi("items") → otherwise | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L32) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 34>35 | e.message:findi("how to make") → player:GetFactionValue(NPC) \>= 750 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L36) \[Cured Panther Hide / Wisps of Potameid Hair\] · Cured, Panther, Hide, Wisps, Potameid, Hair, Black, Rawhide, Tunic, Nolan, appropriate, successful, materials, tailoring |
| event\_say · 34>37 | e.message:findi("how to make") → player:GetFactionValue(NPC) \>= 0 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L38) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 34>39 | e.message:findi("how to make") → otherwise | [L40 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L40) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 42>43 | e.message:findi("black rawhide tunic") → player:GetFactionValue(NPC) \>= 750 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L44) \[how to make\] · Jaggedpine, Black, Rawhide, Tunic, resources, nature's, yourself, embrace, fullest |
| event\_say · 42>45 | e.message:findi("black rawhide tunic") → player:GetFactionValue(NPC) \>= 0 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L46) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 42>47 | e.message:findi("black rawhide tunic") → otherwise | [L48 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L48) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 50>51 | e.message:findi("Polished Jade Stones") → player:GetFactionValue(NPC) \>= 750 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L52) \[find / stolen pouches\] · Jaggedpine, Unfortunately, exclusively, themselves, craftsman, potential, artisans · directions |
| event\_say · 50>53 | e.message:findi("Polished Jade Stones") → player:GetFactionValue(NPC) \>= 0 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L54) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 50>55 | e.message:findi("Polished Jade Stones") → otherwise | [L56 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L56) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 58>59 | e.message:findi("stolen pouches") → player:GetFactionValue(NPC) \>= 750 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L60) \[Greshvoule\] · Blackburrow, Jaggedpine, Forest, Qeynos, Fort, Greshvoule, establishments, individuals, maliciously, passageway, barbarous · hunt |
| event\_say · 58>61 | e.message:findi("stolen pouches") → player:GetFactionValue(NPC) \>= 0 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L62) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 58>63 | e.message:findi("stolen pouches") → otherwise | [L64 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L64) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 66>67 | e.message:findi("Greshvoule") → player:GetFactionValue(NPC) \>= 750 | [L68 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L68) Greshvoule, Callisa, Permafrost, construction, subterranean, specialized, passageway, barbarian · hunt, directions |
| event\_say · 66>69 | e.message:findi("Greshvoule") → player:GetFactionValue(NPC) \>= 0 | [L70 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L70) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 66>71 | e.message:findi("Greshvoule") → otherwise | [L72 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L72) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 74>75 | e.message:findi("cured panther hide") → player:GetFactionValue(NPC) \>= 750 | [L76 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L76) \[gifts of the forest\] · Elishia, Blackguard, Likely, Flawless, Panther, Hide, Lerian, specialized', arrangement, carelessly, despicable, reputation · directions, standing |
| event\_say · 74>77 | e.message:findi("cured panther hide") → player:GetFactionValue(NPC) \>= 0 | [L78 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L78) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 74>79 | e.message:findi("cured panther hide") → otherwise | [L80 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L80) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 82>83 | e.message:findi("gifts of the forest") → player:GetFactionValue(NPC) \>= 750 | [L84 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L84) Dew, Hatchling, woodlands, constant, foraging, generous, harming · request, directions |
| event\_say · 82>85 | e.message:findi("gifts of the forest") → player:GetFactionValue(NPC) \>= 0 | [L86 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L86) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 82>87 | e.message:findi("gifts of the forest") → otherwise | [L88 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L88) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 90>91 | e.message:findi("wisps of potameid hair") → player:GetFactionValue(NPC) \>= 750 | [L92 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L92) \[trying\] · Jaggedpine, Potameides, Norrath's, Nolan, Hatchling, Norrath, civilizations, construction, interrupted, developing, extinction |
| event\_say · 90>93 | e.message:findi("wisps of potameid hair") → player:GetFactionValue(NPC) \>= 0 | [L94 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L94) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 90>95 | e.message:findi("wisps of potameid hair") → otherwise | [L96 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L96) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 98>99 | e.message:findi("trying") → player:GetFactionValue(NPC) \>= 750 | [L100 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L100) Potameides, Queen, Nhyalia, Hatchling, Unfortunately, Potameid, Maidens, understandable, destruction, discouraged, hostility, neighbors · request, hunt, directions |
| event\_say · 98>101 | e.message:findi("trying") → player:GetFactionValue(NPC) \>= 0 | [L102 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L102) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 98>103 | e.message:findi("trying") → otherwise | [L104 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L104) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 106>107 | e.message:findi("shadowjade circlet") → player:GetFactionValue(NPC) \>= 750 | [L108 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L108) \[Blackened Mithril Chain\] · Cheyloh, Qeynos, Jaggedpine, Shadowjade, Weave, Vines, Moss, Blackened, Mithril, Chain, inexperienced, attempting, components, destroyed · directions |
| event\_say · 106>109 | e.message:findi("shadowjade circlet") → player:GetFactionValue(NPC) \>= 0 | [L110 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L110) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 106>111 | e.message:findi("shadowjade circlet") → otherwise | [L112 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L112) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_say · 114>115 | e.message:findi("blackened mithril chain") → player:GetFactionValue(NPC) \>= 750 | [L116 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L116) Qeynos, Unfortunately, Lavastorm, Blackened, Mithril, Norrath, Nyuae, Cruel, Teir, Dal, Ocean, Tears, Retrieve, Chain · request, directions, trade |
| event\_say · 114>117 | e.message:findi("blackened mithril chain") → player:GetFactionValue(NPC) \>= 0 | [L118 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L118) Jhaya, Wyndrunner, Rainkeeper, Jaggedpine, Forest, Being, Qeynos, acquaintance, acceptance, apprentice, distracted, seamstress · request, greeting, standing · variable |
| event\_say · 114>119 | e.message:findi("blackened mithril chain") → otherwise | [L120 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L120) Rainkeeper, Karana's, unfortunately, overwhelmed, acceptance, especially, blessings · request, directions, standing |
| event\_trade · 128 | player:GetFactionValue(NPC) \>= 750 and Black Rawhide Tunic #8763 + Pouch of Polished Jade Stones #8762 | [L129 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L129) Excellent, Nolan, Jade, Studded, Tunic, impressed, requested, avenging, departed, exactly · request, gratitude • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Jade Studded Rawhide Tunic #8761 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 135 | player:GetFactionValue(NPC) \>= 750 and Shadowjade Weave #8884 + Blackened Mithril Chain #8885 | [L136 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Jhaya_Wyndrunner.lua#L136) Excellent, Cheyloh, impressed, circlet, exactly, success, awaits · gratitude • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Shadowjade Circlet #8883 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03788

**Krystal Aspen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua)

NPC candidates 3026

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("leader") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua#L3) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua#L5) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 6 | e.message:findi("mammoth") or e.message:findi("cave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua#L7) information, secret, best, kept |
| event\_say · 8 | e.message:findi("druid guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua#L9) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 10 | e.message:findi("forge") or e.message:findi("oven") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua#L11) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 12 | e.message:findi("armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua#L13) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 14 | e.message:findi("qeynos") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua#L15) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 16 | e.message:findi("bank") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua#L17) Qeynos, Hold, people, among, vault |
| event\_say · 18 | e.message:findi("talym") or e.message:findi("shoontar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua#L19) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 20 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua#L21) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 22 | e.message:findi("tunarbos") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Krystal_Aspen.lua#L23) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |

## T03789

**Larsk Juton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua)

NPC candidates 3024

**Inputs** · hail / sabertooth / pact / halt.\* meeting / assist.\* extermination of.\* gnoll brewer / blackburrow stout / Cloak of Jaggedpine / leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L5) \[Sabertooths\] · Adventurer, Surefall, Glade, Jaggedpine, Sabertooths, attacking, travelers, enjoying, careful, leaving · warning, greeting |
| event\_say · 6 | e.message:findi("sabertooth") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L7) \[pact\] · Blackburrow, Sabertooths, Qeynos, merchants, between, regular, called, gnolls |
| event\_say · 8 | e.message:findi("pact") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L9) \[halt this meeting\] · Sources, Qeynos, Sabertooths, Hills, somewhere, merchant, between, forward, meeting · directions |
| event\_say · 10>11 | e.message:findi("halt.\* meeting") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L12) Qeynos, Hills, Furgoot, Furgy, evidence, merchant, evening, killing, meeting · hunt, directions |
| event\_say · 10>13 | e.message:findi("halt.\* meeting") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L14) Protectors, Jaggedpine, important, helpful, matters, noticed, trusted |
| event\_say · 10>15 | e.message:findi("halt.\* meeting") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L16) Protectors, Jaggedpine, Begone, reputation, forest, enemy, dare, face · standing, question |
| event\_say · 18>19 | e.message:findi("assist.\* extermination of.\* gnoll brewer") → player:GetFactionValue(NPC) \>= 100 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L20) \[Cloak of Jaggedpine\] · Within, Blackburrow, Stout, During, Cloak, Jaggedpine, recovered, reported, brewers, mission, bowels · request, hunt, directions |
| event\_say · 18>21 | e.message:findi("assist.\* extermination of.\* gnoll brewer") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L22) Protectors, Jaggedpine, important, helpful, matters, noticed, trusted |
| event\_say · 18>23 | e.message:findi("assist.\* extermination of.\* gnoll brewer") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L24) Protectors, Jaggedpine, Begone, reputation, forest, enemy, dare, face · standing, question |
| event\_say · 26 | e.message:findi("blackburrow stout") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L27) Blackburrow, Stout, Qeynos, Even, barkeeps, surprise, created, illegal, gnolls · trade |
| event\_say · 28 | e.message:findi("Cloak of Jaggedpine") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L29) Cloak, Jaggedpine, Sabertooths, enchantments, dexterity, enchanted, increase, awarded |
| event\_say · 30 | e.message:findi("leader") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L31) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 32 | e.message:findi("poacher") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L33) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 34 | e.message:findi("mammoth") or e.message:findi("cave") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L35) information, secret, best, kept |
| event\_say · 36 | e.message:findi("druid guild") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L37) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 38 | e.message:findi("forge") or e.message:findi("oven") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L39) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 40 | e.message:findi("armor") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L41) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 42 | e.message:findi("qeynos") | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L43) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 44 | e.message:findi("bank") | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L45) Qeynos, Hold, people, among, vault |
| event\_say · 46 | e.message:findi("talym") or e.message:findi("shoontar") | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L47) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 48 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L49) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 50 | e.message:findi("tunarbos") | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L51) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |
| event\_trade · - | — | [L57 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L57) \[Cloak of Jaggedpine\] · Blackburrow, Cloak, Jaggedpine, reward, casks, least, three, work · gratitude |
| event\_trade · 59 | player:GetFactionValue(NPC) \>= 100 and Gnoll Head #13309 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L60) \[assist in the extermination of the gnoll brewers\] · extermination, alliance, services, between, brewers · gratitude, conflict • Faction Protectors of Pine #302 25 • Faction Jaggedpine Treefolk #272 6 • Faction Sabertooths of Blackburrow #306 -3 • Faction Guards of Qeynos #262 1 • QuestReward pool Raw-hide Skullcap #2137 \| Raw-hide Tunic #2140 \| Wooden Shield #9006 \| Bronze Broad Sword #5033 · XP 20000 · coin math.random(5)c math.random(5)s math.random(5)g 0p |
| event\_trade · 67 | player:GetFactionValue(NPC) \>= 100 and Blackburrow Cask #17970 + Blackburrow Cask #17970 + Blackburrow Cask #17970 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L68) Excellent, Ridding, Cloak, Jaggedpine, enchantments, certainly, planning, whatever, beasts • Faction Protectors of Pine #302 20 • Faction Jaggedpine Treefolk #272 5 • Faction Sabertooths of Blackburrow #306 -3 • Faction Guards of Qeynos #262 5 • QuestReward Cloak of Jaggedpine #2915 · XP 1000 · coin math.random(5)c math.random(5)s math.random(5)g 0p |
| event\_trade · 74 | player:GetFactionValue(NPC) \>= -100 and A tattered note #18811 | [L75 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Larsk_Juton.lua#L75) Fine, Work, Hmmm, Captain, City, Guard, Qeynos, Tillin, Whoever, Watch, looking, attend, friend, killed · request · variable • Faction Protectors of Pine #302 5 • Faction Jaggedpine Treefolk #272 1 • Faction Sabertooths of Blackburrow #306 -1 • Faction Guards of Qeynos #262 1 • QuestReward A tattered note #18815 · XP 5000 · coin math.random(5)c math.random(5)s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03790

**Lerian Wyndrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua)

NPC candidates 3016

**Inputs** · hail / leggings / needed components / spool of moss thread / sharktooth sleeves / more must i do / mithril fern boots / bracer / braids of pine / forest woven gloves / blackened mithril netting

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 750 | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L4) \[you have come to inquire about my presence here\] · Jaggedpine, recognize, presence, assured, forgive, grounds · greeting · variable |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L6) Rainkeeper, However, Residents, Pine, Karana, corruption, blessedly, presence, reaching, stranger |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L8) However, Rainkeeper's, Until, emotionless, corruption, abandoned, continues, receptive · request · variable |
| event\_say · 10>11 | e.message:findi("leggings") → player:GetFactionValue(NPC) \>= 750 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L12) \[needed components\] · Aaaahh, Jaggedpine, Cheyloh, Moss, Threaded, Rawhide, Leggings, components, knowledge, disposal, services, ancient · standing |
| event\_say · 10>13 | e.message:findi("leggings") → player:GetFactionValue(NPC) \>= 0 | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L14) Rainkeeper, However, Residents, Pine, Karana, corruption, blessedly, presence, reaching, stranger |
| event\_say · 10>15 | e.message:findi("leggings") → otherwise | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L16) However, Rainkeeper's, Until, emotionless, corruption, abandoned, continues, receptive · request · variable |
| event\_say · 18>19 | e.message:findi("needed components") → player:GetFactionValue(NPC) \>= 750 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L20) \[Spool of Moss Thread\] · Moss, Threaded, Rawhide, Leggings, Pine, Ruined, Spool, Thread, Shrine, Brell, Serilis, Jaggedpine, Rainkeeper, specelseific · request, directions, gratitude |
| event\_say · 18>21 | e.message:findi("needed components") → player:GetFactionValue(NPC) \>= 0 | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L22) Rainkeeper, However, Residents, Pine, Karana, corruption, blessedly, presence, reaching, stranger |
| event\_say · 18>23 | e.message:findi("needed components") → otherwise | [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L24) However, Rainkeeper's, Until, emotionless, corruption, abandoned, continues, receptive · request · variable |
| event\_say · 26>28 | e.message:findi("spool of moss thread") → player:GetFactionValue(NPC) \>= 750 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L29) Shadowjade, Moss, Threads, Hatchling, Jaggedpine, Potameid, Bewilders, River, Combine, Threaded, Leggings, Rainkeeper, attempting, carefully · request, directions |
| event\_say · 26>30 | e.message:findi("spool of moss thread") → player:GetFactionValue(NPC) \>= 0 | [L31 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L31) Rainkeeper, However, Residents, Pine, Karana, corruption, blessedly, presence, reaching, stranger |
| event\_say · 26>32 | e.message:findi("spool of moss thread") → otherwise | [L33 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L33) However, Rainkeeper's, Until, emotionless, corruption, abandoned, continues, receptive · request · variable |
| event\_say · 35>36 | e.message:findi("sharktooth sleeves") → player:GetFactionValue(NPC) \>= 750 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L37) Jaggedpine, Reinforced, Rawhide, Sleeves, Shark, Rib, Kedge, Flayed, Panther, Hide, Yranik, Blackguard, components, possession · directions |
| event\_say · 35>38 | e.message:findi("sharktooth sleeves") → player:GetFactionValue(NPC) \>= 0 | [L39 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L39) Rainkeeper, However, Residents, Pine, Karana, corruption, blessedly, presence, reaching, stranger |
| event\_say · 35>40 | e.message:findi("sharktooth sleeves") → otherwise | [L41 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L41) However, Rainkeeper's, Until, emotionless, corruption, abandoned, continues, receptive · request · variable |
| event\_say · 43>44 | e.message:findi("more must i do") → player:GetFactionValue(NPC) \>= 750 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L45) Kedge, Discarded, Shark, Teeth, Phinagel, Jaggedpine, accomplishments', armature's, attempting, reinforced, corrupted · request, directions |
| event\_say · 43>46 | e.message:findi("more must i do") → player:GetFactionValue(NPC) \>= 0 | [L47 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L47) Rainkeeper, However, Residents, Pine, Karana, corruption, blessedly, presence, reaching, stranger |
| event\_say · 43>48 | e.message:findi("more must i do") → otherwise | [L49 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L49) However, Rainkeeper's, Until, emotionless, corruption, abandoned, continues, receptive · request · variable |
| event\_say · 51>52 | e.message:findi("mithril fern boots") → player:GetFactionValue(NPC) \>= 750 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L53) Cheyloh, Shadowjade, Fern, Seeds, Leaves, Jaggedpine, Panther, Hide, Fitorrin, Bladespur, Qeynos, Odus, Erudin, Toxxulia · request, directions, standing |
| event\_say · 51>54 | e.message:findi("mithril fern boots") → player:GetFactionValue(NPC) \>= 0 | [L55 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L55) Rainkeeper, However, Residents, Pine, Karana, corruption, blessedly, presence, reaching, stranger |
| event\_say · 51>56 | e.message:findi("mithril fern boots") → otherwise | [L57 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L57) However, Rainkeeper's, Until, emotionless, corruption, abandoned, continues, receptive · request · variable |
| event\_say · 59>60 | e.message:findi("bracer") → player:GetFactionValue(NPC) \>= 750 | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L61) \[Braids of Pine\] · Cheyloh, Black, Rawhide, Bracer, Braids, Pine, Jaggedpine, Treefolk, Ryleen, Bladespur, South, Karana, Norrath, Seek · directions, trade |
| event\_say · 59>62 | e.message:findi("bracer") → player:GetFactionValue(NPC) \>= 0 | [L63 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L63) Rainkeeper, However, Residents, Pine, Karana, corruption, blessedly, presence, reaching, stranger |
| event\_say · 59>64 | e.message:findi("bracer") → otherwise | [L65 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L65) However, Rainkeeper's, Until, emotionless, corruption, abandoned, continues, receptive · request · variable |
| event\_say · 67>68 | e.message:findi("braids of pine") → player:GetFactionValue(NPC) \>= 750 | [L69 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L69) Shadowjade, Moss, Jaggedpine, Needles, Potameid, Braids, Wildlings, Hatchling, River, destruction, carefully, forefront, materials, tailoring · standing |
| event\_say · 67>70 | e.message:findi("braids of pine") → player:GetFactionValue(NPC) \>= 0 | [L71 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L71) Rainkeeper, However, Residents, Pine, Karana, corruption, blessedly, presence, reaching, stranger |
| event\_say · 67>72 | e.message:findi("braids of pine") → otherwise | [L73 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L73) However, Rainkeeper's, Until, emotionless, corruption, abandoned, continues, receptive · request · variable |
| event\_say · 75>76 | e.message:findi("forest woven gloves") → player:GetFactionValue(NPC) \>= 750 | [L77 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L77) \[Blackened Mithril Netting\] · Forest, Woven, Gloves, Blackened, Mithril, Netted, Tattered, Panther, Hide, Theoris, Bladespur, Glade, South, Karana · request, directions |
| event\_say · 75>78 | e.message:findi("forest woven gloves") → player:GetFactionValue(NPC) \>= 0 | [L79 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L79) Rainkeeper, However, Residents, Pine, Karana, corruption, blessedly, presence, reaching, stranger |
| event\_say · 75>80 | e.message:findi("forest woven gloves") → otherwise | [L81 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L81) However, Rainkeeper's, Until, emotionless, corruption, abandoned, continues, receptive · request · variable |
| event\_say · 83>84 | e.message:findi("blackened mithril netting") → player:GetFactionValue(NPC) \>= 750 | [L85 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L85) Qeynos, Blackened, Mithril, Solusek's, Eye, Antonica, Netted, Gloves, Shadowjade, Moss, Fern, Leaves, Jaggedpine, successfully · request, directions |
| event\_say · 83>86 | e.message:findi("blackened mithril netting") → player:GetFactionValue(NPC) \>= 0 | [L87 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L87) Rainkeeper, However, Residents, Pine, Karana, corruption, blessedly, presence, reaching, stranger |
| event\_say · 83>88 | e.message:findi("blackened mithril netting") → otherwise | [L89 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L89) However, Rainkeeper's, Until, emotionless, corruption, abandoned, continues, receptive · request · variable |
| event\_trade · 97 | player:GetFactionValue(NPC) \>= 750 and Jaggedpine Sap #8766 + Dew of the Hatchling #8767 + Flawless Panther Hide #8765 | [L98 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L98) Jaggedpine, Accepting, Lerian, Blackened, Mithril, Boots, Solusek's, Cheyloh, fingertips, nourishing, beautiful, carefully, knowledge · directions · variable • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Cured Panther Hide #8764 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 104 | player:GetFactionValue(NPC) \>= 750 and Flayed Panther Hide #8799 + Shark Rib #8797 | [L105 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L105) \[more that you must do\] · Satisfied, Lerian, Reinforced, Rawhide, Sleeves, imperfections, completing, components, cartilage, completes · variable • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Reinforced Rawhide Sleeves #8863 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 111 | player:GetFactionValue(NPC) \>= 750 and Jaggedpine Panther Hide #8879 + Shadowjade Fern Seeds #8873 + Shadowjade Fern Leaves #8878 + Shadowjade Fern Leaves #8878 | [L112 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L112) Jaggedpine, Accepting, Lerian, Blackened, Mithril, Boots, Solusek's, Cheyloh, fingertips, nourishing, beautiful, carefully, knowledge · directions · variable • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Shadowjade Hide #8881 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 118 | player:GetFactionValue(NPC) \>= 750 and Braids of Pine #8866 + Black Rawhide Bracer #8867 | [L119 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L119) Wrapping, Lerian, completely, blackened, syllables, volition, covered · variable • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Bracer of Braided Pine #8865 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 125 | player:GetFactionValue(NPC) \>= 750 and Blackened Mithril Netted Gloves #8872 + Shadowjade Moss #8792 + Shadowjade Fern Leaves #8878 | [L126 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Lerian_Wyndrunner.lua#L126) Satisfied, Lerian, Mithril, beautiful, carefully, sprinkles, stability, approval · variable • Faction Residents of Jaggedpine #1597 5 • Faction Jaggedpine Treefolk #272 2 • Faction Protectors of Pine #302 2 • Faction Guards of Qeynos #262 1 • QuestReward Forest Woven Gloves #8871 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03791

**Mammoth** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Mammoth.lua)

NPC candidates 3050

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") and Regurgitonic #12139 | Faction QRG Protected Animals #343 1 • Faction Protectors of Pine #302 1 • Faction Jaggedpine Treefolk #272 1 • Faction Karana Bandits #366 -1 • QuestReward Bayle List II #18809 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03792

**Merdan Fleetfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merdan_Fleetfoot.lua)

NPC candidates 3017

**Inputs** · hail / niera

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merdan_Fleetfoot.lua#L3) Niera, Erm, mean · question |
| event\_say · 4 | e.message:findi("niera") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merdan_Fleetfoot.lua#L5) adventuring, pretending, another, blushes, glimpse · request, directions, standing |
| event\_trade · 12 | Rose of Firiona #12774 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merdan_Fleetfoot.lua#L13) Erm, painting, wouldn't, anyways, blossom, perfect · request, gratitude • QuestReward Wood Painting #20475 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03793

**Merona Castekin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua)

NPC candidates 3023

**Inputs** · hail / brother / leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L3) \[brother\] · Surefall, Glade, Qeynos, planning, brother, finding, welcome, trip · greeting, question |
| event\_say · 4>5 | e.message:findi("brother") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L6) \[Ronn Castekin\] · Ronn, Qeynos, Sneed's, Glade, Sabertooths, Ask, Sneed, Castekin, happened, supplies, brother, several, attack · directions, standing, conflict, question |
| event\_say · 4>7 | e.message:findi("brother") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L8) Protectors, Jaggedpine, important, helpful, matters, noticed, trusted |
| event\_say · 4>9 | e.message:findi("brother") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L10) Protectors, Jaggedpine, Begone, reputation, forest, enemy, dare, face · standing, question |
| event\_say · 12 | e.message:findi("leader") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L13) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 14 | e.message:findi("poacher") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L15) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 16 | e.message:findi("mammoth") or e.message:findi("cave") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L17) information, secret, best, kept |
| event\_say · 18 | e.message:findi("druid guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L19) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 20 | e.message:findi("forge") or e.message:findi("oven") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L21) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 22 | e.message:findi("armor") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L23) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 24 | e.message:findi("qeynos") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L25) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 26 | e.message:findi("bank") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L27) Qeynos, Hold, people, among, vault |
| event\_say · 28 | e.message:findi("talym") or e.message:findi("shoontar") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L29) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 30 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L31) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 32 | e.message:findi("tunarbos") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L33) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |
| event\_trade · 40 | player:GetFactionValue(NPC) \>= 100 and Torn Parchment #18014 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Merona_Castekin.lua#L41) Tunare, Bloodsabers, appreciation, information, brother's, valuable, threat · request, trade, conflict, question • Faction Protectors of Pine #302 5 • Faction Jaggedpine Treefolk #272 1 • Faction Sabertooths of Blackburrow #306 -1 • Faction Guards of Qeynos #262 1 • QuestReward pool Band of Tunare #13184 \| Ring of Pine #13185 \| Water Flask #13006 \| Ration #13007 \| Hunting Bow #8011 \| Large Lantern #13004 \| Loaf of Bread #13015 \| Bandages #13009 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03794

**Niera Farbreeze** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Niera_Farbreeze.lua)

NPC candidates 3018

**Inputs** · tune \| humming / always there / speckled flecked dust / giving it up

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 20, xloc + 20, yloc - 20, yloc + 20 |
| event\_enter · - | — | set\_timer "hum", 30 |
| event\_timer · 12 | e.timer == "hum" | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Niera_Farbreeze.lua#L13) tickles, little, recall, softly, can't • stop\_timer "hum" |
| event\_say · 19 | e.message:findi("tune") or e.message:findi("humming") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Niera_Farbreeze.lua#L20) Ohh, sparkling, always, little, mother, speaks |
| event\_say · 21 | e.message:findi("always there") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Niera_Farbreeze.lua#L22) Aye, collected, believed, speckled, brought, flecked |
| event\_say · 23 | e.message:findi("speckled flecked dust") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Niera_Farbreeze.lua#L24) Even, reminder, balance, magical, special, giving |
| event\_say · 25 | e.message:findi("giving it up") | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Niera_Farbreeze.lua#L26) Last, discovered, everything, exploring, reminder, another · directions, question |
| event\_trade · 33 | Silver Chained Locket #20476 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Niera_Farbreeze.lua#L34) mother's, believe, eternal, amulet, powder · request, gratitude • QuestReward Platinum Speckled Powder #20456 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03795

**Poacher** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Poacher.lua)

NPC candidates 3045

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Poacher.lua#L3) Norrath, Hunting, adventurer, killing, myself, profit, surely · greeting |

## T03796

**Qomber Roblen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua)

NPC candidates 3011

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("leader") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua#L3) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua#L5) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 6 | e.message:findi("mammoth") or e.message:findi("cave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua#L7) information, secret, best, kept |
| event\_say · 8 | e.message:findi("druid guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua#L9) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 10 | e.message:findi("forge") or e.message:findi("oven") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua#L11) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 12 | e.message:findi("armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua#L13) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 14 | e.message:findi("qeynos") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua#L15) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 16 | e.message:findi("bank") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua#L17) Qeynos, Hold, people, among, vault |
| event\_say · 18 | e.message:findi("talym") or e.message:findi("shoontar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua#L19) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 20 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua#L21) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 22 | e.message:findi("tunarbos") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Qomber_Roblen.lua#L23) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |

## T03797

**Raken** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua)

NPC candidates 3008

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("leader") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua#L3) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua#L5) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 6 | e.message:findi("mammoth") or e.message:findi("cave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua#L7) information, secret, best, kept |
| event\_say · 8 | e.message:findi("druid guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua#L9) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 10 | e.message:findi("forge") or e.message:findi("oven") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua#L11) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 12 | e.message:findi("armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua#L13) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 14 | e.message:findi("qeynos") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua#L15) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 16 | e.message:findi("bank") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua#L17) Qeynos, Hold, people, among, vault |
| event\_say · 18 | e.message:findi("talym") or e.message:findi("shoontar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua#L19) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 20 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua#L21) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 22 | e.message:findi("tunarbos") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Raken.lua#L23) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |

## T03798

**Ran Walker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua)

NPC candidates 3005

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("leader") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua#L3) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua#L5) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 6 | e.message:findi("mammoth") or e.message:findi("cave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua#L7) information, secret, best, kept |
| event\_say · 8 | e.message:findi("druid guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua#L9) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 10 | e.message:findi("forge") or e.message:findi("oven") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua#L11) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 12 | e.message:findi("armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua#L13) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 14 | e.message:findi("qeynos") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua#L15) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 16 | e.message:findi("bank") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua#L17) Qeynos, Hold, people, among, vault |
| event\_say · 18 | e.message:findi("talym") or e.message:findi("shoontar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua#L19) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 20 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua#L21) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 22 | e.message:findi("tunarbos") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Ran_Walker.lua#L23) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |

## T03799

**Sallah** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua)

NPC candidates 3010

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("leader") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua#L3) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua#L5) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 6 | e.message:findi("mammoth") or e.message:findi("cave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua#L7) information, secret, best, kept |
| event\_say · 8 | e.message:findi("druid guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua#L9) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 10 | e.message:findi("forge") or e.message:findi("oven") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua#L11) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 12 | e.message:findi("armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua#L13) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 14 | e.message:findi("qeynos") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua#L15) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 16 | e.message:findi("bank") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua#L17) Qeynos, Hold, people, among, vault |
| event\_say · 18 | e.message:findi("talym") or e.message:findi("shoontar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua#L19) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 20 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua#L21) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 22 | e.message:findi("tunarbos") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sallah.lua#L23) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |

## T03800

**Salmekia Treherth** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua)

NPC candidates 3037

**Inputs** · hail / suit of clothing / glove / boot / bracer / cap / legging / sleeve / tunic / silk thread / task / bloodsabers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L4) \[suit of clothing\] · Surefall, Glade, Jaggedpine, Treefolk, Karana, Storm, Lord, Tunare, Mother, Gnolls, protection, worshipers, clothing, comfort · greeting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("suit of clothing") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L6) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic / task\] · Curing, Kit, Pine, Druid, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, construction, different, materials · question • SummonCursorItem Curing Kit #17125 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L9) \[silk thread\] · Pine, Druid, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, whiskers, combine, leather • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L12) \[silk thread\] · Pine, Druid, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, whiskered, whiskers, combine • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L15) \[silk thread\] · Pine, Druid, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, necessary, whiskers, combine, leather • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L18) \[silk thread\] · Pine, Druid, Cap, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, leather • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("legging") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L21) \[silk thread\] · Pine, Druid, Leggings, Curing, Kit, Tattered, Pant, Pattern, components, necessary, whiskered, combine, leather • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L24) \[silk thread\] · Pine, Druid, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, leather • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 2>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunic") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L27) \[silk thread\] · Pine, Druid, Tunic, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, leather • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("silk thread") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L30) Silk, spiderling, together, created, sewing, thread |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("task") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L32) \[Bloodsabers\] · Although, City, Qeynos, Karanas, Even, Jaggedpine, Treefolk, Bertoxxulous, Bloodsabers, individuals, constantly, despicable, needlessly, worshipers · directions |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bloodsabers") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L34) Bloodsabers, Qeynos, Hills, Plains, Karana, Recently, Bloodsaber, Surefall, Glade, accordingly, responsible, atrocities, attempting, discovered · request, directions |
| event\_say · 36>37 | otherwise → e.message:findi("hail") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L38) Surefall, Glade, Jaggedpine, Treefolk, Karana, Storm, Lord, Tunare, Mother, worshipers, welcome, druids, living, people · greeting · variable |
| event\_trade · 46 | Bloodsaber Defilers Head #20268 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L47) Rusty, Pine, Druid, Scimitar, Sharpened, Gnoll, Fang, Large, King, Snake, Skin, sharpening, unfamiliar, creatures · request, standing • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 2 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -2 • Faction Guards of Qeynos #262 1 • QuestReward Rusty Pine Druid Scimitar #20258 · exp 1000 |
| event\_trade · 55 | Sharp Pine Druid Scimitar #20259 + Gnoll Fang #13915 + Large King Snake Skin #19945 | [L56 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Salmekia_Treherth.lua#L56) luminescent, attaches, fashions, polishes, polish • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 1 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -1 • Faction Guards of Qeynos #262 1 • QuestReward Pine Druid Scimitar #20265 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03801

**Sequea Erthinon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua)

NPC candidates 3033

**Inputs** · leader / poacher / mammoth \| cave / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("leader") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua#L3) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 4 | e.message:findi("poacher") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua#L5) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 6 | e.message:findi("mammoth") or e.message:findi("cave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua#L7) information, secret, best, kept |
| event\_say · 8 | e.message:findi("druid guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua#L9) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 10 | e.message:findi("forge") or e.message:findi("oven") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua#L11) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 12 | e.message:findi("armor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua#L13) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 14 | e.message:findi("qeynos") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua#L15) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 16 | e.message:findi("bank") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua#L17) Qeynos, Hold, people, among, vault |
| event\_say · 18 | e.message:findi("talym") or e.message:findi("shoontar") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua#L19) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 20 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua#L21) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 22 | e.message:findi("tunarbos") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sequea_Erthinon.lua#L23) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |

## T03802

**Sivina Lutewhisper** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sivina_Lutewhisper.lua)

NPC candidates 3006

**Inputs** · hail / mail \| deliver \| Qeynos / interested / deliver \| Qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sivina_Lutewhisper.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("Qeynos") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sivina_Lutewhisper.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sivina_Lutewhisper.lua#L9) \[deliver / Qeynos\] · Qeynos, messages, deliver, needs, mail · request, directions, question |
| event\_say · 10 | e.message:findi("deliver") or e.message:findi("Qeynos") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Sivina_Lutewhisper.lua#L11) Tralyn, Marsinger, Qeynos, compensate, troubles, letter, guild, bard · request, directions • SummonCursorItem A Bardic Letter (Qeynos) #18154 |

## T03803

**Talym Shoontar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Talym_Shoontar.lua)

NPC candidates 3047

**Inputs** · hail / hager

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Talym_Shoontar.lua#L3) Antonica, Surefall, Glade, Hager, Sureshot, friend, happen, alive, visit · directions, greeting, question |
| event\_say · 4 | e.message:findi("hager") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Talym_Shoontar.lua#L5) Hager, Sureshot, Protectors, Pine, Surefall, Glade, protect, charge, ranger, thinks, wrong |

## T03804

**Te-Anara** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua)

NPC candidates 3049

**Inputs** · hail / jaggedpine / great bear / wrong with mammoth / special potion / ralem / antonius / leader / poacher / druid guild / forge \| oven / armor / qeynos / bank / talym \| shoontar / chanda \| baobob \| miller / tunarbos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L3) \[laws of the Jaggedpine\] · Surefall, Glade, While, Jaggedpine, welcome, friend, soothe, abide, ease · greeting |
| event\_say · 4 | e.message:findi("jaggedpine") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L5) \[the great bear\] · campfires, bellyful, wildlife, foliage, litter |
| event\_say · 6 | e.message:findi("great bear") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L7) \[wrong with Mammoth\] · Mammoth, Tunare, Surefall, Glade, Corun, currently, presence, reported, blessed, century |
| event\_say · 8 | e.message:findi("wrong with mammoth") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L9) \[fetch a special potion\] · Mammoth, believe, require, special, eating, lodged · request |
| event\_say · 10>11 | e.message:findi("special potion") → player:GetFactionValue(NPC) \>= 50 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L12) Anon, Faydwer, Kimble, Nogflop, Mammoth, continent, nitrates, whatever, ak'anon, special · request, directions • SummonCursorItem Flask of Nitrates #13945 |
| event\_say · 10>14 | e.message:findi("special potion") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L15) Jaggedpine, Treefolk, appreciate, important, allowing, matters, handle · gratitude, standing |
| event\_say · 10>16 | e.message:findi("special potion") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L17) Jaggedpine, Treefolk, Begone, residents, measures, drastic, forced, forest · standing |
| event\_say · 19 | e.message:findi("ralem") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L20) Ralem, Christoff, Jaggedpine, Antonius, Bayle, Field, Marshall, combatant, ferocious, exterior, tactical, warriors |
| event\_say · 21 | e.message:findi("antonius") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L22) \[Ralem Christoff\] · Antonius, Bayle, Qeynos, Ralem, Christoff, Field, Marshall, division, elements, provide, patrol, serves |
| event\_say · 23 | e.message:findi("leader") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L24) Surefall, Glade, Tunare, Anara, Jaggedpine, Treefolk, Otherwise, Hager, Sureshot, Protectors, Pine, guidance, suggest, single · directions |
| event\_say · 25 | e.message:findi("poacher") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L26) Poachers, Protectors, Pine, plaguing, masters, fight, best, join · directions |
| event\_say · 27 | e.message:findi("druid guild") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L28) Jaggedpine, Treefolk, masters, druids, within, found, local |
| event\_say · 29 | e.message:findi("forge") or e.message:findi("oven") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L30) Surefall, Glade, Qeynos, nothing, venture |
| event\_say · 31 | e.message:findi("armor") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L32) Oftentimes, Other, Qeynos, traveling, merchant, houses, nearby, travel · directions |
| event\_say · 33 | e.message:findi("qeynos") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L34) Qeynos, Surefall, Glade, Guard, alongside, outside, rangers, walking, arises |
| event\_say · 35 | e.message:findi("bank") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L36) Qeynos, Hold, people, among, vault |
| event\_say · 37 | e.message:findi("talym") or e.message:findi("shoontar") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L38) Talym, Shoontar, Hager, Sureshot, infamous, poacher, bounty, placed, wanted |
| event\_say · 39 | e.message:findi("chanda") or e.message:findi("baobob") or e.message:findi("miller") | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L40) Miller, slaughter, continue, poachers, wildlife, nothing |
| event\_say · 41 | e.message:findi("tunarbos") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L42) Long, Combine, Era, Norrath, Erud's, Crossing, Veeshan, Whatever, Tunarbos, Lost, Tunare, centuries, scattered, shattered |
| event\_trade · 49 | A tattered note #18713 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L50) Jaggedpine, Gerael, Woodone, Treefolk, Norrath, enlightenment, represent, actions, forests, amidst · directions • Faction Jaggedpine Treefolk #272 100 • Faction Protectors of Pine #302 25 • Faction QRG Protected Animals #343 15 • Faction Unkempt Druids #324 -25 • Faction Guards of Qeynos #262 15 • QuestReward Dried Grass Tunic\* #13510 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 57 | Bayle List II #18809 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L58) Antonius, Bayle, Qeynos, Surefall, Glade, receives, rewards, service, belong, future • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 2 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -2 • Faction Guards of Qeynos #262 1 • QuestReward Spell: Invigor #15222 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 65 | A Sealed Letter #18807 | [L66 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L66) Aye, Qeynos, lumberyard, messenger, limited, number, supply • Faction Jaggedpine Treefolk #272 30 • Faction Protectors of Pine #302 7 • Faction QRG Protected Animals #343 4 • Faction Unkempt Druids #324 -7 • Faction Guards of Qeynos #262 4 • QuestReward none · XP 5000 · coin 0c math.random(10)s math.random(5)g 0p |
| event\_trade · 74 | A Sealed Letter #18806 | [L75 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Te-Anara.lua#L75) Qeynos, Antonius, Bayle, Begone, friendship, messenger, neighbors, dreadful, nothing · standing • Faction Jaggedpine Treefolk #272 -30 • Faction Protectors of Pine #302 -7 • Faction QRG Protected Animals #343 -4 • Faction Unkempt Druids #324 7 • Faction Guards of Qeynos #262 -4 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03805

**Vesteri Nomanoi** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Vesteri_Nomanoi.lua)

NPC candidates 3038

**Inputs** · hail / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Vesteri_Nomanoi.lua#L3) \[favor\] · Vesteri, Namanoi, Jaggedpine, Treefolk, training, provide, allies, favor, small · greeting · variable |
| event\_say · 4>5 | e.message:findi("favor") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Vesteri_Nomanoi.lua#L6) Qeynos, Nesiff, Talaherd, South, Tunare, Anara, woodcarver, anything, schedule, surprise, te'anara · request, directions • SummonCursorItem Claim Check #18012 |
| event\_say · 4>8 | e.message:findi("favor") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Vesteri_Nomanoi.lua#L9) Jaggedpine, Treefolk, appreciate, important, allowing, matters, handle · gratitude, standing |
| event\_say · 4>10 | e.message:findi("favor") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Vesteri_Nomanoi.lua#L11) Jaggedpine, Treefolk, Begone, residents, measures, drastic, forced, forest · standing |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 100 and Wooden Statue #13864 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qrg/Vesteri_Nomanoi.lua#L20) Anara, te'anara, reward · request, gratitude • Faction Jaggedpine Treefolk #272 5 • Faction Protectors of Pine #302 1 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -1 • Faction Guards of Qeynos #262 1 • QuestReward none · XP 250 · coin math.random(10)c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

