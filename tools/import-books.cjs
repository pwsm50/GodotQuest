// Writes Books.json: the texts of the books, notes and letters among the game's items.
// node tools/import-books.cjs <alkabor_*.sql>
// Run it after import-loot.cjs and import-items.cjs, which say which text belongs to which item. See docs/reference/books.md.
const fs=require('fs'),path=require('path');
const readTables=require('./takp-dump.cjs');
const [,,source]=process.argv;
if(!source) throw Error('usage: node tools/import-books.cjs <takp.sql>');
const content=path.join(__dirname,'../Scripts/Game/Content'),json=name=>JSON.parse(fs.readFileSync(path.join(content,name),'utf8'));
const texts=new Map(readTables(source,['books']).books.map(b=>[String(b.name).toLowerCase(),String(b.txtfile)]));
const books={},missing=[];
for(const item of [...json('Loot.items.json'),...json('Items.json').items]){
  if(!item.text) continue;
  const text=texts.get(item.text);
  if(text===undefined) { missing.push(item.name); continue; }
  // A backtick ends a line.
  books[item.text]=text.split('`').map(l=>l.trimEnd()).join('\n').trim()
    // One text has the bytes of an ellipsis that was saved wrongly.
    .replace(/[^\n -~]+/g,'...');
}
const sorted=Object.fromEntries(Object.entries(books).sort(([a],[b])=>a<b?-1:1));
fs.writeFileSync(path.join(content,'Books.json'),'{\n'+Object.entries(sorted).map(([k,v])=>`${JSON.stringify(k)}:${JSON.stringify(v)}`).join(',\n')+'\n}\n');
console.log({texts:Object.keys(books).length,itemsWithoutText:missing.length});
