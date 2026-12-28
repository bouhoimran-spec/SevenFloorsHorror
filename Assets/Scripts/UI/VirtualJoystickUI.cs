using UnityEngine;
using UnityEngine.EventSystems;

namespace SevenFloorsHorror.UI
{
    /// <summary>
    /// Smooth semi-transparent virtual joystick modeled after mobile battle royale games (e.g. Free Fire).
    /// Feeds normalized movement input directly into PlayerController.
    /// </summary>
    public class VirtualJoystickUI : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("References")]
        public RectTransform Background;
        public RectTransform Handle;
        public Player.PlayerController Player;

        [Header("Settings")]
        public float HandleRange = 45f;

        public Vector2 InputDirection { get; private set; }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (Background == null || Handle == null) return;

            Vector2 localPoint;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(Background, eventData.position, eventData.pressEventCamera, out localPoint))
            {
                Vector2 normalized = localPoint / HandleRange;
                InputDirection = normalized.magnitude > 1f ? normalized.normalized : normalized;
                Handle.anchoredPosition = InputDirection * HandleRange;

                if (Player != null)
                    Player.SetMobileMove(InputDirection);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            InputDirection = Vector2.zero;
            if (Handle != null)
                Handle.anchoredPosition = Vector2.zero;

            if (Player != null)
                Player.SetMobileMove(Vector2.zero);
        }
    }
}
