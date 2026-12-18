using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArenaSurvivor
{
    /// <summary>Touch joystick that forwards normalized input to PlayerMotor.</summary>
    [DisallowMultipleComponent]
    public sealed class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private PlayerMotor playerMotor;
        [SerializeField, Min(1f)] private float handleTravel = 65f;

        private Vector2 input;

        public void Configure(RectTransform baseRect, RectTransform handleRect, PlayerMotor motor)
        {
            background = baseRect;
            handle = handleRect;
            playerMotor = motor;
        }

        public void OnPointerDown(PointerEventData eventData) { OnDrag(eventData); }

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null || handle == null || playerMotor == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
                return;

            Vector2 halfSize = background.rect.size * 0.5f;
            // The background pivot is bottom-left in the generated HUD, so shift
            // local coordinates to its centre before normalizing the circular pad.
            Vector2 centeredPoint = localPoint - halfSize;
            Vector2 normalized = new Vector2(
                halfSize.x > 0f ? centeredPoint.x / halfSize.x : 0f,
                halfSize.y > 0f ? centeredPoint.y / halfSize.y : 0f);
            input = Vector2.ClampMagnitude(normalized, 1f);
            handle.anchoredPosition = input * handleTravel;
            playerMotor.SetMoveInput(input);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            input = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (playerMotor != null) playerMotor.SetMoveInput(Vector2.zero);
        }

        private void OnDisable()
        {
            input = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (playerMotor != null) playerMotor.SetMoveInput(Vector2.zero);
        }
    }
}
