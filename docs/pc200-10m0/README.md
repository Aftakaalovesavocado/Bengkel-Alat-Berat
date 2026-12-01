# PC200-10M0 — aset inspeksi skala 1:1

**Buka di Unity:** `Assets/_Project/Scenes/PC200-10M0_Inspeksi.unity` → **Play**. Seret kiri untuk mengorbit, seret kanan untuk menggeser pusat pandang, roda mouse untuk zoom. `1` atau `F` kembali ke perspektif depan-kiri, `2` tampak kiri, `3` belakang-kanan. Tiang hitam-putih di luar unit berukuran 1 meter; tiap segmen 10 cm.

**Prefab:** `Assets/_Project/Art/PC200-10M0/PC200-10M0.prefab`. Tarik dengan `Scale (1,1,1)`. Origin ada di tanah tepat di bawah sumbu swing. Di Unity: Y ke atas, depan unit ke −Z, kabin di sisi +X. FBX dan material URP berdampingan dengan prefab. `PC200-10M0.glb` di folder dokumen ini adalah model portabel dengan material dan hierarki yang sama, tanpa studio atau mistar.

## Kompartemen servis berdasarkan foto lapangan

Untuk melihat isi unit tanpa mencari panelnya di Hierarchy, buka `Assets/_Project/Scenes/PC200-10M0_Kompartemen.unity`. Di **Play**, tombol `4`, `5`, `6` memilih kanan (enam komponen servis), kiri belakang (radiator saja), dan kiri depan di belakang kabin (air filter). Prefab utama tetap dalam pose tertutup. Lihat [peta komponen dan berkas inspeksi](kompartemen/README.md).

## Konfigurasi yang direplikasi

Ini konfigurasi unit pada **Operation & Maintenance Manual Komatsu PEN01607-00**, bagian 5-2 (halaman PDF 401), dalam **pose angkut**: panjang 9.485 mm, lebar 2.700 mm, tinggi perlengkapan dan kabin 3.045 mm, shoe 600 mm.[2] Brosur CE CEN00916-01 hlm. 17 memperlihatkan varian selebar 2.800 mm dengan track gauge 2.200 mm serta atap kabin 3.040 mm; ukuran varian tersebut **tidak** dipakai menggantikan ukuran manual proyek.[1][2]

| Bagian | Target | Dasar |
|---|---:|---|
| Selubung luar saat terlipat (P × L × T) | 9,485 × 2,700 × 3,045 m | OMM 5-2 [2] |
| Panjang track / jarak antar pusat idler–sprocket | 4,070 / 3,275 m | OMM 5-2 [2] |
| Lebar shoe / jarak sumbu track | 0,600 / 2,100 m | OMM 5-2; gauge diturunkan dari lebar luar dikurangi satu shoe [2] |
| Ground clearance rangka tengah / radius ayun ekor | 0,465 / 2,835 m | OMM 5-2; radius diukur radial, bukan panjang buritan [2] |
| Boom / arm antar pin | 5,700 / 2,925 m | Brosur Komatsu hlm. 16, 18–19 [1] |
| Bucket GP *new-shaped*, 5 gigi, lebar luar dengan side cutter | 1,185 m | Pilihan nominal 0,80 m³, brosur hlm. 19 [3] |
| Running gear per sisi | 45 shoe triple-grouser, 7 track roller, 2 carrier roller | Brosur hlm. 16 [1] |

## Apa yang diukur dan apa yang masih pendekatan

`PC200ReplicaTests` memuat prefab yang disimpan, membaca **vertex mesh yang diimpor Unity** dan mengubahnya ke koordinat dunia. Uji ini tidak memakai ukuran yang hanya ditulis di Inspector, collider, atau ukuran gambar render. Pengujian lain memeriksa pusat pin, radius counterweight, lebar bucket, material URP, dan referensi scene. Rincian hasil eksekusi ada di `verifikasi.json`.

Profil boom dan stick diikuti dari siluet samping pose angkut; ujung depan merupakan **bagian belakang stick tempat pin silinder**, bukan gigi bucket. Rangka, kabin, jok, wiper, panel, louvre, silinder, selang, dan bucket dimodelkan ulang sebagai geometri. Dinding bucket melengkung dan terbuka; lima gigi dan side cutter terpisah dari selubung utamanya. Nama merek berupa teks biasa, bukan berkas logo OEM.

**Batas:** yang dicocokkan secara numerik adalah ukuran di tabel, bukan setiap permukaan, ketebalan las atau posisi baut unit fisik. Proporsi panel, rute selang, interior kabin, lokasi engsel dan geometri bagian kecil merupakan rekonstruksi visual. Kapasitas bucket adalah nama konfigurasi, bukan hasil ukur volume mesh. Ini bukan CAD OEM, model fabrikasi, atau simulasi hidraulik. Pivot `UpperStructure → BoomPivot → ArmPivot → BucketPivot` dapat dipilih, tetapi linkage, silinder dan selang tidak memiliki IK. `Workshop.unity`, titik servis dan SOP lama sengaja tidak diganti.

## Menghasilkan ulang

- Sumber mesh: `Tools/pc200-replica/`. Gunakan Blender 4.5 LTS (atau Python 3.11 dengan `bpy==4.5.3` di lingkungan terpisah). Jalankan `blender -b -P Tools/pc200-replica/build.py` dari root proyek. Skrip mengeluarkan FBX, palet dan GLB. `preview.py` merender ulang GLB yang telah diekspor, bukan model tiruan untuk gambar.
- Unity: **Tools → Bengkel Alat Berat → Aset PC200-10M0 → Bangun prefab dan scene inspeksi**. Mode batch: `-executeMethod BengkelAlatBerat.EditorTools.PC200ReplicaAsset.Build`. Pengguna biasa tidak perlu menjalankan generator karena prefab dan scene sudah tersimpan.
- Unity Test Runner: `PC200ReplicaTests` (EditMode), `PC200InspectionOrbitTests` dan `SceneSmokeTests` (PlayMode). Pengukuran berlaku hanya pada pose angkut dengan panel tertutup.

## Sources

[1] https://www.komatsu.jp/en/-/media/home/worldwide-website/asia_b/download_crawlerexcavators/pc200-10m0.pdf?hash=DF41B00FAF30174DDEC62E97A9E04806&rev=e2b9c8c3941447528cf0a9c567e1aa36 — Komatsu, PC200-10M0, Hydraulic Excavator, pp. 16–19
[2] file:///E:/Kerja/OJT-Magang/Document%20Unit/Excavator/OMM%20PC200-10M0%202021%20PEN01607-00.pdf — Komatsu, Operation & Maintenance Manual PEN01607-00, 5-2 (PDF p. 401)
[3] https://www.komatsu.jp/en/worldwide/PDF/PC200-10M0.pdf — Komatsu, PC200-10M0, tabel opsi bucket (hlm. 19)
