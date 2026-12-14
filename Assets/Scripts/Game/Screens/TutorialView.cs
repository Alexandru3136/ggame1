using System;
using CatConveyor.Core;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The card that explains a crate kind (hidden or sleepy), low on the screen so the crate it is about
    /// stays in sight under its arrow, or the loss rule of a full belt, high so the belt stays in sight,
    /// with the booster that adds room. It closes with "Got it" (<see cref="Texts.GotIt"/>).
    /// </summary>
    public sealed class TutorialView : MetaScreen
    {
        private readonly Tutorial tutorial;
        private readonly Action understood;

        public TutorialView(Tutorial tutorial, Action understood)
        {
            this.tutorial = tutorial;
            this.understood = understood;
        }

        protected override VisualElement Build()
        {
            var belt = tutorial == Tutorial.FullBelt;
            var root = ScreenKit.Card(Texts.TutorialTitle(tutorial), out var body, low: !belt);
            if (belt)
            {
                root.style.justifyContent = Justify.FlexStart;
                root.style.paddingTop = 70 + UiPanel.SafeTop();
            }
            body.Add(ScreenKit.Paragraph(Texts.TutorialBody(tutorial)));
            if (belt) body.Add(BoosterLine());
            var ok = ScreenKit.BigButton(Green, Back);
            ok.Add(HudStyle.Text(Texts.GotIt, DisplayFont, 21));
            body.Add(ok);
            return root;
        }

        public override void Back()
        {
            understood();
            Close();
        }

        // The add-slots booster as it looks in the HUD, and what it does.
        private static VisualElement BoosterLine()
        {
            var line = new VisualElement();
            line.style.flexDirection = FlexDirection.Row;
            line.style.alignItems = Align.Center;
            line.style.marginBottom = 14;
            var button = Pill(new VisualElement(), Green, 12, 4);
            button.style.width = button.style.height = 44;
            button.style.alignItems = Align.Center;
            button.style.justifyContent = Justify.Center;
            button.Add(Icon(HudIcon.Slots, 28));
            line.Add(button);
            var says = ScreenKit.Paragraph(Texts.AddSlotsButtonSays);
            says.style.marginBottom = 0;
            says.style.marginLeft = 12;
            says.style.flexShrink = 1;
            line.Add(says);
            return line;
        }
    }
}
