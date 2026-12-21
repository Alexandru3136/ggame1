using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The UI Toolkit document over the HUD: the open <see cref="MetaScreen"/>, a short message
    /// ("toast"), the first-tap arrow of the tutorial, the simulated banner and, on top of everything,
    /// the simulated store sheet and ad.
    /// </summary>
    public sealed class ScreenHost : MonoBehaviour
    {
        private VisualElement root, screens, hint;
        private Label toast, hintText, banner;
        private AdCard ad;
        private PurchaseCard purchase;
        private float toastLeft;

        /// <summary>Adds the document to <paramref name="host"/>, drawn over the HUD's.</summary>
        public static ScreenHost Create(GameObject host)
        {
            var go = new GameObject("Screens");
            go.SetActive(false);
            go.transform.SetParent(host.transform, false);
            var document = go.AddComponent<UIDocument>();
            document.panelSettings = UiPanel.Settings();
            document.sortingOrder = 1;
            var screenHost = go.AddComponent<ScreenHost>();
            go.SetActive(true);
            return screenHost;
        }

        private void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            root.pickingMode = PickingMode.Ignore;
            Place(root, 0, 0, 0, 0);
            screens = Layer();
            hint = new VisualElement { pickingMode = PickingMode.Ignore };
            Place(hint, 0, 0);
            hint.style.width = 240;
            hint.style.alignItems = Align.Center;
            hintText = Text("", DisplayFont, 22);
            Outlined(hintText);
            hint.Add(hintText);
            hint.Add(Arrow());
            hint.style.display = DisplayStyle.None;
            root.Add(hint);
            toast = Text("", BodyFont, 13);
            Place(toast, 30, 214, 30);
            toast.style.whiteSpace = WhiteSpace.Normal;
            toast.style.backgroundColor = Hex(0x141246, .92f);
            toast.style.paddingLeft = toast.style.paddingRight = 14;
            toast.style.paddingTop = toast.style.paddingBottom = 8;
            Radius(toast, 12);
            toast.style.display = DisplayStyle.None;
            root.Add(toast);
            banner = Text(Texts.SimulatedBanner, BodyFont, 13, Hex(0x5a6180));
            Place(banner, 0, null, 0, 0);
            banner.style.backgroundColor = Hex(0xe4e7f2);
            banner.style.display = DisplayStyle.None;
            root.Add(banner);
            Cards();
        }

        /// <summary>Puts the words built once into the current language: the banner and the simulated store and ad.</summary>
        public void Relabel()
        {
            banner.text = Texts.SimulatedBanner;
            purchase.Root.RemoveFromHierarchy();
            ad.Root.RemoveFromHierarchy();
            Cards();
        }

        private void Cards()
        {
            purchase = new PurchaseCard();
            root.Add(purchase.Root);
            ad = new AdCard();
            root.Add(ad.Root);
        }

        /// <summary>Opens <paramref name="screen"/>; the result stays true while it is open, and removes it once closed.</summary>
        public Func<bool> Show(MetaScreen screen)
        {
            if (screen == null) return null;
            screens.Add(screen.Root);
            screen.Open();
            return () =>
            {
                if (screen.IsOpen) return true;
                screen.Root.RemoveFromHierarchy();
                return false;
            };
        }

        /// <summary>A short message for two seconds.</summary>
        public void Toast(string text) => Toast(text, 2.2f);

        /// <summary>A message for <paramref name="seconds"/>.</summary>
        public void Toast(string text, float seconds)
        {
            toast.text = text;
            toast.style.display = DisplayStyle.Flex;
            ScreenReader.Announce(text);
            toastLeft = seconds;
        }

        /// <summary>Shows the first-tap arrow over <paramref name="world"/> with <paramref name="text"/>, or hides it when null.</summary>
        public void Hint(string text, Vector3 world, Camera view)
        {
            var at = text == null ? null : UiPanel.ToPanel(root, view, world);
            hint.style.display = at == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (at == null) return;
            hintText.text = text.Length > 0 ? text : "-"; // Hidden but kept, so the arrow stays at the same spot.
            hintText.style.visibility = text.Length > 0 ? Visibility.Visible : Visibility.Hidden;
            hint.style.left = at.Value.x - 120;
            hint.style.top = at.Value.y - 95; // The arrow's point stops just above the crate.
        }

        /// <summary>Keeps the simulated ad, the store sheet and the toast current; call every frame.</summary>
        public void Step(FakeAdService ads, FakePurchaseService store, float dt)
        {
            ad.Refresh(ads);
            purchase.Refresh(store);
            var height = ads.BannerHeight * UiPanel.UnitsPerPixel;
            banner.style.display = height > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            banner.style.height = height;
            banner.style.bottom = UiPanel.SafeBottom(); // Where MAX puts a real one: inside the safe area.
            if (toastLeft <= 0) return;
            toastLeft -= Mathf.Min(dt, .1f); // A slow frame (a level being built) must not eat the message.
            if (toastLeft <= 0) toast.style.display = DisplayStyle.None;
        }

        private VisualElement Layer()
        {
            var layer = new VisualElement { pickingMode = PickingMode.Ignore };
            Place(layer, 0, 0, 0, 0);
            root.Add(layer);
            return layer;
        }

        private static void Outlined(Label label)
        {
            label.style.unityTextOutlineWidth = 1.2f;
            label.style.unityTextOutlineColor = new Color(.16f, .08f, .35f, .7f);
        }

        /// <summary>A white triangle with a soft dark edge, pointing down at a crate, or <paramref name="up"/> at a button.</summary>
        internal static VisualElement Arrow(bool up = false)
        {
            const int size = 64;
            var pixels = new uint[size * size];
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var half = (up ? y + 1 : size - y) * .5f; // Wide at the top (bottom when up), a point at the other end.
                var d = Mathf.Abs(x + .5f - size / 2f);
                pixels[y * size + x] = d < half - 3 ? 0xffffffffu : d < half ? 0x2a1f6bb0u : 0u;
            }
            var arrow = new VisualElement { pickingMode = PickingMode.Ignore };
            arrow.style.width = 40;
            arrow.style.height = 40;
            arrow.style.backgroundImage = new StyleBackground(PixelTexture.Make(pixels, size, up ? "Hint arrow up" : "Hint arrow"));
            return arrow;
        }
    }
}
