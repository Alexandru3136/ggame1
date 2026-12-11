using System;
using CatConveyor.Core;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The card that explains a crate kind (hidden or sleepy), low on the screen so the crate it
    /// is about stays in sight under its arrow; it closes with "Am înțeles".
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
            var root = ScreenKit.Card(Title(tutorial), out var body, low: true);
            body.Add(ScreenKit.Paragraph(Text(tutorial)));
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

        private static string Title(Tutorial tutorial) => tutorial == Tutorial.HiddenCrate ? "Cutie ascunsă" : "Cutie adormită";

        private static string Text(Tutorial tutorial) => tutorial == Tutorial.HiddenCrate
            ? "Nu știi ce pisici are până nu ajunge în față. Atunci îi apare culoarea."
            : "Nu se deschide încă. Se trezește când deschizi o cutie din coloana de lângă ea.";
    }
}
