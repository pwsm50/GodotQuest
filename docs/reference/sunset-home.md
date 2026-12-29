# Sunset Home

The zone (`cshome`) where EverQuest's staff got their armor, weapons and tools. Its 28 people are back. 13 of them hand out 129 different items, 124 of which only game masters can use.

## Who gets in

| Where | Who |
| --- | --- |
| Private world | The player, who is the host |
| Server | Characters with the rank GM ([game masters](game-masters.md)), and accounts with the host's debug tools |

Guides and Senior Guides do not get in. The server checks the rank itself, for journeys, spells, `/gmzone cshome` and `/summon`. A GM whom the host dismisses while they are there is sent home at once.

On a server a GM goes there with `/gmzone cshome`, and later with the Belt of Translocation from the Quartermaster.

## Who hands out what

| Name | Goods |
| --- | --- |
| Al\`eik K\`vorr | Twisted plate of Despair, plate of Tranquility |
| Gailen Sterrelar | Fired plate of Honor, plate of the Mediator |
| Salorin Gladerunner | Etched armor of Leaves, Verdant chain |
| Ugloc Drinkbringa | Armor of the Wanderer, wraps of Humility, Black Lotus Leggings |
| Sulus Quintana | Exquisite Violet plate |
| Patchious | Armor of the Seas |
| Brendar the Merciless | Armor of Oasis, three shields, a mace, a two-handed sword, a bow |
| Quigas McMillan, Starzin the Sweet One | Armor of Desire, a stein, a broom, a shovel, a mandolin |
| Dorala Kerlian | Ten robes |
| Quartermaster | Tools: Belt of Translocation (to Sunset Home), Guide Pack, Stone of Gnoming, Wand of Memory, Ring of Escape, Collar of Contraction, Staff of Guidance and others, and the Celestial Sword |
| Llara the Mysterious | Cakes, a brew, a sandwich, sparklers |
| Gebrarar the Misplaced | Cloth Cap |

A set usually has a chest with 40 armor and 100 health, legs that make one run faster, arms that make creatures forget, gloves that resurrect and wrists that cancel magic. Banker Yalon keeps the bank. The others stand there to talk to, or in memory of a guide.

## Rules

- GM gear is free. The Cloth Cap has its usual price, because everybody can buy one elsewhere.
- It is No Drop, so it cannot be traded. `/gmgive` refuses it for anybody who is no GM.
- In the hands of somebody without the right it does nothing: it cannot be put on or clicked, and what is worn gives no armor, health or effect. A dismissed GM keeps it, and it works again with the rank.
- Class and race limits of the items hold. A warrior cannot wear the monk's wraps.
- Cakes, brew, sandwich and Cloth Cap are ordinary items that GMs may give to players.
- What a GM takes stands in `gmlog.txt` once their game has saved (not with the debug tools, whose holder can make anything anyway), and is no [report of cheating](anti-cheat.md). The same item with anybody else is one.

## Source

The TAKP database of 2026-11-18, the same as for [merchants](merchants.md). It is a later rebuild, so **no list from the time itself confirms the goods**. The people and which of them are merchants agree with [EQ Archives](https://eqarchives.com/zones/view/cshome), read on December 29, 2026, which lists no goods. Allakhazam and the Project 1999 wiki were not read.

Made up or changed for this game:

- Nothing costs anything, and the gear works for GMs only.
- Quigas and Starzin take turns at one place in the data. Here Starzin stands beside Quigas.
- 14 people are merchants in the data, but without any goods. They have no shop here.

## In the code

- `tools/build-sunset-home.cjs <dump.sql>` writes `Populations/cshome.json` and `StaffShops.json`. With `CAMPCHECK_EQ_ASSETS` it looks for the floor under everybody.
- `StaffShops` holds the goods. They are apart from `Merchants.json`, because `SaveAudit` takes everything there for something that any player may have bought. `ItemDef.IsStaffOnly` marks the gear.
- The server owns the way in: `GameServer.IsStaff`, asked by `WhyClosed`. Each game owns its character's gear: `CharacterState.IsStaff`, set by `GameplaySession.HeedStaff` from what the server says. A changed game could use GM gear that it has made itself, like any other forged item, and is reported for it.

## Checks

- `CAMP_CHECK_STAFF_ONLY=1` with `--self-test --zone cshome`: people, goods, prices, and gear with and without the right. It needs the converted zone.
- `CAMP_CHECK_ONLINE_ONLY=staff` with `--self-test --zone gfaydark`: who gets in, the log, no reports, being dismissed there.

Both ran with the zone's real ground but without its textures and with stand-in models. Not tried with two people at two computers.
