# Icewell Keep · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#q05581) · [an Icewell Sentinel](#q05605) · [an Icewell Sentry](#q05606) · [Chamberlain Krystorf](#q05582) · [Coldain Outcast](#q05578) · [Coldain Outcast](#q05579) · [Coldain Outcast](#q05580) · [Councilor Amberfeld](#q05583) · [Councilor Coldember](#q05584) · [Councilor Darakor](#q05585) · [Councilor Darkfrost](#q05586) · [Councilor Deynekn](#q05587) · [Councilor Dirkins](#q05588) · [Councilor Glacierbane](#q05589) · [Councilor Icelok](#q05590) · [Councilor Icepike](#q05591) · [Councilor Juliah Lockheart](#q05592) · [Councilor Thubins](#q05593) · [Councilor Wintershade](#q05594) · [Dain Frostreaver IV](#q05577) · [Grand Huntsman Darral](#q05595) · [krystorf](#q05607) · [Loremaster Solstrin](#q05596) · [Royal Armorer Slade](#q05597) · [Royal Scribe Kaavin](#q05598) · [script init](#q05608) · [Seneschal Aldikar](#q05599) · [Sentinel Paxin](#q05600) · [Sentry Ellison](#q05601) · [Timer](#q05602) · [Watcher Devin](#q05603) · [Watcher Scots](#q05604)

## Q05581

**** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/129032.lua)

NPC candidates 129032

Source text matches [T05294](../../zones/thurgadinb/t-thurgadinb.md#t05294). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05605

**an Icewell Sentinel** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/an_Icewell_Sentinel.lua)

NPC candidates 129033

**Inputs** · hail

Source text matches [T05318](../../zones/thurgadinb/t-thurgadinb.md#t05318). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05606

**an Icewell Sentry** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/an_Icewell_Sentry.lua)

NPC candidates 129059, 129100

**Inputs** · hail

Source text matches [T05319](../../zones/thurgadinb/t-thurgadinb.md#t05319). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05582

**Chamberlain Krystorf** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Chamberlain_Krystorf.lua)

NPC candidates 129028

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Chamberlain_Krystorf.lua#L3) Thurgadin, Chamberlain, Krystorf, Dain, Icewell, Royal, Court, Seneschal, Aldikar, Sword, Shield, management, protecting, interests · greeting · variable |
| event\_trade · - | — | [L9 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Chamberlain_Krystorf.lua#L9) reasons, storage, accept, afraid, bounty |
| event\_trade · 11 | Giant Warrior Helmet #29062 + Giant Warrior Helmet #29062 + Giant Warrior Helmet #29062 + Giant Warrior Helmet #29062 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Chamberlain_Krystorf.lua#L12) Dain, Kael, Drakkel, efforts, pleased, tearing, allies, brave · gratitude · variable • Faction Dain Frostreaver IV #405 50 • Faction Coldain #406 50 • Faction King Tormax #429 -25 • QuestReward pool Coldain Velium Morning Star #30215 \| Coldain Velium Rapier #30219 \| Coldain Velium Short Sword #30212 \| Coldain Velium-Pick #30263 · XP 5000 · coin 0c 0s 0g math.random(20)p |
| event\_trade · 18 | Runed Coldain Prayer Shawl #1199 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Chamberlain_Krystorf.lua#L19) Dain, waiting, moment, shawl, call, show • QuestReward Runed Coldain Prayer Shawl #8895 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18>21 | Runed Coldain Prayer Shawl #1199 → not player:HasItem(17651) | QuestReward Empty Coldain Issue Kit #17651 |
| event\_trade · 18>24 | Runed Coldain Prayer Shawl #1199 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(129003) == false | unique\_spawn #Dain\_Frostreaver\_IV · 129003, 0, 0, 5, 769, 62, 130 |
| event\_trade · 27 | Runed Coldain Prayer Shawl #8895 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Chamberlain_Krystorf.lua#L28) Dain, previously, stated, show • QuestReward Runed Coldain Prayer Shawl #8895 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05578

**Coldain Outcast** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/129005.lua)

NPC candidates 129005

**Inputs** · hail / dishonor

Source text matches [T05291](../../zones/thurgadinb/t-thurgadinb.md#t05291). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05579

**Coldain Outcast** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/129006.lua)

NPC candidates 129006

**Inputs** · hail / tizmak

Source text matches [T05292](../../zones/thurgadinb/t-thurgadinb.md#t05292). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05580

**Coldain Outcast** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/129008.lua)

NPC candidates 129008

**Inputs** · hail

Source text matches [T05293](../../zones/thurgadinb/t-thurgadinb.md#t05293). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05583

**Councilor Amberfeld** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Amberfeld.lua)

NPC candidates 129073

**Inputs** · hail

Source text matches [T05296](../../zones/thurgadinb/t-thurgadinb.md#t05296). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05584

**Councilor Coldember** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Coldember.lua)

NPC candidates 129075

**Inputs** · hail

Source text matches [T05297](../../zones/thurgadinb/t-thurgadinb.md#t05297). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05585

**Councilor Darakor** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Darakor.lua)

NPC candidates 129043

**Inputs** · hail

Source text matches [T05298](../../zones/thurgadinb/t-thurgadinb.md#t05298). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05586

**Councilor Darkfrost** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Darkfrost.lua)

NPC candidates 129078

**Inputs** · hail

Source text matches [T05299](../../zones/thurgadinb/t-thurgadinb.md#t05299). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05587

**Councilor Deynekn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Deynekn.lua)

NPC candidates 129074

**Inputs** · hail

Source text matches [T05300](../../zones/thurgadinb/t-thurgadinb.md#t05300). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05588

**Councilor Dirkins** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Dirkins.lua)

NPC candidates 129077

**Inputs** · hail

Source text matches [T05301](../../zones/thurgadinb/t-thurgadinb.md#t05301). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05589

**Councilor Glacierbane** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Glacierbane.lua)

NPC candidates 129076

**Inputs** · hail

Source text matches [T05302](../../zones/thurgadinb/t-thurgadinb.md#t05302). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05590

**Councilor Icelok** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Icelok.lua)

NPC candidates 129038

**Inputs** · hail

Source text matches [T05303](../../zones/thurgadinb/t-thurgadinb.md#t05303). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05591

**Councilor Icepike** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Icepike.lua)

NPC candidates 129072

**Inputs** · hail

Source text matches [T05304](../../zones/thurgadinb/t-thurgadinb.md#t05304). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05592

**Councilor Juliah Lockheart** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Juliah_Lockheart.lua)

NPC candidates 129045

**Inputs** · hail

Source text matches [T05305](../../zones/thurgadinb/t-thurgadinb.md#t05305). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05593

**Councilor Thubins** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Thubins.lua)

NPC candidates 129080

**Inputs** · hail

Source text matches [T05306](../../zones/thurgadinb/t-thurgadinb.md#t05306). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05594

**Councilor Wintershade** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Councilor_Wintershade.lua)

NPC candidates 129079

**Inputs** · hail

Source text matches [T05307](../../zones/thurgadinb/t-thurgadinb.md#t05307). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05577

**Dain Frostreaver IV** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua)

NPC candidates 129003

**Inputs** · greetings and good fortune to you, honored dain frostreaver iv / accept / mission / factor / count on my help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("greetings and good fortune to you, honored dain frostreaver iv") → player:GetFaction(NPC) \>= 5 | [L4 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L4) chill, seems, spine, stare, down |
| event\_say · 2>5 | e.message:findi("greetings and good fortune to you, honored dain frostreaver iv") → player:GetFaction(NPC) \>= 3 | [L6 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L6) indicating, progress, pleased, smiles, head |
| event\_say · 2>7 | e.message:findi("greetings and good fortune to you, honored dain frostreaver iv") → otherwise | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L8) Greetin's, Chamberlain, Krystorf, King, challenge, dangerous, performed, fortune, welcome · greeting, question · variable • DoAnim 48 |
| event\_say · 11>12 | e.message:findi("accept") → player:GetFaction(NPC) \< 3 | [L13 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L13) Something, King, Tormax, Tormax's, Dain, Frostreaver, Third, Kael, Drakkel, Therefore, Kill, assassinating, companions, unleashed · request, hunt · variable |
| event\_say · 15>16 | e.message:findi("mission") → player:GetFaction(NPC) \< 3 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L17) \[factor\] · General, Bragmur, Gnomes, Antonica, Brell, Bristlebane, Iceclad, reinforcements, ancestors, important, diplomat, equipped · request |
| event\_say · 19>20 | e.message:findi("factor") → player:GetFaction(NPC) \< 3 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L21) General, Kromrif, Brell, efforts, gnomish, allies, ambush, assist · variable |
| event\_say · 23 | e.message:findi("count on my help") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L24) Several, Yesterwinter, Gather, Sentry, Badian, Brell, assembling, including, parchment, penetrate, greatest · request · variable • SummonCursorItem Declaration of War #1567 |
| event\_trade · 32 | Coldain Standard Issue Kit #8886 or Approved Issue Kit #8898 | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L33) \[mission\] · Excellent, General, Bragmur, Iceclad, Thurgadin, Giants, successfully, artisans, against, forward, mission · variable • QuestReward Approved Issue Kit #8898 + Expedition Orders #8897 |
| event\_trade · 35 | Runed Coldain Prayer Shawl #1199 or Runed Coldain Prayer Shawl #8895 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L36) Armory, Kromzek, Field, Plate, Loremaster, Solstrin, Hall, Ancestors, Standard, Issue, Kit, completed, execution, overtaxed · request · variable • QuestReward Runed Coldain Prayer Shawl #8895 + Royal Coldain Orders #8896 |
| event\_trade · 38 | Dirk of the Dain #1465 | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L39) Kromrif, anticipated, retaliation, dissention, population, outlander · conflict, question · variable • QuestReward Dirk of the Dain #1465 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 41 | King Tormax's Head #30516 |  |
| event\_trade · 41>42 | King Tormax's Head #30516 → player:GetFaction(NPC) \<= 2 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L43) Coldain, Tri-plated, Golden, Hackle, Hammer, Its, invaluable, glorious, people's, powerful, history · request · variable • [L44 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L44) Heros, Coldain, Kingdom, King, Tormax, celebration, companions, unfilled, tankard, forth · variable • Faction Dain Frostreaver IV #405 100 • Faction Coldain #406 100 • Faction King Tormax #429 -50 • QuestReward Tri-Plated Golden Hackle Hammer #30502 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 50 | Ring of Dain Frostreaver IV #30385 |  |
| event\_trade · 50>51 | Ring of Dain Frostreaver IV #30385 → player:GetFaction(NPC) \<= 1 | [L52 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L52) Colin, Dain, Accept, selflessly, gratitude, sacrifice, blessing, changed · variable • QuestReward Protection of the Dain #1747 + Ring of Dain Frostreaver IV #30385 |
| event\_trade · 55 | Box of the Guilty #1500 + Velium Coldain Insignia Ring #30164 | [L56 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/%23Dain_Frostreaver_IV.lua#L56) Thurgadin, Coldain, Hero's, Ring, Until, Brell, interested, assisting, gratitude, against, further · directions · variable • QuestReward Dirk of the Dain #1465 + Coldain Hero's Insignia Ring #30369 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05595

**Grand Huntsman Darral** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Grand_Huntsman_Darral.lua)

NPC candidates 129022

**Inputs** · hail

Source text matches [T05308](../../zones/thurgadinb/t-thurgadinb.md#t05308). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05607

**krystorf** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/encounters/krystorf.lua)

NPC candidates 129028, 129098, 129097

Source text matches [T05320](../../zones/thurgadinb/t-thurgadinb.md#t05320). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05596

**Loremaster Solstrin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Loremaster_Solstrin.lua)

NPC candidates 129054

**Inputs** · hail / heroes / nicmar / dain frostreaver i / dain frostreaver ii / dain frostreaver iii / sacred tomb / working with gemstone / issue kit

Source text matches [T05309](../../zones/thurgadinb/t-thurgadinb.md#t05309). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05597

**Royal Armorer Slade** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Royal_Armorer_Slade.lua)

NPC candidates 129004

**Inputs** · hail / service

Source text matches [T05310](../../zones/thurgadinb/t-thurgadinb.md#t05310). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05598

**Royal Scribe Kaavin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Royal_Scribe_Kaavin.lua)

NPC candidates 129021

**Inputs** · hail

Source text matches [T05311](../../zones/thurgadinb/t-thurgadinb.md#t05311). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05608

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/script_init.lua)

Source text matches [T05321](../../zones/thurgadinb/t-thurgadinb.md#t05321). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05599

**Seneschal Aldikar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Seneschal_Aldikar.lua)

NPC candidates 129000

**Inputs** · hail / accept this task

Source text matches [T05312](../../zones/thurgadinb/t-thurgadinb.md#t05312). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05600

**Sentinel Paxin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Sentinel_Paxin.lua)

NPC candidates 129089

**Inputs** · hail / door / beyond

Source text matches [T05313](../../zones/thurgadinb/t-thurgadinb.md#t05313). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05601

**Sentry Ellison** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Sentry_Ellison.lua)

NPC candidates 129001

**Inputs** · hail

Source text matches [T05314](../../zones/thurgadinb/t-thurgadinb.md#t05314). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05602

**Timer** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Timer.lua)

NPC candidates 129010

Source text matches [T05315](../../zones/thurgadinb/t-thurgadinb.md#t05315). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05603

**Watcher Devin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Watcher_Devin.lua)

NPC candidates 129088

**Inputs** · hail / hall / loremaster

Source text matches [T05316](../../zones/thurgadinb/t-thurgadinb.md#t05316). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05604

**Watcher Scots** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/thurgadinb/Watcher_Scots.lua)

NPC candidates 129087

**Inputs** · hail

Source text matches [T05317](../../zones/thurgadinb/t-thurgadinb.md#t05317). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

