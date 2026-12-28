// node tools/import-skill-caps.cjs path/to/alkabor.sql
const fs = require("node:fs");
const sql = fs.readFileSync(process.argv[2], "utf8");
const classes = ["","WARRIOR","CLERIC","PALADIN","RANGER","SHADOWKNIGHT","DRUID","MONK",
    "BARD","ROGUE","SHAMAN","NECROMANCER","WIZARD","MAGICIAN","ENCHANTER","BEASTLORD"];
// The highest level of Planes of Power.
const lastLevel = 65;
const names = new Map();
const caps = {};
for(const line of sql.split("\n")) {
    if(line.startsWith("INSERT INTO `skill_difficulty`"))
        for(const [,id,name] of line.matchAll(/\((\d+),\d+,'([^']+)',\d+\)/g)) names.set(id,name);
}
const aliases = {"1H Slashing":"1H Slash","2H Slashing":"2H Slash","Pick Pockets":"Pick Pocket",
    "Tracking":"Track","Jewelry Making":"Jewelcraft"};
let count=0;
for(const line of sql.split("\n")) {
    if(!line.startsWith("INSERT INTO `skill_caps`")) continue;
    for(const [,id,cls,level,cap] of line.matchAll(/\(\d+,(\d+),(\d+),(\d+),(\d+),\d+\)/g)) {
        if (!classes[cls] || +level>lastLevel) continue;
        const name=names.get(id);
        if (!name) throw Error("Unmapped skill "+id);
        const skill=aliases[name] ?? name.replace(/ Instruments$/,"");
        const row=(caps[classes[cls]]??={})[skill]??=Array(lastLevel+1).fill(0);
        row[level]=Number(cap);
        count++;
    }
}
for(const row of Object.values(caps)) if(row.Piercing) row["1H Piercing"]=row.Piercing;
if(Object.keys(caps).length!==15 || caps.BARD["Feign Death"]?.[50] || caps.WIZARD.Evocation[50]!==235)
    throw Error("Unexpected skill_caps dump");
const skills=fs.readFileSync("Scripts/Game/Combat/Skills.cs","utf8");
for(const [,name] of skills.matchAll(/public const string \w+ = "([^"]+)";/g))
    if (!Object.values(caps).some(row=>row[name])) throw Error("Missing skill "+name);
fs.writeFileSync("Scripts/Game/Content/SkillCaps.json",JSON.stringify(caps)+"\n");
console.log(count,"class/skill/level entries");
