// Builds zones/<short>/{takp,peq,rares}.json and README.md from parsed dumps. Hand-written files are never touched.
// node build-zones.cjs <workdir> zone [zone...]   workdir holds db/tak, db/quarm, peq/, takquests/, quests/, web/
const fs = require('node:fs'), path = require('node:path'); const Mesh = require('./mesh.cjs');
const W = process.argv[2], OUT = path.join(__dirname, '..', 'zones');
const ASSETS = process.env.CAMPCHECK_EQ_ASSETS || path.join(process.env.APPDATA || '', 'CampCheck', 'eq-assets');
const META = new Map(fs.readFileSync(path.join(__dirname, 'zones.tsv'), 'utf8').trim().split(/\r?\n/).map(l => { const [short, long, atlas, eql] = l.split('|'); return [short, { long, atlas, eql }]; }));
const POST = JSON.parse(fs.readFileSync(path.join(__dirname, 'era.json'), 'utf8'));
const read = p => fs.existsSync(p) ? fs.readFileSync(p, 'utf8') : null, json = p => { const t = read(p); return t && JSON.parse(t); };
function table(db, t) { const d = json(path.join(W, 'db', db, t + '.json')); return d ? d.rows.map(r => Object.fromEntries(d.cols.map((c, i) => [c, r[i]]))) : []; }
const by = (a, f) => { const m = new Map(); for (const x of a) { const k = f(x); (m.get(k) || m.set(k, []).get(k)).push(x); } return m; };
const T = { npc: new Map(table('tak', 'npc_types').map(n => [n.id, n])), entries: by(table('tak', 'spawnentry'), e => e.spawngroupID), group: new Map(table('tak', 'spawngroup').map(g => [g.id, g])),
  points: by(table('tak', 'spawn2'), s => s.zone), grids: by(table('tak', 'grid'), g => g.zoneid), way: by(table('tak', 'grid_entries'), g => g.zoneid), zone: new Map(table('tak', 'zone').map(z => [z.short_name, z])),
  cond: by(table('tak', 'spawn_conditions'), c => c.zone), ev: by(table('tak', 'spawn_events'), c => c.zone) };
const Q = new Map(table('quarm', 'spawn2').map(s => [s.id, s]));
const clean = s => String(s ?? '').replace(/_/g, ' ').replace(/^#+/, '').replace(/\d+$/, '').trim();
const WANDER = ['circular', 'random10', 'random', 'patrol', 'oneWayRepop', 'random5LoS', 'oneWayDepop', 'centerPoint', 'randomCenterPoint', 'randomPath'];
const RETURN = { circular: 'after the last waypoint it goes to the first', patrol: 'reverses at each end', oneWayRepop: 'despawns at the end and starts its respawn timer', oneWayDepop: 'despawns at the end', random10: 'picks one of the 10 nearest waypoints', random: 'picks any other waypoint', random5LoS: 'picks one of the 5 nearest visible waypoints', centerPoint: 'alternates between waypoint 1 and a random waypoint', randomCenterPoint: 'alternates between centre-flagged and other waypoints', randomPath: 'picks a random waypoint and follows the list to it' };
const PAUSE = ['randomHalf', 'full', 'randomFull'];
const ANIMAL = /\b(wol(f|ves)|bears?|cub|lion(ess)?|rats?|snakes?|spiders?|spiderling|bats?|beetles?|elephants?|alligators?|crocodiles?|piranha|sharks?|fish|puma|tiger|panther|leopard|scorpions?|wasps?|moccasin|python|asp|adder|eel|barracuda|gorilla|boar|deer|caiman|widow|tarantula|swordfish|calf|crab|armadillo|rattlesnake|mosquito|koalindl)\b/i;
const GUARD = /^(guard|sentry|captain|lieutenant|sentinel|sergeant|deputy|commander|watchman|royal guard)\b|\bguard$/i;
const isProper = n => /^[A-Z]/.test(n) && !/^(A|An|The) [a-z]/.test(n);
function scripts(zone) {
  const out = [];
  for (const [src, dir] of [['takp-quests', 'takquests'], ['peq-quests', 'quests']]) {
    const d = path.join(W, dir, zone); if (!fs.existsSync(d)) continue;
    for (const f of fs.readdirSync(d)) { if (!/\.(lua|pl)$/.test(f)) continue; const t = fs.readFileSync(path.join(d, f), 'latin1');
      const spawns = []; t.split('\n').forEach((l, i) => { if (/^\s*(--|#)/.test(l)) return; for (const m of l.matchAll(/(unique_spawn|spawn2)\s*\(([^)]*)\)/g)) { const a = m[2].split(',').map(s => s.replace(/\s+/g, ' ').trim()); const num = s => /^-?[\d.]+$/.test(s ?? '') ? +s : null; spawns.push({ call: m[1], npcTypeId: num(a[0]), grid: num(a[1]), x: num(a[3]), y: num(a[4]), z: num(a[5]), heading: num(a[6]), line: i + 1 }); } });
      const h = k => k.test(t);
      out.push({ source: src, file: `${zone}/${f}`, npcName: clean(f.replace(/\.(lua|pl)$/, '')), say: h(/event_say|EVENT_SAY/), trade: h(/event_trade|EVENT_ITEM/), death: h(/event_death|EVENT_DEATH/), timer: h(/event_timer|EVENT_TIMER/), signal: h(/event_signal|EVENT_SIGNAL/), spawns }); }
  }
  return out;
}
function kindOf(n, name, talk) {
  if (n.race === 240 || (n.race === 127 && ([11, 60, 66, 67].includes(n.bodytype ?? n.body) || !n.size))) return ['invisibleTrigger', `race ${n.race}, body type ${n.bodytype ?? n.body}`];
  if (n.race === 127 && !isProper(name)) return ['mob', 'visible-equipment invisible man, race 127'];
  if (n.class === 41) return ['merchant', 'class 41']; if (n.class === 40) return ['banker', 'class 40'];
  if (n.class >= 20 && n.class <= 35) return ['trainer', 'class ' + n.class];
  if (GUARD.test(name)) return ['guard', 'name'];
  if (/\b(pet|familiar)\b/i.test(name)) return ['pet', 'name'];
  if (talk && isProper(name)) return ['questNpc', 'dialogue or trade script'];
  if (ANIMAL.test(name) && !isProper(name)) return ['animal', 'name'];
  return isProper(name) ? ['named', 'proper name'] : ['mob', 'default'];
}
const eraOf = r => { const lo = r.min_expansion ?? -1, hi = r.max_expansion ?? -1, f = r.content_flags || null, d = r.content_flags_disabled || null;
  return { minExpansion: lo, maxExpansion: hi, requiresFlag: f, disabledByFlag: d, classicEligible: FLIPPED.has(currentZone) && (f === 'OldPlane_Hate_Sky' || d === 'OldPlane_Hate_Sky') ? lo <= 0 && d === 'OldPlane_Hate_Sky' : lo > 0 || LATER.has(f) || CLASSIC.has(d) ? false : f && !CLASSIC.has(f) ? null : true }; };
// In these zones the OldPlane_Hate_Sky flag separates Splitpaw before and after the patch of 2000-04-10. Entries it switches OFF are the launch version (see zones/paw/research.md).
const FLIPPED = new Set(['paw', 'southkarana']); let currentZone = null;
// Flag meanings are inferred from their names and use: the first set describes the classic state, the second later patches.
const CLASSIC = new Set(['Classic_OldWorldDrops', 'OldPlane_Hate_Sky', 'OldPlane_Fear', 'May1999']), LATER = new Set(['Sept2000', 'June2001']);
const round = v => v == null ? null : Math.round(v * 100) / 100;
function groupView(entries) {
  const sum = entries.reduce((a, e) => a + e.rawWeight, 0); for (const e of entries) e.sharePct = sum ? round(100 * e.rawWeight / sum) : null;
  if (entries.some(e => e.era)) { const c = entries.filter(e => e.era.classicEligible !== false), s = c.reduce((a, e) => a + e.rawWeight, 0); for (const e of entries) e.classicSharePct = e.hours ? null : e.era.classicEligible === false ? 0 : s ? round(100 * e.rawWeight / s) : null; }
  return { weightSum: sum, weightNote: sum === 100 ? null : `raw weights total ${sum}; the server rolls relative to the eligible total, so this is not a no-spawn chance` };
}
const TIMERS = JSON.parse(fs.readFileSync(path.join(__dirname, 'wiki-timers.json'), 'utf8'));
function build(zone) { currentZone = zone;
  const meta = META.get(zone), z = T.zone.get(zone); if (!meta || !z) throw Error('Unknown zone ' + zone);
  const dir = path.join(OUT, zone); fs.mkdirSync(dir, { recursive: true });
  const cur = json(path.join(dir, 'curated.json')) || {}; const scr = scripts(zone), talk = new Set(scr.filter(s => s.say || s.trade).map(s => s.npcName.toLowerCase()));
  const mesh = Mesh.load(ASSETS, zone), raw = T.points.get(zone) || [], peq = json(path.join(W, 'peq', zone + '.json'));
  const conv = mesh ? Mesh.testConventions(mesh, raw) : [], best = conv[0], second = conv[1];
  const verified = !!best && best.tested > 9 && best.supported / best.tested >= 0.4 && (best.supported >= 2 * second.supported || (best.supported / best.tested >= 0.9 && best.supported - second.supported >= Math.max(10, 0.1 * best.tested)));
  const transform = { method: 'share of spawn points with a surface 10 below to 3 above the origin in the extracted collision mesh, for all 8 axis conventions', verified, best: best ? { sceneX: best.sceneX, sceneZ: best.sceneZ, supported: best.supported, tested: best.tested } : null, runnerUp: second ? { sceneX: second.sceneX, sceneZ: second.sceneZ, supported: second.supported } : null,
    recommendedGameMetres: verified ? `(${best.sceneX}, z, ${best.sceneZ}) * 0.3048` : null };
  const at = (x, y, zz) => { if (!verified) return null; const [a, b] = best.f(x, y), h = mesh.heights(a / 10, b / 10), s = Mesh.support(h, zz), below = h.filter(v => v <= zz + 3);
    return { supportZ: s, floorIndex: s === null ? null : h.indexOf(s), surfacesAtXY: h.slice(0, 12), covered: h.some(v => v > zz + 5 && v < zz + 200), medium: (mesh.region(a / 10, zz / 10, b / 10) || []).join('+') || 'air', nearestBelow: below.length ? below[below.length - 1] : null }; };
  const LM = json(path.join(dir, 'landmarks.json'))?.landmarks || [], handMarks = (cur.landmarks || []).map(l => ({ kind: 'place', source: 'curated.json', z: null, ...l })), places = [...handMarks, ...LM], exitsHere = LM.filter(l => l.kind === 'exit');
  const mark = (x, y, zz) => { let b = null; for (const l of places) { const flat = Math.hypot(l.x - x, l.y - y), dz = l.z == null ? 0 : Math.abs(l.z - zz); if (flat > l.radius || (l.kind !== 'exit' && zone !== 'airplane' && dz > 40)) continue; const rank = flat + dz + (l.kind === 'station' ? 30 : 0); if (!b || rank < b.rank) b = { rank, name: l.name, kind: l.kind, distance: Math.round(flat), basis: 'proximity' }; } if (b) delete b.rank; return b; };
  // +X is west and +Y is north
  const exitFrom = (x, y) => { let b = null; for (const l of exitsHere) { const d = Math.hypot(l.x - x, l.y - y); if (!b || d < b.distance) b = { name: l.name, distance: Math.round(d), direction: d < 20 ? null : ['N', 'NW', 'W', 'SW', 'S', 'SE', 'E', 'NE'][Math.round(((Math.atan2(x - l.x, y - l.y) * 180 / Math.PI + 360) % 360) / 45) % 8] }; } return b; };
  const npcRow = (id, n) => { const name = clean(n.name), [kind, basis] = kindOf(n, name, talk.has(name.toLowerCase())); return { id, name, rawName: n.name, lastName: clean(n.lastname ?? n.last) || null, kind, kindBasis: basis, render: kind !== 'invisibleTrigger', level: n.level, maxLevel: n.maxlevel || null, race: n.race, class: n.class, gender: n.gender, size: n.size, bodyType: n.bodytype ?? n.body, merchantId: n.merchant_id ?? n.merchant ?? 0, hp: n.hp, walkSpeed: n.walkspeed ?? null, runSpeed: n.runspeed ?? n.run ?? null, aggroRadius: n.aggroradius ?? n.aggro ?? null, spawnLimit: n.spawn_limit ?? null, rareFlag: n.rare_spawn == null ? null : !!n.rare_spawn, scripted: talk.has(name.toLowerCase()) }; };
  const point = (id, g, s, grid, extra) => ({ id, group: g, server: { x: round(s.x), y: round(s.y), z: round(s.z) }, loc: [round(s.y), round(s.x), round(s.z)], heading: { value: round(s.h), unitsPerTurn: extra.units }, respawnSeconds: s.r, varianceSeconds: s.v, grid: grid || null, landmark: mark(s.x, s.y, s.z), nearestExit: exitFrom(s.x, s.y), floor: at(s.x, s.y, s.z), ...extra.rest });
  function gridRow(id, m, pts) {
    const type = m ? WANDER[m.type] ?? `unknown ${m.type}` : null; let max = 0, miss = [];
    pts.forEach((p, i) => { if (i) max = Math.max(max, Math.hypot(p[0] - pts[i-1][0], p[1] - pts[i-1][1])); if (verified && at(p[0], p[1], p[2]).supportZ === null) miss.push(i + 1); });
    const gap = pts.length > 1 ? Math.hypot(pts[0][0] - pts.at(-1)[0], pts[0][1] - pts.at(-1)[1]) : 0;
    return { id, wanderType: type, wanderTypeRaw: m?.type ?? null, returnBehavior: RETURN[type] ?? null, pauseType: m ? PAUSE[m.type2] ?? null : null, endToStartDistance: Math.round(gap), longestLeg: Math.round(max), unsupportedWaypoints: verified ? miss : null, waypoints: pts };
  }
  const issues = [], add = (code, ref, detail) => issues.push({ code, ref, detail });
  const base = ds => ({ schemaVersion: 1, dataset: ds, zone: { short: zone, name: meta.long, id: z.zoneidnumber, era: POST[zone]?.era ?? 'launch-antonica-odus-faydwer', eraConfidence: POST[zone]?.confidence ?? 'medium' }, units: { position: 'EQ units, server X/Y/Z', loc: '/loc order Y, X, Z', heading: 'value of unitsPerTurn', time: 'seconds' }, transform });
  // TAKP
  const npcs = {}, groups = [], points = [], used = new Set();
  for (const s of raw) used.add(s.spawngroupID);
  const pt = by(raw, s => s.spawngroupID);
  for (const g of used) { const G = T.group.get(g), es = (T.entries.get(g) || []).map(e => { const n = T.npc.get(e.npcID); if (!n) { add('missingNpc', 'takp:g' + g, 'npc type ' + e.npcID); return null; } npcs[e.npcID] ??= npcRow(e.npcID, n); return { npc: e.npcID, name: npcs[e.npcID].name, rawWeight: e.chance, sharePct: null, zeroWeight: e.chance === 0, hours: e.mintime || e.maxtime ? [e.mintime, e.maxtime] : null, era: eraOf(e) }; }).filter(Boolean);
    if (!G) add('missingGroup', 'takp:g' + g, 'no spawngroup row'); const v = groupView(es); if (v.weightSum !== 100 && !es.some(e => e.hours)) add('weightSum', 'takp:g' + g, 'raw weights total ' + v.weightSum);
    const hasBox = G && (G.max_x || G.min_x || G.max_y || G.min_y); const lim = G?.spawn_limit || 0, np = pt.get(g).length;
    groups.push({ id: 'takp:g' + g, name: G?.name ?? null, spawnLimit: lim || null, pointCount: np, pool: lim && lim < np ? 'linked: at most ' + lim + ' alive across ' + np + ' points' : G?.rand_spawns ? 'random placement: ' + G.rand_spawns + ' alive in box' : null, roamBox: hasBox ? { minX: G.min_x, maxX: G.max_x, minY: G.min_y, maxY: G.max_y, delayMs: G.delay, minDelayMs: G.mindelay } : null, randomSpawns: G?.rand_spawns || null, randomRespawnSeconds: G?.rand_spawns ? G.rand_respawntime : null, despawnMode: G?.despawn || null, despawnSeconds: G?.despawn ? G.despawn_timer : null, startsAtRandomWaypoint: !!G?.wp_spawns, ...v, entries: es }); }
  const cond = new Map((T.cond.get(zone) || []).map(c => [c.id, c]));
  for (const s of raw) { const q = Q.get(s.id), e = eraOf(s), qe = q && q.zone === zone ? eraOf(q) : null; const diff = qe && (JSON.stringify(qe) !== JSON.stringify(e) || q.respawntime !== s.respawntime) ? { ...qe, respawnSeconds: q.respawntime } : null;
    points.push(point('takp:' + s.id, 'takp:g' + s.spawngroupID, { x: s.x, y: s.y, z: s.z, h: s.heading, r: s.respawntime, v: s.variance }, s.pathgrid, { units: 256, rest: { enabled: !!s.enabled, condition: s._condition ? { id: s._condition, minValue: s.cond_value, name: cond.get(s._condition)?.name ?? null } : null, era: e, quarmDiffers: diff } })); }
  const mg = new Map((T.grids.get(z.zoneidnumber) || []).map(g => [g.id, g])), wy = by((T.way.get(z.zoneidnumber) || []), w => w.gridid); const grids = [];
  for (const g of new Set(raw.map(s => s.pathgrid).filter(Boolean))) { const w = (wy.get(g) || []).sort((a, b) => a.number - b.number); if (!w.length || !mg.get(g)) add('missingGrid', 'takp:grid ' + g, w.length ? 'waypoints without a grid row' : 'no waypoints'); if (w.length) grids.push(gridRow(g, mg.get(g), w.map(p => [round(p.x), round(p.y), round(p.z), p.heading, p.pause]))); }
  // PEQ
  const pn = {}, pg = [], pp = [], pgr = [];
  if (peq) { for (const [k, n] of Object.entries(peq.npcs)) pn[k] = npcRow(+k, n); for (const s of peq.spawns) { const es = s[8].map(([k, w]) => ({ npc: k, name: pn[k]?.name ?? null, rawWeight: w, sharePct: null, zeroWeight: w === 0, hours: null, era: null })); const v = groupView(es); if (v.weightSum !== 100) add('weightSum', 'peq:' + s[0], 'raw weights total ' + v.weightSum);
      pg.push({ id: 'peq:p' + s[0], name: null, spawnLimit: null, pointCount: 1, pool: null, roamBox: s[9] ? { distance: s[9][0], minX: s[9][1], maxX: s[9][2], minY: s[9][3], maxY: s[9][4], delayMs: s[9][5], minDelayMs: s[9][6] } : null, ...v, entries: es });
      pp.push(point('peq:' + s[0], 'peq:p' + s[0], { x: s[1], y: s[2], z: s[3], h: s[4], r: s[5], v: s[6] }, s[7], { units: 512, rest: {} })); if (s[7] && !peq.grids[s[7]]) add('missingGrid', 'peq:' + s[0], 'grid ' + s[7] + ' absent from export'); }
    for (const [k, w] of Object.entries(peq.grids)) pgr.push(gridRow(+k, null, w)); }
  // crosswalk, geometry and duplicate checks
  for (const p of points) { let b = null; for (const q of pp) { const d = Math.hypot(p.server.x - q.server.x, p.server.y - q.server.y); if (d < 5 && Math.abs(p.server.z - q.server.z) < 15 && (!b || d < b.d)) b = { d, id: q.id }; } p.samePlaceInPeq = b?.id ?? null; }
  const wild = (x, y, z) => Math.abs(x) > 20000 || Math.abs(y) > 20000 || Math.abs(z) > 5000;
  for (const p of [...points, ...pp]) if (wild(p.server.x, p.server.y, p.server.z)) add('impossibleCoordinate', p.id, JSON.stringify(p.server));
  for (const g of [...grids, ...pgr]) g.waypoints.forEach((w, i) => { if (wild(w[0], w[1], w[2])) add('impossibleWaypoint', 'grid ' + g.id, `waypoint ${i + 1}: ${w.slice(0, 3)}`); });
  const mx = verified ? 1 : 0; for (const [set, list] of [['takp', points], ['peq', pp]]) { const seen = new Set(), xy = new Map(); for (const p of list) { if (seen.has(p.id)) add('duplicateId', p.id, ''); seen.add(p.id); const k = [p.server.x, p.server.y, p.server.z, p.group].join(); if (xy.has(k)) add('duplicatePoint', p.id, 'same group and place as ' + xy.get(k)); else xy.set(k, p.id); if (mx && p.floor.supportZ === null && !p.floor.medium.includes('water')) add(p.floor.surfacesAtXY.length ? 'floorMismatch' : 'offMesh', p.id, `z ${p.server.z}, surfaces ${JSON.stringify(p.floor.surfacesAtXY)}`); } }
  for (const s of scr) for (const c of s.spawns) if (s.source === 'takp-quests' && c.npcTypeId && !T.npc.has(c.npcTypeId)) add('scriptNpcMissing', s.file, 'npc type ' + c.npcTypeId);
  // rares
  const gm = new Map(groups.map(g => [g.id, g])), modal = [...by(points, p => p.respawnSeconds)].sort((a, b) => b[1].length - a[1].length)[0]?.[0] ?? null;
  const ok = e => !e || e.classicEligible !== false; const live = g => { const n = points.filter(p => p.group === g.id && ok(p.era)).length; return g.spawnLimit ? Math.min(g.spawnLimit, n) : n; }, alive = groups.reduce((a, g) => a + live(g), 0);
  // Classic-eligible entries form the roll when the named is itself classic-eligible; otherwise every entry does.
  const pool = (g, ids) => g.entries.some(e => ids.has(e.npc) && ok(e.era)) ? g.entries.filter(e => ok(e.era)) : g.entries.filter(e => !g.entries.some(h => ids.has(h.npc) && ((h.era.requiresFlag && h.era.requiresFlag === e.era.disabledByFlag) || (h.era.disabledByFlag && h.era.disabledByFlag === e.era.requiresFlag))));
  const roll = (g, ids) => { const es = pool(g, ids), t = es.reduce((a, e) => a + e.rawWeight, 0), p = t && !es.some(e => e.hours) ? 100 * es.filter(e => ids.has(e.npc)).reduce((a, e) => a + e.rawWeight, 0) / t : null; return { rollBasis: es.length === g.entries.length ? 'all entries' : g.entries.some(e => ids.has(e.npc) && ok(e.era)) ? 'classic-eligible entries only' : 'entries that can share its content flag', chancePerEligibleRollPct: round(p), chancePerRandomKillPct: p === null ? null : round(p * live(g) / alive) }; };
  const rares = []; const where = new Map(); for (const g of groups) for (const e of g.entries) { const w = where.get(e.name) || where.set(e.name, { points: 0, shared: false, minShare: 101 }).get(e.name); w.points += g.pointCount; if (g.entries.length > 1) { w.shared = true; w.minShare = Math.min(w.minShare, e.sharePct ?? 101); } }
  // Article-named rares such as "a frenzied ghoul" have no proper name: a shared entry found at four points or fewer is a candidate.
  const few = n => ['mob', 'animal'].includes(n.kind) && where.get(n.name)?.shared && where.get(n.name).points <= 4 && where.get(n.name).minShare <= 50;
  const names = by(Object.values(npcs).filter(n => ['named', 'questNpc', 'guard'].includes(n.kind) || n.rareFlag || few(n)), n => n.name);
  for (const [name, vs] of names) { const ids = new Set(vs.map(v => v.id)), appear = [];
    for (const g of groups) { const hit = g.entries.filter(e => ids.has(e.npc)); if (!hit.length) continue; const ps = points.filter(p => p.group === g.id), w = hit.reduce((a, e) => a + e.rawWeight, 0);
      const cls = w === 0 ? 'zeroWeight' : g.spawnLimit && g.spawnLimit < g.pointCount ? 'linkedPool' : g.entries.length === hit.length ? 'fixed' : ps.some(p => p.grid) || g.roamBox ? 'roamingPlaceholder' : 'stationaryPlaceholder';
      appear.push({ class: cls, group: g.id, points: ps.map(p => p.id), spawnLimit: g.spawnLimit, qualifyingVariants: g.entries.map(e => ({ npc: e.npc, name: e.name, rawWeight: e.rawWeight, hours: e.hours, classicEligible: e.era.classicEligible })), ...roll(g, ids), respawnSeconds: [...new Set(ps.map(p => p.respawnSeconds))], varianceSeconds: [...new Set(ps.map(p => p.varianceSeconds))], grids: [...new Set(ps.map(p => p.grid).filter(Boolean))], classicEligible: ps.some(p => ok(p.era)) && hit.some(e => ok(e.era)) }); }
    const trig = scr.flatMap(s => s.spawns.filter(c => ids.has(c.npcTypeId)).map(c => ({ source: s.source, file: s.file, line: c.line, call: c.call, x: c.x, y: c.y, z: c.z, grid: c.grid })));
    const interesting = trig.length || vs.some(v => v.rareFlag) || appear.some(a => a.class !== 'fixed' || Math.min(...a.respawnSeconds) >= 2 * modal || (vs[0].kind === 'named')); if (!interesting) continue;
    rares.push({ name, npcTypes: [...ids], levels: [Math.min(...vs.map(v => v.level)), Math.max(...vs.map(v => Math.max(v.level, v.maxLevel || 0)))], emulatorRareFlag: vs.some(v => v.rareFlag), candidateBasis: few(vs[0]) ? 'shared entry at four points or fewer' : 'proper name or emulator flag', appearances: appear, triggeredBy: trig, status: 'emulator data only', confidence: 'low', curated: cur.rares?.[name] ?? null }); if (cur.rares?.[name]) Object.assign(rares.at(-1), { status: cur.rares[name].status, confidence: cur.rares[name].confidence }); }
  const trigOnly = scr.flatMap(s => s.spawns.map(c => ({ ...c, source: s.source, file: s.file, name: T.npc.get(c.npcTypeId) ? clean(T.npc.get(c.npcTypeId).name) : null })));
  // period rosters
  const strip = t => t.toLowerCase().replace(/[^a-z ]/g, ' ').replace(/ +/g, ' ').trim().replace(/^and /, '').replace(/wolves/, 'wolf').replace(/men$/, 'man').replace(/ies$/, 'y').replace(/^(an?|the) /, '').replace(/s$/, '').trim(); const roster = new Set([...Object.values(npcs), ...Object.values(pn)].map(n => strip(n.name)));
  function names2(file, re) { const t = read(file); if (!t) return null; const m = t.replace(/\n/g, ' ').match(re); return m ? m[1].split(',').map(s => s.trim()).filter(s => s && s.length < 45) : null; }
  const af = path.join(W, 'web/atlas', meta.atlas + '.src.txt'), ef = path.join(W, 'web/eql', zone + '.src.txt'), at0 = read(af), et = read(ef);
  const known = [...roster], hit = s => { const k = strip(s), w = k.split(' '); return roster.has(k) || known.some(r => r.includes(k) || (w.length > 1 && k.includes(r) && r.length > 5)); };
  const atlas = at0 ? { textDate: at0.match(/Text last updated: ?([\d/]+)/)?.[1] ?? null, mapDate: at0.match(/Map last updated: ?([\d/]+)/)?.[1] ?? null, maintainerUpdated: at0.match(/\n ?Updated: ([^\n]+)/)?.[1].trim() ?? null, types: names2(af, /Types of Monsters: (.*?) Notable/), notable: names2(af, /Notable NPC'?s: (.*?) Unique/) } : null;
  const eql = et ? { timer: et.replace(/\n/g, ' ').match(/Zone Spawn Timer\s*:\s*([\d:]+)/i)?.[1] ?? null, types: names2(ef, /Types of Monsters: (.*?) (?:Notable|Rare|Named|Unique)/), notable: names2(ef, /(?:Notable|Rare) NPCs?: (.*?) Unique/) } : null;
  const crossCheck = { eqAtlas: atlas && { url: 'https://eqatlas.ca/' + meta.atlas, ...atlas, unmatchedTypes: atlas.types?.filter(s => !hit(s)) ?? null, unmatchedNotable: atlas.notable?.filter(s => !hit(s)) ?? null }, eqlWiki: eql && { url: 'https://eqlwiki.com/' + meta.eql, zoneSpawnTimer: eql.timer, unmatchedNotable: eql.notable?.filter(s => !hit(s)) ?? null }, wikiTimerTable: TIMERS.timers[zone] ?? null, modalRespawnSeconds: modal };
  // evidence and derived rules for every rare
  const wl = (et || '').split('\n').map(s => s.trim());
  const inHours = (w, h) => !w || (w[0] <= w[1] ? h >= w[0] && h <= w[1] : h >= w[0] || h <= w[1]);
  function hourly(g, ids) { const es = pool(g, ids); if (!es.some(e => e.hours)) return null; const out = []; for (let h = 1; h <= 24; h++) { const el = es.filter(e => inHours(e.hours, h)), t = el.reduce((a, e) => a + e.rawWeight, 0), v = t ? round(100 * el.filter(e => ids.has(e.npc)).reduce((a, e) => a + e.rawWeight, 0) / t) : null, l = out.at(-1); if (l && l.pct === v) l.toHour = h; else out.push({ fromHour: h, toHour: h, pct: v }); } return out; }
  for (const n of rares) for (const a of n.appearances) { a.chanceByHour = hourly(gm.get(a.group), new Set(n.npcTypes)); if (a.chanceByHour?.length === 1) { const g = gm.get(a.group); a.chancePerEligibleRollPct = a.chanceByHour[0].pct; a.chancePerRandomKillPct = round(a.chanceByHour[0].pct * live(g) / alive); } }
  for (const n of rares) { const inAtlas = !!atlas?.notable?.some(s => strip(s) === strip(n.name)), obs = [];
    wl.forEach((s, i) => { if (s.toLowerCase() !== n.name.toLowerCase()) return; for (const t of wl.slice(i + 1, i + 7)) for (const m of t.matchAll(/(?:(\d+)% @ )?\((-?[\d.]+), *(-?[\d.]+)(?:, *-?[\d.]+)?\)/g)) obs.push({ loc: [+m[2], +m[3]], pct: m[1] ? +m[1] : null }); });
    n.evidence = { periodRoster: atlas?.notable ? { listed: inAtlas, textDate: atlas.textDate, maintainerUpdated: atlas.maintainerUpdated, url: crossCheck.eqAtlas.url, proves: atlas.textDate ? 'the name was known to players by the page date; says nothing about rates or placeholders' : 'the name is on a page whose original date is not shown; not proof of the period' } : null, modernWiki: obs.length ? { url: crossCheck.eqlWiki.url, server: 'EverQuest Legends, 2026', observations: obs.slice(0, 6) } : null };
    if (inAtlas && atlas.textDate && n.status === 'emulator data only') { n.status = 'partly corroborated'; n.confidence = 'low'; }
    for (const a of n.appearances) { const p = a.chancePerEligibleRollPct, box = gm.get(a.group).roamBox;
      a.advancedBy = a.class === 'linkedPool' ? 'the death or despawn of the pool\'s living member, whatever it is; no other kill counts' : a.class === 'fixed' ? 'its own death' : 'the death or despawn of whatever stands at one of the listed points; each point rolls alone';
      a.replacementPlacement = a.class === 'linkedPool' ? `one of the ${a.points.length} listed points, picked evenly at random by the emulator` : box ? 'emulator picks a place inside the group\'s roam box' : gm.get(a.group).startsAtRandomWaypoint ? 'random waypoint of the point\'s grid' : 'the same point';
      a.coexistence = a.spawnLimit ? `at most ${a.spawnLimit} member(s) of this group alive at once` : a.points.length > 1 ? 'points are independent, so several members, including two of this named, can be alive unless the NPC has its own limit' : 'only one occupant at a time';
      { const cid = [...new Set(points.filter(q => a.points.includes(q.id) && q.condition).map(q => q.condition.id))], ch = { 0: 'nothing on the living mob', 1: 'removes the living mob', 2: 'removes the living mob and, when switching on, rolls at once', 3: 'removes the living mob and rolls only if its timer has run out' };
        a.clockRules = cid.length ? cid.map(id => { const c = (T.cond.get(zone) || []).find(x => x.id === id); return { condition: id, name: c?.name ?? null, bootValue: c?.value ?? null, onChange: c ? ch[c.onchange] ?? null : null, events: (T.ev.get(zone) || []).filter(e => e.cond_id === id && e.enabled).map(e => ({ hour: e.next_hour, minute: e.next_minute, setsValue: e.argument })) }; }) : null;
        if (cid.length) a.advancedBy += '; also the clock or script changes in clockRules'; }
      a.testPlan = p === null ? 'Force each hour window and confirm the eligible list and weights change at the listed hours.' : p >= 100 || p === 0 ? 'Kill it, confirm the timer range, the exact place and that nothing else fills the point.' : `Simulate 20,000 seeded rolls and expect ${p}% within 1 point. In play, ${Math.ceil(Math.log(0.05) / Math.log(1 - p / 100))} rolls give a 95% chance to see it once. Kill a non-member and confirm nothing advances. Save mid-timer and confirm the remaining time and group state return.`; } }
  const line = o => JSON.stringify(o); const dump = (f, head, lists) => { let s = JSON.stringify(head, null, 1).replace(/\n}$/, ''); for (const [k, v] of Object.entries(lists)) s += `,\n "${k}": ` + (Array.isArray(v) ? '[\n' + v.map(line).join(',\n') + '\n]' : '{\n' + Object.entries(v).map(([a, b]) => JSON.stringify(a) + ':' + line(b)).join(',\n') + '\n}'); fs.writeFileSync(path.join(dir, f), s + '\n}\n'); };
  dump('takp.json', { ...base('takp-2026-11-18'), conditions: (T.cond.get(zone) || []).map(c => ({ id: c.id, name: c.name, bootValue: c.value, onChange: c.onchange })), clockEvents: (T.ev.get(zone) || []).map(e => ({ condition: e.cond_id, name: e.name, hour: e.next_hour, minute: e.next_minute, periodMinutes: e.period, setsValue: e.argument, enabled: !!e.enabled })) }, { npcTypes: npcs, groups, points, grids });
  if (peq) dump('peq.json', { ...base('peq-export-2026-08-29'), limits: ['group ids, spawn limits, hour windows, conditions, wander types and level ranges are absent from this export'] }, { npcTypes: pn, groups: pg, points: pp, grids: pgr });
  const count = {}; for (const p of points) { const g = gm.get(p.group), k = npcs[g.entries.slice().sort((a, b) => b.rawWeight - a.rawWeight)[0]?.npc]?.kind ?? 'empty'; count[k] = (count[k] || 0) + 1; }
  const stats = { takpPoints: points.length, takpGroups: groups.length, takpGrids: grids.length, takpWaypoints: grids.reduce((a, g) => a + g.waypoints.length, 0), peqPoints: pp.length, peqGrids: pgr.length, samePlace: points.filter(p => p.samePlaceInPeq).length, multiEntryGroups: groups.filter(g => g.entries.length > 1).length, linkedPools: groups.filter(g => g.pool?.startsWith('linked')).length, rares: rares.length, laterOnlyPoints: points.filter(p => p.era.classicEligible === false).length, flaggedPoints: points.filter(p => p.era.classicEligible === null).length, byKind: count, issues: Object.fromEntries([...by(issues, i => i.code)].map(([k, v]) => [k, v.length])) };
  fs.writeFileSync(path.join(dir, 'rares.json'), JSON.stringify({ schemaVersion: 1, zone: zone, chanceNotes: { chancePerEligibleRollPct: 'weight share when a qualifying point or pool rolls', chancePerRandomKillPct: 'share above multiplied by the pool share of all simultaneously alive spawns; assumes a full zone and a uniformly random victim; emulator-derived' }, rares }, null, 1) + '\n');
  fs.writeFileSync(path.join(dir, 'checks.json'), JSON.stringify({ schemaVersion: 1, zone, stats, transform, crossCheck, scriptedSpawns: trigOnly, scripts: scr.map(({ spawns, ...s }) => s), issues }, null, 1) + '\n');
  require('./report.cjs')(dir, { zone, meta, stats, transform, crossCheck, npcs, groups, points, grids, rares, issues, trigOnly, modal, cur, era: POST[zone], cond: T.cond.get(zone) || [], ev: T.ev.get(zone) || [], verified });
  return `${zone} takp ${points.length} peq ${pp.length} rares ${rares.length} transform ${verified ? best.sceneX + ',' + best.sceneZ : 'UNVERIFIED'} ${best?.supported}/${best?.tested} issues ${issues.length}`;
}
for (const z of process.argv.slice(3)) console.log(build(z));
