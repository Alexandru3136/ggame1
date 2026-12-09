using System;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Prototype HUD drawn with IMGUI, which works with either input backend: level, coins (and
    /// those the level holds until the win), belt load, boosters (coins, or a rewarded ad when the coins are short), the Collection and Capsules
    /// buttons (left and right, as in the GDD) with Settings between them, and the win and loss
    /// panels, where Continue costs a rewarded ad. Player-facing text is Romanian, like the mockup.
    /// </summary>
    public sealed class Hud
    {
        public event Action Next, Retry, BasketsMoved, OpenCollection, OpenCapsules, OpenSettings;
        public event Action<string> BoosterUsed;

        public void Draw(GameSession session, int level, LevelTier tier, Wallet wallet, int pending, IAdService ads)
        {
            var u = Mathf.Max(1f, Screen.height / 800f);
            GUI.skin.label.fontSize = GUI.skin.button.fontSize = Mathf.RoundToInt(18 * u);
            var w = Screen.width;
            GUI.Label(new Rect(16 * u, 12 * u, w, 30 * u), $"Nivel {level}{TierLabel(tier)}");
            GUI.Label(new Rect(16 * u, 40 * u, w, 30 * u), $"Pe bandă {session.Belt.Count} / {session.Capacity}");
            GUI.Label(new Rect(w - 160 * u, 12 * u, 150 * u, 30 * u), $"Monede {wallet.Coins}");
            if (pending > 0) GUI.Label(new Rect(w - 160 * u, 40 * u, 150 * u, 30 * u), $"+{pending} la final");

            // Boosters are two lines tall (name, then price), so the price fits on narrow phones.
            float bw = (w - 64 * u) / 3, y = 76 * u, h = 44 * u, bh = 56 * u;
            Offer(new Rect(16 * u, y, bw, bh), "+4 locuri", Booster.AddSlots, session.CanAddSlots, wallet, ads, session, session.AddSlots);
            Offer(new Rect(32 * u + bw, y, bw, bh), "Magnet", Booster.Magnet, session.CanMagnet, wallet, ads, session, () => session.Magnet() > 0);
            Offer(new Rect(48 * u + 2 * bw, y, bw, bh), "Amestecă", Booster.Shuffle, session.CanShuffle, wallet, ads, session, session.Shuffle);
            if (GUI.Button(new Rect(16 * u, y + bh + 8 * u, bw, h * .8f), "Colecție")) OpenCollection?.Invoke();
            if (GUI.Button(new Rect(48 * u + 2 * bw, y + bh + 8 * u, bw, h * .8f), "Capsule")) OpenCapsules?.Invoke();
            if (GUI.Button(new Rect(32 * u + bw, y + bh + 8 * u, bw, h * .8f), "Setări")) OpenSettings?.Invoke();

            if (session.Status == GameStatus.Playing) return;
            var panel = new Rect(w / 2f - 160 * u, Screen.height / 2f - 70 * u, 320 * u, 140 * u);
            GUI.Box(panel, session.Status == GameStatus.Won ? "Bravo!" : "Banda s-a blocat");
            var button = new Rect(panel.x + 20 * u, panel.y + 50 * u, panel.width - 40 * u, h);
            if (session.Status == GameStatus.Won)
            {
                if (GUI.Button(button, "Nivelul următor")) Next?.Invoke();
                return;
            }
            GUI.enabled = ads.RewardedReady && session.Capacity < session.Belt.SlotCount;
            if (GUI.Button(button, "Continuă (+4 locuri) · reclamă"))
                ads.ShowRewarded(AdPlacement.Continue, watched =>
                {
                    if (watched && session.Continue()) BoosterUsed?.Invoke("continue");
                });
            GUI.enabled = true;
            if (GUI.Button(new Rect(button.x, button.y + h + 4 * u, button.width, h * .7f), "Reîncearcă")) Retry?.Invoke();
        }

        // A booster button: paid with coins when they are there, otherwise with a rewarded ad. Greyed
        // out while it would do nothing (a full-size belt, nothing for Magnet to pull, no basket to
        // swap), so no one watches an ad for nothing; coins are still charged only if it acted.
        private void Offer(Rect rect, string label, Booster booster, bool useful, Wallet wallet, IAdService ads, GameSession session, Func<bool> use)
        {
            var cost = Economy.Cost(booster);
            var withCoins = wallet.CanAfford(cost);
            GUI.enabled = useful && (withCoins || ads.RewardedReady);
            var clicked = GUI.Button(rect, $"{label}\n{(withCoins ? $"{cost} monede" : "reclamă")}");
            GUI.enabled = true;
            if (!clicked) return;
            if (withCoins)
            {
                if (Use(booster, use)) wallet.TrySpend(cost);
                return;
            }
            ads.ShowRewarded(AdPlacement.Booster, watched =>
            {
                if (watched && session.Status == GameStatus.Playing) Use(booster, use);
            });
        }

        private bool Use(Booster booster, Func<bool> use)
        {
            if (!use()) return false;
            if (booster == Booster.Shuffle) BasketsMoved?.Invoke();
            BoosterUsed?.Invoke(Economy.Name(booster));
            return true;
        }

        private static string TierLabel(LevelTier tier) =>
            tier == LevelTier.Hard ? " · Greu" : tier == LevelTier.SuperHard ? " · Super greu" : "";
    }
}
