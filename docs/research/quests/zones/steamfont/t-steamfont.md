# Steamfont Mountains · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a female rat](#t05048) · [a minotaur slaver](#t05049) · [Brona Frugrin](#t05024) · [Byrola Bendil](#t05025) · [Cargo Clockwork](#t05023) · [Cargo Clockwork](#t05026) · [cargo trigger](#t05050) · [Charlotte](#t05027) · [Crusader Swiftmoon](#t05028) · [diseased female rat](#t05051) · [Driver Bryggin](#t05029) · [Ennixy Frennor](#t05030) · [Feddi Dooger](#t05031) · [Fodin Frugrin](#t05032) · [Forpar Fizfla](#t05033) · [Frugo Prigdish](#t05034) · [Genda Minyte](#t05035) · [Hector the highway bandit](#t05036) · [Jerald the highway bandit](#t05037) · [Jogl Doobraugh](#t05038) · [minotaur slaver](#t05052) · [Nilit Druzlit](#t05039) · [Phiz Frugrin](#t05040) · [Renaldo the highway bandit](#t05041) · [Renux Herkanor](#t05042) · [rogue cleaner](#t05053) · [Tindo Frugrin](#t05043) · [Watchman Halv](#t05044) · [Watchman Mylz](#t05045) · [Yendar Starpyre](#t05046) · [Zondo Hyzill](#t05047)

## T05048

**a female rat** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/a_female_rat.lua)

NPC candidates 56082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Vial of Infectious Disease #10262 | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/a_female_rat.lua#L6) substance, virulent, becomes, ingests • QuestReward Empty Infectious Vial #10263 · XP 100 · coin 0c 0s 0g 0p • spawn2 a\_diseased\_female\_rat · 56003, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05049

**a minotaur slaver** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/a_minotaur_slaver.lua)

NPC candidates 56024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 5 | ran \> 98 | unique\_spawn Minotaur\_Hero · 56152, 28, 0, -1294, 1360, -103 |

## T05024

**Brona Frugrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Brona_Frugrin.lua)

NPC candidates 56114

**Inputs** · Hail / duties / evil eyes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Brona_Frugrin.lua#L5) \[duties\] · Steamfont, Mountains, adventuring, interested, becoming, observer, travels · question · variable |
| event\_say · 6>7 | e.message:findi("duties") → player:GetFaction(NPC) \<= 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Brona_Frugrin.lua#L8) \[evil eyes\] · Norrath, Say, accomplished, encountered, dimensions, enchanter, crafting · question |
| event\_say · 6>9 | e.message:findi("duties") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Brona_Frugrin.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 12>13 | e.message:findi("evil eyes") → player:GetFaction(NPC) \<= 5 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Brona_Frugrin.lua#L14) Evil, Eyes, Antonica, Eye, Borxx, Lens, Eldrich, Collective, themselves, creatures, dangerous, somewhere, tinkering · request, gratitude |
| event\_say · 12>15 | e.message:findi("evil eyes") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Brona_Frugrin.lua#L16) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 23 | player:GetFaction(NPC) \<= 5 and Evil Eye Lens #10170 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Brona_Frugrin.lua#L24) Borxx, Borxx's, Eldritch, Collective, Staff, Observers, Carry, authorized, existence, champion, research, greatly · hunt, directions, question • Faction Eldritch Collective #245 15 • Faction Dark Reflection #238 -2 • Faction The Dead #239 -1 • Faction Gem Choppers #255 2 • Faction King Ak\`Anon #333 2 • QuestReward Staff of the Observers #10171 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05025

**Byrola Bendil** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Byrola_Bendil.lua)

NPC candidates 56133

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Byrola_Bendil.lua#L3) Steamfont, Mountains, evenings, really, enjoy, fresh |

## T05023

**Cargo Clockwork** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/%23Cargo_Clockwork.lua)

NPC candidates 56009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn Driver\_Bryggin · 56005, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T05026

**Cargo Clockwork** · dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Cargo_Clockwork.lua)

NPC candidates 56105

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 6 | e.signal == 1 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Cargo_Clockwork.lua#L7) Chuga, Chug, maintenance, requires, unit |
| event\_signal · 8>9 | e.signal == 2 → qglobal\["CargoClockwork"\] == nil | set\_global "CargoClockwork", "1", 7, "H2" • start 5 |
| event\_waypoint\_depart · 22 | e.wp == 8 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Cargo_Clockwork.lua#L23) kachunk • signal Watchman\_Halv · 56155, 1 |
| event\_waypoint\_depart · 25>26 | e.wp == 10 → delivery == 0 | [L28 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Cargo_Clockwork.lua#L28) Chuga, Chug • [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Cargo_Clockwork.lua#L29) Cargo, Clockwork, chugging, comes, halt • [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Cargo_Clockwork.lua#L33) highway, robbery • unique\_spawn Hector\_the\_highway\_bandit · 56178, 0, 0, 30, -700, -109, 62 • unique\_spawn Renaldo\_the\_highway\_bandit · 56179, 0, 0, 95, -732, -108, 240 • unique\_spawn Jerald\_the\_highway\_bandit · 56180, 0, 0, 53, -615, -107, 113 |
| event\_death\_complete · - | — | signal Hector\_the\_highway\_bandit · 56178, 0 |
| event\_death\_complete · - | — | signal Renaldo\_the\_highway\_bandit · 56179, 0 |
| event\_death\_complete · - | — | signal Jerald\_the\_highway\_bandit · 56180, 0 |

## T05050

**cargo trigger** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/cargo_trigger.lua)

NPC candidates 56327

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "set", 5000 |
| event\_timer · - | — | signal Cargo\_Clockwork · 56105, 2 |
| event\_timer · - | — | stop\_timer "set" |

## T05027

**Charlotte** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Charlotte.lua)

NPC candidates 56108

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 6 | (e.signal==1) and ((NPC.X == -495) or (NPC.X == -734)) and ((NPC.Y == -154) or (NPC.Y == 114)) | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Charlotte.lua#L7) Beep |
| event\_signal · 10 | e.signal==2 | start 6 |
| event\_signal · 13 | e.signal==3 | start 7 |

## T05028

**Crusader Swiftmoon** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Crusader_Swiftmoon.lua)

NPC candidates 56150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## T05051

**diseased female rat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/diseased_female_rat.lua)

NPC candidates 56148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_young\_plague\_rat · 56086, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_young\_plague\_rat · 56086, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_young\_plague\_rat · 56086, 0, 0, NPC.X+5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_young\_plague\_rat · 56086, 0, 0, NPC.X-5, NPC.Y+5, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_young\_plague\_rat · 56086, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |

## T05029

**Driver Bryggin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Driver_Bryggin.lua)

NPC candidates 56005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 200000 |
| event\_timer · - | — | depop |

## T05030

**Ennixy Frennor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Ennixy_Frennor.lua)

NPC candidates 56131

**Inputs** · hail / hate be my guide / wormwood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Ennixy_Frennor.lua#L7) Unless, interested, possibly, yourself, gone |
| event\_say · 8 | e.message:findi("hate be my guide") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Ennixy_Frennor.lua#L9) Szorn, Koada, Dal, Kill, possession, koada'dal, mountains, allowing, arrived · hunt, standing, question |
| event\_say · 8>10 | e.message:findi("hate be my guide") → wait == 0 | set\_timer "Swiftmoon", math.random(30000, 600000) |
| event\_say · 14 | e.message:findi("wormwood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Ennixy_Frennor.lua#L15) Wormwood, You're, nevermind, valuable, wasting, alone, leave · standing, question • SummonCursorItem Sprig of Wormwood #10265 |
| event\_timer · 21 | e.timer == "Swiftmoon" | stop\_timer "Swiftmoon" • unique\_spawn Crusader\_Swiftmoon · 56150, 0, 0, -836, 1385, -110, 128 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05031

**Feddi Dooger** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Feddi_Dooger.lua)

NPC candidates 56330

**Inputs** · Hail / watchmen nearby / we.\* alone

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("Hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Feddi_Dooger.lua#L4) \[Watchmen nearby / we all alone\] · Watchmen, discernible, careful, beasts, closer, easily · warning, question |
| event\_say · 2>5 | e.message:findi("Hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Feddi_Dooger.lua#L6) Meldrath, sickening, tolerate, madness, longer, sanity · directions |
| event\_say · 8>9 | e.message:findi("watchmen nearby") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Feddi_Dooger.lua#L10) evening, bloody, happen, relief, alone · question |
| event\_say · 8>11 | e.message:findi("watchmen nearby") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Feddi_Dooger.lua#L12) Meldrath, sickening, tolerate, madness, longer, sanity · directions |
| event\_say · 14>15 | e.message:findi("we.\* alone") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Feddi_Dooger.lua#L16) Hunhuhuh, always, beasts, closer • attack player.Name |
| event\_say · 14>18 | e.message:findi("we.\* alone") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Feddi_Dooger.lua#L19) Meldrath, sickening, tolerate, madness, longer, sanity · directions |

## T05032

**Fodin Frugrin** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Fodin_Frugrin.lua)

NPC candidates 56117

**Inputs** · hail / who / larkon sent me / lens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Fodin_Frugrin.lua#L11) Somewhere, concentrate, technology, adventure, sparkling, darkness · greeting, question · variable |
| event\_say · 12 | e.message:findi("who") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Fodin_Frugrin.lua#L13) Fodin, Frugin, Library, Mechanimagica, observer |
| event\_say · 14>15 | e.message:findi("larkon sent me") → player:GetFaction(NPC) \<= 4 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Fodin_Frugrin.lua#L16) Hop, Abbey, Deep, Musing, Larkon, diseased, infected, poisoned, yourself, another · request, hunt, directions, question • SummonCursorItem Air Tight Box #17923 |
| event\_say · 14>18 | e.message:findi("larkon sent me") → player:GetFaction(NPC) == 5 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Fodin_Frugrin.lua#L19) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 14>20 | e.message:findi("larkon sent me") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Fodin_Frugrin.lua#L21) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_say · 23>24 | e.message:findi("lens") → player:GetFaction(NPC) \<= 4 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Fodin_Frugrin.lua#L25) Spare, Telescopic, Lens, Careful, friend, spares, sorry, rare, wait · warning, question • SummonCursorItem A Telescope Lens #13277 |
| event\_say · 23>27 | e.message:findi("lens") → player:GetFaction(NPC) == 5 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Fodin_Frugrin.lua#L28) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 23>29 | e.message:findi("lens") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Fodin_Frugrin.lua#L30) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |

## T05033

**Forpar Fizfla** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Forpar_Fizfla.lua)

NPC candidates 56130

**Inputs** · hail / mystical instrument / components / next pieces / to go

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Forpar_Fizfla.lua#L11) filthy, beast, germs, pesky · variable |
| event\_say · 12 | e.message:findi("mystical instrument") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Forpar_Fizfla.lua#L13) instruments, components, instrument, building, mystical · request, directions |
| event\_say · 14 | e.message:findi("components") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Forpar_Fizfla.lua#L15) lycanthrope, instrument, petrified, amalgyms, backbone · request |
| event\_say · 16 | e.message:findi("next pieces") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Forpar_Fizfla.lua#L17) unbreakable, instrument, possible, together, special · request |
| event\_say · 18 | e.message:findi("to go") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Forpar_Fizfla.lua#L19) Kunark, missing, somehow, strings, dragon, finish · request |
| event\_trade · 25 | Note to Forpar Fizfla #20378 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Forpar_Fizfla.lua#L26) \[mystical instrument\] · Vedico, instrument, mystical, another, special, hope · request, question • QuestReward Forpar's Note to Himself #20380 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Forpar's Note to Himself #20380 + Kedge Backbone #20524 + Petrified Werewolf Skull #20525 + Amygdalan Tendril #5520 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Forpar_Fizfla.lua#L29) Wow, Forpar, handing, looking, minutes, rambles, didn't · request, question · variable • QuestReward Mystical Lute Head #20535 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 31 | White Dragon Scales #11602 + Red Dragon Scales #11622 + Metal Bits #16905 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Forpar_Fizfla.lua#L32) Wooooooo, Forpar, Eventually, wonderful, looking, several, strange, gather · request · variable • QuestReward Mystical Lute Body #20536 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Mystical Lute Head #20535 + Mystical Lute Body #20536 + Undead Dragongut Strings #20526 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Forpar_Fizfla.lua#L35) Goodness, Forpar, mountaintops, wonderful, creation, greatest, lifelong · directions, gratitude · variable • QuestReward Mystical Lute #20538 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05034

**Frugo Prigdish** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Frugo_Prigdish.lua)

NPC candidates 56113

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Frugo_Prigdish.lua#L3) dangerous, windmills, snatched, careful, slavers · warning, greeting |

## T05035

**Genda Minyte** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Genda_Minyte.lua)

NPC candidates 56134

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Genda_Minyte.lua#L3) Isn't, beautiful, gaze, love · greeting, question |

## T05036

**Hector the highway bandit** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Hector_the_highway_bandit.lua)

NPC candidates 56178

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Hector_the_highway_bandit.lua#L6) Victory |
| event\_signal · - | — | depop |

## T05037

**Jerald the highway bandit** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Jerald_the_highway_bandit.lua)

NPC candidates 56180

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Jerald_the_highway_bandit.lua#L6) tonight |
| event\_signal · - | — | depop |

## T05038

**Jogl Doobraugh** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Jogl_Doobraugh.lua)

NPC candidates 56109

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Jogl_Doobraugh.lua#L3) Hellooo, Jogl, Eldrithch, Collective, Charlotte, Pay, engineer, attack, master, unless, won't · trade, conflict • signal Charlotte · 56108, 1 |
| event\_waypoint\_arrive · 9 | e.wp == 12 | signal Charlotte · 56108, 2 |
| event\_waypoint\_arrive · 12 | e.wp == 18 | signal Charlotte · 56108, 3 |
| event\_trade · 19 | Blackbox XXVIIC #13209 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Jogl_Doobraugh.lua#L20) Hmmm, Drekon, Vebnebber, Gemchoppers, Hall, in-house, merchant, duty, file, logs · request, standing • Faction Eldritch Collective #245 5 • Faction King Ak\`Anon #333 1 • Faction Gem Choppers #255 1 • Faction Meldrath #287 -1 • Faction The Dead #239 -1 • QuestReward pool A Daily Log #18837 \| A Daily Log #18838 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05052

**minotaur slaver** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/minotaur_slaver.lua)

NPC candidates 56317

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 5 | ran \> 99 | unique\_spawn Minotaur\_Hero · 56152, 28, 0, -1294, 1360, -103 |

## T05039

**Nilit Druzlit** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Nilit_Druzlit.lua)

NPC candidates 56132

**Inputs** · Hail / what creation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Nilit_Druzlit.lua#L3) \[creation\] · Talk, Destroy, creation, whatever, running, parts, keep · hunt, question |
| event\_say · 4 | e.message:findi("what creation") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Nilit_Druzlit.lua#L5) Bah, Nilit's, Anon, attacking, clockwork, ak'anon, destroy, started · hunt, question |

## T05040

**Phiz Frugrin** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Phiz_Frugrin.lua)

NPC candidates 56115

**Inputs** · Hail / lens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("Hail") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Phiz_Frugrin.lua#L10) friend, meet · greeting |
| event\_say · 11>12 | e.message:findi("lens") → player:GetFaction(NPC) \<= 4 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Phiz_Frugrin.lua#L13) Lenses, dropped, quickly, little, stolen, rogue · directions • SummonCursorItem A Filthy Towel #18867 |
| event\_say · 11>15 | e.message:findi("lens") → player:GetFaction(NPC) == 5 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Phiz_Frugrin.lua#L16) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 11>17 | e.message:findi("lens") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Phiz_Frugrin.lua#L18) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |

## T05041

**Renaldo the highway bandit** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Renaldo_the_highway_bandit.lua)

NPC candidates 56179

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Renaldo_the_highway_bandit.lua#L6) belong, servos |
| event\_signal · - | — | depop |

## T05042

**Renux Herkanor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Renux_Herkanor.lua)

NPC candidates 56172

**Inputs** · hail / highpass hold

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Renux_Herkanor.lua#L5) Father, Hanns, Stanos, important, parchment, trouble, didn't, expect · directions, question |
| event\_say · 6 | e.message:findi("highpass hold") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Renux_Herkanor.lua#L7) Excellent, Stanos, Can't, another, however, warning, live, meet · warning, question • attack player.Name |
| event\_death\_complete · - | — | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Renux_Herkanor.lua#L13) Hanns, Father, always, tried, hell, love, save |

## T05053

**rogue cleaner** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/rogue_cleaner.lua)

NPC candidates 56104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/rogue_cleaner.lua#L8) revealing, extends, clicks, ground, slides |

## T05043

**Tindo Frugrin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Tindo_Frugrin.lua)

NPC candidates 56116

**Inputs** · Hail / lens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("Hail") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Tindo_Frugrin.lua#L10) Tindo, Frugrin, Eldritch, Collective, observer, face · greeting |
| event\_say · 11>12 | e.message:findi("lens") → player:GetFaction(NPC) \<= 4 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Tindo_Frugrin.lua#L13) Bidl, Frugrin, Kelethin, observation, brother, holding, problem, forest |
| event\_say · 11>14 | e.message:findi("lens") → player:GetFaction(NPC) == 5 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Tindo_Frugrin.lua#L15) Library, Mechanimagica, Professor, Theardor, membership, returning, fetching, minotaur, revealed |
| event\_say · 11>16 | e.message:findi("lens") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Tindo_Frugrin.lua#L17) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |

## T05044

**Watchman Halv** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Watchman_Halv.lua)

NPC candidates 56155

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Watchman_Halv.lua#L7) clockwork, glorious, machine, cargo |
| event\_signal · - | — | signal Cargo\_Clockwork · 56105, 1 |

## T05045

**Watchman Mylz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Watchman_Mylz.lua)

NPC candidates 56107

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Watchman_Mylz.lua#L3) windmills, inside, guard, worry, rest · greeting |

## T05046

**Yendar Starpyre** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Yendar_Starpyre.lua)

NPC candidates 56012

**Inputs** · hail / translate / key / book of souls / Eldreth sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Yendar_Starpyre.lua#L6) isolation, traveler, instead, seeking, chance · greeting |
| event\_say · 7 | e.message:findi("translate") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Yendar_Starpyre.lua#L8) Eder, Teir, Dal, translate, teir'dal, written, likely, happy |
| event\_say · 9 | e.message:findi("key") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Yendar_Starpyre.lua#L10) Plane, Hate, Innoruuk, Book, Souls, minions, called, dwell, tome |
| event\_say · 11 | e.message:findi("book of souls") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Yendar_Starpyre.lua#L12) Book, Souls, Innoruuk, Maestro, Rancor, non-detection, practitioner, experienced, translation, chronicles · request, question · variable |
| event\_say · 13 | e.message:findi("Eldreth sent me") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Yendar_Starpyre.lua#L14) Eldreth, Erudite, rather, shabby, dealt, past · question |
| event\_trade · 21 | Scribbled Parchment #28053 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Yendar_Starpyre.lua#L22) High, Priesthood, Innoruuk, challenge, language, written, indeed, unlock · request • QuestReward Tattered Parchment #28055 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Tattered Parchment #28055 + Book of Souls #28016 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Yendar_Starpyre.lua#L25) Aha, Translated, Best, understand, described, fiendish, involved, recorded · request, standing · variable • unique\_spawn Renux\_Herkanor · 56172, 0, 0, NPC.X-10, NPC.Y+10, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05047

**Zondo Hyzill** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Zondo_Hyzill.lua)

NPC candidates 56106

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/steamfont/Zondo_Hyzill.lua#L3) Glad, Cargo, Clockwork, marvelous, meet · question |

