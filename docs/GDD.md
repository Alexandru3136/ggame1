# Purrloop — Game Design Document (v0.1)

Working title. Android first (Google Play), portrait, offline.

## Pitch

A conveyor marble-sorting puzzle where every marble is a glossy ball in a vivid color
with a cat face printed on it. Open crates, balls ride a looping belt and drop into the
basket of their color. A crate holds nine balls; a basket takes three, so one crate
fills three baskets. Between levels, players collect cat breeds
from capsules; the equipped breeds appear as the faces printed on the balls.

Differentiation vs. existing marble sorters:
- Cat faces with moods (happy, sleepy, grumpy): short-video friendly.
- Collection of breeds with rarities as the long-term goal and main IAP sink.
- Variety from level design (crate kinds, capacity, buried colors), not from new ball shapes.
- Cascading combos when a new basket rises.

Why balls: a sphere with a printed face looks polished without character modeling,
and the gameplay stays identical to a proven mechanic. The color (gameplay) and the cat
(cosmetic) are separate: sorting reads as clearly as in the reference game, and a rare
breed is visible on every ball. Name, art and levels are our own;
only the mechanic is shared.

Playable mockup: https://claude.ai/artifact/JJsmTRdzbeWR2E2b46ycUX

## Screen layout

Top to bottom, as in the mockup:
1. **HUD:** settings, level, coins; boosters row with Collection (left) and Capsules (right).
2. **Machine:** a framed grid of crates (5 columns x 3 rows) on tiles. Each crate holds
   9 balls in a 3x3 grid, each a cat's head in its color.
3. **Funnel:** the machine narrows into a neck wide enough for three balls side by side.
   Opened crates pour their balls into the funnel from above; balls bounce, collide,
   roll down and settle in the neck (light physics, no fixed queue order).
4. **Belt:** a stadium-shaped loop with 26 round pockets. The neck ends on three entry
   slots; a ball at the bottom of the neck drops into the free pocket below it. The belt turns
   against the clock, so cats pass the baskets from left to right. The cat face shows
   everywhere: in crates (asleep in a sleepy one), the funnel, the belt and baskets; only a
   masked cat hides it until the belt.
5. **Baskets:** four columns of stacked baskets under the belt, each basket a bar with
   3 holes; three baskets per column are visible. A matching ball drops from the belt into
   the active (top) basket; when it fills, it leaves and the stack rises.

## Core rules

| Element | Rule |
|---|---|
| Board | Grid of crates, columns of stacked crates. Only the front crate of each column is tappable. When it is opened, the crate behind slides forward. |
| Funnel | Holds at most 18 balls (two crates). A crate opens only if all 9 of its balls fit; otherwise it twists, as a sleepy crate does. This keeps balls from piling over the crates and leaves room for a Continue to help. |
| Crate | Holds 9 balls of one color. One crate fills exactly three baskets. In code and level data a ball is a `Cat` and its color a `Coat`. |
| Belt | Closed loop with a fixed number of pockets (26). Moves one slot per tick. A level sets the capacity (20 on normal levels, 16 on spikes): that many pockets are open, the rest carry a padlocked lid and travel with the belt empty. |
| Entry | Balls fall at once from the bottom of the funnel neck into any free entry slot (3 slots under the neck): on the tap and again on every tick. A ball waits only while no open, empty pocket is under the neck. |
| Baskets | 4 columns, each a queue. Only the top basket is active. It accepts 3 balls of its color. |
| Drop | Each column has a fixed drop slot on the belt, the one nearest its basket's centre. The baskets sit edge to edge, so the drop slots are 3, 3 and 2 slots apart. A ball on that slot drops if its color matches the active basket and the basket is not full. |
| Clear | A full basket leaves and the next one in the column becomes active. |
| Combo | Baskets cleared within 12 ticks (about 3 s) of each other increase the combo multiplier. |
| Win | All baskets cleared. |
| Lose | The belt stayed at capacity for one full rotation without any ball dropping. |

Level invariant: for every color, baskets = 3 x crates. Nine balls released against
three-hole baskets is what keeps the belt busy: the surplus has to circle until the next
basket of its color rises.

In code: with the funnel, the presentation's physics decides which waiting ball reaches
the neck first. A tap gives every ball its id up front (`GameSession.Waiting`); the game
sets `AutoSpawn = false` and calls `SpawnWaiting(catId, entrySlot)` when a ball reaches a
free slot under the neck, and Core checks the slot, the capacity and that the ball is
waiting. Headless play (tests, the difficulty bot) keeps `AutoSpawn`: oldest ball first.

## Art direction

Glossy 3D toy style, in the same family as current Voodoo puzzle games:
- Clearcoat spheres in five vivid, color-blind-safe gameplay colors (red, blue, green,
  yellow, purple; in code: `CoatColors` in `Core`) with two small ears in the shell color. The ball itself is the
  cat's head (`HeadArt` in `Core`): at least 65% of it stays in its color, and the breed shows in the eyes, the
  nose and a muzzle in its fur. The round fur sticker with a white rim (`FaceArt`) is for the menus.
- A thin dark outline around every ball keeps it readable on the belt and in baskets.
- Face art is icon-like (big eyes, few details) so it stays readable at phone size.
- Moods on the face texture: closed eyes when sleepy, half lids and frown when grumpy.
  Happy (closed smiling eyes, blush) in a basket and on a win; grumpy after a whole lap
  without a basket, and every cat on the belt when it is nearly full (2 free places or
  fewer) or the level is lost; sleepy after 6 s without a tap, a gentle hint to tap. In
  code: `Moods` (when) and `FaceArt` (how) in `Core`.
- Rounded glossy crates (3x3 pockets, tinted darker than their balls) and baskets tinted by color, dark machine frame and
  funnel, dark rubber belt with round pockets, blue-to-purple background gradient.
- UI: chunky glossy buttons (purple header, green boosters, yellow currency, pink capsules).
- Production: real-time 3D in Unity, one sphere mesh, materials swapped per breed and
  mood, fixed camera tilted about 72 degrees.

## Crate kinds

| Name | Rule | Introduced at level |
|---|---|---|
| Hidden crate | Color is revealed when the crate reaches the front. | 6 |
| Sleepy crate | Not tappable until an adjacent front crate is opened. | 12 |
| Padlocked crate | Shows its color, a padlock and a dot per crate still to open elsewhere; each crate opened anywhere takes a dot, and the last one drops the padlock. Never more dots than the other columns' crates, so it always opens. | 23 |
| Crate pile | A stack of plain lids in a column's back place, one layer per crate in it. Each crate opened in that column brings the next crate out of the pile, at the back of the column; the colors stay unseen until then. 1-3 crates a pile. | 27 |
| Tied crates | Two front crates in neighboring columns, tied with a rope. A tap on either opens both: 18 cats, so only with the funnel empty. | 34 |
| Covered basket | A basket waiting in its column under a plain lid with a "?": its color shows only when it becomes the active basket (or a shuffle brings it forward). | 41 |
| Double basket | A basket two rows long with six holes: it takes six cats of its color, the cats of two baskets, before it goes. Its column waits for that color longer. | 75 |
| Frozen crate | A block of ice over the pockets; the crate's color shows around it. The first tap at the front cracks the ice, the next opens the crate. Cracking needs no room in the funnel, so a player can crack it ahead while waiting. | 52 |
| Fuse crate | A front crate with a lit fuse down its right edge: a dot for each step left, a spark on the top one. Each crate opened elsewhere while it is at the front burns a step (a tied pair burns two); opening it puts the fuse out. When the last step burns the level is lost, and Continue lights the fuse again with 3 steps instead of adding belt slots. Starts at 5 steps. | 92 |
| Chameleon crate | A front crate with a white ring at its top right corner holding a bead of the color it takes next. Each crate opened anywhere passes the colors of the front chameleon crates one to the right: each takes the color of the next one to its left, the last the first's, so the colors only move around and every basket still fills. An opened chameleon gives its color of the moment; a chameleon left alone at the front keeps its color. Up to three on a level, all of different colors. | 112 |
| Chained basket | A basket with a grey chain across it and a gold padlock in the middle, a white dot on the padlock for each basket still to fill. Once it is the active basket it takes no cats; each basket cleared in another column takes a dot away, and with none left the chain comes off. If no active basket without a chain is left, every chain falls off at once, so a level never locks up. Shuffle never brings a chained basket forward. Starts at 3, on the second or third basket of two columns. | 132 |
| Moving basket | A basket with a white arrow at one end. Once it is the active basket, each basket cleared in another column moves it one column the arrow's way: it swaps places with the active basket there, and the cats already in it hop across with it. With no basket that way (an edge, or an emptied column) its arrow turns back; with none either way it stays. On the second or third basket of two columns, one on an edge column heading inwards. | 152 |
| Rainbow basket | A white basket as big as a double one, with a stripe of every color at each end. It takes a cat of any color, but only one that no active basket of its own color takes at that moment. The cats it takes leave the colored baskets short, so in a level with one, a basket whose color has no cat left anywhere (crates, funnel, belt) leaves as it is, and so does the rainbow basket once no cat is left at all. Second or third in one column. | 172 |
| Key crate | A crate with a gold key down its right edge, at the front or right behind it, and as many baskets with a gold padlock (second or third in their column, one a column). A padlocked basket takes no cat. Opening a key crate unlocks the padlocked basket nearest the front (the leftmost of those). If every active basket is padlocked or chained, the padlocks and chains all fall off. | 192 |
| Twin crates | Two crates in different columns with the same sign at their top right corner: a white diamond with one dot for the first pair, two for the second. Opening one at the front opens the other too, wherever it is: a twin behind its column's front crate is pulled out, and both crates' cats come into the funnel at once, so a tap needs room for 18. One of each pair is a front crate, the other where it can be behind. | 212 |
| Blinking basket | A basket with an eye, second or third in its column, open at the start. Each tap that opens a crate shuts every blinking basket that is open and opens every one that is shut; a shut one shows a closed eye under a grey shutter and takes no cat, so its color's cats go round the belt until it opens. With no crate left, or with every active basket stuck, the shut ones open for good. | 232 |
| Turning belt | Crates with a turn sign at their top right corner, a white ring of beads with a dark head, at the front or right behind it. Opening one turns the belt the other way round, its cats where they are, until the next turn crate turns it back, so the cats reach the baskets in the other order. | 252 |
| Color basket | A basket with a white swirl at each end, second or third in its column. While it is empty, each crate opened gives it the next color still in the level; its first cat fixes the color and the swirls go. It counts for no color, so, as with a rainbow basket, the basket of that color it takes from clears short once no cat of its color is left. | 272 |
| Glass crate | A crate under a pale glass frame, at the front of its column or right behind it, its cats showing through. A tap on it does nothing; a crate opened in a column next to it breaks the glass while it is at the front, and so does running out of crates next to it. Then one tap opens it. | 292 |
| Portal crate | A crate with a violet ring in a corner and white chevrons pointing to another column, one chevron a column away (up to three), at the front of its column or right behind it. Opening it at the front opens that column's front crate too, whatever holds it shut (sleep, a padlock, ice, glass, a fuse); both pour into the funnel at once, so it needs room for both. A tied crate, a twin or another portal at that front stays put. | 312 |
| Two-color crate | A crate whose last row of cats, the one nearest the funnel, is another color: six cats of its color and three of the second, both seen. They come in pairs, red with a row of green beside green with a row of red, so each color keeps its cats; opening one pours both colors, the second row first. | 332 |
| Two-layer crate | A crate with nine cats over nine more of another color, whose color shows under it and in a corner. The first tap pours the top layer and leaves the crate in place, the second pours the lower one; each needs room in the funnel and counts as a crate opened for padlocks. Two a level, each made of two of its crates, so the board has two crates fewer. | 432 |
| Puppy on the belt | A puppy sits in one pocket of the belt from the start and rides along, so there is room for one cat fewer. An arc of six dots over its head loses one with each basket cleared; with none left it gets off and the pocket is free. Nothing else touches it: no basket, magnet or shuffle. | 452 |
| Masked cats | A gray crate with a mask across nine gray cats, at the front or right behind it. They stay gray in the funnel too, with no color-blind symbol, and show their color only on the belt. Two a level. | 472 |
| Clock crate | A crate with a white dial in a corner, one dark tick for each crate still to open (3 to 5). Each crate opened elsewhere while it is at the front takes a tick; at zero it opens itself in the same tap if the funnel has room for its cats, else the dial turns orange and it opens on a later tap that opens crates. A tap opens it at any time. | 352 |
| Impatient basket | A basket with three orange beads along its near edge, second or third in its column. While it is the active one and empty, each tap that opens crates takes a bead; with the last one it goes to the back of its column, its three beads back, and the next basket comes up. Its first cat makes it stay; the last basket of a column has nowhere to go and waits. | 372 |
| Mixed basket | A wicker basket whose three holes each have a color and take only a cat of it, second or third in its column. They come in pairs, one red, green, red and one green, red, green, so each color keeps its holes. The magnet fills only the holes that match; a cleared one counts for no color in the missions. | 392 |
| Linked baskets | Two baskets side by side in neighboring columns, second or third in both, tied with a pink bow. A full one takes no more cats and stays, holding up its column, until the other is full too; then both leave at once, each paying and counting as usual. A shuffle may bring one forward; the pair stays tied. | 412 |

Every ball follows the same rules: there are no special ball shapes. Difficulty and variety
come from how the generator builds levels (see Level design).

Each crate kind gets a 1-level tutorial and a showcase level. Tutorials show once: an arrow
on the first crate to tap on level 1, then a short panel with an arrow the first time a level
has a crate kind (hidden at level 8, sleepy at 13, padlocked at 23, a pile at 27, tied crates at 34, a covered basket at 41, a frozen crate at 52, a double basket at 75, a fuse crate at 92, a chameleon crate at 112, a chained basket at 132, a moving basket at 152, a rainbow basket at 172, a key crate at 192, twin crates at 212, a blinking basket at 232, a turn crate at 252, a color basket at 272, a glass crate at 292, a portal crate at 312, a two-color crate at 332, a clock crate at 352, an impatient basket at 372, a mixed basket at 392, linked baskets at 412, a two-layer crate at 432, the puppy at 452, masked cats at 472), whatever the level number. The loss rule
gets a card the first time a full belt starts its last lap. Each booster gets an arrow the first
time it would help, and that first use is free. The collection, capsules, missions and store
get an arrow on their button when they first matter. Each lesson learned is logged once as
`tutorial_done` (`tutorial:<name>` in GameAnalytics), so the dashboard shows where new players
stop. In code: `Tutorials`, `MetaTips` and `LessonSet` in `Core`; `TutorialFlow`,
`TutorialView` and `HudTips` in `Game`.

## Meta

- **Coins:** earned per basket (more with the combo) and per won level, all paid only when
  the level is won: a loss keeps them for a Continue, a retry drops them. Spent on boosters,
  Continue, accessories and cats picked by name. A basket pays 3, plus 1 per combo step up to 6, and a double one twice that (combos chain long, 7-9 on
  average, so an uncapped multiplier would pay thousands per level). A win pays 100, x2 on
  hard and x3 on super hard. A normal level pays about 250-300. Prices: +4 slots
  150, Magnet 200, Shuffle 100, Continue 250 then 500 and 1,000 in the same level; a new player
  starts with 300. In code: `Economy`,
  `LevelPurse` and `Wallet` in `Core`.
- **Collection:** 24 breeds (17 in the first plan, 7 added: Silver Tabby, Cream, Maine Coon, Sphynx,
  Tortoiseshell, Turkish Van, Rainbow Cat). A new player owns the first five commons; the later
  ones come from capsules or for coins, like the rest. The player equips one breed per gameplay color, and
  any breed can go on any color, even on several at once. Cosmetic only; it never changes
  difficulty. In code: `Breeds`, `Collection` and `Capsule` in `Core`; until the real art
  exists, `FaceArt` draws a placeholder face per breed from code (fur, markings, eyes).

  | Rarity | Breeds |
  |---|---|
  | Common | Ginger, British, Black, Snow, Chocolate, Silver Tabby, Cream |
  | Rare | Red Persian, Russian Blue, Tuxedo, Siamese, Bengal, Maine Coon, Sphynx |
  | Epic | Calico, Scottish Fold, Bombay, Ragdoll, Abyssinian, Tortoiseshell, Turkish Van (odd eyes) |
  | Legendary | Golden Maneki, Cosmic cat, Rainbow Cat |

  The odds are per rarity, so a breed is rarer when its rarity has more of them. A full collection takes
  about 307 capsules on average (it took 180 with 17 breeds).

- **Yarn:** the balls of yarn that open capsules. Only won levels give them: 1, 2 on a hard level, 3 on
  a super hard one, about 13 in ten levels, shown on the won card. A new player starts with 1, so the
  first win completes the first capsule. Yarn is never sold, for money or for coins. In code:
  `Wallet.Yarn` and `Capsule.YarnFor` in `Core`; `yarn` in the save.
- **Capsules:** 2 balls of yarn, or one free per day with a rewarded ad. Odds: common 60%,
  rare 28%, epic 10%, legendary 2%, shown in the capsule screen. A duplicate converts to coins
  (25 / 60 / 150 / 500). No random item can be bought: coins open no capsule, and the starter pack
  names its cat. Decided on 2026-12-23, since PEGI rates paid random items 16
  ([AGE_RATING.md](AGE_RATING.md)).
- **Cats for coins:** in the collection, a cat not owned yet shows its price instead of its name. A tap shows its
  face, name and rarity with a button to buy it: common 600, rare 1,500, epic 4,000, legendary 10,000. The 19 cats a
  new player lacks cost 69,700 coins in all, about 250 levels' worth, so capsules stay the main way. It is not a random
  item: the player sees the cat before paying ([AGE_RATING.md](AGE_RATING.md)). In code: `Breeds.Price` and
  `Collection.Buy` in `Core`, `CollectionOffer` in `Game`; `breed_bought` in analytics.
- **Level of the day:** from level 25, a gold row in the Missions screen starts one extra level a day. It is built like
  a level the player already won that had a special crate or basket, picked by the date, so it never shows anything not
  met yet; it stays the same all day. Its win pays the level's own coins and yarn plus 150 coins, once a day, and counts
  for missions, paws and festivals. It changes neither the player's level nor the win streak, and has no interstitial.
  The player's own level starts over after it. Losing it can be retried without limit. In code: `DailyLevel`,
  `DailyLevelLog` in `Core`, `GameRunner.DailyLevel`, `MissionsScreen.DailyLevel` in `Game`; `daily_level` in analytics
  and in the save. The level audit does not cover these levels: the generator measures each one on the phone as usual.
- **Collection prizes:** owning every cat of a rarity pays once: common 300 coins and a bell, rare 1,000 and
  headphones, epic 2,500 and a halo, legendary 5,000 and a laurel wreath. The accessories are never for sale and go on
  every cat at once. A red dot on the Collection button says a prize waits. A prize counts as taken when its accessory is
  owned, so the save has no new key. In code: `CollectionSets` in `Core`, `CollectionSetRow` in `Game`; `set_prize` in
  analytics.
- **Win streak:** every third level won in a row puts a booster, at random, in the inventory;
  the won card says which. Retrying a level ends the streak; a Continue that wins keeps it.
- **Daily gift:** from level 3, the first start of each calendar day (or coming back to the
  game on a new day) opens a card with the week's gifts: 50, 75, 100, 125, 150, 200 and 300
  coins, the seventh day with a Magnet too. Each gift moves to
  the next day of the week, also after days away: a missed day loses nothing, and only a finished week starts
  again at day 1. Back takes
  the gift too. In code: `DailyReward` in `Core`, `DailyCard` in `Game`.
- **Daily missions:** from level 5, three a day of different kinds, picked from the date (the
  same all day, new at midnight; turning the clock back brings none): win 2-4 levels (75 coins),
  fill 20-40 baskets (50), make a x8-x12 combo (75), use 1-2 boosters (50), open a capsule (50),
  win a hard level (100), fill 6-12 baskets of the day's color (75; the row shows that color's cat in
  its accessory), win 1-2 levels without boosters or Continue (100). Two come up only for a player who can
  do them, judged when the day's missions are picked and kept with them: drop 15-30 cats wearing an
  accessory into baskets (75), once an accessory is worn on some color, and open 3-6 special crates (75:
  sleepy, padlocked, frozen, tied, chameleon or with a fuse), from level 23. A finished mission is claimed with a tap in the Missions screen (the
  button under Settings, from level 5, with a red dot while a reward waits); all three claimed
  open the day's chest: 100 coins and a booster. Small next to a level's 250-300 coins, so they
  guide play more than they pay. In code: `Missions` and `MissionLog` in `Core`, `MissionsScreen`
  in `Game`.
- **Paw week:** the weekly event, under the missions in the same screen, from Monday to Sunday.
  Each won level gives paws: 1, 2 for a hard one, 3 for a super hard one. Five prizes in turn at
  5, 12, 20, 30 and 40 paws: 100, 150 + a booster, 200, 250 + a booster, 400 + a booster (the
  boosters picked from the week, the same on every phone). 1,100 coins in all, about four levels'
  worth, for 4-6 levels a day. A prize ready shows a toast and the Missions dot; one not taken by
  Sunday is lost, and turning the clock back brings no new week. In code: `PawWeek` and `PawLog`
  in `Core`, `MissionsScreen.Paws.cs` in `Game`; `paw_prize` in analytics.
- **Season festivals:** four a year, each from the 1st of its month to the 10th of the next (the
  phone's date), under the paw week while it runs: spring in April (flowers; a flower crown and a
  butterfly), summer in July (seashells; sunglasses and a straw hat), autumn in October (leaves; a
  maple leaf and a witch hat), winter in December (snowflakes; a scarf and a woolly hat). Won
  levels give points, as many as paws. Four prizes in turn at 8, 20, 35 and 50 points: 250 coins,
  the first accessory, 500 coins, the second. The eight accessories are never for sale: won, they are kept for good and put on at once; in the wardrobe
  a festival's two show as its prize ("Summer prize") while it runs, and only once won after it.
  About 35 levels over the six weeks reach the end. A prize ready shows a toast and the Missions
  dot; prizes not taken by the 10th are lost; each festival starts from nothing, and turning the
  clock back to an older one keeps it shut. In code: `Festivals` and `FestLog` in `Core`,
  `MissionsScreen.Festival.cs` in `Game`; `festival_prize` in analytics; `festival` in the save.
- **Cat road:** the levels in chapters, each a place the cats pass through: Kitchen, Garden, Attic,
  Market, Library, Harbor, Station, Beach, Forest, Mountain, City, Moon, then again with a round
  number ("Garden 2"). Chapters grow from 10 levels to 15, 20, then 25, so the first prize comes on
  level 10 and later ones every day or two. A chapter's prize is 150 coins, 50 more each chapter up
  to 500, and a booster in turn. The road opens from the level pill: the chapter's card, its levels
  as a winding road of dots (won ones with a paw, the next one gold, the prize at the end), its
  prize with a bar of the levels won, and the place that comes next. Winning a chapter's last level
  shows a toast and a red dot on the level pill; the first time, an arrow points at it. Prizes
  are taken in order and kept in the save (`chapter_prizes`). In code: `Chapters` in `Core`,
  `RoadScreen` in `Game`; `chapter_prize` in analytics.
  Every fourth chapter's prize (chapters 4, 8, 12…, the first at level 70) brings a capsule too:
  taking it closes the road and opens the capsule machine, whose free button opens the capsules
  won ("road gift · 1") without an ad, before the daily one. Kept in the save until opened
  (`gift_capsules`); `chapter_prize` says whether a capsule came (`capsule`).
- **Wardrobe:** accessories bought once with coins, one worn (or none) by the cats of each ball
  color, the same on all or a different one on each:
  a bow (600), a flower (900), glasses (1,200), a bow tie (1,500), a party hat (2,000) and a crown
  (5,000), 11,200 coins in all, about 40 levels' worth. A sink for coins once the collection is
  full. Drawn over the faces in the same flat style with a dark outline, so they show on the
  balls, the baskets and sleeping crates (not on the collection's portraits, which show the
  breeds). The "Accessories" button at the top of the collection opens the wardrobe: a row to
  pick the balls ("All", or one of the five colors), then a card for each accessory, with that
  color's cat wearing it and its price, Wear or Worn; buying puts it on those balls' cats, and
  a festival prize goes on every cat. In code: `Wardrobe` and `AccessoryArt` in `Core`,
  `WardrobeScreen` in `Game`; `accessory_bought` in analytics; `accessories` and `accessory_on`
  (by color) in the save.
- **Reminders:** local phone notifications, left on the phone when the player puts the game
  away and taken off when they come back, all at 18:00 local time: the daily gift (from level 3:
  today if it still waits and 18:00 has not come, else tomorrow, with that day's coins) and a
  nudge after 3 days away ("Level N is ready to play"). From level 5, missions not done today
  get that evening ("2 missions left, then the chest is yours"), unless the gift has it: one
  note at a time. Android shows a white cat head as the small icon. The game asks the phone to allow them
  after the first daily gift, or when the player switches them on in Settings; never at first
  launch. In code: `Reminders` in `Core`, `MobileReminders` (Unity Mobile Notifications).
- No lives system in v0.1, to keep sessions long while retention is measured.

## Boosters

| Booster | Effect | Obtained by |
|---|---|---|
| +4 slots | Unlocks 4 more pockets, up to all 26 | Coins or rewarded ad |
| Magnet | Pulls matching balls from the belt into the active baskets, moving on to the next basket as each fills | Coins or rewarded ad |
| Shuffle | Brings forward, in each empty-active column, the basket whose color is most common on the belt | Coins or rewarded ad |
| Continue | After a loss: unlocks 4 pockets and resumes | 250 coins, doubling with each Continue in the level up to 1,000, or a rewarded ad |

Boosters can also be held: the inventory (saved with the profile) is filled by the starter pack
and win streaks. A held booster is used first, then coins, then a rewarded ad, and it is taken
only if it acted; the button's corner shows how many are held. In code: `BoosterInventory` and
`WinStreak` in `Core`.

## Monetization

Reference: in Marble Sort! (Voodoo), about 85% of in-app revenue comes from a single
pack (AppMagic estimates, 2026). Plan revenue around IAP first, ads second.

- IAP: a cheap starter pack (coins, one rare breed and 2 of each booster) shown after level 5;
  coin packs for boosters, Continue, accessories and named cats; No Ads at $4.99 (removes interstitials and the banner; rewarded stays).
- Store (the coins "+"): coin packs of 1,000 / 3,000 / 8,000; No Ads; a one-time starter pack
  from level 6 (1,500 coins, 2 of each booster and the first rare breed the player lacks, named in the
  store; its duplicate coins if they own every rare one); 100 free coins for a rewarded ad, 3 times a day. Purchases
  go through Unity IAP (Google Play Billing, StoreKit), with prices from the store in the
  player's currency; a purchase is given and saved before the store is told it was delivered,
  and one-time products the store says are owned come back on a new install. Test builds fall
  back to a simulated store sheet (prices in lei) while the real store is not ready; a release
  build shows the prices as unavailable instead. iOS has a "Restaurează cumpărăturile" link.
  In code: `Store`, `IPurchaseService`, `PurchaseSwitch`, `Purchases` (what a paid product gives)
  and `BillingFlow` (the real store's logic, tested without the SDK) in `Core`; `StoreScreen`,
  `Billing` and `FakePurchaseService` in `Game`; `UnityPurchaseService`, which joins `BillingFlow`
  to Unity IAP, in `Billing`, compiled only with the package. Setup: [BILLING.md](BILLING.md).
- Rewarded: boosters, Continue, the daily free capsule and the store's free coins.
- Interstitial: after every 3rd won level, never during the first 5 levels (counted by
  level number: after levels 6, 9, 12 and so on, so a retried level never adds one).
- Banner: an adaptive banner at the bottom from level 10, while playing (not over the store,
  collection or other screens); the machine is drawn above it. No Ads removes it.

## Level design

- Levels 1–20 are handcrafted and frozen (`HandcraftedLevels`): 1–3 two colors, 4 three
  colors, 8 hidden crates, 10 a first taste of four colors, 13 sleepy crates, 14 four
  colors for good; the board fills from 4 crates to 12, and 20 is a full 15. Their spikes
  are deliberately softer than the bands below (about 60% and 50%) while players learn.
  From level 21 levels are generated without end (`LevelCatalog`), the same level for
  every player.
- Sawtooth difficulty (`DifficultyCurve`), repeating every ten levels:

  | Level in block | Tier | Badge | Coins | Casual-bot win rate |
  |---|---|---|---|---|
  | x1–x4, x7–x9 | Normal | none | 100 | 80–100% |
  | x5 | Hard | red "Greu" | x2 | 40–60% |
  | x6 | Relief | none | 100 | 90–100% |
  | x0 | Super hard | purple "Super greu" | x3 | 15–30% |

- Full boards early. The base ramps once per block of ten over the first 100 levels, then
  stays flat (variety comes from seeds): normal levels use four colors, 12 to 13 of the 15
  crate places and capacity 20, with hidden crates from 15% to 35% and sleepy ones from 5%
  to 15%. Hard fills the board (15 crates) on capacity 16 with a more shuffled basket
  order; super hard does the same with the fifth color; relief is three colors, 10 crates
  and capacity 21. The bot's win rate moves in steps of capacity (16 and 19 are the edges),
  so the belt size sets the tier and the rest sets the texture.
- Generator (`LevelGenerator`): balanced colors, crates spread evenly over 5 columns
  (depth up to 3), hidden crates only behind the front one, sleepy crates only in front
  and never on two neighbors. Padlocks (2-4 crates) only on front crates away from sleepy
  ones, and never more than the crates of the columns without a padlock. Baskets follow the order crates are met, displaced by a
  "spread" knob, and are dealt round-robin, so one crate's three baskets sit side by side.
- Patterns (`LevelPatterns`): from level 21, the normal levels at x2, x3, x8 and x9 of each
  block take a pattern, in an order that rotates every block; the others stay plain. Fog:
  every crate behind the front is hidden. Sleepers: as many sleepy front crates as the rules
  allow. Tight belt: one belt place less, but nothing hidden or sleepy and the baskets in the
  order crates are met. Locks: two padlocked front crates, half the hidden ones and no sleepy
  ones (first on level 23). With four patterns, each block of ten shows each once. Piles, outside
  the rotation: every x7 level from 27 has two piles of 1-3 crates (2 crates more than a plain level,
  half the hidden ones, no sleepy ones); a pile column shows two crates in front of its pile, and
  piles shrink so the other columns show two too. With 4 crates more, 3 of 18 such levels in 21-200
  fell below the normal band. Ties, also outside the rotation: every x4 level from 34 ties two pairs of
  neighboring front crates (half the hidden ones, no sleepy ones or padlocks); the audit stayed as it was. Covered baskets,
  outside the rotation too: every x1 level from 41 puts a lid on 40% of the baskets behind the active
  ones and is otherwise a plain level. The bot sees only the active baskets, so it plays these levels
  exactly as before and the audit did not move; for a player who looks ahead they are a little harder. Frozen
  crates join the rotation as a fifth pattern from level 52 (the levels before keep theirs): ice on 35% of the
  plain, visible crates (at least one), half the hidden ones and no sleepy ones. With five patterns on four
  slots, each block shows four of them and two blocks in a row show all five. The bot cracks the ice
  with one tap more, so these levels play almost as plain ones: every level still lands in its band. Fuse
  crates join as a sixth pattern from level 92 (the levels before keep theirs): two plain front crates get a
  fuse of 5 steps, with half the hidden crates and no sleepy ones. A block shows four of the six patterns and three
  blocks in a row show all six. The bot opens a crate whose fuse is down to 2 steps first, as a player watching it
  would, so every level still lands in its band. A level lost to a fuse logs `level_lose` with `reason=fuse`. Chameleon
  crates join as a seventh pattern from level 112: up to three plain front crates of different colors become
  chameleons, with half the hidden crates and no sleepy ones. A block shows four of the seven patterns and four
  blocks in a row show all seven; the two fuse blocks before it show five of the six. The bot plays them as it finds
  them, by the colors of the moment, and every level still lands in its band. Chained baskets join as an eighth
  pattern from level 132: the second or third basket of two columns gets a chain of 3, with half the hidden crates and
  no sleepy ones; the two chameleon blocks before it show six of the seven, and from then on five blocks in a row show
  all eight. The bot does not count a chained basket as wanted, and every level still lands in its band. Moving
  baskets join as a ninth pattern from level 152: the second or third basket of two columns moves, with half the
  hidden crates and no sleepy ones; the two chain blocks before it show six of the eight, and from then on six blocks
  in a row show all nine. Every level still lands in its band. A rainbow basket joins as a tenth pattern from level 172,
  without easing anything else. Key crates join as an eleventh from level 192, with half the hidden crates and no
  sleepy ones. Twin crates join as a twelfth from level 212, two pairs a level, with half the hidden crates and no sleepy
  ones. Blinking baskets join as a thirteenth from level 232, two a level, with half the hidden crates and no sleepy
  ones. Turn crates join as a fourteenth from level 252, two a level, with half the hidden crates and no sleepy ones.
  Color baskets join as a fifteenth from level 272, one a level. Glass crates join as a sixteenth from level 292, two a
  level, with half the hidden crates and no sleepy ones. Portal crates join as a seventeenth from level 312, two a level,
  with half the hidden crates and no sleepy ones. Two-color crates join as an eighteenth from level 332, one pair a
  level, with half the hidden crates and no sleepy ones. Clock crates join as a nineteenth from level 352, two a level,
  with half the hidden crates and no sleepy ones. Impatient baskets join as a twentieth from level 372, two a level,
  with half the hidden crates and no sleepy ones. Mixed baskets join as a twenty-first from level 392, one pair a level,
  with half the hidden crates and no sleepy ones. Linked baskets join as a
  twenty-second from level 412, one pair a level, with half the hidden crates and no sleepy ones. Two-layer crates
  join as a twenty-third from level 432, two a level, with half the hidden crates and no sleepy ones. The puppy joins as a
  twenty-fourth from level 452, with half the hidden crates and no sleepy ones. Masked cats join as a
  twenty-fifth from level 472, two crates a level, with half the hidden crates and no sleepy ones; from then on twenty-two blocks
  in a row show all twenty-five. Double
  baskets, on the hard x5 levels from 75 (a level that falls back to another tier is plain): up to three
  baskets each take over a basket of their color from another column, met at about the same time, and hold
  both baskets' cats; that column gets one basket shorter. The hard band picks the seed as before. Spikes and relief stay plain, so their calibration holds, and a
  patterned level is picked into its tier's band like any other. A buried color (one crate
  at the back of a column, its baskets early) was tried and dropped: the casual bot does not
  dig for it, so its win rate stayed at 0.4–0.75 even with a bigger belt.
- Bot (`LevelBot`): plays like a casual player (sees front crates and active baskets,
  35% random taps, no boosters). For each generated level the catalog tries up to 24
  seeds and keeps the first whose win rate over 50 games lands in the middle half of the
  tier's band, confirmed by the average with 50 more games (else the closest): 50 games
  are noisy, so aiming at the middle and confirming it keeps the level in band when it is
  measured again (level 215 had been kept on a lucky 50 and re-measured at 0.24). A kept level always has a nonzero win rate, so
  a bot game proved it solvable. It must also be won at least once by the bot with no
  random taps, so careful play can beat it, not only luck. If no seed passes, the level
  steps down one tier at a time with fresh seeds (super hard, hard, normal, relief), then
  takes a handcrafted level, so generation never fails and a spike stays as hard as it can.
- Audit on levels 1–1000, re-measured with 200 fresh games each: average win rate is
  0.86 for normal, 0.49 for hard, 0.96 for relief and 0.24 for super hard (levels
  201–1000; 0.87 / 0.51 / 0.96 / 0.25 on the ramp). Every level was won by the
  noise-free bot and no two levels are the same. Super hard < hard < normal holds in
  every block of ten but one: level 530 found no super hard seed both bots win and is a
  hard level instead (win rate about 0.5, badge "Greu"). Generation takes about 25 ms on average and up to about 130 ms on a
  desktop, so the game builds the next level in the background. In code:
  `tools/LevelAudit` (`quick` for levels 1–200, `full` for 1–1000) re-runs this audit
  and exits with 1 when a hard check fails; drift from the bands is only reported.
- Tuning comes from real players: the band per tier is the knob to move once closed-test
  win rates per level are known (in a game update: bands are not remote, so every player on a
  version gets the same levels). Coin rewards, prices, ad cadence and the starter pack can change
  without an update, through GameAnalytics Remote Configs (`Tuning`, docs/ANALYTICS.md).
- A new mechanic every ~10 levels keeps the content fresh (the reference game added a
  rocket booster, ordered boxes and an elevator after launch).

```json
{
  "id": 12,
  "capacity": 18,
  "crates": [["B", "P", "R"], ["R?", "Y?", "B"], ["Y", "G", "P*"], ["P", "R?", "Y"], ["G", "B", "G"]],
  "baskets": [["R", "R", "R", "P", "P", "P", "B", "B", "B", "G", "G", "G"], ["B", "B", "B", "Y", "Y", "Y", "R", "R", "R", "P", "P", "P"], ["Y", "Y", "Y", "G", "G", "G", "R", "R", "R", "B", "B", "B"], ["G", "G", "G", "P", "P", "P", "Y", "Y", "Y"]]
}
```
Color codes: R red, B blue, G green, Y yellow, P purple. `?` = hidden crate,
`*` = sleepy crate, a digit = padlocked for that many crates (`R3`), `+` = in the column's pile (these come first, the next one out last), `~` = a front crate tied to the next column's front crate. Each crate column is listed back to front; each basket column is
listed top (active) first, one token per basket, `?` after a basket's color = covered (`B?`, never the active one).

## Video moments (marketing)

Designed on purpose, each must work as a 10-second clip:
1. Cascading combo across all 4 baskets.
2. Belt one slot from full, saved at the last moment.
3. Grumpy faces on a jammed belt.
4. A legendary capsule pull.
5. Several crates poured into the funnel at once.

## Tech

- Unity 6 LTS, C#, 3D (URP), portrait 1080x1920 reference.
- `Core` assembly: pure C# game state, rules, collection and capsule odds, generator,
  solver. No `UnityEngine` dependency. Covered by EditMode tests.
- `Machine` assembly: machine geometry, funnel physics and `MachineDriver`, which runs the
  rules and the funnel on one clock. Engine-free and tested; Core's belt layout is checked
  against this geometry.
- `Game` assembly: presentation, input, animation, audio. Reads `Core` and `Machine` state.
  A prototype built from code is described in [PROTOTYPE.md](PROTOTYPE.md).
- Ads: AppLovin MAX (only AppLovin's own network for now; others are adapters added later),
  behind an `IAdService` interface. MAX's consent flow asks for consent before the first ad:
  Google's certified form in the EU and App Tracking Transparency on iOS; Settings has a link
  to change the choice. Test builds fall back to simulated ads (`FakeAdService`, a countdown
  that can be watched to the end or closed early, and a grey banner strip) while MAX has none
  loaded; a release build without ads greys out the offers that pay with one. In code:
  `IAdService`, `AdSwitch`, `AdRules` (when interstitials, the banner and the free capsule
  are allowed) and `AdFlow` (the ad SDK's logic, tested without it) in `Core`; `AdNetwork` and
  `FakeAdService` in `Game`; `MaxAdService`, which joins `AdFlow` to MAX, in `Scripts/AdsMax`,
  compiled only with the MAX package. Setup: [ADS.md](ADS.md).
- Analytics: level start, win, lose, booster used, ad shown, ad revenue, capsule opened,
  purchase, sale (real money, with price and currency), mission done, missions chest and tutorial done, behind
  `IAnalytics`. `LocalAnalytics` always writes them to `analytics.jsonl` (rotated past 512 KB)
  and, in test builds, to the console;
  GameAnalytics gets them only with the player's consent (asked once on first launch,
  changed in Settings). Level events become progression events (`level_0012`, for level
  funnels and D1/D7 retention); the others become design events (`booster:magnet`,
  `ad:continue`, `capsule:rare`, `tutorial:first_tap`); a sale becomes a business event. In code: `GaMapping` and `ConsentGate` in `Core`,
  `AnalyticsConsent` in `Game`, and `GameAnalyticsService` in `Integrations`, compiled only
  when the SDK is installed.
- Save: local JSON (level, coins, owned and equipped breeds, settings, tutorials shown). In code:
  `SaveData` and `SaveJson` (a small JSON reader and writer, no dependency) in `Core`, and
  `SaveStore` in `Game`, which writes `save.json` through a temporary file.
- Sound and haptics: `FeedbackRules` in `Core` maps game events to sounds (crate open, ball
  click on the belt, drop, basket lid, a combo note climbing a pentatonic scale from combo 2,
  win, loss) and vibrations (crate open, basket, win, loss; none on the frequent landings and
  drops). Recorded clips in `Resources/Audio` are played when the build has them, else
  `SoundSynth` makes the sound from code; a looped background tune has its own Music setting
  (docs/AUDIO.md).
  In `Game`, `HapticPlayer` plays Android waveforms (Android 8+, Unity's default buzz before)
  and, on iOS, the system's light, medium and heavy taps and its success feedback through a
  small native plugin (`Assets/Plugins/iOS/CatHaptics.mm`); both follow the Sound and
  Vibrations settings.
- Reduce motion ("Mai puține animații" in Settings): no crate wobble, no bounce or squash
  when a cat lands, no capsule shake, and floating texts fade where they are. Moves that show
  where a cat goes stay. On by default when Android's "Remove animations" is on; the player's
  own choice is saved. In code: `Motion.Calm`, `SystemMotion`.
- Larger text ("Text mai mare" in Settings): body text (descriptions, tips, cards, toasts, links,
  from 12 units up) is drawn at least a fifth larger, and at once on every screen shown. Until the
  player touches the switch it follows the phone's font size (Android's font size, iOS's Dynamic
  Type), up to 1.3 times. Titles, numbers and buttons in the display font, and the labels in fixed
  boxes over the board (the belt pill, the pending coins) and in the daily gift's tiles, keep their
  size. In code: `TextSize`, `BodyLabel`, `SystemText`.
- Screen readers (TalkBack, VoiceOver): every screen, card and HUD button is read, in drawing
  order, with its words; buttons that show only an icon (settings, missions, the store's "+",
  close, boosters with their count, the coat swatches) have names, and the Settings rows read as
  switches, on or off. A double tap presses; a card or screen over the rest hides what is under
  it; toasts are said aloud. The board's crates are sprites and are not read. In code:
  `ScreenReader` (Unity 6's `AccessibilityHierarchy`, mirrored from UI Toolkit while a reader is
  on), `Speech` (names and switches), `Spoken`.

## v0.1 scope (vertical slice)

- Core rules, hidden and sleepy crates.
- 40 levels, generated and verified by the solver.
- 3 boosters (coins only, ads stubbed), Continue.
- Collection with 17 breeds, equip per color, capsules (yarn and stubbed rewarded ad).
- Sound and haptics: ball click, drop into basket, basket lid, combo, loss.
- Analytics events logged locally.

Out of scope for v0.1: real ads, cloud save, events, lives. IAP is in code; selling for real
needs the store setup in [BILLING.md](BILLING.md).

## Success metrics (closed test, then soft launch)

| Metric | Target |
|---|---|
| D1 retention | >= 40% |
| D7 retention | >= 15% |
| Avg. session | >= 8 min |
| Level 10 funnel | >= 60% of installs |

## Quality checks (before each external test)

| Check | How | Pass |
|---|---|---|
| Readability | Screenshot at real phone size, viewed at 40 cm | Every color recognized within 1 s |
| Color blindness | Deuteranopia and protanopia simulation; automated in `ColorBlindnessTests` (Machado 2009 simulation, CIEDE2000) | No pair of colors confused: every pair at least 20 apart. On top of that, "Color symbols" in Settings (off by default) puts a shape on every ball and in every empty basket hole: red triangle, blue square, green dot, yellow plus, purple diamond (`CoatMarks`) |
| 3-second test | Someone new looks at the screen | Knows what to tap |
| Performance | Low-end Android, 3 GB RAM | Stable 60 fps |
| First minute | 5 people play, nobody helps | Nobody asks what to do |

## Open questions

1. Trademark and store check of the names Purrloop and Ghem Games, before the first upload fixes the bundle id (`com.ghemgames.purrloop`).
2. Which ad networks to add behind MAX (AdMob, Unity Ads, Meta…), once the first numbers are in.
