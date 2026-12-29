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

Drag a button from the pet window to a hotbar to give the order from there, with a click, its key or `/cast` and the slot's number. It lights up while the pet does it, and is dark without a pet. The slot stays for the next pet. A right-click clears it. Hotbars belong to each player's own game.

An enchanter's animations take no orders except the last, until Animation Empathy teaches them: rank 1 follow and guard, rank 2 attack, rank 3 the rest.

## Spells for pets

| Spell | Who | What it does |
| --- | --- | --- |
| Summon Companion | Magician 39, Enchanter, Necromancer and Shaman 44, Shadow Knight 52 | Brings the pet to you and ends its fight. What fought it still hates it. Not for charmed creatures |
| Tiny Companion | Shaman 16, Druid 17, Beastlord, Enchanter, Magician, Necromancer and Shadow Knight 19 | Half its size, down to a quarter of the usual one. Not for charmed creatures |
| Valiant Companion | Magician 59 | Nothing frightens the pet for 3.5 minutes |
| Sight Graft | Necromancer 12 | You look through its eyes until you take a step |
| Voice Graft | Necromancer 16 | What you `/say` comes from the pet, and is heard around it |
| Rage of Zomm | Magician 55 | A fragile elemental fights your target for 18 seconds, beside your pet |
| Dyzil's Deafening Decoy | Magician 56 | A pet for 30 seconds. Its noise hurts and angers what you fight, within 12 m, every three seconds. Uses up a malachite |

Magic that makes you invisible, also only to the undead or to animals, sends your pet away and breaks a charm, as in EverQuest. The Hide skill does not.

You cannot have more than one pet at a time. To call or charm another, send the first one away. Rage of Zomm, servants and familiars do not count.

## Items that strengthen pets

Wear the item while the pet is summoned. The pet keeps the bonus when you take the item off, and it is saved with the pet. An item in a bag does nothing. Only the first item of this list that fits counts. The numbers are from the TAKP server (`zone/pets.cpp`), and the level is that of the pet without the item.

| Item | Pets | Of level | Level | Lowest blow | Highest blow | Health | Armor | Attack |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Symbol of Ancient Summoning, from level 65 | Magician | 40 to 60 | +1 | +4 | +11 | +30% | +30 | +25 |
| | Necromancer | 40 to 60 | +1 | +2 | +8 | +30% | +30 | +25 |
| | Beastlord | 40 to 60 | +1 | +1 | +9 | +30% | +30 | +25 |
| Gloves of Dark Summoning, from level 60 | Magician, Necromancer | 40 to 60 | +1 | +1 | +3, or +4 for the pet of the magician's epic staff | +15% | +20 | +20 |
| Encyclopedia Necrotheurgia | Necromancer | 40 to 48 | +1 | | +2, or +4 for the Emissary of Thule | +6% | +5 | +5 |
| Staff of Elemental Mastery | Magician, its own element | 40 to 48 | +1 | | +2 | +6% | +5 | +5 |
| Broom of Trilon | Magician, air | 4 to 41 | | | | +20% | | +7 |
| Shovel of Ponz | Magician, earth | 4 to 41 | | | | | | +10 |
| Torch of Alna | Magician, fire | 4 to 41 | | | | +25% | | +5 |
| Stein of Ulissa | Magician, water | 4 to 41 | | | | +10% | | +8 |

Shamans, enchanters, shadow knights and the others have no such items up to Planes of Power. The table is in `CombatEngine.PetFocus.cs`. The pet belongs to its owner's game, so a server needs to know nothing of the item: its level and health go out as with any pet.

## Servants and familiars

The creatures of Call of Xuzl, Servant of Ro, Host of the Elements, Wake the Dead and Spirit Call have bodies and run to their foe. Nothing can hurt them. A wizard's familiar walks along while its spell lasts. It neither fights nor can be hurt. Others on a server see all of them.

## In a fight

- A pet defends its owner by itself within 60 m. It has to reach its foe to strike it.
- Every creature keeps two lists of hate, one for the characters and one for their pets, and goes for whoever is highest. Pets taunt every six seconds.
- When a pet dies, its foe turns to the owner. When the owner feigns death, the creature goes on with the pet.
- Pets have the class, skills and spells of their counterparts in the TAKP data. Water pets backstab, fire pets cast, earth pets root, monk skeletons kick. Second blows, off-hand blows and bashes follow the rules for creatures.
- What happens to your pet is shown over its head, not over yours, and only the pet flinches.
- Pets heal 6 health every six seconds, and 30 from level 39. Below that level, sitting adds half.
- Helpful spells reach a pet that is your target, your own or a friend's.
- **P** or **Items** in the pet window shows what your pet carries, with the weapon in each hand and its hardest blow.
- Drop an item on that window, or on the pet, to give it away for good. A weapon raises its hardest blow to twice the weapon's damage, at most 21 below level 10, and its proc works. A second weapon goes into the other hand. A pet takes eight items. They are saved with the pet and lost with it. It takes no bags and no No Drop items.

## Charm

You can give a charmed creature items as well, in the pet window (P) or by clicking it. Weapons, armor, haste and resistances count, so an item with negative magic resistance makes the next charm hold better. As in EverQuest:

- **When the charm breaks** it keeps everything, and uses it against you.
- **When somebody kills it then**, your items are on its corpse with its own loot.
- **When it dies while charmed**, they are gone.
- It takes nothing with charges, no bags and no No Drop items. A thief can take small things from it.

A charmed creature keeps its own health, blows and class skills. Every six seconds it may break free: one time in four it tests its resistance. The ability Total Domination lowers that. When it breaks free, it goes for whoever held it.

## Online

The pet belongs to its owner's game, which moves it and fights for it. It tells the server what the pet is (`Msg.Pet`) and ten times a second where it is (`Msg.PetMoves`), and the server passes both on. The server keeps a stand-in on the owner's `Fighter`, so that creatures can hate it, follow it and strike it. What a creature does to a pet goes to the owner's game. `CreatureVitals.OnPet` says that a creature is after the pet of its holder.

A charmed creature stays a creature of the server. Its health and effects are there, and the charmer's game moves it. The server ends the charm if the player leaves. It also keeps what the creature was given (`SpawnedNpc.Gifts`, saved with the zone) and tells everybody with `Msg.PetGift`. A gift that arrives after the charm goes back to the giver.

## Code

- `PetState.cs`: one pet. `CombatEngine.Pets.cs`: hate, orders, blows, spells, charm, gifts. `CombatEngine.PetSpells.cs`: the spells above, decoy and familiar.
- `PetSpells.json`: the seven spells above and the creatures of two of them, written by hand.
- `GameplaySession.Pets.cs`: bodies and steps of this game's pets, `/pet`, and what others are told. `GameplaySession.FarPets.cs`: the pets of others.
- `CarriedGear.cs`: what given items do, for pets and creatures.
- `PetWindow.cs`: the window. `ActionBarUI.Pets.cs`: its orders on a hotbar.
- `PetInventoryWindow.cs`: what it carries. It shows the owner's own `PetState.Items`, so it needs nothing from a server.
- Tests: `CAMP_CHECK_PETS_ONLY=rules`, `world` or `1` for both, and `CAMP_CHECK_ONLINE_ONLY=pets`.

## Estimates and differences

- Pets grow with their level, unlike in EverQuest: from the height of a gnome at level 1 to that of a high elf at level 60, whatever the model. Long bodies count as half as high as they are long, so wolves, tigers and alligators stay lower. Charmed creatures and familiars keep their own size. `GameplaySession.UsualSize` takes the heights from the races.
- A pet hits 82 times in 100 at its own level, 2 more or less for each level apart. The size of the sitting bonus and how often charm is tested are estimates too.
- The names are put together from syllables written down from memory.
- EverQuest took half the experience when a pet did most of the damage. Here it does not.
- Health and blows of the decoy, the health of Zomm's elemental, and how often and how far the decoy is heard are estimates. The decoy's damage shield is missing, because no source gives its strength. It only angers creatures that are in the fight already.
- Every familiar looks like an imp. That is what a source says of the first one, and none was found for the others.
- Summon Warder is left out, because the beastlord's own line of spells replaced it.

Sources: spell pages of the Project 1999 wiki, [Allakhazam](https://everquest.allakhazam.com/db/rawspell.html?spell=1284) and [eqlwiki](https://eqlwiki.com/Minor_Familiar), [Pets](https://wiki.project1999.com/Pets), [Pet Guide](https://wiki.project1999.com/Pet_Guide) and [Aggro](https://wiki.project1999.com/Aggro) on the Project 1999 wiki, [Animation Empathy](https://everquest.allakhazam.com/wiki/EQ:Animation_Empathy) and [Pet Discipline](https://everquest.allakhazam.com/wiki/EQ:Pet_Discipline) on Allakhazam.
