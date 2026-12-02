using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BengkelAlatBerat.Tests
{
    public class PC200ServiceBayTests
    {
        const string Prefab="Assets/_Project/Art/PC200-10M0/PC200-10M0.prefab";
        const string ScenePath="Assets/_Project/Scenes/PC200-10M0_Kompartemen.unity";
        static readonly string[] right={"R01_MainFuelFilter","R02_PreFuelFilter","R03_EngineOilFilter","R04_AdditionalFuelFilter","R05_WaterSeparator","R06_EngineHydraulicPump"};
        Transform Named(GameObject root,string name){var t=root.GetComponentsInChildren<Transform>(true).SingleOrDefault(x=>x.name==name);Assert.IsNotNull(t,name+" missing from saved asset");return t;}
        [Test] public void FuelBayHasSixStationaryPhotoOrderedParts()
        {
            var src=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);var bay=Named(src,"Bay_R_FuelPump");var parts=right.Select(n=>Named(src,n)).ToArray();
            foreach(var t in parts){Assert.AreEqual(bay,t.parent);Assert.Less(t.position.x,-.6f);Assert.IsNotEmpty(t.GetComponentsInChildren<MeshRenderer>());}
            Assert.Greater(parts[0].position.y,parts[4].position.y); Assert.Greater(parts[4].position.y,parts[1].position.y);
            Assert.Greater(parts[4].position.z,parts[1].position.z);Assert.Greater(parts[1].position.z,parts[5].position.z);Assert.Greater(parts[5].position.z,parts[2].position.z);Assert.Greater(parts[2].position.z,parts[3].position.z);
            Assert.IsFalse(bay.IsChildOf(Named(src,"RightServiceDoor")));
        }
        [Test] public void RadiatorAndAirFilterAreInSeparateLeftBays()
        {
            var src=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);var rear=Named(src,"Bay_L_Rear_Radiator");var front=Named(src,"Bay_L_Front_Air");
            Assert.AreEqual(rear,Named(src,"L01_Radiator").parent);Assert.AreEqual(front,Named(src,"L02_AirFilter").parent);
            Assert.Greater(rear.position.x,.6f);Assert.Greater(front.position.x,.6f);Assert.Greater(rear.position.z,front.position.z);Assert.Greater(front.position.z,Named(src,"Cab").position.z);
            Assert.IsFalse(src.GetComponentsInChildren<Transform>(true).Any(t=>t.name.ToLowerInvariant().Contains("battery")||t.name.ToLowerInvariant().Contains("baterai")));
            Assert.IsFalse(rear.GetComponentsInChildren<Transform>().Any(t=>t.name.Contains("AirFilter")));
        }
        [Test] public void OpenServiceSceneAlreadyShowsRightBayWithoutPlay()
        {
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath),"Scene close-up still missing");var s=SceneManager.GetSceneByPath(ScenePath);bool opened=!s.isLoaded;
            if(opened)s=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
            try {var roots=s.GetRootGameObjects();var unit=roots.Single(r=>r.name=="PC200-10M0");var door=Named(unit,"RightServiceDoor");var src=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
                Assert.Greater(Quaternion.Angle(door.localRotation,Named(src,"RightServiceDoor").localRotation),85);
                var cam=roots.SelectMany(x=>x.GetComponentsInChildren<Camera>()).Single(); Assert.IsTrue(cam.orthographic); Assert.Less(cam.orthographicSize,1f); Assert.Less(cam.transform.position.x,-1.4f);
                foreach(var n in right){var v=cam.WorldToViewportPoint(Named(unit,n).position);Assert.That(v.x,Is.InRange(.04f,.96f),n);Assert.That(v.y,Is.InRange(.04f,.96f),n);Assert.Greater(v.z,0);}
            } finally {if(opened)EditorSceneManager.CloseScene(s,true);}
        }
    }
}
