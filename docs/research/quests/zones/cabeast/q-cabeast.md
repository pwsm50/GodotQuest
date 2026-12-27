# Cabilis East · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a froglok slave](#q00533) · [an Iksar crusader](#q00534) · [Arch Duke Xog](#q00465) · [Belner Snuckery](#q00466) · [Brewer Prixal](#q00467) · [Bugrin the Gatherer](#q00468) · [Clerk Doval](#q00469) · [Crusader Zixo](#q00470) · [Drill Master Dal](#q00471) · [Drill Master Kyg](#q00472) · [Drill Master Vygan](#q00473) · [Grand Master Glox](#q00474) · [Grype](#q00475) · [Haggle Baron Klok](#q00476) · [Half Elf Maiden](#q00477) · [Hierophant Dexl](#q00478) · [Hierophant Granix](#q00479) · [Hierophant Oxyn](#q00480) · [Hierophant Zand](#q00481) · [Himart Kichith](#q00482) · [Klok Dytar](#q00483) · [Klok Ephmir](#q00484) · [Klok Foxmyr](#q00485) · [Klok Gogon](#q00486) · [Klok Hoga](#q00487) · [Klok Ixmid](#q00488) · [Klok Mugruk](#q00489) · [Klok Poklon](#q00490) · [Klok Scaznar](#q00491) · [Klok Tempar](#q00492) · [Klok Unlar](#q00493) · [Klok Vednir](#q00494) · [Klok Wyga](#q00495) · [Librarian Zimor](#q00496) · [Lord Gikzic](#q00497) · [Lord Korzin](#q00498) · [Lord Qyzar](#q00499) · [Master Bain](#q00500) · [Master Glox](#q00501) · [Master Niska](#q00502) · [Master Raska](#q00503) · [Prime Hierophant Vek](#q00504) · [Prime Patriarch Vuzx](#q00464) · [Sarth Scarscale](#q00505) · [Shezlie Furscale](#q00506) · [Sirtha Scarscale](#q00507) · [Smithy Bashdyn](#q00508) · [Smithy Krikt](#q00509) · [Smithy Qag](#q00510) · [Smithy Vyx](#q00511) · [Smithy Xzatik](#q00512) · [Smithy Ygen](#q00513) · [Soulbinder Shakar](#q00514) · [Squire Gristle](#q00515) · [The Toilmaster](#q00516) · [Trooper Azalin](#q00517) · [Trooper Begzei](#q00518) · [Trooper Byzin](#q00519) · [Trooper Feglesh](#q00520) · [Trooper Fryp](#q00521) · [Trooper Googin](#q00522) · [Trooper Ishlin](#q00523) · [Trooper Keplar](#q00524) · [Trooper Nagraz](#q00525) · [Trooper Nishnish](#q00526) · [Trooper Rofylin](#q00527) · [Trooper Shestar](#q00528) · [War Baron Eator](#q00529) · [War Historian Kobl](#q00530) · [Weaponsmith Grugl](#q00531) · [Zazlan Furscale](#q00532)

## Q00533

**a froglok slave** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/a_froglok_slave.lua)

NPC candidates 106005

Source text matches [T00405](../../zones/cabeast/t-cabeast.md#t00405). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00534

**an Iksar crusader** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/an_Iksar_crusader.lua)

NPC candidates 106301

**Inputs** · hail / sent / traitor / charasis tome / recipients / spider riders / ready to depart

Source text matches [T00406](../../zones/cabeast/t-cabeast.md#t00406). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00465

**Arch Duke Xog** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Arch_Duke_Xog.lua)

NPC candidates 106109

**Inputs** · hail / greenmist / who is argest / ancient / where is argest / strange iksar / test

Source text matches [T00338](../../zones/cabeast/t-cabeast.md#t00338). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00466

**Belner Snuckery** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Belner_Snuckery.lua)

NPC candidates 6151000

**Inputs** · Hail / items / metal / mana vials / bar\_data.bar\_name \| Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | is\_self\_found | check\_bar\_quest\_dialogue check\_bar\_quest\_dialogue NPC, player, e.message, bar\_data |
| event\_say · 6>15 | is\_self\_found → e.message:findi("Hail") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Belner_Snuckery.lua#L16) \[items\] · Psst, smuggled, special, items, i've |
| event\_say · 6>17 | is\_self\_found → e.message:findi("items") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Belner_Snuckery.lua#L18) \[metal and ore / mana vials\] · enchanted, looking, check, fancy, metal · question |
| event\_say · 6>19 | is\_self\_found → e.message:findi("metal") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Belner_Snuckery.lua#L20) \[silver / electrum / gold / platinum / velium / clay / mithril / adamantite / steel / brellium\] · You'll, adamantite, brellium, electrum, platinum, believe · trade |
| event\_say · 6>21>22 | is\_self\_found → e.message:findi("mana vials") → eq.is\_the\_scars\_of\_velious\_enabled() | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Belner_Snuckery.lua#L23) \[viscous mana / cloudy mana / clear mana / distilled mana / purified mana\] · Which, distilled, purified, contact, viscous, cloudy · question |
| event\_say · 6>21>24 | is\_self\_found → e.message:findi("mana vials") → otherwise | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Belner_Snuckery.lua#L25) \[viscous mana / cloudy mana / clear mana / distilled mana\] · Which, distilled, contact, viscous, cloudy, clear · question |
| check\_bar\_quest\_dialogue · 33>34 | message:findi(bar\_data.bar\_name) and not message:findi("Hail") → other.Level \>= bar\_data.required\_level | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Belner_Snuckery.lua#L38) variable |
| check\_bar\_quest\_dialogue · 33>39 | message:findi(bar\_data.bar\_name) and not message:findi("Hail") → otherwise | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Belner_Snuckery.lua#L40) You'd, handle, power, item |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00467

**Brewer Prixal** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Brewer_Prixal.lua)

NPC candidates 106096

**Inputs** · Hail

Source text matches [T00339](../../zones/cabeast/t-cabeast.md#t00339). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00468

**Bugrin the Gatherer** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Bugrin_the_Gatherer.lua)

NPC candidates 106302

Source text matches [T00340](../../zones/cabeast/t-cabeast.md#t00340). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00469

**Clerk Doval** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Clerk_Doval.lua)

NPC candidates 106122

**Inputs** · hail / proposition / deliver the restraining order / sisters of scale / about the skulls

Source text matches [T00341](../../zones/cabeast/t-cabeast.md#t00341). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00470

**Crusader Zixo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Crusader_Zixo.lua)

NPC candidates 106024

**Inputs** · hail / no / yes

Source text matches [T00342](../../zones/cabeast/t-cabeast.md#t00342). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00471

**Drill Master Dal** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua)

NPC candidates 106079

**Inputs** · Hail / new recruit / soldier / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L3) \[new recruit / legion soldier\] · Another, recruit, soldier, legion, leave, speak · directions, standing, question |
| event\_say · 4>5 | e.message:findi("new recruit") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L6) \[ready for your task\] · Partisan, Fortress, Talishan, blacksmith, broodlings, available, dimwitted, knowledge · standing, question |
| event\_say · 4>7 | e.message:findi("new recruit") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L8) Iksar, anything, resident |
| event\_say · 4>9 | e.message:findi("new recruit") → otherwise | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L10) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 12>13 | e.message:findi("soldier") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L14) War, Baron, Marrtail's, Marauders, encountered, unavailable, themselves, operating, forsaken · request, directions |
| event\_say · 12>15 | e.message:findi("soldier") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L16) Iksar, anything, resident |
| event\_say · 12>17 | e.message:findi("soldier") → otherwise | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L18) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 20>21 | e.message:findi("ready") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L22) Partisan, Into, Hopefully, sabertooth, skeletons, curscale, decaying, rewarded · request, conflict • SummonCursorItem Partisan Pack #17997 |
| event\_say · 20>24 | e.message:findi("ready") → player:GetFactionValue(NPC) \>= 0 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L25) Iksar, anything, resident |
| event\_say · 20>26 | e.message:findi("ready") → otherwise | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L27) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 100 and Marauder Snout Ring 'MM' #12915 + Marauder Snout Ring 'MM' #12915 + Marauder Snout Ring 'MM' #12915 + Marauder Snout Ring 'MM' #12915 | [L36 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L36) shimmering, slithering, available, tailors, working · directions • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward pool Leech Husk Tunic #12917 \| Leech Husk Leggings #12918 \| Leech Husk Gloves #12919 \| Leech Husk Wrist Bands #12920 \| Leech Husk Boots #12921 · XP 1000 · coin 0c math.random(15)s 0g 0p |
| event\_trade · 43 | player:GetFactionValue(NPC) \>= 100 and Full Partisan Pack #12673 | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Dal.lua#L44) \[ready for the task\] · Fantastic, Partisan, Drill, Master, Vygan, formidable, continue, yourself, curskin, defense · gratitude, trade · variable • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Curscale Buckler #12674 · XP 0 · coin 0c math.random(15)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00472

**Drill Master Kyg** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua)

NPC candidates 106077

**Inputs** · Hail / pike / beasts / weapons / moglok / Hikyg

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L3) \[footman pike\] · Time, Iksar, Empire, recruits, footman, weapons, welcome, fight · greeting |
| event\_say · 4 | e.message:findi("pike") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L5) \[slay many beasts\] · Fail, Forsaken, footman, warrior, beasts, exiled, prove · hunt |
| event\_say · 6>7 | e.message:findi("beasts") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L8) \[weapons of our foes\] · Fill, footman's, combined, returned, footman, militia · request, hunt • SummonCursorItem Footmans Pack #17027 |
| event\_say · 6>10 | e.message:findi("beasts") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L11) Iksar, anything, resident |
| event\_say · 6>12 | e.message:findi("beasts") → otherwise | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L13) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 15>16 | e.message:findi("weapons") → player:GetFactionValue(NPC) \>= 100 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L17) Fill, Froglok, Two, javelins, required, bounder, weapons, goblin |
| event\_say · 15>18 | e.message:findi("weapons") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L19) Iksar, anything, resident |
| event\_say · 15>20 | e.message:findi("weapons") → otherwise | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L21) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 23>24 | e.message:findi("moglok") → player:GetFactionValue(NPC) \>= 100 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L25) \[assist Warlord Hikyg\] · Warlord, Hikyg, Swamp, Gate, Trooper, Moglok, encountered, difficulty, requested, situation, soldier · directions, question |
| event\_say · 23>26 | e.message:findi("moglok") → player:GetFactionValue(NPC) \>= 0 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L27) Iksar, anything, resident |
| event\_say · 23>28 | e.message:findi("moglok") → otherwise | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L29) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 31>32 | e.message:findi("Hikyg") → player:GetFactionValue(NPC) \>= 100 | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L33) Footman, Moglok, garrison, instruct, mission, swamp, note · request • SummonCursorItem A Sealed Note #18234 |
| event\_say · 31>35 | e.message:findi("Hikyg") → player:GetFactionValue(NPC) \>= 0 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L36) Iksar, anything, resident |
| event\_say · 31>37 | e.message:findi("Hikyg") → otherwise | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L38) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_trade · - | — | [L45 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L45) instructed, footmans, militia, return, full · request |
| event\_trade · 47 | player:GetFactionValue(NPC) \>= 100 and Full Footmans Pack #12430 + Militia's Pike #5131 | [L48 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Kyg.lua#L48) \[Memory of Sebilis\] · Kyg, Forge, War, Baron, Memory, Sebilis, legionnaire, footman's, audience, footman, subject • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Footman Head Plans #12475 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00473

**Drill Master Vygan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua)

NPC candidates 106078

**Inputs** · hail / militia pike / upgrade the partisan pike / what geozite tool / want a geozite tool / true warrior of the legion / partisan of cabilis

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L3) Drill, Master, Legion, Cabilis, chitchat, fortress, summoned, chosen, guild · directions |
| event\_say · 4>5 | e.message:findi("militia pike") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L6) \[geozite tool / desire to upgrade the partisan pike\] · Cabilis, performed, partisan, pursuits, upgraded, warriors · question |
| event\_say · 4>7 | e.message:findi("militia pike") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L8) Iksar, anything, resident |
| event\_say · 4>9 | e.message:findi("militia pike") → otherwise | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L10) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 12>13 | e.message:findi("upgrade the partisan pike") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L14) Someone, Iksar, swamplands, escaping, partisan, smuggled, contact · request |
| event\_say · 12>15 | e.message:findi("upgrade the partisan pike") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L16) Iksar, anything, resident |
| event\_say · 12>17 | e.message:findi("upgrade the partisan pike") → otherwise | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L18) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 20>21 | e.message:findi("what geozite tool") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L22) \[want a geozite tool\] · Geozite, Tool, Legion, Cabilis, broodling, necessary, serrated, warriors, produce · question |
| event\_say · 20>23 | e.message:findi("what geozite tool") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L24) Iksar, anything, resident |
| event\_say · 20>25 | e.message:findi("what geozite tool") → otherwise | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L26) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 28>29 | e.message:findi("want a geozite tool") → player:GetFactionValue(NPC) \>= 100 | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L30) Cabilis, scorpions, scorpion, combine, pincers, satchel · request, directions • SummonCursorItem Pincer Satchel #17993 |
| event\_say · 28>32 | e.message:findi("want a geozite tool") → player:GetFactionValue(NPC) \>= 0 | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L33) Iksar, anything, resident |
| event\_say · 28>34 | e.message:findi("want a geozite tool") → otherwise | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L35) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 37>38 | e.message:findi("true warrior of the legion") → player:GetFactionValue(NPC) \>= 100 | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L39) Legion, claim, proof, wrath |
| event\_say · 37>40 | e.message:findi("true warrior of the legion") → player:GetFactionValue(NPC) \>= 0 | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L41) Iksar, anything, resident |
| event\_say · 37>42 | e.message:findi("true warrior of the legion") → otherwise | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L43) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_say · 45>46 | e.message:findi("partisan of cabilis") → player:GetFactionValue(NPC) \>= 100 | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L47) Bah, Report, Drill, Masters, incompetence, broodling, overcome, pray |
| event\_say · 45>48 | e.message:findi("partisan of cabilis") → player:GetFactionValue(NPC) \>= 0 | [L49 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L49) Iksar, anything, resident |
| event\_say · 45>50 | e.message:findi("partisan of cabilis") → otherwise | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L51) Hiss, Fool, Fear, Legion, Cabilis, Leave, ally · standing, conflict |
| event\_trade · - | — | [L58 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L58) partisan, militia, traitor, escort, wield |
| event\_trade · 60 | Guild Summons #18203 | [L61 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L61) \[a partisan of Cabilis / militia pike\] · Hmmph, Drill, Masters, Cabilis, blacksmithing, broodlings, partisan's, partisan, rewarded · trade, question • Faction Legion of Cabilis #441 100 • Faction Cabilis Residents #440 25 • Faction Scaled Mystics #445 25 • Faction Crusaders of Greenmist #442 25 • Faction Swift Tails #444 25 • QuestReward copper math.random(0,5) · silver math.random(0,2) · Partisan's Pike #5130 · exp 0 |
| event\_trade · 69 | player:GetFactionValue(NPC) \>= 100 and Froglok Escort Fife #12675 + An Iksar Head #12677 + Partisan's Pike #5130 | [L70 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L70) \[geozite tool\] · Past, mancatchers, militiaman, expected, perfomed, geozite • Faction Legion of Cabilis #441 10 • Faction Cabilis Residents #440 2 • Faction Scaled Mystics #445 2 • Faction Crusaders of Greenmist #442 2 • Faction Swift Tails #444 2 • QuestReward Militia's Pike #5131 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 77 | player:GetFactionValue(NPC) \>= 100 and Full Pincer Satchel #12658 | [L78 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Drill_Master_Vygan.lua#L78) \[geozite tool\] · Cabilis, Lord, instructed, obviously, desires, geozite, upgrade · request, gratitude • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward pool Note to Iksar Lord #18213 \| Note to Iksar Lord #18211 \| Note to Iksar Lord #18210 · XP 0 · coin math.random(10)c math.random(10)s math.random(3)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00474

**Grand Master Glox** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grand_Master_Glox.lua)

NPC candidates 106100

**Inputs** · hail / trial of agility / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") | [L4 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grand_Master_Glox.lua#L4) greeting, reaction, shows |
| event\_say · 2>5 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("trial of agility") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grand_Master_Glox.lua#L6) \[ready\] · agility, claimed, others, tested, ready · question |
| event\_say · 2>7>8 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("ready") → player:GetFactionValue(NPC) \>= 100 | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grand_Master_Glox.lua#L9) prepared, hope, spar • CastSpell 2064, player.ID, 0, 1 |
| event\_say · 2>7>11 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("ready") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grand_Master_Glox.lua#L12) Swifttail, Caste, desires, further, service, share |
| event\_say · 2>7>13 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("ready") → otherwise | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grand_Master_Glox.lua#L14) Leave, Swifttail, Caste, friend, longer, warn · standing |
| event\_say · 17>18 | otherwise → e.message:findi("hail") | [L19 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grand_Master_Glox.lua#L19) greeting, reaction, shows |
| event\_trade · - | — | [L26 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grand_Master_Glox.lua#L26) disappointment, confusion, implying, suddenly, realize |
| event\_trade · 28 | Guild Summons #18204 | [L29 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grand_Master_Glox.lua#L29) Master, Bain, meditation, callused, forearms, forward, heavily · directions • Faction Swift Tails #444 200 • Faction Legion of Cabilis #441 50 • QuestReward Shackle of Dust #4190 · exp 1000 |
| event\_trade · 34 | Illegible Note: Helm #14788 | [L35 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grand_Master_Glox.lua#L35) Grand, Master, Xlixinar, incoherently, immediately, intructions, meditation, whispering • QuestReward Note from Glox #18980 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 37 | a Tiny Collar #14782 + Star Ruby #10032 + Star Ruby #10032 | [L38 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grand_Master_Glox.lua#L38) slightly, nods • QuestReward Glox Reference #14783 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00475

**Grype** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Grype.lua)

NPC candidates 106004

**Inputs** · hail / blue talon / stein

Source text matches [T00347](../../zones/cabeast/t-cabeast.md#t00347). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00476

**Haggle Baron Klok** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Haggle_Baron_Klok.lua)

NPC candidates 106060

**Inputs** · hail

Source text matches [T00348](../../zones/cabeast/t-cabeast.md#t00348). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00477

**Half Elf Maiden** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Half_Elf_Maiden.lua)

NPC candidates 106023

**Inputs** · hail

Source text matches [T00349](../../zones/cabeast/t-cabeast.md#t00349). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00478

**Hierophant Dexl** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Dexl.lua)

NPC candidates 106101

**Inputs** · Hail / di nozok sent / sisters / vagnar

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("Hail") | [L6 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Dexl.lua#L6) \[sent\] · Bah, Away, preocupied, continues, examining, chanting, ignores · standing, question |
| event\_say · 4>7>8 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("di nozok sent") → player:GetFactionValue(NPC) \>= 100 | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Dexl.lua#L9) \[Sisters of Scale\] · Egg, Sisters, Scale, Channeler, hierophant, splatters, holding, cudgel, female · request, directions · variable |
| event\_say · 4>7>10 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("di nozok sent") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Dexl.lua#L11) Scaled, Mystics, assisting, obtain, wills, seek · directions |
| event\_say · 4>7>12 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("di nozok sent") → otherwise | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Dexl.lua#L13) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 4>15 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("sisters") | [L16 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Dexl.lua#L16) Hmmph, Sisters, Scale, Vagnar, channeler, legendary, clothing, retrieve, mystics · directions, question • DoAnim 33 |
| event\_say · 4>18 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("vagnar") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Dexl.lua#L19) Lord, Hierophant, channeler, competent, material, supplies, capable · standing |
| event\_say · 21>22 | otherwise → e.message:findi("Hail") | [L23 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Dexl.lua#L23) Bah, Away, preocupied, continues, examining, chanting, ignores · standing, question |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 100 and Iron Cudgel of the Channeler #5145 + An Iksar Skull #12748 + An Iksar Skull #12750 + An Iksar Skull #12749 | [L32 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Dexl.lua#L32) Sisters, Scale, Dexl, Whew, hierophant's, returned, rewarded, ancient, cudgel · request, question • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • QuestReward Iron Cudgel of the Hierophant #5146 · XP 140000 · coin 0c 0s 0g 10p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00479

**Hierophant Granix** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Granix.lua)

NPC candidates 106114

**Inputs** · hail / visions / dreams cloud your mind

Source text matches [T00351](../../zones/cabeast/t-cabeast.md#t00351). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00480

**Hierophant Oxyn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua)

NPC candidates 106103

**Inputs** · hail / temple tasks / daily tasks / mud crabs / lost skulls / iron cudgel / larger problem / ancient skull / liquid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L6) \[temple tasks\] · Hierophants, Cabilis, Scale, Mystics, petitioners, ancients, guidance, temple, guide · greeting, question |
| event\_say · 7 | e.message:findi("temple tasks") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L8) \[perform daily tasks.\] · Temple, Terror, Scaled, Mystics, Crusaders, Greenmist, necessary, brothers, requires, perform, upkeep |
| event\_say · 9>10 | e.message:findi("daily tasks") → player:GetFactionValue(NPC) \>= 100 | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L11) \[mud crabs\] · Component, Scaled, Mystics, importantly, components, following, devotion, mosquito · request, trade • SummonCursorItem Component Mortar #17020 |
| event\_say · 9>13 | e.message:findi("daily tasks") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L14) Scaled, Mystics, assisting, obtain, wills, seek · directions |
| event\_say · 9>15 | e.message:findi("daily tasks") → otherwise | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L16) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 18 | e.message:findi("mud crabs") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L19) Mud, Lake, Ill, Omen, crustaceans, mudcaked, handful, forage, shores · directions |
| event\_say · 21>22 | e.message:findi("lost skulls") → player:GetFactionValue(NPC) \>= 100 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L23) Trilac, Brotherhoods, Crusaders, Every, disappearance, clairvoyants, petitioner, ancients, intruder · request, conflict |
| event\_say · 21>24 | e.message:findi("lost skulls") → player:GetFactionValue(NPC) \>= 0 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L25) Scaled, Mystics, assisting, obtain, wills, seek · directions |
| event\_say · 21>26 | e.message:findi("lost skulls") → otherwise | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L27) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 29 | e.message:findi("iron cudgel") | [L30 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L30) \[lost skulls\] · Iron, Cudgel, Clairvoyant, mistaken, looking, finger, gather, handed · request, directions, standing • DoAnim 170 |
| event\_say · 33>34 | e.message:findi("larger problem") → player:GetFactionValue(NPC) \>= 100 | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L35) \[assist in collecting the ancient skulls\] · collecting, hierophant, original, supposed, ancient · conflict |
| event\_say · 33>36 | e.message:findi("larger problem") → player:GetFactionValue(NPC) \>= 0 | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L37) Scaled, Mystics, assisting, obtain, wills, seek · directions |
| event\_say · 33>38 | e.message:findi("larger problem") → otherwise | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L39) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 41>42 | e.message:findi("ancient skull") → player:GetFactionValue(NPC) \>= 100 | [L43 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L43) Hmmm, First, Cleansers, Outlands, Hand, clairvoyant, prepared, unbroken, prowess, cudgel · request, directions, standing |
| event\_say · 41>44 | e.message:findi("ancient skull") → player:GetFactionValue(NPC) \>= 0 | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L45) Scaled, Mystics, assisting, obtain, wills, seek · directions |
| event\_say · 41>46 | e.message:findi("ancient skull") → otherwise | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L47) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 49>50 | e.message:findi("liquid") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L51) Rile, Crusaders, Greenmist, Seek, interlopers, determined, alchemist, corrupted, determine · directions |
| event\_trade · - | — | [L58 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L58) Trilac, Brotherhood, petitioner, cudgel, placed, skulls, three |
| event\_trade · 60 | player:GetFactionValue(NPC) \>= 0 and A note to Oxyn #3895 | [L61 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L61) \[liquid\] · Crusader, pleasure, prophecy, quickly, resting, visions · request • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 • QuestReward Bottle of Liquid Deklium #3892 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 65 | player:GetFactionValue(NPC) \>= 0 and Chunk of Tynnonium #3886 | [L66 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L66) Seek, Rile's, Librarian, Zimor, instruct, creator, further, learned, torment · request, directions • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 • QuestReward Note to Librarian Zimor #3893 + Chunk of Tynnonium #3886 · exp 5000 |
| event\_trade · 71 | player:GetFactionValue(NPC) \>= 100 and Full Component Mortar #12403 | [L72 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L72) \[lost skulls / iron cudgel of the clairvoyant\] · Oxyn, clairvoyant, nourishment, appreciate, broodlings, furscales · gratitude, trade • Faction Scaled Mystics #445 2 • Faction Legion of Cabilis #441 1 • QuestReward Cursed Wafers #12406 + Cursed Wafers #12406 · exp 50 |
| event\_trade · 77 | player:GetFactionValue(NPC) \>= 100 and Morgl Skull #12721 + Logrin Skull #12722 + Waz Skull #12723 + Iron Cudgel of the Petitioner #5140 | [L78 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L78) \[much larger problem\] · Excellent, clairvoyant, yourself, missing, problem, cudgel · standing • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 5 • QuestReward Iron Cudgel of the Clairvoyant #5141 · XP 2000 · coin 0c 0s 0g 1p |
| event\_trade · 83 | player:GetFactionValue(NPC) \>= 100 and Skull with I #12724 + Skull with II #12725 + Iron Cudgel of the Clairvoyant #5141 | [L84 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Oxyn.lua#L84) \[the chosen saviour\] · Hierophant, Zand, ancient, collect, further, saviour, chosen · request, directions · variable • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 5 • QuestReward Iron Cudgel of the Seer #5142 · XP 60000 · coin 0c 0s 5g 1p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00481

**Hierophant Zand** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Hierophant_Zand.lua)

NPC candidates 106102

**Inputs** · chosen savior / hail / no / yes / skulls of di nozok

Source text matches [T00353](../../zones/cabeast/t-cabeast.md#t00353). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00482

**Himart Kichith** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Himart_Kichith.lua)

NPC candidates 106017

**Inputs** · hail / rare scroll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Himart_Kichith.lua#L3) \[rare scrolls\] · Himart, Kichith, Scaled, Mystics, storekeeper, interested, knowledge, valuable, looking · greeting |
| event\_say · 4 | e.message:findi("rare scroll") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Himart_Kichith.lua#L5) Talisman, Jasinth, Spirit, Scale, Cripple, Cannibalize, remaining, surfaced, scrolls, happen, indeed · request, directions |
| event\_trade · 13 | count \> 0 | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Himart_Kichith.lua#L15) knowledge, gained, today, both • QuestReward pool Spell: Talisman of Shadoo #19267 \| Spell: Shroud of the Spirits #19271 \| Spell: Torrent of Poison #19274 \| Spell: Insidious Decay #19266 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00483

**Klok Dytar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Dytar.lua)

NPC candidates 106049

**Inputs** · Hail

Source text matches [T00355](../../zones/cabeast/t-cabeast.md#t00355). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00484

**Klok Ephmir** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Ephmir.lua)

NPC candidates 106048

**Inputs** · hail / i need thinly sliced froglok / sharpen.\*disk / outlander

Source text matches [T00356](../../zones/cabeast/t-cabeast.md#t00356). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00485

**Klok Foxmyr** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Foxmyr.lua)

NPC candidates 106047

**Inputs** · Hail

Source text matches [T00357](../../zones/cabeast/t-cabeast.md#t00357). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00486

**Klok Gogon** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Gogon.lua)

NPC candidates 106046

**Inputs** · Hail

Source text matches [T00358](../../zones/cabeast/t-cabeast.md#t00358). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00487

**Klok Hoga** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Hoga.lua)

NPC candidates 106053

**Inputs** · Hail

Source text matches [T00359](../../zones/cabeast/t-cabeast.md#t00359). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00488

**Klok Ixmid** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Ixmid.lua)

NPC candidates 106045

**Inputs** · Hail

Source text matches [T00360](../../zones/cabeast/t-cabeast.md#t00360). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00489

**Klok Mugruk** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Mugruk.lua)

NPC candidates 106059

**Inputs** · Hail / bristle silk / curscale armor / ^small service / perform.\* small service

Source text matches [T00361](../../zones/cabeast/t-cabeast.md#t00361). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00490

**Klok Poklon** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Poklon.lua)

NPC candidates 106055

**Inputs** · hail / talon southpaw / Sisters of Scale / What memory of Sebilis? / What steelhead gang? / lager

Source text matches [T00362](../../zones/cabeast/t-cabeast.md#t00362). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00491

**Klok Scaznar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Scaznar.lua)

NPC candidates 106052

**Inputs** · Hail

Source text matches [T00363](../../zones/cabeast/t-cabeast.md#t00363). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00492

**Klok Tempar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Tempar.lua)

NPC candidates 106051

**Inputs** · Hail

Source text matches [T00364](../../zones/cabeast/t-cabeast.md#t00364). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00493

**Klok Unlar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Unlar.lua)

NPC candidates 106058

**Inputs** · hail / bugrin / bixie berry pie / mudcomb muffin / mist myre pudding / honey berry pie / cactus tart / whipped hunkle pear pie / lichen clover sweet bread

Source text matches [T00365](../../zones/cabeast/t-cabeast.md#t00365). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00494

**Klok Vednir** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Vednir.lua)

NPC candidates 106050

**Inputs** · Hail

Source text matches [T00366](../../zones/cabeast/t-cabeast.md#t00366). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00495

**Klok Wyga** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Klok_Wyga.lua)

NPC candidates 106054

**Inputs** · Hail

Source text matches [T00367](../../zones/cabeast/t-cabeast.md#t00367). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00496

**Librarian Zimor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Librarian_Zimor.lua)

NPC candidates 106061

**Inputs** · hail

Source text matches [T00368](../../zones/cabeast/t-cabeast.md#t00368). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00497

**Lord Gikzic** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Lord_Gikzic.lua)

NPC candidates 106108

**Inputs** · hail / knight in training / test of a pawn / greater concern / retrieve the tome

Source text matches [T00369](../../zones/cabeast/t-cabeast.md#t00369). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00498

**Lord Korzin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Lord_Korzin.lua)

NPC candidates 106107

**Inputs** · hail / eternal suffering / sent / accept the calling

Source text matches [T00370](../../zones/cabeast/t-cabeast.md#t00370). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00499

**Lord Qyzar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Lord_Qyzar.lua)

NPC candidates 106106

**Inputs** · hail / 371 AG.\* Rile \| Rile.\* 371 AG / zealot khukri / chalp diagram / rescue grizzle / matter of betrayal / visceral dagger / greenmist

Source text matches [T00371](../../zones/cabeast/t-cabeast.md#t00371). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00500

**Master Bain** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Master_Bain.lua)

NPC candidates 106099

**Inputs** · Hail / Grand Master Glox / ready to train / menial tasks / tailor training bags / master rinmark

Source text matches [T00372](../../zones/cabeast/t-cabeast.md#t00372). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00501

**Master Glox** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Master_Glox.lua)

NPC candidates 106120

**Inputs** · hail

Source text matches [T00373](../../zones/cabeast/t-cabeast.md#t00373). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00502

**Master Niska** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Master_Niska.lua)

NPC candidates 106097

**Inputs** · hail / no / yes / shackle of rock / fists of talon / troubles with.\* outlander / will be your personal courier

Source text matches [T00374](../../zones/cabeast/t-cabeast.md#t00374). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00503

**Master Raska** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Master_Raska.lua)

NPC candidates 106098

**Inputs** · hail / whiff / second shackle / shackle.\* stone / task.\* cleansing / gandan tailfist / whistling fist

Source text matches [T00375](../../zones/cabeast/t-cabeast.md#t00375). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00504

**Prime Hierophant Vek** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Prime_Hierophant_Vek.lua)

NPC candidates 106104

**Inputs** · hail / unique weapon

Source text matches [T00376](../../zones/cabeast/t-cabeast.md#t00376). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00464

**Prime Patriarch Vuzx** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/%23Prime_Patriarch_Vuzx.lua)

NPC candidates 106084

**Inputs** · hail / powers

Source text matches [T00337](../../zones/cabeast/t-cabeast.md#t00337). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00505

**Sarth Scarscale** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Sarth_Scarscale.lua)

NPC candidates 106011

**Inputs** · Hail / mantle of a crusader / armor / bracers / greaves / mask / breastplate

Source text matches [T00377](../../zones/cabeast/t-cabeast.md#t00377). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00506

**Shezlie Furscale** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Shezlie_Furscale.lua)

NPC candidates 106012

**Inputs** · hail / oxyn sent me / collect some more bundle / payment

Source text matches [T00378](../../zones/cabeast/t-cabeast.md#t00378). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00507

**Sirtha Scarscale** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Sirtha_Scarscale.lua)

NPC candidates 106010

**Inputs** · Hail / Rile / armor / helm / boots / gauntlets / vambraces

Source text matches [T00379](../../zones/cabeast/t-cabeast.md#t00379). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00508

**Smithy Bashdyn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Smithy_Bashdyn.lua)

NPC candidates 106040

**Inputs** · Hail

Source text matches [T00380](../../zones/cabeast/t-cabeast.md#t00380). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00509

**Smithy Krikt** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Smithy_Krikt.lua)

NPC candidates 106112

**Inputs** · Hail / wares / assist

Source text matches [T00381](../../zones/cabeast/t-cabeast.md#t00381). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00510

**Smithy Qag** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Smithy_Qag.lua)

NPC candidates 106041

**Inputs** · Hail / new project / interested / infused scale / infused sheet / temper / limited success / second ingredient

Source text matches [T00382](../../zones/cabeast/t-cabeast.md#t00382). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00511

**Smithy Vyx** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Smithy_Vyx.lua)

NPC candidates 106038

**Inputs** · Hail

Source text matches [T00383](../../zones/cabeast/t-cabeast.md#t00383). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00512

**Smithy Xzatik** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Smithy_Xzatik.lua)

NPC candidates 106111

**Inputs** · Hail / cabilis scale mail / imbued mail / skyiron targ shields / work skyiron

Source text matches [T00384](../../zones/cabeast/t-cabeast.md#t00384). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00513

**Smithy Ygen** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Smithy_Ygen.lua)

NPC candidates 106042

**Inputs** · Hail

Source text matches [T00385](../../zones/cabeast/t-cabeast.md#t00385). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00514

**Soulbinder Shakar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Soulbinder_Shakar.lua)

NPC candidates 106117

**Inputs** · Hail / bind my soul

Source text matches [T00386](../../zones/cabeast/t-cabeast.md#t00386). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00515

**Squire Gristle** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Squire_Gristle.lua)

NPC candidates 106082

**Inputs** · hail / yes / no

Source text matches [T00387](../../zones/cabeast/t-cabeast.md#t00387). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00516

**The Toilmaster** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/The_Toilmaster.lua)

NPC candidates 106066

**Inputs** · hail / hammer / bag / pebbles / who.\* king

Source text matches [T00388](../../zones/cabeast/t-cabeast.md#t00388). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00517

**Trooper Azalin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Azalin.lua)

NPC candidates 106067

**Inputs** · Hail

Source text matches [T00389](../../zones/cabeast/t-cabeast.md#t00389). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00518

**Trooper Begzei** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Begzei.lua)

NPC candidates 106068

**Inputs** · Hail

Source text matches [T00390](../../zones/cabeast/t-cabeast.md#t00390). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00519

**Trooper Byzin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Byzin.lua)

NPC candidates 106075

**Inputs** · Hail

Source text matches [T00391](../../zones/cabeast/t-cabeast.md#t00391). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00520

**Trooper Feglesh** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Feglesh.lua)

NPC candidates 106070

**Inputs** · Hail

Source text matches [T00392](../../zones/cabeast/t-cabeast.md#t00392). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00521

**Trooper Fryp** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Fryp.lua)

NPC candidates 106062

**Inputs** · hail / sign

Source text matches [T00393](../../zones/cabeast/t-cabeast.md#t00393). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00522

**Trooper Googin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Googin.lua)

NPC candidates 106076

**Inputs** · Hail

Source text matches [T00394](../../zones/cabeast/t-cabeast.md#t00394). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00523

**Trooper Ishlin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Ishlin.lua)

NPC candidates 106073

**Inputs** · Hail

Source text matches [T00395](../../zones/cabeast/t-cabeast.md#t00395). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00524

**Trooper Keplar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Keplar.lua)

NPC candidates 106074

**Inputs** · Hail

Source text matches [T00396](../../zones/cabeast/t-cabeast.md#t00396). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00525

**Trooper Nagraz** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Nagraz.lua)

NPC candidates 106063

**Inputs** · Hail

Source text matches [T00397](../../zones/cabeast/t-cabeast.md#t00397). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00526

**Trooper Nishnish** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Nishnish.lua)

NPC candidates 106072

**Inputs** · hail / sign the restraining order

Source text matches [T00398](../../zones/cabeast/t-cabeast.md#t00398). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00527

**Trooper Rofylin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Rofylin.lua)

NPC candidates 106071

**Inputs** · Hail

Source text matches [T00399](../../zones/cabeast/t-cabeast.md#t00399). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00528

**Trooper Shestar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Trooper_Shestar.lua)

NPC candidates 106069

**Inputs** · Hail / shestar scaled coif?

Source text matches [T00400](../../zones/cabeast/t-cabeast.md#t00400). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00529

**War Baron Eator** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/War_Baron_Eator.lua)

NPC candidates 106080

**Inputs** · Hail / memory / trooper

Source text matches [T00401](../../zones/cabeast/t-cabeast.md#t00401). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00530

**War Historian Kobl** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/War_Historian_Kobl.lua)

NPC candidates 106037

**Inputs** · Hail / materials / ink / parchment

Source text matches [T00402](../../zones/cabeast/t-cabeast.md#t00402). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00531

**Weaponsmith Grugl** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Weaponsmith_Grugl.lua)

NPC candidates 106039

**Inputs** · hail / footmans pike / soldier pike / trooper pike / legionnaire mancatcher / champions mancatcher

Source text matches [T00403](../../zones/cabeast/t-cabeast.md#t00403). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00532

**Zazlan Furscale** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabeast/Zazlan_Furscale.lua)

NPC candidates 106013

**Inputs** · hail / oxyn sent me / collect more rare supplies / payment

Source text matches [T00404](../../zones/cabeast/t-cabeast.md#t00404). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

