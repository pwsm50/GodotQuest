# Halls of Honor · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[202368](#i02964) · [218068](#i02965) · [A Custodian of Marr](#i02957) · [A Custodian of Marr](#i02966) · [a dwarf villager](#i02988) · [a gnome villager](#i02989) · [a high elf villager](#i02990) · [a ogre villager](#i02991) · [A Rabid Wrulon](#i02967) · [a troll villager](#i02992) · [a wood elf villager](#i02993) · [Amalgamation of Honor's Spirits](#i02968) · [an erudite villager](#i02994) · [An Undead Inhabitant](#i02969) · [Anthone Chapin](#i02958) · [Fligg Sterp](#i02970) · [Granmuck Reiga](#i02971) · [Guard Change Shouter](#i02972) · [Hero Shrine Guardian](#i02973) · [Herot Terkins](#i02974) · [Irak Altil](#i02959) · [Maeryn Malladry](#i02975) · [mage trap](#i02963) · [Merken Kysonn](#i02976) · [Minok Targsk](#i02977) · [Mirezvakla Ry-Ten](#i02978) · [Order Elemental](#i02960) · [player](#i02995) · [Rhaliq Trell](#i02979) · [Rhaliq Trell](#i02980) · [Rhaliq Trell Trigger](#i02961) · [Ruark Barr](#i02981) · [Rydda-Dar](#i02962) · [script init](#i02996) · [Shott Tarbs](#i02982) · [Thullias Rhidron](#i02983) · [Trann Berk](#i02984) · [Trydan Faye](#i02985) · [Yarezka Tri-Lok](#i02986) · [Zullkata Reeps](#i02987)

## I02964

**202368** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/202368.lua)

Empty file. No dialogue inferred.

## I02965

**218068** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/218068.lua)

Empty file. No dialogue inferred.

## I02957

**A Custodian of Marr** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523A_Custodian_of_Marr.lua)

Empty file. No dialogue inferred.

## I02966

**A Custodian of Marr** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/A_Custodian_of_Marr.lua)

Empty file. No dialogue inferred.

## I02988

**a dwarf villager** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/a_dwarf_villager.lua)

Empty file. No dialogue inferred.

## I02989

**a gnome villager** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/a_gnome_villager.lua)

Empty file. No dialogue inferred.

## I02990

**a high elf villager** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/a_high_elf_villager.lua)

Empty file. No dialogue inferred.

## I02991

**a ogre villager** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/a_ogre_villager.lua)

Empty file. No dialogue inferred.

## I02967

**A Rabid Wrulon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/A_Rabid_Wrulon.lua)

NPC candidates 211044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Rabid\_Wrulon\_Pup · 211056, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 A\_Rabid\_Wrulon\_Pup · 211056, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I02992

**a troll villager** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/a_troll_villager.lua)

Empty file. No dialogue inferred.

## I02993

**a wood elf villager** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/a_wood_elf_villager.lua)

Empty file. No dialogue inferred.

## I02968

**Amalgamation of Honor's Spirits** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Amalgamation_of_Honor's_Spirits.lua)

NPC candidates 211111

**Inputs** · hail / test / continue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Amalgamation_of_Honor's_Spirits.lua#L3) Honor's, Heroes, coalesce, spirits, fallen, begin, front |
| event\_say · 7 | e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Amalgamation_of_Honor's_Spirits.lua#L8) \[test your skill in battle\] · Within, Planes, Honor, throughout, corporeal, victories, battles, resided · question |
| event\_say · 9 | e.message:findi("test") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Amalgamation_of_Honor's_Spirits.lua#L10) Honor, Foes, Virtue, Nightmare, Hoof, Banshee, Nightmares, Bertoxxulous, Leperoth, Malarian, bertoxxulous', clothing, diseased, gathered |
| event\_say · 11 | e.message:findi("continue") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Amalgamation_of_Honor's_Spirits.lua#L12) Excellent, Eons, Ducee, Heroes, Bertoxxulous, Minions, Zek, Realm, Torment, Marr, Symbols, Sergeants, battlefields, returning |
| event\_trade · 19 | Lock of Tangled Banshee Hair #28710 + Nightmare Hoof #28709 + Malarian Wing #28724 + Tattered Leperoth Clothing #28725 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Amalgamation_of_Honor's_Spirits.lua#L21) \[continue your service\] · succeeded, continue, yourself, already, however · gratitude |
| event\_trade · 22 | Symbol of Ducee Imperon #28730 + Symbol of Ducee Cupidon #32064 + Symbol of Ducee Fideson #32065 | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Amalgamation_of_Honor's_Spirits.lua#L24) Amalgam, Wear, Honor, Farewell, gratitude, reflected, remember, battle, breeze · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02994

**an erudite villager** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/an_erudite_villager.lua)

Empty file. No dialogue inferred.

## I02969

**An Undead Inhabitant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/An_Undead_Inhabitant.lua)

NPC candidates 211043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Undead\_Miniature · 211055, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 A\_Undead\_Miniature · 211055, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I02958

**Anthone Chapin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Anthone_Chapin.lua)

Empty file. No dialogue inferred.

## I02970

**Fligg Sterp** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Fligg_Sterp.lua)

Empty file. No dialogue inferred.

## I02971

**Granmuck Reiga** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Granmuck_Reiga.lua)

Empty file. No dialogue inferred.

## I02972

**Guard Change Shouter** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Guard_Change_Shouter.lua)

NPC candidates 211073

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "timecheck", 10000 |
| event\_timer · 6>9 | e.timer == "timecheck" → zone\_time\["zone\_hour"\] == 7 or zone\_time\["zone\_hour"\] == 19 | [L11 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Guard_Change_Shouter.lua#L11) changing, distance, booms, chime, guard • stop\_timer "timecheck" • set\_timer "pause", 5 \* 60 \* 1000 • spawn2 eq.ChooseRandom(211112,211002), 33, 0, 109, 17, 3, 126 • spawn2 eq.ChooseRandom(211112,211002), 34, 0, 109, 17, 3, 126 • spawn2 eq.ChooseRandom(211113,211114), 35, 0, 109, 17, 3, 126 • spawn2 eq.ChooseRandom(211113,211114), 36, 0, 109, 17, 3, 126 |
| event\_timer · 19 | e.timer == "pause" | stop\_timer "pause" • set\_timer "timecheck", 10 \* 1000 |

## I02973

**Hero Shrine Guardian** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Hero_Shrine_Guardian.lua)

NPC candidates 211114, 211002, 211113, 211112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2>4 | e.wp == 10 → which == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Hero_Shrine_Guardian.lua#L5) relieved, soldier, report, shift, duty · greeting |
| event\_waypoint\_arrive · 2>6 | e.wp == 10 → which == 2 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Hero_Shrine_Guardian.lua#L7) evening, ended, shift, today, work |
| event\_waypoint\_arrive · 2>8 | e.wp == 10 → which == 3 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Hero_Shrine_Guardian.lua#L9) evening, leave, sleep · standing |

## I02974

**Herot Terkins** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Herot_Terkins.lua)

Empty file. No dialogue inferred.

## I02959

**Irak Altil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua)

NPC candidates 211052

**Inputs** · hail / brings me here \| paladin\_epic \| 1 / like you to tell me \| paladin\_epic \| 1 / lot to learn \| paladin\_epic \| 1 / new master \| paladin\_epic \| 1 / story ends \| paladin\_epic \| 1 / bad happened \| paladin\_epic \| 1 / remember \| paladin\_epic \| 1 / saved \| paladin\_epic \| 1 / outer planes \| paladin\_epic \| 1 / unbelievable \| paladin\_epic \| 1 / transformation \| paladin\_epic \| 1 / consider \| paladin\_epic \| 1 / honored \| paladin\_epic \| 1 / require something \| paladin\_epic \| 1 / visions \| paladin\_epic \| 1 / tell me about your master

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → player:HasItem(69941) and player:HasItem(69952) and player:HasItem(69942) | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L7) Soulstones, Soulstone, Erudite, Wayfarer, controlled, tormented, crystals, delicate, returned · directions · variable • set\_global "paladin\_epic", "6", 5, "F" |
| event\_say · 5>9 | e.message:findi("hail") → player:HasItem(10099) or player:HasItem(69913) | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L10) \[brings me here brings you here\] · treating, brings, friend, sword, hope · question · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L10) brings |
| event\_say · 5>9>11 | e.message:findi("hail") → player:HasItem(10099) or player:HasItem(69913) → qglobals\["paladin\_epic"\] == nil | set\_global "paladin\_epic", "1", 5, "F" |
| event\_say · 16 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("brings me here") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L17) \[like you to tell me like me to tell you\] · curious, purpose, gotten, i've · question · variable • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L17) See source |
| event\_say · 18 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("like you to tell me") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L19) \[lot to learn\] · Quellious, spell-casting, expectations, beginning, surpassed, swordsman · variable • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L19) learn |
| event\_say · 20 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("lot to learn") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L21) \[impress my new master\] · difficult, knowledge, convince, learning, anymore · variable • [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L21) impress, master |
| event\_say · 22 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("new master") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L23) \[where the story ends\] · Years, Fiery, Defender, Lady, Quellious, However, apologize, impressed, knowledge, surprised, boasting · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L23) story, ends |
| event\_say · 24 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("story ends") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L25) \[bad happened\] · Kirak, Vil, Despite, Though, encompass, cautious, happened, paladins, welcomed · variable • [L25 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L25) happened |
| event\_say · 26 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("bad happened") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L27) \[remember little after that\] · Kirak, Old, Paineel, Thought, Tormentor, Last, Keeper, Tombs, expedition, kidnapped, attacked, blacking, creature · variable • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L27) remember, little |
| event\_say · 28 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("remember") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L29) \[saved me\] · Fear, Most, Quellious, intermittent, imprisoned, unbearable, cognitive, consisted · request · variable • [L29 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L29) saved |
| event\_say · 30 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("saved") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L31) \[outer Planes\] · Norrath, Planes, eventually, journeyed, sacrifice, wielding, wretched · variable • [L31 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L31) Planes, outer |
| event\_say · 32 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("outer planes") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L33) \[unbelievable\] · Plane, Tranquility, Lady, Quellious, Valor, Lord, Mithaniel, Marr, Temple, While, unbelievable, experience, commanded, suffering · variable • [L33 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L33) unbelievable |
| event\_say · 34 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("unbelievable") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L35) \[transformation\] · Energy, During, Goddess, Love, Temple, Marr, transformation, thereafter, lifeless, nurtured, occurred · directions · variable • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L35) transformation |
| event\_say · 36 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("transformation") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L37) \[consider\] · Indeed, Lord, Mithaniel, Marr, Halls, Honor, Honored, perseverance, brotherhood, commendable, ascension, extremely · variable • [L37 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L37) consider |
| event\_say · 38 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("consider") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L39) \[honored\] · Lady, Quellious, Mithaniel's, Soldier, Marr, Lord, Mithaniel, appeared, approval, grateful, guidance, saddened · variable • [L39 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L39) honored |
| event\_say · 40 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("honored") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L41) \[require something of you\] · Honored, Valor, Honor, understatement, overwhelmed, paladins, require, humble · variable • [L41 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L41) require |
| event\_say · 42 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("require something") | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L43) \[visions\] · Mithaniel, sensitivity, transformed, tormented, ascended, specific · directions · variable • [L43 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L43) visions |
| event\_say · 44 | qglobals\["paladin\_epic"\] == "1" and e.message:findi("visions") | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L45) Norrath, Crusader, imprisoned, tormented, captured, crystals, fighting · directions |
| event\_say · 46 | player:HasItem(64031) and e.message:findi("tell me about your master") | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L47) Inte, Ikera, Prexus, Redemption, honorable, surpassed, anything, powerful, training · directions • set\_global "paladin\_epic", "9", 5, "F" |
| event\_trade · 55 | qglobals\["paladin\_epic"\] == "6" and ? #69971 | [L56 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L56) \[tell me about your master tell you about my master\] · Durunal, Durunal's, wrong-doings, responsible, instrument, destroyed, tormented · request, conflict · variable • [L56 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Irak_Altil.lua#L56) master • set\_global "paladin\_epic", "7", 5, "F" • SummonItem ? #69972 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02975

**Maeryn Malladry** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Maeryn_Malladry.lua)

Empty file. No dialogue inferred.

## I02963

**mage trap** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523mage_trap.lua)

NPC candidates 211106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 100, NPC.X + 100, NPC.Y - 100, NPC.Y + 100 |
| event\_enter · 6>8>9 | player:Class() == "Magician" → qglobals\["mage\_epic"\] == "10" and qglobals\["mage\_epic\_hoh"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(211057) → NPC.Y==-2245 | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523mage_trap.lua#L10) Order, elemental, focuses, sight • set\_global "mage\_epic\_hoh", "1", 3, "H2" • set\_timer "mage\_epic\_depop", 30\*60\*1000 • spawn2 #Order\_Elemental · 211057, 0, 0, -72.8, -2330.4, -117, 384 |
| event\_enter · 6>8>14 | player:Class() == "Magician" → qglobals\["mage\_epic"\] == "10" and qglobals\["mage\_epic\_hoh"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(211057) → otherwise | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523mage_trap.lua#L15) glows, staff, blue |
| event\_timer · 23 | e.timer=="mage\_epic\_depop" | stop\_timer "mage\_epic\_depop" • depop\_all 211057 |

## I02976

**Merken Kysonn** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Merken_Kysonn.lua)

Empty file. No dialogue inferred.

## I02977

**Minok Targsk** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Minok_Targsk.lua)

Empty file. No dialogue inferred.

## I02978

**Mirezvakla Ry-Ten** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Mirezvakla_Ry-Ten.lua)

Empty file. No dialogue inferred.

## I02960

**Order Elemental** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Order_Elemental.lua)

NPC candidates 211057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| event\_combat · 6 | e.joined | set\_timer "drain", math.random(5,15) \* 1000 |
| event\_combat · 8 | otherwise | stop\_timer "drain" |
| event\_timer · 14 | e.timer=="depop" | stop\_timer "depop" • depop |
| event\_timer · 17 | e.timer=="drain" | CastSpell 4457, NPC.Target.ID • set\_timer "drain", 600 \* 1000 |

## I02995

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/player.lua)

Empty file. No dialogue inferred.

## I02979

**Rhaliq Trell** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Rhaliq_Trell.lua)

Empty file. No dialogue inferred.

## I02980

**Rhaliq Trell** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Rhaliq_Trell_.lua)

Empty file. No dialogue inferred.

## I02961

**Rhaliq Trell Trigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Rhaliq_Trell_Trigger.lua)

Empty file. No dialogue inferred.

## I02981

**Ruark Barr** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Ruark_Barr.lua)

Empty file. No dialogue inferred.

## I02962

**Rydda-Dar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/%2523Rydda-Dar.lua)

Empty file. No dialogue inferred.

## I02996

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "maidens" |

## I02982

**Shott Tarbs** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Shott_Tarbs.lua)

Empty file. No dialogue inferred.

## I02983

**Thullias Rhidron** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Thullias_Rhidron.lua)

Empty file. No dialogue inferred.

## I02984

**Trann Berk** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Trann_Berk.lua)

Empty file. No dialogue inferred.

## I02985

**Trydan Faye** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Trydan_Faye.lua)

Empty file. No dialogue inferred.

## I02986

**Yarezka Tri-Lok** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Yarezka_Tri-Lok.lua)

Empty file. No dialogue inferred.

## I02987

**Zullkata Reeps** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hohonora/Zullkata_Reeps.lua)

Empty file. No dialogue inferred.

