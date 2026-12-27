# Lesser Faydark · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a brownie noble](#i03826) · [a dark elf courier](#i03827) · [a Wayfarer](#i03811) · [Averna Eisley](#i03812) · [Bryn Fynndel](#i03813) · [Cognoggin](#i03814) · [Dragoon Szorn](#i03815) · [Elwinn Prelliaen](#i03816) · [Glidara Myllar](#i03817) · [Grynnaf Einoom](#i03818) · [Kalayia Woodwhisper](#i03819) · [Larik Z-Vole](#i03820) · [pained unicorn](#i03828) · [player](#i03829) · [Princess Joleena](#i03821) · [Reanimated Minion](#i03822) · [Scout Rahjiq](#i03823) · [tainted brownie](#i03830) · [Taskmaster Mirot](#i03810) · [Taskmaster Mirot](#i03824) · [Trudo Frugrin](#i03825)

## I03826

**a brownie noble** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/a_brownie_noble.lua)

NPC candidates 57157

**Inputs** · hail \| Enchanter / faith / items

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") and player:Class()=="Enchanter" | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/a_brownie_noble.lua#L5) Long, Wouldn't, afraid, needed, agree, close, faith · question |
| event\_say · 6 | e.message:findi("faith") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/a_brownie_noble.lua#L7) Despite, forgotten, knowledge, distance, niceties, retained · directions |
| event\_say · 8 | e.message:findi("items") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/a_brownie_noble.lua#L9) Gnomish, Candy, Koada, Dal, Silk, Feir, Champagne, Dwarven, Steel, koada'dal, feir'dal |
| event\_trade · 16 | ? #52944 + ? #52948 + ? #52940 + ? #57921 and player:HasItem(52952) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(119184) | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/a_brownie_noble.lua#L17) Kael, harnessing, intentions, sufficient, possessed, purifying · request • AddEXP 10000 • set\_global "ench\_epic", "8", 5, "F" |
| event\_trade · 21 | qglobals\["ench\_epic"\] == "8" and ? #52946 and player:HasItem(52952) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(119184) | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/a_brownie_noble.lua#L22) fragment, crystal, imagine, unified, power • AddEXP 10000 • SummonItem ? #52957 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03827

**a dark elf courier** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/a_dark_elf_courier.lua)

NPC candidates 59159

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "CourierDepop", 10000 |
| event\_timer · 11 | NPC.X == 1150 and NPC.Y == -885 | stop\_timer "CourierDepop" • depop |

## I03811

**a Wayfarer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/%2523a_Wayfarer.lua)

NPC candidates 57153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Taskmaster\_Mirot · 57150, 1 |

## I03812

**Averna Eisley** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Averna_Eisley.lua)

Empty file. No dialogue inferred.

## I03813

**Bryn Fynndel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Bryn_Fynndel.lua)

NPC candidates 57075

**Inputs** · hail / morin sent me / shadowed men

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Bryn_Fynndel.lua#L7) traveler, closely, watched, gather, powers · request, greeting |
| event\_say · 8 | e.message:findi("morin sent me") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Bryn_Fynndel.lua#L9) \[shadowed men\] · Morin, Shadowbane, Kithicor, Forest, personally, involved, shadowed, tendrils, believe · question |
| event\_say · 10 | e.message:findi("shadowed men") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Bryn_Fynndel.lua#L11) contingent, purposes, recently, shadowed, unknown · request |
| event\_trade · 18 | Shadowed Code Book #20636 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Bryn_Fynndel.lua#L19) Excellent, According, Ghoul, Boss, Glidara, Myllar, messenger, alerted, missing, danger, probes · request, warning · variable • SummonItem Warning to Glidara #20635 • spawn2 Glidara\_Myllar · 57058, 0, 0, 2557, 63, -6.75, 0 |
| event\_trade · 22 | Orders for Bryn #20639 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Bryn_Fynndel.lua#L23) Ghoul, Boss, Orc, Impaler, Safe, adventurer, defeated, journeys, weaponry, finest · request • SummonItem Orc Impaler #7330 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03814

**Cognoggin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Cognoggin.lua)

NPC candidates 57028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Cognoggin.lua#L5) Time · conflict · variable |

## I03815

**Dragoon Szorn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Dragoon_Szorn.lua)

NPC candidates 57063

**Inputs** · missing shipment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("missing shipment") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Dragoon_Szorn.lua#L7) \[hate be my guide\] · Seek, Ennixy, mountains, steamfont, typically, homeland, guide · directions |
| event\_trade · 13 | Crate of Teir\`Dal Provisions #19030 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Dragoon_Szorn.lua#L14) \[missing shipment\] · Finally, Neriak, Naythox, Thex's, importance, obedience, personal, retrieve, services · request · variable • SummonItem Receipt for Provisions Crate #19029 |
| event\_trade · 16 | Missing Teir\`Dal Crate #19028 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Dragoon_Szorn.lua#L17) However, Teir, Dal, Empire, Naythox, Thex, Ithvol, Fier, Innoruuk, unfortunate, importance, provisions, disciple, fier'dal · request • SummonItem Voucher of Service to Naythox #12499 • GiveCash 0, 0, 0, eq.ChooseRandom(2, 3, 4, 5) |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03816

**Elwinn Prelliaen** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Elwinn_Prelliaen.lua)

Empty file. No dialogue inferred.

## I03817

**Glidara Myllar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Glidara_Myllar.lua)

NPC candidates 57058

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Glidara_Myllar.lua#L7) Speak, quickly, shadow, undead, begun, every |
| event\_trade · 14 | Warning to Glidara #20635 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Glidara_Myllar.lua#L15) Ghoul, Boss, Invade, Kithicor, information, hopefully, inquiries, received, retrieve · request, directions, question • SummonItem Glidara's Ring #20640 |
| event\_trade · 17 | Glidara's Ring #20640 + Ghoul Boss' Log Book #20637 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Glidara_Myllar.lua#L18) Daring, Morin, Deliver, imprinted, open, seal, work · request · variable • SummonItem Sealed Ghoul Boss' Log Book #20638 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03818

**Grynnaf Einoom** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Grynnaf_Einoom.lua)

NPC candidates 57080, 57102

**Inputs** · hail / Who is the scalekeeper? / What rusty weapon?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Grynnaf_Einoom.lua#L6) Scalekeeper, looking, wonders, looks · question · variable |
| event\_say · 7 | e.message:findi("Who is the scalekeeper?") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Grynnaf_Einoom.lua#L8) \[rusty weapon\] · Nortlav, Yer, dragonslayer, impressed, dragons, lookin', killed · question |
| event\_say · 9 | e.message:findi("What rusty weapon?") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Grynnaf_Einoom.lua#L10) Aye, Norrath, surrounded, darkness, depths, dragon, killed |

## I03819

**Kalayia Woodwhisper** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Kalayia_Woodwhisper.lua)

Empty file. No dialogue inferred.

## I03820

**Larik Z-Vole** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Larik_Z-Vole.lua)

NPC candidates 57115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn a\_dark\_elf\_courier · 59159, 83, 0, -1150, 1930, 0, 0 |

## I03828

**pained unicorn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/pained_unicorn.lua)

NPC candidates 57035

**Inputs** · hail / corruption

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/pained_unicorn.lua#L4) Tunare's, Its, creatures, slickened, peaceful, glimmer, unusual |
| event\_say · 5 | e.message:findi("corruption") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/pained_unicorn.lua#L6) corruptions, underwater, sickness, channel, falling · request, directions |
| event\_trade · 13 | Kedge Cave Crystals #20691 + Ocean of Tears Seavines #20692 + Green Heartwood Branch #20693 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/pained_unicorn.lua#L14) Faydwer, corruption, channeled, anathema, cleansed, corrupt • SummonItem Gleaming Unicorn Horn #20694 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03829

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 15>17 | NPC:Class() == "Cleric" and e.item.ID == 9585 → qglobals\["cleric\_epic"\] \>= "4" and qglobals\["cleric\_epic\_lfay"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "cleric\_epic\_lfay", "1", 5, "F" |

## I03821

**Princess Joleena** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Princess_Joleena.lua)

NPC candidates 57010

**Inputs** · hail / fairie gold dust / wing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Princess_Joleena.lua#L7) Fairie, Princess, Joleena, amongst, nibble, people, homes, stay |
| event\_say · 8 | e.message:findi("fairie gold dust") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Princess_Joleena.lua#L9) \[who snatched my wing\] · Fairie, Gold, Dust, Hmmph, Faydwer, Prove, returned, snatched, magical, similar, stalker · request, trade, standing, question |
| event\_say · 10 | e.message:findi("wing") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Princess_Joleena.lua#L11) Clockwork, Guardian, Gearheart, remember, balding, blinded, glaring, mystery · standing |
| event\_trade · 17 | Glimmering Fairie Wing #12339 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Princess_Joleena.lua#L18) Pouch, Fairie, Gold, Dust, Its, properties, desired, magical, giants, proved · gratitude, trade, standing · variable • AddEXP 1500 • SummonItem Pouch of Gold Dust #12333 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03822

**Reanimated Minion** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Reanimated_Minion.lua)

NPC candidates 57154, 57155

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_timer · 4>7 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 57154) or (npc.NPCTypeID == 57155) or (npc.NPCTypeID == 57151) | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 16 | e.joined | set\_timer "aggrolink", 3 \* 1000 |
| event\_combat · 18 | otherwise | stop\_timer "aggrolink" |

## I03823

**Scout Rahjiq** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Scout_Rahjiq.lua)

NPC candidates 57112

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Scout_Rahjiq.lua#L9) Shar, Vahl, Official, Seal, Khati, Sha, business, pleasure, waiting, assist, person · standing |
| event\_trade · 15 | Official Seal of the Khati Sha #9031 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Scout_Rahjiq.lua#L16) appearing, attention, container, creatures, invisible · request, warning • [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Scout_Rahjiq.lua#L17) monolith, tendrils, together, grows, large • spawn2 #The\_Spirit\_of\_Malevolence · 57119, 0, 0, -1675, -337, 0, 0 |
| event\_trade · 19 | Totem of the Wolf #9034 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Scout_Rahjiq.lua#L20) returns, totem, wraps, gave, says • [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Scout_Rahjiq.lua#L21) Shar, Vahl, powerful, collect, release, spirits, master · request • SummonItem Official Seal of the Khati Sha #9031 • SummonItem Wrapped Wolf Totem #9035 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03830

**tainted brownie** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/tainted_brownie.lua)

NPC candidates 57096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_brownie · 57117, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03810

**Taskmaster Mirot** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/%2523Taskmaster_Mirot.lua)

NPC candidates 57150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_combat · 8 | e.joined | set\_timer "aggrolink", 3 \* 1000 • set\_timer "distance", 5 \* 1000 |
| event\_combat · 11 | otherwise | stop\_timer "aggrolink" • stop\_timer "distance" |
| event\_timer · 18 | e.timer == "depop" | stop\_timer "depop" • depop\_all 57153 • depop • signal Taskmaster\_Mirot · 57150, 2 |
| event\_timer · 23>26 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 57154) or (npc.NPCTypeID == 57155) | AddToHateList NPC.HateRandom, 1 |
| event\_timer · 31>34 | e.timer == "distance" → npc.valid and (npc.NPCTypeID == 57154 or npc.NPCTypeID == 57155) and (npc:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \> 200) | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/%2523Taskmaster_Mirot.lua#L36) minion, starts, calls |
| event\_death\_complete · - | — | [L43 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/%2523Taskmaster_Mirot.lua#L43) Mirot, ground, letter, pocket, falls, shirt |
| event\_death\_complete · - | — | stop\_timer "depop" |
| event\_death\_complete · - | — | signal Taskmaster\_Mirot · 57150, 2 |

## I03824

**Taskmaster Mirot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Taskmaster_Mirot.lua)

NPC candidates 57150

**Inputs** · hail \| cleric\_epic \| 4 / hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | qglobals\["cleric\_epic"\] ~= nil and qglobals\["cleric\_epic"\] \>= "4" and e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Taskmaster_Mirot.lua#L8) Its, recognition, interfere, moment, allow, heard • depop\_all 57152 • spawn2 #a\_Wayfarer · 57153, 0, 0, 3430, -13.5, -1.9, 180 • spawn2 #a\_Wayfarer · 57153, 0, 0, 3425, -25, -1.9, 330 • spawn2 #a\_Wayfarer · 57153, 0, 0, 3430, -33.5, -1.9, 0 • spawn2 #a\_Wayfarer · 57153, 0, 0, 3443, -25.5, -1.9, 360 • spawn2 #a\_Wayfarer · 57153, 0, 0, 3440, -33.5, -1.9, 270 • spawn2 #a\_Wayfarer · 57153, 0, 0, 3443, -15.5, -1.9, 360 |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Taskmaster_Mirot.lua#L20) available, currently, cleaning, setting, orcish · request |
| event\_spawn · - | — | spawn2 a\_Wayfarer · 57152, 0, 0, 3430, -13.5, -1.9, 180 |
| event\_spawn · - | — | spawn2 a\_Wayfarer · 57152, 0, 0, 3425, -25, -1.9, 330 |
| event\_spawn · - | — | spawn2 a\_Wayfarer · 57152, 0, 0, 3430, -33.5, -1.9, 0 |
| event\_spawn · - | — | spawn2 a\_Wayfarer · 57152, 0, 0, 3443, -25.5, -1.9, 360 |
| event\_spawn · - | — | spawn2 a\_Wayfarer · 57152, 0, 0, 3440, -33.5, -1.9, 270 |
| event\_spawn · - | — | spawn2 a\_Wayfarer · 57152, 0, 0, 3443, -15.5, -1.9, 360 |
| event\_signal · 35>36 | e.signal == 1 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(57153) | spawn2 #Taskmaster\_Mirot · 57151, 0, 0, 3420, -33.5, -1.9, 82 • spawn2 Reanimated\_Minion · 57154, 0, 0, 3430, -13.5, -1.9, 180 • spawn2 Reanimated\_Minion · 57154, 0, 0, 3425, -25, -1.9, 330 • spawn2 Reanimated\_Minion · 57154, 0, 0, 3430, -33.5, -1.9, 0 • spawn2 Reanimated\_Minion · 57155, 0, 0, 3443, -25.5, -1.9, 360 • spawn2 Reanimated\_Minion · 57155, 0, 0, 3440, -33.5, -1.9, 270 • spawn2 Reanimated\_Minion · 57155, 0, 0, 3443, -15.5, -1.9, 360 |
| event\_signal · 46 | e.signal == 2 | depop\_with\_timer |

## I03825

**Trudo Frugrin** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Trudo_Frugrin.lua)

NPC candidates 57059, 57103

**Inputs** · hail / lens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Trudo_Frugrin.lua#L7) complete, studies, charts, quite, busy · question |
| event\_say · 8 | e.message:findi("lens") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lfaydark/Trudo_Frugrin.lua#L9) course • SummonItem Telescope Lens #13275 |

