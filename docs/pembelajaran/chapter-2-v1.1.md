# Chapter 2 · Di balik panel

**PC200-10M0 | Pengenalan komponen | Simulasi untuk pemula**

[Unduh v1.1](https://github.com/Aftakaalovesavocado/Bengkel-Alat-Berat/releases/tag/chapter-2-v1.1) · [Storyboard](chapter-2-storyboard.md) · [Arsip versi pertama](chapter-2-v1.md)

> **Pindah dari versi pertama:** selesaikan sesi, tutup game lama, dan ekstrak v1.1 ke folder baru. Progres tidak perlu disalin. Jangan jalankan dua versi bersamaan.

## Mulai bermain

1. Ekstrak **seluruh** `Chapter2-PC200-10M0-Windows-x64-v1.1.zip` ke satu folder. Jalankan `Chapter2.exe`, tanpa memindahkan `Chapter2_Data`, DLL, atau folder pendamping. Tidak perlu memasang Unity untuk bermain di Windows 64-bit.
2. Pilih **Mulai di pos kanan**. Jika tutorial sudah pernah diselesaikan, tombolnya menjadi **Kembali ke bengkel**. Untuk membaca sebelum mulai, pilih **Buka buku komponen**. Membaca tidak menambah nilai.
3. Paket ini langsung memulai Chapter 2. **Kunjungi Chapter 1** membuka tur luar unit. Di Chapter 1 yang sudah selesai, pilih **Tab → Ke Chapter 2 → Masuk Chapter 2**. Pilihan lanjut juga ada di pembahasan uji Chapter 1. ZIP Chapter 1 yang lama tidak memuat pelajaran baru ini.

## Kontrol

| Kontrol | Yang dilakukan |
|---|---|
| WASD · mouse / tombol panah | Jalan di lantai bengkel · lihat ke sekeliling. Arah kanan/kiri selalu mengikuti operator yang menghadap ke depan. |
| E | Bidik daun pintu untuk membuka/menutup, badan komponen untuk memilih, atau pelat kuning pada tiang untuk mengamati. Ketiganya tindakan berbeda. |
| F · Esc | F memberi tampilan dekat dari sisi pintu ketika kamu sudah di dekatnya. Esc mengembalikan pandangan ke posisi semula. Di menu tersedia **Kembali ke lantai**. |
| H · B · X | H meminta petunjuk latihan secara bertahap: zona, ciri, lalu sorotan singkat. B membuka buku, X menutup kartu ringkas. Buku dan petunjuk tidak tersedia selama Uji Mandiri. |
| Q · Enter | Q membuka cek fungsi di akhir tutorial atau lembar soal saat uji. Setelah kembali ke meja yang diminta, Enter untuk melapor atau mengirim jawaban. |
| Tab · F11 | Tab membuka/menutup menu. F11 berganti antara jendela dan layar penuh di Windows. Tombol **Teks: normal/besar** ada di layar awal dan menu. |
| Roda mouse · Page Up / Page Down | Menggulir halaman panjang: buku, daftar soal, dan pembahasan. Di buku, ← / → berpindah komponen. |

## Latihan: mulai dari kanan

- **Pos kanan.** Bidik pintu dan tekan E. Pintu terbuka, tetapi belum ada temuan. Bidik badan komponen dan tekan E lagi. Bandingkan dua filter BBM, filter oli mesin, dan pompa. Dua kartu tambahan hanya pembanding; kamu tidak harus memilihnya.
- **Kiri unit.** Putari buritan. Periksa inti radiator di kiri belakang, lalu rumah filter udara di belakang kabin. Tutup tiap pintu dengan membidik daun pintu dan menekan E. Kalau bidikan mengenai bingkai atau selang, geser sedikit sampai badan yang diminta terlihat.
- **Buritan dan dek.** Pelat kuning di buritan memberi pandangan ke kap; membuka kap tetap memerlukan E pada kap. Untuk dek atas, gunakan pelat di sisi kanan dekat bagian depan. Kamera saja yang berpindah. Tidak ada palka dek, dan pemain tidak perlu menaiki track.
- **Kembali ke pos kanan.** Setelah sembilan temuan inti, tekan Q untuk memasangkan fungsi katup dan motor. Tutup sendiri akses yang masih terbuka. Kembali ke meja kanan, lalu tekan Enter untuk membuka Uji Mandiri.

## Uji Mandiri: mulai dari kiri

Pilih **Mulai Uji Mandiri** dari menu sesudah tutorial. Kamu mulai di meja kiri dengan semua akses tertutup. Tekan Q untuk memilih permintaan dari zona mana saja. Lima soal pertama meminta sembilan pilihan komponen; soal keenam tentang urutan fungsi; soal ketujuh menilai penutupan akses saat kembali. Jika berubah pikiran, buka Q, pilih lagi permintaan yang sama, lalu tunjuk komponen pengganti. Pilihan benar/salah baru terlihat setelah dikirim. Tidak ada skor waktu.

Untuk selesai, kembali ke lantai di meja kiri, tekan Enter dan pilih **Kirim jawaban**. Di pembahasan, periksa bagian yang tertukar atau pintu yang tertinggal. Pilih **Ulangi uji**, **Latih zona**, **Jelajah bebas**, atau **Lanjut Chapter 3**. Tombol terakhir membuka pengantar, belum misi servis. Tutorial selesai sudah cukup untuk membuka pengantar, tanpa nilai ujian sempurna.

**Yang disimpan:** status tutorial selesai dan hasil tiap ujian tersimpan lokal di `Chapter2/progres.json`. Latihan yang ditinggalkan sebelum melapor tidak disimpan per langkah; ketika dibuka lagi, unit mulai tertutup. Hasil Chapter 1 tetap di `Chapter1/progres.json`. Jika berkas progres tidak terbaca, permainan tidak menimpa berkas lamanya.

**Jika muncul “Progres belum tersimpan”:** biarkan game terbuka. Jika ada jendela lain yang sedang menyimpan, tunggu sebentar; periksa ruang bebas dan izin tulis, lalu pilih **Coba simpan lagi**. Hasil yang sama akan disimpan tanpa perlu mengulang ujian. Tutup versi lama sebelum bermain dengan versi ini; tidak perlu menghapus atau memindahkan progres yang sudah ada.

**Batas materi:** unit tetap diam dan mesin tidak dihidupkan. Ini pelajaran mengenali komponen pada replika, bukan instruksi servis unit asli. Buku menampilkan fungsi, contoh, ciri pada replika, dan rujukan per komponen. Dua rakitan pembanding di ruang kanan tidak digunakan untuk menilai identitas varian mesin nyata.
