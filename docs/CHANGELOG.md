# Riwayat Pengembangan

Folder kerja asli menyimpan riwayat git penuh. Paket publik ini memakai
satu commit bersih (jejak path mesin lokal di log build tidak ikut terbawa),
sehingga evolusi teknis dicatat di sini.

| Tanggal | Ringkasan |
|---|---|
| 2026-11-26 | docs: masukkan GDD Tahap 1 ke repo |
| 2026-11-26 | build: BUILD_SHARE.py + perbaikan .gitignore/.gitattributes yang merusak clone baru |
| 2026-09-10 | docs: gambar verifikasi geometri v12 (perbandingan diagram OMM vs model + side view) |
| 2026-09-10 | tools: arsipkan skrip verifikasi geometri ke repo (jangan andalkan %TEMP% yang kena cleanup) + README cara pakai & jebakan |
| 2026-09-10 | docs: README v12 — tabel geometri dari spec OMM, prosedur verifikasi, jebakan yang pernah terjadi |
| 2026-09-10 | v12: geometri 1:1 sesuai spec OMM + boom gooseneck |
| 2026-09-10 | docs: README disinkronkan ke state v11 (380 objek, milestone M3.5 aset, M4 update SOP dari OMM berikutnya); sumber kebenaran OMM PEN01607-00 dgn nomor halaman; hasil test diarsipkan ke nama kanonik editmode/playmode-results.xml (Temp ke-clean) |
| 2026-08-26 | feat v11 (basis OMM PEN01607-00): pintu bay 70deg (oil filter tak kependem) + oil filter putih; air cleaner rework ala OMM p325 (cover 4-hook lepas-pasang via HookedCoverController, elemen luar+dalam, vacuator valve); boom yoke tebal + bucket pin & clevis nyata + bucket dirapatkan ke arm (curl -60deg, gigi tanah 0.13); Interactable toggle HookedCoverController. 371->380 objek |
| 2026-08-26 | fix v10 proporsi: boom 5.7->4.9 + arm 2.9->2.5, pose parkir (reach 9.1->8.0 m, bucket nyentuh tanah 0.12), linkage eksperimen v8 dihapus (shaft melintang), spacing shoe 0.262->0.205 (68 shoe+grouser, busur depan tak bolong), oil filter maju ke depan bay + dinding bay mundur (dulu nembus filter), roof naik, drain point mengikuti |
| 2026-08-26 | fix v9 + decal: pintu air filter dibalik arah ayun (-55, dulu +55 = masuk badan unit, muka kiri +X tanda kebalikan side cover -X), panel nutup full bingkai; decal KOMATSU/PC200-10 quad URP transparan (fuel tank, hyd tank, pintu air filter ikut berayun, muka kabin) dari PNG generatif font generik, tanpa collider, skip-warning bila tekstur absen. 341->346 objek |
| 2026-08-26 | feat v8: detail aset - kompartemen filter terpadu (1 bay + 1 pintu berisi pre/main/oil, oil tak ter-hidden lagi), air filter bay kiri belakang kabin (canister+wing nut+pintu engsel), pintu servis oli di muka belakang counterweight (ceruk+flap kanopi, drain plug di dalam), attachment detail (6 tooth, side cutter, heel shroud, tip shroud, wear pad arm, linkage bucket, walkway boom), undercarriage (grouser 54, gigi sprocket 16, idler hub, disc final drive, X-brace), hood dipendekkan anti-tembus bay, handrail digeser anti-tembus lantai bay. 224->341 objek |
| 2026-08-25 | feat v7: SATU tangga mobile (root terpisah, caster, deck top 1.9 sejajar unit, gap dari lambung), switch LOTO nempel muka depan kabin tanpa tiang, cover engsel dibalik ke tepi belakang (buka keluar tak menutupi hyd tank), quest DIPENDING (bridge autoStartFirstTask=false, checklist idle disembunyikan, PlayMode test di-update) |
| 2026-08-25 | fix v6: filter berdiri vertikal di rak bank (koreksi user), side cover direlokasi persis depan bank + handle/hinge (dulu nyaru di z salah), tangga bisa dinaiki (10 step landai rise 0.22 + stringer miring, dulu 0.27 tegak nyangkut), switch ala LOTO pindah depan kabin + tag merah, SOP main/oil ganti akses hood->side cover, platform kanan dinaikkan sejajar deck unit |
| 2026-08-25 | feat v5: bank filter pindah ke sisi kanan belakang hyd tank (fakta lapangan user), EngineSwitchController fungsional (E=on/off, lampu+knob, idempoten vs SOP), unit 1.3x (root scale, stepOffset 0.75, range 4.2), detail dari foto referensi: pilar kabin+beacon, hood 2-warna, louver, CW skirt/rib/reflektor, selang boom, track guard; fix bucket .position->.localPosition pasca scale |
| 2026-08-25 | fix v4: HUD wiring direct-ref (GetComponent<Component> generic = null di editor script), kabin di-MIRROR ke kiri unit (+X, koreksi user), tangki+pre-filter ke kanan, sisa scale-inheritance dibasmi (kaki/railing/meja/rak), [E] toggle pintu hood/cover via EmitInteraction, scene terverifikasi dari clone batch |
| 2026-08-25 | feat v3: generator rewrite anti-scale-inheritance, dimensi induk PC200 (gauge 2.0m, boom 5.7m, arm 2.9m), kabin depan-kiri benar, hood/cover pintu berengsel fungsional, bridge fallback anti-task-kosong, dumper rotasi dunia, assert kontrak scene |
| 2026-08-25 | fix v2.1: pose attachment (bucket menyentuh tanah), core frame track solid, GeometryDumper untuk verifikasi visual headless |
| 2026-08-25 | refactor: generator v2 — track loop parametrik, attachment kinematik, layout diselaraskan, titik servis menghadap platform |
| 2026-08-25 | fix: asmdef EditorTools dengan referensi URP eksplisit (SetupUrp CS0234) |
| 2026-08-25 | fix: bind Interactable ke PreFilter_DrainValve & PreFilter_WIFS (ketahuan dari PlayMode test) |
| 2026-08-25 | fix: CreateAllTaskAssets dipindah sebelum BuildPlayerAndSystems (bridge butuh asset) |
| 2026-08-25 | feat: SceneCli entry point untuk generate scene headless |
| 2026-08-25 | test: ganti TestCaseSource ke test eksplisit per prosedur (kompatibel NUnit Unity) |
| 2026-08-25 | fix: using UnityEngine.TestTools di SceneSmokeTests |
| 2026-08-25 | fix: InputSystem 1.20.0 utk Unity 6.3, typed array generator, asmdef editor+playmode tests |
| 2026-08-24 | fix: asmdef test referensi Runtime; hapus cache package korup (ReservedCFE) |
| 2026-08-24 | fix: manifest.json pakai pola resmi Unity 6.3 (module built-in tidak lagi eksplisit) |
| 2026-08-24 | chore: pin Unity 6000.3.22f1 (versi yang terinstall) |
| 2026-08-24 | chore: keluarkan artefak build .NET dari tracking |
| 2026-08-24 | Tahap 1 M0-M3: step engine data-driven + katalog 3 SOP + generator blockout + FP controller + interaksi crosshair + UI HUD + tests (core self-test 10/10 PASS) |

