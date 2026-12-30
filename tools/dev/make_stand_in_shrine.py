#!/usr/bin/env python3
"""Writes made-up models of the shrine in the Eastern Wastes and of the shell over the Sleeper, for tests without EverQuest.

They have the names, pictures and about the shape of EverQuest's, in archives that Scripts/World/EqObjectModels.cs reads. Nothing in them
comes from EverQuest: shapes are guessed from what the game shows. docs/reference/sleepers-tomb.md.
Usage: python3 tools/dev/make_stand_in_shrine.py <out-dir>
Then name <out-dir> as "source" in the manifest.json of the test's asset folder. global_chr.s3d there is empty.
"""
import math
import random
import struct
import sys
import zlib
from pathlib import Path

KEY = bytes([0x95, 0x3A, 0xC5, 0x2A, 0x95, 0x7A, 0x95, 0x6A])


def coded(b):
    return bytes(c ^ KEY[i % 8] for i, c in enumerate(b))


def packed(data):
    out = b""
    for i in range(0, len(data), 8192):
        z = zlib.compress(data[i:i + 8192])
        out += struct.pack("<II", len(z), len(data[i:i + 8192])) + z
    return out


def archive(files):
    body = b"\0" * 12
    rows = []
    for i, (_, data) in enumerate(files):
        rows.append((i + 1, len(body), len(data)))
        body += packed(data)
    names = struct.pack("<I", len(files)) + b"".join(struct.pack("<I", len(n) + 1) + n.encode() + b"\0" for n, _ in files)
    rows.append((0x61580AC9, len(body), len(names)))
    body += packed(names)
    start = len(body)
    body += struct.pack("<I", len(rows)) + b"".join(struct.pack("<III", *r) for r in rows)
    return struct.pack("<I", start) + b"PFS " + struct.pack("<I", 0x20000) + body[12:]


def bmp(size, pixel):
    rows = b""
    for y in range(size - 1, -1, -1):
        for x in range(size):
            r, g, b = (max(0, min(255, int(v))) for v in pixel(x, y))
            rows += bytes((b, g, r))
    return b"BM" + struct.pack("<IHHI", 54 + len(rows), 0, 0, 54) + struct.pack("<IiiHHIIiiII", 40, size, size, 1, 24, 0, len(rows), 2835, 2835, 0, 0) + rows


class Wld:
    def __init__(self):
        self.frags, self.names = [], b"\0"

    def name(self, text):
        at = len(self.names)
        self.names += text.encode() + b"\0"
        return -at

    def add(self, kind, data, name=0):
        self.frags.append((kind, struct.pack("<i", name) + data))
        return len(self.frags)

    def material(self, picture, kind):
        text = picture.encode() + b"\0"
        text = coded(text + b"\0" * (-(len(text) + 2) % 4))
        b = self.add(0x03, struct.pack("<ih", 0, len(text)) + text)
        i = self.add(0x04, struct.pack("<iii", 0, 1, b))
        r = self.add(0x05, struct.pack("<ii", i, 0))
        return self.add(0x30, struct.pack("<ii12si", 2, kind - (1 << 31) if kind else 0, b"\0" * 12, r))

    def model(self, name, parts):
        """parts: (material, [(x, y, z)], [(u, v)], [(a, b, c)], solid)"""
        mats = self.add(0x31, struct.pack("<ii", 0, len(parts)) + b"".join(struct.pack("<i", p[0]) for p in parts))
        points, uvs, normals, faces, groups = [], [], [], [], []
        for m, (_, ps, us, ts, solid) in enumerate(parts):
            first = len(points)
            points += ps
            uvs += us
            ways = [[0.0, 0.0, 0.0] for _ in ps]
            for t in ts:
                a, b, c = (ps[i] for i in t)
                u, v = [b[k] - a[k] for k in range(3)], [c[k] - a[k] for k in range(3)]
                n = (u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0])
                for i in t:
                    for k in range(3):
                        ways[i][k] += n[k]
                faces.append((0 if solid else 0x10, *(i + first for i in t)))
            for w in ways:
                size = math.sqrt(sum(c * c for c in w)) or 1
                normals.append([round(c / size * 127) for c in w])
            groups.append((len(ts), m))
        shift = 6
        d = struct.pack("<ii12s3f40s", 0, mats, b"\0" * 12, 0, 0, 0, b"\0" * 40)
        d += struct.pack("<7hih", len(points), len(uvs), len(normals), 0, len(faces), 0, len(groups), 0, shift)
        d += b"".join(struct.pack("<3h", *(round(c * (1 << shift)) for c in p)) for p in points)
        d += b"".join(struct.pack("<2h", *(round(c * 256) for c in u)) for u in uvs)
        d += b"".join(struct.pack("<3b", *n) for n in normals)
        d += b"".join(struct.pack("<h3H", *f) for f in faces)
        d += b"".join(struct.pack("<2H", *g) for g in groups)
        mesh = self.add(0x36, d)
        link = self.add(0x2D, struct.pack("<ii", mesh, 0))
        self.add(0x14, struct.pack("<iiiii", 0, 0, 0, 1, 0) + struct.pack("<i", link), self.name(name + "_ACTORDEF"))

    def bytes(self):
        names = coded(self.names + b"\0" * (-len(self.names) % 4))
        out = struct.pack("<7I", 0x54503D02, 0x00015500, len(self.frags), 0, 0, len(names), 0) + names
        for kind, data in self.frags:
            data += b"\0" * (-len(data) % 4)
            out += struct.pack("<II", len(data), kind) + data
        return out


def ball(middle, reach, around, rows, low=-1.0):
    points, uvs, faces = [], [], []
    for r in range(rows + 1):
        h = math.asin(low) + (math.pi / 2 - math.asin(low)) * r / rows
        for a in range(around + 1):
            t = a * math.tau / around
            points.append((middle[0] + reach * math.cos(t) * math.cos(h), middle[1] + reach * math.sin(t) * math.cos(h), middle[2] + reach * math.sin(h)))
            uvs.append((a * 4 / around, r * 2 / rows))
            if r < rows and a < around:
                i = r * (around + 1) + a
                faces += [(i, i + 1, i + around + 1), (i + 1, i + around + 2, i + around + 1)]
    return points, uvs, faces


def main():
    out = Path(sys.argv[1])
    out.mkdir(parents=True, exist_ok=True)
    dice = random.Random(4)
    spots = [[dice.random() for _ in range(16)] for _ in range(16)]

    def lump(x, y, step):
        x, y = x / step, y / step
        i, j, u, v = int(x), int(y), x % 1, y % 1
        at = lambda a, b: spots[a % 16][b % 16]
        return (at(i, j) * (1 - u) + at(i + 1, j) * u) * (1 - v) + (at(i, j + 1) * (1 - u) + at(i + 1, j + 1) * u) * v

    def stone(x, y):
        n = 60 + 70 * abs(math.sin(y * .35 + lump(x, y, 8) * 7)) * lump(x, y, 4)
        return n * 1.05, n * .95, n * .9

    def vein(x, y):
        n = max(0.0, 1 - abs(lump(x, y, 8) - lump(y, x, 8)) * 6)
        return 40 + 150 * n, 60 + 180 * n, 160 + 95 * n

    band = lambda x, y: (30, 70, 220) if y % 32 in range(12, 20) else (0, 0, 0)

    # Six ribs that lean in to the orb, all in EverQuest's units with Z up.
    w = Wld()
    ribs, stripes = ([], [], []), ([], [], [])
    rows = 10

    def reach(h):
        return 34 - 25 * h ** 1.5, 9.5 - 5.5 * h

    for r in range(6):
        t = r * math.tau / 6 + .2
        for k, (points, uvs, faces) in enumerate((ribs, stripes)):
            for s in range(rows if k else 1):
                heights = [s / rows + .03, s / rows + .045] if k else [i / rows for i in range(rows + 1)]
                first = len(points)
                for h in heights:
                    far, half = reach(h)
                    far, half = far + .12 * k, half + .1 * k
                    for u, (side, deep) in enumerate(((-1, -4), (-1, 0), (1, 0), (1, -4))):
                        x, y = far + deep, side * half
                        points.append((x * math.cos(t) - y * math.sin(t), x * math.sin(t) + y * math.cos(t), h * 32))
                        uvs.append((u * .5, h * 4))
                for i in range(len(heights) - 1):
                    for u in range(4):
                        a, b = first + i * 4 + u, first + i * 4 + (u + 1) % 4
                        faces += [(a, b, a + 4), (b, b + 4, a + 4)]
    orb = ball((0, 0, 44), 13, 12, 8)
    w.model("SHRINEGLOBE202", [
        (w.material("portglobbase.bmp", 1), *ribs, True), (w.material("portgloblight.bmp", 0x17), *stripes, False),
        (w.material("portglobshine01.bmp", 0x05), *orb, True), (w.material("portglobshine01a.bmp", 0x05), *ball((0, 0, 44), 13.2, 12, 8), False)])
    pictures = [("portglobbase.bmp", bmp(64, stone)), ("portgloblight.bmp", bmp(64, band)), ("portglobshine01.bmp", bmp(64, vein)), ("portglobshine01a.bmp", bmp(64, vein))]
    (out / "eastwastes_obj.s3d").write_bytes(archive([("eastwastes_obj.wld", w.bytes()), *pictures]))

    w = Wld()
    w.model("SLFF200", [(w.material("veliumshine01.bmp", 0x09), *ball((0, 0, 20), 140, 16, 6, -.14), False)])
    (out / "sleeper_obj.s3d").write_bytes(archive([("sleeper_obj.wld", w.bytes()), ("veliumshine01.bmp", bmp(64, vein))]))
    (out / "global_chr.s3d").write_bytes(archive([("empty.txt", b"-")]))
    print(f"stand-in shrine written to {out}")


if __name__ == "__main__":
    main()
