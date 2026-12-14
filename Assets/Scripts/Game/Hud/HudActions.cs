using System;
using System.Collections.Generic;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>
    /// What the HUD's buttons do to the level: a booster's first use free, then boosters taken from the inventory when one is held,
    /// else paid with coins when they are there (taken or charged only if the booster acted),
    /// otherwise with a rewarded ad, and Continue after a loss for a rewarded ad. An ad that ends
    /// after the level changed does nothing.
    /// </summary>
    internal sealed class HudActions
    {
        private GameSession session;
        private Wallet wallet;
        private BoosterInventory held;
        private IAdService ads;
        private ICollection<Tutorial> learned;

        public event Action BasketsMoved;
        public event Action<string> BoosterUsed;

        public void Bind(GameSession game, Wallet coins, BoosterInventory boosters, IAdService adService, ICollection<Tutorial> lessons)
        {
            session = game;
            wallet = coins;
            held = boosters;
            ads = adService;
            learned = lessons;
        }

        /// <summary>A booster's first use is free; any use ends its lesson.</summary>
        public bool IsFree(Booster booster) => !learned.Contains(Tutorials.Of(booster));

        public bool CanUse(Booster booster) =>
            booster == Booster.AddSlots ? session.CanAddSlots : booster == Booster.Magnet ? session.CanMagnet : session.CanShuffle;

        public bool CanContinue => ads.RewardedReady && session.Capacity < session.Belt.SlotCount;

        public void Buy(Booster booster)
        {
            if (IsFree(booster))
            {
                Use(booster);
                return;
            }
            if (held.Count(booster) > 0)
            {
                if (Use(booster)) held.TryTake(booster);
                return;
            }
            var cost = Economy.Cost(booster);
            if (wallet.CanAfford(cost))
            {
                if (Use(booster)) wallet.TrySpend(cost);
                return;
            }
            var game = session;
            ads.ShowRewarded(AdPlacement.Booster, watched =>
            {
                if (watched && game == session && game.Status == GameStatus.Playing && CanUse(booster)) Use(booster);
            });
        }

        public void KeepGoing()
        {
            var game = session;
            ads.ShowRewarded(AdPlacement.Continue, watched =>
            {
                if (watched && game == session && game.Continue()) BoosterUsed?.Invoke("continue");
            });
        }

        private bool Use(Booster booster)
        {
            var used = booster == Booster.AddSlots ? session.AddSlots() : booster == Booster.Magnet ? session.Magnet() > 0 : session.Shuffle();
            if (!used) return false;
            if (booster == Booster.Shuffle) BasketsMoved?.Invoke();
            learned.Add(Tutorials.Of(booster)); // Saved with the use, by the BoosterUsed handler.
            BoosterUsed?.Invoke(Economy.Name(booster));
            return true;
        }
    }
}
