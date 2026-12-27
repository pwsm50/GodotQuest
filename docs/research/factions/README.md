# EverQuest factions through Planes of Power

Use the [zone directory](zones.md) to start with a creature or the [faction directory](factions.md) to start with a reputation. The [worked examples](examples.md) follow an orc kill, a hatchet hand-in and two Velious armor exchanges. The [source and rules guide](method.md) explains eligibility, thresholds, caps, exceptions and the full evidence tables.

## Finding an answer

1. Look up a zone such as [Greater Faydark](zones/gfaydark.md) or [Crushbone](zones/crushbone.md). Check the exact NPC type, level and group. For the population already in this project, first consult the [Greater Faydark crosswalk](index/gfaydark.tsv) or [population comparison](index/project.tsv).
2. Read **primary** for the faction used to judge the player. Read **own_delta** for the change to that faction on a credited kill. Read **all_kill_deltas** for the entire set, including the primary where applicable. Never add the two columns together. The [full roster](evidence/t-npc.tsv) includes unplaced actors, controllers and types with no group.
3. For all ways to improve or damage one reputation, filter [kills](evidence/t-kill.tsv) by affected_faction and [quest outcomes](evidence/t-quest-changes.tsv) by faction_id. The [Crushbone Orcs profile](profiles/0200.md#faction-234) illustrates the shorter summary available for each ID.
4. Check [standing tests](evidence/t-quest-gates.tsv) before crediting a reward. Follow the script key to the [quest catalogue](../quests/README.md) for dialogue and alternatives, then use the linked source line to verify the branch. Check [group switches](evidence/t-switches.tsv) if an NPC changes allegiance mid-event.

## Coverage

TAKP is the working reference for Classic, Kunark, Velious, Luclin and Planes of Power. Quarm and IdleQuest are separate comparisons. They overlap heavily and include custom or later content. A record in a database does not prove it was active on a specific live patch. The reference includes gated and unused rows to make omissions visible.

| Evidence | TAKP | Quarm | IdleQuest |
|---|---:|---:|---:|
| NPC types | 17,318 | 18,057 | 67,923 |
| No group | 1,915 | 2,135 | 26,876 |
| Referenced group missing | 0 | 2 | 36 |
| Assigned group with no kill change | 5,983 | 6,304 | 14,434 |
| Kill changes primary standing | 9,371 | 9,566 | 26,542 |
| Kill changes other factions only | 49 | 50 | 34 |
| Nonzero NPC × faction kill entries | 32,420 | 33,541 | 149,741 |
| Faction records including unused IDs | 2,118 | 2,123 | 2,107 |
| Primary factions with members | 459 | 457 | 444 |
| Files with candidate quest changes | 998 | 1,024 | 913 |
| Quest change rows including helpers | 6,588 | 6,645 | 6,255 |
| Standing test rows | 2,573 | 2,557 | 398 |

One additional IdleQuest actor has no primary in its assigned group. Blank results, unresolved groups and confirmed zero changes have distinct meanings. The 175 zone pages and faction profiles summarize the evidence. The tab-separated files retain every extracted row.

## Project handoff

[Greater Faydark](../../reference/gfaydark-population.md) uses ProjectEQ identifiers. All 591 weighted choices match the comparison roster by zone, name and ID. TAKP matches 300 that way and another 283 by normalized zone and name with one consistent group. Eight choices remain comparison-only across Merchant Vaelias, Stefan Marsinger, Seana Marsinger, orc legionnaire and Feyana Lightwing. Review these before assigning groups. Of the 583 paired choices, 342 agree on numeric primary and 241 differ. Compare labels and deltas even when IDs agree.

The [population builder](../../../tools/build-populations.cjs) stores the group in f. The [runtime standing calculation](../../../Scripts/Game/Content/ZonePopulation.cs) uses starting modifiers. For future work, keep the current NPC group separate from persistent character standing by faction. Resolve a credited death once per victim and a quest change once per executed branch. Store the actual clamped change separately from its temporary status. This research adds no runtime behavior.
