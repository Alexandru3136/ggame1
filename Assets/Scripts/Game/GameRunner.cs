using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// The whole prototype: add this one component to an empty GameObject in an empty scene and
    /// press Play. It builds the machine from primitives, sets up the camera and light, plays the
    /// catalog's levels through <see cref="MachineDriver"/>, pays coins for baskets and wins, shows
    /// simulated ads (<see cref="FakeAdService"/>), and keeps progress in <see cref="SaveStore"/>.
    /// </summary>
    public sealed class GameRunner : MonoBehaviour
    {
        private const float MaxFrame = .05f, FovPortrait = 26f, DesignAspect = 360f / 740f;

        private readonly Hud hud = new Hud();
        private readonly FakeAdService ads = new FakeAdService();
        private IAnalytics analytics;
        private int continues, reached;
        private Wallet wallet;
        private Collection collection;
        private bool sound = true, haptics = true;
        private string freeCapsuleDay;
        private MachineView machine;
        private BoardView board;
        private BasketView baskets;
        private BallView balls;
        private MachineDriver driver;
        private CatalogLevel level;
        private Camera view;

        private void Awake()
        {
            machine = Child<MachineView>("Machine");
            board = Child<BoardView>("Crates");
            baskets = Child<BasketView>("Baskets");
            balls = Child<BallView>("Balls");
            SetUpCamera();
            if (FindFirstObjectByType<Light>() == null)
                new GameObject("Light", typeof(Light)).GetComponent<Light>().type = LightType.Directional;
            hud.Next += () =>
            {
                var next = level.Number + 1;
                if (AdRules.InterstitialAfterWin(level.Number, noAds: false)) ads.ShowInterstitial(() => Load(next));
                else Load(next);
            };
            hud.Retry += () => Load(level.Number);
            hud.BasketsMoved += () => baskets.Rebuild(driver.Session); // Shuffle sends no event.
            analytics = new LocalAnalytics();
            ads.Shown += placement => analytics.Log(Analytics.AdShown(Ads.Name(placement)));
            hud.BoosterUsed += booster =>
            {
                if (booster == "continue") continues++;
                analytics.Log(Analytics.BoosterUsed(level.Number, booster));
                Persist();
            };
            var save = SaveStore.Load();
            wallet = save.ToWallet();
            collection = save.ToCollection();
            sound = save.Sound;
            haptics = save.Haptics;
            reached = save.Level;
            freeCapsuleDay = save.FreeCapsuleDay;
        }

        private void Start() => Load(reached);

        private void OnApplicationPause(bool paused)
        {
            if (paused) Persist();
        }

        private void OnApplicationQuit() => Persist();

        private void Update()
        {
            if (driver == null) return;
            FitCamera();
            ads.Tick(Time.unscaledDeltaTime);
            if (ads.Showing) return; // The game pauses under an ad.
            driver.Advance(Mathf.Min(Time.deltaTime, MaxFrame));
            foreach (var e in driver.Session.DrainEvents()) Apply(e);
            machine.Follow(driver);
            balls.Follow(driver);
        }

        private void OnGUI()
        {
            if (driver == null) return;
            if (ads.Showing)
            {
                ads.Draw();
                return;
            }
            hud.Draw(driver.Session, level.Number, level.Tier, wallet, ads);
            var e = Event.current;
            if (e.type != EventType.MouseDown) return; // Buttons above have already used their clicks.
            var ray = view.ScreenPointToRay(new Vector3(e.mousePosition.x, Screen.height - e.mousePosition.y));
            if (Physics.Raycast(ray, out var hit) && hit.collider.TryGetComponent<CrateColumn>(out var crate))
                driver.Tap(crate.Column);
        }

        private void Load(int number)
        {
            level = LevelCatalog.Get(number);
            reached = number;
            Persist();
            driver = new MachineDriver(level.Data, number);
            continues = 0;
            analytics.Log(Analytics.LevelStart(number, level.Tier));
            balls.ResetAll();
            board.Rebuild(driver.Session);
            baskets.Rebuild(driver.Session);
        }

        private void Apply(GameEvent e)
        {
            wallet.Add(Economy.Reward(e, level.Tier));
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
                    reached = level.Number + 1;
                    Persist();
                    break;
                case GameEventType.Lost:
                    analytics.Log(Analytics.LevelLose(level.Number, level.Tier, driver.Session, continues));
                    Persist();
                    break;
            }
        }

        private void Persist()
        {
            if (wallet == null) return;
            SaveStore.Save(SaveData.Capture(reached, wallet, collection, sound, haptics, freeCapsuleDay));
        }

        private void SetUpCamera()
        {
            view = Camera.main != null ? Camera.main : new GameObject("Camera", typeof(Camera)) { tag = "MainCamera" }.GetComponent<Camera>();
            view.transform.position = new Vector3(0, 37.57f, -7.46f);
            view.transform.LookAt(new Vector3(0, 0, 4.75f));
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Palette.Sky;
        }

        // Keeps the mockup's framing: the whole machine width stays visible on any aspect ratio.
        private void FitCamera()
        {
            var halfWidth = Mathf.Atan(Mathf.Tan(FovPortrait * Mathf.Deg2Rad / 2) * DesignAspect);
            view.fieldOfView = Mathf.Max(FovPortrait, 2 * Mathf.Atan(Mathf.Tan(halfWidth) / view.aspect) * Mathf.Rad2Deg);
        }

        private T Child<T>(string name) where T : Component
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }
    }
}
