// Brings the emulator's quest scripts into the game, with the creatures, routes and items they need.
//
//   node tools/import-quests.cjs <EQMacEmu quests folder, or - to keep the scripts> <TAKP database dump .sql>
//
// Writes Quests/ (the scripts, unchanged) and Scripts/Game/Quests/Data/. docs/reference/quests.md explains both.
const fs = require('node:fs'), path = require('node:path');
const readTables = require('./takp-dump.cjs'), MODELS = require('./eq-race-models.cjs');
const [, , SOURCE, DUMP] = process.argv, ROOT = path.join(__dirname, '..');
const SCRIPTS = path.join(ROOT, 'Quests'), DATA = path.join(ROOT, 'Scripts/Game/Quests/Data');
const POPULATIONS = path.join(ROOT, 'Scripts/Game/Content/Populations');
const { isBoss } = require('./zone-research.cjs'), research = require('./zone-research.cjs'), Mesh = require('../docs/research/zone-populations/tools/mesh.cjs');
const ASSETS = process.env.CAMPCHECK_EQ_ASSETS || path.join(process.env.APPDATA || '', 'CampCheck', 'eq-assets');
const RULES = JSON.parse(fs.readFileSync(path.join(__dirname, 'population-rules.json'), 'utf8'));
// Planes of Power is expansion 4.
const LAST_EXPANSION = 4;
const FOLK = new Set(RULES.folk);
const NOT_QUESTS = /^(Soulbinder|Magus|Priest of Discord)\b/;
const SKIPPED = new Set(['check_all', 'convert', '.git']);
const num = v => Math.round(v * 100) / 100;

// ---- scripts
let copied = 0;
if (SOURCE !== '-') {
    fs.rmSync(SCRIPTS, { recursive: true, force: true });
    fs.mkdirSync(SCRIPTS, { recursive: true });
}
if (SOURCE !== '-') (function copy(from, to) {
    for (const e of fs.readdirSync(from, { withFileTypes: true })) {
        if (SKIPPED.has(e.name)) continue;
        if (e.isDirectory()) { copy(path.join(from, e.name), path.join(to, e.name)); continue; }
        if (!e.name.endsWith('.lua') && e.name !== 'LICENSE') continue;
        fs.mkdirSync(to, { recursive: true });
        fs.copyFileSync(path.join(from, e.name), path.join(to, e.name));
        copied++;
    }
})(SOURCE, SCRIPTS);
// Godot must not look for resources here.
fs.writeFileSync(path.join(SCRIPTS, '.gdignore'), '');

// ---- what the scripts refer to
const db = readTables(DUMP, ['npc_types', 'zone', 'grid', 'grid_entries', 'ground_spawns', 'starting_items', 'npc_faction', ...research.TABLES]), book = research(db);
const npcs = new Map(db.npc_types.map(n => [n.id, n])), factions = new Set(db.npc_faction.map(f => f.id));
const zones = new Map(db.zone.map(z => [z.short_name, z])), codes = new Map(db.zone.map(z => [z.zoneidnumber, z.short_name]));
const byZone = rows => { const m = new Map(); for (const r of rows) (m.get(r.zoneid) ?? m.set(r.zoneid, []).get(r.zoneid)).push(r); return m; };
const grids = byZone(db.grid), entries = byZone(db.grid_entries);
const plain = name => name.replace(/^#+/, '').replace(/_/g, ' ').trim();
const fileName = name => name.replace(/ /g, '_').replace(/`/g, '-');
const missing = new Set();

function creature(id, city, expansion) {
    const n = npcs.get(id), abilities = new Set((n.special_abilities ?? '').split('^').filter(a => a.split(',')[1] !== '0').map(a => Number(a.split(',')[0])));
    const model = MODELS[n.race]?.[n.gender] ?? MODELS[n.race]?.[0];
    if (!model) missing.add(n.race);
    const folk = FOLK.has(n.race), safe = abilities.has(35) || abilities.has(24) && abilities.has(25) || [11, 60, 66, 67].includes(n.bodytype);
    const row = {
        n: plain(n.name), m: model ?? 'hum', k: safe ? 'Npc' : city && folk ? 'QuestNpc' : 'Mob', lv: n.level, sz: num(n.size || 6), hp: n.hp,
        d: [n.mindmg, n.maxdmg, n.attack_delay], w: num(n.walkspeed ?? .4), r: n.aggroradius || 70,
    };
    if (n.maxlevel > n.level) row.lx = n.maxlevel;
    if (n.texture > 0 && n.texture < 100) row.t = n.texture;
    if (n.helmtexture > 0 && n.helmtexture < 100) row.h = n.helmtexture;
    if (factions.has(n.npc_faction_id)) row.f = n.npc_faction_id;
    if (row.k === 'Mob' && isBoss(n, expansion)) row.raid = true;
    if (n.underwater || [24, 61, 74, 103, 105, 110, 116, 35].includes(n.race)) row.swim = true;
    if (n.flymode > 0 && n.flymode !== 2) row.fly = true;
    // Triggers and controllers have no body. They still run their scripts.
    if (n.race === 127 || [65, 66, 67].includes(n.bodytype)) row.unseen = true;
    return row;
}

// The research of the old zones knows the floor under every point. For the later ones the collision mesh does.
const meshes = new Map();
function floorOf(zone, at) {
    if (!meshes.has(zone)) { meshes.clear(); meshes.set(zone, Mesh.load(ASSETS, zone)); }
    const mesh = meshes.get(zone);
    return mesh && { supportZ: Mesh.support(mesh.heights(-at.y / 10, at.x / 10), at.z), medium: (mesh.region(-at.y / 10, at.z / 10, at.x / 10) || []).join('+') || 'air' };
}

fs.rmSync(DATA, { recursive: true, force: true });
fs.mkdirSync(DATA, { recursive: true });
const lines = o => '{\n' + Object.entries(o).map(([k, v]) => JSON.stringify(k) + ':' + JSON.stringify(v)).join(',\n') + '\n}';
const report = [], givers = [];
for (const code of fs.readdirSync(SCRIPTS)) {
    const zone = zones.get(code), folder = path.join(SCRIPTS, code);
    if (!zone) continue;
    const files = fs.readdirSync(folder, { recursive: true }).filter(f => f.endsWith('.lua'));
    const talkers = new Set(), text = files.map(f => {
        const s = fs.readFileSync(path.join(folder, f), 'utf8');
        if (/event_(say|trade)\b/.test(s)) talkers.add(f.replace(/\.lua$/, ''));
        return s.replace(/--.*$/gm, '');
    }).join('\n');
    const known = fs.existsSync(path.join(POPULATIONS, code + '.json')) ? JSON.parse(fs.readFileSync(path.join(POPULATIONS, code + '.json'), 'utf8')) : null;
    const city = RULES.cities.includes(code), types = {}, groups = {}, routes = {}, points = [];
    // What the zone's population already has: the creatures up to this expansion.
    const expansion = book.expansionOf(code);

    const wanted = new Set(files.map(f => Number(f.replace(/\.lua$/, ''))));
    for (const m of text.matchAll(/\b\d{3,6}\b/g)) if (Math.floor(m[0] / 1000) === zone.zoneidnumber) wanted.add(Number(m[0]));
    for (const m of text.matchAll(/spawn2?\(\s*(\d+)/g)) wanted.add(Number(m[1]));
    // Greater Faydark's population is numbered differently, so its scripts find their creatures by name.
    if (code === 'gfaydark') for (const id of npcs.keys()) if (Math.floor(id / 1000) === zone.zoneidnumber) wanted.add(id);
    for (const id of [...wanted].sort((a, b) => a - b)) if (npcs.has(id) && !known?.types[id]) types[id] = creature(id, city, expansion);

    // ---- quest givers who came with a later expansion, in zones that already have their spawns
    if (expansion || book.classic.includes(code)) {
        const src = book.load(code), named = new Set(Object.values(known?.types ?? {}).map(t => t.n.toLowerCase()));
        const at = new Map(src.groups.map(g => [g.id, g]));
        const allowed = e => (e.minExpansion <= LAST_EXPANSION) && (e.maxExpansion < 0 || e.maxExpansion >= LAST_EXPANSION) && (!e.requiresFlag || RULES.flags.includes(e.requiresFlag)) && !RULES.flags.includes(e.disabledByFlag);
        for (const p of src.points) {
            const group = at.get(p.group), list = group.entries.filter(e => allowed(e.era) && !e.zeroWeight);
            if (!p.enabled || p.condition || !allowed(p.era) || !list.length) continue;
            const later = Math.max(p.era.minExpansion, ...list.map(e => e.era.minExpansion));
            if (later <= expansion) continue;
            const speaks = e => {
                const t = src.npcTypes[e.npc], name = fileName(plain(npcs.get(Number(e.npc)).name));
                return t.render && !NOT_QUESTS.test(t.name) && !named.has(t.name.toLowerCase()) && ![72, 73, 114, 141].includes(t.race) && [e.npc, name, '#' + name].some(n => talkers.has(String(n)));
            };
            if (!list.every(speaks)) continue;
            const key = 'q' + p.group.replace('takp:g', '');
            for (const e of list) types[e.npc] ??= creature(Number(e.npc), city, expansion);
            groups[key] ??= { e: list.map(e => [Number(e.npc), e.rawWeight, ...(e.hours ?? [])]) };
            const row = { id: Number(p.id.replace('takp:', '')), g: key, at: [num(p.server.x), num(p.server.y), num(p.server.z), num(p.heading.value * 512 / p.heading.unitsPerTurn)], s: p.respawnSeconds, x: later };
            const floor = p.floor ?? floorOf(code, p.server);
            if (floor?.supportZ != null) row.floor = floor.supportZ;
            if (floor?.medium && floor.medium !== 'air') row.wet = true;
            if (p.varianceSeconds) row.v = p.varianceSeconds;
            if (p.grid) row.grid = p.grid;
            points.push(row);
            givers.push(...list.map(e => `${src.npcTypes[e.npc].name} (${code})`));
        }
        // ---- triggers nobody can see
        for (const p of src.points) {
            const group = at.get(p.group), list = group.entries.filter(e => allowed(e.era) && !e.zeroWeight);
            if (!p.enabled || p.condition || p.era.minExpansion > expansion || !allowed(p.era) || list.length !== 1) continue;
            const t = src.npcTypes[list[0].npc], n = npcs.get(Number(list[0].npc));
            if (t.render || !(expansion && text.includes(String(n.id))) && !files.some(f => [String(n.id), fileName(plain(n.name)), '#' + fileName(plain(n.name))].includes(f.replace(/\.lua$/, '')))) continue;
            types[n.id] = creature(n.id, city, expansion);
            const key = 'q' + p.group.replace('takp:g', '');
            groups[key] ??= { e: [[n.id, 100]] };
            points.push({ id: Number(p.id.replace('takp:', '')), g: key, at: [num(p.server.x), num(p.server.y), num(p.server.z), 0], s: p.respawnSeconds });
        }
    }

    // ---- routes
    const walks = new Set(points.map(p => p.grid).filter(Boolean));
    for (const m of text.matchAll(/(?:spawn2|unique_spawn)\(\s*[\w.]+\s*,\s*(\d+)/g)) walks.add(Number(m[1]));
    for (const m of text.matchAll(/(?:eq\.start|AssignWaypoints)\(\s*(\d+)/g)) walks.add(Number(m[1]));
    // A script that works the number out, or keeps it in a table, may use any route of the zone.
    const worksOut = [...text.matchAll(/(?:spawn2|unique_spawn)\(\s*[^,()]+,\s*([^,]+),|(?:eq\.start|AssignWaypoints)\(\s*([^)]+)\)/g)].some(m => !/^\s*\d+\s*$/.test(m[1] ?? m[2]));
    if (worksOut) for (const g of grids.get(zone.zoneidnumber) ?? []) walks.add(g.id);
    for (const id of walks) {
        if (!id || known?.grids[id]) continue;
        const grid = grids.get(zone.zoneidnumber)?.find(g => g.id === id), stops = (entries.get(zone.zoneidnumber) ?? []).filter(e => e.gridid === id).sort((a, b) => a.number - b.number);
        if (stops.length) routes[id] = { t: grid?.type ?? 0, p: grid?.type2 ?? 0, w: stops.map(e => { const w = [num(e.x), num(e.y), num(e.z), e.heading < 0 ? -1 : num(e.heading * 2), e.pause]; if (e.centerpoint) w.push(1); return w; }) };
    }
    for (const p of points) if (p.grid && !routes[p.grid] && !known?.grids[p.grid]) delete p.grid;

    // ---- things lying on the ground
    const ground = db.ground_spawns.filter(g => g.zoneid === zone.zoneidnumber && g.min_expansion <= LAST_EXPANSION && (g.max_expansion < 0 || g.max_expansion >= LAST_EXPANSION) && g.content_flags !== 'Classic_OldWorldDrops')
        .map(g => ({ i: g.item, n: g.max_allowed, box: [g.min_x, g.max_x, g.min_y, g.max_y], z: g.max_z, s: Math.round(g.respawn_timer / 1000) }));

    if (!Object.keys(types).length && !points.length && !ground.length && !Object.keys(routes).length) continue;
    const out = `{"zone":${JSON.stringify(code)},"source":"TAKP alkabor_2026-11-18","id":${zone.zoneidnumber},"name":${JSON.stringify(zone.long_name)},\n"types":${lines(types)},\n"groups":${lines(groups)},\n"grids":${lines(routes)},\n"ground":[\n${ground.map(g => JSON.stringify(g)).join(',\n')}\n],\n"points":[\n${points.map(p => JSON.stringify(p)).join(',\n')}\n]}\n`;
    JSON.parse(out);
    fs.writeFileSync(path.join(DATA, code + '.json'), out);
    report.push([code, Object.keys(types).length, Object.keys(routes).length, ground.length, points.length]);
}

// ---- the note a new character carries to the guild
// Who takes a note, and where: [zone, name].
const scripts = fs.readdirSync(SCRIPTS, { recursive: true }).filter(f => f.endsWith('.lua')).map(f => [f.replace(/\\/g, '/'), fs.readFileSync(path.join(SCRIPTS, f), 'latin1')]);
const names = new Map(db.npc_types.map(n => [fileName(plain(n.name)), plain(n.name)]));
function takersOf(item) {
    const asks = new RegExp(`item\\d\\s*=\\s*${item}\\b`);
    return scripts.filter(([, text]) => asks.test(text)).map(([file]) => {
        const [zone, name] = file.slice(0, -4).split('/');
        return [zone, names.get(name) ?? plain(npcs.get(Number(name))?.name ?? name)];
    });
}
const notes = db.starting_items.filter(s => s.itemid >= 18000 && s.itemid < 19000 && s.gm === 0 && s.min_expansion <= LAST_EXPANSION)
    .map(s => {
        const zone = codes.get(s.zoneid) ?? '', takers = takersOf(s.itemid), by = takers.find(t => t[0] === zone) ?? takers[0];
        return { race: s.race, cls: s.class, deity: s.deityid, zone, item: s.itemid, at: by?.[0] ?? '', to: by?.[1] ?? '' };
    });
fs.writeFileSync(path.join(DATA, '_start.json'), '[\n' + notes.map(n => JSON.stringify(n)).join(',\n') + '\n]\n');
// Every zone a script can name, by EverQuest's number.
// The game drops the marks from names, and "#Guard_Sylus" would run the script of "Guard_Sylus". Those whose script is another one than
// their plain name says, or none, are listed here. "" is none.
const files = new Map(scripts.map(([file]) => [file.replace(/\.lua$/, '').toLowerCase(), file.replace(/\.lua$/, '').split('/').pop()]));
// A script that no creature's full name leads to stays with whoever comes closest.
const exact = n => n.name.replace(/[`']/g, '-').toLowerCase();
const named = new Set([...npcs.values()].map(n => `${codes.get(Math.floor(n.id / 1000))}/${exact(n)}`));
const own = {};
for (const n of npcs.values()) {
    const zone = codes.get(Math.floor(n.id / 1000)), find = (...names) => names.map(name => files.get(`${zone}/${name}`.toLowerCase())).find(Boolean) ?? '';
    if (!zone) continue;
    const real = find(n.id, n.name.replace(/[`']/g, '-')), bare = fileName(plain(n.name)).replace(/'/g, '-');
    const loose = find(n.id, bare, '#' + bare);
    if (real !== loose && (real || named.has(`${zone}/${loose}`.toLowerCase()))) own[n.id] = real;
}
fs.writeFileSync(path.join(DATA, '_scripts.json'), lines(own));
fs.writeFileSync(path.join(DATA, '_zones.json'), lines(Object.fromEntries([...codes].filter(([id]) => id > 0).sort((a, b) => a[0] - b[0]).map(([id, code]) => [id, [code, zones.get(code).long_name, zones.get(code).safe_x, zones.get(code).safe_y, zones.get(code).safe_z]]))) + '\n');
console.log(report.map(r => r.join('\t')).join('\n'));
console.log(`${copied} files copied, ${givers.length} later quest givers, ${report.reduce((t, r) => t + r[3], 0)} ground spawns, ${notes.length} starting notes, no model for races ${[...missing]}`);
