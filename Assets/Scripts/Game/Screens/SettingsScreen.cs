using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>Settings: sound, vibrations and analytics on or off, saved with the profile.</summary>
    public sealed class SettingsScreen : MetaScreen
    {
        private readonly Profile profile;
        private Action refresh;

        public SettingsScreen(Profile profile) => this.profile = profile;

        /// <summary>Raised after a setting changed.</summary>
        public event Action Changed;

        protected override VisualElement Build()
        {
            var root = ScreenKit.Panel("Setări", Close, out var subtitle, out var body);
            subtitle.text = "Se salvează pe loc";
            refresh = null;
            body.Add(Row("Sunet", "Muzica și efectele", () => profile.Sound, on => profile.Sound = on));
            body.Add(Row("Vibrații", "La deschideri, combo și câștig", () => profile.Haptics, on => profile.Haptics = on));
            body.Add(Row("Statistici de joc", "Date despre niveluri, fără nume sau contact",
                () => profile.AnalyticsConsent == true, on => profile.AnalyticsConsent = on));
            return root;
        }

        protected override void Refresh() => refresh?.Invoke();

        // A lavender row: a name and a line under it on the left, a switch on the right.
        private VisualElement Row(string name, string detail, Func<bool> get, Action<bool> set)
        {
            var row = Pill(Button(null), new[] { Lavender1, Lavender2, Lavender3 }, 16, 4);
            row.style.flexDirection = FlexDirection.Row;
            row.style.justifyContent = Justify.SpaceBetween;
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
    }
}
