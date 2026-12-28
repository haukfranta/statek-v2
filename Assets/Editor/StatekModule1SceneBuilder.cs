using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Statek.Editor
{
    public static class StatekModule1SceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Module1_PlayerTest.unity";

        public static void Build(GameObject playerPrefab)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.035f, 0.032f, 0.04f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.02f, 0.018f, 0.022f);
            RenderSettings.fogDensity = 0.045f;
            RenderSettings.subtractiveShadowColor = new Color(0.08f, 0.07f, 0.09f);

            Material floor = Mat("Floor", new Color(0.16f, 0.13f, 0.1f), 0.18f);
            Material wall = Mat("Wall", new Color(0.22f, 0.2f, 0.18f), 0.12f);
            Material ceiling = Mat("Ceiling", new Color(0.12f, 0.11f, 0.1f), 0.08f);
            Material wood = Mat("Wood", new Color(0.28f, 0.18f, 0.1f), 0.22f);
            Material crate = Mat("Crate", new Color(0.32f, 0.22f, 0.12f), 0.2f);
            Material beam = Mat("Beam", new Color(0.18f, 0.12f, 0.08f), 0.16f);

            Box("Floor", new Vector3(0f, -0.1f, 0f), new Vector3(16f, 0.2f, 16f), floor);
            Box("Ceiling", new Vector3(0f, 3.1f, 0f), new Vector3(16f, 0.2f, 16f), ceiling);
            Box("Wall_North", new Vector3(0f, 1.5f, 8f), new Vector3(16f, 3.2f, 0.2f), wall);
            Box("Wall_South_L", new Vector3(-5.1f, 1.5f, -8f), new Vector3(5.8f, 3.2f, 0.2f), wall);
            Box("Wall_South_R", new Vector3(5.1f, 1.5f, -8f), new Vector3(5.8f, 3.2f, 0.2f), wall);
            Box("Wall_East", new Vector3(8f, 1.5f, 0f), new Vector3(0.2f, 3.2f, 16f), wall);
            Box("Wall_West", new Vector3(-8f, 1.5f, 0f), new Vector3(0.2f, 3.2f, 16f), wall);
            Box("DoorHeader", new Vector3(0f, 2.7f, -8f), new Vector3(4.4f, 0.8f, 0.22f), wall);
            Box("HallFloor", new Vector3(0f, -0.1f, -11f), new Vector3(4.4f, 0.2f, 6f), floor);
            Box("HallCeiling", new Vector3(0f, 3.1f, -11f), new Vector3(4.4f, 0.2f, 6f), ceiling);
            Box("HallLeft", new Vector3(-2.2f, 1.5f, -11f), new Vector3(0.2f, 3.2f, 6f), wall);
            Box("HallRight", new Vector3(2.2f, 1.5f, -11f), new Vector3(0.2f, 3.2f, 6f), wall);
            Box("HallEnd", new Vector3(0f, 1.5f, -14f), new Vector3(4.4f, 3.2f, 0.2f), wall);
            Box("LowBeam", new Vector3(0f, 1.42f, 2.4f), new Vector3(6.4f, 0.28f, 0.55f), beam);
            Box("TableTop", new Vector3(-3.4f, 0.78f, 3.2f), new Vector3(1.8f, 0.08f, 0.9f), wood);
            Box("TableLegA", new Vector3(-4.15f, 0.38f, 2.85f), new Vector3(0.08f, 0.76f, 0.08f), wood);
            Box("TableLegB", new Vector3(-2.65f, 0.38f, 2.85f), new Vector3(0.08f, 0.76f, 0.08f), wood);
            Box("TableLegC", new Vector3(-4.15f, 0.38f, 3.55f), new Vector3(0.08f, 0.76f, 0.08f), wood);
            Box("TableLegD", new Vector3(-2.65f, 0.38f, 3.55f), new Vector3(0.08f, 0.76f, 0.08f), wood);
            Box("CrateA", new Vector3(3.6f, 0.4f, 3.8f), new Vector3(0.8f, 0.8f, 0.8f), crate);
            Box("CrateB", new Vector3(4.5f, 0.35f, 3.1f), new Vector3(0.7f, 0.7f, 0.7f), crate);
            Box("CrateC", new Vector3(3.9f, 1.15f, 3.55f), new Vector3(0.6f, 0.6f, 0.6f), crate);

            CreateKeyLight();
            CreateFillLight();

            if (playerPrefab != null)
            {
                GameObject player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
                player.transform.position = new Vector3(0f, 0.05f, -4.5f);
                player.transform.rotation = Quaternion.identity;
            }

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        static void CreateKeyLight()
        {
            GameObject go = new GameObject("WarmKeyLight");
            go.transform.position = new Vector3(-2.2f, 2.7f, -1.4f);
            Light light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.78f, 0.52f);
            light.intensity = 2.4f;
            light.range = 8.5f;
            light.shadows = LightShadows.Soft;
        }

        static void CreateFillLight()
        {
            GameObject go = new GameObject("MoonFill");
            go.transform.rotation = Quaternion.Euler(42f, -30f, 0f);
            Light light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.35f, 0.42f, 0.55f);
            light.intensity = 0.12f;
            light.shadows = LightShadows.Soft;
        }

        static GameObject Box(string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            go.isStatic = true;
            return go;
        }

        static Material Mat(string name, Color color, float smoothness)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materials"))
                AssetDatabase.CreateFolder("Assets", "Materials");
            if (!AssetDatabase.IsValidFolder("Assets/Materials/Module1"))
                AssetDatabase.CreateFolder("Assets/Materials", "Module1");

            string path = "Assets/Materials/Module1/" + name + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.shader = shader;
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", 0.02f);
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
