"""Bikin gambar perbandingan: diagram spec OMM vs model v12 (side view).
Tujuan: verifikasi mata langsung, side-by-side, tanpa perlu buka Unity.
"""
import json, os, math
import numpy as np
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Polygon
from PIL import Image

TOOLS = r"%TEMP%\bengkel-tools"
DUMP = os.path.expandvars(r"%TEMP%\bengkel-geometry.json")

def color_of(n):
    n = n.lower()
    if n.startswith("trackshoe") or n.startswith("trackgrouser"): return "#26262b"
    if n.startswith(("trackframe", "lower_", "trackguard")): return "#4a4b52"
    if "sprocket" in n or n.startswith("idler") or "roller" in n or "finaldrive" in n: return "#7a7d85"
    if n.startswith("hydcyl"): return "#9ea0a6"
    if n.startswith("hydhose"): return "#2a2a30"
    if "bucket" in n or "tooth" in n or "shroud" in n or "cutter" in n: return "#8b8d94"
    if "cabin" in n or "cab" in n: return "#d9b81f"
    if n.startswith(("upper_", "engine_", "sidecover", "attachment_boom", "attachment_arm")): return "#cfae16"
    if n.startswith(("access_", "step_", "stringer", "handrail", "rail", "deck", "leg_", "caster", "footpad", "toeboard")): return "#e8c72c"
    if n.startswith("floor"): return "#94938f"
    if n.startswith("wall"): return "#b8b7b3"
    if "filter" in n: return "#c02621"
    return "#b3b4b8"

def corners(e):
    t = e.get("type", "")
    if t == "Cylinder":
        return [(0.5*math.cos(2*math.pi*i/16), y, 0.5*math.sin(2*math.pi*i/16)) for i in range(16) for y in (-1.0, 1.0)]
    if t == "Quad":
        return [(-0.5, -0.5, 0.0), (0.5, -0.5, 0.0), (0.5, 0.5, 0.0), (-0.5, 0.5, 0.0)]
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
    if len(pts) <= 2: return pts
    def cr(o, a, b): return (a[0]-o[0])*(b[1]-o[1])-(a[1]-o[1])*(b[0]-o[0])
    lo = []
    for p in pts:
        while len(lo) >= 2 and cr(lo[-2], lo[-1], p) <= 0: lo.pop()
        lo.append(p)
    up = []
    for p in reversed(pts):
        while len(up) >= 2 and cr(up[-2], up[-1], p) <= 0: up.pop()
        up.append(p)
    return lo[:-1] + up[:-1]

d = json.load(open(DUMP, encoding="utf-8"))["entries"]
PREF = ("Upper_", "Attachment_", "Track", "Engine_", "Hyd", "Carrier", "Idler",
        "Sprocket", "FinalDrive", "Lower_", "CenterSwivel", "SideCover", "Decal_")
unit = [e for e in d if e["name"].startswith(PREF)]

fig, axes = plt.subplots(2, 1, figsize=(15, 11), gridspec_kw={"height_ratios": [1, 1.25]})

# --- atas: diagram spec OMM ---
img = Image.open(f"{TOOLS}\\oom_drawing_zone.png")
axes[0].imshow(img)
axes[0].set_title("SUMBER: diagram spec OMM PC200-10M0 (hlm 5-2) — pose gambar spec", fontsize=11)
axes[0].axis("off")

# --- bawah: model v12 ---
ax = axes[1]
items = []
for e in unit:
    P = world(e)
    items.append((P[:, 0].mean(), P[:, [2, 1]], e["name"]))
items.sort(key=lambda r: -r[0])
for depth, p2, nm in items:
    h = hull(p2)
    if len(h) >= 3:
        ax.add_patch(Polygon(h, closed=True, facecolor=color_of(nm),
                             edgecolor=(0, 0, 0, 0.22), linewidth=0.3))
ax.axhline(0, color="k", lw=1.3)
ax.axhline(3.045, color="r", ls="--", lw=1.0)
ax.annotate("spec B/E = 3.045 m", (-6.9, 3.07), fontsize=8, color="red")
ax.annotate("track menyentuh tanah (y=0)", (1.2, 0.06), fontsize=8)
ax.set_aspect("equal"); ax.grid(alpha=0.15, lw=0.4)
ax.set_title("MODEL v12 — skala 1:1, boom gooseneck (akar +45°, ruas utama −3°), 413 objek", fontsize=11)
ax.set_xlabel("world Z (m)   [-Z = depan/attachment]"); ax.set_ylabel("world Y (m)")
fig.tight_layout()
out = f"{TOOLS}\\perbandingan_v12.png"
fig.savefig(out, dpi=105); plt.close(fig)
print("->", out)

# ringkas angka final
def aabb(sel, ax_):
    lo, hi = [], []
    for e in sel:
        P = world(e); lo.append(P[:, ax_].min()); hi.append(P[:, ax_].max())
    return min(lo), max(hi)
print("\nDIMENSI FINAL MODEL v12:")
for ax_, nm, spec in ((1, "height Y", 3.045), (2, "length Z", 9.485), (0, "width  X", 2.700)):
    lo, hi = aabb(unit, ax_)
    print(f"  {nm} {hi-lo:6.3f} m  (spec {spec:.3f})  dev {hi-lo-spec:+.3f}   range {lo:+.3f}..{hi:+.3f}")
