using UnityEngine;

namespace MobileStrike.Player
{
    [CreateAssetMenu(menuName = "Mobile Strike/Player Settings", fileName = "PlayerSettings")]
    public sealed class PlayerSettings : ScriptableObject
    {
        [Header("Movement")]
        [Min(0.1f)] public float walkSpeed = 4.2f;
        [Min(0.1f)] public float sprintSpeed = 6.2f;
        [Min(0.1f)] public float jumpHeight = 1.15f;
        [Min(0.1f)] public float gravity = 20f;

        [Header("Look")]
        [Min(0.01f)] public float lookSensitivity = 0.12f;
        [Range(30f, 89f)] public float verticalLookLimit = 80f;
        public bool invertLookY;

        private const string SensitivityKey = "ms_look_sensitivity";

        public float GetSensitivity()
        {
            return PlayerPrefs.GetFloat(SensitivityKey, lookSensitivity);
        }

        public void SetSensitivity(float value)
        {
            lookSensitivity = Mathf.Clamp(value, 0.01f, 1f);
            PlayerPrefs.SetFloat(SensitivityKey, lookSensitivity);
            PlayerPrefs.Save();
        }
    }
}
