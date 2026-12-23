# Ads

The game shows ads through **AppLovin MAX** (`com.applovin.mediation.ads` 8.7.1 from AppLovin's
package registry, in `ci/unity-manifest.json`, with External Dependency Manager from OpenUPM).
The code is in place. Real ads need an AppLovin account and the settings below, which only the
owner of the game can create.

## What the game shows

| Ad | When | No Ads |
|---|---|---|
| Rewarded | Continue, boosters without coins, the daily free capsule, the store's free coins | stays |
| Interstitial | after every 3rd level won, from level 6 | removed |
| Banner | at the bottom from level 10, while playing; the machine is drawn above it | removed |

- **Consent:** before the first ad, MAX's consent flow asks for consent. In the EU that is
  Google's certified form; on iPhone it is the App Tracking Transparency prompt. Its text
  (`Texts.TrackingAsk`) is in all six languages: `CiIosPlist` writes an `InfoPlist.strings` per
  language, since MAX's own translations have no Romanian or Portuguese. In the EU, Settings shows a
  "Confidențialitate reclame" link to change the choice.
- **Without ads:**
  - In a release build without real ads, the offers paid with an ad are greyed out and no
    banner shows.
  - Test builds (`TEST_BUILD`, which every CI build has) show simulated ads instead: a dark
    screen with a countdown, and a grey "Banner (simulat)" strip.
- **SKAdNetwork:** MAX fetches its networks' SKAdNetwork ids from AppLovin at build time and adds
  them to Info.plist. If that fetch fails, `CiIosPlist` adds AppLovin's own id and the build log
  warns; rebuild to get the full list.
- **Failed loads** are retried after 2, 4, 8 seconds, doubling up to 64.
- **Ad revenue (ILRD):** MAX reports what each impression earned (`OnAdRevenuePaidEvent`, for
  rewarded, interstitial and banner ads). The game logs it as `ad_revenue` with the format, the
  network, the US dollars and how exact the figure is; figures MAX does not have (-1) are left out.
  With analytics consent it goes to GameAnalytics as the design event `ad_revenue:<format>`, with
  the dollars as the event's value, so the dashboard sums revenue per format, day or cohort.
  Simulated ads earn nothing. In code: `AdRevenue`, `AdFlow.Revenue`, `GaMapping`.
- **Do not sell or share (US states):** outside the GDPR regions, Settings has a "Nu vinde datele
  mele" switch, for the opt-out that US-state laws such as California's CCPA/CPRA give. It goes to
  MAX at once (`MaxSdk.SetDoNotSell`), MAX passes it to the networks, and the saved choice
  (`do_not_sell`) is set again before MAX starts on each launch. Ads stay, just not targeted. MAX
  tells only GDPR or not, so every other country gets the switch. The owner can also publish
  Google's US-states message in AdMob (*Privacy & messaging*). Test builds always show the switch.

## Set it up

1. **Account and SDK key.** Create an account at applovin.com, then *Account > General >
   Keys*, and copy the **SDK key**.
2. **The apps and ad units.** In the MAX dashboard, add the app twice (Android
   `com.ghemgames.purrloop`, then iOS). For each one, create three ad units: **Rewarded**,
   **Interstitial** and **Banner**. You get six ad unit ids in all.
3. **Privacy policy.** Publish one at a public address, for example with GitHub Pages. A
   draft in Romanian is in [PRIVACY.md](PRIVACY.md): fill in the contact address before
   publishing.
4. **Google's consent form.** In the EU it needs a GDPR message published in AdMob (*Privacy
   & messaging*). That takes a free AdMob account, even with AppLovin as the only network.
5. **Add them to the repository** on GitHub:
   - Under *Settings > Secrets and variables > Actions*, add the secret `MAX_SDK_KEY`.
   - Under *Variables*, add:
     - `PRIVACY_POLICY_URL` (Settings links it too, see `docs/RELEASE.md`);
     - `MAX_ANDROID_REWARDED`, `MAX_ANDROID_INTERSTITIAL`, `MAX_ANDROID_BANNER`;
     - `MAX_IOS_REWARDED`, `MAX_IOS_INTERSTITIAL`, `MAX_IOS_BANNER`.

   The next build turns MAX on: `CiAds` sets the key and the consent flow, and writes the ad
   unit ids into the build. If any of these values is missing, the ads stay off.
6. **Test ads.** In the MAX dashboard, add the phone as a test device (*MAX > Test Mode*), so it
   gets test ads and real ones are never clicked by mistake.

## How the build handles it

- `CiAds.SetUp` (editor) does three things:
  - adds the `APPLOVIN_MAX` define;
  - turns off MAX's Quality Service, which would call AppLovin's servers during the build;
  - sets the SDK key and the consent flow when the values above are there.
- On Android, `CiAds.ResolveAndroid` runs External Dependency Manager's resolver, which adds
  the AppLovin SDK's Android libraries.
- On iOS, the SDK comes as a CocoaPod: the Xcode job runs `pod install` and builds the workspace.
- `MaxAdService` sits in `Assets/Scripts/AdsMax`, outside the assembly definitions, so it sees
  the package's scripts whatever their assembly is called. It only passes MAX's callbacks to
  `AdFlow` (in Core) and its requests to MAX; `AdFlow` decides, and `AdFlowTests` covers it.
