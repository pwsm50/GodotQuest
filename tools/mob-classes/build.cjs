// Builds Scripts/Game/Content/MobClasses.json: the class, stats, abilities and spell list of
// every creature in the launch zones and in the zones of the expansions up to Planes of Power.
//
// Run: node tools/mob-classes/build.cjs <path to alkabor_2026-11-18-04:06.sql>
// The dump is the TAKP source in docs/research/zone-populations/tools/sources.json. It is a later
// reconstruction, not launch data, so every row it gives carries that limit.
const fs = require('node:fs');
const path = require('node:path');
const {spellKey, periodOf, isPetSpell, spellRow} = require('../eq-spells.cjs');
const research = require('../zone-research.cjs');

const root = path.join(__dirname, '..', '..');
const zonesDir = path.join(root, 'docs/research/zone-populations/zones');
const outFile = path.join(root, 'Scripts/Game/Content/MobClasses.json');
const [dump] = process.argv.slice(2);
if (!dump) throw Error('Give the path of the unpacked SQL dump.');

const tables = readTables(fs.readFileSync(dump, 'latin1'),
    ['npc_types', 'npc_spells', 'npc_spells_entries', 'spells_new', 'pets', 'npc_faction', ...research.TABLES]);
const book = research(tables);
// The expansion whose time the rows being made describe: 0 classic, 1 Kunark, 2 Velious, 3 Luclin, 4 Planes of Power.
let expansion = 0;
const byId = name => new Map(tables[name].map(row => [row.id, row]));
const npcs = byId('npc_types'), lists = byId('npc_spells'), spells = byId('spells_new');
const factions = byId('npc_faction');
const pets = new Map(tables.pets.filter(row => row.petpower <= 0).map(row => [row.type, row]));

// EQ class id to the spell list that class uses when a creature names none.
const classLists = {2: 1, 12: 2, 11: 3, 13: 4, 14: 5, 10: 6, 6: 7, 3: 8, 5: 9, 4: 10, 15: 12};
const harmTouch = 88, layOnHands = 87;

// What the client of 14 March 2000 knew, just before the first expansion. Spells that no class could
// learn by level 50 leave the lists, and mana, casting time and range follow that file (tools/eq-spells.cjs).
const highestLevels = [50, 60, 60, 60, 65], dropped = new Map();
// Rampage, area rampage and flurry came with the patch of 8 December 2000, three days after Velious.
const laterSpecials = new Set(['3', '4', '5']), velious = 2;
// A list that an expansion changed gets this number times the expansion added to its own.
const laterCopy = 10000000;
// Lists made here for creatures seen with a pet: this number plus the creature's id.
const seenPetList = 1000000, petSpellType = 32;
// Beastlords came with Luclin. Those who stand in older zones have the spells of that time.
const beastlord = 15, luclin = 3;

const entriesOf = new Map();
for (const entry of tables.npc_spells_entries) addEntry(entry);
const outLists = {}, listSources = new Map(), usedSpells = new Set([harmTouch, layOnHands]);

checkClassLists();
giveSeenPets();

const zoneNames = [], types = new Map();
Object.values(classLists).filter(list => list !== classLists[beastlord]).forEach(listFor);
at(luclin, () => listFor(classLists[beastlord]));
for (const zone of book.classic) {
    const takp = book.load(zone);
    const known = new Set();
    for (const id of Object.keys(takp.npcTypes)) {
        const row = npcs.get(+id);
        if (!row) throw Error(`${zone}: ${id} is not in the dump`);
        known.add(cleanName(row.name));
        addType(zone, row);
    }
    // Creatures that only events bring are not in the zone file. Their numbers share the zone's thousand.
    const blocks = Object.keys(takp.npcTypes).map(id => Math.floor(id / 1000));
    const block = blocks.sort((a, b) => blocks.filter(v => v === b).length - blocks.filter(v => v === a).length)[0];
    const events = [...npcs.values()].filter(row => Math.floor(row.id / 1000) === block && cleanName(row.name)
        && !known.has(cleanName(row.name)));
    for (const row of events) addType(zone, row);
    for (const row of events) known.add(cleanName(row.name));
    // Names that only the ProjectEQ export has. It gives a class and level but no stats.
    const peq = JSON.parse(fs.readFileSync(path.join(zonesDir, zone, 'peq.json')));
    for (const row of Object.values(peq.npcTypes))
        if (!known.has(cleanName(row.name))) addProjectEq(zone, row);
}
// Greater Faydark keeps ProjectEQ ids in the game, so its rows are matched by name and level.
for (const row of npcs.values())
    if (row.id >= 54000 && row.id < 55000) addType('gfaydark', row);
// The later zones, each in the time of its own expansion.
for (const zone of book.later) {
    expansion = book.expansionOf(zone);
    const data = book.load(zone);
    const ids = new Set([...Object.keys(data.npcTypes).map(Number), ...[...npcs.keys()].filter(id => Math.floor(id / 1000) === data.zone.id)]);
    for (const id of ids) if (cleanName(npcs.get(id).name)) addType(zone, npcs.get(id));
}
// Creatures that quest scripts bring into a zone and that have a number of another zone, such as the pets of the Plane of Sky.
const dataFile = name => JSON.parse(fs.readFileSync(path.join(root, name)));
const questData = 'Scripts/Game/Quests/Data';
const brought = [...fs.readdirSync(path.join(root, questData)).filter(file => /^[a-z]\w*\.json$/.test(file)).sort()
    .map(file => [path.basename(file, '.json'), dataFile(`${questData}/${file}`)]),
    ...Object.entries(dataFile('Scripts/Game/Content/QuestSupply.json').zones)];
for (const [zone, data] of brought) {
    expansion = book.expansionOf(zone);
    for (const id of Object.keys(data.types ?? {})) {
        const row = npcs.get(+id);
        if (row && cleanName(row.name) && !types.has('takp' + id)) addType(zone, row);
    }
}

// Summoned pets, and any list that a pet brings with it.
const petRows = {};
for (let grew = true; grew;) {
    grew = false;
    for (const [, source] of [...listSources]) for (const entry of source.entries) {
        expansion = source.expansion;
        const spell = spells.get(entry.spellid), pet = spell && pets.get(spell.teleport_zone);
        if (!pet || petRows[pet.type] || !isPetSpell(spell)) continue;
        const row = npcs.get(pet.npcID);
        if (!row) continue;
        petRows[pet.type] = {race: row.race, gender: row.gender, size: row.size, hp: row.hp, row: typeRow(row)};
        grew = true;
    }
}

// Quest scripts name the spells they cast. A spell may lead to a zone of a later expansion.
const questsDir = path.join(root, 'Quests');
for (const file of fs.readdirSync(questsDir, {recursive: true})) if (file.endsWith('.lua'))
    for (const [, id] of fs.readFileSync(path.join(questsDir, file), 'latin1').matchAll(/(?:CastSpell|SpellFinished|SelfCast)\((\d+)/g)) usedSpells.add(+id);

const outSpells = {};
for (const id of usedSpells) if (spells.get(id)?.RecourseLink > 0) usedSpells.add(spells.get(id).RecourseLink);
for (const id of [...usedSpells].sort((a, b) => a - b)) {
    const spell = spells.get(id);
    if (spell) outSpells[id] = spellRow(spell);
}

const section = (name, value) => `"${name}":{\n${Object.entries(value).map(([key, row]) =>
    JSON.stringify(key) + ':' + JSON.stringify(row)).join(',\n')}\n}`;
fs.writeFileSync(outFile, `{
"note":"Built by tools/mob-classes/build.cjs. Do not edit. Column meanings are in docs/reference/mob-classes.md.",
"source":"EQMacEmu (TAKP) database alkabor_2026-11-18, a later reconstruction and not launch data",
"zones":${JSON.stringify(zoneNames)},
"classLists":${JSON.stringify(classLists)},
${section('spells', outSpells)},
${section('lists', outLists)},
${section('pets', petRows)},
"types":[
${[...types.values()].map(row => JSON.stringify(row)).join(',\n')}
]
}
`);
const all = [...types.values()];
console.log(`Left out as later than March 2000: ${[...dropped.values()].sort().join(', ')}`);
console.log(`${all.length} creatures: ${count('takp')} TAKP, ${count('peq')} ProjectEQ class only.`,
    `${all.filter(row => row[5] === 'takp' && row[7] < 0).length} given their class default spell list.`,
    `${Object.keys(outSpells).length} spells, ${Object.keys(outLists).length} lists, ${Object.keys(petRows).length} pets.`);
function count(source) { return all.filter(row => row[5] === source).length; }

/** Does something as it was in the time of another expansion. */
function at(time, make) {
    const now = expansion;
    expansion = time;
    const made = make();
    expansion = now;
    return made;
}

function addEntry(entry) { (entriesOf.get(entry.npc_spells_id) ?? entriesOf.set(entry.npc_spells_id, []).get(entry.npc_spells_id)).push(entry); }

/** The number under which the game finds a spell list as it was in this expansion. */
function listFor(id) {
    const list = lists.get(id), parent = lists.get(list.parent_list);
    const own = key => list[key] > 0 ? list[key] : parent && parent[key] > 0 ? parent[key] : 0;
    const entries = mergedEntries(id);
    const proc = own('attack_proc');
    const row = {
        name: list.name.trim(),
        proc: proc && spells.has(proc) ? [proc, list.attack_proc > 0 ? list.proc_chance : parent.proc_chance] : [],
        // self chance, others chance, detrimental chance, no-spell recheck min and max (ms)
        engaged: [own('engaged_b_self_chance'), own('engaged_b_other_chance'), own('engaged_d_chance'),
            own('engaged_no_sp_recast_min'), own('engaged_no_sp_recast_max')],
        // spell, type bits, min level, max level, priority, mana, recast, resist adjust
        spells: entries.map(entry => [entry.spellid, entry.type, entry.minlevel, entry.maxlevel, entry.priority,
            entry.manacost, entry.recast_delay, entry.resist_adjust || 0])
    };
    const text = JSON.stringify(row);
    for (let copy = 0; copy <= expansion; copy++) {
        const key = id + copy * laterCopy;
        if (outLists[key] && JSON.stringify(outLists[key]) !== text) continue;
        if (!outLists[key]) {
            outLists[key] = row;
            listSources.set(key, {expansion, entries});
            if (row.proc.length) usedSpells.add(proc);
            entries.forEach(entry => usedSpells.add(entry.spellid));
        }
        return key;
    }
    throw Error(`Too many versions of list ${id}`);
}

function addType(zone, row) {
    const key = 'takp' + row.id, index = zoneIndex(zone);
    if (types.has(key)) types.get(key)[1].push(index);
    else types.set(key, [row.id, [index], ...typeRow(row)]);
}

function addProjectEq(zone, row) {
    const eqClass = classOf(row.class), key = `peq${zone}|${cleanName(row.name)}|${row.level}|${eqClass}`;
    if (!types.has(key)) types.set(key, [row.id, [zoneIndex(zone)], cleanName(row.name), row.level,
        row.maxLevel || 0, 'peq', eqClass, classLists[eqClass] ? -classLists[eqClass] : 0]);
}

// name, level, max level, source, class, spell list (negative: the class default, inferred), mana,
// [str sta dex agi int wis cha], [mr cr dr fr pr], [ac, min hit, max hit, delay], special abilities, faction,
// [body type, sees invisible, sees invisible to undead, race]
function typeRow(row) {
    const eqClass = classOf(row.class);
    const list = row.npc_spells_id > 0 && lists.has(row.npc_spells_id) ? row.npc_spells_id : 0;
    const numberOf = id => eqClass === beastlord ? at(Math.max(expansion, luclin), () => listFor(id)) : listFor(id);
    return [cleanName(row.name), row.level, row.maxlevel || 0, 'takp', eqClass,
        list ? numberOf(list) : classLists[eqClass] ? -numberOf(classLists[eqClass]) : 0, row.mana || 0,
        [row.STR, row.STA, row.DEX, row.AGI, row._INT, row.WIS, row.CHA],
        [row.MR, row.CR, row.DR, row.FR, row.PR], [row.AC, row.mindmg, row.maxdmg, row.attack_delay],
        (row.special_abilities || '').split('^').filter(part => part && (expansion >= velious || !laterSpecials.has(part.split(',')[0]))).join('^'), factions.get(row.npc_faction_id)?.primaryfaction || 0,
        [row.bodytype || 0, row.see_invis || 0, row.see_invis_undead || 0, row.race || 0]];
}

// 20 to 34 are the guild masters of classes 1 to 15. 40, 41 and 61 trade and do not fight as a class.
function classOf(id) {
    return id >= 20 && id <= 34 ? id - 19 : id >= 1 && id <= 15 ? id : 1;
}
// A spell that a class learns must be learnable at the time. Spells only creatures have stay.
function isLater(spell) {
    const known = expansion ? null : periodOf(spell), highestLevel = highestLevels[expansion];
    if (known) return known.level > highestLevel && known.level <= 60;
    if (expansion) {
        const level = Math.min(...Array.from({length: 15}, (_, i) => spell['classes' + (i + 1)]));
        return level > highestLevel && level <= 65;
    }
    return Array.from({length: 15}, (_, i) => spell['classes' + (i + 1)]).some(level => level <= 65);
}
function cleanName(name) { return name.replace(/^[#!]+/, '').replace(/_/g, ' ').replace(/\d+$/, '').trim(); }
function zoneIndex(zone) {
    if (!zoneNames.includes(zone)) zoneNames.push(zone);
    return zoneNames.indexOf(zone);
}
function launch(entry) {
    if (expansion) return research.inExpansion(entry.min_expansion, entry.max_expansion, expansion) && !(entry.content_flags || '').includes('Classic_OldWorldDrops');
    const later = entry.min_expansion > 0 || (entry.content_flags || '').includes('OldPlane_') === false
        && !!entry.content_flags && entry.content_flags !== 'May1999';
    return !later && !(entry.content_flags_disabled || '').includes('Classic_OldWorldDrops');
}
function mergedEntries(id) {
    const rows = listId => entriesOf.get(listId) ?? [], highestLevel = highestLevels[expansion];
    const own = rows(id), names = new Set(own.filter(launch).map(row => row.spellid)), parent = lists.get(id).parent_list;
    const all = [...own, ...(parent ? rows(parent).filter(row => !names.has(row.spellid)) : [])]
        .filter(row => spells.has(row.spellid));
    const later = new Set(all.filter(row => row.min_expansion > expansion || launch(row) && isLater(spells.get(row.spellid))));
    if (!expansion) for (const row of later) if (launch(row)) dropped.set(row.spellid, spells.get(row.spellid).name);
    // Creatures above the level cap keep the best spells of the time in place of the later ones.
    const kept = all.filter(row => launch(row) && !later.has(row)), from = new Map();
    for (const {type} of later)
        from.set(type, Math.min(highestLevel - 1, Math.max(...kept.filter(row => row.type === type).map(row => row.maxlevel))));
    return kept.map(row => row.maxlevel >= from.get(row.type) ? {...row, maxlevel: 255} : row)
        .sort((a, b) => a.priority - b.priority);
}
// Creatures that players saw with a pet around January 2000 call that pet, whatever the dump says.
function giveSeenPets() {
    const {owners} = JSON.parse(fs.readFileSync(path.join(__dirname, 'pet-owners-2000-01.json')));
    const petSpells = new Map([...spells.values()].filter(spell => pets.has(spell.teleport_zone) && isPetSpell(spell))
        .map(spell => [spellKey(spell.name), spell]));
    const knights = {5: 11}, given = [];
    for (const [zone, name, eqClass, spellName] of owners) {
        const spell = petSpells.get(spellKey(spellName));
        if (!spell) throw Error(`No pet spell ${spellName}`);
        const ids = Object.keys(JSON.parse(fs.readFileSync(path.join(zonesDir, zone, 'takp.json'))).npcTypes);
        const rows = ids.map(id => npcs.get(+id)).filter(row => cleanName(row.name).toLowerCase() === name.toLowerCase());
        const same = rows.filter(row => classOf(row.class) === eqClass || knights[classOf(row.class)] === eqClass);
        for (const row of same.length ? same : rows) {
            if (!same.length) {
                row.class = eqClass;
                if (Object.values(classLists).includes(row.npc_spells_id)) row.npc_spells_id = classLists[eqClass];
            }
            const base = lists.has(row.npc_spells_id) ? row.npc_spells_id : classLists[classOf(row.class)];
            if (mergedEntries(base).some(entry => pets.has(spells.get(entry.spellid)?.teleport_zone))) continue;
            const id = seenPetList + row.id;
            lists.set(id, {...lists.get(base), id, name: `${lists.get(base).name.trim()} with ${spell.name.trim()}`});
            for (const entry of entriesOf.get(base) ?? []) addEntry({...entry, npc_spells_id: id});
            addEntry({npc_spells_id: id, spellid: spell.id, type: petSpellType, minlevel: 1,
                maxlevel: 255, priority: 1, manacost: -1, recast_delay: -1, resist_adjust: 0, min_expansion: 0});
            row.npc_spells_id = id;
            given.push(`${row.name} (${zone})`);
        }
    }
    console.log(`Given the pet they were seen with: ${given.join(', ')}`);
}
function checkClassLists() {
    const words = {2: 'Cleric', 12: 'Wizard', 11: 'Necromancer', 13: 'Magician', 14: 'Enchanter', 10: 'Shaman',
        6: 'Druid', 3: 'Paladin', 5: 'Shadowknight', 4: 'Ranger', 15: 'Beastlord'};
    for (const [eqClass, list] of Object.entries(classLists))
        if (!lists.get(list).name.includes(words[eqClass])) throw Error(`List ${list} is not ${words[eqClass]}`);
}

function readTables(text, wanted) {
    const columns = {}, result = Object.fromEntries(wanted.map(name => [name, []]));
    for (const match of text.matchAll(/^CREATE TABLE `(\w+)` \(([\s\S]*?)^\)/gm))
        if (wanted.includes(match[1])) columns[match[1]] = [...match[2].matchAll(/^\s*`(\w+)`/gm)].map(m => m[1]);
    const insert = /^INSERT INTO `(\w+)` VALUES/gm;
    let match, at;
    const skip = chars => { while (chars.includes(text[at])) at++; };
    while (match = insert.exec(text)) {
        const name = match[1];
        if (!wanted.includes(name)) continue;
        at = insert.lastIndex;
        for (;;) {
            skip(' \r\n\t,');
            if (text[at] !== '(') break;
            at++;
            const values = [];
            for (;;) {
                skip(' \r\n\t');
                values.push(text[at] === "'" ? readString() : readNumber());
                skip(' \r\n\t');
                if (text[at++] === ')') break;
            }
            result[name].push(Object.fromEntries(columns[name].map((column, i) => [column, values[i]])));
        }
        insert.lastIndex = at;
    }
    return result;

    function readString() {
        let value = '';
        at++;
        while (text[at] !== "'" || text[at + 1] === "'") {
            if (text[at] === '\\') { value += text[at + 1]; at += 2; }
            else if (text[at] === "'") { value += "'"; at += 2; }
            else value += text[at++];
        }
        at++;
        return value;
    }
    function readNumber() {
        const start = at;
        while (text[at] !== ',' && text[at] !== ')') at++;
        const value = text.slice(start, at).trim();
        return value === 'NULL' ? null : isNaN(value) ? value : +value;
    }
}
