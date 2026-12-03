using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using Rig = BengkelAlatBerat.Art.PC200Stage3Inspection;

namespace BengkelAlatBerat.Tests
{
    // An off-axis fixture isolates pivot math; a separate editor PlayMode case exercises the shipped scene.
    public sealed class PC200Stage3PlayTests
    {
        GameObject display;
        Transform unit, swing, bank, neck, cap, engineDrain, swingDrain, cover, fuel, lever, yellow, silver;
        Camera camera;

        Transform Node(Transform parent, string name, Vector3 unitPosition)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.position = unit.TransformPoint(unitPosition);
            return t;
        }

        [SetUp] public void SetUp()
        {
            display = new GameObject("Stage3 fixture");
            display.SetActive(false); // Bind in edit pose, just like the scene generator.
            unit = new GameObject("Unit").transform;
            unit.SetParent(display.transform, false);
            unit.SetPositionAndRotation(new Vector3(4, 2, -7), Quaternion.Euler(6, 31, -9));
            var upper = Node(unit, "UpperStructure", Vector3.zero);
            upper.localRotation = Quaternion.Euler(81, -18, 16);
            var top = Node(upper, "S3_TopService", new Vector3(.12f, 1.71f, .33f));
            swing = Node(top, "S3_01_SwingMachinery", new Vector3(.36f, 1.81f, .36f));
            bank = Node(top, "S3_02_ControlValve", new Vector3(-.16f, 1.84f, .53f));
            neck = Node(swing, "S3_SwingFillerNeck", new Vector3(.36f, 2.01f, .36f));
            cap = Node(swing, "S3_SwingFillerCap", new Vector3(.36f, 2.04f, .36f));
            var under = Node(upper, "S3_UnderEngine", new Vector3(-.12f, .93f, 1.75f));
            engineDrain = Node(under, "S3_EngineOilDrain", new Vector3(-.30f, .88f, 1.76f));
            swingDrain = Node(under, "S3_SwingOilDrain", new Vector3(-.04f, .89f, 1.61f));
            Node(engineDrain, "S3_EngineOilStem", new Vector3(-.28f, .93f, 1.76f));
            Node(swingDrain, "S3_SwingOilStem", new Vector3(-.04f, .94f, 1.58f));
            cover = Node(under, "S3_DrainAccessCover", new Vector3(-.40f, .81f, 1.91f));
            cover.localRotation = Quaternion.Euler(16, 23, 41);
            fuel = Node(upper, "S3_FuelShutoff", new Vector3(-1.13f, 1.00f, -.76f));
            lever = Node(fuel, "S3_FuelLever", new Vector3(-1.18f, 1.02f, -.81f));
            var tank = Node(upper, "S3_HydraulicTankTop", new Vector3(-.90f, 2.07f, -.44f));
            yellow = Node(tank, "S3_BreatherYellow", new Vector3(-1.04f, 2.24f, -.48f));
            silver = Node(tank, "S3_BreatherSilver", new Vector3(-.87f, 2.22f, -.38f));
            camera = Node(display.transform, "Camera", Vector3.zero).gameObject.AddComponent<Camera>();
            camera.aspect = 1.6f;
        }

        [TearDown] public void TearDown() { Object.DestroyImmediate(display); }

        static void AssertVisible(Camera cam, Transform anchor)
        {
            var point = cam.WorldToViewportPoint(anchor.position);
            Assert.That(point.z, Is.InRange(cam.nearClipPlane + .001f, cam.farClipPlane), anchor.name);
            Assert.That(point.x, Is.InRange(.035f, .965f), anchor.name + " x");
            Assert.That(point.y, Is.InRange(.035f, .965f), anchor.name + " y");
        }

        void Photo(Transform first, Transform second, Vector3 side, float dot, float min, float max, float halfHeight)
        {
            var mid = (first.position + second.position) * .5f;
            var offset = camera.transform.position - mid;
            Assert.That(Vector3.Dot(offset.normalized, side), Is.GreaterThan(dot), first.name + " approach");
            Assert.That(offset.magnitude, Is.InRange(min, max), first.name + " distance");
            Assert.That(camera.orthographicSize, Is.EqualTo(halfHeight).Within(.025f));
            Assert.That(camera.nearClipPlane, Is.InRange(.001f, .019f));
            AssertVisible(camera, first); AssertVisible(camera, second);
            var p = camera.WorldToViewportPoint(mid);
            Assert.That(p.x, Is.EqualTo(.5f).Within(.04f)); Assert.That(p.y, Is.EqualTo(.5f).Within(.04f));
        }

        [UnityTest] public IEnumerator ServiceStationsApproachTheNamedPairsFromBelowAndOperatorRight()
        {
            var rig = camera.gameObject.AddComponent<Rig>();
            rig.SetTarget(unit); display.SetActive(true); yield return null;
            rig.SelectView(Rig.View.Drains); Photo(engineDrain, swingDrain, -unit.up, .96f, .40f, .70f, .38f);
            rig.SelectView(Rig.View.Fuel); Photo(fuel, lever, -unit.right, .985f, .32f, .75f, .21f);
            Assert.That(Mathf.Abs(Vector3.Dot(camera.transform.position - lever.position, unit.up)), Is.LessThan(.05f), "Keep the eye in the narrow under-tank gap");
            rig.SelectView(Rig.View.Breathers); Photo(yellow, silver, unit.up, .75f, .40f, 1.15f, .25f);
            camera.aspect = .55f; yield return null;
            AssertVisible(camera, yellow); AssertVisible(camera, silver);
            Assert.That(camera.orthographicSize * camera.aspect, Is.GreaterThanOrEqualTo(.25f));
            rig.SelectView(Rig.View.Whole); Assert.That(camera.orthographicSize, Is.GreaterThan(3f));
        }

        [UnityTest] public IEnumerator InitialPhotoLooksDownOnBothNamedTopGroups()
        {
            var rig = camera.gameObject.AddComponent<Rig>();
            rig.SetTarget(unit);
            display.SetActive(true);
            yield return null;
            Assert.IsTrue(camera.orthographic);
            Assert.That(camera.orthographicSize, Is.EqualTo(.53f).Within(.035f));
            Assert.That(Vector3.Dot(camera.transform.forward, -unit.up), Is.GreaterThan(.96f));
            var mid = (swing.position + bank.position) * .5f;
            Assert.That(Vector3.Distance(camera.transform.position, mid), Is.InRange(.45f, 1.6f));
            AssertVisible(camera, swing); AssertVisible(camera, bank); AssertVisible(camera, neck);
            var focus = camera.WorldToViewportPoint(mid);
            Assert.That(focus.x, Is.EqualTo(.5f).Within(.04f));
            Assert.That(focus.y, Is.EqualTo(.5f).Within(.04f));
        }

        static void Same(Vector3 expected, Vector3 actual, string label) =>
            Assert.That(Vector3.Distance(expected, actual), Is.LessThan(.0001f), label);

        [UnityTest] public IEnumerator TopActionParksOnlyTheCapClearOfTheBoreAndReplacesItExactly()
        {
            var rig = camera.gameObject.AddComponent<Rig>(); rig.SetTarget(unit);
            display.SetActive(true); yield return null;
            Vector3 rest = cap.position, fixedNeck = neck.position, eye = camera.transform.position;
            Quaternion angle = cap.rotation;
            rig.ToggleContext();
            Same(rest + unit.TransformVector(new Vector3(-.065f, .105f, .022f)), cap.position, "parked cap");
            Same(fixedNeck, neck.position, "stationary filler neck"); Same(eye, camera.transform.position, "same close-up");
            Assert.That(Quaternion.Angle(angle, cap.rotation), Is.LessThan(.06f));
            rig.ToggleContext(); Same(rest, cap.position, "reseated cap");
            rig.ToggleContext(); rig.SetTarget(unit); Same(rest, cap.position, "rebinding the same instance cannot sample the removed cap");
        }

        [UnityTest] public IEnumerator PlateRotatesOnTheRetainingBoltWithoutMovingEitherDrainOrTheCamera()
        {
            var rig = camera.gameObject.AddComponent<Rig>(); rig.SetTarget(unit);
            display.SetActive(true); yield return null;
            var rest = cover.rotation; var origin = cover.position;
            var engine = engineDrain.position; var swingOil = swingDrain.position;
            rig.SelectView(Rig.View.Drains); var eye = camera.transform.position;
            Assert.That(Quaternion.Angle(cover.rotation, rest), Is.LessThan(.06f), "starts closed");
            rig.ToggleContext();
            Assert.That(Quaternion.Angle(cover.rotation, Quaternion.AngleAxis(-115, unit.up) * rest), Is.LessThan(.06f));
            Same(origin, cover.position, "retaining bolt"); Same(engine, engineDrain.position, "engine drain");
            Same(swingOil, swingDrain.position, "swing drain"); Same(eye, camera.transform.position, "same close-up");
            rig.ToggleContext(); Assert.That(Quaternion.Angle(cover.rotation, rest), Is.LessThan(.06f));
            rig.ToggleContext(); rig.SelectView(Rig.View.Whole);
            Assert.That(Quaternion.Angle(cover.rotation, rest), Is.LessThan(.06f), "whole always closed");
        }

        [UnityTest] public IEnumerator AwakeDoesNotResampleAnOpenDisplayAsItsClosedPose()
        {
            var rig = camera.gameObject.AddComponent<Rig>(); rig.SetTarget(unit);
            var rest = cover.localRotation; rig.SelectView(Rig.View.Drains); rig.ToggleContext();
            var reload = Object.Instantiate(display); // Unity remaps the serialized transform references into this clone.
            try
            {
                reload.SetActive(true); yield return null;
                var restored = reload.GetComponentInChildren<Rig>();
                var hinge = restored.Target.Find("UpperStructure/S3_UnderEngine/S3_DrainAccessCover");
                Assert.That(restored.CurrentView, Is.EqualTo(Rig.View.Top));
                Assert.That(Quaternion.Angle(rest, hinge.localRotation), Is.LessThan(.06f));
                restored.SelectView(Rig.View.Drains); restored.ToggleContext();
                Assert.That(Quaternion.Angle(rest, hinge.localRotation), Is.EqualTo(115f).Within(.07f));
            }
            finally { Object.DestroyImmediate(reload); }
        }

        [UnityTest] public IEnumerator FuelActionPosesOnlyTheLeverAndExitingRestoresIt()
        {
            var rig = camera.gameObject.AddComponent<Rig>(); rig.SetTarget(unit);
            display.SetActive(true); yield return null;
            var rest = lever.rotation; var pin = lever.position; var body = fuel.position;
            rig.SelectView(Rig.View.Fuel); var eye = camera.transform.position;
            rig.ToggleContext();
            Assert.That(Quaternion.Angle(rest, lever.rotation), Is.EqualTo(90f).Within(.06f));
            Assert.That(Quaternion.Angle(lever.rotation, Quaternion.AngleAxis(90f, unit.right) * rest), Is.LessThan(.06f), "blade turns forward around the lateral spindle");
            Same(pin, lever.position, "spindle"); Same(body, fuel.position, "fixed valve"); Same(eye, camera.transform.position, "same close-up");
            rig.SelectView(Rig.View.Breathers);
            Assert.That(Quaternion.Angle(rest, lever.rotation), Is.LessThan(.06f));
            rig.ToggleContext(); Assert.That(Quaternion.Angle(rest, lever.rotation), Is.LessThan(.06f), "tank fittings are static");
        }

        [UnityTest] public IEnumerator DrainControlsAreIndependentAndInaccessibleBehindThePlate()
        {
            var rig=camera.gameObject.AddComponent<Rig>(); rig.SetTarget(unit); display.SetActive(true); yield return null;
            var toggle=typeof(Rig).GetMethod("ToggleDrain",new[]{typeof(bool)});
            Assert.IsNotNull(toggle,"Both oil drains need independent inspection controls behind the cover");
            var m=engineDrain.Find("S3_EngineOilStem"); var s=swingDrain.Find("S3_SwingOilStem");
            var rm=m.rotation; var rs=s.rotation; var pm=m.position;var ps=s.position;
            void Act(bool swingOil) => toggle.Invoke(rig,new object[]{swingOil});
            void Rest(Transform t,Quaternion rest) => Assert.Less(Quaternion.Angle(t.rotation,rest),.07f,t.name);
            rig.SelectView(Rig.View.Drains); Act(false); Act(true); Rest(m,rm); Rest(s,rs);
            var eye=camera.transform.position; rig.ToggleContext(); Act(false);
            Assert.Greater(Quaternion.Angle(m.rotation,rm),40f); Rest(s,rs); var posed=m.rotation;
            Act(true); Assert.Greater(Quaternion.Angle(s.rotation,rs),40f); Rest(m,posed);
            Act(false); Rest(m,rm); Assert.Greater(Quaternion.Angle(s.rotation,rs),40f);
            Same(pm,m.position,"fixed engine spindle"); Same(ps,s.position,"fixed swing spindle"); Same(eye,camera.transform.position,"inspection eye");
            rig.ToggleContext(); Assert.IsFalse(rig.CoverOpen); Rest(m,rm); Rest(s,rs);
            rig.SelectView(Rig.View.Fuel); Act(true); Rest(s,rs);
        }

        [UnityTest] public IEnumerator RealInputSystemKeysSelectEveryStationAndToggleInPlace()
        {
            var rig = camera.gameObject.AddComponent<Rig>(); rig.SetTarget(unit);
            display.SetActive(true); yield return null;
            yield return ExerciseKeys(rig, engineDrain, swingDrain, lever);
        }

#if UNITY_EDITOR
        [UnityTest] public IEnumerator SavedStage3SceneRespondsToKeyboardOnTheImportedUnit()
        {
            const string studio = "Assets/_Project/Scenes/PC200-10M0_Tahap3.unity";
            Assert.IsNotNull(UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.SceneAsset>(studio), "Missing delivered scene: " + studio);
            // Load a fresh additive instance. No build-list entry, workspace scene switch, or disk save.
            var scene = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(studio,
                new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Additive));
            AsyncOperation unloading = null;
            try
            {
                yield return null;
                Assert.IsTrue(scene.isLoaded, studio);
                var rig = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Rig>()).Single();
                Assert.IsTrue(rig.isActiveAndEnabled && rig.Target && rig.Target.gameObject.scene == scene);
                Transform Part(string name) => rig.Target.GetComponentsInChildren<Transform>(true).Single(t => t.name == name);
                var engine = Part("S3_EngineOilDrain"); var swingOil = Part("S3_SwingOilDrain"); var fuelLever = Part("S3_FuelLever");
                foreach (var part in new[] {engine, swingOil, fuelLever, Part("S3_SwingFillerCap"), Part("S3_DrainAccessCover")})
                    Assert.IsTrue(part.GetComponentsInChildren<MeshFilter>().Any(f => f.sharedMesh && f.sharedMesh.vertexCount > 0), part.name);
                yield return ExerciseKeys(rig, engine, swingOil, fuelLever);
            }
            finally
            {
                if (scene.IsValid() && scene.isLoaded) unloading = UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(scene);
            }
            if (unloading != null) yield return unloading;
        }
#endif

        static IEnumerator ExerciseKeys(Rig rig, Transform engineDrain, Transform swingDrain, Transform fuelLever)
        {
            Assert.That(rig.CurrentView, Is.EqualTo(Rig.View.Top));
            // Preserve the existing test asmdef: send real Input System events without adding a dependency to the project.
            Type Input(string name) => Type.GetType("UnityEngine.InputSystem." + name + ", Unity.InputSystem", true);
            var api = Input("InputSystem"); var key = Input("Key"); var state = Input("LowLevel.KeyboardState");
            var previous = Input("Keyboard").GetProperty("current").GetValue(null);
            var settings = api.GetProperty("settings").GetValue(null);
            var background = settings.GetType().GetProperty("backgroundBehavior");
            var editorInput = settings.GetType().GetProperty("editorInputBehaviorInPlayMode");
            var savedBackground = background.GetValue(settings);
            var savedEditorInput = editorInput?.GetValue(settings);
            object keyboard = null;
            var queue = api.GetMethods().Single(m => m.Name == "QueueStateEvent" && m.IsGenericMethodDefinition).MakeGenericMethod(state);
            void Press(string name)
            {
                var keys = Array.CreateInstance(key, name == null ? 0 : 1);
                if (name != null) keys.SetValue(Enum.Parse(key, name), 0);
                queue.Invoke(null, new[] { keyboard, Activator.CreateInstance(state, new object[] { keys }), -1d });
            }
            try
            {
                // -batchmode has no focused Game window. Restore settings on the same object:
                // replacing the default (HideAndDontSave) would destroy it in the input manager.
                background.SetValue(settings, Enum.Parse(background.PropertyType, "IgnoreFocus"));
                if (editorInput != null) editorInput.SetValue(settings, Enum.Parse(editorInput.PropertyType, "AllDeviceInputAlwaysGoesToGameView"));
                keyboard = api.GetMethod("AddDevice", new[] { typeof(string),typeof(string),typeof(string) })
                    .Invoke(null,new object[]{"Keyboard","Tahap3-Test",null});
                Press("Digit8"); yield return null;
                Assert.That(rig.CurrentView, Is.EqualTo(Rig.View.Drains));
                Press("E"); yield return null; Assert.IsTrue(rig.CoverOpen);
                var m = engineDrain.Find("S3_EngineOilStem"); var s = swingDrain.Find("S3_SwingOilStem"); var rm=m.rotation; var rs=s.rotation;
                Press("M"); yield return null; Assert.Greater(Quaternion.Angle(m.rotation,rm),40f); Assert.Less(Quaternion.Angle(s.rotation,rs),.07f);
                Press("S"); yield return null; Assert.Greater(Quaternion.Angle(s.rotation,rs),40f);
                Press(null); yield return null; Press("S"); yield return null;
                Assert.Less(Quaternion.Angle(s.rotation,rs),.07f); Assert.Greater(Quaternion.Angle(m.rotation,rm),40f);
                Press("E"); yield return null; Assert.IsFalse(rig.CoverOpen);
                Press("Digit9"); yield return null; Assert.That(rig.CurrentView, Is.EqualTo(Rig.View.Fuel)); Assert.IsFalse(rig.CoverOpen);
                Assert.Less(Quaternion.Angle(m.rotation,rm),.07f); Assert.Less(Quaternion.Angle(s.rotation,rs),.07f);
                var fuelRest = fuelLever.rotation;
                Press("E"); yield return null; Assert.That(Quaternion.Angle(fuelRest, fuelLever.rotation), Is.EqualTo(90f).Within(.07f));
                Press("Digit0"); yield return null; Assert.That(rig.CurrentView, Is.EqualTo(Rig.View.Breathers));
                Assert.Less(Quaternion.Angle(fuelRest, fuelLever.rotation),.07f);
                Press("Digit1"); yield return null; Assert.That(rig.CurrentView, Is.EqualTo(Rig.View.Whole));
                Press("Digit7"); yield return null; Assert.That(rig.CurrentView, Is.EqualTo(Rig.View.Top));
                Press("E"); yield return null; Assert.IsTrue(rig.CapRemoved);
                Press("F"); yield return null; Assert.That(rig.CurrentView, Is.EqualTo(Rig.View.Whole)); Assert.IsFalse(rig.CapRemoved);
                Press("Numpad7"); yield return null; Assert.That(rig.CurrentView, Is.EqualTo(Rig.View.Top));
            }
            finally
            {
                if (keyboard != null) api.GetMethod("RemoveDevice").Invoke(null, new[] { keyboard });
                if (previous != null) previous.GetType().GetMethod("MakeCurrent").Invoke(previous, null);
                if (editorInput != null) editorInput.SetValue(settings, savedEditorInput);
                background.SetValue(settings, savedBackground);
            }
        }
    }
}
