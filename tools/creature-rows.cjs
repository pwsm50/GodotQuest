// How the importers describe a creature in the game's files, from its row in the TAKP database.
const fs = require('node:fs'), path = require('node:path');
const MODELS = require('./eq-race-models.cjs'), { isBoss } = require('./zone-research.cjs');
const FOLK = new Set(JSON.parse(fs.readFileSync(path.join(__dirname, 'population-rules.json'), 'utf8')).folk);
const plain = name => name.replace(/^#+/, '').replace(/_/g, ' ').trim();
const num = v => Math.round(v * 100) / 100;
/** @param tables the rows of npc_types and npc_faction */
module.exports = function creatures(tables) {
    const npcs = new Map(tables.npc_types.map(n => [n.id, n])), factions = new Set(tables.npc_faction.map(f => f.id)), missing = new Set();
    function creature(id, city, expansion) {
        const n = npcs.get(id), abilities = new Set((n.special_abilities ?? '').split('^').filter(a => a.split(',')[1] !== '0').map(a => Number(a.split(',')[0])));
        const model = MODELS[n.race]?.[n.gender] ?? MODELS[n.race]?.[0];
        if (!model) missing.add(n.race);
        const folk = FOLK.has(n.race), safe = abilities.has(35) || abilities.has(24) && abilities.has(25) || [11, 60, 66, 67].includes(n.bodytype);
        const row = {
            n: plain(n.name), m: model ?? 'hum', k: n.class === 41 && n.merchant_id ? 'Merchant' : safe ? 'Npc' : city && folk ? 'QuestNpc' : 'Mob', lv: n.level, sz: num(n.size || 6), hp: n.hp,
            d: [n.mindmg, n.maxdmg, n.attack_delay], w: num(n.walkspeed ?? .4), r: n.aggroradius || 70,
        };
        if (n.maxlevel > n.level) row.lx = n.maxlevel;
        if (n.texture > 0 && n.texture < 100) row.t = n.texture;
        if (n.helmtexture > 0 && n.helmtexture < 100) row.h = n.helmtexture;
        if (factions.has(n.npc_faction_id)) row.f = n.npc_faction_id;
        if (row.k === 'Mob' && isBoss(n, expansion)) row.raid = true;
        if (n.underwater || [24, 61, 74, 103, 105, 110, 116, 35].includes(n.race)) row.swim = true;
        if (n.flymode > 0 && n.flymode !== 2) row.fly = true;
        // Triggers and controllers have no body. They still run their scripts.
        if (n.race === 127 || [65, 66, 67].includes(n.bodytype)) row.unseen = true;
        return row;
    }
    // Which races have no model.
    return Object.assign(creature, { missing });
};
module.exports.plain = plain;
