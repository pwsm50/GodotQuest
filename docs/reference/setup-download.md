# The download address for players

Players get the setup file from one address that never changes. It stands in #new-versions on the private CampCheck Discord server. The address is a secret: whoever has it can download. Never write it into this repository.

## What happens

1. The release button of the [control panel](control-panel.md) uploads `setups/CampCheck-Setup-<version>.exe` to the private storage, and `setups/latest.json` after it.
2. The address opens a page with the newest version, what is new, and a button.
3. The button counts the download and leads to a link of Amazon's that is good for one minute. Every press makes a new one, so nobody renews anything.
4. When a new `latest.json` arrives, all setup files except the last two are removed. Overwritten and removed files stay in the storage for 7 more days.

`latest.json` has `setup` (file name), `version` (such as `beta-v1.0.0`), `made` (time in UTC), `news` (lines with "- " under headings) and `needed` (true when older versions can't join). Its other fields are not used here.

## Version numbers and the post

Set by Paul on December 30, 2026:

- The first release on Discord is `beta-v1.0.0`, and the numbers go on from there. The full release drops `beta-` and starts over at `v1.0.0`. So `v1.0.0` is newer than every `beta-` version, whatever their numbers say.
- The release button puts the finished post on the clipboard, and Paul posts it in #new-versions. Every post has exactly this layout. Only the version and the changes differ:

```
# CampCheck beta-v1.0.0
Quit the game, then download and run the new setup file. It installs over the old one. Your characters and settings stay.
**Download:** <the address>
## What's new
- One line for each change
```

The `<` and `>` around the address belong there: they stop Discord's preview.

## Limits

- 25 downloads a day for everybody together (UTC days). That is about 2 GB a day, because downloads count toward the same 100 free GB a month as the server's traffic. The number is `limit` in `setup.sh`.
- Within its minute, one link can be used more than once. That is not counted.
- The page itself costs almost nothing, but our Amazon account runs only 10 functions at once. A flood of visits could hold up `eq-servers`, which makes and removes servers. `setup.sh off` closes the address.

## Managing it

`tools/hosting/download/setup.sh` needs the same two variables as `server.sh`.

| Command | What it does |
| --- | --- |
| `setup.sh` | Installs a change of `eq_download.py`. The address stays |
| `setup.sh address` | Prints the address |
| `setup.sh new-address` | Makes the old address useless. The new one then has to go into #new-versions |
| `setup.sh off`, `setup.sh on` | Closes and opens the address |

The function `eq-download` can read `setups/`, write its counter in `downloads/`, and remove setup files. It reaches nothing else in the storage.
