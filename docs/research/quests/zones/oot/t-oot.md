# Ocean of Tears · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a lesser spirit](#t02694) · [Antinime](#t02673) · [Capt Surestout](#t02674) · [Dayle Jornin](#t02675) · [Denken Strongpick](#t02676) · [Dixl Drool](#t02677) · [Doran Vargnus](#t02678) · [Endan Halson](#t02679) · [Euboea Delewyn](#t02680) · [Fendlemend Figlefop](#t02681) · [Guardian of K-arnon](#t02682) · [Nerbilik](#t02683) · [Nyuae the Cruel](#t02684) · [Oracle of K-Arnon](#t02685) · [player](#t02695) · [Sentry Xyrin](#t02686) · [SirensBane](#t02687) · [Sister of Erollisi](#t02688) · [Stormbreaker](#t02689) · [Styria Fearnon](#t02690) · [Tagea Prendyn](#t02672) · [tainted seafury cyclops](#t02696) · [Tegea Prendyn](#t02691) · [Toko Binlittle](#t02692) · [Zyle Bensmill](#t02693)

## T02694

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/a_lesser_spirit.lua)

NPC candidates 50306, 68251, 69149, 78211

**Inputs** · hail / yes / threatened my life / what are you \| who are you / know more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_say · 9>10 | player:GetFaction(NPC) \< 6 → e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/a_lesser_spirit.lua#L11) person's, shaman, life · request, question |
| event\_say · 9>12 | player:GetFaction(NPC) \< 6 → e.message:findi("yes") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/a_lesser_spirit.lua#L13) person's, threaten, dislike, profit, death · conflict, question · variable |
| event\_say · 9>14 | player:GetFaction(NPC) \< 6 → e.message:findi("threatened my life") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/a_lesser_spirit.lua#L15) nothingness, another, sadness, become, brings · gratitude, conflict |
| event\_say · 9>16 | player:GetFaction(NPC) \< 6 → e.message:findi("what are you") or e.message:findi("who are you") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/a_lesser_spirit.lua#L17) important, shaman, isn't, wish · question |
| event\_say · 9>18 | player:GetFaction(NPC) \< 6 → e.message:findi("know more") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/a_lesser_spirit.lua#L19) grandfather, wonderful, yourself, spirits, clouds · request, directions · variable • SummonCursorItem Tiny Gem #1665 |
| event\_say · 22 | randomize \> 50 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/a_lesser_spirit.lua#L23) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| event\_say · 24 | otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/a_lesser_spirit.lua#L25) talking, refuse, novel, lump · standing |
| event\_timer · - | — | depop |

## T02673

**Antinime** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Antinime.lua)

NPC candidates 69026

**Inputs** · hail / sisterhood / styria / dwarves / purity belt / pirate / ship \| boat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Antinime.lua#L3) Styria, Sisterhood, Erollisi, adventurer, become, island, myself, proved · greeting, standing |
| event\_say · 4 | e.message:findi("sisterhood") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Antinime.lua#L5) Sisterhood, Erollisi, Styria, Faydarks, Faydark's, Champions, distraction, warriors, respect, called, female |
| event\_say · 6 | e.message:findi("styria") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Antinime.lua#L7) Styria, Sisterhood, Erollisi, guildmasters, guildmaster, magnificent, rightful, warrior |
| event\_say · 8 | e.message:findi("dwarves") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Antinime.lua#L9) Freeport, Styria, adventurers, business, drowned, dwarves, selling · request |
| event\_say · 10 | e.message:findi("purity belt") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Antinime.lua#L11) Sisterhood, Erollisi, Along, Styria, strength, warriors, always, impure, purity |
| event\_say · 12 | e.message:findi("pirate") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Antinime.lua#L13) Pirates, Gunthak, Styria, adventurers, attempting, buccaneers, commandeer, themselves · hunt |
| event\_say · 14 | e.message:findi("ship") or e.message:findi("boat") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Antinime.lua#L15) Though, beautiful, believe, imagine, island, can't · standing |

## T02674

**Capt Surestout** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Capt_Surestout.lua)

NPC candidates 69130

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 8 | e.timer == "pick\_up" | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Capt_Surestout.lua#L10) Tis, Pirates, Gunthak, property, ground, booty, drops, fool · conflict |
| event\_death\_complete · 16 | eq.is\_the\_ruins\_of\_kunark\_enabled() | unique\_spawn a\_lesser\_spirit · 69149, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T02675

**Dayle Jornin** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Dayle_Jornin.lua)

NPC candidates 69153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 4 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Dayle_Jornin.lua#L3) Join, Pirates, Gunthak, wench · conflict • signal Euboea\_Delewyn · 69022, 1 |
| event\_signal · 9 | e.signal == 1 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Dayle_Jornin.lua#L10) Foolish, maiden |

## T02676

**Denken Strongpick** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Denken_Strongpick.lua)

NPC candidates 69061

**Inputs** · hail / goblin relics / one thing / buy / use

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Denken_Strongpick.lua#L3) \[goblin relics\] · Denken, Strongpick, rebreathers, mainland, wegather, goblin, relics · greeting · variable |
| event\_say · 4 | e.message:findi("goblin relics") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Denken_Strongpick.lua#L5) \[one thing\] · Fendlemend, supposedly, underwater, somewhere, paydirt, goblin · directions |
| event\_say · 6 | e.message:findi("one thing") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Denken_Strongpick.lua#L7) \[buy\] · Denken, technique, covered, figure, blade, can't · trade, question |
| event\_say · 8 | e.message:findi("buy") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Denken_Strongpick.lua#L9) \[use\] · Fendlemend, contract, detailed, mainland, useless, fairly · standing |
| event\_say · 10 | e.message:findi("use") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Denken_Strongpick.lua#L11) Vox, rebreathers, permafrost, operation, underway, willing |
| event\_trade · 18 | Rebreather #16889 + Rebreather #16889 + Block of Permafrost #20665 + Keg of Vox Tail Ale #20664 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Denken_Strongpick.lua#L19) Excellent, already, sword, feel, home • QuestReward Ancient Sword Blade #20667 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02677

**Dixl Drool** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Dixl_Drool.lua)

NPC candidates 69024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Dixl_Drool.lua#L8) Tis, Pirates, Gunthak, property, ground, booty, drops, fool · conflict |

## T02678

**Doran Vargnus** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Doran_Vargnus.lua)

NPC candidates 69074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Doran_Vargnus.lua#L3) fashioned, visitors, course, island, pieces · greeting · variable |
| event\_trade · 11 | knight \> 0 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Doran_Vargnus.lua#L13) Beno, Stormguard, Hmm, Let's, wondering, possibly, playing, return, reward · request, gratitude, question • Faction Storm Guard #312 5 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -1 • QuestReward pool Dwarven Ringmail Tunic #3301 \| Blackened Iron Bracers #3048 \| Blackened Iron Collar #3042 \| Blackened Iron Legplates #3050 \| Blackened Iron Spaulder #3044 \| Bronze Dagger #7012 \| Ringmail Neckguard #3103 \| Ringmail Pants #3111 \| Ringmail Gloves #3110 \| Bronze Broad Sword #5033 \| Bronze Main Gauche #7015 \| Small Ta |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02679

**Endan Halson** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Endan_Halson.lua)

NPC candidates 69082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 7 | e.timer == "pick\_up" | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Endan_Halson.lua#L9) ground, picks |

## T02680

**Euboea Delewyn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Euboea_Delewyn.lua)

NPC candidates 69022

**Inputs** · hail / sisterhood / styria / dwarves / purity belt / pirate / ship \| boat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Euboea_Delewyn.lua#L3) rather, join · conflict • signal Zyle\_Bensmill · 69092, 1 |
| event\_signal · 5 | e.signal == 1 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Euboea_Delewyn.lua#L6) rather, join · conflict • signal Dayle\_Jornin · 69153, 1 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Euboea_Delewyn.lua#L13) Sisterhood, Erollisi, welcome, island · greeting |
| event\_say · 14 | e.message:findi("sisterhood") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Euboea_Delewyn.lua#L15) Sisterhood, Erollisi, Styria, Faydarks, Faydark's, Champions, distraction, warriors, respect, called, female |
| event\_say · 16 | e.message:findi("styria") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Euboea_Delewyn.lua#L17) Styria, Sisterhood, Erollisi, guildmasters, guildmaster, magnificent, rightful, warrior |
| event\_say · 18 | e.message:findi("dwarves") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Euboea_Delewyn.lua#L19) Freeport, Styria, adventurers, business, drowned, dwarves, selling · request |
| event\_say · 20 | e.message:findi("purity belt") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Euboea_Delewyn.lua#L21) Sisterhood, Erollisi, Along, Styria, strength, warriors, always, impure, purity |
| event\_say · 22 | e.message:findi("pirate") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Euboea_Delewyn.lua#L23) Pirates, Gunthak, Styria, adventurers, attempting, buccaneers, commandeer, themselves · hunt |
| event\_say · 24 | e.message:findi("ship") or e.message:findi("boat") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Euboea_Delewyn.lua#L25) Though, beautiful, believe, imagine, island, can't · standing |

## T02681

**Fendlemend Figlefop** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Fendlemend_Figlefop.lua)

NPC candidates 69062

**Inputs** · hail / found / silly sword blade / rebreather / denken

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Fendlemend_Figlefop.lua#L3) \[found\] · goblinempires, expedition, rebreather, horrible, broken |
| event\_say · 4 | e.message:findi("found") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Fendlemend_Figlefop.lua#L5) \[silly sword blade\] · definitely, goblins, looking, useless, goblin |
| event\_say · 6 | e.message:findi("silly sword blade") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Fendlemend_Figlefop.lua#L7) Denken, blade, gave |
| event\_say · 8 | e.message:findi("rebreather") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Fendlemend_Figlefop.lua#L9) rebreathers, broken |
| event\_say · 10 | e.message:findi("denken") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Fendlemend_Figlefop.lua#L11) Denken, rebreathers, fraternize, excavator, tendency, dwarven |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02682

**Guardian of K-arnon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Guardian_of_K-arnon.lua)

NPC candidates 69106

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Guardian_of_K-arnon.lua#L3) Harm, nothing, oracle · conflict |

## T02683

**Nerbilik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Nerbilik.lua)

NPC candidates 69064

**Inputs** · hail / grub locker / wrapper \| recipe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Nerbilik.lua#L3) \[grub locker\] · Face, Smell, Wish, hungry, locker, scare, sniff, fish · standing, question |
| event\_say · 4 | e.message:findi("grub locker") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Nerbilik.lua#L5) \[deliver grub locker\] · Gobbler, Neriak, deliver, dwarves, locker, wants, fall · request, directions, trade |
| event\_say · 6 | e.message:findi("wrapper") or e.message:findi("recipe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Nerbilik.lua#L7) stomach, wrapper, later, needs, room |
| event\_trade · 14 | Grub Locker #12203 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Nerbilik.lua#L15) Oooh, Grub, pickles, unwraps, wrapper, hungry, little · request, question • Faction Da Bashers #235 10 • Faction Broken Skull Clan #222 -1 • QuestReward none · XP 1500 · coin 0c 0s 0g 2p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02684

**Nyuae the Cruel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Nyuae_the_Cruel.lua)

NPC candidates 69010

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Nyuae_the_Cruel.lua#L3) Since, Begone, indifferently, undertones, etiquette, impudence, sinister · standing |

## T02685

**Oracle of K-Arnon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua)

NPC candidates 69044

**Inputs** · hail / knowledge / seek / tome of ages / dal / books / enlightenment / scale / turmoil / monuments / elders / blood / lost

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L3) \[knowledge / seek\] · Oracle, Aron, knowledge, yourself, k'aron, offer, quest · directions, greeting · variable |
| event\_say · 4 | e.message:findi("knowledge") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L5) \[seek\] · charity, despise, insight, matters, learn · request, directions |
| event\_say · 6 | e.message:findi("seek") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L7) \[Tome of Ages\] · Tome, Ages, contained, knowledge, superior, greater, things · directions |
| event\_say · 8 | e.message:findi("tome of ages") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L9) \[Dal / books\] · Tome, Ages, Scribes, Dal, knowledge, millennia, compiled, distinct, divided |
| event\_say · 10 | e.message:findi("dal") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L11) Teir, Dal, Tome, Ages, teir'dal, greater, written, elves, tomes |
| event\_say · 12 | e.message:findi("books") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L13) \[Enlightenment / Scale / Turmoil / Monuments / Elders / Blood / Lost\] · Tome, Ages, Enlightenment, Scale, Turmoil, Monuments, Elders, Blood, Lost, books, seven · conflict |
| event\_say · 14 | e.message:findi("enlightenment") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L15) Book, Enlightenment, future, seek · directions |
| event\_say · 16 | e.message:findi("scale") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L17) Book, Scale, artifact, interest, wondrous, procure, recover · request |
| event\_say · 18 | e.message:findi("turmoil") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L19) Book, Turmoil, knowledge, return, reward, secret, seek · request, directions, gratitude |
| event\_say · 20 | e.message:findi("monuments") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L21) Book, Monuments, future, seek · directions |
| event\_say · 22 | e.message:findi("elders") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L23) Book, Elders, future, seek · directions |
| event\_say · 24 | e.message:findi("blood") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L25) Book, Blood, future, seek · directions, conflict |
| event\_say · 26 | e.message:findi("lost") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L27) Lost, Book, future, seek · directions |
| event\_trade · 34 | Book of Scale #18302 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L35) Unbelievable, Book, Scale, corporeal, legendary, however, resides, manage · request, gratitude • Faction Oracle of K\`Arnon #402 10 • Faction Oracle of Marud #403 -10 • QuestReward Miragul's Phylactery #19072 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Book of Turmoil #18202 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Oracle_of_K-Arnon.lua#L40) another, check, later, task, thee · gratitude • Faction Oracle of K\`Arnon #402 10 • Faction Oracle of Marud #403 -10 • QuestReward Glowing Torch #10071 · XP 72900 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02695

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 4 | NPC.BoatID == 770 or NPC.BoatID == 771 | signal Zachariah\_Reigh · 69078, 1 |
| event\_enter\_zone · 6 | otherwise | signal Zachariah\_Reigh · 69078, 2 |
| event\_enter\_zone · 10 | qglobals.strongbox ~= nil | delete\_global "strongbox" |

## T02686

**Sentry Xyrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sentry_Xyrin.lua)

NPC candidates 69132

**Inputs** · hail / boat disaster / potion of marr

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_spawn · - | — | set\_timer "overwhelming", 1200000 |
| event\_timer · 7 | e.timer == "depop" | depop |
| event\_timer · 9 | e.timer == "overwhelming" | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sentry_Xyrin.lua#L10) Heeelp, overwhelming, undead, evil, isle |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sentry_Xyrin.lua#L16) \[boat disaster\] · Shhhh, inhabited, disaster, island, undead, fight · question |
| event\_say · 17 | e.message:findi("boat disaster") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sentry_Xyrin.lua#L18) \[Potion of Marr\] · Freeport, Marr, Potion, shipwrecked, returning, destroy, beings, island · hunt |
| event\_say · 19>20 | e.message:findi("potion of marr") → player:GetFactionValue(NPC) \>= 0 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sentry_Xyrin.lua#L21) Potion, Marr, Sentries, Passion, Serna, Tasknon, Temple, Freeport, distributed, energetic, created, myself, alert • start 62 |
| event\_say · 19>24 | e.message:findi("potion of marr") → otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sentry_Xyrin.lua#L25) Queen, Love, Begone, passion, favor, sight · standing |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 0 and Last of Potion of Marr #12134 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sentry_Xyrin.lua#L34) Marr, elsewhere, summoned, battle, moment, guide · gratitude • Faction Priests of Marr #362 20 • Faction The Freeport Militia #330 -3 • Faction Knights of Truth #281 3 • QuestReward Empty Potion of Marr #12135 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 45 | e.wp == 4 | [L46 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sentry_Xyrin.lua#L46) Long, Marr, live |
| event\_waypoint\_arrive · 47 | e.wp == 5 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sentry_Xyrin.lua#L48) Erudite, Marr, paladin, battle, thanks, weapon, aided · gratitude • depop |

## T02687

**SirensBane** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/SirensBane.lua)

NPC candidates 771

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 17 · 14 | NPC.Grid == 60 and e.wp == 18 | MovePC 10, -1853, -748, -80, 0 |
| callback 34 · 28 | NPC.Grid == 61 and e.wp == 16 | MovePC 68, 4591, 2090, -15, 0 |

## T02688

**Sister of Erollisi** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sister_of_Erollisi.lua)

NPC candidates 69012, 69043

**Inputs** · hail / sisterhood / styria / dwarves / purity belt / pirate / ship \| boat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sister_of_Erollisi.lua#L3) Sisterhood, Erollisi, welcome, island · greeting |
| event\_say · 4 | e.message:findi("sisterhood") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sister_of_Erollisi.lua#L5) Sisterhood, Erollisi, Styria, Faydarks, Faydark's, Champions, distraction, warriors, respect, called, female |
| event\_say · 6 | e.message:findi("styria") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sister_of_Erollisi.lua#L7) Styria, Sisterhood, Erollisi, guildmasters, guildmaster, magnificent, rightful, warrior |
| event\_say · 8 | e.message:findi("dwarves") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sister_of_Erollisi.lua#L9) Freeport, Styria, adventurers, business, drowned, dwarves, selling · request |
| event\_say · 10 | e.message:findi("purity belt") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sister_of_Erollisi.lua#L11) Sisterhood, Erollisi, Along, Styria, strength, warriors, always, impure, purity |
| event\_say · 12 | e.message:findi("pirate") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sister_of_Erollisi.lua#L13) Pirates, Gunthak, Styria, adventurers, attempting, buccaneers, commandeer, themselves · hunt |
| event\_say · 14 | e.message:findi("ship") or e.message:findi("boat") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Sister_of_Erollisi.lua#L15) Though, beautiful, believe, imagine, island, can't · standing |

## T02689

**Stormbreaker** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Stormbreaker.lua)

NPC candidates 770

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 17 · 14 | NPC.Grid == 60 and e.wp == 18 | MovePC 10, -1853, -748, -80, 0 |
| callback 34 · 28 | NPC.Grid == 61 and e.wp == 16 | MovePC 68, 4591, 2090, -15, 0 |

## T02690

**Styria Fearnon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Styria_Fearnon.lua)

NPC candidates 69008

**Inputs** · hail / pirates of gunthak / hunt the pirates / sentry xyrin / purity belt

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Styria_Fearnon.lua#L3) \[Pirates of Gunthak\] · Pirates, Gunthak, sometimes, visitors, warriors, lookout, tempted · greeting |
| event\_say · 4 | e.message:findi("pirates of gunthak") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Styria_Fearnon.lua#L5) Pirates, Gunthak, adventurers, commandeer, encounter, stranded, attempt · hunt, question |
| event\_say · 6 | e.message:findi("hunt the pirates") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Styria_Fearnon.lua#L7) Pirates, Gunthak, Bracers, Erollisi, appreciative, earring, island, leader, nearby · request, directions, gratitude |
| event\_say · 8 | e.message:findi("sentry xyrin") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Styria_Fearnon.lua#L9) Sentry, Xyrin, Freeport, Right, shipwrecked, concerned, returned, drowned, islands · directions, question • unique\_spawn Sentry\_Xyrin · 69132, 0, 0, -7332, -612, 1, 90 |
| event\_say · 11 | e.message:findi("purity belt") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Styria_Fearnon.lua#L12) Sisterhood, Erollisi, devised, dwarven, warrior, impure, purity |
| event\_trade · 19 | Bracers of Erollisi #13337 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Styria_Fearnon.lua#L20) grateful, dwarven, smith's, finest, reward · gratitude • Faction Faydarks Champions #246 20 • Faction King Tearis Thex #279 5 • Faction Soldiers of Tunare #310 5 • Faction Clerics of Tunare #226 5 • Faction Crushbone Orcs #234 -5 • QuestReward pool Axe #5007 \| Broad Sword #5008 \| Ringmail Coif #3101 \| Iron Visor #3102 \| Ringmail Neckguard #3103 \| Ringmail Coat #3104 \| Ringmail Mantle #3105 \| Ringmail Cape #3106 \| Ringmail Skirt #3107 \| Ringmail Sleeves #3108 \| Ringmail Bracelet #3109 \| Ringmail Gloves #3110 \| Ringmail Pants #3111 \| Ringmail Boots #3112 · XP |
| event\_trade · 28 | Pirate's Earring #13336 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Styria_Fearnon.lua#L29) payment, pirate, worry, less, work · request • Faction Faydarks Champions #246 5 • Faction King Tearis Thex #279 1 • Faction Soldiers of Tunare #310 1 • Faction Clerics of Tunare #226 1 • Faction Crushbone Orcs #234 -1 • QuestReward pool Aviak Feather #13339 \| Conch Shell #13342 \| Fishing Spear #7017 \| Kiola Nut #13340 \| Shark Skin #13075 · XP 100 · coin 0c math.random(5)s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02672

**Tagea Prendyn** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/69144.lua)

NPC candidates 69144

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_condition "oot", 1, 0 |
| event\_spawn · - | — | spawn\_condition "oot", 2, 0 |

## T02696

**tainted seafury cyclops** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/tainted_seafury_cyclops.lua)

NPC candidates 69096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_seafury\_cyclops · 69142, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T02691

**Tegea Prendyn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Tegea_Prendyn.lua)

NPC candidates 69017

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Tegea_Prendyn.lua#L3) Sisterhood, Erollisi, Enjoy, provisions, faithful, dwarven, welcome, drinks · directions, greeting, trade |

## T02692

**Toko Binlittle** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Toko_Binlittle.lua)

NPC candidates 69121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Toko_Binlittle.lua#L8) Tis, Pirates, Gunthak, property, ground, booty, drops, fool · conflict |

## T02693

**Zyle Bensmill** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Zyle_Bensmill.lua)

NPC candidates 69092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 7 | e.timer == "pick\_up" | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Zyle_Bensmill.lua#L9) Pirates, Gunthak, property, ground, booty, drops, fool · conflict |
| event\_waypoint\_arrive · 17 | e.wp == 4 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Zyle_Bensmill.lua#L18) Join, Pirates, Gunthak, wench · conflict • signal Euboea\_Delewyn · 69022, 1 |
| event\_signal · 24 | e.signal == 1 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oot/Zyle_Bensmill.lua#L25) Foolish, maiden |

