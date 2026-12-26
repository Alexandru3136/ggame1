# Release readiness audit: Purrloop

Audit date: 2026-12-11, table brought up to date on 2026-12-21. Branch: `claude/real-ads` (HEAD `ca34003`, plus an uncommitted 4-line fix in
`Assets/Editor/CiAds.cs`). Scope: everything the game still lacks before a public release on Google
Play and the App Store. I checked the docs' claims against the code. Line numbers refer to the files as
they are on this branch.

## Where it stands (2026-12-21)

Most of the code work below is done; the table says what is left of each finding, and the sections
keep the original evidence. What still blocks a release is mostly the owner's: accounts, the upload
key, the icon and art, the privacy policy, store listings and declarations, the monetization
back-ends, and the secrets (`SENTRY_*`, `GA_*`, the Apple signing ones). Dev work still open:
a TalkBack/VoiceOver pass on phones (m8), more mechanics and content (M13), and profiling on a
low-end phone (M5).

## Verdict

The core game is in good shape. The rules engine is pure and tested. The level catalog has no end and is
calibrated by bots (I re-ran the quick audit: 0 failures, levels 1–200 all in band). Saves are written
through a temp file and loaded leniently. Ads and IAP sit behind clean switches.

It is not yet a releasable product. No build can go to either store today:

- CI makes only test builds: a debug-signed Android APK with `TEST_BUILD` (which turns on a free
  simulated store) and an unsigned iOS simulator build.
- There is no version scheme, no app icon, no published privacy policy and no in-app link to one.
- None of the store, ad-network or legal setup is done.

Past the store gates, the product is still a prototype in its presentation (placeholder procedural faces,
synthesized placeholder sounds, no music, Romanian only). It also has no way to learn from live players:
no crash reporting, no remote analytics in the builds, and no remote config.

Most blockers are small code changes (a release build path) plus owner tasks: accounts, keys, art and
legal text.

## How this was checked

- I read every editor script, the workflows, the package manifest, all of `Assets/Scripts/Game`, the
  Billing, AdsMax and Integrations code, and the Core save, meta, ads and generation code.
- `dotnet run -c Release --project tools/LevelAudit -- quick`: 0 failures, 0 out-of-band selections.
  Generation time per level: avg 25 ms and max 135 ms (normal), max 105 ms (super hard), on a desktop
  x64 CPU.
- `gh run list` / `gh run view --log` on the last successful Builds run (48652510723):
  - GameCI computes `Using android versionCode 161`, but `CiBuild` never reads it.
  - The Android SDK target API is "auto detected", with build-tools 36.0.0.
  - The iOS build targets only the simulator.
  - The last Builds run on `claude/real-ads` (48673791104) **failed**.
- Not done: no device run, no profiling, no Unity Editor session. Items marked *verify* need a device or
  Editor check.

Severity:
- **BLOCKER**: cannot ship (store rejection, legal exposure or serious user harm).
- **MAJOR**: ships, but will likely hurt reviews, revenue or retention.
- **MINOR**: polish.

Who: **Dev** = can be done in code. **Owner** = needs accounts, money, art, legal text or decisions.

Size: S ≈ under a day, M ≈ 1–3 days, L ≈ a week or more.

---

## Findings table

| ID | Sev | Area | Finding | Who | Size |
|---|---|---|---|---|---|
| B1 | BLOCKER | Build | Done: a `v*` tag (or *release* in *Run workflow*) makes release builds without `TEST_BUILD`; the build fails if the define is there (`CiBuild`, `docs/RELEASE.md`) | Dev | M |
| B2 | BLOCKER | Android | Done: release builds make `CatConveyor-upload.aab` with native symbols | Dev | S |
| B3 | BLOCKER | Android | Done in code: release builds sign with the upload key and fail without it. Owner: make the key, add its secrets, accept Play App Signing (`docs/RELEASE.md`) | Owner | S |
| B4 | BLOCKER | Build | Done: `bundleVersion` from the `vX.Y` tag, `versionCode` and iOS `buildNumber` from the run (`CiBuild`) | Dev | S |
| B5 | BLOCKER | iOS | Done in code: a release run signs the iPhone build with the Apple Distribution certificate and uploads it to TestFlight (`CiIosSigning`, `ci/ios-profile.py`, `docs/RELEASE.md`). Owner: the Apple Developer account, the certificate, profile and App Store Connect key, and their six secrets | Owner + Dev | M |
| B6 | BLOCKER | Art | Done in code: `CiBranding` sets the icons, adaptive included, and draws a placeholder until `Assets/Branding/` has the art. Owner: the icon art | Owner | S |
| B7 | BLOCKER | Legal | Done in code: Settings and the consent card link the policy and support from `PRIVACY_POLICY_URL` / `SUPPORT_EMAIL` (`CiLinks`). Owner: finish `docs/PRIVACY.md` (date, contact, GDPR check), publish it, set the variables | Owner | S |
| B8 | BLOCKER | Store | Listing texts and pictures are made (`docs/STORE_LISTING.md`). Open: no store listings, console declarations, content rating or data-safety/privacy labels; new Play personal accounts need a 14-day closed test with 12 testers | Owner | L |
| B9 | BLOCKER | Monetization | Open: production ad and IAP back-ends (MAX key and units, AdMob UMP message, app-ads.txt, products, payment and tax agreements, `GOOGLE_PLAY_PUBLIC_KEY`) | Owner | M |
| B10 | BLOCKER | Ads | Done: MAX 8.7.1 is in every build, and Builds on the default branch are green; real ads still to try on a device with the owner's MAX key | Dev | S |
| M1 | MAJOR | Ops | Done in code: Sentry in every build, and release builds upload their native symbols (`docs/CRASHES.md`). Owner: `SENTRY_DSN`, and `SENTRY_AUTH_TOKEN` with `SENTRY_PROJECT` for the symbols | Dev + Owner | M |
| M2 | MAJOR | Ops | Done in code: GameAnalytics is in every build, keys from CI secrets, sales as business events (`docs/ANALYTICS.md`). Still to do: the owner's GameAnalytics games and the four `GA_*` secrets | Owner | S |
| M3 | MAJOR | Ops | Done for the economy, ad cadence and store values: GameAnalytics Remote Configs with today's values as defaults (`docs/ANALYTICS.md`). Difficulty bands stay fixed per version | Dev | M |
| M4 | MAJOR | Perf | Done: the next level builds in the background (`LevelPrefetch`) | Dev | S |
| M5 | MAJOR | Perf | Done in code: 60 fps, three graphics tiers (`GraphicsTiers`, `CiGraphics`). Open: profiling on a low-end phone (`docs/QA.md`, *Speed*) | Dev | M |
| M6 | MAJOR | Android | Done: the back button closes the open screen, pauses in play, and waits during an ad (`GameRunner.Back`); the smoke test presses it | Dev | S |
| M7 | MAJOR | Content | Done in code: six languages (RO, EN, ES, PT-BR, DE, FR), picked from the phone and in Settings, with each language's number format. Owner: a native check of the new languages | Dev + Owner | M |
| M8 | MAJOR | Art | Open: breed faces drawn by code "until the real art exists", the machine from primitives. The Unity splash is off and the company name set (`CiBranding`) | Owner | L |
| M9 | MAJOR | Audio | Done in code: clips in `Resources/Audio` replace the synthesized sounds, music has its own setting, the text says "Efectele sonore" (`docs/AUDIO.md`). The sounds and the tune are made by `tools/Sounds`, so they need no license | Owner + Dev | M |
| M10 | MAJOR | IAP | Done: the store reconnects after 2, 4, 8 … seconds, up to a minute, and when the store screen opens (`UnityPurchaseService`) | Dev | S |
| M11 | MAJOR | IAP | Done locally: Play receipts are checked against the license key (`ReceiptCheck`, `docs/BILLING.md`). No server validation | Dev | M |
| M12 | MAJOR | Data | Done for the backup: a load tries the save, then `save.bak`, then the temporary file, and keeps an unreadable save aside (`SaveFiles`). No cloud save | Dev | S (backup) / L (cloud) |
| M13 | MAJOR | Retention | Thin long-term loop: 8 crate mechanics (the padlock at level 23, the crate pile at 27, tied crates at 34, frozen crates at 52, fuse crates at 92, chameleon crates at 112), covered baskets at 41, double baskets at 75, chained baskets at 132, moving baskets at 152, rainbow baskets at 172, key crates at 192, twin crates at 212, blinking baskets at 232, turn crates at 252, color baskets at 272, glass crates at 292, portal crates at 312, two-color crates at 332, clock crates at 352, impatient baskets at 372, mixed baskets at 392, linked baskets at 412, two-layer crates at 432, a puppy on the belt at 452 and masked cats at 472, 24 breeds, 6 accessories to buy (a daily gift, daily missions, a weekly paw event, the cat road's chapters and local reminders are in: `DailyReward`, `Missions`, `PawWeek`, `Chapters`, `Reminders`) | Owner + Dev | L |
| M14 | MAJOR | Economy | A coin-priced Continue is in, and the economy values are remote configs (M3). Open: tune them with closed-test data | Owner + Dev | S |
| M15 | MAJOR | Ads | Ad-revenue (ILRD) tracking is in (`AdRevenue`, `ad_revenue`). Open: MAX has AppLovin demand only; adding networks and their adapters needs the owner's accounts | Owner + Dev | M |
| M16 | MAJOR | Legal | Paid loot boxes: decided to leave Belgium out of both stores (docs/RELEASE.md, *Countries*); the owner sets it in the consoles | Owner | S |
| M17 | MAJOR | iOS | Set in code: iPad full screen, ATT text in 6 languages, SKAdNetwork ids, export compliance (`CiBuild`, `CiIosPlist`). Open: verify on a device and in App Store Connect | Dev | S |
| M18 | MAJOR | Android | Target API 36 and min 25 are pinned (`CiBuild`); CI checks 16 KB pages and the Play Billing version on every test APK (`ci/check-apk.sh`) | Dev | S |
| M19 | MAJOR | Compliance | Audience and age rating undecided: the cartoon-cat look may "appeal to children"; no age gate; personalized ads | Owner | S |
| M20 | MAJOR | Store | Names chosen, Purrloop by Ghem Games (`com.ghemgames.purrloop`, fixed for good after the first upload); their trademark, store and domain checks still open | Owner | S |
| M21 | MAJOR | QA | Done for the logic: Core and Machine have EditMode tests; the store's and the ad SDK's logic (`BillingFlow`, `AdFlow`) and what a purchase gives (`Purchases`) moved to Core and are tested without the SDKs; CI runs a smoke test on an emulator, and `docs/QA.md` is the device plan. Left to the smoke test and device QA: the Unity views and the SDK adapters | Dev | M |
| m1 | MINOR | UI | Done: the top bar stays below the notch and the board above the bottom inset (`UiPanel.SafeBottom`, `CameraRig`) | Dev | S |
| m2 | MINOR | UI | Done: Settings has the language, the policy and contact links, the credits and the version | Dev | S |
| m3 | MINOR | IAP | Done: a toast says when a purchase failed, was cancelled or is pending (`PurchaseOutcome`) | Dev | S |
| m4 | MINOR | Text | Done: the No Ads text says it removes the ads between levels and the banner; rewarded ads stay | Dev | S |
| m5 | MINOR | Perf | Done: `analytics.jsonl` rotates past 512 KB; console logging only in test builds | Dev | S |
| m6 | MINOR | Economy | Done: daily resets follow a trusted clock (`TrustedClock`); a win streak is saved as ended on a loss, so killing the app does not keep it | Dev | S |
| m7 | MINOR | Onboarding | Done: lessons for the loss rule, each booster (free first use) and the meta screens; `tutorial_done` analytics. Still to run: the first-minute test with real players | Dev + Owner | M |
| m8 | MINOR | A11y | Done in code: color symbols, reduce motion, larger text (following the phone's font size) and screen-reader support for the screens and HUD (`ScreenReader`). Left: a TalkBack and VoiceOver pass on phones (`docs/QA.md`); the board is not read | Dev | M |
| m9 | MINOR | Tech | Done: crate taps are read in `Update`, and balls are pooled (`BallView.Pool`) | Dev | S |
| m10 | MINOR | Ops | Done: release docs and steps to a staged rollout (`docs/RELEASE.md`), `CHANGELOG.md`, `vX.Y` tags, Android symbols, company name, no splash, stripping pinned (R8 off on purpose) | Dev | S |
| m11 | MINOR | Privacy | Done: GDPR choices in the EU, a US-state "do not sell" switch elsewhere (`SetDoNotSell`), and a refunded No Ads is taken back (`Purchases`, `Revoked`) | Dev | S |
| m12 | MINOR | Growth | Local reminders and the in-app review prompt are in (`Reminders`, `ReviewAsk`). Open: no attribution SDK or remote push, an owner decision | Dev + Owner | M |

---

## 1. Build, signing and release pipeline

### B1: No release build; `TEST_BUILD` is in every build (BLOCKER, Dev, M)

**Evidence**
- `Assets/Editor/CiBuild.cs:70-72`: `AddDefine(target, "TEST_BUILD")` runs in `Common`, used by both
  `Android()` and `IosSimulator()`.
- `Assets/Scripts/Game/TestBuild.cs:10`: `TEST_BUILD` sets `TestBuild.On`.
- `Assets/Scripts/Game/Billing.cs:18` and `Assets/Scripts/Core/Meta/PurchaseSwitch.cs:241`: while the
  real store is not `Ready` (offline, store hiccup, products not live), purchases go to
  `FakePurchaseService`, which grants coins, No Ads and the starter pack **for free**.
- `Assets/Scripts/Game/AdNetwork.cs:17`: the same applies to the ads.
- `docs/BILLING.md` admits the release steps "are still to be added".

**Why it matters:** any artifact this pipeline makes is unfit for upload. If one were uploaded by
mistake, players would get free IAP.

**Fix:**
- Add `CiBuild.AndroidRelease()` and `CiBuild.IosRelease()` without `TEST_BUILD`.
- Add a `release.yml` workflow (manual dispatch or a `v*` tag) that calls them.
- Add a build-time guard that fails a release build if `TEST_BUILD` is in the defines, and log the
  build flavor at startup.
- Keep the current workflow for test builds.

### B2: APK instead of AAB (BLOCKER, Dev, S)

**Evidence**
- `CiBuild.cs:30`: `EditorUserBuildSettings.buildAppBundle = false`.
- `.github/workflows/builds.yml:83`: `androidExportType: androidPackage`.

**Fix:** in the release method set `buildAppBundle = true`, `androidExportType: androidAppBundle`, and
create symbols (`EditorUserBuildSettings.androidCreateSymbols = AndroidCreateSymbols.Public`) for
Play Console native crash symbolication. The x86-64 ABI can stay; the AAB splits per ABI.

### B3: Debug signing only (BLOCKER, Owner + Dev, S)

**Evidence**
- `.github/workflows/builds.yml:85-88`: keystore `ci-debug.keystore`, alias `ci-debug`.
- `CiBuild.cs:40-55`: without a keystore Unity signs with a new random debug key per build.
- `docs/BUILDS.md` says it "is not the Play Store upload key".

**Owner:** create an upload keystore and back it up offline (losing it means a support ticket to reset
it), enroll in Play App Signing, and add `ANDROID_UPLOAD_KEYSTORE_BASE64` / `_PASS` / `_ALIAS` secrets.

**Dev:** have the release job read those secrets; it must never fall back to a debug key.

### B4: No version scheme (BLOCKER, Dev, S)

**Evidence**
- Nothing in `Assets/Editor` sets `PlayerSettings.bundleVersion`, `Android.bundleVersionCode` or
  `iOS.buildNumber` (grep shows no matches).
- The CI log shows GameCI computing `Using android versionCode 161` and passing `-buildVersion` /
  `-androidVersionCode`. A custom `buildMethod` has to apply them itself, and `CiBuild` never reads
  them.
- So every build ships Unity's default version and code. Play rejects a second upload with the same
  `versionCode`, and App Store Connect rejects a duplicate build number.

**Fix:**
- In `Common`, read `-buildVersion` (semantic, from git tags) and `-androidVersionCode` (or use
  `GITHUB_RUN_NUMBER`), set all three fields, and log them.
- Document the scheme: `MAJOR.MINOR.PATCH` from tags, a monotonically increasing code.
- Show the version in Settings (m2).

### B5: iOS: no device build, signing or TestFlight (BLOCKER, Owner + Dev, M)

**Evidence**
- `CiBuild.cs:58-63` sets `iOSSdkVersion.SimulatorSDK`.
- `builds.yml:146-147` runs `-sdk iphonesimulator ... CODE_SIGNING_ALLOWED=NO`.
- `docs/BUILDS.md` says signing will be "added later".

**Owner:**
- Apple Developer Program (USD 99/year; a D-U-N-S number if enrolling as a company).
- A bundle id with the In-App Purchase capability.
- A distribution certificate and an App Store provisioning profile, or automatic signing through an
  App Store Connect API key.
- The Paid Apps agreement.

**Dev:**
- `CiBuild.IosRelease` (device SDK, `appleDeveloperTeamID`, `iOS.buildNumber`).
- An Xcode job that does `pod install`, then `xcodebuild archive` and `-exportArchive` with an
  `ExportOptions.plist`, then uploads with `xcrun altool` / `notarytool`, or a fastlane `pilot` lane,
  using the API key from secrets.

### B10: The real-ads integration has no green build yet (BLOCKER, Dev, S)

**Evidence**
- Builds run 48673791104 on `claude/real-ads` failed after 8 minutes.
- The working copy holds an uncommitted fix in `Assets/Editor/CiAds.cs:70-73`, which creates
  `Assets/Plugins/Android` so the resolver uses Unity's Gradle templates.
- Ads have therefore never been seen working in a build, let alone on a device.

**Fix:**
- Commit the fix (after the owner's go) and get both platforms green.
- Install on a real phone with a MAX test device and check, on Android and iOS: the consent flow, a
  rewarded ad, an interstitial, the banner, `BannerHeight` against the camera fit, and the ATT prompt.

### m10: Release operations (MINOR, Dev, S)

- No `docs/RELEASE.md` (a checklist from tag to staged rollout), no CHANGELOG or release notes, no
  tagging convention.
- Builds run only on pushes to the default branch and `main` (`builds.yml:10-12`); artifacts are kept
  14 days.
- Not set: `PlayerSettings.companyName`, splash background and logo (Unity 6 Personal can turn the Unity
  splash off), managed stripping level, R8 minify. Without a company name the default "DefaultCompany"
  shows in places.

**Status:** done. `docs/RELEASE.md` covers both kinds of build, versions from `vX.Y` tags, the
upload key, symbols, and the steps from the changelog to a staged rollout. `CHANGELOG.md` lists
what players get. `CiBranding` sets the company name and turns the Unity splash off. `CiBuild`
pins IL2CPP stripping at Minimal. R8 stays off on purpose (docs/RELEASE.md, *Code size*). Sentry
symbol upload still needs an auth token (docs/CRASHES.md).

## 2. Store and compliance

### B6: No app icon (BLOCKER, Owner + Dev, S for code)

**Evidence**
- The repo has no images (only fonts).
- Nothing calls `PlayerSettings.SetIcons` or sets the Android adaptive icon.
- Builds therefore get Unity's default icon. App Store uploads fail validation without the required
  icon sizes, and both stores need listing icons (Play 512×512, App Store 1024×1024).

**Owner:** commission an icon: foreground and background layers for the Android adaptive icon, and a
1024 master.

**Dev:**
- Commit it under `Assets/Branding/`.
- Set it in `CiBuild.Common`: legacy, adaptive and round icons for Android; all iOS sizes from the 1024.
- Add the splash background color and logo at the same time.

### B7: Privacy policy unpublished and not linked in the app (BLOCKER, Owner + Dev, S for code)

**Evidence**
- `docs/PRIVACY.md:6,33` has placeholders (`[data]`, `[adresa de contact]`). It is in Romanian only.
- It names GameAnalytics (`PRIVACY.md:16`), which every build now carries (M2, `docs/ANALYTICS.md`).
- It lacks:
  - the data controller's identity and address;
  - the legal basis for each use;
  - retention periods;
  - the processors and partners list beyond AppLovin;
  - the right to complain to ANSPDCP;
  - international transfers.
- The app has no privacy policy link: no `Application.OpenURL` anywhere in `Assets/Scripts`, and
  Settings (`SettingsScreen.cs:30-45`) shows only the ad-choices button, and only in GDPR regions.
- Apple guideline 5.1.1(i) and Google Play's User Data policy both require the policy in the listing
  **and** reachable inside the app.

**Owner:** have the policy finalized (RO + EN) by someone versed in GDPR and host it, for example on
GitHub Pages under the developer website. Add a support email.

**Dev:**
- CI already passes `PRIVACY_POLICY_URL` (`builds.yml`, `CiAds.cs:34`). Also write it, and a support
  email, to a Resources JSON.
- Add "Politica de confidențialitate" and "Contact" rows to Settings that call `Application.OpenURL`.
- Mention the policy on the first-launch consent card.

### B8: Store listings, declarations and Play's testing gate (BLOCKER, Owner, L)

None of these exist:

- **Google Play:**
  - short and full description (written: [STORE_LISTING.md](STORE_LISTING.md));
  - phone screenshots (2–8) and a 1024×500 feature graphic (made: [store-pictures](store-pictures));
  - category, contact email and website (also needed for app-ads.txt, B9);
  - the IARC content-rating questionnaire;
  - target audience and content;
  - the "Contains ads" declaration;
  - the Data safety form (inputs below);
  - for personal developer accounts created after Nov 2023, a **closed test with at least 12 testers
    for 14 consecutive days** before production access.
- **App Store:**
  - screenshots for 6.9"/6.5" iPhone, plus iPad 13" if the app stays Universal (see M17) (made: [store-pictures](store-pictures));
  - description, keywords, support URL and privacy policy URL;
  - App Privacy "nutrition labels";
  - the age-rating questionnaire, which asks about loot boxes;
  - review notes.

**Data Safety / App Privacy inputs from the code:**

| Data | Source | Collected / shared | Purpose |
|---|---|---|---|
| Advertising ID (AAID) / IDFA, device ids | AppLovin MAX (`AD_ID` permission added by the SDK) | Collected and shared with ad partners | Advertising, analytics, fraud prevention |
| Approximate location (from IP) | AppLovin MAX | Collected and shared | Advertising |
| App interactions (levels, boosters, ads, capsules), purchase history, device ids | GameAnalytics, once the `GA_*` secrets are set, with consent (`AnalyticsConsent.cs`, `docs/ANALYTICS.md`) | Collected | Analytics |
| Crash logs and diagnostics | Sentry, once `SENTRY_DSN` is set (`docs/CRASHES.md`), not linked to the player | Collected | App functionality (crash and error fixing) |
| Purchase history | Google Play / App Store billing (the app keeps flags in `save.json` only) | Not sent to the developer | — |
| Game progress | `save.json` on the device only (`SaveStore.cs`) | Not collected | — |

Also declare: encryption in transit (SDKs use HTTPS); deletion: progress is local, and ad data goes
through AppLovin's opt-out. The app has no accounts.

### B9: Production monetization back-ends (BLOCKER for a monetized launch, Owner, M)

Steps listed in `docs/ADS.md` and `docs/BILLING.md`, none done yet:

- an AppLovin account, SDK key and 6 ad units;
- a free AdMob account with a published GDPR (and US-states) message for UMP, otherwise the EU consent
  form cannot show;
- **app-ads.txt** hosted at the root of the developer website named in both store listings (missing
  app-ads.txt sharply cuts demand);
- Play: the 5 products created after a first AAB upload with billing, the merchant/payments profile and
  tax forms;
- App Store: the 5 IAPs, the Paid Apps agreement, banking and tax;
- sandbox and licence testers.

### M17: iOS settings to set and verify (MAJOR, Dev, S)

- **iPad multitasking:** the app is portrait-only (`CiBuild.cs:69`) and does not set
  `PlayerSettings.iOS.targetDevice` or `requiresFullScreen`. A Universal portrait-only build without
  `UIRequiresFullScreen` is rejected at upload (ITMS-90474). Either set `requiresFullScreen = true`, or
  ship iPhone-only (this also avoids the iPad screenshots). *Verify* the generated Info.plist.
- **ATT (done, to verify):** `CiAds.SetUp` sets MAX's English `NSUserTrackingUsageDescription` with
  its consent flow, and `CiIosPlist.AfterMax` writes the text in all six languages
  (`Texts.TrackingAsk`, an `InfoPlist.strings` per `.lproj`). *Verify* the prompt on an iPhone in
  Romanian and English.
- **SKAdNetwork (done, to verify):** MAX adds its ids, fetched from AppLovin at build time; when the
  fetch fails, `CiIosPlist.AfterMax` adds AppLovin's own id and warns. *Verify* `SKAdNetworkItems` in
  the archive's Info.plist.
- **Export compliance:** add `ITSAppUsesNonExemptEncryption = false` in a post-process step, so each
  TestFlight build does not stop on the question.
- **Privacy manifest:** Unity 6.3, MAX 8.x and IAP 5 ship their own `PrivacyInfo.xcprivacy`. *Verify*
  that the archive aggregates them and that App Store Connect reports no missing-reason API warnings.
- The simulator compile targets iOS 11 (`-mios-version-min=11.0` in the log); set a deliberate minimum,
  such as iOS 15.

### M18: Android platform requirements to pin and verify (MAJOR, Dev, S)

- **Target API:** done. `CiBuild` pins `targetSdkVersion` 36 and `minSdkVersion` 25, so a new build
  image cannot change them. New apps and updates must target API 36 since 31 Aug 2026.
- **16 KB page size:** required for apps targeting Android 15+. Done: `ci/check-apk.sh` runs after
  every Android test build. It fails when a native library (`libil2cpp.so`, `libunity.so`, any SDK
  `.so`) has a LOAD segment aligned under 16 KB, or when `zipalign -c -P 16` rejects the APK.
- **Play Billing Library:** Unity's IAP v5 guide says IAP 5.4 and later use PBL 9. Play takes updates
  on PBL 7 only until 31 Aug 2026, on 8 until 31 Aug 2027 and on 9 until 31 Aug 2028. The same
  script reads the version from the APK and fails below 8. Upgrade Unity IAP before 9 runs out.
- **Edge-to-edge:** this is enforced when targeting 35+. See m1.
- Permissions: the build gets `VIBRATE` (`HapticPlayer.cs`), `INTERNET`, `ACCESS_NETWORK_STATE` and
  `AD_ID` (MAX), and `BILLING` (IAP). Review the merged manifest once and declare `AD_ID` use in the
  console.

### M19: Audience, age rating, COPPA and Families (MAJOR, Owner, S)

- `PRIVACY.md:28` says the game is not for under-13s. But a cute cartoon-cat puzzle is the kind of app
  Google may judge as "appealing to children".
- If the declared target audience includes children, the Families policy applies:
  - only Families-certified ad SDKs in a child-directed mode;
  - no AAID or IDFA;
  - a neutral age screen.
- The age-rating questionnaires also ask about in-app purchases with random items. Capsules are bought
  with coins, which are sold, so they count (no longer: see M16).
- The answers for both consoles, and the 2026 rules on paid random items, are in
  [AGE_RATING.md](AGE_RATING.md).
- **Owner decision:**
  - Adults/teens only: declare 13+ target audience, avoid child-directed store art, keep ads
    personalized.
  - Mixed audience: add a neutral age gate and, for under-13s, call MAX's age-restricted user flags.
    That flag is Dev S once decided.

### M20: Final name and bundle id (MAJOR, Owner, S)

The name is Purrloop (2026-12-23), shown by the app and its texts; the code, the repo and the build
files keep the old name, which players never see. The studio is Ghem
Games (`CiBranding.CompanyName`) and the id `com.ghemgames.purrloop` (`CiBuild.ApplicationId`). The
package name can never change after the first Play upload. Before it, do a trademark and store search
of both names, and secure the domain behind the reverse-DNS id and the website for app-ads.txt.

### M16: Loot boxes in Belgium and the Netherlands (MAJOR, Owner + Dev, M)

`docs/GDD.md:128-129` claims "In regions restricting paid loot boxes (e.g. Belgium, Netherlands),
capsules open only with coins earned in play". Nothing implements it: no region checks anywhere in
`Assets/Scripts`, and `Capsule.Buy` (`Capsule.cs:24-28`) spends any coins.

Bought coins and earned coins are not tracked separately (`Wallet` holds one number). Options:

- leave Belgium out of the distribution countries (Owner, S);
- or track purchased coins apart and block capsules bought with them by storefront country (Dev, M);
- and fix the GDD either way.

**Status:** decided on 2026-12-17: capsules open with any coins, and the GDD no longer claims a
regional rule. Decided on 2026-12-20: Belgium is left out of both stores. The Netherlands stays in,
since its Council of State ruled in 2022 that such packs are not gambling. docs/RELEASE.md
(*Countries*) has the console steps; the owner sets them before the first release.

**Update, 2026-12-23:** capsules open only with yarn won in levels, never with coins, and the starter
pack names its cat, so nothing random is sold ([AGE_RATING.md](AGE_RATING.md)).

## 3. Game content and feel

### M8: Placeholder art (MAJOR, Owner, L)

**Evidence**
- `Assets/Scripts/Core/Meta/FaceArt.cs:6`: "Placeholder breed faces drawn from code until the real art
  exists". Also `docs/GDD.md:115-116`.
- The machine, crates, balls and backdrop are Unity primitives (`CatBall.cs:23`,
  `Backdrop.cs:16`, `MachineView.cs`).
- There is no splash, logo, key art or store art.

The cat faces are the pitch ("short-video friendly", GDD *Pitch*) and the reason the IAP collection
exists, so placeholder faces undercut both the store page and the capsule economy.

**Owner:** 24 breed faces × 4 moods, an icon, key art and screenshots. Machine and crate models are
optional; the procedural toy look may be acceptable.

**Dev:** load face textures from `Resources`, falling back to `FaceArt` (S).

### M9: Audio: placeholder SFX, no music, misleading setting (MAJOR, Owner + Dev, M)

**Evidence**
- `Assets/Scripts/Core/Feedback/SoundSynth.cs:6`: "Placeholder sounds synthesized from code until the
  final audio exists". Also `GDD.md:285`.
- Nothing plays music: no music code anywhere.
- `SettingsScreen.cs:34` labels the toggle "Muzica și efectele" (music and effects).
- One `AudioSource` with `PlayOneShot` (`SoundPlayer.cs`). Fine for SFX, but there is no mixer, no
  separate music and SFX toggles, and no ducking during ads.

**Owner:** an SFX pack and 1–2 loopable music tracks (licensed).

**Dev:** load clips from Resources, add a music source with separate Music and Sound toggles, pause
music while an ad shows, and fix the setting text now (S).

**Status:** the code is done (docs/AUDIO.md): clips in `Resources/Audio` replace the synthesized
sounds cue by cue, a looped tune plays under its own Music setting and pauses under ads, and the
setting text says "Efectele sonore". The sounds and a 92-second tune are in the project, made by
`tools/Sounds`; recorded ones may replace them file by file.

### M7: Localization: Romanian only (MAJOR, Dev + Owner, M)

**Evidence**
- About 150 hard-coded Romanian strings in `Assets/Scripts/Game`: screens, HUD, toasts and breed
  names in `BreedText.cs`.
- No string table and no `Application.systemLanguage` use.
- Thousands separator fixed to "." (`StoreScreen.cs:20`).
- Store prices come localized from the store, which is good.

**Fix:** a small `Strings` table in Core (key → RO/EN), chosen from `systemLanguage` with RO and EN
first; a language row in Settings; locale-aware number formatting. **Owner:** a native English review of
the copy and store listing.

**Status:** done in code for six languages: Romanian, English, Spanish, Portuguese (Brazil),
German and French. Every text in `Core/Text` gives all six side by side, so none can be missing; the
phone's language picks one, the Settings row goes through them, and numbers use each language's
thousands separator. **Owner:** the four new languages were written without a native speaker:
have each one reviewed, and check on a phone that the German and French texts fit.

### M13: Content depth and retention loop (MAJOR, Owner + Dev, L)

**Evidence**
- Only two crate mechanics, both introduced by level 13 (`Tutorials.cs:6`:
  `FirstTap, HiddenCrate, SleepyCrate`). **Status:** a third is in, the padlocked crate on
  level 23 (`Crate.Lock`, the `Locks` pattern), with its tutorial. A fourth too: the crate pile on
  level 27 and every x7 level after it (`CrateSpec.Piled`, `LevelPiles`, the `Piles` pattern), with its tutorial. A fifth:
  tied crates on level 34 and every x4 level after it (`Crate.Tie`, the `Ties` pattern), with its tutorial. And the
  first basket mechanic: covered baskets on level 41 and every x1 level after it (`Basket.Covered`, the `Covered` pattern), with its tutorial.
  A sixth crate kind: frozen crates on level 52, a fifth pattern in the rotation from then on (`Crate.Frozen`, the `Frozen` pattern),
  with its tutorial and a cracking sound. A second basket mechanic: double baskets on the hard x5 levels from 75
  (`Basket.Double`, `LevelDoubles`, the `Doubles` pattern), with its tutorial. A seventh crate kind: fuse crates on
  level 92, a sixth pattern in the rotation from then on (`Crate.Fuse`, the `Fuses` pattern), with its tutorial and
  its own lost card, whose Continue lights the fuse again. An eighth: chameleon crates on level 112, a seventh pattern
  in the rotation from then on (`Crate.Chameleon`, `LevelChameleons`, the `Chameleons` pattern), with its tutorial.
  A third basket mechanic: chained baskets on level 132, an eighth pattern in the rotation (`Basket.Chain`,
  `LevelChains`, the `Chains` pattern), with its tutorial. A fourth: moving baskets on level 152, a ninth pattern
  (`Basket.Way`, `LevelChains.Movers`, the `Movers` pattern), with its tutorial. A fifth: the rainbow basket on level 172,
  a tenth pattern (`Basket.Rainbow`, `LevelRainbow`, the `Rainbows` pattern), with its tutorial. A sixth: key crates and
  padlocked baskets on level 192, an eleventh pattern (`CrateSpec.Key`, `Basket.Locked`, `LevelKeys`, the `Keys` pattern).
  A seventh: twin crates on level 212, a twelfth pattern (`CrateSpec.Twin`, `LevelKeys.Twins`, the `Twins` pattern).
  An eighth: blinking baskets on level 232, a thirteenth pattern (`Basket.Blink`, `LevelChains.Blinkers`, the
  `Blinkers` pattern).
  A ninth: turn crates on level 252 that run the belt the other way, a fourteenth pattern (`CrateSpec.Turn`,
  `Belt.Reversed`, `LevelMarks`, the `Turns` pattern).
  A tenth: color baskets on level 272, a fifteenth pattern (`Basket.Shift`, `LevelRainbow.Make(shifting)`, the
  `Shifters` pattern).
  An eleventh: glass crates on level 292, a sixteenth pattern (`CrateSpec.Glass`, `GameEvent.GlassBroken`, the `Glass`
  pattern).
  A twelfth: portal crates on level 312, a seventeenth pattern (`CrateSpec.Portal`, `GameSession.PortalAt`, the
  `Portals` pattern).
  A thirteenth: two-color crates on level 332, an eighteenth pattern (`CrateSpec.Second`, `LevelMarks.TwoColor`, the
  `TwoColor` pattern).
  A fourteenth: clock crates on level 352, a nineteenth pattern (`CrateSpec.Clock`, `GameSession.Rang`, the `Clocks`
  pattern).
  A fifteenth: impatient baskets on level 372, a twentieth pattern (`Basket.Patience`, `GameSession.Hurry`, the
  `Impatient` pattern).
  A sixteenth: mixed baskets on level 392, a twenty-first pattern (`Basket.Mix`, `LevelMixed`, the `Mixed` pattern).
  A seventeenth: linked baskets on level 412, a twenty-second pattern (`Basket.Partner`, `LevelChains.Links`, the `Linked` pattern).
  An eighteenth: two-layer crates on level 432, a twenty-third pattern (`CrateSpec.Under`, `LevelLayers`, the `Layers` pattern).
  A nineteenth: a puppy on the belt on level 452, a twenty-fourth pattern (`LevelData.Puppy`, `GameSession.Puppy.cs`, the `Puppy` pattern).
  A twentieth: masked cats on level 472, a twenty-fifth pattern (`CrateSpec.Masked`, `Cat.Masked`, the `Masks` pattern).
- From level 21 on, variety comes from seeds and four patterns (`LevelPatterns`).
- The GDD's own plan of "a new mechanic every ~10 levels" (`GDD.md`, *Level design*) has no
  implementation.
- The meta has 17 breeds (`Breeds.cs`). Collecting them all takes roughly 100+ capsules (each
  legendary is 1%), about 100 levels. After that, capsules give only duplicates and coins have few sinks.
  **Status:** 24 breeds now (7 added, all from capsules); a full collection takes about 307 capsules on
  average instead of 180, and each legendary is 0.67%. A coin sink is in too: six accessories
  the cats wear, on all colors or one each, 11,200 coins in all (`Wardrobe`, `WardrobeScreen`). So is a second one: any
  missing cat bought by name, 69,700 coins for a new player's 19 (`Breeds.Price`, `Collection.Buy`). A full
  rarity pays coins and its own accessory (`CollectionSets`). And season events:
  festivals in spring, summer, autumn and winter, each with two accessories only won there (`Festivals`).
- No lives or leaderboards (daily missions, a weekly event and local reminders are in; see below). The free capsule and free coins
  exist only through rewarded ads. **Status:** a daily gift is in (`DailyReward`, `DailyCard`): a
  7-day week of growing coins, with a Magnet on day 7; a missed day loses nothing. Local reminders are in too (`Reminders`):
  the daily gift at 18:00, today's unfinished missions at 18:00 and a nudge after 3 days away. Daily missions are in (`Missions`,
  `MissionsScreen`): three a day from level 5 out of ten kinds, two of them only once the player can do
  them (an accessory worn, level 23 for special crates), a chest for all three. A weekly event is in: the paw
  week (`PawWeek`, `PawLog`), where won levels give paws towards five prizes from Monday to Sunday.
  A long-term goal is in too: the cat road (`Chapters`, `RoadScreen`), chapters of 10 to 25 levels
  named after places, each with a prize of coins and a booster at its end.

The levels themselves are fine. I verified: the generator never fails, the sawtooth curve holds, and
the quick audit has 0 failures.

**Fix (prioritize with data):**
- a daily login reward (S–M; done);
- 2–3 more crate/belt mechanics on a 10–20 level cadence (M each);
- breed sets and seasonal breeds;
- a coin sink at the end of the collection (cosmetic belts or backgrounds);
- local notifications for the daily gift (M; done).

### M14: Economy balance (MAJOR, Owner + Dev, S once decided)

**Evidence**
- A normal level pays about 250–300 coins (`Economy.cs:8-17`, `GDD.md` *Meta*).
- A capsule costs 300 (`Capsule.cs:21`). Boosters cost 100–200 (`Economy.cs:17`).
- 3 × 100 free coins a day by ad (`Store.cs:36`).
- The smallest pack, 1,000 coins (planned 9.99 lei), equals about 4 levels of play.
- Continue is rewarded-ad only (`HudActions.cs:33,58`), so there is no coin sink at the moment of
  highest intent, and no Continue at all without ad fill (offline, or No Ads buyers when no rewarded ad
  loads).

**Fix:**
- Move the economy constants behind remote config (M3) and tune them with closed-test data.
- Consider a coin-priced Continue, which escalates per use.
- Consider pack sizes relative to the earn rate.

**Status:** the coin-priced Continue is in: 250 coins, doubling with each Continue in the same level
up to 1,000, next to the rewarded-ad Continue (`Economy.ContinueCost`, `HudActions`, `HudPanel`).
Analytics tell the two apart (`continue` / `continue_coins`). The economy values are now remote
configs (M3); pack sizes stay fixed (they are store products). Still open: tuning them with
closed-test data.

### Onboarding, juice, haptics and accessibility

- **m7 (MINOR):** tutorials cover the first tap and the two crate kinds only. Nothing explains:
  - belt capacity or the lose rule ("the belt stayed full for one lap");
  - the boosters (first-use hint, perhaps a free first use);
  - the collection, capsules or store.
  The GDD's quality check "First minute: nobody asks what to do" has not been run with real players.
  **Status:** done in code. The full-belt card explains the loss rule; each booster gets an arrow
  the first time it would help, and that use is free; the collection, capsules, missions and store
  get an arrow on their button (`MetaTips`). Each lesson is logged once as `tutorial_done`, so the
  closed test shows where new players stop. Still open: watch a few new players' first minute.
- **Haptics:** implemented well. Android waveforms with a fallback (`HapticPlayer.cs`) and an iOS
  native plugin with prepared generators (`CatHaptics.mm`), both under a toggle. Nothing missing.
- **Juice:** floating coins and combo text (`GameRunner.Events.cs:64-70`), the capsule globe
  animation, sleepy/grumpy moods, wobbles. Reasonable for a prototype. There is no win celebration
  beyond the card; add confetti and a bigger combo moment, since the GDD's "video moments" depend on
  them.
- **m8 (MINOR):** accessibility.
  - Good: the palette is color-blind-tested (`ColorBlindnessTests`).
  - Missing: there is no reduced-motion or vibration-only option, no dynamic text size, and no
    screen-reader labels on UI Toolkit buttons.
  - **Status:** reduce motion is in: "Mai puține animații" in Settings, on by default when
    Android's *Remove animations* is on (`Motion.Calm`, `SystemMotion`); the choice is now saved.
    Larger text is in: "Text mai mare" in Settings, following the phone's font size until touched,
    up to 1.3 times (`TextSize`, `BodyLabel`); the smoke test photographs two cards at 1.3, and
    `docs/QA.md` has the full check. Screen readers are in: while TalkBack or VoiceOver is on,
    `ScreenReader` mirrors the UI Toolkit panel into Unity 6's `AccessibilityHierarchy` (buttons,
    switches and texts in drawing order, icon-only buttons named through `Speech`, what a card
    covers left out, toasts announced). It was compiled against Unity 6.6's assemblies but not yet
    heard on a phone; the board's crates are not read.
  - The optional symbol per color is in. "Color symbols" in Settings puts a shape on every
    ball and in every empty basket hole (`CoatMarks`, `CoatMarksTests`).
- **Text quality:** the Romanian copy is consistent and friendly. It mixes in English ("Combo x2!",
  "boostere", "Popular"). Have a native speaker do one pass.

## 4. Stability, data and lifecycle

### M12: Save robustness (MAJOR, Dev, S for the backup)

Good:
- The temp file plus `File.Replace` (`SaveStore.cs:49-63`).
- Lenient parsing: unknown keys are ignored and bad fields keep their defaults (`SaveJson.cs:41-69`).
- A bad save is copied aside.
- Unknown breeds fall back safely (`Collection.cs`).

Gaps:
- On any unreadable save, `Load` returns `new SaveData()` (`SaveStore.cs:25-36`). The player silently
  loses everything, including **bought coins**. No `.bak` is kept and the leftover `.tmp` is never
  tried.
- `File.WriteAllText` does not flush to disk. After a power loss, ext4/f2fs delayed allocation can
  leave a zero-length file even after the rename.
- The fallback `File.Copy` (`SaveStore.cs:60`) is not atomic.
- `version` is read but no migration step exists (`SaveJson.cs:47`). That is fine for v1; add the hook
  before the first schema change.
- No cloud save (Google Play Games Saved Games / iCloud key-value). Android Auto Backup and iOS device
  backup cover part of this; *verify* `allowBackup` in the merged manifest.

**Fix (S):**
- Write with a `FileStream` and `Flush(true)`.
- Keep `save.bak`: rotate the previous good save before replacing it.
- On load, try `save.json`, then `save.bak`, then `save.json.tmp`.
- Tell the player if a backup was used.
- Cap the number of `save.unreadable-*` files.

### M1: Crash and exception reporting (MAJOR, Dev + Owner, M)

**Evidence:** no SDK, no `Application.logMessageReceived` handler, no `AppDomain.UnhandledException`
hook. An exception inside `GameRunner.Update` repeats every frame and soft-locks the game without anyone
knowing. Play Console vitals see native crashes and ANRs only, not managed exceptions.

**Fix:**
- Add Firebase Crashlytics, Sentry for Unity or Unity Cloud Diagnostics. The owner creates the
  project; keys go in CI secrets.
- Report managed exceptions with level, build and device context.
- Upload IL2CPP symbols from the release job.
- Mention it in the privacy policy and Data safety form.

**Status:** the Sentry SDK is in every build and the privacy policy mentions it
(`docs/CRASHES.md`); it reports once the owner sets `SENTRY_DSN`. Still open: symbol upload from
release builds, and the store forms.

### M2: Remote analytics never ship (MAJOR, Dev + Owner, M)

**Status:** `com.gameanalytics.sdk` 8.4.0 is in `ci/unity-manifest.json`; `CiAnalytics` writes its
settings from the `GA_ANDROID_*` / `GA_IOS_*` secrets (test builds report as `<version>-test`), and
real-money sales go out as business events in the player's currency (`docs/ANALYTICS.md`). Ad
impressions were already design events (`ad:<placement>`, `ad_revenue:<format>`). Still open: the
owner's GameAnalytics account and keys.

**Evidence**
- `CatConveyor.Integrations` compiles only with `com.gameanalytics.sdk`
  (`CatConveyor.Integrations.asmdef`). That package is not in `ci/unity-manifest.json`.
- Its keys live in `Assets/Resources/GameAnalytics/`, which `.gitignore:41-43` excludes, so CI could
  not build it with keys anyway.
- So every build only writes `analytics.jsonl` on the device (`LocalAnalytics.cs`). The GDD's success
  metrics (D1 ≥ 40%, D7 ≥ 15%, level-10 funnel) cannot be measured.
- The first-launch consent card asks about data that is never sent.

**Fix:**
- Add the package to the manifest.
- Add a `CiAnalytics` editor step that builds the GameAnalytics settings asset from `GA_GAME_KEY_*` /
  `GA_SECRET_*` secrets, like `CiAds`.
- Add business events for IAP (with receipts) and ad impression events.
- **Owner:** a GameAnalytics account and the game keys for both platforms.

### M3: Remote config (MAJOR, Dev, M)

**Status:** `Tuning` holds 15 values (coins per basket and win, booster and Continue prices, the
interstitial and banner rules, the free coins and the starter pack), with today's constants as
defaults and a range each; GameAnalytics Remote Configs set them, and A/B tests through them
(`docs/ANALYTICS.md`). Values are saved and used from the next launch, so a session never changes
prices mid-way. Only players who accepted statistics receive them; the rest play with the
defaults. Not tuned: the difficulty bands, which stay fixed per version, and the start coins.

**Evidence:** these are compile-time constants:
- `Economy.cs:16-17` (coin rewards and booster prices);
- `AdRules.cs:9` (interstitial every 3 levels, none up to level 5, banner from level 10);
- `Store.cs:36,39` (free coins, starter pack);
- `LevelCatalog` bands.

The GDD says tuning "comes from real players". Without remote config every tweak needs a store update.

**Fix:** use GameAnalytics Remote Configs and A/B testing (already the analytics choice) or Firebase
Remote Config. Read with defaults equal to today's constants and cache them in the save. Keep level
generation deterministic per version: only tune the bands with a version-pinned seed table.

### Lifecycle and input

- **M6 (MAJOR, S):** the back button is unhandled. There is no `KeyCode.Escape` or back handling in
  `Assets/Scripts` (grep). On Android, back does nothing. Expected behavior:
  - close the open meta screen or card;
  - on the level, open a pause/quit confirm;
  - never interrupt an ad.
- **Pause and resume:** `OnApplicationPause` saves (`GameRunner.cs:109-114`). On resume, frame time is
  clamped (`MaxFrame = .05f`, `GameRunner.cs:18,133`), so the belt does not jump. Mid-level progress is
  not saved, so killing the app restarts the level. That is acceptable, but resume straight into play
  with no pause overlay may cost a loss; consider auto-pausing on resume.
- **Offline:**
  - gameplay is fully offline;
  - ads are unavailable, so ad-paid offers grey out (`AdSwitch.cs`);
  - the store shows "Magazinul nu răspunde…" (`StoreScreen.cs:74`), but see M10: it never recovers in
    that session.
- **m9 (MINOR):** crate taps come through IMGUI `OnGUI` (`GameRunner.cs:142-155`). OnGUI runs several
  times per frame and allocates. `docs/PROTOTYPE.md` notes the risk with the Input System.
  Use `Input.GetMouseButtonDown` / `Touch`, or a UI Toolkit pointer event on a full-screen element.
- **m1 (MINOR):** only the top inset is handled (`UiPanel.cs:37`). `CameraRig.Fit` (`CameraRig.cs:25-31`)
  reserves the banner but not the bottom gesture or home-indicator inset. With edge-to-edge enforced on
  Android 15+, the baskets can sit under the navigation bar. Include `Screen.safeArea.yMin` in the
  camera rect.

### Performance, battery and memory

- **M4 (MAJOR, S):** `GameRunner.Load` calls `LevelCatalog.Get(number)` synchronously
  (`GameRunner.cs:159`).
  - From level 21 on, that runs up to 24 seeds × 60 bot games, plus tier step-downs.
  - Measured on a desktop: avg 25 ms, p99 132 ms, max 135 ms. On a low-end ARM phone under IL2CPP,
    expect several hundred ms of freeze when "Next" is tapped and at launch.
  - `docs/GDD.md:223` says "the game builds the next level in the background"; nothing does (no
    `Task`/`Thread` use in Game).
  - Fix: start `Task.Run(() => LevelCatalog.Get(n + 1))` when a level starts and await it on "Next".
    Core is engine-free, so this is safe. Or ship a baked table of chosen attempt indices per level, so
    the runtime generates one seed only. The table also pins levels across bot changes.
- **M5 (MAJOR, M):** rendering budget.
  - No `Application.targetFrameRate`: Unity mobile defaults to 30 fps, while the GDD targets "stable
    60 fps".
  - URP with MSAA 4x (`CiGraphics.cs:36`), a 2048 shadow map, soft shadows "High" (`CiGraphics.cs:60-69`)
    and URP Lit on about 135 balls per level, each a sphere with a face sprite, outline and ear cones
    (`CatBall.cs`).
  - No device-tier quality levels and no render scale. The GDD check "Low-end Android, 3 GB RAM: stable
    60 fps" was never run.
  - Fix: set 60 fps; add 2–3 quality tiers by `SystemInfo.systemMemorySize` / GPU, with MSAA 2x or
    off, hard or no shadows and render scale 0.8 on the low tier; profile on a low-end device with the
    Unity Profiler and Android GPU Inspector; consider a battery-saver 30 fps option.
- **m9 (MINOR):** no ball pooling. A `GameObject` is created and destroyed per cat each level
  (`BallView.cs:113`, `CatBall.cs:23`). This adds GC churn and a load spike.
- **m5 (MINOR):**
  - `LocalAnalytics` appends to `analytics.jsonl` forever (`LocalAnalytics.cs:19`) and `Debug.Log`s
    every event (`:16`) in release builds.
  - Cap or rotate the file, or turn it off in release.
  - Set `Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None)`.
- Memory is fine: procedural textures are 128 px per breed and mood (`FaceSprites.cs`), and level data
  is tiny.

## 5. Monetization and economy

### Ads (MAX)

Good:
- Interstitials only at the Next break, never before level 6, and No Ads respected (`AdRules.cs:15-19`).
- The banner shows only while playing, with the camera fitted above it.
- Rewarded closes are handled on both the hidden and display-failed paths.
- Load retries with backoff (`MaxAdService.cs`).
- The consent flow comes from MAX, and Settings offers the ad-privacy link in GDPR regions.

Gaps:
- **M15:** only the AppLovin network. The manifest has no `com.applovin.mediation.adapters.*`, so
  fill and eCPM will be low, especially in tier-2/3 countries.
  - Owner: add AdMob, Unity Ads, Meta/Mintegral etc. in the MAX dashboard.
  - Dev: add the adapter packages to the manifest (S each). Ad revenue is tracked:
    `OnAdRevenuePaidEvent` → `ad_revenue` → GameAnalytics (docs/ADS.md).
- **m11:** `HasPrivacyChoices` covers only `ConsentFlowUserGeography.Gdpr` (`MaxAdService.cs:93-95`).
  Done: outside the GDPR regions, Settings has a "do not sell or share" switch that goes to
  `MaxSdk.SetDoNotSell` and is set again before MAX starts (docs/ADS.md). The owner can also
  publish UMP's US-state message.
- **m4:** the No Ads copy, "Scoate reclamele dintre niveluri" (`StoreScreen.cs:83`, and the thank-you
  line in `Purchases.cs`), undersells what it does: it also removes the banner (`AdRules.cs:19`).
  `GDD.md` (*Monetization*: "removes interstitials only") contradicts `ADS.md` (removes the banner).
  Align the docs and the copy.

### IAP (Unity IAP 5)

Good:
- A purchase is given and saved before it is confirmed.
- Non-consumables come back on every launch (`UnityPurchaseService.cs:109-114`).
- The FakeStore is refused (`:95-99`).
- iOS has a restore link (`StoreScreen.cs:84-90,109`).
- Owned one-time products show "Activ".

Gaps:
- **M10 (done in 4fb07f4: retries after 2, 4, 8 … seconds up to a minute, and at once when the store
  screen opens):**
  - `Connect()` runs once (`UnityPurchaseService.cs:44,76-90`) and uses `FetchProductsWithNoRetries`
    (`:84`).
  - `OnStoreDisconnected` and fetch failures set `Ready = false` (`:36-38,139-143`) with no retry.
  - A player who opens the game offline, or whose Play Billing connection drops, cannot buy until they
    restart.
  - Fix: reconnect with backoff, on disconnect and when the store screen opens while not ready.
- **M11:**
  - `Pending` grants whatever the store reports (`:116-122`). No local receipt validation (Unity IAP's
    `CrossPlatformValidator` with the Play public key and Apple root) and no server validation.
  - Patched billing apps will hand out free coins and No Ads.
  - Fix: add local validation first (M), and server-side validation with a small cloud function later
    (L), especially if revenue matters.
  - **Status:** local validation is in. Android orders are checked with `CrossPlatformValidator`
    against the `GOOGLE_PLAY_PUBLIC_KEY` variable (`ReceiptCheck`, `CiReceipts`), and an Android
    release build stops without the key. iOS relies on StoreKit 2's own check. Server validation is
    still open.
- **m3 (done in 4fb07f4: `PurchaseText.Of` shows a message for each outcome):** `StoreScreen.Buy` passes `_ => { }` (`StoreScreen.cs:115`). Failed, cancelled and deferred
  ("waits for approval", `UnityPurchaseService.cs:42`) purchases give no message. Show a toast for each.
- **m11:** refunds and revocations are not handled. A refunded No Ads stays forever. That is common for
  small games, but note it.
  - **Status:** handled. A refunded No Ads is taken back: Google Play's launch purchase list and
    StoreKit's revoked event (`Store.Lost`, `Purchases`). A refunded starter pack keeps its contents.
- The prices planned in lei have to be set in both consoles for every country (B9).

### Daily rewards and exploits

- **m6:** the free capsule and free coins reset by the device's local calendar day (`AdRules.cs:22-26`,
  `Profile.cs:30-32`). Changing the clock gives unlimited ad-gated rewards. They are ad-gated, so the
  impact is low; mitigate by storing the last-seen time and refusing backwards jumps.
- **m6:** the daily gift uses the same calendar day. Turning the clock back gives nothing until
  today catches up, but moving it forward a day gives the next gift: at most 1,000 coins and a
  Magnet a week of game days. The same last-seen-time fix covers it.
  - **Status:** handled on Android. `TrustedClock` saves the last time seen with Android's time since
    boot, which the player cannot set. A clock more than two hours away from the time that really
    passed is replaced by the real time, both ways, for the gift, the free capsule and the free coins.
    A phone restart resets that count, so the clock is believed again after one. iOS keeps the
    backwards guard only.
- **m6:** killing the app after a loss keeps the win streak. `WinStreak = 0` happens only on Retry
  (`GameRunner.cs:66`). Minor.

## 6. Engineering and QA

### M21: Test coverage and device QA (MAJOR, Dev, M)

- `tools/CoreTests` covers Core and Machine well: 40 EditMode test files, all run by CI on every PR.
- Nothing covers the Game layer, `UnityPurchaseService` or `MaxAdService`.
- `tools/GameCompileCheck` compiles against **Unity 2021.3** reference assemblies
  (`GameCompileCheck.csproj:18`) while the game builds on 6000.3. It also leaves out the
  `#if UNITY_IAP` / `#if APPLOVIN_MAX` files, so the revenue code is compile-checked only by the slow
  Builds workflow, and only on pushes to the default branch.
- There is no automated smoke test of the built player, such as launching the APK on an emulator in CI
  and failing on a logged exception.
- Fix:
  - a Unity Test Runner PlayMode smoke test through GameCI (`game-ci/unity-test-runner`)
    (done instead as a smoke test of the APK on an Android emulator: `smoke.yml`,
    `ci/smoke-test.sh`);
  - run the Builds workflow on PRs that touch `Assets/Scripts/{Billing,AdsMax}` or `Assets/Editor`
    (done, with `Integrations`, `Rendering` and the CI manifest too);
  - write `docs/QA.md` (done): a device matrix (low-end Android 3 GB, recent Pixel, small iPhone, iPad if
    Universal) and a script (consent, buy each product with license testers or sandbox, restore,
    reinstall restore, airplane mode, interrupt during a purchase and during an ad, back button,
    rotation lock, low storage).

### Notes on the existing setup (no action)

- IL2CPP with ARM64 is set for Android (`CiBuild.cs:28-29`), which meets Play's 64-bit rule. iOS is
  IL2CPP by default.
- `Assets/link.xml` keeps the collider classes that stripping removed. Good.
- Builds use `BuildOptions.None`, so they are not development builds. Good.
- Secrets are handled sensibly: GameAnalytics keys are gitignored, and the MAX key comes from CI
  secrets.

---

## Docs that disagree with the code

| Doc claim | Reality |
|---|---|
| "the game builds the next level in the background" (`GDD.md:223`) | Synchronous on the main thread (`GameRunner.cs:159`) |
| Capsules in BE/NL open only with earned coins (`GDD.md:128`) | Dropped: the GDD now says Belgium is left out of the stores |
| No Ads "removes interstitials only" (`GDD.md`, *Monetization*) | Also removes the banner (`AdRules.cs:19`), as `ADS.md` says |
| Analytics go to GameAnalytics with consent (`GDD.md`, `PRIVACY.md:16`) | Fixed: the SDK is in every build (M2); it sends once the `GA_*` secrets are set |
| Sound setting covers "Muzica" (`SettingsScreen.cs:34`) | There is no music |
| v0.1 scope "40 levels" (`GDD.md`) | Levels never end (20 handcrafted + generated); fine, but update the doc |

## Owner checklist (cannot be done in code)

1. Trademark and store-name check of Purrloop and Ghem Games; domain and website (M20).
2. Google Play developer account (USD 25, identity check); recruit 12+ closed-test testers for 14 days.
3. Apple Developer Program (USD 99/year), App Store Connect app, certificates or API key, Paid Apps
   agreement, banking and tax.
4. Upload keystore (kept safely), Play App Signing enrollment.
5. Privacy policy (RO + EN), checked against GDPR, hosted; support email (B7).
6. Target audience and age-rating decisions; IARC and Apple questionnaires (M19).
7. AppLovin account, ad units, mediation networks, AdMob account with UMP messages, app-ads.txt
   (B9, M15).
8. IAP products and prices in both consoles; license and sandbox testers (B9).
9. Art: app icon, breed faces, key art, screenshots, feature graphic (B6, M8, B8).
10. Audio: SFX pack and music (M9).
11. Store copy in RO and EN; an English review of the in-game copy (M7, B8).
12. GameAnalytics and crash-reporter accounts (M1, M2).
13. Leave Belgium out of the store countries (M16, docs/RELEASE.md).

## Recommended order for the code work

1. **Green ads build (B10):** commit the `CiAds` resolver fix after the owner's go and get both
   platforms building. S.
2. **Release pipeline (B1–B4, m10):**
   - `CiBuild.AndroidRelease`: AAB, no `TEST_BUILD`, guard, upload key from secrets, version
     name/code from `-buildVersion` / `-androidVersionCode`, symbols, pinned target API 36 and min
     SDK (M18);
   - versions applied to the test builds too;
   - a `release.yml` on tag or dispatch;
   - `docs/RELEASE.md`.
   M.
3. **Player settings pass:** icons and splash hooks (B6), company name, iOS `requiresFullScreen` or
   iPhone-only, ATT text, `ITSAppUsesNonExemptEncryption`, minimum iOS (M17). S.
4. **Settings and legal hooks:** privacy policy and support links from a build-time Resources JSON,
   version label, credits/OFL notices, fix the "Muzica" text (B7, m2, M9-text). S.
5. **iOS device build and TestFlight lane (B5),** once the owner's Apple account exists. M.
6. **Observability:** crash reporting (M1), GameAnalytics in CI with secrets plus business and ad events
   (M2), remote config with today's constants as defaults (M3). M.
7. **Revenue robustness:** IAP reconnect with backoff (M10), purchase-result toasts (m3), local receipt
   validation (M11), No Ads copy (m4), mediation adapters and ad revenue events (M15). S–M.
8. **Data safety:** save `.bak` rotation, flush and recovery (M12). S.
9. **Feel and performance:**
   - Android back button (M6);
   - 60 fps and quality tiers (M5);
   - next-level generation in the background or a baked seed table (M4);
   - bottom safe area (m1);
   - replace OnGUI taps and pool balls (m9);
   - quiet release logging (m5).
   S–M.
10. **Localization infrastructure and English (M7).** M.
11. **QA automation:** PlayMode smoke test, Builds on revenue-code PRs, `docs/QA.md` device script
    (M21). M.
12. **Product depth, once data arrives:**
    - daily reward and notifications (M13, m12);
    - coin-priced Continue and economy tuning (M14);
    - new mechanics and collection sinks (M13);
    - tutorials for boosters and the lose rule (m7);
    - accessibility options (m8);
    - in-app review prompt (m12).
    L.
