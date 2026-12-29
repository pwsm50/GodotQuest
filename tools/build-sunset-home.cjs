// Fills Sunset Home, the zone of EverQuest's game masters, with its people and what they hand out.
//
//   node tools/build-sunset-home.cjs <TAKP database dump .sql>
//
// Writes Populations/cshome.json and StaffShops.json. The goods stay out of Merchants.json, because everything in there counts
// as something that any player may have bought. docs/reference/sunset-home.md.
const fs = require('node:fs'), path = require('node:path');
const readTables = require('./takp-dump.cjs'), creatures = require('./creature-rows.cjs');
const Mesh = require('../docs/research/zone-populations/tools/mesh.cjs'), ASSETS = require('./eq-assets.cjs');
const ZONE = 'cshome', CONTENT = path.join(__dirname, '../Scripts/Game/Content');
const db = readTables(process.argv[2], ['npc_types', 'npc_faction', 'spawn2', 'spawnentry', 'merchantlist', 'items']);
const npcs = new Map(db.npc_types.map(n => [n.id, n])), items = new Map(db.items.map(i => [i.id, i])), creature = creatures(db);
const mesh = Mesh.load(ASSETS, ZONE);
if (!mesh) throw Error(`${ZONE} has no collision mesh in ${ASSETS}`);

// The height of each people in feet, for those whose size is left to their race.
const SIZE = { 1: 6, 2: 7, 3: 6, 4: 5, 5: 6, 6: 5, 7: 5.5, 8: 4, 9: 8, 10: 9, 11: 3.5, 12: 3, 60: 6, 75: 6 };
// The database puts two people on one spot and lets chance decide who is there. Nobody dies here, so one of them would never
// be seen. Starzin stands beside it, in the same row and just as far from the next one.
const ASIDE = { 26025: { id: 26025, x: 2 } };
const num = v => Math.round(v * 100) / 100;
const types = {}, groups = {}, points = [], shops = {}, stock = {};
const places = db.spawn2.filter(s => s.zone === ZONE && s.enabled).flatMap(p => {
    // Race 127 is the marker that says where to go. It has no body and no script.
    const all = db.spawnentry.filter(e => e.spawngroupID === p.spawngroupID && npcs.get(e.npcID).race !== 127);
    return [{ p, entries: all.filter(e => !ASIDE[e.npcID]) }, ...all.filter(e => ASIDE[e.npcID]).map(e => ({ p: { ...p, ...ASIDE[e.npcID], spawngroupID: ASIDE[e.npcID].id }, entries: [e] }))];
});
for (const { p, entries } of places) {
    if (!entries.length) continue;
    for (const { npcID: id } of entries) {
        const n = npcs.get(id), goods = n.merchant_id ? db.merchantlist.filter(m => m.merchantid === n.merchant_id && items.has(m.item)).sort((a, b) => a.slot - b.slot) : [];
        // Fifteen have a merchant's class but no list of goods, and nobody here is there to be fought.
        types[id] = { ...creature(id, false, 0), sz: n.size > 0 ? num(n.size) : SIZE[n.race], k: goods.length ? 'Merchant' : 'Npc' };
        if (!goods.length) continue;
        shops[id] = n.merchant_id;
        stock[n.merchant_id] = goods.map(m => m.item);
    }
    groups[p.spawngroupID] = { e: entries.map(e => [e.npcID, e.chance]) };
    const floor = Mesh.support(mesh.heights(-p.y / 10, p.x / 10), p.z);
    if (floor == null) console.log(`no floor under ${types[entries[0].npcID].n} at ${p.x}, ${p.y}, ${p.z}`);
    points.push({ id: p.id, g: String(p.spawngroupID), at: [num(p.x), num(p.y), num(p.z), num(p.heading * 2)], s: p.respawntime, ...(floor == null ? {} : { floor }) });
}
if (creature.missing.size) console.log('No model for races', [...creature.missing]);

const lines = o => '{\n' + Object.entries(o).map(([k, v]) => JSON.stringify(k) + ':' + JSON.stringify(v)).join(',\n') + '\n}';
fs.writeFileSync(path.join(CONTENT, 'Populations', ZONE + '.json'),
    `{"zone":"${ZONE}","source":"TAKP ${path.basename(process.argv[2], '.sql')}, reconstruction, not launch data",\n"types":${lines(types)},\n"groups":${lines(groups)},\n"grids":{},\n"points":[\n${points.map(p => JSON.stringify(p)).join(',\n')}\n]}\n`);
fs.writeFileSync(path.join(CONTENT, 'StaffShops.json'), `{"source":${JSON.stringify(path.basename(process.argv[2]))},\n"npcs":${lines(shops)},\n"stock":${lines(stock)}}\n`);
console.log({ people: Object.keys(types).length, points: points.length, merchants: Object.keys(shops).length, goods: new Set(Object.values(stock).flat()).size });
