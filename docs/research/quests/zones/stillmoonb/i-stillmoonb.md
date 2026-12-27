# stillmoonb · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Rikkukin the Defender](#i06971) · [script init](#i06972)

## I06971

**Rikkukin the Defender** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua)

NPC candidates 339113

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box |
| file · - | — | [L19 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L19) Rikkukin, opponents, preparing, swathe, claws, pulls |
| file · - | — | [L20 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L20) Rikkukin, claws, flank |
| file · - | — | [L24 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L24) Rikkukin, opponents, preparing, swathe, claws, pulls |
| file · - | — | [L25 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L25) Rikkukin, claws, flank, left |
| file · - | — | [L29 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L29) Rikkukin, preparing, position, foolish, behind, twirls · standing |
| file · - | — | [L30 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L30) Rikkukin, behind, swats, tail |
| file · - | — | [L34 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L34) Rikkukin, preparing, exhale, backs, fills, lungs |
| file · - | — | [L35 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L35) Rikkukin, exhales, deadly, cone |
| event\_timer · 46 | e.timer == "Emote" | [L48 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L48) Meanwhile, attentions, focused · variable • [L49 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L49) variable • set\_timer "Emote", 30 \* 1000 |
| event\_timer · 51 | e.timer == "Casting" | [L52 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L52) variable • CastSpell rikkukin\_emote\[index\]\[3\], NPC.Target.ID • set\_timer "Casting", 30 \* 1000 |
| event\_timer · 55 | e.timer == "Locked\_HP" | stop\_timer 'Locked\_HP' • set\_timer "Blind", blind\_timer \* 1000 • set\_timer "Blind\_Cast", blind\_cast \* 1000 • set\_next\_hp\_event 30 |
| event\_timer · 62 | e.timer == "Wipe" | SetHP NPC.MaxHP |
| event\_timer · 68 | e.timer == "Locked\_HPtwo" | stop\_timer 'Locked\_HPtwo' |
| event\_timer · 72 | e.timer == "Blind" | [L73 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L73) Rikkukin, ambient, reflect, slivery, scales, starts |
| event\_timer · 74>77 | e.timer == "Blind\_Cast" → client.valid and not NPC:BehindMob(client, NPC.X, NPC.Y) | CastedSpellFinished 6556, client |
| event\_timer · 74 | e.timer == "Blind\_Cast" | set\_timer "Blind\_Cast", 40000 |
| event\_combat · 86 | e.joined | [L91 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L91) Rikkukin, Defender, culprit, misdeed, burden, guilty, perish · question • set\_timer "Emote", 1000 • set\_timer "Casting", 11 \* 1000 • set\_timer "Rikk", 3 \* 1000 • set\_next\_hp\_event 65 |
| event\_combat · 92 | not e.joined | set\_timer "Wipe", 30 \* 1000 |
| event\_hp · 98 | e.hp\_event == 65 and hp | [L100 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L100) Rikkukin's, Protection, impervious, malleable, attacks, caustic, magical • set\_timer "Locked\_HP", 30 \* 1000 • set\_next\_hp\_event 60 |
| event\_hp · 103 | e.hp\_event == 60 and hp | [L105 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L105) inwardly, focuses, wounds, force, heals • SetHP NPC.MaxHP \* (Rikkukin\_hp / 100.0) • set\_next\_hp\_event 60 |
| event\_hp · 107 | e.hp\_event == 30 and hptwo | [L108 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L108) Rikkukin's, Protection, impervious, malleable, attacks, caustic, magical • set\_timer "Locked\_HPtwo", 30 \* 1000 • set\_next\_hp\_event 25 |
| event\_hp · 112 | e.hp\_event == 25 and hptwo | [L114 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/Rikkukin_the_Defender.lua#L114) inwardly, focuses, wounds, force, heals • SetHP NPC.MaxHP \* (Rikkukin\_hptwo / 100.0) • set\_next\_hp\_event 25 |
| event\_death\_complete · - | — | spawn2 a\_chest · 339112, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I06972

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoonb/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · 2 | version == instance\_version.stillmoon\_ascent\_drake\_eggs | load\_encounter "drake\_eggs" |
| file · 4 | version == instance\_version.stillmoon\_ascent\_kessdonas\_perch | load\_encounter "kessdonas\_perch" |
| file · 6 | version == instance\_version.stillmoon\_ascent\_death\_comes\_swiftly | load\_encounter "death\_comes\_swiftly" |
| file · 8 | version == instance\_version.stillmoon\_ascent\_storm\_dragon\_scales | load\_encounter "storm\_dragon\_scales" |
| file · 10 | version == instance\_version.stillmoon\_ascent\_sudden\_tremors | load\_encounter "sudden\_tremors" |
| file · 12 | version == 0 | load\_encounter "Mask\_of\_the\_Hidden" |

