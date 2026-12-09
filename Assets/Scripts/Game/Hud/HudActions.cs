using System;
using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>
    /// What the HUD's buttons do to the level: boosters paid with coins when they are there
    /// (charged only if the booster acted), otherwise with a rewarded ad, and Continue after a loss
    /// for a rewarded ad. An ad that ends after the level changed does nothing.
    /// </summary>
    internal sealed class HudActions
    {
        private GameSession session;
        private Wallet wallet;
        private IAdService ads;

        public event Action BasketsMoved;
        public event Action<string> BoosterUsed;

        public void Bind(GameSession game, Wallet coins, IAdService adService)
        {
            session = game;
            wallet = coins;
            ads = adService;
        }

        public bool CanUse(Booster booster) =>
            booster == Booster.AddSlots ? session.CanAddSlots : booster == Booster.Magnet ? session.CanMagnet : session.CanShuffle;

        public bool CanContinue => ads.RewardedReady && session.Capacity < session.Belt.SlotCount;

        public void Buy(Booster booster)
        {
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
            BoosterUsed?.Invoke(Economy.Name(booster));
            return true;
        }
    }
}
