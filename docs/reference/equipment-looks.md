# Equipment looks

What worn and held items look like on the player and on the character sheet. The code is in `Scripts/Player`: `ArmorTextures.cs`, `EqBodyVariant.cs`, `EqWeaponModels.cs` and `EqOffHand.cs`.

## Armor

Every item has an EverQuest material number and sometimes a color.

| Material | Look |
| --- | --- |
| 0 | Cloth. The body's own clothes, tinted when the item has a color |
| 1, 2, 3 | Leather, chain and plate textures of the race |
| 4 | Monk armor. Only humans and erudites have it, and other races show leather. Gnomes also have a cap |
| 10 to 16 | Robes. A mesh of its own with textures `clk04` to `clk10` |
| 17 to 23 | The armor of Velious: two kinds each of leather, chain and plate and one for monks |

- **Each part shows its own item**: chest, arms, wrist, hands, legs and feet. The first wrist wins over the second.
- **Color** is multiplied with the texture. An item without a color keeps the texture as it is. Before, such items turned gray.
- **Robes** replace the chest, arms and legs. They come with their own hands and feet, which still show gloves and boots. Erudites wear the matching hood.
- **Helmets** are head meshes: one leather, one chain and one plate for each race and gender. The chosen face stays. Cloth caps do not show.
- **A hidden helmet** (Paul, 2026-12-28): a click on the small light beside the head slot hides or shows it. The light is lit while it shows, also when the slot is empty. `CharacterState.HidesHelmet` keeps the choice, in `CharacterSave` and on the corpse. Whatever draws a character or tells others about their looks asks `CharacterState.ShownItem`, never `GetEquippedItem`. `WornGear` leaves a hidden helmet out, so other games and the server are not told of it, and no message has a field for it. `/inspect` still lists it, because it is a list of the gear and not a look. A robe's hood shows as it does without a helmet.
- **Velious armor** has its own textures for every race, from the Quarm client (`quarm/global17` to `global23`). The monk kind exists only for humans and iksar. Without a texture the body shows the older leather, chain, plate or monk armor, and helmets always keep the older shape. Material 7, Kunark's scale armor, has no texture in either installation and shows chain.
- **Vah Shir** have fur textures on the bare body (`kemchsk01`) and armor under other names in `global7_chr.s3d`. No model names that armor, so the extractor leaves it behind. The converter's `--fur-armor` copies it, and `run.ps1` does so when it is missing. They have cloth, leather, chain and plate. A robe shows as cloth on them, Velious armor as the older kind, and helmets do not show, because EverQuest has none of these for them. `kem_00` looks like a robe's mesh by its name but is a head with a mane.
- Belts, shoulders, cloaks and jewelry never show in EverQuest.

## Held items

- Each item uses the model of its EverQuest item number. Models keep their own size and grow only with the body.
- A weapon's head points up and its face or cutting edge forward (`EqWeaponModels.Upright`). In EverQuest's models the head is at +X and the face at -Y. The extractor turned models without bones half around, 340 of the 478 that were measured, so they are turned back. Two skull maces, `it10020` and `it10021`, look to the right by design. Claws (`it71`, `it94`, `it98`, `it136`, `it10015`, `it10029`, `it10516`) are longest along -Y and point forward out of the fist by the same rule. Other models that are long along Y or Z, such as the arrow, stand up along that side.
- Vah Shir arms hang down, and an upright weapon would run along the wrist. For them the weapon follows EverQuest's own hand bone instead: forward through the fist, edge down (`EqWeaponModels.Forward`).
- The mandolin `it138` and the lute `it21` have their strings at -Z, the lutes `it10603` and `it11502` at +Z. The first two get another half turn around the neck, so that all four show their strings.
- A shield sits on the forearm, turned half around because the extractor mirrored it. Anything else in the off hand is held like the main weapon.
- Drums (`it11501`, `it10602`, `it10509`) and the tambourine (`it137`) are the exception in the off hand. Their side touches the grip, so they stay as EverQuest places them on the bone. That puts them against the palm, where the drumming animation expects them.
- The hand bones have their own scale in EverQuest's models. A troll's off hand and an ogre's main hand draw things larger, and this is left as it is. A dwarf man's off hand would draw them 2.4 times their size, twice as big as his main hand, so the game shrinks them to match the main hand.
- `it62` (Fiery Avenger, SoulFire, Flaming Sword of Xuzl) and `it160` (Fiery Defender) have a blade of flames. The mesh of `it62` cannot be read, so the plain two-handed sword `it2` stands under the flames.
- `it68` and `it210` are nearly invisible on purpose. Their textures are transparent.
- A torch carries one flame of the [volumetric fire](fire.md), which follows the hand and burns straight up.
- 20 items, such as lightstones, coins and Fire Beetle Eyes, have no model of their own. EverQuest shows a small pouch, and so does this game.
- Bows and arrows are not drawn while they are only worn.

## Creatures and townspeople

- A weapon or shield that a creature will drop is in its hand, so what you see can be won. Without one it holds what EverQuest gives its kind, such as a guard's sword and shield. Those models are only for show.
- Robes, dyed armor and mixed sets go onto the plain body of the playable races. One template for each look is shared by everyone who wears it.
- The data is `CreatureGear.json`, written by `node tools/build-creature-gear.cjs <dump.sql>` from the same TAKP dump as the loot. 1,063 kinds are in it. The Greater Faydark goes by name, because its creatures have other numbers.
- What a creature holds follows from `SpawnedNpc.LootSeed`, which the server sends, so every player sees the same. A corpse keeps the kind of its creature (`Remains.Kind`) and with it the robe and the colors.
- Disarm works on a weapon that is only for show too, and empties the hand.
- Creatures without hand bones hold nothing.
- Some skeletons have the bone for a shield at an angle. `EqWeaponModels.OnForearm` turns the shield so that it lies on the outside of the arm.

## On the ground

An item on the ground shows its own model, laid flat, or EverQuest's pouch `it63` (`CreatureGear.OnGround`, `GroundItems.cs`). Models below 28 cm are enlarged to that, or nobody would find them. Without the EverQuest files a round bag stands in.

## Light

The extracted files hold normals in other axes than their points, and not in one way for all models, so light fell on the wrong side of every character, creature and held item. `ModelNormals.cs` makes them anew from the surfaces while a file loads, on the side that is drawn, and leaves those that already fit. Everything that loads through `EqGltfLoader` gets this; new code must not read an extracted model past it. Saved creatures (`mob_near_cache`) carry a version in their name that has to rise when this changes. Zones have their own, `ZoneNormals.cs`. Models made for this game (`Models/RaidGear`) come right as they are.

`CAMP_CHECK_LOOKS=light` measures it and, with a display, saves pictures of bodies, creatures and items lit from one side. `CAMP_CHECK_LIGHT="hum orc,it1"` picks the models.

## Sources

Materials, colors and models come from the items table of the TAKP (EQMacEmu) database, a later source than March 2000. The meshes and textures come from the local EverQuest files.

Items that creatures drop or merchants sell are in `Loot.items.json`. The looks of the other hand-written items are in `ItemLooks.json`, made with `tools/import-looks.cjs`. Where a name is not in EverQuest, the tool takes the piece of the same set for that slot, for example Valorium Chestplate for the Valorium Breastplate. The Silk set takes Raw Silk, whose chest piece is a robe.

## Not matched

These hand-written items are not in the database. They keep a guessed look:

- Scale Helm, Jacket, Sleeves, Leggings, Gloves, Boots and Bracers
- Rusty Quarterstaff, Hand Wraps, Fine Steel Mace, Fine Steel Battle Axe, Fine Steel Long Bow, Fighting Batons, Runed Mace

Also unknown or missing:

- The exact brightness of tinted armor in the 2000 client.
- Of the glowing weapons, only the [epic ones](epic-weapons.md) have an effect. Only those, torches and burning weapons light their surroundings.

## Corpses

A corpse notes the body texture and head of the creature that it was (`Remains.Skin` and `Head`, from `ActorModels.LookOf`), in saves and on a server too. `CAMP_CHECK_FEEL_ONLY=corpse` with `--self-test --zone rathemtn` compares the living and the dead for every look of all zones. `CAMP_CHECK_CORPSE_PART=1/6` goes through a sixth of them, so that parts can run side by side. With a display it saves pictures named `corpse-*` to `BenchmarkResults/visual`.

A player's corpse shows what lies on it (`WornGear.Of(PlayerCorpse)`): armor, robe, helmet, weapon and shield, on the same model and with the same code as a living player. What its owner takes back no longer shows. On a server the gear goes along with `Grave`.

## Checks

`CAMP_CHECK_FEEL_ONLY=looks` with `--zone` checks what creatures wear and hold, and items on the ground. With a display it takes pictures.

`CAMP_CHECK_LOOKS=1` with the self-test dresses all 24 bodies in every material and looks for missing textures, meshes and models. With a display it saves pictures named `look-*` to `BenchmarkResults/visual`. `CAMP_CHECK_LOOKS=items` lists what has no sourced look.

`CAMP_CHECK_INVENTORY_ONLY=helmet` checks the hidden helmet in a private world, `CAMP_CHECK_ONLINE_ONLY=helmet` with a second player on a server.

`CAMP_CHECK_LOOKS=held` takes pictures of every held model in the hand, and `=instruments` of every instrument on every body, standing, running and playing. `=doll` puts every held item in each hand that takes it on the character window's doll and fails when one does not show. `=grip` takes close-ups of the fists from three sides, of the Vah Shir unless `CAMP_CHECK_HOLD_BODIES` names others, in the movement `CAMP_CHECK_HOLD_CLIP`. `CAMP_CHECK_HOLD_MODELS` and `CAMP_CHECK_HOLD_BODIES` narrow both down.
