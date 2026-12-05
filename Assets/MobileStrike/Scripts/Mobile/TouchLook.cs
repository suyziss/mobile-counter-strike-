using UnityEngine;
using UnityEngine.EventSystems;

namespace MobileStrike.Mobile
{
    public sealed class TouchLook : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        private int activePointerId = int.MinValue;
        private Vector2 previousPosition;

        public Vector2 LookDelta { get; private set; }

        private void LateUpdate() => LookDelta = Vector2.zero;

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

        private void OnDisable()
        {
            activePointerId = int.MinValue;
            LookDelta = Vector2.zero;
        }
    }
}
