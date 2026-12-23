using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quest.EditorTools
{
    /// <summary>Creates the scenes and settings the first time the project opens, and builds the Android app.</summary>
    [InitializeOnLoad]
    public static class QuestSetup
    {
        const string LabPath = "Assets/Quest/Lab.unity", CrashPath = "Assets/Quest/Momentum.unity", PanelPath = "Assets/Quest/Resources/Quest/Panel.asset",
            ThemePath = "Assets/Quest/Resources/Quest/Theme.tss", ApkPath = "Builds/SKYLearnIQ-Quest.apk";

        static QuestSetup() => EditorApplication.delayCall += () =>
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode && !(File.Exists(LabPath) && File.Exists(CrashPath))) SetUp();
        };

        [MenuItem("SKYLearnIQ Quest/Set up project")]
        public static void SetUp()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            AssetDatabase.Refresh();

            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelPath);
            if (!panel)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panel, PanelPath);
            }
            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            EditorUtility.SetDirty(panel);

            PlayerSettings.companyName = "SKYLearn-Innovation";
            PlayerSettings.productName = "SKYLearnIQ Quest";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "org.skylearn.iq.quest");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;

            // Touch and mouse use Unity's built-in input, which needs no extra package.
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            var input = settings.FindProperty("activeInputHandler");
            if (input != null && input.intValue == 1)
            {
                input.intValue = 0;
                settings.ApplyModifiedProperties();
                Debug.LogWarning("Close and reopen Unity once, so that buttons respond.");
            }

            if (!File.Exists(CrashPath)) MakeScene<MomentumGame>(CrashPath, "Momentum game");
            if (!File.Exists(LabPath)) MakeScene<LabGame>(LabPath, "Virtual lab");
            else EditorSceneManager.OpenScene(LabPath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(LabPath, true), new EditorBuildSettingsScene(CrashPath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("SKYLearnIQ Quest is ready. Press Play.");
        }

        static void MakeScene<T>(string path, string name) where T : Component
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject(name).AddComponent<T>();
            EditorSceneManager.SaveScene(scene, path);
        }

        [MenuItem("SKYLearnIQ Quest/Build Android app")]
        public static void BuildAndroid()
        {
            if (!File.Exists(LabPath) || !File.Exists(CrashPath) || !File.Exists(PanelPath)) SetUp();
            Directory.CreateDirectory(Path.GetDirectoryName(ApkPath));
            var report = BuildPipeline.BuildPlayer(new[] { LabPath, CrashPath }, ApkPath, BuildTarget.Android, BuildOptions.None);
            bool ok = report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded;
            if (ok) { Debug.Log("Built " + Path.GetFullPath(ApkPath)); EditorUtility.RevealInFinder(ApkPath); }
            else Debug.LogError("The Android build failed. The first red error above says why.");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }
    }

    /// <summary>Import settings for the Blender models, so nobody has to set them by hand.</summary>
    public class QuestModels : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            if (!assetPath.Contains("Quest/Models/")) return;
            var importer = (ModelImporter)assetImporter;
            importer.importAnimation = importer.importCameras = importer.importLights = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importBlendShapes = true;
            importer.preserveHierarchy = true;      // keeps the AxisX marker
            importer.isReadable = false;
        }
    }
}
