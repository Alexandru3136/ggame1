using System;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>
    /// Levels 1-20, frozen so later generator changes never alter them. Plan: 1-3 two colors,
    /// 4 three colors, 8 hidden crates, 10 a first taste of four colors, 13 sleepy crates, 14 four
    /// colors for good; the board fills from 4 crates to 12, x5 hard, x0 super hard (15 crates at 20).
    /// Each was picked from generator candidates for that plan; the comment is its casual-bot win rate over 200 games.
    /// </summary>
    public static class HandcraftedLevels
    {
        private static readonly Func<LevelData>[] Levels =
        {
            L(20, "R|B|R|B|", "B B R|B B R|B R R|B R R"), // 1: Normal, casual win 1.00
            L(20, "B|B|R|R|B", "R B B B|R B R B|R B R B|B B R"), // 2: Normal, casual win 0.99
            L(20, "P R|R|P|P|R", "R P R R P|R P P P R|R P R P|P P R R"), // 3: Normal, casual win 1.00
            L(20, "G|G R|P|P|R G", "P R G G R G|P P G R G|P P G P G|R R G R G"), // 4: Normal, casual win 1.00
            L(16, "G Y|P G|G|Y P|Y P", "Y Y P G P P P|G G Y P G Y G|G Y Y G Y P Y|P G G Y P P"), // 5: Hard, casual win 0.62
            L(21, "R G|R|G|P|P", "G G P P R|R R G G P|G P P R|R G P R"), // 6: Relief, casual win 1.00
            L(20, "Y Y|B|Y|B G|G B", "Y B G G Y B|Y B B G G B|B G B Y Y Y|Y B Y Y B G"), // 7: Normal, casual win 0.98
            L(20, "Y R|R Y|B? B|Y B|R", "B B Y R B Y Y|R R R B Y Y R|B B Y Y Y R R|R B B Y B R"), // 8: Normal, casual win 0.95
            L(20, "Y P|B? Y|P P|Y B|B? B", "P Y P Y Y B Y Y|P P Y P P P B B|B B B P B Y B|B B Y B B Y P"), // 9: Normal, casual win 0.96
            L(16, "G R|Y Y? R|Y? R|B? B? G|B? G", "R B B G B R Y Y Y|R B G R R B B B R|G R R G Y G Y B Y|G R Y G B G Y G Y"), // 10: SuperHard, casual win 0.58
            L(20, "B R|R R|B B|R G|G? G", "G G B R R G B G|G R R R R B B B|G B R G R R B|G B R R R B G"), // 11: Normal, casual win 0.90
            L(20, "P P B|R B|P B|B R|R P", "B R B R B P R P B|B P R R B R B P|B B P P B R P R|B R P B P P P P"), // 12: Normal, casual win 0.90
            L(20, "Y P|P? P|G P Y|Y Y*|G? G", "P P P P Y G Y G G|G Y Y Y Y Y Y G|G G Y P Y P P P|P P P Y Y P G G"), // 13: Normal, casual win 0.96
            L(20, "P P|Y B*|Y B? P|Y G|G B", "P P P P P Y Y Y Y|B B Y P P B G G|B G G B P Y B Y|P B Y G G B Y B"), // 14: Normal, casual win 0.93
            L(16, "G P Y|B P|G Y P|B G B|Y? B? Y", "Y Y P B P B Y G Y G P|B P G P G B B B P G P|Y B Y Y Y B B G G B|B P G Y Y Y B G P Y"), // 15: Hard, casual win 0.61
            L(21, "Y G|Y P|G P|Y|P G", "P P G P G G P|Y G G P G Y Y|P Y G Y G P Y|Y P G Y Y P"), // 16: Relief, casual win 0.99
            L(20, "R B|Y B Y|G R Y|G G*|R B", "B G G Y R B B G Y|B Y Y G Y G R R Y|B Y G G B R Y B G|B Y B R R R R G R"), // 17: Normal, casual win 0.88
            L(20, "P B|B R? R*|R P|Y Y B|Y P", "P B P B R P Y B Y|B P B R B Y Y R Y|P B R R Y Y P P R|P R Y R R P Y B B"), // 18: Normal, casual win 0.88
            L(20, "Y P B|R? R|P R|B P B|Y Y", "R B R B B P P R B|Y Y P R B B Y P P|R R P R R P P B B|B Y P R Y Y Y Y Y"), // 19: Normal, casual win 0.87
            L(16, "P R B|G? B R|P Y? R|G? B Y|P G? Y*", "R B R R Y G B R P P P B|Y B Y R P G Y R P R P|R B R Y G Y P G Y G G|B B G Y B B G P G Y P"), // 20: SuperHard, casual win 0.46
        };

        public static int Count => Levels.Length;

        public static LevelData Get(int number) => Levels[number - 1]();

        private static Func<LevelData> L(int capacity, string crates, string baskets) =>
            () => LevelText.Parse(capacity, crates, baskets);
    }
}
