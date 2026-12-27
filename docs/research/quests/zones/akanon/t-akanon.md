# Ak'Anon · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a clockwork merchant](#t00131) · [a clockwork merchant](#t00133) · [a clockwork receptionist](#t00213) · [a mechanic](#t00214) · [Baxok Curhunter](#t00134) · [Cleaner X](#t00135) · [Clockwork IIZ](#t00136) · [Clockwork IVB](#t00137) · [Clockwork IZ](#t00138) · [Clockwork MM](#t00139) · [Clockwork MX](#t00140) · [clockwork scrubber](#t00128) · [clockwork scrubber](#t00130) · [clockwork scrubber](#t00132) · [Clockwork SmithXIII](#t00141) · [clockwork sweeper](#t00129) · [Clockwork VIIX](#t00142) · [Clockwork XIB](#t00143) · [Clockwork XIIB](#t00144) · [Clockwork XIIC](#t00145) · [Clockwork XIIIB](#t00146) · [Clockwork XIXA](#t00147) · [Clockwork XVA](#t00148) · [Clockwork XVIB](#t00149) · [Clockwork XVIIA](#t00150) · [Clockwork XVIIB](#t00151) · [Clockwork XVIIC](#t00152) · [Clockwork XVIIIB](#t00153) · [Clockwork XXA](#t00154) · [Clockwork XXB](#t00155) · [Clockwork XXIA](#t00156) · [Clockwork XXIB](#t00157) · [Clockwork XXIIB](#t00158) · [Clockwork XXIIIA](#t00159) · [Clockwork XXIXB](#t00160) · [Clockwork XXVA](#t00161) · [Clockwork XXVIC](#t00162) · [Clockwork XXVIIB](#t00163) · [Clockwork XXVIIC](#t00164) · [Clockwork XXVIIIB](#t00165) · [Derthix Gibblix](#t00166) · [Drekon Vebnebber](#t00167) · [Drigaz Grumblegrowl](#t00168) · [Duster V](#t00169) · [Duster X](#t00170) · [Eonis Mournunder](#t00171) · [Evah Xokez](#t00172) · [Garret Zethkog](#t00173) · [Glerbella Gibblix](#t00174) · [Guide I](#t00175) · [Guide II](#t00176) · [Guide III](#t00177) · [Guide IV](#t00178) · [Guide V](#t00179) · [Guide VI](#t00180) · [Iony Gredlong](#t00181) · [Jarah Reskan](#t00182) · [Juline Urncaller](#t00183) · [Kaxon Frennor](#t00184) · [Kimble Nogflop](#t00185) · [Larkon Theardor](#t00186) · [Lewis Reldnok](#t00187) · [Lobal Postugger](#t00188) · [Lyra Lyrestringer](#t00189) · [Manik Compolten](#t00190) · [Mimtia Zethkog](#t00191) · [Narron Jenork](#t00192) · [Naygog Mitope](#t00193) · [Rebbie Romblerum](#t00194) · [Rilgor Plegnog](#t00195) · [Rylin Coil](#t00196) · [Sanfyrd Featherhead](#t00197) · [Scrubber IV](#t00198) · [Silox Azrix](#t00199) · [Soulbinder Toglonoit](#t00200) · [Tergon Brenclog](#t00201) · [Tilkzog Mournunder](#t00202) · [Tobon Starpyre](#t00203) · [Vaenor Husga](#t00204) · [Velena Corgtec](#t00205) · [Welno Tanboots](#t00206) · [Welno Tanlonikan](#t00207) · [Windlebeck Tobokog](#t00208) · [Wuggan Azusphere](#t00209) · [Xalirilan Zarinokosalio](#t00210) · [Zapho the Ancient](#t00211) · [Zenrel Ottonoggin](#t00212)

## T00131

**a clockwork merchant** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55327.lua)

NPC candidates 55327

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "requested", 1800000 |
| event\_timer · 6 | e.timer == "requested" and not NPC:IsEngaged() | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55327.lua#L7) Mistress, requested, part • set\_timer "mistress", 4000 |
| event\_timer · 9 | e.timer == "mistress" | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55327.lua#L10) Mistress • stop\_timer e.timer |

## T00133

**a clockwork merchant** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55389.lua)

NPC candidates 55389

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "checking", 1600000 |
| event\_timer · 6 | e.timer == "checking" and not NPC:IsEngaged() | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55389.lua#L7) Checking, Master • set\_timer "sorry", 8000 |
| event\_timer · 9 | e.timer == "sorry" | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55389.lua#L10) Sorry, Master, monoplanar, motivating, reciprocal, perpetual, circular • stop\_timer e.timer • set\_timer "wish", 3000 |
| event\_timer · 13 | e.timer == "wish" | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55389.lua#L14) Master, wish • stop\_timer e.timer |

## T00213

**a clockwork receptionist** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_clockwork_receptionist.lua)

NPC candidates 55087

**Inputs** · where is king akanon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("where is king akanon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_clockwork_receptionist.lua#L5) Brell, King, Horatio, Anon, Palace, constructed, underground, highness, ak'anon, knowing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00214

**a mechanic** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua)

NPC candidates 55218, 55361

**Inputs** · clockwork / necromancer guild \| shadowknight guild / oven / wizard guild \| enchanter guild \| magician guild / armor / forge / gemchopper / food / inn \| rest \| sleep / weapon / monk guild \| bard guild \| shaman guild \| druid guild \| ranger guild / dark reflection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("clockwork") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L3) Anon, Eldritch, Collective, clockworks, formidable, opponents, automata, ak'anon |
| event\_say · 4 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L5) Hold, Meldrath, Mad, King, Anon, forbidden, follower, ak'anon, ponder, things |
| event\_say · 6 | e.message:findi("oven") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L7) Anon, clockworks, possibly, ak'anon, created, within |
| event\_say · 8 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L9) Library, Mechanimagica, central, circles, studied, cavern, within |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L11) Forge, Defiance, Anon, Zoo, ak'anon, finest, forged, armor, near |
| event\_say · 12 | e.message:findi("forge") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L13) Forge, Defiance, referring, believe, public, wrong, near |
| event\_say · 14 | e.message:findi("gemchopper") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L15) Gemchopper, Hall, Gemchoppers, Watchmen, warriors, recruit, among, ranks · directions |
| event\_say · 16 | e.message:findi("food") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L17) Works, adventuring, clockwork, merchants, rations, hungry · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") or e.message:findi("sleep") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L19) Rest, Venture, Anon's, Zoo, Within, ak'anon's, structure, city's, seek · directions |
| event\_say · 20 | e.message:findi("weapon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L21) Weapons, Tools, Battle, Anon, Zoo, Gemchopper, Hall, ak'anon, warrior, forged, guild, near · directions |
| event\_say · 22 | e.message:findi("monk guild") or e.message:findi("bard guild") or e.message:findi("shaman guild") or e.message:findi("druid guild") or e.message:findi("ranger guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L23) Anon, ak'anon, within, guild |
| event\_say · 24 | e.message:findi("dark reflection") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/a_mechanic.lua#L25) Dark, Reflection, Meldrath's, Unlike, Asylum, Anon, necromancers, intelligent, followers, warriors, ak'anon |

## T00134

**Baxok Curhunter** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua)

NPC candidates 55136

**Inputs** · hail / new recruit / an outsider / serve the crown / meldrath / asylum

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua#L5) \[new recruit / an outsider\] · Anon, Gemchopper, technology, becoming, outsider, warriors, ak'anon · directions, greeting, question · variable |
| event\_say · 6>7 | e.message:findi("new recruit") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua#L8) \[serve the Crown\] · Maybe, Watchman, Until, Crown, acquaintance, appeared, someday, streak, yellow · question · variable |
| event\_say · 6>9 | e.message:findi("new recruit") → player:GetFaction(NPC) == 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua#L10) Gemchoppers, Search, Captain, Compolten, allegiance, blackboxes, clockworks, greater, loyalty |
| event\_say · 6>11 | e.message:findi("new recruit") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua#L12) Gemchoppers, Leave, actions, proven, enemy, lucky, stand · standing |
| event\_say · 14 | e.message:findi("an outsider") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua#L15) guessed, part |
| event\_say · 16>17 | e.message:findi("serve the crown") → player.Level \<=5 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua#L18) Leave, inexperienced, business, someone, worldly · standing |
| event\_say · 16>19 | e.message:findi("serve the crown") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua#L20) Lesser, Faydarks, Destroy, clockworks, clockwork, fabulous, careful, little · request, hunt, directions, warning |
| event\_say · 22 | e.message:findi("meldrath") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua#L23) \[Asylum of the Mad\] · Meldrath, Eldritch, Collective, Asylum, Mad, obtained, formula, working, called, member |
| event\_say · 24 | e.message:findi("asylum") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua#L25) Asylum, Mad, Meldrath, Under, Steamfont, Mountains, clockworks, mechanical, direction, recently, destroy · hunt |
| event\_trade · 31 | Recruitment Summons #18770 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua#L32) Baxok, Gemchopper, Hall, King, Anon, guildmaster, expected, guidance, trainers, ak'anon · greeting • Faction Gem Choppers #255 100 • Faction Merchants of Ak\`Anon #288 25 • Faction King Ak\`Anon #333 25 • Faction Dark Reflection #238 -25 • Faction Clan Grikbar #1604 -5 • QuestReward Torn and Ripped Tunic\* #13520 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Blackbox XIVD #13344 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Baxok_Curhunter.lua#L40) Serve, Anon, appreciation, clockwork, destroyed, ak'anon, believe · gratitude • Faction Gem Choppers #255 20 • Faction Merchants of Ak\`Anon #288 5 • Faction King Ak\`Anon #333 5 • Faction Dark Reflection #238 -5 • Faction Clan Grikbar #1604 -1 • QuestReward pool Round Shield #9002 \| Cloth Cap #1001 \| Cloth Veil #1002 \| Cloth Choker #1003 \| Cloth Shirt #1004 \| Cloth Shawl #1005 \| Cloth Cape #1006 \| Cloth Cord #1007 \| Cloth Sleeves #1008 \| Cloth Wristband #1009 \| Cloth Gloves #1010 \| Cloth Gloves #1010 \| Cloth Pants #1011 · XP 5000 · coin math.random(0,5)c math.random(0,5)s |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00135

**Cleaner X** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Cleaner_X.lua)

NPC candidates 55161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 8 | e.timer == "pick\_up" | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Cleaner_X.lua#L10) revealing, extends, clicks, ground, slides |
| event\_waypoint\_arrive · 16 | e.wp == 30 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Cleaner_X.lua#L17) Click, Dust |
| event\_waypoint\_arrive · 18 | e.wp == 42 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Cleaner_X.lua#L19) Click, Dust |

## T00136

**Clockwork IIZ** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_IIZ.lua)

NPC candidates 55086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "disturb", 3100000 |
| event\_timer · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_IIZ.lua#L6) animals, disturb |

## T00137

**Clockwork IVB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_IVB.lua)

NPC candidates 55197

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00138

**Clockwork IZ** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_IZ.lua)

NPC candidates 55216

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "poke", 4200000 |
| event\_timer · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_IZ.lua#L6) animals, enchant, shoot, poke |

## T00139

**Clockwork MM** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_MM.lua)

NPC candidates 55392

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 70000 |
| event\_timer · - | — | depop |

## T00140

**Clockwork MX** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_MX.lua)

NPC candidates 55057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00128

**clockwork scrubber** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/%23clockwork_scrubber.lua)

NPC candidates 55010

**Inputs** · 628

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/%23clockwork_scrubber.lua#L8) revealing, extends, clicks, ground, slides |
| event\_say · 14 | e.message:findi("628") | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/%23clockwork_scrubber.lua#L15) 628, click, wizz |
| event\_trade · 21 | Scrubber Key #12164 | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/%23clockwork_scrubber.lua#L22) 628, click, wizz • Faction Clockwork Gnome (Race) #695 -5 • QuestReward pool Gnome Take #12162 \| Gnome Take #12167 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00130

**clockwork scrubber** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55035.lua)

NPC candidates 55035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55035.lua#L8) revealing, extends, clicks, ground, slides |

## T00132

**clockwork scrubber** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55349.lua)

NPC candidates 55349

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55349.lua#L8) revealing, extends, clicks, ground, slides |

## T00141

**Clockwork SmithXIII** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_SmithXIII.lua)

NPC candidates 55021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Rough Dark Reflection Staff #10999 + Harpies Eye #11039 + Pristine Ebon Drakeling Scales #10975 | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_SmithXIII.lua#L4) Click, drakeling, delicate, fashions, fastens, fixture • QuestReward Staff of Dark Reflections #11081 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 6 | Coyote Pelt #10703 + Sharp Dark Reflection Axe #11082 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_SmithXIII.lua#L7) Click, delicate, fashions, carves, coyote, blade • QuestReward Plague Warrior Battle Axe #11077 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 9 | Giant Rat Pelt #13054 + Sharp Dark Reflection Stiletto #11084 | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_SmithXIII.lua#L10) Click, delicate, fashions, stiletto, carves, blade • QuestReward Plague Rust Stiletto #11079 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00129

**clockwork sweeper** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55009.lua)

NPC candidates 55009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/55009.lua#L8) revealing, extends, clicks, ground, slides |

## T00142

**Clockwork VIIX** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_VIIX.lua)

NPC candidates 55017

**Inputs** · are you mizzle / required component / spoon / one key / lost scroll / book of charm and sacrifice / sack

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("are you mizzle") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_VIIX.lua#L5) Mizzle, clarity, given, true · greeting, question |
| event\_say · 6 | e.message:findi("required component") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_VIIX.lua#L7) Charm, Sacrifice, reward, scroll, spoon, book, lost · request, directions, gratitude |
| event\_say · 8 | e.message:findi("spoon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_VIIX.lua#L9) Its, crafting, magical, finish, ritual, giant |
| event\_say · 10 | e.message:findi("one key") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_VIIX.lua#L11) travelling, companion, traveling, crevices, dropped |
| event\_say · 12 | e.message:findi("lost scroll") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_VIIX.lua#L13) Elves, Outpost, Firiona, incantation, protector, contains, magical, during |
| event\_say · 14 | e.message:findi("book of charm and sacrifice") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_VIIX.lua#L15) supplies, getting, haven't, reading, break |
| event\_say · 16 | e.message:findi("sack") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_VIIX.lua#L17) Jeb, provide, spoken, item, show |
| event\_trade · 23 | Jeb's Seal #10604 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_VIIX.lua#L24) components, required, ready · question • QuestReward Jeb's Seal #10604 + An Enchanters Sack #17861 |
| event\_trade · 26 | A Sack For Mizzle #10636 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_VIIX.lua#L27) excellent, required, master, third, done · request, directions • Faction Truespirit #404 100 • QuestReward 2nd Piece of Staff #10611 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00143

**Clockwork XIB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XIB.lua)

NPC candidates 55067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00144

**Clockwork XIIB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XIIB.lua)

NPC candidates 55206

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00145

**Clockwork XIIC** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XIIC.lua)

NPC candidates 55196

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 7 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |
| event\_trade · 15 | Shiny Card #13844 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XIIC.lua#L16) Tick, Pop, Access, granted • Faction King Ak\`Anon #333 1 • Faction Eldritch Collective #245 1 • Faction Gem Choppers #255 1 • Faction Dark Reflection #238 -1 • Faction Meldrath #287 -1 • QuestReward Blackbox XIIC #13212 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00146

**Clockwork XIIIB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XIIIB.lua)

NPC candidates 55043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00147

**Clockwork XIXA** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XIXA.lua)

NPC candidates 55172

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00148

**Clockwork XVA** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XVA.lua)

NPC candidates 55205

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00149

**Clockwork XVIB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XVIB.lua)

NPC candidates 55203

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00150

**Clockwork XVIIA** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XVIIA.lua)

NPC candidates 55039

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00151

**Clockwork XVIIB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XVIIB.lua)

NPC candidates 55204

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00152

**Clockwork XVIIC** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XVIIC.lua)

NPC candidates 55222

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 7 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |
| event\_trade · 16 | Shiny Card #13844 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XVIIC.lua#L17) Tick, Pop, Access, granted • Faction King Ak\`Anon #333 1 • Faction Eldritch Collective #245 1 • Faction Gem Choppers #255 1 • Faction Dark Reflection #238 -1 • Faction Meldrath #287 -1 • QuestReward Blackbox XVIIC #13213 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00153

**Clockwork XVIIIB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XVIIIB.lua)

NPC candidates 55046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00154

**Clockwork XXA** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXA.lua)

NPC candidates 55191

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00155

**Clockwork XXB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXB.lua)

NPC candidates 55199

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00156

**Clockwork XXIA** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXIA.lua)

NPC candidates 55202

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00157

**Clockwork XXIB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXIB.lua)

NPC candidates 55055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00158

**Clockwork XXIIB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXIIB.lua)

NPC candidates 55186

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00159

**Clockwork XXIIIA** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXIIIA.lua)

NPC candidates 55190

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00160

**Clockwork XXIXB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXIXB.lua)

NPC candidates 55195

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00161

**Clockwork XXVA** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXVA.lua)

NPC candidates 55200

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00162

**Clockwork XXVIC** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXVIC.lua)

NPC candidates 55201

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |
| event\_trade · 14 | Shiny Card #13844 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXVIC.lua#L15) Tick, Pop, Access, granted • Faction King Ak\`Anon #333 1 • Faction Eldritch Collective #245 1 • Faction Gem Choppers #255 1 • Faction Dark Reflection #238 -1 • Faction Meldrath #287 -1 • QuestReward Blackbox XXVIC #13211 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00163

**Clockwork XXVIIB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXVIIB.lua)

NPC candidates 55193

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00164

**Clockwork XXVIIC** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXVIIC.lua)

NPC candidates 55185

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |
| event\_trade · 14 | Shiny Card #13844 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXVIIC.lua#L15) Tick, Pop, Access, granted • Faction King Ak\`Anon #333 1 • Faction Eldritch Collective #245 1 • Faction Gem Choppers #255 1 • Faction Dark Reflection #238 -1 • Faction Meldrath #287 -1 • QuestReward Blackbox XXVIIC #13214 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00165

**Clockwork XXVIIIB** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Clockwork_XXVIIIB.lua)

NPC candidates 55194

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Clockwork\_MM · 55392, 0, 0, NPC.X+1, NPC.Y+1, NPC.Z, NPC.Heading |

## T00166

**Derthix Gibblix** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Derthix_Gibblix.lua)

NPC candidates 55020

**Inputs** · hail / serve as a cleric / next task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Derthix_Gibblix.lua#L5) \[serve as a cleric\] · Bertoxxulous, Plague, Bringer, Dark, Reflection, deterioration, destruction, importance, recognize, creation · greeting, conflict · variable |
| event\_say · 6 | e.message:findi("serve as a cleric") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Derthix_Gibblix.lua#L7) \[next task\] · Bertoxxulous, Dark, Reflection, Plague, Bringer, Glerbella, Gibblix, construction, maintained, protecting, protectors, destroyed · request • SummonCursorItem Parchment to Glerbella #10989 |
| event\_say · 9 | e.message:findi("next task") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Derthix_Gibblix.lua#L10) Bertoxxulous, Akanon, Eldrich, Collective, Deep, Muses, Mines, Malfunction, Dark, Reflection, Steamfont, Mountains, Cleric, Vyntok · request, hunt, directions |
| event\_trade · 16 | Vyntok's Mace #10993 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Derthix_Gibblix.lua#L17) Vyntok, Bertoxxulous, merciful, returned, suppose, thought, almost · gratitude • QuestReward Plague Raiser Mace #11080 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00167

**Drekon Vebnebber** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drekon_Vebnebber.lua)

NPC candidates 55116

**Inputs** · hail / red 5 / blackbox / manik compolten / meldrath / asylum

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drekon_Vebnebber.lua#L3) Gemchopper, Thrilling, merchant-slash-file, acquaintance, paperwork, in-house, handle · greeting, question · variable |
| event\_say · 4 | e.message:findi("red 5") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drekon_Vebnebber.lua#L5) Red, 5, Manik, Compolten, clockwork, scrapyard, blackbox, together, careful · hunt, warning |
| event\_say · 6 | e.message:findi("blackbox") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drekon_Vebnebber.lua#L7) \[Manik Compolten\] · Manik, Compolten, clockwork, blackbox, matters, intact |
| event\_say · 8>9 | e.message:findi("manik compolten") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drekon_Vebnebber.lua#L10) Manik, Speak, responsibility, clockworks, somewhere, trainer, within |
| event\_say · 8>11 | e.message:findi("manik compolten") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drekon_Vebnebber.lua#L12) Gemchoppers, Leave, actions, proven, enemy, lucky, stand · standing |
| event\_say · 14 | e.message:findi("meldrath") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drekon_Vebnebber.lua#L15) \[Asylum of the Mad\] · Meldrath, Eldritch, Collective, Asylum, Mad, obtained, formula, working, called, member |
| event\_say · 16 | e.message:findi("asylum") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drekon_Vebnebber.lua#L17) Asylum, Mad, Meldrath, Under, Steamfont, Mountains, clockworks, mechanical, direction, recently, destroy · hunt |
| event\_trade · 24 | A Daily Log #18837 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drekon_Vebnebber.lua#L25) \[Red 5\] · Something, Red, 5, indicates, scrapyard, business, happened, believe · gratitude • Faction Gem Choppers #255 5 • Faction Merchants of Ak\`Anon #288 1 • Faction King Ak\`Anon #333 1 • Faction Dark Reflection #238 -1 • Faction Clan Grikbar #1604 -1 |
| event\_trade · 34 | A Daily Log #18838 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drekon_Vebnebber.lua#L35) Anon, Sanfyrd, Montop, scrapyard, anywhere, obsolete, operator, ak'anon · hunt, directions • unique\_spawn Duster\_X · 55001, 39, 0, -300, 1504, -120, 0 • Faction Gem Choppers #255 5 • Faction Merchants of Ak\`Anon #288 1 • Faction King Ak\`Anon #333 1 • Faction Dark Reflection #238 -1 • Faction Clan Grikbar #1604 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00168

**Drigaz Grumblegrowl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drigaz_Grumblegrowl.lua)

NPC candidates 55157

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drigaz_Grumblegrowl.lua#L5) Grrreetings, Grraw, appearance, gnomish, roasted, spirits, meaner · question · variable |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drigaz_Grumblegrowl.lua#L11) Glyssa, necklace, assist, cold, iron, note |
| event\_trade · 13 | Sealed Parchment #1779 + Odd Cold Iron Necklace #14585 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Drigaz_Grumblegrowl.lua#L14) Deep, Muses, Brell, Serilis, Rolfron, Zek, Abandonment, Despair, Hopelessness, Recover, Temple, translation, represents, sorrowful · request, conflict • Faction Deepmuses #240 5 • Faction Merchants of Ak\`Anon #288 1 • Faction Gem Choppers #255 1 • Faction Dark Reflection #238 -1 • QuestReward Hieroglyph Translations #1780 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00169

**Duster V** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Duster_V.lua)

NPC candidates 55163

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 8 | e.timer == "pick\_up" | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Duster_V.lua#L10) revealing, extends, clicks, ground, slides |
| event\_waypoint\_arrive · 16 | e.wp == 30 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Duster_V.lua#L17) Click, Dust |
| event\_waypoint\_arrive · 18 | e.wp == 42 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Duster_V.lua#L19) Click, Dust |

## T00170

**Duster X** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Duster_X.lua)

NPC candidates 55001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 8 | e.timer == "pick\_up" | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Duster_X.lua#L10) revealing, extends, clicks, ground, slides |
| event\_waypoint\_arrive · 16 | e.wp == 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Duster_X.lua#L17) Click, Dust |
| event\_waypoint\_arrive · 19 | e.wp == 12 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Duster_X.lua#L20) Click, Dust |
| event\_waypoint\_arrive · 21 | e.wp == 24 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Duster_X.lua#L22) Click, Dust |

## T00171

**Eonis Mournunder** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Eonis_Mournunder.lua)

NPC candidates 55126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Stained Letter #18771 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Eonis_Mournunder.lua#L4) Hmmm, carries, turning, price, train, dark · trade • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • QuestReward Dark Gold Felt Robe\* #13524 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00172

**Evah Xokez** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua)

NPC candidates 55124

**Inputs** · hail / pleasing / willing.\* learn / components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5>6 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L7) \[these tunnels pleasing\] · mechanisms, strongest, corrodes, decaying, pleasing · hunt, directions, question · variable |
| event\_say · 4>5>8 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") → player:GetFaction(NPC) == 5 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L9) dedication, discuss, matters, cause, prove |
| event\_say · 4>5>10 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L11) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 4>13>14 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("pleasing") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L15) \[willing to learn\] · Dark, Reflection, Norrath, perceptions, afflicting, benefactor, creature's, coursing |
| event\_say · 4>13>16 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("pleasing") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L17) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 4>19>20 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("willing.\* learn") → player:GetFactionValue(NPC) \>= 0 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L21) Steamfont, Mountains, fulfillment, containing, infectious, completed, creatures · request • SummonCursorItem Vial of Infectious Disease #10262 |
| event\_say · 4>19>23 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("willing.\* learn") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 4>26>27 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("components") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L28) Instead, counterproductive, components, container, carriers, combined · request |
| event\_say · 4>26>29 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("components") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L30) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 33>34 | otherwise → player:GetFactionValue(NPC) \>= 100 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L35) strongest, warriors, destroy, powers, unseen · hunt · variable |
| event\_say · 33>36 | otherwise → player:GetFaction(NPC) == 5 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L37) dedication, discuss, matters, cause, prove |
| event\_say · 33>38 | otherwise → otherwise | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L39) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 46 | Stained Note #18769 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L47) Join, Bertoxxulous, Abbey, Wear, fulfilling, identity, conceal, shadows, train • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • QuestReward Tin Patched Tunic\* #13518 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 53 | player:GetFactionValue(NPC) \>= 0 and Empty Infectious Vial #10263 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L54) \[components\] · components, awakening, container, airtight, another · request • Faction Dark Reflection #238 50 • Faction Eldritch Collective #245 -5 • Faction Gem Choppers #255 -5 • Faction Deepmuses #240 -5 • QuestReward Airtight Metal Box #17357 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · 60 | player:GetFactionValue(NPC) \>= 0 and Container of Infectious Reagents #10266 | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Evah_Xokez.lua#L61) Dark, Reflection, Initiate, Symbol, Bertoxxulous, appears, expand, vision, grant, truly · directions · variable • Faction Dark Reflection #238 25 • Faction Eldritch Collective #245 -2 • Faction Gem Choppers #255 -2 • Faction Deepmuses #240 -2 • QuestReward Initiate Symbol of Bertoxxulous #1390 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00173

**Garret Zethkog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Garret_Zethkog.lua)

NPC candidates 55145

**Inputs** · hail / heard the calling / defend ourselves / next task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Garret_Zethkog.lua#L5) \[heard the calling\] · Garret, Zethkog, Shadowknight, Dark, Reflection, Long, Qeynos, Bloodsabres, Plague, Lord, Bertoxxulous, Anon, Knight, catacombs · directions, greeting · variable |
| event\_say · 6 | e.message:findi("heard the calling") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Garret_Zethkog.lua#L7) \[defend ourselves\] · Bertoxxulous, Dark, Reflection, Shadowknights, Plague, Bringer, Lord, unquestioningly, importance, understand, champions, destroyed |
| event\_say · 8 | e.message:findi("defend ourselves") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Garret_Zethkog.lua#L9) \[next task\] · Every, Knight, Dark, Reflection, Mimtia, Zethkog, shadowknight, acquiring, outfitted, parchment, instruct · request • SummonCursorItem Parchment to Mimtia #10987 |
| event\_say · 11 | e.message:findi("next task") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Garret_Zethkog.lua#L12) Norrath, Dark, Reflection, Even, Anon, Eldrich, Collective, Deep, Muses, Paladin, Donlix, Bonkle, Steamfont, Mountains · request, directions |
| event\_trade · 18 | Donlix's Short Sword #10991 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Garret_Zethkog.lua#L19) Donlix's, Use, corruption, belongs, sword, done, seep · request • QuestReward Plague Knight Short Sword #11078 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 21 | Gnome Shadowknight Note #18434 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Garret_Zethkog.lua#L22) Dark, Reflection, Bertoxxulous, Plague, Lord, Beware, Brell, Serilis, Anon, followers, ak'anon, members, welcome, desire · request, warning, greeting · variable • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • QuestReward Tin Patched Tunic\* #13518 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00174

**Glerbella Gibblix** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Glerbella_Gibblix.lua)

NPC candidates 55022

**Inputs** · plague raiser helm / plague raiser gauntlets / plague raiser bracer / plague raiser boots / plague raiser vambraces / plague raiser greaves / plague raiser breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("plague raiser helm") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Glerbella_Gibblix.lua#L5) Plague, Raiser, Helm, Water, Flask, Crude, Mold, Bronze, Ruined, Coyote, Pelt, Yellow, Recluse, Eyes • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 7 | e.message:findi("plague raiser gauntlets") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Glerbella_Gibblix.lua#L8) Plague, Raiser, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Bronze, Ruined, Coyote, Pelt, Clockwork, Spider • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 10 | e.message:findi("plague raiser bracer") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Glerbella_Gibblix.lua#L11) Plague, Raiser, Mail, Bracer, Water, Flask, Crude, Mold, Bronze, Ruined, Coyote, Pelt, Clockwork, Spider • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 13 | e.message:findi("plague raiser boots") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Glerbella_Gibblix.lua#L14) Plague, Raiser, Mail, Boots, Water, Flask, Boot, Mold, Crude, Bronze, Ruined, Coyote, Pelts, Clockwork • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 16 | e.message:findi("plague raiser vambraces") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Glerbella_Gibblix.lua#L17) Plague, Raiser, Vambraces, Water, Flask, Crude, Vambrace, Mold, Bronze, Low, Quality, Coyote, Pelt, Clockwork • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 19 | e.message:findi("plague raiser greaves") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Glerbella_Gibblix.lua#L20) Plague, Raiser, Greaves, Water, Flask, Crude, Mold, Bronze, Low, Quality, Coyote, Pelts, Clockwork, Spider • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 22 | e.message:findi("plague raiser breastplate") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Glerbella_Gibblix.lua#L23) Plague, Raiser, Breastplate, Water, Flask, Crude, Mold, Bronze, Coyote, Pelt, Clockwork, Spider, Thorax, Plate • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_trade · 30 | Parchment to Glerbella #10989 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Glerbella_Gibblix.lua#L31) \[plague raiser helm / plague raiser bracer / plague raiser gauntlets / plague raiser boots / plague raiser vambraces / plague raiser greaves / plague raiser breastplate\] · Derthix, Plague, Raiser, Armor, breastplate, assembling, components, according, assembled · greeting · variable • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00175

**Guide I** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua)

NPC candidates 55179

**Inputs** · hail / exit \| entrance / warrior \| gemchopper / cleric / wizard \| magician \| enchanter / king \| palace / zoo / armor \| forge / works / weapon / scrapyard / gatehouse \| repair / wheel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFaction(NPC) \> 7 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L4) Click, Warning, Anon, Further, ak'anon, queries, result, death, state · warning, conflict |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L6) Anon, Bzzz, Click, destinations, destination, automaton, important, ak'anon · greeting |
| event\_say · 8 | e.message:findi("exit") or e.message:findi("entrance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L9) Click, Steamfont, Mountains, accessed, tunnel • move\_to -34, 4, 4, 0, false |
| event\_say · 11 | e.message:findi("warrior") or e.message:findi("gemchopper") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L12) Gemchopper, Hall, Gemchoppers, Anon, Watchmen, headquarters, clockworks, operations, directed, warriors · directions • move\_to -469, 958, -28, 0, false |
| event\_say · 14 | e.message:findi("cleric") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L15) Abbey, Deep, Musing, Brell, Serilis, Fizzlethorpe, Bristlebane, Enjoy, desired, healing, serves, shrine, visit · directions • move\_to -540, 1401, -79, 128, false |
| event\_say · 17 | e.message:findi("wizard") or e.message:findi("magician") or e.message:findi("enchanter") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L18) Library, Mechanimagica, Eldritch, Collective, Collective's, Anon's, Enjoy, practitioners, ak'anon's, designers, machines, positive · directions • move\_to -769, 1212, -24, 172, false |
| event\_say · 20 | e.message:findi("king") or e.message:findi("palace") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L21) Click, Whirr, Anon, Palace, King, Receptionist, structure, pleasant, visitors, ak'anon, forward · directions • move\_to -367, 903, -6, 64, false |
| event\_say · 23 | e.message:findi("zoo") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L24) Click, Grand, Zoo, Anon, Norrath, Inside, City, Code, Section, 3465, creatures, minotaurs, ak'anon, animals · directions • move\_to -844, 1300, -30, 172, false |
| event\_say · 26 | e.message:findi("armor") or e.message:findi("forge") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L27) Forge, Defiance, Within, Norrath, Prices, Spend, reasonable, friendly, welcome, finest, shaped · greeting • move\_to -740, 1240, -26, 172, false |
| event\_say · 29 | e.message:findi("works") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L30) Click, Works, Steamfont, Mountains, Spend, essentials, venturing, supplier, beyond, wisely • move\_to 152, 717, -26, 0, false |
| event\_say · 32 | e.message:findi("weapon") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L33) Click, Tools, Battle, Faydwer, Spend, supplier, weapons, finest, wisely • move\_to -724, 1300, -26, 128, false |
| event\_say · 35 | e.message:findi("scrapyard") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L36) Watch, scrapyard, sometimes, unwanted, discard, located · trade, standing • move\_to -541, 1420, -77, 0, false |
| event\_say · 38 | e.message:findi("gatehouse") or e.message:findi("repair") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L39) Gatehouse, Anon, Enjoy, automatons, ak'anon, defense, repair, serves · directions • move\_to 21, 236, -26, 64, false |
| event\_say · 41 | e.message:findi("wheel") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_I.lua#L42) Wheel, Anon, King, Watch, ninety-eight, designed, employed, provides, ak'anon • move\_to -541, 1420, -77, 0, false |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00176

**Guide II** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua)

NPC candidates 55181

**Inputs** · hail / exit \| entrance / warrior \| gemchopper / cleric / wizard \| magician \| enchanter / king \| palace / zoo / armor \| forge / works / weapon / scrapyard / gatehouse \| repair / wheel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFaction(NPC) \> 7 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L4) Click, Warning, Anon, Further, ak'anon, queries, result, death, state · warning, conflict |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L6) Anon, Bzzz, Click, destinations, destination, automaton, important, ak'anon · greeting |
| event\_say · 8 | e.message:findi("exit") or e.message:findi("entrance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L9) Click, Steamfont, Mountains, accessed, tunnel • move\_to -34, 4, 4, 0, false |
| event\_say · 11 | e.message:findi("warrior") or e.message:findi("gemchopper") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L12) Gemchopper, Hall, Gemchoppers, Anon, Watchmen, headquarters, clockworks, operations, directed, warriors · directions • move\_to -469, 958, -28, 0, false |
| event\_say · 14 | e.message:findi("cleric") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L15) Abbey, Deep, Musing, Brell, Serilis, Fizzlethorpe, Bristlebane, Enjoy, desired, healing, serves, shrine, visit · directions • move\_to -540, 1401, -79, 128, false |
| event\_say · 17 | e.message:findi("wizard") or e.message:findi("magician") or e.message:findi("enchanter") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L18) Library, Mechanimagica, Eldritch, Collective, Collective's, Anon's, Enjoy, practitioners, ak'anon's, designers, machines, positive · directions • move\_to -769, 1212, -24, 172, false |
| event\_say · 20 | e.message:findi("king") or e.message:findi("palace") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L21) Click, Whirr, Anon, Palace, King, Receptionist, structure, pleasant, visitors, ak'anon, forward · directions • move\_to -367, 903, -6, 64, false |
| event\_say · 23 | e.message:findi("zoo") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L24) Click, Grand, Zoo, Anon, Norrath, Inside, City, Code, Section, 3465, creatures, minotaurs, ak'anon, animals · directions • move\_to -844, 1300, -30, 172, false |
| event\_say · 26 | e.message:findi("armor") or e.message:findi("forge") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L27) Forge, Defiance, Within, Norrath, Prices, Spend, reasonable, friendly, welcome, finest, shaped · greeting • move\_to -740, 1240, -26, 172, false |
| event\_say · 29 | e.message:findi("works") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L30) Click, Works, Steamfont, Mountains, Spend, essentials, venturing, supplier, beyond, wisely • move\_to 152, 717, -26, 0, false |
| event\_say · 32 | e.message:findi("weapon") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L33) Click, Tools, Battle, Faydwer, Spend, supplier, weapons, finest, wisely • move\_to -724, 1300, -26, 128, false |
| event\_say · 35 | e.message:findi("scrapyard") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L36) Watch, scrapyard, sometimes, unwanted, discard, located · trade, standing • move\_to -541, 1420, -77, 0, false |
| event\_say · 38 | e.message:findi("gatehouse") or e.message:findi("repair") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L39) Gatehouse, Anon, Enjoy, automatons, ak'anon, defense, repair, serves · directions • move\_to 21, 236, -26, 64, false |
| event\_say · 41 | e.message:findi("wheel") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_II.lua#L42) Wheel, Anon, King, Watch, ninety-eight, designed, employed, provides, ak'anon • move\_to -541, 1420, -77, 0, false |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00177

**Guide III** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua)

NPC candidates 55180

**Inputs** · hail / exit \| entrance / warrior \| gemchopper / cleric / wizard \| magician \| enchanter / king \| palace / zoo / armor \| forge / works / weapon / scrapyard / gatehouse \| repair / wheel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFaction(NPC) \> 7 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L4) Click, Warning, Anon, Further, ak'anon, queries, result, death, state · warning, conflict |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L6) Anon, Bzzz, Click, destinations, destination, automaton, important, ak'anon · greeting |
| event\_say · 8 | e.message:findi("exit") or e.message:findi("entrance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L9) Click, Steamfont, Mountains, accessed, tunnel • move\_to -34, 4, 4, 0, false |
| event\_say · 11 | e.message:findi("warrior") or e.message:findi("gemchopper") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L12) Gemchopper, Hall, Gemchoppers, Anon, Watchmen, headquarters, clockworks, operations, directed, warriors · directions • move\_to -469, 958, -28, 0, false |
| event\_say · 14 | e.message:findi("cleric") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L15) Abbey, Deep, Musing, Brell, Serilis, Fizzlethorpe, Bristlebane, Enjoy, desired, healing, serves, shrine, visit · directions • move\_to -540, 1401, -79, 128, false |
| event\_say · 17 | e.message:findi("wizard") or e.message:findi("magician") or e.message:findi("enchanter") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L18) Library, Mechanimagica, Eldritch, Collective, Collective's, Anon's, Enjoy, practitioners, ak'anon's, designers, machines, positive · directions • move\_to -769, 1212, -24, 172, false |
| event\_say · 20 | e.message:findi("king") or e.message:findi("palace") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L21) Click, Whirr, Anon, Palace, King, Receptionist, structure, pleasant, visitors, ak'anon, forward · directions • move\_to -367, 903, -6, 64, false |
| event\_say · 23 | e.message:findi("zoo") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L24) Click, Grand, Zoo, Anon, Norrath, Inside, City, Code, Section, 3465, creatures, minotaurs, ak'anon, animals · directions • move\_to -844, 1300, -30, 172, false |
| event\_say · 26 | e.message:findi("armor") or e.message:findi("forge") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L27) Forge, Defiance, Within, Norrath, Prices, Spend, reasonable, friendly, welcome, finest, shaped · greeting • move\_to -740, 1240, -26, 172, false |
| event\_say · 29 | e.message:findi("works") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L30) Click, Works, Steamfont, Mountains, Spend, essentials, venturing, supplier, beyond, wisely • move\_to 152, 717, -26, 0, false |
| event\_say · 32 | e.message:findi("weapon") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L33) Click, Tools, Battle, Faydwer, Spend, supplier, weapons, finest, wisely • move\_to -724, 1300, -26, 128, false |
| event\_say · 35 | e.message:findi("scrapyard") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L36) Watch, scrapyard, sometimes, unwanted, discard, located · trade, standing • move\_to -541, 1420, -77, 0, false |
| event\_say · 38 | e.message:findi("gatehouse") or e.message:findi("repair") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L39) Gatehouse, Anon, Enjoy, automatons, ak'anon, defense, repair, serves · directions • move\_to 21, 236, -26, 64, false |
| event\_say · 41 | e.message:findi("wheel") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_III.lua#L42) Wheel, Anon, King, Watch, ninety-eight, designed, employed, provides, ak'anon • move\_to -541, 1420, -77, 0, false |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00178

**Guide IV** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua)

NPC candidates 55177

**Inputs** · hail / exit \| entrance / warrior \| gemchopper / cleric / wizard \| magician \| enchanter / king \| palace / zoo / armor \| forge / works / weapon / scrapyard / gatehouse \| repair / wheel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFaction(NPC) \> 7 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L4) Click, Warning, Anon, Further, ak'anon, queries, result, death, state · warning, conflict |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L6) Anon, Bzzz, Click, destinations, destination, automaton, important, ak'anon · greeting |
| event\_say · 8 | e.message:findi("exit") or e.message:findi("entrance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L9) Click, Steamfont, Mountains, accessed, tunnel • move\_to -34, 4, 4, 0, false |
| event\_say · 11 | e.message:findi("warrior") or e.message:findi("gemchopper") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L12) Gemchopper, Hall, Gemchoppers, Anon, Watchmen, headquarters, clockworks, operations, directed, warriors · directions • move\_to -469, 958, -28, 0, false |
| event\_say · 14 | e.message:findi("cleric") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L15) Abbey, Deep, Musing, Brell, Serilis, Fizzlethorpe, Bristlebane, Enjoy, desired, healing, serves, shrine, visit · directions • move\_to -540, 1401, -79, 128, false |
| event\_say · 17 | e.message:findi("wizard") or e.message:findi("magician") or e.message:findi("enchanter") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L18) Library, Mechanimagica, Eldritch, Collective, Collective's, Anon's, Enjoy, practitioners, ak'anon's, designers, machines, positive · directions • move\_to -769, 1212, -24, 172, false |
| event\_say · 20 | e.message:findi("king") or e.message:findi("palace") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L21) Click, Whirr, Anon, Palace, King, Receptionist, structure, pleasant, visitors, ak'anon, forward · directions • move\_to -367, 903, -6, 64, false |
| event\_say · 23 | e.message:findi("zoo") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L24) Click, Grand, Zoo, Anon, Norrath, Inside, City, Code, Section, 3465, creatures, minotaurs, ak'anon, animals · directions • move\_to -844, 1300, -30, 172, false |
| event\_say · 26 | e.message:findi("armor") or e.message:findi("forge") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L27) Forge, Defiance, Within, Norrath, Prices, Spend, reasonable, friendly, welcome, finest, shaped · greeting • move\_to -740, 1240, -26, 172, false |
| event\_say · 29 | e.message:findi("works") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L30) Click, Works, Steamfont, Mountains, Spend, essentials, venturing, supplier, beyond, wisely • move\_to 152, 717, -26, 0, false |
| event\_say · 32 | e.message:findi("weapon") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L33) Click, Tools, Battle, Faydwer, Spend, supplier, weapons, finest, wisely • move\_to -724, 1300, -26, 128, false |
| event\_say · 35 | e.message:findi("scrapyard") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L36) Watch, scrapyard, sometimes, unwanted, discard, located · trade, standing • move\_to -541, 1420, -77, 0, false |
| event\_say · 38 | e.message:findi("gatehouse") or e.message:findi("repair") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L39) Gatehouse, Anon, Enjoy, automatons, ak'anon, defense, repair, serves · directions • move\_to 21, 236, -26, 64, false |
| event\_say · 41 | e.message:findi("wheel") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_IV.lua#L42) Wheel, Anon, King, Watch, ninety-eight, designed, employed, provides, ak'anon • move\_to -541, 1420, -77, 0, false |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00179

**Guide V** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua)

NPC candidates 55178

**Inputs** · hail / exit \| entrance / warrior \| gemchopper / cleric / wizard \| magician \| enchanter / king \| palace / zoo / armor \| forge / works / weapon / scrapyard / gatehouse \| repair / wheel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFaction(NPC) \> 7 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L4) Click, Warning, Anon, Further, ak'anon, queries, result, death, state · warning, conflict |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L6) Anon, Bzzz, Click, destinations, destination, automaton, important, ak'anon · greeting |
| event\_say · 8 | e.message:findi("exit") or e.message:findi("entrance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L9) Click, Steamfont, Mountains, accessed, tunnel • move\_to -34, 4, 4, 0, false |
| event\_say · 11 | e.message:findi("warrior") or e.message:findi("gemchopper") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L12) Gemchopper, Hall, Gemchoppers, Anon, Watchmen, headquarters, clockworks, operations, directed, warriors · directions • move\_to -469, 958, -28, 0, false |
| event\_say · 14 | e.message:findi("cleric") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L15) Abbey, Deep, Musing, Brell, Serilis, Fizzlethorpe, Bristlebane, Enjoy, desired, healing, serves, shrine, visit · directions • move\_to -540, 1401, -79, 128, false |
| event\_say · 17 | e.message:findi("wizard") or e.message:findi("magician") or e.message:findi("enchanter") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L18) Library, Mechanimagica, Eldritch, Collective, Collective's, Anon's, Enjoy, practitioners, ak'anon's, designers, machines, positive · directions • move\_to -769, 1212, -24, 172, false |
| event\_say · 20 | e.message:findi("king") or e.message:findi("palace") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L21) Click, Whirr, Anon, Palace, King, Receptionist, structure, pleasant, visitors, ak'anon, forward · directions • move\_to -367, 903, -6, 64, false |
| event\_say · 23 | e.message:findi("zoo") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L24) Click, Grand, Zoo, Anon, Norrath, Inside, City, Code, Section, 3465, creatures, minotaurs, ak'anon, animals · directions • move\_to -844, 1300, -30, 172, false |
| event\_say · 26 | e.message:findi("armor") or e.message:findi("forge") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L27) Forge, Defiance, Within, Norrath, Prices, Spend, reasonable, friendly, welcome, finest, shaped · greeting • move\_to -740, 1240, -26, 172, false |
| event\_say · 29 | e.message:findi("works") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L30) Click, Works, Steamfont, Mountains, Spend, essentials, venturing, supplier, beyond, wisely • move\_to 152, 717, -26, 0, false |
| event\_say · 32 | e.message:findi("weapon") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L33) Click, Tools, Battle, Faydwer, Spend, supplier, weapons, finest, wisely • move\_to -724, 1300, -26, 128, false |
| event\_say · 35 | e.message:findi("scrapyard") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L36) Watch, scrapyard, sometimes, unwanted, discard, located · trade, standing • move\_to -541, 1420, -77, 0, false |
| event\_say · 38 | e.message:findi("gatehouse") or e.message:findi("repair") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L39) Gatehouse, Anon, Enjoy, automatons, ak'anon, defense, repair, serves · directions • move\_to 21, 236, -26, 64, false |
| event\_say · 41 | e.message:findi("wheel") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_V.lua#L42) Wheel, Anon, King, Watch, ninety-eight, designed, employed, provides, ak'anon • move\_to -541, 1420, -77, 0, false |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00180

**Guide VI** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua)

NPC candidates 55176

**Inputs** · hail / exit \| entrance / warrior \| gemchopper / cleric / wizard \| magician \| enchanter / king \| palace / zoo / armor \| forge / works / weapon / scrapyard / gatehouse \| repair / wheel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFaction(NPC) \> 7 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L4) Click, Warning, Anon, Further, ak'anon, queries, result, death, state · warning, conflict |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L6) Anon, Bzzz, Click, destinations, destination, automaton, important, ak'anon · greeting |
| event\_say · 8 | e.message:findi("exit") or e.message:findi("entrance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L9) Click, Steamfont, Mountains, accessed, tunnel • move\_to -34, 4, 4, 0, false |
| event\_say · 11 | e.message:findi("warrior") or e.message:findi("gemchopper") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L12) Gemchopper, Hall, Gemchoppers, Anon, Watchmen, headquarters, clockworks, operations, directed, warriors · directions • move\_to -469, 958, -28, 0, false |
| event\_say · 14 | e.message:findi("cleric") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L15) Abbey, Deep, Musing, Brell, Serilis, Fizzlethorpe, Bristlebane, Enjoy, desired, healing, serves, shrine, visit · directions • move\_to -540, 1401, -79, 128, false |
| event\_say · 17 | e.message:findi("wizard") or e.message:findi("magician") or e.message:findi("enchanter") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L18) Library, Mechanimagica, Eldritch, Collective, Collective's, Anon's, Enjoy, practitioners, ak'anon's, designers, machines, positive · directions • move\_to -769, 1212, -24, 172, false |
| event\_say · 20 | e.message:findi("king") or e.message:findi("palace") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L21) Click, Whirr, Anon, Palace, King, Receptionist, structure, pleasant, visitors, ak'anon, forward · directions • move\_to -367, 903, -6, 64, false |
| event\_say · 23 | e.message:findi("zoo") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L24) Click, Grand, Zoo, Anon, Norrath, Inside, City, Code, Section, 3465, creatures, minotaurs, ak'anon, animals · directions • move\_to -844, 1300, -30, 172, false |
| event\_say · 26 | e.message:findi("armor") or e.message:findi("forge") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L27) Forge, Defiance, Within, Norrath, Prices, Spend, reasonable, friendly, welcome, finest, shaped · greeting • move\_to -740, 1240, -26, 172, false |
| event\_say · 29 | e.message:findi("works") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L30) Click, Works, Steamfont, Mountains, Spend, essentials, venturing, supplier, beyond, wisely • move\_to 152, 717, -26, 0, false |
| event\_say · 32 | e.message:findi("weapon") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L33) Click, Tools, Battle, Faydwer, Spend, supplier, weapons, finest, wisely • move\_to -724, 1300, -26, 128, false |
| event\_say · 35 | e.message:findi("scrapyard") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L36) Watch, scrapyard, sometimes, unwanted, discard, located · trade, standing • move\_to -541, 1420, -77, 0, false |
| event\_say · 38 | e.message:findi("gatehouse") or e.message:findi("repair") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L39) Gatehouse, Anon, Enjoy, automatons, ak'anon, defense, repair, serves · directions • move\_to 21, 236, -26, 64, false |
| event\_say · 41 | e.message:findi("wheel") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Guide_VI.lua#L42) Wheel, Anon, King, Watch, ninety-eight, designed, employed, provides, ak'anon • move\_to -541, 1420, -77, 0, false |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00181

**Iony Gredlong** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua)

NPC candidates 55139

**Inputs** · hail / cleric / interested in creating / various items / helm / bracer / boots / armguards / greaves / gauntlets / breastplate / final favor / collect the items

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L6) \[cleric\] · Iony, Gredlong, Priestess, Underfoot, Deep, Musing, coordinate, abilities, challenge, fighting, training · variable |
| event\_say · 4>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cleric") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L8) \[interested in creating your own armor\] · Steamfont, Mountains, instructions, interested, certainly, creating, eligible · request, standing · variable |
| event\_say · 4>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("interested in creating") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L10) \[various items\] · Brell, Anon, Steamfont, certainly, assembly, consider, material, yourself · request • SummonCursorItem Holy Assembly Kit #17253 |
| event\_say · 4>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("various items") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L13) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates / craft\] · Shortnoble, Platemail, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, necessary, numerous, specific, attempt, collect · request |
| event\_say · 4>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L15) Getting, 2, Bricks, Crude, Bronze, 1, Rat, Whisker, Spiderling, Silk, Water, Flask, Shortnoble, Platemail · variable • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 4>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L18) Bracers, 1, Brick, Crude, Bronze, Size, 4, Gizmo, Clockwork, Spider, Mesh, Cloth, Choker, Shortnoble · variable • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 4>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L21) Steamfont, Mountains, 3, Bricks, Crude, Bronze, 1, Kobold, Tooth, 2, Spiderling, Silks, Mead, Shortnoble • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 4>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguards") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L24) Armguards, 2, Bricks, Crude, Bronze, Harpy, Wings, 1, Snake, Fang, Shortnoble, Platemail, definitely, armguard • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 4>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greaves") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L27) Pants, 4, Bricks, Crude, Bronze, 1, High, Quality, Cat, Pelt, Minotaur, Scalp, Bottle, Torn • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 4>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlets") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L30) Keeping, 3, Bricks, Crude, Bronze, 1, Yellow, Reculse, Silk, Brownie, Brain, 2, Mountain, Lion • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 4>32 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L33) \[final favor\] · Shortnoble, Platemail, 5, Bricks, Crude, Bronze, 1, Clockwork, Spider, Thorax, Plate, Brownie, Parts, Aviak · request • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 4>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final favor") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L36) \[collect the items I require\] · Brell, completing, currently, eagerness, returning, recruits · request, gratitude, standing, question · variable |
| event\_say · 4>37 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("collect the items") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L38) 3, Flawless, Harpy, Claws, 1, Ebon, Drake, Backbone, Shortnobles, Walking, Staff, necessary, trouble, create |
| event\_say · 40>41 | otherwise → e.message:findi("hail") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L42) Iony, Gredlong, Priestess, Underfoot, Deep, Musing, coordinate, training, clerics, meet, nice · variable |
| event\_trade · 49 | Flawless Harpy Claw #9105 + Flawless Harpy Claw #9105 + Flawless Harpy Claw #9105 + Ebon Drake Backbone #9106 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L50) journey, staff, luck · request, directions, gratitude • QuestReward Walking Staff of the Shortnoble #9107 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 52 | A tattered note #18775 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Iony_Gredlong.lua#L53) Abbey, Deep, Musing, perfection, abilities, welcome, pride, raise · request, greeting • Faction Deepmuses #240 100 • Faction Merchants of Ak\`Anon #288 15 • Faction Gem Choppers #255 15 • Faction Dark Reflection #238 -15 • QuestReward Worn Felt Tunic\* #13517 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00182

**Jarah Reskan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua)

NPC candidates 55135

**Inputs** · hail / lost / warrior / rogue clockworks / cargo clockwork / blackbox / manik compolten / meldrath / asylum

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L5) \[warrior\] · Gemchopper, Hall, warrior, welcome, child, trust, lost · greeting, standing, question |
| event\_say · 6 | e.message:findi("lost") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L7) Anon, mechanical, speaking, ak'anon, checked, walkway |
| event\_say · 8>9 | e.message:findi("warrior") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L10) \[rogue clockworks / cargo clockwork\] · Anon, clockworks, clockwork, warriors, ak'anon, always · request, conflict |
| event\_say · 8>11 | e.message:findi("warrior") → player:GetFaction(NPC) == 5 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L12) Gemchoppers, Search, Captain, Compolten, allegiance, blackboxes, clockworks, greater, loyalty |
| event\_say · 8>13 | e.message:findi("warrior") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L14) Gemchoppers, Leave, actions, proven, enemy, lucky, stand · standing |
| event\_say · 16 | e.message:findi("rogue clockworks") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L17) Manik, Compolten, Speak, responsibility, clockworks, somewhere |
| event\_say · 18 | e.message:findi("cargo clockwork") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L19) Anon, Steamfont, Mountains, formidable, highwaymen, clockwork, escorting, windmills · gratitude, warning |
| event\_say · 20 | e.message:findi("blackbox") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L21) \[Manik Compolten\] · Manik, Compolten, clockwork, blackbox, matters, intact |
| event\_say · 22>23 | e.message:findi("manik compolten") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L24) Manik, Speak, responsibility, clockworks, somewhere, trainer, within |
| event\_say · 22>25 | e.message:findi("manik compolten") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L26) Gemchoppers, Leave, actions, proven, enemy, lucky, stand · standing |
| event\_say · 28 | e.message:findi("meldrath") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L29) \[Asylum of the Mad\] · Meldrath, Eldritch, Collective, Asylum, Mad, obtained, formula, working, called, member |
| event\_say · 30 | e.message:findi("asylum") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L31) Asylum, Mad, Meldrath, Under, Steamfont, Mountains, clockworks, mechanical, direction, recently, destroy · hunt |
| event\_trade · 37 | player:GetFactionValue(NPC) \>= 100 and Hector's Severed Head #1270 + Jerald's Severed Head #1319 + Renaldo's Severed Head #1323 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Jarah_Reskan.lua#L38) currently, shipments, shipment, message, robbing · request, gratitude, trade · variable • Faction Gem Choppers #255 2 • Faction Merchants of Ak\`Anon #288 1 • Faction King Ak\`Anon #333 1 • Faction Dark Reflection #238 -1 • Faction Clan Grikbar #1604 -1 • QuestReward none · XP 1500 · coin math.random(9)c math.random(9)s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00183

**Juline Urncaller** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Juline_Urncaller.lua)

NPC candidates 55132

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Registration Letter #18773 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Juline_Urncaller.lua#L6) Juline, Urncaller, enchanter, becoming, powerful, welcome, guide · greeting • Faction Eldritch Collective #245 100 • Faction Dark Reflection #238 -15 • Faction The Dead #239 -5 • Faction Gem Choppers #255 15 • Faction King Ak\`Anon #333 15 • QuestReward Dirty Gold Felt Robe\* #13522 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00184

**Kaxon Frennor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Kaxon_Frennor.lua)

NPC candidates 55122

**Inputs** · hail / serve as a rogue / next task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Kaxon_Frennor.lua#L6) \[serve as a rogue\] · Kaxon, Frennor, Dark, Reflection, Plaguelord, Bertoxxulous, Disease, Norrath, destruction, malfunction, clockworks, mightiest, assassin · hunt, greeting, conflict · variable |
| event\_say · 4>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("serve as a rogue") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Kaxon_Frennor.lua#L8) \[next task\] · Rebbie, Romblerum, construction, disassembled, clockworks, outfitted, parchment · request, conflict • SummonCursorItem Parchment to Rebbie #10988 |
| event\_say · 4>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("next task") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Kaxon_Frennor.lua#L11) Dark, Reflection, Eldrich, Collective, Deep, Muses, Anon, Steamfont, Mountains, Rogue, Jibble, Blexnik, Jibble's, Stiletto · request, directions, conflict |
| event\_say · 13>14 | otherwise → e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Kaxon_Frennor.lua#L15) Kaxon, Frennor, Dark, Reflection, Plaguelord, Bertoxxulous, Disease, Norrath, destruction, malfunction, clockworks, mightiest, assassin · hunt, greeting, conflict · variable |
| event\_trade · 22 | Jibble's Stiletto #10992 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Kaxon_Frennor.lua#L23) Dull, Dark, Reflection, Stiletto, Clockwork, Smith, Giant, Rat, Pelt, sharpening, unfamiliar, finishing, sharpened, attempts · request • Faction Dark Reflection #238 10 • Faction Eldritch Collective #245 -1 • Faction Gem Choppers #255 -1 • Faction Deepmuses #240 -1 • QuestReward Dull Dark Reflection Stiletto #10997 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Old Folded Letter #18705 | Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • QuestReward Tin Patched Tunic\* #13518 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00185

**Kimble Nogflop** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Kimble_Nogflop.lua)

NPC candidates 55137

**Inputs** · hail / regurgitonic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Kimble_Nogflop.lua#L5) animals, observe, advise, keeper, tiers · greeting |
| event\_say · 6>7 | e.message:findi("regurgitonic") → player:GetFactionValue(NPC) \>= -100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Kimble_Nogflop.lua#L8) Regurgitonic, Femurs, Sometimes, occasional, formulate, spectator, platinum, animals · trade |
| event\_say · 6>9 | e.message:findi("regurgitonic") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Kimble_Nogflop.lua#L10) Gemchoppers, Search, Captain, Compolten, allegiance, blackboxes, clockworks, greater, loyalty |
| event\_trade · 17 | player:GetFactionValue(NPC) \>= -100 and Flask of Nitrates #13945 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Kimble_Nogflop.lua#L18) \[Regurgitonic\] · Regurgitonic, whatsoever, nitrates, whatever, whoever, inside · request • Faction Gem Choppers #255 10 • Faction Merchants of Ak\`Anon #288 2 • Faction King Ak\`Anon #333 2 • Faction Dark Reflection #238 -2 • Faction Clan Grikbar #1604 -1 • QuestReward pool Regurgitonic #12140 \| Regurgitonic #12139 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00186

**Larkon Theardor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua)

NPC candidates 55056

**Inputs** · hail / slip / tasks / current member of the library / gather minotaur horns / basilisk tongues / kaladim

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L3) \[current member of the Library / mind begun to slip\] · Library, Mechanimagica, current, welcome, member, begun, mind · greeting, question |
| event\_say · 4>5 | e.message:findi("slip") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L6) \[clean tasks / dirty tasks\] · Meldrath's, Collective, comfortable, frivolity, proclaim, levity, little · question |
| event\_say · 4>7 | e.message:findi("slip") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L8) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 4>9 | e.message:findi("slip") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L10) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_say · 12>13 | e.message:findi("tasks") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L14) Clean, Dirty, Steamfont, Mountains, Fodin, matters, remarks, upset, bath, nice · directions |
| event\_say · 12>15 | e.message:findi("tasks") → player:GetFaction(NPC) == 5 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L16) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 12>17 | e.message:findi("tasks") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L18) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_say · 20>21 | e.message:findi("current member of the library") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L22) \[gather minotaur horns / collect basilisk tongues\] · Eldritch, Collective, Meldrath, Larkon, basilisk, chitchat, complete, happened, minotaur · request |
| event\_say · 20>23 | e.message:findi("current member of the library") → player:GetFaction(NPC) == 5 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L24) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 20>25 | e.message:findi("current member of the library") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L26) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_say · 28>29 | e.message:findi("gather minotaur horns") → player:GetFactionValue(NPC) \>= 100 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L30) empty-handed, magicians, minotaurs, minotaur, require · request, gratitude |
| event\_say · 28>31 | e.message:findi("gather minotaur horns") → player:GetFaction(NPC) == 5 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L32) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 28>33 | e.message:findi("gather minotaur horns") → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L34) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_say · 36>37 | e.message:findi("basilisk tongues") → player:GetFactionValue(NPC) \>= 100 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L38) Eldritch, Collective, basilisks, knowledge, magicians, tongues, beyond · request, directions |
| event\_say · 36>39 | e.message:findi("basilisk tongues") → player:GetFaction(NPC) == 5 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L40) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 36>41 | e.message:findi("basilisk tongues") → otherwise | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L42) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_say · 44>45 | e.message:findi("kaladim") → player:GetFactionValue(NPC) \>= 100 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L46) Kaladim, Myre, Miner's, Guild, 628, Eldritch, Collective, bozinite, delivery, dwarven, kingdom, pestles · request, directions |
| event\_say · 44>47 | e.message:findi("kaladim") → player:GetFaction(NPC) == 5 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L48) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 44>49 | e.message:findi("kaladim") → otherwise | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L50) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_trade · - | — | [L57 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L57) minotaur, further, require, studies, horns |
| event\_trade · - | — | [L58 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L58) basilisk, believe, tongues, called, four |
| event\_trade · 60 | player:GetFactionValue(NPC) \>= -100 and Minotaur Horn #13077 + Minotaur Horn #13077 | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L61) Fine, Library, Kaladim, appreciation, respect, someone, earned, ground · directions, gratitude • Faction Eldritch Collective #245 20 • Faction Dark Reflection #238 -3 • Faction The Dead #239 -1 • Faction Gem Choppers #255 3 • Faction King Ak\`Anon #333 1 • QuestReward none · XP 100 · coin math.random(0,10)c math.random(0,10)s math.random(0,5)g 0p |
| event\_trade · 68 | player:GetFactionValue(NPC) \>= 100 and Air Tight Box #13271 | [L69 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L69) Whew, Dark, Reflection, incinerated, components, scrapyard, diseased, gathered · request, question • Faction Eldritch Collective #245 10 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • QuestReward Turquoise #10017 · XP 100 · coin math.random(0,10)c math.random(0,10)s math.random(0,5)g 0p |
| event\_trade · 76 | player:GetFactionValue(NPC) \>= 100 and Basilisk Tongue #12160 + Basilisk Tongue #12160 + Basilisk Tongue #12160 + Basilisk Tongue #12160 | [L77 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L77) experiments, creatures, tongues, scouts, turned · question • Faction Eldritch Collective #245 10 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 |
| event\_trade · 76>83 | player:GetFactionValue(NPC) \>= 100 and Basilisk Tongue #12160 + Basilisk Tongue #12160 + Basilisk Tongue #12160 + Basilisk Tongue #12160 → eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") | QuestReward pool Spell: True North #15205 \| Spell: Summon Drink #15211 \| Spell: Minor Shielding #15288 \| Spell: Flare #15310 \| Spell: Summon Dagger #15311 \| Spell: Fire Flux #15313 \| Spell: Reclaim Energy #15331 \| Spell: Summon Food #15050 \| Spell: Burst of Flame #15093 \| Spell: Elementalkin: Water #15315 \| Spell: Elementalkin: Fi |
| event\_trade · 76>85 | player:GetFactionValue(NPC) \>= 100 and Basilisk Tongue #12160 + Basilisk Tongue #12160 + Basilisk Tongue #12160 + Basilisk Tongue #12160 → otherwise | QuestReward pool Spell: True North #15205 \| Spell: Summon Drink #15211 \| Spell: Minor Shielding #15288 \| Spell: Flare #15310 \| Spell: Summon Dagger #15311 \| Spell: Fire Flux #15313 \| Spell: Reclaim Energy #15331 \| Spell: Summon Food #15050 \| Spell: Burst of Flame #15093 \| Spell: Elementalkin: Water #15315 \| Spell: Elementalkin: Fi |
| event\_trade · 88 | player:GetFactionValue(NPC) \>= 100 and Bozinite Pestle #13272 | [L89 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Larkon_Theardor.lua#L89) Eldritch, Collective, Study, bozinite, library, mortars, pestles, service · gratitude • Faction Eldritch Collective #245 10 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • QuestReward pool Spell: Elementaling: Air #15400 \| Spell: Elementaling: Fire #15399 \| Spell: Elementaling: Water #15398 \| Spell: Elementaling: Earth #15397 · XP 100 · coin math.random(0,10)c math.random(0,10)s math.random(0,5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00187

**Lewis Reldnok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua)

NPC candidates 55146

**Inputs** · hail / armor quests / ready for training / armor recipes / helm / breastplate / boots / greaves / gauntlets / bracer / armguard / special duty / gather the items / up for the challenge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L5) \[armor quests\] · Lewis, Reldnok, Paladin, Deep, Muses, Kaladim, Dwarves, Temple, Duke, Below, Brell, Serilis, Anon, Brells · greeting · variable |
| event\_say · 6 | e.message:findi("armor quests") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L7) \[ready for training\] · Mountains, Steamfont, paladins, training, gnomish, present, venture · question |
| event\_say · 8 | e.message:findi("ready for training") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L9) \[armor recipes\] · Fantastic, Tinkerers, Mail, Assembly, Kit, Steamfont, Mountaints, different, materials, specific, ak'anon, collect · request · variable • SummonCursorItem A Tinkerers Mail Assembly Kit #17252 |
| event\_say · 11 | e.message:findi("armor recipes") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L12) \[want to craft / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Deep, Muses, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, breastplate, components, difficult, recommend, required · request |
| event\_say · 13 | e.message:findi("helm") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L14) That's, Having, 2, Bricks, Crude, Bronze, 1, Ruined, Cat, Pelt, Rat, Tooth, Gnomish, Spirits · variable • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 16 | e.message:findi("breastplate") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L17) \[special duty\] · Brell, 5, Bricks, Crude, Bronze, 1, Grikbar, Kobold, Scalp, Low, Quality, Coyote, Pelt, Micro · standing • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 19 | e.message:findi("boots") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L20) Mountains, Boots, 2, Bricks, Crude, Bronze, Spiderling, Silks, Flasks, Water, 1, Iron, Oxide, Deep · directions · variable • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 22 | e.message:findi("greaves") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L23) 4, Bricks, Crude, Bronze, 1, Spiderling, Eyes, Minotaur, Horn, Bottle, Kalish, Galorin, Head, Deep • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 25 | e.message:findi("gauntlets") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L26) Gauntlets, 3, Bricks, Crude, Bronze, 1, Diseased, Bone, Marrow, Harpy, Wing, Aviak, Talon, Moss • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 28 | e.message:findi("bracer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L29) 1, Brick, Crude, Bronze, Grikbar, Kobold, Scalp, Rat, Whisker, Short, Ale, Deep, Muses, Bracer · request, question • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 31 | e.message:findi("armguard") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L32) Brells, 3, Bricks, Crude, Bronze, 1, Ruined, Coyote, Pelt, 2, Bone, Chips, Russet, Oxide • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 34 | e.message:findi("special duty") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L35) \[gather the items\] · constructing, progressed, recruits, training, gather · request |
| event\_say · 36 | e.message:findi("gather the items") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L37) \[up for the challenge\] · treacherous, willingness, companions, challenge, recommend · gratitude, standing, question · variable |
| event\_say · 38 | e.message:findi("up for the challenge") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L39) 4, Finished, Sheet, Metal, Kobold, Backbone, Preserved, Rat, Pelt, 1, Bottle, Clockwork, Oil, Brells · request, standing |
| event\_trade · 45 | Gnome Paladin Note #18433 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L46) Abbey, Deep, Musing, Paladin, Brell, Serilis, Anon, magnificent, beginning, announce, recesses, training · greeting · variable • Faction Deepmuses #240 100 • Faction Merchants of Ak\`Anon #288 15 • Faction Gem Choppers #255 15 • Faction Dark Reflection #238 -15 • QuestReward Worn Felt Tunic\* #13517 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 52 | Finished Sheet of Metal #9100 + A Kobold Backbone #9101 + A Preserved Rat Pelt #9102 + Bottle of Clockwork Oil #9103 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lewis_Reldnok.lua#L53) crafted, always, strike, true · variable • QuestReward Deep Muses Defender #9104 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00188

**Lobal Postugger** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lobal_Postugger.lua)

NPC candidates 55127

**Inputs** · hail / dark assassin / trade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lobal_Postugger.lua#L5) master, guild · greeting |
| event\_say · 6 | e.message:findi("dark assassin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lobal_Postugger.lua#L7) Sharing, conversation, interesting, youngsters, gnomish, poisons · request, question |
| event\_say · 8 | e.message:findi("trade") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lobal_Postugger.lua#L9) Fantastic, Rage, Incapacitation, Wasted, Flesh, Dreams, Drusella, combine, poisons, bottle, bundle, coffin |
| event\_trade · 15 | Bundle of Poisons #9470 | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lobal_Postugger.lua#L16) laughs · request • QuestReward Dip Resist Sketch #24096 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00189

**Lyra Lyrestringer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lyra_Lyrestringer.lua)

NPC candidates 55155

**Inputs** · Hail / mail \| deliver \| Kelethin / interested / deliver \| Kelethin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lyra_Lyrestringer.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("Kelethin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lyra_Lyrestringer.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lyra_Lyrestringer.lua#L9) \[deliver / Kelethin\] · Kelethin, messages, deliver, needs, mail · request, directions, question |
| event\_say · 10 | e.message:findi("deliver") or e.message:findi("Kelethin") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Lyra_Lyrestringer.lua#L11) Jakum, Webdancer, Kelethin, compensate, troubles, letter, guild, bard · request, directions • SummonCursorItem A Bardic Letter (Kelethin) #18163 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00190

**Manik Compolten** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua)

NPC candidates 55118

**Inputs** · hail / new warrior / another keycard / experienced fighter / clockwork / blackbox / red 5 / bull smasher / meldrath / asylum

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L3) \[new warrior / experienced fighter\] · Manik, Compolten, High, Watchman, experienced, fighter, warrior, young · greeting, question |
| event\_say · 4>5 | e.message:findi("new warrior") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L6) Gemchoppers, Use, blackboxes, clockworks, familiar, amongst, another · request, conflict • SummonCursorItem Shiny Card #13844 |
| event\_say · 4>8 | e.message:findi("new warrior") → player:GetFaction(NPC) == 5 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L9) Gemchoppers, Search, Captain, Compolten, allegiance, blackboxes, clockworks, greater, loyalty |
| event\_say · 4>10 | e.message:findi("new warrior") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L11) Gemchoppers, Leave, actions, proven, enemy, lucky, stand · standing |
| event\_say · 13>14 | e.message:findi("another keycard") → player:GetFactionValue(NPC) \>= 100 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L15) Remember, clockworks, keycards, keycard, series, work · request • SummonCursorItem Shiny Card #13844 |
| event\_say · 13>17 | e.message:findi("another keycard") → player:GetFaction(NPC) == 5 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L18) Gemchoppers, Search, Captain, Compolten, allegiance, blackboxes, clockworks, greater, loyalty |
| event\_say · 13>19 | e.message:findi("another keycard") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L20) Gemchoppers, Leave, actions, proven, enemy, lucky, stand · standing |
| event\_say · 22>23 | e.message:findi("experienced fighter") → player:GetFactionValue(NPC) \>= 100 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L24) Asylum, Mad, Steamfont, Mountains, blackboxes, clockworks, technology, returned, destroy · request, hunt, directions |
| event\_say · 22>25 | e.message:findi("experienced fighter") → player:GetFaction(NPC) == 5 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L26) Gemchoppers, Search, Captain, Compolten, allegiance, blackboxes, clockworks, greater, loyalty |
| event\_say · 22>27 | e.message:findi("experienced fighter") → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L28) Gemchoppers, Leave, actions, proven, enemy, lucky, stand · standing |
| event\_say · 30 | e.message:findi("clockwork") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L31) Eldritch, Collective, Anon, clockworks, developed, following, policing, ak'anon |
| event\_say · 32 | e.message:findi("blackbox") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L33) experiencees, clockwork's, blackboxes, clockworks, containers |
| event\_say · 34 | e.message:findi("red 5") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L35) \[Bull Smasher\] · Red, 5, Meldrath, Blackbox, Bull, Smasher, clockwork, infernal, survived, warriors, active · request, gratitude |
| event\_say · 36 | e.message:findi("bull smasher") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L37) Bull, Smasher, Certainly, blacksmiths, weighted, crafted, magical, perform |
| event\_say · 38 | e.message:findi("meldrath") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L39) \[Asylum of the Mad\] · Meldrath, Eldritch, Collective, Asylum, Mad, obtained, formula, working, called, member |
| event\_say · 40 | e.message:findi("asylum") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L41) Asylum, Mad, Meldrath, Under, Steamfont, Mountains, clockworks, mechanical, direction, recently, destroy · hunt |
| event\_trade · - | — | [L47 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L47) blackboxes, prove, worth, hall |
| event\_trade · - | — | [L48 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L48) clockworks, series, total, four |
| event\_trade · 50 | player:GetFactionValue(NPC) \>= 0 and Rusted Blackbox #13208 + Rusted Blackbox #13208 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L51) Excellent, warrior, little, bonus, born, work • Faction Gem Choppers #255 5 • Faction King Ak\`Anon #333 1 • Faction Merchants of Ak\`Anon #288 1 • Faction Clan Grikbar #1604 -1 • Faction Dark Reflection #238 -1 • QuestReward none · XP 0 · coin math.random(0,10)c math.random(0,10)s math.random(0,5)g |
| event\_trade · 60 | player:GetFactionValue(NPC) \>= 100 and Blackbox XIIC #13212 + Blackbox XXVIC #13211 + Blackbox XVIIC #13213 + Blackbox XXVIIC #13214 | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L61) Clockwork, Jogl, Doobraugh, Anon, clockworks, operation, windmills, blackbox, checking · request • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • Faction Merchants of Ak\`Anon #288 1 • Faction Clan Grikbar #1604 -1 • Faction Dark Reflection #238 -1 • QuestReward Blackbox XXVIIC #13209 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 70 | player:GetFactionValue(NPC) \>= 100 and Rusted Blackbox #13215 | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Manik_Compolten.lua#L71) \[further instruction / trades\] · experienced, instruction, available, dangerous, fabulous • Faction Gem Choppers #255 10 • Faction King Ak\`Anon #333 2 • Faction Merchants of Ak\`Anon #288 2 • Faction Clan Grikbar #1604 -2 • Faction Dark Reflection #238 -1 |
| event\_trade · 70>79 | player:GetFactionValue(NPC) \>= 100 and Rusted Blackbox #13215 → math.random(100) \< 20 | QuestReward pool Bull Smasher #13219 \| Iony's Absorber #13220 · XP 0 · coin math.random(0,10)c math.random(0,10)s math.random(0,5)g 0p |
| event\_trade · 70>81 | player:GetFactionValue(NPC) \>= 100 and Rusted Blackbox #13215 → otherwise | QuestReward pool Small Cloth Cap #1013 \| Small Cloth Cape #1018 \| Small Cloth Choker #1015 \| Small Cloth Cord #1019 \| Small Cloth Gloves #1022 \| Small Cloth Pants #1023 \| Small Cloth Sandals #1024 \| Small Cloth Shawl #1017 \| Small Cloth Shirt #1016 \| Small Cloth Sleeves #1020 \| Small Cloth Veil #1014 \| Small Cloth Wristband #1021 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00191

**Mimtia Zethkog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Mimtia_Zethkog.lua)

NPC candidates 55024

**Inputs** · hail / plague knight boots / plague knight bracer / plague knight breastplate / plague knight gauntlets / plague knight greaves / plague knight helm / plague knight vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Mimtia_Zethkog.lua#L5) \[plague knight helm / plague knight bracer / plague knight gauntlets / plague knight boots / plague knight vambraces / plague knight greaves / plague knight breastplate\] · Garret's, Garret, Plague, Knight, Armor, breastplate, assembling, components, according, assembled · greeting · variable |
| event\_say · 6 | e.message:findi("plague knight boots") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Mimtia_Zethkog.lua#L7) Plague, Knight, Boots, Water, Flask, Boot, Mold, Crude, Bronze, Ruined, Cat, Pelts, Clockwork, Rat • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 9 | e.message:findi("plague knight bracer") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Mimtia_Zethkog.lua#L10) Plague, Knight, Bracer, Water, Flask, Crude, Mold, Bronze, Ruined, Cat, Pelt, Clockwork, Rat, Leg • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 12 | e.message:findi("plague knight breastplate") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Mimtia_Zethkog.lua#L13) Plague, Knight, Breastplate, Water, Flask, Crude, Mold, Bronze, Medium, Quality, Cat, Pelt, Clockwork, Spider • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 15 | e.message:findi("plague knight gauntlets") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Mimtia_Zethkog.lua#L16) Plague, Knight, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Bronze, Ruined, Cat, Pelt, Clockwork, Rat • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 18 | e.message:findi("plague knight greaves") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Mimtia_Zethkog.lua#L19) Plague, Knight, Greaves, Water, Flask, Crude, Mold, Bronze, Low, Quality, Cat, Pelts, Clockwork, Spider • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 21 | e.message:findi("plague knight helm") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Mimtia_Zethkog.lua#L22) Plague, Knight, Helm, Water, Flask, Crude, Mold, Bronze, Ruined, Cat, Pelt, Clockwork, Spider, Eye • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 24 | e.message:findi("plague knight vambraces") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Mimtia_Zethkog.lua#L25) Plague, Knight, Vambraces, Water, Flask, Crude, Vambrace, Mold, Bronze, Low, Quality, Cat, Pelt, Clockwork • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_trade · 32 | Parchment to Mimtia #10987 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Mimtia_Zethkog.lua#L33) \[plague knight helm / plague knight bracer / plague knight gauntlets / plague knight boots / plague knight vambraces / plague knight greaves / plague knight breastplate\] · Garret's, Garret, Plague, Knight, Armor, breastplate, assembling, components, according, assembled · greeting · variable • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00192

**Narron Jenork** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua)

NPC candidates 55117

**Inputs** · hail / young gnome warrior / ready to be tested / helm / bracer / armguard / boots / greaves / gauntlets / breastplate / final task / few items / watchmen / dexlin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L8) Pleased, Narron, Jenork, High, Watchman, Watchmans, promising, training, warriors, ak'anon, skilled · question · variable |
| event\_say · 6>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("young gnome warrior") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L10) \[ready to be tested\] · Initiate, Watchman's, navigational, completing, concerned, outfitted, training · standing, question |
| event\_say · 6>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready to be tested") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L12) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · First, Watchman's, Mail, Assembly, Steamfont, Mountains, Watchman, Initiate, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets · request • SummonCursorItem Watchmans Mail Assembly Kit #17255 |
| event\_say · 6>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L15) 2, Bricks, Crude, Bronze, 1, Piece, Scrap, Metal, Ruined, Cat, Pelt, Raw, Bamboo, Initiate · variable • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 6>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L18) Always, 1, Brick, Crude, Bronze, Rusty, Mace, Kobold, Tooth, Bottle, Milk, Initiate, Watchman's, Bracer • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 6>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L21) 2, Bricks, Crude, Bronze, Brownie, Legs, 1, Short, Beer, Initiate, Watchman's, Armguards, preventing, assembly • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 6>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L24) Therefore, 3, Bricks, Crude, Bronze, 1, Aviak, Beak, 2, Wolf, Meats, Red, Wine, Initiate • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 6>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greaves") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L27) Pants, Watchman, 4, Bricks, Crude, Bronze, 1, Coyote, Pelt, Rusted, Blackbox, Bottle, Initiate, Watchman's · variable • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 6>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlets") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L30) Having, 3, Bricks, Crude, Bronze, 1, Runaway, Clockwork, Gearbox, Young, Ebon, Drakewing, Minotaur, Scalp • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 6>32 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L33) \[final task\] · Initiate, Watchman's, Breastplate, 5, Bricks, Crude, Bronze, 1, Runaway, Clockwork, Motor, Brownie, Brain, Rusty · request · variable • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 6>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final task") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L36) \[few items\] · guildmasters, presenting, mountains, symbolize, devotion · request, gratitude, standing |
| event\_say · 6>37 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("few items") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L38) 1, Clockwork, Oil, Extract, Minotaur, Tibia, Young, Ebon, Drake, Ribcage, Renegade, Scrapmetal, gathered, return · request, gratitude |
| event\_say · 40>41 | otherwise → e.message:findi("hail") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L42) \[Watchmen\] · Underfoot, Watchmen, clockworks, abandoned, anything, warriors, warrior · gratitude, question |
| event\_say · 40>43 | otherwise → e.message:findi("watchmen") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L44) \[Dexlin\] · Watchmen, Gemchoppers, Anon, Watchman, Dexlin, operations, ak'anon, command, oversee, elite |
| event\_say · 40>45 | otherwise → e.message:findi("dexlin") | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L46) Watchman, Dexlin, Qeynos, Antonica, Manik, Watchmen, continent, anything, happened, progress, yourself · directions |
| event\_trade · 53 | Clockwork Oil Extract #9111 + Minotaur Tibia #9112 + Young Ebon Drake Ribcage #9113 + Renegade Clockwork Scrapmetal #9114 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L54) Since, Initiate, Watchman's, Long, Sword, Use, necessary, worthily, brought, present, items · gratitude · variable • Faction Gem Choppers #255 25 • Faction Merchants of Ak\`Anon #288 6 • Faction King Ak\`Anon #333 6 • Faction Dark Reflection #238 -6 • Faction Clan Grikbar #1604 -1 • QuestReward Initiate Watchmans Long Sword #9115 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 61 | Box of Undead Brownie Bones #12378 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Narron_Jenork.lua#L62) Wonderful, Watchman, Dexlin, Eldritch, Collective, Manik, Boots, returning, specimens, donated, reward, gets · gratitude • Faction Gem Choppers #255 20 • Faction Merchants of Ak\`Anon #288 5 • Faction King Ak\`Anon #333 5 • Faction Dark Reflection #238 -5 • Faction Clan Grikbar #1604 -1 • QuestReward Watchman Boots #12379 · XP 10000 · coin 0c 0s 0g math.random(5)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00193

**Naygog Mitope** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Naygog_Mitope.lua)

NPC candidates 55120

**Inputs** · hail / serve as a warrior / further instruction / armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Naygog_Mitope.lua#L6) \[serve as a warrior\] · Dark, Reflection, Bertoxxulous, Plaguelord, Decay, Norrath, Warriors, destruction, individuals, countless, influence, mortality · request, greeting · variable • DoAnim 67 |
| event\_say · 4>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("serve as a warrior") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Naygog_Mitope.lua#L9) \[further instruction\] · Ours, Windlebeck, Tobokog, construction, destruction, instruction, clockworks, eventually · request • SummonCursorItem Parchment to Windlebeck #10986 |
| event\_say · 4>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further instruction") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Naygog_Mitope.lua#L12) Dark, Reflection, Yulcabis, Steamfont, Mountains, artificial, repeatedly, clockwork, assigned, entirely · request, hunt, directions |
| event\_say · 4>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armor") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Naygog_Mitope.lua#L14) Armor, You'll, Windlebeck, warrior, speak · question |
| event\_say · 16>17 | otherwise → e.message:findi("hail") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Naygog_Mitope.lua#L18) Dark, Reflection, Bertoxxulous, Plaguelord, Decay, Norrath, Warriors, destruction, individuals, countless, influence, mortality · request, greeting · variable |
| event\_trade · 25 | Yulcabis' Axe #10990 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Naygog_Mitope.lua#L26) Dull, Dark, Reflection, Axe, Clockwork, Coyote, Pelt, sharpening, unfamiliar, finishing, sharpened, smithxiii · request, gratitude · variable • Faction Dark Reflection #238 10 • Faction Eldritch Collective #245 -1 • Faction Gem Choppers #255 -1 • Faction Deepmuses #240 -1 • QuestReward Dull Dark Reflection Axe #10995 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Stained Parchment #18759 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Naygog_Mitope.lua#L33) \[further instruction\] · experienced, instruction, dangerous, fabulous, instruct • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • QuestReward Tin Patched Tunic\* #13518 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00194

**Rebbie Romblerum** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rebbie_Romblerum.lua)

NPC candidates 55023

**Inputs** · hail / silk thread / boot / bracer / glove / legging / sleeve / tunic / coif

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rebbie_Romblerum.lua#L5) greeting · variable |
| event\_say · 6 | e.message:findi("silk thread") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rebbie_Romblerum.lua#L7) Silk, Thread, combineing, spiderling, created, sewing |
| event\_say · 8 | e.message:findi("boot") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rebbie_Romblerum.lua#L9) \[silk thread\] · Plague, Rust, Boots, Mail, Assembly, Kit, Tattered, Boot, Pattern, components, clockwork, drakeling, necessary, assemble • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 11 | e.message:findi("bracer") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rebbie_Romblerum.lua#L12) \[silk thread\] · Plague, Rust, Bracer, Mail, Assembly, Kit, Tattered, Wristband, Pattern, components, clockwork, drakeling, necessary, assemble • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 14 | e.message:findi("glove") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rebbie_Romblerum.lua#L15) \[silk thread\] · Plague, Rust, Gloves, Mail, Assembly, Kit, Tattered, Glove, Pattern, components, clockwork, drakeling, necessary, assemble • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 17 | e.message:findi("legging") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rebbie_Romblerum.lua#L18) \[silk thread\] · Plague, Rust, Leggings, Mail, Assembly, Kit, Tattered, Pattern, components, clockwork, drakeling, necessary, assemble • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 20 | e.message:findi("sleeve") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rebbie_Romblerum.lua#L21) \[silk thread\] · Plague, Rust, Sleeves, Mail, Assembly, Kit, Tattered, Pattern, components, clockwork, drakeling, necessary, assemble • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 23 | e.message:findi("tunic") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rebbie_Romblerum.lua#L24) \[silk thread\] · Plague, Rust, Tunic, Mail, Assembly, Kit, Tattered, Pattern, components, clockwork, drakeling, necessary, assemble • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 26 | e.message:findi("coif") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rebbie_Romblerum.lua#L27) \[silk thread\] · Plague, Rust, Coif, Mail, Assembly, Kit, Tattered, Cap, Pattern, components, clockwork, drakeling, necessary, assemble • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_trade · 34 | Parchment to Rebbie #10988 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rebbie_Romblerum.lua#L35) \[plague rust coif / plague rust bracer / plague rust gloves / plague rust boots / plague rust sleeves / plague rust leggings / plague rust tunic\] · Kaxon's, Kaxon, Plague, Rust, Mail, assembling, components, according, assembled, construct · greeting · variable • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00195

**Rilgor Plegnog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rilgor_Plegnog.lua)

NPC candidates 55121

**Inputs** · mechanical pen / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mechanical pen") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rilgor_Plegnog.lua#L3) contraptions, repairing, getting, writing, insist |
| event\_say · 4 | e.message:findi("favor") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rilgor_Plegnog.lua#L5) Mighty, Sure, Hmm, favorite, metallic, wearing, evilly, nicely · question |
| event\_trade · 11 | Old Folded Letter #18703 | Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • QuestReward Dark Gold Felt Robe\* #13524 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Shining Metallic Robes #1360 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rilgor_Plegnog.lua#L18) perfect, nice · request • QuestReward Mechanical Pen #10600 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00196

**Rylin Coil** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rylin_Coil.lua)

NPC candidates 55027

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Rylin_Coil.lua#L3) Yikes, Don't, startle, fellow |

## T00197

**Sanfyrd Featherhead** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua)

NPC candidates 55090

**Inputs** · hail / fairy wing \| faerie wing / friend / hair tonic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua#L7) Gemchoppers, fragments, scrapyard, blackbox, operator, purchase · greeting |
| event\_say · 8 | e.message:findi("fairy wing") or e.message:findi("faerie wing") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua#L9) \[friends\] · Fairie, Wing, somewhere, princess, friends, library, restore |
| event\_say · 10 | e.message:findi("friend") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua#L11) \[will fetch the hair tonic\] · forever, fairie, friend, saying, fetch · request |
| event\_say · 12 | e.message:findi("hair tonic") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua#L13) combined, identify, writing, friend, return · request • SummonCursorItem Crate for Tonics #17979 |
| event\_trade · - | — | [L20 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua#L20) loose, hear · directions, trade |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua#L21) Scrap, Metal, deliveries, require, loads, four |
| event\_trade · 23 | Scrap Metal #13198 + Scrap Metal #13198 + Scrap Metal #13198 + Scrap Metal #13198 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua#L24) Grand, Anon, supporting, scrapyard, salvaged, ak'anon, always • Faction Gem Choppers #255 5 • Faction Merchants of Ak\`Anon #288 1 • Faction King Ak\`Anon #333 1 • Faction Dark Reflection #238 -1 • Faction Clan Grikbar #1604 -1 • QuestReward pool Rusty Short Sword #5013 \| Hematite #10018 \| Rusty Axe #5014 \| Chunk of Metal Ore #10060 \| Small Raw-hide Leggings #2159 \| Rusty Scythe #5015 \| Rusty Morning Star #6016 \| Purse #17009 \| Rusty Broad Sword #5016 \| Small Buckler #9009 \| Rusty Shortened Spear #7010 \| Rusty Long Sword #5019 \| Rusty Spear #7009 \| Rusty B |
| event\_trade · 31 | Bundle of Super Conductive Wires #9426 + Gold tipped boar horn #28618 + Shard of Pure Energy #29906 + Silicorrosive Grease #28165 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua#L32) Wow, delivering, scrapyard, research, finally, library • QuestReward Note to Fimli #15980 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | A Crate of Tonic #12336 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua#L35) \[repair the toupee\] · Huzzah, Freeport, Ping, remember, repaired, fairie, friend, repair · request, directions, question • QuestReward A Tattered Toupee #12337 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Mane Attraction #12254 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua#L38) Double, Huzzah, mayhaps, friend, myself, fairy, hair · request, directions · variable • QuestReward A Glimmering Fairie Wing #12339 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Scrap Metal #13216 + Scrap Metal #13217 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Sanfyrd_Featherhead.lua#L41) Anon, deactivated, scrapyard, citizens, critters, ak'anon · directions • Faction Gem Choppers #255 10 • Faction King Ak\`Anon #333 2 • Faction Merchants of Ak\`Anon #288 2 • Faction Dark Reflection #238 -2 • Faction Clan Grikbar #1604 -1 • QuestReward pool Bootstrutter's Framed Pack #17981 \| Bootstrutter's Framed Pack #17981 \| Forging Hammer #6027 · XP 250 · coin math.random(10)c math.random(10)s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00198

**Scrubber IV** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Scrubber_IV.lua)

NPC candidates 55221

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 8 | e.timer == "pick\_up" | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Scrubber_IV.lua#L10) revealing, extends, clicks, ground, slides |
| event\_waypoint\_arrive · 16 | e.wp == 30 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Scrubber_IV.lua#L17) Click, Dust |
| event\_waypoint\_arrive · 18 | e.wp == 42 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Scrubber_IV.lua#L19) Click, Dust |

## T00199

**Silox Azrix** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Silox_Azrix.lua)

NPC candidates 55006

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Silox_Azrix.lua#L5) Maybe, meditations', important, somewhere, crooked, gives · greeting, question · variable |
| event\_trade · 11 | Gleaming Unicorn Horn #20694 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Silox_Azrix.lua#L12) Something, cleansing, emanating, existence, gripped, stretch · standing, question • QuestReward Cleansed Spirit of Faydwer #20697 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00200

**Soulbinder Toglonoit** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Soulbinder_Toglonoit.lua)

NPC candidates 55152

**Inputs** · hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Soulbinder_Toglonoit.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Soulbinder_Toglonoit.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00201

**Tergon Brenclog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua)

NPC candidates 55133

**Inputs** · hail / help / too superior / further tasks / travel abroad / defector / pirates of gunthak / elemental grimoire / personal spellbook

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L5) \[Help Tergon / too superior\] · Tergon, pretending, superior, upstart, assist, mettle · question |
| event\_say · 6>7 | e.message:findi("help") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L8) Succeed, Fail, Steamfont, Mountains, Bugglegupp, Iron, Pellet, Kill, knowledge, youngster, yourself, embrace, attack · request, hunt, directions, conflict |
| event\_say · 6>9 | e.message:findi("help") → player:GetFaction(NPC) == 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L10) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 6>11 | e.message:findi("help") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L12) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_say · 14 | e.message:findi("too superior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L15) arrogance, forgive, majesty, rotting, excuse |
| event\_say · 16>17 | e.message:findi("further tasks") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L18) \[travel abroad\] · Freeport, battlefield, experience, formidable, magicians, opponents · directions · variable |
| event\_say · 16>19 | e.message:findi("further tasks") → player:GetFaction(NPC) == 5 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L20) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 16>21 | e.message:findi("further tasks") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L22) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_say · 24>25 | e.message:findi("travel abroad") → player:GetFactionValue(NPC) \>= 100 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L26) \[personal spellbook\] · Freeport, Academy, Arcane, Science, Retlon, Hand, Master, Dooly, Jonkers, spellbook, alliance, personal, brother, closely · directions • SummonCursorItem A Sealed Letter #18887 |
| event\_say · 24>28 | e.message:findi("travel abroad") → player:GetFaction(NPC) == 5 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L29) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 24>30 | e.message:findi("travel abroad") → otherwise | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L31) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_say · 33>34 | e.message:findi("defector") → player:GetFactionValue(NPC) \>= 100 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L35) \[Pirates of Gunthak / Elemental Grimoire\] · Toko, Binlittle, Pirates, Gunthak, Elemental, Grimoire, destroyed, magician, secrets, forces, joined · request, directions |
| event\_say · 33>36 | e.message:findi("defector") → player:GetFaction(NPC) == 5 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L37) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 33>38 | e.message:findi("defector") → otherwise | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L39) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_say · 41 | e.message:findi("pirates of gunthak") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L42) Pirates, Gunthak, Gulf, Ocean, Tears, operating, territory, southern, leagues, though |
| event\_say · 43>44 | e.message:findi("elemental grimoire") → player:GetFactionValue(NPC) \>= 0 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L45) Elemental, Grimoire, techniques, knowledge, spellbook, contains, research |
| event\_say · 43>46 | e.message:findi("elemental grimoire") → otherwise | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L47) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_say · 49>50 | e.message:findi("personal spellbook") → player:GetFactionValue(NPC) \>= 100 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L51) Retlon, impossible, important, magically, spellbook, brother |
| event\_say · 49>52 | e.message:findi("personal spellbook") → player:GetFaction(NPC) == 5 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L53) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 49>54 | e.message:findi("personal spellbook") → otherwise | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L55) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_trade · 62 | player:GetFactionValue(NPC) \>= 100 and Iron Pellet #13333 | [L63 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L63) \[Further tasks\] · Further, assistance, greatness, achieved, requires, survived · request • Faction Eldritch Collective #245 15 • Faction Dark Reflection #238 -2 • Faction The Dead #239 -1 • Faction Gem Choppers #255 2 • Faction King Ak\`Anon #333 2 • QuestReward pool Spell: Elementaling: Air #15400 \| Spell: Elementaling: Earth #15397 \| Spell: Elementaling: Fire #15399 \| Spell: Elementaling: Water #15398 \| Spell: Elementalkin: Air #15317 \| Spell: Elementalkin: Earth #15058 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · 70 | player:GetFactionValue(NPC) \>= 100 and Tergon's Spellbook #13387 | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L71) \[defector\] · spellbook, defector, returned, expect, larger • Faction Eldritch Collective #245 10 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • QuestReward Spell: Elementaling: Fire #15399 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · 78 | player:GetFactionValue(NPC) \>= 0 and Teir\`Dal Head #13388 | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tergon_Brenclog.lua#L79) Elemental, Grimoire, techniques, knowledge, spellbook, contains, research • Faction Eldritch Collective #245 20 • Faction Dark Reflection #238 -3 • Faction The Dead #239 -1 • Faction Gem Choppers #255 3 • Faction King Ak\`Anon #333 3 • QuestReward Elemental Grimoire #17502 · XP 300 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00202

**Tilkzog Mournunder** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua)

NPC candidates 55026

**Inputs** · silk thread / hail / staff of dark reflections / durable clothing / components / plague sorcerer boots / plague sorcerer cap / plague sorcerer gloves / plague sorcerer pantaloons / plague sorcerer robe / plague sorcerer sleeves / plague sorcerer wristband

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("silk thread") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L5) 2, spiderling, tailoring, combine, create, inside |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L7) \[durable clothing / staff of dark reflections\] · Tilkzog, Mournunder, Necromancer, Dark, Reflection, Plague, Bringer, necromancers, reflections, adequately, enchanters, magicians · request, greeting · variable |
| event\_say · 8 | e.message:findi("staff of dark reflections") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L9) Dark, Reflection, Anon, Steamfont, Mountains, Eldrich, Collective, Winex, Kloktik, Deep, Muses, Bertoxxulous, Seek, Winex's · request, hunt, directions |
| event\_say · 10 | e.message:findi("durable clothing") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L11) \[components\] · Bertoxxulous, Plague, Bringer, Dark, Reflection, Forces, Norrath, Anon, However, misunderstood, destruction, components, enlightens, privileged · request, conflict |
| event\_say · 12 | e.message:findi("components") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L13) \[plague sorcerer cap / plague sorcerer wristband / plague sorcerer gloves / plague sorcerer boots / plague sorcerer sleeves / plague sorcerer pantaloons / plague sorcerer robe\] · Curing, Kit, components, pantaloons, depending, fabricate, wristband · question • SummonCursorItem Curing Kit #17125 |
| event\_say · 15 | e.message:findi("plague sorcerer boots") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L16) \[silk thread\] · Plague, Sorcerer, Boots, Curing, Kit, Tattered, Boot, Pattern, components, drakeling, necessary, combine, require • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 18 | e.message:findi("plague sorcerer cap") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L19) \[silk thread\] · Plague, Sorcerer, Cap, Curing, Kit, Tattered, Pattern, components, drakeling, necessary, combine, grikbar • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 21 | e.message:findi("plague sorcerer gloves") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L22) \[silk thread\] · Plague, Sorcerer, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, drakeling, necessary, combine, recluse • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 24 | e.message:findi("plague sorcerer pantaloons") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L25) \[silk thread\] · Plague, Sorcerer, Pantaloons, Curing, Kit, Tattered, Pant, Pattern, components, necessary, combine, recluse, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 27 | e.message:findi("plague sorcerer robe") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L28) \[silk thread\] · Plague, Sorcerer, Robe, Curing, Kit, Tattered, Tunic, Pattern, components, necessary, combine, recluse, require • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 30 | e.message:findi("plague sorcerer sleeves") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L31) \[silk thread\] · Plague, Sorcerer, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, recluse, require • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 33 | e.message:findi("plague sorcerer wristband") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L34) \[silk thread\] · Plague, Sorcerer, Wristband, Curing, Kit, Tattered, Pattern, components, drakeling, necessary, combine, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_trade · 41 | Winex's Staff #10994 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tilkzog_Mournunder.lua#L42) Dark, Reflection, Rough, Hewn, Staff, Harpies, Eye, Pristine, Ebon, Drakeling, Scales, Clockwork, eliminated, finishing · request • Faction Dark Reflection #238 10 • Faction Eldritch Collective #245 -1 • Faction Gem Choppers #255 -1 • Faction Deepmuses #240 -1 • QuestReward Rough Dark Reflection Staff #10999 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00203

**Tobon Starpyre** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tobon_Starpyre.lua)

NPC candidates 55130

**Inputs** · hail / joined the Eldritch Collective / merely curious / go on a little mission / yendar

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tobon_Starpyre.lua#L3) \[joined the Eldritch Collective / merely curious\] · Its, Eldritch, Collective, tinkering, interest, circles, curious, joined · question |
| event\_say · 4 | e.message:findi("joined the Eldritch Collective") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tobon_Starpyre.lua#L5) \[go on a little mission\] · studying, mission, little, busy · question |
| event\_say · 6 | e.message:findi("merely curious") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tobon_Starpyre.lua#L7) knowledge, members, within, among, halls · directions |
| event\_say · 8 | e.message:findi("go on a little mission") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tobon_Starpyre.lua#L9) \[spare telescope lens\] · Fabulous, Anon, Fire, Bolt, Fingers, Meant, observers, telescope, ak'anon, outside, skilled · request, gratitude • SummonCursorItem A List #18868 |
| event\_say · 11 | e.message:findi("yendar") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tobon_Starpyre.lua#L12) Used, Eldritch, Collective, Observers, Went, Became, Innoruuk, Teir, Dal, Stays, Mother, Anon, Steamfonts, obsessed · standing |
| event\_trade · 18 | Registration Letter #18774 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tobon_Starpyre.lua#L19) Tobon, Starpyre, Master, Wizard, Library, Mechanimagica, Study, welcome, friend, skills, pride, proud · greeting • Faction Eldritch Collective #245 100 • Faction Dark Reflection #238 -15 • Faction The Dead #239 -5 • Faction Gem Choppers #255 15 • Faction King Ak\`Anon #333 15 • QuestReward Soot Stained Gold Robe\* #13523 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 26 | A Telescope Lens #13275 + A Telescope Lens #13276 + A Telescope Lens #13277 + A Telescope Lens #13279 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Tobon_Starpyre.lua#L27) Besides, encountered, completed, grateful, troubles, mission · gratitude • QuestReward pool Spell: Column of Frost #15380 \| Spell: Fire Bolt #15477 \| Spell: Shock of Ice #15656 · XP 500 · coin math.random(0,5)c math.random(0,5)s math.random(0,5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00204

**Vaenor Husga** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Vaenor_Husga.lua)

NPC candidates 55123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Old Folded Letter #18702 | Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • QuestReward Dark Gold Felt Robe\* #13524 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00205

**Velena Corgtec** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Velena_Corgtec.lua)

NPC candidates 55119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Old Folded Letter #18704 | Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • QuestReward Dark Gold Felt Robe\* #13524 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00206

**Welno Tanboots** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanboots.lua)

NPC candidates 55008

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanboots.lua#L4) Welno, Tanboots, Assassin, Akanon, prospects, younger, myself, pride, rogue · greeting · variable |
| event\_trade · 10 | A note #18776 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanboots.lua#L11) Anyway, Anon's, orgainzation, underworld, ak'anon's, welcome, hidden · greeting, trade · variable • Faction Deepmuses #240 100 • Faction Merchants of Ak\`Anon #288 15 • Faction Gem Choppers #255 15 • Faction Dark Reflection #238 -15 • QuestReward Scuffed Tunic\* #13519 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00207

**Welno Tanlonikan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua)

NPC candidates 55347

**Inputs** · hail / tasks / recipes / boots / bracer / coif / gloves / leggings / sleeves / tunic / favor / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L5) \[tasks\] · Welno, Tanlonikan, Assassin, Akanon, prospects, training, younger, myself, gnome · greeting · variable |
| event\_say · 6 | e.message:findi("tasks") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L7) \[recipes\] · Rogue, Akanon, However, components, fashioned, necessary, material, patterns |
| event\_say · 8 | e.message:findi("recipes") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L9) \[Coifs / Bracers / Sleeves / Boots / Leggings / Gloves / Tunic\] · Chainmail, Shadowwalker, Coifs, Bracers, Sleeves, Boots, Leggings, Gloves, Tunic, components, collected, necessary, whichever, material • SummonCursorItem Welnos Assembly Kit #17254 |
| event\_say · 11 | e.message:findi("boots") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L12) Steamfont, Mountains, 3, Bricks, Crude, Bronze, 1, Yellow, Reculse, Silk, 2, Spiderling, Eyes, Mead · variable • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 14 | e.message:findi("bracer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L15) 1, Brick, Crude, Bronze, Runaway, Clockwork, Motor, Infected, Rat, Liver, Bandage, Shadowwalkers, Chainmail, Bracer · variable • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 17 | e.message:findi("coif") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L18) While, 2, Bricks, Crude, Bronze, 1, Rat, Meat, Grikbar, Kobold, Fur, Throwing, Knife, Shadowwalkers • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 20 | e.message:findi("gloves") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L21) 3, Bricks, Crude, Bronze, 1, Yellow, Reculse, Silk, Brownie, Leg, 2, Spider, Legs, Shadowwalkers · question • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 23 | e.message:findi("leggings") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L24) 4, Bricks, Crude, Bronze, 1, Kobold, Tooth, Plague, Rat, Tail, Bottle, Torn, Cloak, Faerron • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 26 | e.message:findi("sleeves") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L27) Having, 2, Bricks, Crude, Bronze, Brownie, Brains, 1, Young, Ebon, Drake, Wing, Shadowwalkers, Chainmail • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 29 | e.message:findi("tunic") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L30) \[favor\] · 5, Bricks, Crude, Bronze, 1, Minotaur, Scalp, Brownie, Parts, Runaway, Clockwork, Motor, Swirling, Mist • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 32 | e.message:findi("favor") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L33) \[collect\] · constructing, prototype, collect, daggers, working · request, question |
| event\_say · 34 | e.message:findi("collect") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L35) Excellent, 2, Minotaur, Scalps, Mountain, Lion, Jawbones, return, done, seek · request, directions |
| event\_trade · 41 | A note #18776 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L42) Anyway, Anon's, orgainzation, underworld, ak'anon's, welcome, hidden · greeting, trade · variable • Faction Deepmuses #240 100 • Faction Merchants of Ak\`Anon #288 15 • Faction Gem Choppers #255 15 • Faction Dark Reflection #238 -15 • QuestReward Scuffed Tunic\* #13519 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 48 | Minotaur Scalp #9108 + Minotaur Scalp #9108 + Mountain Lion Jawbone #9109 + Mountain Lion Jawbone #9109 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Welno_Tanlonikan.lua#L49) promised, dagger · variable • QuestReward Gemmed Shadowwalkers Dagger #9110 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00208

**Windlebeck Tobokog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Windlebeck_Tobokog.lua)

NPC candidates 55025

**Inputs** · plague warrior helm / plague warrior bracer / plague warrior gauntlets / plague warrior boots / plague warrior vambraces / plague warrior greaves / plague warrior breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("plague warrior helm") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Windlebeck_Tobokog.lua#L3) Plague, Warrior, Helm, Water, Flask, Crude, Mold, Bronze, Ruined, Coyote, Pelt, Rebel, Clockwork, Eye • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 5 | e.message:findi("plague warrior bracer") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Windlebeck_Tobokog.lua#L6) Plague, Mail, Bracer, Water, Flask, Crude, Mold, Bronze, Ruined, Coyote, Pelt, Rebel, Clockwork, Wrist • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 8 | e.message:findi("plague warrior gauntlets") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Windlebeck_Tobokog.lua#L9) Plague, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Bronze, Ruined, Coyote, Pelt, Rebel, Clockwork, Hand • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 11 | e.message:findi("plague warrior boots") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Windlebeck_Tobokog.lua#L12) Plague, Mail, Boots, Water, Flask, Boot, Mold, Crude, Bronze, Ruined, Coyote, Pelts, Rebel, Clockwork • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 14 | e.message:findi("plague warrior vambraces") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Windlebeck_Tobokog.lua#L15) Plague, Vambraces, Water, Flask, Crude, Vambrace, Mold, Bronze, Low, Quality, Coyote, Pelt, Rebel, Clockwork • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 17 | e.message:findi("plague warrior greaves") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Windlebeck_Tobokog.lua#L18) Plague, Greaves, Water, Flask, Crude, Mold, Bronze, Low, Quality, Coyote, Pelts, Rebel, Clockwork, Leg • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 20 | e.message:findi("plague warrior breastplate") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Windlebeck_Tobokog.lua#L21) Plague, Breastplate, Water, Flask, Crude, Mold, Bronze, Coyote, Pelt, Rebel, Clockwork, Chest, Plate, Back • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_trade · 29 | Parchment to Windlebeck #10986 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Windlebeck_Tobokog.lua#L30) \[plague warrior helm / plague warrior bracer / plague warrior gauntlets / plague warrior boots / plague warrior vambraces / plague warrior greaves / plague warrior breastplate\] · Naygog's, Naygog, Plague, Warrior, Armor, breastplate, assembling, components, according, assembled · greeting · variable • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00209

**Wuggan Azusphere** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Wuggan_Azusphere.lua)

NPC candidates 55134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Registration Letter #18772 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Wuggan_Azusphere.lua#L4) Library, Mechanimagica, Master, Magician, Wuggan, Azusphere, summoning, welcome, guild, proud, teach · greeting • Faction Eldritch Collective #245 100 • Faction Dark Reflection #238 -15 • Faction The Dead #239 -5 • Faction Gem Choppers #255 15 • Faction King Ak\`Anon #333 15 • QuestReward Dusty Gold Robe\* #13521 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00210

**Xalirilan Zarinokosalio** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua)

NPC candidates 55015

**Inputs** · hail / initiate / training / important components / trousers / sleeves / sandals / robe / gloves / final tasks / seek out the stolen tome pages / cap / bracer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L3) \[initiates / young initiate of the Eldritch Collective\] · Its, Eldritch, Collective, currently, initiates, initiate, prepared, special · question |
| event\_say · 4 | e.message:findi("initiate") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L5) \[training\] · Excellent, Collective, interested, understand, knowledge, initiate, training |
| event\_say · 6 | e.message:findi("training") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L7) \[important components\] · Eldritch, Collective, 2, Tinkered, Sewing, Kit, navigational, components, important, knowledge, complete · request |
| event\_say · 8 | e.message:findi("important components") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L9) \[want / Caps / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes\] · Tinkered, Sewing, Kit, Eldritch, Collective, Initiate, Armor, Caps, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes · request • SummonCursorItem Tinkered Sewing Kit #17256 |
| event\_say · 11 | e.message:findi("trousers") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L12) 4, Grikbar, Kobold, Scalps, 1, Aviak, Beak, Runaway, Clockwork, Motor, Cloth, Pants, Trousers, Collective • SummonCursorItem An Enchanted Trousers Pattern #22587 |
| event\_say · 14 | e.message:findi("sleeves") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L15) 2, Grikbar, Kobold, Scalps, Coyote, Skulls, Cloth, Sleeves, Collective, Initiate, important, assembly, material, combine • SummonCursorItem An Enchanted Sleeves Pattern #22586 |
| event\_say · 17 | e.message:findi("sandals") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L18) Sandals, 3, Grikbar, Kobold, Scalps, 1, Tooth, 2, Harpy, Wings, Russet, Oxide, Cloth, Collective • SummonCursorItem An Enchanted Sandals Pattern #22585 |
| event\_say · 20 | e.message:findi("robe") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L21) \[final tasks\] · 5, Grikbar, Kobold, Scalps, 1, Young, Ebon, Drake, Bile, Brownie, Brain, Diseased, Bone, Marrow · request • SummonCursorItem An Enchanted Robe Pattern #22589 |
| event\_say · 23 | e.message:findi("gloves") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L24) Its, 3, Grikbar, Kobold, Scalps, 1, Fur, Giant, Rat, Pelt, Ear, Brownie, Leg, Gloves • SummonCursorItem An Enchanted Gloves Pattern #22588 |
| event\_say · 26 | e.message:findi("final tasks") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L27) \[seek out the stolen tome pages\] · Rivervale, Gorge, King, Xorbb, 4, unfortunately, pickpockets, councilmen, excavating, presented · request, directions, question |
| event\_say · 28 | e.message:findi("seek out the stolen tome pages") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L29) Dark, Reflection, adventuring, understand, necessary, partners, retrieve · warning, standing |
| event\_say · 30 | e.message:findi("cap") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L31) Eldritch, Collective, 2, Grikbar, Kobold, Scalps, 1, Mountain, Lion, Pelt, Wolf, Meat, Cloth, Cap • SummonCursorItem An Enchanted Cap Pattern #22583 |
| event\_say · 33 | e.message:findi("bracer") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L34) Bracers, Celebus, 1, Grikbar, Kobold, Scalps, Plague, Rat, Tail, Minotaur, Scalp, Cloth, Wristband, Bracer • SummonCursorItem An Enchanted Bracer Pattern #22584 |
| event\_trade · 41 | An Ancient Tome Insert pg1 #9116 + An Ancient Tome Insert pg2 #9117 + An Ancient Tome Insert pg3 #9118 + An Ancient Tome Insert pg4 #9119 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Xalirilan_Zarinokosalio.lua#L42) Guild, Collective, Upon, incantations, furthering, officials, studying, yourself · request, standing • Faction Eldritch Collective #245 10 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • QuestReward Spellbook of the Eldritch Initiate #9120 · XP 25 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00211

**Zapho the Ancient** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Zapho_the_Ancient.lua)

NPC candidates 55151

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Zapho_the_Ancient.lua#L5) Zapho, Ancient, Realm, Heroes, Bertoxxulous, collection, illusions, recognize, creating, excuse · request, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00212

**Zenrel Ottonoggin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Zenrel_Ottonoggin.lua)

NPC candidates 55150

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akanon/Zenrel_Ottonoggin.lua#L5) Tinker's, News, World, Buy, everything, happening, ground, report, above · directions, trade · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

