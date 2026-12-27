// Turns the zone research into the population files the game loads.
//
//   node tools/build-populations.cjs <research zones folder> <dump folder>
//
// The research folder is docs/research/zone-populations/zones. The dump folder holds the parsed TAKP tables
// (npc_types, grid, grid_entries, npc_faction, npc_faction_entries, faction_list, faction_list_mod) as
// {cols, rows} JSON. Every creature keeps its TAKP npc_types id and every point its TAKP spawn2 id.
// All weights and timers are from a later emulator database. None is proven for 1999.
const fs = require('node:fs'), path = require('node:path');
const [, , ZONES, DUMP] = process.argv, OUT = path.join(__dirname, '../Scripts/Game/Content/Populations');
const table = n => { const { cols, rows } = JSON.parse(fs.readFileSync(path.join(DUMP, n + '.json'), 'utf8')); return rows.map(r => Object.fromEntries(cols.map((c, i) => [c, r[i]]))); };
const byKey = (rows, key) => { const m = new Map(); for (const r of rows) (m.get(r[key]) ?? m.set(r[key], []).get(r[key])).push(r); return m; };
const RULES = JSON.parse(fs.readFileSync(path.join(__dirname, 'population-rules.json'), 'utf8'));

const MODELS = require('./eq-race-models.cjs');
const BOATS = new Set([72, 73, 114, 141]);
// Races that make up a town's population, against animals and raiders who happen to be inside the walls.
const FOLK = new Set([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 15, 23, 44, 55, 67, 71, 77, 78, 81, 88, 90, 92, 93, 94, 106, 112]);
const CITIES = new Set(RULES.cities), DUNGEONS = new Set(RULES.dungeons);

const npcRows = new Map(table('npc_types').map(r => [r.id, r]));
const gridEntries = byKey(table('grid_entries'), 'zoneid'), gridTypes = byKey(table('grid'), 'zoneid');
const npcFaction = new Map(table('npc_faction').map(r => [r.id, r])), factionEntries = byKey(table('npc_faction_entries'), 'npc_faction_id');
const factionList = new Map(table('faction_list').map(r => [r.id, r])), factionMods = byKey(table('faction_list_mod'), 'faction_id');
// Levels and hit points seen in game from November 1999 to January 2000, by zone and name.
const SEEN = JSON.parse(fs.readFileSync(path.join(__dirname, '../docs/research/zone-populations/npc-levels-2000-01.json'), 'utf8')).zones;
const plain = n => n.toLowerCase().replace(/[^a-z0-9]+/g, ' ').trim();
let corrected = 0;
// The state of March 2000. The research marks the state at launch, so eligibility is worked out again here.
const inEra = e => e.minExpansion <= 0 && (e.maxExpansion < 0 || e.maxExpansion >= 0) && (!e.requiresFlag || RULES.flags.includes(e.requiresFlag)) && !RULES.flags.includes(e.disabledByFlag);
const usedFactions = new Set(), usedGroups = new Set();
const num = v => Math.round(v * 100) / 100;

function kindOf(zone, t, name) {
    if (name === 'Priest of Discord' || name === 'Soulbinder') return 'Npc';
    const folk = FOLK.has(t.race), city = CITIES.has(zone);
    switch (t.kind) {
        case 'merchant': return 'Merchant';
        case 'banker': return 'Npc';
        case 'trainer': return 'Trainer';
        case 'guard': return city && t.race === 60 || folk && !DUNGEONS.has(zone) && (city || !/^an? /.test(name)) ? 'Guard' : 'Mob';
        case 'questNpc': return city && (folk || t.race === 60) ? 'QuestNpc' : 'Mob';
        case 'named': return city && (folk || t.race === 60 && zone === 'paineel') ? 'Npc' : 'Mob';
        default: return city && folk && RULES.townsfolk.some(w => new RegExp(w, 'i').test(name)) ? 'Npc' : 'Mob';
    }
}

fs.mkdirSync(OUT, { recursive: true });
const totals = {}, missingModel = new Map(), report = [];
for (const zone of fs.readdirSync(ZONES)) {
    const src = JSON.parse(fs.readFileSync(path.join(ZONES, zone, 'takp.json'), 'utf8'));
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
        if (faction) usedGroups.add(faction);
        const row = { n: t.name, m: model, k: kindOf(zone, t, t.name), lv: t.level, sz: num(t.size || 6), hp: t.hp, d: [n.mindmg, n.maxdmg, n.attack_delay], w: num(n.walkspeed ?? 0.4), r: n.aggroradius || 70 };
        if (t.maxLevel > t.level) row.lx = t.maxLevel;
        if (n.texture > 0 && n.texture < 100) row.t = n.texture;
        if (n.helmtexture > 0 && n.helmtexture < 100) row.h = n.helmtexture;
        if (faction) row.f = faction;
        if (RULES.runners[zone]?.includes(t.name)) row.w = num(n.runspeed);
        if (RULES.respawn[zone]?.[t.name]) row.rt = RULES.respawn[zone][t.name];
        if (t.spawnLimit) row.lim = t.spawnLimit;
        if (n.raid_target) row.raid = true;
        if (n.underwater || [24, 61, 74, 103, 105, 110, 116, 35].includes(t.race)) row.swim = true;
        if (n.flymode > 0 && n.flymode !== 2 || RULES.flyers[zone]?.includes(t.name)) row.fly = true;
        types[id] = row;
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
        }
        const row = { id: Number(p.id.replace('takp:', '')), g: g.id.replace('takp:g', ''), at: [num(p.server.x), num(p.server.y), num(p.server.z), num(p.heading.value * 512 / p.heading.unitsPerTurn)], s: p.respawnSeconds };
        if (p.floor?.supportZ != null) row.floor = p.floor.supportZ;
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
            const on = e.cycle || e.say ? [] : Object.keys(types).filter(id => e.on === Number(id) || types[id].n === e.on).map(Number);
            if (e.say ? !types[e.say] : !e.cycle && !on.length) continue;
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
        const type = gridTypes.get(zoneId)?.find(g => g.id === id);
        const list = (gridEntries.get(zoneId) ?? []).filter(e => e.gridid === id).sort((a, b) => a.number - b.number);
        if (!list.length) continue;
        grids[id] = { t: type?.type ?? 0, p: type?.type2 ?? 0, w: list.map(e => { const w = [num(e.x), num(e.y), num(e.z), e.heading < 0 ? -1 : num(e.heading * 2), e.pause]; if (e.centerpoint) w.push(1); return w; }) };
    }
    for (const p of points) if (p.grid && !grids[p.grid]) delete p.grid;
    const out = { zone, source: 'TAKP alkabor_2026-11-18, reconstruction, not launch data', types, groups: Object.fromEntries(Object.entries(outGroups).map(([k, v]) => [k.replace('takp:g', ''), v])), grids, points };
    if (conditions.size) out.conditions = [...conditions].map(id => {
        const c = src.conditions.find(x => x.id === id);
        return { id, name: c?.name ?? '', boot: c?.bootValue ?? 0, change: c?.onChange ?? 0,
            events: src.clockEvents.filter(e => e.condition === id && e.enabled).map(e => [e.hour, e.minute, e.periodMinutes, e.setsValue]) };
    });
    if (events.length) out.events = events;
    if (RULES.repops[zone]) out.repop = RULES.repops[zone];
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

const groupsOut = {}, factionsOut = {};
for (const id of [...usedGroups].sort((a, b) => a - b)) {
    const g = npcFaction.get(id), list = factionEntries.get(id) ?? [], own = list.find(e => e.faction_id === g.primaryfaction);
    const o = { p: g.primaryfaction };
    if (own?.npc_value > 0 && !g.ignore_primary_assist) o.social = true;
    const foes = list.filter(e => e.npc_value < 0).map(e => e.faction_id);
    if (foes.length) o.foes = foes;
    groupsOut[id] = o;
    usedFactions.add(g.primaryfaction);
}
const playable = /^(r([1-9]|1[0-2])|c([1-9]|1[0-4])|d(20[1-9]|21[0-6]|140))$/;
for (const id of [...usedFactions].sort((a, b) => a - b)) {
    const f = factionList.get(id);
    if (!f) continue;
    const mods = Object.fromEntries((factionMods.get(id) ?? []).filter(m => playable.test(m.mod_name)).map(m => [m.mod_name, m.mod]));
    factionsOut[id] = { n: f.name, b: f.base, ...(Object.keys(mods).length ? { mods } : {}) };
}
const lines = o => '{\n' + Object.entries(o).map(([k, v]) => JSON.stringify(k) + ':' + JSON.stringify(v)).join(',\n') + '\n}';
fs.writeFileSync(path.join(OUT, '_factions.json'), `{"groups":${lines(groupsOut)},\n"factions":${lines(factionsOut)}}\n`);
console.log('zone\tpoints\ttypes\tgrids\tlater\toff\tscript\tboats\tunseen\n' + report.join('\n'));
console.log(totals, 'factions', Object.keys(factionsOut).length);
if (missingModel.size) console.log('No model for races', [...missingModel]);
console.log('levels corrected from 1999-2000 sightings:', corrected);
