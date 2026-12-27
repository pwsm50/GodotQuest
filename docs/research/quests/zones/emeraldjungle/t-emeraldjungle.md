# The Emerald Jungle · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Omakin the Stalker](#t00782) · [Scout Vyrak](#t00779) · [Scout Vyrak](#t00783) · [Spirit Sentinel](#t00784) · [Spirit Sentinel](#t00785) · [tainted gorilla](#t00781) · [The Spirit of Rage](#t00780)

## T00782

**Omakin the Stalker** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Omakin_the_Stalker.lua)

NPC candidates 94017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 20000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T00779

**Scout Vyrak** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/%23Scout_Vyrak.lua)

NPC candidates 94001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |
| event\_trade · 14 | Totem of the Gorilla #9038 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/%23Scout_Vyrak.lua#L15) Excellent, Judging, Shar, Vahl, perpetrated, extremely, continue, powerful, altered · variable • QuestReward Wrapped Gorilla Totem #9039 + Official Seal of the Khati Sha #9031 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00783

**Scout Vyrak** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Scout_Vyrak.lua)

NPC candidates 94001

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Scout_Vyrak.lua#L3) Shar, Vahl, Official, Seal, Khati, Sha, business, pleasure, waiting, assist, person · standing |
| event\_trade · 10 | Official Seal of the Khati Sha #9031 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Scout_Vyrak.lua#L11) Maybe, disturbance, corrupted, permitted, resembles, becoming · directions · variable • spawn2 #The\_Spirit\_of\_Rage · 94126, 0, 0, 4054, -690, -44, 0 • unique\_spawn #Scout\_Vyrak · 94015, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00784

**Spirit Sentinel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua)

NPC candidates 94052

**Inputs** · hail / continue what / walk the path of might / like the wasichu / find him / dark point ear / continue what I have started \| walk the path of might \| like the wasichu \| find him \| dark point ear / Heyokah / rub it out / city's demise / how it all began / Heyokah \| rub it out \| city's demise \| how it all began

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8>9 | player:GetFaction(NPC) \<= 3 → player:GetFactionValue(NPC) \>= 400 → e.message:findi("continue what") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L10) \[prepared to walk the path of might\] · However, Heyokah, happiness, important, grateful, patience, perceive · standing, question |
| event\_say · 7>8>11 | player:GetFaction(NPC) \<= 3 → player:GetFactionValue(NPC) \>= 400 → e.message:findi("walk the path of might") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L12) \[like the wasichu\] · Emerald, Jungle, spirituality, neutralize, sometimes, actually, draining · standing, question · variable |
| event\_say · 7>8>13 | player:GetFaction(NPC) \<= 3 → player:GetFactionValue(NPC) \>= 400 → e.message:findi("like the wasichu") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L14) \[find him\] · possesions, eliminate, bleeding, brothers, struggle · directions |
| event\_say · 7>8>15 | player:GetFaction(NPC) \<= 3 → player:GetFactionValue(NPC) \>= 400 → e.message:findi("find him") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L16) \[dark point ear\] · Brother, Friend, brother-friend, pointy-ears, underground, attracted, ambition |
| event\_say · 7>8>17 | player:GetFaction(NPC) \<= 3 → player:GetFactionValue(NPC) \>= 400 → e.message:findi("dark point ear") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L18) Although, cultivating, influential, incredibly, centuries, gathering · request, hunt, directions |
| event\_say · 7>20 | player:GetFaction(NPC) \<= 3 → e.message:findi("continue what I have started") or e.message:findi("walk the path of might") or e.message:findi("like the wasichu") or e.message:findi("find him") or e.message:findi("dark point ear") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L21) dedication, discuss, matters, cause, prove |
| event\_say · 7>23>24 | player:GetFaction(NPC) \<= 3 → player:GetFactionValue(NPC) \>= 500 → e.message:findi("Heyokah") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L25) \[rub it out\] · Path, Heyokah, Whether, Though, appearances, celebration, threatening, darkness, physical · question · variable |
| event\_say · 7>23>26 | player:GetFaction(NPC) \<= 3 → player:GetFactionValue(NPC) \>= 500 → e.message:findi("rub it out") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L27) \[city's demise\] · Removing, Heyokah, different, reversing, requires, scarring, universe · directions |
| event\_say · 7>23>28 | player:GetFaction(NPC) \<= 3 → player:GetFactionValue(NPC) \>= 500 → e.message:findi("city's demise") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L29) \[how it all began\] · Torsis, During, Tabien, Glaron, Without, encroachment, inspiration, understands, eventually, successful · standing |
| event\_say · 7>23>30 | player:GetFaction(NPC) \<= 3 → player:GetFactionValue(NPC) \>= 500 → e.message:findi("how it all began") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L31) Excellent, completed, evidence, memories, precious, booklet · request, directions • SummonCursorItem Ancient Journal #17805 |
| event\_say · 7>34 | player:GetFaction(NPC) \<= 3 → e.message:findi("Heyokah") or e.message:findi("rub it out") or e.message:findi("city's demise") or e.message:findi("how it all began") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L35) dedication, discuss, matters, cause, prove |
| event\_trade · 43 | player:GetFactionValue(NPC) \>= 300 and Sparkling Gem #1668 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L44) \[continue what you have started\] · continue, asunder, haven't, started, willing · question • Faction Truespirit #404 100 |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= 400 and Black Dire Pelt #1672 | [L47 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L47) \[Heyokah\] · Dire, Always, Heyokah, misguided, battered, overcame, painless, powerful · request, conflict • Faction Truespirit #404 100 • QuestReward Black Fur Boots #1678 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · 50 | player:GetFactionValue(NPC) \>= 500 and Completed Report #3599 | [L51 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L51) Ahhh, Hmmm, Rak, Ashiir's, King, King's, Torsis, Ghiosk, disappearance, rak'ashiir's, interesting, groundwork, direction · directions • Faction Truespirit #404 100 • QuestReward none · XP 75000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 56 | returned | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel.lua#L57) dedication, discuss, matters, cause, prove |

## T00785

**Spirit Sentinel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel_.lua)

NPC candidates 94013

**Inputs** · is lost / Spear of Fate / black hole / powerful shaman / cosmos / breach

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("is lost") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel_.lua#L5) \[Spear of Fate\] · Torsis, Today, However, Fear, Spear, Fate, individuals, faithless, legendary, sacrifice, spiritual · gratitude |
| event\_say · 6 | e.message:findi("Spear of Fate") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel_.lua#L7) \[black holes\] · Thalger, Heyokah, Norrath, Miragul, Wherever, Most, Arch, Necromancer, Torsis, experimented, constructed, destructive, haphazardly, discovered |
| event\_say · 8 | e.message:findi("black hole") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel_.lua#L9) \[powerful shaman\] · Miragul, Unfortunately, Miragul's, annihilation, everything, experiment, livelihood, northlands |
| event\_say · 10 | e.message:findi("powerful shaman") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel_.lua#L11) \[cosmos\] · Thalger, First, 45, Finally, fingernails, construct, materials, matriarch, sharpened |
| event\_say · 12 | e.message:findi("cosmos") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel_.lua#L13) \[breach\] · Miragul's, Even, Thalger, anti-existence, immediately, nothingness, volunteered, imposition · hunt |
| event\_say · 14 | e.message:findi("breach") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel_.lua#L15) Miragul's, Thalger's, Unfortunately, Thalger, Heyokah, abomination, singularity, existence, recovered, defeated · hunt, gratitude · variable |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 600 and Historic Article #18456 + Crusades of the High Scale #18457 + Head Housekeeper's Log #18458 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel_.lua#L23) Hmmm, High, Scale, Neh, Nak, Ashiir, Kirn, disappearance, speculation, afterwards, nak'ashiir, mentioned · request, directions • Faction Truespirit #404 100 |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 900 and Neh\`Ashiir's Diary #18459 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel_.lua#L26) Nak, Cazic, Thule, High, Scale, aftereffect, cazic-thule, foundation, abandoned, crumbling · directions • Faction Truespirit #404 1000 • QuestReward none · XP 75000 · coin 0c 0s 0g 0p |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= 1900 and Iksar Scale #1674 | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel_.lua#L30) \[is lost\] · Rak, Ashiir's, Kirn, Ashiir, construction, rak'ashiir's, destruction, initiation, rak'ashiir · conflict, question • Faction Truespirit #404 -2000 • QuestReward Spear of Fate #10651 · XP 75000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 35 | returned | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Spirit_Sentinel_.lua#L36) dedication, discuss, matters, cause, prove |

## T00781

**tainted gorilla** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/%23tainted_gorilla.lua)

NPC candidates 94007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_gorilla · 94008, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00780

**The Spirit of Rage** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/%23The_Spirit_of_Rage.lua)

NPC candidates 94126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roar", 1000 |
| event\_timer · 6 | e.timer == "roar" | [L9 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/%23The_Spirit_of_Rage.lua#L9) awakened, creature, massive, sleep, deep • stop\_timer "roar" • set\_timer "depop", 1800000 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_death\_complete · - | — | unique\_spawn Omakin\_the\_Stalker · 94017, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

