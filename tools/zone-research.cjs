// The spawn data of every zone up to Planes of Power, in one shape for all importers.
//
// The zones of March 2000 come from docs/research/zone-populations, where they were reviewed. Those of the later expansions
// have no research file of their own: the same fields are read straight from the TAKP database, and each zone is taken as
// it was when its own expansion was the newest. See docs/reference/zone-populations.md.
const fs = require('node:fs'), path = require('node:path');
const ZONES = path.join(__dirname, '../docs/research/zone-populations/zones'), QUESTS = path.join(__dirname, '../Quests');
/** The tables load() needs, as arrays of rows. */
const TABLES = ['zone', 'spawn2', 'spawngroup', 'spawnentry', 'spawn_conditions', 'spawn_events', 'npc_types'];
const LAST_EXPANSION = 4;
// The Hole opened with Kunark, but its creatures are those of the old world and were already reviewed with it.
const REVIEWED = new Set(['hole']);

const by = (rows, key) => { const m = new Map(); for (const r of rows) (m.get(r[key]) ?? m.set(r[key], []).get(r[key])).push(r); return m; };
const clean = s => String(s ?? '').replace(/_/g, ' ').replace(/^#+/, '').replace(/\d+$/, '').trim();
const round = v => v == null ? null : Math.round(v * 100) / 100;
/** Whether a row of the database belongs to the time of an expansion: 0 classic, 1 Kunark, 2 Velious, 3 Luclin, 4 Planes of Power. */
const inExpansion = (min, max, expansion) => (min ?? -1) <= expansion && ((max ?? -1) < 0 || max >= expansion);

const ANIMAL = /\b(wol(f|ves)|bears?|cub|lion(ess)?|rats?|snakes?|spiders?|spiderling|bats?|beetles?|elephants?|alligators?|crocodiles?|piranha|sharks?|fish|puma|tiger|panther|leopard|scorpions?|wasps?|moccasin|python|asp|adder|eel|barracuda|gorilla|boar|deer|caiman|widow|tarantula|swordfish|calf|crab|armadillo|rattlesnake|mosquito|koalindl)\b/i;
const GUARD = /^(guard|sentry|captain|lieutenant|sentinel|sergeant|deputy|commander|watchman|royal guard)\b|\bguard$/i;
const isProper = n => /^[A-Z]/.test(n) && !/^(A|An|The) [a-z]/.test(n);
// Body types 11, 60, 66 and 67 cannot be targeted. The database uses them for triggers, timers and stage props.
const UNSEEN = new Set([11, 60, 66, 67]);
function kindOf(n, name, talks) {
    if (n.race === 240 || n.race === 127 && (UNSEEN.has(n.bodytype) || !n.size) || !/[a-z]/i.test(name)) return 'invisibleTrigger';
    if (n.race === 127 && !isProper(name)) return 'mob';
    if (n.class === 41) return 'merchant';
    if (n.class === 40) return 'banker';
    if (n.class >= 20 && n.class <= 35) return 'trainer';
    if (GUARD.test(name)) return 'guard';
    if (/\b(pet|familiar)\b/i.test(name)) return 'pet';
    if (talks && isProper(name)) return 'questNpc';
    if (ANIMAL.test(name) && !isProper(name)) return 'animal';
    return isProper(name) ? 'named' : 'mob';
}

/** @param tables an object of row arrays, or a function that returns the rows of one of TABLES */
module.exports = function open(tables) {
    const read = typeof tables === 'function' ? tables : name => tables[name];
    const zoneRows = read('zone').filter(z => z.expansion >= 1 && z.expansion <= LAST_EXPANSION && !REVIEWED.has(z.short_name));
    const later = new Map(zoneRows.map(z => [z.short_name, z]));
    const expansionOf = zone => later.get(zone)?.expansion ?? 0;
    let rows;
    const db = () => rows ??= {
        points: by(read('spawn2'), 'zone'), groups: new Map(read('spawngroup').map(g => [g.id, g])), entries: by(read('spawnentry'), 'spawngroupID'),
        npcs: new Map(read('npc_types').map(n => [n.id, n])), conditions: by(read('spawn_conditions'), 'zone'), events: by(read('spawn_events'), 'zone'),
    };
    /** Names of creatures whose quest script answers to words or items. */
    const talkers = zone => {
        const folder = path.join(QUESTS, zone);
        return new Set(!fs.existsSync(folder) ? [] : fs.readdirSync(folder).filter(f => f.endsWith('.lua'))
            .filter(f => /event_(say|trade)/i.test(fs.readFileSync(path.join(folder, f), 'latin1'))).map(f => clean(f.slice(0, -4)).toLowerCase()));
    };
    const era = r => ({ minExpansion: r.min_expansion ?? -1, maxExpansion: r.max_expansion ?? -1, requiresFlag: r.content_flags || null, disabledByFlag: r.content_flags_disabled || null });
    /** @param floorAt optional: (x, y, z) => {supportZ, medium} */
    function build(zone, floorAt) {
        const d = db(), z = later.get(zone), points = d.points.get(zone) ?? [], talk = talkers(zone), npcTypes = {}, groups = [];
        for (const id of new Set(points.map(p => p.spawngroupID))) {
            const g = d.groups.get(id), entries = [];
            for (const e of d.entries.get(id) ?? []) {
                const n = d.npcs.get(e.npcID);
                if (!n) continue;
                if (!npcTypes[n.id]) {
                    const name = clean(n.name), kind = kindOf(n, name, talk.has(name.toLowerCase()));
                    npcTypes[n.id] = { id: n.id, name, kind, render: kind !== 'invisibleTrigger', level: n.level, maxLevel: n.maxlevel || null, race: n.race, class: n.class, gender: n.gender, size: n.size, hp: n.hp, spawnLimit: n.spawn_limit ?? null };
                }
                entries.push({ npc: n.id, rawWeight: e.chance, zeroWeight: e.chance === 0, hours: e.mintime || e.maxtime ? [e.mintime, e.maxtime] : null, era: era(e) });
            }
            const box = g && (g.max_x || g.min_x || g.max_y || g.min_y);
            groups.push({ id: 'takp:g' + id, spawnLimit: g?.spawn_limit || null, startsAtRandomWaypoint: !!g?.wp_spawns, despawnSeconds: g?.despawn ? g.despawn_timer : null, entries,
                roamBox: box ? { minX: g.min_x, maxX: g.max_x, minY: g.min_y, maxY: g.max_y, delayMs: g.delay, minDelayMs: g.mindelay } : null });
        }
        return {
            zone: { short: zone, name: z.long_name, id: z.zoneidnumber }, npcTypes, groups,
            points: points.map(p => ({
                id: 'takp:' + p.id, group: 'takp:g' + p.spawngroupID, server: { x: round(p.x), y: round(p.y), z: round(p.z) }, heading: { value: round(p.heading), unitsPerTurn: 256 },
                respawnSeconds: p.respawntime, varianceSeconds: p.variance, grid: p.pathgrid || null, floor: floorAt?.(p.x, p.y, p.z) ?? null, enabled: !!p.enabled,
                condition: p._condition ? { id: p._condition, minValue: p.cond_value } : null, era: era(p),
            })),
            conditions: (d.conditions.get(zone) ?? []).map(c => ({ id: c.id, name: c.name, bootValue: c.value, onChange: c.onchange })),
            clockEvents: (d.events.get(zone) ?? []).map(e => ({ condition: e.cond_id, name: e.name, hour: e.next_hour, minute: e.next_minute, periodMinutes: e.period, setsValue: e.argument, enabled: !!e.enabled })),
        };
    }
    return {
        classic: fs.readdirSync(ZONES).filter(zone => !later.has(zone)).sort(),
        later: [...later.keys()].sort((a, b) => expansionOf(a) - expansionOf(b) || (a < b ? -1 : 1)),
        expansionOf,
        load: (zone, floorAt) => later.has(zone) ? build(zone, floorAt) : JSON.parse(fs.readFileSync(path.join(ZONES, zone, 'takp.json'), 'utf8')),
    };
};
/**
 * Whether a creature of a later zone is a raid boss. The database marks none, so a name of its own and far more hit points
 * than the others of its time decide. The armies of Cabilis are strong too, but only guards.
 */
const BOSS_HP = [Infinity, 32000, 95000, 150000, 250000], NO_BOSS = /^(an?|the pli|pli|eom|zun) |^(trooper|crusader|warlord|scout|tracker) /i;
const isBoss = (n, expansion) => n.hp >= BOSS_HP[expansion] && n.hp < 9e6 && isProper(clean(n.name)) && !NO_BOSS.test(clean(n.name)) && !UNSEEN.has(n.bodytype);
Object.assign(module.exports, { TABLES, inExpansion, isBoss, LAST_EXPANSION });
