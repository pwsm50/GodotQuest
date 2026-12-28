# Mounts

Horses came with Luclin. Whoever has a bridle clicks it in the pack and rides after three seconds.

## Getting one

- **Stable hands in the Bazaar.** Kaye sells the fast bridles, Brack the slow ones. Tan and brown cost least, white and black a little more: from 8,000 platinum for a rope bridle to 150,000 for an ornate chain bridle.
- **Paladins and shadow knights** learn Holy Steed or Unholy Steed as an [alternate advancement](alternate-advancement.md) ability from level 59.
- To try one, `/give Brown Rope Bridle`.

| Bridle | Faster than on foot |
| --- | --- |
| Rope | 7% |
| Leather | 43% |
| Silken | 79% |
| Chain | 114% |
| Ornate chain, guide issue, both steeds | 150% |

## Riding

- A mount runs at its own speed. Spirit of Wolf, bard songs, run speed abilities and snares do not change it. Roots and weight do.
- It stays until it is sent away: click its icon among your effects.
- Standing still and not attacking, a rider rests as if sitting, meditation included. Creatures do not take a rider for somebody sitting.
- Food and drink last a third as long.
- Mounts are for the outdoors, so not in dungeons, and not in Sanctus Seru. They leave at the zone line. In the Bazaar they are allowed.
- They do not swim, and leave as soon as the rider would have to. Feign death and death end the ride too.
- Elementals, trees and skeletons cannot sit on one, so those illusions and a mount exclude each other.
- Spells and swings work from the saddle. A spell still breaks when the rider moves.
- Other players see the horse.

## Known gaps

- Nobody sells drogmors, the lizards of the same five speeds, in EverQuest's data for this time. Their spells and bodies are here, but no item casts them.
- Others see a rider's swings but not the gesture of a spell.
- Falling off while drunk, and the skills that EverQuest forbids in the saddle, are missing.
- A mount stays through logging out. EverQuest takes it away.
- Hooves make no sound.

## In the code

`tools/import-mounts.cjs <takp.sql>` writes `Scripts/Game/Content/Mounts.json`: for each spell the animal, its coat and its speed, and the zones without riding. Never edit it by hand. The rules follow the source of the TAKP server.

| File | What |
| --- | --- |
| `Characters/Mounts.cs` | The list. `CharacterState.Mount` is what somebody rides, from the effect with a `MountSpell` |
| `Combat/CombatEngine.Mounts.cs` | Who may ride where, resting, getting off |
| `World/MountBody.cs` | The animal: gaits, coat, and the height of the `rider` bone, where the hips of the rider go |

The horse is the model `hsm`, the drogmor `hsf`. Riders hold EverQuest's own pose for it, the clip `p09` (`AvatarAnimState.Ride`). Everything else they do goes over it from the chest up. `PlayerLook.Mount` tells other players.

## Tests

`CAMP_CHECK_MOUNTS_ONLY=1` with `--self-test` checks the rules. A zone code instead of `1` rides there, and with a window it saves pictures of every race on every animal to `BenchmarkResults/visual/mounts-*.png`.
