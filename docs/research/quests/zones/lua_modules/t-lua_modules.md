# lua\_modules · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[client ext](#t02348) · [command](#t02349) · [directional](#t02350) · [entity list ext](#t02351) · [general ext](#t02352) · [items](#t02353) · [mob ext](#t02354) · [npc ext](#t02355) · [string ext](#t02356) · [thread manager](#t02357) · [velious quest helper](#t02358)

## T02348

**client ext** · dialogue, module · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/client_ext.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Client:Faction · - | — | SetFactionLevel2 self:CharacterID(), faction\_id, faction\_value, temp |
| Client:GiveCash · - | — | AddMoneyToPP copper, silver, gold, platinum, true |
| Client:GiveCash · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/client_ext.lua#L23) receive |
| Client:GiveCash · - | — | [L62 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/client_ext.lua#L62) variable |
| Client:Race · - | — | [L120 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/client_ext.lua#L120) Eye, Zomm |
| Client:ForeachHateList · - | — | cond cond ent.ent, ent.hate, ent.damage, ent.frenzy |
| Client:ForeachHateList · 210 | cv | func func ent.ent, ent.hate, ent.damage, ent.frenzy |
| Client:CountHateList · - | — | cond cond ent.ent, ent.hate, ent.damage, ent.frenzy |

## T02349

**command** · dialogue, module · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/command.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| eq.DispatchCommands · 15>17 | command → access \> NPC:Admin() | [L18 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/command.lua#L18) Access, level, high |
| eq.DispatchCommands · 15 | command | func func e |

## T02350

**directional** · module · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/directional.lua)

See the source for control flow or shared behavior.

## T02351

**entity list ext** · module · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/entity_list_ext.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| EntityList:Foreach · - | — | cond cond ent |
| EntityList:Foreach · 4 | cv | func func ent |
| EntityList:Count · - | — | cond cond ent |

## T02352

**general ext** · module · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/general_ext.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| eq.SelfCast · - | — | Spell Spell spell\_id |

## T02353

**items** · dialogue, module · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/items.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| items.check\_turn\_in · 26>34>35 | keepitems == 1 → add ~= nil and add.valid and trade\_check\[curkey\] ~= nil and trade\_check\[curkey\] ~= 0 → trade\_check\[curkey\] == add.ID | AddQuestLoot add.ID |
| items.check\_turn\_in · 26>34>35>43>45>46 | keepitems == 1 → add ~= nil and add.valid and trade\_check\[curkey\] ~= nil and trade\_check\[curkey\] ~= 0 → trade\_check\[curkey\] == add.ID → text ~= nil or emote ~= nil → required\_items ~= 0 → text ~= nil | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/items.lua#L47) variable |
| items.check\_turn\_in · 26>34>35>43>45>48 | keepitems == 1 → add ~= nil and add.valid and trade\_check\[curkey\] ~= nil and trade\_check\[curkey\] ~= 0 → trade\_check\[curkey\] == add.ID → text ~= nil or emote ~= nil → required\_items ~= 0 → emote ~= nil | [L49 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/items.lua#L49) variable |
| items.check\_turn\_in · 78>83>86>87 | trade\_check\[key\] ~= nil and trade\_check\[key\] ~= 0 → inst ~= nil and inst.valid → trade\_check\[key\] == itemid → keepitems == 0 | ItemInst ItemInst |
| items.check\_turn\_in · 78>83>86>92>94 | trade\_check\[key\] ~= nil and trade\_check\[key\] ~= 0 → inst ~= nil and inst.valid → trade\_check\[key\] == itemid → keepitems == 0 and text ~= nil → required\_items ~= 0 | [L95 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/items.lua#L95) variable |
| items.check\_turn\_in · 184 | keepitems == 1 | DeleteQuestLoot item1, item2, item3, item4 |
| items.return\_items · 210>214>221 | inst ~= nil and inst.valid → not npc:GetQuestLoot(itemid) → otherwise | SummonItem none · charges, 9999, true |
| items.return\_items · 210>214>221>225>226 | inst ~= nil and inst.valid → not npc:GetQuestLoot(itemid) → otherwise → npc:CanTalk() → not text | [L227 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/items.lua#L227) item · variable |
| items.return\_items · 210>214>221>225>228 | inst ~= nil and inst.valid → not npc:GetQuestLoot(itemid) → otherwise → npc:CanTalk() → text ~= "" | [L229 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/items.lua#L229) variable |
| items.return\_items · 265 | money == true | AddMoneyToPP trade.copper, trade.silver, trade.gold, trade.platinum, true |
| items.count\_handed\_item · 291>292>296>299>300 | inst ~= nil and inst.valid → inst.ID \> 0 and (itemid1 == inst.ID or itemid2 == inst.ID or itemid3 == inst.ID or itemid4 == inst.ID or itemid5 == inst.ID or itemid6 == inst.ID or itemid7 == inst.ID or itemid8 == inst.ID) → min\_count \> 1 → count \< min\_count and (text ~= nil or emote ~= nil) → text ~= nil | [L301 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/items.lua#L301) variable |
| items.count\_handed\_item · 291>292>296>299>302 | inst ~= nil and inst.valid → inst.ID \> 0 and (itemid1 == inst.ID or itemid2 == inst.ID or itemid3 == inst.ID or itemid4 == inst.ID or itemid5 == inst.ID or itemid6 == inst.ID or itemid7 == inst.ID or itemid8 == inst.ID) → min\_count \> 1 → count \< min\_count and (text ~= nil or emote ~= nil) → emote ~= nil | [L303 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/items.lua#L303) variable |
| items.count\_handed\_item · 319>322>324>326 | min\_count \> 1 → remainder \<= 1 and remainder ~= 0 → mq\_loot\["item" .. i\] ~= nil → mqitem ~= nil and mqitem.valid | AddQuestLoot mqitem.ID |
| items.count\_handed\_item · 350 | clear\_loot | DeleteQuestLoot itemid1, itemid2, itemid3, itemid4 |
| items.count\_handed\_item · 350>354 | clear\_loot → itemid5 \> 0 | DeleteQuestLoot itemid5, itemid6, itemid7, itemid8 |

## T02354

**mob ext** · module · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/mob_ext.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Mob:ForeachHateList · - | — | cond cond ent.ent, ent.hate, ent.damage, ent.frenzy |
| Mob:ForeachHateList · 6 | cv | func func ent.ent, ent.hate, ent.damage, ent.frenzy |
| Mob:CountHateList · - | — | cond cond ent.ent, ent.hate, ent.damage, ent.frenzy |

## T02355

**npc ext** · module · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/npc_ext.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| NPC:ForeachHateList · - | — | cond cond ent.ent, ent.hate, ent.damage, ent.frenzy |
| NPC:ForeachHateList · 6 | cv | func func ent.ent, ent.hate, ent.damage, ent.frenzy |
| NPC:CountHateList · - | — | cond cond ent.ent, ent.hate, ent.damage, ent.frenzy |

## T02356

**string ext** · module · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/string_ext.lua)

**Inputs** · %a

See the source for control flow or shared behavior.

## T02357

**thread manager** · module · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/thread_manager.lua)

See the source for control flow or shared behavior.

## T02358

**velious quest helper** · dialogue, quest lead, module · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua)

**Inputs** · trigger

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L118 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L118) corroded, crushed, protect, require, create |
| file · - | — | [L119 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L119) breastplate, possession, corroded, diamonds, flawless |
| file · - | — | [L120 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L120) Protection, vambraces, corroded, emeralds, flawed, plate · trade |
| file · - | — | [L121 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L121) corroded, emeralds, bracers, crushed, require · request, directions |
| file · - | — | [L122 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L122) Protecting, protection, gauntlets, important, corroded, crushed · request |
| file · - | — | [L123 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L123) salvageable, techniques, sapphires, anything, corroded · directions |
| file · - | — | [L124 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L124) Boots, However, comfortable, available, corroded, crushed, always · request, directions |
| file · - | — | [L128 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L128) sensitive, corroded, crushed, protect, require |
| file · - | — | [L129 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L129) spectacular, corroded, diamonds, flawless, magical |
| file · - | — | [L130 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L130) Protection, corroded, emeralds, sleeves, flawed, chain · trade |
| file · - | — | [L131 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L131) corroded, emeralds, bracers, crushed, require · request, directions |
| file · - | — | [L132 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L132) Protecting, protection, gauntlets, important, corroded, crushed · request |
| file · - | — | [L133 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L133) ingredients, salvageable, techniques, sapphires, anything · directions |
| file · - | — | [L134 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L134) protection, protected, corroded, crushed, portion · request, directions, question |
| file · - | — | [L138 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L138) enchanted, crushed, pieces, turban, flame · request |
| file · - | — | [L139 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L139) enchanted, emeralds, pristine, receive, wildest · request |
| file · - | — | [L140 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L140) spellcasters, possession, enchanted, sleeves, create · request |
| file · - | — | [L141 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L141) Seek, wristguard, enchanted, sapphires, acquired, crushed · request, directions |
| file · - | — | [L142 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L142) Three, pantaloons, enchanted, leggings, nephrite, fine |
| file · - | — | [L143 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L143) Three, interesting, enchanted, harnessed, combined, footwear |
| file · - | — | [L144 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L144) enchanted, crushed, gloves, imbue, power · request, directions |
| file · - | — | [L150 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L150) sapphires, corroded, crushed, protect, require |
| file · - | — | [L151 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L151) breastplate, possession, corroded, marbles, sturdy |
| file · - | — | [L152 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L152) Protection, jaundiced, vambraces, corroded, plate, price · trade |
| file · - | — | [L153 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L153) corroded, bracers, crushed, require, travels · request, directions |
| file · - | — | [L154 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L154) Protecting, protection, gauntlets, important, corroded, crushed · request |
| file · - | — | [L155 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L155) salvageable, techniques, sapphires, anything, corroded · directions |
| file · - | — | [L156 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L156) Boots, However, comfortable, available, corroded, crushed, emerald · request, directions |
| helper.quest\_text · 166>168 | \_faction \<= faction → e.message:findi(trigger) | [L172 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L172) variable |
| helper.quest\_text · 176 | otherwise | [L177 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L177) entrust, quest |
| helper.quest\_text\_skyshrine · 183>185 | \_faction \<= faction → e.message:findi(trigger) | [L189 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L189) variable |
| helper.quest\_text\_skyshrine · 193 | otherwise | [L194 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L194) Claws, Veeshan, dedication, prove, speak · directions |
| helper:quest\_turn\_in · 201>203 | faction \<= faction\_req → item\_lib.check\_turn\_in(event.self, event.trade, quest.turn\_in) | callback callback self, event • QuestReward variable quest.reward · XP 100 · coin 0c 0s 0g 0p |
| helper:quest\_turn\_in · - | — | return\_items event.self, event.other, event.trade |
| helper.thurg\_armor\_faction · - | — | Faction Coldain #COLDIAN 75 |
| helper.thurg\_armor\_faction · - | — | Faction Dain Frostreaver IV #DAIN 18 |
| helper.thurg\_armor\_faction · - | — | Faction Kromzek #KROMZEK -1 |
| helper.thurg\_armor\_faction · - | — | Faction Yeti #KROMRIF -37 |
| helper:thurg\_armor\_success · - | — | [L226 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L226) reward, smiles, warmly, hands, done · gratitude · variable |
| helper.skyshrine\_armor\_faction · - | — | Faction Claws of Veeshan #CoV 75 |
| helper.skyshrine\_armor\_faction · - | — | Faction Yelinak #YELINAK 18 |
| helper.skyshrine\_armor\_faction · - | — | Faction Kromzek #KROMZEK -37 |
| helper:skyshrine\_armor\_success · - | — | [L240 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L240) Excellent, Wear, returning, complete, promised, bargain, fashion |
| helper.kael\_armor\_faction · - | — | Faction Kromzek #KROMZEK 75 |
| helper.kael\_armor\_faction · - | — | Faction Yeti #KROMRIF 18 |
| helper.kael\_armor\_faction · - | — | Faction King Tormax #KINGTORMAX 18 |
| helper.kael\_armor\_faction · - | — | Faction Claws of Veeshan #CoV -37 |
| helper:kael\_armor\_success · - | — | [L257 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L257) reward, smiles, warmly, hands, done · gratitude · variable |

