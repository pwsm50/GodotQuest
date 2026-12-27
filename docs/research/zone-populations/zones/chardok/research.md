# Chardok · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Separate the royal encounters from the entrance and mine populations. Compare the database gates before accepting a named sarnak as part of the original population. Later changes can replace an entire group without moving the camp.

## Evidence comparison

443 of 598 TAKP points have a ProjectEQ position within five units. ProjectEQ has 370 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 379 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/chardok.html) has a text date of 04/24/02. The roster comparison found 20 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Grand Advisor Zum'ull, Grand Herbalist Makha, The Wraith of a Fallen Di'zok Hero.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Korucust`s Courier | takp:g103057 | stationaryPlaceholder | 1 | 10 | an Imperial Courier ×90 |
| a Sarnak Overseer | takp:g103016 | stationaryPlaceholder | 1 | 33 | a Chokidai Mangler ×33, a Sarnak Slavemaster ×34 |
| a Sarnak Overseer | takp:g223293 | stationaryPlaceholder | 2 | 34 | a Sarnak Slavedriver ×33, a Chokidai Mangler ×33 |
| Interrogator Gi`mok | takp:g103133 | stationaryPlaceholder | 1 | 25 | an Imperial Interrogator ×75 |
| Korocust | takp:g103134 | stationaryPlaceholder | 1 | 10 | an Imperial Officer ×90 |
| Korocust | takp:g448207 | fixed | 1 | 100 | — |
| Deathfang | takp:g103110 | stationaryPlaceholder | 1 | 25 | an Imperial Wardog ×75 |
| Kennel Master Al`ele | takp:g103107 | stationaryPlaceholder | 1 | 20 | an apprentice kennelmaster ×80 |
| a Chokidai Bonesnapper | takp:g103043 | stationaryPlaceholder | 1 | 50 | a Chokidai Mangler ×50 |
| a Chokidai Bonesnapper | takp:g223302 | stationaryPlaceholder | 2 | 25 | a Sarnak Slavedriver ×25, a Chokidai Mangler ×25, a Sarnak Slavemaster ×25 |
| Grand Advisor Zum`uul | takp:g103081 | stationaryPlaceholder | 1 | 20 | an Imperial Advisor ×80 |
| a Shai`din Follower | takp:g103049 | stationaryPlaceholder | 1 | 50 | a Shai`din Hemlock ×50 |
| a Shai`din Follower | takp:g223265 | stationaryPlaceholder | 1 | 33 | a Reanimated Conscript ×33, a Shai`din Hemlock ×34 |
| a Wizened Herb Collector | takp:g223236 | stationaryPlaceholder | 1 | 25 | a Sarnak Herb Collector ×50, a Alchemist`s Acolyte ×25 |
| Grand Herbalist Mak`ha | takp:g103009 | stationaryPlaceholder | 1 | 25 | a Dizok Herbalist ×75 |
| Foreman Mirt`akk | takp:g103137 | stationaryPlaceholder | 1 | 25 | a Sarnak Underboss ×75 |
| Foreman Ku`lul | takp:g103116 | stationaryPlaceholder | 1 | 25 | a Block Foreman ×75 |
| Queen Velazul Di`zok | takp:g103055 | fixed | 1 | 100 | — |
| Overking Bathezid | takp:g103056 | fixed | 1 | 100 | — |
| a Di`zok Jannisary | takp:g103058 | stationaryPlaceholder | 1 | 50 | a Di`zok Myrmidon ×50 |
| a Di`zok Warlord | takp:g103059 | stationaryPlaceholder | 1 | 33 | a Di`zok Seer ×33, a Shai`din Jannisary ×34 |
| Drill Master Dih`roul | takp:g103028 | roamingPlaceholder | 1 | 30 | a Veteran Drillmaster ×70 |
| Di`zok royal guard | takp:g223290 | roamingPlaceholder | 29 | 33 | judicator of Di`zok ×33, sorcerer of Di`zok ×34 |
| Di`zok royal guard | takp:g223325 | roamingPlaceholder | 3 | 50 | sorcerer of Di`zok ×50 |
| Di`zok royal guard | takp:g103063 | fixed | 11 | 100 | — |
| Di`zok royal guard | takp:g223287 | fixed | 1 | 100 | — |
| Di`zok royal guard | takp:g223286 | stationaryPlaceholder | 4 | 50 | judicator of Di`zok ×50 |
| Di`zok royal guard | takp:g223291 | stationaryPlaceholder | 1 | 67 | judicator of Di`zok ×33 |
| Di`zok royal guard | takp:g223292 | stationaryPlaceholder | 4 | 34 | judicator of Di`zok ×33, sorcerer of Di`zok ×33 |
| Di`zok royal guard | takp:g448212 | roamingPlaceholder | 66 | 60 | sorcerer of Di`zok ×25, judicator of Di`zok ×15 |
| Di`zok royal guard | takp:g448217 | roamingPlaceholder | 22 | 12 | a sarnak aruspex ×12, a sarnak aruspice ×12, a sarnak caedosaur ×12, a sarnak myrmidon ×12, a sarnak templar ×11, a chardoki golem ×5, a sarnak accoucheur ×12, a sarnak janissary ×12 |
| Captain Di`ouz | takp:g103000 | stationaryPlaceholder | 1 | 25 | a Dizok Sergeant ×60, Watch Sergeant Riz`oul ×15 |
| Captain Di`ouz | takp:g103017 | stationaryPlaceholder | 1 | 10 | a Di`zok Captain ×70, Watch Captain Hir`roul ×20 |
| Watch Sergeant Riz`oul | takp:g103000 | stationaryPlaceholder | 1 | 15 | a Dizok Sergeant ×60, Captain Di`ouz ×25 |
| Sarnak Collective Auditor | takp:g103113 | stationaryPlaceholder | 1 | 35 | a Sarnak Manager ×65 |
| Battle Master Ska`tu | takp:g223237 | stationaryPlaceholder | 1 | 20 | Wraith of a Di`zok Hero ×40, a Reanimated Berserker ×40 |
| a Alchemist`s Acolyte | takp:g223236 | stationaryPlaceholder | 1 | 25 | a Sarnak Herb Collector ×50, a Wizened Herb Collector ×25 |
| Underboss Myli`ki | takp:g103005 | stationaryPlaceholder | 1 | 30 | a Veteran Underboss ×70 |
| Wraith of a Di`zok Hero | takp:g223237 | stationaryPlaceholder | 1 | 40 | Battle Master Ska`tu ×20, a Reanimated Berserker ×40 |
| Watch Captain Hir`roul | takp:g103017 | stationaryPlaceholder | 1 | 20 | a Di`zok Captain ×70, Captain Di`ouz ×10 |
| Observer Aq`touz | takp:g103142 | stationaryPlaceholder | 1 | 30 | a Dizok Observer ×70 |
| a Royal Library Guard | takp:g103076 | stationaryPlaceholder | 1 | 50 | a Shai`din Savant ×50 |
| a Royal Library Guard | takp:g223323 | stationaryPlaceholder | 2 | 33 | a Di`zok Librarian ×33, a Di`zok Sage ×34 |
| a Royal Library Guard | takp:g223324 | stationaryPlaceholder | 1 | 33 | a Dizok Researcher ×33, a Di`zok Sage ×34 |
| a Dizok Researcher | takp:g103075 | stationaryPlaceholder | 1 | 50 | a Shai`din Savant ×50 |
| a Dizok Researcher | takp:g223324 | stationaryPlaceholder | 1 | 33 | a Royal Library Guard ×33, a Di`zok Sage ×34 |
| a Di`zok Librarian | takp:g223323 | stationaryPlaceholder | 2 | 33 | a Royal Library Guard ×33, a Di`zok Sage ×34 |
| a Di`zok Librarian | takp:g103077 | stationaryPlaceholder | 1 | 50 | a Di`zok Sage ×50 |
| Prince Selrach Di`zok | takp:g103080 | fixed | 1 | 100 | — |
| Loremaster Piza`tak | takp:g103200 | stationaryPlaceholder | 1 | 25 | an apprentice lorekeeper ×65, Grand Lorekeeper Kino Shai`din ×10 |
| a Sarnak myrmidon | takp:g103084 | stationaryPlaceholder | 1 | 33 | a chardoki golem ×33, a chokidai mangler ×34 |
| a Di`zok Follower | takp:g103024 | stationaryPlaceholder | 1 | 25 | a Reanimated Conscript ×25, a Chokidai Tearer ×25, a Di`zok Soldier ×25 |
| a Di`zok Follower | takp:g103146 | stationaryPlaceholder | 1 | 25 | a Di`zok Soldier ×25, a Shai`din Bonecollector ×25, a Di`zok Revealer ×25 |
| a Shai`din Hemlock | takp:g223259 | stationaryPlaceholder | 1 | 20 | a Reanimated Partisan ×20, a Di`zok Soldier ×20, a Shai`din Bonecollector ×20, a Shai`din Soldier ×20 |
| a Shai`din Hemlock | takp:g103049 | stationaryPlaceholder | 1 | 50 | a Shai`din Follower ×50 |
| a Shai`din Hemlock | takp:g223265 | stationaryPlaceholder | 1 | 34 | a Reanimated Conscript ×33, a Shai`din Follower ×33 |
| a Shai`din Hemlock | takp:g223264 | stationaryPlaceholder | 1 | 25 | a Reanimated Conscript ×25, a Chokidai Tearer ×25, a Reanimated Partisan ×25 |
| Ancient Guardian | takp:g103195 | roamingPlaceholder | 1 | 70 | The Bridge Keeper ×30 |
| an imperial construct | takp:g103141 | roamingPlaceholder | 1 | 50 | a crystal shard golem ×50 |
| an imperial construct | takp:g103091 | fixed | 2 | 100 | — |
| a Di`zok Seer | takp:g103059 | stationaryPlaceholder | 1 | 33 | a Di`zok Warlord ×33, a Shai`din Jannisary ×34 |
| a Di`zok Seer | takp:g103188 | stationaryPlaceholder | 1 | 33 | a Shai`din Bloodomen ×33, a Di`zok Aruspex ×34 |
| a Shai`din Bloodomen | takp:g103188 | stationaryPlaceholder | 1 | 33 | a Di`zok Seer ×33, a Di`zok Aruspex ×34 |
| a Shai`din Bloodomen | takp:g103132 | stationaryPlaceholder | 1 | 33 | a Shai`din Warlord ×33, a Di`zok Myrmidon ×34 |
| a Chokidai Lasher | takp:g103098 | stationaryPlaceholder | 1 | 33 | a Sarnak pitboss ×33, a Sarnak Whipcracker ×34 |
| a Chokidai Lasher | takp:g223320 | stationaryPlaceholder | 2 | 34 | a Sarnak pitboss ×33, a Sarnak Foreman ×33 |
| a Shai`din Warlord | takp:g103132 | stationaryPlaceholder | 1 | 33 | a Shai`din Bloodomen ×33, a Di`zok Myrmidon ×34 |
| a Chokidai Mauler | takp:g223316 | stationaryPlaceholder | 4 | 50 | a Chokidai Pitfighter ×50 |
| a Chokidai Pitfighter | takp:g223316 | stationaryPlaceholder | 4 | 50 | a Chokidai Mauler ×50 |
| a Shai`din Jannisary | takp:g103059 | stationaryPlaceholder | 1 | 34 | a Di`zok Warlord ×33, a Di`zok Seer ×33 |
| a Sarnak accoucheur | takp:g223289 | stationaryPlaceholder | 1 | 33 | a Sarnak aruspex ×33, a sarnak janissary ×34 |
| a Sarnak aruspex | takp:g223289 | stationaryPlaceholder | 1 | 33 | a Sarnak accoucheur ×33, a sarnak janissary ×34 |
| a Di`zok Myrmidon | takp:g103058 | stationaryPlaceholder | 1 | 50 | a Di`zok Jannisary ×50 |
| a Di`zok Myrmidon | takp:g103132 | stationaryPlaceholder | 1 | 34 | a Shai`din Bloodomen ×33, a Shai`din Warlord ×33 |
| a crystal shard golem | takp:g103141 | roamingPlaceholder | 1 | 50 | an imperial construct ×50 |
| An Iksar Trustee | takp:g103136 | stationaryPlaceholder | 1 | 25 | an iksar collaborator ×75 |
| a Di`zok Revealer | takp:g103146 | stationaryPlaceholder | 1 | 25 | a Di`zok Soldier ×25, a Shai`din Bonecollector ×25, a Di`zok Follower ×25 |
| a Di`zok Revealer | takp:g223263 | stationaryPlaceholder | 1 | 25 | a Reanimated Conscript ×25, a Di`zok Soldier ×25, a Shai`din Bonecollector ×25 |
| a Sarnak Whipcracker | takp:g103147 | stationaryPlaceholder | 1 | 33 | a Sarnak pitboss ×33, a Chokidai Sunderfiend ×34 |
| a Sarnak Whipcracker | takp:g103098 | stationaryPlaceholder | 1 | 34 | a Sarnak pitboss ×33, a Chokidai Lasher ×33 |
| a Sarnak Whipcracker | takp:g223318 | stationaryPlaceholder | 1 | 50 | a Sarnak pitboss ×50 |
| a Sarnak Whipcracker | takp:g223317 | stationaryPlaceholder | 1 | 34 | a Sarnak pitboss ×33, a Sarnak Foreman ×33 |
| a Veteran Overseer | takp:g103149 | stationaryPlaceholder | 1 | 33 | a Scarred Overseer ×33, Overseer Dal`guur ×34 |
| a Shai`din Conscript | takp:g103150 | stationaryPlaceholder | 1 | 25 | a Shai`din Nightfear ×25, a Shai`din Soultrapper ×25, a Di`zok Invoker ×25 |
| a Shai`din Conscript | takp:g103019 | stationaryPlaceholder | 1 | 34 | a Di`zok Partisan ×33, a Shai`din Soultrapper ×33 |
| a Shai`din Conscript | takp:g223258 | stationaryPlaceholder | 1 | 25 | a Reanimated Conscript ×25, a Di`zok Partisan ×25, a Reanimated Partisan ×25 |
| a Shai`din Conscript | takp:g223248 | stationaryPlaceholder | 1 | 25 | a Di`zok Conscript ×25, a Di`zok Channeler ×25, a Reanimated Partisan ×25 |
| a Sarnak Physician | takp:g223315 | stationaryPlaceholder | 2 | 50 | a Sarnak Dog Handler ×50 |
| a Chokidai Sunderfiend | takp:g103147 | stationaryPlaceholder | 1 | 34 | a Sarnak pitboss ×33, a Sarnak Whipcracker ×33 |
| a Chokidai Sunderfiend | takp:g223319 | stationaryPlaceholder | 1 | 34 | a Sarnak pitboss ×33, a Sarnak Foreman ×33 |
| a Chokidai Terror | takp:g223321 | stationaryPlaceholder | 2 | 50 | a Sarnak Foreman ×50 |
| a Scarred Overseer | takp:g103149 | stationaryPlaceholder | 1 | 33 | a Veteran Overseer ×33, Overseer Dal`guur ×34 |
| Overseer Dal`guur | takp:g103149 | stationaryPlaceholder | 1 | 34 | a Veteran Overseer ×33, a Scarred Overseer ×33 |
| You hear | takp:g103179 | stationaryPlaceholder | 3 | 25 | Your mind ×25, Your shin ×25, You seem ×25 |
| Your mind | takp:g103179 | stationaryPlaceholder | 3 | 25 | You hear ×25, Your shin ×25, You seem ×25 |
| Grave Master Zo`lun | takp:g103169 | stationaryPlaceholder | 1 | 40 | an Imperial Gravemaster ×60 |
| Your shin | takp:g103179 | stationaryPlaceholder | 3 | 25 | You hear ×25, Your mind ×25, You seem ×25 |
| a Shai`din Soldier | takp:g223259 | stationaryPlaceholder | 1 | 20 | a Reanimated Partisan ×20, a Di`zok Soldier ×20, a Shai`din Bonecollector ×20, a Shai`din Hemlock ×20 |
| a Shai`din Soldier | takp:g103045 | roamingPlaceholder | 1 | 25 | a Reanimated Conscript ×25, a Reanimated Partisan ×25, a Shai`din Bonecollector ×25 |
| a Shai`din Soldier | takp:g103181 | stationaryPlaceholder | 1 | 34 | a Reanimated Conscript ×33, a Chokidai Tearer ×33 |
| a Shai`din Soldier | takp:g223266 | stationaryPlaceholder | 1 | 34 | a Chokidai Tearer ×33, a Reanimated Partisan ×33 |
| a Di`zok Aruspex | takp:g103188 | stationaryPlaceholder | 1 | 34 | a Di`zok Seer ×33, a Shai`din Bloodomen ×33 |
| Herbalist Apprentice | takp:g448219 | roamingPlaceholder | 1 | 75 | Royal Sarnak Herbalist ×25 |
| Royal Sarnak Herbalist | takp:g448219 | roamingPlaceholder | 1 | 25 | Herbalist Apprentice ×75 |
| an iksar betrayer | takp:g103193 | stationaryPlaceholder | 1 | 5 | a Di`zok Dragoon ×35, a Di`zok Legionnaire ×20, a Chokidai Fleshripper ×20, a Reanimated Dragoon ×20 |
| an iksar betrayer | takp:g448210 | roamingPlaceholder | 1 | 5 | a chardoki golem ×95 |
| You seem | takp:g103179 | stationaryPlaceholder | 3 | 25 | You hear ×25, Your mind ×25, Your shin ×25 |
| The Bridge Keeper | takp:g103195 | roamingPlaceholder | 1 | 30 | Ancient Guardian ×70 |
| Grand Lorekeeper Kino Shai`din | takp:g103200 | stationaryPlaceholder | 1 | 10 | an apprentice lorekeeper ×65, Loremaster Piza`tak ×25 |
| Arch Inspector Nibi`zi | takp:g103206 | stationaryPlaceholder | 1 | 20 | an Imperial Inspector ×80 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Dynamic actor · [chardok/The_earth.lua L10](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_earth.lua#L10) · spawn2 · grid 103158
- 103217 · [chardok/#Tani_Cogswin.pl L14](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/chardok/%23Tani_Cogswin.pl#L14) · unique_spawn · grid 0
- a Reanimated Berserker · [chardok/The_earth.lua L7](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/chardok/The_earth.lua#L7) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 8 | circular | 1 | 22 | -70, -29, -256.7 | 80 |
| 10 | circular | 1 | 9 | 303, -30, -293.5 | 308 |
| 6 | circular | 1 | 24 | 434, -607, -134.2 | 81 |
| 17 | circular | 1 | 8 | 943, -959, -261.2 | 128 |
| 18 | circular | 1 | 9 | 991, -971, -264.2 | 81 |
| 16 | circular | 1 | 9 | 943, -958, -261.2 | 101 |
| 14 | patrol | 1 | 14 | 960, -913, -264.1 | 132 |
| 15 | circular | 1 | 12 | 887, -958, -235.2 | 134 |
| 13 | patrol | 1 | 14 | 916, -787, -204.2 | 52 |
| 12 | circular | 1 | 30 | 998, -874, -213.6 | 54 |
| 11 | patrol | 1 | 34 | 986, -837, -175.6 | 98 |
| 5 | circular | 1 | 5 | -67, -345, -111.8 | 45 |
| 3 | circular | 1 | 26 | -159, -292, -115.5 | 84 |
| 9 | circular | 1 | 13 | -80, 199, -286.7 | 76 |
| 1 | patrol | 1 | 5 | 295, 152, 44.97 | 67 |
| 2 | patrol | 1 | 40 | 700, -55, 104.9 | 154 |
| 7 | circular | 1 | 3 | 793, -520, -134.3 | 101 |
| 19 | circular | 1 | 6 | -277, -555, -162.5 | 70 |
| 20 | circular | 1 | 38 | 139, -78, -78.4 | 94 |
| 21 | random | 1 | 5 | -84, 0, 3.7 | 86 |
| 22 | circular | 1 | 41 | -407, 140, -276.5 | 104 |
| 23 | circular | 1 | 32 | -292, -18, -276.2 | 141 |
| 24 | circular | 1 | 23 | 222, -52, -296.2 | 150 |
| 25 | circular | 1 | 18 | 390, -91, -271.7 | 83 |
| 26 | circular | 1 | 6 | -142, -28, -256.2 | 87 |
| 27 | circular | 1 | 57 | -223, -321, -126.2 | 85 |
| 31 | circular | 1 | 35 | -329, -272, -197.3 | 78 |
| 28 | circular | 1 | 26 | 249, 121, 43.7 | 68 |
| 29 | circular | 1 | 25 | 862, -102, 105.5 | 126 |
| 30 | circular | 1 | 22 | 435, 194, 54.3 | 80 |
| 32 | circular | 1 | 30 | 436, -462, -126.2 | 117 |
| 33 | patrol | 1 | 4 | 847, -520, -136.2 | 50 |
| 34 | circular | 1 | 11 | 1287, -560, -158.2 | 160 |
| 35 | circular | 1 | 22 | 1129, -840, -176.2 | 53 |
| 36 | circular | 1 | 32 | 910, -882, -206.2 | 32 |
| 37 | patrol | 1 | 9 | 828, -838, -216.2 | 122 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — missingGroup 1, weightSum 2, floorMismatch 2.
