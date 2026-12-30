# Epic weapons

Every epic weapon up to the Planes of Power is surrounded by an effect of its own. Nothing of it is a picture: light, smoke and fire are volumes marched through 3D noise, and notes, leaves, drops, stones and skulls are real shapes. EverQuest's own particle pictures are not used.

## What each one shows

The places and most colors follow the emitters in EverQuest's own models. Three of them had none, so their effect is made up from the item's name and story.

| Class | Weapon | Model | EverQuest | Here |
| --- | --- | --- | --- | --- |
| Bard | Singing Short Sword | `it148` | Blue notes at five places of the blade | Notes swell on the blade, sag, drip off and fall, turning; blue and violet strands and sparks |
| Beastlord | Claws of the Savage Spirit | `it10029`, `it10015` | White puffs from the off hand's claw | Pale spirit mist that rises from both claws |
| Cleric | Water Sprinkler of Nem Ankh | `it156` | Blue stars at the ball | A ball of water that sprinkles drops and spray |
| Druid | Nature Walker's Scimitar | `it150` | Green leaves | Leaves that flutter down out of green light, fireflies |
| Enchanter | Staff of the Serpent | `it157` | Nothing | Pink and blue threads that coil up the snake, haze at its head |
| Magician | Orb of Mastery | `it151` | Stars in four colors at the gems, a purple whorl | Fire, water, earth and air circle the gems, violet lightning between them |
| Monk | Celestial Fists | `it159` | A turning yin and yang | A light and a dark spirit that chase each other around each bare hand, upright and facing forward like the original's disc (until 30 December 2026 they lay level). Aid Eino in the Plane of Knowledge has it on one hand, as in the TAKP data |
| Necromancer | Scythe of the Shadowed Soul | `it153` | Pale stars at the head | Black smoke with green veins along the blade, souls that rise |
| Paladin | Fiery Defender | `it160` | 24 fires along the blade | The [volumetric fire](fire.md), tongues around it and embers |
| Ranger | Swiftwind | `it149` | Nothing | Wind that winds around the blade, small lightning |
| Ranger | Earthcaller | `it149` | Nothing | Stones that hover around the blade and fall, dust, gold light |
| Rogue | Ragebringer | `it140` | A ball of poison at the tip | Poison that drips and smokes, a boiling ball at the tip |
| Shadow Knight | Innoruuk's Curse | `it145` | Red skulls from the guard | Ghostly skulls that rise through dark smoke with red veins |
| Shaman | Spear of Fate | `it154` | A blue corona around the feathers | A burning blue ring |
| Warrior | Blade of Tactics, Blade of Strategy | `it141`, `it142` | A blue and a red stream | Blue and red fire that streams up the blade |
| Warrior | Jagged Blade of War | `it146` | Both streams | Both, wound around each other |
| Wizard | Staff of the Four | `it155` | Blue lightning on a ball with a fire inside | The same, with sparks down the staff |

## How it works

- `WeaponLooks.cs` lists what each weapon shows, by its model. Change colors, places and amounts there.
- `WeaponEffect.cs` is a child of the weapon's model, so it follows the weapon in either hand, at any size and turn, on every body. `EqWeaponModels.TryLoad` adds it.
- `EqFists.cs` hangs the monk's effect on each hand that holds nothing, because gloves have no model.
- `weapon_aura.gdshader` marches the volumes. `weapon_motes.gdshader` moves what comes off: it stays on the weapon for a while, then lets go and moves through the world, so a swing leaves it behind. `weapon_wisp`, `weapon_shape` and `weapon_skull` draw it. The shapes are made in `WeaponShapes.cs`.
- Items on the ground show no effect.

Copies of a model keep only what Godot stores: exported fields and metadata. `ActorModels.Held` hands out copies, so whatever hangs on a held item has to use one of the two. `HeldFlame` did not, and other players' torches and burning weapons had no visible flame until this was found.

## Online

Nothing new is sent. Each game draws the effects from the gear that it already knows of the others (`WornGear`).

## Cost

The graphics card moves everything. Volumes show up to 60 m and motes up to 35 m, and the farther away, the fewer steps. Only the eight weapons nearest to the camera light their surroundings. A crowd of 40 costs about 1 ms of graphics card time per frame on an RTX 3070 laptop at 3440x1440 (28 December 2026).

## Checks

- `CAMP_CHECK_LOOKS=epics` with `--self-test`: every epic weapon and a copy of it have their effect, the character sheet too, and at most eight give light. With a display it saves pictures named `epic-*` at rest and in a swing, and one of a crowd of 40 with its cost. `CAMP_CHECK_HOLD_MODELS` narrows the pictures down to some item ids or `crowd`, and `CAMP_CHECK_EPIC_DAY=1` takes them in daylight.
- `CAMP_CHECK_FEEL_ONLY=epics` with `--zone`: the player in the world.
- `CAMP_CHECK_ONLINE_ONLY=epics`: the player and somebody else on a server.
