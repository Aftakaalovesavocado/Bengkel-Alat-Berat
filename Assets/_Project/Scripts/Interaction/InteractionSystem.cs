using UnityEngine;

namespace BengkelAlatBerat.Interaction
{
    /// <summary>
    /// Crosshair-raycast interaction (D5): satu garis dari tengah kamera,
    /// deteksi Interactable dalam jangkauan, kelola highlight & prompt.
    /// Sengaja TIDAK tahu soal UI konkret — UI nyambung lewat event.
    /// </summary>
    public sealed class InteractionSystem : MonoBehaviour
    {
        [SerializeField] private Camera sourceCamera;
        [SerializeField] private float range = 2.8f;
        [SerializeField] private LayerMask mask = ~0;

        /// <summary>Akses untuk scene bootstrap/editor tooling.</summary>
        public Camera SourceCamera { get => sourceCamera; set => sourceCamera = value; }

        /// <summary>Jangkauan raycast interaksi (dapat diatur bootstrap; unit 1.3x butuh lebih jauh).</summary>
        public float Range { get => range; set => range = value; }

        public Interactable CurrentTarget { get; private set; }

        /// <summary>Target berubah (termasuk jadi null saat keluar jangkauan).</summary>
        public event System.Action<Interactable> TargetChanged;

        /// <summary>Pemain menekan [E]; true kalau ada target dan interaksi terkirim.</summary>
        public event System.Action<Interactable> Interacted;

        private void Awake()
        {
            if (sourceCamera == null && Camera.main != null) sourceCamera = Camera.main;
        }

        private void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (kb == null || mouse == null || sourceCamera == null) return;

            UpdateRaycast();

            if (kb.eKey.wasPressedThisFrame && CurrentTarget != null)
            {
                CurrentTarget.EmitInteraction();
                Interacted?.Invoke(CurrentTarget);
            }
        }

        private void UpdateRaycast()
        {
            var ray = new Ray(sourceCamera.transform.position, sourceCamera.transform.forward);
            Interactable hit = null;

            if (Physics.Raycast(ray, out var info, range, mask, QueryTriggerInteraction.Ignore))
            {
                hit = info.collider.GetComponentInParent<Interactable>();
            }

            if (hit == CurrentTarget) return;

            if (CurrentTarget != null) CurrentTarget.SetHighlighted(false);
            CurrentTarget = hit;
            if (CurrentTarget != null) CurrentTarget.SetHighlighted(true);
            TargetChanged?.Invoke(CurrentTarget);
        }
    }
}
