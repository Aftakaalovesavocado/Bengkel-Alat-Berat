using System.IO;
using System.Linq;
using UnityEngine;

namespace BengkelAlatBerat.EditorTools
{
    /// <summary>Ekspor seluruh box/cylinder scene aktif ke JSON (untuk preview render eksternal).</summary>
    public static class GeometryDumper
    {
        public static void DumpActiveScene()
        {
            var path = Path.Combine(EnvironmentGetTemp(), "bengkel-geometry.json");
            var list = new System.Collections.Generic.List<GeoEntry>();

            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (r.gameObject.GetComponentInParent<Canvas>() != null) continue;
                var t = r.transform;
                list.Add(new GeoEntry
                {
                    name = r.name,
                    type = t.GetComponentInChildren<MeshFilter>()?.sharedMesh?.name ?? "?",
                    px = t.position.x, py = t.position.y, pz = t.position.z,
                    // ROTASI DUNIA (bukan lokal) — pelajaran v2: rotasi lokal menyesatkan
                    // verifikasi untuk objek yang parent-nya dirotasi.
                    qx = t.rotation.x, qy = t.rotation.y, qz = t.rotation.z, qw = t.rotation.w,
                    sx = t.lossyScale.x, sy = t.lossyScale.y, sz = t.lossyScale.z,
                });
            }

            var json = JsonUtility.ToJson(new GeoList { entries = list });
            File.WriteAllText(path, json);
            Debug.Log($"[Bengkel] {list.Count} objek ter-dump ke {path}");
        }

        private static string EnvironmentGetTemp() => System.Environment.GetEnvironmentVariable("TEMP") ?? "C:/Temp";

        [System.Serializable]
        private class GeoEntry
        {
            public string name, type;
            public float px, py, pz, qx, qy, qz, qw, sx, sy, sz;
        }

        [System.Serializable]
        private class GeoList { public System.Collections.Generic.List<GeoEntry> entries; }
    }
}
