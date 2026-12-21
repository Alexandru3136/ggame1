using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine.UIElements;

namespace CatConveyor.Game
{
    public sealed partial class ScreenReader
    {
        /// <summary>One thing the screen reader can land on, in reading order.</summary>
        private readonly struct Item
        {
            public readonly VisualElement Element;
            public readonly SpokenRole Role;
            public readonly string Label;
            public readonly bool? On;
            public readonly bool Disabled;

            public Item(VisualElement element, SpokenRole role, string label, bool? on, bool disabled)
            {
                Element = element;
                Role = role;
                Label = label;
                On = on;
                Disabled = disabled;
            }
        }

        /// <summary>
        /// What the panel shows, in drawing order: buttons (named by their words, or by <see cref="Speech"/>)
        /// and the texts outside them. A painted, screen-sized element that takes taps (a card's dimmer,
        /// a screen, the simulated ad) drops all drawn before it, since the player cannot reach it.
        /// </summary>
        /// <param name="cover">The last such element, or null: when it changes, a new screen is up.</param>
        private static List<Item> Collect(VisualElement tree, out VisualElement cover)
        {
            var items = new List<Item>();
            cover = null;
            var size = tree.layout.size;
            foreach (var document in tree.Children()) Walk(document, items, size, true, ref cover);
            return items;
        }

        private static void Walk(VisualElement element, List<Item> items, UnityEngine.Vector2 screen, bool top, ref VisualElement cover)
        {
            if (!Shown(element) || Speech.IsHidden(element)) return;
            var bounds = element.worldBound;
            if (!top && element.pickingMode == PickingMode.Position && Painted(element)
                && Spoken.Covers(bounds.width, bounds.height, screen.x, screen.y))
            {
                items.Clear();
                cover = element;
            }
            var name = Speech.NameOf(element);
            if (element is Button)
            {
                var words = new List<string>();
                if (name == null) Words(element, words);
                var on = Speech.IsOn(element);
                items.Add(new Item(element, on == null ? SpokenRole.Button : SpokenRole.Toggle,
                    name ?? Spoken.Join(words), on, !element.enabledInHierarchy));
                return;
            }
            var text = name ?? (element as Label)?.text;
            if (Spoken.Join(new[] { text }).Length > 0) items.Add(new Item(element, SpokenRole.Text, Spoken.Join(new[] { text }), null, false));
            if (name != null) return;
            foreach (var child in element.Children()) Walk(child, items, screen, false, ref cover);
        }

        // The words drawn in a button, in drawing order: its labels, and the names of what it holds.
        private static void Words(VisualElement element, List<string> words)
        {
            foreach (var child in element.Children())
            {
                if (!Shown(child) || Speech.IsHidden(child)) continue;
                var name = Speech.NameOf(child);
                if (name != null) words.Add(name);
                else
                {
                    if (child is Label label) words.Add(label.text);
                    Words(child, words);
                }
            }
        }

        // A dimmer or a card has a color or a picture; a layout box holding others has neither.
        private static bool Painted(VisualElement element) =>
            element.resolvedStyle.backgroundColor.a > .05f || element.resolvedStyle.backgroundImage.texture != null;

        private static bool Shown(VisualElement element)
        {
            var style = element.resolvedStyle;
            return style.display != DisplayStyle.None && style.visibility == Visibility.Visible && style.opacity > .05f;
        }
    }
}
