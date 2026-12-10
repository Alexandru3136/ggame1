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
    /// Breeds not owned yet show as dark silhouettes, so the player sees what capsules can bring.
    /// </summary>
    public sealed class CollectionScreen : MetaScreen
    {
        private const float CellWidth = 77, Gap = 8;
        private static readonly Color Worn = Hex(0xffd23f); // The ring of a cat that is on some balls.

        private readonly Collection collection;
        private readonly PortraitStudio portraits;
        private readonly Action<string> toast;
        private readonly Dictionary<string, CollectionCell> cells = new Dictionary<string, CollectionCell>();
        private readonly List<(Coat Coat, VisualElement Swatch)> swatches = new List<(Coat, VisualElement)>();
        private Label subtitle, pickName;
        private VisualElement chooser, pickPortrait;
        private string picking;

        public CollectionScreen(Collection collection, PortraitStudio portraits, Action<string> toast)
        {
            this.collection = collection;
            this.portraits = portraits;
            this.toast = toast;
            portraits.Ready += () =>
            {
                if (IsOpen) Refresh();
            };
        }

        /// <summary>Raised after a breed was put on a color.</summary>
        public event Action Equipped;

        protected override VisualElement Build()
        {
            var root = ScreenKit.Panel("Colecția mea", Close, out subtitle, out var body);
            body.Add(Chooser());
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
            subtitle.text = $"{collection.Owned.Count} din {Breeds.All.Count} pisici · orice pisică pe orice culoare";
            foreach (var pair in cells)
            {
                var on = Collection.AllCoats.Where(c => collection.EquippedOn(c) == pair.Key).Select(Palette.Of);
                var owned = collection.Owns(pair.Key);
                pair.Value.Show(portraits.Of(pair.Key), owned ? BreedText.Name(pair.Key) : "???", owned, on,
                    picking == pair.Key ? Color.white : on.Any() ? Worn : Color.clear);
            }
            chooser.style.display = picking == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (picking == null) return;
            pickPortrait.style.backgroundImage = new StyleBackground(portraits.Of(picking));
            pickName.text = BreedText.Name(picking);
            foreach (var (coat, swatch) in swatches)
            {
                var chosen = collection.EquippedOn(coat) == picking;
                swatch.style.borderTopWidth = swatch.style.borderBottomWidth = swatch.style.borderLeftWidth = swatch.style.borderRightWidth = chosen ? 3 : 0;
            }
        }

        private void Tapped(string id)
        {
            if (!collection.Owns(id))
            {
                toast($"{BreedText.Rarity(Breeds.Get(id).Rarity)}. O găsești în capsule.");
                return;
            }
            picking = picking == id ? null : id;
            Refresh();
        }

        private void Put(Coat coat)
        {
            if (picking == null || !collection.Equip(coat, picking)) return;
            toast($"{BreedText.Name(picking)} apare acum pe toate bilele {BreedText.Balls(coat)}.");
            picking = null;
            Equipped?.Invoke();
            Refresh();
        }

        // The row that asks which balls the picked cat goes on: its portrait, its name and five swatches.
        private VisualElement Chooser()
        {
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
            var ask = Text("Pe ce bile o pui?", BodyBoldFont, 12);
            ask.style.unityTextAlign = TextAnchor.MiddleLeft;
            words.Add(ask);
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.marginTop = 6;
            foreach (var coat in Collection.AllCoats)
            {
                var swatch = Button(() => Put(coat));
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
