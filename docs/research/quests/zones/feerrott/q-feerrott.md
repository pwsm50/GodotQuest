# The Feerrott · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Annaelia Wylassi](#q01113) · [Aqaar Aluram](#q01114) · [Drizda Tunesinger](#q01115) · [Eleann Morkul](#q01116) · [Innkeep Gub](#q01117) · [Innkeep Morpa](#q01118) · [Klob Pulp](#q01119) · [Lorisyn Oakwynd](#q01120) · [Oknoggin Stonesmacker](#q01121) · [Roror](#q01122) · [Scout Ahlikal](#q01111) · [Scout Ahlikal](#q01123) · [Spanner Scrapsnatcher](#q01124) · [The Spirit of Decay](#q01112) · [Yekan the Weaver](#q01125)

## Q01113

**Annaelia Wylassi** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Annaelia_Wylassi.lua)

NPC candidates 47154

**Inputs** · hail / interested

Source text matches [T00930](../../zones/feerrott/t-feerrott.md#t00930). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01114

**Aqaar Aluram** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Aqaar_Aluram.lua)

NPC candidates 47132

**Inputs** · hail / passing through / temple / expedition / first night / visions / ooze / others / phobonomicon

Source text matches [T00931](../../zones/feerrott/t-feerrott.md#t00931). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01115

**Drizda Tunesinger** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Drizda_Tunesinger.lua)

NPC candidates 47152

**Inputs** · hail / mail \| deliver \| freeport / interested / deliver \| freeport

Source text matches [T00932](../../zones/feerrott/t-feerrott.md#t00932). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01116

**Eleann Morkul** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Eleann_Morkul.lua)

NPC candidates 47131

**Inputs** · hail / adventurer / to the temple / rumors / magic / connoisseur / what temple

Source text matches [T00933](../../zones/feerrott/t-feerrott.md#t00933). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01117

**Innkeep Gub** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Innkeep_Gub.lua)

NPC candidates 47144

**Inputs** · hail

Source text matches [T00934](../../zones/feerrott/t-feerrott.md#t00934). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01118

**Innkeep Morpa** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Innkeep_Morpa.lua)

NPC candidates 47145

**Inputs** · hail

Source text matches [T00935](../../zones/feerrott/t-feerrott.md#t00935). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01119

**Klob Pulp** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Klob_Pulp.lua)

NPC candidates 47348

**Inputs** · hail

Source text matches [T00936](../../zones/feerrott/t-feerrott.md#t00936). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01120

**Lorisyn Oakwynd** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua)

**Inputs** · hail / beast / report / poison / escape / planar disturbance / bloodsabers / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ww", 3600000 |
| event\_timer · - | — | unique\_spawn 47353, 0, 0, -1553, 1199, -24.2, 174 |
| event\_timer · - | — | [L7 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua#L7) everything, distance, eerily, silent, heard |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua#L12) \[beasts / planar disturbance\] · Beware, flame-orange, lycanthropes, disturbance, quantities, increased · warning |
| event\_say · 13 | e.message:findi("beast") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua#L14) \[reports\] · anything, werewolf, reports, almost, attack · conflict |
| event\_say · 15 | e.message:findi("report") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua#L16) \[poison\] · Fangbreakers, werewolves, contains, renowned, severely, werewolf |
| event\_say · 17 | e.message:findi("poison") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua#L18) \[escaped\] · Because, poison-tipped, fearsome, escaped, tracked, afraid · hunt |
| event\_say · 19 | e.message:findi("escape") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua#L20) \[reward\] · concoction, lumbering, approach, consider, already · request, gratitude, conflict |
| event\_say · 21 | e.message:findi("planar disturbance") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua#L22) \[Bloodsabers\] · Bloodsabers, Qeynos, Rumor, Strong, investigating, extraplanar, activities, werewolves, creatures · gratitude, conflict |
| event\_say · 23 | e.message:findi("bloodsabers") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua#L24) Normally, However, God, Disease, Magic, Druzzil, necromancers, erratically, worshippers, worshipping, strangely |
| event\_say · 25 | e.message:findi("reward") and player:GetFactionValue(NPC) \>= 1900 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua#L26) Praise, Tunare, Plaguebringer, Paladin, Marnek, Something, Planar, excursion, strangely, suffering, chanting, directly • SummonCursorItem Ghostly Bridle #31492 |
| event\_say · 28 | e.message:findi("reward") and player:GetFactionValue(NPC) \< 1900 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua#L29) While, contribute, consider, research, efforts, someone |
| event\_trade · 36 | ? #2662 | [L37 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Lorisyn_Oakwynd.lua#L37) lycanthropes, creatures, effective, against, applies · gratitude, conflict • QuestReward Darkwood Staff #6048 · XP 5000 · coin 0c 0s 0g 0p • Faction The Oakwynd Twins #20000 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01121

**Oknoggin Stonesmacker** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Oknoggin_Stonesmacker.lua)

NPC candidates 47126

**Inputs** · hail

Source text matches [T00937](../../zones/feerrott/t-feerrott.md#t00937). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01122

**Roror** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Roror.lua)

NPC candidates 47183

**Inputs** · hail / know fear / know no fear / hay

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>3 | e.joined → math.random(2) == 1 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Roror.lua#L4) better, alive, dead, left · variable |
| event\_combat · 2>5 | e.joined → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Roror.lua#L6) Cazic, Thule, cazic-thule, ssssshall, horror |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Roror.lua#L13) \[know fear\] · Greeetingsssssssssss, Feerrott, sssssuch, asssss, brings, heart, fear · question |
| event\_say · 14 | e.message:findi("know fear") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Roror.lua#L15) Yesssss, Roror, High, Priessst, Cazic, Thule, Norrath, cazic-thule, sssssspread, acrossssss, ssssshall, tassssste |
| event\_say · 16 | e.message:findi("know no fear") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Roror.lua#L17) Roror, High, Prissst, Cazic, Thule, cazic-thule, sssssshall, sssshall, teach • attack player.Name |
| event\_say · 19 | e.message:findi("hay") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Roror.lua#L20) Lord, Fear, 66, Cazic, Thule, blesssssssing, cazic-thule, offering, sssseek, pieces · request, trade, question |
| event\_trade · - | — | [L26 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Roror.lua#L26) Yesss, Cazic, Thule, 66, cazic-thule, demandsssss, piecessss, offering, remember · trade |
| event\_trade · 28 | Sack of Hay #13990 + gold 66 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Roror.lua#L29) Whatsssss, Heh, Karana, Fear, Use, Lord, blessssssssing, manifesssssst, cazic-thule, harvesssst, horror'sss · request, conflict, question • QuestReward Sack of Cursed Hay #14320 · XP 300 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01111

**Scout Ahlikal** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/%23Scout_Ahlikal.lua)

NPC candidates 47197

Source text matches [T00928](../../zones/feerrott/t-feerrott.md#t00928). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01123

**Scout Ahlikal** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Scout_Ahlikal.lua)

NPC candidates 47197

**Inputs** · hail

Source text matches [T00939](../../zones/feerrott/t-feerrott.md#t00939). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01124

**Spanner Scrapsnatcher** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Spanner_Scrapsnatcher.lua)

NPC candidates 47130

**Inputs** · hail / fame and fortune / stories / black monster mucous

Source text matches [T00940](../../zones/feerrott/t-feerrott.md#t00940). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01112

**The Spirit of Decay** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/%23The_Spirit_of_Decay.lua)

NPC candidates 47205

Source text matches [T00929](../../zones/feerrott/t-feerrott.md#t00929). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01125

**Yekan the Weaver** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/feerrott/Yekan_the_Weaver.lua)

NPC candidates 47005

Source text matches [T00941](../../zones/feerrott/t-feerrott.md#t00941). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

