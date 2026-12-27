# The Feerrott · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Annaelia Wylassi](#t00930) · [Aqaar Aluram](#t00931) · [Drizda Tunesinger](#t00932) · [Eleann Morkul](#t00933) · [Innkeep Gub](#t00934) · [Innkeep Morpa](#t00935) · [Klob Pulp](#t00936) · [Oknoggin Stonesmacker](#t00937) · [Roror](#t00938) · [Scout Ahlikal](#t00928) · [Scout Ahlikal](#t00939) · [Spanner Scrapsnatcher](#t00940) · [The Spirit of Decay](#t00929) · [Yekan the Weaver](#t00941)

## T00930

**Annaelia Wylassi** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Annaelia_Wylassi.lua)

NPC candidates 47154

**Inputs** · hail / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Annaelia_Wylassi.lua#L5) \[interested\] · Funny, Quite, concentration, interested, unearthed, probably, resonate · greeting |
| event\_say · 6 | e.message:findi("interested") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Annaelia_Wylassi.lua#L7) necromancer, interested, collapsed, reanimate, structure · request, conflict, question |
| event\_trade · 14 | Human Blood #22514 + Jade Inlaid Coffin #17355 + Vial of Clear Mana #10252 + Essence Emerald #9963 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Annaelia_Wylassi.lua#L15) Streams, Annaelia, Worthless, Grah, reanimation, surround, annoyed, happens, nothing · question • QuestReward Resonant Bone Chips #7984 · XP 60000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00931

**Aqaar Aluram** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Aqaar_Aluram.lua)

NPC candidates 47132

**Inputs** · hail / passing through / temple / expedition / first night / visions / ooze / others / phobonomicon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Aqaar_Aluram.lua#L3) traveler, passing, assist · greeting, question |
| event\_say · 5 | e.message:findi("passing through") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Aqaar_Aluram.lua#L6) Several, researchers, expedition, mercenary, happened, holding · request, directions |
| event\_say · 8 | e.message:findi("temple") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Aqaar_Aluram.lua#L9) Cazic-thule, lizardmen, across, temple, river, east · directions |
| event\_say · 11 | e.message:findi("expedition") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Aqaar_Aluram.lua#L12) Several, Morkul, Academy, researching, interested, naturally, accursed, received · standing |
| event\_say · 14 | e.message:findi("first night") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Aqaar_Aluram.lua#L15) Unfortunately, Several, disposition, incessant, sentinels, unnatural, securing |
| event\_say · 17 | e.message:findi("visions") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Aqaar_Aluram.lua#L18) shimmering, displayed, equipment, grotesque, sentinels · directions |
| event\_say · 20 | e.message:findi("ooze") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Aqaar_Aluram.lua#L21) absorbed, affected, memories, volition, noticed |
| event\_say · 23 | e.message:findi("others") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Aqaar_Aluram.lua#L24) Phobonomicon, Abysmal, Sea, unspeakable, possession, reportedly, ambitious, creatures · request |
| event\_say · 26 | e.message:findi("phobonomicon") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Aqaar_Aluram.lua#L27) Phobonomicon, Watch, unthinkable, disturbing, creatable, complete, describe |
| event\_trade · 34 | Phobonomicon of Thul Tae Ew #8720 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Aqaar_Aluram.lua#L35) appreciation, returning, analysis, returned, secure · request, gratitude • QuestReward Medallion of the Arcane Scientists #8732 · XP 100000 · coin 0c 0s 0g 0p • GiveCash 0, 0, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00932

**Drizda Tunesinger** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Drizda_Tunesinger.lua)

NPC candidates 47152

**Inputs** · hail / mail \| deliver \| freeport / interested / deliver \| freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Drizda_Tunesinger.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("freeport") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Drizda_Tunesinger.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Drizda_Tunesinger.lua#L9) \[deliver / to Freeport\] · Freeport, messages, deliver, needs, mail · request, directions, question |
| event\_say · 10 | e.message:findi("deliver") or e.message:findi("freeport") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Drizda_Tunesinger.lua#L11) Felisity, Starbright, compensate, trouble, letter, guild, bard · request, directions • SummonCursorItem Bardic Letter (Freeport) #18157 |

## T00933

**Eleann Morkul** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Eleann_Morkul.lua)

NPC candidates 47131

**Inputs** · hail / adventurer / to the temple / rumors / magic / connoisseur / what temple

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Eleann_Morkul.lua#L3) civilization, connoisseur, adventurer, clothing, wretched · greeting, question |
| event\_say · 4 | e.message:findi("adventurer") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Eleann_Morkul.lua#L5) Though, adventurers, assumptions, academics, structure, gathered · standing, question |
| event\_say · 6 | e.message:findi("to the temple") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Eleann_Morkul.lua#L7) possibilities, investigate, terrifying, horrific, confirm |
| event\_say · 8 | e.message:findi("rumors") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Eleann_Morkul.lua#L9) Academy, Tae, Freeport, discoveries, information, investigate, necromantic, colleagues · request, standing |
| event\_say · 10 | e.message:findi("magic") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Eleann_Morkul.lua#L11) Tae, Planes, Given, metamorphic, progression, capability, brilliant, existence |
| event\_say · 12 | e.message:findi("connoisseur") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Eleann_Morkul.lua#L13) yourself, myself, enjoy, quite, i've |
| event\_say · 14 | e.message:findi("what temple") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Eleann_Morkul.lua#L15) Cazic-thule, lizardmen, across, temple, river, east · directions |

## T00934

**Innkeep Gub** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Innkeep_Gub.lua)

NPC candidates 47144

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Innkeep_Gub.lua#L3) Huh, Youse, sumthin · trade, question · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Innkeep_Gub.lua#L11) Deez, Here's, Tanks, muffins, stocked, mmmmm, money, meez • Faction Merchants of Oggok #338 2 • Faction Clurg #228 1 • Faction Oggok Guards #337 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Innkeep_Gub.lua#L17) Weeze, getting, loaves, bread, check, happy • Faction Merchants of Oggok #338 4 • Faction Clurg #228 3 • Faction Oggok Guards #337 3 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00935

**Innkeep Morpa** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Innkeep_Morpa.lua)

NPC candidates 47145

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Innkeep_Morpa.lua#L3) Hullo, Buy, stuff · trade |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Innkeep_Morpa.lua#L11) Nice, Weeze, muffins, stinky, check, later, money • Faction Merchants of Oggok #338 2 • Faction Clurg #228 1 • Faction Oggok Guards #337 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Innkeep_Morpa.lua#L17) Weeze, getting, loaves, bread, check, happy • Faction Merchants of Oggok #338 4 • Faction Clurg #228 3 • Faction Oggok Guards #337 3 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00936

**Klob Pulp** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Klob_Pulp.lua)

NPC candidates 47348

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Klob_Pulp.lua#L3) Swamp, News, news'es, ain't, gotta, wurds, youse |

## T00937

**Oknoggin Stonesmacker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Oknoggin_Stonesmacker.lua)

NPC candidates 47126

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Oknoggin_Stonesmacker.lua#L3) Yoo, leave, lone · standing |
| event\_trade · 10 | Wax Sealed Note #20673 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Oknoggin_Stonesmacker.lua#L11) Kargek, snatches, hands, large, hand, note • QuestReward Tiny Lute #20674 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00938

**Roror** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Roror.lua)

NPC candidates 47183

**Inputs** · hail / know fear / not.\* know.\* fear \| know.\* no.\* fear / hay

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Roror.lua#L3) \[know fear\] · Greeetingsssssssssss, Feerrott, sssssuch, asssss, brings, heart, fear · question |
| event\_say · 4 | e.message:findi("know fear") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Roror.lua#L5) Yesssss, Roror, High, Priessst, Cazic, Thule, Norrath, cazic-thule, sssssspread, acrossssss, ssssshall, tassssste |
| event\_say · 6 | e.message:findi("not.\* know.\* fear") or ("know.\* no.\* fear") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Roror.lua#L7) Roror, High, Prissst, Cazic, Thule, cazic-thule, sssssshall, sssshall, teach • attack player.Name |
| event\_say · 9 | e.message:findi("hay") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Roror.lua#L10) Lord, Fear, 66, Cazic, Thule, blesssssssing, cazic-thule, offering, sssseek, pieces · request, trade, question |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Roror.lua#L16) Yesss, Cazic, Thule, 66, cazic-thule, demandsssss, piecessss, offering, remember · trade |
| event\_trade · 18 | Sack of Hay #13990 + gold 66 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Roror.lua#L19) Whatsssss, Heh, Karana, Fear, Use, Lord, blessssssssing, manifesssssst, cazic-thule, harvesssst, horror'sss · request, conflict, question • QuestReward Sack of Cursed Hay #14320 · XP 300 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00928

**Scout Ahlikal** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/%23Scout_Ahlikal.lua)

NPC candidates 47197

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |
| event\_trade · 14 | Totem of the Spider #9032 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/%23Scout_Ahlikal.lua#L15) Amazing, Elder, Dumul, Shar, Vahl, affecting, container, harmful, prevent, spirits · request, directions · variable • QuestReward Official Seal of the Khati Sha #9031 + Wrapped Spider Totem #9033 · exp 5000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00939

**Scout Ahlikal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Scout_Ahlikal.lua)

NPC candidates 47197

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Scout_Ahlikal.lua#L3) Shar, Vahl, Official, Seal, Khati, Sha, business, pleasure, waiting, assist, person · standing |
| event\_trade · 10 | Official Seal of the Khati Sha #9031 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Scout_Ahlikal.lua#L11) Move, Release, oppressive, container, dispatch, current, hundred · request • spawn2 #The\_Spirit\_of\_Decay · 47205, 0, 0, -2857, 1133, 1, 0 • unique\_spawn #Scout\_Ahlikal · 47004, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00940

**Spanner Scrapsnatcher** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Spanner_Scrapsnatcher.lua)

NPC candidates 47130

**Inputs** · hail / fame and fortune / stories / black monster mucous

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Spanner_Scrapsnatcher.lua#L3) Converse, Erudite, promised, shambled, yourself, fortune, holding |
| event\_say · 4 | e.message:findi("fame and fortune") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Spanner_Scrapsnatcher.lua#L5) Bah, Looking, rescuing, routine', fortune, haven't, orphans · request, question |
| event\_say · 6 | e.message:findi("stories") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Spanner_Scrapsnatcher.lua#L7) Errordite, Deep, charitable, chivalrous, gentleman, handsome, begging |
| event\_say · 8 | e.message:findi("black monster mucous") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Spanner_Scrapsnatcher.lua#L9) Most, clothing, clothes, covered, crawled, morning · directions |

## T00929

**The Spirit of Decay** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/%23The_Spirit_of_Decay.lua)

NPC candidates 47205

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roar", 1000 |
| event\_timer · 6 | e.timer == "roar" | [L9 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/%23The_Spirit_of_Decay.lua#L9) proximity, canopy, drifts, jungle, senses • stop\_timer "roar" • set\_timer "depop", 1800000 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_death\_complete · - | — | unique\_spawn Yekan\_the\_Weaver · 47005, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T00941

**Yekan the Weaver** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/feerrott/Yekan_the_Weaver.lua)

NPC candidates 47005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 20000 |
| event\_timer · 6 | e.timer == "depop" | depop |

