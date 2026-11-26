using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BengkelAlatBerat.EditorTools
{
    /// <summary>
    /// Membuat & mengaktifkan URP Pipeline Asset (renderer + assign ke Graphics & Quality settings).
    /// Memperbaiki magenta (shader gagal render) ketika project jalan di Built-in pipeline.
    /// </summary>
    public static class SetupUrp
    {
        [MenuItem("Tools/Bengkel Alat Berat/Setup URP Pipeline", priority = 10)]
        public static void RunFromMenu()
        {
            Run();
        }

        public static void Run()
        {
            if (GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset)
            {
                Debug.Log("[Bengkel] URP sudah aktif — tidak ada yang perlu diubah.");
                return;
            }

            EnsureFolder("Assets/Settings");

            // 1) Renderer data
            var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(rendererData, "Assets/Settings/PC_Renderer.asset");

            // 2) URP pipeline asset + daftarkan renderer
            var urp = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
            AssetDatabase.CreateAsset(urp, "Assets/Settings/PC_RPAsset.asset");

            var soUrp = new SerializedObject(urp);
            var list = soUrp.FindProperty("m_RendererDataList");
            list.InsertArrayElementAtIndex(0);
            list.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
            soUrp.FindProperty("m_DefaultRendererIndex").intValue = 0;
            soUrp.ApplyModifiedPropertiesWithoutUndo();

            urp.shadowDistance = 60f;
            urp.msaaSampleCount = 4;

            // 3) Aktifkan di Graphics Settings
            GraphicsSettings.defaultRenderPipeline = urp;

            // 4) Aktifkan di SEMUA level kualitas
            var qsAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset");
            if (qsAsset != null && qsAsset.Length > 0)
            {
                var qs = new SerializedObject(qsAsset[0]);
                var levels = qs.FindProperty("m_QualitySettings");
                for (int i = 0; i < levels.arraySize; i++)
                {
                    var el = levels.GetArrayElementAtIndex(i);
                    el.FindPropertyRelative("customRenderPipeline").objectReferenceValue = urp;
                }
                qs.ApplyModifiedPropertiesWithoutUndo();
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[Bengkel] URP Pipeline AKTIF (Assets/Settings/PC_RPAsset.asset). Magenta harusnya hilang sekarang.");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = System.IO.Path.GetDirectoryName(path)?.Replace('\\', '/');
            var leaf = System.IO.Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
