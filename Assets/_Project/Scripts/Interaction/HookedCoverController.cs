using UnityEngine;

namespace BengkelAlatBerat.Interaction
{
    /// <summary>
    /// Cover lepas-pasang ala OMM (mis. cover air cleaner "remove the hooks
    /// (4 places), and remove the cover"): [E] menggeser cover KELUAR dari
    /// bay + sedikit tilt — bukan pintu berengsel. Interactable otomatis
    /// memanggil Toggle() via GetComponentInParent (pola sama SimpleHingedDoor).
    /// </summary>
    public sealed class HookedCoverController : MonoBehaviour
    {
        [Header("Offset & rotasi saat cover LEPAS (lokal)")]
        [SerializeField] private Vector3 openOffset = new(0.16f, 0.08f, 0f);
        [SerializeField] private Vector3 openEuler = new(0f, 0f, 14f);
        [SerializeField] private float speedDegPerSec = 120f;

        public bool IsOpen { get; private set; }

        private Vector3 closedPos;
        private Quaternion closedRot;
        private float t; // 0 = terpasang, 1 = lepas

        private void Awake()
        {
            closedPos = transform.localPosition;
            closedRot = transform.localRotation;
        }

        public void Toggle() => IsOpen = !IsOpen;

        private void Update()
        {
            float target = IsOpen ? 1f : 0f;
            if (Mathf.Approximately(t, target)) return;
            t = Mathf.MoveTowards(t, target, speedDegPerSec * 0.01f * Time.deltaTime);
            transform.localPosition = closedPos + openOffset * t;
            transform.localRotation = Quaternion.Euler(openEuler * t) * closedRot;
        }
    }
}
