using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    // The texts over the board, and the won card, which waits for the last cats to land and pop.
    public sealed partial class HudView
    {
        private const float CardAfter = BallView.FlyTime + Motion.PopTime + .5f;
        private const int FlyingCoins = 8;
        private float cardIn; // Seconds until the won card stands; 0 when nothing waits.
        private int paid;

        /// <summary>A text that rises and fades over <paramref name="world"/>, gold and bigger for a combo.</summary>
        public void FloatAt(string text, Vector3 world, Camera view, bool combo = false, float delay = 0)
        {
            if (ToPanel(view, world) is Vector2 at) floats.Text(text, at, combo, delay);
        }

        /// <summary>"+coins" with a coin, rising over <paramref name="world"/>.</summary>
        public void CoinsAt(int coins, Vector3 world, Camera view, float delay = 0)
        {
            if (ToPanel(view, world) is Vector2 at) floats.Coins(coins, at, delay);
        }

        /// <summary>
        /// The level paid <paramref name="coins"/>: shown on the won card with <paramref name="cats"/> over it, they fly
        /// to the coins pill, which counts them in as they land. <paramref name="bonus"/> is the lines under them.
        /// </summary>
        public void Paid(int coins, string bonus, IReadOnlyList<(Coat, string, Accessory)> cats)
        {
            paid = coins;
            top.Hold(coins); // At once: the wallet already has them.
            panel.Reward(coins, bonus);
            panel.Cats.Draw(cats);
            cardIn = CardAfter;
        }

        // The level's status as the HUD shows it: a won level still plays until its card stands.
        private GameStatus Status(GameSession session)
        {
            if (session.Status != GameStatus.Won) cardIn = 0;
            if (cardIn <= 0) return session.Status;
            cardIn -= Time.deltaTime;
            if (cardIn > 0) return GameStatus.Playing;
            floats.ClearTexts(); // The card speaks now.
            // The card lays out on the next frames; the coins leave once it stands.
            var coins = paid;
            root.schedule.Execute(() => floats.Fly(panel.RewardCoin.worldBound.center, top.CoinIcon.worldBound.center, FlyingCoins,
                landed => top.Landed(Tween.Paid(coins, FlyingCoins, landed)))).ExecuteLater(400);
            return session.Status;
        }
    }
}
