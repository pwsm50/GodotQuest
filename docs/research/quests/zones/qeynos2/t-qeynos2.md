# North Qeynos · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a sewer rat](#t03719) · [Aenia Ghenson](#t03637) · [Astaed Wemor](#t03638) · [Brohan Ironforge](#t03639) · [Camlend Serbold](#t03640) · [Corporal Lancot](#t03641) · [Crow](#t03642) · [Davloran Girionlis](#t03643) · [Dranom Ghenson](#t03644) · [Dren Ironforge](#t03645) · [Enic Ruklin](#t03646) · [Faldor Hendrys](#t03647) · [Felodius Sworddancer](#t03648) · [Filian Weagleross](#t03649) · [Fippy Darkpaw](#t03650) · [Flynn Merrington](#t03651) · [Gerault Takenmaul](#t03652) · [Ghil Starn](#t03653) · [Grarrax Darkpaw](#t03654) · [Guard Aerryn](#t03655) · [Guard Buce](#t03656) · [Guard Deregan](#t03657) · [Guard Drath](#t03658) · [Guard Elron](#t03659) · [Guard Erabb](#t03660) · [Guard Furithane](#t03661) · [Guard Gehnus](#t03662) · [Guard Ginton](#t03663) · [Guard Hewet](#t03664) · [Guard Hezlan](#t03665) · [Guard Imkar](#t03666) · [Guard Liben](#t03667) · [Guard Obyn](#t03668) · [Guard Rashik](#t03669) · [Guard Shorm](#t03670) · [Guard Simkin](#t03671) · [Guard Treitan](#t03672) · [Guard Vaskif](#t03673) · [Guard Wefnin](#t03674) · [Guard Weleth](#t03675) · [Hanns Krieghor](#t03676) · [Hurrieta Ironforge](#t03677) · [Jaylia the Faithful](#t03678) · [Jracol Brestiage](#t03679) · [Kane Bayle](#t03680) · [Knargon Lanenda](#t03681) · [Lashun Novashine](#t03682) · [Leanon Ruksey](#t03683) · [Lieutenant Dagarok](#t03684) · [LuSun](#t03685) · [Moodoro Finharn](#t03686) · [Nax Ghruna](#t03687) · [Nerissa Clothspinner](#t03688) · [Nixx Darkpaw](#t03689) · [Nomsoe Jusagta](#t03690) · [Pelshia Thuxpire](#t03691) · [Phin Esrinap](#t03692) · [Priestess Caulria](#t03693) · [Priestess Jahnda](#t03694) · [Queen Klicnik](#t03695) · [Quinon Hulleaf](#t03696) · [Reldin Harkolis](#t03697) · [Rendallen Ironforge](#t03698) · [Renux Herkanor](#t03699) · [research](#t03720) · [Rineval Talyas](#t03700) · [Rodgar the Tall](#t03701) · [Roesager Thusten](#t03702) · [Sabnie Blagard](#t03703) · [script init](#t03721) · [Seta Bakindo](#t03704) · [Shenro Kazpur](#t03705) · [Sneed Galliway](#t03706) · [Suuspa Clanim](#t03707) · [Svena Ironforge](#t03708) · [Togahn Sorast](#t03709) · [Tomer Instogle](#t03710) · [Tonmerk Plorsin](#t03711) · [Tubal Weaver](#t03712) · [Tyokan Mekase](#t03713) · [Umvera Dekash](#t03714) · [Vegalys Keldrane](#t03715) · [Whysia Flock](#t03716) · [Zannsin Resdinet](#t03717) · [Ziska Ironforge](#t03718)

## T03719

**a sewer rat** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/a_sewer_rat.lua)

NPC candidates 2175

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/a_sewer_rat.lua#L8) squeaks, wanders |

## T03637

**Aenia Ghenson** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Aenia_Ghenson.lua)

NPC candidates 2096

**Inputs** · hail / boyfriend / oh glistening crimson rose, you would be such a catch. oh beautiful thornless rose, your essence has no match

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Aenia_Ghenson.lua#L3) \[boyfriend\] · Aenia, Dranom, overprotective, boyfriend, daughter, sitting, soooooo · greeting |
| event\_say · 4 | e.message:findi("boyfriend") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Aenia_Ghenson.lua#L5) Behroe, Dlexon, boyfriend's, together, haven't, dreamy, father |
| event\_say · 6>7 | e.message:findi("oh glistening crimson rose, you would be such a catch. oh beautiful thornless rose, your essence has no match") → player:GetFaction(NPC) \> 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Aenia_Ghenson.lua#L8) Heh, surprised, you've, alive, done |
| event\_say · 6>9 | e.message:findi("oh glistening crimson rose, you would be such a catch. oh beautiful thornless rose, your essence has no match") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Aenia_Ghenson.lua#L10) Behroe, quickly, returns, father, forget, friend · request, gratitude, question · variable • SummonCursorItem Letter to Behroe #18027 |

## T03638

**Astaed Wemor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua)

NPC candidates 2100

**Inputs** · hail / here to pray / assist the temple / traveling afar / staying close to qeynos / Lempeck Hargrin / bertoxxulous \| plaguebringer / rodcet / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L5) \[here to pray / here to assist the temple\] · Astaed, Wemor, Paladins, Temple, Life, Prime, Healer, all-giving, defenders, assist, pray · greeting, question |
| event\_say · 6 | e.message:findi("here to pray") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L7) Fill, silently, breath, life, pray, soul · variable |
| event\_say · 8 | e.message:findi("assist the temple") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L9) \[traveling afar / staying close to Qeynos\] · Qeynos, congregation, assistance, traveling, require, staying · question |
| event\_say · 10>11 | e.message:findi("traveling afar") → player:GetFactionValue(NPC) \>= 150 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L12) Rivervale, Kizzie, Mintopp, Temple, Life, ingredient, halflings, merchant, yourself, require · directions |
| event\_say · 10>13 | e.message:findi("traveling afar") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L14) Prime, Healer, Priestess, Caulria, diseased, animals, dislike, ridding, service · standing |
| event\_say · 10>15 | e.message:findi("traveling afar") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L16) Foolish, Prime, Healer, followers, amongst, person, trust, word · standing |
| event\_say · 18>19 | e.message:findi("staying close to qeynos") → player:GetFactionValue(NPC) \>= 150 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L20) Nerissa, Clothspinner, distraught, console, members, noticed, priests |
| event\_say · 18>21 | e.message:findi("staying close to qeynos") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L22) Prime, Healer, Priestess, Caulria, diseased, animals, dislike, ridding, service · standing |
| event\_say · 18>23 | e.message:findi("staying close to qeynos") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L24) Foolish, Prime, Healer, followers, amongst, person, trust, word · standing |
| event\_say · 26 | e.message:findi("Lempeck Hargrin") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L27) \[traveling afar\] · Lempeck, assistance, traveling, promised, retrieve, deliver · request, question |
| event\_say · 28 | e.message:findi("bertoxxulous") or e.message:findi("plaguebringer") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L29) Bertoxxulous, Rodcet, Nife, Bloodsabers, Temple, Life, perfection, followers, disease, mutates, plague |
| event\_say · 30 | e.message:findi("rodcet") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L31) Rodcet, Nife, Prime, Healer, Temple, Life, originates, maintains, necessary, whatever, ailment · conflict |
| event\_say · 32 | e.message:findi("heal") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L33) Brother, Tonmerk, Plorsin, request, speak |
| event\_trade · 40 | player:GetFactionValue(NPC) \>= 0 and A tattered note #18862 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L41) Nerissa, fighting, helped, reward, useful, fight · directions, gratitude • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 2 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward pool Bronze Warhammer #6022 \| Bronze Flail #6023 \| Bronze Morning Star #6024 \| Bronze Warclub #6025 · XP 4000 · coin 0c math.random(15)s math.random(10)g 0p |
| event\_trade · 49 | player:GetFactionValue(NPC) \>= 150 and Honey Jum #13952 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L50) Rodcet, Nife, Let's, Lempeck, Hargrin, Karana, Run, congregation, everything, between, disease, amount · directions • Faction Priests of Life #341 20 • Faction Knights of Thunder #280 6 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -5 • Faction Antonius Bayle #219 3 • QuestReward pool Prime Healer Potion #13954 \| Prime Healer Potion #13955 · XP 1000 · coin 0c math.random(10)s 0g 0p |
| event\_trade · 58 | player:GetFactionValue(NPC) \>= 150 and Rusty Scythe #13970 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Astaed_Wemor.lua#L59) \[recharge the Shining Star of Life\] · Lempeck, Shining, Star, Life, Whysia, preserving, storehouse, battle's, donation, recharge · request, directions, gratitude • Faction Priests of Life #341 20 • Faction Knights of Thunder #280 6 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -5 • Faction Antonius Bayle #219 3 • QuestReward Shining Star of Light #6356 · XP 1000 · coin 0c math.random(10)s math.random(10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03639

**Brohan Ironforge** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Brohan_Ironforge.lua)

NPC candidates 2057

**Inputs** · hail / sorrow / daughter / tayla / hurrieta / favor / too busy / weleana / ton

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Brohan_Ironforge.lua#L3) \[sorrow\] · thoughts, sorrow, alone, heart, leave · standing |
| event\_say · 4 | e.message:findi("sorrow") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Brohan_Ironforge.lua#L5) \[daughter / Tayla / do a favor / too busy\] · Tayla, daughter, someone, return, favor, busy · request, directions, question |
| event\_say · 6 | e.message:findi("daughter") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Brohan_Ironforge.lua#L7) \[Weleana\] · Tayla, Unlike, Weleana, different, physicaly, daughter, marriage, youngest |
| event\_say · 8 | e.message:findi("tayla") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Brohan_Ironforge.lua#L9) Tayla, Kelethin, Apparently, Qeynos, daughters, citizens, informed, runaway, among |
| event\_say · 10 | e.message:findi("hurrieta") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Brohan_Ironforge.lua#L11) Hurrieta, Tayla, accepting, children, repulsed, together, believe |
| event\_say · 12 | e.message:findi("favor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Brohan_Ironforge.lua#L13) Tayla, Ironforge, Nektulos, blacksmith, daughter, worthy, proof, fine · request, directions, standing |
| event\_say · 14 | e.message:findi("too busy") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Brohan_Ironforge.lua#L15) Adventurers, themselves, understand, nothing, worry |
| event\_say · 16 | e.message:findi("weleana") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Brohan_Ironforge.lua#L17) \[Hurrieta\] · Weleana, Tayla, Unfortunately, Jaggedpine, Hurrieta, beautiful, attacked, creature, daughter, enormous · conflict |
| event\_say · 18 | e.message:findi("ton") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Brohan_Ironforge.lua#L19) Ton, Firepride, blacksmiths, believes, braggart, finest, quite |
| event\_trade · 26 | Sealed Letter #18863 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Brohan_Ironforge.lua#L27) Tayla, deserves, promised, yourself, reward, uphold · gratitude • Faction Merchants of Qeynos #291 50 • Faction Circle of Unseen Hands #223 -10 • Faction Antonius Bayle #219 7 • Faction Coalition of Tradefolk #229 5 • Faction Guards of Qeynos #262 10 • QuestReward pool Combine Long Sword #5303 \| Combine Two Handed Sword #5304 \| Combine Short Sword #5305 \| Combine Scimitar #5313 \| Combine Warhammer #6303 \| Combine Morning Star #6311 \| Combine Great Staff #6312 \| Combine Dagger #7300 \| Combine Spear #7301 \| Combine Rapier #7311 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03640

**Camlend Serbold** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua)

NPC candidates 2092

**Inputs** · hail / rodcet / bloodsaber / bertox / lord grimrot / linarius / defend life

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L5) \[Rodcet Nife\] · Camlend, Serbold, Temple, Life, Together, Rodcet, Nife, righteous, paladins, clerics, defend, leader · variable |
| event\_say · 6 | e.message:findi("rodcet") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L7) Rodcet, Nife, Prime, Healer, beating, perfect, someday, assure, begins · question |
| event\_say · 8 | e.message:findi("bloodsaber") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L9) Bloodsabers, Bertoxxulous, Qeynos, existence, followers, beyond, inside, rumors · directions, question |
| event\_say · 10 | e.message:findi("bertox") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L11) You'd, Lord, Disease, reached, whisper, temple, within, lands |
| event\_say · 12 | e.message:findi("lord grimrot") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L13) \[defend life\] · Lord, Grimrot, Bloodsabers, shadowknight, powerful, working, defend, knight · question |
| event\_say · 14 | e.message:findi("linarius") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L15) Captain, Linarius, Graffe, Qeynos, Plains, Karana, headquartered, activity, concern, informs, outside |
| event\_say · 16>17 | e.message:findi("defend life") → player:GetFactionValue(NPC) \>= 1000 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L18) Plains, Karana, Somewhere, Lord, Grimrot, Bloodsabers, absorbed, darkness, hatching, rewarded, little · request, directions, conflict |
| event\_say · 16>19 | e.message:findi("defend life") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L20) Temple, Life, entrusted, delicate, members, friend, matter |
| event\_say · 16>21 | e.message:findi("defend life") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L22) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_trade · - | — | [L30 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L30) Lord, Grimrot's, Pestilence, misshapen, scythe, heart, both |
| event\_trade · 32 | A tattered note #18711 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L33) Temple, Life, Pain, Davloran, Girionlis, everywhere, gratifying, represent, seemingly, disease · greeting, conflict • Faction Priests of Life #341 100 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 50 • Faction Bloodsabers #221 -25 • Faction Antonius Bayle #219 15 • QuestReward Faded Tunic\* #13506 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 41 | player:GetFactionValue(NPC) \>= 1000 and Pestilence Scythe #13324 + Decaying Heart #13325 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Camlend_Serbold.lua#L42) Lord, Grimrot's, shadowknights, appreciation, devotion, present, service · gratitude • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 2 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward Aegis of Life #12238 · XP 1000 · coin 0c 0s 0g math.random(5)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03641

**Corporal Lancot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Corporal_Lancot.lua)

NPC candidates 2097

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Corporal_Lancot.lua#L3) Qeynos, Blackburrow, Captain, Tillin, Hall, Steel, against, welcome, gnolls, fight, city · greeting · variable |

## T03642

**Crow** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua)

NPC candidates 2063

**Inputs** · hail / brew / kane

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -200 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua#L4) Crow's, selection, thirsty, welcome, brews, ales · greeting |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua#L6) Heh, surprised, you've, alive, done |
| event\_say · 8>9 | e.message:findi("brew") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua#L10) Serpent's, Spine, Been, Especially, Irontoe, drunkards, personal, keeping, running, trouble |
| event\_say · 8>11 | e.message:findi("brew") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua#L12) Heh, surprised, you've, alive, done |
| event\_say · 14 | e.message:findi("kane") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua#L15) \[Crow's special brew\] · Yeah, Kane's, Crow's, someone, special, cases, needs, brew · directions |
| event\_trade · 23 | A Tattered Leather Pouch #17600 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua#L24) Rat's, Peh, useless, drinks, gets, gold · trade, question • Faction Circle of Unseen Hands #223 2 • Faction Merchants of Qeynos #291 -1 • Faction Corrupt Qeynos Guards #230 1 • Faction Guards of Qeynos #262 -1 • Faction Kane Bayle #273 1 • QuestReward Crow's Special Brew #13901 · XP 250 · coin 0c 0s math.random(8)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 40 | e.signal == 1 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua#L41) Sabs · question • signal Sabnie\_Blagard · 2083, 2 |
| event\_signal · 43 | e.signal == 2 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua#L44) question • signal Sabnie\_Blagard · 2083, 5 |
| event\_signal · 46 | e.signal == 3 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua#L47) Excellent, Highpass, protection, merchants, happens, operate, support |
| event\_signal · 54 | e.signal == 4 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua#L55) Anything, love |
| event\_signal · 56 | e.signal == 5 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Crow.lua#L57) Bwah, Flynn, love |

## T03643

**Davloran Girionlis** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua)

NPC candidates 2043

**Inputs** · hail / recruit / paladin of rodcet / ready to begin / helm / bracer / armguard / boot / greave / gauntlet / breastplate / job / necessary supplies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L3) \[recruits\] · Davloran, Girionlis, Holy, Knight, Prime, Healer, Rodcet, Nife, Nowadays, Temple, Life, unimaginable, responsible, fighting · variable |
| event\_say · 4 | e.message:findi("recruit") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L5) \[Paladin of Rodcet\] · Paladin, Rodcet, developed, exercises, gathering, entering, paladins |
| event\_say · 6 | e.message:findi("paladin of rodcet") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L7) \[ready to begin your exercises\] · Fantastic, Lightbringers, Assembly, Kit, Certain, Armor, appropriate, quantities, exercises, materials, combined · request · variable |
| event\_say · 8 | e.message:findi("ready to begin") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L9) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Lightbringers, Assembly, Kit, Platemail, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, specific, provide, recipes · request · variable • SummonCursorItem Lightbringers Assembly Kit #17266 |
| event\_say · 11 | e.message:findi("helm") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L12) 2, Bricks, Crude, Iron, 1, Whiskered, Bat, Backbone, Chunk, Meat, Ale, Helm, Lightbringer, assembly • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 14 | e.message:findi("bracer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L15) 1, Bricks, Crude, Iron, Skeleton, Tibia, Gnoll, Pup, Scalp, Ale, Bracer, Lightbringer, assembly, material • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 17 | e.message:findi("armguard") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L18) 2, Bricks, Crude, Iron, Fire, Beetle, Carapaces, 1, Gnoll, Jawbone, Raw, Bamboo, Armguards, Lightbringer • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 20 | e.message:findi("boot") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L21) 3, Bricks, Crude, Iron, 1, Wisp, Essence, 2, Rat, Eyes, Boots, Lightbringer, assembly, material • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 23 | e.message:findi("greave") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L24) 4, Bricks, Crude, Iron, 1, Lion, Tail, Ruined, Cat, Pelt, Bottle, Lightstone, Greaves, Lightbringer • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 26 | e.message:findi("gauntlet") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L27) 3, Bricks, Crude, Iron, 1, Black, Wolf, Tooth, Mist, Pelt, 2, Spider, Legs, Gauntlets • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 29 | e.message:findi("breastplate") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L30) \[job\] · 5, Bricks, Crude, Iron, 1, Rat, Eyes, Fire, Beetle, Eye, Golden, Bandit, Tooth, Medium • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 32 | e.message:findi("job") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L33) \[gather the necessary supplies\] · However, blacksmithing, discovered, construct, exercises, necessary · request |
| event\_say · 34 | e.message:findi("necessary supplies") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L35) That's, 2, Flawless, Gnoll, Hides, Wisp, Essences, willingness, available, newcomers, together, applaud · request · variable |
| event\_trade · 42 | Wisp Essence #27399 + Wisp Essence #27399 + Flawless Gnoll Hides #27417 + Flawless Gnoll Hides #27417 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Davloran_Girionlis.lua#L43) Its, Smithing, Rodcet, gratitude, materials, remaining, exactly, behold · variable • Faction Knights of Thunder #280 10 • Faction Bloodsabers #221 -10 • Faction Priests of Life #341 7 • Faction Guards of Qeynos #262 7 • QuestReward Rodcet Nife Defenders Blade #27490 · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03644

**Dranom Ghenson** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Dranom_Ghenson.lua)

NPC candidates 2095

**Inputs** · hail / aenia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Dranom_Ghenson.lua#L3) \[Aenia\] · Dranom, Ghenson, Aenia, Freeport, Qeynos, hopefully, business, daughter, horrible, myself · greeting, trade · variable |
| event\_say · 4 | e.message:findi("aenia") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Dranom_Ghenson.lua#L5) Aenia, Behroe, beautiful, certainly, so-called, standards, daughter |

## T03645

**Dren Ironforge** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Dren_Ironforge.lua)

NPC candidates 2070

**Inputs** · hail / Antonian Weapons / Antonian javelins / Antonian long swords / wares / lanhern

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Dren_Ironforge.lua#L3) \[wares / Antonian Weapons\] · Ironforge's, Antonian, Weapons, crafting, welcome, makers, things, learn · greeting, question |
| event\_say · 4 | e.message:findi("Antonian Weapons") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Dren_Ironforge.lua#L5) \[Antonian javelins / Antonian long swords\] · Antonian, Antonius, Bayle, You'll, Norrath, Qeynos, Royal, craftsmanship, crafting, greatest, javelins, personal · directions |
| event\_say · 6 | e.message:findi("Antonian javelins") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Dren_Ironforge.lua#L7) Antonian, competitions, crafted, javelin, perfect, precise |
| event\_say · 8 | e.message:findi("Antonian long swords") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Dren_Ironforge.lua#L9) Antonian, enchanted, creation, standard, crafted, emerald |
| event\_say · 10 | e.message:findi("wares") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Dren_Ironforge.lua#L11) Simply, Weapons, necessary, pole-arms, smithing, pommels, require |
| event\_say · 12 | e.message:findi("lanhern") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Dren_Ironforge.lua#L13) Qeynos, daughter, homely, armor, maker, south · directions |

## T03646

**Enic Ruklin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Enic_Ruklin.lua)

NPC candidates 2039

**Inputs** · hail / problem / pool of jahnda / koalindl / frostbite / donation.\* temple.\* thunder \| donate.\* temple.\* thunder

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Enic_Ruklin.lua#L3) \[problem\] · Temple, Life, Rodcet, Nife, disturbances, grounds, problem, attend, course · greeting |
| event\_say · 4 | e.message:findi("problem") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Enic_Ruklin.lua#L5) \[Pool of Jahnda / Frostbite / Koalindl\] · Pool, Jahnda, Frostbite, Koalindl, protecting, respected, rewarded, another, charged |
| event\_say · 6 | e.message:findi("pool of jahnda") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Enic_Ruklin.lua#L7) \[Koalindl\] · Pool, Jahnda, Koalindl, Prime, Healer, created, public, sacred, visits, every |
| event\_say · 8 | e.message:findi("koalindl") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Enic_Ruklin.lua#L9) Koalindl, Priestess, Jahnda, Prime, Healer, Rodcet, Nife, Priests, Life, called, health, plane, wrath, down · request, hunt |
| event\_say · 10 | e.message:findi("frostbite") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Enic_Ruklin.lua#L11) Frostbite, Halas, barbarian, frequent, belongs, coming, visits |
| event\_say · 12 | e.message:findi("donation.\* temple.\* thunder") or e.message:findi("donate.\* temple.\* thunder") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Enic_Ruklin.lua#L13) Knights, Thunder, respected, order, glad • SummonCursorItem A Donation #13292 |
| event\_trade · 21 | player:GetFactionValue(NPC) \>= 100 and Koalindl Fish #13383 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Enic_Ruklin.lua#L22) Every, Koalindl, Rodcet, Nife, Nothing, accounted, gratitude, pleased, friend, reward · gratitude • Faction Priests of Life #341 100 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 50 • Faction Bloodsabers #221 -25 • Faction Antonius Bayle #219 15 • QuestReward pool Band of Rodcet Nife #13297 \| Prayer Beads #13296 · XP 5850 · coin 0c 0s math.random(20)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03647

**Faldor Hendrys** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Faldor_Hendrys.lua)

NPC candidates 2140

**Inputs** · hail / tunare \| stormhammer \| eye

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Faldor_Hendrys.lua#L3) Can't, drinking, belong, myself, leave, ready · standing, question |
| event\_say · 4 | e.message:findi("tunare") or e.message:findi("stormhammer") or e.message:findi("eye") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Faldor_Hendrys.lua#L5) babbling, listen, buddy, leave, you'd · standing |

## T03648

**Felodius Sworddancer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Felodius_Sworddancer.lua)

NPC candidates 2060

**Inputs** · hail / story / gnome / forest / excitement / entrance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Felodius_Sworddancer.lua#L3) \[story\] · Felodius, Sworddancer, storyteller, travelling, historian, story, care · greeting, question · variable |
| event\_say · 4 | e.message:findi("story") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Felodius_Sworddancer.lua#L5) \[gnome\] · kobold, legend, cried, gnome, story · question |
| event\_say · 6 | e.message:findi("gnome") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Felodius_Sworddancer.lua#L7) \[forest\] · Anon, Faydark, clockworks, ak'anon, decided, kobolds, outside |
| event\_say · 8 | e.message:findi("forest") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Felodius_Sworddancer.lua#L9) \[excitement\] · Kobolds, Anon, excitement, direction, dragging, laughing, sprinted · hunt |
| event\_say · 10 | e.message:findi("excitement") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Felodius_Sworddancer.lua#L11) \[entrance\] · Angered, Anon, attacking, entrance, stations, ak'anon, another |
| event\_say · 12 | e.message:findi("entrance") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Felodius_Sworddancer.lua#L13) Kobolds, clockwork, following, screamed, vicious, fixing |

## T03649

**Filian Weagleross** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua)

NPC candidates 2042

**Inputs** · hail / important duties / young cleric of rodcet / magical item / helm / bracer / armguard / boot / greave / gauntlet / breastplate / what delivery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L3) \[important duties\] · Pleased, Filian, Weagleross, High, Priest, Rodcet, Nife, important, business, glorious, recently, duties · variable |
| event\_say · 4 | e.message:findi("important duties") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L5) \[young cleric of Rodcet\] · Temple, Life, Norrath, Rodcet, adventurer, dedicated, important, perilious, ensuring · directions, standing |
| event\_say · 6 | e.message:findi("young cleric of rodcet") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L7) \[magical items\] · Cleric, Rodcet, Nife, development, exercises, important, specific, training |
| event\_say · 8 | e.message:findi("magical item") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L9) \[want / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Prime, Healers, Mail, Kit, Healer, Initiate, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, materials · request • SummonCursorItem Prime Healers Assembly Kit #17267 |
| event\_say · 11 | e.message:findi("helm") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L12) 2, Bricks, Crude, Iron, Ore, 1, Piece, Rat, Fur, Chunk, Meat, Helm, Prime, Healer • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 14 | e.message:findi("bracer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L15) 1, Brick, Crude, Iron, Ore, Brown, Bear, Femur, Giant, Rat, Ear, Bracer, Prime, Healer • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 17 | e.message:findi("armguard") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L18) 2, Bricks, Crude, Iron, Ore, King, Snake, Scales, 1, Rat, Whiskers, Large, Myotis, Bat • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 20 | e.message:findi("boot") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L21) 3, Bricks, Crude, Iron, Ore, 1, Severed, Gnoll, Foot, 2, King, Snake, Jawbones, Large • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 23 | e.message:findi("greave") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L24) 4, Bricks, Crude, Iron, Ore, 1, Bear, Meat, Giant, Fire, Beetle, Leg, Young, Plains • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 26 | e.message:findi("gauntlet") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L27) 3, Bricks, Crude, Iron, Ore, 1, Spider, Legs, Lion, Tooth, Wolf, Meat, Bandit, Sash • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 29 | e.message:findi("breastplate") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L30) \[delivery\] · 5, Bricks, Crude, Iron, Ore, 1, High, Quality, Cat, Pelt, Golden, Bandit, Tooth, Shadow • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 32 | e.message:findi("what delivery") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Filian_Weagleross.lua#L33) Blackburrow, Gnolls, 1, Perfect, Gnoll, Skin, 2, Severed, Paws, stockpiling, rewarded, scouting, supplies, upcoming · request, conflict • SummonCursorItem Bag of Rations #27498 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03650

**Fippy Darkpaw** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Fippy_Darkpaw.lua)

NPC candidates 2174

See the source for control flow or shared behavior.

## T03651

**Flynn Merrington** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Flynn_Merrington.lua)

NPC candidates 2091

**Inputs** · hail / mira.\* tax / gnoll loving weakling.\* feet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Flynn_Merrington.lua#L4) Fish's, regulars, another, chump, gnoll, likes |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Flynn_Merrington.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8 | e.message:findi("mira.\* tax") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Flynn_Merrington.lua#L9) \[gnoll loving weakling who isn't fit to comb my feet\] · Yeah, merchant's, weakling, little, loving, gnoll · request, question |
| event\_say · 10 | e.message:findi("gnoll loving weakling.\* feet") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Flynn_Merrington.lua#L12) Heh, weakling, loving, gnoll, isn't, bwah · question · variable • Faction Circle of Unseen Hands #223 -1 • SummonCursorItem Sayer's Tax Payment #13174 • signal Sabnie\_Blagard · 2083, 6 • signal Crow · 2063, 5 • signal Moodoro\_Finharn · 2040, 1 |
| event\_trade · 23 | Erud's Tonic #13122 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Flynn_Merrington.lua#L24) That's, cutting, middle, thanks, beat, chum · gratitude • Faction Circle of Unseen Hands #223 -20 • Faction Merchants of Qeynos #291 3 • Faction Corrupt Qeynos Guards #230 -3 • Faction Guards of Qeynos #262 3 • Faction Kane Bayle #273 -2 • QuestReward Label of Erud's Tonic #13123 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Flynn_Merrington.lua#L37) Erudites, handle, liquor, feed, fish |
| event\_signal · - | — | signal Moodoro\_Finharn · 2040, 1 |

## T03652

**Gerault Takenmaul** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Gerault_Takenmaul.lua)

NPC candidates 2065

**Inputs** · hail / treant wood / donate \| donation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Gerault_Takenmaul.lua#L3) Antonica, browse, finest, boots, feel, free · greeting |
| event\_say · 4 | e.message:findi("treant wood") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Gerault_Takenmaul.lua#L5) Looking, Treant, Ask, Rodgar, material, upstairs, believe, work · question |
| event\_say · 6 | e.message:findi("donate") or e.message:findi("donation") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Gerault_Takenmaul.lua#L7) Rodgar, haven't, coins, spare, works |

## T03653

**Ghil Starn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ghil_Starn.lua)

NPC candidates 2084

**Inputs** · hail / den / Hanns / captain rohand / package

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ghil_Starn.lua#L3) \[Hanns / Denny-boy\] · Ghil, Hanns, Together, Qeynos, Anyway, Denny-boy, competition, business, shipment, anymore, getting |
| event\_say · 4>5 | e.message:findi("den") → player:GetFaction(NPC) \<= 5 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ghil_Starn.lua#L6) \[Captain Rohand / package\] · Den, Magason, Captain, Rohand, Qeynos, Erudin, package, shipped, someone, docks, works · directions |
| event\_say · 4>7 | e.message:findi("den") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ghil_Starn.lua#L8) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 10>11 | e.message:findi("Hanns") → player:GetFaction(NPC) \<= 5 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ghil_Starn.lua#L12) Hanns, Glad, cutthroats, ruthless, blade, i've, most |
| event\_say · 10>13 | e.message:findi("Hanns") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ghil_Starn.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 16 | e.message:findi("captain rohand") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ghil_Starn.lua#L17) Captain, Rohand, Mermaid's, Lure, Odus, merchants, trades, goods, runs |
| event\_say · 18>19 | e.message:findi("package") → player:GetFaction(NPC) \<= 5 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ghil_Starn.lua#L20) Den, Odus, whatever, package, someone, favor, he'll · request • SummonCursorItem Package for Den #13784 |
| event\_say · 18>22 | e.message:findi("package") → otherwise | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ghil_Starn.lua#L23) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 30 | player:GetFaction(NPC) \<= 5 and Note for Ghil #18796 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ghil_Starn.lua#L31) efforts, members, trusted, gloves, trust · request, standing · variable • Faction Circle of Unseen Hands #223 100 • Faction Merchants of Qeynos #291 -15 • Faction Corrupt Qeynos Guards #230 15 • Faction Guards of Qeynos #262 -15 • Faction Kane Bayle #273 10 • QuestReward Brown Leather Gloves #1049 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03654

**Grarrax Darkpaw** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Grarrax_Darkpaw.lua)

NPC candidates 2103

See the source for control flow or shared behavior.

## T03655

**Guard Aerryn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua)

NPC candidates 2121

**Inputs** · hail / prime healer / disease of evil that is spreading / bloody saber / blackburrow \| gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 18 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L3) Commander, Bayle, Irontoe, Crow's, trouble-making, anything, sneaking, noticed, strange · question • signal Guard\_Hezlan · 2094, 1 |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L10) \[Prime Healer\] · Prime, Healer, patrol, sorry, chat, walk · greeting · variable |
| event\_say · 11 | e.message:findi("prime healer") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L12) \[disease of evil that is spreading\] · Rodcet, Nife, Prime, Healer, Qeynos, North, Norrath, dedicated, spreading, follower, strength, disease · directions |
| event\_say · 13 | e.message:findi("disease of evil that is spreading") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L14) \[bloody saber\] · Priests, Life, Bertoxxulous, Plaguebringer, Qeynos, followers, forehead, bloated, several, working |
| event\_say · 15 | e.message:findi("bloody saber") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L16) Bertoxxulous, Bloodsabers, Plains, Karana, Qeynos, shadowknights, necromancers, somewhere, clerics, rumored |
| event\_say · 17 | e.message:findi("blackburrow") or e.message:findi("gnoll") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L18) Priests, Life, Sabertooths, Blackburrow, Rodcet, campaign, diseases, infected, against, believe |
| event\_say · 19 | e.message:findi("weapon") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L20) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 21 | e.message:findi("order of the three") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L22) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 23 | e.message:findi("monk guild") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L24) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 25 | e.message:findi("bank") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L26) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 27 | e.message:findi("port") or e.message:findi("dock") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L28) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 29 | e.message:findi("kane") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L30) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 31 | e.message:findi("circle.\* unseen hand") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L32) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 33 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L34) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 35 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L36) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 37 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L38) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 39 | e.message:findi("jaggedpine treefolk") | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L40) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 41 | e.message:findi("linarius") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L42) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 43 | e.message:findi("south qeynos") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L44) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 45 | e.message:findi("inn") or e.message:findi("rest") | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L46) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 47 | e.message:findi("antonius") | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L48) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 49 | e.message:findi("tillin") | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Aerryn.lua#L50) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |

## T03656

**Guard Buce** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua)

NPC candidates 2016

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L3) While, citizen, protect, talking, breath, taken · greeting |
| event\_say · 4 | e.message:findi("weapon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L5) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 6 | e.message:findi("order of the three") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L7) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 8 | e.message:findi("monk guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L9) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L11) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 12 | e.message:findi("port") or e.message:findi("dock") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L13) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 14 | e.message:findi("kane") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L15) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 16 | e.message:findi("circle.\* unseen hand") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L17) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 18 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L19) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 20 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L21) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 22 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L23) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 24 | e.message:findi("jaggedpine treefolk") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L25) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 26 | e.message:findi("linarius") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L27) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 28 | e.message:findi("south qeynos") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L29) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 30 | e.message:findi("inn") or e.message:findi("rest") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L31) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 32 | e.message:findi("antonius") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L33) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 34 | e.message:findi("tillin") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L35) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 36 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Buce.lua#L37) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |

## T03657

**Guard Deregan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua)

NPC candidates 2117

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L3) Deregan, adventurer, childlike, yourself, appear, course · greeting · variable |
| event\_say · 4 | e.message:findi("weapon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L5) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 6 | e.message:findi("order of the three") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L7) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 8 | e.message:findi("monk guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L9) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L11) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 12 | e.message:findi("port") or e.message:findi("dock") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L13) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 14 | e.message:findi("kane") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L15) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 16 | e.message:findi("circle.\* unseen hand") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L17) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 18 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L19) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 20 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L21) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 22 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L23) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 24 | e.message:findi("jaggedpine treefolk") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L25) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 26 | e.message:findi("linarius") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L27) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 28 | e.message:findi("south qeynos") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L29) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 30 | e.message:findi("inn") or e.message:findi("rest") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L31) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 32 | e.message:findi("antonius") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L33) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 34 | e.message:findi("tillin") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L35) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 36 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Deregan.lua#L37) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |

## T03658

**Guard Drath** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua)

NPC candidates 2013

**Inputs** · hail / queen \| beetle / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L3) population, sightings, careful, control, keeping · warning, greeting · variable |
| event\_say · 4 | e.message:findi("queen") or e.message:findi("beetle") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L5) Queen, Klicnik, adventurers, attacking, nicknamed, flaming, beetle · conflict |
| event\_say · 6 | e.message:findi("weapon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L7) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 8 | e.message:findi("order of the three") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L9) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 10 | e.message:findi("monk guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L11) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 12 | e.message:findi("bank") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L13) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 14 | e.message:findi("port") or e.message:findi("dock") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L15) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 16 | e.message:findi("kane") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L17) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 18 | e.message:findi("circle.\* unseen hand") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L19) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 20 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L21) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 22 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L23) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 24 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L25) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 26 | e.message:findi("jaggedpine treefolk") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L27) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 28 | e.message:findi("linarius") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L29) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 30 | e.message:findi("south qeynos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L31) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 32 | e.message:findi("inn") or e.message:findi("rest") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L33) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 34 | e.message:findi("antonius") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L35) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 36 | e.message:findi("tillin") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L37) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 38 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Drath.lua#L39) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |

## T03659

**Guard Elron** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua)

NPC candidates 2080

**Inputs** · hail / lucie / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L3) \[Lucie\] · Especially, Lucie, concentrate, searching, excuse, can't, sorry · greeting |
| event\_say · 4 | e.message:findi("lucie") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L5) Lucie, Ton, Firepride, Fare, aqueducts, searching, daughter, listens, million · directions · variable |
| event\_say · 6 | e.message:findi("weapon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L7) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 8 | e.message:findi("order of the three") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L9) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 10 | e.message:findi("monk guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L11) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 12 | e.message:findi("bank") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L13) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 14 | e.message:findi("port") or e.message:findi("dock") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L15) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 16 | e.message:findi("kane") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L17) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 18 | e.message:findi("circle.\* unseen hand") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L19) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 20 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L21) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 22 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L23) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 24 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L25) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 26 | e.message:findi("jaggedpine treefolk") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L27) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 28 | e.message:findi("linarius") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L29) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 30 | e.message:findi("south qeynos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L31) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 32 | e.message:findi("inn") or e.message:findi("rest") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L33) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 34 | e.message:findi("antonius") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L35) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 36 | e.message:findi("tillin") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L37) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 38 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L39) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |
| event\_trade · 46 | A Small Tattered Dress #13713 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Elron.lua#L47) Lucie, aqueducts, belonged, coudn't, courage, efforts · request, gratitude, question • Faction Guards of Qeynos #262 5 • Faction Antonius Bayle #219 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction Circle of Unseen Hands #223 -1 • Faction Merchants of Qeynos #291 1 • QuestReward Golden Locket #13188 · XP 5000 · coin 0c math.random(10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03660

**Guard Erabb** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua)

NPC candidates 2120

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L3) Shh, Something, Qeynos, lieutenants, necromancer, suspected, appeared, already · warning, greeting · variable |
| event\_say · 4 | e.message:findi("weapon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L5) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 6 | e.message:findi("order of the three") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L7) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 8 | e.message:findi("monk guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L9) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L11) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 12 | e.message:findi("port") or e.message:findi("dock") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L13) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 14 | e.message:findi("kane") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L15) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 16 | e.message:findi("circle.\* unseen hand") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L17) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 18 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L19) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 20 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L21) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 22 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L23) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 24 | e.message:findi("jaggedpine treefolk") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L25) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 26 | e.message:findi("linarius") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L27) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 28 | e.message:findi("south qeynos") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L29) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 30 | e.message:findi("inn") or e.message:findi("rest") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L31) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 32 | e.message:findi("antonius") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L33) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 34 | e.message:findi("tillin") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L35) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 36 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Erabb.lua#L37) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |

## T03661

**Guard Furithane** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua)

NPC candidates 2116

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L3) You'd, Qeynos, Commander, Kane, patience, ruffians, trouble, better, charge · greeting · variable |
| event\_say · 4 | e.message:findi("weapon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L5) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 6 | e.message:findi("order of the three") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L7) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 8 | e.message:findi("monk guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L9) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L11) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 12 | e.message:findi("port") or e.message:findi("dock") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L13) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 14 | e.message:findi("kane") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L15) Commander, Kane, Bayle, Qeynos, Militia, Antonius, commanding, brother, officer, soldier, younger |
| event\_say · 16 | e.message:findi("circle.\* unseen hand") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L17) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 18 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L19) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 20 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L21) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 22 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L23) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 24 | e.message:findi("jaggedpine treefolk") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L25) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 26 | e.message:findi("linarius") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L27) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 28 | e.message:findi("south qeynos") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L29) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 30 | e.message:findi("inn") or e.message:findi("rest") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L31) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 32 | e.message:findi("antonius") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L33) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 34 | e.message:findi("tillin") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L35) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 36 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Furithane.lua#L37) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |

## T03662

**Guard Gehnus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua)

NPC candidates 2093

**Inputs** · hail / saber \| gnoll \| blackburrow / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L3) Qeynos, Gehnus, Torris, Tubal, Highpass, Hold, advantage, travelers, looking, trading, welcome · greeting · variable |
| event\_say · 4 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L5) Sabertooths, Blackburrow, Captain, Tillin, South, Qeynos, though, trying, fight, hills, thing · request, directions |
| event\_say · 6 | e.message:findi("weapon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L7) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 8 | e.message:findi("order of the three") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L9) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 10 | e.message:findi("monk guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L11) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 12 | e.message:findi("bank") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L13) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 14 | e.message:findi("port") or e.message:findi("dock") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L15) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 16 | e.message:findi("kane") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L17) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 18 | e.message:findi("circle.\* unseen hand") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L19) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 20 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L21) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 22 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L23) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 24 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L25) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 26 | e.message:findi("jaggedpine treefolk") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L27) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 28 | e.message:findi("linarius") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L29) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 30 | e.message:findi("south qeynos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L31) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 32 | e.message:findi("inn") or e.message:findi("rest") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L33) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 34 | e.message:findi("antonius") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L35) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 36 | e.message:findi("tillin") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Gehnus.lua#L37) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |

## T03663

**Guard Ginton** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua)

**Inputs** · hail / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L3) Ginton, Firepride, South, Qeynos, equipment, looking, smithy, owns · directions, greeting · variable |
| event\_say · 4 | e.message:findi("gnoll") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L5) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |
| event\_say · 6 | e.message:findi("weapon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L7) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 8 | e.message:findi("order of the three") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L9) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 10 | e.message:findi("monk guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L11) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 12 | e.message:findi("bank") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L13) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 14 | e.message:findi("port") or e.message:findi("dock") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L15) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 16 | e.message:findi("kane") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L17) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 18 | e.message:findi("circle.\* unseen hand") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L19) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 20 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L21) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 22 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L23) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 24 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L25) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 26 | e.message:findi("jaggedpine treefolk") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L27) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 28 | e.message:findi("linarius") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L29) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 30 | e.message:findi("south qeynos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L31) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 32 | e.message:findi("inn") or e.message:findi("rest") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L33) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 34 | e.message:findi("antonius") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L35) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 36 | e.message:findi("tillin") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L37) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_waypoint\_arrive · 42 | e.wp == 18 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Ginton.lua#L43) Commander, Bayle, Irontoe, Crow's, trouble-making, anything, sneaking, noticed, strange · question • signal Guard\_Hezlan · 2094, 1 |

## T03664

**Guard Hewet** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua)

NPC candidates 2007

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L3) Stay, trouble, duties · variable |
| event\_say · 4 | e.message:findi("weapon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L5) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 6 | e.message:findi("order of the three") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L7) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 8 | e.message:findi("monk guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L9) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L11) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 12 | e.message:findi("port") or e.message:findi("dock") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L13) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 14 | e.message:findi("kane") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L15) Commander, Kane, Bayle, Qeynos, Militia, Antonius, commanding, brother, officer, soldier, younger |
| event\_say · 16 | e.message:findi("circle.\* unseen hand") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L17) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 18 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L19) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 20 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L21) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 22 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L23) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 24 | e.message:findi("jaggedpine treefolk") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L25) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 26 | e.message:findi("linarius") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L27) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 28 | e.message:findi("south qeynos") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L29) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 30 | e.message:findi("inn") or e.message:findi("rest") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L31) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 32 | e.message:findi("antonius") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L33) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 34 | e.message:findi("tillin") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L35) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 36 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hewet.lua#L37) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |

## T03665

**Guard Hezlan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua)

NPC candidates 2094

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L4) Hezlan, Nur, Qeynos, Guard, Antonius, Bayle, Anything, Heh, Sabertooths, Nothing, gratifying, serving, anyone, member · greeting, conflict · variable |
| event\_say · 5 | e.message:findi("weapon") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L6) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 7 | e.message:findi("order of the three") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L8) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 9 | e.message:findi("monk guild") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L10) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 11 | e.message:findi("bank") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L12) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 13 | e.message:findi("port") or e.message:findi("dock") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L14) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 15 | e.message:findi("kane") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L16) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 17 | e.message:findi("circle.\* unseen hand") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L18) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 19 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L20) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 21 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L22) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 23 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L24) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 25 | e.message:findi("jaggedpine treefolk") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L26) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 27 | e.message:findi("linarius") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L28) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 29 | e.message:findi("south qeynos") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L30) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 31 | e.message:findi("inn") or e.message:findi("rest") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L32) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 33 | e.message:findi("antonius") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L34) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 35 | e.message:findi("tillin") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L36) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 37 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L38) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |
| event\_signal · - | — | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Hezlan.lua#L43) business, question, asking, isn't, kind |

## T03666

**Guard Imkar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua)

NPC candidates 2113

**Inputs** · hail / dark force / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L3) \[dark forces\] · Imkar, Qeynos, undisturbed, careful, advice, forces, best · request, warning, greeting · variable |
| event\_say · 4 | e.message:findi("dark force") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L5) Especially, aqueducts, entrances, careful, certain, chills · warning |
| event\_say · 6 | e.message:findi("gnoll") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L7) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |
| event\_say · 8 | e.message:findi("weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L9) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 10 | e.message:findi("order of the three") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L11) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 12 | e.message:findi("monk guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L13) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 14 | e.message:findi("bank") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L15) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 16 | e.message:findi("port") or e.message:findi("dock") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L17) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 18 | e.message:findi("kane") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L19) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 20 | e.message:findi("circle.\* unseen hand") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L21) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 22 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L23) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 24 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L25) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 26 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L27) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 28 | e.message:findi("jaggedpine treefolk") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L29) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 30 | e.message:findi("linarius") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L31) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 32 | e.message:findi("south qeynos") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L33) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 34 | e.message:findi("inn") or e.message:findi("rest") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L35) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 36 | e.message:findi("antonius") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L37) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 38 | e.message:findi("tillin") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Imkar.lua#L39) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |

## T03667

**Guard Liben** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua)

NPC candidates 2122

**Inputs** · hail / wrong crowd / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L3) \[wrong crowd\] · Guard, Liben, Qeynos, careful, knowing, protect, service, streets · warning, greeting · variable |
| event\_say · 4 | e.message:findi("wrong crowd") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L5) Circle, Unseen, Hands, themselves, murderers, thieves, bunch, clear |
| event\_say · 6 | e.message:findi("gnoll") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L7) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |
| event\_say · 8 | e.message:findi("weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L9) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 10 | e.message:findi("order of the three") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L11) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 12 | e.message:findi("monk guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L13) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 14 | e.message:findi("bank") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L15) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 16 | e.message:findi("port") or e.message:findi("dock") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L17) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 18 | e.message:findi("kane") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L19) Commander, Bayle, soldier, gladly, leader, rumors, loyal |
| event\_say · 20 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L21) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 22 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L23) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 24 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L25) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 26 | e.message:findi("jaggedpine treefolk") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L27) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 28 | e.message:findi("linarius") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L29) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 30 | e.message:findi("south qeynos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L31) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 32 | e.message:findi("inn") or e.message:findi("rest") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L33) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 34 | e.message:findi("antonius") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L35) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 36 | e.message:findi("tillin") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Liben.lua#L37) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |

## T03668

**Guard Obyn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua)

NPC candidates 2106

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L3) Obyn, Qeynos, Norrath, guarding, better, myself, best, born · greeting, question · variable |
| event\_say · 4 | e.message:findi("weapon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L5) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 6 | e.message:findi("order of the three") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L7) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 8 | e.message:findi("monk guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L9) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L11) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 12 | e.message:findi("port") or e.message:findi("dock") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L13) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 14 | e.message:findi("kane") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L15) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 16 | e.message:findi("circle.\* unseen hand") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L17) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 18 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L19) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 20 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L21) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 22 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L23) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 24 | e.message:findi("jaggedpine treefolk") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L25) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 26 | e.message:findi("linarius") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L27) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 28 | e.message:findi("south qeynos") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L29) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 30 | e.message:findi("inn") or e.message:findi("rest") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L31) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 32 | e.message:findi("antonius") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L33) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 34 | e.message:findi("tillin") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L35) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 36 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Obyn.lua#L37) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |

## T03669

**Guard Rashik** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua)

NPC candidates 2008

**Inputs** · hail / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L3) Rashik, Hiccs, Qeynos, trouble, welcome, behalf, guards · directions, greeting · variable |
| event\_say · 4 | e.message:findi("gnoll") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L5) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |
| event\_say · 6 | e.message:findi("weapon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L7) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 8 | e.message:findi("order of the three") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L9) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 10 | e.message:findi("monk guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L11) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 12 | e.message:findi("bank") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L13) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 14 | e.message:findi("port") or e.message:findi("dock") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L15) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 16 | e.message:findi("kane") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L17) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 18 | e.message:findi("circle.\* unseen hand") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L19) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 20 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L21) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 22 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L23) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 24 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L25) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 26 | e.message:findi("jaggedpine treefolk") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L27) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 28 | e.message:findi("linarius") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L29) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 30 | e.message:findi("south qeynos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L31) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 32 | e.message:findi("inn") or e.message:findi("rest") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L33) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 34 | e.message:findi("antonius") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L35) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 36 | e.message:findi("tillin") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Rashik.lua#L37) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |

## T03670

**Guard Shorm** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua)

**Inputs** · hail / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L3) Shorm, Clear, bothering, blade, likes, meet, path · question · variable |
| event\_say · 4 | e.message:findi("gnoll") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L5) Heh, business, someone, gnolls, leave, mind · standing, question |
| event\_say · 6 | e.message:findi("weapon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L7) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 8 | e.message:findi("order of the three") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L9) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 10 | e.message:findi("monk guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L11) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 12 | e.message:findi("bank") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L13) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 14 | e.message:findi("port") or e.message:findi("dock") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L15) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 16 | e.message:findi("kane") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L17) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 18 | e.message:findi("circle.\* unseen hand") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L19) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 20 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L21) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 22 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L23) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 24 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L25) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 26 | e.message:findi("jaggedpine treefolk") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L27) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 28 | e.message:findi("linarius") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L29) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 30 | e.message:findi("south qeynos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L31) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 32 | e.message:findi("inn") or e.message:findi("rest") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L33) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 34 | e.message:findi("antonius") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L35) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 36 | e.message:findi("tillin") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Shorm.lua#L37) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |

## T03671

**Guard Simkin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua)

**Inputs** · hail / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L3) Heh, Can't, protecting, weaklings, citizens, guarding, happens · question · variable |
| event\_say · 4 | e.message:findi("gnoll") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L5) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |
| event\_say · 6 | e.message:findi("weapon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L7) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 8 | e.message:findi("order of the three") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L9) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 10 | e.message:findi("monk guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L11) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 12 | e.message:findi("bank") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L13) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 14 | e.message:findi("port") or e.message:findi("dock") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L15) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 16 | e.message:findi("kane") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L17) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 18 | e.message:findi("circle.\* unseen hand") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L19) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 20 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L21) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 22 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L23) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 24 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L25) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 26 | e.message:findi("jaggedpine treefolk") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L27) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 28 | e.message:findi("linarius") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L29) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 30 | e.message:findi("south qeynos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L31) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 32 | e.message:findi("inn") or e.message:findi("rest") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L33) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 34 | e.message:findi("antonius") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L35) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 36 | e.message:findi("tillin") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Simkin.lua#L37) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |

## T03672

**Guard Treitan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua)

NPC candidates 2110

**Inputs** · hail / gnoll / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L3) immediately, citizen, common, leave, place · greeting, standing |
| event\_say · 4 | e.message:findi("gnoll") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L5) Blast, Sabertooths, Surefall, Glade, Talk, Captain, Tillin, South, Qeynos, themselves, whatever, keeping, always, gnolls · directions, standing |
| event\_say · 6 | e.message:findi("weapon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L7) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 8 | e.message:findi("order of the three") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L9) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 10 | e.message:findi("monk guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L11) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 12 | e.message:findi("bank") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L13) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 14 | e.message:findi("port") or e.message:findi("dock") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L15) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 16 | e.message:findi("kane") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L17) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 18 | e.message:findi("circle.\* unseen hand") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L19) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 20 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L21) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 22 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L23) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 24 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L25) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 26 | e.message:findi("jaggedpine treefolk") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L27) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 28 | e.message:findi("linarius") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L29) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 30 | e.message:findi("south qeynos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L31) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 32 | e.message:findi("inn") or e.message:findi("rest") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L33) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 34 | e.message:findi("antonius") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L35) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 36 | e.message:findi("tillin") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Treitan.lua#L37) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |

## T03673

**Guard Vaskif** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua)

NPC candidates 2115

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L3) Beware, Evil, Qeynos, prowling, evening, growing, reports, plains · directions, warning · variable |
| event\_say · 4 | e.message:findi("weapon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L5) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 6 | e.message:findi("order of the three") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L7) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 8 | e.message:findi("monk guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L9) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L11) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 12 | e.message:findi("port") or e.message:findi("dock") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L13) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 14 | e.message:findi("kane") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L15) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 16 | e.message:findi("circle.\* unseen hand") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L17) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 18 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L19) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 20 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L21) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 22 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L23) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 24 | e.message:findi("jaggedpine treefolk") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L25) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 26 | e.message:findi("linarius") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L27) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 28 | e.message:findi("south qeynos") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L29) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 30 | e.message:findi("inn") or e.message:findi("rest") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L31) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 32 | e.message:findi("antonius") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L33) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 34 | e.message:findi("tillin") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L35) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 36 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Vaskif.lua#L37) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |

## T03674

**Guard Wefnin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua)

NPC candidates 2012

**Inputs** · hail / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L3) South, Qeynos, Merchant's, Square, Clock, Anon, cobbler's, ak'anon, looking, passage, leads · directions, greeting · variable |
| event\_say · 4 | e.message:findi("weapon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L5) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 6 | e.message:findi("order of the three") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L7) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 8 | e.message:findi("monk guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L9) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L11) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 12 | e.message:findi("port") or e.message:findi("dock") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L13) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 14 | e.message:findi("kane") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L15) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 16 | e.message:findi("circle.\* unseen hand") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L17) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 18 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L19) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 20 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L21) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 22 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L23) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 24 | e.message:findi("jaggedpine treefolk") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L25) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 26 | e.message:findi("linarius") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L27) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 28 | e.message:findi("inn") or e.message:findi("rest") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L29) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 30 | e.message:findi("antonius") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L31) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 32 | e.message:findi("tillin") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L33) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 34 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Wefnin.lua#L35) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |

## T03675

**Guard Weleth** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua)

NPC candidates 2079

**Inputs** · hail / nesiff / arrows / crate / Lieutenant Dagarok / do not trust him / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest / antonius / tillin / saber \| gnoll \| blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L3) Weleth, Nagoh, Farewell, guardhouse, addition, supplies, keeping, stocked · greeting · variable |
| event\_say · 4 | e.message:findi("nesiff") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L5) Nesiff, Tallaherd, Merchant's, Square, South, Qeynos, weapons, wooden, owns, shop · directions |
| event\_say · 6>7 | e.message:findi("arrows") → player:GetFactionValue(NPC) \>= 50 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L8) \[Nesiff / Lieutenant Dagarok\] · Nesiff, Lieutenant, Dagarok, happened, invoice, crate, found, sends · gratitude • SummonCursorItem Crate of Defective Arrows #13925 |
| event\_say · 6>10 | e.message:findi("arrows") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L11) While, citizen, realize, loyal |
| event\_say · 6>12 | e.message:findi("arrows") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L13) trust · standing · variable |
| event\_say · 15 | e.message:findi("crate") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L16) \[Nesiff\] · Nesiff, South, Qeynos, fletchings, received, shipment, missing, arrows · directions, standing |
| event\_say · 17 | e.message:findi("Lieutenant Dagarok") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L18) \[do not trust him\] · Lieutenant, Dagarok, North, Qeynos, difficult, officer, charge, along, trust · directions, standing |
| event\_say · 19>20 | e.message:findi("do not trust him") → player:GetFaction(NPC) \> 5 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L21) comfortable, talking, feel |
| event\_say · 19>22 | e.message:findi("do not trust him") → player:GetFaction(NPC) \> 3 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L23) While, citizen, realize, loyal |
| event\_say · 19>24 | e.message:findi("do not trust him") → otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L25) Late, Lieutenant, Dagarok, Freeport, necromancer, suspected, witnessed, crumpled, innocent · hunt, standing |
| event\_say · 27 | e.message:findi("weapon") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L28) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 29 | e.message:findi("order of the three") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L30) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 31 | e.message:findi("monk guild") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L32) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 33 | e.message:findi("bank") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L34) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 35 | e.message:findi("port") or e.message:findi("dock") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L36) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 37 | e.message:findi("kane") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L38) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 39 | e.message:findi("circle.\* unseen hand") | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L40) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 41 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L42) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 43 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L44) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 45 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L46) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 47 | e.message:findi("jaggedpine treefolk") | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L48) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 49 | e.message:findi("linarius") | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L50) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 51 | e.message:findi("south qeynos") | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L52) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 53 | e.message:findi("inn") or e.message:findi("rest") | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L54) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_say · 55 | e.message:findi("antonius") | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L56) Antonius, Bayle, Qeynos, Norrath, Guard, Antonica, continent, guidance, mightest, brought, nations |
| event\_say · 57 | e.message:findi("tillin") | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L58) Captain, Tillin, Brightblade, Qeynos, City, Guard, Extermination, Sabertooths, Ebon, Strongbear, mercenaries, discussing, commander, paramount |
| event\_say · 59 | e.message:findi("saber") or e.message:findi("gnoll") or e.message:findi("blackburrow") | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L60) Sabertooths, Blackburrow, Qeynos, Hills, Stout, Foolish, Captain, Tillin, mentioned, merchants, citizens, outland, ridding · trade, question |
| event\_trade · 67 | player:GetFactionValue(NPC) \>= 50 and A Slip of Parchment #18824 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L68) Qeynos, Lieutenant, Dagarok, careful, suspect, trusted, fellow, guards · gratitude, warning • Faction Guards of Qeynos #262 25 • Faction Antonius Bayle #219 3 • Faction Circle of Unseen Hands #223 -3 • Faction Corrupt Qeynos Guards #230 -6 • Faction Merchants of Qeynos #291 2 • QuestReward none · XP 250 · coin math.random(10)c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 81 | e.wp == 8 | [L82 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Guard_Weleth.lua#L82) Argh, returned, crate, needs, whole |

## T03676

**Hanns Krieghor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hanns_Krieghor.lua)

NPC candidates 2074

**Inputs** · hail / knargon / carson has a mole in the highpass / stanos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hanns_Krieghor.lua#L3) Prak, Karanas, Rujahn, Tahslek, information, recognize, evening, working, bandit · question • signal Zannsin\_Resdinet · 2085, 2 |
| event\_signal · 5 | e.signal == 2 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hanns_Krieghor.lua#L6) Hmmff, Anyway, Prak, Let's, pathetic, bandits, quickly, someone, nosing • signal Zannsin\_Resdinet · 2085, 3 |
| event\_signal · 8 | e.signal == 3 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hanns_Krieghor.lua#L9) Lomarc, Mermaid's, Lure, delivery, already, guards, laying, owner · trade • signal Renux\_Herkanor · 2033, 1 |
| event\_signal · 11 | e.signal == 4 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hanns_Krieghor.lua#L12) Finally, Send, Finish, Malka, Stanos, Shame, Circle, valuables, whatever, yourself, carcass, escaped · request, hunt, directions • signal Renux\_Herkanor · 2033, 2 |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hanns_Krieghor.lua#L19) Hanns, along, fine |
| event\_say · 20 | e.message:findi("knargon") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hanns_Krieghor.lua#L21) scurrying, somewhere, suppose, little, weasel |
| event\_say · 22 | e.message:findi("carson has a mole in the highpass") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hanns_Krieghor.lua#L23) \[I want him to send some of his men to Prak in Highpass\] · Arrgg, Carson, Sometimes, Zannsin, Prak, Highpass, practically, anything, control, useless, can't |
| event\_say · 24 | e.message:findi("stanos") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hanns_Krieghor.lua#L25) Stanos, Herkanor, frustration, hightail, bastard, attack, inform · request, directions, conflict, question · variable • DoAnim 60 |
| event\_trade · 33 | Napkin From Crow's #18708 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hanns_Krieghor.lua#L34) \[shipment\] · Lucky, Knargon, Remember, breathing, business, followed, shipment, yourself · directions • Faction Circle of Unseen Hands #223 100 • Faction Merchants of Qeynos #291 -15 • Faction Corrupt Qeynos Guards #230 15 • Faction Guards of Qeynos #262 -15 • Faction Kane Bayle #273 10 • QuestReward Second Hand Tunic\* #13501 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Head of Stanos #28058 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hanns_Krieghor.lua#L42) Circle, yourself, bastard, finally, suffice, friend · request • Faction Circle of Unseen Hands #223 200 • Faction Merchants of Qeynos #291 -30 • Faction Corrupt Qeynos Guards #230 30 • Faction Guards of Qeynos #262 -30 • Faction Kane Bayle #273 20 • QuestReward Fanged Skull Stiletto #7501 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03677

**Hurrieta Ironforge** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hurrieta_Ironforge.lua)

NPC candidates 2038

**Inputs** · hail / children / tayla / weleana / brohan

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hurrieta_Ironforge.lua#L3) \[children\] · children, friends, rampant, estate, allow · standing, question |
| event\_say · 4 | e.message:findi("children") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hurrieta_Ironforge.lua#L5) \[Tayla\] · Tayla, storefronts, children, working, except, sweet |
| event\_say · 6 | e.message:findi("tayla") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hurrieta_Ironforge.lua#L7) Tayla, Ironforge |
| event\_say · 8 | e.message:findi("weleana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hurrieta_Ironforge.lua#L9) Waleana, Brohan's, Brohan, better, horrid, sanity, things, moved |
| event\_say · 10 | e.message:findi("brohan") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hurrieta_Ironforge.lua#L11) Brohan, Feel, considering, upstairs, already, husband, estate · directions, trade |
| event\_waypoint\_arrive · 16 | e.wp == 22 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Hurrieta_Ironforge.lua#L17) growing, quite, roses |

## T03678

**Jaylia the Faithful** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua)

NPC candidates 2053

**Inputs** · hail / holy knights / freeport / heretics / rodcet nife / realm of heroes / plan / healthy priests / refused / remaining brave soul / end

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua#L3) \[Rodcet Nife / Holy Knights\] · Jaylia, Faithful, Raiston, Launa, Lightmist, Qeynos, Antonius, Bayle, Rodcet, Nife, Holy, Knights, protectors, daughter · greeting · variable |
| event\_say · 4 | e.message:findi("holy knights") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua#L5) \[Freeport\] · Holy, Knights, Temple, Thunder, Life, Freeport, Truth, knowledge, provided, parents, amount, father · conflict |
| event\_say · 6 | e.message:findi("freeport") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua#L7) \[heretics\] · Freeport, Qeynos, immediately, heretics, received, returned, created · directions, standing |
| event\_say · 8 | e.message:findi("heretics") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua#L9) Erudite, Old, Paineel, Karana, Years, construction, experiments, practicing, completed, creations |
| event\_say · 10 | e.message:findi("rodcet nife") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua#L11) \[Realm of Heroes\] · Rodcet, Nife, Prime, Healer, Realm, Heroes, place, sent |
| event\_say · 12 | e.message:findi("realm of heroes") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua#L13) \[act of faithfulness\] · Realm, Heroes, Norrath, faithfulness, themselves, journeyed, destined, presence · directions, standing |
| event\_say · 14 | e.message:findi("plan") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua#L15) \[healthy priests\] · themselves, remaining, spreading, struggled, warriors' · request, hunt |
| event\_say · 16 | e.message:findi("healthy priests") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua#L17) \[refused\] · High, Priests, exception, realized, remained, stricken, traveled · directions |
| event\_say · 18 | e.message:findi("refused") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua#L19) \[remaining brave souls\] · Rodcet, Nife, Prime, Healer, remaining, strength, suffered, warriors, reached · request |
| event\_say · 20 | e.message:findi("remaining brave soul") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua#L21) \[end\] · continued, creatures, remaining, infected, warriors · hunt |
| event\_say · 22 | e.message:findi("end") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jaylia_the_Faithful.lua#L23) Realm, Heroes, Jaylia, Faithful, christened, silently, across, ground, looked |

## T03679

**Jracol Brestiage** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jracol_Brestiage.lua)

NPC candidates 2029

**Inputs** · hail / lovely night for a stroll / friend

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jracol_Brestiage.lua#L8) Highpass, market, found, lucky, hear |
| event\_say · 17>18 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jracol_Brestiage.lua#L19) You'd, better, along, best |
| event\_say · 17>20 | e.message:findi("hail") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jracol_Brestiage.lua#L21) Carson, polished, dagger, hates, night, stand · hunt |
| event\_say · 23>24 | e.message:findi("lovely night for a stroll") → player:GetFactionValue(NPC) \>= -100 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jracol_Brestiage.lua#L25) \[friend\] · especially, friend, lovely, night, walk · question |
| event\_say · 23>26 | e.message:findi("lovely night for a stroll") → otherwise | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jracol_Brestiage.lua#L27) Carson, polished, dagger, hates, night, stand · hunt |
| event\_say · 29>30 | e.message:findi("friend") → player:GetFactionValue(NPC) \>= -100 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jracol_Brestiage.lua#L31) friend, memory, fuzzy, prove |
| event\_say · 29>32 | e.message:findi("friend") → otherwise | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jracol_Brestiage.lua#L33) Carson, polished, dagger, hates, night, stand · hunt |
| event\_trade · 41 | Bent Playing Card #13903 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Jracol_Brestiage.lua#L42) Circle, common, guards, nosing, seems, city · request • Faction Carson McCabe #329 5 • Faction Coalition of Tradefolk Underground #336 3 • Faction Ring of Scale #304 -1 • Faction Highpass Guards #332 5 • Faction Merchants of Highpass #331 5 • QuestReward Sealed Note For Knargon #18722 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03680

**Kane Bayle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua)

NPC candidates 2006

**Inputs** · hail / donation.\* temple.\* thunder \| donate.\* temple.\* thunder / shrine of bertoxxulous / milea / nerissa / bloodsaber / the disease is spreading / going home / going to Highpass

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua#L3) building, allowed, citizen, afraid, leave · greeting, standing |
| event\_say · 4 | e.message:findi("donation.\* temple.\* thunder") or e.message:findi("donate.\* temple.\* thunder") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua#L5) Knights, Thunder, Qeynos, Perish, organiztion, contibute, esteemed, crumble, thought · question • SummonCursorItem A Donation #13293 |
| event\_say · 7 | e.message:findi("shrine of bertoxxulous") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua#L8) Shrine, Bertoxxulous, confidential, immediately, information, pertaining, accursed · request, directions |
| event\_say · 9 | e.message:findi("milea") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua#L10) Milea, Clothspinner, Unfortunately, warrior, become, chose, flame, fine |
| event\_say · 11 | e.message:findi("nerissa") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua#L12) innocent, sweet, care, eyes, girl |
| event\_say · 13 | e.message:findi("bloodsaber") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua#L14) Bloodsabers, Begone, nonsense, spouting, heard, thing · standing, question |
| event\_say · 15 | e.message:findi("the disease is spreading") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua#L16) \[going to Highpass / going home\] · Highpass, sending, finest, friend, s'ragg, feel · question |
| event\_say · 17 | e.message:findi("going home") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua#L18) strength, cowards, someone, shrine, send |
| event\_say · 19 | e.message:findi("going to Highpass") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua#L20) Barn, Bloodstone, Golden, Rooster, Time, instructions, destination, essence, package, bottle · request • SummonCursorItem Blackburrow Stout #13130 |
| event\_trade · 28 | Bayle List I #18808 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua#L29) Work, You'd, payment, returns, friend, parts, best • Faction Kane Bayle #273 100 • Faction Corrupt Qeynos Guards #230 50 • Faction Guards of Qeynos #262 -15 • Faction Antonius Bayle #219 -10 • Faction Bloodsabers #221 15 • QuestReward none · XP 500 · coin 0c 3s 3g 0p |
| event\_trade · 36 | Bayle List II #18809 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Kane_Bayle.lua#L37) Soon, Antonius, Plaguebringer, exterminated, antonius', roaches, agents, veins · gratitude • Faction Kane Bayle #273 100 • Faction Corrupt Qeynos Guards #230 50 • Faction Guards of Qeynos #262 -15 • Faction Antonius Bayle #219 -10 • Faction Bloodsabers #221 15 • QuestReward none · XP 500 · coin 0c 3s 3g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03681

**Knargon Lanenda** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua)

NPC candidates 2072

**Inputs** · hail / freeport \| faydwer \| highpass / jracol / carson / shipment / courier / Hanns / renux \| pelshia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 2 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L3) Pelshia, business, how's · question • signal Pelshia\_Thuxpire · 2073, 1 |
| event\_waypoint\_arrive · 5 | e.wp == 7 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L6) Looking, delightful, gorgeous · question |
| event\_waypoint\_arrive · 7 | e.wp == 18 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L8) Pelshia, Renux, Zan, Knargman, telling, giving, ladies, piece, she's • signal Zannsin\_Resdinet · 2085, 1 |
| event\_signal · 14 | e.signal == 1 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L15) tonight, stroll, docks · question • signal Pelshia\_Thuxpire · 2073, 2 |
| event\_say · 21>22 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -500 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L23) \[Freeport / Faydwer\] · What's, Knargon, Lanenda, Freeport, Faydwer, importing, business, couple, months, you've · question |
| event\_say · 21>24 | e.message:findi("hail") → otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L25) Heh, surprised, you've, alive, done |
| event\_say · 27 | e.message:findi("freeport") or e.message:findi("faydwer") or e.message:findi("highpass") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L28) thing, it's |
| event\_say · 29 | e.message:findi("jracol") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L30) \[Carson\] · Carson, certainly, nothing, trouble, likes, he's |
| event\_say · 31 | e.message:findi("carson") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L32) \[Highpass Hold / Hanns\] · Carson, Highpass, Hold, Hanns, business, fortress, control, dealing, called · question |
| event\_say · 33>34 | e.message:findi("shipment") → player:GetFactionValue(NPC) \>= -100 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L35) \[courier / Lovely night for a stroll\] · Casually, Lovely, followed, shipment, certain, courier, outside · request • SummonCursorItem Bent Playing Card #13903 |
| event\_say · 33>37 | e.message:findi("shipment") → otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L38) Heh, surprised, you've, alive, done |
| event\_say · 40 | e.message:findi("courier") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L41) \[McCabe\] · Racol, shipment, courier, j'racol, nothing, usually · standing |
| event\_say · 42>43 | e.message:findi("Hanns") → player:GetFactionValue(NPC) \>= 100 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L44) dangerous, genuinely, otherwise, thinking, won't |
| event\_say · 42>45 | e.message:findi("Hanns") → player:GetFactionValue(NPC) \>= 0 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L46) Circle, contributions, recognized, little, deeds, prove |
| event\_say · 42>47 | e.message:findi("Hanns") → otherwise | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L48) Heh, surprised, you've, alive, done |
| event\_say · 50>51 | e.message:findi("renux") or e.message:findi("pelshia") → player:GetFactionValue(NPC) \>= 100 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L52) Ain't, little, vixen, wants · question |
| event\_say · 50>53 | e.message:findi("renux") or e.message:findi("pelshia") → player:GetFactionValue(NPC) \>= 0 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L54) Circle, contributions, recognized, little, deeds, prove |
| event\_say · 50>55 | e.message:findi("renux") or e.message:findi("pelshia") → otherwise | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L56) Heh, surprised, you've, alive, done |
| event\_trade · 64 | player:GetFactionValue(NPC) \>= 0 and Sealed Note For Knargon #18722 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L65) \[Carson has a mole in the Highpass\] · Hmm, Carson, Hanns, Highpass, problem', costing, better, guards, little • Faction Circle of Unseen Hands #223 5 • Faction Merchants of Qeynos #291 -1 • Faction Corrupt Qeynos Guards #230 1 • Faction Guards of Qeynos #262 -1 • Faction Kane Bayle #273 1 • QuestReward none · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 74 | returned | [L75 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Knargon_Lanenda.lua#L75) thanks, guess, quite · gratitude |

## T03682

**Lashun Novashine** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lashun_Novashine.lua)

NPC candidates 2032

**Inputs** · hail / rodcet nife \| prime healer / heal \| cure / bertoxxulous \| bloodsabers / temple \| life

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lashun_Novashine.lua#L3) \[Rodcet Nife\] · Lashun, Novashine, Rodcet, Nife, Prime, Healer, Norrath, difficult, preserve, willing, corner, humble · variable |
| event\_say · 4 | e.message:findi("rodcet nife") or e.message:findi("prime healer") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lashun_Novashine.lua#L5) Rodcet, Nife, Prime, Healer, Norrath, Temple, Life, North, Qeynos, dedicated, protects, clerics, disease, health · directions |
| event\_say · 6 | e.message:findi("heal") or e.message:findi("cure") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lashun_Novashine.lua#L7) Rodcet, 2, Norrath, Bertoxxulous, Prime, Healer, diseases, donation, offering, desire, pieces · request, directions, trade |
| event\_say · 8 | e.message:findi("bertoxxulous") or e.message:findi("bloodsabers") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lashun_Novashine.lua#L9) Bertoxxulous, Plane, Disease, Temple, Life's, Bloodsabers, Qeynos, disciples, followers, breeding, greatest, planning |
| event\_say · 10 | e.message:findi("temple") or e.message:findi("life") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lashun_Novashine.lua#L11) Temple, Life, Follow, salvation, lost, wish · directions • move\_to 0, 0, 4, 0, false |
| event\_waypoint\_arrive · 17 | e.wp == 13 or e.wp == 14 or e.wp == 15 | [L18 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lashun_Novashine.lua#L18) Cease, Temple, Life, Rodcet, Nife, salvation, conflict, endless, awaits, glory · directions |
| event\_waypoint\_arrive · 19 | e.wp == 57 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lashun_Novashine.lua#L20) Qeynos, Seek, Prime, Healer, Rodcet, Nife, Temple, Life, adventurer, redemption, salvation, glorious, chaotic · directions, greeting, question |
| event\_trade · 29 | gold 2 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lashun_Novashine.lua#L30) Temple, Life, Rodcet, Nife, donation, cleanse, body, ills · gratitude • CastSpell 213, player.ID • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 1 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward exp 1 |
| event\_trade · 39>41 | chip \> 0 → chip == 2 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lashun_Novashine.lua#L42) Prime, Healer, light, scars, young, wash · standing • CastSpell 200, player.ID |
| event\_trade · 39 | chip \> 0 | Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 1 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward exp 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03683

**Leanon Ruksey** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Leanon_Ruksey.lua)

NPC candidates 2123

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Leanon_Ruksey.lua#L3) Leanon, Ruksey, League, Antonican, Bards, Qeynos, Chapter, Anyway, goings-on, chatting, careful, usually, coming · warning |
| event\_trade · 10 | Jusean's Report Request #18020 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Leanon_Ruksey.lua#L11) Say, Wind, Spirit's, Song, wouldn't, fellows, reports, travels, friend · greeting, question · variable • Faction League of Antonican Bards #284 10 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward Leanon's Report #18024 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03684

**Lieutenant Dagarok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua)

NPC candidates 2020

**Inputs** · hail / weleth / weapon / order of the three / monk guild / bank / port \| dock / kane / circle.\* unseen hand / paladin guild \| cleric guild / necromancer guild \| shadowknight guild / ranger guild \| druid guild / jaggedpine treefolk / linarius / south qeynos / inn \| rest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L3) Leave, pathetic, disturb, people, lives, dare · standing |
| event\_say · 4 | e.message:findi("weleth") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L5) Guard, Weleth, Commander, Kane, derelict, soldiers, beetles, chopped, charge · question |
| event\_say · 6 | e.message:findi("weapon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L7) Ironforges, Temple, Life, North, Qeynos, craftsmanship, blessed, supreme, warrior, weapons · directions |
| event\_say · 8 | e.message:findi("order of the three") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L9) Order, Three, Qeynos, enchantment, consists, positive, wizardry, circles |
| event\_say · 10 | e.message:findi("monk guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L11) North, Qeynos, Silent, Fist, Clan, Guard, training, welcome, assist, combat, house · directions, greeting |
| event\_say · 12 | e.message:findi("bank") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L13) Qeynos, Hold, South, Firepride's, across, behind, bridge, arena · directions |
| event\_say · 14 | e.message:findi("port") or e.message:findi("dock") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L15) Qeynos, South, Erudin, located, catch, port, ship · directions |
| event\_say · 16 | e.message:findi("kane") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L17) Commander, Kane, Bayle, Qeynos, Guard, Antonius, Mind, brother, bother, second, temper, gates |
| event\_say · 18 | e.message:findi("circle.\* unseen hand") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L19) Circle, Unseen, Hand, performing, nothing, troupe, heard, magic · question |
| event\_say · 20 | e.message:findi("paladin guild") or e.message:findi("cleric guild") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L21) Within, Qeynos, Knights, Thunder, Priests, Life, Both, Hall, South, Temple, North, respected, paladins, clerics · directions |
| event\_say · 22 | e.message:findi("necromancer guild") or e.message:findi("shadowknight guild") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L23) Qeynos, Guard, Next, organization, gibberish, inquiring, spouting, hundred · question |
| event\_say · 24 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L25) Protectors, Pine, Jaggedpine, Treefolk, Surefall, Glade, believe, hollow · directions |
| event\_say · 26 | e.message:findi("jaggedpine treefolk") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L27) Surefall, Glade, Jaggedpine, Treefolk, assist, called, druids, during, often |
| event\_say · 28 | e.message:findi("linarius") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L29) Qeynos, Tower, Guards, Captain, Linarius, Graffe, Plains, Karana, commanded, northern, believe, posted, report |
| event\_say · 30 | e.message:findi("south qeynos") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L31) North, Qeynos, Clock, Anon, passages, ak'anon, bard's, found, guild · directions |
| event\_say · 32 | e.message:findi("inn") or e.message:findi("rest") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L33) Lion's, Mane, Inn, Tavern, Poor, Fish's, adventurers, backrooms, recommend, together, highly |
| event\_trade · 40 | A Slip of Parchment #18824 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Lieutenant_Dagarok.lua#L41) Hmmm, Weleth, Commander, Kane's, appreciation, attention, difficult, following, bringing · request, question • Faction Corrupt Qeynos Guards #230 25 • Faction Guards of Qeynos #262 -3 • Faction Kane Bayle #273 3 • Faction Circle of Unseen Hands #223 2 • Faction Bloodsabers #221 3 • QuestReward none · XP 250 · coin math.random(16)c math.random(8)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03685

**LuSun** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/LuSun.lua)

NPC candidates 2077

**Inputs** · hail / tomer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/LuSun.lua#L3) Sun, Guild, Master, Silent, Fist, Clan, perfection, lu'sun, train, body, goal · greeting |
| event\_say · 4 | e.message:findi("tomer") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/LuSun.lua#L5) Tomer, Seta, someone, needs · directions, question |
| event\_trade · 12 | Note with Fist Insignia #18712 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/LuSun.lua#L13) Silent, Fist, Clan, Brother, Esrinap, introduce, lifestyle, devotion, lifelong, training · greeting • Faction Silent Fist Clan #309 100 • Faction Guards of Qeynos #262 15 • Faction Ashen Order #361 15 • QuestReward Torn Cloth Tunic\* #13507 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03686

**Moodoro Finharn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua)

NPC candidates 2040

**Inputs** · hail / testament of vanear / ran / page 34 / tonic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L4) Especially, Crow's, Although, traveler, shadier, fellow, places, crowd · greeting |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L6) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 8 | e.message:findi("testament of vanear") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L9) Moodoro, Testament, Vanear, knowledge, course, little, pieces, heard · trade |
| event\_say · 10 | e.message:findi("ran") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L11) Ran, Flamespinner, Highpass, Hold, librarian |
| event\_say · 12 | e.message:findi("page 34") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L13) 34, Pretty, Ante, 4, Let's, important, someone, jester, really, smart · request, trade, question |
| event\_say · 14 | e.message:findi("tonic") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L15) Erud's, Erudin, merchant, sells, tonic, water |
| event\_waypoint\_arrive · 20 | e.wp == 6 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L21) feel • signal Flynn\_Merrington · 2091, 1, 1 |
| event\_waypoint\_arrive · 23 | e.wp == 14 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L25) Ooooh, Bllaughhh, Ooh, tonic |
| event\_signal · 31 | e.signal == 1 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L32) pitiful, burp |
| event\_trade · 40 | Erud's Tonic #13118 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L41) returned, little, return, maker · request, gratitude • Faction Crimson Hands #233 20 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -3 • Faction High Guard of Erudin #267 3 • QuestReward none · XP 100 · coin math.random(10)c 0s 0g 0p |
| event\_trade · 48 | Jester #13994 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L49) Lucky, Even, together, fiction, nothing, hoping, really • QuestReward Page 34 of a Book #13836 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 51 | gold 4 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L52) question • QuestReward pool Jester #13994 \| Queen #13993 \| King #13992 \| Knight #13995 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 54 | gold 2 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L55) \[Ran\] · 30, 34, Ran, bindings, garbage, missing, nothing, ripped • QuestReward Testament of Vanear #17918 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | [L62 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Moodoro_Finharn.lua#L62) corpse, i'll, says · variable |

## T03687

**Nax Ghruna** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nax_Ghruna.lua)

NPC candidates 2061

**Inputs** · stanos / highpass

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("stanos") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nax_Ghruna.lua#L3) Hanns, Stanos, Renux, somewhere, actually, everyone, column, intact · question · variable |
| event\_say · 4 | e.message:findi("highpass") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nax_Ghruna.lua#L5) Forget, business, smarter, affair, anyway, better · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03688

**Nerissa Clothspinner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua)

NPC candidates 2036

**Inputs** · hail / sister / deliver a note / rumors / fear / guardian

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 17 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L3) sister, show · question |
| event\_waypoint\_arrive · 8 | e.wp == 43 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L9) Bartender, water |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L15) \[Rumors / sister\] · Qeynos, Rumors, Believe, corruption, careful, sister, city, true · warning |
| event\_say · 16>17 | e.message:findi("sister") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L18) Karanas, Milea, deliver, warrior, really, sister, note · request, question |
| event\_say · 16>19 | e.message:findi("sister") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L20) Mend, person, heard, trust, talk, ways · standing |
| event\_say · 22>23 | e.message:findi("deliver a note") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L24) Godspeed, adventurer, brave • SummonCursorItem A Tattered Note #18801 |
| event\_say · 22>26 | e.message:findi("deliver a note") → otherwise | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L27) Mend, person, heard, trust, talk, ways · standing |
| event\_say · 29>30 | e.message:findi("rumors") → player:GetFactionValue(NPC) \>= 0 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L31) \[fear for my life\] · Qeynos, Taxes, vulnerable, merchants, outlands, current, leaving · conflict |
| event\_say · 29>32 | e.message:findi("rumors") → otherwise | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L33) Mend, person, heard, trust, talk, ways · standing |
| event\_say · 35>36 | e.message:findi("fear") → player:GetFactionValue(NPC) \>= 0 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L37) \[guardian\] · During, Qeynos, approached, shoulders, believes, carrying, drinking · directions |
| event\_say · 35>38 | e.message:findi("fear") → otherwise | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L39) Mend, person, heard, trust, talk, ways · standing |
| event\_say · 41>42 | e.message:findi("guardian") → player:GetFactionValue(NPC) \>= 0 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L43) Qeynos, Kane, Bayle, Guards, Every, adventure, commander, guardian, ignores, friend |
| event\_say · 41>44 | e.message:findi("guardian") → otherwise | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L45) Mend, person, heard, trust, talk, ways · standing |
| event\_trade · 53 | Monogrammed Cloth #13302 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nerissa_Clothspinner.lua#L54) Astaed, Wemor, Temple, Life, understand, concerned, respected, troubled, easing · gratitude • Faction Merchants of Qeynos #291 15 • Faction Circle of Unseen Hands #223 -3 • Faction Antonius Bayle #219 2 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 3 • QuestReward A tattered note #18862 · XP 3000 · coin 0c math.random(10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03689

**Nixx Darkpaw** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nixx_Darkpaw.lua)

NPC candidates 2127

See the source for control flow or shared behavior.

## T03690

**Nomsoe Jusagta** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nomsoe_Jusagta.lua)

NPC candidates 2088

**Inputs** · hail / disciple of life / deliver a flask / bertoxxulous \| plaguebringer / trintle / prime healer / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nomsoe_Jusagta.lua#L3) \[new disciple of life\] · Temple, Life, attended, disciple, healing, welcome, within · greeting |
| event\_say · 4 | e.message:findi("disciple of life") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nomsoe_Jusagta.lua#L5) \[deliver a flask\] · Prime, Healer, Remember, Disease, Within, Qeynos, follower, acolyte, deliver, enemies, defend · request, directions |
| event\_say · 6 | e.message:findi("deliver a flask") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nomsoe_Jusagta.lua#L7) Knights, Thunder, Plains, Karana, Brother, Estle, Follow, alongside, followers, requested, acolytes, blessed · request • SummonCursorItem Blessed Oil Flask #13910 |
| event\_say · 9 | e.message:findi("bertoxxulous") or e.message:findi("plaguebringer") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nomsoe_Jusagta.lua#L10) disease, across, breath, wicked, blows |
| event\_say · 11 | e.message:findi("trintle") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nomsoe_Jusagta.lua#L12) Brother, Trintle, Speak, Suuspa, Clanim, recruit · question |
| event\_say · 13 | e.message:findi("prime healer") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nomsoe_Jusagta.lua#L14) servants, standing, talking, energy, giving |
| event\_say · 15 | e.message:findi("heal") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Nomsoe_Jusagta.lua#L16) Brother, Tonmerk, Plorsin, request, speak |

## T03691

**Pelshia Thuxpire** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Pelshia_Thuxpire.lua)

NPC candidates 2073

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Pelshia_Thuxpire.lua#L3) Heya, anything, deal |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Pelshia_Thuxpire.lua#L9) Knargon, fine · question • signal Knargon\_Lanenda · 2072, 1 |
| event\_signal · 11 | e.signal == 2 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Pelshia_Thuxpire.lua#L12) catch, i'll · question |

## T03692

**Phin Esrinap** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua)

NPC candidates 2075

**Inputs** · hail / white headband / yellow headband / orange headband / Headband / Tomer Instogle / Konem / gnoll / black headband / lusun / red \| purple \| blue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "konem", 4100000 |
| event\_timer · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L6) \[Konem\] · Konem, That's, believe, can't, days, gone, last |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L11) \[Headbands\] · Phin, Practice, That's, Headbands, responsibility, completing, abilities, advance, certain · gratitude, greeting |
| event\_say · 12>13 | e.message:findi("white headband") → player:GetFactionValue(NPC) \>= 150 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L14) \[gnoll\] · Beginning, bringing, headband, students, training, slaying |
| event\_say · 12>15 | e.message:findi("white headband") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L16) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 12>17 | e.message:findi("white headband") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L18) previous, actions, disgust, nothing, guild · standing |
| event\_say · 20>21 | e.message:findi("yellow headband") → player:GetFactionValue(NPC) \>= 175 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L22) \[training headband\] · Qeynos, Hills, headband, inhabits, students, training, awarded · request |
| event\_say · 20>23 | e.message:findi("yellow headband") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L24) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 20>25 | e.message:findi("yellow headband") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L26) previous, actions, disgust, nothing, guild · standing |
| event\_say · 28>29 | e.message:findi("orange headband") → player:GetFactionValue(NPC) \>= 225 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L30) \[yellow headband\] · Qeynos, Blackburrow, Silent, Fist, Clan, stronghold, creatures, difficult, constant, headband · request, conflict |
| event\_say · 28>31 | e.message:findi("orange headband") → player:GetFactionValue(NPC) \>= 0 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L32) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 28>33 | e.message:findi("orange headband") → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L34) previous, actions, disgust, nothing, guild · standing |
| event\_say · 36 | e.message:findi("Headband") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L37) \[White, Yellow, and Orange Headbands / Red, Purple, and Blue Headbands\] · White, Yellow, Orange, Headbands, Togahn, Red, Purple, Blue, members, elder, gives, newer · request |
| event\_say · 38 | e.message:findi("Tomer Instogle") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L39) Tomer, Seta, someone, needs · directions, question |
| event\_say · 40>41 | e.message:findi("Konem") → player:GetFactionValue(NPC) \>= -100 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L42) Konem, Surefall, Glade, Knowing, probably, returned, errand, happen, hasn't · gratitude, question · variable • SummonCursorItem Message to Konem #18921 |
| event\_say · 40>44 | e.message:findi("Konem") → otherwise | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L45) previous, actions, disgust, nothing, guild · standing |
| event\_say · 47 | e.message:findi("gnoll") | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L48) Qeynos, constantly, attacking, creatures, citizens, innocent |
| event\_say · 49 | e.message:findi("black headband") | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L50) \[Lu'Sun\] · Silent, Fist, Clan, Sun, headband, highest, honors, lu'sun, black |
| event\_say · 51 | e.message:findi("lusun") | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L52) Ahhh, Sun, Norrath, disciplines, techniques, knowledge, studying, traveled |
| event\_say · 53 | e.message:findi("red") or e.message:findi("purple") or e.message:findi("blue") | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L54) Togahn, headbands, purple, gives, blue, earn |
| event\_trade · - | — | [L60 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L60) Qeynos, citizens, safer, dogs, slay, vile · hunt |
| event\_trade · - | — | [L61 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L61) headband, rewarded, training, yellow, feel |
| event\_trade · 65 | player:GetFactionValue(NPC) \>= -100 and Grathin's Invoice #18922 | [L66 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L66) Karanas, Something, Anyway, Here's, delivering, innocent, bandits, getting, message · gratitude · variable • Faction Silent Fist Clan #309 5 • Faction Guards of Qeynos #262 1 • Faction Ashen Order #361 1 • QuestReward Water Flask #13006 · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · 73 | player:GetFactionValue(NPC) \>= 150 and Gnoll Pup Scalp #13789 + Gnoll Pup Scalp #13789 + Gnoll Pup Scalp #13789 + Gnoll Pup Scalp #13789 | [L74 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L74) Wear, Sun, headband, training, lu'sun, honor, proud · variable • Faction Silent Fist Clan #309 25 • Faction Guards of Qeynos #262 3 • Faction Ashen Order #361 1 • QuestReward White Headband #10110 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 80 | player:GetFactionValue(NPC) \>= 175 and Putrid Rib Bone #13722 + Putrid Rib Bone #13722 + Putrid Rib Bone #13722 + White Headband #10110 | [L81 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L81) Silent, Fist, Clan, headband, promised, courage, heroism, present · gratitude · variable • Faction Silent Fist Clan #309 50 • Faction Guards of Qeynos #262 7 • Faction Ashen Order #361 2 • QuestReward Yellow Headband #10111 · XP 400 · coin 0c 0s 0g 0p |
| event\_trade · 87 | player:GetFactionValue(NPC) \>= 225 and Blackburrow Gnoll Pelt #13027 + Blackburrow Gnoll Pelt #13027 + Blackburrow Gnoll Skin #13028 + Yellow Headband #10111 | [L88 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Phin_Esrinap.lua#L88) Silent, Fist, Clan, headband, members, present, finest, mighty · variable • Faction Silent Fist Clan #309 50 • Faction Guards of Qeynos #262 7 • Faction Ashen Order #361 2 • QuestReward Orange Headband #10112 · XP 800 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03693

**Priestess Caulria** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua)

NPC candidates 2090

**Inputs** · hail / serve the prime healer \| serve rodcet nife / fleshy orb / prime healer \| rodcet nife / bertoxxulous \| plaguebringer / heal / contemplation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua#L5) \[Prime Healer / serve Rodcet Nife\] · Temple, Life, Prime, Healer, Rodcet, Nife, sustaining, followers, interest, presence, welcome · greeting, question |
| event\_say · 6>7 | e.message:findi("serve the prime healer") or e.message:findi("serve rodcet nife") → player:GetFactionValue(NPC) \>= -100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua#L8) Prime, Healer, Qeynos, Temple, Life, surrounding, terrirories, commanded, creatures, encounter · request, hunt |
| event\_say · 6>9 | e.message:findi("serve the prime healer") or e.message:findi("serve rodcet nife") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua#L10) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 12 | e.message:findi("fleshy orb") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua#L13) talking |
| event\_say · 14 | e.message:findi("prime healer") or e.message:findi("rodcet nife") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua#L15) \[serve the Prime Healer / need more time for contemplation\] · Prime, Healer, Rodcet, Nife, Him, contemplation, creature, breathe, living, every · question |
| event\_say · 16 | e.message:findi("bertoxxulous") or e.message:findi("plaguebringer") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua#L17) \[Bertoxxulous\] · Lord, Disease, Plaguebringer, Dinithn'al, Bertoxxulous, followers, brought, beauty, oppose, allow |
| event\_say · 18 | e.message:findi("heal") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua#L19) Brother, Tonmerk, Plorsin, request, speak |
| event\_say · 20 | e.message:findi("contemplation") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua#L21) Sometimes, understand, deities, filled, person, false |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= -100 and Diseased Wolf Pelt #13949 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua#L29) Bertoxxulous, Prime, Healer, favorably, tainted, bitten, thanks, beast · gratitude, conflict • CastSpell 96, player.ID • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 2 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward none · XP 4250 · coin 0c 0s 0g 0p |
| event\_trade · 38 | player:GetFactionValue(NPC) \>= -100 and Putrid Bear Hide #13298 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua#L39) Treefolk, adventurers, difficult, devotion, personal, disease · hunt, gratitude • CastSpell 96, player.ID • Faction Priests of Life #341 20 • Faction Knights of Thunder #280 6 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -5 • Faction Antonius Bayle #219 3 • QuestReward Spell: Endure Disease #15226 · XP 35350 · coin 0c 0s math.random(10)g 1p |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= -100 and Fleshy Orb #13950 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Caulria.lua#L49) Qeynos, Freeport, Lorme, Tredore, Show, Outfit, surrounding, increase, yourself, expense, explain · request, trade, standing • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 3 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -2 • Faction Antonius Bayle #219 1 • QuestReward Fleshy Orb #13951 · XP 6350 · coin 0c 0s math.random(20)g 1p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03694

**Priestess Jahnda** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua)

NPC candidates 2078

**Inputs** · hail / blessed oil / hayle mool / paw / bertoxxulous \| plaguebringer / bloodsaber / rodcet / heal / honored member

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L3) Temple, Life, Rodcet, Nife, Prime, Healer, High, Priestess, Jahnda, paladins, training, carried, priests, require · greeting |
| event\_say · 4 | e.message:findi("blessed oil") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L5) Nomsoe, Jusagta, Brother, Estle, distribute, blessed, needs, speak, life |
| event\_say · 6 | e.message:findi("hayle mool") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L7) \[Plains of Karana / Splitpaw clan\] · Brother, Hayle, Mool, Rodcet, Nife, Recently, Plains, Karana, Splitpaw, befriend, prisoner, clerics, convert, anyone |
| event\_say · 8 | e.message:findi("paw") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L9) Paw, Plains, Karana, Blackburrow, somewhere, brothers, located, burrow, gnolls |
| event\_say · 10 | e.message:findi("bertoxxulous") or e.message:findi("plaguebringer") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L11) \[Bloodsabers\] · Bertoxxulous, Lord, Disease, Bloodsabers, maladies, demeans, monster, called, follow |
| event\_say · 12 | e.message:findi("bloodsaber") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L13) Bloodsabers, Bertoxxulous, Qeynos, Hills, Suuspa, Clanim, existence, followers, animals, confirm, disease · question |
| event\_say · 14 | e.message:findi("rodcet") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L15) Prime, Healer, Rodcet, Nife, Him, Temple, Life, extermination, constructed, devote, living, every |
| event\_say · 16 | e.message:findi("heal") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L17) Brother, Tonmerk, Plorsin, request, speak |
| event\_say · 18>19 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 50 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L20) righteousness, shines, within, light |
| event\_say · 18>21 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L22) Temple, Life, entrusted, delicate, members, friend, matter |
| event\_say · 18>23 | e.message:findi("honored member") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L24) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_trade · 31 | A tattered note #18714 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L32) Temple, Life, Jahnda, High, Priestess, Clerics, Nife, Wear, Tonmerk, Plorsin, Nomsoe, Jusagta, Prime, Healer · greeting • Faction Priests of Life #341 100 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 50 • Faction Bloodsabers #221 -25 • Faction Antonius Bayle #219 15 • QuestReward Faded Tunic\* #13506 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Pouch of Evidence #13724 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L40) Excellent, Prime, Healer, Antonious, Qeynos, Bloodsabers, protection, convince, evidence, guidance, destroy · hunt, directions • Faction Priests of Life #341 50 • Faction Knights of Thunder #280 15 • Faction Guards of Qeynos #262 25 • Faction Bloodsabers #221 -12 • Faction Antonius Bayle #219 7 |
| event\_trade · 39>47 | Pouch of Evidence #13724 → math.random(100) \> 5 | QuestReward pool Potion of Light Healing #14007 \| Potion of Disease Warding #14003 · XP 4000 · coin math.random(0,10)c math.random(0,10)s math.random(0,10)g 0p |
| event\_trade · 39>49 | Pouch of Evidence #13724 → otherwise | QuestReward pool Skullcap of Rodcet Nife #13723 \| Shield of Nife #13720 · XP 4000 · coin math.random(0,10)c math.random(0,10)s math.random(0,10)g 0p |
| event\_trade · 52 | PrayerBeads #13911 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Priestess_Jahnda.lua#L53) Hayle, Mool, Splitpaw, Clan, Karana, captured, terrible, belongs, summons, speak · directions • QuestReward Temple Summons #18927 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03695

**Queen Klicnik** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Queen_Klicnik.lua)

NPC candidates 2108

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | rand == 1 | spawn2 a\_fire\_hatchling · 2176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | rand == 2 | spawn2 a\_fire\_hatchling · 2176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_fire\_hatchling · 2176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 10 | rand == 3 | spawn2 a\_fire\_hatchling · 2176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_fire\_hatchling · 2176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_fire\_hatchling · 2176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 15 | rand == 4 | spawn2 a\_fire\_hatchling · 2176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_fire\_hatchling · 2176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_fire\_hatchling · 2176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_fire\_hatchling · 2176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T03696

**Quinon Hulleaf** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Quinon_Hulleaf.lua)

NPC candidates 2027

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Quinon_Hulleaf.lua#L3) wandering, recently, careful, evening, outside · warning, question · variable |
| event\_trade · 11 | Jusean's Report Request #18020 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Quinon_Hulleaf.lua#L12) Though, Anyway, interesting, sometimes, drained, working, yawning · variable • Faction League of Antonican Bards #284 10 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward Quinon's Report #18025 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03697

**Reldin Harkolis** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua)

NPC candidates 2056

**Inputs** · hail / secret / gear / boot / bracer / cap / glove / legging / sleeve / tunic / next job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L3) \[secrets\] · Circle, Unseen, Hands, Neither, organization, undertakings, passageways, catacombs, borders · greeting · variable |
| event\_say · 4 | e.message:findi("secret") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L5) \[gear\] · Circle, Hans, Qeynos, Guard, Antonius, Bayle, organization, association, significant, discovered, profession · directions |
| event\_say · 6 | e.message:findi("gear") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L7) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic / next job\] · Curing, Kit, Sturdy, Workmans, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, inconspicuous, materials, outfitted · request, question • SummonCursorItem Curing Kit #17125 |
| event\_say · 9 | e.message:findi("boot") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L10) \[silk thread\] · Sturdy, Workmans, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, whiskers, combine, require • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 12 | e.message:findi("bracer") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L13) \[silk thread\] · Sturdy, Workmans, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, necessary, whiskers, combine, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 15 | e.message:findi("cap") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L16) \[silk thread\] · Sturdy, Workmans, Cap, Curing, Kit, Tattered, Coif, Pattern, components, necessary, combine, require, myotis • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 18 | e.message:findi("glove") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L19) \[silk thread\] · Sturdy, Workmans, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, whiskers, combine, require • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 21 | e.message:findi("legging") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L22) \[silk thread\] · Sturdy, Workmans, Leggings, Curing, Kit, Tattered, Pant, Pattern, components, necessary, combine, quality, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 24 | e.message:findi("sleeve") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L25) \[silk thread\] · Sturdy, Workmans, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, quality, require • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 27 | e.message:findi("tunic") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L28) \[silk thread\] · Sturdy, Workmans, Tunic, Curing, Kit, Tattered, Pattern, components, necessary, combine, quality, require • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 30 | e.message:findi("next job") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L31) Qeynos, Guardsman, Guard, Gregor, West, Karanas, intercepted, eventually, patrolling, possession, currently · request, directions |
| event\_trade · 38 | Message in Thieves Cant #19942 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L39) Excellent, Rusty, Unseen, Hands, Dagger, accomplished, sharpening, unfamiliar, finishing, fortunate · request • Faction Circle of Unseen Hands #223 10 • Faction Merchants of Qeynos #291 -1 • Faction Corrupt Qeynos Guards #230 1 • Faction Guards of Qeynos #262 -1 • Faction Kane Bayle #273 1 • QuestReward Rusty Unseen Hands Dagger #19943 · exp 1000 |
| event\_trade · 47 | Sharpened Unseen Hands Dagger #19944 + Gnoll Fang #13915 + Large King Snake Skin #19945 | [L48 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Reldin_Harkolis.lua#L48) Herei, fashions, polishes, faintly, fastens, glowing • QuestReward Dagger of Unseen Hands #20266 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03698

**Rendallen Ironforge** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rendallen_Ironforge.lua)

NPC candidates 2071

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rendallen_Ironforge.lua#L3) Ironforge, Weapons, purchase, assured, welcome, combat, during · greeting |

## T03699

**Renux Herkanor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua)

NPC candidates 2033

**Inputs** · hail / knargon / who.\* carson / about stanos / Lomarc / him.\* mermaid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L3) browsing · question |
| event\_say · 4 | e.message:findi("knargon") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L5) Heh, Knargon, Hanns, expendables, whether, dagger, he'll, keeps · directions |
| event\_say · 6 | e.message:findi("who.\* carson") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L7) Hmm, Maybe, annoying, someone, quit |
| event\_say · 8 | e.message:findi("about stanos") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L9) Forget, Leave, mentioned, choices, shaken, looks · standing, question · variable • DoAnim 12 |
| event\_say · 11>12 | e.message:findi("Lomarc") → player:GetFactionValue(NPC) \>= 50 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L13) \[meet him behind the Mermaid's Lure\] · Lomarc, Odus, Mermaid's, Lure, smuggler, package, someone, tonight, behind · question |
| event\_say · 11>14 | e.message:findi("Lomarc") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L15) Circle, contributions, recognized, little, deeds, prove |
| event\_say · 11>16 | e.message:findi("Lomarc") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L17) Heh, surprised, you've, alive, done |
| event\_say · 19>20 | e.message:findi("him.\* mermaid") → player:GetFactionValue(NPC) \>= 50 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L21) Hmm, Lomarc, smuggler, nothing, package, payment, two-bit · request, question • SummonCursorItem Lomarc's Payment #18793 |
| event\_say · 19>23 | e.message:findi("him.\* mermaid") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L24) Circle, contributions, recognized, little, deeds, prove |
| event\_say · 19>25 | e.message:findi("him.\* mermaid") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L26) Heh, surprised, you've, alive, done |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 40 and Kerran Doll #13716 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L34) Lomarc, Heh, merchants, deserved, shipment, emerald, payment · request, question • Faction Circle of Unseen Hands #223 30 • Faction Merchants of Qeynos #291 -4 • Faction Corrupt Qeynos Guards #230 4 • Faction Guards of Qeynos #262 -4 • Faction Kane Bayle #273 4 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 47 | e.wp == 3 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L48) Lomarc, Odus, anything, supposed, getting, nights, heard · question • signal Hanns\_Krieghor · 2074, 3 |
| event\_waypoint\_arrive · 50 | e.wp == 4 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L51) Hanns, Donovan's, Stanos, Karanas, Malka, Rale, cornered, haven't, swears, boys, gang • signal Hanns\_Krieghor · 2074, 4 |
| event\_signal · 57 | e.signal == 1 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L58) \[Lomarc / Mermaid's Lure\] · Lomarc, Mermaid's, Lure, someone, tonight, behind, i'll, meet |
| event\_signal · 59 | e.signal == 2 | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Renux_Herkanor.lua#L60) Father, reunions, chuckle, mention, family, really · question |

## T03720

**research** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua)

NPC candidates 2052, 2022, 2000, 2019, 2010

**Inputs** · hail / research / interested / problem / test animals / volatile / place them in the container / gnome / test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| VelarteSay · 111 | e.message:findi("hail") | [L112 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L112) Antonius, Bayle, Bloodsabers, Vegalys, Keldrane, investigation, worshipping, eventually, themselves, terrible · request, greeting · variable |
| VelarteSay · 113 | e.message:findi("research") | [L114 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L114) \[interested\] · Being, intelligence, conducting, interested, researcher, currently · request, question |
| VelarteSay · 115 | e.message:findi("interested") | [L116 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L116) Still, Interrogator's, Badge, intelligent, commitment, interested, rather, show · question · variable |
| VelarteSay · 117 | e.message:findi("problem") | [L118 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L118) \[test animals\] · Unfortunately, Plague, Bringer, Several, Dark, Reflection, attempting, describes, followers, important, briefing |
| VelarteSay · 119 | e.message:findi("test animals") | [L120 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L120) \[volatile\] · However, anti-epidemic', anti-disease, enchanted, imperfect, volatile |
| VelarteSay · 121 | e.message:findi("volatile") | [L122 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L122) \[place them in the container\] · enchantment, containers, enchanting, container, disperses |
| VelarteSay · 123 | e.message:findi("place them in the container") | [L124 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L124) \[gnome\] · enchantment, completely, containers, dreadfully, container · directions |
| VelarteSay · 125 | e.message:findi("gnome") | [L126 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L126) \[test\] · Oobnopterbevny, Biddilets, Plains, Karana, Anyway, infiltrated, conducting, containers, enchanted, prepared |
| VelarteSay · 127 | e.message:findi("test") | [L128 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L128) Researcher's, Briefing, Release, Empty, Enchanted, Jars, Researchers, Badge, conducted, consider, directed, diseased, explains · request, directions |
| VelarteTrade · 135 | Interrogator's Badge #2387 | [L136 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L136) \[problem\] · Vegalys, Temple, Life, However, successfully, assistance, conducting, briefing, continue · request, standing • QuestReward Research Briefing #18295 · XP 1000 · coin 0c 0s 0g 0p |
| VelarteTrade · 138 | Research Briefing #18295 | [L140 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L140) Time, successfully, experiment, briefing, complete, research · gratitude · variable • spawn2 \_ · spawner, 0, 0, -225, -236, 3, 0 • unique\_spawn Velarte\_Selire · 2022, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| VelarteTrade · - | — | return\_items NPC, player, e.trade |
| Velarte2Trade · 151>152 | jars == 3 and Empty Enchanted Jar 1 #2587 + Empty Enchanted Jar 2 #2588 + Empty Enchanted Jar 3 #2589 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(2001) | [L153 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L153) Researcher's, Badge, intelligence, returning, required, proven, pride · gratitude • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 2 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward Researcher's Badge #2583 · XP 10000 · coin 0c 0s 0g 0p |
| Velarte2Trade · 151>160 | jars == 3 and Empty Enchanted Jar 1 #2587 + Empty Enchanted Jar 2 #2588 + Empty Enchanted Jar 3 #2589 → otherwise | [L161 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L161) unfornate, appears, failed, though, coins • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 2 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward none · XP 1000 · coin math.random(5)c math.random(5)s math.random(5)g math.random(5)p |
| Velarte2Trade · 151 | jars == 3 and Empty Enchanted Jar 1 #2587 + Empty Enchanted Jar 2 #2588 + Empty Enchanted Jar 3 #2589 | ClearEvent ClearEvent • depop |
| Velarte2Trade · - | — | return\_items NPC, player, e.trade |
| SpawnerSpawn · - | — | spawnTiles spawnTiles eq.ChooseRandom(game1, game2, game3, game4, game5) |
| SpawnerSpawn · - | — | set\_timer "game\_over", 1080000 |
| SpawnerTimer · 182 | e.timer == "game\_over" | depop\_with\_timer 2022 • ClearEvent ClearEvent |
| TileTrade · 192 | jars \< 4 and Live Enchanted Rat: Jar 1 #2584 | QuestReward Empty Enchanted Jar 1 #2587 • spawn2 Healthy\_Rat · enchanted, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop |
| TileTrade · 197 | jars \< 4 and Live Enchanted Rat: Jar 2 #2585 | QuestReward Empty Enchanted Jar 2 #2588 • spawn2 Healthy\_Rat · enchanted, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop |
| TileTrade · 202 | jars \< 4 and Live Enchanted Rat: Jar 3 #2586 | QuestReward Empty Enchanted Jar 3 #2589 • spawn2 Healthy\_Rat · enchanted, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop |
| TileTrade · - | — | return\_items NPC, player, e.trade |
| EnchantedSpawn · - | — | set\_timer "ench", 1000 |
| Enchantedtimer · 216 | e.timer == "ench" | [L223 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/encounters/research.lua#L223) scurries, happily • stop\_timer "ench" • spawn2 Healthy\_Rat · healthy, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop |
| Enchantedtimer · 216>268>270>271>272>273 | e.timer == "ench" → npc\_list ~= nil → npc.NPCTypeID == diseased → npc.valid → npc:CalculateHeadingToTarget(x,y) == 128 → minNorth ~= nil and npc:CalculateDistance(x,y,z) \< minNorth | spawn2 Healthy\_Rat · healthy, 0, 0, npc.X, npc.Y, npc.Z, 0 • Depop |
| Enchantedtimer · 216>268>270>271>277>278 | e.timer == "ench" → npc\_list ~= nil → npc.NPCTypeID == diseased → npc.valid → npc:CalculateHeadingToTarget(x,y) == 256 → minSouth ~= nil and npc:CalculateDistance(x,y,z) \< minSouth | spawn2 Healthy\_Rat · healthy, 0, 0, npc.X, npc.Y, npc.Z, 0 • Depop |
| Enchantedtimer · 216>268>270>271>282>283 | e.timer == "ench" → npc\_list ~= nil → npc.NPCTypeID == diseased → npc.valid → npc:CalculateHeadingToTarget(x,y) == 192 → minWest ~= nil and npc:CalculateDistance(x,y,z) \< minWest | spawn2 Healthy\_Rat · healthy, 0, 0, npc.X, npc.Y, npc.Z, 0 • Depop |
| Enchantedtimer · 216>268>270>271>287>288 | e.timer == "ench" → npc\_list ~= nil → npc.NPCTypeID == diseased → npc.valid → npc:CalculateHeadingToTarget(x,y) \> 62 and npc:CalculateHeadingToTarget(x,y) \< 66 → minEast ~= nil and npc:CalculateDistance(x,y,z) \< minEast | spawn2 Healthy\_Rat · healthy, 0, 0, npc.X, npc.Y, npc.Z, 0 • Depop |
| spawnTiles · - | — | spawn2 tiles\[1\], 0, 0, tiles\[2\], tiles\[3\], tiles\[4\], tiles\[5\] |
| ClearEvent · - | — | depop\_all diseased |
| ClearEvent · - | — | depop\_all healthy |
| ClearEvent · - | — | depop\_all empty |
| ClearEvent · - | — | depop\_all enchanted |
| ClearEvent · - | — | depop spawner |
| event\_encounter\_load · - | — | register\_npc\_event "research" Event.say 2052 VelarteSay |
| event\_encounter\_load · - | — | register\_npc\_event "research" Event.trade 2052 VelarteTrade |
| event\_encounter\_load · - | — | register\_npc\_event "research" Event.trade 2022 Velarte2Trade |
| event\_encounter\_load · - | — | register\_npc\_event "research" Event.spawn 2000 SpawnerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "research" Event.timer 2000 SpawnerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "research" Event.trade 2019 TileTrade |
| event\_encounter\_load · - | — | register\_npc\_event "research" Event.spawn 2010 EnchantedSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "research" Event.timer 2010 Enchantedtimer |

## T03700

**Rineval Talyas** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rineval_Talyas.lua)

NPC candidates 2041

**Inputs** · hail / scribe / told me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rineval_Talyas.lua#L3) greeting · variable |
| event\_say · 4 | e.message:findi("scribe") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rineval_Talyas.lua#L5) strangely, looks, told · question · variable |
| event\_say · 6 | e.message:findi("told me") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rineval_Talyas.lua#L7) 1000, blessing, donation, platinum, offered, needed · request, directions, trade |
| event\_trade · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rineval_Talyas.lua#L13) Leave, sight · standing |
| event\_trade · 15 | Torn, burnt book #19071 + Torn, Frost covered book #19070 + platinum 1000 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rineval_Talyas.lua#L16) quickly, book · request • QuestReward Book of Scale #18302 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03701

**Rodgar the Tall** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rodgar_the_Tall.lua)

NPC candidates 2064

**Inputs** · hail / treant wood / favor / donate \| donation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rodgar_the_Tall.lua#L3) footwear · greeting · variable |
| event\_say · 4 | e.message:findi("treant wood") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rodgar_the_Tall.lua#L5) \[favor\] · Treant, Wood, months, favor, stock, trade, talk · question |
| event\_say · 6 | e.message:findi("favor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rodgar_the_Tall.lua#L7) Treant, Wood, Odus, Pearl, Erudin, Pearls, surrounding, thought, second, waters, four |
| event\_say · 8 | e.message:findi("donate") or e.message:findi("donation") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rodgar_the_Tall.lua#L9) Donate, Antonius, Bayle, imposed, coins, guild, taxes · question |
| event\_trade · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rodgar_the_Tall.lua#L15) Four, Odus, Pearls, Treant, Wood, deal |
| event\_trade · 17 | Pearl of Odus #13878 + Pearl of Odus #13878 + Pearl of Odus #13878 + Pearl of Odus #13878 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Rodgar_the_Tall.lua#L18) Wonderful, battling, treant, safer • Faction Merchants of Qeynos #291 2 • Faction Circle of Unseen Hands #223 -1 • Faction Antonius Bayle #219 1 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 1 • QuestReward Wooden Shards #13824 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03702

**Roesager Thusten** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua)

NPC candidates 2059

**Inputs** · hail / prime / disease / Bertoxxulous / proof / temple of life / niclaus

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L3) Roesager, Thusten, Paladin, Life, Prime, Healer, Norrath, destroy, disease, servant, death, loyal · request, hunt, directions, greeting, conflict · variable |
| event\_say · 4>5 | e.message:findi("prime") → player:GetFactionValue(NPC) \>= -500 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L6) Rodcet, Nife, Prime, Healer, Bertoxxulous, Norrath, Temple, Life, dedicated, released, resist, death, decay · conflict |
| event\_say · 4>7 | e.message:findi("prime") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L8) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 10>11 | e.message:findi("disease") → player:GetFactionValue(NPC) \>= -500 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L12) Plaguebringers, Bertoxxulous, Qeynos, followers, operates, believe, disease, proof |
| event\_say · 10>13 | e.message:findi("disease") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L14) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 16>17 | e.message:findi("Bertoxxulous") → player:GetFactionValue(NPC) \>= -500 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L18) Bertoxxulous, Plane, Disease, Norrath, Qeynos, followers, spreading, creature, already, across |
| event\_say · 16>19 | e.message:findi("Bertoxxulous") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L20) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 22>23 | e.message:findi("proof") → player:GetFactionValue(NPC) \>= -500 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L24) Someone, Plaguebringer, Qeynos, Temple, Life, influence, searching, spreading, suspected, anything · request, directions |
| event\_say · 22>25 | e.message:findi("proof") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L26) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 28>29 | e.message:findi("temple of life") → player:GetFactionValue(NPC) \>= -500 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L30) Temple, Life, Prime, Healer, North, Qeynos, Enter, Pool, Jahnda, dedicated, magically, glowing, appear, inside · directions |
| event\_say · 28>31 | e.message:findi("temple of life") → otherwise | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L32) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 34>35 | e.message:findi("niclaus") → player:GetFactionValue(NPC) \>= 200 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L36) Niclaus, Ressinn, Qeynos, Hills, Jahnda, appreciated, investigate, sightings, continue, paladins · request, question • SummonCursorItem Note to Niclaus #18970 |
| event\_say · 34>38 | e.message:findi("niclaus") → player:GetFactionValue(NPC) \>= 0 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L39) Temple, Life, entrusted, delicate, members, friend, matter |
| event\_say · 34>40 | e.message:findi("niclaus") → otherwise | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L41) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= -500 and A Sealed Letter #18802 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Roesager_Thusten.lua#L49) Rodcet, Temple, Life, Plaguebringer, searching, against, praised, behalf, reward · gratitude • Faction Priests of Life #341 50 • Faction Knights of Thunder #280 15 • Faction Guards of Qeynos #262 25 • Faction Bloodsabers #221 -12 • Faction Antonius Bayle #219 7 • QuestReward Potion of Light Healing #14007 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03703

**Sabnie Blagard** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sabnie_Blagard.lua)

NPC candidates 2083

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sabnie_Blagard.lua#L4) Crow's, Qeynos, recommend, traveler, special, thirsty, trying · greeting |
| event\_waypoint\_arrive · 11 | e.wp == 10 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sabnie_Blagard.lua#L12) someone, order · question • signal Tubal\_Weaver · 2062, 1 |
| event\_waypoint\_arrive · 14 | e.wp == 18 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sabnie_Blagard.lua#L15) Tubal, doesn't, suspect, thing, poor • signal Crow · 2063, 3 |
| event\_signal · 26 | e.signal == 1 and xloc == 368 and yloc == 82 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sabnie_Blagard.lua#L27) See source • signal Crow · 2063, 1 |
| event\_signal · 29 | e.signal == 2 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sabnie_Blagard.lua#L30) Fine, creeps, gives • signal Crow · 2063, 2 |
| event\_signal · 32 | e.signal == 3 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sabnie_Blagard.lua#L33) clueless, missed, i've • signal Tubal\_Weaver · 2062, 2 |
| event\_signal · 35 | e.signal == 4 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sabnie_Blagard.lua#L36) anything, happened, careful · warning • signal Tubal\_Weaver · 2062, 3 |
| event\_signal · 38 | e.signal == 5 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sabnie_Blagard.lua#L39) That's, Nothing, little, weird, worry, he's • signal Crow · 2063, 4 |
| event\_signal · 41 | e.signal == 6 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sabnie_Blagard.lua#L42) Hee |

## T03721

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "research" |

## T03704

**Seta Bakindo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua)

NPC candidates 2086

**Inputs** · hail / what test / ready \| begin / cap / bracer / sleeve / sandal / trouser / glove / robe / problem / silent fist clan member / who.\* tomer / find him / found tomer \| brought tomer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L4) \[tests\] · Master, Seta, Silent, Fist, Clan, currently, complete, deadlier, mastered, recruits · greeting |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("what test") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L6) \[ready to begin the tests\] · Silent, Fist, Assembly, Kit, attribute, training, explain, passing, present |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready") or e.message:findi("begin") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L8) \[Cap / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes\] · Qeynos, Armor, Silent, Fist, Cap, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes, surroundings, adventuring, different · request, directions · variable • SummonCursorItem Silent Fist Assembly Kit #17270 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L11) 2, Woven, Spider, Silks, 1, Skeleton, Tibia, Field, Rat, Skull, Cloth, Cap, Silent, Fist • SummonCursorItem An Enchanted Cap Pattern #22583 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L14) 1, Woven, Spider, Silk, 2, Rat, Whiskers, Gnoll, Jawbone, Cloth, Wristband, Bracer, Silent, Fist • SummonCursorItem An Enchanted Bracer Pattern #22584 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L17) 2, Woven, Spider, Silks, Rabid, Wolf, Hides, Cloth, Sleeves, Silent, Fist, assembly, material, combine • SummonCursorItem An Enchanted Sleeves Pattern #22586 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sandal") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L20) 3, Woven, Spider, Silks, 1, Severed, Gnoll, Foot, Backbone, Bone, Chip, Cloth, Sandals, Silent • SummonCursorItem An Enchanted Sandals Pattern #22585 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("trouser") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L23) 4, Woven, Spider, Silks, 1, Bandit, Sash, Matted, Lion, Pelt, Giant, Egg, Sack, Trousers • SummonCursorItem An Enchanted Trousers Pattern #22587 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L26) 3, Woven, Spider, Silks, 1, Giant, Fire, Beetle, Eye, Chunk, Meat, Ale, Young, Puma • SummonCursorItem An Enchanted Gloves Pattern #22588 |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("robe") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L29) \[problem\] · 5, Woven, Spider, Silks, 1, High, Quality, Cat, Pelt, Shadow, Wolf, Paw, Severed, Gnoll • SummonCursorItem An Enchanted Robe Pattern #22589 |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("problem") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L32) \[Silent Fist clan member\] · Qeynos, Silent, Fist, individuals, themselves, muggings, numerous, corrupt |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("silent fist clan member") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L34) Konem, Matse, Qeynos, Hills, Sayers, Lately, Rid, 1, High, Quality, Gnoll, Fur, demanding, providing · request, directions, trade |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("who.\* tomer") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L36) \[find him\] · Tomer, starting, haven't, someone, really, heard · directions, question |
| event\_say · 2>37>38 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("find him") → player:GetFaction(NPC) \<= 5 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L39) Qeynos, Gates, Seta, brothers, reported, haven't, defend, escort · directions |
| event\_say · 2>37>40 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("find him") → otherwise | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L41) previous, actions, disgust, nothing, guild · standing |
| event\_say · 2>43 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("found tomer") or e.message:findi("brought tomer") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L44) Tomer, thought, young, last, seen, we'd · variable • signal Tomer\_Instogle · 2030, 1 |
| event\_say · 47>48 | otherwise → e.message:findi("hail") | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L49) Master, Seta, Silent, Fist, Clan, currently, deadlier, mastered, recruits, strength · greeting |
| event\_say · 47>50 | otherwise → e.message:findi("problem") | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L51) \[Silent Fist clan member\] · Qeynos, Silent, Fist, individuals, themselves, muggings, numerous, corrupt |
| event\_say · 47>52 | otherwise → e.message:findi("silent fist clan member") | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L53) Konem, Matse, Qeynos, Hills, Sayers, Lately, Rid, 1, High, Quality, Gnoll, Fur, demanding, providing · request, directions, trade |
| event\_say · 47>54 | otherwise → e.message:findi("who.\* tomer") | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L55) \[find him\] · Tomer, starting, haven't, someone, really, heard · directions, question |
| event\_say · 47>56>57 | otherwise → e.message:findi("find him") → player:GetFaction(NPC) \<= 5 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L58) Qeynos, Gates, Seta, brothers, reported, haven't, defend, escort · directions |
| event\_say · 47>56>59 | otherwise → e.message:findi("find him") → otherwise | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L60) previous, actions, disgust, nothing, guild · standing |
| event\_say · 47>62 | otherwise → e.message:findi("found tomer") or e.message:findi("brought tomer") | [L63 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L63) Tomer, thought, young, last, seen, we'd · variable • signal Tomer\_Instogle · 2030, 1 |
| event\_trade · 72 | Sironan's Head #27425 + Yalroen's Head #27426 + High Quality Gnoll Fur #27427 | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Seta_Bakindo.lua#L73) Konem, enlightenment, tranquility, beginning, farewell, corrupt · gratitude • Faction Silent Fist Clan #309 10 • Faction Guards of Qeynos #262 1 • Faction Ashen Order #361 1 • QuestReward Silent Fist Clansman Hand Wraps #27494 · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03705

**Shenro Kazpur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Shenro_Kazpur.lua)

NPC candidates 2076

**Inputs** · hail / lusun

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Shenro_Kazpur.lua#L3) Shenro, Kazpur, Silent, Fist, Clan, merchant, welcome, humble, shop · greeting |
| event\_say · 4 | e.message:findi("lusun") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Shenro_Kazpur.lua#L5) Ahhh, Sun, Norrath, disciplines, techniques, knowledge, studying, traveled |

## T03706

**Sneed Galliway** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sneed_Galliway.lua)

NPC candidates 2067

**Inputs** · hail / problem / ronn castekin / tax

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sneed_Galliway.lua#L3) \[problem\] · Sneed, Galliway, Qeynos, adventurers, merchant, citizen, general, problem · greeting · variable |
| event\_say · 4 | e.message:findi("problem") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sneed_Galliway.lua#L5) Shhh, diseased, digging, killing, problem, rations · request |
| event\_say · 6 | e.message:findi("ronn castekin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sneed_Galliway.lua#L7) Ronn, Full, aqueducts, dangerous, recognize, swimming, dressed · directions, standing, question |
| event\_say · 8 | e.message:findi("tax") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sneed_Galliway.lua#L10) Vicus, convince, better, paying, heck · question · variable • Faction Merchants of Qeynos #291 -1 • SummonCursorItem Galliway's Tax Payment #13172 |
| event\_trade · 19 | Rat Head #13717 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Sneed_Galliway.lua#L20) ratslayer, promised, between, regular, person · gratitude • Faction Merchants of Qeynos #291 25 • Faction Circle of Unseen Hands #223 -5 • Faction Antonius Bayle #219 3 • Faction Coalition of Tradefolk #229 2 • Faction Guards of Qeynos #262 5 • QuestReward pool Water Flask #13006 \| Bandages #13009 \| Torch #13002 \| Fishing Pole #13100 · XP 200 · coin math.random(10)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03707

**Suuspa Clanim** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua)

NPC candidates 2058

**Inputs** · hail / Bertoxxulous / new disease / Bloodsabers / join the fight / rat-shaped ring \| rat shaped ring / Prime Healer \| Rodcet Nife / trintle.\* attack / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L3) \[Prime Healer / Bertoxxulous / new disease\] · Temple, Life, Prime, Healer, Bertoxxulous, disease, tribute, welcome, heart, makes · greeting, trade, question · variable |
| event\_say · 4 | e.message:findi("Bertoxxulous") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L5) \[new disease\] · Norrath, imperfections, diseases, disease, spawned, become · directions |
| event\_say · 6 | e.message:findi("new disease") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L7) \[Bloodsabers / join the fight\] · Bloodsabers, Bertoxxulous, condemned, followers, disease, called, temple · question |
| event\_say · 8 | e.message:findi("Bloodsabers") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L9) extinct, talents, employ, reason, knew |
| event\_say · 10>11 | e.message:findi("join the fight") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L12) \[rat-shaped ring\] · Plaguebringer, End, Bloodsabers, rat-shaped, worship, member, return, reward · request, directions, gratitude |
| event\_say · 10>13 | e.message:findi("join the fight") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L14) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 16 | e.message:findi("rat-shaped ring") or e.message:findi("rat shaped ring") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L17) \[new disease\] · rat-shaped, disease, ring, sign · question |
| event\_say · 18 | e.message:findi("Prime Healer") or e.message:findi("Rodcet Nife") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L19) Rodcet, Nife, Prime, Healer, sustainer, supports, begin, exist, down |
| event\_say · 20 | e.message:findi("trintle.\* attack") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L21) Impossible, Maybe, Trintle, Bertoxxulous, madness, tainted, reason, speak, words · question |
| event\_say · 22 | e.message:findi("heal") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L23) Brother, Tonmerk, Plorsin, request, speak |
| event\_trade · 30 | player:GetFactionValue(NPC) \>= 0 and Rat Shaped Ring #13301 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L31) Norrath, Plaguebringer, cleansed, continue, follower, another, others · request, gratitude • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 2 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward none · XP 1000 · coin math.random(10)c math.random(10)s 0g 0p |
| event\_trade · 39 | player:GetFactionValue(NPC) \>= 0 and Busted Prayer Beads #13908 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Suuspa_Clanim.lua#L40) Hmph, Trintle, shattered, anything, appears, members, reward · gratitude • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 2 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward none · XP 1000 · coin math.random(10)c math.random(10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03708

**Svena Ironforge** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Svena_Ironforge.lua)

NPC candidates 2068

**Inputs** · hail / tayla / her kind

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Svena_Ironforge.lua#L3) Ironforge, Jewelers, Serpent's, Spine, welcome, finest, side · greeting |
| event\_say · 4 | e.message:findi("tayla") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Svena_Ironforge.lua#L5) \[her kind\] · Tayla, half-sister, closer, sweet, dear, kind · standing |
| event\_say · 6 | e.message:findi("her kind") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Svena_Ironforge.lua#L7) Tayla, Qeynos, Poor, halfbreed, populace, torment, longer, elven |

## T03709

**Togahn Sorast** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua)

NPC candidates 2087

**Inputs** · hail / white \| yellow \| orange / headbands / red headband / brother dareb / splitpaw / Ghanex Drah / purple headband / evil items / skull / Dagger of Marnek / Coronet of Buried Blood / blue headband / black headband / LuSun

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L9) \[headbands\] · Second, Master, Togahn, Sorast, contribution, headbands, advanced, members, reward · request, gratitude, greeting |
| event\_say · 10 | e.message:findi("white") or e.message:findi("yellow") or e.message:findi("orange") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L11) Brother, Phin, headbands, earning, gives |
| event\_say · 12 | e.message:findi("headbands") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L13) \[Red, Purple, and Blue Headbands\] · Silent, Fist, Clan, Headbands, Phin, White, Yellow, Orange, Red, Purple, Blue, completed, students, colored · request |
| event\_say · 14>15 | e.message:findi("red headband") → player:GetFactionValue(NPC) \>= 275 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L16) \[Brother Dareb\] · Silent, Fist, Clan, Hmmm, Brother, Dareb, certainly, headband, deserve, skilled, wearing · directions, gratitude, question · variable |
| event\_say · 14>17 | e.message:findi("red headband") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L18) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 14>19 | e.message:findi("red headband") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L20) previous, actions, disgust, nothing, guild · standing |
| event\_say · 22>23 | e.message:findi("brother dareb") → player:GetFactionValue(NPC) \>= 275 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L24) \[Splitpaws / Ghanex Drah\] · Dareb, Plains, South, Karana, Splitpaw, Shen, Karanas, Splitpaws, Ghanex, Drah, Silent, Fist, disappeared, especially · request, directions, gratitude · variable |
| event\_say · 22>25 | e.message:findi("brother dareb") → player:GetFactionValue(NPC) \>= 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L26) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 22>27 | e.message:findi("brother dareb") → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L28) previous, actions, disgust, nothing, guild · standing |
| event\_say · 30>31 | e.message:findi("splitpaw") → player:GetFactionValue(NPC) \>= 275 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L32) Splitpaws, South, Karana, powerful, recently, brother, haven't, burrow · directions, standing |
| event\_say · 30>33 | e.message:findi("splitpaw") → player:GetFactionValue(NPC) \>= 0 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L34) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 30>35 | e.message:findi("splitpaw") → otherwise | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L36) previous, actions, disgust, nothing, guild · standing |
| event\_say · 38>39 | e.message:findi("Ghanex Drah") → player:GetFactionValue(NPC) \>= 275 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L40) Ghanex, Drah, Splitpaw, Antonica, necromancy, stronghold, dabbling, powerful, subjects |
| event\_say · 38>41 | e.message:findi("Ghanex Drah") → player:GetFactionValue(NPC) \>= 0 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L42) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 38>43 | e.message:findi("Ghanex Drah") → otherwise | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L44) previous, actions, disgust, nothing, guild · standing |
| event\_say · 46>47 | e.message:findi("purple headband") → player:GetFactionValue(NPC) \>= 350 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L48) \[evil items\] · Silent, Fist, Clan, Antonica, Norrath, discovered, throughout, dangerous, dedicated, destroyed · request, gratitude, standing, question · variable |
| event\_say · 46>49 | e.message:findi("purple headband") → player:GetFactionValue(NPC) \>= 0 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L50) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 46>51 | e.message:findi("purple headband") → otherwise | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L52) previous, actions, disgust, nothing, guild · standing |
| event\_say · 54>55 | e.message:findi("evil items") → player:GetFactionValue(NPC) \>= 350 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L56) \[Skull of Jhen'Tra / Dagger of Marnek / Coronet of Buried Blood\] · Antonica, Skull, Jhen, Tra, Dagger, Marnek, Coronet, Buried, Blood, creations, currently, destroyed, jhen'tra, exactly · request, directions, conflict · variable |
| event\_say · 54>57 | e.message:findi("evil items") → player:GetFactionValue(NPC) \>= 0 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L58) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 54>59 | e.message:findi("evil items") → otherwise | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L60) previous, actions, disgust, nothing, guild · standing |
| event\_say · 62>63 | e.message:findi("skull") → player:GetFactionValue(NPC) \>= 350 | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L64) Skull, Jhen, Tra, Lake, Rathetear, Apparently, resurfaced, ancestors, jhen'tra, powerful, becomes · request |
| event\_say · 62>65 | e.message:findi("skull") → player:GetFactionValue(NPC) \>= 0 | [L66 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L66) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 62>67 | e.message:findi("skull") → otherwise | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L68) previous, actions, disgust, nothing, guild · standing |
| event\_say · 70>71 | e.message:findi("Dagger of Marnek") → player:GetFactionValue(NPC) \>= 350 | [L72 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L72) Dagger, Marnek, Jaull, Solusek, Burning, Prince, Antonica, Legend, Erudin, Prexus, 10, Though, Marnek's, Befallen · request |
| event\_say · 70>73 | e.message:findi("Dagger of Marnek") → player:GetFactionValue(NPC) \>= 0 | [L74 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L74) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 70>75 | e.message:findi("Dagger of Marnek") → otherwise | [L76 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L76) previous, actions, disgust, nothing, guild · standing |
| event\_say · 78>79 | e.message:findi("Coronet of Buried Blood") → player:GetFactionValue(NPC) \>= 350 | [L80 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L80) Coronet, Buried, Blood, High, Priest, Plexant, Temple, Innoruuk, Prince, Hate, Apparently, Permafrost, followers, headdress · conflict |
| event\_say · 78>81 | e.message:findi("Coronet of Buried Blood") → player:GetFactionValue(NPC) \>= 0 | [L82 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L82) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 78>83 | e.message:findi("Coronet of Buried Blood") → otherwise | [L84 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L84) previous, actions, disgust, nothing, guild · standing |
| event\_say · 86 | e.message:findi("blue headband") | [L87 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L87) Sorry, currently, headbands, check, later, blue |
| event\_say · 88 | e.message:findi("black headband") | [L89 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L89) \[Lu'Sun\] · Sun, devotion, headband, heroism, highest, honors |
| event\_say · 90 | e.message:findi("LuSun") | [L91 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L91) Ahhh, Sun, Norrath, disciplines, techniques, knowledge, studying, traveled |
| event\_trade · 101 | player:GetFactionValue(NPC) \>= 275 and Orange Headband #10112 + Head of Ghanex Drah #13165 + Dareb's Skull #13166 + Head of Shen #13167 | [L102 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L102) Clan, Shen, Dareb's, Ghanex, Silent, Fist, travelers, headband, finally, honored, present · conflict · variable • Faction Silent Fist Clan #309 75 • Faction Guards of Qeynos #262 11 • Faction Ashen Order #361 5 • QuestReward Red Headband #10113 · XP 1600 · coin 0c 0s 0g 0p |
| event\_trade · 108 | player:GetFactionValue(NPC) \>= 350 and Red Headband #10113 + Skull of Jhen\`Tra #13168 + Dagger of Marnek #13169 + Zaharn's Coronet #3000 | [L109 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Togahn_Sorast.lua#L109) Silent, Fist, Clan, dedication, headband, courage, purple, recent · gratitude · variable • Faction Silent Fist Clan #309 100 • Faction Guards of Qeynos #262 15 • Faction Ashen Order #361 5 • QuestReward Purple Headband #10114 · XP 3200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03710

**Tomer Instogle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tomer_Instogle.lua)

NPC candidates 2030

**Inputs** · Hail / dogs \| mutts / clan / seta.\* find you / carry.\* backpack / lead.\* seta

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5>6 | closeby == 0 → e.message:findi("Hail") → player:GetFaction(NPC) \<= 5 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tomer_Instogle.lua#L7) \[dogs\] · Ahhhgggg, Clan, House, fight, it'll, mangy, tough, dogs • stop\_timer "cooldown" • start 75 |
| event\_say · 4>5>11 | closeby == 0 → e.message:findi("Hail") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tomer_Instogle.lua#L12) Knowing, Master, Sun, Leave, reputation, mention, caused, friend, lu'sun · standing, question |
| event\_say · 4>14 | closeby == 0 → e.message:findi("dogs") or e.message:findi("mutts") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tomer_Instogle.lua#L15) Darkpaws, They've, pretty, theirs, badly, beat, it's |
| event\_say · 4>16 | closeby == 0 → e.message:findi("clan") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tomer_Instogle.lua#L17) Silent, Fist, Clan, someone, member, guild · directions |
| event\_say · 4>18 | closeby == 0 → e.message:findi("seta.\* find you") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tomer_Instogle.lua#L19) \[mutts / backpack\] · backpack, goodness, vicious, carry, found · gratitude, question |
| event\_say · 4>20 | closeby == 0 → e.message:findi("carry.\* backpack") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tomer_Instogle.lua#L21) \[Silent Fist Clan\] · Master, Seta, Silent, Fist, Clan, friend, lead · gratitude, question • SummonCursorItem Ruined Backpack #13769 |
| event\_say · 4>23 | closeby == 0 → player:GetFaction(NPC) \<= 5 and e.message:findi("lead.\* seta") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tomer_Instogle.lua#L24) Lead, Seta, rescued, follow, inform • follow player.ID • set\_timer "cooldown", 1800000 |
| event\_signal · 33 | e.signal == 1 and closeby == 0 and (NPC.X \>= 300 and NPC.X \<= 340) and (NPC.Y \>= 250 and NPC.Y \<= 285) | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tomer_Instogle.lua#L34) accepting, quests • [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tomer_Instogle.lua#L38) friend, return, thanks, saved, life · request, gratitude • set\_timer "cooldown", 1800000 |
| event\_trade · 45 | closeby == 1 and Ruined Backpack #13769 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tomer_Instogle.lua#L46) Silent, Fist, Clan, chaotic, makings, protect, guide, proud • Faction Silent Fist Clan #309 35 • Faction Guards of Qeynos #262 5 • Faction Ashen Order #361 1 • QuestReward none · XP 100 · coin 0c 0s 0g 0p • set\_timer "cooldown", 1200000 |
| event\_timer · - | — | start 75 |
| event\_timer · - | — | stop\_timer "cooldown" |

## T03711

**Tonmerk Plorsin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua)

NPC candidates 2089

**Inputs** · hail / cure disease / cure poison / healing / prime healer \| rodcet nife / academy of arcane science / pickup.\* reagent / Serna Tasknon / shark powder / bertoxxulous \| plaguebringer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L3) \[Prime Healer / Rodcet Nife / healing / cure disease / cure poison\] · Temple, Life, Prime, Healer, Rodcet, Nife, Qeynos, citizens, resident, disease, healing, require · greeting, trade |
| event\_say · 4 | e.message:findi("cure disease") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L5) First, bandages, require, dampen, fetch, juice · request |
| event\_say · 6 | e.message:findi("cure poison") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L7) casting, contain, require, poison, focus |
| event\_say · 8 | e.message:findi("healing") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L9) binding, perform, tribute, wounds, coins · trade |
| event\_say · 10 | e.message:findi("prime healer") or e.message:findi("rodcet nife") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L11) \[Academy of Arcane Science\] · Him, Temple, Life, Engineered, Academy, Arcane, Science, sustaining, built, force, honor |
| event\_say · 12 | e.message:findi("academy of arcane science") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L13) \[pickup a reagent\] · Academy, Arcane, Science, Antonica, Freeport, engineering, pertaining, knowledge, resources, faithful · directions |
| event\_say · 14>15 | e.message:findi("pickup.\* reagent") → player:GetFaction(NPC) \> 5 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L16) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 14>17 | e.message:findi("pickup.\* reagent") → player:GetFaction(NPC) \> 4 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L18) Temple, Life, entrusted, delicate, members, friend, matter |
| event\_say · 14>19 | e.message:findi("pickup.\* reagent") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L20) \[Serna Tasknon / shark powder\] · Freeport, Temple, Marr, Within, Serna, Tasknon, exchange, ability, journey, cleric, endure · request, directions • SummonCursorItem Inert Potion #13983 |
| event\_say · 23 | e.message:findi("Serna Tasknon") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L24) Serna, Tasknon, Priests, Marr, Freeport, Temple, healing, studied, member, found, trade |
| event\_say · 25 | e.message:findi("shark powder") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L26) Serna, Tasknon, Freeport, Toresian, Last, Erudin, returned, strength, however, create, potion · request |
| event\_say · 27 | e.message:findi("bertoxxulous") or e.message:findi("plaguebringer") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L28) Bertoxxulous, Temple, Life, disease, serves, sworn, evil, lord |
| event\_trade · 35 | Shark Powder #12125 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L36) Surely, Freeport, Rodcet, Nife, compensation, ability, defend, easily, friend · request, gratitude • Faction Priests of Life #341 20 • Faction Knights of Thunder #280 6 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -5 • Faction Antonius Bayle #219 3 • QuestReward Spell: Smite #15016 · XP 100000 · coin 0c 0s math.random(30)g 0p |
| event\_trade · 44 | Bog Juice #16581 + Bandages #13009 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L45) Rodcet, Nife, righteous, health, flows, glory, body • CastSpell 96, player.ID |
| event\_trade · 47 | Snake Fang #13067 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L48) Rodcet, Nife, righteous, health, flows, glory, body • CastSpell 95, player.ID |
| event\_trade · 50 | gold 5 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tonmerk_Plorsin.lua#L51) Rodcet, Nife, righteous, health, flows, glory, body • CastSpell 17, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03712

**Tubal Weaver** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tubal_Weaver.lua)

NPC candidates 2062

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tubal_Weaver.lua#L8) Someone, thing-a-ma-jig, perfectly, dropped, finders, keepers |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tubal_Weaver.lua#L15) Tubal, Weaver, Highkeep, Qeynos, adventurers, beetle-free, themselves, guardsman, merchants · greeting · variable |
| event\_waypoint\_arrive · 20 | e.wp == 2 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tubal_Weaver.lua#L21) Whew, minutes, parched |
| event\_waypoint\_arrive · 23 | e.wp == 15 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tubal_Weaver.lua#L24) sweetheart, upstairs, usual, i'll · request, question • signal Sabnie\_Blagard · 2083, 1 |
| event\_waypoint\_arrive · 26 | e.wp == 38 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tubal_Weaver.lua#L27) Tubal, Weaver, business, open |
| event\_signal · 36 | e.signal == 1 and xloc == 372 and yloc == 37 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tubal_Weaver.lua#L37) wise · question • signal Sabnie\_Blagard · 2083, 3 |
| event\_signal · 39 | e.signal == 2 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tubal_Weaver.lua#L40) friends, coming, longer, can't, repay · trade • signal Sabnie\_Blagard · 2083, 4 |
| event\_signal · 42 | e.signal == 3 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tubal_Weaver.lua#L43) Don't, numbered, suspects, together, better, sugar |

## T03713

**Tyokan Mekase** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tyokan_Mekase.lua)

NPC candidates 2004

**Inputs** · hail / scroll strongbox / whysia / prayer bead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tyokan_Mekase.lua#L3) \[scroll strongboxes\] · Temple, Life, exclusively, strongboxes, members, scroll, unsure |
| event\_say · 4>5 | e.message:findi("scroll strongbox") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tyokan_Mekase.lua#L6) \[Whysia\] · Most, 20, Whysia, 30, 40, strongboxes, numbered, personal, handles, members · request |
| event\_say · 4>7 | e.message:findi("scroll strongbox") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tyokan_Mekase.lua#L8) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 10 | e.message:findi("whysia") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tyokan_Mekase.lua#L11) Whysia, night, quite, shift, works |
| event\_say · 12>13 | e.message:findi("prayer bead") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tyokan_Mekase.lua#L14) Priests, Life, 100, necklaces, donation, recharge, standing, blessed · trade |
| event\_say · 12>15 | e.message:findi("prayer bead") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tyokan_Mekase.lua#L16) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tyokan_Mekase.lua#L23) High, Priestess, Jahnda, 100, instructed, donation, beads, coins, gold · trade |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 100 and T.O.L. 2020 #13306 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tyokan_Mekase.lua#L26) defender, turning, life · question • QuestReward pool Spell: Inspire Fear #15126 \| Spell: Greater Healing #15015 \| Spell: Ward Summoned #15248 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 0 and Prayer Beads #13296 + gold 100 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Tyokan_Mekase.lua#L29) Use, charged, health, beads • QuestReward Prayer Beads #13296 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03714

**Umvera Dekash** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Umvera_Dekash.lua)

NPC candidates 2154

**Inputs** · hail / interested / offer / information

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Umvera_Dekash.lua#L3) \[interested\] · interested, merchants, merchant, doesn't, library · question · variable |
| event\_say · 4 | e.message:findi("interested") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Umvera_Dekash.lua#L5) \[offer\] · purchasing, librarian, building, clearly, divine · question |
| event\_say · 6 | e.message:findi("offer") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Umvera_Dekash.lua#L7) \[information\] · Excellent, information, difficult, gather, days, idea · request, question |
| event\_say · 8 | e.message:findi("information") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Umvera_Dekash.lua#L9) Even, Tesch, Val, Split, Paw, diviners, believe, nothing, origins, scrolls · request, gratitude |
| event\_trade · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Umvera_Dekash.lua#L15) scrolls, idiot, four, kind · question |
| event\_trade · 17 | Helle Splitpaw-Haut #18504 + Tanned Split Paw Skin #18505 + Tanned Split Paw Skin #18506 + Tanned Split Paw Skin #18507 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Umvera_Dekash.lua#L19) Let's, Right, Jheron, Felkis, Freeport, Velith, Bardo's, establishment, translated, correctly, complete, believe · request • QuestReward Tesch Val Compilation #18508 · exp 2500 |
| event\_trade · 21 | Pawbook #18510 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Umvera_Dekash.lua#L23) Durkis, Battlemore, Butcherblock, Mountains, importantly, remarkable, wonderful, returned, scribble · request, question • QuestReward A Note To Battlemore #8910 · exp 12000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03715

**Vegalys Keldrane** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua)

NPC candidates 2051

**Inputs** · hail / responsible / plan / careless / outside help / unravel / complain / Earron Huntlan / alarm / concerned citizens / help / individual that unleashed this plague / still missing / investigator / serious / advance / interrogators / unleashed this plague

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L6) \[responsible\] · Council, Qeynos, Antonius, Bayle, apprehending, individuals, responsible, unleashing, terrible · directions, greeting |
| event\_say · 7 | e.message:findi("responsible") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L8) \[plan\] · Plains, Karana, Bertoxxulous, Bloodsabers, Antonius, Bayle, responsible, followers, overthrow, unleashed, involved |
| event\_say · 9 | e.message:findi("plan") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L10) \[careless\] · Highpass, Hold, stragglers, themselves, careless, rendered, virulent · hunt |
| event\_say · 11 | e.message:findi("careless") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L12) \[outside help\] · individuals, scoundrels, afterward, construct, loathsome |
| event\_say · 13 | e.message:findi("outside help") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L14) \[unravel\] · Gnolls, Choosing, Rodcet, untrustworthy, scoundrels, concerned, desperate, foolishly |
| event\_say · 15 | e.message:findi("unravel") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L16) \[complain\] · Aside, trafficked, materials, careless, citizens, complain |
| event\_say · 17 | e.message:findi("complain") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L18) \[Earron Huntlan\] · Obviously, Earron, Huntlan, Lion's, Mane, Though, complainers, frightened, proprieter, questioned, rightfully |
| event\_say · 19 | e.message:findi("Earron Huntlan") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L20) \[alarm\] · Earron, individuals, conspiracy, character, concerned, happening |
| event\_say · 21 | e.message:findi("alarm") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L22) \[concerned citizens\] · Kabor, Getting, Needless, Prime, Healer, Were, investigations, determining, accomplish, concerned, succeeded |
| event\_say · 23 | e.message:findi("concerned citizens") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L24) \[help\] · Qeynos, Bloodsabers, Though, devastating, incomplete, retaliated, uncovered, captured · gratitude, conflict, question |
| event\_say · 25 | e.message:findi("help") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L26) \[investigator\] · Excellent, Bloodsabers, Nevertheless, investigators, investigator, throughout, committed, influence · directions, question |
| event\_say · 27 | e.message:findi("individual that unleashed this plague") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L28) \[still missing\] · Azibelle, Spavin, Mordavin, Telase, Qeynos, investigators, apparently, attempted, bodyguard, concubine · request, directions, conflict |
| event\_say · 29 | e.message:findi("still missing") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L30) Kane, Guard, Helminth, Qeynos, Researcher's, Badge, intelligence, recommended, whereabouts, personally, complete · request, directions |
| event\_say · 31 | e.message:findi("investigator") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L32) \[serious\] · Investigator's, Badge, Antonius, Bayle, Qeynos, loyalties, official, council, forgive, perform · variable |
| event\_say · 33 | e.message:findi("serious") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L34) Robbie, Shilster, Northern, Plains, Karana, investigators, trafficking, completely, contraband, flagrant · request |
| event\_say · 35 | e.message:findi("advance") and player:HasItem(18289) == true | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L36) However, investigators, information, trustworthy, influences, implement · request |
| event\_say · 37 | e.message:findi("advance") and player:HasItem(2386) == true | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L38) \[interrogators / research\] · Interested, Excellent, Velarte, Selire, Temple, Life, interrogators, information, advancing, operation, gathered · question |
| event\_say · 39 | e.message:findi("advance") and player:HasItem(2583) == true | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L40) \[interrogators / research / individual that unleashed this plague\] · Interested, Velarte, Selire, Temple, Life, Lastly, interrogators, information, individual, unleashed, continue · request, question |
| event\_say · 41 | e.message:findi("interrogators") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L42) Qeynos, Badge, investigator's, interrogators, investigators, interested, murderers · request, standing |
| event\_say · 43 | e.message:findi("unleashed this plague") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L44) \[still missing\] · Azibelle, Spavin, Mordavin, Telase, Qeynos, investigators, apparently, attempted, bodyguard, concubine · request, directions, conflict |
| event\_say · 45 | e.message:findi("still missing") | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L46) Kane, Guard, Helminth, Qeynos, Researcher's, Badge, intelligence, recommended, whereabouts, personally, complete · request, directions |
| event\_trade · 53 | Cracked Corrupt Guard Helm #2173 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L54) Commit, Investigators, Antonius, Bayle, Investigator's, Badge, jurisdiction, accurately, authorized, everything, carefully · gratitude • Faction Antonius Bayle #219 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Kane Bayle #273 -1 • Faction Merchants of Qeynos #291 1 • QuestReward Investigator's Briefing #18289 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 61 | Investigator's Badge #2386 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L62) carefully, dangerous, briefing, document, mission • QuestReward Interrogator's Briefing #18292 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 64 | Researcher's Badge #2583 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L65) Helminth, Azibelle, Spavin, investigator, operation, complete, happened, personal · request, directions • QuestReward Seal of Vegalys #2694 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 67 | Seal of Vegalys #2694 + Head of Azibelle Spavin #2392 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Vegalys_Keldrane.lua#L68) Guard, Helminth, Kane, Bayle, Azibelle, Spavin, Badge, Honor, investigators, distinction, righteous, saddenned, saddened · request, conflict, question · variable • Faction Antonius Bayle #219 5 • Faction Guards of Qeynos #262 5 • Faction Ring of Scale #304 -5 • Faction Kane Bayle #273 -5 • Faction Merchants of Qeynos #291 5 • QuestReward Qeynos Badge of Honor #2388 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03716

**Whysia Flock** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua)

NPC candidates 2111

**Inputs** · hail / scroll strongbox / tyokan / recharge.\* shining star / prayer bead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L3) \[scroll strongbox\] · Feel, Most, convenience, strongbox, browsing, clerics, evening · variable |
| event\_say · 4>5 | e.message:findi("scroll strongbox") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L6) \[Tyokan\] · 30, 40, Tyokan, 20s, Presently, strongboxes, numbered, valuable, clerics, scrolls |
| event\_say · 4>7 | e.message:findi("scroll strongbox") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L8) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 10 | e.message:findi("tyokan") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L11) Tyokan, Mekase, merchant, arrives, morning, usually, temple |
| event\_say · 12>13 | e.message:findi("recharge.\* shining star") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L14) Shining, Star, Life, 20, interested, recharging, require, gold · trade, question |
| event\_say · 12>15 | e.message:findi("recharge.\* shining star") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L16) Temple, Life, entrusted, delicate, members, friend, matter |
| event\_say · 12>17 | e.message:findi("recharge.\* shining star") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L18) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 20>21 | e.message:findi("prayer bead") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L22) Priests, Life, 100, necklaces, donation, recharge, standing, blessed · trade |
| event\_say · 20>23 | e.message:findi("prayer bead") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L24) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_trade · - | — | [L32 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L32) High, Priestess, Jahnda, 100, instructed, donation, beads, coins, gold · trade |
| event\_trade · 34 | Shining Star of Light #6356 + gold 20 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L35) Prime, Healer, healthy, guide, power, keep, life • QuestReward Shining Star of Light #6356 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 37 | player:GetFactionValue(NPC) \>= 0 and Prayer Beads #13296 + gold 100 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Whysia_Flock.lua#L38) Use, charged, health, beads • QuestReward Prayer Beads #13296 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03717

**Zannsin Resdinet** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua)

NPC candidates 2085

**Inputs** · hail / zan / renux / hanns / prak / knargon / kane / crow / rujahn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 10 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L3) Hanns, Prak, Carson's, gotten, guards, word · question • signal Hanns\_Krieghor · 2074, 1 |
| event\_signal · 9 | e.signal == 1 and NPC.X == 163 and NPC.Y == 144 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L10) \[Renux / Hanns\] · Yeah, Knarg, Renux, She's, Hanns, whatever, wouldn't, tight, mess |
| event\_signal · 11 | e.signal == 2 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L12) \[Rujahn\] · Rujahn, Tahslek, bandits, leader, every, heard, month · question |
| event\_signal · 13 | e.signal == 3 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L14) \[Rujahn\] · Highpass, Rujahn, eliminate, best, i'll, send |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L20) \[Zan\] · Zannsin, Zan, call |
| event\_say · 21 | e.message:findi("zan") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L22) That's, bugging, call, quit, work |
| event\_say · 23 | e.message:findi("renux") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L24) \[Hanns\] · Hanns, Renux, probably, command, person, second, trusts |
| event\_say · 25 | e.message:findi("hanns") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L26) Hanns, Years, Ghil's, Circle, Unseen, Hands, Qeynos, Erudin, Highpass, Freeport, connections, opposition, currently, quickly |
| event\_say · 27 | e.message:findi("prak") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L28) Prak, Highpass, Carson, casino, helps, small, keep, owns |
| event\_say · 29 | e.message:findi("knargon") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L30) together, looking, proving, trouble, better |
| event\_say · 31 | e.message:findi("kane") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L32) \[Crow\] · Crow, Kane, everything, nosey |
| event\_say · 33 | e.message:findi("crow") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L34) \[Hanns\] · Crow, Hanns, upstairs, whatever, friends, really, close · question |
| event\_say · 35>36 | e.message:findi("rujahn") → player:GetFaction(NPC) \< 4 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L37) Hmm, Maybe, Prak, Golden, Rooster, Highpass, organization, opportunity, valuable, perfect, letter · request, question · variable • SummonCursorItem Letter for Prak #18795 |
| event\_say · 35>39 | e.message:findi("rujahn") → otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L40) Circle, contributions, recognized, little, deeds, prove |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= 100 and Message to Zannsin #18028 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Zannsin_Resdinet.lua#L49) Circle, Unseen, Hands, performance, members, pleased, trusted, reward · request, gratitude · variable • Faction Circle of Unseen Hands #223 125 • Faction Merchants of Qeynos #291 -18 • Faction Corrupt Qeynos Guards #230 18 • Faction Guards of Qeynos #262 -18 • Faction Kane Bayle #273 12 • QuestReward Black Leather Cloak #1048 · XP 10000 · coin 0c 6s 3g 2p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03718

**Ziska Ironforge** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ziska_Ironforge.lua)

NPC candidates 2069

**Inputs** · hail / Tayla

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ziska_Ironforge.lua#L3) Norrath, jewelers, welcome, finest, home · greeting |
| event\_say · 4 | e.message:findi("Tayla") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qeynos2/Ziska_Ironforge.lua#L5) nothing |

