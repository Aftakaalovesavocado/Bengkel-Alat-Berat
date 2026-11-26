using System.Collections.Generic;

namespace BengkelAlatBerat.Content
{
    /// <summary>
    /// KONTRAK NAMA: daftar objek interaktif yang dijamin ada di scene hasil
    /// BlockoutSceneGenerator. Dipakai test untuk memvalidasi bahwa setiap
    /// TargetName SOP punya objek nyata. Kalau generator berubah, ubah daftar ini.
    /// (PlayMode smoke test memvalidasi ulang terhadap scene sungguhan.)
    /// </summary>
    public static class SceneContract
    {
        public static readonly string[] InteractableNames =
        {
            // Workshop
            "EngineSwitch",
            "DrainPan_Pickup",
            "NewFilter_PreFilter",
            "NewFilter_MainFuel",
            "NewFilter_Oil",
            "NewFilter_DecoyA",
            "NewFilter_DecoyB",

            // Unit — tank & akses
            "Upper_FuelTank",
            "Upper_HydTank",
            "Upper_EngineHood",
            "Upper_SideCover",

            // Pre-filter assembly
            "Upper_PreFilter",
            "PreFilter_DrainValve",
            "PreFilter_WIFS",
            "PreFilter_Seat",

            // Engine bay
            "Engine_MainFilter",
            "Engine_OilFilter",
            "MainFilter_Seat",
            "OilFilter_Seat",
            "PrimerPump",
            "OilDrainPlug",
            "OilFillerCap",
            "Dipstick",

            // Titik penampungan
            "DrainPanPoint_PreFilter",
            "DrainPanPoint_MainFilter",
            "DrainPanPoint_OilFilter",
        };

        public static HashSet<string> InteractableNamesSet()
        {
            return new HashSet<string>(InteractableNames);
        }
    }
}
