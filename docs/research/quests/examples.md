# Reading a quest across sources

[Catalog](README.md) · [Epic checkpoints](epics.md) · [Method](method.md)

## Classic · Dill Fireshine, Greater Faydark

[Open the NPC record](zones/gfaydark/t-gfaydark.md#t01365) · [TAKP dialogue and trades](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L4-L78)

The greeting leads to a conversation about orcs. Asking about saboteurs, hunting pawns or intercepting a runner reaches different responses depending on faction. Check each topic separately. A character can receive instructions on one branch and a refusal on another.

| Trade | Conditions and result |
|---|---|
| Two [Orc Hatchets](../items/records/12000.md#item-12108) | Faction value at least 100. Award 2,500 XP, a random copper amount and two separate draws from four weapons. A further roll below 0.5 adds a third draw. Each draw can choose a Tarnished Scimitar, Tarnished Bastard Sword, Cast-Iron Rapier or Tarnished Battle Axe. |
| [Sealed letter](../items/records/18750.md#item-18840) | The second trade branch uses item 18840. The reward is a Longbow, 23,400 XP and coin. Do not copy the hatchet faction condition into this branch. |
| [Runner Pouch](../items/records/13000.md#item-13226) | Faction value at least 100. Grant 21,800 XP, randomized coin and a draw from the leather and raw-hide pool. |

The hatchet exchange changes five standings. Faydark’s Champions gain 10, King Tearis Thex, Clerics of Tunare and Soldiers of Tunare each gain 2, and Crushbone Orcs lose 2. In the action sheet search T01365, branch 48, then 48>57 for the extra draw. This is a case where merging repeated grants into a single reward list loses behavior.

## Classic · Hasten Bootstrutter, Rathe Mountains

[TAKP](zones/rathemtn/t-rathemtn.md#t03815) · [Quarm](zones/rathemtn/q-rathemtn.md#q04063) · [IdleQuest](zones/rathemtn/i-rathemtn.md#i05828) · [P99 quest account](https://wiki.project1999.com/Journeyman%27s_Boots_Quest)

Hasten initially stops to ask why the player approached him. The boots topic opens a trade offer. Asking about the offer reveals two items and the payment. Each ingredient has a further response about where to look. The Shadowed Rapier advice stresses haste. The ring discussion points toward scattered cyclopes and their desert survivor.

The [TAKP hand-in](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Hasten_Bootstrutter.lua#L22-L26) checks for Ring of the Ancients 12268, Shadowed Rapier 7100 and **325 platinum**. IdleQuest checks the same value in **3,250 gold** and has a response for partial offers. Preserve the denomination until the relevant trade helper’s conversion behavior is verified. The grant is [Journeyman's Boots 2300](../items/records/02250.md#item-2300) and 1,250 XP. The [historical item note](../items/examples.md#item-2300) explains the earlier Drelzna source.

## Kunark · Two NPCs named Kaiaren

[First actor](zones/trakanon/t-trakanon.md#t05374) · [Second actor](zones/trakanon/t-trakanon.md#t05377)

Look up both [1683](../items/records/01500.md#item-1683) and [10652](../items/records/10500.md#item-10652) in the TAKP item-role sheet. They share the label Celestial Fists. The first is used as a hand-in and can be returned. The second is the epic reward. The Book of Celestial Fists 1689 also appears between steps. Matching only names would make an intermediate transaction look like completion.

## Velious · Argash and the shared armor helper

[Argash](zones/thurgadina/t-thurgadina.md#t05204) · [Shared helper](zones/lua_modules/t-lua_modules.md#t02358) · [Faction and trade logic](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L198-L210)

Argash offers seven ranger armor exchanges. Each row is an alternative. The boots exchange needs Corroded Chain Boots 24938 and three Crushed Black Marbles 25833 for Runed Scout’s Boots 31020. The shared helper tests a faction **rank** at or below 3, calls the success handler and awards 100 XP. This comparison differs from Dill’s numeric standing threshold. Search the actions sheet for armor exchange and quest_turn_in to see both the per-slot recipe and the enclosing faction check.

## Luclin · Elder Animist Dumul

[Shar Vahl encounter](zones/sharvahl/t-sharvahl.md#t04308) · [Script branch](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sharvahl/Elder_Animist_Dumul.lua#L26-L45)

The three early item checks at line 26 are alternatives. The later exchange at line 38 requires both 9055 and 9056 and gives those items back with two more. The final award contains two claws with the same name and distinct IDs, 8496 and 8495. Preserve the full bundle. A system that only reads one reward ID loses half the pair.

## Planes of Power · Mavuin and the Tribunal

[Mavuin](zones/pojustice/t-pojustice.md#t02910) · [The Tribunal](zones/pojustice/t-pojustice.md#t02960) · [Seer Mal Nae-Shi](zones/poknowledge/t-poknowledge.md#t03132) · [Quarm flagging guide](https://www.pqdi.cc/pop-flagging)

| State in TAKP | How to reach it |
|---|---|
| mavuin 1 | Ask Mavuin for information while the state is zero. Hailing alone follows a separate branch. |
| mavuin 2 | Ask the Tribunal about Mavuin after earning at least one qualifying trial mark. The named helper counts marks. |
| mavuin 3 | Return to Mavuin and hail him with state 2. Higher-state responses do not repeat the same transition. |
| seventh 1 | The separate knowledge branch tests six marks or prior completion. The first successful pass sets seventh. |

[The Tribunal’s conditions](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L192-L252) distinguish ordinary progression from the additional six-mark objective. The [Seer’s conversation](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poknowledge/Seer_Mal_Nae-Shi.lua#L373-L390) checks sitting for meditation and unlocking memories. Follow the helper calls for temporary checklist flags, conversion conditions and cleanup. Keep the subsequent GM-only branch away from ordinary player dialogue.
