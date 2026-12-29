// Draws the window frames of the interface themes into Textures/themes, as pictures that stretch by their middle strips.
// Usage: node tools/theme-frames/build.js [theme ...]     needs playwright, and python3 with Pillow for the .webp files
const { chromium } = require('playwright'), fs = require('fs'), path = require('path'), { execFileSync } = require('child_process');
const here = __dirname, out = path.join(here, '../../Textures/themes');
const P = 320; // Every texture and every pattern along an edge repeats after this many pixels.
// m: the edge that never stretches. o: room around the frame for what sticks out. css: [big windows, small ones].
const tooth = (dir, w, h, c, step) => `conic-gradient(from ${dir === 'up' ? -17 : 163}deg at 50% ${dir === 'up' ? 100 : 0}%,${c} 34deg,#0000 0) 0 0/${step}px ${h}px`;
const themes = {
  stone: { m: 16, o: 12, css: s => `background:url(t-stone.jpg);border:2px solid;border-color:#c9c5bb #38373a #2b2a2d #aeaaa1;box-shadow:inset 0 0 0 ${s ? 3 : 5}px #0002,inset 2px 2px 0 ${s ? 3 : 5}px #26262899,inset -2px -2px 0 ${s ? 3 : 5}px #d5d1c844,0 2px 9px #000a` },
  journal: { m: 40, o: 12, css: s => `background:url(t-paper.jpg);clip-path:${torn(s ? 4 : 6)}`, wrap: 'filter:drop-shadow(0 3px 4px #000a)', in: `<i style="box-shadow:inset 0 0 30px #6b3f1788,inset 0 0 7px #4a280f77"></i>` },
  kelethin: { m: 22, o: 12, css: s => `background:#16260ef0;border:${s ? 6 : 9}px solid;border-image:url(t-wood.jpg) 34 round;box-shadow:inset 0 0 0 2px #1a0f05,0 0 0 2px #1a0f05,0 2px 9px #0009` },
  neriak: { m: 40, o: 22, css: s => `background:#0b0613f2;border:1.5px solid #7a45c9;box-shadow:0 0 18px #8a3cff77,inset 0 0 30px #5a1fa844` },
  kaladim: { m: 24, o: 12, wrap: 'filter:drop-shadow(0 2px 4px #000a)', css: s => { const c = s ? 9 : 14; return `background:url(t-iron.jpg);border:${s ? 3 : 4}px solid #55565a;box-shadow:inset 1.5px 1.5px 0 #8b8c90,inset -1.5px -1.5px 0 #1c1c1e;clip-path:polygon(${c}px 0,calc(100% - ${c}px) 0,100% ${c}px,100% calc(100% - ${c}px),calc(100% - ${c}px) 100%,${c}px 100%,0 calc(100% - ${c}px),0 ${c}px)` } },
  felwithe: { m: 34, o: 14, css: s => `background:url(t-marble.jpg);border:2px solid #b98d38;border-radius:${s ? 16 : 26}px;box-shadow:inset 0 0 0 ${s ? 3 : 4}px #fff9,0 2px 10px #0008` },
  cabilis: { m: 34, o: 14, css: s => `background:url(t-scale.jpg) 0 0/160px;border:3px solid #7c6b42;border-radius:6px;box-shadow:0 0 0 2px #1a1509,inset 0 0 26px #000b,0 2px 10px #0009`, in: '<i style="background:#0005"></i>' },
  akanon: { m: 26, o: 12, css: s => `background:url(t-copper.jpg);border:${s ? 3 : 4}px solid;border-color:#f0bd74 #7a4518 #5f3411 #d1914a;border-radius:${s ? 9 : 12}px;box-shadow:inset 0 0 0 2px #2c1606,0 0 0 2px #2c1606,0 2px 9px #0009`, in: `<i style="background:#0005;inset:6px;border-radius:6px"></i>` },
  velious: { m: 34, o: 20, css: s => `background:linear-gradient(#0b3557c4,#0b3557c4),url(t-ice.jpg);border:1.5px solid #d3f1ff;border-radius:4px;box-shadow:inset 0 0 26px #a5e2ff66,0 2px 8px #0006;opacity:.94`,
    more: s => `<b style="left:14px;right:14px;top:${s ? -5 : -9}px;height:${s ? 9 : 14}px;background:radial-gradient(${s ? 15 : 24}px ${s ? 7 : 11}px at 50% 86%,#fff 94%,#0000) 0 0/${s ? 20 : 40}px 100%;filter:drop-shadow(0 2px 1px #7fb8d6)"></b>
      <b style="left:14px;right:14px;top:calc(100% - 1px);height:${s ? 11 : 17}px;background:conic-gradient(from -14deg at 50% 100%,#d9f4ffdd 28deg,#0000 0) 0 0/20px 100%,conic-gradient(from -14deg at 50% 62%,#eafaffdd 28deg,#0000 0) 9px 0/32px 100%"></b>` },
  fear: { m: 40, o: 12, css: s => `background:url(t-flesh.jpg);border:3px solid #4d0c0e;border-radius:4px;box-shadow:inset 0 0 34px #000c,0 2px 10px #000a`, in: '<i style="background:#1204062e"></i>',
    more: s => s ? '' : `<b style="left:40px;right:40px;top:1px;height:13px;background:${tooth('up', 15, 13, '#efe0c2', 16)};filter:drop-shadow(0 1px 0 #1a0304)"></b><b style="left:40px;right:40px;bottom:1px;height:13px;background:${tooth('down', 15, 13, '#efe0c2', 16)}"></b>` },
};
themes.kelethin.wrap = '';
// A torn line that begins and ends alike, so that the strips between the corners join.
function torn(deep) {
  let s = 7; const r = () => (s = (s * 16807) % 2147483647) / 2147483647, M = 40, step = 8, n = (2 * M + P) / step, p = [];
  const line = () => { const v = Array.from({ length: n + 1 }, () => +(r() * deep).toFixed(1)); v[n - M / step] = v[M / step]; return v; };
  const [t, ri, b, l] = [line(), line(), line(), line()], S = 2 * M + P;
  for (let i = 0; i <= n; i++) p.push([i * step, t[i]]);
  for (let i = 1; i <= n; i++) p.push([S - ri[i], i * step]);
  for (let i = n - 1; i >= 0; i--) p.push([i * step, S - b[i]]);
  for (let i = n - 1; i > 0; i--) p.push([l[i], i * step]);
  return `polygon(${p.map(([x, y]) => `${x}px ${y}px`).join(',')})`;
}
(async () => {
  const only = process.argv.slice(2), browser = await chromium.launch();
  for (const [id, t] of Object.entries(themes)) {
    if (only.length && !only.includes(id)) continue;
    for (const small of [false, true]) {
      const zoom = small ? 1.5 : 2.5, page = await browser.newPage({ deviceScaleFactor: zoom, viewport: { width: 600, height: 600 } });
      const size = 2 * t.m + P, full = size + 2 * t.o, file = path.join(here, `_${id}.html`);
      fs.writeFileSync(file, `<style>*{box-sizing:border-box;margin:0}body{background:none}#a{position:absolute;left:0;top:0;width:${full}px;height:${full}px}
        #w{position:absolute;inset:${t.o}px;${t.wrap || ''}}#f{position:absolute;inset:0;${t.css(small)}}i,b{position:absolute;display:block}i{inset:0;border-radius:inherit}</style>
        <div id=a><div id=w><div id=f>${t.in || ''}</div>${t.more ? t.more(small) : ''}</div></div>`);
      await page.goto('file://' + file);
      const png = path.join(here, `_${id}.png`), webp = path.join(out, `${id}-${small ? 'small' : 'big'}.webp`);
      await page.locator('#a').screenshot({ path: png, omitBackground: true });
      execFileSync('python3', ['-c', `from PIL import Image;Image.open(${JSON.stringify(png)}).convert('RGBA').save(${JSON.stringify(webp)},quality=84,alpha_quality=90,method=6)`]);
      fs.unlinkSync(file); fs.unlinkSync(png); await page.close();
      console.log(`${id} ${small ? 'small' : 'big'}: m ${t.m}, o ${t.o}, zoom ${zoom}, ${(fs.statSync(webp).size / 1024) | 0} KB`);
    }
  }
  await browser.close();
})();
