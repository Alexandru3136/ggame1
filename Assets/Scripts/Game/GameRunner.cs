using System;
using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// The whole prototype: <see cref="Bootstrap"/> adds this one component to the first scene (or
    /// the scene already has it). It builds the machine from primitives, sets up the camera and light, plays the
    /// catalog's levels through <see cref="MachineDriver"/>, pays coins for won levels, shows
    /// ads (<see cref="AdNetwork"/>: AppLovin MAX, or simulated in test builds), shows the tutorials, opens the collection, capsule,
    /// store and settings screens, plays sounds and vibrations, and keeps progress in <see cref="Profile"/>.
    /// </summary>
    public sealed partial class GameRunner : MonoBehaviour
    {
        private const float MaxFrame = .05f;

        private HudView hud;
        private readonly FakeAdService simulatedAds = new FakeAdService();
        private AdSwitch ads;
        private readonly FakePurchaseService simulatedStore = new FakePurchaseService();
        private StoreScreen storeScreen;
        private readonly FaceSprites faces = new FaceSprites();
        private readonly Queue<MetaScreen> waiting = new Queue<MetaScreen>(); // Screens due after the open one.
        private ScreenHost screens;
        private CollectionScreen collectionScreen;
        private CapsuleScreen capsuleScreen;
        private SettingsScreen settingsScreen;
        private FeedbackPlayer feedback;
        private TutorialFlow tutorials;
        private AnalyticsConsent analytics;
        private int continues;
        private LevelPurse purse; // Basket coins held until the level is won.
        private float idle; // Seconds since the player's last tap, for sleepy faces.
        private Profile profile;
        private Func<bool> screen; // The open meta screen; it returns false once closed.
        private MetaScreen shown; // That screen, for the back button.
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
            LoadProfile();
            SetUpStage();
            hud = HudView.Create(gameObject);
            screens = ScreenHost.Create(gameObject);
            ScreenReader.Create(gameObject, screens.GetComponent<UnityEngine.UIElements.UIDocument>());
            ads = AdNetwork.Create(simulatedAds, profile.DoNotSell);
            hud.Next += NextLevel;
            hud.Retry += () => Load(level.Number); // Losing already ended the win streak.
            hud.BasketsMoved += () => baskets.Rebuild(driver.Session); // Shuffle sends no event.
            analytics = new AnalyticsConsent(profile);
            ads.Shown += placement => analytics.Log(Analytics.AdShown(Ads.Name(placement)));
            ads.Paid += paid => analytics.Log(Analytics.AdRevenue(paid));
            profile.SeenTutorials.Learned += lesson => analytics.Log(Analytics.TutorialDone(lesson, level.Number));
            hud.BoosterUsed += booster =>
            {
                if (booster.StartsWith("continue")) { continues++; profile.WinStreak = streakAtLoss; }
                feedback.Buzz(Haptic.Medium, profile);
                analytics.Log(Analytics.BoosterUsed(level.Number, booster));
                Persist();
            };
            var portraits = PortraitStudio.Create(transform, faces, view);
            collectionScreen = new CollectionScreen(profile.Collection, portraits, screens.Toast);
            capsuleScreen = new CapsuleScreen(profile, ads, portraits);
            settingsScreen = new SettingsScreen(profile, ads);
            var store = Billing.Create(simulatedStore);
            var purchases = new Purchases(profile, store);
            store.Sold += sale => analytics.Log(Analytics.Sold(sale));
            purchases.Delivered += result => { analytics.Log(Analytics.Purchased(result)); Persist(); screens.Toast(Purchases.Received(result)); feedback.Buzz(Haptic.Success, profile); };
            purchases.TookBack += () => { Debug.Log("Purchases: No Ads was refunded; ads are back."); Persist(); };
            storeScreen = new StoreScreen(profile, ads, store, purchases, screens.Toast);
            storeScreen.FreeCoins += Persist;
            hud.OpenStore += () => Open(storeScreen);
            hud.OpenCollection += () => Open(collectionScreen);
            hud.OpenCapsules += () => Open(capsuleScreen);
            hud.OpenSettings += () => Open(settingsScreen);
            collectionScreen.Equipped += Persist;
            settingsScreen.Changed += () => { Persist(); analytics.Refresh(); ApplyMarks(); };
            settingsScreen.RemindersOn += AskForReminders;
            settingsScreen.LanguageChanged += Relabel;
            feedback = new FeedbackPlayer(gameObject);
            capsuleScreen.Opened += result =>
            {
                analytics.Log(Analytics.CapsuleOpened(result));
                feedback.Buzz(Haptic.Success, profile);
                Persist();
            };
            tutorials = new TutorialFlow(profile, view, screens);
            SetUpMissions();
            SetUpRoad();
            SetUpWardrobe();
            balls.FaceOf = board.FaceOf = (coat, mood) => faces.Of(profile.Collection.EquippedOn(coat), mood, profile.Wardrobe.WornOn(coat));
            collectionScreen.Equipped += () => { board.Reset(); board.Rebuild(driver.Session); }; // Crate faces show the new breed.
        }

        private void Start()
        {
            Open(analytics.Ask()); // Consent is asked once, before the level's tutorial.
            Open(DailyGift());
            var restored = SaveText.Restored(profile.LoadedFrom);
            if (restored != null) screens.Toast(restored, 5);
            Load(profile.Reached);
            Remind(false); // Reminders already shown are not needed while playing.
        }

        private void OnApplicationPause(bool paused)
        {
            Remind(paused);
            if (paused) Persist();
            else if (driver != null) Open(DailyGift()); // A new day may have begun while away.
        }

        private void OnApplicationQuit() => Persist();

        private void Update()
        {
            if (driver == null) return;
            if (Input.GetKeyDown(KeyCode.Escape)) Back(); // Android's back button.
            feedback.Music(profile, ads.Showing);
            ads.SetBanner(screen == null && AdRules.Banner(level.Number, profile.NoAds));
            CameraRig.Fit(view, ads.BannerHeight); // The machine stays above the banner.
            Backdrop.Fit(backdrop, view);
            simulatedAds.Tick(Time.unscaledDeltaTime);
            screens.Step(simulatedAds, simulatedStore, Time.unscaledDeltaTime);
            storeScreen.Tick();
            if (screen != null && !screen()) Show(waiting.Count > 0 ? waiting.Dequeue() : null);
            var free = !ads.Showing && screen == null;
            hud.Show(free);
            WatchFrames(free);
            if (!free)
            {
                tutorials.Step(driver.Session, false);
                return; // The game pauses under an ad or a meta screen.
            }
            ReadTap();
            driver.Advance(Mathf.Min(Time.deltaTime, MaxFrame));
            feedback.Knock(driver.Funnel, profile);
            idle += Time.deltaTime;
            foreach (var e in driver.Session.DrainEvents()) Apply(e);
            feedback.Danger(driver.Session, profile);
            Open(tutorials.Watch(driver.Session)); // The first full belt stops the game to teach the loss rule.
            tutorials.Step(driver.Session, true); // After the events: the tapped crate has ended its hint.
            machine.Follow(driver);
            balls.Follow(driver, idle);
            hud.Refresh(driver.Session, level.Number, level.Tier, profile, purse.Pending, ads, view);
        }

        private void Load(int number)
        {
            level = TakeLevel(number);
            profile.Reached = number;
            Persist();
            driver = new MachineDriver(level.Data, number);
            continues = 0;
            purse = new LevelPurse(level.Tier);
            idle = 0;
            analytics.Log(Analytics.LevelStart(number, level.Tier));
            balls.ResetAll();
            machine.Follow(driver); // Update skips it while a panel pauses the level's first frames.
            board.Reset();
            board.Rebuild(driver.Session);
            baskets.Reset();
            baskets.Rebuild(driver.Session);
            Open(tutorials.Start(driver.Session, number));
        }

        // Shows a screen now, or after the one open closes.
        private void Open(MetaScreen next)
        {
            if (next == null) return;
            if (screen == null) Show(next);
            else waiting.Enqueue(next);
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
