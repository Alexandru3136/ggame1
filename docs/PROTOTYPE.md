# Unity prototype

A playable prototype built from code, with no scenes, prefabs or art. It plays the level
catalog through the same rules and funnel physics the tests use.

## Run it

1. In Unity Hub, create a Unity 6 LTS project from the **3D (URP)** template.
2. Copy this repository's `Assets/Scripts`, `Assets/Tests` and `Assets/Plugins` into its `Assets` folder, or
   create the project in the repository folder itself (the `.gitignore` already skips
   `Library/`, `Temp/` and the rest of Unity's generated files).
3. Open an empty scene. `Bootstrap` adds the `GameRunner` when Play starts (a scene that
   already has one keeps it).
4. Press Play. Set the Game view to a portrait size, such as 1080x1920.

To play it on an Android phone or the emulator, see `ANDROID.md`; for APK and iOS builds made
on GitHub without a local Unity, see `BUILDS.md`.

Tap a front crate to open it. Baskets and wins pay coins, all on the win (the HUD shows the
coins held as "+N la final"; a retry drops them); the HUD buttons are the three
boosters, bought with coins, or with a rewarded ad when the coins are short. After a loss you
can continue with 4 more slots by watching a rewarded ad, or retry. Ads are simulated
(`FakeAdService`): a 3-second panel that can be watched to the end or closed early without
the reward, and an interstitial after levels 6, 9, 12 and so on. Progress (level, coins, collection, settings, tutorials shown) is kept in
`save.json` under `Application.persistentDataPath`; a level reached by the first prototype
in `PlayerPrefs` is carried over.

Tutorials show once each: on level 1 an arrow points at the first crate to tap; the first level
with hidden crates (8) and with sleepy crates (13) opens a short panel, with an arrow on such a
crate, that pauses the game until "Am înțeles".

**Colecție** (left, under the boosters) opens the collection: pick a color, then an owned
breed to print on it; breeds not owned yet show a price in coins and can be bought. **Capsule** (right) shows
the odds and opens a capsule for 2 balls of yarn, or the daily free one after a rewarded ad; a
duplicate turns into coins. The game pauses while either screen is open. Balls show the face
of the breed equipped on their color in open crates, on the belt and in baskets, not in the
funnel. The faces are placeholders drawn from code (`FaceArt`), shown as a sticker turned
toward the camera with two ears (`CatBall`); balls are glossy, with a dark outline.
Faces change mood (`Moods`): happy in baskets and on a win, grumpy after a whole lap or on a
nearly full belt, sleepy after 6 seconds without a tap.

Events make sounds and, on Android and iOS, vibrations. The sounds are placeholders synthesized from
code (`SoundSynth`), with no audio files. **Setări** (between Colecție and Capsule) turns
sound and vibrations on or off; both are saved. Vibrations do nothing in the Editor.

## Assemblies

| Assembly | Engine | What it holds |
|---|---|---|
| `CatConveyor.Core` | no | Rules, level generator, difficulty bot, catalog |
| `CatConveyor.Machine` | no | Machine geometry, funnel physics, `MachineDriver` (rules + funnel on one clock) |
| `CatConveyor.Game` | yes | Views built from meshes, UI Toolkit HUD and screens, `GameRunner` |
| `CatConveyor.Integrations` | yes | Third-party SDKs; compiled only when the SDK is installed (`GameAnalyticsService`) |
| `CatConveyor.Billing` | yes | Unity IAP (`UnityPurchaseService`); compiled only when `com.unity.purchasing` 5.6+ is installed |
| `CatConveyor.Rendering` | yes | URP settings of the graphics tier (`UrpQuality`: MSAA, shadow map, render scale); compiled only when URP 17+ is installed |
| `Scripts/AdsMax` (no assembly definition) | yes | AppLovin MAX (`MaxAdService`); compiled only with the `APPLOVIN_MAX` define, which `CiAds` adds when the package is installed |

`MachineTests` checks that Core's belt layout matches the machine geometry, and plays levels
1–200 through the funnel without Unity (`FunnelPlayer`, up to 3 tries per level).

## GameAnalytics (optional)

CI builds carry the SDK and get their keys from secrets: see [ANALYTICS.md](ANALYTICS.md). Without
the SDK the game runs as before and keeps analytics only in the local log. To send them to
GameAnalytics from your own Editor:

1. Create a free account at gameanalytics.com and add a game for Android.
2. Install the SDK as a package, package name `com.gameanalytics.sdk`, from OpenUPM
   (`openupm add com.gameanalytics.sdk`, or add the OpenUPM scoped registry in
   *Project Settings > Package Manager*). The package sets the `GAMEANALYTICS` define that
   compiles `CatConveyor.Integrations`. If you import the `.unitypackage` instead, add
   `GAMEANALYTICS` to *Player > Scripting Define Symbols* yourself.
3. In *Window > GameAnalytics > Select Settings*, sign in and pick the game for Android.
   The keys are saved in `Assets/Resources/GameAnalytics/`, which `.gitignore` skips: this
   repository is public, so the keys must never be committed.
4. The GameAnalytics object does not need to be in the scene: `GameAnalyticsService` creates
   it and starts the SDK only after the player agrees on the first-launch screen.

## Checks outside Unity

- `dotnet test tools/CoreTests`: Core and Machine with their EditMode tests.
- `dotnet build tools/GameCompileCheck`: compiles the Game scripts against UnityEngine
  reference assemblies (the 2021.3 API, from NuGet). It catches compile errors only; the
  scene itself still has to be checked in the Editor.
- `dotnet run -c Release --project tools/LevelAudit -- quick` (or `full`): audits the
  level catalog. About 6 s for levels 1–200 and 45 s for 1–1000; exit code 1 on a hard
  failure.

CI (`.github/workflows/ci.yml`) runs all three, the audit in `quick` mode, on every pull
request and on every push to `main`. The Unity build (`builds.yml`) also runs on pull requests
that change the store, ads, integrations, URP or editor code ([BUILDS.md](BUILDS.md)).

## Known limits

- `GameAnalyticsService` is compiled here only against a copy of the SDK's signatures; the
  real SDK is checked in the Editor.

- The HUD, the meta screens, the tutorials and the simulated ads use UI Toolkit; crate taps are
  read in `Update` from the legacy Input manager (a touch counts as the mouse), which the Android
  back button uses too. If the project ever moves to only the new Input System, both need porting.
- Materials use URP Lit (the background URP Unlit) and fall back to Standard (Unlit/Texture).
  A player build may strip a shader that is only found by name: the CI build keeps them through
  materials in `Resources` (`CiGraphics`); a build made in the Editor needs the same.
