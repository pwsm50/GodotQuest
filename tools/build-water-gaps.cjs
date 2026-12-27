// Finds pools that EverQuest painted but never marked as water, slime or lava, so you fall through them, and writes
// Scripts/Game/Content/WaterGaps.json. Reads only what tools/EqExtractor made. Usage:
//   node tools/build-water-gaps.cjs [assets folder] [zone,zone]
// With WATER_PROBES=<file> it also writes places just under every surface one can reach, for CAMP_CHECK_LIQUIDS=<file>.
// Without zones it does them all, eight at a time.
// A place counts when a liquid's surface faces up there, you can sink through it, its volume says nothing, open air is
// above and a floor below. It is then filled from the surface down to that floor. Seas that run on past the last floor are
// filled too where you can swim there, and have no bottom.
const fs = require('node:fs'), path = require('node:path'), os = require('node:os'), { Worker, isMainThread, workerData, parentPort } = require('node:worker_threads');
const LAVA = /lava0|newlav1|veelava1/, SLIME = /charpoop1/;
const LIQUID = /(^|_)(w1b?|[okns]w1|cbw1|sbw1|eruw1|gdw1|w1ot|(fel|green|red)?agua1|(halas|oggok|evil|ve|g)?water1|river1|wat1|watersur1|dro?watr1|dnwat01|redwat01|(new|gnew|run|icy|b)wat1|grnwat01|bluwat00|koiwat01|timwat01|vkwater01|grnwtr1|st?p?wt01b?|wguk1|charpoop1|greengoop1|slime1|foam1|lava001|newlav1|veelava1)$/;
// The Tower of Solusek Ro has sheets of lava high over its rooms, drawn from both sides. Filling them would flood the rooms.
const SKIP = new Set(['solrotower']);
const BOTTOMLESS = -9999;

function gaps(dir, zone) {
  const g = JSON.parse(fs.readFileSync(path.join(dir, zone + '.gltf'))), bin = g.buffers.map(b => fs.readFileSync(path.join(dir, decodeURIComponent(b.uri))));
  const { nodes, toScene: t } = JSON.parse(fs.readFileSync(path.join(dir, zone + '_regions.json')));
  const read = i => {
    const a = g.accessors[i], v = g.bufferViews[a.bufferView], b = bin[v.buffer], [size, get] = { 5126: [4, 'readFloatLE'], 5125: [4, 'readUInt32LE'], 5123: [2, 'readUInt16LE'] }[a.componentType];
    const w = { SCALAR: 1, VEC2: 2, VEC3: 3 }[a.type], step = v.byteStride || w * size, at = (v.byteOffset || 0) + (a.byteOffset || 0), out = new Float64Array(a.count * w);
    for (let j = 0; j < a.count; j++) for (let c = 0; c < w; c++) out[j * w + c] = b[get](at + j * step + c * size);
    return out;
  };
  const axis = [0, 4, 8].map(o => [t[o], t[o + 1], t[o + 2], t[o] ** 2 + t[o + 1] ** 2 + t[o + 2] ** 2]);
  const region = (x, y, z) => {
    const p = axis.map(a => ((x - t[12]) * a[0] + (y - t[13]) * a[1] + (z - t[14]) * a[2]) / a[3]);
    let i = 0; while (i >= 0 && nodes[i]?.n) { const n = nodes[i]; i = n.n[0] * p[0] + n.n[1] * p[1] + n.n[2] * p[2] + n.d > 0 ? n.front : n.back; }
    return nodes[i]?.types ?? [];
  };
  const wet = (x, y, z) => region(x, y, z).some(r => /water|lava/.test(r));

  // Surfaces of liquids that face up.
  const sheets = [];
  for (const node of g.nodes) if (node.mesh != null) for (const part of g.meshes[node.mesh].primitives) {
    const name = g.materials[part.material]?.name ?? ''; if (!LIQUID.test(name)) continue;
    const m = node.matrix ?? [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1], P = read(part.attributes.POSITION), I = read(part.indices);
    const at = i => [0, 1, 2].map(r => m[r] * P[i * 3] + m[r + 4] * P[i * 3 + 1] + m[r + 8] * P[i * 3 + 2] + m[r + 12]);
    for (let i = 0; i + 2 < I.length; i += 3) {
      const [a, b, c] = [at(I[i]), at(I[i + 1]), at(I[i + 2])], ny = (b[2] - a[2]) * (c[0] - a[0]) - (b[0] - a[0]) * (c[2] - a[2]);
      const nx = (b[1] - a[1]) * (c[2] - a[2]) - (b[2] - a[2]) * (c[1] - a[1]), nz = (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]);
      if (ny > .9 * Math.hypot(nx, ny, nz) && ny > 1e-9) sheets.push({ kind: LAVA.test(name) ? 'lava' : SLIME.test(name) ? 'slime' : 'water', a, b, c, d: -ny });
    }
  }
  if (!sheets.length) return { out: [], probes: [] };

  const V = [], T = [], B = 4, bins = new Map(), wide = [];
  for (const l of fs.readFileSync(path.join(dir, zone + '_collision.obj'), 'latin1').split('\n')) {
    if (l[0] !== 'v' && l[0] !== 'f') continue; const p = l.split(' ');
    if (l[0] === 'v') V.push(+p[1], +p[2], +p[3]); else T.push((parseInt(p[1]) - 1) * 3, (parseInt(p[2]) - 1) * 3, (parseInt(p[3]) - 1) * 3);
  }
  for (let i = 0; i < T.length; i += 3) {
    const [a, b, c] = [T[i], T[i + 1], T[i + 2]], bin = (f, o) => Math.floor(f(V[a + o], V[b + o], V[c + o]) / B);
    const x0 = bin(Math.min, 0), x1 = bin(Math.max, 0), z0 = bin(Math.min, 2), z1 = bin(Math.max, 2);
    if ((x1 - x0 + 1) * (z1 - z0 + 1) > 400) { wide.push(i); continue; }
    for (let x = x0; x <= x1; x++) for (let z = z0; z <= z1; z++) { const k = x * 100003 + z; bins.has(k) ? bins.get(k).push(i) : bins.set(k, [i]); }
  }
  // Height of a triangle at a place, or null outside it. In a floor d is negative, in a ceiling positive.
  const height = (x, z, ax, ay, az, bx, by, bz, cx, cy, cz) => {
    const d = (bz - cz) * (ax - cx) + (cx - bx) * (az - cz); if (Math.abs(d) < 1e-9) return null;
    const u = ((bz - cz) * (x - cx) + (cx - bx) * (z - cz)) / d, v = ((cz - az) * (x - cx) + (ax - cx) * (z - cz)) / d;
    return u < -1e-5 || v < -1e-5 || u + v > 1.00001 ? null : [u * ay + v * by + (1 - u - v) * cy, d];
  };
  const column = (x, z) => {
    const out = [];
    for (const list of [bins.get(Math.floor(x / B) * 100003 + Math.floor(z / B)) ?? [], wide]) for (const i of list) {
      const [a, b, c] = [T[i], T[i + 1], T[i + 2]], h = height(x, z, V[a], V[a + 1], V[a + 2], V[b], V[b + 1], V[b + 2], V[c], V[c + 1], V[c + 2]); if (h) out.push(h);
    }
    return out;
  };

  // Whether something solid stands between two neighbouring cells just under the surface (Moller and Trumbore's test).
  const wall = (p, q) => {
    const o = [(p.i + .5) * size, p.top - .3, (p.j + .5) * size], d = [(q.i - p.i) * size, 0, (q.j - p.j) * size];
    const bin = (x, z) => bins.get(Math.floor(x / B) * 100003 + Math.floor(z / B)) ?? [];
    for (const list of [bin(o[0], o[2]), bin(o[0] + d[0], o[2] + d[2]), wide]) for (const i of list) {
      const at = [T[i], T[i + 1], T[i + 2]].map(v => [V[v] - o[0], V[v + 1] - o[1], V[v + 2] - o[2]]), e = at[1].map((v, k) => v - at[0][k]), f = at[2].map((v, k) => v - at[0][k]);
      const h = [-d[2] * f[1], d[2] * f[0] - d[0] * f[2], d[0] * f[1]], det = e[0] * h[0] + e[1] * h[1] + e[2] * h[2]; if (Math.abs(det) < 1e-9) continue;
      const s = at[0].map(v => -v), u = (s[0] * h[0] + s[1] * h[1] + s[2] * h[2]) / det; if (u < 0 || u > 1) continue;
      const c = [s[1] * e[2] - s[2] * e[1], s[2] * e[0] - s[0] * e[2], s[0] * e[1] - s[1] * e[0]], v = (d[0] * c[0] + d[2] * c[2]) / det; if (v < 0 || u + v > 1) continue;
      const far = (f[0] * c[0] + f[1] * c[1] + f[2] * c[2]) / det; if (far >= 0 && far <= 1) return true;
    }
    return false;
  };

  const area = sheets.reduce((s, q) => s - q.d / 2, 0), size = area > 300000 ? 2 : 1, cells = new Map(), sea = new Map();
  for (const s of sheets) {
    const lo = o => Math.floor(Math.min(s.a[o], s.b[o], s.c[o]) / size), hi = o => Math.floor(Math.max(s.a[o], s.b[o], s.c[o]) / size);
    for (let i = lo(0); i <= hi(0); i++) for (let j = lo(2); j <= hi(2); j++) {
      const x = (i + .5) * size, z = (j + .5) * size, top = height(x, z, ...s.a, ...s.b, ...s.c)?.[0];
      const key = i + ',' + j + ',' + Math.round(top ?? 0); if (top === undefined || sea.has(key)) continue;
      let above = null, floor = null, solid = false;
      for (const h of column(x, z)) {
        if (Math.abs(h[0] - top) < .12) solid = true;
        else if (h[0] > top) { if (!above || h[0] < above[0]) above = h; }
        else if (floor === null || h[0] > floor) floor = h[0];
      }
      if (solid || above?.[1] < 0 && above[0] - top < 1) continue; // a floor close above is a shore over the edge of the sheet
      const cell = { i, j, top, floor: floor ?? BOTTOMLESS, kind: s.kind, wet: wet(x, top - .12, z) && (floor === null || wet(x, top - Math.min(1, (top - floor) / 2), z)) }; sea.set(key, cell);
      if (!cell.wet && floor !== null && top - floor >= .3) cells.set(key, cell);
    }
  }

  // Swim out from every place with a floor.
  const near = c => [[1, 0], [-1, 0], [0, 1], [0, -1]].flatMap(([x, z]) => [-1, 0, 1].map(y => (c.i + x) + ',' + (c.j + z) + ',' + (Math.round(c.top) + y)));
  const swim = [...sea].filter(([k, c]) => c.floor !== BOTTOMLESS && (c.wet || cells.has(k))), reached = new Set(swim.map(([k]) => k));
  while (swim.length) {
    const [, c] = swim.pop();
    for (const k of near(c)) {
      const n = sea.get(k); if (!n || reached.has(k) || Math.abs(n.top - c.top) > .5 || wall(c, n)) continue;
      reached.add(k); swim.push([k, n]);
      if (!n.wet && n.floor === BOTTOMLESS) cells.set(k, n);
    }
  }

  // Pools of cells that touch, as rectangles of one height and about one depth.
  const out = [], seen = new Set();
  for (const start of cells.keys()) {
    if (seen.has(start)) continue; const pool = [], open = [start]; seen.add(start);
    while (open.length) {
      const c = cells.get(open.pop()); pool.push(c);
      for (const k of near(c)) if (cells.has(k) && !seen.has(k)) { seen.add(k); open.push(k); }
    }
    const left = new Map(pool.map(c => [c.i + ',' + c.j, c]));
    const same = (a, b) => b && a.kind === b.kind && Math.abs(a.top - b.top) < .05 && Math.abs(a.floor - b.floor) < 2;
    for (const c of pool.sort((a, b) => a.j - b.j || a.i - b.i)) {
      if (left.get(c.i + ',' + c.j) !== c) continue;
      let w = 1, h = 1; while (same(c, left.get((c.i + w) + ',' + c.j))) w++;
      const row = j => Array.from({ length: w }, (_, k) => left.get((c.i + k) + ',' + j)); while (row(c.j + h).every(q => same(c, q))) h++;
      let floor = c.floor; for (let j = 0; j < h; j++) for (const q of row(c.j + j)) { floor = Math.min(floor, q.floor); left.delete(q.i + ',' + q.j); }
      out.push([c.i * size, c.j * size, (c.i + w) * size, (c.j + h) * size, +(floor - .1).toFixed(2), +c.top.toFixed(2), ...(c.kind === 'water' ? [] : [c.kind])]);
    }
  }
  const wanted = [...sea].filter(([k, c]) => (c.wet || reached.has(k)) && (c.floor === BOTTOMLESS || c.top - c.floor >= .3)), every = Math.max(1, Math.ceil(wanted.length / 400));
  const probes = wanted.filter((_, n) => n % every === 0).map(([, c]) => [(c.i + .5) * size, c.top - .15, (c.j + .5) * size, c.kind, c.wet ? 'marked' : 'gap']);
  return { out, probes };
}

if (isMainThread) {
  const assets = process.argv[2] ?? path.join(process.env.APPDATA, 'CampCheck', 'eq-assets'), only = process.argv[3]?.split(','), work = [], found = {}, probes = [];
  for (const from of fs.readdirSync(assets)) for (const zone of fs.statSync(path.join(assets, from)).isDirectory() ? fs.readdirSync(path.join(assets, from)) : []) {
    const dir = path.join(assets, from, zone, 'Zone');
    if (fs.existsSync(path.join(dir, zone + '_regions.json')) && !SKIP.has(zone) && (!only || only.includes(zone))) work.push({ dir, zone, size: fs.statSync(path.join(dir, zone + '_collision.obj')).size });
  }
  work.sort((a, b) => b.size - a.size);
  const count = work.length;
  const next = () => { const job = work.shift(); if (!job) return; const w = new Worker(__filename, { workerData: job }); w.on('message', m => { if (m.out.length) found[job.zone] = m.out; for (const p of m.probes) probes.push([job.zone, ...p].join('\t')); }); w.on('error', e => { console.error(job.zone, e); process.exitCode = 1; }); w.on('exit', next); };
  for (let i = 0; i < Math.min(8, os.cpus().length); i++) next();
  process.on('exit', () => {
    for (const z of Object.keys(found).sort()) console.log(z, found[z].length, 'boxes', Math.round(found[z].reduce((s, b) => s + (b[2] - b[0]) * (b[3] - b[1]) * 9.29, 0)), 'm2');
    console.log(count, 'zones read');
    if (process.env.WATER_PROBES) fs.writeFileSync(process.env.WATER_PROBES, probes.join('\n'));
    if (only || process.exitCode) return;
    fs.writeFileSync(path.join(__dirname, '..', 'Scripts', 'Game', 'Content', 'WaterGaps.json'), '{\n' + Object.keys(found).sort().map(z => `"${z}": [${found[z].map(b => JSON.stringify(b)).join(',')}]`).join(',\n') + '\n}\n');
  });
} else parentPort.postMessage(gaps(workerData.dir, workerData.zone));
