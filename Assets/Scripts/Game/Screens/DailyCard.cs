using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The daily gift (<see cref="DailyReward"/>): the week's seven days, today's in gold, the days
    /// already taken dimmed, and a green button that takes today's. Back takes it too, so it is never lost.
    /// </summary>
    public sealed class DailyCard : MetaScreen
    {
        private readonly Profile profile;
        private readonly Action<DailyGift> taken;
        private VisualElement week;
        private int day;

        public DailyCard(Profile profile, Action<DailyGift> taken)
        {
            this.profile = profile;
            this.taken = taken;
        }

        /// <summary>Whether today's gift waits to be taken.</summary>
        public bool Waiting => DailyReward.Waiting(profile.Reached, profile.DailyDay, profile.Now);

        public override void Back() => Take();

        protected override VisualElement Build()
        {
            var root = ScreenKit.Card(Texts.DailyGift, out var body);
            body.Add(ScreenKit.Paragraph(Texts.DailyGiftText));
            week = new VisualElement();
            week.style.flexDirection = FlexDirection.Row;
            week.style.flexWrap = Wrap.Wrap;
            week.style.justifyContent = Justify.Center;
            week.style.marginBottom = 14;
            body.Add(week);
            var take = ScreenKit.BigButton(Green, Take);
            take.Add(Text(Texts.TakeGift, DisplayFont, 20));
            body.Add(take);
            return root;
        }

        // Today's day of the week, worked out again on each opening: the card may open on a later day.
        protected override void Refresh()
        {
            day = DailyReward.Today(profile.DailyDay, profile.DailyWeekDay, profile.Now);
            week.Clear();
            for (var d = 1; d <= DailyReward.Days; d++) week.Add(Tile(d));
            Debug.Log($"Daily gift: day {day} shown.");
        }

        private VisualElement Tile(int d)
        {
            var gift = DailyReward.Gift(d);
            var tile = Pill(new VisualElement(), d == day ? Gold : Purple, 12, 4);
            tile.style.width = 58;
            tile.style.height = 80;
            tile.style.marginLeft = tile.style.marginRight = 3;
            tile.style.marginTop = tile.style.marginBottom = 3;
            tile.style.alignItems = Align.Center;
            tile.style.justifyContent = Justify.SpaceAround;
            tile.style.opacity = d < day ? .5f : 1;
            tile.Add(Text(Texts.Day(d), BodyFont, 12, d == day ? Ink : Color.white, grows: false));
            var icons = new VisualElement { pickingMode = PickingMode.Ignore };
            icons.style.flexDirection = FlexDirection.Row;
            icons.Add(Icon(HudIcon.Coin, 22));
            if (gift.Booster != null) icons.Add(Icon(HudIcon.Magnet, 22));
            tile.Add(icons);
            tile.Add(Text(Texts.Number(gift.Coins), DisplayFont, 17, d == day ? Ink : Color.white));
            return tile;
        }

        // Pays today's gift once: a second tap, or Back after the button, only closes.
        private void Take()
        {
            if (Waiting)
            {
                var gift = DailyReward.Gift(day);
                profile.Wallet.Add(gift.Coins);
                if (gift.Booster is Booster booster) profile.Boosters.Add(booster);
                profile.DailyDay = AdRules.Day(profile.Now);
                profile.DailyWeekDay = day;
                Debug.Log($"Daily gift: day {day} taken.");
                taken(gift);
            }
            Close();
        }
    }
}
