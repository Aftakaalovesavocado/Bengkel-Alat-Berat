---
status: approved-storyboard
approved_on: 2026-12-02
chapter: 4
pelajaran: [5, 6]
unit: PC200-10M0
target: siswa SMK sederajat, pemula
---

# Chapter 4 — Inspection & Oil Service: Kenali oli, periksa hasil

**Tujuan akhir:** siswa dapat membedakan empat sistem oli (**mesin, swing, hidraulik, dan final drive**), memilih titik servis yang sesuai, lalu menyelesaikan simulasi penggantian **oli dan filter oli mesin** sampai pemeriksaan akhir. Brosur Komatsu mencantumkan keempatnya secara terpisah; ini tidak berarti metode pengecekan atau oli yang digunakan sama.[1][2]

**Sambungan dari** [Chapter 3 — First Mission](chapter-3-storyboard.md): siswa sudah bisa membaca kartu kerja, mengenali filter, dan kembali ke pos tanpa meninggalkan pintu terbuka. Mulai lagi dengan PC200-10M0 yang sama, unit diam, mesin mati, dan seluruh akses tertutup. Referensi visual final drive merujuk balik ke [Chapter 1 — Introduction](chapter-1-storyboard.md).[7][8]

**Lingkup rilis pertama:** Pelajaran 5 memperkenalkan keempat sistem; Pelajaran 6 hanya mensimulasikan servis oli dan filter **mesin**. Swing dapat menyusul setelah titik servisnya divalidasi. Hidraulik dan final drive ditampilkan sebagai inspeksi/peta, **bukan** misi penggantian. Tidak ada fisika fluida, operasi alat berat, atau panduan bagi siswa untuk melakukan servis pada unit asli tanpa instruktur.

> Publikasi ini memuat storyboard teks. Urutan adegan dan interaksi dijabarkan pada tabel di bawah.

## 1. Panel storyboard

| Panel | Adegan / sasaran | Aksi pemain | Umpan balik, keadaan & syarat lanjut |
| --- | --- | --- | --- |
| **01 — Briefing: empat sistem** | Pos kanan, unit tertutup, kartu kerja **Inspeksi titik oli**. Dua wadah dan filter baru belum dipakai. | Baca tujuan dan pilih untuk melihat satu area; gunakan **WASD**, mouse, dan **E** seperti chapter sebelumnya. | “Tutup pengisian, alat ukur level, dan titik pengurasan punya tugas yang berbeda. Jangan mulai dengan membuka semuanya.” Tutorial mengenalkan satu kelompok setiap kali; di uji mandiri rute bebas. |
| **02 — Mesin: tiga zona** | Filter oli mesin di balik pintu kanan; plug pengisian dan dipstick di balik kap; titik drain pada tampilan bawah. | Buka akses yang diperlukan, tunjuk **filter**, **titik isi**, **dipstick**, lalu **drain mesin** pada tampilan dekat dari luar unit. Pada pelajaran peta, cukup identifikasi; tidak perlu melepas apa pun. | “Filter bukan mulut pengisian. Dipstick dipakai untuk membaca level.” Klik drain swing tidak memberi kredit drain mesin. Penutup tertutup memblokir target di baliknya.[1][3][4] |
| **03 — Swing: dek dan bagian bawah** | Dari titik pengamatan, tampilan dek menunjukkan leher pengisian/rakitan swing; tampilan bawah menampilkan pasangan drain pada model. | Cocokkan titik isi swing dengan drain swing yang berbeda dari drain mesin. Kartu mengenalkan dipstick swing lewat diagram konseptual, bukan pemeriksaan level aktif. | “Keduanya tampak berdekatan di model, tapi bukan drain yang sama.” Saat menguji peta, beri penanda bahwa susunan kedua drain adalah rekonstruksi, bukan posisi OEM yang dihafal.[1][3] |
| **04 — Hidraulik: tutup bukan breather** | Pandangan dekat pelat atas tangki hidraulik, diakses dari titik amati di lantai. | Bedakan **tutup pengisian** dari **breather**. Cocokkan cara membaca level dengan kartu **sight gauge tangki**, tanpa menebak posisi gauge pada mesh. | “Tutup dan breather bersebelahan, tetapi tidak saling menggantikan.” Keduanya hanya target pengenalan. Drain/gauge yang belum dipetakan tidak bisa diklik atau dibuka.[1][3] |
| **05 — Final drive: kiri dan kanan** | Dari sisi track seperti Chapter 1. Tunjukkan rumah final drive, bukan gigi sprocket; kartu menampilkan skema umum titik isi/cek dan drain. | Identifikasi rumah **kiri** dan **kanan**. Pilih alat baca yang sesuai dari kartu pembanding, tanpa membuka plug atau menggerakkan track. | “Final drive punya rumah per sisi. Lokasi plug servis belum dimodelkan untuk latihan.” Setelah semua target peta lulus, **Uji Mandiri Pelajaran 5** terbuka dan pemain dapat mengambil kartu kerja berikutnya.[1][2][8] |
| **06 — Mulai misi oli mesin** | Misi baru; akses ditutup saat mulai. Pos kanan dan meja kit menggunakan pola Chapter 3. | Baca kartu kerja, konfirmasi kesiapan/temperatur simulasi, pilih **filter oli mesin dan kit oli yang cocok**, lalu siapkan penampung pada titik mesin. | Mesin mati belum otomatis berarti siap servis. Salah kit, salah drain, atau wadah belum ditempatkan memblokir tindakan. Tampilan bawah berasal dari titik amati, bukan menyuruh pemain merangkak ke bawah unit.[1][7] |
| **07 — Kuras & ganti filter mesin** | Dua sudut dekat: area drain bawah dan kelompok filter di balik pintu kanan. | Buka akses bawah, jalankan aksi pengurasan virtual pada target mesin, lalu tutup **drain secara eksplisit**. Ganti kartrid filter oli di sisi kanan dengan kit yang dipilih. | Status **oli lama sudah dikuras**, **drain tertutup**, dan **filter baru terpasang** terpisah. Status penampung menunjukkan oli bekas secara virtual. Menutup pelat akses bukan menutup drain; perpindahan kamera tidak mengubah pekerjaan.[1][5] |
| **08 — Isi & baca level awal** | Kap terbuka; plug, leher pengisian, dan dipstick menjadi target terpisah. | Lepas plug mesin, pilih **Isi oli mesin**, baca dipstick virtual, lalu pasang plug dan kembalikan dipstick. | Pengisian diblokir jika drain belum tertutup atau filter belum siap. Level rendah/dalam rentang/tinggi diberi indikator yang bisa dibaca tanpa menghafal liter. Kap tidak boleh memberi kredit pemasangan plug otomatis. Tutup kap sebelum pemeriksaan virtual.[1][4][5] |
| **09 — Periksa ulang & serah terima** | Panel **Mulai pemeriksaan virtual**, tanpa kontrol starter. Jika diperlukan, tampilan dekat yang sama dipakai untuk pengecekan akhir. | Jalankan siklus uji abstrak; setelah status kembali **mesin mati dan siap diperiksa**, baca ulang level, periksa indikator kebocoran pada area filter dan drain, pulihkan semua akses, bereskan penampung, dan laporkan hasil. | Tidak ada lulus hanya karena level awal benar. Bila level di luar rentang atau ada indikasi bocor: **Hentikan & laporkan / Ulangi latihan**, tanpa serah terima sukses. Pada jalur normal, komponen dan cover harus tertutup melalui tindakan pemain, bukan reset.[1][5][7] |
| **10 — Uji mandiri & penutup arc** | Pilih **Peta empat sistem** atau **Servis oli mesin** dari menu, dengan kondisi awal yang sama seperti tutorial masing-masing. | Kerjakan tanpa panah, sorotan, atau label jawaban. Kartu kerja, tindakan netral, dan titik amati tetap tersedia. | Pembahasan per kategori: **sistem & titik**, **persiapan**, **hasil penggantian**, **level & kebocoran**, **penutupan**. Tampilkan ringkasan satu arc: mengenal unit → membuka akses → misi filter → inspeksi dan servis oli mesin. |

## 2. Peta sistem: mana yang sudah ada, mana yang belum

ID adalah usulan identitas materi, bukan skrip yang sudah dibuat. Titik yang belum terlihat jelas pada replika tidak boleh menjadi soal “klik di mana” di tampilan 3D. Untuk perbandingan, gunakan kartu netral yang sama di tutorial dan uji, tanpa label jawaban pada kartu ujian.

| Sistem | Yang boleh dipilih di pelajaran peta | Cara cek level yang dikenalkan | Cakupan simulasi & rujukan |
| --- | --- | --- | --- |
| **Mesin** | `c4.engine_filter` (`R03_EngineOilFilter`); `c4.engine_fill` (plug/leher `S4_EngineOilFillerPlug` / `S4_EngineOilFillerNeck`); `c4.engine_dipstick` (`S4_Dipstick`); `c4.engine_drain` (`S3_EngineOilDrain`). | Dipstick mesin. Pada aset sekarang dipstick masih visual. | **Misi lengkap dirancang, belum diimplementasi.** OMM 3-124 (PDF 183) dan 4-50–4-51 (PDF 359–360); pelat akses dan jarak antar titik adalah representasi replika.[1][3][4][5] |
| **Swing** | `c4.swing_fill` (`S3_SwingFillerCap` / `S3_SwingFillerNeck`) dan `c4.swing_drain` (`S3_SwingOilDrain`), hanya untuk mengenali pasangan pada replika. | Dipstick swing, berbeda dari dipstick mesin. Model mempunyai detail `S3_SwingDipstickTube_and_eye`, bukan mekanisme pembacaan. | **Identifikasi dulu.** OMM 4-63 dan 4-65 (PDF 372, 374). Jangan gunakan posisi relatif kedua drain di model sebagai jawaban lokasi OEM. Misi penggantian menyusul setelah referensi drain dan alat ukur cocok.[1][3][5] |
| **Hidraulik** | `c4.hyd_fill` (`S3_BreatherYellow`, walau nama mesh memakai “Breather”, ini **tutup pengisian**), dan `c4.hyd_breather` (`S3_BreatherSilver`). | Sight gauge tangki dari kartu skematik, bukan titik 3D yang sudah terverifikasi. | **Identifikasi saja.** OMM 3-121–3-122 (PDF 180–181), 4-72 (PDF 381) dan 4-87–4-89 (PDF 396–398). Jangan menyeragamkan proses dengan mesin: OMM mencantumkan prasyarat tekanan dan beberapa lokasi drain; belum dipetakan ke replika.[1][3] |
| **Final drive** | `c4.fd_left`, `c4.fd_right`: zona rumah penggerak di muka tengah, bukan tepi bergigi `Sprocket_L` / `Sprocket_R`. | Bukaan cek/isi pada rumah final drive, dipelajari lewat kartu skematik; bukan dipstick atau sight gauge. | **Peta dua sisi saja.** OMM 4-64 dan 4-74 (PDF 373, 383). Titik plug, orientasi servis, wadah, dan aksi pelepas belum tervalidasi pada aset; jangan membuat plug palsu untuk soal.[1][2][8] |

## 3. Gerbang misi oli mesin dan hasil yang harus terlihat

| ID rancangan | Syarat untuk maju | Bukti yang dicatat / respons bila gagal |
| --- | --- | --- |
| `eng.ready` | Kartu kerja aktif; konfirmasi kondisi aman dari profil latihan. | `service_ready` berubah hanya saat pemain mengonfirmasi kondisi yang sesuai. Belum siap: tindakan kerja diblokir, tidak ada tombol untuk memaksa lanjut. |
| `eng.prepare` | Identifikasi filter dan drain **mesin**; kit oli/filter dan jenis alat sesuai kartu; penampung terpasang di titik benar. | Tampilkan label kit dan wadah tepat di bawah target. Komponen atau kit swing/hidraulik tidak diterima, walau bentuk atau warna mirip. |
| `eng.drain` | Akses bawah terbuka; wadah benar; kesiapan sudah lulus. | Kuras = status oli lama berpindah ke penampung virtual. Setelah itu pemain harus menutup katup; `drain_closed_confirmed` hanya dari tindakan menutup katup. Menutup pelat tidak boleh otomatis memberi kredit. |
| `eng.filter` | Drain telah ditutup dan kondisi kerja sesuai profil; pintu kanan terbuka. | Kartrid lama lepas, dudukan tetap; persiapan dudukan dan kartrid baru sah, kemudian kartrid baru terpasang. Gunakan target badan filter, bukan kelompok `R03` beserta head. |
| `eng.refill` | Drain tertutup, filter terpasang, kap terbuka, dan plug dilepas eksplisit. | Status isi berubah hanya untuk oli mesin. Dipstick virtual menunjukkan **rendah / dalam rentang / tinggi**, tidak memakai liter atau debit fisik. Mengubah level setelah pemeriksaan membuat bukti pemeriksaan lama tidak berlaku. |
| `eng.initial_check` | Tahap isi tercatat; pembacaan diambil dari dipstick mesin. | Catat pembacaan awal secara terpisah. Isi saja tidak cukup. Level di luar rentang harus ditangani sebelum pemeriksaan; cek tidak diumumkan lulus saat belum dibaca. |
| `eng.virtual_check` | Level awal sesuai; plug/dipstick dipulihkan; kap ditutup; UI konfirmasi pemeriksaan di pos. | Jalankan **pemeriksaan virtual**, bukan memasukkan akses pengoperasian mesin. Setelah unit kembali ke keadaan cek yang sah, buka mode pemeriksaan akhir; data bacaan lama tidak menggantikan bacaan ulang. |
| `eng.final_check` | Siklus uji selesai, unit dalam kondisi cek; pemilihan ulang dipstick mesin dan dua titik inspeksi visual (filter, drain). | Ambil bacaan baru. Status indikator **belum diperiksa / tidak ada indikasi / ada indikasi bocor** harus tercatat pada kedua titik. Level tidak sesuai atau bocor memblokir serah terima; berhenti/lapor atau ulang setelah pembahasan. |
| `eng.handover` | Hasil akhir lulus; semua akses yang dibuka kembali tertutup; plug dan dipstick telah dikembalikan; wadah/alat dibereskan. | Serah terima selesai, debrief muncul. Tutup akses kerja bawah/pelat sesudah inspeksi akhir; perpindahan kamera, timeout, dan reset tidak memberi kredit atau menyimpan kondisi palsu. |

**Aturan interaksi:** **E** memilih target atau membuka daftar tindakan konteks. Pemain memilih maksudnya sendiri; jangan memakai satu tombol yang selalu menjalankan aksi “yang benar berikutnya”. Tampilan dekat untuk bawah, dek, dan ruang mesin dimulai dari titik amati; kembali ke tempat semula tanpa mengubah keadaan fisik. Semua status pengisian/temperatur/pemeriksaan hanya state simulasi; jangan mengubahnya menjadi instruksi servis lapangan.

## 4. Uji mandiri dan penutup pembelajaran

| Uji | Tugas pemain | Bukti **Tuntas** |
| --- | --- | --- |
| `C4-I1` — Mesin | Temukan filter, plug isi, dipstick, dan drain **mesin** (bukan swing). | Empat ID mesin dipilih pada akses yang tepat. |
| `C4-I2` — Swing | Cocokkan tempat isi swing di dek dan drain swing pada tampilan bawah. | Dua ID swing berbeda dari ID mesin. |
| `C4-I3` — Hidraulik | Tunjukkan tutup isi dan breather tangki, lalu pilih prinsip cek level yang sesuai. | Dua ID hidraulik dan pilihan **sight gauge** dari kartu. Tidak perlu mencari gauge yang belum dimodelkan. |
| `C4-I4` — Final drive | Tunjukkan rumah kiri dan kanan serta bedakan dari sprocket. | Dua ID final drive dipilih; kartu **cek lewat bukaan pada rumah** cocok, bukan dipstick/gauge. |
| `C4-I5` — Cek akhir peta | Kelompokkan cara membaca level: mesin, swing, hidraulik, final drive. Tutup akses yang dibuka. | Dipstick **masing-masing** untuk mesin dan swing, sight gauge untuk tangki hidraulik, bukaan cek untuk final drive. Tidak ada akses terbuka atau kredit dari reset.[1] |
| `C4-M1` — Misi oli mesin | Lakukan misi dari persiapan sampai serah terima pada kondisi normal; skenario opsional untuk latihan laporan bocor. | Semua gerbang `eng.*` terbukti. Pada skenario gagal, **Hentikan & laporkan** dicatat sebagai keputusan benar tetapi **bukan** unit lulus servis atau serah terima. |

Uji masing-masing pelajaran terbuka segera setelah tutorialnya selesai. Tidak ada skor waktu. Bantuan tutorial turun dari **zona → ciri → sorotan**; uji mandiri hanya menampilkan tujuan dan kontrol netral. Ringkasan akhir menampilkan progres **Chapter 1–4**, bukan sertifikat kompetensi. Menu akhir: **Ulangi inspeksi**, **Ulangi misi**, atau **Kembali ke peta arc**. Siswa tidak wajib mendapat nilai sempurna untuk meninjau materi.

## 5. Audit OMM dan batas produksi sebelum aksi Unity

- **Jangan salin urutan draf `OF` begitu saja.** Katalog lama menaruh penutupan drain setelah penggantian filter; OMM 4-50 menutup drain sebelum langkah filter. Kartu desain membedakan menutup katup dari menutup pelat, dan menempatkan pelat terakhir sebagai konfirmasi setelah pemeriksaan. OMM juga mencantumkan persiapan kartrid mesin yang tidak bisa disalin dari larangan isi awal filter BBM utama di Chapter 3. Tidak ada liter, spesifikasi pelumas, angka pengencangan, atau aturan persiapan rinci yang dikunci ke gameplay sebelum profil/OMM ditinjau instruktur.[1][6][7]
- **Pertahankan geometri yang ada.** Paket sekarang mempunyai engsel kap, plug mesin yang bisa dilepas, dan dua drain visual. Pintu servis kanan sudah membuka akses ke filter. Tambahan minimum: collider/ID terpisah, objek kit/penampung, status filter terpasang, dipstick dan panel hasil, penempatan plug, serta satu komponen kamera netral yang bisa dipakai ulang.[3][4][5]
- **Jangan memakai kemudahan scene inspeksi sebagai penilaian.** Di demo, menutup kap memasang kembali plug dan menutup pelat mengembalikan posisi drain. Dalam misi, pemain harus melakukan setiap tindakan itu sendiri; aksi tutup panel diblokir bila komponen masih belum dipulihkan. Jangan menyelipkan modul penilaian ke scene inspeksi yang sudah ada.[5]
- **Uji sebelum dianggap siap:** pilih drain swing ketika misi mesin aktif; coba isi dengan drain terbuka; coba tutup kap sebelum memasang plug; cek bahwa bacaan awal tidak memenuhi cek akhir; cek bocor/tinggi/rendah menahan serah terima; pastikan reset serta pergantian pandangan tidak menyelesaikan langkah, dan uji mandiri bebas sorotan. Tinjau keterlihatan target dari lantai atau tampilan dekat sebelum dinilai.
- **Backlog terpisah:** swing — verifikasi titik drain/dipstick, lalu pertimbangkan skenario level dan penggantian; hidraulik — verifikasi gauge, titik drain, prasyarat serta profil alat; final drive — verifikasi plug, posisi servis dan kedua rumah pada unit rujukan. Bukan pengganti bukti bahwa bab ini siap untuk praktik bengkel nyata.[1][3]

**Status:** storyboard, peta referensi dan kriteria uji. Belum ada aksi, scene, data tugas, atau kode Unity yang dibuat/diubah untuk chapter ini.

## Sumber

[1] Komatsu, Operation & Maintenance Manual PC200-10M0, PEN01607-00 (C50001 ke atas), salinan lokal; halaman cetak dan PDF dicatat per topik
[2] https://www.komatsu.jp/en/worldwide/PDF/PC200-10M0.pdf — Komatsu, PC200-10M0 Hydraulic Excavator, CEN00916-01, hlm. 16, empat kelompok kapasitas pelumas; bukan sumber angka untuk simulasi
[3] Proyek, Tahap 3: dasar visual dan batas rekonstruksi titik oli swing, dua drain dan bagian atas tangki hidraulik
[4] Proyek, Tahap 4: plug dan dipstick mesin dalam ruang mesin
[5] Proyek, mekanisme inspeksi prefab lengkap dan perilaku penutupan/reset demo
[6] Proyek, draf katalog OF; bukan SOP yang telah ditinjau
[7] Proyek, storyboard Chapter 3 yang disetujui
[8] Proyek, storyboard Chapter 1: rumah final drive versus sprocket
