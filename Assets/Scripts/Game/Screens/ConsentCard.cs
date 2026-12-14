using System;
using CatConveyor.Core;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The first-launch question about sending game statistics: a green yes, a plain no and, when the
    /// build has one, a link to the privacy policy.
    /// </summary>
    public sealed class ConsentCard : MetaScreen
    {
        private readonly Action<bool> answer;

        public ConsentCard(Action<bool> answer) => this.answer = answer;

        protected override VisualElement Build()
        {
            var root = ScreenKit.Card(Texts.Statistics, out var body);
            body.Add(ScreenKit.Paragraph(Texts.ConsentText));
            var yes = ScreenKit.BigButton(Green, () => Answer(true));
            yes.Add(Text(Texts.ConsentYes, DisplayFont, 20));
            body.Add(yes);
            var no = ScreenKit.Link(Texts.ConsentNo, () => Answer(false));
            no.style.marginTop = 10;
            body.Add(no);
            var links = AppLinks.Current;
            if (links.HasPrivacyPolicy) body.Add(ScreenKit.Link(Texts.PrivacyPolicy, links.OpenPrivacyPolicy));
            return root;
        }

        /// <summary>Back is a no: nothing is sent without a yes.</summary>
        public override void Back() => Answer(false);

        private void Answer(bool consent)
        {
            answer(consent);
            Close();
        }
    }
}
