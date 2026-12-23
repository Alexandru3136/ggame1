using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    public sealed partial class MissionsScreen
    {
        /// <summary>Raised as the screen closes to start the level of the day, or to go back to the player's own.</summary>
        public event Action PlayDaily, LeaveDaily;

        /// <summary>Whether the level of the day is the one in play.</summary>
        public Func<bool> OnDaily { get; set; }

        // The level of the day under the missions, once it is open: what it pays, and Play; Back while it is in play; Won after.
        private void AddDailyLevel()
        {
            var log = profile.DailyPlay;
            log.Roll(profile.Now, profile.Reached);
            if (log.Day == null) return;
            var playing = OnDaily();
            var won = log.Won && !playing;
            var row = Pill(new VisualElement(), Gold, 16, 4);
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.paddingLeft = 14;
            row.style.paddingRight = 10;
            row.style.paddingTop = row.style.paddingBottom = 10;
            row.style.marginTop = 14;
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.style.flexGrow = words.style.flexShrink = 1;
            words.style.flexBasis = 0;
            words.style.marginRight = 8;
            words.Add(Left(Text(Texts.DailyLevelTitle, DisplayFont, 18, Ink)));
            words.Add(Left(Text(Texts.DailyLevelWhat(won, playing, profile.Reached), BodyBoldFont, 12, new Color(Ink.r, Ink.g, Ink.b, .8f))));
            row.Add(words);
            var button = Pill(Button(won ? (Action)null : () =>
            {
                Close();
                (playing ? LeaveDaily : PlayDaily)?.Invoke();
            }), won ? new[] { Hex(0x9aa3c0), Hex(0x7d84a3), Hex(0x5a6180) } : playing ? Purple : Green, 12, 4);
            button.style.flexShrink = 0;
            button.style.minWidth = 84;
            button.style.height = 44;
            button.style.justifyContent = Justify.Center;
            button.Add(Text(won ? Texts.DailyWon : playing ? Texts.LeaveDaily : Texts.PlayDaily, DisplayFont, 16));
            row.Add(button);
            body.Add(row);
        }

        private static Label Left(Label label)
        {
            label.style.unityTextAlign = TextAnchor.MiddleLeft;
            label.style.whiteSpace = WhiteSpace.Normal;
            return label;
        }
    }
}
