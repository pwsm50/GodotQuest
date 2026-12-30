# Travel in the Plane of Sky

The islands are joined by runed platforms. Click a platform from within 8 m while its key is anywhere in the inventory, and it carries you to the next island. The key is not used up. Without it the platform says "It's locked and you're not holding the key." The sources and their conflicts are in [the research](../research/raid-mobs/sky.md#travel).

## The way up

| From | To | Key | How to get it |
| --- | --- | --- | --- |
| Fairies' island | Noble Dojorn's island | Key of Swords | Sirran, for a Miniature Sword. Or the Key Master |
| Fairies' island | Azaracks' island | Key of the Misplaced | Sirran, for a Lost Rabbit's Foot. Or the Key Master |
| Fairies' island | Quest room | Efreeti's Key | The Key Master |
| Noble Dojorn's island | Azaracks' island | Key of the Misplaced | As above |
| Azaracks' island | Gorgalosk's island | Key of Misfortune | Sirran, for a Broken Mirror |
| Gorgalosk's island | Keeper of Souls' island | Key of Beasts | Sirran, for an Animal Figurine |
| Keeper of Souls' island | Spirocs' island | Avian Key | Sirran, for a Bird Whistle |
| Spirocs' island | Bees' island | Key of the Swarm | Sirran, for a Noise Maker |
| Bees' island | Sister of the Spire's island | Key of Scale | Sirran, for a Dull Dragon Scale |
| Sister of the Spire's island | Eye of Veeshan's island | Veeshan's Key | Sirran, for a Replica of the Wyrm Queen |

Platforms in the quest room and on the last island lead back to the fairies' island without a key.

## Sirran

The death of each island's boss brings a different Sirran, who takes only that island's items and leaves after 20 minutes. Hail him and click the trade, or pick the item up, click it onto him and press Give. He does not take an item when you already hold its key. The Sirran of the bees ignores a hail, so click him with the scale in your inventory or hand it to him. His riddle is under [conversations](raid-bosses.md#conversations). Typing "go away" to the others starts a fight.

The Key Master on the first island asks 420 platinum for the Key of Swords, 200 for the Key of the Misplaced and 1 copper for Efreeti's Key, at 75 charisma.

## The Keeper of Souls

The first carrier, harvester or tamer to die on his island starts 20 minutes, and then he comes. Details are under [scripted arrivals](zone-populations.md#scripted-arrivals).

## Falling off

Below the islands is a zone line to East Freeport, so falling off takes you there.

## Where the game differs

- The two platforms that lead back, and any whose model the EverQuest installation lacks, are stand-ins: a stone disc with glowing runes. The others have [their own model](doors.md).
- The two ways back were places to walk into. Here they are platforms to click.
- Creatures that were chasing you give up when you use a platform. This is a choice for this game.
- The Keeper of Souls comes 20 minutes after the first death on his island. In TAKP a tamer's death starts 48 to 80 minutes.
- The keys vanish when you enter another zone, as in the later emulator.
- Sirran's bracketed words that have no known answer, such as "hassle", are not written.

## Code and checks

- `SkyPlatforms` holds the platforms, keys and items, `RunedPlatforms` draws and picks them, `CreatureTalk` has the trades and `GameplaySession.Sky.cs` connects them.
- `CAMP_CHECK_RAID_ONLY=airplane` with `--self-test` makes every trade and uses every platform, with and without its key, and follows the Keeper's timer in the open world and in a private copy. `CAMP_CHECK_ONLINE_ONLY=keeper` with `--self-test --zone gfaydark` does it with two players on a server that is stopped in between.
