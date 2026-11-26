using System;
using UnityEngine;

namespace BengkelAlatBerat.Interaction
{
    public enum PartCondition
    {
        Unknown = 0,
        NeedsReplacement, // merah
        Serviced,         // hijau
    }

    /// <summary>
    /// Dipasang di SEMUA objek yang bisa dilihat-interaksi: panel, hood, filter, valve, dipstick, dst.
    /// Tahu cara menyorotkan diri (highlight emissive) dan aksi apa yang diajaknya saat [E].
    /// </summary>
    public sealed class Interactable : MonoBehaviour
    {
        [Header("Label UI")]
        [SerializeField] private string displayName = "";
        [SerializeField, TextArea(1, 2)] private string hoverHint = "";

        [Header("Kondisi part (indikator merah/hijau saat dilihat)")]
        [SerializeField] private PartCondition condition = PartCondition.Unknown;

        [Header("Aksi yang dikirim saat pemain menekan [E]")]
        [SerializeField] private BengkelAlatBerat.Tasks.TaskAction boundAction = BengkelAlatBerat.Tasks.TaskAction.None;
        [SerializeField] private string boundTargetName = ""; // kosong = pakai nama gameObject

        [Header("Task tujuan (kosongkan jika objek non-task)")]
        [SerializeField] private BengkelAlatBerat.Tasks.TaskRuntimeBridge boundTask;

        public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
        public string HoverHint => hoverHint;
        public PartCondition Condition => condition;
        public BengkelAlatBerat.Tasks.TaskAction BoundAction => boundAction;
        public string BoundTargetName => string.IsNullOrEmpty(boundTargetName) ? name : boundTargetName;
        public BengkelAlatBerat.Tasks.TaskRuntimeBridge BoundTask => boundTask;

        /// <summary>Ditembakkan saat pemain menekan [E] sambil mengarahkan crosshair ke objek ini.</summary>
        public event Action<Interactable> Interacted;

        [Header("Highlight")]
        [SerializeField] private Color highlightColor = new Color(1f, 0.72f, 0.15f); // kuning safety
        [SerializeField, Range(0f, 3f)] private float highlightIntensity = 0.9f;

        private Renderer[] renderers;
        private MaterialPropertyBlock mpb;
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private bool highlighted;

        private void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>(true);
            mpb = new MaterialPropertyBlock();
        }

        public void Configure(
            string newDisplayName,
            PartCondition newCondition,
            BengkelAlatBerat.Tasks.TaskAction action,
            BengkelAlatBerat.Tasks.TaskRuntimeBridge task,
            string hint = "")
        {
            displayName = newDisplayName;
            condition = newCondition;
            boundAction = action;
            boundTask = task;
            if (!string.IsNullOrEmpty(hint)) hoverHint = hint;
        }

        public void SetCondition(PartCondition c) => condition = c;

        /// <summary>Ubah hint hover saat runtime (mis. status mesin HIDUP/MATI).</summary>
        public void SetHoverHint(string hint) => hoverHint = hint;

        public void EmitInteraction()
        {
            // Panel/hood berengsel ikut berayun saat [E]; cover lepas-pasang
            // (air cleaner ala OMM) ikut melepas via HookedCoverController.
            GetComponentInParent<SimpleHingedDoor>()?.Toggle();
            GetComponentInParent<HookedCoverController>()?.Toggle();

            var task = boundTask != null ? boundTask : ResolveBridge();
            if (task != null)
                task.Submit(boundAction, BoundTargetName);
            Interacted?.Invoke(this);
        }

        private BengkelAlatBerat.Tasks.TaskRuntimeBridge _resolvedBridge;

        private BengkelAlatBerat.Tasks.TaskRuntimeBridge ResolveBridge()
        {
            if (_resolvedBridge == null)
                _resolvedBridge = FindFirstObjectByType<BengkelAlatBerat.Tasks.TaskRuntimeBridge>();
            return _resolvedBridge;
        }

        public void SetHighlighted(bool on)
        {
            if (highlighted == on) return;
            highlighted = on;
            if (renderers == null) return;

            foreach (var r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(mpb);
                if (on)
                {
                    mpb.SetColor(EmissionColorId, highlightColor * highlightIntensity);
                }
                else
                {
                    mpb.SetColor(EmissionColorId, Color.black);
                }
                r.SetPropertyBlock(mpb);
            }
        }

        private void OnDisable() => SetHighlighted(false);
    }
}
