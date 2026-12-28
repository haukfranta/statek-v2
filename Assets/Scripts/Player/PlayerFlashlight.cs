using UnityEngine;
using UnityEngine.InputSystem;

namespace Statek.Player
{
    [DefaultExecutionOrder(30)]
    public sealed class PlayerFlashlight : MonoBehaviour
    {
        [SerializeField] Light spotLight = null;
        [SerializeField] Transform followTarget = null;
        [SerializeField] Transform holdPoint = null;
        [SerializeField] Transform rig = null;
        [SerializeField] float lag = 9.5f;
        [SerializeField] float sway = 1.6f;
        [SerializeField] float baseIntensity = 7.4f;
        [SerializeField] float innerSpot = 28f;
        [SerializeField] float outerSpot = 52f;
        [SerializeField] float range = 18f;
        [SerializeField] float dimDistance = 2.5f;
        [SerializeField] float dimFloor = 0.45f;
        [SerializeField] float dimSmooth = 8f;
        [SerializeField] LayerMask occluderMask = ~0;

        float _intensity;
        bool _on = true;

        public bool IsOn => _on;
        public Transform HoldPoint => holdPoint != null ? holdPoint : Rig;
        public Light SpotLight => spotLight;
        Transform Rig => rig != null ? rig : transform;

        void Awake()
        {
            if (followTarget == null)
            {
                PlayerLook look = GetComponent<PlayerLook>();
                if (look != null)
                    followTarget = look.CameraPivot;
            }

            if (spotLight == null)
                spotLight = GetComponentInChildren<Light>();
            if (rig == null && spotLight != null)
                rig = spotLight.transform.parent != null ? spotLight.transform.parent : spotLight.transform;

            ConfigureLight();
            _intensity = baseIntensity;
            if (followTarget != null && Rig != null)
                Rig.SetPositionAndRotation(followTarget.position, followTarget.rotation);
        }

        void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.fKey.wasPressedThisFrame)
                Toggle();

            FollowWithLag();
            UpdateProximityDim();
        }

        public void Toggle()
        {
            _on = !_on;
            if (spotLight != null)
                spotLight.enabled = _on;
        }

        void ConfigureLight()
        {
            if (spotLight == null)
                return;

            spotLight.type = LightType.Spot;
            spotLight.innerSpotAngle = innerSpot;
            spotLight.spotAngle = outerSpot;
            spotLight.range = range;
            spotLight.intensity = baseIntensity;
            spotLight.shadows = LightShadows.Soft;
            spotLight.enabled = _on;
            spotLight.color = new Color(1f, 0.96f, 0.88f, 1f);
        }

        void FollowWithLag()
        {
            if (followTarget == null || Rig == null)
                return;

            float t = 1f - Mathf.Exp(-lag * Time.deltaTime);
            Vector3 pos = Vector3.Lerp(Rig.position, followTarget.position, t);
            Quaternion rot = Quaternion.Slerp(Rig.rotation, followTarget.rotation, t);
            float wobble = Mathf.Sin(Time.time * sway) * 0.35f;
            rot *= Quaternion.Euler(wobble * 0.15f, wobble * 0.25f, 0f);
            Rig.SetPositionAndRotation(pos, rot);
        }

        void UpdateProximityDim()
        {
            if (spotLight == null || !_on)
                return;

            float target = baseIntensity;
            Vector3 origin = followTarget != null ? followTarget.position : transform.position;
            Vector3 dir = followTarget != null ? followTarget.forward : transform.forward;
            if (PlayerPhysics.Raycast(transform, origin, dir, out RaycastHit hit, dimDistance, occluderMask))
            {
                float close = 1f - Mathf.Clamp01(hit.distance / dimDistance);
                float dim = Mathf.Lerp(1f, dimFloor, close);
                target = baseIntensity * dim;
            }

            _intensity = Mathf.Lerp(_intensity, target, 1f - Mathf.Exp(-dimSmooth * Time.deltaTime));
            spotLight.intensity = _intensity;
        }
    }
}
