#!/usr/bin/env python3
"""Generate a synthetic EQ-asset-layout fixture for Phase 0 converter/headless tests.

Nothing here comes from EverQuest. It writes a small zone glTF + collision OBJ + PNG textures and a
skinned, animated humanoid mob glTF under the same manifest layout tools/EqExtractor uses:
  <out>/manifest.json                    races
  <out>/world/world-manifest.json        zones + mobs
  <out>/world/testzone.gltf|.bin         synthetic hilly zone, two materials, props node transform
  <out>/world/testzone_col.obj           terrain collision
  <out>/world/models/hum.gltf|.bin       skinned humanoid with an "Idle" animation
Usage: python3 tools/dev/make_test_fixture.py <out-dir>
"""
import json
import math
import os
import struct
import sys
import zlib
from pathlib import Path


def png_bytes(w, h, rows, color_type=6):
    assert len(rows) == h and all(len(r) == w * (4 if color_type == 6 else 3) for r in rows)

    def chunk(tag, data):
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag + data) & 0xFFFFFFFF)

    raw = b"".join(b"\x00" + bytes(r) for r in rows)
    ihdr = struct.pack(">IIBBBBB", w, h, 8, color_type, 0, 0, 0)
    return b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", ihdr) + chunk(b"IDAT", zlib.compress(raw, 6)) + chunk(b"IEND", b"")


def write_grass_png(path, size=64):
    rows = []
    for y in range(size):
        row = bytearray()
        for x in range(size):
            n = ((x * 37 + y * 91) ^ (x * 13)) & 31
            stripe = 12 if (x // 8 + y // 8) % 2 == 0 else 0
            row += bytes((44 + n + stripe, 118 + n, 42 + n // 2, 255))
        rows.append(row)
    path.write_bytes(png_bytes(size, size, rows, 6))


def write_stone_png(path, size=64):
    rows = []
    for y in range(size):
        row = bytearray()
        for x in range(size):
            n = ((x * 17 + y * 53) ^ (x * y)) & 23
            mortar = 38 if (y % 16 < 2 or (x + (y // 16) * 8) % 32 < 2) else 0
            v = 142 + n - mortar
            row += bytes((v, v - 4, v - 12))
        rows.append(row)
    path.write_bytes(png_bytes(size, size, rows, 2))


def write_mob_png(path, size=64):
    rows = []
    for y in range(size):
        row = bytearray()
        for x in range(size):
            if y < 16:
                r, g, b = 226, 178, 138  # skin / face band
                if 22 <= x <= 26 or 38 <= x <= 42:
                    r, g, b = 32, 28, 30
            elif y < 38:
                r, g, b = 42, 84, 148  # tunic
                if (x + y) % 8 < 2:
                    r, g, b = 178, 142, 62
            elif y < 52:
                r, g, b = 96, 68, 48  # trousers
            else:
                r, g, b = 54, 42, 34  # boots
            row += bytes((r, g, b, 255))
        rows.append(row)
    path.write_bytes(png_bytes(size, size, rows, 6))


def pack_float(seq):
    return struct.pack("<%df" % len(seq), *seq)


def pack_uint(seq):
    return struct.pack("<%dI" % len(seq), *seq)


class GltfBuilder:
    def __init__(self):
        self.bin = bytearray()
        self.buffer_views = []
        self.accessors = []

    def add_view(self, data, target=None):
        while len(self.bin) % 4:
            self.bin.append(0)
        offset = len(self.bin)
        self.bin += data
        view = {"buffer": 0, "byteOffset": offset, "byteLength": len(data)}
        if target is not None:
            view["target"] = target
        self.buffer_views.append(view)
        return len(self.buffer_views) - 1

    def add_accessor(self, view, component_type, count, kind, minmax=None, normalized=False):
        acc = {"bufferView": view, "componentType": component_type, "count": count, "type": kind}
        if minmax:
            acc["min"], acc["max"] = minmax
        if normalized:
            acc["normalized"] = True
        self.accessors.append(acc)
        return len(self.accessors) - 1


def build_zone(zdir):
    zdir.mkdir(parents=True, exist_ok=True)
    textures = zdir / "Textures"
    textures.mkdir(exist_ok=True)
    write_grass_png(textures / "grass.png")
    write_stone_png(textures / "stone.png")
    # Equal materials with equal pictures become one, so the fire needs a picture of its own.
    (textures / "fire1.png").write_bytes(png_bytes(8, 8, [bytes((255, 40 + 24 * y, 0, 255)) * 8 for y in range(8)]))

    n = 80
    half = 350.0  # raw EQ units; humanoid height is ~5.93 units so scale is ~0.304 m/unit
    step = (2 * half) / n

    def height(x, z):
        r = math.hypot(x, z)
        open_plain = 1.0 - math.exp(-(r * r) / (120.0 * 120.0))
        return 5.0 + open_plain * (5.5 * math.sin(x / 115.0) * math.cos(z / 130.0) + 2.0 * math.sin(x / 47.0)) + 0.55 * math.sin(x / 31.0) * math.cos(z / 37.0)

    def terrain_point(ix, iz):
        x = -half + ix * step
        z = -half + iz * step
        return x, height(x, z), z

    # Terrain grid: one material (grass).
    tpos, tnorm, tuv, tidx = [], [], [], []
    for iz in range(n + 1):
        for ix in range(n + 1):
            x, y, z = terrain_point(ix, iz)
            e = 0.5
            dhdx = (height(x + e, z) - height(x - e, z)) / (2 * e)
            dhdz = (height(x, z + e) - height(x, z - e)) / (2 * e)
            ln = math.sqrt(dhdx * dhdx + 1.0 + dhdz * dhdz)
            tpos += [x, y, z]
            tnorm += [-dhdx / ln, 1.0 / ln, -dhdz / ln]
            tuv += [x / 55.0, z / 55.0]
    for iz in range(n):
        for ix in range(n):
            a = iz * (n + 1) + ix
            b = a + 1
            c = a + (n + 1)
            d = c + 1
            tidx += [a, c, b, b, c, d]
    terrain_tris = len(tidx) // 3

    # Props: rectangular standing stones / crates around a ring, outside the 42 m mob field.
    ppos, pnorm, puv, pidx = [], [], [], []
    rot = 0.4
    cos_r, sin_r = math.cos(rot), math.sin(rot)

    def add_box(cx, cy, cz, sx, sy, sz, sub=1, radial_u=1.0):
        faces = [
            ((1, 0, 0), (0, 0, -1), (0, 1, 0), sx, sz, sy),
            ((-1, 0, 0), (0, 0, 1), (0, 1, 0), sx, sz, sy),
            ((0, 1, 0), (1, 0, 0), (0, 0, -1), sy, sx, sz),
            ((0, -1, 0), (1, 0, 0), (0, 0, 1), sy, sx, sz),
            ((0, 0, 1), (1, 0, 0), (0, 1, 0), sz, sx, sy),
            ((0, 0, -1), (-1, 0, 0), (0, 1, 0), sz, sx, sy),
        ]
        for normal, u, v, depth, wu, wv in faces:
            base = len(ppos) // 3
            for j in range(sub + 1):
                for i in range(sub + 1):
                    fu, fv = i / sub, j / sub
                    wx = cx + normal[0] * depth / 2 + u[0] * (fu - 0.5) * wu + v[0] * (fv - 0.5) * wv
                    wy = cy + normal[1] * depth / 2 + u[1] * (fu - 0.5) * wu + v[1] * (fv - 0.5) * wv
                    wz = cz + normal[2] * depth / 2 + u[2] * (fu - 0.5) * wu + v[2] * (fv - 0.5) * wv
                    # Convert world-space prop geometry into local space so the node rotation is exercised.
                    lx = cos_r * wx + sin_r * wz
                    lz = -sin_r * wx + cos_r * wz
                    ppos.extend([lx, wy, lz])
                    pnorm.extend(normal)
                    puv.extend([fu * radial_u, fv])
            for j in range(sub):
                for i in range(sub):
                    a = base + j * (sub + 1) + i
                    b = a + 1
                    c = a + (sub + 1)
                    d = c + 1
                    pidx.extend([a, b, d, a, d, c])

    import random
    rng = random.Random(77)
    for k in range(18):
        ang = k * (2 * math.pi / 18) + 0.11
        rad = 178.0 + rng.random() * 44.0
        x, z = math.cos(ang) * rad, math.sin(ang) * rad
        gy = height(x, z)
        w = 13 + rng.random() * 10
        h = 18 + rng.random() * 18
        d = 13 + rng.random() * 10
        add_box(x, gy + h / 2 - 0.5, z, w, h, d, sub=3, radial_u=2.0)
        if k % 3 == 0:
            add_box(x + 13, gy + 5, z - 6, 11, 11, 11, sub=2, radial_u=1.5)

    # Torches: crossed fire cards on posts near the middle, each before a low wall. One unit is 3 m. "fire1" is the name of
    # EverQuest's own flame texture, which the game replaces with volumetric fire.
    fpos, fnorm, fuv, fidx = [], [], [], []
    spots = [(math.cos(a) * r, math.sin(a) * r) for r, a in ((3, 0.3), (3, 1.9), (4, 3.4), (5, 5.0), (12, 0.8), (12, 4.0))]
    for x, z in spots:
        gy = height(x, z)
        add_box(x, gy + 0.3, z, 0.05, 0.7, 0.05)
        add_box(x, gy + 0.4, z - 0.3, 2.4, 1.2, 0.1)
        for ux, uz in ((0.06, 0), (0, 0.06)):
            base = len(fpos) // 3
            for i, j in ((0, 0), (1, 0), (1, 1), (0, 1)):
                fpos.extend([x + ux * (2 * i - 1), gy + 0.62 + 0.2 * j, z + uz * (2 * i - 1)])
                fnorm.extend([uz / 0.06, 0, ux / 0.06])
                fuv.extend([i, 1 - j])
            fidx.extend([base, base + 1, base + 2, base, base + 2, base + 3])

    # Build zone glTF.
    gb = GltfBuilder()
    tv = gb.add_view(pack_float(tpos), 34962)
    tn = gb.add_view(pack_float(tnorm), 34962)
    tu = gb.add_view(pack_float(tuv), 34962)
    ti = gb.add_view(pack_uint(tidx), 34963)
    pos_min = [min(tpos[0::3]), min(tpos[1::3]), min(tpos[2::3])]
    pos_max = [max(tpos[0::3]), max(tpos[1::3]), max(tpos[2::3])]
    t_acc = [
        gb.add_accessor(tv, 5126, len(tpos) // 3, "VEC3", (pos_min, pos_max)),
        gb.add_accessor(tn, 5126, len(tnorm) // 3, "VEC3"),
        gb.add_accessor(tu, 5126, len(tuv) // 2, "VEC2"),
        gb.add_accessor(ti, 5125, len(tidx), "SCALAR"),
    ]
    pv = gb.add_view(pack_float(ppos), 34962)
    pn = gb.add_view(pack_float(pnorm), 34962)
    pu = gb.add_view(pack_float(puv), 34962)
    pi = gb.add_view(pack_uint(pidx), 34963)
    p_min = [min(ppos[0::3]), min(ppos[1::3]), min(ppos[2::3])]
    p_max = [max(ppos[0::3]), max(ppos[1::3]), max(ppos[2::3])]
    p_acc = [
        gb.add_accessor(pv, 5126, len(ppos) // 3, "VEC3", (p_min, p_max)),
        gb.add_accessor(pn, 5126, len(pnorm) // 3, "VEC3"),
        gb.add_accessor(pu, 5126, len(puv) // 2, "VEC2"),
        gb.add_accessor(pi, 5125, len(pidx), "SCALAR"),
    ]
    fv, fn, fu, fi = gb.add_view(pack_float(fpos), 34962), gb.add_view(pack_float(fnorm), 34962), gb.add_view(pack_float(fuv), 34962), gb.add_view(pack_uint(fidx), 34963)
    f_acc = [
        gb.add_accessor(fv, 5126, len(fpos) // 3, "VEC3", ([min(fpos[k::3]) for k in range(3)], [max(fpos[k::3]) for k in range(3)])),
        gb.add_accessor(fn, 5126, len(fnorm) // 3, "VEC3"),
        gb.add_accessor(fu, 5126, len(fuv) // 2, "VEC2"),
        gb.add_accessor(fi, 5125, len(fidx), "SCALAR"),
    ]
    (zdir / "testzone.bin").write_bytes(gb.bin)
    gltf = {
        "asset": {"version": "2.0", "generator": "CampCheck synthetic fixture"},
        "scene": 0,
        "scenes": [{"nodes": [0, 1, 2]}],
        "nodes": [
            {"name": "Terrain", "mesh": 0},
            {"name": "Props", "mesh": 1, "translation": [0, 0, 0], "rotation": [0, math.sin(rot / 2), 0, math.cos(rot / 2)]},
            {"name": "Fires", "mesh": 2},
        ],
        "meshes": [
            {"name": "Terrain", "primitives": [{"attributes": {"POSITION": t_acc[0], "NORMAL": t_acc[1], "TEXCOORD_0": t_acc[2]}, "indices": t_acc[3], "material": 0}]},
            {"name": "Props", "primitives": [{"attributes": {"POSITION": p_acc[0], "NORMAL": p_acc[1], "TEXCOORD_0": p_acc[2]}, "indices": p_acc[3], "material": 1}]},
            {"name": "Fires", "primitives": [{"attributes": {"POSITION": f_acc[0], "NORMAL": f_acc[1], "TEXCOORD_0": f_acc[2]}, "indices": f_acc[3], "material": 2}]},
        ],
        "materials": [
            {"name": "Grass", "pbrMetallicRoughness": {"baseColorTexture": {"index": 0}, "baseColorFactor": [1, 1, 1, 1]}},
            {"name": "Stone", "pbrMetallicRoughness": {"baseColorTexture": {"index": 1}, "baseColorFactor": [1, 1, 1, 1]}},
            {"name": "fire1", "pbrMetallicRoughness": {"baseColorTexture": {"index": 2}, "baseColorFactor": [1, 1, 1, 1]}},
        ],
        "textures": [{"source": 0}, {"source": 1}, {"source": 2}],
        "images": [{"uri": "Textures/grass.png", "name": "grass"}, {"uri": "Textures/stone.png", "name": "stone"}, {"uri": "Textures/fire1.png", "name": "fire1"}],
        "buffers": [{"uri": "testzone.bin", "byteLength": len(gb.bin)}],
        "bufferViews": gb.buffer_views,
        "accessors": gb.accessors,
    }
    (zdir / "testzone.gltf").write_text(json.dumps(gltf, indent=1))

    # Collision OBJ: terrain triangles in raw units.
    lines = ["# Synthetic collision mesh for EverQuest Phase 0 tests", "o terrain"]
    for ix in range(n + 1):
        for iz in range(n + 1):
            x, y, z = terrain_point(ix, iz)
            lines.append(f"v {x:.4f} {y:.4f} {z:.4f}")
    for iz in range(n):
        for ix in range(n):
            a = iz * (n + 1) + ix + 1
            b = a + 1
            c = a + (n + 1)
            d = c + 1
            lines.append(f"f {a} {c} {b}")
            lines.append(f"f {b} {c} {d}")
    (zdir / "testzone_col.obj").write_text("\n".join(lines) + "\n")
    return terrain_tris, len(pidx) // 3


def build_humanoid_model(mdir):
    mdir.mkdir(parents=True, exist_ok=True)
    tex = mdir / "Textures"
    tex.mkdir(exist_ok=True)
    write_mob_png(tex / "humtest.png")

    positions, normals, uvs = [], [], []
    joints, weights, indices = [], [], []
    sub = 3  # 3x3 quads per box face -> 108 triangles per box, enough to exercise far LOD decimation

    def add_box(cx, cy, cz, sx, sy, sz):
        faces = [
            ((1, 0, 0), (0, 0, -1), (0, 1, 0), sz, sy),
            ((-1, 0, 0), (0, 0, 1), (0, 1, 0), sz, sy),
            ((0, 1, 0), (1, 0, 0), (0, 0, -1), sx, sz),
            ((0, -1, 0), (1, 0, 0), (0, 0, 1), sx, sz),
            ((0, 0, 1), (1, 0, 0), (0, 1, 0), sx, sy),
            ((0, 0, -1), (-1, 0, 0), (0, 1, 0), sx, sy),
        ]
        half = (sx, sy, sz)
        for normal, u, v, wu, wv in faces:
            base = len(positions) // 3
            depth = normal[0] * half[0] + normal[1] * half[1] + normal[2] * half[2]
            for j in range(sub + 1):
                for i in range(sub + 1):
                    fu, fv = i / sub, j / sub
                    px = cx + normal[0] * abs(depth) / 2 + u[0] * (fu - 0.5) * wu + v[0] * (fv - 0.5) * wv
                    py = cy + normal[1] * abs(depth) / 2 + u[1] * (fu - 0.5) * wu + v[1] * (fv - 0.5) * wv
                    pz = cz + normal[2] * abs(depth) / 2 + u[2] * (fu - 0.5) * wu + v[2] * (fv - 0.5) * wv
                    positions.extend([px, py, pz])
                    normals.extend(normal)
                    uvs.extend([fu, fv])
                    joints.extend([1, 0, 0, 0])
                    weights.extend([1.0, 0.0, 0.0, 0.0])
            for j in range(sub):
                for i in range(sub):
                    a = base + j * (sub + 1) + i
                    b = a + 1
                    c = a + (sub + 1)
                    d = c + 1
                    indices.extend([a, b, d, a, d, c])

    # All coordinates are raw EQ-like units. Total height is about 5.9 units.
    add_box(-0.75, 0.35, 0.0, 0.9, 0.7, 1.5)   # foot L
    add_box(0.75, 0.35, 0.0, 0.9, 0.7, 1.5)    # foot R
    add_box(-0.65, 1.25, 0.0, 0.8, 1.3, 0.9)   # shin L
    add_box(0.65, 1.25, 0.0, 0.8, 1.3, 0.9)    # shin R
    add_box(-0.6, 2.3, 0.0, 0.95, 1.2, 1.0)    # thigh L
    add_box(0.6, 2.3, 0.0, 0.95, 1.2, 1.0)     # thigh R
    add_box(0.0, 2.95, 0.0, 2.0, 0.7, 1.1)     # hips
    add_box(0.0, 3.25, 0.0, 2.3, 0.28, 1.25)   # belt
    add_box(0.0, 3.95, 0.0, 2.2, 1.5, 1.2)     # torso
    add_box(-1.55, 4.1, 0.0, 0.65, 1.2, 0.75)  # upper arm L
    add_box(1.55, 4.1, 0.0, 0.65, 1.2, 0.75)   # upper arm R
    add_box(-1.6, 3.1, 0.0, 0.6, 1.1, 0.7)     # forearm L
    add_box(1.6, 3.1, 0.0, 0.6, 1.1, 0.7)      # forearm R
    add_box(-1.6, 2.45, 0.0, 0.65, 0.45, 0.75) # hand L
    add_box(1.6, 2.45, 0.0, 0.65, 0.45, 0.75)  # hand R
    add_box(0.0, 4.85, 0.0, 0.7, 0.35, 0.7)    # neck
    add_box(0.0, 5.45, 0.0, 1.15, 0.95, 1.1)   # head
    add_box(0.0, 4.0, -0.78, 1.5, 1.3, 0.4)    # backpack

    vertex_count = len(positions) // 3
    gb = GltfBuilder()
    pos_acc = gb.add_accessor(gb.add_view(pack_float(positions), 34962), 5126, vertex_count, "VEC3",
                              ([min(positions[0::3]), min(positions[1::3]), min(positions[2::3])],
                               [max(positions[0::3]), max(positions[1::3]), max(positions[2::3])]))
    nrm_acc = gb.add_accessor(gb.add_view(pack_float(normals), 34962), 5126, vertex_count, "VEC3")
    uv_acc = gb.add_accessor(gb.add_view(pack_float(uvs), 34962), 5126, vertex_count, "VEC2")
    joint_acc = gb.add_accessor(gb.add_view(bytes(joints), 34962), 5121, vertex_count, "VEC4")
    weight_acc = gb.add_accessor(gb.add_view(pack_float(weights), 34962), 5126, vertex_count, "VEC4")
    idx_acc = gb.add_accessor(gb.add_view(pack_uint(indices), 34963), 5125, len(indices), "SCALAR")

    # Inverse bind matrices for joints [Bone_Root, Bone_Body]. Column-major glTF matrices.
    ibm = [
        1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1,       # root at origin
        1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, -3, 0, 1,      # body bone at y=3
    ]
    ibm_acc = gb.add_accessor(gb.add_view(pack_float(ibm)), 5126, 2, "MAT4")

    times = [0.0, 0.5, 1.0, 1.5, 2.0, 2.5, 3.0, 3.5]
    trans = []
    rots = []
    for i, t in enumerate(times):
        trans += [0.0, 3.0 + 0.07 * math.sin(t * math.pi), 0.0]
        ang = 0.055 * math.sin(t * math.pi)
        rots += [0.0, 0.0, math.sin(ang / 2), math.cos(ang / 2)]
    time_acc = gb.add_accessor(gb.add_view(pack_float(times)), 5126, len(times), "SCALAR", ([min(times)], [max(times)]))
    trans_acc = gb.add_accessor(gb.add_view(pack_float(trans)), 5126, len(times), "VEC3")
    rot_acc = gb.add_accessor(gb.add_view(pack_float(rots)), 5126, len(times), "VEC4")

    (mdir / "humtest.bin").write_bytes(gb.bin)
    gltf = {
        "asset": {"version": "2.0", "generator": "CampCheck synthetic fixture"},
        "scene": 0,
        "scenes": [{"nodes": [0]}],
        "nodes": [
            {"name": "MobRoot", "children": [1, 3]},
            {"name": "Bone_Root", "children": [2]},
            {"name": "Bone_Body", "translation": [0, 3, 0]},
            {"name": "MobMesh", "mesh": 0, "skin": 0},
        ],
        "skins": [{"inverseBindMatrices": ibm_acc, "joints": [1, 2], "skeleton": 1}],
        "animations": [{
            "name": "Idle",
            "channels": [
                {"sampler": 0, "target": {"node": 2, "path": "translation"}},
                {"sampler": 1, "target": {"node": 2, "path": "rotation"}},
            ],
            "samplers": [
                {"input": time_acc, "output": trans_acc, "interpolation": "LINEAR"},
                {"input": time_acc, "output": rot_acc, "interpolation": "LINEAR"},
            ],
        }],
        "meshes": [{"name": "MobMesh", "primitives": [{
            "attributes": {"POSITION": pos_acc, "NORMAL": nrm_acc, "TEXCOORD_0": uv_acc, "JOINTS_0": joint_acc, "WEIGHTS_0": weight_acc},
            "indices": idx_acc, "material": 0, "mode": 4,
        }]}],
        "materials": [{"name": "MobSkin", "pbrMetallicRoughness": {"baseColorTexture": {"index": 0}, "baseColorFactor": [1, 1, 1, 1]}}],
        "textures": [{"source": 0}],
        "images": [{"uri": "Textures/humtest.png", "name": "humtest"}],
        "buffers": [{"uri": "humtest.bin", "byteLength": len(gb.bin)}],
        "bufferViews": gb.buffer_views,
        "accessors": gb.accessors,
    }
    (mdir / "hum.gltf").write_text(json.dumps(gltf, indent=1))
    return len(indices) // 3, vertex_count


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 2
    out = Path(sys.argv[1]).resolve()
    out.mkdir(parents=True, exist_ok=True)
    terrain_tris, prop_tris = build_zone(out / "world")
    mob_tris, mob_verts = build_humanoid_model(out / "world" / "models")

    manifest = {
        "format": "1",
        "extractor": "CampCheck synthetic fixture (not EQ data)",
        "races": {
            "hum": {
                "name": "Human male",
                "models": [{"file": "world/models/hum.gltf", "archive": "global_chr", "animations": ["Idle"]}],
                "textures": ["world/models/Textures/humtest.png"],
            }
        },
    }
    world_manifest = {
        "zones": {
            "testzone": {
                "name": "Test Valley",
                "era": "classic",
                "file": "world/testzone.gltf",
                "collision": "world/testzone_col.obj",
            }
        },
        "mobs": {
            "hum": {"name": "Human male", "file": "world/models/hum.gltf"},
            "orc": {"name": "Orc test mob", "file": "world/models/hum.gltf"},
        },
    }
    (out / "manifest.json").write_text(json.dumps(manifest, indent=2))
    (out / "world" / "world-manifest.json").write_text(json.dumps(world_manifest, indent=2))
    print(f"fixture written to {out}")
    print(f"  zone: {terrain_tris + prop_tris} triangles ({terrain_tris} terrain + {prop_tris} props)")
    print(f"  mob:  {mob_tris} triangles, {mob_verts} skinned vertices, animation 'Idle'")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
