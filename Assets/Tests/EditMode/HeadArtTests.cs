using System;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    /// <summary>The cats of the board: the ball's color must stay the most of what is seen, and the breed readable.</summary>
    public class HeadArtTests
    {
        private const int Size = 96;
        private static readonly Coat[] Coats = (Coat[])Enum.GetValues(typeof(Coat));

        private static uint[] Head(string breed, Mood mood = Mood.Normal, Accessory worn = Accessory.None, bool ears = false, Coat coat = Coat.Blue) =>
            HeadArt.Pixels(Breeds.Get(breed), Size, CoatColors.Rgb(coat), mood, worn, ears);

        // How far a pixel is from the middle, in ball radii.
        private static double Radius(int pixel)
        {
            double At(int i) => ((i + .5) / Size * 2 - 1) * HeadArt.Reach;
            return Math.Sqrt(At(pixel % Size) * At(pixel % Size) + At(pixel / Size) * At(pixel / Size));
        }

        [Test]
        public void MostOfTheBallKeepsItsColor([Values] Mood mood)
        {
            var ball = Enumerable.Range(0, Size * Size).Where(p => Radius(p) < 1).ToList();
            foreach (var breed in Breeds.All)
            {
                var pixels = Head(breed.Id, mood);
                Assert.That(ball.Count(p => pixels[p] == 0) / (double)ball.Count, Is.GreaterThan(.65), breed.Id);
            }
        }

        [Test]
        public void EvenTheBiggestAccessoryLeavesHalfTheBallBare()
        {
            var ball = Enumerable.Range(0, Size * Size).Where(p => Radius(p) < 1).ToList();
            foreach (Accessory worn in Enum.GetValues(typeof(Accessory)))
            {
                var pixels = Head("white", Mood.Normal, worn);
                Assert.That(ball.Count(p => pixels[p] == 0) / (double)ball.Count, Is.GreaterThan(.5), worn.ToString());
            }
        }

        [Test]
        public void BreedsAndMoodsShow()
        {
            var faces = Breeds.All.Select(b => Head(b.Id)).ToList();
            for (var i = 0; i < faces.Count; i++)
            for (var j = i + 1; j < faces.Count; j++)
                Assert.That(Differing(faces[i], faces[j]), Is.GreaterThan(Size * Size / 200), $"{Breeds.All[i].Id} vs {Breeds.All[j].Id}");
            var moods = (Mood[])Enum.GetValues(typeof(Mood));
            foreach (var breed in Breeds.All)
            for (var i = 0; i < moods.Length; i++)
            for (var j = i + 1; j < moods.Length; j++)
                Assert.That(Differing(Head(breed.Id, moods[i]), Head(breed.Id, moods[j])), Is.GreaterThan(Size * Size / 200), $"{breed.Id}: {moods[i]} vs {moods[j]}");
        }

        [Test]
        public void EarsAreDrawnInTheBallsColorAndOnlyWhenAsked()
        {
            foreach (var coat in Coats)
            {
                var shell = (uint)CoatColors.Rgb(coat);
                var outside = Enumerable.Range(0, Size * Size).Where(p => Radius(p) > 1.05).ToList();
                var bare = Head("ginger", coat: coat);
                Assert.That(outside.All(p => bare[p] == 0), Is.True, coat + ": none");
                var ears = Head("ginger", ears: true, coat: coat);
                Assert.That(outside.Count(p => ears[p] == (shell << 8 | 255)), Is.GreaterThan(60), coat.ToString());
            }
        }

        [Test]
        public void TheSmallestSizeIsChecked() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => HeadArt.Pixels(Breeds.Get("ginger"), 4, 0));

        private static int Differing(uint[] a, uint[] b) => Enumerable.Range(0, a.Length).Count(p => a[p] != b[p]);
    }
}
