# Bengkel Alat Berat — edugame perawatan Komatsu PC200-10M0

Edugame simulasi perawatan **Komatsu PC200-10M0** (first-person) untuk calon media ajar instruktur bengkel.
GDD Tahap 1: [`docs/GDD_Tahap1.md`](docs/GDD_Tahap1.md).

Proyek berjalan di dua jalur yang sengaja dipisah. **Workshop** adalah blockout bengkel + SOP interaktif
(fokus mekanik permainan). **Aset PC200-10M0** adalah replika 1:1 untuk inspeksi dan pengenalan titik
servis. Scene aset tidak mengubah SOP, quest, atau titik interaksi di Workshop.

## Coba demo Windows 64-bit

### Chapter 4 · Latihan servis

Unduh bab yang ingin dimainkan. Ekstrak setiap ZIP ke folder terpisah, lalu jalankan aplikasi di dalamnya.

| Demo Windows x64 | Versi | Aplikasi |
|---|---|---|
| [Bab 1 · Filter oli mesin](https://github.com/Aftakaalovesavocado/Bengkel-Alat-Berat/releases/tag/chapter-4-bab-1-v1.1) | v1.1 | `Chapter4-OilFilter.exe` |
| [Bab 2 · Servis dek](https://github.com/Aftakaalovesavocado/Bengkel-Alat-Berat/releases/tag/chapter-4-bab-2-v1.0.1) | v1.0.1 | `Chapter4-Bab2.exe` |
| [Bab 3 · Final Drive dan Outer Air Filter](https://github.com/Aftakaalovesavocado/Bengkel-Alat-Berat/releases/tag/chapter-4-bab-3-v1.0.1) | v1.0.1 | `Chapter4-Bab3.exe` |

[Panduan memulai tiap bab dan checksum](docs/pembelajaran/chapter-4-demo.md) · [Storyboard awal](docs/pembelajaran/chapter-4-storyboard.md)

### Chapter 3 · Fuel Workshop v3.0.1

[**Unduh Chapter 3**](https://github.com/Aftakaalovesavocado/Bengkel-Alat-Berat/releases/tag/chapter-3-v3.0.1) · [Kontrol dan perbedaan ketiga misi](docs/pembelajaran/chapter-3-v3.0.1.md)

Ekstrak ZIP dan jalankan `Chapter3-FuelWorkshop.exe`. Pilih **Main Fuel Filter**, **Fuel Pre-Filter** atau **Additional Filter**, lalu mulai latihan. Ketiganya memakai satu bengkel dengan Uji Mandiri terpisah. Demo ini dijalankan terpisah dari Chapter 2.

### Chapter 2 · Di balik panel

[**Unduh Chapter 2 v1.1**](https://github.com/Aftakaalovesavocado/Bengkel-Alat-Berat/releases/tag/chapter-2-v1.1) · [Panduan v1.1](docs/pembelajaran/chapter-2-v1.1.md) · [Arsip versi pertama](docs/pembelajaran/chapter-2-v1.md)

**Pembaruan v1.1:** jika hasil ujian gagal tersimpan, biarkan game terbuka dan pilih **Coba simpan lagi** setelah masalah penyimpanan teratasi. Untuk pindah versi, tutup game lama dan gunakan folder baru tanpa menyalin progres.

Ekstrak seluruh ZIP, jalankan `Chapter2.exe`, lalu pilih **Mulai di pos kanan**. Tekan `E` pada pintu untuk membukanya, kemudian arahkan bidikan ke komponen dan tekan `E` lagi untuk mencatat temuan. Untuk mengulang tur luar unit, pilih **Kunjungi Chapter 1**. Di paket Chapter 2, Chapter 3 hanya berupa pengantar.

![Latihan mengenali komponen di balik panel](docs/pembelajaran/visual/chapter-2-v1.png)

### Chapter 1 · Kenali unit dari luar

[**Unduh Chapter 1 V2**](https://github.com/Aftakaalovesavocado/Bengkel-Alat-Berat/releases/tag/chapter-1-v2) · [Panduan V2](docs/pembelajaran/chapter-1-v2.md) · [Buku 11 komponen](docs/pembelajaran/buku-komponen.md) · [Arsip V1](docs/pembelajaran/chapter-1-demo.md)

Ekstrak ZIP dan jalankan `Chapter1.exe` tanpa Unity. Sebelum berjalan, pilih ukuran teks atau buka buku komponen. Tekan `F11` untuk beralih ke layar penuh. Saat latihan, pilih komponen dengan `E` lalu tekan `B` untuk membaca ciri dan fungsinya. Buku tidak tersedia selama Uji Mandiri.

![Pratinjau layar persiapan dan buku komponen Chapter 1 V2](docs/pembelajaran/visual/chapter-1-v2.png)

**Jelajahi storyboard:** [1 · Keliling unit](docs/pembelajaran/chapter-1-storyboard.md) → [2 · Di balik panel](docs/pembelajaran/chapter-2-storyboard.md) → [3 · Filter bahan bakar](docs/pembelajaran/chapter-3-storyboard.md) → [4 · Inspeksi oli](docs/pembelajaran/chapter-4-storyboard.md).

## Scene dalam proyek pengembangan

| Scene | Isi | Kontrol |
|---|---|---|
| `Chapter1_Walkaround.unity` | Demo V1 dan V2: kenali komponen dari luar dan ikuti uji mandiri. Scene sumber tidak disertakan. | `WASD` + mouse, `E` periksa, `F` detail track, `H` petunjuk |
| `Chapter2_BehindTheCovers.unity` | Chapter 2: buka empat akses, amati dek dan tunjuk sembilan komponen inti. Uji Mandiri 7 soal. [Storyboard](docs/pembelajaran/chapter-2-storyboard.md) | `E` buka/tutup atau pilih, `F` detail, `Q` lembar soal, `Esc` kembali, `Tab` menu, `F11` layar penuh |
| `Chapter3_FirstMission.unity` | Rancangan awal Chapter 3: dua kartu kerja (filter BBM utama dan pre-filter), masing-masing dengan tutorial dan Uji Mandiri. [Storyboard](docs/pembelajaran/chapter-3-storyboard.md) | `E` pilih benda, klik tindakan, `F` lihat dekat, `Q` kartu kerja, `Tab` menu, `F11` layar penuh |
| `PC200-10M0_Inspeksi.unity` | Replika 1:1 pose angkut di studio, tiang mistar 1 m di luar unit | seret kiri orbit, seret kanan geser, roda zoom, `1` `2` `3`, `F` |
| `PC200-10M0_Kompartemen.unity` | Tiga kompartemen servis: kanan (enam komponen), radiator kiri belakang, air filter kiri depan | `4` `5` `6`, `1`/`F` |
| `PC200-10M0_Tahap3.unity` | Titik servis: dek atas (swing machinery, control valve), bawah mesin (drain oli mesin & swing terpisah), tuas tangki BBM, tutup tangki hidraulik | `7` `8` `9` `0`, `E` `M` `S`, `H` |
| `PC200-10M0_Tahap4.unity` | Kompartemen mesin: kap belakang dan plug pengisian oli mesin (leher tetap di mesin) | `4` `E` `P` `2` |
| `PC200-10M0_Lengkap.unity` | Satu unit dengan akses Tahap 1–4 sekaligus; prefab `UnitLengkap/PC200-10M0_Lengkap.prefab` | `4` `8` `K` `L` `R` |
| `Workshop.unity` | Blockout workshop + SOP interaktif + HUD checklist (dibuat lewat menu generator) | `WASD` `Shift` `E` `Esc` |

Dokumen tiap aset ada di `docs/pc200-10m0/`: inspeksi (`README.md`), `kompartemen/`, `tahap3/`,
`tahap4/`, `unit-lengkap/`. Tabel mencakup proyek pengembangan; lihat **Yang sudah terbit dan yang belum** untuk isi repo ini.

## Status pekerjaan

| Milestone | Isi | Status |
|---|---|---|
| M0 | Repo + Git LFS + struktur | ✅ |
| M1 | Generator blockout unit + workshop + tangga/platform; FP controller; interaksi crosshair | ✅ 413 objek |
| M2 | Step engine data-driven + prosedur Main Fuel Filter end-to-end | ✅ |
| M3 | Pre-Filter & Oil Filter masuk katalog | ✅ 3 SOP / 35 langkah |
| M3.5 | Pendetailan aset (v6–v11): proporsi boom/arm, undercarriage, attachment, decal, kompartemen filter, air cleaner | ✅ |
| M3.6 | **Realisme geometri (v12)**: skala 1:1, boom gooseneck, undercarriage dari spec, bucket parametrik | ✅ |
| A1 | **Aset inspeksi 1:1**: prefab + FBX + 27 material URP, scene `Inspeksi` & `Kompartemen`, GLB portabel, dokumen aset | ✅ |
| A2 | **Titik servis**: Tahap 3 (dek atas, bawah mesin, tangki) + Tahap 4 (kompartemen mesin, plug pengisian) | ✅ |
| A3 | **Satu unit lengkap** Tahap 1–4 + prefab gabungan `UnitLengkap` | ✅ |
| M4 | Isi SOP dari OMM resmi (ganti konten bootstrap v0.1) | 🟨 berikutnya |
| M5 | Polish / swap low-poly, tekstur, feedback part | ⬜ |

Status di atas mengikuti isi proyek, bukan rencana: setiap baris ✅ punya berkasnya dan uji yang
menyertainya (lihat bagian **Verifikasi**).

## Aset PC200-10M0 skala 1:1 — scene inspeksi

Buka `Assets/_Project/Scenes/PC200-10M0_Inspeksi.unity` lalu **Play**: seret kiri untuk mengorbit,
roda mouse untuk zoom, `F` untuk kembali. Prefab siap pakai: `Assets/_Project/Art/PC200-10M0/PC200-10M0.prefab`.
Dimensi terverifikasi pada pose angkut, referensi per konfigurasi, GLB portabel, pratinjau dan hasil
ukur ada di [dokumen aset](docs/pc200-10m0/README.md). Scene `Workshop` tetap memakai blockout v12
agar SOP dan titik interaksi tidak berubah.

## Bukti verifikasi geometri

Kiri-atas: diagram spec OMM sebagai pembanding. Kiri-bawah: model v12 diproyeksikan dari
*dump* geometri Unity dengan skala 1:1, garis putus-putus = spec B/E `3.045` m. Kanan: zoom
attachment, sudut tiap ruas boom dihitung **dari quaternion objek** — bukan dari AABB, yang
sudah terbukti menyesatkan (lihat `Tools/geometry-verify/`).

> Angka judul panel (`9.551` panjang, `2.740` lebar) adalah **hasil ukur AABB**, bukan nilai
> spec. Nilai spec tetap `9.485` / `2.700`; selisih 0,066 dan 0,040 masih di dalam toleransi
> 0,08 / 0,06 yang dipakai pemeriksa.

![Verifikasi geometri v12 - model vs diagram spec OMM](docs/v12-geometry.png)

Side view dengan limit sumbu eksplisit (Z -7,4..3,4 | Y -0,6..3,6), dipakai untuk memastikan
tidak ada bagian yang menembus tanah atau melampaui batas unit:

![Side view model v12](docs/v12-side-view.png)

## Yang sudah terbit dan yang belum

**Tersedia di GitHub:** Workshop, A1 (Inspeksi dan Kompartemen), serta **A2 bagian pertama — [titik servis Tahap 3](docs/pc200-10m0/tahap3/README.md)**. Scene Tahap 3 memuat dek atas, pelat akses bawah mesin, tuas bahan bakar dan bagian atas tangki hidraulik. Buka scene langsung dari folder `Assets/_Project/Scenes/`.

**Demo Windows:** Chapter 4 Bab 1–3 sebagai paket terpisah, Chapter 3 Fuel Workshop v3.0.1, Chapter 2 v1.1 dan versi pertama, Chapter 1 V2 dan arsip V1. Storyboard merekam rancangan awal, bukan daftar fitur setiap rilis.

**Perkembangan versi terpadu v1.2.0 (belum tersedia untuk diunduh di sini):**

| Bagian | Materi menurut panduan pengajar |
|---|---|
| Chapter 4 · Bab 1 | Filter oli mesin, akses dek dan kolong, keputusan serah terima atau laporan. |
| Chapter 4 · Bab 2 | Servis dek dengan lembar terpisah untuk Hydraulic Tank Breather dan oli swing. |
| Chapter 4 · Bab 3 | Pemeriksaan kedua sisi Final Drive dan pekerjaan Outer Air Filter berbasis kondisi. |
| Chapter 5 · Bengkel Bebas | Eksplorasi tanpa prasyarat, skor atau pembukaan ujian. Sesi direset saat keluar. |

**Belum diterbitkan:** Tahap 4 (kap mesin dan plug oli), unit gabungan Tahap 1–4, serta scene sumber Chapter 1–5. Arsip uji proyek lengkap bukan daftar aset yang tersedia di repo publik.

## Cara menjalankan pertama kali

1. Install **Unity Hub** → install **Unity 6000.3.22f1** (versi di `ProjectSettings/ProjectVersion.txt`) dengan modul *Windows Build Support*.
2. Buka Unity Hub → **Add project from disk** → pilih folder ini.
   - Saat pertama dibuka Unity akan me-resolve package (`Input System`, `URP`). Jawab **Yes** jika ditanya mengaktifkan backend Input System baru.
3. Menu **Tools → Bengkel Alat Berat → Build Full Workshop Scene**.
   - Ini membuat `Assets/_Project/Scenes/Workshop.unity`: unit blockout, workshop, tangga mobile, player, UI, dan tiga task asset.
4. Tekan **Play**. Kontrol: **WASD** jalan, **Shift** lari, **mouse** lihat, **E** interaksi, **Esc** lepas kursor.

> **Quest sedang DIPENDING** (`TaskRuntimeBridge.autoStartFirstTask = false`): checklist HUD disembunyikan saat idle
> dan SOP tidak auto-start, sampai fase penulisan skrip dimulai. Ini disengaja (fokus ke aset).

## Regenerate blockout

Menu yang sama bisa dijalankan ulang kapan saja — scene dibuat ulang dari nol secara deterministik.
Hanya unit saja: **Tools → Bengkel Alat Berat → Generate Blockout Unit**.

Regenerasi headless (CI/verifikasi tanpa buka editor):

```bash
"/c/Program Files/Unity/Hub/Editor/6000.3.22f1/Editor/Unity.exe" -batchmode -quit \
  -projectPath "<root proyek>" \
  -executeMethod BengkelAlatBerat.EditorTools.SceneCli.GenerateAndDump \
  -logFile "<temp>/generate.log"
```

Sukses = exit 0 + log berisi `Kontrak scene OK — 26 nama interaktif lengkap`.
Dump geometri ditulis ke `%TEMP%\bengkel-geometry.json` (413 objek; dipakai untuk verifikasi numerik posisi objek).

## Verifikasi geometri (wajib setelah menyentuh dimensi)

Semua koordinat generator ditulis dalam **meter asli** (`UnitScale = 1.0`), jadi angka di
dalam kode bisa langsung dibandingkan dengan spec OMM. Setelah regenerate, jalankan
pemeriksa berikut dengan dump di `%TEMP%\bengkel-geometry.json`:

1. **Dimensi keseluruhan** — hitung AABB seluruh objek unit: tinggi harus 3.045
   (spec B/E), panjang ≈ 9.485 (spec A), lebar ≈ 2.700 (spec C, gauge 2.100 + shoe 0.600).
2. **Arah sumbu balok** — untuk setiap `Beam` (boom/arm/silinder), hitung sumbu +Z-nya
   dari **quaternion** di dump. Ini yang membuktikan boom gooseneck: ruas akar
   elevasi **+45°**, ruas utama **−2,98°** (turun). Jangan menilai bentuk boom dari
   AABB atau dari render mata saja — keduanya pernah menyesatkan di v12.
3. **Kontak tanah** — titik terendah unit harus 0.000 (grouser track), dan titik
   terendah bucket harus ≥ 0.010 (hanya gigi, di +0.020).

Alat bantu: `Tools/geometry-verify/` (`compare_v12.py`, `side_check.py`, `render_ortho2.py`,
`bucket_design.py`) dan `Tools/pc200-replica/` untuk uji portabilitas prefab.

Jebakan yang pernah terjadi (jangan diulang):

- **Skala warisan.** `rootT.localScale = 1.3` dulu membesarkan seluruh unit 30% —
  panjang jadi 12,08 m (PC800, bukan PC200). Dimensi final **hanya** benar kalau
  semua helper menulis koordinat meter asli dan parent bertipe scale 1.
- **Slot sumbu tertukar.** Solver geometri bekerja di bidang `(z, y)` (kiri–kanan
  angka = Z). `Vector3` menerima `(x, y, z)`, jadi nilai Z solver WAJIB masuk slot
  ketiga. Tertukarnya sempat membuat boom keluar menyamping di sumbu X.
- **`Cyl()` tinggi 2×.** Mesh silinder bawaan Unity tingginya 2 unit, jadi
  `Cyl(radius, height)` menghasilkan tinggi aktual **2 × height**.
- **Sumbu lokal bucket.** Bucket diorientasikan `LookRotation(pin → gigi)`, sehingga
  koordinat anak yang `+Y` lokal selalu naik menjauhi tanah. Menaruh bagian bucket di
  `y` lokal negatif membuat bucket menembus tanah.

## Verifikasi (uji otomatis)

Tiga jalur. Yang pertama jalan tanpa Unity, dua sisanya lewat Test Runner atau batchmode.

1. **Core step engine, tanpa Unity**

   ```bash
   cd Tools/core-selftest
   dotnet run
   ```

   Harus keluar `HASIL: N PASS, 0 FAIL`.

2. **EditMode — 28 uji**: `TaskEngineTests` (9), `PC200ReplicaTests` (5), `PC200Stage3Tests` (4),
   `PC200Stage4Tests` (4), `PC200CompleteTests` (3), `PC200ServiceBayTests` (3).

3. **PlayMode — 18 uji**: `PC200Stage3PlayTests` (9), `PC200InspectionOrbitTests` (3),
   `PC200Stage4PlayTests` (3), `PC200CompletePlayTests` (2), `SceneSmokeTests` (1).

Batchmode (tanpa membuka editor):

```bash
"/c/Program Files/Unity/Hub/Editor/6000.3.22f1/Editor/Unity.exe" -batchmode -nographics \
  -projectPath "<root proyek>" -runTests -testPlatform EditMode \
  -testResults "<dir>/editmode-results.xml" -logFile "<dir>/editmode.log"
```

Hasil uji arsip: `docs/test-results/editmode-results.xml` (28 uji) dan `docs/test-results/playmode-results.xml` (18 uji).
Keduanya dari eksekusi terakhir pada salinan proyek bersih: **28/28 dan 18/18 lulus**.
Uji ini memeriksa hitungan geometri, kontrak nama scene, wiring interaksi, dan perilaku kamera —
bukan kenyamanan pengguna atau kebenaran isi SOP.

## Menambah / mengubah prosedur TANPA kode

Prosedur = asset ScriptableObject di `Assets/_Project/Data/Tasks/*.asset`.
Instruktur cukup buka asset-nya di Inspector: ubah urutan langkah, deskripsi, atau target objek.
Aturan yang harus dijaga:

- `TargetName` langkah harus sama dengan nama GameObject interaktif di scene (kontrak nama ada di `Content/SceneContract.cs`; test akan membentak kalau tidak cocok).
- Langkah `SelectPart` wajib punya minimal satu `DecoyParts`, dan semua nama part (benar + decoy) harus jadi objek nyata di scene.

Setelah mengubah `ProcedureCatalog.cs` (bootstrap data), jalankan ulang
**Tools → Bengkel Alat Berat → Create Missing Task Assets** untuk sinkron ke asset.

## Arsitektur singkat

```
Tasks/     (asmdef murni)  TaskAction, StepSpec, TaskValidator, TaskVocab, TaskRuntimeBridge, TaskDefinition(SO)
Content/                   ProcedureCatalog (data SOP), SceneContract (kontrak nama)
Player/                    FirstPersonPlayer (CharacterController + Input System)
Interaction/               Interactable, InteractionSystem (raycast), SimpleHingedDoor, EngineSwitchController, HookedCoverController
UI/                        HudController (prompt/checklist/toast), CrosshairUI
Art/                       PC200InspectionOrbit, PC200Stage3Inspection, PC200Stage4Inspection, PC200CompleteUnit / Inspection / Guide
Editor/                    BlockoutSceneGenerator, SceneCli, GeometryDumper (menu Tools > Bengkel Alat Berat)
Tests/                     EditMode (6 suite) + PlayMode (4 suite) + UnitLengkap/PlayMode (1 suite)
Tools/core-selftest/       self-test CLI tanpa Unity
Tools/geometry-verify/     pemeriksa dump geometri (dimensi, sumbu balok, kontak tanah)
Art/PC200-10M0/            prefab, FBX, 27 material URP, PaintPalette, UnitLengkap/
docs/pc200-10m0/           dokumen aset: inspeksi, kompartemen, tahap3, tahap4, unit-lengkap
```

Prinsip: **prosedur adalah data**, validator generik menolak langkah salah urutan dengan pesan edukatif
(tidak pernah gagal permanen), dan seluruh teks UI berbahasa Indonesia.

## Geometri unit (v12) — semua dari spec OMM

Konstanta di `BlockoutSceneGenerator` memakai nama spec apa adanya (`SpecOverallLength`,
`SpecTailSwing`, `SpecBoomChord`, ...) supaya bisa ditelusuri ke halaman manual. Yang penting:

| Bagian | Nilai | Sumber |
|---|---|---|
| Tinggi total (kabin & apex boom) | 3.045 m | spec B = E |
| Panjang total | 9.485 m | spec A (titik terdepan = ujung boom; bucket terlipat) |
| Lebar total | 2.700 m | spec C = gauge 2.100 + shoe 0.600 |
| Tail swing radius | 2.835 m | spec F |
| Track: panjang / tumbler c-c | 4.070 / 3.275 m | spec G / H |
| Ground clearance | 0.465 m | spec |
| Boom (one-piece, pin-to-pin) | 5.700 m | datasheet Komatsu |
| Arm (pin-to-pin) | 2.925 m | datasheet Komatsu |
| Jumlah track shoe | 48 / sisi (pitch 188,5 mm) | turunan: keliling loop / pitch 190 |

**Boom = gooseneck 2 ruas.** Ruas akar naik **+45°**, lalu ruas utama **−2,98°** (sedikit turun),
dengan knee di 23% panjang profil. Boom lurus **tidak bisa** memenuhi spec A *dan* B
sekaligus — itu alasan fisik tekukan ini ada, bukan sekadar gaya.

Titik kunci (meter, ruang lokal unit):

```
BoomFootPin    (0, 1.732, -1.001)
BoomKneePos    (0, 2.735, -2.004)
BoomTipPos     (0, 2.493, -6.650)   <- titik terdepan, A = 2.835 + 6.650 = 9.485
ArmEndPos      (0, 0.354, -4.655)   <- pin bucket, |tip-armEnd| = 2.925
BucketTeethPos (0, 0.020, -5.808)   <- gigi, |armEnd-teeth| = 1.200; hanya ini yang menyentuh tanah
```

## Sumber kebenaran data & geometri

- **Data servis** → OMM resmi `PEN01607-00` (PC200-10M0, 457 hlm). Halaman kunci:
  - `p321` Maintenance Schedule Table (Items of Service)
  - `p325` Air cleaner (pintu belakang kiri; **cover 4 hook**, elemen luar + dalam, vacuator valve)
  - `p359` Engine oil + oil filter (oil pan **18 liter**, tunggu oli dingin)
  - `p361` Fuel prefilter (tutup valve tangki, drain cup transparan, konektor WIFS, O-ring baru)
  - `p376` Fuel main filter (bleeding plug bertekanan)
  - `p401` Spesifikasi (19.800 kg; 9.485 × 2.700 × 3.045 mm; track 600 mm; tail swing 2.835; tumbler centers 3.275; track length 4.070; ground clearance 465)
  - `p402` Working ranges (reach 9.860; depth 6.515; height 10.065)
  - `p446` Oli/fuel/coolant
- **Mesin**: SAA4D107E, **4 silinder** (terkonfirmasi OMM — flag lama varian CE 4 vs 6 silinder selesai).
- **Geometri**: sepenuhnya dari spec OMM sejak v12 (`SpecBoomChord = 5.700`, `SpecArmLength = 2.925`,
  `UnitScale = 1.0`), jadi koordinat di kode bisa dibandingkan langsung dengan manual tanpa faktor
  kompromi. Susunan kompartemen dan titik servis mengikuti foto lapangan dan keterangan pengguna,
  bukan gambar teknik OEM.

## Batasan yang harus ikut disebut

- **Konten SOP masih bootstrap v0.1.** Tiga prosedur (`PF` 11 langkah, `MF` 9, `OF` 15) ditulis dari
  GDD, bukan kutipan manual. M4 = mengganti isinya dengan halaman OMM. Torque, nomor part, dan
  volume belum dimasukkan.
- **Air cleaner** sudah ada sebagai komponen di kompartemen dan dibahas di dokumen aset, tetapi
  belum menjadi prosedur di katalog.
- **Yang diukur** = geometri unit (envelope, sudut tiap ruas boom, kontak tanah, pin-to-pin) dan
  wiring scene. **Yang masih desain, belum diukur** = kemiripan siluet terhadap foto unit fisik
  (target ≥75%), material/tekstur (masih warna solid), ukuran internal kompartemen, ulir, sudut
  buka, dan jalur selang.
- **Tanpa penilaian kompetensi.** Scene aset tidak menghasilkan skor, tidak menilai kesiapan kerja,
  dan tidak menggantikan penilaian instruktur.
- **Logo OEM**: decal memakai teks generik karena merek adalah trademark; pipeline siap bila aset
  resmi tersedia.
