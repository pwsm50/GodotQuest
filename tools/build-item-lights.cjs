// Which items shine, and with what kind of light. Everything about the kinds is in Scripts/Game/Items/ItemLight.cs.
//
//   node tools/build-item-lights.cjs <TAKP database dump .sql>
//
// Writes Scripts/Game/Content/ItemLights.json: the EverQuest numbers of the items, by the number of their light.
const fs = require('node:fs'), path = require('node:path');
const { items } = require('./takp-dump.cjs')(process.argv[2], ['items']), kinds = {};
// Above 15 there is only a tool of the game masters and a leftover.
for (const i of items) if (i.light > 0 && i.light < 16) (kinds[i.light] ??= []).push(i.id);
fs.writeFileSync(path.join(__dirname, '../Scripts/Game/Content/ItemLights.json'), '{\n' + Object.entries(kinds).map(([k, ids]) => `"${k}":${JSON.stringify(ids.sort((a, b) => a - b))}`).join(',\n') + '\n}\n');
console.log(Object.entries(kinds).map(([k, ids]) => `${k}: ${ids.length}`).join(', '));
