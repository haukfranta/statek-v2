using UnityEngine;

namespace Statek.Player
{
    [DefaultExecutionOrder(20)]
    public sealed class PlayerBodyController : MonoBehaviour
    {
        [SerializeField] Animator animator = null;
        [SerializeField] Transform bodyRoot = null;
        [SerializeField] PlayerMotor motor = null;
        [SerializeField] PlayerLook look = null;
        [SerializeField] float yawSmooth = 12f;
        [SerializeField] float standLookDownPull = 0.16f;
        [SerializeField] float crouchLookDownPull = 0.26f;
        [SerializeField] float lookDownDrop = 0.035f;
        [SerializeField] float groundAlignSpeed = 14f;
        [SerializeField] LayerMask groundMask = ~0;
        [SerializeField] float headHideScale = 0.01f;

        static readonly int SpeedHash = Animator.StringToHash("Speed");
        static readonly int MoveXHash = Animator.StringToHash("MoveX");
        static readonly int MoveZHash = Animator.StringToHash("MoveZ");
        static readonly int CrouchHash = Animator.StringToHash("IsCrouching");
        static readonly int GroundedHash = Animator.StringToHash("IsGrounded");

        Transform _head;
        float _yaw;
        float _groundY;

        public Animator Animator => animator;
        public Transform BodyRoot => bodyRoot;

        public void Bind(Animator targetAnimator, Transform root, PlayerMotor playerMotor, PlayerLook playerLook)
        {
            animator = targetAnimator;
            bodyRoot = root;
            motor = playerMotor;
            look = playerLook;
        }

        void Awake()
        {
            if (motor == null)
                motor = GetComponentInParent<PlayerMotor>();
            if (look == null)
                look = GetComponentInParent<PlayerLook>();
            if (bodyRoot == null)
                bodyRoot = transform;
            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            ConfigureAnimator();
            HideHeadAndShadows();
            _yaw = bodyRoot.eulerAngles.y;
            _groundY = motor != null ? motor.transform.position.y : bodyRoot.position.y;
        }

        void Update()
        {
            DriveAnimator();
        }

        void LateUpdate()
        {
            if (motor == null || bodyRoot == null)
                return;

            AlignRootToGround();
            SmoothYaw();
            ApplyLookDownOffset();
        }

        void ConfigureAnimator()
        {
            if (animator == null)
                return;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.updateMode = AnimatorUpdateMode.Normal;
        }

        void HideHeadAndShadows()
        {
            float scale = Mathf.Max(0.01f, headHideScale);
            if (animator != null && animator.isHuman)
            {
                _head = animator.GetBoneTransform(HumanBodyBones.Head);
                if (_head != null)
                    _head.localScale = Vector3.one * scale;
            }

            Renderer[] renderers = bodyRoot.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer r = renderers[i];
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                if (r is SkinnedMeshRenderer skin)
                {
                    skin.updateWhenOffscreen = true;
                    Bounds b = skin.localBounds;
                    Vector3 ext = b.extents;
                    ext.x = Mathf.Max(ext.x, 0.35f);
                    ext.y = Mathf.Max(ext.y, 0.9f);
                    ext.z = Mathf.Max(ext.z, 0.35f);
                    b.extents = ext;
                    skin.localBounds = b;
                }
            }
        }

        void AlignRootToGround()
        {
            Vector3 origin = motor.transform.position + Vector3.up * 0.35f;
            float targetY = motor.transform.position.y;
            if (PlayerPhysics.Raycast(motor.transform, origin, Vector3.down, out RaycastHit hit, 1.4f, groundMask))
                targetY = hit.point.y;

            _groundY = Mathf.Lerp(_groundY, targetY, 1f - Mathf.Exp(-groundAlignSpeed * Time.deltaTime));
            Vector3 pos = motor.transform.position;
            bodyRoot.position = new Vector3(pos.x, _groundY, pos.z);
        }

        void SmoothYaw()
        {
            float targetYaw = look != null ? look.Yaw : motor.transform.eulerAngles.y;
            _yaw = Mathf.LerpAngle(_yaw, targetYaw, 1f - Mathf.Exp(-yawSmooth * Time.deltaTime));
            bodyRoot.rotation = Quaternion.Euler(0f, _yaw, 0f);
        }

        void ApplyLookDownOffset()
        {
            float pitch = look != null ? look.Pitch : 0f;
            float lookDown = Mathf.InverseLerp(-8f, -78f, pitch);
            float crouch = motor.CrouchBlend;
            float pull = Mathf.Lerp(standLookDownPull, crouchLookDownPull, crouch) * lookDown;
            float drop = lookDownDrop * lookDown * Mathf.Lerp(1f, 1.25f, crouch);
            bodyRoot.position += bodyRoot.rotation * new Vector3(0f, -drop, -pull);
        }

        void DriveAnimator()
        {
            if (animator == null)
                return;

            Vector3 local = motor.LocalMove;
            float planar = motor.PlanarSpeed;
            animator.SetFloat(SpeedHash, planar, 0.12f, Time.deltaTime);
            animator.SetFloat(MoveXHash, local.x, 0.1f, Time.deltaTime);
            animator.SetFloat(MoveZHash, local.z, 0.1f, Time.deltaTime);
            animator.SetBool(CrouchHash, motor.IsCrouching);
            animator.SetBool(GroundedHash, motor.IsGrounded);
        }

        public void ReapplyHeadHide()
        {
            if (_head != null)
                _head.localScale = Vector3.one * Mathf.Max(0.01f, headHideScale);
        }
    }
}
