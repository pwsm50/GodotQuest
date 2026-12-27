# steamfontmts · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a decomposing body](#i06960) · [a female rat](#i06961) · [Biddliss Sperandu](#i06936) · [Bigilam Wantilans](#i06940) · [Brona Frugrin](#i06941) · [Brynn Tinkerton](#i06942) · [Crusader Swiftmoon](#i06943) · [diseased female rat](#i06962) · [Findleznax Grimblewimbus](#i06937) · [Fodin Frugrin](#i06944) · [Forpar Fizfla](#i06945) · [Genda Minyte](#i06946) · [Godbin Strumharp](#i06947) · [Greeble Blacktoe](#i06948) · [Inactive Clockwork](#i06949) · [Metallurgist Mirakzin](#i06950) · [Minotaur Hero](#i06951) · [Minotaur Lord](#i06952) · [Nilit Druzlit](#i06953) · [Phiz Frugrin](#i06954) · [player](#i06963) · [Renux Herkanor](#i06938) · [Renux Herkanor](#i06955) · [Smith Numden](#i06939) · [Tindo Frugrin](#i06956) · [Watchman Grep](#i06957) · [Yama Twerik](#i06958) · [Yendar Starpyre](#i06959)

## I06960

**a decomposing body** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/a_decomposing_body.lua)

NPC candidates 448203

**Inputs** · hail / yes \| highpass hold

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/a_decomposing_body.lua#L3) accordian, continue, possibly, shudders, causing · directions, question |
| event\_say · 4 | e.message:findi("yes") or e.message:findi("highpass hold") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/a_decomposing_body.lua#L5) Hur, excellent, remaining, rejoices, another, dancing · warning, question • spawn2 #Renux\_Herkanor · 448200, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |

## I06961

**a female rat** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/a_female_rat.lua)

Empty file. No dialogue inferred.

## I06936

**Biddliss Sperandu** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Biddliss_Sperandu.lua)

Empty file. No dialogue inferred.

## I06940

**Bigilam Wantilans** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Bigilam_Wantilans.lua)

NPC candidates 448118

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Bigilam_Wantilans.lua#L6) Something, Anizok, Maximizing, Device, interesting, captured, happened, recharge, scouting · request, directions, greeting, question · variable |
| event\_trade · 15 | qglobals\["paladin\_epic"\] == "9" and Mana Battery - Class Six #9181 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Bigilam_Wantilans.lua#L16) Bye, battery, found, heart, mana • SummonItem ? #69979 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06941

**Brona Frugrin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Brona_Frugrin.lua)

Empty file. No dialogue inferred.

## I06942

**Brynn Tinkerton** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Brynn_Tinkerton.lua)

Empty file. No dialogue inferred.

## I06943

**Crusader Swiftmoon** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Crusader_Swiftmoon.lua)

Empty file. No dialogue inferred.

## I06962

**diseased female rat** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/diseased_female_rat.lua)

Empty file. No dialogue inferred.

## I06937

**Findleznax Grimblewimbus** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Findleznax_Grimblewimbus.lua)

NPC candidates 448045

**Inputs** · hail / line of work / help / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Findleznax_Grimblewimbus.lua#L4) \[line of work  /  help\] · Phew, Say, Findleznax, Something's, Whaddya, swizzle-swaggled, unsuccessfully, authorities, understand, wonderful · directions, warning, question · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Findleznax_Grimblewimbus.lua#L4) line, work • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Findleznax_Grimblewimbus.lua#L4) See source |
| event\_say · 5 | e.message:findi("line of work") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Findleznax_Grimblewimbus.lua#L6) Self-employed, Wayfarer, Mistmoore, connotations, gravedigger', particularly, appreciated, associated · standing, question |
| event\_say · 8 | e.message:findi("help") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Findleznax_Grimblewimbus.lua#L9) digging, thrusts, begins, shovel, earth |
| event\_say · 8>10 | e.message:findi("help") → qglobals\["Fatestealer\_forge"\] == "1" | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Findleznax_Grimblewimbus.lua#L11) Bertoxxulous, Defend, decomposing, shudders, yourself, surface, breaks • spawn2 a\_decomposing\_body · 448203, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_say · 8>13 | e.message:findi("help") → otherwise | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Findleznax_Grimblewimbus.lua#L14) Hmph, There's, Sorry, troubled, digging, nothing, stops, down |
| event\_say · 16 | e.message:findi("favor") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Findleznax_Grimblewimbus.lua#L17) Let's, Stanos, repaying, straight, suggest, change, matter |

## I06944

**Fodin Frugrin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Fodin_Frugrin.lua)

Empty file. No dialogue inferred.

## I06945

**Forpar Fizfla** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Forpar_Fizfla.lua)

NPC candidates 448019

**Inputs** · hail / mystical instrument / components / next pieces / one more to go \| one more piece to go

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Forpar_Fizfla.lua#L10) germs, pesky · variable |
| event\_say · 11 | e.message:findi("mystical instrument") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Forpar_Fizfla.lua#L12) instruments, components, instrument, building, mystical · request, directions |
| event\_say · 13 | e.message:findi("components") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Forpar_Fizfla.lua#L14) lycanthrope, instrument, petrified, amalgyms, backbone · request • SummonItem Forpar's Note to Himself #20380 |
| event\_say · 16 | e.message:findi("next pieces") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Forpar_Fizfla.lua#L17) unbreakable, instrument, possible, together, special · request |
| event\_say · 18 | e.message:findi("one more to go") or e.message:findi("one more piece to go") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Forpar_Fizfla.lua#L19) Kunark, missing, somehow, strings, dragon, finish · request |
| event\_trade · 25 | Note to Forpar Fizfla #20378 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Forpar_Fizfla.lua#L26) Vedico, instrument, mystical, another, hope · question • SummonItem Forpar's Note to Himself #20380 |
| event\_trade · 28 | Forpar's Note to Himself #20380 + Kedge Backbone #20524 + Petrified Werewolf Skull #20525 + Amygdalan Tendril #5520 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Forpar_Fizfla.lua#L29) Wow, someone, didn't, gather, things · request • SummonItem Mystical Lute Head #20535 |
| event\_trade · 31 | White Dragon Scales #11602 + Red Dragon Scales #11622 + Metal Bits #16905 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Forpar_Fizfla.lua#L32) Wooooooo, wonderful, piece, body, done • SummonItem Mystical Lute Body #20536 |
| event\_trade · 34 | Mystical Lute Head #20535 + Mystical Lute Body #20536 + Undead Dragongut Strings #20526 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Forpar_Fizfla.lua#L35) Goodness, creation, greatest, contain, hardly, myself • SummonItem Mystical Lute #20538 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06946

**Genda Minyte** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Genda_Minyte.lua)

Empty file. No dialogue inferred.

## I06947

**Godbin Strumharp** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Godbin_Strumharp.lua)

NPC candidates 448021

**Inputs** · mera / sound capture jars

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>5>6 | player:Class() == "Ranger" → qglobals\["ranger\_epic15\_pre"\] == "9" → e.message:findi("mera") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Godbin_Strumharp.lua#L7) \[sound capture jars\] · Mera, Sure, Bright, She's, properly, capture, excited, howling, design · directions, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Godbin_Strumharp.lua#L7) capture, sound, jars |
| event\_say · 3>5>8 | player:Class() == "Ranger" → qglobals\["ranger\_epic15\_pre"\] == "9" → e.message:findi("sound capture jars") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Godbin_Strumharp.lua#L9) Seeing, Mera, inventory, platinum, properly, capture, details · trade |
| event\_trade · 19 | qglobals\["ranger\_epic15\_pre"\] == "9" and platinum 30 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Godbin_Strumharp.lua#L21) Mera, finding, luck • SummonItem ? #62637 |

## I06948

**Greeble Blacktoe** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Greeble_Blacktoe.lua)

NPC candidates 448123

**Inputs** · hail / fancy axe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | qglobals\["berserk\_epic"\] == "9" → e.message:findi("hail") | [L5 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Greeble_Blacktoe.lua#L5) Gnome, Greeble, What's, berserker, anything, approach, presence, sumthing · question |
| event\_say · 3>6 | qglobals\["berserk\_epic"\] == "9" → e.message:findi("fancy axe") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Greeble_Blacktoe.lua#L7) Lightning, Core, Seek, discordant, scratching, fergetful, looking, energy · request, directions, question |

## I06949

**Inactive Clockwork** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Inactive_Clockwork.lua)

Empty file. No dialogue inferred.

## I06950

**Metallurgist Mirakzin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Metallurgist_Mirakzin.lua)

Empty file. No dialogue inferred.

## I06951

**Minotaur Hero** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Minotaur_Hero.lua)

Empty file. No dialogue inferred.

## I06952

**Minotaur Lord** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Minotaur_Lord.lua)

Empty file. No dialogue inferred.

## I06953

**Nilit Druzlit** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Nilit_Druzlit.lua)

Empty file. No dialogue inferred.

## I06954

**Phiz Frugrin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Phiz_Frugrin.lua)

Empty file. No dialogue inferred.

## I06963

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4 | NPC:Class() == "Rogue" and e.item.ID == 20909 → qglobals\["Fatestealer\_forge"\] == "1" and qglobals\["rogue\_steam\_chest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "rogue\_steam\_chest", "1", 5, "F" |

## I06938

**Renux Herkanor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Renux_Herkanor.lua)

NPC candidates 448200

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell 5727, NPC.Target.ID |

## I06955

**Renux Herkanor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Renux_Herkanor.lua)

Empty file. No dialogue inferred.

## I06939

**Smith Numden** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/%2523Smith_Numden.lua)

Empty file. No dialogue inferred.

## I06956

**Tindo Frugrin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Tindo_Frugrin.lua)

Empty file. No dialogue inferred.

## I06957

**Watchman Grep** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Watchman_Grep.lua)

Empty file. No dialogue inferred.

## I06958

**Yama Twerik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Yama_Twerik.lua)

Empty file. No dialogue inferred.

## I06959

**Yendar Starpyre** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Yendar_Starpyre.lua)

NPC candidates 448035

**Inputs** · hail / translate / key / book of souls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Yendar_Starpyre.lua#L8) isolation, traveler, instead, seeking, chance · greeting |
| event\_say · 9 | e.message:findi("translate") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Yendar_Starpyre.lua#L10) Eder, Teir, Dal, translate, teir'dal, written, likely, happy |
| event\_say · 11 | e.message:findi("key") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Yendar_Starpyre.lua#L12) Plane, Hate, Innoruuk, Book, Souls, minions, called, dwell, tome |
| event\_say · 13 | e.message:findi("book of souls") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Yendar_Starpyre.lua#L14) Book, Souls, Innoruuk, Maestro, Rancor, non-detection, practitioner, experienced, translation, chronicles · request, question |
| event\_trade · 20 | Scribbled Parchment #28053 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Yendar_Starpyre.lua#L21) High, Priesthood, Innoruuk, challenge, language, written, indeed, unlock · request • AddEXP 500 • SummonItem Tattered Parchment #28055 |
| event\_trade · 25 | Tattered Parchment #28055 + Book of Souls #28016 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/steamfontmts/Yendar_Starpyre.lua#L30) Aha, Translated, Best, understand, described, fiendish, involved, recorded · request, standing • spawn2 Renux\_Herkanor · 56172, 0, 0, x - 10, y + 10, z, h • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

