using System;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements;

namespace CatConveyor.Game
{
    /// <summary>
    /// What the screen reader (<see cref="ScreenReader"/>) is told about an element beyond the words drawn
    /// in it: the name of a button that shows only an icon, the state of a switch, or that the element is
    /// decoration to skip. Kept beside the elements, so it goes when they do.
    /// </summary>
    public static class Speech
    {
        private sealed class Notes
        {
            public Func<string> Name;
            public Func<bool> On;
            public bool Hidden;
        }

        private static readonly ConditionalWeakTable<VisualElement, Notes> All = new ConditionalWeakTable<VisualElement, Notes>();

        /// <summary>Names <paramref name="element"/>, read in place of the words drawn in it.</summary>
        public static T Name<T>(T element, string name) where T : VisualElement => Name(element, () => name);

        /// <summary>Names <paramref name="element"/> with words that change, such as a booster's count.</summary>
        public static T Name<T>(T element, Func<string> name) where T : VisualElement
        {
            All.GetOrCreateValue(element).Name = name;
            return element;
        }

        /// <summary>Makes <paramref name="element"/> a switch, read as on or off.</summary>
        public static T Switch<T>(T element, Func<bool> on) where T : VisualElement
        {
            All.GetOrCreateValue(element).On = on;
            return element;
        }

        /// <summary>Leaves <paramref name="element"/> and what it holds unread.</summary>
        public static T Hide<T>(T element) where T : VisualElement
        {
            All.GetOrCreateValue(element).Hidden = true;
            return element;
        }

        public static string NameOf(VisualElement element) =>
            All.TryGetValue(element, out var notes) ? notes.Name?.Invoke() : null;

        public static bool? IsOn(VisualElement element) =>
            All.TryGetValue(element, out var notes) ? notes.On?.Invoke() : null;

        public static bool IsHidden(VisualElement element) => All.TryGetValue(element, out var notes) && notes.Hidden;
    }
}
