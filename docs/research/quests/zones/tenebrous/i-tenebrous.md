# The Tenebrous Mountains · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[172136](#i07065) · [172168](#i07066) · [172186](#i07067) · [172190](#i07068) · [a coterie general](#i07064) · [Aellana Barleou](#i07054) · [Courier Balious](#i07069) · [Daksins](#i07070) · [Disciple of Focus](#i07055) · [Felodius Sworddancer](#i07071) · [Gorelaz Verilak](#i07072) · [Heratius Grolden](#i07056) · [Hoober](#i07057) · [Hoober](#i07073) · [Johanius Barleou](#i07058) · [Johanius Barleou the Slayer](#i07059) · [Kerzar Clawtore](#i07060) · [Kerzar Clawtore](#i07074) · [Krellices](#i07075) · [Legionnaire Doctalious](#i07076) · [Legionnaire Falion](#i07077) · [Lyrra Rutledge](#i07061) · [Renaldok Masric](#i07078) · [Sir Johanius Barleou](#i07062) · [Trilexior Aeridia](#i07079) · [Tymoz](#i07080) · [Valdanov Zevfeer](#i07063) · [Veynar Aeridia](#i07081) · [Xenithen Sterbla](#i07082) · [Yaroslav Verilak](#i07083)

## I07065

**172136** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/172136.lua)

Empty file. No dialogue inferred.

## I07066

**172168** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/172168.lua)

Empty file. No dialogue inferred.

## I07067

**172186** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/172186.lua)

Empty file. No dialogue inferred.

## I07068

**172190** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/172190.lua)

Empty file. No dialogue inferred.

## I07064

**a coterie general** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523a_coterie_general.lua)

Empty file. No dialogue inferred.

## I07054

**Aellana Barleou** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Aellana_Barleou.lua)

Empty file. No dialogue inferred.

## I07069

**Courier Balious** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Courier_Balious.lua)

Empty file. No dialogue inferred.

## I07070

**Daksins** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Daksins.lua)

Empty file. No dialogue inferred.

## I07055

**Disciple of Focus** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Disciple_of_Focus.lua)

NPC candidates 172192

**Inputs** · hail / challenge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | qglobals\["mnk\_epic20"\] == "3" → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Disciple_of_Focus.lua#L6) \[challenge\] · challenge, finally, someone, sensed, case · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Disciple_of_Focus.lua#L6) challenge |
| event\_say · 4>7 | qglobals\["mnk\_epic20"\] == "3" → e.message:findi("challenge") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Disciple_of_Focus.lua#L8) Prepare, yourself, battle, lose · variable • attack player.Name |
| event\_combat · 18 | e.joined | set\_timer "startcast", 1000 |
| event\_timer · 26 | e.timer == "startcast" | CastSpell 3751, NPC.ID • stop\_timer e.timer • set\_timer "cast", 24000 |
| event\_timer · 30 | e.timer == "cast" | CastSpell 3751, NPC.ID |

## I07071

**Felodius Sworddancer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Felodius_Sworddancer.lua)

Empty file. No dialogue inferred.

## I07072

**Gorelaz Verilak** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Gorelaz_Verilak.lua)

Empty file. No dialogue inferred.

## I07056

**Heratius Grolden** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Heratius_Grolden.lua)

Empty file. No dialogue inferred.

## I07057

**Hoober** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Hoober.lua)

Empty file. No dialogue inferred.

## I07073

**Hoober** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Hoober.lua)

Empty file. No dialogue inferred.

## I07058

**Johanius Barleou** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Johanius_Barleou.lua)

Empty file. No dialogue inferred.

## I07059

**Johanius Barleou the Slayer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Johanius_Barleou_the_Slayer.lua)

Empty file. No dialogue inferred.

## I07060

**Kerzar Clawtore** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Kerzar_Clawtore.lua)

Empty file. No dialogue inferred.

## I07074

**Kerzar Clawtore** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Kerzar_Clawtore.lua)

Empty file. No dialogue inferred.

## I07075

**Krellices** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Krellices.lua)

Empty file. No dialogue inferred.

## I07076

**Legionnaire Doctalious** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Legionnaire_Doctalious.lua)

Empty file. No dialogue inferred.

## I07077

**Legionnaire Falion** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Legionnaire_Falion.lua)

Empty file. No dialogue inferred.

## I07061

**Lyrra Rutledge** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Lyrra_Rutledge.lua)

Empty file. No dialogue inferred.

## I07078

**Renaldok Masric** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Renaldok_Masric.lua)

Empty file. No dialogue inferred.

## I07062

**Sir Johanius Barleou** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Sir_Johanius_Barleou.lua)

Empty file. No dialogue inferred.

## I07079

**Trilexior Aeridia** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Trilexior_Aeridia.lua)

Empty file. No dialogue inferred.

## I07080

**Tymoz** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Tymoz.lua)

Empty file. No dialogue inferred.

## I07063

**Valdanov Zevfeer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/%2523Valdanov_Zevfeer.lua)

Empty file. No dialogue inferred.

## I07081

**Veynar Aeridia** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Veynar_Aeridia.lua)

Empty file. No dialogue inferred.

## I07082

**Xenithen Sterbla** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Xenithen_Sterbla.lua)

Empty file. No dialogue inferred.

## I07083

**Yaroslav Verilak** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tenebrous/Yaroslav_Verilak.lua)

Empty file. No dialogue inferred.

