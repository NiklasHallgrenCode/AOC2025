namespace AOC2026.Days
{
    public class Day02
    {
        public static string SolvePart1(string input)
        {           
            long result = 0;

            var currentPlace = 'r';
            foreach (var waypoint in input)
            {
                var currentPlaceFound = false;
                foreach (var pattern in "roygbvroygbv")
                {
                    if (currentPlace == pattern && !currentPlaceFound)
                    {
                        currentPlaceFound = true;
                        continue;
                    }
                    if (currentPlaceFound)
                    {
                        result++;
                        if(pattern == waypoint)
                        {
                            currentPlace = pattern;
                            break;
                        }
                    }
                }
            }
            return result.ToString();
        }

        public static string SolvePart2(string input)
        {
            var groups = input.GroupBy(g => g);
            long result = -groups.Count();
            foreach(var group in groups)
            {
                result += group.Count() * 6;
            }
            return result.ToString();
        }
    }
}
