# tacvi · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Absor\`s Remains](#i07018) · [an elite mastruq berserker](#i07020) · [an elite mastruq crusher](#i07021) · [an elite mastruq destroyer](#i07022) · [Frizznik\`s Remains](#i07017) · [Kaikachi\`s Remains](#i07009) · [Lyndroh\`s Remains](#i07007) · [Maddoc\`s Remains](#i07008) · [player](#i07023) · [Prathun\`s Remains](#i07011) · [Rashere\`s Remains](#i07014) · [Rytan\`s Remains](#i07016) · [script init](#i07024) · [Sesnil Yisnon](#i07005) · [Silius\` Remains](#i07006) · [Vahlara\`s Remains](#i07012) · [Valtron\`s Remains](#i07010) · [Wijdan\`s Remains](#i07013) · [Xenaida\`s Remains](#i07015) · [Zajeer\`s remains](#i07019) · [zone status](#i07025)

## I07018

**Absor\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298037.lua)

NPC candidates 298037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 12 |

## I07020

**an elite mastruq berserker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/an_elite_mastruq_berserker.lua)

NPC candidates 298015

See the source for control flow or shared behavior.

## I07021

**an elite mastruq crusher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/an_elite_mastruq_crusher.lua)

NPC candidates 298016

See the source for control flow or shared behavior.

## I07022

**an elite mastruq destroyer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/an_elite_mastruq_destroyer.lua)

NPC candidates 298021

See the source for control flow or shared behavior.

## I07017

**Frizznik\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298036.lua)

NPC candidates 298036

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 13 |

## I07009

**Kaikachi\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298017.lua)

NPC candidates 298017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 16 |

## I07007

**Lyndroh\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298010.lua)

NPC candidates 298010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 3 |

## I07008

**Maddoc\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298011.lua)

NPC candidates 298011

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 5 |

## I07023

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 40 | eq.get\_entity\_list():FindDoor(door\_id).LockPick == 0 | [L41 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/player.lua#L41) overwhelmed, decaying, massive, flesh, gives |
| event\_click\_door · 42 | otherwise | [L43 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/player.lua#L43) barrier, energy, seals, door |

## I07011

**Prathun\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298022.lua)

NPC candidates 298022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 8 |

## I07014

**Rashere\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298031.lua)

NPC candidates 298031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 15 |

## I07016

**Rytan\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298034.lua)

NPC candidates 298034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 9 |

## I07024

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'pxk' |
| file · - | — | load\_encounter 'prt' |
| file · - | — | load\_encounter 'pkk' |
| file · - | — | load\_encounter 'zmsb' |
| file · - | — | load\_encounter 'zmmd' |
| file · - | — | load\_encounter 'zmkp' |
| file · - | — | load\_encounter 'zmyv' |
| file · - | — | load\_encounter 'tmcv' |

## I07005

**Sesnil Yisnon** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/%2523Sesnil_Yisnon.lua)

NPC candidates 298040

**Inputs** · hail / continue / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/%2523Sesnil_Yisnon.lua#L3) Muramite, Taelosians, Since, Wayfarers, Brotherhood's, experiment, challenge, collapsed, continent, continues • [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/%2523Sesnil_Yisnon.lua#L4) \[continue\] · continue, heard, tale, wish · question · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/%2523Sesnil_Yisnon.lua#L4) continue |
| event\_say · 5 | e.message:findi("continue") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/%2523Sesnil_Yisnon.lua#L6) \[ready\] · Muramite, Until, commander, invading, destroy, avenge, deaths · hunt · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/%2523Sesnil_Yisnon.lua#L6) ready |
| event\_say · 7 | e.message:findi("ready") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/%2523Sesnil_Yisnon.lua#L9) Sesnil, Waving, incantation, destroyed, guardian, destroy, doorway · hunt • MoveTo 11.57, -38.06, -6.87, 155.6, true |
| event\_waypoint\_arrive · - | — | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/%2523Sesnil_Yisnon.lua#L21) discarded, warriors, ancient, corpses, hallway |

## I07006

**Silius\` Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298009.lua)

NPC candidates 298009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 4 |

## I07012

**Vahlara\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298024.lua)

NPC candidates 298024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 6 |

## I07010

**Valtron\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298019.lua)

NPC candidates 298019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 7 |

## I07013

**Wijdan\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298030.lua)

NPC candidates 298030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 11 |

## I07015

**Xenaida\`s Remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298033.lua)

NPC candidates 298033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 10 |

## I07019

**Zajeer\`s remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/298038.lua)

NPC candidates 298038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal zone\_status · 298223, 14 |

## I07025

**zone status** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/zone_status.lua)

NPC candidates 298223

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L31 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/zone_status.lua#L31) Pixtt, Xxeric, Kex |
| file · - | — | [L32 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/zone_status.lua#L32) Pixtt, Kretv, Krakxt |
| file · - | — | [L33 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/zone_status.lua#L33) Pixtt, Riel, Tavas |
| file · - | — | [L34 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/zone_status.lua#L34) Zun, Muram, Kvxe, Pirik |
| file · - | — | [L35 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/zone_status.lua#L35) Zun, Muram, Shaldn, Boc |
| file · - | — | [L36 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/zone_status.lua#L36) Zun, Muram, Mordl, Delt |
| file · - | — | [L37 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/zone_status.lua#L37) Zun, Muram, Yihst, Vor |
| file · - | — | [L38 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tacvi/zone_status.lua#L38) Tunat, Muram, Cuu, Vauax |
| event\_spawn · 91 | expedition.valid | setup\_event setup\_event |
| event\_spawn · - | — | Door\_Lock Door\_Lock 18 |
| event\_spawn · - | — | Door\_Lock Door\_Lock 10 |
| event\_spawn · - | — | Door\_Lock Door\_Lock 11 |
| event\_spawn · - | — | Door\_Lock Door\_Lock 14 |
| event\_spawn · - | — | Door\_Lock Door\_Lock 19 |
| Spawn\_PXK · - | — | spawn2 Pixtt\_Xxeric\_Kex · 298039, 0, 0, 151.00, -162.00, -0.375, 386 |
| Spawn\_PXK · - | — | spawn2 eq.ChooseRandom(298015,298016,298021), 0, 0, 37.0, -165.0, -2.75, 392 |
| Spawn\_PKK · - | — | spawn2 Pixtt\_Kretv\_Krakxt · 298201, 0, 0, 161.0, 242.0, -4.125, 378 |
| Spawn\_PKK · - | — | spawn2 eq.ChooseRandom(298015,298016,298021), 0, 0, 76.0, 246.0, -2.75, 388 |
| Spawn\_PRT · - | — | spawn2 Pixtt\_Riel\_Tavas · 298032, 0, 0, 202.0, -586.0, -4.125, 380 |
| Spawn\_PRT · - | — | spawn2 eq.ChooseRandom(298015,298016,298021), 0, 0, 83.0, -586.0, -2.75, 378 |
| Spawn\_ZMKP · - | — | spawn2 Zun\`Muram\_Kvxe\_Pirik · 298029, 0, 0, 373.0, -686.0, -0.375, 352 |
| Spawn\_ZMKP · - | — | spawn2 eq.ChooseRandom(298015,298016,298021), 0, 0, 276.0, -685.0, -2.75, 366 |
| Spawn\_ZMSB · - | — | spawn2 Zun\`Muram\_Shaldn\_Boc · 298018, 0, 0, 366.0, 342.0, -0.375, 360 |
| Spawn\_ZMSB · - | — | spawn2 eq.ChooseRandom(298015,298016,298021), 0, 0, 274.0, 345.0, -2.75, 364 |
| Spawn\_ZMMD · - | — | spawn2 Zun\`Muram\_Mordl\_Delt · 298020, 0, 0, 369.0, 144.0, -0.375, 352 |
| Spawn\_ZMMD · - | — | spawn2 eq.ChooseRandom(298015,298016,298021), 0, 0, 270.0, 146.0, -2.75, 370 |
| Spawn\_ZMYV · - | — | spawn2 Zun\`Muram\_Yihst\_Vor · 298023, 0, 0, x, y, z, h |
| Spawn\_ZMYV · - | — | spawn2 \_ · 298000, 0, 0, x + 30, y + 30, z, h |
| Spawn\_ZMYV · - | — | spawn2 \_ · 298001, 0, 0, x + 30, y - 30, z, h |
| Spawn\_ZMYV · - | — | spawn2 \_ · 298003, 0, 0, x - 30, y + 30, z, h |
| Spawn\_ZMYV · - | — | spawn2 \_ · 298004, 0, 0, x - 30, y - 30, z, h |
| Spawn\_ZMYV · - | — | spawn2 \_ · 298005, 0, 0, x + 30, y, z, h |
| Spawn\_ZMYV · - | — | spawn2 \_ · 298006, 0, 0, x - 30, y, z, h |
| Spawn\_ZMYV · - | — | spawn2 eq.ChooseRandom(298015,298016,298021), 0, 0, 272.0, -487.0, -2.75, 354 |
| Spawn\_TMCV · - | — | spawn2 eq.ChooseRandom(298015,298016,298021), 0, 0, 602.0, 16.0, 25.125, 4 |
| Spawn\_TMCV · - | — | spawn2 eq.ChooseRandom(298015,298016,298021), 0, 0, 535.0, 72.0, 21.125, 14 |
| Spawn\_TMCV · - | — | spawn2 eq.ChooseRandom(298015,298016,298021), 0, 0, 601.0, -362.0, 25.125, 258 |
| Spawn\_TMCV · - | — | spawn2 eq.ChooseRandom(298015,298016,298021), 0, 0, 538.0, -416.0, 19.125, 258 |
| Spawn\_TMCV · - | — | spawn2 #Tunat\`Muram\_Cuu\_Vauax · 298014, 0, 0, 462, -171, 32, 128.2 |
| event\_signal · 195>197 | e.signal == 2 → expedition.valid | Door\_Unlock Door\_Unlock 18 • Door\_Unlock Door\_Unlock 2 |
| event\_signal · 195>197>202 | e.signal == 2 → expedition.valid → expedition:HasLockout(PXK\_EVENT) | Door\_Unlock Door\_Unlock 3 • Door\_Unlock Door\_Unlock 4 • Door\_Unlock Door\_Unlock 5 • Door\_Unlock Door\_Unlock 23 |
| event\_signal · 195>197>209 | e.signal == 2 → expedition.valid → expedition:HasLockout(PKK\_EVENT) | Door\_Unlock Door\_Unlock 6 • Door\_Unlock Door\_Unlock 7 • Door\_Unlock Door\_Unlock 8 • Door\_Unlock Door\_Unlock 13 |
| event\_signal · 195>197>216 | e.signal == 2 → expedition.valid → expedition:HasLockout(ZMSB\_EVENT) | Door\_Unlock Door\_Unlock 9 • Door\_Unlock Door\_Unlock 10 |
| event\_signal · 195>197>221 | e.signal == 2 → expedition.valid → expedition:HasLockout(ZMMD\_EVENT) | Door\_Unlock Door\_Unlock 12 • Door\_Unlock Door\_Unlock 11 |
| event\_signal · 195>197>226 | e.signal == 2 → expedition.valid → expedition:HasLockout(PRT\_EVENT) | Door\_Unlock Door\_Unlock 17 • Door\_Unlock Door\_Unlock 22 • Door\_Unlock Door\_Unlock 21 • Door\_Unlock Door\_Unlock 16 |
| event\_signal · 195>197>233 | e.signal == 2 → expedition.valid → expedition:HasLockout(ZMYV\_EVENT) | Door\_Unlock Door\_Unlock 20 • Door\_Unlock Door\_Unlock 19 |
| event\_signal · 195>197>238 | e.signal == 2 → expedition.valid → expedition:HasLockout(ZMKP\_EVENT) | Door\_Unlock Door\_Unlock 15 • Door\_Unlock Door\_Unlock 14 |
| event\_signal · 243 | Tacvi\_Lockouts\[e.signal\] ~= nil | AddLockout AddLockout Tacvi\_Lockouts\[e.signal\] |
| Spawn\_REMAINS1 · - | — | SetAppearance 3 • spawn2 #Rashere\`s\_Remains · 298031, 0, 0, 506, 147, -6.03, 480 |
| Spawn\_REMAINS2 · - | — | SetAppearance 3 • spawn2 #Kaikachi\`s\_Remains · 298017, 0, 0, 592, 313, -6.03, 440 |
| Spawn\_REMAINS3 · - | — | SetAppearance 3 • spawn2 #Lyndroh\`s\_Remains · 298010, 0, 0, 320, -144, 21.85, 96 |
| Spawn\_REMAINS4 · - | — | SetAppearance 3 • spawn2 #Silius\`\_Remains · 298009, 0, 0, 322, -199, 21.85, 168 |
| Spawn\_REMAINS5 · - | — | SetAppearance 3 • spawn2 #Maddoc\`s\_Remains · 298011, 0, 0, 483, -171, 25.85, 496 |
| Spawn\_REMAINS6 · - | — | SetAppearance 3 • spawn2 #Vahlara\`s\_Remains · 298024, 0, 0, 600, -588, -6.03, 0.0 |
| Spawn\_REMAINS7 · - | — | SetAppearance 3 • spawn2 #Valtron\`s\_Remains · 298019, 0, 0, 494, -494, -6.125, 312 |
| Spawn\_REMAINS8 · - | — | SetAppearance 3 • spawn2 #Prathun\`s\_Remains · 298022, 0, 0, 197, -493, -6.77, 121.2 |
| Spawn\_REMAINS9 · - | — | SetAppearance 3 • spawn2 #Rytan\`s\_Remains · 298034, 0, 0, 229, 149, -6.03, 504 |
| Spawn\_REMAINS10 · - | — | SetAppearance 3 • spawn2 #Xenaida\`s\_Remains · 298033, 0, 0, 230, 335, -6.03, 296 |
| Spawn\_REMAINS11 · - | — | SetAppearance 3 • spawn2 #Wijdan\`s\_Remains · 298030, 0, 0, 211, -683, -6.03, 496 |
| Spawn\_REMAINS12 · - | — | SetAppearance 3 • spawn2 #Absor\`s\_Remains · 298037, 0, 0, 66, -448, -6.03, 208 |
| Spawn\_REMAINS13 · - | — | SetAppearance 3 • spawn2 #Frizznik\`s\_Remains · 298036, 0, 0, 49, 251, -6.03, 40 |
| Spawn\_REMAINS14 · - | — | SetAppearance 3 • spawn2 #Zajeer\`s\_remains · 298038, 0, 0, 12, -106, -6.03, 264 |

