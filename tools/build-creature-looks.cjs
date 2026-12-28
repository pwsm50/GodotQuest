// Writes Scripts/Game/Content/CreatureLooks.json: which model each EverQuest race has, for scripts that change one,
// and the spawn places where somebody sits, crouches or lies.
//
//   node tools/build-creature-looks.cjs <TAKP database dump .sql>
const fs = require('node:fs'), path = require('node:path');
const MODELS = require('./eq-race-models.cjs');
const db = require('./takp-dump.cjs')(process.argv[2], ['spawn2', 'npc_types']);
const poses = {};
for (const p of db.spawn2) if (p.animation > 0 && p.animation <= 4) ((poses[p.zone] ??= {})[p.animation] ??= []).push(p.id);
// Several races can share a model. The one that most creatures with it have stands for it.
const used = {}, kin = {};
for (const n of db.npc_types) used[n.race] = (used[n.race] ?? 0) + 1;
for (const [race, three] of Object.entries(MODELS)) for (const model of new Set(three)) if ((used[race] ?? 0) > (used[kin[model]] ?? -1)) kin[model] = +race;
const lines = o => '{\n' + Object.entries(o).map(([k, v]) => JSON.stringify(k) + ':' + JSON.stringify(v)).join(',\n') + '\n}';
const sorted = Object.fromEntries(Object.entries(poses).sort(([a], [b]) => a < b ? -1 : 1));
fs.writeFileSync(path.join(__dirname, '../Scripts/Game/Content/CreatureLooks.json'), `{"races":${lines(MODELS)},\n"kin":${lines(kin)},\n"poses":${lines(sorted)}}\n`);
console.log(`${Object.keys(MODELS).length} races, ${db.spawn2.filter(p => p.animation > 0).length} places where nobody stands, in ${Object.keys(poses).length} zones`);
