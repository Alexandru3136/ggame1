using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class FaceArtTests
    {
        private const int Size = 64;

        [Test]
        public void EveryBreedHasARoundStickerWithOpaqueInsideAndClearCorners()
        {
            foreach (var breed in Breeds.All)
            {
                var pixels = FaceArt.Pixels(breed, Size);
                Assert.That(pixels.Length, Is.EqualTo(Size * Size), breed.Id);
                Assert.That(new[] { 0, Size - 1, Size * (Size - 1), Size * Size - 1 }.All(i => pixels[i] == 0), Is.True, breed.Id + " corners");
                Assert.That(pixels[Size / 2 * Size + Size / 2] & 255, Is.EqualTo(255), breed.Id + " center");
                Assert.That(pixels[Size / 2 * Size + 1] >> 8, Is.EqualTo(0xffffffu), breed.Id + " white rim");
            }
        }

        [Test]
        public void FacesAreStableAndTellBreedsApart()
        {
            var faces = Breeds.All.Select(b => FaceArt.Pixels(b, Size)).ToList();
            Assert.That(FaceArt.Pixels(Breeds.Get("galaxy"), Size), Is.EqualTo(faces[Breeds.All.Count - 1]));
            for (var i = 0; i < faces.Count; i++)
            for (var j = i + 1; j < faces.Count; j++)
            {
                var differing = Enumerable.Range(0, Size * Size).Count(p => faces[i][p] != faces[j][p]);
                Assert.That(differing, Is.GreaterThan(Size * Size / 10), $"{Breeds.All[i].Id} vs {Breeds.All[j].Id}");
            }
        }

        [Test]
        public void TooSmallAFaceIsRefused()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => FaceArt.Pixels(Breeds.Get("ginger"), 4));
        }
    }
}
