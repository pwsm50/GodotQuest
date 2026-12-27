// Measures every creature and race model in the local EQ asset folder and writes the size table the game loads.
//
//   node tools/measure-models.cjs [asset folder]
//
// EverQuest draws a model at its own geometry times size / 5, so the table keeps the geometry as it is.
// Each row is [height, lowest point, longest side] in model units, in the first frame of the idle clip.
// A row with a fourth value of 1 had no idle clip and was measured in its rest pose.
// See docs/reference/model-sizes.md for the rule and its sources.
const fs = require('node:fs'), path = require('node:path');
const ROOT = process.argv[2] ?? path.join(process.env.APPDATA, 'CampCheck', 'eq-assets');
const OUT = path.join(__dirname, '../Scripts/Game/Content/ModelSizes.json');
const manifest = JSON.parse(fs.readFileSync(path.join(ROOT, 'manifest.json'), 'utf8'));
const IDLE = ['p01', 'o01', 'p08', 'o02', 'p02', 'p06', 'l09'];
const PARTS = { SCALAR: 1, VEC2: 2, VEC3: 3, VEC4: 4, MAT4: 16 };
const READ = { 5120: [1, 'readInt8'], 5121: [1, 'readUInt8'], 5122: [2, 'readInt16LE'], 5123: [2, 'readUInt16LE'], 5125: [4, 'readUInt32LE'], 5126: [4, 'readFloatLE'] };

function multiply(a, b) {
    const r = new Float64Array(16);
    for (let c = 0; c < 4; c++) for (let i = 0; i < 4; i++) for (let k = 0; k < 4; k++) r[c * 4 + i] += a[k * 4 + i] * b[c * 4 + k];
    return r;
}
function compose([x, y, z] = [0, 0, 0], [a, b, c, w] = [0, 0, 0, 1], [sx, sy, sz] = [1, 1, 1]) {
    return [
        (1 - 2 * (b * b + c * c)) * sx, 2 * (a * b + c * w) * sx, 2 * (a * c - b * w) * sx, 0,
        2 * (a * b - c * w) * sy, (1 - 2 * (a * a + c * c)) * sy, 2 * (b * c + a * w) * sy, 0,
        2 * (a * c + b * w) * sz, 2 * (b * c - a * w) * sz, (1 - 2 * (a * a + b * b)) * sz, 0,
        x, y, z, 1];
}
const apply = (m, x, y, z, row) => m[row] * x + m[4 + row] * y + m[8 + row] * z + m[12 + row];

function measure(file) {
    const gltf = JSON.parse(fs.readFileSync(file, 'utf8'));
    if (!gltf.meshes?.length) return null;
    const bin = fs.readFileSync(path.join(path.dirname(file), decodeURIComponent(gltf.buffers[0].uri)));
    const values = index => {
        const a = gltf.accessors[index], view = gltf.bufferViews[a.bufferView], n = PARTS[a.type], [size, read] = READ[a.componentType];
        const start = (view.byteOffset ?? 0) + (a.byteOffset ?? 0), stride = view.byteStride ?? size * n, out = new Float64Array(a.count * n);
        for (let i = 0; i < a.count; i++) for (let c = 0; c < n; c++) out[i * n + c] = bin[read](start + i * stride + c * size);
        return out;
    };
    const parent = [];
    gltf.nodes.forEach((node, i) => node.children?.forEach(c => parent[c] = i));
    const pose = gltf.nodes.map(n => ({ translation: n.translation, rotation: n.rotation, scale: n.scale, matrix: n.matrix }));
    const idle = IDLE.map(name => gltf.animations?.find(a => a.name === name)).find(Boolean);
    for (const { sampler, target } of idle?.channels ?? []) {
        const n = target.path === 'rotation' ? 4 : 3;
        if (pose[target.node]) pose[target.node][target.path] = [...values(idle.samplers[sampler].output).slice(0, n)];
    }
    const world = [];
    const place = i => world[i] ??= ((own, up) => up === undefined ? own : multiply(place(up), own))(pose[i].matrix ?? compose(pose[i].translation, pose[i].rotation, pose[i].scale), parent[i]);
    const low = [Infinity, Infinity, Infinity], high = [-Infinity, -Infinity, -Infinity];
    gltf.nodes.forEach((node, index) => {
        if (node.mesh === undefined) return;
        const skin = gltf.skins?.[node.skin], binds = skin?.inverseBindMatrices === undefined ? null : values(skin.inverseBindMatrices);
        const joints = skin?.joints.map((j, k) => binds ? multiply(place(j), binds.slice(k * 16, k * 16 + 16)) : place(j));
        for (const { attributes } of gltf.meshes[node.mesh].primitives) {
            const points = values(attributes.POSITION), bones = joints && values(attributes.JOINTS_0), weights = joints && values(attributes.WEIGHTS_0);
            for (let v = 0; v < points.length / 3; v++) {
                const [x, y, z] = points.slice(v * 3, v * 3 + 3);
                for (let row = 0; row < 3; row++) {
                    let at = 0, sum = 0;
                    if (joints) for (let k = v * 4; k < v * 4 + 4; k++) { if (weights[k]) { at += weights[k] * apply(joints[bones[k]], x, y, z, row); sum += weights[k]; } }
                    at = joints ? at / (sum || 1) : apply(place(index), x, y, z, row);
                    if (at < low[row]) low[row] = at;
                    if (at > high[row]) high[row] = at;
                }
            }
        }
    });
    if (!Number.isFinite(low[1])) return null;
    const size = high.map((v, i) => v - low[i]), two = v => Math.round(v * 100) / 100;
    return [two(size[1]), two(low[1]), two(Math.max(...size)), ...(idle ? [] : [1])];
}

const files = new Map();
for (const [key, mob] of Object.entries(manifest.mobs)) files.set(key.toLowerCase().replace('@', '.'), mob.file);
for (const [key, race] of Object.entries(manifest.races)) if (!files.has(key)) files.set(key, race.models.find(m => path.basename(m.file) === key + '.gltf')?.file ?? race.models[0]?.file);
// The game skips a copy that cannot stand when the model's own archive holds one that can.
for (const code of files.keys()) {
    const clips = manifest.mobs[code]?.animations ?? [], own = manifest.mobs[code + '@' + code];
    if (own?.animations.includes('p01') && clips.length < 5 && !clips.includes('p01') && !clips.includes('o01') && code !== 'ivm') files.set(code, own.file);
}
const rows = [], failed = [];
for (const [code, file] of [...files].sort(([a], [b]) => a < b ? -1 : 1)) {
    try { const row = file && measure(path.join(ROOT, file)); if (row) rows.push(`${JSON.stringify(code)}:${JSON.stringify(row)}`); else failed.push(code); }
    catch (error) { failed.push(`${code} (${error.message})`); }
}
fs.writeFileSync(OUT, '{\n' + rows.join(',\n') + '\n}\n');
console.log(`${rows.length} models measured. No shape: ${failed.join(', ') || 'none'}`);
