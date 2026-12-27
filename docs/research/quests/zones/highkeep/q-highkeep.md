# High Keep · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a prisoner](#q01833) · [Bank Clerk Jaylin](#q01773) · [Captain Bosec](#q01774) · [Captain Boshinko](#q01775) · [Carson McCabe](#q01776) · [Dealer Shonta](#q01777) · [Fenn Kaedrick](#q01778) · [Grex](#q01779) · [Guard Anleal](#q01780) · [Guard Antilles](#q01781) · [Guard Bach](#q01782) · [Guard Bicker](#q01783) · [Guard Blayle](#q01784) · [Guard Bolton](#q01785) · [Guard Bonner](#q01786) · [Guard Chin](#q01787) · [Guard Chopin](#q01788) · [Guard Clyzen](#q01789) · [Guard Diff](#q01790) · [Guard Dister](#q01791) · [Guard Drugan](#q01792) · [Guard Duras](#q01793) · [Guard Dwight](#q01794) · [Guard Folton](#q01795) · [Guard Gechop](#q01796) · [Guard Golgon](#q01797) · [Guard Handy](#q01798) · [Guard Heltch](#q01799) · [Guard Jaxon](#q01800) · [Guard Kheb](#q01801) · [Guard Kovan](#q01802) · [Guard Lancel](#q01803) · [Guard Lorton](#q01804) · [Guard Mytin](#q01805) · [Guard Onto](#q01806) · [Guard Qanyl](#q01807) · [Guard Queztin](#q01808) · [Guard Rance](#q01809) · [Guard Ruan](#q01810) · [Guard Sintra](#q01811) · [Guard Sydl](#q01812) · [Guard Wextr](#q01813) · [Guard Xantar](#q01814) · [Guard Yeltin](#q01815) · [Isabella Cellus](#q01816) · [Jail Clerk Maryl](#q01817) · [Lady McCabe](#q01818) · [Lartin](#q01819) · [Lislia Goldtune](#q01820) · [Lozani](#q01821) · [Lucky the Beggar](#q01822) · [Merchant Dominik](#q01823) · [Mistress Anna](#q01824) · [Princess Lenia](#q01825) · [Princess Lenya](#q01772) · [Princess Lenya](#q01826) · [Ran Flamespinner](#q01827) · [Rodrick Marslett](#q01828) · [Tarn Visilin](#q01829) · [Tearon Bleanix](#q01830) · [Treasurer Lynn](#q01831) · [Xentil Herkanon](#q01832)

## Q01833

**a prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/a_prisoner.lua)

NPC candidates 6053

**Inputs** · fenn kaedrick

Source text matches [T01683](../../zones/highkeep/t-highkeep.md#t01683). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01773

**Bank Clerk Jaylin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Bank_Clerk_Jaylin.lua)

NPC candidates 6059

**Inputs** · hail

Source text matches [T01623](../../zones/highkeep/t-highkeep.md#t01623). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01774

**Captain Bosec** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua)

NPC candidates 6034

**Inputs** · hail / goblin / pickclaw / who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -350 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L4) \[goblins\] · Captain, Bosec, Highpass, getting, goblins, officer, charge, patrol |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("goblin") → player:GetFactionValue(NPC) \>= -350 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L10) \[Pickclaw\] · Pickclaw, Clan, exterminate, themselves, creatures, annoying, gladly · trade |
| event\_say · 8>11 | e.message:findi("goblin") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("pickclaw") → player:GetFactionValue(NPC) \>= -350 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L16) Carson, During, Work, Pickclaw, construction, infestation, temporarily, completely, beneath |
| event\_say · 14>17 | e.message:findi("pickclaw") → otherwise | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20 | e.message:findi("who.\* mistress anna") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L21) Mistress, Aptly, Highpass, Carson, Lady, frequently, beautiful, everyone, speaking, traveled · question |
| event\_say · 22 | e.message:findi("who.\* carson") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L23) Carson, Highpass, Hold, Sean, established, community, father, mccabe, ruler |
| event\_say · 24 | e.message:findi("who.\* lady mccabe") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L25) Erudin, Carson, amazement, beautiful, stunning, gardens, missing |
| event\_say · 26 | e.message:findi("karana") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L27) Karana, Highpass, entrance, western, trying, leave · standing |
| event\_say · 28 | e.message:findi("prison") or e.message:findi("jail") or e.message:findi("dungeon") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L29) High, released, visitors, dungeon, located, someone |
| event\_say · 30 | e.message:findi("sleep") or e.message:findi("inn") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L31) Golden, Rooster, comfortable, expensive, innkeeper, looking, choice · directions |
| event\_say · 32 | e.message:findi("tavern") or e.message:findi("bar") | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L33) endless, kitchen, outside, inside, places · trade |
| event\_say · 34 | e.message:findi("freeport") | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L35) Freeport, Commonlands, plan |
| event\_say · 36 | e.message:findi("bank") or e.message:findi("vault") | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L37) Inside, safekeeping, guestrooms, dungeon, beyond, wander |
| event\_say · 38 | e.message:findi("tehafer") | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L39) Commander, Tehafer, Highpass, Watch, High, Imagine, operations, alongside, entrance, oversees, paladin |
| event\_say · 40 | e.message:findi("common") | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L41) Exit, Highpass, Commonlands, activity, entrance, increase, careful, eastern · warning |
| event\_say · 42 | e.message:findi("guild") | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L43) Guilds, Highpass, Watch, officers, afraid, ranks, speak, join · question |
| event\_say · 44 | e.message:findi("officer") | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L45) Highpass, Watch, Captain, Bosec, High, Guard, Ashlan, East, Gate, Orben, West, Above, Commander, Tehafer · directions |
| event\_say · 46 | e.message:findi("where.\* carson") | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L47) Carson, High, chambers, visitors, resides, levels, mccabe |
| event\_say · 48 | e.message:findi("where.\* lady mccabe") | [L49 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L49) High, chambers, highest, assume, levels, royal |
| event\_say · 50 | e.message:findi("where.\* mistress anna") | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L51) Highpass, somewhere, passing, richest, guess, noble |
| event\_trade · 59 | Left Goblin Ear #13790 + Left Goblin Ear #13790 + Left Goblin Ear #13790 + Left Goblin Ear #13790 |  |
| event\_trade · 61 | Left Goblin Ear #13790 + Left Goblin Ear #13790 + Left Goblin Ear #13790 |  |
| event\_trade · 63 | Left Goblin Ear #13790 + Left Goblin Ear #13790 |  |
| event\_trade · 65 | Left Goblin Ear #13790 |  |
| event\_trade · 69>70 | ear \> 0 → player:GetFactionValue(NPC) \>= -350 | [L72 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L72) really, extra, done · gratitude • Faction Highpass Guards #332 2 • Faction Carson McCabe #329 1 • Faction Merchants of Highpass #331 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward none · XP 2500 · coin math.random(0,5)c math.random(0,5)s math.random(0,5)g 0p |
| event\_trade · 69>87 | ear \> 0 → otherwise | [L88 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Bosec.lua#L88) beings |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01775

**Captain Boshinko** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Captain_Boshinko.lua)

NPC candidates 6042

**Inputs** · hail / bounty hunter you requested / reputation / about the job \| like to know more / about the job / like to know more

Source text matches [T01625](../../zones/highkeep/t-highkeep.md#t01625). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01776

**Carson McCabe** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Carson_McCabe.lua)

NPC candidates 6181

**Inputs** · hail

Source text matches [T01626](../../zones/highkeep/t-highkeep.md#t01626). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01777

**Dealer Shonta** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Dealer_Shonta.lua)

NPC candidates 6064

**Inputs** · hail

Source text matches [T01627](../../zones/highkeep/t-highkeep.md#t01627). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01778

**Fenn Kaedrick** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Fenn_Kaedrick.lua)

NPC candidates 6184

**Inputs** · hail / scout \| laren / xentil

Source text matches [T01628](../../zones/highkeep/t-highkeep.md#t01628). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01779

**Grex** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Grex.lua)

NPC candidates 6187

**Inputs** · hail

Source text matches [T01629](../../zones/highkeep/t-highkeep.md#t01629). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01780

**Guard Anleal** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Anleal.lua)

NPC candidates 6163

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01630](../../zones/highkeep/t-highkeep.md#t01630). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01781

**Guard Antilles** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Antilles.lua)

NPC candidates 6162

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01631](../../zones/highkeep/t-highkeep.md#t01631). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01782

**Guard Bach** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Bach.lua)

NPC candidates 6114

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01632](../../zones/highkeep/t-highkeep.md#t01632). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01783

**Guard Bicker** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Bicker.lua)

NPC candidates 6188

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01633](../../zones/highkeep/t-highkeep.md#t01633). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01784

**Guard Blayle** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Blayle.lua)

NPC candidates 6002

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01634](../../zones/highkeep/t-highkeep.md#t01634). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01785

**Guard Bolton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Bolton.lua)

NPC candidates 6155

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01635](../../zones/highkeep/t-highkeep.md#t01635). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01786

**Guard Bonner** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Bonner.lua)

NPC candidates 6101

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01636](../../zones/highkeep/t-highkeep.md#t01636). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01787

**Guard Chin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Chin.lua)

NPC candidates 6031

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01637](../../zones/highkeep/t-highkeep.md#t01637). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01788

**Guard Chopin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Chopin.lua)

NPC candidates 6164

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01638](../../zones/highkeep/t-highkeep.md#t01638). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01789

**Guard Clyzen** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Clyzen.lua)

NPC candidates 6161

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01639](../../zones/highkeep/t-highkeep.md#t01639). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01790

**Guard Diff** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Diff.lua)

NPC candidates 6145

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01640](../../zones/highkeep/t-highkeep.md#t01640). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01791

**Guard Dister** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Dister.lua)

NPC candidates 6165

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01641](../../zones/highkeep/t-highkeep.md#t01641). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01792

**Guard Drugan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Drugan.lua)

NPC candidates 6112

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01642](../../zones/highkeep/t-highkeep.md#t01642). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01793

**Guard Duras** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Duras.lua)

NPC candidates 6151

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01643](../../zones/highkeep/t-highkeep.md#t01643). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01794

**Guard Dwight** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Dwight.lua)

NPC candidates 6160

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01644](../../zones/highkeep/t-highkeep.md#t01644). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01795

**Guard Folton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Folton.lua)

NPC candidates 6105

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01645](../../zones/highkeep/t-highkeep.md#t01645). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01796

**Guard Gechop** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Gechop.lua)

NPC candidates 6023

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01646](../../zones/highkeep/t-highkeep.md#t01646). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01797

**Guard Golgon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Golgon.lua)

NPC candidates 6107

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01647](../../zones/highkeep/t-highkeep.md#t01647). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01798

**Guard Handy** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Handy.lua)

NPC candidates 6171

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01648](../../zones/highkeep/t-highkeep.md#t01648). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01799

**Guard Heltch** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Heltch.lua)

NPC candidates 6106

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01649](../../zones/highkeep/t-highkeep.md#t01649). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01800

**Guard Jaxon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Jaxon.lua)

NPC candidates 6099

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01650](../../zones/highkeep/t-highkeep.md#t01650). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01801

**Guard Kheb** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Kheb.lua)

NPC candidates 6170

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01651](../../zones/highkeep/t-highkeep.md#t01651). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01802

**Guard Kovan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Kovan.lua)

NPC candidates 6123

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01652](../../zones/highkeep/t-highkeep.md#t01652). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01803

**Guard Lancel** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Lancel.lua)

NPC candidates 6154

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01653](../../zones/highkeep/t-highkeep.md#t01653). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01804

**Guard Lorton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Lorton.lua)

NPC candidates 6113

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01654](../../zones/highkeep/t-highkeep.md#t01654). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01805

**Guard Mytin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Mytin.lua)

NPC candidates 6159

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01655](../../zones/highkeep/t-highkeep.md#t01655). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01806

**Guard Onto** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Onto.lua)

NPC candidates 6127

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01656](../../zones/highkeep/t-highkeep.md#t01656). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01807

**Guard Qanyl** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Qanyl.lua)

NPC candidates 6166

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01657](../../zones/highkeep/t-highkeep.md#t01657). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01808

**Guard Queztin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Queztin.lua)

NPC candidates 6179

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01658](../../zones/highkeep/t-highkeep.md#t01658). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01809

**Guard Rance** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Rance.lua)

NPC candidates 6152

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01659](../../zones/highkeep/t-highkeep.md#t01659). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01810

**Guard Ruan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Ruan.lua)

NPC candidates 6129

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01660](../../zones/highkeep/t-highkeep.md#t01660). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01811

**Guard Sintra** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Sintra.lua)

NPC candidates 6121

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01661](../../zones/highkeep/t-highkeep.md#t01661). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01812

**Guard Sydl** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Sydl.lua)

NPC candidates 6158

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01662](../../zones/highkeep/t-highkeep.md#t01662). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01813

**Guard Wextr** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Wextr.lua)

NPC candidates 6177

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01663](../../zones/highkeep/t-highkeep.md#t01663). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01814

**Guard Xantar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Xantar.lua)

NPC candidates 6178

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01664](../../zones/highkeep/t-highkeep.md#t01664). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01815

**Guard Yeltin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Guard_Yeltin.lua)

NPC candidates 6104

**Inputs** · who.\* mistress anna / who.\* carson / who.\* lady mccabe / karana / prison \| jail \| dungeon / sleep \| inn / tavern \| bar / freeport / bank \| vault / bosec / tehafer / common / guild / officer / where.\* carson / where.\* lady mccabe / where.\* mistress anna

Source text matches [T01665](../../zones/highkeep/t-highkeep.md#t01665). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01816

**Isabella Cellus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Isabella_Cellus.lua)

NPC candidates 6167

**Inputs** · hail

Source text matches [T01666](../../zones/highkeep/t-highkeep.md#t01666). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01817

**Jail Clerk Maryl** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Jail_Clerk_Maryl.lua)

NPC candidates 6058

**Inputs** · hail / lottery / fenn kaedrick

Source text matches [T01667](../../zones/highkeep/t-highkeep.md#t01667). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01818

**Lady McCabe** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Lady_McCabe.lua)

NPC candidates 6067

**Inputs** · hail / carson / anna / are you / staff

Source text matches [T01668](../../zones/highkeep/t-highkeep.md#t01668). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01819

**Lartin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Lartin.lua)

NPC candidates 6186

**Inputs** · hail

Source text matches [T01669](../../zones/highkeep/t-highkeep.md#t01669). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01820

**Lislia Goldtune** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Lislia_Goldtune.lua)

NPC candidates 6036

**Inputs** · hail / mail / interested / freeport / qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Lislia_Goldtune.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Lislia_Goldtune.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Lislia_Goldtune.lua#L9) \[Freeport / Qeynos\] · Freeport, Qeynos, messages, deliver, mail · request, directions, question |
| event\_say · 10 | e.message:findi("freeport") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Lislia_Goldtune.lua#L11) Ton, Twostring, compensate, trouble, guild, pouch, bard · request, directions • SummonCursorItem A Pouch of Mail (Freeport) #18164 |
| event\_say · 13 | e.message:findi("qeynos") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Lislia_Goldtune.lua#L14) Eve, Marsinger, Qeynos, compensate, troubles, guild, pouch, bard · request, directions • SummonCursorItem A Pouch of Mail (Qeynos) #18165 |
| event\_trade · 22 | A Pouch of Mail (Highpass) #18152 or A Pouch of Mail (Highpass) #18156 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Lislia_Goldtune.lua#L23) interested, noteworthy, troubles, service, done · request, trade • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward none · XP 300 · coin 0c 0s math.random(1,6)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01821

**Lozani** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Lozani.lua)

NPC candidates 6029

**Inputs** · hail / orc oracles / oracle scroll / apprentice cantrips

Source text matches [T01671](../../zones/highkeep/t-highkeep.md#t01671). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01822

**Lucky the Beggar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Lucky_the_Beggar.lua)

NPC candidates 6157

**Inputs** · mistress anna

Source text matches [T01672](../../zones/highkeep/t-highkeep.md#t01672). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01823

**Merchant Dominik** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Merchant_Dominik.lua)

NPC candidates 6050

**Inputs** · mistress anna

Source text matches [T01673](../../zones/highkeep/t-highkeep.md#t01673). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01824

**Mistress Anna** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Mistress_Anna.lua)

NPC candidates 6068

**Inputs** · hail / carson mccabe / who is lady mccabe / highpass hussy / princess lenya / sent by someone else / working for lady mccabe

Source text matches [T01674](../../zones/highkeep/t-highkeep.md#t01674). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01825

**Princess Lenia** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Princess_Lenia.lua)

NPC candidates 6172

**Inputs** · hail

Source text matches [T01675](../../zones/highkeep/t-highkeep.md#t01675). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01772

**Princess Lenya** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/%23Princess_Lenya.lua)

NPC candidates 6572

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "visit", 150000 |
| event\_timer · 6 | e.timer == "visit" | depop |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/%23Princess_Lenya.lua#L13) Princess, Lenya, Thex, acquaintance, honored, common, often, speak · greeting |
| event\_trade · 20 | Royal Amulet of Thex #13109 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/%23Princess_Lenya.lua#L21) Royal, Amulet, Thex, Teir, Dal, Qeynos, Tolon, Nurbyte, Traveler's, Inn, continuing, formidable, torturers, teir'dal · request, directions • Faction Clerics of Tunare #226 25 • Faction King Tearis Thex #279 25 • Faction Anti-mage #5002 25 • QuestReward Sealed Letter #18841 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01826

**Princess Lenya** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Princess_Lenya.lua)

NPC candidates 6572

**Inputs** · hail / highpass guard

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_timer · 2 | e.timer == "lenyadepop" | depop\_with\_timer |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Princess_Lenya.lua#L9) Highpass, Guard, little, short · question |
| event\_say · 10 | e.message:findi("highpass guard") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Princess_Lenya.lua#L11) business, course, cell, puny · question |
| event\_trade · 18 | Tearons Bracer #13108 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Princess_Lenya.lua#L19) Silent, Watch, accepting, unlocking, anyone, bracer, member · gratitude, standing • Faction Clerics of Tunare #226 25 • Faction King Tearis Thex #279 25 • Faction Anti-mage #5002 25 • QuestReward Tearon's Bracer #13112 · XP 0 · coin 0c 0s 0g 0p • set\_timer "lenyadepop", 150000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01827

**Ran Flamespinner** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Ran_Flamespinner.lua)

NPC candidates 6066

**Inputs** · hail / testament of vanear

Source text matches [T01677](../../zones/highkeep/t-highkeep.md#t01677). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01828

**Rodrick Marslett** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Rodrick_Marslett.lua)

NPC candidates 6056

**Inputs** · hail / teir.\*dal / not a guard / fenn / princess / lady mccabe / carson mccabe

Source text matches [T01678](../../zones/highkeep/t-highkeep.md#t01678). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01829

**Tarn Visilin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tarn_Visilin.lua)

NPC candidates 6061

**Inputs** · hail

Source text matches [T01679](../../zones/highkeep/t-highkeep.md#t01679). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01830

**Tearon Bleanix** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua)

NPC candidates 6078, 6578

**Inputs** · hail / I am not a citizen / appalling / princess / all is not bright above the clouds / become a hero

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua#L5) Highpass, citizen · greeting, question |
| event\_say · 6 | e.message:findi("I am not a citizen") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua#L7) Nor, appalling, city's, greed, love · directions, question |
| event\_say · 8 | e.message:findi("appalling") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua#L9) Neriak, people's, princess, trouble, search, second |
| event\_say · 10 | e.message:findi("princess") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua#L11) Princess, Lenya, Thex, Royal, Majesty, King, Tearis, Felwithe, Qeynos, Carson, kidnapped, daughter, governor, believe |
| event\_say · 12>13 | e.message:findi("all is not bright above the clouds") → player:GetFactionValue(NPC) \>= 500 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua#L14) Taken, Seek, Highpass, Ask, Princess, Show, Become, allegiance, return, hussy, knows, place · request, directions • SummonCursorItem Tearons Bracer #13108 |
| event\_say · 12>16 | e.message:findi("all is not bright above the clouds") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua#L17) Paladins, Tunare, conversation, furthered, service |
| event\_say · 12>18 | e.message:findi("all is not bright above the clouds") → otherwise | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua#L19) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_say · 21>22 | e.message:findi("become a hero") → fac \< 4 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua#L23) Elite, Guard, Bracer, Princess, Lenya, Koada'dal, started, friend, making, return, let's · request, directions, standing • SummonCursorItem Tearons Bracer #13108 |
| event\_say · 21>25 | e.message:findi("become a hero") → otherwise | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua#L26) Paladins, Tunare, conversation, furthered, service |
| event\_trade · 34 | Highkeep Royal Suite #12267 + Royal Amulet of Thex #13109 | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua#L35) Peace, Silent, Watch, Shield, Protect, Felwithe, hold, rest • Faction Clerics of Tunare #226 25 • Faction King Tearis Thex #279 25 • Faction Anti-mage #5002 18 • QuestReward Silent Watch Shield #9312 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · 42 | Tearon's Bracer #13112 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Tearon_Bleanix.lua#L43) King, Tearis, Thex, princess, amulet, beggar, friend, thanks · gratitude • Faction Clerics of Tunare #226 25 • Faction King Tearis Thex #279 25 • Faction Anti-mage #5002 25 • QuestReward Royal Amulet of Thex #13109 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn #Princess\_Lenya · 6573, 0, 0, 52.0, 13.0, 3.70, 161 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01831

**Treasurer Lynn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Treasurer_Lynn.lua)

NPC candidates 6077

**Inputs** · hail / lottery / last season

Source text matches [T01681](../../zones/highkeep/t-highkeep.md#t01681). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01832

**Xentil Herkanon** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highkeep/Xentil_Herkanon.lua)

NPC candidates 6185

Source text matches [T01682](../../zones/highkeep/t-highkeep.md#t01682). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

