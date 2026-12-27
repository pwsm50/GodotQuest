# Kaesora · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Freed Soul](#i03407) · [a tome keeper](#i03408) · [enraged spectral librarian](#i03409) · [failed crypt raider](#i03410) · [spectral librarian](#i03411) · [tortured librarian](#i03412)

## I03407

**A Freed Soul** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/A_Freed_Soul.lua)

NPC candidates 88093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_death · 6 | math.random(100) \< 75 | CastSpell 1017, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I03408

**a tome keeper** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua)

NPC candidates 88047

**Inputs** · hail \| peace of mind

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L7 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L7) white, tome • [L7 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L7) Swamp, Hope, Master, Bain, earthenware, froglok, village, both, bowl · directions |
| file · - | — | [L8 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L8) white, pale, tome • [L8 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L8) City, Mist, Master, Bain, stables, basket, woven, both, near · directions |
| file · - | — | [L9 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L9) Ring, Construct, Karnor's, Castle, Master, Niska, both · directions |
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L10) light, grey, tome • [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L10) Kromdul, Bracelet, Frontier, Mountains, Master, Niska, caves, giant, both · directions |
| file · - | — | [L11 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L11) faded, white, tome • [L11 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L11) Speak, Kwinn, Outlander, Firiona, Vie, Master, Raska, mechanical, both, tail · directions |
| file · - | — | [L12 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L12) white, pure, tome • [L12 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L12) Nurga, Master, Raska, waterfall, journal, sealed, both · directions |
| file · - | — | [L13 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L13) black, light, tome • [L13 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L13) Chardok, War, Baron, Eator, chokidai, balcony, scale, both, fort · directions |
| file · - | — | [L14 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L14) dark, grey, tome • [L14 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L14) Dalnir, War, Baron, Eator, sarnak, floor, lower, both, hide · directions |
| event\_say · 18 | not wf.eligible(e) or not wf.has\_shackle(e) | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L19) Fear, seventh, strong, trials, least, face · directions |
| event\_say · 22 | e.message:findi("hail") or e.message:findi("peace of mind") | [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L24) variable • [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L25) Mark, Clarity, describes, recover, choose, object, peace · request · variable |
| event\_say · 29 | e.message:lower() == trial\[1\] | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/a_tome_keeper.lua#L30) variable |
| event\_say · 29>31 | e.message:lower() == trial\[1\] → not player:HasItem(trial\[2\]) and not player:HasItem(7881) | SummonItem variable trial\[2\] |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03409

**enraged spectral librarian** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/enraged_spectral_librarian.lua)

NPC candidates 88087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_death\_complete · 10 | free\_spawn \< 3 | AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading |
| event\_death\_complete · 13 | free\_spawn == 3 | AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_death\_complete · 17 | free\_spawn == 4 | AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 22 | free\_spawn == 5 | AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 28 | free\_spawn \> 5 | AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 A\_Freed\_Soul · 88093, 0, 0, NPC.X, NPC.Y+5, NPC.Z, NPC.Heading |
| event\_combat · 39 | e.joined | stop\_timer "depop" |
| event\_combat · 41 | otherwise | set\_timer "depop", 300000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I03410

**failed crypt raider** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/failed_crypt_raider.lua)

NPC candidates 88091, 88092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/failed_crypt_raider.lua#L5) feel, mist |

## I03411

**spectral librarian** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/spectral_librarian.lua)

NPC candidates 88061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Dull Diamond #10631 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/spectral_librarian.lua#L9) trapped, place, idea • SummonItem Enchanted Diamond #10618 • AddToHateList player, 1 • spawn2 enraged\_spectral\_librarian · 88087, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03412

**tortured librarian** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/tortured_librarian.lua)

NPC candidates 88055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/tortured_librarian.lua#L7) taken · request |
| event\_trade · 13 | Venril the Chief #18069 + Before Green #18068 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaesora/tortured_librarian.lua#L14) Something, existence, appeared, smells, death, fades · conflict • depop\_with\_timer • SummonItem Large Tassel Bookmark #12889 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

