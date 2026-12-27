// Removes what test runs and Claude's threads leave in the Temp folder: copies of the game, zone caches and test profiles.
//   node tools/clean-temp.cjs                 lists what would go
//   node tools/clean-temp.cjs --delete        removes it
//   node tools/clean-temp.cjs --mine <folder> only looks in this scratch folder, however new (for a thread that is done)
//   --hours <n>                               how long a folder must be untouched otherwise (default 12)
// It keeps a copy with work that is not on GitHub, anything a running program names, and everything it does not recognise.
const fs = require('fs'), path = require('path'), os = require('os'), { spawnSync } = require('child_process');
const args = process.argv.slice(2), value = name => { const i = args.indexOf(name); return i < 0 ? null : args[i + 1] ?? ''; };
const remove = args.includes('--delete'), temp = fs.realpathSync.native(os.tmpdir()), root = path.resolve(__dirname, '..');
const mine = value('--mine') === null ? null : path.resolve(value('--mine')), hours = Number(value('--hours') ?? 12);
const fail = text => { console.error(text); process.exit(1); };
if (!(hours >= 0) || value('--hours') === '') fail('--hours needs a number');
if (mine && (value('--mine') === '' || !mine.toLowerCase().startsWith(temp.toLowerCase() + path.sep) || !fs.existsSync(mine))) fail('--mine needs a folder inside ' + temp);

const git = (cwd, ...a) => { const r = spawnSync('git', ['-C', cwd, ...a], { encoding: 'utf8', maxBuffer: 1 << 28, env: { ...process.env, GIT_OPTIONAL_LOCKS: '0' } }); return r.status === 0 ? r.stdout.trim() : null; };
const list = dir => { try { return fs.readdirSync(dir, { withFileTypes: true }); } catch { return []; } };
const folders = dir => list(dir).filter(e => e.isDirectory() && !e.isSymbolicLink()).map(e => path.join(dir, e.name));
const has = (...parts) => fs.existsSync(path.join(...parts));

/** Size and newest change. Links and junctions are not followed. */
function measure(dir) {
    let bytes = 0, newest = fs.statSync(dir).mtimeMs;
    for (const e of list(dir)) {
        const p = path.join(dir, e.name);
        if (e.isSymbolicLink()) continue;
        if (e.isDirectory()) { const m = measure(p); bytes += m.bytes; newest = Math.max(newest, m.newest); }
        else try { const s = fs.lstatSync(p); bytes += s.size; newest = Math.max(newest, s.mtimeMs); } catch { }
    }
    return { bytes, newest };
}

/** Why a copy of the game must stay, or null. */
function unsaved(dir) {
    if (!has(dir, '.git')) return 'has no git history to compare with';
    if (!fs.statSync(path.join(dir, '.git')).isDirectory()) return 'is a worktree: use git worktree remove';
    if (list(path.join(dir, '.git', 'worktrees')).length) return 'has worktrees of its own';
    const status = git(dir, 'status', '--porcelain', '--untracked-files=all');
    if (status === null) return 'git cannot read it';
    if (status.split('\n').some(l => l && !/^\?\? .*\.(uid|import)"?$/.test(l))) return 'has uncommitted changes';
    if (git(dir, 'stash', 'list') !== '') return 'has stashed changes';
    const heads = git(dir, 'for-each-ref', '--format=%(objectname)', 'refs/heads'), head = git(dir, 'rev-parse', 'HEAD');
    if (heads === null || head === null) return 'git cannot read it';
    // Compared with this project's own origin, since a copy of a copy has only a local one.
    for (const commit of new Set([head, ...heads.split('\n').filter(Boolean)]))
        if (git(root, 'merge-base', '--is-ancestor', commit, 'origin/main') === null) return 'has commits that are not on main';
    return null;
}

function kind(dir) {
    if (has(dir, 'project.godot')) return 'game copy';
    if (folders(dir).some(z => has(z, 'zone.json') && has(z, 'cells'))) return 'zone cache';
    if (has(dir, 'Godot', 'app_userdata')) return 'test profile';
    return null;
}

const found = [], add = (dir, what) => found.push({ dir, what });
for (const pad of mine ? [mine] : folders(path.join(temp, 'claude', 's')).map(s => path.join(s, 'scratchpad')))
    for (const dir of folders(pad)) { const what = kind(dir); if (what) add(dir, what); }
if (!mine) for (const dir of folders(temp)) {
    const name = path.basename(dir);
    if (/^(eq-(online|select)-|CampCheck-(world|bots|botfights|chat|icons|spawns|pop)-|campcheck-summon)[a-z0-9]{8}\.[a-z0-9]{3}$/.test(name)) add(dir, 'test folder');
    else if (/^camp-check-(maps|shadow|glass|stairs)$/.test(name)) for (const run of folders(dir)) add(run, 'test folder');
}

if (found.some(f => f.what === 'game copy') && git(root, 'fetch', '-q', 'origin', 'main') === null) console.log('GitHub cannot be reached, so newer work on main counts as unsaved.');
const ps = spawnSync('powershell', ['-NoProfile', '-Command', 'Get-CimInstance Win32_Process | ForEach-Object { $_.CommandLine }'], { encoding: 'utf8', maxBuffer: 1 << 28 });
if (ps.status !== 0) fail('Cannot see which programs are running, so nothing is removed.');
const running = ps.stdout.replaceAll('/', '\\').toLowerCase().split('\n').filter(l => !l.includes('clean-temp.cjs')).join('\n');

let total = 0, failed = 0;
for (const { dir, what } of found) {
    const { bytes, newest } = measure(dir), size = (bytes / 1e6).toFixed(0).padStart(6) + ' MB';
    const keep = running.includes(dir.toLowerCase()) ? 'is in use'
        : !mine && Date.now() - newest < hours * 36e5 ? `changed in the last ${hours} hours`
        : what === 'game copy' ? unsaved(dir) : null;
    if (keep) { console.log(`keep   ${size}  ${dir}  ${keep}`); continue; }
    if (remove) try { fs.rmSync(dir, { recursive: true, force: true, maxRetries: 2 }); }
        catch (e) { failed++; console.log(`FAILED ${size}  ${dir}  ${e.message}`); continue; }
    total += bytes;
    console.log(`${remove ? 'gone  ' : 'remove'} ${size}  ${dir}  ${what}`);
}
console.log(`${remove ? 'Removed' : 'Can remove'} ${(total / 1e9).toFixed(1)} GB.${remove || !total ? '' : ' Add --delete to do it.'}`);
process.exit(failed ? 1 : 0);
