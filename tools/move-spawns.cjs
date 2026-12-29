// Gives some spawns of a zone another place and range, where this game departs from the data on purpose.
//
//   node tools/move-spawns.cjs <zone>...
//
// The rules are under "ranges" in population-rules.json: a name, the box as in the population files (server x from and to,
// y from and to, shortest and longest pause) and the new place of every spawn by its id. A spawn keeps its id, timer and
// roll. build-populations.cjs applies the same rules at its end, so a new import keeps them. Run alone, this changes the
// population file, needs no dump, and changes nothing the second time.
const fs = require('node:fs'), path = require('node:path');

/** Groups with another range are numbered from here on, plus their old number. One group can only go to one range. */
const FIRST = 1_000_000_000;

function move(rules, groups, points) {
    for (const { name, box, at } of rules ?? []) {
        const left = new Set(Object.keys(at));
        for (const p of points) {
            const place = at[p.id];
            if (!place) continue;
            left.delete(String(p.id));
            const [x, y, floor] = place;
            // Group numbers of the databases stay below FIRST.
            const from = String(Number(p.g) % FIRST);
            p.g = String(FIRST + Number(from));
            groups[p.g] ??= { ...groups[from], box };
            p.at = [x, y, Math.round((floor + 5) * 100) / 100, p.at[3]];
            p.floor = floor;
            delete p.grid;
        }
        if (left.size) throw Error(`the range ${name} names unknown spawns: ${[...left]}`);
    }
    // A group that has lost all its spawns goes too.
    const used = new Set(points.map(p => p.g));
    if (rules) for (const g of Object.keys(groups)) if (!used.has(g)) delete groups[g];
}
module.exports = move;

if (require.main === module) for (const zone of process.argv.slice(2)) {
    const file = path.join(__dirname, '../Scripts/Game/Content/Populations', zone + '.json');
    const rules = JSON.parse(fs.readFileSync(path.join(__dirname, 'population-rules.json'), 'utf8')).zones[zone]?.ranges;
    if (!rules) throw Error(`no ranges for ${zone}`);
    let text = fs.readFileSync(file, 'utf8');
    const data = JSON.parse(text);
    move(rules, data.groups, data.points);
    const lines = o => '{\n' + Object.entries(o).map(([k, v]) => JSON.stringify(k) + ':' + JSON.stringify(v)).join(',\n') + '\n}';
    const swap = (from, to, by) => { const a = text.indexOf(from), b = text.indexOf(to, a); if (a < 0 || b < 0) throw Error('unknown layout'); text = text.slice(0, a) + from + by + text.slice(b); };
    swap('"groups":', ',\n"grids":', lines(data.groups));
    swap('"points":[\n', '\n]}', data.points.map(p => JSON.stringify(p)).join(',\n'));
    JSON.parse(text);
    fs.writeFileSync(file, text);
}
