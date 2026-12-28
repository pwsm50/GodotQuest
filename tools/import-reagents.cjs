// Writes SpellReagents.json: what each class spell uses up, and what its caster only has to carry.
// node tools/import-reagents.cjs <alkabor_*.sql>
// Run it after import-class-spells.cjs. Rules: docs/reference/class-spells.md.
const fs=require('fs'),path=require('path');
const readTables=require('./takp-dump.cjs');
const [,,source]=process.argv;
if(!source) throw Error('usage: node tools/import-reagents.cjs <takp.sql>');
const content=path.join(__dirname,'../Scripts/Game/Content');
const db=readTables(source,['spells_new','items']);
const items=new Map(db.items.map(i=>[i.id,i])),spells=new Map(db.spells_new.map(s=>[s.id,s]));
const known=JSON.parse(fs.readFileSync(path.join(content,'ClassSpells.json'),'utf8')).spells;
// A song asks for an instrument by its skill, which the game has already.
const isInstrument=id=>[23,24,25,26].includes(items.get(id)?.itemtype);
// These make a summoned pet stronger and are not needed to call one.
const PET_FOCUS=new Set([20508,28144,11571,11569,11567,11566,11568,6360,6361,6362,6363]);
// Nothing in the game gives these.
const NOWHERE=new Set([2093]); // Small Portal Fragments
const uses={},carries={};
for(const id of Object.keys(known)){
  const s=spells.get(+id);
  if(!s) continue;
  const spent=[],kept=[];
  for(let k=1;k<=4;k++){
    const item=s['components'+k],focus=s['NoexpendReagent'+k];
    if(items.has(item)&&!isInstrument(item)&&!NOWHERE.has(item)) spent.push([item,Math.max(1,s['component_counts'+k])]);
    if(items.has(focus)&&!isInstrument(focus)&&!PET_FOCUS.has(focus)) kept.push(focus);
  }
  if(spent.length) uses[id]=spent;
  if(kept.length) carries[id]=kept;
}
const lines=o=>'{\n'+Object.entries(o).map(([k,v])=>`${JSON.stringify(k)}:${JSON.stringify(v)}`).join(',\n')+'\n}';
fs.writeFileSync(path.join(content,'SpellReagents.json'),`{"source":${JSON.stringify(path.basename(source))},\n"uses":${lines(uses)},\n"carries":${lines(carries)}}\n`);
console.log({uses:Object.keys(uses).length,carries:Object.keys(carries).length});
