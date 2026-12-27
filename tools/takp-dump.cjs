// Reads chosen tables of an EQMacEmu (TAKP) or Quarm database dump: {table:[{column:value}]}.
const fs=require('fs');
module.exports=function readTables(file,tables){
  const want=new Set(tables);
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
  return db;
};
