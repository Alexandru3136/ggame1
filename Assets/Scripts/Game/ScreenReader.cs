using System.Collections.Generic;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
#if UNITY_6000_0_OR_NEWER
using UnityEngine.Accessibility;
#endif

namespace CatConveyor.Game
{
    /// <summary>
    /// TalkBack and VoiceOver for the game's screens. UI Toolkit is not read by itself, so while a screen
    /// reader is on this mirrors what the panel shows (<see cref="Collect"/>) into Unity 6's accessibility
    /// hierarchy a few times a second: buttons, switches and texts in drawing order, each at its place on
    /// the screen. A double tap presses the button; landing on one in a scrolled list scrolls it into
    /// view. The board itself is not read: the crates are sprites, not UI. Does nothing before Unity 6.
    /// </summary>
    public sealed partial class ScreenReader : MonoBehaviour
    {
        private UIDocument document;
#if UNITY_6000_0_OR_NEWER
        private const float Every = .4f;
        private float wait;
        private static ScreenReader current;
        private readonly AccessibilityHierarchy hierarchy = new AccessibilityHierarchy();
        private readonly List<(VisualElement Element, SpokenRole Role, AccessibilityNode Node)> shown =
            new List<(VisualElement, SpokenRole, AccessibilityNode)>();
        private VisualElement cover;
#endif

        /// <summary>Reads the panel that <paramref name="anyDocument"/> is on (all the game's documents share one).</summary>
        public static ScreenReader Create(GameObject host, UIDocument anyDocument)
        {
            var reader = host.AddComponent<ScreenReader>();
            reader.document = anyDocument;
            return reader;
        }

        /// <summary>Has the screen reader say <paramref name="text"/> now, as for a toast; nothing while it is off.</summary>
        public static void Announce(string text)
        {
#if UNITY_6000_0_OR_NEWER
            if (current != null && AssistiveSupport.isScreenReaderEnabled && !string.IsNullOrWhiteSpace(text))
                AssistiveSupport.notificationDispatcher.SendAnnouncement(text);
#endif
        }

#if UNITY_6000_0_OR_NEWER
        private void OnEnable()
        {
            current = this;
            AssistiveSupport.screenReaderStatusChanged += StatusChanged;
        }

        private void OnDisable()
        {
            AssistiveSupport.screenReaderStatusChanged -= StatusChanged;
            if (AssistiveSupport.activeHierarchy == hierarchy) AssistiveSupport.activeHierarchy = null;
            if (current == this) current = null;
        }

        // Turned on, the reader gets the hierarchy again (Unity drops it when the reader is turned off).
        private void StatusChanged(bool on)
        {
            shown.Clear();
            hierarchy.Clear();
            wait = 0;
            if (on) Debug.Log("Screen reader on.");
        }

        private void Update()
        {
            var panel = document != null ? document.rootVisualElement?.panel : null;
            if (!AssistiveSupport.isScreenReaderEnabled || panel == null) return;
            if ((wait -= Time.unscaledDeltaTime) > 0) return;
            wait = Every;
            Mirror(Collect(panel.visualTree, out var top), top);
            if (AssistiveSupport.activeHierarchy != hierarchy) AssistiveSupport.activeHierarchy = hierarchy;
        }

        // The same things in the same order only change their words or state; anything else builds the
        // hierarchy again and tells the reader, which starts from the top when a new screen covers the rest.
        private void Mirror(List<Item> items, VisualElement top)
        {
            if (Same(items))
            {
                for (var i = 0; i < items.Count; i++) Refresh(shown[i].Node, items[i]);
                return;
            }
            hierarchy.Clear();
            shown.Clear();
            foreach (var item in items)
            {
                var node = hierarchy.AddNode(item.Label);
                var element = item.Element;
                node.role = item.Role == SpokenRole.Toggle ? AccessibilityRole.Toggle
                    : item.Role == SpokenRole.Button ? AccessibilityRole.Button : AccessibilityRole.StaticText;
                node.frameGetter = () => Frame(element);
                if (element is Button button) node.invoked += () => Press(button);
                node.focusChanged += (_, focused) => { if (focused) Reveal(element); };
                Refresh(node, item);
                shown.Add((element, item.Role, node));
            }
            if (top != cover) AssistiveSupport.notificationDispatcher.SendScreenChanged(null);
            else AssistiveSupport.notificationDispatcher.SendLayoutChanged(null);
            cover = top;
        }

        private bool Same(List<Item> items)
        {
            if (items.Count != shown.Count) return false;
            for (var i = 0; i < items.Count; i++)
                if (items[i].Element != shown[i].Element || items[i].Role != shown[i].Role) return false;
            return true;
        }

        private static void Refresh(AccessibilityNode node, Item item)
        {
            if (node.label != item.Label) node.label = item.Label;
            var value = item.On == null ? null : item.On.Value ? Texts.SwitchOn : Texts.SwitchOff;
            if (node.value != value) node.value = value;
            var state = item.Disabled ? AccessibilityState.Disabled : item.On == true ? AccessibilityState.Selected : AccessibilityState.None;
            if (node.state != state) node.state = state;
        }

        // The element's place in screen pixels, from the top left, as the reader wants it.
        private static Rect Frame(VisualElement element)
        {
            if (element.panel == null) return Rect.zero;
            var bounds = element.worldBound;
            var scale = element.panel.scaledPixelsPerPoint;
            return new Rect(bounds.position * scale, bounds.size * scale);
        }

        private static bool Press(Button button)
        {
            if (!button.enabledInHierarchy) return false;
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
            return true;
        }

        private static void Reveal(VisualElement element) => element.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(element);
#endif
    }
}
