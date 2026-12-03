using UnityEngine;
using UnityEngine.EventSystems;

namespace Kairo.UI
{
    /// <summary>Analógico virtual de toque. Associe Input Reader e Knob pelo Inspector.</summary>
    public sealed class MobileVirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform knob;
        [SerializeField] private Kairo.Player.PlayerInputReader inputReader;
        [SerializeField, Min(10f)] private float radius = 86f;

        private RectTransform root;
        private Camera eventCamera;

        private void Awake()
        {
            root = transform as RectTransform;
            if (root == null)
                enabled = false;
        }

        public void Configure(Kairo.Player.PlayerInputReader reader, RectTransform knobTransform)
        {
            inputReader = reader;
            knob = knobTransform;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            eventCamera = eventData.pressEventCamera;
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (root == null || inputReader == null)
                return;

            Vector2 localPoint;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                root, eventData.position, eventCamera, out localPoint))
                return;

            Vector2 value = Vector2.ClampMagnitude(localPoint / radius, 1f);
            inputReader.SetVirtualMove(value);
            if (knob != null)
                knob.anchoredPosition = value * radius;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (inputReader != null)
                inputReader.SetVirtualMove(Vector2.zero);
            if (knob != null)
                knob.anchoredPosition = Vector2.zero;
        }

        private void OnDisable()
        {
            if (inputReader != null)
                inputReader.SetVirtualMove(Vector2.zero);
            if (knob != null)
                knob.anchoredPosition = Vector2.zero;
        }
    }
}
