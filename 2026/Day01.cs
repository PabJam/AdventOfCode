using System;
using System.Collections.Generic;
using System.Text;
using Utils;

namespace _2026
{
    internal class Day01 : IDay
    {
        public static long Part_1(string input)
        {
            string[] idStrings = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Dictionary<string, long> count = new Dictionary<string, long>();
            for (int i = 0; i < idStrings.Length; i++)
            {
                if (count.ContainsKey(idStrings[i]))
                {
                    count[idStrings[i]]++;
                }
                else
                {
                    count.Add(idStrings[i], 1);
                }
            }
            (long,long)[] bigThree = {(0,0),(0,0),(0,0)};
            foreach (var kvp in count)
            {
                if (kvp.Value > bigThree[0].Item2)
                {
                    bigThree[2] = bigThree[1];
                    bigThree[1] = bigThree[0];
                    bigThree[0] = (long.Parse(kvp.Key), kvp.Value);
                }
                else if (kvp.Value > bigThree[1].Item2)
                {
                    bigThree[2] = bigThree[1];
                    bigThree[1] = (long.Parse(kvp.Key), kvp.Value);
                }
                else if (kvp.Value > bigThree[2].Item2)
                {
                    bigThree[2] = (long.Parse(kvp.Key), kvp.Value);
                }
            }

            return bigThree[0].Item1 * bigThree[1].Item1 * bigThree[2].Item1;
        }

        public static long Part_2(string input)
        {
            string[] idStrings = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Dictionary<string, long> count = new Dictionary<string, long>();
            for (int i = 0; i < idStrings.Length; i++)
            {
                if (count.ContainsKey(idStrings[i]))
                {
                    count[idStrings[i]]++;
                }
                else
                {
                    count.Add(idStrings[i], 1);
                }
            }
            (long, long)[] bigThree = { (0, long.MaxValue), (0, long.MaxValue), (0, long.MaxValue) };
            foreach (var kvp in count)
            {
                if (kvp.Value < bigThree[0].Item2)
                {
                    bigThree[2] = bigThree[1];
                    bigThree[1] = bigThree[0];
                    bigThree[0] = (long.Parse(kvp.Key), kvp.Value);
                }
                else if (kvp.Value < bigThree[1].Item2)
                {
                    bigThree[2] = bigThree[1];
                    bigThree[1] = (long.Parse(kvp.Key), kvp.Value);
                }
                else if (kvp.Value < bigThree[2].Item2)
                {
                    bigThree[2] = (long.Parse(kvp.Key), kvp.Value);
                }
            }

            return bigThree[0].Item1 * bigThree[1].Item1 * bigThree[2].Item1;
        }
    }
}
