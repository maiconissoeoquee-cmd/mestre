using UnityEngine;

namespace Kairo.Player
{
    /// <summary>
    /// Câmera orbital com suavização e colisão. O SphereCast ignora todos os colliders
    /// pertencentes ao jogador para que a própria cápsula não empurre a câmera para dentro.
    /// </summary>
    public sealed class ThirdPersonCameraRig : MonoBehaviour
    {
        [Header("Referências")]
        [SerializeField] private Transform target;
        [SerializeField] private PlayerInputReader inputReader;

        [Header("Órbita")]
        [SerializeField] private Vector3 localOffset = new Vector3(0f, 1.35f, -5.3f);
        [SerializeField, Range(0.01f, 1f)] private float mouseSensitivity = 0.12f;
        [SerializeField, Range(30f, 360f)] private float stickSensitivity = 180f;
        [SerializeField, Range(0.01f, 1f)] private float touchSensitivity = 0.12f;
        [SerializeField, Range(-80f, -5f)] private float minimumPitch = -30f;
        [SerializeField, Range(5f, 85f)] private float maximumPitch = 65f;

        [Header("Acompanhamento e colisão")]
        [SerializeField, Min(0.01f)] private float followSharpness = 14f;
        [SerializeField, Min(0.05f)] private float collisionRadius = 0.22f;
        [SerializeField, Min(0.05f)] private float collisionPadding = 0.12f;
        [SerializeField] private LayerMask collisionLayers = ~0;

        private readonly RaycastHit[] collisionHits = new RaycastHit[24];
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
                Vector2 touchDelta;
                Vector2 deviceLook = inputReader.ConsumeLookDelta(out fromMouse, out touchDelta);

                float deviceMultiplier = fromMouse
                    ? mouseSensitivity
                    : stickSensitivity * deltaTime;

                yaw += deviceLook.x * deviceMultiplier + touchDelta.x * touchSensitivity;
                pitch -= deviceLook.y * deviceMultiplier + touchDelta.y * touchSensitivity;
            }

            pitch = Mathf.Clamp(pitch, minimumPitch, maximumPitch);

            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = target.position;
            Vector3 desiredPosition = focus + orbitRotation * localOffset;
            Vector3 toCamera = desiredPosition - focus;
            float desiredDistance = toCamera.magnitude;

            if (desiredDistance > 0.01f)
            {
                int hitCount = Physics.SphereCastNonAlloc(
                    focus,
                    collisionRadius,
                    toCamera.normalized,
                    collisionHits,
                    desiredDistance,
                    collisionLayers,
                    QueryTriggerInteraction.Ignore);

                float nearestValidDistance = desiredDistance;

                for (int i = 0; i < hitCount; i++)
                {
                    Transform hitTransform = collisionHits[i].transform;
                    if (hitTransform == null || BelongsToTarget(hitTransform))
                        continue;

                    if (collisionHits[i].distance < nearestValidDistance)
                        nearestValidDistance = collisionHits[i].distance;
                }

                if (nearestValidDistance < desiredDistance)
                {
                    float safeDistance = Mathf.Max(0.25f, nearestValidDistance - collisionPadding);
                    desiredPosition = focus + toCamera.normalized * safeDistance;
                }
            }

            float blend = 1f - Mathf.Exp(-followSharpness * deltaTime);
            smoothedPosition = Vector3.Lerp(smoothedPosition, desiredPosition, blend);
            transform.position = smoothedPosition;

            Vector3 lookDirection = focus - transform.position;
            if (lookDirection.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(lookDirection, Vector3.up);
        }

        private bool BelongsToTarget(Transform candidate)
        {
            return candidate == target || candidate.IsChildOf(target) || target.IsChildOf(candidate);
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
