using System.Collections.Generic;
using System.IO;
using System.Linq;
using BengkelAlatBerat.Content;
using BengkelAlatBerat.Interaction;
using BengkelAlatBerat.Player;
using BengkelAlatBerat.Tasks;
using BengkelAlatBerat.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BengkelAlatBerat.EditorTools
{
    /// <summary>
    /// GENERATOR BLOCKOUT v3 — "Bengkel Alat Berat" Tahap 1.
    /// Satu klik membangun: workshop, unit PC200-10M0 blockout, tangga+platform,
    /// player FP, sistem interaksi, task assets, dan UI — semuanya dari primitive.
    /// Jalankan ulang kapan saja: scene di-regenerate penuh (idempotent).
    ///
    /// ATURAN EMAS v3 (pelajaran dari bug scale-inheritance v2):
    /// 1. DILARANG me-parent ke objek berskala. Semua kontainer (assembly/pivot)
    ///    adalah GameObject KOSONG dengan scale (1,1,1).
    /// 2. Semua helper memakai SetParent(parent, false).
    /// 3. Semua posisi ditulis dalam koordinat dunia (UpperStructure di origin).
    ///
    /// Kontrak penting: nama objek interaktif HARUS sama dengan TargetName di
    /// ProcedureCatalog (data SOP) + daftar SceneContract.
    ///
    /// Dimensi induk (spesifikasi PC200-10M0): P 9,49 × L 2,80 × T 3,04 m;
    /// track kontak 3,66 m; boom 5,7 m; arm 2,9 m. Sumbu: unit menghadap -Z
    /// (attachment di -Z, engine bay & counterweight di +Z).
    /// </summary>
    public static class BlockoutSceneGenerator
    {
        private const string ScenePath = "Assets/_Project/Scenes/Workshop.unity";
        private const string TaskDir = "Assets/_Project/Data/Tasks";

        // =================================================================
        // SKALA UNIT
        // 1.0 = dimensi ASLI sesuai spec OMM (9.485 x 2.700 x 3.045 m).
        // Semua angka di generator ini ditulis dalam METER ASLI, jadi
        // klaim "dimensi = spec OMM" bisa diverifikasi langsung dari dump.
        // Naikkan ke 1.15/1.3 bila unit ingin terasa lebih besar (bentuk
        // tidak berubah — hanya ukurannya).
        // =================================================================
        private const float UnitScale = 1.0f;

        // =================================================================
        // SPESIFIKASI PC200-10M0 — OMM PEN01607-00 hlm 5-2 (dimensi) & 5-3
        // (working range), + datasheet Komatsu (boom/arm). Ini SUMBER
        // KEBENARAN geometri: setiap angka di bawah dikutip, bukan tebakan.
        // =================================================================
        private const float SpecOverallLength = 9.485f;  // A overall length
        private const float SpecOverallHeight = 3.045f;  // B overall height (work equipment)
        private const float SpecOverallWidth  = 2.700f;  // C overall width
        private const float SpecTrackWidth    = 0.600f;  // D track width
        private const float SpecCabHeight     = 3.045f;  // E cab height
        private const float SpecTailSwing     = 2.835f;  // F tail swing radius
        private const float SpecTrackLength   = 4.070f;  // G overall length of track
        private const float SpecTumblerDist   = 3.275f;  // H distance between tumbler centers
        private const float SpecHandrailH     = 2.970f;  // I height of handrail
        private const float SpecGroundClear   = 0.465f;  // minimum ground clearance
        private const float SpecBoomChord     = 5.700f;  // one-piece boom (pin-to-pin)
        private const float SpecArmLength     = 2.925f;  // arm (pin-to-pin)
        private const float SpecTrackPitch    = 0.190f;  // track link pitch

        // --- Turunan track (semuanya dari spec di atas) ---
        private const float TrackGaugeCC     = SpecOverallWidth - SpecTrackWidth;      // 2.100 c-c
        private const float TrackArcRadius   = (SpecTrackLength - SpecTumblerDist) * 0.5f; // 0.3975
        private const float TrackTumblerHalf = SpecTumblerDist * 0.5f;                 // 1.6375
        private const float TrackShoeThick   = 0.090f;
        // Pusat shoe jalur bawah. Dipilih supaya GROUSER (lis grip yang menyentuh
        // tanah) berakhir tepat di y = 0, bukan plat shoe — sesuai ground line.
        private const float TrackShoeYBot    = 0.106f;
        private const float TrackYTop        = TrackShoeYBot + 2f * TrackArcRadius;    // 0.870 jalur atas
        private const float TrackWheelY      = TrackShoeYBot + TrackArcRadius;         // 0.4725 pusat roda

        // --- Attachment: pose GAMBAR SPEC OMM (A, B, boom & arm konsisten) ---
        // Boom 5.700 pin-to-pin dengan TEKUKAN (gooseneck) khas Komatsu:
        // segmen akar 45 derajat lalu segmen panjang hampir datar. Dengan
        // begitu apex boom = tinggi kabin (B = E = 3.045) dan ujung boom
        // jatuh tepat di A - F = 6.650 m dari pusat swing. Ketiga angka spec
        // itu TIDAK bisa dipenuhi oleh boom lurus — inilah alasan tekukannya.
        // Boom foot pin: y = apex(2.735) - dY(0.895) = 1.840 ; z = -6.650 + 5.632 = -1.018
        // PENTING: solver bekerja di bidang (z, y) dengan -Z = depan. Vector3
        // menerima (x, y, z), jadi SEMUA titik attachment punya x = 0 dan
        // KOORDINAT PERTAMA solver masuk ke slot KETIGA. (Bug v12a: nilai z
        // solver sempat ditulis ke slot x -> boom menyamping di sumbu X.)
        // Pose dipecahkan solver (semua angka spec OMM terpenuhi sekaligus):
        //   chord pin->tip 5.700 | apex 3.0446 (spec B/E 3.045) | A = F + 6.650 = 9.485
        //   ruas akar 45 deg (tajam) -> ruas utama -2.98 deg (TURUN) = gooseneck
        //   knee di 23% panjang profil
        private static readonly Vector3 BoomFootPin = new Vector3(0f, 1.732f, -1.001f);
        private const float BoomKneeY        = 2.735f;   // pusat knee (apex tepi atas = 3.045)
        private const float BoomThickness    = 0.480f;
        private const float BoomHeight       = 0.620f;
        private static readonly Vector3 BoomKneePos = new Vector3(0f, 2.735f, -2.004f);
        private static readonly Vector3 BoomTipPos  = new Vector3(0f, 2.493f, -6.650f);
        // Arm 2.925 m: turf 50 deg dari ujung boom ke pin bucket (akhirnya IK yg pas)
        private static readonly Vector3 ArmEndPos   = new Vector3(0f, 0.354f, -4.655f);
        private const float BucketPinToTeeth = 1.200f;   // radius pin bucket -> ujung gigi
        private static readonly Vector3 BucketTeethPos = new Vector3(0f, 0.020f, -5.808f);
        private const float BucketWidth      = 1.000f;   // bucket GP 0.8 m3 utk PC200 (lebar ~1 m)

        // ---------- Palet warna (flat, kontras per subsistem) ----------
        private static readonly Color BodyYellow = new Color(0.95f, 0.62f, 0.04f);
        private static readonly Color DarkGrey = new Color(0.22f, 0.23f, 0.25f);
        private static readonly Color EngineDark = new Color(0.16f, 0.17f, 0.18f);
        private static readonly Color SteelGrey = new Color(0.55f, 0.57f, 0.60f);
        private static readonly Color TrackBlack = new Color(0.13f, 0.13f, 0.14f);
        private static readonly Color TankBlack = new Color(0.08f, 0.08f, 0.09f);
        private static readonly Color FilterRed = new Color(0.75f, 0.11f, 0.09f);
        private static readonly Color FilterNewBlue = new Color(0.16f, 0.42f, 0.85f);
        private static readonly Color Concrete = new Color(0.64f, 0.63f, 0.61f);
        private static readonly Color SafetyYellow = new Color(0.98f, 0.78f, 0.10f);
        private static readonly Color PanelWhite = new Color(0.92f, 0.92f, 0.92f);
        private static readonly Color GlassTeal = new Color(0.35f, 0.75f, 0.80f);
        private static readonly Color TrimDark = new Color(0.12f, 0.12f, 0.13f);

        [MenuItem("Tools/Bengkel Alat Berat/Generate Blockout Unit", priority = 0)]
        public static void GenerateBlockoutUnit()
        {
            var root = GameObject.Find("PC200_Blockout");
            if (root != null) Object.DestroyImmediate(root);
            root = new GameObject("PC200_Blockout");
            Undo.RegisterCreatedObjectUndo(root, "Generate Blockout Unit");
            BuildUnit(root.transform);
            Selection.activeObject = root;
        }

        [MenuItem("Tools/Bengkel Alat Berat/Build Full Workshop Scene", priority = 1)]
        public static void BuildFullScene()
        {
            EnsureFolders();
            AssetDatabase.Refresh(); // decal PNG baru ter-import sebelum dipakai BuildUnit

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var oldCam = GameObject.Find("Main Camera");
            if (oldCam != null) Object.DestroyImmediate(oldCam);

            BuildWorkshop();
            BuildUnit(null);

            // Task assets harus ada DULU sebelum bridge diisi
            CreateAllTaskAssets();

            var systemsGo = new GameObject("GameSystems");
            var (interSys, taskBridge) = BuildPlayerAndSystems(systemsGo.transform);
            BuildUI(systemsGo.transform, interSys, taskBridge);

            // ---- Assert kontrak nama: setiap TargetName SOP harus ada objeknya ----
            var missing = SceneContract.InteractableNames.Where(n => GameObject.Find(n) == null).ToList();
            if (missing.Count == 0)
                Debug.Log($"[Bengkel] Kontrak scene OK — {SceneContract.InteractableNames.Length} nama interaktif lengkap.");
            else
                Debug.LogError($"[Bengkel] KONTRAK SCENE PUTUS! Hilang: {string.Join(", ", missing)}");

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.MarkSceneDirty(scene);
            bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[Bengkel] Scene workshop {(saved ? "TERBENTUK & tersimpan" : "GAGAL disimpan")} di {ScenePath}. " +
                      "Tekan Play untuk mencoba. Regenerate kapan saja lewat menu yang sama.");
        }

        [MenuItem("Tools/Bengkel Alat Berat/Create Missing Task Assets", priority = 2)]
        public static void CreateMissingTaskAssets()
        {
            EnsureFolders();
            int n = CreateAllTaskAssets();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Bengkel] {n} task asset dibuat/diperbarui di {TaskDir}.");
        }

        // =====================================================================
        // WORKSHOP
        // =====================================================================
        private static void BuildWorkshop()
        {
            var ws = new GameObject("Workshop");

            var floor = Prim(ws.transform, "Floor", PrimitiveType.Cube, Concrete, 60f, 0.3f, 44f);
            floor.position = new Vector3(0f, -0.15f, 0f);

            var backWall = Prim(ws.transform, "Wall_North", PrimitiveType.Cube, new Color(0.72f, 0.71f, 0.69f), 60f, 7f, 0.4f);
            backWall.position = new Vector3(0f, 3.5f, 14f);

            var shelfRoot = new GameObject("ToolShelf");
            shelfRoot.transform.SetParent(ws.transform, false);
            shelfRoot.transform.position = new Vector3(-8f, 1f, -9f);
            Box(shelfRoot.transform, "ShelfBody", Vector3.zero, 5f, 2f, 1f, SteelGrey);
            Box(shelfRoot.transform, "ShelfTop", new Vector3(0f, 1.05f, 0f), 4.6f, 0.12f, 0.9f, SafetyYellow);

            // Meja part baru (filter baru + jebakan) dekat spawn — PART DITARUH DI
            // KOORDINAT DUNIA, bukan anak meja (pelajaran bug scale v2).
            var tableRoot = new GameObject("PartsTable");
            tableRoot.transform.SetParent(ws.transform, false);
            tableRoot.transform.position = new Vector3(-6f, 0.9f, -6f);
            Box(tableRoot.transform, "TableTop", Vector3.zero, 4.5f, 0.1f, 1.4f, SteelGrey);
            Box(tableRoot.transform, "TableLegs", new Vector3(0f, -0.5f, 0f), 4.2f, 0.9f, 1.1f, DarkGrey);
            MakePartOnTable(ws.transform, "NewFilter_PreFilter", "Elemen Pre-Filter OEM (dengan mangkuk)", new Vector3(-8.4f, 1.12f, -6f), FilterRed, "Water separator sesuai unit ini.");
            MakePartOnTable(ws.transform, "NewFilter_MainFuel", "Filter Fuel OEM Komatsu", new Vector3(-7.4f, 1.12f, -6f), FilterRed, "Label OEM sesuai parts book.");
            MakePartOnTable(ws.transform, "NewFilter_Oil", "Filter Oli OEM Komatsu", new Vector3(-6f, 1.09f, -6f), FilterRed, "Spin-on sesuai spesifikasi unit.");
            MakePartOnTable(ws.transform, "NewFilter_DecoyA", "Filter mirip A (BUKAN OEM)", new Vector3(-4.6f, 1.11f, -6f), FilterNewBlue, "Bentuk mirip — cek label!");
            MakePartOnTable(ws.transform, "NewFilter_DecoyB", "Filter mirip B (unit lain)", new Vector3(-3.6f, 1.11f, -6f), FilterNewBlue, "Milik model lain — jangan tertukar.");

            // Drain pan yang bisa dipungut (dipakai langkah PlaceDrainPan)
            var panPoint = new GameObject("DrainPan_Pickup").AddComponent<Interactable>();
            panPoint.transform.SetParent(ws.transform, false);
            panPoint.transform.position = new Vector3(-4.6f, 0.10f, -7.6f);
            var panMesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panMesh.name = "PanMesh";
            Object.DestroyImmediate(panMesh.GetComponent<BoxCollider>());
            panMesh.transform.SetParent(panPoint.transform, false);
            panMesh.transform.localPosition = Vector3.zero;
            panMesh.transform.localScale = new Vector3(0.7f, 0.18f, 0.5f);
            SetColor(panMesh, DarkGrey);
            panPoint.Configure("Drain Pan (wadah penampung)", PartCondition.Unknown, TaskAction.None, null,
                "Bawa ke titik kuning di bawah area servis.");

            // SATU-SATUNYA akses (v7): menara tangga MOBILE sisi KANAN yang LEPAS
            // dari unit. v12: unit kini skala 1:1 (muka kanan di x -1.35), jadi
            // menara digeser masuk — tepi deck (-1.65) berjarak 0.30 m dari
            // lambung, cukup dilewati pemain tanpa melompat (dulu unit 1.3x).
            BuildMobileStairs(new Vector3(-2.40f, 0f, 1.55f));
        }

        private static void MakePartOnTable(Transform wsRoot, string name, string label, Vector3 worldPos, Color color, string hint)
        {
            var go = GameObject.CreatePrimitive(name.Contains("Oil") ? PrimitiveType.Cylinder : PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(wsRoot, false);
            go.transform.position = worldPos;
            if (name.Contains("Oil")) go.transform.localScale = new Vector3(0.22f, 0.28f, 0.22f);
            else go.transform.localScale = new Vector3(0.34f, 0.34f, 0.34f);
            SetColor(go, color);
            var it = go.AddComponent<Interactable>();
            it.Configure(label, PartCondition.Serviced, TaskAction.None, null, hint);
        }

        /// <summary>
        /// SATU-SATUNYA tangga (v7): menara tangga MOBILE ala workshop — root
        /// TERPISAH dari PC200_Blockout (bisa digeser/dorong), kaki caster,
        /// deck kerja top 1.90 m (sejajar deck unit) menghadap bank filter di
        /// muka kanan. Dulu ada 2-3 tangga (belakang + kanan) saling menimpa.
        /// </summary>
        private static void BuildMobileStairs(Vector3 origin)
        {
            var root = new GameObject("Access_MobileStairs");
            root.transform.SetParent(WorkshopRoot(), false);
            root.transform.position = origin;

            // --- Deck kerja (top 1.90 m), railing 3 sisi; sisi unit (x-) terbuka ---
            // v12: deck kerja sejajar deck unit (spec: deck top 1.530, unit skala 1:1)
            const float DeckTopTarget = 1.530f;
            var deckRoot = new GameObject("DeckAssembly");
            deckRoot.transform.SetParent(root.transform, false);
            deckRoot.transform.localPosition = new Vector3(0f, DeckTopTarget - 0.06f, 0f);
            Box(deckRoot.transform, "Deck", Vector3.zero, 1.5f, 0.12f, 1.7f, SteelGrey);
            AddBox(deckRoot.transform, "Rail_Back", new Vector3(0f, 0.55f, 0.80f), 1.5f, 0.06f, 0.06f, SafetyYellow);
            AddBox(deckRoot.transform, "Rail_Front", new Vector3(0f, 0.55f, -0.80f), 1.5f, 0.06f, 0.06f, SafetyYellow);
            AddBox(deckRoot.transform, "Rail_Outer", new Vector3(0.70f, 0.55f, 0f), 0.06f, 0.06f, 1.7f, SafetyYellow);
            foreach (var z in new[] { -0.75f, 0f, 0.75f })
            {
                AddBox(deckRoot.transform, "RailPost_Outer", new Vector3(0.68f, 0.28f, z), 0.05f, 0.5f, 0.05f, SafetyYellow);
                AddBox(deckRoot.transform, "RailPost_Inner", new Vector3(-0.68f, 0.28f, z), 0.05f, 0.5f, 0.05f, SafetyYellow);
            }
            // Toe board sisi terbuka (alat kecil tidak jatuh dari deck)
            AddBox(deckRoot.transform, "ToeBoard_UnitSide", new Vector3(-0.72f, 0.05f, 0f), 0.04f, 0.12f, 1.7f, SafetyYellow);

            // --- 4 kaki: 2 roda caster (sisi tangga) + 2 sepatu kaku (ala tangga workshop) ---
            float legH = DeckTopTarget;
            AddBox(root.transform, "Leg_Rear_L", new Vector3(-0.65f, legH * 0.5f, -0.75f), 0.10f, legH, 0.10f, DarkGrey);
            AddBox(root.transform, "Leg_Rear_R", new Vector3(-0.65f, legH * 0.5f, 0.75f), 0.10f, legH, 0.10f, DarkGrey);
            AddBox(root.transform, "Leg_Front_L", new Vector3(0.65f, legH * 0.5f, -0.75f), 0.10f, legH, 0.10f, DarkGrey);
            AddBox(root.transform, "Leg_Front_R", new Vector3(0.65f, legH * 0.5f, 0.75f), 0.10f, legH, 0.10f, DarkGrey);
            foreach (var z in new[] { -0.75f, 0.75f })
            {
                AddBox(root.transform, "CasterFork", new Vector3(-0.65f, 0.06f, z), 0.12f, 0.12f, 0.16f, TrimDark);
                var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "CasterWheel";
                wheel.transform.SetParent(root.transform, false);
                wheel.transform.localPosition = new Vector3(-0.65f, 0.09f, z);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                wheel.transform.localScale = new Vector3(0.18f, 0.04f, 0.18f);
                SetColor(wheel, TrimDark);
            }
            AddBox(root.transform, "FootPad_Front_L", new Vector3(0.65f, 0.03f, -0.75f), 0.16f, 0.06f, 0.16f, TrimDark);
            AddBox(root.transform, "FootPad_Front_R", new Vector3(0.65f, 0.03f, 0.75f), 0.16f, 0.06f, 0.16f, TrimDark);

            // --- Tangga 9 step landai (rise 0.21 < stepOffset 0.75, depth 0.26) ---
            // Naik dari sisi LUAR tower menuju tepi luar deck (step teratas nempel
            // muka deck luar, x -0.88) — TIDAK ada step di bawah overhang deck
            // (dulu step 8-9 nembus underside deck & kepala player kepentok).
            // v12: tepi deck sisi unit (x -1.65) berjarak 0.30 m dari lambung
            // unit (x -1.35) — unit skala 1:1, jadi menara digeser masuk.
            var ladder = new GameObject("Ladder");
            ladder.transform.SetParent(root.transform, false);
            const int Steps = 7;
            float runX = 0.30f;                        // maju per step
            float xTop = -0.88f;                        // step teratas nempel muka luar deck
            float xBot = xTop - (Steps - 1) * runX;     // -2.68
            Beam(ladder.transform, "Stringer_Front", new Vector3(xBot, 0.10f, -0.75f), new Vector3(xTop, DeckTopTarget, -0.75f), 0.08f, 0.08f, DarkGrey);
            Beam(ladder.transform, "Stringer_Rear", new Vector3(xBot, 0.10f, 0.75f), new Vector3(xTop, DeckTopTarget, 0.75f), 0.08f, 0.08f, DarkGrey);
            for (int i = 1; i <= Steps; i++)
            {
                float y = DeckTopTarget * i / (Steps + 1);
                float x = xBot + (i - 1) * runX;
                AddBox(ladder.transform, "Step_" + i, new Vector3(x, y, 0f), runX, 0.05f, 1.4f, SafetyYellow);
            }
            // Handrail miring di sisi luar + 2 tiang
            Beam(ladder.transform, "Handrail", new Vector3(xBot, 1.05f, 0.75f), new Vector3(xTop, DeckTopTarget + 1.00f, 0.75f), 0.05f, 0.05f, SafetyYellow);
            AddBox(ladder.transform, "HandrailPost_Top", new Vector3(xTop, DeckTopTarget + 0.50f, 0.75f), 0.05f, 1.00f, 0.05f, SafetyYellow);
            AddBox(ladder.transform, "HandrailPost_Bottom", new Vector3(xBot, 0.575f, 0.75f), 0.05f, 0.95f, 0.05f, SafetyYellow);
        }

        private static Transform WorkshopRoot()
        {
            var found = GameObject.Find("Workshop");
            return found != null ? found.transform : null;
        }

        // =====================================================================
        // UNIT PC200-10M0 (BLOCKOUT v3 — proporsi dari dimensi induk spesifikasi)
        // Sumbu: unit menghadap -Z (attachment di -Z, engine & counterweight di +Z).
        // UpperStructure di origin => koordinat lokal == koordinat dunia.
        // Tinggi referensi: track top ~1,03 | deck unit 1,53 | hood 2,42 |
        // counterweight 2,43 | atap kabin ~3,08 (spesifikasi T 3,04 m).
        // =====================================================================
        private static void BuildUnit(Transform parent)
        {
            Transform rootT;
            if (parent != null)
            {
                rootT = parent;
            }
            else
            {
                var existing = GameObject.Find("PC200_Blockout");
                if (existing == null) existing = new GameObject("PC200_Blockout");
                rootT = existing.transform;
            }
            if (rootT.Find("LowerStructure") != null) return; // sudah ada, idempotent
            rootT.localScale = Vector3.one * UnitScale; // unit 1.3x

            // ---------- LOWER STRUCTURE (tidak berputar) ----------
            var lower = new GameObject("LowerStructure");
            lower.transform.SetParent(rootT, false);
            lower.transform.position = Vector3.zero;

            // v12: gauge c-c = C - D = 2.700 - 0.600 = 2.100 (dulu 2.00 ditebak)
            float tx = TrackGaugeCC * 0.5f;      // ±1.050
            BuildTrackLoop(lower.transform, "L", -tx);
            BuildTrackLoop(lower.transform, "R", +tx);

            // Rangka antara loop + core solid di dalam loop.
            // v12: bottom = ground clearance spec 0.465; top = bawah jalur atas.
            float frameBot = SpecGroundClear;                 // 0.465
            float frameTop = TrackYTop - TrackShoeThick;      // 0.780
            float frameH = frameTop - frameBot;               // 0.315
            float frameY = (frameBot + frameTop) * 0.5f;      // 0.6225
            AddBox(lower.transform, "Lower_Crossmember", new Vector3(0f, frameY, 0f), tx * 2f - 0.30f, frameH, TrackTumblerHalf * 2f, DarkGrey);
            AddBox(lower.transform, "TrackFrameCore_L", new Vector3(-tx, frameY, 0f), 0.52f, frameH, TrackTumblerHalf * 2f, DarkGrey);
            AddBox(lower.transform, "TrackFrameCore_R", new Vector3(+tx, frameY, 0f), 0.52f, frameH, TrackTumblerHalf * 2f, DarkGrey);
            // X-brace rangka bawah (v8): cross member diagonal khas undercarriage
            Beam(lower.transform, "Lower_XBrace_1", new Vector3(-tx * 0.72f, frameBot - 0.10f, -1.20f), new Vector3(tx * 0.72f, frameY + 0.12f, 1.20f), 0.09f, 0.14f, DarkGrey);
            Beam(lower.transform, "Lower_XBrace_2", new Vector3(tx * 0.72f, frameBot - 0.10f, -1.20f), new Vector3(-tx * 0.72f, frameY + 0.12f, 1.20f), 0.09f, 0.14f, DarkGrey);
            // Track guard (foto: pelindung atas track, khas unit kerja)
            AddBox(lower.transform, "TrackGuard_L", new Vector3(-tx, TrackYTop + 0.02f, 0.35f), SpecTrackWidth + 0.02f, 0.05f, 2.10f, TrackBlack);
            AddBox(lower.transform, "TrackGuard_R", new Vector3(+tx, TrackYTop + 0.02f, 0.35f), SpecTrackWidth + 0.02f, 0.05f, 2.10f, TrackBlack);

            // Idler (depan, z-) & sprocket (belakang, z+) — sumbu silinder menyilang track (X)
            // v12: radius = TrackArcRadius 0.3975 (dulu 0.42), pusat roda y = TrackWheelY 0.4725,
            // z = ∓H/2 = ∓1.6375 (dulu 1.41 — tumbler center distance kekecilan).
            foreach (var s in new[] { "L", "R" })
            {
                float x = s == "L" ? -tx : tx;
                float wheelX = TrackArcRadius * 2f;   // diameter roda = 2r
                var idler = Cyl(lower.transform, "Idler_" + s, TrackArcRadius, TrackArcRadius * 0.55f, SteelGrey);
                idler.localPosition = new Vector3(x, TrackWheelY, -TrackTumblerHalf);
                idler.localRotation = Quaternion.Euler(0f, 0f, 90f);
                // tinggi param = axial/2 (mesh silinder Unity tinggi 2 unit)
                var idlerHub = Cyl(lower.transform, "IdlerHub_" + s, 0.16f, 0.18f, DarkGrey); // hub di dalam roda
                idlerHub.localPosition = new Vector3(x, TrackWheelY, -TrackTumblerHalf);
                idlerHub.localRotation = Quaternion.Euler(0f, 0f, 90f);
                var sprocket = Cyl(lower.transform, "Sprocket_" + s, TrackArcRadius, TrackArcRadius * 0.55f, SteelGrey);
                sprocket.localPosition = new Vector3(x, TrackWheelY, TrackTumblerHalf);
                sprocket.localRotation = Quaternion.Euler(0f, 0f, 90f);
                for (int ti = 0; ti < 8; ti++) // gigi sprocket (v8) — mesh dengan track shoe
                {
                    float ang = ti * 45f * Mathf.Deg2Rad;
                    var sTooth = Cyl(lower.transform, "SprocketTooth_" + s + (ti + 1), 0.05f, 0.10f, SteelGrey);
                    sTooth.localPosition = new Vector3(x, TrackWheelY + Mathf.Sin(ang) * TrackArcRadius, TrackTumblerHalf + Mathf.Cos(ang) * TrackArcRadius);
                    sTooth.localRotation = Quaternion.Euler(0f, 0f, 90f);
                }
                for (int i = 0; i < 7; i++) // 7 track roller/sisi di jalur bawah
                {
                    var roller = Cyl(lower.transform, "TrackRoller_" + s + (i + 1), 0.17f, 0.30f, SteelGrey);
                    roller.localPosition = new Vector3(x, TrackShoeYBot + 0.20f, -TrackTumblerHalf + 0.24f + i * (TrackTumblerHalf * 2f - 0.48f) / 6f);
                    roller.localRotation = Quaternion.Euler(0f, 0f, 90f);
                }
                for (int i = 0; i < 2; i++) // 2 carrier roller/sisi menopang jalur atas
                {
                    var carrier = Cyl(lower.transform, "CarrierRoller_" + s + (i + 1), 0.13f, 0.30f, SteelGrey);
                    carrier.localPosition = new Vector3(x, TrackYTop - 0.06f, i == 0 ? -0.75f : 0.75f);
                    carrier.localRotation = Quaternion.Euler(0f, 0f, 90f);
                }
                // Final drive di ekor (hub sprocket)
                AddBox(lower.transform, "FinalDrive_" + s, new Vector3(x, TrackWheelY, TrackTumblerHalf + 0.30f), 0.55f, 0.60f, 0.42f, DarkGrey);
                var fdDisc = Cyl(lower.transform, "FinalDriveDisc_" + s, 0.30f, 0.10f, EngineDark); // disc hidrolik final drive
                fdDisc.localPosition = new Vector3(x, TrackWheelY, TrackTumblerHalf + 0.30f);
                fdDisc.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }

            var swivel = Cyl(lower.transform, "CenterSwivelJoint", 0.28f, 0.30f, SteelGrey);
            swivel.localPosition = new Vector3(0.25f, TrackYTop + 0.10f, 0.1f);

            // ---------- UPPER STRUCTURE (berputar 360°) — origin di pusat swing ----------
            var upper = new GameObject("UpperStructure");
            upper.transform.SetParent(rootT, false);
            upper.transform.position = Vector3.zero;

            // Swing bearing visual + deck utama (top 1,53; lebar 2,74 ≈ spesifikasi 2,80)
            // v12: dimensi dari spec — deck top 1.320 (jalur atas track 0.870 +
            // frame), tinggi kabin E 3.045, tail swing F 2.835 (muka BELAKANG
            // counterweight), tinggi handrail I 2.970.
            // Datum tinggi deck = 1.530 (jalur atas track 0.870 + swing bearing,
            // konsisten dgn seluruh detail interior). Tinggi kabin = spec E 3.045.
            const float DeckTop = 1.530f;
            const float DeckTh = 0.50f;
            const float DeckY = DeckTop - DeckTh * 0.5f;             // 1.280
            const float CWBack = SpecTailSwing;                      // 2.835 (spec F)
            const float CWDepth = 0.58f;
            const float CWCenterZ = CWBack - CWDepth * 0.5f;         // 2.545
            const float CWTop = 2.430f;
            const float CWHeight = CWTop - DeckTop;                   // 0.900
            const float CWY = DeckTop + CWHeight * 0.5f;             // 1.980

            var swingDisc = Cyl(upper.transform, "SwingBearing", 0.95f, 0.16f, SteelGrey);
            swingDisc.localPosition = new Vector3(0f, DeckTop - DeckTh - 0.08f, 0f);
            Box(upper.transform, "Upper_BodyBase", new Vector3(0f, DeckY, 0.30f), 2.60f, DeckTh, 3.90f, BodyYellow);

            // Counterweight: muka belakang = tail swing radius spec 2.835
            Box(upper.transform, "Upper_Counterweight", new Vector3(0f, CWY, CWCenterZ), 2.60f, CWHeight, CWDepth, DarkGrey);
            // Railing atas (handrail spec I = 2.970)
            // Post rail tepat di muka belakang CW (tail swing F) — dulu +0.10
            // dari muka CW sehingga overall length membengkak.
            foreach (var x in new[] { -1.24f, -0.62f, 0f, 0.62f, 1.24f })
                AddBox(upper.transform, "Upper_RearRailPost", new Vector3(x, (CWTop + SpecHandrailH) * 0.5f, CWBack), 0.05f, SpecHandrailH - CWTop, 0.05f, SafetyYellow);
            AddBox(upper.transform, "Upper_RearRail_1", new Vector3(0f, SpecHandrailH - 0.12f, CWBack), 2.55f, 0.05f, 0.05f, SafetyYellow);
            AddBox(upper.transform, "Upper_RearRail_2", new Vector3(0f, SpecHandrailH, CWBack), 2.55f, 0.05f, 0.05f, SafetyYellow);
            // Detail counterweight dari foto: skirt hitam, 2 rib vertikal, reflektor merah
            AddBox(upper.transform, "Upper_CWSkirt", new Vector3(0f, DeckTop + 0.14f, CWBack - 0.22f), 2.60f, 0.28f, 0.44f, TrimDark);
            AddBox(upper.transform, "Upper_CWRib_1", new Vector3(-0.60f, CWY, CWBack + 0.005f), 0.06f, CWHeight - 0.20f, 0.03f, DarkGrey);
            AddBox(upper.transform, "Upper_CWRib_2", new Vector3(0.60f, CWY, CWBack + 0.005f), 0.06f, CWHeight - 0.20f, 0.03f, DarkGrey);
            AddBox(upper.transform, "Upper_CWReflector_1", new Vector3(-1.10f, CWTop - 0.35f, CWBack + 0.01f), 0.10f, 0.14f, 0.02f, FilterRed);
            AddBox(upper.transform, "Upper_CWReflector_2", new Vector3(1.10f, CWTop - 0.35f, CWBack + 0.01f), 0.10f, 0.14f, 0.02f, FilterRed);
            // PINTU SERVIS OLI (v8, permintaan user) di MUKA BELAKANG counterweight
            // (dulu salah taruh di muka samping x -1.36 — nggak keliatan dari belakang):
            // ceruk gelap + bingkai + flap engsel atas buka keluar (kanopi servis),
            // OilDrainPlug di DALAM ceruk dekat bawah — posisi drain beneran.
            float oilDoorZ = CWBack + 0.01f;
            Box(upper.transform, "Upper_CWOilDoorRecess", new Vector3(-0.86f, 1.80f, oilDoorZ), 0.58f, 0.62f, 0.02f, EngineDark);
            Box(upper.transform, "Upper_CWOilDoorFrame", new Vector3(-0.86f, 1.80f, oilDoorZ + 0.01f), 0.62f, 0.66f, 0.03f, EngineDark);
            var oilDoorPivot = new GameObject("CWOilDoorPivot"); // engsel di garis ATAS
            oilDoorPivot.transform.SetParent(upper.transform, false);
            oilDoorPivot.transform.localPosition = new Vector3(-0.86f, 2.09f, oilDoorZ + 0.02f);
            var oilDoor = Box(oilDoorPivot.transform, "Upper_CWOilDoor", new Vector3(0f, -0.29f, 0f), 0.54f, 0.58f, 0.04f, BodyYellow);
            var oilDoorHinge = oilDoorPivot.AddComponent<SimpleHingedDoor>();
            oilDoorHinge.openAngle = -90f; // buka keluar horizontal — kanopi servis
            oilDoorHinge.HingeAxis = SimpleHingedDoor.Axis.X;
            var odi = oilDoor.gameObject.AddComponent<Interactable>();
            odi.Configure("Oil Service Door (pintu servis oli)", PartCondition.Unknown, TaskAction.None, null, "[E] buka — drain plug & pengisian oli lewat sini.");
            AddBox(oilDoorPivot.transform, "OilDoorLatch", new Vector3(0f, -0.52f, 0.04f), 0.05f, 0.10f, 0.05f, SteelGrey);

            // Kabin: depan-KIRI (x -1,30..-0,24 | z -1,34..-0,10 | y 1,53..2,98)
            var cab = new GameObject("Upper_CabinAssembly"); // kontainer kosong, scale 1
            cab.transform.SetParent(upper.transform, false);
            cab.transform.position = Vector3.zero;
            // Kabin depan-KIRI unit: menghadap -Z berarti kiri unit = +X (Unity left-handed)
            // v12: tinggi kabin = spec E 3.045 (atap kabin = titik tertinggi unit,
            // sama dengan apex boom = spec B). Kabin 1.53..2.945, atap 2.945..3.045.
            Box(cab.transform, "Upper_Cabin", new Vector3(0.77f, 2.2375f, -0.72f), 1.06f, 1.415f, 1.24f, GlassTeal);
            Box(cab.transform, "Upper_CabRoof", new Vector3(0.77f, 2.995f, -0.72f), 1.16f, 0.10f, 1.34f, BodyYellow);
            // Trim pintu di muka dalam kabin (menghadap tangki solar di -X)
            AddBox(cab.transform, "Upper_CabTrimDoor", new Vector3(0.235f, 2.25f, -0.55f), 0.015f, 1.20f, 0.04f, TrimDark);
            AddBox(cab.transform, "Upper_CabTrimWindow", new Vector3(0.235f, 2.62f, -0.72f), 0.015f, 0.04f, 1.10f, TrimDark);
            // Pilar kabin 4 sudut (foto: kabin berpilar gelap) + beacon oranye di atap
            foreach (var px in new[] { 0.27f, 1.27f })
                foreach (var pz in new[] { -1.31f, -0.13f })
                    AddBox(cab.transform, "Upper_CabPillar", new Vector3(px, 2.2375f, pz), 0.06f, 1.415f, 0.07f, TrimDark);
            // Beacon atap: aksesori (aktual tinggi 0.10) duduk di atap kabin 3.045.
            // Titik tertinggi struktur tetap 3.045 (spec B/E) — beacon ditambahkan
            // di atasnya dan dilaporkan terpisah saat validasi dimensi.
            // Beacon atap: aksesori pipih (tinggi aktual 0.05) supaya titik
            // tertinggi tetap = spec E 3.045.
            var beacon = Cyl(cab.transform, "Upper_CabBeacon", 0.06f, 0.02f, new Color(1f, 0.45f, 0.05f));
            beacon.localPosition = new Vector3(0.77f, 3.025f, -0.72f);

            // Switch ala LOTO MENEMPEL muka depan kabin (tanpa tiang — koreksi user
            // v7): kotak + tag merah nongol dari muka -Z kabin, knob & lampu status
            // menghadap pemain. Tinggi mata-badan pemain dari tanah (world ~2,2 m).
            var swRoot = new GameObject("EngineSwitchAssembly"); // kontainer kosong scale 1
            swRoot.transform.SetParent(cab.transform, false);
            swRoot.transform.localPosition = new Vector3(0.77f, 1.70f, -1.40f);
            Box(swRoot.transform, "EngineSwitchBody", Vector3.zero, 0.34f, 0.50f, 0.16f, DarkGrey);
            AddBox(swRoot.transform, "EngineSwitchTag", new Vector3(0f, -0.33f, 0f), 0.18f, 0.14f, 0.02f, FilterRed); // tag LOTO
            var knob = Box(swRoot.transform, "EngineSwitch", new Vector3(0f, 0.12f, -0.08f), 0.16f, 0.16f, 0.05f, SafetyYellow);
            var lampBox = Box(swRoot.transform, "EngineStatusLamp", new Vector3(0f, 0.30f, -0.07f), 0.10f, 0.05f, 0.03f, FilterRed);
            var swi = knob.gameObject.AddComponent<Interactable>();
            swi.Configure("Engine Switch (kunci kontak)", PartCondition.Unknown, TaskAction.None, null,
                "Unit HIDUP. [E] untuk MEMATIKAN mesin (langkah safety pertama).");
            var engCtrl = swRoot.AddComponent<EngineSwitchController>();
            var soSw = new SerializedObject(engCtrl);
            SetField(soSw, "knob", knob.gameObject);
            SetField(soSw, "lamp", lampBox.GetComponent<Renderer>());
            SetField(soSw, "switchInteractable", swi);
            var pRun = soSw.FindProperty("knobRunY"); if (pRun != null) pRun.floatValue = 0.12f;
            var pOff = soSw.FindProperty("knobOffY"); if (pOff != null) pOff.floatValue = -0.06f;
            soSw.ApplyModifiedPropertiesWithoutUndo();

            // =================================================================
            // AIR FILTER (v8, fakta lapangan user): sisi KIRI unit (muka +X),
            // di BELAKANG kabin (z 0,15..1,05) — bay cekung + pintu engsel +
            // elemen silinder radial-seal di dalam. Kabin z -1,34..-0,10,
            // jadi bay ini persis di belakangnya.
            // =================================================================
            var airRoot = new GameObject("Engine_AirFilterBay");
            airRoot.transform.SetParent(upper.transform, false);
            // v12: lambung bodi kini ±1.30 (spec C 2.700 lebar total termasuk
            // track). Bingkai & pintu sebelumnya di 1.42/1.44 = menonjol 0.16 m
            // dari lambung -> lebar unit jadi 3.41 m. Semua dirapatkan.
            Box(airRoot.transform, "AirFilterBay_BackWall", new Vector3(1.00f, 1.98f, 0.60f), 0.05f, 1.00f, 0.95f, EngineDark);
            Box(airRoot.transform, "AirFilterBay_Floor", new Vector3(1.13f, 1.53f, 0.60f), 0.30f, 0.06f, 0.95f, DarkGrey);
            Box(airRoot.transform, "AirFilterBay_Roof", new Vector3(1.13f, 2.44f, 0.60f), 0.30f, 0.05f, 0.95f, DarkGrey);
            // Bingkai bukaan di muka kiri (x +1.30 = lambung)
            Box(airRoot.transform, "AirFilterBay_FrameTop", new Vector3(1.30f, 2.425f, 0.60f), 0.05f, 0.07f, 1.00f, BodyYellow);
            Box(airRoot.transform, "AirFilterBay_FrameBottom", new Vector3(1.30f, 1.555f, 0.60f), 0.05f, 0.07f, 1.00f, BodyYellow);
            Box(airRoot.transform, "AirFilterBay_FrameFront", new Vector3(1.30f, 1.99f, 0.115f), 0.05f, 0.94f, 0.07f, BodyYellow);
            Box(airRoot.transform, "AirFilterBay_FrameRear", new Vector3(1.30f, 1.99f, 1.085f), 0.05f, 0.94f, 0.07f, BodyYellow);
            // Elemen air filter: canister berdiri + wing nut di atas + selang masuk
            // v11 sesuai OMM p325: DUA elemen (luar + dalam) + cover 4 hook
            // (bukan engsel) + vacuator valve di cover.
            var airOuter = Cyl(upper.transform, "Engine_AirFilterOuter", 0.16f, 0.21f, PanelWhite);
            airOuter.localPosition = new Vector3(1.22f, 1.86f, 0.60f);
            Bind(airOuter.gameObject, "Air Filter Outer Element (elemen luar)", PartCondition.Unknown, "Ganti setelah 6x dibersihkan / 1 tahun. Bersihkan hanya saat lampu clogging nyala.", true);
            var airInner = Cyl(upper.transform, "Engine_AirFilterInner", 0.10f, 0.20f, SafetyYellow);
            airInner.localPosition = new Vector3(1.22f, 1.86f, 0.60f);
            Bind(airInner.gameObject, "Air Filter Inner Element (elemen dalam)", PartCondition.Unknown, "JANGAN dibuka sembarangan — pelindung terakhir mesin dari debu.", true);
            var airHose = Cyl(upper.transform, "AirFilter_IntakeHose", 0.07f, 0.30f, TrimDark);
            airHose.localPosition = new Vector3(1.22f, 2.30f, 0.25f);
            airHose.localRotation = Quaternion.Euler(90f, 0f, 0f);
            // Cover lepas-pasang ala OMM: 4 hook di bingkai + cover yang [E]
            // melepasnya (geser keluar + tilt via HookedCoverController).
            foreach (var hp in new[] { new Vector3(-1.30f, 2.40f, 0.16f), new Vector3(-1.30f, 2.40f, 1.04f), new Vector3(-1.30f, 1.58f, 0.16f), new Vector3(-1.30f, 1.58f, 1.04f) })
            {
                // hook di bingkai kiri (x +1,42): mirror tanda X untuk muka +X
                AddBox(upper.transform, "AirFilterHook", new Vector3(-hp.x, hp.y, hp.z), 0.03f, 0.05f, 0.05f, SteelGrey);
            }
            var airCover = Box(upper.transform, "Engine_AirFilterDoor", new Vector3(1.32f, 1.99f, 0.60f), 0.05f, 0.94f, 0.97f, BodyYellow);
            var airCoverHook = airCover.gameObject.AddComponent<HookedCoverController>();
            var soAir = new SerializedObject(airCoverHook);
            var pAirOff = soAir.FindProperty("openOffset"); if (pAirOff != null) pAirOff.vector3Value = new Vector3(0.22f, 0.06f, 0f);
            var pAirEul = soAir.FindProperty("openEuler"); if (pAirEul != null) pAirEul.vector3Value = new Vector3(0f, 0f, 16f);
            soAir.ApplyModifiedPropertiesWithoutUndo();
            var adi = airCover.gameObject.AddComponent<Interactable>();
            adi.Configure("Air Filter Cover (penutup filter udara)", PartCondition.Unknown, TaskAction.None, null, "[E] lepas cover — 4 hook, elemen luar & dalam ada di dalam.");
            AddBox(upper.transform, "AirDoorHandle", new Vector3(1.33f, 1.99f, 0.60f), 0.04f, 0.20f, 0.04f, TrimDark);
            // Vacuator valve di cover (OMM: buang debu dari vacuator valve)
            AddBox(upper.transform, "AirFilter_VacuatorValve", new Vector3(1.35f, 1.72f, 0.35f), 0.06f, 0.10f, 0.06f, TrimDark);

            // Fuel tank: kanan-depan unit (kanan = -X saat unit menghadap -Z) — berseberangan dengan kabin (+X)
            var fuelTank = Box(upper.transform, "Upper_FuelTank", new Vector3(-0.86f, 1.90f, -0.72f), 0.84f, 0.75f, 1.15f, TankBlack);
            var fti = fuelTank.gameObject.AddComponent<Interactable>();
            fti.Configure("Fuel Tank (tangki solar)", PartCondition.Unknown, TaskAction.None, null, "Bank filter servis ada di sisi kanan, di belakang tangki hidraulik.");
            var fuelCap = Cyl(upper.transform, "Upper_FuelCap", 0.08f, 0.03f, SteelGrey);
            fuelCap.localPosition = new Vector3(-0.86f, 2.29f, -1.00f);

            // Hydraulic tank: kanan-belakang + sight gauge di muka kanan
            var hydRoot = new GameObject("Upper_HydTankAssembly");
            hydRoot.transform.SetParent(upper.transform, false);
            var hydTank = Box(hydRoot.transform, "Upper_HydTank", new Vector3(-0.86f, 1.88f, 0.42f), 0.84f, 0.70f, 1.05f, TankBlack);
            Box(hydRoot.transform, "HydSightGauge", new Vector3(-1.29f, 1.80f, 0.42f), 0.02f, 0.42f, 0.12f, GlassTeal);
            var hti = hydTank.gameObject.AddComponent<Interactable>();
            hti.Configure("Hydraulic Tank (tangki oli hidraulik)", PartCondition.Unknown, TaskAction.None, null, "Perhatikan sight gauge saat cek level.");
            var hydCap = Cyl(upper.transform, "Upper_HydCap", 0.07f, 0.03f, SteelGrey);
            hydCap.localPosition = new Vector3(-0.86f, 2.25f, 0.20f);

            // ---------- ENGINE BAY (tengah-belakang) ----------
            // Dinding kiri housing (kanan = side cover engsel)
            Box(upper.transform, "Engine_HousingWall_L", new Vector3(1.05f, 1.98f, 0.85f), 0.06f, 0.90f, 1.50f, BodyYellow);

            // Hood atas: pivot kosong DI GARIS ENGSEL kiri (hinge line sejajar Z).
            // v8: hood dipendekkan ke x -1,02..0,98 (spine mesin saja) — dulu
            // melintasi ruang udara bay filter kanan (atap bay nembus hood).
            var hoodPivot = new GameObject("HoodPivot");
            hoodPivot.transform.SetParent(upper.transform, false);
            hoodPivot.transform.localPosition = new Vector3(0.98f, 2.38f, 1.05f);
            var hood = Box(hoodPivot.transform, "Upper_EngineHood", new Vector3(-1.00f, 0.02f, 0f), 2.00f, 0.06f, 1.50f, BodyYellow);
            var hoodDoor = hoodPivot.AddComponent<SimpleHingedDoor>(); // door di PIVOT, bukan panel
            hoodDoor.openAngle = -55f;
            hoodDoor.HingeAxis = SimpleHingedDoor.Axis.Z;
            var hi = hood.gameObject.AddComponent<Interactable>();
            hi.Configure("Engine Hood (penutup ruang mesin)", PartCondition.Unknown, TaskAction.None, null, "Buka untuk akses engine bay.");
            // Panel slope belakang (hood turun ke arah counterweight — ciri Komatsu)
            var slope = Box(upper.transform, "Engine_HoodSlope", new Vector3(0f, 2.30f, 1.88f), 2.10f, 0.06f, 0.60f, BodyYellow);
            slope.localRotation = Quaternion.Euler(12f, 0f, 0f);
            // Panel atas hood warna gelap (ciri foto 1: hood dua warna) — anak hoodPivot biar ikut terbuka
            AddBox(hoodPivot.transform, "Engine_HoodTopPanel", new Vector3(-1.00f, 0.055f, 0f), 1.70f, 0.03f, 1.30f, EngineDark);
            // Strip samping tetap (v8): menutup jalur x -1,40..-1,02 di depan bay
            // (bay punya atap sendiri di z 0,975..2,225 — garis atap berundak)
            AddBox(upper.transform, "Engine_HoodSideStrip", new Vector3(-1.11f, 2.38f, 0.6375f), 0.38f, 0.06f, 0.675f, BodyYellow);

            // =================================================================
            // KOMPARTEMEN FILTER TERPADU (v8, permintaan user): SATU bay cekung
            // di muka kanan (z 1,00..2,20) berisi KETIGA filter utama di balik
            // SATU pintu panel penuh — dulu oil filter ke-hidden & bank terpisah.
            // =================================================================
            var bayRoot = new GameObject("Engine_FilterBay");
            bayRoot.transform.SetParent(upper.transform, false);
            // Interior bay (terlihat saat pintu buka): dinding belakang, rak, atap
            // v10: dinding mundur ke x -0.98 — dulu -1.12 MENEMBUS badan filter
            // (silinder filter menjorok s.d. -1.38..-1.05) = "oil filter gabung
            // dengan aset lain" (feedback user).
            Box(bayRoot.transform, "FilterBay_BackWall", new Vector3(-0.90f, 1.98f, 1.60f), 0.05f, 1.00f, 1.25f, EngineDark);
            Box(bayRoot.transform, "FilterBay_Shelf", new Vector3(-1.14f, 1.70f, 1.60f), 0.28f, 0.06f, 1.25f, DarkGrey);
            Box(bayRoot.transform, "FilterBay_Roof", new Vector3(-1.14f, 2.44f, 1.60f), 0.28f, 0.05f, 1.25f, DarkGrey);
            // Bingkai bukaan di lambung kanan (x -1.30 = spec lebar 2.700)
            Box(bayRoot.transform, "FilterBay_FrameTop", new Vector3(-1.30f, 2.395f, 1.60f), 0.05f, 0.07f, 1.30f, BodyYellow);
            Box(bayRoot.transform, "FilterBay_FrameBottom", new Vector3(-1.30f, 1.575f, 1.60f), 0.05f, 0.07f, 1.30f, BodyYellow);
            Box(bayRoot.transform, "FilterBay_FrameRear", new Vector3(-1.30f, 1.985f, 2.235f), 0.05f, 0.90f, 0.07f, BodyYellow);
            Box(bayRoot.transform, "FilterBay_FrameFront", new Vector3(-1.30f, 1.985f, 0.965f), 0.05f, 0.90f, 0.07f, BodyYellow);
            // SATU pintu penuh: engsel tepi BELAKANG, buka keluar ke ekor 50°
            var coverPivot = new GameObject("SideCoverPivot");
            coverPivot.transform.SetParent(upper.transform, false);
            coverPivot.transform.localPosition = new Vector3(-1.29f, 2.00f, 2.20f);
            var cover = Box(coverPivot.transform, "Upper_SideCover", new Vector3(0.03f, 0f, -0.61f), 0.06f, 0.92f, 1.24f, BodyYellow);
            var coverDoor = coverPivot.AddComponent<SimpleHingedDoor>();
            // v11: 50 -> 70° — panel nempel ke ekor, slot oil filter (paling
            // depan bay) bebas dari garis pandang pemain (dulu kependem pintu).
            coverDoor.openAngle = 70f;
            coverDoor.HingeAxis = SimpleHingedDoor.Axis.Y;
            var ci = cover.gameObject.AddComponent<Interactable>();
            ci.Configure("Side Cover (kompartemen filter servis)", PartCondition.Unknown, TaskAction.None, null, "[E] buka pintu — pre-filter, main fuel & oil filter ada di dalam.");
            // Handle di tepi BEBAS (depan) + 2 engsel di garis pivot (belakang)
            AddBox(coverPivot.transform, "CoverHandle", new Vector3(-0.08f, 0.10f, -1.18f), 0.05f, 0.22f, 0.05f, TrimDark);
            AddBox(coverPivot.transform, "CoverHingeTop", new Vector3(0f, 0.40f, 0f), 0.08f, 0.06f, 0.10f, SteelGrey);
            AddBox(coverPivot.transform, "CoverHingeBottom", new Vector3(0f, -0.40f, 0f), 0.08f, 0.06f, 0.10f, SteelGrey);
            // Louver di muka pintu (foto: ventilasi samping housing) — ikut berayun
            foreach (var lz in new[] { -0.40f, -0.75f, -1.10f })
                AddBox(coverPivot.transform, "Engine_HoodLouver", new Vector3(0f, -0.15f, lz), 0.02f, 0.30f, 0.18f, EngineDark);

            // Blok mesin 4-silinder ringkas (SAA4D107E-1): 0,85 × 0,55 × 1,10
            Box(upper.transform, "Engine_EngineBlock", new Vector3(-0.05f, 1.80f, 0.75f), 0.85f, 0.55f, 1.10f, EngineDark);
            Box(upper.transform, "Engine_ValveCover", new Vector3(-0.05f, 2.12f, 0.75f), 0.70f, 0.12f, 1.20f, SteelGrey);
            // Radiator pack di belakang engine, muka counterweight
            Box(upper.transform, "Engine_Radiator", new Vector3(0f, 1.93f, 1.72f), 1.90f, 0.80f, 0.16f, DarkGrey);
            // Turbo kecil di atas blok + knalpot vertikal di belakang kiri
            // CATATAN Cyl(): mesh silinder Unity tingginya 2 unit, jadi parameter
            // 'height' menghasilkan tinggi AKTUAL = 2 x height (lihat helper Cyl).
            // Turbo & knalpot WAJIB di bawah hood (top 2.41) — dulu knalpot
            // (height 0.55 -> aktual 1.10) menembus hood sampai y 3.10.
            var turbo = Cyl(upper.transform, "Engine_Turbo", 0.09f, 0.12f, SteelGrey);
            turbo.localPosition = new Vector3(0.25f, 2.15f, 1.25f);
            var muffler = Cyl(upper.transform, "Engine_Muffler", 0.11f, 0.20f, SteelGrey);
            muffler.localPosition = new Vector3(0.85f, 2.18f, 1.80f);

            // =================================================================
            // ISI KOMPARTEMEN (v8): ketiga filter BERDIRI di rak, berjajar z
            // 1,20 (main) — 1,60 (pre + WIFS) — 2,00 (oil), semua di x -1,22
            // dalam bay; buka pintu -> ketiganya kelihatan sekaligus.
            // =================================================================
            var bankRoot = new GameObject("Engine_FilterBank");
            bankRoot.transform.SetParent(upper.transform, false);

            // --- Oil Filter (v10: MAJU ke depan bay — dulu paling belakang +
            // nembus dinding = kependem; user minta peletakannya dibenerin) ---
            var ofSeat = Cyl(bankRoot.transform, "OilFilter_Seat", 0.17f, 0.05f, SteelGrey);
            ofSeat.localPosition = new Vector3(-1.10f, 1.78f, 1.20f);
            Bind(ofSeat.gameObject, "Dudukan Oil Filter", PartCondition.Unknown, "", true);
            // v11: oil filter PUTIH (spin-on umum) — beda instan dari filter fuel
            // merah; dulu ketutup pintu yang buka 50° (feedback user "hilang").
            var oilF = Cyl(bankRoot.transform, "Engine_OilFilter", 0.16f, 0.13f, PanelWhite);
            oilF.localPosition = new Vector3(-1.10f, 1.97f, 1.20f);
            Bind(oilF.gameObject, "Oil Filter (spin-on)", PartCondition.NeedsReplacement, "Filter kaleng — satu kompartemen dengan filter fuel.", true);

            // --- Main Fuel Filter (berdiri, belakang bay) ---
            var mfSeat = Cyl(bankRoot.transform, "MainFilter_Seat", 0.16f, 0.05f, SteelGrey);
            mfSeat.localPosition = new Vector3(-1.10f, 1.78f, 2.00f);
            Bind(mfSeat.gameObject, "Dudukan Main Filter", PartCondition.Unknown, "", true);
            var mainF = Cyl(bankRoot.transform, "Engine_MainFilter", 0.14f, 0.13f, FilterRed);
            mainF.localPosition = new Vector3(-1.10f, 1.97f, 2.00f);
            Bind(mainF.gameObject, "Main Fuel Filter", PartCondition.NeedsReplacement, "Di jalur solar sebelum common rail.", true);

            // --- Fuel Pre-Filter (tertinggi: bracket + mangkuk + drain valve + WIFS) ---
            AddBox(bankRoot.transform, "Upper_PreFilterBracket", new Vector3(-1.10f, 2.34f, 1.60f), 0.10f, 0.10f, 0.10f, DarkGrey);
            var pfSeat = Cyl(bankRoot.transform, "PreFilter_Seat", 0.13f, 0.05f, SteelGrey);
            pfSeat.localPosition = new Vector3(-1.10f, 2.28f, 1.60f);
            Bind(pfSeat.gameObject, "Dudukan Pre-Filter", PartCondition.Unknown, "", false);
            var pfBody = Cyl(bankRoot.transform, "Upper_PreFilter", 0.11f, 0.15f, FilterRed);
            pfBody.localPosition = new Vector3(-1.10f, 2.13f, 1.60f);
            Bind(pfBody.gameObject, "Fuel Pre-Filter (water separator)", PartCondition.NeedsReplacement, "Menyaring kasar + pisahkan air dari solar.", false);
            var bowl = Cyl(bankRoot.transform, "PreFilter_SedimentBowl", 0.10f, 0.09f, GlassTeal);
            bowl.localPosition = new Vector3(-1.10f, 1.91f, 1.60f);
            var valve = GameObject.CreatePrimitive(PrimitiveType.Cube);
            valve.name = "PreFilter_DrainValve";
            valve.transform.SetParent(bankRoot.transform, false);
            valve.transform.localPosition = new Vector3(-1.10f, 1.76f, 1.60f);
            valve.transform.localScale = Vector3.one * 0.10f;
            SetColor(valve, SafetyYellow);
            Bind(valve, "Drain Valve (keran pembuangan air)", PartCondition.Unknown, "Buka untuk buang air & sedimen dari mangkuk.", false);
            var wif = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            wif.name = "PreFilter_WIFS";
            wif.transform.SetParent(bankRoot.transform, false);
            wif.transform.localPosition = new Vector3(-1.20f, 2.20f, 1.60f);
            wif.transform.localScale = Vector3.one * 0.10f;
            SetColor(wif, SafetyYellow);
            Bind(wif, "Sensor Water-In-Fuel", PartCondition.Unknown, "Lepas konektornya sebelum membuka valve drain.", false);

            // Aksesoris mesin mengikuti blok (muka +z tetap ke platform belakang)
            var primer = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            primer.name = "PrimerPump";
            primer.transform.SetParent(upper.transform, false);
            primer.transform.localPosition = new Vector3(-0.45f, 2.24f, 1.20f);
            primer.transform.localScale = Vector3.one * 0.18f;
            SetColor(primer, SteelGrey);
            Bind(primer, "Primer Pump (pompa solar manual)", PartCondition.Unknown, "Pompa sampai keras untuk mengeluarkan udara.", true);

            var dipstick = GameObject.CreatePrimitive(PrimitiveType.Cube);
            dipstick.name = "Dipstick";
            dipstick.transform.SetParent(upper.transform, false);
            dipstick.transform.localPosition = new Vector3(0.55f, 2.00f, 1.15f);
            dipstick.transform.localRotation = Quaternion.Euler(0f, 0f, 15f);
            dipstick.transform.localScale = new Vector3(0.04f, 0.50f, 0.04f);
            SetColor(dipstick, SafetyYellow);
            Bind(dipstick, "Dipstick (tolak ukur oli)", PartCondition.Unknown, "", true);

            var filler = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            filler.name = "OilFillerCap";
            filler.transform.SetParent(upper.transform, false);
            filler.transform.localPosition = new Vector3(-0.35f, 2.22f, 1.05f);
            filler.transform.localScale = new Vector3(0.14f, 0.05f, 0.14f);
            SetColor(filler, SafetyYellow);
            Bind(filler, "Oil Filler Cap (lubang isi oli)", PartCondition.Unknown, "", true);

            var drainPlug = GameObject.CreatePrimitive(PrimitiveType.Cube);
            drainPlug.name = "OilDrainPlug";
            drainPlug.transform.SetParent(upper.transform, false);
            drainPlug.transform.localPosition = new Vector3(-0.91f, 1.70f, 2.235f); // di DALAM ceruk pintu servis oli (muka belakang CW)
            drainPlug.transform.localScale = new Vector3(0.11f, 0.11f, 0.06f); // pipih — kependem pintu saat tutup, nongol saat buka
            SetColor(drainPlug, SafetyYellow);
            Bind(drainPlug, "Oil Drain Plug", PartCondition.Unknown, "", true);

            // Titik penampungan: pre/main/oil di depan bank filter (deck kanan)
            MakeDrainPoint(upper.transform, "DrainPanPoint_PreFilter", new Vector3(-1.22f, 1.545f, 1.60f));
            MakeDrainPoint(upper.transform, "DrainPanPoint_OilFilter", new Vector3(-1.22f, 1.545f, 1.20f)); // v10: ikut oil yang maju
            MakeDrainPoint(upper.transform, "DrainPanPoint_MainFilter", new Vector3(-1.22f, 1.545f, 2.00f)); // v10: ikut main yang mundur

            // =================================================================
            // ATTACHMENT — geometri dari solver (semua angka spec OMM hlm 5-2):
            //   chord boom 5.700 (one-piece) | arm 2.925 | pin bucket -> gigi 1.200
            //   A 9.485 -> titik terdepan = ujung boom (-6.650) ; bucket terlipat
            //   B/E 3.045 -> apex boom = tinggi kabin (pose GAMBAR SPEC)
            // Boom BERTEKUK (gooseneck) — ciri PC200: ruas akar naik 32 deg,
            // ruas utama hampir datar (0 deg), knee di 28% panjang profil.
            // Boom LURUS tidak bisa memenuhi A dan B sekaligus -> tekukan wajib.
            // =================================================================
            Vector3 pinU = BoomFootPin;
            // Pin & yoke akar boom: dua cheek + yoke tebal mengapit foot pin
            AddBox(upper.transform, "Attachment_BoomCheek_L", new Vector3(-0.28f, pinU.y, -1.32f), 0.10f, 0.52f, 0.30f, BodyYellow);
            AddBox(upper.transform, "Attachment_BoomCheek_R", new Vector3(0.28f, pinU.y, -1.32f), 0.10f, 0.52f, 0.30f, BodyYellow);
            var footPin = Cyl(upper.transform, "Attachment_BoomFootPin", 0.09f, 0.66f, SteelGrey);
            footPin.localPosition = new Vector3(0f, pinU.y, pinU.z);
            footPin.localRotation = Quaternion.Euler(0f, 0f, 90f);
            AddBox(upper.transform, "Attachment_BoomYokeL", new Vector3(-0.30f, pinU.y, pinU.z + 0.22f), 0.16f, 0.68f, 0.50f, BodyYellow);
            AddBox(upper.transform, "Attachment_BoomYokeR", new Vector3(0.30f, pinU.y, pinU.z + 0.22f), 0.16f, 0.68f, 0.50f, BodyYellow);

            Vector3 kneeU = BoomKneePos;
            Vector3 tipU = BoomTipPos;
            Vector3 dirSeg1 = (kneeU - pinU).normalized;   // ruas akar (naik)
            Vector3 dirSeg2 = (tipU - kneeU).normalized;   // ruas utama (datar)

            // --- BOOM dua ruas (gooseneck) ---
            Beam(upper.transform, "Attachment_Boom", pinU, kneeU, BoomThickness, BoomHeight, BodyYellow);
            Beam(upper.transform, "Attachment_BoomMain", kneeU, tipU, BoomThickness, BoomHeight, BodyYellow);
            // Kaki/rib penguat di dalam tekukan (casted corner khas Komatsu)
            var kneeGusset = AddBox(upper.transform, "Attachment_BoomKneeGusset", kneeU + new Vector3(0f, -0.22f, 0f), 0.44f, 0.22f, 0.46f, BodyYellow);
            kneeGusset.localRotation = Quaternion.LookRotation(dirSeg2, Vector3.up);

            // Pin & shroud sambungan boom-arm. Dijaga TIDAK melewati ujung boom
            // di -6.650 supaya overall length tetap = spec A 9.485 (sebelumnya
            // shroud menjorok ke -6.898 = unit jadi 9.86 m).
            var tipJoint = Cyl(upper.transform, "Attachment_BoomTipJoint", 0.09f, 0.15f, SteelGrey);
            tipJoint.localPosition = tipU - dirSeg2 * 0.11f;
            tipJoint.localRotation = Quaternion.Euler(0f, 0f, 90f);
            var tipShroud = AddBox(upper.transform, "Attachment_BoomTipShroud", tipU - dirSeg2 * 0.20f, 0.46f, 0.34f, 0.36f, BodyYellow);
            tipShroud.localRotation = Quaternion.LookRotation(dirSeg2, Vector3.up);

            // --- ARM 2.925 m: dari ujung boom turun ke belakang-bawah ---
            Vector3 armEndU = ArmEndPos;
            Vector3 dirArmU = (armEndU - tipU).normalized;
            // Diinset 0.10 dari ujung: sudut balok yang dirotasi dulu menjorok
            // 0.14 m melewati titik terdepan sehingga overall length 9.67 m.
            Beam(upper.transform, "Attachment_Arm", tipU + dirArmU * 0.18f, armEndU, 0.32f, 0.30f, BodyYellow);
            // Pin pivot bucket di ujung arm
            var bucketPin = Cyl(upper.transform, "Attachment_BucketPin", 0.09f, 0.62f, SteelGrey);
            bucketPin.localPosition = armEndU;
            bucketPin.localRotation = Quaternion.Euler(0f, 0f, 90f);
            // Clevis: dua pelat di ujung arm mengapit pin bucket
            var clevisTop = AddBox(upper.transform, "Attachment_ArmClevisTop", armEndU + new Vector3(0f, 0.15f, 0f), 0.30f, 0.11f, 0.42f, BodyYellow);
            clevisTop.localRotation = Quaternion.LookRotation(dirArmU, Vector3.up);
            var clevisBot = AddBox(upper.transform, "Attachment_ArmClevisBottom", armEndU + new Vector3(0f, -0.15f, 0f), 0.30f, 0.11f, 0.42f, BodyYellow);
            clevisBot.localRotation = Quaternion.LookRotation(dirArmU, Vector3.up);
            // Wear pad arm (3 pasang pelat di sisi arm)
            foreach (float t in new[] { 0.9f, 1.6f, 2.3f })
            {
                var padL = AddBox(upper.transform, "Attachment_ArmWearPad_L", tipU + dirArmU * t + Vector3.left * 0.20f, 0.05f, 0.10f, 0.30f, SteelGrey);
                padL.localRotation = Quaternion.LookRotation(dirArmU, Vector3.up);
                var padR = AddBox(upper.transform, "Attachment_ArmWearPad_R", tipU + dirArmU * t + Vector3.right * 0.20f, 0.05f, 0.10f, 0.30f, SteelGrey);
                padR.localRotation = Quaternion.LookRotation(dirArmU, Vector3.up);
            }

            // --- BUCKET: sumbu lokal +Z = arah pin -> ujung gigi ---
            // Dengan LookRotation(dirPinKeGigi) maka anak di (x, 0, 1.200) jatuh
            // TEPAT di titik gigi hasil solver (= radius pin->gigi 1.200 spec ideal).
            Vector3 bucketPosU = armEndU;
            // Arah pin->gigi dari konstanta solver. LookRotation menjadikan
            // +Z lokal = arah itu dan +Y lokal = "atas" bucket (naik di dunia),
            // sehingga koordinat anak (x, +y, +z) SELALU menjauh dari tanah.
            Vector3 dirBucketU = (BucketTeethPos - ArmEndPos).normalized;
            var bucket = new GameObject("Attachment_Bucket");
            bucket.transform.SetParent(upper.transform, false);
            bucket.transform.localPosition = bucketPosU;
            bucket.transform.localRotation = Quaternion.LookRotation(dirBucketU, Vector3.up);
            // ---- Rancangan parametrik v12c (semua di koordinat LOKAL) ----
            // Versi sebelumnya menaruh Body/Floor/Side di y lokal NEGATIF ->
            // memutar ke bawah -> bucket menembus tanah (terdeteksi verifier).
            // Sekarang y lokal selalu positif: titik terendah seluruh bucket
            // = gigi (y dunia +0.020), badan bucket terangkat 0.07-0.94 m.
            Box(bucket.transform, "Attachment_Bucket_Back",  new Vector3(0f, 0.32f, 0.20f), BucketWidth, 0.64f, 0.10f, SteelGrey);
            Box(bucket.transform, "Attachment_Bucket_Floor", new Vector3(0f, 0.28f, 0.62f), BucketWidth, 0.10f, 0.84f, SteelGrey);
            Box(bucket.transform, "Attachment_Bucket_Edge",  new Vector3(0f, 0.13f, 1.02f), BucketWidth, 0.12f, 0.40f, SteelGrey);
            Box(bucket.transform, "Attachment_Bucket_SideL", new Vector3(-BucketWidth * 0.5f, 0.32f, 0.56f), 0.07f, 0.64f, 0.92f, SteelGrey);
            Box(bucket.transform, "Attachment_Bucket_SideR", new Vector3(BucketWidth * 0.5f, 0.32f, 0.56f), 0.07f, 0.64f, 0.92f, SteelGrey);
            // 6 gigi bucket (0.8 m3 GP) — ujung gigi tepat di radius 1.200 dari pin
            foreach (float toothX in new[] { -0.42f, -0.252f, -0.084f, 0.084f, 0.252f, 0.42f })
            {
                var tooth = Box(bucket.transform, "Attachment_Bucket_Tooth", new Vector3(toothX, 0.05f, 1.05f), 0.09f, 0.10f, 0.30f, TrimDark);
                tooth.localRotation = Quaternion.Euler(8f, 0f, 0f);
            }
            AddBox(bucket.transform, "Attachment_Bucket_SideCutterL", new Vector3(-BucketWidth * 0.5f - 0.03f, 0.14f, 0.92f), 0.05f, 0.18f, 0.50f, TrimDark);
            AddBox(bucket.transform, "Attachment_Bucket_SideCutterR", new Vector3(BucketWidth * 0.5f + 0.03f, 0.14f, 0.92f), 0.05f, 0.18f, 0.50f, TrimDark);
            // Heel shroud: tumit bucket di sisi BELAKANG bawah (dekat pin)
            AddBox(bucket.transform, "Attachment_Bucket_HeelShroud", new Vector3(0f, 0.10f, 0.18f), BucketWidth * 0.98f, 0.20f, 0.28f, TrimDark);
            // Link bar bucket (sambungan ke silinder bucket) — di atas pivot
            var bucketLink = AddBox(upper.transform, "Attachment_BucketLink", armEndU + new Vector3(0f, 0.42f, 0.28f), 0.16f, 0.14f, 0.62f, SteelGrey);
            bucketLink.localRotation = Quaternion.LookRotation(dirArmU, Vector3.up);

            // --- Silinder hidraulik (titik di ruang bodi — tersambung nyata) ---
            AddBox(upper.transform, "HydCyl_BoomBoss", new Vector3(0f, 1.34f, -0.62f), 0.26f, 0.42f, 0.26f, BodyYellow);
            Beam(upper.transform, "HydCyl_Boom", new Vector3(0f, 1.42f, -0.66f), pinU + dirSeg1 * 1.15f, 0.18f, 0.18f, SteelGrey);
            // Silinder arm duduk di sisi atas boom; dijaga tepi atasnya <= 3.045
            // (dulu offset 0.36 -> top 3.16, melampaui spec B = tinggi unit).
            Beam(upper.transform, "HydCyl_Arm", kneeU + new Vector3(0f, 0.23f, -0.18f), tipU + dirArmU * 1.15f, 0.12f, 0.12f, SteelGrey);
            Beam(upper.transform, "HydCyl_Bucket", tipU + dirArmU * 2.05f + new Vector3(0f, 0.26f, 0f), armEndU + new Vector3(0f, 0.46f, 0.30f), 0.11f, 0.11f, SteelGrey);

            // --- Selang hidraulik: mengikuti KEDUA ruas boom (bukan garis lurus) ---
            Vector3 hoseA = new Vector3(0.20f, 0.24f, 0f);
            Vector3 hoseB = new Vector3(0.20f, -0.24f, 0f);
            Beam(upper.transform, "HydHose_Boom_1", pinU + hoseA, kneeU + hoseA, 0.05f, 0.05f, TrimDark);
            Beam(upper.transform, "HydHose_Boom_1b", kneeU + hoseA, tipU + hoseA, 0.05f, 0.05f, TrimDark);
            Beam(upper.transform, "HydHose_Boom_2", pinU + hoseB, kneeU + hoseB, 0.05f, 0.05f, TrimDark);
            Beam(upper.transform, "HydHose_Boom_2b", kneeU + hoseB, tipU + hoseB, 0.05f, 0.05f, TrimDark);
            Beam(upper.transform, "HydHose_Arm", tipU + new Vector3(0.16f, 0.16f, 0f) - dirSeg2 * 0.10f, armEndU + new Vector3(0.16f, 0.16f, 0f), 0.045f, 0.045f, TrimDark);
            // Walkway inspeksi di puncak boom (4 plank, ikut kemiringan ruas)
            for (int i = 0; i < 4; i++)
            {
                bool onSeg1 = i < 2;
                Vector3 a = onSeg1 ? pinU : kneeU;
                Vector3 dir = onSeg1 ? dirSeg1 : dirSeg2;
                float t = onSeg1 ? (0.55f + i * 0.55f) : (0.55f + (i - 2) * 1.65f);
                // plank anti-selip di puncak boom; pusat dijaga supaya tepi atas
                // tidak melewati 3.045 (= spec B, juga tinggi kabin)
                var plank = AddBox(upper.transform, "Attachment_BoomWalkway_" + (i + 1),
                    a + dir * t + new Vector3(0f, BoomHeight * 0.5f - 0.05f, 0f), 0.42f, 0.02f, 0.58f, SteelGrey);
                plank.localRotation = Quaternion.LookRotation(dir, Vector3.up);
            }

            // ---------- HANDRAIL jalur jalan kiri (kabin -> engine bay) ----------
            // v8: digeser maju (z -0,30/-0,05) — dulu nembus lantai bay air filter
            foreach (float z in new[] { -0.30f, -0.05f })
                AddBox(upper.transform, "Upper_WalkRailPost", new Vector3(1.32f, 2.15f, z), 0.05f, 1.25f, 0.05f, SafetyYellow);
            AddBox(upper.transform, "Upper_WalkRail_1", new Vector3(1.32f, 2.72f, -0.175f), 0.05f, 0.05f, 0.40f, SafetyYellow);
            AddBox(upper.transform, "Upper_WalkRail_2", new Vector3(1.32f, 2.45f, -0.175f), 0.05f, 0.05f, 0.40f, SafetyYellow);

            // ---------- DECAL (v9): teks unit — quad transparan URP ----------
            // Normal quad Unity = -Z: muka kanan unit (-X) butuh rot Y +90,
            // muka kiri (+X) butuh -90, muka depan (-Z) 0. Semua di PERMUKAAN
            // TETAP (tanki/kabin) atau anak pintu (ikut berayun) — bukan badan
            // yang dibuka. Font generik — logo resmi butuh asset resmi Komatsu.
            DecalQuad(upper.transform, "Decal_KOMATSU_FuelTank", "decal_komatsu", new Vector3(-1.29f, 2.02f, -0.72f), new Vector3(0f, 90f, 0f), 0.72f, 0.15f);
            DecalQuad(upper.transform, "Decal_PC200_FuelTank", "decal_pc200", new Vector3(-1.29f, 1.82f, -0.72f), new Vector3(0f, 90f, 0f), 0.60f, 0.13f);
            DecalQuad(upper.transform, "Decal_PC200_HydTank", "decal_pc200", new Vector3(-1.29f, 2.10f, 0.42f), new Vector3(0f, 90f, 0f), 0.60f, 0.13f);
            DecalQuad(airCover.transform, "Decal_KOMATSU_AirDoor", "decal_komatsu", new Vector3(0.03f, 0.30f, 0.0f), new Vector3(0f, -90f, 0f), 0.45f, 0.11f);
            DecalQuad(upper.transform, "Decal_KOMATSU_CabFront", "decal_komatsu", new Vector3(0.77f, 2.88f, -1.345f), new Vector3(0f, 0f, 0f), 0.50f, 0.12f);
        }

        /// <summary>Quad decal dari PNG transparan (Unlit/Transparent, tanpa collider). Skip + warning bila tekstur belum ada.</summary>
        private static void DecalQuad(Transform parent, string name, string texBaseName, Vector3 localPos, Vector3 euler, float width, float height)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/_Project/Art/Decals/{texBaseName}.png");
            if (tex == null)
            {
                Debug.LogWarning($"[Bengkel] Decal '{texBaseName}.png' tidak ketemu — {name} dilewati.");
                return;
            }
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent, false);
            quad.transform.localPosition = localPos;
            quad.transform.localRotation = Quaternion.Euler(euler);
            quad.transform.localScale = new Vector3(width, height, 1f);
            Object.DestroyImmediate(quad.GetComponent<MeshCollider>()); // decal tidak perlu collider
            // URP: built-in Unlit/Transparent = magenta. Pakai URP/Unlit + surface
            // transparent manual (resep standar URP) supaya PNG alpha kebaca.
            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            mat.name = name + "_Mat";
            mat.SetFloat("_Surface", 1f); // Transparent
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            mat.SetTexture("_BaseMap", tex);
            mat.mainTexture = tex;
            quad.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void MakeDrainPoint(Transform upper, string name, Vector3 pos)
        {
            var dp = new GameObject(name);
            dp.transform.SetParent(upper, false);
            dp.transform.localPosition = pos;
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "Marker";
            Object.DestroyImmediate(marker.GetComponent<Collider>());
            marker.transform.SetParent(dp.transform, false);
            marker.transform.localScale = new Vector3(0.8f, 0.02f, 0.8f);
            SetColor(marker, SafetyYellow);
            var it = dp.AddComponent<Interactable>();
            it.Configure("Titik penampung drain pan", PartCondition.Unknown, TaskAction.None, null, "[E] meletakkan drain pan di sini.");
        }

        /// <summary>Track loop parametrik: jalur bawah > busur belakang > jalur atas > busur depan.</summary>
        private static void BuildTrackLoop(Transform parent, string side, float x)
        {
            // v12: SEMUA dari spec OMM hlm 5-2:
            //   G overall length of track 4.070  -> halfLen lurus = H/2 = 1.6375
            //   H distance between tumbler centers 3.275 -> radius busur = (G-H)/2 = 0.3975
            // Cek: 2*(H) + 2*pi*r = 2*3.275 + 2*pi*0.3975 = 9.048 m (keliling loop)
            // Jumlah shoe = round(keliling / pitch 0.190) = 48 per sisi (asli PC200: 45-49)
            float halfLen = TrackTumblerHalf;    // 1.6375 (dulu 1.41 — track kekecilan)
            float r = TrackArcRadius;            // 0.3975 (dulu 0.42 ditebak)
            float yBot = TrackShoeYBot;          // 0.075 (tebal shoe 0.09)
            float yTop = TrackYTop;              // 0.870
            float shoePitch = SpecTrackPitch;    // 0.190 (dulu 0.205 tanpa acuan)

            float straight = 2f * halfLen;
            float arc = Mathf.PI * r * 0.5f;
            float perimeter = 2f * straight + 2f * arc;
            int count = Mathf.RoundToInt(perimeter / shoePitch);

            for (int i = 0; i < count; i++)
            {
                float t = (i + 0.5f) / count * perimeter;
                Vector3 pos; float rotX;

                if (t < straight) // jalur bawah, bergerak +z
                {
                    pos = new Vector3(x, yBot, -halfLen + t);
                    rotX = 0f;
                }
                else if (t < straight + arc) // busur belakang naik
                {
                    float a = (t - straight) / r;
                    pos = new Vector3(x, yBot + r - Mathf.Cos(a) * r, halfLen + Mathf.Sin(a) * r);
                    rotX = -a * Mathf.Rad2Deg;
                }
                else if (t < 2f * straight + arc) // jalur atas, bergerak -z
                {
                    float u = t - straight - arc;
                    pos = new Vector3(x, yTop, halfLen - u);
                    rotX = 0f;
                }
                else // busur depan turun
                {
                    float a = (t - 2f * straight - arc) / r;
                    pos = new Vector3(x, yTop - r + Mathf.Cos(a) * r, -halfLen - Mathf.Sin(a) * r);
                    rotX = 180f - a * Mathf.Rad2Deg;
                }

                // lebar shoe = spec D 0.600; panjang shoe = pitch nyata loop
                var shoe = AddBox(parent, "TrackShoe_" + side + "_" + (i + 1), pos, SpecTrackWidth, TrackShoeThick, shoePitch * 0.86f, TrackBlack);
                shoe.localRotation = Quaternion.Euler(rotX, 0f, 0f);
                // Grouser bar (v8): lis baja di muka luar setiap shoe — grip nyata
                // Grouser = lis grip di muka LUAR (hadap tanah), bukan menyamping
                // keluar track. Untuk shoe jalur bawah turun (-Y), jalur atas +Y.
                bool onBottomRun = pos.y < (TrackYTop * 0.5f);
                var grouser = AddBox(parent, "TrackGrouser_" + side + "_" + (i + 1),
                    pos + new Vector3(0f, onBottomRun ? -0.07f : 0.07f, 0f),
                    SpecTrackWidth * 0.92f, 0.06f, shoePitch * 0.8f, TrackBlack);
                grouser.localRotation = Quaternion.Euler(rotX, 0f, 0f);
            }
        }

        /// <summary>Balok ter-orientasi dari titik a ke b (untuk boom/arm/cylinder).</summary>
        private static Transform Beam(Transform parent, string name, Vector3 a, Vector3 b, float thickness, float height, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            var dir = b - a;
            float len = dir.magnitude;
            go.transform.localPosition = (a + b) * 0.5f;
            go.transform.localRotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
            go.transform.localScale = new Vector3(thickness, height, len);
            SetColor(go, color);
            return go.transform;
        }

        /// <summary>Tambah Interactable (bridge dicari otomatis saat play via FindFirstObjectByType).</summary>
        private static void Bind(GameObject go, string label, PartCondition cond, string hint, bool engineBlock)
        {
            var it = go.AddComponent<Interactable>();
            it.Configure(label, cond, TaskAction.None, null, hint);
        }

        // =====================================================================
        // PLAYER + SISTEM GAMEPLAY
        // =====================================================================
        private static (InteractionSystem inter, TaskRuntimeBridge bridge) BuildPlayerAndSystems(Transform systemsParent)
        {
            var player = new GameObject("Player");
            player.transform.position = new Vector3(-4f, 0f, -8f);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.75f;
            cc.radius = 0.3f;
            cc.stepOffset = 0.75f; // unit 1.3x: anak tangga & step platform lebih tinggi
            cc.center = new Vector3(0f, 0.88f, 0f);
            player.AddComponent<FirstPersonPlayer>();

            var camGo = new GameObject("CameraHolder");
            camGo.transform.SetParent(player.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.fieldOfView = 70f;
            cam.tag = "MainCamera";
            camGo.AddComponent<AudioListener>();
            player.GetComponent<FirstPersonPlayer>().CameraHolder = camGo.transform;

            var interactionGo = new GameObject("InteractionSystem");
            interactionGo.transform.SetParent(systemsParent, false);
            var inter = interactionGo.AddComponent<InteractionSystem>();
            inter.SourceCamera = cam;
            inter.Range = 4.2f; // unit 1.3x: filter lebih tinggi/jauh dari mata

            var bridgeGo = new GameObject("TaskRuntimeBridge");
            bridgeGo.transform.SetParent(systemsParent, false);
            var bridge = bridgeGo.AddComponent<TaskRuntimeBridge>();
            var defs = AssetDatabase.FindAssets("t:" + nameof(TaskDefinition))
                .Select(guid => AssetDatabase.LoadAssetAtPath<TaskDefinition>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(d => d != null).ToList();
            if (defs.Count > 0)
            {
                var so = new SerializedObject(bridge);
                var prop = so.FindProperty("availableTasks");
                if (prop != null)
                {
                    prop.ClearArray();
                    foreach (var d in defs.OrderBy(d => d.name))
                    {
                        prop.InsertArrayElementAtIndex(prop.arraySize);
                        prop.GetArrayElementAtIndex(prop.arraySize - 1).objectReferenceValue = d;
                    }
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            return (inter, bridge);
        }

        // =====================================================================
        // UI
        // =====================================================================
        private static void BuildUI(Transform systemsParent, InteractionSystem interSys, TaskRuntimeBridge taskBridge)
        {
            var canvasGo = new GameObject("UICanvas");
            canvasGo.transform.SetParent(systemsParent, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // --- Crosshair ---
            var ch = new GameObject("Crosshair", typeof(Image));
            ch.transform.SetParent(canvasGo.transform, false);
            var chRect = ch.GetComponent<RectTransform>();
            chRect.anchorMin = chRect.anchorMax = chRect.pivot = new Vector2(0.5f, 0.5f);
            chRect.sizeDelta = new Vector2(10f, 10f);
            ch.GetComponent<Image>().color = Color.white;
            ch.AddComponent<CrosshairUI>();

            // --- Prompt kontekstual (bawah tengah) ---
            var promptRoot = new GameObject("PromptPanel", typeof(Image));
            promptRoot.transform.SetParent(canvasGo.transform, false);
            var pr = promptRoot.GetComponent<RectTransform>();
            pr.anchorMin = pr.anchorMax = pr.pivot = new Vector2(0.5f, 0f);
            pr.anchoredPosition = new Vector2(0f, 120f);
            pr.sizeDelta = new Vector2(720f, 84f);
            promptRoot.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.62f);
            var promptText = CreateText(promptRoot.transform, "PromptText", 22, TextAnchor.MiddleCenter, Color.white,
                new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(700f, 74f));

            // --- Checklist task (kiri atas) ---
            var listRoot = new GameObject("ChecklistPanel", typeof(Image));
            listRoot.transform.SetParent(canvasGo.transform, false);
            var lr = listRoot.GetComponent<RectTransform>();
            lr.anchorMin = lr.anchorMax = lr.pivot = new Vector2(0f, 1f);
            lr.anchoredPosition = new Vector2(24f, -24f);
            lr.sizeDelta = new Vector2(520f, 190f);
            listRoot.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.62f);
            var title = CreateText(listRoot.transform, "TaskTitle", 24, TextAnchor.MiddleLeft, SafetyYellow,
                new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(500f, 40f));
            var progress = CreateText(listRoot.transform, "Progress", 18, TextAnchor.MiddleRight, PanelWhite,
                new Vector2(1f, 1f), new Vector2(-16f, -30f), new Vector2(140f, 36f));
            var step = CreateText(listRoot.transform, "CurrentStep", 21, TextAnchor.UpperLeft, Color.white,
                new Vector2(0.5f, 0.5f), new Vector2(0f, -14f), new Vector2(496f, 110f));

            // --- Toast feedback (atas tengah) ---
            var toastRoot = new GameObject("ToastPanel", typeof(Image));
            toastRoot.transform.SetParent(canvasGo.transform, false);
            var tr = toastRoot.GetComponent<RectTransform>();
            tr.anchorMin = tr.anchorMax = tr.pivot = new Vector2(0.5f, 1f);
            tr.anchoredPosition = new Vector2(0f, -40f);
            tr.sizeDelta = new Vector2(1000f, 96f);
            toastRoot.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);
            var toastText = CreateText(toastRoot.transform, "ToastText", 21, TextAnchor.MiddleCenter, PanelWhite,
                new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(976f, 86f));

            var hudGo = new GameObject("HUD");
            hudGo.transform.SetParent(systemsParent, false);
            var hud = hudGo.AddComponent<HudController>();
            var soHud = new SerializedObject(hud);
            SetField(soHud, "interaction", interSys);
            SetField(soHud, "bridge", taskBridge);
            if (interSys == null || taskBridge == null)
                Debug.LogError("[Bengkel] HUD wiring GAGAL: InteractionSystem/TaskRuntimeBridge null!");
            SetField(soHud, "promptRoot", promptRoot);
            SetField(soHud, "promptText", promptText);
            SetField(soHud, "checklistRoot", listRoot);
            SetField(soHud, "taskTitleText", title);
            SetField(soHud, "progressText", progress);
            SetField(soHud, "currentStepText", step);
            SetField(soHud, "toastRoot", toastRoot);
            SetField(soHud, "toastText", toastText);

            promptRoot.SetActive(false);
            toastRoot.SetActive(false);
        }


        private static void SetField(SerializedObject so, string field, Object value)
        {
            var p = so.FindProperty(field);
            if (p == null)
            {
                Debug.LogWarning($"[Bengkel] Field '{field}' tidak ketemu saat wiring UI.");
                return;
            }
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Text CreateText(Transform parent, string name, int size, TextAnchor anchor, Color color,
            Vector2 anchorPt, Vector2 pos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(Text));
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = r.anchorMax = anchorPt;
            r.pivot = anchorPt;
            r.anchoredPosition = pos;
            r.sizeDelta = sizeDelta;
            var t = go.GetComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = size;
            t.alignment = anchor;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        // =====================================================================
        // TASK ASSETS (data SOP -> ScriptableObject)
        // =====================================================================
        private static int CreateAllTaskAssets()
        {
            int count = 0;
            count += CreateTaskAsset("TaskDef_FuelPreFilter", "Ganti Fuel Pre-Filter (Water Separator)",
                "Buang air/sedimen dari water separator lalu ganti elemen filter.",
                "Mesin MATI. Unit di permukaan datar. Kenakan sarung tangan & kacamata.",
                ProcedureCatalog.FuelPreFilterSteps(), $"{TaskDir}/TaskDef_FuelPreFilter.asset");
            count += CreateTaskAsset("TaskDef_MainFuelFilter", "Ganti Main Fuel Filter",
                "Ganti elemen filter utama jalur solar sebelum injection pump/common rail.",
                "Common rail sangat sensitif kotoran — jaga kebersihan komponen & tangan.",
                ProcedureCatalog.MainFuelFilterSteps(), $"{TaskDir}/TaskDef_MainFuelFilter.asset");
            count += CreateTaskAsset("TaskDef_OilFilter", "Ganti Oil Filter + Oli Mesin",
                "Kuras oli lama, ganti filter oli spin-on, isi oli baru sesuai level.",
                "Oli panas saat unit baru bekerja — tunggu sampai aman sebelum membuka drain.",
                ProcedureCatalog.OilFilterSteps(), $"{TaskDir}/TaskDef_OilFilter.asset");
            return count;
        }

        private static int CreateTaskAsset(string assetName, string title, string goal, string safety,
            IEnumerable<StepSpec> steps, string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<TaskDefinition>(path);
            var def = existing != null ? existing : ScriptableObject.CreateInstance<TaskDefinition>();

            def.TaskId = assetName;
            def.Title = title;
            def.Goal = goal;
            def.SafetyNote = safety;
            def.Steps = steps.Select(s => new StepSpec
            {
                StepId = s.StepId,
                Action = s.Action,
                TargetName = s.TargetName,
                Description = s.Description,
                CorrectPart = s.CorrectPart,
                DecoyParts = s.DecoyParts?.ToList() ?? new List<string>(),
            }).ToList();

            if (existing == null) AssetDatabase.CreateAsset(def, path);
            else EditorUtility.SetDirty(def);
            return 1;
        }

        // =====================================================================
        // HELPERS PRIMITIVE — SEMUA SetParent(parent, false) (ATURAN EMAS v3)
        // =====================================================================
        private static Transform Prim(Transform parent, string name, PrimitiveType type, Color color, float sx, float sy, float sz)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localScale = new Vector3(sx, sy, sz);
            SetColor(go, color);
            return go.transform;
        }

        private static Transform Box(Transform parent, string name, Vector3 localPos, float sx, float sy, float sz, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = new Vector3(sx, sy, sz);
            SetColor(go, color);
            return go.transform;
        }

        private static Transform AddBox(Transform parent, string name, Vector3 localPos, float sx, float sy, float sz, Color color)
        {
            if (parent == null)
            {
                Debug.LogError("[Bengkel] AddBox: parent null untuk '" + name + "'");
                return null;
            }
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = new Vector3(sx, sy, sz);
            SetColor(go, color);
            return go.transform;
        }

        /// <summary>
        /// Silinder. PENTING: mesh silinder bawaan Unity tingginya 2 unit (y -1..1),
        /// jadi tinggi AKTUAL objek = 2 x parameter <paramref name="height"/>.
        /// radius = radius aktual (diameter mesh 1 -> scale x/z = radius*2).
        /// </summary>
        private static Transform Cyl(Transform parent, string name, float radius, float height, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localScale = new Vector3(radius * 2f, height, radius * 2f);
            SetColor(go, color);
            return go.transform;
        }

        private static void SetColor(GameObject go, Color color)
        {
            var r = go.GetComponent<Renderer>();
            if (r == null) return;
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.name = go.name + "_Mat";
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            else mat.color = color;
            r.sharedMaterial = mat;
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets/_Project");
            EnsureFolder("Assets/_Project/Scenes");
            EnsureFolder("Assets/_Project/Data");
            EnsureFolder(TaskDir);
        }

        private static void EnsureFolder(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            var leaf = Path.GetFileName(path);
            if (string.IsNullOrEmpty(parent)) return;
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
