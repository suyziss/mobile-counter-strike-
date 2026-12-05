# Automated Android build

The GitHub Actions workflow builds an ARM64 Android APK with Unity 6.

## What CI does

1. Opens the Unity project with Unity 6.0.23f1.
2. Generates the `CoreTest` scene if it is missing.
3. Configures Android package ID `com.suyziss.mobilestrike`, minimum Android API 26, ARM64 architecture, and IL2CPP.
4. Builds `build/Android/MobileStrike.apk`.
5. Verifies that the APK exists and is non-empty, then uploads the `MobileStrike-Android-APK` artifact.

The scene generator is invoked by a dedicated Unity build method, rather than relying only on an Editor startup callback.

## Required GitHub secrets

Configure these repository Actions secrets:

- `UNITY_LICENSE` — activated Unity license file contents.
- `UNITY_EMAIL` — Unity account email.
- `UNITY_PASSWORD` — Unity account password.

The workflow checks that all three secrets exist before starting Unity and prints a direct error if any are missing.

## Starting a build

The workflow starts on pushes to `main` and can also be started manually from the Actions tab using **Build Android APK → Run workflow**.

An APK is considered available only when the workflow completes successfully and the artifact is uploaded.
