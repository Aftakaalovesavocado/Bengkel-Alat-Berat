using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BengkelAlatBerat.Content;
using BengkelAlatBerat.Interaction;
using BengkelAlatBerat.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace BengkelAlatBerat.Tests
{
    /// <summary>
    /// Smoke test scene hasil generator: wiring nyata di Play Mode.
    /// Prasyarat: Workshop.unity sudah dibuat oleh menu
    /// Tools > Bengkel Alat Berat > Build Full Workshop Scene dan masuk Build Settings.
    /// </summary>
    public sealed class SceneSmokeTests
    {
        [UnityTest]
        public IEnumerator Workshop_Scene_Wiring_End_To_End()
        {
            var op = SceneManager.LoadSceneAsync("Workshop", LoadSceneMode.Single);
            Assert.IsNotNull(op, "Workshop.unity belum ada di Build Settings — jalankan 'Build Full Workshop Scene' dulu.");
            while (!op.isDone) yield return null;

            yield return null; // beri kesempatan Awake/Start jalan

            // Quest DIPENDING (v7): bridge ada & daftar task terisi, tapi TIDAK
            // boleh auto-start — Validator tetap null sampai task dimulai eksplisit.
            var bridge = Object.FindFirstObjectByType<TaskRuntimeBridge>();
            Assert.IsNotNull(bridge, "TaskRuntimeBridge tidak ada di scene.");
            Assert.IsNull(bridge.Validator, "Quest harus dipending — bridge tidak boleh auto-start task.");
            Assert.IsTrue(bridge.AvailableTasks.Count >= 3, "Task asset kurang dari 3.");

            // Setiap TargetName SOP harus jadi objek interaktif nyata di scene
            var boundNames = new HashSet<string>(
                Object.FindObjectsByType<Interactable>(FindObjectsSortMode.None)
                    .Select(i => i.BoundTargetName));

            var allSteps = new[]
            {
                ProcedureCatalog.FuelPreFilterSteps(),
                ProcedureCatalog.MainFuelFilterSteps(),
                ProcedureCatalog.OilFilterSteps(),
            }.SelectMany(c => c);

            var missing = allSteps
                .Where(s => !boundNames.Contains(s.TargetName))
                .Select(s => s.StepId + "->" + s.TargetName)
                .ToList();
            Assert.IsEmpty(missing, "Objek hilang dari scene: " + string.Join("; ", missing));

            // Instruktur/sistem memulai task secara EKSPLISIT, lalu SOP jalan penuh
            bridge.StartTask(bridge.AvailableTasks.First(t => t.TaskId == "TaskDef_MainFuelFilter"));
            Assert.IsNotNull(bridge.Validator, "StartTask eksplisit gagal membuat validator.");

            foreach (var step in ProcedureCatalog.MainFuelFilterSteps())
            {
                var name = step.Action == TaskAction.SelectPart ? step.EffectiveCorrectPart : step.TargetName;
                bridge.Submit(step.Action, name);
                Assert.IsTrue(bridge.Validator.Log.Count > 0 || bridge.Validator.CompletedSteps > 0,
                    "Langkah " + step.StepId + " tidak tercatat");
            }
            Assert.IsTrue(bridge.Validator.IsFinished, "Main Fuel Filter selesai lewat bridge?");
        }
    }
}
