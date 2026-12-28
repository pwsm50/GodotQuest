// What creatures hold and wear beyond their body texture: weapons and shields in their hands, colored armor and robes, and
// different kinds of armor on different parts. Also which model an item shows when it lies on the ground.
//
//   node tools/build-creature-gear.cjs <TAKP database dump .sql>
//
// Writes Scripts/Game/Content/CreatureGear.json. docs/reference/equipment-looks.md explains it.
const fs = require('node:fs'), path = require('node:path');
const readTables = require('./takp-dump.cjs');
const CONTENT = path.join(__dirname, '../Scripts/Game/Content'), read = f => JSON.parse(fs.readFileSync(f, 'utf8'));
const db = readTables(process.argv[2], ['npc_types', 'npc_types_tint', 'items', 'ground_spawns']);

// ---- which creatures the game has
const used = new Set(Object.keys(read(path.join(CONTENT, 'Loot.tables.json')).npcs).map(Number));
const folders = [path.join(CONTENT, 'Populations'), path.join(__dirname, '../Scripts/Game/Quests/Data')];
for (const folder of folders)
    for (const file of fs.readdirSync(folder)) {
        const data = read(path.join(folder, file));
        for (const id of Object.keys(data.types ?? {})) used.add(Number(id));
    }
// ---- what they have
const PLAYABLE = new Set([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 128, 130]);
// The extractor could not write these. The nearest that it did write stands in.
const MISSING = new Set(['it11011', 'it11068', 'it10754', 'it10686', 'it10695', 'it10766', 'it10757']), STAND_IN = { it230: 'it200' };
const tints = new Map(db.npc_types_tint.map(t => [t.id, t]));
const model = n => { const code = n > 0 ? 'it' + n : ''; return STAND_IN[code] ?? code; };
const hex = (t, part) => [t['red' + part], t['grn' + part], t['blu' + part]].map(v => v.toString(16).padStart(2, '0')).join('').toUpperCase();
const creatures = {};
for (const n of db.npc_types) {
    if (!used.has(n.id)) continue;
    const row = {}, main = model(n.d_melee_texture1), off = model(n.d_melee_texture2);
    if (main || off) row.held = [main, off];
    if (PLAYABLE.has(n.race)) {
        // In the order head, chest, arms, wrists, hands, legs, feet. 255 says that the parts have their own.
        const own = [n.helmtexture, n.chesttexture, n.armtexture, n.bracertexture, n.handtexture, n.legtexture, n.feettexture].map(t => t < 100 ? t : 0);
        const base = n.texture < 100 ? n.texture : 0, look = own.map((t, i) => i === 0 || n.texture === 255 ? t : t || base);
        const tint = tints.get(n.armortint_id), color = tint ? ['1h', '2c', '3a', '4b', '5g', '6l', '7f'].map(p => hex(tint, p)).map(c => c === '000000' ? '' : c) : [];
        // Plain leather, chain and plate are body textures that the game draws without help.
        if (look.some(t => t >= 4) || look[0] > 0 || look.slice(1).some(t => t !== look[1]) || n.texture === 255 && look.some(t => t) || color.some(c => c)) row.worn = look;
        if (color.some(c => c)) row.color = color;
    }
    if (row.held || row.worn) creatures[n.id] = row;
}

// ---- things on the ground
const items = new Map(db.items.map(i => [i.id, i])), ground = {};
const code = name => /^IT\d+$/i.test(name ?? '') && !MISSING.has(name.toLowerCase()) ? STAND_IN[name.toLowerCase()] ?? name.toLowerCase() : '';
for (const i of items.values()) if (code(i.idfile) && !['it63'].includes(code(i.idfile))) ground[i.id] = code(i.idfile);
// The list of ground spawns names the model itself, which often says more than the item does.
for (const g of db.ground_spawns) if (code(g.name) && code(g.name) !== 'it63') ground[g.item] = code(g.name);
// Weapons and what else can be held bring their model along with the item.
for (const file of ['Loot.items.json', 'Items.json']) {
    const list = read(path.join(CONTENT, file));
    for (const i of list.items ?? list) if (i.model && ground[i.eq] === i.model) delete ground[i.eq];
}
const lines = o => '{\n' + Object.entries(o).map(([k, v]) => `${JSON.stringify(k)}:${JSON.stringify(v)}`).join(',\n') + '\n}';
fs.writeFileSync(path.join(CONTENT, 'CreatureGear.json'), `{"creatures":${lines(creatures)},\n"ground":${lines(ground)}}\n`);
const all = Object.values(creatures);
console.log(`${all.length} creatures: ${all.filter(c => c.held).length} with something in their hands, ${all.filter(c => c.worn).length} with gear of their own, ${all.filter(c => c.color).length} in color. ${Object.keys(ground).length} items with a model on the ground.`);
