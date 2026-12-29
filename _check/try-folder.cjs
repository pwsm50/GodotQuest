// node try-folder.cjs <present assets> <new folder> zone,zone: an assets folder for a try. The named zones are copied, everything else is
// named by its full path in a copy of the manifest, so that nothing there can be changed.
const fs = require('fs'), path = require('path'), [,, now, to, zones] = process.argv;
const own = new Set(zones.split(','));
const m = JSON.parse(fs.readFileSync(path.join(now, 'manifest.json'), 'utf8'));
const isPath = v => typeof v === 'string' && /^(world|quarm|held|lantern)\//.test(v);
const full = v => isPath(v) ? path.join(now, v).replace(/\\/g, '/') : Array.isArray(v) ? v.map(full) : v && typeof v === 'object' ? Object.fromEntries(Object.entries(v).map(([k, x]) => [k, full(x)])) : v;
for (const key of Object.keys(m)) m[key] = key === 'zones' ? Object.fromEntries(Object.entries(m.zones).filter(([z]) => own.has(z)).map(([z, v]) => [z, own.has(z) ? v : full(v)])) : full(m[key]);
fs.mkdirSync(to, { recursive: true });
fs.writeFileSync(path.join(to, 'manifest.json'), JSON.stringify(m));
for (const z of own) for (const into of ['world', 'quarm']) if (fs.existsSync(path.join(now, into, z, 'Zone'))) fs.cpSync(path.join(now, into, z, 'Zone'), path.join(to, into, z, 'Zone'), { recursive: true });
