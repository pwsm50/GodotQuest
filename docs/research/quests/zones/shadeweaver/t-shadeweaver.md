# Shadeweaver's Thicket · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Firefall Saurek](#t03932) · [Banker Karra Kai](#t03933) · [Captain Alim](#t03934) · [Captain Karim](#t03935) · [Captain Koldar](#t03936) · [Captain Tarief](#t03937) · [Elefan](#t03938) · [Faer Shahar](#t03939) · [Ferdrin](#t03940) · [Groo McManus](#t03941) · [Guard Ratha Kalah](#t03942) · [Guard Shar Aziz](#t03943) · [Guard Yuk Tuk](#t03944) · [Hymnist Omiyad](#t03945) · [Jolneg](#t03946) · [Kaza Raj](#t03947) · [Kojinn Kaa](#t03948) · [Kylfa](#t03949) · [Priestess Bast](#t03950) · [Saren Kaja](#t03951) · [Sentry Ferin](#t03952) · [Sentry Har Kalaf](#t03953) · [Sentry Kedra Kai](#t03954) · [Shekar](#t03955) · [Spiritist Karina](#t03956) · [Tiamon Aroo](#t03957) · [Trainee Amikar](#t03958) · [Trainee Bargidin](#t03959) · [Trainee Falkha](#t03960) · [Trainee Garanik](#t03961) · [Trainee Gorfik](#t03962) · [Trainee Harka](#t03963) · [Trainee Jonkar](#t03964) · [Trainee Larden](#t03965) · [Trainee Naria](#t03966) · [Trainee Paelin](#t03967) · [Trainee Parnib](#t03968) · [Trainee Sabra](#t03969)

## T03932

**A Firefall Saurek** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/A_Firefall_Saurek.lua)

NPC candidates 165222

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/A_Firefall_Saurek.lua#L3) See source |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03933

**Banker Karra Kai** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Banker_Karra_Kai.lua)

NPC candidates 165155

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Banker_Karra_Kai.lua#L3) valuables, anything, thickets, store, hunt · hunt, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03934

**Captain Alim** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Alim.lua)

NPC candidates 165154

**Inputs** · hail / forces / variety / enhance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Alim.lua#L3) \[forces\] · Beastlord, interesting, training, teaches, thicket, forces · question |
| event\_say · 4 | e.message:findi("forces") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Alim.lua#L5) \[variety\] · Saurek, enhancements, surroundings, environment, particular, different |
| event\_say · 6 | e.message:findi("variety") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Alim.lua#L7) \[enhance\] · Firefall, Saurek, Deathmaw, Tegi, Claw, Beast, especially, poisonous, shredder, threaten, uncommon · conflict |
| event\_say · 8 | e.message:findi("enhance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Alim.lua#L9) specializes, components, everything, different, creating · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03935

**Captain Karim** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua)

NPC candidates 165149

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "karim", 175000 |
| event\_timer · 8 | count == 1 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L9) Maintain, Taruun, Working, distracted, advantage, together, enemies, attack · conflict |
| event\_timer · 11 | count == 2 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L12) efficiently, companions, unarmored, leather, protect · conflict |
| event\_timer · 14 | count == 3 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L15) Try, disadvantage, strategic, location, attack, battle · conflict |
| event\_timer · 17 | count == 4 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L18) Pay, Losing, surroundings, attention, comrades, battle, behind · trade, conflict |
| event\_timer · 20 | count == 5 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L21) Remember, mystical, mutters, advice, likely, shield |
| event\_timer · 23 | count == 6 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L24) accomplished, companions, supplies, yourself, forming · request, standing |
| event\_timer · 26 | count == 7 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L27) Gor, Taku, afford, routes, supply, speak, trade |
| event\_timer · 29 | count == 8 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L30) maintain, supplies, furless, protect, steady |
| event\_timer · 32 | count == 9 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L33) equipment, enemy's, supply, short, wise |
| event\_timer · 35 | count == 10 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L36) Kick, important, balance, strike, blade, enemy • set\_timer "karim", 175000 |
| event\_say · 43 | e.message:findi("Hail") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L44) Pay, Captain, Koldar, Gor, Taku, Loda, Kai, Brigands, Shak, Dratha, earthcaller, adventurer, apparent, destroy · request, hunt, greeting, trade |
| event\_trade · 51 | Gor Taku Earthcaller's Stone #30835 + Gor Taku Earthcaller's Stone #30835 + Gor Taku Earthcaller's Stone #30835 + Gor Taku Earthcaller's Stone #30835 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Karim.lua#L52) Shak, Dratha, Alas, invaluable, convince, military, supplies, efforts · gratitude, trade · variable • Faction Guardians of Shar Vahl #1513 2 • QuestReward none · XP 5000 · coin 0c 0s 0g 5p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03936

**Captain Koldar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua)

NPC candidates 165144

**Inputs** · hail / come to help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "koldar", 150000 |
| event\_timer · 9 | count == 1 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L10) Shar, Vahl, expecting, progress, defend, things, honor |
| event\_timer · 12 | count == 2 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L13) creatures, afford, city, vile |
| event\_timer · 15 | count == 3 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L16) bloody, hearts, every, least, four · request |
| event\_timer · 18 | count == 4 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L19) responsibility, understand, protect, afford, enemy |
| event\_timer · 21 | count == 5 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L22) assisting, honorable, dishonor, someone, battle · conflict |
| event\_timer · 24 | count == 6 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L25) immediately, blacksmith, repair, spear, rust · directions, question |
| event\_timer · 27 | count == 7 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L28) Remember, Khala, Dun, Anger, distracted, taunting, hunting, protect, tactics |
| event\_timer · 30 | count == 8 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L31) Dar, Khura, Remember, assistance, possible, quickly, seeking, wounded · request, directions |
| event\_timer · 33 | count == 9 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L34) Watch, careful, weapons, point, spear, toys · warning • set\_timer "koldar", 150000 |
| event\_say · 41 | e.message:findi("hail") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L42) \[come to help.\] · Stand, properly, yourself, correct, trained, assume · directions, question |
| event\_say · 43 | e.message:findi("come to help") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L44) Can't, Shak, Dratha, Destroy, Snap, approach, invading, standing, bloody, forces · request, hunt, question |
| event\_trade · 50 | Bloody Shak Dratha Heart #30616 + Bloody Shak Dratha Heart #30616 + Bloody Shak Dratha Heart #30616 + Bloody Shak Dratha Heart #30616 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Koldar.lua#L51) Blasted, Took, They've, Koldar, bandages, yourself, already, brought, handful · variable • QuestReward Bandages #13009 + Bandages #13009 + Bandages #13009 + Bandages #13009 + Bandages #13009 + Bandages #13009 · exp 2000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03937

**Captain Tarief** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua)

NPC candidates 165139

**Inputs** · hail / come to aid / wish to listen / unique qualities

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "tarief", 180000 |
| event\_timer · 9 | count == 1 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L10) Use, Taruun, important, brethren, opponent, surprise, provide · hunt, conflict |
| event\_timer · 12 | count == 2 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L13) Taking, companions, yourself, sustain, allows, battle · directions |
| event\_timer · 15 | count == 3 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L16) Remember, maneuver, opponent, cunning, attack, behind · conflict |
| event\_timer · 18 | count == 4 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L19) dangerous, brethren, already, hoppers, attack · conflict |
| event\_timer · 21 | count == 5 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L22) overburden, equipment, important, yourself, nimble |
| event\_timer · 24 | count == 6 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L25) Avoid, Khala, Dun, companions, distract, maneuver, attacks, heavier |
| event\_timer · 27 | count == 7 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L28) Remember, Both, initiated, victory, battle, belong, spoils · hunt |
| event\_timer · 30 | count == 8 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L31) Pay, surroundings, attention, quickest, danger, safety · warning, trade • set\_timer "tarief", 180000 |
| event\_say · 38 | e.message:findi("hail") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L39) \[come to aid\] · hoppers, hunting, thicket · question |
| event\_say · 40 | e.message:findi("come to aid") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L41) \[wish to listen\] · Knowledge, difference, abilities, preparing, between, hoppers · hunt, conflict |
| event\_say · 42 | e.message:findi("wish to listen") | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L43) \[unique qualities\] · Learn, Saureks, Taruun, initiating, weaknesses, qualities, strengths, darkclaw · hunt |
| event\_say · 44 | e.message:findi("unique qualities") | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L45) Feel, Hunt, successfully, trainees, benefit, managed, saureks · request, hunt · variable |
| event\_trade · 51 | Saurek Hopper Scales #30861 + Saurek Hopper Scales #30861 + Saurek Hopper Scales #30861 + Saurek Hopper Scales #30861 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L52) Aha, Saurek, Hoppers, Captain, Tarief, masterfully, victorious, difficult, consider, entitled · gratitude, question · variable • Faction Guardians of Shar Vahl #1513 1 • QuestReward Hunting Leather Boots #30870 · XP 2500 · coin 0c 0s 0g 0p |
| event\_trade · 55 | Saurek Darkclaw Scales #30862 + Saurek Darkclaw Scales #30862 + Saurek Darkclaw Scales #30862 + Saurek Darkclaw Scales #30862 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L56) companions, victorious, collected, yourself, hoppers · gratitude • Faction Guardians of Shar Vahl #1513 1 • QuestReward Hunting Leather Bracer #30867 · XP 2500 · coin 0c 0s 0g 0p |
| event\_trade · 59 | Saurek Shredder Scales #30863 + Saurek Shredder Scales #30863 + Saurek Shredder Scales #30863 + Saurek Shredder Scales #30863 | [L60 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Captain_Tarief.lua#L60) Tarief, astonishment, masterfully, shredders, chuckles, shredder · gratitude · variable • Faction Guardians of Shar Vahl #1513 1 • QuestReward Hunting Leather Sleeves #30866 · XP 2500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03938

**Elefan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Elefan.lua)

NPC candidates 165164

**Inputs** · Hail / research / ingredient

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Elefan.lua#L3) gathering, pleasure, research, visitors, working · greeting · variable |
| event\_say · 4 | e.message:findi("research") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Elefan.lua#L5) \[take the Antidote ingredients\] · Antidote, Zimloro, ingredients, different, gathered, berries, imagine · question |
| event\_say · 6 | e.message:findi("ingredient") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Elefan.lua#L7) spoil · request, gratitude · variable • SummonCursorItem Antidote Ingredients #4759 |
| event\_trade · 14 | Zimloro Ingredient List #4758 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Elefan.lua#L15) Zimloro, collected, recently, research, specific, master · directions · variable • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03939

**Faer Shahar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Faer_Shahar.lua)

NPC candidates 165157

**Inputs** · Hail / garbage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Faer_Shahar.lua#L4) \[garbage\] · attract, garbage, hoppers, danger, friend · warning, greeting |
| event\_say · 5 | e.message:findi("garbage") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Faer_Shahar.lua#L6) Careless, Shadow, Haven, travelers, attract, rubbish, horrid, vermin · standing |
| event\_trade · 12 | A Stinking Pile of Refuse #30618 + A Stinking Pile of Refuse #30618 + A Stinking Pile of Refuse #30618 + A Stinking Pile of Refuse #30618 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Faer_Shahar.lua#L13) endeavors, excellent, service, friend, city · request, gratitude • QuestReward Scavengers Satchel #17890 · XP 10000 · coin 7c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03940

**Ferdrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Ferdrin.lua)

NPC candidates 165152

**Inputs** · hail / captain alim / firefall club

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Ferdrin.lua#L3) \[Captain Alim\] · Captain, Alim, welcome, speak, sent · greeting, question · variable |
| event\_say · 4 | e.message:findi("captain alim") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Ferdrin.lua#L5) \[Firefall Club\] · Excellent, Firefall, Club, presume, speak, wish · question |
| event\_say · 6 | e.message:findi("firefall club") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Ferdrin.lua#L7) Firefall, Claw, Club, practice, together, fashion, provide, wooden |
| event\_trade · 13 | Firefall Saurek Claw #7807 + Firefall Saurek Claw #7807 + Firefall Saurek Claw #7807 + Wooden Practice Flail #30579 | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Ferdrin.lua#L14) Safe, formidable, crafting, forming, helping, looking • QuestReward Firefall Claw Club #7813 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03941

**Groo McManus** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Groo_McManus.lua)

NPC candidates 165116

**Inputs** · Hail / interested / ready / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Groo_McManus.lua#L3) \[interested?\] · exploration, interested, adventure, secretive, spirits · greeting, question |
| event\_say · 4 | e.message:findi("interested") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Groo_McManus.lua#L5) First, Shar, Vahl, Vah, Shir, Seek, knowledge, spiritual, surrounds, continue, yourself · request, directions |
| event\_say · 6 | e.message:findi("ready") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Groo_McManus.lua#L7) \[help\] · Shar, Vahl, themselves, destroyed, disrupted, sometimes, surrounds · hunt, question |
| event\_say · 8 | e.message:findi("help") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Groo_McManus.lua#L9) Near, Shar, Vahl, Lumanes, Shavra, precariously, discoveries, mysterious, formation, lumanes' · directions |
| event\_trade · 15 | A Needle Thin Claw #30601 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Groo_McManus.lua#L16) \[ready\] · Excellent, spirits, lesson, ready, sense, done · request • QuestReward Spell: Burst of Flame #15093 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03942

**Guard Ratha Kalah** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Guard_Ratha_Kalah.lua)

NPC candidates 165163

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Guard_Ratha_Kalah.lua#L3) Shar, Vahl, Hostile, punishable, explorers, immediate, merchants, activity · greeting, conflict |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03943

**Guard Shar Aziz** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Guard_Shar_Aziz.lua)

NPC candidates 165162

**Inputs** · Hail / brother

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Guard_Shar_Aziz.lua#L3) Shar, Vahl, welcome · greeting · variable |
| event\_say · 4 | e.message:findi("brother") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Guard_Shar_Aziz.lua#L5) brother, others, along, below, camp · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03944

**Guard Yuk Tuk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Guard_Yuk_Tuk.lua)

NPC candidates 165187

**Inputs** · Hail / slook

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Guard_Yuk_Tuk.lua#L3) Shak, Dratha, Gor, Taku, happy, heart, slook |
| event\_say · 4 | e.message:findi("slook") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Guard_Yuk_Tuk.lua#L5) Slook, pokey |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03945

**Hymnist Omiyad** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Hymnist_Omiyad.lua)

NPC candidates 165125

**Inputs** · hail / purge / remains

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Hymnist_Omiyad.lua#L3) \[purge\] · preformed, plaguing, preform, spirits, thicket · greeting |
| event\_say · 4 | e.message:findi("purge") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Hymnist_Omiyad.lua#L5) \[remains\] · Lately, Lodi, Kai, Setting, threatening, preformed, numbers, remains, number |
| event\_say · 6 | e.message:findi("remains") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Hymnist_Omiyad.lua#L7) Loda, Kai, burning, glances, remains, across, plenty · request |
| event\_trade · 13 | Loda Kai Remains #31289 + Loda Kai Remains #31289 + Loda Kai Remains #31289 + Loda Kai Remains #31289 | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Hymnist_Omiyad.lua#L14) Lodi, Kai, immediatey, preformed, talisman, whenever, wretched · request, hunt • Faction Guardians of Shar Vahl #1513 10 • QuestReward Talisman of the Flame #7498 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03946

**Jolneg** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Jolneg.lua)

NPC candidates 165153

**Inputs** · hail / deathmaw club

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Jolneg.lua#L3) \[Deathmaw Club\] · Captain, Deathmaw, Club, speak, young, sent · greeting, question |
| event\_say · 4 | e.message:findi("deathmaw club") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Jolneg.lua#L5) Deathmaw, Captain, Alim, Club, components, practice, require, return, taught · request |
| event\_trade · 11 | Deathmaw Claw #7808 + Deathmaw Claw #7808 + Deathmaw Claw #7808 + Wooden Practice Flail #30579 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Jolneg.lua#L12) Safe, formidable, crafting, forming, helping, looking • QuestReward Deathmaw Claw Club #7815 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03947

**Kaza Raj** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua)

NPC candidates 165117

**Inputs** · Hail / glove / bracer / boots / sleeves / cap / tunic / pant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L7) \[gloves\] · Kaza, Raj, Vah'shir, interested, available, protect, trainer, travels · request, gratitude, greeting |
| event\_say · 8 | e.message:findi("glove") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L9) Let's, Gloves, Cht, Thk, Bloodlings, Sharp, Bloodling, Mandibles, cht'thk, indeed, deeds, proof, start · request, hunt, question |
| event\_say · 10 | e.message:findi("bracer") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L11) Bracer, Skeletal, Brigands, Hunters, Broken, Skulls, endangering, somewhere, service, young, four · request, directions |
| event\_say · 12 | e.message:findi("boots") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L13) Shades, Lesser, Shadowed, Claws, interested, confident, mentioned, pleased, problem · request, hunt, gratitude |
| event\_say · 14 | e.message:findi("sleeves") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L15) Loda, Kai, They're, Fetch, explorations, criminals, brigands, earrings, nothing · request, question |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L17) Excellent, Brigands, Loda, Kai, Insignia, dispatching, return, useful, serve, thugs · request, directions |
| event\_say · 18 | e.message:findi("tunic") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L19) Cht, Thk, Bloodbulks, breastplate, carapaces, wonderful, complete, cht'thk · request |
| event\_say · 20 | e.message:findi("pant") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L21) Hmm, Kill, Saurek, Claw, Beasts, excellent, growing, succeed, mighty, passes · request, hunt |
| event\_trade · 27 | Broken Brigand Skull #2476 + Broken Brigand Skull #2476 + Broken Brigand Skull #2476 + Broken Brigand Skull #2476 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L28) \[Boots\] · Excellent, Bracer, Boots · question • Faction Guardians of Shar Vahl #1513 15 • QuestReward Ghulam Bracer #2453 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Sharp Bloodling Mandible #2460 + Sharp Bloodling Mandible #2460 + Sharp Bloodling Mandible #2460 + Sharp Bloodling Mandible #2460 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L32) \[Bracer\] · Excellent, Gloves, Bracer · question • Faction Guardians of Shar Vahl #1513 15 • QuestReward Ghulam Gloves #2452 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Shadowed Claw #2477 + Shadowed Claw #2477 + Shadowed Claw #2477 + Shadowed Claw #2477 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L36) \[Sleeves\] · Excellent, Boots, Sleeves · question • Faction Guardians of Shar Vahl #1513 20 • QuestReward Ghulam Boots #2454 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Loda Kai Earring #2478 + Loda Kai Earring #2478 + Loda Kai Earring #2478 + Loda Kai Earring #2478 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L40) \[Cap\] · Excellent, Sleeves, Cap · question • Faction Guardians of Shar Vahl #1513 25 • QuestReward Ghulam Armguards #2455 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 43 | Loda Kai Insignia #2479 + Loda Kai Insignia #2479 + Loda Kai Insignia #2479 + Loda Kai Insignia #2479 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L44) \[Pants\] · Excellent, Cap, Pants · question • Faction Guardians of Shar Vahl #1513 25 • QuestReward Ghulam Cap #2456 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 47 | Saurek Fang #2480 + Saurek Fang #2480 + Saurek Fang #2480 + Saurek Fang #2480 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L48) \[Tunic\] · Excellent, Pants, Tunic · question • Faction Guardians of Shar Vahl #1513 20 • QuestReward Ghulam Legplates #2457 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 51 | Bloodbulk Carapace #2481 + Bloodbulk Carapace #2481 + Bloodbulk Carapace #2481 + Bloodbulk Carapace #2481 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kaza_Raj.lua#L52) Excellent, Tunic • Faction Guardians of Shar Vahl #1513 25 • QuestReward Ghulam Tunic #2459 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03948

**Kojinn Kaa** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kojinn_Kaa.lua)

NPC candidates 165133

**Inputs** · Hail / hero

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kojinn_Kaa.lua#L4) crippling, patiently, deliver, emerge, await · request, hunt, question |
| event\_say · 5 | e.message:findi("hero") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kojinn_Kaa.lua#L6) appreciated, entrust, mission, require, claims · gratitude, standing, question |
| event\_trade · 12 | A Heros Shroud #30854 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kojinn_Kaa.lua#L13) High, Priestess, Bast, Priestess's, information, champion's, deplorable, mistreated, construct · request, gratitude, conflict • QuestReward Champion Cape Pattern #30855 + A Heros Shroud #30854 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03949

**Kylfa** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kylfa.lua)

NPC candidates 165151

**Inputs** · hail / seek / components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kylfa.lua#L3) \[seek\] · young, seek · directions, greeting, question |
| event\_say · 4 | e.message:findi("seek") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kylfa.lua#L5) \[components\] · Shredder, Claw, Club, Indeed, Captain, Alim, apprentice, components, trained, gather, craft · request, directions, question |
| event\_say · 6 | e.message:findi("components") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kylfa.lua#L7) Shredder, Claws, Claw, Club, Thicket, practice, attach, create, return, wooden · request |
| event\_trade · 13 | Saurek Shredder Claw #7809 + Saurek Shredder Claw #7809 + Saurek Shredder Claw #7809 + Wooden Practice Flail #30579 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Kylfa.lua#L14) Safe, formidable, crafting, forming, helping, looking • QuestReward Shredder Claw Club #7814 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03950

**Priestess Bast** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Priestess_Bast.lua)

NPC candidates 165132

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Priestess_Bast.lua#L4) Sentry, Ferin, destruction, meditations, disturbing, protecting, dedicated · greeting |
| event\_trade · 10 | The Champion's Cape #30856 + Drop of Loda Kai Blood #30853 + Drop of Loda Kai Blood #30853 + Drop of Loda Kai Blood #30853 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Priestess_Bast.lua#L11) Wear, four-legged, conviction, cousins, felidae, earned · gratitude • Faction Guardians of Shar Vahl #1513 15 • QuestReward Blessed Champion's Cape #30857 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03951

**Saren Kaja** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Saren_Kaja.lua)

NPC candidates 165158

**Inputs** · Hail / Payala

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Saren_Kaja.lua#L4) \[Payala\] · Payala, delicious, goodies, friend · greeting, trade, question |
| event\_say · 5 | e.message:findi("Payala") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Saren_Kaja.lua#L6) Payala, Try, throughout, quickest, someones, sweetest, beneath · directions |
| event\_trade · - | — | [L12 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Saren_Kaja.lua#L12) sweet, truly, gift · request, gratitude |
| event\_trade · 14 | Payala Fruit #30619 + Payala Fruit #30619 + Payala Fruit #30619 + Payala Fruit #30619 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Saren_Kaja.lua#L15) You're, Payala, Nectar, wonderful, kindness, squeeze, little, fresh · variable • Faction Guardians of Shar Vahl #1513 1 • QuestReward Sweet Payala Nectar #30625 · XP 2500 · coin 0c 0s 0g 0p |

## T03952

**Sentry Ferin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Ferin.lua)

NPC candidates 165134

**Inputs** · hail / poachers / champion their cause

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Ferin.lua#L6) \[poachers\] · Pardon, poachers, chat, chit, i've, rest · greeting · variable |
| event\_say · 7 | e.message:findi("poachers") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Ferin.lua#L8) \[champion their cause\] · Loda, Kai, Were, adventurers, champion, disgusts, heathens, cousins |
| event\_say · 9 | e.message:findi("champion their cause") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Ferin.lua#L10) Fighting, undertaking, cowardly, properly, honored, casket · hunt • SummonCursorItem A Venerated Cask #17891 |
| event\_trade · 17 | Sealed Cask #30852 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Ferin.lua#L18) Felidae, becoming, champion, towards, friend, people · request • Faction Guardians of Shar Vahl #1513 8 • QuestReward A Heros Shroud #30854 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03953

**Sentry Har Kalaf** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Har_Kalaf.lua)

NPC candidates 165156

**Inputs** · Hail / what paludal? / what dangers?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Har_Kalaf.lua#L3) \[paludal\] · Tread, cautiously, dangerous, caverns, journey, paludal · directions |
| event\_say · 4 | e.message:findi("what paludal?") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Har_Kalaf.lua#L5) \[dangers\] · careful, caverns, dangers, paludal, beyond · directions, warning |
| event\_say · 6 | e.message:findi("what dangers?") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Har_Kalaf.lua#L7) Paludal, attacking, merchants, travelers, northern, restless · directions |

## T03954

**Sentry Kedra Kai** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Kedra_Kai.lua)

NPC candidates 165161

**Inputs** · hail / hazards / paludal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Kedra_Kai.lua#L3) \[hazards\] · Pay, direction, wanderer, hazards, across, matter · directions, trade |
| event\_say · 4 | e.message:findi("hazards") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Kedra_Kai.lua#L5) \[Paludal\] · Tegi, Pay, Northern, Paludal, Shadow, Haven, treacherous, attention, dangerous, thickets, attacks · directions, trade |
| event\_say · 6 | e.message:findi("paludal") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Sentry_Kedra_Kai.lua#L7) Paludal, Shadowhaven, Luclin, adventurers, carapaces, creatures, dangerous, different · request, gratitude, warning, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03955

**Shekar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Shekar.lua)

NPC candidates 165150

**Inputs** · hail / items

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Shekar.lua#L3) \[items\] · Claw, Beast, Talon, Club, assembly, correct, looking, suppose, thought · request, question |
| event\_say · 4 | e.message:findi("items") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Shekar.lua#L5) difficult, assemble, practice, require, beasts · hunt |
| event\_trade · 11 | Claw Beast Talon #7811 + Wooden Practice Flail #30579 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Shekar.lua#L12) Claw, Beast, Yalpeelor, Zunaloo, ability, mightly, killed, fight, shown · gratitude · variable • QuestReward Claw Beast Talon Club #7812 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03956

**Spiritist Karina** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua)

NPC candidates 165130

**Inputs** · hail / learn / curse / shades / release the souls / darkened jawbones / loda kai / Kedra Kai / vampire / rebirth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "karina", 90000 |
| event\_timer · 8 | count == 1 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L9) Kindred, companions, protect, spirits, wounded, wounds |
| event\_timer · 10 | count == 2 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L11) spirit, force, side · directions |
| event\_timer · 12 | count == 3 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L13) Ration, unnecessarily, connection, carefully, spiritual, strength · directions |
| event\_timer · 14 | count == 4 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L15) Try, distracted, protection, attention, efficient, hestitate · directions, greeting |
| event\_timer · 16 | count == 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L17) components, necessary, maintian, material, perform |
| event\_timer · 18 | count == 6 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L19) Remember, considered, determine, dishonor, greatest, yourself |
| event\_timer · 20 | count == 7 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L21) Try, yourself, beasts, armor, craft, hides · hunt |
| event\_timer · 22 | count == 8 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L23) Always, surroundings, companions, attention, opponents, venturing · trade |
| event\_timer · 24 | count == 9 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L25) Visit, trainer, become, better, harder, longer · directions • set\_timer "karina", 90000 |
| event\_say · 32 | e.message:findi("hail") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L33) \[learn\] · spiritist, welcome, friend, little, dance · greeting |
| event\_say · 34 | e.message:findi("learn") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L35) \[curse\] · Ancestral, Protect, Dar, Khura, knowledge, ancients, befallen, darkness, surround |
| event\_say · 36 | e.message:findi("curse") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L37) \[shades / release the souls\] · abomination, ancestors, corrupted, relatives, corpses · hunt, question |
| event\_say · 38 | e.message:findi("shades") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L39) \[release the souls\] · corruption, themselves, ancestral, important, creation · warning |
| event\_say · 40 | e.message:findi("release the souls") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L41) \[darkened jawbones\] · dangerous, spiritual, accepted, darkened, jawbones · request, directions |
| event\_say · 42 | e.message:findi("darkened jawbones") | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L43) corrupted, enabling, jawbones, trainees, training · request • [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L44) Always, surroundings, companions, attention, opponents, venturing · trade |
| event\_say · 45 | e.message:findi("loda kai") | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L46) \[Kedra Kai\] · Loda, Kai, Shar, Vahl, Katta, Castellum, Kedra, mountains, tenebrous, banished, brigands, distant · directions |
| event\_say · 47 | e.message:findi("Kedra Kai") | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L48) Kedra, Shar, Vahl, crossroads, returning, brigands, jawbones, skeletal · request, hunt |
| event\_say · 49 | e.message:findi("vampire") | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L50) Vampire, Tenebrous, Mountains, Katta, Castellum, appearances, horrifying, creatures, suspect, rumors |
| event\_say · 51 | e.message:findi("rebirth") | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L52) \[skeletal hunters\] · Nevertheless, corruption, destroyed, different, spiritual, animated · request, warning |
| event\_trade · 60 | A Darkened Jawbone #30872 + A Darkened Jawbone #30872 + A Darkened Jawbone #30872 + A Darkened Jawbone #30872 | [L61 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L61) \[rebirth\] · unrewarded, selfless, rebirth, rescued, spirits • Faction Guardians of Shar Vahl #1513 1 • QuestReward Rebirth Leather Gloves #30879 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 64 | player.Level \> 4 and A Sharp Toothed Jawbone #30873 + A Sharp Toothed Jawbone #30873 + A Sharp Toothed Jawbone #30873 + A Sharp Toothed Jawbone #30873 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L65) \[Loda Kai\] · Karina, Loda, Kai, protection, discovery, meditates, bringing, jawbones · gratitude · variable • Faction Guardians of Shar Vahl #1513 1 • QuestReward Rebirth Leather Sleeves #30877 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 68 | player.Level \> 5 and A Rotting Jawbone #30874 + A Rotting Jawbone #30874 + A Rotting Jawbone #30874 + A Rotting Jawbone #30874 | [L69 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L69) Karina, protection, meditates, spiritual, brigands, corroded · gratitude · variable • Faction Guardians of Shar Vahl #1513 1 • QuestReward Rebirth Leather Leggings #30880 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 72 | player.Level \> 6 and A Thick Jawbone #30875 + A Thick Jawbone #30875 + A Thick Jawbone #30875 + A Thick Jawbone #30875 | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Spiritist_Karina.lua#L73) \[vampire\] · While, Karina, arrangements, meditation, guidance, jawbones, returned · standing · variable • Faction Guardians of Shar Vahl #1513 1 • QuestReward Rebirth Leather Boots #30881 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03957

**Tiamon Aroo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Tiamon_Aroo.lua)

NPC candidates 165159

**Inputs** · hail / hopper / claws / shadeweavers / spirit anchor / bind the silk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Tiamon_Aroo.lua#L4) \[needle clawed hoppers\] · everywhere, hoppers, clawed, needle, watch · greeting · variable |
| event\_say · 5 | e.message:findi("hopper") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Tiamon_Aroo.lua#L6) \[claws\] · travelers, careless, wretched, useless, brings · standing |
| event\_say · 7 | e.message:findi("claws") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Tiamon_Aroo.lua#L8) \[spirit anchor / shadeweavers\] · shadeweavers, specialized, fashioned, binding, hoppers · directions |
| event\_say · 9 | e.message:findi("shadeweavers") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Tiamon_Aroo.lua#L10) \[spirit anchor\] · Xakra, shadeweavers, lightweight, dispersing, disperse, suitable · hunt |
| event\_say · 11 | e.message:findi("spirit anchor") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Tiamon_Aroo.lua#L12) \[bind the silk / shadeweavers\] · shadeweavers, effectively, materialize, properties, themselves |
| event\_say · 13 | e.message:findi("bind the silk") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Tiamon_Aroo.lua#L14) Stones, shadeweavers, material, stronger, suitable, anchors · request |
| event\_trade · 20 | A Needle Thin Claw #30601 + A Needle Thin Claw #30601 + A Needle Thin Claw #30601 + A Needle Thin Claw #30601 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Tiamon_Aroo.lua#L21) brought, needle, plenty, claws, serve · gratitude • QuestReward A Claw Needle #30617 · XP 750 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03958

**Trainee Amikar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Amikar.lua)

NPC candidates 165142

**Inputs** · Hail / horrible thing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Amikar.lua#L3) \[horrible things\] · Shak, Dratha, horrible, powerful, thickets, hunting, protect |
| event\_say · 4 | e.message:findi("horrible thing") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Amikar.lua#L5) While, Loda, Kai, gathering, thickets, actions, brigand, enemies |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03959

**Trainee Bargidin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Bargidin.lua)

NPC candidates 165135

**Inputs** · Hail / sad time / deathmaw

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Bargidin.lua#L3) \[sad time\] · Alas, little, talk |
| event\_say · 4 | e.message:findi("sad time") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Bargidin.lua#L5) \[saurek deathmaws\] · Torin, There's, deathmaws, ventured, thicket, friend, saurek |
| event\_say · 6 | e.message:findi("deathmaw") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Bargidin.lua#L7) Torin, Reward, deathmaws, creature, deathmaw, possibly, someday · hunt, gratitude, conflict |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03960

**Trainee Falkha** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Falkha.lua)

NPC candidates 165148

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Falkha.lua#L3) Pay, Captain, Karims, Gor, Taku, Loda, Kai, bandits, clearly, aiding, myself, enemy · trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03961

**Trainee Garanik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Garanik.lua)

NPC candidates 165146

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Garanik.lua#L3) Karim, Gor, Taku, Loda, Kai, blacksmith, gathering, crafting, quantity, weapons · conflict |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03962

**Trainee Gorfik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Gorfik.lua)

NPC candidates 165141

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Gorfik.lua#L3) Shar, Vahl, invaders, sections, already, dratha, matter |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03963

**Trainee Harka** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Harka.lua)

NPC candidates 165143

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Harka.lua#L3) Beware, Shak, Dratha, assassins, believed, thickets, hunters, beyond · warning |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03964

**Trainee Jonkar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Jonkar.lua)

NPC candidates 165137

**Inputs** · Hail / darkclaw

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Jonkar.lua#L3) \[Darkclaw\] · Pay, Captain, Tarief's, Saurek, Darkclaw, difference, attention, skillful, between, advice · hunt, trade, conflict · variable |
| event\_say · 4 | e.message:findi("darkclaw") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Jonkar.lua#L5) Tarief, Don't, darkclaws, offered, saureks, smaller, thicker · request, gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03965

**Trainee Larden** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Larden.lua)

NPC candidates 165145

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Larden.lua#L3) Karim, fortifications, constructing, preperations, definitely, collected |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03966

**Trainee Naria** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Naria.lua)

NPC candidates 165136

**Inputs** · Hail / shredder

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Naria.lua#L3) \[Shredders\] · Saurek, Shredders, wouldn't, noticed, thicket, vicious, things · hunt, question |
| event\_say · 4 | e.message:findi("shredder") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Naria.lua#L5) Tarief, shredder, hunters, offered, opinion, seconds · request, gratitude, standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03967

**Trainee Paelin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Paelin.lua)

NPC candidates 165138

**Inputs** · Hail / what saurek? / what reward?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Paelin.lua#L3) \[saurek / reward\] · Tarief's, claiming, training, captain, provide, thicket · hunt, gratitude |
| event\_say · 4 | e.message:findi("what saurek?") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Paelin.lua#L5) Saurek, aggressive, protective, families, thickets, hoppers · hunt, conflict |
| event\_say · 6 | e.message:findi("what reward?") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Paelin.lua#L7) Captain, Tarief, returning, hoppers, offered, family, return · request, hunt, gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03968

**Trainee Parnib** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Parnib.lua)

NPC candidates 165147

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Parnib.lua#L3) Gor, Taku, merchant, bandits, blasted, hoppers, hunters |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03969

**Trainee Sabra** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Sabra.lua)

NPC candidates 165140

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/shadeweaver/Trainee_Sabra.lua#L3) Shadow, invading, raiders, tunnels, beyond, dratha · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

