# A2 · Titik servis PC200-10M0 — Tahap 3

Buka `Assets/_Project/Scenes/PC200-10M0_Tahap3.unity` di Unity, tekan **Play**, lalu klik tab **Game**. Tidak perlu mengimpor paket atau membuat ulang scene.

| Tombol | Bagian | Yang bisa dicoba |
|---|---|---|
| `7` | Dek atas | Temukan swing machinery dan control valve. Tekan `E` untuk melepas atau memasang tutup pengisian oli swing; leher pengisian tetap di tempat. |
| `8` | Bawah mesin | Tekan `E` untuk membuka pelat akses. Dengan pelat terbuka, `M` menggerakkan drain oli mesin dan `S` menggerakkan drain oli swing secara terpisah. |
| `9` | Tangki bahan bakar | Tekan `E` untuk memutar tuas pemutus aliran pada porosnya. |
| `0` | Atas tangki hidraulik | Kenali posisi tutup pengisian dan breather. Tampilan ini untuk inspeksi visual. |

`1` atau `F` kembali ke tampilan unit keseluruhan. Di **Window → General → Test Runner**, jalankan `PC200Stage3Tests` (EditMode) dan `PC200Stage3PlayTests` (PlayMode) untuk memeriksa model, scene, dan interaksi.

Ini simulasi akses komponen, bukan SOP servis: tidak ada simulasi aliran, volume oli, atau penilaian peserta. Scene Workshop dan Kompartemen tetap terpisah.
