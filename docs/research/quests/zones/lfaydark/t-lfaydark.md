# Lesser Faydark · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dark elf courier](#t02344) · [a pixie trickster](#t02345) · [Bryn Fynndel](#t02334) · [Dragoon Szorn](#t02335) · [Gearheart](#t02336) · [Glidara Myllar](#t02337) · [Grynnaf Einoom](#t02338) · [Khaliz the Mistrunner](#t02339) · [Larik Z-Vole](#t02340) · [pained unicorn](#t02346) · [Princess Joleena](#t02341) · [Scout Rahjiq](#t02332) · [Scout Rahjiq](#t02342) · [tainted brownie](#t02347) · [The Spirit of Malevolence](#t02333) · [Trudo Frugrin](#t02343)

## T02344

**a dark elf courier** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/a_dark_elf_courier.lua)

NPC candidates 57000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02345

**a pixie trickster** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/a_pixie_trickster.lua)

NPC candidates 57019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/a_pixie_trickster.lua#L8) ground, picks |

## T02334

**Bryn Fynndel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Bryn_Fynndel.lua)

NPC candidates 57075

**Inputs** · morin sent me / shadowed men

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("morin sent me") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Bryn_Fynndel.lua#L3) \[shadowed men\] · Morin, Shadowbane, Kithicor, Forest, personally, involved, shadowed, stalking, tendrils · question |
| event\_say · 4 | e.message:findi("shadowed men") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Bryn_Fynndel.lua#L5) contingent, purposes, recently, shadowed, unknown · request |
| event\_trade · 12 | Shadowed Code Book #20636 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Bryn_Fynndel.lua#L13) Excellent, According, Glidara, Myllar, messenger, alerted, missing, danger, probes · request, warning · variable • QuestReward Warning to Glidara #20635 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · 15 | Orders for Bryn #20639 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Bryn_Fynndel.lua#L16) Safe, adventurer, defeated, journeys, weaponry, impaler · request • QuestReward Orc Impaler #7330 · XP 15000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02335

**Dragoon Szorn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Dragoon_Szorn.lua)

NPC candidates 57063

**Inputs** · missing shipment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("missing shipment") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Dragoon_Szorn.lua#L9) \[hate be my guide\] · Seek, Ennixy, mountains, steamfont, typically, homeland, guide · directions |
| event\_trade · 15 | Crate of Teir\`Dal Provisions #19030 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Dragoon_Szorn.lua#L16) \[missing shipment\] · Finally, Neriak, Naythox, Thex's, importance, obedience, personal, retrieve, services · request · variable • QuestReward Receipt for Provisions Crate #19029 · XP 500 · coin 0c 0s 0g 1p |
| event\_trade · 18 | Missing Teir\`Dal Crate #19028 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Dragoon_Szorn.lua#L19) However, Teir, Dal, Empire, Naythox, Thex, Ithvol, Fier, Innoruuk, unfortunate, importance, provisions, disciple, fier'dal · request • QuestReward Voucher of Service to Naythox #12499 · XP 500 · coin 0c 0s 0g 1p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02336

**Gearheart** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Gearheart.lua)

NPC candidates 57054

**Inputs** · princess

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("princess") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Gearheart.lua#L3) Wizz, Clikk, Princess, Joleena, Move, along, court, holds, light, sun's |

## T02337

**Glidara Myllar** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Glidara_Myllar.lua)

NPC candidates 57058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Warning to Glidara #20635 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Glidara_Myllar.lua#L5) Invade, Kithicor, information, hopefully, inquiries, received, retrieve · request, directions, question • QuestReward Glidara's Ring #20640 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 7 | Glidara's Ring #20640 + Ghoul Boss' Log Book #20637 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Glidara_Myllar.lua#L8) Daring, Morin, Deliver, imprinted, i've, open, seal, work · request · variable • QuestReward Sealed Ghoul Boss' Log Book #20638 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02338

**Grynnaf Einoom** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Grynnaf_Einoom.lua)

NPC candidates 57102

**Inputs** · hail / scalekeeper / rusty weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Grynnaf_Einoom.lua#L3) Scalekeeper, looking, wonders, looks · question · variable |
| event\_say · 4 | e.message:findi("scalekeeper") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Grynnaf_Einoom.lua#L5) \[rusty weapon\] · Nortlav, Yer, dragonslayer, impressed, dragons, lookin', killed · question |
| event\_say · 6 | e.message:findi("rusty weapon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Grynnaf_Einoom.lua#L7) Aye, Norrath, surrounded, darkness, depths, dragon, killed |

## T02339

**Khaliz the Mistrunner** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Khaliz_the_Mistrunner.lua)

NPC candidates 57006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 20000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T02340

**Larik Z-Vole** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Larik_Z-Vole.lua)

NPC candidates 57115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | unique\_spawn a\_dark\_elf\_courier · 57000, 37, 0, -1150, 1930, 0 |

## T02346

**pained unicorn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/pained_unicorn.lua)

NPC candidates 57035

**Inputs** · hail / corruption

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/pained_unicorn.lua#L3) Tunare's, Its, creatures, slickened, peaceful, glimmer, unusual |
| event\_say · 4 | e.message:findi("corruption") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/pained_unicorn.lua#L5) corruptions, underwater, sickness, channel, falling · request, directions |
| event\_trade · 12 | Kedge Cave Crystals #20691 + Ocean of Tears Seavines #20692 + Green Heartwood Branch #20693 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/pained_unicorn.lua#L13) Faydwer, corruption, channeled, anathema, cleansed, corrupt • QuestReward Gleaming Unicorn Horn #20694 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02341

**Princess Joleena** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Princess_Joleena.lua)

NPC candidates 57010

**Inputs** · hail / fairie gold dust / wing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Princess_Joleena.lua#L3) Fairie, Princess, Joleena, amongst, nibble, people, homes, stay |
| event\_say · 4 | e.message:findi("fairie gold dust") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Princess_Joleena.lua#L5) \[who snatched my wing\] · Fairie, Gold, Dust, Hmmph, Faydwer, Prove, returned, snatched, magical, similar, stalker · request, trade, standing, question |
| event\_say · 6 | e.message:findi("wing") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Princess_Joleena.lua#L7) Clockwork, Guardian, Gearheart, remember, balding, blinded, glaring, mystery · standing |
| event\_trade · 13 | A Glimmering Fairie Wing #12339 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Princess_Joleena.lua#L14) Pouch, Fairie, Gold, Dust, Its, properties, desired, magical, giants, proved · gratitude, trade, standing · variable • QuestReward Pouch of Gold Dust #12333 · XP 1500 · coin 0c 0s 0g 0p |

## T02332

**Scout Rahjiq** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/%23Scout_Rahjiq.lua)

NPC candidates 57112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |
| event\_trade · 14 | Totem of the Wolf #9034 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/%23Scout_Rahjiq.lua#L15) Shar, Vahl, powerful, collect, release, returns, spirits · request • QuestReward Official Seal of the Khati Sha #9031 + Wrapped Wolf Totem #9035 · exp 5000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02342

**Scout Rahjiq** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Scout_Rahjiq.lua)

NPC candidates 57112

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Scout_Rahjiq.lua#L3) Shar, Vahl, Official, Seal, Khati, Sha, business, pleasure, waiting, assist, person · standing |
| event\_trade · 10 | Official Seal of the Khati Sha #9031 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Scout_Rahjiq.lua#L11) appearing, attention, container, creatures, invisible · request, warning • spawn2 #The\_Spirit\_of\_Malevolence · 57119, 0, 0, -1632, -349, 11, 0 • unique\_spawn #Scout\_Rahjiq · 57005, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02347

**tainted brownie** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/tainted_brownie.lua)

NPC candidates 57096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_brownie · 57117, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T02333

**The Spirit of Malevolence** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/%23The_Spirit_of_Malevolence.lua)

NPC candidates 57119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roar", 1000 |
| event\_timer · 6 | e.timer == "roar" | [L9 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/%23The_Spirit_of_Malevolence.lua#L9) monolith, tendrils, together, grows, large • stop\_timer "roar" • set\_timer "depop", 1800000 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_death\_complete · - | — | unique\_spawn Khaliz\_the\_Mistrunner · 57006, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T02343

**Trudo Frugrin** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Trudo_Frugrin.lua)

NPC candidates 57103

**Inputs** · hail / lens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Trudo_Frugrin.lua#L3) complete, studies, charts, quite, busy · question |
| event\_say · 4 | e.message:findi("lens") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lfaydark/Trudo_Frugrin.lua#L5) course • QuestReward A Telescope Lens #13275 · XP 0 · coin 0c 0s 0g 0p |

