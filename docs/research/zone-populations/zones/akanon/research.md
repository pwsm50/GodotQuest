# Ak'Anon: findings

One rotating cycle exists: Cleaner X, Duster V and Scrubber IV share a roaming point, about one third each, on 270 s. The wiki describes the same three and warns that killing the others is unnecessary because they despawn. TAKP stores no despawn rule for the group, so that part of the behavior is not in the data. Red V has 20% at a 360 s roaming point.

Most Clockwork guards are fixed (1,200 s). **The death of most of them always calls Clockwork MM at the same place**: one or two copies with equal chance in the script read (`Clockwork_IVB.lua`). The wiki shows 16% for each of those guards, probably because it lists several names per place.

**Bad data:** group 221106 has no group row, and grid 54 has no waypoints. All 235 points have several surfaces at the same place.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server, partly copied from the Project 1999 wiki. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).
