// Fills the empty stretches of a Kunark zone with creatures from the ProjectEQ export.
//
// The TAKP database leaves whole stretches of some zones without anyone, such as the land east of the Lake of Ill Omen, where
// it only holds roamers that are switched off. ProjectEQ, a later database, has creatures there. This takes over those of
// them that stand or walk where our own data has far fewer, and only if TAKP has the same creature in the zone and in its
// time: the level, spells, loot and faction stay TAKP's. Merchants, guards and creatures with a name of their own never come
// from here. See "Gaps in Kunark" in docs/reference/later-zones.md.
const fs = require('node:fs'), path = require('node:path');
const ZONES = path.join(__dirname, '../docs/research/zone-populations/zones');
/** Added points and groups are numbered from here on, plus the ProjectEQ number, and added routes from FIRST_GRID on. */
const FIRST = 90_000_000, FIRST_GRID = 10_000;
/** How far one creature counts as company for a place, in EverQuest units. Heights count double, for floors and caves. */
const REACH = 300;
/** Below this share of ProjectEQ's crowd a place is empty, and the same for one race alone. */
const EMPTY = .6, RACE_EMPTY = .5;

const plain = n => String(n).toLowerCase().replace(/^(an?|the) /, '').replace(/[^a-z]+/g, ' ').trim();
const inside = (box, z) => { const at = []; for (let i = .5; i < 6; i++) for (let j = .5; j < 6; j++) at.push([box.minX + (box.maxX - box.minX) * i / 6, box.minY + (box.maxY - box.minY) * j / 6, z]); return at; };
const thin = (list, most = 24) => list.length <= most ? list : Array.from({ length: most }, (_, i) => list[Math.floor(i * list.length / most)]);

/** The crowd around a place, all together and by race. */
class Crowd {
    constructor() { this.cells = new Map(); }
    static key(x, y) { return Math.floor(x / (REACH * 3)) * 10007 + Math.floor(y / (REACH * 3)); }
    add(places, races) { for (const p of places) { const k = Crowd.key(p[0], p[1]); (this.cells.get(k) ?? this.cells.set(k, []).get(k)).push([p, 1 / places.length, races]); } }
    at([x, y, z], races) {
        let all = 0, same = 0;
        for (const dx of [-1, 0, 1]) for (const dy of [-1, 0, 1])
            for (const [p, share, theirs] of this.cells.get(Crowd.key(x + dx * REACH * 3, y + dy * REACH * 3)) ?? []) {
                const d = ((p[0] - x) ** 2 + (p[1] - y) ** 2 + (2 * (p[2] - z)) ** 2) / (REACH * REACH);
                if (d > 9) continue;
                const near = share * Math.exp(-d / 2);
                all += near;
                for (const [race, part] of races) same += near * Math.min(part, theirs.get(race) ?? 0);
            }
        return [all, same];
    }
}

/** The point on ground that is not too steep, or in water. It may move a few steps for that. Null where there is none. */
function standing(point, floorAt) {
    const ground = (x, y, z) => {
        let floor = floorAt(x, y, z);
        // Many are listed in the air. They stand on the ground below.
        for (let down = 8; floor.supportZ == null && floor.medium === 'air' && down <= 80; down += 8) floor = floorAt(x, y, z - down);
        return floor;
    };
    const { x, y, z } = point.server;
    for (let far = 0; far <= 60; far += 15)
        for (let turn = 0; turn < (far ? 8 : 1); turn++) {
            const at = { x: x + far * Math.cos(turn * Math.PI / 4), y: y + far * Math.sin(turn * Math.PI / 4), z }, floor = ground(at.x, at.y, z);
            const level = floor.supportZ != null && [[6, 0], [-6, 0], [0, 6], [0, -6]].every(([dx, dy]) => floorAt(at.x + dx, at.y + dy, floor.supportZ + 3).supportZ != null);
            if (level || !far && /water/.test(floor.medium)) return { ...point, server: level && far ? { ...at, z: floor.supportZ + 3 } : point.server, floor };
        }
    return null;
}

/**
 * @param src the zone as zone-research.cjs reads it. Points, groups and creatures are added to it
 * @param inEra whether an entry or a point belongs to the zone's time
 * @param waypointsOf the places of a TAKP route
 * @param floorAt the ground at a place, as in the points of src
 * @returns the added routes as they go into the population file, by number
 */
module.exports = function fill(zone, src, inEra, waypointsOf, floorAt) {
    const file = path.join(ZONES, zone, 'peq.json'), grids = {};
    if (!fs.existsSync(file)) return grids;
    const peq = JSON.parse(fs.readFileSync(file, 'utf8'));
    const groups = new Map(src.groups.map(g => [g.id, g])), known = new Map();
    // Creatures that a later expansion brings are marked at their points, not always in their group.
    const present = new Set(src.points.filter(p => inEra(p.era)).map(p => p.group));
    for (const g of src.groups) for (const e of present.has(g.id) ? g.entries : []) {
        const t = src.npcTypes[e.npc];
        if (!inEra(e.era) || !t.render || !['mob', 'animal'].includes(t.kind)) continue;
        const list = known.get(plain(t.name)) ?? known.set(plain(t.name), []).get(plain(t.name));
        if (!list.includes(t)) list.push(t);
    }
    const racesOf = entries => {
        const total = entries.reduce((sum, e) => sum + e.rawWeight, 0), races = new Map();
        for (const e of entries) races.set(src.npcTypes[e.npc].race, (races.get(src.npcTypes[e.npc].race) ?? 0) + e.rawWeight / total);
        return races;
    };

    const ours = new Crowd(), theirs = new Crowd(), candidates = [];
    for (const p of src.points) {
        const g = groups.get(p.group), entries = g.entries.filter(e => inEra(e.era) && !e.zeroWeight);
        if (!p.enabled || !inEra(p.era) || !entries.length) continue;
        const way = p.grid ? waypointsOf(p.grid) : [];
        ours.add(way.length > 1 ? thin(way) : g.roamBox ? inside(g.roamBox, p.server.z) : [[p.server.x, p.server.y, p.server.z]], racesOf(entries));
    }
    const peqGroups = new Map(peq.groups.map(g => [g.id, g])), peqGrids = new Map(peq.grids.map(g => [g.id, g]));
    for (const point of peq.points) {
        const p = standing(point, floorAt);
        if (!p) continue;
        const all = peqGroups.get(p.group).entries.filter(e => !e.zeroWeight), entries = [];
        for (const e of all) {
            const t = peq.npcTypes[e.npc], same = known.get(plain(t.name)) ?? [];
            const best = [...same].sort((a, b) => (a.race !== t.race) - (b.race !== t.race) || Math.abs(a.level - t.level) - Math.abs(b.level - t.level) || a.id - b.id)[0];
            if (best) entries.push({ npc: best.id, rawWeight: e.rawWeight, zeroWeight: false, hours: e.hours, era: {} });
        }
        const weight = list => list.reduce((sum, e) => sum + e.rawWeight, 0);
        if (!entries.length || weight(entries) < weight(all) / 2) continue;
        const grid = p.grid ? peqGrids.get(p.grid) : null, home = [p.server.x, p.server.y, p.server.z];
        const way = grid?.waypoints.length > 1 ? grid.waypoints : null, places = way ? thin(way) : [home], races = racesOf(entries);
        theirs.add(places, races);
        candidates.push({ p, entries, races, places, grid: way ? grid : null });
    }
    const isEmpty = c => {
        let empty = 0;
        for (const at of c.places) {
            const [all, same] = theirs.at(at, c.races), [ourAll, ourSame] = ours.at(at, c.races);
            if (ourAll < EMPTY * all || ourSame < RACE_EMPTY * same && ourAll < all) empty++;
        }
        return empty / c.places.length;
    };
    // The emptiest first, because each newcomer makes its surroundings less empty.
    for (const c of candidates.map(c => ({ ...c, empty: isEmpty(c) })).sort((a, b) => b.empty - a.empty || Number(a.p.id.slice(4)) - Number(b.p.id.slice(4)))) {
        // Both databases can have it on the same spot, where a race of few looks missing.
        const names = new Set(c.entries.map(e => plain(src.npcTypes[e.npc].name))), twin = src.points.some(o => o.enabled && inEra(o.era)
            && Math.hypot(o.server.x - c.p.server.x, o.server.y - c.p.server.y, o.server.z - c.p.server.z) < 25 && groups.get(o.group)?.entries.some(e => names.has(plain(src.npcTypes[e.npc].name))));
        if (twin || isEmpty(c) <= .5) continue;
        ours.add(c.places, c.races);
        const { p, entries, grid } = c, id = FIRST + Number(p.id.slice(4));
        src.groups.push({ id: 'takp:g' + id, spawnLimit: null, startsAtRandomWaypoint: false, despawnSeconds: null, entries, roamBox: null });
        // A few of its timers are seconds, for tests or events of that server.
        src.points.push({ ...p, id: 'takp:' + id, group: 'takp:g' + id, respawnSeconds: p.respawnSeconds < 120 ? 640 : p.respawnSeconds, grid: grid ? FIRST_GRID + grid.id : null, enabled: true, condition: null, era: {} });
        if (!grid) continue;
        // The export does not say how a route is walked. One that ends where it began goes round, the others go back and forth.
        const w = grid.waypoints, ends = Math.hypot(w[0][0] - w.at(-1)[0], w[0][1] - w.at(-1)[1]);
        grids[FIRST_GRID + grid.id] = { t: ends < 60 ? 0 : 3, p: 0, w: w.map(([x, y, z, heading, pause]) => [...[x, y, z].map(v => Math.round(v * 100) / 100), heading == null || heading < 0 ? -1 : Math.round(heading * 100) / 100, pause ?? 0]) };
    }
    return grids;
};
