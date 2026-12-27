# Erudin Palace · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Agryn Moonfield](#q00990) · [Akbaq Salid](#q00991) · [Chief Adair](#q00992) · [Ghanlin Skyphire](#q00993) · [Josper Kenshed](#q00994) · [Lanken Rjarn](#q00995) · [Mairee Silentone](#q00996) · [Markus Jaevins](#q00997) · [Nikina Sparlek](#q00998) · [Nolusia Finharn](#q00999) · [Raskena Djor](#q01000) · [Sentinel Balthar](#q01001) · [Sentinel Charin](#q01002) · [Sentinel Cholis](#q01003) · [Sentinel Colm](#q01004) · [Sentinel Corin](#q01005) · [Sentinel Dadil](#q01006) · [Sentinel Desde](#q01007) · [Sentinel Edan](#q01008) · [Sentinel Golas](#q01009) · [Sentinel Hylin](#q01010) · [Sentinel Jeast](#q01011) · [Sentinel Knox](#q01012) · [Sentinel Laphis](#q01013) · [Sentinel Lixen](#q01014) · [Sentinel Nolbain](#q01015) · [Sentinel Ogen](#q01016) · [Sentinel Phis](#q01017) · [Sentinel Rysin](#q01018) · [Sentinel Thron](#q01019) · [Sentinel Tigonus](#q01020) · [Sentinel Vanil](#q01021) · [Sentinel Wren](#q01022) · [Shondo Billin](#q01023) · [Slansin](#q01024) · [Sothure Gemcutter](#q01025) · [Sparlus Penfold](#q01026) · [Toresian Fhabel](#q01027) · [Trilani Parlone](#q01028) · [Vasile Jahnir](#q01029) · [Warden Lius](#q01030)

## Q00990

**Agryn Moonfield** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Agryn_Moonfield.lua)

NPC candidates 23065

**Inputs** · hail / guild coin / vasty deep water

Source text matches [T00837](../../zones/erudnint/t-erudnint.md#t00837). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00991

**Akbaq Salid** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Akbaq_Salid.lua)

NPC candidates 23077

**Inputs** · hail / sample / other / ancient snake

Source text matches [T00838](../../zones/erudnint/t-erudnint.md#t00838). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00992

**Chief Adair** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Chief_Adair.lua)

NPC candidates 23053

**Inputs** · hail

Source text matches [T00839](../../zones/erudnint/t-erudnint.md#t00839). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00993

**Ghanlin Skyphire** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Ghanlin_Skyphire.lua)

NPC candidates 23042

Source text matches [T00840](../../zones/erudnint/t-erudnint.md#t00840). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00994

**Josper Kenshed** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Josper_Kenshed.lua)

NPC candidates 23072

**Inputs** · hail / servant of wizardry / collect component \| special matter / collect component / special matter

Source text matches [T00841](../../zones/erudnint/t-erudnint.md#t00841). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00995

**Lanken Rjarn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Lanken_Rjarn.lua)

NPC candidates 23034

**Inputs** · hail / problem

Source text matches [T00842](../../zones/erudnint/t-erudnint.md#t00842). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00996

**Mairee Silentone** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Mairee_Silentone.lua)

NPC candidates 23019

**Inputs** · ancient hammer

Source text matches [T00843](../../zones/erudnint/t-erudnint.md#t00843). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00997

**Markus Jaevins** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Markus_Jaevins.lua)

NPC candidates 23037

**Inputs** · hail / crime / heretic / prisoner / purged / escaped

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Markus_Jaevins.lua#L3) Erudin, overseer, address, manner, proper, city · greeting |
| event\_say · 4 | e.message:findi("crime") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Markus_Jaevins.lua#L5) \[heretics\] · Erudin, Actually, Most, Erudite, non-erudite, committed, defective, heretics, inferior |
| event\_say · 6 | e.message:findi("heretic") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Markus_Jaevins.lua#L7) \[prisoner\] · Erudites, necromancy, magicians, heretics, prisoner, snooping |
| event\_say · 8 | e.message:findi("prisoner") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Markus_Jaevins.lua#L9) \[purged\] · Jail, Master, Lius, memorizing, heretic's, finally, heretic, infidel · request, directions, question |
| event\_say · 10 | e.message:findi("purged") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Markus_Jaevins.lua#L11) Through, Erudite, Cleansers, accused's, cleansed, assured, magical, organs |
| event\_say · 12 | e.message:findi("escaped") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Markus_Jaevins.lua#L13) Escaped, sentinels, release, proof, body, evil · request, directions |
| event\_trade · 20 | A tattered note #18728 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Markus_Jaevins.lua#L21) Nowhere, Norrath, Gatecallers, Remember, Gatecaller, Vasile, summoning, interest, training, greater, welcome · directions, greeting • Faction Gate Callers #254 100 • Faction High Guard of Erudin #267 15 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • QuestReward Old Torn Robe\* #13548 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Bones #13127 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Markus_Jaevins.lua#L28) knighted, young, fine, keep, work • Faction Gate Callers #254 25 • Faction High Guard of Erudin #267 3 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -3 • QuestReward none · XP 500 · coin 0c math.random(5)s 0g 0p |
| event\_trade · 35 | Bones #13128 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Markus_Jaevins.lua#L36) knighted, young, fine, keep, work • Faction Gate Callers #254 50 • Faction High Guard of Erudin #267 7 • Faction High Council of Erudin #266 5 • Faction Heretics #265 -7 • QuestReward none · XP 500 · coin 0c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00998

**Nikina Sparlek** · trade, say, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Nikina_Sparlek.lua)

NPC candidates 23033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00999

**Nolusia Finharn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Nolusia_Finharn.lua)

NPC candidates 23000

**Inputs** · hail / visitor \| moodoro / citizen / prexus / quellious

Source text matches [T00845](../../zones/erudnint/t-erudnint.md#t00845). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01000

**Raskena Djor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Raskena_Djor.lua)

NPC candidates 23041

**Inputs** · hail / ghanlin / gather

Source text matches [T00846](../../zones/erudnint/t-erudnint.md#t00846). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01001

**Sentinel Balthar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Balthar.lua)

NPC candidates 23025

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00847](../../zones/erudnint/t-erudnint.md#t00847). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01002

**Sentinel Charin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Charin.lua)

NPC candidates 23043

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00848](../../zones/erudnint/t-erudnint.md#t00848). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01003

**Sentinel Cholis** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Cholis.lua)

NPC candidates 23057

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00849](../../zones/erudnint/t-erudnint.md#t00849). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01004

**Sentinel Colm** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Colm.lua)

NPC candidates 23061

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00850](../../zones/erudnint/t-erudnint.md#t00850). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01005

**Sentinel Corin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Corin.lua)

NPC candidates 23070

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00851](../../zones/erudnint/t-erudnint.md#t00851). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01006

**Sentinel Dadil** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Dadil.lua)

NPC candidates 23039

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00852](../../zones/erudnint/t-erudnint.md#t00852). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01007

**Sentinel Desde** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Desde.lua)

NPC candidates 23026

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00853](../../zones/erudnint/t-erudnint.md#t00853). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01008

**Sentinel Edan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Edan.lua)

NPC candidates 23035

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00854](../../zones/erudnint/t-erudnint.md#t00854). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01009

**Sentinel Golas** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Golas.lua)

NPC candidates 23044

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00855](../../zones/erudnint/t-erudnint.md#t00855). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01010

**Sentinel Hylin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Hylin.lua)

NPC candidates 23023

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00856](../../zones/erudnint/t-erudnint.md#t00856). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01011

**Sentinel Jeast** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Jeast.lua)

NPC candidates 23031

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00857](../../zones/erudnint/t-erudnint.md#t00857). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01012

**Sentinel Knox** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Knox.lua)

NPC candidates 23066

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00858](../../zones/erudnint/t-erudnint.md#t00858). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01013

**Sentinel Laphis** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Laphis.lua)

NPC candidates 23027

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00859](../../zones/erudnint/t-erudnint.md#t00859). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01014

**Sentinel Lixen** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Lixen.lua)

NPC candidates 23024

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00860](../../zones/erudnint/t-erudnint.md#t00860). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01015

**Sentinel Nolbain** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Nolbain.lua)

NPC candidates 23068

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00861](../../zones/erudnint/t-erudnint.md#t00861). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01016

**Sentinel Ogen** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Ogen.lua)

NPC candidates 23048

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00862](../../zones/erudnint/t-erudnint.md#t00862). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01017

**Sentinel Phis** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Phis.lua)

NPC candidates 23067

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00863](../../zones/erudnint/t-erudnint.md#t00863). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01018

**Sentinel Rysin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Rysin.lua)

NPC candidates 23059

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00864](../../zones/erudnint/t-erudnint.md#t00864). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01019

**Sentinel Thron** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Thron.lua)

NPC candidates 23045

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00865](../../zones/erudnint/t-erudnint.md#t00865). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01020

**Sentinel Tigonus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Tigonus.lua)

NPC candidates 23069

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00866](../../zones/erudnint/t-erudnint.md#t00866). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01021

**Sentinel Vanil** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Vanil.lua)

NPC candidates 23060

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00867](../../zones/erudnint/t-erudnint.md#t00867). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01022

**Sentinel Wren** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sentinel_Wren.lua)

NPC candidates 23058

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / weapons / jail \| prison / who.\* chief / what.\* sentinel

Source text matches [T00868](../../zones/erudnint/t-erudnint.md#t00868). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01023

**Shondo Billin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Shondo_Billin.lua)

NPC candidates 23021

**Inputs** · hail / tonic / where is the heretic

Source text matches [T00869](../../zones/erudnint/t-erudnint.md#t00869). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01024

**Slansin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Slansin.lua)

NPC candidates 23001, 23078

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Slansin.lua#L6) welcome, feel, free · greeting |
| event\_trade · 13 | Inert Potion #13983 |  |
| event\_trade · 13>14 | Inert Potion #13983 → NPC.Class == 41 | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Slansin.lua#L15) expecting, require, mixing · gratitude • Faction Craftkeepers #231 -1 • Faction High Council of Erudin #266 -1 • Faction Heretics #265 1 • Faction High Guard of Erudin #267 -1 • QuestReward none · XP 1 · coin 0c 0s 0g 0p • depop |
| event\_trade · 13>23 | Inert Potion #13983 → NPC.Class == 14 | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Slansin.lua#L24) Slansin, another, fortune, potion, stolen, crate · standing, conflict • Faction Coalition of Tradefolk Underground #336 10 • Faction Coalition of Tradefolk #229 10 • Faction Carson McCabe #329 5 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • QuestReward none · XP 1 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01025

**Sothure Gemcutter** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sothure_Gemcutter.lua)

NPC candidates 23046

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() == 1 → e.message:findi("Hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sothure_Gemcutter.lua#L4) Nikina, Sparlek, Tower, Craft, Keepers, enchantments, enchanter, arrival, essence, awaits · trade |

## Q01026

**Sparlus Penfold** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Sparlus_Penfold.lua)

NPC candidates 23017

**Inputs** · hail

Source text matches [T00871](../../zones/erudnint/t-erudnint.md#t00871). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01027

**Toresian Fhabel** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Toresian_Fhabel.lua)

NPC candidates 23073

**Inputs** · hail / study enchantment / study wizard / study magic / study heretic / assist

Source text matches [T00872](../../zones/erudnint/t-erudnint.md#t00872). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01028

**Trilani Parlone** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Trilani_Parlone.lua)

NPC candidates 23020

**Inputs** · hail / husband

Source text matches [T00873](../../zones/erudnint/t-erudnint.md#t00873). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01029

**Vasile Jahnir** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Vasile_Jahnir.lua)

NPC candidates 23074

**Inputs** · hail / slight problem \| summoning / slight problem / summoning

Source text matches [T00874](../../zones/erudnint/t-erudnint.md#t00874). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01030

**Warden Lius** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/erudnint/Warden_Lius.lua)

NPC candidates 23022

**Inputs** · hail / hollow men / heretic's remain

Source text matches [T00875](../../zones/erudnint/t-erudnint.md#t00875). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

