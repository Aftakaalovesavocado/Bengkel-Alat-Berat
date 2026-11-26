using System.Collections.Generic;

namespace BengkelAlatBerat.Tasks
{
    /// <summary>Satu sumber kosakata aksi -> kalimat perintah Bahasa Indonesia (dipakai engine & UI).</summary>
    public static class TaskVocab
    {
        private static readonly Dictionary<TaskAction, string> Verbs = new Dictionary<TaskAction, string>
        {
            { TaskAction.EngineOff,          "Matikan mesin" },
            { TaskAction.EngineOn,           "Hidupkan mesin (idle)" },
            { TaskAction.WaitCooldown,       "Tunggu mesin sampai aman diservis" },
            { TaskAction.OpenPanel,          "Buka access panel" },
            { TaskAction.ClosePanel,         "Tutup access panel" },
            { TaskAction.PlaceDrainPan,      "Letakkan wadah penampung (drain pan)" },
            { TaskAction.DisconnectSensor,   "Lepas konektor sensor water-in-fuel" },
            { TaskAction.ReconnectSensor,    "Sambung kembali konektor sensor" },
            { TaskAction.OpenDrainValve,     "Buka valve drain" },
            { TaskAction.CloseDrainValve,    "Tutup valve drain" },
            { TaskAction.UnscrewOld,         "Lepas filter lama (putar berlawanan arah jarum jam)" },
            { TaskAction.CleanSeat,          "Bersihkan dudukan filter dari kotoran" },
            { TaskAction.LubeSeal,           "Oles tipis solar/oli bersih ke seal filter baru" },
            { TaskAction.InstallNew,         "Pasang filter baru (tangan saja — JANGAN pakai tool)" },
            { TaskAction.PrimeFuel,          "Pompa primer sampai terasa keras/penuh tahanan" },
            { TaskAction.SelectPart,         "Pilih part yang kompatibel dengan unit ini" },
            { TaskAction.FillOil,            "Isi oli mesin baru" },
            { TaskAction.CheckDipstick,      "Cek level oli dengan dipstick" },
            { TaskAction.RunEngineCheck,     "Hidupkan idle & periksa kebocoran sekitar filter" },
        };

        public static string Verb(TaskAction action)
        {
            return Verbs.TryGetValue(action, out var v) ? v : action.ToString();
        }

        /// <summary>Kalimat instruksi lengkap satu langkah, siap tampil di UI.</summary>
        public static string Instruction(StepSpec step)
        {
            if (step == null) return "";
            return $"{Verb(step.Action)} — {step.TargetName}";
        }
    }
}
