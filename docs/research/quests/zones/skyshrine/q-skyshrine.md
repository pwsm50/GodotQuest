# Skyshrine · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Guardian of the Shrine](#q04729) · [a large velium statue](#q04804) · [a shambling cube](#q04805) · [a small shambling cube](#q04806) · [Abudan Fe-Dhar](#q04730) · [Adwetram Fe-Dhar](#q04731) · [Ahcaz](#q04732) · [Anex](#q04733) · [Asteinnon Fe-Dhar](#q04734) · [Chymot](#q04735) · [Commander Leuz](#q04736) · [Crendatha Fe-Dhar](#q04737) · [Elaend Fe-Dhar](#q04738) · [Eldriaks Fe-Dhar](#q04739) · [Erepon](#q04740) · [Fardonad Fe-Dhar](#q04741) · [Grudash the Baker](#q04726) · [Grudash the Baker](#q04742) · [Guardian Elgoyr](#q04743) · [Guardian Laigyr](#q04744) · [Guardian Llomed](#q04745) · [Guardian Lyaric](#q04746) · [Guardian Noit](#q04747) · [Guardian Olgax](#q04748) · [Guardian Rolsa](#q04749) · [Guardian Salgor](#q04750) · [Guardian Salva](#q04751) · [Guardian Selbbep](#q04752) · [Guardian Silnark](#q04753) · [Guardian Synarus](#q04754) · [Guardian Tion](#q04755) · [Guardian Xatyl](#q04756) · [Guardian Xilac](#q04757) · [Jaylorx](#q04758) · [Jendavudd Fe-Dhar](#q04759) · [Jualicn](#q04760) · [Komawin Fe-Dhar](#q04761) · [Larquin Fe-Dhar](#q04762) · [Lawyla](#q04763) · [Lord Yelinak](#q04764) · [Lothieder Fe-Dhar](#q04765) · [Lyphor](#q04766) · [Merec](#q04767) · [Nalelin Fe-Dhar](#q04768) · [Norsirx](#q04769) · [Ocoenydd Fe-Dhar](#q04770) · [Oglard](#q04771) · [Onerind Fe-Dhar](#q04772) · [Osino](#q04773) · [player](#q04807) · [Propron](#q04774) · [Pyrox](#q04775) · [Qynydd Fe-Dhar](#q04776) · [Ralgyn](#q04777) · [Ruru the Cook](#q04778) · [Sarot](#q04779) · [Sentry Drahs](#q04780) · [Sentry Dumtew](#q04781) · [Sentry Emil](#q04782) · [Sentry Enots](#q04783) · [Sentry Hubniq](#q04784) · [Sentry Iglotn](#q04785) · [Sentry Kale](#q04727) · [Sentry Kale](#q04786) · [Sentry Kale](#q04787) · [Sentry Kaop](#q04788) · [Sentry Kcor](#q04789) · [Sentry Maof](#q04790) · [Sentry Nalox](#q04791) · [Sentry Plaxgc](#q04792) · [Sentry Rotiart](#q04793) · [Sentry Trid](#q04794) · [Sentry Wegylx](#q04795) · [Sentry Zalgoty](#q04796) · [Suez](#q04797) · [Supreme Laochsmith Psorin](#q04798) · [Telnaq](#q04799) · [The Sleeper](#q04728) · [Umykith Fe-Dhar](#q04800) · [Yaced](#q04801) · [Ziglark Whisperwing](#q04802) · [Zynil](#q04803)

## Q04729

**A Guardian of the Shrine** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/A_Guardian_of_the_Shrine.lua)

NPC candidates 114508

Source text matches [T04482](../../zones/skyshrine/t-skyshrine.md#t04482). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04804

**a large velium statue** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/a_large_velium_statue.lua)

NPC candidates 114545

**Inputs** · hail

Source text matches [T04557](../../zones/skyshrine/t-skyshrine.md#t04557). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04805

**a shambling cube** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/a_shambling_cube.lua)

NPC candidates 114151, 114632, 114633, 114634, 114635, 114636

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/a_shambling_cube.lua#L3) emits |
| event\_death\_complete · 8 | NPC.Level \< 43 | spawn2 a\_miniature\_shambling\_cube · 114001, 0, 0, NPC.X+5, NPC.Y, NPC.Z, 0 • spawn2 a\_miniature\_shambling\_cube · 114001, 0, 0, NPC.X-5, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · 11 | otherwise | spawn2 a\_small\_shambling\_cube · 114000, 0, 0, NPC.X+5, NPC.Y, NPC.Z, 0 • spawn2 a\_small\_shambling\_cube · 114000, 0, 0, NPC.X-5, NPC.Y, NPC.Z, 0 |

## Q04806

**a small shambling cube** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/a_small_shambling_cube.lua)

NPC candidates 114000

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/a_small_shambling_cube.lua#L3) emits |
| event\_death\_complete · - | — | spawn2 a\_miniature\_shambling\_cube · 114001, 0, 0, NPC.X+5, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | spawn2 a\_miniature\_shambling\_cube · 114001, 0, 0, NPC.X-5, NPC.Y, NPC.Z, 0 |

## Q04730

**Abudan Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Abudan_Fe-Dhar.lua)

NPC candidates 114593

**Inputs** · hail / necromancer / task / cap / robe / sleeve / wristband / glove / legging / boot

Source text matches [T04483](../../zones/skyshrine/t-skyshrine.md#t04483). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04731

**Adwetram Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Adwetram_Fe-Dhar.lua)

NPC candidates 114594

**Inputs** · hail / partake / helm / breastplate / armplate / bracer / gauntlet / greave / boot

Source text matches [T04484](../../zones/skyshrine/t-skyshrine.md#t04484). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04732

**Ahcaz** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ahcaz.lua)

NPC candidates 114531

**Inputs** · hail

Source text matches [T04485](../../zones/skyshrine/t-skyshrine.md#t04485). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04733

**Anex** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Anex.lua)

NPC candidates 114524

**Inputs** · hail

Source text matches [T04486](../../zones/skyshrine/t-skyshrine.md#t04486). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04734

**Asteinnon Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Asteinnon_Fe-Dhar.lua)

NPC candidates 114595

**Inputs** · hail / armor / coif / breastplate / sleeve / bracer / gauntlet / legging / boot

Source text matches [T04487](../../zones/skyshrine/t-skyshrine.md#t04487). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04735

**Chymot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Chymot.lua)

NPC candidates 114555

**Inputs** · hail

Source text matches [T04488](../../zones/skyshrine/t-skyshrine.md#t04488). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04736

**Commander Leuz** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Commander_Leuz.lua)

NPC candidates 114410

**Inputs** · hail / task / volunteer

Source text matches [T04489](../../zones/skyshrine/t-skyshrine.md#t04489). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04737

**Crendatha Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Crendatha_Fe-Dhar.lua)

NPC candidates 114609

**Inputs** · hail / service / coif / breastplate / armplate / bracer / gauntlet / legging / boot

Source text matches [T04490](../../zones/skyshrine/t-skyshrine.md#t04490). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04738

**Elaend Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Elaend_Fe-Dhar.lua)

NPC candidates 114610

**Inputs** · hail / wizard / task / cap / robe / sleeve / wristband / glove / legging / boot

Source text matches [T04491](../../zones/skyshrine/t-skyshrine.md#t04491). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04739

**Eldriaks Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Eldriaks_Fe-Dhar.lua)

NPC candidates 114611

**Inputs** · hail / not a master smith / am a master smith / make the shaft / make the fitting / make the hilt / chronium / make the blade / craftsman / mandala / place / awaken

Source text matches [T04492](../../zones/skyshrine/t-skyshrine.md#t04492). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04740

**Erepon** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Erepon.lua)

NPC candidates 114576

**Inputs** · hail

Source text matches [T04493](../../zones/skyshrine/t-skyshrine.md#t04493). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04741

**Fardonad Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Fardonad_Fe-Dhar.lua)

NPC candidates 114612

**Inputs** · hail / aid / helm / breastplate / armplate / bracer / gauntlet / greave / boot

Source text matches [T04494](../../zones/skyshrine/t-skyshrine.md#t04494). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04726

**Grudash the Baker** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/%23Grudash_the_Baker.lua)

NPC candidates 114639

**Inputs** · hail / boysenberry

Source text matches [T04477](../../zones/skyshrine/t-skyshrine.md#t04477). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04742

**Grudash the Baker** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Grudash_the_Baker.lua)

NPC candidates 114467

**Inputs** · hail / boysenberry

Source text matches [T04495](../../zones/skyshrine/t-skyshrine.md#t04495). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04743

**Guardian Elgoyr** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Elgoyr.lua)

NPC candidates 114431

**Inputs** · hail

Source text matches [T04496](../../zones/skyshrine/t-skyshrine.md#t04496). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04744

**Guardian Laigyr** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Laigyr.lua)

NPC candidates 114541

**Inputs** · hail

Source text matches [T04497](../../zones/skyshrine/t-skyshrine.md#t04497). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04745

**Guardian Llomed** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Llomed.lua)

NPC candidates 114448

**Inputs** · hail

Source text matches [T04498](../../zones/skyshrine/t-skyshrine.md#t04498). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04746

**Guardian Lyaric** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Lyaric.lua)

NPC candidates 114498

**Inputs** · hail

Source text matches [T04499](../../zones/skyshrine/t-skyshrine.md#t04499). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04747

**Guardian Noit** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Noit.lua)

NPC candidates 114528

**Inputs** · hail

Source text matches [T04500](../../zones/skyshrine/t-skyshrine.md#t04500). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04748

**Guardian Olgax** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Olgax.lua)

NPC candidates 114550

**Inputs** · hail

Source text matches [T04501](../../zones/skyshrine/t-skyshrine.md#t04501). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04749

**Guardian Rolsa** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Rolsa.lua)

NPC candidates 114426

**Inputs** · hail

Source text matches [T04502](../../zones/skyshrine/t-skyshrine.md#t04502). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04750

**Guardian Salgor** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Salgor.lua)

NPC candidates 114546

**Inputs** · hail

Source text matches [T04503](../../zones/skyshrine/t-skyshrine.md#t04503). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04751

**Guardian Salva** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Salva.lua)

NPC candidates 114509

**Inputs** · hail

Source text matches [T04504](../../zones/skyshrine/t-skyshrine.md#t04504). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04752

**Guardian Selbbep** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Selbbep.lua)

NPC candidates 114535

**Inputs** · hail

Source text matches [T04505](../../zones/skyshrine/t-skyshrine.md#t04505). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04753

**Guardian Silnark** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Silnark.lua)

NPC candidates 114557

Source text matches [T04506](../../zones/skyshrine/t-skyshrine.md#t04506). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04754

**Guardian Synarus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Synarus.lua)

NPC candidates 114519

**Inputs** · hail

Source text matches [T04507](../../zones/skyshrine/t-skyshrine.md#t04507). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04755

**Guardian Tion** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Tion.lua)

NPC candidates 114499

**Inputs** · hail

Source text matches [T04508](../../zones/skyshrine/t-skyshrine.md#t04508). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04756

**Guardian Xatyl** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Xatyl.lua)

NPC candidates 114477

**Inputs** · hail

Source text matches [T04509](../../zones/skyshrine/t-skyshrine.md#t04509). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04757

**Guardian Xilac** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Guardian_Xilac.lua)

NPC candidates 114559

**Inputs** · hail

Source text matches [T04510](../../zones/skyshrine/t-skyshrine.md#t04510). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04758

**Jaylorx** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Jaylorx.lua)

NPC candidates 114497

**Inputs** · hail

Source text matches [T04511](../../zones/skyshrine/t-skyshrine.md#t04511). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04759

**Jendavudd Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Jendavudd_Fe-Dhar.lua)

NPC candidates 114613

**Inputs** · hail / warrior / battle / helm / breastplate / armplate / bracer / gauntlet / greave / boot

Source text matches [T04512](../../zones/skyshrine/t-skyshrine.md#t04512). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04760

**Jualicn** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Jualicn.lua)

NPC candidates 114614

**Inputs** · hail / Teachings of Relinar / treasure / descendants of Relinar / I am ready to receive the lexicon

Source text matches [T04513](../../zones/skyshrine/t-skyshrine.md#t04513). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04761

**Komawin Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Komawin_Fe-Dhar.lua)

NPC candidates 114615

**Inputs** · hail / monk / cap / tunic / sleeve / bracer / glove / legging / boot

Source text matches [T04514](../../zones/skyshrine/t-skyshrine.md#t04514). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04762

**Larquin Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Larquin_Fe-Dhar.lua)

NPC candidates 114616

**Inputs** · hail / beastlord / cap / tunic / sleeve / bracer / glove / legging / boot

Source text matches [T04515](../../zones/skyshrine/t-skyshrine.md#t04515). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04763

**Lawyla** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lawyla.lua)

NPC candidates 114617

**Inputs** · hail / art of sorcery / avenge / prove my allegiance / lorekeeper / problem

Source text matches [T04516](../../zones/skyshrine/t-skyshrine.md#t04516). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04764

**Lord Yelinak** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lord_Yelinak.lua)

NPC candidates 114618

**Inputs** · hail / prove / treasure

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 200 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lord_Yelinak.lua#L4) Word, destructive, intentions, challenge, honorable, interest · greeting, standing, question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lord_Yelinak.lua#L6) nothing, likes, speak |
| event\_say · 8>9 | e.message:findi("prove") → player:GetFactionValue(NPC) \>= 200 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lord_Yelinak.lua#L10) Storm, King, Tormax, Kael, Veeshan, disgraces, children, vileness, actions, balance · request, directions |
| event\_say · 8>11 | e.message:findi("prove") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lord_Yelinak.lua#L12) nothing, likes, speak |
| event\_say · 14>15 | e.message:findi("treasure") → player:GetFactionValue(NPC) \>= 200 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lord_Yelinak.lua#L16) Back, Although, imperceptible, enchanted, evolution, feathered, relatives · request, directions, standing |
| event\_say · 14>17 | e.message:findi("treasure") → otherwise | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lord_Yelinak.lua#L18) nothing, likes, speak |
| event\_trade · 26 | King Tormax's Head #30516 |  |
| event\_trade · 26>27 | King Tormax's Head #30516 → player:GetFactionValue(NPC) \>= 200 | [L28 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lord_Yelinak.lua#L28) \[treasure\] · King, Tormax, Yelinak, Obviously, Finally, Nevertheless, all-encompassing, grandfather's, descendent, despicable, completed · gratitude, conflict • Faction Yelinak #436 50 • Faction Claws of Veeshan #430 25 • Faction King Tormax #429 -25 • QuestReward Clawed Griffin Sword #29647 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Clawed Griffin Sword #29647 |  |
| event\_trade · 34>35 | Clawed Griffin Sword #29647 → player:GetFactionValue(NPC) \>= 200 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lord_Yelinak.lua#L36) Tormaxs, enchantment, fashioned, gathered, powerful, casters • QuestReward White Dragonscale Boots #29645 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 39 | White Dragonscale Boots #29645 |  |
| event\_trade · 39>40 | White Dragonscale Boots #29645 → player:GetFactionValue(NPC) \>= 200 | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lord_Yelinak.lua#L41) protection, enchanted, created, fragile, priests • QuestReward White Dragon Helm #29648 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 44 | White Dragon Helm #29648 |  |
| event\_trade · 44>45 | White Dragon Helm #29648 → player:GetFactionValue(NPC) \>= 200 | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lord_Yelinak.lua#L46) Back, Although, imperceptible, enchanted, evolution, feathered, relatives · request, directions, standing • QuestReward Clawed Griffin Sword #29647 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04765

**Lothieder Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lothieder_Fe-Dhar.lua)

NPC candidates 114619

**Inputs** · hail / enchanter / cap / robe / sleeve / wristband / glove / legging / boot

Source text matches [T04518](../../zones/skyshrine/t-skyshrine.md#t04518). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04766

**Lyphor** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Lyphor.lua)

NPC candidates 114460

**Inputs** · hail

Source text matches [T04519](../../zones/skyshrine/t-skyshrine.md#t04519). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04767

**Merec** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Merec.lua)

NPC candidates 114433

**Inputs** · hail

Source text matches [T04520](../../zones/skyshrine/t-skyshrine.md#t04520). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04768

**Nalelin Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Nalelin_Fe-Dhar.lua)

NPC candidates 114620

**Inputs** · hail / submit / coif / breastplate / sleeve / bracer / gauntlet / legging / boot

Source text matches [T04521](../../zones/skyshrine/t-skyshrine.md#t04521). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04769

**Norsirx** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Norsirx.lua)

NPC candidates 114578

**Inputs** · hail

Source text matches [T04522](../../zones/skyshrine/t-skyshrine.md#t04522). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04770

**Ocoenydd Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ocoenydd_Fe-Dhar.lua)

NPC candidates 114621

**Inputs** · hail / magician / cap / robe / sleeve / wristband / glove / legging / boot

Source text matches [T04523](../../zones/skyshrine/t-skyshrine.md#t04523). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04771

**Oglard** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Oglard.lua)

NPC candidates 114622

**Inputs** · hail / thank you / no I have not / yes I have / help / who are the one / comrade / his name / returned / will investigate

Source text matches [T04524](../../zones/skyshrine/t-skyshrine.md#t04524). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04772

**Onerind Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Onerind_Fe-Dhar.lua)

NPC candidates 114623

**Inputs** · hail / armor / helm / breastplate / armplate / bracer / gauntlet / legging / boot

Source text matches [T04525](../../zones/skyshrine/t-skyshrine.md#t04525). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04773

**Osino** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Osino.lua)

NPC candidates 114539

**Inputs** · hail

Source text matches [T04526](../../zones/skyshrine/t-skyshrine.md#t04526). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04807

**player** · quest lead, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/player.lua)

Source text matches [T04560](../../zones/skyshrine/t-skyshrine.md#t04560). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04774

**Propron** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Propron.lua)

NPC candidates 114451

**Inputs** · hail

Source text matches [T04527](../../zones/skyshrine/t-skyshrine.md#t04527). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04775

**Pyrox** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Pyrox.lua)

NPC candidates 114435

**Inputs** · hail

Source text matches [T04528](../../zones/skyshrine/t-skyshrine.md#t04528). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04776

**Qynydd Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Qynydd_Fe-Dhar.lua)

NPC candidates 114624

**Inputs** · hail / druid / cap / tunic / sleeve / bracer / glove / legging / boot

Source text matches [T04529](../../zones/skyshrine/t-skyshrine.md#t04529). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04777

**Ralgyn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua)

NPC candidates 114098

**Inputs** · hail / worries / promise / broken / training / patrol / kardakor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 1000 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L4) quarters, treasure, greater, someone, worries · directions, greeting, question · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L6) nothing, likes, speak |
| event\_say · 8>9 | e.message:findi("worries") → player:GetFactionValue(NPC) \>= 1000 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L10) intentions, dragonkin, anything, quarters, against |
| event\_say · 8>11 | e.message:findi("worries") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L12) nothing, likes, speak |
| event\_say · 14>15 | e.message:findi("promise") → player:GetFactionValue(NPC) \>= 1000 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L16) Faliana, wingmate, promise, broken, feel, made |
| event\_say · 14>17 | e.message:findi("promise") → otherwise | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L18) nothing, likes, speak |
| event\_say · 20>21 | e.message:findi("broken") → player:GetFactionValue(NPC) \>= 1000 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L22) Faliana, Faliana's, Talisman, Glanitar, whereabouts, concerned, behavior, happened, involved · directions |
| event\_say · 20>23 | e.message:findi("broken") → otherwise | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L24) nothing, likes, speak |
| event\_say · 26>27 | e.message:findi("training") → player:GetFactionValue(NPC) \>= 1000 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L28) Glanitar, Wurm, Patrol, Even, Although, accomplishments, development, involvement, practicing, progressed · request, standing |
| event\_say · 26>29 | e.message:findi("training") → otherwise | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L30) nothing, likes, speak |
| event\_say · 32>33 | e.message:findi("patrol") → player:GetFactionValue(NPC) \>= 1000 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L34) \[Kardakor\] · Divide, Kardakor, collection, dragonkind, discovery, intruders, labyrinth |
| event\_say · 32>35 | e.message:findi("patrol") → otherwise | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L36) nothing, likes, speak |
| event\_say · 38>39 | e.message:findi("kardakor") → player:GetFactionValue(NPC) \>= 1000 | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L40) Kardakor, Warrior, Giants, developing, techniques, respected, champion, fighters |
| event\_say · 38>41 | e.message:findi("kardakor") → otherwise | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L42) nothing, likes, speak |
| event\_trade · 50 | player:GetFactionValue(NPC) \>= 1000 and Glanitar's Imbued Talisman #1866 | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ralgyn.lua#L51) Mother, However, Circlet, Faliana, Sadly, unquestioned, whereabouts, assistance, dedication, symbolizes · request, gratitude, conflict · variable • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 • QuestReward Circlet of the Falinkan #1867 · XP 10000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04778

**Ruru the Cook** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ruru_the_Cook.lua)

NPC candidates 114496

**Inputs** · hail

Source text matches [T04531](../../zones/skyshrine/t-skyshrine.md#t04531). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04779

**Sarot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sarot.lua)

NPC candidates 114554

**Inputs** · hail

Source text matches [T04532](../../zones/skyshrine/t-skyshrine.md#t04532). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04780

**Sentry Drahs** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Drahs.lua)

NPC candidates 114454

**Inputs** · hail

Source text matches [T04533](../../zones/skyshrine/t-skyshrine.md#t04533). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04781

**Sentry Dumtew** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Dumtew.lua)

NPC candidates 114517

**Inputs** · hail

Source text matches [T04534](../../zones/skyshrine/t-skyshrine.md#t04534). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04782

**Sentry Emil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Emil.lua)

NPC candidates 114544

**Inputs** · hail / interest

Source text matches [T04535](../../zones/skyshrine/t-skyshrine.md#t04535). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04783

**Sentry Enots** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Enots.lua)

NPC candidates 114566

**Inputs** · hail

Source text matches [T04536](../../zones/skyshrine/t-skyshrine.md#t04536). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04784

**Sentry Hubniq** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Hubniq.lua)

NPC candidates 114510

**Inputs** · hail

Source text matches [T04537](../../zones/skyshrine/t-skyshrine.md#t04537). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04785

**Sentry Iglotn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Iglotn.lua)

NPC candidates 114515

**Inputs** · hail

Source text matches [T04538](../../zones/skyshrine/t-skyshrine.md#t04538). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04727

**Sentry Kale** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/%23Sentry_Kale.lua)

NPC candidates 114002

**Inputs** · hail / friend

Source text matches [T04478](../../zones/skyshrine/t-skyshrine.md#t04478). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04786

**Sentry Kale** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Kale.lua)

NPC candidates 114590

**Inputs** · hail / prove

Source text matches [T04539](../../zones/skyshrine/t-skyshrine.md#t04539). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04787

**Sentry Kale** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Kale_.lua)

NPC candidates 114003

**Inputs** · hail / willing

Source text matches [T04540](../../zones/skyshrine/t-skyshrine.md#t04540). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04788

**Sentry Kaop** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Kaop.lua)

NPC candidates 114558

**Inputs** · hail

Source text matches [T04541](../../zones/skyshrine/t-skyshrine.md#t04541). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04789

**Sentry Kcor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Kcor.lua)

NPC candidates 114581

**Inputs** · hail / worthy

Source text matches [T04542](../../zones/skyshrine/t-skyshrine.md#t04542). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04790

**Sentry Maof** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Maof.lua)

NPC candidates 114468

**Inputs** · hail

Source text matches [T04543](../../zones/skyshrine/t-skyshrine.md#t04543). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04791

**Sentry Nalox** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Nalox.lua)

NPC candidates 114466

**Inputs** · hail

Source text matches [T04544](../../zones/skyshrine/t-skyshrine.md#t04544). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04792

**Sentry Plaxgc** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Plaxgc.lua)

NPC candidates 114486

**Inputs** · hail

Source text matches [T04545](../../zones/skyshrine/t-skyshrine.md#t04545). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04793

**Sentry Rotiart** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Rotiart.lua)

NPC candidates 114626

Source text matches [T04546](../../zones/skyshrine/t-skyshrine.md#t04546). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04794

**Sentry Trid** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Trid.lua)

NPC candidates 114529

**Inputs** · hail

Source text matches [T04547](../../zones/skyshrine/t-skyshrine.md#t04547). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04795

**Sentry Wegylx** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Wegylx.lua)

NPC candidates 114580

**Inputs** · hail

Source text matches [T04548](../../zones/skyshrine/t-skyshrine.md#t04548). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04796

**Sentry Zalgoty** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Sentry_Zalgoty.lua)

NPC candidates 114495

**Inputs** · hail

Source text matches [T04549](../../zones/skyshrine/t-skyshrine.md#t04549). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04797

**Suez** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Suez.lua)

NPC candidates 114553

**Inputs** · hail

Source text matches [T04550](../../zones/skyshrine/t-skyshrine.md#t04550). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04798

**Supreme Laochsmith Psorin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Supreme_Laochsmith_Psorin.lua)

NPC candidates 114014

**Inputs** · hail / special helm

Source text matches [T04551](../../zones/skyshrine/t-skyshrine.md#t04551). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04799

**Telnaq** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Telnaq.lua)

NPC candidates 114532

**Inputs** · hail

Source text matches [T04552](../../zones/skyshrine/t-skyshrine.md#t04552). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04728

**The Sleeper** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/%23The_Sleeper.lua)

Source text matches [T04479](../../zones/skyshrine/t-skyshrine.md#t04479). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04800

**Umykith Fe-Dhar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Umykith_Fe-Dhar.lua)

NPC candidates 114628

**Inputs** · hail / outfit / helm / breastplate / armplate / bracer / gauntlet / greave / boot

Source text matches [T04553](../../zones/skyshrine/t-skyshrine.md#t04553). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04801

**Yaced** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Yaced.lua)

NPC candidates 114561

**Inputs** · hail

Source text matches [T04554](../../zones/skyshrine/t-skyshrine.md#t04554). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04802

**Ziglark Whisperwing** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Ziglark_Whisperwing.lua)

NPC candidates 114343

**Inputs** · hail / mundane task / passage / worth

Source text matches [T04555](../../zones/skyshrine/t-skyshrine.md#t04555). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04803

**Zynil** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/skyshrine/Zynil.lua)

NPC candidates 114493

**Inputs** · hail

Source text matches [T04556](../../zones/skyshrine/t-skyshrine.md#t04556). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

