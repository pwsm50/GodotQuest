# Western Plains of Karana · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a wandering spirit](#q03738) · [Basil](#q03684) · [Brenzl McMannus](#q03685) · [Brother Chintle](#q03686) · [Brother Estle](#q03687) · [Brother Trintle](#q03688) · [Chief Goonda](#q03689) · [Chrislin Baker](#q03690) · [Cleet Miller](#q03691) · [Cleet Miller Jr](#q03692) · [Draze Slashyn](#q03693) · [Einhorst McMannus](#q03694) · [Frostbite](#q03695) · [Furball Miller](#q03696) · [Ghoul Messenger](#q03697) · [Gindlin Toxfodder](#q03698) · [Gomo Limerin](#q03699) · [Grebin Sneztop](#q03700) · [Guard Donlan](#q03702) · [Guard McCluskey](#q03703) · [GuardTrig](#q03701) · [Habastash Gikin](#q03704) · [Henina Miller](#q03705) · [Innkeep Danin](#q03706) · [Innkeep Rislarn](#q03707) · [Junth McMannus](#q03708) · [Kobot Dellin](#q03709) · [Konia Swiftfoot](#q03710) · [Kyle Rinlin](#q03711) · [Lander Billkin](#q03712) · [Lars McMannus](#q03713) · [Lempeck Hargrin](#q03714) · [Linaya Sowlin](#q03715) · [Lorisyn Oakwynd](#q03716) · [Maldin the Old](#q03717) · [Maligar](#q03718) · [Minda](#q03719) · [Minya Coldtoes](#q03720) · [Misla McMannus](#q03721) · [Mistrana Two Notes](#q03722) · [Misty Storyswapper](#q03723) · [Paglan](#q03724) · [Parcil Vinder](#q03725) · [Quegin Hadder](#q03726) · [Renux Herkanor](#q03727) · [Rongol](#q03728) · [Ronly Jogmill](#q03729) · [Ryshon Hunsti](#q03730) · [Sera McMannus](#q03731) · [Tiny Miller](#q03732) · [Tolony Marle](#q03733) · [Tukk](#q03734) · [Ulrich McMannus](#q03735) · [Vilnius the Small](#q03736) · [Yiz Pon](#q03737)

## Q03738

**a wandering spirit** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/a_wandering_spirit.lua)

NPC candidates 12083

**Inputs** · hail / shield of falsehood / last path

Source text matches [T03492](../../zones/qey2hh1/t-qey2hh1.md#t03492). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03684

**Basil** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Basil.lua)

NPC candidates 12190

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 1, 1200000 |
| event\_timer · - | — | depop |
| event\_combat · 11 | e.joined == true | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Basil.lua#L12) death · conflict • signal 12082, 1 • signal Frostbite · 12154, 1 |

## Q03685

**Brenzl McMannus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Brenzl_McMannus.lua)

NPC candidates 12096

**Inputs** · hail / halas / frostbite / ulrich / misla / einhorst / sera / lars / junth / wolves of the north / mother

Source text matches [T03441](../../zones/qey2hh1/t-qey2hh1.md#t03441). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03686

**Brother Chintle** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Brother_Chintle.lua)

NPC candidates 12144

**Inputs** · hail / rodcet / answers / oil / bertoxxulous / trintle / estle

Source text matches [T03442](../../zones/qey2hh1/t-qey2hh1.md#t03442). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03687

**Brother Estle** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Brother_Estle.lua)

NPC candidates 12043

**Inputs** · hail / prime healer / mass / blessed oil / temple of life / hayle / chintle / trintle

Source text matches [T03443](../../zones/qey2hh1/t-qey2hh1.md#t03443). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03688

**Brother Trintle** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Brother_Trintle.lua)

NPC candidates 12057

**Inputs** · hail / rodcet \| prime / chintle / estle / sewer

Source text matches [T03444](../../zones/qey2hh1/t-qey2hh1.md#t03444). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03689

**Chief Goonda** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Chief_Goonda.lua)

NPC candidates 12068

**Inputs** · hail / enchantment of the stone

Source text matches [T03445](../../zones/qey2hh1/t-qey2hh1.md#t03445). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03690

**Chrislin Baker** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Chrislin_Baker.lua)

NPC candidates 12074

**Inputs** · hail / writing materials / paper

Source text matches [T03446](../../zones/qey2hh1/t-qey2hh1.md#t03446). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03691

**Cleet Miller** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Cleet_Miller.lua)

NPC candidates 12108

Source text matches [T03447](../../zones/qey2hh1/t-qey2hh1.md#t03447). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03692

**Cleet Miller Jr** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Cleet_Miller_Jr.lua)

NPC candidates 12029

**Inputs** · hail / who \| what

Source text matches [T03448](../../zones/qey2hh1/t-qey2hh1.md#t03448). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03693

**Draze Slashyn** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Draze_Slashyn.lua)

NPC candidates 12181

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | move\_to -7756, -3726, 1 |
| event\_spawn · - | — | set\_timer "shout", 5000 |
| event\_timer · - | — | [L19 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Draze_Slashyn.lua#L19) Linaya, Sowlin, waiting, shouts, house · conflict |
| event\_timer · - | — | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Draze_Slashyn.lua#L20) chopped, forests, beauty, people, chop |
| event\_timer · - | — | stop\_timer "shout" |

## Q03694

**Einhorst McMannus** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Einhorst_McMannus.lua)

NPC candidates 12091

**Inputs** · hail / home / halas / searching for the fugitive / delivery / lion meat / frostbite / wolves of the north / helsa

Source text matches [T03450](../../zones/qey2hh1/t-qey2hh1.md#t03450). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03695

**Frostbite** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Frostbite.lua)

NPC candidates 12154

**Inputs** · hail

Source text matches [T03451](../../zones/qey2hh1/t-qey2hh1.md#t03451). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03696

**Furball Miller** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Furball_Miller.lua)

NPC candidates 12041

**Inputs** · hail / blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Furball_Miller.lua#L3) \[father / Blackburrow\] · Hiya, Bark, Furball, Miller, Blackburrow, Qeynos, senseless, father's, fighting, course, father |
| event\_say · 4 | e.message:findi("blackburrow") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Furball_Miller.lua#L5) Blackburrow, Sabertooths, Qeynos, different, fighting, remember, realize, always |
| event\_waypoint\_arrive · 10 | e.wp == 4 | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Furball_Miller.lua#L11) gathers, straw, bale |

## Q03697

**Ghoul Messenger** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Ghoul_Messenger.lua)

NPC candidates 12003

Source text matches [T03453](../../zones/qey2hh1/t-qey2hh1.md#t03453). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03698

**Gindlin Toxfodder** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Gindlin_Toxfodder.lua)

NPC candidates 12011

**Inputs** · hail / death juice

Source text matches [T03454](../../zones/qey2hh1/t-qey2hh1.md#t03454). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03699

**Gomo Limerin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Gomo_Limerin.lua)

NPC candidates 12155

**Inputs** · hail

Source text matches [T03455](../../zones/qey2hh1/t-qey2hh1.md#t03455). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03700

**Grebin Sneztop** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Grebin_Sneztop.lua)

NPC candidates 12130

**Inputs** · hail

Source text matches [T03456](../../zones/qey2hh1/t-qey2hh1.md#t03456). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03702

**Guard Donlan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Guard_Donlan.lua)

NPC candidates 12147

**Inputs** · hail / travel tax

Source text matches [T03458](../../zones/qey2hh1/t-qey2hh1.md#t03458). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03703

**Guard McCluskey** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Guard_McCluskey.lua)

NPC candidates 12090

Source text matches [T03459](../../zones/qey2hh1/t-qey2hh1.md#t03459). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03701

**GuardTrig** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/GuardTrig.lua)

NPC candidates 12192

Source text matches [T03457](../../zones/qey2hh1/t-qey2hh1.md#t03457). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03704

**Habastash Gikin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Habastash_Gikin.lua)

NPC candidates 12124

**Inputs** · hail

Source text matches [T03460](../../zones/qey2hh1/t-qey2hh1.md#t03460). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03705

**Henina Miller** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Henina_Miller.lua)

NPC candidates 12026

**Inputs** · hail / cleet / kids / junior / furball / tiny / scarecrow / chanda \| baobob

Source text matches [T03461](../../zones/qey2hh1/t-qey2hh1.md#t03461). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03706

**Innkeep Danin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Innkeep_Danin.lua)

NPC candidates 12102

**Inputs** · hail

Source text matches [T03462](../../zones/qey2hh1/t-qey2hh1.md#t03462). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03707

**Innkeep Rislarn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Innkeep_Rislarn.lua)

NPC candidates 12103

**Inputs** · hail

Source text matches [T03463](../../zones/qey2hh1/t-qey2hh1.md#t03463). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03708

**Junth McMannus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Junth_McMannus.lua)

NPC candidates 12101

**Inputs** · hail / halas / frostbite / ulrich / misla / einhorst / sera / brenzl / lars / wolves of the north / mother

Source text matches [T03464](../../zones/qey2hh1/t-qey2hh1.md#t03464). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03709

**Kobot Dellin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Kobot_Dellin.lua)

NPC candidates 12165

**Inputs** · hail

Source text matches [T03465](../../zones/qey2hh1/t-qey2hh1.md#t03465). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03710

**Konia Swiftfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Konia_Swiftfoot.lua)

NPC candidates 12117

**Inputs** · hail / like to participate / ready

Source text matches [T03466](../../zones/qey2hh1/t-qey2hh1.md#t03466). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03711

**Kyle Rinlin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Kyle_Rinlin.lua)

NPC candidates 12159

**Inputs** · hail

Source text matches [T03467](../../zones/qey2hh1/t-qey2hh1.md#t03467). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03712

**Lander Billkin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lander_Billkin.lua)

NPC candidates 12166

**Inputs** · hail

Source text matches [T03468](../../zones/qey2hh1/t-qey2hh1.md#t03468). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03713

**Lars McMannus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lars_McMannus.lua)

NPC candidates 12093

**Inputs** · hail / halas / frostbite / ulrich / misla / einhorst / sera / brenzl / junth / wolves of the north / mother

Source text matches [T03469](../../zones/qey2hh1/t-qey2hh1.md#t03469). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03714

**Lempeck Hargrin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lempeck_Hargrin.lua)

NPC candidates 12080

**Inputs** · hail / come down / potion

Source text matches [T03470](../../zones/qey2hh1/t-qey2hh1.md#t03470). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03715

**Linaya Sowlin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Linaya_Sowlin.lua)

NPC candidates 12088

**Inputs** · hail / note / unkempt druids / move from the jaggedpine

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Linaya_Sowlin.lua#L12) \[move from the Jaggedpine\] · Plains, Karana, Jaggedpine, especially, patrolled, sparsely, traveler, another · warning, greeting |
| event\_say · 13 | e.message:findi("note") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Linaya_Sowlin.lua#L14) \[Unkempt Druids\] · Unkempt, Druids, Gerael, Woodone, Surefall, Glade, glimpse, chance, spoke, note, read |
| event\_say · 15 | e.message:findi("unkempt druids") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Linaya_Sowlin.lua#L16) Unkempt, Druids, Jaggedpine, whereabouts, learned, rangers, anyone, crazed · hunt |
| event\_say · 17 | e.message:findi("move from the jaggedpine") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Linaya_Sowlin.lua#L18) Jaggedpine, beautiful, farmhouse, inherited, believe, farmer |
| event\_trade · 25 | Flask of Nitrates #13945 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Linaya_Sowlin.lua#L26) \[note / Unkempt Druids\] · Tunare, Unkempt, Druids, merchant, dropped, reading, fellow, nearby · hunt, gratitude • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 2 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -2 • Faction Guards of Qeynos #262 1 • QuestReward none · XP 10 · coin 0c 0s 0g 0p • unique\_spawn Draze\_Slashyn · 12181, 0, 0, -8000, -3400, 23, 102.9 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03716

**Lorisyn Oakwynd** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua)

**Inputs** · hail / beast / report / poison / escape / planar disturbance / bloodsabers / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ww", 3600000 |
| event\_timer · - | — | unique\_spawn 4209, 0, 0, 1081, 2806, -33.3, 28 |
| event\_timer · - | — | [L7 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua#L7) everything, distance, eerily, silent, heard |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua#L12) \[beasts / planar disturbance\] · Beware, flame-orange, lycanthropes, disturbance, quantities, increased · warning |
| event\_say · 13 | e.message:findi("beast") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua#L14) \[reports\] · anything, werewolf, reports, almost, attack · conflict |
| event\_say · 15 | e.message:findi("report") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua#L16) \[poison\] · Fangbreakers, werewolves, contains, renowned, severely, werewolf |
| event\_say · 17 | e.message:findi("poison") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua#L18) \[escaped\] · Because, poison-tipped, fearsome, escaped, tracked, afraid · hunt |
| event\_say · 19 | e.message:findi("escape") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua#L20) \[reward\] · concoction, lumbering, approach, consider, already · request, gratitude, conflict |
| event\_say · 21 | e.message:findi("planar disturbance") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua#L22) \[Bloodsabers\] · Bloodsabers, Qeynos, Rumor, Strong, investigating, extraplanar, activities, werewolves, creatures · gratitude, conflict |
| event\_say · 23 | e.message:findi("bloodsabers") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua#L24) Normally, However, God, Disease, Magic, Druzzil, necromancers, erratically, worshippers, worshipping, strangely |
| event\_say · 25 | e.message:findi("reward") and player:GetFactionValue(NPC) \>= 1900 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua#L26) Praise, Tunare, Plaguebringer, Paladin, Marnek, Something, Planar, excursion, strangely, suffering, chanting, directly • SummonCursorItem Ghostly Bridle #31492 |
| event\_say · 28 | e.message:findi("reward") and player:GetFactionValue(NPC) \< 1900 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua#L29) While, contribute, consider, research, efforts, someone |
| event\_trade · 36 | ? #2662 | [L37 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Lorisyn_Oakwynd.lua#L37) lycanthropes, creatures, effective, against, applies · gratitude, conflict • QuestReward Darkwood Staff #6048 · XP 5000 · coin 0c 0s 0g 0p • Faction The Oakwynd Twins #20000 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03717

**Maldin the Old** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Maldin_the_Old.lua)

NPC candidates 12138

**Inputs** · follower of karana / blessing / karana bandit

Source text matches [T03472](../../zones/qey2hh1/t-qey2hh1.md#t03472). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03718

**Maligar** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Maligar.lua)

NPC candidates 12076

Source text matches [T03473](../../zones/qey2hh1/t-qey2hh1.md#t03473). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03719

**Minda** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Minda.lua)

NPC candidates 12151

**Inputs** · hail / follower of karana / blessing / karana bandit

Source text matches [T03474](../../zones/qey2hh1/t-qey2hh1.md#t03474). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03720

**Minya Coldtoes** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Minya_Coldtoes.lua)

NPC candidates 12024

**Inputs** · follower of Karana / blanket / karana bandit

Source text matches [T03475](../../zones/qey2hh1/t-qey2hh1.md#t03475). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03721

**Misla McMannus** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Misla_McMannus.lua)

NPC candidates 12094

**Inputs** · hail / lion meat / halas / frostbite / ulrich / sera / einhorst / lars / brenzl / junth / wolves of the north

Source text matches [T03476](../../zones/qey2hh1/t-qey2hh1.md#t03476). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03722

**Mistrana Two Notes** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Mistrana_Two_Notes.lua)

NPC candidates 12118

**Inputs** · hail / mail \| deliver \| Qeynos / interested / deliver \| Qeynos

Source text matches [T03477](../../zones/qey2hh1/t-qey2hh1.md#t03477). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03723

**Misty Storyswapper** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Misty_Storyswapper.lua)

NPC candidates 12100

**Inputs** · hail / Guard McCluskey

Source text matches [T03478](../../zones/qey2hh1/t-qey2hh1.md#t03478). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03724

**Paglan** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Paglan.lua)

NPC candidates 12191

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 1, 1200000 |
| event\_timer · - | — | depop |
| event\_combat · 11 | e.joined == true | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Paglan.lua#L12) Raise, guard, talk • signal 12082, 1 • signal Frostbite · 12154, 1 |

## Q03725

**Parcil Vinder** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Parcil_Vinder.lua)

NPC candidates 12171

**Inputs** · hail

Source text matches [T03480](../../zones/qey2hh1/t-qey2hh1.md#t03480). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03726

**Quegin Hadder** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Quegin_Hadder.lua)

NPC candidates 12164

**Inputs** · hail

Source text matches [T03481](../../zones/qey2hh1/t-qey2hh1.md#t03481). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03727

**Renux Herkanor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Renux_Herkanor.lua)

NPC candidates 12032

**Inputs** · hail / ruined

Source text matches [T03482](../../zones/qey2hh1/t-qey2hh1.md#t03482). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03728

**Rongol** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Rongol.lua)

NPC candidates 12107

**Inputs** · hail / follower of Karana / blanket / karana bandits

Source text matches [T03483](../../zones/qey2hh1/t-qey2hh1.md#t03483). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03729

**Ronly Jogmill** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Ronly_Jogmill.lua)

NPC candidates 12170

**Inputs** · hail

Source text matches [T03484](../../zones/qey2hh1/t-qey2hh1.md#t03484). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03730

**Ryshon Hunsti** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Ryshon_Hunsti.lua)

NPC candidates 12081

**Inputs** · hail / enlightenment / looking for a sword / power / sword of nobility

Source text matches [T03485](../../zones/qey2hh1/t-qey2hh1.md#t03485). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03731

**Sera McMannus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Sera_McMannus.lua)

NPC candidates 12095

**Inputs** · hail / halas / frostbite / ulrich / misla / einhorst / lars / brenzl / junth / wolves of the north / mother

Source text matches [T03486](../../zones/qey2hh1/t-qey2hh1.md#t03486). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03732

**Tiny Miller** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Tiny_Miller.lua)

NPC candidates 12109

**Inputs** · hail / work

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() \>= 1 → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Tiny_Miller.lua#L4) \[work\] · Mez, Weez, finish, stop, talk, work · standing |
| event\_say · 2>5 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() \>= 1 → e.message:findi("work") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Tiny_Miller.lua#L6) haul, sack · question |
| event\_trade · 13>14 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() \>= 1 → player:GetFactionValue(NPC) \>= 0 -- indifferent and Sack of Hay #13990 + Sack of Hay #13990 + Sack of Hay #13990 + ? #13900 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Tiny_Miller.lua#L18) Yooz, shinystone, helping, field, nice • QuestReward Plains Pebble #12832 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03733

**Tolony Marle** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Tolony_Marle.lua)

NPC candidates 12162

**Inputs** · hail

Source text matches [T03487](../../zones/qey2hh1/t-qey2hh1.md#t03487). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03734

**Tukk** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Tukk.lua)

NPC candidates 12085

**Inputs** · hail / follower of Karana / blanket / karana bandits

Source text matches [T03488](../../zones/qey2hh1/t-qey2hh1.md#t03488). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03735

**Ulrich McMannus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Ulrich_McMannus.lua)

NPC candidates 12092

**Inputs** · hail / frostbite / searching for the fugitive / tracking prey / halas / junth / misla / einhorst / sera / brenzl / lars / wolves of the north

Source text matches [T03489](../../zones/qey2hh1/t-qey2hh1.md#t03489). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03736

**Vilnius the Small** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Vilnius_the_Small.lua)

NPC candidates 12019

**Inputs** · hail / rump / stanos / who.\* you / malka / delayed / job / help

Source text matches [T03490](../../zones/qey2hh1/t-qey2hh1.md#t03490). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03737

**Yiz Pon** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/qey2hh1/Yiz_Pon.lua)

NPC candidates 12006

**Inputs** · hail / skull / beasts / hyrill \| freeport

Source text matches [T03491](../../zones/qey2hh1/t-qey2hh1.md#t03491). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

