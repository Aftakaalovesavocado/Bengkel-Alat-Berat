using UnityEngine;
using UnityEngine.UI;
using BengkelAlatBerat.Interaction;
using BengkelAlatBerat.Tasks;

namespace BengkelAlatBerat.UI
{
    /// <summary>
    /// Prompt kontekstual dekat crosshair + panel checklist langkah aktif + toast feedback.
    /// Seluruh teks Bahasa Indonesia, disusun dari data task (bukan hardcode).
    /// Pakai uGUI legacy Text agar scene hasil generator tidak butuh TMP Essentials.
    /// </summary>
    public sealed class HudController : MonoBehaviour
    {
        [Header("Wiring")]
        [SerializeField] private InteractionSystem interaction;
        [SerializeField] private TaskRuntimeBridge bridge;

        [Header("Prompt")]
        [SerializeField] private GameObject promptRoot;
        [SerializeField] private Text promptText;

        [Header("Checklist")]
        [SerializeField] private GameObject checklistRoot;
        [SerializeField] private Text taskTitleText;
        [SerializeField] private Text currentStepText;
        [SerializeField] private Text progressText;

        [Header("Feedback toast")]
        [SerializeField] private GameObject toastRoot;
        [SerializeField] private Text toastText;
        [SerializeField] private float toastSeconds = 2.8f;

        private float toastTimer;

        private void OnEnable()
        {
            if (interaction != null) interaction.TargetChanged += OnTargetChanged;
            if (bridge != null)
            {
                bridge.ResultReceived += OnResult;
                bridge.TaskStarted += OnTaskStarted;
            }
        }

        private void OnDisable()
        {
            if (interaction != null) interaction.TargetChanged -= OnTargetChanged;
            if (bridge != null)
            {
                bridge.ResultReceived -= OnResult;
                bridge.TaskStarted -= OnTaskStarted;
            }
        }

        private void Start()
        {
            RefreshChecklist();
        }

        private void Update()
        {
            if (toastTimer > 0f)
            {
                toastTimer -= Time.deltaTime;
                if (toastTimer <= 0f && toastRoot != null) toastRoot.SetActive(false);
            }
        }

        private void OnTargetChanged(Interactable target)
        {
            if (promptRoot == null || promptText == null) return;

            if (target == null)
            {
                promptRoot.SetActive(false);
                return;
            }

            promptRoot.SetActive(true);

            string cond = "";
            if (target.Condition == PartCondition.NeedsReplacement) cond = "  |  <color=#FF5544>PERLU DIGANTI</color>";
            else if (target.Condition == PartCondition.Serviced) cond = "  |  <color=#44DD66>BARU</color>";

            string hint = string.IsNullOrEmpty(target.HoverHint) ? "" : $"\n<size=16>{target.HoverHint}</size>";
            promptText.text = $"[E] {target.DisplayName}{cond}{hint}";
        }

        private void OnTaskStarted(TaskValidator validator)
        {
            RefreshChecklist();
        }

        private void OnResult(TaskValidationResult result)
        {
            ShowToast(result.Accepted
                ? $"<color=#7DFF9E>{result.Message}</color>"
                : $"<color=#FFC46B>{result.Message}</color>");
            RefreshChecklist();
        }

        private void RefreshChecklist()
        {
            var v = bridge != null ? bridge.Validator : null;
            if (checklistRoot == null) return;

            // Quest dipending (v7): tanpa task aktif, panel checklist disembunyikan
            // supaya mode bebas aset bersih dari UI quest.
            if (v == null)
            {
                checklistRoot.SetActive(false);
                return;
            }
            checklistRoot.SetActive(true);

            if (taskTitleText != null)
                taskTitleText.text = bridge.ActiveDefinition != null && !string.IsNullOrEmpty(bridge.ActiveDefinition.Title)
                    ? bridge.ActiveDefinition.Title
                    : v.TaskId;

            if (progressText != null)
                progressText.text = v.IsFinished
                    ? $"SELESAI {v.CompletedSteps}/{v.TotalSteps}"
                    : $"{v.CompletedSteps}/{v.TotalSteps}";

            if (currentStepText != null)
            {
                currentStepText.text = v.IsFinished
                    ? "Semua langkah tuntas. Kerja bagus, mekanik!"
                    : TaskVocab.Instruction(v.CurrentStep);
            }
        }

        private void ShowToast(string message)
        {
            if (toastRoot == null || toastText == null) return;
            toastRoot.SetActive(true);
            toastText.text = message;
            toastTimer = toastSeconds;
        }
    }
}
