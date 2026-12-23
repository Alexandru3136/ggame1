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
    /// The collection, as in the mockup: every breed grouped by rarity, four to a row. Tapping an
    /// owned cat opens a chooser with the five ball colors; dots on a cat show the colors it is on.
    /// Breeds not owned yet show as dark silhouettes with a price in coins; tapping one shows its face and
    /// name and offers it (<see cref="CollectionOffer"/>). Capsules bring them too.
    /// A button on top goes to the wardrobe.
    /// </summary>
    public sealed class CollectionScreen : MetaScreen
    {
        private const float CellWidth = 77, Gap = 8;
        private static readonly Color Worn = Hex(0xffd23f); // The ring of a cat that is on some balls.

        private readonly Profile profile;
        private readonly Collection collection;
        private readonly PortraitStudio portraits;
        private readonly Action<string> toast;
        private readonly Dictionary<string, CollectionCell> cells = new Dictionary<string, CollectionCell>();
        private readonly List<(Coat Coat, VisualElement Swatch)> swatches = new List<(Coat, VisualElement)>();
        private Label subtitle, pickName;
        private VisualElement chooser, pickPortrait;
        private CollectionOffer offer;
        private ScrollView body;
        private string picking;

        public CollectionScreen(Profile profile, PortraitStudio portraits, Action<string> toast)
        {
            this.profile = profile;
            collection = profile.Collection;
            this.portraits = portraits;
            this.toast = toast;
            portraits.Ready += () =>
            {
                if (IsOpen) Refresh();
            };
        }

        /// <summary>Raised after a breed was put on a color.</summary>
        public event Action Equipped;

        /// <summary>Raised after a breed was bought with coins.</summary>
        public event Action<Breed> Bought;

        /// <summary>Raised as the screen closes for the wardrobe.</summary>
        public event Action OpenWardrobe;

        protected override VisualElement Build()
        {
            var root = ScreenKit.Panel(Texts.MyCollection, Close, out subtitle, out body);
            var wardrobe = ScreenKit.BigButton(Purple, () =>
            {
                Close();
                OpenWardrobe?.Invoke();
            }, 44);
            wardrobe.style.marginBottom = 10;
            wardrobe.Add(Text(Texts.AccessoriesButton, DisplayFont, 18));
            body.Add(wardrobe);
            body.Add(Chooser());
            offer = new CollectionOffer(Buy);
            body.Add(offer.Root);
            foreach (Rarity rarity in Enum.GetValues(typeof(Rarity)))
            {
                var tag = ScreenKit.RarityTag(rarity, 12);
                tag.style.alignSelf = Align.FlexStart;
                tag.style.marginTop = 8;
                tag.style.marginBottom = 8;
                body.Add(tag);
                var grid = new VisualElement();
                grid.style.flexDirection = FlexDirection.Row;
                grid.style.flexWrap = Wrap.Wrap;
                var breeds = Breeds.OfRarity(rarity).ToList();
                for (var i = 0; i < breeds.Count; i++)
                {
                    var id = breeds[i].Id;
                    var cell = new CollectionCell(CellWidth, () => Tapped(id));
                    Speech.Name(cell.Root, () => collection.Owns(id) ? Texts.BreedName(id) : Spoken.Join(new[] { Texts.RarityName(Breeds.Get(id).Rarity), Texts.Coins(Price(id)) }));
                    cell.Root.style.marginRight = i % 4 == 3 ? 0 : Gap;
                    cell.Root.style.marginBottom = Gap;
                    cells[id] = cell;
                    grid.Add(cell.Root);
                }
                body.Add(grid);
            }
            return root;
        }

        protected override void Refresh()
        {
            subtitle.text = Texts.CollectionSubtitle(collection.Owned.Count, Breeds.All.Count);
            foreach (var pair in cells)
            {
                var on = Collection.AllCoats.Where(c => collection.EquippedOn(c) == pair.Key).Select(Palette.Of);
                var owned = collection.Owns(pair.Key);
                pair.Value.Show(portraits.Of(pair.Key), owned ? Texts.BreedName(pair.Key) : Texts.Number(Price(pair.Key)), owned, on,
                    picking == pair.Key ? Color.white : on.Any() ? Worn : Color.clear);
            }
            var selling = picking != null && !collection.Owns(picking);
            offer.Show(selling ? picking : null, selling ? portraits.Of(picking) : null, profile.Wallet.Coins);
            chooser.style.display = picking == null || selling ? DisplayStyle.None : DisplayStyle.Flex;
            if (picking == null || selling) return;
            pickPortrait.style.backgroundImage = new StyleBackground(portraits.Of(picking));
            pickName.text = Texts.BreedName(picking);
            foreach (var (coat, swatch) in swatches)
            {
                var chosen = collection.EquippedOn(coat) == picking;
                swatch.style.borderTopWidth = swatch.style.borderBottomWidth = swatch.style.borderLeftWidth = swatch.style.borderRightWidth = chosen ? 3 : 0;
            }
        }

        private void Tapped(string id)
        {
            picking = picking == id ? null : id;
            if (picking != null && !collection.Owns(id)) body.scrollOffset = Vector2.zero; // The offer is at the top.
            Refresh();
        }

        // Buys the cat on offer; it stays picked, so the row then asks which balls it goes on.
        private void Buy()
        {
            if (picking == null || collection.Owns(picking)) return;
            if (!collection.Buy(picking, profile.Wallet))
            {
                toast(Texts.AccessoryShort(Price(picking) - profile.Wallet.Coins));
                return;
            }
            toast(Texts.CatJoined(picking));
            Bought?.Invoke(Breeds.Get(picking));
            Refresh();
        }

        private static int Price(string id) => Breeds.Price(Breeds.Get(id).Rarity);

        private void Put(Coat coat)
        {
            if (picking == null || !collection.Equip(coat, picking)) return;
            toast(Texts.NowOnBalls(picking, coat));
            picking = null;
            Equipped?.Invoke();
            Refresh();
        }

        // The row that asks which balls the picked cat goes on: its portrait, its name and five swatches.
        private VisualElement Chooser()
        {
            swatches.Clear();
            chooser = new VisualElement();
            chooser.style.flexDirection = FlexDirection.Row;
            chooser.style.alignItems = Align.Center;
            chooser.style.backgroundColor = new Color(1, 1, 1, .2f);
            chooser.style.paddingLeft = chooser.style.paddingRight = 10;
            chooser.style.paddingTop = chooser.style.paddingBottom = 8;
            chooser.style.marginBottom = 6;
            Radius(chooser, 14);
            pickPortrait = new VisualElement { pickingMode = PickingMode.Ignore };
            pickPortrait.style.width = pickPortrait.style.height = 64;
            pickPortrait.style.flexShrink = 0;
            chooser.Add(pickPortrait);
            var words = new VisualElement();
            words.style.marginLeft = 10;
            pickName = Text("", BodyFont, 16);
            pickName.style.unityTextAlign = TextAnchor.MiddleLeft;
            words.Add(pickName);
            var ask = Text(Texts.WhichBalls, BodyBoldFont, 12);
            ask.style.unityTextAlign = TextAnchor.MiddleLeft;
            words.Add(ask);
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.marginTop = 6;
            foreach (var coat in Collection.AllCoats)
            {
                var swatch = Speech.Name(Button(() => Put(coat)), () => Texts.ColorName(coat));
                swatch.style.width = swatch.style.height = 32;
                swatch.style.marginRight = 8;
                swatch.style.backgroundColor = Palette.Of(coat);
                swatch.style.borderTopColor = swatch.style.borderBottomColor = swatch.style.borderLeftColor = swatch.style.borderRightColor = Color.white;
                Radius(swatch, 16);
                swatches.Add((coat, swatch));
                row.Add(swatch);
            }
            words.Add(row);
            chooser.Add(words);
            chooser.style.display = DisplayStyle.None;
            return chooser;
        }
    }
}
