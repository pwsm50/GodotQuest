# guildlobby · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Corpse Harvester](#i02630) · [A Disciple of Luclin](#i02631) · [A Priest of Luclin](#i02632) · [A Priestess of Luclin](#i02633) · [A Shrewd Banker](#i02634) · [Guardian Velldro](#i02635) · [High Priest of Luclin](#i02636) · [High Priestess of Luclin](#i02637) · [Magus Alaria](#i02638) · [player](#i02640) · [Tavid Dennant](#i02639)

## I02630

**A Corpse Harvester** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Corpse_Harvester.lua)

Empty file. No dialogue inferred.

## I02631

**A Disciple of Luclin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Disciple_of_Luclin.lua)

Empty file. No dialogue inferred.

## I02632

**A Priest of Luclin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua)

NPC candidates 344028, 344032, 344003, 344002, 344004, 344020

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L3) soulstones, continues, approach, continue, disciple · request, directions |
| event\_trade · - | — | [L9 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L9) Luclin, appropriate, disciple, powerful, remnants, former |
| event\_trade · 12 | ? #76013 |  |
| event\_trade · 12>13 | ? #76013 → player\_level \< 21 | summon\_corpse summon\_corpse e |
| event\_trade · 12>15 | ? #76013 → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L16) variable • SummonItem ? #76013 |
| event\_trade · 19 | ? #76014 |  |
| event\_trade · 19>20 | ? #76014 → player\_level \< 31 | summon\_corpse summon\_corpse e |
| event\_trade · 19>22 | ? #76014 → otherwise | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L23) variable • SummonItem ? #76014 |
| event\_trade · 26 | ? #76015 |  |
| event\_trade · 26>27 | ? #76015 → player\_level \< 41 | summon\_corpse summon\_corpse e |
| event\_trade · 26>29 | ? #76015 → otherwise | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L30) variable • SummonItem ? #76015 |
| event\_trade · 33 | ? #76016 |  |
| event\_trade · 33>34 | ? #76016 → player\_level \< 51 | summon\_corpse summon\_corpse e |
| event\_trade · 33>36 | ? #76016 → otherwise | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L37) variable • SummonItem ? #76016 |
| event\_trade · 40 | ? #76017 |  |
| event\_trade · 40>41 | ? #76017 → player\_level \< 56 | summon\_corpse summon\_corpse e |
| event\_trade · 40>43 | ? #76017 → otherwise | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L44) variable • SummonItem ? #76017 |
| event\_trade · 47 | ? #76018 |  |
| event\_trade · 47>48 | ? #76018 → player\_level \< 71 | summon\_corpse summon\_corpse e |
| event\_trade · 47>50 | ? #76018 → otherwise | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L51) variable • SummonItem ? #76018 |
| event\_trade · 54 | ? #76019 |  |
| event\_trade · 54>55 | ? #76019 → player\_level \< 76 | summon\_corpse summon\_corpse e |
| event\_trade · 54>57 | ? #76019 → otherwise | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L58) variable • SummonItem ? #76019 |
| event\_trade · 61 | ? #76048 |  |
| event\_trade · 61>62 | ? #76048 → player\_level \< 81 | summon\_corpse summon\_corpse e |
| event\_trade · 61>64 | ? #76048 → otherwise | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L65) variable • SummonItem ? #76048 |
| event\_trade · 68 | ? #76065 |  |
| event\_trade · 68>69 | ? #76065 → player\_level \< 86 | summon\_corpse summon\_corpse e |
| event\_trade · 68>71 | ? #76065 → otherwise | [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L72) variable • SummonItem ? #76065 |
| event\_trade · 75 | ? #76274 |  |
| event\_trade · 75>76 | ? #76274 → player\_level \< 91 | summon\_corpse summon\_corpse e |
| event\_trade · 75>78 | ? #76274 → otherwise | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L79) variable • SummonItem ? #76274 |
| event\_trade · 82 | ? #76274 |  |
| event\_trade · 82>83 | ? #76274 → player\_level \< 96 | summon\_corpse summon\_corpse e |
| event\_trade · 82>85 | ? #76274 → otherwise | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L86) variable • SummonItem ? #76274 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| summon\_corpse · - | — | [L102 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priest_of_Luclin.lua#L102) Shadows, intensity, soulstone, coalesce, familiar, priest's |

## I02633

**A Priestess of Luclin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua)

NPC candidates 344024, 344001

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L3) soulstones, continues, approach, continue, disciple · request, directions |
| event\_trade · - | — | [L9 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L9) Luclin, appropriate, disciple, powerful, remnants, former |
| event\_trade · 12 | ? #76013 |  |
| event\_trade · 12>13 | ? #76013 → player\_level \< 21 | summon\_corpse summon\_corpse e |
| event\_trade · 12>15 | ? #76013 → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L16) variable • SummonItem ? #76013 |
| event\_trade · 19 | ? #76014 |  |
| event\_trade · 19>20 | ? #76014 → player\_level \< 31 | summon\_corpse summon\_corpse e |
| event\_trade · 19>22 | ? #76014 → otherwise | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L23) variable • SummonItem ? #76014 |
| event\_trade · 26 | ? #76015 |  |
| event\_trade · 26>27 | ? #76015 → player\_level \< 41 | summon\_corpse summon\_corpse e |
| event\_trade · 26>29 | ? #76015 → otherwise | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L30) variable • SummonItem ? #76015 |
| event\_trade · 33 | ? #76016 |  |
| event\_trade · 33>34 | ? #76016 → player\_level \< 51 | summon\_corpse summon\_corpse e |
| event\_trade · 33>36 | ? #76016 → otherwise | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L37) variable • SummonItem ? #76016 |
| event\_trade · 40 | ? #76017 |  |
| event\_trade · 40>41 | ? #76017 → player\_level \< 56 | summon\_corpse summon\_corpse e |
| event\_trade · 40>43 | ? #76017 → otherwise | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L44) variable • SummonItem ? #76017 |
| event\_trade · 47 | ? #76018 |  |
| event\_trade · 47>48 | ? #76018 → player\_level \< 71 | summon\_corpse summon\_corpse e |
| event\_trade · 47>50 | ? #76018 → otherwise | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L51) variable • SummonItem ? #76018 |
| event\_trade · 54 | ? #76019 |  |
| event\_trade · 54>55 | ? #76019 → player\_level \< 76 | summon\_corpse summon\_corpse e |
| event\_trade · 54>57 | ? #76019 → otherwise | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L58) variable • SummonItem ? #76019 |
| event\_trade · 61 | ? #76048 |  |
| event\_trade · 61>62 | ? #76048 → player\_level \< 81 | summon\_corpse summon\_corpse e |
| event\_trade · 61>64 | ? #76048 → otherwise | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L65) variable • SummonItem ? #76048 |
| event\_trade · 68 | ? #76065 |  |
| event\_trade · 68>69 | ? #76065 → player\_level \< 86 | summon\_corpse summon\_corpse e |
| event\_trade · 68>71 | ? #76065 → otherwise | [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L72) variable • SummonItem ? #76065 |
| event\_trade · 75 | ? #76274 |  |
| event\_trade · 75>76 | ? #76274 → player\_level \< 91 | summon\_corpse summon\_corpse e |
| event\_trade · 75>78 | ? #76274 → otherwise | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L79) variable • SummonItem ? #76274 |
| event\_trade · 82 | ? #76274 |  |
| event\_trade · 82>83 | ? #76274 → player\_level \< 96 | summon\_corpse summon\_corpse e |
| event\_trade · 82>85 | ? #76274 → otherwise | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L86) variable • SummonItem ? #76274 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| summon\_corpse · - | — | [L102 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Priestess_of_Luclin.lua#L102) Shadows, intensity, soulstone, coalesce, familiar, priest's |

## I02634

**A Shrewd Banker** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/A_Shrewd_Banker.lua)

Empty file. No dialogue inferred.

## I02635

**Guardian Velldro** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Guardian_Velldro.lua)

Empty file. No dialogue inferred.

## I02636

**High Priest of Luclin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/High_Priest_of_Luclin.lua)

Empty file. No dialogue inferred.

## I02637

**High Priestess of Luclin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/High_Priestess_of_Luclin.lua)

Empty file. No dialogue inferred.

## I02638

**Magus Alaria** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Magus_Alaria.lua)

NPC candidates 344013, 344021

**Inputs** · hail / butcherblock / commonlands / everfrost / nedaria / north ro / south ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 75, xloc + 75, yloc - 75, yloc + 75 |
| event\_enter · - | — | Signal 1 |
| event\_exit · - | — | Signal 1 |
| event\_say · 20>21 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("hail") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Magus_Alaria.lua#L22) \[Butcherblock Butcherblock  /  Commonlands Commonlands  /  Everfrost Everfrost  /  North Ro North Ro  /  South Ro South Ro  /  Nedaria's Landing Nedaria's Landing\] · Wayfarers, Brotherhood, Wayfarer, Butcherblock, Commonlands, Everfrost, North, South, Nedaria's, Landing, themselves, regarding, mistakes, guessed · directions, greeting · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Magus_Alaria.lua#L22) Butcherblock • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Magus_Alaria.lua#L22) Commonlands • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Magus_Alaria.lua#L22) Everfrost • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Magus_Alaria.lua#L22) North · directions • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Magus_Alaria.lua#L22) South · directions • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Magus_Alaria.lua#L22) Nedaria's, Landing |
| event\_say · 20>23 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("butcherblock") | MovePC 68, -2489, -1107, -.9, 136 |
| event\_say · 20>26 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("commonlands") | MovePC 22, -144, -1543, 2.5, 254 |
| event\_say · 20>29 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("everfrost") | MovePC 30, -5043, 1863, -61.4, 254 |
| event\_say · 20>32 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("nedaria") | MovePC 182, 1463, 1053, 82.86, 136 |
| event\_say · 20>35 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("north ro") | MovePC 34, 914, 2673, -26.09, 456 |
| event\_say · 20>38 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("south ro") | MovePC 35, 1053, -1461, -25.9, 456 |
| event\_say · 42>43 | otherwise → e.message:findi("hail") | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Magus_Alaria.lua#L44) \[Nedaria's Landing\] · Farstone, Wayfarer, Nedaria's, Landing, possibility, studying, excuse, inside, stored · variable • [L44 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Magus_Alaria.lua#L44) Nedaria's, Landing |
| event\_say · 42>45 | otherwise → e.message:findi("nedaria") | MovePC 182, 1463, 1053, 82.86, 136 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02640

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/player.lua)

Empty file. No dialogue inferred.

## I02639

**Tavid Dennant** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guildlobby/Tavid_Dennant.lua)

Empty file. No dialogue inferred.

