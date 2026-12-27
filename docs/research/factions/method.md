# Faction evidence and server rules

[Overview](README.md) · [Examples](examples.md) · [Zones](zones.md) · [Factions](factions.md)

## Provenance

The [database source register](../items/method.md#source-register) and [quest source register](../quests/method.md#evidence-and-provenance) identify the snapshots and revisions reused here. T denotes EQMacEmu / TAKP, Q denotes Project Quarm, and I denotes IdleQuest. T and Q share ancestry. I covers a broader game and provides comparison candidates only. Preserve source alongside every identifier. The [combined directory](index/factions.tsv) compares faction records and [NPC differences](index/npc-comparison.tsv) lists roster, group and hit discrepancies. An identical type ID can refer to a different creature.

Follow npc_types.npc_faction_id to npc_faction.id. Its primaryfaction identifies the reputation in faction_list. Each npc_faction_entries row connects the group to an affected faction. Use faction_list_mod for starting modifiers. IdleQuest cap evidence also uses faction_base_data. Static zone evidence comes from the [quest roster](../quests/README.md) and can include gated choices. A type without a static spawn may be created by an event. Equipment, spell and merchant evidence uses items, spells_new and merchantlist where available.

## Death and assistance

[TAKP death credit](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/attack.cpp#L1851-L1854) requires a positive group, player damage and a non-NPC owner or killer. The [hate list](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/hate_list.cpp#L608-L629) supplies eligible clients. A feigned client is normally excluded, with an exception for a fleeing, unrooted victim within 100 server units. Do not assume all nearby players or party members qualify. Compare [Quarm death credit](https://github.com/SecretsOTheP/EQMacEmu/blob/4e606e2357585f4e9c3b8fffc67995c12950e03b/zone/attack.cpp#L2251-L2254) and [Quarm recipients](https://github.com/SecretsOTheP/EQMacEmu/blob/4e606e2357585f4e9c3b8fffc67995c12950e03b/zone/hate_list.cpp#L1220-L1241).

Apply each nonzero player_delta in the active group once per eligible character. [Personal standing](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/client.cpp#L4916-L5028) starts at zero and is limited by faction bounds. A zero cap can be meaningful. Temp flags 1 and 2 suppress notifications and the [database writer](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/zonedb.cpp#L2598-L2620) maps 2 to 0 and 3 to 1 for storage.

[NPC reaction](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/npc.cpp#L2445-L2468) instead uses npc_value toward another NPC's primary. Positive means ally, negative means scowls and zero or absent means indifferent in that lookup. Retain ignore_primary_assist, assist radius and aggro flags separately. A hostile NPC relationship can have zero kill effect.

## Standing and access

[Standing thresholds](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/common/faction.cpp#L55-L78) and [rank definitions](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/common/faction.h#L27-L37) use opposite ordering for points and rank. Higher values and smaller rank numbers are friendlier.

| Rank | Reaction | Points |
|---:|---|---:|
| 1 | Ally | 1,100 and up |
| 2 | Warmly | 750 to 1,099 |
| 3 | Kindly | 500 to 749 |
| 4 | Amiable | 100 to 499 |
| 5 | Indifferent | 0 to 99 |
| 6 | Apprehensive | −100 to −1 |
| 7 | Dubious | −500 to −101 |
| 8 | Threatening | −750 to −501 |
| 9 | Scowls | −751 and below |

Preserve script-specific extreme checks at 2,000 and −2,000 (ranks 0 and 10). [Modifier lookup](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/zonedb.cpp#L2467-L2558) combines base, race (r), class (c) and deity (d). Keep variant selectors such as rNmM intact for gender or texture cases. Neutral Tree and Minor Illusion can bypass the race and base branch unless the faction sees through illusions.

[GetFactionValue](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/client.cpp#L4812-L4913) includes personal standing, applicable modifiers, gear and spells. Special cases include a merchant floor of −500, active aggro pushing otherwise nonthreatening standing to −501, feign or invisibility returning zero and an owned pet returning 100. [Merchant stock](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/client_packet.cpp#L7286-L7297) can independently require [modified personal standing](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/client.cpp#L5037-L5047) without spell or gear bonuses in combat zones with a primary. Vendor tables show stock thresholds other than −1,100. Check the other stock gates too.

[Equipped bonuses](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/bonuses.cpp#L316-L360) compare competing modifiers before applying them. [Spell effect 19](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/spell_effects.cpp#L479-L491) replaces a temporary adjustment on the caster for the target primary, with [limits](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/mob.cpp#L3667-L3690) of 300 ordinarily and 2,200 for guides. Keep these separate from earned standing.

## Quest interpretation

The Lua sources were analyzed statically. Follow script, handler, path and source line. A test can gate a greeting, item acceptance or later step without changing standing. Candidate IDs come from script names, numeric IDs and encounter registrations. The runtime actor can differ. A primary inferred from a candidate is provisional.

[Direct faction awards](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/client_ext.lua#L1-L9) skip charmed clients. [Quest rewards](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/client.cpp#L5341-L5389) can invert the NPC kill entries if explicitly enabled. The ordinary optional flag defaults off and the table form checks positive factionmod. Avoid inventing faction gains from XP or item rewards.

Local numeric helper arguments were followed one call deep and Velious exchanges traced to their success callbacks. Helper definitions and expanded callers can describe the same action. Branch groupings may combine mutually exclusive outcomes. Never sum an entire script. Inspect predicates, early returns, random branches, event flags and runtime switches in the source. Some dynamic values remain expressions, including 39 comparison changes in I. T had no parser failures. Quarm Q04810 has an early return issue but the Warders of The Claw check at line 100 tests primary 472 without awarding points. IdleQuest I07638 is a helper generator. Review files retain exceptions.

## Evidence files

Open as UTF-8 tab-separated text. ∅ indicates missing or inapplicable data. Keep identifiers as text and distinguish blank from zero. Each row below links to the full tables for that source. A dash means this comparison was not collected.

| Table and grain | TAKP | Quarm | IdleQuest |
|---|---|---|---|
| NPC type and all kill effects | [t-npc](evidence/t-npc.tsv) | [q-npc](evidence/q-npc.tsv) | [i-npc](evidence/i-npc.tsv) |
| Static zone and type | [t-zones](evidence/t-zones.tsv) | [q-zones](evidence/q-zones.tsv) | [i-zones](evidence/i-zones.tsv) |
| Group and primary | [t-groups](evidence/t-groups.tsv) | [q-groups](evidence/q-groups.tsv) | [i-groups](evidence/i-groups.tsv) |
| Group × faction including zero hits | [t-relations](evidence/t-relations.tsv) | [q-relations](evidence/q-relations.tsv) | [i-relations](evidence/i-relations.tsv) |
| Affected faction × NPC | [t-kill](evidence/t-kill.tsv) | [q-kill](evidence/q-kill.tsv) | [i-kill](evidence/i-kill.tsv) |
| Faction bounds and counts | [t-factions](evidence/t-factions.tsv) | [q-factions](evidence/q-factions.tsv) | [i-factions](evidence/i-factions.tsv) |
| Starting selector | [t-modifiers](evidence/t-modifiers.tsv) | [q-modifiers](evidence/q-modifiers.tsv) | [i-modifiers](evidence/i-modifiers.tsv) |
| Unresolved group | [t-missing](evidence/t-missing.tsv) | [q-missing](evidence/q-missing.tsv) | [i-missing](evidence/i-missing.tsv) |
| NPC and candidate script | [t-encounters](evidence/t-encounters.tsv) | [q-encounters](evidence/q-encounters.tsv) | [i-encounters](evidence/i-encounters.tsv) |
| Individual change and evidence | [t-quest-changes](evidence/t-quest-changes.tsv) | [q-quest-changes](evidence/q-quest-changes.tsv) | [i-quest-changes](evidence/i-quest-changes.tsv) |
| Grouped outcomes | [t-quest-branches](evidence/t-quest-branches.tsv) | [q-quest-branches](evidence/q-quest-branches.tsv) | [i-quest-branches](evidence/i-quest-branches.tsv) |
| Standing condition | [t-quest-gates](evidence/t-quest-gates.tsv) | [q-quest-gates](evidence/q-quest-gates.tsv) | [i-quest-gates](evidence/i-quest-gates.tsv) |
| Checks and helper calls | [t-quest-calls](evidence/t-quest-calls.tsv) | [q-quest-calls](evidence/q-quest-calls.tsv) | [i-quest-calls](evidence/i-quest-calls.tsv) |
| Runtime group changes | [t-switches](evidence/t-switches.tsv) | [q-switches](evidence/q-switches.tsv) | [i-switches](evidence/i-switches.tsv) |
| Explicit extra reward arguments | [t-reward-options](evidence/t-reward-options.tsv) | [q-reward-options](evidence/q-reward-options.tsv) | [i-reward-options](evidence/i-reward-options.tsv) |
| Parser exceptions | [t-parse-review](evidence/t-parse-review.tsv) | [q-parse-review](evidence/q-parse-review.tsv) | [i-parse-review](evidence/i-parse-review.tsv) |
| Item faction modifier | [t-gear](evidence/t-gear.tsv) | [q-gear](evidence/q-gear.tsv) | [i-gear](evidence/i-gear.tsv) |
| Faction effect slot | [t-spells](evidence/t-spells.tsv) | [q-spells](evidence/q-spells.tsv) | — |
| Merchant stock exception | [t-vendors](evidence/t-vendors.tsv) | [q-vendors](evidence/q-vendors.tsv) | — |
