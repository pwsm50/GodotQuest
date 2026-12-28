// Writes CreatureWords.json: what creatures say, shout or do when they come, fight, win and die.
// node tools/import-words.cjs <takp.sql>
// The words come from the TAKP database, unchanged. See docs/reference/quests.md.
const fs=require('fs'),path=require('path');
const readTables=require('./takp-dump.cjs');
const [,,dump]=process.argv;
if(!dump) throw new Error('node tools/import-words.cjs <takp.sql>');
const db=readTables(dump,['npc_emotes','npc_types']);
const words={},of={};
for(const e of db.npc_emotes) if(String(e.text).trim()) (words[e.emoteid]??=[]).push([e.event_,e.type,String(e.text).trim()]);
for(const n of db.npc_types) if(words[n.emoteid]) (of[n.emoteid]??=[]).push(n.id);
const lines=Object.keys(of).map(id=>JSON.stringify([of[id],words[id]]));
fs.writeFileSync(path.join(__dirname,'../Scripts/Game/Content/CreatureWords.json'),'[\n'+lines.join(',\n')+'\n]\n');
console.log(`${lines.length} sets of words for ${Object.values(of).flat().length} creatures`);
