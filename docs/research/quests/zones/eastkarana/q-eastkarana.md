# Eastern Plains of Karana · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Althele](#q00787) · [Broon](#q00788) · [Dark Elf Corruptor](#q00789) · [Dark Elf Reaver](#q00785) · [Dark Elf Reaver](#q00786) · [Droon](#q00790) · [Felodius Sworddancer](#q00791) · [Ganelorn Oast](#q00792) · [Guard Elias](#q00784) · [Milea Clothspinner](#q00793) · [Nuien](#q00794) · [Proon](#q00795) · [Sionae](#q00796) · [Sir Morgan](#q00797) · [Squire Wimbley](#q00798) · [Teloa](#q00799) · [Tenal Redblade](#q00800) · [Theoris Bladespur](#q00801) · [Tholris](#q00802) · [Vance Bearstalker](#q00803)

## Q00787

**Althele** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Althele.lua)

NPC candidates 15044

**Inputs** · hail / balance

Source text matches [T00647](../../zones/eastkarana/t-eastkarana.md#t00647). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00788

**Broon** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Broon.lua)

NPC candidates 15051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn Proon · brofath, 7, 0, 807, 2105, 135, 0 |

## Q00789

**Dark Elf Corruptor** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Dark_Elf_Corruptor.lua)

NPC candidates 15153

Source text matches [T00649](../../zones/eastkarana/t-eastkarana.md#t00649). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00785

**Dark Elf Reaver** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/15000.lua)

NPC candidates 15000

Source text matches [T00645](../../zones/eastkarana/t-eastkarana.md#t00645). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00786

**Dark Elf Reaver** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/15150.lua)

NPC candidates 15150

Source text matches [T00646](../../zones/eastkarana/t-eastkarana.md#t00646). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00790

**Droon** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Droon.lua)

NPC candidates 15138

Source text matches [T00650](../../zones/eastkarana/t-eastkarana.md#t00650). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00791

**Felodius Sworddancer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Felodius_Sworddancer.lua)

NPC candidates 15059

**Inputs** · hail / story / gnome / forest / ogre legend / excitement / gods / well / shimmered / battle / encampment / winds / thought / blades / tested / scabbard / entrance

Source text matches [T00651](../../zones/eastkarana/t-eastkarana.md#t00651). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00792

**Ganelorn Oast** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Ganelorn_Oast.lua)

NPC candidates 15056

**Inputs** · hail / call of flame

Source text matches [T00652](../../zones/eastkarana/t-eastkarana.md#t00652). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00784

**Guard Elias** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/%23Guard_Elias.lua)

NPC candidates 15193

Source text matches [T00644](../../zones/eastkarana/t-eastkarana.md#t00644). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00793

**Milea Clothspinner** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua)

NPC candidates 15118

**Inputs** · hail / qeynos / hall of steel / somewhere else / kane / antonius / nerissa

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua#L4) \[from Qeynos / somewhere else\] · Qeynos, adventurer, somewhere, fellow · greeting, question |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("qeynos") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua#L6) \[Hall of Steel\] · Hall, Steel, Qeynos, trained, warrior, become, sister, calls |
| event\_say · 2>7 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hall of steel") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua#L8) Hall, Steel, Antonica, Ebon, Strongbear, Norrath, Maybe, adventurer, greatest, training, warriors, trained · directions |
| event\_say · 2>9 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("somewhere else") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua#L10) \[Hall of Steel\] · Safe, Hall, Steel, peaceful, trained, found, quite, city · greeting |
| event\_say · 2>11 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("kane") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua#L12) Kane, Bayle, Hall, Steel, Qeynos, Ebon, Strongbear, Antonius, swordsman, students, together, brother, quite |
| event\_say · 2>13 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("antonius") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua#L14) Antonius, Bayle, Qeynos, Kane, Guards, Two, protection, brothers, backing, captain, kingdom |
| event\_say · 2>15 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("nerissa") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua#L16) Nerissa, Clothspinner, Qeynos, Kane, Bayle, adventure, promise, yearned, family, friend · standing |
| event\_say · 18 | otherwise | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua#L19) Steel, Warriors, bloody, member, abide, blade, force · standing |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 0 and A Tattered Note #18801 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua#L27) Nerissa, Kane, handkerchief, suspicions, contacted, thankful, danger · gratitude, warning • Faction Steel Warriors #311 10 • Faction Guards of Qeynos #262 2 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 2 • QuestReward Monogrammed Cloth #13302 · XP 500 · coin 0c 0s 0g 0p • unique\_spawn #Guard\_Elias · 15193, 11, 0, -5521, -1870, 3, 226 |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 100 and Sealed Note #18934 | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua#L37) Plagus, Steel, Warriors, Plague, Freeport, journey, thought, called, ground, little · directions • Faction Steel Warriors #311 5 • Faction Guards of Qeynos #262 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward pool Cloth Shawl #1005 \| Backpack #17005 \| Small Lantern #13003 \| Grizzly Hide Cloak #2910 \| Fur Lined Shoes #1037 \| Damask Cap #1331 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 50 | e.signal == 1 | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Milea_Clothspinner.lua#L51) Okay, traitorous, dealt, guard, let's • signal #Guard\_Elias · 15193, 1, 5000 |

## Q00794

**Nuien** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Nuien.lua)

NPC candidates 15167

Source text matches [T00654](../../zones/eastkarana/t-eastkarana.md#t00654). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00795

**Proon** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Proon.lua)

NPC candidates 15160

Source text matches [T00655](../../zones/eastkarana/t-eastkarana.md#t00655). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00796

**Sionae** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Sionae.lua)

NPC candidates 15178

Source text matches [T00656](../../zones/eastkarana/t-eastkarana.md#t00656). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00797

**Sir Morgan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Sir_Morgan.lua)

NPC candidates 15045

**Inputs** · hail / escort / travel alone

Source text matches [T00657](../../zones/eastkarana/t-eastkarana.md#t00657). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00798

**Squire Wimbley** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Squire_Wimbley.lua)

NPC candidates 15103

**Inputs** · hail / morgan

Source text matches [T00658](../../zones/eastkarana/t-eastkarana.md#t00658). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00799

**Teloa** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Teloa.lua)

NPC candidates 15170

Source text matches [T00659](../../zones/eastkarana/t-eastkarana.md#t00659). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00800

**Tenal Redblade** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Tenal_Redblade.lua)

NPC candidates 15077

**Inputs** · hail

Source text matches [T00660](../../zones/eastkarana/t-eastkarana.md#t00660). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00801

**Theoris Bladespur** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Theoris_Bladespur.lua)

NPC candidates 15034

**Inputs** · hail

Source text matches [T00661](../../zones/eastkarana/t-eastkarana.md#t00661). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00802

**Tholris** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Tholris.lua)

NPC candidates 15043

**Inputs** · hail

Source text matches [T00662](../../zones/eastkarana/t-eastkarana.md#t00662). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00803

**Vance Bearstalker** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/eastkarana/Vance_Bearstalker.lua)

NPC candidates 15183

Source text matches [T00663](../../zones/eastkarana/t-eastkarana.md#t00663). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

