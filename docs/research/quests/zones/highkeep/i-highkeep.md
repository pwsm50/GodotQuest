# High Keep · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a prisoner](#i02905) · [Assistant Kiolna](#i02847) · [Bank Clerk Jaylin](#i02848) · [Captain Bosec](#i02849) · [Captain Boshinko](#i02850) · [Dealer Maeline](#i02851) · [Dealer Shonta](#i02852) · [Fenn Kaedrick](#i02853) · [Grex](#i02854) · [Guard Anleal](#i02855) · [Guard Antilles](#i02856) · [Guard Bach](#i02857) · [Guard Bicker](#i02858) · [Guard Blayle](#i02859) · [Guard Bolton](#i02860) · [Guard Bonner](#i02861) · [Guard Chin](#i02862) · [Guard Chopin](#i02863) · [Guard Clyzen](#i02864) · [Guard Diff](#i02865) · [Guard Dister](#i02866) · [Guard Drugan](#i02867) · [Guard Duras](#i02868) · [Guard Dwight](#i02869) · [Guard Folton](#i02870) · [Guard Gechop](#i02871) · [Guard Golgon](#i02872) · [Guard Handy](#i02873) · [Guard Heltch](#i02874) · [Guard Jaxon](#i02875) · [Guard Kheb](#i02876) · [Guard Kovan](#i02877) · [Guard Lancel](#i02878) · [Guard Lorton](#i02879) · [Guard Mytin](#i02880) · [Guard Onto](#i02881) · [Guard Qanyl](#i02882) · [Guard Queztin](#i02883) · [Guard Rance](#i02884) · [Guard Ruan](#i02885) · [Guard Sintra](#i02886) · [Guard Sydl](#i02887) · [Guard Wextr](#i02888) · [Guard Xantar](#i02889) · [Guard Yeltin](#i02890) · [Isabella Cellus](#i02891) · [Jail Clerk Maryl](#i02892) · [Lartin](#i02893) · [Lislia Goldtune](#i02894) · [Lozani](#i02895) · [Lucky the Beggar](#i02896) · [Merchant Dominik](#i02897) · [Mistress Anna](#i02898) · [Ran Flamespinner](#i02899) · [Rodrick Marslett](#i02900) · [Tarn Visilin](#i02901) · [Tearon Bleanix](#i02902) · [Treasurer Lynn](#i02903) · [Xentil Herkanon](#i02904)

## I02905

**a prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/a_prisoner.lua)

NPC candidates 6054, 6043, 6045, 6126, 6053

**Inputs** · fenn kaedrick

Source text matches [T01683](../../zones/highkeep/t-highkeep.md#t01683). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02847

**Assistant Kiolna** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Assistant_Kiolna.lua)

NPC candidates 6057

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Assistant_Kiolna.lua#L4) Jaylin's, Kiolna, assistant, business, pleasure, assist, happy · request, greeting |
| event\_trade · 11 | H. K. 102 #12143 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Assistant_Kiolna.lua#L12) Next, check, serve, sorry, hope, nice • SummonItem Sealed Note #18936 |
| event\_trade · 14 | H.K. 106 #12193 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Assistant_Kiolna.lua#L15) Next, check, serve, sorry, hope, nice • SummonItem Emerald Shard #13323 • AddEXP 500 • GiveCash 0, 4, 5, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02848

**Bank Clerk Jaylin** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Bank_Clerk_Jaylin.lua)

NPC candidates 6059

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | H. K. 102 #12143 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Bank_Clerk_Jaylin.lua#L7) Next, check, serve, sorry, hope, nice • SummonItem Sealed Note #18936 |
| event\_trade · 9 | H.K. 106 #12193 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Bank_Clerk_Jaylin.lua#L10) Next, check, serve, sorry, hope, nice • SummonItem Emerald Shard #13323 • AddEXP 500 • GiveCash 0, 4, 5, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02849

**Captain Bosec** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Bosec.lua)

NPC candidates 6034

**Inputs** · hail / goblin / pickclaw

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Bosec.lua#L7) \[goblins\] · Captain, Bosec, Highpass, getting, goblins, officer, charge, patrol |
| event\_say · 8 | e.message:findi("goblin") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Bosec.lua#L9) \[Pickclaw\] · Pickclaw, Clan, exterminate, themselves, creatures, annoying, gladly · trade |
| event\_say · 10 | e.message:findi("pickclaw") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Bosec.lua#L11) Carson, During, Work, Pickclaw, construction, infestation, temporarily, completely, beneath |
| event\_trade · 19 | Left Goblin Ear #13790 + Left Goblin Ear #13790 + Left Goblin Ear #13790 + Left Goblin Ear #13790 |  |
| event\_trade · 21 | Left Goblin Ear #13790 + Left Goblin Ear #13790 + Left Goblin Ear #13790 |  |
| event\_trade · 23 | Left Goblin Ear #13790 + Left Goblin Ear #13790 |  |
| event\_trade · 25 | Left Goblin Ear #13790 |  |
| event\_trade · - | — | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Bosec.lua#L30) really, extra, done · gratitude |
| event\_trade · - | — | Faction Highpass Guards #332 2 |
| event\_trade · - | — | Faction Carson McCabe #329 1 |
| event\_trade · - | — | Faction Merchants of Highpass #331 1 |
| event\_trade · - | — | Faction Corrupt Qeynos Guards #230 1 |
| event\_trade · - | — | Faction The Freeport Militia #330 1 |
| event\_trade · - | — | AddEXP 30 |
| event\_trade · - | — | GiveCash 0, 0, math.random(1, 5), 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02850

**Captain Boshinko** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Boshinko.lua)

NPC candidates 6042

**Inputs** · hail / bounty hunter you requested / reputation / about the job \| like to know more / about the job / like to know more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Boshinko.lua#L8) \[bounty hunter I requested\] · requested, stranger, bounty, hunter · greeting, question |
| event\_say · 9 | e.message:findi("bounty hunter you requested") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Boshinko.lua#L10) \[reputation\] · reputation, precedes, waiting, ages |
| event\_say · 11 | e.message:findi("reputation") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Boshinko.lua#L12) \[like to hear about the job\] · Nevertheless, yourself, guessed, someone, little, humor · question · variable |
| event\_say · 13 | (e.message:findi("about the job") or e.message:findi("like to know more")) and fac \> 5 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Boshinko.lua#L14) Karana, Leave, respected, presence, bandits, legs · standing |
| event\_say · 15 | (e.message:findi("about the job") or e.message:findi("like to know more")) and fac == 5 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Boshinko.lua#L16) Highhold, Karana, gatehouse, assisted, bandits, guards, blade · standing |
| event\_say · 17 | e.message:findi("about the job") and fac \< 5 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Boshinko.lua#L18) \[like to know more\] · Bronin, Higginsbot, disemboweled, obtaining, bloodied, halfling, prisoner · question |
| event\_say · 19 | e.message:findi("like to know more") and fac \< 5 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Boshinko.lua#L20) Rivervale, obviously, halfling, escapes, bounty, little · request, hunt, directions, trade, conflict • SummonItem Bloody Shank #13110 |
| event\_trade · 29>30 | fac \< 5 → Halfling Head #13111 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Captain_Boshinko.lua#L31) disappointed, moving, reward, carry, done · gratitude, question · variable • Faction Highpass Guards #332 25 • Faction Carson McCabe #329 25 • Faction Merchants of Highpass #331 25 • Faction Corrupt Qeynos Guards #230 25 • Faction The Freeport Militia #330 25 • AddEXP 250 • GiveCash 20, 0, 0, 0 |
| event\_trade · 29>30>32 | fac \< 5 → Halfling Head #13111 → math.random(4) == 1 | SummonItem Scouts Blade #7321 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02851

**Dealer Maeline** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua)

NPC candidates 6183

**Inputs** · hail / deal / cash out \| roguepre / cash out

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 18 | (player:Class() == "Rogue") and qglobals\["roguepre"\] == nil and Gold-Leafed Urn #9446 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L20) \[deal you a hand / cash out\] · Guard, Kovan, High, Casino, Lepois, 1500, safekeeping, brought, credits, welcome, passes · greeting • AddEXP 10000 |
| event\_trade · 24 | (player:Class() ~= "Rogue") and Gold-Leafed Urn #9446 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L25) obviously, thieving, refuses, trouble, accept · standing, question |
| event\_trade · 26 | (player:Class() == "Rogue") and qglobals\["roguepre"\] ~= nil and Gold-Leafed Urn #9446 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L27) falling, it's |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_say · 34>36 | player:Class() == "Rogue" or player.GM → e.message:findi("hail") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L37) greeting · variable |
| event\_say · 34>38 | player:Class() == "Rogue" or player.GM → e.message:findi("deal") and urn == 1 and busy == 0 | [L40 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L40) several, sweeps, cards, hands, round • [L41 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L41) \[deal you a hand / cash out\] · gamble, rather, chips, you'd, cash · variable • set\_timer "busy", 10 \* 1000 |
| event\_say · 34>38>51>53 | player:Class() == "Rogue" or player.GM → e.message:findi("deal") and urn == 1 and busy == 0 → prize\_money == 1900 → rand \>= 50 | [L54 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L54) sweeps, cards, table • CastSpell 6095, player.ID • MovePC 6, -541.99, -38.02, -10.30, 388.2 |
| event\_say · 34>38>64>66 | player:Class() == "Rogue" or player.GM → e.message:findi("deal") and urn == 1 and busy == 0 → prize\_money == 2000 → rand \>= 50 | [L67 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L67) sweeps, cards, table • CastSpell 6095, player.ID • MovePC 6, -541.99, -38.02, -10.30, 388.2 |
| event\_say · 34>38>78>80 | player:Class() == "Rogue" or player.GM → e.message:findi("deal") and urn == 1 and busy == 0 → prize\_money \>= 2100 → rand \>= 50 | [L81 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L81) sweeps, cards, table • CastSpell 6095, player.ID • MovePC 6, -541.99, -38.02, -10.30, 388.2 |
| event\_say · 34>93 | player:Class() == "Rogue" or player.GM → e.message:findi("deal") and urn == 1 and busy == 1 | [L94 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L94) shuffling, shuffles, together, deftly, moment |
| event\_say · 34>95>96 | player:Class() == "Rogue" or player.GM → e.message:findi("cash out") and urn == 1 and qglobals\["roguepre"\] == nil → prize\_money \>= 1800 | [L97 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L97) Smuggler's, Camp, completing, unloaded, stolen, task • [L100 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L100) establishment, winnings, anytime, playing, thanks · gratitude · variable • set\_global "roguepre", "1", 5, "F" • GiveCash prize\_money, 0, 0, 0 |
| event\_say · 34>95>105 | player:Class() == "Rogue" or player.GM → e.message:findi("cash out") and urn == 1 and qglobals\["roguepre"\] == nil → prize\_money \< 1800 | [L107 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L107) playing, thanks · gratitude · variable • CastSpell 6095, player.ID • MovePC 6, -541.99, -38.02, -10.30, 388.2 |
| event\_say · 34>120 | player:Class() == "Rogue" or player.GM → e.message:findi("cash out") and urn == 0 | [L121 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Maeline.lua#L121) winnings, cash |
| event\_timer · 127 | e.timer == "busy" | stop\_timer "busy" |

## I02852

**Dealer Shonta** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Shonta.lua)

NPC candidates 6064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Dealer_Shonta.lua#L3) Maybe, platinum, hundred, minimum, copper, tables · greeting, trade · variable |

## I02853

**Fenn Kaedrick** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Fenn_Kaedrick.lua)

NPC candidates 6184

**Inputs** · hail / xentil herkanon \| FennKaedrick \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800 |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Fenn_Kaedrick.lua#L16) Highkeep, exterminator, brings, castle, nasty, rats · question |
| event\_say · 17 | e.message:findi("xentil herkanon") and qglobal(e, "FennKaedrick") == "1" | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Fenn_Kaedrick.lua#L18) Xentil, Herkanon, Circle, Unseen, Hands, Qeynos, Killing, Lartin, Grex, bodyguards, popularity, customers, decrease, bigwigs · question • unique\_spawn Xentil\_Herkanon · 6185, 0, 0, -258, -102, 4, 32 • unique\_spawn Lartin · 6186, 0, 0, -259, -78, 4, 0 • unique\_spawn Grex · 6187, 0, 0, -240, -78, 4, 0 • delete\_global "FennKaedrick" • stop\_timer "depop" • depop |
| event\_trade · 30 | Useless Token #12185 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Fenn_Kaedrick.lua#L31) \[Xentil Herkanon\] · Laren, Imagine, Xentil, Herkanon, Kelethin, assassinate, somewhere, betrayed, concerns, trained · request • set\_global "FennKaedrick", "1", 5, "M30" • AddEXP 2000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I02854

**Grex** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Grex.lua)

NPC candidates 6187

**Inputs** · hail

Source text matches [T01629](../../zones/highkeep/t-highkeep.md#t01629). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02855

**Guard Anleal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Anleal.lua)

NPC candidates 6011, 6130, 6163

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Anleal.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02856

**Guard Antilles** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Antilles.lua)

NPC candidates 6100, 6024, 6162

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Antilles.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02857

**Guard Bach** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Bach.lua)

NPC candidates 6081, 6114

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Bach.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02858

**Guard Bicker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Bicker.lua)

NPC candidates 6188

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Bicker.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02859

**Guard Blayle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Blayle.lua)

NPC candidates 6002

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Blayle.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02860

**Guard Bolton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Bolton.lua)

NPC candidates 6118, 6155, 6033

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Bolton.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02861

**Guard Bonner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Bonner.lua)

NPC candidates 6025, 6101

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Bonner.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02862

**Guard Chin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Chin.lua)

NPC candidates 6031

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Chin.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02863

**Guard Chopin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Chopin.lua)

NPC candidates 6090, 6164, 6125

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Chopin.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02864

**Guard Clyzen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Clyzen.lua)

NPC candidates 6026, 6102, 6161

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Clyzen.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02865

**Guard Diff** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Diff.lua)

NPC candidates 6085, 6145

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Diff.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02866

**Guard Dister** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Dister.lua)

NPC candidates 6165, 6122

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Dister.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02867

**Guard Drugan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Drugan.lua)

NPC candidates 6112, 6009

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Drugan.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02868

**Guard Duras** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Duras.lua)

NPC candidates 6006, 6110, 6151

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Duras.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02869

**Guard Dwight** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Dwight.lua)

NPC candidates 6160, 6012

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Dwight.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02870

**Guard Folton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Folton.lua)

NPC candidates 6003, 6105

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Folton.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02871

**Guard Gechop** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Gechop.lua)

NPC candidates 6023

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Gechop.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02872

**Guard Golgon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Golgon.lua)

NPC candidates 6001, 6107

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Golgon.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02873

**Guard Handy** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Handy.lua)

NPC candidates 6171, 6032

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Handy.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02874

**Guard Heltch** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Heltch.lua)

NPC candidates 6000, 6106

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Heltch.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02875

**Guard Jaxon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Jaxon.lua)

NPC candidates 6099, 6022

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Jaxon.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02876

**Guard Kheb** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Kheb.lua)

NPC candidates 6018, 6170

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Kheb.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02877

**Guard Kovan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Kovan.lua)

NPC candidates 6123

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Kovan.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02878

**Guard Lancel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Lancel.lua)

NPC candidates 6154, 6007

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Lancel.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02879

**Guard Lorton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Lorton.lua)

NPC candidates 6113

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Lorton.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02880

**Guard Mytin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Mytin.lua)

NPC candidates 6159, 6115, 6021

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Mytin.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02881

**Guard Onto** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Onto.lua)

NPC candidates 6030, 6127

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Onto.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02882

**Guard Qanyl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Qanyl.lua)

NPC candidates 6166, 6128, 6020

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Qanyl.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02883

**Guard Queztin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Queztin.lua)

NPC candidates 6148, 6027, 6103

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Queztin.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02884

**Guard Rance** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Rance.lua)

NPC candidates 6005, 6109, 6152

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Rance.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02885

**Guard Ruan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Ruan.lua)

NPC candidates 6129, 6004

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Ruan.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02886

**Guard Sintra** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Sintra.lua)

NPC candidates 6019, 6121

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Sintra.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02887

**Guard Sydl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Sydl.lua)

NPC candidates 6131, 6158, 6013

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Sydl.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02888

**Guard Wextr** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Wextr.lua)

NPC candidates 6177, 6108, 6083

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Wextr.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02889

**Guard Xantar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Xantar.lua)

NPC candidates 6178, 6117, 6079

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Xantar.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02890

**Guard Yeltin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Yeltin.lua)

NPC candidates 6104, 6084

**Inputs** · mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("mistress anna") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Guard_Yeltin.lua#L3) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02891

**Isabella Cellus** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Isabella_Cellus.lua)

NPC candidates 6092, 6082, 6167

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Isabella_Cellus.lua#L3) meet, nice · greeting · variable |
| event\_waypoint\_arrive · 8 | e.wp == 8 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Isabella_Cellus.lua#L9) alone, leave · standing, question |
| event\_waypoint\_arrive · 10 | e.wp == 9 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Isabella_Cellus.lua#L11) See source |
| event\_waypoint\_arrive · 12 | e.wp == 12 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Isabella_Cellus.lua#L13) following, stop |
| event\_waypoint\_arrive · 14 | e.wp == 16 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Isabella_Cellus.lua#L15) adore, place |

## I02892

**Jail Clerk Maryl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Jail_Clerk_Maryl.lua)

NPC candidates 6058

**Inputs** · hail / highpass lottery \| highkeep lottery / fenn kaedrick

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Jail_Clerk_Maryl.lua#L4) Highkeep, service, clerk, jail · greeting, question |
| event\_say · 5 | e.message:findi("highpass lottery") or e.message:findi("highkeep lottery") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Jail_Clerk_Maryl.lua#L6) Highpass, Lottery, Casino, Treasurer, Lynn, information, handles, season, ticket, every |
| event\_say · 7 | e.message:findi("fenn kaedrick") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Jail_Clerk_Maryl.lua#L8) carcass, dungeon, anyone, bailed, bloody · standing, question |
| event\_trade · 15 | Sealed Note #18935 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Jail_Clerk_Maryl.lua#L16) Rivervale, Kaladim, Bronin, satisfied, appears, believe, belongs, combine · directions • SummonItem Cracked Emerald #17927 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02893

**Lartin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lartin.lua)

NPC candidates 6186

**Inputs** · hail

Source text matches [T01669](../../zones/highkeep/t-highkeep.md#t01669). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02894

**Lislia Goldtune** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lislia_Goldtune.lua)

NPC candidates 6036

**Inputs** · hail / interested \| deliver \| freeport \| qeynos / mail \| deliver \| freeport \| qeynos / freeport / qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lislia_Goldtune.lua#L4) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 5 | e.message:findi("interested") or (e.message:findi("deliver") and not e.message:findi("freeport") and not e.message:findi("qeynos")) | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lislia_Goldtune.lua#L6) \[deliver / to Freeport / to Qeynos\] · Freeport, Qeynos, messages, deliver, mail · request, directions, question |
| event\_say · 7 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("freeport") and not e.message:findi("qeynos") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lislia_Goldtune.lua#L8) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 9 | e.message:findi("freeport") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lislia_Goldtune.lua#L10) Ton, Twostring, compensate, trouble, guild, pouch, bard · request, directions • SummonItem Pouch of Mail (Freeport) #18164 |
| event\_say · 12 | e.message:findi("qeynos") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lislia_Goldtune.lua#L13) Tralyn, Marsinger, compensate, trouble, letter, guild, bard · request, directions • SummonItem Bardic Letter (Qeynos) #18154 |
| event\_trade · 21 | Pouch of Mail (Highpass) #18152 or Pouch of Mail (Highpass) #18156 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lislia_Goldtune.lua#L22) interested, noteworthy, troubles, service, done · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 1550 • GiveCash 0, 0, eq.ChooseRandom(8,9,10,11,12), 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02895

**Lozani** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lozani.lua)

NPC candidates 6029

**Inputs** · hail / orc oracles / oracle scroll / apprentice cantrips

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lozani.lua#L7) \[orc oracles\] · Lozani, Scribe, Supreme, Eldritch, Collective, Library, Mechanimagica, Anon, Crushbone, Kerra, Ridge, Better, knowledge, languages · greeting |
| event\_say · 8 | e.message:findi("orc oracles") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lozani.lua#L9) \[oracle scrolls / apprentice cantrips\] · Heard, Argh, Gemchopper, interrogating, rat-carcass, apprentice, beginning, cantrips · question |
| event\_say · 10 | e.message:findi("oracle scroll") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lozani.lua#L11) Orc, Mere, Nothing, illegible, decipher, scrolls, oracle, shaman · request, trade, question |
| event\_say · 12 | e.message:findi("apprentice cantrips") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lozani.lua#L13) Orc, Child's, Sometimes, Nothing, apprentice, necromancy, difficult, illegible, knowledge · request |
| event\_trade · 28 | Illegible Scroll #13225 + gold 4 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lozani.lua#L29) Hmmm, Aha, getting, spell, fine, gold, hope · trade • SummonItem pool Spell: Bone Walk #15351 \| Spell: Cure Blindness #15212 \| Spell: Spirit Sight #15079 \| Spell: Tainted Breath #15277 • Faction Gem Choppers #255 5 • Faction King Ak\`Anon #333 5 • Faction Merchants of Ak\`Anon #288 5 • Faction Dark Reflection #238 -5 • Faction The Dead #239 -5 • AddEXP 100 |
| event\_trade · 38 | offered\_item(e.trade, 13225) | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lozani.lua#L39) Sheesh, illegible, scroll, four, gold · trade |
| event\_trade · 40 | Illegible Cantrip #13845 + Illegible Cantrip #13845 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lozani.lua#L41) winning, honors, spell • SummonItem pool Spell: Bone Walk #15351 \| Spell: Cure Blindness #15212 \| Spell: Spirit Sight #15079 \| Spell: Tainted Breath #15277 • Faction Gem Choppers #255 5 • Faction King Ak\`Anon #333 5 • Faction Merchants of Ak\`Anon #288 5 • Faction Dark Reflection #238 -5 • Faction The Dead #239 -5 • AddEXP 100 |
| event\_trade · 50 | offered\_item(e.trade, 13845) | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lozani.lua#L51) illegible, cantrips |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02896

**Lucky the Beggar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Lucky_the_Beggar.lua)

NPC candidates 6157, 6010

**Inputs** · mistress anna

Source text matches [T01672](../../zones/highkeep/t-highkeep.md#t01672). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02897

**Merchant Dominik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Merchant_Dominik.lua)

NPC candidates 6050

**Inputs** · mistress anna

Source text matches [T01673](../../zones/highkeep/t-highkeep.md#t01673). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02898

**Mistress Anna** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Mistress_Anna.lua)

NPC candidates 6068

**Inputs** · hail / carson mccabe / who is lady mccabe / highpass hussy / princess lenya / sent by someone else / working for lady mccabe

Source text matches [T01674](../../zones/highkeep/t-highkeep.md#t01674). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02899

**Ran Flamespinner** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Ran_Flamespinner.lua)

NPC candidates 6066

**Inputs** · hail / testament of vanear

Source text matches [T01677](../../zones/highkeep/t-highkeep.md#t01677). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02900

**Rodrick Marslett** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Rodrick_Marslett.lua)

NPC candidates 6056

**Inputs** · hail / teir'dal / guard / fenn kaedrick

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Rodrick_Marslett.lua#L3) \[guard / Teir'Dal\] · Oooh, Teir, Dal, teir'dal, guard · greeting |
| event\_say · 4 | e.message:findi("teir'dal") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Rodrick_Marslett.lua#L5) Teir, Dal, Highpass, torturers, teir'dal, elves, call, dark |
| event\_say · 6 | e.message:findi("guard") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Rodrick_Marslett.lua#L7) Leave, operating, shackle, strap, table, cage · standing, question |
| event\_say · 8 | e.message:findi("fenn kaedrick") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Rodrick_Marslett.lua#L9) Fenn, Kaedrick, Lady, Teir, Dal, searching, teir'dal, minutes, operate, planned · standing, question • unique\_spawn Fenn\_Kaedrick · 6184, 0, 0, -87, 2, 66, 256 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02901

**Tarn Visilin** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Tarn_Visilin.lua)

NPC candidates 6061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Coin of Tash #10790 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Tarn_Visilin.lua#L6) Coin, Tash, Mizn, Mar, Library, Neriak, enhancement, enhanced, further, basic, n'mar · trade • SummonItem Glowing Coin of Tash #10791 • Faction Temple Of Sol Ro #5029 10 • Faction Shadowed Men #416 -10 • AddEXP 1000 |
| event\_trade · 12 | Glamour Stone #10086 + gold 50 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Tarn_Visilin.lua#L13) Glamour, Stone, Golden, Rod, enchanted, temple, fully • SummonItem Glowing Glamour Stone #10087 |
| event\_trade · 16 | Bloodstone #10019 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Tarn_Visilin.lua#L17) Sultin, gloves, sent • SummonItem Gleaming Gloves #2355 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02902

**Tearon Bleanix** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Tearon_Bleanix.lua)

NPC candidates 6078

**Inputs** · hail / princess lenya thex / all is not bright above the clouds

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Tearon_Bleanix.lua#L6) Beware, Teir, Dal, Highkeep, teir'dal, halls, walk · warning |
| event\_say · 7 | e.message:findi("princess lenya thex") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Tearon_Bleanix.lua#L8) Princess, Lenya, Thex, Royal, Majesty, King, Tearis, Felwithe, Qeynos, Carson, kidnapped, daughter, governor, believe |
| event\_say · 9>10 | e.message:findi("all is not bright above the clouds") → fac \< 4 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Tearon_Bleanix.lua#L11) Taken, Seek, Highpass, Ask, Princess, Show, Become, allegiance, return, hussy, knows, place · request, directions • SummonItem Tearon's Bracer #13108 |
| event\_say · 9>14 | e.message:findi("all is not bright above the clouds") → otherwise | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Tearon_Bleanix.lua#L15) Paladins, Tunare, conversation, furthered, service |
| event\_trade · 23 | Highkeep Royal Suite #12267 + Royal Amulet of Thex #13109 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Tearon_Bleanix.lua#L24) Peace, Silent, Watch, Shield, Protect, Felwithe, hold, rest • SummonItem Silent Watch Shield #9312 • Faction Anti-mage #5001 10 • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • AddEXP 2000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02903

**Treasurer Lynn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Treasurer_Lynn.lua)

NPC candidates 6077

**Inputs** · hail / highpass lottery \| highkeep lottery / last season

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Treasurer_Lynn.lua#L4) Highkeep, Norrath, greatest, welcome, casino, second, floor · directions, greeting |
| event\_say · 5 | e.message:findi("highpass lottery") or e.message:findi("highkeep lottery") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Treasurer_Lynn.lua#L6) \[last season's winner\] · Interested, Highkeep, 16568, counterfeit, season's, holding, winning, afraid · question |
| event\_say · 7 | e.message:findi("last season") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Treasurer_Lynn.lua#L8) Last, merchant, season's, sources, winner, goods |
| event\_trade · 15 | Lottery Ticket # 15600 #12261 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Treasurer_Lynn.lua#L16) Remember, gambled, copper, earned, reward, runner · gratitude, trade • AddEXP 500 • GiveCash 16, 11, 10, 0 |
| event\_trade · 20 | Lottery Ticket # 16568 #12266 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Treasurer_Lynn.lua#L21) Congratulations, Highkeep, season's, lottery, winner, floor, royal · directions • SummonItem Highkeep Royal Suite #12267 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02904

**Xentil Herkanon** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highkeep/Xentil_Herkanon.lua)

NPC candidates 6185

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | signal Lartin · 6186, 0 |
| event\_death\_complete · - | — | signal Grex · 6187, 0 |
| event\_death\_complete · - | — | stop\_timer "depop" |
| event\_timer · 17 | e.timer == "depop" | signal Lartin · 6186, 0 • signal Grex · 6187, 0 • depop |

