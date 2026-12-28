using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Statek.Editor
{
    public static class StatekModule1AnimatorBuilder
    {
        public const string ControllerPath = "Assets/Animations/PlayerAnimator.controller";

        public static AnimatorController Build()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Animations"))
                AssetDatabase.CreateFolder("Assets", "Animations");

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

            Clear(controller);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveX", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveZ", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsCrouching", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);

            Dictionary<string, AnimationClip> crouch = StatekModule1CrouchBaker.BakeAll();
            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            AnimatorState stand = sm.AddState("Locomotion", new Vector3(280, 80, 0));
            AnimatorState crouchState = sm.AddState("Crouch", new Vector3(280, 200, 0));
            stand.motion = BuildStandTree(controller);
            crouchState.motion = BuildCrouchTree(controller, crouch);
            stand.iKOnFeet = true;
            crouchState.iKOnFeet = true;
            sm.defaultState = stand;

            AddBoolTransition(stand, crouchState, "IsCrouching", true);
            AddBoolTransition(crouchState, stand, "IsCrouching", false);

            AnimatorControllerLayer[] layers = controller.layers;
            layers[0].iKPass = true;
            layers[0].defaultWeight = 1f;
            controller.layers = layers;
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        static BlendTree BuildStandTree(AnimatorController controller)
        {
            BlendTree tree = new BlendTree
            {
                name = "StandLocomotion",
                blendType = BlendTreeType.Simple1D,
                blendParameter = "Speed",
                useAutomaticThresholds = false
            };
            AssetDatabase.AddObjectToAsset(tree, controller);
            tree.AddChild(StatekModule1ClipUtil.Idle, 0f);
            tree.AddChild(BuildDirectional(controller, "Walk2D",
                StatekModule1ClipUtil.Idle,
                StatekModule1ClipUtil.WalkF, StatekModule1ClipUtil.WalkB,
                StatekModule1ClipUtil.WalkL, StatekModule1ClipUtil.WalkR,
                StatekModule1ClipUtil.WalkFL, StatekModule1ClipUtil.WalkFR,
                StatekModule1ClipUtil.WalkBL, StatekModule1ClipUtil.WalkBR), 2.2f);
            tree.AddChild(BuildDirectional(controller, "Run2D",
                StatekModule1ClipUtil.Idle,
                StatekModule1ClipUtil.RunF, StatekModule1ClipUtil.RunB,
                StatekModule1ClipUtil.RunL, StatekModule1ClipUtil.RunR,
                StatekModule1ClipUtil.RunFL, StatekModule1ClipUtil.RunFR,
                StatekModule1ClipUtil.RunBL, StatekModule1ClipUtil.RunBR), 4.4f);
            return tree;
        }

        static BlendTree BuildCrouchTree(AnimatorController controller, Dictionary<string, AnimationClip> crouch)
        {
            AnimationClip idle = Get(crouch, "CrouchIdle", StatekModule1ClipUtil.Idle);
            return BuildDirectional(controller, "Crouch2D",
                idle,
                Get(crouch, "CrouchWalkF", StatekModule1ClipUtil.WalkF),
                Get(crouch, "CrouchWalkB", StatekModule1ClipUtil.WalkB),
                Get(crouch, "CrouchWalkL", StatekModule1ClipUtil.WalkL),
                Get(crouch, "CrouchWalkR", StatekModule1ClipUtil.WalkR),
                Get(crouch, "CrouchWalkF", StatekModule1ClipUtil.WalkFL),
                Get(crouch, "CrouchWalkF", StatekModule1ClipUtil.WalkFR),
                Get(crouch, "CrouchWalkB", StatekModule1ClipUtil.WalkBL),
                Get(crouch, "CrouchWalkB", StatekModule1ClipUtil.WalkBR));
        }

        static BlendTree BuildDirectional(AnimatorController controller, string name, AnimationClip idle,
            AnimationClip f, AnimationClip b, AnimationClip l, AnimationClip r,
            AnimationClip fl, AnimationClip fr, AnimationClip bl, AnimationClip br)
        {
            BlendTree tree = new BlendTree
            {
                name = name,
                blendType = BlendTreeType.FreeformDirectional2D,
                blendParameter = "MoveX",
                blendParameterY = "MoveZ"
            };
            AssetDatabase.AddObjectToAsset(tree, controller);
            tree.AddChild(idle, Vector2.zero);
            tree.AddChild(f, new Vector2(0f, 2.2f));
            tree.AddChild(b, new Vector2(0f, -2.2f));
            tree.AddChild(l, new Vector2(-2.2f, 0f));
            tree.AddChild(r, new Vector2(2.2f, 0f));
            tree.AddChild(fl, new Vector2(-1.6f, 1.6f));
            tree.AddChild(fr, new Vector2(1.6f, 1.6f));
            tree.AddChild(bl, new Vector2(-1.6f, -1.6f));
            tree.AddChild(br, new Vector2(1.6f, -1.6f));
            return tree;
        }

        static void AddBoolTransition(AnimatorState from, AnimatorState to, string param, bool value)
        {
            AnimatorStateTransition t = from.AddTransition(to);
            t.hasExitTime = false;
            t.duration = 0.18f;
            t.AddCondition(value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, param);
        }

        static AnimationClip Get(Dictionary<string, AnimationClip> map, string key, AnimationClip fallback)
        {
            return map != null && map.TryGetValue(key, out AnimationClip clip) && clip != null ? clip : fallback;
        }

        static void Clear(AnimatorController controller)
        {
            while (controller.parameters.Length > 0)
                controller.RemoveParameter(0);
            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            foreach (ChildAnimatorState state in sm.states)
                sm.RemoveState(state.state);
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(ControllerPath);
            foreach (Object asset in assets)
            {
                if (asset is BlendTree)
                    Object.DestroyImmediate(asset, true);
            }
        }
    }
}
