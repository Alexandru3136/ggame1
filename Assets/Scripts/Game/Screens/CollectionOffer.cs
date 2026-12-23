using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The row on top of the collection for a cat not owned yet: its face, its name, its rarity and a button
    /// with its fixed price (<see cref="Breeds.Price"/>), so the player sees exactly what the coins buy.
    /// </summary>
    internal sealed class CollectionOffer
    {
        public readonly VisualElement Root;
        private readonly VisualElement portrait;
        private readonly Label name, from, have, price;
        private string shown;

        public CollectionOffer(Action buy)
        {
            Root = new VisualElement();
            Root.style.flexDirection = FlexDirection.Row;
            Root.style.alignItems = Align.Center;
            Root.style.backgroundColor = new Color(1, 1, 1, .2f);
            Root.style.paddingLeft = Root.style.paddingRight = 10;
            Root.style.paddingTop = Root.style.paddingBottom = 8;
            Root.style.marginBottom = 6;
            Radius(Root, 14);
            portrait = new VisualElement { pickingMode = PickingMode.Ignore };
            portrait.style.width = portrait.style.height = 64;
            portrait.style.flexShrink = 0;
            Root.Add(portrait);
            var words = new VisualElement();
            words.style.marginLeft = 10;
            words.style.flexGrow = words.style.flexShrink = 1;
            words.style.flexBasis = 0;
            words.Add(name = Line(BodyFont, 16));
            words.Add(from = Line(BodyBoldFont, 12));
            words.Add(have = Line(BodyBoldFont, 12));
            Root.Add(words);
            var button = Pill(Button(buy), Purple, 12, 4);
            button.style.flexDirection = FlexDirection.Row;
            button.style.flexShrink = 0;
            button.style.height = 44;
            button.style.marginLeft = 8;
            button.style.paddingLeft = button.style.paddingRight = 12;
            button.Add(Icon(HudIcon.Coin, 18));
            price = Text("", DisplayFont, 16);
            price.style.marginLeft = 4;
            button.Add(price);
            Root.Add(Speech.Name(button, () => shown == null ? "" : Texts.BreedName(shown) + ", " + Texts.Coins(Price(shown))));
        }

        /// <summary>Offers the cat <paramref name="breedId"/> to a player with <paramref name="coins"/>; null hides the row.</summary>
        public void Show(string breedId, Texture2D picture, int coins)
        {
            shown = breedId;
            Root.style.display = breedId == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (breedId == null) return;
            portrait.style.backgroundImage = picture != null ? new StyleBackground(picture) : new StyleBackground();
            name.text = Texts.BreedName(breedId);
            from.text = Texts.CatForSale(Breeds.Get(breedId).Rarity);
            have.text = Texts.YouHave(coins);
            price.text = Texts.Number(Price(breedId));
        }

        private static int Price(string breedId) => Breeds.Price(Breeds.Get(breedId).Rarity);

        private static Label Line(Font font, float size)
        {
            var line = Text("", font, size);
            line.style.whiteSpace = WhiteSpace.Normal;
            line.style.unityTextAlign = TextAnchor.MiddleLeft;
            return line;
        }
    }
}
