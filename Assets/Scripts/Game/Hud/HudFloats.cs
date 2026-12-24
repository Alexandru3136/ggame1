using System;
using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The HUD's top layer of short-lived things, as in the mockup: texts that rise and fade over
    /// the board ("+3" with a coin for a basket, a gold "Combo x2!", "Miau?" for a crate that wakes),
    /// and coins that fly in an arc to the coins pill when a level is won. Positions are layout units.
    /// </summary>
    internal sealed class HudFloats
    {
        private const float FloatTime = .9f, RiseBy = 36, CoinRise = 22, BoxWidth = 220, BoxHeight = 44, EdgeGap = 8;
        private const float CoinTime = .55f, CoinGap = .06f, CoinSize = 26, ArcHeight = 70;
        private static readonly Color Outline = new Color(.16f, .08f, .35f, .7f), ComboGold = new Color(1, .82f, .25f);

        private sealed class Item
        {
            public VisualElement Element;
            public float Clock, Duration;
            public Vector2 From, To;
            public bool Flies, Gone;
            public Action Landed;
            public Item Replaces; // An older combo text, dropped once this one shows.
        }

        public readonly VisualElement Layer = new VisualElement { pickingMode = PickingMode.Ignore };
        private readonly List<Item> items = new List<Item>();
        private Item lastCombo;

        public HudFloats() => Place(Layer, 0, 0, 0, 0);

        private static float Rise(float by) => Motion.Calm ? 0 : by; // With reduce motion texts fade where they are.

        /// <summary>A text that rises from <paramref name="at"/> and fades, after <paramref name="delay"/> seconds.</summary>
        public void Text(string text, Vector2 at, bool combo, float delay = 0)
        {
            var label = HudStyle.Text(text, DisplayFont, combo ? 34 : 22, combo ? ComboGold : Color.white);
            Outlined(label);
            var item = Add(Box(label), at, at + Vector2.down * Rise(RiseBy), FloatTime, delay, false, null);
            if (!combo) return;
            item.Replaces = lastCombo; // Quick clears would stack their combos into an unreadable pile.
            lastCombo = item;
        }

        /// <summary>Drops every rising text, for the won card; flying coins keep going.</summary>
        public void ClearTexts()
        {
            foreach (var item in items) if (!item.Flies) item.Element.RemoveFromHierarchy();
            items.RemoveAll(item => !item.Flies);
            lastCombo = null;
        }

        /// <summary>"+<paramref name="coins"/>" with a coin, rising from <paramref name="at"/>.</summary>
        public void Coins(int coins, Vector2 at, float delay = 0)
        {
            var row = Box(Icon(HudIcon.Coin, 22));
            var label = HudStyle.Text($"+{coins}", DisplayFont, 22);
            label.style.marginLeft = 4;
            Outlined(label);
            row.Add(label);
            Add(row, at, at + Vector2.down * Rise(CoinRise), FloatTime, delay, false, null); // Stops short of the belt's cats.
        }

        /// <summary>
        /// <paramref name="count"/> coins fly one after another from <paramref name="from"/> to
        /// <paramref name="to"/>; <paramref name="landed"/> gets how many have arrived.
        /// </summary>
        public void Fly(Vector2 from, Vector2 to, int count, Action<int> landed)
        {
            for (var i = 0; i < count; i++)
            {
                var arrived = i + 1;
                var coin = Icon(HudIcon.Coin, CoinSize);
                coin.style.position = Position.Absolute;
                Add(coin, from, to, CoinTime, i * CoinGap, true, () => landed(arrived));
            }
        }

        public void Step(float dt)
        {
            for (var i = items.Count - 1; i >= 0; i--)
            {
                var item = items[i];
                if (item.Gone)
                {
                    item.Element.RemoveFromHierarchy();
                    items.RemoveAt(i);
                    continue;
                }
                item.Clock += dt;
                var t = Mathf.Clamp01(item.Clock / item.Duration);
                var s = item.Element.style;
                s.display = item.Clock < 0 ? DisplayStyle.None : DisplayStyle.Flex;
                if (item.Clock < 0) continue;
                if (item.Replaces != null)
                {
                    item.Replaces.Gone = true;
                    item.Replaces = null;
                }
                Vector2 at;
                if (item.Flies) at = Vector2.Lerp(item.From, item.To, Tween.EaseOut(t)) + Vector2.down * ArcHeight * Tween.Arc(t);
                else
                {
                    at = Vector2.Lerp(item.From, item.To, Tween.Rise(t));
                    at.x = KeepInside(item.Element, at.x);
                    s.opacity = Tween.Fade(t);
                }
                var size = item.Flies ? new Vector2(CoinSize, CoinSize) : new Vector2(BoxWidth, BoxHeight);
                s.left = at.x - size.x / 2;
                s.top = at.y - size.y / 2;
                if (t < 1) continue;
                item.Element.RemoveFromHierarchy();
                items.RemoveAt(i);
                item.Landed?.Invoke();
            }
        }

        // Moves a text's middle in from the screen edges, so all of it shows.
        private float KeepInside(VisualElement box, float x)
        {
            var half = EdgeGap;
            foreach (var child in box.Children()) half += (child.layout.width + child.resolvedStyle.marginLeft) / 2;
            var width = Layer.layout.width;
            return float.IsNaN(half) || float.IsNaN(width) || width < 2 * half ? x : Mathf.Clamp(x, half, width - half);
        }

        private Item Add(VisualElement element, Vector2 from, Vector2 to, float duration, float delay, bool flies, Action landed)
        {
            element.style.display = DisplayStyle.None;
            Layer.Add(element);
            var item = new Item { Element = element, Clock = -delay, Duration = duration, From = from, To = to, Flies = flies, Landed = landed };
            items.Add(item);
            return item;
        }

        // A fixed-size, centred row, so the text's middle sits on its point whatever its width.
        private static VisualElement Box(VisualElement first)
        {
            var box = new VisualElement { pickingMode = PickingMode.Ignore };
            box.style.position = Position.Absolute;
            box.style.width = BoxWidth;
            box.style.height = BoxHeight;
            box.style.flexDirection = FlexDirection.Row;
            box.style.justifyContent = Justify.Center;
            box.style.alignItems = Align.Center;
            box.Add(first);
            return box;
        }

        private static void Outlined(Label label)
        {
            label.style.unityTextOutlineWidth = 1.2f;
            label.style.unityTextOutlineColor = Outline;
        }
    }
}
