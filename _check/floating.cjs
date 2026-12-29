// node floating.cjs <assets> [zones]: trees whose lowest part has no ground, floor or object under it nearby. Heights in meters.
const fs = require('fs'), path = require('path'), [,, assets, only] = process.argv, U = 3.048;
const tree = /tree|pine|palm|^date\d|oak|^elm/i, cell = 1;
let total = 0, trees = 0;
for (const into of ['world', 'quarm']) for (const zone of fs.existsSync(path.join(assets, into)) ? fs.readdirSync(path.join(assets, into)) : []) {
  const file = path.join(assets, into, zone, 'Zone', zone + '.gltf'); if (only && !only.split(',').includes(zone) || !fs.existsSync(file)) continue;
  const g = JSON.parse(fs.readFileSync(file, 'utf8')), b = fs.readFileSync(file.replace(/gltf$/, 'bin')), shapes = new Map();
  const shape = i => { if (shapes.has(i)) return shapes.get(i); const t = []; for (const p of g.meshes[i].primitives) { const a = g.accessors[p.attributes.POSITION], v = g.bufferViews[a.bufferView], c = g.accessors[p.indices], iv = g.bufferViews[c.bufferView], s = c.componentType === 5125 ? 4 : 2;
      for (let k = 0; k < c.count; k++) { const at = (iv.byteOffset || 0) + (c.byteOffset || 0) + k * s, q = (v.byteOffset || 0) + (a.byteOffset || 0) + (s === 4 ? b.readUInt32LE(at) : b.readUInt16LE(at)) * (v.byteStride || 12); t.push([b.readFloatLE(q), b.readFloatLE(q + 4), b.readFloatLE(q + 8)]); } } shapes.set(i, t); return t; };
  const ground = new Map(), found = [];
  const add = tri => { const x0 = Math.floor(Math.min(...tri.map(p => p[0])) / cell), x1 = Math.floor(Math.max(...tri.map(p => p[0])) / cell), z0 = Math.floor(Math.min(...tri.map(p => p[2])) / cell), z1 = Math.floor(Math.max(...tri.map(p => p[2])) / cell); if ((x1 - x0) * (z1 - z0) > 4e5) return; for (let x = x0; x <= x1; x++) for (let z = z0; z <= z1; z++) { const k = x * 100003 + z; if (!ground.has(k)) ground.set(k, []); ground.get(k).push(tri); } };
  const place = n => { const m = n.matrix || [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]; return p => [m[0] * p[0] + m[4] * p[1] + m[8] * p[2] + m[12], m[1] * p[0] + m[5] * p[1] + m[9] * p[2] + m[13], m[2] * p[0] + m[6] * p[1] + m[10] * p[2] + m[14]]; };
  for (const n of g.nodes) if (n.mesh !== undefined) { const name = (g.meshes[n.mesh].name || '').replace(/\.\d+$/, ''), pts = shape(n.mesh).map(place(n)); if (tree.test(name)) found.push({ name, pts, at: n.matrix?.slice(12, 15) }); else for (let i = 0; i + 2 < pts.length; i += 3) add([pts[i], pts[i + 1], pts[i + 2]]); }
  const under = (x, z, top) => { let best = -1e9; for (const [a, c, d] of ground.get(Math.floor(x / cell) * 100003 + Math.floor(z / cell)) || []) { const w = (c[2] - d[2]) * (a[0] - d[0]) + (d[0] - c[0]) * (a[2] - d[2]); if (Math.abs(w) < 1e-7) continue; const u = ((c[2] - d[2]) * (x - d[0]) + (d[0] - c[0]) * (z - d[2])) / w, v = ((d[2] - a[2]) * (x - d[0]) + (a[0] - d[0]) * (z - d[2])) / w; if (u < -.001 || v < -.001 || u + v > 1.001) continue; const y = u * a[1] + v * c[1] + (1 - u - v) * d[1]; if (y <= top && y > best) best = y; } return best; };
  const kinds = {}; let n = 0, deep = 0;
  for (const t of found) {
    let low = 1e9, high = -1e9; for (const p of t.pts) { if (p[1] < low) low = p[1]; if (p[1] > high) high = p[1]; }
    const foot = t.pts.filter(p => p[1] < low + 1 / U); let top = -1e9;
    const xs = foot.map(p => p[0]), zs = foot.map(p => p[2]), mx = (Math.min(...xs) + Math.max(...xs)) / 2, mz = (Math.min(...zs) + Math.max(...zs)) / 2;
    for (const p of [[mx, 0, mz], ...foot]) top = Math.max(top, under(p[0], p[2], low + (high - low) * .5));
    if (top < -1e8) { deep++; continue; }
    const gap = (low - top) * U; if (gap > .5) { n++; const k = kinds[t.name] = kinds[t.name] || { n: 0, gaps: [], at: [] }; k.n++; k.gaps.push(gap); if (k.at.length < 2) k.at.push(t.at?.map(v => +v.toFixed(1))); }
  }
  total += n; trees += found.length;
  console.log(`${zone}: ${found.length} trees, ${n} hang more than 0.5 m over whatever is below, ${deep} with nothing at all below`);
  for (const [k, v] of Object.entries(kinds)) { v.gaps.sort((a, c) => a - c); console.log(`   ${k} ${v.n}: ${v.gaps[0].toFixed(1)} to ${v.gaps.at(-1).toFixed(1)} m, middle ${v.gaps[v.gaps.length >> 1].toFixed(1)}; ${JSON.stringify(v.at)}`); }
}
console.log(`${trees} trees, ${total} hang`);
