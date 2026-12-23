# Trying the game on an iPhone without a paid Apple account

An iPhone installs only apps signed by an Apple account. A free Apple ID can sign one for your own
iPhone. For other testers and for the App Store, use TestFlight ([RELEASE.md](RELEASE.md)), which
needs the paid account.

## Make the IPA

In GitHub: **Actions > Builds > Run workflow**, tick **iphone** and run it. The run keeps
`Purrloop-unsigned.ipa` as an artifact for 14 days. It is a test build (`TEST_BUILD`): the store and
the ads are simulated until the real ones are set up.

## Install it from Windows

1. Install iTunes and iCloud from Apple's site (Sideloadly does not work with the Microsoft Store
   ones), then [Sideloadly](https://sideloadly.io), which links to both. Sideloadly is not made by
   Apple and asks for an Apple ID and its password: use one made only for tests.
2. Connect the iPhone by cable and tap **Trust** on it.
3. In Sideloadly choose the IPA and the iPhone, enter the Apple ID and press **Start**.
4. On the iPhone, turn on **Settings > Privacy & Security > Developer Mode** and restart it.
5. Trust the Apple ID in **Settings > General > VPN & Device Management**, then open the game.

## Limits of a free Apple ID

- The app stops opening after 7 days. Install it again over the old one, with the same Apple ID, to
  keep the progress.
- Up to three such apps on an iPhone at a time.
- Sideloadly gives the app an id of its own, so this copy and one from TestFlight are separate apps.
