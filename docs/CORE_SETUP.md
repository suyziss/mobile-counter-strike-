# Core scene setup

The repository contains the Core scripts and Android build workflow. Unity scene and prefab assets should be authored and serialized by the Unity Editor to avoid invalid hand-written scene data.

1. Open the repository with Unity 6 (6000.0 LTS).
2. Install Android Build Support, Android SDK & NDK Tools, and OpenJDK from Unity Hub.
3. Create a scene named `CoreTest` under `Assets/MobileStrike/Scenes`.
4. Add a Plane and a few Cube objects as a simple test arena.
5. Create a Player object at (0, 1, 0), add a CharacterController, PlayerController, and PlayerCamera.
6. Add a Camera as a child of Player at local position (0, 1.6, 0). Assign it as PlayerCamera's camera pivot.
7. Create a PlayerSettings asset using Assets → Create → Mobile Strike → Player Settings.
8. Create a Canvas (Screen Space - Overlay), EventSystem, joystick background + handle, and a transparent right-side look panel. Add VirtualJoystick and TouchLook respectively.
9. Add MobileHUD to a scene object and assign the joystick and look area. Assign MobileHUD and PlayerSettings to the player scripts.
10. Connect the sprint UI button's PointerDown/PointerUp events to MobileHUD.SetSprint(true/false), and the jump button's OnClick to MobileHUD.RequestJump.
11. Save the scene and add it to Build Settings / Build Profiles.

The look panel and joystick must be separate UI raycast targets. Set the Canvas Scaler to Scale With Screen Size. Use a portrait-independent landscape layout.

For editor testing, use a temporary keyboard/mouse input adapter or test with touch simulation. The first Core milestone targets Android touch input.
