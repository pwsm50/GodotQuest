# mirb · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Durgin Skell](#i03834) · [Laskuth the Colossus](#i03833) · [Marrow the Broken](#i03835) · [script init](#i03836)

## I03834

**Durgin Skell** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua)

NPC candidates 237743

**Inputs** · hail / monstrositie / skeletons / bone(.\*)golem / maw / sludge / progress / lirprin sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 16 | events\_completed == 1 | [L17 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L17) completed, tasks, four |
| event\_signal · 18 | events\_completed == 2 | [L19 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L19) Two, completed, tasks, four |
| event\_signal · 20 | events\_completed == 3 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L21) Three, completed, tasks, four |
| event\_signal · 22 | events\_completed == 4 | [L23 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L23) Durgin, completed, success, inform, return, tasks · request |
| event\_signal · 24 | events\_completed == 5 | [L25 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L25) surrounding, dungeon's, shattered, treasure, victory |
| event\_signal · 38 | e.signal == 6 | spawn2 #a\_frost\_glazed\_box · 237763, 0, 0, 162, 410, -41.12, 385 • spawn2 #a\_frozen\_treasure\_chest · 237790, 0, 0, 169, 452, -44.12, 208 |
| event\_signal · 38>52 | e.signal == 6 → sharalla\_complete | spawn2 a\_weathered \_barrel · 237000, 0, 0, 157, 359, -31.50, 0 |
| event\_say · 60>61 | e.message:findi("hail") → events\_completed == 0 | [L62 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L62) \[monstrosities\] · Durgin, Skell, Morden's, monstrosities, exterminate, nightmare, apparent, brothers · gratitude, standing · variable • [L62 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L62) monstrosities |
| event\_say · 60>63 | e.message:findi("hail") → events\_completed == 1 | [L64 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L64) \[progress\] · Durgin, Skell, That's, obligations, completed, progress, careful, current · request, warning · variable • [L64 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L64) progress |
| event\_say · 60>65 | e.message:findi("hail") → events\_completed == 2 | [L66 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L66) \[progress\] · Durgin, Skell, Halfway, obligations, completed, approval, progress, current · request · variable • [L66 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L66) progress |
| event\_say · 60>67 | e.message:findi("hail") → events\_completed == 3 | [L68 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L68) \[progress\] · Durgin, Skell, You're, obligation, progress, current, quite, care · variable • [L68 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L68) progress |
| event\_say · 60>69>71 | e.message:findi("hail") → events\_completed == 4 and not laskuth\_spawned → dz.valid | [L73 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L73) Durgin, Skell, Fantastic, Menagerie, You've, Morden, abominations, accomplished, brotherhood, handsomely, imaginable · gratitude, greeting, question • spawn2 #Laskuth\_the\_Colossus · 237797, 0, 0, 216, 397, -9.75, 256 • spawn2 a\_sleet\_flurry · 237740, 0, 0, 162, 560, -42, 169 • spawn2 a\_sleet\_flurry · 237740, 0, 0, 207, 604, -101, 162 • spawn2 a\_sleet\_flurry · 237740, 0, 0, 248, 614, -101, 313 • spawn2 a\_sleet\_flurry · 237740, 0, 0, 280, 617, -121, 280 • spawn2 a\_sleet\_flurry · 237740, 0, 0, 205, 505, -77, 46 |
| event\_say · 60>82 | e.message:findi("hail") → events\_completed == 4 | [L83 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L83) Durgin, Skell, Miragul's, conscience, destroying, northeast, waterfall, anywhere · standing |
| event\_say · 60>84 | e.message:findi("hail") → events\_completed == 5 | [L85 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L85) Durgin, Skell, Wayfarer's, You've, Norrath, adventurers, brotherhood, dangerous, menagerie, multitude |
| event\_say · 87 | e.message:findi("monstrositie") | [L88 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L88) \[bone golem  /  skeletons  /  maw  /  sludge\] · Durgin, Skell, During, Though, Menagerie, reconstructed, colorations, different, direction, retreated · conflict · variable • [L88 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L88) golem, bone • [L88 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L88) skeletons • [L88 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L88) See source • [L88 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L88) sludge |
| event\_say · 89 | e.message:findi("skeletons") | [L90 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L90) Durgin, Skell, Yet, permanently, perversions, regenerate, different, separated · hunt, directions |
| event\_say · 91 | e.message:findi("bone(.\*)golem") | [L92 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L92) Durgin, Skell, Miragul, splintering, appearance, firsthand, lumbering, decrepit · conflict |
| event\_say · 93 | e.message:findi("maw") | [L94 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L94) Durgin, Skell, Sharalla, adventurers, remembering, continuing, betrothed, horrible · question |
| event\_say · 95 | e.message:findi("sludge") | [L96 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L96) Durgin, Skell, Even, slaughtered, fearsome, opponent, chamber, members · directions, standing |
| event\_say · 97>98 | e.message:findi("progress") → events\_completed == 0 | [L99 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L99) Durgin, Skell, You've, Miragul's, abominations, accomplished, quizzically, progress, standing · question |
| event\_say · 97>100 | e.message:findi("progress") → otherwise | [L101 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L101) Durgin, Skell, Progress, says · question |
| event\_say · 97>100>102 | e.message:findi("progress") → otherwise → skeletons\_complete | [L103 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L103) chromatic, ingenuity, permanent, skeletons, ceases |
| event\_say · 97>100>105 | e.message:findi("progress") → otherwise → bone\_golem\_complete | [L106 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L106) Miragul's, successfully, splintering, handled, armor, golem |
| event\_say · 97>100>108 | e.message:findi("progress") → otherwise → sludge\_complete | [L109 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L109) Quite, destroyed, splitting, annoying, sludge, isn't · question |
| event\_say · 97>100>111 | e.message:findi("progress") → otherwise → sharalla\_complete | [L112 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L112) Sharalla, protected, possibly, animals, express, fended · gratitude |
| event\_say · 97>100>114 | e.message:findi("progress") → otherwise → sharalla\_failed | [L115 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L115) Sharalla, disconcerting, beloved, failure, protect, wasn't |
| event\_say · 97>100>117 | e.message:findi("progress") → otherwise → laskuth\_complete | [L118 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L118) Fantastic, unmistakable, commendable, behemoth, crashing, effort |
| event\_say · 121>123 | e.message:findi("lirprin sent me") and laskuth\_complete → qglobals\["Fatestealer"\] == "3" | [L124 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L124) There's, Lirprin, Sharalla, Brotherhood, unfortunately, overbearing, undoubtedly, eventually, insecurity · standing · variable • [L126 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Durgin_Skell.lua#L126) Durgin's, confirmed, innocence • set\_global "rogue\_epic\_durgin", "1", 5, "F" |
| event\_say · 121>123>128 | e.message:findi("lirprin sent me") and laskuth\_complete → qglobals\["Fatestealer"\] == "3" → qglobals\["rogue\_chest\_mira"\] == nil | set\_global "rogue\_chest\_mira", "1", 5, "F" • spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03833

**Laskuth the Colossus** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/%2523Laskuth_the_Colossus.lua)

NPC candidates 237797

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "check\_banish", 5000 |
| event\_combat · 6 | otherwise | stop\_timer "check\_banish" |
| event\_death\_complete · - | — | signal Durgin\_Skell · 237743, 6 |

## I03835

**Marrow the Broken** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Marrow_the_Broken.lua)

NPC candidates 237760

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event next\_hp\_event |
| event\_death\_complete · - | — | signal Durgin\_Skell · 237743, 3 |
| event\_hp · 13 | e.hp\_event == next\_hp\_event | [L14 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/Marrow_the_Broken.lua#L14) Fragments, Within, reassemble, scattered, ossified, splinter, moments • spawn2 #a\_splinterbone\_skeleton · 237792, 0, 0, x, y, NPC.Z, 511 |
| event\_hp · 13>18 | e.hp\_event == next\_hp\_event → next\_hp\_event \> 20 | set\_next\_hp\_event next\_hp\_event |

## I03836

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mirb/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "goblins" |
| file · - | — | load\_encounter "raiders" |
| file · - | — | load\_encounter "sludge" |
| file · - | — | load\_encounter "skeletons" |
| file · - | — | load\_encounter "sharalla" |

