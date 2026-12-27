// The form in which the game reads an item (DroppedItems.Row), from a row of the EQMacEmu items table.
// Used by tools/import-loot.cjs, which reads a database dump, and tools/import-items.cjs, which reads docs/research/items.
const CLASSES='WARRIOR CLERIC PALADIN RANGER SHADOWKNIGHT DRUID MONK BARD ROGUE SHAMAN NECROMANCER WIZARD MAGICIAN ENCHANTER BEASTLORD'.split(' ');
const RACES='Human,Barbarian,Erudite,Wood Elf,High Elf,Dark Elf,Half Elf,Dwarf,Troll,Ogre,Halfling,Gnome,Iksar,Vah Shir'.split(',');
const STATS={ac:'AC',hp:'HP',mana:'MANA',astr:'STR',asta:'STA',aagi:'AGI',adex:'DEX',awis:'WIS',aint:'INT',acha:'CHA',
  mr:'SV_MAGIC',fr:'SV_FIRE',cr:'SV_COLD',dr:'SV_DISEASE',pr:'SV_POISON'};
// The classes and races of March 2000. An item for all of them is for everybody, and what only later ones may use names them.
const CLASSIC_CLASSES=0x3fff, CLASSIC_RACES=0xfff;
const WORN=2,EXPENDABLE=3,POTION=21,BOOK=2,HASTE=998;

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

function restricted(mask,classic,names){
  if((mask&classic)===classic) return null;
  const all=mask&(1<<names.length)-1;
  const now=names.filter((_,b)=>(all&classic)>>b&1);
  return now.length||!all?now:names.filter((_,b)=>all>>b&1);
}

/** @param known whether a spell id exists */
function itemRow(i,id,known){
  const o={eq:i.id,id,name:i.Name.replace(/`/g,"'").trim(),icon:i.icon,price:i.price,type:i.itemtype};
  const set=(k,v)=>{if(v) o[k]=v};
  set('slots',i.slots);
  const stats={}; for(const k in STATS) if(i[k]) stats[STATS[k]]=i[k];
  if(Object.keys(stats).length) o.stats=stats;
  if(i.damage>0&&i.delay>0) { o.damage=i.damage; o.delay=i.delay; }
  if(i.idfile&&/^IT\d+$/i.test(i.idfile)&&i.idfile!=='IT63') o.model=i.idfile.toLowerCase();
  set('material',i.material); if(i.color&0xffffff) o.color=(i.color&0xffffff).toString(16).padStart(6,'0');
  if(stacks(i)) o.stack=i.stacksize;
  if(i.itemclass===1) o.bag=i.bagslots;
  if(i.itemclass===BOOK) o.book=1;
  if(i.slots){
    const classes=restricted(i.classes,CLASSIC_CLASSES,CLASSES),races=restricted(i.races,CLASSIC_RACES,RACES);
    if(classes) o.classes=classes.join(' ');
    if(races) o.races=races.join(', ');
  }
  if(i.worneffect===HASTE) o.haste=i.wornlevel+1;
  Object.assign(o,effectsOf(i,known));
  const flags=[i.magic&&'Magic',(i.lore||'').startsWith('*')&&'Lore',i.nodrop===0&&'No Drop',i.norent===0&&'No Rent'].filter(Boolean).join(', ');
  set('flags',flags);
  return o;
}

module.exports={slug,stacks,effectsOf,itemRow};
