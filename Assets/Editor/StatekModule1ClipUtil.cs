using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Statek.Editor
{
    public static class StatekModule1ClipUtil
    {
        public const string AnimRoot = "Assets/Kevin Iglesias/Human Animations/Animations/Male";

        public static AnimationClip Load(string relativePath)
        {
            string path = AnimRoot + "/" + relativePath;
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
            AnimationClip clip = assets.OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview"));
            if (clip == null)
                Debug.LogError("Missing animation clip at " + path);
            return clip;
        }

        public static AnimationClip Idle => Load("Idles/HumanM@Idle01.fbx");
        public static AnimationClip WalkF => Load("Movement/Walk/HumanM@Walk01_Forward.fbx");
        public static AnimationClip WalkB => Load("Movement/Walk/HumanM@Walk01_Backward.fbx");
        public static AnimationClip WalkL => Load("Movement/Walk/HumanM@Walk01_Left.fbx");
        public static AnimationClip WalkR => Load("Movement/Walk/HumanM@Walk01_Right.fbx");
        public static AnimationClip WalkFL => Load("Movement/Walk/HumanM@Walk01_ForwardLeft.fbx");
        public static AnimationClip WalkFR => Load("Movement/Walk/HumanM@Walk01_ForwardRight.fbx");
        public static AnimationClip WalkBL => Load("Movement/Walk/HumanM@Walk01_BackwardLeft.fbx");
        public static AnimationClip WalkBR => Load("Movement/Walk/HumanM@Walk01_BackwardRight.fbx");
        public static AnimationClip RunF => Load("Movement/Run/HumanM@Run01_Forward.fbx");
        public static AnimationClip RunB => Load("Movement/Run/HumanM@Run01_Backward.fbx");
        public static AnimationClip RunL => Load("Movement/Run/HumanM@Run01_Left.fbx");
        public static AnimationClip RunR => Load("Movement/Run/HumanM@Run01_Right.fbx");
        public static AnimationClip RunFL => Load("Movement/Run/HumanM@Run01_ForwardLeft.fbx");
        public static AnimationClip RunFR => Load("Movement/Run/HumanM@Run01_ForwardRight.fbx");
        public static AnimationClip RunBL => Load("Movement/Run/HumanM@Run01_BackwardLeft.fbx");
        public static AnimationClip RunBR => Load("Movement/Run/HumanM@Run01_BackwardRight.fbx");
        public static AnimationClip SprintF => Load("Movement/Sprint/HumanM@Sprint01_Forward.fbx");
    }
}
