using UnityEngine;
using MobileStrike.Mobile;

namespace MobileStrike.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private CharacterController characterController;
        [SerializeField] private MobileHUD mobileHUD;
        [SerializeField] private PlayerSettings settings;

        private float verticalVelocity;

        private void Awake()
        {
            if (characterController == null)
                characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (mobileHUD == null || settings == null || characterController == null) return;

            Vector2 input = Vector2.ClampMagnitude(mobileHUD.MoveInput, 1f);
            Vector3 move = transform.right * input.x + transform.forward * input.y;
            float speed = mobileHUD.SprintHeld ? settings.sprintSpeed : settings.walkSpeed;

            if (characterController.isGrounded)
            {
                if (verticalVelocity < 0f) verticalVelocity = -2f;
                if (mobileHUD.ConsumeJumpRequest())
                    verticalVelocity = Mathf.Sqrt(settings.jumpHeight * 2f * settings.gravity);
            }
            else
            {
                mobileHUD.ConsumeJumpRequest();
            }

            verticalVelocity -= settings.gravity * Time.deltaTime;
            Vector3 velocity = move * speed;
            velocity.y = verticalVelocity;
            characterController.Move(velocity * Time.deltaTime);
        }
    }
}
