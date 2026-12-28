using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Statek.Editor
{
    public static class StatekModule1Setup
    {
        const string ScenePath = StatekModule1SceneBuilder.ScenePath;

        [MenuItem("Statek/Setup Module 1 Test Scene")]
        public static void SetupFromMenu()
        {
            BuildAll();
            EditorUtility.DisplayDialog("Statek", "Module 1 test scene, player prefab, and animator are ready.", "OK");
        }

        public static void BuildFromCommandLine()
        {
            BuildAll();
        }

        static void BuildAll()
        {
            EnsureFolders();
            ConfigurePlayerModel();
            RuntimeAnimatorController controller = StatekModule1AnimatorBuilder.Build();
            GameObject prefab = StatekModule1PrefabBuilder.Build(controller);
            StatekModule1SceneBuilder.Build(prefab);
            SetBuildScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(ScenePath);
            Debug.Log("Statek Module 1 setup complete.");
        }

        static void EnsureFolders()
        {
            CreateFolder("Assets", "Scripts");
            CreateFolder("Assets/Scripts", "Player");
            CreateFolder("Assets", "Editor");
            CreateFolder("Assets", "Animations");
            CreateFolder("Assets", "Prefabs");
            CreateFolder("Assets", "Scenes");
            CreateFolder("Assets", "Materials");
            CreateFolder("Assets/Materials", "Module1");
        }

        static void CreateFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name))
                AssetDatabase.CreateFolder(parent, name);
        }

        static void ConfigurePlayerModel()
        {
            const string path = "Assets/Art/Player/manos.fbx";
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null)
            {
                Debug.LogError("Could not load ModelImporter for manos.fbx");
                return;
            }

            bool dirty = false;
            if (importer.animationType != ModelImporterAnimationType.Human)
            {
                importer.animationType = ModelImporterAnimationType.Human;
                dirty = true;
            }

            if (importer.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel)
            {
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                dirty = true;
            }

            if (dirty)
                importer.SaveAndReimport();
        }

        static void SetBuildScene()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            foreach (EditorBuildSettingsScene scene in scenes)
            {
                if (scene.path != ScenePath)
                    list.Add(scene);
            }

            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
