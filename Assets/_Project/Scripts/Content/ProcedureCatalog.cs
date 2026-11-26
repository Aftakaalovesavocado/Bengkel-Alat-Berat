using System.Collections.Generic;
using BengkelAlatBerat.Tasks;

namespace BengkelAlatBerat.Content
{
    /// <summary>
    /// BOOTSTRAP KONTEN v0.1 — data mentah ketiga SOP sesuai GDD Bagian 9.
    /// Dipakai editor generator untuk mengisi asset ScriptableObject, dan test
    /// untuk memvalidasi alur. Saat konten final, instruktur cukup edit asset-nya.
    /// </summary>
    public static class ProcedureCatalog
    {
        public const string UnitId = "PC200-10M0";

        public static IEnumerable<StepSpec> FuelPreFilterSteps() => new[]
        {
            StepSpec.Create("PF-01", TaskAction.EngineOff, "EngineSwitch", "Safety gate: mesin mati sebelum tangan masuk area servis."),
            StepSpec.Create("PF-02", TaskAction.OpenPanel, "Upper_SideCover", "Side cover kanan membuka akses bank filter (pre-filter ada di baliknya)."),
            StepSpec.Create("PF-03", TaskAction.PlaceDrainPan, "DrainPanPoint_PreFilter", "Wadah penampung di bawah mangkuk sedimen."),
            StepSpec.Create("PF-04", TaskAction.DisconnectSensor, "PreFilter_WIFS", "Sensor water-in-fuel dilepas dulu biar nggak kena solar."),
            StepSpec.Create("PF-05", TaskAction.OpenDrainValve, "PreFilter_DrainValve", "Buang air & sedimen dari mangkuk sampai solar bersih keluar."),
            StepSpec.Create("PF-06", TaskAction.UnscrewOld, "Upper_PreFilter", "Putar berlawanan arah jarum jam."),
            StepSpec.Create("PF-07", TaskAction.CleanSeat, "PreFilter_Seat", "Dudukan harus bersih sebelum filter baru dipasang."),
            StepSpec.Create("PF-08", TaskAction.LubeSeal, "NewFilter_PreFilter", "Oles tipis solar/oli bersih ke seal/O-ring — jangan sampai kotor masuk."),
            StepSpec.Create("PF-09", TaskAction.InstallNew, "Upper_PreFilter", "Tangan saja: seal menyentuh dudukan + ±3/4 putaran. Over-tighten merusak seal!"),
            StepSpec.Create("PF-10", TaskAction.ReconnectSensor, "PreFilter_WIFS", "Sambung lagi konektor sensor."),
            StepSpec.Create("PF-11", TaskAction.PrimeFuel, "PrimerPump", "Krusial! Pompa sampai keras — udara harus keluar sebelum mesin hidup normal."),
        };

        public static IEnumerable<StepSpec> MainFuelFilterSteps() => new[]
        {
            StepSpec.Create("MF-01", TaskAction.EngineOff, "EngineSwitch", "Safety gate: mesin mati sebelum membuka hood."),
            StepSpec.Create("MF-02", TaskAction.OpenPanel, "Upper_SideCover", "Buka side cover kanan — main filter ada di bank filter belakang tangki hidraulik."),
            StepSpec.Create("MF-03", TaskAction.PlaceDrainPan, "DrainPanPoint_MainFilter", "Antisipasi solar tumpah saat melepas cartridge."),
            StepSpec.WithDecoys(StepSpec.Create("MF-04", TaskAction.SelectPart, "NewFilter_MainFuel", "Common rail SANGAT sensitif kotoran — ambil dari meja part: yang berlabel OEM sesuai parts book, jangan yang sekadar mirip."),
                "NewFilter_DecoyA",
                "NewFilter_DecoyB"),
            StepSpec.Create("MF-05", TaskAction.UnscrewOld, "Engine_MainFilter", "Cartridge single-piece, putar CCW."),
            StepSpec.Create("MF-06", TaskAction.CleanSeat, "MainFilter_Seat", "Kebersihan ekstra di titik ini."),
            StepSpec.Create("MF-07", TaskAction.LubeSeal, "NewFilter_MainFuel", "Seal baru dioles tipis sebelum dipasang."),
            StepSpec.Create("MF-08", TaskAction.InstallNew, "Engine_MainFilter", "Tangan saja — jangan pakai tool."),
            StepSpec.Create("MF-09", TaskAction.PrimeFuel, "PrimerPump", "Priming ulang wajib setiap sistem fuel dibuka."),
        };

        public static IEnumerable<StepSpec> OilFilterSteps() => new[]
        {
            StepSpec.Create("OF-01", TaskAction.EngineOff, "EngineSwitch", "Mesin mati dulu."),
            StepSpec.Create("OF-02", TaskAction.WaitCooldown, "EngineSwitch", "Oli mesin panas kalau unit baru dipakai — tunggu sampai aman."),
            StepSpec.Create("OF-03", TaskAction.OpenPanel, "Upper_SideCover", "Buka side cover kanan untuk akses oil filter di bank filter."),
            StepSpec.Create("OF-04", TaskAction.PlaceDrainPan, "DrainPanPoint_OilFilter", "Penampung oli bekas."),
            StepSpec.Create("OF-05", TaskAction.OpenDrainValve, "OilDrainPlug", "Buang oli lama sampai TUNTAS menetes."),
            StepSpec.WithDecoys(StepSpec.Create("OF-06", TaskAction.SelectPart, "NewFilter_Oil", "Spin-on sesuai spesifikasi unit ini — cocokkan label di meja part, bukan bentuk."),
                "NewFilter_DecoyA",
                "NewFilter_DecoyB"),
            StepSpec.Create("OF-07", TaskAction.UnscrewOld, "Engine_OilFilter", "Filter kaleng, putar CCW — hati-hati isinya masih sisa oli."),
            StepSpec.Create("OF-08", TaskAction.CleanSeat, "OilFilter_Seat", "Bersihkan dudukan di blok mesin."),
            StepSpec.Create("OF-09", TaskAction.LubeSeal, "NewFilter_Oil", "Oles tipis oli baru ke gasket karet."),
            StepSpec.Create("OF-10", TaskAction.InstallNew, "Engine_OilFilter", "Tangan: sentuh dudukan + ±3/4 putaran."),
            StepSpec.Create("OF-11", TaskAction.CloseDrainValve, "OilDrainPlug", "Jangan lupa tutup drain plug sebelum isi oli baru!"),
            StepSpec.Create("OF-12", TaskAction.FillOil, "OilFillerCap", "Isi sampai level sesuai spesifikasi (angka final menunggu validasi manual)."),
            StepSpec.Create("OF-13", TaskAction.CheckDipstick, "Dipstick", "Cek level dengan dipstick."),
            StepSpec.Create("OF-14", TaskAction.RunEngineCheck, "EngineSwitch", "Idle sebentar, periksa bocor di sekitar filter baru."),
            StepSpec.Create("OF-15", TaskAction.CheckDipstick, "Dipstick", "Setelah mesin mati & oli turun ke oil pan, cek ulang levelnya."),
        };
    }
}
