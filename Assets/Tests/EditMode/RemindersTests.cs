using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class RemindersTests
    {
        private static readonly DateTime Morning = new DateTime(2026, 12, 18, 9, 30, 0);
        private static readonly DateTime Evening = new DateTime(2026, 12, 18, 21, 0, 0);
        private const string Today = "2026-12-18", Yesterday = "2026-12-17";

        [SetUp]
        public void English() => Texts.Language = Language.English;

        [TearDown]
        public void Romanian() => Texts.Language = Language.Romanian;

        [Test]
        public void ATakenGiftRemindsTomorrowWithTheNextDaysCoins()
        {
            var gift = Reminders.Plan(10, Today, 2, Evening).Single(r => r.Id == Reminders.GiftId);
            Assert.That(gift.When, Is.EqualTo(new DateTime(2026, 12, 19, Reminders.Hour, 0, 0)));
            Assert.That(gift.Title, Is.EqualTo("Your daily gift is ready"));
            Assert.That(gift.Text, Is.EqualTo("Day 3: 100 coins for you."));
        }

        [Test]
        public void AWaitingGiftRemindsTheSameEveningIfTheHourHasNotCome()
        {
            var morning = Reminders.Plan(10, Yesterday, 2, Morning).Single(r => r.Id == Reminders.GiftId);
            Assert.That(morning.When, Is.EqualTo(new DateTime(2026, 12, 18, Reminders.Hour, 0, 0)));
            Assert.That(morning.Text, Is.EqualTo("Day 3: 100 coins for you."), "yesterday's streak goes on today");

            var evening = Reminders.Plan(10, Yesterday, 2, Evening).Single(r => r.Id == Reminders.GiftId);
            Assert.That(evening.When, Is.EqualTo(new DateTime(2026, 12, 19, Reminders.Hour, 0, 0)));
            Assert.That(evening.Text, Is.EqualTo("Day 1: 50 coins for you."), "today missed, the week starts again");
        }

        [Test]
        public void TheComebackNudgeComesAfterThreeDaysAway()
        {
            var nudge = Reminders.Plan(42, Today, 1, Evening).Single(r => r.Id == Reminders.ComebackId);
            Assert.That(nudge.When, Is.EqualTo(new DateTime(2026, 12, 21, Reminders.Hour, 0, 0)));
            Assert.That(nudge.Text, Is.EqualTo("Level 42 is ready to play."));
        }

        [Test]
        public void MissionsLeftGetTheEveningWhenTheGiftIsTakenAlready()
        {
            var missions = Reminders.Plan(10, Today, 2, Morning, missionsLeft: 2).Single(r => r.Id == Reminders.MissionsId);
            Assert.That(missions.When, Is.EqualTo(new DateTime(2026, 12, 18, Reminders.Hour, 0, 0)));
            Assert.That(missions.Title, Is.EqualTo("Today's missions are waiting"));
            Assert.That(missions.Text, Is.EqualTo("2 missions left, then the chest is yours."));
            Assert.That(Reminders.Plan(10, Today, 2, Morning, missionsLeft: 1).Single(r => r.Id == Reminders.MissionsId).Text,
                Is.EqualTo("One mission left, then the chest is yours."));
        }

        [Test]
        public void MissionsGiveWayToAWaitingGiftAndToTheNight()
        {
            Assert.That(Reminders.Plan(10, Yesterday, 2, Morning, missionsLeft: 3).Select(r => r.Id),
                Is.EqualTo(new[] { Reminders.GiftId, Reminders.ComebackId }), "the gift has this evening");
            Assert.That(Reminders.Plan(10, Today, 2, Evening, missionsLeft: 3).Select(r => r.Id),
                Is.EqualTo(new[] { Reminders.GiftId, Reminders.ComebackId }), "past the hour, tomorrow brings new missions");
            Assert.That(Reminders.Plan(10, Today, 2, Morning).Select(r => r.Id),
                Is.EqualTo(new[] { Reminders.GiftId, Reminders.ComebackId }), "all done");
        }

        [Test]
        public void NewPlayersGetOnlyWhatTheyHaveReached()
        {
            Assert.That(Reminders.Plan(1, null, 0, Evening), Is.Empty, "nothing before the first level is won");
            Assert.That(Reminders.Plan(2, null, 0, Evening).Select(r => r.Id), Is.EqualTo(new[] { Reminders.ComebackId }), "no gift before level 3");
            Assert.That(Reminders.Plan(3, null, 0, Evening).Select(r => r.Id), Is.EqualTo(new[] { Reminders.GiftId, Reminders.ComebackId }));
        }
    }
}
