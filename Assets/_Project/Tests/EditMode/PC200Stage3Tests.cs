using System;
using System.Linq;
using BengkelAlatBerat.Art;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BengkelAlatBerat.Tests
{
    public sealed class PC200Stage3Tests
    {
        const string Art = "Assets/_Project/Art/PC200-10M0/";
        const string Stage = Art + "Tahap3/PC200-10M0_Tahap3";
        const string Studio = "Assets/_Project/Scenes/PC200-10M0_Tahap3.unity";

        static T Asset<T>(string path) where T : UnityEngine.Object
        {
            var value = AssetDatabase.LoadAssetAtPath<T>(path);
            Assert.That(value, Is.Not.Null, path + " missing; import the complete stage 3 FBX and run PC200Stage3Asset.Build");
            return value;
        }

        static Transform Named(Transform parent, string name)
        {
            var all = parent.GetComponentsInChildren<Transform>(true).Where(t => t.name == name).ToArray();
            Assert.That(all.Length, Is.EqualTo(1), parent.name + "/" + name);
            return all[0];
        }

        [Test] public void GeneratorEntryIsAvailableToBatchMode()
        {
            // The EditMode test assembly deliberately does not reference the EditorTools assembly.
            var builder = Type.GetType("BengkelAlatBerat.EditorTools.PC200Stage3Asset, BengkelAlatBerat.EditorTools");
            Assert.IsNotNull(builder, "Missing dedicated stage 3 asset generator");
            var method = builder.GetMethod("Build", Type.EmptyTypes);
            Assert.That(method != null && method.IsStatic && method.ReturnType == typeof(void), Is.True);
        }

        [Test] public void ClosedPrefabContainsTheUnscaledLegacyMachineAndFourNewFixedStations()
        {
            var src = Asset<GameObject>(Stage + ".prefab");
            var fbx = Asset<GameObject>(Stage + ".fbx");
            var old = Asset<GameObject>(Art + "PC200-10M0.prefab");
            var unit = src.transform;
            Assert.That(unit.localScale, Is.EqualTo(Vector3.one));
            var model = unit.GetChild(0);
            Assert.That(PrefabUtility.GetCorrespondingObjectFromSource(model.gameObject), Is.EqualTo(fbx));
            Assert.That(Named(unit, "Cab").position.x, Is.GreaterThan(0));
            var forward = Named(unit, "Idler_L").position - Named(unit, "Sprocket_L").position;
            Assert.That(forward.magnitude, Is.EqualTo(3.275f).Within(.003f));
            Assert.That(Vector3.Dot(forward.normalized, Vector3.back), Is.GreaterThan(.999f));
            var oldModel = old.transform.GetChild(0);
            foreach (var oldMesh in oldModel.GetComponentsInChildren<MeshFilter>(true))
            {
                string path = AnimationUtility.CalculateTransformPath(oldMesh.transform, oldModel);
                var mesh = model.Find(path);
                Assert.IsNotNull(mesh, "Stage 2 mesh omitted: " + path);
                Assert.That(Vector3.Distance(mesh.position, oldMesh.transform.position), Is.LessThan(.0005f), path);
                Assert.That(Quaternion.Angle(mesh.rotation, oldMesh.transform.rotation), Is.LessThan(.06f), path);
                Assert.That(mesh.GetComponent<MeshFilter>().sharedMesh.vertexCount, Is.EqualTo(oldMesh.sharedMesh.vertexCount), path);
            }
            var upper = Named(unit, "UpperStructure");
            foreach (var station in new[] { "S3_TopService", "S3_UnderEngine", "S3_FuelShutoff", "S3_HydraulicTankTop" })
                Assert.That(Named(unit, station).parent, Is.EqualTo(upper));
            var swing = Named(unit, "S3_01_SwingMachinery"); var under = Named(unit, "S3_UnderEngine");
            Assert.That(swing.parent, Is.EqualTo(Named(unit, "S3_TopService")));
            Assert.That(Named(unit, "S3_02_ControlValve").parent, Is.EqualTo(swing.parent));
            Assert.IsTrue(Named(swing, "S3_SwingFillerCap") && Named(swing, "S3_SwingFillerNeck"));
            foreach (var name in new[] { "S3_EngineOilDrain", "S3_SwingOilDrain", "S3_DrainAccessCover" })
                Assert.That(Named(unit, name).parent, Is.EqualTo(under));
            Assert.IsNotNull(Named(Named(unit, "S3_FuelShutoff"), "S3_FuelLever"));
            foreach (var name in new[] { "S3_BreatherYellow", "S3_BreatherSilver" })
                Assert.That(Named(unit, name).parent, Is.EqualTo(Named(unit, "S3_HydraulicTankTop")));
            foreach (var render in unit.GetComponentsInChildren<MeshRenderer>(true))
                foreach (var mat in render.sharedMaterials)
                {
                    Assert.IsNotNull(mat, render.name);
                    Assert.That(AssetDatabase.GetAssetPath(mat), Is.EqualTo(Art + "Materials/" + mat.name + ".mat"), render.name);
                }
            foreach (var name in new[] { "S3_SwingFillerCap", "S3_DrainAccessCover", "S3_FuelLever" })
            {
                var saved = Named(unit, name); var authored = Named(fbx.transform, name);
                Assert.That(Vector3.Distance(saved.localPosition, authored.localPosition), Is.LessThan(.0001f), name);
                Assert.That(Quaternion.Angle(saved.localRotation, authored.localRotation), Is.LessThan(.06f), name);
            }
        }

        [Test] public void TransportEnvelopeOfCompleteVariantUsesItsActualImportedVertices()
        {
            var src=Asset<GameObject>(Stage+".prefab"); Bounds box=default; bool any=false;
            foreach(var mf in src.GetComponentsInChildren<MeshFilter>(true))
                foreach(var v in mf.sharedMesh.vertices)
                {
                    Vector3 wp=mf.transform.TransformPoint(v);
                    if (!any) { box=new Bounds(wp,Vector3.zero); any=true; } else box.Encapsulate(wp);
                }
            Assert.True(any); Assert.That(box.min.y,Is.EqualTo(0f).Within(.001f));
            Assert.That(box.size.z,Is.EqualTo(9.485f).Within(.002f)); Assert.That(box.size.x,Is.EqualTo(2.700f).Within(.002f));
            Assert.That(box.size.y,Is.EqualTo(3.045f).Within(.002f));
            TestContext.WriteLine(System.FormattableString.Invariant($"PHASE3_VERTEX_LENGTH_WIDTH_HEIGHT_M|{box.size.z:F6}|{box.size.x:F6}|{box.size.y:F6}"));
        }

        [Test] public void StudioOpensOnBothTopGroupsWithOnlyTheLinkedMachineAndNoFloor()
        {
            Asset<SceneAsset>(Studio);
            var prefab = Asset<GameObject>(Stage + ".prefab");
            // An isolated preview copy: never dirty, save or close an artist's currently open scene.
            var scene = EditorSceneManager.OpenPreviewScene(Studio);
            try
            {
                var roots = scene.GetRootGameObjects();
                var unit = roots.Single(g => PrefabUtility.GetCorrespondingObjectFromSource(g) == prefab).transform;
                var cam = roots.SelectMany(g => g.GetComponentsInChildren<Camera>(true)).Single();
                var rig = cam.GetComponent<PC200Stage3Inspection>();
                Assert.That(rig, Is.Not.Null); Assert.That(rig.Target, Is.EqualTo(unit));
                Assert.IsTrue(cam.orthographic); Assert.That(Vector3.Dot(cam.transform.forward, -unit.up), Is.GreaterThan(.96f));
                foreach (var mark in new[] { "S3_01_SwingMachinery", "S3_02_ControlValve" })
                {
                    var p = cam.WorldToViewportPoint(Named(unit, mark).position);
                    Assert.That(p.z, Is.InRange(cam.nearClipPlane, 1.6f), mark);
                    Assert.That(p.x, Is.InRange(.03f, .97f), mark); Assert.That(p.y, Is.InRange(.03f, .97f), mark);
                }
                Assert.IsTrue(roots.SelectMany(g => g.GetComponentsInChildren<Renderer>(true)).All(r => r.transform.IsChildOf(unit)), "No opaque floor or studio geometry between the eye and the underside");
                Assert.IsFalse(roots.SelectMany(g => g.GetComponentsInChildren<MonoBehaviour>(true)).Any(m => m && m.GetType().Namespace == "BengkelAlatBerat.Tasks"));
                // Exercise the saved links and rest poses on the actual imported machine, not just the fixture.
                var cap=Named(unit,"S3_SwingFillerCap"); var neck=Named(unit,"S3_SwingFillerNeck");
                var capRest=cap.position; var neckRest=neck.position; rig.ToggleContext();
                Assert.That(Vector3.Distance(capRest,cap.position),Is.GreaterThan(.10f)); Assert.That(neck.position,Is.EqualTo(neckRest));
                rig.SelectView(PC200Stage3Inspection.View.Drains); Assert.Less(Vector3.Distance(capRest,cap.position),.0001f);
                var m=Named(unit,"S3_EngineOilStem"); var s=Named(unit,"S3_SwingOilStem"); var rm=m.rotation;var rs=s.rotation;
                var cover=Named(unit,"S3_DrainAccessCover");var coverRest=cover.rotation; rig.ToggleContext();
                Assert.That(Quaternion.Angle(coverRest,cover.rotation),Is.EqualTo(115f).Within(.07f));
                rig.ToggleDrain(false); Assert.Greater(Quaternion.Angle(m.rotation,rm),40); Assert.Less(Quaternion.Angle(s.rotation,rs),.07f);
                rig.ToggleDrain(true);Assert.Greater(Quaternion.Angle(s.rotation,rs),40);rig.SelectView(PC200Stage3Inspection.View.Fuel);
                Assert.Less(Quaternion.Angle(m.rotation,rm),.07f); Assert.Less(Quaternion.Angle(s.rotation,rs),.07f);
                var lever=Named(unit,"S3_FuelLever");var rest=lever.rotation; rig.ToggleContext();
                Assert.That(Quaternion.Angle(rest,lever.rotation),Is.EqualTo(90f).Within(.07f));
                rig.SelectView(PC200Stage3Inspection.View.Breathers);Assert.Less(Quaternion.Angle(rest,lever.rotation),.07f);
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
