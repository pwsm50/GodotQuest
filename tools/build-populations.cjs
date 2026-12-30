// Turns the zone research into the population files the game loads.
//
//   node tools/build-populations.cjs <dump folder> [zone or expansion number...]
//
// The dump folder holds the parsed TAKP tables (npc_types, grid, grid_entries, npc_faction and those that
// zone-research.cjs names) as {cols, rows} JSON. Without zones it does all of them. The later ones read their
// collision meshes, which takes a while: run the expansions 0 to 4 side by side.
// Every creature keeps its TAKP npc_types id and every point its TAKP spawn2 id.
// All weights and timers are from a later emulator database. None is proven for 1999.
const fs = require('node:fs'), path = require('node:path');
const [, , DUMP, ...WANTED] = process.argv, OUT = path.join(__dirname, '../Scripts/Game/Content/Populations');
const table = n => { const { cols, rows } = JSON.parse(fs.readFileSync(path.join(DUMP, n + '.json'), 'utf8')); return rows.map(r => Object.fromEntries(cols.map((c, i) => [c, r[i]]))); };
const byKey = (rows, key) => { const m = new Map(); for (const r of rows) (m.get(r[key]) ?? m.set(r[key], []).get(r[key])).push(r); return m; };
const RULES = JSON.parse(fs.readFileSync(path.join(__dirname, 'population-rules.json'), 'utf8'));

const MODELS = require('./eq-race-models.cjs'), { inExpansion, isBoss } = require('./zone-research.cjs');
const research = require('./zone-research.cjs')(table), Mesh = require('../docs/research/zone-populations/tools/mesh.cjs'), fillGaps = require('./fill-gaps.cjs'), moveSpawns = require('./move-spawns.cjs'), raiseSpawns = require('./raise-spawns.cjs');
const ASSETS = require('./eq-assets.cjs');
const BOATS = new Set([72, 73, 114, 141]);
// Races that make up a town's population, against animals and raiders who happen to be inside the walls.
const FOLK = new Set(RULES.folk);
const CITIES = new Set(RULES.cities), DUNGEONS = new Set(RULES.dungeons), OUTPOSTS = new Set(RULES.outposts);

const npcRows = new Map(table('npc_types').map(r => [r.id, r]));
const gridEntries = byKey(table('grid_entries'), 'zoneid'), gridTypes = byKey(table('grid'), 'zoneid');
const npcFaction = new Map(table('npc_faction').map(r => [r.id, r]));
// Levels and hit points seen in game from November 1999 to January 2000, by zone and name.
const SEEN = JSON.parse(fs.readFileSync(path.join(__dirname, '../docs/research/zone-populations/npc-levels-2000-01.json'), 'utf8')).zones;
// Later data gives some bosses the class of a merchant so that they talk. Run import-loot.cjs first, it writes the stock.
const STOCKED = JSON.parse(fs.readFileSync(path.join(__dirname, '../Scripts/Game/Content/Merchants.json'), 'utf8')).npcs;
const plain = n => n.toLowerCase().replace(/[^a-z0-9]+/g, ' ').trim();
let corrected = 0;
// The state of March 2000 for the old zones, and of the time a later zone's own expansion was the newest. The research marks
// the state at launch, so eligibility is worked out again here.
let expansion = 0;
const inEra = e => inExpansion(e.minExpansion, e.maxExpansion, expansion) && (!e.requiresFlag || RULES.flags.includes(e.requiresFlag)) && !RULES.flags.includes(e.disabledByFlag);
const num = v => Math.round(v * 100) / 100;

function kindOf(zone, t, name, n) {
    if (expansion && RULES.bosses.includes(name)) return 'Mob';
    if (expansion && t.kind === 'merchant' && !STOCKED[n.id]) return n.hp > 30000 ? 'Mob' : 'Npc';
    if (name === 'Priest of Discord' || name === 'Soulbinder') return 'Npc';
    const folk = FOLK.has(t.race), city = CITIES.has(zone);
    switch (t.kind) {
        case 'merchant': return 'Merchant';
        case 'banker': return 'Npc';
        case 'trainer': return 'Trainer';
        case 'guard': return city && t.race === 60 || folk && (expansion ? city || OUTPOSTS.has(zone) : !DUNGEONS.has(zone)) && (city || !/^an? /.test(name)) ? 'Guard' : 'Mob';
        case 'questNpc': return city && (folk || t.race === 60) ? 'QuestNpc' : 'Mob';
        case 'named': return city && (folk || t.race === 60 && zone === 'paineel') ? 'Npc' : 'Mob';
        default: return city && folk && RULES.townsfolk.some(w => new RegExp(w, 'i').test(name)) ? 'Npc' : 'Mob';
    }
}

fs.mkdirSync(OUT, { recursive: true });
const totals = {}, missingModel = new Map(), report = [];
const wanted = z => !WANTED.length || WANTED.includes(z) || WANTED.includes(String(research.expansionOf(z)));
for (const zone of [...research.classic, ...research.later].filter(wanted)) {
    expansion = research.expansionOf(zone);
    const mesh = expansion ? Mesh.load(ASSETS, zone) : null;
    if (expansion && !mesh) throw Error(`${zone} has no collision mesh in ${ASSETS}`);
    const floorAt = mesh && ((x, y, z) => ({ supportZ: Mesh.support(mesh.heights(-y / 10, x / 10), z), medium: (mesh.region(-y / 10, z / 10, x / 10) || []).join('+') || 'air' }));
    const src = research.load(zone, floorAt);
    // Kunark has empty stretches in this database. A second one fills them.
    const zoneGrids = gridEntries.get(src.zone.id) ?? [];
    const added = expansion === 1 ? fillGaps(zone, src, inEra, id => zoneGrids.filter(e => e.gridid === id).sort((a, b) => a.number - b.number).map(e => [e.x, e.y, e.z]), floorAt) : {};
    const rules = RULES.zones[zone] ?? {}, groups = new Map(src.groups.map(g => [g.id, g]));
    const stats = { points: 0, later: 0, boats: 0, unseen: 0, empty: 0, off: 0 };
    const types = {}, outGroups = {}, points = [], gridsUsed = new Set(), conditions = new Set();
    const addType = id => {
        if (types[id]) return true;
        const n = npcRows.get(Number(id));
        if (!n) return false;
        // A creature that only a script brings in is not in the zone's spawn lists.
        const t = src.npcTypes[id] ?? { name: n.name.replace(/^#+/, '').replace(/_/g, ' ').trim(), kind: 'named', race: n.race, gender: n.gender, level: n.level, maxLevel: n.maxlevel, size: n.size, hp: n.hp };
        const model = MODELS[t.race]?.[t.gender] ?? MODELS[t.race]?.[0];
        if (!model) { missingModel.set(t.race, `${t.name} (${zone})`); return false; }
        const faction = npcFaction.has(n.npc_faction_id) ? n.npc_faction_id : 0;
        const row = { n: t.name, m: model, k: kindOf(zone, t, t.name, n), lv: t.level, sz: num(t.size || 6), hp: t.hp, d: [n.mindmg, n.maxdmg, n.attack_delay], w: num(n.walkspeed ?? 0.4), r: n.aggroradius || 70 };
        if (t.maxLevel > t.level) row.lx = t.maxLevel;
        if (n.texture > 0 && n.texture < 100) row.t = n.texture;
        if (n.helmtexture > 0 && n.helmtexture < 100) row.h = n.helmtexture;
        if (faction) row.f = faction;
        if (RULES.runners[zone]?.includes(t.name)) row.w = num(n.runspeed);
        if (RULES.respawn[zone]?.[t.name]) row.rt = RULES.respawn[zone][t.name];
        if (t.spawnLimit) row.lim = t.spawnLimit;
        if (row.k === 'Mob' && isBoss(n, expansion)) row.raid = true;
        if (n.underwater || [24, 61, 74, 103, 105, 110, 116, 35].includes(t.race)) row.swim = true;
        if (n.flymode > 0 && n.flymode !== 2 || RULES.flyers[zone]?.includes(t.name)) row.fly = true;
        types[id] = Object.assign(row, rules.types?.[id]);
        return true;
    };
    for (const p of src.points) {
        const g = groups.get(p.group);
        if (!p.enabled) { stats.off++; continue; }
        if (!inEra(p.era)) { stats.later++; continue; }
        const entries = g.entries.filter(e => inEra(e.era) && !e.zeroWeight);
        if (!entries.length) { g.entries.length && g.entries.every(e => e.zeroWeight) ? stats.empty++ : stats.later++; continue; }
        if (entries.every(e => BOATS.has(src.npcTypes[e.npc].race))) { stats.boats++; continue; }
        if (entries.every(e => !src.npcTypes[e.npc].render)) { stats.unseen++; continue; }
        if (!outGroups[g.id]) {
            // A share fixes one creature's percentage; the rest keep their proportions to each other.
            const share = rules.share?.[g.id] ?? {}, fixed = entries.filter(e => share[e.npc] != null);
            const left = 100 - fixed.reduce((t, e) => t + share[e.npc], 0), raw = entries.filter(e => share[e.npc] == null).reduce((t, e) => t + e.rawWeight, 0);
            const list = [];
            for (const e of entries) {
                // An entry that shows nothing still has to win its share of the rolls.
                const shown = src.npcTypes[e.npc].render && !BOATS.has(src.npcTypes[e.npc].race) && addType(e.npc);
                const row = [shown ? Number(e.npc) : 0, share[e.npc] ?? (fixed.length ? num(e.rawWeight * left / raw) : e.rawWeight)];
                if (e.hours) row.push(e.hours[0], e.hours[1]);
                list.push(row);
            }
            const o = outGroups[g.id] = { e: list };
            if (g.spawnLimit) o.limit = g.spawnLimit;
            if (g.roamBox) o.box = [g.roamBox.minX, g.roamBox.maxX, g.roamBox.minY, g.roamBox.maxY, g.roamBox.minDelayMs / 1000, g.roamBox.delayMs / 1000];
            if (g.startsAtRandomWaypoint) o.anyStart = true;
            if (g.despawnSeconds) o.despawn = g.despawnSeconds;
            Object.assign(o, rules.groups?.[g.id]);
        }
        const row = { id: Number(p.id.replace('takp:', '')), g: g.id.replace('takp:g', ''), at: [num(p.server.x), num(p.server.y), num(p.server.z), num(p.heading.value * 512 / p.heading.unitsPerTurn)], s: p.respawnSeconds };
        // A place outside the map, corrected by hand. "estimate" in the rule says that no source confirms it.
        const move = rules.move?.[row.id];
        if (move) row.at.splice(0, 3, ...move.at);
        if (move) row.floor = move.floor;
        else if (p.floor?.supportZ != null) row.floor = p.floor.supportZ;
        if (p.floor?.medium && p.floor.medium !== 'air') row.wet = true;
        if (p.varianceSeconds) row.v = p.varianceSeconds;
        if (p.grid) { row.grid = p.grid; gridsUsed.add(p.grid); }
        if (p.condition) { row.c = [p.condition.id, p.condition.minValue]; conditions.add(p.condition.id); }
        points.push(row);
        stats.points++;
    }
    // Scripted arrivals. A rule stays only if something in the zone can set it off.
    const events = [], pending = [...(rules.events ?? [])];
    for (let grew = true; grew;) {
        grew = false;
        for (const e of [...pending]) {
            // Several causes are written as a list. The rule then waits until all of them are known.
            const causes = [e.on].flat(), isCause = (id, on) => on === Number(id) || types[id].n === on;
            const on = e.cycle || e.say ? [] : Object.keys(types).filter(id => causes.some(c => isCause(id, c))).map(Number);
            if (e.say ? !types[e.say] : !e.cycle && !causes.every(c => on.some(id => isCause(id, c)))) continue;
            pending.splice(pending.indexOf(e), 1);
            const spawn = [e.spawn ?? [], e.a ?? [], e.b ?? []].flat();
            for (const id of spawn) if (!addType(String(id))) throw Error(`${zone}: event creature ${id} is unknown`);
            if (e.grid) gridsUsed.add(e.grid);
            events.push(e.cycle ? e : { ...e, on, spawn });
            grew = true;
        }
    }
    for (const e of pending) console.log(`${zone}: nothing sets off ${JSON.stringify(e.on ?? e.say)} -> ${e.spawn}`);
    // Where every level the database gives a name falls outside the levels seen in game, the sighting wins.
    // The database's numbers stay beside it in "db": level, highest level, hit points, highest hit.
    const seen = new Map(Object.entries(SEEN[zone] ?? {}).map(([n, v]) => [plain(n), v]));
    for (const [name, [, , mostHp, low, high]] of seen) {
        const same = Object.values(types).filter(t => plain(t.n) === name);
        if (!same.length || same.some(t => t.raid || (t.lx ?? t.lv) >= low && t.lv <= high)) continue;
        for (const t of same) {
            t.db = [t.lv, t.lx ?? t.lv, t.hp, t.d[1]];
            t.d = [Math.max(1, Math.round(t.d[0] * high / t.db[1])), Math.max(1, Math.round(t.d[1] * high / t.db[1])), t.d[2]];
            t.lv = low;
            delete t.lx;
            if (high > low) t.lx = high;
            // Hit points grow with level in the game, and the highest seen belongs to the highest level.
            if (mostHp > 0) t.hp = Math.max(1, Math.round(mostHp * low / high));
            else t.hp = Math.max(1, Math.round(t.db[2] * low / t.db[0]));
            corrected++;
        }
    }
    const zoneId = src.zone.id, grids = {};
    for (const id of gridsUsed) {
        if (added[id]) { grids[id] = added[id]; continue; }
        const type = gridTypes.get(zoneId)?.find(g => g.id === id);
        const list = (gridEntries.get(zoneId) ?? []).filter(e => e.gridid === id).sort((a, b) => a.number - b.number);
        if (!list.length) continue;
        grids[id] = { t: type?.type ?? 0, p: type?.type2 ?? 0, w: list.map(e => { const w = [num(e.x), num(e.y), num(e.z), e.heading < 0 ? -1 : num(e.heading * 2), e.pause]; if (e.centerpoint) w.push(1); return w; }) };
    }
    for (const p of points) if (p.grid && !grids[p.grid]) delete p.grid;
    const out = { zone, source: `TAKP alkabor_2026-11-18, reconstruction, not ${expansion ? 'data of its time' : 'launch data'}`, types, groups: Object.fromEntries(Object.entries(outGroups).map(([k, v]) => [k.replace('takp:g', ''), v])), grids, points };
    if (conditions.size) out.conditions = [...conditions].map(id => {
        const c = src.conditions.find(x => x.id === id);
        return { id, name: c?.name ?? '', boot: rules.boot?.[id] ?? c?.bootValue ?? 0, change: c?.onChange ?? 0,
            events: src.clockEvents.filter(e => e.condition === id && e.enabled).map(e => [e.hour, e.minute, e.periodMinutes, e.setsValue]) };
    });
    if (events.length) out.events = events;
    if (RULES.repops[zone]) out.repop = RULES.repops[zone];
    moveSpawns(rules.ranges, out.groups, points);
    moveSpawns.correct(rules, grids, points);
    if (rules.raise) raiseSpawns(points, grids, out.groups, mesh);
    // One creature, group or point to a line keeps later changes readable in a diff.
    const lines = o => '{\n' + Object.entries(o).map(([k, v]) => JSON.stringify(k) + ':' + JSON.stringify(v)).join(',\n') + '\n}';
    const text = `{"zone":${JSON.stringify(zone)},"source":${JSON.stringify(out.source)},\n"types":${lines(types)},\n"groups":${lines(out.groups)},\n"grids":${lines(grids)},\n`
        + (out.conditions ? `"conditions":${JSON.stringify(out.conditions)},\n` : '') + (out.events ? `"events":${JSON.stringify(out.events)},\n` : '')
        + (out.repop ? `"repop":${JSON.stringify(out.repop)},\n` : '')
        + `"points":[\n${points.map(p => JSON.stringify(p)).join(',\n')}\n]}\n`;
    JSON.parse(text);
    fs.writeFileSync(path.join(OUT, zone + '.json'), text);
    report.push([zone, stats.points, Object.keys(types).length, Object.keys(grids).length, stats.later, stats.off, stats.empty, stats.boats, stats.unseen].join('\t'));
    for (const k in stats) totals[k] = (totals[k] ?? 0) + stats[k];
}

console.log('zone\tpoints\ttypes\tgrids\tlater\toff\tscript\tboats\tunseen\n' + report.join('\n'));
console.log(totals);
if (missingModel.size) console.log('No model for races', [...missingModel]);
console.log('levels corrected from 1999-2000 sightings:', corrected);
