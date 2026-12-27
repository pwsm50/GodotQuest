// Run at the repository root with node tools/import-recipes.cjs
const fs = require("node:fs");
const rows = name => fs.readFileSync("docs/research/items/evidence/t-"+name+".tsv","utf8")
    .trimEnd().split(/\r?\n/).slice(1).map(line=>line.split("\t"));
const recipes = new Map();
for (const row of rows("recipes")) {
    const [item,id,name,trade,min,trivial,sure,quest,enabled,replace,win,loss,input,station,gates] = row;
    const [from,to,required,excluded] = gates.split("/");
    const r = recipes.get(id) ?? {Id:+id,Name:name,Trade:+trade,Minimum:+min,Trivial:+trivial,
        NoFail:+sure>0,Quest:+quest>0,Enabled:+enabled>0,Replace:+replace>0,
        From:+from,To:+to,Required:required,Excluded:excluded,Containers:[],Inputs:{},Success:{},Failure:{}};
    if (+station && !r.Containers.includes(+item)) r.Containers.push(+item);
    for(const [group,count] of [[r.Inputs,input],[r.Success,win],[r.Failure,loss]])
        if (+count) group[item]=(group[item]??0)+Number(count);
    recipes.set(id,r);
}
const stations=rows("object").map(a=>({Zone:a[1],Id:+a[2],Type:+a[10],X:+a[4],Y:+a[5],Z:+a[6],
    From:+a[15],To:+a[16],Required:a[17]==="∅"?"":a[17],Excluded:a[18]==="∅"?"":a[18]}));
const [columns,...items]=fs.readFileSync("docs/research/items/tables/t-items.tsv","utf8").trimEnd().split(/\r?\n/);
const field=columns.split("\t");
const Bags={};
for(const line of items) {
    const row=line.split("\t");
    if(+row[field.indexOf("bagslots")]>0) Bags[row[0]]=+row[field.indexOf("bagtype")];
}
const data={Bags,Recipes:[...recipes.values()].sort((a,b)=>a.Id-b.Id),Objects:stations};
fs.writeFileSync("Scripts/Game/Content/Recipes.json",JSON.stringify(data)+"\n");
console.log(recipes.size,"recipes,",stations.length,"objects");
