# Raid mobs: mechanics

How each raid mob in the 73 launch zones fought, what the evidence is, and what the game builds. How it is built, and what is still missing, is in [raid bosses](../../reference/raid-bosses.md). Where they spawn is in [zone populations](../zone-populations/README.md), and what they drop is in [loot](../loot/README.md).

| File | Raid mobs |
| --- | --- |
| [dragons.md](dragons.md) | Lord Nagafen, Lady Vox |
| [fear.md](fear.md) | Cazic Thule, a dracoliche, Dread, Fright, Terror |
| [hate.md](hate.md) | Innoruuk, Maestro of Rancor |
| [sky.md](sky.md) | Protector of Sky, Gorgalosk, Keeper of Souls, Spiroc Guardian, Spiroc Lord, Bazzt Zzzt, Sister of the Spire, Noble Dojorn, Overseer of Air, Hand of Veeshan, Eye of Veeshan |
| [kedge-and-hole.md](kedge-and-hole.md) | Phinigel Autropos, Master Yael |

## Which version is built

**The state of about March 2000, just before Kunark.** It is the only moment when every raid zone was open, and the oldest one with a full spell file. The bosses were weaker earlier: Nagafen's breath on the February 1999 CD hit a fifth of the later radius and did not strip buffs. Fear, Hate and Sky did not exist at launch at all (July 1999, November 1999, January 2000).

## Sources

| Tag | Source | Trust |
| --- | --- | --- |
| **file** | Original client spell files, [eq-archives](https://github.com/dbsanfte/eq-archives) `spdat/`: January 1999, 16 February 1999 (retail CD), 14 March 2000 (Kunark CD) and later | High for what a spell does. Says nothing about who casts it |
| **patch** | Official patch notes, same archive, `eq-patches/patch-notes.txt` | High |
| **capture** | NPC list by zone, late November 1999 to January 2000, same archive, `npc_dumps/` | High for level and hit points |
| **post** | Player mail from 1999 and 2000, same archive, `mailing-lists/eqbards/`. The number is the message ID | Medium. First-hand, but players guessed at causes |
| **TAKP** | The Al'Kabor Project database (dump of 2026-11-18) and scripts, rows for the original game | Medium. An emulator tuned to late 2001 |
| **later** | [Drexxell's Sky guide](http://drexxell.net/eq/planeofsky.html) (2006), [eqprogression.com](https://www.eqprogression.com/) (modern servers) | Low for 1999 |

Order of preference: file, patch and capture first, then posts, then TAKP, then later pages. Not read: the Project 1999 and TAKP wikis, which refuse automated readers, and Allakhazam, which asks AI readers to stay out.

## Rules shared by raid mobs

| Rule | Evidence | Built |
| --- | --- | --- |
| Summons its target to itself | patch, June 1999: only a character who has done **more than 10% damage** to it can be summoned. Post 15396: Vox summoned one player and ignored another for three minutes | Yes, with the 10% rule |
| Immune to nonmagical weapons | TAKP, most of them | Marked, but it has no effect until items say whether they are magical |
| Immune to spells cast from outside melee range | TAKP, some. Doubtful: posts describe wizards nuking from afar | No |
| Immune to fear, stun, charm, mesmerize, snare, slow | TAKP, differs per mob. Post 19941 (June 2000): Cazic Thule was snared, though TAKP says immune | Per mob, as TAKP except where noted |
| Returns home and heals when dragged away | TAKP scripts for the two dragons. Paul's rule: only raid bosses leash | Yes, 60 m |
| Death touch, called with the victim's name | posts 11901, 15217, 16997, 20334. The file says magic resist and range 250; TAKP says unresistable and range 1,000 | Yes, see below |
| Rampage and flurry | patch, 8 December 2000, calls them "new skills" | **No** |
| Enrage | No mention found before 2001. TAKP and the 2006 guide give it to Sky bosses | Sky only, marked later |
| Dragons refuse players over level 52 | patch, 22 June 2000 | **No**, after this version |

### Death touch

Cazic Touch does 20,000 damage. Until about December 1999 Cazic Thule used it on the first attacker only. By 15 December 1999 he called names across the whole zone, one about every 30 seconds (posts 11891, 11901). A player away from him could resist it or block it with invulnerability, which the game does not have. Next to him nothing helped.

The caster shouts the name of the victim: "Innoruuk shouts 'CRIER'" (15217).

| Point | Period | TAKP | Built |
| --- | --- | --- | --- |
| Interval, Cazic Thule and Innoruuk | about 30 s (11901), 20 to 30 s (16997) | 45 s | **30 s** |
| Interval, others | not found | 45 s | 45 s |
| Resist | magic, unless in melee range (11901; file agrees on magic) | none | **magic, none in melee range** |

## Left out, and why

| Mob | Reason |
| --- | --- |
| The second Cazic Thule set, TAKP ids 72000, 72002, 72003, 72004, 72090 | Plane of Fear revamp, 14 March 2001 |
| Ten Hate mini-bosses, the later Maestro 76011, the Hand of the Maestro | Kunark or the March 2001 revamp |
| Zordak Ragefire 32001, 32003, 32004; the Icebound Spirit 73107 | Kunark quests |
| King Tranix, Warlord Skarlon, Magi Rokyl | Named fire giants fought by a group. Normal abilities, no leash |
| Nortlav the Scalekeeper (The Hole) | First period mention found is July 2001 |
