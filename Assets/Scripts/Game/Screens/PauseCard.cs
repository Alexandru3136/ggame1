using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>The back button during play: the level waits under a card to go on or to leave the game.</summary>
    public sealed class PauseCard : MetaScreen
    {
        protected override VisualElement Build()
        {
            var root = ScreenKit.Card("Pauză", out var body);
            body.Add(ScreenKit.Paragraph("Nivelul te așteaptă exact unde l-ai lăsat."));
            var resume = ScreenKit.BigButton(Green, Back);
            resume.Add(Text("Continuă", DisplayFont, 20));
            body.Add(resume);
            var leave = ScreenKit.Link("Ieși din joc", Application.Quit);
            leave.style.marginTop = 10;
            body.Add(leave);
            return root;
        }
    }
}
