using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// A lesson on a HUD button (<see cref="HudTips"/>): an arrow under it, bobbing up at it, and one line,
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

        /// <summary>
        /// Points at <paramref name="button"/> with <paramref name="text"/> under the arrow, and not above
        /// <paramref name="below"/> (the booster row's bottom), or hides when the button is null.
        /// </summary>
        public void Show(VisualElement button, string text, float below, float dt)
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
            line.style.top = Mathf.Max(at.yMax, below) + 52;
            line.text = text;
        }
    }
}
