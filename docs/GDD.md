# Cat Conveyor — Game Design Document (v0.1)

Working title. Android first (Google Play), portrait, offline.

## Pitch

A conveyor marble-sorting puzzle where every marble is a glossy ball with a cat face.
Open crates, balls ride a looping belt and drop into the basket of their color.
Three balls fill a basket. Between levels, players collect cat breeds from capsules;
the equipped breed of each color appears on every ball of that color.

Differentiation vs. existing marble sorters:
- Cat faces with moods (happy, sleepy, grumpy): short-video friendly.
- Collection of breeds with rarities as the long-term goal and main IAP sink.
- Special balls instead of generic obstacles.
- Cascading combos when a new basket rises.

Why balls: a sphere with a painted face looks polished without character modeling,
and the gameplay stays identical to a proven mechanic. Name, art and levels are our own;
only the mechanic is shared.

Playable mockup: https://claude.ai/artifact/JJsmTRdzbeWR2E2b46ycUX

## Screen layout

Top to bottom, as in the mockup:
1. **HUD:** settings, level, coins; boosters row with Collection (left) and Capsules (right).
2. **Machine:** a framed grid of crates (5 columns x 3 rows) on tiles.
3. **Funnel:** the machine narrows into a neck wide enough for three balls side by side.
   Opened crates pour their balls into the funnel from above; balls bounce, collide,
   roll down and settle in the neck (light physics, no fixed queue order).
4. **Belt:** a stadium-shaped loop with one round pocket per slot. The neck ends on three
   entry slots; a ball at the bottom of the neck drops into the free pocket below it.
5. **Baskets:** four columns stacked directly under the belt. A matching ball drops from
   the belt into the active basket of the column below it.

## Core rules

| Element | Rule |
|---|---|
| Board | Grid of crates, columns of stacked crates. Only the front crate of each column is tappable. When it is opened, the crate behind slides forward. |
| Crate | Holds 3 balls of one color. One crate fills exactly one basket. In code and level data a ball is a `Cat` and its color a `Coat`. |
| Belt | Closed loop with a fixed number of slots (20). Moves one slot per tick. A level sets the usable capacity (default 12). |
| Entry | Balls enter from the bottom of the funnel neck into any free entry slot (3 slots under the neck), only while capacity is not reached. |
| Baskets | 4 columns, each a queue. Only the top basket is active. It accepts 3 balls of its color. |
| Drop | Each column has a fixed drop slot on the belt, above it. A ball on that slot drops if its color matches the active basket and the basket is not full. |
| Clear | A full basket leaves and the next one in the column becomes active. |
| Combo | Baskets cleared less than 1.5 s apart increase the combo multiplier. |
| Win | All baskets cleared. |
| Lose | The belt is at capacity and no ball dropped during one full rotation. |

Level invariant: for every color, the number of crates equals the number of baskets.

Code follow-up: `GameSession` still has a single entry slot and a first-in, first-out
pending queue. With the funnel, the presentation's physics decides which waiting ball
reaches the neck first, so `Core` needs three entry slots and a call that spawns a
specific waiting ball.

## Art direction

Glossy 3D toy style, in the same family as current Voodoo puzzle games:
- Clearcoat spheres with a painted cat face texture and two small ears; one texture per
  breed and mood. Five gameplay colors: orange, grey, black, white, brown.
- Moods on the face texture: closed eyes when sleepy, half lids and frown when grumpy.
- Rounded glossy crates (3 pockets) and baskets tinted by color, dark machine frame and
  funnel, dark rubber belt with round pockets, blue-to-purple background gradient.
- UI: chunky glossy buttons (purple header, green boosters, yellow currency, pink capsules).
- Production: real-time 3D in Unity, one sphere mesh, materials swapped per breed and
  mood, fixed camera tilted about 72 degrees.

## Special balls and obstacles

| Name | Rule | Introduced at level |
|---|---|---|
| Hidden crate | Color is revealed when the crate reaches the front. | 6 |
| Sleepy crate | Not tappable until an adjacent front crate is opened. | 12 |
| Big ball | Occupies 2 belt slots. | 25 |
| Kitten ball | Drops only after its mother (same color, marked) is in a basket. | 40 |
| Rainbow ball | Matches any basket. Reward, not an obstacle. | 50 |
| Locked crate + key | A key ball must be dropped to unlock the crate. | 70 |

Each new element gets a 1-level tutorial and a showcase level.

## Meta

- **Coins:** earned per basket (x combo) and per won level. Spent on capsules and boosters.
- **Collection:** 17 breeds at launch, 3–4 per gameplay color. The player equips one breed
  per color; it is cosmetic only and never changes difficulty.

  | Color | Common | Rare | Epic | Legendary |
  |---|---|---|---|---|
  | Orange | Ginger | Red Persian | Calico | Golden Maneki |
  | Grey | British | Russian Blue | Scottish Fold | |
  | Black | Black | Tuxedo | Bombay | Cosmic cat |
  | White | Snow | Siamese | Ragdoll | |
  | Brown | Chocolate | Bengal | Abyssinian | |

- **Capsules:** 300 coins, or one free per day with a rewarded ad. Odds: common 60%,
  rare 28%, epic 10%, legendary 2%. A duplicate converts to coins (25 / 60 / 150 / 500).
  Odds are shown in the capsule screen (Google Play requirement for randomized items
  tied to purchasable currency). In regions restricting paid loot boxes (e.g. Belgium,
  Netherlands), capsules open only with coins earned in play.
- **Win streak:** consecutive wins grant a free booster at the start of the next level.
- No lives system in v0.1, to keep sessions long while retention is measured.

## Boosters

| Booster | Effect | Obtained by |
|---|---|---|
| +4 slots | Belt capacity +4, up to the physical slot count | Coins or rewarded ad |
| Magnet | Pulls matching balls from the belt into all active baskets | Coins or rewarded ad |
| Shuffle | Brings forward, in each empty-active column, the basket whose color is most common on the belt | Coins or rewarded ad |
| Continue | After a loss: +4 slots and resume | Rewarded ad |

## Monetization

- Rewarded: boosters, Continue and the daily free capsule (main revenue source).
- Interstitial: after every 3rd won level, never during the first 5 levels.
- IAP: coin packs (capsules), No Ads at $4.99 (removes interstitials only, rewarded stays).
- Banner: none in v0.1.

## Level design

- Levels are data (JSON in v0.1, ScriptableObject import in the editor).
- A generator builds levels from parameters (colors, crates, capacity, specials).
- A solver (greedy plus bounded search) verifies each level is solvable and estimates
  difficulty by the number of failed simulated playthroughs.
- Difficulty curve: sawtooth. Every 5th level is "hard", followed by an easy one.

```json
{
  "id": 12,
  "capacity": 12,
  "crates": [["S", "P", "G"], ["G?", "W?", "S"], ["W", "B", "P*"], ["P", "G?", "W"], ["B", "S", "B"]],
  "baskets": [["G", "P", "S", "B"], ["S", "W", "G", "P"], ["W", "B", "G", "S"], ["B", "P", "W"]]
}
```
`?` = hidden crate, `*` = sleepy crate. Each crate column is listed back to front.

## Video moments (marketing)

Designed on purpose, each must work as a 10-second clip:
1. Cascading combo across all 4 baskets.
2. Belt one slot from full, saved at the last moment.
3. A new special ball introduced (one clip per element).
4. Grumpy faces on a jammed belt.
5. A legendary capsule pull.
6. Several crates poured into the funnel at once.

## Tech

- Unity 6 LTS, C#, 3D (URP), portrait 1080x1920 reference.
- `Core` assembly: pure C# game state, rules, collection and capsule odds, generator,
  solver. No `UnityEngine` dependency. Covered by EditMode tests.
- `Game` assembly: presentation, funnel physics, input, animation, audio. Reads `Core` state.
- Ads: one mediation SDK (AppLovin MAX or LevelPlay), behind an `IAdService` interface.
- Analytics: level start, win, lose, booster used, ad shown, behind `IAnalytics`.
- Save: local JSON (level, coins, owned and equipped breeds, settings).

## v0.1 scope (vertical slice)

- Core rules, hidden and sleepy crates.
- 40 levels, generated and verified by the solver.
- 3 boosters (coins only, ads stubbed), Continue.
- Collection with 17 breeds, equip per color, capsules (coins and stubbed rewarded ad).
- Analytics events logged locally.

Out of scope for v0.1: real ads, IAP, cloud save, events, lives.

## Success metrics (closed test, then soft launch)

| Metric | Target |
|---|---|
| D1 retention | >= 40% |
| D7 retention | >= 15% |
| Avg. session | >= 8 min |
| Level 10 funnel | >= 60% of installs |

## Open questions

1. Ad mediation SDK: AppLovin MAX vs. LevelPlay.
2. Final name (check Google Play for conflicts).
