using UnityEngine;
using UnityEngine.InputSystem;

namespace Kairo.Player
{
    /// <summary>Entrada unificada para teclado, mouse, controle e HUD touch.</summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction jumpAction;
        private InputAction sprintAction;
        private InputAction attackAction;

        private Vector2 virtualMove;
        private Vector2 virtualLook;
        private bool virtualSprint;
        private bool queuedJump;
        private bool queuedAttack;

        public Vector2 Move
        {
            get
            {
                Vector2 value = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
                return Vector2.ClampMagnitude(value + virtualMove, 1f);
            }
        }

        public bool SprintHeld
        {
            get { return virtualSprint || (sprintAction != null && sprintAction.IsPressed()); }
        }

        public bool IsMouseLook
        {
            get
            {
                return lookAction != null &&
                       lookAction.activeControl != null &&
                       lookAction.activeControl.device is Mouse;
            }
        }

        private void Awake()
        {
            CreateActions();
        }

        private void OnEnable()
        {
            EnableActions();
        }

        private void OnDisable()
        {
            DisableActions();
            virtualMove = Vector2.zero;
            virtualLook = Vector2.zero;
            virtualSprint = false;
        }

        private void OnDestroy()
        {
            DisposeActions();
        }

        private void CreateActions()
        {
            if (moveAction != null)
                return;

            moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            moveAction.AddBinding("<Gamepad>/leftStick");

            lookAction = new InputAction("Look", InputActionType.Value, expectedControlType: "Vector2");
            lookAction.AddBinding("<Mouse>/delta");
            lookAction.AddBinding("<Gamepad>/rightStick");

            jumpAction = new InputAction("Jump", InputActionType.Button);
            jumpAction.AddBinding("<Keyboard>/space");
            jumpAction.AddBinding("<Gamepad>/buttonSouth");

            sprintAction = new InputAction("Sprint", InputActionType.Button);
            sprintAction.AddBinding("<Keyboard>/leftShift");
            sprintAction.AddBinding("<Gamepad>/leftStickPress");

            attackAction = new InputAction("Attack", InputActionType.Button);
            attackAction.AddBinding("<Mouse>/leftButton");
            attackAction.AddBinding("<Gamepad>/buttonWest");
        }

        private void EnableActions()
        {
            moveAction?.Enable();
            lookAction?.Enable();
            jumpAction?.Enable();
            sprintAction?.Enable();
            attackAction?.Enable();
        }

        private void DisableActions()
        {
            moveAction?.Disable();
            lookAction?.Disable();
            jumpAction?.Disable();
            sprintAction?.Disable();
            attackAction?.Disable();
        }

        private void DisposeActions()
        {
            moveAction?.Dispose();
            lookAction?.Dispose();
            jumpAction?.Dispose();
            sprintAction?.Dispose();
            attackAction?.Dispose();

            moveAction = null;
            lookAction = null;
            jumpAction = null;
            sprintAction = null;
            attackAction = null;
        }

        public Vector2 ConsumeLookDelta(out bool fromMouse, out Vector2 touchDelta)
        {
            fromMouse = IsMouseLook;
            Vector2 actionValue = lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;
            touchDelta = virtualLook;
            virtualLook = Vector2.zero;
            return actionValue;
        }

        public bool ConsumeJumpPressed()
        {
            bool pressed = queuedJump || (jumpAction != null && jumpAction.WasPressedThisFrame());
            queuedJump = false;
            return pressed;
        }

        public bool ConsumeAttackPressed()
        {
            bool pressed = queuedAttack || (attackAction != null && attackAction.WasPressedThisFrame());
            queuedAttack = false;
            return pressed;
        }

        public void SetVirtualMove(Vector2 value)
        {
            virtualMove = Vector2.ClampMagnitude(value, 1f);
        }

        public void AddVirtualLook(Vector2 delta)
        {
            virtualLook += delta;
        }

        public void SetVirtualSprint(bool value)
        {
            virtualSprint = value;
        }

        public void QueueJump()
        {
            queuedJump = true;
        }

        public void QueueAttack()
        {
            queuedAttack = true;
        }
    }
}
