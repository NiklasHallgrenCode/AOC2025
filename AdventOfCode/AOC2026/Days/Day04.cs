using System.ComponentModel.Design.Serialization;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace AOC2026.Days
{
    public class Day04
    {
        public static bool CompareStrings(ref string s1, string s2)
        {
            bool matches = true;
            for (int i = 0; i < s1.Length; i++)
            {
                if (s1[i] != s2[i] && s2[i] != '?' && s1[i] != '?')
                {
                    matches = false;
                    break;
                }
                else if (s1[i] == '?' && s2[i] != '?')
                {
                    char[] chars = s1.ToCharArray();
                    chars[i] = s2[i];
                    s1 = new string(chars);
                }
            }
            return matches;
        }
        public static string SolvePart1(string input)
        {
            var lines = Helpers.ReadLines(input).ToList();

            long total = 0;

            foreach (var line in lines)
            {
                var i = 0;
                for (i = 1; i < line.Length + 1; i++)
                {
                    var firstPart = line.Substring(0, i);
                    var matching = true;
                    for (int i2 = 0; i2 < line.Length; i2 += i)
                    {
                        string partToMatch;
                        if (i2 + i > line.Length)
                        {
                            partToMatch = line.Substring(i2, line.Length - i2);
                            firstPart = firstPart.Substring(0, line.Length - i2);
                        }
                        else
                        {
                            partToMatch = line.Substring(i2, i);
                        }
                        if (!CompareStrings(ref firstPart, partToMatch))
                        {
                            matching = false;
                        }

                    }
                    if(matching == true)
                    {
                        total += i;
                        break;
                    }
                }
            }
            return total.ToString();
        }

        public static string SolvePart2(string input)
        {
            var lines = Helpers.ReadLines(input).ToList();
            long total = 0;

            StringBuilder sb = new StringBuilder();

            foreach (var line in lines)
            {
                sb.Append(line);
            }

            var fullLine = sb.ToString();

            var i = 0;
            for (i = 1; i < fullLine.Length + 1; i++)
            {
                var firstPart = fullLine.Substring(0, i);
                var matching = true;
                for (int i2 = 0; i2 < fullLine.Length; i2 += i)
                {
                    string partToMatch;
                    if (i2 + i > fullLine.Length)
                    {
                        partToMatch = fullLine.Substring(i2, fullLine.Length - i2);
                        firstPart = firstPart.Substring(0, fullLine.Length - i2);
                    }
                    else
                    {
                        partToMatch = fullLine.Substring(i2, i);
                    }
                    if (!CompareStrings(ref firstPart, partToMatch))
                    {
                        matching = false;
                    }

                }
                if (matching == true)
                {
                    total += i;
                    break;
                }
            }
            
            return total.ToString();
        }
    }
}
