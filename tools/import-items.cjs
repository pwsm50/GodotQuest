// Writes Items.json: every EverQuest item up to Planes of Power that no creature drops and no merchant sells here, with
// the spells and pets behind their effects, and the numbers that Loot.items.json lacks for the items it has.
// node tools/import-items.cjs [EverQuest folder]
// Reads the item research in docs/research/items. The messages and destinations of the spells are not in it. They come from
// the local EverQuest files (spells_us.txt, spells_us_str.txt) or, without a folder, from the last Items.json.
// See docs/reference/item-catalog.md.
const fs=require('fs'),path=require('path');
const {spellRow,isPetSpell,spellKey}=require('./eq-spells.cjs');
const {slug,itemRow}=require('./item-rows.cjs');
const repo=path.join(__dirname,'..'),content=path.join(repo,'Scripts/Game/Content'),tables=path.join(repo,'docs/research/items/tables');
const [,,eqFolder]=process.argv;
const json=name=>JSON.parse(fs.readFileSync(path.join(content,name),'utf8'));

function sheet(name){
  const [head,...rows]=fs.readFileSync(path.join(tables,name),'utf8').split(/\r?\n/).filter(Boolean).map(l=>l.split('\t'));
  return new Map(rows.map(cells=>{
    // ∅ is empty, and an apostrophe guards text that a spreadsheet would take for a formula.
    const row=Object.fromEntries(head.map((k,n)=>[k,cells[n]==='∅'||cells[n]===undefined?null:/^-?\d+(\.\d+)?$/.test(cells[n])&&!['Name','name','lore'].includes(k)?+cells[n]:cells[n].replace(/^'(?=[=+@-])/,'')]));
    return [row.id,row];
  }));
}
const source=sheet('t-items.tsv'),spellSource=sheet('t-spells.tsv');
const known=id=>id>0&&spellSource.has(id);
const old=fs.existsSync(path.join(content,'Items.json'))?json('Items.json'):{spells:{}};

// ---------------------------------------------------------------- items
const loot=json('Loot.items.json'),inWorld=new Set(loot.map(i=>i.eq));
// The rows that are only notes of the database's makers.
const isItem=i=>i.Name&&!i.Name.startsWith('#')&&slug(i.Name);

// Kunark and Velious brought new armor textures for the new bodies. The bodies here are the older ones, so each new kind
// shows the old one that it follows: its wearers are the leather, chain, plate and monk classes.
const OLDER_LOOK={5:0,7:2,17:1,18:2,19:3,20:1,21:2,22:3,23:4};
// Held things without a model in the local files take the most common model of their type.
const NO_MODEL=new Set(['it11011','it230','it10754','it10766','it10686','it10757','it10695']);
const usual=new Map;
{
  const count=new Map;
  for(const i of source.values()) if(/^IT\d+$/.test(i.idfile||'')&&!['IT63','IT64'].includes(i.idfile)&&!NO_MODEL.has(i.idfile.toLowerCase())){
    const c=count.get(i.itemtype)??count.set(i.itemtype,new Map).get(i.itemtype); c.set(i.idfile,(c.get(i.idfile)??0)+1); }
  for(const [type,c] of count) usual.set(type,[...c].sort((a,b)=>b[1]-a[1])[0][0].toLowerCase());
}

const FOCUS=6;
/** What the loot importer leaves out. */
function extras(i){
  const o={};
  if(i.reqlevel>0) o.level=i.reqlevel;
  if(i.reclevel>0) o.best=i.reclevel;
  if(i.elemdmgamt>0&&i.elemdmgtype>=1&&i.elemdmgtype<=5) o.element=[i.elemdmgtype,i.elemdmgamt];
  // Race, body type, damage. Only one of the two is set.
  if(i.banedmgamt>0&&(i.banedmgrace>0||i.banedmgbody>0)) o.bane=[Math.max(0,i.banedmgrace),Math.max(0,i.banedmgbody),i.banedmgamt];
  if(i.focustype===FOCUS&&known(i.focuseffect)) o.focus=i.focuseffect;
  return o;
}

const taken=new Set(loot.map(i=>i.id)),items=[],more={};
for(const i of [...source.values()].sort((a,b)=>a.id-b.id)){
  if(inWorld.has(i.id)){ const o=extras(i); if(Object.keys(o).length) more[i.id]=o; continue; }
  if(!isItem(i)) continue;
  // Saves hold these ids. A name that is taken gets the item number, so later additions change nothing.
  const key=slug(i.Name),id=taken.has(key)?`${key}_${i.id}`:key;
  taken.add(id);
  const row=itemRow(i,id,known);
  if(row.material in OLDER_LOOK) { row.material=OLDER_LOOK[row.material]; if(!row.material) delete row.material; }
  if(NO_MODEL.has(row.model)) row.model=usual.get(i.itemtype);
  items.push(Object.assign(row,extras(i)));
}

// ---------------------------------------------------------------- spells
const texts=new Map,places=new Map;
if(eqFolder){
  const read=name=>fs.readFileSync(path.join(eqFolder,name),'utf8').split(/\r?\n/).map(l=>l.split('^'));
  for(const c of read('spells_us_str.txt')) texts.set(+c[0],{onYou:c[3]??'',onOther:c[4]??'',fades:c[5]??''});
  for(const c of read('spells_us.txt')) places.set(+c[0],{name:c[1],zone:c[3]});
}
// Names that changed, for numbers that now mean another spell and whose messages do not fit.
const OTHER_SPELL=new Set([1392]);
// Pets that the research has only by name and level. Hit points and blows are those of the mage's or enchanter's pet of about that level.
const PETS={858:['DALSkelGolin25',[60,25,770,1,28,30]],1721:['SumHammer',[127,41,1640,16,56,28]],1722:['SumSword',[127,50,2100,16,56,28]],1936:['SumMageMultiElement',[75,49,3075,16,56,28]]};
const have=json('ItemSpells.json').spells,spells={},pets={},gone=[];
// The creatures' spells already know the shaman's wolves.
const mobs=json('MobClasses.json');
for(const [id,s] of Object.entries(mobs.spells)) if(!PETS[id]&&mobs.pets[s.pet]){ const p=mobs.pets[s.pet],[,min,max,delay]=p.row[9]; PETS[id]=[s.pet,[p.race,p.row[1],p.hp,min,max,delay]]; }
const ADD_PROC=85;
const wanted=new Set([...items,...Object.values(more)].flatMap(i=>[i.click?.[0],i.proc?.[0],i.worn?.[0],i.focus]).filter(Boolean));
// A set grows while it is walked, so this also takes the spells that others put on a weapon.
for(const id of wanted){ const s=spellSource.get(id); for(let k=1;k<=12;k++) if(s['effectid'+k]===ADD_PROC&&known(s['effect_base_value'+k])) wanted.add(s['effect_base_value'+k]); }
for(const id of [...wanted].sort((a,b)=>a-b)){
  if(have[id]) continue;
  const s=spellSource.get(id),last=old.spells[id];
  const text=OTHER_SPELL.has(id)?{}:eqFolder?texts.get(id)??{}:last??{};
  const zone=eqFolder?places.get(id)?.zone??'':last?.to?.[0]??'';
  Object.assign(s,{name:s.name??'',cast_on_you:text.onYou,cast_on_other:text.onOther,spell_fades:text.fades,teleport_zone:isPetSpell(s)?PETS[id]?.[0]??'':zone});
  if(isPetSpell(s)){ if(PETS[id]) pets[PETS[id][0]]=PETS[id][1]; else gone.push(`${id} ${s.name}`); }
  spells[id]=spellRow(s);
  if(spells[id].to&&!zone) delete spells[id].to;
}

const lines=o=>'{\n'+Object.entries(o).map(([k,v])=>`${JSON.stringify(k)}:${JSON.stringify(v)}`).join(',\n')+'\n}';
fs.writeFileSync(path.join(content,'Items.json'),`{"source":"docs/research/items (alkabor_2026-11-18-04_06.sql)",\n"items":[\n${items.map(i=>JSON.stringify(i)).join(',\n')}\n],\n"more":${lines(more)},\n"spells":${lines(spells)},\n"pets":${lines(pets)}}\n`);

// The research and the dump behind Loot.items.json are the same database, so its rows must come out the same.
const differ=loot.filter(i=>source.has(i.eq)&&JSON.stringify(itemRow(source.get(i.eq),i.id,known))!==JSON.stringify(i));
console.log({items:items.length,skipped:[...source.values()].filter(i=>!inWorld.has(i.id)&&!isItem(i)).map(i=>`${i.id} ${i.Name}`),more:Object.keys(more).length,spells:Object.keys(spells).length,withoutPet:gone,
  renamed:eqFolder?Object.keys(spells).filter(id=>places.has(+id)&&spellKey(places.get(+id).name)!==spellKey(spells[id].name)).length:0,
  lootRowsThatDiffer:differ.length});
for(const i of differ.slice(0,8)) console.log(JSON.stringify(i)+'\n'+JSON.stringify(itemRow(source.get(i.eq),i.id,known)));
