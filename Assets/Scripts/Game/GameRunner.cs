using System;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// The whole prototype: <see cref="Bootstrap"/> adds this one component to the first scene (or
    /// the scene already has it). It builds the machine from primitives, sets up the camera and light, plays the
    /// catalog's levels through <see cref="MachineDriver"/>, pays coins for won levels, shows
    /// simulated ads (<see cref="FakeAdService"/>), shows the tutorials, opens the collection, capsule
    /// and settings screens, plays sounds and vibrations, and keeps progress in <see cref="Profile"/>.
    /// </summary>
    public sealed class GameRunner : MonoBehaviour
    {
        private const float MaxFrame = .05f;

        private HudView hud;
        private readonly FakeAdService ads = new FakeAdService();
        private readonly FaceSprites faces = new FaceSprites();
        private readonly CollectionScreen collectionScreen = new CollectionScreen();
        private readonly CapsuleScreen capsuleScreen = new CapsuleScreen();
        private readonly SettingsScreen settingsScreen = new SettingsScreen();
        private FeedbackPlayer feedback;
        private TutorialFlow tutorials;
        private AnalyticsConsent analytics;
        private int continues;
        private LevelPurse purse; // Basket coins held until the level is won.
        private float idle; // Seconds since the player's last tap, for sleepy faces.
        private Profile profile;
        private Func<bool> screen; // The open meta screen; it returns false once closed.
        private MachineView machine;
        private BoardView board;
        private BasketView baskets;
        private BallView balls;
        private MachineDriver driver;
        private CatalogLevel level;
        private Camera view;
        private Transform backdrop;

        private void Awake()
        {
            machine = Child<MachineView>("Machine");
            board = Child<BoardView>("Crates");
            baskets = Child<BasketView>("Baskets");
            balls = Child<BallView>("Balls");
            view = CameraRig.SetUp();
            backdrop = Backdrop.SetUp(view);
            StageLight.SetUp();
            hud = HudView.Create(gameObject);
            hud.Next += () =>
            {
                var next = level.Number + 1;
                if (AdRules.InterstitialAfterWin(level.Number, noAds: false)) ads.ShowInterstitial(() => Load(next));
                else Load(next);
            };
            hud.Retry += () => Load(level.Number);
            hud.BasketsMoved += () => baskets.Rebuild(driver.Session); // Shuffle sends no event.
            profile = Profile.Load();
            analytics = new AnalyticsConsent(profile);
            ads.Shown += placement => analytics.Log(Analytics.AdShown(Ads.Name(placement)));
            hud.BoosterUsed += booster =>
            {
                if (booster == "continue") continues++;
                analytics.Log(Analytics.BoosterUsed(level.Number, booster));
                Persist();
            };
            hud.OpenCollection += () => screen = () => collectionScreen.Draw(profile.Collection, faces);
            hud.OpenCapsules += () => screen = () => capsuleScreen.Draw(profile, ads, faces);
            hud.OpenSettings += () => screen = () => settingsScreen.Draw(profile);
            collectionScreen.Equipped += Persist;
            settingsScreen.Changed += () => { Persist(); analytics.Refresh(); };
            feedback = new FeedbackPlayer(gameObject);
            capsuleScreen.Opened += result =>
            {
                analytics.Log(Analytics.CapsuleOpened(result));
                Persist();
            };
            tutorials = new TutorialFlow(profile, view);
            balls.FaceOf = board.FaceOf = (coat, mood) => faces.Of(profile.Collection.EquippedOn(coat), mood);
            collectionScreen.Equipped += () => board.Rebuild(driver.Session); // Crate faces show the new breed.
        }

        private void Start()
        {
            Load(profile.Reached);
            screen = analytics.Before(screen); // Consent is asked once, before the level's tutorial.
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Persist();
        }

        private void OnApplicationQuit() => Persist();

        private void Update()
        {
            if (driver == null) return;
            CameraRig.Fit(view);
            Backdrop.Fit(backdrop, view);
            ads.Tick(Time.unscaledDeltaTime);
            var free = !ads.Showing && screen == null;
            hud.Show(free);
            if (!free) return; // The game pauses under an ad or a meta screen.
            driver.Advance(Mathf.Min(Time.deltaTime, MaxFrame));
            idle += Time.deltaTime;
            foreach (var e in driver.Session.DrainEvents()) Apply(e);
            machine.Follow(driver);
            balls.Follow(driver, idle);
            hud.Refresh(driver.Session, level.Number, level.Tier, profile.Wallet, purse.Pending, ads, view);
        }

        private void OnGUI()
        {
            if (driver == null) return;
            if (ads.Showing)
            {
                ads.Draw();
                return;
            }
            if (screen != null)
            {
                if (!screen()) screen = null;
                return;
            }
            var e = Event.current;
            if (e.type == EventType.MouseDown) idle = 0;
            tutorials.DrawHint(driver.Session);
            if (e.type != EventType.MouseDown || hud.Blocks(e.mousePosition)) return; // HUD taps are not crate taps.
            var ray = view.ScreenPointToRay(new Vector3(e.mousePosition.x, Screen.height - e.mousePosition.y));
            if (Physics.Raycast(ray, out var hit) && hit.collider.TryGetComponent<CrateColumn>(out var crate))
                driver.Tap(crate.Column);
        }

        private void Load(int number)
        {
            level = LevelCatalog.Get(number);
            profile.Reached = number;
            Persist();
            driver = new MachineDriver(level.Data, number);
            continues = 0;
            purse = new LevelPurse(level.Tier);
            idle = 0;
            analytics.Log(Analytics.LevelStart(number, level.Tier));
            balls.ResetAll();
            machine.Follow(driver); // Update skips it while a panel pauses the level's first frames.
            board.Rebuild(driver.Session);
            baskets.Rebuild(driver.Session);
            screen = tutorials.Start(driver.Session, number);
        }

        private void Apply(GameEvent e)
        {
            profile.Wallet.Add(purse.Take(e));
            feedback.Play(e, profile);
            tutorials.Apply(e);
            switch (e.Type)
            {
                case GameEventType.CrateOpened:
                case GameEventType.CrateRevealed:
                case GameEventType.CrateWoke:
                    board.Rebuild(driver.Session);
                    break;
                case GameEventType.CatDropped:
                    balls.Drop(e.Cat, e.Column);
                    break;
                case GameEventType.BasketCleared:
                    balls.Clear(e.Column);
                    baskets.Rebuild(driver.Session);
                    break;
                case GameEventType.Won:
                    analytics.Log(Analytics.LevelWin(level.Number, level.Tier, driver.Session, continues));
                    profile.Reached = level.Number + 1;
                    Persist();
                    break;
                case GameEventType.Lost:
                    analytics.Log(Analytics.LevelLose(level.Number, level.Tier, driver.Session, continues));
                    Persist();
                    break;
            }
        }

        private void Persist() => profile?.Save();

        private T Child<T>(string name) where T : Component
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }
    }
}
