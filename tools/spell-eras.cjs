// Tells which expansion a spell came to a class with, from the dated client files of github.com/dbsanfte/eq-archives (spdat/).
//   const eraOf = require('./spell-eras.cjs')(<folder with the spdat.YYYY.MM.DD.eff files>);  eraOf(spell number, class number 1 to 15, level)
// 0 classic, 1 Kunark, 2 Velious, 3 Luclin, 4 Planes of Power. docs/reference/expansions.md.
const fs = require('node:fs');
const path = require('node:path');

const noClass = 61, classes = 15, beastlord = 15;
// The length of a record, and where the levels of the classes begin in it. The file of August 2001 has longer ones.
const layouts = [[560, 517], [608, 565]];
// The last file before each expansion opened: Kunark on 24 April 2000, Velious on 5 December 2000, Luclin on 4 December 2001.
// The files of November 2000 already hold the spells of Velious.
const classic = '2000.04.12', kunark = '2000.09.20';
// Spells that no file has came with Luclin or later. The numbers grew with time, and the first of Planes of Power is about here.
const planesOfPower = 3100;

module.exports = function readEras(folder) {
    const first = new Map();
    const files = fs.readdirSync(folder).map(name => [name.match(/spdat\.(2\d{3}\.\d\d\.\d\d)\.eff$/)?.[1], path.join(folder, name)]).filter(([date]) => date).sort();
    if (files.length < 20) throw Error(`${folder} has only ${files.length} dated spell files`);
    for (const [date, file] of files) {
        const data = fs.readFileSync(file), [size, levels] = layouts.find(([length]) => data.length % length === 0);
        for (let id = 0; (id + 1) * size <= data.length; id++)
            if (data[id * size])
                for (let c = 1; c <= classes; c++) {
                    const level = data[id * size + levels + c - 1], key = id + ' ' + c;
                    if (level > 0 && level < noClass && !first.has(key)) first.set(key, date);
                }
    }
    return (id, c, level) => {
        const date = first.get(id + ' ' + c);
        const era = !date ? id < planesOfPower ? 3 : 4 : date <= classic ? 0 : date <= kunark ? 1 : 2;
        // Fifty was the last level before Kunark, sixty the last before Planes of Power.
        return Math.max(era, c === beastlord ? 3 : 0, level > 60 ? 4 : level > 50 ? 1 : 0);
    };
};
