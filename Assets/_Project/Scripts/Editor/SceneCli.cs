using UnityEditor;

namespace BengkelAlatBerat.EditorTools
{
    /// <summary>Entry point untuk build headless: Unity -batchmode -executeMethod ...SceneCli.GenerateScene</summary>
    public static class SceneCli
    {
        public static void GenerateScene()
        {
            BlockoutSceneGenerator.BuildFullScene();
        }

        /// <summary>Generate scene lalu dump geometri ke JSON untuk verifikasi visual eksternal.</summary>
        public static void GenerateAndDump()
        {
            GenerateScene();
            GeometryDumper.DumpActiveScene();
        }
    }
}
