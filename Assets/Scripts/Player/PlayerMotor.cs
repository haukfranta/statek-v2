using UnityEngine;
using UnityEngine.InputSystem;

namespace Statek.Player
{
    [RequireComponent(typeof(CharacterController))]
    [DefaultExecutionOrder(-20)]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] float walkSpeed = 2.35f;
        [SerializeField] float sprintSpeed = 4.55f;
        [SerializeField] float crouchSpeed = 1.25f;
        [SerializeField] float acceleration = 14f;
        [SerializeField] float standingHeight = 1.82f;
        [SerializeField] float crouchHeight = 1.12f;
        [SerializeField] float crouchSmoothTime = 0.22f;
        [SerializeField] float gravity = -22f;
        [SerializeField] float groundedStick = -2.4f;
        [SerializeField] float staminaMax = 4.2f;
        [SerializeField] float staminaDrain = 1f;
        [SerializeField] float staminaRegen = 0.72f;
        [SerializeField] float staminaResume = 0.22f;
        [SerializeField] Transform cameraPivot = null;
        [SerializeField] float standingEyeHeight = 1.64f;
        [SerializeField] float crouchEyeHeight = 0.98f;
        [SerializeField] LayerMask ceilingMask = ~0;

        CharacterController _controller;
        Vector3 _planarVelocity;
        float _verticalVelocity;
        float _crouchBlend;
        float _crouchBlendVel;
        float _stamina;
        bool _sprinting;
        bool _crouchHeld;
        bool _exhausted;

        public Vector2 MoveInput { get; private set; }
        public float PlanarSpeed => new Vector3(_planarVelocity.x, 0f, _planarVelocity.z).magnitude;
        public Vector3 LocalMove { get; private set; }
        public bool IsGrounded { get; private set; }
        public bool IsCrouching => _crouchBlend > 0.45f;
        public bool IsSprinting => _sprinting;
        public float CrouchBlend => _crouchBlend;
        public float Stamina01 => staminaMax <= 0f ? 1f : _stamina / staminaMax;
        public float StandingHeight => standingHeight;
        public float CrouchHeight => crouchHeight;

        void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _stamina = staminaMax;
            ApplyCapsule(0f);
        }

        void Update()
        {
            ReadInput();
            UpdateCrouch();
            UpdateStamina();
            Move();
        }

        public bool CanStandUp()
        {
            float radius = Mathf.Max(0.08f, _controller.radius * 0.92f);
            float crouchTop = transform.position.y + crouchHeight - radius;
            float standTop = transform.position.y + standingHeight - radius;
            float distance = Mathf.Max(0.02f, standTop - crouchTop);
            Vector3 origin = new Vector3(transform.position.x, crouchTop, transform.position.z);
            return !PlayerPhysics.SphereCast(transform, origin, radius, Vector3.up, out _, distance, ceilingMask);
        }

        void ReadInput()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null)
            {
                MoveInput = Vector2.zero;
                _crouchHeld = false;
                return;
            }

            float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
            float z = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
            Vector2 input = new Vector2(x, z);
            MoveInput = input.sqrMagnitude > 1f ? input.normalized : input;
            _crouchHeld = kb.leftCtrlKey.isPressed || kb.cKey.isPressed;
        }

        void UpdateCrouch()
        {
            bool wantCrouch = _crouchHeld || !CanStandUp();
            float target = wantCrouch ? 1f : 0f;
            _crouchBlend = Mathf.SmoothDamp(_crouchBlend, target, ref _crouchBlendVel, crouchSmoothTime);
            ApplyCapsule(_crouchBlend);
            if (cameraPivot != null)
            {
                float eye = Mathf.Lerp(standingEyeHeight, crouchEyeHeight, _crouchBlend);
                Vector3 p = cameraPivot.localPosition;
                cameraPivot.localPosition = new Vector3(p.x, eye, p.z);
            }
        }

        void UpdateStamina()
        {
            Keyboard kb = Keyboard.current;
            bool sprintHeld = kb != null && kb.leftShiftKey.isPressed;
            bool moving = MoveInput.sqrMagnitude > 0.04f;
            if (_exhausted && Stamina01 >= staminaResume)
                _exhausted = false;

            _sprinting = sprintHeld && moving && !_crouchHeld && _crouchBlend < 0.2f && !_exhausted && _stamina > 0.05f;
            if (_sprinting)
            {
                _stamina = Mathf.Max(0f, _stamina - staminaDrain * Time.deltaTime);
                if (_stamina <= 0.01f)
                    _exhausted = true;
            }
            else
            {
                _stamina = Mathf.Min(staminaMax, _stamina + staminaRegen * Time.deltaTime);
            }
        }

        void Move()
        {
            IsGrounded = _controller.isGrounded;
            float speed = _crouchBlend > 0.5f ? crouchSpeed : (_sprinting ? sprintSpeed : walkSpeed);
            Vector3 wish = transform.TransformDirection(new Vector3(MoveInput.x, 0f, MoveInput.y)) * speed;
            _planarVelocity = Vector3.MoveTowards(_planarVelocity, wish, acceleration * Time.deltaTime);

            if (IsGrounded && _verticalVelocity < 0f)
                _verticalVelocity = groundedStick;
            else
                _verticalVelocity += gravity * Time.deltaTime;

            Vector3 motion = _planarVelocity + Vector3.up * _verticalVelocity;
            _controller.Move(motion * Time.deltaTime);
            LocalMove = transform.InverseTransformDirection(_planarVelocity);
        }

        void ApplyCapsule(float crouch01)
        {
            float height = Mathf.Lerp(standingHeight, crouchHeight, crouch01);
            _controller.height = height;
            _controller.center = new Vector3(0f, height * 0.5f, 0f);
        }
    }
}
