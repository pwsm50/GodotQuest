# Timorous Deep · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dancing skeleton](#q05641) · [Alrik Farsight](#q05611) · [an Iksar master](#q05642) · [Avatar of Water](#q05612) · [Barrel Barge](#q05613) · [Bloated Belly](#q05614) · [Captains Skiff](#q05615) · [Cursed Traveler](#q05616) · [Dolgin Codslayer](#q05617) · [Draz Nurakk](#q05618) · [Draz Nurakks Image](#q05619) · [Drendico Metalbones](#q05620) · [Faydedar](#q05609) · [Faydedar](#q05621) · [Grandmaster Rinmark](#q05622) · [Island Shuttle](#q05623) · [Jhassad Oceanson](#q05624) · [Lheao](#q05625) · [Maidens Voyage](#q05626) · [Master Rinmark](#q05627) · [Muckskimmer](#q05628) · [Natasha Whitewater](#q05629) · [Omat Vastsea](#q05630) · [player](#q05643) · [Rinmark](#q05631) · [Scout Sihmoj](#q05610) · [Scout Sihmoj](#q05632) · [Shuttle I](#q05633) · [Shuttle II](#q05634) · [Shuttle III](#q05635) · [Shuttle IV](#q05636) · [The Great Oowomp](#q05637) · [Translocator Deela](#q05638) · [Translocator Jorbin](#q05639) · [Xiblin Fizzlebik](#q05640)

## Q05641

**a dancing skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/a_dancing_skeleton.lua)

NPC candidates 96088

**Inputs** · gomoz / talon southpaw / return the hand to cabilis

Source text matches [T05352](../../zones/timorous/t-timorous.md#t05352). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05611

**Alrik Farsight** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua)

NPC candidates 96032

**Inputs** · hail / ancient artifacts / ancient bowl \| ancient type of bowl / take the artifact

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFaction(NPC) \< 5 → e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua#L5) Fizzlebik, adventurer, artifacts, ancient, myself, search · greeting, question |
| event\_say · 3>6 | player:GetFaction(NPC) \< 5 → e.message:findi("ancient artifacts") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua#L7) artifacts, starting, pattern, remains, things |
| event\_say · 3>8 | player:GetFaction(NPC) \< 5 → e.message:findi("ancient bowl") or e.message:findi("ancient type of bowl") | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua#L9) Interesting, Looks, Part, Felwithe, paraphernalia, enchanters, interested, exploring, artifact · request, trade, question |
| event\_say · 3>10 | player:GetFaction(NPC) \< 5 → e.message:findi("take the artifact") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua#L11) Hah, Okay, Farios, Elianos, Felwithe, receipt · request • SummonCursorItem Crushed Pot #20457 |
| event\_say · 14>16 | player:GetFaction(NPC) \> 4 → random == 1 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua#L17) Slime, common, didn't, temper, sewer, speak |
| event\_say · 14>18 | player:GetFaction(NPC) \> 4 → random == 2 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua#L19) breath · standing, conflict, question |
| event\_say · 14>20 | player:GetFaction(NPC) \> 4 → random == 3 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua#L21) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| event\_trade · 28>29 | player:GetFaction(NPC) \< 5 → Receipt #20474 | [L30 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua#L30) Excellent, That's, discovered, answering, searching, artifact, position · question • QuestReward Ancient Pattern #18960 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 28>29>32 | player:GetFaction(NPC) \< 5 → Receipt #20474 → e.wp \>= 3 and e.wp \<= 10 | signal Xiblin\_Fizzlebik · 96035, 2, 30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 41 | e.wp == 8 | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua#L42) Xib, Still, isn't · question • signal Xiblin\_Fizzlebik · 96035, 1, 30 |
| event\_waypoint\_arrive · 45 | e.wp == 14 | [L46 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua#L46) Feels, universe, mumbles, little, grins, place |
| event\_signal · - | — | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Alrik_Farsight.lua#L51) Xib · question |
| event\_signal · - | — | signal Xiblin\_Fizzlebik · 96035, 3, 30 |

## Q05642

**an Iksar master** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua)

NPC candidates 96002

**Inputs** · hail / master rinmark / talon southpaw / Gomoz / return the hand to Cabilis / assist old Rinmark in completing his rock garden / whistling fists / student / test of patience \| trial of patience

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L4) oblivious, chanting, presence, humming, softly |
| event\_say · 5 | e.message:findi("master rinmark") | [L6 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L6) meditation, returns, squints, open |
| event\_say · 7 | e.message:findi("talon southpaw") | [L8 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L8) \[Gomoz / return the hand to Cabilis\] · Norrath, Another, Gomoz, Cabilis, meditation, lightning, finished, traveled, strikes · request, directions |
| event\_say · 9 | e.message:findi("Gomoz") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L10) Disciple, Gomoz, Talon, Southpaw's, Unfortunately, Kurn's, Tower, sciences, mystery, raiders, rumored, studied |
| event\_say · 11 | e.message:findi("return the hand to Cabilis") | [L12 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L12) Prove, Combined, allegiance, excavator, brutling, mandible, skulking · standing • SummonCursorItem Tattered Sack from Rinmark #17036 |
| event\_say · 14 | e.message:findi("assist old Rinmark in completing his rock garden") | [L15 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L15) Fill, Rile's, coldstone, following, meteorite, petrified, fragment · request, gratitude, trade, conflict • SummonCursorItem Empty Tin Box #17039 |
| event\_say · 17 | e.message:findi("whistling fists") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L18) Whistling, Fists, Supreme, Master, Tynn, Marthor, Trog, Brew, destruction, instruments, consider, flagons, founder |
| event\_say · 19 | e.message:findi("student") | [L20 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L20) Veltar, Whistling, Fists, accompanying, collapsed, delivered, legendary, questing · directions • SummonCursorItem Part of a Large Key #17040 |
| event\_say · 22 | e.message:findi("test of patience") or e.message:findi("trial of patience") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L23) Strike, patience, strategy, finally, insight, gained • unique\_spawn Grandmaster\_Rinmark · 96318, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · 32 | Full Sack for Master #12815 | [L33 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L33) Cabilis, mummified, reunited, wrinkled, within, pouch • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 • QuestReward Iksar Right Hand =\|- #12797 · exp 20000 |
| event\_trade · 37 | A Tin Box #12829 | [L38 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L38) \[assist old Rinmark in completing his rock garden\] · Hmmm, Rinmark, completing, complete, continue, familiar, pebbles · question • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 • QuestReward none · XP 30000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | A Pebble Filled Box #12836 | [L43 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/an_Iksar_master.lua#L43) \[student\] · Alas, celebration, graciously, completed, precious, rescuing · gratitude · variable • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 • QuestReward Shackle of Bronze #4195 · XP 30000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05612

**Avatar of Water** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Avatar_of_Water.lua)

NPC candidates 96086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_trade · 9 | player.Level \>= 46 and Orb of the Triumvirate #28023 | [L10 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Avatar_of_Water.lua#L10) determined, avatar, worthy, takes · standing • QuestReward Water Sprinkler of Nem Ankh #5532 · XP 200000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## Q05613

**Barrel Barge** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Barrel_Barge.lua)

NPC candidates 840

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_zone\_guild\_id() ~= -1 | depop |
| callback 22 · 19 | e.wp == 49 | MovePC 37, -1185, 1568, -4, 0 |

## Q05614

**Bloated Belly** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Bloated_Belly.lua)

NPC candidates 839

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_zone\_guild\_id() ~= -1 | depop |
| callback 22 · 19 | e.wp == 65 | MovePC 93, 1589, 4846, -161, 0 |

## Q05615

**Captains Skiff** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Captains_Skiff.lua)

NPC candidates 842

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_zone\_guild\_id() ~= -1 | depop |
| event\_signal · 9 | e.signal == 1 | start 4 |
| callback 22 · 18 | e.wp == 2 | Signal 2 |
| callback 34 · 18 | e.wp == 2 | MovePC 68, 3658, 476, -13, 0 |

## Q05616

**Cursed Traveler** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Cursed_Traveler.lua)

NPC candidates 96056

**Inputs** · hail

Source text matches [T05329](../../zones/timorous/t-timorous.md#t05329). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05617

**Dolgin Codslayer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Dolgin_Codslayer.lua)

NPC candidates 96018

**Inputs** · hail / beast / faydedar / risk it

Source text matches [T05330](../../zones/timorous/t-timorous.md#t05330). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05618

**Draz Nurakk** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Draz_Nurakk.lua)

NPC candidates 96003

Source text matches [T05331](../../zones/timorous/t-timorous.md#t05331). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05619

**Draz Nurakks Image** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Draz_Nurakks_Image.lua)

NPC candidates 96010

Source text matches [T05332](../../zones/timorous/t-timorous.md#t05332). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05620

**Drendico Metalbones** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Drendico_Metalbones.lua)

NPC candidates 96034

**Inputs** · hail

Source text matches [T05333](../../zones/timorous/t-timorous.md#t05333). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05609

**Faydedar** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/%23Faydedar.lua)

NPC candidates 96089

Source text matches [T05322](../../zones/timorous/t-timorous.md#t05322). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05621

**Faydedar** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Faydedar.lua)

NPC candidates 96089

Source text matches [T05334](../../zones/timorous/t-timorous.md#t05334). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05622

**Grandmaster Rinmark** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Grandmaster_Rinmark.lua)

NPC candidates 96318

Source text matches [T05335](../../zones/timorous/t-timorous.md#t05335). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05623

**Island Shuttle** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Island_Shuttle.lua)

NPC candidates 96075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_zone\_guild\_id() ~= -1 | depop |
| event\_signal · 9 | e.signal == 1 | start 3 |

## Q05624

**Jhassad Oceanson** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Jhassad_Oceanson.lua)

NPC candidates 96074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | player.Level \>= 46 and Orb of Clear Water #28048 + Orb of Frozen Water #28049 + Orb of Vapor #28050 | [L5 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Jhassad_Oceanson.lua#L5) Jhassad, Oceanson, Orb, Triumvirate, releasing, surrounds, contents, abalone, glowing • [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Jhassad_Oceanson.lua#L6) Avatar, Water, Orb, Triumvirate, Nem, Ankh, Sprinkler, approaches, decided, destiny, wield, hand • QuestReward Orb of the Triumvirate #28023 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Avatar\_of\_Water · 96086, 21, 0, -1886, -11661, 1, 192 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05625

**Lheao** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Lheao.lua)

NPC candidates 96001

**Inputs** · hail / immortals / responsibility / celestial fists

Source text matches [T05338](../../zones/timorous/t-timorous.md#t05338). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05626

**Maidens Voyage** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Maidens_Voyage.lua)

NPC candidates 838

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_zone\_guild\_id() ~= -1 | depop |
| event\_waypoint\_arrive · 17 | e.wp == 4 | signal Island\_Shuttle · 96075, 1 |
| event\_waypoint\_arrive · 20 | e.wp == 5 | signal Island\_Shuttle · 96075, 2 |
| event\_waypoint\_arrive · 22 | e.wp == 17 | signal Shuttle\_I · 846, 1 • signal Shuttle\_II · 847, 1 • signal Shuttle\_III · 848, 1 • signal Shuttle\_IV · 849, 1 |
| callback 31 · 28 | e.wp == 30 | Signal 1 |
| callback 49 · 28 | e.wp == 30 | MovePC 84, 4421, -5685, -67, 0 |
| event\_waypoint\_depart · 63 | e.wp == 5 | signal Glisse\_Bluesea · 68236, 2 |

## Q05627

**Master Rinmark** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Master_Rinmark.lua)

NPC candidates 96319

Source text matches [T05340](../../zones/timorous/t-timorous.md#t05340). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05628

**Muckskimmer** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Muckskimmer.lua)

NPC candidates 841

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_zone\_guild\_id() ~= -1 | depop |
| callback 22 · 19 | e.wp == 49 | MovePC 37, -1185, 1568, -4, 0 |

## Q05629

**Natasha Whitewater** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Natasha_Whitewater.lua)

NPC candidates 96080

Source text matches [T05342](../../zones/timorous/t-timorous.md#t05342). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05630

**Omat Vastsea** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Omat_Vastsea.lua)

NPC candidates 96033

**Inputs** · hail / Triumvirate / Fennin Ro / plasmatic priesthood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Omat_Vastsea.lua#L3) High, Priest, Omat, Vastsea, Triumvirate, missionaries, expecting, foretold, solitude, arrival · variable |
| event\_say · 4 | e.message:findi("Triumvirate") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Omat_Vastsea.lua#L5) Triumvirate, Water, Tarew, Marr, Povar, Norrath, Tyrant, Fire, Fennin, missionaries, divinatory, devotion, formless, mistress |
| event\_say · 6 | e.message:findi("Fennin Ro") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Omat_Vastsea.lua#L7) Tyrant, Fire, Fennin, Triumvirate, Oasis, Marr, Lifire, River, Plasmatic, Priesthood, replenished, surrounding, maintained, themselves |
| event\_say · 8 | e.message:findi("plasmatic priesthood") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Omat_Vastsea.lua#L9) Plasmatic, Priesthood, Tyrant, Fire, fanaticism, importance, worshipers, forgotten, lifeless |
| event\_trade · 16 | Ornate Sea Shell #28047 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Omat_Vastsea.lua#L17) Natasha's, Riptide, Plasmatic, Priesthood, Riptides, Fire, Peak, Although, Lord, Gimblox, Temple, Solusek, Locate, Priest · request, question • QuestReward Coral Statue of Tarew #28051 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 19 | Blood Soaked Plasmatic Priest Robe #1299 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Omat_Vastsea.lua#L20) Lord, Gimblox, Plasmatic, Priest, Riptides, Priestess, Natasha, Gimblox's, responsibility, advancement, incursion, faithful, yourself · hunt • QuestReward Orb of Frozen Water #28049 · XP 100000 · coin 0c 0s 0g 0p • unique\_spawn Natasha\_Whitewater · 96080, 0, 0, -2198, -11601, 76, 192 |
| event\_trade · 23 | A Singed Scroll #18170 + Sceptre of Ixiblat Fer #28017 | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Omat_Vastsea.lua#L24) Ixiblat, Fer, Plasmatic, Priesthood, Fennin, Zordak, Ragefire, Iksar, High, Priest, Orb, Triumvirate, abominations, divinations · request, directions • QuestReward Orb of Clear Water #28048 · XP 100000 · coin 0c 0s 0g 0p • unique\_spawn Natasha\_Whitewater · 96080, 0, 0, -2198, -11601, 76, 192 |
| event\_trade · 27 | Zordak Ragefires Heart #28019 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Omat_Vastsea.lua#L28) Zordak, Ragefire, Zordakalicus, Triumvirate, Jhassad, Oceanson, Orb, Plane, Water, Present, Avatar, represents, unraveled, attempts • QuestReward Orb of Vapor #28050 · XP 100000 · coin 0c 0s 0g 0p • unique\_spawn Jhassad\_Oceanson · 96074, 0, 0, -1781, -11959, 14.3, 1 |
| event\_trade · 31 | Orb of Vapor #28050 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Omat_Vastsea.lua#L32) Jhassad, Oceanson, Orb, Triumvirate, Plane, Water, Present, Avatar, unraveled, arrives, destiny, perform, awaits • QuestReward Orb of Vapor #28050 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Jhassad\_Oceanson · 96074, 0, 0, -1781, -11959, 14.3, 1 |
| event\_trade · 35 | Orb of the Triumvirate #28023 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Omat_Vastsea.lua#L36) Avatar, Water, Orb, Triumvirate, Nem, Ankh, Sprinkler, approaches, decided, destiny, wield, hand • QuestReward Orb of the Triumvirate #28023 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Avatar\_of\_Water · 96086, 21, 0, -1886, -11661, 1, 192 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05643

**player** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/player.lua)

Source text matches [T05354](../../zones/timorous/t-timorous.md#t05354). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05631

**Rinmark** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Rinmark.lua)

NPC candidates 96320

Source text matches [T05344](../../zones/timorous/t-timorous.md#t05344). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05610

**Scout Sihmoj** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/%23Scout_Sihmoj.lua)

NPC candidates 96000

Source text matches [T05323](../../zones/timorous/t-timorous.md#t05323). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05632

**Scout Sihmoj** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Scout_Sihmoj.lua)

NPC candidates 96000

**Inputs** · hail

Source text matches [T05345](../../zones/timorous/t-timorous.md#t05345). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05633

**Shuttle I** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Shuttle_I.lua)

NPC candidates 846

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_zone\_guild\_id() ~= -1 | depop |
| event\_signal · 14 | e.signal == 1 | start 16 |
| event\_waypoint\_arrive · 23 | e.gridid == 16 and e.wp == 3 | spawn\_condition "butcher", 3, 1 • spawn\_condition "timorous", 5, 0 |
| callback 28 · 23 | e.gridid == 16 and e.wp == 3 | Signal 2 |
| callback 46 · 23 | e.gridid == 16 and e.wp == 3 | MovePC 68, 3595, 491, 19, 0 |

## Q05634

**Shuttle II** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Shuttle_II.lua)

NPC candidates 847

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_zone\_guild\_id() ~= -1 | depop |
| event\_signal · 14 | e.signal == 1 | start 17 |
| event\_waypoint\_arrive · 23 | e.gridid == 17 and e.wp == 8 | spawn\_condition "butcher", 4, 1 • spawn\_condition "timorous", 6, 0 |
| callback 28 · 23 | e.gridid == 17 and e.wp == 8 | Signal 3 |
| callback 46 · 23 | e.gridid == 17 and e.wp == 8 | MovePC 68, 3595, 452, 19, 0 |

## Q05635

**Shuttle III** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Shuttle_III.lua)

NPC candidates 848

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_zone\_guild\_id() ~= -1 | depop |
| event\_signal · 14 | e.signal == 1 | start 18 |
| event\_waypoint\_arrive · 23 | e.gridid == 18 and e.wp == 9 | spawn\_condition "butcher", 5, 1 • spawn\_condition "timorous", 7, 0 |
| callback 28 · 23 | e.gridid == 18 and e.wp == 9 | Signal 4 |
| callback 46 · 23 | e.gridid == 18 and e.wp == 9 | MovePC 68, 3595, 413, 19, 0 |

## Q05636

**Shuttle IV** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Shuttle_IV.lua)

NPC candidates 849

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_zone\_guild\_id() ~= -1 | depop |
| event\_signal · 14 | e.signal == 1 | start 19 |
| event\_waypoint\_arrive · 23 | e.gridid == 19 and e.wp == 4 | spawn\_condition "butcher", 6, 1 • spawn\_condition "timorous", 8, 0 |
| callback 28 · 23 | e.gridid == 19 and e.wp == 4 | Signal 5 |
| callback 46 · 23 | e.gridid == 19 and e.wp == 4 | MovePC 68, 3595, 530, 19, 0 |

## Q05637

**The Great Oowomp** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/The_Great_Oowomp.lua)

NPC candidates 96004

**Inputs** · hail / see the dancing skeleton / McMerin clan / gather components

Source text matches [T05350](../../zones/timorous/t-timorous.md#t05350). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05638

**Translocator Deela** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Translocator_Deela.lua)

NPC candidates 1501019

**Inputs** · Hail / butcherblock

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Translocator_Deela.lua#L3) \[travel to Butcherblock\] · Academy, Arcane, Sciences, Butcherblock, investigate, companion, transport, meantime, problems · directions, greeting · variable |
| event\_say · 4 | e.message:findi("butcherblock") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Translocator_Deela.lua#L6) Off • CastSpell 2280, player.ID |

## Q05639

**Translocator Jorbin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Translocator_Jorbin.lua)

NPC candidates 1501020

**Inputs** · Hail / oasis

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Translocator_Jorbin.lua#L3) \[travel to Oasis\] · Academy, Arcane, Sciences, Oasis, investigate, companion, transport, meantime, problems · directions, greeting · variable |
| event\_say · 4 | e.message:findi("oasis") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Translocator_Jorbin.lua#L6) Off • CastSpell 2286, player.ID |

## Q05640

**Xiblin Fizzlebik** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Xiblin_Fizzlebik.lua)

NPC candidates 96035

**Inputs** · hail / Jarsath tribe / looking for / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "sit", 10000 |
| event\_timer · 7 | e.timer == "sit" | SetAppearance 1 |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Xiblin_Fizzlebik.lua#L14) \[Jarsath tribe\] · Xiblin, Fizzlebik, Anon, Iksar, Jarsath, archeologist, artifacts, currently, historian, anything · request, greeting · variable |
| event\_say · 15 | e.message:findi("Jarsath tribe") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Xiblin_Fizzlebik.lua#L16) Iksar, Kunark, Jarsath, Often, cannibalistic, significance, co-existed, excavating, structures · directions |
| event\_say · 17 | e.message:findi("looking for") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Xiblin_Fizzlebik.lua#L18) Jarsath, Salthir, Iksar, Sebilis, Kunark, specifically, represented, continent, medallion, searching · question |
| event\_say · 19 | e.message:findi("help") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Xiblin_Fizzlebik.lua#L20) Jarsath, medallion, together, learned, regions, hidden · request, directions |
| event\_trade · - | — | [L26 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Xiblin_Fizzlebik.lua#L26) medallion, rest · question |
| event\_trade · 28 | Piece of a medallion #19959 + Piece of a medallion #19960 + Piece of a medallion #19961 | [L29 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Xiblin_Fizzlebik.lua#L29) Wow, You've, medallion, suddenly, together, strange, tinkers • QuestReward Medallion of the Jarsath #19954 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 36 | e.signal == 1 | [L37 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Xiblin_Fizzlebik.lua#L37) resignation, annoyance, continues, obvious, sighs |
| event\_signal · 39 | e.signal == 2 | [L40 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Xiblin_Fizzlebik.lua#L40) Yeah, anything, mutters, goblin, headed, moron • signal Alrik\_Farsight · 96032, 30 |
| event\_signal · 43 | e.signal == 3 | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/timorous/Xiblin_Fizzlebik.lua#L44) anything, getting, didn't, island, dirt |

