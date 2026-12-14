---
status: approved-storyboard
chapter: 2
pelajaran: 2
unit: PC200-10M0
target: siswa SMK sederajat, pemula
---

# Chapter 2 — Behind the Covers: Kenali komponen di balik panel

![Peta Akses Servis — Chapter 2](visual/chapter-2.png)

**Tujuan:** siswa bisa memilih akses yang tepat untuk menemukan komponen, membedakan komponen yang berdekatan, dan menjelaskan hubungan dasar mesin, pompa hidraulik, control valve, dan swing motor. Chapter ini berhenti pada **buka akses → amati → identifikasi → tutup akses**. Tidak ada pekerjaan servis.

**Sambungan dari** [Chapter 1 — Introduction](chapter-1-storyboard.md): mulai di pos sisi kanan, dengan unit diam, mesin mati, dan semua akses tertutup. Arah kiri–kanan tetap dari posisi operator (OMM PEN01607-00, 1-7; PDF 8).[1] Batas tersebut adalah aturan simulasi, bukan prosedur keselamatan lengkap untuk unit asli.

> **Rute pengamatan:** ruang servis kanan → radiator kiri belakang → rumah filter udara kiri depan → kap mesin → dek atas. Rincian akses ada di bagian 2.

## 1. Panel storyboard

| Panel | Adegan dan sasaran | Aksi pemain — **WASD**, mouse, dan **E** | Umpan balik, perubahan keadaan & bukti lanjut |
|---|---|---|---|
| **01 — Briefing di pos kanan** | Unit yang sama dari Chapter 1, pintu tertutup. Tujuan pertama: cari akses ke kelompok filter. | Bidik panel kanan dan tekan **E**. | “Di chapter sebelumnya kamu mengenali bagian luar. Sekarang cari tahu apa yang tersembunyi di balik panel.” Contoh pertama mendemonstrasikan pola bidik → buka → amati. Pintu bergerak; kartu komponen belum otomatis terbuka. |
| **02 — Ruang servis kanan** | Sudut luar yang memperlihatkan kelompok filter dan pompa, bukan pandangan tembus panel. | Dengan `cover.right_service` terbuka, pilih filter BBM utama, pre-filter, filter oli mesin, dan pompa hidraulik melalui **E**. Dua kartu pembanding bersifat opsional. | “Bentuk tabung saja tidak cukup. Perhatikan kepala filter, mangkuk, dan posisinya terhadap pompa.” Memilih tetangga membuka kartunya di tutorial, tetapi tidak menuntaskan permintaan aktif. Empat target wajib dicatat; pintu dapat ditutup manual. |
| **03 — Kiri belakang: radiator** | Jalan mengitari buritan. Berhenti di pintu kiri belakang, bukan pintu di belakang kabin. | Buka `cover.radiator`, bidik inti radiator, lalu tutup pintu. | Tampilkan kartu “Radiator” setelah inti dipilih. Jika pintu lain dibuka untuk permintaan radiator: “Yang ini boks filter udara. Radiator ada di akses kiri belakang.” Pintu yang salah tidak memberi kredit, tetapi tidak mereset temuan sebelumnya. |
| **04 — Kiri depan: filter udara** | Pintu terpisah tepat di belakang kabin, di bagian kiri depan. | Buka `cover.air`, pilih **rumah filter udara**, lalu tutup pintu. | “Bandingkan kisi radiator dengan rumah filter udara yang bulat.” Yang dinilai adalah rumahnya; tutup, klem dan elemen tidak dibongkar. Lanjut setelah memilih rumah yang benar di balik pintunya. |
| **05 — Kap belakang: mesin** | Pemain tetap di lantai. Titik pengamatan di belakang unit menyiapkan tampilan dekat dari luar; bukan berdiri di atas track. | Buka `cover.engine_hood`, pilih badan mesin dan tutup kembali kap. | “Ini mesin diesel, bukan pompa hidraulik yang tadi kamu lihat dari sisi kanan.” Target mesin hanya aktif jika kap terbuka. Plug dan dipstick dapat terlihat, tapi **bukan aksi** Chapter 2. |
| **06 — Dek atas: valve dan swing motor** | Pilih **E — Amati dek** pada titik pengamatan dari luar unit. Kamera berpindah sementara ke tampilan atas yang netral. | Bidik bank control valve, lalu badan swing motor. Kembali ke posisi pemain lewat tombol **Kembali** atau **Esc**. | “Control valve mengarahkan aliran. Swing motor menggunakan tenaga hidraulik untuk memutar bangunan atas.” Rumah reduksi di bawah motor bukan jawaban yang sama. Tidak ada cover dek baru, akses panjat, atau potongan model yang berpura-pura membuka bagian unit. Lanjut setelah kedua target dipilih.[2][4][7] |
| **07 — Rangkuman dan tutup akses** | Kembali ke pos. Ringkasan satu jalur: **mesin menggerakkan pompa → pompa mengalirkan oli → control valve mengarahkan aliran → swing motor menggerakkan putaran bagian atas**. Diagram menunjukkan hubungan fungsi, bukan rute selang.[7] | Cocokkan fungsi katup dan motor. Tutup sendiri semua pintu atau kap yang masih terbuka sebelum kembali ke pos. | Tutorial selesai bila sembilan komponen inti dikenali, cek fungsi dijawab, dan akses tertutup melalui tindakan pemain. **Uji Mandiri** langsung terbuka. Teaser: “Di misi berikutnya, kita kembali ke pintu kanan untuk bekerja pada filter bahan bakar.” |
| **08 — Uji Mandiri dan pembahasan** | Spawn di pos latihan dekat sisi kiri, dengan unit dan akses dalam keadaan awal yang sama. Tujuan boleh dimulai dari zona mana pun. | Pilih akses dan komponen sesuai permintaan. Tampilan dekat mesin dan dek tetap tersedia tanpa label jawaban. Tutup akses saat selesai. | Tanpa panah, label, atau sorotan. Hasil muncul setelah kirim: akses yang benar, komponen yang tertukar, dan akses yang tertinggal terbuka. Pilihan **Ulangi**, **Latih zona**, dan **Lanjut Chapter 3**, tanpa penilaian waktu. |

**Aturan bantuan:** setelah contoh pertama, petunjuk tutorial hanya muncul jika diminta: **zona → ciri visual → sorotan singkat**. Dalam uji mandiri, target tetap bisa dipilih dan pandangan dekat tetap dapat digunakan, tetapi prompt hanya menyebut aksi netral, misalnya **E — Buka panel**, **E — Pilih**, atau **E — Amati**. Tidak ada nama jawaban sebelum memilih atau penanda warna benar/salah hingga sesi dikirim.

## 2. Peta akses dan keadaan

| ID akses | Letak pada replika | Perilaku yang harus dibuktikan saat implementasi | Referensi aset |
|---|---|---|---|
| `cover.right_service` | Sisi kanan | Buka hanya pintu ini; pilih target kanan dari luar, lalu pintu tertutup kembali menghalangi akses. | `RightServiceDoor` → `RightDoor` [3][6] |
| `cover.radiator` | Kiri belakang | Mengungkap radiator, bukan rumah filter udara atau seluruh paket pendingin. | `RadiatorDoor` → `RadiatorDoor` [3][6] |
| `cover.air` | Kiri depan, di belakang kabin | Mengungkap rumah filter udara; klem dan tutup rumah tidak mempunyai aksi di chapter ini. | `LeftAirDoor` → `AirDoor` [3][6] |
| `cover.engine_hood` | Kap belakang | Kap menjadi prasyarat untuk pemilihan mesin. Jika kap ditutup, tampilan dekat keluar dan target tidak lagi bisa dipilih. | `S4_HoodPivot` → `Hood` [5][6] |
| `view.upper_deck` | Titik pengamatan dari sisi unit | **Hanya kamera**, tanpa perubahan keadaan cover; saat keluar, kembalikan posisi dan sudut pandang pemain. | `S3_02_ControlValve` dan `S3_SwingMotorCast` [4][6] |

`E` pada cover **mengubah keadaan cover**, pada komponen **memilih target**, dan pada titik amati **mengubah sudut pandang**. Aktivasi komponen hanya berlaku dalam jangkauan atau tampilan dekat yang sah dan bila target terlihat; jangan menerima bidikan yang terhalang panel atau objek di depannya. Berpindah zona tidak menutup pintu atau mereset progres. Reset latihan mengembalikan posisi unit, status akses, mode pandang dan jawaban; reset **tidak** memberi kredit penutupan. Tidak ada mesin hidup, pengisian, drain, atau penggantian filter.

## 3. Kartu komponen

ID di bawah adalah identitas materi, tidak harus sama dengan nama mesh di Unity. Nama, fungsi dan ciri visual ditampilkan ringkas; warna atau posisi internal yang berasal dari foto lapangan bukan standar untuk semua PC200-10M0. Untuk kartu dan soal, bedakan jelas **fungsi menurut sumber Komatsu** dan **ciri pada replika**.

| ID materi | Kartu siswa: nama dan fungsi | Titik pilihan dan ciri model | Dasar |
|---|---|---|---|
| `c2.fuel_main` | **Filter BBM utama.** Menyaring partikel pada jalur bahan bakar agar tidak mencapai sistem injeksi. | `cover.right_service` → `R01_MainFuelFilter`. Tabung di area atas, berpita kuning pada model. Bedakan dari pre-filter bermangkuk; jangan menilai dengan warna saja. | OMM 4-67, PDF 376; replika [1][3] |
| `c2.fuel_pre` | **Pre-filter BBM.** Penyaringan awal bahan bakar. Kenali rakitan ini sebagai satu komponen tersendiri. | `cover.right_service` → `R02_PreFuelFilter`. Tabung di bawah filter utama, berkepala primer dan bermangkuk. | OMM 4-52–4-54, PDF 361–363; replika [1][3] |
| `c2.engine_oil_filter` | **Filter oli mesin.** Menyaring oli pelumas mesin, bukan solar atau oli hidraulik. | `cover.right_service` → `R03_EngineOilFilter`. Tabung tepat di bawah kepala filter di sebelah pompa. | OMM 4-50 dan 7-3, PDF 359 dan 444; replika [1][3] |
| `c2.hydraulic_pump` | **Pompa hidraulik utama.** Digerakkan mesin dan memasok aliran oli ke sistem hidraulik. | `cover.right_service` → `R06_EngineHydraulicPump`. Rumah cor berusuk dengan beberapa sambungan; pilih badan pompa, bukan filter atau selang. | Brosur hlm. 16; diagram fungsi Komatsu Gbr. 3; replika [2][3][7] |
| `c2.radiator` | **Radiator.** Membantu membuang panas dari cairan pendingin mesin. | `cover.radiator` → `L01_Radiator`. Pilih inti/kisi radiator, bukan panel. Oil cooler dan aftercooler disebut dalam OMM, tetapi tidak menjadi target di ruang replika ini. | OMM 4-59, PDF 368; brosur hlm. 16; replika [1][2][3] |
| `c2.air_cleaner` | **Rumah filter udara (*air cleaner*).** Menampung elemen yang menyaring udara masuk ke mesin. | `cover.air` → `L02_AirFilter`. Rumah silindris dengan tutup bundar dan klem. Elemen internal belum menjadi target. | OMM 4-16, PDF 325; replika [1][3] |
| `c2.engine` | **Mesin diesel.** Menyediakan tenaga mekanis untuk menggerakkan pompa hidraulik. | `cover.engine_hood` → `S4_EngineBlock`. Pilih kelompok mesin di tengah, bukan pelindung panas, peredam atau plug. | Brosur hlm. 16; diagram fungsi Gbr. 3; replika [2][5][7] |
| `c2.control_valve` | **Control valve — katup kontrol.** Mengarahkan aliran oli ke aktuator sesuai fungsi yang diminta. | `view.upper_deck` → `S3_02_ControlValve`. Bank memanjang dengan deret seksi dan fitting. Identifikasi tidak membutuhkan diagram per selang. | Diagram fungsi Gbr. 3; posisi dan bentuk pendekatan dari replika [4][7] |
| `c2.swing_motor` | **Swing motor — motor ayun.** Mengubah tenaga hidraulik menjadi putaran untuk menggerakkan bangunan atas melalui reduksi. | `view.upper_deck` → `S3_SwingMotorCast`. Pilih badan motor; `S3_SwingReductionCase` adalah rumah reduksi di bawahnya. Jangan pilih seluruh `S3_01_SwingMachinery` sebagai satu jawaban. | OMM 4-41, PDF 350; brosur hlm. 16; replika [1][2][4] |
| `c2.fuel_additional` **(opsional)** | **Filter BBM tambahan.** Kartu pembanding visual; nomenklatur dan kecocokan varian masih perlu dikonfirmasi. | `cover.right_service` → `R04_AdditionalFuelFilter`. Rumah logam di kanan bawah pada replika. | OMM 4-55, PDF 364, membahas *additional fuel prefilter*; kesesuaian objek foto bukan hasil verifikasi parts book [1][3] |
| `c2.water_separator` **(opsional)** | **Water separator.** Membantu memisahkan air dari bahan bakar. Tampilkan sebagai pembanding visual, bukan langkah drain. | `cover.right_service` → `R05_WaterSeparator`. Mangkuk bening pada replika, terpisah secara visual dari tubuh pre-filter. Jangan menyimpulkan fungsi sensor atau varian separator dari warna dan bentuk. | OMM 3-118 dan 4-70, PDF 177 dan 379; penamaan tepat objek ini terhadap varian OMM masih perlu konfirmasi [1][3] |

## 4. Uji mandiri: pertanyaan dan bukti

| ID soal | Perintah ke siswa | Bukti jawaban lulus |
|---|---|---|
| `C2-Q01` | “Temukan filter BBM utama, lalu pre-filter. Tunjukkan keduanya, bukan dua kali memilih filter yang sama.” | Buka `cover.right_service`, pilih `c2.fuel_main` dan `c2.fuel_pre` sesuai permintaan. Jika siswa sudah membuka akses di soal lain, cukup buktikan pilihan sah pada akses yang masih terbuka. |
| `C2-Q02` | “Tunjukkan filter yang menyaring oli mesin, lalu pompa yang memasok sistem hidraulik.” | Pilih `c2.engine_oil_filter` dan `c2.hydraulic_pump` di balik akses kanan. |
| `C2-Q03` | “Temukan radiator dan rumah filter udara. Apakah keduanya di balik pintu yang sama?” | Pilih `c2.radiator` lewat `cover.radiator` dan `c2.air_cleaner` lewat `cover.air`: dua akses berbeda. |
| `C2-Q04` | “Tunjukkan mesin yang memasok tenaga ke pompa.” | Buka `cover.engine_hood` dan pilih `c2.engine`, bukan knalpot atau tutup oli. |
| `C2-Q05` | “Tunjukkan komponen yang mengarahkan aliran, lalu yang menggerakkan putaran bagian atas.” | Masuk `view.upper_deck`, pilih `c2.control_valve` dan `c2.swing_motor`. Memilih badan reduksi tidak menyelesaikan pertanyaan. |
| `C2-Q06` | “Urutkan peran penggerak, pemasok aliran, pengarah aliran, dan penggerak putaran bagian atas.” | Cocokkan peran dengan `c2.engine` → `c2.hydraulic_pump` → `c2.control_valve` → `c2.swing_motor`. Tidak perlu menghafal rute selang. |
| `C2-Q07` | “Tutup akses yang kamu buka sebelum kembali ke pos.” | Semua cover tertutup saat siswa kembali; cover yang pernah dibuka harus pernah ditutup lewat tindakan pemain. Tidak ada kredit dari reset atau berpindah tampilan. |

**Tuntas** jika sembilan komponen inti ditemukan lewat akses yang benar, cek fungsi dijawab, dan semua cover ditutup berdasarkan tindakan siswa. Upaya memilih komponen keliru dicatat, tetapi siswa boleh memperbaiki pilihan sebelum mengirim. Dua kartu opsional **tidak memengaruhi** kelulusan. Tidak ada nilai kecepatan. Setelah tutorial, Chapter 3 dapat dipilih tanpa mensyaratkan nilai sempurna; hasil uji menyarankan bagian yang perlu diulang. Progres belajar dibawa ke chapter berikutnya, tetapi **keadaan fisik unit direset** agar misi selalu dimulai konsisten.

## 5. Batas produksi dan cek sebelum menulis aksi

- Gunakan prefab yang sama, sistem kartu Chapter 1, dan empat pivot akses yang sudah tersedia di scene inspeksi. Buat pengikatan interaksi first-person, batas bidikan, dan satu komponen tampilan dekat yang bisa dipakai ulang; jangan membawa tombol pintas kamera dari scene inspeksi.[6]
- Verifikasi dari kamera pemain bahwa pintu salah tidak memberi jalan ke komponen, pintu tertutup benar-benar menghalangi bidikan, dan dua panel kiri tidak tumpang tindih. Cocokkan empat mekanisme akses dengan ID; uji buka/tutup hanya mengubah akses yang dituju.
- Verifikasi bentuk pembeda filter utama/pre-filter dan target valve/motor/reduksi dengan sudut pandang nyata. Bila ciri sulit terlihat dari lantai, gunakan sudut dekat netral dari akses yang benar. Jangan memperjelas target dengan memindahkan geometri atau membuat pintu dek fiktif.
- Bedakan **identifikasi aset** dari **materi servis sahih**. Brosur mencantumkan sistem filtrasi tambahan dengan water separator sebagai opsi, bukan perlengkapan wajib semua unit.[2] Identitas tepat kedua objek tambahan pada replika perlu dicocokkan dengan foto dan parts book konfigurasi yang dipakai. Jangan menguji identitas yang belum pasti. Untuk Chapter 3, audit draf SOP lama terhadap OMM dan konfirmasi instruktur sebelum membuat aksi; storyboard ini tidak menyetujui urutan, alat, maupun spesifikasi servis.
- Catat bahwa penyederhanaan alur energi memakai diagram excavator umum Komatsu, bukan diagram hidraulik lengkap PC200-10M0. Tidak perlu memodelkan jalur fluida, tekanan, animasi mesin hidup, tangga, atau pembongkaran di chapter ini.[7]

**Lanjut:** [Chapter 3 — Servis filter bahan bakar](chapter-3-storyboard.md).

## Sumber

[1] Komatsu, Operation & Maintenance Manual PC200-10M0, PEN01607-00, C50001 ke atas (salinan lokal; halaman cetak dan halaman PDF pada kartu)
[2] https://www.komatsu.jp/en/-/media/home/worldwide-website/asia_b/download_crawlerexcavators/pc200-10m0.pdf?hash=9B12FF9CF49DDD68EA329E9981D33496&rev=e2b9c8c3941447528cf0a9c567e1aa36 — Komatsu, PC200-10M0 Hydraulic Excavator, CEN00916-01, hlm. 16 (mesin, hidraulik, swing) dan hlm. 20 (perlengkapan standar dan opsional)
[3] Proyek, peta tiga ruang servis dan foto referensi; bukti letak serta tampilan pada replika, bukan pemetaan OEM
[4] Proyek, sumber foto dan batas dek atas: bank control valve, swing motor dan rumah reduksi
[5] Proyek, sumber foto dan batas kompartemen di bawah kap mesin
[6] Proyek, kemampuan inspeksi paket prefab lengkap; bukan tes gameplay first-person
[7] https://www.komatsu.jp/en/-/media/home/aboutus/innovation/technology/techreport/2010/en/163_e_07.pdf?hash=9378F3952757E206311E30B43787E480&rev=9c63700adb2c4e7bbf37db3dad5f4bcd — Komatsu Technical Report, Vol. 56 No. 163 (2010), Introduction of Komatsu genuine hydraulic oil KOMHYDRO HE, Gbr. 3, hlm. 37 (diagram umum excavator; bukan sirkuit PC200-10M0)
