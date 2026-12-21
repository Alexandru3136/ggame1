using System;
using CatConveyor.Core;
using UnityEngine.UIElements;

namespace CatConveyor.Game
{
    /// <summary>
    /// A body-text label drawn at the text size (<see cref="TextSize"/>): set when it joins a screen, and
    /// again on every screen shown when the size changes, so the Settings switch shows at once.
    /// </summary>
    public sealed class BodyLabel : Label
    {
        private static float factor = 1;
        private static event Action Resized;
        private readonly float size;

        public BodyLabel(string text, float size) : base(text)
        {
            this.size = size;
            Apply();
            RegisterCallback<AttachToPanelEvent>(_ => { Resized += Apply; Apply(); });
            RegisterCallback<DetachFromPanelEvent>(_ => Resized -= Apply);
        }

        /// <summary>How much larger body text is drawn now (<see cref="TextSize.Factor"/>).</summary>
        public static float Factor
        {
            get => factor;
            set
            {
                if (value == factor) return;
                factor = value;
                Resized?.Invoke();
            }
        }

        private void Apply() => style.fontSize = TextSize.Scaled(size, factor);
    }
}
