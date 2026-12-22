using System;
using System.Linq;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The wardrobe (<see cref="Wardrobe"/>), opened from the collection: a card for each accessory, and
    /// one for wearing nothing, two to a row. Each shows the first color's cat wearing it, its name and
    /// one button: its price in coins, Wear once bought, or Worn. Buying puts it on at once. The season
    /// festivals' accessories show once won, or while their festival is on, as its prizes.
    /// </summary>
    public sealed class WardrobeScreen : MetaScreen
    {
        private static readonly Color[] Lavender = { Lavender1, Lavender2, Lavender3 };
        private static readonly Color[] Grey = { Hex(0x9aa3c0), Hex(0x7d84a3), Hex(0x5a6180) };

        private readonly Profile profile;
        private readonly FaceSprites faces;
        private readonly Action<string> toast;
        private ScrollView body;

        public WardrobeScreen(Profile profile, FaceSprites faces, Action<string> toast)
        {
            this.profile = profile;
            this.faces = faces;
            this.toast = toast;
        }

        /// <summary>Raised after the cats' accessory changed; true when it was just bought.</summary>
        public event Action<bool> Changed;

        protected override VisualElement Build()
        {
            var root = ScreenKit.Panel(Texts.WardrobeTitle, Close, out var subtitle, out body);
            subtitle.text = Texts.WardrobeSubtitle;
            return root;
        }

        protected override void Refresh()
        {
            body.Clear();
            var grid = new VisualElement();
            grid.style.flexDirection = FlexDirection.Row;
            grid.style.flexWrap = Wrap.Wrap;
            grid.style.justifyContent = Justify.SpaceBetween;
            var breed = profile.Collection.EquippedOn(Collection.AllCoats[0]);
            grid.Add(Card(Accessory.None, breed));
            foreach (var accessory in Wardrobe.ForSale) grid.Add(Card(accessory, breed));
            var fest = profile.Festival;
            fest.Roll(profile.Now);
            foreach (var accessory in Wardrobe.Won)
                if (profile.Wardrobe.Owns(accessory) || fest.On && Festivals.Of(accessory) == fest.Fest) grid.Add(Card(accessory, breed));
            body.Add(grid);
        }

        // Buys an accessory when the coins are there, or puts on one already bought.
        private void Pick(Accessory accessory)
        {
            var wardrobe = profile.Wardrobe;
            if (wardrobe.Worn == accessory) return;
            var bought = !wardrobe.Owns(accessory);
            if (bought && Wardrobe.Won.Contains(accessory))
            {
                toast(Texts.FestHow(Festivals.Of(accessory) ?? Fest.Winter));
                return;
            }
            if (bought && !wardrobe.Buy(accessory, profile.Wallet))
            {
                toast(Texts.AccessoryShort(Wardrobe.Price(accessory) - profile.Wallet.Coins));
                return;
            }
            if (!bought) wardrobe.Wear(accessory);
            toast(Texts.AccessoryOn(accessory));
            Changed?.Invoke(bought);
            Refresh();
        }

        // A card: the cat wearing the accessory, its name, and its price, Wear or Worn.
        private VisualElement Card(Accessory accessory, string breed)
        {
            var wardrobe = profile.Wardrobe;
            var (worn, owned) = (wardrobe.Worn == accessory, wardrobe.Owns(accessory));
            var card = Pill(new VisualElement(), worn ? Gold : Lavender, 16, 4);
            card.style.width = Length.Percent(48.5f);
            card.style.marginBottom = 12;
            card.style.paddingTop = card.style.paddingBottom = 10;
            card.style.alignItems = Align.Center;
            var face = new VisualElement { pickingMode = PickingMode.Ignore };
            face.style.width = face.style.height = 88;
            face.style.backgroundImage = new StyleBackground(faces.Of(breed, Mood.Happy, accessory).texture);
            card.Add(face);
            var name = Text(Texts.AccessoryName(accessory), DisplayFont, 17, Ink);
            name.style.whiteSpace = WhiteSpace.Normal;
            name.style.marginTop = 4;
            name.style.marginBottom = 6;
            card.Add(name);
            var prize = !owned && Wardrobe.Won.Contains(accessory);
            var button = Pill(Button(worn ? null : () => Pick(accessory)), worn || prize ? Grey : owned ? Green : Purple, 12, 4);
            button.style.flexDirection = FlexDirection.Row;
            button.style.height = 40;
            button.style.minWidth = 104;
            button.style.paddingLeft = button.style.paddingRight = 10;
            var tag = Texts.FestPrizeTag(Festivals.Of(accessory) ?? Fest.Winter);
            if (worn || owned || prize) button.Add(Text(worn ? Texts.Worn : owned ? Texts.Wear : tag, DisplayFont, prize ? 13 : 16));
            else
            {
                button.Add(Icon(HudIcon.Coin, 18));
                var price = Text(Wardrobe.Price(accessory).ToString(), DisplayFont, 16);
                price.style.marginLeft = 4;
                button.Add(price);
            }
            Speech.Name(button, () => Texts.AccessoryName(accessory) + ", " + (worn ? Texts.Worn : owned ? Texts.Wear
                : prize ? tag : Texts.Coins(Wardrobe.Price(accessory))));
            card.Add(button);
            return card;
        }
    }
}
