# EverQuest item catalog

Classic through Planes of Power · Research only · 26,981 distinct numeric IDs

**Start here** — [All items in a sortable table](index/items.tsv) · [TAKP zone index](index/t-by-zone.tsv) · [Quarm zone index](index/q-by-zone.tsv) · [Worked examples](examples.md)

## Find an item by name

[A](index/A.md) · [B](index/B.md) · [C](index/C.md) · [D](index/D.md) · [E](index/E.md) · [F](index/F.md) · [G](index/G.md) · [H](index/H.md) · [I](index/I.md) · [J](index/J.md) · [K](index/K.md) · [L](index/L.md) · [M](index/M.md) · [N](index/N.md) · [O](index/O.md) · [P](index/P.md) · [Q](index/Q.md) · [R](index/R.md) · [S](index/S.md) · [T](index/T.md) · [U](index/U.md) · [V](index/V.md) · [W](index/W.md) · [X](index/X.md) · [Y](index/Y.md) · [Z](index/Z.md) · [Other](index/Other.md)

The name lists include both spellings when sources disagree. Each entry links to a record with equipment restrictions, stats, appearance references, effects, source examples and any Quarm differences. To look up an ID directly, round down to a multiple of 250 and pad to five digits. For instance, [Manastone 13401](records/13250.md#item-13401) is in volume 13250.

## Coverage

| Measure | Count |
|---|---:|
| TAKP records | 26,732 |
| Quarm records | 26,973 |
| IDs shared by both sources | 26,724 |
| Shared IDs matching on compared item fields | 20,394 |
| Shared IDs with differences | 6,330 |
| Shared IDs with different names, including punctuation | 737 |
| TAKP only | 8 |
| Quarm only | 249 |
| Name and ID pairs | 27,718 |
| IDs cross-referenced to the project's existing Loot.items.json | 2,515 of 2,515 |

TAKP supplies the main record where available. Quarm adds candidates and alternate versions. The two databases share ancestry. Agreement does not establish historical accuracy. The catalog deliberately keeps removed items, GM items, test rows, tokens and custom content in scope so that nothing disappears silently. Every database ID has a record. Some IDs represent different versions or different objects across servers.

## How to answer a research question

- **What does it do?** Filter [the index](index/items.tsv) by name or ID. Then use the [detailed field guide](method.md) for the complete item tables, flags and spell effects.
- **Where might it come from?** Filter either zone index above by short name, ID and role. Follow [the evidence guide](evidence/README.md) to verify the NPC, loot pool, quest script, merchant, recipe or other source. The indexes include uses such as hand-ins. Zone expansion describes the location, never an item's release date.
- **Did a server change it?** [9,454 field differences](tables/differences.tsv) compare shared IDs. Check the source-specific effect tables as well. Spell definitions can differ even when the item references the same spell number.
- **Was it available during Classic?** Check dated evidence, the active version of the zone, content flags, the spawn or script, and the particular item variant. [The existing loot research](../../reference/loot-tables.md) explains early overrides, including the Lower Guk items.

## Remaining research

22,940 IDs have a candidate acquisition reference in TAKP. Another 225 have one only in Quarm. The [remaining 3,816](index/unresolved.tsv) have no such link in these extracts. A candidate can be disabled, gated, custom, or a script branch that never runs. A missing route can reflect a dynamic script, a retired version, a missing table, or an item never released. No item is classified as unobtainable solely for lack of a route.

The next pass should prioritize [unmatched references](index/unmatched.tsv), script calls requiring manual review, and discrepancies affecting eligibility, effects and trade. Check dynamic hand-ins and random reward tables before inferring a complete quest. Keep historical evidence separate from server-specific rules. [Sources and scope](method.md#source-register) record the snapshots used for this pass.

Only documents are included. The catalog does not update game items, loot, quests, saves or zone access.
