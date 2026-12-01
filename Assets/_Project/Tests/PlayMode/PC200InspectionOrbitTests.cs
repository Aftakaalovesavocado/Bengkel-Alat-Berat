using System.Collections;
using BengkelAlatBerat.Art;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace BengkelAlatBerat.Tests
{
    public sealed class PC200InspectionOrbitTests
    {
        [UnityTest] public IEnumerator OrbitAndZoomChangeOnlyTheCameraAndResetReturnsHome()
        {
            var specimen=new GameObject("InspectionTarget");var rig=new GameObject("InspectionCamera");
            try {
                var camera=rig.AddComponent<Camera>();var orbit=rig.AddComponent<PC200InspectionOrbit>();
                orbit.SetTarget(specimen.transform);orbit.ResetView();yield return null;
                var origin=camera.transform.position;float size=camera.orthographicSize;
                orbit.Orbit(new Vector2(120,35));Assert.Greater(Vector3.Distance(origin,camera.transform.position),1f);
                orbit.Zoom(3);Assert.Less(camera.orthographicSize,size);
                Assert.AreEqual(Vector3.zero,specimen.transform.position);Assert.AreEqual(Quaternion.identity,specimen.transform.rotation);
                orbit.ResetView();Assert.Less(Vector3.Distance(origin,camera.transform.position),.0001f);
                Assert.That(camera.orthographicSize,Is.EqualTo(size).Within(.0001f));
            } finally {Object.Destroy(rig);Object.Destroy(specimen);}
        }

        static Transform Child(Transform parent, string name)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent, false);
            return child;
        }

        static void AssertDoors(Transform[] doors, Quaternion[] closed, Vector3 unitUp, Vector3 angles)
        {
            for (int i = 0; i < doors.Length; i++)
            {
                var expected = Quaternion.AngleAxis(angles[i], unitUp) * closed[i];
                Assert.That(Quaternion.Angle(doors[i].rotation, expected), Is.LessThan(.1f), doors[i].name);
            }
        }

        static void AssertPhoto(Camera camera, Transform unit, Vector3 center, float side)
        {
            Assert.IsTrue(camera.orthographic);
            var point = unit.TransformPoint(center);
            var screen = camera.WorldToViewportPoint(point);
            Assert.That(screen.x, Is.EqualTo(.5f).Within(.002f));
            Assert.That(screen.y, Is.EqualTo(.5f).Within(.002f));
            Assert.Greater(screen.z, 0);
            Assert.Greater(Vector3.Dot((camera.transform.position - point).normalized, unit.right) * side, .995f);
            Assert.Greater(Vector3.Dot(camera.transform.right, unit.forward) * side, .995f);
        }

        [UnityTest] public IEnumerator ReloadingAnOpenDisplayKeepsTheClosedPoseForEveryView()
        {
            var display = new GameObject("Display");
            display.SetActive(false); // Bake the scene pose before the camera's Awake, as the generator does.
            GameObject reloaded = null;
            try
            {
                var unit = Child(display.transform, "PC200-10M0");
                unit.SetPositionAndRotation(new Vector3(3, 2, -4), Quaternion.Euler(6, 31, -8));
                var upper = Child(unit, "UpperStructure");
                upper.localRotation = Quaternion.Euler(82, -12, 19); // FBX hinge-local Y is not unit up.
                var doors = new[] { Child(upper, "RightServiceDoor"), Child(upper, "RadiatorDoor"), Child(upper, "LeftAirDoor") };
                var closed = new Quaternion[doors.Length];
                for (int i = 0; i < doors.Length; i++)
                {
                    doors[i].localRotation = Quaternion.Euler(12 + i, 23 - i, 41);
                    closed[i] = doors[i].rotation;
                }
                var orbit = Child(display.transform, "Kamera").gameObject.AddComponent<PC200InspectionOrbit>();
                var camera = orbit.GetComponent<Camera>();
                camera.aspect = 1.6f;
                orbit.SetTarget(unit);
                orbit.SelectView(PC200InspectionOrbit.View.RightFuelPump);
                var rightCenter = new Vector3(-1.08f, 1.70f, 1.71f);
                AssertPhoto(camera, unit, rightCenter, -1);
                Assert.That(camera.orthographicSize, Is.InRange(.46f, .52f));
                AssertDoors(doors, closed, unit.up, new Vector3(110, 0, 0));

                // Clone the inactive display: only the serialized bindings and posed transforms should be needed.
                reloaded = Object.Instantiate(display);
                unit = reloaded.transform.Find("PC200-10M0");
                for (int i = 0; i < doors.Length; i++) doors[i] = unit.Find("UpperStructure/" + doors[i].name);
                orbit = reloaded.GetComponentInChildren<PC200InspectionOrbit>(true);
                camera = orbit.GetComponent<Camera>();
                camera.aspect = 1.6f;
                reloaded.SetActive(true);
                yield return null;

                AssertPhoto(camera, unit, rightCenter, -1);
                AssertDoors(doors, closed, unit.up, new Vector3(110, 0, 0));
                orbit.SelectView(PC200InspectionOrbit.View.LeftRearRadiator);
                AssertPhoto(camera, unit, new Vector3(1.04f, 1.70f, 1.71f), 1);
                AssertDoors(doors, closed, unit.up, new Vector3(0, -105, 0));
                orbit.SelectView(PC200InspectionOrbit.View.LeftFrontAir);
                AssertPhoto(camera, unit, new Vector3(1.04f, 1.70f, .99f), 1);
                AssertDoors(doors, closed, unit.up, new Vector3(0, 0, -100));
                orbit.SelectView(PC200InspectionOrbit.View.RightFuelPump);
                AssertDoors(doors, closed, unit.up, new Vector3(110, 0, 0));
                orbit.ResetView();
                AssertDoors(doors, closed, unit.up, Vector3.zero);
                Assert.Greater(camera.orthographicSize, 3f);
                foreach (var exterior in new[] { PC200InspectionOrbit.View.LeftSide, PC200InspectionOrbit.View.RearQuarter })
                {
                    orbit.SelectView(PC200InspectionOrbit.View.LeftRearRadiator);
                    orbit.SelectView(exterior);
                    AssertDoors(doors, closed, unit.up, Vector3.zero);
                    Assert.That(camera.orthographicSize, Is.EqualTo(3.55f).Within(.001f));
                }
            }
            finally { if (reloaded) Object.Destroy(reloaded); Object.Destroy(display); }
        }

        [UnityTest] public IEnumerator PortraitResizePreservesTheServicePhotoWidthWithoutMouseInput()
        {
            var unit = new GameObject("Unit");
            var rig = new GameObject("Kamera");
            try
            {
                var orbit = rig.AddComponent<PC200InspectionOrbit>();
                var camera = rig.GetComponent<Camera>();
                camera.aspect = .8f;
                orbit.SetTarget(unit.transform);
                orbit.SelectView(PC200InspectionOrbit.View.RightFuelPump);
                float halfWidth = camera.orthographicSize * camera.aspect;
                camera.aspect = .55f;
                yield return null;
                Assert.That(camera.orthographicSize * camera.aspect, Is.EqualTo(halfWidth).Within(.001f));
                Assert.Greater(halfWidth, .49f, "Keep both sides of the opening in frame");
            }
            finally { Object.Destroy(rig); Object.Destroy(unit); }
        }
    }
}
