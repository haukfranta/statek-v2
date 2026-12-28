using UnityEngine;
using UnityEngine.InputSystem;

namespace Statek.Player
{
    [DefaultExecutionOrder(-10)]
    public sealed class PlayerLook : MonoBehaviour
    {
        [SerializeField] Transform cameraPivot = null;
        [SerializeField] Camera playerCamera = null;
        [SerializeField] PlayerMotor motor = null;
        [SerializeField] float sensitivity = 0.12f;
        [SerializeField] float minPitch = -78f;
        [SerializeField] float maxPitch = 80f;
        [SerializeField] float bobFrequency = 1.55f;
        [SerializeField] float bobAmplitude = 0.028f;
        [SerializeField] float bobSway = 0.016f;
        [SerializeField] float nearClip = 0.02f;

        float _yaw;
        float _pitch;
        float _bobTimer;
        Vector3 _bobOffset;
        bool _cursorLocked = true;

        public float Pitch => _pitch;
        public float Yaw => _yaw;
        public Camera PlayerCamera => playerCamera;
        public Transform CameraPivot => cameraPivot;
        public Vector3 HeadBobOffset => _bobOffset;

        void Awake()
        {
            if (motor == null)
                motor = GetComponent<PlayerMotor>();
            if (playerCamera == null && cameraPivot != null)
                playerCamera = cameraPivot.GetComponentInChildren<Camera>();
            if (playerCamera != null)
                playerCamera.nearClipPlane = nearClip;
            _yaw = transform.eulerAngles.y;
            SetCursorLock(true);
        }

        void Update()
        {
            HandleCursor();
            ApplyLook();
            ApplyHeadBob();
        }

        void HandleCursor()
        {
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
                SetCursorLock(false);
            if (!_cursorLocked && mouse != null && mouse.leftButton.wasPressedThisFrame)
                SetCursorLock(true);
        }

        void ApplyLook()
        {
            if (!_cursorLocked)
                return;

            Mouse mouse = Mouse.current;
            if (mouse == null)
                return;

            Vector2 delta = mouse.delta.ReadValue();
            _yaw += delta.x * sensitivity;
            _pitch = Mathf.Clamp(_pitch - delta.y * sensitivity, minPitch, maxPitch);
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            if (cameraPivot != null)
                cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        void ApplyHeadBob()
        {
            if (cameraPivot == null)
                return;

            bool moving = motor != null && motor.IsGrounded && motor.PlanarSpeed > 0.18f;
            Vector3 target = Vector3.zero;
            if (moving)
            {
                float speed01 = Mathf.Clamp01(motor.PlanarSpeed / 4.55f);
                _bobTimer += Time.deltaTime * bobFrequency * Mathf.Lerp(7.2f, 11.5f, speed01);
                float amp = bobAmplitude * Mathf.Lerp(0.65f, 1.15f, speed01) * (motor.IsCrouching ? 0.7f : 1f);
                target = new Vector3(Mathf.Cos(_bobTimer * 0.5f) * bobSway, Mathf.Sin(_bobTimer) * amp, 0f);
            }
            else
            {
                _bobTimer = 0f;
            }

            _bobOffset = Vector3.Lerp(_bobOffset, target, 1f - Mathf.Exp(-14f * Time.deltaTime));
            Vector3 p = cameraPivot.localPosition;
            cameraPivot.localPosition = new Vector3(_bobOffset.x, p.y + _bobOffset.y, _bobOffset.z);
        }

        void SetCursorLock(bool locked)
        {
            _cursorLocked = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
