#!/usr/bin/env python3
"""Stand-in zones without any EverQuest files, so that a game and a server can be tried on a computer that has none.

Takes the synthetic model of make_test_fixture.py. The ground of each zone runs through the places where the zone's
creatures stand, so they stand and walk as they do in the real one.
Usage: python3 tools/dev/make_stand_in_zones.py <out-dir> [zone ...]      (butcher and gfaydark if none is named)
Then:  dotnet run --project tools/CampCheck.Converter -c Release -- --zone <zone> --assets <out-dir> --cache <cache-dir>
       godot --headless --path . -- --self-test --assets <out-dir> --cache <cache-dir>
"""
import json
import math
import shutil
import sys
from pathlib import Path

import make_test_fixture as fixture

CONTENT = Path(__file__).resolve().parents[2] / "Scripts" / "Game" / "Content"
CELLS = 120


def ground(zone):
    """(x, z, y) of the scene, a tenth of an EverQuest foot, wherever something stands or walks."""
    spots = []
    def add(x, y, floor):
        spots.append((-y / 10, x / 10, floor / 10))
    path = CONTENT / "Populations" / f"{zone}.json"
    if path.exists():
        data = json.loads(path.read_text(encoding="utf-8"))
        for p in data["points"]:
            add(p["at"][0], p["at"][1], p.get("floor", p["at"][2] - 3))
        for grid in data["grids"].values():
            for w in grid["w"]:
                add(w[0], w[1], w[2] - 3)
    else:
        for p in json.loads((CONTENT / f"{zone.capitalize()}.population.json").read_text(encoding="utf-8")):
            add(p["home"][0], p["home"][1], p["home"][2] - 3)
    return spots


def leads(zone, lines):
    """The number of a line to the other of the two usual zones, or else the zone's first one in ZoneLines.json."""
    other = {"gfaydark": "butcher", "butcher": "gfaydark"}.get(zone)
    ways = [number for number, line in lines.items() if other and f'"{other}"' in json.dumps(line)]
    return min(ways or lines, key=int)


def build(zone, out):
    spots = ground(zone)
    half = max(max(abs(x), abs(z)) for x, z, _ in spots) + 20
    step = 2 * half / CELLS

    def height(x, z):
        near = sorted((math.hypot(x - a, z - b), y) for a, b, y in spots)[:4]
        total = sum(1 / (d + .01) ** 3 for d, _ in near)
        return sum(y / (d + .01) ** 3 for d, y in near) / total

    heights = [[height(-half + ix * step, -half + iz * step) for ix in range(CELLS + 1)] for iz in range(CELLS + 1)]
    points, normals, uvs, faces = [], [], [], []
    for iz in range(CELLS + 1):
        for ix in range(CELLS + 1):
            points += [-half + ix * step, heights[iz][ix], -half + iz * step]
            normals += [0, 1, 0]
            uvs += [ix, iz]
    for iz in range(CELLS):
        for ix in range(CELLS):
            a = iz * (CELLS + 1) + ix
            c = a + CELLS + 1
            faces += [a, c, a + 1, a + 1, c, c + 1]
    gb = fixture.GltfBuilder()
    count = len(points) // 3
    low, high = [min(points[i::3]) for i in range(3)], [max(points[i::3]) for i in range(3)]
    parts = [
        gb.add_accessor(gb.add_view(fixture.pack_float(points), 34962), 5126, count, "VEC3", (low, high)),
        gb.add_accessor(gb.add_view(fixture.pack_float(normals), 34962), 5126, count, "VEC3"),
        gb.add_accessor(gb.add_view(fixture.pack_float(uvs), 34962), 5126, count, "VEC2"),
        gb.add_accessor(gb.add_view(fixture.pack_uint(faces), 34963), 5125, len(faces), "SCALAR"),
    ]
    world = out / "world"
    (world / f"{zone}.bin").write_bytes(gb.bin)
    (world / f"{zone}.gltf").write_text(json.dumps({
        "asset": {"version": "2.0", "generator": "CampCheck stand-in zone"}, "scene": 0, "scenes": [{"nodes": [0]}],
        "nodes": [{"name": "Terrain", "mesh": 0}],
        "meshes": [{"name": "Terrain", "primitives": [{"attributes": {"POSITION": parts[0], "NORMAL": parts[1], "TEXCOORD_0": parts[2]}, "indices": parts[3], "material": 0}]}],
        "materials": [{"name": "Grass", "pbrMetallicRoughness": {"baseColorTexture": {"index": 0}, "baseColorFactor": [1, 1, 1, 1]}}],
        "textures": [{"source": 0}], "images": [{"uri": "Textures/grass.png", "name": "grass"}],
        "buffers": [{"uri": f"{zone}.bin", "byteLength": len(gb.bin)}], "bufferViews": gb.buffer_views, "accessors": gb.accessors,
    }))
    with open(world / f"{zone}_col.obj", "w") as obj:
        obj.write("o terrain\n")
        for i in range(count):
            obj.write("v %.4f %.4f %.4f\n" % tuple(points[i * 3:i * 3 + 3]))
        for i in range(0, len(faces), 3):
            obj.write("f %d %d %d\n" % tuple(f + 1 for f in faces[i:i + 3]))
    # A zone line along one edge, behind the last creature. It leads to the other stand-in zone if it can.
    lines = json.loads((CONTENT / "ZoneLines.json").read_text(encoding="utf-8"))["zones"].get(zone, {}).get("lines", {})
    nodes = [{"types": []}] if not lines else [
        {"n": [1, 0, 0], "d": (half - 8) * 10, "front": 1, "back": 2}, {"types": []},
        {"types": ["zoneline"], "zoneline": {"type": "reference", "index": int(leads(zone, lines))}},
    ]
    regions = world / zone / "Zone"
    regions.mkdir(parents=True, exist_ok=True)
    (regions / f"{zone}_regions.json").write_text(json.dumps({
        "format": "campcheck-eq-regions-1", "zone": zone, "toScene": [-.1, 0, 0, 0, 0, 0, .1, 0, 0, .1, 0, 0, 0, 0, 0, 1], "nodes": nodes,
    }))
    return {"name": zone, "era": "classic", "file": f"world/{zone}.gltf", "collision": f"world/{zone}_col.obj"}


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 2
    out = Path(sys.argv[1]).resolve()
    shutil.rmtree(out / "world", ignore_errors=True)
    sys.argv = sys.argv[:1] + [str(out)] + sys.argv[2:]
    fixture.main()
    path = out / "world" / "world-manifest.json"
    manifest = json.loads(path.read_text())
    for zone in sys.argv[2:] or ["butcher", "gfaydark"]:
        manifest["zones"][zone] = build(zone, out)
        print(f"  stand-in {zone}")
    path.write_text(json.dumps(manifest, indent=1))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
