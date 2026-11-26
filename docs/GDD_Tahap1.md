# PROMPT PENGEMBANGAN GAME: Simulasi Mekanik Alat Berat — Tahap 1
### Working title: "Bengkel Alat Berat" (edugame perawatan Excavator Komatsu PC200-10M0)

> **Cara pakai:** dokumen ini ditulis sebagai prompt siap-tempel — bisa langsung kamu berikan ke AI coding assistant (misalnya Claude Code) untuk mulai membangun project Unity-nya, atau dipakai sendiri sebagai acuan/GDD (Game Design Document) singkat selama development.

---

## PERAN & KONTEKS

Kamu adalah asisten pengembang game yang membantu membangun **game simulasi edukasi 3D first-person**. Pemain berperan sebagai mekanik yang merawat unit alat berat — konsepnya mirip game "dokter-dokteran" (seperti Surgeon Simulator), tapi temanya perawatan preventif alat berat.

**Tujuan game:** melatih pemahaman prosedur perawatan (SOP) alat berat secara interaktif, sebagai media pembelajaran untuk mahasiswa/siswa teknik alat berat.

**Cakupan prompt ini (Tahap 1)** hanya tiga hal:
1. Aset 3D unit excavator **Komatsu PC200-10M0** dengan tata letak seakurat mungkin dengan unit asli
2. Player controller **first-person** + sistem interaksi dasar
3. Tiga prosedur perawatan: penggantian **Fuel Pre-Filter**, **Main Fuel Filter**, dan **Oil Filter**

Di luar itu (multiplayer, sistem scoring, unit lain, mode kerusakan acak, VR, dst) **belum masuk cakupan** — cukup dicatat sebagai future scope, jangan dikerjakan dulu di tahap ini.

---

## ASUMSI TEKNIS DEFAULT

*(Sesuaikan bagian ini kalau rencana kamu beda — bagian lain prompt ini tidak bergantung ketat pada pilihan berikut)*

| Aspek | Asumsi default |
|---|---|
| Engine | Unity (Universal Render Pipeline), C# — dokumentasi luas, ringan, umum dipakai untuk game edukasi mahasiswa |
| Platform | PC (Windows), kontrol keyboard + mouse |
| Gaya visual | 3D stylized/low–mid poly — proporsi & tata letak akurat, belum perlu detail permukaan foto-realistis |
| Environment | Satu unit excavator di area bengkel/workshop sederhana (lantai + rak alat), belum perlu environment kompleks |

---

## CAKUPAN TAHAP 1

**✅ Termasuk:**
- Model 3D unit Komatsu PC200-10M0 dengan part utama terpisah (bukan satu mesh solid)
- Player controller first-person + sistem "lihat & interaksi"
- 3 task perawatan interaktif (Pre Fuel Filter, Main Fuel Filter, Oil Filter)
- UI checklist & prompt interaksi dasar

**❌ Belum termasuk (future scope):**
- Sistem scoring/nilai, multiplayer, unit alat berat lain, random fault injection, VR

---

## 1. SPESIFIKASI UNIT: Komatsu PC200-10M0 (CE Series)

Data referensi untuk proporsi model 3D (varian CE yang dipasarkan di Indonesia/Asia Tenggara):

| Aspek | Nilai (referensi) |
|---|---|
| Kelas | Excavator hidraulik 20 ton |
| Mesin | Komatsu SAA4D107E-1 — 4 silinder, water-cooled, direct injection, turbocharged + aftercooled |
| Tenaga | 110 kW / 148 HP kotor @ 2.000 rpm (net 103 kW / 138 HP) |
| Berat operasi | ± 20,5 ton |
| Dimensi transport | P 9,49 m × L 2,8 m × T 3,04 m |
| Boom / Arm | 5,7 m / 2,9 m |
| Kapasitas bucket | 0,8 – 1,0 m³ |
| Undercarriage | Track shoe triple grouser 600 mm, 7 track roller/sisi, 2 carrier roller/sisi |
| Pompa hidraulik | 2 pompa, kombinasi 439 L/menit |

⚠️ **Catatan akurasi:** angka di atas cukup untuk referensi proporsi & skala aset, diambil dari materi publik Komatsu/United Tractors. Mesinnya perlu digarisbawahi: varian CE Asia Tenggara ini pakai mesin **4 silinder** (SAA4D107E-1) — beda dari kebanyakan unit PC200 di pasar lain yang biasanya 6 silinder, jadi proporsi engine bay-nya relatif lebih ringkas. Untuk detail dimensi presisi tiap komponen (posisi baut, ukuran tangki persis, dst), sebaiknya cross-check ke parts book/shop manual resmi PC200-10M0 kalau bisa diakses (kemungkinan tersedia lewat kampus mengingat koneksi Politeknik Astra ke Astra/United Tractors) — jangan jadikan angka di prompt ini satu-satunya acuan kalau tujuan akhirnya untuk penilaian formal.

---

## 2. TATA LETAK KOMPONEN UNIT (wajib diikuti untuk akurasi)

Excavator terdiri dari 2 bagian utama, terhubung lewat **swing circle** (bearing besar yang membuat bagian atas bisa berputar 360°):

### A. Upper structure (rumah/house) — bagian atas yang berputar
- **Kabin operator**: depan-kiri upper structure (saat menghadap arah attachment) — posisi ini memberi operator pandangan bebas ke kanan-depan tempat bucket bekerja
- **Fuel tank**: sisi kanan upper structure, umumnya di bagian depan-kanan (berseberangan dengan kabin)
- **Hydraulic tank**: sisi kanan juga, berdekatan dengan fuel tank tapi lebih ke belakang (dekat area engine bay), lengkap dengan sight gauge (kaca indikator level oli)
- **Engine bay**: bagian belakang upper structure, di bawah/depan counterweight — diakses lewat hood/penutup atas dan/atau side cover
- **Counterweight**: paling belakang, pemberat untuk mengimbangi beban attachment di depan
- **Attachment (boom–arm–bucket)**: menempel di depan-tengah upper structure lewat boom foot pin, dengan 3 hydraulic cylinder utama (boom cylinder, arm cylinder, bucket cylinder)

### B. Lower structure (undercarriage) — bagian bawah, tidak ikut berputar
- **Track frame**: rangka utama tempat semua komponen undercarriage menempel
- **Sprocket**: belakang tiap sisi track, terhubung ke travel motor (penggerak)
- **Idler**: depan tiap sisi track (roda pengarah, bukan penggerak)
- **Carrier roller**: 2 buah/sisi, menopang track bagian atas
- **Track roller**: 7 buah/sisi, menopang berat unit di bagian bawah track
- **Track shoe**: rantai/lempengan track yang menyentuh tanah (triple grouser 600 mm)
- **Center swivel joint**: di pusat swing circle, menyalurkan aliran hidraulik dari upper ke lower structure meski upper berputar

**Instruksi modeling:** buat tiap komponen di atas sebagai object terpisah (bukan digabung jadi satu mesh) — khususnya fuel tank, hydraulic tank, engine bay cover, dan area filter — supaya nanti bisa dianimasikan buka/tutup dan diberi collider untuk sistem interaksi.

*(Referensi visual unit ini sudah ditampilkan di chat — cek lagi kalau perlu foto tambahan saat modeling.)*

---

## 3. SISTEM FIRST-PERSON POV

- **Pergerakan**: WASD untuk jalan, mouse untuk look-around — FPS controller standar (Unity `CharacterController` atau berbasis `Rigidbody`)
- **Sistem interaksi**: pakai **raycast** (garis pandang virtual lurus dari tengah kamera, dipakai untuk mendeteksi objek yang sedang dilihat pemain) dalam jarak tertentu (misal 2–3 meter)
  - Kalau raycast kena objek bertag/berkomponen "Interactable", tampilkan prompt UI (contoh: *"Tekan [E] untuk buka access panel"*)
  - Beri highlight tipis (outline/glow) pada objek yang bisa diinteraksi
- **Batasan kamera**: tinggi mata standar dewasa (±1,6–1,7 m), collision dengan body excavator supaya pemain tidak tembus model
- *(Future scope)* mode "zoom/dekat" saat mengerjakan detail kecil seperti filter

---

## 4. SISTEM PERAWATAN — 3 PROSEDUR

Ketiga prosedur berikut memakai **pola gameplay yang sama** (biar konsisten & code-nya reusable), dengan variasi kecil sesuai karakteristik tiap filter. Detail di bawah adalah ringkasan umum praktik servis excavator kelas ini — sebelum dipakai sebagai materi ajar resmi, validasi ulang ke manual resmi PC200-10M0 atau instruktur bengkel kampus.

### 4.1 Fuel Pre-Filter (Water Separator)
**Lokasi umum:** di jalur bahan bakar sebelum feed pump, menempel di frame/bracket dekat fuel tank — biasanya punya mangkuk sedimen transparan di bagian bawah untuk melihat air/kotoran yang terpisah dari solar.

**Alur gameplay:**
1. Matikan mesin (safety check pertama sebelum task bisa dimulai)
2. Buka access panel/cover menuju area filter
3. Letakkan wadah penampung (drain pan) di bawah filter
4. Kalau ada sensor water-in-fuel: lepas konektornya dulu
5. Buka valve drain untuk buang air/sedimen dari mangkuk (kalau tipe filter 2-piece)
6. Lepas cartridge lama (putar berlawanan arah jarum jam)
7. Bersihkan dudukan (mounting base) dari sisa kotoran
8. Oles tipis solar/oli bersih ke seal/O-ring filter baru
9. Pasang filter baru: putar searah jarum jam sampai seal menyentuh dudukan, tambah ±3/4–1 putaran dengan tangan (**jangan pakai tool untuk mengencangkan** — poin edukasi: over-tighten bisa merusak seal)
10. Sambung kembali konektor sensor
11. **Priming/bleeding** sistem bahan bakar (pompa primer manual sampai terasa keras/penuh tahanan) — krusial, solar harus mengeluarkan udara dari sistem dulu sebelum mesin bisa hidup normal

### 4.2 Main Fuel Filter
**Lokasi umum:** menempel di engine, posisinya setelah pre-filter dalam alur bahan bakar (menyaring lebih halus sebelum masuk injection pump/common rail) — akses lewat hood/side cover engine bay.

**Alur gameplay:** sama seperti langkah 1–9 & 11 di atas, tanpa langkah drain valve/sensor (umumnya cartridge single-piece). Tetap wajib priming ulang di akhir.

**Poin edukasi tambahan untuk UI:** kebersihan ekstra penting di titik ini — sistem common rail sangat sensitif kotoran. Bisa tambahkan feedback negatif kalau pemain "menyentuh" area terbuka dengan tangan kotor (representasi kontaminasi).

### 4.3 Oil Filter (Engine Oil Filter)
**Lokasi umum:** menempel di blok mesin, tipe spin-on (filter kaleng, diputar langsung tanpa housing terpisah) — akses lewat engine bay.

**Alur gameplay:**
1. Matikan mesin, tunggu sampai suhu aman (representasikan lewat teks/jeda singkat — oli mesin panas kalau baru dipakai)
2. Buka access panel/hood ke engine bay
3. Buka drain plug/valve oli, alirkan oli lama ke drain pan (tunggu sampai tuntas menetes)
4. Lepas oil filter lama (putar berlawanan arah jarum jam)
5. Bersihkan dudukan filter di blok mesin
6. Oles tipis oli baru ke seal/gasket karet filter baru
7. Pasang filter baru dengan tangan (putar sampai seal menyentuh dudukan + ±3/4 putaran tambahan, tanpa tool)
8. Tutup kembali drain plug
9. Isi oli mesin baru lewat lubang pengisian sampai level sesuai
10. Cek level dengan dipstick (tongkat ukur oli)
11. Nyalakan mesin, idle sebentar, cek indikasi kebocoran di sekitar filter baru
12. Matikan mesin, cek ulang level oli dengan dipstick setelah oli turun ke oil pan

---

## 5. SISTEM GAMEPLAY & INTERAKSI UMUM

- **Checklist UI**: daftar langkah task yang sedang aktif, dengan indikator progress per langkah selesai
- **Validasi urutan**: kalau pemain lompat langkah (misal pasang filter baru sebelum melepas yang lama), beri feedback jelas ("Langkah X belum selesai") — arahkan ke langkah yang benar, jangan langsung dianggap gagal permanen
- **Sistem pemilihan part**: sediakan 2–3 pilihan filter yang mirip (1 benar sesuai kompatibilitas part, sisanya "jebakan" untuk model lain) — elemen edukasi soal ketelitian memilih spare part yang tepat
- **Feedback visual**: highlight objek aktif, animasi sederhana untuk buka/lepas/pasang (transform animation sederhana dulu, belum perlu rigging kompleks)

---

## 6. UI/UX DASAR

- Crosshair/reticle di tengah layar
- Prompt interaksi kontekstual (contoh: *"[E] Ambil filter baru"*)
- Panel checklist task di salah satu sisi layar
- Indikator kondisi part sederhana (merah = perlu diganti, hijau = sudah baru) saat pemain melihat ke part terkait

---

## 7. DEFINITION OF DONE — TAHAP 1

- [ ] Model 3D unit PC200-10M0 punya semua komponen utama (kabin, attachment, engine bay, fuel tank, hydraulic tank, undercarriage) sesuai tata letak di bagian 2, dengan ketiga titik filter jadi object terpisah + collider
- [ ] Player bisa bergerak first-person mengelilingi unit tanpa tembus model (collision berfungsi)
- [ ] Sistem raycast + prompt interaksi berfungsi di ketiga titik filter
- [ ] Ketiga alur task (Pre Fuel Filter, Main Fuel Filter, Oil Filter) bisa diselesaikan end-to-end sesuai urutan di bagian 4, dengan checklist UI yang update sesuai progress

---

## CATATAN PENUTUP

Karena ini game edukasi yang tata letak & prosedurnya perlu akurat, jangan tambah detail teknis (torque spec, kapasitas oli persis, interval jam servis) tanpa konfirmasi ke sumber resmi (manual servis Komatsu, dosen/instruktur bengkel). Angka umum di prompt ini cukup dipakai sebagai kerangka awal pengembangan, bukan acuan final.
