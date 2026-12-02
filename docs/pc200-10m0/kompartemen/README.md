# PC200-10M0 — tiga kompartemen servis

**Untuk meninjau aset di Unity**, buka `Assets/_Project/Scenes/PC200-10M0_Kompartemen.unity`. Saat scene dibuka, tab **Game** memperlihatkan kompartemen kanan dengan pintu terbuka. Dalam **Play**, gunakan **4** untuk kanan, **5** untuk radiator kiri belakang, **6** untuk filter udara kiri depan, dan **1/F** untuk kembali melihat unit utuh. Sisi kanan/kiri adalah sisi unit dari tempat duduk operator; posisi berikut adalah tampilan teknisi dari luar panel.

### Kanan — urutan mengikuti nomor pada foto kedua

| No. | Komponen | Ciri pada aset |
|---|---|---|
| 1 | Main fuel filter | Tabung hitam berpita kuning di kiri atas, menggantung pada dudukan atas. |
| 2 | Pre-fuel filter | Tabung putih di kiri bawah, lengkap dengan kepala berprimer dan mangkuk di bawahnya. |
| 3 | Engine oil filter | Tabung hitam di kanan tengah di bawah kepala filter. |
| 4 | Additional fuel filter | Rumah logam di kanan bawah dengan dua sambungan dan mangkuk bawah. |
| 5 | Water separator | Mangkuk bening berwarna ambar, pelampung warna merah dan drain, di kiri antara filter 1 dan 2. |
| 6 | Sisi mesin — pompa hidraulik | Badan pompa cor berusuk di tengah, flensa dan sambungan selang. Bukan mesin lengkap. |

### Kiri — dua ruang, bukan satu

- **Kiri belakang:** radiator dengan kisi/sirip dan dudukannya. Tidak berisi baterai, air filter atau paket pendingin tambahan.
- **Kiri depan, tepat di belakang kabin:** rumah air filter silindris dengan penutup bundar, klem dan saluran masuk. Komponen ini bukan bagian ruang radiator meskipun terlihat berdekatan pada foto ketiga.

### Cara memeriksa aset A1 di Unity

Di **Window → General → Test Runner → EditMode**, pilih `PC200ServiceBayTests` lalu jalankan. Tiga uji ini membaca prefab dan scene yang tersimpan:

- **Kompartemen kanan:** keenam komponen berada di ruang servis, mempunyai mesh, dan urutan posisinya sesuai susunan yang dimodelkan. Komponen tidak ikut berputar bersama pintu.
- **Kompartemen kiri:** radiator berada di ruang belakang dan filter udara di ruang depan; keduanya bukan isi satu panel yang sama.
- **Tampilan awal:** saat scene Kompartemen dibuka tanpa menekan Play, pintu kanan sudah terbuka dan keenam titik komponen masuk bingkai kamera.

Uji ini mendeteksi perubahan yang merusak susunan model atau tampilan awal. Uji ini tidak memvalidasi ukuran komponen terhadap unit fisik atau urutan SOP servis.

### Berkas dan batas pemakaian

- `Assets/_Project/Art/PC200-10M0/PC200-10M0.prefab`: prefab utama, pintu tertutup. Semua komponen ada secara fisik di dalam mesh, bukan ditempel sebagai foto. Setiap komponen punya hierarki yang dapat dipilih di Unity.
- `../PC200-10M0.glb` dan `../PC200-10M0_ServisTerbuka.glb`: ekspor lengkap masing-masing dengan panel tertutup dan pose tiga panel terbuka, untuk viewer 3D lain. Lebar pose pintu terbuka bukan lebar angkut unit.
- `PC200-10M0-kompartemen.png`: tiga render dari GLB dengan nomor sebagai anotasi pada gambar, bukan stiker permanen di unit. `kanan.png`, `radiator.png`, dan `air-filter.png` adalah render tanpa anotasi.
- `verifikasi-kompartemen.json`: pemeriksaan tampak langsung dari luar (perpotongan pertama sinar dengan mesh) dan identitas ekspor. Angka *hit* adalah jumlah sinar sampel, bukan toleransi ukur.

**Dasar bentuk dan identifikasi:** tiga foto lapangan dan keterangan pengguna. Susunan dan ciri visual direkonstruksi untuk simulasi; ukuran internal, ulir, sudut buka, dudukan serta jalur selang adalah pendekatan, bukan data OEM atau panduan servis. Tidak menambah ataupun mengubah SOP, quest, interaksi servis atau scene `Workshop`.
