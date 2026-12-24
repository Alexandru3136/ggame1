using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// Settings: the language, and sound, vibrations, reminders and analytics on or off, saved with the profile; links to the ad
    /// privacy choices where the ad SDK has them (the GDPR form in the EU) and, elsewhere, the US-state
    /// "do not sell or share" switch, which goes to the ads at once; the privacy policy and
    /// support when the build has them (<see cref="AppLinks"/>); the credits and the version.
    /// </summary>
    public sealed class SettingsScreen : MetaScreen
    {
        private readonly Profile profile;
        private readonly IAdService ads;
        private Action refresh;
        private Button privacy;
        private VisualElement doNotSell;
        private Label credits;

        public SettingsScreen(Profile profile, IAdService ads)
        {
            this.profile = profile;
            this.ads = ads;
        }

        /// <summary>Raised after a setting changed.</summary>
        public event Action Changed;

        /// <summary>Raised when the player switched reminders on, before <see cref="Changed"/>.</summary>
        public event Action RemindersOn;

        /// <summary>Raised after the player picked another language; <see cref="Texts.Language"/> is already set.</summary>
        public event Action LanguageChanged;

        protected override VisualElement Build()
        {
            var root = ScreenKit.Panel(Texts.Settings, Close, out var subtitle, out var body);
            subtitle.text = Texts.SavedRightAway;
            refresh = null;
            body.Add(LinkRow(Texts.LanguageRow, Texts.Name(Texts.Language), SwitchLanguage));
            body.Add(Row(Texts.Sound, Texts.SoundEffects, () => profile.Sound, on => profile.Sound = on));
            body.Add(Row(Texts.Music, Texts.MusicWhat, () => profile.Music, on => profile.Music = on));
            body.Add(Row(Texts.Vibration, Texts.VibrationWhen, () => profile.Haptics, on => profile.Haptics = on));
            body.Add(Row(Texts.ColorMarks, Texts.ColorMarksWhat, () => profile.ColorMarks, on => profile.ColorMarks = on));
            body.Add(Row(Texts.CalmMotion, Texts.CalmMotionWhat, () => profile.CalmMotion ?? SystemMotion.Reduced(), on => profile.CalmMotion = on));
            body.Add(Row(Texts.LargeText, Texts.LargeTextWhat, () => TextSize.On(profile.LargeText, SystemText.Scale()), on => profile.LargeText = on));
            body.Add(Row(Texts.RemindersRow, Texts.RemindersWhat, () => profile.Reminders, on =>
            {
                profile.Reminders = on;
                if (on) RemindersOn?.Invoke();
            }));
            body.Add(Row(Texts.Statistics, Texts.StatisticsWhat,
                () => profile.AnalyticsConsent == true, on => profile.AnalyticsConsent = on));
            doNotSell = Row(Texts.DoNotSell, Texts.DoNotSellWhat, () => profile.DoNotSell == true, on =>
            {
                profile.DoNotSell = on;
                ads.SetDoNotSell(on);
            });
            body.Add(doNotSell);
            var links = AppLinks.Current;
            if (links.HasPrivacyPolicy) body.Add(LinkRow(Texts.PrivacyPolicy, Texts.PrivacyPolicyWhat, links.OpenPrivacyPolicy));
            if (links.HasSupport) body.Add(LinkRow(Texts.Contact, links.supportEmail, links.EmailSupport));
            body.Add(LinkRow(Texts.CreditsRow, Texts.CreditsWhat, () =>
                credits.style.display = credits.resolvedStyle.display == DisplayStyle.None ? DisplayStyle.Flex : DisplayStyle.None));
            credits = ScreenKit.Paragraph(Texts.Credits, 13);
            credits.style.display = DisplayStyle.None;
            body.Add(credits);
            privacy = ScreenKit.Link(Texts.AdPrivacy, () => ads.ShowPrivacyChoices(() => { }));
            body.Add(privacy);
            var version = Text(Texts.Version(Application.version, TestBuild.On), BodyBoldFont, 12, new Color(1, 1, 1, .7f));
            version.style.marginTop = 8;
            body.Add(version);
            return root;
        }

        // A tap goes on to the next language, kept in the save over the phone's.
        private void SwitchLanguage()
        {
            Texts.Language = Texts.Next(Texts.Language);
            profile.Language = Texts.Language;
            LanguageChanged?.Invoke();
        }

        protected override void Refresh()
        {
            refresh?.Invoke();
            privacy.style.display = ads.HasPrivacyChoices ? DisplayStyle.Flex : DisplayStyle.None;
            doNotSell.style.display = ads.HasDoNotSell ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // A lavender row that opens something: a name and a line under it, an arrow on the right.
        private static VisualElement LinkRow(string name, string detail, Action open)
        {
            var row = RowPill(name, detail);
            row.clicked += open;
            var arrow = Text("›", DisplayFont, 30, Ink);
            arrow.style.marginRight = 6;
            arrow.style.flexShrink = 0;
            row.Add(arrow);
            return row;
        }

        // A lavender row: a name and a line under it on the left, a switch on the right.
        private VisualElement Row(string name, string detail, Func<bool> get, Action<bool> set)
        {
            var row = Speech.Switch(RowPill(name, detail), get);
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
            row.style.minHeight = 66; // Grows when larger text wraps the line under the name.
            row.style.paddingTop = row.style.paddingBottom = 6;
            row.style.marginBottom = 12;
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.style.flexShrink = 1;
            words.style.flexGrow = 1; // All the room left: sized to its text, a short line wrapped for a fraction of a unit.
            words.style.marginRight = 10;
            var title = Text(name, DisplayFont, 20, Ink);
            title.style.unityTextAlign = TextAnchor.MiddleLeft;
            var line = Text(detail, BodyBoldFont, 12, new Color(Ink.r, Ink.g, Ink.b, .7f));
            line.style.unityTextAlign = TextAnchor.MiddleLeft;
            line.style.whiteSpace = WhiteSpace.Normal;
            words.Add(title);
            words.Add(line);
            row.Add(words);
            return row;
        }
    }
}
