namespace AOC2026.Days
{
    public class Day05
    {
        public static void ProcessLine(ref long number, string line)
        {
            if (line.Contains('*'))
            {
                number *= long.Parse(line.Substring(2, line.Length - 3));
            }
            else if (line.Contains('/'))
            {
                number /= long.Parse(line.Substring(2, line.Length - 3));
            }
            else if (line.Contains('>'))
            {
                number = long.Parse(number.ToString().Replace(line.Substring(1, line.IndexOf('-') - 1), line.Substring(line.IndexOf('>') + 1, line.Length - 1 - line.IndexOf('>') - 1)));
            }
            else if (line == "[oct]")
            {
                number = long.Parse(Convert.ToString(number, 8));
            }
            else if (line == "[bksp]")
            {
                if(number.ToString().Count() == 1)
                {
                    number = 0;
                }
                else
                {
                    number = long.Parse(number.ToString().Substring(0, number.ToString().Length - 1));
                }
            }
            else
            {
                string appendNumber = line.Substring(1, line.Length - 2);
                if(number == 0)
                {
                    number = long.Parse(appendNumber);
                }
                else
                {
                    var newNumber = number.ToString() + appendNumber;
                    number = long.Parse(newNumber);

                }
            }
        }

        public static string SolvePart1(string input)
        {
            var lines = Helpers.ReadLines(input, " ");
            List<long> dNumbers = new List<long>();
            for (long i = 0; i < 10000; i++)
            {
                bool isBroken = false;
                long currentNumber = 0;
                if (i == currentNumber)
                {
                    dNumbers.Add(i);
                    continue;
                }
                foreach (var line in lines)
                {
                    if (isBroken)
                    {
                        break;
                    }
                    currentNumber = 0;
                    ProcessLine(ref currentNumber, line);
                    long firstNumber = currentNumber;
                    if (i == currentNumber)
                    {
                        dNumbers.Add(i);
                        isBroken = true;
                        break;
                    }
                    foreach (var line2 in lines)
                    {
                        if (isBroken)
                        {
                            break;
                        }
                        currentNumber = firstNumber;
                        ProcessLine(ref currentNumber, line2);
                        long secondNumber = currentNumber;
                        if (i == currentNumber)
                        {
                            dNumbers.Add(i);
                            isBroken = true;
                            break;
                        }
                        foreach (var line3 in lines)
                        {
                            if (isBroken)
                            {
                                break;
                            }
                            currentNumber = secondNumber;
                            ProcessLine(ref currentNumber, line3);
                            if (i == currentNumber)
                            {
                                dNumbers.Add(i);
                                isBroken = true;
                                break;
                            }
                        }
                    }
                }
            }
            return dNumbers.Sum().ToString();
        }

        public static string SolvePart2(string input)
        {
            var lines = Helpers.ReadLines(input, " ");
            List<long> dNumbers = new List<long> { 0 };

            while (true)
            {
                bool noNewAdded = true;
                for (int i = 0; i < dNumbers.Count; i++)
                {
                    foreach(var line in lines)
                    {
                        var newNumber = dNumbers[i];
                        ProcessLine(ref newNumber, line);
                        if (newNumber < 10000 && !dNumbers.Contains(newNumber))
                        {
                            dNumbers.Add(newNumber);
                            noNewAdded = false;
                        }
                    }
                }
                if (noNewAdded)
                {
                    break;
                }
            }

            return dNumbers.Sum().ToString();
        }
    }
}
