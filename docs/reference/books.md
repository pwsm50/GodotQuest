# Books and notes

Right-click a book, a note or a letter and press Read, or click it on a hotbar. The arrows and the mouse wheel turn the pages, and Escape closes it. Reading does not use the item up. The window moves and resizes like the others.

- The texts are in `Scripts/Game/Content/Books.json`, 693 of them for 788 items. `ItemDef.Text` holds the name of an item's text, `Books.In` finds it, and `Scripts/UI/BookWindow.cs` shows it. The line breaks are those of the source.
- `node tools/import-books.cjs <takp.sql>` writes the file from the table `books` of the TAKP dump. Run it after `import-loot.cjs` and `import-items.cjs`, which say which text belongs to which item.
- 87 items name a text that the dump does not have, such as some pieces of Old Parchment. The game then says that the writing cannot be made out.
- Only the reader sees the text, so nothing about it goes over a server.
- Everybody can read everything. Languages do not matter, because the source does not say in which one a text is.
- `CAMP_CHECK_INVENTORY_ONLY=1` with `--self-test` opens a long book, a note and one without a text.
