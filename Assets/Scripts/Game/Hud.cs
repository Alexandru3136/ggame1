using System;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Prototype HUD drawn with IMGUI, which works with either input backend: level, belt load,
    /// boosters, and the win and loss panels. Player-facing text is Romanian, like the mockup.
    /// </summary>
    public sealed class Hud
    {
        public event Action Next, Retry, BasketsMoved;
        public event Action<string> BoosterUsed;

        public void Draw(GameSession session, int level, LevelTier tier)
        {
            var u = Mathf.Max(1f, Screen.height / 800f);
            GUI.skin.label.fontSize = GUI.skin.button.fontSize = Mathf.RoundToInt(18 * u);
            var w = Screen.width;
            GUI.Label(new Rect(16 * u, 12 * u, w, 30 * u), $"Nivel {level}{TierLabel(tier)}");
            GUI.Label(new Rect(16 * u, 40 * u, w, 30 * u), $"Pe bandă {session.Belt.Count} / {session.Capacity}");

            float bw = (w - 64 * u) / 3, y = 76 * u, h = 44 * u;
            if (GUI.Button(new Rect(16 * u, y, bw, h), "+4 locuri") && session.AddSlots()) BoosterUsed?.Invoke("add_slots");
            if (GUI.Button(new Rect(32 * u + bw, y, bw, h), "Magnet") && session.Magnet() > 0) BoosterUsed?.Invoke("magnet");
            if (GUI.Button(new Rect(48 * u + 2 * bw, y, bw, h), "Amestecă") && session.Shuffle())
            {
                BasketsMoved?.Invoke();
                BoosterUsed?.Invoke("shuffle");
            }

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

        private static string TierLabel(LevelTier tier) =>
            tier == LevelTier.Hard ? " · Greu" : tier == LevelTier.SuperHard ? " · Super greu" : "";
    }
}
