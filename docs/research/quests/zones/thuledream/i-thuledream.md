# thuledream · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Arki Battlehammer](#i07121) · [Iyana T-Vre](#i07122) · [Marza D-Vour](#i07123) · [Rashan Spiritweaver](#i07124) · [Ryzen Kezik](#i07126) · [Tyriss](#i07125)

## I07121

**Arki Battlehammer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua)

NPC candidates 711004

**Inputs** · hail / threat / empowers them / Amygdalans / take down / fetid fiends / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L3) \[threat\] · Brell, Fear, slaughter, protect, threat, quite, i've · variable • [L3 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L3) threat |
| event\_say · 4 | e.message:findi("threat") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L5) \[empowers them\] · They're, Cazic's, bloodthirsty, slaughter, empowers, mortals, putting · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L5) empowers |
| event\_say · 6 | e.message:findi("empowers them") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L7) \[Amygdalans  /  fetid fiends\] · Amygdalans, fellowship, against, biggest, suppose, anyone · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L7) Amygdalans • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L7) fiends, fetid |
| event\_say · 8 | e.message:findi("Amygdalans") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L9) \[take down\] · Amygdalans, groupmates, friends, priests, several, bodies · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L9) down |
| event\_say · 10 | e.message:findi("take down") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L12) appreciated, assistance, greatly · variable • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L13) Unfortunately, task · request |
| event\_say · 14 | e.message:findi("fetid fiends") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L15) \[help\] · Something, position, progress, somewhat, current, forward · question · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L15) See source |
| event\_say · 16 | e.message:findi("help") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L18) means · gratitude • [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Arki_Battlehammer.lua#L19) Unfortunately, task · request |

## I07122

**Iyana T-Vre** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Iyana_T-Vre.lua)

NPC candidates 711002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | DoAnim 3 |
| event\_say · - | — | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Iyana_T-Vre.lua#L7) Beads, Teir'dal, overlaying, relatively, shivering, darkened, forehead |

## I07123

**Marza D-Vour** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Marza_D-Vour.lua)

NPC candidates 711012

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Marza_D-Vour.lua#L3) \[help\] · Alezra, She's, surroundings, horrifying, carefully, deceitful, nightmare · directions · variable • [L3 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Marza_D-Vour.lua#L3) See source |
| event\_say · 4 | e.message:findi("help") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Marza_D-Vour.lua#L6) concerns, daughter, energy, linger, little · request • [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Marza_D-Vour.lua#L7) Unfortunately, task · request |

## I07124

**Rashan Spiritweaver** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Rashan_Spiritweaver.lua)

NPC candidates 711003

**Inputs** · hail / poison / transforming / retrieve some

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Rashan_Spiritweaver.lua#L3) \[poison\] · incantations, adventurer, breathing, recognize, seasoned · variable • [L3 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Rashan_Spiritweaver.lua#L3) poison |
| event\_say · 4 | e.message:findi("poison") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Rashan_Spiritweaver.lua#L5) \[transforming\] · Spider, spinechillers, specifically, transforming, awoken, lowers · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Rashan_Spiritweaver.lua#L5) transforming |
| event\_say · 6 | e.message:findi("transforming") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Rashan_Spiritweaver.lua#L7) \[retrieve some\] · transformations, constitution, anticipate, difficult, situation · directions, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Rashan_Spiritweaver.lua#L7) retrieve |
| event\_say · 8 | e.message:findi("retrieve some") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Rashan_Spiritweaver.lua#L10) ancestors, friend, places, return, guide · request, gratitude • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Rashan_Spiritweaver.lua#L11) Unfortunately, task · request |

## I07126

**Ryzen Kezik** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/Ryzen_Kezik.lua)

NPC candidates 711007

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/Ryzen_Kezik.lua#L3) unfortunate, components, creatures, attached, undead |

## I07125

**Tyriss** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Tyriss.lua)

NPC candidates 711000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L2 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thuledream/%2523Tyriss.lua#L2) stoically, distance, unmoving, silent, looks |

