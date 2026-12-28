// Builds the doors, levers, lifts and clickable objects of every zone up to Planes of Power from an EQMacEmu (TAKP) database dump.
// node tools/import-doors.cjs <alkabor_*.sql>
// Writes Scripts/Game/Content/Doors/<zone>.json and docs/research/doors/zones.md. See docs/reference/doors.md.
const fs=require('fs'),path=require('path');
const repo=path.join(__dirname,'..'),out=path.join(repo,'Scripts/Game/Content/Doors'),docs=path.join(repo,'docs/research/doors');
const [,,source]=process.argv;
if(!source) throw Error('usage: node tools/import-doors.cjs <takp.sql>');

// The state of the world: March 2000, before the first expansion. A zone of a later expansion is shown as it opened.
// What a later expansion adds to an older zone says so in "from", and the game shows it once that expansion is unlocked.
const LAST=4, FLAGS=new Set(['OldPlane_Hate_Sky','OldPlane_Fear','May1999','GoingPostal']);
const split=s=>(s||'').split(',').filter(Boolean);
const active=(x,expansion)=>!(x.min_expansion>-1&&expansion<x.min_expansion)&&!(x.max_expansion>-1&&expansion>x.max_expansion)
  &&split(x.content_flags).every(f=>FLAGS.has(f))&&!split(x.content_flags_disabled).some(f=>FLAGS.has(f));

function readDump(file,want){
  const t=fs.readFileSync(file,'latin1'),cols={},db={};
  for(const m of t.matchAll(/^CREATE TABLE `(\w+)` \(([\s\S]*?)^\)/gm))
    if(want.includes(m[1])) { cols[m[1]]=[...m[2].matchAll(/^\s*`(\w+)`/gm)].map(x=>x[1]); db[m[1]]=[]; }
  const re=/^INSERT INTO `(\w+)` VALUES/gm; let m;
  while(m=re.exec(t)){
    if(!cols[m[1]]) continue;
    let j=re.lastIndex;
    for(;;){
      while(' \r\n\t,'.includes(t[j])) j++;
      if(t[j]!=='(') break;
      j++; const row={}; let c=0;
      for(;;){
        while(' \r\n\t'.includes(t[j])) j++;
        let v;
        if(t[j]==="'"){
          j++; v='';
          while(t[j]!=="'"||t[j+1]==="'"){ if(t[j]==='\\'||t[j]==="'"){v+=t[j+1];j+=2} else v+=t[j++]; }
          j++;
        } else { const k=j; while(t[j]!==','&&t[j]!==')') j++; const x=t.slice(k,j).trim(); v=x==='NULL'?null:isNaN(x)?x:+x; }
        row[cols[m[1]][c++]]=v;
        while(' \r\n\t'.includes(t[j])) j++;
        if(t[j++]===')') break;
      }
      db[m[1]].push(row);
    }
    re.lastIndex=j;
  }
  return db;
}
const db=readDump(source,['doors','zone','items']);
const zones=new Map(db.zone.map(z=>[z.short_name,z])),items=new Map(db.items.map(i=>[i.id,i.Name]));

// ---------------------------------------------------------------- open types
const LIFT=59,TELEPORTS=new Set([57,58]);
const triggered=new Set(db.doors.filter(d=>d.triggerdoor).map(d=>d.zone+' '+d.triggerdoor));
const kindOf=d=>{
  const t=d.opentype;
  if(TELEPORTS.has(t)&&d.dest_zone&&d.dest_zone!=='NONE') return 'teleporter';
  if(t===54&&d.dest_zone&&d.dest_zone!=='NONE') return 'teleporter';
  if(t===LIFT) return d.door_param>1&&(d.islift||d.can_open)?'lift':d.triggerdoor?'lever':'scenery';
  if(d.islift&&d.triggerdoor) return 'lever';
  if(t===40||t===45) return 'lever';
  // The levers of the Plane of Time turn like doors, and its great machine hangs far overhead.
  if(d.triggerdoor&&/LEVER/i.test(d.name)) return 'lever';
  if(/^POITMMCHN/i.test(d.name)) return 'scenery';
  if(t>=115) return 'trap';
  if(t>=100) return 'spinner';
  if(t===50||t===53||t===54) return 'hidden';
  if(t===55||t===56||t===57||t===58||!d.can_open&&!triggered.has(d.zone+' '+d.doorid)) return 'scenery';
  return 'door';
};

// The mirrors and the claw of the Tower of Frozen Shadow carry whoever has the key of a floor to that floor. The database only knows
// the keys: the server does the rest in quests/frozenshadow/player.lua of github.com/EQMacEmu/quests.
const FLOORS=[[[2,166],660,100,40],[[4,167],670,750,75],[[16,165],170,755,175],[[27,169],-150,160,217],[[34,168],-320,725,12],[[154],10,65,310],[[1],20,250,355]];
const SCRIPTED={frozenshadow:new Map(FLOORS.flatMap(([ids,x,y,z])=>ids.map(id=>[id,{zone:'frozenshadow',x,y,z,heading:0}])))};
// Misspelled in the database.
const RENAMED={TCHEST301:'TCHESTS301'};
// The gate, the tower and the book of the arena that replaced the old one years later. The models of the first two are in its
// arena2.eqg and no older file, and the book hangs beyond the edge of the old one.
const LATER={arena:/^(OB[JP]_|POKTELE)/};

const round=v=>+(+v).toFixed(2),all=new Map;
const seen=new Set;
for(const d of db.doors){
  // The book of the Nexus and the way from Jaggedpine to Blackburrow are in the database twice.
  const same=[d.zone,d.name,d.pos_x,d.pos_y,d.pos_z,d.dest_zone].join();
  if(TELEPORTS.has(d.opentype)&&seen.has(same)) continue;
  seen.add(same);
  const z=zones.get(d.zone);
  if(!z||z.expansion>LAST) continue;
  const o={id:d.doorid,model:d.name.toUpperCase().replace(/_ACTORDEF$/,''),kind:kindOf(d),x:round(d.pos_x),y:round(d.pos_y),z:round(d.pos_z),heading:round(d.heading),type:d.opentype};
  if(d.incline) o.incline=d.incline;
  if(d.size!==100) o.size=d.size;
  if(o.kind==='lift'||d.opentype===LIFT&&d.door_param===1) o.travel=d.door_param;
  if(d.invert_state) o.inverted=true;
  if(d.close_time!==5) o.stay=d.close_time;
  if(!d.can_open) o.fixed=true;
  if(d.triggerdoor) o.trigger=d.triggerdoor;
  // 1 may open a door that opens no other way, which is 255.
  if(d.triggertype) o.triggerType=d.triggertype;
  if(d.lockpick>0) o.lock=d.lockpick;
  const keys=[d.keyitem,d.altkeyitem].filter(k=>items.has(k));
  // Negative means that it cannot be picked. Without a key as well, only a script opens it.
  if(keys.length||d.lockpick<0||d.keyitem) o.keys=keys;
  if(o.kind==='teleporter') o.to={zone:d.dest_zone.toLowerCase(),x:round(d.dest_x),y:round(d.dest_y),z:round(d.dest_z),heading:round(d.dest_heading)};
  const scripted=SCRIPTED[d.zone]?.get(d.doorid);
  if(scripted) { o.kind='teleporter'; o.to=scripted; }
  o.model=RENAMED[o.model]??o.model;
  const from=[0,1,2,3,4].find(e=>e>=z.expansion&&active(d,e));
  if(from===undefined||LATER[d.zone]?.test(o.model)) o.outOfEra=true;
  else if(from>z.expansion) o.from=from;
  (all.get(d.zone)??all.set(d.zone,[]).get(d.zone)).push(o);
}

fs.rmSync(out,{recursive:true,force:true});
fs.mkdirSync(out,{recursive:true});
fs.mkdirSync(docs,{recursive:true});
const names=[...all.keys()].sort();
for(const zone of names){
  const rows=all.get(zone).sort((a,b)=>a.id-b.id);
  fs.writeFileSync(path.join(out,zone+'.json'),'[\n'+rows.map(r=>JSON.stringify(r)).join(',\n')+'\n]\n');
}

// ---------------------------------------------------------------- the list to read
const ERAS=['Classic','Kunark','Velious','Luclin','Planes of Power'],KINDS=['door','lever','lift','teleporter','trap','spinner','scenery','hidden'];
const title=z=>zones.get(z).long_name,at=r=>`${r.x}, ${r.y}, ${r.z}`;
let md=`# Doors by zone

Generated by \`tools/import-doors.cjs\` from \`${path.basename(source)}\`. [How it works, and what the columns mean](README.md). Positions are x, y, z in EverQuest's own server coordinates.\n`;
const totals=Object.fromEntries(KINDS.map(k=>[k,0]));
for(let era=0;era<=LAST;era++){
  md+=`\n## ${ERAS[era]}\n\n| Zone | Doors | Levers | Lifts | Teleporters | Traps | Spinning | Scenery | Invisible | Locked | From a later expansion | Never there |\n| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |\n`;
  for(const zone of names.filter(z=>zones.get(z).expansion===era)){
    const rows=all.get(zone),n=k=>rows.filter(r=>r.kind===k).length;
    KINDS.forEach(k=>totals[k]+=n(k));
    md+=`| ${title(zone)} (${zone}) | ${KINDS.map(n).join(' | ')} | ${rows.filter(r=>r.lock||r.keys).length} | ${rows.filter(r=>r.from).length} | ${rows.filter(r=>r.outOfEra).length} |\n`;
  }
}
const pick=(head,filter,line)=>{
  md+=`\n${head}\n`;
  for(const zone of names) for(const r of all.get(zone)) if(filter(r)) md+=line(zone,r)+'\n';
};
pick('## Lifts\n\n| Zone | Id | Model | Rests at | Travels | Starts | Works by |\n| --- | --- | --- | --- | --- | --- | --- |',r=>r.kind==='lift',(z,r)=>{
  const by=all.get(z).filter(o=>o.trigger===r.id).map(o=>`${o.model} ${o.id} at ${at(o)}`);
  const own=r.fixed?[]:['a click on it'+(r.keys?` with ${r.keys.map(k=>items.get(k)).join(' or ')}`:'')];
  return `| ${title(z)} | ${r.id} | ${r.model} | ${at(r)} | ${r.travel} up | ${r.inverted?'up':'down'} | ${[...own,...by].join('; ')||'nothing in the data'} |`;
});
pick('## Levers and switches\n\n| Zone | Id | Model | Position | Works |\n| --- | --- | --- | --- | --- |',r=>r.kind==='lever'&&r.trigger,(z,r)=>{
  const t=all.get(z).find(o=>o.id===r.trigger);
  return `| ${title(z)} | ${r.id} | ${r.model} | ${at(r)} | ${t?`${t.model} ${t.id}`:'an object that is not in the data'} |`;
});
pick('## Locked\n\n| Zone | Id | Model | Position | Key | Pick Lock skill |\n| --- | --- | --- | --- | --- | --- |',r=>r.kind!=='teleporter'&&(r.lock||r.keys),(z,r)=>
  `| ${title(z)} | ${r.id} | ${r.model} | ${at(r)} | ${(r.keys||[]).map(k=>`${items.get(k)??'unknown'} (${k})`).join(' or ')||'no known key'} | ${!r.lock?'cannot be picked':r.lock} |`);
fs.writeFileSync(path.join(docs,'zones.md'),md);
console.log(names.length+' zones',[...all.values()].flat().length+' rows',totals);
