# Plane of Storms · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a confused castaway](#t03210) · [a forgotten traveler](#t03211) · [a hurricane nophtan](#t03212) · [a storm battered traveler](#t03213) · [a storm drenched nophtan](#t03214) · [a tempest torn traveler](#t03215) · [an abandoned wanderer](#t03216) · [an aimless adventurer](#t03217) · [Askr the Lost](#t03205) · [Bittrik the Unkempt](#t03206) · [Dolshak the Ornery](#t03207) · [Drornok](#t03218) · [Gurebk](#t03219) · [Jeplak](#t03220) · [Krelk the Drifter](#t03208) · [MiniBosses](#t03221) · [Neffiken](#t03222) · [player](#t03225) · [Relv](#t03223) · [script init](#t03226) · [StonRuak](#t03224) · [Wembly the Forlorn](#t03209)

## T03210

**a confused castaway** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_confused_castaway.lua)

NPC candidates 210461

**Inputs** · hail / yes \| you did / jeplak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "lie", 1000 |
| event\_timer · 6 | e.timer == "lie" | stop\_timer e.timer • SetAppearance 3 |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_confused_castaway.lua#L15) Wha, regrettable, anything, happened, peculiar, standing · question • SetAppearance 0 |
| event\_say · 18 | e.message:findi("yes") or e.message:findi("you did") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_confused_castaway.lua#L19) Srerendi, Storm, Deep, interlopers, punishment, nightmare, couldn't, believe · question |
| event\_say · 21 | e.message:findi("jeplak") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_confused_castaway.lua#L22) Right, Jeplak, Obviously, Farewell, distraction, apologize, building, another, anyone • depop |

## T03211

**a forgotten traveler** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua)

NPC candidates 210075, 210076, 210077, 210078, 210079, 210080, 210081, 210082, 210083, 210089, 210091, 210092, 210094, 210098, 210100, 210133, 210217, 210438, 210439, 210440, 210441

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → NPC.Appearance == 3 | [L4 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L4) Whoever, asleep, alone, leave, worse, best · standing |
| event\_say · 2>5>6>7 | e.message:findi("hail") → otherwise → NPC.Race == 1 → NPC.Gender == 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L8) What's, You're, Maybe, You'd, Right, misfortune, stranded, stranger, wretched, winding · greeting, question |
| event\_say · 2>5>6>9 | e.message:findi("hail") → otherwise → NPC.Race == 1 → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L10) What's, shipwrecked, unfortunate, hopefully, stranded, haven't · question |
| event\_say · 2>5>12>13 | e.message:findi("hail") → otherwise → NPC.Race == 2 → NPC.Gender == 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L14) Graar, beasts-a-plenty, agitated, dilegent, sneaking, watching · question |
| event\_say · 2>5>12>15 | e.message:findi("hail") → otherwise → NPC.Race == 2 → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L16) Askr, progress, haven't, outside, updates, chance · question |
| event\_say · 2>5>18>19 | e.message:findi("hail") → otherwise → NPC.Race == 3 → NPC.Gender == 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L20) Had, dumbfounding, ill-fated, cruiser, scholar, scrolls |
| event\_say · 2>5>18>21 | e.message:findi("hail") → otherwise → NPC.Race == 3 → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L22) Maybe, Storms, someone, always, beaten, didn't, follow |
| event\_say · 2>5>24>25 | e.message:findi("hail") → otherwise → NPC.Race == 4 → NPC.Gender == 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L26) Storms, Karana, peaceful, doesn't, imagine, nature, can't |
| event\_say · 2>5>24>27 | e.message:findi("hail") → otherwise → NPC.Race == 4 → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L28) Storms, Sigh, aggressive, listened, warnings, figured, realize · question |
| event\_say · 2>5>30>31 | e.message:findi("hail") → otherwise → NPC.Race == 5 → NPC.Gender == 0 | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L32) sulking, glaces, merely, solemn, eyes |
| event\_say · 2>5>30>33 | e.message:findi("hail") → otherwise → NPC.Race == 5 → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L34) happened, stranded, brother, getting, myself · directions |
| event\_say · 2>5>36>37 | e.message:findi("hail") → otherwise → NPC.Race == 6 → NPC.Gender == 0 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L38) Hmm, Mind, business, possibly, looking · question |
| event\_say · 2>5>36>39 | e.message:findi("hail") → otherwise → NPC.Race == 6 → otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L40) Storms, peacefully, eternal, always, amidst, dreams · directions, question |
| event\_say · 2>5>42>43 | e.message:findi("hail") → otherwise → NPC.Race == 7 → NPC.Gender == 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L44) Storms, shadows, forest, itself, secret, known |
| event\_say · 2>5>42>45 | e.message:findi("hail") → otherwise → NPC.Race == 7 → otherwise | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L46) answer, mighty, within, heard, lives |
| event\_say · 2>5>48>49 | e.message:findi("hail") → otherwise → NPC.Race == 8 → NPC.Gender == 0 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L50) Hullo, Storms, rescue, evil, lass · question |
| event\_say · 2>5>48>51 | e.message:findi("hail") → otherwise → NPC.Race == 8 → otherwise | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L52) Hullo, ancient, neither, storms, heard, years · question |
| event\_say · 2>5>54>55 | e.message:findi("hail") → otherwise → NPC.Race == 9 → NPC.Gender == 0 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L56) nuthin, alone, leav · question |
| event\_say · 2>5>54>57 | e.message:findi("hail") → otherwise → NPC.Race == 9 → otherwise | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L58) Wut · question |
| event\_say · 2>5>60>61 | e.message:findi("hail") → otherwise → NPC.Race == 10 → NPC.Gender == 0 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L62) Dem, Storms, smooshers, smoosher, bigger, smoosh, strong |
| event\_say · 2>5>60>63 | e.message:findi("hail") → otherwise → NPC.Race == 10 → otherwise | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L64) Askr, Storms, safetee, elfie, frum, nice, puny · directions |
| event\_say · 2>5>66>67 | e.message:findi("hail") → otherwise → NPC.Race == 11 → NPC.Gender == 0 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L68) Karana, stranded, crusade, leaving, assure, won't · question |
| event\_say · 2>5>66>69 | e.message:findi("hail") → otherwise → NPC.Race == 11 → otherwise | [L70 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L70) though, quite, shys · standing |
| event\_say · 2>5>72>73 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 0 | [L74 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L74) haven't, anyone, brings, figure, friend · directions |
| event\_say · 2>5>72>75>76 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → player.Gender == 0 | [L77 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L77) Most, different, strangers, handsome, stranger, yourself · greeting |
| event\_say · 2>5>72>75>78 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → otherwise | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L79) rat-faced, between, special, little, pretty |
| event\_say · 2>5>82>83 | e.message:findi("hail") → otherwise → NPC.Race == 128 → NPC.Gender == 0 | [L84 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L84) someone, caves, finds, down, hope |
| event\_say · 2>5>82>85 | e.message:findi("hail") → otherwise → NPC.Race == 128 → otherwise | [L86 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L86) Krelk, everyone, drifter, calls, least, story · question |
| event\_say · 2>5>88>89 | e.message:findi("hail") → otherwise → NPC.Race == 130 → NPC.Gender == 0 | [L90 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L90) Someone, talking, visitor, saying, caves |
| event\_say · 2>5>88>91 | e.message:findi("hail") → otherwise → NPC.Race == 130 → otherwise | [L92 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L92) destruction, donfines, marooned, haven't, heavens |
| event\_say · 2>5>94 | e.message:findi("hail") → otherwise → otherwise | [L95 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_forgotten_traveler.lua#L95) Storms, lookout, leave, best, work · standing |

## T03212

**a hurricane nophtan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_hurricane_nophtan.lua)

NPC candidates 210019

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_hurricane_nophtan.lua#L3) froaks |

## T03213

**a storm battered traveler** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua)

NPC candidates 210101, 210102, 210103, 210104, 210105, 210106, 210107, 210108, 210109, 210110, 210111, 210112, 210114, 210115, 210116, 210117, 210118, 210119, 210120, 210121, 210134, 210135, 210136, 210214, 210427, 210428, 210429, 210430

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>9 | e.message:findi("hail") → NPC.Appearance == 3 | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L10) Whoever, asleep, alone, leave, worse, best · standing |
| event\_say · 8>11>12>13 | e.message:findi("hail") → otherwise → NPC.Race == 1 → NPC.Gender == 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L14) What's, You're, Maybe, You'd, Right, misfortune, stranded, stranger, wretched, winding · greeting, question |
| event\_say · 8>11>12>15 | e.message:findi("hail") → otherwise → NPC.Race == 1 → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L16) What's, shipwrecked, unfortunate, hopefully, stranded, haven't · question |
| event\_say · 8>11>18>19 | e.message:findi("hail") → otherwise → NPC.Race == 2 → NPC.Gender == 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L20) Graar, beasts-a-plenty, agitated, dilegent, sneaking, watching · question |
| event\_say · 8>11>18>21 | e.message:findi("hail") → otherwise → NPC.Race == 2 → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L22) Askr, progress, haven't, outside, updates, chance · question |
| event\_say · 8>11>24>25 | e.message:findi("hail") → otherwise → NPC.Race == 3 → NPC.Gender == 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L26) Had, dumbfounding, ill-fated, cruiser, scholar, scrolls |
| event\_say · 8>11>24>27 | e.message:findi("hail") → otherwise → NPC.Race == 3 → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L28) Maybe, Storms, someone, always, beaten, didn't, follow |
| event\_say · 8>11>30>31 | e.message:findi("hail") → otherwise → NPC.Race == 4 → NPC.Gender == 0 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L32) Storms, Karana, peaceful, doesn't, imagine, nature, can't |
| event\_say · 8>11>30>33 | e.message:findi("hail") → otherwise → NPC.Race == 4 → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L34) Storms, Sigh, aggressive, listened, warnings, figured, realize · question |
| event\_say · 8>11>36>37 | e.message:findi("hail") → otherwise → NPC.Race == 5 → NPC.Gender == 0 | [L38 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L38) sulking, glaces, merely, solemn, eyes |
| event\_say · 8>11>36>39 | e.message:findi("hail") → otherwise → NPC.Race == 5 → otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L40) happened, stranded, brother, getting, myself · directions |
| event\_say · 8>11>42>43 | e.message:findi("hail") → otherwise → NPC.Race == 6 → NPC.Gender == 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L44) Hmm, Mind, business, possibly, looking · question |
| event\_say · 8>11>42>45 | e.message:findi("hail") → otherwise → NPC.Race == 6 → otherwise | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L46) Storms, peacefully, eternal, always, amidst, dreams · directions, question |
| event\_say · 8>11>48>49 | e.message:findi("hail") → otherwise → NPC.Race == 7 → NPC.Gender == 0 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L50) Storms, shadows, forest, itself, secret, known |
| event\_say · 8>11>48>51 | e.message:findi("hail") → otherwise → NPC.Race == 7 → otherwise | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L52) answer, mighty, within, heard, lives |
| event\_say · 8>11>54>55 | e.message:findi("hail") → otherwise → NPC.Race == 8 → NPC.Gender == 0 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L56) Hullo, Storms, rescue, evil, lass · question |
| event\_say · 8>11>54>57 | e.message:findi("hail") → otherwise → NPC.Race == 8 → otherwise | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L58) Hullo, ancient, neither, storms, heard, years · question |
| event\_say · 8>11>60>61 | e.message:findi("hail") → otherwise → NPC.Race == 9 → NPC.Gender == 0 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L62) nuthin, alone, leav · question |
| event\_say · 8>11>60>63 | e.message:findi("hail") → otherwise → NPC.Race == 9 → otherwise | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L64) Wut · question |
| event\_say · 8>11>66>67 | e.message:findi("hail") → otherwise → NPC.Race == 10 → NPC.Gender == 0 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L68) Dem, Storms, smooshers, smoosher, bigger, smoosh, strong |
| event\_say · 8>11>66>69 | e.message:findi("hail") → otherwise → NPC.Race == 10 → otherwise | [L70 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L70) Askr, Storms, safetee, elfie, frum, nice, puny · directions |
| event\_say · 8>11>72>73 | e.message:findi("hail") → otherwise → NPC.Race == 11 → NPC.Gender == 0 | [L74 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L74) Karana, stranded, crusade, leaving, assure, won't · question |
| event\_say · 8>11>72>75 | e.message:findi("hail") → otherwise → NPC.Race == 11 → otherwise | [L76 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L76) though, quite, shys · standing |
| event\_say · 8>11>78>79 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 0 | [L80 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L80) haven't, anyone, brings, figure, friend · directions |
| event\_say · 8>11>78>81>82 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → player.Gender == 0 | [L83 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L83) Most, different, strangers, handsome, stranger, yourself · greeting |
| event\_say · 8>11>78>81>84 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → otherwise | [L85 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L85) rat-faced, between, special, little, pretty |
| event\_say · 8>11>88>89 | e.message:findi("hail") → otherwise → NPC.Race == 128 → NPC.Gender == 0 | [L90 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L90) someone, caves, finds, down, hope |
| event\_say · 8>11>88>91 | e.message:findi("hail") → otherwise → NPC.Race == 128 → otherwise | [L92 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L92) Krelk, everyone, drifter, calls, least, story · question |
| event\_say · 8>11>94>95 | e.message:findi("hail") → otherwise → NPC.Race == 130 → NPC.Gender == 0 | [L96 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L96) Someone, talking, visitor, saying, caves |
| event\_say · 8>11>94>97 | e.message:findi("hail") → otherwise → NPC.Race == 130 → otherwise | [L98 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L98) destruction, donfines, marooned, haven't, heavens |
| event\_say · 8>11>100 | e.message:findi("hail") → otherwise → otherwise | [L101 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_battered_traveler.lua#L101) Storms, lookout, leave, best, work · standing |
| event\_waypoint\_depart · 108>111 | e.wp \> 0 and NPC.WaypointPause \> 0 → onetime == 2 and math.random(100) \< 25 | SetAppearance 3 |

## T03214

**a storm drenched nophtan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_drenched_nophtan.lua)

NPC candidates 210018

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_storm_drenched_nophtan.lua#L3) froaks |

## T03215

**a tempest torn traveler** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua)

NPC candidates 210041, 210122, 210123, 210124, 210125, 210126, 210127, 210128, 210129, 210137, 210138, 210139, 210140, 210141, 210142, 210143, 210144, 210413, 210414, 210415

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → NPC.Appearance == 3 | [L4 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L4) Whoever, asleep, alone, leave, worse, best · standing |
| event\_say · 2>5>6>7 | e.message:findi("hail") → otherwise → NPC.Race == 1 → NPC.Gender == 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L8) What's, You're, Maybe, You'd, Right, misfortune, stranded, stranger, wretched, winding · greeting, question |
| event\_say · 2>5>6>9 | e.message:findi("hail") → otherwise → NPC.Race == 1 → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L10) What's, shipwrecked, unfortunate, hopefully, stranded, haven't · question |
| event\_say · 2>5>12>13 | e.message:findi("hail") → otherwise → NPC.Race == 2 → NPC.Gender == 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L14) Graar, beasts-a-plenty, agitated, dilegent, sneaking, watching · question |
| event\_say · 2>5>12>15 | e.message:findi("hail") → otherwise → NPC.Race == 2 → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L16) Askr, progress, haven't, outside, updates, chance · question |
| event\_say · 2>5>18>19 | e.message:findi("hail") → otherwise → NPC.Race == 3 → NPC.Gender == 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L20) Had, dumbfounding, ill-fated, cruiser, scholar, scrolls |
| event\_say · 2>5>18>21 | e.message:findi("hail") → otherwise → NPC.Race == 3 → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L22) Maybe, Storms, someone, always, beaten, didn't, follow |
| event\_say · 2>5>24>25 | e.message:findi("hail") → otherwise → NPC.Race == 4 → NPC.Gender == 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L26) Storms, Karana, peaceful, doesn't, imagine, nature, can't |
| event\_say · 2>5>24>27 | e.message:findi("hail") → otherwise → NPC.Race == 4 → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L28) Storms, Sigh, aggressive, listened, warnings, figured, realize · question |
| event\_say · 2>5>30>31 | e.message:findi("hail") → otherwise → NPC.Race == 5 → NPC.Gender == 0 | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L32) sulking, glaces, merely, solemn, eyes |
| event\_say · 2>5>30>33 | e.message:findi("hail") → otherwise → NPC.Race == 5 → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L34) happened, stranded, brother, getting, myself · directions |
| event\_say · 2>5>36>37 | e.message:findi("hail") → otherwise → NPC.Race == 6 → NPC.Gender == 0 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L38) Hmm, Mind, business, possibly, looking · question |
| event\_say · 2>5>36>39 | e.message:findi("hail") → otherwise → NPC.Race == 6 → otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L40) Storms, peacefully, eternal, always, amidst, dreams · directions, question |
| event\_say · 2>5>42>43 | e.message:findi("hail") → otherwise → NPC.Race == 7 → NPC.Gender == 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L44) Storms, shadows, forest, itself, secret, known |
| event\_say · 2>5>42>45 | e.message:findi("hail") → otherwise → NPC.Race == 7 → otherwise | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L46) answer, mighty, within, heard, lives |
| event\_say · 2>5>48>49 | e.message:findi("hail") → otherwise → NPC.Race == 8 → NPC.Gender == 0 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L50) Hullo, Storms, rescue, evil, lass · question |
| event\_say · 2>5>48>51 | e.message:findi("hail") → otherwise → NPC.Race == 8 → otherwise | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L52) Hullo, ancient, neither, storms, heard, years · question |
| event\_say · 2>5>54>55 | e.message:findi("hail") → otherwise → NPC.Race == 9 → NPC.Gender == 0 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L56) nuthin, alone, leav · question |
| event\_say · 2>5>54>57 | e.message:findi("hail") → otherwise → NPC.Race == 9 → otherwise | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L58) Wut · question |
| event\_say · 2>5>60>61 | e.message:findi("hail") → otherwise → NPC.Race == 10 → NPC.Gender == 0 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L62) Dem, Storms, smooshers, smoosher, bigger, smoosh, strong |
| event\_say · 2>5>60>63 | e.message:findi("hail") → otherwise → NPC.Race == 10 → otherwise | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L64) Askr, Storms, safetee, elfie, frum, nice, puny · directions |
| event\_say · 2>5>66>67 | e.message:findi("hail") → otherwise → NPC.Race == 11 → NPC.Gender == 0 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L68) Karana, stranded, crusade, leaving, assure, won't · question |
| event\_say · 2>5>66>69 | e.message:findi("hail") → otherwise → NPC.Race == 11 → otherwise | [L70 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L70) though, quite, shys · standing |
| event\_say · 2>5>72>73 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 0 | [L74 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L74) haven't, anyone, brings, figure, friend · directions |
| event\_say · 2>5>72>75>76 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → player.Gender == 0 | [L77 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L77) Most, different, strangers, handsome, stranger, yourself · greeting |
| event\_say · 2>5>72>75>78 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → otherwise | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L79) rat-faced, between, special, little, pretty |
| event\_say · 2>5>82>83 | e.message:findi("hail") → otherwise → NPC.Race == 128 → NPC.Gender == 0 | [L84 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L84) someone, caves, finds, down, hope |
| event\_say · 2>5>82>85 | e.message:findi("hail") → otherwise → NPC.Race == 128 → otherwise | [L86 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L86) Krelk, everyone, drifter, calls, least, story · question |
| event\_say · 2>5>88>89 | e.message:findi("hail") → otherwise → NPC.Race == 130 → NPC.Gender == 0 | [L90 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L90) Someone, talking, visitor, saying, caves |
| event\_say · 2>5>88>91 | e.message:findi("hail") → otherwise → NPC.Race == 130 → otherwise | [L92 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L92) destruction, donfines, marooned, haven't, heavens |
| event\_say · 2>5>94 | e.message:findi("hail") → otherwise → otherwise | [L95 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/a_tempest_torn_traveler.lua#L95) Storms, lookout, leave, best, work · standing |

## T03216

**an abandoned wanderer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua)

NPC candidates 210001, 210003, 210008, 210025, 210030, 210037, 210042, 210045, 210048, 210049, 210065, 210074, 210130, 210131, 210132, 210211, 210421, 210422, 210423, 210424, 210425

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → NPC.Appearance == 3 | [L4 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L4) Whoever, asleep, alone, leave, worse, best · standing |
| event\_say · 2>5>6>7 | e.message:findi("hail") → otherwise → NPC.Race == 1 → NPC.Gender == 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L8) What's, You're, Maybe, You'd, Right, misfortune, stranded, stranger, wretched, winding · greeting, question |
| event\_say · 2>5>6>9 | e.message:findi("hail") → otherwise → NPC.Race == 1 → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L10) What's, shipwrecked, unfortunate, hopefully, stranded, haven't · question |
| event\_say · 2>5>12>13 | e.message:findi("hail") → otherwise → NPC.Race == 2 → NPC.Gender == 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L14) Graar, beasts-a-plenty, agitated, dilegent, sneaking, watching · question |
| event\_say · 2>5>12>15 | e.message:findi("hail") → otherwise → NPC.Race == 2 → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L16) Askr, progress, haven't, outside, updates, chance · question |
| event\_say · 2>5>18>19 | e.message:findi("hail") → otherwise → NPC.Race == 3 → NPC.Gender == 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L20) Had, dumbfounding, ill-fated, cruiser, scholar, scrolls |
| event\_say · 2>5>18>21 | e.message:findi("hail") → otherwise → NPC.Race == 3 → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L22) Maybe, Storms, someone, always, beaten, didn't, follow |
| event\_say · 2>5>24>25 | e.message:findi("hail") → otherwise → NPC.Race == 4 → NPC.Gender == 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L26) Storms, Karana, peaceful, doesn't, imagine, nature, can't |
| event\_say · 2>5>24>27 | e.message:findi("hail") → otherwise → NPC.Race == 4 → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L28) Storms, Sigh, aggressive, listened, warnings, figured, realize · question |
| event\_say · 2>5>30>31 | e.message:findi("hail") → otherwise → NPC.Race == 5 → NPC.Gender == 0 | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L32) sulking, glaces, merely, solemn, eyes |
| event\_say · 2>5>30>33 | e.message:findi("hail") → otherwise → NPC.Race == 5 → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L34) happened, stranded, brother, getting, myself · directions |
| event\_say · 2>5>36>37 | e.message:findi("hail") → otherwise → NPC.Race == 6 → NPC.Gender == 0 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L38) Hmm, Mind, business, possibly, looking · question |
| event\_say · 2>5>36>39 | e.message:findi("hail") → otherwise → NPC.Race == 6 → otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L40) Storms, peacefully, eternal, always, amidst, dreams · directions, question |
| event\_say · 2>5>42>43 | e.message:findi("hail") → otherwise → NPC.Race == 7 → NPC.Gender == 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L44) Storms, shadows, forest, itself, secret, known |
| event\_say · 2>5>42>45 | e.message:findi("hail") → otherwise → NPC.Race == 7 → otherwise | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L46) answer, mighty, within, heard, lives |
| event\_say · 2>5>48>49 | e.message:findi("hail") → otherwise → NPC.Race == 8 → NPC.Gender == 0 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L50) Hullo, Storms, rescue, evil, lass · question |
| event\_say · 2>5>48>51 | e.message:findi("hail") → otherwise → NPC.Race == 8 → otherwise | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L52) Hullo, ancient, neither, storms, heard, years · question |
| event\_say · 2>5>54>55 | e.message:findi("hail") → otherwise → NPC.Race == 9 → NPC.Gender == 0 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L56) nuthin, alone, leav · question |
| event\_say · 2>5>54>57 | e.message:findi("hail") → otherwise → NPC.Race == 9 → otherwise | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L58) Wut · question |
| event\_say · 2>5>60>61 | e.message:findi("hail") → otherwise → NPC.Race == 10 → NPC.Gender == 0 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L62) Dem, Storms, smooshers, smoosher, bigger, smoosh, strong |
| event\_say · 2>5>60>63 | e.message:findi("hail") → otherwise → NPC.Race == 10 → otherwise | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L64) Askr, Storms, safetee, elfie, frum, nice, puny · directions |
| event\_say · 2>5>66>67 | e.message:findi("hail") → otherwise → NPC.Race == 11 → NPC.Gender == 0 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L68) Karana, stranded, crusade, leaving, assure, won't · question |
| event\_say · 2>5>66>69 | e.message:findi("hail") → otherwise → NPC.Race == 11 → otherwise | [L70 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L70) though, quite, shys · standing |
| event\_say · 2>5>72>73 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 0 | [L74 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L74) haven't, anyone, brings, figure, friend · directions |
| event\_say · 2>5>72>75>76 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → player.Gender == 0 | [L77 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L77) Most, different, strangers, handsome, stranger, yourself · greeting |
| event\_say · 2>5>72>75>78 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → otherwise | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L79) rat-faced, between, special, little, pretty |
| event\_say · 2>5>82>83 | e.message:findi("hail") → otherwise → NPC.Race == 128 → NPC.Gender == 0 | [L84 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L84) someone, caves, finds, down, hope |
| event\_say · 2>5>82>85 | e.message:findi("hail") → otherwise → NPC.Race == 128 → otherwise | [L86 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L86) Krelk, everyone, drifter, calls, least, story · question |
| event\_say · 2>5>88>89 | e.message:findi("hail") → otherwise → NPC.Race == 130 → NPC.Gender == 0 | [L90 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L90) Someone, talking, visitor, saying, caves |
| event\_say · 2>5>88>91 | e.message:findi("hail") → otherwise → NPC.Race == 130 → otherwise | [L92 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L92) destruction, donfines, marooned, haven't, heavens |
| event\_say · 2>5>94 | e.message:findi("hail") → otherwise → otherwise | [L95 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_abandoned_wanderer.lua#L95) Storms, lookout, leave, best, work · standing |

## T03217

**an aimless adventurer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua)

NPC candidates 210050, 210052, 210053, 210054, 210066, 210067, 210068, 210069, 210070, 210071, 210072, 210073, 210216, 210432, 210433, 210434, 210435, 210436

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → NPC.Appearance == 3 | [L4 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L4) Whoever, asleep, alone, leave, worse, best · standing |
| event\_say · 2>5>6>7 | e.message:findi("hail") → otherwise → NPC.Race == 1 → NPC.Gender == 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L8) What's, You're, Maybe, You'd, Right, misfortune, stranded, stranger, wretched, winding · greeting, question |
| event\_say · 2>5>6>9 | e.message:findi("hail") → otherwise → NPC.Race == 1 → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L10) What's, shipwrecked, unfortunate, hopefully, stranded, haven't · question |
| event\_say · 2>5>12>13 | e.message:findi("hail") → otherwise → NPC.Race == 2 → NPC.Gender == 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L14) Graar, beasts-a-plenty, agitated, dilegent, sneaking, watching · question |
| event\_say · 2>5>12>15 | e.message:findi("hail") → otherwise → NPC.Race == 2 → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L16) Askr, progress, haven't, outside, updates, chance · question |
| event\_say · 2>5>18>19 | e.message:findi("hail") → otherwise → NPC.Race == 3 → NPC.Gender == 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L20) Had, dumbfounding, ill-fated, cruiser, scholar, scrolls |
| event\_say · 2>5>18>21 | e.message:findi("hail") → otherwise → NPC.Race == 3 → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L22) Maybe, Storms, someone, always, beaten, didn't, follow |
| event\_say · 2>5>24>25 | e.message:findi("hail") → otherwise → NPC.Race == 4 → NPC.Gender == 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L26) Storms, Karana, peaceful, doesn't, imagine, nature, can't |
| event\_say · 2>5>24>27 | e.message:findi("hail") → otherwise → NPC.Race == 4 → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L28) Storms, Sigh, aggressive, listened, warnings, figured, realize · question |
| event\_say · 2>5>30>31 | e.message:findi("hail") → otherwise → NPC.Race == 5 → NPC.Gender == 0 | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L32) sulking, glaces, merely, solemn, eyes |
| event\_say · 2>5>30>33 | e.message:findi("hail") → otherwise → NPC.Race == 5 → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L34) happened, stranded, brother, getting, myself · directions |
| event\_say · 2>5>36>37 | e.message:findi("hail") → otherwise → NPC.Race == 6 → NPC.Gender == 0 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L38) Hmm, Mind, business, possibly, looking · question |
| event\_say · 2>5>36>39 | e.message:findi("hail") → otherwise → NPC.Race == 6 → otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L40) Storms, peacefully, eternal, always, amidst, dreams · directions, question |
| event\_say · 2>5>42>43 | e.message:findi("hail") → otherwise → NPC.Race == 7 → NPC.Gender == 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L44) Storms, shadows, forest, itself, secret, known |
| event\_say · 2>5>42>45 | e.message:findi("hail") → otherwise → NPC.Race == 7 → otherwise | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L46) answer, mighty, within, heard, lives |
| event\_say · 2>5>48>49 | e.message:findi("hail") → otherwise → NPC.Race == 8 → NPC.Gender == 0 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L50) Hullo, Storms, rescue, evil, lass · question |
| event\_say · 2>5>48>51 | e.message:findi("hail") → otherwise → NPC.Race == 8 → otherwise | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L52) Hullo, ancient, neither, storms, heard, years · question |
| event\_say · 2>5>54>55 | e.message:findi("hail") → otherwise → NPC.Race == 9 → NPC.Gender == 0 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L56) nuthin, alone, leav · question |
| event\_say · 2>5>54>57 | e.message:findi("hail") → otherwise → NPC.Race == 9 → otherwise | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L58) Wut · question |
| event\_say · 2>5>60>61 | e.message:findi("hail") → otherwise → NPC.Race == 10 → NPC.Gender == 0 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L62) Dem, Storms, smooshers, smoosher, bigger, smoosh, strong |
| event\_say · 2>5>60>63 | e.message:findi("hail") → otherwise → NPC.Race == 10 → otherwise | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L64) Askr, Storms, safetee, elfie, frum, nice, puny · directions |
| event\_say · 2>5>66>67 | e.message:findi("hail") → otherwise → NPC.Race == 11 → NPC.Gender == 0 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L68) Karana, stranded, crusade, leaving, assure, won't · question |
| event\_say · 2>5>66>69 | e.message:findi("hail") → otherwise → NPC.Race == 11 → otherwise | [L70 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L70) though, quite, shys · standing |
| event\_say · 2>5>72>73 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 0 | [L74 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L74) haven't, anyone, brings, figure, friend · directions |
| event\_say · 2>5>72>75>76 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → player.Gender == 0 | [L77 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L77) Most, different, strangers, handsome, stranger, yourself · greeting |
| event\_say · 2>5>72>75>78 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → otherwise | [L79 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L79) rat-faced, between, special, little, pretty |
| event\_say · 2>5>82>83 | e.message:findi("hail") → otherwise → NPC.Race == 128 → NPC.Gender == 0 | [L84 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L84) someone, caves, finds, down, hope |
| event\_say · 2>5>82>85 | e.message:findi("hail") → otherwise → NPC.Race == 128 → otherwise | [L86 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L86) Krelk, everyone, drifter, calls, least, story · question |
| event\_say · 2>5>88>89 | e.message:findi("hail") → otherwise → NPC.Race == 130 → NPC.Gender == 0 | [L90 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L90) Someone, talking, visitor, saying, caves |
| event\_say · 2>5>88>91 | e.message:findi("hail") → otherwise → NPC.Race == 130 → otherwise | [L92 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L92) destruction, donfines, marooned, haven't, heavens |
| event\_say · 2>5>94 | e.message:findi("hail") → otherwise → otherwise | [L95 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/an_aimless_adventurer.lua#L95) Storms, lookout, leave, best, work · standing |

## T03205

**Askr the Lost** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua)

NPC candidates 210062

**Inputs** · hail / massive problem / it was me / paying attention / yes / continue / bastion of thunder

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L9 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L9) Askr, Bah, Leave, weather-worn, surprising, obviously, permeates, apparent · standing, question |
| file · - | — | [L10 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L10) Askr, Lost, elsewhere, misery, rhymed, busy, hear · question |
| file · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L11) Askr, irritated, becoming, constant, drinking, slightly · standing |
| file · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L13) Askr, revelation, possible, truthful, appears, drunken · question |
| file · - | — | [L14 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L14) Askr, Lost, Truly, individual, reasonable, attention, important, accursed · directions, question |
| file · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L15) \[continue\] · Askr, Lost, Karana's, Alas, Originally, Over, Mount, Grenidor, encountered, plundering, beautiful, creatures, pillaging · directions |
| file · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L16) \[continue\] · Askr, Lost, Grenidor, Srerendi, Shores, Born, Krendic, Sands, Chaos, Kelek, Vor, Forest, Tears, surroundings · directions |
| file · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L17) Askr, Lost, Srerendi, Krendic, Kelek, Vor, fulfilling, defeating, acquired, denizens, factions · request, hunt |
| file · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L19) Askr, Bastion, Thunder, imperative, thunderous, remnants, restored, glimmer |
| file · - | — | [L20 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L20) Askr, Lost, Leaders, Bastion, Thunder, reluctance, thunderous, medallion, combined, entirely · directions, standing |
| file · - | — | [L22 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L22) Askr, Lost, Mount, Grenidor, transported, thunderous, difficult, eternally, medallion · request |
| file · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L23) Askr, Lost, Bastion, Thunder, imperative, thunderous, restored, reaches, scourge · greeting |
| file · - | — | [L24 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L24) Askr, Lost, Bastion, Thunder, thunderous, returned, rightful, already, balance · request, question |
| file · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L25) Askr, Hrmph, Going, Bah, destruction, everywhere, plundering, drunkenly, pillaging · question |
| file · - | — | [L26 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L26) Askr, Lost, Seek, adversary, greatness, mightiest, continue, yourself · request, directions, standing |
| file · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L27) Askr, Lost, defeating, friend, giants, forth, giant |
| file · - | — | [L28 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L28) Askr, questioning, clarify, doesn't, glances, merely |
| event\_timer · 49 | entries == 0 | stop\_timer e.timer |
| GetState · 59>62 | not stateTable\[name\] → entries == 0 | set\_timer "checkreset", 15000 |
| event\_say · - | — | GetState GetState name, karana |
| event\_say · 85>87>89 | karana == 0 → e.message:findi("hail") → headTable\[name\] | [L90 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L90) variable • SetState SetState name, state |
| event\_say · 85>87>95 | karana == 0 → e.message:findi("hail") → state \<= 3 | [L96 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L96) variable • SetState SetState name, state + 1 |
| event\_say · 85>100 | karana == 0 → e.message:findi("massive problem") | [L101 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L101) variable |
| event\_say · 85>103>104 | karana == 0 → e.message:findi("it was me") → state == 6 | [L105 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L105) variable • SetState SetState name, state + 1 |
| event\_say · 85>109>110 | karana == 0 → e.message:findi("paying attention") → state == 7 | [L111 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L111) variable • SetState SetState name, state + 1 |
| event\_say · 85>115>116 | karana == 0 → e.message:findi("yes") → state == 6 or state == 7 | [L117 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L117) variable • SetState SetState name, state + 1 |
| event\_say · 85>121>122 | karana == 0 → e.message:findi("continue") → state == 8 or state == 9 | [L123 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L123) variable • SetState SetState name, state + 1 |
| event\_say · 85>121>122>124 | karana == 0 → e.message:findi("continue") → state == 8 or state == 9 → state == 9 | SummonCursorItem Askr's Bag of Verity #17192 |
| event\_say · 85>121>128 | karana == 0 → e.message:findi("continue") → state \> 9 | [L129 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L129) variable |
| event\_say · 133>135 | karana == 1 → e.message:findi("hail") | [L136 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L136) variable |
| event\_say · 133>138 | karana == 1 → e.message:findi("bastion of thunder") | [L139 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L139) variable • SummonCursorItem Askr's Bag of Verity #17192 • SetState SetState name, state + 1 |
| event\_say · 144>146 | karana \>= 2 → e.message:findi("hail") | [L147 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L147) variable |
| event\_trade · 158 | Storm Giant Head #28749 -- wind giant head or Storm Giant Head #28781 -- desert giant head or Storm Giant Head #28782 | [L163 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L163) variable • QuestReward none · XP 1 · coin 0c 0s 0g 0p • SummonCursorItem Storm Giant Head #11486 • SetState SetState player.Name, 6 |
| event\_trade · 170 | Askr's Sealed Bag of Verity #11487 |  |
| event\_trade · 170>172 | Askr's Sealed Bag of Verity #11487 → karana == 0 | [L173 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L173) variable • [L176 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L176) character, received, flag • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • set\_global "karana", "1", 5, "F" • SetState SetState player.Name, 12 |
| event\_trade · 181 | Esoteric Meld #11488 |  |
| event\_trade · 181>183 | Esoteric Meld #11488 → karana == 1 | [L186 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L186) Askr, nothingness, disappears, medallion, mystical, settles • [L187 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L187) variable • [L188 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L188) character, received, flag • QuestReward none · XP 10000 · coin 0c 0s 0g 0p • set\_global "karana", "2", 5, "F" |
| event\_trade · 181>189 | Esoteric Meld #11488 → otherwise | [L190 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Askr_the_Lost.lua#L190) variable • SummonCursorItem Esoteric Meld #11488 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03206

**Bittrik the Unkempt** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua)

NPC candidates 210061

**Inputs** · kingdom / giant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L8 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L8) Bittrik, Unkempt, Pardon, Bittrik's, Looking, Kingdom, Lok, Storms, ill-tempered, expecting, favorites, revolving, somewhere · standing, question |
| file · - | — | [L10 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L10) \[continue\] · Bittrik, Unkempt, Most, particularly, interested, population, beginning, creatures · question |
| file · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L11) \[continue\] · Bittrik, Unkempt, Plains, Lost, Souls, Srerendi, mountainous, vegetation, appealing, homelands, shipwreck · directions |
| file · - | — | [L12 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L12) \[continue\] · Bittrik, Unkempt, Dissatisfied, short-tempered, exploration, outnumbered, certainly, outsiders · directions |
| file · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L13) \[continue\] · Bittrik, Unkempt, Rocks, blistering, collection, overheated, reminisced, creatures · directions |
| file · - | — | [L14 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L14) \[continue\] · Bittrik, Unkempt, Had, foreshadowing, eventually, experience, vegetation, questions · standing, conflict, question |
| file · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L15) \[continue\] · Bittrik, Unkempt, glistening, thoroughly, realizing, continue, quenched · request |
| file · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L16) \[continue\] · Bittrik, Unkempt, civilization, continue, strolled, believe, densely |
| file · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L17) \[continue\] · Bittrik, Unkempt, Storms, surrounding, tranquility, altogether, disturbing, continue · standing |
| file · - | — | [L18 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L18) Bittrik, Unkempt, That's, Kingdom, Lok, Storms, tribulations, interested, wonderful, dragged, stories · question |
| file · - | — | [L20 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L20) \[continue\] · Bittrik, Unkempt, Aha, Lok, thoughtless, adversary, creatures, dignified, enchanted |
| file · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L21) \[continue\] · Bittrik, Unkempt, Centuries, Kingdom, Lok, Yet, Norrath, mean-spirited, aggressors, diabolical, oppressive, tyrannical · standing |
| file · - | — | [L22 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L22) \[continue\] · Bittrik, Unkempt, Little, Lok, Year, Krrovok, Tor, Translated, Deliverer, Doom, orchestrating, destruction, eliminating, horrifying |
| file · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L23) \[continue\] · Bittrik, Unkempt, Lok, Arch, Mage, Loknite, discipline, knighthood, principles, continue, learning · standing |
| file · - | — | [L24 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L24) \[continue\] · Bittrik, Unkempt, Drornok, Tok, Lok, Noble, Hero, Arch, Mage's, continue, destined, people's, training, chanted · request, standing |
| file · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L25) \[continue\] · Bittrik, Unkempt, Drornok, Tok, Lok, Arch, Mage, Alone, Krrovok, Tor, Kingdom, dedication, stronghold, hardships · hunt, directions |
| file · - | — | [L26 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L26) \[continue\] · Bittrik, Unkempt, Drornok, Lok, Krrovok, overwhelming, bolstering, heartfelt, lonliness, sprouting |
| file · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L27) \[continue\] · Bittrik, Unkempt, Despite, Drornok, Loknite, Hero, Lok, incantations, elementals, exhausting, gangrenous, dragonite · request, conflict |
| file · - | — | [L28 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L28) \[continue\] · Bittrik, Unkempt, Drornok, everlasting, unrelenting, elementals, ferocious, instilled · warning |
| file · - | — | [L29 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L29) \[continue\] · Bittrik, Unkempt, Drornok, Tok, Lok, Lokian, Krrovok, Tor, bone-shattering, determination, dragonite, monstrous, continue · hunt |
| file · - | — | [L30 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L30) \[continue\] · Bittrik, Unkempt, However, Drornok, Krrovok, fledgling, repenting, chanting, continue, wizard's |
| file · - | — | [L31 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L31) \[continue\] · Bittrik, Unkempt, Alas, Drornok, Lok, Krrovok, hysterically, incantations, contempt, continue, finished |
| file · - | — | [L32 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L32) \[continue\] · Bittrik, Unkempt, Drornok, Deep, Grenidor, However, everlasting, indigenous, shoulders, smoldered, continue · directions |
| file · - | — | [L33 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L33) \[continue\] · Bittrik, Unkempt, Loknites, Over, Storms, leadership, mountains, continue, eternity, servants |
| file · - | — | [L34 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L34) Bittrik, Unkempt, Drornok, Tok, Lok, Kingdom, King, Grenidor, Storms, cantankerously, entranced, brooding, claiming, another · question |
| event\_timer · 56 | entries == 0 | stop\_timer e.timer |
| event\_say · 66>69 | not stateTable\[name\] → entries == 0 | set\_timer "checkreset", 15000 |
| event\_say · 77 | RESPONSES\[state\] ~= "" | [L78 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L78) variable |
| event\_say · 80>81 | otherwise → e.message:findi("kingdom") | [L83 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L83) variable |
| event\_say · 80>86 | otherwise → e.message:findi("giant") | [L88 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Bittrik_the_Unkempt.lua#L88) variable |

## T03207

**Dolshak the Ornery** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Dolshak_the_Ornery.lua)

NPC candidates 210468

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(210251) | depop\_with\_timer |
| event\_spawn · - | — | set\_timer "depop1", 900000 |
| event\_spawn · - | — | set\_timer "depop2", 4200000 |
| event\_timer · - | — | depop\_with\_timer |

## T03218

**Drornok** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Drornok.lua)

NPC candidates 210469

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| DeathEvent · 63 | killed \> 31 | spawn\_condition "postorms", 1, 0 • unique\_spawn Drornok\_Tok\_Vo\`Lok · DRORNOK\_TYPE, 0, 0, -46, -180, -574, 0 • spawn2 eq.ChooseRandom(CAVE\_TYPES\[1\], CAVE\_TYPES\[2\], CAVE\_TYPES\[3\], CAVE\_TYPES\[4\]), 0, 0, coords\[1\], coords\[2\], coords\[3\], 0 |
| DrornokDeathEvent · - | — | SetTimer 3000000 + math.random(0, 600000) |
| DrornokDeathEvent · - | — | spawn\_condition "postorms", 1, 1 |
| DrornokCombatEvent · 87 | e.joined | set\_timer "adds", 120000 |
| DrornokCombatEvent · 89 | otherwise | stop\_timer "adds" |
| DrornokTimerEvent · 95 | e.timer == "adds" | spawn2 eq.ChooseRandom(ADD\_TYPES\[1\], ADD\_TYPES\[2\], ADD\_TYPES\[3\], ADD\_TYPES\[4\]), 0, 0, NPC.X + math.random(-30, 30), NPC.Y + math.random(-30, 30), NPC.Z + 5, 0 |
| AddSpawnEvent · - | — | set\_timer "depop", 180000 |
| AddTimerEvent · 115 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Drornok" Event.death id DeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Drornok" Event.spawn id AddSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Drornok" Event.combat id AddCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Drornok" Event.timer id AddTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Drornok" Event.death DRORNOK\_TYPE DrornokDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Drornok" Event.combat DRORNOK\_TYPE DrornokCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Drornok" Event.timer DRORNOK\_TYPE DrornokTimerEvent |
| event\_encounter\_load · - | — | spawn\_condition "postorms", 1, 1 |

## T03219

**Gurebk** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Gurebk.lua)

NPC candidates 210332

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TrashDeathCompleteEvent · 38 | gurebk and gurebk.valid | set\_timer "untarget", 3600000, gurebk |
| TrashSpawnEvent · 51 | gurebkActive | depop\_with\_timer |
| GurebkTimerEvent · 67>69 | e.timer == "adds" → adds \< 6 | spawn2 eq.ChooseRandom(ADDS\_TYPES\[1\], ADDS\_TYPES\[2\], ADDS\_TYPES\[3\], ADDS\_TYPES\[4\]), 0, 0, x + math.random(-100, 100), y + math.random(-100, -50), z, 0 |
| GurebkTimerEvent · 87 | e.timer == "untarget" | stop\_timer e.timer |
| GurebkCombatEvent · 99 | e.joined | set\_timer "adds", 20000 |
| GurebkCombatEvent · 102 | otherwise | stop\_timer "adds" |
| AddSpawnEvent · - | — | set\_timer "depop", 170000 |
| AddTimerEvent · 112 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Gurebk" Event.death\_complete id TrashDeathCompleteEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Gurebk" Event.spawn id TrashSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Gurebk" Event.death GUREBK\_TYPE GurebkDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Gurebk" Event.spawn GUREBK\_TYPE GurebkSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Gurebk" Event.timer GUREBK\_TYPE GurebkTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Gurebk" Event.combat GUREBK\_TYPE GurebkCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Gurebk" Event.spawn id AddSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Gurebk" Event.timer id AddTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Gurebk" Event.combat id AddCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Gurebk" Event.death id AddDeathEvent |

## T03220

**Jeplak** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Jeplak.lua)

NPC candidates 210403, 210472

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ActivateJeplak · 64 | jeplak and jeplak.valid | set\_timer "untarget", 3600000, jeplak |
| TrashDeathCompleteEvent · 95 | isFakeUp and not fakeActive and killed \>= 23 | CountDead CountDead SPAWNPOINT\_IDS1 |
| TrashDeathCompleteEvent · 95>98>114 | isFakeUp and not fakeActive and killed \>= 23 → allDead → range | spawn2 eq.ChooseRandom(TRASH\_GIANT\_TYPES\[1\], TRASH\_GIANT\_TYPES\[2\], TRASH\_GIANT\_TYPES\[3\]), 0, 0, x, y, -450, 0 |
| TrashDeathCompleteEvent · 95>98 | isFakeUp and not fakeActive and killed \>= 23 → allDead | ActivateJeplak ActivateJeplak FAKE\_JEPLAK\_TYPE |
| TrashDeathCompleteEvent · 124 | isRealUp and not realActive and killed \>= 34 | CountDead CountDead SPAWNPOINT\_IDS2 |
| TrashDeathCompleteEvent · 124>127 | isRealUp and not realActive and killed \>= 34 → allDead | ActivateJeplak ActivateJeplak REAL\_JEPLAK\_TYPE |
| TrashSpawnEvent · 136 | realActive | depop\_with\_timer |
| TrashSpawnEvent · 140>146 | fakeActive → id == mySpawnID | depop\_with\_timer |
| FakeDeathEvent · - | — | unique\_spawn Jeplak,\_Lord\_of\_Srerendi · REAL\_JEPLAK\_TYPE, 0, 0, 348, -3159, -440.5, 0 |
| FakeDeathEvent · - | — | unique\_spawn a\_confused\_castaway · CASTAWAY\_TYPE, 0, 0, 346, -2513, -455.56, 0 |
| FakeDeathEvent · 160 | killed \>= 34 | CountDead CountDead SPAWNPOINT\_IDS2 |
| FakeDeathEvent · 160>162 | killed \>= 34 → allDead | ActivateJeplak ActivateJeplak REAL\_JEPLAK\_TYPE |
| FakeSpawnEvent · - | — | depop\_all CASTAWAY\_TYPE |
| FakeTimerEvent · 178 | e.timer == "untarget" | stop\_timer e.timer |
| RealTimerEvent · 189 | e.timer == "adds" | spawn2 eq.ChooseRandom(ADDS\_TYPES\[1\], ADDS\_TYPES\[2\]), 0, 0, x + math.random(-100, 100), y + math.random(100, 200), z, 128 |
| RealTimerEvent · 198 | e.timer == "untarget" | stop\_timer e.timer • depop |
| RealCombatEvent · 216 | e.joined | set\_timer "adds", 60000 |
| RealCombatEvent · 219 | otherwise | stop\_timer "adds" |
| AddsSpawnEvent · - | — | set\_timer "depop", 57000 |
| AddsTimerEvent · 229 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.death\_complete id TrashDeathCompleteEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.spawn id TrashSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.death FAKE\_JEPLAK\_TYPE FakeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.spawn FAKE\_JEPLAK\_TYPE FakeSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.timer FAKE\_JEPLAK\_TYPE FakeTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.combat FAKE\_JEPLAK\_TYPE FakeCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.death REAL\_JEPLAK\_TYPE RealDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.timer REAL\_JEPLAK\_TYPE RealTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.combat REAL\_JEPLAK\_TYPE RealCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.spawn id AddsSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.timer id AddsTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Jeplak" Event.combat id AddsCombatEvent |

## T03208

**Krelk the Drifter** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Krelk_the_Drifter.lua)

NPC candidates 210051

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Krelk_the_Drifter.lua#L3) Krelk, flickering, engulfed, eternity, presence, appears |

## T03221

**MiniBosses** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/MiniBosses.lua)

NPC candidates 210467

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| MiniTimerEvent · 12 | e.timer == "storms" | spawn2 a\_tumultuous\_storm · STORM\_TYPE, 0, 0, x, y, z, 0 |
| MiniCombatEvent · 25 | e.joined | set\_timer "storms", 60000 |
| MiniCombatEvent · 27 | otherwise | stop\_timer "storms" |
| StormSpawnEvent · - | — | set\_timer "depop", 9000 |
| StormTimerEvent · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "MiniBosses" Event.timer id MiniTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "MiniBosses" Event.combat id MiniCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "MiniBosses" Event.spawn STORM\_TYPE StormSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "MiniBosses" Event.timer STORM\_TYPE StormTimerEvent |

## T03222

**Neffiken** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Neffiken.lua)

NPC candidates 210251

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TrashDeathCompleteEvent · 40 | neffiken and neffiken.valid | set\_timer "untarget", 3600000, neffiken |
| TrashSpawnEvent · 53 | neffikenActive | depop\_with\_timer |
| NeffikenDeathEvent · - | — | SetTimer math.random(900, 3600) \* 1000 |
| NeffikenSpawnEvent · - | — | depop\_with\_timer DOLSHAK\_TYPE |
| NeffikenTimerEvent · 72>73>90 | e.timer == "trees" → trees \< 8 → dist \> 50 and dist \< 100 | spawn2 t, 0, 0, x, y, sz + 5, 0 |
| NeffikenTimerEvent · 102 | e.timer == "untarget" | stop\_timer e.timer |
| NeffikenCombatEvent · 114 | e.joined | set\_timer "trees", 35000 |
| NeffikenCombatEvent · 117 | otherwise | stop\_timer "trees" |
| TreeSpawnEvent · - | — | set\_timer "depop", 170000 |
| TreeTimerEvent · 127 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Neffiken" Event.death\_complete id TrashDeathCompleteEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Neffiken" Event.spawn id TrashSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Neffiken" Event.spawn id TreeSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Neffiken" Event.timer id TreeTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Neffiken" Event.combat id TreeCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Neffiken" Event.death id TreeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Neffiken" Event.death NEFFIKEN\_TYPE NeffikenDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Neffiken" Event.spawn NEFFIKEN\_TYPE NeffikenSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Neffiken" Event.timer NEFFIKEN\_TYPE NeffikenTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Neffiken" Event.combat NEFFIKEN\_TYPE NeffikenCombatEvent |

## T03225

**player** · dialogue, quest lead, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 4>14 | door\_id == 4 → karana \< 2 or mavuin \< 3 | [L15 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/player.lua#L15) location, mystic, planar, search, shrine |
| event\_click\_door · 4>16 | door\_id == 4 → otherwise | [L18 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/player.lua#L18) Talisman, Thunderous, Foyer, Bastion, Thunder, gleams, mighty, reacts, shrine, forth • [L19 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/player.lua#L19) character, received, flag • set\_global "karana", "3", 5, "F" |
| event\_click\_door · 4>16>21 | door\_id == 4 → otherwise → NPC:HasZoneFlag(209) == false | SetZoneFlag 209 |

## T03223

**Relv** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua)

NPC candidates 210459, 210460, 210090, 210470, 210488, 210489, 210486, 210487

**Inputs** · hail / destruction \| continue / continue / courageous / ready / ready to return

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| MoveGroup · 26>30>31 | group and group:GroupCount() \> 0 → member.valid → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 40>46>48 | raid and raid.valid → member and member.valid and raid:GetGroup(member.Name) == raidGroupID → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 56 | otherwise | MovePC zone, x, y, z, h\*2 |
| CheckRemoveFromTrial · 83>85>86>88>89 | clientList → client.valid and client.Y \> 3000 → not client.GM → n \> limit → limit == 0 | [L90 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L90) Relv, Mysterious, powerful, pulled, pushed, brush, green |
| CheckRemoveFromTrial · 83>85>86>88 | clientList → client.valid and client.Y \> 3000 → not client.GM → n \> limit | MovePC 210, x, y, z, h |
| StartEvent · - | — | unique\_spawn a\_decrepit\_ent · DECREPIT\_TYPE, 0, 0, -1017, 6055, -486, 192 |
| StartEvent · - | — | spawn2 eq.ChooseRandom(BLAZING\_TYPE, BURNING\_TYPE), 16, 0, x, y, z, 0 |
| EndEvent · - | — | depop\_all BLAZING\_TYPE |
| EndEvent · - | — | depop\_all BURNING\_TYPE |
| EndEvent · - | — | depop\_all FALTO\_TYPE |
| EndEvent · - | — | depop\_all MEPHEEKA\_TYPE |
| EndEvent · - | — | depop\_all VIVACIOUS\_TYPE |
| EndEvent · - | — | depop\_all DECREPIT\_TYPE |
| MephitDeathEvent · - | — | spawn2 a\_fiery\_mepheeka · MEPHEEKA\_TYPE, 0, 0, x + math.random(-15, 15), y + math.random(-15, 15), z, 0 |
| MephitDeathEvent · 146 | not elist:IsMobSpawnedByNpcTypeID(BLAZING\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(BURNING\_TYPE) | unique\_spawn Falto,\_Lord\_of\_Thunder · FALTO\_TYPE, 0, 0, -574, 5469, -480, 0 |
| BossTimerEvent · 153 | e.timer == "adds" | spawn2 eq.ChooseRandom(ADD1\_TYPE, ADD2\_TYPE), 0, 0, x + math.random(-30, 30), y + math.random(-30, 30), z, 0 |
| BossCombatEvent · 166 | e.joined | set\_timer "adds", 60000 |
| BossCombatEvent · 169 | otherwise | stop\_timer "adds" |
| BossDeathEvent · - | — | depop\_all DECREPIT\_TYPE |
| BossDeathEvent · - | — | unique\_spawn a\_vivacious\_ent · VIVACIOUS\_TYPE, 0, 0, -1017, 6055, -486, 192 |
| DecrepitSpawnEvent · - | — | set\_timer "check", 30000 |
| DecrepitSpawnEvent · - | — | set\_timer "appearance", 1000 |
| DecrepitSpawnEvent · - | — | set\_timer "event", 10800000 |
| DecrepitTimerEvent · 188 | e.timer == "check" | CheckRemoveFromTrial CheckRemoveFromTrial 24, -1795, -2059, -470, 0 |
| DecrepitTimerEvent · 191 | e.timer == "appearance" | stop\_timer e.timer • SetAppearance 3 |
| DecrepitTimerEvent · 195 | e.timer == "event" | CheckRemoveFromTrial CheckRemoveFromTrial 0, 1562, 2088, -450, 0 • stop\_timer "check" • EndEvent EndEvent |
| VivaciousSpawnEvent · - | — | set\_timer "check", 20000 |
| VivaciousTimerEvent · 208>209 | e.timer == "check" → not IsClientInTrial() | EndEvent EndEvent |
| RelvSayEvent · 222>226 | e.message:findi("hail") → hails == 1 | [L227 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L227) Were, Unfortunately, undertakings, destruction, altogether, dangerous, dwelling · greeting |
| RelvSayEvent · 222>230 | e.message:findi("hail") → hails == 2 | [L231 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L231) Relv, Hmm, considerably, conversing, individual, hindrance, continue · greeting, question |
| RelvSayEvent · 222>233 | e.message:findi("hail") → hails == 3 | [L234 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L234) Relv, Certainly, vocabulary, someone, suppose, assist, deeper · greeting |
| RelvSayEvent · 222>236 | e.message:findi("hail") → hails == 4 | [L237 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L237) intelligent, harassment, repeating, presence, yourself |
| RelvSayEvent · 222>239 | e.message:findi("hail") → hails \>= 5 | [L240 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L240) Relv, ignores, merely, sighs |
| RelvSayEvent · 243>245 | state == 1 and (e.message:findi("destruction") or e.message:findi("continue")) → hails \> 1 | [L246 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L246) \[continue\] · Relv, apprehensively, continue, entirely, somewhat, whatever |
| RelvSayEvent · 243>247 | state == 1 and (e.message:findi("destruction") or e.message:findi("continue")) → otherwise | [L248 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L248) \[continue\] · Relv, Mysterious, continue, whatever, yourself, courage, someone |
| RelvSayEvent · 252>254 | state \> 1 and e.message:findi("continue") → state == 2 | [L255 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L255) \[continue\] · Relv, Unfortunately, destruction, disturbance, clearing, continue, outsider · hunt, directions, standing |
| RelvSayEvent · 252>258>259 | state \> 1 and e.message:findi("continue") → state == 3 → hails \> 1 | [L260 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L260) While, preparations, overbearing, courageous, patiently, suffering · hunt |
| RelvSayEvent · 252>258>261 | state \> 1 and e.message:findi("continue") → state == 3 → otherwise | [L262 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L262) preparations, courageous, patiently, suffering, whatever · hunt |
| RelvSayEvent · 267>268 | state == 4 and e.message:findi("courageous") → not eventActive and not IsClientInTrial() | [L269 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L269) clearing, strength, whatever, parties, pulled • StartEvent StartEvent |
| RelvSayEvent · 273>275 | e.message:findi("ready") → not eventActive or groups \>= 4 | [L276 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L276) Relv, another, appears, longer, passed, brush |
| RelvSayEvent · 273>277 | e.message:findi("ready") → otherwise | [L278 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L278) Relv, powerfully, surrounds, brushes, burning, beyond • MoveGroup MoveGroup 210, player, 100, -1087, 6040, -483, 103 |
| RelvSayEvent · 284>285>286 | state \> 0 → not sayStateTable\[name\] → entries == 0 | set\_timer "checkreset", 20000 |
| RelvTimerEvent · 315 | entries == 0 | stop\_timer e.timer |
| RelvTradeEvent · 324 | Lightning Crystals #28784 | [L325 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L325) Lord, Thunder, terrorizing, gratitude, maniacal, returned, forests · request, gratitude, question • QuestReward Ruby Pendant with a Gold Chain #7755 · XP 50000 · coin 0c 0s 0g 0p |
| RelvTradeEvent · - | — | return\_items NPC, player, e.trade |
| VivaciousSayEvent · 333 | e.message:findi("hail") | [L334 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L334) Lord, Thunder, Relv, reflection, understand, generous, maniacal, getting · request, gratitude |
| VivaciousSayEvent · 336 | e.message:findi("ready to return") | [L337 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/Relv.lua#L337) Relv, Mysterious, underbrush, understand, ancient, dialect, chants • MoveGroup MoveGroup 210, player, 150, 1562, 2088, -450, 28 |
| AddSpawnEvent · - | — | set\_timer "depop", 180000 |
| AddTimerEvent · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.death\_complete BLAZING\_TYPE MephitDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.death\_complete BURNING\_TYPE MephitDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.say RELV\_TYPE RelvSayEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.trade RELV\_TYPE RelvTradeEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.timer RELV\_TYPE RelvTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.death FALTO\_TYPE BossDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.timer FALTO\_TYPE BossTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.combat FALTO\_TYPE BossCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.spawn ADD1\_TYPE AddSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.spawn ADD2\_TYPE AddSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.timer ADD1\_TYPE AddTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.timer ADD2\_TYPE AddTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.combat ADD1\_TYPE AddCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.combat ADD2\_TYPE AddCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.spawn DECREPIT\_TYPE DecrepitSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.timer DECREPIT\_TYPE DecrepitTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.timer VIVACIOUS\_TYPE VivaciousTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.spawn VIVACIOUS\_TYPE VivaciousSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Relv" Event.say VIVACIOUS\_TYPE VivaciousSayEvent |

## T03226

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Drornok" |
| file · - | — | load\_encounter "Jeplak" |
| file · - | — | load\_encounter "Gurebk" |
| file · - | — | load\_encounter "Neffiken" |
| file · - | — | load\_encounter "StonRuak" |
| file · - | — | load\_encounter "MiniBosses" |
| file · - | — | load\_encounter "Relv" |

## T03224

**StonRuak** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/encounters/StonRuak.lua)

NPC candidates 210471

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TrashDeathCompleteEvent · - | — | spawn2 eq.ChooseRandom(TRASH2\_TYPES\[1\], TRASH2\_TYPES\[2\]), 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| Trash2DeathCompleteEvent · - | — | unique\_spawn Ston\`Ruak,\_Ancient\_of\_the\_Trees · STONRUAK\_TYPE, 0, 0, -206, 669, -368, 167 |
| TrashSpawnEvent · 68 | phase2 or stonruakUp | depop\_with\_timer |
| StonruakTimerEvent · 86>87 | e.timer == "adds" → adds \< 8 | spawn2 t, 0, 0, x, y, sz + 5, 0 |
| StonruakCombatEvent · 115 | e.joined | set\_timer "adds", 35000 |
| StonruakCombatEvent · 117 | otherwise | stop\_timer "adds" |
| TotemSpawnEvent · - | — | set\_timer "depop", 170000 |
| TotemTimerEvent · 126 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "StonRuak" Event.death\_complete id TrashDeathCompleteEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StonRuak" Event.spawn id TrashSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StonRuak" Event.death\_complete id Trash2DeathCompleteEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StonRuak" Event.spawn id TotemSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StonRuak" Event.timer id TotemTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StonRuak" Event.combat id TotemCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StonRuak" Event.death id TotemDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StonRuak" Event.death STONRUAK\_TYPE StonruakDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StonRuak" Event.spawn STONRUAK\_TYPE StonruakSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StonRuak" Event.timer STONRUAK\_TYPE StonruakTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "StonRuak" Event.combat STONRUAK\_TYPE StonruakCombatEvent |

## T03209

**Wembly the Forlorn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Wembly_the_Forlorn.lua)

NPC candidates 210060

**Inputs** · hail / done / key / agree to help / tied to the mast / Diaku / Drunder

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \<= 4 → e.message:findi("hail") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Wembly_the_Forlorn.lua#L6) \[done\] · grumbles, breath, saying, shout, done · question |
| event\_say · 4>7 | player:GetFaction(NPC) \<= 4 → e.message:findi("done") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Wembly_the_Forlorn.lua#L8) \[key\] · Weren't, attention, gathered, together, paying, pieces · request, question |
| event\_say · 4>9 | player:GetFaction(NPC) \<= 4 → e.message:findi("key") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Wembly_the_Forlorn.lua#L10) \[agree to help\] · Key, attention, skulled, aren't, paying, really |
| event\_say · 4>11 | player:GetFaction(NPC) \<= 4 → e.message:findi("agree to help") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Wembly_the_Forlorn.lua#L12) \[tied to the mast\] · Wonder, assistance, survived, haven't, trapped, little · question |
| event\_say · 4>13 | player:GetFaction(NPC) \<= 4 → e.message:findi("tied to the mast") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Wembly_the_Forlorn.lua#L14) \[Diaku\] · Diaku, Raiders, attacked, floating, pillaged, shipping, filthy |
| event\_say · 4>15 | player:GetFaction(NPC) \<= 4 → e.message:findi("Diaku") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Wembly_the_Forlorn.lua#L16) \[Drunder\] · Diaku, Pay, Karana's, Drunder, attention, attacked, fighting, appear, source · hunt, trade |
| event\_say · 4>17 | player:GetFaction(NPC) \<= 4 → e.message:findi("Drunder") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Wembly_the_Forlorn.lua#L18) Drunder, Fortress, Zek, Zeks, Diaku, access, course, easily, mortal, myself · request, hunt, directions, standing |
| event\_say · 20 | otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Wembly_the_Forlorn.lua#L21) dedication, discuss, matters, cause, prove |
| event\_trade · 28 | Quarter of a Diaku Emblem #29216 + Quarter of a Diaku Emblem #29217 + Quarter of a Diaku Emblem #29218 + Quarter of a Diaku Emblem #29219 |  |
| event\_trade · 28>30 | Quarter of a Diaku Emblem #29216 + Quarter of a Diaku Emblem #29217 + Quarter of a Diaku Emblem #29218 + Quarter of a Diaku Emblem #29219 → player:GetFaction(NPC) \<= 4 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Wembly_the_Forlorn.lua#L32) What's, Four, Diaku, Emblem, companions, together, avenge, indeed, pieces · request, hunt, directions, question • Faction Askr the Lost #1609 5 • Faction Storm Guardians #1618 5 • QuestReward Completed Diaku Emblem #29215 · exp 150000 |
| event\_trade · 28>51 | Quarter of a Diaku Emblem #29216 + Quarter of a Diaku Emblem #29217 + Quarter of a Diaku Emblem #29218 + Quarter of a Diaku Emblem #29219 → otherwise | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/postorms/Wembly_the_Forlorn.lua#L52) dedication, discuss, matters, cause, prove |
| event\_trade · - | — | return\_items NPC, player, e.trade |

