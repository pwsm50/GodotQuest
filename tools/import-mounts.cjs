// Writes Mounts.json: what each summoning spell puts under its caster, and the zones where nobody can ride.
// node tools/import-mounts.cjs <takp.sql>
// See docs/reference/mounts.md.
const fs=require('fs'),path=require('path');
const readTables=require('./takp-dump.cjs');
const [,,dump]=process.argv;
if(!dump) throw new Error('node tools/import-mounts.cjs <takp.sql>');
const db=readTables(dump,['spells_new','horses','zone']);
const SummonHorse=113,Horse=216,LastSpell=4000;
const horses=new Map(db.horses.filter(h=>h.race===Horse).map(h=>[h.filename.toLowerCase(),h]));
// A player runs at 0.7 in the same units.
const percent=speed=>Math.round((speed/.7-1)*100);
const spells={};
for(const s of db.spells_new){
  if(s.id>LastSpell||![1,2,3,4,5,6,7,8,9,10,11,12].some(n=>s['effectid'+n]===SummonHorse)) continue;
  const h=horses.get(String(s.teleport_zone).toLowerCase());
  // The other sex of the horse is the drogmor.
  if(h) spells[s.id]=[h.gender,h.texture,percent(h.mountspeed)];
}
// The spells work outdoors only, and not in Sanctus Seru.
const indoors=db.zone.filter(z=>!z.castoutdoor||z.short_name==='sseru').map(z=>z.short_name).sort();
fs.writeFileSync(path.join(__dirname,'../Scripts/Game/Content/Mounts.json'),
  `{"spells":{\n${Object.entries(spells).map(([id,m])=>`"${id}":${JSON.stringify(m)}`).join(',\n')}\n},\n"indoors":${JSON.stringify([...new Set(indoors)])}}\n`);
console.log(`${Object.keys(spells).length} mounts, ${indoors.length} zones without riding`);
