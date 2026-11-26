# MANIFEST

- File: **137**
- Ukuran total: **3.13 MB**

## Yang sengaja TIDAK disertakan

| Item | Alasan |
|---|---|
| `Library/`, `Temp/`, `Logs/`, `UserSettings/` | artefak Unity, dibuat ulang saat proyek dibuka |
| `*.csproj`, `*.sln` | di-generate Unity, sudah di `.gitignore` |
| `*.log` (generate-scene, import-batch, test-*) | dump konsol berisi path mesin lokal |
| `Object.asset` cache | dibuat ulang otomatis |

## Catatan sanitasi

- File teks yang diubah isinya: **3**
- Penggantian: path home user -> `%USERPROFILE%`, root proyek -> `<PROJECT_ROOT>`,
  interpreter Python -> `python`, LocalLow -> `%LOCALAPPDATA%\\LocalLow`.
- Hasil uji XML ikut disanitasi (path di dalam atribut `<test-run>`), isi hasil tidak diubah.

## Daftar file

| File | Bytes |
|---|---|
| `.gitattributes` | 908 |
| `.gitignore` | 638 |
| `.vsconfig` | 96 |
| `Assets/DefaultVolumeProfile.asset` | 497 |
| `Assets/DefaultVolumeProfile.asset.meta` | 189 |
| `Assets/Settings.meta` | 172 |
| `Assets/Settings/PC_RPAsset.asset` | 4,595 |
| `Assets/Settings/PC_RPAsset.asset.meta` | 189 |
| `Assets/Settings/PC_Renderer.asset` | 1,860 |
| `Assets/Settings/PC_Renderer.asset.meta` | 189 |
| `Assets/UniversalRenderPipelineGlobalSettings.asset` | 25,441 |
| `Assets/UniversalRenderPipelineGlobalSettings.asset.meta` | 189 |
| `Assets/_Project.meta` | 172 |
| `Assets/_Project/Art.meta` | 172 |
| `Assets/_Project/Art/Decals.meta` | 172 |
| `Assets/_Project/Art/Decals/decal_komatsu.png` | 12,337 |
| `Assets/_Project/Art/Decals/decal_komatsu.png.meta` | 2,652 |
| `Assets/_Project/Art/Decals/decal_pc200.png` | 14,218 |
| `Assets/_Project/Art/Decals/decal_pc200.png.meta` | 2,652 |
| `Assets/_Project/Data.meta` | 172 |
| `Assets/_Project/Data/Tasks.meta` | 172 |
| `Assets/_Project/Data/Tasks/TaskDef_FuelPreFilter.asset` | 3,096 |
| `Assets/_Project/Data/Tasks/TaskDef_FuelPreFilter.asset.meta` | 189 |
| `Assets/_Project/Data/Tasks/TaskDef_MainFuelFilter.asset` | 2,695 |
| `Assets/_Project/Data/Tasks/TaskDef_MainFuelFilter.asset.meta` | 189 |
| `Assets/_Project/Data/Tasks/TaskDef_OilFilter.asset` | 3,814 |
| `Assets/_Project/Data/Tasks/TaskDef_OilFilter.asset.meta` | 189 |
| `Assets/_Project/Scenes.meta` | 172 |
| `Assets/_Project/Scenes/Workshop.unity` | 2,685,941 |
| `Assets/_Project/Scenes/Workshop.unity.meta` | 155 |
| `Assets/_Project/Scripts.meta` | 172 |
| `Assets/_Project/Scripts/BengkelAlatBerat.Runtime.asmdef` | 224 |
| `Assets/_Project/Scripts/BengkelAlatBerat.Runtime.asmdef.meta` | 166 |
| `Assets/_Project/Scripts/Content.meta` | 172 |
| `Assets/_Project/Scripts/Content/ProcedureCatalog.cs` | 5,736 |
| `Assets/_Project/Scripts/Content/ProcedureCatalog.cs.meta` | 59 |
| `Assets/_Project/Scripts/Content/SceneContract.cs` | 1,674 |
| `Assets/_Project/Scripts/Content/SceneContract.cs.meta` | 59 |
| `Assets/_Project/Scripts/Editor.meta` | 172 |
| `Assets/_Project/Scripts/Editor/BengkelAlatBerat.EditorTools.asmdef` | 345 |
| `Assets/_Project/Scripts/Editor/BengkelAlatBerat.EditorTools.asmdef.meta` | 166 |
| `Assets/_Project/Scripts/Editor/BlockoutSceneGenerator.cs` | 90,644 |
| `Assets/_Project/Scripts/Editor/BlockoutSceneGenerator.cs.meta` | 59 |
| `Assets/_Project/Scripts/Editor/GeometryDumper.cs` | 1,966 |
| `Assets/_Project/Scripts/Editor/GeometryDumper.cs.meta` | 59 |
| `Assets/_Project/Scripts/Editor/SceneCli.cs` | 592 |
| `Assets/_Project/Scripts/Editor/SceneCli.cs.meta` | 59 |
| `Assets/_Project/Scripts/Editor/SetupUrp.cs` | 3,187 |
| `Assets/_Project/Scripts/Editor/SetupUrp.cs.meta` | 59 |
| `Assets/_Project/Scripts/Interaction.meta` | 172 |
| `Assets/_Project/Scripts/Interaction/EngineSwitchController.cs` | 4,274 |
| `Assets/_Project/Scripts/Interaction/EngineSwitchController.cs.meta` | 59 |
| `Assets/_Project/Scripts/Interaction/HookedCoverController.cs` | 1,520 |
| `Assets/_Project/Scripts/Interaction/HookedCoverController.cs.meta` | 59 |
| `Assets/_Project/Scripts/Interaction/Interactable.cs` | 4,761 |
| `Assets/_Project/Scripts/Interaction/Interactable.cs.meta` | 59 |
| `Assets/_Project/Scripts/Interaction/InteractionSystem.cs` | 2,571 |
| `Assets/_Project/Scripts/Interaction/InteractionSystem.cs.meta` | 59 |
| `Assets/_Project/Scripts/Interaction/SimpleHingedDoor.cs` | 1,665 |
| `Assets/_Project/Scripts/Interaction/SimpleHingedDoor.cs.meta` | 59 |
| `Assets/_Project/Scripts/Player.meta` | 172 |
| `Assets/_Project/Scripts/Player/FirstPersonPlayer.cs` | 4,146 |
| `Assets/_Project/Scripts/Player/FirstPersonPlayer.cs.meta` | 59 |
| `Assets/_Project/Scripts/Tasks.meta` | 172 |
| `Assets/_Project/Scripts/Tasks/BengkelAlatBerat.Tasks.asmdef` | 156 |
| `Assets/_Project/Scripts/Tasks/BengkelAlatBerat.Tasks.asmdef.meta` | 166 |
| `Assets/_Project/Scripts/Tasks/StepSpec.cs` | 2,218 |
| `Assets/_Project/Scripts/Tasks/StepSpec.cs.meta` | 59 |
| `Assets/_Project/Scripts/Tasks/TaskAction.cs` | 761 |
| `Assets/_Project/Scripts/Tasks/TaskAction.cs.meta` | 59 |
| `Assets/_Project/Scripts/Tasks/TaskDefinition.cs` | 856 |
| `Assets/_Project/Scripts/Tasks/TaskDefinition.cs.meta` | 59 |
| `Assets/_Project/Scripts/Tasks/TaskRuntimeBridge.cs` | 5,041 |
| `Assets/_Project/Scripts/Tasks/TaskRuntimeBridge.cs.meta` | 59 |
| `Assets/_Project/Scripts/Tasks/TaskValidationResult.cs` | 929 |
| `Assets/_Project/Scripts/Tasks/TaskValidationResult.cs.meta` | 59 |
| `Assets/_Project/Scripts/Tasks/TaskValidator.cs` | 7,215 |
| `Assets/_Project/Scripts/Tasks/TaskValidator.cs.meta` | 59 |
| `Assets/_Project/Scripts/Tasks/TaskVocab.cs` | 2,364 |
| `Assets/_Project/Scripts/Tasks/TaskVocab.cs.meta` | 59 |
| `Assets/_Project/Scripts/UI.meta` | 172 |
| `Assets/_Project/Scripts/UI/CrosshairUI.cs` | 752 |
| `Assets/_Project/Scripts/UI/CrosshairUI.cs.meta` | 59 |
| `Assets/_Project/Scripts/UI/HudController.cs` | 4,796 |
| `Assets/_Project/Scripts/UI/HudController.cs.meta` | 59 |
| `Assets/_Project/Tests.meta` | 172 |
| `Assets/_Project/Tests/EditMode.meta` | 172 |
| `Assets/_Project/Tests/EditMode/BengkelAlatBerat.Tests.EditMode.asmdef` | 326 |
| `Assets/_Project/Tests/EditMode/BengkelAlatBerat.Tests.EditMode.asmdef.meta` | 166 |
| `Assets/_Project/Tests/EditMode/TaskEngineTests.cs` | 5,522 |
| `Assets/_Project/Tests/EditMode/TaskEngineTests.cs.meta` | 59 |
| `Assets/_Project/Tests/PlayMode.meta` | 172 |
| `Assets/_Project/Tests/PlayMode/BengkelAlatBerat.Tests.PlayMode.asmdef` | 374 |
| `Assets/_Project/Tests/PlayMode/BengkelAlatBerat.Tests.PlayMode.asmdef.meta` | 166 |
| `Assets/_Project/Tests/PlayMode/SceneSmokeTests.cs` | 3,188 |
| `Assets/_Project/Tests/PlayMode/SceneSmokeTests.cs.meta` | 59 |
| `Packages/manifest.json` | 390 |
| `Packages/packages-lock.json` | 6,966 |
| `ProjectSettings/AudioManager.asset` | 523 |
| `ProjectSettings/ClusterInputManager.asset` | 114 |
| `ProjectSettings/DynamicsManager.asset` | 1,574 |
| `ProjectSettings/EditorBuildSettings.asset` | 293 |
| `ProjectSettings/EditorSettings.asset` | 1,603 |
| `ProjectSettings/GraphicsSettings.asset` | 2,615 |
| `ProjectSettings/InputManager.asset` | 9,754 |
| `ProjectSettings/MemorySettings.asset` | 1,192 |
| `ProjectSettings/MultiplayerManager.asset` | 232 |
| `ProjectSettings/NavMeshAreas.asset` | 1,361 |
| `ProjectSettings/PackageManagerSettings.asset` | 1,132 |
| `ProjectSettings/Physics2DSettings.asset` | 1,862 |
| `ProjectSettings/PresetManager.asset` | 146 |
| `ProjectSettings/ProjectSettings.asset` | 20,571 |
| `ProjectSettings/ProjectVersion.txt` | 85 |
| `ProjectSettings/QualitySettings.asset` | 10,138 |
| `ProjectSettings/SceneTemplateSettings.json` | 3,535 |
| `ProjectSettings/ShaderGraphSettings.asset` | 633 |
| `ProjectSettings/TagManager.asset` | 411 |
| `ProjectSettings/TimeManager.asset` | 305 |
| `ProjectSettings/URPProjectSettings.asset` | 557 |
| `ProjectSettings/UnityConnectSettings.asset` | 1,063 |
| `ProjectSettings/VFXManager.asset` | 525 |
| `ProjectSettings/VersionControlSettings.asset` | 172 |
| `README.md` | 10,752 |
| `Tools/core-selftest/CoreSelftest.csproj` | 1,217 |
| `Tools/core-selftest/Program.cs` | 8,855 |
| `Tools/geometry-verify/README.md` | 2,874 |
| `Tools/geometry-verify/bucket_design.py` | 3,294 |
| `Tools/geometry-verify/compare_v12.py` | 4,792 |
| `Tools/geometry-verify/render_boom_zoom.py` | 4,627 |
| `Tools/geometry-verify/render_ortho2.py` | 7,516 |
| `Tools/geometry-verify/side_check.py` | 3,512 |
| `docs/CHANGELOG.md` | 5,791 |
| `docs/GDD_Tahap1.md` | 12,106 |
| `docs/test-results/editmode-results.xml` | 8,409 |
| `docs/test-results/playmode-results.xml` | 3,354 |
| `docs/v12-geometry.png` | 131,585 |
| `docs/v12-side-view.png` | 83,848 |
