# stillmoona · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Spirit Keeper](#i06964) · [An Ancient Protector](#i06968) · [Goblin Bath Attendant](#i06969) · [script init](#i06970) · [Sung Li](#i06965) · [The Keeper of Strength](#i06966) · [The Keeper of Wisdom](#i06967)

## I06964

**A Spirit Keeper** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523A_Spirit_Keeper.lua)

NPC candidates 338169

**Inputs** · hail / worthy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523A_Spirit_Keeper.lua#L3) \[worthy\] · Trial, Strength, Long, However, inhabitants, destroyed, protected, monument, warriors · standing, question |
| event\_say · 4 | e.message:findi("worthy") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523A_Spirit_Keeper.lua#L5) Rise, Experience, warriors, combat, glory, past • spawn2 An\_Ancient\_Protector · 338167, 0, 0, 144, 689, 43.70, 384 • spawn2 An\_Ancient\_Protector · 338167, 0, 0, 164, 700, 43.70, 384 • spawn2 An\_Ancient\_Protector · 338167, 0, 0, 166, 716, 43.70, 384 • spawn2 An\_Ancient\_Protector · 338167, 0, 0, 153, 732, 43.70, 384 • spawn2 An\_Ancient\_Protector · 338167, 0, 0, 144, 711, 43.70, 384 • depop |

## I06968

**An Ancient Protector** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/An_Ancient_Protector.lua)

NPC candidates 338167

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(338167) | spawn2 a\_stillmoon\_treasure\_chest · 338166, 0, 0, 154, 710, 43.7, 384 |

## I06969

**Goblin Bath Attendant** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/Goblin_Bath_Attendant.lua)

NPC candidates 338084

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/Goblin_Bath_Attendant.lua#L4) Kirin, ingredients, important, blossoms, expected, favorite · request, gratitude, question |
| event\_trade · 10 | ? #55996 + ? #55997 + ? #55998 + ? #55999 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/Goblin_Bath_Attendant.lua#L11) essence, didn't, gonna, late, lily · conflict, question • spawn2 #Akihiro · 338170, 0, 0, 681, 414, 16.05, 510 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06970

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · 2 | version == instance\_version.stillmoon\_temple\_sickness\_of\_the\_spirit | load\_encounter "sickness\_of\_the\_spirit" |
| file · 4 | version == instance\_version.stillmoon\_temple\_trial\_of\_perseverance | load\_encounter "perseverance" |
| file · 6 | version == instance\_version.stillmoon\_temple\_best\_laid\_plans | load\_encounter "best\_laid\_plans" |
| file · 8 | version == instance\_version.stillmoon\_temple\_scales\_of\_justice | load\_encounter "scales\_of\_justice" |
| file · 10 | version == instance\_version.stillmoon\_temple\_animated\_statue\_plans | load\_encounter "animated\_statue\_plans" |
| file · 12 | version == instance\_version.stillmoon\_temple\_tracking\_the\_kirin | load\_encounter "tracking\_the\_kirin" |
| file · 14 | version == instance\_version.stillmoon\_temple\_tea\_for\_thy\_master | load\_encounter "tea\_for\_thy\_master" |
| file · 16 | version == instance\_version.stillmoon\_temple\_guardian\_of\_the\_sands | load\_encounter "guardian\_of\_the\_sands" |

## I06965

**Sung Li** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523Sung_Li.lua)

NPC candidates 338168

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523Sung_Li.lua#L3) \[ready\] · Today, unfathomable, unimaginable, experience, knowledge, battle |
| event\_say · 4 | e.message:findi("ready") | spawn2 An\_Animated\_Statue · 338162, 0, 0, 218, 458, -6.39, 384 • depop |

## I06966

**The Keeper of Strength** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523The_Keeper_of_Strength.lua)

NPC candidates 338163

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523The_Keeper_of_Strength.lua#L4) Trial, Strength, ventured, weakness, heroes', scrolls, return · request, directions |
| event\_trade · 10 | Scroll of the Ox #49007 + Scroll of the Boar #49008 + Scroll of the Dragon #49009 + Scroll of the Tiger #49010 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523The_Keeper_of_Strength.lua#L11) Test, Strength, Spirit, Keeper, Council, Five, proceed, battle, plans, ready, draw · directions • spawn2 #A\_Spirit\_Keeper · 338169, 0, 0, 141, 711, 43.70, 384 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06967

**The Keeper of Wisdom** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523The_Keeper_of_Wisdom.lua)

NPC candidates 338081

**Inputs** · hail / Trial of Wisdom

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523The_Keeper_of_Wisdom.lua#L4) \[Trial of Wisdom\] · Trial, Wisdom, stranger, partake · greeting, question |
| event\_say · 5 | e.message:findi("Trial of Wisdom") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523The_Keeper_of_Wisdom.lua#L6) Trial, Wisdom, perseverance, commence, strength, possess, scrolls · request, directions |
| event\_trade · 12 | Scroll of the Rat #49001 + Scroll of the Rabbit #49002 + Scroll of the Rooster #49003 + Scroll of the Monkey #49004 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/stillmoona/%2523The_Keeper_of_Wisdom.lua#L13) Test, Wisdom, Sung, Tread, downstairs, proceed, succeed, wisely, begin · directions • spawn2 #Sung\_Li · 338168, 0, 0, 218, 458, -6.39, 384 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

