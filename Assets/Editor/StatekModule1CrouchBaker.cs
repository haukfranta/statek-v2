using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Statek.Editor
{
    public static class StatekModule1CrouchBaker
    {
        const string Folder = "Assets/Animations/Crouch";
        const string ModelPath = "Assets/Art/Player/manos.fbx";

        public static Dictionary<string, AnimationClip> BakeAll()
        {
            EnsureFolder();
            var result = new Dictionary<string, AnimationClip>();
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if (model == null)
            {
                Debug.LogError("manos.fbx is missing; crouch clips cannot be baked.");
                return result;
            }

            AnimationMode.StartAnimationMode();
            GameObject instance = Object.Instantiate(model);
            instance.hideFlags = HideFlags.HideAndDontSave;
            Animator animator = instance.GetComponent<Animator>();
            if (animator == null)
                animator = instance.AddComponent<Animator>();
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            try
            {
                result["CrouchIdle"] = Bake("CrouchIdle", animator, StatekModule1ClipUtil.Idle, true);
                result["CrouchWalkF"] = Bake("CrouchWalkF", animator, StatekModule1ClipUtil.WalkF, true);
                result["CrouchWalkB"] = Bake("CrouchWalkB", animator, StatekModule1ClipUtil.WalkB, true);
                result["CrouchWalkL"] = Bake("CrouchWalkL", animator, StatekModule1ClipUtil.WalkL, true);
                result["CrouchWalkR"] = Bake("CrouchWalkR", animator, StatekModule1ClipUtil.WalkR, true);
            }
            finally
            {
                Object.DestroyImmediate(instance);
                AnimationMode.StopAnimationMode();
            }

            AssetDatabase.SaveAssets();
            return result;
        }

        static AnimationClip Bake(string name, Animator animator, AnimationClip source, bool loop)
        {
            string path = Folder + "/" + name + ".anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null)
            {
                clip = new AnimationClip { name = name, frameRate = 30f };
                AssetDatabase.CreateAsset(clip, path);
            }

            clip.ClearCurves();
            float length = source != null ? Mathf.Max(0.1f, source.length) : 1f;
            int frames = Mathf.Max(2, Mathf.RoundToInt(length * clip.frameRate));
            var muscleCurves = CreateMuscleCurves();
            var rootTx = new AnimationCurve();
            var rootTy = new AnimationCurve();
            var rootTz = new AnimationCurve();
            var rootQx = new AnimationCurve();
            var rootQy = new AnimationCurve();
            var rootQz = new AnimationCurve();
            var rootQw = new AnimationCurve();

            HumanPoseHandler handler = new HumanPoseHandler(animator.avatar, animator.transform);
            HumanPose pose = new HumanPose();
            for (int i = 0; i <= frames; i++)
            {
                float t = length * i / frames;
                if (source != null)
                    AnimationMode.SampleAnimationClip(animator.gameObject, source, t);
                animator.Update(0f);
                handler.GetHumanPose(ref pose);
                ApplyCrouch(ref pose);
                float time = t;
                for (int m = 0; m < pose.muscles.Length; m++)
                    muscleCurves[m].AddKey(time, pose.muscles[m]);
                rootTx.AddKey(time, pose.bodyPosition.x);
                rootTy.AddKey(time, pose.bodyPosition.y);
                rootTz.AddKey(time, pose.bodyPosition.z);
                rootQx.AddKey(time, pose.bodyRotation.x);
                rootQy.AddKey(time, pose.bodyRotation.y);
                rootQz.AddKey(time, pose.bodyRotation.z);
                rootQw.AddKey(time, pose.bodyRotation.w);
            }

            handler.Dispose();
            for (int m = 0; m < muscleCurves.Length; m++)
            {
                string muscle = HumanTrait.MuscleName[m];
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(string.Empty, typeof(Animator), muscle), muscleCurves[m]);
            }

            SetRoot(clip, "RootT.x", rootTx);
            SetRoot(clip, "RootT.y", rootTy);
            SetRoot(clip, "RootT.z", rootTz);
            SetRoot(clip, "RootQ.x", rootQx);
            SetRoot(clip, "RootQ.y", rootQy);
            SetRoot(clip, "RootQ.z", rootQz);
            SetRoot(clip, "RootQ.w", rootQw);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            settings.loopBlend = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            return clip;
        }

        static void ApplyCrouch(ref HumanPose pose)
        {
            SetMuscle(ref pose, "Left Upper Leg Front-Back", -0.55f, true);
            SetMuscle(ref pose, "Right Upper Leg Front-Back", -0.55f, true);
            SetMuscle(ref pose, "Left Lower Leg Stretch", -0.72f, false);
            SetMuscle(ref pose, "Right Lower Leg Stretch", -0.72f, false);
            SetMuscle(ref pose, "Left Foot Up-Down", 0.35f, true);
            SetMuscle(ref pose, "Right Foot Up-Down", 0.35f, true);
            SetMuscle(ref pose, "Spine Front-Back", 0.22f, true);
            SetMuscle(ref pose, "Chest Front-Back", 0.12f, true);
            pose.bodyPosition = new Vector3(pose.bodyPosition.x, pose.bodyPosition.y - 0.28f, pose.bodyPosition.z);
        }

        static void SetMuscle(ref HumanPose pose, string name, float value, bool additive)
        {
            int index = MuscleIndex(name);
            if (index < 0)
                return;
            pose.muscles[index] = additive ? Mathf.Clamp(pose.muscles[index] + value, -1f, 1f) : value;
        }

        static int MuscleIndex(string name)
        {
            for (int i = 0; i < HumanTrait.MuscleCount; i++)
            {
                if (HumanTrait.MuscleName[i] == name)
                    return i;
            }
            return -1;
        }

        static AnimationCurve[] CreateMuscleCurves()
        {
            var curves = new AnimationCurve[HumanTrait.MuscleCount];
            for (int i = 0; i < curves.Length; i++)
                curves[i] = new AnimationCurve();
            return curves;
        }

        static void SetRoot(AnimationClip clip, string property, AnimationCurve curve)
        {
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(string.Empty, typeof(Animator), property), curve);
        }

        static void EnsureFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Animations"))
                AssetDatabase.CreateFolder("Assets", "Animations");
            if (!AssetDatabase.IsValidFolder(Folder))
                AssetDatabase.CreateFolder("Assets/Animations", "Crouch");
        }
    }
}
