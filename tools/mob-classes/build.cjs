// Builds Scripts/Game/Content/MobClasses.json: the class, stats, abilities and spell list of
// every creature in the launch zones.
//
// Run: node tools/mob-classes/build.cjs <path to alkabor_2026-11-18-04:06.sql>
// The dump is the TAKP source in docs/research/zone-populations/tools/sources.json. It is a later
// reconstruction, not launch data, so every row it gives carries that limit.
const fs = require('node:fs');
const path = require('node:path');

const root = path.join(__dirname, '..', '..');
const zonesDir = path.join(root, 'docs/research/zone-populations/zones');
const outFile = path.join(root, 'Scripts/Game/Content/MobClasses.json');
const [dump] = process.argv.slice(2);
if (!dump) throw Error('Give the path of the unpacked SQL dump.');

const tables = readTables(fs.readFileSync(dump, 'latin1'),
    ['npc_types', 'npc_spells', 'npc_spells_entries', 'spells_new', 'pets', 'npc_faction']);
const byId = name => new Map(tables[name].map(row => [row.id, row]));
const npcs = byId('npc_types'), lists = byId('npc_spells'), spells = byId('spells_new');
const factions = byId('npc_faction');
const pets = new Map(tables.pets.filter(row => row.petpower <= 0).map(row => [row.type, row]));

// EQ class id to the spell list that class uses when a creature names none.
const classLists = {2: 1, 12: 2, 11: 3, 13: 4, 14: 5, 10: 6, 6: 7, 3: 8, 5: 9, 4: 10};
const harmTouch = 88, layOnHands = 87, completeHealing = 13;

// What the client of 14 March 2000 knew, just before the first expansion. Spells that no class could
// learn by level 50 leave the lists, and mana, casting time and range follow that file.
const period = new Map(Object.entries(JSON.parse(fs.readFileSync(path.join(__dirname, 'spells-2000-03-14.json'))).spells)
    .map(([name, row]) => [spellKey(name), {name, level: row[0], mana: row[1], cast: row[2], range: row[3]}]));
const periodNames = {110: 'Malise', 111: 'Malisement', 131: 'Enstill', 473: 'Invoke Fear2'};
const highestLevel = 50, dropped = new Map();
// Rampage, area rampage and flurry came with the patch of 8 December 2000.
const laterSpecials = new Set(['3', '4', '5']);
// Beastlords came with a later expansion. Shaman is the nearest class of the time.
// Lists made here for creatures seen with a pet: this number plus the creature's id.
const seenPetList = 1000000, petSpellType = 32;
const beastlord = 15, beastlordList = 12, shaman = 10;

checkClassLists();
giveSeenPets();

const zoneNames = [], types = new Map(), usedLists = new Set(Object.values(classLists));
for (const zone of fs.readdirSync(zonesDir).sort()) {
    const takp = JSON.parse(fs.readFileSync(path.join(zonesDir, zone, 'takp.json')));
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

// Summoned pets, and any list that a pet brings with it.
const petRows = {};
for (let grew = true; grew;) {
    grew = false;
    for (const id of [...usedLists]) for (const entry of mergedEntries(id)) {
        const spell = spells.get(entry.spellid), pet = spell && pets.get(spell.teleport_zone);
        if (!pet || petRows[pet.type] || !isPetSpell(spell)) continue;
        const row = npcs.get(pet.npcID);
        if (!row) continue;
        petRows[pet.type] = {race: row.race, gender: row.gender, size: row.size, hp: row.hp, row: typeRow(row)};
        grew = true;
    }
}

const outLists = {}, usedSpells = new Set([harmTouch, layOnHands]);
for (const id of [...usedLists].sort((a, b) => a - b)) {
    const list = lists.get(id), parent = lists.get(list.parent_list);
    const own = key => list[key] > 0 ? list[key] : parent && parent[key] > 0 ? parent[key] : 0;
    const entries = mergedEntries(id).filter(entry => spells.has(entry.spellid));
    const proc = own('attack_proc');
    if (proc && spells.has(proc)) usedSpells.add(proc);
    entries.forEach(entry => usedSpells.add(entry.spellid));
    outLists[id] = {
        name: list.name.trim(),
        proc: proc && spells.has(proc) ? [proc, list.attack_proc > 0 ? list.proc_chance : parent.proc_chance] : [],
        // self chance, others chance, detrimental chance, no-spell recheck min and max (ms)
        engaged: [own('engaged_b_self_chance'), own('engaged_b_other_chance'), own('engaged_d_chance'),
            own('engaged_no_sp_recast_min'), own('engaged_no_sp_recast_max')],
        // spell, type bits, min level, max level, priority, mana, recast, resist adjust
        spells: entries.map(entry => [entry.spellid, entry.type, entry.minlevel, entry.maxlevel, entry.priority,
            entry.manacost, entry.recast_delay, entry.resist_adjust || 0])
    };
}

const outSpells = {};
for (const id of usedSpells) if (spells.get(id)?.RecourseLink > 0) usedSpells.add(spells.get(id).RecourseLink);
for (const id of [...usedSpells].sort((a, b) => a - b)) {
    const spell = spells.get(id);
    if (!spell) continue;
    const effects = [];
    for (let slot = 1; slot <= 12; slot++) {
        const effect = spell['effectid' + slot], base = spell['effect_base_value' + slot];
        if (effect === 254 || (effect === 10 && !base)) continue;
        effects.push([effect, id === completeHealing ? 10000 : base, spell['max' + slot], spell['formula' + slot], spell['effect_limit_value' + slot]]);
    }
    outSpells[id] = {
        name: periodNames[id] || spell.name.trim(), cast: periodOf(spell)?.cast || spell.cast_time, recovery: spell.recovery_time, recast: spell.recast_time,
        mana: periodOf(spell)?.mana || spell.mana, range: periodOf(spell)?.range || spell.range, area: spell.aoerange, target: spell.targettype,
        resist: spell.resisttype, resistDiff: spell.ResistDiff, good: spell.goodEffect,
        durationFormula: spell.buffdurationformula, duration: spell.buffduration, push: spell.pushback,
        onYou: spell.cast_on_you || '', onOther: spell.cast_on_other || '', fades: spell.spell_fades || '',
        pet: isPetSpell(spell) ? spell.teleport_zone : '', recourse: spell.RecourseLink > 0 ? spell.RecourseLink : 0,
        effects
    };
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
// [str sta dex agi int wis cha], [mr cr dr fr pr], [ac, min hit, max hit, delay], special abilities, faction
function typeRow(row) {
    const eqClass = classOf(row.class);
    const listed = row.npc_spells_id === beastlordList ? classLists[shaman] : row.npc_spells_id;
    const list = listed > 0 && lists.has(listed) ? listed : 0;
    if (list) usedLists.add(list);
    return [cleanName(row.name), row.level, row.maxlevel || 0, 'takp', eqClass,
        list || (classLists[eqClass] ? -classLists[eqClass] : 0), row.mana || 0,
        [row.STR, row.STA, row.DEX, row.AGI, row._INT, row.WIS, row.CHA],
        [row.MR, row.CR, row.DR, row.FR, row.PR], [row.AC, row.mindmg, row.maxdmg, row.attack_delay],
        (row.special_abilities || '').split('^').filter(part => part && !laterSpecials.has(part.split(',')[0])).join('^'), factions.get(row.npc_faction_id)?.primaryfaction || 0];
}

// 20 to 34 are the guild masters of classes 1 to 15. 40, 41 and 61 trade and do not fight as a class.
function classOf(id) {
    const eqClass = id >= 20 && id <= 34 ? id - 19 : id >= 1 && id <= 15 ? id : 1;
    return eqClass === beastlord ? shaman : eqClass;
}
function spellKey(name) { return name.toLowerCase().replace(/[^a-z0-9]/g, ''); }
function periodOf(spell) { return period.get(spellKey(periodNames[spell.id] || spell.name)); }
// A spell that a class learns must be learnable at the time. Spells only creatures have stay.
function isLater(spell) {
    const known = periodOf(spell);
    if (known) return known.level > highestLevel && known.level <= 60;
    return Array.from({length: 15}, (_, i) => spell['classes' + (i + 1)]).some(level => level <= 65);
}
function cleanName(name) { return name.replace(/^[#!]+/, '').replace(/_/g, ' ').replace(/\d+$/, '').trim(); }
function zoneIndex(zone) {
    if (!zoneNames.includes(zone)) zoneNames.push(zone);
    return zoneNames.indexOf(zone);
}
function isPetSpell(spell) {
    return Array.from({length: 12}, (_, i) => spell['effectid' + (i + 1)]).some(effect => effect === 33 || effect === 71);
}
function launch(entry) {
    const later = entry.min_expansion > 0 || (entry.content_flags || '').includes('OldPlane_') === false
        && !!entry.content_flags && entry.content_flags !== 'May1999';
    return !later && !(entry.content_flags_disabled || '').includes('Classic_OldWorldDrops');
}
function mergedEntries(id) {
    const rows = listId => tables.npc_spells_entries.filter(row => row.npc_spells_id === listId);
    const own = rows(id), names = new Set(own.filter(launch).map(row => row.spellid)), parent = lists.get(id).parent_list;
    const all = [...own, ...(parent ? rows(parent).filter(row => !names.has(row.spellid)) : [])]
        .filter(row => spells.has(row.spellid));
    const later = new Set(all.filter(row => row.min_expansion > 0 || launch(row) && isLater(spells.get(row.spellid))));
    for (const row of later) if (launch(row)) dropped.set(row.spellid, spells.get(row.spellid).name);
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
            for (const entry of tables.npc_spells_entries.filter(entry => entry.npc_spells_id === base))
                tables.npc_spells_entries.push({...entry, npc_spells_id: id});
            tables.npc_spells_entries.push({npc_spells_id: id, spellid: spell.id, type: petSpellType, minlevel: 1,
                maxlevel: 255, priority: 1, manacost: -1, recast_delay: -1, resist_adjust: 0, min_expansion: 0});
            row.npc_spells_id = id;
            given.push(`${row.name} (${zone})`);
        }
    }
    console.log(`Given the pet they were seen with: ${given.join(', ')}`);
}
function checkClassLists() {
    const words = {2: 'Cleric', 12: 'Wizard', 11: 'Necromancer', 13: 'Magician', 14: 'Enchanter', 10: 'Shaman',
        6: 'Druid', 3: 'Paladin', 5: 'Shadowknight', 4: 'Ranger'};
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
