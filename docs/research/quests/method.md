# How to read the quest atlas

[Catalog](README.md) · [Zone directory](zones.md) · [Worked examples](examples.md)

## Evidence and provenance

| Prefix | Reference | Selection |
|---|---|---|
| T | [EQMacEmu quests](https://github.com/EQMacEmu/quests/tree/32a97f184674f37eaba375fa0cbe50044386f6c8) and [TAKP database](https://github.com/EQMacEmu/Server/tree/c905527b09e5681e77b209fadaf12531e13e7cde/utils/sql/database_full) | All 5,548 Lua files including shared helpers. Primary reconstruction through Planes of Power. |
| Q | [Quarm quests](https://github.com/SecretsOTheP/quests/tree/57bd492d5abf9961fa547fcfe53a775ea2ff3e25) and [database](https://github.com/SecretsOTheP/EQMacEmu/tree/4e606e2357585f4e9c3b8fffc67995c12950e03b/utils/sql/database_full) | All 5,859 Lua files. Alternate rules and custom encounters. SQL changes packaged separately in the quest repository were not applied. |
| I | [IdleQuest content](https://github.com/brynnb/idlequest-content/tree/8371fc940b9b6a2d59eb3c401de5654a11db444b) | 8,024 effective Lua files plus seven maintained helper modules. Community comparison for Classic to Velious. Its wider database contains material outside that era. |

TAKP and Quarm use the same archive set as the [item research](../items/method.md#source-register). IdleQuest ZIP SHA-256 is 2ee624ef08cd1de6d3f6cdd44576ec80a8c7c43a1e386c20098dfeb8a6df2dd4. The projects share history. Cross-source agreement is not independent proof. The [P99 quest category](https://wiki.project1999.com/Category:Quests) was inaccessible for bulk retrieval. The linked wiki titles come from references in the downloaded files. They have not all been independently verified.

## Reconstructing one conversation

1. Pick one source. Filter the roster by numeric ID and the zone index by short name. Check aliases, prefixes, duplicate names, unplaced NPCs and registered encounter callbacks. A file key such as T01365 identifies a file in this research snapshot. It is not an EQ NPC or quest ID.
2. Locate the matching function. The path 48>57 means the condition starting at line 57 is inside the branch beginning at 48. A dash means no enclosing conditional was recorded. Otherwise means the preceding tests failed. Preserve order, fall-through, early returns and helper calls. Rows collect evidence by branch. The source lines determine actual execution order.
3. The condition table retains a condensed expression. NPC means e.self and player means e.other in this display, which can be a different actor in combat or helper contexts. Keywords may be substring tests, patterns, case-insensitive searches or alternatives. Items in one literal trade table are presented together. Repeated IDs can require multiple copies. A list of mentions is not a single mandatory bundle when the condition contains alternatives.
4. Follow the line link for wording and context. Square brackets are topics offered in the speech. Other cues are extracted names, numbers, salient words and heuristic intent tags. Tags can be wrong. The dialogue sheet also captures messages, emotes, non-NPC speakers and strings stored for later use. A dynamic call can produce several lines or none. A stored string and its caller can both appear. The follow-up sheet tries normalized substring matching within the same file. It cannot prove a valid next step.
5. Confirm grants against the action and item rows. QuestReward, direct grants, cursor grants, random pools, removals and NPC inventory changes have different meanings. The research preserves coin denominations, faction IDs and signed changes where available. Verify random selection, fallback trades, partial returns, repeatability and ownership of each grant. A handoff edge means matching item ID in the same source. Common currency, returned items and duplicate names can create unrelated edges.
6. Inspect flags, timers, signals, encounter registration and spawn dependencies. A set or deletion can happen outside the NPC file. Global key readers are possible textual matches only. Test the source-specific rules before drawing conclusions about scope, expiration, lockouts, failure recovery and access.

## Evidence files

All tables are UTF-8 TSV. ∅ represents an empty or null field. Some punctuation-led cells have a protective leading apostrophe. Read as text to preserve keys. Use the file key, function and source line together. Each file manifest lists a pinned source URL and a SHA-256 calculated after removing an initial byte order mark and normalizing CRLF to LF. The dialogue fingerprints are shortened SHA-256 hashes of call expressions or stored literals. Emote fingerprints use the full message hash.

| Evidence | TAKP | Quarm | IdleQuest |
|---|---|---|---|
| File manifest and source links | [T](evidence/t-files.tsv) | [Q](evidence/q-files.tsv) | [I](evidence/i-files.tsv) |
| All NPCs and emote groups | [T](evidence/t-npc.tsv) | [Q](evidence/q-npc.tsv) | [I](evidence/i-npc.tsv) |
| Script association evidence | [T](evidence/t-bindings.tsv) | [Q](evidence/q-bindings.tsv) | [I](evidence/i-bindings.tsv) |
| Functions and line ranges | [T](evidence/t-events.tsv) | [Q](evidence/q-events.tsv) | [I](evidence/i-events.tsv) |
| Ordered tests and keywords | [T](evidence/t-conditions.tsv) | [Q](evidence/q-conditions.tsv) | [I](evidence/i-conditions.tsv) |
| Spoken and stored text references | [T](evidence/t-dialogue.tsv) | [Q](evidence/q-dialogue.tsv) | [I](evidence/i-dialogue.tsv) |
| Database speech and combat events | [T](evidence/t-emotes.tsv) | [Q](evidence/q-emotes.tsv) | [I](evidence/i-emotes.tsv) |
| Rewards and side effects | [T](evidence/t-actions.tsv) | [Q](evidence/q-actions.tsv) | [I](evidence/i-actions.tsv) |
| Item role, ID, name and branch | [T](evidence/t-items.tsv) | [Q](evidence/q-items.tsv) | [I](evidence/i-items.tsv) |
| Faction ID to name | [T](evidence/t-factions.tsv) | [Q](evidence/q-factions.tsv) | [I](evidence/i-factions.tsv) |
| Parsing exceptions | [T](evidence/t-review.tsv) | [Q](evidence/q-review.tsv) | [I](evidence/i-review.tsv) |

Script association distinguishes numeric filenames, exact and normalized names supported by a shared spawn zone, global names, unplaced names and registered NPC events. The NPC zone index also includes placement-only rows. Named callbacks inside loops may rely on runtime IDs that do not resolve statically. Numeric constants are best-effort and can be shadowed. An empty script is excluded from name matching. The NPC faction field is an NPC faction group, distinct from individual faction IDs in reward calls.

For database speech, join the NPC emote group to the group column in the same source. The row ID identifies the entry in npc_emotes. Event and channel labels follow the [TAKP enumeration](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/common/emu_constants.h#L169-L188). Keep multiple rows per event and check the server-specific selection logic. The [IdleQuest data directory](https://github.com/brynnb/idlequest-content/tree/8371fc940b9b6a2d59eb3c401de5654a11db444b/data/npc_emotes) and the T and Q database archives above contain the underlying text.

## Review queue

The research used static syntax analysis without executing source scripts. No third-party runtime code was added. It recognizes common calls, shared Velious exchanges, explicit item tables, named constants, branch tests and many encounter events. It does not fully evaluate variable contents, loops, helper calls, randomized dialogue, interpolated text, every alternate scripting idiom or server-side default responses. Condensed expressions can be truncated at 320 characters. Use the pinned file for exact values.

- **Q04810** has an early return followed by further statements in the Sleeper encounter. Branch recovery omitted the return for analysis. Never assume subsequent statements are reachable.
- **I03755, I04993 and I05055** have non-Lua header lines. The recovered portions are partial. **I07638** is a utility file with no recovered syntax tree. All five files remain in the manifests.
- **389 unbound actor files** require spawn, alias or registration review. Check [reward review](index/reward-review.tsv) for variable grants or missing item names. The [source comparison](index/compare.tsv) counts 4,846 identical pairs out of 8,863 path pairs. Identical text still depends on its source database.
- **Era and completeness** require separate review. Folder codes 0–4 correspond to Classic, Kunark, Velious, Luclin and Planes of Power. They describe the zone. They do not date a quest or gate an item. Some folders are shared, unknown or custom. Start with the earliest accessible versions and keep conflicting reward and dialogue evidence separate.
