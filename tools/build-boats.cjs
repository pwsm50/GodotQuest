// Builds Scripts/Game/Content/Boats.json: every ship's route, stops and timetable, and RowBoats.json: where the small boats lie. Both
// come from the TAKP database.
// Usage: node tools/build-boats.cjs <TAKP dump .sql>
// docs/reference/boats.md explains the file. The database sends each ship into its next zone at a set time of day, and its
// grids say how long a ship waits where. Departures stay as they are there. This game's ships gather way and slow down, so they arrive later.
const fs = require('fs'), path = require('path');
const db = require('./takp-dump.cjs')(process.argv[2], ['npc_types', 'grid_entries', 'zone', 'spawnentry', 'spawn2']);
const RAMP = 8, zoneId = new Map(db.zone.map(z => [z.short_name.toLowerCase(), z.zoneidnumber]));
const grid = (zone, id) => db.grid_entries.filter(e => e.zoneid === zoneId.get(zone) && e.gridid === id).sort((a, b) => a.number - b.number);
// Units a second. Ships use the running speed, launches the walking speed.
const speed = v => ((v * 40) >> 2 << 2) * .58;
const at = (h, m = 1) => (h * 60 + m) * 3, r1 = v => Math.round(v * 10) / 10;

// ---- where ships stop. go: other seconds than the database, from the start of the leg. to: moved, because this ship's hull would stand
// in the pier or out of reach. z: the keel, where the database would hang the hull over the water. pier: a dry spot beside the ship for those who arrive too late. h: 256 to a circle, 0 along y, 64 along x.
// A launch's platform lies 20.1 over its keel. This far under the water the keel brings it level with the dock in the Oasis, 0.8 m over the
// water. Sabrina and The Gwenavyne lie higher, because Erudin's pier and the banks at Halas do.
const RAFT = -17.4;
const BUTCHER = [3230, 1355, 5.9], EAST = [3129, 860, 9.9];
const shuttle = (n, out, back, wait, ship) => ({
  name: 'Shuttle ' + n, model: 'launchm', era: 1, npc: 'Shuttle_I', period: 360, legs: [
    { zone: 'butcher', start: at(15) + 475, way: [[back, [2, 12]], [out, [2, 12]]], z: -12, stops: { [`${back}:2`]: {}, [`${back}:12`]: { go: 1080 - 475 + 186, pier: EAST } } },
    { zone: 'timorous', start: at(15) + 218, points: [wait, ...ship, wait], z: -4, stops: { 0: { go: 82 }, 2: { go: 185, h: 0, name: "Maiden's Voyage" } } }] });
const BOATS = [
  ...["Siren's Bane", 'Stormbreaker'].map((name, i) => ({
    name, model: 'ship', era: 0, npc: 'SirensBane', period: 480, shift: i * 240, legs: [
      { zone: 'freporte', start: at(15), way: [[23]], stops: { 5: { pier: [-1008, -5, -58] } } }, { zone: 'oot', start: at(16), way: [[61]], stops: { 9: { pier: [-9196, 288, -2] } } },
      { zone: 'butcher', start: at(19), way: [[11]], stops: { 4: { pier: BUTCHER } } }, { zone: 'oot', start: at(20), way: [[60]], stops: { 9: { pier: [7549, -2084, -2] } } }] })),
  ...['Sea King', 'Golden Maiden'].map((name, i) => ({
    name, model: 'ship', era: 0, npc: 'Sea_King', period: 480, shift: i * 240, legs: [
      { zone: 'qeynos', start: at(15), way: [[49]], stops: { 6: { pier: [217, 25, -2] } } }, { zone: 'erudsxing', start: at(16), way: [[7]], stops: { 1: { go: 125 }, 12: { go: 440, pier: [684, -1769, -2] } } },
      { zone: 'erudnext', start: at(19), way: [[22]], stops: { 7: { name: 'the ferry to Erudin' } } }, { zone: 'erudsxing', start: at(20), way: [[5]], stops: { 1: { go: 430 } } }] })),
  { name: 'Sabrina', model: 'launch', era: 0, npc: 'Sabrina', period: 240, legs: [{ zone: 'erudnext', start: at(15) + 42, points: [[-350, 48], [-625, 48], [-350, 48]], z: 0,
    stops: { 0: { go: 15, h: 192, pier: [-350, 85, 18] }, 1: { go: 135, name: 'the ship' } } }] },
  ...['Barrel Barge', 'Muckskimmer'].map((name, i) => ({
    name, model: 'launch', era: 1, npc: 'Barrel_Barge', period: 360, shift: i * 180, legs: [
      { zone: 'oasis', start: at(12), way: [[1]], z: RAFT - 6.4, stops: { 5: { pier: [-760, 884, 3] } } }, { zone: 'timorous', start: at(15), way: [[5]], skip: ['5:21'], z: RAFT - 4.3, stops: { 22: { pier: [3290, 6960, 6] } } }] })),
  { name: "Maiden's Voyage", model: 'els', era: 1, npc: 'Maidens_Voyage', period: 360, legs: [
    { zone: 'timorous', start: at(15), way: [[2]], skip: ['2:18'], stops: { 4: { name: 'the ferry to the elven docks' }, 19: { name: 'the shuttles to Butcherblock' } } },
    { zone: 'firiona', start: at(12), way: [[18]], skip: ['18:2', '18:3', '18:4', '18:5'], stops: { 12: { to: [1315, -4487], pier: [1400, -4405, -104.7] } } }] },
  { name: 'Island Shuttle', model: 'launchm', era: 1, npc: 'Island_Shuttle', period: 360, legs: [{ zone: 'timorous', start: at(15) + 225, points: [[-3278, -4500], [-2850, -4160], [-2560, -4105], [-2850, -4160], [-3278, -4500]], z: -4,
    stops: { 0: { go: 1080 - 225 + 63, h: 195, pier: [-3250, -4700, 17.7] }, 2: { go: 1080 - 225 + 183, name: "Maiden's Voyage" } } }] },
  shuttle('I', 16, 20, [-7580, 3620], [[-6320, 3957], [-6205, 4044], [-6320, 4057]]), shuttle('II', 17, 21, [-7580, 3580], [[-6141, 3542], [-6037, 4053], [-6141, 3542]]),
  shuttle('III', 18, 22, [-7680, 3580], [[-6141, 3470], [-6037, 3964], [-6141, 3470]]), shuttle('IV', 19, 23, [-7680, 3620], [[-6320, 3850], [-6205, 3960], [-6340, 3990]]),
  { name: 'Bloated Belly', model: 'ship', era: 1, npc: 'Bloated_Belly', period: 360, legs: [
    { zone: 'timorous', start: at(15), way: [[15]], z: -6.6, stops: { 40: { pier: [3770, 6158, 10] } } }, { zone: 'overthere', start: at(12), way: [[15]], stops: { 13: { to: [2754, 3501], pier: [2732, 3440, -159.7] } } }] },
  { name: "Pirate Runners' Skiff", model: 'launch', era: 2, npc: 'pirate_runners_skiff', period: 240, legs: [
    { zone: 'nro', start: at(14), way: [[3]], z: RAFT - 6.4, stops: { 6: { pier: [-810, 800, 1] } } }, { zone: 'iceclad', start: at(16), way: [[2]], z: RAFT - 40.2, stops: { 5: { pier: [-20320, 3945, -27] } } }] },
  { name: 'Icebreaker', model: 'gns', era: 2, npc: 'Icebreaker', legs: [{ zone: 'iceclad', start: 0, way: [[1]], z: -52,
    stops: { 1: { to: [292, 5368], pier: [345, 5320, -18], name: 'the eastern shore' }, 71: { to: [-19105, 4035], pier: [-19165, 4100, -18], name: 'the western shore' }, 111: { to: [292, 5368], h: 0 } } }] },
  { name: 'The Gwenavyne', model: 'launch', era: 0, npc: 'The_Gwenavyne', legs: [{ zone: 'halas', start: 0, points: [[12, -441], [12, -100], [12, -441]], z: -4,
    stops: { 0: { wait: 60, h: 128, name: 'the south shore' }, 1: { wait: 60, name: 'Halas' } } }] },
  { name: 'Gondola', model: 'launchm', era: 1, npc: 'Gondola', legs: [{ zone: 'cabwest', start: 0, way: [[1, [12, 80]]], stops: { 12: { h: 128, name: 'the west landing' }, 45: { name: 'the east landing' } } }] },
];

const heading = (a, b) => (Math.atan2(b[0] - a[0], b[1] - a[1]) / Math.PI * 128 + 256) % 256, turn = (a, b) => ((b - a) % 256 + 384) % 256 - 128;
const out = [];
for (const boat of BOATS) {
  const npc = db.npc_types.find(n => n.name === boat.npc) ?? (() => { throw new Error('no ' + boat.npc); })(), v = speed(npc.race === 72 ? npc.runspeed : npc.walkspeed), legs = [];
  const small = boat.model.startsWith('launch');
  let period = boat.period * 3;
  for (const leg of boat.legs) {
    // The way, without the spots that the database repeats.
    let way = leg.points?.map((p, i) => ({ p, key: i, wait: 0 }))
      ?? leg.way.flatMap(([id, range]) => grid(leg.zone, id).filter(e => range ? e.number >= range[0] && e.number <= range[1] : e.number > 0).filter(e => !leg.skip?.includes(id + ':' + e.number))
        .map(e => ({ p: [r1(e.x), r1(e.y)], z: e.z, key: leg.way.length > 1 ? id + ':' + e.number : e.number, wait: e.pause, h: e.heading >= 0 && e.pause ? e.heading : undefined })));
    way = way.filter((w, i) => !i || i === way.length - 1 && w.wait > 5 || Math.hypot(w.p[0] - way[i - 1].p[0], w.p[1] - way[i - 1].p[1]) > .5);
    for (const w of way) { const s = leg.stops?.[w.key]; if (s) { w.stop = s; w.p = s.to ?? w.p; w.h = s.h ?? w.h; } }
    const z = leg.z ?? way[0].z, stops = [], last = way.length - 1;
    let plain = 0, sails = 0, from = 0, length = 0, h;
    way.forEach((w, i) => {
      const run = i ? Math.hypot(w.p[0] - way[i - 1].p[0], w.p[1] - way[i - 1].p[1]) : 0; plain += run / v; length += run;
      if (i && i < last && !w.stop && !w.wait) return;
      let astern = false, arrive = 0;
      if (i) {
        const ramp = Math.min(RAMP, length / v), ahead = heading(way[from].p, way[from + 1].p), along = heading(way[i - 1].p, w.p);
        // A launch is the same at both ends, so it goes back without turning around.
        astern = small && Math.abs(turn(h, ahead)) > 70; arrive = sails + length / v + ramp;
        const natural = (along + (astern ? 128 : 0)) % 256; h = w.h ?? natural;
        if (small && Math.abs(turn(h, natural)) > 64) h = (h + 128) % 256;
        if (i === last && !boat.legs[1]) h = stops[0].h / 2;
        if (astern) stops.at(-1).astern = true;
      } else h = w.h ?? heading(w.p, way[1].p);
      const wait = w.stop?.wait ?? w.wait, go = w.stop?.go ?? Math.max(plain + wait, arrive + (w.stop?.wait ?? 0)); plain = sails = go; from = i; length = 0;
      stops.push({ at: i, arrive: r1(arrive), go: r1(go), h: r1(h * 2 % 512), ...(w.stop?.name && { name: w.stop.name }), ...(w.stop?.pier && { pier: w.stop.pier }) });
      if (i && i < last && go - arrive < 5) console.log('!', boat.name, leg.zone, w.key, 'waits only', go - arrive);
    });
    const end = stops.at(-1); if (!boat.period) period = Math.ceil(end.arrive / 3) * 3;
    legs.push({ zone: leg.zone, start: leg.start + (boat.shift ?? 0) * 3, z: r1(z), points: way.flatMap(w => w.p), stops });
  }
  // The last stop's time to go is when the ship is in its next zone.
  legs.forEach((leg, i) => {
    const next = legs[(i + 1) % legs.length], gap = ((next.start - leg.start - 1) % period + period) % period + 1, end = leg.stops.at(-1); end.go = Math.max(gap, end.arrive);
    leg.start = ((leg.start % period) + period) % period;
    if (legs.length > 1 && end.go >= gap + next.stops[0].go) console.log('!', boat.name, leg.zone, 'comes too late');
    if (legs.length === 1 && end.arrive > period) console.log('!', boat.name, 'is slower than its timetable');
    console.log(boat.name.padEnd(22), leg.zone.padEnd(10), 'start', leg.start, 'of', period, leg.stops.map(s => `${s.arrive}-${s.go}`).join(' '));
  });
  out.push({ name: boat.name, model: boat.model, era: boat.era, speed: r1(v), period, legs });
}
fs.writeFileSync(path.join(__dirname, '../Scripts/Game/Content/Boats.json'), '[\n' + out.map(b => JSON.stringify(b)).join(',\n') + '\n]\n');

// ---- the small boats that players steer: x, y, z and heading (512 to a circle)
const SMALL = 141, small = new Set(db.npc_types.filter(n => n.race === SMALL).map(n => n.id));
const groups = new Set(db.spawnentry.filter(e => small.has(e.npcID)).map(e => e.spawngroupID)), lie = {};
for (const s of db.spawn2.filter(s => groups.has(s.spawngroupID)).sort((a, b) => a.zone.localeCompare(b.zone) || a.id - b.id)) (lie[s.zone] ??= []).push([r1(s.x), r1(s.y), r1(s.z), r1(s.heading * 2 % 512)]);
fs.writeFileSync(path.join(__dirname, '../Scripts/Game/Content/RowBoats.json'), '{\n' + Object.entries(lie).map(([z, all]) => JSON.stringify(z) + ': ' + JSON.stringify(all)).join(',\n') + '\n}\n');
