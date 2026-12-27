# Epic reward checkpoints

[Quest catalog](README.md) · [All matching source rows](index/epics.tsv) · [P99 epic quest list](https://wiki.project1999.com/Class_Epic_Quest_List)

These TAKP checkpoints identify the grant to trace backward. A class can have two rewards or alternate hand-in NPCs. Use the branch path to find the required items in the linked encounter. Then use [item handoffs](index/handoffs.tsv) for prior NPCs and the [item catalog](../items/README.md) for drops, combines and scrolls.

| Class | NPC and zone | Grant | Branch |
|---|---|---|---|
| Bard | [Baldric Slezaf · dreadlands](zones/dreadlands/t-dreadlands.md#t00633) | [Singing Short Sword 20542](../items/records/20500.md#item-20542) | 23 |
| Beastlord | [Elder Animist Dumul · sharvahl](zones/sharvahl/t-sharvahl.md#t04308) | [Claw of the Savage Spirit 8495](../items/records/08250.md#item-8495) | 42 |
| Beastlord | [Elder Animist Dumul · sharvahl](zones/sharvahl/t-sharvahl.md#t04308) | [Claw of the Savage Spirit 8496](../items/records/08250.md#item-8496) | 42 |
| Cleric | [Avatar of Water · timorous](zones/timorous/t-timorous.md#t05325) | [Water Sprinkler of Nem Ankh 5532](../items/records/05500.md#item-5532) | 9 |
| Druid | [Xanuusus · northkarana](zones/northkarana/t-northkarana.md#t02618) | [Nature Walker's Scimitar 20490](../items/records/20250.md#item-20490) | 16 |
| Enchanter | [a sarnak imitator · burningwood](zones/burningwood/t-burningwood.md#t00301) | [Staff of the Serpent 10650](../items/records/10500.md#item-10650) | 30 |
| Magician | [Master of Elements · airplane](zones/airplane/t-airplane.md#t00012) | [Spell: Summon Orb 19436](../items/records/19250.md#item-19436) | 15 |
| Monk | [Kaiaren · trakanon](zones/trakanon/t-trakanon.md#t05374) | [Celestial Fists 10652](../items/records/10500.md#item-10652) | 27 |
| Monk | [Kaiaren · trakanon](zones/trakanon/t-trakanon.md#t05377) | [Celestial Fists 10652](../items/records/10500.md#item-10652) | 22 |
| Necromancer | [Kazen Fecae · lakerathe](zones/lakerathe/t-lakerathe.md#t02297) | [Scythe of the Shadowed Soul 20544](../items/records/20500.md#item-20544) | 39 |
| Paladin | [Irak Altil · fearplane](zones/fearplane/t-fearplane.md#t00907) | [Fiery Defender 10099](../items/records/10000.md#item-10099) | 35 |
| Ranger | [Faelin Bloodbriar · burningwood](zones/burningwood/t-burningwood.md#t00297) | [Swiftwind 20487](../items/records/20250.md#item-20487) | 18 |
| Ranger | [Xanuusus · northkarana](zones/northkarana/t-northkarana.md#t02618) | [Earthcaller 20488](../items/records/20250.md#item-20488) | 13 |
| Rogue | [Stanos Herkanor · highpass](zones/highpass/t-highpass.md#t01711) | [Ragebringer 11057](../items/records/11000.md#item-11057) | 93 |
| Shaman | [Spirit Sentinel · emeraldjungle](zones/emeraldjungle/t-emeraldjungle.md#t00785) | [Spear of Fate 10651](../items/records/10500.md#item-10651) | 29 |
| Shadow Knight | [Marl Kastane · citymist](zones/citymist/t-citymist.md#t00486) | [Innoruuk's Curse 14383](../items/records/14250.md#item-14383) | 18 |
| Warrior | [Kargek Redblade · freporte](zones/freporte/t-freporte.md#t01124) | [Red Scabbard 17859](../items/records/17750.md#item-17859) | 17 |
| Wizard | [Solomen · soltemple](zones/soltemple/t-soltemple.md#t04607) | [Staff of the Four 14341](../items/records/14250.md#item-14341) | 17 |

## Two indirect rewards

The magician receives [Spell: Summon Orb](../items/records/19250.md#item-19436). The [effect table](../items/evidence/t-effects.tsv) connects the scroll to spell 1944 and then [Orb of Mastery](../items/records/28000.md#item-28034). The orb itself has click effect 1936. Treat learning the spell, summoning the item and activating it as three steps.

The warrior receives a [Red Scabbard](../items/records/17750.md#item-17859). In the [TAKP recipe table](../items/evidence/t-recipes.tsv), recipe 9834 uses 17859 and returns another scabbard ID, 17869, with the two blades. Recipe 13380 combines 10909 and 10910 into [Jagged Blade of War](../items/records/10750.md#item-10908). Recipe 13379 reverses the blade combination. A search for an NPC granting 10908 directly will miss this route.

These are evidence checkpoints, not verified complete walkthroughs. In particular, a script returning the player’s own item can produce a false lead. Compare each hand-in before connecting it to the preceding step.
