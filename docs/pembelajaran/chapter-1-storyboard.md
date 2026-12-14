---
status: storyboard-publik
chapter: 1
pelajaran: 1
unit: PC200-10M0
target: siswa SMK sederajat, pemula
---

# Chapter 1 — Introduction: Kenali unit dari luar

![Peta Walkaround — Chapter 1](visual/chapter-1.png)

**Tujuan akhir:** setelah satu putaran mengelilingi unit, siswa dapat menentukan depan–belakang dan kiri–kanan dari sudut pandang operator, menunjukkan komponen utama, serta membedakan bagian undercarriage yang letaknya berdekatan.

**Lingkup:** satu unit PC200-10M0 utuh dan diam, mesin mati, panel tertutup. Pemain berjalan mengelilingi unit di lantai bengkel; tidak mengoperasikan mesin, naik ke kabin, masuk ke bawah unit, atau membongkar komponen. Ini batas simulasi di chapter ini, bukan daftar lengkap syarat keselamatan untuk bekerja pada unit asli.

**Rute latihan:** pos depan-kiri → attachment → kabin → sisi track kiri → buritan → pos akhir di sisi kanan.

Rute tersebut adalah arahan, bukan jalur paksa. *Kiri* dan *kanan* mengacu pada operator menghadap depan dalam orientasi acuan, dengan sprocket di belakang; tidak berubah ketika kamera atau pemain berbalik. OMM PEN01607-00, 1-7 (PDF 8).[1]

## 1. Panel storyboard

| Panel | Visual / posisi kamera | Tindakan pemain | Dialog atau UI di layar | Kapan lanjut |
| --------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **01 — Briefing** | First-person dari luar unit, sudut depan-kiri. Seluruh excavator terlihat, kap tertutup. | Gerakkan mouse, jalan dengan **WASD**, lalu dekati area attachment dari luar siluet unit. | “Hari ini kamu tidak akan mengoperasikan excavator. Tugasmu mengenali bagian-bagiannya.” Tampilkan satu petunjuk kontrol pada satu waktu. | Pemain sudah melihat sekeliling, bergerak, dan masuk ke area pengamatan pertama. |
| **02 — Attachment** | Tampak samping-depan, ketiga segmen terlihat dalam satu siluet. | Bidik badan **bucket**, **arm**, dan **boom**, lalu tekan **E** satu per satu. Urutan bebas setelah contoh pertama. | “Mulai dari bucket. Telusuri sambungannya ke badan unit.” Saat salah membidik silinder, petunjuk menyebut “Cari badan lengan, bukan tabung silindernya.” | Ketiga kartu sudah dibuka. |
| **03 — Kabin dan arah** | Dari lantai di samping kabin. Sisipan diagram arah hanya muncul di latihan. | Tekan **E** pada kabin. Tentukan kiri unit dari arah pandang operator, lalu buktikan dengan berjalan ke area yang diminta. | “Kiri unit adalah kiri operator saat ia menghadap ke depan—bukan kiri layar.” Kalau terbalik, tampilkan kembali diagram arah tanpa memindahkan pemain. | Kartu kabin dibuka dan satu cek orientasi dijawab benar. |
| **04A — Track shoe dan track link** | Dari sisi kiri, dengan sudut dekat dari luar unit. Bila pandangan terhalang, gunakan satu inset netral yang menampilkan kedua bagian. | Bidik satu pelat luar dan satu segmen rantai di baliknya; tekan **E** pada masing-masing. | “Pelat yang menghadap tanah dan mata rantai di baliknya bukan bagian yang sama.” Bantuan: petunjuk posisi dulu, sorotan bagian jika diminta lagi. | Kedua kartu terbuka; dua area pilih bisa dibedakan tanpa menembus mesh. |
| **04B — Idler, sprocket, final drive** | Telusuri track dari ujung depan ke belakang. Tampilan dekat ujung belakang menampilkan lingkar bergigi **dan** rumah di tengah, secara terpisah. | Temukan **idler** di ujung depan, lalu pilih **sprocket** dan **rumah final drive** di area belakang. | “Di ujung belakang ada dua jawaban berbeda: lingkar bergigi dan rumah reduksi di tengah.” Saat salah, jelaskan perbedaan tepi vs tengah. | Ketiga kartu terbuka dengan target terpisah. |
| **04C — Dua jenis roller** | Detail dari sisi track. Jika satu roller tertutup rangka atau track, gunakan inset tanpa label otomatis. Pemain tidak diminta masuk ke bawah unit. | Pilih **carrier roller** di bagian atas lintasan dan **track roller** di bagian bawah. | “Bandingkan jalur track bagian atas dan bagian bawah. Di mana masing-masing roller menyentuhnya?” | Kedua kartu terbuka; siswa melakukan satu cek atas–bawah. |
| **05 — Keliling buritan dan pos akhir** | Pemain berjalan lewat belakang ke sisi kanan. Semua panel tetap tertutup. | Kembali ke pos akhir. Opsional: buka kartu “Apa yang ada di balik cover?” | “Kamu sudah mengenal bagian luar. Engine, control valve, dan swing motor akan dikenali lebih dekat di Chapter 2.” Tidak ada tugas membuka cover atau menebak letak komponen lewat dinding. | Seluruh kartu wajib dan cek singkat selesai. Tutorial ditandai selesai dan **Uji Mandiri** terbuka. |
| **06 — Uji Mandiri dan pembahasan** | Kondisi unit sama, pemain mulai dari pos akhir sisi kanan agar tidak sekadar menghafal rute. Panel dan mode dekat tetap berfungsi bila diperlukan. | Ikuti permintaan soal dan pilih komponen dengan **E**; bebas memilih jalur di luar unit. | Tidak ada panah, label jawaban, sorotan atau petunjuk posisi. Instruksi tombol tetap tersedia. Setelah dikirim, tampilkan per pasangan mana yang sudah benar atau masih tertukar. | Umpan balik selesai. Pilihan: **Ulangi uji**, **Latih bagian yang masih tertukar**, atau **Lanjut Chapter 2**. Rekomendasikan mengulang bila belum tuntas, tanpa mengunci materi berikutnya. |

**Aturan interaksi:** judul target baru muncul setelah **E** di tutorial. Tanpa target atau di luar jangkauan, tidak ada progres; bila target benar sudah tercatat, kartu boleh dibuka lagi tanpa menambah jumlah. Saat tutorial meminta bagian tertentu, menekan **E** pada komponen valid lain boleh membuka penjelasan, tetapi tidak menyelesaikan permintaan itu. Setelah contoh kontrol awal, bantuan hanya muncul bila diminta: **zona → ciri visual → sorotan singkat**. Seluruh pengamatan memakai pose tetap; memilih kartu tidak membuka atau menggerakkan bagian mesin.

## 2. Kartu komponen dan rencana titik interaksi

`ID` di bawah adalah usulan **ID pembelajaran**, bukan nama GameObject baru. Nama mesh atau grup yang disebut hanya referensi aset. Fungsi dalam kartu adalah parafrasa ringkas; ciri pada model diperlakukan sebagai petunjuk visual, bukan detail manufaktur.

| ID | Kartu siswa: nama dan fungsi | Di mana siswa membidik / apa yang perlu dibuat | Dasar teknis |
| ---------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------- |
| `intro.bucket` | **Bucket — ember gali.** Menggali dan menampung material. Cari bentuk cekung bergigi di ujung attachment. | Bidik badan bucket pada `BucketPivot`, bukan gigi saja. | OMM 1-7 dan 3-2 (PDF 8, 61); brosur hlm. 16.[1][2] |
| `intro.arm` | **Arm — lengan antara boom dan bucket.** Bagian ini membantu mendekatkan atau menjauhkan bucket dari unit. Cari lengan yang bertemu langsung dengan bucket. | Bidik badan arm pada `ArmPivot`; jangan mengambil semua anak pivot, karena bucket ada di dalam hierarkinya. | OMM 3-2 (PDF 61); brosur hlm. 17, diagram jangkauan.[1][2] |
| `intro.boom` | **Boom — lengan utama.** Menopang arm dan membantu mengangkat rangkaian attachment. Cari segmen besar melengkung yang berpangkal di badan unit. | Bidik badan utama pada `BoomPivot` (`One_piece_gooseneck`), bukan subtree arm. | OMM 3-2 (PDF 61); brosur hlm. 17, diagram jangkauan.[1][2] |
| `intro.cab` | **Kabin — ruang operator.** Dari sinilah operator mengendalikan unit. Ciri: ruang berkaca dengan kursi dan kontrol. | Bidik badan atau jendela `Cab` dari lantai; tidak perlu naik atau membuka pintu. | OMM 1-7 dan 3-5 (PDF 8, 64).[1] |
| `intro.track_shoe` | **Track shoe — pelat tapak.** Pelat luar yang menyalurkan beban dan traksi ke tanah; cari pelat lebar dengan rusuk. | Buat area pilih pada pelat luar. Jangan gunakan collider satu loop track untuk memilih shoe dan link sekaligus. | OMM 4-26 (PDF 335) untuk istilah; fungsi: Komatsu *Track shoes*.[1][3] |
| `intro.track_link` | **Track link — mata rantai track.** Rangkaian link yang saling terhubung membentuk rantai tempat shoe dipasang. Ciri: segmen di sisi dalam, bukan pelat yang menghadap tanah. | Buat area pilih pada segmen dalam model yang benar-benar terlihat, atau pakai inset dua bagian jika sudutnya sulit. Link dan shoe tidak perlu dipisah menjadi mesh baru. | Komatsu *Track link* serta *Track shoes*; fungsi umum, bukan detail sambungan model tertentu.[3][4] |
| `intro.idler` | **Idler — roda pemandu.** Memandu lintasan rantai. Pada orientasi chapter ini, cari roda pemandu besar di ujung depan, bukan lingkar bergigi di belakang. | Bidik muka roda pada `Idler_L` atau `Idler_R`. | OMM 1-7 dan 3-2 (PDF 8, 61); Komatsu *Idler*.[1][5] |
| `intro.sprocket` | **Sprocket — roda penggerak bergigi.** Giginya mengait rantai track agar rantai bergerak. Ciri: lingkar bergigi, bukan rumah bulat di tengah. | Gunakan zona **tepi bergigi** pada `Sprocket_L` / `Sprocket_R`, bukan satu target untuk seluruh wheel casting. | OMM 1-7 dan 3-2 (PDF 8, 61); Komatsu *Sprocket*.[1][6] |
| `intro.final_drive` | **Final drive — reduksi akhir penggerak track.** Dari luar, yang dikenali adalah **rumahnya**, bukan roda bergigi atau roda gigi di dalam. | Gunakan zona **muka tengah** roda penggerak; pada model rumah ini berupa representasi yang menyatu dengan mesh roda. Tidak memperlihatkan gigi internal atau plug oli. | OMM 4-64 (PDF 373) untuk *final drive case* dan kaitan lokasinya dengan sprocket; brosur hlm. 16 mencantumkan final drive per sisi.[1][2] |
| `intro.carrier_roller` | **Carrier roller — roller atas.** Menyangga lintasan atas track. Cari roller kecil di bawah lintasan atas, bukan roller dekat tanah. | Area atas di `Roller_frame_L` / `Roller_frame_R`. Gunakan inset bila tidak terlihat jelas. | OMM 3-181 dan 4-26 (PDF 240, 335); Komatsu *Carrier roller*.[1][7] |
| `intro.track_roller` | **Track roller — roller bawah.** Menopang beban unit dan meneruskannya ke lintasan bawah track. Ciri: deretan roller di bawah rangka. | Area bawah di `Roller_frame_L` / `Roller_frame_R`. Jangan gunakan collider seluruh rangka; gunakan inset bila tertutup. | Brosur hlm. 16 mengidentifikasi roller bawah dengan kategori terpisah; fungsi: Komatsu *Track roller*.[2][8] |

**Penting untuk produksi:** hotspot dari sisi kiri dan kanan boleh memakai ID belajar yang sama. Saat soal menilai **arah**, catat juga **sisi yang benar-benar dipilih**; melihat roller kiri tidak otomatis lulus untuk pertanyaan sisi kanan. Hotspot tidak boleh mengambil klik lewat panel, lantai, atau komponen lain. Gunakan inset hanya untuk bagian yang sulit dilihat, bukan sebagai jawaban otomatis.

## 3. Uji mandiri: soal dan bukti keberhasilan

| ID soal | Perintah ke siswa | Bukti jawaban benar |
| --- | --- | --- |
| `Q01` | “Berdirilah di sisi kiri unit menurut posisi operator.” | Siswa masuk area kiri dan mengonfirmasi posisi; melintas saja bukan jawaban. |
| `Q02` | “Tunjukkan bucket. Lalu tunjukkan lengan yang langsung tersambung dengannya.” | `intro.bucket` → `intro.arm`. |
| `Q03` | “Tunjukkan lengan utama yang pangkalnya berada pada badan unit.” | `intro.boom`, bukan arm atau silinder. |
| `Q04` | “Tunjukkan tempat operator mengendalikan unit.” | `intro.cab`. |
| `Q05` | “Tunjukkan pelat yang menghadap tanah. Lalu tunjukkan mata rantai track.” | `intro.track_shoe` → `intro.track_link`; dua target berbeda meski satu mesh. |
| `Q06` | “Tunjukkan roda pemandu di ujung depan track.” | `intro.idler`, bukan `intro.sprocket`. |
| `Q07` | “Tunjukkan roda bergigi yang menggerakkan track. Lalu tunjukkan rumah reduksi di tengahnya.” | `intro.sprocket` → `intro.final_drive`; pilih tepi lalu tengah, tidak boleh diterima dari titik yang sama. |
| `Q08` | “Tunjukkan roller pada lintasan atas. Lalu tunjukkan roller penopang di lintasan bawah.” | `intro.carrier_roller` → `intro.track_roller`. |

**Evaluasi usulan:** simpan hasil setiap target, termasuk jawaban salah atau dilewati, dan tampilkan pembahasan setelah sesi. Status **Tuntas** jika semua target wajib dan cek orientasi sudah ditunjukkan dengan benar dalam satu sesi tanpa bantuan; status tersebut bukan syarat membuka Chapter 2. Saat belum tuntas, arahkan ke latihan yang relevan. Tidak ada penilaian kecepatan, jumlah langkah berjalan, hafalan angka spesifikasi, atau klasifikasi keselamatan bengkel di chapter ini. Sesudah tutorial, pemain juga boleh kembali berjalan bebas dan membuka kartu tanpa memulai uji.

## 4. Batas produksi indie dan cek sebelum implementasi

- Gunakan satu prefab dan satu format kartu. Buat satu tampilan dekat undercarriage yang bisa dipakai ulang untuk pasangan yang sulit dibedakan; tidak perlu cutscene, voice-over, animasi mesin, atau UI berbeda per komponen.
- Bukti aset: [Dokumentasi replika PC200-10M0](../pc200-10m0/README.md). Rencana implementasi: scene tur terpisah sebagai prototipe, bukan menimpa `Workshop.unity` atau scene inspeksi.
- Uji posisi kamera first-person sebelum mengunci hotspot: setiap target harus dapat dipilih dari luar unit atau dari inset; titik yang gagal tidak masuk uji sampai posisi atau pilihan diperbaiki. Pastikan tidak ada sorotan/prompt yang membocorkan jawaban di mode mandiri; skrip interaksi lama menyorot target saat dibidik, jadi perilaku itu perlu dibedakan per mode.
- Beri **cek ulang OEM** sebelum rilis untuk bentuk dan batas visual **track link, roller, dan rumah final drive**. OMM dan publikasi Komatsu sudah dirujuk untuk fungsi/istilah dasar; pratinjau Shop Manual `SEN06867-07` hanya memberi indeks. Cari bab struktur dan fungsi **Travel System (10-199 dst.)**, **Undercarriage and Frame (10-223 dst.)**, dan **Work Equipment (10-225 dst.)** ketika dokumen lengkap tersedia. Jangan menyalin detail konstruksi atau prosedur dari tebakan.[9]
> **Cakupan publikasi:** dokumen ini adalah storyboard. Scene, build, dan panduan bermain Chapter 1 tidak termasuk dalam publikasi ini.

## Sumber

[1] Komatsu, Operation & Maintenance Manual PC200-10M0, PEN01607-00, seri C50001 ke atas (salinan lokal; halaman ditulis pada kartu)
[2] https://www.komatsu.jp/en/-/media/home/worldwide-website/asia_b/download_crawlerexcavators/pc200-10m0.pdf?hash=9B12FF9CF49DDD68EA329E9981D33496&rev=e2b9c8c3941447528cf0a9c567e1aa36 — Komatsu, PC200-10M0 Hydraulic Excavator, CEN00916-01, hlm. 16–17; untuk terminologi dan gambar, bukan dimensi varian latihan
[3] https://www.komatsu.com/en-au/products/komatsu-parts/undercarriage-information-for-wacol/track-shoes — Komatsu Australia, Track shoes (fungsi umum, bukan Shop Manual model)
[4] https://www.komatsu.com/en-au/products/komatsu-parts/undercarriage-information-for-wacol/track-link — Komatsu Australia, Track link (fungsi umum, bukan Shop Manual model)
[5] https://www.komatsu.com/en-au/products/komatsu-parts/undercarriage-information-for-wacol/idler — Komatsu Australia, Idler (fungsi umum, bukan Shop Manual model)
[6] https://www.komatsu.com/en-au/products/komatsu-parts/undercarriage-information-for-wacol/sprocket — Komatsu Australia, Sprocket (fungsi umum, bukan Shop Manual model)
[7] https://www.komatsu.com/en-au/products/komatsu-parts/undercarriage-information-for-wacol/carrier-roller — Komatsu Australia, Carrier roller (fungsi umum, bukan Shop Manual model)
[8] https://www.komatsu.com/en-au/products/komatsu-parts/undercarriage-information-for-wacol/track-roller — Komatsu Australia, Track roller (fungsi umum, bukan Shop Manual model)
[9] https://shopservicemanual.com/wp-content/uploads/2024/08/Komatsu-PC200-10M0-C50001-Up-SEN06867-07-Preview.pdf — Komatsu, Shop Manual PC200-10M0, SEN06867-07 — pratinjau sampul dan indeks; bukan verifikasi gambar struktur lengkap
