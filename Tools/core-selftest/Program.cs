using System;
using System.Collections.Generic;
using System.Linq;
using BengkelAlatBerat.Content;
using BengkelAlatBerat.Tasks;

namespace BengkelCoreSelftest
{
    /// <summary>
    /// SELF-TEST TANPA UNITY untuk step engine + katalog SOP Tahap 1.
    /// Meniru PlayMode test yang akan dipasang di Unity Test Framework.
    /// Exit code != 0 berarti ADA MASALAH.
    /// </summary>
    internal static class Program
    {
        private static int _passed;
        private static int _failed;

        private static void Main()
        {
            Console.WriteLine("=== BENGKEL ALAT BERAT — CORE SELF-TEST ===\n");

            // ---------- Kontrak nama data <-> scene ----------
            var sceneNames = SceneContract.InteractableNamesSet();
            Check("Semua TargetName SOP ada di scene blockout", () =>
            {
                var missing = new List<string>();
                foreach (var def in AllSteps())
                {
                    if (!sceneNames.Contains(def.TargetName))
                        missing.Add(def.StepId + " -> '" + def.TargetName + "'");
                }
                return missing.Count == 0 ? null : "Hilang di scene: " + string.Join("; ", missing);
            });

            Check("Setiap langkah SelectPart punya minimal 1 decoy & decoy juga objek nyata", () =>
            {
                var problems = new List<string>();
                foreach (var def in AllSteps())
                {
                    if (def.Action != TaskAction.SelectPart) continue;
                    if (def.DecoyParts == null || def.DecoyParts.Count == 0)
                        problems.Add(def.StepId + " tanpa decoy");
                    foreach (var d in def.DecoyParts)
                        if (!sceneNames.Contains(d))
                            problems.Add(def.StepId + " decoy tidak ada di scene: " + d);
                }
                return problems.Count == 0 ? null : string.Join("; ", problems);
            });

            Check("StepId unik per prosedur & format ID konsisten", () =>
            {
                var problems = new List<string>();
                foreach (var steps in Catalogs())
                {
                    var ids = steps.Select(s => s.StepId).ToList();
                    if (ids.Count != ids.Distinct(StringComparer.OrdinalIgnoreCase).Count())
                        problems.Add("duplikat StepId di " + ids.First().Substring(0, 2));
                    if (ids.Where((id, i) => !id.StartsWith(ids.First().Substring(0, 2), StringComparison.Ordinal)).Any())
                        problems.Add("prefix StepId tak konsisten");
                }
                return problems.Count == 0 ? null : string.Join("; ", problems);
            });

            // ---------- Jalur benar tiap prosedur ----------
            RunHappyPath("Fuel Pre-Filter", ProcedureCatalog.FuelPreFilterSteps());
            RunHappyPath("Main Fuel Filter", ProcedureCatalog.MainFuelFilterSteps());
            RunHappyPath("Oil Filter", ProcedureCatalog.OilFilterSteps());

            // ---------- Skip-step / salah urutan ----------
            RunSkipTests();

            // ---------- Pilih part salah ----------
            RunWrongPartTest();

            Console.WriteLine($"\n=== HASIL: {_passed} PASS, {_failed} FAIL ===");
            Environment.Exit(_failed == 0 ? 0 : 1);
        }

        // ------------------------------------------------------------------
        private static IEnumerable<IEnumerable<StepSpec>> Catalogs()
        {
            yield return ProcedureCatalog.FuelPreFilterSteps();
            yield return ProcedureCatalog.MainFuelFilterSteps();
            yield return ProcedureCatalog.OilFilterSteps();
        }

        private static IEnumerable<StepSpec> AllSteps() => Catalogs().SelectMany(c => c);

        private static void RunHappyPath(string label, IEnumerable<StepSpec> stepsData)
        {
            var list = stepsData.ToList();
            var v = new TaskValidator("Selftest." + label.Replace(" ", ""), list);

            for (int i = 0; i < list.Count; i++)
            {
                var step = list[i];
                string submitName = step.Action == TaskAction.SelectPart
                    ? step.EffectiveCorrectPart
                    : step.TargetName;

                if (v.IsAwaitingPartChoice && !v.IsCorrectChoice(submitName))
                {
                    Fail(label + " langkah " + i, "pilihan benar tidak terdeteksi");
                    return;
                }

                var r = v.Submit(step.Action, submitName);
                if (!r.Accepted)
                {
                    Fail(label + " langkah " + i + " (" + step.StepId + ")", "DITOLAK padahal jalur benar: " + r.Message);
                    return;
                }
            }

            if (!v.IsFinished) { Fail(label, "habis dieksekusi penuh tapi belum Completed"); return; }
            Pass(label + ": jalur benar end-to-end (" + v.CompletedSteps + "/" + v.TotalSteps + ")");
        }

        private static void RunSkipTests()
        {
            // Kasus A: main fuel filter — langsung lepas filter lama sebelum safety gate
            var v = new TaskValidator("Selftest.SkipA", ProcedureCatalog.MainFuelFilterSteps());
            var r = v.Submit(TaskAction.UnscrewOld, "Engine_MainFilter");
            if (r.Accepted || v.CompletedSteps != 0)
            { Fail("SkipA (lepas filter sebelum mesin dimatikan)", "keburu diterima!"); }
            else if (!r.Message.Contains("MF-01"))
            { Fail("SkipA", "pesan tidak mengarahkan ke langkah aktif: " + r.Message); }
            else Pass("SkipA ditolak dengan arahan ke MF-01");

            // Kasus B: oil filter — lompat ke pasang filter baru
            var v2 = new TaskValidator("Selftest.SkipB", ProcedureCatalog.OilFilterSteps());
            var r2 = v2.Submit(TaskAction.InstallNew, "Engine_OilFilter");
            if (r2.Accepted || v2.CompletedSteps != 0)
            { Fail("SkipB (pasang filter sebelum semua awal)", "keburu diterima!"); }
            else Pass("SkipB ditolak, state tetap bersih (0 langkah)");

            // Kasus C: pre-filter — urutan dibalik (valve dibuka sebelum sensor dilepas)
            var v3 = new TaskValidator("Selftest.SkipC", ProcedureCatalog.FuelPreFilterSteps());
            var r3 = v3.Submit(TaskAction.OpenDrainValve, "PreFilter_DrainValve"); // harusnya masih PF-01 EngineOff
            if (r3.Accepted) { Fail("SkipC", "valve dibuka tanpa safety gate diterima"); }
            else
            {
                // setelah ditolak, jalur benar harus tetap bisa dilanjutkan (tidak fail permanen)
                var ok = true;
                foreach (var s in ProcedureCatalog.FuelPreFilterSteps())
                {
                    var rr = v3.Submit(s.Action, s.Action == TaskAction.SelectPart ? s.EffectiveCorrectPart : s.TargetName);
                    if (!rr.Accepted) { ok = false; break; }
                }
                if (ok && v3.IsFinished) Pass("SkipC ditolak lalu jalur benar bisa dilanjut sampai tuntas");
                else Fail("SkipC recovery", "setelah penolakan, task tidak bisa diselesaikan — fail permanen?");
            }
        }

        private static void RunWrongPartTest()
        {
            var v = new TaskValidator("Selftest.WrongPart", ProcedureCatalog.MainFuelFilterSteps());
            // Majukan sampai langkah SelectPart (MF-04)
            for (int i = 0; i < 3; i++)
            {
                var s = ProcedureCatalog.MainFuelFilterSteps().ElementAt(i);
                v.Submit(s.Action, s.TargetName);
            }
            var wrong = v.Submit(TaskAction.SelectPart, "NewFilter_DecoyA");
            if (wrong.Accepted) { Fail("WrongPart", "decoy A diterima!"); return; }
            if (v.CurrentIndex != 3) { Fail("WrongPart", "index bergeser saat pilihan salah"); return; }

            var right = v.Submit(TaskAction.SelectPart, "NewFilter_MainFuel");
            if (!right.Accepted) { Fail("WrongPart", "part benar ditolak setelah salah: " + right.Message); return; }
            Pass("Pilih part: decoy ditolak dengan pesan, part benar lanjut normal");
        }

        // ------------------------------------------------------------------
        private static void Check(string name, Func<string> body)
        {
            var problem = body();
            if (problem == null) Pass(name);
            else Fail(name, problem);
        }

        private static void Pass(string name)
        {
            _passed++;
            Console.WriteLine("  [PASS] " + name);
        }

        private static void Fail(string name, string why)
        {
            _failed++;
            Console.WriteLine("  [FAIL] " + name + " — " + why);
        }
    }
}
