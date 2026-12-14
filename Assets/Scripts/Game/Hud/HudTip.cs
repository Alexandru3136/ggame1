using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// A booster's lesson: an arrow under its button, bobbing up at it, and one line on what it does,
    /// centred under the booster row. Taps go through it to the board.
    /// </summary>
    internal sealed class HudTip
    {
        private const float Bob = 5, BobSpeed = 6;

        public readonly VisualElement Root = new VisualElement { pickingMode = PickingMode.Ignore };
        private readonly VisualElement arrow = ScreenHost.Arrow(true);
        private readonly Label line;
        private float time;

        public HudTip()
        {
            Place(Root, 0, 0, 0, 0);
            arrow.style.position = Position.Absolute;
            Root.Add(arrow);
            line = Text("", BodyFont, 13);
            line.style.position = Position.Absolute;
            line.style.alignSelf = Align.Center;
            line.style.whiteSpace = WhiteSpace.Normal;
            line.style.maxWidth = 320;
            line.style.backgroundColor = Hex(0x141246, .92f);
            line.style.paddingLeft = line.style.paddingRight = 14;
            line.style.paddingTop = line.style.paddingBottom = 7;
            Radius(line, 12);
            Root.Add(line);
            Root.style.alignItems = Align.Center;
            Root.style.display = DisplayStyle.None;
        }

        /// <summary>Points at <paramref name="button"/> with the lesson of <paramref name="booster"/>, or hides when the button is null.</summary>
        public void Show(VisualElement button, Booster booster, float dt)
        {
            var at = button?.worldBound ?? default;
            var shown = button != null && !float.IsNaN(at.yMax) && at.width > 0;
            Root.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (!shown)
            {
                time = 0;
                return;
            }
            time += dt;
            var bob = Bob * (.5f + .5f * Mathf.Sin(time * BobSpeed));
            arrow.style.left = at.center.x - 20;
            arrow.style.top = at.yMax + 6 + bob;
            line.style.top = at.yMax + 52;
            line.text = Lesson(booster);
        }

        private static string Lesson(Booster booster)
        {
            switch (booster)
            {
                case Booster.AddSlots: return "Banda e aproape plină: adaugă locuri pe ea. Prima dată e gratis!";
                case Booster.Magnet: return "Magnetul trage în coșuri pisicile de pe bandă. Prima dată e gratis!";
                default: return "Amestecă coșurile și aduce în față culorile de pe bandă. Prima dată e gratis!";
            }
        }
    }
}
