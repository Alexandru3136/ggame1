using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The capsule screen's picture, as in the mockup: a glass globe full of cat balls on a pink
    /// base, which shakes when a capsule opens, and the reveal that follows (the cat in a glow of
    /// its rarity's color, its tag, its name and whether it is new).
    /// </summary>
    internal sealed class CapsuleMachine
    {
        private static readonly string[] Inside = { "maneki", "russian", "calico", "siamese", "bengal", "galaxy", "tuxedo", "ragdoll" };
        private static readonly float[] Left = { 8, 70, 112, 20, 60, 108, 30, 86 }, Top = { 80, 100, 70, 20, 40, 10, 120, 130 };
        private static Texture2D glass, glow;

        public readonly VisualElement Root = new VisualElement();
        private readonly VisualElement machine, globe, reveal, halo, picture;
        private readonly VisualElement[] balls = new VisualElement[Inside.Length];
        private readonly Label name, news;
        private VisualElement tag;

        public CapsuleMachine()
        {
            if (glass == null) glass = ScreenKit.Disc(256, d => new Color(1, 1, 1, Mathf.Lerp(Mathf.Lerp(.1f, .3f, d * d), .5f, Mathf.InverseLerp(.9f, .97f, d))), "Globe");
            if (glow == null) glow = ScreenKit.Disc(128, d => new Color(1, 1, 1, Mathf.Pow(1 - d, 1.4f)), "Glow");
            Root.style.alignItems = Align.Center;
            machine = new VisualElement();
            machine.style.alignItems = Align.Center;
            globe = new VisualElement();
            globe.style.width = globe.style.height = 190;
            globe.style.backgroundImage = new StyleBackground(glass);
            globe.style.overflow = Overflow.Hidden;
            Radius(globe, 95);
            for (var i = 0; i < Inside.Length; i++)
            {
                balls[i] = new VisualElement { pickingMode = PickingMode.Ignore };
                Place(balls[i], Left[i], Top[i]);
                balls[i].style.width = balls[i].style.height = 74;
                globe.Add(balls[i]);
            }
            var shine = new VisualElement { pickingMode = PickingMode.Ignore };
            Place(shine, 38, 26);
            shine.style.width = 52;
            shine.style.height = 30;
            shine.style.backgroundColor = new Color(1, 1, 1, .45f);
            shine.style.rotate = new Rotate(-30);
            Radius(shine, 26);
            globe.Add(shine);
            machine.Add(globe);
            var stand = Pill(new VisualElement(), Pink, 16, 6);
            stand.style.width = 150;
            stand.style.height = 64;
            stand.style.marginTop = -18;
            stand.style.borderBottomLeftRadius = stand.style.borderBottomRightRadius = 24;
            stand.style.alignItems = Align.Center;
            stand.style.justifyContent = Justify.Center;
            var slot = new VisualElement();
            slot.style.width = 46;
            slot.style.height = 22;
            slot.style.backgroundColor = Hex(0x6b1f55);
            Radius(slot, 8);
            stand.Add(slot);
            machine.Add(stand);
            Root.Add(machine);

            reveal = new VisualElement();
            reveal.style.alignItems = Align.Center;
            halo = new VisualElement();
            halo.style.width = halo.style.height = 260;
            halo.style.marginTop = halo.style.marginBottom = -30; // The glow spills past the picture, not the layout.
            halo.style.backgroundImage = new StyleBackground(glow);
            halo.style.alignItems = Align.Center;
            halo.style.justifyContent = Justify.Center;
            picture = new VisualElement();
            picture.style.width = picture.style.height = 170;
            halo.Add(picture);
            reveal.Add(halo);
            name = Text("", DisplayFont, 26);
            ScreenKit.Shadowed(name);
            news = Text("", BodyFont, 15);
            reveal.Add(name);
            reveal.Add(news);
            reveal.style.display = DisplayStyle.None;
            Root.Add(reveal);
        }

        /// <summary>Puts the cat balls in the globe once the portraits are ready.</summary>
        public void Fill(PortraitStudio portraits)
        {
            for (var i = 0; i < Inside.Length; i++)
                if (portraits.Of(Inside[i]) is Texture2D shot) balls[i].style.backgroundImage = new StyleBackground(shot);
        }

        /// <summary>Back to the globe.</summary>
        public void Idle()
        {
            machine.style.display = DisplayStyle.Flex;
            reveal.style.display = DisplayStyle.None;
        }

        /// <summary>Shakes the globe for .7 s (keeps it still with reduce motion), then calls <paramref name="done"/>.</summary>
        public void Shake(System.Action done)
        {
            var start = Time.realtimeSinceStartup;
            globe.schedule.Execute(() =>
            {
                var t = (Time.realtimeSinceStartup - start) / .7f;
                var wobble = t >= 1 || Motion.Calm ? 0 : Mathf.Sin(t * Mathf.PI * 6) * (1 - t); // A round globe only looks shaken when it moves too.
                globe.style.rotate = new Rotate(wobble * 10);
                globe.style.translate = new Translate(wobble * 9, 0, 0);
            }).Every(16).ForDuration(720);
            globe.schedule.Execute(done).ExecuteLater(720);
        }

        /// <summary>Shows what came out of the capsule.</summary>
        public void Show(CapsuleResult result, PortraitStudio portraits)
        {
            machine.style.display = DisplayStyle.None;
            reveal.style.display = DisplayStyle.Flex;
            halo.style.unityBackgroundImageTintColor = ScreenKit.RarityColor(result.Breed.Rarity);
            picture.style.backgroundImage = new StyleBackground(portraits.Of(result.Breed.Id));
            tag?.RemoveFromHierarchy();
            tag = ScreenKit.RarityTag(result.Breed.Rarity, 13);
            reveal.Insert(1, tag);
            name.text = Texts.BreedName(result.Breed.Id);
            news.text = result.IsNew ? Texts.NewCat : Texts.AlreadyOwned(result.Coins);
            var start = Time.realtimeSinceStartup;
            picture.schedule.Execute(() =>
            {
                var t = Mathf.Clamp01((Time.realtimeSinceStartup - start) / .5f);
                picture.style.scale = new Scale(Vector3.one * Tween.PopIn(t, .2f));
                picture.style.rotate = new Rotate(-30 * (1 - t));
            }).Every(16).ForDuration(520);
        }
    }
}
