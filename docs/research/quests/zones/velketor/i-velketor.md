# Velketor's Labyrinth · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A chill](#i07764) · [a glimmering orb](#i07781) · [a shimmering orb](#i07782) · [A stalagtite](#i07765) · [A tentacle](#i07766) · [Bjoron Axefall](#i07767) · [Bledrek](#i07762) · [Brumen Firehammer](#i07768) · [Bryma Loftaxe](#i07769) · [Dlemin Whiteforge](#i07770) · [Drella Stonegrinder](#i07771) · [Frekka Alebringer](#i07772) · [From no where](#i07773) · [Ice](#i07774) · [Kerdelb](#i07763) · [Khlem Alestone](#i07775) · [Something seems](#i07776) · [TerrorSpawner](#i07777) · [The hair](#i07778) · [The walls](#i07779) · [You are](#i07780)

## I07764

**A chill** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/A_chill.lua)

NPC candidates 112087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/A_chill.lua#L3) existence, beast, fades, spine, down • spawn2 eq.ChooseRandom(112047,112046,112047,112045), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I07781

**a glimmering orb** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/a_glimmering_orb.lua)

NPC candidates 112070, 112074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 50, ex + 50, ey - 50, ey + 50, ez - 10, ez + 20 |
| event\_enter · - | — | CastSpell 863, player.ID, 0, 1 |

## I07782

**a shimmering orb** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/a_shimmering_orb.lua)

NPC candidates 112092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 65, ex + 65, ey - 65, ey + 65, ez - 10, ez + 20 |
| event\_enter · - | — | CastSpell 2098, player.ID, 0, 1 |

## I07765

**A stalagtite** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/A_stalagtite.lua)

NPC candidates 112075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/A_stalagtite.lua#L3) suddenly, comes, life • spawn2 eq.ChooseRandom(112047,112046,112047,112045), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I07766

**A tentacle** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/A_tentacle.lua)

NPC candidates 112079

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/A_tentacle.lua#L3) strikes • spawn2 eq.ChooseRandom(112047,112046,112047,112045), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I07767

**Bjoron Axefall** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Bjoron_Axefall.lua)

NPC candidates 112031

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Bjoron_Axefall.lua#L3) beginning |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Bjoron_Axefall.lua#L9) beginning • signal Khlem\_Alestone · 112032, 1 |

## I07762

**Bledrek** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/%2523Bledrek.lua)

NPC candidates 112054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Bled · 112055, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07768

**Brumen Firehammer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Brumen_Firehammer.lua)

NPC candidates 112034

**Inputs** · hail / staring / not / sleep

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Brumen_Firehammer.lua#L3) eyeballs, staring, pluck |
| event\_say · 4 | e.message:findi("staring") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Brumen_Firehammer.lua#L5) corner, course, bear, cave |
| event\_say · 6 | e.message:findi("not") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Brumen_Firehammer.lua#L7) Huge, Dlemin, waiting, hungry, blind, claws, sleep · question · variable |
| event\_say · 8 | e.message:findi("sleep") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Brumen_Firehammer.lua#L9) Forever, awake, sleep, stay |
| event\_signal · 14 | e.signal == 1 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Brumen_Firehammer.lua#L15) corner, course, bear, cave |

## I07769

**Bryma Loftaxe** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Bryma_Loftaxe.lua)

NPC candidates 112036

**Inputs** · hail / frekka / experimented / leave / glrarm / velketor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Bryma_Loftaxe.lua#L3) Speak, Frekka, outlander, whispers, others, softly |
| event\_say · 4 | e.message:findi("frekka") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Bryma_Loftaxe.lua#L5) experimented, whispers, loudly, return, leave · request, standing |
| event\_say · 6 | e.message:findi("experimented") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Bryma_Loftaxe.lua#L7) Frekka's, whispers, placed, beast, bear, head • signal Frekka\_Alebringer · 112037, 1 |
| event\_say · 9 | e.message:findi("leave") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Bryma_Loftaxe.lua#L10) Velketor, Glrarm, Bryma, enchantment, impossible, whispers, herself, husband · standing • signal Brumen\_Firehammer · 112034, 1 |
| event\_say · 12 | e.message:findi("glrarm") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Bryma_Loftaxe.lua#L13) Velketor, Glrarm, Bryma, horrible, laughter, citadel, outside, quietly · standing |
| event\_say · 14 | e.message:findi("velketor") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Bryma_Loftaxe.lua#L15) Rallos, Zek, Kael, Drakkel, sorcerer, whispers, against, twisted, giant |

## I07770

**Dlemin Whiteforge** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Dlemin_Whiteforge.lua)

NPC candidates 112035

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Dlemin_Whiteforge.lua#L3) fierce, growls, bear, cave |

## I07771

**Drella Stonegrinder** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Drella_Stonegrinder.lua)

NPC candidates 112033

**Inputs** · hail / beginning

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Drella_Stonegrinder.lua#L3) beginning |
| event\_say · 4 | e.message:findi("beginning") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Drella_Stonegrinder.lua#L5) things • signal Bjoron\_Axefall · 112031, 1 |

## I07772

**Frekka Alebringer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Frekka_Alebringer.lua)

NPC candidates 112037

**Inputs** · hail / experiment / beast / eating your mind

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Frekka_Alebringer.lua#L3) experiments, noise, reach, words, ears |
| event\_say · 4 | e.message:findi("experiment") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Frekka_Alebringer.lua#L5) Frekka, screams, beasts, clasps, shakes, alone · standing • signal Brumen\_Firehammer · 112034, 1 |
| event\_say · 7 | e.message:findi("beast") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Frekka_Alebringer.lua#L8) eating, howls, head, mind, pain |
| event\_say · 9 | e.message:findi("eating your mind") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Frekka_Alebringer.lua#L10) ignore, tenses, tries |
| event\_signal · 15 | e.signal == 1 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Frekka_Alebringer.lua#L16) ignore, tenses, tries |

## I07773

**From no where** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/From_no_where.lua)

NPC candidates 112086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/From_no_where.lua#L3) springs, attack, terror · conflict • spawn2 eq.ChooseRandom(112047,112046,112047,112045), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I07774

**Ice** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Ice.lua)

NPC candidates 112078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Ice.lua#L3) crystalline, shimmers, emerges, beast, floor • spawn2 eq.ChooseRandom(112047,112046,112047,112045), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I07763

**Kerdelb** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/%2523Kerdelb.lua)

NPC candidates 112052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Kerd · 112085, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07775

**Khlem Alestone** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Khlem_Alestone.lua)

NPC candidates 112032

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Khlem_Alestone.lua#L3) beginning |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Khlem_Alestone.lua#L9) middle |

## I07776

**Something seems** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Something_seems.lua)

NPC candidates 112090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/Something_seems.lua#L3) shadows, lunges • spawn2 eq.ChooseRandom(112047,112046,112047,112045), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I07777

**TerrorSpawner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/TerrorSpawner.lua)

NPC candidates 112097

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 a\_crystalline\_shard · 112047, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## I07778

**The hair** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/The_hair.lua)

NPC candidates 112089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/The_hair.lua#L3) straight, stands, neck • spawn2 eq.ChooseRandom(112047,112046,112047,112045), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I07779

**The walls** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/The_walls.lua)

NPC candidates 112080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/The_walls.lua#L3) shimmer, lunges, within, beast, seem • spawn2 eq.ChooseRandom(112047,112046,112047,112045), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I07780

**You are** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/You_are.lua)

NPC candidates 112106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/velketor/You_are.lua#L3) assaulted, freezing, hissing, blast, sound • spawn2 eq.ChooseRandom(112047,112046,112047,112045), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

