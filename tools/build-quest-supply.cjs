// Finds what brings the items that quests want once a later expansion is open, and that the loot tables and populations
// leave out, because they show each zone as of its own expansion.
//
//   node tools/build-quest-supply.cjs <TAKP database dump .sql>
//
// Writes Scripts/Game/Content/QuestSupply.json. Run it after import-loot, build-populations and import-quests.
// docs/reference/quests.md explains the rules.
const fs = require('node:fs'), path = require('node:path');
const research = require('./zone-research.cjs'), creatures = require('./creature-rows.cjs');
const CONTENT = path.join(__dirname, '../Scripts/Game/Content'), QUESTS = path.join(__dirname, '../Quests'), DATA = path.join(__dirname, '../Scripts/Game/Quests/Data');
// Places that the source has switched off, though nothing else brings what a quest wants: the Sarnak couriers of the Lake of Ill Omen
// with the last part of the first shackle, and the Storm Mistress of the Plane of Sky.
const SWITCHED_OFF = new Set([339714, 368411, 364385]);
const { plain } = creatures, LAST = research.LAST_EXPANSION;
const json = file => fs.existsSync(file) ? JSON.parse(fs.readFileSync(file, 'utf8')) : null;
const db = require('./takp-dump.cjs')(process.argv[2], ['npc_faction', 'grid', 'grid_entries', 'loottable', 'loottable_entries', 'lootdrop', 'lootdrop_entries', 'ground_spawns', 'merchantlist', 'forage', 'fishing', 'items', ...research.TABLES]);
const book = research(db), creature = creatures(db);
const group = (rows, key) => { const m = new Map(); for (const r of rows) (m.get(r[key]) ?? m.set(r[key], []).get(r[key])).push(r); return m; };
const index = rows => new Map(rows.map(r => [r.id, r]));
const npcs = index(db.npc_types), items = index(db.items), tables = index(db.loottable), lists = index(db.lootdrop), tableRows = group(db.loottable_entries, 'loottable_id'), listRows = group(db.lootdrop_entries, 'lootdrop_id');
const RULES = json(path.join(__dirname, 'population-rules.json')), LOOT = json(path.join(CONTENT, 'Loot.tables.json')), RECIPES = json(path.join(CONTENT, 'Recipes.json')).Recipes;
const num = v => Math.round(v * 10000) / 10000, round = v => Math.round(v * 100) / 100;

// The planes stay as they were before their revamps, like the loot tables.
const FLAGS = new Set(['OldPlane_Hate_Sky', 'OldPlane_Fear', 'May1999', 'GoingPostal']);
const split = s => (s || '').split(',').filter(Boolean);
const active = (r, expansion) => !!r && research.inExpansion(r.min_expansion ?? r.minExpansion, r.max_expansion ?? r.maxExpansion, expansion)
    && split(r.content_flags ?? r.requiresFlag).every(f => FLAGS.has(f)) && !split(r.content_flags_disabled ?? r.disabledByFlag).some(f => FLAGS.has(f));
/** The first expansion after another one in which all of these rows count, or 0. */
const opens = (after, ...rows) => { for (let e = after + 1; e <= LAST; e++) if (rows.every(r => active(r, e))) return e; return 0; };

// ---- what quests want, and what goes into the things they want
const files = fs.readdirSync(QUESTS, { recursive: true }).filter(f => f.endsWith('.lua')).map(f => fs.readFileSync(path.join(QUESTS, f), 'latin1').replace(/--.*$/gm, ''));
const wanted = new Set();
for (const text of files) for (const m of text.matchAll(/\bitem[1-4]\s*=\s*(\d{4,6})\b/g)) wanted.add(Number(m[1]));
for (const text of files) for (const m of text.matchAll(/count_handed_item\([^{]*\{([\d,\s]+)\}/g)) for (const n of m[1].match(/\d+/g)) wanted.add(Number(n));
for (let size = 0; size !== wanted.size;) {
    size = wanted.size;
    // Small container numbers are kinds of container, the others are items.
    for (const r of RECIPES) if (r.Enabled && Object.keys(r.Success).some(i => wanted.has(Number(i)))) for (const i of [...Object.keys(r.Inputs), ...r.Containers.filter(c => c > 1000)]) wanted.add(Number(i));
}

// ---- what the game's creatures drop in addition
const populations = new Map(), known = new Map();
for (const zone of [...book.classic, ...book.later]) {
    const own = json(path.join(CONTENT, 'Populations', zone + '.json')), quests = json(path.join(DATA, zone + '.json'));
    populations.set(zone, { own, quests });
    for (const id of [...Object.keys(own?.types ?? {}), ...Object.keys(quests?.types ?? {})]) known.set(Number(id), book.expansionOf(zone));
}
for (const id of LOOT.zones.gfaydark) known.set(id, 0);
const baseDrops = id => { const n = LOOT.npcs[id]; return new Set(!n ? [] : n.slice(3).flatMap(t => LOOT.tables[t]?.groups ?? []).flatMap(g => LOOT.drops[g[0]]).map(e => e[0])); };
/** Lists of wanted items that a creature gets later: [expansion, rolls, probability, limit, [[item, chance, count, copies]...]]. */
function laterDrops(id, from) {
    const n = npcs.get(id), t = tables.get(n?.loottable_id), has = baseDrops(id), made = [];
    if (!t) return made;
    for (const e of tableRows.get(t.id) ?? []) {
        if (!e.probability || !e.multiplier) continue;
        const byEra = new Map();
        for (const x of listRows.get(e.lootdrop_id) ?? []) {
            if (!(x.chance > 0) || !wanted.has(x.item_id) || has.has(x.item_id) || !items.has(x.item_id)) continue;
            // A quest creature that no loot table was read for has all of its drops from the start.
            const all = [t, e, lists.get(e.lootdrop_id), x], era = opens(LOOT.npcs[id] ? from : -1, ...all);
            if (!era && (LOOT.npcs[id] || !all.every(r => active(r, 0)))) continue;
            const item = items.get(x.item_id);
            (byEra.get(era) ?? byEra.set(era, []).get(era)).push([x.item_id, num(x.chance), item.stackable || item.stacksize > 1 ? Math.max(1, x.item_charges) : 1, Math.max(1, x.multiplier)]);
        }
        for (const [era, rows] of byEra) made.push([era, e.multiplier, e.probability, e.droplimit, rows]);
    }
    return made.sort((a, b) => a[0] - b[0]);
}
const loot = {}, had = new Set();
for (const [id, from] of [...known].sort((a, b) => a[0] - b[0])) {
    for (const item of baseDrops(id)) had.add(item);
    const more = laterDrops(id, from);
    if (more.length) loot[id] = more;
    for (const [, , , , rows] of more) for (const [item] of rows) had.add(item);
}

// ---- creatures who come later, and bring what nothing else has or take what nobody else does
const scripts = new Map(fs.readdirSync(QUESTS, { recursive: true }).filter(f => f.endsWith('.lua')).map(f => [f.replace(/\\/g, '/').replace(/\.lua$/, '').toLowerCase(), fs.readFileSync(path.join(QUESTS, f), 'latin1')]));
/** The zone's script of a creature, if it takes things from players. */
const trader = (zone, id) => [`${zone}/${id}`, `${zone}/${npcs.get(id)?.name.replace(/[`']/g, '-').toLowerCase()}`].find(f => /check_turn_in|count_handed_item/.test(scripts.get(f) ?? ''));
/** Whether something nobody can see has a script that gives an item. */
const hands = (zone, id) => (scripts.get(`${zone}/${npcs.get(id)?.name.replace(/[`']/g, '-').toLowerCase()}`) ?? '').matchAll(/(?:create_ground_object|SummonItem|SummonCursorItem)\((\d+)/g).some(m => wanted.has(Number(m[1])) && !had.has(Number(m[1])));
for (const r of db.merchantlist) had.add(r.item);
for (const r of db.ground_spawns) had.add(r.item);
for (const r of [...db.forage, ...db.fishing]) had.add(r.Itemid);
const zones = {}, grids = group(db.grid, 'zoneid'), stops = group(db.grid_entries, 'zoneid');
let places = 0;
const came = new Set();
for (const [zone, { own, quests }] of populations) {
    const from = book.expansionOf(zone), src = book.load(zone), types = {}, groups = {}, routes = {}, points = [], joins = {}, conditions = {};
    const here = new Map([...(own?.points ?? []), ...(quests?.points ?? [])].map(p => [p.id, p])), at = new Map(src.groups.map(g => [g.id, g]));
    const city = RULES.cities.includes(zone);
    const traders = new Set([...Object.keys(own?.types ?? {}), ...Object.keys(quests?.types ?? {})].map(id => trader(zone, Number(id))));
    const brings = id => [...baseDrops(id)].some(item => wanted.has(item) && !had.has(item)) || laterDrops(id, from).some(([, , , , rows]) => rows.some(([item]) => !had.has(item))) || !!trader(zone, id) && !traders.has(trader(zone, id));
    for (const p of src.points) {
        const id = Number(p.id.replace('takp:', '')), number = p.group.replace('takp:g', ''), standing = here.get(id);
        const off = !p.enabled;
        if (off && !SWITCHED_OFF.has(id)) continue;
        const entries = at.get(p.group).entries.filter(e => !e.zeroWeight);
        const late = entries.map(e => ({ e, npc: Number(e.npc), era: active(p.era, from) && active(e.era, from) ? 0 : opens(from, p.era, e.era), seen: src.npcTypes[e.npc].render }))
            .filter(x => (x.era || off || !x.seen || p.condition && !standing) && (x.seen || hands(zone, x.npc)) && !own?.types[x.npc] && !(standing && (own?.groups[standing.g] ?? quests?.groups[standing.g]).e.some(o => o[0] === x.npc)) && (!x.seen || brings(x.npc)));
        if (!late.length) continue;
        for (const { npc } of late) { if (!quests?.types[npc]) types[npc] ??= creature(npc, city, from); came.add(npc); }
        const row = ({ e, npc, era }) => [npc, e.rawWeight, ...(e.hours ?? [-1, -1]), era];
        // Where somebody stands already, the newcomer takes turns with them.
        if (standing) { joins[standing.g] ??= late.map(row); continue; }
        // The others of a new place stay away, so that it is not theirs more often than it should be.
        const last = late.at(-1).era, rest = entries.filter(e => active(e.era, last) && !late.some(x => x.e === e)).reduce((sum, e) => sum + e.rawWeight, 0);
        const g = at.get(p.group);
        groups['s' + number] ??= { e: [...late.map(row), ...(rest && !off ? [[0, rest, -1, -1, last]] : [])], ...(g.spawnLimit ? { limit: g.spawnLimit } : {}), ...(g.despawnSeconds ? { despawn: g.despawnSeconds } : {}) };
        const point = { id, g: 's' + number, at: [round(p.server.x), round(p.server.y), round(p.server.z), round(p.heading.value * 512 / p.heading.unitsPerTurn)], s: p.respawnSeconds };
        if (p.floor?.supportZ != null) point.floor = p.floor.supportZ;
        if (p.floor?.medium && p.floor.medium !== 'air') point.wet = true;
        // A condition that the source itself doesn't know counts as met.
        const kept = p.condition && src.conditions.find(c => c.id === p.condition.id);
        if (kept) {
            point.c = [p.condition.id, p.condition.minValue];
            if (!own?.conditions?.some(c => c.id === p.condition.id)) conditions[p.condition.id] = { id: p.condition.id, name: kept.name, boot: kept.bootValue, change: kept.onChange,
                events: src.clockEvents.filter(e => e.condition === p.condition.id && e.enabled).map(e => [e.hour, e.minute, e.periodMinutes, e.setsValue]) };
        }
        if (p.varianceSeconds) point.v = p.varianceSeconds;
        if (p.grid) {
            const walk = (stops.get(src.zone.id) ?? []).filter(s => s.gridid === p.grid).sort((a, b) => a.number - b.number), grid = grids.get(src.zone.id)?.find(r => r.id === p.grid);
            if (own?.grids[p.grid] || quests?.grids[p.grid]) point.grid = p.grid;
            else if (walk.length) {
                point.grid = p.grid;
                routes[p.grid] ??= { t: grid?.type ?? 0, p: grid?.type2 ?? 0, w: walk.map(s => [round(s.x), round(s.y), round(s.z), s.heading < 0 ? -1 : round(s.heading * 2), s.pause, ...(s.centerpoint ? [1] : [])]) };
            }
        }
        points.push(point);
        places++;
        if (process.argv[3]) console.log(zone, id, late.map(x => `${npcs.get(x.npc).name} ${x.era}`).join(', '), p.condition ? JSON.stringify(conditions[p.condition.id] ?? p.condition) : '', off ? 'switched off' : '');
    }
    if (points.length || Object.keys(joins).length) zones[zone] = { types, groups, grids: routes, points, joins, ...(Object.keys(conditions).length ? { conditions: Object.values(conditions) } : {}) };
}
for (const id of came) { const more = laterDrops(id, book.expansionOf([...populations.keys()].find(z => book.load(z).zone.id === Math.floor(id / 1000)))); if (more.length) loot[id] = more; }

// Two things that a quest wants and that only Project Quarm's database brings: https://github.com/SecretsOTheP/EQMacEmu.
loot[117030] = [...(loot[117030] ?? []), [2, 1, 100, 0, [[27263, 25, 1, 1]]]];
(zones.iceclad ??= { types: {}, groups: {}, grids: {}, points: [], joins: {} }).ground = [{ i: 27262, n: 5, box: [-2156, -1884, 5069, 5259], z: 71, s: 5 }];

const lines = o => '{\n' + Object.entries(o).map(([k, v]) => JSON.stringify(k) + ':' + JSON.stringify(v)).join(',\n') + '\n}';
const out = `{"source":"TAKP alkabor_2026-11-18",\n"loot":${lines(loot)},\n"zones":${lines(zones)}}\n`;
JSON.parse(out);
fs.writeFileSync(path.join(CONTENT, 'QuestSupply.json'), out);
console.log(`${wanted.size} wanted items, ${Object.keys(loot).length} creatures drop more later, ${came.size} creatures come later to ${places} new places in ${Object.keys(zones).length} zones, no model for races ${[...creature.missing]}`);
