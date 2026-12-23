using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// Capsules, as in the mockup: the globe (<see cref="CapsuleMachine"/>), the published odds of
    /// each rarity, opening one for yarn balls or the daily free one after a rewarded ad (or, first, one
    /// won on the cat road, without an ad), and what came out: a new breed, or a duplicate turned
    /// into coins.
    /// </summary>
    public sealed class CapsuleScreen : MetaScreen
    {
        private readonly Rng rng = new Rng((ulong)DateTime.Now.Ticks);
        private readonly Profile profile;
        private readonly IAdService ads;
        private readonly PortraitStudio portraits;
        private CapsuleMachine machine;
        private Label subtitle, freeText;
        private Button buy, free, back;
        private bool opening, shown;

        public CapsuleScreen(Profile profile, IAdService ads, PortraitStudio portraits)
        {
            this.profile = profile;
            this.ads = ads;
            this.portraits = portraits;
            portraits.Ready += () => machine?.Fill(portraits);
        }

        /// <summary>Raised for every capsule opened, paid or free.</summary>
        public event Action<CapsuleResult> Opened;

        public override void Back()
        {
            shown = false; // The next visit starts at the globe.
            Close();
        }

        protected override VisualElement Build()
        {
            var root = ScreenKit.Panel(Texts.CapsulesButton, Back, out subtitle, out var body);
            machine = new CapsuleMachine();
            machine.Fill(portraits);
            machine.Root.style.marginTop = 6;
            body.Add(machine.Root);
            body.Add(Odds());
            buy = ScreenKit.BigButton(Pink, Buy);
            buy.style.marginTop = 12;
            buy.Add(Icon(HudIcon.Yarn, 24));
            var price = Text(Capsule.Cost.ToString(), DisplayFont, 21);
            price.style.marginLeft = 4;
            buy.Add(price);
            var open = Text(Texts.OpenCapsule, BodyFont, 13);
            open.style.marginLeft = 8;
            buy.Add(open);
            body.Add(buy);
            free = ScreenKit.BigButton(Green, Free);
            free.style.marginTop = 10;
            var gratis = Text(Texts.Free, DisplayFont, 21);
            gratis.style.marginRight = 8;
            free.Add(gratis);
            freeText = Text("", BodyFont, 13);
            free.Add(freeText);
            body.Add(free);
            back = ScreenKit.Link(Texts.BackToTheMachine, () =>
            {
                shown = false;
                Refresh();
            });
            back.style.marginTop = 8;
            body.Add(back);
            return root;
        }

        protected override void Refresh()
        {
            subtitle.text = Texts.CapsulesSubtitle(profile.Wallet.Yarn);
            if (!shown) machine.Idle();
            back.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            ScreenKit.Usable(buy, !opening && profile.Wallet.Yarn >= Capsule.Cost);
            var (gifts, today) = (profile.GiftCapsules, profile.FreeCapsuleToday);
            ScreenKit.Usable(free, !opening && (gifts > 0 || today && ads.RewardedReady));
            freeText.text = gifts > 0 ? Texts.RoadCapsules(gifts) : today ? Texts.OneFreeADay : Texts.BackTomorrow;
        }

        private void Buy()
        {
            if (opening) return;
            var result = Capsule.Buy(profile.Wallet, profile.Collection, rng);
            if (result != null) Reveal(result.Value);
        }

        private void Free()
        {
            if (opening) return;
            if (profile.GiftCapsules > 0)
            {
                profile.GiftCapsules--;
                Reveal(Capsule.OpenFree(profile.Wallet, profile.Collection, rng));
                return;
            }
            if (!profile.FreeCapsuleToday) return;
            ads.ShowRewarded(AdPlacement.FreeCapsule, watched =>
            {
                if (!watched || !profile.FreeCapsuleToday) return;
                profile.FreeCapsuleDay = AdRules.Day(profile.Now);
                Reveal(Capsule.OpenFree(profile.Wallet, profile.Collection, rng));
            });
        }

        // The globe shakes, then the cat shows; the result is saved at once.
        private void Reveal(CapsuleResult result)
        {
            Opened?.Invoke(result);
            opening = true;
            if (shown) machine.Idle();
            Refresh();
            machine.Shake(() =>
            {
                opening = false;
                shown = true;
                machine.Show(result, portraits);
                Refresh();
            });
        }

        // Four boxes in the rarity colors: the chance of each per capsule.
        private static VisualElement Odds()
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.marginTop = 14;
            foreach (Rarity rarity in Enum.GetValues(typeof(Rarity)))
            {
                var box = new VisualElement();
                box.style.flexGrow = 1;
                box.style.flexBasis = 0;
                box.style.marginLeft = rarity == Rarity.Common ? 0 : 6;
                box.style.paddingTop = box.style.paddingBottom = 6;
                box.style.backgroundColor = ScreenKit.RarityColor(rarity);
                Radius(box, 10);
                box.Add(Text($"{Breeds.OddsPercent(rarity)}%", DisplayFont, 18));
                box.Add(Text(Texts.RarityName(rarity), BodyFont, 11));
                row.Add(box);
            }
            return row;
        }
    }
}
