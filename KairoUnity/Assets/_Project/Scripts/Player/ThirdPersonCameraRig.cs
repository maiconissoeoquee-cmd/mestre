using UnityEngine;

namespace Kairo.Player
{
    /// <summary>Câmera orbitável com suavização e colisão; pode ser trocada por Cinemachine depois.</summary>
    public sealed class ThirdPersonCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private Vector3 localOffset = new Vector3(0f, 2.4f, -5.3f);
        [SerializeField, Range(0.01f, 1f)] private float mouseSensitivity = 0.12f;
        [SerializeField, Range(30f, 360f)] private float stickSensitivity = 180f;
        [SerializeField, Range(-80f, -5f)] private float minimumPitch = -30f;
        [SerializeField, Range(5f, 85f)] private float maximumPitch = 65f;
        [SerializeField, Min(0.01f)] private float followSharpness = 14f;
        [SerializeField, Min(0.05f)] private float collisionRadius = 0.22f;
        [SerializeField] private LayerMask collisionLayers = ~0;

        private float yaw;
        private float pitch = 12f;
        private Vector3 smoothedPosition;

        private void Start()
        {
            if (target != null)
                yaw = target.eulerAngles.y;

            smoothedPosition = transform.position;
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            float deltaTime = Time.unscaledDeltaTime;

            if (inputReader != null)
            {
                bool fromMouse;
                Vector2 look = inputReader.ConsumeLookDelta(out fromMouse);
                float multiplier = fromMouse ? mouseSensitivity : stickSensitivity * deltaTime;
                yaw += look.x * multiplier;
                pitch -= look.y * multiplier;
            }

            pitch = Mathf.Clamp(pitch, minimumPitch, maximumPitch);
            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = target.position;
            Vector3 desiredPosition = focus + orbitRotation * localOffset;
            Vector3 toCamera = desiredPosition - focus;
            float desiredDistance = toCamera.magnitude;

            if (desiredDistance > 0.01f &&
                Physics.SphereCast(focus, collisionRadius, toCamera.normalized,
                    out RaycastHit hit, desiredDistance, collisionLayers, QueryTriggerInteraction.Ignore))
            {
                desiredPosition = focus + toCamera.normalized * Mathf.Max(0.25f, hit.distance - 0.12f);
            }

            float blend = 1f - Mathf.Exp(-followSharpness * deltaTime);
            smoothedPosition = Vector3.Lerp(smoothedPosition, desiredPosition, blend);
            transform.position = smoothedPosition;
            transform.rotation = Quaternion.LookRotation(focus - transform.position, Vector3.up);
        }

        public void SetTarget(Transform newTarget, PlayerInputReader reader)
        {
            target = newTarget;
            inputReader = reader;

            if (target != null)
                smoothedPosition = target.position + localOffset;
        }
    }
}
