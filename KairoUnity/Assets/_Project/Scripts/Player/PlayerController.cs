using UnityEngine;

namespace Kairo.Player
{
    /// <summary>Movimento inicial robusto via CharacterController.</summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Referências")]
        [SerializeField] private Transform cameraTransform;

        [Header("Movimento")]
        [SerializeField, Min(0.1f)] private float walkSpeed = 4.8f;
        [SerializeField, Min(0.1f)] private float sprintSpeed = 7.8f;
        [SerializeField, Min(0.1f)] private float rotationSharpness = 14f;
        [SerializeField, Min(0.1f)] private float jumpHeight = 1.4f;
        [SerializeField] private float gravity = -24f;

        private CharacterController characterController;
        private PlayerInputReader input;
        private float verticalVelocity;
        private bool jumpAvailable = true;

        public Vector3 Velocity { get; private set; }

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputReader>();

            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            if (characterController == null || input == null)
                return;

            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
                return;

            bool grounded = characterController.isGrounded;
            if (grounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
                jumpAvailable = true;
            }

            Vector2 inputVector = input.Move;
            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 desiredDirection = forward * inputVector.y + right * inputVector.x;
            if (desiredDirection.sqrMagnitude > 1f)
                desiredDirection.Normalize();

            float speed = input.SprintHeld ? sprintSpeed : walkSpeed;
            Vector3 horizontalVelocity = desiredDirection * speed;

            if (desiredDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(desiredDirection, Vector3.up);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, targetRotation,
                    1f - Mathf.Exp(-rotationSharpness * deltaTime));
            }

            if (input.ConsumeJumpPressed() && jumpAvailable && grounded)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumpAvailable = false;
            }

            verticalVelocity += gravity * deltaTime;
            Velocity = horizontalVelocity + Vector3.up * verticalVelocity;
            characterController.Move(Velocity * deltaTime);
        }

        public void SetCamera(Transform cameraReference)
        {
            cameraTransform = cameraReference;
        }
    }
}
