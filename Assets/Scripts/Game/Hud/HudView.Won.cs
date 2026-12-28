using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    // The won card, which waits for the last basket to leave.
    public sealed partial class HudView
    {
        private const float CardAfter = BallView.FlyTime + FullBox.GoneAt + .35f;
        private const int FlyingCoins = 8;
        private float cardIn; // Seconds until the won card stands; 0 when nothing waits.
        private int paid;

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
            // The card lays out on the next frames; the coins leave once it stands.
            var coins = paid;
            root.schedule.Execute(() => floats.Fly(panel.RewardCoin.worldBound.center, top.CoinIcon.worldBound.center, FlyingCoins,
                landed => top.Landed(Tween.Paid(coins, FlyingCoins, landed)))).ExecuteLater(400);
            return session.Status;
        }
    }
}
