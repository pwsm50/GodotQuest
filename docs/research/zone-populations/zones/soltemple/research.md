# Temple of Solusek Ro: findings

The zone opened on 1999-10-13 according to a quoted patch note. It has no placeholder cycle. Quest and guard NPCs are fixed, and conditions SolTNight and SolTDay switch some.

**One scripted chain needs a limit when built.** An incarnate leaves another incarnate of the same type (80005) at its body in one case out of three, two in one case out of three, and none otherwise. Each new one runs the same script, so the average is one replacement per kill and a chain can run on for a long time. A keeper leaves a blazing elemental, and a ward of Ro leaves one or two incarnates, which starts that chain.

## Basis

Weights and timers are TAKP values (2026-11-18) unless a source is named. "Wiki" is the [EverQuest Legends Wiki](https://eqlwiki.com) for a 2026 server. Project 1999 and Allakhazam claims come from search extracts. No 1999 rate was found for any cycle here. Exact points, routes, rules and test plans are in [rares.json](rares.json).
