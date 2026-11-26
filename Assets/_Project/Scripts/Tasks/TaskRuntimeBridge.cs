using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BengkelAlatBerat.Tasks
{
    /// <summary>
    /// JEMBATAN antara step engine (pure) dan scene Unity.
    /// Satu bridge = satu task aktif. Menerima Submit dari Interactable,
    /// meneruskan ke TaskValidator, menyiarkan hasil untuk checklist UI & feedback.
    ///
    /// Ditaruh di satu GameObject "GameSystems" oleh scene bootstrap / generator.
    /// </summary>
    public sealed class TaskRuntimeBridge : MonoBehaviour
    {
        [Header("Definisi prosedur yang tersedia (asset ScriptableObject)")]
        [SerializeField] private List<TaskDefinition> availableTasks = new List<TaskDefinition>();

        [Header("Mode")]
        [Tooltip("false = quest DIPENDING (mode bebas aset, v7). Task hanya mulai via StartTask().")]
        [SerializeField] private bool autoStartFirstTask = false;

        private TaskValidator validator;
        private TaskDefinition activeDef;

        public TaskValidator Validator => validator;
        public TaskDefinition ActiveDefinition => activeDef;
        public bool HasActiveTask => validator != null && !validator.IsFinished;
        public event Action<TaskValidationResult> ResultReceived;
        public event Action<TaskValidator> TaskStarted;
        public event Action<string> TaskCompletedMessage;

        public IReadOnlyList<TaskDefinition> AvailableTasks => availableTasks;

        private void Awake()
        {
            // v7: quest DIPENDING — task tidak auto-start kecuali diminta eksplisit.
            if (autoStartFirstTask) EnsureActiveTask();
        }

        private void OnEnable()
        {
            // Jaring pengaman HANYA saat auto-start diminta; mode pending tidak
            // boleh memulai task di belakang punggung pemain.
            if (autoStartFirstTask && !HasActiveTask) EnsureActiveTask();
        }

        /// <summary>Pastikan ada task aktif (dipakai auto-start & test).</summary>
        private void EnsureActiveTask()
        {
            PreloadAvailableTasks();
            if (availableTasks.Count > 0)
            {
                Debug.Log($"[Bridge] Auto-start '{availableTasks[0].name}' ({availableTasks.Count} task dimuat).");
                StartTask(availableTasks[0]);
            }
            else
            {
                Debug.LogError("[Bridge] TIDAK ADA task definition sama sekali — SOP tidak bisa jalan.");
            }
        }

        /// <summary>Isi daftar task dari asset bila masih kosong — TANPA memulai apa pun.</summary>
        private void PreloadAvailableTasks()
        {
            if (availableTasks.Count > 0) return;
            availableTasks = Resources.FindObjectsOfTypeAll<TaskDefinition>()
                .Where(d => d != null && !string.IsNullOrEmpty(AssetDatabaseAssetPath(d)))
                .OrderBy(d => d.name).ToList();
#if UNITY_EDITOR
            if (availableTasks.Count == 0)
                availableTasks = UnityEditor.AssetDatabase.FindAssets("t:" + nameof(TaskDefinition))
                    .Select(g => UnityEditor.AssetDatabase.LoadAssetAtPath<TaskDefinition>(UnityEditor.AssetDatabase.GUIDToAssetPath(g)))
                    .Where(d => d != null).ToList();
#endif
        }

        private static string AssetDatabaseAssetPath(TaskDefinition d) => d.name; // non-kosong = asset valid di build/player

        public void StartTask(TaskDefinition def)
        {
            if (def == null || def.Steps == null || def.Steps.Count == 0)
            {
                Debug.LogWarning($"[Bridge] Task '{def?.name}' kosong/tidak valid.");
                return;
            }

            activeDef = def;
            validator = new TaskValidator(def.TaskId, def.Steps);
            validator.StepValidated += r => ResultReceived?.Invoke(r);
            TaskStarted?.Invoke(validator);
        }

        public void RestartActive()
        {
            if (activeDef != null) StartTask(activeDef);
        }

        public void StartNextAvailable()
        {
            int idx = availableTasks.IndexOf(activeDef);
            var next = availableTasks.Count > idx + 1 ? availableTasks[idx + 1] : null;
            if (next != null) StartTask(next);
            else TaskCompletedMessage?.Invoke("Semua task sudah dikerjakan.");
        }

        /// <summary>
        /// Dipanggil Interactable saat pemain menekan [E].
        /// Jika action == None (mode dinamis), aksi diambil dari langkah aktif —
        /// objek fisik tidak perlu tahu aksi apa yang sedang diminta SOP;
        /// salah objek tetap ditolak oleh validator.
        /// </summary>
        public void Submit(Tasks.TaskAction action, string targetName)
        {
            if (validator == null) return;
            var resolved = action == Tasks.TaskAction.None && !validator.IsFinished && validator.CurrentStep != null
                ? validator.CurrentStep.Action
                : action;
            validator.Submit(resolved, targetName);
        }
    }
}
