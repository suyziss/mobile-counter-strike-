# Mobile Strike

An original Android-first tactical FPS prototype built with Unity 6 and C#. The repository contains original project code and a generated test arena; it does not include Counter-Strike assets or branding.

## Current milestone

- First-person movement using CharacterController.
- Touch look, virtual movement joystick, sprint and jump controls.
- CI-generated CoreTest scene.
- GitHub Actions build configured for Android ARM64 and IL2CPP.

## Android APK build

Unity version: `6000.0.23f1`.

Add these repository Actions secrets:

- `UNITY_LICENSE`
- `UNITY_EMAIL`
- `UNITY_PASSWORD`

The workflow starts on pushes to `main` and via manual `workflow_dispatch`. On success, download the `MobileStrike-Android-APK` artifact from the Actions run.

**Build status:** the build pipeline is configured in source. An APK is not available until GitHub Actions completes successfully and uploads the artifact.
