# Shadowmen

A shadowman is race 127 in EverQuest, the invisible man (`ivm`). The game draws it as a faint outline. What it holds is drawn like any other item.

## The body

There are two `ivm` models. The one in `global` is empty. The one in `world/ivm` has a full body with every animation and bones for both hands, and it is the one used.

`Shaders/shadowman.gdshader` draws it: a thin shade with a slightly paler rim that slow noise breaks up. It takes its light from the zone, so it is dim at night and does not glow. The values at the top of the file set how faint it is. It casts no shadow. The target outline still follows the whole body.

`Shadowman.Is` decides who gets this look: the `ivm` model and a name with letters. Creatures without a name are triggers of the zone and stay unseen. Later zones also have triggers with names (body types 65 to 67). Leave those out when such a zone gets its creatures.

## What they hold

| Creature | Where | In hand |
|---|---|---|
| a shadowed man | West Commonlands, Innothule, Kithicor, Lavastorm, Lesser Faydark, Nektulos, South Karana | Four kinds: two one-handed weapons, one two-handed weapon, a book, or a ball |
| Ssynthi | Mistmoore | The Shadowed Book when it carries it (20%), otherwise nothing |
| Shadowman Leader | Lesser Faydark | Nothing. Its Shadowed Code Book cannot be held |

The weapons come from the creature's own loot, which is rolled when it comes up (`SpawnedNpc.LootSeed`). So a weapon in its hand is on its corpse. The book and the ball are part of the creature's look and drop only sometimes. None of them has an instrument in the data.

The seed is saved with the zone and sent by the server, so every player sees the same weapons.

## Creatures without a body

- One kind of "an evil eye" in the Gorge of King Xorbb (type 16000) has the invisible man's model by mistake.
- Nameless triggers in Erud's Crossing and The Hole are meant to be unseen.

Every other creature in the launch zones has a model with a mesh.

## Checks

`CAMP_CHECK_FEEL_ONLY=shadow` with `--self-test --zone commons` checks hands, clicking, corpses, loot, saving and how much the body differs from what is behind it, by day and night. With a display it saves pictures named `shadow-*` to `BenchmarkResults/visual`. Use a dark zone such as `mistmoore` too.
