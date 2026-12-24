using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// A green booster button with a cream ring and its icon. The corner badge shows "GRATIS" until the
    /// booster's first use, which is free, then how many are held, else the price in coins, or "AD" when
    /// the coins are short and a rewarded ad pays instead.
    /// </summary>
    internal sealed class HudBooster
    {
        public readonly VisualElement Root;
        public readonly Booster Booster;
        private readonly Button button;
        private readonly VisualElement badge;
        private readonly Label badgeText;
        private bool? enabled;
        private string lastBadge;

        public HudBooster(Booster booster, HudIcon icon, Action<HudBooster> clicked)
        {
            Booster = booster;
            Root = new VisualElement();
            Root.style.width = 68;
            Root.style.height = 68;
            Root.style.backgroundColor = Hex(0xfff3cf);
            Root.style.paddingLeft = Root.style.paddingRight = Root.style.paddingTop = Root.style.paddingBottom = 3;
            Radius(Root, 19);
            button = Pill(Button(() => clicked(this)), Green, 16, 6);
            button.style.flexGrow = 1;
            button.Add(Icon(icon, 34));
            Speech.Name(button, () => Spoken.Join(new[] { Texts.BoosterName(Booster), lastBadge }));
            Root.Add(button);
            badge = Speech.Hide(new VisualElement { pickingMode = PickingMode.Ignore }); // Read with the button.
            Place(badge, right: -8, bottom: -8);
            badge.style.height = 28;
            badge.style.minWidth = 28;
            badge.style.paddingLeft = badge.style.paddingRight = 4;
            badge.style.justifyContent = Justify.Center;
            badgeText = Text("AD", BodyFont, 11);
            badge.Add(badgeText);
            Root.Add(badge);
        }

        /// <summary>Greys the button out while it would do nothing or cannot be paid for; "GRATIS" while its first use is <paramref name="free"/>.</summary>
        public void Show(bool canUse, bool free, int held, bool coins, int cost)
        {
            if (enabled != canUse)
            {
                enabled = canUse;
                button.SetEnabled(canUse);
                Root.style.opacity = canUse ? 1 : .45f;
            }
            var text = free ? Texts.FreeBadge : held > 0 ? $"×{held}" : coins ? cost.ToString() : Texts.AdBadge;
            if (lastBadge == text) return;
            lastBadge = text;
            Pill(badge, free ? Pink : held > 0 ? Sky : coins ? Gold : Orange, 14, 0);
            badge.style.borderTopWidth = badge.style.borderBottomWidth = badge.style.borderLeftWidth = badge.style.borderRightWidth = 3;
            badge.style.borderTopColor = badge.style.borderBottomColor = badge.style.borderLeftColor = badge.style.borderRightColor = Color.white;
            badgeText.text = text;
            badgeText.style.color = !free && held == 0 && coins ? Ink : Color.white;
        }
    }
}
