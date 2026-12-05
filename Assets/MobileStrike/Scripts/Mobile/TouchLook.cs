using UnityEngine;
using UnityEngine.EventSystems;

namespace MobileStrike.Mobile
{
    public sealed class TouchLook : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private int activePointerId = int.MinValue;
        private Vector2 previousPosition;

        public Vector2 LookDelta { get; private set; }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue) return;
            activePointerId = eventData.pointerId;
            previousPosition = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId) return;
            Vector2 current = eventData.position;
            LookDelta += current - previousPosition;
            previousPosition = current;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == activePointerId)
                activePointerId = int.MinValue;
        }

        public Vector2 ConsumeDelta()
        {
            Vector2 result = LookDelta;
            LookDelta = Vector2.zero;
            return result;
        }

        private void OnDisable()
        {
            activePointerId = int.MinValue;
            LookDelta = Vector2.zero;
        }
    }
}
