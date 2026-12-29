// node lost.cjs <present assets> <trial assets>: every object that the trial has no longer, and whether EverQuest's own list has it there.
const fs = require('fs'), path = require('path'), [,, now, trial] = process.argv;
const model = n => n.replace(/\.\d+$/, '').toLowerCase();
function objects(file) {
  const g = JSON.parse(fs.readFileSync(file, 'utf8'));
  return g.nodes.filter(n => n.mesh !== undefined).map(n => ({ name: model(g.meshes[n.mesh].name || n.name || ''), p: n.matrix ? n.matrix.slice(12, 15) : (n.translation || [0, 0, 0]) }));
}
const near = (a, b, d) => Math.hypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]) <= d;
let all = 0, wrong = 0;
for (const into of ['world', 'quarm']) for (const zone of fs.existsSync(path.join(trial, into)) ? fs.readdirSync(path.join(trial, into)) : []) {
  const at = a => path.join(a, into, zone, 'Zone'), old = path.join(at(now), zone + '.gltf'), fresh = path.join(at(trial), zone + '.gltf');
  if (!fs.existsSync(old) || !fs.existsSync(fresh)) continue;
  const before = objects(old), after = objects(fresh), grid = new Map();
  for (const o of after) { const k = o.name; if (!grid.has(k)) grid.set(k, []); grid.get(k).push(o.p); }
  const lists = [now, trial].map(a => path.join(at(a), 'object_instances.txt')).map(f => fs.existsSync(f) ? fs.readFileSync(f, 'utf8').split(/\r?\n/).filter(l => l && l[0] !== '#').map(l => l.split(',')).map(p => ({ name: p[0].trim().toLowerCase(), p: [-p[1] * .1, p[2] * .1, p[3] * .1] })) : null);
  const lost = before.filter(o => !(grid.get(o.name) || []).some(p => near(p, o.p, .03)));
  let extra = 0, listed = 0, moved = 0, other = [];
  for (const o of lost) {
    const here = l => (l || []).filter(p => near(p.p, o.p, .03));
    if (here(lists[1]).some(p => p.name === o.name)) { listed++; other.push(o.name + ' listed'); continue; }
    const kin = here(lists[1]).filter(p => o.name.startsWith(p.name));
    if (kin.length && kin.some(k => after.some(a => near(a.p, o.p, .03) && (a.name === k.name || a.name.startsWith(k.name))))) extra++;
    else other.push(o.name + ' at ' + o.p.map(v => v.toFixed(2)) + ' list: ' + here(lists[1]).map(p => p.name).join('/'));
  }
  const gone = (lists[1] || []).filter(p => !after.some(a => near(a.p, p.p, .03)));
  all += lost.length; wrong += lost.length - extra;
  console.log(`${zone}: lost ${lost.length}, extras of the old prefix fault ${extra}, not explained ${lost.length - extra}; in the list ${lists[1]?.length}, without any object in the trial ${gone.length} (now ${(lists[0] || []).filter(p => !before.some(a => near(a.p, p.p, .03))).length}) ${[...new Set(gone.map(p => p.name))].slice(0, 8)}`);
  for (const line of [...new Set(other)].slice(0, 8)) console.log('   ' + line);
}
console.log(`${all} lost, ${wrong} not explained`);
