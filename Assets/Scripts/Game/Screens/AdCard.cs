using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The simulated ad of <see cref="FakeAdService"/>: a dark screen with a card that counts down,
    /// lets a rewarded ad be closed early without the reward, and closes once it ran out.
    /// </summary>
    internal sealed class AdCard
    {
        public readonly VisualElement Root;
        private readonly Label kind, countdown, closeText;
        private readonly Button close;
        private FakeAdService ads;
        private string lastCount;

        public AdCard()
        {
            Root = new VisualElement();
            Place(Root, 0, 0, 0, 0);
            Root.style.backgroundColor = Hex(0x0b0930); // Opaque, like a real full-screen ad.
            Root.style.justifyContent = Justify.Center;
            Root.style.paddingLeft = Root.style.paddingRight = 30;
            var title = Text(Texts.SimulatedAd, DisplayFont, 28);
            kind = Text("", BodyFont, 14, new Color(1, 1, 1, .7f));
            countdown = Text("", DisplayFont, 64, Gold[0]);
            countdown.style.marginTop = countdown.style.marginBottom = 18;
            close = ScreenKit.BigButton(Purple, () => ads?.Close(), 50);
            closeText = Text("", DisplayFont, 18);
            close.Add(closeText);
            Root.Add(title);
            Root.Add(kind);
            Root.Add(countdown);
            Root.Add(close);
            Root.style.display = DisplayStyle.None;
        }

        /// <summary>Shows the ad while one plays; call every frame.</summary>
        public void Refresh(FakeAdService service)
        {
            ads = service;
            Root.style.display = service.Showing ? DisplayStyle.Flex : DisplayStyle.None;
            if (!service.Showing) return;
            kind.text = service.Rewarded ? Texts.RewardedAd : Texts.InterstitialAd;
            var running = service.SecondsLeft > 0;
            var count = running ? Mathf.CeilToInt(service.SecondsLeft).ToString() : Texts.AdDone;
            if (count != lastCount) countdown.text = lastCount = count;
            close.style.display = running && !service.Rewarded ? DisplayStyle.None : DisplayStyle.Flex;
            closeText.text = running ? Texts.CloseNoReward : service.Rewarded ? Texts.CloseWithReward : Texts.Close;
        }
    }
}
