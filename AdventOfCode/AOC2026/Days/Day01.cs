namespace AOC2026.Days
{
    public class Day01
    {
        public static string SolvePart1(string input)
        {
            return Helpers.ReadLines(input).GroupBy(i => i).OrderByDescending(g => g.Count()).Take(3).Aggregate(1, (x, y) => x * int.Parse(y.Key)).ToString();
        }

        public static string SolvePart2(string input)
        {
            return Helpers.ReadLines(input).GroupBy(i => i).OrderBy(g => g.Count()).Take(3).Aggregate(1, (x, y) => x * int.Parse(y.Key)).ToString();
        }
    }
}
