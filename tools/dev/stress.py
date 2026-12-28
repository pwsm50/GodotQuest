#!/usr/bin/env python3
"""Stress test of the online server: a real server and several real games that play at random for as long as wanted.

Every round ends with a rest. The server is stopped, and what it kept is compared with what each game had. Some items, the
tokens, are only ever handed on, so their number must stay the same. In between, the server or a game is killed now and then,
as when the power fails. Things on the ground
are gone after half an hour, so keep a round shorter than that. Without EverQuest files it runs in the zones of make_stand_in_zones.py.
Usage: python3 tools/dev/stress.py --godot <godot> --assets <dir> --cache <dir> --zones butcher,gfaydark --out <dir>
           [--players 5] [--minutes 60] [--round 10] [--kill none|server|game|both] [--net 60,2]
"""
import argparse
import collections
import json
import os
import heapq
import queue
import random
import re
import select
import shutil
import signal
import socket
import subprocess
import sys
import threading
import time
from pathlib import Path

NAMES = ["Aldan", "Brisa", "Corin", "Delva", "Edrin", "Fenna", "Garth", "Hilda", "Ivor", "Junia"]
PROJECT = Path(__file__).resolve().parents[2]


def now():
    return time.strftime("%H:%M:%S")


class Relay(threading.Thread):
    """A poor internet connection between the games and the server: every packet takes a while, and some never arrive."""

    def __init__(self, to, delay_ms, loss_percent):
        super().__init__(daemon=True)
        self.to, self.delay, self.loss = ("127.0.0.1", to), delay_ms / 1000, loss_percent / 100
        self.door = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        self.door.bind(("127.0.0.1", 0))
        self.port = self.door.getsockname()[1]
        self.start()

    def run(self):
        ways, homes, waiting, order = {}, {}, [], 0
        while True:
            pause = max(0, waiting[0][0] - time.time()) if waiting else 1
            for sock in select.select([self.door, *homes], [], [], pause)[0]:
                try:
                    data, sender = sock.recvfrom(65536)
                except OSError:  # The server is not there right now.
                    continue
                if sock is self.door:
                    if sender not in ways:
                        ways[sender] = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
                        homes[ways[sender]] = sender
                    out, target = ways[sender], self.to
                else:
                    out, target = self.door, homes[sock]
                if random.random() >= self.loss:
                    order += 1
                    heapq.heappush(waiting, (time.time() + self.delay * random.uniform(.8, 1.4), order, out, target, data))
            while waiting and waiting[0][0] <= time.time():
                _, _, out, target, data = heapq.heappop(waiting)
                try:
                    out.sendto(data, target)
                except OSError:
                    pass


class Program:
    def __init__(self, words, env, log):
        self.log, self.lines, self.seen = open(log, "a", encoding="utf-8"), queue.Queue(), []
        self.process = subprocess.Popen(words, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, env=env, text=True, encoding="utf-8", errors="replace")
        self.reader = threading.Thread(target=self.read, daemon=True)
        self.reader.start()

    def read(self):
        for line in self.process.stdout:
            self.log.write(line)
            self.log.flush()
            self.seen.append(line.rstrip())

    def tell(self, line):
        self.process.stdin.write(line + "\n")
        self.process.stdin.flush()

    def wait_for(self, text, seconds, since=0):
        end = time.time() + seconds
        while time.time() < end:
            for line in self.seen[since:]:
                if text in line:
                    return line
            if self.process.poll() is not None:
                break
            time.sleep(.1)
        return None

    @property
    def alive(self):
        return self.process.poll() is None

    def memory(self):
        try:
            return int(re.search(r"VmRSS:\s+(\d+)", Path(f"/proc/{self.process.pid}/status").read_text()).group(1)) // 1024
        except (OSError, AttributeError):
            return 0

    def seconds(self):
        try:
            parts = Path(f"/proc/{self.process.pid}/stat").read_text().rsplit(")", 1)[1].split()
            return (int(parts[11]) + int(parts[12])) / os.sysconf("SC_CLK_TCK")
        except OSError:
            return 0


class Test:
    def __init__(self, args):
        self.args, self.out = args, Path(args.out).resolve()
        shutil.rmtree(self.out, ignore_errors=True)
        self.out.mkdir(parents=True)
        self.files = self.out / "server"
        with socket.socket(socket.AF_INET, socket.SOCK_DGRAM) as probe:
            probe.bind(("127.0.0.1", 0))
            self.port = probe.getsockname()[1]
        self.door = Relay(self.port, *map(float, args.net.split(","))).port if args.net else self.port
        self.names, self.games, self.server, self.code = NAMES[:args.players], {}, None, ""
        self.tokens, self.expected, self.problems = None, None, 0
        self.load = open(self.out / "load.csv", "w")
        self.load.write("minute,memory,cpu_percent,players_connected,longest_ms,round_ms,objects_mb,nodes\n")
        self.began = time.time()

    def say(self, text, bad=False):
        self.problems += bad
        line = f"{now()} {'PROBLEM ' if bad else ''}{text}"
        print(line, flush=True)
        with open(self.out / "summary.txt", "a") as f:
            f.write(line + "\n")

    def env(self, **more):
        env = {k: v for k, v in os.environ.items() if not k.startswith("CAMP_CHECK_")}
        env.update(more)
        return env

    def godot(self, name):
        return [self.args.godot, "--headless", "--audio-driver", "Dummy", "--log-file", str(self.out / f"{name}.engine.log"), "--path", str(PROJECT), "--"]

    def start_server(self):
        self.server = Program(self.godot("server") + ["--server", "--server-data", str(self.files), "--port", str(self.port), "--cache", self.args.cache, "--assets", self.args.assets],
            self.env(CAMPCHECK_USER_FOLDER=str(self.out / "server-user"), CAMP_CHECK_LOCAL_SERVER="1"), self.out / "server.log")
        line = self.server.wait_for("Server code:", 60)
        if not line:
            raise SystemExit("The server did not start.")
        self.code = line.split(":", 1)[1].strip()

    def start_game(self, name):
        folder = self.out / name
        folder.mkdir(exist_ok=True)
        for order in ("pause", "quit", "report.json"):
            (folder / order).unlink(missing_ok=True)
        self.games[name] = Program(self.godot(name) + ["--self-test", "--cache", self.args.cache, "--assets", self.args.assets],
            self.env(CAMP_CHECK_STRESS=f"{name};{folder};{self.door};{self.code};{self.args.zones}", CAMPCHECK_USER_FOLDER=str(self.out / (name + "-user"))), self.out / f"{name}.log")

    def order(self, what, on=True):
        for name in self.names:
            path = self.out / name / what
            if on:
                path.write_text("")
            else:
                path.unlink(missing_ok=True)

    # ---- watching

    def measure(self, seconds):
        before, at, since = self.server.seconds(), time.time(), len(self.server.seen)
        self.server.tell("load")
        line = self.server.wait_for("Load:", 10, since)
        if not line:
            if self.server.alive:
                self.say("The server did not answer for 10 seconds", bad=True)
            return
        found = {k: re.search(p, line) for k, p in dict(longest=r"([\d.]+) ms the longest", round=r"([\d.]+) ms each", objects=r"\((\d+) MB", nodes=r"(\d+) nodes", guests=r"(\d+) connections").items()}
        get = lambda k: found[k].group(1) if found[k] else ""
        cpu = 100 * (before - self.last[0]) / max(1, at - self.last[1]) if self.last else 0
        self.last = (before, at)
        self.load.write(f"{(at - self.began) / 60:.1f},{self.server.memory()},{cpu:.1f},{get('guests')},{get('longest')},{get('round')},{get('objects')},{get('nodes')}\n")
        self.load.flush()

    last = None

    def play(self, seconds):
        end, next_look = time.time() + seconds, time.time() + min(60, seconds)
        while time.time() < end:
            time.sleep(1)
            if not self.server.alive:
                self.say(f"The server ended by itself with {self.server.process.returncode}", bad=True)
                self.start_server()
            for name, game in list(self.games.items()):
                if not game.alive:
                    self.say(f"The game of {name} ended by itself with {game.process.returncode}", bad=True)
                    self.start_game(name)
            if time.time() >= next_look:
                next_look += 60
                self.measure(60)

    # ---- comparing

    def count(self, thing, into):
        """Tokens anywhere in a save. An item is an object with Id and Count, or only its id."""
        if isinstance(thing, dict):
            own = thing.get("Id") if isinstance(thing.get("Id"), str) else None
            if own in self.tokens:
                into[own] += thing.get("Count", 1)
            for key, value in thing.items():
                # Bag lists the same things as Pack once more, for older versions of the game.
                if key not in ("Id", "Bag"):
                    self.count(value, into)
        elif isinstance(thing, list):
            for value in thing:
                self.count(value, into)
        elif isinstance(thing, str) and thing in self.tokens:
            into[thing] += 1

    def find_tokens(self):
        for line in self.games[self.names[0]].seen:
            if "STRESS tokens " in line:
                return line.split("STRESS tokens ", 1)[1].split()
        return None

    def check(self, killed):
        self.tokens = self.tokens or self.find_tokens() or []
        self.order("pause")
        end = time.time() + 150
        while time.time() < end and not all((self.out / n / "report.json").exists() for n in self.names):
            time.sleep(.5)
        missing = [n for n in self.names if not (self.out / n / "report.json").exists()]
        if missing:
            self.say(f"No report from {', '.join(missing)} in 150 seconds", bad=True)
        time.sleep(1)
        self.measure(0)
        self.last = None
        before = time.time()
        self.server.tell("stop")
        try:
            code = self.server.process.wait(40)
            if code != 0:
                self.say(f"The server stopped with {code}", bad=True)
        except subprocess.TimeoutExpired:
            self.say("The server did not stop within 40 seconds", bad=True)
            self.server.process.kill()
            self.server.process.wait()
        took = time.time() - before
        saves = {}
        for path in sorted(self.files.rglob("*.json")):
            try:
                saves[path] = json.loads(path.read_text(encoding="utf-8"))
            except ValueError as ex:
                self.say(f"{path.relative_to(self.out)} is damaged: {ex}", bad=True)
        people = {s["Draft"]["Name"]: s for p, s in saves.items() if p.parent.name == "characters"}
        settled = {p.stem: s.get("Settled", 0) for p, s in saves.items() if p.parent.name == "characters"}
        for path, save in saves.items():
            if path.parent.name == "ledgers" and (late := [d["Number"] for d in save["Dues"] if d["Number"] > settled.get(path.stem, 0)]):
                self.say(f"The server still owes {path.stem} {len(late)} things after a rest", bad=True)
        total = collections.Counter({t: 0 for t in self.tokens})
        where = {}
        for path, save in saves.items():
            if path.parent.name not in ("characters", "zones"):
                continue
            mine = collections.Counter()
            self.count(save, mine)
            total += mine
            if mine:
                where[save["Draft"]["Name"] if path.parent.name == "characters" else path.stem] = sum(mine.values())
        for name in self.names:
            if name in missing:
                continue
            if name not in people:
                self.say(f"The server has no character {name}", bad=True)
                continue
            had = json.loads(json.loads((self.out / name / "report.json").read_text(encoding="utf-8"))["Character"])
            for corpse in (had.get("Corpses") or []) + (people[name].get("Corpses") or []):
                corpse.pop("Age", None)
            for part in ("Pack", "Gear", "Bank", "Corpses", "Level", "Xp", "Copper", "Factions", "Abilities"):
                if had.get(part) != people[name].get(part):
                    self.say(f"{name}: {part} on the server is not what the game had\n   game   {json.dumps(had.get(part))[:600]}\n   server {json.dumps(people[name].get(part))[:600]}", bad=True)
        sums = sum(total.values())
        if self.expected is None:
            self.expected = {t: 2 * len(self.names) for t in self.tokens}
        change = {t: total[t] - n for t, n in self.expected.items() if total[t] != n}
        text = f"round over: {sums} tokens of {sum(self.expected.values())} ({where}), {len(people)} characters, stopped in {took:.0f} s"
        if change:
            self.say(text + f", CHANGED {change}" + (f" after a kill of {killed}" if killed else ""), bad=True)
            keep = self.out / f"kept-{int(time.time() - self.began)}"
            shutil.copytree(self.files, keep, ignore=shutil.ignore_patterns("backups", "world"))
            self.expected = dict(total)
        else:
            self.say(text)

    def run(self):
        self.say(f"{len(self.names)} players for {self.args.minutes} minutes in {self.args.zones}, port {self.port}")
        self.start_server()
        for name in self.names:
            self.start_game(name)
            time.sleep(2)
        end, turn = self.began + self.args.minutes * 60, 0
        try:
            while time.time() < end:
                part, killed = self.args.round * 60, None
                kinds = {"none": [], "server": ["server"], "game": ["game"], "both": ["server", "game"]}[self.args.kill]
                # The first round, and every second one after it, is an ordinary evening.
                if kinds and turn % 2 == 1:
                    killed = kinds[turn // 2 % len(kinds)]
                    self.play(part * .6)
                    if killed == "server":
                        self.server.process.send_signal(signal.SIGKILL)
                        self.server.process.wait()
                        time.sleep(3)
                        self.start_server()
                        self.last = None
                    else:
                        victim = self.names[turn // 2 % len(self.names)]
                        self.games[victim].process.kill()
                        self.games[victim].process.wait()
                        time.sleep(3)
                        self.start_game(victim)
                        killed = victim
                    self.play(part * .4)
                else:
                    self.play(part)
                self.check(killed)
                turn += 1
                self.order("pause", False)
                if time.time() < end:
                    self.start_server()
        finally:
            self.order("quit")
            if self.server.alive:
                self.server.process.kill()
            time.sleep(3)
            for game in self.games.values():
                if game.alive:
                    game.process.kill()
        self.errors()
        self.suspicions()
        self.say(f"{self.problems} problems. Everything is in {self.out}")
        return 1 if self.problems else 0

    def suspicions(self):
        """Nobody here cheats, so the server should not say so. At first the players give themselves levels and tokens, and they jump from creature to creature all the time."""
        start = time.strftime("%Y-%m-%d %H:%M:%S", time.gmtime(self.began + 150))
        for path in sorted((self.files / "reports").glob("*/case.json")):
            case = json.loads(path.read_text(encoding="utf-8"))
            for finding in case["Findings"]:
                if finding[:19] > start and "minutes that something had moved the player" not in finding:
                    self.say(f"{case['Character']} is suspected ({case['Kind']}, {case['Grade']}): {finding}", bad=True)

    def errors(self):
        """The same complaint only once, with how often it came."""
        for path in sorted(self.out.glob("*.log")):
            if path.name.endswith(".engine.log"):
                continue
            kinds = collections.Counter()
            for line in open(path, encoding="utf-8", errors="replace"):
                if not re.search(r"leaked at exit|matches '|has no model|were leaked|Leaked instance", line) and re.search(r"ERROR|Exception|TROUBLE|WARNING|stood still|had to stop|refused|made no sense|could not", line):
                    kinds[re.sub(r"\d+", "#", line.strip())[:260]] += 1
            for text, times in kinds.most_common(25):
                self.say(f"{path.name} {times}x {text}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--godot", required=True)
    parser.add_argument("--assets", required=True)
    parser.add_argument("--cache", required=True)
    parser.add_argument("--zones", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--players", type=int, default=5)
    parser.add_argument("--minutes", type=float, default=60)
    parser.add_argument("--round", type=float, default=10)
    parser.add_argument("--net", help="a poor connection: milliseconds each way and percent of packets lost, as in 60,2")
    parser.add_argument("--kill", choices=["none", "server", "game", "both"], default="none")
    args = parser.parse_args()
    args.assets, args.cache = str(Path(args.assets).resolve()), str(Path(args.cache).resolve())
    sys.exit(Test(args).run())
