using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;
using System.Text.RegularExpressions;
using Utils;

namespace _2026
{
    internal class Day08 : IDay
    {
        public static long Part_1(string input)
        {
            string[] split = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Match match = Regex.Match(split[0], @"^Seed: (.+)$");
            string seed = match.Groups[1].Value;
            match = Regex.Match(split[1], @"^Password start: (\d+)$");
            int pwStart = int.Parse(match.Groups[1].Value);
            match = Regex.Match(split[2], @"^Password length: (\d+)$");
            int pwLen = int.Parse(match.Groups[1].Value);
 
            
            int n = 0;
            while (true)
            {
                string substring = seed.Substring(n, n + 1);
                char[] arr = substring.ToCharArray();
                Array.Reverse(arr);
                substring = new string(arr);
                seed = seed + substring;
                if (seed.Length >= pwStart + pwLen - 1)
                {
                    break;
                }
                n++;
            }

            Console.WriteLine(seed.Substring(pwStart - 1, pwLen));
            return 0;
        }

        public static long Part_2(string input)
        {
            string[] split = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Match match = Regex.Match(split[0], @"^Seed: (.+)$");
            string seed = match.Groups[1].Value;
            match = Regex.Match(split[1], @"^Password start: (\d+)$");
            long pwStart = int.Parse(match.Groups[1].Value) + 100000000000000;
            match = Regex.Match(split[2], @"^Password length: (\d+)$");
            long pwLen = int.Parse(match.Groups[1].Value);
            long iterations = 1;
            long strlen = seed.Length;
            while (true)
            {
                strlen += iterations;
                if (strlen >= pwStart + pwLen - 1) { break; }
                iterations++;
            }
            for (int i = 0; i < iterations; i++)
            {
                string substring = seed.Substring(i, i + 1);
                char[] arr = substring.ToCharArray();
                Array.Reverse(arr);
                substring = new string(arr);
                seed = seed + substring;
                if (seed.Length >= iterations * 2 - 1) { break; }
            }
            long start = (strlen - (pwStart + pwLen - 1)) + (iterations - 1);
            string result = seed.Substring((int)start, (int)pwLen);
            char[] resultArr = result.ToCharArray();
            Array.Reverse(resultArr);
            result = new string(resultArr);
            Console.WriteLine(result);
            return 0;
        }

        /*
         * pw start = 16 len 3
        Step 1:
        abcde
        ^    v
        abcdea

        Step 2:
        abcdea
         ^^   vv
        abcdeacb

        Step 3:
        abcdeacb
          ^^^   vvv
        abcdeacbedc

        Step 4:
        abcdeacbedc
           ^^^^    vvvv
        abcdeacbedccaed

        Step 5:
        abcdeacbedccaed
            ^^^^^      vvvvv
        abcdeacbedccaedebcae
        */
    }
}
