const fs=require('fs');const [,,src,out]=process.argv;fs.mkdirSync(out,{recursive:true});
const want=new Set('zone spawn2 spawngroup spawnentry npc_types grid grid_entries spawn_conditions spawn_condition_values spawn_events zone_points'.split(' '));
const t=fs.readFileSync(src,'latin1');const schema={},rows={};
for(const m of t.matchAll(/^CREATE TABLE `(\w+)` \(([\s\S]*?)^\)/gm))if(want.has(m[1]))schema[m[1]]=[...m[2].matchAll(/^\s*`(\w+)`/gm)].map(x=>x[1]);
const re=/^INSERT INTO `(\w+)` VALUES/gm;let m;
while(m=re.exec(t)){const T=m[1];if(!want.has(T))continue;let j=re.lastIndex;const R=rows[T]??=[];
 for(;;){while(' \r\n\t,'.includes(t[j]))j++;if(t[j]!=='(')break;j++;const v=[];
  for(;;){while(' \r\n\t'.includes(t[j]))j++;
   if(t[j]==="'"){j++;let s='';while(t[j]!=="'"||t[j+1]==="'"){if(t[j]==='\\'){s+=t[j+1];j+=2}else if(t[j]==="'"){s+="'";j+=2}else s+=t[j++]}j++;v.push(Buffer.from(s,'latin1').toString('utf8'))}
   else{const k=j;while(t[j]!==','&&t[j]!==')')j++;const x=t.slice(k,j).trim();v.push(x==='NULL'?null:isNaN(x)?x:+x)}
   while(' \r\n\t'.includes(t[j]))j++;if(t[j++]===')')break}
  R.push(v)}re.lastIndex=j}
for(const T in schema){fs.writeFileSync(`${out}/${T}.json`,JSON.stringify({cols:schema[T],rows:rows[T]||[]}));console.log(T,(rows[T]||[]).length,schema[T].join(' ').slice(0,T=='npc_types'?0:900))}
