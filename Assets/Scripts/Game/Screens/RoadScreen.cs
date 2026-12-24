using System;
using System.Linq;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The cat road (<see cref="Chapters"/>), opened from the level pill: a done chapter's prize to take
    /// first, then the chapter the player is in, its card in the place's color and its levels as a winding
    /// road of dots (won ones with a paw, the next one gold, the prize at the end), its prize with a bar of
    /// the levels won, and the place that comes next. Prizes go straight into the profile.
    /// </summary>
    public sealed class RoadScreen : MetaScreen
    {
        private const int PerRow = 5, DotSize = 40;
        private static readonly Color[][] Colors = { Sky, Orange, Green, Pink, Violet, Gold, Purple, Red };
        private static readonly Color[] Lavender = { Lavender1, Lavender2, Lavender3 };
        private static readonly Color Track = new Color(1, 1, 1, .45f);

        private readonly Profile profile;
        private readonly Action<string> toast;
        private ScrollView body;

        public RoadScreen(Profile profile, Action<string> toast)
        {
            this.profile = profile;
            this.toast = toast;
        }

        /// <summary>Raised after a chapter's prize was taken, with the chapter (from 0) and the prize.</summary>
        public event Action<int, DailyGift> Claimed;

        protected override VisualElement Build()
        {
            var root = ScreenKit.Panel(Texts.RoadTitle, Close, out var subtitle, out body);
            subtitle.text = Texts.RoadSubtitle;
            return root;
        }

        protected override void Refresh()
        {
            body.Clear();
            var reached = Math.Max(1, profile.Reached);
            var current = Chapters.Of(reached);
            if (Chapters.Ready(reached, profile.ChapterPrizes))
            {
                var done = profile.ChapterPrizes;
                var size = Chapters.Size(done);
                body.Add(MissionsScreen.Row(Texts.ChapterPrizeOf(done), size, size, $"+{Chapters.Prize(done).Coins}", true, false, () => Take(done)));
                body.Add(Note(done, 18));
            }
            body.Add(Heading(current));
            body.Add(Road(current, reached));
            var prize = Chapters.Prize(current);
            body.Add(MissionsScreen.Row(Texts.ChapterPrize, reached - Chapters.First(current), Chapters.Size(current), $"+{prize.Coins}",
                false, false, null));
            body.Add(Note(current, 18));
            body.Add(ScreenKit.Paragraph(Texts.ChapterNext(current + 1)));
            if (current > 0) body.Add(ScreenKit.Paragraph(Texts.ChaptersDone(current), 13));
        }

        // Prizes are taken in order, so a second tap on the same row takes nothing. A capsule waits in
        // the machine, which opens next (GameRunner.Road).
        private void Take(int chapter)
        {
            if (profile.ChapterPrizes != chapter || !Chapters.Ready(profile.Reached, chapter)) return;
            var gift = Chapters.Prize(chapter);
            profile.ChapterPrizes++;
            profile.Wallet.Add(gift.Coins);
            if (gift.Booster is Booster booster) profile.Boosters.Add(booster);
            var capsule = Chapters.Capsule(chapter);
            if (capsule) profile.GiftCapsules++;
            toast("+" + Texts.Coins(gift.Coins) + (gift.Booster is Booster b ? " · " + Texts.BoosterName(b) : "")
                + (capsule ? " · " + Texts.ACapsule : ""));
            if (capsule) Close();
            else Refresh();
            Claimed?.Invoke(chapter, gift);
        }

        // The booster, and the capsule, that come with a chapter's prize, under its row.
        private static Label Note(int chapter, float below)
        {
            // The booster's name as the other screens show it ("Magnet", "To baskets"), with no "+ " before.
            var parts = new[] { Chapters.Prize(chapter).Booster is Booster b ? Texts.BoosterName(b) : null,
                Chapters.Capsule(chapter) ? Texts.ACapsule : null };
            var what = Text(string.Join(" · ", parts.Where(p => p != null)), BodyBoldFont, 12, new Color(1, 1, 1, .85f));
            what.style.marginTop = 2;
            what.style.marginBottom = below;
            return what;
        }

        // The chapter's name and levels on a card in its place's color.
        private static VisualElement Heading(int chapter)
        {
            var card = Pill(new VisualElement { pickingMode = PickingMode.Ignore }, Colors[chapter % Colors.Length], 16, 4);
            card.style.paddingTop = card.style.paddingBottom = 10;
            card.style.paddingLeft = card.style.paddingRight = 14;
            var title = Text(Texts.Chapter(chapter), DisplayFont, 22);
            title.style.whiteSpace = WhiteSpace.Normal;
            card.Add(title);
            card.Add(Text(Texts.ChapterLevels(Chapters.First(chapter), Chapters.Last(chapter)), BodyBoldFont, 13, new Color(1, 1, 1, .9f)));
            return card;
        }

        // The chapter's levels as rows of five dots, each row the other way round, joined at their ends.
        private static VisualElement Road(int chapter, int reached)
        {
            var road = new VisualElement { pickingMode = PickingMode.Ignore };
            road.style.marginTop = road.style.marginBottom = 14;
            var (first, size) = (Chapters.First(chapter), Chapters.Size(chapter));
            for (var r = 0; r * PerRow < size; r++)
            {
                if (r > 0) road.Add(Bend(r % 2 == 1)); // Row 0 runs left to right, so the first bend is on the right.
                var row = new VisualElement { pickingMode = PickingMode.Ignore };
                row.style.flexDirection = r % 2 == 0 ? FlexDirection.Row : FlexDirection.RowReverse;
                row.style.justifyContent = Justify.SpaceBetween;
                var line = new VisualElement { pickingMode = PickingMode.Ignore };
                Place(line, DotSize / 2f, DotSize / 2f - 3, DotSize / 2f);
                line.style.height = 6;
                line.style.backgroundColor = Track;
                row.Add(line);
                for (var k = r * PerRow; k < Math.Min(size, (r + 1) * PerRow); k++) row.Add(Dot(first + k, reached, k == size - 1));
                road.Add(row);
            }
            return road;
        }

        // The short link down from one row's end to the next row's start.
        private static VisualElement Bend(bool right)
        {
            var bend = new VisualElement { pickingMode = PickingMode.Ignore };
            bend.style.width = 6;
            bend.style.height = 14;
            bend.style.backgroundColor = Track;
            bend.style.alignSelf = right ? Align.FlexEnd : Align.FlexStart;
            bend.style.marginLeft = bend.style.marginRight = DotSize / 2f - 3;
            return bend;
        }

        // A level on the road: won (a paw), the one to play (gold), to come (its number), the last one (the prize's coin).
        private static VisualElement Dot(int level, int reached, bool last)
        {
            var (won, next) = (level < reached, level == reached);
            var dot = Pill(new VisualElement { pickingMode = PickingMode.Ignore }, won ? Green : next ? Gold : Lavender, DotSize / 2f, 3);
            dot.style.width = dot.style.height = DotSize;
            dot.style.flexShrink = 0;
            dot.style.alignItems = Align.Center;
            dot.style.justifyContent = Justify.Center;
            if (won) dot.Add(Icon(HudIcon.Paw, 22));
            else if (last) dot.Add(Icon(HudIcon.Coin, 24));
            else dot.Add(Text(level.ToString(), DisplayFont, level >= 1000 ? 12 : 15, next ? Color.white : Ink));
            if (next) dot.style.scale = new Scale(Vector3.one * 1.15f);
            return dot;
        }
    }
}
