# Classic and Kunark zone population research

100 zones are extracted and machine-checked. The 73 original reports are followed by 27 expansion reviews, including a post-PoP comparison for Veksar. No source found gives launch-day spawn weights or timers, so no zone is complete for 1999. How deeply each cycle was checked against players varies, and [the checkpoint](CHECKPOINT.md) lists the thin ones.

For Kunark use the [zone list](later-zones.md) and the [Frontier Mountains encounter](zones/frontiermtns/research.md#encounter-override). In the new reports the classic eligibility fields refer to expansion 1. Map labels and database positions may represent later layouts. The reports use the existing tools with temporary metadata from later-zones.json, EQ Atlas links from each checks.json, and the expansion cutoff shifted from 0 to 1. To regenerate this combined index, append the expansion short names and titles in inventory order to a temporary copy of tools/zones.tsv, skip the already indexed Hole, and supply the era and opening fields from coverage-index.json in the corresponding temporary era table. The original tools alone index only the first 73 zones.

Start with [Quillmane](zones/southkarana/quillmane.md) for the worked rare cycle. See also [field meanings](SCHEMA.md), [source gaps](SOURCE-GAPS.md), [checkpoint](CHECKPOINT.md), [linked rare pools](LINKED-POOLS.md) and [later zones](later-zones.md).

"Extracted and checked" means the tables come from later emulator databases. "Named" counts candidates, and the number in brackets is how many a dated EQ Atlas page lists. Zeros are common because many of those pages no longer show their original date. Greater Faydark is excluded because it is in development.

| Zone | Short name | Opened | Status | TAKP / PEQ points | Grids | Linked pools | Named (EQ Atlas) | Transform | Report |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Southern Plains of Karana | `southkarana` | 1999-03-16 | researched, launch rates unresolved | 297 / 228 | 16 | 4 | 28 (19) | verified | [report](zones/southkarana/README.md), [research](zones/southkarana/research.md) |
| Butcherblock Mountains | `butcher` | 1999-03-16 | researched, launch rates unresolved | 339 / 392 | 16 | 1 | 42 (0) | verified | [report](zones/butcher/README.md), [research](zones/butcher/research.md) |
| South Kaladim | `kaladima` | 1999-03-16 | researched, launch rates unresolved | 49 / 45 | 10 | 0 | 1 (0) | verified | [report](zones/kaladima/README.md), [research](zones/kaladima/research.md) |
| North Kaladim | `kaladimb` | 1999-03-16 | researched, launch rates unresolved | 58 / 53 | 9 | 0 | 6 (0) | verified | [report](zones/kaladimb/README.md), [research](zones/kaladimb/research.md) |
| Northern Felwithe | `felwithea` | 1999-03-16 | researched, launch rates unresolved | 69 / 60 | 7 | 0 | 2 (0) | verified | [report](zones/felwithea/README.md), [research](zones/felwithea/research.md) |
| Southern Felwithe | `felwitheb` | 1999-03-16 | researched, launch rates unresolved | 38 / 35 | 8 | 0 | 0 (0) | verified | [report](zones/felwitheb/README.md), [research](zones/felwitheb/research.md) |
| Clan Crushbone | `crushbone` | 1999-03-16 | researched, launch rates unresolved | 101 / 103 | 7 | 0 | 10 (0) | verified | [report](zones/crushbone/README.md), [research](zones/crushbone/research.md) |
| Lesser Faydark | `lfaydark` | 1999-03-16 | researched, launch rates unresolved | 223 / 218 | 17 | 0 | 43 (0) | verified | [report](zones/lfaydark/README.md), [research](zones/lfaydark/research.md) |
| Steamfont Mountains | `steamfont` | 1999-03-16 | researched, launch rates unresolved | 309 / 308 | 24 | 0 | 34 (0) | verified | [report](zones/steamfont/README.md), [research](zones/steamfont/research.md) |
| Ak'Anon | `akanon` | 1999-03-16 | researched, launch rates unresolved | 235 / 212 | 37 | 0 | 47 (0) | verified | [report](zones/akanon/README.md), [research](zones/akanon/research.md) |
| Castle Mistmoore | `mistmoore` | 1999-03-16 | researched, launch rates unresolved | 163 / 173 | 17 | 0 | 26 (0) | verified | [report](zones/mistmoore/README.md), [research](zones/mistmoore/research.md) |
| Dagnor's Cauldron | `cauldron` | 1999-03-16 | researched, launch rates unresolved | 95 / 70 | 1 | 1 | 8 (7) | verified | [report](zones/cauldron/README.md), [research](zones/cauldron/research.md) |
| Estate of Unrest | `unrest` | 1999-03-16 | researched, launch rates unresolved | 124 / 121 | 20 | 0 | 13 (3) | verified | [report](zones/unrest/README.md), [research](zones/unrest/research.md) |
| Kedge Keep | `kedge` | 1999-10-28 (?) | researched, launch rates unresolved | 113 / 111 | 57 | 0 | 22 (11) | verified | [report](zones/kedge/README.md), [research](zones/kedge/research.md) |
| Ocean of Tears | `oot` | 1999-03-16 | researched, launch rates unresolved | 156 / 186 | 13 | 0 | 43 (7) | verified | [report](zones/oot/README.md), [research](zones/oot/research.md) |
| East Freeport | `freporte` | 1999-03-16 | researched, launch rates unresolved | 161 / 182 | 28 | 0 | 29 (0) | verified | [report](zones/freporte/README.md), [research](zones/freporte/research.md) |
| North Freeport | `freportn` | 1999-03-16 | researched, launch rates unresolved | 114 / 108 | 12 | 0 | 4 (0) | verified | [report](zones/freportn/README.md), [research](zones/freportn/research.md) |
| West Freeport | `freportw` | 1999-03-16 | researched, launch rates unresolved | 154 / 187 | 44 | 0 | 14 (0) | verified | [report](zones/freportw/README.md), [research](zones/freportw/research.md) |
| East Commonlands | `ecommons` | 1999-03-16 | researched, launch rates unresolved | 202 / 213 | 147 | 0 | 24 (0) | verified | [report](zones/ecommons/README.md), [research](zones/ecommons/research.md) |
| West Commonlands | `commons` | 1999-03-16 | researched, launch rates unresolved | 151 / 139 | 6 | 0 | 12 (0) | verified | [report](zones/commons/README.md), [research](zones/commons/research.md) |
| Befallen | `befallen` | 1999-03-16 | researched, launch rates unresolved | 131 / 131 | 1 | 0 | 6 (2) | verified | [report](zones/befallen/README.md), [research](zones/befallen/research.md) |
| Nektulos Forest | `nektulos` | 1999-03-16 | researched, launch rates unresolved | 275 / 447 | 19 | 0 | 75 (0) | verified | [report](zones/nektulos/README.md), [research](zones/nektulos/research.md) |
| Neriak Foreign Quarter | `neriaka` | 1999-03-16 | researched, launch rates unresolved | 58 / 59 | 11 | 0 | 14 (0) | verified | [report](zones/neriaka/README.md), [research](zones/neriaka/research.md) |
| Neriak Commons | `neriakb` | 1999-03-16 | researched, launch rates unresolved | 102 / 96 | 19 | 0 | 12 (0) | verified | [report](zones/neriakb/README.md), [research](zones/neriakb/research.md) |
| Neriak Third Gate | `neriakc` | 1999-03-16 | researched, launch rates unresolved | 90 / 86 | 16 | 0 | 22 (0) | verified | [report](zones/neriakc/README.md), [research](zones/neriakc/research.md) |
| Lavastorm Mountains | `lavastorm` | 1999-03-16 | researched, launch rates unresolved | 107 / 107 | 85 | 0 | 9 (0) | verified | [report](zones/lavastorm/README.md), [research](zones/lavastorm/research.md) |
| Najena | `najena` | 1999-03-16 | researched, launch rates unresolved | 114 / 109 | 10 | 0 | 13 (0) | verified | [report](zones/najena/README.md), [research](zones/najena/research.md) |
| Solusek's Eye | `soldunga` | 1999-03-16 | researched, launch rates unresolved | 186 / 184 | 23 | 0 | 36 (0) | verified | [report](zones/soldunga/README.md), [research](zones/soldunga/research.md) |
| Nagafen's Lair | `soldungb` | 1999-03-16 | researched, launch rates unresolved | 119 / 114 | 25 | 0 | 18 (0) | verified | [report](zones/soldungb/README.md), [research](zones/soldungb/research.md) |
| Temple of Solusek Ro | `soltemple` | 1999-10-13 | researched, launch rates unresolved | 48 / 48 | 6 | 0 | 2 (0) | verified | [report](zones/soltemple/README.md), [research](zones/soltemple/research.md) |
| Northern Desert of Ro | `nro` | 1999-03-16 | researched, launch rates unresolved | 146 / 164 | 3 | 0 | 12 (0) | verified | [report](zones/nro/README.md), [research](zones/nro/research.md) |
| Oasis of Marr | `oasis` | 1999-03-16 | researched, launch rates unresolved | 165 / 156 | 2 | 0 | 10 (0) | verified | [report](zones/oasis/README.md), [research](zones/oasis/research.md) |
| Southern Desert of Ro | `sro` | 1999-03-16 | researched, launch rates unresolved | 141 / 234 | 2 | 1 | 9 (0) | verified | [report](zones/sro/README.md), [research](zones/sro/research.md) |
| Innothule Swamp | `innothule` | 1999-03-16 | researched, launch rates unresolved | 225 / 183 | 6 | 1 | 27 (4) | verified | [report](zones/innothule/README.md), [research](zones/innothule/research.md) |
| Grobb | `grobb` | 1999-03-16 | researched, launch rates unresolved | 90 / 97 | 5 | 0 | 1 (0) | verified | [report](zones/grobb/README.md), [research](zones/grobb/research.md) |
| Upper Guk | `guktop` | 1999-03-16 | researched, launch rates unresolved | 249 / 240 | 42 | 0 | 19 (0) | verified | [report](zones/guktop/README.md), [research](zones/guktop/research.md) |
| Lower Guk | `gukbottom` | 1999-03-16 | researched, launch rates unresolved | 278 / 228 | 63 | 1 | 32 (20) | verified | [report](zones/gukbottom/README.md), [research](zones/gukbottom/research.md) |
| The Feerrott | `feerrott` | 1999-03-16 | researched, launch rates unresolved | 363 / 398 | 8 | 0 | 25 (9) | verified | [report](zones/feerrott/README.md), [research](zones/feerrott/research.md) |
| Oggok | `oggok` | 1999-03-16 | researched, launch rates unresolved | 82 / 74 | 5 | 0 | 2 (0) | verified | [report](zones/oggok/README.md), [research](zones/oggok/research.md) |
| Temple of Cazic-Thule | `cazicthule` | 1999-03-16 | researched, launch rates unresolved | 524 / 285 | 173 | 0 | 70 (0) | verified | [report](zones/cazicthule/README.md), [research](zones/cazicthule/research.md) |
| Rathe Mountains | `rathemtn` | 1999-03-16 | researched, launch rates unresolved | 236 / 395 | 5 | 5 | 60 (15) | verified | [report](zones/rathemtn/README.md), [research](zones/rathemtn/research.md) |
| Lake Rathetear | `lakerathe` | 1999-03-16 | researched, launch rates unresolved | 138 / 125 | 3 | 0 | 24 (2) | verified | [report](zones/lakerathe/README.md), [research](zones/lakerathe/research.md) |
| The Arena | `arena` | 1999-03-16 | researched, launch rates unresolved | 1 / 5 | 0 | 0 | 0 (0) | not verified | [report](zones/arena/README.md), [research](zones/arena/research.md) |
| Lair of the Splitpaw | `paw` | 1999-03-16, revamped 2000-04-10 | researched, launch rates unresolved | 308 / 172 | 18 | 0 | 20 (5) | verified | [report](zones/paw/README.md), [research](zones/paw/research.md) |
| Kithicor Forest | `kithicor` | 1999-03-16 | researched, launch rates unresolved | 482 / 231 | 10 | 0 | 47 (5) | verified | [report](zones/kithicor/README.md), [research](zones/kithicor/research.md) |
| Rivervale | `rivervale` | 1999-03-16 | researched, launch rates unresolved | 125 / 111 | 8 | 0 | 12 (0) | verified | [report](zones/rivervale/README.md), [research](zones/rivervale/research.md) |
| Misty Thicket | `misty` | 1999-03-16 | researched, launch rates unresolved | 230 / 246 | 7 | 0 | 39 (5) | verified | [report](zones/misty/README.md), [research](zones/misty/research.md) |
| Clan Runnyeye | `runnyeye` | 1999-03-16 | researched, launch rates unresolved | 349 / 151 | 74 | 0 | 17 (3) | verified | [report](zones/runnyeye/README.md), [research](zones/runnyeye/research.md) |
| Gorge of King Xorbb | `beholder` | 1999-03-16 | researched, launch rates unresolved | 44 / 45 | 32 | 0 | 10 (6) | verified | [report](zones/beholder/README.md), [research](zones/beholder/research.md) |
| Highpass Hold | `highpass` | 1999-03-16 | researched, launch rates unresolved | 135 / 110 | 16 | 6 | 26 (2) | verified | [report](zones/highpass/README.md), [research](zones/highpass/research.md) |
| High Keep | `highkeep` | 1999-03-16 | researched, launch rates unresolved | 113 / 110 | 9 | 0 | 21 (0) | verified | [report](zones/highkeep/README.md), [research](zones/highkeep/research.md) |
| Eastern Plains of Karana | `eastkarana` | 1999-03-16 | researched, launch rates unresolved | 213 / 221 | 11 | 0 | 54 (6) | verified | [report](zones/eastkarana/README.md), [research](zones/eastkarana/research.md) |
| Northern Plains of Karana | `northkarana` | 1999-03-16 | researched, launch rates unresolved | 177 / 156 | 6 | 1 | 29 (6) | verified | [report](zones/northkarana/README.md), [research](zones/northkarana/research.md) |
| Western Plains of Karana | `qey2hh1` | 1999-03-16 | researched, launch rates unresolved | 287 / 295 | 16 | 0 | 59 (2) | verified | [report](zones/qey2hh1/README.md), [research](zones/qey2hh1/research.md) |
| Qeynos Hills | `qeytoqrg` | 1999-03-16 | researched, launch rates unresolved | 187 / 180 | 18 | 0 | 27 (0) | verified | [report](zones/qeytoqrg/README.md), [research](zones/qeytoqrg/research.md) |
| Surefall Glade | `qrg` | 1999-03-16 | researched, launch rates unresolved | 60 / 55 | 12 | 0 | 6 (0) | verified | [report](zones/qrg/README.md), [research](zones/qrg/research.md) |
| Blackburrow | `blackburrow` | 1999-03-16 | researched, launch rates unresolved | 123 / 119 | 17 | 0 | 18 (0) | verified | [report](zones/blackburrow/README.md), [research](zones/blackburrow/research.md) |
| Everfrost Peaks | `everfrost` | 1999-03-16 | researched, launch rates unresolved | 253 / 13 | 73 | 0 | 27 (0) | verified | [report](zones/everfrost/README.md), [research](zones/everfrost/research.md) |
| Halas | `halas` | 1999-03-16 | researched, launch rates unresolved | 79 / 69 | 5 | 0 | 5 (0) | verified | [report](zones/halas/README.md), [research](zones/halas/research.md) |
| Permafrost Caverns | `permafrost` | 1999-03-16 | researched, launch rates unresolved | 219 / 231 | 4 | 0 | 19 (0) | verified | [report](zones/permafrost/README.md), [research](zones/permafrost/research.md) |
| South Qeynos | `qeynos` | 1999-03-16 | researched, launch rates unresolved | 170 / 135 | 28 | 0 | 19 (0) | verified | [report](zones/qeynos/README.md), [research](zones/qeynos/research.md) |
| North Qeynos | `qeynos2` | 1999-03-16 | researched, launch rates unresolved | 184 / 149 | 30 | 1 | 39 (0) | verified | [report](zones/qeynos2/README.md), [research](zones/qeynos2/research.md) |
| Qeynos Aqueduct System | `qcat` | 1999-03-16 | researched, launch rates unresolved | 175 / 152 | 52 | 0 | 35 (10) | verified | [report](zones/qcat/README.md), [research](zones/qcat/research.md) |
| Erud's Crossing | `erudsxing` | 1999-03-16 | researched, launch rates unresolved | 110 / 87 | 37 | 0 | 17 (0) | verified | [report](zones/erudsxing/README.md), [research](zones/erudsxing/research.md) |
| Erudin | `erudnext` | 1999-03-16 | researched, launch rates unresolved | 110 / 101 | 11 | 0 | 13 (0) | verified | [report](zones/erudnext/README.md), [research](zones/erudnext/research.md) |
| Erudin Palace | `erudnint` | 1999-03-16 | researched, launch rates unresolved | 77 / 72 | 10 | 0 | 1 (0) | verified | [report](zones/erudnint/README.md), [research](zones/erudnint/research.md) |
| Toxxulia Forest | `tox` | 1999-03-16 | researched, launch rates unresolved | 227 / 347 | 8 | 0 | 15 (1) | verified | [report](zones/tox/README.md), [research](zones/tox/research.md) |
| Kerra Isle | `kerraridge` | 1999-03-16, revamped 2000-04-10 | researched, launch rates unresolved | 155 / 155 | 4 | 0 | 16 (2) | verified | [report](zones/kerraridge/README.md), [research](zones/kerraridge/research.md) |
| Paineel | `paineel` | 2000-02-17 | researched, launch rates unresolved | 156 / 127 | 9 | 0 | 14 (0) | verified | [report](zones/paineel/README.md), [research](zones/paineel/research.md) |
| The Hole | `hole` | 2000-06 | researched, launch rates unresolved | 370 / 521 | 52 | 0 | 27 (21) | verified | [report](zones/hole/README.md), [research](zones/hole/research.md) |
| Plane of Fear | `fearplane` | 1999-07-26, revamped 2001-03-14 | researched, launch rates unresolved | 170 / 7 | 34 | 0 | 9 (0) | verified | [report](zones/fearplane/README.md), [research](zones/fearplane/research.md) |
| Plane of Hate | `hateplane` | 1999-10-31, revamped 2001-03-14 | researched, launch rates unresolved | 389 / 211 | 53 | 0 | 17 (0) | verified | [report](zones/hateplane/README.md), [research](zones/hateplane/research.md) |
| Plane of Sky | `airplane` | 2000-01-20 | researched, launch rates unresolved | 120 / 115 | 48 | 0 | 7 (0) | verified | [report](zones/airplane/README.md), [research](zones/airplane/research.md) |
| The Burning Wood | `burningwood` | Kunark era | expansion review, original rates unresolved | 255 / 247 | 3 | 1 | 13 (7) | verified | [report](zones/burningwood/README.md), [research](zones/burningwood/research.md) |
| Cabilis East | `cabeast` | Kunark era | expansion review, original rates unresolved | 148 / 177 | 8 | 0 | 13 (0) | verified | [report](zones/cabeast/README.md), [research](zones/cabeast/research.md) |
| Cabilis West | `cabwest` | Kunark era | expansion review, original rates unresolved | 66 / 68 | 4 | 0 | 4 (0) | verified | [report](zones/cabwest/README.md), [research](zones/cabwest/research.md) |
| The Howling Stones | `charasis` | Kunark era | expansion review, original rates unresolved | 246 / 227 | 81 | 0 | 22 (7) | verified | [report](zones/charasis/README.md), [research](zones/charasis/research.md) |
| Chardok | `chardok` | Kunark era | expansion review, original rates unresolved | 598 / 370 | 36 | 0 | 72 (14) | verified | [report](zones/chardok/README.md), [research](zones/chardok/research.md) |
| The City of Mist | `citymist` | Kunark era | expansion review, original rates unresolved | 152 / 152 | 36 | 0 | 5 (5) | verified | [report](zones/citymist/README.md), [research](zones/citymist/research.md) |
| The Crypt of Dalnir | `dalnir` | Kunark era | expansion review, original rates unresolved | 151 / 152 | 40 | 0 | 9 (9) | verified | [report](zones/dalnir/README.md), [research](zones/dalnir/research.md) |
| The Dreadlands | `dreadlands` | Kunark era | expansion review, original rates unresolved | 262 / 276 | 11 | 0 | 5 (2) | verified | [report](zones/dreadlands/README.md), [research](zones/dreadlands/research.md) |
| Mines of Droga | `droga` | Kunark era | expansion review, original rates unresolved | 467 / 464 | 98 | 0 | 10 (3) | verified | [report](zones/droga/README.md), [research](zones/droga/research.md) |
| The Emerald Jungle | `emeraldjungle` | Kunark era | expansion review, original rates unresolved | 264 / 264 | 10 | 0 | 10 (2) | verified | [report](zones/emeraldjungle/README.md), [research](zones/emeraldjungle/research.md) |
| Field of Bone | `fieldofbone` | Kunark era | expansion review, original rates unresolved | 351 / 366 | 17 | 1 | 20 (3) | verified | [report](zones/fieldofbone/README.md), [research](zones/fieldofbone/research.md) |
| Firiona Vie | `firiona` | Kunark era | expansion review, original rates unresolved | 379 / 491 | 31 | 0 | 26 (3) | verified | [report](zones/firiona/README.md), [research](zones/firiona/research.md) |
| Frontier Mountains | `frontiermtns` | Kunark era | expansion review, original rates unresolved | 327 / 332 | 27 | 0 | 4 (1) | verified | [report](zones/frontiermtns/README.md), [research](zones/frontiermtns/research.md) |
| Kaesora | `kaesora` | Kunark era | expansion review, original rates unresolved | 112 / 114 | 45 | 0 | 12 (8) | verified | [report](zones/kaesora/README.md), [research](zones/kaesora/research.md) |
| Karnor's Castle | `karnor` | Kunark era | expansion review, original rates unresolved | 137 / 136 | 22 | 0 | 13 (11) | verified | [report](zones/karnor/README.md), [research](zones/karnor/research.md) |
| Kurn's Tower | `kurn` | Kunark era | expansion review, original rates unresolved | 270 / 251 | 85 | 0 | 11 (6) | verified | [report](zones/kurn/README.md), [research](zones/kurn/research.md) |
| Lake of Ill Omen | `lakeofillomen` | Kunark era | expansion review, original rates unresolved | 343 / 409 | 81 | 0 | 22 (3) | verified | [report](zones/lakeofillomen/README.md), [research](zones/lakeofillomen/research.md) |
| Mines of Nurga | `nurga` | Kunark era | expansion review, original rates unresolved | 92 / 92 | 0 | 0 | 2 (1) | verified | [report](zones/nurga/README.md), [research](zones/nurga/research.md) |
| The Overthere | `overthere` | Kunark era | expansion review, original rates unresolved | 423 / 433 | 36 | 0 | 18 (0) | verified | [report](zones/overthere/README.md), [research](zones/overthere/research.md) |
| Ruins of Sebilis | `sebilis` | Kunark era | expansion review, original rates unresolved | 260 / 248 | 51 | 0 | 37 (20) | verified | [report](zones/sebilis/README.md), [research](zones/sebilis/research.md) |
| Skyfire Mountains | `skyfire` | Kunark era | expansion review, original rates unresolved | 252 / 238 | 8 | 1 | 12 (11) | not verified | [report](zones/skyfire/README.md), [research](zones/skyfire/research.md) |
| Swamp of No Hope | `swampofnohope` | Kunark era | expansion review, original rates unresolved | 469 / 457 | 29 | 4 | 56 (14) | verified | [report](zones/swampofnohope/README.md), [research](zones/swampofnohope/research.md) |
| Timorous Deep | `timorous` | Kunark era | expansion review, original rates unresolved | 243 / 301 | 13 | 0 | 22 (0) | verified | [report](zones/timorous/README.md), [research](zones/timorous/research.md) |
| Trakanon's Teeth | `trakanon` | Kunark era | expansion review, original rates unresolved | 275 / 273 | 21 | 2 | 41 (25) | verified | [report](zones/trakanon/README.md), [research](zones/trakanon/research.md) |
| Veeshan's Peak | `veeshan` | Kunark era | expansion review, original rates unresolved | 75 / 0 | 28 | 0 | 6 (6) | verified | [report](zones/veeshan/README.md), [research](zones/veeshan/research.md) |
| Veksar | `veksar` | 2003-06-11 | post-PoP comparison only | 0 / 207 | 0 | 0 | 0 (0) | not verified | [report](zones/veksar/README.md), [research](zones/veksar/research.md) |
| Warsliks Woods | `warslikswood` | Kunark era | expansion review, original rates unresolved | 457 / 380 | 18 | 0 | 22 (2) | verified | [report](zones/warslikswood/README.md), [research](zones/warslikswood/research.md) |

Totals: 19890 TAKP points, 18928 ProjectEQ points, 31 linked pools. Unresolved questions for each zone are in [coverage-index.json](coverage-index.json). The launch date is the default where no separate opening was found, and those zones carry medium confidence.
