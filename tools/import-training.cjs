// node tools/import-training.cjs path/to/alkabor.sql
// Writes Scripts/Game/Content/Training.json: how hard each skill is to improve, who trains which class, which spell a scroll
// holds when their names differ, and the scrolls that new characters start with.
const fs=require('node:fs'), path=require('node:path');
const dump=process.argv[2];
const db=require('./takp-dump.cjs')(dump,['skill_difficulty','starting_items','npc_types','items','spells_new']);
const classes=['','WARRIOR','CLERIC','PALADIN','RANGER','SHADOWKNIGHT','DRUID','MONK','BARD','ROGUE','SHAMAN','NECROMANCER','WIZARD','MAGICIAN','ENCHANTER','BEASTLORD'];
const aliases={'1H Slashing':'1H Slash','2H Slashing':'2H Slash','Pick Pockets':'Pick Pocket','Tracking':'Track','Jewelry Making':'Jewelcraft'};
// EverQuest numbers a class's guild masters 19 above the class.
const masterOf=n=>classes[n-19];

const difficulty={};
for(const r of db.skill_difficulty) {
  const name=aliases[r.name] ?? r.name.replace(/ Instruments$/,'');
  if(classes[r.class]) (difficulty[name]??=Array(15).fill(0))[r.class-1]=r.difficulty;
}
difficulty['1H Piercing']=difficulty.Piercing;

const masters={}, faydark={};
const plainName=n=>n.replace(/^#/,'').replace(/_/g,' ').trim();
const byName={};
for(const n of db.npc_types) if(n.class>=20 && n.class<=34) { masters[n.id]=masterOf(n.class); byName[plainName(n.name)]=masterOf(n.class); }
// Greater Faydark's creatures carry other numbers, so its guild masters go by name.
const spawns=JSON.parse(fs.readFileSync('Scripts/Game/Content/Gfaydark.population.json','utf8'));
for(const p of Array.isArray(spawns)?spawns:Object.values(spawns))
  for(const n of [p,...(p.choices??[])]) if(byName[n.name]) faydark[n.name]=byName[n.name];

const plain=n=>n.replace(/[^\p{L}\p{N}]/gu,'').toLowerCase();
const spells=new Map(db.spells_new.map(s=>[s.id,s.name]));
const scrolls={}, starting={};
for(const i of db.items) {
  const m=/^(?:Spell|Song): (.*)/.exec(i.Name);
  if(!m) continue;
  const spell=spells.get(i.scrolleffect);
  if(spell && plain(spell)!==plain(m[1].replace(/\*$/,''))) scrolls[i.id]=i.scrolleffect;
}
const isScroll=new Set(db.items.filter(i=>/^(Spell|Song): /.test(i.Name)).map(i=>i.id));
for(const s of db.starting_items) if(isScroll.has(s.itemid) && classes[s.class]) (starting[classes[s.class]]??=[]).push(s.itemid);

if(Object.keys(masters).length<500 || Object.keys(faydark).length<8 || Object.keys(starting).length<8 || difficulty.Offense?.some(d=>!d)) throw Error('Unexpected dump');
fs.writeFileSync('Scripts/Game/Content/Training.json',JSON.stringify({source:path.basename(dump),difficulty,masters,faydark,scrolls,starting})+'\n');
console.log(Object.keys(difficulty).length,'skills,',Object.keys(masters).length,'guild masters,',Object.keys(scrolls).length,'scrolls by number,',faydark,starting);
