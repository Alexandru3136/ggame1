using System;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Prototype HUD drawn with IMGUI, which works with either input backend: level, coins, belt
    /// load, boosters bought with coins, and the win and loss panels. Player-facing text is Romanian, like the mockup.
    /// </summary>
    public sealed class Hud
    {
        public event Action Next, Retry, BasketsMoved;
        public event Action<string> BoosterUsed;

        public void Draw(GameSession session, int level, LevelTier tier, Wallet wallet)
        {
            var u = Mathf.Max(1f, Screen.height / 800f);
            GUI.skin.label.fontSize = GUI.skin.button.fontSize = Mathf.RoundToInt(18 * u);
            var w = Screen.width;
            GUI.Label(new Rect(16 * u, 12 * u, w, 30 * u), $"Nivel {level}{TierLabel(tier)}");
            GUI.Label(new Rect(16 * u, 40 * u, w, 30 * u), $"Pe bandă {session.Belt.Count} / {session.Capacity}");
            GUI.Label(new Rect(w - 160 * u, 12 * u, 150 * u, 30 * u), $"Monede {wallet.Coins}");

            float bw = (w - 64 * u) / 3, y = 76 * u, h = 44 * u;
            Buy(new Rect(16 * u, y, bw, h), "+4 locuri", Booster.AddSlots, wallet, session.AddSlots);
            Buy(new Rect(32 * u + bw, y, bw, h), "Magnet", Booster.Magnet, wallet, () => session.Magnet() > 0);
            if (Buy(new Rect(48 * u + 2 * bw, y, bw, h), "Amestecă", Booster.Shuffle, wallet, session.Shuffle)) BasketsMoved?.Invoke();

            if (session.Status == GameStatus.Playing) return;
            var panel = new Rect(w / 2f - 160 * u, Screen.height / 2f - 70 * u, 320 * u, 140 * u);
            GUI.Box(panel, session.Status == GameStatus.Won ? "Bravo!" : "Banda s-a blocat");
            var button = new Rect(panel.x + 20 * u, panel.y + 50 * u, panel.width - 40 * u, h);
            if (session.Status == GameStatus.Won)
            {
                if (GUI.Button(button, "Nivelul următor")) Next?.Invoke();
                return;
            }
            if (GUI.Button(button, "Continuă (+4 locuri)"))
            {
                if (session.Continue()) BoosterUsed?.Invoke("continue");
                else Retry?.Invoke();
            }
            if (GUI.Button(new Rect(button.x, button.y + h + 4 * u, button.width, h * .7f), "Reîncearcă")) Retry?.Invoke();
        }

        // A booster button showing its price, greyed out when the coins are not there. It charges
        // only if the booster did something (Magnet with nothing to pull is free).
        private bool Buy(Rect rect, string label, Booster booster, Wallet wallet, Func<bool> use)
        {
            var cost = Economy.Cost(booster);
            GUI.enabled = wallet.CanAfford(cost);
            var clicked = GUI.Button(rect, $"{label} · {cost}");
            GUI.enabled = true;
            if (!clicked || !use()) return false;
            wallet.TrySpend(cost);
            BoosterUsed?.Invoke(Economy.Name(booster));
            return true;
        }

        private static string TierLabel(LevelTier tier) =>
            tier == LevelTier.Hard ? " · Greu" : tier == LevelTier.SuperHard ? " · Super greu" : "";
    }
}
