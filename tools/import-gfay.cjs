// Run with the path to the user's zone_spawns/gfaydark.json export.
// Keep the original server XYZ order. Game conversion happens in EqZoneMapper.
const fs = require('node:fs');
const {zone, spawns, npcs, grids} = JSON.parse(fs.readFileSync(process.argv[2], 'utf8'));
if (zone !== 'gfaydark' || spawns.length !== 382) throw Error('Review source revision before importing.');
const models = {1:'hum huf',4:'elm elf',5:'him hif',7:'ham haf',12:'gnm gnf',
    15:'brm brf',25:'faf',34:'bat',38:'spi',42:'woe',54:'orc',56:'pif',69:'wil',
    89:'drk',91:'all',106:'fem fef',109:'was',112:'gfm gff',113:'dri',367:'ske'};
const result = [];
function modelFor(m) {
    // The export uses guard race 112 for many civilian Kelethin services.
    const civilian = m.race === 112 && (m.merchant || m.name === 'Banker Willaen');
    const codes = models[civilian ? 4 : m.race].split(' ');
    return codes[m.gender] || codes[0];
}
// These four points have grid 0 in the export. Local loops sampled against the
// zone collision mesh, ending at home. Negative grid IDs distinguish inferred paths.
const batLoops = {
    9171:[[1121,1550.38,-5.54],[1138,1565.38,-8.31],[1124,1584.38,-11.6],[1096,1581.38,-7.72],[1100,1568.38,-5.57]],
    9178:[[-2099,-1531,17],[-2077,-1526,24.57],[-2079,-1503,26.3],[-2104,-1492,24.61],[-2108,-1505,23.7]],
    9186:[[-103,97,2.28],[-125,92,1.12],[-123,69,.67],[-98,58,1.11],[-94,71,2.03]],
    9516:[[-2043,1833,-42.91],[-2060,1818,-42.95],[-2046,1799,-42.95],[-2018,1802,-42.78],[-2022,1815,-42.95]]
};
for (const [id,x,y,z,heading,respawn,,grid,entries] of spawns) {
    // Out of bounds and invisible quest trigger.
    if (id === 9520 || id === 58511) continue;
    const choices = entries.filter(([key]) => npcs[key].name !== 'Faelin Bloodbriar');
    if (!choices.length) continue;
    // Reproduce the old representative solely for persistent IDs and pre-roll saves.
    let roll = (Math.imul(id,2654435761) >>> 0) / 2**32 * choices.reduce((sum,[,w])=>sum+w,0);
    const [key] = choices.find(([k,w])=>id === 9526 ? npcs[k].name==='orc shaman' : (roll-=w)<0);
    const m = npcs[key], name = m.name.replace(/^#/,'');
    const model = modelFor(m);
    const kind = m.merchant ? 'Merchant' : /^(Guard |Captain |Lieutenant )/.test(name) ? 'Guard'
        : /^(a |an |orc )/.test(name) && name !== 'a drunkard' || ['Grynn','Feyana Lightwing'].includes(name) ? 'Mob' : 'Npc';
    const row = {id,type:key,name,model,kind,level:m.level,size:m.size,hp:m.hp,min:m.mindmg,max:m.maxdmg,
        delay:m.delay,respawn,home:[x,y,z,heading],grid};
    if (entries.length > 1) {
        row.legacyType = key;
        row.choices = entries.map(([type,weight])=>{
            const v = npcs[type];
            if (!v || !Number.isInteger(weight) || weight < 0 || !models[v.race])
                throw Error('Invalid occupant at '+id);
            return {type,weight,name:v.name.replace(/^#/,''),model:modelFor(v),
                level:v.level,size:v.size,hp:v.hp,min:v.mindmg,max:v.maxdmg,delay:v.delay};
        });
    }
    if (grid) {
        // The static zone mesh has no moving lift cabins. Skip mid-air control points
        // and transfer between supported landings after a wait at the lift.
        row.points = grids[grid].flatMap((p,i)=>{
            if ((grid===205 && [35,49].includes(i)) || (grid===248 && [55,73].includes(i))) return [];
            const transfer = (grid===205 && [36,50].includes(i)) || (grid===248 && [56,74].includes(i));
            return [transfer ? [...p,1] : p];
        });
    }
    if (!grid && batLoops[id] && (model === 'bat' || row.choices?.some(c=>c.model==='bat'))) {
        row.grid = -id;
        row.points = batLoops[id].map(p=>[...p,-1,0]);
    }
    result.push(row);
}
const target = 'Scripts/Game/Content/Gfaydark.population.json';
fs.writeFileSync(target,'[\n'+result.map(row=>JSON.stringify(row)).join(',\n')+'\n]\n');
console.log(result.length,'spawns,',result.filter(r=>r.grid).length,'patrols');
