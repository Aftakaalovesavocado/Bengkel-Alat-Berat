using System;
using System.Collections.Generic;
using System.Linq;

namespace BengkelAlatBerat.Tasks
{
    /// <summary>
    /// Data satu langkah prosedur — SERIALIZABLE supaya bisa disimpan di asset
    /// ScriptableObject (TaskDefinition) dan diedit instruktur lewat Inspector.
    /// </summary>
    [Serializable]
    public sealed class StepSpec
    {
        public string StepId = "";
        public TaskAction Action = TaskAction.None;
        public string TargetName = "";
        public string Description = "";
        public string SafetyNote = "";
        public string CorrectPart = "";
        public List<string> DecoyParts = new List<string>();
        public float WaitSeconds;

        /// <summary>Part yang dianggap benar untuk langkah SelectPart: CorrectPart jika diisi, kalau tidak TargetName (konvensi katalog).</summary>
        public string EffectiveCorrectPart =>
            string.IsNullOrEmpty(CorrectPart) ? TargetName : CorrectPart;

        /// <summary>Gabungan part benar + jebakan untuk UI pemilihan part (urutan acak ditentukan UI).</summary>
        public List<string> BuildChoiceList()
        {
            var list = new List<string>();
            if (!string.IsNullOrEmpty(EffectiveCorrectPart)) list.Add(EffectiveCorrectPart);
            if (DecoyParts != null)
            {
                foreach (var d in DecoyParts)
                {
                    if (!string.IsNullOrEmpty(d) && !list.Contains(d)) list.Add(d);
                }
            }
            return list;
        }

        public static StepSpec Create(string stepId, TaskAction action, string targetName, string description = "")
        {
            return new StepSpec { StepId = stepId, Action = action, TargetName = targetName, Description = description ?? "" };
        }

        /// <summary>Bungkus langkah dengan daftar part jebakan (khusus langkah SelectPart).</summary>
        public static StepSpec WithDecoys(StepSpec step, params string[] decoys)
        {
            if (step == null) throw new System.ArgumentNullException(nameof(step));
            step.DecoyParts = new List<string>(decoys ?? System.Array.Empty<string>());
            return step;
        }
    }
}
