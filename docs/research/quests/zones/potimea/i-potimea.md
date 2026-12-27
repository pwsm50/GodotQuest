# Plane of Time · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a guardian of the ages](#i05098) · [a misplaced knight](#i05099) · [a nobleman of the past](#i05100) · [a nomadic barbarian](#i05101) · [a nomadic gnome](#i05102) · [a suspended commoner](#i05103) · [a time traveler](#i05104) · [a timekeeper of the ages](#i05096) · [Herald of Druzzil Ro](#i05097) · [player](#i05105)

## I05098

**a guardian of the ages** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_guardian_of_the_ages.lua)

NPC candidates 219012, 219013

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -426 and NPC.Y == 885 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_guardian_of_the_ages.lua#L7) Freeport, remember, mystery, serving, become, knight |
| event\_say · 5>8 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -515 and NPC.Y == 848 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_guardian_of_the_ages.lua#L9) Collation, Trade, Folk, Commonlands, attempting, mysterious, questioned, hourglass, sometime · request, greeting · variable |
| event\_say · 5>10 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -596 and NPC.Y == 881 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_guardian_of_the_ages.lua#L11) committed, strangers, everyday, presence, terrible · standing · variable |
| event\_say · 5>12 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -511 and NPC.Y == 922 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_guardian_of_the_ages.lua#L13) Qeynos, aquaducts, exploring, questions, accident, answered · question · variable |

## I05099

**a misplaced knight** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_misplaced_knight.lua)

NPC candidates 219020, 219021

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -209 and NPC.Y == 671 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_misplaced_knight.lua#L7) Hopefully, significant, another, happens, imagine, nothing · request |
| event\_say · 5>8 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -166 and NPC.Y == 629 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_misplaced_knight.lua#L9) discovering, traveled, purpose, unknown, cursed · greeting, question · variable |
| event\_say · 5>10 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -209 and NPC.Y == 584 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_misplaced_knight.lua#L11) Speak, immediately, infiltrate, intentions, defenses, clearly · variable |
| event\_say · 5>12 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -254 and NPC.Y == 630 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_misplaced_knight.lua#L13) Mithaniel, Marr, However, vanquished, mistakes, inhabit, pleased, purpose · request · variable |

## I05100

**a nobleman of the past** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nobleman_of_the_past.lua)

NPC candidates 219011, 219019, 219016

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 13>14 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -210 and NPC.Y == 988 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nobleman_of_the_past.lua#L15) Regardless, principal, humanoid, yourself, another, mission · variable |
| event\_say · 13>16 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -369 and NPC.Y == 629 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nobleman_of_the_past.lua#L17) Pleased, Temple, Marr, happened, horrible, residing, cabinet, council · variable |
| event\_say · 13>18 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -917 and NPC.Y == 883 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nobleman_of_the_past.lua#L19) Pleased, intentions, throughout, creatures, different, traveling · warning · variable |
| event\_say · 13>20 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -786 and NPC.Y == 1169 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nobleman_of_the_past.lua#L21) Howdy, newcomers, remember, yourself, friends, afraid · greeting · variable |

## I05101

**a nomadic barbarian** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_barbarian.lua)

NPC candidates 219041, 219043, 219042, 219040

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 570 and NPC.Y == -571 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_barbarian.lua#L7) brother, returns, excuse, patrol, remain · variable |
| event\_say · 5>8 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 570 and NPC.Y == -606 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_barbarian.lua#L9) yesterday, happened, remember, changed, nothing |
| event\_say · 5>10 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 608 and NPC.Y == -637 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_barbarian.lua#L11) Pleased, Almost, disappearance, inhabitants, traveler, yourself, exactly · question |
| event\_say · 5>12 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 647 and NPC.Y == -637 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_barbarian.lua#L13) Halas, Until, Ice, Orcs, Giving, shamanistic, shimmering, against, brother, soldier |
| event\_say · 5>14 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 698 and NPC.Y == -611 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_barbarian.lua#L15) Blackburrow, transported, companions, dastardly, ferocious, received · hunt · variable |
| event\_say · 5>16 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 697 and NPC.Y == -571 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_barbarian.lua#L17) 2, received, remember, cottage, evening, friends |

## I05102

**a nomadic gnome** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_gnome.lua)

NPC candidates 219033, 219034, 219037, 219038, 219036

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 1029 and NPC.Y == -97 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_gnome.lua#L7) spectacles, traveler, dangers, trusty, exist |
| event\_say · 5>8 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 1022 and NPC.Y == -238 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_gnome.lua#L9) Curiosity, That's, mysterious, shimmering, attempted, yesterday, arriving · directions |
| event\_say · 5>10 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 1114 and NPC.Y == -387 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_gnome.lua#L11) Steamfont, clockwork, dwellings, visitors, decided, pleased · variable |
| event\_say · 5>12 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 1138 and NPC.Y == -626 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_gnome.lua#L13) Deraos, brother, brought, waited, home, hope · question |
| event\_say · 5>14 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 1172 and NPC.Y == -696 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_gnome.lua#L15) transported, exploring, pleasant, remember, stranger · greeting |
| event\_say · 5>16 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 1025 and NPC.Y == -719 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_nomadic_gnome.lua#L17) Howdy, mysterious, exploring, dwelling, courage, welcome · greeting, standing · variable |

## I05103

**a suspended commoner** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_suspended_commoner.lua)

NPC candidates 219032, 219029, 219039, 219031

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 606 and NPC.Y == 104 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_suspended_commoner.lua#L7) Tread, intentions, possibly, lightly, behind, beyond · warning · variable |
| event\_say · 5>8 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 1020 and NPC.Y == 195 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_suspended_commoner.lua#L9) remember, stranger, though, cool, home · greeting |
| event\_say · 5>10 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 1066 and NPC.Y == 105 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_suspended_commoner.lua#L11) certainly, newcomer, pleased, someday, become · directions |
| event\_say · 5>12 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 502 and NPC.Y == -589 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_suspended_commoner.lua#L13) Cold, surroundings, existence, normal, placed, return · request · variable |
| event\_say · 5>14 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 626 and NPC.Y == -699 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_suspended_commoner.lua#L15) separation, including, banished, remember, mortal |
| event\_say · 5>16 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == 756 and NPC.Y == -591 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_suspended_commoner.lua#L17) Although, involuntarily, companions, difficult, purposely, besides |

## I05104

**a time traveler** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_time_traveler.lua)

NPC candidates 219015, 219014, 219017, 219018

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -412 and NPC.Y == 1111 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_time_traveler.lua#L7) Erudin, transportation, manufactured, innumerable, transporter, short-term · directions, greeting · variable |
| event\_say · 5>8 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -493 and NPC.Y == 1142 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_time_traveler.lua#L9) Bertoxxulous, greatsword, adversary, magical, wielded, awaken |
| event\_say · 5>10 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -559 and NPC.Y == 1074 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_time_traveler.lua#L11) Erudin, City, approached, possession, understand, transport, business · greeting, question · variable |
| event\_say · 5>12 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -648 and NPC.Y == 1113 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_time_traveler.lua#L13) While, unbelievable, attempting, construct, venturing, research · greeting, question |
| event\_say · 5>14 | e.message:findi("hail") and not NPC:IsEngaged() → NPC.X == -651 and NPC.Y == 1201 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/a_time_traveler.lua#L15) recently, arrived, unable, tests, hope · variable |

## I05096

**a timekeeper of the ages** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/%2523a_timekeeper_of_the_ages.lua)

NPC candidates 219022, 219028

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 13>14 | e.message:findi("hail") → NPC.X == 289 and NPC.Y == 346 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/%2523a_timekeeper_of_the_ages.lua#L15) Over, Inside, destruction, everywhere, scattered, creature, precious · directions, greeting · variable |
| event\_say · 13>16 | e.message:findi("hail") → NPC.X == 358 and NPC.Y == -150 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/%2523a_timekeeper_of_the_ages.lua#L17) interesting, mysterious, creatures, knowledge, questions · request, directions, greeting · variable |
| event\_say · 13>18 | e.message:findi("hail") → NPC.X == -384 and NPC.Y == 13 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/%2523a_timekeeper_of_the_ages.lua#L19) Behind, mysterious, creatures, existence, believed, section · directions, greeting · variable |
| event\_say · 13>20 | e.message:findi("hail") → NPC.X == -152 and NPC.Y == -369 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/%2523a_timekeeper_of_the_ages.lua#L21) Time, Behind, Shissar, Sphinx, intelligence, ancient, cryptic, prowess, supreme · greeting |
| event\_say · 13>22 | e.message:findi("hail") → NPC.X == -198 and NPC.Y == 340 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/%2523a_timekeeper_of_the_ages.lua#L23) Gerala, Hirelsaob, Paladin, Marr, Dark, Elves, Nektulos, Behind, representation, expedition, humanoids, inhabited, defended · directions · variable |

## I05097

**Herald of Druzzil Ro** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/Herald_of_Druzzil_Ro.lua)

NPC candidates 219055

**Inputs** · hail / send

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/Herald_of_Druzzil_Ro.lua#L5) \[send send\] · Plane, Knowledge, Even, Things, transportation, distorted, fractured, remember, strength · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/Herald_of_Druzzil_Ro.lua#L5) send |
| event\_say · 6 | e.message:findi("send") | MovePC 202, 232.92, -248.8, -125.0, 330 |

## I05105

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L4 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/player.lua#L4) Prison, Forsaken |
| event\_click\_door · 12 | door\_id \>= 8 and door\_id \<=12 | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/player.lua#L13) brighter, begins, portal, glow |
| event\_click\_door · 12>16>19 | door\_id \>= 8 and door\_id \<=12 → dz.valid → instance\_id == nil | [L20 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/player.lua#L20) Unable, Expedition, instance, valid, yell · directions |
| event\_click\_door · 12>16 | door\_id \>= 8 and door\_id \<=12 → dz.valid | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/player.lua#L24) steadily, briefly, flashes, portal, glows |
| event\_click\_door · 12>16>27 | door\_id \>= 8 and door\_id \<=12 → dz.valid → dz:HasLockout('Phase 1 Complete') and dz:HasLockout('Phase 2 Complete') and not dz:HasLockout('Phase 3 Complete') | MovePCInstance 223, tonumber(instance\_id), 585, 1110, 496, 127 |
| event\_click\_door · 12>16>30 | door\_id \>= 8 and door\_id \<=12 → dz.valid → dz:HasLockout('Phase 1 Complete') and dz:HasLockout('Phase 2 Complete') and dz:HasLockout('Phase 3 Complete') and not dz:HasLockout('Phase 4 Complete') | MovePCInstance 223, tonumber(instance\_id), -395, 0, 350, 127 |
| event\_click\_door · 12>16>33 | door\_id \>= 8 and door\_id \<=12 → dz.valid → dz:HasLockout('Phase 1 Complete') and dz:HasLockout('Phase 2 Complete') and dz:HasLockout('Phase 3 Complete') and dz:HasLockout('Phase 4 Complete') and not dz:HasLockout('Phase 5 Complete') | MovePCInstance 223, tonumber(instance\_id), -410, 0, 5, 127 |
| event\_click\_door · 12>16>36 | door\_id \>= 8 and door\_id \<=12 → dz.valid → dz:HasLockout('Phase 1 Complete') and dz:HasLockout('Phase 2 Complete') and dz:HasLockout('Phase 3 Complete') and dz:HasLockout('Phase 4 Complete') and dz:HasLockout('Phase 5 Complete') and not dz:HasLockout('Phase 6 Complete') | MovePCInstance 223, tonumber(instance\_id), 330, 0, 5, 127 |
| event\_click\_door · 12>16>42 | door\_id \>= 8 and door\_id \<=12 → dz.valid → door\_id == 8 | MovePCInstance 223, tonumber(instance\_id), -36, 1352, 496, 124 |
| event\_click\_door · 12>16>45 | door\_id \>= 8 and door\_id \<=12 → dz.valid → door\_id == 9 | MovePCInstance 223, tonumber(instance\_id), -51, 857, 496, 124 |
| event\_click\_door · 12>16>48 | door\_id \>= 8 and door\_id \<=12 → dz.valid → door\_id == 10 | MovePCInstance 223, tonumber(instance\_id), -35, 1636, 496, 124 |
| event\_click\_door · 12>16>51 | door\_id \>= 8 and door\_id \<=12 → dz.valid → door\_id == 11 | MovePCInstance 223, tonumber(instance\_id), -55, 569, 496, 124 |
| event\_click\_door · 12>16>54 | door\_id \>= 8 and door\_id \<=12 → dz.valid → door\_id == 12 | MovePCInstance 223, tonumber(instance\_id), -27, 1103, 496, 124 |
| event\_click\_door · 12>58>60>61 | door\_id \>= 8 and door\_id \<=12 → otherwise → dz.valid → dz.InstanceID == 0 | [L62 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potimea/player.lua#L62) Instance, created, failed, yell |

