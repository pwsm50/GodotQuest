# Echo Caverns · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Haven Defender](#q00908) · [a scound](#q00909) · [a wormspore](#q00910) · [Agent of Druzzil](#q00839) · [Amscray the Historian](#q00840) · [an archer](#q00911) · [an assassin protector](#q00912) · [an outcast mutant](#q00913) · [Blademaster Kelsitch](#q00841) · [Bowmaster Staniel](#q00842) · [Court Jester](#q00843) · [Court Sage](#q00844) · [Crates the Philosopher](#q00845) · [Crazy Pete](#q00846) · [Crew Chief Doyle](#q00847) · [Crew Chief Grinn](#q00848) · [Crew Chief Tarin](#q00849) · [Crewman Pete](#q00850) · [Defender Antorin](#q00851) · [Defender Birk](#q00852) · [Defender Oram](#q00853) · [Defender Pauls](#q00854) · [Defender Siltan](#q00855) · [Defender Siman](#q00856) · [Defender Stavros](#q00857) · [Defender Urik](#q00858) · [Drible Telakeri](#q00859) · [Duke Norfin](#q00860) · [Engineer Palin](#q00861) · [Falos Ginranes](#q00862) · [General Jared Blaystich](#q00863) · [Guard Alfast](#q00864) · [Guard Cyren](#q00865) · [Guard Mirick](#q00866) · [Guard Tork](#q00867) · [Harold the Herald](#q00868) · [Horoal Deathdealer](#q00869) · [Jake the Shoveler](#q00870) · [Kacheoa Dariwlan](#q00871) · [King Grery of Above](#q00872) · [Lieutenant Arathur](#q00873) · [Lineol Teropalig](#q00874) · [Marshall Galeron](#q00875) · [Master Assassin Prasor](#q00876) · [Master Celerik](#q00877) · [Master Nochtar](#q00878) · [Master Wirgus](#q00879) · [Master Yurian](#q00880) · [Miner Buritch](#q00881) · [Miner Corin](#q00882) · [Miner Dirkins](#q00883) · [Miner Neville](#q00884) · [Miner Perrin](#q00885) · [Miner Skorn](#q00886) · [Miner Tager](#q00887) · [Miner Zelitz](#q00888) · [Murph Cobblestone](#q00838) · [Nightmaster Kelador](#q00889) · [Olowakn Telrok](#q00890) · [Pelinor the Arms Merchant](#q00891) · [Priestess Tarafol](#q00892) · [Pugidlar Vermot](#q00893) · [Rasl Lerosac](#q00894) · [Ronald the Shoveler](#q00895) · [Royal Guardian of Above](#q00896) · [Royal Guardian of Below](#q00897) · [Saerlsam Monrols](#q00898) · [Scound Dralin](#q00899) · [Scound Trevor](#q00900) · [script init](#q00915) · [Solsain Paslinor](#q00901) · [thoughthorror](#q00914) · [Trace the Tinker](#q00902) · [Trademaster Korvesh](#q00903) · [Trainee Barkis](#q00904) · [Trainee Durvich](#q00905) · [Trainee Kelwyn](#q00906) · [Trainee Robert](#q00907)

## Q00908

**a Haven Defender** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/a_Haven_Defender.lua)

NPC candidates 153035

**Inputs** · hail

Source text matches [T00764](../../zones/echo/t-echo.md#t00764). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00909

**a scound** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/a_scound.lua)

NPC candidates 153076

**Inputs** · hail

Source text matches [T00765](../../zones/echo/t-echo.md#t00765). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00910

**a wormspore** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/a_wormspore.lua)

NPC candidates 153191

Source text matches [T00766](../../zones/echo/t-echo.md#t00766). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00839

**Agent of Druzzil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Agent_of_Druzzil.lua)

NPC candidates 1200021

**Inputs** · Hail / free ride

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Agent_of_Druzzil.lua#L5) \[free rides\] · Fungus, Grove, Burrower, Overfiend, Deep, Sorry, distribution, preventing, encounter, specific, temporal · greeting · variable |
| event\_say · 6 | e.message:findi("free ride") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Agent_of_Druzzil.lua#L7) You're, pathetic, rather, kill · hunt |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00840

**Amscray the Historian** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Amscray_the_Historian.lua)

NPC candidates 153046

**Inputs** · hail / learn / kingdom of above / kingdom of below / humble beginnings / worked it all out / promised land / gate to luclin

Source text matches [T00696](../../zones/echo/t-echo.md#t00696). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00911

**an archer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/an_archer.lua)

NPC candidates 153047

**Inputs** · hail

Source text matches [T00767](../../zones/echo/t-echo.md#t00767). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00912

**an assassin protector** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/an_assassin_protector.lua)

NPC candidates 153094

**Inputs** · hail

Source text matches [T00768](../../zones/echo/t-echo.md#t00768). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00913

**an outcast mutant** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/an_outcast_mutant.lua)

NPC candidates 153032

**Inputs** · hail

Source text matches [T00769](../../zones/echo/t-echo.md#t00769). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00841

**Blademaster Kelsitch** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Blademaster_Kelsitch.lua)

NPC candidates 153103

**Inputs** · hail

Source text matches [T00697](../../zones/echo/t-echo.md#t00697). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00842

**Bowmaster Staniel** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Bowmaster_Staniel.lua)

NPC candidates 153107

**Inputs** · hail

Source text matches [T00698](../../zones/echo/t-echo.md#t00698). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00843

**Court Jester** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Court_Jester.lua)

NPC candidates 153031

**Inputs** · hail

Source text matches [T00699](../../zones/echo/t-echo.md#t00699). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00844

**Court Sage** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Court_Sage.lua)

NPC candidates 153055

**Inputs** · hail

Source text matches [T00700](../../zones/echo/t-echo.md#t00700). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00845

**Crates the Philosopher** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Crates_the_Philosopher.lua)

NPC candidates 153073

**Inputs** · hail / kingdom

Source text matches [T00701](../../zones/echo/t-echo.md#t00701). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00846

**Crazy Pete** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Crazy_Pete.lua)

NPC candidates 153043

**Inputs** · hail

Source text matches [T00702](../../zones/echo/t-echo.md#t00702). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00847

**Crew Chief Doyle** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Crew_Chief_Doyle.lua)

NPC candidates 153061

**Inputs** · hail / happen

Source text matches [T00703](../../zones/echo/t-echo.md#t00703). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00848

**Crew Chief Grinn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Crew_Chief_Grinn.lua)

NPC candidates 153070

**Inputs** · hail

Source text matches [T00704](../../zones/echo/t-echo.md#t00704). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00849

**Crew Chief Tarin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Crew_Chief_Tarin.lua)

NPC candidates 153071

**Inputs** · hail

Source text matches [T00705](../../zones/echo/t-echo.md#t00705). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00850

**Crewman Pete** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Crewman_Pete.lua)

NPC candidates 153134

**Inputs** · hail

Source text matches [T00706](../../zones/echo/t-echo.md#t00706). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00851

**Defender Antorin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Defender_Antorin.lua)

NPC candidates 153112

**Inputs** · hail

Source text matches [T00707](../../zones/echo/t-echo.md#t00707). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00852

**Defender Birk** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Defender_Birk.lua)

NPC candidates 153060

**Inputs** · hail

Source text matches [T00708](../../zones/echo/t-echo.md#t00708). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00853

**Defender Oram** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Defender_Oram.lua)

NPC candidates 153077

**Inputs** · hail

Source text matches [T00709](../../zones/echo/t-echo.md#t00709). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00854

**Defender Pauls** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Defender_Pauls.lua)

NPC candidates 153111

**Inputs** · hail

Source text matches [T00710](../../zones/echo/t-echo.md#t00710). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00855

**Defender Siltan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Defender_Siltan.lua)

NPC candidates 153110

**Inputs** · hail

Source text matches [T00711](../../zones/echo/t-echo.md#t00711). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00856

**Defender Siman** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Defender_Siman.lua)

NPC candidates 153058

**Inputs** · hail

Source text matches [T00712](../../zones/echo/t-echo.md#t00712). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00857

**Defender Stavros** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Defender_Stavros.lua)

NPC candidates 153054

**Inputs** · hail

Source text matches [T00713](../../zones/echo/t-echo.md#t00713). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00858

**Defender Urik** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Defender_Urik.lua)

NPC candidates 153053

**Inputs** · hail

Source text matches [T00714](../../zones/echo/t-echo.md#t00714). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00859

**Drible Telakeri** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Drible_Telakeri.lua)

NPC candidates 153080

**Inputs** · hail

Source text matches [T00715](../../zones/echo/t-echo.md#t00715). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00860

**Duke Norfin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Duke_Norfin.lua)

NPC candidates 153101

**Inputs** · hail / situation / work / destination

Source text matches [T00716](../../zones/echo/t-echo.md#t00716). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00861

**Engineer Palin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Engineer_Palin.lua)

NPC candidates 153050

**Inputs** · hail

Source text matches [T00717](../../zones/echo/t-echo.md#t00717). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00862

**Falos Ginranes** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Falos_Ginranes.lua)

NPC candidates 153087

**Inputs** · hail

Source text matches [T00718](../../zones/echo/t-echo.md#t00718). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00863

**General Jared Blaystich** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/General_Jared_Blaystich.lua)

NPC candidates 153095

**Inputs** · hail

Source text matches [T00719](../../zones/echo/t-echo.md#t00719). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00864

**Guard Alfast** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Guard_Alfast.lua)

NPC candidates 153027

**Inputs** · hail

Source text matches [T00720](../../zones/echo/t-echo.md#t00720). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00865

**Guard Cyren** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Guard_Cyren.lua)

NPC candidates 153023

**Inputs** · hail

Source text matches [T00721](../../zones/echo/t-echo.md#t00721). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00866

**Guard Mirick** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Guard_Mirick.lua)

NPC candidates 153028

**Inputs** · hail

Source text matches [T00722](../../zones/echo/t-echo.md#t00722). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00867

**Guard Tork** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Guard_Tork.lua)

NPC candidates 153024

**Inputs** · hail

Source text matches [T00723](../../zones/echo/t-echo.md#t00723). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00868

**Harold the Herald** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Harold_the_Herald.lua)

NPC candidates 153034

**Inputs** · hail

Source text matches [T00724](../../zones/echo/t-echo.md#t00724). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00869

**Horoal Deathdealer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Horoal_Deathdealer.lua)

NPC candidates 153088

**Inputs** · hail

Source text matches [T00725](../../zones/echo/t-echo.md#t00725). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00870

**Jake the Shoveler** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Jake_the_Shoveler.lua)

NPC candidates 153062

**Inputs** · hail

Source text matches [T00726](../../zones/echo/t-echo.md#t00726). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00871

**Kacheoa Dariwlan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Kacheoa_Dariwlan.lua)

NPC candidates 153081

**Inputs** · hail

Source text matches [T00727](../../zones/echo/t-echo.md#t00727). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00872

**King Grery of Above** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/King_Grery_of_Above.lua)

NPC candidates 153021

**Inputs** · hail

Source text matches [T00728](../../zones/echo/t-echo.md#t00728). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00873

**Lieutenant Arathur** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Lieutenant_Arathur.lua)

NPC candidates 153120

**Inputs** · hail

Source text matches [T00729](../../zones/echo/t-echo.md#t00729). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00874

**Lineol Teropalig** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Lineol_Teropalig.lua)

NPC candidates 153079

**Inputs** · hail

Source text matches [T00730](../../zones/echo/t-echo.md#t00730). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00875

**Marshall Galeron** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Marshall_Galeron.lua)

NPC candidates 153102

**Inputs** · hail

Source text matches [T00731](../../zones/echo/t-echo.md#t00731). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00876

**Master Assassin Prasor** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Master_Assassin_Prasor.lua)

NPC candidates 153100

**Inputs** · hail

Source text matches [T00732](../../zones/echo/t-echo.md#t00732). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00877

**Master Celerik** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Master_Celerik.lua)

NPC candidates 153098

**Inputs** · hail

Source text matches [T00733](../../zones/echo/t-echo.md#t00733). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00878

**Master Nochtar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Master_Nochtar.lua)

NPC candidates 153099

**Inputs** · hail

Source text matches [T00734](../../zones/echo/t-echo.md#t00734). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00879

**Master Wirgus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Master_Wirgus.lua)

NPC candidates 153096

**Inputs** · hail

Source text matches [T00735](../../zones/echo/t-echo.md#t00735). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00880

**Master Yurian** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Master_Yurian.lua)

NPC candidates 153097

**Inputs** · hail

Source text matches [T00736](../../zones/echo/t-echo.md#t00736). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00881

**Miner Buritch** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Miner_Buritch.lua)

NPC candidates 153067

**Inputs** · hail

Source text matches [T00737](../../zones/echo/t-echo.md#t00737). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00882

**Miner Corin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Miner_Corin.lua)

NPC candidates 153064

**Inputs** · hail

Source text matches [T00738](../../zones/echo/t-echo.md#t00738). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00883

**Miner Dirkins** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Miner_Dirkins.lua)

NPC candidates 153059

**Inputs** · hail

Source text matches [T00739](../../zones/echo/t-echo.md#t00739). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00884

**Miner Neville** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Miner_Neville.lua)

NPC candidates 153069

**Inputs** · hail

Source text matches [T00740](../../zones/echo/t-echo.md#t00740). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00885

**Miner Perrin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Miner_Perrin.lua)

NPC candidates 153063

**Inputs** · hail

Source text matches [T00741](../../zones/echo/t-echo.md#t00741). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00886

**Miner Skorn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Miner_Skorn.lua)

NPC candidates 153065

**Inputs** · hail

Source text matches [T00742](../../zones/echo/t-echo.md#t00742). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00887

**Miner Tager** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Miner_Tager.lua)

NPC candidates 153068

**Inputs** · hail

Source text matches [T00743](../../zones/echo/t-echo.md#t00743). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00888

**Miner Zelitz** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Miner_Zelitz.lua)

NPC candidates 153066

**Inputs** · hail

Source text matches [T00744](../../zones/echo/t-echo.md#t00744). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00838

**Murph Cobblestone** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/%23Murph_Cobblestone.lua)

NPC candidates 153130

**Inputs** · hail

Source text matches [T00695](../../zones/echo/t-echo.md#t00695). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00889

**Nightmaster Kelador** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Nightmaster_Kelador.lua)

NPC candidates 153091

**Inputs** · hail

Source text matches [T00745](../../zones/echo/t-echo.md#t00745). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00890

**Olowakn Telrok** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Olowakn_Telrok.lua)

NPC candidates 153085

**Inputs** · hail

Source text matches [T00746](../../zones/echo/t-echo.md#t00746). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00891

**Pelinor the Arms Merchant** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Pelinor_the_Arms_Merchant.lua)

NPC candidates 153106

**Inputs** · hail

Source text matches [T00747](../../zones/echo/t-echo.md#t00747). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00892

**Priestess Tarafol** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Priestess_Tarafol.lua)

NPC candidates 153039

**Inputs** · hail / cure / help / collect

Source text matches [T00748](../../zones/echo/t-echo.md#t00748). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00893

**Pugidlar Vermot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Pugidlar_Vermot.lua)

NPC candidates 153084

**Inputs** · hail

Source text matches [T00749](../../zones/echo/t-echo.md#t00749). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00894

**Rasl Lerosac** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Rasl_Lerosac.lua)

NPC candidates 153082

**Inputs** · hail

Source text matches [T00750](../../zones/echo/t-echo.md#t00750). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00895

**Ronald the Shoveler** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Ronald_the_Shoveler.lua)

NPC candidates 153048

**Inputs** · hail

Source text matches [T00751](../../zones/echo/t-echo.md#t00751). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00896

**Royal Guardian of Above** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Royal_Guardian_of_Above.lua)

NPC candidates 153051

**Inputs** · hail

Source text matches [T00752](../../zones/echo/t-echo.md#t00752). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00897

**Royal Guardian of Below** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Royal_Guardian_of_Below.lua)

NPC candidates 153056

**Inputs** · hail

Source text matches [T00753](../../zones/echo/t-echo.md#t00753). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00898

**Saerlsam Monrols** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Saerlsam_Monrols.lua)

NPC candidates 153086

**Inputs** · hail

Source text matches [T00754](../../zones/echo/t-echo.md#t00754). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00899

**Scound Dralin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Scound_Dralin.lua)

NPC candidates 153074

**Inputs** · hail

Source text matches [T00755](../../zones/echo/t-echo.md#t00755). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00900

**Scound Trevor** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Scound_Trevor.lua)

NPC candidates 153075

**Inputs** · hail

Source text matches [T00756](../../zones/echo/t-echo.md#t00756). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00915

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/script_init.lua)

Source text matches [T00771](../../zones/echo/t-echo.md#t00771). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00901

**Solsain Paslinor** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Solsain_Paslinor.lua)

NPC candidates 153083

**Inputs** · hail

Source text matches [T00757](../../zones/echo/t-echo.md#t00757). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00914

**thoughthorror** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/encounters/thoughthorror.lua)

NPC candidates 153181, 153004, 153002

Source text matches [T00770](../../zones/echo/t-echo.md#t00770). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00902

**Trace the Tinker** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Trace_the_Tinker.lua)

NPC candidates 153114

**Inputs** · hail / tinkered goods / corking device

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Trace_the_Tinker.lua#L3) tinkering, interest, supplies, amazing, things · question · variable |
| event\_say · 2>6 | e.message:findi("hail") → is\_self\_found | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Trace_the_Tinker.lua#L7) \[tinkered goods\] · available, pre-made, tinkered, goods, coin · trade |
| event\_say · 9>11 | e.message:findi("tinkered goods") → is\_self\_found | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Trace_the_Tinker.lua#L12) \[corking device\] · Handy, contraption, brewers, corking, device, little |
| event\_say · 14>16 | e.message:findi("corking device") → is\_self\_found | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Trace_the_Tinker.lua#L17) Blue, Diamond, 100, platinum, together, i'll · request, trade |
| event\_trade · 26>27 | is\_self\_found → Blue Diamond #22503 + platinum 100 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Trace_the_Tinker.lua#L28) whatever, brewing, corking, device, ready • QuestReward Corking Device #9777 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00903

**Trademaster Korvesh** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Trademaster_Korvesh.lua)

NPC candidates 153093

**Inputs** · hail

Source text matches [T00759](../../zones/echo/t-echo.md#t00759). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00904

**Trainee Barkis** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Trainee_Barkis.lua)

NPC candidates 153104

**Inputs** · hail

Source text matches [T00760](../../zones/echo/t-echo.md#t00760). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00905

**Trainee Durvich** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Trainee_Durvich.lua)

NPC candidates 153105

**Inputs** · hail

Source text matches [T00761](../../zones/echo/t-echo.md#t00761). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00906

**Trainee Kelwyn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Trainee_Kelwyn.lua)

NPC candidates 153109

**Inputs** · hail

Source text matches [T00762](../../zones/echo/t-echo.md#t00762). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00907

**Trainee Robert** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/echo/Trainee_Robert.lua)

NPC candidates 153108

**Inputs** · hail

Source text matches [T00763](../../zones/echo/t-echo.md#t00763). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

