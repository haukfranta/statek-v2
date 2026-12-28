using UnityEngine;

namespace Statek.Player
{
    [DefaultExecutionOrder(-40)]
    [ExecuteAlways]
    public sealed class PlayerBodySpawn : MonoBehaviour
    {
        [SerializeField] GameObject modelPrefab = null;
        [SerializeField] RuntimeAnimatorController animatorController = null;
        [SerializeField] PlayerMotor motor = null;
        [SerializeField] PlayerLook look = null;
        [SerializeField] PlayerFlashlight flashlight = null;

        void Awake()
        {
            EnsureBody();
        }

        void OnEnable()
        {
            EnsureBody();
        }

        void EnsureBody()
        {
            if (motor == null)
                motor = GetComponent<PlayerMotor>();
            if (look == null)
                look = GetComponent<PlayerLook>();
            if (flashlight == null)
                flashlight = GetComponent<PlayerFlashlight>();

            Transform existing = transform.Find("Body");
            GameObject body = existing != null ? existing.gameObject : SpawnBody();
            if (body == null)
                return;

            WireBody(body);
        }

        GameObject SpawnBody()
        {
            if (modelPrefab == null)
                return null;

            GameObject body = Instantiate(modelPrefab, transform);
            body.name = "Body";
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = Quaternion.identity;
            if (!Application.isPlaying)
                body.hideFlags = HideFlags.DontSave;
            return body;
        }

        void WireBody(GameObject body)
        {
            Animator animator = body.GetComponent<Animator>();
            if (animator == null)
                animator = body.AddComponent<Animator>();
            if (animatorController != null)
                animator.runtimeAnimatorController = animatorController;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            PlayerBodyController bodyController = body.GetComponent<PlayerBodyController>();
            if (bodyController == null)
                bodyController = body.AddComponent<PlayerBodyController>();
            PlayerBodyIk ik = body.GetComponent<PlayerBodyIk>();
            if (ik == null)
                ik = body.AddComponent<PlayerBodyIk>();

            bodyController.Bind(animator, body.transform, motor, look);
            ik.Bind(motor, look, flashlight, bodyController);
        }
    }
}
