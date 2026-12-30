# Attacks on a server

What a stranger or a player with a changed game can do to a server over its one UDP port, and what stops them. The machine it runs on (firewall, traffic, costs) is a matter of the host.

## The gate

`Scripts/Net/Gate.cs` listens on the public port and passes packets on to ENet, which listens on 127.0.0.1 only. ENet has no limits of its own that would stop a stranger: before a login it takes in packets of up to 32 MB.

- **No answer to noise.** Whatever does not begin as the game does (a DTLS ClientHello) is ignored.
- **No invented senders.** Whoever begins gets a cookie of 44 bytes first, less than the 195 they sent, and nothing is remembered. Only somebody who really is at that address can send it back.
- **Limits per home.** A home is an IPv4 address or an IPv6 /64.

| Limit | Value |
|---|---|
| Connections without a login, from one home / from all strangers | 12 / 200 |
| New connections, one home | 40 at once, then 1 a second |
| New connections, everybody | 100 at once, then 20 a second. Homes that somebody has logged in from have the same again to themselves |
| Bytes before the login | 48 KB |
| Time to connect / to log in | 25 s / 20 s |
| Packets of one connection | 6,000 at once, then 1,000 a second |
| Bytes of one connection | 6 MB at once, then 384 KB a second |

Packets over a limit are dropped. The library sends what matters again. This computer itself (loopback) has no limit on connections, because the checks come from there; `CAMPCHECK_GATE_STRICT=1` turns it on.

There is no limit on players.

## Logins

`PasswordGuard.cs`, for game servers and the [login server](login-server.md) alike. Wrong tries are counted for one home and account (3 free, then a wait that doubles from 5 s to 5 minutes), for one home (10 free) and for one account from everywhere (after 10, one try in 30 s). The home where the account was last used is exempt from the last. A login only forgives the tries for that same account. Counts are forgotten after 15 minutes.

Passwords are hashed one at a time, in one queue for strangers and one for known homes, with 40 waiting at most. `ServerStore.WhyNotPassword` refuses the most common passwords and the account's own name.

## What one player may ask for

Beyond these the connection ends with "Your game asked too much of the server", and the player can log in again.

| Limit | At once | Then per second |
|---|---|---|
| Messages | 6,000 | 500 |
| Processor time of the main thread | 4 s | 0.4 s |
| Bytes sent to anybody because of them | 8 MB | 128 KB |
| Letters of saves | 8 million | 256,000 |
| Mistakes that they cause in the server | 20 | 20 a minute |

- Questions with long answers (`/who`, stalls, looks, reports) go unanswered beyond 20 at once and 2 a second.
- A save has at most 1 million letters, and packed things 512 KB. The longest in the checks had 5 KB.
- Saves waiting for the [cheat check](anti-cheat.md): only the newest per character.
- Zones: 20 sleeping ones at once, then one in 5 s for each account. Private places: 10, then one a minute. More than 8 empty zones do not wait their 5 minutes before they sleep.
- 8 open petitions and reports for an account. Lines in the log: 100 per connection, then one a second.
- With less than 1 GB free on the disk there are no new accounts or characters.
- An unexpected error in one message no longer costs the others the rest of that round.

## For the host

`load` shows how many are at the gate, what it turned away, the busiest player, and how much of each limit was left for whoever came closest. `block <address>` closes the server to a home.

## Measured

In the cloud with stand-in zones, December 30, 2026:

| | Busiest player |
|---|---|
| Full online check | 43 packets and 15 KB in a second, 95% or more left of every limit |
| 23 test players in a raid | 42 packets and 13 KB, 96% left |
| 300 players walking | 24 packets and 13 KB, nobody turned away |
| Five games from one address, 60 ms and 2% loss | 28 packets and 12 KB each, 88% left (at the login) |

A game that lost its connection tries again every 3 to 15 s, so a home of four starts far fewer than 60 connections a minute.

## Checks

`CAMP_CHECK_ATTACKS=1` with `--self-test`, or parts separated by commas. It starts a server of its own on this computer and attacks only that. Run the parts one by one, `fuzz` always alone.

| Part | Attack | Before | Now |
|---|---|---|---|
| `garbage` | 13.5 MB of noise | no answer | no answer |
| `reflection` | 900 beginnings with false senders, 175 KB | 3 KB back | 40 KB back |
| `hellos` | the same as a flood of 30,000 | not measured | an honest login takes 1.7 s |
| `vanish` | 300 connections that are left hanging | an honest login works | the same |
| `big` | four strangers with 30 MB each | nobody could log in | 5 MB, logins go on |
| `guess` | 24 wrong passwords, with own logins in between | 24 looked at | 4 looked at |
| `fuzz` | 190 kinds of messages with noise | not finished | no error |
| `poison` | effects and items with parts missing | errors that cut the round short | no error |
| `flood` | `/who` as fast as possible | 3.7 MB of answers | 3 KB |
| `saves` | tiny packed saves that unpack to 15 MB | the server grew by 2 GB | refused; 300 of 1 MB cost 106 MB |

The login server has the same gate and guard. `CAMP_CHECK_ONLINE_ONLY=login` guesses passwords there, sends it noise in every kind of message, and tries forged, changed, used and foreign tickets.

## What remains

- The login server and the game share one machine for now, so what brings down the machine closes both.
- A flood that fills the internet line itself never reaches the server. Only the provider or hosting company can stop that.
- 50 new accounts a day is for the whole server, so strangers with nine addresses can use them up. A server password (`serverpassword`) prevents it.
- Many homes together can make an account wait 30 s for a try from a new place.
- A player with an account can still make the server send about 128 KB a second.
- Not tried: IPv6 (the cloud has none), Windows as the server, a flood from more than one computer.
