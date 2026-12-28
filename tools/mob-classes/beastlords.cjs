// Gives the beastlords in Scripts/Game/Content/MobClasses.json their own class, spells and warders.
//
// Run: node tools/mob-classes/beastlords.cjs
// build.cjs does the same from the TAKP dump. This is for whoever does not have the dump: it reads what the repository
// holds of it. Two things are missing there and come from the nearest thing that is known, until build.cjs runs again:
// the list "Default Beastlord List", which is taken to be "Default Pet Beastlord List" without its pets, and the
// stats and resists of the warders, which are those of the other summoned pet closest in level.
const fs = require('node:fs');
const path = require('node:path');

const root = path.join(__dirname, '..', '..');
const file = path.join(root, 'Scripts/Game/Content/MobClasses.json');
const read = name => JSON.parse(fs.readFileSync(path.join(root, name), 'utf8'));
const beastlord = 15, guildMaster = 34, shaman = 10, warrior = 1, defaultList = 12, petList = 524, petUse = 32;
// The kind of body that the shamans' spirit wolves have.
const spirit = 28;
// Rows of `types`: 5 is the source, 6 the class, 7 the spell list.
const source = 5, eqClass = 6, spellList = 7;

const data = JSON.parse(fs.readFileSync(file, 'utf8'));
if (data.classLists[beastlord]) throw Error('MobClasses.json has its beastlords already');
const {spells: known, pets: warders} = read('Scripts/Game/Content/ClassSpells.json');

const own = data.lists[petList];
data.lists[defaultList] = {...own, name: 'Default Beastlord List', spells: own.spells.filter(entry => entry[1] !== petUse)};
data.classLists[beastlord] = defaultList;

for (const [id] of own.spells.filter(entry => entry[1] === petUse)) {
    const type = known[id].pet, [race, level, hp, least, most, delay] = warders[type];
    data.spells[id].pet = type;
    const [near] = Object.entries(data.pets).filter(([name, pet]) => /^(SpiritWolf|skel_pet_)/.test(name) && pet.row[4] === warrior)
        .map(([, pet]) => pet.row)
        .sort((a, b) => Math.abs(a[1] - level) - Math.abs(b[1] - level));
    // Its blows are magical from level 11 like those of every summoned pet, and it never runs.
    data.pets[type] = {race, gender: 2, size: 6, hp, row: [type, level, 0, 'takp', warrior, 0, 0, near[7], near[8],
        [near[9][0], least, most, delay], level > 10 ? '10,1^21,1' : '21,1', 0, [spirit, 0, 1]]};
}

const takp = new Map(fs.readFileSync(path.join(root, 'docs/research/factions/evidence/t-npc.tsv'), 'utf8').split('\n').slice(1)
    .map(line => line.split('\t')).map(columns => [+columns[0], +columns[5]]));
const projectEq = new Map();
const zones = path.join(root, 'docs/research/zone-populations/zones');
for (const zone of data.zones) if (fs.existsSync(path.join(zones, zone, 'peq.json')))
    for (const row of Object.values(JSON.parse(fs.readFileSync(path.join(zones, zone, 'peq.json'), 'utf8')).npcTypes)) projectEq.set(row.id, row.class);

const shamanLists = Object.keys(data.lists).filter(id => id % 10000000 === data.classLists[shaman]).map(Number), found = [];
for (const row of data.types) {
    if (![beastlord, guildMaster].includes((row[source] === 'takp' ? takp : projectEq).get(row[0]))) continue;
    row[eqClass] = beastlord;
    // Whoever has a list of their own keeps it.
    if (shamanLists.includes(Math.abs(row[spellList]))) row[spellList] = Math.sign(row[spellList]) * defaultList;
    found.push(`${row[2]} (${row[1].map(zone => data.zones[zone]).join(', ')})`);
}

const section = name => `"${name}":{\n${Object.entries(data[name]).map(([key, row]) => JSON.stringify(key) + ':' + JSON.stringify(row)).join(',\n')}\n}`;
fs.writeFileSync(file, `{
"note":${JSON.stringify(data.note)},
"source":${JSON.stringify(data.source)},
"zones":${JSON.stringify(data.zones)},
"classLists":${JSON.stringify(data.classLists)},
${section('spells')},
${section('lists')},
${section('pets')},
"types":[
${data.types.map(row => JSON.stringify(row)).join(',\n')}
]
}
`);
console.log(`${found.length} beastlords: ${found.join(', ')}`);
