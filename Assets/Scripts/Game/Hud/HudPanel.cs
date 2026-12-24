using System;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The win and loss card over a dimmed board, as in the mockup: a title bar, one line of text,
    /// a green button (next level, or Continue for coins), a purple Continue for a rewarded ad on a lost card,
    /// and a plain retry link. A won card
    /// has the level's cats over it (<see cref="WonCats"/>) and shows the coins the level paid, which fly from there to the coins pill, and a win streak's booster.
    /// </summary>
    internal sealed class HudPanel
    {
        public readonly VisualElement Root;
        /// <summary>The coin icon on the won card's reward line, where the paid coins start their flight.</summary>
        public readonly VisualElement RewardCoin;
        /// <summary>The cats over the won card.</summary>
        public readonly WonCats Cats = new WonCats();
        private const float GrowFrom = .7f;
        private readonly VisualElement reward, stage;
        private float grown = 1;
        private readonly Label rewardText, bonusText;
        private readonly Label title, text, mainText, mainSmall, adText, link;
        private readonly Button main, ad;
        private readonly Action next, keepGoing;
        private GameStatus shown = GameStatus.Playing;
        private (int Cost, bool WithCoins, bool WithAd)? offered;
        private Action onMain;

        public HudPanel(Action next, Action keepGoing, Action keepGoingWithAd, Action retry)
        {
            Root = new VisualElement();
            Place(Root, 0, 0, 0, 0);
            Root.style.backgroundColor = Hex(0x100c3c, .7f);
            Root.style.justifyContent = Justify.Center;
            Root.style.paddingLeft = Root.style.paddingRight = 22;
            var card = new VisualElement();
            Pill(card, Sky, 24, 0);
            card.style.overflow = Overflow.Hidden;
            card.style.borderTopWidth = card.style.borderBottomWidth = card.style.borderLeftWidth = card.style.borderRightWidth = 4;
            card.style.borderTopColor = card.style.borderBottomColor = card.style.borderLeftColor = card.style.borderRightColor = Sky[2];
            title = Text("", DisplayFont, 26);
            title.style.backgroundColor = Hex(0x3458e0);
            title.style.paddingTop = title.style.paddingBottom = 10;
            title.style.whiteSpace = WhiteSpace.Normal;
            card.Add(title);
            var body = new VisualElement();
            body.style.paddingLeft = body.style.paddingRight = 18;
            body.style.paddingTop = 16;
            body.style.paddingBottom = 20;
            text = Text("", BodyBoldFont, 15);
            text.style.whiteSpace = WhiteSpace.Normal;
            text.style.marginBottom = 14;
            body.Add(text);
            reward = new VisualElement { pickingMode = PickingMode.Ignore };
            reward.style.flexDirection = FlexDirection.Row;
            reward.style.justifyContent = Justify.Center;
            reward.style.alignItems = Align.Center;
            reward.style.marginBottom = 14;
            RewardCoin = Icon(HudIcon.Coin, 30);
            reward.Add(RewardCoin);
            rewardText = Text("", DisplayFont, 28);
            rewardText.style.marginLeft = 8;
            reward.Add(rewardText);
            body.Add(reward);
            bonusText = Text("", BodyFont, 14, Gold[0]);
            bonusText.style.whiteSpace = WhiteSpace.Normal;
            bonusText.style.marginTop = -6;
            bonusText.style.marginBottom = 14;
            body.Add(bonusText);
            main = Pill(Button(() => onMain?.Invoke()), Green, 16, 6);
            main.style.height = 58;
            mainText = Text("", DisplayFont, 21);
            mainSmall = Text("", BodyFont, 12);
            main.Add(mainText);
            main.Add(mainSmall);
            body.Add(main);
            ad = Pill(Button(keepGoingWithAd), Purple, 14, 4);
            ad.style.height = 44;
            ad.style.marginTop = 10;
            adText = Text("", DisplayFont, 16);
            ad.Add(adText);
            body.Add(ad);
            var linkButton = Button(retry);
            linkButton.style.backgroundColor = Color.clear;
            linkButton.style.borderTopWidth = linkButton.style.borderBottomWidth = linkButton.style.borderLeftWidth = linkButton.style.borderRightWidth = 0;
            linkButton.style.marginTop = 12;
            linkButton.style.height = 30;
            link = Text("", BodyFont, 15);
            linkButton.Add(link);
            body.Add(linkButton);
            card.Add(body);
            stage = new VisualElement(); // The cats and the card, which grow in together.
            stage.Add(Cats.Root);
            stage.Add(card);
            Root.Add(stage);
            Root.style.display = DisplayStyle.None;
            this.next = next;
            this.keepGoing = keepGoing;
        }

        /// <summary>Sets the coins shown on the won card, and the line under them (none if null).</summary>
        public void Reward(int coins, string bonus)
        {
            rewardText.text = $"+{Texts.Number(coins)}";
            bonusText.text = bonus ?? "";
            bonusText.style.display = bonus == null ? DisplayStyle.None : DisplayStyle.Flex;
        }

        /// <summary>Shows the card for a won or lost level, hides it while playing; a level lost to a fuse says so.</summary>
        public void Show(GameStatus status, int level, (int Cost, bool WithCoins, bool WithAd) offer, bool fuse)
        {
            if (status == shown && (status != GameStatus.Lost || offered == offer)) return;
            shown = status;
            offered = offer;
            Root.style.display = status == GameStatus.Playing ? DisplayStyle.None : DisplayStyle.Flex;
            Cats.Show(status == GameStatus.Won);
            grown = status == GameStatus.Won && !Motion.Calm ? 0 : 1;
            if (status == GameStatus.Won)
            {
                title.text = Texts.LevelComplete(level);
                text.text = Texts.AllBasketsFull;
                mainText.text = Texts.NextLevel(level + 1);
                mainSmall.style.display = DisplayStyle.None;
                reward.style.display = DisplayStyle.Flex;
                link.parent.style.display = DisplayStyle.None;
                ad.style.display = DisplayStyle.None;
                onMain = next;
                Enable(main, true);
            }
            else if (status == GameStatus.Lost)
            {
                title.text = fuse ? Texts.FuseOut : Texts.BeltStuck;
                text.text = fuse ? Texts.FuseOutWhy : Texts.BeltStuckWhy;
                mainText.text = Texts.Continue;
                mainSmall.text = fuse ? Texts.RelightForCoins(offer.Cost) : Texts.ContinueForCoins(offer.Cost);
                adText.text = Texts.ContinueWithAd;
                link.text = Texts.RetryLevel;
                mainSmall.style.display = DisplayStyle.Flex;
                reward.style.display = DisplayStyle.None;
                bonusText.style.display = DisplayStyle.None;
                link.parent.style.display = DisplayStyle.Flex;
                ad.style.display = DisplayStyle.Flex;
                onMain = keepGoing;
                Enable(main, offer.WithCoins); // Short of coins, the store stays a tap away on the top bar.
                Enable(ad, offer.WithAd);
            }
        }

        /// <summary>Grows a won card in as it comes up; call every frame.</summary>
        public void Step(float dt)
        {
            var size = Tween.PopIn(grown, GrowFrom);
            stage.style.scale = new Scale(new Vector2(size, size));
            grown = Mathf.Min(1, grown + dt / Motion.GrowTime);
        }

        private static void Enable(Button button, bool on)
        {
            button.SetEnabled(on);
            button.style.opacity = on ? 1 : .5f;
        }
    }
}
