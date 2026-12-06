---
status: approved-storyboard
chapter: 3
pelajaran: [3, 4]
unit: PC200-10M0
target: siswa SMK sederajat, pemula
---

# Chapter 3 — First Mission: Servis filter bahan bakar

**Tujuan akhir:** siswa bisa menemukan filter BBM utama dan pre-filter di balik pintu servis yang sama, memilih suku cadang berdasarkan label pekerjaan, dan menyelesaikan simulasi penggantian tanpa melewati pemeriksaan yang penting. **Pelajaran 3** mengajarkan misi filter utama; **Pelajaran 4** mengulang alur umum dengan lebih sedikit arahan dan menambahkan mangkuk sedimen, drain, serta konektor sensor pre-filter. Ini latihan virtual, bukan panduan praktik pada unit asli.

Lanjutan [Chapter 2 — Behind the Covers](chapter-2-storyboard.md). Pemain mulai di pos sisi kanan. Unit diam, mesin mati, kesiapan servis belum dikonfirmasi, pintu tertutup, dan kit ada di meja. Gunakan prefab yang sama; kembali ke keadaan awal untuk tiap misi dan tiap uji. Tidak ada pekerjaan pada filter tambahan atau *water separator* eksternal dalam skenario dasar sebelum konfigurasi ditetapkan.[1][2][3]

> Publikasi ini memuat storyboard teks. Urutan adegan dan interaksi dijabarkan pada tabel di bawah.

## 1. Storyboard adegan

| Panel | Adegan / kamera | Yang dilakukan pemain | Umpan balik, perubahan keadaan & bukti lanjut |
| --- | --- | --- | --- |
| **01 — Terima kartu kerja** | First-person dari pos kanan: unit dan meja suku cadang terlihat. | Baca tujuan **Ganti filter BBM utama**; cek kesiapan pada titik konfirmasi unit. | “Di chapter sebelumnya kamu menemukan dua filter. Sekarang pilih yang sesuai kartu kerja.” Status awal **belum siap servis** meski mesin tampak mati. Konfirmasi tidak bisa lolos bila keadaan simulasi belum aman. |
| **02 — Temukan filter utama & siapkan kit** | Buka pintu kanan. Main filter terlihat bersama pre-filter dan filter oli. Di meja ada kemasan mirip dengan identitas berbeda. | Bidik filter utama. Cocokkan label kit dengan kartu kerja dan letakkan wadah di titik penampung yang sesuai. | “Cocokkan identitas pada label, bukan warna tabung.” Pilihan salah tidak memasang part, tidak mengganti target, dan tidak memajukan misi. Identitas dipastikan lewat target, bukan sekadar membuka pintu. |
| **03 — Ganti filter utama** | Tampilan dekat netral dari sisi kanan; boleh keluar-masuk tanpa mengulang pekerjaan. | Gunakan pilihan alat latihan yang cocok. Lepas kartrid lama ke slot komponen bekas, siapkan dudukan/seal, lalu pasang kartrid baru dari kit yang dipilih. | Kartrid lama dan baru terlihat berbeda statusnya; dudukan tetap pada unit. Pemain tidak bisa memasang sebelum dudukan dan kit siap. **Jangan isi awal kartrid utama**; interaksi keliru tidak mengubah keadaan.[1] |
| **04 — Verifikasi misi utama** | Tampilan pemeriksaan pada area filter dan panel status, bukan kontrol mengemudi. | Lakukan aksi **Siapkan suplai/priming** yang disetujui untuk skenario, periksa hasil uji virtual, lalu bereskan alat dan tutup pintu. | Jika tampil **bocor** atau pemeriksaan belum dibuat, misi tidak selesai. Game meminta berhenti dan menindaklanjuti lewat umpan balik, bukan mencoba menyalakan mesin berulang kali. “Penggantian belum selesai sampai diperiksa.”[1] |
| **05 — Kartu kerja kedua: pilih pre-filter** | Unit direset, kembali ke pintu yang sama. Tidak ada sorotan otomatis untuk rute yang sudah dipelajari. | Baca kartu kerja **Ganti pre-filter BBM**, konfirmasi kesiapan, pilih target pre-filter dan kitnya, lalu siapkan penampung. | “Cari rakitan dengan mangkuk sedimen pada pre-filter; mangkuk eksternal bukan target ini.” Jika salah pilih, tutorial menjelaskan bedanya setelah percobaan; uji menyimpan kesalahan untuk pembahasan.[3] |
| **06 — Tangani cabang pre-filter** | Tampilan dekat pada satu rakitan: kartrid, mangkuk, drain, konektor dan dudukan. | Kerjakan persiapan drain dan konektor sesuai profil yang disetujui sebelum melepas rakitan. Tangani mangkuk/seal dan kesiapan kartrid sesuai kit; rakit ulang, pastikan drain tertutup dan konektor terpasang. | Setiap status terlihat dan dinilai terpisah. **Mangkuk terpasang bukan bukti konektor tersambung**. Detail presisi dan urutan final ditahan sampai profil dan OMM dicocokkan.[1] |
| **07 — Verifikasi misi pre-filter** | Area pemeriksaan menampilkan hasil pada sambungan filter dan mangkuk. | Lakukan priming dan pemeriksaan virtual; cek kembali area servis dan tutup pintu berdasarkan tindakan pemain. | Pemeriksaan tidak tersedia sebelum pemasangan, drain dan konektor beres. Misi berhenti jika ada kebocoran. Pintu, status pekerjaan dan keberhasilan tidak boleh berubah hanya karena kamera pindah.[1] |
| **08 — Uji Mandiri & debrief** | Mulai dengan kartu kerja, unit tertutup, dan kit belum dipilih. Tujuan yang dipilih: **filter utama** atau **pre-filter**. | Selesaikan misi pilihan tanpa panah atau sorotan. Pemain boleh memilih kembali tampilan dekat dan membaca kartu kerja kapan saja. | Umpan balik setelah dikirim: **identifikasi & kit**, **persiapan**, **pekerjaan pada komponen**, dan **verifikasi & penutupan**. Setelah latihan tiap misi, uji mandiri misi itu langsung terbuka. Setelah tutorial misi kedua, Chapter 4 tersedia; nilai sempurna bukan syarat melanjutkan. |

## 2. Aksi, kondisi, dan bukti keberhasilan

ID berikut adalah **usulan ID desain**, bukan nama GameObject atau kode yang sudah tersedia. Kartu di meja menampilkan **nomor kit latihan** untuk tiap misi; jangan menyamarkannya sebagai nomor suku cadang OEM. Bila nanti memakai nomor OEM, kunci berdasarkan serial dan konfigurasi unit sesuai parts book. **Satu aksi harus mengubah satu keadaan yang bisa dilihat atau diperiksa.**

| ID desain | Sasaran & prasyarat | Perubahan yang dapat diamati | Cabang / kesalahan yang diblokir |
| --- | --- | --- | --- |
| `shared.ready` | Konfirmasi di titik unit; pekerjaan aktif dan keadaan aman menurut profil simulasi. | `service_ready` aktif; UI membedakan **mesin mati** dari **siap servis**. | Mesin hidup / kondisi belum siap: tidak boleh membuka akses kerja atau melepas komponen. Tidak mengajarkan bahwa mesin mati saja cukup pada unit asli. |
| `shared.access` | `cover.right_service`; kesiapan terkonfirmasi. | Pintu terbuka; filter kini bisa dibidik dari jalur yang benar. | Target tidak menerima interaksi menembus panel. Membuka pintu yang benar belum mengidentifikasi filter. |
| `mf.identify` / `pf.identify` | `c2.fuel_main` / `c2.fuel_pre` dari Chapter 2; akses terbuka. | Target pekerjaan yang benar tercatat. | Main filter, pre-filter, filter oli dan separator bukan jawaban saling menggantikan. |
| `shared.prepare` | Pilih kit latihan dan tempat penampungan untuk target aktif. | Label kit yang dipilih, wadah di titik yang benar, dan kesiapan terpisah tercatat. | Kit mirip atau wadah salah posisi tidak mengizinkan pelepasan. Jangan hanya memeriksa bahwa pemain membawa wadah. |
| `pf.prepare_bowl_sensor` | Mangkuk, drain dan konektor milik **pre-filter**, penampung siap; tahap mengikuti profil varian. | Status drain/mangkuk dan konektor berjalan terpisah; aksi pada rakitan yang benar tercatat. | Tidak menyasar separator eksternal. Bila profil membutuhkan separator tambahan, misi versi itu **belum siap dirilis** sampai titiknya dipetakan dan prosedurnya disetujui.[1][2] |
| `shared.replace` | Akses dan penampung benar, kit cocok, alat dan kondisi sesuai profil; syarat tambahan pre-filter sudah terpenuhi. | Kartrid lama dilepas; dudukan tetap; baru dapat dipasang hanya setelah persiapan benar. | Tidak menerima pemasangan pada dudukan yang belum siap. Persiapan kartrid **berbeda antarmisi**; tidak memakai satu tombol “isi filter” agar kedua misi sama.[1] |
| `pf.reconnect` | Rakitan pre-filter kembali terpasang. | Status mangkuk/seal, drain tertutup, dan konektor tersambung diperiksa masing-masing. | Drain terbuka atau konektor lepas memblokir pemeriksaan. Status tidak berpindah otomatis saat cover ditutup. |
| `shared.prime_check` | Kartrid terpasang, tindakan perakitan selesai; pada pre-filter syarat sebelumnya lulus. | Aksi priming jadi status tersendiri; pemeriksaan virtual menghasilkan **belum diperiksa**, **tidak ada indikasi bocor**, atau **indikasi bocor**. Pre-filter juga memeriksa sambungan mangkuk. | Kebocoran memblokir penyerahan. Pada skenario QA bocor, tampilkan pilihan **Hentikan & laporkan** atau **Ulangi latihan** setelah umpan balik; tidak ada serah terima sukses. Tidak perlu simulasi cairan, tekanan, atau menyalakan mesin.[1] |
| `shared.handover` | Pemeriksaan lulus, alat dibereskan, komponen bekas dan penampung ditangani secara virtual, pintu ditutup manual. | Misi selesai dan debrief tampil. | Reset menghapus keadaan sesi; **tidak** dianggap menutup akses atau menyelesaikan tugas. |

Hindari tombol **E** yang melakukan semua langkah sesuai urutan tersembunyi. **E** memilih objek atau membuka daftar aksi, lalu pemain memilih aksi yang dimaksud. Tampilkan pilihan yang masih masuk akal pada objek itu, tetapi pertahankan prasyarat; label aksi dan kartu kerja tetap tersedia di uji mandiri.

## 3. Tutorial, uji mandiri, dan debrief

| Bukti | Filter utama | Pre-filter |
| --- | --- | --- |
| **Target & kit** | Pilih main filter lalu kit yang identitasnya cocok. | Pilih pre-filter di area yang sama, bukan main filter atau separator eksternal; cocokkan kit baru. |
| **Persiapan** | Konfirmasi kesiapan, buka pintu yang tepat, siapkan alat dan penampung. | Sama, tetapi tanpa pengingat rute otomatis dan dengan penampung di titik pre-filter. |
| **Pekerjaan** | Lepas dan pasang komponen yang tepat; tidak meniru persiapan khusus pre-filter. | Buktikan status mangkuk/seal, drain dan konektor, selain ganti kartrid. |
| **Penutupan** | Priming dan cek virtual dinyatakan aman sebelum serah terima; pintu ditutup manual. | Tambahkan verifikasi sambungan mangkuk dan konfirmasi konektor serta drain. |

- **Tutorial:** contohkan cara memakai alat latihan di misi pertama. Sediakan bantuan bertingkat **zona → ciri visual/tujuan tindakan → sorotan singkat**. Di misi kedua, arahan fokus pada hal baru—mangkuk, drain, konektor—alih-alih mengulang perjalanan.
- **Uji mandiri:** mulai dari keadaan awal yang sama; tidak ada panah, sorotan, atau bantuan prosedural. Pilihan salah dicatat dan dapat diperbaiki sebelum penyerahan. Pemain boleh berhenti dan mengulang, tetapi **tidak bisa melewati prasyarat pekerjaan**. Ketika tindakan berisiko diblokir, gunakan pesan netral “Kondisi belum memungkinkan”; alasannya dibahas setelah sesi.
- **Penilaian:** bedakan salah pilih yang dapat diperbaiki dari gerbang kritis yang belum dipenuhi. Status **Tuntas** hanya setelah semua gerbang dan pemeriksaan selesai. Tidak menilai kecepatan atau hafalan angka. Permainan tidak memberi kredit hanya karena tombol ditekan atau pilihan terlihat; catat hasil perubahan pada objek yang tepat.

## 4. Audit referensi sebelum pembuatan aksi

| Rujukan / temuan | Keputusan desain |
| --- | --- |
| **Filter utama — OMM PEN01607-00, 4-67–4-69 (PDF 376–378).** Rangkaian mencakup alat pelepas, persiapan dudukan, larangan mengisi awal kartrid utama, pembuangan udara, serta pemeriksaan kebocoran. Halaman 4-69 juga membedakan skenario *electric fuel primer pump*.[1] | Jangan mengadopsi draf lama **“jangan pakai tool”** sebagai aturan final. Jangan memilih jenis primer atau metode pemeriksaan dari bentuk aset. Gunakan status simulasi abstrak sampai profil ditetapkan. |
| **Pre-filter — OMM 4-52–4-54 (PDF 361–363).** Drain pada mangkuk disebut sebelum pemutusan konektor; draf katalog lama mendahulukan konektor. OMM membedakan persiapan kartrid pre-filter dari main filter dan mencakup penutupan drain, penyambungan kembali, dan pemeriksaan kebocoran.[1][5] | **Urutan PF lama tidak disalin ke Unity.** Perbedaan ini harus direkonsiliasi dengan instruktur ketika mengubah storyboard menjadi daftar aksi. Tidak ada angka pengencangan, metode pengisian, atau langkah menghidupkan mesin di materi ini. |
| **Konfigurasi — OMM 4-52 memuat tambahan separator dalam rangkaian yang dijelaskan; brosur CEN00916-01 hlm. 20 mencatat sistem filtrasi tambahan dengan water separator sebagai opsi.**[1][2] | Pastikan serial/konfigurasi, separator tambahan, dan jenis primer dengan parts book dan foto unit. **“Tidak diuji” bukan berarti “boleh dilewati” dalam prosedur nyata.** Jika perlengkapan yang diwajibkan profil belum dapat dipetakan, tahan implementasi/rilis misi terkait. |

## 5. Inventaris yang bisa dipakai ulang dan batas produksi

| Yang sudah tersedia | Yang dibutuhkan untuk prototipe baru |
| --- | --- |
| `RightServiceDoor` dengan mekanisme inspeksi; lokasi `R01_MainFuelFilter` dan `R02_PreFuelFilter` pada prefab satu unit.[3][4] | Interaksi first-person yang tidak menembus cover. Pisahkan kartrid utama dari kepala/dudukannya secara visual; kelompok `MainF_enamel_can_and_head` sekarang masih menyatukan keduanya. Pre-filter punya mesh kartrid terpisah, tetapi `PreF_primer_and_bowl` masih menggabungkan detail. Gunakan target kecil dan prop yang bisa dipindah; jangan memindahkan seluruh rakitan atau pompa seolah itu kartrid. |
| `Workshop` blockout punya meja, wadah, target lama, kit suku cadang, dan mesin validasi progres; draf tugas `TaskDef_MainFuelFilter` dan `TaskDef_FuelPreFilter` ada.[5][6] | Audit dan petakan ke ID desain di scene prototipe, bukan menempelkan semua target lama pada prefab baru. Buat label kit yang berbeda, kondisi mangkuk/drain/konektor, dan status pemeriksaan. Jangan ubah `Workshop` asli. |
| Kartu komponen dan akses dari Chapter 2.[3] | Pakai ulang letak dan istilah yang sama; gunakan satu format kartu kerja, satu UI inspeksi dekat, dan satu debrief untuk kedua misi. Tidak perlu animasi tangan penuh, simulasi fluida, atau model mesin hidup. |

**Urutan pembangunan setelah storyboard disetujui:** selesaikan satu putaran **misi utama** dulu (pintu → target → kit → ganti → periksa → serah terima), lalu tambah cabang pre-filter. Kriteria QA sebelum dianggap siap: salah filter dan salah kit tidak memajukan tugas; cover tertutup menghalangi bidikan; pre-filter yang drain/konektornya belum dipulihkan tidak bisa maju; hasil bocor menahan penyerahan; reset benar-benar mulai ulang; mode uji bebas sorotan. Dokumen ini belum membuat aksi, commit, atau scene Unity.

## Sumber

[1] Komatsu, Operation & Maintenance Manual PC200-10M0, PEN01607-00, C50001 ke atas; halaman cetak/PDF tercantum pada audit (salinan lokal)
[2] https://www.komatsu.jp/en/-/media/home/worldwide-website/asia_b/download_crawlerexcavators/pc200-10m0.pdf?hash=9B12FF9CF49DDD68EA329E9981D33496&rev=e2b9c8c3941447528cf0a9c567e1aa36 — Komatsu, PC200-10M0 Hydraulic Excavator, CEN00916-01, hlm. 20, daftar perlengkapan opsional
[3] Proyek, storyboard Chapter 2 yang telah disetujui, peta akses dan identitas komponen
[4] Proyek, dokumentasi prefab unit lengkap dan batas inspeksi
[5] Proyek, katalog draf teknis MF/PF; sumber untuk membandingkan, bukan SOP OEM
[6] Proyek, Workshop blockout, sistem validasi dan data tugas
