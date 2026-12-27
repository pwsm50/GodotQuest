# Neriak - Commons · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a leatherfoot spy](#q02716) · [Andara C-Luzz](#q02717) · [Camia V-Retta](#q02718) · [Dragoon V-Retta](#q02719) · [Draxiz N-Ryt](#q02720) · [Drizm J-Axx](#q02721) · [Dunred M-Trik](#q02722) · [Felok N-Tan](#q02723) · [Gath N-Mare](#q02724) · [Guard D-Bious](#q02725) · [Guard F-Lok](#q02726) · [Guard G-Noir](#q02727) · [Guard N-Mar](#q02728) · [Guard Q-Tentu](#q02729) · [Guard Quexill](#q02730) · [Guard S-Lon](#q02731) · [Guard S-Tai](#q02732) · [Guard T-Kix](#q02733) · [Guard Tolax](#q02734) · [Guard V-Lask](#q02735) · [Guard Zexus](#q02736) · [Issva H-Rugla](#q02737) · [Jarrex N-Ryt](#q02738) · [Jayna D-Bious](#q02739) · [Krivn S-Tai](#q02740) · [Lynsalai T-Nyal](#q02741) · [Marenkor To-Biath](#q02742) · [Morgalanth Tal-Raeloen](#q02743) · [Narex T-Vem](#q02744) · [NerDay](#q02745) · [NerNight](#q02746) · [player](#q02756) · [Rysva To-Biath](#q02747) · [Seloxia Punox](#q02748) · [Sivy G-Noir](#q02749) · [Trizam N-Tan](#q02750) · [vengeful spirit](#q02757) · [Volkoon D-Dbth](#q02751) · [Vorshar the Despised](#q02752) · [Yegek B-Larin](#q02753) · [Zanotix Ixtaz](#q02754) · [Zartox Ru-Soe](#q02755)

## Q02716

**a leatherfoot spy** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/%23a_leatherfoot_spy.lua)

NPC candidates 41104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/%23a_leatherfoot_spy.lua#L5) Nektulos, Karana, discovered, reclaiming, stop |
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |

## Q02717

**Andara C-Luzz** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Andara_C-Luzz.lua)

NPC candidates 41095

Source text matches [T02485](../../zones/neriakb/t-neriakb.md#t02485). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02718

**Camia V-Retta** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Camia_V-Retta.lua)

NPC candidates 41052

Source text matches [T02486](../../zones/neriakb/t-neriakb.md#t02486). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02719

**Dragoon V-Retta** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Dragoon_V-Retta.lua)

NPC candidates 41079

**Inputs** · hail

Source text matches [T02487](../../zones/neriakb/t-neriakb.md#t02487). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02720

**Draxiz N-Ryt** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Draxiz_N-Ryt.lua)

NPC candidates 41083

Source text matches [T02488](../../zones/neriakb/t-neriakb.md#t02488). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02721

**Drizm J-Axx** · trade, say, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Drizm_J-Axx.lua)

NPC candidates 41049

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02722

**Dunred M-Trik** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Dunred_M-Trik.lua)

NPC candidates 41041

**Inputs** · hail

Source text matches [T02489](../../zones/neriakb/t-neriakb.md#t02489). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02723

**Felok N-Tan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Felok_N-Tan.lua)

NPC candidates 41047

**Inputs** · hail / what adamantite plate / what dragoon shields / shadow temper

Source text matches [T02490](../../zones/neriakb/t-neriakb.md#t02490). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02724

**Gath N-Mare** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Gath_N-Mare.lua)

NPC candidates 41053

Source text matches [T02491](../../zones/neriakb/t-neriakb.md#t02491). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02725

**Guard D-Bious** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_D-Bious.lua)

NPC candidates 41103

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02492](../../zones/neriakb/t-neriakb.md#t02492). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02726

**Guard F-Lok** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_F-Lok.lua)

NPC candidates 41080

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02493](../../zones/neriakb/t-neriakb.md#t02493). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02727

**Guard G-Noir** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_G-Noir.lua)

NPC candidates 41101

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02494](../../zones/neriakb/t-neriakb.md#t02494). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02728

**Guard N-Mar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_N-Mar.lua)

NPC candidates 41074, 41116

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02495](../../zones/neriakb/t-neriakb.md#t02495). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02729

**Guard Q-Tentu** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_Q-Tentu.lua)

NPC candidates 41033

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02496](../../zones/neriakb/t-neriakb.md#t02496). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02730

**Guard Quexill** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_Quexill.lua)

NPC candidates 41077

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02497](../../zones/neriakb/t-neriakb.md#t02497). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02731

**Guard S-Lon** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_S-Lon.lua)

NPC candidates 41075

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02498](../../zones/neriakb/t-neriakb.md#t02498). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02732

**Guard S-Tai** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_S-Tai.lua)

NPC candidates 41073

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02499](../../zones/neriakb/t-neriakb.md#t02499). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02733

**Guard T-Kix** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_T-Kix.lua)

NPC candidates 41111

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02500](../../zones/neriakb/t-neriakb.md#t02500). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02734

**Guard Tolax** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_Tolax.lua)

NPC candidates 41076

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02501](../../zones/neriakb/t-neriakb.md#t02501). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02735

**Guard V-Lask** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_V-Lask.lua)

NPC candidates 41110

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02502](../../zones/neriakb/t-neriakb.md#t02502). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02736

**Guard Zexus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Guard_Zexus.lua)

NPC candidates 41078

**Inputs** · supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02503](../../zones/neriakb/t-neriakb.md#t02503). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02737

**Issva H-Rugla** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua)

NPC candidates 41064

**Inputs** · Hail / materials / gauntlet / boot / bracer / helm / greave / vambrace / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("Hail") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua#L7) supplies, company, looking, bugger, chat · trade |
| event\_say · 5>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("materials") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua#L9) \[gauntlets / boots / bracer / helm / greaves / vambraces / breastplate\] · Deathfist, Orcs, Nektulos, Forest, breastplate, creatures, dangerous, gauntlets, materials · hunt, directions, question |
| event\_say · 5>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua#L11) \[silk thread\] · Orc, Slayer, Gauntlets, Mail, Assembly, Kit, Tattered, Glove, Pattern, components, necessary, carapace, combine, cracked • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 5>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua#L14) \[silk thread\] · Orc, Slayer, Boots, Mail, Assembly, Kit, Tattered, Boot, Pattern, components, carapaces, necessary, combine, cracked • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 5>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua#L17) \[silk thread\] · Orc, Slayer, Bracer, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, carapace, combine, cracked • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 5>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua#L20) \[silk thread\] · Orc, Slayer, Helm, Mail, Assembly, Kit, Tattered, Cap, Pattern, components, necessary, carapace, combine, cracked • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 5>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua#L23) \[silk thread\] · Orc, Slayer, Greaves, Mail, Assembly, Kit, Tattered, Leggings, Pattern, components, necessary, carapace, combine, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 5>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("vambrace") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua#L26) \[silk thread\] · Ord, Slayer, Vambraces, Mail, Assembly, Kit, Tattered, Sleeves, Pattern, components, necessary, carapace, combine, humerus • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 5>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua#L29) \[silk thread\] · Orc, Slayer, Breastplate, Mail, Assembly, Kit, Tattered, Tunic, Pattern, components, necessary, carapace, pristine, combine • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 32>33 | otherwise → e.message:findi("Hail") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua#L34) supplies, company, looking, bugger, chat · trade |
| event\_trade · 42 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Request Form #31753 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Issva_H-Rugla.lua#L43) \[materials\] · Jarrex's, Warrior, Indigo, Brotherhood, Orc, Slayer, Mail, Neriak, Nektulos, Forest, construction, assembled, materials, crafting · directions • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02738

**Jarrex N-Ryt** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Jarrex_N-Ryt.lua)

NPC candidates 41082

**Inputs** · hail / destroy the enemies / further instruction / weapon / shield

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Jarrex_N-Ryt.lua#L8) \[destroy the enemies of Neriak\] · Indigo, Brotherhood, Neriak, Maidens, Fancy, self-value, weakling, destroy, enemies, service · hunt, question |
| event\_say · 6>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("destroy the enemies") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Jarrex_N-Ryt.lua#L10) \[further instruction\] · Indigo, Brotherhood, Issva, Rugla, instruction, protection, assembly, procured, weakling · request, conflict • SummonCursorItem Request Form #31753 |
| event\_say · 6>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further instruction") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Jarrex_N-Ryt.lua#L13) \[weapon / shield\] · Indigo, Brotherhood, Although, Kings, Warrior, construction, arrogance, position, subjects, training · standing |
| event\_say · 6>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("weapon") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Jarrex_N-Ryt.lua#L15) Beyond, Neriak, Nektulos, Forest, Deathfist, Clan, Orcs, Slay, Orc, Templar, Scalp, Fibula, Clavicle, invaders · request, hunt |
| event\_say · 6>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("shield") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Jarrex_N-Ryt.lua#L17) Young, Kodiak, Bears, Nektulos, Forest, Commonlands, Kodiaks, Femurs, Indigo, Brotherhood, construction, searching, bringing, strength · standing |
| event\_trade · 24 | eq.is\_the\_shadows\_of\_luclin\_enabled() | [L25 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Jarrex_N-Ryt.lua#L25) Orc, Clavicle, Fibula, Deathfist, Templar, Scalp, require |
| event\_trade · 24>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → Deathfist Templar Scalp #16173 + Orc Clavicle #19565 + Orc Fibula #19564 | [L28 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Jarrex_N-Ryt.lua#L28) \[forge / sharpening stone\] · Opal, Rugla, Blue, Flame, sharpening, unfamiliar, sharpened, attempts, clavicle · request • QuestReward Jagged Orc Slayer Sword #19606 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → Young Kodiak Femur #19562 + Young Kodiak Femur #19562 + Young Kodiak Femur #19562 + Young Kodiak Femur #19562 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Jarrex_N-Ryt.lua#L31) Hmm, strength, shield, seem · variable • QuestReward Black Femur Shield #19609 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02739

**Jayna D-Bious** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Jayna_D-Bious.lua)

NPC candidates 41054

Source text matches [T02506](../../zones/neriakb/t-neriakb.md#t02506). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02740

**Krivn S-Tai** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua)

NPC candidates 41046

**Inputs** · materials / boot / bracer / coif / glove / legging / sleeve / tunic / silk thread / sewing kit \| loom

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("materials") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L4) \[gloves / boots / bracer / coif / leggings / sleeves / tunic\] · Nektulos, Forest, creatures, dangerous, materials, leggings, inhabit · hunt, directions, question |
| event\_say · 2>5 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("boot") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L6) \[silk thread\] · Bone, Mail, Boots, Kit, Tattered, Boot, Pattern, components, calcified, necessary, combine, require • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 2>8 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("bracer") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L9) \[silk thread\] · Bone, Mail, Bracer, Kit, Tattered, Pattern, components, calcified, necessary, combine, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 2>11 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("coif") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L12) \[silk thread\] · Bone, Mail, Coif, Kit, Tattered, Cap, Pattern, components, calcified, necessary, combine, require • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 2>14 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("glove") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L15) \[silk thread\] · Bone, Mail, Gloves, Kit, Tattered, Glove, Pattern, components, calcified, necessary, combine, require • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 2>17 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("legging") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L18) \[silk thread\] · Bone, Mail, Leggings, Kit, Tattered, Pattern, components, calcified, necessary, combine, quality • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 2>20 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("sleeve") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L21) \[silk thread\] · Bone, Mail, Sleeves, Kit, Tattered, Pattern, components, calcified, necessary, combine, humerus • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 2>23 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("tunic") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L24) \[silk thread\] · Bone, Mail, Tunic, Kit, Tattered, Pattern, components, calcified, necessary, combine, quality • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 2>26 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("silk thread") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L27) \[sewing kit / loom\] · Silk, Thread, Two, spiderling, community, combined, create, sewing |
| event\_say · 2>28 | eq.is\_the\_ruins\_of\_kunark\_enabled() → (e.message:findi("sewing kit")) or (e.message:findi("loom")) | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L29) Furrier, Royale, Neriaks, Third, Quarter, Silk, Underground, Foreign, community, purchased, sewing, found, loom |
| event\_say · 31>32 | otherwise → e.message:findi("silk thread") | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L33) \[sewing kit / loom\] · Silk, Thread, Two, spiderling, community, combined, create, sewing |
| event\_say · 31>34 | otherwise → (e.message:findi("sewing kit")) or (e.message:findi("loom")) | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L35) Furrier, Royale, Neriaks, Third, Quarter, Silk, Underground, Foreign, community, purchased, sewing, found, loom |
| event\_trade · 42 | Request Parchment #19584 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Krivn_S-Tai.lua#L43) \[materials\] · Ulraz's, Shadowknight, Lodge, Dead, Bone, Mail, Neriak, Nektulos, Forest, construction, assembled, materials, crafting, recruits · directions • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02741

**Lynsalai T-Nyal** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Lynsalai_T-Nyal.lua)

NPC candidates 41021

**Inputs** · hail

Source text matches [T02508](../../zones/neriakb/t-neriakb.md#t02508). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02742

**Marenkor To-Biath** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Marenkor_To-Biath.lua)

NPC candidates 41043

**Inputs** · hail / shadow temper

Source text matches [T02509](../../zones/neriakb/t-neriakb.md#t02509). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02743

**Morgalanth Tal-Raeloen** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua)

NPC candidates 41004

**Inputs** · Hail / prove myself / mystical sewing kit / key ingredients / understand / skullcaps / bracers / sandals / sleeves / trousers / gloves / robes / final test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("Hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L4) \[prove yourself\] · House, Spurned, headstone, important, reviewing, generous, research · standing · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("prove myself") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L6) \[mystical sewing kit\] · First, Wizard, Enchanter, Magician, House, Spurned, mystical, clothes, however, present, someone · request |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("mystical sewing kit") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L8) \[key ingredients\] · Mystical, Sewing, Initates, House, Spurned, Cloaks, Lightwalkers, Forest, Arcane, ingredients, gathering, vegenence, crafting, generate · directions |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("key ingredients") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L10) \[understand\] · Mystical, Sewing, Kit, Bloodstained, Cloth, Spurned, Armor, Breastplate, instructions, combination, difficulty, understand, different · request, question |
| event\_say · 2>11>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("understand") → (player.Class == 12 or player.Class == 13 or player.Class == 14) and player.Race == 6 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L13) \[Skullcaps / Bracers / Sandals / Sleeves / Trousers / Robes\] · Mystical, Spurned, Initiate, Skullcaps, Bracers, Sandals, Sleeves, Trousers, Glovesend, Robes, Forest, Arcane, Lightwalkers, opportunity · request, directions · variable • SummonCursorItem Mystical Sewing Kit #17246 |
| event\_say · 2>11>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("understand") → otherwise | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L16) House, Spurned, Begone, member · standing |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("skullcaps") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L19) 1, Blood, Drenched, Cloak, Ash, Drakeling, Scale, 2, Bone, Chips, Red, Wine, Combine, Mystical · request, conflict • SummonCursorItem An Enchanted Cap Pattern #22628 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracers") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L22) 1, Blood, Drenched, Cloak, Black, Mamba, Skin, Fire, Eye, Short, Beer, Combine, Mystical, Sewing · request, conflict · variable • SummonCursorItem An Enchanted Bracer Pattern #22629 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sandals") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L25) 2, Blood, Drenched, Cloaks, Snake, Scales, Bear, Pelt, Combine, Mystical, Sewing, Kit, Bloodstained, Cloth · request, conflict · variable • SummonCursorItem An Enchanted Slippers Pattern #22630 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeves") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L28) 3, Blood, Drenched, Cloaks, 1, Fire, Beetle, Leg, Black, Wolf, Pelt, Water, Flask, Combine · request, greeting, conflict · variable • SummonCursorItem An Enchanted Sleeves Pattern #22631 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("trousers") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L31) 4, Blood, Drenched, Cloaks, 1, Deathfist, Legionnaire, Scalp, 2, Bone, Chips, Ruined, Wolf, Pelt · request, greeting, conflict · variable • SummonCursorItem An Enchanted Trousers Pattern #22632 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gloves") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L34) Excellent, 3, Blood, Drenched, Cloaks, 2, Garter, Snake, Tongues, Spiderling, Silks, Combine, Mystical, Sewing · request, conflict · variable • SummonCursorItem An Enchanted Gloves Pattern #22633 |
| event\_say · 2>36 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("robes") | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L37) \[final test\] · House, Spurned, Ceremonial, Gown, 5, Blood, Drenched, Cloaks, 2, Basilisk, Eye, Stalks, 1, Embalming · request, conflict · variable • SummonCursorItem An Enchanted Robe Pattern #22634 |
| event\_say · 2>39 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final test") | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L40) Orc, Chieftans, Nektulos, Prayer, battlefield, proficient, initiates, separated, bringing · request |
| event\_trade · 47 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Chief Deroslans Prayer Beads #22642 + Chief Ferilsars Prayer Beads #22643 + Chief Wasolors Prayer Beads #22644 | [L48 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Morgalanth_Tal-Raeloen.lua#L48) battlefield, certainly, classroom, dedicated, initiates · request • QuestReward Ceremonial Dagger of the Spurned #22647 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02744

**Narex T-Vem** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Narex_T-Vem.lua)

NPC candidates 41030

**Inputs** · Hail / duties / accept the mission / leatherfoot / collect the bounty

Source text matches [T02511](../../zones/neriakb/t-neriakb.md#t02511). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02745

**NerDay** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/NerDay.lua)

NPC candidates 41117

Source text matches [T02512](../../zones/neriakb/t-neriakb.md#t02512). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02746

**NerNight** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/NerNight.lua)

NPC candidates 41118

Source text matches [T02513](../../zones/neriakb/t-neriakb.md#t02513). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02756

**player** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/player.lua)

Source text matches [T02522](../../zones/neriakb/t-neriakb.md#t02522). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02747

**Rysva To-Biath** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Rysva_To-Biath.lua)

NPC candidates 41042

**Inputs** · hail / supplies / wizard guild \| enchanter guild \| magician guild / weapons \| forge / bank / inn \| rest / warrior guild / indigo brotherhood / king \| leader / queen / rogue guild / cleric guild \| healer / the dead / tavern / bard guild \| monk guild / paladin guild

Source text matches [T02514](../../zones/neriakb/t-neriakb.md#t02514). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02748

**Seloxia Punox** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Seloxia_Punox.lua)

NPC candidates 41066

**Inputs** · hail / mistress / little test / venture to oggok

Source text matches [T02515](../../zones/neriakb/t-neriakb.md#t02515). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02749

**Sivy G-Noir** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Sivy_G-Noir.lua)

NPC candidates 41085

**Inputs** · hail / wares

Source text matches [T02516](../../zones/neriakb/t-neriakb.md#t02516). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02750

**Trizam N-Tan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Trizam_N-Tan.lua)

NPC candidates 41065

**Inputs** · hail / deathfist / collect

Source text matches [T02517](../../zones/neriakb/t-neriakb.md#t02517). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02757

**vengeful spirit** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/vengeful_spirit.lua)

NPC candidates 41106

Source text matches [T02523](../../zones/neriakb/t-neriakb.md#t02523). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02751

**Volkoon D-Dbth** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Volkoon_D-Dbth.lua)

NPC candidates 41059

**Inputs** · Hail

Source text matches [T02518](../../zones/neriakb/t-neriakb.md#t02518). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02752

**Vorshar the Despised** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Vorshar_the_Despised.lua)

NPC candidates 41081

**Inputs** · hail / selected / legend / combine / return / worthy

Source text matches [T02519](../../zones/neriakb/t-neriakb.md#t02519). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02753

**Yegek B-Larin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Yegek_B-Larin.lua)

NPC candidates 41029

**Inputs** · hail / seloxia / second test

Source text matches [T02520](../../zones/neriakb/t-neriakb.md#t02520). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02754

**Zanotix Ixtaz** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Zanotix_Ixtaz.lua)

NPC candidates 41044

**Inputs** · what indigo sabres / blue flame / ritual

Source text matches [T02521](../../zones/neriakb/t-neriakb.md#t02521). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02755

**Zartox Ru-Soe** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Zartox_Ru-Soe.lua)

NPC candidates 41090

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() == 1 → e.message:findi("Hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/neriakb/Zartox_Ru-Soe.lua#L4) Drizm, Axx, enchantments, enchanter, arrival, essence, awaits · trade |

