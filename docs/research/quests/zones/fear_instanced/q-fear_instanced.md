# Plane of Fear (Instanced) · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a boogeyman](#q01067) · [a broken golem](#q01068) · [a decrepit warder](#q01069) · [a dracoliche](#q01070) · [a fetid fiend](#q01071) · [a frightfinger](#q01072) · [a glare lord](#q01073) · [a gorgon](#q01074) · [a nightmare](#q01075) · [a phantasm](#q01076) · [a samhain](#q01077) · [a scareling](#q01078) · [a shiverback](#q01079) · [a spinechiller spider](#q01080) · [a tentacle tormentor](#q01081) · [a turmoil toad](#q01082) · [a worry wraith](#q01083) · [Amygdalan knight](#q01059) · [Amygdalan warrior](#q01060) · [Cazic Thule](#q01061) · [Dread](#q01062) · [Fright](#q01063) · [Irak Altil](#q01064) · [phoboplasm](#q01084) · [Terror](#q01065) · [Wraith of a Shissar](#q01066)

## Q01067

**a boogeyman** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_boogeyman.lua)

NPC candidates 72036

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_boogeyman.lua#L3) Cazic, Thule, cazic-thule |

## Q01068

**a broken golem** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_broken_golem.lua)

NPC candidates 72074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Golem Sprocket #14319 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_broken_golem.lua#L5) Error, Malfunction, Destroy · hunt • [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_broken_golem.lua#L6) always, worst · request · variable • spawn2 an\_enraged\_golem · 72106, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## Q01069

**a decrepit warder** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_decrepit_warder.lua)

NPC candidates 72103

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_decrepit_warder.lua#L3) Cazic, Thule, cazic-thule |

## Q01070

**a dracoliche** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_dracoliche.lua)

NPC candidates 72090, 72690

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_dracoliche.lua#L3) Cazic, Thule, cazic-thule |

## Q01071

**a fetid fiend** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_fetid_fiend.lua)

NPC candidates 72065, 72001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_fetid_fiend.lua#L3) Cazic, Thule, cazic-thule |

## Q01072

**a frightfinger** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_frightfinger.lua)

NPC candidates 72081

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_frightfinger.lua#L3) Cazic, Thule, cazic-thule |

## Q01073

**a glare lord** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_glare_lord.lua)

NPC candidates 72076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_glare_lord.lua#L3) Cazic, Thule, cazic-thule |

## Q01074

**a gorgon** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_gorgon.lua)

NPC candidates 72031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_gorgon.lua#L3) Cazic, Thule, cazic-thule |

## Q01075

**a nightmare** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_nightmare.lua)

NPC candidates 72198

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_nightmare.lua#L3) Cazic, Thule, cazic-thule |

## Q01076

**a phantasm** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_phantasm.lua)

NPC candidates 72102

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_phantasm.lua#L3) Cazic, Thule, cazic-thule |

## Q01077

**a samhain** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_samhain.lua)

NPC candidates 72052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_samhain.lua#L3) Cazic, Thule, cazic-thule |

## Q01078

**a scareling** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_scareling.lua)

NPC candidates 72094

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_scareling.lua#L3) Cazic, Thule, cazic-thule |

## Q01079

**a shiverback** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_shiverback.lua)

NPC candidates 72067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_shiverback.lua#L3) Cazic, Thule, cazic-thule |

## Q01080

**a spinechiller spider** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_spinechiller_spider.lua)

NPC candidates 72058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_spinechiller_spider.lua#L3) Cazic, Thule, cazic-thule |

## Q01081

**a tentacle tormentor** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_tentacle_tormentor.lua)

NPC candidates 72061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_tentacle_tormentor.lua#L3) Cazic, Thule, cazic-thule |

## Q01082

**a turmoil toad** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_turmoil_toad.lua)

NPC candidates 72055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_turmoil_toad.lua#L3) Cazic, Thule, cazic-thule |

## Q01083

**a worry wraith** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_worry_wraith.lua)

NPC candidates 72022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/a_worry_wraith.lua#L3) Cazic, Thule, cazic-thule |

## Q01059

**Amygdalan knight** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Amygdalan_knight.lua)

NPC candidates 72029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Amygdalan_knight.lua#L3) Cazic, Thule, cazic-thule |

## Q01060

**Amygdalan warrior** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Amygdalan_warrior.lua)

NPC candidates 72015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Amygdalan_warrior.lua#L3) Cazic, Thule, cazic-thule |

## Q01061

**Cazic Thule** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua)

NPC candidates 72003, 72600

**Inputs** · gandan has failed in his task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Shout", 600000 |
| event\_say · 10 | e.message:findi("gandan has failed in his task") | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua#L11) becoming, pressure, thoughts, dropped, explode • SummonCursorItem Flayed Skin Tome #18898 |
| event\_trade · 18 | Satchel of Cazic-Thule #8226 + Flayed Skin Tome #18898 + Flayed Skin Tome #18899 | [L19 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua#L19) Cazic, Thule, flowing, inflict, pleased, weapons, amount • QuestReward Whistling Fists #7836 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_combat · 26 | e.joined | [L28 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua#L28) Denizens, Fear, commands, master, forth • call\_zone\_to\_assist call\_zone\_to\_assist NPC, player • stop\_timer "Shout" • set\_timer "come", 300000 |
| event\_combat · 32 | otherwise | stop\_timer "come" • set\_timer "Shout", 600000 |
| event\_timer · 39 | e.timer == "Shout" and eq.get\_entity\_list().ClientList ~= nil | [L40 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua#L40) Beware, infidels, fright, terror, dread, minds · warning • send\_signal\_to\_all\_npc\_in\_zone send\_signal\_to\_all\_npc\_in\_zone 1, {72078,72074,72012} |
| event\_timer · 44 | e.timer == "come" | [L45 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua#L45) Denizens, Fear, commands, master, forth • call\_zone\_to\_assist call\_zone\_to\_assist NPC, player |
| event\_timer · 47 | e.timer == "RepopZone" | stop\_timer "RepopZone" |
| event\_death\_complete · - | — | stop\_timer "come" |
| call\_zone\_to\_assist · 65>67>69>75 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] == nil → npc.valid → otherwise | MoveTo e\_self.X, e\_self.Y, e\_self.Z, 0, false |
| call\_zone\_to\_assist · 65>67>69>78 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] == nil → npc.valid → show\_debug | [L78 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua#L78) adding, npcid, valid, hate · variable |
| call\_zone\_to\_assist · 65>67>79>80 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] == nil → otherwise → show\_debug | [L80 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua#L80) invalid, unable, npcid, hate · variable |
| call\_zone\_to\_assist · 65>82>83 | npc\_list ~= nil → otherwise → show\_debug | [L83 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua#L83) excluded, adding, npcid, hate · variable |
| send\_signal\_to\_all\_npc\_in\_zone · - | — | Set Set exclude\_table |
| send\_signal\_to\_all\_npc\_in\_zone · 101>103>105>106 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] == nil and signal\_sent\_to\[npc.NPCTypeID\] == nil → npc.valid → show\_debug | [L106 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua#L106) signal, npcid, sent · variable |
| send\_signal\_to\_all\_npc\_in\_zone · 101>103>105 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] == nil and signal\_sent\_to\[npc.NPCTypeID\] == nil → npc.valid | signal npc.NPCTypeID, signal\_to\_send |
| send\_signal\_to\_all\_npc\_in\_zone · 101>112>113 | npc\_list ~= nil → signal\_sent\_to\[npc.NPCTypeID\] == true → show\_debug | [L113 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua#L113) already, signal, npcid, sent · variable |
| send\_signal\_to\_all\_npc\_in\_zone · 101>114>115 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] == true → show\_debug | [L115 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Cazic_Thule.lua#L115) excluded, signal, npcid, sent · variable |

## Q01062

**Dread** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Dread.lua)

NPC candidates 72000, 72602

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Dread.lua#L5) Cazic, Thule, cazic-thule |
| event\_death\_complete · 10>11 | eq.is\_the\_ruins\_of\_kunark\_enabled() → math.random(100) \> 24 | spawn2 Iksar\_broodling · 72105, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## Q01063

**Fright** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Fright.lua)

NPC candidates 72004, 72601

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Fright.lua#L5) Cazic, Thule, cazic-thule |
| event\_death\_complete · 10>11 | eq.is\_the\_ruins\_of\_kunark\_enabled() → math.random(100) \> 24 | spawn2 Iksar\_broodling · 72105, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## Q01064

**Irak Altil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Irak_Altil.lua)

NPC candidates 72078

**Inputs** · Hail / what are you mumbling about / disgraced / duties / sword / shield / breastplate / cleansed

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Irak_Altil.lua#L7) continues, cracked, staring, rictus, dried |
| event\_say · 9 | e.message:findi("what are you mumbling about") | [L10 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Irak_Altil.lua#L10) Fallen, Left, Twisted, eyesockets, disgraced, stripped, towards, failed |
| event\_say · 12 | e.message:findi("disgraced") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Irak_Altil.lua#L13) Disgrace, brethren, failing, duties, soul |
| event\_say · 15 | e.message:findi("duties") | [L16 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Irak_Altil.lua#L16) Sword, Twisted, Innoruuks, breastplate, retrieved, breathes, cleansed, skeletal |
| event\_say · 18 | e.message:findi("sword") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Irak_Altil.lua#L19) Hands, brother, twisted, living, longer |
| event\_say · 21 | e.message:findi("shield") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Irak_Altil.lua#L22) Earthly, Keeping, brothers, children, sisters, stand, dark |
| event\_say · 24 | e.message:findi("breastplate") | [L25 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Irak_Altil.lua#L25) Upon, Painful, corruption, unearthly, festers, gleams, hatred |
| event\_say · 27 | e.message:findi("cleansed") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Irak_Altil.lua#L28) Light, breastplate, separately, artifacts, atonement, cleansed |
| event\_trade · 35 | player.Level \>= 46 and Mark of Atonement #29010 + Fiery Avenger #11050 | [L36 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Irak_Altil.lua#L36) Remember, selflessness, strengthened, corruption, sacrificed, cleansing • QuestReward Fiery Defender #10099 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01084

**phoboplasm** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/phoboplasm.lua)

NPC candidates 72082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/phoboplasm.lua#L3) Cazic, Thule, cazic-thule |
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 12 | e.timer == "pick\_up" | [L14 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/phoboplasm.lua#L14) corrosive, discarded, absorbs, body, item |

## Q01065

**Terror** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Terror.lua)

NPC candidates 72002, 72604

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Terror.lua#L5) Cazic, Thule, cazic-thule |
| event\_death\_complete · 10>11 | eq.is\_the\_ruins\_of\_kunark\_enabled() → math.random(100) \> 24 | spawn2 Iksar\_broodling · 72105, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## Q01066

**Wraith of a Shissar** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Wraith_of_a_Shissar.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fear_instanced/Wraith_of_a_Shissar.lua#L3) Cazic, Thule, cazic-thule |

