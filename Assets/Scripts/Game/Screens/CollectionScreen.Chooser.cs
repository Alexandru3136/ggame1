using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    public sealed partial class CollectionScreen
    {
        // The row that asks which balls the picked cat goes on: its portrait, its name and nine swatches in two rows.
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
            words.style.flexShrink = 1;
            pickName = Text("", BodyFont, 16);
            pickName.style.unityTextAlign = TextAnchor.MiddleLeft;
            words.Add(pickName);
            var ask = Text(Texts.WhichBalls, BodyBoldFont, 12);
            ask.style.unityTextAlign = TextAnchor.MiddleLeft;
            words.Add(ask);
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.flexWrap = Wrap.Wrap;
            foreach (var coat in Collection.AllCoats)
            {
                var swatch = Speech.Name(Button(() => Put(coat)), () => Texts.ColorName(coat));
                swatch.style.width = swatch.style.height = 32;
                swatch.style.marginRight = 8;
                swatch.style.marginTop = 6;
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
