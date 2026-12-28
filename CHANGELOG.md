# Changelog

What changed for players and for the release, newest first. Add a line under **Unreleased** with
every pull request that players would notice. When tagging a release (docs/RELEASE.md), rename
**Unreleased** to the version and date, and copy its player lines into the stores' "What's new".

## Unreleased (first release, 1.0)

### Game
- The game is called Purrloop.
- The game starts sooner.
- Nine colors of cats instead of five: orange, pink, navy and white join in, up to nine on the hardest levels.
- Bigger balls, crates and baskets: the machine fills the screen's width, and a board with fewer crates draws them bigger.
- A new board: crates stand still, in a different shape on every level, and opening one lets out the ones next to it.
- Balls collide from the moment they leave their crate, pile up in a wide funnel and run onto the belt in single file. The
  belt never stops and is faster: a lap takes 3.6 seconds.
- A full basket rises, shuts and is gone in white stars in half a second; no texts, coins or counters over the play.
- Four new pieces on the board: crates with an arrow that wait for the crate they point at (level 32), wooden crates over four
  others that break after three hits (42), surprise sacks (62) and an x2 gate that doubles the cats behind it (72). From
  level 85 on, every other hard level has all four.
- The walls around the crates follow the shape of the board, also where it is as wide as the machine.
- Plain dark grey machine and background, so the cats, crates and baskets are the only colors on the screen.
- The belt has 36 places and all of them are open from the start; levels are hard because of their crates and colors: up to
  40 crates on a board.
- The first booster, and Continue, send up to nine cats from the belt straight to their baskets.
- Every special crate and basket comes back often after its first level, instead of showing once.
- A tune plays while you play, and every sound is new: wood, marimba and small bells, in tune with it. Buttons, boosters,
  gifts, locks, refused taps and a full belt are heard too.
- The game is heard at all: in every build so far the scene had no audio listener, so all sounds were silent.
- Endless levels on a conveyor: tap crates, their cats pour into the funnel, roll onto the belt and
  fill the matching baskets. Fog, sleeping cats, padlocks, crate piles, tied crates, covered baskets, double baskets, chained baskets, moving baskets, rainbow baskets, key crates with padlocked baskets, twin crates, blinking baskets, turn crates that reverse the belt, color-changing baskets, glass crates, portal crates, two-color crates, clock crates, impatient baskets, mixed baskets, linked baskets, two-layer crates, a puppy riding the belt, masked cats, frozen crates, fuse crates, chameleon crates, tight belts and big balls come in as levels go on.
- Levels keep closer to their difficulty: a level is kept only if a second round of bot games
  confirms it, so a lucky measure no longer slips a too-hard level in (as level 215 was).
- Every ball is a cat's head in its own color, in crates, the funnel, on the belt and in baskets.
- The belt turns against the clock: cats fill the baskets from left to right.
- The won card waits for the last basket to leave and has its cats over it.
- 24 cat breeds with faces and moods, a collection, and capsules with the odds shown.
- Coins for wins, a daily gift over a seven-day week that a missed day does not reset, daily missions with a chest (ten kinds, among
  them the day's color, cats wearing accessories, special crates and a level won without help), and boosters
  (from the starter pack and every third win in a row).
- Paw week: a weekly event where won levels give paws (hard ones more) towards five prizes.
- Cat road: the levels in chapters named after the places the cats pass through, each with a prize
  at its end; tap the level to see the road.
- Cat road: every fourth chapter's prize brings a capsule, opened free without an ad.
- Cats for coins: in the collection, any cat not owned yet can be bought by name at a fixed price, by rarity.
- Level of the day, from level 25: one extra level a day in Missions, with 150 more coins for its win.
- Collection prizes: every cat of a rarity owned pays coins and an accessory only won there (a bell, headphones, a halo, a laurel wreath).
- Wardrobe: six accessories to buy with coins (a bow up to a crown), worn by every cat or by the
  cats of one ball color.
- Season festivals in spring (April), summer (July), autumn (October) and winter (December): won
  levels bring coins and two accessories only won there, eight in all: a flower crown and a
  butterfly, sunglasses and a straw hat, a maple leaf and a witch hat, a scarf and a woolly hat.
- Continue for coins or a rewarded ad on the lost card.
- Tutorials for the first tap and each crate kind.

### Store and ads
- In-app purchases (coin packs, starter pack, No Ads) through Google Play and the App Store, with
  Android receipts checked against the Play license key; a refunded No Ads is taken back.
- Ads through AppLovin MAX: rewarded, interstitial, and a bottom banner from level 10. No Ads
  removes the interstitials and the banner.
- Privacy: the GDPR consent form in the EU, Apple's tracking prompt on iPhone, and a "do not sell
  my data" switch elsewhere. Statistics only with the player's consent.

### Settings and comfort
- Romanian, English, Spanish, Portuguese, German and French.
- Sound, music, vibration, color symbols for color-blind players, reduce motion, larger text (which
  follows the phone's font size until changed), reminders and statistics on or off; screens and
  buttons read by TalkBack and VoiceOver; privacy policy, contact, credits and version.
- Local reminders for the daily gift, the missions and coming back.
- A store rating prompt after a win streak.

### Under the hood
- Saves with a backup copy; daily rewards follow the real time, not the phone clock.
- Crash reports through Sentry, when its key is set; release builds upload their native symbols,
  so native crashes show function names.
- Statistics through GameAnalytics, only with the player's consent and when its keys are set,
  sales included.
- Coin rewards, prices and ad cadence can be tuned from GameAnalytics without a store update.
- Android: target API 36, 16 KB memory pages and the Play Billing version checked on every build.
- iOS: iPhone and iPad, full screen, tracking text and SKAdNetwork ids; release builds are signed
  and uploaded to TestFlight once the Apple secrets are set.
- Not offered in Belgium (paid loot boxes).
