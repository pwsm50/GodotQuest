# The Emerald Jungle · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a soulsipper](#i01458) · [Scout Vyrak](#i01454) · [Spirit Sentinel](#i01455) · [Spirit Sentinel](#i01456) · [tainted gorilla](#i01453) · [tainted gorilla](#i01459) · [The Spirit of Rage](#i01457)

## I01458

**a soulsipper** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/a_soulsipper.lua)

NPC candidates 94027, 94054, 94032, 94067, 94018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5788) → math.random(100) \<= 30 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/a_soulsipper.lua#L9) impression, pattern, perfect, search, bags · directions |

## I01454

**Scout Vyrak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Scout_Vyrak.lua)

NPC candidates 94119

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Scout_Vyrak.lua#L9) Shar, Vahl, Official, Seal, Khati, Sha, business, pleasure, waiting, assist, person · standing |
| event\_trade · 15 | Official Seal of the Khati Sha #9031 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Scout_Vyrak.lua#L16) Maybe, disturbance, corrupted, permitted, resembles, becoming · directions · variable • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Scout_Vyrak.lua#L17) Destroy, Shar, Vahl, implement, befouled, retrieve, spirit's, current · request, hunt • [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Scout_Vyrak.lua#L18) awakened, creature, massive, sleep, deep • spawn2 #The\_Spirit\_of\_Rage · 94126, 0, 0, 4162, 1443, -45, 0 |
| event\_trade · 20 | Totem of the Gorilla #9038 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Scout_Vyrak.lua#L21) Excellent, Judging, Shar, Vahl, perpetrated, extremely, continue, powerful, altered · variable • SummonItem Official Seal of the Khati Sha #9031 • SummonItem Wrapped Gorilla Totem #9039 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01455

**Spirit Sentinel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua)

NPC candidates 94052

**Inputs** · continue what I have started / walk the path of might / like the wasichu / find him / dark point ear / continue what I have started \| walk the path of might \| like the wasichu \| find him \| dark point ear / Heyokah / rub it out / city's demise / how it all began / Heyokah \| rub it out \| city's demise \| how it all began

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4>5 | player:GetFaction(NPC) \<= 3 → player:GetCharacterFactionLevel(404) \>= 500 → e.message:findi("continue what I have started") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L6) \[prepared to walk the path of might\] · However, Heyokah, happiness, important, grateful, patience, perceive · standing, question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L6) prepared, path, walk |
| event\_say · 3>4>7 | player:GetFaction(NPC) \<= 3 → player:GetCharacterFactionLevel(404) \>= 500 → e.message:findi("walk the path of might") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L8) \[like the wasichu\] · Emerald, Jungle, spirituality, neutralize, sometimes, actually, draining · standing, question · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L8) wasichu |
| event\_say · 3>4>9 | player:GetFaction(NPC) \<= 3 → player:GetCharacterFactionLevel(404) \>= 500 → e.message:findi("like the wasichu") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L10) \[find him\] · possesions, eliminate, bleeding, brothers, struggle · directions · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L10) directions |
| event\_say · 3>4>11 | player:GetFaction(NPC) \<= 3 → player:GetCharacterFactionLevel(404) \>= 500 → e.message:findi("find him") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L12) \[dark point ear\] · Brother, Friend, brother-friend, pointy-ears, underground, attracted, ambition · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L12) point, dark |
| event\_say · 3>4>13 | player:GetFaction(NPC) \<= 3 → player:GetCharacterFactionLevel(404) \>= 500 → e.message:findi("dark point ear") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L14) Although, cultivating, influential, incredibly, centuries, gathering · request, hunt, directions |
| event\_say · 3>16 | player:GetFaction(NPC) \<= 3 → e.message:findi("continue what I have started") or e.message:findi("walk the path of might") or e.message:findi("like the wasichu") or e.message:findi("find him") or e.message:findi("dark point ear") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L17) dedication, discuss, matters, cause, prove |
| event\_say · 3>19>20 | player:GetFaction(NPC) \<= 3 → player:GetCharacterFactionLevel(404) \>= 600 → e.message:findi("Heyokah") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L21) \[rub it out\] · Path, Heyokah, Whether, Though, appearances, celebration, threatening, darkness, physical · question · variable • [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L21) See source |
| event\_say · 3>19>22 | player:GetFaction(NPC) \<= 3 → player:GetCharacterFactionLevel(404) \>= 600 → e.message:findi("rub it out") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L23) \[city's demise\] · Removing, Heyokah, different, reversing, requires, scarring, universe · directions · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L23) city's, demise |
| event\_say · 3>19>24 | player:GetFaction(NPC) \<= 3 → player:GetCharacterFactionLevel(404) \>= 600 → e.message:findi("city's demise") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L25) \[how it all began\] · Torsis, During, Tabien, Glaron, Without, encroachment, inspiration, understands, eventually, successful · standing · variable • [L25 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L25) began |
| event\_say · 3>19>26 | player:GetFaction(NPC) \<= 3 → player:GetCharacterFactionLevel(404) \>= 600 → e.message:findi("how it all began") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L27) Excellent, completed, evidence, memories, precious, booklet · request, directions • SummonItem Ancient Journal #17805 |
| event\_say · 3>30 | player:GetFaction(NPC) \<= 3 → e.message:findi("Heyokah") or e.message:findi("rub it out") or e.message:findi("city's demise") or e.message:findi("how it all began") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L31) dedication, discuss, matters, cause, prove |
| event\_trade · 39>40 | player:GetFaction(NPC) \<= 3 → Sparkling Gem #1668 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L41) \[continue what i have started continue what you have started\] · continue, asunder, haven't, started, willing · question · variable • [L41 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L41) continue, started • Faction Truespirit #404 150 |
| event\_trade · 39>43 | player:GetFaction(NPC) \<= 3 → Black Dire Pelt #1672 | [L44 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L44) \[Heyokah\] · Dire, Always, Heyokah, misguided, battered, overcame, painless, powerful · request, conflict · variable • [L44 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L44) Heyokah • QuestReward Black Fur Boots #1678 · XP 50000 · coin 0c 0s 0g 0p • Faction Truespirit #404 50 |
| event\_trade · 39>47 | player:GetFaction(NPC) \<= 3 → Completed Report #3599 | [L48 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel.lua#L48) Ahhh, Hmmm, Rak, Ashiir's, King, King's, Torsis, Ghiosk, disappearance, rak'ashiir's, interesting, groundwork, direction · directions • Faction Truespirit #404 100 • QuestReward none · XP 75000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01456

**Spirit Sentinel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua)

NPC candidates 94141

**Inputs** · hail / is lost / Spear of Fate / black holes / powerful shaman / cosmos / breach

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L5) greeting · variable |
| event\_say · 6 | e.message:findi("is lost") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L7) \[Spear of Fate\] · Torsis, Today, However, Fear, Spear, Fate, individuals, faithless, legendary, sacrifice, spiritual · gratitude · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L7) Spear, Fate |
| event\_say · 8 | e.message:findi("Spear of Fate") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L9) \[black holes\] · Thalger, Heyokah, Norrath, Miragul, Wherever, Most, Arch, Necromancer, Torsis, experimented, constructed, destructive, haphazardly, discovered · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L9) black, holes |
| event\_say · 10 | e.message:findi("black holes") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L11) \[powerful shaman\] · Miragul, Unfortunately, Miragul's, annihilation, everything, experiment, livelihood, northlands · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L11) powerful, shaman |
| event\_say · 12 | e.message:findi("powerful shaman") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L13) \[cosmos\] · Thalger, First, 45, Finally, fingernails, construct, materials, matriarch, sharpened · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L13) cosmos |
| event\_say · 14 | e.message:findi("cosmos") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L15) \[breach\] · Miragul's, Even, Thalger, anti-existence, immediately, nothingness, volunteered, imposition · hunt · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L15) breach |
| event\_say · 16 | e.message:findi("breach") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L17) Miragul's, Thalger's, Unfortunately, Thalger, abomination, singularity, existence, recovered, defeated · hunt • delete\_global "ShmEpic1" |
| event\_trade · 24 | Iksar Scale #1674 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L25) \[is lost\] · Rak, Ashiir's, Kirn, Ashiir, construction, rak'ashiir's, destruction, initiation, rak'ashiir · conflict, question · variable • [L25 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L25) lost • Faction Truespirit #404 -2000 • QuestReward Spear of Fate #10651 · XP 350000 · coin 0c 0s 0g 0p |
| event\_trade · 28 | player:GetFaction(NPC) \< 3 and Historic Article #18456 + Crusades of the High Scale #18457 + Head Housekeeper's Log #18458 | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L29) Hmmm, High, Scale, Neh, Nak, Ashiir, Kirn, disappearance, speculation, afterwards, nak'ashiir, mentioned · request, directions • Faction Truespirit #404 50 • QuestReward none · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 32 | player:GetFaction(NPC) \< 3 and Neh\`Ashiir's Diary #18459 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/Spirit_Sentinel_.lua#L33) Nak, Cazic, Thule, High, Scale, aftereffect, cazic-thule, foundation, abandoned, crumbling · directions • Faction Truespirit #404 50 • QuestReward none · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01453

**tainted gorilla** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/%2523tainted_gorilla.lua)

NPC candidates 94125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_gorilla · 94140, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I01459

**tainted gorilla** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/tainted_gorilla.lua)

NPC candidates 94123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_gorilla · 94140, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I01457

**The Spirit of Rage** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/The_Spirit_of_Rage.lua)

NPC candidates 94126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/emeraldjungle/The_Spirit_of_Rage.lua#L7) Omakin, Stalker, Its, expression, adventure, creature, produced, motions · standing |

