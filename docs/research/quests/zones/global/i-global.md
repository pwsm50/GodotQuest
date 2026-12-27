# global · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i02400) · [](#i02445) · [](#i02446) · [a bitten victim](#i02447) · [a boat](#i02448) · [a female rat](#i02449) · [a jester of bristlebane](#i02450) · [a row boat](#i02451) · [a steadfast servant](#i02452) · [Aristotle](#i02374) · [Banker Javen](#i02401) · [Bial the Blade](#i02375) · [Brutus](#i02376) · [Charaex the Mastodon](#i02377) · [CompanionOfNecessity](#i02402) · [CompanionOfNecessity2](#i02403) · [CompanionOfNecessity3](#i02404) · [CompanionOfNecessity4](#i02405) · [DayNight](#i02406) · [FamiliarBrewworks](#i02407) · [FamiliarPhasedScrykin](#i02408) · [FamiliarProtectiveMimic](#i02409) · [global npc](#i02453) · [global player](#i02454) · [Kai](#i02378) · [Lokta Ancient Giddib](#i02379) · [mageSwarm](#i02455) · [mageSwarm2](#i02456) · [Mortimer](#i02380) · [Napoleon](#i02381) · [Napoleon](#i02382) · [Napoleon](#i02383) · [Nexus Scion](#i02410) · [Ocho](#i02384) · [Paulie](#i02385) · [Paulie](#i02386) · [Paulie](#i02387) · [Priest of Discord](#i02411) · [Prince Jerranad](#i02388) · [script init](#i02457) · [Sikl the Manslayer](#i02389) · [Sprocket](#i02390) · [The Keeper of Blood](#i02391) · [The Prophet](#i02412) · [Toby](#i02392) · [Toby](#i02393) · [Toby](#i02394) · [Ulyist Son of Night](#i02395) · [WARDClericPet1](#i02413) · [WARDClericPet10](#i02414) · [WARDClericPet11](#i02415) · [WARDClericPet2](#i02416) · [WARDClericPet3](#i02417) · [WARDClericPet4](#i02418) · [WARDClericPet5](#i02419) · [WARDClericPet6](#i02420) · [WARDClericPet7](#i02421) · [WARDClericPet8](#i02422) · [WARDClericPet9](#i02423) · [WARDDruidPet1](#i02424) · [WARDDruidPet2](#i02425) · [WARDDruidPet3](#i02426) · [WARDDruidPet4](#i02427) · [WARDDruidPet5](#i02428) · [WARDDruidPet6](#i02429) · [WARDDruidPet7](#i02430) · [WARDDruidPet8](#i02431) · [WARDShamanPet1](#i02432) · [WARDShamanPet2](#i02433) · [WARDShamanPet3](#i02434) · [WARDShamanPet4](#i02435) · [WARDShamanPet5](#i02436) · [WARDShamanPet6](#i02437) · [WARDShamanPet7](#i02438) · [WARDShamanPet8](#i02439) · [WARDWizardPet1](#i02440) · [WARDWizardPet2](#i02441) · [WARDWizardPet3](#i02442) · [WARDWizardPet4](#i02443) · [WARDWizardPet5](#i02444) · [Yavrin](#i02396) · [Zeus](#i02397) · [Zeus](#i02398) · [Zeus](#i02399)

## I02400

**** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523____________.lua)

Empty file. No dialogue inferred.

## I02445

**** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/________.lua)

Empty file. No dialogue inferred.

## I02446

**** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/__________.lua)

Empty file. No dialogue inferred.

## I02447

**a bitten victim** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/a_bitten_victim.lua)

Empty file. No dialogue inferred.

## I02448

**a boat** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/a_boat.lua)

Empty file. No dialogue inferred.

## I02449

**a female rat** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/a_female_rat.lua)

Empty file. No dialogue inferred.

## I02450

**a jester of bristlebane** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/a_jester_of_bristlebane.lua)

Empty file. No dialogue inferred.

## I02451

**a row boat** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/a_row_boat.lua)

Empty file. No dialogue inferred.

## I02452

**a steadfast servant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/a_steadfast_servant.lua)

NPC candidates 672

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "action", interval |
| event\_timer · 31 | random\_player.valid | buff\_player buff\_player e, random\_player |
| buff\_player · 37>50>51>52 | client.valid → client\_hp\_ratio \<= hp\_threshold → not client:FindBuff(hot\_spells\[spell\_set\]) → client:CanBuffStack(hot\_spells\[spell\_set\],NPC.Level,true) | CastSpell hot\_spells\[spell\_set\], client.ID |
| buff\_player · 37>60>61>62 | client.valid → client.MaxMana \> 0 → not client:FindBuff(mana\_regen\_spells\[spell\_set\]) → client:CanBuffStack(mana\_regen\_spells\[spell\_set\],NPC.Level,true) | CastSpell mana\_regen\_spells\[spell\_set\], client.ID |
| buff\_player · 37>73>74 | client.valid → not client:FindBuff(buffs\[i\]) → client:CanBuffStack(buffs\[i\],NPC.Level,true) | CastSpell buffs\[i\], client.ID |

## I02374

**Aristotle** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Aristotle.lua)

Empty file. No dialogue inferred.

## I02401

**Banker Javen** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Banker_Javen.lua)

Empty file. No dialogue inferred.

## I02375

**Bial the Blade** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Bial_the_Blade.lua)

Empty file. No dialogue inferred.

## I02376

**Brutus** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Brutus.lua)

Empty file. No dialogue inferred.

## I02377

**Charaex the Mastodon** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Charaex_the_Mastodon.lua)

Empty file. No dialogue inferred.

## I02402

**CompanionOfNecessity** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/CompanionOfNecessity.lua)

NPC candidates 889

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "blur", 1000 |
| event\_timer · 6 | e.timer=="first\_cast" | CastSpell 32141, NPC.Target.ID • stop\_timer "blur" • set\_timer "taunt", 1000 |
| event\_timer · 11 | e.timer=="taunt" | CastSpell 32141, NPC.Target.ID |
| event\_death · - | — | CastSpell 12948, NPC.Target.ID |

## I02403

**CompanionOfNecessity2** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/CompanionOfNecessity2.lua)

NPC candidates 890

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "blur", 1000 |
| event\_timer · 6 | e.timer=="first\_cast" | CastSpell 32141, NPC.Target.ID • stop\_timer "blur" • set\_timer "taunt", 1000 |
| event\_timer · 11 | e.timer=="taunt" | CastSpell 32141, NPC.Target.ID |
| event\_death · - | — | CastSpell 12948, NPC.Target.ID |

## I02404

**CompanionOfNecessity3** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/CompanionOfNecessity3.lua)

NPC candidates 891

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "blur", 1000 |
| event\_timer · 6 | e.timer=="first\_cast" | CastSpell 32141, NPC.Target.ID • stop\_timer "blur" • set\_timer "taunt", 1000 |
| event\_timer · 11 | e.timer=="taunt" | CastSpell 32141, NPC.Target.ID |
| event\_death · - | — | CastSpell 12948, NPC.Target.ID |

## I02405

**CompanionOfNecessity4** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/CompanionOfNecessity4.lua)

NPC candidates 892

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "blur", 1000 |
| event\_timer · 6 | e.timer=="first\_cast" | CastSpell 32141, NPC.Target.ID • stop\_timer "blur" • set\_timer "taunt", 1000 |
| event\_timer · 11 | e.timer=="taunt" | CastSpell 32141, NPC.Target.ID |
| event\_death · - | — | CastSpell 12948, NPC.Target.ID |

## I02406

**DayNight** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/DayNight.lua)

Empty file. No dialogue inferred.

## I02407

**FamiliarBrewworks** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/FamiliarBrewworks.lua)

Empty file. No dialogue inferred.

## I02408

**FamiliarPhasedScrykin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/FamiliarPhasedScrykin.lua)

Empty file. No dialogue inferred.

## I02409

**FamiliarProtectiveMimic** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/FamiliarProtectiveMimic.lua)

Empty file. No dialogue inferred.

## I02453

**global npc** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_npc.lua)

**Inputs** · mount / soulbinder \| priest of discord

See the source for control flow or shared behavior.

## I02454

**global player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua)

**Inputs** · check\_zone

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · - | — | mysterious\_voice mysterious\_voice e |
| event\_enter\_zone · 8 | eq.is\_lost\_dungeons\_of\_norrath\_enabled() and eq.get\_zone\_short\_name() == "lavastorm" and NPC.GMStatus \>= 80 | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L9) Dragons, Norrath, available, commands, started · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L9) See source |
| mysterious\_voice · 67 | zone == zone\_id | [L68 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L68-L74) Wayfarers, Brotherhood, Rush, West, Karanas, Rathe, Mountains, Adventure, organization, mysterious, changing, recruits, thoughts · directions · variable |
| event\_combine\_success · 97 | e.recipe\_id == 10904 or e.recipe\_id == 10905 or e.recipe\_id == 10906 or e.recipe\_id == 10907 | [L98 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L98-L102) assembling, successful, resonates, unlocking, stone's · question · variable |
| event\_combine\_success · 103 | e.recipe\_id == 10903 or e.recipe\_id == 10346 or e.recipe\_id == 10334 | [L113 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L113) Success • SummonItem variable reward\[ctype\]\[tostring(e.recipe\_id)\] • SummonItem ? #67704 |
| event\_combine\_success · 115 | e.recipe\_id == 19460 | [L119 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L119) 5, ability, gained, points • AddEXP 25000 • set\_global "cleric\_epic", "7", 5, "F" |
| event\_combine\_success · 122 | e.recipe\_id == 13402 or e.recipe\_id == 13403 or e.recipe\_id == 13404 or e.recipe\_id == 13405 | [L123 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L123) Two, illuminating, ampitheater, waterfront, checkered, halflings |
| event\_combine\_success · 125 | e.recipe\_id ==13412 | set\_global "ranger\_epic", "3", 5, "F" |
| event\_combine\_success · 125>127 | e.recipe\_id ==13412 → eq.get\_zone\_short\_name()=="jaggedpine" | [L128 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L128) coloration, indicative, beautiful, sprouting, branches • spawn2 Red\_Dogwood\_Treant · 181222, 0, 0, NPC.X+3, NPC.Y+3, NPC.Z, 0 |
| event\_combine\_success · 125>130 | e.recipe\_id ==13412 → otherwise | [L131 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L131) conditions, prohibit, taking, hold, seed • SummonItem ? #72091 • SummonItem ? #62621 • SummonItem ? #62622 • SummonItem ? #62844 |
| event\_combine\_success · 138 | e.recipe\_id ==13413 | [L142 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L142) 5, ability, gained, points • AddEXP 25000 • set\_global "ranger\_epic", "5", 5, "F" |
| event\_combine\_success · 145 | e.recipe\_id ==19914 or e.recipe\_id==19915 | [L146 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L146) Grinbik, Senvial, Water, specifically, incredible, represents, fertility, discover · directions • set\_global "ranger\_epic", "8", 5, "F" |
| event\_combine\_success · 148 | e.recipe\_id ==19916 | [L149 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L149) Red, Dogwood, Treant, unleash, speaks, spirit, within, allow · directions, gratitude |
| event\_combine\_success · 150>151 | e.recipe\_id ==19917 → eq.get\_zone\_short\_name()=="anguish" | spawn2 #Oshimai\_Spirit\_of\_the\_High\_Air · 317113, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_combine\_success · 155 | e.recipe\_id ==19880 | [L159 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L159) 5, ability, gained, points • [L161 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L161) soulstones, themselves, eminates, redeemer, together · directions, gratitude • AddEXP 25000 • set\_global "paladin\_epic", "8", 5, "F" |
| event\_combine\_success · 163 | e.recipe\_id == 19882 | [L167 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L167) 5, ability, gained, points • AddEXP 25000 • set\_global "bard15", "6", 5, "F" |
| event\_combine\_success · 170>171 | e.recipe\_id == 19888 → eq.get\_zone\_short\_name()=="feerrott" | [L173 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L173) compelled, essences, screams, forced, living · question • spawn2 corrupted\_spirit · 47209, 0, 0, NPC.X+10, NPC.Y+10, NPC.Z, 0 |
| event\_combine\_success · 170>174 | e.recipe\_id == 19888 → otherwise | SummonItem ? #62827 • SummonItem ? #62828 • SummonItem ? #62836 |
| event\_combine\_success · 180 | e.recipe\_id ==19892 | [L183 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L183) 5, ability, gained, points • set\_global "druid\_epic", "8", 5, "F" |
| event\_combine\_success · 187>188 | e.recipe\_id ==19908 → eq.get\_zone\_short\_name()=="anguish" | spawn2 #Yuisaha · 317115, 0, 0, NPC.X+3, NPC.Y+3, NPC.Z, 0 • SummonItem ? #62883 • SummonItem ? #62876 |
| event\_combine\_success · 187>192 | e.recipe\_id ==19908 → otherwise | [L193 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L193) reached, spirit, rain • SummonItem Globe of Discordant Energy #47100 • SummonItem ? #62876 • SummonItem ? #62878 • SummonItem ? #62879 |
| event\_combine\_success · 200 | e.recipe\_id ==19909 | [L204 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L204) 10, ability, gained, points • AddEXP 50000 • set\_global "druid\_epic", "13", 5, "F" |
| event\_combine\_success · 208 | e.recipe\_id ==19902 | [L212 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L212) 10, ability, gained, points • AddEXP 50000 • set\_global "warrior\_epic", "21", 5, "F" |
| event\_combine\_success · 215 | e.recipe\_id == 19893 | [L216 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L216) Omat, probably |
| event\_combine\_success · 218 | e.recipe\_id == 19919 | [L220 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L220) Oculus, Persuasion, understated, strangely, waterfall, blinding, chanting • set\_global "ench\_epic", "9", 5, "F" |
| event\_combine\_success · 222 | e.recipe\_id == 19920 | [L223 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L223) discordant, shatters, changes, crystal, sending · standing • [L227 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L227) 10, ability, gained, points • AddEXP 50000 • set\_global "ench\_epic", "10", 5, "F" |
| event\_combine\_success · 230 | e.recipe\_id == 19925 | [L231 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L231) Redemption, Nightbane, Sword, Valiant, scabbard, subsided, tempered, combine, drained • [L235 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L235) 10, ability, gained, points • AddEXP 50000 • set\_global "paladin\_epic", "11", 5, "F" • delete\_global "paladin\_epic\_mmcc" • delete\_global "paladin\_epic\_hollowc" |
| event\_combine\_success · 239>240 | e.recipe\_id == 2182 → eq.is\_task\_activity\_active(8013, 0) | update\_task\_activity 8013, 0, 1 |
| event\_combine\_success · 243>244 | e.recipe\_id == 2181 → eq.is\_task\_activity\_active(8013, 1) | update\_task\_activity 8013, 1, 1 |
| event\_combine\_success · 247>248 | e.recipe\_id == 7811 → eq.is\_task\_activity\_active(8013, 2) | update\_task\_activity 8013, 2, 1 |
| event\_combine\_success · 251>252 | e.recipe\_id == 2183 → eq.is\_task\_activity\_active(8013, 3) | update\_task\_activity 8013, 3, 1 |
| event\_connect · - | — | grant\_veteran\_aa grant\_veteran\_aa e |
| event\_level\_up · 388 | NPC:MaxSkill(v) \> 0 and NPC:GetRawSkill(v) \< 1 and NPC:CanHaveSkill(v) | SetSkill v, 1 |
| event\_level\_up · 393 | NPC.Level == 5 | [L394 popup](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L394) 5, Origin, Open, Alternate, Advancement, General, Hotkey, general', pressing, starting, teleport, ability · directions, greeting |
| event\_level\_up · 397 | NPC.Level == 10 and eq.is\_dragons\_of\_norrath\_enabled() | [L398 popup](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/global_player.lua#L398) 10, Speak, Castlen, Barrenzin, Lynn, Renloe, Plane, Knowledge, additional, experience, available, continue, welcome · greeting |
| event\_test\_buff · 422 | NPC.Level \< 25 | SetLevel 25 • scribe\_spells 25, 1 |
| event\_test\_buff · 422>427 | NPC.Level \< 25 → NPC.Class == class\_id | SummonItem variable item\_id |

## I02378

**Kai** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Kai.lua)

Empty file. No dialogue inferred.

## I02379

**Lokta Ancient Giddib** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Lokta_Ancient_Giddib.lua)

Empty file. No dialogue inferred.

## I02455

**mageSwarm** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/mageSwarm.lua)

NPC candidates 646

See the source for control flow or shared behavior.

## I02456

**mageSwarm2** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/mageSwarm2.lua)

NPC candidates 829

See the source for control flow or shared behavior.

## I02380

**Mortimer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Mortimer.lua)

Empty file. No dialogue inferred.

## I02381

**Napoleon** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Napoleon.lua)

Empty file. No dialogue inferred.

## I02382

**Napoleon** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Napoleon_.lua)

Empty file. No dialogue inferred.

## I02383

**Napoleon** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Napoleon__.lua)

Empty file. No dialogue inferred.

## I02410

**Nexus Scion** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Nexus_Scion.lua)

NPC candidates 13060, 414093, 86098, 38065, 54177, 118086

**Inputs** · hail / journey to luclin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "heartbeat", 500 |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Nexus_Scion.lua#L20) \[journey to luclin\] · traveler, journey, luclin, wish · directions, greeting, question |
| event\_say · 21 | e.message:findi("journey to luclin") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Nexus_Scion.lua#L22) Spires, Luclin, another, destroy, caught, circle, inside · request, hunt, directions, standing · variable • SummonItem Spire Stone #19720 |
| luclin\_cycle · - | — | luclin\_port luclin\_port eq.get\_entity\_list().ClientList |
| luclin\_port · 44>47 | player\_list ~= nil → player:HasItem(19720) and x \> port\_locs\[1\] and x \< port\_locs\[2\] and y \> port\_locs\[3\] and y \< port\_locs\[4\] | NukeItem Spire Stone #19720 |

## I02384

**Ocho** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Ocho.lua)

Empty file. No dialogue inferred.

## I02385

**Paulie** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Paulie.lua)

Empty file. No dialogue inferred.

## I02386

**Paulie** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Paulie_.lua)

Empty file. No dialogue inferred.

## I02387

**Paulie** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Paulie__.lua)

Empty file. No dialogue inferred.

## I02411

**Priest of Discord** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua)

NPC candidates 55158, 2034, 382140, 382142, 10132, 394003, 41096, 52046, 54063, 61071, 50107, 24103, 49015, 155327, 302044, 19116, 106999, 202340, 29085, 60049

**Inputs** · hail / know more / information / shards / parchment / tome / read / wish

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 41 | e.message:findi("hail") | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L42) \[wish wish to go to Discord  /  know more know more  /  tome Tome of Order and Discord\] · Discord, Tome, Order, preached, another, passage, admits, always · request, directions, question · variable • [L42 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L42) Discord, wish · directions • [L42 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L42) See source • [L42 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L42) Tome, Order, Discord |
| event\_say · 43 | e.message:findi("know more") | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L44) \[information additional information\] · Discord, Kuua, information, additional, originated, followers, influence · directions · variable • [L44 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L44) information, additional |
| event\_say · 45 | e.message:findi("information") | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L46) \[shards discordant crystal shards  /  parchment magic parchment\] · Kuua, Discord, Obviously, teleportation, discordant, parchment, yourself, blessed · request, directions · variable • [L46 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L46) discordant, crystal, shards • [L46 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L46) parchment, magic |
| event\_say · 47 | e.message:findi("shards") | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L48) Discord, discordant, parchment, specific, crystal, wizards |
| event\_say · 49 | e.message:findi("parchment") | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L50) Kuua, Realm, Discord, destroying, parchments, protects, certain, imbued · directions |
| event\_say · 51 | e.message:findi("tome") | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L52) \[like to read like to read\] · Tome, Order, Discord, Tribunal, author's, warnings, pitiful, seventh, become · question · variable • [L52 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L52) read |
| event\_say · 53 | e.message:findi("read") | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L54) Simply, Order, released, chains, return · request • SummonItem Tome of Order and Discord #18700 |
| event\_say · 56 | e.message:findi("wish") | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L58) Prepare, Discord, yourself, depths, cross • set\_global "OOW\_PoD\_Origin", tostring(eq.get\_zone\_id()), 5, "F" • MovePC 302, -1485.52, -1263.29, 222.0, 72 |
| event\_trade · 67 | Tome of Order and Discord #18700 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L68) Discord, Order, Remember, opportunities, protection, turning, welcome, harmed · greeting • SetPVP true |
| event\_trade · 71 | (player:Class() == "Wizard" or player:Class() == "Druid") and ? #77765 + ? #77765 + ? #77765 + ? #77766 | [L72 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L72) parchment, chanting, crystals, language, appears • [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/Priest_of_Discord.lua#L73) fingertips, teleport, discord, power, realm |
| event\_trade · 71>75 | (player:Class() == "Wizard" or player:Class() == "Druid") and ? #77765 + ? #77765 + ? #77765 + ? #77766 → player:Class() == "Wizard" | SummonItem ? #77659 • SummonItem ? #77660 • SummonItem ? #77661 |
| event\_trade · 71>79 | (player:Class() == "Wizard" or player:Class() == "Druid") and ? #77765 + ? #77765 + ? #77765 + ? #77766 → player:Class() == "Druid" | SummonItem ? #77662 • SummonItem ? #77663 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02388

**Prince Jerranad** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Prince_Jerranad.lua)

Empty file. No dialogue inferred.

## I02457

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/script_init.lua)

See the source for control flow or shared behavior.

## I02389

**Sikl the Manslayer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Sikl_the_Manslayer.lua)

Empty file. No dialogue inferred.

## I02390

**Sprocket** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Sprocket.lua)

Empty file. No dialogue inferred.

## I02391

**The Keeper of Blood** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523The_Keeper_of_Blood.lua)

Empty file. No dialogue inferred.

## I02412

**The Prophet** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/The_Prophet.lua)

Empty file. No dialogue inferred.

## I02392

**Toby** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Toby.lua)

Empty file. No dialogue inferred.

## I02393

**Toby** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Toby_.lua)

Empty file. No dialogue inferred.

## I02394

**Toby** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Toby__.lua)

Empty file. No dialogue inferred.

## I02395

**Ulyist Son of Night** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Ulyist_Son_of_Night.lua)

Empty file. No dialogue inferred.

## I02413

**WARDClericPet1** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDClericPet1.lua)

NPC candidates 830

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02414

**WARDClericPet10** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDClericPet10.lua)

NPC candidates 866

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 8131, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 8131, NPC.ID • stop\_timer "first\_cast" |

## I02415

**WARDClericPet11** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDClericPet11.lua)

NPC candidates 867

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 8132, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 8132, NPC.ID • stop\_timer "first\_cast" |

## I02416

**WARDClericPet2** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDClericPet2.lua)

NPC candidates 858

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02417

**WARDClericPet3** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDClericPet3.lua)

NPC candidates 859

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02418

**WARDClericPet4** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDClericPet4.lua)

NPC candidates 860

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02419

**WARDClericPet5** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDClericPet5.lua)

NPC candidates 861

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02420

**WARDClericPet6** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDClericPet6.lua)

NPC candidates 862

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02421

**WARDClericPet7** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDClericPet7.lua)

NPC candidates 863

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02422

**WARDClericPet8** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDClericPet8.lua)

NPC candidates 864

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02423

**WARDClericPet9** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDClericPet9.lua)

NPC candidates 865

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 8130, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 8130, NPC.ID • stop\_timer "first\_cast" |

## I02424

**WARDDruidPet1** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDDruidPet1.lua)

NPC candidates 868

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02425

**WARDDruidPet2** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDDruidPet2.lua)

NPC candidates 869

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02426

**WARDDruidPet3** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDDruidPet3.lua)

NPC candidates 870

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02427

**WARDDruidPet4** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDDruidPet4.lua)

NPC candidates 871

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02428

**WARDDruidPet5** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDDruidPet5.lua)

NPC candidates 872

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02429

**WARDDruidPet6** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDDruidPet6.lua)

NPC candidates 873

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02430

**WARDDruidPet7** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDDruidPet7.lua)

NPC candidates 874

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02431

**WARDDruidPet8** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDDruidPet8.lua)

NPC candidates 875

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02432

**WARDShamanPet1** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDShamanPet1.lua)

NPC candidates 876

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02433

**WARDShamanPet2** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDShamanPet2.lua)

NPC candidates 877

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02434

**WARDShamanPet3** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDShamanPet3.lua)

NPC candidates 878

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02435

**WARDShamanPet4** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDShamanPet4.lua)

NPC candidates 879

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02436

**WARDShamanPet5** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDShamanPet5.lua)

NPC candidates 880

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02437

**WARDShamanPet6** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDShamanPet6.lua)

NPC candidates 881

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02438

**WARDShamanPet7** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDShamanPet7.lua)

NPC candidates 882

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02439

**WARDShamanPet8** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDShamanPet8.lua)

NPC candidates 883

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4795, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4795, NPC.ID • stop\_timer "first\_cast" |

## I02440

**WARDWizardPet1** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDWizardPet1.lua)

NPC candidates 884

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4841, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4841, NPC.ID • stop\_timer "first\_cast" |

## I02441

**WARDWizardPet2** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDWizardPet2.lua)

NPC candidates 885

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4841, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4841, NPC.ID • stop\_timer "first\_cast" |

## I02442

**WARDWizardPet3** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDWizardPet3.lua)

NPC candidates 886

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4841, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4841, NPC.ID • stop\_timer "first\_cast" |

## I02443

**WARDWizardPet4** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDWizardPet4.lua)

NPC candidates 887

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4841, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4841, NPC.ID • stop\_timer "first\_cast" |

## I02444

**WARDWizardPet5** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/WARDWizardPet5.lua)

NPC candidates 888

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "first\_cast", 1000 |
| event\_spawn · - | — | set\_timer "cast\_spell", 10\*1000 |
| event\_timer · 7 | e.timer=="cast\_spell" | CastSpell 4841, NPC.ID |
| event\_timer · 9 | e.timer=="first\_cast" | CastSpell 4841, NPC.ID • stop\_timer "first\_cast" |

## I02396

**Yavrin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Yavrin.lua)

Empty file. No dialogue inferred.

## I02397

**Zeus** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Zeus.lua)

Empty file. No dialogue inferred.

## I02398

**Zeus** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Zeus_.lua)

Empty file. No dialogue inferred.

## I02399

**Zeus** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/global/%2523Zeus__.lua)

Empty file. No dialogue inferred.

