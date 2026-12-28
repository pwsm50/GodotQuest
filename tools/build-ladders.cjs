// Measures every ladder that EverQuest placed in a zone and writes Scripts/Game/Content/Ladders.json: where a climber
// goes up, on which side, and where they step off. Reads only what tools/EqExtractor made. Usage:
//   node tools/build-ladders.cjs [assets folder] [zone,zone]
// With zones named it only prints what it finds. LADDER_REPORT=1 prints every ladder.
const fs = require('node:fs'), path = require('node:path');

// The rungs in each model's own units: from the lowest point to the highest, half the width, and the way the rungs face.
// Models named ladder<number> and the one of the Acrylia Caverns stand along Y and face X, so their bounds say it all.
const SHAPES = {
  laddercb101: { from: [1.83, -13, 1.8], to: [1.83, 11.9, 1.8], half: 1.9, face: [0, 0, 1], thick: .25 },
  ladderglkout: { from: [-10.9, -10, 0], to: [-.6, 35, 0], half: 3, face: [1, 0, 0], thick: 1 },
  glkoutladder: { from: [-10.9, -10, 0], to: [-.6, 35, 0], half: 3, face: [1, 0, 0], thick: 1 },
};
// The extracted files count ten EverQuest feet as one. Everything here is in meters, as in the game.
const METERS = 3.048, RADIUS = .34, HEIGHT = 1.8, STEEP = .7;
const sub = (a, b) => a.map((v, i) => v - b[i]), add = (a, b, k = 1) => a.map((v, i) => v + b[i] * k), dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]], len = a => Math.hypot(...a), unit = a => a.map(v => v / len(a));
const round = (v, n = 3) => +v.toFixed(n);

/** The closest point of a triangle (Ericson, Real-Time Collision Detection). */
function closest(p, [a, b, c]) {
  const ab = sub(b, a), ac = sub(c, a), ap = sub(p, a), d1 = dot(ab, ap), d2 = dot(ac, ap); if (d1 <= 0 && d2 <= 0) return a;
  const bp = sub(p, b), d3 = dot(ab, bp), d4 = dot(ac, bp); if (d3 >= 0 && d4 <= d3) return b;
  const vc = d1 * d4 - d3 * d2; if (vc <= 0 && d1 >= 0 && d3 <= 0) return add(a, ab, d1 / (d1 - d3 || 1));
  const cp = sub(p, c), d5 = dot(ab, cp), d6 = dot(ac, cp); if (d6 >= 0 && d5 <= d6) return c;
  const vb = d5 * d2 - d1 * d6; if (vb <= 0 && d2 >= 0 && d6 <= 0) return add(a, ac, d2 / (d2 - d6 || 1));
  const va = d3 * d6 - d5 * d4; if (va <= 0 && d4 - d3 >= 0 && d5 - d6 >= 0) return add(b, sub(c, b), (d4 - d3) / (d4 - d3 + d5 - d6 || 1));
  const k = 1 / (va + vb + vc || 1); return add(add(a, ab, vb * k), ac, vc * k);
}

function crosses(o, to, [a, b, c]) {
  const d = sub(to, o), e = sub(b, a), f = sub(c, a), h = cross(d, f), det = dot(e, h); if (Math.abs(det) < 1e-9) return false;
  const s = sub(o, a), u = dot(s, h) / det; if (u < 0 || u > 1) return false;
  const q = cross(s, e), v = dot(d, q) / det; if (v < 0 || u + v > 1) return false;
  const t = dot(f, q) / det; return t >= 0 && t <= 1;
}

function floorAt(x, z, [a, b, c]) {
  // In a ceiling d is negative.
  const d = (b[2] - c[2]) * (a[0] - c[0]) + (c[0] - b[0]) * (a[2] - c[2]); if (d < 1e-9) return null;
  const u = ((b[2] - c[2]) * (x - c[0]) + (c[0] - b[0]) * (z - c[2])) / d, v = ((c[2] - a[2]) * (x - c[0]) + (a[0] - c[0]) * (z - c[2])) / d;
  if (u < -1e-5 || v < -1e-5 || u + v > 1.00001) return null;
  return Math.abs(cross(unit(sub(b, a)), sub(c, a))[1]) < .5 * len(cross(unit(sub(b, a)), sub(c, a))) ? null : u * a[1] + v * b[1] + (1 - u - v) * c[1];
}

function measure(dir, zone) {
  const g = JSON.parse(fs.readFileSync(path.join(dir, zone + '.gltf')));
  const placed = g.nodes.filter(n => n.mesh != null && /ladder/i.test(g.meshes[n.mesh].name ?? ''));
  if (!placed.length) return [];
  const { nodes, toScene: t } = JSON.parse(fs.readFileSync(path.join(dir, zone + '_regions.json')));
  const axis = [0, 4, 8].map(o => [t[o], t[o + 1], t[o + 2], t[o] ** 2 + t[o + 1] ** 2 + t[o + 2] ** 2]);
  const wet = at => {
    const p = at.map(v => v / METERS), q = axis.map(a => ((p[0] - t[12]) * a[0] + (p[1] - t[13]) * a[1] + (p[2] - t[14]) * a[2]) / a[3]);
    let i = 0; while (i >= 0 && nodes[i]?.n) { const n = nodes[i]; i = n.n[0] * q[0] + n.n[1] * q[1] + n.n[2] * q[2] + n.d > 0 ? n.front : n.back; }
    return (nodes[i]?.types ?? []).some(r => /water|lava/.test(r));
  };

  const ladders = placed.map(node => {
    const name = g.meshes[node.mesh].name.toLowerCase().replace(/\.\d+$/, ''), m = node.matrix.map((v, i) => i % 4 < 3 ? v * METERS : v);
    const at = p => [0, 1, 2].map(r => m[r] * p[0] + m[r + 4] * p[1] + m[r + 8] * p[2] + m[r + 12]);
    const way = p => sub(at(p), at([0, 0, 0]));
    const bounds = g.meshes[node.mesh].primitives.map(p => g.accessors[p.attributes.POSITION]);
    const lo = [0, 1, 2].map(i => Math.min(...bounds.map(b => b.min[i]))), hi = [0, 1, 2].map(i => Math.max(...bounds.map(b => b.max[i])));
    const mid = i => (lo[i] + hi[i]) / 2;
    const shape = SHAPES[name] ?? { from: [mid(0), lo[1], mid(2)], to: [mid(0), hi[1], mid(2)], half: (hi[2] - lo[2]) / 2, face: [1, 0, 0], thick: (hi[0] - lo[0]) / 2 };
    const across = shape.face[0] ? [0, 0, 1] : [1, 0, 0], corners = [];
    for (const x of [lo[0], hi[0]]) for (const y of [lo[1], hi[1]]) for (const z of [lo[2], hi[2]]) corners.push(at([x, y, z]));
    let from = at(shape.from), to = at(shape.to); if (from[1] > to[1]) [from, to] = [to, from];
    const inv = p => { const q = sub(p, [m[12], m[13], m[14]]); return [0, 1, 2].map(c => { const a = [m[c * 4], m[c * 4 + 1], m[c * 4 + 2]]; return dot(q, a) / dot(a, a); }); };
    const own = tri => tri.every(p => inv(p).every((v, i) => v > lo[i] - .15 && v < hi[i] + .15));
    return { name: g.meshes[node.mesh].name, from, to, half: shape.half * len(way(across)), thick: shape.thick * len(way(shape.face)), across: unit(way(across)), corners, own, near: [], poles: [] };
  });

  // The solid ground around each of them.
  const V = [];
  for (const l of fs.readFileSync(path.join(dir, zone + '_collision.obj'), 'latin1').split('\n')) {
    if (l[0] === 'v' && l[1] === ' ') { const p = l.split(' '); V.push([p[1] * METERS, p[2] * METERS, p[3] * METERS]); continue; }
    if (l[0] !== 'f') continue;
    const tri = l.split(' ').slice(1, 4).map(i => V[parseInt(i) - 1]);
    // Rungs do not stand in the climber's way.
    const rungs = ladders.some(q => q.own(tri));
    for (const q of ladders) {
      let apart = false;
      for (let i = 0; i < 3 && !apart; i++) {
        const pad = i === 1 ? 6 : 4, lo = Math.min(...q.corners.map(c => c[i])) - pad, hi = Math.max(...q.corners.map(c => c[i])) + pad;
        apart = tri.every(p => p[i] < lo) || tri.every(p => p[i] > hi);
      }
      if (!apart) (rungs ? q.poles : q.near).push(tri);
    }
  }

  return ladders.map(q => {
    const rise = sub(q.to, q.from), up = unit(rise);
    if (up[1] < STEEP) return { name: q.name, why: 'lies on the ground' };
    // Level and square to the rungs.
    const flat = unit([q.across[2], 0, -q.across[0]]);
    const free = (feet, r = RADIUS, lift = .12, from = q.near) => {
      for (let y = r + lift; y <= HEIGHT - r + .001; y += .14) { const p = [feet[0], feet[1] + y, feet[2]]; for (const tri of from) if (len(sub(p, closest(p, tri))) < r) return false; }
      return true;
    };
    const open = (a, b) => !q.near.some(tri => crosses(a, b, tri));
    const floors = (x, z) => q.near.map(tri => floorAt(x, z, tri)).filter(y => y !== null);
    const along = (y, side, gap) => { const p = add(q.from, rise, (y - q.from[1]) / rise[1]); return [p[0] + flat[0] * side * gap, y, p[2] + flat[2] * side * gap]; };
    let best = null;
    for (const side of [1, -1]) for (const gap of [q.thick + RADIUS + .06]) {
      // The ground at the foot, or the end of the ladder where it hangs or stands in deep water.
      const low = along(q.from[1], side, gap), ground = floors(low[0], low[2]).filter(y => y > q.from[1] - 3 && y < q.from[1] + Math.min(1.8, rise[1] / 2)).sort((a, b) => b - a)[0];
      const foot = Math.max(q.from[1], ground ?? -1e9), hang = ground === undefined ? null : foot - ground;
      let exits = [];
      for (let far = 0; far <= 2.4; far += .15) for (let turn = 0; turn < (far ? 24 : 1); turn++) {
        const angle = turn * Math.PI / 12, dir = [Math.cos(angle), 0, Math.sin(angle)], top = along(q.to[1], side, gap);
        const x = top[0] + dir[0] * far, z = top[2] + dir[2] * far;
        for (const y of floors(x, z)) {
          if (y < q.to[1] - 4.5 || y > q.to[1] + .9 || y < foot + 1) continue;
          const rail = along(y, side, gap), away = Math.hypot(x - rail[0], z - rail[2]); if (away > 2.2) continue;
          const ahead = away < .01 ? 0 : -side * ((x - rail[0]) * flat[0] + (z - rail[2]) * flat[2]) / away;
          exits.push({ at: [x, y, z], cost: away + (1 - ahead) * .5 + Math.abs(y - q.to[1]) * .15, rail });
        }
      }
      exits.sort((a, b) => a.cost - b.cost);
      exits = exits.filter(e => free([e.at[0], e.at[1] + .02, e.at[2]]) && [.5, 1, 1.5].every(h => open(add(e.rail, [0, h, 0]), add(e.at, [0, h, 0]))));
      // Poles that stick out above the floor would throw off whoever stands in them.
      const firm = (at, r) => [[r, 0], [-r, 0], [0, r], [0, -r]].every(([x, z]) => floors(at[0] + x, at[2] + z).some(y => Math.abs(y - at[1]) < .3));
      const roomy = r => exits.find(e => e.cost < exits[0].cost + .8 && firm(e.at, r * .6) && [q.near, q.poles].every(from => free([e.at[0], e.at[1] + .02, e.at[2]], r, .12, from)));
      // An ogre is .54 wide.
      let exit = roomy(.55) ?? roomy(.3) ?? exits[0];
      let end = exit ? exit.at[1] : q.to[1], clear = 0, all = 0, blocked = [];
      for (let y = foot; y <= end + .001; y += .25) { all++; if (free(along(y, side, gap), .25, .15)) clear++; else blocked.push(round(y - foot, 1)); }
      let through = true; for (let y = foot; y < end; y += .5) if (!open(add(along(y, side, gap), [0, .9, 0]), add(along(Math.min(end, y + .5), side, gap), [0, .9, 0]))) through = false;
      // Some end under a closed ceiling. The climber stops with the head below it.
      if (!through) { exit = undefined; let y = foot; while (y + .1 <= q.to[1] && free(along(y + .1, side, gap), .25, .15)) y += .1; end = y; }
      const lean = side * (flat[0] * up[0] + flat[2] * up[2]);
      const score = (exit ? 2 : 0) + clear / all * 2 + (through ? 1.5 : 0) - lean - (hang ?? .3) * .2 - (exit ? exit.cost * .2 : 0);
      if (!best || score > best.score) best = { score, side, gap, foot, hang, exit, end, clear: clear / all, through, blocked, wet: wet(add(along(foot, side, gap), [0, .3, 0])) };
    }
    const b = best, low = along(b.foot, b.side, b.gap), high = along(b.end, b.side, b.gap);
    if (b.end - b.foot < 1) return { name: q.name, why: 'has no room to climb' };
    const row = { zone, low: low.map(v => round(v, 2)), high: high.map(v => round(v, 2)), face: [round(-b.side * flat[0]), round(-b.side * flat[2])], half: round(q.half, 2) };
    if (b.exit) row.off = b.exit.at.map(v => round(v, 2));
    return { name: q.name, row, ...b };
  });
}

const assets = process.argv[2] ?? path.join(process.env.APPDATA, 'CampCheck', 'eq-assets'), only = process.argv[3]?.split(','), rows = [];
let count = 0, left = 0;

/** Ladders that go on where another one ends, on the same side, are one ladder. */
function joined(found) {
  const on = (a, b) => a !== b && a.row && b.row && !a.row.off && dot([a.row.face[0], 0, a.row.face[1]], [b.row.face[0], 0, b.row.face[1]]) > .98
    && a.through && b.row.low[1] > a.row.low[1] + 2 && b.row.low[1] < a.row.high[1] + 1 && Math.hypot(b.row.low[0] - a.row.high[0], b.row.low[2] - a.row.high[2]) < 1.2 && b.row.high[1] > a.row.high[1] + 2;
  for (;;) {
    const a = found.find(x => found.some(y => on(x, y))); if (!a) return found;
    const b = found.find(y => on(a, y)), row = { ...b.row, low: a.row.low };
    found = [...found.filter(x => x !== a && x !== b), { ...b, name: a.name + '+' + b.name, row, foot: a.foot, hang: a.hang, wet: a.wet }];
  }
}

for (const from of fs.readdirSync(assets).sort()) for (const zone of fs.statSync(path.join(assets, from)).isDirectory() ? fs.readdirSync(path.join(assets, from)).sort() : []) {
  const dir = path.join(assets, from, zone, 'Zone');
  if (only && !only.includes(zone) || !fs.existsSync(path.join(dir, zone + '.gltf')) || !fs.existsSync(path.join(dir, zone + '_collision.obj'))) continue;
  count++;
  for (const l of joined(measure(dir, zone))) {
    const text = l.why ?? `${round(l.end - l.foot, 1)} m, ${l.exit ? 'off ' + round(l.exit.cost, 1) : 'NO WAY OFF'}, clear ${Math.round(l.clear * 100)}%${l.through ? '' : ', SOMETHING IN THE WAY'}, ${l.wet ? 'in water' : l.hang === null ? 'NO GROUND' : `ground ${round(l.hang, 1)} below`} at ${l.row.low}`;
    if (process.env.LADDER_REPORT || only) console.log(zone, l.name, text, l.blocked?.length ? `blocked at ${l.blocked}` : '');
    if (l.row) rows.push(l.row); else left++;
  }
}
rows.sort((a, b) => a.zone < b.zone ? -1 : a.zone > b.zone ? 1 : 0);
console.log(`${rows.length} ladders in ${new Set(rows.map(r => r.zone)).size} of ${count} zones, ${left} left out`);
if (!only) fs.writeFileSync(path.join(__dirname, '..', 'Scripts', 'Game', 'Content', 'Ladders.json'), '[\n' + rows.map(r => JSON.stringify(r)).join(',\n') + '\n]\n');
