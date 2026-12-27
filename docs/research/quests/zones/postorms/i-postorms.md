# Plane of Storms · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i05020) · [](#i05047) · [a confused castaway](#i05052) · [a forgotten traveler](#i05053) · [a hleyta menn](#i05054) · [a hleytis maor](#i05055) · [a jotna fannsk](#i05056) · [a jotna her megir](#i05057) · [a Koka-Vor chieftain](#i05048) · [a Koka-Vor elder](#i05049) · [a Koka-Vor krovian](#i05050) · [a Koka-Vor senvar](#i05051) · [a Koka\`Vor advisor](#i05025) · [a Koka\`Vor bark spirit](#i05024) · [a lost soul](#i05058) · [a maligned ent](#i05059) · [a mangled traveller](#i05060) · [a manipulated ent](#i05061) · [a noxious scorponnis](#i05016) · [a restrained ent](#i05062) · [a roving cactore](#i05017) · [a roving scorpioco](#i05018) · [a spined cactoric](#i05019) · [a storm battered traveler](#i05063) · [a tempest toad](#i05022) · [a tempest toad](#i05064) · [a tempest torn traveler](#i05065) · [A tumultuous storm](#i05026) · [a vacillating loktole](#i05023) · [an abandoned wanderer](#i05066) · [an aimless adventurer](#i05067) · [an irmin fannsk](#i05068) · [an irmin her megir](#i05069) · [Askr the Lost](#i05027) · [Bittrik the Unkempt](#i05028) · [Darkened Chanting Woodspirit](#i05012) · [Dolshak the Ornery](#i05029) · [Drornok Tok Vo-Lok](#i05030) · [Drornok Trigger](#i05031) · [Faruek the Bold](#i05032) · [Gurebk Lord of Krendic](#i05013) · [Gurebk Lord of Krendic](#i05033) · [Jeplak Lord of Srerendi](#i05014) · [Jeplak Lord of Srerendi](#i05034) · [Krelk the Drifter](#i05035) · [Laruken the Rigid](#i05036) · [Neffiken Lord of Kelek-Vor](#i05015) · [Neffiken Lord of Kelek-Vor](#i05037) · [Paruek the Strong](#i05038) · [Pendubk the Turbulent](#i05039) · [player](#i05070) · [Solnebk the Unruly](#i05040) · [spawner](#i05021) · [Ston spawner](#i05042) · [Ston-Ruak, Ancient of Trees](#i05041) · [Swirling Monsoon Elemental](#i05043) · [Wembly the Forlorn](#i05044) · [Woodspirit Trigger](#i05045) · [Zertuken the Unyielding](#i05046)

## I05020

**** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/210252.lua)

NPC candidates 210252

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 50, NPC.X + 50, NPC.Y - 50, NPC.Y + 50 |
| event\_enter · 6>8 | player:Class() == "Shaman" → qglobals\["shaman\_epic"\] == "10" and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(210250) | spawn2 #Darkened\_Chanting\_Woodspirit · 210250, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I05047

**** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/_.lua)

Empty file. No dialogue inferred.

## I05052

**a confused castaway** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_confused_castaway.lua)

NPC candidates 210267

**Inputs** · hail / yes \| what did you do / jeplak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "appearance", 3 \* 1000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_confused_castaway.lua#L7) Wha, regrettable, anything, happened, peculiar, standing · question |
| event\_say · 8 | e.message:findi("yes") or e.message:findi("what did you do") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_confused_castaway.lua#L9) Srerendi, Storm, Deep, interlopers, punishment, nightmare, couldn't, believe · question |
| event\_say · 10 | e.message:findi("jeplak") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_confused_castaway.lua#L11) Right, Jeplak, Obviously, Farewell, distraction, apologize, building, another, anyone • unique\_spawn #Jeplak\_Lord\_of\_Srerendi · 210231, 0, 0, 349, -3163, -455, 0 • depop |
| event\_timer · 17 | e.timer == "appearance" | stop\_timer e.timer • SetAppearance 3 |

## I05053

**a forgotten traveler** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua)

NPC candidates 210072, 210161, 210193, 210065, 210076, 210049, 210203, 210116, 210129, 210215, 210074, 210128, 210170, 210209, 210132, 210168, 210174, 210217, 210154, 210169, 210204

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → NPC.Appearance == 3 | [L4 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L4) Whoever, asleep, alone, leave, worse, best · standing |
| event\_say · 2>5>6>7 | e.message:findi("hail") → otherwise → NPC.Race == 1 → NPC.Gender == 0 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L8) What's, You're, Maybe, You'd, Right, misfortune, stranded, stranger, wretched, winding · greeting, question |
| event\_say · 2>5>6>9 | e.message:findi("hail") → otherwise → NPC.Race == 1 → otherwise | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L10) What's, shipwrecked, unfortunate, hopefully, stranded, haven't · question |
| event\_say · 2>5>12>13 | e.message:findi("hail") → otherwise → NPC.Race == 2 → NPC.Gender == 0 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L14) Graar, beasts-a-plenty, agitated, dilegent, sneaking, watching · question |
| event\_say · 2>5>12>15 | e.message:findi("hail") → otherwise → NPC.Race == 2 → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L16) Askr, progress, haven't, outside, updates, chance · question |
| event\_say · 2>5>18>19 | e.message:findi("hail") → otherwise → NPC.Race == 3 → NPC.Gender == 0 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L20) Had, dumbfounding, ill-fated, cruiser, scholar, scrolls |
| event\_say · 2>5>18>21 | e.message:findi("hail") → otherwise → NPC.Race == 3 → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L22) Maybe, Storms, someone, always, beaten, didn't, follow |
| event\_say · 2>5>24>25 | e.message:findi("hail") → otherwise → NPC.Race == 4 → NPC.Gender == 0 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L26) Storms, Karana, peaceful, doesn't, imagine, nature, can't |
| event\_say · 2>5>24>27 | e.message:findi("hail") → otherwise → NPC.Race == 4 → otherwise | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L28) Storms, Sigh, aggressive, listened, warnings, figured, realize · question |
| event\_say · 2>5>30>31 | e.message:findi("hail") → otherwise → NPC.Race == 5 → NPC.Gender == 0 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L32) sulking, glaces, merely, solemn, eyes |
| event\_say · 2>5>30>33 | e.message:findi("hail") → otherwise → NPC.Race == 5 → otherwise | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L34) happened, stranded, brother, getting, myself · directions |
| event\_say · 2>5>36>37 | e.message:findi("hail") → otherwise → NPC.Race == 6 → NPC.Gender == 0 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L38) Hmm, Mind, business, possibly, looking · question |
| event\_say · 2>5>36>39 | e.message:findi("hail") → otherwise → NPC.Race == 6 → otherwise | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L40) Storms, peacefully, eternal, always, amidst, dreams · directions, question |
| event\_say · 2>5>42>43 | e.message:findi("hail") → otherwise → NPC.Race == 7 → NPC.Gender == 0 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L44) Storms, shadows, forest, itself, secret, known |
| event\_say · 2>5>42>45 | e.message:findi("hail") → otherwise → NPC.Race == 7 → otherwise | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L46) answer, mighty, within, heard, lives |
| event\_say · 2>5>48>49 | e.message:findi("hail") → otherwise → NPC.Race == 8 → NPC.Gender == 0 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L50) Hullo, Storms, rescue, evil, lass · question |
| event\_say · 2>5>48>51 | e.message:findi("hail") → otherwise → NPC.Race == 8 → otherwise | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L52) Hullo, ancient, neither, storms, heard, years · question |
| event\_say · 2>5>54>55 | e.message:findi("hail") → otherwise → NPC.Race == 9 → NPC.Gender == 0 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L56) nuthin, alone, leav · question |
| event\_say · 2>5>54>57 | e.message:findi("hail") → otherwise → NPC.Race == 9 → otherwise | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L58) Wut · question |
| event\_say · 2>5>60>61 | e.message:findi("hail") → otherwise → NPC.Race == 10 → NPC.Gender == 0 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L62) Dem, Storms, smooshers, smoosher, bigger, smoosh, strong |
| event\_say · 2>5>60>63 | e.message:findi("hail") → otherwise → NPC.Race == 10 → otherwise | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L64) Askr, Storms, safetee, elfie, frum, nice, puny · directions |
| event\_say · 2>5>66>67 | e.message:findi("hail") → otherwise → NPC.Race == 11 → NPC.Gender == 0 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L68) Karana, stranded, crusade, leaving, assure, won't · question |
| event\_say · 2>5>66>69 | e.message:findi("hail") → otherwise → NPC.Race == 11 → otherwise | [L70 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L70) though, quite, shys · standing |
| event\_say · 2>5>72>73 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 0 | [L74 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L74) haven't, anyone, brings, figure, friend · directions |
| event\_say · 2>5>72>75>76 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → player.Gender == 0 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L77) Most, different, strangers, handsome, stranger, yourself · greeting |
| event\_say · 2>5>72>75>78 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → otherwise | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L79) rat-faced, between, special, little, pretty |
| event\_say · 2>5>82>83 | e.message:findi("hail") → otherwise → NPC.Race == 128 → NPC.Gender == 0 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L84) someone, caves, finds, down, hope |
| event\_say · 2>5>82>85 | e.message:findi("hail") → otherwise → NPC.Race == 128 → otherwise | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L86) Krelk, everyone, drifter, calls, least, story · question |
| event\_say · 2>5>88>89 | e.message:findi("hail") → otherwise → NPC.Race == 130 → NPC.Gender == 0 | [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L90) Someone, talking, visitor, saying, caves |
| event\_say · 2>5>88>91 | e.message:findi("hail") → otherwise → NPC.Race == 130 → otherwise | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L92) destruction, donfines, marooned, haven't, heavens |
| event\_say · 2>5>94 | e.message:findi("hail") → otherwise → otherwise | [L95 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_forgotten_traveler.lua#L95) Storms, lookout, leave, best, work · standing |

## I05054

**a hleyta menn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_hleyta_menn.lua)

NPC candidates 210057, 210058, 210099

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Jeplak\_Lord\_of\_Srerendi · 210179, 0 |
| event\_death\_complete · - | — | signal #Jeplak\_Lord\_of\_Srerendi · 210231, 0 |

## I05055

**a hleytis maor** · partial · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_hleytis_maor.lua)

NPC candidates 210056

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Jeplak\_Lord\_of\_Srerendi · 210179, 0 |
| event\_death\_complete · - | — | signal #Jeplak\_Lord\_of\_Srerendi · 210231, 0 |

## I05056

**a jotna fannsk** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_jotna_fannsk.lua)

Empty file. No dialogue inferred.

## I05057

**a jotna her megir** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_jotna_her_megir.lua)

Empty file. No dialogue inferred.

## I05048

**a Koka-Vor chieftain** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_Koka-Vor_chieftain.lua)

NPC candidates 210236

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(210237) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(210236) | unique\_spawn Ston\`Ruak,\_Ancient\_of\_Trees · 210238, 0, 0, -207, 669, -374, 331 |

## I05049

**a Koka-Vor elder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_Koka-Vor_elder.lua)

NPC candidates 210237

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(210237) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(210236) | unique\_spawn Ston\`Ruak,\_Ancient\_of\_Trees · 210238, 0, 0, -207, 669, -374, 331 |

## I05050

**a Koka-Vor krovian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_Koka-Vor_krovian.lua)

NPC candidates 210088

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Ston\_spawner · 210264, 1 |

## I05051

**a Koka-Vor senvar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_Koka-Vor_senvar.lua)

NPC candidates 210087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Ston\_spawner · 210264, 1 |

## I05025

**a Koka\`Vor advisor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/210266.lua)

NPC candidates 210266

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I05024

**a Koka\`Vor bark spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/210265.lua)

NPC candidates 210265

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I05058

**a lost soul** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_lost_soul.lua)

NPC candidates 210234

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I05059

**a maligned ent** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_maligned_ent.lua)

NPC candidates 210258

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I05060

**a mangled traveller** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_mangled_traveller.lua)

NPC candidates 210233

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I05061

**a manipulated ent** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_manipulated_ent.lua)

NPC candidates 210259

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I05016

**a noxious scorponnis** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/%2523a_noxious_scorponnis.lua)

NPC candidates 210016

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | signal #Gurebk\_Lord\_of\_Krendic · 210230, 0 • depop |
| event\_death\_complete · - | — | signal #Gurebk\_Lord\_of\_Krendic · 210230, 0 |

## I05062

**a restrained ent** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_restrained_ent.lua)

NPC candidates 210248

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I05017

**a roving cactore** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/%2523a_roving_cactore.lua)

NPC candidates 210039

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | signal #Gurebk\_Lord\_of\_Krendic · 210230, 0 • depop |
| event\_death\_complete · - | — | signal #Gurebk\_Lord\_of\_Krendic · 210230, 0 |

## I05018

**a roving scorpioco** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/%2523a_roving_scorpioco.lua)

NPC candidates 210024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | signal #Gurebk\_Lord\_of\_Krendic · 210230, 0 • depop |
| event\_death\_complete · - | — | signal #Gurebk\_Lord\_of\_Krendic · 210230, 0 |

## I05019

**a spined cactoric** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/%2523a_spined_cactoric.lua)

NPC candidates 210014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | signal #Gurebk\_Lord\_of\_Krendic · 210230, 0 • depop |
| event\_death\_complete · - | — | signal #Gurebk\_Lord\_of\_Krendic · 210230, 0 |

## I05063

**a storm battered traveler** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua)

NPC candidates 210070, 210045, 210131, 210212, 210208, 210054, 210121, 210137, 210207, 210210, 210071, 210082, 210158, 210205, 210055, 210078, 210199, 210200, 210214, 210068, 210124, 210159, 210164, 210135, 210126, 210153, 210080, 210120

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → NPC.Appearance == 3 | [L4 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L4) Whoever, asleep, alone, leave, worse, best · standing |
| event\_say · 2>5>6>7 | e.message:findi("hail") → otherwise → NPC.Race == 1 → NPC.Gender == 0 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L8) What's, You're, Maybe, You'd, Right, misfortune, stranded, stranger, wretched, winding · greeting, question |
| event\_say · 2>5>6>9 | e.message:findi("hail") → otherwise → NPC.Race == 1 → otherwise | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L10) What's, shipwrecked, unfortunate, hopefully, stranded, haven't · question |
| event\_say · 2>5>12>13 | e.message:findi("hail") → otherwise → NPC.Race == 2 → NPC.Gender == 0 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L14) Graar, beasts-a-plenty, agitated, dilegent, sneaking, watching · question |
| event\_say · 2>5>12>15 | e.message:findi("hail") → otherwise → NPC.Race == 2 → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L16) Askr, progress, haven't, outside, updates, chance · question |
| event\_say · 2>5>18>19 | e.message:findi("hail") → otherwise → NPC.Race == 3 → NPC.Gender == 0 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L20) Had, dumbfounding, ill-fated, cruiser, scholar, scrolls |
| event\_say · 2>5>18>21 | e.message:findi("hail") → otherwise → NPC.Race == 3 → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L22) Maybe, Storms, someone, always, beaten, didn't, follow |
| event\_say · 2>5>24>25 | e.message:findi("hail") → otherwise → NPC.Race == 4 → NPC.Gender == 0 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L26) Storms, Karana, peaceful, doesn't, imagine, nature, can't |
| event\_say · 2>5>24>27 | e.message:findi("hail") → otherwise → NPC.Race == 4 → otherwise | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L28) Storms, Sigh, aggressive, listened, warnings, figured, realize · question |
| event\_say · 2>5>30>31 | e.message:findi("hail") → otherwise → NPC.Race == 5 → NPC.Gender == 0 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L32) sulking, glaces, merely, solemn, eyes |
| event\_say · 2>5>30>33 | e.message:findi("hail") → otherwise → NPC.Race == 5 → otherwise | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L34) happened, stranded, brother, getting, myself · directions |
| event\_say · 2>5>36>37 | e.message:findi("hail") → otherwise → NPC.Race == 6 → NPC.Gender == 0 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L38) Hmm, Mind, business, possibly, looking · question |
| event\_say · 2>5>36>39 | e.message:findi("hail") → otherwise → NPC.Race == 6 → otherwise | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L40) Storms, peacefully, eternal, always, amidst, dreams · directions, question |
| event\_say · 2>5>42>43 | e.message:findi("hail") → otherwise → NPC.Race == 7 → NPC.Gender == 0 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L44) Storms, shadows, forest, itself, secret, known |
| event\_say · 2>5>42>45 | e.message:findi("hail") → otherwise → NPC.Race == 7 → otherwise | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L46) answer, mighty, within, heard, lives |
| event\_say · 2>5>48>49 | e.message:findi("hail") → otherwise → NPC.Race == 8 → NPC.Gender == 0 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L50) Hullo, Storms, rescue, evil, lass · question |
| event\_say · 2>5>48>51 | e.message:findi("hail") → otherwise → NPC.Race == 8 → otherwise | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L52) Hullo, ancient, neither, storms, heard, years · question |
| event\_say · 2>5>54>55 | e.message:findi("hail") → otherwise → NPC.Race == 9 → NPC.Gender == 0 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L56) nuthin, alone, leav · question |
| event\_say · 2>5>54>57 | e.message:findi("hail") → otherwise → NPC.Race == 9 → otherwise | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L58) Wut · question |
| event\_say · 2>5>60>61 | e.message:findi("hail") → otherwise → NPC.Race == 10 → NPC.Gender == 0 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L62) Dem, Storms, smooshers, smoosher, bigger, smoosh, strong |
| event\_say · 2>5>60>63 | e.message:findi("hail") → otherwise → NPC.Race == 10 → otherwise | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L64) Askr, Storms, safetee, elfie, frum, nice, puny · directions |
| event\_say · 2>5>66>67 | e.message:findi("hail") → otherwise → NPC.Race == 11 → NPC.Gender == 0 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L68) Karana, stranded, crusade, leaving, assure, won't · question |
| event\_say · 2>5>66>69 | e.message:findi("hail") → otherwise → NPC.Race == 11 → otherwise | [L70 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L70) though, quite, shys · standing |
| event\_say · 2>5>72>73 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 0 | [L74 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L74) haven't, anyone, brings, figure, friend · directions |
| event\_say · 2>5>72>75>76 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → player.Gender == 0 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L77) Most, different, strangers, handsome, stranger, yourself · greeting |
| event\_say · 2>5>72>75>78 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → otherwise | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L79) rat-faced, between, special, little, pretty |
| event\_say · 2>5>82>83 | e.message:findi("hail") → otherwise → NPC.Race == 128 → NPC.Gender == 0 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L84) someone, caves, finds, down, hope |
| event\_say · 2>5>82>85 | e.message:findi("hail") → otherwise → NPC.Race == 128 → otherwise | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L86) Krelk, everyone, drifter, calls, least, story · question |
| event\_say · 2>5>88>89 | e.message:findi("hail") → otherwise → NPC.Race == 130 → NPC.Gender == 0 | [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L90) Someone, talking, visitor, saying, caves |
| event\_say · 2>5>88>91 | e.message:findi("hail") → otherwise → NPC.Race == 130 → otherwise | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L92) destruction, donfines, marooned, haven't, heavens |
| event\_say · 2>5>94 | e.message:findi("hail") → otherwise → otherwise | [L95 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_storm_battered_traveler.lua#L95) Storms, lookout, leave, best, work · standing |

## I05022

**a tempest toad** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/210261.lua)

NPC candidates 210261

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I05064

**a tempest toad** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_toad.lua)

Empty file. No dialogue inferred.

## I05065

**a tempest torn traveler** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua)

NPC candidates 210063, 210083, 210165, 210069, 210122, 210130, 210064, 210125, 210163, 210213, 210202, 210041, 210067, 210133

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → NPC.Appearance == 3 | [L4 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L4) Whoever, asleep, alone, leave, worse, best · standing |
| event\_say · 2>5>6>7 | e.message:findi("hail") → otherwise → NPC.Race == 1 → NPC.Gender == 0 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L8) What's, You're, Maybe, You'd, Right, misfortune, stranded, stranger, wretched, winding · greeting, question |
| event\_say · 2>5>6>9 | e.message:findi("hail") → otherwise → NPC.Race == 1 → otherwise | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L10) What's, shipwrecked, unfortunate, hopefully, stranded, haven't · question |
| event\_say · 2>5>12>13 | e.message:findi("hail") → otherwise → NPC.Race == 2 → NPC.Gender == 0 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L14) Graar, beasts-a-plenty, agitated, dilegent, sneaking, watching · question |
| event\_say · 2>5>12>15 | e.message:findi("hail") → otherwise → NPC.Race == 2 → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L16) Askr, progress, haven't, outside, updates, chance · question |
| event\_say · 2>5>18>19 | e.message:findi("hail") → otherwise → NPC.Race == 3 → NPC.Gender == 0 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L20) Had, dumbfounding, ill-fated, cruiser, scholar, scrolls |
| event\_say · 2>5>18>21 | e.message:findi("hail") → otherwise → NPC.Race == 3 → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L22) Maybe, Storms, someone, always, beaten, didn't, follow |
| event\_say · 2>5>24>25 | e.message:findi("hail") → otherwise → NPC.Race == 4 → NPC.Gender == 0 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L26) Storms, Karana, peaceful, doesn't, imagine, nature, can't |
| event\_say · 2>5>24>27 | e.message:findi("hail") → otherwise → NPC.Race == 4 → otherwise | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L28) Storms, Sigh, aggressive, listened, warnings, figured, realize · question |
| event\_say · 2>5>30>31 | e.message:findi("hail") → otherwise → NPC.Race == 5 → NPC.Gender == 0 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L32) sulking, glaces, merely, solemn, eyes |
| event\_say · 2>5>30>33 | e.message:findi("hail") → otherwise → NPC.Race == 5 → otherwise | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L34) happened, stranded, brother, getting, myself · directions |
| event\_say · 2>5>36>37 | e.message:findi("hail") → otherwise → NPC.Race == 6 → NPC.Gender == 0 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L38) Hmm, Mind, business, possibly, looking · question |
| event\_say · 2>5>36>39 | e.message:findi("hail") → otherwise → NPC.Race == 6 → otherwise | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L40) Storms, peacefully, eternal, always, amidst, dreams · directions, question |
| event\_say · 2>5>42>43 | e.message:findi("hail") → otherwise → NPC.Race == 7 → NPC.Gender == 0 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L44) Storms, shadows, forest, itself, secret, known |
| event\_say · 2>5>42>45 | e.message:findi("hail") → otherwise → NPC.Race == 7 → otherwise | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L46) answer, mighty, within, heard, lives |
| event\_say · 2>5>48>49 | e.message:findi("hail") → otherwise → NPC.Race == 8 → NPC.Gender == 0 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L50) Hullo, Storms, rescue, evil, lass · question |
| event\_say · 2>5>48>51 | e.message:findi("hail") → otherwise → NPC.Race == 8 → otherwise | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L52) Hullo, ancient, neither, storms, heard, years · question |
| event\_say · 2>5>54>55 | e.message:findi("hail") → otherwise → NPC.Race == 9 → NPC.Gender == 0 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L56) nuthin, alone, leav · question |
| event\_say · 2>5>54>57 | e.message:findi("hail") → otherwise → NPC.Race == 9 → otherwise | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L58) Wut · question |
| event\_say · 2>5>60>61 | e.message:findi("hail") → otherwise → NPC.Race == 10 → NPC.Gender == 0 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L62) Dem, Storms, smooshers, smoosher, bigger, smoosh, strong |
| event\_say · 2>5>60>63 | e.message:findi("hail") → otherwise → NPC.Race == 10 → otherwise | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L64) Askr, Storms, safetee, elfie, frum, nice, puny · directions |
| event\_say · 2>5>66>67 | e.message:findi("hail") → otherwise → NPC.Race == 11 → NPC.Gender == 0 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L68) Karana, stranded, crusade, leaving, assure, won't · question |
| event\_say · 2>5>66>69 | e.message:findi("hail") → otherwise → NPC.Race == 11 → otherwise | [L70 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L70) though, quite, shys · standing |
| event\_say · 2>5>72>73 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 0 | [L74 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L74) haven't, anyone, brings, figure, friend · directions |
| event\_say · 2>5>72>75>76 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → player.Gender == 0 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L77) Most, different, strangers, handsome, stranger, yourself · greeting |
| event\_say · 2>5>72>75>78 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → otherwise | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L79) rat-faced, between, special, little, pretty |
| event\_say · 2>5>82>83 | e.message:findi("hail") → otherwise → NPC.Race == 128 → NPC.Gender == 0 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L84) someone, caves, finds, down, hope |
| event\_say · 2>5>82>85 | e.message:findi("hail") → otherwise → NPC.Race == 128 → otherwise | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L86) Krelk, everyone, drifter, calls, least, story · question |
| event\_say · 2>5>88>89 | e.message:findi("hail") → otherwise → NPC.Race == 130 → NPC.Gender == 0 | [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L90) Someone, talking, visitor, saying, caves |
| event\_say · 2>5>88>91 | e.message:findi("hail") → otherwise → NPC.Race == 130 → otherwise | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L92) destruction, donfines, marooned, haven't, heavens |
| event\_say · 2>5>94 | e.message:findi("hail") → otherwise → otherwise | [L95 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/a_tempest_torn_traveler.lua#L95) Storms, lookout, leave, best, work · standing |

## I05026

**A tumultuous storm** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/A_tumultuous_storm.lua)

NPC candidates 210247

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(6, 12)\*1000 |
| event\_timer · - | — | depop |

## I05023

**a vacillating loktole** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/210262.lua)

NPC candidates 210262

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I05066

**an abandoned wanderer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua)

NPC candidates 210195, 210114, 210094, 210211, 210081, 210206, 210066, 210079, 210175, 210127, 210172, 210073, 210115, 210048, 210077, 210167, 210194

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → NPC.Appearance == 3 | [L4 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L4) Whoever, asleep, alone, leave, worse, best · standing |
| event\_say · 2>5>6>7 | e.message:findi("hail") → otherwise → NPC.Race == 1 → NPC.Gender == 0 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L8) What's, You're, Maybe, You'd, Right, misfortune, stranded, stranger, wretched, winding · greeting, question |
| event\_say · 2>5>6>9 | e.message:findi("hail") → otherwise → NPC.Race == 1 → otherwise | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L10) What's, shipwrecked, unfortunate, hopefully, stranded, haven't · question |
| event\_say · 2>5>12>13 | e.message:findi("hail") → otherwise → NPC.Race == 2 → NPC.Gender == 0 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L14) Graar, beasts-a-plenty, agitated, dilegent, sneaking, watching · question |
| event\_say · 2>5>12>15 | e.message:findi("hail") → otherwise → NPC.Race == 2 → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L16) Askr, progress, haven't, outside, updates, chance · question |
| event\_say · 2>5>18>19 | e.message:findi("hail") → otherwise → NPC.Race == 3 → NPC.Gender == 0 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L20) Had, dumbfounding, ill-fated, cruiser, scholar, scrolls |
| event\_say · 2>5>18>21 | e.message:findi("hail") → otherwise → NPC.Race == 3 → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L22) Maybe, Storms, someone, always, beaten, didn't, follow |
| event\_say · 2>5>24>25 | e.message:findi("hail") → otherwise → NPC.Race == 4 → NPC.Gender == 0 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L26) Storms, Karana, peaceful, doesn't, imagine, nature, can't |
| event\_say · 2>5>24>27 | e.message:findi("hail") → otherwise → NPC.Race == 4 → otherwise | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L28) Storms, Sigh, aggressive, listened, warnings, figured, realize · question |
| event\_say · 2>5>30>31 | e.message:findi("hail") → otherwise → NPC.Race == 5 → NPC.Gender == 0 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L32) sulking, glaces, merely, solemn, eyes |
| event\_say · 2>5>30>33 | e.message:findi("hail") → otherwise → NPC.Race == 5 → otherwise | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L34) happened, stranded, brother, getting, myself · directions |
| event\_say · 2>5>36>37 | e.message:findi("hail") → otherwise → NPC.Race == 6 → NPC.Gender == 0 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L38) Hmm, Mind, business, possibly, looking · question |
| event\_say · 2>5>36>39 | e.message:findi("hail") → otherwise → NPC.Race == 6 → otherwise | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L40) Storms, peacefully, eternal, always, amidst, dreams · directions, question |
| event\_say · 2>5>42>43 | e.message:findi("hail") → otherwise → NPC.Race == 7 → NPC.Gender == 0 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L44) Storms, shadows, forest, itself, secret, known |
| event\_say · 2>5>42>45 | e.message:findi("hail") → otherwise → NPC.Race == 7 → otherwise | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L46) answer, mighty, within, heard, lives |
| event\_say · 2>5>48>49 | e.message:findi("hail") → otherwise → NPC.Race == 8 → NPC.Gender == 0 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L50) Hullo, Storms, rescue, evil, lass · question |
| event\_say · 2>5>48>51 | e.message:findi("hail") → otherwise → NPC.Race == 8 → otherwise | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L52) Hullo, ancient, neither, storms, heard, years · question |
| event\_say · 2>5>54>55 | e.message:findi("hail") → otherwise → NPC.Race == 9 → NPC.Gender == 0 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L56) nuthin, alone, leav · question |
| event\_say · 2>5>54>57 | e.message:findi("hail") → otherwise → NPC.Race == 9 → otherwise | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L58) Wut · question |
| event\_say · 2>5>60>61 | e.message:findi("hail") → otherwise → NPC.Race == 10 → NPC.Gender == 0 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L62) Dem, Storms, smooshers, smoosher, bigger, smoosh, strong |
| event\_say · 2>5>60>63 | e.message:findi("hail") → otherwise → NPC.Race == 10 → otherwise | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L64) Askr, Storms, safetee, elfie, frum, nice, puny · directions |
| event\_say · 2>5>66>67 | e.message:findi("hail") → otherwise → NPC.Race == 11 → NPC.Gender == 0 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L68) Karana, stranded, crusade, leaving, assure, won't · question |
| event\_say · 2>5>66>69 | e.message:findi("hail") → otherwise → NPC.Race == 11 → otherwise | [L70 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L70) though, quite, shys · standing |
| event\_say · 2>5>72>73 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 0 | [L74 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L74) haven't, anyone, brings, figure, friend · directions |
| event\_say · 2>5>72>75>76 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → player.Gender == 0 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L77) Most, different, strangers, handsome, stranger, yourself · greeting |
| event\_say · 2>5>72>75>78 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → otherwise | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L79) rat-faced, between, special, little, pretty |
| event\_say · 2>5>82>83 | e.message:findi("hail") → otherwise → NPC.Race == 128 → NPC.Gender == 0 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L84) someone, caves, finds, down, hope |
| event\_say · 2>5>82>85 | e.message:findi("hail") → otherwise → NPC.Race == 128 → otherwise | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L86) Krelk, everyone, drifter, calls, least, story · question |
| event\_say · 2>5>88>89 | e.message:findi("hail") → otherwise → NPC.Race == 130 → NPC.Gender == 0 | [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L90) Someone, talking, visitor, saying, caves |
| event\_say · 2>5>88>91 | e.message:findi("hail") → otherwise → NPC.Race == 130 → otherwise | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L92) destruction, donfines, marooned, haven't, heavens |
| event\_say · 2>5>94 | e.message:findi("hail") → otherwise → otherwise | [L95 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_abandoned_wanderer.lua#L95) Storms, lookout, leave, best, work · standing |

## I05067

**an aimless adventurer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua)

NPC candidates 210123, 210134, 210201, 210171, 210162, 210075, 210160, 210136, 210173, 210152, 210166, 210216

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → NPC.Appearance == 3 | [L4 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L4) Whoever, asleep, alone, leave, worse, best · standing |
| event\_say · 2>5>6>7 | e.message:findi("hail") → otherwise → NPC.Race == 1 → NPC.Gender == 0 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L8) What's, You're, Maybe, You'd, Right, misfortune, stranded, stranger, wretched, winding · greeting, question |
| event\_say · 2>5>6>9 | e.message:findi("hail") → otherwise → NPC.Race == 1 → otherwise | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L10) What's, shipwrecked, unfortunate, hopefully, stranded, haven't · question |
| event\_say · 2>5>12>13 | e.message:findi("hail") → otherwise → NPC.Race == 2 → NPC.Gender == 0 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L14) Graar, beasts-a-plenty, agitated, dilegent, sneaking, watching · question |
| event\_say · 2>5>12>15 | e.message:findi("hail") → otherwise → NPC.Race == 2 → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L16) Askr, progress, haven't, outside, updates, chance · question |
| event\_say · 2>5>18>19 | e.message:findi("hail") → otherwise → NPC.Race == 3 → NPC.Gender == 0 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L20) Had, dumbfounding, ill-fated, cruiser, scholar, scrolls |
| event\_say · 2>5>18>21 | e.message:findi("hail") → otherwise → NPC.Race == 3 → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L22) Maybe, Storms, someone, always, beaten, didn't, follow |
| event\_say · 2>5>24>25 | e.message:findi("hail") → otherwise → NPC.Race == 4 → NPC.Gender == 0 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L26) Storms, Karana, peaceful, doesn't, imagine, nature, can't |
| event\_say · 2>5>24>27 | e.message:findi("hail") → otherwise → NPC.Race == 4 → otherwise | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L28) Storms, Sigh, aggressive, listened, warnings, figured, realize · question |
| event\_say · 2>5>30>31 | e.message:findi("hail") → otherwise → NPC.Race == 5 → NPC.Gender == 0 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L32) sulking, glaces, merely, solemn, eyes |
| event\_say · 2>5>30>33 | e.message:findi("hail") → otherwise → NPC.Race == 5 → otherwise | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L34) happened, stranded, brother, getting, myself · directions |
| event\_say · 2>5>36>37 | e.message:findi("hail") → otherwise → NPC.Race == 6 → NPC.Gender == 0 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L38) Hmm, Mind, business, possibly, looking · question |
| event\_say · 2>5>36>39 | e.message:findi("hail") → otherwise → NPC.Race == 6 → otherwise | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L40) Storms, peacefully, eternal, always, amidst, dreams · directions, question |
| event\_say · 2>5>42>43 | e.message:findi("hail") → otherwise → NPC.Race == 7 → NPC.Gender == 0 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L44) Storms, shadows, forest, itself, secret, known |
| event\_say · 2>5>42>45 | e.message:findi("hail") → otherwise → NPC.Race == 7 → otherwise | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L46) answer, mighty, within, heard, lives |
| event\_say · 2>5>48>49 | e.message:findi("hail") → otherwise → NPC.Race == 8 → NPC.Gender == 0 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L50) Hullo, Storms, rescue, evil, lass · question |
| event\_say · 2>5>48>51 | e.message:findi("hail") → otherwise → NPC.Race == 8 → otherwise | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L52) Hullo, ancient, neither, storms, heard, years · question |
| event\_say · 2>5>54>55 | e.message:findi("hail") → otherwise → NPC.Race == 9 → NPC.Gender == 0 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L56) nuthin, alone, leav · question |
| event\_say · 2>5>54>57 | e.message:findi("hail") → otherwise → NPC.Race == 9 → otherwise | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L58) Wut · question |
| event\_say · 2>5>60>61 | e.message:findi("hail") → otherwise → NPC.Race == 10 → NPC.Gender == 0 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L62) Dem, Storms, smooshers, smoosher, bigger, smoosh, strong |
| event\_say · 2>5>60>63 | e.message:findi("hail") → otherwise → NPC.Race == 10 → otherwise | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L64) Askr, Storms, safetee, elfie, frum, nice, puny · directions |
| event\_say · 2>5>66>67 | e.message:findi("hail") → otherwise → NPC.Race == 11 → NPC.Gender == 0 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L68) Karana, stranded, crusade, leaving, assure, won't · question |
| event\_say · 2>5>66>69 | e.message:findi("hail") → otherwise → NPC.Race == 11 → otherwise | [L70 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L70) though, quite, shys · standing |
| event\_say · 2>5>72>73 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 0 | [L74 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L74) haven't, anyone, brings, figure, friend · directions |
| event\_say · 2>5>72>75>76 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → player.Gender == 0 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L77) Most, different, strangers, handsome, stranger, yourself · greeting |
| event\_say · 2>5>72>75>78 | e.message:findi("hail") → otherwise → NPC.Race == 12 → NPC.Gender == 1 → otherwise | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L79) rat-faced, between, special, little, pretty |
| event\_say · 2>5>82>83 | e.message:findi("hail") → otherwise → NPC.Race == 128 → NPC.Gender == 0 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L84) someone, caves, finds, down, hope |
| event\_say · 2>5>82>85 | e.message:findi("hail") → otherwise → NPC.Race == 128 → otherwise | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L86) Krelk, everyone, drifter, calls, least, story · question |
| event\_say · 2>5>88>89 | e.message:findi("hail") → otherwise → NPC.Race == 130 → NPC.Gender == 0 | [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L90) Someone, talking, visitor, saying, caves |
| event\_say · 2>5>88>91 | e.message:findi("hail") → otherwise → NPC.Race == 130 → otherwise | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L92) destruction, donfines, marooned, haven't, heavens |
| event\_say · 2>5>94 | e.message:findi("hail") → otherwise → otherwise | [L95 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_aimless_adventurer.lua#L95) Storms, lookout, leave, best, work · standing |

## I05068

**an irmin fannsk** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_irmin_fannsk.lua)

Empty file. No dialogue inferred.

## I05069

**an irmin her megir** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/an_irmin_her_megir.lua)

Empty file. No dialogue inferred.

## I05027

**Askr the Lost** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Askr_the_Lost.lua)

Empty file. No dialogue inferred.

## I05028

**Bittrik the Unkempt** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua)

NPC candidates 210061

**Inputs** · hail / ill tempered giant / continue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>9 | e.message:findi("hail") → Bittrik == 8 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L10) That's, Kingdom, Lok, Storms, tribulations, interested, wonderful, dragged, stories · question |
| event\_say · 8>11 | e.message:findi("hail") → otherwise | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L12) Pardon, Bittrik's, Looking, Kingdom, Lok, Storms, ill-tempered, expecting, favorites, revolving, somewhere · standing, question |
| event\_say · 15 | e.message:findi("ill tempered giant") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L16) \[continue\] · Most, particularly, interested, population, beginning, creatures · question · variable • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L16) continue • SetGlobal "Bittrik", "1", 5, "F" |
| event\_say · 18>19 | Bittrik \> 0 and e.message:find("continue") → Bittrik == 1 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L20) \[continue\] · Plains, Lost, Souls, Srerendi, mountainous, vegetation, appealing, homelands, shipwreck · directions · variable • [L20 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L20) continue • SetGlobal "Bittrik", "2", 5, "F" |
| event\_say · 18>22 | Bittrik \> 0 and e.message:find("continue") → Bittrik == 2 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L23) \[continue\] · Dissatisfied, short-tempered, exploration, outnumbered, certainly, outsiders · directions · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L23) continue • SetGlobal "Bittrik", "3", 5, "F" |
| event\_say · 18>25 | Bittrik \> 0 and e.message:find("continue") → Bittrik == 3 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L26) \[continue\] · Rocks, blistering, collection, overheated, reminisced, creatures · directions · variable • [L26 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L26) continue • SetGlobal "Bittrik", "4", 5, "F" |
| event\_say · 18>28 | Bittrik \> 0 and e.message:find("continue") → Bittrik == 4 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L29) \[continue\] · Had, foreshadowing, eventually, experience, vegetation, questions · standing, conflict, question · variable • [L29 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L29) continue • SetGlobal "Bittrik", "5", 5, "F" |
| event\_say · 18>31 | Bittrik \> 0 and e.message:find("continue") → Bittrik == 5 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L32) \[continue\] · glistening, thoroughly, realizing, continue, quenched · request · variable • [L32 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L32) continue • SetGlobal "Bittrik", "6", 5, "F" |
| event\_say · 18>34 | Bittrik \> 0 and e.message:find("continue") → Bittrik == 6 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L35) \[continue\] · civilization, continue, strolled, believe, densely · variable • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L35) continue • SetGlobal "Bittrik", "7", 5, "F" |
| event\_say · 18>37 | Bittrik \> 0 and e.message:find("continue") → Bittrik == 7 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L38) \[continue\] · Storms, surrounding, tranquility, altogether, disturbing, continue · standing · variable • [L38 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L38) continue • SetGlobal "Bittrik", "8", 5, "F" |
| event\_say · 18>40 | Bittrik \> 0 and e.message:find("continue") → Bittrik == 8 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Bittrik_the_Unkempt.lua#L41) That's, Kingdom, Lok, Storms, tribulations, interested, wonderful, dragged, stories · question |

## I05012

**Darkened Chanting Woodspirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/%2523Darkened_Chanting_Woodspirit.lua)

NPC candidates 210250

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2 \* 60 \* 1000 |
| event\_combat · 6 | e.joined | spawn2 #a\_woodspirit\_vineguard · 210251, 0, 0, NPC.X-25, NPC.Y, NPC.Z, NPC.Heading • spawn2 #a\_woodspirit\_vineguard · 210251, 0, 0, NPC.X+25, NPC.Y, NPC.Z, NPC.Heading • spawn2 #a\_woodspirit\_vineguard · 210251, 0, 0, NPC.X, NPC.Y-25, NPC.Z, NPC.Heading • spawn2 #a\_woodspirit\_vineguard · 210251, 0, 0, NPC.X, NPC.Y+25, NPC.Z, NPC.Heading • spawn2 #a\_woodspirit\_vineguard · 210251, 0, 0, NPC.X+25, NPC.Y-25, NPC.Z, NPC.Heading • spawn2 #a\_woodspirit\_vineguard · 210251, 0, 0, NPC.X-25, NPC.Y+25, NPC.Z, NPC.Heading • stop\_timer "depop" • set\_timer "aggrolink", 3 \* 1000 |
| event\_combat · 15 | otherwise | set\_timer "depop", 2 \* 60 \* 1000 • stop\_timer "aggrolink" |
| event\_timer · 22 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_timer · 25>28 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 210251) | AddToHateList NPC.HateRandom, 1 |

## I05029

**Dolshak the Ornery** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Dolshak_the_Ornery.lua)

NPC candidates 210190

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'check\_giants', 6 \* 1000 |
| event\_timer · 6>7 | e.timer == 'check\_giants' → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(210037) or eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(210038) or eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(210015) | depop |

## I05030

**Drornok Tok Vo-Lok** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Drornok_Tok_Vo-Lok.lua)

NPC candidates 210239

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 3600 \* 1000 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, -315, -163, -402, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, -284, 50, -408, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, -227, 36, -400, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, -143, 76, -403, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, -50, 80, -400, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, 38, 78, -402, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, 112, 27, -394, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, 163, -21, -407, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, 208, -80, -406, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, 230, -155, -406, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, 228, -234, -402, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, 209, -311, -407, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, 153, -373, -399, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, 100, -411, -404, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, 50, -428, -406, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, -9, -451, -406, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, -85, -465, -407, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, -153, -436, -399, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, -222, -390, -404, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, -256, -320, -406, 0 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210246,210260), 0, 0, -316, -220, -404, 0 |
| event\_combat · 27 | e.joined | set\_timer 'adds', 120 \* 1000 |
| event\_combat · 32 | otherwise | stop\_timer 'adds' |
| event\_timer · 39 | e.timer == 'depop' | depop |
| event\_timer · 41 | e.timer == 'adds' | spawn2 eq.ChooseRandom(210261,210262), 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210261,210262), 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210261,210262), 0, 0, NPC.X, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210261,210262), 0, 0, NPC.X, NPC.Y+5, NPC.Z, NPC.Heading |

## I05031

**Drornok Trigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Drornok_Trigger.lua)

Empty file. No dialogue inferred.

## I05032

**Faruek the Bold** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Faruek_the_Bold.lua)

NPC candidates 210029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "storms", 60 \* 1000 |
| event\_combat · 6 | otherwise | stop\_timer "storms" |
| event\_timer · 12 | e.timer == "storms" and NPC:IsEngaged() | spawn2 A\_tumultuous\_storm · 210247, 0, 0, NPC.X + math.random(-5,5), NPC.Y + math.random(-5,5), NPC.Z, NPC.Heading • AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal Jeplak\_Lord\_of\_Srerendi · 210179, 0 |

## I05013

**Gurebk Lord of Krendic** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/%2523Gurebk_Lord_of_Krendic.lua)

NPC candidates 210178

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 3600 \* 1000 |
| event\_combat · 15 | e.joined | set\_timer 'adds', 30 \* 1000 |
| event\_combat · 20 | otherwise | stop\_timer 'adds' |
| event\_timer · 27 | e.timer == 'depop' | unique\_spawn Gurebk\_Lord\_of\_Krendic · 210178, 0, 0, 2028, 203, -432.88, 256 • depop |
| event\_timer · 30>31 | e.timer == 'adds' → adds \< 6 | spawn2 eq.ChooseRandom(ADDS\_TYPES\[1\], ADDS\_TYPES\[2\], ADDS\_TYPES\[3\], ADDS\_TYPES\[4\]), 0, 0, x + math.random(-100, 100), y + math.random(-100, -50), z, 0 |

## I05033

**Gurebk Lord of Krendic** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Gurebk_Lord_of_Krendic.lua)

Empty file. No dialogue inferred.

## I05014

**Jeplak Lord of Srerendi** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/%2523Jeplak_Lord_of_Srerendi.lua)

NPC candidates 210179

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210056,210099,210058), 0, 0, 390, -2921, -455, 254 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(210056,210099,210058), 0, 0, 310, -2921, -455, 254 |
| event\_spawn · - | — | set\_timer "depop", 3600 \* 1000 |
| event\_combat · 14 | e.joined | set\_timer "adds", 60 \* 1000 |
| event\_combat · 19 | otherwise | stop\_timer "adds" |
| event\_signal · 26 | not trash\_check() and not activated | activate activate NPC |
| event\_timer · 32 | e.timer == "depop" | unique\_spawn Jeplak\_Lord\_of\_Srerendi · 210179, 0, 0, 346, -2513, -440.5, 0 • depop |
| event\_timer · 35 | e.timer == "adds" and NPC:IsEngaged() | stop\_timer e.timer • set\_timer "adds", 60 \* 1000 • spawn\_adds spawn\_adds e, 2, 8 |
| event\_timer · 39>40 | e.timer == "monitor" → trash\_check() and not NPC:IsEngaged() | unique\_spawn Jeplak\_Lord\_of\_Srerendi · 210179, 0, 0, 346, -2513, -440.5, 0 • depop |
| event\_timer · 39>43 | e.timer == "monitor" → otherwise | stop\_timer e.timer • set\_timer "monitor", 10 \* 1000 |
| event\_slay · 51 | player:IsClient() or player:IsPet() | spawn\_adds spawn\_adds e, 2, 2 |
| activate · - | — | set\_timer "monitor", 10 \* 1000 |
| spawn\_adds · - | — | spawn2 eq.ChooseRandom(210234,210233), 0, 0, NPC.X + math.random(-50,50), NPC.Y + math.random(-50,50), NPC.Z - 10, NPC.Heading |
| spawn\_adds · - | — | AddToHateList NPC.HateRandom, 1 |

## I05034

**Jeplak Lord of Srerendi** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Jeplak_Lord_of_Srerendi.lua)

NPC candidates 210179

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | depop\_all 210267 |
| event\_spawn · - | — | depop\_all 210231 |
| event\_signal · 13 | not trash\_check() and not activated | activate activate NPC |
| event\_timer · 19>20 | e.timer == "monitor" → trash\_check() and not NPC:IsEngaged() | deactivate deactivate NPC |
| event\_timer · 19>22 | e.timer == "monitor" → otherwise | stop\_timer e.timer • set\_timer "monitor", 15 \* 1000 |
| event\_death\_complete · - | — | unique\_spawn a\_confused\_castaway · 210267, 0, 0, 346, -2512, -450, 0 |
| deactivate · - | — | depop\_guards depop\_guards |
| activate · - | — | set\_timer "monitor", 30 \* 60 \* 1000 |
| activate · - | — | spawn\_guards spawn\_guards |
| spawn\_guards · - | — | spawn2 eq.ChooseRandom(210056,210099,210058), 0, 0, spawn\_locs\[n\]\[1\], spawn\_locs\[n\]\[2\], spawn\_locs\[n\]\[3\], spawn\_locs\[n\]\[4\] |
| depop\_guards · - | — | Depop false |

## I05035

**Krelk the Drifter** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Krelk_the_Drifter.lua)

Empty file. No dialogue inferred.

## I05036

**Laruken the Rigid** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Laruken_the_Rigid.lua)

NPC candidates 210026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "storms", 60 \* 1000 |
| event\_combat · 6 | otherwise | stop\_timer "storms" |
| event\_timer · 12 | e.timer == "storms" and NPC:IsEngaged() | spawn2 A\_tumultuous\_storm · 210247, 0, 0, NPC.X + math.random(-5,5), NPC.Y + math.random(-5,5), NPC.Z, NPC.Heading • AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal Neffiken\_Lord\_of\_Kelek\`Vor · 210176, 0 |

## I05015

**Neffiken Lord of Kelek-Vor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/%2523Neffiken_Lord_of_Kelek-Vor.lua)

NPC candidates 210176

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 3600 \* 1000 |
| event\_combat · 13 | e.joined | set\_timer 'adds', 30 \* 1000 |
| event\_combat · 18 | otherwise | stop\_timer 'adds' |
| event\_timer · 25 | e.timer == 'depop' | unique\_spawn Neffiken\_Lord\_of\_Kelek\`Vor · 210176, 0, 0, -1971, 1267, -439.5, 256 • depop |
| event\_timer · 28>29 | e.timer == 'adds' → adds \< 6 | spawn2 eq.ChooseRandom(ADDS\_TYPES\[1\], ADDS\_TYPES\[2\], ADDS\_TYPES\[3\]), 0, 0, x + math.random(-100, 100), y + math.random(-100, -50), z, 0 |
| event\_death\_complete · - | — | unique\_spawn spawner · 210254, 0, 0, -1971, 1267, -439.5, 256 |

## I05037

**Neffiken Lord of Kelek-Vor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Neffiken_Lord_of_Kelek-Vor.lua)

Empty file. No dialogue inferred.

## I05038

**Paruek the Strong** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Paruek_the_Strong.lua)

NPC candidates 210028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "storms", 60 \* 1000 |
| event\_combat · 6 | otherwise | stop\_timer "storms" |
| event\_timer · 12 | e.timer == "storms" and NPC:IsEngaged() | spawn2 A\_tumultuous\_storm · 210247, 0, 0, NPC.X + math.random(-5,5), NPC.Y + math.random(-5,5), NPC.Z, NPC.Heading • AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal Jeplak\_Lord\_of\_Srerendi · 210179, 0 |

## I05039

**Pendubk the Turbulent** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Pendubk_the_Turbulent.lua)

NPC candidates 210032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_timer "storms", 60 \* 1000 |
| event\_combat · 7 | otherwise | stop\_timer "storms" |
| event\_timer · 13 | e.timer == "storms" and NPC:IsEngaged() | spawn2 A\_tumultuous\_storm · 210247, 0, 0, NPC.X + math.random(-5,5), NPC.Y + math.random(-5,5), NPC.Z, NPC.Heading • AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal Gurebk\_Lord\_of\_Krendic · 210178, 0 |

## I05070

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/player.lua)

Empty file. No dialogue inferred.

## I05040

**Solnebk the Unruly** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Solnebk_the_Unruly.lua)

NPC candidates 210033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_timer "storms", 60 \* 1000 |
| event\_combat · 7 | otherwise | stop\_timer "storms" |
| event\_timer · 13 | e.timer == "storms" and NPC:IsEngaged() | spawn2 A\_tumultuous\_storm · 210247, 0, 0, NPC.X + math.random(-5,5), NPC.Y + math.random(-5,5), NPC.Z, NPC.Heading • AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal Gurebk\_Lord\_of\_Krendic · 210178, 0 |

## I05021

**spawner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/210254.lua)

NPC candidates 210254

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Dolshak', 1800 \* 1000 |
| event\_timer · - | — | unique\_spawn Dolshak\_the\_Ornery · 210190, 0, 0, -1997, 1157, -455, 19 |
| event\_timer · - | — | depop |

## I05042

**Ston spawner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Ston_spawner.lua)

NPC candidates 210264

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(210088) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(210087) | spawn2 a\_Koka\`Vor\_elder · 210237, 0, 0, -178, 690, -374, 330 • spawn2 a\_Koka\`Vor\_chieftain · 210236, 0, 0, -223, 655, -374, 330 • spawn2 a\_Koka\`Vor\_chieftain · 210236, 0, 0, -173, 628, -374, 449 • spawn2 a\_Koka\`Vor\_chieftain · 210236, 0, 0, -250, 713, -374, 195 • spawn2 a\_Koka\`Vor\_elder · 210237, 0, 0, 209, 1427, -374, 248 • spawn2 a\_Koka\`Vor\_elder · 210237, 0, 0, 272, 1387, -374, 363 • spawn2 a\_Koka\`Vor\_chieftain · 210236, 0, 0, 227, 1314, -374, 493 • spawn2 a\_Koka\`Vor\_chieftain · 210236, 0, 0, 155, 1350, -374, 99 • depop\_with\_timer |

## I05041

**Ston-Ruak, Ancient of Trees** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Ston-Ruak%252C_Ancient_of_Trees.lua)

NPC candidates 210238

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 3600 \* 1000 |
| event\_combat · 6 | e.joined | set\_timer 'adds', 30 \* 1000 |
| event\_combat · 11 | otherwise | stop\_timer 'adds' |
| event\_timer · 18 | e.timer == 'depop' | depop |
| event\_timer · 20>29 | e.timer == 'adds' → num\_alive ==0 | spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 20>38 | e.timer == 'adds' → num\_alive ==1 | spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 20>45 | e.timer == 'adds' → num\_alive ==2 | spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 20>51 | e.timer == 'adds' → num\_alive ==3 | spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 20>56 | e.timer == 'adds' → num\_alive ==4 | spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 20>60 | e.timer == 'adds' → num\_alive ==5 | spawn2 eq.ChooseRandom(210263,210265,210266), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I05043

**Swirling Monsoon Elemental** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Swirling_Monsoon_Elemental.lua)

NPC candidates 210151

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Vial of Elemental Binding #11304 | AddToHateList player, 1 • SummonItem Vial of Elemental Binding #11304 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05044

**Wembly the Forlorn** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Wembly_the_Forlorn.lua)

Empty file. No dialogue inferred.

## I05045

**Woodspirit Trigger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Woodspirit_Trigger.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |

## I05046

**Zertuken the Unyielding** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/postorms/Zertuken_the_Unyielding.lua)

NPC candidates 210027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "storms", 60 \* 1000 |
| event\_combat · 6 | otherwise | stop\_timer "storms" |
| event\_timer · 12 | e.timer == "storms" and NPC:IsEngaged() | spawn2 A\_tumultuous\_storm · 210247, 0, 0, NPC.X + math.random(-5,5), NPC.Y + math.random(-5,5), NPC.Z, NPC.Heading • AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal Neffiken\_Lord\_of\_Kelek\`Vor · 210176, 0 |

