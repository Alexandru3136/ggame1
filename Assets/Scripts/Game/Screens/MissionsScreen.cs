using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The daily missions (<see cref="Missions"/>): a lavender row for each, with its progress bar
    /// and its coins, claimed with a tap once finished (a color mission shows that color's cat in its accessory);
    /// then the day's chest, which opens when all
    /// three are claimed. Under them, the level of the day (MissionsScreen.DailyLevel.cs), the paw week (MissionsScreen.Paws.cs) and, in its season, the
    /// season festival (MissionsScreen.Festival.cs). Rewards go straight into
    /// the profile.
    /// </summary>
    public sealed partial class MissionsScreen : MetaScreen
    {
        private readonly Profile profile;
        private readonly FaceSprites faces;
        private readonly Action<string> toast;
        private ScrollView body;

        public MissionsScreen(Profile profile, FaceSprites faces, Action<string> toast)
        {
            this.profile = profile;
            this.faces = faces;
            this.toast = toast;
        }

        /// <summary>Raised after a reward was taken; the chest names its booster.</summary>
        public event Action<Booster?> Claimed;

        protected override VisualElement Build()
        {
            var root = ScreenKit.Panel(Texts.MissionsTitle, Close, out var subtitle, out body);
            subtitle.text = Texts.MissionsSubtitle;
            return root;
        }

        protected override void Refresh()
        {
            var log = profile.Missions;
            profile.RollMissions();
            body.Clear();
            if (!Missions.Open(profile.Reached))
            {
                body.Add(ScreenKit.Paragraph(Texts.MissionsLocked));
                return;
            }
            for (var i = 0; i < log.Today.Count; i++)
            {
                var mission = log.Today[i];
                var index = i;
                var face = mission.Kind == MissionKind.FillColor
                    ? faces.Of(profile.Collection.EquippedOn(mission.Color), Mood.Happy, profile.Wardrobe.WornOn(mission.Color)).texture : null;
                body.Add(Row(Texts.Mission(mission), log.Progress(i), mission.Target, $"+{mission.Coins}",
                    log.Done(i), log.Claimed(i), () => Take(log.Claim(index), null), face: face));
            }
            var claimed = 0;
            for (var i = 0; i < log.Today.Count; i++) if (log.Claimed(i)) claimed++;
            var chest = Row(Texts.MissionsChest, claimed, log.Today.Count, $"+{Missions.BonusCoins}", log.BonusReady || log.BonusClaimed,
                log.BonusClaimed, () =>
                {
                    if (log.ClaimBonus() is DailyGift gift) Take(gift.Coins, gift.Booster);
                });
            chest.style.marginTop = 10;
            var what = Text(Texts.MissionsChestWhat + " · " + Texts.BoosterName(Missions.Bonus(log.Day)), BodyBoldFont, 12, new Color(1, 1, 1, .85f));
            what.style.marginTop = 2;
            body.Add(chest);
            body.Add(what);
            AddDailyLevel();
            AddPawWeek();
            AddFestival();
        }

        private void Take(int coins, Booster? booster)
        {
            if (coins <= 0) return;
            Give(coins, booster);
            Claimed?.Invoke(booster);
            Refresh();
        }

        private void Give(int coins, Booster? booster)
        {
            profile.Wallet.Add(coins);
            if (booster is Booster b) profile.Boosters.Add(b);
            toast("+" + Texts.Coins(coins) + (booster is Booster gift ? " · " + Texts.BoosterName(gift) : ""));
        }

        // A lavender row: a face if it has one, the mission and its bar, then its coins and the claim button on the right.
        // The cat road's prizes use it too.
        internal static VisualElement Row(string name, int progress, int target, string reward, bool done, bool claimed, Action claim,
            bool coins = true, Texture face = null)
        {
            var row = Pill(new VisualElement(), new[] { Lavender1, Lavender2, Lavender3 }, 16, 4);
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.paddingLeft = 14;
            row.style.paddingRight = 10;
            row.style.paddingTop = row.style.paddingBottom = 10;
            row.style.marginBottom = 10;
            if (face != null)
            {
                var picture = new VisualElement { pickingMode = PickingMode.Ignore };
                picture.style.width = picture.style.height = 48;
                picture.style.flexShrink = 0;
                picture.style.marginRight = 8;
                picture.style.backgroundImage = new StyleBackground((Texture2D)face);
                row.Add(picture);
            }
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.style.flexGrow = words.style.flexShrink = 1;
            var title = Text(name, DisplayFont, 18, Ink);
            title.style.unityTextAlign = TextAnchor.MiddleLeft;
            title.style.whiteSpace = WhiteSpace.Normal;
            words.Add(title);
            var track = new VisualElement();
            track.style.height = 10;
            track.style.marginTop = 4;
            track.style.marginRight = 10;
            track.style.backgroundColor = new Color(Ink.r, Ink.g, Ink.b, .2f);
            Radius(track, 5);
            var fill = new VisualElement();
            fill.style.height = 10;
            fill.style.width = Length.Percent(100f * Mathf.Clamp01(progress / (float)target));
            fill.style.backgroundColor = Green[1];
            Radius(fill, 5);
            track.Add(fill);
            words.Add(track);
            var count = Text($"{Math.Min(progress, target)} / {target}", BodyBoldFont, 12, new Color(Ink.r, Ink.g, Ink.b, .7f));
            count.style.unityTextAlign = TextAnchor.MiddleLeft;
            words.Add(count);
            row.Add(words);
            var button = Pill(Button(claimed || !done ? null : claim), claimed || !done ? new[] { Hex(0x9aa3c0), Hex(0x7d84a3), Hex(0x5a6180) } : Green, 12, 4);
            button.style.flexShrink = 0;
            button.style.minWidth = 76;
            button.style.height = 44;
            button.style.flexDirection = FlexDirection.Row;
            button.style.justifyContent = Justify.Center;
            button.style.alignItems = Align.Center;
            if (claimed) button.Add(Text(Texts.Claimed, DisplayFont, 16));
            else
            {
                if (coins) button.Add(Icon(HudIcon.Coin, 18));
                var amount = Text(done ? $"{Texts.Claim} {reward}" : reward, DisplayFont, 16);
                if (coins) amount.style.marginLeft = 4;
                button.Add(amount);
            }
            row.Add(button);
            return row;
        }
    }
}
