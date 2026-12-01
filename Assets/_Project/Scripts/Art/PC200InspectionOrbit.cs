using UnityEngine;
using UnityEngine.InputSystem;

namespace BengkelAlatBerat.Art
{
    /// <summary>Art inspection only: moves the camera and poses display doors, never the machine or a service task.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class PC200InspectionOrbit : MonoBehaviour
    {
        public enum View { Whole, LeftSide, RearQuarter, RightFuelPump, LeftRearRadiator, LeftFrontAir }

        [System.Serializable]
        struct DoorPose
        {
            [SerializeField] Transform hinge;
            [SerializeField] Quaternion closedLocal;

            public DoorPose(Transform closedHinge)
            {
                hinge = closedHinge;
                closedLocal = hinge.localRotation;
            }

            public void Apply(float degrees, Vector3 unitUp)
            {
                if (!hinge) return;
                // FBX parent axes need not be level. Rotate about the unit's up, not the hinge's local Y.
                hinge.localRotation = degrees == 0f ? closedLocal :
                    Quaternion.AngleAxis(degrees, hinge.parent.InverseTransformDirection(unitUp)) * closedLocal;
            }
        }

        [SerializeField] Transform target;
        [SerializeField] Vector3 focusLocal = new Vector3(0, 1.4f, -1.92f);
        [SerializeField] View selectedView;
        [SerializeField, HideInInspector] DoorPose rightDoor, radiatorDoor, airDoor;

        Camera view;
        Vector3 centerLocal;
        Vector2 pan;
        float yaw, pitch, zoom, lastAspect;
        bool showGuide = true;
        bool IsBay => selectedView == View.RightFuelPump || selectedView == View.LeftRearRadiator || selectedView == View.LeftFrontAir;

        // Bind once, on the closed specimen. Awake must reuse the serialized rest poses, not sample the open scene.
        public void SetTarget(Transform value)
        {
            if (target == value) return;
            PoseDoors(View.Whole);
            target = value;
            rightDoor = radiatorDoor = airDoor = default;
            if (!target) return;
            foreach (var t in target.GetComponentsInChildren<Transform>(true))
            {
                switch (t.name)
                {
                    case "RightServiceDoor": rightDoor = new DoorPose(t); break;
                    case "RadiatorDoor": radiatorDoor = new DoorPose(t); break;
                    case "LeftAirDoor": airDoor = new DoorPose(t); break;
                }
            }
        }

        void Awake() => SelectView(selectedView);
        public void ResetView() => SelectView(View.Whole);

        public void SelectView(View next)
        {
            selectedView = next;
            pan = Vector2.zero;
            centerLocal = focusLocal;
            yaw = 119f; pitch = 19f; zoom = 3.55f;
            switch (next)
            {
                case View.LeftSide: yaw = 90f; pitch = 2f; break;
                case View.RearQuarter: yaw = -48f; break;
                case View.RightFuelPump: SetBayFrame(-90f, new Vector3(-1.08f, 1.70f, 1.71f)); break;
                case View.LeftRearRadiator: SetBayFrame(90f, new Vector3(1.04f, 1.70f, 1.71f)); break;
                case View.LeftFrontAir: SetBayFrame(90f, new Vector3(1.04f, 1.70f, .99f)); break;
            }
            PoseDoors(next);
            Apply();
        }

        void SetBayFrame(float sideYaw, Vector3 center)
        {
            yaw = sideYaw; pitch = 0f; zoom = .49f;
            centerLocal = center;
        }

        void PoseDoors(View next)
        {
            if (!target) return;
            Vector3 up = target.up;
            rightDoor.Apply(next == View.RightFuelPump ? 110f : 0f, up);
            radiatorDoor.Apply(next == View.LeftRearRadiator ? -105f : 0f, up);
            airDoor.Apply(next == View.LeftFrontAir ? -100f : 0f, up);
        }

        public void Orbit(Vector2 delta)
        {
            yaw += delta.x * .22f;
            pitch = Mathf.Clamp(pitch - delta.y * .22f, IsBay ? 0f : 1.5f, 84f);
            Apply();
        }

        public void Zoom(float ticks)
        {
            zoom = Mathf.Clamp(zoom * Mathf.Exp(-.16f * ticks), IsBay ? .16f : .42f, 7.5f);
            Apply();
        }

        void Update()
        {
            if (!target) return;
            var k = Keyboard.current;
            if (k != null)
            {
                if (k.fKey.wasPressedThisFrame || k.digit1Key.wasPressedThisFrame || k.numpad1Key.wasPressedThisFrame) ResetView();
                else if (k.digit2Key.wasPressedThisFrame || k.numpad2Key.wasPressedThisFrame) SelectView(View.LeftSide);
                else if (k.digit3Key.wasPressedThisFrame || k.numpad3Key.wasPressedThisFrame) SelectView(View.RearQuarter);
                else if (k.digit4Key.wasPressedThisFrame || k.numpad4Key.wasPressedThisFrame) SelectView(View.RightFuelPump);
                else if (k.digit5Key.wasPressedThisFrame || k.numpad5Key.wasPressedThisFrame) SelectView(View.LeftRearRadiator);
                else if (k.digit6Key.wasPressedThisFrame || k.numpad6Key.wasPressedThisFrame) SelectView(View.LeftFrontAir);
                if (k.hKey.wasPressedThisFrame) showGuide = !showGuide;
            }
            if (!Mathf.Approximately(lastAspect, Aspect())) FitWidth();
            var mouse = Mouse.current;
            if (mouse == null) return;
            var delta = mouse.delta.ReadValue();
            if (mouse.leftButton.isPressed) Orbit(delta);
            if (mouse.rightButton.isPressed)
            {
                pan -= delta * (2f * (IsBay ? view.orthographicSize : zoom) / Mathf.Max(1, view.pixelHeight));
                pan = Vector2.ClampMagnitude(pan, 4.7f);
                Apply();
            }
            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > .01f) Zoom(Mathf.Clamp(scroll, -1f, 1f));
        }

        void Apply()
        {
            // The generator also applies a static photo outside Play, before Awake.
            if (!view) view = GetComponent<Camera>();
            if (!target) return;
            float y = yaw * Mathf.Deg2Rad, p = pitch * Mathf.Deg2Rad;
            var direction = new Vector3(Mathf.Sin(y) * Mathf.Cos(p), Mathf.Sin(p), Mathf.Cos(y) * Mathf.Cos(p));
            if (IsBay) direction = target.TransformDirection(direction);
            var rotation = Quaternion.LookRotation(-direction, IsBay ? target.up : Vector3.up);
            var center = target.TransformPoint(centerLocal) + rotation * new Vector3(pan.x, pan.y, 0);
            transform.SetPositionAndRotation(center + direction * 17f, rotation);
            view.orthographic = true;
            FitWidth();
        }

        float Aspect()
        {
            float aspect = view.aspect;
            return aspect > 0f && !float.IsInfinity(aspect) ? aspect : 1.58f;
        }

        void FitWidth()
        {
            lastAspect = Aspect();
            // Preserve the opening and its jambs on portrait views; keep the original transport framing intact.
            float minimumAspect = IsBay ? 1.12f : 1.58f;
            view.orthographicSize = zoom * Mathf.Max(1f, minimumAspect / Mathf.Max(.15f, lastAspect));
        }

        static readonly GUIContent FullGuide = new GUIContent("1/F Unit    2 Sisi    3 Serong    |    4 Kanan: filter/pompa    5 Kiri belakang: radiator    6 Kiri depan: filter udara    |    H Sembunyikan");
        static readonly GUIContent ShortGuide = new GUIContent("1/F Unit    4 Filter/pompa    5 Radiator    6 Udara    |    H");

        void OnGUI()
        {
            if (!Application.isPlaying || !target || !showGuide || Screen.height < 220) return;
            var style = GUI.skin.box;
            var guide = FullGuide;
            var size = style.CalcSize(guide);
            if (size.x > Screen.width - 12) { guide = ShortGuide; size = style.CalcSize(guide); }
            if (size.x <= Screen.width - 12)
                GUI.Box(new Rect(6, Screen.height - size.y - 6, size.x, size.y), guide, style);
        }
    }
}
