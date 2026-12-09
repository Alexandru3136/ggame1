using System;
using CatConveyor.Core;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The HUD's top row, as in the mockup: the purple settings button, the level pill with the
    /// difficulty tag under it, and the coins pill with its gold "+" (and the coins the level holds
    /// until the win, under it).
    /// </summary>
    internal sealed class HudTopBar
    {
        private static readonly UnityEngine.Color[] Lavender = { Lavender1, Lavender2, Lavender3 };

        public readonly VisualElement Root;
        private readonly VisualElement tierTag;
        private readonly Label levelText, coinsText, pendingText, tierText;
        private string lastLevel, lastCoins, lastPending;
        private LevelTier? lastTier;

        public HudTopBar(float top, Action openSettings)
        {
            Root = Row(FlexDirection.Row);
            Place(Root, 12, top, 12);
            Root.style.alignItems = Align.FlexStart;
            var settings = Pill(Button(openSettings), Purple, 12, 4);
            settings.style.width = settings.style.height = 44;
            settings.Add(Icon(HudIcon.Gear, 26));
            Root.Add(settings);
            var middle = Row(FlexDirection.Column);
            middle.style.flexGrow = 1;
            middle.style.alignItems = Align.Center;
            var levelPill = Pill(Row(FlexDirection.Row), Lavender, 12, 3);
            levelPill.style.paddingLeft = levelPill.style.paddingRight = 18;
            levelPill.style.marginTop = 6;
            levelText = Text("", DisplayFont, 20, Ink);
            levelPill.Add(levelText);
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
            pill.Add(Icon(HudIcon.Coin, 22));
            coinsText = Text("", DisplayFont, 20, Ink);
            coinsText.style.marginLeft = coinsText.style.marginRight = 6;
            pill.Add(coinsText);
            var plus = Pill(Row(FlexDirection.Row), Gold, 9, 3);
            plus.style.width = plus.style.height = 30;
            plus.style.justifyContent = Justify.Center;
            plus.Add(Text("+", DisplayFont, 26));
            pill.Add(plus);
            coins.Add(pill);
            pendingText = Text("", BodyFont, 12);
            pendingText.style.marginTop = 2;
            coins.Add(pendingText);
            Root.Add(coins);
        }

        public void Refresh(int level, LevelTier tier, int coins, int pending)
        {
            Set(levelText, ref lastLevel, $"Nivel {level}");
            Set(coinsText, ref lastCoins, coins.ToString());
            Set(pendingText, ref lastPending, pending > 0 ? $"+{pending} la final" : "");
            if (lastTier == tier) return;
            lastTier = tier;
            var tagged = tier == LevelTier.Hard || tier == LevelTier.SuperHard; // Normal and Relief levels have no tag.
            tierTag.style.display = tagged ? DisplayStyle.Flex : DisplayStyle.None;
            tierText.text = tier == LevelTier.SuperHard ? "Super greu" : "Greu";
            Pill(tierTag, tier == LevelTier.SuperHard ? Violet : Red, 9, 3);
        }

        /// <summary>Sets a label's text only when it changed, so an unchanged frame relayouts nothing.</summary>
        public static void Set(Label label, ref string last, string text)
        {
            if (last == text) return;
            last = text;
            label.text = text;
        }

        private static VisualElement Row(FlexDirection direction)
        {
            var element = new VisualElement { pickingMode = PickingMode.Ignore };
            element.style.flexDirection = direction;
            return element;
        }
    }
}
