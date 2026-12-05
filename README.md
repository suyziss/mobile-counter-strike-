# Mobile Strike

An original Android-first tactical FPS prototype built with Unity 6, C#, and URP. The project uses original project code and a generated test arena; it does not include Counter-Strike assets or branding.

## Current milestone

- First-person movement with CharacterController.
- Touch look, virtual movement joystick, sprint and jump controls.
- Automatically generated CoreTest scene.
- GitHub Actions Android APK workflow.

## Build requirements

- Unity 6 (6000.0.0f1) with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
- GitHub Actions secrets: `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD`.

The workflow runs on pushes to `main` and via manual `workflow_dispatch`. On success, download the `MobileStrike-Android-APK` artifact from the Actions run.

**Build status:** source and automation are committed; an APK is only available after a successful Actions run uploads the artifact.
