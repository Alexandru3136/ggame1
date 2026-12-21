using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// "PE BANDĂ x / y" over the middle of the belt. While the belt is full with no drop it turns red, a bar
    /// along its lower edge shows how much of the lap is left before the level is lost, and it swells on each heartbeat
    /// (<see cref="FeedbackRules.Heartbeat"/>), in step with the vibration.
    /// </summary>
    public sealed class HudBelt
    {
        private const float Swell = .14f, SwellTime = .28f, BarRate = 8;
        private static readonly Color Calm = Hex(0x141246, .55f), Danger = Hex(0xd8344a, .95f);
        private static readonly Color Warm = Hex(0xff8a8a), Track = Hex(0x141246, .45f), Left = Hex(0xffd84a);

        public readonly VisualElement Root = new VisualElement { pickingMode = PickingMode.Ignore };
        private readonly Label text;
        private readonly VisualElement pill, bar, fill;
        private string last;
        private int lastTicks;
        private float shown = 1, swell;

        public HudBelt()
        {
            Place(Root, 0, 0, 0);
            Root.style.alignItems = Align.Center;
            // The pill holds the label and the bar: a Label with children stops sizing itself to its text.
            pill = new VisualElement { pickingMode = PickingMode.Ignore };
            pill.style.backgroundColor = Calm;
            pill.style.paddingLeft = pill.style.paddingRight = 12;
            pill.style.paddingTop = pill.style.paddingBottom = 3;
            Radius(pill, 99);
            Root.Add(pill);
            text = Text("", BodyFont, 13, grows: false);
            pill.Add(text);
            // The bar runs along the pill's lower edge, inside it: the gap between the belt's rows has no room under it.
            bar = new VisualElement { pickingMode = PickingMode.Ignore };
            bar.style.position = Position.Absolute;
            bar.style.left = bar.style.right = 14;
            bar.style.bottom = 2;
            bar.style.height = 3;
            bar.style.backgroundColor = Track;
            Radius(bar, 99);
            fill = new VisualElement { pickingMode = PickingMode.Ignore };
            fill.style.height = Length.Percent(100);
            fill.style.backgroundColor = Left;
            Radius(fill, 99);
            bar.Add(fill);
            pill.Add(bar);
        }

        /// <summary>Shows the belt's load and, while it is in danger, the lap left; call every frame.</summary>
        public void Refresh(GameSession session, float dt)
        {
            var load = session.Belt.Count;
            HudTopBar.Set(text, ref last, Texts.OnBelt(load, session.Capacity));
            var lap = session.Belt.SlotCount;
            var ticks = session.Status == GameStatus.Playing ? session.TicksWithoutDrop : 0;
            var danger = ticks > 0;
            pill.style.backgroundColor = danger ? Danger : Calm;
            text.style.color = !danger && load >= session.Capacity - 2 ? Warm : Color.white;
            bar.style.visibility = danger ? Visibility.Visible : Visibility.Hidden;
            // The bar eases down tick by tick, and starts full at each new danger.
            shown = danger ? Mathf.Lerp(shown, 1 - (float)ticks / lap, 1 - Mathf.Exp(-BarRate * dt)) : 1;
            fill.style.width = Length.Percent(shown * 100);
            if (ticks != lastTicks && FeedbackRules.Heartbeat(ticks, lap)) swell = SwellTime;
            lastTicks = ticks;
            swell = Mathf.Max(0, swell - dt);
            var k = swell / SwellTime;
            var scale = 1 + Swell * k * k;
            pill.style.scale = new Scale(new Vector2(scale, scale));
        }

        /// <summary>Centres the pill on <paramref name="y"/>, the belt's middle on the panel.</summary>
        public void MoveTo(float y) => Root.style.top = y - 13;
    }
}
