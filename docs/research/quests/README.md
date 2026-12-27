# EverQuest quests and NPC dialogue

Classic through Planes of Power · Research only · [Browse zones](zones.md) · [Epic checkpoints](epics.md) · [Worked examples](examples.md) · [Method and sources](method.md)

## Find an NPC

[A](people/A.md) · [B](people/B.md) · [C](people/C.md) · [D](people/D.md) · [E](people/E.md) · [F](people/F.md) · [G](people/G.md) · [H](people/H.md) · [I](people/I.md) · [J](people/J.md) · [K](people/K.md) · [L](people/L.md) · [M](people/M.md) · [N](people/N.md) · [O](people/O.md) · [P](people/P.md) · [Q](people/Q.md) · [R](people/R.md) · [S](people/S.md) · [T](people/T.md) · [U](people/U.md) · [V](people/V.md) · [W](people/W.md) · [X](people/X.md) · [Y](people/Y.md) · [Z](people/Z.md) · [Other](people/Other.md)

The name pages cover script names and numeric scripts with known actors. For creatures with no matching script, start with the full [TAKP](evidence/t-npc.tsv), [Quarm](evidence/q-npc.tsv) or [IdleQuest](evidence/i-npc.tsv) roster. [NPCs by zone](index/npc-zones.tsv) joins known locations, script candidates and emote groups. Unplaced NPCs remain in the rosters.

**Try [Dill Fireshine in Greater Faydark](zones/gfaydark/t-gfaydark.md#t01365).** Follow a keyword through its conditions, inspect the two-hatchet exchange, then compare the nested bonus roll. Each linked dialogue line opens the original source at the response. The local pages contain cues, keywords and outcomes. They do not reproduce the full dialogue text.

## Research tools

| Question | Where to look |
|---|---|
| Who offers a quest? | [Quest leads](index/quest-leads.tsv) lists candidate files by zone, speaker, triggers, inputs and possible grants. [Wiki references](index/quest-references.tsv) lists 306 page mentions found in the sources, including NPCs and quest titles. |
| What do I say next? | [Input patterns](index/keywords.tsv) and [bracketed prompts](index/followups.tsv) connect player phrases to possible responses. |
| What does a trade require? | [Exchange and reward branches](index/branches.tsv) groups branch conditions with rewards, coins, experience and factions. An input list can contain alternatives. Read the conditions first. |
| Who needs the reward? | [Handoffs](index/handoffs.tsv) links different files that grant and accept the same ID. [Chains](index/chains.tsv) includes one-sided links and same-file steps. [Item catalog](../items/README.md) covers drops, spells and combines. |
| What changes in the world? | [State operations](index/state.tsv) and [global keys](index/global-keys.tsv) identify flag setters, deletions and likely readers. The zone pages include spawns, signals and timers. |
| Do the sources agree? | [File comparison](index/compare.tsv) pairs identical relative paths. [All scripts](index/scripts.tsv) keeps every source separate. |
| Which evidence needs review? | [Unbound actor files](index/unbound.tsv), [variable or missing reward references](index/reward-review.tsv), [parser notes](method.md#review-queue) and [coverage by folder](index/zone-coverage.tsv). |

## Coverage

| Measure | TAKP | Quarm | IdleQuest comparison |
|---|---:|---:|---:|
| Lua files indexed | 5,548 | 5,859 | 8,031 |
| Empty files by content hash | 0 | 2 | 2,440 |
| NPC database rows | 17,318 | 18,057 | 67,923 |
| NPCs with a candidate script | 6,089 | 6,040 | 7,181 |
| Additional NPCs with emotes only | 4,543 | 4,711 | 9,286 |
| NPCs with neither match | 6,686 | 7,306 | 51,456 |
| Files with a named event_say handler | 4,114 | 4,225 | 2,732 |
| Files with a named event_trade handler | 2,279 | 2,420 | 2,323 |
| Dialogue, message and stored-text candidates | 36,779 | 37,315 | 18,263 |
| Separate database emote rows | 4,165 | 4,144 | 2,650 |
| Quest lead files | 2,429 | 2,600 | 2,571 |
| Exchange and reward branch groups | 4,895 | 5,184 | 6,207 |

The sources overlap. **7,600 candidate files do not mean 7,600 unique quests.** A single NPC can handle many quests, and one chain can involve several NPCs, zones, items, flags and encounters. The archive also includes empty stubs, custom events and later-era content, particularly in IdleQuest. An unmatched NPC might use a shared handler or server behavior. It has not been declared silent.

The research covers the retrieved snapshots. It cannot certify every line spoken on the original live servers. Treat each reconstructed encounter as evidence to verify before implementation. No game scripts, data imports or save changes are included.
