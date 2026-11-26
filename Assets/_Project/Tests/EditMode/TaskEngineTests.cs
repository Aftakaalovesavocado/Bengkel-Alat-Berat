using System.Collections.Generic;
using System.Linq;
using BengkelAlatBerat.Content;
using BengkelAlatBerat.Tasks;
using NUnit.Framework;

namespace BengkelAlatBerat.Tests
{
    /// <summary>Test logika step engine + konsistensi konten SOP (tanpa Play Mode).</summary>
    public sealed class TaskEngineTests
    {
        private static IEnumerable<IEnumerable<StepSpec>> Catalogs()
        {
            yield return ProcedureCatalog.FuelPreFilterSteps();
            yield return ProcedureCatalog.MainFuelFilterSteps();
            yield return ProcedureCatalog.OilFilterSteps();
        }

        private static IEnumerable<StepSpec> AllSteps() => Catalogs().SelectMany(c => c);

        // ------------------------------------------------- kontrak konten

        [Test]
        public void Semua_TargetName_SOP_Ada_Di_Daftar_Kontrak_Scene()
        {
            var names = SceneContract.InteractableNamesSet();
            var missing = AllSteps()
                .Where(s => !names.Contains(s.TargetName))
                .Select(s => $"{s.StepId} -> '{s.TargetName}'")
                .ToList();
            Assert.IsEmpty(missing, "Hilang dari SceneContract: " + string.Join("; ", missing));
        }

        [Test]
        public void Setiap_SelectPart_Punya_Decoy_Yang_Juga_Objek_Nyata()
        {
            var names = SceneContract.InteractableNamesSet();
            foreach (var s in AllSteps())
            {
                if (s.Action != TaskAction.SelectPart) continue;
                Assert.IsNotEmpty(s.DecoyParts, s.StepId + " tanpa decoy");
                CollectionAssert.IsSubsetOf(s.DecoyParts, names, s.StepId + " punya decoy di luar scene");
                Assert.That(s.DecoyParts, Does.Not.Contain(s.CorrectPart));
            }
        }

        [Test]
        public void StepId_Unik_Dan_Berprefiks_Konsisten()
        {
            foreach (var steps in Catalogs())
            {
                var list = steps.ToList();
                var ids = list.Select(s => s.StepId).ToList();
                Assert.AreEqual(ids.Count, ids.Distinct().Count(), "StepId duplikat");
                var prefix = ids[0].Substring(0, 2);
                Assert.That(ids, Has.All.StartsWith(prefix), "Prefix StepId tidak konsisten");
            }
        }

        // ------------------------------------------------- jalur benar

        [Test]
        public void Jalur_Benar_End_To_End_PreFilter()
        {
            JalurBenar(ProcedureCatalog.FuelPreFilterSteps());
        }

        [Test]
        public void Jalur_Benar_End_To_End_MainFilter()
        {
            JalurBenar(ProcedureCatalog.MainFuelFilterSteps());
        }

        [Test]
        public void Jalur_Benar_End_To_End_OilFilter()
        {
            JalurBenar(ProcedureCatalog.OilFilterSteps());
        }

        private static void JalurBenar(IEnumerable<StepSpec> stepsData)
        {
            var list = stepsData.ToList();
            var v = new TaskValidator("Test", list);

            foreach (var step in list)
            {
                var name = step.Action == TaskAction.SelectPart ? step.EffectiveCorrectPart : step.TargetName;
                var r = v.Submit(step.Action, name);
                Assert.IsTrue(r.Accepted, $"Langkah {step.StepId} ditolak padahal jalur benar: {r.Message}");
            }

            Assert.IsTrue(v.IsFinished);
            Assert.AreEqual(list.Count, v.CompletedSteps);
        }

        // ------------------------------------------------- lompat langkah

        [Test]
        public void Lepas_Filter_Sebelum_Mesin_Mati_Ditolak_Dan_Mengarahkan()
        {
            var v = new TaskValidator("Test.SkipA", ProcedureCatalog.MainFuelFilterSteps());
            var r = v.Submit(TaskAction.UnscrewOld, "Engine_MainFilter");

            Assert.IsFalse(r.Accepted, "Skip safety gate harus ditolak");
            Assert.AreEqual(0, v.CompletedSteps, "State tidak boleh rusak");
            StringAssert.Contains("MF-01", r.Message, "Pesan harus mengarahkan ke langkah aktif");
        }

        [Test]
        public void Setelah_Ditolak_Jalur_Benar_Tetap_Bisa_Dilanjutkan()
        {
            var steps = ProcedureCatalog.FuelPreFilterSteps().ToList();
            var v = new TaskValidator("Test.Recover", steps);

            var wrong = v.Submit(TaskAction.OpenDrainValve, "PreFilter_DrainValve");
            Assert.IsFalse(wrong.Accepted);

            foreach (var step in steps)
            {
                var name = step.Action == TaskAction.SelectPart ? step.CorrectPart : step.TargetName;
                Assert.IsTrue(v.Submit(step.Action, name).Accepted, step.StepId);
            }
            Assert.IsTrue(v.IsFinished);
        }

        // ------------------------------------------------- pilih part

        [Test]
        public void Part_Decoy_Ditolak_Part_Benar_Diterima()
        {
            var steps = ProcedureCatalog.MainFuelFilterSteps().ToList();
            var v = new TaskValidator("Test.Part", steps);

            for (int i = 0; i < 3; i++) v.Submit(steps[i].Action, steps[i].TargetName);
            Assert.IsTrue(v.IsAwaitingPartChoice);

            var wrong = v.Submit(TaskAction.SelectPart, "NewFilter_DecoyA");
            Assert.IsFalse(wrong.Accepted);
            Assert.AreEqual(3, v.CurrentIndex, "Index tidak boleh bergeser saat salah pilih");

            var right = v.Submit(TaskAction.SelectPart, "NewFilter_MainFuel");
            Assert.IsTrue(right.Accepted);
        }
    }
}
