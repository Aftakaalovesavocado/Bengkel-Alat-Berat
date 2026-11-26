using UnityEngine;

namespace BengkelAlatBerat.Interaction
{
    /// <summary>
    /// Animasi buka/tutup super sederhana untuk hood & access panel blockout (transform saja, tanpa rigging).
    /// Pivot object harus sudah diposisikan di garis engselnya oleh generator.
    /// </summary>
    public sealed class SimpleHingedDoor : MonoBehaviour
    {
        [SerializeField] public float openAngle = 70f;
        [SerializeField] private float speedDegPerSec = 160f;
        [SerializeField] private Axis rotateAxis = Axis.X;

        /// <summary>Sumbu engsel (disetel generator/editor).</summary>
        public Axis HingeAxis { get => rotateAxis; set => rotateAxis = value; }

        public enum Axis { X, Y, Z }

        private bool isOpen;
        private float current;
        private Vector3 initialLocalEuler;

        private void Awake()
        {
            current = 0f;
            initialLocalEuler = transform.localEulerAngles;
        }

        public void Toggle()
        {
            isOpen = !isOpen;
        }

        private void Update()
        {
            float target = isOpen ? openAngle : 0f;
            if (Mathf.Approximately(current, target)) return;
            current = Mathf.MoveTowards(current, target, speedDegPerSec * Time.deltaTime);
            var e = initialLocalEuler;
            switch (rotateAxis)
            {
                case Axis.X: e.x = initialLocalEuler.x + current; break;
                case Axis.Y: e.y = initialLocalEuler.y + current; break;
                case Axis.Z: e.z = initialLocalEuler.z + current; break;
            }
            transform.localEulerAngles = e;
        }
    }
}
