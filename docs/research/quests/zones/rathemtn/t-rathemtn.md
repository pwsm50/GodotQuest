# Rathe Mountains · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a lesser spirit](#t03831) · [Abigail](#t03807) · [Blinde the Cutpurse](#t03808) · [Brother Zephyl](#t03809) · [corrupted hill giant](#t03832) · [Cynthia](#t03810) · [Darfumpel Zirubbel](#t03811) · [David](#t03812) · [Elisabeth](#t03813) · [Glaron the Wicked](#t03814) · [Hasten Bootstrutter](#t03815) · [Innkeep Serge](#t03816) · [Innkeep Troy](#t03817) · [Karam Dragonforge](#t03818) · [Kazzel D-Leryt](#t03819) · [Lianna Ferasa](#t03820) · [Marianna](#t03821) · [Nicholas](#t03822) · [Sentry Joanna](#t03823) · [Sir Edwin Motte](#t03824) · [Solvedi Aldeberan](#t03825) · [Tabien the Goodly](#t03826) · [tainted hill giant](#t03833) · [Thomas](#t03827) · [Tibrinn Ember](#t03828) · [Xenyari Lisariel](#t03829) · [Ytyrs the Reborn](#t03830)

## T03831

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/a_lesser_spirit.lua)

NPC candidates 50306, 68251, 69149, 78211

**Inputs** · hail / yes / threatened my life / what are you \| who are you / know more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_say · 9>10 | player:GetFaction(NPC) \< 6 → e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/a_lesser_spirit.lua#L11) person's, shaman, life · request, question |
| event\_say · 9>12 | player:GetFaction(NPC) \< 6 → e.message:findi("yes") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/a_lesser_spirit.lua#L13) person's, threaten, dislike, profit, death · conflict, question · variable |
| event\_say · 9>14 | player:GetFaction(NPC) \< 6 → e.message:findi("threatened my life") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/a_lesser_spirit.lua#L15) nothingness, another, sadness, become, brings · gratitude, conflict |
| event\_say · 9>16 | player:GetFaction(NPC) \< 6 → e.message:findi("what are you") or e.message:findi("who are you") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/a_lesser_spirit.lua#L17) important, shaman, isn't, wish · question |
| event\_say · 9>18 | player:GetFaction(NPC) \< 6 → e.message:findi("know more") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/a_lesser_spirit.lua#L19) grandfather, wonderful, yourself, spirits, clouds · request, directions · variable • SummonCursorItem Tiny Gem #1665 |
| event\_say · 22 | randomize \> 50 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/a_lesser_spirit.lua#L23) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| event\_say · 24 | otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/a_lesser_spirit.lua#L25) talking, refuse, novel, lump · standing |
| event\_timer · - | — | depop |

## T03807

**Abigail** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Abigail.lua)

NPC candidates 50237

**Inputs** · Hail / breastplate of ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Abigail.lua#L3) \[Breastplate of Ro\] · Breastplate, paladins, holder, secret, within, quite · greeting |
| event\_say · 4>5 | e.message:findi("breastplate of ro") → player:GetFactionValue(NPC) \>= 50 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Abigail.lua#L6) Breastplate, First, Faydwer, Teir, Dal, Koada, Fier, capturing, cauldrons, koada'dal, venturing, fier'dal · request, hunt, directions |
| event\_say · 4>7 | e.message:findi("breastplate of ro") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Abigail.lua#L8) \[honored member\] · Felwithe, Clerics, Tunare, Prove, honored, loyalty, church, leader, member · directions |
| event\_say · 4>9 | e.message:findi("breastplate of ro") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Abigail.lua#L10) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Abigail.lua#L17) instructed, return, dark, less, pots · request |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 50 and A Dark Cauldron #12309 + A Dark Cauldron #12309 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Abigail.lua#L20) \[Lord Searfire\] · Thomas, Lord, Searfire, earned, speak, mold · gratitude • Faction Clerics of Tunare #226 20 • Faction King Tearis Thex #279 20 • Faction Anti-mage #5002 15 • QuestReward Mold of Ro Breastplate #12299 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03808

**Blinde the Cutpurse** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Blinde_the_Cutpurse.lua)

NPC candidates 50058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | eq.is\_the\_ruins\_of\_kunark\_enabled() | spawn2 a\_lesser\_spirit · 50306, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T03809

**Brother Zephyl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Brother_Zephyl.lua)

NPC candidates 50321

**Inputs** · hail / lost circle / interested monk / idol of zan fi / brother qwinn / code of the whistling fist / return the sash

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Brother_Zephyl.lua#L3) \[Lost Circle\] · Lost, Circle, desire, found · greeting, question |
| event\_say · 4 | e.message:findi("lost circle") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Brother_Zephyl.lua#L5) \[monks of the Whistling Fist / Brother Qwinn / idol of Zan Fi\] · Whistling, Fist, Lost, Circle, Long, Within, Brother, Qwinn, Zan, forgotten, ancient, called, league, others · directions |
| event\_say · 6 | e.message:findi("interested monk") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Brother_Zephyl.lua#L7) Raster, Ashen, Order, reappearance, brotherhood, joining, venture, called · request, directions, gratitude |
| event\_say · 8 | e.message:findi("idol of zan fi") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Brother_Zephyl.lua#L9) \[interested monk\] · Zan, brotherhood, interested, secrets, return, reward · request, gratitude, question |
| event\_say · 10 | e.message:findi("brother qwinn") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Brother_Zephyl.lua#L11) \[Code of the Whistling Fist\] · Brother, Qwinn, Code, Whistling, Fist, Plains, Karana, searching, vicinity, believe, return · request |
| event\_say · 12 | e.message:findi("code of the whistling fist") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Brother_Zephyl.lua#L13) \[Brother Qwinn\] · Code, Whistling, Fist, Brother, Qwinn, Thankfully, Zan, Still, brotherhood, pertaining, magically, contains, secrets · request |
| event\_say · 14 | e.message:findi("return the sash") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Brother_Zephyl.lua#L15) rewarded, tailored, robe · request |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Brother_Zephyl.lua#L21) Zan, agreement, skilled, proof, idol, monk |
| event\_trade · 23 | The Idol #12317 + Red Sash of Order #10133 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Brother_Zephyl.lua#L24) \[Brother Qwinn / return the sash\] · Zan, Brother, Qwinn, Jonathan's, Whistling, Warsong, Into, brotherhood, containing, pattern, return, scroll · request, directions, gratitude • QuestReward Rare Robe Pattern #12315 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 26 | Rare Robe Pattern #12315 + Red Sash of Order #10133 | QuestReward Red Sash of Order #10133 |
| event\_trade · 28 | Robe of the Lost Circle #12256 + Red Sash of Order #10133 | QuestReward Red Sash of Order #10133 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03832

**corrupted hill giant** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/corrupted_hill_giant.lua)

NPC candidates 50322

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |

## T03810

**Cynthia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Cynthia.lua)

NPC candidates 50268

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | e.message:findi("Hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Cynthia.lua#L6) Cynthia · greeting |
| event\_say · 4>7 | e.message:findi("Hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Cynthia.lua#L8) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 17 | A Shining Stone #10085 + gold 50 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Cynthia.lua#L18) Tarn, Visilin, Highpass, Don't, enchantments, enchant, decide, finish, forget · directions, trade • QuestReward A Glamour Stone #10086 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03811

**Darfumpel Zirubbel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Darfumpel_Zirubbel.lua)

NPC candidates 50270

**Inputs** · hail / cut / repaired / hyacinth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Darfumpel_Zirubbel.lua#L4) \[cut / repaired\] · Darfumpel, proprietor, repaired, jeweler, jewelry, assist · greeting, question · variable |
| event\_say · 2>5 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("cut") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Darfumpel_Zirubbel.lua#L6) However, extraordinary, exceptional, gemcutting, technique, arrogant · request, question |
| event\_say · 2>7 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("repaired") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Darfumpel_Zirubbel.lua#L8) Although, jewelry, mundane, nominal, repair, keep |
| event\_say · 2>9 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hyacinth") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Darfumpel_Zirubbel.lua#L10) Quite, 1000, Provide, shattered, technique, hyacinth, platinum, destroy · hunt, trade, question |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Darfumpel_Zirubbel.lua#L17) requirement · question |
| event\_trade · 19 | Uncut Hyacinth #10191 + platinum 1000 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Darfumpel_Zirubbel.lua#L20) dabbled, leave, necro, quite, since · standing, question • QuestReward Faceted Hyacinth #10192 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03812

**David** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/David.lua)

NPC candidates 50232

**Inputs** · hail / bracers of ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/David.lua#L3) \[Bracers of Ro\] · Bracers, righteous, gathered, nothing, welcome, keeper · greeting |
| event\_say · 4>5 | e.message:findi("bracers of ro") → player:GetFactionValue(NPC) \>= 50 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/David.lua#L6) Rathe, rewarded, elusive, masters, bracer, goblin · request |
| event\_say · 4>7 | e.message:findi("bracers of ro") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/David.lua#L8) \[honored member\] · Erudin, Deepwater, Knights, Lord, Weligon, Prexus, answers, honored, member, serve · directions |
| event\_say · 4>9 | e.message:findi("bracers of ro") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/David.lua#L10) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/David.lua#L17) Two, Deepwater, required, goblin, nets |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 50 and Deepwater Goblin Net #12311 + Deepwater Goblin Net #12311 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/David.lua#L20) \[Lord Searfire\] · Thomas, Lord, Searfire, components, bracer, forth, known, speak • Faction Deepwater Knights #242 20 • Faction High Council of Erudin #266 3 • Faction Heretics #265 -3 • QuestReward Mold of Ro Bracer #12301 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03813

**Elisabeth** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Elisabeth.lua)

NPC candidates 50233

**Inputs** · hail / greaves of ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Elisabeth.lua#L3) \[Greaves of Ro\] · Greaves, Rathe, Mountains, recuperate, keeper, evils, feel, free · variable |
| event\_say · 4>5 | e.message:findi("greaves of ro") → player:GetFactionValue(NPC) \>= 50 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Elisabeth.lua#L6) Freeport, Rely, countryside, protection, terrorized, nightfall, tracking · request, directions |
| event\_say · 4>7 | e.message:findi("greaves of ro") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Elisabeth.lua#L8) \[I an honored member\] · Freeport, Hall, Truth, Within, Mithaniel, Marr, High, Lord, Dushire, instructed, question, answers, honored, allies · directions |
| event\_say · 4>9 | e.message:findi("greaves of ro") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Elisabeth.lua#L10) Leave, Truthbringer, acceptable, presence, follows, life, ways · standing |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 50 and A Nightfall Giant's Head #12313 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Elisabeth.lua#L19) \[Lord Searfire\] · Commonlands, Greaves, Thomas, Lord, Searfire, component, filled, giants, purged, final • Faction Knights of Truth #281 20 • Faction Priests of Marr #362 4 • Faction Steel Warriors #311 2 • Faction Dismal Rage #271 -3 • Faction The Freeport Militia #330 -3 • QuestReward Mold of Ro Greaves #12303 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03814

**Glaron the Wicked** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Glaron_the_Wicked.lua)

NPC candidates 50053

**Inputs** · hail / task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Glaron_the_Wicked.lua#L3) \[task\] · Bertoxxulous, blessing, fulfill, impress, masters, suffice · question |
| event\_say · 4 | e.message:findi("task") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Glaron_the_Wicked.lua#L5) Woe, Envy, Plane, Decay, Bertoxxulous, However, End, Marr's, wicked-looking, bertoxxulous', brandishes, protection, unsheathes · request, hunt, standing |
| event\_trade · 12 | Marr's Promise #1675 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Glaron_the_Wicked.lua#L13) Hahahah, Even, Bertoxxulous, followers, treasures, attempt, masters, pleased · request, gratitude, standing, conflict • QuestReward Obsidian Pebble #1669 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |

## T03815

**Hasten Bootstrutter** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Hasten_Bootstrutter.lua)

NPC candidates 50320

**Inputs** · hail / journeyman boot / rare trade / shadowed rapier / ring of the ancient

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Hasten_Bootstrutter.lua#L7) Stopped, Greet, Hmm, Speak, business, done · question |
| event\_say · 8 | e.message:findi("journeyman boot") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Hasten_Bootstrutter.lua#L9) \[rare trade\] · Journeyman, Boots, Extra, disinigrate, taken, trade, feet, life · directions, question |
| event\_say · 10 | e.message:findi("rare trade") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Hasten_Bootstrutter.lua#L11) \[Shadowed Rapier / Ring of the Ancients\] · Journeyman, Boots, Shadowed, Rapier, Ring, Ancients, Gold, 3250, Coins, things, three, trade, call · trade |
| event\_say · 12 | e.message:findi("shadowed rapier") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Hasten_Bootstrutter.lua#L13) Shadowed, Men, Invisible, Seek, Rapier, appeared, return, haste, items, lands · request, directions |
| event\_say · 14 | e.message:findi("ring of the ancient") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Hasten_Bootstrutter.lua#L15) Ancient, Long, Seek, ancients, cyclopes, crafted, cyclops, island · request, directions |
| event\_trade · 22 | Ring of the Ancients #12268 + Shadowed Rapier #7100 + platinum 325 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Hasten_Bootstrutter.lua#L23) Journeyman, Boots, trade, fast, rich, wind • QuestReward Journeyman's Boots #2300 · XP 1250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03816

**Innkeep Serge** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Innkeep_Serge.lua)

NPC candidates 50254

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Innkeep_Serge.lua#L3) Rathe, Mountains, hideaway, welcome · greeting |

## T03817

**Innkeep Troy** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Innkeep_Troy.lua)

NPC candidates 50253

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Innkeep_Troy.lua#L3) Rathe, Mountains, hideaway, welcome · greeting |

## T03818

**Karam Dragonforge** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua)

NPC candidates 50269

**Inputs** · hail / smith / white dragonscale cloak / fiancee / wedding ring / present / red dragonscale armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L3) \[smith\] · interested, materials, platemail, welcome, dragon · greeting |
| event\_say · 4>5 | e.message:findi("smith") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L6) \[white dragonscale cloak / red dragonscale armor\] · Dragon, dragonscale, interested, terrific, variants, colored |
| event\_say · 4>7 | e.message:findi("smith") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L8) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 10>11>12 | e.message:findi("white dragonscale cloak") → eq.is\_the\_scars\_of\_velious\_enabled() → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L13) \[fiancee / wedding ring / present\] · Hrmmm, dragonscale, footwork, fashion, fiancee, neither · request, question |
| event\_say · 10>11>14 | e.message:findi("white dragonscale cloak") → eq.is\_the\_scars\_of\_velious\_enabled() → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L15) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 10>17>18 | e.message:findi("white dragonscale cloak") → otherwise → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L19) \[fiancee / wedding ring / present\] · Hrmmm, dragonscale, footwork, fashion, fiancee, neither · request, question |
| event\_say · 10>17>20 | e.message:findi("white dragonscale cloak") → otherwise → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L21) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 24>25 | e.message:findi("fiancee") → player:GetFactionValue(NPC) \>= 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L26) Long, Between, arm-wrestling, similarly, existing, colored, dwarven · directions, conflict |
| event\_say · 24>27 | e.message:findi("fiancee") → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L28) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 30>31 | e.message:findi("wedding ring") → player:GetFactionValue(NPC) \>= 0 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L32) anything, platinum, diamond, propose, wedding · trade |
| event\_say · 30>33 | e.message:findi("wedding ring") → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L34) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 36>37 | e.message:findi("present") → player:GetFactionValue(NPC) \>= 0 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L38) exquisitely, complement, necklace, platinum, sapphire · trade |
| event\_say · 36>39 | e.message:findi("present") → otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L40) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 42>43 | e.message:findi("red dragonscale armor") → player:GetFactionValue(NPC) \>= 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L44) Heck, 1000, returning, platinum, swirling, bargain, fiancee · request, trade, question |
| event\_say · 42>45 | e.message:findi("red dragonscale armor") → otherwise | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L46) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 55 | player:GetFactionValue(NPC) \>= 0 and Red Dragon Scales #11622 + Vial of Swirling Smoke #14402 + platinum 1000 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L56) Wonderful, Isn't, Love, Red, Dragonscale, Armor, Farewell, instantly, fiancee, grand, done · question • QuestReward Red Dragonscale Armor #11623 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 58 | eq.is\_the\_scars\_of\_velious\_enabled() and player:GetFactionValue(NPC) \>= 0 and Platinum Diamond Wedding Ring #14707 + Black Sapphire Platinum Necklace #14703 + White Dragon Hide #9240 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L59) dragonscale, exquisite, gorgeous, necklace, promised • QuestReward White Dragonscale Cloak #11603 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 61 | not eq.is\_the\_scars\_of\_velious\_enabled() and player:GetFactionValue(NPC) \>= 0 and Platinum Diamond Wedding Ring #14707 + Black Sapphire Platinum Necklace #14703 + White Dragon Scales #11602 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Karam_Dragonforge.lua#L62) dragonscale, exquisite, gorgeous, necklace, promised • QuestReward White Dragonscale Cloak #11603 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03819

**Kazzel D-Leryt** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Kazzel_D-Leryt.lua)

NPC candidates 50272

**Inputs** · hail / jeweler / darfumpel / blood of xenyari

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player.Level \>= 50 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Kazzel_D-Leryt.lua#L4) \[jeweler\] · Finally, Apparently, faceting, capable, fragile, jeweler, magical · standing, question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Kazzel_D-Leryt.lua#L6) Begone, pathetic, presence, worthy · standing |
| event\_say · 8 | e.message:findi("jeweler") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Kazzel_D-Leryt.lua#L9) \[Darfumpel / blood of Xenyari\] · 2000, Darfumpel, Xenyari, darkness, necklace, platinum, crystal, deposit · request, trade, conflict |
| event\_say · 10 | e.message:findi("darfumpel") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Kazzel_D-Leryt.lua#L11) Darfumpel, Rathe, Mountains, Speak, affiliation, apparently, gemcutting, necromancy, shopkeeper · trade |
| event\_say · 12 | e.message:findi("blood of xenyari") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Kazzel_D-Leryt.lua#L13) Xenyari, Rather, willingly, darkness, inhabits, droplet, herself · request, conflict |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Kazzel_D-Leryt.lua#L19) Quickly, ingredients, telesm, rest · request |
| event\_trade · 21 | player.Level \>= 50 and platinum 2000 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Kazzel_D-Leryt.lua#L22) jeweler, master, return, items, three · request · variable • QuestReward Uncut Hyacinth #10191 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Faceted Hyacinth #10192 + White Gold Necklace #10147 + Crystalline Orb #10218 + Bloodied Piece of Parchment #10196 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Kazzel_D-Leryt.lua#L25) Xenyari, another, cunning, fashion, enjoy', telesm · question • QuestReward Faceted Hyacinth Telesm #10193 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Pulsating Hyacinth Telesm #10194 | [L28 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Kazzel_D-Leryt.lua#L28) servitude, heartily, whispers, expired, laughs · gratitude • QuestReward none · XP 25000 · coin 0c 0s 0g 0p • unique\_spawn a\_monstrous\_zombie · 50335, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z |
| event\_trade · 31 | Monstrous Zombie Heart #10197 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Kazzel_D-Leryt.lua#L32) Umm, Certainly, Bye, agreement, services, payment, playing, joking • QuestReward Spell: Life Leech #15692 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03820

**Lianna Ferasa** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Lianna_Ferasa.lua)

NPC candidates 50262

**Inputs** · regis / killed / zahal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("regis") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Lianna_Ferasa.lua#L5) \[killed\] · Regis, Zahal, Vile, enslaved, killed, love, soul, true |
| event\_say · 6 | e.message:findi("killed") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Lianna_Ferasa.lua#L7) North, Karana, Zahal, Regis, northern, killed, regis', flute, place · request, hunt, directions |
| event\_say · 8 | e.message:findi("zahal") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Lianna_Ferasa.lua#L9) Zahal, North, Karana, Kill, beloved's, plains, roams, free, soul · hunt, directions |
| event\_trade · 16 | Lianna's Flute #13899 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Lianna_Ferasa.lua#L17) setting, memory, spirit, alive, free · gratitude • QuestReward Icon of the Reverent #19010 · XP 1000 · coin 0c 0s 0g 0p |

## T03821

**Marianna** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Marianna.lua)

NPC candidates 50076

**Inputs** · hail / vambraces of ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Marianna.lua#L3) \[Vambraces of Ro\] · Rodcet, Nife, Vambraces, welcomes, keeper, noble, camp |
| event\_say · 4>5 | e.message:findi("vambraces of ro") → player:GetFactionValue(NPC) \>= 50 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Marianna.lua#L6) Temple, Life, Qeynos, Hills, Kill, performed, infected, portions, offered, turning · request, hunt |
| event\_say · 4>7 | e.message:findi("vambraces of ro") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Marianna.lua#L8) \[I an honored member\] · Rodcet, Nife, Qeynos, Temple, Life, High, Priestess, Jhanda, responds, honored, venture, member, serve · directions, question |
| event\_say · 4>9 | e.message:findi("vambraces of ro") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Marianna.lua#L10) Foolish, Prime, Healer, followers, amongst, person, trust, word · standing |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Marianna.lua#L17) portions, rotten, shark, meat |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 50 and Rotten Shark Meat #12310 + Rotten Shark Meat #12310 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Marianna.lua#L20) \[Lord Searfire\] · Vambraces, Thomas, Lord, Searfire, component, final, mold • Faction Priests of Life #341 20 • Faction Knights of Thunder #280 6 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -5 • Faction Antonius Bayle #219 3 • QuestReward Mold of Ro Vambrace #12300 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03822

**Nicholas** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua)

NPC candidates 50075

**Inputs** · hail / boots of ro / candle of bravery \| chalice of conquest \| orc remnant \| orc onslaught \| blue orc \| odd druid / candle of bravery \| chalice of conquest / orc remnant / orc onslaught / blue orc / odd druid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L4) \[Boots of Ro\] · Boots, righteousness, paladins, friend, keeper, watch · greeting |
| event\_say · 6>7 | e.message:findi("boots of ro") → not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") and player:GetFactionValue(NPC) \>= 50 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L8) Boots, Faydwer, Seek, detailed, smithing, ancient, brazen, called · request, directions |
| event\_say · 6>9 | e.message:findi("boots of ro") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L10) \[honored member\] · Lord, Underfoot, Kaladim, Datur, cathedral, brothers, honored, answer, member · directions, standing |
| event\_say · 6>11 | e.message:findi("boots of ro") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L12) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_say · 14>15>16 | e.message:findi("candle of bravery") or e.message:findi("chalice of conquest") or e.message:findi("orc remnant") or e.message:findi("orc onslaught") or e.message:findi("blue orc") or e.message:findi("odd druid") → player:GetFaction(NPC) \< 4 → e.message:findi("candle of bravery") or e.message:findi("chalice of conquest") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L17) \[orc onslaught / odd druid\] · Sir, Dru, Kaladim, candlestick, possession, mountains, onslaught, retrieve • SummonCursorItem Stem of Candlestick #12276 |
| event\_say · 14>15>19 | e.message:findi("candle of bravery") or e.message:findi("chalice of conquest") or e.message:findi("orc remnant") or e.message:findi("orc onslaught") or e.message:findi("blue orc") or e.message:findi("odd druid") → player:GetFaction(NPC) \< 4 → e.message:findi("orc remnant") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L20) Klunga, Cauldron, Lake, Rathe, green-skinned, worthless, bracelet, advise, course • SummonCursorItem Klunga's Bracelet #12280 |
| event\_say · 14>15>22 | e.message:findi("candle of bravery") or e.message:findi("chalice of conquest") or e.message:findi("orc remnant") or e.message:findi("orc onslaught") or e.message:findi("blue orc") or e.message:findi("odd druid") → player:GetFaction(NPC) \< 4 → e.message:findi("orc onslaught") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L23) \[blue orc / Chalice of Conquest\] · Chalice, Conquest, attempted, opportune, frequent, repelled, believe |
| event\_say · 14>15>24 | e.message:findi("candle of bravery") or e.message:findi("chalice of conquest") or e.message:findi("orc remnant") or e.message:findi("orc onslaught") or e.message:findi("blue orc") or e.message:findi("odd druid") → player:GetFaction(NPC) \< 4 → e.message:findi("blue orc") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L25) \[orc remnants\] · Lake, Rathetear, Apparently, following, lifeless, paladins, remnants, returned · standing |
| event\_say · 14>15>26 | e.message:findi("candle of bravery") or e.message:findi("chalice of conquest") or e.message:findi("orc remnant") or e.message:findi("orc onslaught") or e.message:findi("blue orc") or e.message:findi("odd druid") → player:GetFaction(NPC) \< 4 → e.message:findi("odd druid") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L27) \[Candle of Bravery\] · Candle, Bravery, Long, candlestick, mountains, remember, attempt, plagued |
| event\_say · 14>29 | e.message:findi("candle of bravery") or e.message:findi("chalice of conquest") or e.message:findi("orc remnant") or e.message:findi("orc onslaught") or e.message:findi("blue orc") or e.message:findi("odd druid") → player:GetFaction(NPC) \< 7 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L30) \[honored member\] · Lord, Underfoot, Kaladim, Datur, cathedral, brothers, honored, answer, member · directions, standing |
| event\_say · 14>31 | e.message:findi("candle of bravery") or e.message:findi("chalice of conquest") or e.message:findi("orc remnant") or e.message:findi("orc onslaught") or e.message:findi("blue orc") or e.message:findi("odd druid") → otherwise | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L32) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_trade · 40 | player:GetFactionValue(NPC) \>= 50 and Kilij Plans #12206 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Nicholas.lua#L41) \[Lord Searfire\] · Boots, Thomas, Ask, Lord, Searfire, Brell, component, legend, final, kilij, speak • Faction Clerics of Underfoot #227 20 • Faction Kazon Stormhammer #274 20 • Faction Miners Guild 249 #293 15 • QuestReward Mold of Ro Boots #12304 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03823

**Sentry Joanna** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Sentry_Joanna.lua)

NPC candidates 50235

**Inputs** · hail / gauntlets of ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Sentry_Joanna.lua#L3) \[Gauntlets of Ro\] · Love, Seek, Gauntlets, passion, friend, safety, offer, camp · directions, question |
| event\_say · 4>5 | e.message:findi("gauntlets of ro") → player:GetFactionValue(NPC) \>= 50 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Sentry_Joanna.lua#L6) Erollisi, Marr, Sentry, Alechin, Qeynos, Release, journeyed, travelers, complete, innocent, werewolf · request, hunt |
| event\_say · 4>7 | e.message:findi("gauntlets of ro") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Sentry_Joanna.lua#L8) \[honored member\] · Erollisi, Freeport, Temple, Marr, Gygus, Remnara, alliance, approve, honored, answer, forces · directions |
| event\_say · 4>9 | e.message:findi("gauntlets of ro") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Sentry_Joanna.lua#L10) Queen, Love, Begone, passion, favor, sight · standing |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 50 and A Locket #12312 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Sentry_Joanna.lua#L19) \[Lord Searfire\] · Thomas, Lord, Searfire, information, gauntlets, promised, friend, speak · gratitude • Faction Knights of Truth #281 3 • Faction The Freeport Militia #330 -2 • Faction Priests of Marr #362 20 • QuestReward Mold of Ro Gauntlets #12302 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03824

**Sir Edwin Motte** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Sir_Edwin_Motte.lua)

NPC candidates 50300

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Sir_Edwin_Motte.lua#L3) Sir, Edwin, Motte, Freeport, championship, eradicator, creatures, encounter, greatness · greeting · variable |

## T03825

**Solvedi Aldeberan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Solvedi_Aldeberan.lua)

NPC candidates 50333

**Inputs** · hail / defilers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Solvedi_Aldeberan.lua#L3) \[defilers\] · Rathe, Unkempt, Druids, forestwalker, diligence, prejudice, defilers, preserve · greeting |
| event\_say · 4 | e.message:findi("defilers") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Solvedi_Aldeberan.lua#L5) Groi, Gutblade, South, Karana, Slay, Lionhide, Backpack, Timbur, Tiny, North, Laceless, Sandal, eradication, loathsome · request, hunt, directions, trade |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Solvedi_Aldeberan.lua#L11) Impressive, rest · question |
| event\_trade · 13 | A Giant Laceless Sandal #9352 + Lionhide Backpack #17350 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Solvedi_Aldeberan.lua#L14) Unkempt, Wield, respected, pride, ally • QuestReward Solvedi Scimitar #5378 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03826

**Tabien the Goodly** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Tabien_the_Goodly.lua)

NPC candidates 50276

**Inputs** · hail / task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Tabien_the_Goodly.lua#L3) \[task\] · Marr, Mithaniel, abandoned, beginning, complete, patron, task · gratitude · variable |
| event\_say · 4 | e.message:findi("task") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Tabien_the_Goodly.lua#L5) Marr's, Promise, Mithaniel's, Plane, Valor, Its, However, Bertoxxulous, immeasurable, protection, patriarch, actually, displays · request, hunt, conflict |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Tabien_the_Goodly.lua#L11) That's, Quickly, daggers, fiend's · question |
| event\_trade · 13 | Woe #1676 + Envy #1677 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Tabien_the_Goodly.lua#L14) Mithaniel, Glaron, Marr, accomplished, instructions, mercenary, carrying, terrible · request, gratitude • QuestReward Marble Pebble #1670 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |

## T03833

**tainted hill giant** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/tainted_hill_giant.lua)

NPC candidates 50304

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_hill\_giant · 50322, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T03827

**Thomas** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Thomas.lua)

NPC candidates 50236

**Inputs** · hail / helm of ro / seek the sacred molds / Lord Searfire / ronium

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Thomas.lua#L3) \[seek the sacred molds\] · Ours, righteousness, gathered, happened, paladins, crusade · directions, greeting, question |
| event\_say · 4>5 | e.message:findi("helm of ro") → player:GetFactionValue(NPC) \>= 50 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Thomas.lua#L6) Helm, Seek, Fetch, demonstrate, encountered, creatures, dangerous, cyclopes · request, hunt, directions |
| event\_say · 4>7 | e.message:findi("helm of ro") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Thomas.lua#L8) Qeynos, Temple, Thunder, nobility, venture, fully, prove, trust · directions, standing |
| event\_say · 4>9 | e.message:findi("helm of ro") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Thomas.lua#L10) Knights, Thunder, Karana, yourself, proven, enemy, leave, sewer · standing |
| event\_say · 12 | e.message:findi("seek the sacred molds") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Thomas.lua#L13) \[Helm of Ro\] · Helm, breastplates, themselves, gauntlets, vambraces, bracers · directions |
| event\_say · 14 | e.message:findi("Lord Searfire") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Thomas.lua#L15) \[ronium\] · Lord, Searfire, Solusek, Armor, component, forging, called, hidden, master |
| event\_say · 16 | e.message:findi("ronium") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Thomas.lua#L17) \[Lord Searfire\] · Lord, Searfire, created, formula, metals, alloy, knows |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Thomas.lua#L23) cyclops, called, skulls |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 50 and Cyclops skull #12308 + Cyclops skull #12308 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Thomas.lua#L26) \[Lord Searfire / ronium\] · Karana, Helm, Lord, Searfire, blacksmith, component, fashioned, complete, yourself · directions • Faction Knights of Thunder #280 20 • Faction Bloodsabers #221 -20 • Faction Priests of Life #341 15 • Faction Guards of Qeynos #262 15 • QuestReward Mold of Ro Helm #12298 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03828

**Tibrinn Ember** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Tibrinn_Ember.lua)

NPC candidates 50197

**Inputs** · hail / conflict

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Tibrinn_Ember.lua#L3) \[conflict\] · Tibrinn, Ember, Unkempt, Druid, Aid, polluters, conflict, against, forest, friend · gratitude |
| event\_say · 4 | e.message:findi("conflict") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Tibrinn_Ember.lua#L5) Grazhak, Berzerker, Slay, Mithril, Plated, Girth, King, Xorbb, Dispatch, Slime, Crystal, Staff, mountains, brothers · request, hunt, gratitude |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Tibrinn_Ember.lua#L11) Impressive, rest · question |
| event\_trade · 13 | Mithril Plated Girth #4310 + Slime Crystal Staff #6335 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Tibrinn_Ember.lua#L14) Unkempt, Wield, respected, pride, ally • Faction Unkempt Druids #324 20 • Faction Guards of Qeynos #262 -5 • Faction Jaggedpine Treefolk #272 -15 • Faction QRG Protected Animals #343 10 • QuestReward Sap Sheen Staff #6364 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03829

**Xenyari Lisariel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Xenyari_Lisariel.lua)

NPC candidates 50271

**Inputs** · hail / prickly pear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "wish", 800000 |
| event\_timer · 6 | e.timer == "wish" and not NPC:IsEngaged() | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Xenyari_Lisariel.lua#L7) Permafrost, Sigh, insatiable, craving, prickly, pear, wish • stop\_timer e.timer |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Xenyari_Lisariel.lua#L14) greeting · variable |
| event\_say · 15 | e.message:findi("prickly pear") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Xenyari_Lisariel.lua#L16) Prickly, Permafrost, druids, pears, love · standing, question |
| event\_trade · 23 | Prickly Pear #10195 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Xenyari_Lisariel.lua#L24) Prickly, Sigh, appreciate, bleeding, getting, needles, moment · gratitude, question • QuestReward Bloodied Piece of Parchment #10196 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 26 | Faceted Hyacinth Telesm #10193 | [L27 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Xenyari_Lisariel.lua#L27) pulsating, bounces, leaving, vibrant, begins • QuestReward Pulsating Hyacinth Telesm #10194 · XP 1000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03830

**Ytyrs the Reborn** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Ytyrs_the_Reborn.lua)

NPC candidates 50340

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Ytyrs\_Reborn · 50353, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

