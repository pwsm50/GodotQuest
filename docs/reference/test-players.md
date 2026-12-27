# Local test players

Use `/bot` to summon one test player at your current location, or `/bot 3` to add three. Up to 23 can be present, enough for a full raid with the player. Stand near solid ground. `/bot list` shows health, mana, buff count and current activity. `/bot clear` dismisses the group. Summoning is available through local chat without enabling debug mode.

Each bot announces itself in Say, then speaks at random intervals of 16–45 seconds. Filter Say and Combat in separate chat windows to test routing. The character chat log includes these messages. Names carry a [Bot] suffix.

## Behavior

- Each cleric starts at your level or level six, whichever is higher. It uses its own CharacterState, starter gear stats, mana and CombatEngine. It can cast Minor Warding, Healing and Smite, swing in melee, take damage and revive after ten seconds.
- The 60 m radius stays centered on the summon point. Bots use the zone floor, wall checks and local steering. They pick visible ordinary mobs up to two levels higher and avoid raid bosses, protected mobs, charmed mobs, targets already claimed by bots and the player's current target or fight. They can get stuck around complex terrain. There is no full path planner.
- Bots are temporary zone actors. Their damage and kills affect the real zone and normal respawn timers. Dismissal does not rewind kills. Bot kills use the uncredited death path and never grant player XP or quest progress. Allied kills now supply loot to the group or raid. The bots disappear on logout or zoning.
- The opponent inside each bot's combat engine is a separate copy for retaliation and swing timing. The live mob still follows its normal movement. The player does not inherit the bot's aggro. This is a local simulation. Shared threat, group buffs and party XP remain future work.

## Local groups and raids

- Say has a 30 m radius and combat text a 20 m radius, including floating numbers. Your own fights always show, at any distance. Group and raid chat are zone-wide. Use `/g` and `/rs` or `/raid`. Chat filters include Raid.
- `/invite Kessa` starts a group. `/raidinvite Orlen` starts a raid with your current group. Both commands accept the current target if no name follows. Right-click a bot's target frame for the same choices. `/groupcreate` and `/raidcreate` start solo. Bots automatically accept. Membership lasts for the zone session.
- For a whole-party invite, try `/bot 3`, `/bot group Orlen Tavin`, `/invite Kessa`, then `/raidinvite Tavin`. Orlen accepts on behalf of both bots. Existing groups take an empty raid group where possible. The full party must fit together.
- Groups hold six, raids four groups and 24 total. A star identifies a group leader and a diamond the raid leader. The raid leader can drag members between groups, drop on a member to swap when full, and right-click to appoint group leaders or remove raiders. `/groupleader Name` promotes within the current group of the named player.
- Group leaders use `/kick Name` for their own members. Removed raiders remain ungrouped until moved or invited into a group. Only the raid leader can add players from outside the raid or use `/raidkick Name`. `/raiddisband` preserves parties. `/leave` exits the roster, disbanding the raid if used by its leader.
- Set the raid dropdown or use `/raidloot leader`, `/raidloot roundrobin`, `/raidloot free`, `/raidloot random` or `/raidloot roll 100`. Policies apply to new kills. Each corpse is one award including coin. Leader assignment uses the loot window dropdown and blocks bulk collection. Free for all is the default. Bots wait 10–20 seconds to claim leftovers. Rolls are independent from 1 through the selected maximum with a random tiebreak. Awards to temporary bots go to their own temporary inventory and wallet. They disappear with the bots. Disbanding releases unclaimed loot for normal collection.
- PartyRoster enforces permissions, GameplaySession.Parties connects chat and target actions, PartyWindows builds frames and drag targets, and LootLedger handles distribution. PartyChecks runs inside BotChecks and covers thresholds, invites, roles, full group swaps, disbanding and loot. No multiplayer transport or persistent party database is involved.

## Development

GameplaySession.Bots.cs owns the state and commands. GameplaySession.Tick calls TickBots after guard updates. CombatEngine.TestPlayerHit applies the actual hit. Actors stay outside Content.Npcs and the save roster. Keep that separation when adding party membership.

Scripts/Diagnostics/BotChecks.cs runs after the Greater Faydark population count with CAMP_CHECK_GFAY_ONLY=1. It adds a temporary practice mob and checks summoning, chat logging, a self buff, Smite, killing without player XP or loot, multiple summons and clearing. The headless check passed. It does not exercise long-term terrain navigation, UI appearance or group behavior.
