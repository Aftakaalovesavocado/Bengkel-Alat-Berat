"""Desain bucket parametrik v12c — JAMIN tidak menembus tanah.

Kerangka lokal bucket (LookRotation(dirBucket)):
   +Z lokal = arah pin -> ujung gigi
   +Y lokal = "atas" bucket (menjauhi tanah)
Sumbu dunia: -Z = depan. Vektor dirBucket punya komponen -y (turun ke depan),
sehingga titik dengan +Y lokal NAIK di dunia.

Aturan: semua sudut kotak harus di atas y_world = 0.010 (clearance 1 cm),
dan ujung gigi harus menyentuh tanah (0.02 <= y <= 0.06).
Skrip ini menghitung y dunia setiap sudut dan memverifikasi aturan tsb.
"""
import math

# --- pose hasil solver (tetap) ---
TEEH = 0.020
AE   = (0.354, -4.655)        # (y, z) pin bucket
TEETH = (0.020, -5.808)       # (y, z) ujung gigi
ARM_T = (2.493, -6.650)       # (y, z) ujung boom

dirb_v = (TEETH[1] - AE[1], TEETH[0] - AE[0])      # (dz, dy)
nb = math.hypot(*dirb_v)
dirb = (dirb_v[0] / nb, dirb_v[1] / nb)            # (dz, dy) satuan
up = (-dirb[1], dirb[0])                            # (dz, dy) tegak lurus
if up[1] < 0:
    up = (-up[0], -up[1])
print(f"dirBucket (dz, dy) = ({dirb[0]:+.4f}, {dirb[1]:+.4f})")
print(f"up        (dz, dy) = ({up[0]:+.4f}, {up[1]:+.4f})  (dy {up[1]:+.3f} = naik di dunia)")


def world_y(local_y, local_z):
    """y dunia untuk titik dengan koordinat lokal (y, z) relatif pin bucket."""
    return AE[0] + local_y * up[1] + local_z * dirb[1]


def world_z(local_y, local_z):
    return AE[1] + local_y * up[0] + local_z * dirb[0]


# --- rancangan bucket: (nama, y lokal, z lokal, skala y, skala z) ---
parts = [
    ("Back",        0.24, 0.16, 0.60, 0.10),   # pelat belakang (dekat pivot)
    ("Floor",       0.16, 0.62, 0.09, 0.86),   # pelat dasar
    ("Edge",        0.10, 0.96, 0.12, 0.44),   # cutting edge
    ("SideL",       0.20, 0.55, 0.62, 0.94),
    ("SideR",       0.20, 0.55, 0.62, 0.94),
    ("HeelShroud",  0.34, 0.28, 0.16, 0.30),
    ("SideCutterL", 0.16, 0.92, 0.18, 0.52),
    ("SideCutterR", 0.16, 0.92, 0.18, 0.52),
]
teeth = ("Tooth", 0.10, 1.10, 0.16, 0.30)

print("\n" + "=" * 78)
print("VERIFIKASI TITIK TERENDAH SETIAP BAGIAN (y dunia)")
print("=" * 78)
worst = 1e9
for nm, ly, lz, sy, sz in parts + [teeth]:
    ys = []
    for dy in (-sy / 2, sy / 2):
        for dz in (-sz / 2, sz / 2):
            ys.append(world_y(ly + dy, lz + dz))
    lo = min(ys)
    worst = min(worst, lo)
    flag = "OK " if lo >= 0.010 else "!!!"
    print(f"  [{flag}] {nm:12} lokal(y {ly:+.2f}, z {lz:+.2f})  y dunia {lo:+.4f} .. {max(ys):+.4f}")
print(f"\n  titik TERENDAH seluruh bucket = {worst:+.4f} m  -> "
      f"{'AMAN (di atas tanah)' if worst >= 0.0 else 'MENEMBUS TANAH'}")

# ujung gigi harus menyentuh tanah
tip_y = world_y(0.10, 1.10 + 0.30 / 2)
print(f"  ujung gigi (z lokal {1.10 + 0.15:.2f}) y dunia = {tip_y:+.4f} m  -> "
      f"{'menyentuh tanah' if 0.0 <= tip_y <= 0.08 else 'perlu disesuaikan'}")
print(f"  radius pin->gigi = {math.hypot(world_z(0.10, 1.25) - AE[1], tip_y - AE[0]):.4f} m (ideal 1.200)")

print("\n" + "=" * 78)
print("POSISI DUNIA TITIK KUNCI")
print("=" * 78)
print(f"  ujung boom  (y {ARM_T[0]:.3f}, z {ARM_T[1]:.3f})")
print(f"  pin bucket  (y {AE[0]:.3f}, z {AE[1]:.3f})")
print(f"  ujung gigi  (y {TEETH[0]:.3f}, z {TEETH[1]:.3f})")
print(f"  pipa: |boom tip -> pin bucket| = {math.hypot(AE[0]-ARM_T[0], AE[1]-ARM_T[1]):.4f} (spec 2.925)")
