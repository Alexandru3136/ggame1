using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The simulated store sheet of <see cref="FakePurchaseService"/>: what is being bought and its
    /// price, with Pay and Cancel. It stands in for Google Play's and the App Store's own sheets.
    /// </summary>
    internal sealed class PurchaseCard
    {
        public readonly VisualElement Root;
        private readonly Label what, payText;
        private FakePurchaseService store;

        public PurchaseCard()
        {
            Root = ScreenKit.Card("Cumpărare simulată", out var body);
            what = ScreenKit.Paragraph("");
            body.Add(what);
            body.Add(ScreenKit.Paragraph("Nu se plătește nimic: plățile reale vin cu Google Play și App Store."));
            var pay = ScreenKit.BigButton(Green, () => store?.Answer(true));
            payText = Text("", DisplayFont, 21);
            pay.Add(payText);
            body.Add(pay);
            var cancel = ScreenKit.Link("Anulează", () => store?.Answer(false));
            cancel.style.marginTop = 8;
            body.Add(cancel);
            Root.style.display = DisplayStyle.None;
        }

        /// <summary>Shows the card while a purchase waits; call every frame.</summary>
        public void Refresh(FakePurchaseService service)
        {
            store = service;
            Root.style.display = service.Showing ? DisplayStyle.Flex : DisplayStyle.None;
            if (!service.Showing) return;
            var title = StoreScreen.Title(service.Pending);
            if (what.text == title) return;
            what.text = title;
            payText.text = "Plătește " + service.Price(service.Pending);
        }
    }
}
