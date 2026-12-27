# High Keep · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a prisoner](#t01683) · [Bank Clerk Jaylin](#t01623) · [Captain Bosec](#t01624) · [Captain Boshinko](#t01625) · [Carson McCabe](#t01626) · [Dealer Shonta](#t01627) · [Fenn Kaedrick](#t01628) · [Grex](#t01629) · [Guard Anleal](#t01630) · [Guard Antilles](#t01631) · [Guard Bach](#t01632) · [Guard Bicker](#t01633) · [Guard Blayle](#t01634) · [Guard Bolton](#t01635) · [Guard Bonner](#t01636) · [Guard Chin](#t01637) · [Guard Chopin](#t01638) · [Guard Clyzen](#t01639) · [Guard Diff](#t01640) · [Guard Dister](#t01641) · [Guard Drugan](#t01642) · [Guard Duras](#t01643) · [Guard Dwight](#t01644) · [Guard Folton](#t01645) · [Guard Gechop](#t01646) · [Guard Golgon](#t01647) · [Guard Handy](#t01648) · [Guard Heltch](#t01649) · [Guard Jaxon](#t01650) · [Guard Kheb](#t01651) · [Guard Kovan](#t01652) · [Guard Lancel](#t01653) · [Guard Lorton](#t01654) · [Guard Mytin](#t01655) · [Guard Onto](#t01656) · [Guard Qanyl](#t01657) · [Guard Queztin](#t01658) · [Guard Rance](#t01659) · [Guard Ruan](#t01660) · [Guard Sintra](#t01661) · [Guard Sydl](#t01662) · [Guard Wextr](#t01663) · [Guard Xantar](#t01664) · [Guard Yeltin](#t01665) · [Isabella Cellus](#t01666) · [Jail Clerk Maryl](#t01667) · [Lady McCabe](#t01668) · [Lartin](#t01669) · [Lislia Goldtune](#t01670) · [Lozani](#t01671) · [Lucky the Beggar](#t01672) · [Merchant Dominik](#t01673) · [Mistress Anna](#t01674) · [Princess Lenia](#t01675) · [Princess Lenya](#t01621) · [Princess Lenya](#t01676) · [Ran Flamespinner](#t01677) · [Rodrick Marslett](#t01678) · [Tarn Visilin](#t01679) · [Tearon Bleanix](#t01622) · [Tearon Bleanix](#t01680) · [Treasurer Lynn](#t01681) · [Xentil Herkanon](#t01682)

## T01683

**a prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/a_prisoner.lua)

NPC candidates 6053

**Inputs** · fenn kaedrick

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("fenn kaedrick") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/a_prisoner.lua#L3) Highkeep, released, visitors, dungeon, located, someone |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01623

**Bank Clerk Jaylin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Bank_Clerk_Jaylin.lua)

NPC candidates 6059

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Bank_Clerk_Jaylin.lua#L3) business, pleasure, assist, happy, hand · request, greeting |
| event\_trade · 10 | H. K.  102 #12143 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Bank_Clerk_Jaylin.lua#L11) Next, check, serve, sorry, hope, nice • QuestReward A Sealed Note #18936 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 13 | H.K. 106 #12193 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Bank_Clerk_Jaylin.lua#L14) Next, check, serve, sorry, hope, nice • QuestReward Emerald Shard #13323 · XP 500 · coin math.random(0,5)c math.random(0,5)s math.random(0,5)g math.random(0,1)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01624

**Captain Bosec** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua)

NPC candidates 6034

**Inputs** · hail / goblin / pickclaw / who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -350 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L4) \[goblins\] · Captain, Bosec, Highpass, getting, goblins, officer, charge, patrol |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("goblin") → player:GetFactionValue(NPC) \>= -350 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L10) \[Pickclaw\] · Pickclaw, Clan, exterminate, themselves, creatures, annoying, gladly · trade |
| event\_say · 8>11 | e.message:findi("goblin") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("pickclaw") → player:GetFactionValue(NPC) \>= -350 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L16) Carson, During, Work, Pickclaw, construction, infestation, temporarily, completely, beneath |
| event\_say · 14>17 | e.message:findi("pickclaw") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20 | e.message:findi("who.\* mistress anna") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L21) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 22 | e.message:findi("who.\* carson") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L23) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 24 | e.message:findi("who.\* lady mccabe") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L25) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 26 | e.message:findi("karana") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L27) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 28 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L29) High, released, visitors, dungeon, located, someone |
| event\_say · 30 | e.message:findi("sleep") or e.message:findi("inn") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L31) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 32 | e.message:findi("tavern") or e.message:findi("bar") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L33) endless, kitchen, outside, inside, places · trade |
| event\_say · 34 | e.message:findi("freeport") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L35) Freeport, Commonlands, plan |
| event\_say · 36 | e.message:findi("bank") or e.message:findi("vault") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L37) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 38 | e.message:findi("tehafer") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L39) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 40 | e.message:findi("common") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L41) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 42 | e.message:findi("guild") | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L43) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 44 | e.message:findi("officer") | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L45) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 46 | e.message:findi("where.\* carson") | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L47) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 48 | e.message:findi("where.\* lady mccabe") | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L49) High, chambers, highest, assume, levels, royal |
| event\_say · 50 | e.message:findi("where.\* mistress anna") | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L51) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · 59 | Left Goblin Ear #13790 + Left Goblin Ear #13790 + Left Goblin Ear #13790 + Left Goblin Ear #13790 |  |
| event\_trade · 61 | Left Goblin Ear #13790 + Left Goblin Ear #13790 + Left Goblin Ear #13790 |  |
| event\_trade · 63 | Left Goblin Ear #13790 + Left Goblin Ear #13790 |  |
| event\_trade · 65 | Left Goblin Ear #13790 |  |
| event\_trade · 69>70 | ear \> 0 → player:GetFactionValue(NPC) \>= -350 | [L72 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L72) really, extra, done · gratitude • Faction Highpass Guards #332 2 • Faction Carson McCabe #329 1 • Faction Merchants of Highpass #331 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 |
| event\_trade · 69>70>79 | ear \> 0 → player:GetFactionValue(NPC) \>= -350 → player.Level \> 15 | QuestReward none · XP 25 · coin math.random(0,5)c math.random(0,5)s math.random(0,5)g 0p |
| event\_trade · 69>70>81 | ear \> 0 → player:GetFactionValue(NPC) \>= -350 → otherwise | QuestReward none · XP 0 · coin math.random(0,5)c math.random(0,5)s math.random(0,5)g 0p |
| event\_trade · 69>86 | ear \> 0 → otherwise | [L87 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Bosec.lua#L87) beings |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01625

**Captain Boshinko** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Boshinko.lua)

NPC candidates 6042

**Inputs** · hail / bounty hunter you requested / reputation / about the job \| like to know more / about the job / like to know more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Boshinko.lua#L5) \[bounty hunter I requested\] · requested, stranger, bounty, hunter · greeting, question |
| event\_say · 6 | e.message:findi("bounty hunter you requested") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Boshinko.lua#L7) \[reputation\] · reputation, precedes, waiting, ages |
| event\_say · 8 | e.message:findi("reputation") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Boshinko.lua#L9) \[like to hear about the job\] · Nevertheless, yourself, guessed, someone, little, humor · question · variable |
| event\_say · 10 | (e.message:findi("about the job") or e.message:findi("like to know more")) and fac \> 5 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Boshinko.lua#L11) Karana, Leave, respected, presence, bandits, legs · standing |
| event\_say · 12 | (e.message:findi("about the job") or e.message:findi("like to know more")) and fac == 5 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Boshinko.lua#L13) Highhold, Karana, gatehouse, assisted, bandits, guards, blade · standing |
| event\_say · 14 | e.message:findi("about the job") and fac \< 5 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Boshinko.lua#L15) \[like to know more\] · Bronin, Higginsbot, disemboweled, obtaining, bloodied, halfling, prisoner · question |
| event\_say · 16 | e.message:findi("like to know more") and fac \< 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Boshinko.lua#L17) Rivervale, obviously, halfling, escapes, bounty, little · request, hunt, directions, trade, conflict • SummonCursorItem Bloody Shank #13110 |
| event\_trade · 25 | player:GetFaction(NPC) \< 5 and Halfling Head #13111 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Captain_Boshinko.lua#L26) confiscated, dungeon, serving, bounty, guests · request • Faction Highpass Guards #332 20 • Faction Carson McCabe #329 3 • Faction Merchants of Highpass #331 3 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward pool Bearskin Gloves #2314 \| Bronze Short Sword #5026 \| Bronze Long Sword #5027 \| Bronze Battle Axe #5028 \| Bronze Mace #6019 \| Ogre War Maul #6302 \| Scouts Blade #7321 \| Dwarven Axe #5300 · XP 250 · coin math.random(0,5)c math.random(0,5)s math.random(0,5)g math.random(0,5)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01626

**Carson McCabe** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Carson_McCabe.lua)

NPC candidates 6181

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Carson_McCabe.lua#L3) High, Hold, Other, entertainment, enjoying, personal, quarters, indulge · variable |

## T01627

**Dealer Shonta** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Dealer_Shonta.lua)

NPC candidates 6064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Dealer_Shonta.lua#L3) Maybe, platinum, hundred, minimum, copper, tables · greeting, trade · variable |

## T01628

**Fenn Kaedrick** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Fenn_Kaedrick.lua)

NPC candidates 6184

**Inputs** · hail / scout \| laren / xentil

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Fenn_Kaedrick.lua#L8) Highkeep, exterminator, brings, castle, nasty, rats · question |
| event\_say · 9 | e.message:findi("scout") or e.message:findi("laren") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Fenn_Kaedrick.lua#L10) Maybe, appreciation, questions, speaking, wasting, token |
| event\_say · 11>12 | e.message:findi("xentil") → player:GetFactionValue(NPC) \>= 200 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Fenn_Kaedrick.lua#L13) Xentil, Herkanon, Circle, Unseen, Hands, Qeynos, Killing, Lartin, Grex, bodyguards, popularity, customers, decrease, bigwigs · question • stop\_timer "depop" • depop |
| event\_say · 11>16 | e.message:findi("xentil") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Fenn_Kaedrick.lua#L17) Scouts, Tunare, Crushbone, Orcs, quarrel, prove, speak, worth, less |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= 200 and Useless Token #12185 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Fenn_Kaedrick.lua#L25) \[Xentil Herkanon\] · Laren, Imagine, Xentil, Herkanon, Kelethin, assassinate, somewhere, betrayed, concerns, trained · request • QuestReward none · XP 2000 · coin 0c 0s 0g 0p • unique\_spawn Xentil\_Herkanon · 6185, 0, 0, -258, -102, 4, 16 • unique\_spawn Lartin · 6186, 0, 0, -259, -78, 4, 0 • unique\_spawn Grex · 6187, 0, 0, -240, -78, 4, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## T01629

**Grex** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Grex.lua)

NPC candidates 6187

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Grex.lua#L3) business, lost |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | depop |

## T01630

**Guard Anleal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua)

NPC candidates 6163

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Anleal.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01631

**Guard Antilles** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua)

NPC candidates 6162

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Antilles.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01632

**Guard Bach** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua)

NPC candidates 6114

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bach.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01633

**Guard Bicker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua)

NPC candidates 6188

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bicker.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01634

**Guard Blayle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua)

NPC candidates 6002

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Blayle.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01635

**Guard Bolton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua)

NPC candidates 6155

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bolton.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01636

**Guard Bonner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua)

NPC candidates 6101

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Bonner.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01637

**Guard Chin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua)

NPC candidates 6031

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chin.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01638

**Guard Chopin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua)

NPC candidates 6164

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Chopin.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01639

**Guard Clyzen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua)

NPC candidates 6161

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Clyzen.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01640

**Guard Diff** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua)

NPC candidates 6145

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Diff.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01641

**Guard Dister** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua)

NPC candidates 6165

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dister.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01642

**Guard Drugan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua)

NPC candidates 6112

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Drugan.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01643

**Guard Duras** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua)

NPC candidates 6151

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Duras.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01644

**Guard Dwight** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua)

NPC candidates 6160

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Dwight.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01645

**Guard Folton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua)

NPC candidates 6105

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Folton.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01646

**Guard Gechop** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua)

NPC candidates 6023

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Gechop.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01647

**Guard Golgon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua)

NPC candidates 6107

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Golgon.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01648

**Guard Handy** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua)

NPC candidates 6171

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Handy.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01649

**Guard Heltch** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua)

NPC candidates 6106

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Heltch.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01650

**Guard Jaxon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua)

NPC candidates 6099

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Jaxon.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01651

**Guard Kheb** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua)

NPC candidates 6170

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kheb.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01652

**Guard Kovan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua)

NPC candidates 6123

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Kovan.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01653

**Guard Lancel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua)

NPC candidates 6154

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lancel.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01654

**Guard Lorton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua)

NPC candidates 6113

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Lorton.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01655

**Guard Mytin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua)

NPC candidates 6159

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Mytin.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01656

**Guard Onto** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua)

NPC candidates 6127

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Onto.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01657

**Guard Qanyl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua)

NPC candidates 6166

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Qanyl.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01658

**Guard Queztin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua)

NPC candidates 6179

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Queztin.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01659

**Guard Rance** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua)

NPC candidates 6152

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Rance.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01660

**Guard Ruan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua)

NPC candidates 6129

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Ruan.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01661

**Guard Sintra** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua)

NPC candidates 6121

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sintra.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01662

**Guard Sydl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua)

NPC candidates 6158

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Sydl.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01663

**Guard Wextr** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua)

NPC candidates 6177

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Wextr.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01664

**Guard Xantar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua)

NPC candidates 6178

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Xantar.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01665

**Guard Yeltin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua)

NPC candidates 6104

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("who.\* mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 4 | e.message:findi("who.\* carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L5) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 6 | e.message:findi("who.\* lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L7) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L9) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 10 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L11) High, released, visitors, dungeon, located, someone |
| event\_say · 12 | e.message:findi("sleep") or e.message:findi("inn") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L13) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 14 | e.message:findi("tavern") or e.message:findi("bar") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L15) endless, kitchen, outside, inside, places · trade |
| event\_say · 16 | e.message:findi("freeport") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L17) Freeport, Commonlands, plan |
| event\_say · 18 | e.message:findi("bank") or e.message:findi("vault") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L19) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 20 | e.message:findi("bosec") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L21) Captain, Bosec, Commander, Tehafer, exterminate, infestation, goblins, officer, charge |
| event\_say · 22 | e.message:findi("tehafer") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L23) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 24 | e.message:findi("common") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L25) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 26 | e.message:findi("guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L27) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 28 | e.message:findi("officer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L29) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 30 | e.message:findi("where.\* carson") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L31) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 32 | e.message:findi("where.\* lady mccabe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L33) High, chambers, highest, assume, levels, royal |
| event\_say · 34 | e.message:findi("where.\* mistress anna") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Guard_Yeltin.lua#L35) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01666

**Isabella Cellus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Isabella_Cellus.lua)

NPC candidates 6167

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Isabella_Cellus.lua#L3) meet, nice · greeting · variable |
| event\_waypoint\_arrive · 8 | e.wp == 8 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Isabella_Cellus.lua#L9) alone, leave · standing, question |
| event\_waypoint\_arrive · 10 | e.wp == 9 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Isabella_Cellus.lua#L11) See source |
| event\_waypoint\_arrive · 12 | e.wp == 12 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Isabella_Cellus.lua#L13) following, stop |
| event\_waypoint\_arrive · 14 | e.wp == 16 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Isabella_Cellus.lua#L15) adore, place |

## T01667

**Jail Clerk Maryl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Jail_Clerk_Maryl.lua)

NPC candidates 6058

**Inputs** · hail / lottery / fenn kaedrick

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Jail_Clerk_Maryl.lua#L3) Highkeep, service, clerk, jail · greeting, question |
| event\_say · 4 | e.message:findi("lottery") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Jail_Clerk_Maryl.lua#L5) Highkeep, Lottery, Casino, Treasurer, Lynn, information, handles, season, ticket, every |
| event\_say · 6 | e.message:findi("fenn kaedrick") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Jail_Clerk_Maryl.lua#L7) carcass, dungeon, anyone, bailed, bloody · standing, question |
| event\_trade · 14 | A Sealed Note #18935 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Jail_Clerk_Maryl.lua#L15) Rivervale, Kaladim, Bronin, satisfied, appears, believe, belongs, combine · directions • QuestReward Cracked Emerald #17927 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01668

**Lady McCabe** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lady_McCabe.lua)

NPC candidates 6067

**Inputs** · hail / carson / anna / are you / staff

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lady_McCabe.lua#L3) Pleasure, High, Hold, gambling, speaking, rollers, appear, brings · question · variable |
| event\_say · 4 | e.message:findi("carson") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lady_McCabe.lua#L5) Carson, mccabe, wonder, speak, dare · question |
| event\_say · 6 | e.message:findi("anna") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lady_McCabe.lua#L7) Highpass, Carson, Hmph, Grrrrr, requirements, affections, executed, attract, blatant · question |
| event\_say · 8 | e.message:findi("are you") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lady_McCabe.lua#L9) Carson, married, really, things |
| event\_say · 10 | e.message:findi("staff") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lady_McCabe.lua#L11) Battle, Hmmm, talking, staff, bell, idea, ring |

## T01669

**Lartin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lartin.lua)

NPC candidates 6186

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lartin.lua#L3) business, lost |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | depop |

## T01670

**Lislia Goldtune** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lislia_Goldtune.lua)

NPC candidates 6036

**Inputs** · hail / mail / interested / freeport / qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lislia_Goldtune.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lislia_Goldtune.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lislia_Goldtune.lua#L9) \[Freeport / Qeynos\] · Freeport, Qeynos, messages, deliver, mail · request, directions, question |
| event\_say · 10 | e.message:findi("freeport") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lislia_Goldtune.lua#L11) Ton, Twostring, compensate, trouble, guild, pouch, bard · request, directions • SummonCursorItem A Pouch of Mail (Freeport) #18164 |
| event\_say · 13 | e.message:findi("qeynos") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lislia_Goldtune.lua#L14) Eve, Marsinger, Qeynos, compensate, troubles, guild, pouch, bard · request, directions • SummonCursorItem A Pouch of Mail (Qeynos) #18165 |
| event\_trade · 22 | A Pouch of Mail (Highpass) #18152 or A Pouch of Mail (Highpass) #18156 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lislia_Goldtune.lua#L23) interested, noteworthy, troubles, service, done · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward none · XP 1550 · coin 0c 0s math.random(8,12)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01671

**Lozani** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lozani.lua)

NPC candidates 6029

**Inputs** · hail / orc oracles / oracle scroll / apprentice cantrips

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lozani.lua#L3) \[orc oracles\] · Lozani, Scribe, Supreme, Eldritch, Collective, Library, Mechanimagica, Anon, Crushbone, Kerra, Ridge, Better, knowledge, languages · greeting |
| event\_say · 4 | e.message:findi("orc oracles") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lozani.lua#L5) \[oracle scrolls / apprentice cantrips\] · Heard, Argh, Gemchopper, interrogating, rat-carcass, apprentice, beginning, cantrips · question |
| event\_say · 6 | e.message:findi("oracle scroll") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lozani.lua#L7) Orc, Mere, Nothing, illegible, decipher, scrolls, oracle, shaman · request, trade, question |
| event\_say · 8 | e.message:findi("apprentice cantrips") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lozani.lua#L9) Orc, Child's, Sometimes, Nothing, apprentice, necromancy, difficult, illegible, knowledge · request |
| event\_trade · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lozani.lua#L15) illegible, cantrips |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lozani.lua#L16) Sheesh, illegible, scroll, four, gold · trade |
| event\_trade · 19 | Illegible Scroll #13225 + gold 4 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lozani.lua#L20) Hmmm, Aha, getting, spell, fine, gold, hope · trade |
| event\_trade · 22 | Illegible Cantrip #13845 + Illegible Cantrip #13845 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lozani.lua#L23) winning, honors, spell |
| event\_trade · 26 | scroll == 1 | QuestReward pool Spell: Minor Healing #15200 \| Spell: Invisibility #15042 \| Spell: Endure Disease #15226 \| Rotted Illegible Scroll #13360 \| Spell: Lesser Shielding #15246 \| Spell: Serpent Sight #15276 \| Spell: Summon Drink #15211 \| Spell: Cure Poison #15203 \| Spell: Frost Bolt #15054 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01672

**Lucky the Beggar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lucky_the_Beggar.lua)

NPC candidates 6157

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Lucky_the_Beggar.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01673

**Merchant Dominik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Merchant_Dominik.lua)

NPC candidates 6050

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Merchant_Dominik.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01674

**Mistress Anna** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Mistress_Anna.lua)

NPC candidates 6068

**Inputs** · hail / carson mccabe / who is lady mccabe / highpass hussy / princess lenya / sent by someone else / working for lady mccabe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Mistress_Anna.lua#L3) Highkeep, Carson, artisans, converse, dungeons, mccabe's, servants · question |
| event\_say · 4 | e.message:findi("carson mccabe") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Mistress_Anna.lua#L5) Carson, Highhold, community, gentleman, dungeons, handsome, smartest · question |
| event\_say · 6 | e.message:findi("who is lady mccabe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Mistress_Anna.lua#L7) Carson, Antonica, Erudite, separation, documents, assures, mention, mistake |
| event\_say · 8 | e.message:findi("highpass hussy") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Mistress_Anna.lua#L9) hands, title, dare, dead · question • attack player.Name |
| event\_say · 11 | e.message:findi("princess lenya") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Mistress_Anna.lua#L12) \[working for Lady McCabe / sent by someone else\] · Princess, Lady, someone, working, mccabe, sent · question |
| event\_say · 13 | e.message:findi("sent by someone else") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Mistress_Anna.lua#L14) Princess, Lady, Tyrana, Marlin, Rooster's, Highpass, whereabouts, disgusting, locksmith, regularly, shackle · hunt, directions |
| event\_say · 15 | e.message:findi("working for lady mccabe") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Mistress_Anna.lua#L16) closest, suggest, window, jump, pick · question |

## T01675

**Princess Lenia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Princess_Lenia.lua)

NPC candidates 6172

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Princess_Lenia.lua#L3) First, Tearon, generous, princess, escape, rescue, reward · request, gratitude, greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01621

**Princess Lenya** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Princess_Lenya.lua)

NPC candidates 6006

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "visit", 150000 |
| event\_timer · 6 | e.timer == "visit" | depop |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Princess_Lenya.lua#L13) Princess, Lenya, Thex, acquaintance, honored, common, often, speak · greeting |
| event\_trade · 20 | Royal Amulet of Thex #13109 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Princess_Lenya.lua#L21) Royal, Amulet, Thex, Teir, Dal, Qeynos, Tolon, Nurbyte, Traveler's, Inn, continuing, formidable, torturers, teir'dal · request, directions • Faction Clerics of Tunare #226 25 • Faction King Tearis Thex #279 25 • Faction Anti-mage #5002 18 • QuestReward Sealed Letter #18841 · XP 50 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01676

**Princess Lenya** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Princess_Lenya.lua)

NPC candidates 6006

**Inputs** · hail / highpass guard

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_timer · 2 | e.timer == "lenyadepop" | depop\_with\_timer |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Princess_Lenya.lua#L9) Highpass, Guard, little, short · question |
| event\_say · 10 | e.message:findi("highpass guard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Princess_Lenya.lua#L11) business, course, cell, puny · question |
| event\_trade · 18 | Tearon's Bracer #13108 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Princess_Lenya.lua#L19) Silent, Watch, accepting, unlocking, anyone, bracer, member · gratitude, standing • Faction Clerics of Tunare #226 25 • Faction King Tearis Thex #279 25 • Faction Anti-mage #5002 18 • QuestReward Tearon's Bracer #13112 · XP 50 · coin 0c 0s 0g 0p • set\_timer "lenyadepop", 150000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01677

**Ran Flamespinner** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Ran_Flamespinner.lua)

NPC candidates 6066

**Inputs** · hail / testament of vanear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Ran_Flamespinner.lua#L3) strangers, library, inform, limits, sorry |
| event\_say · 4 | e.message:findi("testament of vanear") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Ran_Flamespinner.lua#L5) 30, Erudite, Moodoro, 34, Qeynos, Highpass, library's, purchased, recently, believe, refused · directions, trade, standing, question |

## T01678

**Rodrick Marslett** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Rodrick_Marslett.lua)

NPC candidates 6056

**Inputs** · hail / teir.\*dal / not a guard / fenn / princess / lady mccabe / carson mccabe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Rodrick_Marslett.lua#L3) \[guard / Teir'Dal\] · Oooh, Teir, Dal, teir'dal, guard · greeting |
| event\_say · 4>5 | e.message:findi("teir.\*dal") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Rodrick_Marslett.lua#L6) Teir, Dal, Highpass, torturers, teir'dal, elves, call, dark |
| event\_say · 4>7 | e.message:findi("teir.\*dal") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Rodrick_Marslett.lua#L8) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_say · 10>11 | e.message:findi("not a guard") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Rodrick_Marslett.lua#L12) Leave, operating, shackle, strap, table, cage · standing, question |
| event\_say · 10>13 | e.message:findi("not a guard") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Rodrick_Marslett.lua#L14) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_say · 16>17 | e.message:findi("fenn") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Rodrick_Marslett.lua#L18) Fenn, Kaedrick, Lady, Teir, Dal, searching, teir'dal, minutes, operate, planned · standing, question • unique\_spawn Fenn\_Kaedrick · 6184, 0, 0, -89.59, -24.55, 83.10, 66 |
| event\_say · 16>20 | e.message:findi("fenn") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Rodrick_Marslett.lua#L21) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_say · 23 | e.message:findi("princess") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Rodrick_Marslett.lua#L24) Sshhh, Princess, Lenya, Thex, Teir, Dal, Highpass, Rescue, experiments, overtaken, princess', somewhere, assassin · directions, conflict, question |
| event\_say · 25 | e.message:findi("lady mccabe") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Rodrick_Marslett.lua#L26) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 27 | e.message:findi("carson mccabe") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Rodrick_Marslett.lua#L28) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01679

**Tarn Visilin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tarn_Visilin.lua)

NPC candidates 6061

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tarn_Visilin.lua#L3) Tarn, Visilin · greeting |
| event\_trade · 10 | Coin of Tash #10790 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tarn_Visilin.lua#L11) Coin, Tash, Mizn, Mar, Library, Neriak, enhancement, enhanced, further, basic, n'mar · trade • QuestReward Glowing Coin of Tash #10791 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 13 | A Glamour Stone #10086 + gold 50 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tarn_Visilin.lua#L14) enchanted, fully, stone • QuestReward Glowing Glamour Stone #10087 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 16 | Bloodstone #10019 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tarn_Visilin.lua#L17) Sultin, gloves, sent • QuestReward Gleaming Gloves #2355 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01622

**Tearon Bleanix** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Tearon_Bleanix.lua)

NPC candidates 6008

**Inputs** · hail / I am not a citizen / appalling / princess / become a hero

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Tearon_Bleanix.lua#L3) Highpass, citizen · greeting, question |
| event\_say · 4 | e.message:findi("I am not a citizen") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Tearon_Bleanix.lua#L5) Nor, appalling, city's, greed, love · directions, question |
| event\_say · 6 | e.message:findi("appalling") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Tearon_Bleanix.lua#L7) Neriak, people's, princess, trouble, search, second |
| event\_say · 8 | e.message:findi("princess") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Tearon_Bleanix.lua#L9) Princess, Lenya, Thex, Royal, Majesty, King, Tearis, Felwithe, Qeynos, Carson, kidnapped, daughter, governor, believe |
| event\_say · 10>11 | e.message:findi("become a hero") → player:GetFactionValue(NPC) \>= 500 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Tearon_Bleanix.lua#L12) Elite, Guard, Bracer, Princess, Lenya, Koada'dal, started, friend, making, return, let's · request, directions, standing • SummonCursorItem Tearon's Bracer #13108 |
| event\_say · 10>14 | e.message:findi("become a hero") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Tearon_Bleanix.lua#L15) Paladins, Tunare, conversation, furthered, service |
| event\_say · 10>16 | e.message:findi("become a hero") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Tearon_Bleanix.lua#L17) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_trade · 25 | Tearon's Bracer #13112 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/%23Tearon_Bleanix.lua#L26) King, Tearis, Thex, princess, amulet, beggar, friend, thanks · gratitude • Faction Clerics of Tunare #226 25 • Faction King Tearis Thex #279 25 • Faction Anti-mage #5002 18 • QuestReward Royal Amulet of Thex #13109 · XP 50 · coin 0c 0s 0g 0p • depop\_with\_timer • unique\_spawn #Princess\_Lenya · 6007, 0, 0, 52.0, 13.0, 3.70, 161 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01680

**Tearon Bleanix** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tearon_Bleanix.lua)

NPC candidates 6078

**Inputs** · hail / princess / all is not bright above the clouds \| Classic\_OldWorldDrops

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tearon_Bleanix.lua#L3) Beware, Teir, Dal, Highkeep, teir'dal, halls, walk · warning |
| event\_say · 4 | e.message:findi("princess") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tearon_Bleanix.lua#L5) Princess, Lenya, Thex, Royal, Majesty, King, Tearis, Felwithe, Qeynos, Carson, kidnapped, daughter, governor, believe |
| event\_say · 6>7 | e.message:findi("all is not bright above the clouds") and not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") → player:GetFactionValue(NPC) \>= 500 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tearon_Bleanix.lua#L8) Taken, Seek, Highpass, Ask, Princess, Show, Become, allegiance, return, hussy, knows, place · request, directions • SummonCursorItem Tearon's Bracer #13108 |
| event\_say · 6>10 | e.message:findi("all is not bright above the clouds") and not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tearon_Bleanix.lua#L11) Paladins, Tunare, conversation, furthered, service |
| event\_say · 6>12 | e.message:findi("all is not bright above the clouds") and not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tearon_Bleanix.lua#L13) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_trade · 21 | Highkeep Royal Suite #12267 + Royal Amulet of Thex #13109 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Tearon_Bleanix.lua#L22) Peace, Silent, Watch, Shield, Protect, Felwithe, hold, rest • Faction Clerics of Tunare #226 25 • Faction King Tearis Thex #279 25 • Faction Anti-mage #5002 18 • QuestReward Silent Watch Shield #9312 · XP 2000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01681

**Treasurer Lynn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Treasurer_Lynn.lua)

NPC candidates 6077

**Inputs** · hail / lottery / last season

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Treasurer_Lynn.lua#L8) ground, picks |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Treasurer_Lynn.lua#L15) Highkeep, Norrath, greatest, welcome, casino, second, floor · directions, greeting |
| event\_say · 16 | e.message:findi("lottery") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Treasurer_Lynn.lua#L17) \[last season's winner\] · Interested, Highkeep, 16568, counterfeit, season's, holding, winning, afraid · question |
| event\_say · 18 | e.message:findi("last season") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Treasurer_Lynn.lua#L19) Last, merchant, season's, sources, winner, goods |
| event\_trade · 26 | Lottery Ticket # 15600 #12261 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Treasurer_Lynn.lua#L27) Remember, gambled, copper, earned, reward, runner · gratitude, trade • QuestReward none · XP 500 · coin math.random(20)c math.random(15)s 0g 0p |
| event\_trade · 29 | Lottery Ticket # 16568 #12266 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Treasurer_Lynn.lua#L30) Congratulations, Highkeep, season's, lottery, winner, floor, royal · directions • QuestReward Highkeep Royal Suite #12267 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01682

**Xentil Herkanon** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highkeep/Xentil_Herkanon.lua)

NPC candidates 6185

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | signal Lartin · 6186, 0 |
| event\_death\_complete · - | — | signal Grex · 6187, 0 |
| event\_death\_complete · - | — | stop\_timer "depop" |
| event\_timer · 17 | e.timer == "depop" | signal Lartin · 6186, 0 • signal Grex · 6187, 0 • depop |

