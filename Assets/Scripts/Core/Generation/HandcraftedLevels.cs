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
            L("#K K|B K|B K|B B", "K K K B B B|K K B B B K|K K B B B K|K K B B B K"), // 2: Normal, casual win 1.00
            L("#O N N|N O|O N|N O O N", "N N O N N O O N N|N N N N O O O N|O N N N N O O O|O N N N O O O O"), // 3: Normal, casual win 1.00
            L("#G W|R W|G W R|W G R|R G .", "W W G G G W R G R|R W W R G R G W G|R R R G W R G G G|W W G R R R W W W"), // 4: Normal, casual win 1.00
            L("#B R B B K|K R R R|B R K R|K B K|K K R|B B", "R R K B B R K B B B R R B K R R|R K B R R R K K K B B B R R K K|R B K K K B R K R K K R B B B K|R K K B B B R R B K R B B K K"), // 5: Hard, casual win 0.87
            L("#P Y P .|O O|P Y|O Y|P Y O .", "Y Y Y P O O P P P|Y O Y Y P O Y P P|O Y O P Y Y O P O|O O O O Y Y P P P"), // 6: Relief, casual win 1.00
            L("#N N R|R R B|N R . B|R N B|B B N", "B R B R N N R N R B R N|B N B B R R R R R N N|B N B R N B R N B B R|B B N N N R N N R B B"), // 7: Normal, casual win 0.98
            L("#Y? R? G Y|Y? R R .|G? R|Y? R? G|R Y G G", "G Y R R R G R G Y Y Y Y|G Y R R G Y G Y R Y R R|R G G G G R Y G R R R G|R R R G G G Y Y R Y Y Y"), // 8: Normal, casual win 0.97
            L("#R O|R? W W R|B? W B O W|R? B? B? O|O? . O", "O W R W O B R W O B B B R|R R O O O B W W O R W B R|O O R W B O O W R B B R B|W O R O W O B R W B O W"), // 9: Normal, casual win 0.94
            L("#Y P Y B B K|P B Y P? P Y|K Y P? . K P|K K B P|B B? K Y|Y B K", "B Y P Y Y Y K B P K B B K B K K K Y B K Y|B K P Y P Y Y B P Y P B P K K K K K B K Y|P Y B P P Y B B B K Y B P P K K Y Y P B P|K P B P K B Y Y P B P B Y B P Y K P K P Y"), // 10: SuperHard, casual win 0.64
            L("#G G .|O? G O N|N N O N G|G G O O|O? N .", "G O O G G O N G O O G G G|N O G O O G G N N G O N N|G G O N O O N G O G N G N|N N O N O G G N O N O O"), // 11: Normal, casual win 0.98
            L("#W W|W? P? P|R P W K|R R K? R|R K K? K P", "P P K K K R R P R R K W K R|P P W R P K P K W W R R R K|K K W K W K R W W K W R P|R W P W P K R W P K P R R"), // 12: Normal, casual win 0.94
            L("#P P P|G G P G|B B? P .|B B G B*|G G? P B", "P G B P P P B P P G G G B G|P B G P B G P G B G G B G B|P B P P P B P B B G B P G|G B P B P B B P G G G G B"), // 13: Normal, casual win 0.95
            L("#B . R*|Y R? P? B|R? R P P Y? B|B Y? P? Y|P Y", "B Y R B B P Y Y P Y P Y R P|Y Y P Y P P R Y B P P B B R|Y R B P B B R P P Y R Y R|Y B Y B B Y R P P R R P R"), // 14: Normal, casual win 0.90
            L("#B B? . G|Y? P? B G|Y G? P P|B P B Y P|G Y B? Y G P|Y G P? B? G? Y*", "G B B B Y G B Y Y Y P P P Y P G B Y B B P|P Y B G P B G G Y G B P P G P P P B G Y P|Y B B G Y G P Y Y G P G G B G B B G P B G|P P Y Y G P B P G B Y G Y Y P B Y B G Y Y"), // 15: Hard, casual win 0.61
            L("#O P .|O K|K K P|P O K|O O K P", "P P K P O O O K O O O|P P P K O O P K P O O|K K P O K K K O K P|P K K O K K K O O P"), // 16: Relief, casual win 1.00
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
