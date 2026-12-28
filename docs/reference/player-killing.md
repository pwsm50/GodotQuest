# Player killing

By default nothing changes for anybody. Only players who turn to Discord can attack each other, and only they can be attacked. [Duels](online.md#duels) work for everyone and stay harmless.

## For players

- **Turning to Discord:** give the Tome of Order and Discord to a Priest of Discord. New characters begin with the tome, and the priest hands out another when asked to read it. Your name turns red.
- **Going back:** ask the priest to read the tome again.
- **Who can attack whom:** both follow Discord, are at most four levels apart, in the same zone, and not in the same group or raid. Traders with an open stall and test players are left alone.
- **Dying:** the killer takes the coin you carry. Your belongings stay on your corpse, and you owe no experience. If a creature strikes the last blow, it is an ordinary death.
- **Help:** someone who keeps to Order cannot heal or strengthen someone who follows Discord. Otherwise a helper nobody can touch would decide the fight.
- Spells and poisons do two thirds of their damage to players. Charm and calming do nothing.
- `/pvp` tells the rule of the server and whether you can be attacked.

In a private world there is nobody to fight, so the choice has no effect there. It is saved with the character.

## For the host

On the settings page, or with a command:

| Command | Rule |
|---|---|
| `killing off` | Duels only |
| `killing choice` | Those who chose it. This is the default |
| `killing everyone` | Everyone from level 6, up to four levels apart |

A change works at once and is kept.

## How EverQuest did it

- On normal servers the Priest of Discord took the tome, and from then on others who had done the same could attack the player. Beneficial spells of other players no longer worked on them. On Project 1999 a Priest of Order in North Qeynos leads back. Here the Priest of Discord does, because his script in the quest data already does so.
- On Rallos Zek everyone could attack everyone within four levels. The killer took all coin and could take one item. Whoever fell to a player lost no experience.
- Tallon Zek and Vallon Zek had teams by race, Sullon Zek by deity.

Sources: the Project 1999 wiki ([Priest of Discord](https://wiki.project1999.com/Priest_of_Discord), [Red99](https://wiki.project1999.com/About_Red99)), and the manual. The two thirds for spells come from a player's recollection in the Project 1999 forum.

Claude's choices: coin only and no items, level 6 as the least on an open server, and the level range of four on normal servers too.

## Technical

- The character carries the choice (`CharacterState.FollowsDiscord`). `SetPVP` in quest scripts changes it, on a server through `Deed.FollowDiscord`.
- The server decides (`GameServer.PlayerKilling.cs`): it fills in `PlayerLook.Red`, tells every game its list of rivals (`Msg.Rivals`) and passes a blow on only between rivals who are near each other.
- A rival is a `CombatMob` with `IsRival`, built like the foe of a duel. Each game rolls its own player's blows, and the victim's game works them out (`Msg.RivalBlow`, `Msg.RivalState`).
- Two rivals count as fighting for 20 seconds after a blow. Standing near a rival is no fight, so resting works.
- The victim's game sends its coin away (`Msg.RivalFall`). The server hands it to the killer only if they struck the victim within the last three minutes, and otherwise sends it back.
- As everywhere online, the games are trusted with their own characters. It is meant for invited players.

## Missing

Teams, taking an item, pets as targets, and a rule against logging out in a fight.

## Check

`CAMP_CHECK_ONLINE_ONLY=killing` with `--self-test`, about a minute.
