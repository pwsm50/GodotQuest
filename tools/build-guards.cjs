// Works out what the city guards were like before and after the patch of 12 May 2000, and which townspeople are guards.
//
//   node tools/build-guards.cjs <dump folder> [EQSpawns.txt]
//
// The dump folder is that of build-populations.cjs. Run this after it. EQSpawns.txt is the spawn list of summer 2000
// (github.com/dbsanfte/eq-archives, ficticiousname9). Its guards are kept in docs/research/guards, so it is needed only once.
// Writes Scripts/Game/Content/Guards.json and the tables of docs/research/guards. docs/research/guards/README.md explains the rules.
const fs = require('node:fs'), path = require('node:path');
const [, , DUMP, SUMMER] = process.argv, ROOT = path.join(__dirname, '..'), CONTENT = path.join(ROOT, 'Scripts/Game/Content'), DOCS = path.join(ROOT, 'docs/research/guards');
const table = n => { const { cols, rows } = JSON.parse(fs.readFileSync(path.join(DUMP, n + '.json'), 'utf8')); return rows.map(r => Object.fromEntries(cols.map((c, i) => [c, r[i]]))); };
const read = f => JSON.parse(fs.readFileSync(f, 'utf8'));
const plain = n => n.replace(/^#+/, '').replace(/_/g, ' ').toLowerCase().replace(/[^a-z0-9]+/g, ' ').trim();

// Guards whose title the name rule of zone-research.cjs does not know. Faction, class and place agree for all of them.
const CABILIS = /^(trooper|crusader|warlord|captain) /i;
const TITLES = {
    grobb: /^basher /i, innothule: /^basher /i, oggok: /^bouncer /i, feerrott: /^bouncer /i, halas: /mcmarrin$/i, everfrost: /mcmarrin$/i,
    akanon: /^clockwork [ivx]+[a-z]$/i, erudnint: /^(warden lius|chief adair)$/i, qeynos2: /^corporal lancot$/i, neriakb: /^(footman|dragoon) /i,
    cabeast: CABILIS, cabwest: CABILIS, fieldofbone: CABILIS, lakeofillomen: CABILIS, swampofnohope: CABILIS, warslikswood: CABILIS, overthere: /^dragoon /i,
    thurgadinb: /^(royal guardsman|watcher|staff sergeant|an icewell sent(ry|inel))( |$)/i,
    sharvahl: /^(taruun guardian|palace guard|barracks guard|pit guard) /i, shadowhaven: /^(defender|lookout|patrolman|peacekeeper|guardsman|house watch) |^a house watch$/i,
    katta: /^(legionnaire|centurion|private sentinel) /i, nexus: /^defender /i, bazaar: /^(ward|stable ward|defender) /i, poknowledge: /^guardian /i,
};
// The cities of the old world, whose guards came back after six minutes until the patch.
const CITIES = new Set(read(path.join(__dirname, 'population-rules.json')).cities.filter(z => !['arena', 'soltemple', 'cabeast', 'cabwest', 'thurgadina', 'thurgadinb',
    'sharvahl', 'shadowhaven', 'katta', 'nexus', 'bazaar', 'poknowledge', 'potranquility'].includes(z)));
const SIX_MINUTES = 360;
const LATER = new Set(table('zone').filter(z => z.expansion >= 1 && z.short_name !== 'hole').map(z => z.short_name));

const npcs = new Map(table('npc_types').map(r => [r.id, r]));
const winter = read(path.join(ROOT, 'docs/research/zone-populations/npc-levels-2000-01.json')).zones;
const summerFile = path.join(DOCS, 'summer-2000.json');

const found = [];
for (const file of fs.readdirSync(path.join(CONTENT, 'Populations')).sort()) {
    const data = read(path.join(CONTENT, 'Populations', file)), zone = data.zone;
    for (const [id, t] of Object.entries(data.types)) {
        const titled = !['Merchant', 'Trainer'].includes(t.k) && TITLES[zone]?.test(t.n);
        // Without a faction it is a body left by a war, not a guard.
        if (t.k !== 'Guard' && !titled || !t.f) continue;
        found.push({ zone, id: Number(id), name: t.n, added: t.k !== 'Guard', shown: { lv: t.lv, lx: t.lx ?? t.lv, hp: t.hp, d: t.d }, row: npcs.get(Number(id)),
            timers: [...new Set(data.points.filter(p => data.groups[p.g].e.some(e => e[0] === Number(id))).map(p => p.s))] });
    }
}
// Those who come to a zone with a later expansion are kept with the quests, always as ordinary creatures.
const TITLE = /^(guard|sentry|captain|lieutenant|sentinel|sergeant|deputy|commander|watchman|royal guard)\b|\bguard$/i;
const late = Object.entries(read(path.join(CONTENT, 'QuestSupply.json')).zones);
for (const file of fs.readdirSync(path.join(ROOT, 'Scripts/Game/Quests/Data')).filter(f => !f.startsWith('_')).sort()) late.push([file.replace('.json', ''), read(path.join(ROOT, 'Scripts/Game/Quests/Data', file))]);
for (const [zone, data] of late)
    for (const [id, t] of Object.entries(data.types ?? {})) {
        const places = (data.points ?? []).filter(p => data.groups[p.g]?.e.some(e => e[0] === Number(id)));
        if (!t.f || !places.length || ['Merchant', 'Trainer'].includes(t.k) || !TITLE.test(t.n) && !TITLES[zone]?.test(t.n) || found.some(g => g.id === Number(id))) continue;
        found.push({ zone, id: Number(id), name: t.n, added: true, late: Math.max(...places.map(p => p.x ?? 0), ...places.flatMap(p => data.groups[p.g].e.filter(e => e[0] === Number(id)).map(e => e[4] ?? 0))),
            shown: { lv: t.lv, lx: t.lx ?? t.lv, hp: t.hp, d: t.d }, row: npcs.get(Number(id)), timers: [...new Set(places.map(p => p.s))] });
    }
const fay = new Map(), known = c => plain(npcs.get(c.type)?.name ?? '') === plain(c.name) ? npcs.get(c.type) : null;
for (const r of read(path.join(CONTENT, 'Gfaydark.population.json')))
    for (const c of r.choices ?? [r])
        // Its creatures have ProjectEQ's numbers. Not all of them mean the same one in TAKP.
        if (r.kind === 'Guard') fay.set(c.type, { zone: 'gfaydark', id: c.type, name: c.name, added: false, shown: { lv: c.level, lx: c.level, hp: c.hp, d: [c.min, c.max, c.delay] }, row: known(c), timers: [r.respawn] });
found.push(...fay.values());

fs.mkdirSync(DOCS, { recursive: true });
if (SUMMER) {
    const LONG = Object.fromEntries(table('zone').map(z => [plain(z.long_name).replace(/^the /, ''), z.short_name]));
    const OTHER = { 'west commonlands': 'commons', 'east commonlands': 'ecommons', 'north kaladim': 'kaladimb', 'south kaladim': 'kaladima', 'erudin palace': 'erudnint', erudin: 'erudnext', 'high keep': 'highkeep',
        'eastern plains of karana': 'eastkarana', 'northern plains of karana': 'northkarana', 'southern plains of karana': 'southkarana', 'western plains of karana': 'qey2hh1', 'qeynos hills': 'qeytoqrg',
        'neriak foreign quarter': 'neriaka', 'neriak commons': 'neriakb', 'neriak 3rd gate': 'neriakc', 'neriak third gate': 'neriakc', 'ak anon': 'akanon', akanon: 'akanon', 'highpass hold': 'highpass', everfrost: 'everfrost',
        'butcherblock mountains': 'butcher', 'steamfont mountains': 'steamfont', 'toxxulia forest': 'tox', 'northern desert of ro': 'nro', 'warslilks woods': 'warslikswood', 'cabilis east': 'cabeast', 'cabilis west': 'cabwest',
        'misty thicket': 'misty', 'nektulos forest': 'nektulos', 'lake rathetear': 'lakerathe', 'rathe mountains': 'rathemtn', 'innothule swamp': 'innothule', feerrott: 'feerrott', overthere: 'overthere', 'south qeynos': 'qeynos',
        'north qeynos': 'qeynos2', 'east freeport': 'freporte', 'west freeport': 'freportw', 'north freeport': 'freportn', 'northern felwithe': 'felwithea', 'southern felwithe': 'felwitheb', 'firiona vie': 'firiona' };
    const wanted = new Set(found.map(g => g.zone + '|' + plain(g.name))), out = {}, unknown = new Set();
    for (const line of fs.readFileSync(SUMMER, 'latin1').split(/\r?\n/).slice(1)) {
        const [name, place, level, hp] = line.split('\t');
        if (!place) continue;
        const at = plain(place).replace(/^the /, ''), zone = OTHER[at] ?? LONG[at];
        if (!zone) { unknown.add(place); continue; }
        // "sentry, a" is how the list writes "a sentry".
        const said = name.replace(/^(.*), (an?|the)$/i, '$2 $1');
        if (!wanted.has(zone + '|' + plain(said))) continue;
        const [low, high] = level.split('-').map(Number), [least, most] = hp.split('-').map(Number), old = (out[zone] ??= {})[said];
        const row = [least, most || least, low, high || low];
        out[zone][said] = old ? [Math.min(old[0], row[0]), Math.max(old[1], row[1]), Math.min(old[2], row[2]), Math.max(old[3], row[3])] : row;
    }
    if (unknown.size) console.log('zones not recognized:', [...unknown].join(', '));
    const lines = Object.keys(out).sort().map(z => JSON.stringify(z) + ':{\n' + Object.entries(out[z]).map(([n, v]) => JSON.stringify(n) + ':' + JSON.stringify(v)).join(',\n') + '\n}');
    fs.writeFileSync(summerFile, `{\n"note":"Guards in the spawn list of ficticiousname9, geocities.com, archived 2001-08-26 (github.com/dbsanfte/eq-archives). It covers Classic and Kunark and was gathered over several months of 2000, before and after the patch of 12 May. Per zone and name: lowest and highest hit points, lowest and highest level.",\n"zones":{\n${lines.join(',\n')}\n}}\n`);
}
const summer = read(summerFile).zones;
const sighting = (book, g) => Object.entries(book[g.zone] ?? {}).find(([n]) => plain(n) === plain(g.name))?.[1];

// What an ordinary guard of a level hits for and resists, from the hundreds that were never changed.
const isBuffed = r => r.level >= 50 && r.MR >= 200;
const peers = new Map();
for (const g of found) if (!LATER.has(g.zone) && g.row && !isBuffed(g.row) && g.row.level > 1 && g.row.class === 1) (peers.get(g.row.level) ?? peers.set(g.row.level, []).get(g.row.level)).push(g.row);
const middle = list => list.sort((a, b) => a - b)[list.length >> 1];
const peer = level => {
    const near = [...peers.keys()].sort((a, b) => Math.abs(a - level) - Math.abs(b - level) || a - b)[0], same = peers.get(near), hit = k => Math.max(1, Math.round(middle(same.map(r => r[k])) * level / near));
    return { min: hit('mindmg'), max: hit('maxdmg'), mr: middle(same.map(r => r.MR)) };
};
const stats = (lv, lx, hp, min, max, delay, mr) => ({ lv, ...(lx > lv ? { lx } : {}), hp, d: [min, max, delay], ...(mr != null ? { mr } : {}) });

const out = {}, report = [], count = { before: 0, patch: 0, later: 0, fixed: 0, health: 0, sixMinutes: 0, added: 0 };
for (const g of found) {
    const { row, shown } = g, w = sighting(winter, g)?.slice(1), s = sighting(summer, g), entry = {};
    if (g.added) { entry.guard = 1; count.added++; }
    if (!LATER.has(g.zone) && !g.late) {
        // The oldest sighting that shows the guard as it was at first.
        const base = row?.level ?? shown.lv, first = w ?? (s && s[2] < 50 ? [s[0], null, s[2], s[2]] : null), top = Math.max(base, row?.maxlevel || shown.lx);
        // Three levels or so are only the spread of a guard's own levels. The patch gave far more.
        if (first && row && row.level >= first[3] + 5 && row.hp > (first[1] ?? first[0])) {
            const [least, most, low, high] = first, p = peer(low);
            entry.before = stats(low, high, high > low ? least : most ?? least, p.min, p.max, 30, p.mr);
            const patched = s && s[3] >= row.level, health = patched && isBuffed(row) ? Math.max(row.hp, s[1]) : row.hp;
            entry.after = stats(row.level, top, health, row.mindmg, row.maxdmg, row.attack_delay);
            entry.since = patched ? 1 : 2;
            count[patched ? 'patch' : 'later']++;
            count.before++;
        } else if (first && top < first[2]) {
            // Both lists agree on a stronger guard than the database has.
            const p = peer(first[2]);
            entry.before = stats(first[2], first[3], first[3] > first[2] ? first[0] : first[1] ?? first[0], p.min, p.max, 30);
            count.fixed++;
        } else if (w && s && /^[A-Z]/.test(g.name) && shown.lv >= w[2] && shown.lv <= w[3] && (g.zone === 'gfaydark' || found.filter(x => x.zone === g.zone && x.name === g.name).length === 1)) {
            // Both lists agree on other hit points at the same level.
            const hp = Math.round(w[0] + (w[3] > w[2] ? (w[1] - w[0]) * (shown.lv - w[2]) / (w[3] - w[2]) : 0));
            if (hp >= s[0] && hp <= s[1] && Math.abs(hp - shown.hp) > shown.hp * .05) { entry.before = stats(shown.lv, shown.lx, hp, ...shown.d); count.health++; }
        }
        if (CITIES.has(g.zone) && g.timers.some(t => t > SIX_MINUTES)) { entry.minutes = 6; count.sixMinutes++; }
    }
    if (Object.keys(entry).length) out[g.id] = { n: g.name, ...entry };
    report.push({ ...g, w, s, entry });
}
fs.writeFileSync(path.join(CONTENT, 'Guards.json'), `{\n"source":"Built by tools/build-guards.cjs. Do not edit. docs/research/guards/README.md explains it.",\n"guards":{\n`
    + Object.entries(out).map(([id, e]) => JSON.stringify(id) + ':' + JSON.stringify(e)).join(',\n') + '\n}}\n');

// ---- the tables for people
const levels = o => o.lx > o.lv ? `${o.lv}–${o.lx}` : `${o.lv}`, line = o => `${levels(o)} | ${o.hp.toLocaleString('en')} | ${o.d[0]}–${o.d[1]} every ${(o.d[2] / 10).toFixed(1)} s`;
const seen = v => v ? `${v[2]}${v[3] > v[2] ? '–' + v[3] : ''} / ${v[0].toLocaleString('en')}${v[1] > v[0] ? '–' + v[1].toLocaleString('en') : ''}` : '';
const names = new Map(table('zone').map(z => [z.short_name, [z.expansion, z.long_name]]));
let md = '# Every guard\n\nWritten by `tools/build-guards.cjs`. [README.md](README.md) explains the columns. Levels and hit points of the two period lists are "level / hit points".\n';
const zones = [...new Set(report.map(r => r.zone))].sort((a, b) => names.get(a)[0] - names.get(b)[0] || (a < b ? -1 : 1));
for (const zone of zones) {
    md += `\n## ${names.get(zone)[1]} (${zone})\n\n| Guard | Level | Hit points | Hits | From Kunark or Velious on | Winter 1999/2000 | Summer 2000 | Comes back |\n| --- | --- | --- | --- | --- | --- | --- | --- |\n`;
    for (const r of report.filter(x => x.zone === zone).sort((a, b) => a.name < b.name ? -1 : a.name > b.name ? 1 : a.id - b.id)) {
        const now = r.entry.before ?? { lv: r.shown.lv, lx: r.shown.lx, hp: r.shown.hp, d: r.shown.d }, after = r.entry.after;
        const late = after ? `${['', 'Kunark', 'Velious'][r.entry.since]}: ${levels(after)}, ${after.hp.toLocaleString('en')} hp, ${after.d[0]}–${after.d[1]} every ${(after.d[2] / 10).toFixed(1)} s` : '';
        const time = r.timers.map(t => t >= 3600 ? `${+(t / 3600).toFixed(1)} h` : `${+(t / 60).toFixed(1)} min`).join(', ');
        md += `| ${r.name}${r.late ? ` (from ${['', 'Kunark', 'Velious', 'Luclin', 'Planes of Power'][r.late]} on)` : ''} | ${line(now)} | ${late} | ${seen(r.w)} | ${seen(r.s)} | ${r.entry.minutes ? `6 min, then ${time}` : time} |\n`;
    }
}
fs.writeFileSync(path.join(DOCS, 'guards.md'), md);
console.log(found.length, 'guards in', zones.length, 'zones', count);
console.log('no period list knows', report.filter(r => !r.w && !r.s && !LATER.has(r.zone)).length, 'old-world guards; in both', report.filter(r => r.w && r.s).length);
const clash = report.filter(r => !r.entry.before && (r.w || r.s) && !LATER.has(r.zone)).filter(r => { const v = r.w ?? r.s; return r.shown.hp < v[0] * .95 || r.shown.hp > v[1] * 1.05 && r.shown.lv <= v[3]; });
console.log('hit points off by more than 5%:', clash.map(r => `${r.zone} ${r.name} ${r.shown.lv}/${r.shown.hp} against ${seen(r.w ?? r.s)}`).join('; '));
