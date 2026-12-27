// Writes Scripts/Game/Content/ZoneSkies.json: each zone's sky, fog and weather chances from an EQMacEmu (TAKP) database dump.
// node tools/build-skies.cjs <dump.sql>
const fs=require('fs'),path=require('path');
const content=path.join(__dirname,'../Scripts/Game/Content');
const known=JSON.parse(fs.readFileSync(path.join(content,'ZoneLines.json'),'utf8')).zones;
const rows=require('./takp-dump.cjs')(process.argv[2],['zone']).zone;
const four=(z,name)=>[1,2,3,4].map(i=>z[name+i]);
const lines=rows.filter(z=>known[z.short_name]).sort((a,b)=>a.short_name<b.short_name?-1:1).map(z=>{
  // kind: 0 dungeon, 1 outdoors, 2 outdoor city, 3 dungeon city, 4 indoor city, 5 outdoor dungeon
  const row={kind:z.time_type,sky:z.sky,fog:[z.fog_red,z.fog_green,z.fog_blue],far:z.fog_maxclip||z.maxclip};
  if(z.skylock) row.hour=z.skylock%24;
  if(four(z,'rain_chance').some(Boolean)) { row.rain=four(z,'rain_chance'); row.rainHours=four(z,'rain_duration'); }
  if(four(z,'snow_chance').some(Boolean)) { row.snow=four(z,'snow_chance'); row.snowHours=four(z,'snow_duration'); }
  return JSON.stringify(z.short_name)+':'+JSON.stringify(row);
});
fs.writeFileSync(path.join(content,'ZoneSkies.json'),'{\n'+lines.join(',\n')+'\n}\n');
console.log(lines.length+' zones');
