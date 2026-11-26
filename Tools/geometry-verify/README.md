# Verification Alat Geometri — Bengkel Alat Berat

Skrip ini memverifikasi **dimensi & bentuk unit** dari dump geometri Unity, tanpa membuka editor.
Dipakai untuk membuktikan klaim "sesuai spec OMM", bukan sekadar dilihat mata.

## Kenapa ada

Verifikasi mata (`vision`) dan AABB tanpa rotasi **pernah menyesatkan**:
balok boom yang dirotasi tergambar horizontal di AABB, sehingga boom gooseneck
terlihat "lurus". Yang benar: proyeksikan **8 sudut / sampel permukaan** objek,
putar dengan **quaternion dari dump**, baru digambar.

Tiga bug nyata yang tertangkap alat ini:
1. Unit membengkak jadi 12,08 × 4,57 × 4,37 m (seukuran PC800) karena root scale 1.3.
2. Boom keluar **menyamping di sumbu X** — nilai Z solver salah masuk slot pertama `Vector3`.
3. Bucket **menembus tanah** 0,44 m — bagian bucket ditaruh di `y` lokal negatif.

## Urutan pemakaian

```bash
# 0. regenerate dulu (menulis %TEMP%\bengkel-geometry.json)
"/c/Program Files/Unity/Hub/Editor/6000.3.22f1/Editor/Unity.exe" -batchmode -quit \
  -projectPath "<PROJECT_ROOT>" \
  -executeMethod BengkelAlatBerat.EditorTools.SceneCli.GenerateAndDump \
  -logFile "$LOCALAPPDATA/Temp/bengkel-preview/generate.log"
# sukses = EXIT 0 + log memuat "Kontrak scene OK — 26 nama interaktif lengkap"

PY="python"
cd Tools/geometry-verify
$PY render_ortho2.py unit     # 3 pandangan + laporan deviasi vs spec A/B/C
$PY render_boom_zoom.py       # zoom attachment + sudut tiap ruas boom
$PY side_check.py             # side view dengan limit sumbu eksplisit
$PY bucket_design.py          # cek titik terendah tiap bagian bucket
$PY compare_v12.py            # diagram OMM vs model, side-by-side
```

Prasyarat: Python 3.11 dengan `numpy`, `matplotlib`, `Pillow`, `pymupdf`
(untuk `compare_v12.py` yang membaca diagram OMM).

## Cara membaca hasil

| Keluaran | Target |
|---|---|
| `render_ortho2.py` → `height Y` | 3.045 (spec B/E), dev 0.000 |
| `render_ortho2.py` → `length Z` | 9.485 (spec A), dev < 0.08 |
| `render_ortho2.py` → `width X` | 2.700 (spec C), dev < 0.06 |
| `render_boom_zoom.py` → sudut ruas | akar **+45°**, ruas utama **−3°** (gooseneck) |
| `bucket_design.py` → titik terendah | gigi +0.020 (hanya ini yang menyentuh tanah) |

## Jebakan yang terbukti

- **Arah balok** harus dihitung dari **quaternion** dump:
  `axis = R(quaternion) · (0,0,1)`. Elevasi = `asin(axis.y)`. Jangan pakai AABB.
- **Slot `Vector3`.** Solver geometri bekerja di bidang `(z, y)`; `Vector3` menerima
  `(x, y, z)` sehingga koordinat Z masuk slot **ketiga**.
- **`Cyl(radius, height)` tinggi aktual 2×** — mesh silinder bawaan Unity setinggi 2 unit.
- **Objek dirotasi** (Beam) punya AABB lebih besar dari profilnya; verifikasi sudut
  jangan dilakukan dari AABB.
- **`Quad` = bidang (tebal 0)**, bukan kubus. Menganggapnya kubus membuat decal
  tampak sebagai balok yang melampaui lebar unit.
