"""Zoom render area BOOM saja + overlay garis sumbu segmen, untuk memverifikasi
bentuk gooseneck TANPA terhalang objek lain.

Cara pakai: python render_boom_zoom.py
Output: boom_zoom.png (side view, hanya objek attachment)
"""
import json, os, math
import numpy as np
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Polygon

DUMP = os.path.expandvars(r"%TEMP%\bengkel-geometry.json")
OUT = os.path.dirname(os.path.abspath(__file__))

BASE = {"Cube": (1, 1, 1), "Cylinder": (1, 2, 1), "Sphere": (1, 1, 1), "Plane": (1, 1, 1), "Quad": (1, 1, 0)}

# Quad = bidang datar (tebal 0) supaya decal tidak dihitung sebagai balok

def color_of(name):
    n = name.lower()
    if "boommain" in n: return "#e8b800"      # ruas utama
    if n.startswith("attachment_boom"): return "#ff6d00"  # ruas akar + aksesori
    if "arm" in n: return "#0f9b0f"
    if "bucket" in n: return "#7a7d85"
    if "hydcyl" in n: return "#b03030"
    if "hydhose" in n: return "#cc00cc"
    return "#999999"

def corners(e):
    t = e.get("type", "")
    if t == "Cylinder":
        return [(0.5*math.cos(2*math.pi*i/16), y, 0.5*math.sin(2*math.pi*i/16))
                for i in range(16) for y in (-1.0, 1.0)]
    return [(a, b, c) for a in (-0.5, 0.5) for b in (-0.5, 0.5) for c in (-0.5, 0.5)]

def world(e):
    pts = np.array(corners(e))
    q = np.array([e["qx"], e["qy"], e["qz"], e["qw"]], float)
    n = np.linalg.norm(q)
    if n < 1e-9:
        R = np.eye(3)
    else:
        x, y, z, w = q / n
        R = np.array([[1-2*(y*y+z*z), 2*(x*y-z*w), 2*(x*z+y*w)],
                      [2*(x*y+z*w), 1-2*(x*x+z*z), 2*(y*z-x*w)],
                      [2*(x*z-y*w), 2*(y*z+x*w), 1-2*(x*x+y*y)]])
    P = pts @ (R @ np.diag([e["sx"], e["sy"], e["sz"]])).T
    return P + np.array([e["px"], e["py"], e["pz"]])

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
keep = [e for e in d if "Attachment_" in e["name"] or "HydCyl" in e["name"]]
print(f"objek attachment: {len(keep)}")

fig, ax = plt.subplots(figsize=(20, 7))
items = []
for e in keep:
    P = world(e)
    items.append((P[:, 0].mean(), P[:, [2, 1]], e["name"]))
items.sort(key=lambda r: -r[0])
for depth, p2, name in items:
    h = hull(p2)
    if len(h) >= 3:
        ax.add_patch(Polygon(h, closed=True, facecolor=color_of(name),
                             edgecolor=(0, 0, 0, 0.5), linewidth=0.5, alpha=0.95))

# overlay: garis sumbu segmen boom + titik kunci (dari konstanta generator)
PIN  = (-1.001, 1.732)
KNEE = (-2.004, 2.735)
TIP  = (-6.650, 2.493)
ARM_END = (-4.655, 0.354)
TEETH = (-5.808, 0.020)
ax.plot([PIN[0], KNEE[0]], [PIN[1], KNEE[1]], "r--", lw=2.0, label="seg1 boom (45 deg)")
ax.plot([KNEE[0], TIP[0]], [KNEE[1], TIP[1]], "b--", lw=2.0, label="seg2 boom (-3 deg)")
ax.plot([TIP[0], ARM_END[0]], [TIP[1], ARM_END[1]], "g--", lw=2.0, label="arm (2.925 m)")
ax.plot([ARM_END[0], TEETH[0]], [ARM_END[1], TEETH[1]], "m--", lw=1.5, label="bucket (1.200 m)")
for (px, py), lab in ((PIN, "PIN"), (KNEE, "KNEE"), (TIP, "TIP"), (ARM_END, "BUCKET PIN"), (TEETH, "GIGI")):
    ax.plot([px], [py], "ko", ms=5)
    ax.annotate(lab, (px, py), textcoords="offset points", xytext=(4, 4), fontsize=8)
ax.axhline(3.045, color="k", ls=":", lw=1.0)
ax.annotate("spec B/E = 3.045", (-6.6, 3.06), fontsize=8)
ax.axhline(1.530, color="gray", ls=":", lw=1.0)
ax.annotate("deck 1.530", (-1.0, 1.55), fontsize=8)
ax.axhline(0.0, color="k", lw=1.2)
ax.set_aspect("equal"); ax.grid(alpha=0.2, lw=0.4); ax.legend(loc="lower left", fontsize=8)
ax.set_title("ZOOM BOOM — verifikasi gooseneck (hanya objek attachment)", fontsize=12)
ax.set_xlabel("world Z (m)  [-Z = depan]"); ax.set_ylabel("world Y (m)")
fig.tight_layout(); fig.savefig(f"{OUT}\\boom_zoom.png", dpi=115); plt.close(fig)
print(f"-> {OUT}\\boom_zoom.png")

# cek sudut antar segmen
import math as m
v1 = (KNEE[0]-PIN[0], KNEE[1]-PIN[1]); v2 = (TIP[0]-KNEE[0], TIP[1]-KNEE[1])
a1 = m.degrees(m.atan2(v1[1], -v1[0])); a2 = m.degrees(m.atan2(v2[1], -v2[0]))
print(f"sudut seg1 {a1:+.2f} deg | seg2 {a2:+.2f} deg | selisih {a2-a1:+.2f} deg (tekukan)")
print(f"panjang seg1 {m.hypot(*v1):.3f} m | seg2 {m.hypot(*v2):.3f} m")
