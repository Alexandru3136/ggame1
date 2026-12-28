using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>
    /// Levels 1-20, frozen so later generator changes never alter them. Plan: 1-3 two colors,
    /// 4 three colors, 8 hidden crates, 10 a first taste of four colors, 13 sleepy crates, 14 four
    /// colors for good; the boards grow from 6 crates in two rows to 21 in every shape, x5 hard, x0 super hard (34 crates and all five colors at 20).
    /// Each was picked from generator candidates for that plan; the comment is its casual-bot win rate over 200 games.
    /// </summary>
    public static class HandcraftedLevels
    {
        private static readonly Func<LevelData>[] Levels =
        {
            L("#Y P|Y Y|P P", "Y P P P Y|Y P Y P Y|Y P Y P|P P Y Y"), // 1: Normal, casual win 1.00
            L("#R R|Y R|Y R|Y Y", "R R R Y Y Y|R R Y Y Y R|R R Y Y Y R|R R Y Y Y R"), // 2: Normal, casual win 1.00
            L("#Y B B|B Y|Y B|B Y Y B", "B B Y B B Y Y B B|B B B B Y Y Y B|Y B B B B Y Y Y|Y B B B Y Y Y Y"), // 3: Normal, casual win 1.00
            L("#Y G|B G|Y G B|G Y B|B Y .", "G G Y Y Y G B Y B|B G G B Y B Y G Y|B B B Y G B Y Y Y|G G Y B B B G G G"), // 4: Normal, casual win 1.00
            L("#B R B B G|G R R R|B R G R|G B G|G G R|B B", "R R G B B R G B B B R R B G R R|R G B R R R G G G B B B R R G G|R B G G G B R G R G G R B B B G|R G G B B B R R B G R B B G G"), // 5: Hard, casual win 0.87
            L("#Y P Y .|R R|Y P|R P|Y P R .", "P P P Y R R Y Y Y|P R P P Y R P Y Y|R P R Y P P R Y R|R R R R P P Y Y Y"), // 6: Relief, casual win 1.00
            L("#B B R|R R G|B R . G|R B G|G G B", "G R G R B B R B R G R B|G B G G R R R R R B B|G B G R B G R B G G R|G G B B B R B B R G G"), // 7: Normal, casual win 0.98
            L("#Y? R? G Y|Y? R R .|G? R|Y? R? G|R Y G G", "G Y R R R G R G Y Y Y Y|G Y R R G Y G Y R Y R R|R G G G G R Y G R R R G|R R R G G G Y Y R Y Y Y"), // 8: Normal, casual win 0.97
            L("#R G|R? Y Y R|B? Y B G Y|R? B? B? G|G? . G", "G Y R Y G B R Y G B B B R|R R G G G B Y Y G R Y B R|G G R Y B G G Y R B B R B|Y G R G Y G B R Y B G Y"), // 9: Normal, casual win 0.94
            L("#Y P Y B B R|P B Y P? P Y|R Y P? . R P|R R B P|B B? R Y|Y B R", "B Y P Y Y Y R B P R B B R B R R R Y B R Y|B R P Y P Y Y B P Y P B P R R R R R B R Y|P Y B P P Y B B B R Y B P P R R Y Y P B P|R P B P R B Y Y P B P B Y B P Y R P R P Y"), // 10: SuperHard, casual win 0.64
            L("#Y Y .|B? Y B P|P P B P Y|Y Y B B|B? P .", "Y B B Y Y B P Y B B Y Y Y|P B Y B B Y Y P P Y B P P|Y Y B P B B P Y B Y P Y P|P P B P B Y Y P B P B B"), // 11: Normal, casual win 0.98
            L("#G G|G? P? P|R P G B|R R B? R|R B B? B P", "P P B B B R R P R R B G B R|P P G R P B P B G G R R R B|B B G B G B R G G B G R P|R G P G P B R G P B P R R"), // 12: Normal, casual win 0.94
            L("#P P P|G G P G|B B? P .|B B G B*|G G? P B", "P G B P P P B P P G G G B G|P B G P B G P G B G G B G B|P B P P P B P B B G B P G|G B P B P B B P G G G G B"), // 13: Normal, casual win 0.95
            L("#B . Y*|R Y? P? B|Y? Y P P R? B|B R? P? R|P R", "B R Y B B P R R P R P R Y P|R R P R P P Y R B P P B B Y|R Y B P B B Y P P R Y R Y|R B R B B R Y P P Y Y P Y"), // 14: Normal, casual win 0.90
            L("#B B? . G|Y? P? B G|Y G? P P|B P B Y P|G Y B? Y G P|Y G P? B? G? Y*", "G B B B Y G B Y Y Y P P P Y P G B Y B B P|P Y B G P B G G Y G B P P G P P P B G Y P|Y B B G Y G P Y Y G P G G B G B B G P B G|P P Y Y G P B P G B Y G Y Y P B Y B G Y Y"), // 15: Hard, casual win 0.61
            L("#G P .|G R|R R P|P G R|G G R P", "P P R P G G G R G G G|P P P R G G P R P G G|R R P G R R R G R P|P R R G R R R G G P"), // 16: Relief, casual win 1.00
            L("#B G G? R|B B Y|Y G B|R R Y*|G? Y G|Y R R . B", "R B Y B R Y B G R R R R B Y Y|Y G B R B G G G B Y G B Y R B|Y Y G R B R G R R R R B B B Y|Y B Y B Y R G G G Y G G G G Y"), // 17: Normal, casual win 0.89
            L("#G? B .|B? R Y|G R Y|B G Y Y|B G G R|B? Y? R R .", "Y R R Y R Y R R G G B B G B G|R Y R R R R B G G R G B B G G|Y Y G G R Y R G G G B Y B Y B|Y G Y Y Y R Y R Y B B B B B B"), // 18: Normal, casual win 0.88
            L("#R G B G|B R P|B P? G P .|G P G .|R? P B R|B? P R", "P G R P P G B P R B P B B B R G|G G B G G R R G G P P B B P R R|P P P R P G P G B B B R G R R R|R P B P P G G B G B P P R R B"), // 19: Normal, casual win 0.89
            L("#P? P B? G .|P Y R? R? G B|Y R? G R? R R|R? B P G G B|P P? Y? B? G B|Y Y? P B Y Y", "B R G B Y Y R G G R R R Y G G B G G P P G G Y P P B|P B B G P P B Y Y B R P B B R G Y B Y Y B G P P P Y|G R B R G R G P Y P R G P R B P B Y R R P Y B P Y|R B R Y P R Y Y Y B R P G G B B Y Y B R P Y P R R"), // 20: SuperHard, casual win 0.45
        };

        public static int Count => Levels.Length;

        public static LevelData Get(int number) => Levels[number - 1]();

        private static Func<LevelData> L(string crates, string baskets) =>
            () => LevelText.Parse(DifficultyCurve.Capacity, crates, baskets);
    }
}
