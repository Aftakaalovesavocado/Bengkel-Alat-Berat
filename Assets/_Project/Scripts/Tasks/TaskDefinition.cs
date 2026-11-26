using System.Collections.Generic;
using UnityEngine;

namespace BengkelAlatBerat.Tasks
{
    /// <summary>
    /// SATU PROSEDUR PERAWATAN SEBAGAI ASSET (D7).
    /// Instruktur bisa meninjau/mengubah urutan langkah lewat Inspector
    /// tanpa menyentuh kode sama sekali.
    /// </summary>
    [CreateAssetMenu(menuName = "Bengkel Alat Berat/Task Definition", fileName = "NewTaskDefinition")]
    public sealed class TaskDefinition : ScriptableObject
    {
        [Header("Identitas")]
        public string TaskId = "";
        public string Title = "";

        [Header("Briefing (tampil saat task dimulai)")]
        [TextArea(2, 4)] public string Goal = "";
        [TextArea(2, 4)] public string SafetyNote = "";

        [Header("Langkah-langkah (WAJIB berurutan sesuai SOP)")]
        public List<StepSpec> Steps = new List<StepSpec>();
    }
}
