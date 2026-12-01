# Bengkel Alat Berat — Prototype Tahap 1

Edugame simulasi perawatan **Komatsu PC200-10M0** (first-person) untuk calon media ajar instruktur bengkel.
GDD Tahap 1: [`docs/GDD_Tahap1.md`](docs/GDD_Tahap1.md).

## Aset PC200-10M0 skala 1:1 — scene inspeksi

Buka `Assets/_Project/Scenes/PC200-10M0_Inspeksi.unity` lalu **Play**: seret kiri untuk mengorbit, roda mouse untuk zoom, `F` untuk kembali. Prefab siap pakai: `Assets/_Project/Art/PC200-10M0/PC200-10M0.prefab`. Dimensi terverifikasi pada pose angkut, referensi per konfigurasi, GLB portabel, pratinjau dan hasil ukur ada di [dokumen aset](docs/pc200-10m0/README.md). Scene `Workshop` tetap memakai blockout v12 agar SOP dan titik interaksi tidak berubah.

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

## Status Tahap 1

| Milestone | Isi | Status |
|---|---|---|
| M0 | Repo + Git LFS + struktur | ✅ |
| M1 | Generator blockout unit + workshop + tangga/platform; FP controller; interaksi crosshair | ✅ |
| M2 | Step engine data-driven + prosedur Main Fuel Filter end-to-end | ✅ |
| M3 | Pre-Filter & Oil Filter | ✅ data SOP masuk katalog |
| M3.5 | Pendetailan aset (v6–v11): proporsi boom/arm, undercarriage, attachment, decal, kompartemen filter terpadu, air cleaner | ✅ |
| M3.6 | **Realisme geometri (v12)**: skala 1:1, boom gooseneck, undercarriage dari spec, bucket parametrik | ✅ 413 objek |
| M4 | Update isi 4 SOP dari OMM resmi | 🟨 berikutnya |
| M5 | Polish / swap low-poly, tekstur, feedback part | ⬜ |

## Yang sudah terbit dan yang belum

Repo ini terbit bertahap, dan potongan saat ini memuat **scene Kompartemen & Inspeksi** beserta
aset yang benar-benar direferensikannya: prefab `PC200-10M0`, FBX hasil ekspor, 27 material URP,
skrip orbit, uji `PC200ReplicaTests` / `PC200InspectionOrbitTests`, dan `docs/pc200-10m0/` untuk
kedua tampak itu.

Belum terbit: scene `PC200-10M0_Tahap3`, `PC200-10M0_Tahap4`, `PC200-10M0_Lengkap`, isi
`docs/pc200-10m0/tahap3/`, `tahap4/`, `unit-lengkap/`, dan generator Editor untuk tahap-tahap itu.
Rujukan ke bagian yang belum terbit sengaja dibiarkan apa adanya, bukan dihapus, supaya dokumen
tidak terlihat lebih lengkap dari isi repo.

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
  -projectPath "<PROJECT_ROOT>" \
  -executeMethod BengkelAlatBerat.EditorTools.SceneCli.GenerateAndDump \
  -logFile "<temp>/generate.log"
```

Sukses = exit 0 + log berisi `Kontrak scene OK — 26 nama interaktif lengkap`.
Dump geometri ditulis ke `%TEMP%\bengkel-geometry.json` (dipakai untuk verifikasi numerik posisi objek).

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

## Menambah / mengubah prosedur TANPA kode

Prosedur = asset ScriptableObject di `Assets/_Project/Data/Tasks/*.asset`.
Instruktur cukup buka asset-nya di Inspector: ubah urutan langkah, deskripsi, atau target objek.
Aturan yang harus dijaga:

- `TargetName` langkah harus sama dengan nama GameObject interaktif di scene (kontrak nama ada di `Content/SceneContract.cs`; test akan membentak kalau tidak cocok).
- Langkah `SelectPart` wajib punya minimal satu `DecoyParts`, dan semua nama part (benar + decoy) harus jadi objek nyata di scene.

Setelah mengubah `ProcedureCatalog.cs` (bootstrap data), jalankan ulang
**Tools → Bengkel Alat Berat → Create Missing Task Assets** untuk sinkron ke asset.

## Verifikasi tanpa Unity (core engine)

Logika step engine murni C# dan bisa dites tanpa Unity:

```bash
cd Tools/core-selftest
dotnet run
```

Harus keluar `HASIL: N PASS, 0 FAIL`.

Di dalam Unity: **Window → General → Test Runner**
- EditMode: `TaskEngineTests` (validasi mesin langkah + kontrak konten).
- PlayMode: `SceneSmokeTests` (wiring scene hasil generator; jalankan setelah Build Full Workshop Scene).

Hasil terakhir kedua suite diarsipkan di `docs/test-results/editmode-results.xml` (9/9 lulus) dan `docs/test-results/playmode-results.xml` (9/9 lulus).

## Arsitektur singkat

```
Tasks/     (asmdef murni)  TaskAction, StepSpec, TaskValidator, TaskVocab, TaskRuntimeBridge, TaskDefinition(SO)
Content/                   ProcedureCatalog (data SOP), SceneContract (kontrak nama)
Player/                    FirstPersonPlayer (CharacterController + Input System)
Interaction/               Interactable, InteractionSystem (raycast), SimpleHingedDoor, EngineSwitchController, HookedCoverController
UI/                        HudController (prompt/checklist/toast), CrosshairUI
Editor/                    BlockoutSceneGenerator (menu Tools > Bengkel Alat Berat)
Tests/                     EditMode + PlayMode
Tools/core-selftest/       self-test CLI tanpa Unity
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
- **Geometri**: foto lapangan + posisi titik servis di unit fisik. Sejak v12 kanal boom/arm
  memakai **nilai spec penuh** (`SpecBoomChord = 5.700`, `SpecArmLength = 2.925`, `UnitScale = 1.0`),
  sehingga koordinat di kode bisa dibandingkan langsung dengan OMM tanpa faktor kompromi.

## Batasan akurasi (penting untuk media ajar)

Prototype ini fidelity visual bertahap menuju ≥75% kemiripan siluet (iterasi v6–v12).
Yang **diukur** dan diverifikasi numerik: dimensi keseluruhan (A/B/C), sudut tiap ruas boom,
kontak tanah, dan panjang pin-to-pin boom/arm. Yang **dirancang, belum diukur**: kemiripan
siluet terhadap foto unit fisik, dan material/tekstur (masih warna solid).

Angka teknis (torque, nomor part) belum dimasukkan ke konten SOP dan **menunggu pembaruan SOP dari OMM**.
Isi langkah SOP saat ini masih versi bootstrap v0.1 — bukan kutipan langsung manual.
Logo resmi Komatsu = trademark, jadi decal yang dipakai teks font generik (pipeline siap bila aset resmi tersedia).
