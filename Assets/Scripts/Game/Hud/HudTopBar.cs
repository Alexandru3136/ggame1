using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The HUD's top row, as in the mockup: the purple settings button (and the daily missions' under
    /// it, from the level they open on, with a red dot while a reward waits), the level pill with the
    /// difficulty tag under it, which opens the cat road (a red dot while a chapter prize waits), and the coins pill with its gold "+", which opens the store (and the
    /// coins the level holds until the win, under it).
    /// </summary>
    internal sealed class HudTopBar
    {
        private static readonly Color[] Lavender = { Lavender1, Lavender2, Lavender3 };

        public readonly VisualElement Root;
        /// <summary>The coin on the coins pill, where won coins fly to.</summary>
        public readonly VisualElement CoinIcon;
        /// <summary>The "+" that opens the store.</summary>
        public readonly VisualElement Store;
        /// <summary>The button that opens the daily missions.</summary>
        public readonly VisualElement Missions;
        /// <summary>The level pill, which opens the cat road.</summary>
        public readonly VisualElement Road;
        private readonly VisualElement missionsDot, roadDot;
        private readonly VisualElement tierTag;
        private readonly Label levelText, coinsText, pendingText, tierText;
        private string lastLevel, lastCoins, lastPending, lastTierText;
        private LevelTier? lastTier;
        /// <summary>Something shows under the top row: the missions' button or the difficulty tag.</summary>
        public bool Tall { get; private set; }
        private int held, heldTotal; // Won coins still flying to the pill, not counted on it yet.

        public HudTopBar(float top, Action openSettings, Action openStore, Action openMissions, Action openRoad)
        {
            Root = Row(FlexDirection.Row);
            Place(Root, 12, null, 12);
            UiPanel.BelowNotch(Root, top);
            Root.style.alignItems = Align.FlexStart;
            var settings = Pill(Button(openSettings), Purple, 12, 4);
            settings.style.width = settings.style.height = 44;
            settings.Add(Icon(HudIcon.Gear, 26));
            Speech.Name(settings, () => Texts.Settings);
            var left = Row(FlexDirection.Column);
            left.Add(settings);
            Missions = Pill(Button(openMissions), Purple, 12, 4);
            Missions.style.width = Missions.style.height = 44;
            Missions.style.marginTop = 8;
            Missions.Add(Icon(HudIcon.Missions, 28));
            Speech.Name(Missions, () => Texts.MissionsTitle);
            Missions.Add(missionsDot = Dot());
            left.Add(Missions);
            Root.Add(left);
            var middle = Row(FlexDirection.Column);
            middle.style.flexGrow = 1;
            middle.style.alignItems = Align.Center;
            var levelPill = Road = Pill(Button(openRoad), Lavender, 12, 3);
            levelPill.style.flexDirection = FlexDirection.Row;
            levelPill.style.paddingLeft = levelPill.style.paddingRight = 18;
            levelPill.style.marginTop = 6;
            levelText = Text("", DisplayFont, 20, Ink);
            levelPill.Add(levelText);
            levelPill.Add(roadDot = Dot());
            Speech.Name(levelPill, () => levelText.text + ", " + Texts.RoadTitle);
            middle.Add(levelPill);
            tierTag = Row(FlexDirection.Row);
            tierTag.style.marginTop = 6;
            tierTag.style.paddingLeft = tierTag.style.paddingRight = 16;
            tierText = Text("", DisplayFont, 15);
            tierTag.Add(tierText);
            middle.Add(tierTag);
            Root.Add(middle);
            var coins = Row(FlexDirection.Column);
            coins.style.alignItems = Align.FlexEnd;
            var pill = Pill(Row(FlexDirection.Row), Lavender, 12, 3);
            pill.style.alignItems = Align.Center;
            pill.style.marginTop = 4;
            pill.style.paddingLeft = 7;
            pill.style.paddingRight = pill.style.paddingTop = pill.style.paddingBottom = 3;
            CoinIcon = Icon(HudIcon.Coin, 22);
            pill.Add(CoinIcon);
            coinsText = Text("", DisplayFont, 20, Ink);
            coinsText.style.marginLeft = coinsText.style.marginRight = 6;
            pill.Add(coinsText);
            var plus = Pill(Button(openStore), Gold, 9, 3);
            plus.style.width = plus.style.height = 30;
            plus.style.justifyContent = Justify.Center;
            plus.Add(Text("+", DisplayFont, 26));
            Speech.Name(plus, () => Texts.StoreTitle);
            pill.Add(Store = plus);
            coins.Add(pill);
            pendingText = Text("", BodyFont, 14, grows: false);
            pendingText.style.marginTop = 2;
            coins.Add(pendingText);
            Root.Add(coins);
        }

        public void Refresh(int level, LevelTier tier, int coins, int pending, bool missions, bool reward, bool chapterPrize)
        {
            roadDot.style.display = chapterPrize ? DisplayStyle.Flex : DisplayStyle.None;
            Missions.style.display = missions ? DisplayStyle.Flex : DisplayStyle.None;
            Tall = missions || tier == LevelTier.Hard || tier == LevelTier.SuperHard;
            missionsDot.style.display = reward ? DisplayStyle.Flex : DisplayStyle.None;
            Set(levelText, ref lastLevel, Texts.Level(level));
            Set(coinsText, ref lastCoins, (coins - held).ToString());
            Set(pendingText, ref lastPending, pending > 0 ? Texts.PendingCoins(pending) : "");
            Set(tierText, ref lastTierText, Texts.Tier(tier)); // Each frame, for a language changed in Settings.
            if (lastTier == tier) return;
            lastTier = tier;
            var tagged = tier == LevelTier.Hard || tier == LevelTier.SuperHard; // Normal and Relief levels have no tag.
            tierTag.style.display = tagged ? DisplayStyle.Flex : DisplayStyle.None;
            Pill(tierTag, tier == LevelTier.SuperHard ? Violet : Red, 9, 3);
        }

        /// <summary>Holds <paramref name="coins"/> back from the pill until <see cref="Landed"/> counts them in.</summary>
        public void Hold(int coins) => held = heldTotal = coins;

        /// <summary>Counts <paramref name="paid"/> of the held coins in, and bumps the coin.</summary>
        public void Landed(int paid)
        {
            held = heldTotal - paid;
            CoinIcon.style.scale = new Scale(Vector3.one * 1.3f);
            CoinIcon.schedule.Execute(() => CoinIcon.style.scale = new Scale(Vector3.one)).ExecuteLater(90);
        }

        /// <summary>Sets a label's text only when it changed, so an unchanged frame relayouts nothing.</summary>
        public static void Set(Label label, ref string last, string text)
        {
            if (last == text) return;
            last = text;
            label.text = text;
        }

        // The red dot on a button's corner: a reward waits behind it.
        internal static VisualElement Dot()
        {
            var dot = new VisualElement { pickingMode = PickingMode.Ignore };
            dot.style.position = Position.Absolute;
            dot.style.right = dot.style.top = -3;
            dot.style.width = dot.style.height = 14;
            return Pill(dot, Red, 7, 0);
        }

        private static VisualElement Row(FlexDirection direction)
        {
            var element = new VisualElement { pickingMode = PickingMode.Ignore };
            element.style.flexDirection = direction;
            return element;
        }
    }
}
