using System;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The game HUD in UI Toolkit, laid out as the mockup on a 360-unit-wide screen: the top bar
    /// (<see cref="HudTopBar"/>), the green boosters between the Collection and Capsules buttons,
    /// "PE BANDĂ x / y" over the belt, and the win and loss card (<see cref="HudPanel"/>). Boosters
    /// are greyed out while they would do nothing or cannot be paid for (<see cref="HudActions"/>).
    /// </summary>
    public sealed class HudView : MonoBehaviour
    {
        public const float Width = 360;

        private readonly HudActions actions = new HudActions();
        private VisualElement root, beltPill;
        private Label beltText;
        private string lastBelt;
        private HudTopBar top;
        private HudBooster[] boosters;
        private HudPanel panel;
        private HudFloats floats;
        private GameStatus lastStatus;

        public event Action Next, Retry, OpenCollection, OpenCapsules, OpenSettings;

        public event Action BasketsMoved
        {
            add => actions.BasketsMoved += value;
            remove => actions.BasketsMoved -= value;
        }

        public event Action<string> BoosterUsed
        {
            add => actions.BoosterUsed += value;
            remove => actions.BoosterUsed -= value;
        }

        /// <summary>Adds the HUD's document to <paramref name="host"/> with the panel settings the build made.</summary>
        public static HudView Create(GameObject host)
        {
            var settings = Resources.Load<PanelSettings>("Hud Panel");
            if (settings == null) settings = ScriptableObject.CreateInstance<PanelSettings>(); // Outside a CI build.
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int((int)Width, 740);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0; // Width: the layout is the mockup's 360 units across.
            var go = new GameObject("Hud");
            go.SetActive(false);
            go.transform.SetParent(host.transform, false);
            go.AddComponent<UIDocument>().panelSettings = settings;
            var hud = go.AddComponent<HudView>();
            go.SetActive(true);
            return hud;
        }

        private void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            root.pickingMode = PickingMode.Ignore;
            if (DisplayFont != null) root.style.unityFontDefinition = new StyleFontDefinition(DisplayFont);
            top = new HudTopBar(14 + SafeTop(), () => OpenSettings?.Invoke());
            root.Add(top.Root);
            root.Add(BoosterRow(112 + SafeTop()));
            beltPill = new VisualElement { pickingMode = PickingMode.Ignore };
            Place(beltPill, 0, 0, 0);
            beltPill.style.alignItems = Align.Center;
            beltText = Text("", BodyFont, 13);
            beltText.style.backgroundColor = Hex(0x141246, .55f);
            beltText.style.paddingLeft = beltText.style.paddingRight = 12;
            beltText.style.paddingTop = beltText.style.paddingBottom = 3;
            Radius(beltText, 99);
            beltPill.Add(beltText);
            root.Add(beltPill);
            panel = new HudPanel(() => Next?.Invoke(), actions.KeepGoing, () => Retry?.Invoke());
            root.Add(panel.Root);
            floats = new HudFloats();
            root.Add(floats.Layer);
        }

        /// <summary>Hides the HUD (and its taps) under an ad, a meta screen or a tutorial panel.</summary>
        public void Show(bool visible) => root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        /// <summary>True when a tap at an IMGUI position (top-left origin) lands on the HUD, not the board.</summary>
        public bool Blocks(Vector2 guiPosition)
        {
            if (root?.panel == null || root.resolvedStyle.display == DisplayStyle.None) return false;
            var picked = root.panel.Pick(RuntimePanelUtils.ScreenToPanel(root.panel, guiPosition));
            return picked != null && picked != root && root.Contains(picked);
        }

        public void Refresh(GameSession session, int level, LevelTier tier, Wallet wallet, int pending, IAdService ads, Camera view)
        {
            actions.Bind(session, wallet, ads);
            top.Refresh(level, tier, wallet.Coins, pending);
            var load = session.Belt.Count;
            HudTopBar.Set(beltText, ref lastBelt, $"PE BANDĂ  {load} / {session.Capacity}");
            beltText.style.color = load >= session.Capacity - 2 ? Hex(0xff8a8a) : Color.white;
            PlaceBeltPill(view);
            var playing = session.Status == GameStatus.Playing;
            foreach (var b in boosters)
            {
                var cost = Economy.Cost(b.Booster);
                var withCoins = wallet.CanAfford(cost);
                b.Show(playing && actions.CanUse(b.Booster) && (withCoins || ads.RewardedReady), withCoins, cost);
            }
            panel.Show(session.Status, level, actions.CanContinue);
            if (session.Status == lastStatus) return;
            lastStatus = session.Status;
            if (session.Status == GameStatus.Playing) top.Root.SendToBack();
            else top.Root.PlaceInFront(panel.Root); // The coins pill stays bright over the card, for the flying coins.
        }

        // Collection, the three boosters, Capsules: one centred row.
        private VisualElement BoosterRow(float y)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            Place(row, 0, y, 0);
            row.style.flexDirection = FlexDirection.Row;
            row.style.justifyContent = Justify.Center;
            row.style.alignItems = Align.FlexStart;
            boosters = new[]
            {
                new HudBooster(Booster.AddSlots, HudIcon.Slots, b => actions.Buy(b.Booster)),
                new HudBooster(Booster.Magnet, HudIcon.Magnet, b => actions.Buy(b.Booster)),
                new HudBooster(Booster.Shuffle, HudIcon.Shuffle, b => actions.Buy(b.Booster))
            };
            row.Add(NavButton("Colecție", HudIcon.Paw, Purple, () => OpenCollection?.Invoke()));
            foreach (var b in boosters)
            {
                b.Root.style.marginLeft = b.Root.style.marginRight = 2;
                row.Add(b.Root);
            }
            row.Add(NavButton("Capsule", HudIcon.Capsule, Pink, () => OpenCapsules?.Invoke()));
            return row;
        }

        private static VisualElement NavButton(string label, HudIcon icon, Color[] colors, Action clicked)
        {
            var button = Pill(Button(clicked), colors, 14, 5);
            button.style.width = 52;
            button.style.height = 62;
            button.style.marginLeft = button.style.marginRight = 3;
            button.Add(Icon(icon, 28));
            button.Add(Text(label, DisplayFont, 12));
            return button;
        }

        /// <summary>A text that rises and fades over <paramref name="world"/>, gold and bigger for a combo.</summary>
        public void FloatAt(string text, Vector3 world, Camera view, bool combo = false, float delay = 0)
        {
            if (ToPanel(view, world) is Vector2 at) floats.Text(text, at, combo, delay);
        }

        /// <summary>"+coins" with a coin, rising over <paramref name="world"/>.</summary>
        public void CoinsAt(int coins, Vector3 world, Camera view, float delay = 0)
        {
            if (ToPanel(view, world) is Vector2 at) floats.Coins(coins, at, delay);
        }

        /// <summary>The level paid <paramref name="coins"/>: shown on the won card, they fly to the coins pill, which counts them in as they land.</summary>
        public void Paid(int coins)
        {
            const int Flying = 8;
            floats.ClearTexts(); // The card speaks now.
            panel.Reward(coins);
            top.Hold(coins);
            // The card lays out on the next frames; the coins leave once it stands.
            root.schedule.Execute(() => floats.Fly(panel.RewardCoin.worldBound.center, top.CoinIcon.worldBound.center, Flying,
                landed => top.Landed(Tween.Paid(coins, Flying, landed)))).ExecuteLater(400);
        }

        private void Update() => floats?.Step(Time.deltaTime);

        // The belt pill sits over the middle of the belt, wherever the camera puts it.
        private void PlaceBeltPill(Camera view)
        {
            if (ToPanel(view, Shapes.World(new P2(0, MachineGeometry.BeltZ), MachineView.BeltTop + .1f)) is Vector2 at)
                beltPill.style.top = at.y - 13;
        }

        // A world point in layout units, or null before the panel or camera exist.
        private Vector2? ToPanel(Camera view, Vector3 world)
        {
            if (view == null || root.panel == null) return null;
            var screen = view.WorldToScreenPoint(world);
            return RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screen.x, Screen.height - screen.y));
        }

        // The notch or status bar inset at the top, in layout units.
        private static float SafeTop() => (Screen.height - Screen.safeArea.yMax) * Width / Mathf.Max(1, Screen.width);
    }
}
