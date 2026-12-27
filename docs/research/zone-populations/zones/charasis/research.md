# The Howling Stones · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Use the four wings as separate camp boundaries. Preserve the waypoint Z across ramps and pits. Check a placeholder against its own group before treating another wing as a trigger.

## Evidence comparison

154 of 246 TAKP points have a ProjectEQ position within five units. ProjectEQ has 227 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 3 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/howlingstones.html) has a text date of 02/10/01. The roster comparison found 12 notable labels. All matched at least loosely by name.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| a crypt wurm | takp:g105168 | stationaryPlaceholder | 1 | 20 | a bile sentient ×20, the Spectre Sepulcher ×20, pulsating bile ×20, a crypt golem ×20 |
| a crypt wurm | takp:g105164 | stationaryPlaceholder | 1 | 20 | a bile sentient ×20, the Spectre Sepulcher ×20, pulsating bile ×20, a crypt golem ×20 |
| Drusella Sathir | takp:g222824 | fixed | 1 | 100 | — |
| Mortiferous Protector | takp:g222826 | stationaryPlaceholder | 1 | 14 | a helot spirit ×30, an undertaker skeleton ×17, the Undertaker Lord ×5, a mortiferous golem ×17, a hamal skeleton ×17 |
| Mortiferous Protector | takp:g222867 | stationaryPlaceholder | 1 | 10 | a howling spectre ×10, reanimated plaguebone ×10, an undertaker skeleton ×10, a sepulcher skeleton ×10, hexbone skeleton ×10, a helot spectre ×10, elementalbone skeleton ×10, a mortiferous golem ×10, a helot skeleton ×10 |
| Mortiferous Protector | takp:g222825 | stationaryPlaceholder | 1 | 25 | a mortiferous golem ×75 |
| the Spectre Spirtualist | takp:g222827 | stationaryPlaceholder | 1 | 25 | a bile golem ×25, a mortiferous golem ×25, a helot skeleton ×25 |
| the Golem Master | takp:g222830 | stationaryPlaceholder | 4 | 20 | a pyre golem ×80 |
| the Crypt Keeper | takp:g222831 | stationaryPlaceholder | 1 | 20 | a sepulcher skeleton ×20, a pyre golem ×20, a bile golem ×20, an undead oblation ×20 |
| a bile sentient | takp:g105168 | stationaryPlaceholder | 1 | 20 | a crypt wurm ×20, the Spectre Sepulcher ×20, pulsating bile ×20, a crypt golem ×20 |
| a bile sentient | takp:g105164 | stationaryPlaceholder | 1 | 20 | a crypt wurm ×20, the Spectre Sepulcher ×20, pulsating bile ×20, a crypt golem ×20 |
| a Crypt Spectre | takp:g105063 | stationaryPlaceholder | 1 | 16 | the Skeleton Sepulcher ×16, embalming fluid ×16, a skeletal watchman ×52 |
| a Crypt Spectre | takp:g105064 | stationaryPlaceholder | 1 | 16 | the Skeleton Sepulcher ×16, embalming fluid ×16, a skeletal watchman ×52 |
| a Crypt Spectre | takp:g105169 | stationaryPlaceholder | 1 | 15 | the Crypt Feaster ×15, embalming fluid ×15, a crypt guardian ×15, a skeletal watchman ×40 |
| a Crypt Spectre | takp:g105179 | stationaryPlaceholder | 1 | 19.69 | embalming fluid ×25, a crypt guardian ×25, a skeletal watchman ×52 |
| the Undertaker Lord | takp:g222826 | stationaryPlaceholder | 1 | 5 | Mortiferous Protector ×14, a helot spirit ×30, an undertaker skeleton ×17, a mortiferous golem ×17, a hamal skeleton ×17 |
| the Skeleton Sepulcher | takp:g105063 | stationaryPlaceholder | 1 | 16 | a Crypt Spectre ×16, embalming fluid ×16, a skeletal watchman ×52 |
| the Skeleton Sepulcher | takp:g105064 | stationaryPlaceholder | 1 | 16 | a Crypt Spectre ×16, embalming fluid ×16, a skeletal watchman ×52 |
| embalming fluid | takp:g105063 | stationaryPlaceholder | 1 | 16 | a Crypt Spectre ×16, the Skeleton Sepulcher ×16, a skeletal watchman ×52 |
| embalming fluid | takp:g105064 | stationaryPlaceholder | 1 | 16 | a Crypt Spectre ×16, the Skeleton Sepulcher ×16, a skeletal watchman ×52 |
| embalming fluid | takp:g105169 | stationaryPlaceholder | 1 | 15 | the Crypt Feaster ×15, a Crypt Spectre ×15, a crypt guardian ×15, a skeletal watchman ×40 |
| embalming fluid | takp:g105179 | stationaryPlaceholder | 1 | 19.69 | a Crypt Spectre ×25, a crypt guardian ×25, a skeletal watchman ×52 |
| Skeletal Procurator | takp:g105071 | stationaryPlaceholder | 1 | 50 | a sepulcher skeleton ×50 |
| the Spectre Sepulcher | takp:g105174 | stationaryPlaceholder | 1 | 25 | a lost apparition ×75 |
| the Spectre Sepulcher | takp:g105168 | stationaryPlaceholder | 1 | 20 | a crypt wurm ×20, a bile sentient ×20, pulsating bile ×20, a crypt golem ×20 |
| the Spectre Sepulcher | takp:g105164 | stationaryPlaceholder | 1 | 20 | a crypt wurm ×20, a bile sentient ×20, pulsating bile ×20, a crypt golem ×20 |
| the Spectre Sepulcher | takp:g222870 | stationaryPlaceholder | 1 | 25 | a sepulcher spectre ×75 |
| An Iksar Apparition | takp:g105112 | fixed | 1 | 100 | — |
| pulsating bile | takp:g105168 | stationaryPlaceholder | 1 | 20 | a crypt wurm ×20, a bile sentient ×20, the Spectre Sepulcher ×20, a crypt golem ×20 |
| pulsating bile | takp:g105164 | stationaryPlaceholder | 1 | 20 | a crypt wurm ×20, a bile sentient ×20, the Spectre Sepulcher ×20, a crypt golem ×20 |
| swirling goo | takp:g105166 | stationaryPlaceholder | 1 | 50 | a lost apparition ×50 |
| a crypt golem | takp:g105168 | stationaryPlaceholder | 1 | 20 | a crypt wurm ×20, a bile sentient ×20, the Spectre Sepulcher ×20, pulsating bile ×20 |
| a crypt golem | takp:g105164 | stationaryPlaceholder | 1 | 20 | a crypt wurm ×20, a bile sentient ×20, the Spectre Sepulcher ×20, pulsating bile ×20 |
| a crypt guardian | takp:g105169 | stationaryPlaceholder | 1 | 15 | the Crypt Feaster ×15, a Crypt Spectre ×15, embalming fluid ×15, a skeletal watchman ×40 |
| a crypt guardian | takp:g105179 | stationaryPlaceholder | 1 | 19.69 | a Crypt Spectre ×25, embalming fluid ×25, a skeletal watchman ×52 |
| a lost apparition | takp:g105174 | stationaryPlaceholder | 1 | 75 | the Spectre Sepulcher ×25 |
| a lost apparition | takp:g105166 | stationaryPlaceholder | 1 | 50 | swirling goo ×50 |
| a skeletal watchman | takp:g105063 | stationaryPlaceholder | 1 | 52 | a Crypt Spectre ×16, the Skeleton Sepulcher ×16, embalming fluid ×16 |
| a skeletal watchman | takp:g105064 | stationaryPlaceholder | 1 | 52 | a Crypt Spectre ×16, the Skeleton Sepulcher ×16, embalming fluid ×16 |
| a skeletal watchman | takp:g105169 | stationaryPlaceholder | 1 | 40 | the Crypt Feaster ×15, a Crypt Spectre ×15, embalming fluid ×15, a crypt guardian ×15 |
| a skeletal watchman | takp:g105179 | stationaryPlaceholder | 1 | 40.94 | a Crypt Spectre ×25, embalming fluid ×25, a crypt guardian ×25 |
| the Crypt Excavator | takp:g222865 | roamingPlaceholder | 2 | 13 | an undertaker skeleton ×12, a sepulcher skeleton ×12, hexbone skeleton ×12, a helot spectre ×12, elementalbone skeleton ×13, a hamal skeleton ×13, a helot skeleton ×13 |
| the Crypt Excavator | takp:g105245 | roamingPlaceholder | 1 | 20 | reanimated plaguebone ×20, an undertaker skeleton ×20, hexbone skeleton ×20, a hamal skeleton ×20 |
| a skeletal guardian | takp:g105247 | roamingPlaceholder | 1 | 31 | the Crypt Feaster ×5, hexbone skeleton ×32, a bottomless devourer ×32 |
| a skeletal guardian | takp:g222862 | stationaryPlaceholder | 1 | 50 | a sepulcher skeleton ×50 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- the spirit of Rile · [charasis/#Venril_Sathir.lua L2](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/%23Venril_Sathir.lua#L2) · unique_spawn · grid 0
- Vauris Sathir · [charasis/An_Iksar_Apparition.lua L6](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/An_Iksar_Apparition.lua#L6) · unique_spawn · grid 82
- an Arisen Disciple · [charasis/An_Iksar_Apparition.lua L7](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/An_Iksar_Apparition.lua#L7) · unique_spawn · grid 0
- an Arisen Priest · [charasis/An_Iksar_Apparition.lua L8](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/An_Iksar_Apparition.lua#L8) · unique_spawn · grid 0
- an Arisen Necromancer · [charasis/An_Iksar_Apparition.lua L9](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/An_Iksar_Apparition.lua#L9) · unique_spawn · grid 0
- an Arisen Acolyte · [charasis/An_Iksar_Apparition.lua L10](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/An_Iksar_Apparition.lua#L10) · unique_spawn · grid 0
- Venril Sathir · [charasis/A_Swirling_Bone_Mass.lua L7](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/A_Swirling_Bone_Mass.lua#L7) · unique_spawn · grid 0
- Rile Sathir · [charasis/A_Swirling_Bone_Mass.lua L8](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/A_Swirling_Bone_Mass.lua#L8) · unique_spawn · grid 0
- A Swirling Bone Mass · [charasis/Vauris_Sathir.lua L3](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/Vauris_Sathir.lua#L3) · unique_spawn · grid 0
- Venril Sathir · [charasis/Venril_Sathir.lua L15](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/Venril_Sathir.lua#L15) · unique_spawn · grid 0
- an Arisen Disciple · [charasis/Venril_Sathir.lua L16](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/Venril_Sathir.lua#L16) · unique_spawn · grid 0
- an Arisen Priest · [charasis/Venril_Sathir.lua L17](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/Venril_Sathir.lua#L17) · unique_spawn · grid 0
- an Arisen Necromancer · [charasis/Venril_Sathir.lua L18](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/Venril_Sathir.lua#L18) · unique_spawn · grid 0
- an Arisen Acolyte · [charasis/Venril_Sathir.lua L19](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/charasis/Venril_Sathir.lua#L19) · unique_spawn · grid 0
- Venril Sathir · [charasis/An_Iksar_Apparition.lua L7](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/charasis/An_Iksar_Apparition.lua#L7) · unique_spawn · grid 0
- an Arisen Disciple · [charasis/An_Iksar_Apparition.lua L8](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/charasis/An_Iksar_Apparition.lua#L8) · unique_spawn · grid 0
- an Arisen Priest · [charasis/An_Iksar_Apparition.lua L9](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/charasis/An_Iksar_Apparition.lua#L9) · unique_spawn · grid 0
- an Arisen Necromancer · [charasis/An_Iksar_Apparition.lua L10](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/charasis/An_Iksar_Apparition.lua#L10) · unique_spawn · grid 0
- an Arisen Acolyte · [charasis/An_Iksar_Apparition.lua L11](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/charasis/An_Iksar_Apparition.lua#L11) · unique_spawn · grid 0
- 105290 · [charasis/player.pl L87](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/charasis/player.pl#L87) · unique_spawn · grid 0
- the spirit of Rile · [charasis/Venril_Sathir.pl L2](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/charasis/Venril_Sathir.pl#L2) · unique_spawn · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 74 | patrol | 1 | 15 | -493, 0, 21.7 | 163 |
| 1 | patrol | 1 | 14 | 45, 4, 3.7 | 88 |
| 75 | patrol | 1 | 20 | -493, 9, 21.7 | 166 |
| 65 | random | 1 | 7 | -354, -97, 3.7 | 36 |
| 77 | patrol | 1 | 11 | -561, 278, 21.7 | 329 |
| 78 | patrol | 1 | 14 | -661, 279, 21.7 | 382 |
| 72 | patrol | 1 | 23 | -438, 100, 39.7 | 37 |
| 71 | patrol | 1 | 6 | -425, 123, 22.3 | 28 |
| 73 | patrol | 1 | 19 | -421, 185, 21.7 | 173 |
| 68 | patrol | 1 | 15 | -290, 126, 23.6 | 82 |
| 67 | patrol | 1 | 11 | -244, 126, 23.6 | 128 |
| 70 | patrol | 1 | 17 | -295, 74, 21.7 | 67 |
| 69 | patrol | 1 | 12 | -292, 88, 21.7 | 124 |
| 66 | patrol | 1 | 11 | -195, 24, 21.7 | 75 |
| 2 | patrol | 1 | 14 | 45, -40, 3.7 | 90 |
| 38 | patrol | 1 | 15 | 552, -43, 21.7 | 145 |
| 15 | random | 1 | 10 | -145, 0, -194.1 | 77 |
| 14 | patrol | 1 | 11 | -245, 115, -190.9 | 90 |
| 13 | random | 1 | 5 | -310, 63, -176.1 | 34 |
| 12 | random | 1 | 6 | -311, 27, -194.1 | 34 |
| 39 | patrol | 1 | 16 | 621, -136, 21.7 | 144 |
| 55 | patrol | 1 | 15 | -43, -717, 3.7 | 114 |
| 16 | patrol | 1 | 16 | -27, -10, -158.1 | 55 |
| 18 | patrol | 1 | 14 | 93, 2, -187.9 | 119 |
| 11 | patrol | 1 | 11 | -208, -81, -176 | 189 |
| 3 | patrol | 1 | 5 | -9, 288, -176.1 | 46 |
| 4 | patrol | 1 | 9 | 29, 284, -158.1 | 40 |
| 5 | patrol | 1 | 19 | 208, 281, -156.9 | 168 |
| 81 | patrol | 1 | 11 | -781, 125, 23 | 107 |
| 62 | random | 1 | 6 | -403, -336, 3.7 | 28 |
| 9 | random | 1 | 5 | -9, -381, -140.1 | 30 |
| 10 | patrol | 1 | 28 | -206, -128, -158.8 | 159 |
| 6 | patrol | 1 | 6 | 225, -115, -158.1 | 41 |
| 7 | random | 1 | 5 | 243, -24, -189 | 116 |
| 8 | random | 1 | 11 | 260, 0, -194.7 | 35 |
| 17 | patrol | 1 | 15 | -62, -81, -190.3 | 119 |
| 80 | patrol | 1 | 10 | -711, 172, 5.6 | 68 |
| 76 | patrol | 1 | 8 | -488, 256, 23.6 | 71 |
| 64 | random | 1 | 10 | -315, -365, 3.1 | 43 |
| 63 | random | 1 | 7 | -408, -386, 3.1 | 47 |
| 58 | patrol | 1 | 6 | -348, -509, 3.7 | 72 |
| 59 | patrol | 1 | 5 | -295, -540, 3.7 | 57 |
| 61 | patrol | 1 | 6 | -223, -477, 5 | 322 |
| 60 | patrol | 1 | 9 | -111, -709, 5 | 162 |
| 56 | random | 1 | 5 | -87, -764, -12.8 | 18 |
| 57 | random | 1 | 8 | -66, -746, 3.7 | 32 |
| 54 | patrol | 1 | 10 | -69, -471, 3.7 | 58 |
| 50 | random | 1 | 4 | 128, -565, 3.7 | 33 |
| 44 | patrol | 1 | 7 | -118, -367, 3.1 | 200 |
| 52 | patrol | 1 | 19 | -24, -418, 9.7 | 88 |
| 51 | patrol | 1 | 12 | -25, -421, 11 | 78 |
| 53 | patrol | 1 | 8 | 18, -401, 13.7 | 31 |
| 49 | patrol | 1 | 5 | 81, -485, 3.7 | 182 |
| 48 | patrol | 1 | 9 | 165, -349, 5 | 51 |
| 47 | patrol | 1 | 10 | 164, -281, 4.8 | 57 |
| 46 | random | 1 | 3 | 155, -229, 3.7 | 25 |
| 45 | patrol | 1 | 15 | -22, -349, 11 | 91 |
| 43 | random | 1 | 9 | -90, -269, 15.5 | 28 |
| 42 | random | 1 | 4 | -124, -277, 21.7 | 27 |
| 41 | random | 1 | 4 | 674, -49, 21.1 | 16 |
| 40 | random | 1 | 3 | 549, -21, 21.7 | 32 |
| 37 | patrol | 1 | 5 | 434, -60, 21.7 | 20 |
| 34 | random | 1 | 5 | 511, -206, 21.1 | 17 |
| 36 | patrol | 1 | 7 | 550, -82, 21.1 | 100 |
| 35 | patrol | 1 | 6 | 547, -158, 3.7 | 124 |
| 33 | random | 1 | 9 | 239, -150, 21.1 | 43 |
| 31 | patrol | 1 | 4 | 342, 0, 21.7 | 43 |
| 30 | patrol | 1 | 9 | 275, 131, 21.7 | 131 |
| 32 | patrol | 1 | 15 | 270, -241, 23 | 159 |
| 29 | patrol | 1 | 22 | 231, 144, 21.7 | 165 |
| 28 | random | 1 | 4 | 9, 635, -14.2 | 52 |
| 27 | patrol | 1 | 7 | 71, 559, -14.8 | 71 |
| 26 | patrol | 1 | 6 | 109, 563, 3.7 | 47 |
| 23 | patrol | 1 | 10 | 147, 548, 3.7 | 97 |
| 25 | random | 1 | 6 | 210, 368, 3.1 | 45 |
| 24 | patrol | 1 | 3 | 117, 247, 3.7 | 32 |
| 20 | patrol | 1 | 14 | 76, 454, 3.7 | 145 |
| 21 | patrol | 1 | 9 | 146, 339, 5 | 146 |
| 22 | patrol | 1 | 11 | 145, 387, 3.7 | 146 |
| 19 | patrol | 1 | 9 | -119, 293, 21.7 | 108 |
| 79 | random | 1 | 5 | -558, 302, 23 | 22 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — weightSum 1.
