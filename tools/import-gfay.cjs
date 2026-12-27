// Run with the path to the user's zone_spawns/gfaydark.json export.
// Keep the original server XYZ order. Game conversion happens in EqZoneMapper.
const fs = require('node:fs');
const {zone, spawns, npcs, grids} = JSON.parse(fs.readFileSync(process.argv[2], 'utf8'));
if (zone !== 'gfaydark' || spawns.length !== 382) throw Error('Review source revision before importing.');
const models = {1:'hum huf',4:'elm elf',5:'him hif',7:'ham haf',12:'gnm gnf',
    15:'brm brf',25:'faf',34:'bat',38:'spi',42:'woe',54:'orc',56:'pif',69:'wil',
    89:'drk',91:'liz',106:'fem fef',109:'was',112:'gfm gff',113:'fdr',367:'ske'};
const result = [];
for (const [id,x,y,z,heading,respawn,,grid,entries] of spawns) {
    // Out of bounds, invisible quest trigger, and epic-era alternative respectively.
    if (id === 9520 || id === 58511) continue;
    const choices = entries.filter(([key]) => npcs[key].name !== 'Faelin Bloodbriar');
    if (!choices.length) continue;
    // One stable representative per spawn group. Keep a shaman at the tunnel camp.
    let roll = (Math.imul(id,2654435761) >>> 0) / 2**32 * choices.reduce((sum,[,w])=>sum+w,0);
    const [key] = choices.find(([k,w])=>id === 9526 ? npcs[k].name==='orc shaman' : (roll-=w)<0);
    const m = npcs[key], name = m.name.replace(/^#/,'');
    const model = models[m.race].split(' ')[m.gender] || models[m.race].split(' ')[0];
    const kind = m.merchant ? 'Merchant' : /^(Guard |Captain |Lieutenant )/.test(name) ? 'Guard'
        : /^(a |an |orc )/.test(name) && name !== 'a drunkard' || ['Grynn','Feyana Lightwing'].includes(name) ? 'Mob' : 'Npc';
    const row = {id,name,model,kind,level:m.level,size:m.size,hp:m.hp,min:m.mindmg,max:m.maxdmg,
        delay:m.delay,respawn,home:[x,y,z,heading],grid};
    if (grid) {
        // The static zone mesh has no moving lift cabins. Skip mid-air control points
        // and transfer between supported landings after a wait at the lift.
        row.points = grids[grid].flatMap((p,i)=>{
            if ((grid===205 && [35,49].includes(i)) || (grid===248 && [55,73].includes(i))) return [];
            const transfer = (grid===205 && [36,50].includes(i)) || (grid===248 && [56,74].includes(i));
            return [transfer ? [...p,1] : p];
        });
    }
    result.push(row);
}
const target = 'Scripts/Game/Content/Gfaydark.population.json';
fs.writeFileSync(target,'[\n'+result.map(row=>JSON.stringify(row)).join(',\n')+'\n]\n');
console.log(result.length,'spawns,',result.filter(r=>r.grid).length,'patrols');
