# Falls, breath, weight, food and drink

Code: `Scripts/Game/GameplaySession.Survival.cs` (ties it together), `Combat/CombatEngine.Survival.cs` (damage, meals, alcohol), `Characters/Load.cs` (weight), `Characters/Appetite.cs` (hunger), `PlayerController.WatchFall`. Test: `CAMP_CHECK_SURVIVAL_ONLY=1` with `--self-test`, or a list of zones such as `gfaydark,qeynos` to try their bankers, water and a fall in the real files.

All of it belongs to the character, so each player's own game works it out, online too. The server knows nothing of it and the protocol is unchanged. Numbers marked 🔸 are estimates, because no source gives one.

## Falling

- Damage starts at a drop of 5 m, measured from the highest point: `0.8 × (drop − 5)^1.5` 🔸. That is 9 at 10 m, 72 at 25 m (Kelethin) and 240 at 50 m.
- Safe Fall takes off up to 95% 🔸 and also grows with drops that are too short to hurt. A load over the limit adds as much as it is over 🔸.
- No damage in water, while levitating or invulnerable, in debug mode, in the Bazaar (EverQuest's rule since 8 January 2002), or after being put into the air by a teleport or an arrival. Being thrown by a creature does count.

## Breath

- The bar at the top of the screen appears when the head is well under. It lasts 30 s + 0.6 s for each point of stamina 🔸 and fills at once at the surface.
- After that 4 + 5% of full health is lost every 2 s 🔸. Enduring Breath and the like prevent it.
- The Swimming skill grows while swimming, and raises the speed in the water from 70% to 85% of running 🔸. The Iksar start with 100 🔸.

## Weight

- The limit is the strength in pounds. Ten coins weigh a pound, of any metal. Coins are kept as one sum here, so they are counted in as few pieces as possible.
- Item weights and weight-reducing bags come from the item data (`weight` in tenths of a pound, `lighter` in percent). Bags with 100% make their contents weightless.
- Over the limit, speed and agility drop by the percentage over it 🔸, speed to 20% at worst. EverQuest stops a character altogether. Here nobody can drop things on the ground, so it does not.
- Monks gain `level + 5` armor class. It fades over the 15 pounds above 14 (levels 1 to 14), 15 (to 29), 16 (to 44), 17 (to 50), 18 (to 54), 20 (to 59) and 24 (from 60), and turns into a loss under a heavy load. From EQEmu.
- Things in the bank, in a trade and on a corpse weigh nothing. Test players are never weighed.

## Food and drink

- A character eats and drinks by themselves, the first food and drink in the bags. A right-click does it at once, but not above two hours in store 🔸.
- A meal lasts its number in the item data (`meal`) times 144 seconds. Barbarians, halflings, ogres and trolls need twice as much and are asked twice as often, otherwise every 90 s.
- After three hours without food or drink (half that for the four races) mana and endurance no longer return, and endurance is gone after ten more minutes. Nothing worse happens.
- The bonuses of the next food and drink count as long as they are in the bags (patch of 8 May 2002).
- New characters get 20 bread cakes and 20 skins of milk (patch of 19 March 2002). Characters from before this start with an hour in store. The time only runs while playing.

## Alcohol

- Every drink is the same: 8 less intelligence and wisdom, 2 more strength and stamina 🔸, for 4 minutes without skill to 9 seconds at 255. From four drinks on the character sways while walking. EverQuest's tunnel vision is left out.

## Sources

[Food and drink](https://wiki.project1999.com/Food_and_drink), [Statistics](https://wiki.project1999.com/Statistics), [Game Mechanics](https://wiki.project1999.com/Game_Mechanics), [Alcohol Tolerance](https://eqlwiki.com/Skill_Alcohol_Tolerance), [patches of 2002](https://everquest.allakhazam.com/history/patches-2002-1.html).
