using UnityEngine;
using MobileStrike.Mobile;

namespace MobileStrike.Player
{
    public sealed class PlayerCamera : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private MobileHUD mobileHUD;
        [SerializeField] private PlayerSettings settings;

        private float pitch;

        private void Awake()
        {
            if (cameraPivot == null && Camera.main != null) cameraPivot = Camera.main.transform;
        }

        private void LateUpdate()
        {
            if (cameraPivot == null || mobileHUD == null || settings == null) return;

            Vector2 delta = mobileHUD.ConsumeLookInput() * settings.GetSensitivity();
            float yInput = settings.invertLookY ? delta.y : -delta.y;

            pitch = Mathf.Clamp(pitch + yInput, -settings.verticalLookLimit, settings.verticalLookLimit);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            transform.Rotate(Vector3.up, delta.x, Space.World);
        }
    }
}
