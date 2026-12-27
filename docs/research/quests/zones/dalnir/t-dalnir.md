# The Crypt of Dalnir · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a coerced channeler](#t00589) · [a coerced smith](#t00590) · [a spectral crusader](#t00591) · [a tormented tradesman](#t00592) · [an Iksar prisoner](#t00593) · [Haggle Baron Dalnir](#t00587) · [The undead entity](#t00588)

## T00589

**a coerced channeler** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_coerced_channeler.lua)

NPC candidates 104001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L3 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_coerced_channeler.lua#L3) Xinth, river |
| event\_trade · 9 | A Potion of Swirling Liquid #12752 | [L11 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_coerced_channeler.lua#L11) heights, smashed, pines, reach · directions • QuestReward An Iksar Skull #12750 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00590

**a coerced smith** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_coerced_smith.lua)

NPC candidates 104011

**Inputs** · hail / hammer / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_coerced_smith.lua#L3) beating, broken, severe, spirit, looks |
| event\_say · 4 | e.message:findi("hammer") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_coerced_smith.lua#L5) became, blinks, friend, hammer, times · standing |
| event\_say · 6 | e.message:findi("forge") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_coerced_smith.lua#L7) Master, Kly, Dalnir, blankly, beings, hammer, mumble, stares |

## T00591

**a spectral crusader** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_spectral_crusader.lua)

NPC candidates 104009

**Inputs** · greenmist / golin / visceral dagger / grand forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("greenmist") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_spectral_crusader.lua#L3) Mighty, crusader, covered, wielded, blade, land |
| event\_say · 4 | e.message:findi("golin") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_spectral_crusader.lua#L5) Stuck, chopping, between, motion, swipes, toward |
| event\_say · 6 | e.message:findi("visceral dagger") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_spectral_crusader.lua#L7) \[grand forge\] · Shattered, Three, become, hammer, master, spirit, within |
| event\_say · 8 | e.message:findi("grand forge") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_spectral_crusader.lua#L9) Beyond, ground, points, unlike, doors, forge |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00592

**a tormented tradesman** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_tormented_tradesman.lua)

NPC candidates 104062

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_tormented_tradesman.lua#L4) End, suffering, beyond, place, done, pain · question |
| event\_trade · 10 | Mirror of Self-loathing #3889 | signal The\_undead\_entity · 104072, 1 • QuestReward Cracked Mirror of Self-Loathing #3896 · XP 0 · coin 0c 0s 0g 0p • spawn2 Haggle\_Baron\_Dalnir · 104075, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · 16 | Cracked Mirror of Self-Loathing #3896 | signal The\_undead\_entity · 104072, 1 • spawn2 Haggle\_Baron\_Dalnir · 104075, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00593

**an Iksar prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/an_Iksar_prisoner.lua)

NPC candidates 104053

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/an_Iksar_prisoner.lua#L3) \[help\] · Iksar, Cabilis, recognizes, notoriety, scrambles, brother, implore |
| event\_say · 4 | e.message:findi("help") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/an_Iksar_prisoner.lua#L5) Cabilis, brainwashed, mechanical, anything, rewarded, devices · request |
| event\_trade · 12 | Serrated Wire #14812 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/an_Iksar_prisoner.lua#L13) Show, Arch, Duke, Cabilis, shackles, quickly, escape, reward, rusted · gratitude • QuestReward Greenmist Icon #14814 · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00587

**Haggle Baron Dalnir** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/Haggle_Baron_Dalnir.lua)

NPC candidates 104075

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/Haggle_Baron_Dalnir.lua#L5) Scaled, Mystic, Master, Rile's, Khukri, Arrrgh, Shattered, Blade, Use, parchment, weakening, darkness, remember, already · request, directions |
| event\_trade · 11 | A Quill #13051 + A Piece of Parchment #13063 + Rile's Shattered Blade #3888 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/Haggle_Baron_Dalnir.lua#L12) Haggle, Baron, Smiling, apparition, legendary, parchment, diagrams, memories · standing • QuestReward Greenmist Design Pattern #3890 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00588

**The undead entity** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/The_undead_entity.lua)

NPC candidates 104072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/The_undead_entity.lua#L3) Ethereal, Haggle, Baron, Dalnir, immediately, transform, slightly, together, appears · conflict |

