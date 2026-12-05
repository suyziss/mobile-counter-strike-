# Automated Core scene

The Unity Editor bootstrap in `Assets/MobileStrike/Editor/CoreSceneBootstrap.cs` creates a playable baseline scene automatically when the project opens in the Editor or in batch mode.

It creates:
- A basic 3D arena with cover blocks.
- A first-person player using CharacterController.
- Main camera and camera driver.
- On-screen movement joystick, look area, sprint and jump controls.
- PlayerSettings asset.
- An enabled `CoreTest` scene entry in Editor Build Settings.

To regenerate manually in Unity Editor, use **Mobile Strike → Generate Core Test Scene**.

## Android build

The GitHub Actions workflow runs on pushes to `main` and can also be started manually. Configure these repository Actions secrets before the Unity build can authenticate:

- `UNITY_LICENSE`
- `UNITY_EMAIL`
- `UNITY_PASSWORD`

The workflow produces an APK artifact named `MobileStrike-Android-APK`. A successful workflow run and uploaded artifact are required before the APK can be considered built.

## Known first-build validation

This is the first automated Unity scene/build pass. Unity 6 package resolution, license activation, and Android toolchain compatibility are validated by the actual Actions run; any failure should be fixed from its logs before release.
