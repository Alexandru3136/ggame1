# Automatic builds

`.github/workflows/builds.yml` builds the game with Unity on GitHub, without a local Unity or a Mac.
These are test builds; store builds are described in [RELEASE.md](RELEASE.md).

- **Android:** an APK for phones (ARM64) and the emulator (x86-64), to download and install.
- **iOS:** an Xcode project for the iOS simulator, then compiled by Xcode on a macOS runner
  (free for public repositories). This proves the iOS build and its native plugin compile; a
  real iPhone or TestFlight needs an Apple Developer account and signing, added later.

The repository holds only scripts, so each job first makes a Unity project from them: the
packages in `ci/unity-manifest.json`, no tests (they run with `dotnet` in CI), and an empty
scene where `Bootstrap` starts the game. `Assets/Editor/CiBuild.cs` sets the player settings in
code (name, package name, portrait, IL2CPP), and `CiGraphics.cs` makes a URP asset and keeps the
URP Lit and Unlit shaders, which the game only finds by name, in the build.

## Set it up once

No Unity Editor is needed on your PC, only the free Unity Hub to activate the license:

1. Create a free Unity account (id.unity.com) and install **Unity Hub** (unity.com/download);
   skip installing an Editor. In Hub, *Preferences > Licenses > Add > Get a free personal
   license*. This writes the license file used below.
2. In the repository on GitHub, *Settings > Secrets and variables > Actions > New repository
   secret*, add:
   - `UNITY_LICENSE`: the whole content of `C:\ProgramData\Unity\Unity_lic.ulf`;
   - `UNITY_EMAIL` and `UNITY_PASSWORD`: your Unity account;
   - optional, `MAX_SDK_KEY` and the ad variables in [ADS.md](ADS.md): without them the builds
     have no real ads, only the simulated ones;
   - optional, `ANDROID_KEYSTORE_BASE64` and `ANDROID_KEYSTORE_PASS`: a test signing key (alias
     `ci-debug`) as base64, and its password. With them every APK has the same signature and
     installs over the last one; without them each build signs with a new debug key, so the old
     app must be uninstalled first. It is not the Play Store upload key, which release builds
     use ([RELEASE.md](RELEASE.md)).

   Secrets are never shown in logs and are not given to pull requests from forks. Without them
   the workflow skips its builds with a notice instead of failing.
3. `UNITY_VERSION` in the workflow is `6000.3.28f1` (Unity 6.3 LTS). Another one must have
   both GameCI images on Docker Hub (`unityci/editor`, tags `ubuntu-<version>-android-3` and
   `-ios-3`), and must not be an Extended LTS build (such as late `6000.0` ones): those need
   an Industry or Enterprise license, so a Personal license fails to activate.

## Run it and get the builds

- It runs on every push to the default branch (`claude/cat-conveyor-core`) and to `main`. To
  run it on any branch: *Actions > Builds > Run workflow*.
- It also runs on pull requests that change code only Unity compiles: `Assets/Scripts/Billing`,
  `AdsMax`, `Integrations` and `Rendering`, `Assets/Editor`, `ci/unity-manifest.json` and the
  workflow itself. The `dotnet` compile check in `ci.yml` cannot see that code: it builds against
  Unity 2021.3 reference assemblies, without the store, MAX or URP packages.
- A run takes about 20–40 minutes. The Unity `Library` folder is cached: only the default
  branch saves it (about 3.3 GB for both platforms, against GitHub's 10 GB per repository), and
  every run starts from the newest one.
- When it finishes, the run page lists the artifacts: **CatConveyor.apk**, downloaded as the APK
  itself, to install as in `ANDROID.md`, and **iOS** (the Xcode project, zipped).
  Artifacts are kept 14 days.
