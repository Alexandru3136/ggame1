using System;

namespace CatConveyor.Machine
{
    /// <summary>
    /// How the camera frames the machine: as wide as the screen lets it, whole between the HUD's
    /// buttons and whatever covers the bottom (a banner, the home indicator), on any phone or tablet.
    /// </summary>
    public static class BoardFraming
    {
        /// <summary>The camera's place and the point it looks at, on the machine's middle line (z toward the player).</summary>
        public const float CameraY = 37.57f, CameraZ = 7.46f, LookZ = -4.75f;

        private const float DesignAspect = 360f / 740f;
        private static readonly double DesignTan = Math.Tan(13.6 * Math.PI / 180);

        /// <summary>The machine's upper and lower edges as the camera sees them: the back of the rim and the front row's end; the base runs on under the screen's edge.</summary>
        public static readonly float Top = Slope(.42f, MachineGeometry.FunnelBackZ - MachineGeometry.RimWidth), Bottom = Slope(0, MachineGeometry.BasketRowZ[MachineGeometry.BasketRowZ.Length - 1] + .43f);

        /// <summary>
        /// The tangent of half the camera's vertical angle, and how far up the picture moves (1 is half a
        /// screen), for a screen <paramref name="aspect"/> wide to 1 tall whose upper <paramref name="above"/>
        /// and lower <paramref name="below"/> parts, as fractions of its height, are taken.
        /// </summary>
        public static (float Tan, float Shift) Fit(float aspect, float above, float below)
        {
            var free = Math.Max(.2, 1 - above - below) * 2;
            var wide = DesignTan * Math.Max(1, DesignAspect / aspect);
            var tan = Math.Max(wide, (Top - Bottom) / free);
            return ((float)tan, (float)(below - above - (Top + Bottom) / 2 / tan));
        }

        /// <summary>Where a point on the machine's middle line is on the screen, from 0 at the bottom to 1 at the top.</summary>
        public static float Height(float slope, (float Tan, float Shift) view) => (slope / view.Tan + view.Shift + 1) / 2;

        /// <summary>How far to the side of the machine's middle line the screen shows at a distance <paramref name="z"/> on its floor.</summary>
        public static float Side(float z, float aspect, (float Tan, float Shift) view)
        {
            double down = CameraY, back = CameraZ - LookZ;
            return (float)(((CameraZ - z) * back + down * down) / Math.Sqrt(down * down + back * back) * view.Tan * aspect);
        }

        // How far above the camera's axis a point is, per unit of distance along it.
        private static float Slope(float y, float z)
        {
            double down = CameraY, back = CameraZ - LookZ, length = Math.Sqrt(down * down + back * back);
            double dy = y - CameraY, dz = CameraZ - z; // Away from the player is positive here.
            return (float)((dy * back + dz * down) / (dz * back - dy * down));
        }
    }
}
