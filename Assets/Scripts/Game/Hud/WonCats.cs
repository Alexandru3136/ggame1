using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static CatConveyor.Game.HudStyle;

namespace CatConveyor.Game
{
    /// <summary>
    /// The happy cats that look over the top edge of the won card: up to three of the colors that filled the last
    /// baskets, in the player's breeds and accessories. They are drawn in the background while the last cats land.
    /// </summary>
    internal sealed class WonCats
    {
        private const int Pixels = 224;
        private const float Big = 88, Small = 66, BehindCard = 20;

        public readonly VisualElement Root = new VisualElement { pickingMode = PickingMode.Ignore };
        private readonly List<Texture2D> textures = new List<Texture2D>();
        private Coat[] coats = new Coat[0];
        private Task<uint[]>[] drawings = new Task<uint[]>[0];

        public WonCats()
        {
            Root.style.flexDirection = FlexDirection.Row;
            Root.style.justifyContent = Justify.Center;
            Root.style.alignItems = Align.FlexEnd;
            Root.style.marginBottom = -BehindCard; // The card, added after, covers their chins.
        }

        /// <summary>Starts drawing the cats, left to right.</summary>
        public void Draw(IReadOnlyList<(Coat Coat, string Breed, Accessory Worn)> cats)
        {
            coats = cats.Select(c => c.Coat).ToArray();
            drawings = cats.Select(c =>
            {
                var (breed, shell) = (Breeds.Get(c.Breed), CoatColors.Rgb(c.Coat));
                return Task.Run(() => HeadArt.Pixels(breed, Pixels, shell, Mood.Happy, c.Worn, ears: true));
            }).ToArray();
        }

        /// <summary>Puts the drawn cats up, the middle one of three bigger, or clears them for a lost level.</summary>
        public void Show(bool won)
        {
            Root.Clear();
            foreach (var old in textures) Object.Destroy(old);
            textures.Clear();
            for (var i = 0; won && i < coats.Length; i++)
                Root.Add(Cat(coats[i], drawings[i].GetAwaiter().GetResult(), coats.Length == 3 && i != 1 ? Small : Big));
        }

        // A ball of the coat's color with its cat's face and ears over it.
        private VisualElement Cat(Coat coat, uint[] pixels, float size)
        {
            var texture = PixelTexture.Make(pixels, Pixels, $"Won {coat}");
            textures.Add(texture);
            var whole = size * (float)HeadArt.Reach;
            var head = new VisualElement { pickingMode = PickingMode.Ignore };
            head.style.width = head.style.height = whole;
            head.style.marginLeft = head.style.marginRight = (size - whole) / 2 + 3; // The balls stand side by side.
            var color = Hex(CoatColors.Rgb(coat));
            var ball = new VisualElement { pickingMode = PickingMode.Ignore };
            Pill(ball, new[] { Color.Lerp(color, Color.white, .3f), color, Ink }, size / 2, 2);
            ball.style.borderTopWidth = ball.style.borderLeftWidth = ball.style.borderRightWidth = 2;
            var edge = (whole - size) / 2;
            Place(ball, edge, edge, edge, edge);
            head.Add(ball);
            var face = new VisualElement { pickingMode = PickingMode.Ignore };
            Place(face, 0, 0, 0, 0);
            face.style.backgroundImage = new StyleBackground(texture);
            head.Add(face);
            return head;
        }
    }
}
