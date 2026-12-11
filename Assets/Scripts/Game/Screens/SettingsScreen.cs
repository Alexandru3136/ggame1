using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// Settings: sound, vibrations and analytics on or off, saved with the profile; links to the ad
    /// privacy choices where the ad SDK has them (the GDPR form in the EU), the privacy policy and
    /// support when the build has them (<see cref="AppLinks"/>); the credits and the version.
    /// </summary>
    public sealed class SettingsScreen : MetaScreen
    {
        private readonly Profile profile;
        private readonly IAdService ads;
        private Action refresh;
        private Button privacy;
        private Label credits;

        public SettingsScreen(Profile profile, IAdService ads)
        {
            this.profile = profile;
            this.ads = ads;
        }

        /// <summary>Raised after a setting changed.</summary>
        public event Action Changed;

        protected override VisualElement Build()
        {
            var root = ScreenKit.Panel("Setări", Close, out var subtitle, out var body);
            subtitle.text = "Se salvează pe loc";
            refresh = null;
            body.Add(Row("Sunet", "Efectele sonore", () => profile.Sound, on => profile.Sound = on));
            body.Add(Row("Vibrații", "La deschideri, combo și câștig", () => profile.Haptics, on => profile.Haptics = on));
            body.Add(Row("Statistici de joc", "Date despre niveluri, fără nume sau contact",
                () => profile.AnalyticsConsent == true, on => profile.AnalyticsConsent = on));
            var links = AppLinks.Current;
            if (links.HasPrivacyPolicy) body.Add(LinkRow("Politica de confidențialitate", "Ce date folosește jocul și de ce", links.OpenPrivacyPolicy));
            if (links.HasSupport) body.Add(LinkRow("Contact", links.supportEmail, links.EmailSupport));
            body.Add(LinkRow("Credite și licențe", "Fonturile și uneltele jocului", () =>
                credits.style.display = credits.resolvedStyle.display == DisplayStyle.None ? DisplayStyle.Flex : DisplayStyle.None));
            credits = ScreenKit.Paragraph(Credits);
            credits.style.fontSize = 13;
            credits.style.display = DisplayStyle.None;
            body.Add(credits);
            privacy = ScreenKit.Link("Confidențialitate reclame", () => ads.ShowPrivacyChoices(() => { }));
            body.Add(privacy);
            var version = Text($"Versiunea {Application.version}{(TestBuild.On ? " (test)" : "")}", BodyBoldFont, 12, new Color(1, 1, 1, .7f));
            version.style.marginTop = 8;
            body.Add(version);
            return root;
        }

        private const string Credits =
            "Cat Conveyor, făcut cu Unity.\n" +
            "Fonturi: Baloo 2 (The Baloo 2 Project Authors) și Nunito (The Nunito Project Authors), " +
            "sub SIL Open Font License 1.1.\n" +
            "Reclame prin AppLovin MAX.";

        protected override void Refresh()
        {
            refresh?.Invoke();
            privacy.style.display = ads.HasPrivacyChoices ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // A lavender row that opens something: a name and a line under it, an arrow on the right.
        private static VisualElement LinkRow(string name, string detail, Action open)
        {
            var row = RowPill(name, detail);
            row.clicked += open;
            var arrow = Text("›", DisplayFont, 30, Ink);
            arrow.style.marginRight = 6;
            row.Add(arrow);
            return row;
        }

        // A lavender row: a name and a line under it on the left, a switch on the right.
        private VisualElement Row(string name, string detail, Func<bool> get, Action<bool> set)
        {
            var row = RowPill(name, detail);
            var track = new VisualElement { pickingMode = PickingMode.Ignore };
            track.style.width = 54;
            track.style.height = 32;
            track.style.flexShrink = 0;
            Radius(track, 16);
            var knob = new VisualElement { pickingMode = PickingMode.Ignore };
            knob.style.width = knob.style.height = 26;
            knob.style.marginTop = 3;
            knob.style.backgroundColor = Color.white;
            Radius(knob, 13);
            track.Add(knob);
            row.Add(track);
            void Show()
            {
                var on = get();
                Pill(track, on ? Green : new[] { Hex(0x9aa3c0), Hex(0x7d84a3), Hex(0x5a6180) }, 16, 0);
                knob.style.marginLeft = on ? 25 : 3;
            }
            row.clicked += () =>
            {
                set(!get());
                Show();
                Changed?.Invoke();
            };
            refresh += Show;
            Show();
            return row;
        }

        // The rows' lavender pill, with the name and the line under it on the left.
        private static Button RowPill(string name, string detail)
        {
            var row = Pill(Button(null), new[] { Lavender1, Lavender2, Lavender3 }, 16, 4);
            row.style.flexDirection = FlexDirection.Row;
            row.style.justifyContent = Justify.SpaceBetween;
            row.style.alignItems = Align.Center;
            row.style.paddingLeft = 16;
            row.style.paddingRight = 12;
            row.style.height = 66;
            row.style.marginBottom = 12;
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            var title = Text(name, DisplayFont, 20, Ink);
            title.style.unityTextAlign = TextAnchor.MiddleLeft;
            var line = Text(detail, BodyBoldFont, 12, new Color(Ink.r, Ink.g, Ink.b, .7f));
            line.style.unityTextAlign = TextAnchor.MiddleLeft;
            words.Add(title);
            words.Add(line);
            row.Add(words);
            return row;
        }
    }
}
