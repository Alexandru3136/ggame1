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
    /// The HUD's top layer: coins that fly in an arc to the coins pill when a level is won. Nothing is written over the
    /// board while a level plays. Positions are layout units.
    /// </summary>
    internal sealed class HudFloats
    {
        private const float CoinTime = .55f, CoinGap = .06f, CoinSize = 26, ArcHeight = 70;

        private sealed class Item
        {
            public VisualElement Element;
            public float Clock;
            public Vector2 From, To;
            public Action Landed;
        }

        public readonly VisualElement Layer = new VisualElement { pickingMode = PickingMode.Ignore };
        private readonly List<Item> items = new List<Item>();

        public HudFloats() => Place(Layer, 0, 0, 0, 0);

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
                coin.style.display = DisplayStyle.None;
                Layer.Add(coin);
                items.Add(new Item { Element = coin, Clock = -i * CoinGap, From = from, To = to, Landed = () => landed(arrived) });
            }
        }

        public void Step(float dt)
        {
            for (var i = items.Count - 1; i >= 0; i--)
            {
                var item = items[i];
                item.Clock += dt;
                var t = Mathf.Clamp01(item.Clock / CoinTime);
                var s = item.Element.style;
                s.display = item.Clock < 0 ? DisplayStyle.None : DisplayStyle.Flex;
                if (item.Clock < 0) continue;
                var at = Vector2.Lerp(item.From, item.To, Tween.EaseOut(t)) + Vector2.down * ArcHeight * Tween.Arc(t);
                s.left = at.x - CoinSize / 2;
                s.top = at.y - CoinSize / 2;
                if (t < 1) continue;
                item.Element.RemoveFromHierarchy();
                items.RemoveAt(i);
                item.Landed();
            }
        }
    }
}
