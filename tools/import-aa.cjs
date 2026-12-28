// Writes AlternateAbilities.json: every alternate advancement ability of Luclin and Planes of Power, with what each rank
// gives, and the spells and creatures behind those that are used.
// node tools/import-aa.cjs <takp.sql>
// Costs, levels, classes, needs, effects and waits come from the TAKP database. The descriptions are written for this game.
// See docs/reference/alternate-advancement.md.
const fs=require('fs'),path=require('path');
const readTables=require('./takp-dump.cjs');
const {spellRow}=require('./eq-spells.cjs');
const [,,dump]=process.argv;
if(!dump) throw new Error('node tools/import-aa.cjs <takp.sql>');
const db=readTables(dump,['altadv_vars','aa_effects','aa_actions','spells_new','pets','npc_types','items']);
const NONE=4294967295,SUMMON_SWARM=152,ADD_PROC=85;
// Twins of the same ability for other clients, and one that came years later.
const LEFT_OUT=new Set([89,988,1003]);

const info={
  'Innate Strength':'2 more strength for each rank.','Innate Stamina':'2 more stamina for each rank.','Innate Agility':'2 more agility for each rank.',
  'Innate Dexterity':'2 more dexterity for each rank.','Innate Intelligence':'2 more intelligence for each rank.','Innate Wisdom':'2 more wisdom for each rank.',
  'Innate Charisma':'2 more charisma for each rank.','Innate Fire Protection':'2 more resistance to fire for each rank.','Innate Cold Protection':'2 more resistance to cold for each rank.',
  'Innate Magic Protection':'2 more resistance to magic for each rank.','Innate Poison Protection':'2 more resistance to poison for each rank.','Innate Disease Protection':'2 more resistance to disease for each rank.',
  'Innate Run Speed':'You run 8, 14 and 21% faster. A faster spell or horse counts instead.','Innate Regeneration':'1 more health every six seconds for each rank.',
  'Innate Metabolism':'Food and drink last 10, 25 and 50% longer.','Innate Lung Capacity':'You hold your breath 10, 25 and 50% longer.','First Aid':'Bind Wound works up to 10% more of your health for each rank.',
  'Healing Adept':'Your healing spells heal 2, 5 and 10% more.','Healing Gift':'A 3, 6 and 10% chance that a healing spell heals twice as much.',
  'Spell Casting Mastery':'Spells cost 2, 5 and 10% less mana, and fizzle less.','Spell Casting Reinforcement':'Your helpful spells last 5, 15 and 30% longer.',
  'Mental Clarity':'1 more mana every six seconds for each rank.','Spell Casting Fury':'A 2, 4 and 7% chance that a damage spell hits harder: by a third, two thirds, and twice as hard.',
  'Channeling Focus':'5, 10 and 15% better chance to go on casting when you are hit.','Spell Casting Subtlety':'Creatures hate you 5, 10 and 20% less for your spells.',
  'Spell Casting Expertise':'Spells up to level 20, 35 and 52 never fizzle.','Spell Casting Deftness':'Helpful spells that take four seconds or longer are cast 5, 15 and 25% faster.',
  'Natural Durability':'2, 5 and 10% more health.','Natural Healing':'1 more health every six seconds for each rank.','Combat Fury':'You land critical blows more often.',
  'Fear Resistance':'5, 15 and 25% better chance to resist fear.','Finishing Blow':'Kills a fleeing creature below 10% health at once, now and then. Up to level 50, 52 and 54.',
  'Combat Stability':'2, 5 and 10% less damage from blows.','Combat Agility':'You avoid 2, 5 and 10% more blows.',
  'Mass Group Buff':'The next group spell that strengthens reaches everybody around you, and costs twice the mana.','Divine Resurrection':'Calls the dead back to their corpse and takes away all the debt of that death.',
  'Innate Invis to Undead':'The undead do not see you.','Celestial Regeneration':'Heals the target greatly over 24 seconds.','Bestow Divine Aura':'Nothing can harm the target for 18 seconds.',
  'Turn Undead':'Frightens the undead around the target and burns them. Every rank burns harder.','Purify Soul':'Cures the target of nearly every poison, disease and curse.',
  'Quick Evacuation':'Spells that lead a group to safety are cast 10, 25 and 50% faster.','Exodus':'Takes your group to safety at once.','Quick Damage':'Damage spells that take four seconds or longer are cast 2, 5 and 10% faster.',
  'Enhanced Root':'Your damage breaks your roots half as often.','Dire Charm':'Charms a creature up to level 46 until it dies or you let it go. Druids charm animals, necromancers the undead.',
  'Cannibalization':'Turns 1,924 health into 1,066 mana.','Quick Buff':'Helpful spells that take three seconds or longer are cast 10, 25 and 50% faster.','Alchemy Mastery':'10, 25 and 50% fewer failures in alchemy.',
  'Rabid Bear':'You become a raging bear with claws that strike far harder and faster.','Mana Burn':'Burns all your mana to do up to twice as much damage, 9,492 at most.',
  'Improved Familiar':'The blessing of a strong familiar: resistance, mana, and sight of the invisible.','Nexus Gate':'Takes you to the Nexus almost at once.','Permanent Illusion':'Your illusions last when you change zones.',
  'Jewelcraft Mastery':'10, 25 and 50% fewer failures in jewelcraft.','Gather Mana':'Restores nearly all your mana.','Mend Companion':'Heals your pet greatly.',
  'Quick Summoning':'Spells that call pets, items or people are cast 10, 25 and 50% faster.','Frenzied Burnout':'Your pet goes berserk for a minute.',
  'Elemental Form: Fire':'You take the form of a fire elemental, which burns those who strike you.','Elemental Form: Water':'You take the form of a water elemental, which restores mana.',
  'Elemental Form: Earth':'You take the form of an earth elemental, with more health and stamina.','Elemental Form: Air':'You take the form of an air elemental, which floats and resists magic.',
  'Improved Reclaim Energy':'Sending your pet back returns more of its mana.','Turn Summoned':'Frightens the summoned creatures around the target and burns them.','Elemental Pact':'Calling a pet needs its reagents, but does not use them up.',
  'Lifeburn':'Burns all your health to do as much damage, and leaves you nearly dead.','Dead Mesmerization':'Puts the undead around the target to sleep and may make them forget.','Fearstorm':'Frightens every creature around the target.',
  'Flesh to Bone':'Turns the meat or body part on your cursor into bone chips.','Call to Corpse':'Calls a corpse to you without a coffin.','Divine Stun':'Stuns a creature up to level 68 for a moment.',
  'Improved Lay on Hands':'Lay on Hands heals completely.','Slay Undead':'Now and then a blow destroys one of the undead.','Act of Valor':'You give all your health to the target, and die.',
  'Holy Steed':'Calls your holy horse.','Fearless':'Nothing frightens you.','2 Hand Bash':'You can bash with a two-handed weapon.','Innate Camouflage':'Creatures do not see you.',
  'Ambidexterity':'Your off hand strikes more often.','Archery Mastery':'Your arrows do 30, 60 and 100% more damage.','Endless Quiver':'You never run out of arrows.','Unholy Steed':'Calls your unholy horse.',
  'Improved Harm Touch':'A second Harm Touch that cannot be resisted.','Leech Touch':'A Harm Touch that gives you the health it takes.','Soul Abrasion':'The spells of your self-made weapon blessings do up to three times the damage.',
  'Instrument Mastery':'Your instruments strengthen songs more.','Jam Fest':'You sing as if you were 1, 3 and 5 levels higher, up to your limit.','Critical Mend':'A 5, 10 and 25% chance that Mend heals twice as much.',
  'Purify Body':'Cures you of nearly every poison, disease and curse.','Rapid Feign':'You can feign death again sooner.','Return Kick':'A riposte may come with a flying kick.',
  'Escape':'Every creature forgets you, and you are hidden.','Poison Mastery':'10, 25 and 50% fewer failures in making poison, and you always apply it well.','Double Riposte':'15, 35 and 50% chance to riposte twice.',
  'Purge Poison':'Cures you of all poison.','Flurry':'Up to two more blows with your main hand, now and then.','Rampage':'Strikes every creature around you once.','Area Taunt':'Every creature around you turns on you.',
  'Warcry':'Nothing frightens your group for 10, 20 and 30 seconds.','Bandage Wound':'Bind Wound heals 10, 25 and 50% more.','Spell Casting Reinforcement Mastery':'Your helpful spells last another 20% longer.',
  'Spell Casting Fury Mastery':'Another 2, 4 and 6% chance that a damage spell hits twice as hard.','Extended Notes':'Your songs reach 10, 15 and 25% farther.','Dragon Punch':'Your Dragon Punch, or Tail Rake, knocks the target back.',
  'Strong Root':'Roots a creature that is hard to root, for 48 seconds.','Singing Mastery':'Your voice strengthens songs more.','Body and Mind Rejuvenation':'1 more health and mana every six seconds.',
  'Physical Enhancement':'2% more health, 2% less damage from blows, and 2% more blows avoided.','Adv. Trap Negotiation':'You can look for traps and disarm them sooner.','Acrobatics':'You take 5, 10 and 20% less damage from falls.',
  'Scribble Notes':'You write songs in your book at once. Here everybody does, so it changes nothing.','Chaotic Stab':'Backstab does its least damage even from the front.','Pet Discipline':'You can order your pet to hold.',
  'Hobble of Spirits':'Your warder slows the feet of those it strikes.','Frenzy of Spirit':'You strike in a frenzy for 48 seconds.','Paragon of Spirit':'Restores health and mana of your group for 36 seconds.',
  'Advanced Innate Strength':'2 more strength for each rank.','Advanced Innate Stamina':'2 more stamina for each rank.','Advanced Innate Agility':'2 more agility for each rank.','Advanced Innate Dexterity':'2 more dexterity for each rank.',
  'Advanced Innate Intelligence':'2 more intelligence for each rank.','Advanced Innate Wisdom':'2 more wisdom for each rank.','Advanced Innate Charisma':'2 more charisma for each rank.',
  'Warding of Solusek':'2 more resistance to fire for each rank.',"Blessing of E'ci":'2 more resistance to cold for each rank.',"Marr's Protection":'2 more resistance to magic for each rank.',
  'Shroud of The Faceless':'2 more resistance to poison for each rank.',"Bertoxxulous' Gift":'2 more resistance to disease for each rank.','New Tanaan Crafting Mastery':'You can master one more tradeskill for each rank.',
  'Planar Power':'Raises the limit of 255 for all attributes by 5 for each rank.','Planar Durability':'1.5% more health for each rank, one rank for each level from 61.','Innate Enlightenment':'Raises the limit of intelligence and wisdom by 10 for each rank.',
  'Advanced Healing Adept':'Your healing spells heal another 3% more for each rank.','Advanced Healing Gift':'Another 2, 4 and 6% chance that a healing spell heals twice as much.','Coup de Grace':'Finishing Blow works more often and up to level 56, 58 and 60.',
  'Fury of the Ages':'You land critical blows even more often.','Mastery of the Past':'Spells up to level 54, 56 and 58 never fizzle.','Lightning Reflexes':'You avoid another 3% of blows for each rank.',
  'Innate Defense':'Another 3% less damage from blows for each rank.','Radiant Cure':'Cures your group of poison, disease and curses.','Hastened Divinity':'Bestow Divine Aura is ready 10% sooner for each rank.',
  'Hastened Purification of the Soul':'Purify Soul is ready 10% sooner for each rank.','Hastened Gathering':'Gather Mana is ready 10% sooner for each rank.','Hastened Rabidity':'Rabid Bear is ready 10% sooner for each rank.',
  'Hastened Exodus':'Exodus is ready 10% sooner for each rank.','Hastened Root':'Strong Root is ready 10% sooner for each rank.','Hastened Mending':'Mend Companion is ready 25% sooner for each rank.',
  'Hastened Banishment':'Turn Summoned is ready 10% sooner for each rank.','Hastened Instigation':'Area Taunt is ready 10% sooner for each rank.','Furious Rampage':'Rampage is ready 10% sooner for each rank.',
  'Hastened Purification of the Body':'Purify Body is ready 10% sooner for each rank.','Hasty Exit':'Escape is ready 10% sooner for each rank.','Hastened Purification':'Purge Poison is ready 10% sooner for each rank.',
  'Flash of Steel':'Another 10% chance to riposte twice for each rank.','Divine Arbitration':'Shares the wounds of your group equally. Better ranks lose less health on the way.','Wrath of the Wild':'The next blow against the target hurts the attacker for 350, 500 and 650.',
  'Virulent Paralysis':'Roots a creature with a poison, for 72, 96 and 120 seconds.','Harvest of Druzzil':'Restores mana without a spell slot.','Eldritch Rune':'A rune soaks up 500, 1,000 and 1,500 damage.',
  'Servant of Ro':'A servant of fire attacks your target for 45, 70 and 90 seconds.','Wake the Dead':'Raises the nearest corpse to fight for you for 60, 75 and 90 seconds.','Suspended Minion':'Sends your pet away for a while and calls it back. The second rank keeps its spells.',
  'Spirit Call':'3, 4 and 5 spirit wolves attack your target for a minute.','Celestial Renewal':'Celestial Regeneration heals more.','Allegiant Familiar':'Improved Familiar gives more.',
  'Hand of Piety':'Heals your group for 750, 1,000 and 1,250.',"Mithaniel's Binding":'Bind Wound heals another 10 and 20% more.','Mending of the Tranquil':'Another 10, 20 and 30% chance that Mend heals twice as much.',
  'Raging Flurry':'Flurry comes 2, 4 and 7% more often.','Guardian of the Forest':'You fight as a wolf for 48 seconds.','Spirit of the Wood':'Heals and shields your group for 30 seconds.',
  'Bestial Frenzy':'A 3% chance to strike twice for each rank.','Harmonious Attack':'A 3% chance to strike twice for each rank.',"Knight's Advantage":'3, 6 and 9% more double attacks.','Ferocity':'3, 6 and 9% more double attacks.',
  'Viscid Roots':'Your damage breaks your roots even less often.',"Sionachie's Crescendo":'Your songs reach another 5, 10 and 15% farther.','Ayonaes Tutelage':'Raises the limit of what instruments and voice do for a song.',
  'Feigned Minion':'Your pet can feign death, with 25, 50 and 75% success.','Unfailing Divinity':'Your Death Pact spells may heal a little when they fail.','Animation Empathy':'You can give more orders to an animation.',
  'Rush to Judgment':'Divine Stun is ready 7 seconds sooner for each rank.','Living Shield':'You can shield another for 12 seconds longer for each rank.','Consumption of the Soul':'Leech Touch takes 200 more for each rank.',
  'Boastful Bellow':'A shout that hurts and stuns while you sing.','Fervent Blessing':'Lay on Hands is ready 12 minutes sooner for each rank.','Touch of the Wicked':'Harm Touch is ready 12 minutes sooner for each rank.',
  'Punishing Blade':'2, 4 and 8% chance of another blow with a two-handed weapon.','Speed of the Knight':'2, 4 and 8% chance of another blow with a two-handed weapon.','Shroud of Stealth':'No creature sees through your hiding.',
  'Nimble Evasion':'You can hide while you run, 20% better for each rank.','Technique of Master Wu':'A 20% chance for each rank that a special strike comes twice.','Host of the Elements':'5, 7 and 9 small elementals attack your target for 30 seconds.',
  'Call of Xuzl':'2, 3 and 4 flying swords attack your target for 45 seconds.','Hastened Stealth':'You can hide again 1 second sooner for each rank.','Ingenuity':'A 3, 6 and 9% chance that the spell of an item hits twice as hard.',
  'Fleet of Foot':'Your running songs are 5 and 15% faster.','Fading Memories':'Every creature forgets you, for 900 mana.','Tactical Mastery':'15, 30 and 45% of the blows that a creature would block, parry or dodge land anyway.',
  'Theft of Life':'A 3, 6 and 10% chance that a spell that takes health gives twice as much.','Fury of Magic':'Another 2, 4 and 6% chance that a damage spell hits twice as hard.','Fury of Magic Mastery':'Another 1, 2 and 3% chance that a damage spell hits twice as hard.',
  'Project Illusion':'Your next illusion lands on the group member you have targeted.','Headshot':'An arrow may kill a humanoid up to level 46 at once.','Entrap':'Slows the feet of a creature.',
  'Unholy Touch':'Improved Harm Touch does 450 more damage for each rank.','Total Domination':'Charmed creatures break free less often.','Stalwart Endurance':'A 25, 50 and 75% chance to shrug off a stun, from the front too.','Hastened Turning':'Turn Undead is ready 10% sooner for each rank.',
};

const effects=new Map;
for(const e of db.aa_effects) { if(!effects.has(e.aaid)) effects.set(e.aaid,[]); effects.get(e.aaid).push(e); }
const wanted=new Set([2759,2760,2761,2767]),abilities=[];
for(const a of db.altadv_vars.sort((x,y)=>x.type-y.type||x.eqmacid-y.eqmacid)){
  if(a.name==='NOT USED'||a.special_category===2||LEFT_OUT.has(a.skill_id)) continue;
  if(!info[a.name]) throw new Error('No description of '+a.name);
  const row={id:a.skill_id,name:a.name,info:info[a.name],tab:a.type,cost:a.cost,costMore:a.cost_inc,ranks:a.max_level,level:a.class_type,levelMore:a.level_inc,classes:a.classes,era:a.aa_expansion===4?4:3};
  if(a.prereq_skill&&a.prereq_skill!==NONE) row.needs=[a.prereq_skill,a.prereq_minpoints];
  const each=[];
  for(let rank=0;rank<a.max_level;rank++){
    // Two copies of an effect are for two versions of the client.
    const seen=new Set,list=(effects.get(a.skill_id+rank)??[]).sort((x,y)=>x.slot-y.slot).filter(e=>{ const k=[e.slot,e.effectid,e.base1,e.base2].join(); return !seen.has(k)&&seen.add(k); });
    each.push(list.map(e=>[e.effectid,e.base1,e.base2]));
  }
  if(each.some(e=>e.length)) row.effects=each;
  const acts=db.aa_actions.filter(x=>x.aaid===a.skill_id).sort((x,y)=>x.rank-y.rank);
  if(acts.length){
    const spells=acts.map(x=>x.spell_id>0?x.spell_id:0);
    for(const s of spells) if(s) wanted.add(s);
    row.use={wait:acts[0].reuse_time,target:acts[0].target,spells,act:acts[0].nonspell_action};
    if(acts[0].nonspell_mana) row.use.mana=acts[0].nonspell_mana;
    if(acts[0].redux_aa) row.use.sooner=[acts[0].redux_aa,acts[0].redux_rate];
  }
  abilities.push(row);
}
// Some needs name a rank instead of the ability.
for(const a of abilities) if(a.needs){
  const need=abilities.find(b=>b.id===a.needs[0])??abilities.find(b=>a.needs[0]>b.id&&a.needs[0]<b.id+b.ranks);
  if(!need) throw new Error(a.name+' needs an ability that is left out');
  a.needs[0]=need.id;
}

const source=new Map(db.spells_new.map(s=>[s.id,s])),spells={},swarms={};
const types=new Map(db.npc_types.map(n=>[n.id,n]));
for(const id of wanted){
  const s=source.get(id),row=spells[id]=spellRow(s);
  row.icon=s.new_icon??0;
  for(let k=1;k<=12;k++) if(s['effectid'+k]===ADD_PROC) wanted.add(s['effect_base_value'+k]);
  if(row.recourse) wanted.add(row.recourse);
  if(s.effectid1!==SUMMON_SWARM) continue;
  row.swarm=s.teleport_zone;
  const pet=db.pets.find(p=>p.type===s.teleport_zone),n=pet&&types.get(pet.npcID);
  // Wake the Dead takes the body of the corpse, and its creature is only a pattern.
  if(!n) throw new Error('No creature for '+s.teleport_zone);
  swarms[s.teleport_zone]=[n.race,n.level,n.hp,n.mindmg,n.maxdmg,n.attack_delay];
}
// What Flesh to Bone takes: EQ::ItemInstance::IsFlesh of the server goes by the icon.
const FLESH=new Set([797,814,815,816,817,924,925,1003,1139,1199,1238,1202]);
const flesh=db.items.filter(i=>i.norent&&!i.itemclass&&FLESH.has(i.icon)).map(i=>i.id);
const file=path.join(__dirname,'../Scripts/Game/Content/AlternateAbilities.json');
const lines=o=>Object.entries(o).map(([k,v])=>JSON.stringify(k)+':'+JSON.stringify(v)).join(',\n');
fs.writeFileSync(file,`{"source":${JSON.stringify(path.basename(dump).replace(/:/g,'_'))},\n"abilities":[\n${abilities.map(a=>JSON.stringify(a)).join(',\n')}],\n"spells":{\n${lines(spells)}},\n"swarms":{\n${lines(swarms)}},\n"flesh":${JSON.stringify(flesh)}}\n`);
console.log(abilities.length,'abilities,',Object.keys(spells).length,'spells,',Object.keys(swarms).length,'swarms');
