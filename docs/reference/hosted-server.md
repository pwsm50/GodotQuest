# The hosted server

A rented machine at Amazon (AWS) runs the server day and night, so nobody has to leave a computer on. Claude manages it from cloud sessions with `tools/hosting/server.sh`. For a server on your own computer, see [host a server](../hosting.md). The host has a window of its own for it, see [the control panel](control-panel.md).

## Managing it

`server.sh` needs the variables `GAME_AWS_KEY_ID` and `GAME_AWS_SECRET`, which the cloud environment of the project has. It finds the machine by its name tag, so no address or id is in the repository.

| Command | What it does |
| --- | --- |
| `server.sh deploy` | Builds the latest commit of this folder for Linux, installs it and starts it. Refuses while somebody plays, unless `--now` follows |
| `server.sh status` | Machine, emergency stops, credit left, build, memory, dropped packets, players and load |
| `server.sh say "who"` | Types any [server command](../hosting.md#commands) and prints the answer |
| `server.sh on "uptime"` | Runs a shell command on the machine |
| `server.sh backup` | Makes a backup and copies it to the private storage |
| `server.sh start`, `server.sh stop` | Turns the machine on or off. It starts the server by itself |

| `server.sh resize m7i-flex.large` | Moves the server to a machine of another size, which takes some minutes, and adjusts the budget. The address and the files stay |
| `server.sh login "accounts"` | Types a command at the [login server](login-server.md) |
| `server.sh login-update` | Brings the login to the build of the game. `deploy` leaves it alone |
| `server.sh servers` | All servers with state, address and cost, and the kept backups of removed ones |
| `server.sh create beta "Beta"`, `server.sh remove beta beta` | Makes or removes a server |

Players download the setup file from [an address of its own](setup-download.md).

`EQ_SERVER=beta` before a command picks another server than `main`, the first one.

**The first server is updated only when its host asks for it**, with the panel's button that also makes the players' setup file, because a game cannot join a server with another `Wire.Protocol`. `deploy`, `login-update`, `stop` and `resize` refuse on `main` without `EQ_RELEASE="the host asked for it"`. Changes go to `main` on GitHub as always and reach the players with the next release. To try one on a real server, make a trial one with `create` and remove it afterward.

A build that does not open its port within 90 seconds is replaced by the one before it.

## On the machine

- `eq-server.service` runs the exported game as the user `eq`, who has no other rights. It restarts after a crash. `systemctl stop eq-server` saves first.
- Commands go into the pipe `/run/eq-console`. The answers are in `journalctl -u eq-server`.
- Builds are in `/srv/eq/builds`, the server's files in `/srv/eq/data`, and the zones in `/srv/eq/data/world`.
- The zones come from EverQuest's files. They are only in the private storage and on the machine, never on GitHub. After a change to the converter, `server-files.cmd` has to gather them again.

## How much it can take

**Memory** is enough for about 30 zones or raid copies on 2 GB. At 40 there were pauses of up to half a second, and at 51 it was full. This was measured on December 30, 2026 in the cloud, with the real zones, one simulated player walking in each, and as much memory as a 2 GB machine leaves for the game.

**The processor** probably ends it sooner. On the machine itself, Greater Faydark with one or two players took 1.2 ms of the 33 ms of a round and 5% of the machine. So about 25 zones like that would fill the one processor that runs all zones. Most zones are smaller, but more than one at a time was never measured there.

**Processor credit:** a `t3.small` may use 20% of its two processors all the time, which is about four such zones. Above that it spends credit that it saves while little goes on, up to 576 minutes of one processor. By calculation ten such zones run about 15 hours from a full credit, and 15 zones about 8. Then the machine is slowed down to the 20%. Amazon shows it as `CPUCreditBalance`. Machines such as `m7i-flex.large` have no such credit.

A zone sleeps two minutes after the last player has left.

- A zone takes 20 to 40 MB, large outdoor zones most. Copies of one zone share its ground.
- All zones run on one processor. The other one looks for ways, in one thread for all zones.
- `routes.bin` beside each zone's files holds the ways of its patrols. Without them a zone needs up to some minutes of a processor after it wakes. After a change to the ground or to path finding, make them again with `CAMP_CHECK_ROUTES`, see [pathfinding](pathfinding.md#on-a-server), and put them into the private storage with the zones.

For more, change the type of the machine while it is off, which takes some minutes.

**When it needs a bigger machine:** the machine reports the metric `NeedsBigger` in the namespace `EverQuest`, 1 or 0. The alarm `eq-server-needs-bigger` passes a 1 on to the topic `eq-server-news`, and so do the emergency stops. Whoever has confirmed an email subscription there gets a mail.

## Several servers

**Settings belong to the host.** The name, expansions and everything else set in the panel live in the server's own files. Deployments, restarts and machine changes never touch them, and nobody changes them without being asked. Amazon's label for the machine follows the name within five minutes.

Each server has its own machine, address, characters, world and backups. The accounts are at the [login server](login-server.md) on the first machine. They only share the private storage and the budget.

- The function `eq-servers` at Amazon (`tools/hosting/fleet`) makes and removes them. The control panel may call this function and has no right to rent anything itself. After a change to it, run `fleet/setup.sh`.
- It allows three servers at most, and only small machines. Those limits are in the function and in its role.
- A new server starts with the build of the last `server.sh deploy` and is ready after some minutes. With the key of a kept backup it continues a removed one.
- Removing closes the game, makes a last backup, checks it, and only then deletes the machine and its address. The backup stays in `removed/` without an end date. If it fails, the server stays.
- The machine with the label `eq-login` has the [shared login](login-server.md) and cannot be removed. Whoever moves the login moves the label too.

| State of a server | A month |
| --- | --- |
| On, 2 GB | About $21. Closing only the game changes nothing |
| Machine off | About $6, for its disk and address |
| Removed | Nothing |

## Protection

| Threat | What stops it |
| --- | --- |
| Somebody logs in to the machine | There is no way in from the internet: SSH is off, and only the UDP ports of the game (27960) and of the shared login (27950) are open. Commands arrive through Amazon's own signed service |
| A break-in through the game | The game's user cannot reach the internet, the machine's keys or other files (`nftables.conf`, `eq-server.service`) |
| A flood of packets | One address may send 1,500 packets a second and start 120 connections a minute. The game has [limits of its own](server-attacks.md) |
| A flood that costs money | Only outgoing traffic costs anything. It is capped at 20 Mbit/s, and the machine turns itself off above 5 GB in an hour or 25 GB in a day |
| Costs that creep up | A budget turns all servers off, at $40 in a month for one server and at a third above the expected cost for more. Amazon's figures are some hours late, so the traffic limits come first |
| A stolen or misused key | It works in one region only, cannot rent large machines, buy anything or switch the account to the paid plan. It is still an administrator's key, so keep it secret |

A large flood can still make the server unreachable while it lasts. The limits decide what it costs, not whether it is felt.
