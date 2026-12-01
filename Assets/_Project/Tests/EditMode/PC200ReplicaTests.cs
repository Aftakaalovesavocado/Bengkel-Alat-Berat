using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace BengkelAlatBerat.Tests
{
    public class PC200ReplicaTests
    {
        const string Prefab = "Assets/_Project/Art/PC200-10M0/PC200-10M0.prefab";
        GameObject unit;
        [SetUp] public void LoadAsset()
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
            Assert.IsNotNull(src, "Prefab replika PC200-10M0 belum tersedia");
            unit = Object.Instantiate(src);
        }
        [TearDown] public void Cleanup() { if (unit) Object.DestroyImmediate(unit); }
        static Bounds ActualVertices(Transform root)
        {
            var box = new Bounds(); bool any = false;
            foreach (var m in root.GetComponentsInChildren<MeshFilter>())
            {
                var r = m.GetComponent<MeshRenderer>(); if (!r || !r.enabled) continue;
                foreach (var p in m.sharedMesh.vertices)
                {
                    Vector3 world = m.transform.TransformPoint(p);
                    if (!any) { box = new Bounds(world, Vector3.zero); any = true; } else box.Encapsulate(world);
                }
            }
            Assert.IsTrue(any, "Mesh kosong"); return box;
        }
        Transform Find(string name) => unit.GetComponentsInChildren<Transform>(true).Single(t=>t.name==name);
        static void Measure(string key,float real,float expected,float tolerance=.002f)
        {
            TestContext.WriteLine(System.FormattableString.Invariant($"PC200_METRIC|{key}|{real:F6}|{expected:F6}|{tolerance:F6}"));
            Assert.That(real,Is.EqualTo(expected).Within(tolerance),key);
        }
        [Test] public void RunningGearUsesOMMDatums()
        {
            foreach(string side in new[]{"L","R"})
            {
                var b=ActualVertices(Find("Triple_grouser_45_"+side));
                Measure("shoe_width_"+side,b.size.x,.600f);Measure("track_length_"+side,b.size.z,4.070f);
                Measure("tumbler_centres_"+side,Vector3.Distance(Find("Idler_"+side).position,Find("Sprocket_"+side).position),3.275f);
                Measure("ground_contact_"+side,b.min.y,0,.001f);
            }
            Measure("track_gauge",Vector3.Distance(Find("Track_L").position,Find("Track_R").position),2.100f);
            Measure("centre_frame_clearance",ActualVertices(Find("X_Frame_and_slew_ring")).min.y,.465f);
        }
        [Test] public void AttachmentIsNestedAtRealPinsNotMeshCentres()
        {
            var boom=Find("BoomPivot");var arm=Find("ArmPivot");var bucket=Find("BucketPivot");
            Assert.IsTrue(arm.IsChildOf(boom)&&bucket.IsChildOf(arm));
            Measure("boom_pin_to_pin",Vector3.Distance(boom.position,arm.position),5.700f);
            Measure("arm_pin_to_pin",Vector3.Distance(arm.position,bucket.position),2.925f);
            Measure("bucket_width_with_cutters",ActualVertices(bucket).size.x,1.185f,.0005f);
            Assert.AreEqual(5,bucket.GetComponentsInChildren<MeshFilter>().Count(m=>m.name.StartsWith("Tooth_")));
            Measure("cab_roof_height",ActualVertices(Find("Cab_ROPS_and_sills")).max.y,3.045f);
            Measure("boom_crown_height",ActualVertices(Find("One_piece_gooseneck")).max.y,3.045f);
            var cw=Find("Cast_counterweight");var mf=cw.GetComponent<MeshFilter>();
            float radius=mf.sharedMesh.vertices.Select(p=>{var a=cw.TransformPoint(p);return new Vector2(a.x,a.z).magnitude;}).Max();
            Measure("tail_swing_radius",radius,2.835f);
            Assert.That(Find("Cab").position.x,Is.GreaterThan(0),"Cab must be on the operator's left");
        }
        [Test] public void EveryRendererUsesPersistentUrpMaterials()
        {
            var rs=unit.GetComponentsInChildren<MeshRenderer>(true);
            foreach(var r in rs)
                foreach(var m in r.sharedMaterials){Assert.IsNotNull(m,r.name);Assert.AreEqual("Universal Render Pipeline/Lit",m.shader.name,r.name+"/"+m.name);Assert.That(AssetDatabase.GetAssetPath(m),Does.EndWith(".mat"));}
        }
        [Test] public void InspectionSceneHasAnOrbitCameraBoundToReplica()
        {
            const string scenePath="Assets/_Project/Scenes/PC200-10M0_Inspeksi.unity";
            var loaded=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(scenePath);bool newLoad=!loaded.isLoaded;
            var s=newLoad?UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenePath,UnityEditor.SceneManagement.OpenSceneMode.Additive):loaded;
            try {
                var roots=s.GetRootGameObjects();var src=roots.Single(g=>PrefabUtility.GetCorrespondingObjectFromSource(g)==AssetDatabase.LoadAssetAtPath<GameObject>(Prefab));
                var cam=roots.SelectMany(g=>g.GetComponentsInChildren<Camera>()).Single();
                var orbit=cam.GetComponents<MonoBehaviour>().FirstOrDefault(m=>m&&m.GetType().Name=="PC200InspectionOrbit");
                Assert.IsNotNull(orbit,"Kamera perlu orbit agar aset bisa ditinjau dari segala sisi saat Play");
                Assert.AreEqual(src.transform,new SerializedObject(orbit).FindProperty("target").objectReferenceValue);
            } finally {if(newLoad)UnityEditor.SceneManagement.EditorSceneManager.CloseScene(s,true);}
        }
        [Test] public void TransportEnvelopeUsesActualMeshVerticesInMetres()
        {
            Assert.AreEqual(Vector3.one, unit.transform.localScale);
            var b = ActualVertices(unit.transform);
            TestContext.WriteLine($"Mesh (X,Y,Z) min={b.min:F5} max={b.max:F5} size={b.size:F5}");
            Measure("overall_length",b.size.z,9.485f);
            Measure("overall_width",b.size.x,2.700f);
            Measure("overall_height",b.size.y,3.045f);
            Assert.That(b.min.y, Is.EqualTo(0).Within(.001f), "datum permukaan tanah");
            Assert.That(b.min.z, Is.LessThan(-6f), "arah depan harus -Z seperti Workshop");
        }
    }
}
