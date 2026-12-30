#!/usr/bin/python3 -I
"""The only thing that the control panel can start on the hosted server. docs/reference/control-panel.md

eq-control VERB [BASE64 OF JSON]. It runs as root and answers with JSON, packed because Amazon passes on 24,000 characters at most.
Whatever touches the game's own files does so as the game's user, so a file that the game could have prepared leads nowhere.
"""
import base64, fcntl, io, json, os, re, shutil, subprocess, sys, tarfile, time, urllib.error, urllib.request, zipfile, zlib
from datetime import datetime, timedelta, timezone
from pathlib import Path

# EQ_ROOT and EQ_RUN are for the check on another computer.
ROOT = Path(os.environ.get("EQ_ROOT", "/srv/eq"))
RUN = Path(os.environ.get("EQ_RUN", "/run/eq-control"))
LOGIN_ROOT = Path(os.environ.get("EQ_LOGIN_ROOT", "/srv/eq-login"))
DATA, BUILDS, BACKUPS = ROOT / "data", ROOT / "builds", ROOT / "backups"
JOB, LOCK, UNIT, MOST = RUN / "job.json", RUN / "lock", "eq-server", 20000
VERSION = re.compile(r"\d{8}-\d{4}-[0-9a-f]{7,12}")
BACKUP = re.compile(r"server-(\d{4}-\d\d-\d\d-\d{6})(-[a-z]{1,20})?\.zip")
WAITS = (0, 1, 2, 5, 10, 15, 30)


class Problem(Exception):
    pass


def sh(*words, check=True, **more):
    done = subprocess.run(words, capture_output=True, text=True, **more)
    if check and done.returncode:
        raise Problem((done.stderr or done.stdout).strip()[-500:] or f"{words[0]} failed.")
    return done.stdout.strip()


def as_game(verb, *words, **more):
    """Runs a part of this file as the game's user."""
    who = {} if os.geteuid() else dict(user="eq", group="eq", extra_groups=[])
    done = subprocess.run([sys.executable, "-I", os.path.abspath(__file__), verb, *words], stderr=subprocess.PIPE, cwd="/", env={"EQ_ROOT": str(ROOT), "PATH": "/usr/bin:/bin"}, **who, **more)
    if done.returncode:
        raise Problem(done.stderr.decode(errors="replace").strip().splitlines()[-1][:500] if done.stderr else "That did not work.")


# ---------------------------------------------------------------- the running server

def is_on():
    return sh("systemctl", "is-active", UNIT, check=False) == "active"


_site = None


def ask(path, body=None, wait=8):
    """A request to the host page, which only this machine can reach."""
    global _site
    for port in [_site] if _site else range(27961, 27981):
        site = f"http://127.0.0.1:{port}"
        call = urllib.request.Request(site + path, None if body is None else json.dumps(body).encode(), {} if body is None else {"Origin": site})
        try:
            with urllib.request.build_opener(urllib.request.ProxyHandler({})).open(call, timeout=wait) as answer:
                _site = port
                return answer.read().decode()
        except urllib.error.HTTPError as error:
            text = error.read().decode(errors="replace")[:300]
            if error.code == 404 and not _site:
                continue
            raise Problem(text or f"The server says {error.code}.")
        except OSError:
            continue
    raise Problem("The game server does not answer. It may be starting or stopped.")


def tell(line):
    return ask("/command", line)


# Not "moved" and "stop": they would lock everybody out of every server.
LOGIN = ("servers", "hidden", "allow", "forget", "accounts", "password", "ban", "unban", "block", "unblock", "load", "backup")


def login(data):
    """The common login of all servers, where it is on this machine. docs/reference/login-server.md"""
    site, line = "http://127.0.0.1:27951", str(data.get("line") or "").strip()

    def of(path, body=None):
        call = urllib.request.Request(site + path, None if body is None else json.dumps(body).encode(), {} if body is None else {"Origin": site})
        with urllib.request.build_opener(urllib.request.ProxyHandler({})).open(call, timeout=8) as answer:
            return answer.read().decode()
    try:
        said = None
        if line:
            if line.lstrip("/").split(" ")[0].lower() not in LOGIN:
                raise Problem("The panel does not do that at the login.")
            said = of("/command", line)
        state = json.loads(of("/panel"))
        return dict(said=said, login=state if state.get("login") else None)
    except (OSError, ValueError):
        if line:
            raise Problem("The login does not answer.")
        return dict(login=None)


def now():
    return datetime.now(timezone.utc)


def note(**what):
    """What the job is doing, for the panel."""
    RUN.mkdir(parents=True, exist_ok=True)
    old = json.loads(JOB.read_text()) if JOB.exists() else {}
    draft = JOB.with_suffix(".tmp")
    draft.write_text(json.dumps({**old, **what, "at": now().isoformat()}))
    draft.replace(JOB)


def players():
    try:
        return len(json.loads(ask("/panel"))["players"])
    except (Problem, ValueError, KeyError):
        return 0


def warn(what, minutes, words):
    """Counts down for the players. Nobody there, nobody to wait for."""
    end = time.time() + minutes * 60
    marks = [m for m in (1800, 900, 600, 300, 120, 60, 30, 10) if m < minutes * 60]
    marks.insert(0, minutes * 60)
    for mark in marks:
        while minutes and players() and time.time() < end - mark:
            time.sleep(min(5, max(.2, end - mark - time.time())))
        if not minutes or not players():
            return
        length = f"{mark // 60} minute{'s' if mark >= 120 else ''}" if mark >= 60 else f"{mark} seconds"
        note(phase="waiting", text=f"{what} in {length}", until=end)
        tell(f"broadcast {what} in {length}.{' ' + words if words else ''}")
    while players() and time.time() < end:
        time.sleep(.5)


def stop():
    note(phase="working", text="Saving and stopping")
    sh("systemctl", "stop", f"{UNIT}.socket", UNIT)


def start():
    note(phase="working", text="Starting")
    began = int(time.time())
    sh("systemctl", "reset-failed", UNIT, check=False)
    sh("systemctl", "start", f"{UNIT}.socket", UNIT)
    for _ in range(90):
        time.sleep(1)
        if "is open on UDP port" in sh("journalctl", "-u", UNIT, "--since", f"@{began}", "-o", "cat", check=False):
            return
        if sh("systemctl", "is-active", UNIT, check=False) == "failed":
            break
    raise Problem("The server did not start. The log says why.")


# ---------------------------------------------------------------- backups

def private_or_large(name):
    # The zones are 2 GB and come from elsewhere. Private tells must be gone when their player takes them back.
    return name.startswith(("world/", "routes/", "backups/", "putback/", "sharedtells")) or name.endswith(".tmp")


def pack():
    """As the game's user: everything the server has saved, as a zip to the standard output. The server replaces whole files, so none is half."""
    whole = io.BytesIO()
    with zipfile.ZipFile(whole, "w", zipfile.ZIP_DEFLATED) as out:
        for folder, folders, files in os.walk(DATA):
            if folder == str(DATA):
                folders[:] = [f for f in folders if f not in ("world", "routes", "backups", "putback")]
            for file in files:
                path = os.path.join(folder, file)
                name = os.path.relpath(path, DATA)
                if private_or_large(name) or os.path.islink(path):
                    continue
                try:
                    out.writestr(name, Path(path).read_bytes())
                except FileNotFoundError:
                    pass
    sys.stdout.buffer.write(whole.getvalue())


def back_up(label=""):
    BACKUPS.mkdir(mode=0o700, parents=True, exist_ok=True)
    name = f"server-{now():%Y-%m-%d-%H%M%S}{'-' + label if label else ''}.zip"
    draft = BACKUPS / (name + ".tmp")
    with open(draft, "wb") as out:
        as_game("_pack", stdout=out)
    with zipfile.ZipFile(draft) as made:
        if "server.json" not in made.namelist() or made.testzip():
            draft.unlink()
            raise Problem("The backup is not complete, so it was not kept.")
    draft.replace(BACKUPS / name)
    thin()
    away = bucket()
    # Several servers share the storage. The first one had it alone for a while.
    own_ = f"{setting('SERVER')}/" if setting("SERVER") else ""
    if away:
        try:
            aws("s3", "cp", "--only-show-errors", str(BACKUPS / name), f"s3://{away}/backups/{own_}{name}")
        except Problem as problem:
            print(f"{name} is only on this machine: {problem}", file=sys.stderr)
    return name


def taken(name):
    return datetime.strptime(BACKUP.fullmatch(name)[1], "%Y-%m-%d-%H%M%S").replace(tzinfo=timezone.utc)


def backups():
    return sorted((p for p in BACKUPS.glob("server-*.zip") if BACKUP.fullmatch(p.name)), key=lambda p: p.name, reverse=True) if BACKUPS.exists() else []


def thin():
    """All of the last two days, then the last one of each day for 30 days."""
    days = set()
    for path in backups():
        when = taken(path.name)
        age = now() - when
        if age < timedelta(days=2):
            continue
        if age > timedelta(days=30) or when.date() in days:
            path.unlink()
        days.add(when.date())


def chosen(name):
    if not isinstance(name, str) or not BACKUP.fullmatch(name) or not (BACKUPS / name).is_file():
        raise Problem("That backup is not here any more.")
    return BACKUPS / name


# What a reset leaves alone. Accounts keep their passwords and bans, and lose their characters.
COUNTS, STRAIN = "playercounts.csv", "serverload.csv"
ALWAYS = {COUNTS, STRAIN, "routes", "server.json", "server.json.bak", "server.key", "server.crt", "world", "backups"}
PEOPLE = {"accounts.json", "accounts.json.bak", "conduct.json", "conduct.json.bak", "traces.json", "traces.json.bak", "gmlog.txt"}


def read(name):
    try:
        return json.loads((DATA / name).read_text())
    except FileNotFoundError:
        return None


def write(name, value):
    draft = DATA / (name + ".tmp")
    draft.write_text(json.dumps(value, indent=2))
    draft.replace(DATA / name)
    (DATA / (name + ".bak")).unlink(missing_ok=True)


def clear(keep):
    for path in DATA.iterdir():
        if path.name in keep:
            continue
        if path.is_dir() and not path.is_symlink():
            shutil.rmtree(path)
        else:
            path.unlink()


def put_back():
    """As the game's user, with the server stopped: the files of a backup from the standard input in the place of the present ones."""
    with zipfile.ZipFile(io.BytesIO(sys.stdin.buffer.read())) as old:
        names = [n for n in old.namelist() if not n.endswith("/") and not private_or_large(n)]
        if any(n.startswith("/") or ".." in n.split("/") or "\\" in n for n in names) or "server.json" not in names:
            sys.exit("That is not a backup of a server.")
        before = read("accounts.json") or []
        # The world goes back, but not how the host runs it: settings, the server's key and the log of the game masters stay.
        stays = {n for n in ("server.json", "server.key", "server.crt", "gmlog.txt", COUNTS, STRAIN) if (DATA / n).exists()}
        clear(ALWAYS | stays)
        for name in names:
            if name in stays or name.removesuffix(".bak") in stays:
                continue
            path = DATA / name
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(old.read(name))
    after = read("accounts.json") or []
    known = {a["Name"].lower(): a for a in before}
    changed = False
    for account in after:
        present = known.get(account["Name"].lower())
        # A way back in for somebody who was banned since would be a surprise.
        for field in ("Banned", "BanReason", "SuspendedUntil", "SuspendReason", "MutedUntil", "Salt", "Hash", "Rounds"):
            if present and field in present and present[field] != account.get(field):
                account[field] = present[field]
                changed = True
    if changed:
        write("accounts.json", after)


def wipe(what):
    """As the game's user, with the server stopped."""
    accounts = read("accounts.json")
    clear(ALWAYS | (PEOPLE if what == "characters" else set()))
    if what == "characters" and accounts is not None:
        for account in accounts:
            account["Characters"], account["Gifted"] = [], []
        write("accounts.json", accounts)


def people(name):
    """The characters in a backup, with their account."""
    with zipfile.ZipFile(chosen(name)) as old:
        found = []
        inside = set(old.namelist())
        for account in json.loads(old.read("accounts.json")) if "accounts.json" in inside else []:
            for number in account.get("Characters", []):
                file = f"characters/{number}.json"
                if file in inside:
                    save = json.loads(old.read(file))
                    found.append(dict(id=number, account=account["Name"], name=save["Draft"]["Name"], level=save.get("Level", 1)))
        return sorted(found, key=lambda c: c["name"].lower())


def lay():
    """As the game's user: one character from the standard input, where the server looks for it."""
    folder = DATA / "putback"
    folder.mkdir(exist_ok=True)
    (folder / (sys.argv[2] + ".json")).write_bytes(sys.stdin.buffer.read())


# ---------------------------------------------------------------- builds

def setting(name):
    file = Path(os.environ.get("EQ_ENV", "/etc/eq-server.env"))
    found = re.search(rf"^{name}=[\"']?([a-z0-9.-]+)", file.read_text(), re.M) if file.exists() else None
    return found and found[1]


def bucket():
    return setting("BUCKET")


def aws(*words, **more):
    # A service has no home, and the program wants one.
    return sh("/snap/bin/aws", *words, env={**os.environ, "HOME": "/root"}, **more)


def current():
    link = ROOT / "current"
    return Path(os.readlink(link)).name if link.is_symlink() else ""


def builds():
    return sorted((p.name for p in BUILDS.iterdir() if VERSION.fullmatch(p.name)), reverse=True) if BUILDS.exists() else []


def fetch(version):
    """A build that the panel has uploaded. Only the game is taken from it, never something that would run as root."""
    note(phase="working", text="Fetching the new version")
    new = BUILDS / ".panel"
    shutil.rmtree(new, ignore_errors=True)
    new.mkdir(parents=True)
    file = BUILDS / ".panel.tar.gz"
    try:
        aws("s3", "cp", "--only-show-errors", f"s3://{bucket()}/panel-builds/{version}.tar.gz", str(file))
        size = 0
        with tarfile.open(file) as pack_:
            for part in pack_:
                size += part.size
                if size > 3 << 30:
                    raise Problem("That build is too large.")
                if not (part.isfile() or part.isdir()):
                    raise Problem("That is not a build of the server.")
                part.uid = part.gid = 0
                part.mode = 0o755 if part.isdir() or os.path.basename(part.name) == "eq-server" else 0o644
                pack_.extract(part, new, filter="data")
        shutil.rmtree(new / "hosting", ignore_errors=True)
        if not (new / "eq-server").is_file():
            raise Problem("That is not a build of the server.")
        os.chmod(new, 0o755)
        new.replace(BUILDS / version)
    except (tarfile.TarError, EOFError, zlib.error) as error:
        raise Problem(f"The build is damaged: {error}")
    finally:
        file.unlink(missing_ok=True)
        shutil.rmtree(new, ignore_errors=True)


def switch(version):
    link = ROOT / "current.new"
    link.unlink(missing_ok=True)
    link.symlink_to(f"builds/{version}")
    link.replace(ROOT / "current")


def login_version(version):
    """The common login of all servers, where it is on this machine, goes along: players and it must understand each other. Whoever plays goes on."""
    if not (LOGIN_ROOT / "current").is_symlink() or not (ROOT / "hosting/install-login.sh").is_file():
        return ""
    if Path(os.readlink(LOGIN_ROOT / "current")).name == version:
        return ""
    note(phase="working", text="Updating the login")
    try:
        # The script is from the last deployment, never from the panel's build. It goes back to the version before by itself.
        sh("bash", str(ROOT / "hosting/install-login.sh"), version, "again")
        return " So does the login."
    except Problem as problem:
        return f" The login did not take it and runs its version from before: {str(problem)[-300:]}"


def run_version(version, minutes, words):
    before = current()
    warn("The server restarts for an update", minutes, words)
    back_up("update")
    stop()
    switch(version)
    try:
        start()
    except Problem:
        if not before or before == version:
            raise
        sh("systemctl", "stop", f"{UNIT}.socket", UNIT, check=False)
        switch(before)
        start()
        raise Problem(f"Version {version} did not start, so {before} runs again. The log says why.")
    for old in builds()[3:]:
        if old not in (version, before):
            shutil.rmtree(BUILDS / old)
    return f"The server runs version {version}."


# ---------------------------------------------------------------- jobs, one at a time

def job(kind, minutes=0, words="", name="", what="", version="", login=False):
    if kind == "start":
        start()
        return "The server is open."
    if kind == "stop":
        warn("The server closes", minutes, words)
        stop()
        return "The server is closed. Everything is saved."
    if kind == "restart":
        warn("The server restarts", minutes, words)
        stop()
        start()
        return "The server is open again."
    if kind == "reboot":
        warn("The server restarts", minutes, words)
        stop()
        note(phase="done", ok=True, text="The machine restarts. The server opens by itself in a minute or two.")
        sh("systemctl", "reboot")
        return "The machine restarts. The server opens by itself in a minute or two."
    if kind == "backup":
        note(phase="working", text="Making a backup")
        return f"Backup {back_up('manual')} is made."
    if kind == "restore":
        old = chosen(name)
        warn("The server restarts and goes back to an earlier time", minutes, words)
        stop()
        note(text="Making a backup of the present")
        try:
            before = back_up("before")
            note(text="Putting the backup in place")
            with open(old, "rb") as file:
                as_game("_put_back", stdin=file)
        finally:
            start()
        return f"The world is as it was at {taken(name):%Y-%m-%d %H:%M} UTC. The state before that is in {before}."
    if kind == "reset":
        warn("The server restarts", minutes, words)
        stop()
        note(text="Making a backup of the present")
        try:
            before = back_up("before")
            as_game("_wipe", what)
        finally:
            start()
        return f"The world begins anew. The old one is in {before}."
    if kind == "update":
        if version not in builds():
            fetch(version)
        return run_version(version, minutes, words) + (login_version(version) if login else "")
    raise Problem("There is no such job.")


def begin(kind, data):
    minutes = data.get("minutes", 0)
    words = " ".join(str(data.get("words", "")).split())[:200]
    if minutes not in WAITS:
        raise Problem("That is no length of time to wait.")
    more = dict(minutes=minutes, words=words)
    if kind == "restore":
        more["name"] = chosen(data.get("name")).name
    if kind == "reset":
        more["what"] = data.get("what")
        if more["what"] not in ("characters", "everything"):
            raise Problem("Choose what to reset.")
    if kind == "update":
        more["version"] = str(data.get("version", ""))
        if not VERSION.fullmatch(more["version"]):
            raise Problem("That is not a version.")
        more["login"] = data.get("login") is True
    if sh("systemctl", "is-active", "eq-job", check=False) in ("active", "activating"):
        raise Problem("The server is still busy with something else.")
    JOB.unlink(missing_ok=True)
    note(kind=kind, phase="working", text="Beginning")
    sh("systemd-run", "--quiet", "--collect", "--unit=eq-job", sys.executable, "-I", os.path.abspath(__file__), "_job", pack_words(dict(kind=kind, **more)))
    return dict(job=json.loads(JOB.read_text()))


def run_job(data):
    RUN.mkdir(parents=True, exist_ok=True)
    # A deployment from elsewhere holds the same lock.
    with open(LOCK, "w") as lock:
        fcntl.flock(lock, fcntl.LOCK_EX)
        try:
            text = job(**data)
            note(phase="done", ok=True, text=text)
        except Exception as error:
            note(phase="done", ok=False, text=str(error) if isinstance(error, Problem) else f"{type(error).__name__}: {error}")
            raise


# ---------------------------------------------------------------- what the panel asks

def log(cursor, lines=300):
    words = ["journalctl", "-u", UNIT, "-o", "json", "-n", str(lines)]
    if cursor:
        words += ["--after-cursor", cursor]
    found = []
    for line in sh(*words, check=False).splitlines():
        try:
            entry = json.loads(line)
        except ValueError:
            continue
        text = entry.get("MESSAGE") or ""
        if isinstance(text, list):
            text = bytes(text).decode(errors="replace")
        cursor = entry.get("__CURSOR", cursor)
        found.append([int(entry.get("__REALTIME_TIMESTAMP", 0)) // 1000, text[:1000]])
    return found, cursor


def machine():
    memory = {k: int(v.split()[0]) >> 10 for k, v in (line.split(":") for line in Path("/proc/meminfo").read_text().splitlines())}
    disk = shutil.disk_usage(ROOT)
    return dict(memory=memory["MemTotal"] - memory["MemAvailable"], memoryAll=memory["MemTotal"], disk=disk.used >> 20, diskAll=disk.total >> 20,
                load=os.getloadavg()[1], cores=os.cpu_count(), up=int(float(Path("/proc/uptime").read_text().split()[0])), strain=strain(disk.used / disk.total))


# What T machines may use for good, in percent of the whole machine. Above it Amazon slows them down once their savings are gone.
ALLOWED = dict(nano=5, micro=10, small=20, medium=20, large=30, xlarge=40)


def allowance():
    """100 for a machine that may always use all of itself."""
    known = RUN / "kind"
    try:
        kind = known.read_text()
    except OSError:
        site, open_ = "http://169.254.169.254/latest/", urllib.request.build_opener(urllib.request.ProxyHandler({})).open
        try:
            with open_(urllib.request.Request(site + "api/token", method="PUT", headers={"X-aws-ec2-metadata-token-ttl-seconds": "60"}), timeout=1) as answer:
                token = answer.read().decode()
            with open_(urllib.request.Request(site + "meta-data/instance-type", headers={"X-aws-ec2-metadata-token": token}), timeout=1) as answer:
                kind = answer.read().decode().strip()
        except OSError:
            return 100
        # Gone after a restart of the machine, and its kind only changes while it is off.
        RUN.mkdir(parents=True, exist_ok=True)
        known.write_text(kind)
    family, _, size = kind.partition(".")
    return ALLOWED.get(size, 40) if re.fullmatch(r"t\d\w*", family) else 100


def strain(disk):
    """Whether the machine was too small at any time of the last seven days, and its busiest moments."""
    try:
        with open(os.open(DATA / STRAIN, os.O_RDONLY | os.O_NOFOLLOW), "rb") as file:
            # Seven days are about 100 KB.
            file.seek(max(0, os.fstat(file.fileno()).st_size - 200_000))
            lines = file.read().decode(errors="replace").splitlines()
    except OSError:
        lines = []
    rows, oldest = [], time.time() / 60 - 7 * 1440
    for line in lines:
        try:
            minute, used, all_, swap, cpu, taken, work, rounds, zones, players_ = map(float, line.split(","))
        except ValueError:
            continue
        if minute >= oldest and all_ > 0:
            rows.append(dict(at=int(minute), memory=used / all_ * 100, all=all_, swap=swap, cpu=cpu, taken=taken, round=work * 3, rounds=rounds, zones=int(zones), players=int(players_)))
    # The time before a change of the machine says nothing about this one.
    rows = [r for r in rows if abs(r["all"] - rows[-1]["all"]) < rows[-1]["all"] * .05]
    peak = lambda key, among: (lambda r: dict(at=r["at"], value=round(r[key]), zones=r["zones"], players=r["players"]))(max(among, key=lambda r: r[key]))
    tight, before = {}, None
    full, slow, taken, long_ = [], [], [], []
    allowed, hours = allowance(), []
    for r in rows:
        next_to = before if before and r["at"] - before["at"] <= 5 else None
        if r["memory"] > 85 or next_to and r["memory"] > 70 and r["swap"] - next_to["swap"] > 32:
            full.append(r)
        # One slow stretch of five minutes may be a zone that wakes.
        if next_to and all(x["round"] > 50 or x["rounds"] < 25 for x in (r, next_to)):
            slow.append(r)
        if next_to and min(r["taken"], next_to["taken"]) > 10:
            taken.append(r)
        hours = [x for x in hours if x["at"] > r["at"] - 180] + [r]
        if allowed < 100 and len(hours) >= 34 and sum(x["cpu"] + x["taken"] for x in hours) / len(hours) > allowed:
            long_.append(r)
        before = r
    if full:
        tight["memory"] = peak("memory", full)
    if slow:
        tight["processor"] = peak("round", slow)
    if taken or long_:
        tight["allowance"] = peak("cpu", taken or long_)
    if disk > .85:
        tight["disk"] = dict(value=round(disk * 100))
    return dict(tight=tight, memory=peak("memory", rows) if rows else None, processor=peak("round", rows) if rows else None)


def watch():
    """Every five minutes. Amazon mails the host when this turns to 1. The disk is not a matter of the machine's size."""
    tight = machine()["strain"]["tight"]
    aws("cloudwatch", "put-metric-data", "--region", "us-east-2", "--namespace", "EverQuest", "--metric-name", "NeedsBigger", *(["--dimensions", f"Server={setting('SERVER')}"] if setting("SERVER") else []), "--value", "1" if tight.keys() - {"disk"} else "0")


def discreet(state):
    """Amazon keeps what this program answers for 30 days, and private tells are to be gone when their player says so."""
    for petition in (state.get("staff") or {}).get("petitions") or []:
        petition["opened"] = None
    return state


def look(data):
    cursor = data.get("cursor") or ""
    if not re.fullmatch(r"[A-Za-z0-9=;_-]{0,300}", cursor):
        raise Problem("That is not a place in the log.")
    lines, cursor = log(cursor)
    answer = dict(service=sh("systemctl", "is-active", UNIT, check=False), version=current(), builds=builds(), machine=machine(), log=lines, cursor=cursor,
                  job=json.loads(JOB.read_text()) if JOB.exists() else None, now=now().isoformat(), backups=[dict(name=p.name, size=p.stat().st_size) for p in backups()])
    if answer["service"] == "active":
        try:
            answer["panel"] = json.loads(ask("/panel", wait=5))
            answer["state"] = discreet(json.loads(ask("/state", wait=5)))
        except (Problem, ValueError):
            pass
    return answer


def history(data):
    """How many played: every five minutes for a week at most, else the hours. The page puts them into days, because it knows the host's clock."""
    days = data.get("days")
    if days not in (1, 7, 30, 90, 365):
        raise Problem("There is no such time.")
    oldest = int(time.time()) // 60 - days * 1440
    try:
        # Never through a link that the game could have laid.
        with open(os.open(DATA / COUNTS, os.O_RDONLY | os.O_NOFOLLOW), encoding="utf-8", errors="replace") as file:
            rows = [line.rstrip("\n").split(",") for line in file]
    except OSError:
        rows = []
    counts, who, first, record = {}, [], None, None
    for row in rows:
        try:
            kind, minute = row[0], int(row[1])
            if kind == "C":
                most, mean = int(row[2]), float(row[3])
                first = first or minute
                if most and (not record or most > record[1]):
                    record = [minute, most]
                if minute >= oldest:
                    slot = counts.setdefault(minute if days <= 7 else minute // 60 * 60, [0, 0.0, 0])
                    counts[minute if days <= 7 else minute // 60 * 60] = [max(slot[0], most), slot[1] + mean, slot[2] + 1]
            elif kind == "W" and minute >= oldest - 60:
                who.append([minute, row[2].split(" ")])
        except (ValueError, IndexError):
            continue
    # Short numbers in the place of the marks, which would fill the answer.
    numbers = {}
    who = [[minute, [numbers.setdefault(w, len(numbers)) for w in all_]] for minute, all_ in who]
    return dict(step=5 if days <= 7 else 60, first=first, record=record, counts=[[m, c[0], round(c[1] / c[2], 2), c[2]] for m, c in sorted(counts.items())], who=who)


PAGES = re.compile(r"/(state|report/\d{1,9})")
CHOICES = re.compile(r"/(open|killing|teams|items|cheating|dismiss|warn|kick|undo|ban|recovery\d|password|staff|petition)")


def page(data):
    path, body = str(data.get("path", "")), data.get("body")
    if body is None and PAGES.fullmatch(path):
        text = ask(path)
        return dict(text=text) if path != "/state" else dict(state=discreet(json.loads(text)))
    if body is None or not CHOICES.fullmatch(path):
        raise Problem("There is nothing here.")
    if path == "/petition" and str(body).split()[1:2] == ["tells"]:
        raise Problem("Private tells can only be opened in the game, by a game master, so that no copy of them stays anywhere.")
    return dict(state=discreet(json.loads(ask(path, body))))


def command(data):
    line = str(data.get("line", "")).strip()
    word = line.lstrip("/").split(" ")[0].lower()
    if word in ("stop", "exit", "quit", "setup"):
        raise Problem("Use the buttons on the page Server for that.")
    if word == "backup":
        return begin("backup", {})
    return dict(said=tell(line))


def character(data):
    """One character as a backup has it. The server does the rest while it runs."""
    number, account = str(data.get("id", "")), str(data.get("account", ""))
    if not re.fullmatch(r"[0-9a-f]{32}", number) or not re.fullmatch(r"[A-Za-z0-9]{3,20}", account):
        raise Problem("That is not a character.")
    with zipfile.ZipFile(chosen(data.get("name"))) as old:
        file = f"characters/{number}.json"
        if file not in old.namelist():
            raise Problem("The character is not in that backup.")
        text = old.read(file)
    if not is_on():
        raise Problem("The server has to run for this.")
    as_game("_lay", number, input=text)
    return dict(said=tell(f"putback {number} {account}"))


def cancel():
    now_ = json.loads(JOB.read_text()) if JOB.exists() else {}
    if now_.get("phase") != "waiting":
        raise Problem("It is too late to call that off.")
    sh("systemctl", "stop", "eq-job", check=False)
    note(phase="done", ok=False, text="Called off.")
    tell("broadcast The restart is called off. You can go on playing.")
    return dict(job=json.loads(JOB.read_text()))


def pack_words(value):
    return base64.b64encode(json.dumps(value).encode()).decode()


def send(answer):
    text = base64.b64encode(zlib.compress(json.dumps(answer).encode(), 9)).decode()
    if len(text) <= MOST:
        print(text)
        return
    RUN.mkdir(parents=True, exist_ok=True)
    for old in RUN.glob("part-*"):
        if time.time() - old.stat().st_mtime > 120:
            old.unlink(missing_ok=True)
    number = os.urandom(8).hex()
    (RUN / f"part-{number}").write_text(text)
    print(f"parts {number} {-(-len(text) // MOST)}")


def part(data):
    number, which = str(data.get("id", "")), int(data.get("n", 0))
    file = RUN / f"part-{number}"
    if not re.fullmatch(r"[0-9a-f]{16}", number) or not file.exists():
        raise Problem("That answer is gone. Try again.")
    print(file.read_text()[which * MOST:(which + 1) * MOST])


def main():
    verb = sys.argv[1] if len(sys.argv) > 1 else ""
    inner = {"_pack": pack, "_put_back": put_back, "_wipe": lambda: wipe(sys.argv[2]), "_lay": lay}
    if verb in inner:
        return inner[verb]()
    os.umask(0o077 if verb != "_job" else 0o022)
    if verb == "hourly":
        RUN.mkdir(parents=True, exist_ok=True)
        with open(LOCK, "w") as lock:
            try:
                fcntl.flock(lock, fcntl.LOCK_EX | fcntl.LOCK_NB)
            except BlockingIOError:
                return print("Something else is going on, which makes a backup of its own.")
            return print(back_up()) if is_on() else None
    if verb == "watch":
        return watch()
    data = json.loads(base64.b64decode(sys.argv[2])) if len(sys.argv) > 2 and sys.argv[2] else {}
    if verb == "_job":
        return run_job(data)
    if verb == "part":
        return part(data)
    verbs = dict(look=look, login=login, history=history, page=page, command=command, character=character, people=lambda d: dict(people=people(d.get("name"))), cancel=lambda d: cancel())
    try:
        if verb in verbs:
            answer = verbs[verb](data)
        elif verb in ("start", "stop", "restart", "reboot", "backup", "restore", "reset", "update"):
            answer = begin(verb, data)
        else:
            raise Problem("There is no such order.")
    except Problem as problem:
        answer = dict(error=str(problem))
    send(answer)


main()
