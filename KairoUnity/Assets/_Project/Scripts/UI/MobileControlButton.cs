using UnityEngine;
using UnityEngine.EventSystems;

namespace Kairo.UI
{
    public enum MobileButtonAction { Jump, Attack, Sprint }

    /// <summary>Botões touch. Sprint é mantido enquanto o dedo estiver pressionado.</summary>
    public sealed class MobileControlButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private Kairo.Player.PlayerInputReader inputReader;
        [SerializeField] private MobileButtonAction action;

        public void Configure(Kairo.Player.PlayerInputReader reader, MobileButtonAction buttonAction)
        {
            inputReader = reader;
            action = buttonAction;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (inputReader == null)
                return;

            switch (action)
            {
                case MobileButtonAction.Jump:
                    inputReader.QueueJump();
                    break;
                case MobileButtonAction.Attack:
                    inputReader.QueueAttack();
                    break;
                case MobileButtonAction.Sprint:
                    inputReader.SetVirtualSprint(true);
                    break;
            }
        }

        public void OnPointerUp(PointerEventData eventData) { ReleaseHeldAction(); }
        public void OnPointerExit(PointerEventData eventData) { ReleaseHeldAction(); }

        private void OnDisable()
        {
            ReleaseHeldAction();
        }

        private void ReleaseHeldAction()
        {
            if (inputReader != null && action == MobileButtonAction.Sprint)
                inputReader.SetVirtualSprint(false);
        }
    }
}
