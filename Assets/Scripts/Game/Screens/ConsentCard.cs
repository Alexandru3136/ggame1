using System;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>The first-launch question about sending game statistics: a green yes and a plain no.</summary>
    public sealed class ConsentCard : MetaScreen
    {
        private readonly Action<bool> answer;

        public ConsentCard(Action<bool> answer) => this.answer = answer;

        protected override VisualElement Build()
        {
            var root = ScreenKit.Card("Statistici de joc", out var body);
            body.Add(ScreenKit.Paragraph("Ne ajuți să facem jocul mai bun? Trimitem date despre cum joci (niveluri, boostere), " +
                "fără nume sau date de contact. Poți schimba oricând din Setări."));
            var yes = ScreenKit.BigButton(Green, () => Answer(true));
            yes.Add(Text("Da, sunt de acord", DisplayFont, 20));
            body.Add(yes);
            var no = ScreenKit.Link("Nu, mulțumesc", () => Answer(false));
            no.style.marginTop = 10;
            body.Add(no);
            return root;
        }

        private void Answer(bool consent)
        {
            answer(consent);
            Close();
        }
    }
}
