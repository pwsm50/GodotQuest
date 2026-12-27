// Independent check of every zone dataset: schema, references, coordinates, weights, chances and links.
// node tools/validate.cjs [zone...]   Exit code 1 if an error is found. Known source defects are counted as warnings.
const fs = require('node:fs'), path = require('node:path'), R = path.join(__dirname, '..');
const J = f => JSON.parse(fs.readFileSync(path.join(R, f), 'utf8'));
const errors = [], warns = {}; const err = (z, m) => errors.push(`${z}: ${m}`), warn = (z, c) => { (warns[c] ??= {})[z] = (warns[c][z] || 0) + 1; };
// Small JSON Schema subset: type, const, enum, required, properties, additionalProperties, items, minItems, minimum, maximum.
function check(s, v, at, z) {
  const t = v === null ? 'null' : Array.isArray(v) ? 'array' : typeof v, ts = s.type && [].concat(s.type);
  if (ts && !ts.some(x => x === t || (x === 'integer' && Number.isInteger(v)))) return err(z, `${at} is ${t}, expected ${ts}`);
  if ('const' in s && v !== s.const) err(z, `${at} should be ${s.const}`); if (s.enum && !s.enum.includes(v)) err(z, `${at} has unlisted value ${v}`);
  if (t === 'number' && (v < s.minimum || v > s.maximum)) err(z, `${at} out of range: ${v}`);
  if (t === 'array') { if (v.length < (s.minItems || 0)) err(z, `${at} too short`); if (s.items) v.forEach((x, i) => check(s.items, x, `${at}[${i}]`, z)); }
  if (t === 'object') { for (const k of s.required || []) if (!(k in v)) err(z, `${at}.${k} missing`); for (const [k, x] of Object.entries(v)) { const c = s.properties?.[k] || (typeof s.additionalProperties === 'object' ? s.additionalProperties : null); if (c) check(c, x, `${at}.${k}`, z); } }
}
const SP = J('schema/zone-population.schema.json'), SR = J('schema/rares.schema.json');
const zones = process.argv.length > 2 ? process.argv.slice(2) : fs.readdirSync(path.join(R, 'zones'));
let nPoints = 0, nGroups = 0, nWay = 0, nRare = 0;
for (const z of zones) {
  const dir = `zones/${z}/`; let T = null;
  for (const f of ['takp.json', 'peq.json']) { if (!fs.existsSync(path.join(R, dir + f))) { if (f === 'takp.json') err(z, 'takp.json missing'); continue; }
    const d = J(dir + f); if (f === 'takp.json') T = d; check(SP, d, f, z); if (d.zone.short !== z) err(z, f + ' names another zone');
    const G = new Map(), P = new Set(), W = new Map(d.grids.map(g => [g.id, g])); if (W.size !== d.grids.length) err(z, f + ' duplicate grid id');
    for (const g of d.groups) { nGroups++; if (G.has(g.id)) err(z, 'duplicate group ' + g.id); G.set(g.id, g); const sum = g.entries.reduce((a, e) => a + e.rawWeight, 0); if (Math.abs(sum - g.weightSum) > 0.01) err(z, g.id + ' weightSum is wrong'); if (!g.entries.length) warn(z, 'group without entries'); if (sum !== 100 && !g.entries.some(e => e.hours)) warn(z, 'weights do not total 100');
      const sh = g.entries.reduce((a, e) => a + (e.sharePct ?? 0), 0); if (sum && g.entries.every(e => e.sharePct !== null) && Math.abs(sh - 100) > 0.1) err(z, `${g.id} shares total ${sh}`); for (const e of g.entries) { if (!d.npcTypes[e.npc]) err(z, `${g.id} uses unknown npc ${e.npc}`); if (e.zeroWeight !== (e.rawWeight === 0)) err(z, g.id + ' zeroWeight flag'); } }
    const cnt = new Map(); for (const p of d.points) { nPoints++; if (P.has(p.id)) err(z, 'duplicate point ' + p.id); P.add(p.id); if (!G.has(p.group)) err(z, p.id + ' has unknown group'); cnt.set(p.group, (cnt.get(p.group) || 0) + 1); if (p.grid !== null && !W.has(p.grid)) warn(z, 'grid without waypoints');
      if (p.loc[0] !== p.server.y || p.loc[1] !== p.server.x || p.loc[2] !== p.server.z) err(z, p.id + ' /loc does not match server order'); if ([p.server.x, p.server.y].some(v => Math.abs(v) > 20000) || Math.abs(p.server.z) > 5000) { const c = J(dir + 'checks.json'); if (!c.issues.some(i => i.code === 'impossibleCoordinate' && i.ref === p.id)) err(z, p.id + ' impossible coordinate not reported'); warn(z, 'impossible coordinate in source, reported'); }; if (p.floor && p.floor.supportZ === null && !p.floor.medium.includes('water')) warn(z, 'point with no floor near its Z'); if (p.heading.value > p.heading.unitsPerTurn) warn(z, 'heading above one turn'); }
    for (const g of d.groups) if (cnt.get(g.id) !== g.pointCount) err(z, g.id + ' pointCount is wrong');
    for (const g of d.grids) { nWay += g.waypoints.length; for (const w of g.waypoints) if (Math.abs(w[0]) > 20000 || Math.abs(w[1]) > 20000 || Math.abs(w[2]) > 5000) warn(z, 'impossible waypoint'); if (f === 'takp.json' && g.wanderType === null) warn(z, 'grid without wander type'); }
  }
  const r = J(dir + 'rares.json'); check(SR, r, 'rares', z); const tp = new Map(T.points.map(p => [p.id, p])), tg = new Map(T.groups.map(g => [g.id, g]));
  for (const n of r.rares) { nRare++; if (!n.appearances.length && !n.triggeredBy.length) err(z, n.name + ' has no source'); if (['corroborated', 'disputed'].includes(n.status) && !n.curated) err(z, n.name + ' status needs a hand-written basis');
    for (const a of n.appearances) { const g = tg.get(a.group); if (!g) { err(z, n.name + ' unknown group'); continue; } for (const p of a.points) if (tp.get(p)?.group !== a.group) err(z, `${n.name} point ${p} not in ${a.group}`);
      if (a.chancePerEligibleRollPct !== null) { const own = g.entries.filter(e => n.npcTypes.includes(e.npc)), ok = e => e.era.classicEligible !== false, es = own.some(ok) ? g.entries.filter(ok) : g.entries.filter(e => !own.some(h => (h.era.requiresFlag && h.era.requiresFlag === e.era.disabledByFlag) || (h.era.disabledByFlag && h.era.disabledByFlag === e.era.requiresFlag))), w = es.filter(e => n.npcTypes.includes(e.npc)).reduce((s, e) => s + e.rawWeight, 0), sum = es.reduce((s, e) => s + e.rawWeight, 0); if (!es.some(e => e.hours) && Math.abs(100 * w / sum - a.chancePerEligibleRollPct) > 0.02) err(z, n.name + ' roll chance'); if (a.chancePerRandomKillPct > a.chancePerEligibleRollPct + 0.01) err(z, n.name + ' random-kill chance above roll chance'); } } }
}
const md = []; (function walk(d) { for (const e of fs.readdirSync(d, { withFileTypes: true })) { const p = path.join(d, e.name); if (e.isDirectory()) walk(p); else if (e.name.endsWith('.md')) md.push(p); } })(R);
for (const f of md) for (const m of fs.readFileSync(f, 'utf8').matchAll(/\]\((?!https?:|#)([^)#]+)/g)) if (!fs.existsSync(path.resolve(path.dirname(f), m[1]))) err(path.relative(R, f), 'broken link ' + m[1]);
if (fs.existsSync(path.join(R, 'coverage-index.json'))) for (const x of J('coverage-index.json').zones) if (x.dataset && !fs.existsSync(path.join(R, x.dataset))) err('index', x.short);
console.log(`${zones.length} zones, ${nPoints} points, ${nGroups} groups, ${nWay} waypoints, ${nRare} named or rare, ${md.length} Markdown files`);
for (const [c, o] of Object.entries(warns)) console.log(`warning: ${c}: ${Object.values(o).reduce((a, b) => a + b)} in ${Object.keys(o).length} zones`);
console.log(errors.length ? `${errors.length} ERRORS\n` + errors.slice(0, 60).join('\n') : 'no errors'); process.exitCode = errors.length ? 1 : 0;
