# Questing system: final proposal and build spec

Status: **approved by Paul**. All questions are answered. This document is the spec for the
implementing agent. No quest code exists yet.

Read this whole file before you start. Where it says **Decided**, Paul chose it. Where it says
**Suggested**, it is a gut call the implementing agent can tune, but keep the intent.

## 0. Final decisions (Paul)

1. **Full quest journal.** A real quest journal screen, like Village Quest and Mebahel's RPG. Not chat only.
2. **First content: basic kill quests.** "Kill X of creature" quests come first. SoulFire comes after them.
3. **EQ names, models and effects.** Use the real EverQuest names, item models and effects.
4. **No factions yet.** No faction checks, no faction grinding in quests.
5. **Timed fail steps: yes.** A step can fail when time runs out (like Guard Willia running away).
6. **Reward item models: EQ models now.** No vanilla base-item look for quest rewards.
7. **Keys:** the quest journal opens with `J`. Move the spellbook from `J` to `V`.
8. **NPC placement:** fixed spots, not random. See "NPC placement" in section 3.

Also agreed earlier and still true:
- Talk and turn-ins use sneak + right-click and clickable chat links. No typed keywords.
- A turn-in always asks for a confirm click. Wrong items are never taken.
- Class quests (SoulFire, epics) are class-locked. Kill quests are open to all classes.
- ~~No multiquesting.~~ It [exists since 2026-12-28](quests.md#giving-and-multiquesting). The mod is single player friendly: tune fights for one player, not a raid.
- Quest mobs respawn in minutes with a placeholder, not hours or days.
- Tradeskills reuse vanilla blocks (crafting table, furnace, smoker, campfire, anvil).
- Timed steps, triggers (a turn-in spawns the next named mob), and named-mob camps are in.

### Review answers (Paul, 2026-12-19)

1. **Grey kills count.** Any kill of the right mob counts, at any con. The reward scales with the average level of
   the mobs actually killed: level 1 mobs pay a level 1 reward, and a level 1 who kills level 50s gets a level 50
   reward. (Built: XP = even-con kill XP at that level x kills x `xp_scale`; coins likewise.)
2. **Quest XP is normal XP.** It pays off XP debt the same way kill XP does.
3. **Placeholders are new code.** Neither bosses nor camps have a placeholder mechanic today; Phase 1 adds one.
4. **Boss kill quests use the real boss timers** (75 to 240 min). Accepted.
5. **No mob burns in daylight, ever** (global, shipped in 0.61.0). Hand-in NPCs that are undead still need
   no-aggro / can't-be-attacked handling in Phase 1.
6. **Questmaster and Stable Master** never take the same villager (and neither takes a librarian trainer).
7. **Class-switch quest reward.** Quest rewards carry `class_change` (codec ready in 0.61.0); the class switch
   quest itself and the picker come later.
8. **Quest items are physical items.** They drop with your corpse like everything else (no special LORE keep).
9. **Real EQ content every chance we get.** Names, items, NPCs and steps follow the real EQ quest. The SoulFire
   example below still has a made-up "Bunker Cell": Phase 1 must redo it against the P99 wiki page (Drom's
   Champagne, Tykar Renlin, Ariska Zimel, the Highpass bank key, Sealed Note).

### Starter city (Paul, 2026-12-19)

The spawn "village" must be a **city**: far, FAR larger than any vanilla village, because story quests need many
NPCs. Plan (gut calls, tune freely):
- One per world, generated near world spawn the first time the world loads (not a vanilla village). Think Freeport
  or Qeynos: walls and gates, several districts (gate/guard district, market, temple, guild halls, docks or
  canals if water is near, a jail for Ariska Zimel, a bank), roughly 200 x 200 blocks or more.
- Built from structure templates (NBT pieces) placed by our own code or a jigsaw structure, so it can grow later.
- Every quest NPC has a fixed, named spot in a district (saved in world data, respawns there if killed).
  Guards patrol. Its own Questmaster, Stable Master and trainers live there too.
- Story quest NPCs (Phase 1 onward) live here instead of "the village nearest spawn".
- It is its own phase (**Phase 0.5**), before SoulFire, since SoulFire's NPCs need it.

### Build status

- **Phase 0 shipped in 0.61.0**: Questmaster in every village, 9 starter kill quests (JSON in
  `data/rpgmmo/rpg_quest/`), quest journal (J), spell book moved to V (one-time migration), HUD tracker (movable
  with K), direction + distance to the quest giver, admin commands. Code in `dev.rpgmmo.quest` and
  `client/quest`. Talking: any right-click on the Questmaster opens its lines (not only sneak + right-click).
- **Phase 0.5 shipped in 0.62.0**: Freeport (`dev.rpgmmo.city`). `City.spot(server, key)` gives saved NPC spots for
  Phase 1: `hall_of_truth`, `hall_of_truth_2` (Kalatrina, Valeron), `jail_cell` (Ariska Zimel), `jailer`, `militia`,
  `market`, `banker`, `guild_1/2`, `plaza`, `gate_n/s/e/w`. Add story NPCs to `City.planNpcs` (data-saved list;
  worlds built before need a one-time top-up of new NPC entries).
- **Phase 1 shipped in 0.63.0**: SoulFire story quest (`rpg_quest/soulfire.json`) on a generic story engine:
  `Story` (talk / combine / give / kill_named / kill_timed steps, timed fail rolls back one step and returns items),
  `QuestItems` (physical quest items, `quest:` / `loot:` / `minecraft:` specs), `QuestNpcs` (story NPCs in Freeport,
  tagged `rpgmmo.qnpc:<id>`), `QuestMobs` (named quest mobs: triggered, city, or a mineshaft camp with a placeholder).
  New story quests are JSON plus NPC/mob entries in those two tables. Admin: `/rpg admin quest step <quest> <n>`.
- **Phase 2 batch 1 shipped in 0.64.0**: Gnoll Slayer, Bonethunder Staff, Shakey's Stuffing, Rare Coins (Nostrolo
  Tambourine). Engine: `collect` steps (`drops` list), `reward_item: "a || b"` choice, `QuestMobs` places
  (mineshaft, pillager outpost) with sites, dungeon NPCs, city NPC offsets outside the walls stand on the ground.
  Still to do: the other class quests (Enchanter, Magician, Monk, Necromancer, Ranger, Rogue, Shadow Knight, Shaman, Wizard...).

## 1. What classic EverQuest quests were like

Research notes from classic EQ (1999 to 2001, through Planes of Power). Sources at the end.

### SoulFire (Paladin, classic era)
Start: Kalatrina Plossen, North Freeport. Four parts:
- **The sealed note**: brew Bog Juice, bake Edible Goo, buy 4 Drom's Champagnes for Tykar Renlin (cycling spawn), give them to the prisoner Ariska Zimel (he is mad in jail), take the key to the Highpass bank, get a Sealed Note. That is a multi-step chain with no combat.
- **Test of Truth**: give a cloth shirt to Altunic Jartin for a Token of Generosity. Give a spider venom sac to Merko Quetalis for a Token of Bravery. Both tokens to Merko spawn Guard Willia. Kill her fast or she escapes and the step fails. Loot the Token of Truth.
- **The hilt**: kill Xicotl in Castle Mistmoore. Rare spawn with a placeholder. Long camp.
- **The sword of faith**: kill Sir Lucan D'Lere in Freeport. His undead form drops a Testimony of Truth. Give it to Valeron Dushire (needs high faction) for the Brilliant Sword of Faith.
- **Final turn-in**: give the note, testimony, hilt and sword to Brother Hayle in Splitpaw. Reward: **SoulFire**, a 2H sword with 5 charges of Complete Heal.

Players remember: hours or days camping Xicotl, grinding faction with bone chips and bandit sashes, and pulling Lucan away from his guards. One player wrote: "2 months, and one flaming sword later, I am one very Happy Paladin of Marr."

### The class epics (Kunark, September 2000)
All 14 classes got an epic weapon quest. It was built on the Paladin's Fiery Avenger quest (the next step after SoulFire). Each one has:
1. A start with keyword dialogue from a scattered NPC.
2. Rare spawn camps in high-level dungeons (Mistmoore, Lower Guk, Sol B, Chardok, The Hole, Kedge Keep, planes).
3. Tradeskill or forage steps (Ranger forages four roots, pottery Runecrested Bowl).
4. Turn-ins in a Give window, sometimes all items at once, sometimes one at a time.
5. A triggered boss spawn from a turn-in, or a raid boss kill.
6. Faction gates on some turn-ins.
7. A NO DROP, LORE reward with a class-defining click or proc.

Examples:
- **Paladin, Fiery Defender**: SoulFire, then Fiery Avenger (Ghoulbane + SoulFire + Miragul's Head, turned in to a 5-minute NPC on Plane of Sky). Then three Tainted Darksteel pieces, each dropped by a raid mob and each cleaned by its own errand sub-quest. Final turn-in to a wandering skeleton in Plane of Fear.
- **Cleric, Water Sprinkler of Nem Ankh**: three orbs, each its own mini-chain (named spawns, a triggered 55 Cleric fight, the Zordak Ragefire event in Sol B). Reward clicks a 96% rez, Reviviscence.
- **Rogue, Ragebringer**: pickpocket two parchment halves (get caught and the room attacks you), a ground spawn book in Plane of Hate, a triggered fight with Renux Herkanor, a triggered fight with General V'ghera. Reward: 40% haste.
- **Ranger, Swiftwind and Earthcaller**: two epic swords, two long lines, one with four zone-specific foraged roots and a pottery combine, plus fights with the Spirit of Venril Sathir and Venril Sathir himself.
- **Shaman, Spear of Fate**: the real progress bar is True Spirit faction. Players logged 20 to 82 turn-ins. Tests of Patience (a long underwater swim past sharks), Wisdom and Might. Final kill: Lord Rak`Ashiir.

### Other iconic quests
| Quest | Type | What makes it iconic |
|---|---|---|
| Testament of Vanear | 2-step drop + gambling | Rare camp in Highpass, a card game of 2-4gp bets with Moodoro, +10 WIS book |
| Stein of Moggok | Travel errand | Collect honeycombs, Erud's Tonic, Kiola Nut, a fish. Needs Ogre faction (Enchanter illusions). Clickable Ogre illusion |
| Journeyman's Boots | Rare camp + gold | Ancient Cyclops camp, Hasten Bootstrutter's 4-hour placeholder rotation, 3250 gold only, multiquest sales |
| Fishbone Earring (Hadden) | Pure camp | 5-6 hour spawn, sits alone, no placeholder. Enduring Breath |
| Paw of Opolla | Branching drops | Several rings skip steps. Fungus Mutant in Upper Guk |
| Qeynos Badge quests | Detective chain | Four badges, four stages, NPCs that take hours to respawn |
| Lambent armor (Bard) | Class armor set | 7 pieces, each with gems, a Lambent Stone and a dungeon drop. Temples eat your items on low faction |
| Coldain Prayer Shawl (Velious) | Tradeskill ladder | 7 tiers, huge tradeskill requirements, ends with Flowing Thought |
| Ring of Dain Frostreaver IV (Velious) | War event | 10 rings. Ring 10 is a scripted defense of Thurgadin: 3 rounds of 7 waves, you command six Coldain with /say commands. Lose if a giant reaches the city. Named after the first player to finish it on Live (Bentos of Povar). |

### What made EQ quests feel epic
- **No quest log and no markers.** Progress lived in your inventory, in what NPCs said, or in faction. (The mod adds a full quest journal instead, per Paul.)
- **NPC dialogue by keyword.** You said bracketed words, or guessed words until an NPC answered. (The mod uses clickable chat links instead.)
- **The Give window ate wrong items.** Turning in was a real commitment. (The mod confirms first, and never takes wrong items.)
- **Rare spawns with placeholders and long timers.** The camp was the content. (The mod uses shorter timers, 15 to 45 minutes.)
- **Faction was a hidden second quest.** Grinding faction was part of the epic. (No factions for now.)
- **Triggers.** The right turn-in could spawn the boss you had to kill next.
- **The reward was a story, not just stats.** A click effect or proc that defines the class.
- **Players told stories about their quest.** Months of work, help from friends, near-failures.

## 2. What the mod already has to build on

| Need | Already in the mod |
|---|---|
| Named mobs with respawn | `boss/Bosses`, `BossDef`, `BossSpawns`: fixed spawn per structure, leash, respawn timer, boss bar, custom abilities |
| Loot from kills | `loot/MobLootTable`, `LootDrops`, loot JSON, corpse loot window. Boss tables drop named items with rarities |
| Custom items | `LootItemDef`: name, base item, rarity, slot, damage, delay, stats, `classes` (class restrictions), flavor text. 429 loot icons exist under `assets/rpgmmo/items/loot/` and `textures/item/loot/`, made with `tools/item_textures` |
| EQ item models in hand | `client/eqmodel/WeaponModels` reads `assets/rpgmmo/eq/weapon_models.json` (loot id -> EQ IT model, built by `tools/eq_weapons/build_map.py`). A new loot id needs an entry in that `loot` map. `tools/eq_weapons/it_names.json` maps real EQ item names to their real EQ models |
| Item icons | `loot/ItemTextures`, `tools/item_textures/auto.py` (`auto_icon`) or a hand-drawn icon; item model JSON under `assets/rpgmmo/models/item/loot/<id>.json` |
| Special item powers | `loot/IconicItems`: click effects (in bag or skill bar) and worn effects, keyed by loot id, with cooldowns and chat text for the item tooltip. 18 EQ items already exist |
| Per-player state | `api/entity/RpgAttachments`: attachments for progress, skills, buffs, mana, etc. |
| Faction | `boss/Factions`: per-player standing map. Only the village faction exists now. **Do not use it for quests yet** |
| NPC interaction | `Trainer`: sneak + right-click a librarian opens clickable chat links (`/rpg learn ...`) |
| Villager NPCs | `StableMaster`: turns an adult villager in a village into a named NPC (gold name, own profession, no trade window). Saves the villager UUID and position in world `SavedData` (`stable_masters`) keyed by village chunk, and rehires if it dies or is missing |
| Money | `loot/Coins`: `balanceCopper`, `give`, `take`, `format`, `offerCost` |
| Commands | `/rpg ...` command tree with admin helpers (`/rpg admin level`) |
| Network | `ProgressionNetwork` custom packets with server side permission checks (see `canDebug`) |
| Level and class | `progression`: class (abbreviations like `PAL`), level 1-50, `XpCurve.MAX_LEVEL = 50`, abilities, spells, songs |

Missing today: custom entities and NPC dialogue. Quest NPCs and quest mobs must reuse vanilla mobs
and villagers, the way bosses and the Stable Master do.

## 3. Final design rules

| # | Topic | Rule |
|---|---|---|
| 1 | Quest journal | Full journal screen, opened with `J`. Tabs: Active, Completed, Failed. Each quest shows name, objectives with progress (for example `3 / 10`), direction and distance to the next step, and the reward |
| 2 | Spellbook key | Moves from `J` to `V`. `V` was free (mod keys are R, Tab, F, C, Backspace, K, and now J = journal) |
| 3 | Talking to a quest NPC | Sneak + right-click a named quest NPC opens clickable chat lines, like the Trainer. Empty hand = talk. Holding an item = the Give step |
| 4 | Keywords | No typing. Clickable lines replace typing. A line may show a bracketed word like EQ, but clicks are enough |
| 5 | Turn-ins | Right-click the NPC with the item in hand, then click a green `[Give ...]` link in chat. A multi-item turn-in lists all needed items at once and consumes them together, after one confirm click. Wrong items are never taken. Server checks every click, like the Trainer does |
| 6 | Faction | None for now. No faction checks and no faction changes from quests |
| 7 | Quest mob spawns | Minutes, not days. A named quest mob respawns in 15 to 45 minutes with a placeholder |
| 8 | Classes | Kill quests are open to all classes. SoulFire and the epics check class (`classes` list on the quest) |
| 9 | Tradeskills | Reuse vanilla blocks. A combine is a recipe with custom items, or a quest step that consumes ingredients at an NPC. No new tradeskill system |
| 10 | Multiquesting | Yes, since 2026-12-28 |
| 11 | Triggers | A turn-in or a step can spawn the next named mob nearby, start a fight, or change an NPC's dialogue. Add a "spawn on quest step" path that reuses the boss spawn code |
| 12 | Group or solo | Solo friendly. Tune fights for one player of the right level, not a raid. Save "war event" style quests for later |
| 13 | Timed fail steps | A step can have a timer. When time runs out the step fails (Guard Willia runs away). The journal shows the failed quest and the player can retry |
| 14 | HUD tracker | Small tracker (top right) that shows the tracked quest and its current objective with progress. Can be turned off in the journal |
| 15 | Journal help | The journal shows direction and distance to the next step's NPC or area. The player can turn this off in the journal to explore instead |
| 16 | Reward items | Real EQ names. EQ item model in hand (`weapon_models.json` loot map), item icon, EQ click or worn effect via `IconicItems` where it fits. Class-locked and LORE (one per player) where EQ says so |
| 17 | Not in v1 | Quest map, companions, branching story choices, shared progress, in-game quest editor. Leave these out |

### NPC placement (approved)

1. **Every village has a Questmaster.** A villager profession, built like the Stable Master, but in
   **100%** of villages (the Stable Master is 50%). An adult jobless/nitwit villager is picked and
   saved in world `SavedData` (UUID, village key, last position). If it dies, another villager takes
   the job after a few minutes. Kill quests come from this villager. Sneak + right-click opens the
   Questmaster dialogue (offer quests, show active kill quests, turn in completed ones). It has no
   vanilla trade window.
2. **Story quest NPCs live in the world spawn village.** The village nearest to world spawn gets the
   named quest NPCs (Kalatrina, Valeron, and so on), each at a fixed spot, saved in world data.
   Find it the same way as the Stable Master does (scan villages near the player, keep the one
   nearest the world spawn; the first time a player walks into a village, the nearest-to-spawn
   village is chosen). Every world has one. It is the home city, like Freeport or Qeynos.
3. **The journal shows direction and distance** to the next step's target (NPC, mob area, or spot).
   Compass direction plus meters. Can be turned off in the journal.
4. **Named quest mobs sit at fixed, saved spots near a matching place.** Pick the spot once (for
   example a mineshaft near the player's home, like bosses do), save it in world data, and keep a
   placeholder mob there. The journal points to the area, and the hint names the place type.
5. **Hand-in NPCs deep in a dungeon** are named undead or spirits (skeleton, ghostly knight) that do
   not attack. Vanilla mobs with a custom name, like bosses use.

Why not random villages for story NPCs: a player may never find the right village, and a villager
can die or wander. Fixed spots near spawn are easy to find and match the EQ static-spawn feel.

## 4. Engine spec

Keep the engine small. Most quests are JSON; only special steps (spawn a boss, a timed fight) need
Java. Datapacks can override the JSON, like bosses and loot.

### Files
```
data/rpgmmo/rpg_quest/<id>.json     quest definitions (kill quests and story quests)
data/rpgmmo/rpg_quest_npc/<id>.json quest NPC definitions (name, model mob/villager, role, offset)
```
Java constants for the rest.

### Step kinds

A quest is an ordered list of steps. A step has exactly one **kind**:

| Kind | Fields | Behavior |
|---|---|---|
| `kill_count` | `mob` (entity id or tag), `count` | Count the player's kills of `mob`. Auto-advances when `count` is reached. This is the Phase 0 kill quest |
| `kill_named` | `mob` (quest mob id), `drop` (loot id, always drops to the player who has the step) | Advances when the player kills the named quest mob |
| `talk` | `npc` (quest NPC id), optional `need_item` | Advances after the player talks to the NPC with the item (if any) in the bag |
| `give` | `npc`, `give` (loot ids or `minecraft:` items), optional `reward_item`, optional `spawn` (quest mob id), optional `timer_seconds`, optional `fail` text | Turn-in. Consumes all listed items after confirm. Gives `reward_item`. Spawns `spawn` nearby. `timer_seconds` starts a timed step |
| `kill_timed` | `mob`, `seconds`, `fail` text | Starts when the previous step ends. If the mob is not killed in `seconds`, the quest goes to Failed and the player can retry the step |
| `goto` | `target` (npc or spot id), radius | Optional: reach a spot. Not needed for Phase 0 |

Common step fields: `id`, `hint` (the line shown in the journal for the current step), `target`
(what the journal points at for direction and distance: a quest NPC id, a quest mob id, or a spot).
If `target` is empty on a `kill_count` step, the journal points at the nearest Questmaster.

Quest fields: `id`, `name`, `category` (`kill` or `story`), optional `classes` (empty = all),
optional `min_level`, `repeatable` (bool), `steps`, and a `reward` block for kill quests:
`coins` (copper) and/or `xp`, optional `item` (loot id).

### Example: kill quest
```json
{
  "id": "zombie_cull",
  "name": "Restless Dead",
  "category": "kill",
  "repeatable": true,
  "steps": [
    { "kind": "kill_count", "id": "kills", "hint": "Cull 8 zombies near the village.",
      "mob": "minecraft:zombie", "count": 8 }
  ],
  "reward": { "coins": 500, "xp": 250 }
}
```

### Example: SoulFire (later phase)
```json
{
  "id": "soulfire",
  "name": "Zimel's Blades",
  "category": "story",
  "classes": ["PAL"],
  "min_level": 35,
  "steps": [
    { "kind": "talk", "id": "start", "hint": "Kalatrina Plossen in the village speaks of a lost smith.",
      "npc": "kalatrina", "target": "kalatrina" },
    { "kind": "give", "id": "note", "hint": "Bring Bog Juice, Edible Goo and the Bunker Cell to the mad prisoner.",
      "npc": "ariska_zimel", "give": ["bog_juice", "edible_goo", "bunker_cell"], "reward_item": "cell_key", "target": "ariska_zimel" },
    { "kind": "give", "id": "truth_tokens", "hint": "Give the two tokens to Merko. Guard Willia will come. Kill her before she escapes.",
      "npc": "merko_quetalis", "give": ["token_of_generosity", "token_of_bravery"], "spawn": "guard_willia", "target": "merko_quetalis" },
    { "kind": "kill_timed", "id": "willia", "hint": "Kill Guard Willia before she escapes!",
      "mob": "guard_willia", "seconds": 60, "fail": "Guard Willia escaped. Return to Merko to try again.", "target": "guard_willia" },
    { "kind": "kill_named", "id": "hilt", "hint": "Xicotl guards a glowing hilt in a mineshaft.",
      "mob": "xicotl", "drop": "glowing_sword_hilt", "target": "xicotl" },
    { "kind": "kill_named", "id": "lucan", "hint": "Kill Sir Lucan D'Lere and take his Testimony of Truth.",
      "mob": "sir_lucan", "drop": "testimony_of_truth", "target": "sir_lucan" },
    { "kind": "give", "id": "faith", "hint": "Give the Testimony of Truth to Valeron Dushire.",
      "npc": "valeron_dushire", "give": ["testimony_of_truth"], "reward_item": "brilliant_sword_of_faith", "target": "valeron_dushire" },
    { "kind": "give", "id": "soulfire", "hint": "Bring all four to Brother Hayle in the dungeon.",
      "npc": "brother_hayle", "give": ["resealed_note", "testimony_of_truth", "glowing_sword_hilt", "brilliant_sword_of_faith"],
      "reward_item": "soulfire", "target": "brother_hayle" }
  ]
}
```

### Java pieces (small classes, in `dev.rpgmmo.quest`)

- `QuestDef`, `QuestStep`, `QuestReward`: codecs, loaded from `rpg_quest/` (like `BossDef`).
- `QuestRegistry`: loads and caches the JSON, reloads on `/reload` (like boss and loot loaders).
- `QuestProgress`: per-player attachment `{quest id -> state (active, done, failed), step index, kill counts, flags}`. Plus `target` expiry info for timed steps. No items or XP in the attachment.
- `QuestNpcs`: `Questmaster` villager profession in every village (saved UUID and position), story NPCs in the spawn village (saved positions), dungeon hand-in NPCs (named non-attacking undead), sneak + right-click routing, cancels the vanilla trade window.
- `QuestMobs`: named quest mobs at fixed saved spots (reuse `Bosses.spawnBoss`/`BossSpawns` where it fits), placeholder + respawn (15 to 45 min), drops for the player on the step, the "spawn on step" path.
- `QuestTalk`: builds the clickable chat dialogue and handles the link commands. Talk state for an NPC (which lines to show: offer, in progress, turn in, done).
- `QuestEvents`: kill listener (kill counts and named kills), `UseEntityCallback` for sneak + right-click, timed step tick, fail and retry.
- `QuestRewards`: grants coins (`Coins`), XP (`progression/Progression`), and items. For kill quests.
- `QuestCommands`: `/rpg quests` (list and hints in chat), `/rpg quest talk <npc> <line>` (chat links), `/rpg quest give ...`, `/rpg admin quest <id> <step>` and `/rpg admin quest reset <id>` for testing (same permission check as `canDebug`).
- `QuestNetwork`: syncs the player's quest list to the client (see below).
- `QuestItems`: registers quest loot items (via existing loot JSON), and EQ click/worn effects in `IconicItems` (for example SoulFire's 5 charges of Complete Heal).

### Client changes

- **Sync packet(s)** from server to client with the player's journal: quest id, name, category, state (active, done, failed), current objective text, progress numbers (`3 / 10`), reward line, and direction/distance to the target (computed server side from the player's position, sent only when tracking is on). Send on login, on any change, and when a player toggles tracking.
- **`QuestJournalScreen`** on `J`: tabs Active, Completed, Failed; a list at left, the selected quest at right with name, objectives and progress, reward, direction and distance, and the tracking toggle. Style it like the existing character sheet (`CharacterPanel`/`SpellBookScreen`), not a copy of the other mods. `J` closes it again.
- **Keybinds** (`client/RpgKeys`): `SPELL_BOOK` default changes from `J` to `V`; add `QUEST_JOURNAL` default `J`, with lang keys in `en_us.json` (for example `key.rpgmmo.quest_journal`: "Quest Journal").
- **Keybind migration**: Minecraft saves binds in `options.txt`. A returning player still has `spell_book` saved as `J`, which would clash with the journal. One time at client startup (after options load, on the first client tick), if the saved spellbook bind is still `J` and a one-time flag has not been set, set the spellbook bind to `V`, save options, and set the flag. If the player later binds it back to `J` on purpose, do not touch it again. Both keys stay rebindable in Controls.
- **HUD tracker** (`client/hud`): small top-right panel with the tracked quest, its current objective and progress. Off switch in the journal. Keep it out of the way of existing HUD elements; reuse the HUD edit screen conventions.
- **Click handling**: the chat links call `/rpg quest ...` commands; the server checks every click like the Trainer does. No client trust.

## 5. Content, in order

### Phase 0: Basic kill quests (first — start here)

Goal: a complete, playable slice: Questmaster, kill tracking, journal screen, HUD tracker, rewards.

- **Questmaster** in every village (see placement). Sneak + right-click opens clickable lines:
  "What can I do for the village?", "[Show my quests]", active quests with progress, and turn-in
  when a quest is ready.
- **Quest pool** (JSON, data-driven, easy to add more). Suggested starter set:
  - L1: Restless Dead (8 zombies), Rattling Bones (6 skeletons), Web of Trouble (5 spiders).
  - L5: Green Menace (5 creepers), Silent Stingers (6 cave spiders).
  - L10: Bog Spirits (8 drowned), Ashen Dead (6 husks), Graveyard Shift (8 bogged or strays).
  - L15+: one named-boss kill quest (kill a boss from `rpg_boss/` once).
- The Questmaster offers **2 to 3** kill quests at a time, picked from the pool by the player's level.
  The pool refills after turn-in. Questmaster is a quest source only; no goods shop.
- **Counting**: a kill counts for the player who gets the kill (player or player's pet, same rule as
  loot drops). Only counts while the quest is active.
- **Completion**: auto-completes at the count, then the player returns to the Questmaster (or any
  Questmaster) and clicks the turn-in line. The journal moves it to Completed. Repeatable quests
  can be taken again.
- **Rewards**: XP and coins, scaled to the level (suggested: about 30 minutes of normal kills
  worth of XP plus a few silver/copper; exact numbers are tunable). A named-boss kill quest can
  give a loot item.
- **Journal + tracker**: this phase is the first user of the screen and the HUD tracker.
  Direction and distance point at the Questmaster or village while the quest is active.
- **Admin**: `/rpg admin quest` helpers so the implementing agent and Paul can test without grinding.
- **Datapack overrides** work for `rpg_quest/` files.

Out of Phase 0: story NPCs, SoulFire, turn-ins of items, timed steps.

### Phase 1: SoulFire for Paladins (first story quest)

Level 35 to 45, Paladin only. Proves the rest of the engine: dialogue, give, named kills,
trigger, timed fail, reward with charges.

- **Kalatrina Plossen** (named villager in the world spawn village, fixed spot). Talk starts the quest.
- **The note chain**: three simple items (Bog Juice, Edible Goo, Bunker Cell). Get them from a brewer villager (trade) or a drop. Give all three to the "mad prisoner" named zombie near spawn. He gives the key. The key opens a named mob camp.
- **Test of Truth**: give a cloth shirt (any wool/leather tunic) to Altunic Jartin for a Token of Generosity. Give a spider venom sac to Merko Quetalis for a Token of Bravery. Both tokens to Merko spawn Guard Willia nearby. She runs after 60 seconds. Kill her or the step fails and the player can retry.
- **Xicotl**: named cave spider boss in a mineshaft, placeholder is a normal cave spider, 30 minute respawn. Drops the Glowing Sword Hilt (always for the player on the step).
- **Timed steps**: Guard Willia runs after 60 seconds and the step fails. The journal shows the failed quest, and the player can retry.
- **No faction**: Valeron takes the Testimony of Truth without a faction check.
- **Sir Lucan**: named vindicator at a pillager outpost or a Freeport-like manor. Killing him spawns his undead form. Drops the Testimony of Truth. Give it to Valeron (named villager in the spawn village) for the Brilliant Sword of Faith.
- **Brother Hayle**: named skeleton in a dungeon that does not attack. Final turn-in of all four items.
- **Reward: SoulFire**. 2H sword, Paladin only, LORE, 5 charges of Complete Heal, EQ model and name. Suggested recharge: redoing the last step, or unlimited if that feels better.
- **Player story goal**: the first "I did it" item in the mod.

### Phase 2: Class quest weapons, level 20 to 35 (all 14 classes)

Smaller versions for every class, like the Lambent armor and the class weapon quests. Each has 2 to
3 steps, one named kill, one errand or give. Rewards set the class identity early. This gives every
class a taste before the epics.

### Phase 3: The 1.0 epics, level 46 to 50 (all 14 classes)

One epic per class. Decided: use the real EQ names, models and effects.
- 4 to 6 steps each, 2 to 3 rare named camps, one trigger fight, one final named.
- Rewards with a defining click or worn effect (Cleric rez, Rogue haste, Paladin Complete Heal, Shaman slow).
- No faction grinding. No raid sizes.
- Tradeskill steps become vanilla recipe combines or NPC gives.
- Rewards are class-locked, LORE, and shown in the character sheet.

### Phase 4: World quests and events

- **Tradeskill ladder** like the Coldain Prayer Shawl: one quest chain that walks through vanilla crafting, cooking and smithing.
- **A Ring War style event**: defend a village for 3 waves, command Coldain-like allies with clicks, win the final named. Use the boss spawn and village systems.
- **Repeatable quests** at the Questmaster for small rewards.

## 6. Notes for the implementing agent

- Follow the project release rules: bump `mod_version` (MINOR for this feature), add a
  `dist/CHANGELOG.md` entry, run `python3 tools/sync_changelog.py`, replace the old jar in `dist/`,
  build with `./gradlew build --console=plain`.
- New EQ reward items need: a loot item entry (or quest item in a quest item list), an item icon
  (hand-drawn or `tools/item_textures/auto.py`), an item model JSON, and an entry in
  `assets/rpgmmo/eq/weapon_models.json` `loot` map (real EQ names already map via
  `tools/eq_weapons/it_names.json`; rebuild with `python3 tools/eq_weapons/build_map.py`).
- Do not use `Factions` in quests.
- Do not hard-kill the player or eat items on a failed turn-in. Wrong items are never taken.
- Keep the engine data-driven: adding a kill quest should be a new JSON file, no Java.
- The client cannot be viewed in the workspace (headless). Say clearly in the release notes what
  was checked by build and what needs an in-game check.
- Test hooks: `/rpg admin quest <id> <step>`, `/rpg admin quest reset <id>`, a debug way to set
  kill counts. Give the Questmaster a testable spawn path like `/rpg admin stablemaster`.

## 7. Answered questions log

1. Quest log: **full quest journal screen** on `J`, with Active/Completed/Failed tabs, objectives,
   progress, direction and distance, rewards, and a HUD tracker that can be turned off.
2. First quests: **basic kill quests** (Phase 0), then SoulFire (Phase 1).
3. Names and effects: **copy real EQ names, models and effects**.
4. Factions: **none for now**.
5. Timed fail steps: **yes**.
6. Reward item models: **EQ models now**.
7. Key: **`J` = quest journal, `V` = spellbook** (with a one-time migration for returning players).
8. NPC placement: **approved**: Questmaster in every village; story NPCs in the world spawn
   village; named quest mobs at fixed saved spots near matching places; dungeon hand-in NPCs are
   non-attacking named undead; the journal shows direction and distance (toggleable).

## Sources
- Project 1999 wiki: [Zimel's Blades (SoulFire)](https://wiki.project1999.com/Zimel%27s_Blades_(SoulFire)), [The Fiery Avenger](https://wiki.project1999.com/The_Fiery_Avenger), [Class Epic Quest List](https://wiki.project1999.com/Class_Epic_Quest_List), [Paladin Epic Quest](https://wiki.project1999.com/Paladin_Epic_Quest), [Cleric Epic Quest](https://wiki.project1999.com/Cleric_Epic_Quest), [Rogue Epic Quest](https://wiki.project1999.com/Rogue_Epic_Quest), [Ranger Epic Quest](https://wiki.project1999.com/Ranger_Epic_Quest), [Shaman Epic Quest](https://wiki.project1999.com/Shaman_Epic_Quest), [Category:Quests](https://wiki.project1999.com/Category:Quests), [EverQuest Timeline](https://wiki.project1999.com/EverQuest_Timeline), [Testament of Vanear](https://wiki.project1999.com/Testament_of_Vanear_Quest), [Journeyman's Boots](https://wiki.project1999.com/Journeyman%27s_Boots_Quest), [Hadden](https://wiki.project1999.com/Hadden), [Paw of Opolla](https://wiki.project1999.com/Paw_of_Opolla_Quest), [Qeynos Badge Quests](https://wiki.project1999.com/Qeynos_Badge_Quests), [Lambent](https://wiki.project1999.com/Lambent), [Coldain Prayer Shawl Quests](https://wiki.project1999.com/Coldain_Prayer_Shawl_Quests), [10th Coldain Ring Quest](https://wiki.project1999.com/10th_Coldain_Ring_Quest), [Multiquest](https://wiki.project1999.com/Multiquest), [NPC](https://wiki.project1999.com/NPC)
- Allakhazam: [SoulFire item comments](https://everquest.allakhazam.com/db/item.html?item=434), [Cleric Epic](https://everquest.allakhazam.com/db/quest.html?p=7&quest=757), [10th Coldain Ring](https://everquest.allakhazam.com/db/quest.html?quest=1291)
- Fan guides: [bonzz.com SoulFire](https://www.bonzz.com/soulfire.htm), [bonzz.com Coldain](http://www.bonzz.com/coldain.htm), [EQProgression](https://www.eqprogression.com/), [Plane of Knowledge Stein of Moggok](https://planeofknowledge.org/EQProgression/Classic/stein-of-moggok.html)
- EverQuest manual: [projectreturnhome PDF](https://projectreturnhome.americommerce.com/books/eq_manual.pdf)
- Reference mods (features only, not code): [Village Quest](https://modrinth.com/mod/village-quest), [Mebahel's RPG - Villager Quests and Companions](https://modrinth.com/mod/mebahels-rpg-villager-quests-and-companions)

Caveat: exact spawn timers, drop rates and faction numbers come from Project 1999 (a classic-era re-creation), not from verifiable 1999 Live data. Treat them as flavor, not as facts to copy.
