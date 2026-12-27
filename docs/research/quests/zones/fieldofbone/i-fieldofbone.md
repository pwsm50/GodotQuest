# Field of Bone · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a lesser spirit](#i01851) · [an iksar manslayer](#i01837) · [Berserker-s Image](#i01836) · [Berserker-s Image](#i01838) · [Crusader Quarg](#i01839) · [Immug Lashtail](#i01840) · [Kerosh Blackhand](#i01841) · [Mardic Crimsonsteel](#i01842) · [Oracle Qulin](#i01843) · [Oracle Vauris](#i01844) · [Trooper Drix](#i01845) · [Trooper Gummin](#i01846) · [Trooper Mozo](#i01847) · [Trooper Taer](#i01848) · [Vesh Tailwhip](#i01849) · [Warlord Zyzz](#i01850)

## I01851

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/a_lesser_spirit.lua)

NPC candidates 69149, 68251, 78211, 50306

**Inputs** · hail / yes / disliked \| profit / threatened my life / what are you \| who are you / know more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 10 \* 60 \* 1000 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/a_lesser_spirit.lua#L12) person's, shaman, life · request, question |
| event\_say · 13 | e.message:findi("yes") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/a_lesser_spirit.lua#L14) person's, threaten, dislike, profit, death · conflict, question |
| event\_say · 15 | e.message:findi("disliked") or e.message:findi("profit") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/a_lesser_spirit.lua#L16) Farewell |
| event\_say · 17 | e.message:findi("threatened my life") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/a_lesser_spirit.lua#L18) nothingness, another, sadness, become, brings · gratitude, conflict |
| event\_say · 19 | e.message:findi("what are you") or e.message:findi("who are you") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/a_lesser_spirit.lua#L20) important, shaman, isn't, wish · question |
| event\_say · 21 | e.message:findi("know more") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/a_lesser_spirit.lua#L23) grandfather, wonderful, yourself, spirits, clouds · request, directions • SummonItem Tiny Gem #1665 |
| event\_timer · 29 | e.timer == "depop" | depop |

## I01837

**an iksar manslayer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/%2523an_iksar_manslayer.lua)

NPC candidates 78053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_lesser\_spirit · 78211, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I01836

**Berserker-s Image** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/%2523Berserker-s_Image.lua)

NPC candidates 78213, 78212

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 13 | qglobals\['bersolo'\] == nil | set\_global "bersolo", "1", 5, "F" • signal Mardic\_Crimsonsteel · 78100, 15, 10 |
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_hp · - | — | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/%2523Berserker-s_Image.lua#L25) infinite, overcome, rage |

## I01838

**Berserker-s Image** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Berserker-s_Image.lua)

Empty file. No dialogue inferred.

## I01839

**Crusader Quarg** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Crusader_Quarg.lua)

NPC candidates 78072

**Inputs** · collect the Crusaders of Rok Nilok

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("collect the Crusaders of Rok Nilok") and player:GetFaction(NPC) \< 6 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Crusader_Quarg.lua#L8) Seek, Mystic, Dovan, Crusaders, information, garrison, swamp · directions |
| event\_trade · 15 | player:GetFaction(NPC) \< 6 and The Bone Garrison #18054 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Crusader_Quarg.lua#L16) Zand, Tower, Kurn, Combine, Iron, Cudgel, Seer, yourself, members, prowess, inside, leader · request • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • QuestReward Skull Chest #17034 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 21 | player:GetFaction(NPC) \< 6 and Full C.O.B.B. Chest #12735 + Iron Cudgel of the Seer #5142 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Crusader_Quarg.lua#L22) \[collect the Crusaders of Rok Nilok\] · Hierophants, Iron, Cudgel, Mystic, Crusaders, Rok, Nilok, Inside, Swamp, Garrison, Dovan, Nolok, instructed, collect · request, directions • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • SummonItem Skull Chest #17035 • SummonItem Iron Cudgel of the Mystic #5143 • GiveCash 0, 5, 0, 0 • AddEXP 100000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01840

**Immug Lashtail** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Immug_Lashtail.lua)

Empty file. No dialogue inferred.

## I01841

**Kerosh Blackhand** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Kerosh_Blackhand.lua)

NPC candidates 78132

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "appearance", 1000 |
| event\_timer · 9 | e.timer == "appearance" | SetAppearance 1 • stop\_timer "appearance" |

## I01842

**Mardic Crimsonsteel** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Mardic_Crimsonsteel.lua)

NPC candidates 78100

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>9 | e.message:findi("hail") → qglobals\["bersolo"\] == "1" and player.Level \>= 45 | SummonItem ? #60196 • delete\_global "bersolo" |
| event\_timer · 22 | e.timer == "spawn" | spawn2 #Berserker\`s\_Image · 78212, 0, 0, 920, 518, 175, 130 • stop\_timer "spawn" |
| event\_signal · 29 | e.signal == 15 | spawn2 Berserker\`s\_Image · 78213, 0, 0, 985, 520, 175, 130 |
| event\_trade · 38 | ? #60195 | MovePC 78, 1065, 525, 176, 388 • set\_timer "spawn", 15000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01843

**Oracle Qulin** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Qulin.lua)

NPC candidates 78064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Dusty Iksar Skull #30984 | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Qulin.lua#L10) Granix, ancient, brittle, cracked, fingers, recover · request • [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Qulin.lua#L11) completely, allowing, crystal, finally, parched • [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Qulin.lua#L12) Quietly, Sebilisian, Iksar, recognize, language, ancient, filling, oracles • [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Qulin.lua#L13) Even, completely, motioning, suddenly, leaving, stopped • [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Qulin.lua#L14) Suddenly, Quilin's, submerged, attached, warning, corpse, entire · warning • spawn2 An\_Arisen\_Iksar · 78215, 0, 0, NPC.X + 5, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · 17 | Wet Skull Fragments #30985 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Qulin.lua#L18) Hierophant, Granix, particular, disposed, happened, properly, ancient · request • QuestReward Note to Granix #30986 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01844

**Oracle Vauris** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Vauris.lua)

NPC candidates 78082

**Inputs** · Hail / rile / emperor \| xalgoz / other

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("Hail") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Vauris.lua#L9) Oracle, Vauris, shifting, motions, silence, points, below |
| event\_say · 10 | player:GetFaction(NPC) \< 6 and e.message:findi("rile") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Vauris.lua#L11) \[emperor\] · Terror, Iksar, Rile's, Relics, Charasis, Rile, Ssrae, Vauris, unmentionable, traitorous, destroyed, necklace, powerful · question |
| event\_say · 12 | player:GetFaction(NPC) \< 6 and (e.message:findi("emperor") or e.message:findi("xalgoz")) | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Vauris.lua#L13) Rile's, Slaying, Rile, unfortunately, disruption, destroyed, disrupted, ancients · conflict · variable |
| event\_say · 14 | player:GetFaction(NPC) \< 6 and e.message:findi("other") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Vauris.lua#L15) Serpents, Iksar, 3, incarnation, particular, emperor's, ancients, servants · request |
| event\_trade · 23 | player:GetFaction(NPC) \< 6 and Shrunken Iksar Skull Necklace #30989 | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Vauris.lua#L24) Apparently, Vauris, Rile, immediately, intertwined, searching, allowing, necklace · conflict · variable • QuestReward Bag of Iksar Skull Dust #30990 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27 | player:GetFaction(NPC) \< 6 and Changeling Essence #30991 + Bag of Iksar Skull Dust #30990 + Glowing Kunzar Amulet #30993 + Blackened Iksar bones #30992 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Oracle_Vauris.lua#L28) Scaled, City, Kunzar, clairvoyance, birthplace, ancient, asunder, emperor · variable • QuestReward Iksar Relics #30994 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01845

**Trooper Drix** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Drix.lua)

NPC candidates 78103

**Inputs** · hail / calling / what items

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Drix.lua#L9) Can't, patrol, busy |
| event\_say · 10 | e.message:findi("calling") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Drix.lua#L11) \[items\] · deciphering, authority, restoring, commonly, messages · request |
| event\_say · 12 | e.message:findi("what items") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Drix.lua#L13) crystal, message, sarnak, silver, braid · request, trade • SummonItem Illegible Message #48006 • SummonItem Geot's Pack #48014 |
| event\_trade · 21 | Illegible Message #48006 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Drix.lua#L22) \[calling\] · calling, true |
| event\_trade · 23 | Drix's Satchel #48012 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Drix.lua#L24) See source • [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Drix.lua#L25) Trooper, Drix, Master, document, wrinkles, brought, mixture, settles • [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Drix.lua#L27) whoever, sealed, reads, dare, loud · request • SummonItem Sealed Message #48008 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01846

**Trooper Gummin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Gummin.lua)

NPC candidates 78069

**Inputs** · hail / sign the restraining order \| sign this restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| legion\_faction · - | — | Faction Legion of Cabilis #441 5 |
| legion\_faction · - | — | Faction Cabilis Residents #440 5 |
| legion\_faction · - | — | Faction Scaled Mystics #445 5 |
| legion\_faction · - | — | Faction Crusaders of Greenmist #442 5 |
| legion\_faction · - | — | Faction Swift Tails #444 5 |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Gummin.lua#L15) Beware, thousand, warriors, grounds, beyond, fallen · warning |
| event\_say · 16 | e.message:findi("sign the restraining order") or e.message:findi("sign this restraining order") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Gummin.lua#L17) Blast, Legion, Lager, Cabilis, bloodshed, condemned, sobriety, masters, bottle · request |
| event\_trade · 23 | Legion Order #18242 + Legion Lager #12463 | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Gummin.lua#L24) Love, Innoruuk, slowly, alone, along, enjoy, order • SummonItem Legion Order #18243 • legion\_faction legion\_faction e • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01847

**Trooper Mozo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Mozo.lua)

NPC candidates 78076

**Inputs** · hail / kill the decaying skeletons

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Mozo.lua#L7) smugly • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Mozo.lua#L8) \[kill the decaying skeletons\] · Bah, Wetting, adventurer, skeletons, decaying, across, pant's · hunt, question |
| event\_say · 9 | e.message:findi("kill the decaying skeletons") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Mozo.lua#L10) Ten, Velious, Hah, skeletons, collect, silvers, trouble, bounce · request, hunt, question |
| event\_trade · 16 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Mozo.lua#L17) astonishment, gasp's • [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Mozo.lua#L18) Wha, Fat, impersonating, achievement, froglok, piece's, thought · request, trade, question • Faction Legion of Cabilis #441 1 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • GiveCash 0, eq.ChooseRandom(1, 2, 3, 4, 5, 6, 7), 0, 0 • AddEXP 250 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01848

**Trooper Taer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Taer.lua)

NPC candidates 78020

**Inputs** · hail / sign the restraining order \| sign this restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Taer.lua#L7) Cabilis, Field, Bone, suggest, within, close, place, walls · greeting |
| event\_say · 8 | e.message:findi("sign the restraining order") or e.message:findi("sign this restraining order") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Taer.lua#L9) Hand, times, note, sign · request |
| event\_trade · 15 | Legion Order #18249 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Trooper_Taer.lua#L16) Ozlot, Frogzin, Cabilis, Alas, Disbanded, brigade, forever, imagine, entire, lushes • SummonItem Legion Order #18250 • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 5 • Faction Scaled Mystics #445 5 • Faction Crusaders of Greenmist #442 5 • Faction Swift Tails #444 5 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01849

**Vesh Tailwhip** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Vesh_Tailwhip.lua)

Empty file. No dialogue inferred.

## I01850

**Warlord Zyzz** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Warlord_Zyzz.lua)

NPC candidates 78077

**Inputs** · hail / tiny invaders

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Warlord_Zyzz.lua#L7) \[tiny invaders\] · Cabilis, exterminate, favorably, invaders, little, plenty |
| event\_say · 8 | e.message:findi("tiny invaders") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Warlord_Zyzz.lua#L9) Scorpion, Pincers, everywhere, scorpions, monsters, thinking, greater · request, trade |
| event\_trade · 15 | Scorpion Pincer #12650 + Scorpion Pincer #12650 + Scorpion Pincer #12650 + Scorpion Pincer #12650 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Warlord_Zyzz.lua#L16) Magnificent, scorpions, pincers, bounty, fewer • Faction Legion of Cabilis #441 3 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • GiveCash 0, 2, 0, 0 • AddEXP 2500 |
| event\_trade · 24 | Note to Iksar Lord #18213 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Warlord_Zyzz.lua#L25) Apparently, Halt, Fill, difference, skeletons, continue, recruits, yourself · request, directions, question • SummonItem Charred Bone Box #17996 |
| event\_trade · 27 | Full Charred Bone Box #12668 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fieldofbone/Warlord_Zyzz.lua#L28) Cabils, Iksar, warriors, cabils', geozite, purpose, warrior · directions, gratitude • SummonItem Geozite Tool #12657 • Faction Legion of Cabilis #441 2 • Faction Cabilis Residents #440 2 • Faction Scaled Mystics #445 2 • Faction Crusaders of Greenmist #442 2 • Faction Swift Tails #444 2 • GiveCash 0, 0, 1, 0 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

