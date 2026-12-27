# Qeynos Aqueduct System · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dread corpse](#q03681) · [a gelatinous cube](#q03647) · [a gelatinous cube](#q03682) · [a sewer rat](#q03649) · [a zombie](#q03648) · [an investigator](#q03683) · [Argyn Shieldstan](#q03650) · [Bait Masterson](#q03651) · [Beggar Wyllin](#q03652) · [Bruax Grengar](#q03653) · [Commander Kane](#q03654) · [Corrupt Guard Helminth](#q03645) · [Garuc Anehm](#q03655) · [Gelatinous Cube](#q03656) · [Guard Helminth](#q03646) · [Illie Roln](#q03657) · [Kurne Rextula](#q03658) · [Lyris Moonbane](#q03659) · [Malka Rale](#q03660) · [Neab](#q03661) · [Nomaria Doseniar](#q03662) · [Omorb](#q03663) · [Perkon Malok](#q03664) · [Reania Jukle](#q03665) · [Riggin Vix](#q03666) · [Rihtur Fullome](#q03667) · [Rocthar Bekesna](#q03668) · [Ronn Castekin](#q03669) · [Sragg Bloodheart](#q03670) · [Teydar](#q03671) · [Timvu](#q03672) · [Torin Krentar](#q03673) · [Tovax Vmar](#q03674) · [Trenon Callust](#q03675) · [Unmuz Tukore](#q03676) · [Vin Moltor](#q03677) · [Wellis Pestule](#q03678) · [Xeture Demiagar](#q03679) · [Zaen Kalystir](#q03680)

## Q03681

**a dread corpse** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/a_dread_corpse.lua)

NPC candidates 45190

Source text matches [T03437](../../zones/qcat/t-qcat.md#t03437). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03647

**a gelatinous cube** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/%23a_gelatinous_cube.lua)

NPC candidates 45183

See the source for control flow or shared behavior.

## Q03682

**a gelatinous cube** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/a_gelatinous_cube.lua)

NPC candidates 45183

Source text matches [T03438](../../zones/qcat/t-qcat.md#t03438). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03649

**a sewer rat** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/45200.lua)

NPC candidates 45200

Source text matches [T03405](../../zones/qcat/t-qcat.md#t03405). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03648

**a zombie** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/%23a_zombie.lua)

NPC candidates 45126

**Inputs** · hail

Source text matches [T03404](../../zones/qcat/t-qcat.md#t03404). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03683

**an investigator** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/an_investigator.lua)

NPC candidates 45093

**Inputs** · hail / too late

Source text matches [T03439](../../zones/qcat/t-qcat.md#t03439). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03650

**Argyn Shieldstan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Argyn_Shieldstan.lua)

NPC candidates 45015

**Inputs** · hail

Source text matches [T03406](../../zones/qcat/t-qcat.md#t03406). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03651

**Bait Masterson** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bait_Masterson.lua)

NPC candidates 45094

**Inputs** · hail / blessing of prexus / donate \| donation

Source text matches [T03407](../../zones/qcat/t-qcat.md#t03407). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03652

**Beggar Wyllin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Beggar_Wyllin.lua)

NPC candidates 45115

**Inputs** · hail / rat king

Source text matches [T03408](../../zones/qcat/t-qcat.md#t03408). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03653

**Bruax Grengar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua)

NPC candidates 45064

**Inputs** · hail / sorcerous arts / outfit and robe / cap / wristband / glove / boot / sleeve / pantaloon / robe / staff of the bloodsabers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L4) \[sorcerous arts / outfit and robe / Staff of the Bloodsabers\] · Bruax, Grengar, Bloodsabers, Staff, instructions, necromancers, practitioner, necromancer, acquiring · request, greeting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sorcerous arts") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L6) Enchantment, Magery, Wizardry, Plague, Bringer, Shadowknights, Necromancers, Bertoxxulous, blacksmiths, necromancy, proclaimed, uneducated, sorcerers |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("outfit and robe") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L8) \[scourge sorcerer cap / scourge sorcerer wristband / scourge sorcerer gloves / scourge sorcerer boots / scourge sorcerer sleeves / scourge sorcerer pantaloons / scourge sorcerer robe\] · pantaloons, materials, wristband, clothing, crafting · question • SummonCursorItem Curing Kit #17125 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L11) \[silk thread\] · Scourge, Sorcerer, Cap, Curing, Kit, Tattered, Pattern, components, necessary, combine, klicnik, require • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("wristband") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L14) \[silk thread\] · Scourge, Sorcerer, Wristband, Curing, Kit, Tattered, Pattern, components, necessary, combine, klicnik, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L17) \[silk thread\] · Scourge, Sorcerer, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, whiskers, combine, klicnik • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L20) \[silk thread\] · Scourge, Sorcerer, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, combine, klicnik, require • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L23) \[silk thread\] · Scourge, Sorcerer, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, klicnik, require • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("pantaloon") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L26) \[silk thread\] · Scourge, Sorcerer, Pantaloons, Curing, Kit, Tattered, Leggings, Pattern, components, necessary, combine, klicnik, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("robe") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L29) \[silk thread\] · Scourge, Sorcerer, Robe, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, klicnik • SummonCursorItem Tattered Robe Pattern #11395 |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("staff of the bloodsabers") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L32) Staff, Bloodsabers, Bertoxxulous, Plague, Lord, Order, Three, Antonius, Bayle, Qeynos, Knights, Thunder, Priests, Life · request, directions |
| event\_say · 34>35 | otherwise → e.message:findi("hail") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L36) Bruax, Grengar, Bloodsabers, necromancers, necromancer, sorcerous, practice, training · greeting · variable |
| event\_trade · 44 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Larkin Tolman's Head #20204 | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L45) Bloodsabers, Qeynos, Catacombs, Rough, Bloodsaber, Staff, Giant, King, Snake, Skin, Gnoll, Fangs, Fire, Beetle · request, gratitude • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Rough Bloodsaber Staff #20203 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 52 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Gnoll Fang #13915 + Rough Bloodsaber Staff #20203 + Giant King Snake Skin #19946 + Giant Fire Beetle Eye #13251 | [L53 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Bruax_Grengar.lua#L53) Staff, Bloodsabers, Scourge, Sorcerer, attaches, fashions, disease, fixture, secures • Faction Bloodsabers #221 5 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -1 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Staff of the Bloodsabers #20264 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03654

**Commander Kane** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua)

NPC candidates 45012

**Inputs** · hail / bloodsabers / new information / shrine of bertoxxulous / antonius / milea / nerissa / the disease is spreading / going home / going to Highpass

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L3) Commander, Qeynos, Guard, mistaken, sewers, quite, sadly, speak · question |
| event\_say · 4 | e.message:findi("bloodsabers") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L5) \[new information\] · Bloodsabers, information, rewarded, emperor, seeking, future · question |
| event\_say · 6 | e.message:findi("new information") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L7) Guard, Temple, Life, Hall, Thunder, Every, Plains, Karana, Lone, Bloodsabers, experienced, mccluskey, contests, fleetest |
| event\_say · 8 | e.message:findi("shrine of bertoxxulous") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L9) Shrine, Bertoxxulous, confidential, immediately, information, pertaining, accursed · request, directions |
| event\_say · 10 | e.message:findi("antonius") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L11) Antonius, Bayle, Brother, Qeynos, Freeport, Emperor, Kane, possibly, control, stretch, empire, person |
| event\_say · 12 | e.message:findi("milea") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L13) Milea, Clothspinner, Unfortunately, warrior, become, chose, flame, fine |
| event\_say · 14 | e.message:findi("nerissa") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L15) innocent, sweet, care, eyes, girl |
| event\_say · 16 | e.message:findi("the disease is spreading") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L17) \[going to Highpass / going home\] · Highpass, sending, finest, friend, s'ragg, feel · question |
| event\_say · 18 | e.message:findi("going home") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L19) strength, cowards, someone, shrine, send |
| event\_say · 20 | e.message:findi("going to Highpass") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L21) Barn, Bloodstone, Golden, Rooster, Time, instructions, destination, essence, package, bottle · request • SummonCursorItem Blackburrow Stout #13130 |
| event\_trade · 29 | Bayle List I #18808 | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L30) Work, You'd, payment, returns, friend, parts, best • Faction Kane Bayle #273 100 • Faction Corrupt Qeynos Guards #230 50 • Faction Guards of Qeynos #262 -15 • Faction Antonius Bayle #219 -10 • Faction Bloodsabers #221 15 • QuestReward none · XP 500 · coin 0c 3s 3g 0p |
| event\_trade · 37 | Bayle List II #18809 | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Commander_Kane.lua#L38) Soon, Antonius, Plaguebringer, exterminated, antonius', roaches, agents, veins · gratitude • Faction Kane Bayle #273 100 • Faction Corrupt Qeynos Guards #230 50 • Faction Guards of Qeynos #262 -15 • Faction Antonius Bayle #219 -10 • Faction Bloodsabers #221 15 • QuestReward none · XP 500 · coin 0c 3s 3g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03645

**Corrupt Guard Helminth** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/%23Corrupt_Guard_Helminth.lua)

NPC candidates 45006

Source text matches [T03402](../../zones/qcat/t-qcat.md#t03402). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03655

**Garuc Anehm** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Garuc_Anehm.lua)

NPC candidates 45069

**Inputs** · Hail / new to the shrine / young shadowknight / loathe paladins / commander kane / common goal / on duty

Source text matches [T03411](../../zones/qcat/t-qcat.md#t03411). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03656

**Gelatinous Cube** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Gelatinous_Cube.lua)

NPC candidates 45027

Source text matches [T03412](../../zones/qcat/t-qcat.md#t03412). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03646

**Guard Helminth** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/%23Guard_Helminth.lua)

NPC candidates 45005

**Inputs** · hail / investigator \| dead / vegalys sent me / ready to complete the mission

Source text matches [T03403](../../zones/qcat/t-qcat.md#t03403). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03657

**Illie Roln** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Illie_Roln.lua)

NPC candidates 45076

**Inputs** · hail / gauntlet / boot / bracer / helm / greave / vambrace / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Illie_Roln.lua#L4) Plague, Bringer, greatest, blessed, healthy, appear, gifts · question · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Illie_Roln.lua#L6) \[forge\] · Water, Flask, Gauntlet, Mold, Crude, Iron, Gauntlets, Ruined, Wolf, Pelt, Gnoll, Finger, Bones, Mail • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Illie_Roln.lua#L9) \[forge\] · Water, Flask, Boot, Mold, Crude, Iron, Boots, Ruined, Wolf, Pelts, Gnoll, Foot, Bones, Mail • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Illie_Roln.lua#L12) \[forge\] · Water, Flask, Crude, Bracer, Mold, Iron, Ruined, Wolf, Pelt, Gnoll, Ulna, Bone, Mail, Assembly • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Illie_Roln.lua#L15) \[forge\] · Scourge, Warrior, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Wolf, Pelt, Gnoll, Skull, Mail • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Illie_Roln.lua#L18) \[forge\] · Water, Flask, Crude, Greaves, Mold, Iron, Low, Quality, Wolf, Pelts, Gnoll, Tibia, Mail, Assembly • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("vambrace") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Illie_Roln.lua#L21) \[forge\] · Water, Flask, Crude, Vambrace, Mold, Iron, Vambraces, Low, Quality, Wolf, Pelt, Gnoll, Humerus, Bones • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Illie_Roln.lua#L24) \[forge\] · Water, Flask, Crude, Breastplate, Mold, Iron, Medium, Quality, Wolf, Pelt, Gnoll, Sternum, Ribcage, Mail • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_trade · 32 | eq.is\_the\_shadows\_of\_luclin\_enabled()and Note to Illie Roln #20205 | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Illie_Roln.lua#L33) \[Gauntlets of the Scourge Warrior / Boots of the Scourge Warrior / Bracer of the Scourge Warrior / Helm of the Scourge Warrior / Greaves of the Scourge Warrior / Vambraces of the Scourge Warrior / Breastplate of the Scourge Warrior\] · Bloodsabers, Mail, Assembly, Kit, Gauntlets, Scourge, Warrior, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate, construction · directions, question • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 35 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Sharp Scourge Warrior Broadsword #20177 + Giant King Snake Skin #19946 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Illie_Roln.lua#L36) Excellent, Use, further, mission, sword, work • QuestReward Scourge Warrior Broadsword #20262 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03658

**Kurne Rextula** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Kurne_Rextula.lua)

NPC candidates 45066

**Inputs** · hail / pets / drosco / compromise / new task / retrieve the commander / Irontoe Brigade

Source text matches [T03414](../../zones/qcat/t-qcat.md#t03414). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03659

**Lyris Moonbane** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Lyris_Moonbane.lua)

NPC candidates 45090

**Inputs** · assignment / goblin source / green river sludge / portion of an experimental nature / deliver

Source text matches [T03415](../../zones/qcat/t-qcat.md#t03415). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03660

**Malka Rale** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Malka_Rale.lua)

NPC candidates 45002

**Inputs** · hail / hanns / help

Source text matches [T03416](../../zones/qcat/t-qcat.md#t03416). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03661

**Neab** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Neab.lua)

NPC candidates 45084

**Inputs** · hail

Source text matches [T03417](../../zones/qcat/t-qcat.md#t03417). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03662

**Nomaria Doseniar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Nomaria_Doseniar.lua)

NPC candidates 45086

**Inputs** · hail / wish.\* serve / or not

Source text matches [T03418](../../zones/qcat/t-qcat.md#t03418). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03663

**Omorb** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Omorb.lua)

NPC candidates 45004

**Inputs** · hail

Source text matches [T03419](../../zones/qcat/t-qcat.md#t03419). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03664

**Perkon Malok** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Perkon_Malok.lua)

NPC candidates 45083

Source text matches [T03420](../../zones/qcat/t-qcat.md#t03420). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03665

**Reania Jukle** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Reania_Jukle.lua)

NPC candidates 45082

**Inputs** · hail / what is the ink of the dark / find the ink of the dark \| find your own supply

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Reania_Jukle.lua#L3) greeting, question · variable |
| event\_say · 4 | e.message:findi("what is the ink of the dark") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Reania_Jukle.lua#L5) Ink, Dark, Sorry, requested, everyday, remember, keeping, someone · directions, question |
| event\_say · 6 | e.message:findi("find the ink of the dark") or e.message:findi("find your own supply") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Reania_Jukle.lua#L7) Tempt, cooperate, scribe, blood, dark, vial · request, conflict • SummonCursorItem Empty Ink Vial #10626 |
| event\_trade · 18 | Blood Stained Note #18851 | Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 • QuestReward Dirty Purple Robe\* #13596 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03666

**Riggin Vix** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Riggin_Vix.lua)

NPC candidates 45085

**Inputs** · hail

Source text matches [T03422](../../zones/qcat/t-qcat.md#t03422). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03667

**Rihtur Fullome** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Rihtur_Fullome.lua)

NPC candidates 45087

**Inputs** · hail / soldier / nerissa / plan

Source text matches [T03423](../../zones/qcat/t-qcat.md#t03423). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03668

**Rocthar Bekesna** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Rocthar_Bekesna.lua)

NPC candidates 45080

**Inputs** · hail / new warrior / learn to defend / small task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Rocthar_Bekesna.lua#L4) \[new warrior\] · Bloodsabers, training, warrior, banter, little, unless |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("new warrior") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Rocthar_Bekesna.lua#L6) \[learn to defend\] · You've, Bertoxxulous, Plague, Bringer, Antonius, Bayle, Rodcet, Nife, Karana, Qeynos, Catacombs, Guards, devotion, discover |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("learn to defend") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Rocthar_Bekesna.lua#L8) \[small task\] · Illie, Roln, outfitted, properly, yourself, return, useful · request • SummonCursorItem Note to Illie Roln #20205 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("small task") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Rocthar_Bekesna.lua#L11) Priests, Life, Knights, Thunder, Qeynos, Plains, Karana, Truth, Freeport, Antonica, Bloodsabers, Bloodsaber, Lukas, Hergo · request, directions |
| event\_say · 13>14 | otherwise → e.message:findi("hail") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Rocthar_Bekesna.lua#L15) Bloodsabers, training, warrior, banter, little, unless |
| event\_trade · 23 | Blood Stained Note #18853 | Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 • QuestReward Ruined Training Tunic\* #13598 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 30 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Lukas Hergo's Head #20175 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Rocthar_Bekesna.lua#L31) Rusty, Scourge, Warrior, Broadsword, Tarnished, Sword, Giant, King, Snake, Skin, Illie, Roln, sharpening, unfamiliar · request, gratitude · variable • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 -1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Rusty Scourge Warrior Broadsword #20176 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03669

**Ronn Castekin** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Ronn_Castekin.lua)

NPC candidates 45124

Source text matches [T03425](../../zones/qcat/t-qcat.md#t03425). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03670

**Sragg Bloodheart** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Sragg_Bloodheart.lua)

NPC candidates 45091

Source text matches [T03426](../../zones/qcat/t-qcat.md#t03426). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03671

**Teydar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Teydar.lua)

NPC candidates 45044

**Inputs** · hail / decrepit sheath

Source text matches [T03427](../../zones/qcat/t-qcat.md#t03427). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03672

**Timvu** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Timvu.lua)

NPC candidates 45205

**Inputs** · hail / circle

Source text matches [T03428](../../zones/qcat/t-qcat.md#t03428). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03673

**Torin Krentar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Torin_Krentar.lua)

NPC candidates 45074

**Inputs** · hail / gauntlet / boot / bracer / helm / greaves / vambrace / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Torin_Krentar.lua#L6) otherworldly, watching, young, dead, gaze · question |
| event\_say · 4>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Torin_Krentar.lua#L8) Water, Flask, Gauntlet, Mold, Crude, Iron, Gauntlets, Large, King, Snake, Skin, Gnoll, Finger, Bones • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 4>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Torin_Krentar.lua#L11) Water, Flask, Boot, Mold, Crude, Iron, Boots, Large, King, Snake, Skins, Gnoll, Foot, Bones • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 4>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Torin_Krentar.lua#L14) Water, Flask, Crude, Bracer, Mold, Iron, Large, King, Snake, Skin, Gnoll, Ulna, Bone, Mail • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 4>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Torin_Krentar.lua#L17) Water, Flask, Crude, Helm, Mold, Iron, Large, King, Snake, Skin, Gnoll, Skull, Mail, Assembly • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 4>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greaves") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Torin_Krentar.lua#L20) Water, Flask, Crude, Greaves, Mold, Iron, Giant, King, Snake, Skins, Gnoll, Tibia, Mail, Assembly • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 4>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("vambrace") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Torin_Krentar.lua#L23) Water, Flask, Crude, Vambrace, Mold, Iron, Vambraces, Giant, King, Snake, Skin, Gnoll, Humerus, Bones • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 4>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Torin_Krentar.lua#L26) Water, Flask, Crude, Breastplate, Mold, Iron, Giant, King, Snake, Skin, Gnoll, Sternum, Ribcage, Mail • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_trade · 35 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Note to Torin Krentar #20207 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Torin_Krentar.lua#L36) \[Gauntlets / Boots / Bracer / Helm / Greaves / Vambraces / Breastplate\] · Bertoxxulous, Plague, Lord, Bloodsabers, Norrath, Mail, Assembly, Kit, Gauntlets, Pestilence, Priests, Boots, Bracer, Helm · directions, question • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 38 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Refined Bloodsaber Mace #20199 + Giant King Snake Skin #19946 | [L39 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Torin_Krentar.lua#L39) Wield, substance, fashions, polishes, disease, strange • Faction Bloodsabers #221 5 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 -1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Pestilence Priest Mace #20261 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03674

**Tovax Vmar** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Tovax_Vmar.lua)

NPC candidates 45040

Source text matches [T03430](../../zones/qcat/t-qcat.md#t03430). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03675

**Trenon Callust** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Trenon_Callust.lua)

NPC candidates 45081

Source text matches [T03431](../../zones/qcat/t-qcat.md#t03431). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03676

**Unmuz Tukore** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Unmuz_Tukore.lua)

NPC candidates 45067

**Inputs** · hail / training as a shadowknight / suit of armor / pressing matter / enemies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Unmuz_Tukore.lua#L4) \[training as a Shadowknight\] · Unmuz, Tukore, Scourge, Knight, Bloodsabers, Shadowknight, eagerness, guidance, training, naivety, seeking |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("training as a shadowknight") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Unmuz_Tukore.lua#L6) \[suit of armor / enemies\] · Scourge, Knights, Bloodsabers, Bertoxxulous, Plague, Lord, knowledgeable, shadowknights, discipline, devotion, training |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("suit of armor") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Unmuz_Tukore.lua#L8) \[pressing matter\] · Wellis, Pestule, obtaining, outfitted, pressing, properly, assist · request • SummonCursorItem Note to Wellis Pestule #20206 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("pressing matter") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Unmuz_Tukore.lua#L11) Knights, Thunder, Karana, Storm, Lord, Bloodsabers, Qeynos, Antonius, Bayle, Plague, Grennet, Stormhands, Bloodsaber, Knight · request, directions |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("enemies") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Unmuz_Tukore.lua#L13) Knights, Thunder, Priests, Life, Antonius, Bayle, Plague, Lord, Instead, Qeynos, Guards, Bloodsabers, allegiance, catacombs |
| event\_say · 15>16 | otherwise → e.message:findi("hail") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Unmuz_Tukore.lua#L17) Unmuz, Tukore, Scourge, Knight, Bloodsabers, Shadowknight, eagerness, guidance, training, naivety, seeking |
| event\_trade · 25 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Grennet Stormhand's Head #20186 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Unmuz_Tukore.lua#L26) Excellent, Knights, Thunder, Bloodsabers, Rusty, Scourge, Knight, Saber, Tarnished, Giant, King, Snake, Skin, Wellis · request • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Rusty Scourge Knight Saber #20187 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03677

**Vin Moltor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Vin_Moltor.lua)

NPC candidates 45111

**Inputs** · hail / paw / ring / father

Source text matches [T03433](../../zones/qcat/t-qcat.md#t03433). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03678

**Wellis Pestule** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua)

NPC candidates 45075

**Inputs** · hail / gauntlet / boot / bracer / helm / greave / vambrace / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua#L4) Plague, Bringer, Wellis, faithful, servants, bestows, aroma, death · directions, conflict, question |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua#L6) \[forge\] · Water, Flask, Gauntlet, Mold, Crude, Iron, Gauntlets, Ruined, Wolf, Pelt, Decaying, Finger, Bones, Mail • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua#L9) \[forge\] · Water, Flask, Boot, Mold, Crude, Iron, Boots, Ruined, Wolf, Pelts, Decaying, Foot, Bones, Mail • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua#L12) \[forge\] · Water, Flask, Crude, Bracer, Mold, Iron, Ruined, Wolf, Pelt, Decaying, Ulna, Bone, Mail, Assembly • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua#L15) \[forge\] · Water, Flask, Crude, Helm, Mold, Iron, Ruined, Wolf, Pelt, Decaying, Skull, Mail, Assembly, Kit • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua#L18) \[forge\] · Water, Flask, Crude, Greaves, Mold, Iron, Low, Quality, Wolf, Pelts, Decaying, Tibia, Mail, Assembly • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("vambrace") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua#L21) \[forge\] · Water, Flask, Crude, Vambrace, Mold, Iron, Vambraces, Low, Quality, Wolf, Pelt, Decaying, Humerus, Bones • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua#L24) \[forge\] · Water, Flask, Crude, Breastplate, Mold, Iron, Medium, Quality, Wolf, Pelt, Decaying, Sternum, Ribcage, Mail • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_trade · 33 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Note to Wellis Pestule #20206 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua#L34) \[Gauntlets of the Scourge Knight / Boots of the Scourge Knight / Bracer of the Scourge Knight / Helm of the Scourge Knight / Greaves of the Scourge Knight / Vambraces of the Scourge Knight / Breastplate of the Scourge Knight\] · Bloodsabers, Scourge, Knight, Mail, Assembly, Kit, Gauntlets, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate, construction · greeting, question • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 36 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Sharp Scourge Knight Saber #20188 + Giant King Snake Skin #19946 | [L37 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua#L37) Wellis, Pestule, substance, fashions, polishes, sharpens, strange · conflict • [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Wellis_Pestule.lua#L38) Knight, Bloodsabers, Disease, spread, weapon, fine • QuestReward Scourge Knight Saber #20260 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03679

**Xeture Demiagar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua)

NPC candidates 45089

**Inputs** · hail / serve his will / enemies / further instruction

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3>4 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") → player:GetFactionValue(NPC) \>= -500 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L5) \[serve his will\] · Temple, Bertoxxulous, Plague, Lord, Bloodsabers, appeasing, interrupt, training, defense, assist · standing |
| event\_say · 2>3>6 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") → otherwise | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L7) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 2>9>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("serve his will") → player:GetFactionValue(NPC) \>= -500 | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L11) \[enemies\] · Plague, Lord, First, Torin, Krentar, destructive, surrounded, destroyed, spreading, instruct · request • SummonCursorItem Note to Torin Krentar #20207 |
| event\_say · 2>9>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("serve his will") → otherwise | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L14) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 2>16>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("enemies") → player:GetFactionValue(NPC) \>= -500 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L18) \[further instruction\] · Antonius, Bayle, Knights, Thunder, Storm, Lord, Karana, Temple, Life, Prime, Healer, Rodcet, Nife, Qeynos · request |
| event\_say · 2>16>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("enemies") → otherwise | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L20) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 2>22>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further instruction") → player:GetFactionValue(NPC) \>= -500 | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L24) Priests, Life, Prime, Healer, Rodcet, Nife, Qeynos, Plague, Bringer, Lately, Priest, Rolon, Banari, campaigning · request, directions |
| event\_say · 2>22>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further instruction") → otherwise | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L26) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 29>30>31 | otherwise → e.message:findi("hail") → player:GetFactionValue(NPC) \>= -500 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L32) Temple, Bertoxxulous, Plague, Lord, Bloodsabers, appeasing, interrupt, training, defense, assist · standing |
| event\_say · 29>30>33 | otherwise → e.message:findi("hail") → otherwise | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L34) Bloodsabers, begone, place, dead, lair · standing |
| event\_trade · 43 | A tattered note #18716 | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L44) Hmmm, Another, Rihtur, doorstep, errand, found, maybe · directions, question • Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 • QuestReward Ruined Training Tunic\* #13598 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 51 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Rolon Banari's Head #20197 | [L52 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Xeture_Demiagar.lua#L52) Rusty, Bloodsaber, Mace, Sharpening, Stone, Refined, Torin, Krentar, Giant, King, Snake, Skin, finishing, attempts · request · variable • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 -1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Rusty Bloodsaber Mace #20198 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03680

**Zaen Kalystir** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qcat/Zaen_Kalystir.lua)

NPC candidates 45068

**Inputs** · hail / do his bidding / Kane / too busy

Source text matches [T03436](../../zones/qcat/t-qcat.md#t03436). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

