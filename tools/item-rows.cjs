// The form in which the game reads an item (DroppedItems.Row), from a row of the EQMacEmu items table.
// Used by tools/import-loot.cjs, which reads a database dump, and tools/import-items.cjs, which reads docs/research/items.
const CLASSES='WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT DRUID MONK BARD ROGUE SHAMAN NECROMANCER WIZARD MAGICIAN ENCHANTER BEASTLORD'.split(' ');
const RACES='Human,Barbarian,Erudite,Wood Elf,High Elf,Dark Elf,Half Elf,Dwarf,Troll,Ogre,Halfling,Gnome,Iksar,Vah Shir'.split(',');
const STATS={ac:'AC',hp:'HP',mana:'MANA',astr:'STR',asta:'STA',aagi:'AGI',adex:'DEX',awis:'WIS',aint:'INT',acha:'CHA',
  mr:'SV_MAGIC',fr:'SV_FIRE',cr:'SV_COLD',dr:'SV_DISEASE',pr:'SV_POISON'};
// Bows, arrows, and the two kinds of throwing weapons.
const BOW=5,THROWN=[7,19],ARROW=27,FLIES=[BOW,ARROW,...THROWN];
const WORN=2,EXPENDABLE=3,POTION=21,FOOD=14,DRINK=15,BOOK=2,HASTE=998;

const slug=s=>s.toLowerCase().replace(/[`']/g,'').replace(/[^a-z0-9]+/g,'_').replace(/^_|_$/g,'');
// Other values than 1 mark items that EverQuest never stacks. Their count is a number of charges.
const stacks=i=>i.stackable===1&&i.stacksize>1;

/** Effects. The source marks what kind each one is: a click anywhere (1), only while worn (4) or only for the item's own
 *  classes (5), a worn effect (2), or one that uses the item up (3). Old rows keep a worn effect in the proc column too. */
function effectsOf(i,known){
  const o={};
  if(i.itemclass===BOOK) return o;
  if(known(i.clickeffect)) o.click=[i.clickeffect,i.clicktype,Math.max(0,i.casttime),i.maxcharges>0?i.maxcharges:0,i.clicklevel2,+(i.clicktype===EXPENDABLE||i.itemtype===POTION)];
  if(i.worntype===WORN&&i.worneffect!==HASTE&&(known(i.worneffect)||known(i.proceffect))) o.worn=[known(i.worneffect)?i.worneffect:i.proceffect,i.wornlevel];
  else if(known(i.proceffect)) o.proc=[i.proceffect,i.proclevel];
  return o;
}

/** The names that a mask stands for, or null when it has all of them. */
function restricted(mask,names){
  const all=(1<<names.length)-1;
  return (mask&all)===all ? null : names.filter((_,b)=>mask>>b&1);
}

/** @param known whether a spell id exists */
function itemRow(i,id,known){
  const o={eq:i.id,id,name:i.Name.replace(/`/g,"'").trim(),icon:i.icon,price:i.price,type:i.itemtype};
  const set=(k,v)=>{if(v) o[k]=v};
  set('slots',i.slots);
  const stats={}; for(const k in STATS) if(i[k]) stats[STATS[k]]=i[k];
  if(Object.keys(stats).length) o.stats=stats;
  if(i.damage>0&&i.delay>0) { o.damage=i.damage; o.delay=i.delay; }
  // An arrow has no delay of its own. Its damage and reach add to the bow's.
  if(i.itemtype===ARROW) set('damage',i.damage);
  if(FLIES.includes(i.itemtype)) set('range',i.range);
  if(i.idfile&&/^IT\d+$/i.test(i.idfile)&&i.idfile!=='IT63') o.model=i.idfile.toLowerCase();
  set('material',i.material); if(i.color&0xffffff) o.color=(i.color&0xffffff).toString(16).padStart(6,'0');
  if(stacks(i)) o.stack=i.stacksize;
  if(i.itemclass===1) o.bag=i.bagslots;
  // From 0 for tiny to 4 for giant: how large it is, and the largest thing that a bag takes.
  set('size',i.size); if(i.itemclass===1) set('fits',i.bagsize);
  if(i.itemclass===BOOK){
    o.book=1;
    // The name of its text in Books.json. A zero stands for none.
    const text=String(i.filename??'').toLowerCase();
    if(text&&text!=='0') o.text=text;
  }
  // What Identify tells, unless it only repeats the name. The mark in front is the Lore flag.
  const plain=s=>s.toLowerCase().replace(/[^a-z0-9]/g,''),story=String(i.lore??'').replace(/^[*#&~\s]+/,'').trim();
  if(plain(story)&&plain(story)!==plain(i.Name)) o.story=story;
  // The gods whose followers may use it, one bit each. Zero is for everybody.
  set('deity',i.deity);
  if(i.slots){
    const classes=restricted(i.classes,CLASSES),races=restricted(i.races,RACES);
    if(classes) o.classes=classes.join(' ');
    if(races) o.races=races.join(', ');
  }
  if(i.worneffect===HASTE) o.haste=i.wornlevel+1;
  Object.assign(o,effectsOf(i,known));
  const flags=[i.magic&&'Magic',(i.lore||'').startsWith('*')&&'Lore',i.nodrop===0&&'No Drop',i.norent===0&&'No Rent'].filter(Boolean).join(', ');
  set('flags',flags);
  // Tenths of a pound, the percent a bag takes off its contents, and how long a meal lasts (in units of 144 seconds).
  set('weight',i.weight); if(i.itemclass===1) set('lighter',i.bagwr);
  if((i.itemtype===FOOD||i.itemtype===DRINK)&&i.casttime>0) o.meal=i.casttime;
  return o;
}

// These two have no textures in the local files. Kunark's scale armor is worn by the chain classes.
const OLDER_LOOK={5:0,7:2};
// Held things without a model in the local files take the most common model of their type.
const NO_MODEL=new Set(['it11011','it230','it10754','it10766','it10686','it10757','it10695']);

/** Item type to its most common model, from all rows of the items table. */
function usualModels(all){
  const count=new Map,usual=new Map;
  for(const i of all) if(/^IT\d+$/.test(i.idfile||'')&&!['IT63','IT64'].includes(i.idfile)&&!NO_MODEL.has(i.idfile.toLowerCase())){
    const c=count.get(i.itemtype)??count.set(i.itemtype,new Map).get(i.itemtype); c.set(i.idfile,(c.get(i.idfile)??0)+1); }
  for(const [type,c] of count) usual.set(type,[...c].sort((a,b)=>b[1]-a[1])[0][0].toLowerCase());
  return usual;
}

/** Gives a row a look that the local files have. */
function drawable(row,usual){
  if(row.material in OLDER_LOOK) { row.material=OLDER_LOOK[row.material]; if(!row.material) delete row.material; }
  if(NO_MODEL.has(row.model)) row.model=usual.get(row.type);
  return row;
}

module.exports={slug,stacks,effectsOf,itemRow,usualModels,drawable};
