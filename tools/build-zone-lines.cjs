// Builds Scripts/Game/Content/ZoneLines.json and the tables in docs/research/zone-lines.
// Usage: node tools/build-zone-lines.cjs <folder with zone.json, zone_points.json, doors.json and spells_new.json>
// Those four files are tables of the TAKP database, parsed by docs/research/zone-populations/tools/parse-dump.cjs after adding
// doors and spells_new to its list. The zone files come from %APPDATA%/CampCheck/eq-assets and are only read.
const fs = require('fs'), path = require('path');
const [, , tables] = process.argv, root = path.join(__dirname, '..'), assets = path.join(process.env.APPDATA, 'CampCheck/eq-assets');
const table = n => { const { cols, rows } = JSON.parse(fs.readFileSync(path.join(tables, n + '.json'))); return rows.map(r => Object.fromEntries(cols.map((c, i) => [c, r[i]]))); };
const zones = table('zone').filter(z => z.expansion <= 4), byId = new Map(zones.map(z => [z.zoneidnumber, z.short_name.toLowerCase()])), points = table('zone_points');
const KEEP = 900000, r1 = v => Math.round(v * 10) / 10;
// The database counts the Hole as Kunark. This game has it from the start.
const era = z => z.short_name === 'hole' ? 0 : z.expansion;
const ERAS = ['Classic', 'Kunark', 'Velious', 'Luclin', 'Planes of Power'];

const exit = (to, x, y, z, h) => { const e = { to }; for (const [k, v] of Object.entries({ x, y, z })) if (Math.abs(v) < KEEP) e[k] = r1(v); if (h < 512) e.h = r1(h); return e; };
// The database moves travellers between these two at the same x, but in the client's files the road lies 1047 further along.
const SHIFT = { 'nro|freporte': -1047, 'freporte|nro': 1047 };
// Falling out of the Plane of Sky. The database lists the way out as line 11, the client's volume carries no number.
// The way out of Vex Thal is volume 1, and the database lists it as line 47.
const EXTRA = { airplane: { 0: 11 }, vexthal: { 1: 47 } };

// These rows have x and y the wrong way round: the spot as written has no floor or is far above it, and the mirrored one stands on it.
const MIRRORED = new Set(['hohonora|1', 'hohonora|2', 'poinnovation|1', 'poinnovation|5', 'poinnovation|6', 'poinnovation|7', 'poinnovation|50', 'poinnovation|60', 'poinnovation|71', 'postorms|2', 'postorms|3', 'postorms|4', 'pofire|1', 'potimea|3', 'potimea|5', 'potimea|6', 'potimea|7', 'potimea|8', 'potimea|9', 'potimea|10']);
// Skyshrine's line 43 is written as leading to Kael Drakkel, where that spot is outside the zone. In Skyshrine itself it stands on a floor.
// The way to the Plane of Fire ends 35 units up in the air. The spot another database lists for it, 30 lower, is on the ground.
const CORRECT = { 'skyshrine|43': { to: 'skyshrine' }, 'potranquility|29': { z: -180 } };

// ---- volumes: every convex leaf of the region tree that is a zone line, cut out of the zone's bounds
const clip = (faces, n, d) => {
  const out = [], cap = [], side = p => n[0] * p[0] + n[1] * p[1] + n[2] * p[2] + d;
  for (const f of faces) { const o = []; f.forEach((a, i) => { const b = f[(i + 1) % f.length], x = side(a), y = side(b); if (x >= 0) o.push(a); if ((x > 0 && y < 0) || (x < 0 && y > 0)) { const q = a.map((v, k) => v + (b[k] - v) * x / (x - y)); o.push(q); cap.push(q); } else if (x === 0) cap.push(a); }); if (o.length > 2) out.push(o); }
  if (cap.length > 2) {
    const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]], c = [0, 1, 2].map(k => cap.reduce((s, p) => s + p[k], 0) / cap.length);
    const e1 = cross(n, Math.abs(n[0]) > .9 ? [0, 1, 0] : [1, 0, 0]), e2 = cross(n, e1), turn = p => { const q = p.map((v, k) => v - c[k]), dot = e => q[0] * e[0] + q[1] * e[1] + q[2] * e[2]; return Math.atan2(dot(e2), dot(e1)); };
    out.push(cap.sort((a, b) => turn(a) - turn(b)));
  }
  return out;
};
const volumes = zone => {
  const dir = ['world', 'quarm'].map(d => path.join(assets, d, zone, 'Zone', zone)).find(d => fs.existsSync(d + '_regions.json')), found = new Map(); if (!dir) return null;
  const { nodes } = JSON.parse(fs.readFileSync(dir + '_regions.json')), lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9];
  if (!nodes.some(n => n.zoneline)) return found;
  for (const m of fs.readFileSync(dir + '_collision.obj', 'latin1').matchAll(/^v (\S+) (\S+) (\S+)/gm)) [-m[1] * 10, m[3] * 10, m[2] * 10].forEach((v, k) => { lo[k] = Math.min(lo[k], v - 60); hi[k] = Math.max(hi[k], v + 60); });
  const c = [0, 1, 2, 3, 4, 5, 6, 7].map(i => [i & 4 ? hi[0] : lo[0], i & 2 ? hi[1] : lo[1], i & 1 ? hi[2] : lo[2]]);
  const todo = [[0, [[0, 1, 3, 2], [4, 5, 7, 6], [0, 1, 5, 4], [2, 3, 7, 6], [0, 2, 6, 4], [1, 3, 7, 5]].map(f => f.map(i => c[i]))]];
  while (todo.length) {
    const [i, faces] = todo.pop(); if (i < 0 || faces.length < 3) continue; const n = nodes[i];
    if (!n.types) { todo.push([n.front, clip(faces, n.n, n.d)], [n.back, clip(faces, n.n.map(v => -v), -n.d)]); continue; }
    if (!n.zoneline) continue; const l = n.zoneline, key = l.type === 'reference' ? l.index : l.raw;
    const e = found.get(key) ?? found.set(key, { line: l, min: [1e9, 1e9, 1e9], max: [-1e9, -1e9, -1e9] }).get(key);
    // the files' x is the server's y
    for (const p of faces.flat()) [p[1], p[0], p[2]].forEach((v, k) => { e.min[k] = Math.min(e.min[k], v); e.max[k] = Math.max(e.max[k], v); });
  }
  return found;
};

// ---- lines
const arrival = (zone, n, p, to) => { const [x, y] = MIRRORED.has(zone + '|' + n) ? [p.target_y, p.target_x] : [p.target_x, p.target_y]; return { ...exit(to, x, y, p.target_z, p.target_heading), ...CORRECT[zone + '|' + n] }; };
// Lines 4 and 10 of Nagafen's Lair are the upper and lower half of one tunnel. The database sends 10 to Solusek's Eye but 4 to the
// Qeynos Aqueducts, which must be a mistake. The other three tunnels lead to the same zone from both halves.
const SAME = { 'soldungb|4': 10 };
const row = (zone, n) => points.find(r => r.zone.toLowerCase() === zone && r.number === (SAME[zone + '|' + n] ?? n)), where = e => `${e.x ?? 'same'}, ${e.y ?? 'same'}, ${e.z ?? 'same'}`;
const out = { source: 'TAKP database 2026-11-18, see docs/research/zone-lines/README.md', zones: {} }, tsv = [], used = new Set(), names = new Map(zones.map(z => [z.short_name.toLowerCase(), z]));
for (const z of [...zones].sort((a, b) => a.expansion - b.expansion || a.short_name.localeCompare(b.short_name))) {
  const zone = z.short_name.toLowerCase(), entry = out.zones[zone] = { name: z.long_name, era: era(z) }, vols = volumes(zone), lines = {}, add = (n, v, to, e, note) => tsv.push([ERAS[era(z)], zone, n, v ? v.min.map(Math.round).join(', ') : '', v ? v.max.map(Math.round).join(', ') : '', to, e ? where(e) : '', e?.h ?? 'same', note].join('\t'));
  for (const [key, v] of vols ?? []) {
    if (v.line.type !== 'reference') { const known = names.has(v.line.zone); add('own', v, v.line.zone ?? 'zone ' + v.line.zoneId, exit(v.line.zone, v.line.y, v.line.x, v.line.z, v.line.heading), known ? 'target stored in the client' : 'added long after Planes of Power, does nothing'); continue; }
    const n = EXTRA[zone]?.[key] ?? key, p = row(zone, n), to = p && byId.get(p.target_zone_id); used.add(zone + '|' + n);
    if (!to) { add(key, v, '', null, 'no known target, does nothing'); continue; }
    const e = arrival(zone, n, p, to); if (SHIFT[zone + '|' + to]) e.shiftX = SHIFT[zone + '|' + to];
    lines[key] = e; add(key, v, to, e, 'client volume, database target');
  }
  for (const p of points.filter(r => r.zone.toLowerCase() === zone && !used.has(zone + '|' + r.number))) {
    const to = byId.get(p.target_zone_id); if (!to || lines[p.number]) continue; const e = arrival(zone, p.number, p, to);
    // Without the zone's files the number still says which volume it will be, so the game knows the way as soon as they exist.
    if (!vols) lines[p.number] = e;
    add(p.number, p.x || p.y ? { min: [p.x, p.y, p.z], max: [p.x, p.y, p.z] } : null, to, e, vols ? 'no volume in the client: a door, a boat, a script or a stored-in-client line' : 'zone files not on this computer, place from the database');
  }
  if (Object.keys(lines).length) entry.lines = lines;
}

// ---- boats. Stops are where the database's boats wait at a pier, docks are the pier beside them, read off the collision mesh.
// At Erudin the ship waited off the shore and a small boat, Sabrina, went between. Here the ship itself lies at the pier.
const PIERS = { freporte: [-1080, -5, -77, -1008, -5, -58], ootWest: [-9185, 225, -20, -9196, 288, -2], ootEast: [7486, -2095, -20, 7549, -2084, -2], butcher: [3300, 1344, -15, 3237, 1355, 5.9], qeynos: [277, 3, -22, 217, 25, -2], erudsxing: [621, -1780, -22, 684, -1769, -2], erudnext: [-350, 24, -2, -350, 85, 18] };
const SAILS = [['freporte', 'ootWest', "Siren's Bane"], ['ootWest', 'butcher', "Siren's Bane"], ['butcher', 'ootEast', 'Stormbreaker'], ['ootEast', 'freporte', 'Stormbreaker'], ['qeynos', 'erudsxing', 'Sea King'], ['erudsxing', 'erudnext', 'Sea King'], ['erudnext', 'qeynos', 'Golden Maiden']], pierZone = p => p.startsWith('oot') ? 'oot' : p;
out.boats = SAILS.map(([a, b, name]) => { const [x, y, z, dx, dy, dz] = PIERS[a], [bx, by, , lx, ly, lz] = PIERS[b]; return { name, zone: pierZone(a), at: [x, y, z], dock: [dx, dy, dz], to: { to: pierZone(b), x: lx, y: ly, z: lz, h: Math.round(((Math.atan2(lx - bx, ly - by) / Math.PI * 256) + 512) % 512) } }; });

// ---- travel spells of the player classes
const CLASSES = { 2: 'CLERIC', 6: 'DRUID', 10: 'SHAMAN', 11: 'NECROMANCER', 12: 'WIZARD', 13: 'MAGICIAN', 14: 'ENCHANTER' }, spells = [], spellTsv = [];
for (const s of table('spells_new')) {
  const kinds = Array.from({ length: 12 }, (_, i) => s['effectid' + (i + 1)]), kind = [26, 83, 88, 104].find(k => kinds.includes(k)); if (!kind) continue;
  const to = String(s.teleport_zone ?? '').toLowerCase(), target = names.get(to), gate = kind === 26;
  // Spell numbers grew with the expansions: everything from 1000 on came with Kunark or later.
  const when = gate ? 0 : Math.max(target ? era(target) : 0, s.id < 1000 ? 0 : s.id < 1400 ? 1 : 2);
  for (const c in CLASSES) { const level = s['classes' + c]; if (!level || level > 65) continue;
    const at = target ? { to, x: s.effect_base_value2, y: s.effect_base_value1, z: s.effect_base_value3, h: s.effect_base_value4 } : null, way = kind === 104 ? 'someone else' : s.targettype === 6 ? 'self' : 'group';
    spellTsv.push([ERAS[when], s.name, CLASSES[c], level, s.mana, s.cast_time / 1000, way, at ? to : gate ? 'home' : 'same zone or chosen', at ? where(at) : ''].join('\t'));
    if (when === 0 && (gate || at)) spells.push({ name: s.name, class: CLASSES[c], level, mana: s.mana, cast: s.cast_time / 1000, recast: s.recast_time / 1000, group: way === 'group', ...(at && { at }) }); }
}
out.spells = spells;

// ---- objects that take the player elsewhere when clicked
const clicks = table('doors').filter(d => [57, 58].includes(d.opentype) && d.dest_zone && !/^(none|0)$/i.test(d.dest_zone) && names.has(d.zone.toLowerCase())).map(d => [ERAS[Math.max(era(names.get(d.zone.toLowerCase())), d.min_expansion)], d.zone.toLowerCase(), d.name, [d.pos_x, d.pos_y, d.pos_z].map(Math.round).join(', '), d.keyitem || '', d.dest_zone.toLowerCase(), [d.dest_x, d.dest_y, d.dest_z].map(Math.round).join(', '), d.dest_heading].join('\t'));

const save = (name, head, rows) => fs.writeFileSync(path.join(root, 'docs/research/zone-lines', name), head.join('\t') + '\n' + rows.join('\n') + '\n');
save('zone-lines.tsv', ['era', 'zone', 'number', 'from x, y, z', 'to x, y, z', 'leads to', 'arrival x, y, z', 'heading', 'source'], tsv);
save('click-teleports.tsv', ['era', 'zone', 'object', 'x, y, z', 'key item', 'leads to', 'arrival x, y, z', 'heading'], clicks);
save('travel-spells.tsv', ['era', 'spell', 'class', 'level', 'mana', 'cast s', 'takes', 'leads to', 'arrival x, y, z'], spellTsv);
const body = Object.entries(out.zones).map(([z, e]) => `  ${JSON.stringify(z)}: ${JSON.stringify(e)}`).join(',\n'), list = a => a.map(v => '  ' + JSON.stringify(v)).join(',\n');
fs.writeFileSync(path.join(root, 'Scripts/Game/Content/ZoneLines.json'), `{\n "source": ${JSON.stringify(out.source)},\n "zones": {\n${body}\n },\n "boats": [\n${list(out.boats)}\n ],\n "spells": [\n${list(spells)}\n ]\n}\n`);
console.log('zones', zones.length, 'lines', Object.values(out.zones).reduce((s, z) => s + Object.keys(z.lines ?? {}).length, 0), 'rows', tsv.length, 'clicks', clicks.length, 'spells', spells.length, 'of', spellTsv.length, 'boats', out.boats.length);
