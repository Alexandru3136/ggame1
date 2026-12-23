# Release builds

`.github/workflows/builds.yml` makes two kinds of build:

| | Test build | Release build |
|---|---|---|
| When | every push to the default branch, or *Run workflow* | a `v*` tag, or *Run workflow* with **release** ticked |
| Android | `CatConveyor.apk`, for the emulator and phones | `CatConveyor-upload.aab`, for the Play Console, and `android-symbols` |
| iOS | Xcode project for the simulator, compiled on a Mac runner | `iOS-release`: Xcode project for iPhones; with the Apple secrets, also `CatConveyor.ipa`, uploaded to TestFlight |
| `TEST_BUILD` | yes: simulated store and ads stand in when the real ones do not answer | **never**: the build fails if the define is there |
| Android key | the CI test key (`ci-debug`) | the **upload key**; the build fails without it |

*Run workflow* with **iphone** ticked makes neither: only `Purrloop-unsigned.ipa`, a test build to try on
your own iPhone without a paid Apple account ([IPHONE.md](IPHONE.md)).

The game writes `Purrloop <version>, test build.` or `... release build.` to the log when it
starts (`adb logcat -s Unity`).

## Icon and app settings

`Assets/Editor/CiBranding.cs` sets the icon and the company name ("Ghem Games"), and starts
the game without the Unity splash.

- **Your art:** put PNGs in `Assets/Branding/`, all 1024 × 1024:
  - `icon.png`: the full icon, used for iOS and older Android launchers;
  - `icon_background.png` and `icon_foreground.png`: Android's adaptive icon. The foreground is
    transparent around the subject, which must stay inside the middle 66%, since launchers crop
    the edges to their own shape.
- **Until then** each build draws a placeholder: the game's ginger cat face on the sky blue.
- **Store listings** need their own icon uploads: 512 × 512 for Play, 1024 × 1024 for the App Store.
  The same `icon.png` works for both.

iOS builds run on iPhone and iPad, full screen and portrait only, from iOS 15. Every build tells
App Store Connect that the game uses no encryption beyond the system's, so TestFlight does not ask.

## Privacy policy and support in the app

Both stores require the privacy policy to be reachable inside the app. Add two repository variables
(*Settings > Secrets and variables > Actions > Variables*):

- `PRIVACY_POLICY_URL`: the published policy (MAX's consent flow uses it too, see `docs/ADS.md`);
- `SUPPORT_EMAIL`: the address players write to.

Crash reports need one more variable, `SENTRY_DSN`, and readable native crashes the secret
`SENTRY_AUTH_TOKEN` with the variable `SENTRY_PROJECT`; see `docs/CRASHES.md`. Android release builds
also need `GOOGLE_PLAY_PUBLIC_KEY`, the license key purchases are checked against; see `docs/BILLING.md`.

`Assets/Editor/CiLinks.cs` writes them into the build. Settings then shows "Politica de
confidențialitate" and "Contact" rows; the first-launch statistics card links the policy too.
Without them the rows are hidden, and a release build warns in its log. Settings always shows
the credits (fonts under the SIL Open Font License) and the version.

## Versions

GameCI works the version out from the git tags, and `CiBuild` applies it:

- **Version name** (`bundleVersion`): the last `vX.Y` tag plus the commits since it. With tag
  `v1.0` and 3 commits after it, the version is `1.0.3`. Without any tag it is `0.0.<commits>`.
- **Version code** (Android `versionCode`, iOS build number):
  `major * 1000000 + minor * 1000 + patch`. It goes up with every commit and every new tag, so
  each upload has a higher code than the last, as both stores require.

To release: tag the commit and push the tag, e.g. `git tag v1.0` then `git push origin v1.0`.

## Android: the upload key (once)

Play signs the published app with its own key (Play App Signing). The upload key only proves
that uploads come from you. If it is lost, Play support can reset it.

1. Make the key on your PC. `keytool` comes with Java or Android Studio:

   ```powershell
   keytool -genkeypair -v -keystore upload.keystore -alias upload -keyalg RSA -keysize 2048 -validity 10000
   ```

   Use the same password for the keystore and the key. Keep `upload.keystore` and the password
   in a safe place, outside the repository, with a backup.
2. In GitHub, *Settings > Secrets and variables > Actions*, add:
   - `ANDROID_UPLOAD_KEYSTORE_BASE64`: the file as base64; in PowerShell,
     `[Convert]::ToBase64String([IO.File]::ReadAllBytes("upload.keystore"))`;
   - `ANDROID_UPLOAD_KEYSTORE_PASS`: its password;
   - `ANDROID_UPLOAD_KEY_ALIAS`: `upload` (the alias above).
3. In the Play Console, when you create the app, accept **Play App Signing**. The first bundle
   you upload registers the upload key.

**Trying the pipeline without the key:** *Run workflow* with **release** and **test_key** ticked
makes `CatConveyor-TEST-KEY-not-for-upload.aab`, signed with the CI test key. It is for checking
that a release bundle builds; Play would reject it as a wrong upload key once the real one is
registered.

## A release, step by step

1. **Changelog:** in `CHANGELOG.md`, rename **Unreleased** to the version and date, e.g.
   `## 1.0 (2027-01-15)`, and start a new empty **Unreleased** above it.
2. **Tag:** `git tag v1.0` then `git push origin v1.0`. The tag starts a release run.
3. **Builds:** when the run is green, download the artifacts (see below for each store).
4. **Internal test:** upload to Play internal testing and TestFlight. Run the device checks in
   [QA.md](QA.md) on those builds.
5. **What's new:** paste the version's player lines from `CHANGELOG.md` into both stores, in
   Romanian and English at least.
6. **Roll out slowly:**
   - **Play:** promote to production with a staged rollout: 10%, then 50% after two days, then
     100%. Before each step, look at the crash-free rate in Sentry and the ANR and crash rates
     in *Play Console > Android vitals*. *Halt rollout* stops it if they get worse.
   - **App Store:** submit for review with *Phased Release for Automatic Updates*, which spreads
     the update over 7 days and can be paused.
7. **Hotfix:** fix on the default branch and add the line to **Unreleased**. Then either tag the
   next version (`v1.1`), or run *Actions > Builds > Run workflow* with **release** ticked: the
   version is then `1.0.<commits since v1.0>`, and its code is higher than the last upload's.

### Code size

- **IL2CPP stripping** is pinned at *Minimal* (`CiBuild`), so the store, ad and crash SDKs keep
  the code they reach by reflection. A higher level needs a `link.xml` for each SDK and a full
  device pass.
- **R8 minify** (shrinking the Java and Kotlin code) is off, Unity's default. The game's own Java
  code is tiny; most of it is the SDKs', and a wrongly shrunk SDK class fails only on a phone, at
  the purchase or ad that uses it. Turn it on only with a full [QA.md](QA.md) device pass.

## Android: upload

1. Download `CatConveyor-upload.aab` and `android-symbols` from the run.
2. In the Play Console, *Testing > Internal testing > Create new release*, upload the bundle.
3. Under the release, *App bundle explorer > Downloads > Native debug symbols*, upload the
   symbols zip, so crash reports show function names.
4. Before promoting the release past internal testing, run the device checks in [QA.md](QA.md)
   on the internal test build.

The build pins `targetSdkVersion` 36, which Play requires since 31 August 2026, and
`minSdkVersion` 25 (Android 7.1), the lowest Unity 6.3 supports.

## Countries: not Belgium

Belgium was left out because its Gaming Commission treats loot boxes paid for with bought currency
as illegal gambling. Capsules now open only with yarn won in levels, and nothing random is sold
([AGE_RATING.md](AGE_RATING.md)), so that reason is gone. Keep Belgium out until a lawyer confirms it.

- **Play Console:** *Production > Countries / regions*: add every country you want except
  Belgium. Each testing track has its own list; leave Belgium out there too.
- **App Store Connect:** *Pricing and Availability > Country or Region Availability*: untick
  Belgium.

## iOS

A release run makes `iOS-release`, an Xcode project for iPhones without `TEST_BUILD`. With the
Apple secrets below, the run also signs it, keeps `CatConveyor.ipa` as an artifact and uploads it
to TestFlight (the *Sign and upload to TestFlight* job). Without them that job only leaves a notice.

### Setting up the TestFlight upload (once)

You need a paid Apple Developer account; no Mac. The commands run in Git Bash, which has `openssl`.

1. **App ID and app record:** in *Certificates, Identifiers & Profiles > Identifiers*, register
   the bundle id `com.ghemgames.purrloop`. In App Store Connect,
   *Apps > +*, create the app with that bundle id.
2. **Distribution certificate:** make a private key and a request, in a folder outside the
   repository (`MSYS_NO_PATHCONV=1` keeps Git Bash from reading the subject as a path):

   ```sh
   MSYS_NO_PATHCONV=1 openssl req -new -newkey rsa:2048 -nodes -keyout dist.key -out dist.csr -subj "/CN=Ghem Games/emailAddress=you@example.com"
   ```

   In *Certificates > +*, pick **Apple Distribution**, upload `dist.csr` and download
   `distribution.cer`. Then join the two in a `.p12` with a password of your choice (the 3DES
   options are what the Mac keychain reads):

   ```sh
   openssl x509 -inform der -in distribution.cer -out dist.pem
   openssl pkcs12 -export -inkey dist.key -in dist.pem -out cert.p12 -keypbe PBE-SHA1-3DES -certpbe PBE-SHA1-3DES -macalg sha1
   ```

   Keep `dist.key` and `cert.p12` safe and out of git; whoever has them can sign as you.
3. **Profile:** in *Profiles > +*, pick **App Store Connect** (distribution), the App ID and the
   certificate, and download the `.mobileprovision`.
4. **App Store Connect key:** in App Store Connect, *Users and Access > Integrations > App Store
   Connect API*, generate a **Team key** with the **App Manager** role. Note its Key ID and the
   Issuer ID above the list, and download the `.p8` (only once).
5. **Secrets** (*Settings > Secrets and variables > Actions > Secrets*):

   | Secret | Value |
   |---|---|
   | `IOS_DIST_CERT_P12_BASE64` | `base64 -i cert.p12` (on Windows: `[Convert]::ToBase64String([IO.File]::ReadAllBytes("cert.p12"))`) |
   | `IOS_DIST_CERT_PASSWORD` | the `.p12` password |
   | `IOS_PROVISIONING_PROFILE_BASE64` | the `.mobileprovision`, in base64 the same way |
   | `APP_STORE_CONNECT_KEY_ID` | the key's Key ID |
   | `APP_STORE_CONNECT_ISSUER_ID` | the Issuer ID |
   | `APP_STORE_CONNECT_KEY_P8` | the whole `.p8` file, as text |

### How a run signs it

- The Unity build reads the team and the profile's id from the profile (`ci/ios-profile.py`) and
  `CiIosSigning` sets the project to manual signing with **Apple Distribution** and that profile.
  The run fails if the profile is not an App Store one or has expired.
- On macOS the job installs the certificate in a keychain of its own and the profile, archives,
  exports the IPA with the build's symbols, and uploads it with `xcrun altool` and the key. The
  keychain and the key are removed at the end.
- The build number is the run's version code, so each upload is higher than the last. The build
  shows in TestFlight after Apple's processing (usually 10–30 minutes); the export compliance
  question is already answered in the build.
- Each year: the certificate and the profile expire. Make new ones and replace the three `IOS_*`
  secrets.

### By hand, without the secrets

Open `iOS-release` on a Mac: run `pod install`, open `Unity-iPhone.xcworkspace`, pick your team,
then *Product > Archive* and *Distribute App*.
