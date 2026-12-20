using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    public sealed partial class MissionsScreen
    {
        /// <summary>Raised after a paw-week prize was taken, with its step (from 0).</summary>
        public event Action<int> PrizeTaken;

        // The paw week under the day's chest: the next prize as a row whose bar counts the paws, then
        // what gives paws, the days left and the prize's booster. All five taken, the last row stays.
        private void AddPawWeek()
        {
            var week = profile.PawWeek;
            week.Roll(profile.Now);
            var heading = Text(Texts.PawWeekTitle, DisplayFont, 22);
            heading.style.unityTextAlign = TextAnchor.MiddleLeft;
            heading.style.marginTop = 22;
            heading.style.marginBottom = 8;
            body.Add(heading);
            var step = Math.Min(week.Taken, PawWeek.Steps.Count - 1);
            var prize = PawWeek.Steps[step];
            body.Add(Row(Texts.PawPrize(step + 1, PawWeek.Steps.Count), week.Paws, prize.Paws, $"+{prize.Coins}",
                week.Ready || week.Finished, week.Finished, () =>
                {
                    var taken = week.Taken;
                    if (!(week.Claim() is DailyGift gift)) return;
                    Give(gift.Coins, gift.Booster);
                    PrizeTaken?.Invoke(taken);
                    Refresh();
                }));
            var booster = PawWeek.Prize(week.Week, step);
            var what = Text(Texts.PawWeekWhat(PawWeek.DaysLeft(profile.Now)) + (booster is Booster b ? " · " + Texts.BoosterName(b) : ""),
                BodyBoldFont, 12, new Color(1, 1, 1, .85f));
            what.style.whiteSpace = WhiteSpace.Normal;
            what.style.marginTop = 2;
            body.Add(what);
        }
    }
}
