# Pets

Pets have bodies since 2026-12-28. They walk with their owner, fight where they stand, are hurt and die. Creatures go for them. A charmed creature is a pet like any other. Everything here works the same in a private world and on a server.

## Orders

The pet window opens with the pet. It shows health, effects and foe, and has a button for each order. A click beside the buttons targets the pet. The same orders work in chat and in macros:

| Command | What it does |
| --- | --- |
| `/pet attack`, `/pet kill name` | Goes for your target, or for the nearest creature of that name |
| `/pet back off` | Ends the fight. The pet stays out of it until you or it are struck again |
| `/pet follow`, `/pet guard`, `/pet sit` | Stays with you, stays at the spot, sits down or gets up |
| `/pet taunt on`, `off` | Whether it draws its foe to itself |
| `/pet hold on`, `off` | Fights only on your word. Takes the ability Pet Discipline |
| `/pet feign` | Plays dead. Takes Feigned Minion, which works 25, 50 or 75 times in 100 |
| `/pet health`, `target`, `leader` | It reports |
| `/pet get lost` | Sends it away. A charmed creature turns on you |

An enchanter's animations take no orders except the last, until Animation Empathy teaches them: rank 1 follow and guard, rank 2 attack, rank 3 the rest.

## In a fight

- A pet defends its owner by itself within 60 m. It has to reach its foe to strike it.
- Every creature keeps two lists of hate, one for the characters and one for their pets, and goes for whoever is highest. Pets taunt every six seconds.
- When a pet dies, its foe turns to the owner. When the owner feigns death, the creature goes on with the pet.
- Pets have the class, skills and spells of their counterparts in the TAKP data. Water pets backstab, fire pets cast, earth pets root, monk skeletons kick. Second blows, off-hand blows and bashes follow the rules for creatures.
- Pets heal 6 health every six seconds, and 30 from level 39. Below that level, sitting adds half.
- Helpful spells reach a pet that is your target, your own or a friend's.
- Pick up an item and click the pet to give it away. A weapon raises its hardest blow to twice the weapon's damage, at most 21 below level 10, and its proc works. A second weapon goes into the other hand. A pet takes eight items. They are lost with it.

## Charm

A charmed creature keeps its own health, blows and class skills. Every six seconds it may break free: one time in four it tests its resistance. The ability Total Domination lowers that. When it breaks free, it goes for whoever held it.

## Online

The pet belongs to its owner's game, which moves it and fights for it. It tells the server what the pet is (`Msg.Pet`) and ten times a second where it is (`Msg.PetMoves`), and the server passes both on. The server keeps a stand-in on the owner's `Fighter`, so that creatures can hate it, follow it and strike it. What a creature does to a pet goes to the owner's game. `CreatureVitals.OnPet` says that a creature is after the pet of its holder.

A charmed creature stays a creature of the server. Its health and effects are there, and the charmer's game moves it. The server ends the charm if the player leaves.

## Code

- `PetState.cs`: one pet. `CombatEngine.Pets.cs`: hate, orders, blows, spells, charm, gifts.
- `GameplaySession.Pets.cs`: bodies and steps of this game's pets, `/pet`, and what others are told. `GameplaySession.FarPets.cs`: the pets of others.
- `PetWindow.cs`: the window.
- Tests: `CAMP_CHECK_PETS_ONLY=rules`, `world` or `1` for both, and `CAMP_CHECK_ONLINE_ONLY=pets`.

## Estimates and differences

- A pet hits 82 times in 100 at its own level, 2 more or less for each level apart. The size of the sitting bonus and how often charm is tested are estimates too.
- The names are put together from syllables written down from memory.
- EverQuest took half the experience when a pet did most of the damage. Here it does not.
- Charmed creatures take no weapons yet.

Sources: [Pets](https://wiki.project1999.com/Pets), [Pet Guide](https://wiki.project1999.com/Pet_Guide) and [Aggro](https://wiki.project1999.com/Aggro) on the Project 1999 wiki, [Animation Empathy](https://everquest.allakhazam.com/wiki/EQ:Animation_Empathy) and [Pet Discipline](https://everquest.allakhazam.com/wiki/EQ:Pet_Discipline) on Allakhazam.
