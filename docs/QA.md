# Device QA

What to check by hand on real phones before a release, and on which phones. The automated checks
(`dotnet` tests, the compile check, the level audit and the Unity builds) cannot see the stores,
the ads, the system bars or a slow phone. These checks can.

CI already starts every test build on an Android emulator and taps a few crates (the smoke test
in [BUILDS.md](BUILDS.md)), so a crash at launch shows up there first.

Run the whole list before every release candidate. After a change to the store, the ads or the
save, run the matching part again.

## Which build

| Build | Store and ads | Use it for |
|---|---|---|
| Test build (every CI build, `TEST_BUILD`) | simulated: the "Cumpărare simulată" sheet, a dark ad screen, the grey banner strip | play, layout, interruptions, the back button, the save |
| Release build: Play *Internal testing* / TestFlight | real: Play Billing and App Store with test accounts, MAX in test mode | purchases, restore, consent, real ads |

- Release builds come from [RELEASE.md](RELEASE.md).
- Testers need setting up first:
  - Play: license testers ([BILLING.md](BILLING.md), *Testers*).
  - App Store: sandbox testers.
  - Ads: each phone added under *MAX > Test Mode* ([ADS.md](ADS.md)).
- The log line `Purrloop <version>, test build.` or `... release build.` says which build is
  installed.

## Devices

| Phone | Why | Check most |
|---|---|---|
| Low-end Android, 3 GB of memory (for example a Galaxy A-series), Android 10–12 | the Medium graphics tier, slow level starts, heat | Play, Speed |
| Recent Pixel, Android 15 or 16, gesture navigation | edge-to-edge, the cutout, target API 36 | First launch, Play |
| Any Android with 3-button navigation | the bottom inset: baskets must not sit under the buttons | Play |
| Oldest Android you can get (the minimum is Android 7.1, API 25) | old WebView and Play services | First launch, Purchases |
| Small iPhone (SE, 4.7") | the narrowest layout | First launch, Play |
| iPhone with a notch or Dynamic Island | the top bars under the cutout, the home indicator | First launch, Play |
| iPad | the build is iPhone and iPad (full screen): the wide layout | Play, Settings |

## Checks

Tick each line, and note the phone and the build next to anything that fails.

### First launch (fresh install)

- [ ] **EU, release build:** Google's consent form shows before the first ad.
- [ ] **iPhone:** the App Tracking Transparency prompt shows with the game's own text, in the
      phone's language (check Romanian and English).
- [ ] **Analytics:** the analytics question shows once, and the answer stays after a restart.
- [ ] **Language:** the game speaks the phone's language (Romanian, English, Spanish,
      Portuguese, German or French; English for any other), and each tap on the Settings row
      moves to the next language at once. Check that the longer German and French texts still fit.
- [ ] **Tutorial:** the first-tap arrow points at a crate. The full-belt card shows the first time
      the belt fills.
- [ ] **Top:** the top bars sit below the status bar, notch or cutout.
- [ ] **Bottom:** nothing sits under the navigation bar or home indicator.

### Play

- [ ] **Crate taps:** tapping a crate opens it. Tapping the HUD (boosters, coins, Collection,
      Capsules) never opens the crate under it.
- [ ] **Padlocked crate (level 23):** the crate shows its color, a gold padlock and dots under it, and a
      card explains it once. Tapping it twists it. Each crate opened elsewhere takes a dot; with the
      last one the padlock goes and the cats show, and then it opens. The padlock reads well on a phone.
- [ ] **Board (any level):** crates stand still; tapping one that is shut in by others only twists it. Opening a crate
      leaves its place empty and the lids of the ones next to it come off.
- [ ] **Crate pile (level 27):** some crates have a dark bar with white dots at their near edge, and a card points
      at one once. Opening one brings the next crate up on the same place, with a dot fewer; after the last the place is empty.
- [ ] **Tied crates (level 34):** two pairs of neighboring front crates have a rope between them, and a
      card explains it once. A tap on either opens both and both pour; with cats still in the funnel
      the tap only wobbles the crate. The rope reads well on a phone.
- [ ] **Covered baskets (level 41):** some baskets waiting under the belt are grey lids with a "?", and a
      card points at one once. When the basket in front of a lid fills, the lid comes off and its color
      shows as it moves up; a shuffle that brings a lid forward shows its color too. The "?" reads well on a phone.
- [ ] **Frozen crates (level 52):** some crates carry a pale block of ice, their color still showing around it,
      and a card points at one once. The first tap cracks the ice with a snap and the crate pops back with its
      cats; the next tap opens it. With the funnel full the ice still cracks. The ice reads well on a phone.
- [ ] **Double baskets (level 75):** on the hard levels, a few baskets are two rows long with six holes, and
      a card points at one once. Six cats land in it, three to a row, before all six pop and it goes; the
      baskets behind slide up two rows. The long basket reads well on a phone.
- [ ] **Fuse crates (level 92):** two front crates carry a column of dark dots down their right edge with a
      spark on top, and a card points at one once. Each crate opened elsewhere takes a dot away; opening the fuse
      crate takes the fuse off. When the last dot burns, the lost card says "Fitilul a ars" and its Continue reads
      "Fitil nou · 250": it lights the fuse again with 3 dots, the belt keeps its slots. The dots read well on a phone.
- [ ] **Chameleon crates (level 112):** two or three front crates of different colors carry a white ring at the top
      right corner with a bead of another chameleon's color, and a card ("Cutie cameleon") points at one once. Each
      crate opened anywhere passes the colors one to the left: every chameleon pops in its new color, the one its bead
      showed, and the cats it pours are that color. A last chameleon left alone loses its bead and keeps its color.
- [ ] **Chained baskets (level 132):** two baskets, second or third in their column, carry a grey chain with a gold
      padlock and three white dots, and a card ("Coș cu lanț") points at one once. At the front it takes no cats;
      each basket cleared in another column takes a dot away and the basket pops without the chain at the last one.
      Magnet skips it while chained; Shuffle never brings it forward. The chain reads well on a phone.
- [ ] **Moving baskets (level 152):** two baskets, second or third in their column, carry a white arrow at one end, and
      a card ("Coș călător") points at one once. At the front, each basket cleared in another column slides it one
      column the arrow's way, swapping with the basket there; the cats already in either hop across with their basket.
      At an edge the arrow turns back. The cats on the belt then drop where its color went.
- [ ] **Rainbow basket (level 172):** a white double basket with colored stripes at its ends, second or third in a
      column; a card ("Coș curcubeu") points at it once. At the front it takes only cats that no front basket of their
      color takes, of any color. The colored baskets it left short leave as they are once their color runs out, and the
      level still ends in a win.
- [ ] **Key crates (level 192):** two crates carry a gold key down their right edge, two baskets a gold padlock; a card
      ("Cutie cu cheie") points at a key crate once. A padlocked basket takes no cat; opening a key crate unlocks the
      padlocked basket nearest the front. The key and the padlock read well on a phone.
- [ ] **Twin crates (level 212):** two pairs of crates carry a white diamond with one or two dots; a card ("Cutii
      gemene") points at a front twin once. Opening it opens its twin too, pulling it out from behind its column's front
      crate if it is there, and both crates' cats come down. With cats still in the funnel the tap wobbles instead.
- [ ] **Blinking basket (level 232):** two baskets behind the front carry a white eye; a card ("Coș care clipește")
      points at one once. Each crate opened shuts them (closed eye, grey shutter) or opens them again; a shut one at the
      front takes no cat while its color goes round the belt. The eye reads well on a phone.
- [ ] **Turning belt (level 252):** two crates carry a white ring with a dark head; a card ("Bandă care se întoarce")
      points at one once. Opening it turns the belt the other way with no jump of the cats or pockets; the next one turns
      it back.
- [ ] **Color basket (level 272):** one basket behind the front carries white swirls; a card ("Coș care își schimbă
      culoarea") points at it once. Each crate opened turns it to the next color while it is empty; its first cat fixes
      the color and the swirls go. The level still ends with every basket cleared.
- [ ] **Glass crate (level 292):** two crates carry a pale frame with white glints; a card ("Cutie de sticlă") points
      at one once. A tap on one only wobbles it; opening a crate in a column next to it breaks the glass, then one tap
      opens it.
- [ ] **Portal crate (level 312):** two crates carry a violet ring and white chevrons; a card ("Cutie portal") points at
      one once. Opening one also opens the front crate of the column the chevrons point to, and both crates' cats pour
      into the funnel together.
- [ ] **Two-color crate (level 332):** two crates show a last row of cats in another color; a card ("Cutie bicoloră")
      points at one once. Opening one pours that row's color first, then the crate's own.
- [ ] **Clock crate (level 352):** two crates carry a white dial with dark ticks; a card ("Cutie cu ceas") points at one
      once. Each crate opened elsewhere takes a tick off the ones at the front; at zero the crate opens itself and its
      cats pour into the funnel, or, with the funnel full, the dial turns orange until a later tap.
- [ ] **Impatient basket (level 372):** two baskets behind the front carry three orange beads; a card ("Coș nerăbdător")
      points at one once. At the front, each tap that opens a crate takes a bead; with none left the basket goes out and
      comes up at the back of its column. A cat dropped in it takes the beads off and it stays.
- [ ] **Mixed basket (level 392):** two dark baskets behind the front have holes in two colors; a card ("Coș mixt")
      points at one once. At the front, each cat lands in a hole of its own color, and one whose holes are taken rides on.
- [ ] **Linked baskets (level 412):** two baskets side by side behind the front share a pink bow; a card
      ("Coșuri legate") points at one once. The first one filled stays until the other is full, then both leave together.
- [ ] **Two-layer crate (level 432):** two crates show another color under them and in a corner; a card ("Cutie cu două
      straturi") points at one once. A tap pours the top cats and the lower layer comes up; a second tap pours it.
- [ ] **Puppy on the belt (level 452):** a puppy rides the belt with six dots over its head; a card ("Cățel pe bandă")
      points at it once. Each cleared basket takes a dot; with the last it pops off and its place on the belt is free.
- [ ] **Masked cats (level 472):** two gray crates wear a mask; a card ("Pisici mascate") points at one once. Their cats are
      gray in the funnel, with no symbol even with the color-blind option on, and take their color as they enter the belt.
- [ ] **Arrow crates (level 32):** six closed crates have a white arrow; a card ("Cutie cu săgeată") points at one once. Each
      opens its lid only when the crate its arrow points at is gone, not when another place beside it empties.
- [ ] **Wooden crate (level 42):** boards cover four crates; a card ("Ladă de lemn") points at them once. Three crates opened
      beside it knock off one plank, the other, then the boards, with a knock each and a crack at the end.
- [ ] **Surprise sacks (level 62):** four sacks lie behind the front row; a card ("Sac surpriză") points at one once. Each
      stands up with an orange bow when it can come out, and shows its color only as the cats pour.
- [ ] **x2 gate (level 72):** a green "x2" banner spans two places; a card ("Poarta x2") points at it once. Nine cats go in
      behind it and eighteen come out, splitting under the banner.
- [ ] **All four (level 85):** a wooden crate, sacks, arrows and a gate on one hard board.
- [ ] **Interstitials:** none in levels 1–5. From level 6, one after every third level won.
- [ ] **Banner:** shows from level 10 while playing, and the machine stays above it.
- [ ] **Lost card:** Continue for coins (250, then 500 and 1,000 in the same level) and Continue with
      an ad each give 4 belt slots; the coin button is greyed out when the coins are short, and the
      top bar's store still opens over the card. Retry restarts the level.
- [ ] **Win streak:**
  - Every third win in a row gives a booster.
  - Losing ends the streak, even if the app is closed on the lost card; Continue keeps it.
- [ ] **Boosters:** each one works, with and without enough coins (without coins it offers an ad).
- [ ] **Yarn:** a new player starts with 1 ball; winning level 1 shows "+1" on the won card and pays for
      the first capsule. Buying coins leaves the capsule button as it was.
- [ ] **Starter pack:** the store names its cat, and that cat joins the collection.
- [ ] **Cats for coins:** in the collection, a cat not owned shows a dark shape and a price. A tap scrolls to the top
      and shows its face, name and price button; nothing is spent yet. The button takes the coins once, adds that cat
      and asks which balls it goes on. With too few coins a message says how many are missing.
- [ ] **Collection prizes:** each rarity shows how many cats are owned and its prize. Tapping an unfinished one says how
      to win it. The last cat of a rarity, from a capsule or for coins, turns it green and puts a red dot on the
      Collection button; claiming pays the coins once and puts the accessory on every cat.
- [ ] **Capsules and Collection:** opening a capsule adds the cat, and equipping it changes that
      color's faces.

### Purchases (release build, test accounts)

Buy each product: the three coin packs, No Ads and the starter pack.

- [ ] **Coins and starter pack:** the coins or the pack arrive at once, and a message says so.
- [ ] **No Ads:** the banner and the interstitials disappear. Rewarded ads stay.
- [ ] **Starter pack timing:** it is offered only after level 5, and only until it is bought.
- [ ] **Cancelled purchase:** cancelling the payment sheet gives nothing, a message says it was
      cancelled, and the store still works.
- [ ] **Declined payment:** Play's "always declines" test card gives nothing, and a message says the
      purchase failed.
- [ ] **Slow payment:** Play's "slow test card" shows a message that the payment waits. It approves
      later, and the product arrives without a restart.
- [ ] **Reinstall:** uninstall and install again. No Ads and the starter pack come back on the first
      launch.
- [ ] **iPhone Restore:** the store's Restore link brings them back too.

### Interruptions

- [ ] **Offline launch (release build):** start in airplane mode. The game plays, and the store
      says it does not answer. Turn airplane mode off: within a minute, or at once when the store
      opens again, the prices come back without a restart.
- [ ] **Purchase:** switch apps while the payment sheet is open, come back, and finish or cancel.
- [ ] **Rewarded ad:** switch apps during it. The reward comes only for an ad watched to the end.
- [ ] **Call or alarm:** during a level, the game pauses and goes on where it was.
- [ ] **Killed mid-level:** kill the app during a level. It starts again on the same level, and
      the wallet keeps its coins. Coins earned in a level are paid only when it is won.

### Back button (Android)

- [ ] **In play:** opens the pause card.
- [ ] **Screens:** closes the open screen (Settings, Store, Collection, Capsules).
- [ ] **Payment sheet (test build):** cancels the simulated sheet.
- [ ] **During an ad:** does nothing.

### Phone settings

- [ ] **Rotation:** turning the phone does nothing. The game is locked to portrait.
- [ ] **Text size:** with the phone's largest font size, Settings shows "Text mai mare" on and every
      screen's small text larger (1.3 times at most); nothing is cut off or runs out of its card
      (Settings, store, collection, capsules, missions, the win and lost cards, tips, toasts). The
      switch off brings the designed sizes back at once, and the choice survives a restart. The
      smoke test's `large-daily.png` and `large-pause.png` show two cards at 1.3.
- [ ] **Screen reader:** with TalkBack (Android) and VoiceOver (iPhone) on, swipe through the HUD,
      Settings, the store, the collection, missions, the daily gift and the win and lost cards.
      Each button says its name (the gear "Setări", "+" "Magazin", "×" "Închide", boosters with
      their count), each Settings row says "Pornit" or "Oprit", and a double tap does what a tap
      does. The focus box sits on the button it reads. With a card open, nothing under it is read;
      a toast is said aloud; landing on a row below the fold scrolls the list to it.
- [ ] **Reduce motion is kept:** switch "Mai puține animații" and restart; it stays as set.
- [ ] **Dark mode:** the system's dark mode does not change the game's colors.
- [ ] **Reduce motion:** switch "Mai puține animații" on in Settings. Tapping a sleeping crate
      does not wobble it, cats land without bouncing or squashing, the capsule globe does not shake
      and "+3" texts fade without rising. With Android's *Remove animations* on, a fresh install
      starts with the switch on.
- [ ] **Colors:** on a super hard level (x0 from 30) eight or nine colors are on the board, none taken for another
      on the belt; white cats do not look like hidden (gray) crates.
- [ ] **Sizes:** a level with few crates (x6) has them bigger than a full board (x0); nothing leaves the machine's rim.
- [ ] **Color symbols:** switch "Color symbols" on in Settings during a level. Every ball (in the crates,
      the funnel, on the belt and in the baskets) and every empty basket hole shows its shape at once;
      switching it off removes them. The choice stays after a restart.
- [ ] **Do not sell (outside the EU):** Settings shows "Nu vinde datele mele"; in the EU it does not
      ("Confidențialitate reclame" shows instead). Switched on, it stays on after a restart, and the
      log shows MAX's do-not-sell set before it starts.
- [ ] **Clock turned back:** set the clock back a day. The daily free capsule, the daily gift and
      the free coins do not come back.
- [ ] **Clock set ahead (Android):** take the daily gift, set the clock a day ahead and reopen the
      game. No new gift, free capsule or free coins until a real day has passed. After a phone restart
      the clock is believed again.

### Daily missions

- [ ] **Opening:** the Missions button (beside Settings) shows from level 5, with an arrow the first time.
      Before level 5 it is hidden.
- [ ] **Counting:** fill baskets, make a combo, use a booster, open a capsule, win a level (a hard one
      too). Each finished mission has a full bar and the button gets a red dot; nothing is written over the play.
- [ ] **New kinds:** "Umple 6 coșuri roșii" shows the red cat in its accessory and counts only red
      baskets. "Pune 20 de pisici cu accesorii în coșuri" comes up only with an accessory worn and counts
      the cats of the dressed colors. "Deschide 3 cutii speciale" comes up only from level 23 and counts
      sleepy, padlocked, frozen, tied, chameleon and fuse crates. "Câștigă un nivel fără boostere sau Continuă" does not
      count a level won after a booster or a Continue. Buying an accessory changes tomorrow's missions, not today's.
- [ ] **Claim:** "Claim +N" adds the coins once; the row says "Claimed". With all three claimed the chest
      gives 100 coins and the booster it names.
- [ ] **Level of the day:** winning level 24 says it is open. Its gold row under the chest starts it; the level pill says
      "Nivelul zilei". Winning pays the coins shown, +150 among them; Continue goes back to the player's own level, from its
      start. Lost, it can be retried, or left with Back in Missions; the win streak stays. Once won, the row says so
      until midnight. Closing the game during it opens the player's own level.
- [ ] **New day:** the next day brings three new missions, empty. Turning the clock back a day brings none.
- [ ] **Save:** progress and claims stay after closing the game from the recent apps.

### Paw week

- [ ] **Paws:** under the chest, "Paw week" shows "Prize 1 of 5" with 0 / 5 paws and the days left
      (7 on a Monday). A won level adds 1 paw, a hard one 2, a super hard one 3.
- [ ] **Prize:** at 5 paws a line on the won card says the prize is ready and the Missions button gets its dot. "Claim
      +100" adds the coins; the row moves to prize 2 (12 paws) and names its booster. After prize 5
      the row says "Claimed".
- [ ] **New week:** set the clock to next Monday: prize 1 again, 0 paws. Turning the clock back brings
      no new week. Paws and prizes stay after closing the game.

### Season festivals

- [ ] **Season:** set the date to 1 April, 1 July, 1 October and 1 December in turn: "Spring
      festival", "Summer festival", "Autumn festival" or "Winter festival" shows under the paw week
      with "Prize 1 of 4", 0 / 8 points and the days left; on the 11th of the next month it is gone,
      and in June nothing shows.
- [ ] **Prizes:** won levels add points as paws do. At 8 a line on the won card and the Missions dot; "Claim +250"
      adds coins. Prize 2 (20) names its accessory without a coin: claiming puts it on every cat.
      Prize 4 (50) gives the second one.
- [ ] **Wardrobe:** during a festival its two accessories show with a grey "Spring prize" (or summer,
      autumn, winter) button that says where they are won; once won, "Wear"/"Worn" as the others. Out of
      season, only the ones won show. The longest tag ("Prêmio de primavera") fits its button.
- [ ] **Look:** the flower crown, butterfly, sunglasses, straw hat, maple leaf, witch hat, scarf and
      woolly hat read on light, dark and striped fur. The longest name ("Pălărie de vrăjitoare") fits
      its wardrobe card and the festival row in Missions.

### Cat road

- [ ] **Open:** tapping the level pill opens "Cat road": "Chapter 1: Kitchen", levels 1–10, ten dots
      in two rows joined at the right, the next level gold, the last dot a coin. "Next: Garden".
- [ ] **Chapter done:** winning level 10 shows "Chapter done: Kitchen!" and a red dot on the level
      pill; on level 11 an arrow points at it once. The road shows the Kitchen prize first; "Claim +150"
      adds the coins and a booster, and the dot goes away.
- [ ] **Look:** a 25-level chapter (level 46+) fits five rows on a small phone, and a four-digit
      level number fits its dot. Each language's place names fit the card.
- [ ] **Save:** a taken prize stays taken after closing the game from the recent apps.
- [ ] **Capsule:** chapter 4's prize (level 70) says "+ booster · a capsule". Claiming it closes the
      road and opens the capsule machine; the green button reads "road gift · 1" and opens a capsule
      without an ad. Closed before opening, the capsule is still there after restarting the game.

### Wardrobe

- [ ] **Open:** the collection's "Accessories" button closes it and opens "Wardrobe": a row with
      "All" (gold) and nine color swatches in two rows, then eleven cards (Nothing worn, then the six accessories
      with their prices, then the four collection prizes, grey until won), two to a row.
- [ ] **Buy:** with 600 coins, tapping the bow's price takes 600 coins and puts a bow on every cat:
      the balls on the belt, the baskets and a sleeping crate. Too few coins shows how many are missing.
- [ ] **Look:** each accessory reads on light, dark and striped fur; the party hat and crown are not
      cut at the top of the ball. "Wear" on another bought one swaps it; "Nothing" takes it off.
- [ ] **Colors:** tap the red swatch: it gets a white ring and the cards show the red balls' cat.
      "Wear" on an accessory puts it only on the red balls' cats; the toast names the red balls. Back
      on "All", no card shows Worn while the colors differ; "Wear" there puts one on every cat.
- [ ] **Save:** bought accessories and each color's one stay after closing the game from the recent apps.

### Notifications

- [ ] **Ask:** a fresh install does not ask for notifications at launch. Taking the first daily gift
      (level 3) asks once (Android 13+ and iOS); refusing it does not ask again.
- [ ] **Daily gift:** with the gift taken, put the game away and set the clock to 18:00 the next day
      (or wait). "Your daily gift is ready" shows with that day's coins. Opening the game clears it.
- [ ] **Daily gift after a missed day:** take a gift, stay away for two days or more and open the game: the card is
      on the next day of the week, not on day 1, and gives one gift.
- [ ] **Come back:** after 3 days away "Level N is ready to play" shows, with the level reached.
- [ ] **Missions (level 5+):** take the gift, leave missions unfinished and put the game away before
      18:00. At 18:00 "Today's missions are waiting" shows with the number left. All done: none shows.
- [ ] **Icon (Android):** the notification's small icon is a white cat head, not a white square.
- [ ] **Setting off:** switch Notifications off in Settings and put the game away. Nothing shows.
- [ ] **Restart (Android):** restart the phone before 18:00. The reminder still shows.

### Save

- [ ] **Updates:** progress, coins, cats and settings survive an update over an older build.
- [ ] **Broken save:** a broken `save.json` is replaced by the backup, and the player is told.
      Test build: replace the file through `adb push` with a few bytes of text.
- [ ] **Low storage:** with the phone's storage nearly full, the game keeps playing and does not
      crash when it saves.

### Speed (low-end phone)

- [ ] **Smoothness:** ten minutes of play without stutters. In a test build the log shows the
      graphics tier (`Graphics: Medium (… MB).`) and any step down.
- [ ] **Next level:** starts without a pause. The log says `Level N was ready`.
- [ ] **Heat:** the phone is not uncomfortably warm after twenty minutes.

## Reporting a problem

Send:
- the phone and its OS version;
- the build (the `Purrloop <version>` log line);
- what you did, and a screenshot or a screen recording;
- for a crash or a freeze on Android, the log, from a PC with the phone on a cable:

```powershell
adb logcat -d -s Unity AndroidRuntime > catconveyor-log.txt
```
