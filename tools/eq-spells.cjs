// What the spell importers share: the client spell file of 14 March 2000, and the form in which the game reads a
// spell (MobClassDatabase.ReadSpell). Used by tools/mob-classes/build.cjs and tools/import-loot.cjs.
const fs = require('node:fs');
const path = require('node:path');

const completeHealing = 13, noEffect = 254, charisma = 10, summonPet = 33, summonUndead = 71, summonWarder = 106, teleport = 83;
const areaAroundTarget = 8;
const period = new Map(Object.entries(JSON.parse(fs.readFileSync(path.join(__dirname, 'mob-classes/spells-2000-03-14.json'))).spells)
    .map(([name, row]) => [spellKey(name), {name, level: row[0], mana: row[1], cast: row[2], range: row[3]}]));
const periodNames = {110: 'Malise', 111: 'Malisement', 131: 'Enstill', 473: 'Invoke Fear2'};

function spellKey(name) { return name.toLowerCase().replace(/[^a-z0-9]/g, ''); }
function periodOf(spell) { return period.get(spellKey(periodNames[spell.id] || spell.name)); }
function hasEffect(spell, ...kinds) {
    return Array.from({length: 12}, (_, i) => spell['effectid' + (i + 1)]).some(effect => kinds.includes(effect));
}
function isPetSpell(spell) { return hasEffect(spell, summonPet, summonUndead, summonWarder); }

function spellRow(spell) {
    const effects = [];
    for (let slot = 1; slot <= 12; slot++) {
        const effect = spell['effectid' + slot], base = spell['effect_base_value' + slot];
        if (effect === noEffect || (effect === charisma && !base)) continue;
        effects.push([effect, spell.id === completeHealing ? 10000 : base, spell['max' + slot], spell['formula' + slot], spell['effect_limit_value' + slot]]);
    }
    const row = {
        name: periodNames[spell.id] || spell.name.trim(), cast: periodOf(spell)?.cast || spell.cast_time, recovery: spell.recovery_time, recast: spell.recast_time,
        mana: periodOf(spell)?.mana || spell.mana, range: periodOf(spell)?.range || spell.range, area: spell.aoerange, target: spell.targettype,
        resist: spell.resisttype, resistDiff: spell.ResistDiff, good: spell.goodEffect,
        durationFormula: spell.buffdurationformula, duration: spell.buffduration, push: spell.pushback,
        onYou: spell.cast_on_you || '', onOther: spell.cast_on_other || '', fades: spell.spell_fades || '',
        pet: isPetSpell(spell) ? spell.teleport_zone : '', recourse: spell.RecourseLink > 0 ? spell.RecourseLink : 0,
        effects
    };
    // A rain falls once every 2.5 seconds for this long. Shorter times mean nothing.
    if (spell.AEDuration >= 2500 && spell.targettype === areaAroundTarget) row.areaDuration = spell.AEDuration;
    if (spell.npc_no_los) row.ignoresWalls = 1;
    // Zone, then x, y, z and heading in EverQuest's own coordinates.
    if (hasEffect(spell, teleport))
        row.to = [spell.teleport_zone, spell.effect_base_value2, spell.effect_base_value1, spell.effect_base_value3, spell.effect_base_value4];
    return row;
}

module.exports = {spellKey, periodOf, isPetSpell, spellRow};
