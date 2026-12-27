# The Emerald Jungle · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Omakin the Stalker](#q00935) · [Scout Vyrak](#q00932) · [Scout Vyrak](#q00936) · [Spirit Sentinel](#q00937) · [Spirit Sentinel](#q00938) · [tainted gorilla](#q00934) · [The Spirit of Rage](#q00933)

## Q00935

**Omakin the Stalker** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Omakin_the_Stalker.lua)

NPC candidates 94017

Source text matches [T00782](../../zones/emeraldjungle/t-emeraldjungle.md#t00782). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00932

**Scout Vyrak** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/%23Scout_Vyrak.lua)

NPC candidates 94001

Source text matches [T00779](../../zones/emeraldjungle/t-emeraldjungle.md#t00779). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00936

**Scout Vyrak** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Scout_Vyrak.lua)

NPC candidates 94001

**Inputs** · Hail

Source text matches [T00783](../../zones/emeraldjungle/t-emeraldjungle.md#t00783). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00937

**Spirit Sentinel** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel.lua)

NPC candidates 94052

**Inputs** · hail / continue what / walk the path of might / like the wasichu / find him / dark point ear / continue what I have started \| walk the path of might \| like the wasichu \| find him \| dark point ear / Heyokah / rub it out / city's demise / how it all began / Heyokah \| rub it out \| city's demise \| how it all began

Source text matches [T00784](../../zones/emeraldjungle/t-emeraldjungle.md#t00784). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00938

**Spirit Sentinel** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel_.lua)

NPC candidates 94013

**Inputs** · is lost / Spear of Fate / black hole / powerful shaman / cosmos / breach

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("is lost") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel_.lua#L5) \[Spear of Fate\] · Torsis, Today, However, Fear, Spear, Fate, individuals, faithless, legendary, sacrifice, spiritual · gratitude |
| event\_say · 6 | e.message:findi("Spear of Fate") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel_.lua#L7) \[black holes\] · Thalger, Heyokah, Norrath, Miragul, Wherever, Most, Arch, Necromancer, Torsis, experimented, constructed, destructive, haphazardly, discovered |
| event\_say · 8 | e.message:findi("black hole") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel_.lua#L9) \[powerful shaman\] · Miragul, Unfortunately, Miragul's, annihilation, everything, experiment, livelihood, northlands |
| event\_say · 10 | e.message:findi("powerful shaman") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel_.lua#L11) \[cosmos\] · Thalger, First, 45, Finally, fingernails, construct, materials, matriarch, sharpened |
| event\_say · 12 | e.message:findi("cosmos") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel_.lua#L13) \[breach\] · Miragul's, Even, Thalger, anti-existence, immediately, nothingness, volunteered, imposition · hunt |
| event\_say · 14 | e.message:findi("breach") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel_.lua#L15) Miragul's, Thalger's, Unfortunately, Thalger, Heyokah, abomination, singularity, existence, recovered, defeated · hunt, gratitude · variable |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 600 and Historic Article #18456 + Crusades of the High Scale #18457 + Head Housekeepers Log #18458 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel_.lua#L23) Hmmm, High, Scale, Neh, Nak, Ashiir, Kirn, disappearance, speculation, afterwards, nak'ashiir, mentioned · request, directions • Faction Truespirit #404 100 |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 900 and Neh\`Ashiirs Diary #18459 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel_.lua#L26) Nak, Cazic, Thule, High, Scale, aftereffect, cazic-thule, foundation, abandoned, crumbling · directions • Faction Truespirit #404 1000 • QuestReward none · XP 75000 · coin 0c 0s 0g 0p |
| event\_trade · 29 | player.Level \>= 46 and player:GetFactionValue(NPC) \>= 1900 and Iksar Scale #1674 | [L30 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel_.lua#L30) \[is lost\] · Rak, Ashiir's, Kirn, Ashiir, construction, rak'ashiir's, destruction, initiation, rak'ashiir · conflict, question • Faction Truespirit #404 -2000 • QuestReward Spear of Fate #10651 · XP 75000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 35 | returned | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/Spirit_Sentinel_.lua#L36) dedication, discuss, matters, cause, prove |

## Q00934

**tainted gorilla** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/%23tainted_gorilla.lua)

NPC candidates 94007

Source text matches [T00781](../../zones/emeraldjungle/t-emeraldjungle.md#t00781). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00933

**The Spirit of Rage** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/emeraldjungle/%23The_Spirit_of_Rage.lua)

NPC candidates 94126

Source text matches [T00780](../../zones/emeraldjungle/t-emeraldjungle.md#t00780). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

