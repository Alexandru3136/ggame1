using System;
using System.Globalization;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The store behind the coins "+" (<see cref="Store"/>): the starter pack once past level 5, free
    /// coins for a rewarded ad a few times a day, three coin packs and No Ads. Purchases go through
    /// <see cref="IPurchaseService"/>; what they give is saved at once.
    /// </summary>
    public sealed class StoreScreen : MetaScreen
    {
        private static readonly NumberFormatInfo Thousands = new NumberFormatInfo { NumberGroupSeparator = "." };
        private readonly Rng rng = new Rng((ulong)DateTime.Now.Ticks);
        private readonly Profile profile;
        private readonly IAdService ads;
        private readonly IPurchaseService store;
        private readonly Action<string> toast;
        private Label subtitle, freeText, noAdsText;
        private Button free, noAds;
        private VisualElement starter;

        public StoreScreen(Profile profile, IAdService ads, IPurchaseService store, Action<string> toast)
        {
            this.profile = profile;
            this.ads = ads;
            this.store = store;
            this.toast = toast;
        }

        /// <summary>Raised when a purchase went through, after its coins and breed were given.</summary>
        public event Action<PurchaseResult> Bought;

        /// <summary>Raised when a rewarded ad paid free coins.</summary>
        public event Action FreeCoins;

        /// <summary>A product's name in the store and on the purchase sheet.</summary>
        public static string Title(Product product) =>
            product == Product.NoAds ? "Fără reclame"
            : product == Product.Starter ? $"Pachet de start: {Coins(Store.StarterCoins)} monede, o pisică rară și {Store.StarterBoosters} din fiecare booster"
            : $"{Coins(Store.Coins(product))} monede";

        private static string Coins(int coins) => coins.ToString("#,0", Thousands);

        protected override VisualElement Build()
        {
            var root = ScreenKit.Panel("Magazin", Close, out subtitle, out var body);
            starter = Offer(Pink, Product.Starter, "Pachet de start", $"{Coins(Store.StarterCoins)} monede, o pisică rară și {Store.StarterBoosters} din fiecare booster · o singură dată");
            body.Add(starter);
            free = ScreenKit.BigButton(Green, Free);
            free.style.marginTop = 12;
            free.Add(Icon(HudIcon.Coin, 24));
            var amount = Text($"+{Store.FreeCoins}", DisplayFont, 21);
            amount.style.marginLeft = 4;
            amount.style.marginRight = 8;
            free.Add(amount);
            freeText = Text("", BodyFont, 13);
            free.Add(freeText);
            body.Add(free);
            body.Add(Heading("Monede"));
            var tags = new[] { "", "Popular", "Cel mai avantajos" };
            for (var i = 0; i < Store.CoinPacks.Count; i++)
                body.Add(Offer(Sky, Store.CoinPacks[i], $"{Coins(Store.Coins(Store.CoinPacks[i]))} monede", tags[i]));
            body.Add(Heading("Fără reclame"));
            var row = Offer(Purple, Product.NoAds, "Fără reclame", "Scoate reclamele dintre niveluri. Cele cu recompensă rămân.");
            noAds = row.Q<Button>();
            noAdsText = noAds.Q<Label>();
            body.Add(row);
            return root;
        }

        protected override void Refresh()
        {
            subtitle.text = $"Ai {Coins(profile.Wallet.Coins)} monede";
            starter.style.display = Store.StarterOffered(profile.Reached, profile.StarterBought) ? DisplayStyle.Flex : DisplayStyle.None;
            var left = profile.FreeCoinsLeft;
            ScreenKit.Usable(free, left > 0 && ads.RewardedReady);
            freeText.text = left > 0 ? $"cu reclamă · încă {left} azi" : "revine mâine";
            ScreenKit.Usable(noAds, !profile.NoAds);
            noAdsText.text = profile.NoAds ? "Activ" : store.Price(Product.NoAds);
        }

        private void Buy(Product product)
        {
            if (Owned(product)) return;
            store.Buy(product, paid =>
            {
                if (!paid || Owned(product)) return;
                if (product == Product.NoAds) profile.NoAds = true;
                if (product == Product.Starter) profile.StarterBought = true;
                var result = Store.Grant(product, profile.Wallet, profile.Collection, profile.Boosters, rng);
                Bought?.Invoke(result);
                toast(Received(result));
                Refresh();
            });
        }

        // A one-time product already bought.
        private bool Owned(Product product) =>
            product == Product.NoAds ? profile.NoAds : product == Product.Starter && profile.StarterBought;

        private void Free()
        {
            if (profile.FreeCoinsLeft == 0) return;
            ads.ShowRewarded(AdPlacement.FreeCoins, watched =>
            {
                if (!watched || profile.FreeCoinsLeft == 0) return;
                (profile.FreeCoinsDay, profile.FreeCoinsTaken) = Store.TakeFreeCoins(profile.FreeCoinsDay, profile.FreeCoinsTaken, DateTime.Now);
                profile.Wallet.Add(Store.FreeCoins);
                FreeCoins?.Invoke();
                toast($"Ai primit {Store.FreeCoins} monede.");
                Refresh();
            });
        }

        private static string Received(PurchaseResult result)
        {
            if (result.Product == Product.NoAds) return "Gata: nu mai vezi reclame între niveluri.";
            var coins = $"{Coins(result.Coins)} monede";
            var boosters = result.Boosters > 0 ? $", {result.Boosters} din fiecare booster" : "";
            return result.Breed == null ? $"Ai primit {coins}{boosters}." : $"Ai primit {coins}{boosters} și pe {BreedText.Name(result.Breed.Id)}!";
        }

        // A row: a coloured box with a title and a line under it, and the price button on the right.
        private VisualElement Offer(Color[] colors, Product product, string title, string line)
        {
            var row = Pill(new VisualElement(), colors, 16, 5);
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.marginTop = 10;
            row.style.paddingLeft = 14;
            row.style.paddingRight = 8;
            row.style.paddingTop = row.style.paddingBottom = 8;
            var text = new VisualElement { pickingMode = PickingMode.Ignore };
            text.style.flexGrow = 1;
            text.style.flexShrink = 1;
            var name = Text(title, DisplayFont, 19);
            name.style.unityTextAlign = TextAnchor.MiddleLeft;
            text.Add(name);
            if (line.Length > 0)
            {
                var under = Text(line, BodyFont, 12, new Color(1, 1, 1, .9f));
                under.style.unityTextAlign = TextAnchor.MiddleLeft;
                under.style.whiteSpace = WhiteSpace.Normal;
                text.Add(under);
            }
            row.Add(text);
            var price = ScreenKit.BigButton(Gold, () => Buy(product), 44);
            price.style.flexShrink = 0;
            price.style.marginLeft = 8;
            price.style.paddingLeft = price.style.paddingRight = 12;
            price.Add(Text(store.Price(product), DisplayFont, 17));
            row.Add(price);
            return row;
        }

        private static Label Heading(string text)
        {
            var label = Text(text, DisplayFont, 20);
            label.style.unityTextAlign = TextAnchor.MiddleLeft;
            label.style.marginTop = 16;
            ScreenKit.Shadowed(label);
            return label;
        }
    }
}
