using UnityEngine;

namespace BengkelAlatBerat.UI
{
    /// <summary>Crosshair statis tengah layar — muncul hanya saat kursor terkunci.</summary>
    public sealed class CrosshairUI : MonoBehaviour
    {
        [SerializeField] private RectTransform root;
        [SerializeField] private CanvasGroup group;

        private void Awake()
        {
            if (group == null) group = GetComponent<CanvasGroup>();
            if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        }

        private void Update()
        {
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            if (group != null) group.alpha = Mathf.MoveTowards(group.alpha, locked ? 1f : 0f, Time.deltaTime * 6f);
        }
    }
}
