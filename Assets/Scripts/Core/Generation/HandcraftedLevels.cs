using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>
    /// Levels 1-20, frozen so later generator changes never alter them. Plan: 1-3 two colors,
    /// 4 three colors, 8 hidden crates, 10 a first taste of four colors, 13 sleepy crates, 14 four
    /// colors for good; the board fills from 6 crates to 21, x5 hard, x0 super hard (32 crates at 20). Every belt place is open.
    /// Each was picked from generator candidates for that plan; the comment is its casual-bot win rate over 200 games.
    /// </summary>
    public static class HandcraftedLevels
    {
        private static readonly Func<LevelData>[] Levels =
        {
            L("R|Y|Y|Y|R|R", "Y R Y R Y|R Y R Y Y|Y Y R R|R Y R R"), // 1: Normal, casual win 1.00
            L("R R|Y R|Y|R Y|Y|R", "Y R Y R Y R R|R R R Y R R Y|R Y R Y R Y R|Y R Y Y R Y"), // 2: Normal, casual win 1.00
            L("Y Y|R Y|Y R|R R|R Y|R Y", "Y Y Y R R R Y R Y|Y Y Y Y R Y R R R|R R Y R Y R Y R Y|Y Y Y R R R Y R R"), // 3: Normal, casual win 1.00
            L("B G|R R|B B|R G|R B|G G", "G G G G R R R B G|R R B B B R G B R|B B G G B B R R R|G G B G G B R R B"), // 4: Normal, casual win 1.00
            L("G Y Y|P Y Y|G Y P P|Y P G|P P G|G P G Y", "G Y Y P G Y Y P P P G G P G P|Y P Y G Y P Y Y P P G G P G G|Y Y P P P G P P Y G G P Y Y G|Y Y Y Y G Y P G Y P G G Y P P"), // 5: Hard, casual win 0.82
            L("R Y|P R|P R|P Y|P R|Y Y", "Y R R P P R Y P R|R R R P P Y Y P R|Y Y Y Y Y P Y P P|R Y R Y R P P R P"), // 6: Relief, casual win 1.00
            L("P Y Y|P P|P G G|G G|P Y|Y Y", "Y Y Y G Y P P Y P P P|P P G G G Y G G P Y P|P Y Y P P G Y Y Y G|Y Y G G G G Y P P P"), // 7: Normal, casual win 0.97
            L("P G|P P G|G Y|G? Y Y|P G P|Y P? Y", "Y Y Y G P P P P P G G P|G Y Y P Y P P Y G Y Y G|Y Y P G P P P P Y G P G|G G P Y G Y Y G P P G G"), // 8: Normal, casual win 0.99
            L("P? P? G|P G G|G B P|B G G|P B? B|B B P", "G G B G P G B B B B B B G G|G G G P B G B P B B P P P P|P P B B P B G P G G B G B|G G G P B P G P P P P P B"), // 9: Normal, casual win 0.94
            L("P? G? Y P|R Y Y P|Y P R G|P R R R|R P? G G|G Y G Y", "G G G Y R G Y R Y G G R P R P P R P|R Y G G P P Y G G P P R Y R Y Y Y G|R G Y Y Y R Y G R Y R Y P Y R G P P|P Y G Y G P R P R P P G R R G P R P"), // 10: SuperHard, casual win 0.63
            L("G P P|G? Y P|G G P|G Y|Y G|Y P? Y", "P G P P Y P P Y P Y G Y|G Y P Y P Y G G Y G G G|P Y P G P P Y Y G G P G|Y P Y G G Y G P Y G G G"), // 11: Normal, casual win 0.98
            L("Y R? R|R B B|R R Y|B Y Y|R B Y|Y B B", "Y Y Y R Y B Y B R Y R Y Y Y|Y B R Y B R B R Y Y R R Y R|B B Y B Y R B B B R R R B|B B R B Y R B R R B Y R B"), // 12: Normal, casual win 0.91
            L("P R Y|P Y P|Y P P|P R Y|R Y? R*|R Y R", "Y R R Y Y R P R Y Y P R R P|P Y P R R Y Y Y R P Y P P R|P Y Y R Y P Y Y Y R P R P|P P R Y Y P R R R P P R P"), // 13: Normal, casual win 0.96
            L("B? P? Y|G B? Y*|B G? G|P P B|Y? P P|G? Y G", "P Y B G G P P G Y B B G B Y|Y B P G G P B Y P B G Y P G|Y G B P P P G Y B B P G G|Y G Y P Y P B Y P B P G G"), // 14: Normal, casual win 0.86
            L("Y R Y R|R G? B Y? B*|Y? B? Y R|Y? G R B G|G R R B|B G Y G", "G B Y Y R Y G R R B G B G G R R R R G Y|G R B G B B G Y Y G R B B G Y R R G R Y|B B B B Y R B Y R R Y Y Y G Y Y B R Y|R B Y Y R B G R G Y Y B G Y B G G R R"), // 15: Hard, casual win 0.60
            L("G R G|P R|P R|G G|R P P|G R", "R G G G P G R G R G G|R R P R P P G P G R R|G R G P P R P G P R|R G R G P P R G P R"), // 16: Relief, casual win 0.98
            L("B B B*|R? P Y|P R Y*|R Y B|Y? B P R|Y R P P", "B R P R R Y B B P B B P B Y Y|B Y P P P P B R R R R P P B Y|R Y R Y Y Y R R P R B P B Y Y|Y P P B R Y R P R B P B Y B Y"), // 17: Normal, casual win 0.90
            L("Y? P? Y G|Y B? B|G? Y B|B? P Y|G? P G|P P G? B", "G Y G P G Y B Y Y G G G Y G P|B G G P Y P Y P B G P P G B P|B B G Y B B P B P P Y B P Y Y|B G B Y B B Y P P B G Y G P Y"), // 18: Normal, casual win 0.85
            L("B P Y B|Y P Y|G Y B G|B P G|P G B? B|G P Y", "B Y B Y P G Y B P G B Y G P B P|G Y B B P B P P Y P Y G G P G P|G G G P Y P Y Y Y P Y B B Y P G|B B Y Y B G B B G G B B P G B"), // 19: Normal, casual win 0.89
            L("P P P? P B|G R G R? G|P B? P? B G|B B R G B|P G B R R R|R G P R? B G", "R B R B G R B B R G P B P P P B G P G P G P P G|R R R B R R B P R G B G P B P G R R R P G G P P|P G G G R R P P B P P B G R B G B P R R B R P R|G R B B G B R B B G B P G B B B P G P G R G R G"), // 20: SuperHard, casual win 0.45
        };

        public static int Count => Levels.Length;

        public static LevelData Get(int number) => Levels[number - 1]();

        private static Func<LevelData> L(string crates, string baskets) =>
            () => LevelText.Parse(DifficultyCurve.Capacity, crates, baskets);
    }
}
