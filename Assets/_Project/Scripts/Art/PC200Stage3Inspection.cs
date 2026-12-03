using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BengkelAlatBerat.Art
{
    /// <summary>Orthographic service photographs of the separate Tahap 3 art specimen, not a workshop task.</summary>
    [DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    public sealed class PC200Stage3Inspection : MonoBehaviour
    {
        public enum View { Top, Drains, Fuel, Breathers, Whole }

        [Serializable] sealed class Stations
        {
            public Transform swing, bank, cap, engineDrain, swingDrain, cover, fuel, lever, yellow, silver;
            public Transform engineStem, swingStem;
            public Vector3 capClosed;
            public Quaternion coverClosed, leverRest, engineStemRest, swingStemRest;

            public Stations(Transform root)
            {
                var upper = Descendant(root, "UpperStructure");
                swing = Require(upper, "S3_TopService/S3_01_SwingMachinery");
                bank = Require(upper, "S3_TopService/S3_02_ControlValve");
                cap = Descendant(swing, "S3_SwingFillerCap");
                if (Descendant(swing, "S3_SwingFillerNeck").IsChildOf(cap))
                    throw new InvalidOperationException("The fixed filler neck must not be a child of its cap");
                capClosed = cap.localPosition;
                engineDrain = Require(upper, "S3_UnderEngine/S3_EngineOilDrain");
                swingDrain = Require(upper, "S3_UnderEngine/S3_SwingOilDrain");
                engineStem = Require(engineDrain, "S3_EngineOilStem");
                swingStem = Require(swingDrain, "S3_SwingOilStem");
                engineStemRest = engineStem.localRotation;
                swingStemRest = swingStem.localRotation;
                cover = Require(upper, "S3_UnderEngine/S3_DrainAccessCover");
                coverClosed = cover.localRotation;
                fuel = Require(upper, "S3_FuelShutoff");
                lever = Descendant(fuel, "S3_FuelLever");
                leverRest = lever.localRotation;
                yellow = Require(upper, "S3_HydraulicTankTop/S3_BreatherYellow");
                silver = Require(upper, "S3_HydraulicTankTop/S3_BreatherSilver");
            }
        }

        [SerializeField, HideInInspector] Transform target;
        [SerializeField, HideInInspector] Stations stations;
        Camera lens;
        float halfHeight, lastAspect;
        bool contextActive;
        bool showGuide = true;
        bool engineTurned, swingTurned;
        public View CurrentView { get; private set; }
        public Transform Target => target;
        public bool CapRemoved => CurrentView == View.Top && contextActive;
        public bool CoverOpen => CurrentView == View.Drains && contextActive;

        public void SetTarget(Transform closedSpecimen)
        {
            if (!closedSpecimen) throw new ArgumentNullException(nameof(closedSpecimen));
            if (target != closedSpecimen)
            {
                var next = new Stations(closedSpecimen); // Bind only the authored, closed model.
                if (target) RestoreClosed();
                stations = next;
            }
            target = closedSpecimen;
            SelectView(View.Top);
        }

        static Transform Descendant(Transform parent, string name)
        {
            var matches = Array.FindAll(parent.GetComponentsInChildren<Transform>(true), t => t.name == name);
            if (matches.Length != 1) throw new InvalidOperationException($"Tahap 3: expected one {name} below {parent.name}, found {matches.Length}");
            return matches[0];
        }

        static Transform Require(Transform parent, string path)
        {
            var t = parent.Find(path);
            if (!t) throw new InvalidOperationException($"Tahap 3: missing {parent.name}/{path}");
            return t;
        }

        void Awake() { if (target) SelectView(View.Top); }

        static Vector3 Mid(Transform a, Transform b) => (a.position + b.position) * .5f;

        public void SelectView(View next)
        {
            if (!target) return;
            RestoreClosed();
            CurrentView = next;
            switch (next)
            {
                case View.Top: Photograph(Mid(stations.swing, stations.bank), new Vector3(-.12f, 1, .19f), Vector3.back, .90f, .53f); break;
                case View.Drains: Photograph(Mid(stations.engineDrain, stations.swingDrain), new Vector3(0, -1, .045f), Vector3.back, .56f, .38f); break;
                case View.Fuel: Photograph(Mid(stations.fuel, stations.lever), new Vector3(-1, .012f, .045f), Vector3.up, .54f, .21f); break;
                case View.Breathers: Photograph(Mid(stations.yellow, stations.silver), new Vector3(-.32f, 1, .36f), Vector3.back, .74f, .25f); break;
                case View.Whole: Photograph(target.TransformPoint(new Vector3(0, 1.40f, -1.92f)), new Vector3(.80f, .38f, -.62f), Vector3.up, 13f, 3.55f); break;
                default: throw new ArgumentOutOfRangeException(nameof(next));
            }
        }

        void RestoreClosed()
        {
            stations.cap.localPosition = stations.capClosed;
            stations.cover.localRotation = stations.coverClosed;
            stations.lever.localRotation = stations.leverRest;
            stations.engineStem.localRotation = stations.engineStemRest;
            stations.swingStem.localRotation = stations.swingStemRest;
            engineTurned = swingTurned = false;
            contextActive = false;
        }

        /// <summary>Pose only the station's movable part. Never alter the framing, fixed assembly or task state.</summary>
        public void ToggleContext()
        {
            if (!target) return;
            if (contextActive) { RestoreClosed(); return; }
            switch (CurrentView)
            {
                case View.Top:
                    var offset = target.TransformVector(new Vector3(-.065f, .105f, .022f));
                    stations.cap.localPosition = stations.capClosed + stations.cap.parent.InverseTransformVector(offset);
                    break;
                case View.Drains:
                    var up = stations.cover.parent.InverseTransformDirection(target.up);
                    stations.cover.localRotation = Quaternion.AngleAxis(-115, up) * stations.coverClosed;
                    break;
                case View.Fuel:
                    // Downward blade rotates forward, on the spindle across the vehicle. Body and pipe stay fixed.
                    var spindle = stations.lever.parent.InverseTransformDirection(target.right);
                    stations.lever.localRotation = Quaternion.AngleAxis(90, spindle) * stations.leverRest;
                    break;
                default: return;
            }
            contextActive = true;
        }

        // These are independent visual poses, not a simulation of release pressure or fluid volume.
        public void ToggleDrain(bool swingOil)
        {
            if (!target || !CoverOpen) return;
            Transform stem = swingOil ? stations.swingStem : stations.engineStem;
            Quaternion rest = swingOil ? stations.swingStemRest : stations.engineStemRest;
            bool on = swingOil ? (swingTurned = !swingTurned) : (engineTurned = !engineTurned);
            Vector3 axis = stem.parent.InverseTransformDirection(swingOil ? -target.forward : target.right);
            stem.localRotation = on ? Quaternion.AngleAxis(65f, axis) * rest : rest;
        }

        // The eye-to-subject distance is physical. An orthographic camera can still be obstructed.
        void Photograph(Vector3 center, Vector3 fromLocal, Vector3 upLocal, float distance, float size)
        {
            if (!lens) lens = GetComponent<Camera>();
            var direction = target.TransformDirection(fromLocal.normalized);
            transform.SetPositionAndRotation(center + direction * distance,
                Quaternion.LookRotation(-direction, target.TransformDirection(upLocal)));
            lens.orthographic = true;
            lens.nearClipPlane = .008f;
            lens.farClipPlane = 32f;
            halfHeight = size;
            FitWidth();
        }

        float Aspect => lens.aspect > 0 && !float.IsInfinity(lens.aspect) ? lens.aspect : 1.6f;
        void FitWidth()
        {
            lastAspect = Aspect;
            float minimum = CurrentView == View.Whole ? 1.58f : 1f;
            lens.orthographicSize = halfHeight * Mathf.Max(1f, minimum / Mathf.Max(.1f, lastAspect));
        }

        void Update()
        {
            if (!target || !lens) return;
            if (!Mathf.Approximately(Aspect, lastAspect)) FitWidth();
            var k = Keyboard.current;
            if (k == null) return;
            if (k.digit7Key.wasPressedThisFrame || k.numpad7Key.wasPressedThisFrame) SelectView(View.Top);
            else if (k.digit8Key.wasPressedThisFrame || k.numpad8Key.wasPressedThisFrame) SelectView(View.Drains);
            else if (k.digit9Key.wasPressedThisFrame || k.numpad9Key.wasPressedThisFrame) SelectView(View.Fuel);
            else if (k.digit0Key.wasPressedThisFrame || k.numpad0Key.wasPressedThisFrame) SelectView(View.Breathers);
            else if (k.digit1Key.wasPressedThisFrame || k.numpad1Key.wasPressedThisFrame || k.fKey.wasPressedThisFrame) SelectView(View.Whole);
            if (k.eKey.wasPressedThisFrame) ToggleContext();
            if (k.mKey.wasPressedThisFrame) ToggleDrain(false);
            if (k.sKey.wasPressedThisFrame) ToggleDrain(true);
            if (k.hKey.wasPressedThisFrame) showGuide = !showGuide;
        }

        static readonly string[] Tabs = {"7  Dek atas", "8  Drain oli", "9  Katup BBM", "0  Tangki", "1  Unit"};
        string Caption => CurrentView switch
        {
            View.Top => "1  Swing machinery    /    2  Control valve",
            View.Drains => CoverOpen ? "Pelat terbuka  /  Drain oli mesin dan oli swing" : "Pelat tertutup  /  Di bawah mesin",
            View.Fuel => contextActive ? "Tuas sejajar jalur bahan bakar" : "Tuas melintang jalur bahan bakar",
            View.Breathers => "Tangki hidraulik kanan  /  Tutup kuning dan breather perak",
            _ => "PC200-10M0  /  Unit utuh"
        };
        string ActionLabel => CurrentView switch
        {
            View.Top => CapRemoved ? "E  Pasang tutup oli swing" : "E  Angkat tutup oli swing",
            View.Drains => CoverOpen ? "E  Tutup pelat drain" : "E  Buka pelat drain",
            View.Fuel => contextActive ? "E  Kembalikan tuas" : "E  Putar tuas 90°",
            _ => null
        };

        void OnGUI()
        {
            if (!target || !lens) return;
            float width = Mathf.Min(Screen.width - 16, 550f);
            if (width < 80) return;
            if (!showGuide)
            {
                if (GUI.Button(new Rect(8, 8, 100, 25), "H  Panduan")) showGuide = true;
                return;
            }
            int cols = width < 400 ? 3 : 5;
            float w = (width - 4f * (cols-1)) / cols;
            for (int i = 0; i < Tabs.Length; i++)
            {
                var old = GUI.backgroundColor;
                if ((int)CurrentView == i) GUI.backgroundColor = new Color(1,.80f,.37f);
                if (GUI.Button(new Rect(8 + (i%cols)*(w+4), 8 + (i/cols)*29, w, 26), Tabs[i])) SelectView((View)i);
                GUI.backgroundColor = old;
            }
            bool narrow = width < 400;
            float y = Screen.height - (narrow ? 84 : 66);
            if (CoverOpen)
            {
                float half = Mathf.Min(144, (width-4)*.5f);
                if (GUI.Button(new Rect(8,y-31,half,27), engineTurned ? "M  Tutup drain mesin" : "M  Buka drain mesin")) ToggleDrain(false);
                if (GUI.Button(new Rect(12+half,y-31,half,27), swingTurned ? "S  Tutup drain swing" : "S  Buka drain swing")) ToggleDrain(true);
            }
            GUI.Box(new Rect(8, y, width, narrow ? 38 : 24), GUIContent.none);
            GUI.Label(new Rect(14, y + 2, width-12, narrow ? 35 : 22), Caption);
            var label = ActionLabel;
            if (label != null && GUI.Button(new Rect(8, Screen.height-36, Mathf.Min(202,width-75), 28), label)) ToggleContext();
            if (GUI.Button(new Rect(8+width-68, Screen.height-36, 68, 28), "H  Info")) showGuide = false;
        }
    }
}
