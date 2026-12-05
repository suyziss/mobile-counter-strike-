using UnityEngine;

namespace MobileStrike.Mobile
{
    public sealed class MobileHUD : MonoBehaviour
    {
        public VirtualJoystick MovementJoystick;
        public TouchLook LookArea;

        public bool SprintHeld { get; private set; }
        public bool JumpRequested { get; private set; }

        public Vector2 MoveInput => MovementJoystick != null ? MovementJoystick.Value : Vector2.zero;
        public Vector2 ConsumeLookInput() => LookArea != null ? LookArea.ConsumeDelta() : Vector2.zero;

        public void SetSprint(bool held) => SprintHeld = held;
        public void RequestJump() => JumpRequested = true;

        public bool ConsumeJumpRequest()
        {
            bool requested = JumpRequested;
            JumpRequested = false;
            return requested;
        }
    }
}
