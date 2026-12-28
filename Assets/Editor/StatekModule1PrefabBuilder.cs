using Statek.Player;
using UnityEditor;
using UnityEngine;

namespace Statek.Editor
{
    public static class StatekModule1PrefabBuilder
    {
        public const string PrefabPath = "Assets/Prefabs/Player.prefab";
        const string ModelPath = "Assets/Art/Player/manos.fbx";

        public static GameObject Build(RuntimeAnimatorController animatorController)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
                AssetDatabase.CreateFolder("Assets", "Prefabs");

            GameObject root = new GameObject("Player");
            try
            {
                CharacterController capsule = root.AddComponent<CharacterController>();
                capsule.height = 1.82f;
                capsule.radius = 0.28f;
                capsule.center = new Vector3(0f, 0.91f, 0f);
                capsule.slopeLimit = 45f;
                capsule.stepOffset = 0.3f;
                capsule.skinWidth = 0.04f;
                capsule.minMoveDistance = 0f;

                Transform pivot = new GameObject("CameraPivot").transform;
                pivot.SetParent(root.transform, false);
                pivot.localPosition = new Vector3(0f, 1.64f, 0.06f);

                Camera cam = CreateCamera(pivot);
                Transform flashRig = new GameObject("FlashlightRig").transform;
                flashRig.SetParent(root.transform, false);
                flashRig.position = pivot.position;
                Light spot = CreateFlashlight(flashRig);
                Transform hold = new GameObject("HoldPoint").transform;
                hold.SetParent(flashRig, false);
                hold.localPosition = new Vector3(0.18f, -0.16f, 0.38f);

                GameObject body = InstantiateBody(root.transform, animatorController);
                Wire(root, capsule, pivot, cam, flashRig, spot, hold, body);
                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                return prefab;
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        static Camera CreateCamera(Transform pivot)
        {
            GameObject camGo = new GameObject("PlayerCamera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(pivot, false);
            Camera cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.02f;
            cam.farClipPlane = 80f;
            cam.fieldOfView = 70f;
            cam.allowHDR = true;
            camGo.AddComponent<AudioListener>();
            return cam;
        }

        static Light CreateFlashlight(Transform rig)
        {
            GameObject lightGo = new GameObject("Flashlight");
            lightGo.transform.SetParent(rig, false);
            Light spot = lightGo.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.range = 18f;
            spot.spotAngle = 52f;
            spot.innerSpotAngle = 28f;
            spot.intensity = 7.4f;
            spot.color = new Color(1f, 0.96f, 0.88f);
            spot.shadows = LightShadows.Soft;
            return spot;
        }

        static GameObject InstantiateBody(Transform parent, RuntimeAnimatorController controller)
        {
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            GameObject body = model != null ? (GameObject)PrefabUtility.InstantiatePrefab(model) : new GameObject("Body");
            body.name = "Body";
            body.transform.SetParent(parent, false);
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = Quaternion.identity;

            Animator animator = body.GetComponent<Animator>();
            if (animator == null)
                animator = body.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            if (animator.avatar == null && model != null)
            {
                Avatar avatar = AssetDatabase.LoadAssetAtPath<Avatar>(ModelPath);
                animator.avatar = avatar;
            }

            if (body.GetComponent<PlayerBodyController>() == null)
                body.AddComponent<PlayerBodyController>();
            if (body.GetComponent<PlayerBodyIk>() == null)
                body.AddComponent<PlayerBodyIk>();
            return body;
        }

        static void Wire(GameObject root, CharacterController capsule, Transform pivot, Camera cam,
            Transform flashRig, Light spot, Transform hold, GameObject body)
        {
            PlayerMotor motor = root.AddComponent<PlayerMotor>();
            PlayerLook look = root.AddComponent<PlayerLook>();
            PlayerFlashlight flashlight = root.AddComponent<PlayerFlashlight>();
            PlayerBodySpawn spawn = root.AddComponent<PlayerBodySpawn>();
            PlayerBodyController bodyController = body.GetComponent<PlayerBodyController>();
            PlayerBodyIk ik = body.GetComponent<PlayerBodyIk>();
            Animator animator = body.GetComponent<Animator>();

            SerializedObject motorSo = new SerializedObject(motor);
            motorSo.FindProperty("cameraPivot").objectReferenceValue = pivot;
            motorSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject lookSo = new SerializedObject(look);
            lookSo.FindProperty("cameraPivot").objectReferenceValue = pivot;
            lookSo.FindProperty("playerCamera").objectReferenceValue = cam;
            lookSo.FindProperty("motor").objectReferenceValue = motor;
            lookSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject flashSo = new SerializedObject(flashlight);
            flashSo.FindProperty("spotLight").objectReferenceValue = spot;
            flashSo.FindProperty("followTarget").objectReferenceValue = pivot;
            flashSo.FindProperty("holdPoint").objectReferenceValue = hold;
            flashSo.FindProperty("rig").objectReferenceValue = flashRig;
            flashSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject spawnSo = new SerializedObject(spawn);
            spawnSo.FindProperty("modelPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            spawnSo.FindProperty("animatorController").objectReferenceValue = animator != null ? animator.runtimeAnimatorController : null;
            spawnSo.FindProperty("motor").objectReferenceValue = motor;
            spawnSo.FindProperty("look").objectReferenceValue = look;
            spawnSo.FindProperty("flashlight").objectReferenceValue = flashlight;
            spawnSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject bodySo = new SerializedObject(bodyController);
            bodySo.FindProperty("animator").objectReferenceValue = animator;
            bodySo.FindProperty("bodyRoot").objectReferenceValue = body.transform;
            bodySo.FindProperty("motor").objectReferenceValue = motor;
            bodySo.FindProperty("look").objectReferenceValue = look;
            bodySo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject ikSo = new SerializedObject(ik);
            ikSo.FindProperty("motor").objectReferenceValue = motor;
            ikSo.FindProperty("look").objectReferenceValue = look;
            ikSo.FindProperty("flashlight").objectReferenceValue = flashlight;
            ikSo.FindProperty("body").objectReferenceValue = bodyController;
            ikSo.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
