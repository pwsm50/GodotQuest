# Qeynos Aqueduct System · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dread corpse](#t03437) · [a gelatinous cube](#t03438) · [a sewer rat](#t03405) · [a zombie](#t03404) · [an investigator](#t03439) · [Argyn Shieldstan](#t03406) · [Bait Masterson](#t03407) · [Beggar Wyllin](#t03408) · [Bruax Grengar](#t03409) · [Commander Kane](#t03410) · [Corrupt Guard Helminth](#t03402) · [Garuc Anehm](#t03411) · [Gelatinous Cube](#t03412) · [Guard Helminth](#t03403) · [Illie Roln](#t03413) · [Kurne Rextula](#t03414) · [Lyris Moonbane](#t03415) · [Malka Rale](#t03416) · [Neab](#t03417) · [Nomaria Doseniar](#t03418) · [Omorb](#t03419) · [Perkon Malok](#t03420) · [Reania Jukle](#t03421) · [Riggin Vix](#t03422) · [Rihtur Fullome](#t03423) · [Rocthar Bekesna](#t03424) · [Ronn Castekin](#t03425) · [Sragg Bloodheart](#t03426) · [Teydar](#t03427) · [Timvu](#t03428) · [Torin Krentar](#t03429) · [Tovax Vmar](#t03430) · [Trenon Callust](#t03431) · [Unmuz Tukore](#t03432) · [Vin Moltor](#t03433) · [Wellis Pestule](#t03434) · [Xeture Demiagar](#t03435) · [Zaen Kalystir](#t03436)

## T03437

**a dread corpse** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/a_dread_corpse.lua)

NPC candidates 45190

See the source for control flow or shared behavior.

## T03438

**a gelatinous cube** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/a_gelatinous_cube.lua)

NPC candidates 45183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/a_gelatinous_cube.lua#L8) corrosive, discarded, absorbs, body, item |

## T03405

**a sewer rat** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/45200.lua)

NPC candidates 45200

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/45200.lua#L8) squeaks, wanders |

## T03404

**a zombie** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/%23a_zombie.lua)

NPC candidates 45126

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/%23a_zombie.lua#L3) See source |
| event\_trade · 10 | A Tattered Note #18804 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/%23a_zombie.lua#L11) kill · hunt • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03439

**an investigator** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/an_investigator.lua)

NPC candidates 45093

**Inputs** · hail / too late

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/an_investigator.lua#L3) struggles, coughs, strong, move |
| event\_say · 4 | e.message:findi("too late") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/an_investigator.lua#L5) \[I am dead\] · Necromancers, Undead, Cursed, Helminth, Azibelle, Avenge, clutching, complete, powerful, justice, knights · request, hunt • depop\_with\_timer |
| event\_trade · 13 | Seal of Vegalys #2694 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/an_investigator.lua#L14) \[it was too late\] · Vegalys, Guard, Helminth, disappeared, overwhelmed, ambushed, feigned, stepped · conflict • unique\_spawn #Guard\_Helminth · 45005, 0, 0, -49, 378, -39, 128 • QuestReward Seal of Vegalys #2694 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03406

**Argyn Shieldstan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Argyn_Shieldstan.lua)

NPC candidates 45015

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Argyn_Shieldstan.lua#L3) Shrine, Bertoxxulous, business, grounds, become, sacred, grave |

## T03407

**Bait Masterson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bait_Masterson.lua)

NPC candidates 45094

**Inputs** · hail / blessing of prexus / donate \| donation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bait_Masterson.lua#L3) Most, conversing, strangers, activity, fishing, picture · question |
| event\_say · 4 | e.message:findi("blessing of prexus") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bait_Masterson.lua#L5) Prexus, Aye, Ocean, Lord, compelled, followed, peaceful, remember, fishing · request, question |
| event\_say · 6 | e.message:findi("donate") or e.message:findi("donation") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bait_Masterson.lua#L7) Rainkeeper, Prexus, Oceanlord, follows, greater, donate, temple, deity |
| event\_trade · 14 | Old Blue Tunic\* #13544 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bait_Masterson.lua#L15) Nice, Prexus, Unngh, enlightening, material, fishing, broken, feel · greeting • Faction Deepwater Knights #242 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward Snapped Pole #13922 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03408

**Beggar Wyllin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Beggar_Wyllin.lua)

NPC candidates 45115

**Inputs** · hail / rat king

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Beggar_Wyllin.lua#L3) dangerous, standards, beggar, person, among · greeting, standing |
| event\_say · 4 | e.message:findi("rat king") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Beggar_Wyllin.lua#L5) Rat, King, nonsense, child's, nothing, faerie, speak · question |

## T03409

**Bruax Grengar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua)

NPC candidates 45064

**Inputs** · hail / sorcerous arts / outfit and robe / cap / wristband / glove / boot / sleeve / pantaloon / robe / staff of the bloodsabers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L4) \[sorcerous arts / outfit and robe / Staff of the Bloodsabers\] · Bruax, Grengar, Bloodsabers, Staff, instructions, necromancers, practitioner, necromancer, acquiring · request, greeting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sorcerous arts") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L6) Enchantment, Magery, Wizardry, Plague, Bringer, Shadowknights, Necromancers, Bertoxxulous, blacksmiths, necromancy, proclaimed, uneducated, sorcerers |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("outfit and robe") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L8) \[scourge sorcerer cap / scourge sorcerer wristband / scourge sorcerer gloves / scourge sorcerer boots / scourge sorcerer sleeves / scourge sorcerer pantaloons / scourge sorcerer robe\] · pantaloons, materials, wristband, clothing, crafting · question • SummonCursorItem Curing Kit #17125 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L11) \[silk thread\] · Scourge, Sorcerer, Cap, Curing, Kit, Tattered, Pattern, components, necessary, combine, klicnik, require • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("wristband") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L14) \[silk thread\] · Scourge, Sorcerer, Wristband, Curing, Kit, Tattered, Pattern, components, necessary, combine, klicnik, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L17) \[silk thread\] · Scourge, Sorcerer, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, whiskers, combine, klicnik • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L20) \[silk thread\] · Scourge, Sorcerer, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, combine, klicnik, require • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L23) \[silk thread\] · Scourge, Sorcerer, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, klicnik, require • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("pantaloon") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L26) \[silk thread\] · Scourge, Sorcerer, Pantaloons, Curing, Kit, Tattered, Leggings, Pattern, components, necessary, combine, klicnik, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("robe") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L29) \[silk thread\] · Scourge, Sorcerer, Robe, Curing, Kit, Tattered, Pattern, components, necessary, whiskered, combine, klicnik • SummonCursorItem Tattered Robe Pattern #11395 |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("staff of the bloodsabers") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L32) Staff, Bloodsabers, Bertoxxulous, Plague, Lord, Order, Three, Antonius, Bayle, Qeynos, Knights, Thunder, Priests, Life · request, directions |
| event\_say · 34>35 | otherwise → e.message:findi("hail") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L36) Bruax, Grengar, Bloodsabers, necromancers, necromancer, sorcerous, practice, training · greeting · variable |
| event\_trade · 44 | Larkin Tolman's Head #20204 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L45) Bloodsabers, Qeynos, Catacombs, Rough, Bloodsaber, Staff, Giant, King, Snake, Skin, Gnoll, Fangs, Fire, Beetle · request, gratitude • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Rough Bloodsaber Staff #20203 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 52 | Gnoll Fang #13915 + Rough Bloodsaber Staff #20203 + Giant King Snake Skin #19946 + Giant Fire Beetle Eye #13251 | [L53 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Bruax_Grengar.lua#L53) Staff, Bloodsabers, Scourge, Sorcerer, attaches, fashions, disease, fixture, secures • Faction Bloodsabers #221 5 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -1 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Staff of the Bloodsabers #20264 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03410

**Commander Kane** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua)

NPC candidates 45012

**Inputs** · hail / bloodsabers / new information / shrine of bertoxxulous / antonius / milea / nerissa / the disease is spreading / going home / going to Highpass

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L3) Commander, Qeynos, Guard, mistaken, sewers, quite, sadly, speak · question |
| event\_say · 4 | e.message:findi("bloodsabers") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L5) \[new information\] · Bloodsabers, information, rewarded, emperor, seeking, future · question |
| event\_say · 6 | e.message:findi("new information") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L7) Guard, Temple, Life, Hall, Thunder, Every, Plains, Karana, Lone, Bloodsabers, experienced, mccluskey, contests, fleetest |
| event\_say · 8 | e.message:findi("shrine of bertoxxulous") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L9) Shrine, Bertoxxulous, confidential, immediately, information, pertaining, accursed · request, directions |
| event\_say · 10 | e.message:findi("antonius") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L11) Antonius, Bayle, Brother, Qeynos, Freeport, Emperor, Kane, possibly, control, stretch, empire, person |
| event\_say · 12 | e.message:findi("milea") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L13) Milea, Clothspinner, Unfortunately, warrior, become, chose, flame, fine |
| event\_say · 14 | e.message:findi("nerissa") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L15) innocent, sweet, care, eyes, girl |
| event\_say · 16>17 | e.message:findi("the disease is spreading") → not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L18) \[going to Highpass / going home\] · Highpass, sending, finest, friend, s'ragg, feel · question |
| event\_say · 20 | e.message:findi("going home") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L21) strength, cowards, someone, shrine, send |
| event\_say · 22>23 | e.message:findi("going to Highpass") → not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L24) Barn, Bloodstone, Golden, Rooster, Time, instructions, destination, essence, package, bottle · request • SummonCursorItem Blackburrow Stout #13130 |
| event\_trade · 33 | Bayle List I #18808 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L34) Work, You'd, payment, returns, friend, parts, best • Faction Kane Bayle #273 100 • Faction Corrupt Qeynos Guards #230 50 • Faction Guards of Qeynos #262 -15 • Faction Antonius Bayle #219 -10 • Faction Bloodsabers #221 15 • QuestReward none · XP 500 · coin 0c 3s 3g 0p |
| event\_trade · 41 | Bayle List II #18809 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Commander_Kane.lua#L42) Soon, Antonius, Plaguebringer, exterminated, antonius', roaches, agents, veins · gratitude • Faction Kane Bayle #273 100 • Faction Corrupt Qeynos Guards #230 50 • Faction Guards of Qeynos #262 -15 • Faction Antonius Bayle #219 -10 • Faction Bloodsabers #221 15 • QuestReward none · XP 500 · coin 0c 3s 3g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03402

**Corrupt Guard Helminth** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/%23Corrupt_Guard_Helminth.lua)

NPC candidates 45006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | unique\_spawn #a\_sepsis\_rat · 45009, 0, 0, -130, 425, -36, 0 |
| event\_death · - | — | unique\_spawn #sepsis\_rat · 45010, 0, 0, -130, 455, -36, 128 |
| event\_death · - | — | unique\_spawn #Azibelle\_Spavin · 45011, 0, 0, -270, 441, -38, 64 |

## T03411

**Garuc Anehm** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua)

NPC candidates 45069

**Inputs** · Hail / new to the shrine / young shadowknight / loathe paladins / commander kane / common goal / on duty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("Hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L4) \[new to the shrine\] · Shrine, Bertoxxulous, remember, welcome, appear, seeing · greeting |
| event\_say · 2>5 | e.message:findi("Hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L6) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 8>9 | e.message:findi("new to the shrine") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L10) \[young shadowknight\] · New, Bertoxxulous, bertoxxulous', shadowknight, presently, carried, certain · conflict, question |
| event\_say · 8>11 | e.message:findi("new to the shrine") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L12) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 14>15 | e.message:findi("young shadowknight") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L16) \[loathe paladins\] · Priests, Life, Lord, Bertoxxulous, Temple, extermination, paladins, threaten, paladin, supreme · question |
| event\_say · 14>17 | e.message:findi("young shadowknight") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L18) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 20>21 | e.message:findi("loathe paladins") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L22) \[Commander Kane\] · Qeynos, Hall, Thunder, Temple, Life, Destroy, Order, Commander, Kane, inferior, paladins, knights, bounty, either · request, hunt |
| event\_say · 20>23 | e.message:findi("loathe paladins") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L24) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 26>27 | e.message:findi("commander kane") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L28) \[common goal / on duty\] · Kane, Bayle, Commander, Qeynos, Guard, Bloodsabers, Bloodsaber, advantageous, information, befriend, assists, common |
| event\_say · 26>29 | e.message:findi("commander kane") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L30) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 32>33 | e.message:findi("common goal") → player:GetFactionValue(NPC) \>= 0 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L34) Kane, Bayle, Antonius, Bertoxxulous, deforming, overthrow, diseased, spitting, eternal · conflict |
| event\_say · 32>35 | e.message:findi("common goal") → otherwise | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L36) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 38>39 | e.message:findi("on duty") → player:GetFactionValue(NPC) \>= 0 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L40) Kane, Qeynos, gatehouse, quartered, shrine, within, found |
| event\_say · 38>41 | e.message:findi("on duty") → otherwise | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L42) Bloodsabers, begone, place, dead, lair · standing |
| event\_trade · 50 | player:GetFactionValue(NPC) \>= 0 and Hurrieta's Bloody Dress #13134 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L51) Hahaha, Qeynos, Maybe, Guards, certainly, respected, actually, citizen, killed · hunt • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward pool Rat's Foot Necklace #1053 \| Patchwork Tunic #2104 \| Patchwork Cloak #2106 \| Patchwork Sleeves #2108 \| Patchwork Pants #2111 \| Patchwork Boots #2112 \| Rat Shaped Ring #13301 \| Spell: Invisibility vs Undead #15235 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 59 | player:GetFactionValue(NPC) \>= 0 and Busted Prayer Beads #13908 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L60) Brother, Trintle, Priests, Life, killed, within, fool, mole · conflict • Faction Bloodsabers #221 -50 • Faction Guards of Qeynos #262 7 • Faction Opal Darkbriar #296 -5 • Faction Priests of Life #341 12 • Faction Corrupt Qeynos Guards #230 -1 • attack player.Name |
| event\_trade · 69 | player:GetFactionValue(NPC) \>= 0 and Prayer Beads #13296 | [L70 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L70) Fine, disease, greater, become, shrine, spread · request • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward pool Rat's Foot Necklace #1053 \| Small Patchwork Tunic #2116 \| Small Tattered Gloves #2122 \| Rusty Short Sword #5013 \| Rusty Axe #5014 \| Rusty Broad Sword #5016 \| Rusty Two Handed Sword #5023 \| Rusty Mace #6011 \| Torch #13002 \| Wooden Flute #13001 \| Rat Shaped Ring #13301 \| Wrist Pouch #17001 · XP 500 · coin 0c 0s 0g 0 |
| event\_trade · 79 | player:GetFactionValue(NPC) \>= 0 and Order of Thunder #13287 | [L80 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Garuc_Anehm.lua#L80) Fine, disease, greater, become, shrine, spread · request • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward pool Rat's Foot Necklace #1053 \| Small Patchwork Tunic #2116 \| Small Tattered Gloves #2122 \| Rusty Short Sword #5013 \| Rusty Axe #5014 \| Rusty Broad Sword #5016 \| Rusty Two Handed Sword #5023 \| Rusty Mace #6011 \| Torch #13002 \| Wooden Flute #13001 \| Rat Shaped Ring #13301 \| Wrist Pouch #17001 · XP 500 · coin 0c 0s 0g 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03412

**Gelatinous Cube** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Gelatinous_Cube.lua)

NPC candidates 45027

See the source for control flow or shared behavior.

## T03403

**Guard Helminth** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/%23Guard_Helminth.lua)

NPC candidates 45005

**Inputs** · hail / investigator \| dead / vegalys sent me / ready to complete the mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/%23Guard_Helminth.lua#L3) immediately, belong, leave, place, safe · standing, question |
| event\_say · 4 | e.message:findi("investigator") and e.message:findi("dead") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/%23Guard_Helminth.lua#L5) Vegalys, difficult, enemies, managed, defeat, match · hunt, question |
| event\_say · 6 | e.message:findi("vegalys sent me") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/%23Guard_Helminth.lua#L7) Vegalys, Prove, progress, believe, check, sent · question |
| event\_say · 8 | e.message:findi("ready to complete the mission") | unique\_spawn #Corrupt\_Guard\_Helminth · 45006, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn a\_necromancer · 45007, 0, 0, -49, 410, -38, 128 • unique\_spawn a\_rotting\_sentry · 45008, 0, 0, -49, 330, -38, 0 • depop |
| event\_trade · 19 | Seal of Vegalys #2694 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/%23Guard_Helminth.lua#L20) \[ready to complete the mission\] · Vegalys, Azibelle, complete, certain, mission, hiding, ready · question • QuestReward Seal of Vegalys #2694 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03413

**Illie Roln** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Illie_Roln.lua)

NPC candidates 45076

**Inputs** · hail / gauntlet / boot / bracer / helm / greave / vambrace / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Illie_Roln.lua#L3) Plague, Bringer, greatest, blessed, healthy, appear, gifts · question · variable |
| event\_say · 4 | e.message:findi("gauntlet") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Illie_Roln.lua#L5) \[forge\] · Water, Flask, Gauntlet, Mold, Crude, Iron, Gauntlets, Ruined, Wolf, Pelt, Gnoll, Finger, Bones, Mail • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 7 | e.message:findi("boot") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Illie_Roln.lua#L8) \[forge\] · Water, Flask, Boot, Mold, Crude, Iron, Boots, Ruined, Wolf, Pelts, Gnoll, Foot, Bones, Mail • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 10 | e.message:findi("bracer") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Illie_Roln.lua#L11) \[forge\] · Water, Flask, Crude, Bracer, Mold, Iron, Ruined, Wolf, Pelt, Gnoll, Ulna, Bone, Mail, Assembly • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 13 | e.message:findi("helm") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Illie_Roln.lua#L14) \[forge\] · Scourge, Warrior, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Wolf, Pelt, Gnoll, Skull, Mail • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 16 | e.message:findi("greave") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Illie_Roln.lua#L17) \[forge\] · Water, Flask, Crude, Greaves, Mold, Iron, Low, Quality, Wolf, Pelts, Gnoll, Tibia, Mail, Assembly • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 19 | e.message:findi("vambrace") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Illie_Roln.lua#L20) \[forge\] · Water, Flask, Crude, Vambrace, Mold, Iron, Vambraces, Low, Quality, Wolf, Pelt, Gnoll, Humerus, Bones • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 22 | e.message:findi("breastplate") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Illie_Roln.lua#L23) \[forge\] · Water, Flask, Crude, Breastplate, Mold, Iron, Medium, Quality, Wolf, Pelt, Gnoll, Sternum, Ribcage, Mail • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_trade · 31 | Note to Illie Roln #20205 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Illie_Roln.lua#L32) \[Gauntlets of the Scourge Warrior / Boots of the Scourge Warrior / Bracer of the Scourge Warrior / Helm of the Scourge Warrior / Greaves of the Scourge Warrior / Vambraces of the Scourge Warrior / Breastplate of the Scourge Warrior\] · Bloodsabers, Mail, Assembly, Kit, Gauntlets, Scourge, Warrior, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate, construction · directions, question • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Sharp Scourge Warrior Broadsword #20177 + Giant King Snake Skin #19946 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Illie_Roln.lua#L35) Excellent, Use, further, mission, sword, work • QuestReward Scourge Warrior Broadsword #20262 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03414

**Kurne Rextula** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua)

NPC candidates 45066

**Inputs** · hail / pets / drosco / compromise / new task / retrieve the commander / Irontoe Brigade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L3) \[pets\] · Lord, Bertoxxulous, encounter, diseased, service, welcome, order · greeting, question |
| event\_say · 4 | e.message:findi("pets") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L5) \[Drosco\] · Drosco, erratically, catacombs, guardians, behaving, skeleton |
| event\_say · 6 | e.message:findi("drosco") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L7) \[compromise the shrine's location\] · Drosco, Knights, Thunder, Temple, Life, apprehended, eradication, compromise, assisting, location |
| event\_say · 8>9 | e.message:findi("compromise") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L10) Karana's, interferes, resonance, sometimes, believe, control · request, hunt, directions |
| event\_say · 8>11 | e.message:findi("compromise") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L12) While, Bloodsabers, Bertoxxulous, contributions, information, appreciate, trusted, cause · gratitude |
| event\_say · 8>13 | e.message:findi("compromise") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L14) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 16>17 | e.message:findi("new task") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L18) \[retrieve the commander\] · Lord, Grimrot, Plains, Karana, Qeynos, Bloodsaber, attempting, commander, retrieve, working, attack · directions, conflict |
| event\_say · 16>19 | e.message:findi("new task") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L20) While, Bloodsabers, Bertoxxulous, contributions, information, appreciate, trusted, cause · gratitude |
| event\_say · 16>21 | e.message:findi("new task") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L22) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 24>25 | e.message:findi("retrieve the commander") → player:GetFactionValue(NPC) \>= 100 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L26) \[Irontoe Brigade\] · Sir, Lucan, Freeport, Field, Marshal, Ralem, Anrey, Rivervale, Commander, Kane, Bayle, Trumpy, Irontoe, Brigade · request, hunt |
| event\_say · 24>27 | e.message:findi("retrieve the commander") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L28) While, Bloodsabers, Bertoxxulous, contributions, information, appreciate, trusted, cause · gratitude |
| event\_say · 24>29 | e.message:findi("retrieve the commander") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L30) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 32>33 | e.message:findi("Irontoe Brigade") → player:GetFactionValue(NPC) \>= 100 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L34) Irontoe, Brigade, Kaladim, Fish's, Bar, Qeynos, Trumpy, dangerous, disbanded, legendary, military, quarters · directions |
| event\_say · 32>35 | e.message:findi("Irontoe Brigade") → player:GetFactionValue(NPC) \>= 0 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L36) While, Bloodsabers, Bertoxxulous, contributions, information, appreciate, trusted, cause · gratitude |
| event\_say · 32>37 | e.message:findi("Irontoe Brigade") → otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L38) Bloodsabers, begone, place, dead, lair · standing |
| event\_trade · 45 | player:GetFactionValue(NPC) \>= 100 and A Sealed Letter #18805 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L46) \[new task\] · collection, quickly, assist, betray, shrine • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward pool Belt Pouch #17002 \| Spell: Siphon Strength #15343 · XP 1000 · coin 0c math.random(5)s 0g 0p |
| event\_trade · 53 | player:GetFactionValue(NPC) \>= 100 and Dwarf Head #12136 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L54) Incredible, Qeynos, Presto, Lord, Grimrot, Plains, Karana, eventually, skeletons, somewhere, greatest, warriors · request, standing • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Dwarf Skull #12137 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 61 | player:GetFaction(NPC) \> 4 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Kurne_Rextula.lua#L62) thanks, guess, quite · gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |

## T03415

**Lyris Moonbane** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Lyris_Moonbane.lua)

NPC candidates 45090

**Inputs** · assignment / goblin source / green river sludge / portion of an experimental nature / deliver

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("assignment") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Lyris_Moonbane.lua#L3) \[goblin..source / green river sludge / portion of an experimental nature\] · 4, You'll, experimental, substances, portions, combine, friends · request, trade |
| event\_say · 4 | e.message:findi("goblin source") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Lyris_Moonbane.lua#L5) Antonica, Sepent, Spine, concentrated, conditions, menagerie, practices, substance · directions |
| event\_say · 6 | e.message:findi("green river sludge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Lyris_Moonbane.lua#L7) Oggok, Greenblood, Down, Bertoxxulous, sanitation, substances, assuredly, blessings, hibernate |
| event\_say · 8 | e.message:findi("portion of an experimental nature") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Lyris_Moonbane.lua#L9) Freeport, Driana, Poxsbourne, Obey, substance, actually, complete, studying, portion · request, directions |
| event\_say · 10 | e.message:findi("deliver") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Lyris_Moonbane.lua#L11) You'll, organisms, substance, whatever, yourself, contact · directions, gratitude, standing |
| event\_trade · 18 | Blood Stained Note #18721 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Lyris_Moonbane.lua#L19) Plaguebringer, Norrath, Brother, Bruax, amassing, diseased, soldiers, quietly, shadows · directions, question • Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 • QuestReward Dark Stained Purple Robe\* #13552 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 26 | Heavy Locked Chest #1792 | [L27 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Lyris_Moonbane.lua#L27) \[assignment\] · necromancer, assignment, carefully, revealing, admiring · trade, question · variable • QuestReward Thick Glass Jar #17060 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Sealed Jar #1795 | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Lyris_Moonbane.lua#L30) \[deliver\] · containing, disgusting, substance, childish, likeness · request • QuestReward Harbinger of Bertoxxulous #1799 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03416

**Malka Rale** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Malka_Rale.lua)

NPC candidates 45002

**Inputs** · hail / hanns / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Malka_Rale.lua#L3) Whew, Hanns, thought, hanns', really, sewers, goons |
| event\_say · 4 | e.message:findi("hanns") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Malka_Rale.lua#L5) Hanns, Circle, Unseen, Hands, catacombs, reacquire, stealing, stinking, managed |
| event\_say · 6 | e.message:findi("help") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Malka_Rale.lua#L7) Vilnius, West, Karana, Last, While, Circle, Qeynos, slimehole, thinking, trusting, careful, delayed · request, directions, warning, standing • SummonCursorItem Stanos' Pouch #28014 |

## T03417

**Neab** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Neab.lua)

NPC candidates 45084

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Neab.lua#L3) belong, sharks, picky · variable |

## T03418

**Nomaria Doseniar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Nomaria_Doseniar.lua)

NPC candidates 45086

**Inputs** · hail / wish.\* serve / or not

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Nomaria_Doseniar.lua#L4) Qeynos, Shrine, Bertoxxulous, Lord, Disease, disciples, outsmart, yourself, welcome, filled · greeting, question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Nomaria_Doseniar.lua#L6) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 8>9 | e.message:findi("wish.\* serve") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Nomaria_Doseniar.lua#L10) Aye, Treefolk, Jaggedpine, Antonius, Bayle, Bayle's, Gharin, intercept, messenger, necessary, requests, certain · request, directions |
| event\_say · 8>11 | e.message:findi("wish.\* serve") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Nomaria_Doseniar.lua#L12) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 14>15 | e.message:findi("or not") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Nomaria_Doseniar.lua#L16) Begone, providing, business, amongst, courage, cowards · standing |
| event\_say · 14>17 | e.message:findi("or not") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Nomaria_Doseniar.lua#L18) Bloodsabers, begone, place, dead, lair · standing |
| event\_trade · 26 | A Sealed Letter #18807 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Nomaria_Doseniar.lua#L27) Anara, Jaggedpine, Treefolk, Qeynos, questions, te'anara, forged, guards, plague · request • Faction Bloodsabers #221 50 • Faction Guards of Qeynos #262 -7 • Faction Opal Darkbriar #296 5 • Faction Priests of Life #341 -12 • Faction Corrupt Qeynos Guards #230 2 • QuestReward A Sealed Letter #18806 · XP 100 · coin 0c math.random(10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03419

**Omorb** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Omorb.lua)

NPC candidates 45004

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Omorb.lua#L3) Omorb, mistake, didn't, crush, lucky |

## T03420

**Perkon Malok** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Perkon_Malok.lua)

NPC candidates 45083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Blood Stained Note #18850 | Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 • QuestReward Stained Purple Robe\* #13595 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03421

**Reania Jukle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Reania_Jukle.lua)

NPC candidates 45082

**Inputs** · hail / what is the ink of the dark / find the ink of the dark \| find your own supply

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Reania_Jukle.lua#L3) greeting, question · variable |
| event\_say · 4 | e.message:findi("what is the ink of the dark") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Reania_Jukle.lua#L5) Ink, Dark, Sorry, requested, everyday, remember, keeping, someone · directions, question |
| event\_say · 6 | e.message:findi("find the ink of the dark") or e.message:findi("find your own supply") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Reania_Jukle.lua#L7) Tempt, cooperate, scribe, blood, dark, vial · request, conflict • SummonCursorItem Empty Ink Vial #10626 |
| event\_trade · 15 | Blood Stained Note #18851 | Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 • QuestReward Dirty Purple Robe\* #13596 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03422

**Riggin Vix** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Riggin_Vix.lua)

NPC candidates 45085

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Riggin_Vix.lua#L3) Watch, characters, careful, eastern, members, strange · warning · variable |

## T03423

**Rihtur Fullome** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rihtur_Fullome.lua)

NPC candidates 45087

**Inputs** · hail / soldier / nerissa / plan

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rihtur_Fullome.lua#L4) \[soldier\] · increased, citizens, defenses, scarred, soldier · greeting · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rihtur_Fullome.lua#L6) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 8>9 | e.message:findi("soldier") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rihtur_Fullome.lua#L10) \[Nerissa\] · Commander, Kane, Bayle, Don't, Nerissa, officer, soldier, supreme, black, heart · standing |
| event\_say · 8>11 | e.message:findi("soldier") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rihtur_Fullome.lua#L12) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 14>15 | e.message:findi("nerissa") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rihtur_Fullome.lua#L16) \[plans\] · Nerissa, Clothspinner, Kane's, Qeynos, Kane, believe, venture, allied, church, friend |
| event\_say · 14>17 | e.message:findi("nerissa") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rihtur_Fullome.lua#L18) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 20>21 | e.message:findi("plan") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rihtur_Fullome.lua#L22) Nerissa, Kane, Milea, Clothspinner, Milea's, operations, suspicions, protected, attempt, someone · request, hunt, directions, gratitude, conflict |
| event\_say · 20>23 | e.message:findi("plan") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rihtur_Fullome.lua#L24) While, Bloodsabers, Bertoxxulous, contributions, information, appreciate, trusted, cause · gratitude |
| event\_say · 20>25 | e.message:findi("plan") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rihtur_Fullome.lua#L26) Bloodsabers, begone, place, dead, lair · standing |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 100 and Monogrammed Cloth #13302 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rihtur_Fullome.lua#L35) Milea, Hall, Steel, Knights, Truth, Plains, Karana, prestigious, fertilizes, fitting, flowers, better · gratitude • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03424

**Rocthar Bekesna** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rocthar_Bekesna.lua)

NPC candidates 45080

**Inputs** · hail / new warrior / learn to defend / small task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rocthar_Bekesna.lua#L4) \[new warrior\] · Bloodsabers, training, warrior, banter, little, unless |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("new warrior") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rocthar_Bekesna.lua#L6) \[learn to defend\] · You've, Bertoxxulous, Plague, Bringer, Antonius, Bayle, Rodcet, Nife, Karana, Qeynos, Catacombs, Guards, devotion, discover |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("learn to defend") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rocthar_Bekesna.lua#L8) \[small task\] · Illie, Roln, outfitted, properly, yourself, return, useful · request • SummonCursorItem Note to Illie Roln #20205 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("small task") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rocthar_Bekesna.lua#L11) Priests, Life, Knights, Thunder, Qeynos, Plains, Karana, Truth, Freeport, Antonica, Bloodsabers, Bloodsaber, Lukas, Hergo · request, directions |
| event\_say · 13>14 | otherwise → e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rocthar_Bekesna.lua#L15) Bloodsabers, training, warrior, banter, little, unless |
| event\_trade · 22 | Blood Stained Note #18853 | Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 • QuestReward Ruined Training Tunic\* #13598 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Lukas Hergo's Head #20175 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Rocthar_Bekesna.lua#L30) Rusty, Scourge, Warrior, Broadsword, Tarnished, Sword, Giant, King, Snake, Skin, Illie, Roln, sharpening, unfamiliar · request, gratitude · variable • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 -1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Rusty Scourge Warrior Broadsword #20176 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03425

**Ronn Castekin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Ronn_Castekin.lua)

NPC candidates 45124

See the source for control flow or shared behavior.

## T03426

**Sragg Bloodheart** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Sragg_Bloodheart.lua)

NPC candidates 45091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Sragg_Bloodheart.lua#L2) Tovax, Enjoy, suffering, eternal, excuses, hear, pain |
| event\_trade · 9 | Stained Cloth Note #18706 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Sragg_Bloodheart.lua#L10) Plaguebringer, Unmuz, Begone, another, soldier, plenty, he'll, army · standing • Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 • QuestReward Ruined Training Tunic\* #13598 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 17 | A Sealed Letter #18802 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Sragg_Bloodheart.lua#L18) Hmm, Tovax, Bertoxxulous, Bloodsabers, disappointing, brought, loyalty, excuse, failed · question • Faction Bloodsabers #221 50 • Faction Guards of Qeynos #262 -7 • Faction Opal Darkbriar #296 5 • Faction Priests of Life #341 -12 • Faction Corrupt Qeynos Guards #230 2 • QuestReward Potion of Light Healing #14007 · XP 100 · coin 0c 0s 0g 0p • unique\_spawn Tovax\_Vmar · 45040, 0, 0, -321, 415, -38, 64 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03427

**Teydar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Teydar.lua)

NPC candidates 45044

**Inputs** · hail / decrepit sheath

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Teydar.lua#L5) Teydar, shadowknight, scabbards, suitable, another, fashion · greeting · variable |
| event\_say · 6 | e.message:findi("decrepit sheath") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Teydar.lua#L7) Nearly, difficulty, impossible, difficult, enchanted, contents · request, trade |
| event\_trade · 14>15 | player:GetFactionValue(NPC) \>= -88 → Drake Spine #14372 + Decrepit Hide #14371 + Enchanted Platinum Bar #16507 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Teydar.lua#L16) shadowknights, perfect, saddens, course, effort • Faction Truespirit #404 5 • QuestReward Decrepit Sheath #14366 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03428

**Timvu** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Timvu.lua)

NPC candidates 45205

**Inputs** · hail / circle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Timvu.lua#L8) ground, picks |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Timvu.lua#L16) \[the Circle\] · Circle, dangerous, enemies, escape, finish, sharks · question |
| event\_say · 17 | e.message:findi("circle") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Timvu.lua#L18) Circle, Unseen, Hands, course · question • Faction Circle of Unseen Hands #223 -5 |

## T03429

**Torin Krentar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Torin_Krentar.lua)

NPC candidates 45074

**Inputs** · hail / gauntlet / boot / bracer / helm / greaves / vambrace / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Torin_Krentar.lua#L5) otherworldly, watching, young, dead, gaze · question |
| event\_say · 6 | e.message:findi("gauntlet") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Torin_Krentar.lua#L7) Water, Flask, Gauntlet, Mold, Crude, Iron, Gauntlets, Large, King, Snake, Skin, Gnoll, Finger, Bones • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 9 | e.message:findi("boot") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Torin_Krentar.lua#L10) Water, Flask, Boot, Mold, Crude, Iron, Boots, Large, King, Snake, Skins, Gnoll, Foot, Bones • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 12 | e.message:findi("bracer") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Torin_Krentar.lua#L13) Water, Flask, Crude, Bracer, Mold, Iron, Large, King, Snake, Skin, Gnoll, Ulna, Bone, Mail • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 15 | e.message:findi("helm") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Torin_Krentar.lua#L16) Water, Flask, Crude, Helm, Mold, Iron, Large, King, Snake, Skin, Gnoll, Skull, Mail, Assembly • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 18 | e.message:findi("greaves") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Torin_Krentar.lua#L19) Water, Flask, Crude, Greaves, Mold, Iron, Giant, King, Snake, Skins, Gnoll, Tibia, Mail, Assembly • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 21 | e.message:findi("vambrace") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Torin_Krentar.lua#L22) Water, Flask, Crude, Vambrace, Mold, Iron, Vambraces, Giant, King, Snake, Skin, Gnoll, Humerus, Bones • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 24 | e.message:findi("breastplate") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Torin_Krentar.lua#L25) Water, Flask, Crude, Breastplate, Mold, Iron, Giant, King, Snake, Skin, Gnoll, Sternum, Ribcage, Mail • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_trade · 33 | Note to Torin Krentar #20207 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Torin_Krentar.lua#L34) \[Gauntlets / Boots / Bracer / Helm / Greaves / Vambraces / Breastplate\] · Bertoxxulous, Plague, Lord, Bloodsabers, Norrath, Mail, Assembly, Kit, Gauntlets, Pestilence, Priests, Boots, Bracer, Helm · directions, question • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 36 | Refined Bloodsaber Mace #20199 + Giant King Snake Skin #19946 | [L37 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Torin_Krentar.lua#L37) Wield, substance, fashions, polishes, disease, strange • Faction Bloodsabers #221 5 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 -1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Pestilence Priest Mace #20261 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03430

**Tovax Vmar** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Tovax_Vmar.lua)

NPC candidates 45040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Tovax", 10000 |
| event\_timer · 6 | e.timer == "Tovax" | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Tovax_Vmar.lua#L7) Huh, Bertoxxulous, s'ragg, save · question • signal Sragg\_Bloodheart · 45091, 1 • stop\_timer "Tovax" |

## T03431

**Trenon Callust** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Trenon_Callust.lua)

NPC candidates 45081

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Blood Stained Note #18852 | Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 • QuestReward Dark Purple Robe\* #13597 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03432

**Unmuz Tukore** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Unmuz_Tukore.lua)

NPC candidates 45067

**Inputs** · hail / training as a shadowknight / suit of armor / pressing matter / enemies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Unmuz_Tukore.lua#L4) \[training as a Shadowknight\] · Unmuz, Tukore, Scourge, Knight, Bloodsabers, Shadowknight, eagerness, guidance, training, naivety, seeking |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("training as a shadowknight") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Unmuz_Tukore.lua#L6) \[suit of armor / enemies\] · Scourge, Knights, Bloodsabers, Bertoxxulous, Plague, Lord, knowledgeable, shadowknights, discipline, devotion, training |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("suit of armor") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Unmuz_Tukore.lua#L8) \[pressing matter\] · Wellis, Pestule, obtaining, outfitted, pressing, properly, assist · request • SummonCursorItem Note to Wellis Pestule #20206 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("pressing matter") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Unmuz_Tukore.lua#L11) Knights, Thunder, Karana, Storm, Lord, Bloodsabers, Qeynos, Antonius, Bayle, Plague, Grennet, Stormhands, Bloodsaber, Knight · request, directions |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("enemies") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Unmuz_Tukore.lua#L13) Knights, Thunder, Priests, Life, Antonius, Bayle, Plague, Lord, Instead, Qeynos, Guards, Bloodsabers, allegiance, catacombs |
| event\_say · 15>16 | otherwise → e.message:findi("hail") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Unmuz_Tukore.lua#L17) Unmuz, Tukore, Scourge, Knight, Bloodsabers, Shadowknight, eagerness, guidance, training, naivety, seeking |
| event\_trade · 25 | Grennet Stormhand's Head #20186 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Unmuz_Tukore.lua#L26) Excellent, Knights, Thunder, Bloodsabers, Rusty, Scourge, Knight, Saber, Tarnished, Giant, King, Snake, Skin, Wellis · request • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Rusty Scourge Knight Saber #20187 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03433

**Vin Moltor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Vin_Moltor.lua)

NPC candidates 45111

**Inputs** · hail / paw / ring / father

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Vin_Moltor.lua#L3) Heh, Leave, burrp · standing, question |
| event\_say · 4 | e.message:findi("paw") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Vin_Moltor.lua#L5) Paw, Yeah, Its, Bottle, Kalish, Two, Three, Gold, Pie, Rat, Ear, Bottles, Eat, price · trade, question |
| event\_say · 6 | e.message:findi("ring") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Vin_Moltor.lua#L7) \[father\] · Rings, anything, anywhere, prob'ly, father, lost · question |
| event\_say · 8 | e.message:findi("father") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Vin_Moltor.lua#L9) Antonica, Odus, traveled, father, though, drunk, loser |
| event\_trade · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Vin_Moltor.lua#L15) Kalish, bottles, trying, cheat, three, i'll · request, question |
| event\_trade · 17 | Bottle of Kalish #13016 + Bottle of Kalish #13016 + Bottle of Kalish #13016 + Rat Ear Pie #13192 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Vin_Moltor.lua#L18) Vin, Kalish, Mmmm, Rat, Ear, Pie, Huh, Paw, Hope, brings, ol'vin, drink, sweet, dear · question • QuestReward Severed Paw #17014 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03434

**Wellis Pestule** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua)

NPC candidates 45075

**Inputs** · hail / gauntlet / boot / bracer / helm / greave / vambrace / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua#L3) Plague, Bringer, Wellis, faithful, servants, bestows, aroma, death · directions, conflict, question |
| event\_say · 4 | e.message:findi("gauntlet") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua#L5) \[forge\] · Water, Flask, Gauntlet, Mold, Crude, Iron, Gauntlets, Ruined, Wolf, Pelt, Decaying, Finger, Bones, Mail • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 7 | e.message:findi("boot") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua#L8) \[forge\] · Water, Flask, Boot, Mold, Crude, Iron, Boots, Ruined, Wolf, Pelts, Decaying, Foot, Bones, Mail • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 10 | e.message:findi("bracer") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua#L11) \[forge\] · Water, Flask, Crude, Bracer, Mold, Iron, Ruined, Wolf, Pelt, Decaying, Ulna, Bone, Mail, Assembly • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 13 | e.message:findi("helm") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua#L14) \[forge\] · Water, Flask, Crude, Helm, Mold, Iron, Ruined, Wolf, Pelt, Decaying, Skull, Mail, Assembly, Kit • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 16 | e.message:findi("greave") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua#L17) \[forge\] · Water, Flask, Crude, Greaves, Mold, Iron, Low, Quality, Wolf, Pelts, Decaying, Tibia, Mail, Assembly • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 19 | e.message:findi("vambrace") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua#L20) \[forge\] · Water, Flask, Crude, Vambrace, Mold, Iron, Vambraces, Low, Quality, Wolf, Pelt, Decaying, Humerus, Bones • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 22 | e.message:findi("breastplate") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua#L23) \[forge\] · Water, Flask, Crude, Breastplate, Mold, Iron, Medium, Quality, Wolf, Pelt, Decaying, Sternum, Ribcage, Mail • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_trade · 31 | Note to Wellis Pestule #20206 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua#L32) \[Gauntlets of the Scourge Knight / Boots of the Scourge Knight / Bracer of the Scourge Knight / Helm of the Scourge Knight / Greaves of the Scourge Knight / Vambraces of the Scourge Knight / Breastplate of the Scourge Knight\] · Bloodsabers, Scourge, Knight, Mail, Assembly, Kit, Gauntlets, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate, construction · greeting, question • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Sharp Scourge Knight Saber #20188 + Giant King Snake Skin #19946 | [L35 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua#L35) Wellis, Pestule, substance, fashions, polishes, sharpens, strange · conflict • [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Wellis_Pestule.lua#L36) Knight, Bloodsabers, Disease, spread, weapon, fine • QuestReward Scourge Knight Saber #20260 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03435

**Xeture Demiagar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua)

NPC candidates 45089

**Inputs** · hail / serve his will / enemies / further instruction

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3>4 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") → player:GetFactionValue(NPC) \>= -500 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L5) \[serve his will\] · Temple, Bertoxxulous, Plague, Lord, Bloodsabers, appeasing, interrupt, training, defense, assist · standing |
| event\_say · 2>3>6 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") → otherwise | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L7) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 2>9>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("serve his will") → player:GetFactionValue(NPC) \>= -500 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L11) \[enemies\] · Plague, Lord, First, Torin, Krentar, destructive, surrounded, destroyed, spreading, instruct · request • SummonCursorItem Note to Torin Krentar #20207 |
| event\_say · 2>9>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("serve his will") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L14) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 2>16>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("enemies") → player:GetFactionValue(NPC) \>= -500 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L18) \[further instruction\] · Antonius, Bayle, Knights, Thunder, Storm, Lord, Karana, Temple, Life, Prime, Healer, Rodcet, Nife, Qeynos · request |
| event\_say · 2>16>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("enemies") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L20) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 2>22>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further instruction") → player:GetFactionValue(NPC) \>= -500 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L24) Priests, Life, Prime, Healer, Rodcet, Nife, Qeynos, Plague, Bringer, Lately, Priest, Rolon, Banari, campaigning · request, directions |
| event\_say · 2>22>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further instruction") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L26) Bloodsabers, begone, place, dead, lair · standing |
| event\_say · 29>30>31 | otherwise → e.message:findi("hail") → player:GetFactionValue(NPC) \>= -500 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L32) Temple, Bertoxxulous, Plague, Lord, Bloodsabers, appeasing, interrupt, training, defense, assist · standing |
| event\_say · 29>30>33 | otherwise → e.message:findi("hail") → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L34) Bloodsabers, begone, place, dead, lair · standing |
| event\_trade · 42 | A tattered note #18716 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L43) Hmmm, Another, Rihtur, doorstep, errand, found, maybe · directions, question • Faction Bloodsabers #221 100 • Faction Guards of Qeynos #262 -15 • Faction Opal Darkbriar #296 10 • Faction Priests of Life #341 -25 • Faction Corrupt Qeynos Guards #230 5 • QuestReward Ruined Training Tunic\* #13598 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 50 | Rolon Banari's Head #20197 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Xeture_Demiagar.lua#L51) Rusty, Bloodsaber, Mace, Sharpening, Stone, Refined, Torin, Krentar, Giant, King, Snake, Skin, finishing, attempts · request · variable • Faction Bloodsabers #221 10 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 -1 • Faction Priests of Life #341 -2 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Rusty Bloodsaber Mace #20198 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03436

**Zaen Kalystir** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Zaen_Kalystir.lua)

NPC candidates 45068

**Inputs** · hail / do his bidding / Kane / too busy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Zaen_Kalystir.lua#L3) \[do His bidding / too busy\] · Shrine, Diseased, Bertoxxulous, bertoxxulous', available, bidding, crosses, service · greeting, question |
| event\_say · 4 | e.message:findi("do his bidding") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Zaen_Kalystir.lua#L5) \[Commander Kane Bayle\] · Commander, Kane, Bayle, Qeynos, Militia, gatehouse, spreading, disease, speak · directions |
| event\_say · 6 | e.message:findi("Kane") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Zaen_Kalystir.lua#L7) Commander, Kane, Bayle, Shrine, Bertoxxulous, Qeynos, thunder, turning, assist, member, plague |
| event\_say · 8 | e.message:findi("too busy") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qcat/Zaen_Kalystir.lua#L9) disease, spread |
| event\_trade · - | — | return\_items NPC, player, e.trade |

