# Age rating answers

What to answer in the Play Console and App Store Connect, from what the game does today
(RELEASE_AUDIT.md, M19 and M16). Store rules were read on 2026-12-23. This is not legal advice: the
consoles' own wording decides, so read each question before answering.

## Random items for money

Two things in the game are random items that money can buy:

- **Capsules** cost 300 coins and give a random cat; coins are sold. `Capsule.Buy` takes any coins.
- **The starter pack** holds "a rare cat", picked at random after the payment (`Store.Grant`).

Since June 2026, PEGI rates new games with paid random items **16** by default, and 18 in some cases.
Our sources do not say how it treats items bought with a currency that is itself sold; Australia's
rules are reported to count them. Plan for yes.

| | A. Keep them | B. No random item for money |
|---|---|---|
| Change | none | capsules open only with something earned in play and never sold; the starter pack names its cat |
| Paid random items | Yes | No |
| PEGI, expected | 16 | 7, for the daily gift and missions (see below) |
| App Store | 9+; Australia 16+, Brazil 18, Vietnam 12+ | 4+ in most countries, before the override below |
| Belgium | left out | can come back, after a legal check |
| Brazil | loot boxes are barred for minors since March 2026: leave it out, or get advice | that ban no longer applies |
| Cost | a smaller audience | coin packs lose their main use; cats could be sold one by one, chosen, at a set price |

**Decided on 2026-12-23: B, before the first release.** The game looks and plays like one for everyone,
and a 16 on its store page works against that. Changing it later would mean a new questionnaire and
taking away something players already use.

**Not built yet.** Until it is, the answers below describe the game as it is now (A). Under B, only
the lines marked ◆ change; use those once B is in the build you upload.

## Google Play

### Content rating (IARC)

Category: **Game**. Answer "No" to everything not listed here.

| Topic | Answer | Why |
|---|---|---|
| Violence, blood, fear | No | Cats roll into baskets. A fuse crate only ends the level; nothing is hurt |
| Sex, nudity, bad language, drugs, alcohol, tobacco | No | None |
| Gambling, simulated gambling | No | No bets, no casino games, nothing to cash out |
| Digital purchases | Yes | Coin packs, No Ads, starter pack |
| ◆ Random items among them | **Yes** (B: No) | Capsules, and the starter pack's cat |
| Players interact or share content | No | No chat, accounts, leaderboards or player content |
| Shares the player's location with other players | No | Ad partners may work out a rough area from the IP address; that goes in Data safety |

If the form asks about these, PEGI's 2026 criteria do:

| Topic | Answer | Why |
|---|---|---|
| Rewards for coming back | Yes | Daily gift, daily missions, paw week, festivals: at least PEGI 7 |
| Loses something by staying away | **Unclear** | A missed day sends the daily gift back to day 1, and unclaimed event prizes are lost. Losing progress is PEGI 12. Keeping the gift's day after a missed day would remove most of the doubt |
| Offers limited in time or number | No | The starter pack can be bought once but does not run out. A timed sale would mean PEGI 12 |

### Target audience and content

- **Target age:** tick 13-15, 16-17, and 18 and over; none of the younger groups. ◆ Under A, if the
  rating comes back 16, tick only 16-17 and 18 and over.
- **Could the listing appeal to children?** Google judges this itself and may refuse the app when
  "youthful animation or young characters" suggest children. Round cartoon cats are close to that, so
  keep the icon and screenshots about the puzzle: no baby-like cats, toys or school things.
- If Google still decides that children are part of the audience, the Families policy applies: a
  neutral age question, certified ad SDKs, no advertising id for children. None of that is built.
- **Ads:** Yes, contains ads. Data safety inputs are in RELEASE_AUDIT.md, B8.

## App Store

Answer "No" or "None" to everything not listed here. Do not tick *Made for Kids*.

| Topic | Answer | Why |
|---|---|---|
| Parental controls, age assurance | No | None in the game |
| Advertising | Yes | Interstitials, a banner, rewarded ads |
| ◆ Loot boxes | **Yes** (B: No) | Capsules, and the starter pack's cat |
| Gambling, simulated gambling | No / None | As above |
| Contests | None | Festivals and paw weeks are played alone |
| Web access, user content, social media, chat | No | None |
| Shared location; dating and relationships | No | Asked since 16 November 2026; every app must have answered by 12 January 2027 |
| Violence, fear, mature themes, medical | None | None |

- **Then raise the rating to 13+** with the higher-rating override. The answers alone give 9+ (4+
  under B), while the privacy policy says the game is not for children under 13.
- Apple also requires the odds of random items to be shown before the purchase. Capsules show theirs;
  the starter pack only says "a rare cat". ◆ Naming the cat (B) settles it.

## Answer again when

Play wants a new questionnaire when the answers change: a timed sale, chat, friends or a
leaderboard, a new random item, or a change to the daily gift.

## Sources

- [Apple: age rating values](https://developer.apple.com/help/app-store-connect/reference/age-ratings) and
  [the November 2026 questions](https://developer.apple.com/news/?id=yxkh08us)
- [PEGI: the 2026 criteria](https://pegi.info/news/pegi-expands-age-rating-criteria-interactive-risk-categories) and
  [existing games with paid random items](https://pegi.info/news/pegi-updates-age-ratings-existing-games-paid-random-items);
  [a law firm's reading](https://www.osborneclarke.com/insights/games-loot-boxes-get-16-plus-age-rating-europe-under-pegi-overhaul)
- [Google Play: target audience](https://support.google.com/googleplay/android-developer/answer/9867159)
- [Australia: chance-based purchases](https://www.classification.gov.au/about-us/media-and-news/news/new-classifications-for-gambling-content-video-games)
- [Brazil: the 2026 rules for games](https://www.ibanet.org/New-rules-for-games-industry-in-Brazil)

**Not confirmed:** how Play's questionnaire words the 2026 PEGI questions (they show only inside the
console), and whether Brazil allows random items in a game rated 18.
