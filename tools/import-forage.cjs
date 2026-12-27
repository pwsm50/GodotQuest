const fs = require("node:fs");
function load(table) {
    const zones = {};
    for(const line of fs.readFileSync("docs/research/items/evidence/t-"+table+".tsv","utf8").trimEnd().split(/\r?\n/).slice(1)) {
        const [item,zone,id,,skill,weight,min,max,required,disabled] = line.split("\t");
        (zones[zone]??=[]).push({Id:+id,Item:+item,Skill:+skill,Weight:+weight,Min:+min,Max:+max,
            Required:required==="∅"?"":required,Disabled:disabled==="∅"?"":disabled});
    }
    console.log(table,Object.keys(zones).length,Object.values(zones).flat().length);
    return zones;
}
fs.writeFileSync("Scripts/Game/Content/Forage.json",JSON.stringify({Plants:load("forage"),Fish:load("fishing")})+"\n");
