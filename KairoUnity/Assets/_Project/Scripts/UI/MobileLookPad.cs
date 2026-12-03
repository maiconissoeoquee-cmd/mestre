using UnityEngine;
using UnityEngine.EventSystems;

namespace Kairo.UI
{
    /// <summary>Área de arraste que gira a câmera em telas touch.</summary>
    public sealed class MobileLookPad : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        [SerializeField] private Kairo.Player.PlayerInputReader inputReader;
        [SerializeField, Range(0.05f, 2f)] private float sensitivity = 0.8f;

        public void Configure(Kairo.Player.PlayerInputReader reader)
        {
            inputReader = reader;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // O primeiro toque apenas posiciona a área; não gira a câmera bruscamente.
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (inputReader != null)
                inputReader.AddVirtualLook(eventData.delta * sensitivity);
        }
    }
}
