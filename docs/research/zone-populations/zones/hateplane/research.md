# Plane of Hate: findings

| Named | How it appears | Chance per roll | Timer |
| --- | --- | --- | --- |
| Innoruuk | Fixed route, grid 102 in the old version | 100% | 604,800 ± 21,600 s |
| Maestro of Rancor | Fixed | 100% | 43,200 s |
| The ten minis (Lord of Loathing, Mistress of Scorn, Coercer T'vala, Ashenbone Broodmaster, Lord of Ire, Magi P'tasa, Avatar of Abhorrence, Master of Spite, Grandmaster R'tal, High Priest M'kari) | Ten independent points, each rolling all ten names at 10 | 10% per name per point, **later-era** | 259,200 ± 21,600 s |
| Ordinary mobs | Many mixed points | see `takp.json` | 43,200 s |

- **The ten random minis are not classic in TAKP.** Their points start with expansion 2 (Velious). Before that, the data has no random mini pool. The wiki lists several of them at fixed places with 100%.
- Because the ten points are independent, duplicates are allowed and one name can be missing. At 10% each, a given name is absent from a full spawn about 35% of the time, by calculation.
- Innoruuk has two points, one for each version. Never enable both.
- The Hand of the Maestro appears on the Maestro's death only during Kunark. A scorn banshee has a 5% chance to leave a thought destroyer.
- Innoruuk's Chosen (27 points) is absent from the classic state.

## Dates and respawn accounts

- **The minis arrived with the revamp of 2001-03-14**, during Velious, according to the Firionia Vie Project wiki. The Project 1999 timeline also says March 2001, and its wiki labels the minis as revamp mobs. TAKP's Velious limit on their points agrees. All seen as search extracts.
- The same wiki dates an earlier change to drops and spawn times to 2000-04-11.
- The opening date is 1999-11-03 there, against 1999-10-31 in this project's index. **Unresolved by three days.**

| Mob | TAKP | Other accounts, search extracts |
| --- | --- | --- |
| Maestro of Rancor and house mobs | 12 hours | a classic guide: 12 to 14 hours. A Quarm page: 2 days 18 hours. Another: 7 days |
| Innoruuk | 7 days ± 6 hours | the classic guide: 5 days |
| Minis | 3 days ± 6 hours | one guide: 3 days |

Maestro at about 12 hours is the best supported. Innoruuk's timer is disputed.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server. Project 1999 and Allakhazam claims come from search extracts. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).
