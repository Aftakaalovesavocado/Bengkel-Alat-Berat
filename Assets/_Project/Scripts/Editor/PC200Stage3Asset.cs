using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using BengkelAlatBerat.Art;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace BengkelAlatBerat.EditorTools
{
    /// <summary>Build only the stage 3 art outputs; no global save/refresh, build-settings edit, or user scene replacement.</summary>
    public static class PC200Stage3Asset
    {
        const string Art = "Assets/_Project/Art/PC200-10M0";
        const string Name = "PC200-10M0_Tahap3";
        const string Folder = Art + "/Tahap3";
        public const string Geometry = Folder + "/" + Name + ".fbx";
        public const string Prefab = Folder + "/" + Name + ".prefab";
        public const string Studio = "Assets/_Project/Scenes/" + Name + ".unity";

        [Serializable] sealed class Swatch { public string name; }
        [Serializable] sealed class Palette { public Swatch[] swatches; }

        [MenuItem("Tools/Bengkel Alat Berat/Aset PC200-10M0/Bangun inspeksi Tahap 3")]
        public static void Build()
        {
            if (SceneManager.GetSceneByPath(Studio).isLoaded || PrefabStageUtility.GetCurrentPrefabStage()?.assetPath == Prefab)
                throw new InvalidOperationException("Close the Tahap 3 scene or prefab stage before rebuilding. No open work was saved.");
            GuardOutput(Studio); GuardOutput(Prefab);
            var geometry = ImportModel();
            var previous = SceneManager.GetActiveScene();
            // A fresh -batchmode process has one untitled startup scene. Unity rejects additive
            // creation from it. Only replace that disposable batch scene, never an artist's scene.
            bool bootstrap = Application.isBatchMode && SceneManager.sceneCount == 1 && string.IsNullOrEmpty(previous.path);
            if (!bootstrap && string.IsNullOrEmpty(previous.path))
                throw new InvalidOperationException("Simpan scene tanpa nama atau buka scene tersimpan sebelum membangun Tahap 3. Tidak ada scene yang ditimpa.");
            var work = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, bootstrap ? NewSceneMode.Single : NewSceneMode.Additive);
            try
            {
                // NewScene(Single) already made its scene active; SetActiveScene may return false for that no-op.
                if (SceneManager.GetActiveScene() != work) SceneManager.SetActiveScene(work);
                if (SceneManager.GetActiveScene() != work)
                    throw new InvalidOperationException($"Studio not active: wanted {work.handle} (loaded={work.isLoaded}), got {SceneManager.GetActiveScene().handle}");
                var root = new GameObject(Name);
                var model = (GameObject)PrefabUtility.InstantiatePrefab(geometry, work);
                model.transform.SetParent(root.transform, false);
                var forward = Named(model, "Idler_L").position - Named(model, "Sprocket_L").position;
                if (Mathf.Abs(forward.y) > .003f || Mathf.Abs(forward.magnitude - 3.275f) > .003f)
                    throw new InvalidDataException("Unexpected track datums or FBX units: " + forward);
                float yaw = Vector3.SignedAngle(forward, Vector3.back, Vector3.up);
                model.transform.rotation = Quaternion.AngleAxis(yaw, Vector3.up) * model.transform.rotation;
                if (Named(model, "Cab").position.x <= 0) throw new InvalidDataException("Operator-left cab must be at +X");
                PrefabUtility.RecordPrefabInstancePropertyModifications(model.transform);

                var eye = new GameObject("Kamera inspeksi Tahap 3").AddComponent<Camera>();
                eye.tag = "MainCamera";
                eye.clearFlags = CameraClearFlags.SolidColor;
                eye.backgroundColor = new Color(.23f, .28f, .31f);
                eye.gameObject.AddComponent<AudioListener>();
                var rig = eye.gameObject.AddComponent<PC200Stage3Inspection>();
                rig.SetTarget(root.transform); // Validate actual station hierarchy before writing either output.

                var prefab = PrefabUtility.SaveAsPrefabAsset(root, Prefab, out bool ok);
                if (!ok || !prefab) throw new IOException(Prefab);
                StampOutput(Prefab);
                Object.DestroyImmediate(root);
                var specimen = (GameObject)PrefabUtility.InstantiatePrefab(prefab, work);
                rig.SetTarget(specimen.transform); // Serialize links/rest poses to the saved prefab instance, not the temporary model.

                Directional("Lampu utama", new Vector3(.5f, -1, .65f), 2.0f, new Color(1f, .94f, .84f), true);
                Directional("Pantulan bawah", new Vector3(.45f, 1, -.22f), .85f, new Color(.85f, .92f, 1f), false);
                var detail = new GameObject("Lampu inspeksi").AddComponent<Light>();
                detail.transform.SetParent(eye.transform, false);
                detail.type = LightType.Point; detail.range = 2.1f; detail.intensity = 1.0f; detail.shadows = LightShadows.None;
                RenderSettings.ambientMode = AmbientMode.Trilight;
                RenderSettings.ambientSkyColor = new Color(.72f, .76f, .80f);
                RenderSettings.ambientEquatorColor = new Color(.52f, .55f, .58f);
                RenderSettings.ambientGroundColor = new Color(.42f, .45f, .47f);
                if (!EditorSceneManager.SaveScene(work, Studio)) throw new IOException(Studio);
                StampOutput(Studio);
            }
            finally
            {
                if (!bootstrap)
                {
                    if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
                    EditorSceneManager.CloseScene(work, true);
                }
            }
            Debug.Log($"[PC200 Tahap 3] {Prefab} (closed); {Studio} (top view). No workshop or stage 2 assets rebuilt.");
        }

        static GameObject ImportModel()
        {
            if (!File.Exists(Geometry)) throw new FileNotFoundException("Export the complete closed stage 3 FBX first", Geometry);
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.ImportAsset(Folder, ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(Geometry, ImportAssetOptions.ForceSynchronousImport);
            var imp = AssetImporter.GetAtPath(Geometry) as ModelImporter;
            if (!imp) throw new InvalidDataException("Not an FBX ModelImporter: " + Geometry);
            imp.globalScale = 1; imp.useFileScale = true; imp.bakeAxisConversion = true; imp.isReadable = true;
            imp.importAnimation = false; imp.importCameras = false; imp.importLights = false; imp.preserveHierarchy = true;
            imp.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            imp.materialLocation = ModelImporterMaterialLocation.InPrefab;
            var palette = JsonUtility.FromJson<Palette>(File.ReadAllText(Art + "/PaintPalette.json"));
            var materials = palette.swatches.ToDictionary(s => s.name, s => AssetDatabase.LoadAssetAtPath<Material>(Art + "/Materials/" + s.name + ".mat"));
            foreach (var item in materials) if (!item.Value) throw new FileNotFoundException("Missing existing palette material: " + item.Key);
            foreach (var id in imp.GetExternalObjectMap().Keys.Where(id => id.type == typeof(Material)).ToArray()) imp.RemoveRemap(id);
            foreach (var pair in materials) imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), pair.Key), pair.Value);
            imp.SaveAndReimport(); // Only this new model's importer changes. Never edit any .mat.
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(Geometry);
            if (!model) throw new InvalidDataException("Could not load " + Geometry);
            foreach (var r in model.GetComponentsInChildren<MeshRenderer>(true))
                foreach (var m in r.sharedMaterials)
                    if (!m || !materials.TryGetValue(m.name, out var approved) || m != approved)
                        throw new InvalidDataException($"{r.name}: FBX material is not remapped to the accepted palette: {(m ? m.name : "<null>")}");
            foreach (var name in new[] { "Bay_R_FuelPump", "Bay_L_Rear_Radiator", "Bay_L_Front_Air", "S3_01_SwingMachinery", "S3_02_ControlValve", "S3_SwingFillerNeck", "S3_SwingFillerCap", "S3_EngineOilDrain", "S3_SwingOilDrain", "S3_DrainAccessCover", "S3_FuelLever", "S3_BreatherYellow", "S3_BreatherSilver" })
                if (!Named(model, name).GetComponentsInChildren<MeshFilter>(true).Any(m => m.sharedMesh && m.sharedMesh.vertexCount > 0))
                    throw new InvalidDataException("No geometry in required assembly: " + name);
            return model;
        }

        static Transform Named(GameObject root, string name)
        {
            var matches = root.GetComponentsInChildren<Transform>(true).Where(t => t.name == name).ToArray();
            if (matches.Length != 1) throw new InvalidDataException($"{Geometry}: expected one {name}, found {matches.Length}");
            return matches[0];
        }

        static void Directional(string name, Vector3 rays, float strength, Color color, bool shadows)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.type = LightType.Directional; light.transform.rotation = Quaternion.LookRotation(rays);
            light.intensity = strength; light.color = color; light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        }

        // Recognize only our own unedited outputs, even when another scene happens to use the same filename.
        static string Stamp(string path)
        {
            using var sha = SHA256.Create();
            var yaml = Encoding.UTF8.GetBytes(File.ReadAllText(path).Replace("\r\n", "\n"));
            return "PC200Stage3:v1:" + Convert.ToBase64String(sha.ComputeHash(yaml));
        }
        static void GuardOutput(string path)
        {
            if (File.Exists(path) && AssetImporter.GetAtPath(path)?.userData != Stamp(path))
                throw new IOException("Refusing to overwrite an unrecognized or edited asset. Move it aside first: " + path);
        }
        static void StampOutput(string path)
        {
            var importer = AssetImporter.GetAtPath(path);
            if (!importer) throw new IOException("Missing importer for generated file: " + path);
            importer.userData = Stamp(path);
            AssetDatabase.WriteImportSettingsIfDirty(path);
        }
    }
}
