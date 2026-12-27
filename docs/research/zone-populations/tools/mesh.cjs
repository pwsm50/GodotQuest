// Reads the locally extracted collision mesh and region tree (never the EQ installation).
// Scene units are 10 EQ units. Used to test coordinate transforms and to find supporting floors.
const fs = require('node:fs'), path = require('node:path');
const CONVENTIONS = [ // scene (sx, sz) from server (x, y), before dividing by 10
  ['-x','y',(x,y)=>[-x,y]], ['x','y',(x,y)=>[x,y]], ['-x','-y',(x,y)=>[-x,-y]], ['x','-y',(x,y)=>[x,-y]],
  ['-y','x',(x,y)=>[-y,x]], ['y','x',(x,y)=>[y,x]], ['-y','-x',(x,y)=>[-y,-x]], ['y','-x',(x,y)=>[y,-x]]];
function load(assets, zone) {
  // quarm holds the zones that only the client of December 2002 has.
  const dir = ['world', 'quarm'].map(from => path.join(assets, from, zone, 'Zone')).find(d => fs.existsSync(d)) ?? '', file = path.join(dir, zone + '_collision.obj');
  if (!fs.existsSync(file)) return null;
  const V = [], T = [];
  for (const line of fs.readFileSync(file, 'latin1').split('\n')) {
    if (line[0] === 'v' && line[1] === ' ') { const p = line.split(' '); V.push(+p[1], +p[2], +p[3]); }
    else if (line[0] === 'f') { const p = line.split(' '); T.push(parseInt(p[1]) - 1, parseInt(p[2]) - 1, parseInt(p[3]) - 1); }
  }
  const CELL = 4, cells = new Map(); // scene units
  for (let t = 0; t < T.length; t += 3) {
    const a = T[t]*3, b = T[t+1]*3, c = T[t+2]*3;
    const x0 = Math.floor(Math.min(V[a],V[b],V[c])/CELL), x1 = Math.floor(Math.max(V[a],V[b],V[c])/CELL);
    const z0 = Math.floor(Math.min(V[a+2],V[b+2],V[c+2])/CELL), z1 = Math.floor(Math.max(V[a+2],V[b+2],V[c+2])/CELL);
    if (x1-x0 > 60 || z1-z0 > 60) continue; // wider than 2400 EQ units: zone bounding box, sky or backdrop
    for (let i = x0; i <= x1; i++) for (let j = z0; j <= z1; j++) { const k = i*100003+j; let l = cells.get(k); if (!l) cells.set(k, l = []); l.push(t); }
  }
  // All surface heights (EQ units) at a scene position, walls excluded, merged within 1 unit.
  function heights(sx, sz) {
    const l = cells.get(Math.floor(sx/CELL)*100003 + Math.floor(sz/CELL)); if (!l) return [];
    const h = [];
    for (const t of l) {
      const a = T[t]*3, b = T[t+1]*3, c = T[t+2]*3;
      const d = (V[b+2]-V[c+2])*(V[a]-V[c]) + (V[c]-V[b])*(V[a+2]-V[c+2]); if (Math.abs(d) < 1e-9) continue;
      const u = ((V[b+2]-V[c+2])*(sx-V[c]) + (V[c]-V[b])*(sz-V[c+2]))/d, v = ((V[c+2]-V[a+2])*(sx-V[c]) + (V[a]-V[c])*(sz-V[c+2]))/d;
      if (u < -1e-5 || v < -1e-5 || u+v > 1+1e-5) continue;
      h.push(10*(u*V[a+1] + v*V[b+1] + (1-u-v)*V[c+1]));
    }
    return h.sort((p,q)=>p-q).filter((y,i,s)=>!i || y - s[i-1] > 1).map(y=>Math.round(y*10)/10);
  }
  let regions = null; const rf = path.join(dir, zone + '_regions.json');
  if (fs.existsSync(rf)) regions = JSON.parse(fs.readFileSync(rf, 'utf8'));
  function region(sx, sy, sz) { // types of the BSP leaf at a scene point
    if (!regions) return null; const p = [-10*sx, 10*sz, 10*sy]; let i = 0;
    while (i >= 0 && regions.nodes[i] && regions.nodes[i].n) { const n = regions.nodes[i]; i = n.n[0]*p[0]+n.n[1]*p[1]+n.n[2]*p[2]+n.d > 0 ? n.front : n.back; }
    return i < 0 ? ['outside'] : regions.nodes[i]?.types ?? null;
  }
  return { heights, region, triangles: T.length/3 };
}
// Support = a surface between 10 units below and 3 above the recorded origin.
const support = (h, z) => { let best = null; for (const y of h) if (y <= z+3 && y >= z-10 && (best === null || y > best)) best = y; return best; };
function testConventions(mesh, pts) {
  return CONVENTIONS.map(([sx, sz, f]) => { let ok = 0; const gaps = []; for (const p of pts) { const [a,b] = f(p.x,p.y), s = support(mesh.heights(a/10,b/10), p.z); if (s !== null) { ok++; gaps.push(p.z - s); } }
    // Points standing on real floors share one typical origin height, so also count those within 1.5 units of the median gap.
    gaps.sort((q,w)=>q-w); const mid = gaps[gaps.length>>1] ?? 0, tight = gaps.filter(g => Math.abs(g-mid) <= 1.5).length; return { sceneX: sx, sceneZ: sz, supported: ok, tight, tested: pts.length, f }; }).sort((a,b)=>b.supported-a.supported || b.tight-a.tight);
}
module.exports = { load, support, testConventions };
