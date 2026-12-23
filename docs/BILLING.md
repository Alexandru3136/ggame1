# In-app purchases

The game sells through **Unity IAP 5** (`com.unity.purchasing`, in `ci/unity-manifest.json`):
Google Play Billing on Android, StoreKit on iOS. The code is in place; selling for real needs the
store accounts and products below, which only the owner of the game can create.

## How it behaves

- The products and their ids are in `Store` (`Core`). The same ids are used in both stores:

  | Product id | Type | What it gives |
  |---|---|---|
  | `coins_small` | consumable | 1,000 coins |
  | `coins_medium` | consumable | 3,000 coins |
  | `coins_large` | consumable | 8,000 coins |
  | `no_ads` | non-consumable | no interstitials (rewarded ads stay) |
  | `starter` | non-consumable | 1,500 coins, 2 of each booster and a rare breed, named in the store; offered from level 6 |

- Prices come from the store, in the player's currency. The prices the game was planned with
  (9,99 / 24,99 / 49,99 lei for the coin packs, 24,99 lei for No Ads, 9,99 lei for the starter
  pack) are set on the store side.
- A paid order is given and saved first, and only then confirmed to the store. If the game
  stops between the two, the store hands the order over again at the next launch.
- At every launch the store lists the one-time products the player owns. On a new install, or
  after the save was lost, No Ads and the starter pack come back. The game ignores the ones the
  save already has.
- **Receipts are checked on the phone.** On Android an order is given only if its receipt is signed
  by Google Play for this app (Unity IAP's `CrossPlatformValidator`, in `ReceiptCheck`, Android
  builds only), so a
  patched billing app cannot hand out coins or No Ads. An order that fails is never confirmed, and
  Google Play refunds it after three days. On iOS StoreKit 2 checks every transaction itself. There
  is no server check yet: that needs a small backend (audit M11).
- **Refunds.** A refunded or revoked No Ads is taken back, and ads return. Google Play no longer lists
  a refunded product among the purchases the game asks for at launch (only once the store is
  ready), and StoreKit reports a revoked one. A refunded starter pack keeps what it gave: its coins
  and boosters are likely spent. Signing in to Google Play with another account also drops No Ads,
  since the purchase belongs to the account that bought it.
- iOS shows a "Restaurează cumpărăturile" link in the store, as Apple requires.
- A purchase that is cancelled, fails or waits for approval shows a short message saying so;
  nothing is charged until the store says it was paid.
- **When the store does not answer** (no internet, no Google Play on the device, products not
  set up yet):
  - A release build shows the prices as "Indisponibil".
  - The game asks the store again after 2, 4, 8 … seconds, up to once a minute, and at once
    when the store screen opens, so the prices come back without a restart.
  - Test builds use the simulated "Cumpărare simulată" sheet instead. Test builds are the
    Editor and builds with the `TEST_BUILD` define, which `CiBuild` adds to every CI
    build.
  - A store release build is made without that define ([RELEASE.md](RELEASE.md)).

## Google Play (Android)

1. **Developer account.** Create one at play.google.com/console. It costs a one-time fee of
   USD 25 and needs an identity check.
2. **The app.** Create it in the Play Console with the package name `com.ghemgames.purrloop`. The
   package name is fixed for good after the first upload; `CiBuild.ApplicationId` holds it.
   Then copy the app's license key from *Monetize > Monetization setup* into the repository
   variable `GOOGLE_PLAY_PUBLIC_KEY` (*Settings > Secrets and variables > Actions > Variables*).
   It is a public key, not a secret. An Android release build stops without it, since it
   checks every purchase against it; test builds work without it.
3. **Upload key.** Make an upload key, kept apart from the CI test key. Play signs the
   published app itself (Play App Signing). The upload key only proves the uploads come from
   you.
4. **First upload.** Build an Android App Bundle (`.aab`) signed with that key, without
   `TEST_BUILD` (a release build), and upload it to **Internal testing**. Play only lets you create
   in-app products once a build that uses billing is uploaded.
5. **Products.** Under *Monetize > In-app products*, create the five products with the ids
   above and set their prices.
6. **Testers.** Under *Settings > License testing*, add the testers' Google accounts. Their
   purchases are never charged.
7. **Test.** Install the internal test from the Play Store link on a real phone and buy each
   product.

[RELEASE.md](RELEASE.md) shows how to make that bundle and set up the upload key.

## App Store (iOS)

1. An Apple Developer Program membership (USD 99 a year).
2. The app in App Store Connect, with the same bundle id.
3. The five in-app purchases, with the ids and types above, and the Paid Apps agreement.
4. Sandbox testers, under *Users and Access*.
5. A signed build for a real iPhone or TestFlight. CI only builds for the simulator today.
