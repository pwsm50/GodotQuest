// Builds the game's loot tables, merchant stock and the items of both from an EQMacEmu (TAKP) database dump.
// node tools/import-loot.cjs <alkabor_*.sql> [quarm_*.sql]
// The optional second dump is only compared, never imported. See docs/reference/loot-tables.md and merchants.md.
const fs=require('fs'),path=require('path');
const {spellRow,isPetSpell}=require('./eq-spells.cjs');
const repo=path.join(__dirname,'..'),zonesDir=path.join(repo,'docs/research/zone-populations/zones');
const [,,source,compare]=process.argv;
if(!source) throw Error('usage: node tools/import-loot.cjs <takp.sql> [quarm.sql]');

// The state of the world these tables describe: March 2000, before the first expansion, with the planes open.
// Paul also wants every item that had been removed by then, so what only the earlier states dropped is added below.
const EXPANSION=0, FLAGS=new Set(['OldPlane_Hate_Sky','OldPlane_Fear','May1999','GoingPostal']);
// Earlier states: before 1999-10-13, and the planes as they first opened.
const EARLIER=[new Set(['Classic_OldWorldDrops','OldPlane_Hate_Sky','OldPlane_Fear','May1999','GoingPostal']),new Set(['Classic_OldWorldDrops','OldPlane_Fear','May1999','GoingPostal'])];
const active=(x,flags=FLAGS)=>!!x && !(x.min_expansion>-1 && EXPANSION<x.min_expansion) && !(x.max_expansion>-1 && EXPANSION>x.max_expansion)
  && split(x.content_flags).every(f=>flags.has(f)) && !split(x.content_flags_disabled).some(f=>flags.has(f));
const anyState=x=>[FLAGS,...EARLIER].some(flags=>active(x,flags));
function split(s){return (s||'').split(',').filter(Boolean)}

function readDump(file){
  const want=new Set(['npc_types','loottable','loottable_entries','lootdrop','lootdrop_entries','items','global_loot','spells_new','merchantlist','pets']);
  const t=fs.readFileSync(file,'latin1'),cols={},db={};
  for(const m of t.matchAll(/^CREATE TABLE `(\w+)` \(([\s\S]*?)^\)/gm))
    if(want.has(m[1])) { cols[m[1]]=[...m[2].matchAll(/^\s*`(\w+)`/gm)].map(x=>x[1]); db[m[1]]=[]; }
  const re=/^INSERT INTO `(\w+)` VALUES/gm; let m;
  while(m=re.exec(t)){
    const names=cols[m[1]]; if(!names) continue;
    let j=re.lastIndex;
    for(;;){
      while(' \r\n\t,'.includes(t[j])) j++;
      if(t[j]!=='(') break;
      j++; const row={}; let c=0;
      for(;;){
        while(' \r\n\t'.includes(t[j])) j++;
        let v;
        if(t[j]==="'"){
          j++; let s='';
          while(t[j]!=="'"||t[j+1]==="'"){ if(t[j]==='\\'){s+=t[j+1];j+=2} else if(t[j]==="'"){s+="'";j+=2} else s+=t[j++]; }
          j++; v=Buffer.from(s,'latin1').toString('utf8');
        } else { const k=j; while(t[j]!==','&&t[j]!==')') j++; const x=t.slice(k,j).trim(); v=x==='NULL'?null:isNaN(x)?x:+x; }
        row[names[c++]]=v;
        while(' \r\n\t'.includes(t[j])) j++;
        if(t[j++]===')') break;
      }
      db[m[1]].push(row);
    }
    re.lastIndex=j;
  }
  const group=(rows,key)=>{const o=new Map;for(const r of rows)(o.get(r[key])??o.set(r[key],[]).get(r[key])).push(r);return o};
  const index=(rows,key)=>new Map(rows.map(r=>[r[key],r]));
  return {npcs:index(db.npc_types,'id'),items:index(db.items,'id'),tables:index(db.loottable,'id'),drops:index(db.lootdrop,'id'),
    tableEntries:group(db.loottable_entries,'loottable_id'),dropEntries:group(db.lootdrop_entries,'lootdrop_id'),
    globals:db.global_loot,pets:db.pets,stock:group(db.merchantlist,'merchantid'),spells:index(db.spells_new,'id')};
}
const db=readDump(source);

// ---------------------------------------------------------------- creatures
const zones=[{short:'gfaydark',name:'Greater Faydark',id:54,types:[...db.npcs.keys()].filter(id=>Math.floor(id/1000)===54)}];
const laterOnly=new Set;
for(const short of fs.readdirSync(zonesDir).sort()){
  const z=JSON.parse(fs.readFileSync(path.join(zonesDir,short,'takp.json'))),seen=new Map,open=new Map;
  // Creatures of the launch state keep their tables too, so that a zone can still use its first version, as with the old Splitpaw.
  const here=e=>!e||[FLAGS,new Set(['Classic_OldWorldDrops','May1999','GoingPostal'])].some(flags=>
    active({min_expansion:e.minExpansion,max_expansion:e.maxExpansion,content_flags:e.requiresFlag,content_flags_disabled:e.disabledByFlag},flags));
  for(const p of z.points) open.set(p.group,open.get(p.group)||here(p.era));
  for(const g of z.groups) for(const e of g.entries)
    seen.set(e.npc,seen.get(e.npc)||open.get(g.id)!==false&&here(e.era));
  const types=new Set(Object.keys(z.npcTypes).map(Number));
  for(const id of db.npcs.keys()) if(Math.floor(id/1000)===z.zone.id) types.add(id);
  for(const [id,ok] of seen) if(!ok) laterOnly.add(id);
  zones.push({short,name:z.zone.name,id:z.zone.id,types:[...types].filter(id=>db.npcs.has(id)).sort((a,b)=>a-b)});
}

// Removed drops that the database no longer has, from an October 1999 Lower Guk list (docs/reference/loot-tables.md).
// It calls one item of each named creature common and one rare, which the database stores as 75 and 25.
const LOST_DROPS={
  22513:{npc:171,entries:[['Guise of the Deceiver',2469,37.5],['Mask of Deception',2472,37.5],['Serrated Bone Dirk',7502,25]]}, // ghoul assassin; the mask replaced the guise, so they share its 75
  106004:{npc:135,entries:[['Bag of Sewn Evil-Eye',17354,75],['Manastone',13401,25]]}, // evil eye
};
for(const [drop,{npc,entries}] of Object.entries(LOST_DROPS)){
  const rows=db.dropEntries.get(+drop);
  if(!rows||!(db.tableEntries.get(db.npcs.get(66000+npc)?.loottable_id)??[]).some(e=>e.lootdrop_id===+drop)) throw Error(`drop list ${drop} moved, check LOST_DROPS`);
  db.dropEntries.set(+drop,entries.map(([name,id,chance])=>{
    if(db.items.get(id)?.Name.replace(/`/g,"'").toLowerCase()!==name.toLowerCase()) throw Error(`item ${id} is not ${name}`);
    return {...rows[0],item_id:id,chance};
  }));
}

// ---------------------------------------------------------------- tables
const clean=s=>s.replace(/^#+/,'').replace(/_/g,' ').replace(/`/g,"'").trim();
const num=x=>+(+x).toFixed(4);
// Other values than 1 mark items that EverQuest never stacks. Their count is a number of charges.
const stacks=i=>i.stackable===1&&i.stacksize>1;
const tables={},drops={},used=new Set,rejected=new Set;
// No classic item had a required level, so these are ungated drops from later revamps.
const later=id=>db.items.get(id).reqlevel>0&&!!rejected.add(db.items.get(id).Name);
const usable=(x,flags)=>active(x,flags)&&x.chance>0&&db.items.has(x.item_id)&&!later(x.item_id);
const listed=(id,flags)=>active(db.drops.get(id),flags)?(db.dropEntries.get(id)??[]).filter(x=>usable(x,flags)):[];

// The items that creatures dropped earlier and that nothing drops in March 2000.
const removed=new Set;
{
  const creatures=zones.flatMap(z=>z.types).filter(id=>!laterOnly.has(id)).map(id=>db.npcs.get(id).loottable_id);
  const itemsOf=flags=>new Set([...new Set(creatures),...db.globals.filter(g=>g.enabled&&active(g,flags)).map(g=>g.loottable_id)]
    .filter(id=>active(db.tables.get(id),flags)).flatMap(id=>db.tableEntries.get(id)??[]).filter(e=>e.probability&&e.multiplier).flatMap(e=>listed(e.lootdrop_id,flags)).map(x=>x.item_id));
  const now=itemsOf(FLAGS);
  for(const flags of EARLIER) for(const id of itemsOf(flags)) if(!now.has(id)) removed.add(id);
}
/** The lists of a table in March 2000, with the removed items back in them. */
function tableLists(id){
  const rows=db.tableEntries.get(id)??[],lists=new Map;
  if(active(db.tables.get(id))) for(const e of rows) if(e.probability&&e.multiplier){ const l=listed(e.lootdrop_id,FLAGS); if(l.length) lists.set(e,l); }
  for(const e of rows){
    if(!e.probability||!e.multiplier) continue;
    const old=EARLIER.map(flags=>listed(e.lootdrop_id,flags)).find(l=>l.some(x=>removed.has(x.item_id)));
    if(!old) continue;
    const back=old.filter(x=>removed.has(x.item_id)),current=lists.get(e);
    if(current){
      // Same list: a removed item shares the chance of the item that took its place, or takes its own place back.
      const gone=current.filter(x=>!old.some(o=>o.item_id===x.item_id)),half=gone.length===back.length&&gone.every((x,i)=>x.chance===back[i].chance);
      if(gone.length&&!half) throw Error(`drop list ${e.lootdrop_id}: cannot split the chance`);
      lists.set(e,[...current.map(x=>gone.includes(x)?{...x,chance:x.chance/2}:x),...back.map(x=>half?{...x,chance:x.chance/2}:x)]);
      continue;
    }
    // A list of its own. Where a newer version of it exists, the two become one, so that nothing drops twice.
    const newer=[...lists].find(([,l])=>l.some(x=>old.some(o=>o.item_id===x.item_id)));
    if(!newer) lists.set(e,back);
    else if(newer[1].every(x=>old.some(o=>o.item_id===x.item_id))){ lists.delete(newer[0]); lists.set(e,old); }
    else lists.set(newer[0],[...newer[1],...back]);
  }
  return lists;
}
function addTable(id,minLevel){
  const t=db.tables.get(id);
  if(!t||!anyState(t)) return 0;
  if(tables[id]) return id;
  const lists=tableLists(id);
  if(!active(t)&&!lists.size) return 0;
  const groups=[];
  for(const [e,entries] of lists){
    const rows=entries.map(x=>{ used.add(x.item_id); const item=db.items.get(x.item_id);
      return [x.item_id,num(x.chance),stacks(item)?Math.max(1,x.item_charges):1,Math.max(1,x.multiplier)]; });
    if(drops[e.lootdrop_id]&&JSON.stringify(drops[e.lootdrop_id])!==JSON.stringify(rows)) throw Error(`drop list ${e.lootdrop_id} differs between tables`);
    drops[e.lootdrop_id]=rows;
    groups.push([e.lootdrop_id,e.multiplier,e.probability,e.droplimit,e.mindrop,e.multiplier_min]);
  }
  const [low,high]=[Math.min(t.mincash,t.maxcash),Math.max(t.mincash,t.maxcash)];
  tables[id]={coin:[low,high,t.avgcoin>=low&&t.avgcoin<=high?t.avgcoin:0],groups,...(minLevel?{minLevel}:{})};
  return id;
}
const npcs={},zoneIndex={};
for(const z of zones){
  zoneIndex[z.short]=[];
  for(const id of z.types){
    if(laterOnly.has(id)) continue;
    const n=db.npcs.get(id),extra=[];
    for(const g of db.globals){
      if(!g.enabled||!anyState(g)||!active(g)&&tableLists(g.loottable_id).size===0||g.zone!=null&&!String(g.zone).split('|').includes(String(z.id))) continue;
      if(g.race!=null&&!String(g.race).split('|').includes(String(n.race))||Math.max(n.level,n.maxlevel)<g.min_level) continue;
      const t=addTable(g.loottable_id,g.min_level); if(t) extra.push(t);
    }
    npcs[id]=[clean(n.name),n.level,Math.max(n.level,n.maxlevel),addTable(n.loottable_id),...extra];
    zoneIndex[z.short].push(id);
  }
}

// ---------------------------------------------------------------- merchants
const dropped=new Set(used),merchants={},faydark={},stock={},prices={};
for(const z of zones) for(const id of z.types){
  if(laterOnly.has(id)) continue;
  const n=db.npcs.get(id),list=(db.stock.get(n.merchant_id)??[]).filter(x=>active(x)&&db.items.has(x.item)&&!later(x.item)).sort((a,b)=>a.slot-b.slot);
  if(!n.merchant_id||!list.length) continue;
  stock[n.merchant_id]=list.map(x=>x.item);
  for(const {item} of list){ const i=db.items.get(item); used.add(item); prices[item]=Math.round(i.price*i.sellrate); }
  // The creatures of Greater Faydark have numbers from another database, so its merchants go by name.
  if(z.short==='gfaydark') faydark[clean(n.name)]=[n.merchant_id,n.greed]; else merchants[id]=[n.merchant_id,n.greed];
}

// The keys that Sirran trades in the Plane of Sky (docs/reference/plane-of-sky.md). The database calls two of the plane's
// keys Veeshan's Key; later map labels call the one to the quest room Efreeti's Key.
for(let id=20913;id<=20918;id++) used.add(id);
db.items.get(20919).Name="Efreeti's Key";
// What players paid the Key Master: 420 platinum on 2000-01-24 and about 200 on 2000-02-04, taken as prices at 75 charisma,
// which are 1.25 times the listed one. The database has 1 platinum.
Object.assign(prices,{20911:336000,20912:160000});

// ---------------------------------------------------------------- items
const CLASSES='WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT DRUID MONK BARD ROGUE SHAMAN NECROMANCER WIZARD MAGICIAN ENCHANTER'.split(' ');
const RACES='Human Barbarian Erudite,Wood Elf,High Elf,Dark Elf,Half Elf,Dwarf,Troll,Ogre,Halfling,Gnome'.replace('Human Barbarian Erudite','Human,Barbarian,Erudite').split(',');
const STATS={ac:'AC',hp:'HP',mana:'MANA',astr:'STR',asta:'STA',aagi:'AGI',adex:'DEX',awis:'WIS',aint:'INT',acha:'CHA',
  mr:'SV_MAGIC',fr:'SV_FIRE',cr:'SV_COLD',dr:'SV_DISEASE',pr:'SV_POISON'};
const slug=s=>s.toLowerCase().replace(/[`']/g,'').replace(/[^a-z0-9]+/g,'_').replace(/^_|_$/g,'');
// Effects. The source marks what kind each one is: a click anywhere (1), only while worn (4) or only for the item's own
// classes (5), a worn effect (2), or one that uses the item up (3). Old rows keep a worn effect in the proc column too.
const WORN=2,EXPENDABLE=3,POTION=21,BOOK=2,SUMMON_ITEM=32,HASTE=998;
const itemSpells=new Set;
function effectsOf(i){
  const o={},known=id=>id>0&&db.spells.has(id);
  const use=id=>{itemSpells.add(id);return id};
  if(i.itemclass===BOOK) return o;
  if(known(i.clickeffect)) o.click=[use(i.clickeffect),i.clicktype,Math.max(0,i.casttime),i.maxcharges>0?i.maxcharges:0,i.clicklevel2,+(i.clicktype===EXPENDABLE||i.itemtype===POTION)];
  if(i.worntype===WORN&&i.worneffect!==HASTE&&(known(i.worneffect)||known(i.proceffect))) o.worn=[use(known(i.worneffect)?i.worneffect:i.proceffect),i.wornlevel];
  else if(known(i.proceffect)) o.proc=[use(i.proceffect),i.proclevel];
  return o;
}
// What the clicked spells make.
for(const id of [...used]){
  const s=db.spells.get(effectsOf(db.items.get(id)).click?.[0]);
  for(let k=1;s&&k<=12;k++) if(s['effectid'+k]===SUMMON_ITEM&&db.items.has(s['effect_base_value'+k])) used.add(s['effect_base_value'+k]);
}
// Saves hold these ids. What only merchants sell comes last and never changes the id of something that drops.
const names=new Map; for(const id of dropped){const k=slug(db.items.get(id).Name);names.set(k,(names.get(k)??0)+1)}
const sold=[...used].filter(id=>!dropped.has(id)).sort((a,b)=>a-b),taken=new Set([...names.keys()]);
const soldKeys=new Map; for(const id of sold){const k=slug(db.items.get(id).Name);soldKeys.set(id,taken.has(k)?`${k}_${id}`:k);taken.add(k)}
const items=[...[...dropped].sort((a,b)=>a-b),...sold].map(id=>{
  const i=db.items.get(id),key=slug(i.Name),o={eq:id,id:soldKeys.get(id)??(names.get(key)>1?`${key}_${id}`:key),name:i.Name.replace(/`/g,"'").trim(),icon:i.icon,price:i.price,type:i.itemtype};
  const set=(k,v)=>{if(v) o[k]=v};
  set('slots',i.slots);
  const stats={}; for(const k in STATS) if(i[k]) stats[STATS[k]]=i[k];
  if(Object.keys(stats).length) o.stats=stats;
  if(i.damage>0&&i.delay>0) { o.damage=i.damage; o.delay=i.delay; }
  if(i.idfile&&/^IT\d+$/i.test(i.idfile)&&i.idfile!=='IT63') o.model=i.idfile.toLowerCase();
  set('material',i.material); if(i.color&0xffffff) o.color=(i.color&0xffffff).toString(16).padStart(6,'0');
  if(stacks(i)) o.stack=i.stacksize;
  if(i.itemclass===1) o.bag=i.bagslots;
  if(i.itemclass===2) o.book=1;
  const mask=i.classes&0x3fff;
  if(i.slots&&mask!==0x3fff) o.classes=CLASSES.filter((_,b)=>mask>>b&1).join(' ');
  const races=i.races&0xfff;
  if(i.slots&&races!==0xfff) o.races=RACES.filter((_,b)=>races>>b&1).join(', ');
  if(i.worneffect===HASTE) o.haste=i.wornlevel+1;
  Object.assign(o,effectsOf(i));
  const flags=[i.magic&&'Magic',i.lore.startsWith('*')&&'Lore',i.nodrop===0&&'No Drop',i.norent===0&&'No Rent'].filter(Boolean).join(', ');
  set('flags',flags);
  return o;
});

const lines=(o,f)=>'{\n'+Object.entries(o).map(([k,v])=>`${JSON.stringify(k)}:${JSON.stringify(f?f(v):v)}`).join(',\n')+'\n}';
const out=path.join(repo,'Scripts/Game/Content');
fs.writeFileSync(path.join(out,'Loot.items.json'),'[\n'+items.map(i=>JSON.stringify(i)).join(',\n')+'\n]\n');
const spells={},pets={};
for(const id of [...itemSpells].sort((a,b)=>a-b)){
  const s=db.spells.get(id); spells[id]=spellRow(s);
  if(!isPetSpell(s)) continue;
  const n=db.npcs.get(db.pets.find(p=>p.type===s.teleport_zone&&p.petpower<=0)?.npcID); if(!n) throw Error(`no pet ${s.teleport_zone}`);
  // race, level, hit points, lowest and highest hit, attack delay
  pets[s.teleport_zone]=[n.race,n.level,n.hp,n.mindmg,n.maxdmg,n.attack_delay];
}
fs.writeFileSync(path.join(out,'ItemSpells.json'),`{"source":${JSON.stringify(path.basename(source))},\n"spells":${lines(spells)},\n"pets":${lines(pets)}}\n`);
fs.writeFileSync(path.join(out,'Loot.tables.json'),`{"source":${JSON.stringify(path.basename(source))},\n"zones":${lines(zoneIndex)},\n"npcs":${lines(npcs)},\n"tables":${lines(tables)},\n"drops":${lines(drops)}}\n`);

fs.writeFileSync(path.join(out,'Merchants.json'),`{"source":${JSON.stringify(path.basename(source))},\n"npcs":${lines(merchants)},\n"faydark":${lines(faydark)},\n"stock":${lines(stock)},\n"prices":${JSON.stringify(prices)}}\n`);

// ---------------------------------------------------------------- readable reports
/** Chance in percent that one kill yields at least one of each item. */
function chances(table){
  const miss=new Map;
  for(const [drop,mult,prob,limit,min,multMin] of table.groups){
    const list=drops[drop],total=list.reduce((s,e)=>s+e[1],0);
    const none=list.reduce((p,e)=>e[1]>=100?p:p*(1-e[1]/100),1),sure=list.some(e=>e[1]>=100);
    const lim=limit||min?Math.max(limit||(list.length>100?10:0),min):0;
    for(const [item,chance,,times] of list){
      let once;
      if(!lim) once=Math.pow(1-chance/100,times);
      else { once=1; for(let k=0;k<lim;k++){const roll=k<min||sure?1:1-none; once*=1-roll*chance/total;} }
      // The guaranteed picks assume every earlier pick succeeded, which holds for the first min picks.
      let m=1; for(let k=0;k<mult;k++){const p=k<multMin?1:prob/100; m*=1-p*(1-once);}
      miss.set(item,(miss.get(item)??1)*m);
    }
  }
  return new Map([...miss].map(([i,m])=>[i,100*(1-m)]).sort((a,b)=>b[1]-a[1]));
}
const pct=x=>x>=99.95?'100%':x>=10?x.toFixed(0)+'%':x>=1?x.toFixed(1)+'%':x.toFixed(2)+'%';
const coin=c=>c>=1000?`${+(c/1000).toFixed(1)}p`:c>=100?`${+(c/100).toFixed(1)}g`:c>=10?`${+(c/10).toFixed(1)}s`:`${c}c`;
const docs=path.join(repo,'docs/research/loot'); fs.mkdirSync(docs,{recursive:true});
const itemName=new Map(items.map(i=>[i.eq,i.name]));
const summary=[];
for(const z of zones){
  const rows=new Map; let dry=0;
  for(const id of zoneIndex[z.short]){
    const [name,low,high,table]=npcs[id];
    if(!table||!tables[table].groups.length&&!tables[table].coin[1]) { dry++; continue; }
    const key=name+'|'+table,r=rows.get(key); if(r){r.low=Math.min(r.low,low);r.high=Math.max(r.high,high);r.ids.push(id)} else rows.set(key,{name,low,high,table,ids:[id]});
  }
  let md=`# ${z.name} loot\n\nGenerated by \`tools/import-loot.cjs\`. Chances are per kill, from a later emulator database, not from 1999. See [loot tables](../../reference/loot-tables.md).\n\n| Creature | Level | Coin | Drops |\n| --- | --- | --- | --- |\n`;
  for(const r of [...rows.values()].sort((a,b)=>a.name.localeCompare(b.name)||a.low-b.low)){
    const t=tables[r.table],list=[...chances(t)],by=new Map;
    let pages=0; const research=/^(Words of|Rune of|Part of Tasarin|Velishoul|Salil|Nilitim|A Faded|A Tattered)/;
    for(const [i,c] of list){if(c<5&&research.test(itemName.get(i))){pages++;continue} const p=pct(c);(by.get(p)??by.set(p,[]).get(p)).push(itemName.get(i))}
    md+=`| ${r.name} | ${r.low}${r.high>r.low?'-'+r.high:''} | ${t.coin[1]?`${coin(t.coin[0])} to ${coin(t.coin[1])}`:'none'} | ${[...by].map(([p,n])=>`**${p}** ${n.length>14?n.slice(0,12).join(', ')+` and ${n.length-12} more`:n.join(', ')}`).concat(pages?[`${pages} spell research pieces under 5% each`]:[]).join('; ')} |\n`;
  }
  fs.writeFileSync(path.join(docs,z.short+'.md'),md);
  summary.push(`| [${z.name}](${z.short}.md) | ${zoneIndex[z.short].length} | ${zoneIndex[z.short].length-dry} | ${dry} |`);
}
let cross='';
if(compare){
  const q=readDump(compare); let both=0,same=0,rate=0,rates=0; const gated=new Map;
  const flat=d=>id=>{const o=new Map;for(const e of d.tableEntries.get(d.npcs.get(id)?.loottable_id)??[]){if(!active(d.drops.get(e.lootdrop_id)))continue;for(const x of d.dropEntries.get(e.lootdrop_id)??[]) if(active(x)) o.set(x.item_id,x.chance)}return o};
  const a=flat(db),b=flat(q);
  for(const id in npcs){ if(!npcs[id][3]||!q.npcs.has(+id)) continue; const x=a(+id),y=b(+id); both++;
    if(x.size===y.size&&[...x.keys()].every(i=>y.has(i))) same++;
    for(const [i,c] of x) if(y.has(i)){rates++; if(Math.abs(y.get(i)-c)<=.1*Math.max(c,y.get(i))) rate++;}
      else if((q.tableEntries.get(q.npcs.get(+id).loottable_id)??[]).some(e=>(q.dropEntries.get(e.lootdrop_id)??[]).some(e=>e.item_id===i))) (gated.get(i)??gated.set(i,[]).get(i)).push(npcs[id][0]); }
  cross=`\n## Compared with Project Quarm\n\nQuarm descends from the same data, so this shows edits, not independent proof. Of ${both} creatures with a table in both, ${same} have the same item list. Of ${rates} shared drops, ${rate} have a stored chance within 10%. Quarm holds these back until later than classic:\n\n${[...gated].map(([i,n])=>`- ${itemName.get(i)??i}: ${[...new Set(n)].slice(0,6).join(', ')}`).join('\n')}\n`;
}
fs.writeFileSync(path.join(docs,'README.md'),`# Loot by zone\n\nGenerated by \`tools/import-loot.cjs\` from \`${path.basename(source)}\`. [How the tables work and where they come from](../../reference/loot-tables.md).\n\n| Zone | Creature types | With loot or coin | With neither |\n| --- | --- | --- | --- |\n${summary.join('\n')}\n\n## Left out\n\nThese drops carry a required level, which no classic item had. The database does not mark them as later: ${[...rejected].sort().join(', ')}.\n${cross}`);
console.log('removed drops that are back:',[...removed].map(id=>db.items.get(id).Name).sort().join(', '));
console.log({npcs:Object.keys(npcs).length,laterOnly:laterOnly.size,tables:Object.keys(tables).length,drops:Object.keys(drops).length,items:items.length,merchants:Object.keys(merchants).length+Object.keys(faydark).length,stockLists:Object.keys(stock).length,soldOnly:sold.length,maxIcon:Math.max(...items.map(i=>i.icon)),minIcon:Math.min(...items.map(i=>i.icon))});
