# Player killing

By default nothing changes for anybody. Only players who turn to Discord can attack each other, and only they can be attacked. [Duels](online.md#duels) work for everyone and stay harmless.

## For players

- **Turning to Discord:** give the Tome of Order and Discord to a Priest of Discord. New characters begin with the tome, and the priest hands out another when asked to read it. Your name turns red.
- **Going back:** ask the priest to read the tome again.
- **Who can attack whom:** both follow Discord, are at most four levels apart (teams have their own limits), in the same zone, and not in the same group or raid. Traders with an open stall and test players are left alone.
- **Dying:** the killer takes the coin you carry. Your belongings stay on your corpse, and you owe no experience. Where the host allows it, the killer may also choose one item, see below. If a creature strikes the last blow, it is an ordinary death.
- **Help:** someone who keeps to Order cannot heal or strengthen someone who follows Discord. Otherwise a helper nobody can touch would decide the fight.
- **Pets** of somebody you can attack can be attacked too, and defend themselves and their owner. Charmed creatures and test players cannot.
- **No way out:** in a fight you cannot camp. Whoever quits or loses the connection within 20 seconds of the last blow leaves a body behind for a minute. If it is killed, you die when you come back, and your killer gets the prize then. If it is only hurt, you come back hurt.
- Spells and poisons do two thirds of their damage to players. Charm and calming do nothing.
- `/pvp` tells the rule of the server and whether you can be attacked.

In a private world there is nobody to fight, so the choice has no effect there. It is saved with the character.

## Guild wars

- The leader of a guild types `/guildwar 5 Blue Shield` for a war of five days, 1 to 14. It begins when the leader of the other guild does the same with the same number of days. An offer stands for a day, or until the server restarts, and a leader who is away hears of it on coming back.
- All members of the two guilds can then attack each other wherever they meet, whatever their level, and without following Discord. Nobody else is involved. Members of the same group or raid are left alone as always.
- `/guildpeace Blue Shield` offers peace, and the war ends when both leaders have done so. Before a war it turns the challenge down or takes it back. A war also ends when its time is up or when one of the guilds ends.
- What a kill brings and costs is the same as above. `/guildwar` alone lists the wars of your guild, and `/pvp` tells of them too.
- With `killing off` there are no wars, and those that are on pause.

## For the host

On the settings page, or with a command:

| Command | Rule |
|---|---|
| `killing off` | Duels only, and no guild wars |
| `killing choice` | Those who chose it. This is the default |
| `killing everyone` | Everyone from level 6, up to four levels apart |
| `killing teams off` | Everybody for themselves. This is the default |
| `killing teams race` | Teams by race, up to eight levels apart: humans, barbarians and erudites; dwarves, halflings and gnomes; elves, half elves and Vah Shir; dark elves, ogres, trolls and iksar |
| `killing teams deity` | Teams by deity, whatever the level: good (Erollisi Marr, Mithaniel Marr, Quellious, Rodcet Nife, Tunare), evil (Bertoxxulous, Cazic-Thule, Innoruuk, Rallos Zek) and neutral (all others) |
| `killing items on`, `killing items off` | Whether the killer may take one item. Off is the default |

**Teams** only count for those who can be attacked. Members of a team cannot attack each other, and different teams can neither group nor help each other.

**Items:** a window shows the killer what there is, and they choose one item within three minutes. Weapons, shields, bows, ammunition, bags, anything inside a bag and anything No Drop stay with their owner.

A change works at once and is kept.

## How EverQuest did it

- On normal servers the Priest of Discord took the tome, and from then on others who had done the same could attack the player. Beneficial spells of other players no longer worked on them. On Project 1999 a Priest of Order in North Qeynos leads back. Here the Priest of Discord does, because his script in the quest data already does so.
- On Rallos Zek everyone could attack everyone within four levels. The killer took all coin and could take one item. Whoever fell to a player lost no experience.
- On Rallos Zek the item could not come from the hands, the range or ammunition slot, or a bag.
- Tallon Zek and Vallon Zek had teams by race, eight levels and coin only. Sullon Zek had them by deity, without a level limit, but nobody below level 6 could be attacked.
- `/guildwar` and `/guildpeace` took both leaders and lasted 1 to 14 days, and all members were open to each other ([command list](https://www.tapatalk.com/groups/otherworlds31279/eq-commands-in-game-t1017.html)).
- After /quit the character stayed in the world for a moment and could die. An attack ended /camp.

Sources: the Project 1999 wiki ([Priest of Discord](https://wiki.project1999.com/Priest_of_Discord), [Red99](https://wiki.project1999.com/About_Red99)), the manual and its supplement, and players' accounts of Rallos Zek and Sullon Zek. The two thirds for spells come from a player's recollection in the Project 1999 forum.

Claude's choices, not confirmed: the deities of each team (no list was found), a minute for the body and 20 seconds for the fight, three minutes to choose an item, teams only among those who can be attacked, level 6 as the least on an open server, the level range of four on normal servers too, and no level range and at most 10 wars at once for a guild. Healing somebody in a guild war is open to everyone, unlike with Discord.

## Technical

- The character carries the choice (`CharacterState.FollowsDiscord`). `SetPVP` in quest scripts changes it, on a server through `Deed.FollowDiscord`.
- The server decides (`GameServer.PlayerKilling.cs`): it fills in `PlayerLook.Red`, tells every game its list of rivals (`Msg.Rivals`) and passes a blow on only between rivals who are near each other.
- A rival is a `CombatMob` with `IsRival`, built like the foe of a duel. Each game rolls its own player's blows, and the victim's game works them out (`Msg.RivalBlow`, `Msg.RivalState`).
- Two rivals count as fighting for 20 seconds after a blow. Standing near a rival is no fight, so resting works.
- The victim's game sends its coin away (`Msg.RivalFall`). The server hands it to the killer only if they struck the victim within the last three minutes, and otherwise sends it back.
- A blow with `DuelBlow.OnPet` is meant for the pet. A rival's pet is a `CombatMob` with `IsRivalPet`, and its health is in percent.
- Guild wars are in `GameServer.GuildWars.cs` and in `guilds.json`, with both guilds. They only add to the list of rivals. `PlayerLook.Red` stays false, because others cannot attack those players.
- Teams are worked out in `PlayerTeams`, from the race a character was born with or its deity.
- **Items:** the fall lists what may go. The killer's choice goes to the victim's game (`Msg.RivalTake`), which takes the item off the corpse and sends it (`Msg.RivalGift`). Only the server's record of the fall makes that possible, once.
- **Bodies:** `GameServer.Fugitives.cs` keeps the guest, counts the blows itself, without armor or resistances, because the player's game is gone. A death is kept in `feuds.json` next to the accounts until the player is back (`Msg.RivalAbsence`), and so is coin for a killer who is away. Wounds are forgotten after five minutes or when the server stops. A stop of the server leaves no bodies.
- As everywhere online, the games are trusted with their own characters. It is meant for invited players.

## Missing

Charmed creatures of a rival and test players cannot be attacked. Whoever never comes back after their body was killed keeps their coin.

## Check

`CAMP_CHECK_ONLINE_ONLY=killing` with `--self-test`, about two minutes.
