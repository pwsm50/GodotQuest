# Katta Castellum · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a coterie assassin](#t02094) · [a coterie assassin](#t02214) · [a ghastly apparition](#t02215) · [a locked chest](#t02216) · [a magus protectorate](#t02217) · [a molded skeleton](#t02218) · [a muddy corpse](#t02219) · [a reanimated corpse](#t02221) · [a reanimated Vah Shir](#t02220) · [a vah shir courier](#t02222) · [Aerin K-Vekn](#t02095) · [Arabella Augustleaf](#t02096) · [Arbogast](#t02097) · [Arialestra Dionicas](#t02098) · [Avir Sterbla](#t02099) · [Berk Thurstone](#t02100) · [Blaylok Geerlok](#t02101) · [Broote Malicus](#t02102) · [Celris Shadetracker](#t02103) · [Centurion Engrov](#t02104) · [Centurion Kroldus](#t02105) · [Centurion Queniton](#t02106) · [Centurion Relicor](#t02107) · [Centurion Talekor](#t02108) · [Condor](#t02109) · [Corporal Donfeld](#t02110) · [Corporal Kent](#t02111) · [Dersino](#t02112) · [Dianna Dilsm](#t02113) · [Did](#t02114) · [Dralin K-Vekn](#t02115) · [Drenic Garrison](#t02116) · [Elnerick Augustleaf](#t02117) · [Erikal Wolfeye](#t02118) · [Evonna Songslinger](#t02119) · [Fallar Grolden](#t02120) · [Galren Fuzzytoes](#t02121) · [Glixx Tobbnokcog](#t02122) · [Granic Malicus](#t02123) · [Gundal Bronzebrow](#t02124) · [Heracus Helsin](#t02125) · [Holin Aeridia](#t02126) · [Incantator Jak Masric](#t02127) · [Jacob Rutledge](#t02128) · [Jarin Lorean](#t02129) · [Kellari Autumnfall](#t02130) · [Keylara Abanjabi](#t02131) · [Kitty Barleou](#t02132) · [Klandar Bronzebrow](#t02133) · [Kroldar Strongarm](#t02134) · [Lathin Firetree](#t02135) · [Lcea Katta](#t02136) · [Legionnaire](#t02137) · [Legionnaire Akixok](#t02138) · [Legionnaire Avoretes](#t02139) · [Legionnaire Banictus](#t02140) · [Legionnaire Brugnar](#t02141) · [Legionnaire Byronius](#t02142) · [Legionnaire Claudius](#t02090) · [Legionnaire Claudius](#t02091) · [Legionnaire Claudius](#t02143) · [Legionnaire Cobnoggin](#t02144) · [Legionnaire Erallic](#t02145) · [Legionnaire Garrok](#t02146) · [Legionnaire Hoblle](#t02147) · [Legionnaire Hugby](#t02148) · [Legionnaire Loxscog](#t02149) · [Legionnaire Neville](#t02150) · [Legionnaire Perealos](#t02151) · [Legionnaire Poggle](#t02152) · [Legionnaire Quentin](#t02153) · [Legionnaire Remigius](#t02154) · [Legionnaire Revones](#t02155) · [Legionnaire Rokgar](#t02156) · [Legionnaire Romaric](#t02157) · [Legionnaire Tribledek](#t02158) · [Legionnaire Urolic](#t02159) · [Legionnaire Veak](#t02160) · [Legionnaire Ximbl](#t02161) · [Legionnaire Yarolok](#t02162) · [Legionnaire Yolicus](#t02163) · [Legionnaire Zalobnokin](#t02164) · [Lizsa Barleou](#t02165) · [lyneea](#t02223) · [Lyneea Doyle](#t02166) · [Maralicis Dilsm](#t02167) · [Margy O-Koyle](#t02168) · [Maria Whispersong](#t02169) · [Markil Jurbac](#t02170) · [Maryssa Talbson](#t02171) · [Mehgyn Garrison](#t02172) · [Melodei Cruzsia](#t02173) · [Miguel Talbson](#t02174) · [Miller](#t02092) · [Monika Helsin](#t02175) · [Morfesh O-Koyle](#t02176) · [Nathyn Illuminious](#t02093) · [Olam Polaja](#t02177) · [Phenic Dionicas](#t02178) · [Praecantor Ury Polaja](#t02179) · [Raesha Dawneyes](#t02180) · [Raien Talikar](#t02181) · [Rallena Doyle](#t02182) · [Rallic Aristos](#t02183) · [Rebecca Wolfeye](#t02184) · [Roshawna Rhorer](#t02185) · [Rowle Shieldson](#t02186) · [Salic Whispersong](#t02187) · [Saumeem Unja](#t02188) · [script init](#t02225) · [Shara Aristos](#t02189) · [Sharra O-Koyle](#t02190) · [Shay Aristos](#t02191) · [Shoeon Malicus](#t02192) · [Strange](#t02193) · [Tack Shieldson](#t02194) · [Teepa Berrytoe](#t02195) · [Terasol](#t02196) · [The ground](#t02197) · [The smell](#t02198) · [The study](#t02199) · [Tilbok Furrunner](#t02200) · [Tobala Honeyjar](#t02201) · [Toktonn Geerlok](#t02202) · [Triblix Tikbok](#t02203) · [vampyre](#t02224) · [Vanessa Rutledge](#t02204) · [Yaeorat](#t02205) · [Yavik Teralin](#t02206) · [Yolanda Honeyjar](#t02207) · [You hear](#t02208) · [You kick](#t02209) · [You step](#t02210) · [Your foot](#t02211) · [Yurddle the Caretaker](#t02212) · [Zyleea Geerlok](#t02213)

## T02094

**a coterie assassin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23a_coterie_assassin.lua)

NPC candidates 160204

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(300000,1200000) |
| event\_timer · 6 | e.timer == "depop" | depop |

## T02214

**a coterie assassin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_coterie_assassin.lua)

NPC candidates 160204

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>3 | e.joined → math.random(100) \< 25 | spawn2 #a\_coterie\_assassin · 160230, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_combat · 2 | e.joined | depop\_with\_timer |

## T02215

**a ghastly apparition** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_ghastly_apparition.lua)

NPC candidates 160007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T02216

**a locked chest** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_locked_chest.lua)

NPC candidates 160131

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Old Bone Key #31758 | AddToHateList player, 1 • spawn2 an\_imprisoned\_shade · 160002, 0, 0, NPC.X, NPC.Y, NPC.Z, 128 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02217

**a magus protectorate** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_magus_protectorate.lua)

NPC candidates 160202, 160203, 160397, 160470, 160471, 160472

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_magus_protectorate.lua#L3) Magus, Conlegium, intentionally, accidentally, visiting, careful, trouble · warning, greeting · variable |

## T02218

**a molded skeleton** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_molded_skeleton.lua)

NPC candidates 160095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T02219

**a muddy corpse** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_muddy_corpse.lua)

NPC candidates 160006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T02221

**a reanimated corpse** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_reanimated_corpse.lua)

NPC candidates 160096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T02220

**a reanimated Vah Shir** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_reanimated_Vah_Shir.lua)

NPC candidates 160172

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · 8 | e.timer == "depop" | depop |

## T02222

**a vah shir courier** · dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_vah_shir_courier.lua)

NPC candidates 160171

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "run", 1000 |
| event\_waypoint\_arrive · 15>16 | e.wp == 8 → rosh.valid | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_vah_shir_courier.lua#L17) Sorry, spiritists, mistress, prepared, deliver, trouble · request • [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_vah_shir_courier.lua#L18) Shar, Vahl, spiritists, eventful, possible, journey, receive · directions • [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_vah_shir_courier.lua#L19) Roshawna, Suddenly, Katta, Castellum, expressionlessly, otherworldly, courier, echoing, begins • [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/a_vah_shir_courier.lua#L21) Catch, possessed, courier, escape, skulls, spirit · request • AddItem Runed Iron Bound Chest #17079 · 1 |
| event\_death\_complete · 28 | NPC.WaypointID \> 8 and NPC.WaypointID \<= 14 | spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X + 5, NPC.Y, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X + 3, NPC.Y, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X - 3, NPC.Y, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X - 5, NPC.Y, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X, NPC.Y + 5, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X, NPC.Y + 3, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X, NPC.Y - 3, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X, NPC.Y - 5, NPC.Z, 0 |
| event\_death\_complete · 37 | NPC.WaypointID \> 14 | spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X + 5, NPC.Y, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X + 3, NPC.Y, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X - 3, NPC.Y, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X - 5, NPC.Y, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X, NPC.Y + 5, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X, NPC.Y + 3, NPC.Z, 0 • spawn2 a\_reanimated\_Vah\_Shir · 160172, 0, 0, NPC.X, NPC.Y - 3, NPC.Z, 0 |

## T02095

**Aerin K-Vekn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Aerin_K-Vekn.lua)

NPC candidates 160228

**Inputs** · hail / Norrathian

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Aerin_K-Vekn.lua#L3) \[Norrathian\] · Norrathian · greeting, question · variable |
| event\_say · 4 | e.message:findi("Norrathian") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Aerin_K-Vekn.lua#L5) Norrath, Katta, Castellum, appearances, apparently, fortunate, integrity, husband |

## T02096

**Arabella Augustleaf** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arabella_Augustleaf.lua)

NPC candidates 160188

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arabella_Augustleaf.lua#L3) Midnight, Ceramics, You'll, creations, excellent, crafting, planning, however · greeting |

## T02097

**Arbogast** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua)

NPC candidates 160112

**Inputs** · hail / truth / phenic / proof / tsaph / exist / exodus

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L5) adventurer, seeking, truth, weary · greeting, question |
| event\_say · 6 | e.message:findi("truth") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L7) precarious, nefarious, ignorant, purposes, believe |
| event\_say · 6>8 | e.message:findi("truth") → miller.valid | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L9) Yeah, Arbogast, Phenic, Dionicas, importantness, probably, doesn't, example, truth · question |
| event\_say · 11 | e.message:findi("phenic") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L12) Phenic, Dionicas, Vampyres, Tenebrous, Miller, disbelieving, misdirection, discovering, singular, battles |
| event\_say · 13 | e.message:findi("proof") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L14) Phenic, Dionicas, enlightenment, fulfillment, existence, yourself, blessed · request, directions, question • SummonCursorItem Arbogast's Holy Water #29899 |
| event\_say · 13>15 | e.message:findi("proof") → miller.valid | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L16) Yeah, unliving, splash, face |
| event\_say · 19 | e.message:findi("tsaph") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L20) Tsaph, Katta, correctly, discredit, pretends, yourself, another · conflict, question |
| event\_say · 19>21 | e.message:findi("tsaph") → miller.valid | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L22) Ooh, Nathyn, Illuminious • [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L23) Miller • [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L24) beams, smile |
| event\_say · 26 | e.message:findi("exist") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L27) \[Exodus\] · Luclin, Tsaph, Katta, Katta's, Exodus, astronomers, conjecture, discovered, geological, actuality · hunt, question |
| event\_say · 28 | e.message:findi("exodus") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L29) Exodus, Katta, Castellum, Hogwash, intelligent, propagated, biggest, history, people |
| event\_say · 28>30 | e.message:findi("exodus") → miller.valid | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L31) boldfaced, bloody • [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L32) Tsaph, Katta, Seru, Norrath, Shadowhaven, Exodus, Miller, Especially, interconnect, libraries, regarding, children, evidence · request, hunt, trade, question |
| event\_trade · 41 | Phenic's Water #29898 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L42) Cunning, Tsaph, Katta, enchantments, thoroughly-, protective, associate, powerful · question • Faction The Truth #1577 10 • QuestReward Silver Wrapping Paper #17516 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 45 | A Silver Wrapped Book #29692 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L46) Arbogast, Tsaph, Katta, Norrath, retrieved, flipping, probably, removing, memoirs • Faction The Truth #1577 10 • QuestReward Gold Wrapping Paper #17517 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 49 | A Gold Wrapped Book #29694 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L50) Ahhh, Akheva, Akuel, Vius, Thing, Truth, translated, component, demystify, excellent, continue • Faction The Truth #1577 10 • QuestReward Black Wrapping Paper #17518 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 49>53 | A Gold Wrapped Book #29694 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(160226) | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L54) Gift, Dark, translates, dark', fool · conflict • [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L55) Seru, Isn't, Miller, cherished, foolish, wrapped, anyhow, reward · request, gratitude, question |
| event\_trade · 57 | A Black Wrapped Item #29695 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L58) question • Faction The Truth #1577 10 • QuestReward none · XP 100000 · coin 0c 0s 0g 0p • start 23 |
| event\_trade · 57>61 | A Black Wrapped Item #29695 → miller.valid | [L62 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L62) Arbogast, Miller, distressed, dejected, silences, whispers, broadly · gratitude, conflict • [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L64) Right, Miller, let's • DoAnim 27 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 73>74 | e.wp == 9 → miller.valid | [L75 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L75) Arbogast, Miller, retrieving, beautiful, treasures, actually, business · gratitude, question • [L76 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arbogast.lua#L76) wait • spawn2 Miller · 160111, 26, 0, miller:CastToNPC().X, miller:CastToNPC().Y, miller:CastToNPC().Z, miller:CastToNPC().Heading • depop\_with\_timer 160376 |
| event\_waypoint\_arrive · 73 | e.wp == 9 | spawn2 #Arbogast · 160004, 25, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T02098

**Arialestra Dionicas** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arialestra_Dionicas.lua)

NPC candidates 160151

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Arialestra_Dionicas.lua#L3) Tsaph, Katta, Castellum, Arialestra, Dionicas, Governess, Faith, Gods, Light, maintaining, traditional, teachings, devotion, progress · directions · variable |

## T02099

**Avir Sterbla** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Avir_Sterbla.lua)

NPC candidates 160191

**Inputs** · hail / vampyres

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Avir_Sterbla.lua#L3) \[vampyres\] · Avir, Sterbla, Governor, Magician, Studies, Magus, Conlegium, Katta, Castellum, Coterie, Eternal, Night, Drenic, Garrison · greeting · variable |
| event\_say · 4 | e.message:findi("vampyres") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Avir_Sterbla.lua#L6) Magus, Conlegium, Validus, Custodus, However, responsibility, components, becoming, citizens, physical · directions, conflict |
| event\_trade · - | — | [L12 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Avir_Sterbla.lua#L12) require, samples, vampyre, blood, four · conflict |
| event\_trade · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Avir_Sterbla.lua#L13) research, require, samples, gather, four · request |
| event\_trade · 16 | Vampyre Ashes #2692 + Vampyre Ashes #2692 + Vampyre Ashes #2692 + Vampyre Ashes #2692 or Vampyre Blood #2693 + Vampyre Blood #2693 + Vampyre Blood #2693 + Vampyre Blood #2693 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Avir_Sterbla.lua#L17) Coterie, Katta, Castellum, against, samples, assure, forces, longer · gratitude · variable • Faction Magus Conlegium #1504 3 • Faction Katta Castellum Citizens #1502 1 • Faction Validus Custodus #1503 1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Malachite #10015 + Malachite #10015 + Malachite #10015 + Malachite #10015 + Malachite #10015 + Malachite #10015 + Malachite #10015 + Malachite #10015 · exp 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02100

**Berk Thurstone** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Berk_Thurstone.lua)

NPC candidates 160399

**Inputs** · hail / pyrrhotite / experiments / grimling

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Berk_Thurstone.lua#L3) \[pyrrhotite\] · Careful, pyrrhotite, startles, nearly, gazes · warning |
| event\_say · 4 | e.message:findi("pyrrhotite") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Berk_Thurstone.lua#L5) \[experiments\] · Pyrrhotite, Toktonn, Validus, Custodus, experiments, prepared, retirin', studies, coming · request |
| event\_say · 6 | e.message:findi("experiments") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Berk_Thurstone.lua#L7) Careful, inconsistent, deceptively, engineering, appreciate, particular · request, gratitude, warning |
| event\_say · 8 | e.message:findi("grimling") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Berk_Thurstone.lua#L9) Bah, Them, Tenebrous, outside, sharin', uglies, ain't, mines |
| event\_trade · 16 | Pyrrhotite Sample #29843 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Berk_Thurstone.lua#L17) Aww, Yer, millions, thanks, noice · gratitude · variable • Faction Validus Custodus #1503 4 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -2 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02101

**Blaylok Geerlok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Blaylok_Geerlok.lua)

NPC candidates 160176

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Blaylok_Geerlok.lua#L3) unidentifiable, contraption, workbench, anything, excuse |

## T02102

**Broote Malicus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Broote_Malicus.lua)

NPC candidates 160156

**Inputs** · hail / come to learn / ancestors

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Broote_Malicus.lua#L3) Magistrate, Broote, Malicus, Loyalist, Combine, Empire, Vah, Shir, another, matter, learn · greeting, question · variable |
| event\_say · 4 | e.message:findi("come to learn") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Broote_Malicus.lua#L5) \[ancestors\] · Vah, Shir, Luclin, Combine, Empire, intentional, ancestors, displaced, honorably, disarray |
| event\_say · 6 | e.message:findi("ancestors") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Broote_Malicus.lua#L7) Luclin, Eventually, Katta, Castellum, Vah, Shir, Loyalist, Combine, Empire, Beastlord, modifications, practitioners, relationship, shamanistic |

## T02103

**Celris Shadetracker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Celris_Shadetracker.lua)

NPC candidates 160154

**Inputs** · hail / dangers / activities

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Celris_Shadetracker.lua#L3) \[dangers\] · Magistrate, Celris, Shadetracker, Loyalist, Combine, Empire, Luclin, Tsaph, Katta, Hall, adventurers, extensively, inhabitants, explorers · directions, greeting · variable |
| event\_say · 4 | e.message:findi("dangers") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Celris_Shadetracker.lua#L5) \[activities\] · Luclin, Among, Coterie, Eternal, Night, particularly, activities, attempting, everywhere, attentive · warning |
| event\_say · 6 | e.message:findi("activities") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Celris_Shadetracker.lua#L7) Coterie, Eternal, Night, Aerie, Tenebrous, Mountains, Maidens, Eye, relatively, settlement, shipments, volatilis, wineskins · request, directions |
| event\_trade · 14 | Skin of Blood Like Substance #7776 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Celris_Shadetracker.lua#L15) Magus, Conlegium, Coterie, Eternal, Night, collecting, substance, examined, experts, results · request · variable • Faction Concilium Universus #1561 8 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -4 • QuestReward Validus Scout Cloak #7777 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02104

**Centurion Engrov** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Centurion_Engrov.lua)

NPC candidates 160254

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Centurion_Engrov.lua#L3) conversation, adventurer, engage, itself, enemy · greeting |

## T02105

**Centurion Kroldus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Centurion_Kroldus.lua)

NPC candidates 160049

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Centurion_Kroldus.lua#L3) conversation, adventurer, engage, itself, enemy · greeting |

## T02106

**Centurion Queniton** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Centurion_Queniton.lua)

NPC candidates 160050

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Centurion_Queniton.lua#L3) conversation, adventurer, engage, itself, enemy · greeting |

## T02107

**Centurion Relicor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Centurion_Relicor.lua)

NPC candidates 160051

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Centurion_Relicor.lua#L3) conversation, adventurer, engage, itself, enemy · greeting |

## T02108

**Centurion Talekor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Centurion_Talekor.lua)

NPC candidates 160019

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Centurion_Talekor.lua#L3) conversation, adventurer, engage, itself, enemy · greeting |

## T02109

**Condor** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Condor.lua)

NPC candidates 160138

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "attack", 1000 |
| event\_timer · 6 | e.timer == "attack" | stop\_timer "attack" |
| event\_trade · 15 | Recording Stone #29846 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Condor.lua#L16) Pefect, Tilbok, disappearing, considered, espoinage, recharge, shadaows · request, gratitude, question • Faction Validus Custodus #1503 5 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -2 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Mask of Espionage #5105 · XP 5000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02110

**Corporal Donfeld** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Donfeld.lua)

NPC candidates 160400

**Inputs** · hail / recuso / go after him / room / seru / erikal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Donfeld.lua#L3) \[Recuso\] · Governor, Erikal, Recuso, investigate, asked, short, sorry, slow · greeting |
| event\_say · 4 | e.message:findi("recuso") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Donfeld.lua#L5) \[go after him\] · Recuso, Sanctus, Seru, delitescent, information, gathering, potential, therefore |
| event\_say · 6 | player:GetFactionValue(NPC) \>= 350 and e.message:findi("go after him") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Donfeld.lua#L7) \[room\] · Marus, Seru, Recuso, Legionnaire, Marais, Shadowhaven, recognize, anywhere, directly, evidence, believe · request, directions, question • SummonCursorItem torn half of a note #18332 |
| event\_say · 9 | player:GetFactionValue(NPC) \>= 350 and e.message:findi("room") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Donfeld.lua#L10) Best, evidence, thanks, extra, space, done · directions, gratitude • SummonCursorItem Recuso Case File #17515 |
| event\_say · 12 | e.message:findi("seru") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Donfeld.lua#L13) Seru, Katta, attention, subsided, anymore, between, really · trade |
| event\_say · 14 | e.message:findi("erikal") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Donfeld.lua#L15) Erikal, Wolfeye, Katta, Castellum's, Governor, Governors, reconnaissance, exploration, upstairs, office |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 350 and Recuso File - Closed #29893 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Donfeld.lua#L23) Outstanding, Marais, Recuso, Magus, Conlegium, Validus, Custodus, educational, adversary, paramount, potential, sacrifice · variable • Faction Validus Custodus #1503 2 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Belt of Galin #29894 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02111

**Corporal Kent** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Kent.lua)

NPC candidates 160210

**Inputs** · hail / reporting for duty / annoying / shrieking

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Kent.lua#L3) \[reporting for duty\] · reporting, annoying, duty · question |
| event\_say · 4 | player:GetFaction(NPC) \< 5 and e.message:findi("reporting for duty") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Kent.lua#L5) Outstanding, Shadowscream, Barkhem, Shar, Vahl, substances, shrieking, students, supplies, deliver · request, question • SummonCursorItem Sonic Receptacle #17497 |
| event\_say · 7 | e.message:findi("annoying") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Kent.lua#L8) superiors, attitude, clever, isn't, hear · question · variable • Faction Validus Custodus #1503 -1 |
| event\_say · 10 | e.message:findi("shrieking") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Kent.lua#L11) wolves, sonic · question |
| event\_trade · 18 | Full Sonic Receptacle #29842 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Corporal_Kent.lua#L19) Dismissed, really, costs, done, down, keep · gratitude · variable • Faction Validus Custodus #1503 4 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -2 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward pool Combine Throwing Spear #10664 \| Validus Custodus Flight Arrow #10668 \| Combine Throwing Knife #10663 \| Combine Shuriken #10665 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02112

**Dersino** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Dersino.lua)

NPC candidates 160213

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Dersino.lua#L5) specific, stranger, speak, busy, work · directions, greeting, question |
| event\_trade · 12 | Seal of Beriol #4769 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Dersino.lua#L13) Beriol, Hopefully, Visit, research, deliver, friends, studies, teacher · request, directions • Faction House of Midst #1511 25 • Faction Traders of the Haven #1508 2 • QuestReward Book of Ancient Scribings #4770 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02113

**Dianna Dilsm** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Dianna_Dilsm.lua)

NPC candidates 160163

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Dianna_Dilsm.lua#L3) Arabella, Feel, endeavors, accurate, ceramics, detailed, sketches · directions, greeting |

## T02114

**Did** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Did.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Did.lua#L9) touch, foot · question |
| event\_enter · - | — | depop\_with\_timer |

## T02115

**Dralin K-Vekn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Dralin_K-Vekn.lua)

NPC candidates 160229

**Inputs** · hail / Inquisition / loyalists / new home

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Dralin_K-Vekn.lua#L3) \[Inquisition / Loyalists\] · Dralin, Vekn, Several, Teir, Dal, Combine, Empire, Tsaph, Katta, Seru, Luclin, Loyalist, Inquisition, Adjusting · greeting, conflict · variable |
| event\_say · 4 | e.message:findi("Inquisition") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Dralin_K-Vekn.lua#L5) Seru, Combine, Empire, Inquisition, Neriak, Obviously, Tsaph, Katta, Serus, Oggok, Grobb, Fortunately, Luclin, Age · hunt, conflict |
| event\_say · 6 | e.message:findi("loyalists") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Dralin_K-Vekn.lua#L7) \[new homes\] · Combine, Empire, Tsaph, Kattas, Loyalists, Luclin, Inquisition, Shadow, Haven, Norrath, Twilight, Sea, philosophies, overlooking · request |
| event\_say · 8 | e.message:findi("new home") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Dralin_K-Vekn.lua#L9) Norrath, Luclin, Katta, Castellum, demi-humans, individuals, majority, handful, humans |

## T02116

**Drenic Garrison** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Drenic_Garrison.lua)

NPC candidates 160173

**Inputs** · hail / materials and samples / ash and blood / counteragents / snake people / anatomy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Drenic_Garrison.lua#L3) \[materials and samples\] · Drenic, Garrison, Governor, Science, Katta, Castellum, researchers, assistance, scientific, currently, endeavors · greeting |
| event\_say · 4 | e.message:findi("materials and samples") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Drenic_Garrison.lua#L5) \[ash and blood / counteragents / snake people\] · Magus, Conlegium, Vampyres, Coterie, Eternal, Night, Maralicis, Dilsm, Governor, Health, Luclin, Finally, Erikal, Wolfeye · conflict |
| event\_say · 6 | e.message:findi("ash and blood") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Drenic_Garrison.lua#L8) Every, Avir, Sterbla, Magus, Conlegium, Governor, Magician, Studies, Kellari, Autumnfall, Lathin, Firetree, Coterie, Eternal · conflict |
| event\_say · 9 | e.message:findi("counteragents") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Drenic_Garrison.lua#L11) Since, Empires, Luclin, Still, Fungus, Grove, Paludal, Muck, Beetle, Mandible, Black, Fungal, Fiend, Spores · request |
| event\_say · 12 | e.message:findi("snake people") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Drenic_Garrison.lua#L14) \[anatomy\] · Twilight, Sea, Luclin, Magus, Conlegium, During, cooperating, encountered, suffocation, treacherous, approached · directions, warning |
| event\_say · 15 | e.message:findi("anatomy") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Drenic_Garrison.lua#L17) experiments, practically, breathing, creatures, whatever · hunt |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Drenic_Garrison.lua#L23) require, organs, people, snake, three |
| event\_trade · 26 | Muck Beetle Mandible #10412 + Black Fungal Fiend Spores #10413 + Green Fungal Fiend Spores #10414 + Grimfang Poison Sac #10415 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Drenic_Garrison.lua#L28) Excellent, Loyalist, Empire, Governor, Maralicis, Luclin, researchers, assistance, diseases, grateful, curing • Faction Magus Conlegium #1504 5 • Faction Katta Castellum Citizens #1502 1 • Faction Validus Custodus #1503 1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Mug of Purifying Tonic #31743 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Shissar Organs #10416 + Shissar Organs #10416 + Shissar Organs #10416 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Drenic_Garrison.lua#L40) Excellent, accomplishment, acquisition, fantastic, organs, work · variable • Faction Magus Conlegium #1504 10 • Faction Katta Castellum Citizens #1502 1 • Faction Validus Custodus #1503 1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -2 • Faction Hand Legionnaries #1541 -1 • QuestReward Amulet of the Grey Wastes #31744 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02117

**Elnerick Augustleaf** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Elnerick_Augustleaf.lua)

NPC candidates 160153

**Inputs** · hail / serve katta

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Elnerick_Augustleaf.lua#L3) Magistrate, Elnerick, Augustleaf, Katta, Castellum, Loyalist, Empire, Magus, Conlegium, Tsaph, discipline, available, emotional, excellent · directions, greeting · variable |
| event\_say · 4 | e.message:findi("serve katta") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Elnerick_Augustleaf.lua#L5) Praesertum, Leader, retrieved, shards, hope, show, told · question |
| event\_trade · 16 | Shard of the Shoulder #29881 + Shard of the Eye #29882 + Shard of the Hand #29883 + Shard of the Heart #29884 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Elnerick_Augustleaf.lua#L17) Slow, Lcea, Arx, Key, incantations, deteriorate, enchantment, accomplish, forgotten · request • Faction Concilium Universus #1561 50 • Faction Seru #1483 -5 • Faction Heart of Seru #1486 -25 • QuestReward Arx Key #3650 + Seal of Katta #7096 · exp 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02118

**Erikal Wolfeye** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Erikal_Wolfeye.lua)

NPC candidates 160180

**Inputs** · hail / donfeld

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Erikal_Wolfeye.lua#L3) \[Corporal Donfeld\] · Erikal, Wolfeye, Governor, Unfortunately, Katta, Castellum, Corporal, Donfeld, exploration, exploring, project, reminds, actual · greeting · variable |
| event\_say · 4 | e.message:findi("donfeld") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Erikal_Wolfeye.lua#L5) Corporal, Donfeld, Luclin, important, reaching, crucial, allies, future |

## T02119

**Evonna Songslinger** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Evonna_Songslinger.lua)

NPC candidates 160215

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Evonna_Songslinger.lua#L3) Care, sing, song · greeting, question |

## T02120

**Fallar Grolden** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Fallar_Grolden.lua)

NPC candidates 160181

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Fallar_Grolden.lua#L3) Second, Skin, Armory, Hahaha, protection, excellent, recommend, planning, wouldn't · greeting |

## T02121

**Galren Fuzzytoes** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Galren_Fuzzytoes.lua)

NPC candidates 160264

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Galren_Fuzzytoes.lua#L3) listen, busy, chat |

## T02122

**Glixx Tobbnokcog** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Glixx_Tobbnokcog.lua)

NPC candidates 160152

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Glixx_Tobbnokcog.lua#L3) You'll, Magistrate, Glixx, Tobbnokcog, Loyalist, Combine, Empire, Luclin, Tsaph, Katta, Castellum, completely, dedication, disrespect · variable |

## T02123

**Granic Malicus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Granic_Malicus.lua)

NPC candidates 160182

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Granic_Malicus.lua#L3) Lightening, Blades, Smithy, You'll, Luclin, excellent, anywhere, quality, weapons, welcome · directions, greeting |

## T02124

**Gundal Bronzebrow** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Gundal_Bronzebrow.lua)

NPC candidates 160187

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Gundal_Bronzebrow.lua#L3) Luclin, foreigner, grimlings, territory, brought, quality · greeting |

## T02125

**Heracus Helsin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Heracus_Helsin.lua)

NPC candidates 160178

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Heracus_Helsin.lua#L3) Katta, Castellum, Reserve, establishment, adventurer, belongings, welcome, assure · greeting, trade |

## T02126

**Holin Aeridia** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Holin_Aeridia.lua)

NPC candidates 160168

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |
| event\_trade · 12 | Holin Aeridia's Belongings #10682 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Holin_Aeridia.lua#L13) materializes, materialize, belongings, carefully, etherial · variable • Faction Spirits of Katta Castellum #1538 10 • Faction Nathyn Illuminious #1505 -1 • Faction Katta Castellum Citizens #1502 1 • QuestReward Staff of Ethereal Energy #10685 · XP 1000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02127

**Incantator Jak Masric** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Incantator_Jak_Masric.lua)

NPC candidates 160252

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Incantator_Jak_Masric.lua#L3) regrettably, important, converse, research, middle · greeting |
| event\_trade · - | — | [L9 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Incantator_Jak_Masric.lua#L9) autarkic, require, robes, shade, three |
| event\_trade · 11 | Autarkic Shade Lord Robe #7373 + Autarkic Shade Robe #7374 + Autarkic Shade Robe #7374 + Autarkic Shade Robe #7374 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Incantator_Jak_Masric.lua#L12) Hopefully, Magus, Conlegium, successfully, allegiance, assistance, contain, imprint · gratitude • Faction Magus Conlegium #1504 10 • Faction Katta Castellum Citizens #1502 1 • Faction Validus Custodus #1503 1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -2 • Faction Hand Legionnaries #1541 -2 • QuestReward Magus Conlegium Token #7394 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02128

**Jacob Rutledge** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Jacob_Rutledge.lua)

NPC candidates 160257

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Jacob_Rutledge.lua#L3) Inquisition, Haha, congenial, villains, company, lurking, sloshed · greeting |

## T02129

**Jarin Lorean** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Jarin_Lorean.lua)

NPC candidates 160262

**Inputs** · hail / the good

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \<= 5 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Jarin_Lorean.lua#L6) Can't, Leave, busy · standing, question |
| event\_say · 4>7 | player:GetFaction(NPC) \<= 5 → e.message:findi("the good") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Jarin_Lorean.lua#L8) knowledge, caught, guards, stuff, deny • SummonCursorItem Smuggled Goods #19840 |
| event\_trade · 17 | Note to Jarin #19841 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Jarin_Lorean.lua#L18) nervously, official', business, watching, glances · request, standing, question • Faction Haven Smuggler Associates #1605 25 • Faction Haven Smugglers #1542 25 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02130

**Kellari Autumnfall** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kellari_Autumnfall.lua)

NPC candidates 160190

**Inputs** · hail / unja sent me / undead attack / colain / handle this matter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kellari_Autumnfall.lua#L3) Kellari, Autumnfall, Governess, Enchantment, Studies, appointment, afraid, excuse, formal, friend · greeting, question |
| event\_say · 4 | e.message:findi("unja sent me") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kellari_Autumnfall.lua#L5) Governor, Unja, That's, adventurer's, deciphering, information, governors, epidemic · standing, question |
| event\_say · 6 | e.message:findi("undead attack") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kellari_Autumnfall.lua#L7) Most, Oddly, authorization, completely, cemetery, complete, progress · question |
| event\_say · 8 | e.message:findi("colain") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kellari_Autumnfall.lua#L9) She's, Bah, Tenebrous, Colain, Jasior, ceremonies, assisting, governors, mobilized, courier |
| event\_say · 10 | e.message:findi("handle this matter") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kellari_Autumnfall.lua#L11) Maybe, assistance, separate, hunting, samples, return · request, gratitude • QuestReward 10 Tray Specimen Kit #17103 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 19 | Completed Specimen Kit #3870 | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kellari_Autumnfall.lua#L20) Colain, complexion, involved, assumed, someone, thought • QuestReward Note from Kellari #3872 · XP 5000 · coin math.random(10)c math.random(10)s math.random(10)g math.random(10)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02131

**Keylara Abanjabi** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Keylara_Abanjabi.lua)

NPC candidates 160158

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Keylara_Abanjabi.lua#L3) Magistrate, Keylara, Abanjabi, Katta, Castellum, Grand, City, Loyalist, Combine, Empire, Even, Tsaph, fulfilling, teachings · greeting · variable |

## T02132

**Kitty Barleou** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kitty_Barleou.lua)

NPC candidates 160183

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kitty_Barleou.lua#L3) Luclin, Survivalist, Supplies, Phosphorescent, Lantern, adventurer, traveling, interest, merchant, products · greeting, question |

## T02133

**Klandar Bronzebrow** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Klandar_Bronzebrow.lua)

NPC candidates 160157

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Klandar_Bronzebrow.lua#L3) Magistrate, Klandar, Bronzebrow, Loyalist, Combine, Empire, Tsaph, Katta, enlightening, indicative, prejudices, unyielding, mountains · directions, greeting · variable |

## T02134

**Kroldar Strongarm** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kroldar_Strongarm.lua)

NPC candidates 160395

**Inputs** · hail / eternal night

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kroldar_Strongarm.lua#L3) \[Coterie of the Eternal Night\] · Governor, Kroldar, Strongarm, Katta, Castellum, Validus, Custodus, Warfare, Empire, Loyalist, Combine, Inquisition, Sanctus, Seru |
| event\_say · 4 | e.message:findi("eternal night") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kroldar_Strongarm.lua#L6) Coterie, Eternal, Night, abominations, annihilation, descendents, dedicated, destroyed · request |
| event\_trade · - | — | [L12 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kroldar_Strongarm.lua#L12) Vampyres, require, fangs, four |
| event\_trade · 15 | Vampyre Fang #2691 + Vampyre Fang #2691 + Vampyre Fang #2691 + Vampyre Fang #2691 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Kroldar_Strongarm.lua#L17) Coterie, Eternal, Night, respectfully, ambitious, dedicated, confront, continue · hunt, gratitude • Faction Validus Custodus #1503 5 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Vial of Blessed Water #31728 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02135

**Lathin Firetree** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lathin_Firetree.lua)

NPC candidates 160189

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lathin_Firetree.lua#L3) Lathin, Firetree, Governor, Wizardry, Magus, Conlegium, experimentation, importance, abundance, research, present · variable |
| event\_trade · - | — | [L9 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lathin_Firetree.lua#L9) Phenic, Autarkic, Shade, Lord, Belt, instructions, require |
| event\_trade · 11 | Instructions for Lathin Firetree #7270 + Autarkic Shade Lord Belt #7169 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lathin_Firetree.lua#L12) Phenic, Shade, Coterie, Eternal, Night, High, Quality, Firing, Sheet, questioning, dangerous, figurine, likeness, uncommon · request, directions • Faction Magus Conlegium #1504 2 • Faction Katta Castellum Citizens #1502 1 • Faction Validus Custodus #1503 1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Shade Figurine Sketch #7271 + Conlegium Enchanted Glaze #7272 · exp 1000000 |
| event\_trade · 21 | Shade Summoning Figurine #7273 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lathin_Firetree.lua#L22) Excellent, Theurgus, Ajeea, Polaja, immediately, wonderfully, gathering, summoners, summoning • Faction Magus Conlegium #1504 5 • Faction Katta Castellum Citizens #1502 1 • Faction Validus Custodus #1503 1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Shade Summoning Figurine #7779 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer 160410 • depop\_with\_timer 160252 • depop\_with\_timer 160253 • unique\_spawn #Theurgus\_Ajeea\_Polaja · 160133, 0, 0, -75, -807, 8, 164 • unique\_spawn #Praecantor\_Selis\_Dawneyes · 160142, 0, 0, -120, -808, 8, 88 • unique\_spawn #Incantator\_Jak\_Masric · 160160, 0, 0, -97, -858, 8, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02136

**Lcea Katta** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lcea_Katta.lua)

NPC candidates 160375

**Inputs** · arx key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("arx key") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lcea_Katta.lua#L3) Arx, Key, Seru, Praesertum, Elnerick, Augustleaf, Katta, Runed, transported, building, compiled, received, retrieve · request, directions • SummonCursorItem Lcea's Jewel Box #17613 |
| event\_trade · 12 | Lcea's Jewel Box #7000 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lcea_Katta.lua#L13) Amazing, Katta, Arx, Key, Seru, Sanctus, Destroy, Signet, Earring, underestimated, acomplish, retaliate, actually, betrayer · request, hunt • Faction Concilium Universus #1561 100 • Faction Seru #1483 -10 • Faction Heart of Seru #1486 -50 • QuestReward Signet Earring of Veracity #29860 · exp 10000 |
| event\_trade · 19 | Signet Earring of Veracity #29860 + Head of the Inquisitor #7810 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lcea_Katta.lua#L20) Katta, Sanctus, Seru, astounding, justice, fallen, leader, myself · directions • Faction Concilium Universus #1561 200 • Faction Seru #1483 -20 • Faction Heart of Seru #1486 -100 • QuestReward Sigil Earring of Veracity #29861 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02137

**Legionnaire** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire.lua)

NPC candidates 160139

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "attack", 1000 |
| event\_timer · 6 | e.timer == "attack" | stop\_timer "attack" |

## T02138

**Legionnaire Akixok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Akixok.lua)

NPC candidates 160278

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Akixok.lua#L3) converse, friend, musn't, sorry, duty |

## T02139

**Legionnaire Avoretes** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Avoretes.lua)

NPC candidates 160055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Avoretes.lua#L3) converse, friend, musn't, sorry, duty |

## T02140

**Legionnaire Banictus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Banictus.lua)

NPC candidates 160005

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Banictus.lua#L3) converse, friend, musn't, sorry, duty |

## T02141

**Legionnaire Brugnar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Brugnar.lua)

NPC candidates 160287

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Brugnar.lua#L3) converse, friend, musn't, sorry, duty |

## T02142

**Legionnaire Byronius** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Byronius.lua)

NPC candidates 160031

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Byronius.lua#L3) converse, friend, musn't, sorry, duty |

## T02090

**Legionnaire Claudius** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23%23Legionnaire_Claudius.lua)

NPC candidates 160378

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "attack", 2000 |
| event\_timer · 9>11 | e.timer == "attack" → count == 1 | spawn2 Legionnaire · 160139, 0, 0, -1191, -6, -266, 0 |
| event\_timer · 9>13 | e.timer == "attack" → count == 2 | spawn2 Legionnaire · 160139, 0, 0, -1191, -6, -266, 0 • spawn2 Legionnaire · 160139, 0, 0, -1191, -6, -266, 0 • spawn2 Condor · 160138, 0, 0, -1005, 54, -266, 0 |
| event\_timer · 9>17 | e.timer == "attack" → count == 3 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23%23Legionnaire_Claudius.lua#L18) discovered, alone, left • stop\_timer "attack" |

## T02091

**Legionnaire Claudius** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Legionnaire_Claudius.lua)

NPC candidates 160378

**Inputs** · traitor to the Validus Custodus

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("traitor to the Validus Custodus") → vahn.valid | unique\_spawn #Vahn · 160140, 0, 0, vahn:CastToNPC().X, vahn:CastToNPC().Y, vahn:CastToNPC().Z, vahn:CastToNPC().Heading • depop 160137 • unique\_spawn ##Legionnaire\_Claudius · 160141, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_waypoint\_arrive · 15 | e.wp == 34 | unique\_spawn Vahn · 160137, 0, 0, -1149, 67, -265, 100 |
| event\_waypoint\_arrive · 17>18 | e.wp == 35 → vahn.valid | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Legionnaire_Claudius.lua#L19) Legionnaire, Claudius, suspicious, certainly, demeanor, whispers, hushed |
| event\_waypoint\_arrive · 21>22 | e.wp == 36 → vahn.valid | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Legionnaire_Claudius.lua#L23) Claudius, completed, parchment, business, appears, parties · request |
| event\_waypoint\_arrive · 25>26 | e.wp == 37 → vahn.valid | [L27 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Legionnaire_Claudius.lua#L27) Claudius, disappearing, direction, glances, shadows, either • [L28 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Legionnaire_Claudius.lua#L28) Vahn, tentatively, looks, meet, soon • [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Legionnaire_Claudius.lua#L29) See source • [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Legionnaire_Claudius.lua#L30) appearing, shadows, though, steps, thin |
| event\_waypoint\_arrive · 25 | e.wp == 37 | depop 160137 • depop |

## T02143

**Legionnaire Claudius** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Claudius.lua)

NPC candidates 160378

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Claudius.lua#L3) zzzzzzzzzzzzzz |
| event\_trade · 10 | Field Orders #29845 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Claudius.lua#L11) Huh, let's, taken, best, care · gratitude, standing, question • Faction Validus Custodus #1503 1 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • spawn2 #Legionnaire\_Claudius · 160136, 30, 0, -2107, 99, 33, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02144

**Legionnaire Cobnoggin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Cobnoggin.lua)

NPC candidates 160289

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Cobnoggin.lua#L3) converse, friend, musn't, sorry, duty |

## T02145

**Legionnaire Erallic** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Erallic.lua)

NPC candidates 160360

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Erallic.lua#L3) converse, friend, musn't, sorry, duty |
| event\_trade · 10 | A Vial of Thick Liquid #3881 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Erallic.lua#L11) completely, silently, falls, gasps, heard • Faction Validus Custodus #1503 1 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward An Empty Poison Vial #3883 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02146

**Legionnaire Garrok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Garrok.lua)

NPC candidates 160298

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Garrok.lua#L3) converse, friend, musn't, sorry, duty |

## T02147

**Legionnaire Hoblle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Hoblle.lua)

NPC candidates 160304

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Hoblle.lua#L3) converse, friend, musn't, sorry, duty |

## T02148

**Legionnaire Hugby** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Hugby.lua)

NPC candidates 160017

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Hugby.lua#L3) converse, friend, musn't, sorry, duty |

## T02149

**Legionnaire Loxscog** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Loxscog.lua)

NPC candidates 160309

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Loxscog.lua#L3) converse, friend, musn't, sorry, duty |

## T02150

**Legionnaire Neville** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Neville.lua)

NPC candidates 160416

**Inputs** · hail / tea maker

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Neville.lua#L5) Ugh, Vah, Shir, enhancing, tea-maker, stamina, bleary, coughs |
| event\_say · 6 | e.message:findi("tea maker") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Neville.lua#L7) Excuse, Adam, Lama, greenroot, brewer's, greyroot, straight, sparkly |
| event\_trade · 14 | Spiced Grimroot Tea #31772 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Neville.lua#L15) already, better, little, thanks, stuff · gratitude · variable • Faction Validus Custodus #1503 2 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward none · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02151

**Legionnaire Perealos** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Perealos.lua)

NPC candidates 160362

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Perealos.lua#L3) converse, friend, musn't, sorry, duty |

## T02152

**Legionnaire Poggle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Poggle.lua)

NPC candidates 160016

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Poggle.lua#L3) converse, friend, musn't, sorry, duty |

## T02153

**Legionnaire Quentin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Quentin.lua)

NPC candidates 160103

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Quentin.lua#L3) converse, friend, musn't, sorry, duty |

## T02154

**Legionnaire Remigius** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Remigius.lua)

NPC candidates 160106

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Remigius.lua#L3) converse, friend, musn't, sorry, duty |

## T02155

**Legionnaire Revones** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Revones.lua)

NPC candidates 160359

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Revones.lua#L3) converse, friend, musn't, sorry, duty |

## T02156

**Legionnaire Rokgar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Rokgar.lua)

NPC candidates 160327

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Rokgar.lua#L3) converse, friend, musn't, sorry, duty |

## T02157

**Legionnaire Romaric** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Romaric.lua)

NPC candidates 160361

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Romaric.lua#L3) converse, friend, musn't, sorry, duty |

## T02158

**Legionnaire Tribledek** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Tribledek.lua)

NPC candidates 160090

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Tribledek.lua#L3) converse, friend, musn't, sorry, duty |

## T02159

**Legionnaire Urolic** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Urolic.lua)

NPC candidates 160363

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Urolic.lua#L3) converse, friend, musn't, sorry, duty |

## T02160

**Legionnaire Veak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Veak.lua)

NPC candidates 160334

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Veak.lua#L3) converse, friend, musn't, sorry, duty |

## T02161

**Legionnaire Ximbl** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Ximbl.lua)

NPC candidates 160338

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Ximbl.lua#L3) converse, friend, musn't, sorry, duty |

## T02162

**Legionnaire Yarolok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Yarolok.lua)

NPC candidates 160091

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Yarolok.lua#L3) converse, friend, musn't, sorry, duty |

## T02163

**Legionnaire Yolicus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Yolicus.lua)

NPC candidates 160341

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Yolicus.lua#L3) converse, friend, musn't, sorry, duty |

## T02164

**Legionnaire Zalobnokin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Zalobnokin.lua)

NPC candidates 160342

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Legionnaire_Zalobnokin.lua#L3) converse, friend, musn't, sorry, duty |

## T02165

**Lizsa Barleou** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lizsa_Barleou.lua)

NPC candidates 160145

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lizsa_Barleou.lua#L3) Katta, Castellum, Shadow, Haven, Shar, Vahl, Magistrate, Broote, Governess, Rallena, Spiritists, Sanctus, Seru, representatives · variable |

## T02223

**lyneea** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua)

NPC candidates 160219

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| LyneeaLecture · - | — | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L5) Olam, Loyalist, Ale, coppers, waitin, drunk, fresh, ready · question |
| LyneeaLecture · 9 | olam.valid | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L10) begin, beat |
| LyneeaLecture · - | — | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L14) attempts, copper, misses, table, flip · trade |
| LyneeaLecture · 17 | olam.valid | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L18) attempts, copper, misses, table, flip · trade |
| LyneeaLecture · - | — | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L22) attempts, succeeds, copper, table, flip · trade |
| LyneeaLecture · 25 | olam.valid | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L26) Nice, drinks, gulp, toss |
| LyneeaLecture · 30 | olam.valid | [L31 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L31) attempts, succeeds, copper, table, flip · trade |
| LyneeaLecture · - | — | [L35 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L35) drinks, gulp |
| LyneeaLecture · - | — | [L38 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L38) attempts, succeeds, copper, table, flip · trade |
| LyneeaLecture · 41 | olam.valid | [L42 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L42) Nice, drinks, gulp, toss |
| LyneeaLecture · 46 | olam.valid | [L47 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L47) attempts, copper, misses, table, flip · trade |
| LyneeaLecture · - | — | [L54 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L54) attempts, succeeds, copper, table, flip · trade |
| LyneeaLecture · 57 | olam.valid | [L58 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L58) another, begins, dizzy, takes, gulp |
| LyneeaLecture · - | — | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L62) feeling · question |
| LyneeaLecture · 65 | olam.valid | [L66 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L66) fine, i'll • DoAnim 16 |
| LyneeaLecture · 72 | jacob.valid | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L73) Olam, cleaning, planning, spill, hope |
| LyneeaLecture · - | — | [L77 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/lyneea.lua#L77) Olam, liquor, hold |
| LyneeaSpawn · - | — | set\_timer "start", 690000 |
| LyneeaSpawn · - | — | set\_timer "Lyneea\_hb", 8000 |
| event\_encounter\_load · - | — | register\_npc\_event "lyneea" Event.timer 160219 LyneeaHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "lyneea" Event.spawn 160219 LyneeaSpawn |

## T02166

**Lyneea Doyle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lyneea_Doyle.lua)

NPC candidates 160219

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Lyneea_Doyle.lua#L3) wouldn't, against, coppers, healthy, afraid · greeting, question · variable |

## T02167

**Maralicis Dilsm** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Maralicis_Dilsm.lua)

NPC candidates 160150

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Maralicis_Dilsm.lua#L3) Maralicis, Dilsm, Governor, Health, Martial, Training, Katta, Castellum, Validus, Custodus, Enemies, adventurer, unprepared, important |

## T02168

**Margy O-Koyle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Margy_O-Koyle.lua)

NPC candidates 160199

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Margy_O-Koyle.lua#L3) Don't, selection, thinkin, browse, though, walkin · standing |

## T02169

**Maria Whispersong** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Maria_Whispersong.lua)

NPC candidates 160185

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Maria_Whispersong.lua#L3) Starlight, Music, Katta, Castellum, instruments, instrument, interested, craftsman, crafted · directions, greeting |

## T02170

**Markil Jurbac** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Markil_Jurbac.lua)

NPC candidates 160143

**Inputs** · hail / halle / phenic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Markil_Jurbac.lua#L3) Governor, Markil, Jurbac, Katta, Castellum, assistance, primary, uphold, duty · greeting, question · variable |
| event\_say · 4 | e.message:findi("halle") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Markil_Jurbac.lua#L5) Legionnaire, Halle, Phenic, Forgive, bureaucrat, official, work · question |
| event\_say · 6 | e.message:findi("phenic") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Markil_Jurbac.lua#L7) Magistrate, Phenic, Dionicas, Katta, Cestellum, magistrates, business, presence, soldiers, example · question |
| event\_trade · 14 | Sealed Message #18331 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Markil_Jurbac.lua#L15) Halle, Tis, Governor, Tilbok's, Tilbok, information, treachery, cowardly, greatest, council · request, directions • Faction Validus Custodus #1503 2 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Dossier: Case 3463827 #29844 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02171

**Maryssa Talbson** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Maryssa_Talbson.lua)

NPC candidates 160216

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Maryssa_Talbson.lua#L3) What's, Kerreopi, friend, poison, it's, lots · question |

## T02172

**Mehgyn Garrison** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Mehgyn_Garrison.lua)

NPC candidates 160144

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Mehgyn_Garrison.lua#L3) Mehgyn, Garrison, Governess, Entertainment, Katta, Castellum, instrument, essential, festivals, technique, citizens · greeting · variable |

## T02173

**Melodei Cruzsia** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Melodei_Cruzsia.lua)

NPC candidates 160201

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Melodei_Cruzsia.lua#L3) Nathyn, acquaintance, expecting, pleasure, company, suppose |

## T02174

**Miguel Talbson** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Miguel_Talbson.lua)

NPC candidates 160217

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Miguel_Talbson.lua#L3) Pull, Lyneea, Borean, outdrink, coppers, drunken, friend, drink · warning, greeting |

## T02092

**Miller** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Miller.lua)

NPC candidates 160376

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Miller.lua#L3) Whatcha, Yer, Arboast's, interruptin', laying, middle, story-, truth · question |

## T02175

**Monika Helsin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Monika_Helsin.lua)

NPC candidates 160162

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Monika_Helsin.lua#L3) Adornments, Night, available, jewelry, quality, section, welcome · directions, greeting |

## T02176

**Morfesh O-Koyle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Morfesh_O-Koyle.lua)

NPC candidates 160200

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Morfesh_O-Koyle.lua#L3) practitioner, alchemical, interested, selection, imported · greeting |

## T02093

**Nathyn Illuminious** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Nathyn_Illuminious.lua)

NPC candidates 160135

**Inputs** · hail / valdanov zefeer \| first\_badge\_nathyn / quite some time \| first\_badge\_nathyn / captured vampyres \| first\_badge\_nathyn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Nathyn_Illuminious.lua#L5) concerning, commoners, premises, pressing, yourself · directions |
| event\_say · 6 | qglobals\["first\_badge\_nathyn"\] ~= nil and e.message:findi("valdanov zefeer") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Nathyn_Illuminious.lua#L7) \[quite some time\] · Valdanov, Zevfeer, Shadow, Haven, Luclin, Since, environments, enchantment, components, alchemist, interests · request |
| event\_say · 8 | qglobals\["first\_badge\_nathyn"\] ~= nil and e.message:findi("quite some time") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Nathyn_Illuminious.lua#L9) \[captured vampyres\] · Valdanov, Katta, Castellum, Vah, Shir, Magus, Conlegium, questionable, dangerously, alchemical, frequently, physiology |
| event\_say · 10 | qglobals\["first\_badge\_nathyn"\] ~= nil and e.message:findi("captured vampyres") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Nathyn_Illuminious.lua#L11) Magus, Conlegium, Validus, Custodus, Katta, Castellum, Magistrate, Phenic, information, observation, unfortunate, requested, business · request, warning, conflict • QuestReward Report of Nathyns Questioning #31755 · XP 0 · coin 0c 0s 0g 0p • delete\_global "first\_badge\_nathyn" |
| event\_trade · 20 | Katta Castellum Badge of Service #31752 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/%23Nathyn_Illuminious.lua#L21) \[Valdanov Zefeer\] · Phenic, Valdanov, Zefeer, information, assisting, looking · question • set\_global "first\_badge\_nathyn", "1", 0, "F" • QuestReward Katta Castellum Badge of Service #31754 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02177

**Olam Polaja** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Olam_Polaja.lua)

NPC candidates 160223

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Olam_Polaja.lua#L3) Don't, stranger, suckered, yourself, coppers, advice · greeting |

## T02178

**Phenic Dionicas** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua)

NPC candidates 160159

**Inputs** · hail / vampyres / discover / Validus Custodus / Heratius Grolden / track down the defilers / Valdanov Zevfeer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L3) \[vampyres\] · Phenic, Dionicas, Magistrate, Loyalist, Combine, Empire, adventurer, troubles, vampyres, journey, cause · directions, greeting |
| event\_say · 4 | e.message:findi("vampyres") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L5) \[discover / Validus Custodus\] · Aye, Coterie, Eternal, Night, Validus, Custodus, initiated, discover, vampyres, freshly, vampyre |
| event\_say · 6 | e.message:findi("discover") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L7) \[Heratius Grolden\] · Shadow, Haven, Heratius, Grolden, Katta, Castellum, creatures, merchants, mountains, tenebrous, attacked · conflict |
| event\_say · 8 | e.message:findi("Validus Custodus") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L9) Validus, Custodus, Loyalist, Empire, Tsaph, Katta, Militia, Castellum, Galin, Dionicas, Commander, Chief, Heratius, Coterie |
| event\_say · 10 | e.message:findi("Heratius Grolden") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L11) \[track down the defilers\] · Heratius, Grolden, Validus, Custodus, Katta, Castellum, Several, Coterie, Eternal, Night, legionnaire, graveyard, heratius', listening |
| event\_say · 12 | player:GetFaction(NPC) \< 6 and e.message:findi("track down the defilers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L13) Heratius, Grolden, Shadow, Haven, Katta, Castellum, bloodsucking, encountered, responsible, reasonable, creatures · request, conflict • SummonCursorItem Request Form #31753 |
| event\_say · 15 | player:GetFaction(NPC) \> 5 and e.message:findi("track down the defilers") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L16) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 17 | e.message:findi("Valdanov Zevfeer") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L18) Valdanov, Zevfeer, Katta, Castellum, Nathyn, Illuminious, Apparently, Shadow, Haven, occasionally, individual, according, alchemist, completed · request, directions |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L25) Ashes, Valdanov, Zevfeer, Magus, Conlegium, Token, Katta, Castellum, Badge, Service, require, reward, strive, honor · gratitude |
| event\_trade · 26 | player:GetFaction(NPC) \< 6 and Water-stained note #18330 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L27) Halle, Legionnaires, Governor, Markil, suspicions, overheard, concerns, careful, managed · request, gratitude, warning • Faction Concilium Universus #1561 2 • Faction Seru #1483 -1 • Faction Heart of Seru #1486 -1 • QuestReward Sealed Message #18331 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Old Merchant Records #18352 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L33) \[Valdanov Zevfeer\] · Most, Valdanov, Zevfeer, Nathyn, Illuminious, Present, Magistrates, interesting, alchemist, recognize, question, inquire • Faction Concilium Universus #1561 2 • Faction Seru #1483 -1 • Faction Heart of Seru #1486 -1 • QuestReward Katta Castellum Badge of Service #31752 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | Report of Nathyns Questioning #31755 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L39) Valdanov, Vah, Shir, Legionnaire, Falion, Tenebrous, Mountains, Gate, Vampyre, Badge, Service, Validus, Custodus, questioning · directions, question • Faction Concilium Universus #1561 2 • Faction Seru #1483 -1 • Faction Heart of Seru #1486 -1 • QuestReward Orders for Legionnaire Falion #31756 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | A Worn Research Book #18449 | [L45 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L45) Among, Valdanov, Governor, Lathin, Magus, Conlegium, Nathyn, Illuminious, investigation, instructions, imprisoned, providing, wondering · directions, trade, conflict • Faction Concilium Universus #1561 4 • Faction Seru #1483 -1 • Faction Heart of Seru #1486 -2 • QuestReward Instructions for Lathin Firetree #7270 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 50 | Enchanted Record of Events #7361 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L51) Validus, Custodus, Valdanov, Zevfeer, Katta, Castellum, Badge, Service, Magus, Conlegium, Token, revelations, disturbing, honorable · request, hunt, directions, gratitude • Faction Concilium Universus #1561 25 • Faction Seru #1483 -2 • Faction Heart of Seru #1486 -12 |
| event\_trade · 55 | Arbogast's Holy Water #29899 | [L56 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L56) splashed, burning, despite, spilled, appear · variable • QuestReward Phenic's Water #29898 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 58 | Vampyre Volatilis Ashes #7397 + Katta Castellum Badge of Service #31757 + Magus Conlegium Token #7394 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Phenic_Dionicas.lua#L59) Katta, Castellum, Loyalist, Empire, Services, remembered, honorable, service, award, deeds • Faction Concilium Universus #1561 50 • Faction Seru #1483 -5 • Faction Heart of Seru #1486 -25 • QuestReward Loyalist Shield of Honor #7398 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02179

**Praecantor Ury Polaja** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Praecantor_Ury_Polaja.lua)

NPC candidates 160407

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Praecantor_Ury_Polaja.lua#L3) Shhh, concentration, creatures, dangerous, maintain, control |

## T02180

**Raesha Dawneyes** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Raesha_Dawneyes.lua)

NPC candidates 160259

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Raesha_Dawneyes.lua#L3) Luclin, garments, tailored, looking, welcome, finest · greeting |

## T02181

**Raien Talikar** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Raien_Talikar.lua)

NPC candidates 160169

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |
| event\_trade · 12 | Raien Talikars Belongings #10683 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Raien_Talikar.lua#L13) materializes, materialize, belongings, carefully, etherial · variable • Faction Spirits of Katta Castellum #1538 10 • Faction Nathyn Illuminious #1505 -1 • Faction Katta Castellum Citizens #1502 1 • QuestReward Scimitar of Ethereal Energy #10699 · XP 1000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02182

**Rallena Doyle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rallena_Doyle.lua)

NPC candidates 160148

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rallena_Doyle.lua#L3) Rallena, Doyle, Governess, Shamanism, Katta, Castellum, Magistrate, Malicus, Luclin, Vah, Shir, Spiritists, Shar, Vahl · greeting · variable |

## T02183

**Rallic Aristos** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rallic_Aristos.lua)

NPC candidates 160146

**Inputs** · hail / acrylia mines / plan / required materials

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rallic_Aristos.lua#L5) \[acrylia mines\] · Rallic, Aristos, Governor, Katta, Castellum, Houses, Shadow, Haven, Vah, Shir, Shar, Vahl, Tenebrous, Mountains · trade · variable |
| event\_say · 6 | e.message:findi("acrylia mines") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rallic_Aristos.lua#L7) \[plan\] · Tenebrous, Mountains, Unfortunately, Negotiations, Several, predicament, controlled, developing, attempted, establish · directions |
| event\_say · 8 | e.message:findi("plan") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rallic_Aristos.lua#L9) Validus, Custodus, instrumental, acquisition, adventurers, frequently, yourselves |
| event\_say · 10 | e.message:findi("required materials") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rallic_Aristos.lua#L11) materials, highest, owlbear, quality, shades |
| event\_trade · 18 | Grimling Runner Pouch #31730 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rallic_Aristos.lua#L19) \[required materials\] · Excellent, immediately, materials, contents, crafting, examined · request • Faction Concilium Universus #1561 5 • Faction Seru #1483 -1 • Faction Heart of Seru #1486 -2 • QuestReward Rallic Pack Pattern #31729 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02184

**Rebecca Wolfeye** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rebecca_Wolfeye.lua)

NPC candidates 160164

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rebecca_Wolfeye.lua#L3) You'll, construct, planning, shooting, supplies, vampyres · greeting |

## T02185

**Roshawna Rhorer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Roshawna_Rhorer.lua)

NPC candidates 160126

**Inputs** · hail / tormented vah shir / dark spirits / rakshasa / help the souls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Roshawna_Rhorer.lua#L5) \[Tormented Vah Shir\] · Katta, Castellum, Shar, Vahl, Emissary, Tormented, Vah, Shir, Tenebrous, Mountains, foreigner, leisurely, addition, pleasure |
| event\_say · 6 | e.message:findi("tormented vah shir") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Roshawna_Rhorer.lua#L7) \[dark spirits / help the souls\] · Recently, Vah, Shir, Tenebrous, Mountains, Spirits, dishonorably, ferociously, experience, attacking, skeletons · directions, conflict, question |
| event\_say · 8 | e.message:findi("dark spirits") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Roshawna_Rhorer.lua#L9) \[Rakshasa\] · Unfortunately, Most, Vah, Shir, Rakshasa, controlling, manifesting, corruption, harnessing, intentions · hunt, directions |
| event\_say · 10 | e.message:findi("rakshasa") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Roshawna_Rhorer.lua#L11) Rakshasa, Whether, Because, conventional, spiritualist, creatures, destroyed, creature |
| event\_say · 12 | e.message:findi("help the souls") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Roshawna_Rhorer.lua#L13) Vah, Shir, Shar, Vahl, Fill, spiritualists, preparations, imprisoned, situation, tormented · request, hunt • SummonCursorItem Runed Iron Bound Chest #17079 |
| event\_trade · 21 | Sealed Runed Iron Bound Chest #31836 | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Roshawna_Rhorer.lua#L22) incantation, inscribed, arrival, arrives, courier • Faction Guardians of Shar Vahl #1513 5 • QuestReward none · XP 10000 · coin 0c 0s 0g 17p • unique\_spawn a\_vah\_shir\_courier · 160171, 31, 0, -544, 665, 4, 0 |
| event\_trade · 26 | Resealed Runed Iron Bound Chest #31839 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Roshawna_Rhorer.lua#L27) Shar, Vahl, Spiritist, Roleko, Grimling, Forest, occurrences, resurrected, explaining, possessed, situation · request • Faction Guardians of Shar Vahl #1513 2 • QuestReward Resealed Warded Iron Bound Chest #31840 + Roshawna's Report of Occurrences #31841 · exp 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02186

**Rowle Shieldson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rowle_Shieldson.lua)

NPC candidates 160207

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → tack.valid | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rowle_Shieldson.lua#L7) friend |
| event\_say · 5 | e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rowle_Shieldson.lua#L9) Sure'n, Norrath, Tack, politely, wonders, bottle, future, things · question |
| event\_say · 5>10 | e.message:findi("hail") → tack.valid | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rowle_Shieldson.lua#L11) Yar, Rowle, Norrath, drinkin', hearin', spirits, suchnot, comin' · question |
| event\_trade · 19 | Underfoot Brown #19967 | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Rowle_Shieldson.lua#L20) Ahhh, Yer, Feel, proclaiming, draining, together, amongst, coming · variable • Faction Validus Custodus #1503 1 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -4 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward none · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02187

**Salic Whispersong** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Salic_Whispersong.lua)

NPC candidates 160155

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Salic_Whispersong.lua#L3) Magistrate, Salic, Whispersong, Katta, Castellum, Empire, Loyalist, Combine, documentation, information, direction, regarding, detailed · directions · variable |

## T02188

**Saumeem Unja** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Saumeem_Unja.lua)

NPC candidates 160179

**Inputs** · hail / assassins / assistance / coterie infiltrators

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Saumeem_Unja.lua#L3) \[assassins / assistance\] · Governor, Defense, Katta, Castellum, Coterie, Eternal, Night, assistance, assassins, citizens, imminent, pleasure · greeting · variable |
| event\_say · 4 | e.message:findi("assassins") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Saumeem_Unja.lua#L6) Coterie, Eternal, Night, Katta, Castellum, Few, Kill, Assassin, Garrotes, Validus, Custodus, immediately, infiltrate, successful · request, hunt, conflict |
| event\_say · 7 | e.message:findi("assistance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Saumeem_Unja.lua#L9) Kellari, Autumnfall, Seek, information, adventurer, assistance, importance, delegated · directions |
| event\_say · 10 | e.message:findi("coterie infiltrators") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Saumeem_Unja.lua#L12) Illusionists, Gem, Condensed, Flame, Reflective, Combine, Claymore, infiltrator, disguising, themselves, creatures, difficult · request, hunt, gratitude |
| event\_trade · 20 | Coterie Assassin Garrote #31799 + Coterie Assassin Garrote #31799 + Coterie Assassin Garrote #31799 + Coterie Assassin Garrote #31799 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Saumeem_Unja.lua#L22) \[Coterie Infiltrators\] · Validus, Custodus, Coterie, Infiltrators, gratitude, notoriety, bravery, gaining, respect · request, gratitude · variable • Faction Validus Custodus #1503 10 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -5 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Reflective Combine Claymore #31829 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Vampyre Infiltrator Fang #31832 + Vampyre Infiltrator Fang #31832 + Gem of Condensed Flame #31831 + Reflective Combine Claymore #31829 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Saumeem_Unja.lua#L36) Congratulations, Validus, Custodus, Katta, Castellum, Ashbringer, continue, fervent, slayers, wielded, safety · variable • Faction Validus Custodus #1503 10 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -5 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Ashbringer #31830 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 47 | Colain's Head #3873 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Saumeem_Unja.lua#L48) unfortunate, corruption, occurrence, community, governors · gratitude • Faction Validus Custodus #1503 50 • Faction Katta Castellum Citizens #1502 5 • Faction Magus Conlegium #1504 5 • Faction Nathyn Illuminious #1505 -5 • Faction Coterie of the Eternal Night #1506 -5 • Faction Seru #1483 -5 • Faction Hand of Seru #1484 -25 • Faction Eye of Seru #1485 -5 • Faction Hand Legionnaries #1541 -5 • QuestReward Elaborately Gilded Wooden Spear #3875 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02225

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "lyneea" |
| file · - | — | load\_encounter "vampyre" |

## T02189

**Shara Aristos** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Shara_Aristos.lua)

NPC candidates 160147

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Shara_Aristos.lua#L3) Shara, Aristos, Governess, History, Lore, Magistrate, Salic, Katta, Castellum, Combine, Empire, abundance, accurate, detailed · greeting · variable |

## T02190

**Sharra O-Koyle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Sharra_O-Koyle.lua)

NPC candidates 160198

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Sharra_O-Koyle.lua#L3) alchemical, interested, stocked, welcome, browse · greeting |

## T02191

**Shay Aristos** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Shay_Aristos.lua)

NPC candidates 160184

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Shay_Aristos.lua#L3) Adornments, Night, occasions, selection, tailoring, clothing, supplies · greeting |

## T02192

**Shoeon Malicus** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Shoeon_Malicus.lua)

NPC candidates 160170

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |
| event\_trade · 12 | Shoeon Malicus' Belongings #10684 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Shoeon_Malicus.lua#L13) materializes, materialize, belongings, carefully, warhammer · variable • Faction Spirits of Katta Castellum #1538 10 • Faction Nathyn Illuminious #1505 -1 • Faction Katta Castellum Citizens #1502 1 • QuestReward Warhammer of Ethereal Energy #10686 · XP 1000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02193

**Strange** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Strange.lua)

NPC candidates 160430

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Strange.lua#L9) coming, sounds, front, seem, soil |
| event\_enter · - | — | depop\_with\_timer |

## T02194

**Tack Shieldson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tack_Shieldson.lua)

NPC candidates 160398

**Inputs** · share a pint / trouble

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("share a pint") → rowle.valid | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tack_Shieldson.lua#L7) That'd, Brell, change, mead'd, honey, short, beer · question |
| event\_say · 5 | e.message:findi("share a pint") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tack_Shieldson.lua#L9) Shhhhhh, Rowle, Speaking, Norrath, direction, chuckles, kneecap, pappy's, talkin' · question |
| event\_say · 5>10 | e.message:findi("share a pint") → rowle.valid | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tack_Shieldson.lua#L11) Tack, catches, trouble, roight, slowly, kinda · question |
| event\_say · 13>14 | e.message:findi("trouble") → rowle.valid | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tack_Shieldson.lua#L15) Luclin, broken-toothed, available, underfoot, dwarven, flashes |
| event\_say · 13 | e.message:findi("trouble") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tack_Shieldson.lua#L17) Ahhh, Brell, Boot, Beer, Validus, Custodus, celebrate, heritage, stompin', advance, helpin' · gratitude, standing |
| event\_trade · 25 | Boot Beer #19188 | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tack_Shieldson.lua#L26) Yar, That's, Damn, Validus, Custodus, porcelain, frothing, gingerly, handling, sometime · gratitude • Faction Validus Custodus #1503 1 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward none · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02195

**Teepa Berrytoe** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Teepa_Berrytoe.lua)

NPC candidates 160116

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Teepa_Berrytoe.lua#L3) Magistrate, Teepa, Berrytoe, Katta, Castellum, exceptional, meticulous, attention, craftsman, tradesman · directions, greeting |

## T02196

**Terasol** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Terasol.lua)

NPC candidates 160214

**Inputs** · hail / take the mining pick

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Terasol.lua#L5) Nice, However, shipment, supplies, usually, waiting, finest · directions · variable |
| event\_say · 6 | e.message:findi("take the mining pick") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Terasol.lua#L7) Send, Daesorak, regards, mining, picks • SummonCursorItem A Bundle of Mining Picks #4755 |
| event\_trade · 15 | A Jarbled Note #4754 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Terasol.lua#L16) \[take the mining picks\] · Daesorak, Dwarf, operation, wondering, supplies, imagine, needing · question • QuestReward none · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02197

**The ground** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/The_ground.lua)

NPC candidates 160110

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/The_ground.lua#L9) shook |
| event\_enter · - | — | depop\_with\_timer |

## T02198

**The smell** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/The_smell.lua)

NPC candidates 160109

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/The_smell.lua#L9) moving, decay, seems |
| event\_enter · - | — | depop\_with\_timer |

## T02199

**The study** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/The_study.lua)

NPC candidates 160424

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(160097) | set\_timer "depop\_servant", 10000 |
| event\_combat · - | — | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/The_study.lua#L8) feeling, behind, alone, locks |
| event\_combat · - | — | set\_timer "servant", 5000 |
| event\_timer · 13 | e.timer == "servant" | stop\_timer "servant" • stop\_timer "depop\_servant" • unique\_spawn a\_coterie\_servant · 160097, 0, 0, -719, 288, 35, 0 • depop\_with\_timer |
| event\_timer · 18 | e.timer == "depop\_servant" | stop\_timer "depop\_servant" • depop 160097 |

## T02200

**Tilbok Furrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua)

NPC candidates 160149

**Inputs** · hail / purpose / chambers / action / praesertum / who is Seru / i will help / i am with you / Where is claudius

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L5) Pleasure, Governor, Tilbok, Furrunner, Concilium, Universus, information, gathering, security, council, ruling · greeting · variable |
| event\_say · 6 | e.message:findi("purpose") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L7) \[chambers\] · Katta, Seru, Seru's, actually, chambers, poisoned, teaching, crusade · hunt, conflict |
| event\_say · 8 | e.message:findi("chambers") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L9) Seru's, Chamber, Sanctus, Seru, Consillium, Satchel, Etched, Earring, infiltrate, reports, require, effort, return · request, directions |
| event\_say · 10 | e.message:findi("action") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L11) \[Arx Key\] · Lcea, Tsaph, Katta's, Ask, Arx, Key, retrieving, escalated, advisor, closest, greatly |
| event\_say · 12 | e.message:findi("praesertum") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L13) Praesertum, Stay, Arx, Seru, identified, building, entrance, central, disturb · conflict |
| event\_say · 14 | e.message:findi("who is Seru") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L15) Seru, Combine, Empire, Inquisition, Katta, Luclin, confronted, discovered, expedition, treachery, unfailing |
| event\_say · 16 | e.message:findi("i will help") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L17) Excellent, Claudius, Vahn, Seru, Looks, complicated, connection, gibberish, watching, confuse · request, directions, question · variable • QuestReward Recording Stone #29846 · XP 0 · coin 0c 0s 0g 0p |
| event\_say · 19 | e.message:findi("i am with you") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L20) Claudius, Vahn, Validus, Custodus, Condor, Best, custodus', recording, anything, distance, quickly- · request · variable |
| event\_say · 21 | e.message:findi("Where is claudius") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L22) Claudius, undergarments, downstairs, anyway, asleep, ain't |
| event\_trade · 29 | Report to Tilbok #29891 | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L30) \[purpose\] · Finally, Euzan, Seru, Torsten, Every, Katta, information, constantly, converting, destroying, undercover · gratitude, standing • Faction Validus Custodus #1503 10 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -5 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Report Satchel #17121 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Etched Earring of Veracity #29858 + Full Satchel #29889 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L43) \[action\] · According, Seru, Arx, Praesertum, Consillium, Sanctus, underestimate, building, complex, reports, resides • Faction Validus Custodus #1503 20 • Faction Katta Castellum Citizens #1502 2 • Faction Magus Conlegium #1504 2 • Faction Nathyn Illuminious #1505 -2 • Faction Coterie of the Eternal Night #1506 -2 • Faction Seru #1483 -2 • Faction Hand of Seru #1484 -10 • Faction Eye of Seru #1485 -2 • Faction Hand Legionnaries #1541 -2 • QuestReward Runed Earring of Veracity #29859 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 55 | Dossier: Case 3463827 #29844 | [L56 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L56) midsentence, beginning, curiously, yourself, chuckle · request, question • Faction Validus Custodus #1503 2 • Faction Katta Castellum Citizens #1502 1 • Faction Magus Conlegium #1504 1 • Faction Nathyn Illuminious #1505 -1 • Faction Coterie of the Eternal Night #1506 -1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Field Orders #29845 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 67 | player:GetFaction(NPC) \< 5 and Mask of Espionage #5105 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tilbok_Furrunner.lua#L68) Condor, appreciate, everyone, recharge, telling, public · gratitude • QuestReward Mask of Espionage #5105 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02201

**Tobala Honeyjar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tobala_Honeyjar.lua)

NPC candidates 160192

**Inputs** · hail / nocturnal gardens / tasks / fertilizer / rare plants

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tobala_Honeyjar.lua#L5) \[Nocturnal Gardens\] · Governess, Tobala, Honeyjar, Katta, Castellum, Overseeing, Nocturnal, Gardens, agriculture, maintenance, ecology, duties · greeting · variable |
| event\_say · 6 | e.message:findi("nocturnal gardens") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tobala_Honeyjar.lua#L7) \[tasks\] · Nocturnal, Gardens, Luclin, maintenance, collection, completing, necessary, nutrients |
| event\_say · 8 | e.message:findi("tasks") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tobala_Honeyjar.lua#L9) \[fertilizer / rare plants\] · ingredients, fertilizer, competent, forager, create · request |
| event\_say · 10 | e.message:findi("fertilizer") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tobala_Honeyjar.lua#L11) Three, Owlbear, Dung, Piles, Fungus, Compost, Two, Netherbian, Nitrate, mundane, assist, humble, tasks, fill · request • QuestReward Empty Fertilizer Bag #17870 · XP 0 · coin 0c 0s 0g 0p |
| event\_say · 13 | e.message:findi("rare plants") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tobala_Honeyjar.lua#L14) Luclin, Illuminarium, Industria, Twilight, Orchid, Dawnflower, Seeds, Red, Sands, Cactus, Letalis, Zenith, Vine, constructing · request |
| event\_trade · 21 | Full Fertilizer Bag #31779 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tobala_Honeyjar.lua#L22) Illuminarium, Industria, artificial, tinkerers, trouble, working, figure · gratitude • Faction Concilium Universus #1561 2 • Faction Heart of Seru #1486 -1 • Faction Seru #1483 -1 • QuestReward Midnight Tangelo #12809 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Twilight Orchid #14936 + Dawnflower Seeds #14931 + Red Sands Cactus #14952 + Letalis Zenith Vine #14953 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Tobala_Honeyjar.lua#L28) Illuminarium, Industria, artificial, tinkerers, trouble, working, figure · gratitude • Faction Concilium Universus #1561 2 • Faction Heart of Seru #1486 -1 • Faction Seru #1483 -1 • QuestReward Foraging Machette #10695 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02202

**Toktonn Geerlok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Toktonn_Geerlok.lua)

NPC candidates 160174

**Inputs** · hail / acrylia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Toktonn_Geerlok.lua#L5) \[Acrylia\] · Governor, Toktonn, Geerlok, Loyalist, Combine, Katta, Castellum, Luclin, Acrylia, construction, engineering, maintenance, concerning, wonderful · variable |
| event\_say · 6 | e.message:findi("acrylia") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Toktonn_Geerlok.lua#L7) Depending, Tenebrous, Mountains, Grimlings, Instead, Validus, Custodus, unfortunately, luminescent, properties, marvelous, permitted · directions, gratitude, trade |
| event\_trade · 14 | Sturdy Grimling Mining Pick #2695 + Sturdy Grimling Mining Pick #2695 + Sturdy Grimling Mining Pick #2695 + Sturdy Grimling Mining Pick #2695 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Toktonn_Geerlok.lua#L15) Excellent, Soon, grimlings, precious, coerced, stingy, less • Faction Concilium Universus #1561 4 • Faction Seru #1483 -1 • Faction Heart of Seru #1486 -2 • QuestReward Industria Acrylia War Pick #31727 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02203

**Triblix Tikbok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Triblix_Tikbok.lua)

NPC candidates 160128

**Inputs** · hail / some work / acrylian phosphate / zelniak oil

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Triblix_Tikbok.lua#L3) \[some work\] · Pleasure, Illuminarium, Industria, looking, gaggle, meet, work · question |
| event\_say · 4 | e.message:findi("some work") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Triblix_Tikbok.lua#L5) \[zelniak oil / acrylian phosphate\] · Katta, Castellum, assistance, phosporous, construct, phosphate, acrylian |
| event\_say · 6 | e.message:findi("acrylian phosphate") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Triblix_Tikbok.lua#L8) Acrylian, luminescence, temperatures, containing, extremely, phosphate |
| event\_say · 9 | e.message:findi("zelniak oil") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Triblix_Tikbok.lua#L11) Zelniaks, Luclin, creatures, excellent, lanterns, bottles, produce |
| event\_trade · 19 | Acrylian Phosphate #10690 + Acrylian Phosphate #10690 + Acrylian Phosphate #10690 + Acrylian Phosphate #10690 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Triblix_Tikbok.lua#L21) extremely, phosphate, producing, wonderful, acrylian · gratitude · variable • Faction Katta Castellum Citizens #1502 2 • Faction Validus Custodus #1503 1 • Faction Magus Conlegium #1504 1 • Faction Citizens of Seru #1499 -1 • Faction Seru #1483 -1 • Faction Shoulders of Seru #1487 -1 • QuestReward Phosphorous Torch #2596 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Zelniak Oil #10691 + Zelniak Oil #10691 + Zelniak Oil #10691 + Zelniak Oil #10691 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Triblix_Tikbok.lua#L32) burning, daytime, pretty, didnt, fires · gratitude · variable • Faction Katta Castellum Citizens #1502 2 • Faction Validus Custodus #1503 1 • Faction Magus Conlegium #1504 1 • Faction Citizens of Seru #1499 -1 • Faction Seru #1483 -1 • Faction Shoulders of Seru #1487 -1 • QuestReward Combine Fire Flasks #10694 · XP 500 · coin 0c 0s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02224

**vampyre** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua)

NPC candidates 160133, 160165, 160166, 160167

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| AutarkicLecture · - | — | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L9) Meddling, Nathyn, Illuminious, fleshlings, captivity, castellum, dangerous, knowledge · directions, question |
| AutarkicLecture · 12 | Incanter.valid | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L13) Lord, Sfarosh, Magistrates, Loyalist, Empire, Valdanov, Zevfeer, information, alchemist, questions, summoning, demanded · directions, question |
| AutarkicLecture · - | — | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L17) Akhevan, Order, Autarkic, Umbrage, Akheva, Valdanovs, experimentation, fascinating, information, motivation, possible · conflict |
| AutarkicLecture · 20 | Praecantor.valid | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L21) Care, experimentation, enlighten, outcome, hidden, aware · question |
| AutarkicLecture · - | — | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L25) Order, Akhevan, Shadow, Tegi, Valdanov, Vampyre, Volatilis, Nathyns, circulatory, complicated, non-akheves, fleshlings, imprisoned · conflict |
| AutarkicLecture · 28 | Theurgus.valid | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L29) Nathyn, Illuminious, imprisoned, mansion, came · question |
| AutarkicLecture · - | — | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L33) Valdanov, Akhevan, Nathyn, Katta, Castellum, explanation, questioning, discovered, imprisoned, enchanted · directions, conflict |
| AutarkicLecture · - | — | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L36) Foolish, fleshlings, arriving, allies, chance, seems |
| AutarkicLecture · 37 | Theurgus.valid | SetAppearance 3 |
| AutarkicLecture · 40 | Praecantor.valid | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L41) Ajeea, What's, happened, powers, sense, dark, work · question |
| AutarkicLecture · 43 | Incanter.valid | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L44) Ajeea, Prepare, containment, yourselves, breaking, circle, down |
| AutarkicLecture · - | — | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L48) Order, Autarkic, Umbrage, fleshling, failed, feeble, slaves, magic |
| AutarkicLecture · 49 | Praecantor.valid | [L50 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L50) Ajeea, comotose, magical, rushes, vanish, flash • [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L51) Eliminate, Selis, Ajeea, Seek, Conlegium, concentrate, creatures, intrusion, permanent, research · request, directions • depop 160133 • depop 160142 • depop 160160 |
| AutarkicLecture · - | — | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L56) Attempt, creature, matters, shadows, slumber, succeed · request, hunt, conflict |
| AutarkicLecture · - | — | unique\_spawn #Autarkic\_Lord\_Sfarosh · 160166, 0, 0, Autarkic:CastToNPC().X, Autarkic:CastToNPC().Y, Autarkic:CastToNPC().Z, Autarkic:CastToNPC().Heading |
| AutarkicLecture · - | — | spawn2 an\_autarkic\_umbrage\_shade · 160167, 0, 0, -25, -762, 4, 160 |
| AutarkicLecture · - | — | spawn2 an\_autarkic\_umbrage\_shade · 160167, 0, 0, -164, -760, 4, 96 |
| AutarkicLecture · - | — | spawn2 an\_autarkic\_umbrage\_shade · 160167, 0, 0, -30, -901, 4, 224 |
| AutarkicLecture · - | — | depop 160165 |
| AutarkicHeartbeat · 66 | e.timer == "start" | stop\_timer "start" |
| AutarkicSpawn · - | — | set\_timer "start", 1000 |
| AutarkicSpawn · - | — | set\_timer "Autarkic\_hb", 7000 |
| TheurgusSpawn · - | — | set\_timer "depop", 900000 |
| TheurgusTimer · 85 | e.timer == "depop" | stop\_timer "depop" • depop 160142 • depop 160160 • depop |
| TheurgusTimer · 90>92 | e.timer == "starting" → Incanter.valid | [L93 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L93) chanting, language, arcane, begins |
| TheurgusTimer · 90>96 | e.timer == "starting" → Praecantor.valid | [L97 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L97) chanting, language, arcane, begins |
| TheurgusTimer · 90>100 | e.timer == "starting" → Theurgus.valid | [L101 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L101) chanting, language, arcane, begins |
| TheurgusTimer · 90 | e.timer == "starting" | unique\_spawn Autarkic\_Lord\_Sfarosh · 160165, 0, 0, -97, -822, 11, 0 • stop\_timer "starting" |
| Autarkic2Spawn · - | — | set\_timer "depop", 740000 |
| Autarkic2Timer · 113 | e.timer == "depop" | depop |
| umbrageSpawn · - | — | set\_timer "depop", 740000 |
| umbrageTimer · 133 | e.timer == "depop" | depop |
| TheurgusTrade · 151 | Shade Summoning Figurine #7779 | [L152 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/encounters/vampyre.lua#L152) Perfect, Magistrate, Phenic, questioning, perception, transpires, completed, enchanted • Faction Magus Conlegium #1504 5 • Faction Katta Castellum Citizens #1502 1 • Faction Validus Custodus #1503 1 • Faction Seru #1483 -1 • Faction Hand of Seru #1484 -1 • Faction Eye of Seru #1485 -1 • Faction Hand Legionnaries #1541 -1 • QuestReward Enchanted Record of Events #7361 · XP 0 · coin 0c 0s 0g 0p • set\_timer "starting", 10000 |
| event\_encounter\_load · - | — | register\_npc\_event "vampyre" Event.timer 160133 TheurgusTimer |
| event\_encounter\_load · - | — | register\_npc\_event "vampyre" Event.spawn 160133 TheurgusSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vampyre" Event.trade 160133 TheurgusTrade |
| event\_encounter\_load · - | — | register\_npc\_event "vampyre" Event.timer 160165 AutarkicHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "vampyre" Event.spawn 160165 AutarkicSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vampyre" Event.spawn 160166 Autarkic2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "vampyre" Event.timer 160166 Autarkic2Timer |
| event\_encounter\_load · - | — | register\_npc\_event "vampyre" Event.combat 160166 Autarkic2Combat |
| event\_encounter\_load · - | — | register\_npc\_event "vampyre" Event.spawn 160167 umbrageSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "vampyre" Event.timer 160167 umbrageTimer |
| event\_encounter\_load · - | — | register\_npc\_event "vampyre" Event.combat 160167 umbrageCombat |

## T02204

**Vanessa Rutledge** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Vanessa_Rutledge.lua)

NPC candidates 160258

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Vanessa_Rutledge.lua#L3) Nectar, Unity, Tavern, Katta, Castellum, establishment, selection, imported, pleasant, company · directions, greeting |

## T02205

**Yaeorat** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yaeorat.lua)

NPC candidates 160212

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yaeorat.lua#L5) stranger, visitors, workshop, receive, brings · greeting, question |
| event\_trade · 12 | Gemmed Sword Hilt #4762 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yaeorat.lua#L13) Gemmed, Daloran, Being, Alas, destructive, eminating, prevented, attached, positive · request • QuestReward Gem Encrusted Sword Hilt #4763 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02206

**Yavik Teralin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yavik_Teralin.lua)

NPC candidates 160226

**Inputs** · hail / tale or two / acrylia caverns / discovered / black acrylia / method for crafting / necessary supplies / ingredients

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "tree", 1800000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yavik_Teralin.lua#L7) \[tale or two\] · Pull, Luclin, Arbogast, Miller, They're, staying, suggest, dragon, finest, friend · greeting, standing |
| event\_say · 8 | e.message:findi("tale or two") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yavik_Teralin.lua#L9) \[Acrylia Caverns\] · Validus, Custodus, Acrylia, Caverns, interesting, facinating, however, serving, stories |
| event\_say · 10 | e.message:findi("acrylia caverns") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yavik_Teralin.lua#L11) \[discovered\] · Acrylia, Caverns, Grimlings, Tenebrous, Mountains, Validus, Custodus, discovered, indication, different, dirtballs, elsewhere · directions |
| event\_say · 12 | e.message:findi("discovered") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yavik_Teralin.lua#L13) \[black acrylia\] · exchanged, grimlings, darkness, distance, grimling |
| event\_say · 14 | e.message:findi("black acrylia") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yavik_Teralin.lua#L15) \[method for crafting\] · Seems, knowledgeable, grimlings, crafting, distance, observed |
| event\_say · 16 | e.message:findi("method for crafting") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yavik_Teralin.lua#L17) \[necessary supplies\] · Katta, Castellum, Validus, Custodus, Magus, Conlegium, observations, successfully, difficulty, explained, extensive |
| event\_say · 18 | e.message:findi("necessary supplies") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yavik_Teralin.lua#L19) \[ingredients\] · Black, Acrylia, Temper, observations, appropriate, ingredients, discovered, grimlings |
| event\_say · 20 | e.message:findi("ingredients") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yavik_Teralin.lua#L21) Essence, Darkness, Akheva, Blood, Distilled, Mana, Inquisition, devastation, attempted, described, equipping, grimlings · directions, warning, conflict |
| event\_timer · 26 | e.timer == "tree" | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yavik_Teralin.lua#L27) Most, appreciate, communed, people, really, means · gratitude, question • set\_timer "Danika", 150000 |
| event\_timer · 29 | e.timer == "Danika" | stop\_timer "Danika" |
| event\_timer · 29>31 | e.timer == "Danika" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(160225) | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yavik_Teralin.lua#L32) Yavik, easy |

## T02207

**Yolanda Honeyjar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yolanda_Honeyjar.lua)

NPC candidates 160241

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yolanda_Honeyjar.lua#L3) excellent, becoming, pastries, supplies, nothing |

## T02208

**You hear** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/You_hear.lua)

NPC candidates 160113

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/You_hear.lua#L9) digging, left |
| event\_enter · - | — | depop\_with\_timer |

## T02209

**You kick** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/You_kick.lua)

NPC candidates 160452

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/You_kick.lua#L9) flowers, wilted |
| event\_enter · - | — | depop\_with\_timer |

## T02210

**You step** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/You_step.lua)

NPC candidates 160003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/You_step.lua#L9) springs, fresh, grave, life, soil |
| event\_enter · - | — | spawn2 eq.ChooseRandom(160006,160007,160095,160096), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · - | — | depop\_with\_timer |

## T02211

**Your foot** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Your_foot.lua)

NPC candidates 160098

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Your_foot.lua#L9) weathered, surface, grave, sinks, soft |
| event\_enter · - | — | depop\_with\_timer |

## T02212

**Yurddle the Caretaker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua)

NPC candidates 160132

**Inputs** · hail / restless dead / friendly spirits / gargoyle warders / change / grave robbers / list of belongings

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L3) \[restless dead / grave robbers\] · Seems, disrespectful, mausoleum, restless, stranger, visitors · greeting |
| event\_say · 4 | e.message:findi("restless dead") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L5) \[friendly spirits\] · That's, Most, troublesome, mausoleum, friendly, vampyres, lurking |
| event\_say · 6 | e.message:findi("friendly spirits") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L7) \[gargoyle warders\] · Every, Norrath, Seems, Loyalists, Luclin, Katta, Castellum, Yet, Tsaph, condition, mausoleum, teachings, gargoyle, original · conflict |
| event\_say · 8 | e.message:findi("gargoyle warders") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L9) \[change\] · Katta, Castellum, Gundle, Chislebeard, construction, fascinating, impressive, gargoyles, mausoleum |
| event\_say · 10 | e.message:findi("change") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L11) Validus, Custodus, Legionnaires, presumption, attempted, developed, gargoyles, mausoleum · standing |
| event\_say · 12 | e.message:findi("grave robbers") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L13) \[lists of belongings\] · Katta, Castellum, Shadow, Haven, Vampyres, Inquisition, disrespectful, unfortunate, belongings, traitorous, ancestors |
| event\_say · 14 | e.message:findi("list of belongings") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L15) Luclin, separately, mausoleum, merchants, necessary, returning · request, directions • QuestReward List of Stolen Items #18353 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 23 | Aeridia Family Signet Ring #10670 + Tarnished Copper Runed Wand #10673 + Faded Silver Embroidered Robe #10672 + Sealed Golden Scroll Tube #10671 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L24) Aeridia, Family, Signet, Ring, Sealed, Golden, Scroll, Tube, Faded, Silver, Embroidered, Robe, Tarnished, Copper · trade • [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L25) Holin, Aeridia, ghost · request • unique\_spawn Holin\_Aeridia · 160168, 0, 0, -1702, -633, 11, 2 • Faction Katta Castellum Citizens #1502 2 • Faction Validus Custodus #1503 1 • Faction Magus Conlegium #1504 1 • Faction Citizens of Seru #1499 -1 • Faction Seru #1483 -1 • Faction Shoulders of Seru #1487 -1 • QuestReward Holin Aeridia's Belongings #10682 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Ancient Ornate Combine Dagger #10674 + Talikar Family Signet Ring #10675 + Faded Portrait of a Lady #10676 + Antique Platinum Medal #10677 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L35) Ancient, Ornate, Combine, Dagger, Talikar, Family, Signet, Ring, Faded, Portrait, Lady, Antique, Platinum, Medal · trade • [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L36) Raien, Talikar, crate, ghost · request • unique\_spawn Raien\_Talikar · 160169, 0, 0, -1730, -568, 11, 100 • Faction Katta Castellum Citizens #1502 2 • Faction Validus Custodus #1503 1 • Faction Magus Conlegium #1504 1 • Faction Citizens of Seru #1499 -1 • Faction Seru #1483 -1 • Faction Shoulders of Seru #1487 -1 • QuestReward Raien Talikars Belongings #10683 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 45 | Gold Embroidered Kilt #10678 + Silver Embroidered Tabard #10679 + Ancient Ceremonial Warhammer #10680 + Old Sealed Medicine Pouch #10681 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L46) Gold, Embroidered, Kilt, Silver, Tabard, Ancient, Ceremonial, Varhammer, Old, Sealed, Medicine, Pouch, Shoeon, Malicus · trade • [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Yurddle_the_Caretaker.lua#L47) Shoeon, Malicus, crate, ghost · request • unique\_spawn Shoeon\_Malicus · 160170, 0, 0, -1667, -559, 11, 130 • Faction Katta Castellum Citizens #1502 2 • Faction Validus Custodus #1503 1 • Faction Magus Conlegium #1504 1 • Faction Citizens of Seru #1499 -1 • Faction Seru #1483 -1 • Faction Shoulders of Seru #1487 -1 • QuestReward Shoeon Malicus' Belongings #10684 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02213

**Zyleea Geerlok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Zyleea_Geerlok.lua)

NPC candidates 160175

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/katta/Zyleea_Geerlok.lua#L3) Blaylok, selection, husband, looking, provide, wares · directions, greeting |

