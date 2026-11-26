using BengkelAlatBerat.Tasks;
using UnityEngine;

namespace BengkelAlatBerat.Interaction
{
    /// <summary>
    /// Otak saklar mesin: [E] pada EngineSwitch mengubah kondisi unit HIDUP/MATI
    /// secara fisik (lampu status + knob geser + hint dinamis). Saat langkah SOP
    /// terkait mesin sedang aktif, arah saklar mengikuti MAKSUD langkah supaya
    /// idempoten (tidak tiba-tiba menyalakan unit saat langkahnya "matikan mesin"):
    /// - EngineOff    -> pastikan MATI
    /// - WaitCooldown -> pastikan MATI (pendinginan)
    /// - RunEngineCheck -> nyalakan (uji jalan)
    /// - selain itu   -> toggle bebas (free play)
    /// Validator tetap yang memutuskan langkah valid atau tidak.
    /// </summary>
    public sealed class EngineSwitchController : MonoBehaviour
    {
        [Header("Wiring (diisi generator)")]
        [SerializeField] private GameObject knob;          // knob yang bergeser
        [SerializeField] private Renderer lamp;            // lampu status: merah = HIDUP
        [SerializeField] private Interactable switchInteractable;
        [SerializeField] private float knobRunY = 0.09f;   // posisi lokal knob saat HIDUP
        [SerializeField] private float knobOffY = -0.09f;  // posisi lokal knob saat MATI

        /// <summary>Kondisi mesin unit saat ini.</summary>
        public bool IsRunning { get; private set; } = true;

        private MaterialPropertyBlock mpb;
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly Color LampOn = new Color(0.85f, 0.12f, 0.10f);
        private static readonly Color LampOff = new Color(0.10f, 0.10f, 0.11f);

        private void Awake()
        {
            mpb = new MaterialPropertyBlock();
            if (switchInteractable == null) switchInteractable = GetComponent<Interactable>();
            ApplyVisual();
        }

        private void OnEnable()
        {
            if (switchInteractable != null) switchInteractable.Interacted += HandleInteracted;
        }

        private void OnDisable()
        {
            if (switchInteractable != null) switchInteractable.Interacted -= HandleInteracted;
        }

        /// <summary>Ubah kondisi mesin (dipanggil internal & test).</summary>
        public void SetRunning(bool running)
        {
            if (IsRunning == running) return;
            IsRunning = running;
            ApplyVisual();
        }

        private void HandleInteracted(Interactable _)
        {
            var step = ResolveCurrentStep();

            if (step != null && step.Action == TaskAction.EngineOff)
                SetRunning(false);
            else if (step != null && step.Action == TaskAction.RunEngineCheck)
                SetRunning(true);
            else if (step != null && step.Action == TaskAction.WaitCooldown)
                SetRunning(false);
            else
                SetRunning(!IsRunning);

            if (switchInteractable != null)
            {
                switchInteractable.SetHoverHint(IsRunning
                    ? "Unit HIDUP. Tekan [E] untuk MEMATIKAN mesin."
                    : "Unit MATI. Tekan [E] untuk MENYALAKAN mesin.");
            }
        }

        private static StepSpec ResolveCurrentStep()
        {
            var bridge = FindFirstObjectByType<TaskRuntimeBridge>();
            var v = bridge != null ? bridge.Validator : null;
            return v != null && !v.IsFinished ? v.CurrentStep : null;
        }

        private void ApplyVisual()
        {
            if (knob != null)
            {
                var p = knob.transform.localPosition;
                p.y = IsRunning ? knobRunY : knobOffY;
                knob.transform.localPosition = p;
            }

            if (lamp != null)
            {
                lamp.GetPropertyBlock(mpb);
                var c = IsRunning ? LampOn : LampOff;
                if (lamp.sharedMaterial != null && lamp.sharedMaterial.HasProperty(BaseColorId))
                    mpb.SetColor(BaseColorId, c);
                mpb.SetColor(EmissionId, IsRunning ? c * 0.85f : Color.black);
                lamp.SetPropertyBlock(mpb);
            }
        }
    }
}
