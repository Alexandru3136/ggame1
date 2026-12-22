using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    public sealed partial class MissionsScreen
    {
        /// <summary>Raised after a winter festival prize was taken, with its step (from 0) and the prize.</summary>
        public event Action<int, FestStep> FestPrizeTaken;

        // The winter festival under the paw week, only in its season: the next prize as a row whose bar
        // counts the snowflakes, its coins or its accessory, then what gives snowflakes and the days left.
        private void AddWinter()
        {
            var fest = profile.Winter;
            fest.Roll(profile.Now);
            if (!fest.On) return;
            var heading = Text(Texts.WinterTitle, DisplayFont, 22);
            heading.style.unityTextAlign = TextAnchor.MiddleLeft;
            heading.style.marginTop = 22;
            heading.style.marginBottom = 8;
            body.Add(heading);
            var step = Math.Min(fest.Taken, WinterFest.Steps.Count - 1);
            var prize = WinterFest.Steps[step];
            var gift = prize.Gift != Accessory.None;
            body.Add(Row(Texts.PawPrize(step + 1, WinterFest.Steps.Count), fest.Flakes, prize.Flakes,
                gift ? Texts.AccessoryName(prize.Gift) : $"+{prize.Coins}", fest.Ready || fest.Finished, fest.Finished, () =>
                {
                    var taken = fest.Taken;
                    if (!(fest.Claim(profile.Wardrobe) is FestStep won)) return;
                    if (won.Gift != Accessory.None) toast(Texts.AccessoryOn(won.Gift));
                    else Give(won.Coins, null);
                    FestPrizeTaken?.Invoke(taken, won);
                    Refresh();
                }, !gift));
            var what = Text(Texts.WinterWhat(WinterFest.DaysLeft(profile.Now)), BodyBoldFont, 12, new Color(1, 1, 1, .85f));
            what.style.whiteSpace = WhiteSpace.Normal;
            what.style.marginTop = 2;
            body.Add(what);
        }
    }
}
