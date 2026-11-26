using System;
using System.Collections.Generic;
using System.Linq;

namespace BengkelAlatBerat.Tasks
{
    /// <summary>
    /// MESIN LANGKAH GENERIK (pure C# — tanpa dependensi engine/scene).
    ///
    /// Aturan main:
    /// - Langkah WAJIB dieksekusi berurutan sesuai data.
    /// - Aksi yang salah urutan -> DITOLAK dengan pesan edukatif yang mengarahkan
    ///   ke langkah yang benar (tidak pernah gagal permanen; state tidak rusak).
    /// - Aksi benar tapi objek salah -> ditolak dengan arahan ke target langkah aktif.
    /// - Langkah SelectPart: "nama" yang dikirim adalah part pilihan pemain;
    ///   konvensinya TargetName = part yang BENAR (decoy tinggal di DecoyParts).
    ///
    /// Kelas ini sadar dirinya jantung media ajar: semua pesan berbahasa Indonesia
    /// dan didesain mengajarkan, bukan menghukum.
    /// </summary>
    public sealed class TaskValidator
    {
        private readonly List<StepSpec> _steps;
        private readonly HashSet<string> _done;
        private readonly List<string> _log;

        public string TaskId { get; }
        public TaskState State { get; private set; }

        /// <summary>Index langkah aktif; -1 ketika task selesai.</summary>
        public int CurrentIndex { get; private set; }

        public int TotalSteps => _steps.Count;
        public int CompletedSteps => _done.Count;
        public bool IsFinished => State == TaskState.Completed;
        public bool IsAwaitingPartChoice => CurrentStep != null && CurrentStep.Action == TaskAction.SelectPart;

        public StepSpec CurrentStep => CurrentIndex >= 0 && CurrentIndex < _steps.Count ? _steps[CurrentIndex] : null;

        /// <summary>Riwayat langkah yang sudah lolos (untuk debug/UI).</summary>
        public IReadOnlyList<string> Log => _log;

        /// <summary>Dipanggil SETELAH setiap Submit, terima maupun tolak.</summary>
        public event Action<TaskValidationResult> StepValidated;

        public TaskValidator(string taskId, IEnumerable<StepSpec> steps)
        {
            TaskId = string.IsNullOrWhiteSpace(taskId) ? "(tanpa-nama)" : taskId.Trim();

            _steps = (steps ?? Enumerable.Empty<StepSpec>())
                .Where(s => s != null)
                .ToList();

            if (_steps.Count == 0)
                throw new ArgumentException($"[{TaskId}] Task tanpa langkah tidak valid.");

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < _steps.Count; i++)
            {
                var s = _steps[i];
                if (string.IsNullOrWhiteSpace(s.StepId))
                    throw new ArgumentException($"[{TaskId}] Langkah #{i} tidak punya StepId.");
                if (s.Action == TaskAction.None)
                    throw new ArgumentException($"[{TaskId}] Langkah '{s.StepId}' tidak punya Action.");
                if (string.IsNullOrWhiteSpace(s.TargetName))
                    throw new ArgumentException($"[{TaskId}] Langkah '{s.StepId}' tidak punya TargetName.");
                if (!seen.Add(s.StepId.Trim()))
                    throw new ArgumentException($"[{TaskId}] StepId duplikat: '{s.StepId}'.");

                // Normalisasi sekali di pintu masuk
                s.StepId = s.StepId.Trim();
                s.TargetName = s.TargetName.Trim();
            }

            _done = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            _log = new List<string>();
            Reset();
        }

        /// <summary>Pilihan part untuk langkah SelectPart aktif (benar + jebakan, tanpa penanda).</summary>
        public IReadOnlyList<string> CurrentChoices()
        {
            return IsAwaitingPartChoice
                ? CurrentStep.BuildChoiceList()
                : (IReadOnlyList<string>)Array.Empty<string>();
        }

        /// <summary>Apakah part ini jawaban benar untuk langkah SelectPart aktif?</summary>
        public bool IsCorrectChoice(string partName)
        {
            return IsAwaitingPartChoice &&
                   string.Equals(CurrentStep.EffectiveCorrectPart, (partName ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Titik masuk tunggal untuk seluruh aksi pemain. Tidak pernah melempar exception untuk misuse biasa.</summary>
        public TaskValidationResult Submit(TaskAction action, string targetOrChoiceName)
        {
            var result = Evaluate(action, targetOrChoiceName);
            StepValidated?.Invoke(result);
            return result;
        }

        private TaskValidationResult Evaluate(TaskAction action, string name)
        {
            var res = new TaskValidationResult
            {
                CompletedSteps = _done.Count,
                TotalSteps = _steps.Count,
            };

            if (IsFinished)
            {
                res.Message = $"Task '{TaskId}' memang sudah selesai.";
                return res;
            }
            if (action == TaskAction.None)
            {
                res.Message = "Aksi kosong tidak bisa diproses.";
                return res;
            }

            var cur = _steps[CurrentIndex];

            // 1) Salah jenis aksi -> arahkan kembali ke langkah aktif
            if (action != cur.Action)
            {
                res.Message = $"Langkah [{cur.StepId}] BELUM selesai — kerjakan: {TaskVocab.Verb(cur.Action)} di '{cur.TargetName}'. {cur.Description}".Trim();
                return res;
            }

            // 2) Jenis aksi benar, objek/pilihan salah
            bool targetOk = string.Equals(cur.TargetName, (name ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
            if (!targetOk)
            {
                res.Message = cur.Action == TaskAction.SelectPart
                    ? $"Part '{name}' TIDAK kompatibel dengan unit ini. Periksa label part — jangan asal bentuknya mirip!"
                    : $"'{name}' bukan sasaran langkah ini. Sasaran yang benar: '{cur.TargetName}'.";
                return res;
            }

            // 3) Diterima
            _done.Add(cur.StepId);
            _log.Add($"OK  [{cur.StepId}] {TaskVocab.Verb(cur.Action)} @ {cur.TargetName}");
            res.Accepted = true;
            res.CompletedSteps = _done.Count;

            if (CurrentIndex + 1 >= _steps.Count)
            {
                CurrentIndex = -1;
                State = TaskState.Completed;
                res.TaskCompleted = true;
                res.Message = $"Task '{TaskId}' SELESAI — semua {TotalSteps} langkah tuntas. Kerja bagus!";
                return res;
            }

            CurrentIndex++;
            State = TaskState.InProgress;
            var next = _steps[CurrentIndex];
            res.Message = $"[{cur.StepId}] selesai. Lanjut [{next.StepId}]: {TaskVocab.Verb(next.Action)} di '{next.TargetName}'.";
            return res;
        }

        /// <summary>Kembalikan ke kondisi awal (untuk replay/demo/test).</summary>
        public void Reset()
        {
            _done.Clear();
            _log.Clear();
            CurrentIndex = _steps.Count > 0 ? 0 : -1;
            State = _steps.Count > 0 ? TaskState.NotStarted : TaskState.Completed;
        }
    }
}
