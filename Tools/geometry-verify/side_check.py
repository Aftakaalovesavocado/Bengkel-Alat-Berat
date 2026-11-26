"""Cek: apakah render side-view model memang mencakup seluruh unit? Cetak limit eksplisit."""
import json, os, math
import numpy as np
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Polygon

TOOLS = r"%TEMP%\bengkel-tools"
d = json.load(open(os.path.expandvars(r"%TEMP%\bengkel-geometry.json"), encoding="utf-8"))["entries"]


def corners(e):
    t = e.get("type", "")
    if t == "Cylinder":
        return [(0.5*math.cos(2*math.pi*i/16), y, 0.5*math.sin(2*math.pi*i/16))
                for i in range(16) for y in (-1.0, 1.0)]
    if t == "Quad":
        return [(-0.5, -0.5, 0), (0.5, -0.5, 0), (0.5, 0.5, 0), (-0.5, 0.5, 0)]
    if t == "Plane":
        return [(-5, 0, -5), (5, 0, -5), (5, 0, 5), (-5, 0, 5)]
    return [(a, b, c) for a in (-0.5, 0.5) for b in (-0.5, 0.5) for c in (-0.5, 0.5)]


def world(e):
    P = np.array(corners(e))
    q = np.array([e["qx"], e["qy"], e["qz"], e["qw"]], float)
    n = np.linalg.norm(q)
    if n < 1e-9:
        R = np.eye(3)
    else:
        x, y, z, w = q/n
        R = np.array([[1-2*(y*y+z*z), 2*(x*y-z*w), 2*(x*z+y*w)],
                      [2*(x*y+z*w), 1-2*(x*x+z*z), 2*(y*z-x*w)],
                      [2*(x*z-y*w), 2*(y*z+x*w), 1-2*(x*x+y*y)]])
    return P @ (R @ np.diag([e["sx"], e["sy"], e["sz"]])).T + np.array([e["px"], e["py"], e["pz"]])


def hull(pts):
    pts = sorted(set(map(tuple, np.round(pts, 6))))
    if len(pts) <= 2:
        return pts
    def cr(o, a, b): return (a[0]-o[0])*(b[1]-o[1])-(a[1]-o[1])*(b[0]-o[0])
    lo = []
    for p in pts:
        while len(lo) >= 2 and cr(lo[-2], lo[-1], p) <= 0:
            lo.pop()
        lo.append(p)
    up = []
    for p in reversed(pts):
        while len(up) >= 2 and cr(up[-2], up[-1], p) <= 0:
            up.pop()
        up.append(p)
    return lo[:-1] + up[:-1]


PREF = ("Upper_", "Attachment_", "Track", "Engine_", "Hyd", "Carrier", "Idler",
        "Sprocket", "FinalDrive", "Lower_", "CenterSwivel", "SideCover", "Decal_")
unit = [e for e in d if e["name"].startswith(PREF)]

fig, ax = plt.subplots(figsize=(18, 6))
items = []
for e in unit:
    P = world(e)
    items.append((P[:, 0].mean(), P[:, [2, 1]], e["name"]))
items.sort(key=lambda r: -r[0])
for depth, p2, nm in items:
    h = hull(p2)
    if len(h) >= 3:
        ax.add_patch(Polygon(h, closed=True, facecolor="#cfae16",
                             edgecolor=(0, 0, 0, 0.3), linewidth=0.35))
ax.axhline(0, color="k", lw=1.4)
ax.axhline(3.045, color="r", ls="--", lw=1.0)
ax.set_aspect("equal")
ax.set_xlim(-7.4, 3.4)
ax.set_ylim(-0.6, 3.6)
ax.grid(alpha=0.18, lw=0.4)
ax.set_title("MODEL v12 — side view, limit EKSPLISIT (Z −7.4..3.4, Y −0.6..3.6)", fontsize=12)
ax.set_xlabel("world Z (m)  [-Z = depan]"); ax.set_ylabel("world Y (m)")
fig.tight_layout()
fig.savefig(f"{TOOLS}\\side_explicit.png", dpi=110)
plt.close(fig)
print("->", f"{TOOLS}\\side_explicit.png")

# rentang numerik
zs, ys = [], []
for e in unit:
    P = world(e)
    zs += [P[:, 2].min(), P[:, 2].max()]
    ys += [P[:, 1].min(), P[:, 1].max()]
print(f"unit: z {min(zs):+.3f}..{max(zs):+.3f}  (panjang {max(zs)-min(zs):.3f})")
print(f"unit: y {min(ys):+.3f}..{max(ys):+.3f}  (tinggi {max(ys)-min(ys):.3f})")
att = [e for e in unit if e["name"].startswith("Attachment_")]
az, ay = [], []
for e in att:
    P = world(e)
    az += [P[:, 2].min(), P[:, 2].max()]; ay += [P[:, 1].min(), P[:, 1].max()]
print(f"attachment: z {min(az):+.3f}..{max(az):+.3f}  y {min(ay):+.3f}..{max(ay):+.3f}")
