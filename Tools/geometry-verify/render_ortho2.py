"""render_ortho2.py — render ortho dengan proyeksi BENAR (sudut dirotasi pakai quaternion).
v1 salah: pakai AABB tanpa rotasi -> beam miring (boom/arm/silinder) tergambar
horizontal/lurus, bikin verifikasi visual menyesatkan.
Cara benar: 8 sudut box (atau sampel permukaan silinder) -> rotasi quaternion ->
proyeksi 2D -> convex hull -> polygon. Siluet jadi akurat.
"""
import json, os, sys, math
import numpy as np
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Polygon

DUMP = os.path.expandvars(r"%TEMP%\bengkel-geometry.json")
OUT = os.path.dirname(os.path.abspath(__file__))

def color_of(name):
    n = name.lower()
    if n.startswith("trackshoe") or n.startswith("trackgrouser"): return "#212226"
    if n.startswith("trackframe") or n.startswith("trackguard") or n.startswith("lower_"): return "#4a4b52"
    if "sprocket" in n or n.startswith("idler") or "roller" in n or "finaldrive" in n or "swivel" in n: return "#75767d"
    if n.startswith("hydcyl"): return "#9ea0a6"
    if n.startswith("hydhose"): return "#26262b"
    if "bucket" in n or "tooth" in n or "shroud" in n or "cutter" in n: return "#8a8c93"
    if "cabin" in n or "cab" in n: return "#d9b81f"
    if "decal" in n: return "#f2f2f2"
    if n.startswith(("upper_", "engine_", "sidecover", "attachment_boom", "attachment_arm")): return "#cfae16"
    if n.startswith("access_") or n.startswith(("step_", "stringer", "handrail", "rail", "deck", "leg_", "caster", "footpad", "toeboard")): return "#e8c72c"
    if n.startswith("floor"): return "#94938f"
    if n.startswith("wall"): return "#b8b7b3"
    if "filter" in n or "prefilter" in n: return "#c02621"
    if "drainpan" in n or "panmesh" in n: return "#40404a"
    return "#b3b4b8"

def unit_corners(entry):
    """Titik-titik permukaan mesh dasar (objek lokal, sebelum skala)."""
    t = entry.get("type", "")
    if t == "Cylinder":
        # Unity cylinder: radius 0.5 (X/Z), tinggi 2 (Y), 16 segmen
        pts = []
        for i in range(16):
            a = 2 * math.pi * i / 16
            for y in (-1.0, 1.0):
                pts.append((0.5 * math.cos(a), y, 0.5 * math.sin(a)))
        return pts
    if t == "Sphere":
        pts = []
        for i in range(10):
            th = math.pi * i / 9
            for j in range(12):
                ph = 2 * math.pi * j / 12
                pts.append((0.5 * math.sin(th) * math.cos(ph), 0.5 * math.cos(th), 0.5 * math.sin(th) * math.sin(ph)))
        return pts
    if t == "Quad":
        # Quad = bidang datar 1x1 di bidang XY, tebal 0 (decal)
        return [(-0.5, -0.5, 0.0), (0.5, -0.5, 0.0), (0.5, 0.5, 0.0), (-0.5, 0.5, 0.0)]
    if t == "Plane":
        return [(-5.0, 0.0, -5.0), (5.0, 0.0, -5.0), (5.0, 0.0, 5.0), (-5.0, 0.0, 5.0)]
    # Cube / lain-lain
    return [(sx * 0.5, sy * 0.5, sz * 0.5) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)]

def world_points(entry):
    pts = unit_corners(entry)
    sx, sy, sz = entry["sx"], entry["sy"], entry["sz"]
    q = np.array([entry["qx"], entry["qy"], entry["qz"], entry["qw"]], dtype=float)
    n = np.linalg.norm(q)
    if n < 1e-9:
        R = np.eye(3)
    else:
        x, y, z, w = q / n
        R = np.array([
            [1-2*(y*y+z*z), 2*(x*y-z*w),   2*(x*z+y*w)],
            [2*(x*y+z*w),   1-2*(x*x+z*z), 2*(y*z-x*w)],
            [2*(x*z-y*w),   2*(y*z+x*w),   1-2*(x*x+y*y)],
        ])
    S = np.diag([sx, sy, sz])
    P = np.array(pts) @ (R @ S).T
    P += np.array([entry["px"], entry["py"], entry["pz"]])
    return P

def hull2d(pts):
    pts = sorted(set(map(tuple, np.round(pts, 6))))
    if len(pts) <= 2: return pts
    def cross(o, a, b): return (a[0]-o[0])*(b[1]-o[1]) - (a[1]-o[1])*(b[0]-o[0])
    lo = []
    for p in pts:
        while len(lo) >= 2 and cross(lo[-2], lo[-1], p) <= 0: lo.pop()
        lo.append(p)
    up = []
    for p in reversed(pts):
        while len(up) >= 2 and cross(up[-2], up[-1], p) <= 0: up.pop()
        up.append(p)
    return lo[:-1] + up[:-1]

AXES = {"side": ((2, 1), 0), "front": ((0, 1), 2), "top": ((0, 2), 1)}

def render(entries, view, path, title, figsize=(18, 8)):
    (ia, ib), idepth = AXES[view]
    fig, ax = plt.subplots(figsize=figsize)
    items = []
    for e in entries:
        P = world_points(e)
        p2 = P[:, [ia, ib]]
        depth = P[:, idepth].mean()
        items.append((depth, p2, e["name"]))
    items.sort(key=lambda r: -r[0])
    for depth, p2, name in items:
        h = hull2d(p2)
        if len(h) >= 3:
            ax.add_patch(Polygon(h, closed=True, facecolor=color_of(name),
                                 edgecolor=(0, 0, 0, 0.25), linewidth=0.25))
    ax.autoscale_view(); ax.set_aspect("equal")
    ax.grid(True, alpha=0.12, linewidth=0.4)
    ax.set_title(title, fontsize=11)
    ax.set_xlabel({"side": "world Z (m)   [-Z = depan/attachment, +Z = belakang]",
                   "front": "world X (m)", "top": "world X (m)"}[view])
    ax.set_ylabel({"side": "world Y (m)", "front": "world Y (m)", "top": "world Z (m)"}[view])
    fig.tight_layout(); fig.savefig(path, dpi=105); plt.close(fig)
    print("  ->", path)

UNITPREFIX = ("Upper_","Attachment_","Track","Engine_","HydCyl","HydHose","Carrier","Idler",
              "Sprocket","FinalDrive","Lower_","CenterSwivel","SideCover","Decal_")

def main():
    d = json.load(open(DUMP, encoding="utf-8"))
    all_e = d["entries"]
    mode = sys.argv[1] if len(sys.argv) > 1 else "unit"
    if mode == "unit":
        ent = [e for e in all_e if e["name"].startswith(UNITPREFIX)]
    else:
        ent = all_e
    print(f"render {len(ent)} objek (mode={mode}), proyeksi hull akurat")
    for v in ("side", "front", "top"):
        render(ent, v, os.path.join(OUT, f"v2_{v}_{mode}.png"), f"PC200-10M0 [{mode}] — {v.upper()}")

    # ---- dimensi & pelanggar spec ----
    def ext(sel):
        X=[];Y=[];Z=[]
        for e in sel:
            P = world_points(e)
            X += [P[:,0].min(), P[:,0].max()]; Y += [P[:,1].min(), P[:,1].max()]; Z += [P[:,2].min(), P[:,2].max()]
        return (min(X),max(X),min(Y),max(Y),min(Z),max(Z))
    b = ext(ent)
    print(f"\nDIMENSI AKTUAL (dunia, sudah termasuk root scale):")
    for lbl, i, spec in (("length Z", 2, 9.485), ("height Y", 1, 3.045), ("width  X", 0, 2.700)):
        val = b[2*i+1]-b[2*i]
        print(f"  {lbl} = {val:6.3f}  spec {spec:.3f}  dev {val-spec:+.3f}   range {b[2*i]:.3f}..{b[2*i+1]:.3f}")

    print("\nPELANGGAR: objek dengan puncak tertinggi (di atas atap kabin 3.045):")
    tops = []
    for e in ent:
        P = world_points(e)
        tops.append((P[:,1].max(), P[:,0].min(), P[:,0].max(), P[:,2].min(), P[:,2].max(), e["name"]))
    tops.sort(reverse=True)
    for t in tops[:12]:
        print(f"   ymax={t[0]:5.3f}  x {t[1]:6.3f}..{t[2]:6.3f}  z {t[3]:6.3f}..{t[4]:6.3f}  {t[5]}")
    print("\nPELANGGAR: objek dengan Z paling depan (di luar -6.650):")
    fronts = []
    for e in ent:
        P = world_points(e)
        fronts.append((P[:,2].min(), e["name"], P[:,0].min(), P[:,1].max()))
    fronts.sort()
    for f in fronts[:8]:
        print(f"   zmin={f[0]:7.3f}  {f[1]:36}  xmin={f[2]:6.3f} ymax={f[3]:5.3f}")
    print("\nPELANGGAR: objek paling lebar di X (di luar |1.35|):")
    wide = []
    for e in ent:
        P = world_points(e)
        wide.append((max(abs(P[:,0].min()), abs(P[:,0].max())), e["name"]))
    wide.sort(reverse=True)
    for w in wide[:8]:
        print(f"   |x|max={w[0]:6.3f}  {w[1]}")

if __name__ == "__main__":
    main()
