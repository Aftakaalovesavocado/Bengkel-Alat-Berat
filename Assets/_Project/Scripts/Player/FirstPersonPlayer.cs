using UnityEngine;
using UnityInput = UnityEngine.InputSystem;

namespace BengkelAlatBerat.Player
{
    /// <summary>
    /// FP controller standar bengkel: WASD + mouse look, gravitasi, collision solid.
    /// Input System baru (D6). Tanpa lompat — mekanik naik tangga lewat Step Offset.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonPlayer : MonoBehaviour
    {
        [Header("Gerak")]
        [SerializeField] private float walkSpeed = 3.2f;
        [SerializeField] private float sprintMultiplier = 1.6f;

        [Header("Kamera")]
        [SerializeField] private Transform cameraHolder;
        [SerializeField] private float lookSensitivity = 0.12f; // derajat per pixel mouse delta
        [SerializeField] private float pitchLimit = 85f;

        [Header("Fisika")]
        [SerializeField] private float gravity = -18f;
        [SerializeField] private float stepOffset = 0.55f; // anak tangga standar ~0.25-0.35 m

        private CharacterController cc;
        private float pitch;
        private float verticalVelocity;
        private bool cursorLocked;

        public Vector2 LookDelta { get; private set; }
        public Vector2 MoveInput { get; private set; }
        public bool SprintHeld { get; private set; }

        /// <summary>Akses untuk scene bootstrap/editor tooling.</summary>
        public Transform CameraHolder { get => cameraHolder; set => cameraHolder = value; }

        private void Awake()
        {
            cc = GetComponent<CharacterController>();
            cc.stepOffset = stepOffset;
            if (cameraHolder == null && Camera.main != null) cameraHolder = Camera.main.transform;
        }

        private void OnEnable()
        {
            LockCursor(true);
        }

        private void OnDisable()
        {
            LockCursor(false);
        }

        private void Update()
        {
            var kb = UnityInput.Keyboard.current;
            var mouse = UnityInput.Mouse.current;
            if (kb == null || mouse == null) return;

            // Escape untuk buka kursor (mis. mau keluar game / debug)
            if (kb.escapeKey.wasPressedThisFrame) LockCursor(false);
            if (mouse.leftButton.wasPressedThisFrame && !cursorLocked) LockCursor(true);

            ReadLook(mouse);
            ReadMove(kb);
            ApplyGravity();
        }

        private void ReadLook(UnityInput.Mouse mouse)
        {
            if (!cursorLocked)
            {
                LookDelta = Vector2.zero;
                return;
            }
            var d = mouse.delta.ReadValue() * lookSensitivity;
            LookDelta = d;

            // Yaw di badan
            transform.Rotate(0f, d.x, 0f);

            // Pitch di holder kamera, di-clamp biar nggak neck-snap
            pitch = Mathf.Clamp(pitch - d.y, -pitchLimit, pitchLimit);
            if (cameraHolder != null)
                cameraHolder.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void ReadMove(UnityInput.Keyboard kb)
        {
            float x = 0f, z = 0f;
            if (kb.wKey.isPressed) z += 1f;
            if (kb.sKey.isPressed) z -= 1f;
            if (kb.dKey.isPressed) x += 1f;
            if (kb.aKey.isPressed) x -= 1f;
            SprintHeld = kb.leftShiftKey.isPressed;

            MoveInput = new Vector2(x, z);
            var dir = (transform.right * x + transform.forward * z);
            if (dir.sqrMagnitude > 1f) dir.Normalize();

            float speed = walkSpeed * (SprintHeld ? sprintMultiplier : 1f);
            var velocity = dir * speed + Vector3.up * verticalVelocity;
            cc.Move(velocity * Time.deltaTime);
        }

        private void ApplyGravity()
        {
            if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;
        }

        private void LockCursor(bool locked)
        {
            cursorLocked = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
