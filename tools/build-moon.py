#!/usr/bin/env python3
"""Draws Textures/moon.png, the moon of the night sky: seas, craters and rays on a lit sphere. Made up, not taken from EverQuest.
Usage: python3 tools/build-moon.py   (needs numpy and Pillow)"""
from pathlib import Path
import numpy as np
from PIL import Image

SIZE, OVER = 512, 2
N = SIZE * OVER
RIM = 0.97  # the disc's share of the picture; the shader knows it too
rng = np.random.default_rng(11)

y, x = np.mgrid[0:N, 0:N]
x, y = (x + .5) / N * 2 - 1, 1 - (y + .5) / N * 2
x, y = x / RIM, y / RIM
r = np.hypot(x, y)
z = np.sqrt(np.clip(1 - r * r, 0, 1))
P = np.stack([x, y, z], -1).astype(np.float32)


def noise(p, freq, seed):
    """Smooth value noise in three dimensions."""
    table = np.random.default_rng(seed).random((32, 32, 32), dtype=np.float32)
    q = p * freq + 100
    i = np.floor(q).astype(int)
    f = q - i
    f = f * f * (3 - 2 * f)
    total = 0
    for dx in (0, 1):
        for dy in (0, 1):
            for dz in (0, 1):
                w = np.abs(1 - dx - f[..., 0]) * np.abs(1 - dy - f[..., 1]) * np.abs(1 - dz - f[..., 2])
                total = total + w * table[(i[..., 0] + dx) % 32, (i[..., 1] + dy) % 32, (i[..., 2] + dz) % 32]
    return total


def cloud(p, freq, seed, octaves):
    return sum(noise(p, freq * 2 ** o, seed + o) * .5 ** o for o in range(octaves)) / sum(.5 ** o for o in range(octaves))


def step(a, b, v):
    t = np.clip((v - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


# Seas: a few round basins that run into each other, with ragged shores.
ragged = (cloud(P, 5, 40, 6) - .5) * .62
sea = np.zeros((N, N), np.float32)
for cx, cy, size in [(-.42, .46, .34), (-.62, .08, .33), (-.33, -.20, .22), (.16, .42, .22), (.36, .16, .24), (.60, .02, .17), (.44, -.18, .14), (.68, .34, .11), (-.12, .74, .13), (-.44, -.42, .14)]:
    c = np.array([cx, cy, np.sqrt(max(0, 1 - cx * cx - cy * cy))], np.float32)
    sea = np.maximum(sea, step(size * 1.30, size * .82, np.linalg.norm(P - c, axis=-1) + ragged * (.12 + size)))

shade = .80 + (cloud(P, 5, 60, 5) - .5) * .34
shade = shade * (1 - sea) + (.46 + (cloud(P, 5, 80, 5) - .5) * .42) * sea
height = (cloud(P, 9, 90, 5) - .5) * .020 * (1 - .8 * sea)

# Craters, many small and few large, fewer in the seas. Three fresh ones throw bright rays.
fresh = [(-.10, -.68, .055, 1.25), (-.31, .14, .034, .45), (-.63, .21, .022, .26)]
spots = [(a, b, s, reach) for a, b, s, reach in fresh]
while len(spots) < 1500:
    a, b = rng.uniform(-1, 1, 2)
    if a * a + b * b < .985:
        spots.append((a, b, min(.062, .0065 * rng.random() ** -.47), 0))
for a, b, s, reach in spots:
    c = np.array([a, b, np.sqrt(1 - a * a - b * b)], np.float32)
    far = max(s * 2.2, reach)
    lo_x, hi_x = [int(np.clip((v * RIM + 1) / 2 * N, 0, N)) for v in (a - far, a + far)]
    lo_y, hi_y = [int(np.clip((1 - v * RIM) / 2 * N, 0, N)) for v in (b + far, b - far)]
    box = np.s_[lo_y:hi_y, lo_x:hi_x]
    if hi_x <= lo_x or hi_y <= lo_y:
        continue
    if not reach and sea[min(N - 1, int((1 - b * RIM) / 2 * N)), min(N - 1, int((a * RIM + 1) / 2 * N))] > .5 and rng.random() < .85:
        continue
    away = np.linalg.norm(P[box] - c, axis=-1) / s
    bowl = -.55 * (1 - step(.45 if s > .03 else .1, 1.0, away))
    rim = .22 * np.exp(-((away - 1.0) / .27) ** 2)
    if s > .03:
        bowl += .16 * np.exp(-(away / .17) ** 2)  # a peak in the middle
    height[box] += (bowl + rim) * s * (.24 if reach or s < .03 else .19)
    shade[box] += .05 * np.exp(-((away - 1) / .45) ** 2)
    if reach:
        d = P[box] - c
        turn = np.arctan2(d[..., 1], d[..., 0])
        phase = rng.uniform(0, 6.28, 5)
        streak = sum(np.sin(turn * k + p) for k, p in zip((5, 9, 14, 23, 31), phase)) / 5
        shade[box] += (.24 - .13 * sea[box]) * np.clip(streak * 1.7 + .12, 0, 1) * np.clip(1 - away * s / reach, 0, 1) ** 1.3 * (away > 1) + .09 * np.exp(-(away / 1.6) ** 2)

# Lit from the upper left and a little from the front, so craters throw relief and one side falls into soft shade.
gy, gx = np.gradient(height, 2 / N / RIM) * np.clip(z * 2.2, 0, 1)  # calm at the rim, where it would only sparkle
normal = P - np.stack([gx, -gy, np.zeros_like(gx)], -1)
normal /= np.linalg.norm(normal, axis=-1, keepdims=True)
sun = np.array([-.40, .27, .87])
sun /= np.linalg.norm(sun)
light = np.clip(normal @ sun, 0, 1) ** .72
value = np.clip(shade, .1, 1.05) * (light * .92 + .14)
color = value[..., None] * (np.array([1.0, .975, .93]) * (1 - sea[..., None]) + np.array([.93, .96, 1.0]) * sea[..., None])
# Color runs on past the rim, so that smaller versions of the picture get no dark edge.
alpha = np.clip((1 - r) * N / 2 * RIM + .5, 0, 1)
picture = np.concatenate([np.clip(color, 0, 1), alpha[..., None]], -1)
picture = picture.reshape(SIZE, OVER, SIZE, OVER, 4).mean((1, 3))
out = Path(__file__).resolve().parent.parent / 'Textures' / 'moon.png'
out.parent.mkdir(exist_ok=True)
Image.fromarray((picture * 255 + .5).astype(np.uint8), 'RGBA').save(out)
print(out, out.stat().st_size)
