# The Lair of Terris Thule · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i04194) · [a grotesque statue](#i04196) · [A Planar Projection](#i04195) · [Terris Thule](#i04193)

## I04194

**** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nightmareb/221013.lua)

NPC candidates 221013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | spawn2 a\_grotesque\_statue · 221007, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_signal · - | — | depop |

## I04196

**a grotesque statue** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nightmareb/a_grotesque_statue.lua)

NPC candidates 221007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 60 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I04195

**A Planar Projection** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nightmareb/A_Planar_Projection.lua)

Empty file. No dialogue inferred.

## I04193

**Terris Thule** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nightmareb/%2523Terris_Thule.lua)

NPC candidates 221008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 95 |
| event\_spawn · - | — | set\_timer "gargs", 1000 |
| event\_combat · 11 | e.joined | set\_timer "oobcheck", 6000 • stop\_timer "wipereset" |
| event\_combat · 14 | otherwise | stop\_timer "oobcheck" • set\_timer "wipereset", 60000 |
| SpawnDefilers · - | — | spawn2 t, 0, 0, -1639, -138, 133, 0 |
| event\_hp · 47 | e.hp\_event == 95 | [L48 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nightmareb/%2523Terris_Thule.lua#L48) nightmare, terrified, becoming, thousand, yourself • set\_next\_hp\_event 79 • set\_next\_inc\_hp\_event 96 |
| event\_hp · 52 | e.hp\_event == 79 | set\_next\_hp\_event 69 • SpawnDefilers SpawnDefilers NPC |
| event\_hp · 56 | e.hp\_event == 69 | set\_next\_hp\_event 50 • SpawnDefilers SpawnDefilers NPC |
| event\_hp · 60 | e.hp\_event == 50 | [L62 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nightmareb/%2523Terris_Thule.lua#L62) Even, dreamlike, movements, nightmare, deeper, waking • set\_next\_hp\_event 45 • CastSpell 3150, NPC.ID |
| event\_hp · 65 | e.hp\_event == 45 | set\_next\_hp\_event 40 |
| event\_hp · 69 | e.hp\_event == 40 | [L70 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nightmareb/%2523Terris_Thule.lua#L70) easily, escape, realm • [L71 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nightmareb/%2523Terris_Thule.lua#L71) attention, monoliths, rumbling, ancient, burning • signal \_ · 221013, 1 |
| event\_hp · 73 | e.inc\_hp\_event == 96 | set\_next\_hp\_event 95 |
| event\_timer · 79>80 | e.timer == "oobcheck" → NPC.X \> -1580 or NPC.X \< -2090 or NPC.Y \> 250 or NPC.Y \< -280 | [L81 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nightmareb/%2523Terris_Thule.lua#L81) Terris, Thule, disappears, cleansed, chamber, reforms, center • CastSpell 3230, NPC.ID |
| event\_timer · 85 | e.timer == "gargs" | stop\_timer "gargs" • SetAppearance 3 • spawn2 \_ · 221013, 0, 0, -1954, 99, 202, 191 • SetAppearance 3 • spawn2 \_ · 221013, 0, 0, -1748, 91, 202, 330 • SetAppearance 3 • spawn2 \_ · 221013, 0, 0, -1736, -125, 202, 454 • SetAppearance 3 • spawn2 \_ · 221013, 0, 0, -1958, -104, 202, 67 |
| event\_timer · 91 | e.timer == "wipereset" | stop\_timer "wipereset" • depop\_all 221007 • depop\_all 221013 • SetAppearance 3 • spawn2 \_ · 221013, 0, 0, -1954, 99, 202, 191 • SetAppearance 3 • spawn2 \_ · 221013, 0, 0, -1748, 91, 202, 330 • SetAppearance 3 • spawn2 \_ · 221013, 0, 0, -1736, -125, 202, 454 • SetAppearance 3 • spawn2 \_ · 221013, 0, 0, -1958, -104, 202, 67 |
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · 202368, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

