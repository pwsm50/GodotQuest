# The login server

One small server that knows everybody's account. Players log in there once, see the servers their account may see, and pick one. Each game server keeps its own characters, world and rules.

It is the game itself, started with `--login-server` (`--server-data <folder>` and `--port` as for a server). It listens on UDP 27950. On the first hosted machine it runs as a service of its own, so the game there can be restarted, updated, set back or reset without touching an account.

## What each side knows

| | Login server | Game server |
|---|---|---|
| Password | A salted hash | Never sees it |
| Characters, world | Knows nothing of them | Its own |
| Ban | `ban`: every server. Ends the logins, but whoever plays right now stays until a game server sends them away | `ban`, `suspend`, `mute`: that server only |
| Which servers there are, and who sees them | Yes | No |

## How a game gets in

1. The game knows the address and the certificate of the login server from `login.json`: beside an installed game, or in `eq-files/` in the project. Git leaves that folder out. It talks to nobody who cannot prove that certificate.
2. The login server checks the password and sends the list of servers for this account.
3. For the chosen server the game asks for a ticket. It is signed, names one account and one server, is good for two minutes and only once.
4. The game server checks the signature with the login's public key. It needs no connection to the login server, and play goes on while that one is off. Only new logins wait.

**Remember Me** keeps no password. The login gives that computer a key, which Windows encrypts for the player's own Windows account (`login-kept.json`, `KeptLogin.cs`). It ends with a new password, a ban, or 90 days without use.

A game server with a login key takes nothing but tickets. One without it keeps accounts of its own, as when somebody [hosts at home](../hosting.md), and is reached with **Another Server**. The private world on this computer needs no login and no internet. Both are [only in the project](packaging.md#what-only-the-project-has).

An account that a game server had before the login existed goes on with its characters: the login takes over the names and passwords from `import.json`, a copy of that server's `accounts.json`, and the first ticket for a name ties the two together.

## Commands

On the hosted machine: `tools/hosting/server.sh login "<command>"`.

| Command | What it does |
|---|---|
| `servers` | The list, and who sees the hidden ones |
| `servers add <id> <address> <fingerprint> <name>` | Offers a server or changes one. A new one is hidden at first. `loginkey` on the game server shows its fingerprint |
| `servers remove <id>` | Takes it off the list |
| `hidden <id> on`, `hidden <id> off` | Only chosen accounts see it and get in, or everybody |
| `allow <id> <account>`, `forget <id> <account>` | Chooses them |
| `accounts`, `password <account> <new>`, `ban <account> [reason]`, `unban <account>` | For all servers |
| `block <address>`, `unblock <address>` | Closes the login to an internet address |
| `key` | What a game server needs: type it there after `loginkey` |
| `moved <address>`, `moved off` | Sends games to the login's new place |
| `load`, `backup`, `stop` | As on a game server |

On a game server, `loginkey <key>` makes it believe the login, `loginkey off` ends that, and `loginkey` alone shows how it is.

A hidden server is on nobody's list and gets no tickets for the others. Somebody who knows its address and connects to it can still read its name and how many play there.

## On the hosted machine

- `eq-login.service`, user `eq-login`, files in `/srv/eq-login/data`. `server.sh deploy` installs it on the first machine (`main`) if it is not there yet and never changes it afterwards. `server.sh login-update` brings it to the build that the game runs, with some seconds in which nobody can log in.
- `server.sh login-fence` once: the machines may put the login's backups into the private storage and never read them, because the key that signs tickets is in them.
- If the machine is off, nobody can log in to any server that uses this login.
- For the control panel: `127.0.0.1:27951` has `/panel` and `/command` as the page of a game server does.

- `login.json` for the games holds `Address` (the port may be missing) and `Certificate`, the text of `server.crt`. `eq-server --headless -- --login-check` with `CAMP_CHECK_LOGIN_FILE=<that file>` says whether it answers.

## Backups and moving

The login makes a zip of everything it has each hour and keeps 72 in `data/backups`. `eq-login-backup.timer` copies the newest to `backups/login/` in the private storage, where it stays 30 days, and to `login/latest.zip`, which stays for good.

To move it: start a login server on the new machine with the files of the newest zip in its folder. Accounts, passwords, list and both keys are the same, so no game server and no game has to be changed. Then type `moved <new address>` at the old one while it still runs, and put the new address into `login.json` for the next setup file. If the old one is gone, only that new `login.json` helps.

## Protection

The same [gate and limits](server-attacks.md) as a game server, the same counting of wrong passwords (`PasswordGuard.cs`), and 50 new accounts a day. Its connections end after a minute.

Code: `LoginServer.cs`, `LoginStore.cs`, `LoginClient.cs`, `Ticket.cs`, `GameServer.Login.cs`, `ServerList.cs`. Check: `CAMP_CHECK_ONLINE_ONLY=login`.
