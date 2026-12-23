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
    /// "PE BANDĂ x / y" over the belt (<see cref="HudBelt"/>), and the win and loss card (<see cref="HudPanel"/>). Boosters
    /// are greyed out while they would do nothing or cannot be paid for (<see cref="HudActions"/>).
    /// </summary>
    public sealed class HudView : MonoBehaviour
    {
        public const float Width = UiPanel.Width;

        private readonly HudActions actions = new HudActions();
        private VisualElement root, bars, row;
        private readonly HudBelt belt = new HudBelt();
        private HudTopBar top;
        private HudBooster[] boosters;
        private HudPanel panel;
        private HudFloats floats;
        private GameStatus lastStatus;
        private readonly HudTips tips = new HudTips();
        private VisualElement collection, capsules, collectionDot;

        public event Action Next, Retry, OpenCollection, OpenCapsules, OpenSettings, OpenStore, OpenMissions, OpenRoad;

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
            var go = new GameObject("Hud");
            go.SetActive(false);
            go.transform.SetParent(host.transform, false);
            go.AddComponent<UIDocument>().panelSettings = UiPanel.Settings();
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
            top = new HudTopBar(14, () => OpenSettings?.Invoke(), () => Open(Tutorial.Store, OpenStore), () => Open(Tutorial.Missions, OpenMissions),
                () => Open(Tutorial.Road, OpenRoad));
            // The bars stay over the machine on a tablet; the top bar has its own column, to come over the card.
            bars = UiPanel.Column(root);
            bars.Add(top.Root);
            UiPanel.Column(root).Add(row = BoosterRow());
            root.Add(belt.Root);
            root.Add(tips.Root);
            panel = new HudPanel(() => Next?.Invoke(), actions.KeepGoingWithCoins, actions.KeepGoing, () => Retry?.Invoke());
            root.Add(panel.Root);
            floats = new HudFloats();
            root.Add(floats.Layer);
        }

        /// <summary>Hides the HUD (and its taps) under an ad, a meta screen or a tutorial panel.</summary>
        public void Show(bool visible) => root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        /// <summary>True when a tap at a screen position with a top-left origin lands on the HUD, not the board.</summary>
        public bool Blocks(Vector2 guiPosition)
        {
            if (root?.panel == null || root.resolvedStyle.display == DisplayStyle.None) return false;
            var picked = root.panel.Pick(RuntimePanelUtils.ScreenToPanel(root.panel, guiPosition));
            return picked != null && picked != root && root.Contains(picked);
        }

        public void Refresh(GameSession session, int level, LevelTier tier, Profile profile, int pending, IAdService ads, Camera view)
        {
            var (wallet, held) = (profile.Wallet, profile.Boosters);
            actions.Bind(session, wallet, held, ads, profile.SeenTutorials);
            top.Refresh(level, tier, wallet.Coins, pending, Missions.Open(level), profile.Missions.AnythingToClaim || profile.PawWeek.Ready || profile.Festival.Ready,
                Chapters.Ready(profile.Reached, profile.ChapterPrizes));
            collectionDot.style.display = CollectionSets.AnyReady(profile.Collection, profile.Wardrobe) ? DisplayStyle.Flex : DisplayStyle.None;
            belt.Refresh(session, Time.deltaTime);
            row.style.top = RowTop;
            PlaceBeltPill(view);
            var playing = session.Status == GameStatus.Playing;
            foreach (var b in boosters)
            {
                var cost = Economy.Cost(b.Booster);
                var withCoins = wallet.CanAfford(cost);
                var count = held.Count(b.Booster);
                var free = actions.IsFree(b.Booster);
                b.Show(playing && actions.CanUse(b.Booster) && (free || count > 0 || withCoins || ads.RewardedReady), free, count, withCoins, cost);
            }
            tips.Step(session, level, profile, actions, boosters,
                screen => screen == Tutorial.Collection ? collection : screen == Tutorial.Capsules ? capsules : screen == Tutorial.Missions ? top.Missions : screen == Tutorial.Road ? top.Road : top.Store, Time.deltaTime);
            panel.Show(session.Status, level, actions.Offer, session.FuseOut);
            if (session.Status == lastStatus) return;
            lastStatus = session.Status;
            if (session.Status == GameStatus.Playing) bars.SendToBack();
            else bars.PlaceInFront(panel.Root); // The coins pill stays bright over the card, for the flying coins.
        }

        // Under the notch and the top bar, closer while nothing shows under that one.
        private float RowTop => UiPanel.SafeTop() + (top.Tall ? 112 : 78);

        /// <summary>Where the buttons end and the machine may begin, in layout units: a booster and the badge under it.</summary>
        public float BoardTop => RowTop + 76;

        // Collection, the three boosters, Capsules: one centred row.
        private VisualElement BoosterRow()
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            Place(row, 0, null, 0);
            row.style.flexDirection = FlexDirection.Row;
            row.style.justifyContent = Justify.Center; row.style.alignItems = Align.FlexStart;
            boosters = new[]
            {
                new HudBooster(Booster.AddSlots, HudIcon.Slots, b => actions.Buy(b.Booster)),
                new HudBooster(Booster.Magnet, HudIcon.Magnet, b => actions.Buy(b.Booster)),
                new HudBooster(Booster.Shuffle, HudIcon.Shuffle, b => actions.Buy(b.Booster))
            };
            row.Add(collection = NavButton(Texts.CollectionButton, HudIcon.Paw, Purple, () => Open(Tutorial.Collection, OpenCollection)));
            collection.Add(collectionDot = HudTopBar.Dot());
            foreach (var b in boosters)
            {
                b.Root.style.marginLeft = b.Root.style.marginRight = 2;
                row.Add(b.Root);
            }
            row.Add(capsules = NavButton(Texts.CapsulesButton, HudIcon.Capsule, Pink, () => Open(Tutorial.Capsules, OpenCapsules)));
            return row;
        }

        // Opening a meta screen ends its arrow.
        private void Open(Tutorial screen, Action open)
        {
            tips.Opened(screen);
            open?.Invoke();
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

        /// <summary>
        /// The level paid <paramref name="coins"/>: shown on the won card, they fly to the coins pill, which
        /// counts them in as they land. <paramref name="bonus"/>, if any, is a line under them (a win streak's booster).
        /// </summary>
        public void Paid(int coins, string bonus = null)
        {
            const int Flying = 8;
            floats.ClearTexts(); // The card speaks now.
            panel.Reward(coins, bonus);
            top.Hold(coins);
            // The card lays out on the next frames; the coins leave once it stands.
            root.schedule.Execute(() => floats.Fly(panel.RewardCoin.worldBound.center, top.CoinIcon.worldBound.center, Flying,
                landed => top.Landed(Tween.Paid(coins, Flying, landed)))).ExecuteLater(400);
        }

        /// <summary>Puts the words built once into the current language; the rest follow on their next refresh.</summary>
        public void Relabel()
        {
            collection.Q<Label>().text = Texts.CollectionButton;
            capsules.Q<Label>().text = Texts.CapsulesButton;
        }

        private void Update() => floats?.Step(Time.deltaTime);

        // The belt pill sits over the middle of the belt, wherever the camera puts it.
        private void PlaceBeltPill(Camera view)
        {
            if (ToPanel(view, Shapes.World(new P2(0, MachineGeometry.BeltZ), MachineView.BeltTop + .1f)) is Vector2 at)
                belt.MoveTo(at.y);
        }

        private Vector2? ToPanel(Camera view, Vector3 world) => UiPanel.ToPanel(root, view, world);
    }
}
