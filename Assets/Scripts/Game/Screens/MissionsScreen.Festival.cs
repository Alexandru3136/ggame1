using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    public sealed partial class MissionsScreen
    {
        /// <summary>Raised after a festival prize was taken, with its step (from 0) and the prize.</summary>
        public event Action<int, FestStep> FestPrizeTaken;

        // The season festival under the paw week, only while one runs: the next prize as a row whose bar
        // counts the points, its coins or its accessory, then what gives points and the days left.
        private void AddFestival()
        {
            var fest = profile.Festival;
            fest.Roll(profile.Now);
            if (!fest.On) return;
            var heading = Text(Texts.FestTitle(fest.Fest), DisplayFont, 22);
            heading.style.unityTextAlign = TextAnchor.MiddleLeft;
            heading.style.marginTop = 22;
            heading.style.marginBottom = 8;
            body.Add(heading);
            var step = Math.Min(fest.Taken, Festivals.StepCount - 1);
            var prize = fest.Steps[step];
            var gift = prize.Gift != Accessory.None;
            body.Add(Row(Texts.PawPrize(step + 1, Festivals.StepCount), fest.Points, prize.Points,
                gift ? Texts.AccessoryName(prize.Gift) : $"+{prize.Coins}", fest.Ready || fest.Finished, fest.Finished, () =>
                {
                    var taken = fest.Taken;
                    if (!(fest.Claim(profile.Wardrobe) is FestStep won)) return;
                    if (won.Gift != Accessory.None) toast(Texts.AccessoryOn(won.Gift));
                    else Give(won.Coins, null);
                    FestPrizeTaken?.Invoke(taken, won);
                    Refresh();
                }, !gift));
            var what = Text(Texts.FestWhat(fest.Fest, Festivals.DaysLeft(profile.Now)), BodyBoldFont, 12, new Color(1, 1, 1, .85f));
            what.style.whiteSpace = WhiteSpace.Normal;
            what.style.marginTop = 2;
            body.Add(what);
        }
    }
}
