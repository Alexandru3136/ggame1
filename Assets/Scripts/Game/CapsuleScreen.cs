using System;
using System.Linq;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Capsules: the published odds, opening one for coins or the daily free one after a rewarded
    /// ad, and what came out (a new breed, or a duplicate turned into coins).
    /// </summary>
    public sealed class CapsuleScreen
    {
        private readonly Rng rng = new Rng((ulong)DateTime.Now.Ticks);
        private CapsuleResult? last;

        /// <summary>Raised for every capsule opened, paid or free.</summary>
        public event Action<CapsuleResult> Opened;

        /// <summary>Draws the screen; returns false when the player closed it.</summary>
        public bool Draw(Profile profile, IAdService ads, FaceSprites faces)
        {
            if (!ScreenFrame.Draw($"Capsule · Monede {profile.Wallet.Coins}"))
            {
                last = null;
                return false;
            }
            var u = ScreenFrame.Unit;
            var x = 16 * u;
            var w = Screen.width - 2 * x;
            if (last != null) DrawResult(last.Value, faces, u, x, w);
            else DrawShop(profile, ads, u, x, w);
            return true;
        }

        private void DrawShop(Profile profile, IAdService ads, float u, float x, float w)
        {
            var odds = string.Join("\n", Enum.GetValues(typeof(Rarity)).Cast<Rarity>()
                .Select(r => $"{BreedText.Rarity(r)}: {Breeds.OddsPercent(r)}% ({Breeds.OfRarity(r).Count()} rase)"));
            GUI.Label(new Rect(x, 60 * u, w, 30 * u), "Șanse pe capsulă:");
            GUI.Label(new Rect(x, 90 * u, w, 120 * u), odds);
            GUI.Label(new Rect(x, 214 * u, w, 30 * u), "Duplicatele devin monede.");
            float y = 260 * u, h = 52 * u;

            GUI.enabled = profile.Wallet.CanAfford(Capsule.Cost);
            if (GUI.Button(new Rect(x, y, w, h), $"Deschide · {Capsule.Cost} monede"))
                Show(Capsule.Buy(profile.Wallet, profile.Collection, rng));
            var free = profile.FreeCapsuleToday;
            GUI.enabled = free && ads.RewardedReady;
            if (GUI.Button(new Rect(x, y + h + 10 * u, w, h), free ? "Gratuită azi · reclamă" : "Gratuită: revino mâine"))
                ads.ShowRewarded(AdPlacement.FreeCapsule, watched =>
                {
                    if (!watched || !profile.FreeCapsuleToday) return;
                    profile.FreeCapsuleDay = AdRules.Day(DateTime.Now);
                    Show(Capsule.OpenFree(profile.Wallet, profile.Collection, rng));
                });
            GUI.enabled = true;
        }

        private void DrawResult(CapsuleResult result, FaceSprites faces, float u, float x, float w)
        {
            var size = Mathf.Min(w, 200 * u);
            GUI.DrawTexture(new Rect(x + (w - size) / 2, 70 * u, size, size), faces.Texture(result.Breed.Id));
            var y = 80 * u + size;
            GUI.Label(new Rect(x, y, w, 30 * u), $"{BreedText.Name(result.Breed.Id)} · {BreedText.Rarity(result.Breed.Rarity)}");
            GUI.Label(new Rect(x, y + 30 * u, w, 30 * u), result.IsNew ? "Nouă în colecție!" : $"Duplicat · +{result.Coins} monede");
            if (GUI.Button(new Rect(x, y + 76 * u, w, 52 * u), "Bine")) last = null;
        }

        private void Show(CapsuleResult? result)
        {
            if (result == null) return;
            last = result;
            Opened?.Invoke(result.Value);
        }
    }
}
