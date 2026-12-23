using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The line over a rarity's cats in the collection: its tag, how many are owned, and the set's prize
    /// (<see cref="CollectionSets"/>): what it gives, a green Claim once the set is full, or Claimed.
    /// </summary>
    internal sealed class CollectionSetRow
    {
        private static readonly Color[] Lavender = { Lavender1, Lavender2, Lavender3 };

        public readonly VisualElement Root;
        private readonly Profile profile;
        private readonly Rarity rarity;
        private readonly Label count, words;
        private readonly Button prize;

        public CollectionSetRow(Rarity rarity, Profile profile, Action<Rarity> tapped)
        {
            this.rarity = rarity;
            this.profile = profile;
            Root = new VisualElement();
            Root.style.flexDirection = FlexDirection.Row;
            Root.style.alignItems = Align.Center;
            Root.style.marginTop = Root.style.marginBottom = 8;
            Root.Add(ScreenKit.RarityTag(rarity, 12));
            count = Text("", BodyFont, 13);
            count.style.marginLeft = 6;
            Root.Add(count);
            prize = Button(() => tapped(rarity));
            prize.style.marginLeft = 8;
            prize.style.flexGrow = prize.style.flexShrink = 1;
            prize.style.flexBasis = 0;
            prize.style.minHeight = 36;
            prize.style.paddingLeft = prize.style.paddingRight = 8;
            words = Text("", BodyFont, 12);
            words.style.whiteSpace = WhiteSpace.Normal;
            words.style.alignSelf = Align.Stretch; // At its own width, rounding can wrap a line that fits.
            prize.Add(words);
            Speech.Name(prize, () => words.text + ", " + (CollectionSets.Taken(profile.Wardrobe, rarity) ? Texts.SetPrize(rarity) : Texts.SetHow(rarity)));
            Root.Add(prize);
        }

        public void Refresh()
        {
            var (owned, all) = CollectionSets.Progress(profile.Collection, rarity);
            count.text = $"{owned}/{all}";
            var taken = CollectionSets.Taken(profile.Wardrobe, rarity);
            var ready = CollectionSets.Ready(profile.Collection, profile.Wardrobe, rarity);
            Pill(prize, ready ? Green : Lavender, 12, 4);
            prize.style.opacity = taken ? .6f : 1;
            prize.SetEnabled(!taken);
            words.style.color = ready ? Color.white : Ink;
            words.text = taken ? Texts.Claimed : ready ? Texts.Claim + ": " + Texts.SetPrize(rarity) : Texts.SetPrize(rarity);
        }
    }
}
