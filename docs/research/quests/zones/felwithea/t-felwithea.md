# Northern Felwithe · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Arrias Arcanum](#t00942) · [Bedida Claygrinder](#t00943) · [Challice](#t00944) · [Elia the Pure](#t00945) · [General Jyleel](#t00946) · [Guard Allmayn](#t00947) · [Guard Crucorn](#t00948) · [Guard Evital](#t00949) · [Guard Hutian](#t00950) · [Guard Jassong](#t00951) · [Guard Kiston](#t00952) · [Guard Legver](#t00953) · [Guard Lovayn](#t00954) · [Guard Meadom](#t00955) · [Guard Mystan](#t00956) · [Guard Settine](#t00957) · [Guard Trerun](#t00958) · [Guard Wisnyw](#t00959) · [Inkeeper Freegraze](#t00960) · [Lieutenant Rosaed](#t00961) · [Lord Nethryn](#t00962) · [Merchant Irontree](#t00963) · [Merchant Nora](#t00964) · [Opal Leganyn](#t00965) · [Seria Woodwind](#t00966) · [Soulbinder Elendalira](#t00967) · [Tacar Tissleplay](#t00968) · [Tanalin Silverkale](#t00969) · [Terren Starwatcher](#t00970) · [Tolkar Parlone](#t00971) · [Tolon Nurbyte](#t00972) · [Tynkale](#t00973) · [Wela Muselender](#t00974) · [Yeolarn Bronzeleaf](#t00975)

## T00942

**Arrias Arcanum** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Arrias_Arcanum.lua)

NPC candidates 61027

**Inputs** · hail / trouble

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Arrias_Arcanum.lua#L3) \[troubles\] · burdened, troubles, another, faith, sorry · directions |
| event\_say · 4 | e.message:findi("trouble") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Arrias_Arcanum.lua#L5) Ariam, Until, remaining, comfort, hopeful, missing, paladin · directions |
| event\_trade · 12 | Arrialla's Expended Token #31493 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Arrias_Arcanum.lua#L13) Ariam, celebration, troubling, believes, continue, daughter • Faction Clerics of Tunare #226 5 • Faction King Tearis Thex #279 5 • Faction Anti-mage #5002 3 • QuestReward Arrialla's Token #31495 · XP 300 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00943

**Bedida Claygrinder** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Bedida_Claygrinder.lua)

NPC candidates 61028

**Inputs** · hail / mithril armor / chainmail / rings / platemail / temper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Bedida_Claygrinder.lua#L3) \[mithril armor\] · Tanalin, Bedida, introduced, techniques, exciting, hesitant, mithril · greeting · variable |
| event\_say · 4 | e.message:findi("mithril armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Bedida_Claygrinder.lua#L5) \[chainmail / platemail\] · Mithril, Felwithe, Either, Elfmother's, Tanalin, Forge, centuries, chainmail, platemail, blessed, emerald |
| event\_say · 6 | e.message:findi("chainmail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Bedida_Claygrinder.lua#L7) \[infused rings\] · Talalin's, Keepers, Art, Using, spellweavers, traditional, chainmail, moonlight, relevant |
| event\_say · 8 | e.message:findi("rings") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Bedida_Claygrinder.lua#L9) \[magical temper\] · Taking, enchanted, magical, mithril, hammer, temper |
| event\_say · 10 | e.message:findi("platemail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Bedida_Claygrinder.lua#L11) \[magical temper\] · components, enchanted, moonlight, jointing, infused |
| event\_say · 12 | e.message:findi("temper") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Bedida_Claygrinder.lua#L13) amazingly, acquired, quantity, limited, magical |

## T00944

**Challice** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Challice.lua)

NPC candidates 61012

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Challice.lua#L3) Remove, powerful, presence, yourself, husband, noble · question |
| event\_trade · 10 | Arantir's Ring #14334 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Challice.lua#L11) Arantir, intelligence, mysteriously, everything, understand, anything · request, conflict, question • Faction Truespirit #404 10 • QuestReward Arantir's Ring #14335 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00945

**Elia the Pure** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Elia_the_Pure.lua)

NPC candidates 61013

**Inputs** · hail / task / purity / assistance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Elia_the_Pure.lua#L5) assistance, require, friend, return, tasks · request, greeting |
| event\_say · 6 | e.message:findi("task") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Elia_the_Pure.lua#L7) Spells, luminescence, transcribing, brightest, scrolls, easier · directions |
| event\_say · 8 | e.message:findi("purity") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Elia_the_Pure.lua#L9) Cleansing, Often, Merely, cleanse, examine, temple, thing, evil |
| event\_say · 10 | e.message:findi("assistance") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Elia_the_Pure.lua#L11) priests, nearby, bless, halls, happy |
| event\_trade · 18 | Tainted Darksteel Shield #29002 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Elia_the_Pure.lua#L19) exhausted, existence, honored, squints, twisted • QuestReward Gleaming Crested Shield #29005 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00946

**General Jyleel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua)

NPC candidates 61026

**Inputs** · hail / follow tunare / seek my enlightenment / assist the defenders / crushbone runners / faithful paladin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L3) \[follow Tunare / seek your enlightenment\] · Stand, General, Jyleel, Koada, Vie, Felwithe, Tunare, Mother, enlightenment, attention, defenders, koada'vie, follow · directions, question |
| event\_say · 4>5 | e.message:findi("follow tunare") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L6) \[assist the defenders\] · conflicts, defenders, business, assist, attend · question |
| event\_say · 4>7 | e.message:findi("follow tunare") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L8) Clerics, Tunare, complete, defender, faithful, yourself, service · request |
| event\_say · 4>9 | e.message:findi("follow tunare") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L10) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_say · 12 | e.message:findi("seek my enlightenment") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L13) Koada, Dal, upstanding, koada'dal, welcome, within, walls · directions, greeting |
| event\_say · 14>15 | e.message:findi("assist the defenders") → player:GetFactionValue(NPC) \>= 100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L16) \[Crushbone runners\] · Seek, Crushbone, Faydarks, Felwithe, illegible, careful, oracles, problem, runners · directions, warning |
| event\_say · 14>17 | e.message:findi("assist the defenders") → player:GetFaction(NPC) == 5 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L18) Clerics, Tunare, complete, defender, faithful, yourself, service · request |
| event\_say · 14>19 | e.message:findi("assist the defenders") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L20) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_say · 22>23 | e.message:findi("crushbone runners") → player:GetFactionValue(NPC) \>= 100 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L24) Crushbone, Ocean, Tears, Antonica, Butcherblock, messages, pathways, running, sending, spotted · request, hunt, directions |
| event\_say · 22>25 | e.message:findi("crushbone runners") → player:GetFaction(NPC) == 5 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L26) Clerics, Tunare, complete, defender, faithful, yourself, service · request |
| event\_say · 22>27 | e.message:findi("crushbone runners") → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L28) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_say · 30>31 | e.message:findi("faithful paladin") → player:GetFactionValue(NPC) \>= 100 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L32) Ambassor, Next, Teir, Dal, 3, falchion, lifeless, supplies, command, dropped · request, directions |
| event\_say · 30>33 | e.message:findi("faithful paladin") → player:GetFaction(NPC) == 5 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L34) Clerics, Tunare, complete, defender, faithful, yourself, service · request |
| event\_say · 30>35 | e.message:findi("faithful paladin") → otherwise | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L36) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_trade · 44 | player:GetFactionValue(NPC) \>= 100 and Illegible Scroll #13225 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L45) Koada, Vie, Anytime, koada'vie, remember, battle, oracle, return · request, directions, gratitude • Faction Clerics of Tunare #226 5 • Faction King Tearis Thex #279 5 • Faction Anti-mage #5002 3 |
| event\_trade · 44>49 | player:GetFactionValue(NPC) \>= 100 and Illegible Scroll #13225 → math.random(100) \> 10 | QuestReward pool Small Lantern #13003 \| Large Lantern #13004 \| Potion of Sustenance #14013 \| Dagger #7001 \| Iron Ration #13005 \| Bandages #13009 · XP 500 · coin math.random(9)c math.random(9)s 0g 0p |
| event\_trade · 44>51 | player:GetFactionValue(NPC) \>= 100 and Illegible Scroll #13225 → otherwise | QuestReward pool Spell: Pillage Enchantment #15025 \| Spell: Brilliance #15033 \| Spell: Plague #15032 \| Spell: Minor Conjuration: Air #15623 · XP 500 · coin math.random(9)c math.random(9)s 0g 0p |
| event\_trade · 54 | player:GetFactionValue(NPC) \>= 100 and Runner Pouch #13226 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L55) Crushbone, Felwithe, succeeded, grateful, stopping, people, reward · request, gratitude • Faction Clerics of Tunare #226 5 • Faction King Tearis Thex #279 5 • Faction Anti-mage #5002 3 |
| event\_trade · 54>59 | player:GetFactionValue(NPC) \>= 100 and Runner Pouch #13226 → math.random(100) \> 10 | QuestReward pool Small Lantern #13003 \| Large Lantern #13004 \| Potion of Sustenance #14013 \| Dagger #7001 \| Iron Ration #13005 \| Bandages #13009 · XP 500 · coin math.random(9)c math.random(9)s 0g 0p |
| event\_trade · 54>61 | player:GetFactionValue(NPC) \>= 100 and Runner Pouch #13226 → otherwise | QuestReward pool Spell: Pillage Enchantment #15025 \| Spell: Brilliance #15033 \| Spell: Plague #15032 \| Spell: Minor Conjuration: Air #15623 · XP 500 · coin math.random(9)c math.random(9)s 0g 0p |
| event\_trade · 64 | player:GetFactionValue(NPC) \>= 100 and A Sealed Letter #18840 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L65) \[faithful paladin of this court\] · Teir, Dal, advances, faithful, teir'dal, yourself, paladin · question • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • Faction Anti-mage #5002 7 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 70 | player:GetFactionValue(NPC) \>= 200 and A Large Locked Crate #12330 + Blue Orc Head #12329 + Black Heart #13227 | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/General_Jyleel.lua#L71) Koada, Vie, Felwithe, honorable, alliance, defender, falchion, present · greeting • Faction Clerics of Tunare #226 50 • Faction King Tearis Thex #279 50 • Faction Anti-mage #5002 3 • QuestReward Falchion of the Koada'Vie #5379 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00947

**Guard Allmayn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Allmayn.lua)

NPC candidates 61005

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Allmayn.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Allmayn.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Allmayn.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Allmayn.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Allmayn.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Allmayn.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Allmayn.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00948

**Guard Crucorn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Crucorn.lua)

NPC candidates 61077

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Crucorn.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Crucorn.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Crucorn.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Crucorn.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Crucorn.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Crucorn.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Crucorn.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00949

**Guard Evital** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Evital.lua)

NPC candidates 61078

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Evital.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Evital.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Evital.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Evital.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Evital.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Evital.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Evital.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00950

**Guard Hutian** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Hutian.lua)

NPC candidates 61074

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Hutian.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Hutian.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Hutian.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Hutian.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Hutian.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Hutian.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Hutian.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00951

**Guard Jassong** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Jassong.lua)

NPC candidates 61087

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Jassong.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Jassong.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Jassong.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Jassong.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Jassong.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Jassong.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Jassong.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00952

**Guard Kiston** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Kiston.lua)

NPC candidates 61072

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Kiston.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Kiston.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Kiston.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Kiston.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Kiston.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Kiston.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Kiston.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00953

**Guard Legver** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Legver.lua)

NPC candidates 61079

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Legver.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Legver.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Legver.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Legver.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Legver.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Legver.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Legver.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00954

**Guard Lovayn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Lovayn.lua)

NPC candidates 61081

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Lovayn.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Lovayn.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Lovayn.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Lovayn.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Lovayn.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Lovayn.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Lovayn.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00955

**Guard Meadom** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Meadom.lua)

NPC candidates 61084

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Meadom.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Meadom.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Meadom.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Meadom.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Meadom.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Meadom.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Meadom.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00956

**Guard Mystan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Mystan.lua)

NPC candidates 61083

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Mystan.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Mystan.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Mystan.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Mystan.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Mystan.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Mystan.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Mystan.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00957

**Guard Settine** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Settine.lua)

NPC candidates 61086

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Settine.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Settine.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Settine.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Settine.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Settine.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Settine.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Settine.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |
| event\_trade · 22 | A Ragged Cloth Note #18901 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Settine.lua#L23) guess · request • QuestReward Silver Amber Ring #14640 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00958

**Guard Trerun** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Trerun.lua)

NPC candidates 61082

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Trerun.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Trerun.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Trerun.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Trerun.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Trerun.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Trerun.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Trerun.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00959

**Guard Wisnyw** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Wisnyw.lua)

NPC candidates 61075

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / forge / bank / inn \| rest / tavern / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("supplies") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Wisnyw.lua#L3) Looking, Doing, You'd, Rolyn, Longwalker's, Beyond, Faydark, Faydark's, Bane, adventuring, supplies, best, head, next · question |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Wisnyw.lua#L5) Keepers, Art, circles, fishing, found, magic, three |
| event\_say · 6 | e.message:findi("forge") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Wisnyw.lua#L7) Emerald, Armor, available, forges, inside, public, pair · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Wisnyw.lua#L9) Felwithe, Keeper, searching, center, bank, town · directions |
| event\_say · 10 | e.message:findi("inn") or e.message:findi("rest") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Wisnyw.lua#L11) Traveler's, Home, paladin's, temple, left, rest · directions, question |
| event\_say · 12 | e.message:findi("tavern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Wisnyw.lua#L13) Tovanik's, Venom, seeking, local, near |
| event\_say · 14 | e.message:findi("weapon") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Guard_Wisnyw.lua#L15) Faydark's, Bane, Faydwer, especially, longswords, paladin's, weapons, demand · directions |

## T00960

**Inkeeper Freegraze** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Inkeeper_Freegraze.lua)

NPC candidates 61050

**Inputs** · hail / tolon nurbyte

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Inkeeper_Freegraze.lua#L3) Traveler's, Home, House, Freegaze, Freegraze, 2855, established, operated, traveler, welcome, gladly · greeting, question |
| event\_say · 4 | e.message:findi("tolon nurbyte") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Inkeeper_Freegraze.lua#L5) Mister, Tolon, Nurbyte, Felwithe, inquiring, mischief, kingdom, little, second · question • unique\_spawn Tolon\_Nurbyte · 61095, 0, 0, -343, 155, 17, 8 |

## T00961

**Lieutenant Rosaed** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lieutenant_Rosaed.lua)

NPC candidates 61085

**Inputs** · hail / what.\* defender / defender of felwithe / frightening development

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lieutenant_Rosaed.lua#L3) \[defender of Felwithe\] · Koada, Vie, Felwithe, koada'vie, defender, leave, area · standing, question |
| event\_say · 4 | e.message:findi("what.\* defender") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lieutenant_Rosaed.lua#L5) Felwithe, Defenders, paladins, charged, defense, called |
| event\_say · 6>7 | e.message:findi("defender of felwithe") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lieutenant_Rosaed.lua#L8) \[frightening development\] · Hmmph, development, frightening, little, guard, short |
| event\_say · 6>9 | e.message:findi("defender of felwithe") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lieutenant_Rosaed.lua#L10) Paladins, Tunare, conversation, furthered, service |
| event\_say · 6>11 | e.message:findi("defender of felwithe") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lieutenant_Rosaed.lua#L12) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_say · 14>15 | e.message:findi("frightening development") → player:GetFactionValue(NPC) \>= 100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lieutenant_Rosaed.lua#L16) Felwithe, Princess, Lenya, Thex, Lord, Tynkale, Tolon, Nurbyte, disappearance, beautiful, reported, answers, looking · directions |
| event\_say · 14>17 | e.message:findi("frightening development") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lieutenant_Rosaed.lua#L18) Paladins, Tunare, conversation, furthered, service |
| event\_say · 14>19 | e.message:findi("frightening development") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lieutenant_Rosaed.lua#L20) Paladins, Tunare, Run, approach, member, loyal, nerve |

## T00962

**Lord Nethryn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua)

NPC candidates 61066

**Inputs** · hail / am well / to pry / you that I seek / council / activities / souls / last / threat / task and glory / accepted / travel / realm / serve / coin \| heroes and servants

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L3) \[you are well\] · sincere, manner, regal, smile, trust · greeting, standing, question · variable |
| event\_say · 4 | e.message:findi("am well") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L5) \[to pry / travel / me\] · Excellent, However, Tunare, pleasant, pleasure, company, curious, indeed · directions, question |
| event\_say · 6 | e.message:findi("to pry") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L7) Tunare's, apologize, rewarding, travels, offend, grace · variable |
| event\_say · 8 | e.message:findi("you that I seek") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L9) \[this realm / my post\] · Tunare's, guidance, lighting, surprise, answers, however · directions, standing |
| event\_say · 10 | e.message:findi("council") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L11) \[activities / Lord Mistmoore / disease\] · Earth, Mother, Lord, Mistmoore, activities, infected, council, disease, meaning |
| event\_say · 12 | e.message:findi("activities") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L13) \[souls\] · Vampire, Lord, Mayong, Mistmoore, Faydwer, Lord's, Lycanthropy, neighboring, unfortunate, eliminated, tyrannical, continent |
| event\_say · 14 | e.message:findi("souls") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L15) \[last\] · Far, Tunare, inhabitants, ascension, condemned, continues, spreading |
| event\_say · 16 | e.message:findi("last") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L17) \[threat\] · Khasra, Forever, ignorance, decision, pleading, youngest, council |
| event\_say · 18 | e.message:findi("threat") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L19) \[task and glory\] · Khasra, Lord's, Mistmoore, Tunare, threatened, creations, eternally, monstrous, daughter · directions |
| event\_say · 20 | e.message:findi("task and glory") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L21) \[accepting\] · Earth, Mother, recognition, accepting, harbinger, returning, charged · gratitude |
| event\_say · 22 | e.message:findi("accepted") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L23) \[coin / heroes and servants\] · recognition, recently, returned, servants, accept · request, trade, standing |
| event\_say · 24 | e.message:findi("travel") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L25) Indeed, Tunare's, reminiscence, consequence, adventure, remember, traveler · question |
| event\_say · 26 | e.message:findi("realm") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L27) \[serve\] · Lord, Nethryn, Arbitrator, Tunare, Realm, Heroes, resided, servant, called, devout, mortal |
| event\_say · 28 | e.message:findi("serve") | [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L29) \[his majesty's / council / what needed to be done\] · Several, High, Priest, Tunare, Fier, Dal, Koada, centuries, koada'dal, majesty's, dreadful, fier'dal |
| event\_say · 30 | e.message:findi("coin") or e.message:findi("heroes and servants") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Lord_Nethryn.lua#L31) Even, Honor, Insight, Gallantry, Tranquility, Faith, contains, specific, crafted, essence, artist |

## T00963

**Merchant Irontree** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Merchant_Irontree.lua)

NPC candidates 61057

**Inputs** · hail / mithril plate / woodlanders shield

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Merchant_Irontree.lua#L4) \[mithril plate / woodlanders shields\] · Mothers, woodlanders, craftsman, creator, forests, mithril · variable |
| event\_say · 6>7 | e.message:findi("mithril plate") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Merchant_Irontree.lua#L8) Mithril, Koada, Dal, Forge, Mother, Plate, Mold, Moonlight, Temper, Elven, Smithy, Hammer, Chain, Jointing |
| event\_say · 10>11 | e.message:findi("woodlanders shield") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Merchant_Irontree.lua#L12) Woodlanders, Koada, Dal, Forge, Kite, Shield, Mold, Sheets, Mithril, Elven, Smithy, Hammer, Moonlight, Temper |

## T00964

**Merchant Nora** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Merchant_Nora.lua)

NPC candidates 61034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Grocery List #20458 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Merchant_Nora.lua#L7) Farios, groceries, usually, chokes, errand, hardly · request, trade • QuestReward Bag of Provisions #20459 · XP 0 · coin 3c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00965

**Opal Leganyn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Opal_Leganyn.lua)

NPC candidates 61048

**Inputs** · hail / koada dal falchion / wares

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Opal_Leganyn.lua#L3) \[Koada Dal Falchion\] · Koada, Dal, Falchion, instructions, smithing, supplies, welcome, finest · greeting, question · variable |
| event\_say · 4 | e.message:findi("koada dal falchion") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Opal_Leganyn.lua#L5) Koada, Dal, Falchions, Forge, Mother, specialized, koada'dal, moonlight, creation, faithful |
| event\_say · 6 | e.message:findi("wares") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Opal_Leganyn.lua#L7) Simply, Weapons, necessary, pole-arms, smithing, pommels, require |

## T00966

**Seria Woodwind** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua)

NPC candidates 61015

**Inputs** · hail / become a member / enemies / suit of armor / felwithe defender gauntlets / felwithe defender boots / felwithe defender bracer / felwithe defender helm / felwithe defender greaves / felwithe defender vambraces / felwithe defender breastplate / further instruction

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L4) \[wish to become a member\] · Seria, Woodwind, Royal, Order, Koada, Vie, Felwithe, Dal, Tunare's, defenders, koada'dal, koada'vie, learning, paladin · greeting, question |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("become a member") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L6) \[suit of armor / enemies\] · Felwithe, Norrath, Every, Koada, Vie, protecting, themselves, koada'vie, citizens, defender |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("enemies") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L8) Norrath, Koada, Dal, Crushbone, Clan, Orcs, North, Fier, Faydarks, Arboreans, Despite, Teir, Innoruuk, destructive · directions |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("suit of armor") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L10) \[further instruction / Felwithe Defender Gauntlets / Felwithe Defender Boots / Felwithe Defender Bracer / Felwithe Defender Helm / Felwithe Defender Greaves / Felwithe Defender Vambraces / Felwithe Defender Breastplate\] · Mail, Assembly, Kit, Felwithe, Defender's, Armor, Defender, Gauntlets, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate · request, question • SummonCursorItem Mail Assembly Kit #17124 |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("felwithe defender gauntlets") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L13) Water, Flask, Gauntlet, Mold, Crude, Bronze, Gauntlets, Large, Sylvan, Bat, Fur, Giant, Wasp, Worker • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("felwithe defender boots") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L16) Water, Flask, Boot, Mold, Crude, Bronze, Boots, Large, Sylvan, Bat, Fur, Giant, Wasp, Worker • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("felwithe defender bracer") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L19) Water, Flask, Crude, Bracer, Mold, Bronze, Large, Sylvan, Bat, Fur, Giant, Wasp, Drone, Sternite • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("felwithe defender helm") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L22) Water, Flask, Crude, Helm, Mold, Bronze, Large, Sylvan, Bat, Fur, Giant, Wasp, Worker, Tergite • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("felwithe defender greaves") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L25) Water, Flask, Crude, Greaves, Mold, Bronze, Giant, Sylvan, Bat, Furs, Wasp, Warrior, Sternites, Mail • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("felwithe defender vambraces") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L28) Water, Flask, Crude, Vambrace, Bronze, Vambraces, Giant, Sylvan, Bat, Fur, Wasp, Warrior, Tergites, Mail • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("felwithe defender breastplate") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L31) Water, Flask, Crude, Breastplate, Mold, Bronze, Giant, Sylvan, Bat, Fur, Wasp, Warrior, Thorax, Mail • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further instruction") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L34) Keepers, Art, Teir, Dal, Ebon, Mask, Faydarks, Clan, Crushbone, Relgle, Centurion, Koada, communicating, intelligence · request, hunt, directions |
| event\_say · 36>37 | otherwise → e.message:findi("hail") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L38) Seria, Woodwind, Royal, Order, Koada, Vie, Felwithe, Dal, Tunare's, defenders, koada'dal, koada'vie, learning, paladin · greeting |
| event\_trade · 46 | Centurion Relgle's Head #20288 + Head of an Ebon Mask Spy #20289 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L47) King, Tearis, Thex, Royal, Order, Koada, Vie, Dull, Felwithe, Defenders, Sword, Sharp, Pristine, Forest · request · variable • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • Faction Anti-mage #5002 7 • QuestReward Dull Felwithe Defenders Sword #20295 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 52 | Sharp Felwithe Defenders Sword #20299 + Pristine Forest Drakeling Scales #20271 + Arborean Amber #20274 | [L53 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Seria_Woodwind.lua#L53) Koada, Vie, luminescent, drakeling, koada'vie, substance, arborean • Faction Clerics of Tunare #226 5 • Faction King Tearis Thex #279 5 • Faction Anti-mage #5002 3 • QuestReward Felwithe Defenders Falchion #20329 · XP 75000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00967

**Soulbinder Elendalira** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Soulbinder_Elendalira.lua)

NPC candidates 61067

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Soulbinder_Elendalira.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Soulbinder_Elendalira.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00968

**Tacar Tissleplay** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tacar_Tissleplay.lua)

NPC candidates 61069

**Inputs** · Hail / mail \| deliver \| Kelethin / interested / deliver \| Kelethin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tacar_Tissleplay.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("Kelethin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tacar_Tissleplay.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tacar_Tissleplay.lua#L9) \[deliver / Kelethin\] · Kelethin, messages, deliver, needs, mail · request, directions, question |
| event\_say · 10 | e.message:findi("deliver") or e.message:findi("Kelethin") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tacar_Tissleplay.lua#L11) Jakum, Webdancer, Kelethin, compensate, troubles, letter, guild, bard · request, directions • SummonCursorItem A Bardic Letter (Kelethin) #18161 |

## T00969

**Tanalin Silverkale** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tanalin_Silverkale.lua)

NPC candidates 61033

**Inputs** · hail / mithril ore / mithril chainmail / enchanted mithril

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tanalin_Silverkale.lua#L3) \[mithril ore / mithril chainmail\] · Tanalin, Silverkale, chainmail, craftsman, provider, mithril, finest · variable |
| event\_say · 4 | e.message:findi("mithril ore") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tanalin_Silverkale.lua#L5) Mithril, Koada, Dal, Norrath, Forge, Morning, Dew, Water, Folded, Sheets, Elven, Smithy, Hammers, Hammer · trade |
| event\_say · 6 | e.message:findi("mithril chainmail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tanalin_Silverkale.lua#L7) \[enchanted mithril\] · Mithril, Chainmail, Chain, Koada, Dal, Forge, Elven, Smithy, Hammer, Pattern, Silk, Swatch, Moonlight, Temper |
| event\_say · 8 | e.message:findi("enchanted mithril") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tanalin_Silverkale.lua#L9) Enchanted, Felwithe, Koada, Dal, Forge, invaluable, chainmail, koada'dal, mystical, standard |

## T00970

**Terren Starwatcher** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua)

NPC candidates 61017

**Inputs** · hail / further guidance / guidance / creatures / suit of armor / gauntlets / boots / bracer / helm / greaves / vambraces / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L4) \[guidance\] · Temple, Tunare, Cleric, guidance, seeking, welcome, elders, friend · request, greeting, question |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further guidance") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L6) Crushbone, Clan, Orcs, Koada, Dal, Recently, Fier, Kelethin, Gurleg, Bribgok, adversaries, despicable, possession, assaulted · request, directions |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("guidance") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L8) \[creatures / suit of armor\] · Tunare, Koada, Dal, Clerics, Felwithe, Paladins, Keepers, Art, Every, Felwithes, themselves, acquiring, creatures, spiritual · directions |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("creatures") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L10) Norrath, Even, Faydarks, Koada, Dal, Clan, Crushbone, communities, mischievous, arboreans, centuries, creatures · directions |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("suit of armor") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L12) \[further guidance / Sylvan Initiate Gauntlets / Sylvan Initiate Boots / Sylvan Initiate Bracer / Sylvan Initiate Helm / Sylvan Initiate Greaves / Sylvan Initiate Vambraces / Sylvan Initiate Breastplate\] · Mail, Assembly, Kit, Sylvan, Initiate, Armor, Gauntlets, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate, according · request, question • SummonCursorItem Mail Assembly Kit #17124 |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlets") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L15) Water, Flask, Gauntlet, Mold, Crude, Bronze, Gauntlets, Large, Sylvan, Bat, Fur, Arborean, Sprout, Twigs • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L18) Water, Flask, Boot, Mold, Crude, Bronze, Boots, Large, Sylvan, Bat, Fur, Arborean, Sprout, Roots • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L21) Water, Flask, Crude, Bracer, Mold, Bronze, Large, Sylvan, Bat, Fur, Arborean, Sprout, Bark, Mail • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L24) Water, Flask, Crude, Helm, Mold, Bronze, Large, Sylvan, Bat, Fur, Arborean, Sapling, Bark, Mail • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greaves") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L27) Water, Flask, Crude, Greaves, Mold, Bronze, Giant, Sylvan, Bat, Furs, Arborean, Sapling, Barks, Mail • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("vambraces") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L30) Water, Flask, Crude, Vambrace, Mold, Bronze, Vambraces, Giant, Sylvan, Bat, Fur, Arborean, Sapling, Barks • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 2>32 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L33) Water, Flask, Crude, Breastplate, Mold, Bronze, Giant, Sylvan, Bat, Fur, Mature, Arborean, Barks, Mail • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 36>37 | otherwise → e.message:findi("hail") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L38) Temple, Tunare, welcome, friend, praise · request, greeting, question |
| event\_trade · 46 | Silver Leafed Emerald Amulet #20280 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L47) King, Tearis, Thex, Rusty, Sylvan, Morning, Star, Refined, Pristine, Drakeling, Scales, Arborean, Amber, sharpening · request · variable • Faction Clerics of Tunare #226 5 • Faction King Tearis Thex #279 5 • Faction Anti-mage #5002 3 • QuestReward Rusty Sylvan Morning Star #20297 · XP 36450 · coin 0c 0s 0g 0p |
| event\_trade · 52 | Refined Sylvan Morning Star #20300 + Pristine Forest Drakeling Scales #20271 + Arborean Amber #20274 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Terren_Starwatcher.lua#L53) Terren, Starwatcher, Sylvan, Initiate, Morning, Star, Mother, luminescent, drakeling, substance, arborean, fashions • Faction Clerics of Tunare #226 5 • Faction King Tearis Thex #279 5 • Faction Anti-mage #5002 3 • QuestReward Sylvan Initiate Morningstar #20330 · XP 36450 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00971

**Tolkar Parlone** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolkar_Parlone.lua)

NPC candidates 61011

**Inputs** · hail / daughter / where

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolkar_Parlone.lua#L3) \[daughter\] · adventurer, available, daughter, services, worried · greeting |
| event\_say · 4 | e.message:findi("daughter") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolkar_Parlone.lua#L5) Lenara, adventuring, daughter's, dangerous, several, months |
| event\_say · 6 | e.message:findi("where") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolkar_Parlone.lua#L7) mentioned, thinking, shivers, thought, sends |
| event\_trade · 14 | A Folded Note #5573 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolkar_Parlone.lua#L15) Erudin, currently, rescuing, studying, herself, trouble · request, gratitude • Faction Keepers of the Art #275 15 • Faction King Tearis Thex #279 3 • Faction Faydarks Champions #246 2 • Faction The Dead #239 -3 • QuestReward Faded Cloak #1056 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00972

**Tolon Nurbyte** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua)

NPC candidates 61095

**Inputs** · hail / princess lenya thex / glory.\* mother.\* shine.\* bright / wish.\* leave / accept.\* mission / silent watch / thex dagger

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "visit", 150000 |
| event\_timer · 6 | e.timer == "visit" | depop |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L13) Didn't, courtesy, knocking, people's, behind, mother · question |
| event\_say · 14 | e.message:findi("princess lenya thex") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L15) Princess, Tearon, Tunaria, Tynkale, reported, yourself, believe, missing, better · standing, question |
| event\_say · 16>17 | e.message:findi("glory.\* mother.\* shine.\* bright") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L18) \[accept the mission / wish to leave\] · Jojongua, Funny, Tolon, Nurbyte, Silent, Watch, King, Tearis, Thex, mission, thought, accept, slayer, taller · hunt, standing, question |
| event\_say · 16>19 | e.message:findi("glory.\* mother.\* shine.\* bright") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L20) Paladins, Tunare, conversation, furthered, service |
| event\_say · 22>23 | e.message:findi("wish.\* leave") → player:GetFactionValue(NPC) \>= 100 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L24) \[effort and struggles\] · Kaya, Rishareth, War, Forge, insufferable, malignantly, ultimately, condemned, existence • attack player.Name |
| event\_say · 22>26 | e.message:findi("wish.\* leave") → otherwise | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L27) Paladins, Tunare, conversation, furthered, service |
| event\_say · 29>30 | e.message:findi("accept.\* mission") → player:GetFactionValue(NPC) \>= 500 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L31) \[defend it\] · Kaya, Rishareth, Freeport, Erudin, Tranquil, High, Men, Men's, However, philosophies, destination, tranquility, graciously, dedicated · directions |
| event\_say · 29>32 | e.message:findi("accept.\* mission") → otherwise | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L33) Paladins, Tunare, conversation, furthered, service |
| event\_say · 35>36 | e.message:findi("silent watch") → player:GetFactionValue(NPC) \>= 500 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L37) Silent, Watch, Felwithe, King, Tearis, Thex, Koad, Vie, Fier, Dal, Kelethin, Koada, established, operations · request |
| event\_say · 35>38 | e.message:findi("silent watch") → otherwise | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L39) Paladins, Tunare, conversation, furthered, service |
| event\_say · 41>42 | e.message:findi("thex dagger") → player:GetFactionValue(NPC) \>= 500 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L43) Kaya's, Eventually, Consciousness, Fallen, Warlord, battlefield, unconscious, continued, deceitful, destroyed |
| event\_say · 41>44 | e.message:findi("thex dagger") → otherwise | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L45) Paladins, Tunare, conversation, furthered, service |
| event\_trade · 52 | player:GetFactionValue(NPC) \>= 500 and Sealed Letter #18841 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tolon_Nurbyte.lua#L53) Silent, Watch, Princess, completed, yourself, keeping, mission, someday • Faction Clerics of Tunare #226 25 • Faction King Tearis Thex #279 25 • Faction Anti-mage #5002 18 • QuestReward Thex Dagger #13353 · XP 500 · coin 0c 0s 0g 0p • depop\_with\_timer |

## T00973

**Tynkale** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua)

NPC candidates 61024

**Inputs** · hail / service to the clerics of tunare / new to felwithe / veteran of the good fight / honored member

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L3) \[service to the Clerics of Tunare\] · Clerics, Tunare, service, noble, order · greeting, question · variable |
| event\_say · 4>5 | e.message:findi("service to the clerics of tunare") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L6) \[new to Felwithe / veteran of the good fight\] · Prove, Felwithe, conversing, yourself, veteran, fight · question |
| event\_say · 4>7 | e.message:findi("service to the clerics of tunare") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L8) Paladins, Tunare, conversation, furthered, service |
| event\_say · 4>9 | e.message:findi("service to the clerics of tunare") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L10) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_say · 12>13 | e.message:findi("new to felwithe") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L14) Kelethin, Tandan, Nybright, Tunare's, Greet, attention, hardships, venture, worried, family · directions |
| event\_say · 12>15 | e.message:findi("new to felwithe") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L16) Paladins, Tunare, conversation, furthered, service |
| event\_say · 12>17 | e.message:findi("new to felwithe") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L18) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_say · 20>21 | e.message:findi("veteran of the good fight") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L22) Innothule, Jojongua, Beware, dangerous, resembles, beast's, believe, command · request, directions, warning, question |
| event\_say · 20>23 | e.message:findi("veteran of the good fight") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L24) Paladins, Tunare, conversation, furthered, service |
| event\_say · 20>25 | e.message:findi("veteran of the good fight") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L26) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_say · 28>29 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 50 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L30) righteousness, shines, within, light |
| event\_say · 28>31 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 0 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L32) Paladins, Tunare, conversation, furthered, service |
| event\_say · 28>33 | e.message:findi("honored member") → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L34) Paladins, Tunare, Run, approach, member, loyal, nerve |
| event\_trade · 42 | A tattered note #18781 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L43) Master, Tynkale, Clerics, Tunare, Wear, diseased, enemies, paladin, protect, defeat · request, hunt, greeting • Faction Clerics of Tunare #226 100 • Faction King Tearis Thex #279 100 • Faction Anti-mage #5002 75 • QuestReward Used Gold Training Tunic\* #13591 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= 100 and A Very Large Pelt #13351 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Tynkale.lua#L49) Crown, Tolon, Nurbyte, Mother, adventure, upcoming, yourself, beasts, bright · directions • Faction Clerics of Tunare #226 20 • Faction King Tearis Thex #279 20 • QuestReward none · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00974

**Wela Muselender** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Wela_Muselender.lua)

NPC candidates 61052

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Wela_Muselender.lua#L3) atmosphere, assisting, excellent, curtseys, pleasant · greeting • DoAnim 61 |

## T00975

**Yeolarn Bronzeleaf** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua)

NPC candidates 61025

**Inputs** · hail / protect / initiate of tunare / slay the necromancer / warden of tunare

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L4) \[protect the Mother\] · Tunare, Mother, Innoruuk, Even, despoiling, protecting, charged, minions, protect · greeting, question · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L6) Clerics, Tunare, Remove, yourself, nothing, sacred, temple, offer |
| event\_say · 8>9 | e.message:findi("protect") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L10) Felwithe, Innoruuk, unrewarded, skeletons, vigilance, decaying, outside · request |
| event\_say · 8>11 | e.message:findi("protect") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L12) Clerics, Tunare, Remove, yourself, nothing, sacred, temple, offer |
| event\_say · 14>15 | e.message:findi("initiate of tunare") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L16) Teir, Dal, Ghast, Ghasts, Lesser, Faydark, discovered, creatures, destroyed, creating, teir'dal · request |
| event\_say · 14>17 | e.message:findi("initiate of tunare") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L18) available, later |
| event\_say · 20>21 | e.message:findi("slay the necromancer") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L22) Fier, Dal, Lesser, Faydark, Teir, Castle, Mistmoore, Ghasts, Another, Seek, Initiate, Symbol, Tunare, necromancer · request, directions |
| event\_say · 20>23 | e.message:findi("slay the necromancer") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L24) available, later |
| event\_say · 26>27 | e.message:findi("warden of tunare") → eq.is\_the\_scars\_of\_velious\_enabled() | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L28) Courier, Lady, Trilani, High, Men, Erudin, Crusader, Swiftmoon, Eldrich, Collective, Disciple, Symbol, candlestick, purchasing · request • SummonCursorItem Black Stone Candlestick #1598 |
| event\_say · 26>30 | e.message:findi("warden of tunare") → otherwise | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L31) available, later |
| event\_trade · - | — | [L38 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L38) Ghast, requested, hearts, four |
| event\_trade · 40 | player:GetFactionValue(NPC) \>= 0 and Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 |  |
| event\_trade · 40>41 | player:GetFactionValue(NPC) \>= 0 and Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L42) \[Initiate of Tunare\] · Praise, Tunare, Innoruuk, Initiate, victorious, against, forces, reward, unholy · gratitude • Faction Clerics of Tunare #226 2 • Faction King Tearis Thex #279 2 • Faction Anti-mage #5002 1 • QuestReward Spell: Strike #15014 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · 40>47 | player:GetFactionValue(NPC) \>= 0 and Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 → otherwise | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L48) Praise, Tunare, Innoruuk, victorious, against, forces, reward, unholy · gratitude • Faction Clerics of Tunare #226 2 • Faction King Tearis Thex #279 2 • Faction Anti-mage #5002 1 • QuestReward Spell: Strike #15014 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · 54 | player:GetFactionValue(NPC) \>= 0 and Putrescent Heart #10199 + Putrescent Heart #10199 + Putrescent Heart #10199 + Putrescent Heart #10199 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L55) \[slay the necromancer\] · Praise, Tunare, Initiate, necromancer, creating, station, return, symbol · request, hunt • Faction Clerics of Tunare #226 15 • Faction King Tearis Thex #279 15 • Faction Anti-mage #5002 11 • QuestReward Initiate Symbol of Tunare #1570 · XP 3250 · coin 0c 0s 0g 0p |
| event\_trade · 60 | player:GetFactionValue(NPC) \>= 0 and Initiate Symbol of Tunare #1570 + Teir\`Dal Courier's Head #12514 + Teir\`Dal Crate #19065 + Larik Z\`Vole's Head #12513 |  |
| event\_trade · 60>61 | player:GetFactionValue(NPC) \>= 0 and Initiate Symbol of Tunare #1570 + Teir\`Dal Courier's Head #12514 + Teir\`Dal Crate #19065 + Larik Z\`Vole's Head #12513 → eq.is\_the\_scars\_of\_velious\_enabled() | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L62) \[Warden of Tunare\] · Praise, Tunare, Mother, Disciple, Priests, Warden, present, station, become, return, smiles · request, question · variable • Faction Clerics of Tunare #226 30 • Faction King Tearis Thex #279 30 • Faction Anti-mage #5002 22 • QuestReward Disciple Symbol of Tunare #1571 · XP 4000 · coin 0c 0s 0g 0p |
| event\_trade · 60>67 | player:GetFactionValue(NPC) \>= 0 and Initiate Symbol of Tunare #1570 + Teir\`Dal Courier's Head #12514 + Teir\`Dal Crate #19065 + Larik Z\`Vole's Head #12513 → otherwise | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L68) Praise, Tunare, Mother, Disciple, Priests, discuss, present, station, return, smiles · request · variable • Faction Clerics of Tunare #226 30 • Faction King Tearis Thex #279 30 • Faction Anti-mage #5002 22 • QuestReward Disciple Symbol of Tunare #1571 · XP 4000 · coin 0c 0s 0g 0p |
| event\_trade · 74 | player:GetFactionValue(NPC) \>= 0 and Disciple Symbol of Tunare #1571 + Powder of Unanimation #1599 | [L75 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L75) Praise, Tunare, Warden, Mother, immediately, quantities, eliminate, reproduce, sorcerers · variable • Faction Clerics of Tunare #226 40 • Faction King Tearis Thex #279 40 • Faction Anti-mage #5002 30 • QuestReward Warden Symbol of Tunare #1572 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 80 | player:GetFactionValue(NPC) \>= 0 and A tattered note #18780 | [L81 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L81) Clerics, Tunare, Yeolarn, Bronzeleaf, follower, against, protect, welcome, world's · greeting • Faction Clerics of Tunare #226 100 • Faction King Tearis Thex #279 100 • Faction Anti-mage #5002 75 • QuestReward Faded Gold Training Tunic\* #13590 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 86 | otherwise | [L87 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/felwithea/Yeolarn_Bronzeleaf.lua#L87) undertake, strong, faith, grown, young |
| event\_trade · - | — | return\_items NPC, player, e.trade |

