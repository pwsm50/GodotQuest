# The Crypt of Dalnir · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a coerced channeler](#i01089) · [a spectral crusader](#i01090) · [a tormented tradesman](#i01091) · [an Iksar prisoner](#i01092) · [Haggle Baron Dalnir](#i01088)

## I01089

**a coerced channeler** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/a_coerced_channeler.lua)

NPC candidates 104001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L6 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/a_coerced_channeler.lua#L6) Xinth, river |
| event\_trade · 12 | Potion of Swirling Liquid #12752 | [L14 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/a_coerced_channeler.lua#L14) heights, smashed, pines, reach · directions • QuestReward Iksar Skull #12750 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01090

**a spectral crusader** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/a_spectral_crusader.lua)

NPC candidates 104074

**Inputs** · greenmist / golin / visceral dagger / grand forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("greenmist") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/a_spectral_crusader.lua#L6) Mighty, crusader, covered, wielded, blade, land |
| event\_say · 7 | e.message:findi("golin") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/a_spectral_crusader.lua#L8) Stuck, chopping, between, motion, swipes, toward |
| event\_say · 9 | e.message:findi("visceral dagger") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/a_spectral_crusader.lua#L10) \[grand forge\] · Shattered, Three, become, hammer, master, spirit, within |
| event\_say · 11 | e.message:findi("grand forge") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/a_spectral_crusader.lua#L12) Beyond, ground, points, unlike, doors, forge |

## I01091

**a tormented tradesman** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/a_tormented_tradesman.lua)

NPC candidates 104062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| spawn\_haggle\_baron · - | — | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/a_tormented_tradesman.lua#L6) Ethereal, Haggle, Baron, Dalnir, immediately, transform, slightly, together, appears · conflict |
| spawn\_haggle\_baron · 7 | return\_cracked\_mirror | SummonItem Cracked Mirror of Self-Loathing #3896 |
| spawn\_haggle\_baron · - | — | spawn2 Haggle\_Baron\_Dalnir · 104075, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| spawn\_haggle\_baron · - | — | depop\_with\_timer |
| event\_trade · 17 | Mirror of Self-loathing #3889 | spawn\_haggle\_baron spawn\_haggle\_baron e, true |
| event\_trade · 19 | Cracked Mirror of Self-Loathing #3896 | spawn\_haggle\_baron spawn\_haggle\_baron e, false |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01092

**an Iksar prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/an_Iksar_prisoner.lua)

NPC candidates 104053

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/an_Iksar_prisoner.lua#L7) \[help\] · Cabilis, Iksar, brother, implore, chains, coerce, endure |
| event\_say · 8 | e.message:findi("help") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/an_Iksar_prisoner.lua#L9) Cabilis, brainwashed, mechanical, anything, rewarded, devices · request |
| event\_trade · 17 | fac \<= 5 and Serrated Wire #14812 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/an_Iksar_prisoner.lua#L18) Iksar, Show, Arch, Duke, Cabilis, prisoner, shackles, quickly, escape, reward · gratitude • SummonItem Greenmist Icon #14814 • AddEXP 1000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01088

**Haggle Baron Dalnir** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/Haggle_Baron_Dalnir.lua)

NPC candidates 104075

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/Haggle_Baron_Dalnir.lua#L7) Scaled, Mystic, Master, Rile's, Khukri, Arrrgh, Shattered, Blade, Use, parchment, weakening, darkness, remember, already · request, directions |
| event\_trade · 13 | Quill #13051 + Piece of Parchment #13063 + Rile's Shattered Blade #3888 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dalnir/Haggle_Baron_Dalnir.lua#L14) Haggle, Baron, Smiling, apparition, legendary, parchment, diagrams, memories · standing • SummonItem Greenmist Design Pattern #3890 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

