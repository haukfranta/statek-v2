using UnityEngine;

namespace Statek.Player
{
    [RequireComponent(typeof(Animator))]
    public sealed class PlayerBodyIk : MonoBehaviour
    {
        [SerializeField] PlayerMotor motor = null;
        [SerializeField] PlayerLook look = null;
        [SerializeField] PlayerFlashlight flashlight = null;
        [SerializeField] PlayerBodyController body = null;
        [SerializeField] float footRayHeight = 0.45f;
        [SerializeField] float footRayLength = 0.9f;
        [SerializeField] float footOffset = 0.08f;
        [SerializeField] float spinePitchWeight = 0.35f;
        [SerializeField] float handIkWeight = 0.72f;
        [SerializeField] LayerMask groundMask = ~0;

        Animator _animator;
        Transform _leftFoot;
        Transform _rightFoot;
        float _leftFootWeight;
        float _rightFootWeight;

        public void Bind(PlayerMotor playerMotor, PlayerLook playerLook, PlayerFlashlight playerFlashlight, PlayerBodyController bodyController)
        {
            motor = playerMotor;
            look = playerLook;
            flashlight = playerFlashlight;
            body = bodyController;
        }

        void Awake()
        {
            _animator = GetComponent<Animator>();
            if (motor == null)
                motor = GetComponentInParent<PlayerMotor>();
            if (look == null)
                look = GetComponentInParent<PlayerLook>();
            if (flashlight == null)
                flashlight = GetComponentInParent<PlayerFlashlight>();
            if (body == null)
                body = GetComponent<PlayerBodyController>();
        }

        void OnAnimatorIK(int layerIndex)
        {
            if (_animator == null || !_animator.isHuman)
                return;
            if (layerIndex != 0)
                return;

            ApplyFootIk(AvatarIKGoal.LeftFoot, HumanBodyBones.LeftFoot, ref _leftFoot, ref _leftFootWeight);
            ApplyFootIk(AvatarIKGoal.RightFoot, HumanBodyBones.RightFoot, ref _rightFoot, ref _rightFootWeight);
            ApplySpinePitch();
            ApplyCrouchPose();
            ApplyHandIk();
            if (body != null)
                body.ReapplyHeadHide();
        }

        void ApplyCrouchPose()
        {
            if (motor == null)
                return;
            float crouch = motor.CrouchBlend;
            if (crouch < 0.01f)
                return;

            Bend(HumanBodyBones.LeftUpperLeg, -38f * crouch);
            Bend(HumanBodyBones.RightUpperLeg, -38f * crouch);
            Bend(HumanBodyBones.LeftLowerLeg, 62f * crouch);
            Bend(HumanBodyBones.RightLowerLeg, 62f * crouch);
            Transform hips = _animator.GetBoneTransform(HumanBodyBones.Hips);
            if (hips != null)
                hips.position += Vector3.down * (0.28f * crouch);
        }

        void Bend(HumanBodyBones bone, float degrees)
        {
            Transform t = _animator.GetBoneTransform(bone);
            if (t == null)
                return;
            t.rotation = Quaternion.AngleAxis(degrees, transform.right) * t.rotation;
        }

        void ApplyFootIk(AvatarIKGoal goal, HumanBodyBones bone, ref Transform foot, ref float weight)
        {
            if (foot == null)
                foot = _animator.GetBoneTransform(bone);
            if (foot == null)
                return;

            bool grounded = motor == null || motor.IsGrounded;
            float targetWeight = grounded ? 1f : 0f;
            weight = Mathf.MoveTowards(weight, targetWeight, Time.deltaTime * 8f);

            Vector3 origin = foot.position + Vector3.up * footRayHeight;
            Transform owner = motor != null ? motor.transform : transform;
            if (PlayerPhysics.Raycast(owner, origin, Vector3.down, out RaycastHit hit, footRayLength, groundMask))
            {
                Vector3 pos = hit.point + Vector3.up * footOffset;
                Quaternion rot = Quaternion.FromToRotation(Vector3.up, hit.normal) * foot.rotation;
                _animator.SetIKPositionWeight(goal, weight);
                _animator.SetIKRotationWeight(goal, weight);
                _animator.SetIKPosition(goal, pos);
                _animator.SetIKRotation(goal, rot);
            }
            else
            {
                _animator.SetIKPositionWeight(goal, 0f);
                _animator.SetIKRotationWeight(goal, 0f);
            }
        }

        void ApplySpinePitch()
        {
            float pitch = look != null ? look.Pitch : 0f;
            DistributePitch(HumanBodyBones.Spine, pitch * spinePitchWeight * 0.35f);
            DistributePitch(HumanBodyBones.Chest, pitch * spinePitchWeight * 0.4f);
            DistributePitch(HumanBodyBones.UpperChest, pitch * spinePitchWeight * 0.25f);
        }

        void DistributePitch(HumanBodyBones bone, float pitch)
        {
            Transform t = _animator.GetBoneTransform(bone);
            if (t == null || Mathf.Abs(pitch) < 0.01f)
                return;
            t.rotation = Quaternion.AngleAxis(pitch, transform.right) * t.rotation;
        }

        void ApplyHandIk()
        {
            Transform hold = flashlight != null ? flashlight.HoldPoint : null;
            bool useIk = hold != null && flashlight.IsOn;
            float weight = useIk ? handIkWeight : 0f;
            _animator.SetIKPositionWeight(AvatarIKGoal.RightHand, weight);
            _animator.SetIKRotationWeight(AvatarIKGoal.RightHand, weight * 0.65f);
            if (!useIk)
                return;

            Transform shoulder = _animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            Transform elbow = _animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            Transform hand = _animator.GetBoneTransform(HumanBodyBones.RightHand);
            if (shoulder == null || elbow == null || hand == null)
                return;

            float upper = Vector3.Distance(shoulder.position, elbow.position);
            float lower = Vector3.Distance(elbow.position, hand.position);
            float maxReach = 0.92f * (upper + lower);
            Vector3 target = hold.position;
            Vector3 fromShoulder = target - shoulder.position;
            if (fromShoulder.magnitude > maxReach)
                target = shoulder.position + fromShoulder.normalized * maxReach;

            Vector3 pole = shoulder.position
                + transform.right * 0.38f
                - transform.up * 0.22f
                + transform.forward * 0.08f
                + transform.right * (look != null ? look.Pitch * -0.0015f : 0f);

            _animator.SetIKPosition(AvatarIKGoal.RightHand, target);
            _animator.SetIKRotation(AvatarIKGoal.RightHand, hold.rotation);
            _animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, weight);
            _animator.SetIKHintPosition(AvatarIKHint.RightElbow, pole);
        }
    }
}
