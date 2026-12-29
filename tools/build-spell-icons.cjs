// Writes SpellIcons.json: the icon of each EverQuest spell by the spell's number, for spells that no class of players learns
// (those of creatures and items). {"spells":{"<icon>":[spell,...]}}
// node tools/build-spell-icons.cjs
// Reads new_icon from docs/research/items/tables/t-spells.tsv (TAKP). Its numbers fit the Spells sheets, as those of the class spells do.
const fs=require('fs'),path=require('path');
const root=path.join(__dirname,'..');
const lines=fs.readFileSync(path.join(root,'docs/research/items/tables/t-spells.tsv'),'utf8').split(/\r?\n/).filter(Boolean).map(l=>l.split('\t'));
const head=lines.shift(),ID=head.indexOf('id'),ICON=head.indexOf('new_icon');
if(ID<0||ICON<0) throw new Error('The table has no id or new_icon');
// These have no icon in the table and take that of the closest spell: Regeneration and Vengeance I.
const BORROWED={873:118,963:118,2306:118,1229:2,1230:2,1252:118};
const icons={};
for(const row of lines){
  const id=+row[ID],icon=BORROWED[id]??+row[ICON];
  if(icon>0) (icons[icon]??=[]).push(id);
}
for(const ids of Object.values(icons)) ids.sort((a,b)=>a-b);
const text='{\n  "source": "TAKP spells_new.new_icon, see tools/build-spell-icons.cjs",\n  "spells": {\n'+
  Object.entries(icons).map(([icon,ids])=>`    "${icon}": [${ids.join(',')}]`).join(',\n')+'\n  }\n}\n';
fs.writeFileSync(path.join(root,'Scripts/Game/Content/SpellIcons.json'),text);
console.log(Object.keys(icons).length+' icons for '+Object.values(icons).flat().length+' spells');
