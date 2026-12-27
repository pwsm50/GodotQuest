// Writes Scripts/Game/Content/Factions.json from the faction research.
//   node tools/build-factions.cjs
// Everything comes from the TAKP tables in docs/research/factions (Classic through Planes of Power).
// See docs/reference/factions.md for what the game does with it.
const fs = require('fs'), path = require('path');
const ROOT = path.join(__dirname, '..'), FROM = path.join(ROOT, 'docs/research/factions');
const read = name => {
    const [head, ...rows] = fs.readFileSync(path.join(FROM, name), 'utf8').replace(/^\uFEFF/, '').split(/\r?\n/).filter(Boolean).map(l => l.split('\t'));
    return rows.map(r => Object.fromEntries(head.map((h, i) => [h, r[i] === '∅' ? '' : r[i]])));
};

const groups = {}, used = new Set();
for (const g of read('evidence/t-groups.tsv')) {
    groups[g.group] = { p: +g.primary, ...(+g.ignore_primary_assist ? { alone: true } : {}) };
    if (+g.primary > 0) used.add(+g.primary);
}
for (const r of read('evidence/t-relations.tsv')) {
    const g = groups[r.group], faction = +r.faction;
    if (!g) throw new Error('Unknown group ' + r.group);
    if (faction <= 0) continue;
    used.add(faction);
    if (+r.player_delta) (g.hits ??= {})[faction] = +r.player_delta;
    if (+r.npc_value > 0) (g.friends ??= []).push(faction);
    if (+r.npc_value < 0) (g.foes ??= []).push(faction);
}
for (const q of read('evidence/t-quest-changes.tsv')) if (+q.faction_id > 0) used.add(+q.faction_id);
const gear = {};
for (const i of read('evidence/t-gear.tsv')) if (+i.amount) { (gear[i.item] ??= {})[i.faction] = +i.amount; used.add(+i.faction); }

const mods = {};
for (const m of read('evidence/t-modifiers.tsv')) if (/^[rcd]\d+(m\d+)?$/.test(m.selector)) (mods[m.faction] ??= {})[m.selector] = +m.amount;
const factions = {};
for (const f of read('evidence/t-factions.tsv'))
    if (used.has(+f.id)) factions[f.id] = { n: f.name, b: +f.base, lo: +f.min, hi: +f.max, ...(+f.see_illusion ? { sees: true } : {}), ...(mods[f.id] ? { mods: mods[f.id] } : {}) };
const unknown = [...used].filter(id => !factions[id]);

const npcs = {}, byName = new Map(), groupOf = new Map();
for (const n of read('evidence/t-npc.tsv')) if (+n.group > 0 && groups[n.group]) { (npcs[n.group] ??= []).push(+n.npc); groupOf.set(n.npc, +n.group); }

// Who starts fights with other creatures, who does not mind the player's level, and who hears a call for help from
// farther away than it watches (in EverQuest's units, by distance).
const roster = read('evidence/t-npc.tsv'), quarrels = [], bold = [], hears = {};
const picksFights = n => +n.npc_aggro && groups[n.group]?.foes;
for (const n of roster) {
    if (picksFights(n)) quarrels.push(+n.npc);
    if (+n.aggro_pc) bold.push(+n.npc);
    if (+n.assist_radius > 0 && n.assist_radius !== n.aggro_radius) (hears[+n.assist_radius] ??= []).push(+n.npc);
}
// What a merchant keeps back from customers whose own standing, without spells and worn items, is below the mark.
const keeps = {}, marks = new Set();
for (const v of read('evidence/t-vendors.tsv')) { marks.add(+v.faction_required); (keeps[v.npc] ??= new Set()).add(+v.item); }
if (marks.size !== 1) throw new Error('Merchants have more than one mark: ' + [...marks]);
for (const npc in keeps) keeps[npc] = [...keeps[npc]];

// Greater Faydark uses ProjectEQ's creature numbers, so its creatures are matched by name.
const faydark = {}, open = [];
const CHOSEN = { 'orc legionnaire': 'orc centurion', 'Merchant Vaelias': 'Kindl Lunsight', 'Feyana Lightwing': 'a faerie courtier' };
const crosswalk = read('index/gfaydark.tsv');
for (const c of crosswalk) if (c.T_group !== '') { faydark[c.project_type] = +c.T_group; byName.set(c.name, +c.T_group); }
for (const c of crosswalk) if (c.T_group === '') { faydark[c.project_type] = byName.get(CHOSEN[c.name]) ?? 0; open.push(`${c.name} (${c.I_name || 'no faction'}) -> ${faydark[c.project_type]}`); }

const byId = new Map(roster.map(n => [n.npc, n]));
const faydarkQuarrels = [...new Set(crosswalk.filter(c => (c.T_candidates.match(/\d+/g) ?? []).some(id => picksFights(byId.get(id) ?? {}))).map(c => +c.project_type))];

const lines = o => '{\n' + Object.entries(o).map(([k, v]) => JSON.stringify(k) + ':' + JSON.stringify(v)).join(',\n') + '\n}';
const text = `{"source":"TAKP alkabor_2026-11-18, later than 1999","factions":${lines(factions)},\n"groups":${lines(groups)},\n"npcs":${lines(npcs)},\n"faydark":${JSON.stringify(faydark)},\n"gear":${JSON.stringify(gear)},\n"quarrels":${JSON.stringify(quarrels)},\n"faydarkQuarrels":${JSON.stringify(faydarkQuarrels)},\n"bold":${JSON.stringify(bold)},\n"hears":${JSON.stringify(hears)},\n"mark":${[...marks][0]},\n"keeps":${lines(keeps)}}\n`;
JSON.parse(text);
fs.writeFileSync(path.join(ROOT, 'Scripts/Game/Content/Factions.json'), text);
console.log(Object.keys(factions).length, 'factions', Object.keys(groups).length, 'groups', groupOf.size, 'creatures', Object.keys(faydark).length, 'Faydark types; no record for', unknown.join(' ') || 'none');
console.log([...new Set(open)].join('\n'));
