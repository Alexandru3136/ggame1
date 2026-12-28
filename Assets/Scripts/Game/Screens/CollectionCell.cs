using System;
using System.Collections.Generic;
using System.Linq;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// One cat in the collection grid: its portrait (a dark silhouette while not owned), its name
    /// or, while not owned, its price in coins, dots for the ball colors it is on, and a ring for the cat being placed or worn.
    /// </summary>
    internal sealed class CollectionCell
    {
        public readonly Button Root;
        private readonly VisualElement portrait, dots, price;
        private readonly Label name, coins;

        public CollectionCell(float width, Action tapped)
        {
            Root = Button(tapped);
            Root.style.width = width;
            Root.style.paddingTop = 1;
            Root.style.paddingBottom = 6;
            Root.style.justifyContent = Justify.FlexStart;
            Root.style.backgroundColor = new Color(1, 1, 1, .16f);
            Radius(Root, 14);
            portrait = new VisualElement { pickingMode = PickingMode.Ignore };
            portrait.style.width = portrait.style.height = 62;
            Root.Add(portrait);
            name = Text("", BodyFont, 11);
            name.style.whiteSpace = WhiteSpace.Normal;
            name.style.alignSelf = Align.Stretch; // The full cell's width, so names break between words.
            name.style.unityTextAlign = TextAnchor.MiddleCenter;
            name.style.height = 26;
            name.style.paddingLeft = name.style.paddingRight = 2;
            Root.Add(name);
            price = new VisualElement { pickingMode = PickingMode.Ignore };
            price.style.flexDirection = FlexDirection.Row;
            price.style.alignItems = Align.Center;
            price.style.height = 26;
            price.Add(Icon(HudIcon.Coin, 14));
            coins = Text("", BodyFont, 12);
            coins.style.marginLeft = 3;
            price.Add(coins);
            Root.Add(price);
            dots = new VisualElement { pickingMode = PickingMode.Ignore };
            Place(dots, null, 4, 4);
            dots.style.flexDirection = FlexDirection.RowReverse;
            dots.style.flexWrap = Wrap.Wrap;
            dots.style.width = 61; // Five a row: a cat may be on all nine colors.
            Root.Add(dots);
        }

        /// <summary>Shows the cat, with <paramref name="text"/> as its name or, while not owned, its price; <paramref name="on"/> are the colors it is on; a clear <paramref name="ring"/> draws none.</summary>
        public void Show(Texture2D picture, string text, bool owned, IEnumerable<Color> on, Color ring)
        {
            portrait.style.backgroundImage = picture != null ? new StyleBackground(picture) : new StyleBackground();
            portrait.style.unityBackgroundImageTintColor = owned ? Color.white : new Color(0, 0, 0, .35f);
            (owned ? name : coins).text = text;
            name.style.display = owned ? DisplayStyle.Flex : DisplayStyle.None;
            price.style.display = owned ? DisplayStyle.None : DisplayStyle.Flex;
            dots.Clear();
            foreach (var color in on.Reverse()) // Laid from the right corner.
            {
                var dot = new VisualElement { pickingMode = PickingMode.Ignore };
                dot.style.width = dot.style.height = 10;
                dot.style.marginLeft = dot.style.marginBottom = 2;
                dot.style.backgroundColor = color;
                dot.style.borderTopWidth = dot.style.borderBottomWidth = dot.style.borderLeftWidth = dot.style.borderRightWidth = 1.5f;
                dot.style.borderTopColor = dot.style.borderBottomColor = dot.style.borderLeftColor = dot.style.borderRightColor = Color.white;
                Radius(dot, 5);
                dots.Add(dot);
            }
            var s = Root.style;
            s.borderTopWidth = s.borderLeftWidth = s.borderRightWidth = s.borderBottomWidth = 3; // Always there, so a ring moves nothing.
            s.borderTopColor = s.borderLeftColor = s.borderRightColor = ring;
            s.borderBottomColor = ring.a > 0 ? ring : new Color(0, 0, 0, .15f);
        }
    }
}
