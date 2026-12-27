// Looks of the hand-written items that no creature drops and no merchant sells: model, material and color.
// node tools/import-looks.cjs <alkabor_*.sql> <names.txt>
// names.txt has "name<tab>slot" lines, from the self-test with CAMP_CHECK_LOOKS=items (lines starting with LOOKITEM).
// Prints the names that the database does not have. See docs/reference/equipment-looks.md.
const fs=require('fs'),path=require('path');
const [,,source,list]=process.argv;
if(!list) throw Error('usage: node tools/import-looks.cjs <takp.sql> <names.txt>');
const out=path.join(__dirname,'../Scripts/Game/Content/ItemLooks.json');
const t=fs.readFileSync(source,'latin1');
const create=t.match(/^CREATE TABLE `items` \(([\s\S]*?)^\)/m)[1],cols=[...create.matchAll(/^\s*`(\w+)`/gm)].map(x=>x[1]);
const key=s=>s.toLowerCase().replace(/`/g,"'").replace(/[^a-z0-9]/g,''),byName=new Map;
const re=/^INSERT INTO `items` VALUES/gm; let m;
while(m=re.exec(t)) for(let j=re.lastIndex;;){
  while(' \r\n\t,'.includes(t[j])) j++;
  if(t[j]!=='(') break;
  j++; const row={}; let c=0;
  for(;;){
    let v='';
    if(t[j]==="'"){ j++; while(t[j]!=="'"||t[j+1]==="'"){ if(t[j]==='\\'||t[j]==="'") j++; v+=t[j++]; } j++; }
    else { while(t[j]!==','&&t[j]!==')') v+=t[j++]; if(!isNaN(v)) v=+v; }
    row[cols[c++]]=v;
    if(t[j++]===')') break;
  }
  if(row.slots) byName.set(key(row.Name),[...(byName.get(key(row.Name))??[]),row]);
}
// The game's slot numbers to EverQuest's slot bits, as in DroppedItems.cs.
const slotNames=fs.readFileSync(path.join(__dirname,'../Scripts/Game/Items/ItemDefs.cs'),'utf8').match(/enum EquipSlot\s*\{([\s\S]*?)\}/)[1].replace(/\/\/.*/g,'').split(',').map(s=>s.trim().replace(/[\s\S]*\n\s*/,'').split(/\s*=/)[0]).filter(Boolean);
const BITS={Chest:17,Legs:18,Head:2,Arms:7,Hands:12,Feet:19,Wrist1:9,Wrist2:9,Waist:20,Neck:5,Face:3,Ear1:1,Ear2:1,Finger1:15,Finger2:15,Shoulders:6,Back:8,MainHand:13,OffHand:14,Range:11,Ammo:21};
// Sets whose hand-written name differs.
const SETS={Silk:'Raw Silk',Studded:'Studded',Scale:''};
// Armor worn in the other places does not show in EverQuest.
const VISIBLE=new Set(['Chest','Legs','Head','Arms','Hands','Feet','Wrist1','MainHand','OffHand','Range','Ammo']);
const all=[...byName.values()].flat().sort((a,b)=>a.id-b.id);
const looks={},missing=[],alike=[];
for(const line of fs.readFileSync(list,'utf8').split(/\r?\n/).filter(Boolean)){
  const [name,slot]=line.split('\t'),kind=slotNames[+slot],bit=BITS[kind],fits=i=>i.slots>>bit&1;
  if(!VISIBLE.has(kind)&&!byName.has(key(name))) continue;
  let row=(byName.get(key(name))??[]).filter(fits).sort((a,b)=>a.id-b.id)[0],like;
  // Some hand-written names differ from EverQuest's, so take the same set's piece for that slot, or another piece of it.
  const set=(SETS[name.split(' ')[0]]??name.slice(0,Math.max(0,name.lastIndexOf(' ')))).toLowerCase();
  const inSet=i=>i.Name.toLowerCase().startsWith(set+' ');
  if(!row&&bit!==13&&set.length>3) like=row=all.find(i=>inSet(i)&&fits(i))??all.find(i=>inSet(i)&&i.material&&i.slots&0xE1284);
  if(!row){missing.push(`${name} (${kind})`);continue}
  if(like) alike.push(`${name}: ${row.Name}`);
  const o={eq:row.id}; if(/^IT\d+$/i.test(row.idfile)&&row.idfile!=='IT63') o.model=row.idfile.toLowerCase();
  if(row.material) o.material=row.material; if(row.color&0xffffff) o.color=(row.color&0xffffff).toString(16).padStart(6,'0');
  looks[name]=o;
}
console.log(`${alike.length} by set:\n`+alike.join('\n'));
fs.writeFileSync(out,'{\n'+Object.keys(looks).sort().map(k=>JSON.stringify(k)+':'+JSON.stringify(looks[k])).join(',\n')+'\n}\n');
console.log(`${Object.keys(looks).length} looks, ${missing.length} not found:\n`+missing.join('\n'));
