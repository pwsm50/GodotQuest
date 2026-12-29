# Spell book search

Code: `Scripts/Game/Combat/AbilitySearch.cs`. The spell book (`SpellBookUI`) is the only user.

- `Rules` lists the words players use for an effect ("mez", "mes", "sleep") beside EverQuest's effect numbers. The search looks at the spell itself, not at its description.
- Names count as before. A word of up to four letters that means an effect only finds names with that whole word, or "mes" would find every flame.
- Longest phrase first: "fire resist" means the resistance, "fire" alone also fire damage. All words have to fit: "group haste", "ae stun".
- The last word may be unfinished from three letters on ("snar").
- When a text is no effect and in no name, the words of the descriptions count ("weapon").
- Do not use the flags of `AbilityDef` for charm, mez and fear. They are made for the highest creature and are missing where the spell has a level limit.
- It all happens in the player's own game, so it is the same in a private world and on a server.

A new kind of spell effect needs a word in `Rules`. `CAMP_CHECK_ITEMFX_ONLY=texts` with `--self-test` fails otherwise, and also checks what the common words find. `CAMP_CHECK_INVENTORY_ONLY=hover` and `CAMP_CHECK_ONLINE_ONLY=hover` type into the real window.
