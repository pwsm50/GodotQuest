// Brings up creatures that a database puts on the bottom of the invisible box around a zone, far under the land.
//
//   node tools/raise-spawns.cjs <zone>...
//
// Only for zones with "raise" in population-rules.json, which are open country: in a dungeon the lowest floor can be a real
// one. Places, and stops of routes that lie
// at the bottom as a whole, get the height of the ground above. Roamers with a range come up
// on the ground by themselves. build-populations.cjs does the same at its end. Run alone, this changes the population file and
// needs only the collision mesh. The second time it changes nothing.
const fs = require('node:fs'), path = require('node:path');
const num = v => Math.round(v * 100) / 100;

/** @returns how many places and stops were raised */
function raise(points, grids, groups, mesh) {
    const at = (x, y) => mesh.heights(-y / 10, x / 10), stops = Object.values(grids).flatMap(g => g.w);
    const bottom = Math.min(...[...points.map(p => p.at), ...stops].flatMap(([x, y]) => at(x, y).slice(0, 1)));
    /** The ground above a place at the bottom. The highest surface of all is the lid of the box. */
    const above = ([x, y, z]) => z - bottom > 12 ? null : at(x, y).slice(0, -1).find(h => h > bottom + 100) ?? null;
    let count = 0;
    for (const p of points) {
        const ground = groups[p.g].box ? null : above(p.at);
        if (ground == null) continue;
        p.at[2] = num(ground + 5);
        p.floor = ground;
        count++;
    }
    // A route that only touches the bottom leads into a real pit, as in the Overthere.
    for (const w of Object.values(grids).filter(g => g.w.every(s => s[2] - bottom <= 12)).flatMap(g => g.w)) {
        const ground = above(w);
        if (ground == null) continue;
        w[2] = num(ground + 5);
        count++;
    }
    return count;
}
module.exports = raise;

if (require.main === module) for (const zone of process.argv.slice(2)) {
    const file = path.join(__dirname, '../Scripts/Game/Content/Populations', zone + '.json');
    if (!JSON.parse(fs.readFileSync(path.join(__dirname, 'population-rules.json'), 'utf8')).zones[zone]?.raise) throw Error(`no "raise" for ${zone}`);
    const mesh = require('../docs/research/zone-populations/tools/mesh.cjs').load(require('./eq-assets.cjs'), zone);
    if (!mesh) throw Error(`${zone} has no collision mesh`);
    let text = fs.readFileSync(file, 'utf8');
    const data = JSON.parse(text), count = raise(data.points, data.grids, data.groups, mesh);
    const swap = (from, to, by) => { const a = text.indexOf(from), b = text.indexOf(to, a); if (a < 0 || b < 0) throw Error('unknown layout'); text = text.slice(0, a) + from + by + text.slice(b); };
    swap('"grids":{\n', '\n}', Object.entries(data.grids).map(([k, v]) => JSON.stringify(k) + ':' + JSON.stringify(v)).join(',\n'));
    swap('"points":[\n', '\n]}', data.points.map(p => JSON.stringify(p)).join(',\n'));
    JSON.parse(text);
    fs.writeFileSync(file, text);
    console.log(`${zone}: ${count} places and stops raised`);
}
