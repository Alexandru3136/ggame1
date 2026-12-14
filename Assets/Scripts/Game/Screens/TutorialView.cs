using System;
using CatConveyor.Core;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The card that explains a crate kind (hidden or sleepy), low on the screen so the crate it is about
    /// stays in sight under its arrow, or the loss rule of a full belt, high so the belt stays in sight,
    /// with the booster that adds room. It closes with "Am înțeles".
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
            var root = ScreenKit.Card(Title(tutorial), out var body, low: !belt);
            if (belt)
            {
                root.style.justifyContent = Justify.FlexStart;
                root.style.paddingTop = 70 + UiPanel.SafeTop();
            }
            body.Add(ScreenKit.Paragraph(Text(tutorial)));
            if (belt) body.Add(BoosterLine());
            var ok = ScreenKit.BigButton(Green, Back);
            ok.Add(HudStyle.Text("Am înțeles", DisplayFont, 21));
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
            var says = ScreenKit.Paragraph("Butonul ăsta adaugă locuri pe bandă.");
            says.style.marginBottom = 0;
            says.style.marginLeft = 12;
            says.style.flexShrink = 1;
            line.Add(says);
            return line;
        }

        private static string Title(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.HiddenCrate: return "Cutie ascunsă";
                case Tutorial.SleepyCrate: return "Cutie adormită";
                default: return "Banda e plină!";
            }
        }

        private static string Text(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.HiddenCrate: return "Nu știi ce pisici are până nu ajunge în față. Atunci îi apare culoarea.";
                case Tutorial.SleepyCrate: return "Nu se deschide încă. Se trezește când deschizi o cutie din coloana de lângă ea.";
                default:
                    return "Dacă nicio pisică nu intră într-un coș cât banda face un tur întreg, pierzi nivelul. " +
                        "Eticheta benzii se înroșește, iar bara de sub ea arată cât timp mai ai.";
            }
        }
    }
}
