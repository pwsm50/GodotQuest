# Languages

Everyone speaks Common. Each race speaks its own language as well, and some know a little of another. Rogues speak Thieves' Cant.

Sources: the game server source EQMacEmu (commit c905527) for starting languages, learning and garbled words.

## Speaking

- `/language` tells what you speak and know. `/language elvish` changes it. The choice is saved.
- The language counts in say, shout, auction, tell, group, guild and raid. Out of character talk and gestures are always in Common.
- Others read "in Elvish", or "in an unknown tongue" if they never learned any of it. The less one of the two knows, the more letters are wrong. With a skill of 100 on both sides every word is right.

## Learning

- **By hearing:** each line in the group in a language that you do not master can raise it by one point, if the speaker knows at least as much. The chance is 3% to 10%, more when the speaker is far better.
- **From a guild master:** one practice point for each point of skill, at the price of [other lessons](skill-training.md#guild-masters). They teach every language.
- Test players speak only Common, so in a private world only guild masters teach languages.

## Creatures

Creatures answer in any language, except those whose script asks for one. The prisoners in the Plane of Justice answer only those who speak their language with a skill of 100.

## On a server

The server passes the words on as they were said, with the language and the speaker's skill (`Tongue`). Each listener's own game garbles them, because it knows what its character understands. A changed game could therefore read everything. Quest scripts on the server get the player's languages with every word that is said to a creature (`QuestVisitor`).

## Not in the game

- What a creature answers in its own language is not garbled for bystanders.
- Drinking does not slur speech.

## Tests

`CAMP_CHECK_TRAINING_ONLY=1` has the rules, `CAMP_CHECK_QUESTS_ONLY=1` a creature that wants Elder Dragon, `CAMP_CHECK_ONLINE_ONLY=1` talk between two players.
