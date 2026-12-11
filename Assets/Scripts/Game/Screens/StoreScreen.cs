using System;
using System.Collections.Generic;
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
    /// <see cref="IPurchaseService"/> and are given by <see cref="Purchases"/>; while the store does
    /// not answer, the prices read "Indisponibil". Where the store asks for it (the App Store), a
    /// link restores the one-time products.
    /// </summary>
    public sealed class StoreScreen : MetaScreen
    {
        private static readonly NumberFormatInfo Thousands = new NumberFormatInfo { NumberGroupSeparator = "." };
        private readonly Profile profile;
        private readonly IAdService ads;
        private readonly IPurchaseService store;
        private readonly Purchases purchases;
        private readonly Action<string> toast;
        private readonly Dictionary<Product, (Button Button, Label Text)> prices = new Dictionary<Product, (Button, Label)>();
        private Label subtitle, freeText, unavailable;
        private Button free, restore;
        private VisualElement starter;
        private bool shownReady;

        public StoreScreen(Profile profile, IAdService ads, IPurchaseService store, Purchases purchases, Action<string> toast)
        {
            this.profile = profile;
            this.ads = ads;
            this.store = store;
            this.purchases = purchases;
            this.toast = toast;
            purchases.Delivered += _ => { if (IsOpen) Refresh(); };
        }

        /// <summary>Raised when a rewarded ad paid free coins.</summary>
        public event Action FreeCoins;

        /// <summary>A product's name in the store and on the purchase sheet.</summary>
        public static string Title(Product product) =>
            product == Product.NoAds ? "Fără reclame"
            : product == Product.Starter ? $"Pachet de start: {Coins(Store.StarterCoins)} monede, o pisică rară și {Store.StarterBoosters} din fiecare booster"
            : $"{Coins(Store.Coins(product))} monede";

        public static string Coins(int coins) => coins.ToString("#,0", Thousands);

        /// <summary>Call every frame: prices show once the store answers, even with the screen open.</summary>
        public void Tick()
        {
            if (IsOpen && store.Ready != shownReady) Refresh();
        }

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
            unavailable = Text("Magazinul nu răspunde acum. Încearcă mai târziu, cu internet.", BodyFont, 13);
            unavailable.style.whiteSpace = WhiteSpace.Normal;
            unavailable.style.marginTop = 12;
            body.Add(unavailable);
            body.Add(Heading("Monede"));
            var tags = new[] { "", "Popular", "Cel mai avantajos" };
            for (var i = 0; i < Store.CoinPacks.Count; i++)
                body.Add(Offer(Sky, Store.CoinPacks[i], $"{Coins(Store.Coins(Store.CoinPacks[i]))} monede", tags[i]));
            body.Add(Heading("Fără reclame"));
            body.Add(Offer(Purple, Product.NoAds, "Fără reclame", "Scoate reclamele dintre niveluri. Cele cu recompensă rămân."));
            restore = Button(Restore);
            restore.style.backgroundColor = Color.clear;
            restore.style.borderTopWidth = restore.style.borderBottomWidth = restore.style.borderLeftWidth = restore.style.borderRightWidth = 0;
            restore.style.marginTop = 14;
            restore.style.height = 34;
            restore.Add(Text("Restaurează cumpărăturile", BodyFont, 15));
            body.Add(restore);
            return root;
        }

        protected override void Refresh()
        {
            subtitle.text = $"Ai {Coins(profile.Wallet.Coins)} monede";
            starter.style.display = Store.StarterOffered(profile.Reached, profile.StarterBought) ? DisplayStyle.Flex : DisplayStyle.None;
            var left = profile.FreeCoinsLeft;
            ScreenKit.Usable(free, left > 0 && ads.RewardedReady);
            freeText.text = left > 0 ? $"cu reclamă · încă {left} azi" : "revine mâine";
            if (!store.Ready) store.Reconnect(); // Back online since the launch, or the connection dropped.
            shownReady = store.Ready;
            unavailable.style.display = shownReady ? DisplayStyle.None : DisplayStyle.Flex;
            foreach (var pair in prices)
            {
                var owned = purchases.Owned(pair.Key);
                ScreenKit.Usable(pair.Value.Button, shownReady && !owned);
                pair.Value.Text.text = owned ? "Activ" : store.Price(pair.Key) ?? "Indisponibil";
            }
            restore.style.display = store.CanRestore ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // What the purchase gives comes from Purchases, when the store says it was paid.
        private void Buy(Product product)
        {
            if (purchases.Owned(product)) return;
            store.Buy(product, outcome =>
            {
                var text = PurchaseText.Of(outcome);
                if (text != null) toast(text);
            });
        }

        private void Restore() =>
            store.Restore(done => toast(done ? "Gata: cumpărăturile tale sunt înapoi." : "Nu s-au putut restaura cumpărăturile. Încearcă mai târziu."));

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
            var label = Text("", DisplayFont, 17);
            price.Add(label);
            prices[product] = (price, label);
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
