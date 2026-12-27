# Ak'Anon · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a clockwork receptionist](#i00430) · [Artisan Vidi Cogsworthy](#i00375) · [Baxok Curhunter](#i00376) · [Cleaner X](#i00377) · [clockwork scrubber](#i00431) · [Clockwork VIIX](#i00378) · [Clockwork XIIC](#i00379) · [Clockwork XVIIC](#i00380) · [Clockwork XXVIC](#i00381) · [Clockwork XXVIIC](#i00382) · [Derthix Gibblix](#i00383) · [Drekon Vebnebber](#i00384) · [Drigaz Grumblegrowl](#i00385) · [Duster V](#i00386) · [Eonis Mournunder](#i00387) · [Evah Xokez](#i00388) · [Exterminator VIII](#i00389) · [Flapti Bizttrin](#i00390) · [Garret Zethkog](#i00391) · [Gilipus](#i00392) · [Glerbella Gibblix](#i00393) · [Guide II](#i00394) · [Guide III](#i00395) · [Guide V](#i00396) · [Iony Gredlong](#i00397) · [Jarah Reskan](#i00398) · [Juline Urncaller](#i00399) · [Kaxon Frennor](#i00400) · [Kimble Nogflop](#i00401) · [Kozyn Gigglephizz](#i00402) · [Larkon Theardor](#i00403) · [Lewis Reldnok](#i00404) · [Lyra Lyrestringer](#i00405) · [Manik Compolten](#i00406) · [Mimtia Zethkog](#i00407) · [Morlan Tanlonikan](#i00408) · [Narron Jenork](#i00409) · [Naygog Mitope](#i00410) · [player](#i00432) · [Rebbie Romblerum](#i00411) · [Reuben Reldnok](#i00412) · [Rilgor Plegnog](#i00413) · [Rylin Coil](#i00414) · [Sanfyrd Featherhead](#i00415) · [Scrubber IV](#i00416) · [Silox Azrix](#i00417) · [Soulbinder Toglonoit](#i00418) · [Tergon Brenclog](#i00419) · [Tesil Gludien](#i00420) · [Tobon Starpyre](#i00421) · [Vaenor Husga](#i00422) · [Velena Corgtec](#i00423) · [Welno Tanlonikan](#i00424) · [Windlebeck Tobokog](#i00425) · [Wuggan Azusphere](#i00426) · [Xalirilan Zarinokosalio](#i00427) · [Zapho the Ancient](#i00428) · [Zenrel Ottonoggin](#i00429)

## I00430

**a clockwork receptionist** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/a_clockwork_receptionist.lua)

NPC candidates 55087

**Inputs** · king akanon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("king akanon") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/a_clockwork_receptionist.lua#L5) Brell, King, Horatio, Anon, Palace, constructed, underground, highness, ak'anon, knowing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00375

**Artisan Vidi Cogsworthy** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Artisan_Vidi_Cogsworthy.lua)

**Inputs** · hail / concentration / armor / interested / symbols / work

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Artisan_Vidi_Cogsworthy.lua#L11) \[concentration\] · Artisan, Vidi, Cogsworthy, Wha, You're, concentration, breaking, says · standing, question |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("concentration") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Artisan_Vidi_Cogsworthy.lua#L13) \[armor\] · Artisan, Vidi, Cogsworthy, Sub, Blast, You've, concentration, calculations, concentrate, discovered, suboptimal |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("armor") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Artisan_Vidi_Cogsworthy.lua#L15) \[interested / symbols\] · Artisan, Vidi, Cogsworthy, Anon's, Assuming, calculations, interrupted, significant, efficiency, interested · standing, question |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("interested") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Artisan_Vidi_Cogsworthy.lua#L17) Artisan, Vidi, Cogsworthy, Estate, Unrest, Crushbone, While, Hopefully, calculations, gathering, parchment, preserved, darkbone |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("symbols") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Artisan_Vidi_Cogsworthy.lua#L19) \[work\] · Artisan, Vidi, Cogsworthy, conjunction, interested, improved, patterns, improve |
| event\_say · 9>20 | player.BaseRace == NPC.BaseRace → e.message:findi("work") | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Artisan_Vidi_Cogsworthy.lua#L21) Artisan, Vidi, Cogsworthy, Inspiration, exploration, impressions, impression, different, gathering · request, directions |
| event\_say · 24 | otherwise | [L25 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Artisan_Vidi_Cogsworthy.lua#L25) Artisan, Vidi, Cogsworthy, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
| event\_task\_accepted · 84 | e.task\_id == 5784 or e.task\_id == 5785 or e.task\_id == 5786 | SummonItem Blessed Impression Book #34997 |
| event\_task\_accepted · 86 | e.task\_id == 5787 or e.task\_id == 5788 or e.task\_id == 5789 | SummonItem Revered Impression Book #34998 |
| event\_task\_accepted · 88 | e.task\_id == 5790 | SummonItem Sacred Impression Book #34999 |
| event\_task\_accepted · 90 | e.task\_id == 5791 | SummonItem Eminent Impression Book #35000 |
| event\_task\_accepted · 93 | e.task\_id == 5792 | SummonItem Exalted Impression Book #35017 |
| event\_task\_accepted · 95 | e.task\_id == 5793 | SummonItem Sublime Impression Book #35018 |
| event\_task\_accepted · 97 | e.task\_id == 6955 | SummonItem ? #88388 |
| event\_task\_accepted · 99 | e.task\_id == 7070 | SummonItem Illustrious Impression Book #17835 |
| event\_task\_accepted · 101 | e.task\_id == 7071 | SummonItem ? #54449 |
| event\_task\_accepted · 103 | e.task\_id == 7078 | SummonItem ? #55727 |
| event\_trade · 111>113 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5784,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Gnomish Culture #38453 |
| event\_trade · 111>116 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5787,4) and Revered Impression Book #34998 | QuestReward Revered Book of Gnomish Culture #38454 |
| event\_trade · 111>119 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Gnomish Culture #38455 |
| event\_trade · 111>122 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Gnomish Culture #38456 |
| event\_trade · 111>126 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Gnomish Culture #35757 |
| event\_trade · 111>129 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Gnomish Culture #35758 |
| event\_trade · 111>132 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49968 |
| event\_trade · 111>135 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123420 |
| event\_trade · 111>138 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112554 |
| event\_trade · 111>141 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134603 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00376

**Baxok Curhunter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Baxok_Curhunter.lua)

NPC candidates 55136

**Inputs** · hail / new recruit / an outsider / serve the crown

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18770) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Baxok_Curhunter.lua#L11) Baxok, Curhunter, Gemchopper, Hall, inventory, somewhere, startled, training, warriors · greeting |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Baxok_Curhunter.lua#L17) \[new recruit / an outsider\] · Anon, Gemchopper, technology, becoming, outsider, warriors, ak'anon · directions, greeting, question · variable |
| event\_say · 18 | e.message:findi("new recruit") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Baxok_Curhunter.lua#L19) \[serve the Crown\] · Maybe, Watchman, Until, Crown, acquaintance, appeared, someday, streak, yellow · question · variable |
| event\_say · 20 | e.message:findi("an outsider") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Baxok_Curhunter.lua#L21) guessed, part |
| event\_say · 22>23 | e.message:findi("serve the crown") → player.Level \< 25 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Baxok_Curhunter.lua#L24) Leave, inexperienced, business, someone, worldly · standing |
| event\_say · 22>25 | e.message:findi("serve the crown") → otherwise | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Baxok_Curhunter.lua#L26) Lesser, Faydarks, Destroy, clockworks, clockwork, fabulous, careful, little · request, hunt, directions, warning |
| event\_trade · 33 | Recruitment Summons #18770 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Baxok_Curhunter.lua#L34) Baxok, Gemchopper, Hall, King, Anon, guildmaster, expected, ak'anon, majesty, warrior · greeting • SummonItem Torn and Ripped Tunic\* #13520 • Faction Gem Choppers #255 100 • Faction Merchants of Ak\`Anon #288 25 • Faction King Ak\`Anon #333 25 • Faction Dark Reflection #238 -25 • Faction Clan Grikbar #1604 -5 • AddEXP 100 |
| event\_trade · 43 | Blackbox XIVD #13344 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Baxok_Curhunter.lua#L44) Serve, Anon, appreciation, clockwork, destroyed, ak'anon, believe · gratitude • SummonItem pool Round Shield #9002 \| Cloth Cap #1001 \| Cloth Veil #1002 \| Cloth Choker #1003 \| Cloth Shirt #1004 \| Cloth Shawl #1005 \| Cloth Cape #1006 \| Cloth Cord #1007 \| Cloth Sleeves #1008 \| Cloth Wristband #1009 \| Cloth Gloves #1010 \| Cloth Gloves #1010 \| Cloth Pants #1011 \| Small Leather Wristbands #2021 • Faction Gem Choppers #255 10 • Faction Merchants of Ak\`Anon #288 10 • Faction King Ak\`Anon #333 10 • Faction Dark Reflection #238 -10 • Faction Clan Grikbar #1604 -10 • AddEXP 1000 • GiveCash 0, 4, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00377

**Cleaner X** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Cleaner_X.lua)

NPC candidates 55161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 4 | e.wp == 30 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Cleaner_X.lua#L5) Click, Dust |
| event\_waypoint\_arrive · 6 | e.wp == 42 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Cleaner_X.lua#L7) Click, Dust |

## I00431

**clockwork scrubber** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/clockwork_scrubber.lua)

NPC candidates 55035, 55001, 55010

**Inputs** · 628

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 14 | e.message:findi("628") and miner628 == 1 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/clockwork_scrubber.lua#L15) 628, click, wizz |
| event\_trade · 21 | miner628 == 1 and Scrubber Key #12164 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/clockwork_scrubber.lua#L22) 628, click, wizz • Faction Clockwork Gnome (Race) #695 -10 • AddEXP 500 • SummonItem pool Gnome Take #12162 \| Gnome Take #12167 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00378

**Clockwork VIIX** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_VIIX.lua)

NPC candidates 55017

**Inputs** · are you mizzle / i am ready to collect / spoon / one key / lost scroll / book of charm and sacrifice

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("are you mizzle") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_VIIX.lua#L7) Mizzle, clarity, given, true · greeting, question |
| event\_say · 8 | e.message:findi("i am ready to collect") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_VIIX.lua#L9) Charm, Sacrifice, reward, scroll, spoon, book, lost · request, directions, gratitude |
| event\_say · 10 | e.message:findi("spoon") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_VIIX.lua#L11) Its, crafting, magical, finish, ritual, giant |
| event\_say · 12 | e.message:findi("one key") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_VIIX.lua#L13) travelling, companion, traveling, crevices, dropped |
| event\_say · 14 | e.message:findi("lost scroll") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_VIIX.lua#L15) Elves, Outpost, Firiona, incantation, protector, contains, magical, during |
| event\_say · 16 | e.message:findi("book of charm and sacrifice") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_VIIX.lua#L17) supplies, getting, haven't, reading, break |
| event\_trade · 23 | Jeb's Seal #10604 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_VIIX.lua#L24) components, required, ready · question • SummonItem Jeb's Seal #10604 • SummonItem Enchanters Sack #17861 |
| event\_trade · 28 | Sack For Mizzle #10636 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_VIIX.lua#L29) excellent, required, master, third, done · request, directions • Faction Truespirit #404 30 • AddEXP 100000 • SummonItem 2nd Piece of Staff #10611 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00379

**Clockwork XIIC** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XIIC.lua)

NPC candidates 55051, 55196

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Shiny Card #13844 |  |
| event\_trade · 7>8 | Shiny Card #13844 → fac \<= 5 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XIIC.lua#L9) Tick, Pop, Access, granted • SummonItem Blackbox XIIC #13212 • Faction King Ak\`Anon #333 1 • Faction Eldritch Collective #245 1 • Faction Gem Choppers #255 1 • Faction Dark Reflection #238 -1 • Faction Meldrath #287 -1 • AddEXP 100 |
| event\_trade · 7>18 | Shiny Card #13844 → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XIIC.lua#L19) Tick, Further, information, authorized, required, receive, service • SummonItem Shiny Card #13844 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00380

**Clockwork XVIIC** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XVIIC.lua)

NPC candidates 55165, 55170, 55003, 55222

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Shiny Card #13844 |  |
| event\_trade · 7>8 | Shiny Card #13844 → fac \<= 5 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XVIIC.lua#L9) Tick, Pop, Access, granted • SummonItem Blackbox XVIIC #13213 • Faction King Ak\`Anon #333 1 • Faction Eldritch Collective #245 1 • Faction Gem Choppers #255 1 • Faction Dark Reflection #238 -1 • Faction Meldrath #287 -1 • AddEXP 100 |
| event\_trade · 7>18 | Shiny Card #13844 → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XVIIC.lua#L19) Tick, Further, information, authorized, required, receive, service • SummonItem Shiny Card #13844 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00381

**Clockwork XXVIC** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XXVIC.lua)

NPC candidates 55201, 55061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Shiny Card #13844 |  |
| event\_trade · 7>8 | Shiny Card #13844 → fac \<= 5 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XXVIC.lua#L9) Tick, Pop, Access, granted • SummonItem Blackbox XXVIC #13211 • Faction King Ak\`Anon #333 1 • Faction Eldritch Collective #245 1 • Faction Gem Choppers #255 1 • Faction Dark Reflection #238 -1 • Faction Meldrath #287 -1 • AddEXP 100 |
| event\_trade · 7>18 | Shiny Card #13844 → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XXVIC.lua#L19) Tick, Further, information, authorized, required, receive, service • SummonItem Shiny Card #13844 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00382

**Clockwork XXVIIC** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XXVIIC.lua)

NPC candidates 55185, 55037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Shiny Card #13844 |  |
| event\_trade · 7>8 | Shiny Card #13844 → fac \<= 5 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XXVIIC.lua#L9) Tick, Pop, Access, granted • SummonItem Blackbox XXVIIC #13214 • Faction King Ak\`Anon #333 1 • Faction Eldritch Collective #245 1 • Faction Gem Choppers #255 1 • Faction Dark Reflection #238 -1 • Faction Meldrath #287 -1 • AddEXP 100 |
| event\_trade · 7>18 | Shiny Card #13844 → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Clockwork_XXVIIC.lua#L19) Tick, Further, information, authorized, required, receive, service • SummonItem Shiny Card #13844 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00383

**Derthix Gibblix** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Derthix_Gibblix.lua)

NPC candidates 55020

**Inputs** · hail / serve as a cleric / next task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Derthix_Gibblix.lua#L8) \[serve as a cleric\] · Bertoxxulous, Plague, Bringer, Dark, Reflection, deterioration, destruction, importance, recognize, creation · greeting, conflict · variable |
| event\_say · 9 | e.message:findi("serve as a cleric") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Derthix_Gibblix.lua#L10) \[next task\] · Bertoxxulous, Dark, Reflection, Plague, Bringer, Glerbella, Gibblix, construction, maintained, protecting, protectors, destroyed · request • SummonItem Parchment to Glerbella #10989 |
| event\_say · 12 | e.message:findi("next task") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Derthix_Gibblix.lua#L13) Bertoxxulous, Akanon, Eldrich, Collective, Deep, Muses, Mines, Malfunction, Dark, Reflection, Steamfont, Mountains, Cleric, Vyntok · request, hunt, directions |
| event\_trade · 19 | Vyntok's Mace #10993 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Derthix_Gibblix.lua#L20) Vyntok, Bertoxxulous, merciful, returned, suppose, thought, almost · gratitude • SummonItem Plague Raiser Mace #11080 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00384

**Drekon Vebnebber** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Drekon_Vebnebber.lua)

NPC candidates 55116

**Inputs** · hail / red

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Drekon_Vebnebber.lua#L7) Gemchopper, Thrilling, merchant-slash-file, acquaintance, paperwork, in-house, handle · greeting, question · variable |
| event\_say · 9 | e.message:findi("red") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Drekon_Vebnebber.lua#L10) Red, 5, Manik, Compolten, clockwork, scrapyard, blackbox, together, careful · hunt, warning |
| gemchopper\_faction · - | — | Faction Gem Choppers #255 5 |
| gemchopper\_faction · - | — | Faction Merchants of Ak\`Anon #288 1 |
| gemchopper\_faction · - | — | Faction King Ak\`Anon #333 1 |
| gemchopper\_faction · - | — | Faction Dark Reflection #238 -1 |
| gemchopper\_faction · - | — | Faction Clan Grikbar #1604 -1 |
| gemchopper\_faction · - | — | AddEXP 2000 |
| event\_trade · 26 | Daily Log #18837 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Drekon_Vebnebber.lua#L27) \[Red 5\] · Something, Red, 5, indicates, scrapyard, business, happened, believe · gratitude • gemchopper\_faction gemchopper\_faction e |
| event\_trade · 29 | Daily Log #18838 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Drekon_Vebnebber.lua#L30) Anon, Sanfyrd, Montop, scrapyard, anywhere, obsolete, operator, ak'anon · hunt, directions • gemchopper\_faction gemchopper\_faction e • unique\_spawn Duster\_X · 55334, 0, 0, 1916, -372, -124, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00385

**Drigaz Grumblegrowl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Drigaz_Grumblegrowl.lua)

NPC candidates 55157

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Drigaz_Grumblegrowl.lua#L6) Grrreetings, Grraw, appearance, gnomish, roasted, spirits, meaner · question · variable |
| event\_trade · 12 | Sealed Parchment #1779 + Odd Cold Iron Necklace #14585 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Drigaz_Grumblegrowl.lua#L13) Deep, Muses, Brell, Serilis, Rolfron, Zek, Abandonment, Despair, Hopelessness, Recover, Temple, translation, represents, sorrowful · request, conflict • SummonItem Hieroglyph Translations #1780 • Faction Deepmuses #240 5 • Faction Merchants of Ak\`Anon #288 1 • Faction Gem Choppers #255 1 • Faction Dark Reflection #238 -1 • AddEXP 1500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00386

**Duster V** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Duster_V.lua)

NPC candidates 55163

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 4 | e.wp == 30 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Duster_V.lua#L5) Click, Dust |
| event\_waypoint\_arrive · 6 | e.wp == 42 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Duster_V.lua#L7) Click, Dust |

## I00387

**Eonis Mournunder** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Eonis_Mournunder.lua)

NPC candidates 55126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18771) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Eonis_Mournunder.lua#L11) Eonis, Mournunder, Dark, Reflection, Read, diminutive, inventory, powerful, training, destiny |
| event\_trade · 20 | Stained Letter #18771 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Eonis_Mournunder.lua#L21) Hmmm, carries, turning, price, train, dark · trade • SummonItem Dark Gold Felt Robe\* #13524 • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00388

**Evah Xokez** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Evah_Xokez.lua)

NPC candidates 55124

**Inputs** · hail / these tunnels pleasing / willing to learn / components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18769) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Evah_Xokez.lua#L11) Evah, Xokex, Xokez, Dark, Reflection, Read, diminutive, inventory, powerful, training, address |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Evah_Xokez.lua#L17) \[these tunnels pleasing\] · mechanisms, strongest, corrodes, decaying, pleasing · hunt, directions, question · variable |
| event\_say · 18 | e.message:findi("these tunnels pleasing") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Evah_Xokez.lua#L19) \[willing to learn\] · Dark, Reflection, Norrath, perceptions, afflicting, benefactor, creature's, coursing |
| event\_say · 20 | e.message:findi("willing to learn") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Evah_Xokez.lua#L21) Steamfont, Mountains, fulfillment, containing, infectious, completed, creatures · request • SummonItem Vial of Infectious Disease #10262 |
| event\_say · 23 | e.message:findi("components") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Evah_Xokez.lua#L24) Instead, counterproductive, components, container, carriers, combined · request |
| event\_trade · 30 | Stained Note #18769 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Evah_Xokez.lua#L31) Join, Bertoxxulous, Abbey, Wear, fulfilling, identity, conceal, shadows, train • SummonItem Tin Patched Tunic\* #13518 • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • AddEXP 100 |
| event\_trade · 39 | Empty Infectious Vial #10263 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Evah_Xokez.lua#L40) \[components\] · components, awakening, container, airtight, another · request • SummonItem Airtight Metal Box #17357 • Faction Dark Reflection #238 3 • Faction Eldritch Collective #245 -3 • Faction Gem Choppers #255 -3 • Faction Deepmuses #240 -3 • AddEXP 150 |
| event\_trade · 48 | Container of Infectious Reagents #10266 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Evah_Xokez.lua#L49) Ahhh, Thse, Plague, Bringer, Symbol, Initiation, excellent, creating, disease, helping, rodents · request, gratitude • SummonItem Initiate Symbol of Bertoxxulous #1390 • AddEXP 200 • Faction Eldritch Collective #245 -3 • Faction Gem Choppers #255 -3 • Faction Deepmuses #240 -3 • Faction Dark Reflection #238 3 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00389

**Exterminator VIII** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Exterminator_VIII.lua)

NPC candidates 55175, 55016

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Exterminator_VIII.lua#L7) Akanon, Mission, Terminate, Vermin, eradicated, clockwork, defective, initiated, cleaners · request, gratitude, greeting |
| event\_trade · 13 | Clockwork Rat Leg Section #10967 + Clockwork Rat Leg Section #10967 + Clockwork Rat Leg Section #10967 + Clockwork Rat Leg Section #10967 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Exterminator_VIII.lua#L14) Four, Clockwork, Rat, Leg, Sections, Reward, Coins, Mission, Terminate, Vermin, processing, initiated, recieved, second · gratitude • Faction King Ak\`Anon #333 10 • Faction Eldritch Collective #245 10 • Faction Gem Choppers #255 10 • Faction Dark Reflection #238 -10 • Faction Meldrath #287 -10 • AddEXP 5 • GiveCash 1, 1, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00390

**Flapti Bizttrin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua)

NPC candidates 55156

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Flapti_Bizttrin.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00391

**Garret Zethkog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Garret_Zethkog.lua)

NPC candidates 55145

**Inputs** · hail / heard the calling / defend ourselves / next task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18434) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Garret_Zethkog.lua#L13) Garret, Zethkog, Dark, Reflection, Read, diminutive, inventory, powerful, training, destiny |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Garret_Zethkog.lua#L19) \[heard the calling\] · Garret, Zethkog, Shadowknight, Dark, Reflection, Long, Qeynos, Bloodsabres, Plague, Lord, Bertoxxulous, Anon, Knight, catacombs · directions, greeting · variable |
| event\_say · 20 | e.message:findi("heard the calling") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Garret_Zethkog.lua#L21) \[defend ourselves\] · Bertoxxulous, Dark, Reflection, Shadowknights, Plague, Bringer, Lord, unquestioningly, importance, understand, champions, destroyed |
| event\_say · 22 | e.message:findi("defend ourselves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Garret_Zethkog.lua#L23) \[next task\] · Every, Knight, Dark, Reflection, Mimtia, Zethkog, shadowknight, acquiring, outfitted, parchment, instruct · request • SummonItem Parchment to Mimtia #10987 |
| event\_say · 25 | e.message:findi("next task") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Garret_Zethkog.lua#L26) Norrath, Dark, Reflection, Even, Anon, Eldrich, Collective, Deep, Muses, Paladin, Donlix, Bonkle, Steamfont, Mountains · request, directions |
| event\_trade · 32 | Donlix's Short Sword #10991 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Garret_Zethkog.lua#L33) Donlix's, Use, corruption, belongs, sword, done, seep · request • SummonItem Plague Knight Short Sword #11078 |
| event\_trade · 36 | Gnome Shadowknight Note #18434 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Garret_Zethkog.lua#L37) Dark, Reflection, Bertoxxulous, Plague, Lord, Beware, Brell, Serilis, Anon, followers, ak'anon, members, welcome, desire · request, warning, greeting · variable • SummonItem Tin Patched Tunic\* #13518 • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00392

**Gilipus** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Gilipus.lua)

NPC candidates 55159

**Inputs** · hail / predicament / assistance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Gilipus.lua#L5) somewhere, wrench |
| event\_say · 6 | e.message:findi("predicament") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Gilipus.lua#L7) \[assistance\] · While, overwhelmed, assistance, continent, complete, mainland · request, directions |
| event\_say · 8 | e.message:findi("assistance") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Gilipus.lua#L9) Branches, Sylvan, Oak, believe, efforts, someone, really, return · request, directions, gratitude |
| event\_trade · 15 | ? #55557 + ? #55561 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Gilipus.lua#L16) glasses, moment, read · question • [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Gilipus.lua#L17) Seems, Gilipus, Think, embarrassing, mechanical, defective, hurriedly, couldn't · directions, standing, question • QuestReward ? #55562 · XP 70000 · coin 0c 0s 0g 0p |
| event\_trade · 19 | ? #55555 + ? #55562 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Gilipus.lua#L20) Gilipus, alcohol, believe, rubbing, begins, better · request, gratitude, question • QuestReward ? #55563 · XP 80000 · coin 0c 0s 0g 0p |
| event\_trade · 22 | Rubbing Alcohol #12418 + ? #55563 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Gilipus.lua#L23) Gilipus, chemicals, different, notebook, together, alcohol · request, greeting, question • QuestReward ? #55564 · XP 90000 · coin 0c 0s 0g 0p • SummonItem ? #55556 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00393

**Glerbella Gibblix** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Glerbella_Gibblix.lua)

NPC candidates 55022

**Inputs** · plague raiser helm / plague raiser gauntlet / plague raiser bracer / plague raiser boot / plague raiser vambrace / plague raiser greave / plague raiser breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("plague raiser helm") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Glerbella_Gibblix.lua#L8) Plague, Raiser, Helm, Water, Flask, Crude, Mold, Bronze, Ruined, Coyote, Pelt, Yellow, Recluse, Eyes • SummonItem Crude Helm Mold #19631 |
| event\_say · 11 | e.message:findi("plague raiser gauntlet") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Glerbella_Gibblix.lua#L12) Plague, Raiser, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Bronze, Ruined, Coyote, Pelt, Clockwork, Spider • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 15 | e.message:findi("plague raiser bracer") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Glerbella_Gibblix.lua#L16) Plague, Raiser, Mail, Bracer, Water, Flask, Crude, Mold, Bronze, Ruined, Coyote, Pelt, Clockwork, Spider • SummonItem Crude Bracer Mold #19632 |
| event\_say · 19 | e.message:findi("plague raiser boot") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Glerbella_Gibblix.lua#L20) Plague, Raiser, Mail, Boots, Water, Flask, Boot, Mold, Crude, Bronze, Ruined, Coyote, Pelts, Clockwork • SummonItem Crude Boot Mold #19634 |
| event\_say · 23 | e.message:findi("plague raiser vambrace") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Glerbella_Gibblix.lua#L24) Plague, Raiser, Vambraces, Water, Flask, Crude, Vambrace, Mold, Bronze, Low, Quality, Coyote, Pelt, Clockwork • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 27 | e.message:findi("plague raiser greave") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Glerbella_Gibblix.lua#L28) Plague, Raiser, Greaves, Water, Flask, Crude, Mold, Bronze, Low, Quality, Coyote, Pelts, Clockwork, Spider • SummonItem Crude Greaves Mold #19636 |
| event\_say · 31 | e.message:findi("plague raiser breastplate") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Glerbella_Gibblix.lua#L32) Plague, Raiser, Breastplate, Water, Flask, Crude, Mold, Bronze, Coyote, Pelt, Clockwork, Spider, Thorax, Plate • SummonItem Crude Breastplate Mold #19637 |
| event\_trade · 40 | Parchment to Glerbella #10989 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Glerbella_Gibblix.lua#L41) \[plague raiser helm / plague raiser bracer / plague raiser gauntlets / plague raiser boots / plague raiser vambraces / plague raiser greaves / plague raiser breastplate\] · Derthix, Plague, Raiser, Armor, breastplate, assembling, components, according, assembled · greeting · variable • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00394

**Guide II** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Guide_II.lua)

NPC candidates 55181, 55033

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Guide_II.lua#L5) Anon, Bzzz, Click, destinations, destination, automaton, important, ak'anon · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00395

**Guide III** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Guide_III.lua)

NPC candidates 55032, 55180

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Guide_III.lua#L5) Anon, Bzzz, Click, destinations, destination, automaton, important, ak'anon · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00396

**Guide V** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Guide_V.lua)

NPC candidates 55178, 55030

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Guide_V.lua#L5) Anon, Bzzz, Click, destinations, destination, automaton, important, ak'anon · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00397

**Iony Gredlong** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Iony_Gredlong.lua)

NPC candidates 55139

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18775) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Iony_Gredlong.lua#L13) Iony, Gredlong's, Abbey, Deep, Musing, Gredlong, Guild, Master, Clerics, Muses, Read, throughout, inventory, training · greeting · variable |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Iony_Gredlong.lua#L19) Iony, Gredlong, Priestess, Underfoot, Deep, Musing, coordinate, training, clerics, meet, nice · variable |
| event\_trade · 25 | Tattered Note #18775 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Iony_Gredlong.lua#L26) Abbey, Deep, Musing, perfection, abilities, welcome, pride, raise · request, greeting • SummonItem Worn Felt Tunic\* #13517 • Faction Deepmuses #240 100 • Faction Merchants of Ak\`Anon #288 15 • Faction Gem Choppers #255 15 • Faction Dark Reflection #238 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00398

**Jarah Reskan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Jarah_Reskan.lua)

NPC candidates 55135

**Inputs** · hail / lost / warrior / rogue clockworks / cargo clockwork

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Jarah_Reskan.lua#L4) \[warrior\] · Gemchopper, Hall, warrior, welcome, child, trust, lost · greeting, standing, question |
| event\_say · 5 | e.message:findi("lost") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Jarah_Reskan.lua#L6) Anon, mechanical, speaking, ak'anon, checked, walkway |
| event\_say · 7 | e.message:findi("warrior") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Jarah_Reskan.lua#L8) \[rogue clockworks / cargo clockwork\] · Anon, clockworks, clockwork, warriors, ak'anon, always · request, conflict |
| event\_say · 9 | e.message:findi("rogue clockworks") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Jarah_Reskan.lua#L10) Manik, Compolten, Speak, responsibility, clockworks, somewhere |
| event\_say · 11 | e.message:findi("cargo clockwork") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Jarah_Reskan.lua#L12) Anon, Steamfont, Mountains, formidable, highwaymen, clockwork, escorting, windmills · gratitude, warning |
| event\_trade · 19 | ? #85055 + ? #85056 + ? #85057 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Jarah_Reskan.lua#L20) shipments, shipment, message, robbing, reward · request, gratitude, trade · variable • SummonItem ? #85058 • Faction Gem Choppers #255 15 • Faction Merchants of Ak\`Anon #288 15 • Faction King Ak\`Anon #333 15 • Faction Dark Reflection #238 -15 • Faction Clan Grikbar #1604 -15 • AddEXP 6000 • GiveCash 3, 2, 3, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00399

**Juline Urncaller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Juline_Urncaller.lua)

NPC candidates 55132

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18773) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Juline_Urncaller.lua#L11) Library, Mechanimagica, Juline, Urncaller, Master, Enchanter, Read, apprentice, beautiful, inventory, training, gnomish · greeting |
| event\_trade · 20 | Registration Letter #18773 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Juline_Urncaller.lua#L21) Juline, Urncaller, enchanter, becoming, powerful, welcome, guide · greeting • SummonItem Dirty Gold Felt Robe\* #13522 • Faction Eldritch Collective #245 100 • Faction Dark Reflection #238 -15 • Faction The Dead #239 -5 • Faction Gem Choppers #255 15 • Faction King Ak\`Anon #333 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00400

**Kaxon Frennor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kaxon_Frennor.lua)

NPC candidates 55122

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18705) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kaxon_Frennor.lua#L12) Kaxon, Frennor, Dark, Reflection, Read, diminutive, inventory, powerful, training, destiny |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kaxon_Frennor.lua#L18) Kaxon, Frennor, Dark, Reflection, assassin, master · greeting · variable |
| event\_trade · 24 | Old Folded Letter #18705 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kaxon_Frennor.lua#L25) Anyway, Anon's, organization, underworld, ak'anon's, welcome, hidden · greeting, trade · variable • SummonItem Tin Patched Tunic\* #13518 • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00401

**Kimble Nogflop** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kimble_Nogflop.lua)

NPC candidates 55137

**Inputs** · hail / regurgitonic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kimble_Nogflop.lua#L7) animals, observe, advise, keeper, tiers · greeting |
| event\_say · 8>9 | e.message:findi("regurgitonic") → fac \<= 5 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kimble_Nogflop.lua#L10) Regurgitonic, Femurs, Sometimes, occasional, formulate, spectator, platinum, animals · trade |
| event\_say · 8>11 | e.message:findi("regurgitonic") → otherwise | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kimble_Nogflop.lua#L12) Gemchoppers, Search, Captain, Compolten, allegiance, blackboxes, clockworks, greater, loyalty |
| event\_trade · 20 | Flask of Nitrates #13945 |  |
| event\_trade · 20>21 | Flask of Nitrates #13945 → fac \<= 5 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kimble_Nogflop.lua#L22) \[Regurgitonic\] · Regurgitonic, whatsoever, nitrates, whatever, whoever, inside · request • SummonItem Regurgitonic #12140 • Faction Gem Choppers #255 10 • Faction Merchants of Ak\`Anon #288 2 • Faction King Ak\`Anon #333 2 • Faction Dark Reflection #238 -2 • Faction Clan Grikbar #1604 -1 • AddEXP 100 |
| event\_trade · 20>31 | Flask of Nitrates #13945 → otherwise | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kimble_Nogflop.lua#L32) Gemchoppers, Search, Captain, Compolten, allegiance, blackboxes, clockworks, greater, loyalty • SummonItem Flask of Nitrates #13945 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00402

**Kozyn Gigglephizz** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kozyn_Gigglephizz.lua)

NPC candidates 55223, 55164

**Inputs** · hail / where is tinmizer / tinmizer / t.b.i \| tbi / fabulous compactor / clockwork dragon \| big bynn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kozyn_Gigglephizz.lua#L10) \[Tinmizer / Fabulous Compactor\] · Tinmizer, Fabulous, Compactor, malfunctioned, containers, exchange, called, friend · greeting, question |
| event\_say · 11 | e.message:findi("where is tinmizer") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kozyn_Gigglephizz.lua#L12) \[clockwork dragon / Fabulous Compactor\] · Alas, Anon, First, Fabulous, Compactor, Probably, merchandise, clockwork, defective, tinkering, ak'anon · question |
| event\_say · 13 | e.message:findi("tinmizer") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kozyn_Gigglephizz.lua#L14) \[T.B.I.\] · Tinmizer, containers, defective, destroyed, tinkering, scrapman · gratitude |
| event\_say · 15 | e.message:findi("t.b.i") or e.message:findi("tbi") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kozyn_Gigglephizz.lua#L16) Ssshhh, Tinkerers, Bureau, Investigation, King, Anon, organization, clandestine, regulations, reporting, tinkering |
| event\_say · 17 | e.message:findi("fabulous compactor") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kozyn_Gigglephizz.lua#L18) \[Tinmizer\] · Crafted, Tinmizer, compactors, compactor, defective, exchange, precious · question |
| event\_say · 19 | e.message:findi("clockwork dragon") or e.message:findi("big bynn") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kozyn_Gigglephizz.lua#L20) \[Tinmizer / Big Bynn\] · Tinmizer, Yep, Tinkered, Big, Bynn, Yeah, That's, familiar, thousand, burning, escaped, started |
| event\_trade · 27 | Tinmizer's Stupendous Contraption #17033 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Kozyn_Gigglephizz.lua#L28) Excellent, Another, embarrassment, innocent, unstable, cleanup, pockets · standing • SummonItem Lapis Lazuli #10016 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00403

**Larkon Theardor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua)

NPC candidates 55056

**Inputs** · hail / mind / tasks / current member of the library / gather minotaur horns / go to Kaladim / basilisk tongues

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua#L6) \[current member of the Library / mind begun to slip\] · Library, Mechanimagica, current, welcome, member, begun, mind · greeting, question |
| event\_say · 7 | e.message:findi("mind") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua#L8) \[clean tasks / dirty tasks\] · Meldrath's, Collective, comfortable, frivolity, proclaim, levity, little · question |
| event\_say · 9 | e.message:findi("tasks") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua#L10) Clean, Dirty, Steamfont, Mountains, Fodin, matters, remarks, upset, bath, nice · directions |
| event\_say · 11 | e.message:findi("current member of the library") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua#L12) \[gather minotaur horns / collect basilisk tongues\] · Eldritch, Collective, Meldrath, Larkon, basilisk, chitchat, complete, happened, minotaur · request |
| event\_say · 13 | e.message:findi("gather minotaur horns") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua#L14) empty-handed, magicians, minotaurs, minotaur, require · request, gratitude |
| event\_say · 15 | e.message:findi("go to Kaladim") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua#L16) Speak, Myre, North, Kaladim, Eldritch, Collective, bozinite, pestles, needs · request, directions |
| event\_say · 17 | e.message:findi("basilisk tongues") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua#L18) Eldritch, Collective, basilisks, knowledge, magicians, tongues, beyond · request, directions |
| event\_trade · 24 | Minotaur Horn #13077 + Minotaur Horn #13077 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua#L25) \[go to Kaladim\] · Fine, Library, Kaladim, appreciation, respect, someone, earned, ground · directions, gratitude • AddEXP 100 • Faction Eldritch Collective #245 20 • Faction Gem Choppers #255 3 • Faction King Ak\`Anon #333 1 • Faction Dark Reflection #238 -3 • Faction The Dead #239 -1 • GiveCash 6, 1, 2, 0 |
| event\_trade · 34 | Air Tight Box #13271 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua#L35) Whew, Dark, Reflection, incinerated, components, scrapyard, diseased, gathered · request, question • AddEXP 100 • Faction Eldritch Collective #245 10 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • GiveCash 6, 5, 0, 0 |
| event\_trade · 44 | Basilisk Tongue #12160 + Basilisk Tongue #12160 + Basilisk Tongue #12160 + Basilisk Tongue #12160 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua#L45) experiments, creatures, tongues, scouts, turned · question • AddEXP 100 • SummonItem pool Spell: Burst of Flame #15093 \| Spell: Elementaling: Water #15398 \| Spell: Elementalkin: Earth #15058 \| Spell: Fire Flux #15313 \| Spell: Gate #15036 \| Spell: True North #15205 • Faction Eldritch Collective #245 10 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • GiveCash 6, 1, 5, 1 |
| event\_trade · 55 | Bozinite Pestle #13272 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Larkon_Theardor.lua#L56) Eldritch, Collective, Study, bozinite, library, mortars, pestles, service · gratitude • SummonItem pool Spell: True North #15205 \| Spell: Summon Drink #15211 \| Spell: Minor Shielding #15288 \| Spell: Flare #15310 \| Spell: Summon Dagger #15311 \| Spell: Fire Flux #15313 \| Spell: Reclaim Energy #15331 \| Spell: Summon Food #15050 \| Spell: Burst of Flame #15093 \| Spell: Elementalkin: Water #15315 \| Spell: Elementalkin: Fi • GiveCash 6, 1, 5, 1 • Faction Eldritch Collective #245 10 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00404

**Lewis Reldnok** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Lewis_Reldnok.lua)

NPC candidates 55146

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 13 | player:HasItem(18433) | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Lewis_Reldnok.lua#L14) Abbey, Deep, Musings, Lewis, Reldnok, Read, apprentice, addresses, inventory, bearings, training · greeting |
| event\_trade · 20 | Gnome Paladin Note #18433 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Lewis_Reldnok.lua#L21) Abbey, Deep, Musing, Paladin, Brell, Serilis, Anon, magnificent, beginning, announce, recesses, training · greeting · variable • SummonItem Worn Felt Tunic\* #13517 • Faction Deepmuses #240 100 • Faction Merchants of Ak\`Anon #288 15 • Faction Gem Choppers #255 15 • Faction Dark Reflection #238 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00405

**Lyra Lyrestringer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Lyra_Lyrestringer.lua)

NPC candidates 55155

**Inputs** · hail / mail \| deliver \| interested \| kelethin / interested / deliver \| kelethin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Lyra_Lyrestringer.lua#L7) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 8 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("kelethin") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Lyra_Lyrestringer.lua#L9) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 10 | e.message:findi("interested") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Lyra_Lyrestringer.lua#L11) \[deliver / Kelethin\] · Kelethin, messages, deliver, needs, mail · request, directions, question |
| event\_say · 12 | e.message:findi("deliver") or e.message:findi("kelethin") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Lyra_Lyrestringer.lua#L13) Jakum, Webdancer, Kelethin, compensate, troubles, letter, guild, bard · request, directions • SummonItem Bardic Letter (Kelethin) #18163 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00406

**Manik Compolten** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Manik_Compolten.lua)

NPC candidates 55118

**Inputs** · hail / new warrior \| keycard / experienced fighter / clockwork

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Manik_Compolten.lua#L8) \[new warrior / experienced fighter\] · Manik, Compolten, High, Watchman, experienced, fighter, warrior, young · greeting, question |
| event\_say · 9 | e.message:findi("new warrior") or e.message:findi("keycard") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Manik_Compolten.lua#L10) Gemchoppers, Use, blackboxes, clockworks, familiar, amongst, another · request, conflict • SummonItem Shiny Card #13844 |
| event\_say · 12 | e.message:findi("experienced fighter") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Manik_Compolten.lua#L13) Asylum, Mad, Steamfont, Mountains, blackboxes, clockworks, technology, returned, destroy · request, hunt, directions |
| event\_say · 14 | e.message:findi("clockwork") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Manik_Compolten.lua#L15) Eldritch, Collective, Anon, clockworks, developed, following, policing, ak'anon |
| event\_trade · 21 | Rusted Blackbox #13208 + Rusted Blackbox #13208 |  |
| event\_trade · 21>22 | Rusted Blackbox #13208 + Rusted Blackbox #13208 → player:GetFaction(NPC) \> 5 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Manik_Compolten.lua#L23) Gemchoppers, blackboxes, reputation, better, reward, rusted · gratitude |
| event\_trade · 21>24 | Rusted Blackbox #13208 + Rusted Blackbox #13208 → otherwise | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Manik_Compolten.lua#L25) Excellent, warrior, little, bonus, born, work • AddEXP 1000 • GiveCash 1, 3, eq.ChooseRandom(1, 2), 0 • Faction Gem Choppers #255 3 • Faction King Ak\`Anon #333 3 • Faction Merchants of Ak\`Anon #288 10 • Faction Clan Grikbar #1604 -10 • Faction Dark Reflection #238 -10 |
| event\_trade · 35 | Blackbox XIIC #13212 + Blackbox XXVIC #13211 + Blackbox XVIIC #13213 + Blackbox XXVIIC #13214 |  |
| event\_trade · 35>36 | Blackbox XIIC #13212 + Blackbox XXVIC #13211 + Blackbox XVIIC #13213 + Blackbox XXVIIC #13214 → player:GetFaction(NPC) \> 4 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Manik_Compolten.lua#L37) clockworks, series, total, four • SummonItem Blackbox XIIC #13212 • SummonItem Blackbox XXVIC #13211 • SummonItem Blackbox XVIIC #13213 • SummonItem Blackbox XXVIIC #13214 |
| event\_trade · 35>42 | Blackbox XIIC #13212 + Blackbox XXVIC #13211 + Blackbox XVIIC #13213 + Blackbox XXVIIC #13214 → otherwise | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Manik_Compolten.lua#L43) Clockwork, Jogl, Doobraugh, Anon, clockworks, operation, windmills, blackbox, checking · request • SummonItem Blackbox XXVIIC #13209 • GiveCash 6, 0, 0, 0 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • Faction Merchants of Ak\`Anon #288 1 • Faction Clan Grikbar #1604 -1 • Faction Dark Reflection #238 -1 • AddEXP 5000 |
| event\_trade · 54 | Rusted Blackbox #13215 |  |
| event\_trade · 54>55 | Rusted Blackbox #13215 → player:GetFaction(NPC) \> 4 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Manik_Compolten.lua#L56) Gemchoppers, reputation, blackbox, accept, better • SummonItem Rusted Blackbox #13215 |
| event\_trade · 54>58 | Rusted Blackbox #13215 → otherwise | [L59 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Manik_Compolten.lua#L59) What's, You've, Red, Amazing, Wonderful, smashed, thanks, found, sign · request, gratitude, question • SummonItem pool Bull Smasher #13219 \| Bull Smasher #13219 \| Iony's Absorber #13220 \| Iony's Absorber #13220 \| Small Cloth Cap #1013 \| Small Cloth Cape #1018 \| Small Cloth Choker #1015 \| Small Cloth Cord #1019 \| Small Cloth Gloves #1022 \| Small Cloth Pants #1023 \| Small Cloth Sandals #1024 \| Small Cloth Shawl #1017 \| Small Cloth S • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • Faction Merchants of Ak\`Anon #288 1 • Faction Clan Grikbar #1604 -1 • Faction Dark Reflection #238 -1 • AddEXP 5000 • GiveCash 1, 3, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00407

**Mimtia Zethkog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Mimtia_Zethkog.lua)

NPC candidates 55024

**Inputs** · plague knight boot / plague knight bracer / plague knight breastplate / plague knight gauntlet / plague knight greave / plague knight helm / plague knight vambrace / hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("plague knight boot") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Mimtia_Zethkog.lua#L8) Plague, Knight, Boots, Water, Flask, Boot, Mold, Crude, Bronze, Ruined, Cat, Pelts, Clockwork, Rat • SummonItem Crude Boot Mold #19634 |
| event\_say · 11 | e.message:findi("plague knight bracer") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Mimtia_Zethkog.lua#L12) Plague, Knight, Bracer, Water, Flask, Crude, Mold, Bronze, Ruined, Cat, Pelt, Clockwork, Rat, Leg • SummonItem Crude Bracer Mold #19632 |
| event\_say · 15 | e.message:findi("plague knight breastplate") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Mimtia_Zethkog.lua#L16) Plague, Knight, Breastplate, Water, Flask, Crude, Mold, Bronze, Medium, Quality, Cat, Pelt, Clockwork, Spider • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 19 | e.message:findi("plague knight gauntlet") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Mimtia_Zethkog.lua#L20) Plague, Knight, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Bronze, Ruined, Cat, Pelt, Clockwork, Rat • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 23 | e.message:findi("plague knight greave") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Mimtia_Zethkog.lua#L24) Plague, Knight, Greaves, Water, Flask, Crude, Mold, Bronze, Low, Quality, Cat, Pelts, Clockwork, Spider • SummonItem Crude Greaves Mold #19636 |
| event\_say · 27 | e.message:findi("plague knight helm") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Mimtia_Zethkog.lua#L28) Plague, Knight, Helm, Water, Flask, Crude, Mold, Bronze, Ruined, Cat, Pelt, Clockwork, Spider, Eye • SummonItem Crude Helm Mold #19631 |
| event\_say · 31 | e.message:findi("plague knight vambrace") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Mimtia_Zethkog.lua#L32) Plague, Knight, Vambraces, Water, Flask, Crude, Vambrace, Mold, Bronze, Low, Quality, Cat, Pelt, Clockwork • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 35 | e.message:findi("hail") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Mimtia_Zethkog.lua#L36) \[plague knight helm / plague knight bracer / plague knight gauntlets / plague knight boots / plague knight vambraces / plague knight greaves / plague knight breastplate\] · Garret's, Garret, Plague, Knight, Armor, breastplate, assembling, components, according, assembled · greeting · variable |
| event\_trade · 42 | Parchment to Mimtia #10987 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Mimtia_Zethkog.lua#L43) \[plague knight helm / plague knight bracer / plague knight gauntlets / plague knight boots / plague knight vambraces / plague knight greaves / plague knight breastplate\] · Garret's, Garret, Plague, Knight, Armor, breastplate, assembling, components, according, assembled · greeting · variable • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00408

**Morlan Tanlonikan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua)

NPC candidates 55340

**Inputs** · hail / tasks / recipes / boots / bracer / coif / gloves / leggings / sleeves / tunic / favor / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L6) \[tasks\] · Morlan, Tanlonikan, Assassin, Akanon, prospects, training, younger, myself, gnome · greeting · variable |
| event\_say · 7 | e.message:findi("tasks") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L8) \[recipes\] · Rogue, Akanon, However, components, fashioned, necessary, material, patterns |
| event\_say · 9 | e.message:findi("recipes") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L10) \[Coifs / Bracers / Sleeves / Boots / Leggings / Gloves / Tunic\] · Chainmail, Shadowwalker, Coifs, Bracers, Sleeves, Boots, Leggings, Gloves, Tunic, components, collected, necessary, whichever, material • SummonItem Welnos Assembly Kit #17254 |
| event\_say · 13 | e.message:findi("boots") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L14) Steamfont, Mountains, 3, Bricks, Crude, Bronze, 1, Yellow, Reculse, Silk, 2, Spiderling, Eyes, Mead · variable • SummonItem Crude Boot Mold #19634 |
| event\_say · 17 | e.message:findi("bracer") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L18) 1, Brick, Crude, Bronze, Runaway, Clockwork, Motor, Infected, Rat, Liver, Bandage, Shadowwalkers, Chainmail, Bracer · variable • SummonItem Crude Bracer Mold #19632 |
| event\_say · 21 | e.message:findi("coif") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L22) While, 2, Bricks, Crude, Bronze, 1, Rat, Meat, Grikbar, Kobold, Fur, Throwing, Knife, Shadowwalkers • SummonItem Crude Helm Mold #19631 |
| event\_say · 25 | e.message:findi("gloves") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L26) 3, Bricks, Crude, Bronze, 1, Yellow, Reculse, Silk, Brownie, Leg, 2, Spider, Legs, Shadowwalkers · question • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 29 | e.message:findi("leggings") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L30) 4, Bricks, Crude, Bronze, 1, Kobold, Tooth, Plague, Rat, Tail, Bottle, Torn, Cloak, Faerron • SummonItem Crude Greaves Mold #19636 |
| event\_say · 33 | e.message:findi("sleeves") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L34) Having, 2, Bricks, Crude, Bronze, Brownie, Brains, 1, Young, Ebon, Drake, Wing, Shadowwalkers, Chainmail • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 37 | e.message:findi("tunic") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L38) \[favor\] · 5, Bricks, Crude, Bronze, 1, Minotaur, Scalp, Brownie, Parts, Runaway, Clockwork, Motor, Swirling, Mist • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 41 | e.message:findi("favor") | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L42) \[collect\] · constructing, prototype, collect, daggers, working · request, question |
| event\_say · 43 | e.message:findi("collect") | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L44) Excellent, 2, Minotaur, Scalps, Mountain, Lion, Jawbones, return, done, seek · request, directions |
| event\_trade · 51 | Minotaur Scalp #9108 + Minotaur Scalp #9108 + Mountain Lion Jawbone #9109 + Mountain Lion Jawbone #9109 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Morlan_Tanlonikan.lua#L52) promised, dagger · variable • SummonItem Gemmed Shadowwalkers Dagger #9110 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00409

**Narron Jenork** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Narron_Jenork.lua)

NPC candidates 55117

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Narron_Jenork.lua#L10) Pleased, Narron, Jenork, High, Watchman, Watchmans, promising, training, warriors, ak'anon, skilled · variable |
| event\_trade · 16 | Box of Undead Brownie Bones #12378 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Narron_Jenork.lua#L17) Wonderful, Watchman, Dexlin, Eldritch, Collective, Manik, Boots, returning, specimens, donated, reward, gets · gratitude • Faction Gem Choppers #255 15 • Faction Merchants of Ak\`Anon #288 15 • Faction King Ak\`Anon #333 15 • Faction Dark Reflection #238 -15 • AddEXP 10000 • SummonItem Watchman Boots #12379 • GiveCash 0, 0, 0, 4 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00410

**Naygog Mitope** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Naygog_Mitope.lua)

NPC candidates 55120

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18759) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Naygog_Mitope.lua#L12) Naygog, Mitope, Dark, Reflection, Read, diminutive, inventory, powerful, training, destiny |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Naygog_Mitope.lua#L18) Dark, Reflection, Bertoxxulous, Plaguelord, warriors, service, gnomes, patron, serve · greeting · variable |
| event\_trade · 24 | Stained Parchment #18759 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Naygog_Mitope.lua#L25) fabulous, reward, young, done, news · gratitude • SummonItem Tin Patched Tunic\* #13518 • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00432

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/player.lua#L7) Flapti, Bizttrin, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I00411

**Rebbie Romblerum** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rebbie_Romblerum.lua)

NPC candidates 55023

**Inputs** · hail / silk thread / plague rust boot / plague rust bracer / plague rust glove / plague rust legging / plague rust sleeve / plague rust tunic / plague rust coif

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rebbie_Romblerum.lua#L8) greeting · variable |
| event\_say · 9 | e.message:findi("silk thread") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rebbie_Romblerum.lua#L10) Silk, Thread, combineing, spiderling, created, sewing |
| event\_say · 11 | e.message:findi("plague rust boot") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rebbie_Romblerum.lua#L12) \[silk thread\] · Plague, Rust, Boots, Mail, Assembly, Kit, Tattered, Boot, Pattern, components, clockwork, drakeling, necessary, assemble • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 15 | e.message:findi("plague rust bracer") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rebbie_Romblerum.lua#L16) \[silk thread\] · Plague, Rust, Bracer, Mail, Assembly, Kit, Tattered, Wristband, Pattern, components, clockwork, drakeling, necessary, assemble • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 19 | e.message:findi("plague rust glove") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rebbie_Romblerum.lua#L20) \[silk thread\] · Plague, Rust, Gloves, Mail, Assembly, Kit, Tattered, Glove, Pattern, components, clockwork, drakeling, necessary, assemble • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 23 | e.message:findi("plague rust legging") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rebbie_Romblerum.lua#L24) \[silk thread\] · Plague, Rust, Leggings, Mail, Assembly, Kit, Tattered, Pattern, components, clockwork, drakeling, necessary, assemble • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 27 | e.message:findi("plague rust sleeve") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rebbie_Romblerum.lua#L28) \[silk thread\] · Plague, Rust, Sleeves, Mail, Assembly, Kit, Tattered, Pattern, components, clockwork, drakeling, necessary, assemble • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 31 | e.message:findi("plague rust tunic") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rebbie_Romblerum.lua#L32) \[silk thread\] · Plague, Rust, Tunic, Mail, Assembly, Kit, Tattered, Pattern, components, clockwork, drakeling, necessary, assemble • SummonItem Tattered Tunic Pattern #19556 |
| event\_say · 35 | e.message:findi("plague rust coif") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rebbie_Romblerum.lua#L36) \[silk thread\] · Plague, Rust, Coif, Mail, Assembly, Kit, Tattered, Cap, Pattern, components, clockwork, drakeling, necessary, assemble • SummonItem Tattered Cap Pattern #19555 |
| event\_trade · 44 | Parchment to Rebbie #10988 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rebbie_Romblerum.lua#L45) \[plague rust bracer / plague rust gloves / plague rust boots / plague rust sleeves / plague rust leggings / plague rust tunic\] · Kaxon's, Kaxon, Plague, Rust, Mail, assembling, components, according, assembled, construct · greeting · variable • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00412

**Reuben Reldnok** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua)

NPC candidates 55339

**Inputs** · hail / armor quests / ready for training / armor recipe / helm / breastplate / boot / greave / gauntlet / bracer / armguard / special duty / gather the item / up for the challenge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L6) \[armor quests\] · Reuben, Reldnok, Paladin, Deep, Muses, Kaladim, Dwarves, Temple, Duke, Below, Brell, Serilis, Anon, Brells · greeting · variable |
| event\_say · 7 | e.message:findi("armor quests") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L8) \[ready for training\] · Mountains, Steamfont, paladins, training, gnomish, present, venture · question |
| event\_say · 9 | e.message:findi("ready for training") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L10) \[armor recipes\] · Fantastic, Tinkerers, Mail, Assembly, Kit, Steamfont, Mountaints, different, materials, specific, ak'anon, collect · request · variable • SummonItem Tinkerers Mail Assembly Kit #17252 |
| event\_say · 13 | e.message:findi("armor recipe") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L14) \[want to craft / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Deep, Muses, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, breastplate, components, difficult, recommend, required · request |
| event\_say · 15 | e.message:findi("helm") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L16) That's, Having, 2, Bricks, Crude, Bronze, 1, Ruined, Cat, Pelt, Rat, Tooth, Gnomish, Spirits · variable • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 19 | e.message:findi("breastplate") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L20) \[special duty\] · Brell, 5, Bricks, Crude, Bronze, 1, Grikbar, Kobold, Scalp, Low, Quality, Coyote, Pelt, Micro · standing • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 23 | e.message:findi("boot") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L24) Mountains, Boots, 2, Bricks, Crude, Bronze, Spiderling, Silks, Flasks, Water, 1, Iron, Oxide, Deep · directions · variable • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 27 | e.message:findi("greave") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L28) 4, Bricks, Crude, Bronze, 1, Spiderling, Eyes, Minotaur, Horn, Bottle, Kalish, Galorin, Head, Deep • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 31 | e.message:findi("gauntlet") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L32) Gauntlets, 3, Bricks, Crude, Bronze, 1, Diseased, Bone, Marrow, Harpy, Wing, Aviak, Talon, Moss • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 35 | e.message:findi("bracer") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L36) 1, Brick, Crude, Bronze, Grikbar, Kobold, Scalp, Rat, Whisker, Short, Ale, Deep, Muses, Bracer · request, question • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 39 | e.message:findi("armguard") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L40) Brells, 3, Bricks, Crude, Bronze, 1, Ruined, Coyote, Pelt, 2, Bone, Chips, Russet, Oxide • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 43 | e.message:findi("special duty") | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L44) \[gather the items\] · constructing, progressed, recruits, training, gather · request |
| event\_say · 45 | e.message:findi("gather the item") | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L46) \[up for the challenge\] · Gearsword, treacherous, willingness, companions, challenge, recommend · gratitude, standing, question |
| event\_say · 47 | e.message:findi("up for the challenge") | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L48) 4, Finished, Sheet, Metal, Kobold, Backbone, Preserved, Rat, Pelt, 1, Bottle, Clockwork, Oil, Brells · request, standing |
| event\_trade · 55 | Finished Sheet of Metal #9100 + Kobold Backbone #9101 + Preserved Rat Pelt #9102 + Bottle of Clockwork Oil #9103 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Reuben_Reldnok.lua#L56) crafted, always, strike, true · variable • SummonItem Deep Muses Defender #9104 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00413

**Rilgor Plegnog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rilgor_Plegnog.lua)

NPC candidates 55121

**Inputs** · mechanical pen / hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18703) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rilgor_Plegnog.lua#L11) Rilgor, Plegnog, Read, Dark, Reflection, apprentice, throughout, inventory, bearings, training · question |
| event\_say · 16 | e.message:findi("mechanical pen") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rilgor_Plegnog.lua#L17) contraptions, repairing, getting, writing, insist • [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rilgor_Plegnog.lua#L18) Mighty, Sure, Hmm, favorite, metallic, wearing, evilly, nicely · question |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rilgor_Plegnog.lua#L20) Can't, gnome, busy · question |
| event\_trade · 26 | Old Folded Letter #18703 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rilgor_Plegnog.lua#L27) Its, symbolization, control, loyalty, always, blood · request, conflict • SummonItem Dark Gold Felt Robe\* #13524 • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • AddEXP 100 |
| event\_trade · 35 | Shining Metallic Robes #1360 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rilgor_Plegnog.lua#L36) perfect, nice · request • AddEXP 50000 • SummonItem Mechanical Pen #10600 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00414

**Rylin Coil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rylin_Coil.lua)

NPC candidates 55027

**Inputs** · hail / tinkering mastery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rylin_Coil.lua#L4) \[tinkering mastery tinkering mastery\] · Yikes, Don't, tinkering, looking, mastery, startle, fellow · question · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rylin_Coil.lua#L4) tinkering, mastery |
| event\_say · 5>6 | e.message:findi("tinkering mastery") → player:IsTaskActive(2244) | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rylin_Coil.lua#L7) already, working, task |
| event\_say · 5>8 | e.message:findi("tinkering mastery") → player:IsTaskCompleted(2244) | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rylin_Coil.lua#L9) completed, already, task |
| event\_say · 5>10 | e.message:findi("tinkering mastery") → otherwise | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rylin_Coil.lua#L11) gnomes, gnome, learn, call, fine |
| event\_trade · 19>20 | player:IsTaskActivityActive(2244,1) → Stalking Probe #16875 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Rylin_Coil.lua#L21) Tinkering, Mastery, books, learn, looks • SummonItem ? #98471 • SummonItem ? #98472 • SummonItem ? #98473 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00415

**Sanfyrd Featherhead** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Sanfyrd_Featherhead.lua)

NPC candidates 55090

**Inputs** · hail / princess joleena / friend / hair tonic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Sanfyrd_Featherhead.lua#L7) Gemchoppers, fragments, scrapyard, blackbox, operator, purchase · greeting |
| event\_say · 8 | e.message:findi("princess joleena") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Sanfyrd_Featherhead.lua#L9) \[friends\] · Fairie, Wing, somewhere, princess, friends, library, restore |
| event\_say · 10 | e.message:findi("friend") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Sanfyrd_Featherhead.lua#L11) \[will fetch the hair tonic\] · forever, fairie, friend, saying, fetch · request |
| event\_say · 12 | e.message:findi("hair tonic") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Sanfyrd_Featherhead.lua#L13) combined, identify, writing, friend, return · request • SummonItem Crate for Tonics #17979 |
| gemchopper\_scrap\_faction · - | — | Faction Gem Choppers #255 3 |
| gemchopper\_scrap\_faction · - | — | Faction King Ak\`Anon #333 3 |
| gemchopper\_scrap\_faction · - | — | Faction Merchants of Ak\`Anon #288 3 |
| gemchopper\_scrap\_faction · - | — | Faction Dark Reflection #238 -3 |
| gemchopper\_scrap\_faction · - | — | Faction Clan Grikbar #1604 -3 |
| event\_trade · 29 | Scrap Metal #13198 + Scrap Metal #13198 + Scrap Metal #13198 + Scrap Metal #13198 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Sanfyrd_Featherhead.lua#L30) efforts, reward · gratitude • SummonItem pool Rusty Short Sword #5013 \| Rusty Short Sword #5013 \| Rusty Short Sword #5013 \| Rusty Axe #5014 \| Rusty Axe #5014 \| Rusty Axe #5014 \| Rusty Scythe #5015 \| Rusty Scythe #5015 \| Rusty Scythe #5015 \| Rusty Broad Sword #5016 \| Rusty Broad Sword #5016 \| Rusty Broad Sword #5016 \| Rusty Long Sword #5019 \| Rusty Long Sword • gemchopper\_scrap\_faction gemchopper\_scrap\_faction e • AddEXP 1000 • GiveCash 4, 5, 1, 0 |
| event\_trade · 36 | Crate of Tonic #12336 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Sanfyrd_Featherhead.lua#L37) \[repair the toupee\] · Huzzah, Freeport, Ping, remember, repaired, fairie, friend, repair · request, directions, question • SummonItem Tattered Toupee #12337 |
| event\_trade · 40 | Mane Attraction #12254 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Sanfyrd_Featherhead.lua#L41) Double, Huzzah, mayhaps, friend, myself, fairy, hair · request, directions · variable • SummonItem Glimmering Fairie Wing #12339 |
| event\_trade · 44 | Scrap Metal #13216 + Scrap Metal #13217 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Sanfyrd_Featherhead.lua#L45) Anon, deactivated, scrapyard, citizens, critters, ak'anon · directions • SummonItem pool Bootstrutter's Framed Pack #17981 \| Bootstrutter's Framed Pack #17981 \| Forging Hammer #6027 • gemchopper\_scrap\_faction gemchopper\_scrap\_faction e • GiveCash 0, 7, 0, 0 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00416

**Scrubber IV** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Scrubber_IV.lua)

NPC candidates 55221, 55000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 4 | e.wp == 30 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Scrubber_IV.lua#L5) Click, Dust |
| event\_waypoint\_arrive · 6 | e.wp == 42 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Scrubber_IV.lua#L7) Click, Dust |

## I00417

**Silox Azrix** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Silox_Azrix.lua)

NPC candidates 55006

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Silox_Azrix.lua#L6) Maybe, meditations', important, somewhere, crooked, gives · greeting, question · variable |
| event\_trade · 12 | Gleaming Unicorn Horn #20694 | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Silox_Azrix.lua#L13) Something, cleansing, emanating, existence, gripped, stretch · standing, question • SummonItem Cleansed Spirit of Faydwer #20697 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00418

**Soulbinder Toglonoit** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Soulbinder_Toglonoit.lua)

NPC candidates 55152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00419

**Tergon Brenclog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua)

NPC candidates 55133

**Inputs** · hail / help tergon / too superior / further tasks / travel abroad / defector / pirates of gunthak / elemental grimoire / personal spellbook

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L7) \[Help Tergon / too superior\] · Tergon, pretending, superior, upstart, assist, mettle · question |
| event\_say · 8 | e.message:findi("help tergon") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L9) Succeed, Fail, Steamfont, Mountains, Bugglegupp, Iron, Pellet, Kill, knowledge, youngster, yourself, embrace, attack · request, hunt, directions, conflict |
| event\_say · 10 | e.message:findi("too superior") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L11) arrogance, forgive, majesty, rotting, excuse |
| event\_say · 12 | e.message:findi("further tasks") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L13) \[travel abroad\] · Freeport, battlefield, experience, formidable, magicians, opponents · directions · variable |
| event\_say · 14 | e.message:findi("travel abroad") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L15) \[personal spellbook\] · Freeport, Academy, Arcane, Science, Retlon, Hand, Master, Dooly, Jonkers, spellbook, alliance, personal, brother, closely · directions • SummonItem Sealed Letter #18887 |
| event\_say · 18 | e.message:findi("defector") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L19) \[Pirates of Gunthak / Elemental Grimoire\] · Toko, Binlittle, Pirates, Gunthak, Elemental, Grimoire, destroyed, magician, secrets, forces, joined · request, directions |
| event\_say · 20 | e.message:findi("pirates of gunthak") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L21) Pirates, Gunthak, Gulf, Ocean, Tears, operating, territory, southern, leagues, though |
| event\_say · 22 | e.message:findi("elemental grimoire") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L23) Elemental, Grimoire, techniques, knowledge, spellbook, contains, research |
| event\_say · 24 | e.message:findi("personal spellbook") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L25) missing, needed, live, text |
| event\_trade · 31 | Iron Pellet #13333 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L32) \[Further tasks\] · Further, assistance, greatness, achieved, requires, survived · request • SummonItem pool Spell: Elementalkin: Air #15317 \| Spell: Elementalkin: Earth #15058 \| Spell: Elementaling: Fire #15399 \| Spell: Elementaling: Water #15398 • Faction Eldritch Collective #245 3 • Faction Dark Reflection #238 -3 • Faction The Dead #239 -3 • Faction Gem Choppers #255 3 • Faction King Ak\`Anon #333 3 • AddEXP 150 |
| event\_trade · 41 | Tergon's Spellbook #13387 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L42) \[defector\] · spellbook, defector, fulfill, effort, larger · request, gratitude · variable • Faction Eldritch Collective #245 3 • Faction Dark Reflection #238 -3 • Faction The Dead #239 -3 • Faction Gem Choppers #255 3 • Faction King Ak\`Anon #333 3 • AddEXP 150 |
| event\_trade · 50 | Teir\`Dal Head #13388 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tergon_Brenclog.lua#L51) Excellent, unfortunate, secrets, others, allow, hands · variable • SummonItem Elemental Grimoire #17502 • Faction Eldritch Collective #245 3 • Faction Dark Reflection #238 -3 • Faction The Dead #239 -3 • Faction Gem Choppers #255 3 • Faction King Ak\`Anon #333 3 • AddEXP 300 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00420

**Tesil Gludien** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tesil_Gludien.lua)

NPC candidates 55154

**Inputs** · hail / robe pattern

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tesil_Gludien.lua#L4) \[robe pattern\] · Feel, Unless, Oxidized, looking, pattern, special, browse, wares · greeting · variable |
| event\_say · 5>6 | e.message:findi("robe pattern") → player.RaceName == "Gnome" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tesil_Gludien.lua#L7) Gnome, pattern, luck · request • SummonItem ? #65192 |
| event\_say · 5>9 | e.message:findi("robe pattern") → otherwise | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tesil_Gludien.lua#L10) Gnome, trying, fool · conflict, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00421

**Tobon Starpyre** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tobon_Starpyre.lua)

NPC candidates 55130

**Inputs** · hail / joined the Eldritch Collective / merely curious / go on a little mission / yendar

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18774) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tobon_Starpyre.lua#L11) Library, Mechanimagica, Tobon, Starpyre, Read, apprentice, inventory, training', looking, welcome · request, greeting |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tobon_Starpyre.lua#L17) \[joined the Eldritch Collective / merely curious\] · Its, Eldritch, Collective, tinkering, interest, circles, curious, joined · question |
| event\_say · 18 | e.message:findi("joined the Eldritch Collective") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tobon_Starpyre.lua#L19) \[go on a little mission\] · studying, mission, little, busy · question |
| event\_say · 20 | e.message:findi("merely curious") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tobon_Starpyre.lua#L21) knowledge, members, within, among, halls · directions |
| event\_say · 22 | e.message:findi("go on a little mission") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tobon_Starpyre.lua#L23) \[spare telescope lens\] · Fabulous, Anon, Fire, Bolt, Fingers, Meant, observers, telescope, ak'anon, outside, skilled · request, gratitude • SummonItem List #18868 |
| event\_say · 26 | e.message:findi("yendar") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tobon_Starpyre.lua#L27) Used, Eldritch, Collective, Observers, Went, Became, Innoruuk, Teir, Dal, Stays, Mother, Anon, Steamfonts, obsessed · standing |
| event\_trade · 33 | Registration Letter #18774 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tobon_Starpyre.lua#L34) Tobon, Starpyre, Master, Wizard, Library, Mechanimagica, Study, welcome, friend, skills, pride, proud · greeting • SummonItem Dirty Gold Felt Robe\* #13522 • Faction Eldritch Collective #245 100 • Faction Dark Reflection #238 -15 • Faction The Dead #239 -5 • Faction Gem Choppers #255 15 • Faction King Ak\`Anon #333 15 • Faction Merchants of Ak\`Anon #288 15 • AddEXP 100 |
| event\_trade · 44 | Telescope Lens #13275 + Telescope Lens #13276 + Telescope Lens #13277 + Telescope Lens #13279 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Tobon_Starpyre.lua#L45) Besides, encountered, completed, grateful, troubles, mission · gratitude • SummonItem pool Spell: Column of Frost #15380 \| Spell: Fire Bolt #15477 \| Spell: Shock of Ice #15656 • Faction Eldritch Collective #245 10 • Faction Dark Reflection #238 -10 • Faction The Dead #239 -10 • Faction Gem Choppers #255 10 • Faction King Ak\`Anon #333 10 • AddEXP 500 • GiveCash 0, 0, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00422

**Vaenor Husga** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Vaenor_Husga.lua)

NPC candidates 55123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18702) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Vaenor_Husga.lua#L11) Vaenor, Husga, Read, Dark, Reflection, apprentice, throughout, inventory, bearings, training · question |
| event\_trade · 20 | Old Folded Letter #18702 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Vaenor_Husga.lua#L21) initiate, months, surely, winter, robe · request • SummonItem Dark Gold Felt Robe\* #13524 • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00423

**Velena Corgtec** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Velena_Corgtec.lua)

NPC candidates 55119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18704) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Velena_Corgtec.lua#L11) Velena, Corgtec, Dark, Reflection, Read, diminutive, inventory, powerful, training, destiny |
| event\_trade · 20 | Old Folded Letter #18704 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Velena_Corgtec.lua#L21) pledging, training, welcome, always, wizard · request, greeting • SummonItem Dark Gold Felt Robe\* #13524 • Faction Dark Reflection #238 100 • Faction Eldritch Collective #245 -10 • Faction Gem Choppers #255 -10 • Faction Deepmuses #240 -10 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00424

**Welno Tanlonikan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Welno_Tanlonikan.lua)

NPC candidates 55128

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18776) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Welno_Tanlonikan.lua#L13) Welno, Tanlonikan, Remember, Read, Hurry, surroundings, throughout, inventory, echoes, money · question |
| event\_trade · 22 | Note #18776 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Welno_Tanlonikan.lua#L23) Anyway, Anon's, organization, underworld, ak'anon's, welcome, hidden · greeting, trade · variable • SummonItem Scuffed Tunic\* #13519 • Faction Deepmuses #240 100 • Faction Merchants of Ak\`Anon #288 15 • Faction Gem Choppers #255 15 • Faction Dark Reflection #238 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00425

**Windlebeck Tobokog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Windlebeck_Tobokog.lua)

NPC candidates 55025

**Inputs** · hail / naygog / plague warrior helm / plague warrior bracer / plague warrior gauntlet / plague warrior boot / plague warrior vambrace / plague warrior greave / plague warrior breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Windlebeck_Tobokog.lua#L8) \[Naygog\] · Naygog, send · question |
| event\_say · 9 | e.message:findi("naygog") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Windlebeck_Tobokog.lua#L10) \[plague warrior helm / plague warrior bracer / plague warrior gauntlets / plague warrior boots / plague warrior vambraces / plague warrior greaves / plague warrior breastplate\] · Naygog's, Naygog, Plague, Warrior, Armor, breastplate, assembling, components, according, assembled · greeting · variable • SummonItem Mail Assembly Kit #17124 |
| event\_say · 13 | e.message:findi("plague warrior helm") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Windlebeck_Tobokog.lua#L14) Plague, Warrior, Helm, Water, Flask, Crude, Mold, Bronze, Ruined, Coyote, Pelt, Rebel, Clockwork, Eye • SummonItem Crude Helm Mold #19631 |
| event\_say · 17 | e.message:findi("plague warrior bracer") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Windlebeck_Tobokog.lua#L18) Plague, Mail, Bracer, Water, Flask, Crude, Mold, Bronze, Ruined, Coyote, Pelt, Rebel, Clockwork, Wrist • SummonItem Crude Bracer Mold #19632 |
| event\_say · 21 | e.message:findi("plague warrior gauntlet") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Windlebeck_Tobokog.lua#L22) Plague, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Bronze, Ruined, Coyote, Pelt, Rebel, Clockwork, Hand • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 25 | e.message:findi("plague warrior boot") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Windlebeck_Tobokog.lua#L26) Plague, Mail, Boots, Water, Flask, Boot, Mold, Crude, Bronze, Ruined, Coyote, Pelts, Rebel, Clockwork • SummonItem Crude Boot Mold #19634 |
| event\_say · 29 | e.message:findi("plague warrior vambrace") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Windlebeck_Tobokog.lua#L30) Plague, Vambraces, Water, Flask, Crude, Vambrace, Mold, Bronze, Low, Quality, Coyote, Pelt, Rebel, Clockwork • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 33 | e.message:findi("plague warrior greave") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Windlebeck_Tobokog.lua#L34) Plague, Greaves, Water, Flask, Crude, Mold, Bronze, Low, Quality, Coyote, Pelts, Rebel, Clockwork, Leg • SummonItem Crude Greaves Mold #19636 |
| event\_say · 37 | e.message:findi("plague warrior breastplate") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Windlebeck_Tobokog.lua#L38) Plague, Breastplate, Water, Flask, Crude, Mold, Bronze, Coyote, Pelt, Rebel, Clockwork, Chest, Plate, Back • SummonItem Crude Breastplate Mold #19637 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00426

**Wuggan Azusphere** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Wuggan_Azusphere.lua)

NPC candidates 55134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18772) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Wuggan_Azusphere.lua#L11) Library, Mechanimagica, Wuggan, Azusphere, Read, apprentice, inventory, training, welcome, stands · greeting |
| event\_trade · 20 | Registration Letter #18772 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Wuggan_Azusphere.lua#L21) Library, Mechanimagica, Master, Magician, Wuggan, Azusphere, summoning, welcome, guild, proud, teach · greeting • SummonItem Dirty Gold Felt Robe\* #13522 • Faction Eldritch Collective #245 100 • Faction Dark Reflection #238 -15 • Faction The Dead #239 -5 • Faction Gem Choppers #255 15 • Faction King Ak\`Anon #333 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00427

**Xalirilan Zarinokosalio** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua)

NPC candidates 55015

**Inputs** · hail / initiate / training / important components / trouser / sleeve / sandal / robe / glove / final task / seek out the stolen tome pages / cap / bracer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L8) \[initiates / young initiate of the Eldritch Collective\] · Its, Eldritch, Collective, currently, initiates, initiate, prepared, special · question |
| event\_say · 9 | e.message:findi("initiate") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L10) \[training\] · Excellent, Collective, interested, understand, knowledge, initiate, training |
| event\_say · 11 | e.message:findi("training") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L12) \[important components\] · Eldritch, Collective, 2, Tinkered, Sewing, Kit, navigational, components, important, knowledge, complete · request |
| event\_say · 13 | e.message:findi("important components") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L14) \[want / Caps / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes\] · Tinkered, Sewing, Kit, Eldritch, Collective, Initiate, Armor, Caps, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes · request • SummonItem Tinkered Sewing Kit #17256 |
| event\_say · 17 | e.message:findi("trouser") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L18) 4, Grikbar, Kobold, Scalps, 1, Aviak, Beak, Runaway, Clockwork, Motor, Cloth, Pants, Trousers, Collective • SummonItem Enchanted Trousers Pattern #22587 |
| event\_say · 21 | e.message:findi("sleeve") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L22) 2, Grikbar, Kobold, Scalps, Coyote, Skulls, Cloth, Sleeves, Collective, Initiate, important, assembly, material, combine • SummonItem Enchanted Sleeves Pattern #22586 |
| event\_say · 25 | e.message:findi("sandal") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L26) Sandals, 3, Grikbar, Kobold, Scalps, 1, Tooth, 2, Harpy, Wings, Russet, Oxide, Cloth, Collective • SummonItem Enchanted Sandals Pattern #22585 |
| event\_say · 29 | e.message:findi("robe") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L30) \[final tasks\] · 5, Grikbar, Kobold, Scalps, 1, Young, Ebon, Drake, Bile, Brownie, Brain, Diseased, Bone, Marrow · request • SummonItem Enchanted Robe Pattern #22589 |
| event\_say · 33 | e.message:findi("glove") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L34) Its, 3, Grikbar, Kobold, Scalps, 1, Fur, Giant, Rat, Pelt, Ear, Brownie, Leg, Gloves • SummonItem Enchanted Gloves Pattern #22588 |
| event\_say · 37 | e.message:findi("final task") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L38) \[seek out the stolen tome pages\] · Rivervale, Gorge, King, Xorbb, 4, unfortunately, pickpockets, councilmen, excavating, presented · request, directions, question |
| event\_say · 39 | e.message:findi("seek out the stolen tome pages") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L40) Dark, Reflection, adventuring, understand, necessary, partners, retrieve · warning, standing |
| event\_say · 41 | e.message:findi("cap") | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L42) Eldritch, Collective, 2, Grikbar, Kobold, Scalps, 1, Mountain, Lion, Pelt, Wolf, Meat, Cloth, Cap • SummonItem Enchanted Cap Pattern #22583 |
| event\_say · 45 | e.message:findi("bracer") | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L46) Bracers, Celebus, 1, Grikbar, Kobold, Scalps, Plague, Rat, Tail, Minotaur, Scalp, Cloth, Wristband, Bracer • SummonItem Enchanted Bracer Pattern #22584 |
| event\_trade · 54 | Ancient Tome Insert Page 1 #9116 + Ancient Tome Insert Page 2 #9117 + Ancient Tome Insert Page 3 #9118 + Ancient Tome Insert Page 4 #9119 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Xalirilan_Zarinokosalio.lua#L55) Guild, Collective, Upon, incantations, furthering, officials, studying, yourself · request, standing • SummonItem Spellbook of the Eldritch Initiate #9120 • Faction Eldritch Collective #245 10 • Faction Dark Reflection #238 -15 • Faction The Dead #239 -15 • Faction Gem Choppers #255 10 • Faction King Ak\`Anon #333 10 • AddEXP 25 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00428

**Zapho the Ancient** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Zapho_the_Ancient.lua)

NPC candidates 55151

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Zapho_the_Ancient.lua#L5) Zapho, Ancient, Realm, Heroes, Bertoxxulous, collection, illusions, recognize, creating, excuse · request, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00429

**Zenrel Ottonoggin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Zenrel_Ottonoggin.lua)

NPC candidates 55150

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akanon/Zenrel_Ottonoggin.lua#L5) Tinker's, News, World, Buy, everything, happening, ground, report, above · directions, trade · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

