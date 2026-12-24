using System;

namespace CatConveyor.Core
{
    /// <summary>The HUD's icons, as in the mockup.</summary>
    public enum HudIcon { Slots, Magnet, Shuffle, Coin, Gear, Paw, Capsule, Missions, Yarn }

    /// <summary>
    /// The HUD icons drawn from code, like <see cref="FaceArt"/>: flat layered shapes on a 40 x 40
    /// grid (y down, as the mockup's SVGs), smoothed by supersampling. Engine-free, so tests can
    /// check it; the game turns the pixels into a texture.
    /// </summary>
    public static class IconArt
    {
        private const int Samples = 3;
        private const double Grid = 40;

        private delegate bool Shape(double x, double y);

        private readonly struct Layer
        {
            public Layer(Shape shape, int rgb) { Shape = shape; Color = new Rgb(rgb); }
            public Shape Shape { get; }
            public Rgb Color { get; }
        }

        /// <summary><paramref name="size"/> x <paramref name="size"/> pixels, rows top to bottom, each 0xRRGGBBAA.</summary>
        public static uint[] Pixels(HudIcon icon, int size)
        {
            if (size < 8) throw new ArgumentOutOfRangeException(nameof(size), "An icon is at least 8 pixels wide.");
            var layers = Layers(icon);
            var pixels = new uint[size * size];
            for (var row = 0; row < size; row++)
            for (var col = 0; col < size; col++)
            {
                double r = 0, g = 0, b = 0, a = 0;
                for (var sy = 0; sy < Samples; sy++)
                for (var sx = 0; sx < Samples; sx++)
                {
                    var x = (col + (sx + .5) / Samples) / size * Grid;
                    var y = (row + (sy + .5) / Samples) / size * Grid;
                    for (var i = layers.Length - 1; i >= 0; i--) // The topmost layer that covers the sample.
                    {
                        if (!layers[i].Shape(x, y)) continue;
                        r += layers[i].Color.R;
                        g += layers[i].Color.G;
                        b += layers[i].Color.B;
                        a += 1;
                        break;
                    }
                }
                pixels[row * size + col] = a == 0 ? 0u : Pack(r / a, g / a, b / a, a / (Samples * Samples));
            }
            return pixels;
        }

        private static Layer[] Layers(HudIcon icon)
        {
            switch (icon)
            {
                case HudIcon.Slots: // A yellow arrow down into a basket.
                    return new[]
                    {
                        new Layer(Box(5, 24, 30, 12, 6), 0x9c5a12), new Layer(Box(5, 22, 30, 12, 6), 0xffb23f), new Layer(Box(11, 22, 18, 5, 2.5), 0x7a4310),
                        new Layer(Union(Line(20, 5, 20, 19, 7), Line(12.5, 13, 20, 20.5, 7), Line(27.5, 13, 20, 20.5, 7)), 0x7a4310),
                        new Layer(Union(Line(20, 5, 20, 19, 4), Line(12.5, 13, 20, 20.5, 4), Line(27.5, 13, 20, 20.5, 4)), 0xfff0a0)
                    };
                case HudIcon.Magnet: // A horseshoe, red on the left and blue on the right, with silver tips.
                    Shape horseshoe = Union(Rect(9, 7, 8, 13), Rect(23, 7, 8, 13), (x, y) => y >= 20 && Between(Dist(x, y, 20, 20), 3, 11));
                    return new[]
                    {
                        new Layer((x, y) => x < 20 && horseshoe(x, y), 0xe8384f), new Layer((x, y) => x >= 20 && horseshoe(x, y), 0x3a6df0),
                        new Layer(Union(Rect(9, 5, 8, 5), Rect(23, 5, 8, 5)), 0xe9eef7)
                    };
                case HudIcon.Shuffle: // Two crossing arrows, orange with a dark edge.
                    return new[] { new Layer(Arrows(7), 0x9c5a12), new Layer(Arrows(4), 0xffb23f) };
                case HudIcon.Coin:
                    return new[]
                    {
                        new Layer(Circle(20, 20, 19), 0xd48a00), new Layer(Circle(20, 19, 17), 0xffc21a),
                        new Layer((x, y) => Between(Dist(x, y, 20, 19), 10, 12), 0xf0a810), new Layer(Ellipse(14, 12, 5, 3.5), 0xfff3a0)
                    };
                case HudIcon.Gear: // White teeth around a ring.
                    return new[] { new Layer((x, y) => Gear(x, y), 0xffffff) };
                case HudIcon.Paw:
                    return new[]
                    {
                        new Layer(Union(Ellipse(20, 26.5, 8.5, 7), Circle(9, 17.5, 3.7), Circle(15.8, 10.8, 3.7), Circle(24.2, 10.8, 3.7), Circle(31, 17.5, 3.7)), 0xffffff)
                    };
                case HudIcon.Capsule: // A gacha globe with three balls, on a white base.
                    return new[]
                    {
                        new Layer(Union(Circle(20, 15, 11.7), Box(11.7, 25, 16.7, 11.7, 3.3)), 0xffffff),
                        new Layer(Circle(15.8, 13.3, 3.3), 0xff8a2a), new Layer(Circle(23.3, 17.5, 3.3), 0x3d8bff), new Layer(Circle(21.7, 10, 2.7), 0xa64dff)
                    };
                case HudIcon.Missions: // A clipboard with a green check.
                    return new[]
                    {
                        new Layer(Box(8, 6, 24, 31, 4), 0xffffff), new Layer(Box(14, 3, 12, 7, 2.5), 0xc9cfe0),
                        new Layer(Poly(4.5, 13, 21.5, 18, 26.5, 27, 16), 0x2fb455)
                    };
                case HudIcon.Yarn: // A blue ball of yarn, its threads in two directions and a loose end.
                    Shape ball = Circle(19, 18, 15);
                    return new[]
                    {
                        new Layer(Poly(3, 19, 32, 27, 36, 36, 34), 0x3d8bff), new Layer(ball, 0xa9e2ff),
                        new Layer((x, y) => ball(x, y) && x + y < 40 && Math.IEEERemainder(Dist(x, y, 2, 1), 7) > 1.5, 0x3d8bff),
                        new Layer((x, y) => ball(x, y) && x + y >= 40 && Math.IEEERemainder(Dist(x, y, 40, 4), 7) > 1.5, 0x3d8bff)
                    };
                default:
                    throw new ArgumentOutOfRangeException(nameof(icon), icon, null);
            }
        }

        private static Shape Arrows(double width) => Union(
            Poly(width, 6, 12, 12, 12, 26, 28, 32, 28), Poly(width, 6, 28, 12, 28, 26, 12, 32, 12),
            Poly(width, 29, 8, 33, 12, 29, 16), Poly(width, 29, 24, 33, 28, 29, 32));

        private static bool Gear(double x, double y)
        {
            var d = Dist(x, y, 20, 20);
            if (d < 5.5 || d > 17) return false;
            if (d <= 12) return true;
            var angle = Math.Atan2(y - 20, x - 20);
            var tooth = Math.PI / 4;
            var off = Math.Abs(Math.IEEERemainder(angle, tooth)) * d; // Distance from the tooth's centre line.
            return off < 3.2;
        }

        private static Shape Circle(double cx, double cy, double r) => (x, y) => Dist(x, y, cx, cy) <= r;

        private static Shape Ellipse(double cx, double cy, double rx, double ry) =>
            (x, y) => Sq((x - cx) / rx) + Sq((y - cy) / ry) <= 1;

        private static Shape Rect(double left, double top, double w, double h) =>
            (x, y) => x >= left && x <= left + w && y >= top && y <= top + h;

        /// <summary>A rectangle with corners rounded by r.</summary>
        private static Shape Box(double left, double top, double w, double h, double r) => (x, y) =>
        {
            double qx = Math.Max(Math.Abs(x - (left + w / 2)) - (w / 2 - r), 0), qy = Math.Max(Math.Abs(y - (top + h / 2)) - (h / 2 - r), 0);
            return qx * qx + qy * qy <= r * r && Math.Abs(x - (left + w / 2)) <= w / 2 && Math.Abs(y - (top + h / 2)) <= h / 2;
        };

        /// <summary>A stroke of the given width with round ends.</summary>
        private static Shape Line(double x1, double y1, double x2, double y2, double width) => (x, y) =>
        {
            double dx = x2 - x1, dy = y2 - y1;
            var t = Math.Max(0, Math.Min(1, ((x - x1) * dx + (y - y1) * dy) / (dx * dx + dy * dy)));
            return Dist(x, y, x1 + t * dx, y1 + t * dy) <= width / 2;
        };

        /// <summary>A round-jointed stroke through the points (x1, y1, x2, y2, ...).</summary>
        private static Shape Poly(double width, params double[] p)
        {
            var parts = new Shape[p.Length / 2 - 1];
            for (var i = 0; i < parts.Length; i++) parts[i] = Line(p[2 * i], p[2 * i + 1], p[2 * i + 2], p[2 * i + 3], width);
            return Union(parts);
        }

        private static Shape Union(params Shape[] shapes) => (x, y) =>
        {
            foreach (var s in shapes) if (s(x, y)) return true;
            return false;
        };

        private static bool Between(double v, double min, double max) => v >= min && v <= max;
        private static double Dist(double x, double y, double cx, double cy) => Math.Sqrt(Sq(x - cx) + Sq(y - cy));
        private static double Sq(double v) => v * v;

        private static uint Pack(double r, double g, double b, double a) =>
            (Byte(r) << 24) | (Byte(g) << 16) | (Byte(b) << 8) | Byte(a * 255);

        private static uint Byte(double v) => (uint)Math.Max(0, Math.Min(255, Math.Round(v)));
    }
}
