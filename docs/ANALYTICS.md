# Analytics (GameAnalytics)

Every CI build carries the [GameAnalytics SDK for Unity](https://docs.gameanalytics.com/integrations/sdk/unity/)
(`com.gameanalytics.sdk` 8.4.0, from its GitHub repository, in `ci/unity-manifest.json`). It sends
the game's events only after the player agrees on the first-launch card, and stops when they turn
statistics off in Settings. Without keys the builds still carry the SDK, switched off, and the game
keeps only its local log (`analytics.jsonl`).

## What it sends

The events in `Analytics`, mapped by `GaMapping` (`docs/GDD.md`, *Analytics*):

- level start, win and lose as progression events (`level_0012`): level funnels, D1/D7 retention;
- the level of the day as `daily_level:start`, `:win` and `:lose`, outside the level funnel; boosters used in it carry its
  number, over 1,000,000, as their level;
- boosters, ads shown, ad revenue, capsules, purchases, missions, paw prizes and tutorials as design
  events (`booster:magnet`, `ad_revenue:rewarded` with the dollars as its value, `tutorial:store`);
- each real-money sale as a business event: the product (`no_ads`), its price in cents and the
  player's currency, as the store charged it. GameAnalytics converts it to dollars for its revenue
  and ARPPU figures. Only a new order counts, never a product the store lists again at launch;
  the simulated store of test builds sells nothing.

The SDK adds its own session events and the device model, OS and country. Unity errors are not
sent (Sentry reports them, `docs/CRASHES.md`). Receipts are checked on the phone
(`docs/BILLING.md`), so the business events carry none.

## Remote configs (tuning without an update)

GameAnalytics' *Remote Configs* (and its A/B tests, which run through them) set the values below.
Each key is a whole number; a value outside its range, or not a number, is ignored and the default
stays. The game saves what it receives and plays with it from the next launch, so a price never
changes in the middle of a session. Players who did not accept statistics never start the SDK and
keep the defaults. In code: `Tuning` (keys, defaults, ranges), `AnalyticsConsent` (saving) and
`GameAnalyticsService` (reading).

| Key | Default | Range | What it sets |
|---|---|---|---|
| `basket_coins` | 2 | 0–20 | coins for a cleared basket |
| `max_basket_coins` | 3 | 0–50 | most coins for one basket, with combos |
| `win_coins` | 100 | 0–1000 | coins for a win (×2 hard, ×3 super hard) |
| `add_slots_cost` | 150 | 1–5000 | Add slots booster, in coins |
| `magnet_cost` | 200 | 1–5000 | Magnet booster |
| `shuffle_cost` | 100 | 1–5000 | Shuffle booster |
| `continue_coins` | 250 | 1–5000 | first coin Continue (doubles, up to ×4) |
| `interstitial_every` | 3 | 1–50 | an interstitial after every n-th level |
| `no_interstitials_up_to` | 5 | 0–200 | no interstitials up to this level |
| `banner_from` | 10 | 1–1000 | the banner shows from this level |
| `free_coins` | 100 | 0–1000 | coins for a free-coins ad |
| `free_coins_per_day` | 3 | 0–10 | free-coins ads a day |
| `starter_after_level` | 5 | 0–200 | starter pack offered after this level |
| `starter_coins` | 1500 | 0–20000 | coins in the starter pack |
| `starter_boosters` | 2 | 0–10 | each booster in the starter pack |

Not remote: the start coins, the coin packs (store products) and the levels. Level generation stays
the same for every player on a version, so difficulty changes ship in an update.

## Turning it on

1. Make a free account on [gameanalytics.com](https://gameanalytics.com), a studio, and two games:
   one for Android and one for iOS (each platform has its own keys).
2. In each game's *Settings > Game information*, copy the **game key** and the **secret key**.
3. Add four repository secrets (*Settings > Secrets and variables > Actions > Secrets*):
   `GA_ANDROID_GAME_KEY`, `GA_ANDROID_SECRET_KEY`, `GA_IOS_GAME_KEY`, `GA_IOS_SECRET_KEY`.
   The secret key signs what the game sends; keep it out of the repository, which is public.

## How a build sets it up

`Assets/Editor/CiAnalytics.cs` writes `Assets/Resources/GameAnalytics/Settings.asset` (git ignores
it), which the SDK reads in the game:

- the platform's keys from `-gaGameKey` and `-gaSecretKey`; without them it removes the asset, and
  `GameAnalyticsService` never starts the SDK;
- the build version, with `-test` added in test builds (`1.0-test`), so the dashboard's build
  filter keeps the emulator smoke test and testers' phones apart from players;
- the SDK's info log in test builds only; no error events.

## Checking it

With the secrets set, the build log says `CiAnalytics: GameAnalytics is on for Android, build …`.
Install the test build, accept statistics on the first-launch card and play a level: the game
shows up in GameAnalytics' *Realtime* view within a few minutes, and in the other views after the
next day's processing. `adb logcat -s Unity` shows the SDK's `Info/GameAnalytics` lines in a test
build.

## The stores' forms

Declare in Play's Data safety and App Store Connect's App Privacy: app interactions, purchase
history and device or other IDs, collected for analytics, not linked to the player's identity and
not used for tracking, optional (only with consent). The privacy policy (`docs/PRIVACY.md`) names
GameAnalytics.
