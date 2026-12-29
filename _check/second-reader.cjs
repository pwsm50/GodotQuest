// node second-reader.cjs <EverQuest folder> <into: world|quarm> <present assets> <trial assets> [zones]
// Reads the archives by itself (PFS and WLD formats, no code of the extractor) and says where the lowest and highest corner of each
// placed model on bones is, for three ways of putting it together, and which way each set of extracted files used.
const fs = require('fs'), path = require('path'), zlib = require('zlib');
const [,, eq, into, now, trial, only] = process.argv;
function archive(file) {
  const b = fs.readFileSync(file), dir = b.readUInt32LE(0), n = b.readUInt32LE(dir), files = []; let names = [];
  if (b.toString('latin1', 4, 8) !== 'PFS ') throw new Error('no archive');
  for (let i = 0; i < n; i++) {
    const crc = b.readUInt32LE(dir + 4 + i * 12), at = b.readUInt32LE(dir + 8 + i * 12), size = b.readUInt32LE(dir + 12 + i * 12), parts = [];
    for (let p = at, got = 0; got < size;) { const c = b.readUInt32LE(p), u = b.readUInt32LE(p + 4); parts.push(zlib.inflateSync(b.subarray(p + 8, p + 8 + c))); p += 8 + c; got += u; }
    const data = () => Buffer.concat(parts);
    if (crc === 0x61580AC9) { const d = data(); for (let p = 4, k = d.readUInt32LE(0); k > 0; k--) { const l = d.readUInt32LE(p); names.push(d.toString('latin1', p + 4, p + 3 + l)); p += 4 + l; } }
    else files.push({ at, data });
  }
  files.sort((x, y) => x.at - y.at).forEach((f, i) => f.name = (names[i] || '').toLowerCase());
  return files;
}
const key = [0x95, 0x3A, 0xC5, 0x2A, 0x95, 0x7A, 0x95, 0x6A];
function wld(b) {
  const late = b.readUInt32LE(4) !== 0x00015500, count = b.readUInt32LE(8), hash = b.readUInt32LE(20), text = Buffer.from(b.subarray(28, 28 + hash)).map((v, i) => v ^ key[i % 8]).toString('latin1');
  const name = r => { const s = -r; return s >= 0 && s < text.length ? text.slice(s, text.indexOf('\0', s)) : ''; };
  const frags = [null];
  for (let i = 0, p = 28 + hash; i < count; i++) { const size = b.readUInt32LE(p), type = b.readUInt32LE(p + 4); frags.push({ type, d: b.subarray(p + 8, p + 8 + size) }); p += 8 + size; }
  return { late, name, frags };
}
const turn = (q, v) => { // v' = q v q*
  const [w, x, y, z] = q, [a, b, c] = v, tx = 2 * (y * c - z * b), ty = 2 * (z * a - x * c), tz = 2 * (x * b - y * a);
  return [a + w * tx + y * tz - z * ty, b + w * ty + z * tx - x * tz, c + w * tz + x * ty - y * tx];
};
function first(f) { // first frame of a 0x12
  const d = f.d, flags = d.readUInt32LE(4), n = d.readUInt32LE(8); if (!n) return { s: 1, t: [0, 0, 0], q: [1, 0, 0, 0] };
  let q, t, s;
  if (flags & 8) { q = [0, 2, 4, 6].map(i => d.readInt16LE(12 + i)); t = [8, 10, 12].map(i => d.readInt16LE(12 + i) / 256); s = d.readInt16LE(26) / 256; if (!s) { t = [0, 0, 0]; s = 1; } }
  else { s = d.readFloatLE(12); t = [16, 20, 24].map(i => d.readFloatLE(i)); q = [28, 32, 36, 40].map(i => d.readFloatLE(i)); }
  const l = Math.hypot(...q) || 1; return { s, t, q: q.map(v => v / l) };
}
function models(w) {
  const out = new Map();
  for (const f of w.frags) if (f && f.type === 0x10) {
    const d = f.d, flags = d.readUInt32LE(4), n = d.readUInt32LE(8); let p = 16; if (flags & 1) p += 12; if (flags & 2) p += 4;
    const bones = [];
    for (let i = 0; i < n; i++) { const track = d.readUInt32LE(p + 8), mesh = d.readUInt32LE(p + 12), c = d.readUInt32LE(p + 16); const kids = []; for (let k = 0; k < c; k++) kids.push(d.readUInt32LE(p + 20 + k * 4)); p += 20 + c * 4; bones.push({ track, mesh, kids, parent: -1 }); }
    bones.forEach((b, i) => b.kids.forEach(k => { if (bones[k]) bones[k].parent = i; }));
    for (const b of bones) { const tr = w.frags[b.track]; b.pose = tr && tr.type === 0x13 ? first(w.frags[tr.d.readUInt32LE(4)]) : { s: 1, t: [0, 0, 0], q: [1, 0, 0, 0] }; }
    const pose = (b, v) => { for (let i = b; i >= 0; i = bones[i].parent) { const o = bones[i].pose; v = turn(o.q, v.map(c => c * o.s)).map((c, k) => c + o.t[k]); } return v; };
    const range = { file: [1e9, -1e9], centerLate: [1e9, -1e9], none: [1e9, -1e9] }, boxes = [];
    const take = (r, z) => { if (z < r[0]) r[0] = z; if (z > r[1]) r[1] = z; };
    const use = (ref, bone) => {
      const r = w.frags[ref]; if (!r) return; const m = r.type === 0x2D ? w.frags[r.d.readUInt32LE(4)] : r; if (!m || m.type !== 0x36) return;
      const e = m.d, c = [28, 32, 36].map(i => e.readFloatLE(i - 4)), nv = e.readInt16LE(76), uv = e.readInt16LE(78), no = e.readInt16LE(80), co = e.readInt16LE(82), po = e.readInt16LE(84), pc = e.readInt16LE(86), scale = 1 / (1 << e.readInt16LE(94));
      let of = Array(nv).fill(bone);
      if (bone < 0) { let q = 96 + nv * 6 + uv * (w.late ? 8 : 4) + no * 3 + co * 4 + po * 8, v = 0; for (let i = 0; i < pc; i++, q += 4) for (let k = e.readInt16LE(q); k > 0; k--) of[v++] = e.readInt16LE(q + 2); }
      const used = new Set(); { let q = 96 + nv * 6 + uv * (w.late ? 8 : 4) + no * 3 + co * 4; for (let i = 0; i < po; i++, q += 8) for (const k of [2, 4, 6]) used.add(e.readUInt16LE(q + k)); }
      for (let i = 0; i < nv; i++) { if (!used.has(i)) continue; const v = [0, 2, 4].map(k => e.readInt16LE(96 + i * 6 + k) * scale), whole = v.map((a, k) => a + c[k]);
        take(range.none, whole[2]); take(range.file, pose(of[i], whole)[2]); take(range.centerLate, pose(of[i], v)[2] + c[2]); }
    };
    bones.forEach((b, i) => { if (b.mesh) use(b.mesh, i); });
    if (flags & 0x200) { const k = d.readUInt32LE(p); for (let i = 0; i < k; i++) use(d.readUInt32LE(p + 4 + i * 4), -1); }
    const nm = w.name(d.readInt32LE(0)).toLowerCase().replace('_hs_def', ''); if (!out.has(nm) && range.file[0] < 1e8) out.set(nm, { range, bones: n });
  }
  return out;
}
function extracted(file) {
  const out = new Map(); if (!fs.existsSync(file)) return out;
  const g = JSON.parse(fs.readFileSync(file, 'utf8')), b = fs.readFileSync(file.replace(/gltf$/, 'bin'));
  for (const n of g.nodes) if (n.mesh !== undefined) {
    const m = g.meshes[n.mesh], name = (m.name || '').replace(/\.\d+$/, '').toLowerCase(); if (out.has(name)) { out.get(name).placed++; continue; }
    const r = [1e9, -1e9]; for (const p of m.primitives) { const a = g.accessors[p.attributes.POSITION], v = g.bufferViews[a.bufferView], i = g.accessors[p.indices], iv = g.bufferViews[i.bufferView], s = i.componentType === 5125 ? 4 : 2;
      for (let k = 0; k < i.count; k++) { const at = (iv.byteOffset || 0) + (i.byteOffset || 0) + k * s, c = s === 4 ? b.readUInt32LE(at) : b.readUInt16LE(at), y = b.readFloatLE((v.byteOffset || 0) + (a.byteOffset || 0) + c * (v.byteStride || 12) + 4); if (y < r[0]) r[0] = y; if (y > r[1]) r[1] = y; } }
    out.set(name, { r, placed: 1 });
  }
  return out;
}
const same = (a, b) => a && Math.abs(a[0] - b[0]) < .35 && Math.abs(a[1] - b[1]) < .35, say = r => r ? r.map(v => v.toFixed(1)).join('..') : 'none', sum = {}, said = new Set();
for (const zone of only ? only.split(',') : fs.readdirSync(path.join(trial, into)).filter(z => fs.existsSync(path.join(trial, into, z, 'Zone')))) {
  const old = extracted(path.join(now, into, zone, 'Zone', zone + '.gltf')), fresh = extracted(path.join(trial, into, zone, 'Zone', zone + '.gltf'));
  for (const part of ['_obj', '_2_obj']) {
    const file = path.join(eq, zone + part + '.s3d'); if (!fs.existsSync(file)) continue;
    const w = archive(file).find(f => f.name === zone + part + '.wld'); if (!w) { console.log(zone + part + ' has no wld'); continue; }
    for (const [name, m] of models(wld(w.data()))) {
      const o = old.get(name), f = fresh.get(name); if (!o && !f) continue;
      const way = r => !r ? 'absent' : same(r, m.range.file) ? 'as in EverQuest' : same(r, m.range.centerLate) ? 'center not turned with the bone' : same(r, m.range.none) ? 'bones ignored' : 'something else';
      const k = `now: ${way(o?.r)}; trial: ${way(f?.r)}`; sum[k] = sum[k] || { models: 0, placed: 0 }; sum[k].models++; sum[k].placed += (o || f).placed;
      const line = `${name} EverQuest ${say(m.range.file)} | now ${say(o?.r)} (${way(o?.r)}) | trial ${say(f?.r)} (${way(f?.r)})`;
      if (o && (way(o.r) !== 'as in EverQuest' || f && way(f.r) !== 'as in EverQuest') && !said.has(line)) { said.add(line); console.log(zone + ': ' + line); }
    }
  }
}
console.log(JSON.stringify(sum, null, 1));
