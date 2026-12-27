# Plane of Tranquility · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A dense](#t03303) · [Adler Fuirstel](#t03304) · [Adroha Jezith](#t03305) · [Aelisian Taliz](#t03306) · [Aliia Tal Almad](#t03307) · [Apprentice Daultier](#t03308) · [Apprentice Fih-Ylia](#t03309) · [Bor Wharhammer](#t03310) · [Cayrin Smirten](#t03311) · [Domri Gemstriker](#t03312) · [Drogguk Gearlifter](#t03313) · [Dubbel Strohbarrel](#t03314) · [Elder Clinka](#t03315) · [Elder Fuirstel](#t03316) · [Elder Gelok](#t03317) · [Elder Jal-Amra](#t03318) · [Elder Poxbourne](#t03319) · [Elder Tal Almad](#t03320) · [Fahlia Shadyglade](#t03321) · [Gregory Maligus](#t03322) · [Hannis Silvertip](#t03323) · [Hrelic Reista](#t03324) · [Illian Rellasp](#t03325) · [Iramai Sacredsoul](#t03326) · [Jasila Maqul](#t03327) · [Jasir Amisan](#t03328) · [Jimlok Keylifter](#t03329) · [Jimmik Greenstone](#t03330) · [Kalin Reddin](#t03331) · [Malakar Ay-Ayat](#t03332) · [Miak the Searedsoul](#t03333) · [Palin Firefly](#t03334) · [Parija Kalamir](#t03335) · [Paurnil Goldenleaves](#t03336) · [player](#t03352) · [Rugresch Tragguk](#t03337) · [Rugurt Grubdigger](#t03338) · [Saluk Tramuj](#t03339) · [Samusk Hariij](#t03340) · [Sarhya the Dawnbreeze](#t03341) · [Sariliz Grizka](#t03342) · [Soulbinder Derith](#t03343) · [Taisika Cloudfire](#t03344) · [Trila Cabbageroll](#t03345) · [Tylis Newleaf](#t03346) · [Urgla Fishbrains](#t03347) · [Weavereader Aewen](#t03348) · [Weavereader Dox-Atyr](#t03349) · [Weavereader Ralmajir](#t03350) · [Zurmsa Grulm](#t03351)

## T03303

**A dense** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/A_dense.lua)

NPC candidates 203000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 45, xloc + 45, yloc - 45, yloc + 45, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/A_dense.lua#L9) reverberates, meditative, throughout, envelopes, building |
| event\_enter · - | — | depop\_with\_timer |

## T03304

**Adler Fuirstel** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adler_Fuirstel.lua)

NPC candidates 203394

**Inputs** · hail / plane of disease / ward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>6 | e.message:findi("hail") → not qglobals.fuirstel or qglobals.fuirstel == "1" | [L7 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adler_Fuirstel.lua#L7) Adler, Fuirstel, Milyk, Qeynos, Bloodsabers, Upon, Plane, Disease, enlightenment, pestilence, arriving, welcomed, brother · conflict, question |
| event\_say · 4>9 | e.message:findi("hail") → qglobals.fuirstel == "2" | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adler_Fuirstel.lua#L10) Adler, Fuirstel, surrounds, sickness, brother, hurry, tells |
| event\_say · 4>12 | e.message:findi("hail") → qglobals.fuirstel == "3" | [L13 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adler_Fuirstel.lua#L13) Adler, Fuirstel, Bertoxxulous, Grummus, Lord, Pestilience, knowledge, retrieved, affected, brothers, brother · directions, question |
| event\_say · 4>15 | e.message:findi("hail") → qglobals.fuirstel == "4" or qglobals.fuirstel == "5" | [L16 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adler_Fuirstel.lua#L16) Adler, Fuirstel, Lord, Pestilience, concentrating, abundantly, followers, forgotten, brother · gratitude |
| event\_say · 19 | e.message:findi("plane of disease") | [L20 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adler_Fuirstel.lua#L20) Adler, Fuirstel, Bertoxxulous, Milyk, pestilence, tapestries, condition, finished, infected |
| event\_say · 22 | e.message:findi("ward") | [L23 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adler_Fuirstel.lua#L23) Adler, Fuirstel, Bertoxxulous, Milyk's, advancing, entrance, carried, created, protect · request, directions • [L27 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adler_Fuirstel.lua#L27) character, received, flag |
| event\_say · 22>24 | e.message:findi("ward") → not qglobals.fuirstel | set\_global "fuirstel", "1", 5, "F" |

## T03305

**Adroha Jezith** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adroha_Jezith.lua)

NPC candidates 203366

**Inputs** · hail / portal / coma / poverty and ruin / jeweled dagger / Plane of Tranquility / tortured by nightmares

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>7 | thelinFlag \<= 2 → e.message:findi("hail") | [L8 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adroha_Jezith.lua#L8) Adroha, Thelin's, Poor, Thelin, Nightmare, suffering, features, forehead, traveler, concern · request, greeting, standing |
| event\_say · 5>9 | thelinFlag \<= 2 → e.message:findi("portal") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adroha_Jezith.lua#L10) Terris, Thule, However, Thelin, terris-thule, deteriorate, understand, connected, interfere |
| event\_say · 5>11 | thelinFlag \<= 2 → e.message:findi("coma") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adroha_Jezith.lua#L12) \[poverty and ruin\] · Thelin, Norrath, Cazic, Thule, Zebuxoruk, Pouring, cazic-thule, information, belongings, malevolent, translated |
| event\_say · 5>13 | thelinFlag \<= 2 → e.message:findi("poverty and ruin") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adroha_Jezith.lua#L14) \[jeweled dagger\] · Aye, Eastern, Freeport, None, Several, Thelin, quivering, scratched, travelers, backpack, business |
| event\_say · 5>15 | thelinFlag \<= 2 → e.message:findi("jeweled dagger") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adroha_Jezith.lua#L16) \[Plane of Tranquility\] · Thelin, Later, Zebuxoruk's, Zebuxoruk, Suddenly, Plane, Tranquility, interference, beautifully, incantation, approached, recognized · trade |
| event\_say · 5>17 | thelinFlag \<= 2 → e.message:findi("Plane of Tranquility") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adroha_Jezith.lua#L18) \[tortured by nightmares\] · Thelin, Plane, Nightmares, Faceless, Terris, Thule, Spent, Drifting, However, subconscious, terris-thule, critically, demi-plane, followers · standing |
| event\_say · 5>19 | thelinFlag \<= 2 → e.message:findi("tortured by nightmares") | [L20 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adroha_Jezith.lua#L20) Adroha, Jezith, Terris, Thule, Since, Sometimes, Try, terris-thule', terris-thule, exceedingly, everything, projection · directions • [L24 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adroha_Jezith.lua#L24) character, received, flag |
| event\_say · 5>19>21 | thelinFlag \<= 2 → e.message:findi("tortured by nightmares") → thelinFlag == 0 | set\_global "thelin", "1", 5, "F" |
| event\_say · 26>27 | otherwise → e.message:findi("hail") | [L28 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Adroha_Jezith.lua#L28) Adroha, Jezith, Thelin, wonderful, starting, recover, bother, slowly · request |

## T03306

**Aelisian Taliz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Aelisian_Taliz.lua)

NPC candidates 203417

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Aelisian_Taliz.lua#L3) accommodate, requirement, traveler, leisure, possess · greeting |

## T03307

**Aliia Tal Almad** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Aliia_Tal_Almad.lua)

NPC candidates 203424

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Aliia_Tal_Almad.lua#L8) Norrath's, Aaah, adventurers, collective, discussing, eternally, important · directions, greeting, question • DoAnim 49 |

## T03308

**Apprentice Daultier** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Apprentice_Daultier.lua)

NPC candidates 203402

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Apprentice_Daultier.lua#L8) whispers, disturb, elders, return, lobby · request • DoAnim 64 |

## T03309

**Apprentice Fih-Ylia** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Apprentice_Fih-Ylia.lua)

NPC candidates 203371

**Inputs** · hail / when I'm done / purpose / knowledge / balance / path

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Apprentice_Fih-Ylia.lua#L3) \[when I'm done\] · available, finishing, assist, return, done · request, question |
| event\_say · 4 | e.message:findi("when I'm done") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Apprentice_Fih-Ylia.lua#L5) \[purpose\] · purpose, assist, won't · question |
| event\_say · 6 | e.message:findi("purpose") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Apprentice_Fih-Ylia.lua#L7) \[knowledge\] · discovering, established, boundaries, themselves, knowledge · request |
| event\_say · 8 | e.message:findi("knowledge") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Apprentice_Fih-Ylia.lua#L9) \[balance\] · Most, culmination, information, researching, everyone's, knowledge · directions |
| event\_say · 10 | e.message:findi("balance") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Apprentice_Fih-Ylia.lua#L11) \[path\] · Zebuxoruk, deification, information, knowledge, restoring, balance |
| event\_say · 12 | e.message:findi("path") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Apprentice_Fih-Ylia.lua#L13) Assisting, performing, treasonous, performed, follower, amazing · directions, gratitude, standing |

## T03310

**Bor Wharhammer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Bor_Wharhammer.lua)

NPC candidates 203430

**Inputs** · hail / emblem / chain / silk / leather / plate / swatch

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | DoAnim 49 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Bor_Wharhammer.lua#L7) Greetin's, Isn't, New, Tanaan, o'tranquility, craftspeople, masterpieces, breastplate, departure · question · variable |
| event\_say · 8>9 | e.message:findi("emblem") → player.Level \< 55 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Bor_Wharhammer.lua#L10) inexperienced, knowledge, mighty, planes, o'the · directions · variable |
| event\_say · 8>11 | e.message:findi("emblem") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Bor_Wharhammer.lua#L12) 500, Planes, anywhere, craftin', o'planar, platinum, t'create · request, trade |
| event\_say · 14 | e.message:findi("chain") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Bor_Wharhammer.lua#L15) Ahhhhh, Chain, Tanaan, Ethereal, construction, craftsperson, constructed, t'construct, o'ethereal · directions · variable |
| event\_say · 16 | e.message:findi("silk") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Bor_Wharhammer.lua#L17) Har, Tanaan, Craft, o'protection, embroidery, properties, miniscule, provides |
| event\_say · 18 | e.message:findi("leather") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Bor_Wharhammer.lua#L19) Leather, Tanaan, problematic, embroidery, protection, craftsman, materials · question |
| event\_say · 20 | e.message:findi("plate") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Bor_Wharhammer.lua#L21) Ahhhhh, Tanaan, Ethereal, construction, craftsperson, cumbersome, o'ethereal, construct · directions · variable |
| event\_say · 22 | e.message:findi("swatch") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Bor_Wharhammer.lua#L23) Tanaan, celestial, t'combine, essences, o'ether, skilled · directions |
| event\_trade · 30>31 | player.Level \> 54 and platinum 500 → (player.Class \>= 1 and player.Class \<= 5) or (player.Class \>= 8 and player.Class \<= 10) | SummonCursorItem Mystical Furnace of Ro #17184 |
| event\_trade · 30>33 | player.Level \> 54 and platinum 500 → otherwise | SummonCursorItem Druzzil's Mystical Sewing Kit #17185 |
| event\_trade · 30>37 | player.Level \> 54 and platinum 500 → player.Class == 1 | SummonCursorItem Warrior Emblem #16267 |
| event\_trade · 30>39 | player.Level \> 54 and platinum 500 → player.Class == 2 | SummonCursorItem Cleric Emblem #16271 |
| event\_trade · 30>41 | player.Level \> 54 and platinum 500 → player.Class == 3 | SummonCursorItem Paladin Emblem #16269 |
| event\_trade · 30>43 | player.Level \> 54 and platinum 500 → player.Class == 4 | SummonCursorItem Ranger Emblem #16272 |
| event\_trade · 30>45 | player.Level \> 54 and platinum 500 → player.Class == 5 | SummonCursorItem Shadowknight Emblem #16270 |
| event\_trade · 30>47 | player.Level \> 54 and platinum 500 → player.Class == 6 | SummonCursorItem Druid Emblem #16276 |
| event\_trade · 30>49 | player.Level \> 54 and platinum 500 → player.Class == 7 | SummonCursorItem Monk Emblem #16275 |
| event\_trade · 30>51 | player.Level \> 54 and platinum 500 → player.Class == 8 | SummonCursorItem Bard Emblem #16268 |
| event\_trade · 30>53 | player.Level \> 54 and platinum 500 → player.Class == 9 | SummonCursorItem Rogue Emblem #16273 |
| event\_trade · 30>55 | player.Level \> 54 and platinum 500 → player.Class == 10 | SummonCursorItem Shaman Emblem #16274 |
| event\_trade · 30>57 | player.Level \> 54 and platinum 500 → player.Class == 11 | SummonCursorItem Necromancer Emblem #16278 |
| event\_trade · 30>59 | player.Level \> 54 and platinum 500 → player.Class == 12 | SummonCursorItem Wizard Emblem #16279 |
| event\_trade · 30>61 | player.Level \> 54 and platinum 500 → player.Class == 13 | SummonCursorItem Magician Emblem #16280 |
| event\_trade · 30>63 | player.Level \> 54 and platinum 500 → player.Class == 14 | SummonCursorItem Enchanter Emblem #16281 |
| event\_trade · 30>65 | player.Level \> 54 and platinum 500 → player.Class == 15 | SummonCursorItem Beastlord Emblem #16277 |
| event\_trade · 30 | player.Level \> 54 and platinum 500 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Bor_Wharhammer.lua#L68) Wonderful, Myrist, protection, understand, energies, library, magical · trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_trade · 71 | player.Level \< 55 | [L72 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Bor_Wharhammer.lua#L72) inexperienced, knowledge, mighty, planes, o'the · directions · variable |

## T03311

**Cayrin Smirten** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Cayrin_Smirten.lua)

NPC candidates 203391

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "inifish", math.random(32000) |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Cayrin_Smirten.lua#L8) Aye, concentrate, fishing, trying, mind · question |
| event\_timer · 13 | e.timer == "inifish" | stop\_timer "inifish" • set\_timer "fish", 32000 • DoAnim 5 |
| event\_timer · 17 | e.timer == "fish" | DoAnim 5 |

## T03312

**Domri Gemstriker** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Domri_Gemstriker.lua)

NPC candidates 203414

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Domri_Gemstriker.lua#L8) Elders, Aaaah, Unfortunately, Tis, Dormi, Gemstriker, enlightenment, self-learning, t'tranquility, t'continue, themselves · directions, greeting, standing, question • DoAnim 29 |

## T03313

**Drogguk Gearlifter** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Drogguk_Gearlifter.lua)

NPC candidates 203398

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Drogguk_Gearlifter.lua#L3) Hullo, Drogguk, Always, brushing, contiues, windmill, between, working |

## T03314

**Dubbel Strohbarrel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Dubbel_Strohbarrel.lua)

NPC candidates 203425

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Dubbel_Strohbarrel.lua#L3) Gah, Dun, Off, inventory, shamblin', somethin', sneekin', buggin' · question |

## T03315

**Elder Clinka** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Clinka.lua)

NPC candidates 203405

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | The Talisman Schematic #28291 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Clinka.lua#L5) pleasure, elders, moment, heard, deal · request • [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Clinka.lua#L6) concentrated, elemental, indicates, parchment, schematic • [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Clinka.lua#L7) Place, elemental, returning, translate, continue, creature · request • QuestReward Small Lined Case #17279 |
| event\_trade · 9 | Sealed Lined Case #28297 | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Clinka.lua#L10) appropriate, carefully, elemental, fingers, glowing · standing • [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Clinka.lua#L11) Binden, Concerrentia, Its, describes, elemental, schematic, document, entirely · directions • [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Clinka.lua#L12) Move, Balance, enlightenment, dangerous, forward, journey, become · directions • QuestReward The Binden Concerrentia #28296 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03316

**Elder Fuirstel** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Fuirstel.lua)

NPC candidates 203375

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>6 | e.message:findi("hail") → not qglobals.fuirstel or qglobals.fuirstel == "1" | [L7 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Fuirstel.lua#L7) Elder, Fuirstel, surrounds, tainted, breath, groans, agony |
| event\_say · 4>9 | e.message:findi("hail") → qglobals.fuirstel == "2" or qglobals.fuirstel == "3" | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Fuirstel.lua#L10) Elder, Fuirstel, However, Bertoxxulous, immediately, improvement, throughout, condition, envelopes · gratitude, conflict • [L14 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Fuirstel.lua#L14) character, received, flag |
| event\_say · 4>9>11 | e.message:findi("hail") → qglobals.fuirstel == "2" or qglobals.fuirstel == "3" → qglobals.fuirstel == "2" | set\_global "fuirstel", "3", 5, "F" |
| event\_say · 4>16 | e.message:findi("hail") → qglobals.fuirstel == "4" or qglobals.fuirstel == "5" | [L17 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Fuirstel.lua#L17) Elder, Fuirstel, Bertoxxulous, following, influence, renounced, suffering, learning · gratitude, greeting • [L21 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Fuirstel.lua#L21) character, received, flag |
| event\_say · 4>16>18 | e.message:findi("hail") → qglobals.fuirstel == "4" or qglobals.fuirstel == "5" → qglobals.fuirstel == "4" | set\_global "fuirstel", "5", 5, "F" |

## T03317

**Elder Gelok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Gelok.lua)

NPC candidates 203399

**Inputs** · hail / serious mission / plane of innovation / new parts / badly wounded / supplies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Gelok.lua#L15) \[serious mission\] · Drogguk, While, coordination, assistant, intending, inferior, strength · greeting |
| event\_say · 16 | e.message:findi("serious mission") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Gelok.lua#L17) \[Plane of Innovation\] · Plane, Innovation, transcentrifugal, supercharges, converting, dream-land, windmill's |
| event\_say · 18 | e.message:findi("plane of innovation") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Gelok.lua#L19) \[new parts\] · Alas, Drogguk's, Pity, assistance, constantly, ultimately, currently, mechanics · directions |
| event\_say · 20 | e.message:findi("new parts") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Gelok.lua#L21) \[badly wounded\] · Drogguk, jeopardy, acquire, alarmed, amazing, imagine · request, directions |
| event\_say · 22 | e.message:findi("badly wounded") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Gelok.lua#L23) \[supplies\] · Aye, Frightful, Drogguk, adventurous, maintain, research, speaking, spouting · request, question |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Gelok.lua#L25) Size, 12, Silicorrosive, Grease, Micro-ceramic, You'll, Plane, Innovation, transcentrifugal, tri-platinum, transported, mini-gyro, sprockets · directions, trade, question |
| event\_trade · 37 | firstitem \> 0 | [L39 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Gelok.lua#L39) shields, working, hidden, tosses, within • DoRandomGem DoRandomGem e • QuestReward none · XP 300000 · coin 0c 0s 0g 0p |
| event\_trade · 46 | seconditem \> 0 | [L48 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Gelok.lua#L48) Aaaah, Silicorrosive, attracts, bogging, inhales, deeply, grease • DoRandomGem DoRandomGem e • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 55 | thirditem \> 0 | [L57 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Gelok.lua#L57) Feel, stockpile, examines, function, windmill, anyone · request, directions • DoRandomGem DoRandomGem e • QuestReward none · XP 300000 · coin 0c 0s 0g 0p |
| event\_trade · 64 | forthitem \> 0 | [L66 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Gelok.lua#L66) Excellent, gratitude, placing, reaches, surface, shakes · directions • DoRandomGem DoRandomGem e • QuestReward none · XP 300000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03318

**Elder Jal-Amra** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Jal-Amra.lua)

NPC candidates 203401

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Jal-Amra.lua#L3) maintaining, meditative, disturbed, venturing, involved · request, directions, greeting |

## T03319

**Elder Poxbourne** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Poxbourne.lua)

NPC candidates 203374

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → thelinFlag \>= 3 | [L7 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Poxbourne.lua#L7) Thelin, appreciate, apologize, recovery, bravery, forever · gratitude, greeting • [L11 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Poxbourne.lua#L11) character, receive, flag |
| event\_say · 5>6>8 | e.message:findi("hail") → thelinFlag \>= 3 → thelinFlag == 3 | set\_global "thelin", "4", 5, "F" |
| event\_say · 5>12 | e.message:findi("hail") → otherwise | [L13 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Poxbourne.lua#L13) \[coma\] · Adroha, Thelin, Ever, recovering, response, getting, injury, gives • [L14 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Poxbourne.lua#L14) Thelin, violently, tosses, floor, turns |

## T03320

**Elder Tal Almad** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Tal_Almad.lua)

NPC candidates 203418

**Inputs** · hail / new to this place / meet with someone

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Tal_Almad.lua#L3) traveler, someone, welcome, place, meet · greeting, question |
| event\_say · 4 | e.message:findi("new to this place") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Tal_Almad.lua#L5) Elders, Tampering, dangerous, different, existence, anything, location |
| event\_say · 6 | e.message:findi("meet with someone") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Tal_Almad.lua#L7) assistance, continue, seek, work · directions |
| event\_trade · 14 | Locked Tome of Dark Power #28741 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Elder_Tal_Almad.lua#L15) interesting, carefully, instantly, surprised, surrounds · directions, warning, question • QuestReward Unlocked Tome of Dark Power #28742 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03321

**Fahlia Shadyglade** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua)

NPC candidates 203372

**Inputs** · hail / condition / black cube / plane of torment / will go

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L1 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L1) Fahlia, Shadyglade, Tylis, experienced, passionate, condition, traveling, business |
| event\_say · 6>7 | e.message:findi("hail") → qglobals.tylis and qglobals.tylis == "2" | [L8 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L8) Fahlia, Shadyglade, Tylis, Saryrn's, wonderful, recover, bother, grasp, happy · request |
| event\_say · 6>9 | e.message:findi("hail") → otherwise | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L10) Fahlia, Shadyglade, Tylis, condition, travelers, improve, attend, excuse · greeting |
| event\_say · 13>15 | e.message:findi("condition") → (qglobals.thelin and qglobals.thelin == "4") and (not qglobals.fuirstel or qglobals.fuirstel ~= "5") | [L16 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L16) Fahlia, Shadyglade, Thelin's, Saryrn, Tylis, Adler, Fuirstel, Thelin, passionate, understand, recovered, powerful, brother |
| event\_say · 13>17 | e.message:findi("condition") → qglobals.thelin and qglobals.thelin == "4" and qglobals.fuirstel and qglobals.fuirstel == "5" | [L18 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L18) \[black cube\] · Fahlia, Shadyglade, Tylis, reflecting, successful, different, purchased, floating |
| event\_say · 13>19 | e.message:findi("condition") → otherwise | [L20 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L20) variable |
| event\_say · 23>25 | e.message:findi("black cube") → qglobals.thelin and qglobals.thelin == "4" and qglobals.fuirstel and qglobals.fuirstel == "5" | [L26 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L26) \[Plane of Torment\] · Fahlia, Shadyglade, Gazing, Tylis, Other, Plane, Torment, sensation, thinking, whatever, believe, related |
| event\_say · 23>27 | e.message:findi("black cube") → otherwise | [L28 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L28) variable |
| event\_say · 31>33 | e.message:findi("plane of torment") → qglobals.thelin and qglobals.thelin == "4" and qglobals.fuirstel and qglobals.fuirstel == "5" | [L34 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L34) Fahlia, Shadyglade, Saryrn, Mistress, Torment, Quellious, Plane, Tylis, circumstances, conscience, originally, afflicted, protected · directions, standing |
| event\_say · 31>35 | e.message:findi("plane of torment") → otherwise | [L36 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L36) variable |
| event\_say · 39>41 | e.message:findi("will go") → qglobals.thelin and qglobals.thelin == "4" and qglobals.fuirstel and qglobals.fuirstel == "5" | [L42 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L42) Fahlia, Shadyglade, Wonderful, Tylis, Maareq, instrumental, mentioned, suffering, outsider, release · directions, standing • [L46 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L46) character, received, flag |
| event\_say · 39>41>43 | e.message:findi("will go") → qglobals.thelin and qglobals.thelin == "4" and qglobals.fuirstel and qglobals.fuirstel == "5" → not qglobals.tylis | set\_global "tylis", "1", 5, "F" |
| event\_say · 39>47 | e.message:findi("will go") → otherwise | [L48 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Fahlia_Shadyglade.lua#L48) variable |

## T03322

**Gregory Maligus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Gregory_Maligus.lua)

NPC candidates 203421

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Gregory_Maligus.lua#L8) Elders, adventurers, tranquility, provisions, dangerous, rendering · directions, greeting • DoAnim 48 |

## T03323

**Hannis Silvertip** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Hannis_Silvertip.lua)

NPC candidates 203412

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Hannis_Silvertip.lua#L3) Zurmsa, Trila, There's, appreciate, interest, stepping, traveler, tromping · gratitude, question |

## T03324

**Hrelic Reista** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Hrelic_Reista.lua)

NPC candidates 203364

**Inputs** · hail / thunder

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Hrelic_Reista.lua#L3) \[thunder\] · understand, lightning, interest, tranquil, chaotic · greeting, question |
| event\_say · 4 | e.message:findi("thunder") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Hrelic_Reista.lua#L5) Knowledge, Draught, Thunder, Torden, destructive, translating, lightning, research, ancient · request |
| event\_trade · 12 | Spell: Draught of Thunder #28445 + Lightning Sphere #9430 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Hrelic_Reista.lua#L13) Hrelic, Use, dissolves, lightning, parchment, syllables, ethereal · variable • QuestReward Spell: Draught of Lightning #1119 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03325

**Illian Rellasp** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Illian_Rellasp.lua)

NPC candidates 203365

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Illian_Rellasp.lua#L3) \[Inte Akera\] · Erudin, Quellious, Norrath, Every, Deepwater, Knight, Inte, Akera, Knights, transcendence, tranquility, unfortunate, achieved, faithful · greeting, question · variable |

## T03326

**Iramai Sacredsoul** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Iramai_Sacredsoul.lua)

NPC candidates 203432

**Inputs** · hail / phanti / suspicions / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Iramai_Sacredsoul.lua#L6) \[Phanti\] · Phanti, attention, approach, giving, sorry, poor · greeting |
| event\_say · 7 | e.message:findi("phanti") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Iramai_Sacredsoul.lua#L8) \[Saryrn's domain / suspicions\] · Phanti, Saryrn's, suspicions, preparing, although, another, exactly |
| event\_say · 9 | e.message:findi("suspicions") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Iramai_Sacredsoul.lua#L10) \[help\] · Torment, Plane, Pain, Phanti, companions, denizens, research, entry, grant |
| event\_say · 11 | e.message:findi("help") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Iramai_Sacredsoul.lua#L12) Recently, Plane, Disease, People, manifestation, unnaturally, footprints, hopefully, reporting |
| event\_trade · - | — | [L18 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Iramai_Sacredsoul.lua#L18) Hmm, Phanti, purified, looks, order, bile, both |
| event\_trade · 21 | Vial of Opaque Fluid #29295 + Purified Bubonian Bile #29302 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Iramai_Sacredsoul.lua#L22) You've, Praise, Tranquil, Phanti's, Phanti, Torment, exploration, condition, improving, planning, research · request, gratitude • QuestReward Symbol of Torment #29213 · exp 6250 |
| event\_trade · 25 | Bubonian Bile #29315 | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Iramai_Sacredsoul.lua#L26) Plane, Justice, Ask, imprisonment, imprisoned, knowledge, diseases, appears • QuestReward Purified Bubonian Bile #29302 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03327

**Jasila Maqul** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jasila_Maqul.lua)

NPC candidates 203416

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jasila_Maqul.lua#L3) You'll, Aelisian, belongings, precious, coffers, welcome, broker · directions, greeting, trade |

## T03328

**Jasir Amisan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jasir_Amisan.lua)

NPC candidates 203426

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jasir_Amisan.lua#L3) Forgive, Aaah, collectively, adventurers, frustration, attention, commotion · directions, question |

## T03329

**Jimlok Keylifter** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jimlok_Keylifter.lua)

NPC candidates 203385

**Inputs** · hail / friend / trouble / document / look for him

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jimlok_Keylifter.lua#L3) Can't, Hopefully, assistance, attending, traveler, doesn't, fishing · question |
| event\_say · 4 | e.message:findi("friend") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jimlok_Keylifter.lua#L5) \[trouble\] · Gilor, Swiftfoot, Plane, Justice, Yeah, Eternal, Prison, None, re-appropriating, situation, breaking, thinking, patient · question |
| event\_say · 6 | e.message:findi("trouble") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jimlok_Keylifter.lua#L7) People, They've, burglarizing, document, grateful, another, staying · request |
| event\_say · 8 | e.message:findi("document") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jimlok_Keylifter.lua#L9) Don't, Gilor's, Trust, Gilor, adventuring, mysterious, condition, document, strange · request, directions, standing |
| event\_say · 10 | e.message:findi("look for him") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jimlok_Keylifter.lua#L11) Alright, immediately, resembles, anything, carrying, lookout · request, directions |
| event\_trade · 18 | Tiny Bottle and Note #28277 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jimlok_Keylifter.lua#L19) Gilor, completely, intricate, mentioned, schematic, document · request, directions • [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jimlok_Keylifter.lua#L20) Maybe, Tabben, Jeral, New, Tanaan, Show, mechanical, supposed, tinker's, devices, jeweler · request, trade • QuestReward Strange Jeweler's Schematic #28278 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03330

**Jimmik Greenstone** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jimmik_Greenstone.lua)

NPC candidates 203427

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Jimmik_Greenstone.lua#L8) Quellious, haste-ridden, preparations, accommodate, collective, quellious' · greeting, trade • DoAnim 48 |

## T03331

**Kalin Reddin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Kalin_Reddin.lua)

NPC candidates 203390

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Kalin_Reddin.lua#L3) interested, finishing, talking, dinner, looks |

## T03332

**Malakar Ay-Ayat** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Malakar_Ay-Ayat.lua)

NPC candidates 203422

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Malakar_Ay-Ayat.lua#L8) Understand, Elders, appreciation, unobstructed, disposition, tranquility, uncertainty · greeting • DoAnim 70 |

## T03333

**Miak the Searedsoul** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Miak_the_Searedsoul.lua)

NPC candidates 203381

**Inputs** · hail / plane of fire / demise / portal's destination

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | e.message:findi("hail") → qglobals.pofire and qglobals.pofire == "2" | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Miak_the_Searedsoul.lua#L6) Plane, Fire, location, channel, correct, portal, simply · greeting |
| event\_say · 4>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Miak_the_Searedsoul.lua#L8) \[Plane of Fire.\] · Miak, Plane, Fire, elemental, guardian, traveler, greater, portal · greeting |
| event\_say · 11>12 | e.message:findi("plane of fire") → qglobals.pofire and qglobals.pofire == "2" | [L13 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Miak_the_Searedsoul.lua#L13) Miak, Searedsoul, Plane, Fire, immediate, entering, demise, longer, smiles |
| event\_say · 11>14 | e.message:findi("plane of fire") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Miak_the_Searedsoul.lua#L15) \[your demise.\] · Plane, Fire, Regardless, frolicking, demise, mortal, portal, surely |
| event\_say · 18>19 | e.message:findi("demise") → qglobals.pofire and qglobals.pofire == "2" | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Miak_the_Searedsoul.lua#L20) concentrate, destination, discovered, portal's, correct |
| event\_say · 18>21 | e.message:findi("demise") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Miak_the_Searedsoul.lua#L22) \[portal's destination\] · Recently, destination, direction, existence, location, portal's |
| event\_say · 25>26 | e.message:findi("portal's destination") → qglobals.pofire and qglobals.pofire == "2" | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Miak_the_Searedsoul.lua#L27) concentrate, destination, discovered, portal's, correct |
| event\_say · 25>28 | e.message:findi("portal's destination") → otherwise | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Miak_the_Searedsoul.lua#L29) destination, location, portal's, channel, correct • [L33 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Miak_the_Searedsoul.lua#L33) character, received, flag |
| event\_say · 25>28>30 | e.message:findi("portal's destination") → otherwise → not qglobals.pofire | set\_global "pofire", "1", 5, "F" |

## T03334

**Palin Firefly** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Palin_Firefly.lua)

NPC candidates 203393

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "inifish", math.random(32000) |
| event\_say · 7 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Palin_Firefly.lua#L8) completely, continues, thoughts, ocean, stare |
| event\_timer · 13 | e.timer == "inifish" | stop\_timer "inifish" • set\_timer "fish", 32000 • DoAnim 5 |
| event\_timer · 17 | e.timer == "fish" | DoAnim 5 |

## T03335

**Parija Kalamir** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Parija_Kalamir.lua)

NPC candidates 203420

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Parija_Kalamir.lua#L8) Ezamnoe, Elders, established, tranquility, comforting, resistance, occurring · greeting, trade • DoAnim 48 |

## T03336

**Paurnil Goldenleaves** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Paurnil_Goldenleaves.lua)

NPC candidates 203413

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Paurnil_Goldenleaves.lua#L8) Paurnil, Goldenleaves, Norrath's, Elders, adventurers, expenditure, possessions, tranquility, belongings · greeting, standing · variable • DoAnim 70 |

## T03352

**player** · dialogue, quest lead, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 11>12>13 | door\_id == 16 or door\_id == 21 → NPC.Level \>= level\_for\_tier\_two or (qglobals.mavuin and qglobals.mavuin == "3") → NPC:HasZoneFlag(210) == false or NPC:HasZoneFlag(208) == false | SetZoneFlag 210 • SetZoneFlag 208 |
| event\_click\_door · 11>17 | door\_id == 16 or door\_id == 21 → otherwise | [L18 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua#L18) portal, safely, lack, pass |
| event\_click\_door · 23>25>27 | door\_id == 12 → not NPC:HasZoneFlag(200) → NPC:GetItemIDAt(0) == 9294 and not NPC:KeyRingCheck(9294) | KeyRingAdd 9294 |
| event\_click\_door · 23>25>32 | door\_id == 12 → not NPC:HasZoneFlag(200) → NPC.Level \>= level\_for\_tier\_two or NPC:KeyRingCheck(9294) | SetZoneFlag 200 |
| event\_click\_door · 23>25>34 | door\_id == 12 → not NPC:HasZoneFlag(200) → otherwise | [L35 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua#L35) portal, safely, lack, pass |
| event\_click\_door · 41>42 | door\_id == 93 → NPC:GetItemIDAt(0) == 29213 and not NPC:KeyRingCheck(29213) | KeyRingAdd 29213 |
| event\_click\_door · 41>45>46 | door\_id == 93 → NPC.Level \>= level\_for\_tier\_two or (qglobals.fuirstel and qglobals.fuirstel == "5" and qglobals.thelin and qglobals.thelin == "4") or NPC:KeyRingCheck(29213) → NPC:HasZoneFlag(207) == false | SetZoneFlag 207 |
| event\_click\_door · 41>49 | door\_id == 93 → otherwise | [L50 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua#L50) portal, safely, lack, pass |
| event\_click\_door · 55>57>58 | door\_id == 48 → NPC.Level \>= level\_for\_tier\_three or karana \>= 3 or qglobals.zebuxoruk → NPC:HasZoneFlag(209) == false | SetZoneFlag 209 |
| event\_click\_door · 55>61 | door\_id == 48 → otherwise | [L62 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua#L62) portal, safely, lack, pass |
| event\_click\_door · 67>69>71 | door\_id == 23 → not NPC:HasZoneFlag(211) → NPC:GetItemIDAt(0) == 29214 and not NPC:KeyRingCheck(29214) | KeyRingAdd 29214 |
| event\_click\_door · 67>69>76 | door\_id == 23 → not NPC:HasZoneFlag(211) → NPC.Level \>= level\_for\_tier\_three or NPC:KeyRingCheck(29214) | SetZoneFlag 211 |
| event\_click\_door · 67>69>78 | door\_id == 23 → not NPC:HasZoneFlag(211) → otherwise | [L79 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua#L79) portal, safely, lack, pass |
| event\_click\_door · 85>87 | door\_id == 24 → NPC:GetItemIDAt(0) == 29215 and not NPC:KeyRingCheck(29215) | KeyRingAdd 29215 |
| event\_click\_door · 85>90>91 | door\_id == 24 → NPC.Level \>= 60 or zeks \>= 2 or NPC:KeyRingCheck(29215) → NPC:HasZoneFlag(214) == false | SetZoneFlag 214 |
| event\_click\_door · 85>94 | door\_id == 24 → otherwise | [L95 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua#L95) portal, safely, lack, pass |
| event\_click\_door · 100>102>103 | door\_id == 22 → NPC.Level \>= level\_for\_tier\_four or (qglobals.cipher and zeks \>= 6) → NPC:HasZoneFlag(212) == false | SetZoneFlag 212 |
| event\_click\_door · 100>106 | door\_id == 22 → otherwise | [L107 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua#L107) portal, safely, lack, pass |
| event\_click\_door · 112>114>117 | door\_id == 82 → not NPC:HasZoneFlag(217) → NPC.Level \>= level\_for\_elemental | SetZoneFlag 217 |
| event\_click\_door · 112>114>119 | door\_id == 82 → not NPC:HasZoneFlag(217) → otherwise | [L120 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua#L120) portal, safely, lack, pass |
| event\_click\_door · 126>127>128 | door\_id == 81 or door\_id == 83 or door\_id == 84 → NPC.Level \>= level\_for\_elemental or (qglobals.zebuxoruk and qglobals.zebuxoruk == "2") → NPC:HasZoneFlag(216) == false or NPC:HasZoneFlag(215) == false or NPC:HasZoneFlag(218) == false | SetZoneFlag 216 • SetZoneFlag 215 • SetZoneFlag 218 |
| event\_click\_door · 126>133 | door\_id == 81 or door\_id == 83 or door\_id == 84 → otherwise | [L134 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua#L134) portal, safely, lack, pass |
| event\_click\_door · 139>141 | door\_id == 18 → NPC.GM or ( NPC.Level \>= 65 and NPC:HasZoneFlag(219) and qglobals.time ) | [L142 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua#L142) yourself, another, begin, ages, body · directions |
| event\_click\_door · 139>144 | door\_id == 18 → otherwise | [L145 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/player.lua#L145) portal, safely, lack, pass |

## T03337

**Rugresch Tragguk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Rugresch_Tragguk.lua)

NPC candidates 203407

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Rugresch_Tragguk.lua#L3) Rugresch, cratchins, strings, brings, cratch, weavin |

## T03338

**Rugurt Grubdigger** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Rugurt_Grubdigger.lua)

NPC candidates 203392

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "inifish", math.random(32000) |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Rugurt_Grubdigger.lua#L8) Huh, fishes, scare, don', less, toss · question |
| event\_timer · 13 | e.timer == "inifish" | stop\_timer "inifish" • set\_timer "fish", 32000 • DoAnim 5 |
| event\_timer · 17 | e.timer == "fish" | DoAnim 5 |

## T03339

**Saluk Tramuj** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Saluk_Tramuj.lua)

NPC candidates 203387

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Saluk_Tramuj.lua#L3) Excuse, finish, trying, meal |

## T03340

**Samusk Hariij** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Samusk_Hariij.lua)

NPC candidates 203423

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Samusk_Hariij.lua#L8) Ezamnoe, Quellious, accommodations, inventories, investigate, quellious', dangerous · directions, greeting • DoAnim 48 |

## T03341

**Sarhya the Dawnbreeze** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Sarhya_the_Dawnbreeze.lua)

NPC candidates 203383

**Inputs** · hail / plane of air

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | e.message:findi("hail") → qglobals.zebuxoruk and qglobals.zebuxoruk == "2" | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Sarhya_the_Dawnbreeze.lua#L6) \[Plane of Air\] · Elemental, Planes, Beware, Most, Circle, Protection, Xegony, Plane, Air, information, assaults, against, appears, however · directions, warning |
| event\_say · 4>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Sarhya_the_Dawnbreeze.lua#L8) \[Plane of Air\] · Portal, Plane, Air, keeper |
| event\_say · 11>12 | e.message:findi("plane of air") → qglobals.zebuxoruk and qglobals.zebuxoruk == "2" | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Sarhya_the_Dawnbreeze.lua#L13) Xegony, Xegony's, Avatars, challenge, different, fashioned, possesses, embodies |
| event\_say · 11>12>14 | e.message:findi("plane of air") → qglobals.zebuxoruk and qglobals.zebuxoruk == "2" → not player:HasItem(17888) | SummonCursorItem Pouch of Swirling Winds #17888 |
| event\_say · 11>17 | e.message:findi("plane of air") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Sarhya_the_Dawnbreeze.lua#L18) Elemental, Planes, exploration, consider, opening, portal, reason · request |

## T03342

**Sariliz Grizka** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Sariliz_Grizka.lua)

NPC candidates 203410

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Sariliz_Grizka.lua#L3) Zurmsa, Enjoy, recognition, bloodwater, whispered, sstocked, company · greeting · variable |

## T03343

**Soulbinder Derith** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Soulbinder_Derith.lua)

NPC candidates 203363

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Soulbinder_Derith.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Soulbinder_Derith.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03344

**Taisika Cloudfire** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Taisika_Cloudfire.lua)

NPC candidates 203415

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Taisika_Cloudfire.lua#L8) Elders, Norrath, responsibility, tranquility's, adventurers, inhabitants, recognition · greeting, conflict • DoAnim 48 |

## T03345

**Trila Cabbageroll** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Trila_Cabbageroll.lua)

NPC candidates 203411

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Trila_Cabbageroll.lua#L7) concentration, doesn't, notice, trying, reach |

## T03346

**Tylis Newleaf** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Tylis_Newleaf.lua)

NPC candidates 203373

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>6 | e.message:findi("hail") → qglobals.saryrn or qglobals.cipher | [L7 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Tylis_Newleaf.lua#L7) Tylis, Newleaf, Mistress, Torment, Truly, New, Tanaan, Grand, Librarian, impressive, destroyed, knowledge, properly, believe · directions, question |
| event\_say · 4>9 | e.message:findi("hail") → qglobals.tylis and qglobals.tylis == "2" | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Tylis_Newleaf.lua#L10) Tylis, Newleaf, Saryrn, language, ultimate, believe, between, carries · directions, gratitude |
| event\_say · 4>12 | e.message:findi("hail") → otherwise | [L13 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Tylis_Newleaf.lua#L13) Tylis, Newleaf, Fahlia, quivering, concern, showing, notice, floor |

## T03347

**Urgla Fishbrains** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Urgla_Fishbrains.lua)

NPC candidates 203400

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Urgla_Fishbrains.lua#L3) Urgla, discomfort, grotesque, merciless, off-guard, counting |

## T03348

**Weavereader Aewen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Weavereader_Aewen.lua)

NPC candidates 203370

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Weavereader_Aewen.lua#L7) twitching, analysis, material, tapestry, address |

## T03349

**Weavereader Dox-Atyr** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Weavereader_Dox-Atyr.lua)

NPC candidates 203369

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Weavereader_Dox-Atyr.lua#L7) continues, inaudible, mumbles, phrase, front |

## T03350

**Weavereader Ralmajir** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Weavereader_Ralmajir.lua)

NPC candidates 203368

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Weavereader_Ralmajir.lua#L3) atmosphere, continue, maintain, peaceful, observe · greeting |

## T03351

**Zurmsa Grulm** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Zurmsa_Grulm.lua)

NPC candidates 203389

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potranquility/Zurmsa_Grulm.lua#L8) gracefulness, surprisingly, approached, outburst, humming · greeting • DoAnim 58 |

