// Writes Scripts/Game/Content/ClassSpells.json: what every class can cast up to level 65, and the pets they summon.
//   node --max-old-space-size=8000 tools/import-class-spells.cjs <spdat.eff of 14 March 2000> <TAKP database dump .sql> <folder of dated spdat files>
// The spells up to level 50 of before Kunark come from the client file of the time. The dump fills what that file leaves to
// the server: how much magic a spell cuts through, limits, icons and pets. What a class got later comes from the dump as a
// whole, and the dated files say with which expansion. Sources and rules: docs/reference/class-spells.md
const fs = require('node:fs');
const path = require('node:path');
const readTables = require('./takp-dump.cjs');
const {spellKey} = require('./eq-spells.cjs');

const [client, dump, dated] = process.argv.slice(2);
if (!dated) throw Error('Usage: import-class-spells.cjs <spdat.eff> <dump.sql> <folder of dated spdat files>');
const eraOf = require('./spell-eras.cjs')(dated);
const content = path.join(__dirname, '../Scripts/Game/Content');

const maxLevel = 50, lastLevel = 65, recordSize = 560, blank = 254, charisma = 10, noClass = 61;
const classes = ['WARRIOR', 'CLERIC', 'PALADIN', 'RANGER', 'SHADOWKNIGHT', 'DRUID', 'MONK', 'BARD', 'ROGUE', 'SHAMAN', 'NECROMANCER', 'WIZARD', 'MAGICIAN', 'ENCHANTER', 'BEASTLORD'];
const move = 3, root = 99, noSpeed = -10000;
// The highest level of target these work on is known to the server only.
const levelLimited = [21, 22, 23, 31];
const pets = [33, 71, 106];
// Gate, rings and portals are in ZoneLines.json, and spells for a faction's favor in Abilities.cs.
const elsewhere = [19, 26, 83, 88, 145], evacuate = 88, translocate = 104, summonCorpse = 91;
// Spells that only do things this game does not have. The document lists them.
const useless = new Set([25, 61, 75, 81, 84, 94, 102, 103, 134, 135, 136, 137, 138, 139, 141, 142, 143, 148, 149]);
const endurance = 24, size = 89, bindSight = 73, petOnly = [14, 38];
// Not spells of a player: a copy of Fear for creatures, the skills Lay on Hands and Harm Touch, and what Vampiric Embrace sets off.
const notSpells = name => /Fear2$|^VampEmbrace|^Lay on Hands$|^Harm Touch$/.test(name);
// Pets that only draw or deal damage for a moment.
const unlike = new Set(['SumDecoy', 'Burnout']);

function readClient(file) {
    const data = fs.readFileSync(file), spells = [];
    for (let id = 0; (id + 1) * recordSize <= data.length; id++) {
        const at = id * recordSize;
        const text = (from, length) => data.toString('latin1', at + from, at + from + length).split('\0')[0].replaceAll('`', "'");
        const float = from => data.readFloatLE(at + from), int = from => data.readUInt32LE(at + from), short = from => data.readInt16LE(at + from), byte = from => data[at + from];
        if (!text(0, 32)) continue;
        spells.push({
            id, name: text(0, 32).trim(), pet: text(64, 32), onYou: text(224, 64), onOther: text(288, 64), fades: text(352, 64),
            range: float(416), area: float(420), push: float(424), cast: int(432), recovery: int(436), recast: int(440),
            durationFormula: int(444), duration: int(448), areaDuration: int(452), mana: data.readUInt16LE(at + 456),
            effects: [0, 1, 2, 3].map(i => [byte(506 + i), short(458 + i * 2), short(466 + i * 2), byte(498 + i)]),
            good: byte(503), resist: byte(505), target: byte(510), skill: byte(512),
            classes: Object.fromEntries(classes.slice(0, 14).map((name, i) => [name, byte(517 + i)]).filter(([, level]) => level > 0 && level < noClass && level <= maxLevel)),
        });
    }
    return spells;
}

const db = readTables(dump, ['spells_new', 'pets', 'npc_types', 'zone']);
const later = new Map(db.spells_new.map(spell => [spell.id, spell]));
const zones = new Set(db.zone.map(zone => zone.short_name));
const npcs = new Map(db.npc_types.map(npc => [npc.id, npc]));
const isBlank = ([kind, base]) => kind === blank || kind === charisma && !base;

const spells = {}, summoned = {}, left = [];
const listed = readClient(client), weaponSpell = 85, onOwn = [6, 14];
// The disc is a month older than the last classic spell file, so a few classic spells are not on it.
const kunarkOnly = new Set([243]); // Illusion: Iksar
const onDisc = new Set(listed.flatMap(spell => Object.keys(spell.classes).map(name => spell.id + ' ' + name)));
const castable = listed.filter(spell => Object.keys(spell.classes).length && !notSpells(spell.name));
// What a blessed weapon casts belongs to no class. For a shadow knight it is the spell with the next number.
const blessing = spell => spell.effects.filter(effect => effect[0] === weaponSpell).flatMap(effect => spell.classes.SHADOWKNIGHT || !onOwn.includes(spell.target) ? [effect[1], effect[1] + 1] : [effect[1]]);
const procs = new Set(castable.flatMap(blessing));
for (const spell of [...castable, ...listed.filter(spell => procs.has(spell.id)).map(spell => ({...spell, classes: {}}))]) {
    const filled = spell.effects.filter(effect => !isBlank(effect)), kinds = filled.map(effect => effect[0]);
    if (kinds.some(kind => elsewhere.includes(kind))) continue;
    if (petOnly.includes(spell.target) && kinds.some(kind => kind === size || kind === bindSight) || kinds.every(kind => useless.has(kind) || kind === endurance && kinds.length > 1)) { left.push(spell.name); continue; }
    const now = later.get(spell.id);
    if (!now) throw Error(`${spell.name} is not in the dump`);
    const effects = spell.effects.map(([kind, base, max, formula], slot) => {
        if (kind === move && base === noSpeed) return [root, base, max, 100, 0, slot];
        // The highest level of a corpse's owner is only known to the server. The client file has a 1 there.
        if (kind === summonCorpse) return [kind, now['effect_base_value' + (slot + 1)], max, formula, 0, slot];
        // The client file leaves some limits out. The later one is only used where the rest of the effect is the same.
        const twin = Array.from({length: 12}, (_, i) => i + 1).find(i => now['effectid' + i] === kind && (levelLimited.includes(kind) || now['effect_base_value' + i] === base));
        if (!max && twin && (levelLimited.includes(kind) || now['formula' + twin] === formula)) max = now['max' + twin];
        return [kind, base, max, formula, 0, slot];
    }).filter(effect => !isBlank(effect));
    const isPet = kinds.some(kind => pets.includes(kind));
    spells[spell.id] = {
        name: spell.name, classes: spell.classes, skill: spell.skill, icon: now.new_icon, cast: spell.cast, recovery: spell.recovery, recast: spell.recast, mana: spell.mana,
        range: spell.range, area: spell.area, areaDuration: spell.areaDuration, target: spell.target, resist: spell.resist, resistDiff: now.ResistDiff,
        // Four helpful spells are marked as harmful in the client file.
        good: spell.good || now.goodEffect ? 1 : 0, durationFormula: spell.durationFormula, duration: spell.duration, push: spell.push,
        onYou: spell.onYou, onOther: spell.onOther, fades: spell.fades, pet: isPet ? spell.pet : '', recourse: 0, effects,
    };
    if (!isPet) continue;
    const npc = npcs.get(db.pets.find(pet => pet.type === now.teleport_zone && pet.petpower <= 0)?.npcID);
    if (!npc) throw Error(`no pet ${spell.pet}`);
    summoned[spell.pet] = [npc.race, npc.level, npc.hp, npc.mindmg, npc.maxdmg, npc.attack_delay];
}

// ---------------------------------------------------------------------------------- what came after
for (const now of db.spells_new) {
    if (now.not_player_spell || now.IsDiscipline) continue;
    const eras = {}, learned = {};
    classes.forEach((name, i) => {
        const level = now['classes' + (i + 1)];
        if (!(level > 0 && level <= lastLevel) || spells[now.id]?.classes[name]) return;
        const era = Math.max(eraOf(now.id, i + 1, level), kunarkOnly.has(now.id) ? 1 : 0);
        // What the client file has for the class and is not in the list was left out above. Abilities bought with experience stand at level 1.
        if (onDisc.has(now.id + ' ' + name) || era >= 3 && level === 1) return;
        learned[name] = level;
        eras[name] = era;
    });
    if (!Object.keys(learned).length) continue;
    const known = spells[now.id];
    if (known) {
        known.classes = {...known.classes, ...learned};
        known.eras = {...known.eras, ...eras};
        continue;
    }
    const made = laterSpell(now);
    if (typeof made === 'string') { if (made) left.push(made); continue; }
    spells[now.id] = {...made, classes: learned, eras};
}
for (const spell of Object.values(spells))
    for (const id of blessing(spell))
        if (!spells[id] && later.has(id) && typeof laterSpell(later.get(id)) === 'object') spells[id] = {...laterSpell(later.get(id)), classes: {}};

/** A spell in the numbers of the dump, or the name of one that does nothing here. */
function laterSpell(now) {
    const name = now.name.replaceAll('`', "'").trim(), text = value => (value ?? '').replaceAll('`', "'");
    const effects = Array.from({length: 12}, (_, i) => [now['effectid' + (i + 1)], now['effect_base_value' + (i + 1)], now['max' + (i + 1)], now['formula' + (i + 1)], 0, i])
        .filter(effect => !isBlank(effect)).map(effect => effect[0] === move && effect[1] === noSpeed ? [root, noSpeed, effect[2], 100, 0, effect[5]] : effect[0] === 109 ? [32, ...effect.slice(1)] : effect);
    const kinds = effects.map(effect => effect[0]);
    // To the safe point of the same zone, or to another zone.
    if (kinds.some(kind => elsewhere.includes(kind)) && !(kinds.includes(evacuate) && now.teleport_zone === 'same')) return '';
    if (petOnly.includes(now.targettype) && kinds.some(kind => kind === size || kind === bindSight)) return name;
    if (kinds.every(kind => useless.has(kind) || kind === endurance && kinds.length > 1)) return name;
    const isPet = kinds.some(kind => pets.includes(kind));
    if (isPet) {
        const npc = npcs.get(db.pets.find(pet => pet.type === now.teleport_zone && pet.petpower <= 0)?.npcID);
        if (!npc || unlike.has(now.teleport_zone)) return name;
        summoned[now.teleport_zone] ??= [npc.race, npc.level, npc.hp, npc.mindmg, npc.maxdmg, npc.attack_delay];
    }
    // The later numbers for a group and for everyone near the singer, in the older ones.
    const target = now.targettype === 41 ? 3 : now.targettype === 40 ? now.goodEffect ? 3 : 4 : now.targettype;
    return {
        name, classes: {}, skill: now.skill, icon: now.new_icon, cast: now.cast_time, recovery: now.recovery_time, recast: now.recast_time, mana: now.mana,
        range: now.range, area: now.aoerange, areaDuration: now.AEDuration, target,
        // Chromatic and prismatic resistance are new kinds, which count as magic here.
        resist: now.resisttype > 5 ? 1 : now.resisttype, resistDiff: now.ResistDiff, good: now.goodEffect ? 1 : 0,
        durationFormula: now.buffdurationformula, duration: now.buffduration, push: now.pushback,
        onYou: text(now.cast_on_you), onOther: text(now.cast_on_other), fades: text(now.spell_fades), pet: isPet ? now.teleport_zone : '', recourse: 0,
        ...(kinds.includes(translocate) && zones.has(now.teleport_zone) ? {to: [now.teleport_zone, now.effect_base_value2, now.effect_base_value1, now.effect_base_value3, now.effect_base_value4]} : {}),
        effects: effects.filter(effect => effect[0] !== 148 && effect[0] !== 149),
    };
}

const lines = rows => `{\n${Object.entries(rows).map(([key, row]) => `${JSON.stringify(key)}:${JSON.stringify(row)}`).join(',\n')}\n}`;
fs.writeFileSync(path.join(content, 'ClassSpells.json'),
    `{"source":${JSON.stringify([path.basename(client), path.basename(dump), path.basename(dated)])},\n"spells":${lines(spells)},\n"pets":${lines(summoned)}}\n`);

const count = Object.fromEntries(classes.map(name => [name, Object.values(spells).filter(spell => spell.classes[name]).length]));
console.log(`${Object.keys(spells).length} spells`, count, `${Object.keys(summoned).length} pets`);
console.log(`left out: ${[...new Set(left)].sort().join(', ')}`);
const scrolls = new Set(Object.values(spells).map(spell => spellKey(spell.name)));
if (scrolls.size !== Object.keys(spells).length) console.log('some spells share a name');
